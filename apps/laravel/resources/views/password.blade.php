@extends('layout')
@section('title', 'Set your password · ResearchTrace')
@section('content')
<main class="account-page">
  <section class="account-card">
    <h1>Set your password</h1>
    @include('errors')
    <form method="post" action="{{ route('password.store') }}">
      @csrf
      <label>Current password <input name="current_password" type="password" autocomplete="current-password" required></label>
      <label>New password <input name="password" type="password" autocomplete="new-password" minlength="12" required></label>
      <label>Confirm password <input name="password_confirmation" type="password" autocomplete="new-password" minlength="12" required></label>
      <button class="button primary">Save password</button>
    </form>
  </section>
</main>
@endsection