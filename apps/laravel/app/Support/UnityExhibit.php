<?php

namespace App\Support;

class UnityExhibit
{
    private const LABELS = [
        'source' => 'Source', 'license' => 'License', 'authors' => 'Authors',
        'locator' => 'Publication reference', 'statement' => 'Claim', 'method' => 'Method',
        'configuration' => 'Configuration', 'result' => 'Results', 'datasetId' => 'Input dataset',
        'claimId' => 'Claim record', 'sourceId' => 'Evidence source', 'relationship' => 'Relationship',
        'limitation' => 'Limitations',
    ];

    public function jakarta(array $trace): array
    {
        $path = base_path('../../unity/ResearchTraceLab/Assets/ResearchTrace/Shared/Resources/JakartaStudy.json');
        $illustrations = json_decode(file_get_contents($path), true, flags: JSON_THROW_ON_ERROR);

        return [...$illustrations, ...$this->fromDocument(JakartaStudy::EXHIBIT_ID, $illustrations['revision'], $trace),
            'hasIllustrativeCharts' => true];
    }

    public function fromDocument(string $id, int $revision, array $trace): array
    {
        $resources = collect($trace['resources'] ?? [])->keyBy('id');
        $groups = ['Dataset' => [], 'Evidence' => [], 'Experiment' => []];
        $topic = ['dataset' => 'Dataset', 'publication' => 'Evidence', 'claim' => 'Evidence', 'evidence' => 'Evidence', 'run' => 'Experiment'];

        foreach ($resources as $record) {
            $lines = [];
            foreach (self::LABELS as $key => $label) {
                if (filled($record[$key] ?? null)) {
                    $value = str_ends_with($key, 'Id') ? ($resources[$record[$key]]['title'] ?? 'Unavailable record') : $record[$key];
                    $lines[] = "$label: $value";
                }
            }
            $groups[$topic[$record['kind']]][] = $this->field($record['title'], implode("\n", $lines));
        }

        $projectFields = [$this->field('Title', $trace['title']), $this->field('Question', $trace['question'])];
        if (isset($trace['stage'])) {
            $projectFields[] = $this->field('Stage', ResearchProgress::STAGES[$trace['stage']]);
        }
        foreach (['discipline' => 'Discipline', 'abstract' => 'Abstract', 'keywords' => 'Keywords', 'targetDate' => 'Target date'] as $key => $label) {
            if (filled($trace[$key] ?? null)) {
                $projectFields[] = $this->field($label, $trace[$key]);
            }
        }
        return [
            'schemaVersion' => 1, 'projectId' => $id, 'revision' => $revision, 'hasIllustrativeCharts' => false,
            'records' => [
                $this->station('Project', 'Research Project', $projectFields),
                $this->station('Dataset', 'Datasets', $groups['Dataset'] ?: [
                    $this->field(filled($trace['dataset']) ? $trace['dataset'] : 'Dataset', $trace['source']),
                ]),
                $this->station('Evidence', 'Scientific Evidence', $groups['Evidence'] ?: [
                    $this->field('Claim', $trace['claim']), $this->field('Relationship', $trace['relationship']),
                ]),
                $this->station('Experiment', 'Experiment Runs', $groups['Experiment'] ?: [
                    $this->field('Method', $trace['method']), $this->field('Configuration', $trace['configuration']),
                    $this->field('Results', $trace['result']),
                ]),
                $this->station('Showcase', 'Featured Research', [
                    $this->field('Study', $trace['title']), $this->field('Claim', $trace['claim']),
                ]),
                $this->station('Datacenter', 'Study Provenance', [
                    $this->field('Source', 'Laravel research workspace'), $this->field('Project', $id),
                    $this->field('Revision', (string) $revision),
                ]),
            ],
        ];
    }

    private function station(string $topic, string $title, array $fields): array
    {
        return compact('topic', 'title', 'fields');
    }

    private function field(string $label, string $value): array
    {
        $value = filled($value) ? $value : 'Not recorded yet';
        return compact('label', 'value');
    }
}
