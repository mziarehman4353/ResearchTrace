@extends('layout')
@section('title', 'Sign in · ResearchTrace')
@section('content')
<main class="account-page">
  <section class="account-card">
    <h1>Sign in</h1>
    @if (session('status'))<p class="feedback" role="status">{{ session('status') }}</p>@endif
    @include('errors')
    <form method="post" action="{{ route('login.store') }}">
      @csrf
      <label>Email <input name="email" type="email" autocomplete="username" required value="{{ old('email') }}"></label>
      <label>Password <input name="password" type="password" autocomplete="current-password" required></label>
      <button class="button primary">Sign in</button>
    </form>
    <div class="account-links"><a href="{{ route('password.request') }}">Forgot password?</a><a href="{{ route('register') }}">Create account</a></div>
  </section>
</main>
@endsection