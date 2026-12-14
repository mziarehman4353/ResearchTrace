<?php

namespace App\Http\Controllers;

use App\Models\ResearchProject;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Validator;
use Illuminate\Validation\Rule;
use Illuminate\Validation\ValidationException;

class ProjectController extends Controller
{
    private const RELATIONSHIPS = ['Supports', 'Contradicts', 'Provides context'];

    private const RECORD_FIELDS = [
        'dataset' => ['source', 'license'],
        'publication' => ['authors', 'locator'],
        'claim' => ['statement'],
        'run' => ['method', 'configuration', 'result', 'datasetId'],
        'evidence' => ['limitation', 'relationship', 'claimId', 'sourceId'],
    ];

    public function index(Request $request): JsonResponse
    {
        return response()->json(ResearchProject::query()
            ->where('user_id', $request->user()->id)
            ->latest('updated_at')->get()
            ->map(fn (ResearchProject $project) => $project->workspaceDocument()));
    }

    public function save(Request $request, string $id): JsonResponse
    {
        $input = $request->validate([
            'revision' => 'required|integer|min:0|max:2147483646',
            'trace' => 'required|array',
            'trace.title' => 'required|string|max:160',
            'trace.question' => 'required|string|max:2000',
            'trace.claim' => 'required|string|max:2000',
            'trace.relationship' => ['required', Rule::in(self::RELATIONSHIPS)],
            'trace.limitation' => 'nullable|string|max:2000',
            'trace.dataset' => 'required|string|max:160',
            'trace.source' => 'required|string|max:2000',
            'trace.method' => 'required|string|max:2000',
            'trace.configuration' => 'required|string|max:2000',
            'trace.result' => 'required|string|max:2000',
            'trace.resources' => 'sometimes|array|list|max:100',
            'trace.resources.*.id' => 'required|uuid|distinct',
            'trace.resources.*.kind' => ['required', Rule::in(array_keys(self::RECORD_FIELDS))],
            'trace.resources.*.title' => 'required|string|max:160',
        ]);
        $document = array_intersect_key($input['trace'], array_flip([
            'title', 'question', 'claim', 'relationship', 'limitation', 'dataset', 'source', 'method', 'configuration', 'result',
        ]));
        $document['limitation'] ??= '';
        $document['resources'] = $this->validateRecords($request->input('trace.resources', []));
        $revision = (int) $input['revision'];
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

    private function validateRecords(array $records): array
    {
        $kindById = array_column($records, 'kind', 'id');

        return array_map(function (array $record) use ($kindById) {
            $rules = [];
            foreach (self::RECORD_FIELDS[$record['kind']] as $field) {
                $rules[$field] = $field === 'limitation' ? 'nullable|string|max:2000' : 'required|string|max:2000';
            }
            $details = Validator::make($record, $rules)->validate();
            if ($record['kind'] === 'run' && ($kindById[$details['datasetId']] ?? null) !== 'dataset') {
                throw ValidationException::withMessages(['trace.resources' => 'Every run must reference a dataset in this project.']);
            }
            if ($record['kind'] === 'evidence' && (
                ($kindById[$details['claimId']] ?? null) !== 'claim'
                || !in_array($kindById[$details['sourceId']] ?? null, ['dataset', 'publication', 'run'], true)
                || !in_array($details['relationship'], self::RELATIONSHIPS, true)
            )) {
                throw ValidationException::withMessages(['trace.resources' => 'Every evidence link needs a claim, a source, and a valid relationship.']);
            }

            return [...array_intersect_key($record, array_flip(['id', 'kind', 'title'])), ...$details];
        }, $records);
    }
}