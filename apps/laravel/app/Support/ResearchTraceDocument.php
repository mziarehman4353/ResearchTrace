<?php

namespace App\Support;

use Illuminate\Support\Facades\Validator;
use Illuminate\Validation\Rule;
use Illuminate\Validation\ValidationException;

class ResearchTraceDocument
{
    private const RELATIONSHIPS = ['Supports', 'Contradicts', 'Provides context'];

    private const RECORD_FIELDS = [
        'dataset' => ['source', 'license'],
        'publication' => ['authors', 'locator'],
        'claim' => ['statement'],
        'run' => ['method', 'configuration', 'result', 'datasetId'],
        'evidence' => ['limitation', 'relationship', 'claimId', 'sourceId'],
    ];

    public function validate(array $payload): array
    {
        $stage = data_get($payload, 'trace.stage');
        $partial = in_array($stage, ['draft', 'active'], true);
        $detailRule = $partial ? 'nullable' : 'required';
        $input = Validator::make($payload, [
            'revision' => 'required|integer|min:0|max:2147483646',
            'trace' => 'required|array',
            'trace.title' => 'required|string|max:160',
            'trace.stage' => ['sometimes', 'required', Rule::in(array_keys(ResearchProgress::STAGES))],
            'trace.discipline' => 'nullable|string|max:100',
            'trace.abstract' => 'nullable|string|max:2000',
            'trace.keywords' => 'nullable|string|max:250',
            'trace.targetDate' => 'nullable|date_format:Y-m-d',
            'trace.question' => ($stage === 'draft' ? 'nullable' : 'required').'|string|max:2000',
            'trace.claim' => $detailRule.'|string|max:2000',
            'trace.relationship' => [$detailRule, Rule::in(self::RELATIONSHIPS)],
            'trace.limitation' => 'nullable|string|max:2000',
            'trace.dataset' => $detailRule.'|string|max:160',
            'trace.source' => $detailRule.'|string|max:2000',
            'trace.method' => $detailRule.'|string|max:2000',
            'trace.configuration' => $detailRule.'|string|max:2000',
            'trace.result' => $detailRule.'|string|max:2000',
            'trace.resources' => 'sometimes|array|list|max:100',
            'trace.resources.*.id' => 'required|uuid|distinct',
            'trace.resources.*.kind' => ['required', Rule::in(array_keys(self::RECORD_FIELDS))],
            'trace.resources.*.title' => 'required|string|max:160',
        ])->validate();
        $document = array_intersect_key($input['trace'], array_flip([
            'title', 'question', 'claim', 'relationship', 'limitation', 'dataset', 'source', 'method', 'configuration', 'result',
            'stage', 'discipline', 'abstract', 'keywords', 'targetDate',
        ]));
        foreach (['question', 'claim', 'relationship', 'limitation', 'dataset', 'source', 'method', 'configuration', 'result'] as $field) {
            $document[$field] ??= '';
        }
        // Validate the original fields against the rules for each resource kind.
        $document['resources'] = $this->validateRecords($payload['trace']['resources'] ?? []);
        if ($stage === 'ready' && !ResearchProgress::ready($document)) {
            throw ValidationException::withMessages(['trace.stage' => 'Complete the research brief, data, experiment, claim and evidence links, including limitations, before marking the project ready for review.']);
        }

        return ['revision' => (int) $input['revision'], 'document' => $document];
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
