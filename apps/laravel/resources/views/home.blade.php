@extends('layout')
@section('title', 'ResearchTrace Institute | FKI Research Collection')
@section('content')
<main class="landing">
  <section class="intro" aria-labelledby="intro-title">
    <div class="intro-copy">
      <p class="affiliation">Universitas Muhammadiyah Surakarta · FKI</p>
      <h1 id="intro-title">ResearchTrace Institute</h1>
      <p>Explore research from communication and informatics. Open a study to see the data, methods and evidence behind each finding.</p>
      @php($workspaceUrl = auth()->check() ? (auth()->user()->must_change_password ? route('password.change') : route('dashboard')) : route('register'))
      <div class="intro-actions">
        <a class="button" href="{{ route('research.examples') }}">Browse research <span aria-hidden="true">&rarr;</span></a>
        <a class="workspace-link" href="{{ $workspaceUrl }}">@auth Open workspace @else Start a study @endauth</a>
      </div>
    </div>
    @if ($walkthroughAvailable)
    <div class="walkthrough-hero">
      <video controls playsinline preload="none" @if($walkthroughPosterAvailable) poster="{{ route('presentation.asset', 'walkthrough-poster') }}" @endif aria-label="ResearchTrace institution walkthrough">
        <source src="{{ route('presentation.asset', 'walkthrough') }}" type="video/mp4">
        @if($walkthroughCaptionsAvailable)<track kind="captions" srclang="en" label="English" src="{{ route('presentation.asset', 'walkthrough-captions') }}">@endif
      </video>
      <div class="walkthrough-hero-caption"><div><strong>Inside the ResearchTrace Institute</strong><span>A guided tour from reception to the research showcase</span></div><a class="button" href="{{ route('walkthrough') }}">Explore chapters</a></div>
    </div>
  </section>
  <section class="interactive-preview" aria-label="Interactive research record preview">
    <div class="interactive-preview-copy"><h2>Follow the evidence</h2><p>Can we predict tomorrow&rsquo;s air quality in Jakarta? Follow a sample study from the first question to the results.</p><a class="button" href="{{ route('lab') }}">Explore the virtual lab</a></div>
    @endif
    <div class="tour" data-tour aria-label="Interactive research lab introduction">
      <div class="tour-stage" aria-hidden="true">
        <div class="wall wall-left"></div><div class="wall wall-right"></div><div class="floor-grid"></div>
        <div class="island island-question"><div class="station-symbol">?</div></div>
        <div class="island island-dataset"><div class="bars"><i></i><i></i><i></i><i></i></div></div>
        <div class="island island-run"><div class="station-symbol run-mark"><i></i><i></i></div></div>
        <div class="island island-evidence"><div class="station-symbol evidence-mark">&#10003;</div></div>
        <span class="signal"></span>
      </div>
      <div class="tour-controls">
        <div class="stations" role="group" aria-label="Research stations">
          <button type="button" data-station="0" aria-pressed="true">Question</button>
          <button type="button" data-station="1" aria-pressed="false">Dataset</button>
          <button type="button" data-station="2" aria-pressed="false">Experiment</button>
          <button type="button" data-station="3" aria-pressed="false">Evidence</button>
        </div>
        <button class="play-button" type="button" data-play aria-label="Pause tour"><span aria-hidden="true">&#8545;</span></button>
      </div>
      <p class="tour-caption" data-caption>{{ $captions[0] }}</p>
      <script type="application/json" data-captions>{!! json_encode($captions, JSON_HEX_TAG | JSON_HEX_AMP | JSON_HEX_APOS | JSON_HEX_QUOT | JSON_THROW_ON_ERROR) !!}</script>
    </div>
  </section>
  @if($walkthroughAvailable)
  <section class="campus-directory" aria-labelledby="campus-directory-heading">
    <div class="campus-directory-heading"><div><p class="campus-directory-kicker">Campus directory</p><h2 id="campus-directory-heading">Research facilities</h2></div><a class="button" href="{{ route('walkthrough') }}">View full campus tour</a></div>
    <div class="campus-room-grid">
      @foreach ([['workspace','Research Workspace','Research briefs and project planning',2],['dataset','Dataset Discovery','Datasets, sources and provenance',3],['evidence','Evidence & Publication Library','Claims and supporting publications',4],['experiment','Experimental Research Lab','Methods, runs and scientific instruments',5],['showcase','Research Showcase','Present findings and evidence',6],['datacenter','Datacenter','Research delivery and live connections',7]] as [$image,$title,$description,$chapter])
      <a class="campus-room-card" href="{{ route('walkthrough', ['chapter' => $chapter]) }}"><img src="{{ asset('ui/campus/'.$image.'.jpg') }}" alt="" width="960" height="540" loading="lazy"><div><h3>{{ $title }}</h3><p>{{ $description }}</p></div></a>
      @endforeach
    </div>
  </section>
  @endif
  <section class="visit-resources" aria-label="Visitor resources">
    <div>
      <h2>Visit the institute</h2>
      <p>Explore a study at your own pace or follow a guided visit through the lab.</p>
    </div>
    <div class="intro-actions">
      @if ($filmAvailable)
        <a class="button" data-panel="institute-film" href="{{ route('presentation.asset', 'film') }}">Watch the institute film</a>
      @endif
      @if ($windowsAvailable)
        <a class="button" href="{{ route('presentation.asset', 'windows') }}">Download the Windows app</a>
      @endif
      <a class="button" href="https://www.ums.ac.id/lokasi">Visit UMS online</a>
    </div>
  </section>
  @if ($filmAvailable)
    <dialog class="film-dialog" id="institute-film" aria-labelledby="film-heading">
      <form method="dialog"><button class="button">Close</button></form>
      <h2 id="film-heading">Inside the institute</h2>
      <video controls playsinline preload="none" data-film="{{ route('presentation.asset', 'film') }}" aria-label="ResearchTrace narrated film"></video>
      <a class="button" href="{{ route('animation') }}">Follow the study</a>
    </dialog>
  @endif
</main>
@endsection
@push('scripts')
<script type="module" src="{{ asset('ui/tour.js') }}"></script>
<script type="module" src="{{ asset('ui/presentation.js') }}"></script>
@endpush
