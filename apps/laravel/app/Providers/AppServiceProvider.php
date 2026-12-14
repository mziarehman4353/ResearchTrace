<?php

namespace App\Providers;

use App\Models\User;
use Illuminate\Auth\Notifications\ResetPassword;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;

class AppServiceProvider extends ServiceProvider
{
    public function register(): void {}

    public function boot(): void
    {
        Gate::define('manage-researchers', fn (User $user) => $user->role === User::ADMIN);
        Gate::define('manage-projects', fn (User $user) => $user->role === User::RESEARCHER);
        ResetPassword::createUrlUsing(fn (User $user, string $token) => rtrim(config('app.url'), '/').route(
            'password.reset', ['token' => $token, 'email' => $user->email], absolute: false,
        ));
    }
}