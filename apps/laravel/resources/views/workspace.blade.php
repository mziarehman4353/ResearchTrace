@extends('layout')
@section('title', 'Workspace · ResearchTrace')
@section('body-attributes')
data-workspace-mode="server"
data-workspace-profile="{{ auth()->id() }}"
data-workspace-name="{{ auth()->user()->name }}"
data-workspace-api="{{ route('projects.index') }}"
data-workspace-fixture="{{ route('workspace.asset', ['asset' => 'trace-example.json']) }}"
data-workspace-samples="{{ route('workspace.asset', ['asset' => 'fki-projects.json']) }}"
data-workspace-review="{{ route('projects.review', '__project__') }}"
@endsection
@push('head')
<meta name="csrf-token" content="{{ csrf_token() }}">
<link rel="stylesheet" href="{{ route('workspace.asset', ['asset' => 'styles.css']) }}">
<style>
.profiles, .install { display: none; }
.workspace .sidebar > .sidebar-heading { margin-top: 0; }
</style>
@endpush
@section('content')
<span id="connection" hidden></span>
<header class="workspace-banner institute-banner">
  <div><a class="return-link" href="{{ route('dashboard') }}">← Research dashboard</a>
    <h1>Project editor</h1><p>Plan your research, save a draft, and build the evidence trail at your own pace.</p>
  </div>
  <a id="workspace-review" class="button" hidden>Review &amp; supporting files</a>
</header>
{!! $workspaceMarkup !!}
@endsection
@push('scripts')
<script type="module" src="{{ route('workspace.asset', ['asset' => 'src/app.js']) }}"></script>
@endpush
