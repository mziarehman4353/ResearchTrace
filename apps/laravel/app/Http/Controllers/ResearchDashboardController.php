<?php

namespace App\Http\Controllers;

use App\Models\ResearchProject;
use App\Models\ResearchReview;
use App\Models\User;
use App\Support\JakartaStudy;
use App\Support\FkiProjects;
use App\Support\ResearchTraceDocument;
use App\Support\ResearchProgress;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Str;
use Illuminate\Support\Facades\DB;
use Illuminate\View\View;

class ResearchDashboardController extends Controller
{
    public function index(Request $request): Response
    {
        $user = $request->user();

        $filters = $request->validate(['q' => 'nullable|string|max:160', 'stage' => 'nullable|in:draft,active,ready']);
        $query = trim($filters['q'] ?? '');
        $stage = $filters['stage'] ?? '';
        $projects = ResearchProject::query()->where('user_id', $user->id)
            ->with(['reviewers:id,name,email', 'reviews:id,research_project_id,submitted_revision,status'])->latest('updated_at')->get();
        $shared = ResearchProject::query()->whereHas('reviewers', fn ($query) => $query->whereKey($user->id))->latest('updated_at')->get();
        $owned = $projects->filter(function (ResearchProject $project) use ($query, $stage) {
            $trace = $project->document;
            return ($stage === '' || ResearchProgress::stage($trace) === $stage)
                && ($query === '' || Str::contains(implode(' ', array_intersect_key($trace, array_flip(['title', 'discipline', 'keywords', 'question']))), $query, true));
        });

        return response()->view('research-dashboard', [
            'owned' => $owned,
            'shared' => $shared,
            'projectCount' => $projects->count(),
            'stageCounts' => $projects->countBy(fn ($project) => ResearchProgress::stage($project->document)),
            'query' => $query,
            'stage' => $stage,
            'pendingReviews' => ResearchReview::query()->where('reviewer_id', $user->id)->where('status', 'pending')
                ->whereHas('project.reviewers', fn ($reviewers) => $reviewers->whereKey($user->id))->count(),
        ])->header('Cache-Control', 'private, no-store');
    }

    public function addDemo(Request $request, JakartaStudy $study, ResearchTraceDocument $documents): RedirectResponse
    {
        $project = $study->addFor($request->user(), $documents);

        return redirect()->route('dashboard')->with('status', $project->wasRecentlyCreated
            ? 'Jakarta study added to your private projects.'
            : 'The Jakarta study is already in your projects.');
    }

    public function addSamples(Request $request, FkiProjects $samples, ResearchTraceDocument $documents): RedirectResponse
    {
        $id = $request->validate(['sample' => 'nullable|string|max:32'])['sample'] ?? null;
        $created = $samples->addFor($request->user(), $documents, $id);

        return redirect()->route('dashboard')->with('status', $created === 0
            ? 'The selected FKI samples are already in your projects.'
            : $created.' FKI sample project(s) added to your private workspace.');
    }

    public function review(Request $request, string $id): View
    {
        $userId = $request->user()->id;
        $project = ResearchProject::query()->whereKey($id)
            ->where(fn ($query) => $query->where('user_id', $userId)
                ->orWhereHas('reviewers', fn ($reviewers) => $reviewers->whereKey($userId)))
            ->firstOrFail();

        $isOwner = $project->user_id === $userId;
        return view('research-review', [
            'project' => $project,
            'files' => $project->files()->select(['id', 'filename', 'description', 'size', 'sha256', 'created_at'])->latest()->get(),
            'reviewRequests' => $project->reviews()->when(!$isOwner, fn ($query) => $query->where('reviewer_id', $userId))->with('reviewer:id,name')->latest()->get(),
            'assignedReviewers' => $isOwner ? $project->reviewers()->where('role', User::RESEARCHER)->where('must_change_password', false)->get(['users.id', 'name', 'email']) : collect(),
        ]);
    }

    public function share(Request $request, string $id): RedirectResponse
    {
        $project = $this->ownedProject($request, $id);
        $input = $request->validate(['email' => 'required|email|max:254']);
        $reviewer = User::query()->where('email', Str::lower($input['email']))
            ->where('role', User::RESEARCHER)->where('must_change_password', false)
            ->whereKeyNot($request->user()->id)->first();
        if ($reviewer === null) {
            return back()->withErrors(['email' => 'Read-only access could not be granted to that address.']);
        }
        $project->reviewers()->syncWithoutDetaching([$reviewer->id]);

        return back()->with('status', 'Read-only access granted.');
    }

    public function revoke(Request $request, string $id, int $reviewer): RedirectResponse
    {
        DB::transaction(function () use ($request, $id, $reviewer) {
            $project = ResearchProject::query()->whereKey($id)->where('user_id', $request->user()->id)->lockForUpdate()->firstOrFail();
            $project->reviews()->where('reviewer_id', $reviewer)->where('status', 'pending')->update([
                'status' => 'withdrawn', 'pending_key' => null, 'resolved_at' => now(),
            ]);
            $project->reviewers()->detach($reviewer);
        }, 3);

        return back()->with('status', 'Read-only access revoked.');
    }

    private function ownedProject(Request $request, string $id): ResearchProject
    {
        return ResearchProject::query()->whereKey($id)->where('user_id', $request->user()->id)->firstOrFail();
    }
}
