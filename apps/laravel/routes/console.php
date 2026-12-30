<?php

use App\Http\Controllers\AccountController;
use App\Models\User;
use Illuminate\Console\Command;
use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Crypt;
use Illuminate\Support\Facades\Password;
use Illuminate\Support\Facades\Validator;
use Illuminate\Support\Str;

Artisan::command('researchtrace:reset-link {email}', function () {
    if (config('app.env') !== 'local' || config('mail.default') !== 'log') {
        $this->error('Only available with local log mail.');
        return Command::FAILURE;
    }

    $user = User::where('email', Str::lower(trim($this->argument('email'))))->first();
    $stored = $user ? Cache::get('local-reset:'.$user->id) : null;
    if ($stored) {
        $url = Crypt::decryptString($stored);
        if (Password::tokenExists($user, basename(parse_url($url, PHP_URL_PATH)))) {
            $this->line($url);
            return Command::SUCCESS;
        }
    }

    $this->error('No active link. Check the account email and request a new link.');
    return Command::FAILURE;
})->purpose('Read a pending local password reset privately');

Artisan::command('researchtrace:admin', function () {
    $name = trim((string) $this->ask('Administrator name'));
    $email = Str::lower(trim((string) $this->ask('Administrator email')));
    $password = (string) $this->secret('Password (at least 12 characters)');
    $validator = Validator::make(compact('name', 'email', 'password'), [
        'name' => 'required|string|max:120',
        'email' => 'required|email|max:254|unique:users,email',
        'password' => ['required', 'string', 'min:12', AccountController::passwordLength(...)],
    ]);
    if ($validator->fails()) {
        foreach ($validator->errors()->all() as $message) {
            $this->error($message);
        }

        return Command::FAILURE;
    }

    $admin = new User($validator->validated());
    $admin->forceFill(['role' => User::ADMIN])->save();
    $this->info('Administrator created.');

    return Command::SUCCESS;
})->purpose('Create an administrator with a password entered privately');
