@extends('layout')
@section('title', $project->document['title'].' · ResearchTrace')
@section('content')
@php
  $trace = $project->document;
  $owner = (string) $project->user_id === (string) auth()->id();
@endphp
<main class="admin-page institute-page">
  <a class="return-link" href="{{ route('dashboard') }}">← Research dashboard</a>
  <header class="institute-banner">
    <div><p>{{ $owner ? 'Evidence review' : 'Read-only review' }} · Revision {{ $project->revision }} · {{ \App\Support\ResearchProgress::STAGES[\App\Support\ResearchProgress::stage($trace)] }}</p><h1>{{ $trace['title'] }}</h1></div>
    @if ($owner)
      <a class="button" href="{{ route('workspace', ['project' => $project->id]) }}">Open in editor</a>
    @endif
  </header>
  @if (session('status'))<p class="feedback" role="status">{{ session('status') }}</p>@endif
  @include('errors')
  <section class="surface formal-review-panel" aria-labelledby="formal-reviews-title">
    <h2 id="formal-reviews-title">Formal research evaluation</h2>
    @if ($owner)
      <p>Request a structured evaluation of a saved revision from an authorized researcher. The submitted research records and file checksums are captured with the request.</p>
      <div class="review-request-grid">
        <form method="post" action="{{ route('projects.share', $project->id) }}" class="review-request-form">
          @csrf
          <h3>Grant reviewer access</h3>
          <label>Researcher email <input name="email" type="email" autocomplete="off" placeholder="researcher@example.edu" required maxlength="254"></label>
          <button class="button">Grant read-only access</button>
        </form>
        <form method="post" action="{{ route('reviews.store', $project->id) }}" class="review-request-form">
          @csrf
          <input type="hidden" name="revision" value="{{ $project->revision }}">
          <h3>Request evaluation of revision {{ $project->revision }}</h3>
          @if (\App\Support\ResearchProgress::stage($trace) === 'ready' && \App\Support\ResearchProgress::ready($trace))
            <label>Assigned researcher <select name="reviewer_id" required><option value="">Choose an authorized reviewer</option>@foreach ($assignedReviewers as $reviewer)<option value="{{ $reviewer->id }}" @selected(old('reviewer_id') == $reviewer->id)>{{ $reviewer->name }} · {{ $reviewer->email }}</option>@endforeach</select></label>
            <label>Requested completion date (optional) <input name="due_date" type="date" min="{{ now()->toDateString() }}" value="{{ old('due_date') }}"></label>
            <label>Review instructions (optional) <textarea name="request_note" maxlength="2000" rows="3" placeholder="Areas of the study that need particular attention">{{ old('request_note') }}</textarea></label>
            <button class="button primary" @disabled($assignedReviewers->isEmpty())>Submit review request</button>
            @if($assignedReviewers->isEmpty())<p class="attachment-hint">Grant a researcher read-only access first.</p>@endif
          @else
            <p>Complete the four research milestones and mark the project Ready for review.</p>
            <a class="button" href="{{ route('workspace', ['project' => $project->id]) }}">Complete the research brief</a>
          @endif
        </form>
      </div>
    @else
      <p>Open an assigned evaluation to assess its submitted revision and provide feedback.</p>
    @endif
    @forelse ($reviewRequests as $reviewRequest)
      <article class="review-history-row">
        <div><span class="review-status review-{{ $reviewRequest->status }}">{{ \App\Models\ResearchReview::STATUSES[$reviewRequest->status] }}</span><h3>Revision {{ $reviewRequest->submitted_revision }} · {{ $reviewRequest->reviewer->name }}</h3><p>Submitted {{ $reviewRequest->created_at->format('j M Y') }}@if($reviewRequest->due_date) · Due {{ $reviewRequest->due_date->format('j M Y') }}@endif</p></div>
        <a class="button" href="{{ route('reviews.show', $reviewRequest->id) }}">{{ $reviewRequest->isPending() && !$owner ? 'Evaluate study' : 'View evaluation' }}</a>
      </article>
    @empty
      <p class="attachment-hint">No formal evaluation requests yet.</p>
    @endforelse
  </section>
  <section class="surface supporting-files" id="supporting-files" aria-labelledby="files-heading">
    <h2 id="files-heading">Supporting files</h2>
    <p>Datasets, protocols, publications and research material. Files are available to the project owner and authorized reviewers.</p>
    @if ($owner)
      <form method="post" enctype="multipart/form-data" action="{{ route('projects.files.store', $project->id) }}" class="attachment-form">
        @csrf
        <label>Choose file <input type="file" name="file" accept=".pdf,.csv,.txt,.xlsx,.docx,.json,.zip" required></label>
        <label>File description <input name="description" maxlength="500" placeholder="e.g. Anonymized dataset and data dictionary" value="{{ old('description') }}"></label>
        <p class="attachment-hint">PDF, CSV, TXT, XLSX, DOCX, JSON or ZIP · Up to 2 MB per file</p>
        <button class="button primary">Upload supporting file</button>
      </form>
    @endif
    @forelse ($files as $file)
      <article class="attachment-entry">
        <div><h3><a href="{{ route('projects.files.download', [$project->id, $file->id]) }}">{{ $file->filename }}</a></h3><p>{{ $file->description }}</p><p class="attachment-hint">{{ number_format($file->size / 1024, 1) }} KB · {{ $file->created_at->format('j M Y') }}</p><details><summary>File checksum</summary><code>{{ $file->sha256 }}</code></details></div>
        <div class="intro-actions"><a class="button" href="{{ route('projects.files.download', [$project->id, $file->id]) }}">Download</a>
        @if ($owner)<form method="post" action="{{ route('projects.files.destroy', [$project->id, $file->id]) }}" onsubmit="return confirm('Remove this supporting file?')">@csrf @method('DELETE')<button class="button">Remove</button></form>@endif</div>
      </article>
    @empty
      <p>No supporting files have been uploaded.</p>
    @endforelse
  </section>
  @include('partials.research-evidence', ['trace' => $trace])
</main>
@endsection
