<?php

namespace App\Http\Middleware;

use Closure;
use Illuminate\Http\Request;
use Symfony\Component\HttpFoundation\Response;

class PrivateWorkspace
{
    public function handle(Request $request, Closure $next): Response
    {
        if ($request->user()->must_change_password) {
            return $request->expectsJson()
                ? response()->json(['message' => 'Set your password before continuing.'], 403)
                : redirect()->route('password.change');
        }

        $response = $next($request);
        $response->headers->set('Cache-Control', 'private, no-store');

        return $response;
    }
}