@extends('layout')
@section('content')
<main class="landing">
  <section class="intro" aria-labelledby="intro-title">
    <div class="intro-copy">
      <h1 id="intro-title">Follow the evidence.</h1>
      <div class="intro-actions">
        <a class="button primary" href="{{ route('lab') }}">Enter virtual lab <span aria-hidden="true">?</span></a>
        <a class="button" href="{{ route('animation') }}">Watch animation</a>
      </div>
    </div>
    <div class="tour" data-tour aria-label="Interactive research lab introduction">
      <div class="tour-stage" aria-hidden="true">
        <div class="wall wall-left"></div><div class="wall wall-right"></div><div class="floor-grid"></div>
        <div class="island island-question"><div class="station-symbol">?</div></div>
        <div class="island island-dataset"><div class="bars"><i></i><i></i><i></i><i></i></div></div>
        <div class="island island-run"><div class="station-symbol run-mark"><i></i><i></i></div></div>
        <div class="island island-evidence"><div class="station-symbol evidence-mark">âœ“</div></div>
        <span class="signal"></span>
      </div>
      <div class="tour-controls">
        <div class="stations" role="group" aria-label="Research stations">
          <button type="button" data-station="0" aria-pressed="true">Question</button>
          <button type="button" data-station="1" aria-pressed="false">Dataset</button>
          <button type="button" data-station="2" aria-pressed="false">Experiment</button>
          <button type="button" data-station="3" aria-pressed="false">Evidence</button>
        </div>
        <button class="play-button" type="button" data-play aria-label="Pause tour"><span aria-hidden="true">â…¡</span></button>
      </div>
      <p class="tour-caption" data-caption>{{ $fixture['project']['question'] }}</p>
      <script type="application/json" data-captions>{!! json_encode([
        $fixture['project']['question'],
        implode(' Â· ', $fixture['dataset']['observations']),
        'Threshold: '.$fixture['run']['threshold'],
        $fixture['claim']['text'],
      ], JSON_HEX_TAG | JSON_HEX_AMP | JSON_HEX_APOS | JSON_HEX_QUOT | JSON_THROW_ON_ERROR) !!}</script>
    </div>
  </section>
</main>
@endsection
@push('scripts')
<script type="module" src="{{ asset('ui/tour.js') }}"></script>
@endpush