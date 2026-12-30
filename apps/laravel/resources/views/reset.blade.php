@extends('layout')
@section('title', 'Reset password · ResearchTrace')
@push('head')
<meta name="referrer" content="no-referrer">
@endpush
@section('content')
<main class="account-page">
  <section class="account-card">
    <h1>Reset password</h1>
    <p>Use at least 12 characters and at most 72 bytes.</p>
    <p><a href="{{ route('password.request') }}">Request another link</a></p>
    @include('errors')
    <form method="post" action="{{ route('password.update') }}">
      @csrf
      <input type="hidden" name="token" value="{{ $token }}">
      <label>Email <input name="email" type="email" autocomplete="username" required value="{{ old('email', $email) }}"></label>
      <label>New password <input name="password" type="password" autocomplete="new-password" minlength="12" required></label>
      <label>Confirm password <input name="password_confirmation" type="password" autocomplete="new-password" minlength="12" required></label>
      <button class="button primary">Reset password</button>
    </form>
  </section>
</main>
@endsection
