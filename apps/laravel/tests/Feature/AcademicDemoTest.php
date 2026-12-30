<?php

namespace Tests\Feature;

use App\Models\ResearchProject;
use App\Models\ResearchReview;
use App\Models\User;
use Database\Seeders\AcademicDemoSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Tests\TestCase;

class AcademicDemoTest extends TestCase
{
    use RefreshDatabase;

    public function test_demo_initializes_five_synthetic_projects_and_does_not_overwrite_existing_data(): void
    {
        $this->seed(AcademicDemoSeeder::class);
        $this->assertDatabaseCount('users', 2);
        $this->assertDatabaseCount('research_projects', 5);
        $this->assertDatabaseCount('research_reviews', 2);
        $this->assertDatabaseCount('research_project_files', 2);
        $owner = User::query()->where('email', 'researcher@researchtrace.example')->sole();
        $reviewer = User::query()->where('email', 'reviewer@researchtrace.example')->sole();
        $pending = ResearchReview::query()->where('status', 'pending')->sole();
        $this->actingAs($reviewer)->get('/reviews?status=pending')->assertOk()->assertSee($pending->snapshot['title']);
        $this->post('/sign-out')->assertRedirect('/');
        $this->actingAs($owner)->get('/dashboard')->assertOk()->assertSee('Pending review')->assertSee('Approved');
        $project = ResearchProject::query()->findOrFail($pending->research_project_id);
        $trace = [...$project->document, 'title' => 'Edited academic demonstration'];
        $this->putJson('/workspace/projects/'.$project->id, ['revision' => $project->revision, 'trace' => $trace])->assertOk();
        $this->seed(AcademicDemoSeeder::class);
        $this->assertDatabaseCount('users', 2);
        $this->assertDatabaseCount('research_projects', 5);
        $this->assertSame('Edited academic demonstration', $project->fresh()->document['title']);
        $this->assertDatabaseCount('research_reviews', 2);
    }

    public function test_existing_non_demo_workspace_is_preserved(): void
    {
        User::factory()->create();
        $this->seed(AcademicDemoSeeder::class);
        $this->assertDatabaseCount('users', 1);
        $this->assertDatabaseCount('research_projects', 0);
    }
}
