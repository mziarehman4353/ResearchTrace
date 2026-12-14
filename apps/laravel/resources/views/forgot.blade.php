@extends('layout')
@section('title', 'Forgot password · ResearchTrace')
@section('content')
<main class="account-page">
  <section class="account-card">
    <h1>Forgot password</h1>
    @if (session('status'))<p class="feedback" role="status">{{ session('status') }}</p>@endif
    @include('errors')
    <form method="post" action="{{ route('password.email') }}">
      @csrf
      <label>Email <input name="email" type="email" autocomplete="username" required value="{{ old('email') }}"></label>
      <button class="button primary">Send reset link</button>
    </form>
    <p><a href="{{ route('login') }}">Back to sign in</a></p>
  </section>
</main>
@endsection