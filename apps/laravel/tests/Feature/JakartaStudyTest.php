<?php

namespace Tests\Feature;

use App\Models\ResearchProject;
use App\Models\User;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Tests\TestCase;

class JakartaStudyTest extends TestCase
{
    use RefreshDatabase;

    public function test_researcher_can_add_edit_and_reopen_the_demo_without_overwriting_it(): void
    {
        $owner = User::factory()->create();
        $this->actingAs($owner)->get('/dashboard')->assertOk()->assertSee('Add Jakarta study');
        $this->post('/workspace/demo')->assertRedirect('/dashboard');
        $project = ResearchProject::query()->sole();
        $this->get('/dashboard')->assertOk()->assertSee(route('workspace', ['project' => $project->id]))
            ->assertSee('Connect to Unity');
        $trace = $project->document;
        $this->assertCount(7, $trace['resources']);
        $this->assertSame($trace['resources'][0]['id'], $trace['resources'][3]['datasetId']);
        $this->assertSame($trace['resources'][2]['id'], $trace['resources'][4]['claimId']);
        $this->assertSame($trace['resources'][3]['id'], $trace['resources'][4]['sourceId']);

        $trace['resources'][0]['source'] .= ' Reviewer confirmed the sample description.';
        $this->putJson('/workspace/projects/'.$project->id, ['revision' => 1, 'trace' => $trace])
            ->assertOk()->assertJsonPath('revision', 2);
        $this->post('/workspace/demo')->assertRedirect('/dashboard');
        $this->assertDatabaseCount('research_projects', 1);
        $this->getJson('/workspace/projects')->assertJsonPath('0.revision', 2)
            ->assertJsonPath('0.resources.0.source', $trace['resources'][0]['source']);
        $this->get('/workspace/projects/'.$project->id.'/review')->assertOk()
            ->assertSee('Run supports the claim')->assertSee('Reviewer confirmed the sample description.')
            ->assertSee('Open in editor');
    }

    public function test_read_only_access_is_scoped_and_revocable(): void
    {
        $owner = User::factory()->create();
        $reviewer = User::factory()->create();
        $outsider = User::factory()->create();
        $this->actingAs($owner)->post('/workspace/demo')->assertRedirect('/dashboard');
        $project = ResearchProject::query()->sole();
        $url = '/workspace/projects/'.$project->id;

        $this->actingAs($reviewer)->get($url.'/review')->assertNotFound();
        $this->post($url.'/reviewers', ['email' => $outsider->email])->assertNotFound();
        $this->actingAs($owner)->post($url.'/reviewers', ['email' => strtoupper($reviewer->email)])->assertRedirect();
        $this->post($url.'/reviewers', ['email' => $reviewer->email])->assertRedirect();
        $this->assertDatabaseCount('research_project_reviewers', 1);

        $this->actingAs($reviewer)->get('/dashboard')->assertSee('Air Quality Prediction Using Temporal Probabilistic Models');
        $this->get($url.'/review')->assertOk()->assertSee('Read-only review')->assertSee('HMM versus persistence')
            ->assertDontSee('Open in editor');
        $this->getJson('/workspace/projects')->assertExactJson([]);
        $this->putJson($url, ['revision' => 1, 'trace' => $project->document])->assertNotFound();
        $this->deleteJson($url, ['revision' => 1])->assertNotFound();
        $this->actingAs($outsider)->get($url.'/review')->assertNotFound();

        $this->actingAs($owner)->delete($url.'/reviewers/'.$reviewer->id)->assertRedirect();
        $this->actingAs($reviewer)->get($url.'/review')->assertNotFound();
    }
}
