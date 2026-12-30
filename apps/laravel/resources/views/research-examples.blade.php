@extends('layout')
@section('title', 'FKI sample research · ResearchTrace')
@section('content')
<main class="admin-page institute-page">
  <header class="institute-banner">
    <div><h1>FKI research collection</h1><p>Five illustrated student research projects spanning informatics, information systems, artificial intelligence, networks and communication. All datasets, findings and publications in this collection are synthetic examples.</p></div>
    @auth
      @can('manage-projects')
      <form method="post" action="{{ route('projects.samples') }}">@csrf<button class="button primary">Add all five to my workspace</button></form>
      @endcan
    @else
      <a class="button primary" href="{{ route('register') }}">Create a research workspace</a>
    @endauth
  </header>
  <div class="sample-grid">
    @foreach ($samples as $sample)
      @php($trace = $sample['trace'])
      <article class="surface sample-card" id="{{ $sample['id'] }}">
        <div class="sample-meta"><span>{{ $sample['discipline'] }}</span><span>{{ $sample['id'] }}</span></div>
        <h2>{{ $trace['title'] }}</h2>
        <p>{{ $trace['question'] }}</p>
        <dl><dt>Dataset</dt><dd>{{ $trace['dataset'] }}</dd><dt>Illustrative result</dt><dd>{{ $trace['result'] }}</dd><dt>Limitations</dt><dd>{{ $trace['limitation'] }}</dd></dl>
        <details><summary>Inspect research evidence ({{ count($trace['resources']) }} records)</summary>
          <dl><dt>Source</dt><dd>{{ $trace['source'] }}</dd><dt>Method</dt><dd>{{ $trace['method'] }}</dd><dt>Configuration</dt><dd>{{ $trace['configuration'] }}</dd><dt>Claim</dt><dd>{{ $trace['claim'] }}</dd><dt>Evidence relationship</dt><dd>{{ $trace['relationship'] }}</dd></dl>
        </details>
        <div class="intro-actions">
          @auth
            @can('manage-projects')
              <form method="post" action="{{ route('projects.samples') }}">@csrf<input type="hidden" name="sample" value="{{ $sample['id'] }}"><button class="button primary">Add to workspace</button></form>
            @endcan
          @endauth
          <a class="button primary" href="{{ route('lab', ['study' => $sample['id']]) }}">Explore study in virtual lab</a>
          <a class="button" href="{{ route('animation', ['study' => $sample['id']]) }}">Guided study</a>
        </div>
        <details><summary>Open in the Windows app</summary><p>Enter the institute and choose Tab → FKI sample studies. Select {{ $trace['title'] }}.</p><a href="{{ route('unity.exhibits.sample', ['id' => $sample['id']]) }}">View read-only exhibit data</a></details>
      </article>
    @endforeach
  </div>
</main>
@endsection
