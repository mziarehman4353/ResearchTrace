<?php

namespace App\Http\Controllers;

use App\Models\ResearchProject;
use App\Support\ResearchTraceDocument;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;

class ProjectController extends Controller
{
    public function index(Request $request): JsonResponse
    {
        return response()->json(ResearchProject::query()
            ->where('user_id', $request->user()->id)
            ->latest('updated_at')->get()
            ->map(fn (ResearchProject $project) => $project->workspaceDocument()));
    }

    public function save(Request $request, string $id, ResearchTraceDocument $documents): JsonResponse
    {
        ['revision' => $revision, 'document' => $document] = $documents->validate($request->all());
        $userId = $request->user()->id;

        if ($revision === 0) {
            try {
                $project = new ResearchProject;
                $project->forceFill(['id' => $id, 'user_id' => $userId, 'revision' => 1, 'document' => $document])->save();
            } catch (UniqueConstraintViolationException) {
                abort(409, 'This project ID is unavailable.');
            }
        } else {
            $updated = ResearchProject::query()->whereKey($id)->where('user_id', $userId)
                ->where('revision', $revision)
                ->update(['document' => json_encode($document, JSON_THROW_ON_ERROR), 'revision' => $revision + 1]);
            $this->requireWrite($updated, $id, $userId);
        }

        return response()->json(['revision' => $revision + 1], $revision === 0 ? 201 : 200);
    }

    public function destroy(Request $request, string $id): JsonResponse
    {
        $revision = $request->validate(['revision' => 'required|integer|min:1'])['revision'];
        $userId = $request->user()->id;
        $deleted = ResearchProject::query()->whereKey($id)->where('user_id', $userId)->where('revision', $revision)->delete();
        $this->requireWrite($deleted, $id, $userId);

        return response()->json(null, 204);
    }

    private function requireWrite(int $affected, string $id, int $userId): void
    {
        if ($affected === 1) {
            return;
        }
        abort_unless(ResearchProject::query()->whereKey($id)->where('user_id', $userId)->exists(), 404);
        abort(409, 'This project changed. Reload before editing again.');
    }
}
