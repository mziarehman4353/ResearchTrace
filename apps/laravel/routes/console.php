<?php

use App\Http\Controllers\AccountController;
use App\Models\User;
use Illuminate\Console\Command;
use Illuminate\Support\Facades\Artisan;
use Illuminate\Support\Facades\Validator;
use Illuminate\Support\Str;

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