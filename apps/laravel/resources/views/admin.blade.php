@extends('layout')
@section('title', 'Researcher administration · ResearchTrace')
@section('content')
<main class="admin-page">
  <div class="page-heading"><h1>Researchers</h1><span>{{ $researchers->total() }} accounts</span></div>
  @if (session('status'))<p class="feedback" role="status">{{ session('status') }}</p>@endif
  <div class="admin-grid">
    <section class="surface" aria-labelledby="researcher-list">
      <h2 id="researcher-list">Directory</h2>
      <div class="table-scroll"><table><thead><tr><th>Name</th><th>Email</th><th>Status</th></tr></thead>
      <tbody>
        @forelse ($researchers as $researcher)
          <tr><td>{{ $researcher->name }}</td><td>{{ $researcher->email }}</td><td>{{ $researcher->must_change_password ? 'Password setup pending' : 'Active' }}</td></tr>
        @empty
          <tr><td colspan="3">No researcher accounts yet.</td></tr>
        @endforelse
      </tbody></table></div>
      <nav class="pagination" aria-label="Directory pages">
        @if ($researchers->previousPageUrl())<a href="{{ $researchers->previousPageUrl() }}">Previous</a>@endif
        @if ($researchers->nextPageUrl())<a href="{{ $researchers->nextPageUrl() }}">Next</a>@endif
      </nav>
    </section>
    <section class="surface">
      <h2>Add researcher</h2>
      @include('errors')
      <form method="post" action="{{ route('researchers.store') }}">
        @csrf
        <label>Name <input name="name" autocomplete="off" required maxlength="120" value="{{ old('name') }}"></label>
        <label>Email <input name="email" type="email" required maxlength="254" value="{{ old('email') }}"></label>
        <label>Temporary password <input name="password" type="password" autocomplete="new-password" required minlength="12"></label>
        <button class="button primary">Create account</button>
      </form>
    </section>
  </div>
</main>
@endsection