@extends('layout')
@section('title', 'Institution walkthrough · ResearchTrace')
@section('content')
<main class="experience walkthrough-page" data-walkthrough>
  <header class="walkthrough-heading">
    <div><p class="walkthrough-affiliation">Universitas Muhammadiyah Surakarta · FKI</p><h1>Inside the ResearchTrace Institute</h1><p>Follow the research team from reception to the lab, then see how they present their findings.</p></div>
    <a class="button" href="{{ route('lab') }}">Explore the virtual lab</a>
  </header>
  <div class="walkthrough-layout">
    <section class="walkthrough-player" aria-label="Campus walkthrough video">
      <video controls playsinline preload="metadata" @if($posterAvailable) poster="{{ route('presentation.asset', 'walkthrough-poster') }}" @endif data-walkthrough-video>
        <source src="{{ route('presentation.asset', 'walkthrough') }}" type="video/mp4">
        @if($captionsAvailable)<track kind="captions" srclang="en" label="English" src="{{ route('presentation.asset', 'walkthrough-captions') }}">@endif
      </video>
      <div class="walkthrough-player-footer"><span data-walkthrough-active>{{ $chapters[0]['title'] }}</span><a href="{{ route('presentation.asset', 'walkthrough') }}" download="ResearchTrace-Walkthrough.mp4">Download MP4</a></div>
    </section>
    <aside class="walkthrough-chapters" aria-label="Walkthrough chapters">
      <h2>Visit the institution</h2>
      @foreach ($chapters as $chapter)
        <button type="button" class="walkthrough-chapter" data-seek="{{ $chapter['start'] }}" @if($loop->first) aria-current="true" @endif>
          <time>{{ gmdate('i:s', (int) $chapter['start']) }}</time><span>{{ $chapter['title'] }}</span>
        </button>
      @endforeach
    </aside>
  </div>
  <div class="walkthrough-details">
    <section class="surface"><h2>Research campus</h2><p>The virtual institute draws on the architecture of UMS Campus 2. Choose a chapter to visit a research room or take the full tour.</p><a class="button" href="https://www.ums.ac.id/lokasi">Visit the official UMS campus tour</a></section>
    <section class="surface"><h2>Explore the research</h2><p>Open an FKI study to examine its sources, methods and findings in the virtual lab.</p><a class="button primary" href="{{ route('research.examples') }}">Browse FKI sample studies</a></section>
  </div>
  <section class="surface walkthrough-transcript"><details><summary>Read the full walkthrough transcript</summary>@foreach($chapters as $chapter)<h3>{{ $chapter['title'] }} · {{ gmdate('i:s', (int) $chapter['start']) }}</h3><p>{{ $chapter['caption'] }}</p>@endforeach</details></section>
</main>
@endsection
@push('scripts')
<script type="module" src="{{ asset('ui/presentation.js') }}"></script>
@endpush
