@extends('layout')
@section('title', 'Research dashboard · ResearchTrace')
@section('content')
<main class="admin-page institute-page">
  <header class="institute-banner">
    <div><p class="dashboard-affiliation">FKI · Researcher workspace</p><h1>Research dashboard</h1><p>Welcome, {{ auth()->user()->name }}. Plan studies, build evidence records and prepare research for review.</p></div>
    <div class="intro-actions">
      <a class="button primary" href="{{ route('workspace', ['new' => 1]) }}">New project</a>
      <a class="button" href="{{ route('workspace') }}">Open project editor</a>
      <a class="button" href="{{ route('reviews.index') }}">Review center @if($pendingReviews)({{ $pendingReviews }} pending)@endif</a>
    </div>
  </header>
  @if (session('status'))<p class="feedback" role="status">{{ session('status') }}</p>@endif
  @if ($access = session('unity_access'))
    <section class="surface exhibit-connection" aria-label="Unity connection">
      <h2>Unity connection</h2>
      <p>In Unity, enter the institution and choose <strong>Tab → Study connection</strong>. Paste both values and select <strong>Refresh exhibit</strong>. This token expires in two hours and is shown once.</p>
      <label>Exhibit URL <input readonly autocomplete="off" value="{{ $access['url'] }}"></label>
      <label>Read-only token <input readonly autocomplete="off" value="{{ $access['token'] }}"></label>
    </section>
  @endif
  @include('errors')
  <section class="dashboard-metrics" aria-label="Project summary">
    <a href="{{ route('dashboard') }}"><span>All projects</span><strong>{{ $projectCount }}</strong></a>
    @foreach (\App\Support\ResearchProgress::STAGES as $key => $label)
      <a href="{{ route('dashboard', ['stage' => $key]) }}"><span>{{ $label }}</span><strong>{{ $stageCounts->get($key, 0) }}</strong></a>
    @endforeach
  </section>
  <div class="admin-grid institute-grid">
    <section class="surface" aria-labelledby="projects-heading">
      <h2 id="projects-heading">Your projects</h2>
      <form method="get" action="{{ route('dashboard') }}" class="project-filters" aria-label="Filter projects">
        <label>Search <input type="search" name="q" value="{{ $query }}" maxlength="160" placeholder="Title, question or keyword"></label>
        <label>Stage <select name="stage"><option value="">All stages</option>@foreach (\App\Support\ResearchProgress::STAGES as $key => $label)<option value="{{ $key }}" @selected($stage === $key)>{{ $label }}</option>@endforeach</select></label>
        <button class="button">Filter</button>
        @if ($query !== '' || $stage !== '')<a class="button" href="{{ route('dashboard') }}">Clear</a>@endif
      </form>
      <p class="project-filter-count">{{ $owned->count() }} of {{ $projectCount }} projects</p>
      @forelse ($owned as $project)
        @php($trace = $project->document)
        @php($projectStage = \App\Support\ResearchProgress::stage($trace))
        @php($checklist = \App\Support\ResearchProgress::checklist($trace))
        @php($completed = count(array_filter($checklist)))
        <article class="project-entry">
          <div class="project-meta"><span class="stage-pill stage-{{ $projectStage }}">{{ \App\Support\ResearchProgress::STAGES[$projectStage] }}</span>@if (filled($trace['discipline'] ?? null))<span>{{ $trace['discipline'] }}</span>@endif</div>
          <h3><a href="{{ route('projects.review', $project->id) }}">{{ $project->document['title'] }}</a></h3>
          @if (filled($trace['question'] ?? null))<p class="project-question">{{ \Illuminate\Support\Str::limit($trace['question'], 150) }}</p>@endif
          <div class="project-readiness"><progress max="4" value="{{ $completed }}" aria-label="Research milestones complete"></progress><span>{{ $completed }}/4 milestones</span></div>
          @if($project->reviews->isNotEmpty())
            @php($currentReviews = $project->reviews->where('submitted_revision', $project->revision))
            <div class="project-review-summary">
              @forelse ($currentReviews->countBy('status') as $decision => $count)
                <span class="review-status review-{{ $decision }}">{{ $count }} {{ \App\Models\ResearchReview::STATUSES[$decision] }}</span>
              @empty <span class="attachment-hint">Earlier revision evaluated · current revision has no evaluation.</span> @endforelse
              <a href="{{ route('projects.review', $project->id) }}#formal-reviews-title">Review history ({{ $project->reviews->count() }})</a>
            </div>
          @endif
          <p>{{ count($project->document['resources'] ?? []) }} linked records · Revision {{ $project->revision }}
            · Updated <time datetime="{{ $project->updated_at->toAtomString() }}">{{ $project->updated_at->format('j M Y H:i') }}</time></p>
          <div class="intro-actions project-actions">
            <a class="button" href="{{ route('workspace', ['project' => $project->id]) }}">Open in editor</a>
            <a class="button" href="{{ route('projects.review', $project->id) }}">Review evidence</a>
            <form method="post" action="{{ route('projects.unity.issue', $project->id) }}">
              @csrf
              <button class="button primary">{{ $project->unity_token_expires_at?->isFuture() ? 'Replace Unity token' : 'Connect to Unity' }}</button>
            </form>
          </div>
          <details>
            <summary>Manage read-only access</summary>
            <form method="post" action="{{ route('projects.share', $project->id) }}">
              @csrf
              <label>Researcher email <input name="email" type="email" autocomplete="off" maxlength="254" required></label>
              <button class="button">Grant access</button>
            </form>
            @foreach ($project->reviewers as $reviewer)
              <form method="post" action="{{ route('projects.revoke', [$project->id, $reviewer->id]) }}">
                @csrf
                @method('DELETE')
                <span>{{ $reviewer->name }} ({{ $reviewer->email }})</span>
                <button class="button">Revoke access</button>
              </form>
            @endforeach
          </details>
          <details>
            <summary>Unity access</summary>
            <p>{{ $project->unity_token_expires_at?->isFuture() ? 'This project has an active read-only exhibit token.' : 'Connect to Unity to generate a read-only exhibit token.' }}</p>
            @if ($project->unity_token_expires_at?->isFuture())
              <form method="post" action="{{ route('projects.unity.revoke', $project->id) }}">
                @csrf
                @method('DELETE')
                <button class="button">Revoke Unity access</button>
              </form>
            @endif
          </details>
        </article>
      @empty
        <p>{{ $projectCount ? 'No projects match the selected filters.' : 'Start with a research question, save a draft, or add a sample project.' }}</p>
        @unless($projectCount)<a class="button primary" href="{{ route('workspace', ['new' => 1]) }}">Create your first project</a>@endunless
      @endforelse
    </section>
    <div>
      <section class="surface review-center-card">
        <h2>Review center</h2>
        <p><strong>{{ $pendingReviews }}</strong> pending assigned {{ \Illuminate\Support\Str::plural('evaluation', $pendingReviews) }}</p>
        <div class="intro-actions"><a class="button primary" href="{{ route('reviews.index', ['direction' => 'assigned']) }}">Assigned reviews</a><a class="button" href="{{ route('reviews.index', ['direction' => 'submitted']) }}">My submitted studies</a></div>
      </section>
      <section class="surface">
        <h2>Shared with you</h2>
        @forelse ($shared as $project)
          <p><a href="{{ route('projects.review', $project->id) }}">{{ $project->document['title'] }}</a> · Read-only</p>
        @empty
          <p>No projects have been shared with you.</p>
        @endforelse
      </section>
      <section class="surface">
        <h2>FKI research collection</h2>
        <p>Five synthetic research examples with datasets, experiments, claims and linked evidence for learning and review.</p>
        <div class="intro-actions">
          <a class="button" href="{{ route('research.examples') }}">Browse sample projects</a>
          <form method="post" action="{{ route('projects.samples') }}">@csrf<button class="button primary">Add all five samples</button></form>
        </div>
      </section>
      <section class="surface">
        <h2>Jakarta example study</h2>
        <p>Explore synthetic data provenance, evidence links, and the HMM comparison in a private project.</p>
        <form method="post" action="{{ route('projects.demo') }}">
          @csrf
          <button class="button">Add Jakarta study</button>
        </form>
      </section>
    </div>
  </div>
</main>
@endsection
