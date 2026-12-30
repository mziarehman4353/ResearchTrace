@php
  $records = collect($trace['resources'] ?? [])->keyBy('id');
  $labels = ['source' => 'Source', 'license' => 'License', 'authors' => 'Authors', 'locator' => 'Publication reference',
    'statement' => 'Claim', 'method' => 'Method', 'configuration' => 'Configuration', 'result' => 'Result',
    'datasetId' => 'Dataset', 'claimId' => 'Claim record', 'sourceId' => 'Evidence source',
    'relationship' => 'Relationship', 'limitation' => 'Limitation'];
@endphp
@if ($records->isNotEmpty())
  <nav class="review-index" aria-label="Linked records">
    @foreach ($records as $record)<a href="#record-{{ $record['id'] }}">{{ $record['title'] }}</a>@endforeach
  </nav>
@endif
<section class="surface" aria-labelledby="research-question-heading">
  <h2 id="research-question-heading">Research question</h2>
  <p>{{ filled($trace['question']) ? $trace['question'] : 'Research question has not been recorded yet.' }}</p>
  <dl>
    @foreach (['discipline' => 'Discipline', 'abstract' => 'Abstract / objective', 'keywords' => 'Keywords', 'targetDate' => 'Target date', 'claim' => 'Claim', 'relationship' => 'Evidence relationship', 'limitation' => 'Limitation', 'dataset' => 'Dataset', 'source' => 'Source', 'method' => 'Method', 'configuration' => 'Configuration', 'result' => 'Result'] as $field => $label)
      @if (filled($trace[$field] ?? null))<dt><strong>{{ $label }}</strong></dt><dd>{{ $trace[$field] }}</dd>@endif
    @endforeach
  </dl>
</section>
<h2>Linked records</h2>
@forelse ($records as $record)
  <article class="surface review-record" id="record-{{ $record['id'] }}">
    <h3>{{ $record['title'] }}</h3><p>{{ ucfirst($record['kind']) }}</p>
    <dl>
      @foreach ($labels as $field => $label)
        @if (filled($record[$field] ?? null))
          <dt><strong>{{ $label }}</strong></dt><dd>
            @if (str_ends_with($field, 'Id'))
              @if ($linked = $records->get($record[$field]))<a href="#record-{{ $linked['id'] }}">{{ $linked['title'] }}</a>@else Unavailable record @endif
            @else {{ $record[$field] }} @endif
          </dd>
        @endif
      @endforeach
    </dl>
  </article>
@empty
  <p>No linked records yet.</p>
@endforelse
