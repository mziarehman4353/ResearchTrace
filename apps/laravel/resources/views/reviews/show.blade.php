@extends('layout')
@section('title', 'Research evaluation · ResearchTrace')
@section('content')
@php($trace = $review->snapshot)
<main class="admin-page institute-page evaluation-page">
  <a class="return-link" href="{{ route('reviews.index', ['direction' => $isOwner ? 'submitted' : 'assigned']) }}">← Review center</a>
  <header class="institute-banner">
    <div><p class="dashboard-affiliation">Evaluation · Submitted revision {{ $review->submitted_revision }}</p><h1>{{ $trace['title'] }}</h1><p>{{ $review->project->owner->name }} · Reviewer {{ $review->reviewer->name }}</p></div>
    <div class="evaluation-header-actions"><span class="review-status review-{{ $review->status }}">{{ \App\Models\ResearchReview::STATUSES[$review->status] }}</span>@if($review->isOverdue())<span class="review-status review-changes_requested">Overdue</span>@endif @if(!$review->isPending())<button type="button" class="button review-print" onclick="window.print()">Print evaluation</button>@endif</div>
  </header>
  @if(session('status'))<p class="feedback" role="status">{{ session('status') }}</p>@endif
  @include('errors')
  <section class="surface review-snapshot-context">
    <div><h2>Submitted research snapshot</h2><p>Submitted {{ $review->created_at->format('j M Y H:i') }}@if($review->due_date) · Due {{ $review->due_date->format('j M Y') }}@endif</p></div>
    <a class="button" href="{{ route('projects.review', $review->research_project_id) }}">Current project</a>
    @if($review->project->revision !== $review->submitted_revision)<p class="snapshot-notice">The current project is revision {{ $review->project->revision }}. This evaluation applies to revision {{ $review->submitted_revision }} only.</p>@endif
    @if(filled($review->request_note))<div><h3>Researcher's review instructions</h3><p class="review-text">{{ $review->request_note }}</p></div>@endif
  </section>
  <div class="evaluation-layout">
    <div class="evaluation-evidence">
      <section class="surface supporting-files">
        <h2>Submitted supporting files</h2>
        <p>Checksums and file details captured with the evaluation request.</p>
        @forelse ($review->file_manifest as $file)
          <article class="attachment-entry"><div><h3>{{ $file['filename'] }}</h3><p>{{ $file['description'] }}</p><p class="attachment-hint">{{ number_format($file['size']/1024, 1) }} KB</p><details><summary>Submitted checksum</summary><code>{{ $file['sha256'] }}</code></details></div>
            @if(in_array($file['id'], $availableFiles, true))<a class="button" href="{{ route('projects.files.download', [$review->research_project_id, $file['id']]) }}">Download</a>@else<span class="attachment-hint">File removed from current project</span>@endif
          </article>
        @empty<p>No supporting files were included at submission.</p>@endforelse
      </section>
      @include('partials.research-evidence', ['trace' => $trace])
    </div>
    <aside class="surface evaluation-panel" aria-labelledby="evaluation-heading">
      <h2 id="evaluation-heading">Evaluation</h2>
      @if ($review->isPending() && !$isOwner)
        <p>Assess each criterion using the submitted research and explain the final decision.</p>
        <form method="post" action="{{ route('reviews.decide', $review->id) }}" class="evaluation-form">
          @csrf
          @foreach (\App\Models\ResearchReview::CRITERIA as $key => $label)
          <label>{{ $label }}<select name="ratings[{{ $key }}]" required><option value="">Select rating</option>@foreach (\App\Models\ResearchReview::RATINGS as $score => $rating)<option value="{{ $score }}" @selected(old('ratings.'.$key) == $score)>{{ $score }} · {{ $rating }}</option>@endforeach</select></label>
          @endforeach
          <label>Decision <select name="decision" required><option value="">Choose decision</option><option value="approved" @selected(old('decision') === 'approved')>Approve submitted revision</option><option value="changes_requested" @selected(old('decision') === 'changes_requested')>Request changes</option></select></label>
          <label>Written feedback <textarea name="feedback" maxlength="4000" rows="7" required placeholder="Explain the evidence, strengths and specific improvements needed.">{{ old('feedback') }}</textarea></label>
          <button class="button primary">Submit evaluation</button>
          <p class="attachment-hint">The submitted decision and ratings are retained in review history.</p>
        </form>
      @elseif ($review->isPending())
        <p>Awaiting evaluation from {{ $review->reviewer->name }}.</p>
        <form method="post" action="{{ route('reviews.withdraw', $review->id) }}">@csrf<button class="button">Withdraw request</button></form>
      @elseif ($review->status === 'withdrawn')
        <p>This request was withdrawn on {{ $review->resolved_at?->format('j M Y H:i') }}.</p>
      @else
        <span class="review-status review-{{ $review->status }}">{{ \App\Models\ResearchReview::STATUSES[$review->status] }}</span>
        <p>Evaluated {{ $review->resolved_at?->format('j M Y H:i') }}</p>
        <dl class="evaluation-ratings">
          @foreach (\App\Models\ResearchReview::CRITERIA as $key => $label)
            <dt>{{ $label }}</dt><dd><strong>{{ $review->ratings[$key] }}/4</strong> · {{ \App\Models\ResearchReview::RATINGS[$review->ratings[$key]] }}</dd>
          @endforeach
        </dl>
        <h3>Written feedback</h3><p class="review-text">{{ $review->feedback }}</p>
        @if($isOwner && $review->status === 'changes_requested')<a class="button primary" href="{{ route('workspace', ['project' => $review->research_project_id]) }}">Revise research project</a>@endif
      @endif
    </aside>
  </div>
</main>
@endsection
