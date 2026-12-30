<?php

use App\Http\Controllers\AccountController;
use App\Http\Controllers\ProjectController;
use App\Http\Controllers\RecoveryController;
use App\Http\Controllers\ResearcherController;
use App\Http\Controllers\ResearchDashboardController;
use App\Http\Controllers\ResearchFileController;
use App\Http\Controllers\ResearchReviewController;
use App\Http\Controllers\UnityExhibitController;
use App\Http\Middleware\PrivateWorkspace;
use App\Support\Presentation;
use App\Support\JakartaStudy;
use App\Support\FkiProjects;
use App\Support\UnityExhibit;
use App\Support\WorkspaceAssets;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\Facades\Route;

Route::get('/', fn (Presentation $presentation, JakartaStudy $study, UnityExhibit $exhibit) =>
    view('home', [
        'captions' => array_column($presentation->data($study, $exhibit)['stations'], 'caption'),
        'filmAvailable' => $presentation->artifact('film') !== null,
        'walkthroughAvailable' => $presentation->walkthroughChapters() !== [],
        'walkthroughPosterAvailable' => $presentation->artifact('walkthrough-poster') !== null,
        'walkthroughCaptionsAvailable' => $presentation->artifact('walkthrough-captions') !== null,
        'windowsAvailable' => $presentation->artifact('windows') !== null,
    ]))->name('home');
Route::get('/presentation/{asset}', function (string $asset, Presentation $presentation) {
    $path = $presentation->artifact($asset);
    abort_if($path === null, 404);

    return match ($asset) {
        'film', 'walkthrough' => response()->file($path, ['Content-Type' => 'video/mp4']),
        'walkthrough-poster' => response()->file($path, ['Content-Type' => 'image/jpeg']),
        'walkthrough-captions' => response()->file($path, ['Content-Type' => 'text/vtt; charset=UTF-8']),
        'windows' => response()->download($path, 'ResearchTrace-Windows-x64.zip'),
    };
})->whereIn('asset', ['film', 'windows', 'walkthrough', 'walkthrough-poster', 'walkthrough-captions'])->name('presentation.asset');
Route::get('/walkthrough', function (Presentation $presentation) {
    $chapters = $presentation->walkthroughChapters();
    abort_if($chapters === [], 404);
    return view('walkthrough', ['chapters' => $chapters, 'posterAvailable' => $presentation->artifact('walkthrough-poster') !== null, 'captionsAvailable' => $presentation->artifact('walkthrough-captions') !== null]);
})->name('walkthrough');
Route::get('/lab', fn (\Illuminate\Http\Request $request, Presentation $presentation, JakartaStudy $study, UnityExhibit $exhibit, FkiProjects $samples) =>
    view('experience', [...$presentation->experience($study, $exhibit, $samples, $request->query('study', JakartaStudy::EXHIBIT_ID)), 'animation' => false]))->name('lab');
Route::get('/research-examples', fn (FkiProjects $samples) => view('research-examples', ['samples' => $samples->all()]))->name('research.examples');
Route::get('/animation', fn (\Illuminate\Http\Request $request, Presentation $presentation, JakartaStudy $study, UnityExhibit $exhibit, FkiProjects $samples) =>
    view('experience', [...$presentation->experience($study, $exhibit, $samples, $request->query('study', JakartaStudy::EXHIBIT_ID)), 'animation' => true]))->name('animation');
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
        Route::get('/dashboard', fn (ResearchDashboardController $dashboard, \Illuminate\Http\Request $request) =>
            Gate::allows('manage-researchers') ? redirect()->route('researchers.index') : $dashboard->index($request))
            ->middleware('can:access-dashboard')->name('dashboard');
        Route::middleware('can:manage-researchers')->group(function () {
            Route::get('/admin/researchers', [ResearcherController::class, 'index'])->name('researchers.index');
            Route::post('/admin/researchers', [ResearcherController::class, 'store'])->name('researchers.store');
        });

        Route::middleware('can:manage-projects')->group(function () {
            Route::get('/reviews', [ResearchReviewController::class, 'index'])->name('reviews.index');
            Route::get('/reviews/{review}', [ResearchReviewController::class, 'show'])->whereUuid('review')->name('reviews.show');
            Route::post('/reviews/{review}/decision', [ResearchReviewController::class, 'decide'])->whereUuid('review')->middleware('throttle:15,1')->name('reviews.decide');
            Route::post('/reviews/{review}/withdraw', [ResearchReviewController::class, 'withdraw'])->whereUuid('review')->name('reviews.withdraw');
            Route::post('/workspace/projects/{id}/reviews', [ResearchReviewController::class, 'store'])->whereUuid('id')->middleware('throttle:15,1')->name('reviews.store');
            Route::post('/workspace/demo', [ResearchDashboardController::class, 'addDemo'])->name('projects.demo');
            Route::post('/workspace/fki-samples', [ResearchDashboardController::class, 'addSamples'])->name('projects.samples');
            Route::post('/workspace/projects/{id}/unity-access', [UnityExhibitController::class, 'issue'])
                ->whereUuid('id')->middleware('throttle:10,1')->name('projects.unity.issue');
            Route::delete('/workspace/projects/{id}/unity-access', [UnityExhibitController::class, 'revoke'])
                ->whereUuid('id')->name('projects.unity.revoke');
            Route::get('/workspace/projects/{id}/review', [ResearchDashboardController::class, 'review'])->whereUuid('id')->name('projects.review');
            Route::post('/workspace/projects/{id}/files', [ResearchFileController::class, 'store'])->whereUuid('id')->middleware('throttle:15,1')->name('projects.files.store');
            Route::get('/workspace/projects/{id}/files/{file}', [ResearchFileController::class, 'download'])->whereUuid('id')->whereUuid('file')->name('projects.files.download');
            Route::delete('/workspace/projects/{id}/files/{file}', [ResearchFileController::class, 'destroy'])->whereUuid('id')->whereUuid('file')->name('projects.files.destroy');
            Route::post('/workspace/projects/{id}/reviewers', [ResearchDashboardController::class, 'share'])
                ->whereUuid('id')->middleware('throttle:10,1')->name('projects.share');
            Route::delete('/workspace/projects/{id}/reviewers/{reviewer}', [ResearchDashboardController::class, 'revoke'])
                ->whereUuid('id')->whereNumber('reviewer')->name('projects.revoke');
            Route::get('/workspace', fn (WorkspaceAssets $assets) => view('workspace', ['workspaceMarkup' => $assets->markup()]))->name('workspace');
            Route::get('/workspace/projects', [ProjectController::class, 'index'])->name('projects.index');
            Route::put('/workspace/projects/{id}', [ProjectController::class, 'save'])->whereUuid('id');
            Route::delete('/workspace/projects/{id}', [ProjectController::class, 'destroy'])->whereUuid('id');
        });
    });
});
