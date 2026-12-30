<?php

namespace Tests\Feature;

use App\Models\ResearchProject;
use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Tests\TestCase;

class UnityExhibitTest extends TestCase
{
    use RefreshDatabase;

    public function test_fki_catalog_matches_bundled_exhibits_and_imports_private_editable_copies(): void
    {
        $samples = app(\App\Support\FkiProjects::class)->all();
        $bundled = json_decode(file_get_contents(base_path('../../unity/ResearchTraceLab/Assets/ResearchTrace/Shared/Resources/FkiStudies.json')), true, flags: JSON_THROW_ON_ERROR)['projects'];
        $this->assertCount(5, $samples);
        $this->get('/research-examples')->assertOk()->assertSee('FKI research collection');
        $this->getJson('/api/v1/exhibits')->assertJsonCount(6, 'exhibits');
        foreach ($samples as $index => $sample) {
            $this->getJson('/api/v1/exhibits/samples/'.$sample['id'])->assertOk()->assertExactJson($bundled[$index]);
        }
        $this->getJson('/api/v1/exhibits/samples/unknown')->assertNotFound();
        $owner = User::factory()->create();
        $other = User::factory()->create();
        $this->actingAs($owner)->post('/workspace/fki-samples', ['sample' => $samples[0]['id']])->assertRedirect('/dashboard');
        $project = ResearchProject::query()->sole();
        $document = $project->document;
        $this->assertCount(7, $document['resources']);
        $document['title'] = 'Edited student research';
        $this->putJson('/workspace/projects/'.$project->id, ['revision' => 1, 'trace' => $document])->assertOk();
        $this->post('/workspace/fki-samples')->assertRedirect('/dashboard');
        $this->post('/workspace/fki-samples')->assertRedirect('/dashboard');
        $this->assertDatabaseCount('research_projects', 5);
        $this->assertSame('Edited student research', $project->fresh()->document['title']);
        $this->actingAs($other)->getJson('/workspace/projects')->assertExactJson([]);
        $this->post('/workspace/fki-samples')->assertRedirect('/dashboard');
        $this->assertDatabaseCount('research_projects', 10);
    }

    public function test_public_exhibit_exposes_the_approved_study_and_illustrations(): void
    {
        $this->getJson('/api/v1/exhibits')->assertOk()->assertJsonPath('exhibits.0.projectId', 'RT-JKT-001');
        $this->getJson('/api/v1/exhibits/jakarta')->assertOk()
            ->assertJsonPath('schemaVersion', 1)
            ->assertJsonPath('hasIllustrativeCharts', true)
            ->assertJsonPath('monthlyPm25.7', 46)
            ->assertJsonCount(6, 'records')
            ->assertJsonMissingPath('ownerId');
    }

    public function test_private_exhibit_refresh_restrictions_rotation_and_expiry(): void
    {
        $owner = User::factory()->create();
        $other = User::factory()->create();
        $this->actingAs($owner)->post('/workspace/demo')->assertRedirect();
        $project = ResearchProject::query()->sole();
        $path = '/workspace/projects/'.$project->id;
        $url = '/api/v1/exhibits/projects/'.$project->id;
        $this->getJson($url)->assertUnauthorized();
        $this->actingAs($other)->post($path.'/unity-access')->assertNotFound();
        $this->actingAs($owner)->post($path.'/unity-access')->assertRedirect('/dashboard');
        $token = session('unity_access.token');
        $this->assertNotSame($token, $project->fresh()->unity_token_hash);
        $this->getJson($url, ['Authorization' => 'Bearer '.$token])->assertOk()
            ->assertJsonPath('revision', 1)->assertJsonPath('hasIllustrativeCharts', false)
            ->assertJsonMissingPath('unity_token_hash');

        $trace = $project->document;
        $trace['resources'][0]['source'] = 'Updated Jakarta provenance';
        $this->putJson($path, ['revision' => 1, 'trace' => $trace])->assertOk();
        $this->getJson($url, ['Authorization' => 'Bearer '.$token])->assertOk()
            ->assertJsonPath('revision', 2)->assertJsonPath('records.1.fields.0.value', "Source: Updated Jakarta provenance\nLicense: No public license assigned to this example record.");

        $this->post($path.'/unity-access')->assertRedirect();
        $replacement = session('unity_access.token');
        $this->getJson($url, ['Authorization' => 'Bearer '.$token])->assertNotFound();
        $this->getJson($url, ['Authorization' => 'Bearer '.$replacement])->assertOk();
        $this->travel(121)->minutes();
        $this->getJson($url, ['Authorization' => 'Bearer '.$replacement])->assertNotFound();
        $this->travelBack();
        $this->delete($path.'/unity-access')->assertRedirect();
        $this->getJson($url, ['Authorization' => 'Bearer '.$replacement])->assertNotFound();
    }
}
