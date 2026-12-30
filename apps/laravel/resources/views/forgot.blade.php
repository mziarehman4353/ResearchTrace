@extends('layout')
@section('title', 'Forgot password · ResearchTrace')
@section('content')
<main class="account-page">
  <section class="account-card">
    <h1>Forgot password</h1>
    @php($localMail = config('app.env') === 'local' && config('mail.default') === 'log')
    @if ($localMail)
      <p>Local mode saves the link on this computer. After requesting it, run this command privately in the Laravel folder using your account email.</p>
      <p><code>php artisan researchtrace:reset-link your@email.com</code></p>
    @else
      <p>Enter your account email. Check your inbox and spam folder for a link valid for {{ config('auth.passwords.users.expire') }} minutes.</p>
    @endif
    @if (session('status'))<p class="feedback" role="status">{{ session('status') }}</p>@endif
    @include('errors')
    <form method="post" action="{{ route('password.email') }}">
      @csrf
      <label>Email <input name="email" type="email" autocomplete="username" required value="{{ old('email') }}"></label>
      <button class="button primary">{{ $localMail ? 'Create local reset link' : 'Send reset link' }}</button>
    </form>
    <p><a href="{{ route('login') }}">Back to sign in</a></p>
  </section>
</main>
@endsection
