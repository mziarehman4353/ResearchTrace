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
  <a class="wordmark" href="{{ route('home') }}"><span class="brand-mark" aria-hidden="true"><i></i><i></i><i></i></span>ResearchTrace</a>
  <nav aria-label="Main navigation">
    <a href="{{ route('lab') }}">Virtual lab</a>
    <a href="{{ route('animation') }}">Animation</a>
    @auth
      @if (!auth()->user()->must_change_password)
        <a href="{{ route('dashboard') }}">@can('manage-researchers') Administration @else Workspace @endcan</a>
      @endif
      <form method="post" action="{{ route('logout') }}">@csrf<button class="nav-button">Sign out</button></form>
    @else
      <a href="{{ route('login') }}">Sign in</a>
      <a class="button primary" href="{{ route('register') }}">Register</a>
    @endauth
  </nav>
</header>
@yield('content')
@stack('scripts')
</body>
</html>