<?php

namespace Tests\Feature;

use App\Models\ResearchProject;
use App\Models\ResearchReview;
use App\Models\User;
use App\Support\FkiProjects;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Tests\TestCase;

class ResearchReviewTest extends TestCase
{
    use RefreshDatabase;

    public function test_review_is_scoped_to_an_authorized_reviewer_and_frozen_revision(): void
    {
        $owner = User::factory()->create();
        $reviewer = User::factory()->create();
        $otherReviewer = User::factory()->create();
        $outsider = User::factory()->create();
        $this->get('/reviews')->assertRedirect('/sign-in');
        $this->actingAs($owner)->post('/workspace/fki-samples', ['sample' => 'RT-FKI-002'])->assertRedirect();
        $project = ResearchProject::query()->sole();
        $url = '/workspace/projects/'.$project->id;
        $request = ['reviewer_id' => $reviewer->id, 'revision' => 1, 'request_note' => 'Check simulated provenance.', 'due_date' => now()->addDays(3)->toDateString()];
        $this->post($url.'/reviewers', ['email' => $reviewer->email])->assertRedirect();
        $this->post($url.'/reviewers', ['email' => $otherReviewer->email])->assertRedirect();
        $this->post($url.'/reviews', $request)->assertSessionHasErrors('reviewer_id');
        $trace = [...$project->document, 'stage' => 'ready'];
        $this->putJson($url, ['revision' => 1, 'trace' => $trace])->assertOk();
        $this->post($url.'/reviews', $request)->assertConflict();
        $this->post($url.'/files', ['file' => UploadedFile::fake()->createWithContent('coverage.csv', "location,signal\nA,-65\n")])->assertRedirect();
        $request['revision'] = 2;
        $this->post($url.'/reviews', [...$request, 'reviewer_id' => $outsider->id])->assertSessionHasErrors('reviewer_id');
        $this->post($url.'/reviews', $request)->assertRedirect();
        $review = ResearchReview::query()->sole();
        $reviewUrl = '/reviews/'.$review->id;
        $this->assertSame(2, $review->submitted_revision);
        $this->assertSame($trace['title'], $review->snapshot['title']);
        $this->assertCount(1, $review->file_manifest);
        $this->post($url.'/reviews', $request)->assertRedirect($reviewUrl);
        $this->assertDatabaseCount('research_reviews', 1);
        $this->get('/reviews?direction=submitted')->assertOk()->assertSee($trace['title']);
        $updated = [...$trace, 'title' => 'Revised network study', 'stage' => 'active'];
        $this->putJson($url, ['revision' => 2, 'trace' => $updated])->assertOk();

        $decision = ['decision' => 'changes_requested', 'ratings' => ['question' => 3, 'provenance' => 2, 'method' => 3, 'evidence' => 2], 'feedback' => 'Explain the coverage simulation assumptions more fully.'];
        $this->post($reviewUrl.'/decision', $decision)->assertNotFound();
        $this->actingAs($otherReviewer)->get($reviewUrl)->assertNotFound();
        $this->actingAs($outsider)->get($reviewUrl)->assertNotFound();
        $this->actingAs($reviewer)->get('/reviews?status=pending')->assertOk()->assertSee($trace['title']);
        $this->get($reviewUrl)->assertOk()->assertSee('This evaluation applies to revision 2 only.')
            ->assertSee($trace['title'])->assertDontSee('Revised network study')->assertSee('coverage.csv')->assertSee('Submit evaluation');
        $this->post($reviewUrl.'/withdraw')->assertNotFound();
        $this->post($reviewUrl.'/decision', [...$decision, 'ratings' => ['question' => 3]])->assertSessionHasErrors('ratings.provenance');
        $this->post($reviewUrl.'/decision', $decision)->assertRedirect($reviewUrl);
        $this->assertSame('changes_requested', $review->fresh()->status);
        $this->post($reviewUrl.'/decision', [...$decision, 'decision' => 'approved'])->assertConflict();
        $this->actingAs($owner)->get($reviewUrl)->assertOk()->assertSee($decision['feedback'])->assertSee('Revise research project');
        $this->assertSame(3, $project->fresh()->revision);
        $this->assertSame($trace['title'], $review->fresh()->snapshot['title']);
    }

    public function test_withdrawal_and_access_revocation_close_pending_requests_and_allow_resubmission(): void
    {
        $owner = User::factory()->create();
        $reviewer = User::factory()->create();
        $this->actingAs($owner)->post('/workspace/fki-samples', ['sample' => 'RT-FKI-003'])->assertRedirect();
        $project = ResearchProject::query()->sole();
        $url = '/workspace/projects/'.$project->id;
        $this->putJson($url, ['revision' => 1, 'trace' => [...$project->document, 'stage' => 'ready']])->assertOk();
        $this->post($url.'/reviewers', ['email' => $reviewer->email])->assertRedirect();
        $input = ['reviewer_id' => $reviewer->id, 'revision' => 2];
        $this->post($url.'/reviews', $input)->assertRedirect();
        $first = ResearchReview::query()->sole();
        $this->post('/reviews/'.$first->id.'/withdraw')->assertRedirect();
        $this->assertSame('withdrawn', $first->fresh()->status);
        $this->post($url.'/reviews', $input)->assertRedirect();
        $second = ResearchReview::query()->where('status', 'pending')->sole();
        $this->delete($url.'/reviewers/'.$reviewer->id)->assertRedirect();
        $this->assertSame('withdrawn', $second->fresh()->status);
        $this->actingAs($reviewer)->get('/reviews/'.$second->id)->assertNotFound();
        $this->get('/reviews')->assertOk()->assertDontSee($project->document['title']);
        $this->actingAs($owner)->post($url.'/reviewers', ['email' => $reviewer->email])->assertRedirect();
        $this->post($url.'/reviews', $input)->assertRedirect();
        $third = ResearchReview::query()->where('status', 'pending')->sole();
        $this->actingAs($reviewer)->post('/reviews/'.$third->id.'/decision', [
            'decision' => 'approved', 'ratings' => ['question' => 3, 'provenance' => 4, 'method' => 3, 'evidence' => 4], 'feedback' => 'Clear provenance and documented limitations.',
        ])->assertRedirect();
        $this->assertSame('approved', $third->fresh()->status);
        $this->assertDatabaseCount('research_reviews', 3);
    }
}
