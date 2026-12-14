@extends('layout')
@section('title', 'Workspace · ResearchTrace')
@section('body-attributes')
data-workspace-mode="server"
data-workspace-profile="{{ auth()->id() }}"
data-workspace-name="{{ auth()->user()->name }}"
data-workspace-api="{{ route('projects.index') }}"
data-workspace-fixture="{{ route('workspace.asset', ['asset' => 'trace-example.json']) }}"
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
{!! $workspaceMarkup !!}
@endsection
@push('scripts')
<script type="module" src="{{ route('workspace.asset', ['asset' => 'src/app.js']) }}"></script>
@endpush