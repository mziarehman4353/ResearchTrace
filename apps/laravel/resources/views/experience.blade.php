@extends('layout')
@section('title', ($animation ? 'Evidence in Motion' : 'Virtual lab').' · ResearchTrace')
@section('content')
@php($first = $scene['stations'][0])
<main class="experience" data-experience="{{ $animation ? 'animation' : 'lab' }}">
  <div class="experience-heading">
    <h1>{{ $animation ? 'Evidence in Motion' : 'Virtual lab' }}</h1>
    @if($walkthroughAvailable)<a class="button primary" href="{{ route('walkthrough') }}">Watch institution walkthrough</a>@endif
    <a class="button" data-companion href="{{ route($animation ? 'lab' : 'animation', ['study' => $scene['fixtureId']]) }}">{{ $animation ? 'Explore this station' : 'Watch this chapter' }} <span aria-hidden="true">↗</span></a>
  </div>
  <section class="exhibit-selection" aria-label="Choose a study">
    <div><p class="sample-meta">{{ $scene['fixtureId'] }} · {{ $scene['discipline'] }} · Synthetic example</p><h2>{{ $scene['studyTitle'] }}</h2></div>
    <form method="get" action="{{ route($animation ? 'animation' : 'lab') }}"><label for="exhibit-study">Research study</label><div class="exhibit-select-actions"><select id="exhibit-study" name="study">@foreach($studies as $study)<option value="{{ $study['id'] }}" @selected($study['id'] === $scene['fixtureId'])>{{ $study['title'] }}</option>@endforeach</select><button class="button primary">Explore</button></div></form>
  </section>
  <div class="experience-grid">
    <section class="experience-player" aria-label="{{ $animation ? 'Scientific animation' : 'Interactive lab scene' }}">
      @if (!$animation)
      <div class="campus-station-visual">
        @foreach($scene['stations'] as $index => $station)
          <img src="{{ asset('ui/campus/'.$station['room'].'.jpg') }}" alt="Research room for {{ $station['label'] }}" width="960" height="540" data-room-image="{{ $index }}" @unless($loop->first) hidden @endunless>
        @endforeach
        <span class="campus-station-label">Research facility · Study details alongside</span>
      </div>
      @else
      <div class="exhibit-stage">
        <div class="exhibit-camera">
          <div class="tour-stage">
            <div class="wall wall-left"></div><div class="wall wall-right"></div><div class="floor-grid"></div>
            @foreach ($scene['stations'] as $i => $station)
              <button type="button" class="island island-{{ $station['id'] }}" data-hotspot="{{ $i }}" aria-label="{{ $station['label'] }} station">
                @if ($station['id'] === 'dataset' && $scene['illustrative'])
                  <span class="bars" aria-hidden="true">
                    @foreach ($scene['values'] as $value)
                      <i class="above" style="height: {{ round(95 * $value / max(1, ...$scene['values'])) }}%"></i>
                    @endforeach
                  </span>
                @else
                  <span class="station-symbol" aria-hidden="true">{{ $station['symbol'] }}</span>
                @endif
              </button>
            @endforeach
            <span class="signal" aria-hidden="true"></span>
          </div>
        </div>
      </div>
      @endif
      @if ($animation)
      <div class="film-controls">
        <button class="button" type="button" data-play>Play</button>
        <input type="range" min="0" max="{{ $scene['duration'] }}" step="0.1" value="0" aria-label="Playback position" data-position>
        <output data-time>0:00 / 0:{{ $scene['duration'] }}</output>
      </div>
      @endif
      <div class="chapter-list" role="group" aria-label="{{ $animation ? 'Chapters' : 'Stations' }}">
        @foreach ($scene['stations'] as $i => $station)
          <button type="button" data-chapter="{{ $i }}" aria-pressed="{{ $i === 0 ? 'true' : 'false' }}">{{ $station['label'] }}</button>
        @endforeach
      </div>
    </section>
    <aside class="exhibit-notes" aria-live="polite">
      <p class="exhibit-ref" data-ref>{{ $first['ref'] }}</p>
      <h2 data-heading>{{ $first['label'] }}</h2>
      <p class="exhibit-caption" data-caption>{{ $first['caption'] }}</p>
      <p class="exhibit-record-detail" data-detail>{{ $first['detail'] }}</p>
    </aside>
  </div>
  <script type="application/json" data-presentation>{!! json_encode($scene, JSON_HEX_TAG | JSON_HEX_AMP | JSON_HEX_APOS | JSON_HEX_QUOT | JSON_THROW_ON_ERROR) !!}</script>
</main>
@endsection
@push('scripts')
<script type="module" src="{{ asset('ui/experience.js') }}"></script>
@endpush
