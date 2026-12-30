<?php

namespace Tests\Feature;

use App\Models\User;
use App\Models\ResearchProjectFile;
use Illuminate\Http\UploadedFile;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Tests\TestCase;

class WorkspaceTest extends TestCase
{
    use RefreshDatabase;

    public function test_research_drafts_can_be_resumed_and_review_readiness_requires_evidence(): void
    {
        $owner = User::factory()->create();
        $id = (string) Str::uuid();
        $uri = '/workspace/projects/'.$id;
        $draft = ['title' => 'Draft network study', 'stage' => 'draft', 'discipline' => 'Networks', 'keywords' => 'wifi, campus', 'targetDate' => '2027-03-15'];
        $this->actingAs($owner)->putJson($uri, ['revision' => 0, 'trace' => $draft])->assertCreated();
        $this->getJson('/workspace/projects')->assertJsonPath('0.stage', 'draft')->assertJsonPath('0.question', '')
            ->assertJsonPath('0.targetDate', '2027-03-15');
        $this->get('/dashboard?q=networks&stage=draft')->assertOk()->assertSee('Draft network study');
        $this->get('/dashboard?stage=ready')->assertOk()->assertDontSee('Draft network study');
        $this->post($uri.'/unity-access')->assertRedirect('/dashboard');
        $token = session('unity_access.token');
        $this->getJson('/api/v1/exhibits/projects/'.$id, ['Authorization' => 'Bearer '.$token])->assertOk()
            ->assertJsonPath('records.0.fields.1.value', 'Not recorded yet')->assertJsonPath('records.0.fields.2.value', 'Draft');

        $this->putJson($uri, ['revision' => 1, 'trace' => [...$draft, 'stage' => 'active']])->assertUnprocessable();
        $active = [...$draft, 'stage' => 'active', 'question' => 'Which layout has better coverage?'];
        $this->putJson($uri, ['revision' => 1, 'trace' => $active])->assertOk()->assertJsonPath('revision', 2);
        $sample = app(\App\Support\FkiProjects::class)->all()[1]['trace'];
        $complete = [...$sample, ...$draft, 'question' => $sample['question'], 'stage' => 'ready'];
        $this->putJson($uri, ['revision' => 2, 'trace' => [...$complete, 'resources' => []]])->assertUnprocessable();
        $this->putJson($uri, ['revision' => 2, 'trace' => $complete])->assertOk()->assertJsonPath('revision', 3);
        $this->get('/dashboard?stage=ready')->assertOk()->assertSee('Draft network study')->assertSee('4/4 milestones');
        $this->get($uri.'/review')->assertOk()->assertSee('Ready for review')->assertSee('Networks');
        $this->putJson($uri, ['revision' => 3, 'trace' => [...$complete, 'limitation' => '']])->assertUnprocessable();
        $this->getJson('/workspace/projects')->assertJsonPath('0.revision', 3);
    }

    public function test_supporting_files_are_private_and_follow_reviewer_access_and_project_deletion(): void
    {
        $owner = User::factory()->create();
        $reviewer = User::factory()->create();
        $other = User::factory()->create();
        $id = (string) Str::uuid();
        $uri = '/workspace/projects/'.$id;
        $this->actingAs($owner)->putJson($uri, ['revision' => 0, 'trace' => ['title' => 'File study', 'stage' => 'draft']])->assertCreated();
        $data = "station,value\nA,3\n";
        $this->post($uri.'/files', ['file' => UploadedFile::fake()->createWithContent('dataset.csv', $data), 'description' => 'Sample observations'])->assertRedirect($uri.'/review');
        $file = ResearchProjectFile::query()->sole();
        $this->assertSame(hash('sha256', $data), $file->sha256);
        $url = $uri.'/files/'.$file->id;
        $this->get($url)->assertOk()->assertHeader('Content-Type', 'application/octet-stream')->assertContent($data);
        $this->get($uri.'/review')->assertOk()->assertSee('dataset.csv')->assertSee('Sample observations');
        $this->actingAs($reviewer)->get($url)->assertNotFound();
        $this->actingAs($owner)->post($uri.'/reviewers', ['email' => $reviewer->email])->assertRedirect();
        $this->actingAs($reviewer)->get($url)->assertOk()->assertContent($data);
        $this->delete($url)->assertNotFound();
        $this->post($uri.'/files', ['file' => UploadedFile::fake()->createWithContent('test.txt', 'text')])->assertNotFound();
        $this->actingAs($other)->get($url)->assertNotFound();
        $this->actingAs($owner)->delete($uri.'/reviewers/'.$reviewer->id)->assertRedirect();
        $this->actingAs($reviewer)->get($url)->assertNotFound();
        $this->actingAs($owner)->deleteJson($uri, ['revision' => 1])->assertNoContent();
        $this->assertDatabaseCount('research_project_files', 0);
    }

    public function test_visitors_get_the_visual_tour_and_private_routes_require_sign_in(): void
    {
        $this->get('/')->assertOk()->assertSee('ResearchTrace Institute')->assertSee('data-station', false);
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
