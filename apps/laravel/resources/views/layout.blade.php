<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
  <title>@yield('title', 'ResearchTrace')</title>
  <link rel="stylesheet" href="{{ asset('ui/site.css') }}">
  @stack('head')
</head>
<body @yield('body-attributes')>
<header class="site-header">
  <div class="institution-brand">
    <a class="ums-mark" href="https://www.ums.ac.id/" aria-label="Universitas Muhammadiyah Surakarta"><img src="{{ asset('ui/ums/ums-logo.png') }}" alt="Universitas Muhammadiyah Surakarta" width="160" height="63"></a>
    <a class="wordmark" href="{{ route('home') }}"><span>ResearchTrace<small>FKI Research Portal</small></span></a>
  </div>
  <nav aria-label="Main navigation">
    <a href="{{ route('research.examples') }}">Research collection</a>
    <a href="{{ route('lab') }}">Virtual lab</a>
    <a href="{{ route('animation') }}">Guided studies</a>
    @auth
      @if (!auth()->user()->must_change_password)
        <a href="{{ route('dashboard') }}">@can('manage-researchers') Administration @else Dashboard @endcan</a>
        @can('manage-projects')<a href="{{ route('reviews.index') }}">Review center</a>@endcan
      @endif
      <form method="post" action="{{ route('logout') }}">@csrf<button class="nav-button">Sign out</button></form>
    @else
      <a href="{{ route('login') }}">Sign in</a>
      <a class="button primary" href="{{ route('register') }}">Create account</a>
    @endauth
  </nav>
</header>
@yield('content')
<footer class="institution-footer"><span>ResearchTrace Institute</span><a href="https://fki.ums.ac.id/">Fakultas Komunikasi dan Informatika (FKI)</a><a href="https://www.ums.ac.id/">Universitas Muhammadiyah Surakarta</a></footer>
@stack('scripts')
</body>
</html>
