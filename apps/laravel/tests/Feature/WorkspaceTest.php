<?php

namespace Tests\Feature;

use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Tests\TestCase;

class WorkspaceTest extends TestCase
{
    use RefreshDatabase;

    public function test_visitors_get_the_visual_tour_and_private_routes_require_sign_in(): void
    {
        $this->get('/')->assertOk()->assertSee('Follow the evidence')->assertSee('data-station', false);
        $this->get('/workspace')->assertRedirect('/sign-in');
        $this->getJson('/workspace/projects')->assertUnauthorized();
        $this->get('/workspace-assets/src/app.js?v=4')->assertOk();
        $this->get('/workspace-assets/src/storage.js?v=4')->assertOk();
        $this->get('/workspace-assets/composer.json')->assertNotFound();
    }

    public function test_admin_can_create_researchers_who_must_change_their_password(): void
    {
        $admin = User::factory()->create(['role' => User::ADMIN]);
        $this->actingAs($admin)->get('/admin/researchers')->assertOk();
        $this->post('/admin/researchers', [
            'name' => 'Student Researcher',
            'email' => 'STUDENT@example.test',
            'password' => 'Temporary-password-1',
            'role' => 'admin',
        ])->assertRedirect('/admin/researchers');
        $researcher = User::query()->where('email', 'student@example.test')->firstOrFail();
        $this->assertSame(User::RESEARCHER, $researcher->role);
        $this->assertTrue($researcher->must_change_password);
        $this->get('/workspace')->assertForbidden();
        $this->post('/sign-out')->assertRedirect('/');
        $this->post('/sign-in', ['email' => 'student@example.test', 'password' => 'Temporary-password-1'])->assertRedirect('/dashboard');
        $this->get('/dashboard')->assertRedirect('/set-password');
        $this->post('/set-password', [
            'current_password' => 'Temporary-password-1', 'password' => 'Personal-password-2',
            'password_confirmation' => 'Personal-password-2',
        ])->assertRedirect('/dashboard');
        $this->get('/workspace')->assertOk()->assertSee('Student Researcher');
        $this->get('/admin/researchers')->assertForbidden();
        $this->post('/admin/researchers', [])->assertForbidden();
    }

    public function test_projects_keep_valid_links_and_are_private_to_their_owner(): void
    {
        $owner = User::factory()->create();
        $other = User::factory()->create();
        $id = (string) Str::uuid();
        $uri = '/workspace/projects/'.$id;
        $dataset = ['id' => (string) Str::uuid(), 'kind' => 'dataset', 'title' => 'Dataset', 'source' => 'Local measurements', 'license' => 'CC0'];
        $run = ['id' => (string) Str::uuid(), 'kind' => 'run', 'title' => 'Run', 'method' => 'Count', 'configuration' => 'Threshold 5', 'result' => '2', 'datasetId' => $dataset['id']];
        $trace = [
            'title' => 'Source review', 'question' => 'What count was reported?', 'claim' => 'Two.',
            'relationship' => 'Supports', 'dataset' => 'Source', 'source' => 'Sample',
            'method' => 'Count', 'configuration' => 'Threshold 5', 'result' => '2',
            'resources' => [$dataset, $run], 'ownerId' => (string) $other->id,
        ];
        $this->actingAs($owner)->putJson($uri, ['revision' => 0, 'trace' => $trace])->assertCreated();
        $this->getJson('/workspace/projects')->assertJsonPath('0.ownerId', (string) $owner->id)
            ->assertJsonPath('0.resources.1.datasetId', $dataset['id']);
        $broken = [...$trace, 'resources' => [$run]];
        $this->putJson($uri, ['revision' => 1, 'trace' => $broken])->assertUnprocessable();
        $this->putJson($uri, ['revision' => 1, 'trace' => $trace])->assertOk()->assertJsonPath('revision', 2);
        $this->putJson($uri, ['revision' => 1, 'trace' => $trace])->assertConflict();
        $this->actingAs($other)->getJson('/workspace/projects')->assertExactJson([]);
        $this->putJson($uri, ['revision' => 2, 'trace' => $trace])->assertNotFound();
        $this->deleteJson($uri, ['revision' => 2])->assertNotFound();
        $this->actingAs($owner)->deleteJson($uri, ['revision' => 2])->assertNoContent();
        $this->getJson('/workspace/projects')->assertExactJson([]);
    }
}