<?php

namespace App\Http\Controllers;

use App\Models\User;
use Illuminate\Auth\Events\PasswordReset;
use Illuminate\Auth\Notifications\ResetPassword;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Crypt;
use Illuminate\Support\Facades\Password;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Symfony\Component\Mailer\Exception\TransportExceptionInterface;

class RecoveryController extends Controller
{
    public function send(Request $request): RedirectResponse
    {
        $email = Str::lower($request->validate(['email' => 'required|email|max:254'])['email']);
        if (config('app.env') === 'local' && config('mail.default') === 'log') {
            Password::sendResetLink(['email' => $email], function (User $user, string $token) {
                $url = (new ResetPassword($token))->toMail($user)->actionUrl;
                Cache::put('local-reset:'.$user->id, Crypt::encryptString($url),
                    now()->addMinutes(config('auth.passwords.users.expire')));
            });

            return back()->with('status', 'Local mode uses a private reset link. No email was sent.');
        }

        if (in_array(config('mail.default'), ['log', 'array'], true)) {
            return back()->withErrors(['email' => 'Email delivery is unavailable. Contact the administrator.']);
        }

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
