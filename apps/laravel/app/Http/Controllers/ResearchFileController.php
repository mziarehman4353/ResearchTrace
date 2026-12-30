<?php

namespace App\Http\Controllers;

use App\Models\ResearchProject;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Symfony\Component\HttpFoundation\HeaderUtils;

class ResearchFileController extends Controller
{
    public function store(Request $request, string $id): RedirectResponse
    {
        $project = $this->owned($request, $id);
        $input = $request->validate([
            'file' => 'required|file|max:2048|mimes:pdf,csv,txt,xlsx,docx,json,zip|extensions:pdf,csv,txt,xlsx,docx,json,zip',
            'description' => 'nullable|string|max:500',
        ]);
        $file = $input['file'];
        $bytes = $file->get();
        abort_if($bytes === false, 422, 'The uploaded supporting file could not be read.');
        $filename = mb_substr(preg_replace('/[\x00-\x1F\x7F\/\\\\]/u', '_', $file->getClientOriginalName()) ?? '', 0, 255);
        $project->files()->create([
            'filename' => $filename ?: 'supporting-file', 'description' => $input['description'] ?? '',
            'size' => strlen($bytes), 'sha256' => hash('sha256', $bytes), 'contents' => base64_encode($bytes),
        ]);

        return redirect()->route('projects.review', $id)->with('status', 'Supporting file added.');
    }

    public function download(Request $request, string $id, string $file): Response
    {
        $userId = $request->user()->id;
        $project = ResearchProject::query()->whereKey($id)->where(fn ($query) => $query->where('user_id', $userId)
            ->orWhereHas('reviewers', fn ($reviewers) => $reviewers->whereKey($userId)))->firstOrFail();
        $attachment = $project->files()->whereKey($file)->firstOrFail();
        $bytes = base64_decode($attachment->contents, true);
        abort_unless($bytes !== false && hash_equals($attachment->sha256, hash('sha256', $bytes)), 500, 'Supporting file integrity check failed.');

        return response($bytes, 200, [
            'Content-Type' => 'application/octet-stream', 'X-Content-Type-Options' => 'nosniff', 'Cache-Control' => 'private, no-store',
            'Content-Disposition' => HeaderUtils::makeDisposition('attachment', $attachment->filename, 'supporting-file'),
        ]);
    }

    public function destroy(Request $request, string $id, string $file): RedirectResponse
    {
        $this->owned($request, $id)->files()->whereKey($file)->firstOrFail()->delete();

        return redirect()->route('projects.review', $id)->with('status', 'Supporting file removed.');
    }

    private function owned(Request $request, string $id): ResearchProject
    {
        return ResearchProject::query()->whereKey($id)->where('user_id', $request->user()->id)->firstOrFail();
    }
}
