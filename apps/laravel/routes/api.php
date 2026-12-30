<?php

use App\Http\Controllers\UnityExhibitController;
use Illuminate\Support\Facades\Route;

Route::middleware('throttle:60,1')->prefix('v1/exhibits')->group(function () {
    Route::get('/', [UnityExhibitController::class, 'index'])->name('unity.exhibits.index');
    Route::get('/jakarta', [UnityExhibitController::class, 'jakarta'])->name('unity.exhibits.jakarta');
    Route::get('/samples/{id}', [UnityExhibitController::class, 'sample'])->name('unity.exhibits.sample');
    Route::get('/projects/{id}', [UnityExhibitController::class, 'project'])->whereUuid('id')->name('unity.exhibits.project');
});
