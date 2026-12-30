<?php

namespace App\Http\Controllers;

use App\Models\ResearchProject;
use App\Models\ResearchReview;
use App\Support\ResearchProgress;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\Rule;
use Illuminate\Validation\ValidationException;
use Illuminate\View\View;

class ResearchReviewController extends Controller
{
    public function index(Request $request): View
    {
        $filters = $request->validate(['direction' => 'nullable|in:assigned,submitted', 'status' => ['nullable', Rule::in(array_keys(ResearchReview::STATUSES))]]);
        $direction = $filters['direction'] ?? 'assigned';
        $status = $filters['status'] ?? '';
        $userId = $request->user()->id;
        $assigned = $this->assigned($userId);
        $submitted = ResearchReview::query()->whereHas('project', fn ($query) => $query->where('user_id', $userId));
        $reviews = clone ($direction === 'assigned' ? $assigned : $submitted);
        if ($status !== '') {
            $reviews->where('status', $status);
        }

        return view('reviews.index', [
            'direction' => $direction, 'status' => $status,
            'assignedCount' => (clone $assigned)->where('status', 'pending')->count(),
            'submittedCount' => (clone $submitted)->where('status', 'pending')->count(),
            'reviews' => $reviews->with(['project:id,user_id,revision', 'project.owner:id,name', 'reviewer:id,name'])
                ->latest()->paginate(15)->withQueryString(),
        ]);
    }

    public function store(Request $request, string $id): RedirectResponse
    {
        $input = $request->validate([
            'reviewer_id' => 'required|integer', 'revision' => 'required|integer|min:1',
            'request_note' => 'nullable|string|max:2000', 'due_date' => 'nullable|date_format:Y-m-d|after_or_equal:today',
        ]);
        $review = DB::transaction(function () use ($request, $id, $input) {
            $project = ResearchProject::query()->whereKey($id)->where('user_id', $request->user()->id)->lockForUpdate()->firstOrFail();
            abort_unless($project->revision === (int) $input['revision'], 409, 'The project changed. Reopen the project before requesting review.');
            if (ResearchProgress::stage($project->document) !== 'ready' || !ResearchProgress::ready($project->document)) {
                throw ValidationException::withMessages(['reviewer_id' => 'Complete all research milestones and mark the project ready for review first.']);
            }
            $reviewer = $project->reviewers()->whereKey($input['reviewer_id'])->where('role', 'researcher')
                ->where('must_change_password', false)->first();
            if ($reviewer === null || $reviewer->id === $project->user_id) {
                throw ValidationException::withMessages(['reviewer_id' => 'Select a researcher with active read-only access.']);
            }
            $manifest = $project->files()->select(['id', 'filename', 'description', 'size', 'sha256'])->orderBy('id')->get()->toArray();

            return $project->reviews()->firstOrCreate(['pending_key' => $project->id.':'.$reviewer->id], [
                'reviewer_id' => $reviewer->id, 'submitted_revision' => $project->revision, 'snapshot' => $project->document,
                'file_manifest' => $manifest, 'status' => 'pending', 'request_note' => $input['request_note'] ?? null,
                'due_date' => $input['due_date'] ?? null,
            ]);
        }, 3);

        return redirect()->route('reviews.show', $review->id)->with('status', $review->wasRecentlyCreated
            ? 'Review request submitted.' : 'This reviewer already has a pending request for this project.');
    }

    public function show(Request $request, string $review): View
    {
        $userId = $request->user()->id;
        $record = ResearchReview::query()->whereKey($review)->where(function ($query) use ($userId) {
            $query->whereHas('project', fn ($project) => $project->where('user_id', $userId))
                ->orWhere(fn ($assigned) => $assigned->where('reviewer_id', $userId)
                    ->whereHas('project.reviewers', fn ($reviewers) => $reviewers->whereKey($userId)));
        })->with(['project.owner:id,name', 'reviewer:id,name'])->firstOrFail();

        return view('reviews.show', [
            'review' => $record, 'availableFiles' => $record->project->files()->pluck('id')->all(),
            'isOwner' => $record->project->user_id === $userId,
        ]);
    }

    public function decide(Request $request, string $review): RedirectResponse
    {
        $rules = [
            'decision' => 'required|in:approved,changes_requested',
            'feedback' => 'required|string|max:4000',
            'ratings' => 'required|array:'.implode(',', array_keys(ResearchReview::CRITERIA)),
        ];
        foreach (ResearchReview::CRITERIA as $key => $label) {
            $rules['ratings.'.$key] = 'required|integer|between:1,4';
        }
        $input = $request->validate($rules);
        $userId = $request->user()->id;
        DB::transaction(function () use ($review, $userId, $input) {
            $record = ResearchReview::query()->whereKey($review)->where('reviewer_id', $userId)->firstOrFail();
            $project = ResearchProject::query()->whereKey($record->research_project_id)->lockForUpdate()->firstOrFail();
            abort_unless($project->reviewers()->whereKey($userId)->exists(), 404);
            $updated = ResearchReview::query()->whereKey($record->id)->where('status', 'pending')->update([
                'status' => $input['decision'], 'ratings' => json_encode(array_map('intval', $input['ratings']), JSON_THROW_ON_ERROR),
                'feedback' => $input['feedback'], 'resolved_at' => now(), 'pending_key' => null,
            ]);
            abort_unless($updated === 1, 409, 'This review has already been resolved.');
        }, 3);

        return redirect()->route('reviews.show', $review)->with('status', 'Evaluation submitted.');
    }

    public function withdraw(Request $request, string $review): RedirectResponse
    {
        $record = ResearchReview::query()->whereKey($review)->whereHas('project', fn ($project) => $project->where('user_id', $request->user()->id))->firstOrFail();
        $updated = ResearchReview::query()->whereKey($record->id)->where('status', 'pending')->update([
            'status' => 'withdrawn', 'pending_key' => null, 'resolved_at' => now(),
        ]);
        abort_unless($updated === 1, 409, 'This review has already been resolved.');

        return redirect()->route('reviews.show', $review)->with('status', 'Review request withdrawn.');
    }

    private function assigned(int $userId): Builder
    {
        return ResearchReview::query()->where('reviewer_id', $userId)
            ->whereHas('project.reviewers', fn ($reviewers) => $reviewers->whereKey($userId));
    }
}
