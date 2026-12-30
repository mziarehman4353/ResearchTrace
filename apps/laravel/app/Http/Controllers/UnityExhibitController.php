<?php

namespace App\Http\Controllers;

use App\Models\ResearchProject;
use App\Models\User;
use App\Support\JakartaStudy;
use App\Support\FkiProjects;
use App\Support\UnityExhibit;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\RedirectResponse;
use Illuminate\Http\Request;

class UnityExhibitController extends Controller
{
    public function index(FkiProjects $samples): JsonResponse
    {
        return response()->json(['schemaVersion' => 1, 'exhibits' => [[
            'projectId' => JakartaStudy::EXHIBIT_ID,
            'title' => 'Jakarta air-quality study',
            'path' => route('unity.exhibits.jakarta', absolute: false),
        ], ...array_map(fn ($sample) => [
            'projectId' => $sample['id'], 'title' => $sample['trace']['title'],
            'path' => route('unity.exhibits.sample', ['id' => $sample['id']], absolute: false),
        ], $samples->all())]]);
    }

    public function sample(string $id, FkiProjects $samples, UnityExhibit $exhibit): JsonResponse
    {
        $sample = $samples->find($id);
        $snapshot = $exhibit->fromDocument($id, 1, $sample['trace']);
        $snapshot['records'][5]['fields'][0]['value'] = 'Synthetic FKI sample catalog';

        return response()->json($snapshot);
    }

    public function jakarta(UnityExhibit $exhibit, JakartaStudy $study): JsonResponse
    {
        return response()->json($exhibit->jakarta($study->trace()));
    }

    public function project(Request $request, string $id, UnityExhibit $exhibit): JsonResponse
    {
        $token = $request->bearerToken();
        abort_unless(is_string($token) && strlen($token) === 64, 401, 'A project access token is required.');
        $project = ResearchProject::query()->find($id);
        abort_unless($project?->unity_token_hash && $project->unity_token_expires_at?->isFuture()
            && hash_equals($project->unity_token_hash, hash('sha256', $token))
            && User::query()->whereKey($project->user_id)->where('role', User::RESEARCHER)
                ->where('must_change_password', false)->exists(), 404);

        return response()->json($exhibit->fromDocument($project->id, $project->revision, $project->document))
            ->header('Cache-Control', 'private, no-store');
    }

    public function issue(Request $request, string $id): RedirectResponse
    {
        $token = bin2hex(random_bytes(32));
        $this->owned($request, $id)->forceFill([
            'unity_token_hash' => hash('sha256', $token),
            'unity_token_expires_at' => now()->addHours(2),
        ])->save();

        return redirect()->route('dashboard')->with('unity_access', [
            'url' => route('unity.exhibits.project', $id), 'token' => $token,
        ]);
    }

    public function revoke(Request $request, string $id): RedirectResponse
    {
        $this->owned($request, $id)->forceFill(['unity_token_hash' => null, 'unity_token_expires_at' => null])->save();

        return redirect()->route('dashboard')->with('status', 'Unity access revoked.');
    }

    private function owned(Request $request, string $id): ResearchProject
    {
        return ResearchProject::query()->whereKey($id)->where('user_id', $request->user()->id)->firstOrFail();
    }
}
