@extends('layout')
@section('title', 'Create account · ResearchTrace')
@section('content')
<main class="account-page">
  <section class="account-card">
    <h1>Create account</h1>
    @include('errors')
    <form method="post" action="{{ route('register.store') }}">
      @csrf
      <label>Name <input name="name" autocomplete="name" maxlength="120" required value="{{ old('name') }}"></label>
      <label>Email <input name="email" type="email" autocomplete="username" maxlength="254" required value="{{ old('email') }}"></label>
      <label>Password <input name="password" type="password" autocomplete="new-password" minlength="12" required></label>
      <label>Confirm password <input name="password_confirmation" type="password" autocomplete="new-password" minlength="12" required></label>
      <button class="button primary">Create researcher account</button>
    </form>
    <p><a href="{{ route('login') }}">Already have an account? Sign in</a></p>
  </section>
</main>
@endsection