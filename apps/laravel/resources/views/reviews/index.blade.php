@extends('layout')
@section('title', 'Review center · ResearchTrace')
@section('content')
<main class="admin-page institute-page">
  <a class="return-link" href="{{ route('dashboard') }}">← Research dashboard</a>
  <header class="institute-banner">
    <div><p class="dashboard-affiliation">FKI · Research evaluation</p><h1>Review center</h1><p>Assess submitted research, document evidence-based feedback and follow the decisions on your own studies.</p></div>
  </header>
  <nav class="review-tabs" aria-label="Review queue">
    <a href="{{ route('reviews.index', ['direction' => 'assigned']) }}" @if($direction === 'assigned') aria-current="page" @endif>Assigned to me <strong>{{ $assignedCount }} pending</strong></a>
    <a href="{{ route('reviews.index', ['direction' => 'submitted']) }}" @if($direction === 'submitted') aria-current="page" @endif>My submitted studies <strong>{{ $submittedCount }} pending</strong></a>
  </nav>
  <section class="surface" aria-labelledby="review-list-heading">
    <div class="review-list-heading"><h2 id="review-list-heading">{{ $direction === 'assigned' ? 'Assigned evaluations' : 'Submitted evaluations' }}</h2>
      <form method="get" action="{{ route('reviews.index') }}" class="review-filter">
        <input type="hidden" name="direction" value="{{ $direction }}"><label>Status <select name="status"><option value="">All decisions and requests</option>@foreach (\App\Models\ResearchReview::STATUSES as $key => $label)<option value="{{ $key }}" @selected($status === $key)>{{ $label }}</option>@endforeach</select></label><button class="button">Filter</button>
      </form>
    </div>
    @forelse ($reviews as $review)
      <article class="review-queue-row">
        <div class="review-queue-main">
          <div class="project-meta"><span class="review-status review-{{ $review->status }}">{{ \App\Models\ResearchReview::STATUSES[$review->status] }}</span><span>Revision {{ $review->submitted_revision }}</span>@if($review->isOverdue())<span class="review-overdue">Overdue</span>@endif @if($review->project->revision !== $review->submitted_revision)<span>Newer revision available</span>@endif</div>
          <h3><a href="{{ route('reviews.show', $review->id) }}">{{ $review->snapshot['title'] }}</a></h3>
          <p>{{ $direction === 'assigned' ? 'Researcher: '.$review->project->owner->name : 'Reviewer: '.$review->reviewer->name }}</p>
          <p class="attachment-hint">{{ count($review->snapshot['resources'] ?? []) }} linked records · Submitted {{ $review->created_at->format('j M Y') }} @if($review->due_date) · Due {{ $review->due_date->format('j M Y') }} @endif</p>
        </div>
        <a class="button {{ $review->isPending() && $direction === 'assigned' ? 'primary' : '' }}" href="{{ route('reviews.show', $review->id) }}">{{ $review->isPending() && $direction === 'assigned' ? 'Evaluate study' : 'View evaluation' }}</a>
      </article>
    @empty
      <div class="review-empty"><h3>No matching evaluations</h3><p>{{ $direction === 'assigned' ? 'When a researcher submits an evaluation request to you, it will appear here.' : 'Open a ready research project to request evaluation from an authorized reviewer.' }}</p><a class="button" href="{{ route('dashboard') }}">Go to dashboard</a></div>
    @endforelse
    @if ($reviews->hasPages())<nav class="review-pagination" aria-label="Review pages"><span>{{ $reviews->firstItem() }}–{{ $reviews->lastItem() }} of {{ $reviews->total() }}</span>@if($reviews->previousPageUrl())<a class="button" href="{{ $reviews->previousPageUrl() }}">Previous</a>@endif @if($reviews->nextPageUrl())<a class="button" href="{{ $reviews->nextPageUrl() }}">Next</a>@endif</nav>@endif
  </section>
</main>
@endsection
