<?php

namespace App\Http\Controllers;

use App\Models\User;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;

class AccountController extends Controller
{
    public function register(Request $request): RedirectResponse
    {
        $request->merge(['email' => Str::lower($request->string('email')->toString())]);
        $input = $request->validate([
            'name' => 'required|string|max:120',
            'email' => 'required|email|max:254|unique:users,email',
            'password' => ['required', 'string', 'min:12', 'confirmed', self::passwordLength(...)],
        ]);
        try {
            $user = User::create($input);
        } catch (UniqueConstraintViolationException) {
            throw ValidationException::withMessages(['email' => 'This email already has an account.']);
        }
        Auth::login($user);
        $request->session()->regenerate();

        return redirect()->route('workspace');
    }

    public function login(Request $request): RedirectResponse
    {
        $credentials = $request->validate(['email' => 'required|email|max:254', 'password' => 'required|string|max:255']);
        $credentials['email'] = Str::lower($credentials['email']);

        if (!Auth::attempt($credentials)) {
            throw ValidationException::withMessages(['email' => 'The email or password is incorrect.']);
        }

        $request->session()->regenerate();

        return redirect()->route('dashboard');
    }

    public function changePassword(Request $request): RedirectResponse
    {
        $validated = $request->validate([
            'current_password' => 'required|current_password',
            'password' => ['required', 'string', 'min:12', 'confirmed', 'different:current_password', self::passwordLength(...)],
        ]);
        $request->user()->forceFill(['password' => $validated['password'], 'must_change_password' => false])->save();
        $request->session()->regenerate();

        return redirect()->route('dashboard');
    }

    public function logout(Request $request): RedirectResponse
    {
        Auth::logout();
        $request->session()->invalidate();
        $request->session()->regenerateToken();

        return redirect()->route('home');
    }

    public static function passwordLength(string $attribute, mixed $value, \Closure $fail): void
    {
        if (is_string($value) && strlen($value) > 72) {
            $fail('Use a password of at most 72 bytes.');
        }
    }
}