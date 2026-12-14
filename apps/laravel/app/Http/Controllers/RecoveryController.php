<?php

namespace App\Http\Controllers;

use App\Models\User;
use Illuminate\Auth\Events\PasswordReset;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Password;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Symfony\Component\Mailer\Exception\TransportExceptionInterface;

class RecoveryController extends Controller
{
    public function send(Request $request): RedirectResponse
    {
        $email = Str::lower($request->validate(['email' => 'required|email|max:254'])['email']);
        try {
            Password::sendResetLink(['email' => $email]);
        } catch (TransportExceptionInterface) {
            Log::warning('ResearchTrace password reset email delivery failed.');
        }

        return back()->with('status', 'If an account uses that email, a reset link will be sent.');
    }

    public function reset(Request $request): RedirectResponse
    {
        $input = $request->validate([
            'email' => 'required|email|max:254',
            'token' => 'required|string|max:255',
            'password' => ['required', 'string', 'min:12', 'confirmed', AccountController::passwordLength(...)],
        ]);
        $input['email'] = Str::lower($input['email']);
        $status = Password::reset($input, function (User $user, string $password) {
            $user->forceFill(['password' => $password, 'must_change_password' => false]);
            $user->setRememberToken(Str::random(60));
            $user->save();
            event(new PasswordReset($user));
        });

        if ($status !== Password::PASSWORD_RESET) {
            throw ValidationException::withMessages(['email' => 'This reset link is invalid or expired. Request a new link.']);
        }

        return redirect()->route('login')->with('status', 'Password updated. Sign in with your new password.');
    }
}