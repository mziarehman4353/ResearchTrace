<?php

use App\Http\Controllers\AccountController;
use App\Http\Controllers\ProjectController;
use App\Http\Controllers\RecoveryController;
use App\Http\Controllers\ResearcherController;
use App\Http\Middleware\PrivateWorkspace;
use App\Support\Presentation;
use App\Support\WorkspaceAssets;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\Facades\Route;

Route::get('/', fn (WorkspaceAssets $assets) => view('home', ['fixture' => $assets->fixture()]))->name('home');
Route::get('/lab', fn (Presentation $presentation, WorkspaceAssets $assets) =>
    view('experience', ['scene' => $presentation->data($assets), 'animation' => false]))->name('lab');
Route::get('/animation', fn (Presentation $presentation, WorkspaceAssets $assets) =>
    view('experience', ['scene' => $presentation->data($assets), 'animation' => true]))->name('animation');
Route::get('/workspace-assets/{asset}', fn (WorkspaceAssets $assets, string $asset) => $assets->asset($asset))
    ->where('asset', '.*')->name('workspace.asset');

Route::middleware('guest')->group(function () {
    Route::view('/register', 'register')->name('register');
    Route::post('/register', [AccountController::class, 'register'])->middleware('throttle:5,1')->name('register.store');
    Route::view('/forgot-password', 'forgot')->name('password.request');
    Route::post('/forgot-password', [RecoveryController::class, 'send'])->middleware('throttle:5,1')->name('password.email');
    Route::get('/reset-password/{token}', fn (\Illuminate\Http\Request $request, string $token) => response()
        ->view('reset', ['token' => $token, 'email' => $request->string('email')])
        ->header('Cache-Control', 'no-store'))->name('password.reset');
    Route::post('/reset-password', [RecoveryController::class, 'reset'])->middleware('throttle:5,1')->name('password.update');
    Route::view('/sign-in', 'login')->name('login');
    Route::post('/sign-in', [AccountController::class, 'login'])->middleware('throttle:8,1')->name('login.store');
});

Route::middleware(['auth', 'auth.session'])->group(function () {
    Route::view('/set-password', 'password')->name('password.change');
    Route::post('/set-password', [AccountController::class, 'changePassword'])->middleware('throttle:8,1')->name('password.store');
    Route::post('/sign-out', [AccountController::class, 'logout'])->name('logout');

    Route::middleware(PrivateWorkspace::class)->group(function () {
        Route::get('/dashboard', fn () => redirect()->route(Gate::allows('manage-researchers') ? 'researchers.index' : 'workspace'))->name('dashboard');
        Route::middleware('can:manage-researchers')->group(function () {
            Route::get('/admin/researchers', [ResearcherController::class, 'index'])->name('researchers.index');
            Route::post('/admin/researchers', [ResearcherController::class, 'store'])->name('researchers.store');
        });

        Route::middleware('can:manage-projects')->group(function () {
            Route::get('/workspace', fn (WorkspaceAssets $assets) => view('workspace', ['workspaceMarkup' => $assets->markup()]))->name('workspace');
            Route::get('/workspace/projects', [ProjectController::class, 'index'])->name('projects.index');
            Route::put('/workspace/projects/{id}', [ProjectController::class, 'save'])->whereUuid('id');
            Route::delete('/workspace/projects/{id}', [ProjectController::class, 'destroy'])->whereUuid('id');
        });
    });
});