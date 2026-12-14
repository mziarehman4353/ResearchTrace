<?php

namespace App\Http\Controllers;

use App\Models\User;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Str;
use Illuminate\View\View;

class ResearcherController extends Controller
{
    public function index(): View
    {
        return view('admin', ['researchers' => User::query()->where('role', User::RESEARCHER)->orderBy('name')->orderBy('id')->paginate(15)]);
    }

    public function store(Request $request): RedirectResponse
    {
        $request->merge(['email' => Str::lower($request->string('email')->toString())]);
        $validated = $request->validate([
            'name' => 'required|string|max:120',
            'email' => 'required|email|max:254|unique:users,email',
            'password' => ['required', 'string', 'min:12', AccountController::passwordLength(...)],
        ]);
        $researcher = new User($validated);
        $researcher->forceFill(['role' => User::RESEARCHER, 'must_change_password' => true])->save();

        return redirect()->route('researchers.index')->with('status', 'Researcher account created.');
    }
}