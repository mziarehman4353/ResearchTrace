<?php

namespace App\Support;

use App\Models\ResearchProject;
use App\Models\User;
use Ramsey\Uuid\Uuid;

class JakartaStudy
{
    public const EXHIBIT_ID = 'RT-JKT-001';

    public function addFor(User $owner, ResearchTraceDocument $documents): ResearchProject
    {
        $projectId = Uuid::uuid5(Uuid::NAMESPACE_URL, 'researchtrace:'.self::EXHIBIT_ID.':'.$owner->getKey())->toString();
        $document = $documents->validate(['revision' => 0, 'trace' => $this->trace()])['document'];

        return ResearchProject::query()->where('user_id', $owner->getKey())
            ->firstOrCreate(['id' => $projectId, 'user_id' => $owner->getKey()], [
                'revision' => 1,
                'document' => $document,
            ]);
    }

    public function trace(): array
    {
        $dataset = 'Jakarta Air Quality Dataset';
        $source = 'Synthetic demonstration representing 365 daily records from January to December 2024. Variables: date, PM2.5 (µg/m³), temperature, humidity, and station ID. No daily observations, missing-date inventory, or external source URL is supplied.';
        $claim = 'The HMM performed better than persistence on the illustrative held-out synthetic days.';
        $method = 'Compare a three-state hidden Markov model with a persistence baseline for next-day PM2.5 categories.';
        $configuration = 'Seed 42. Deduplicate dates by station, fit imputation on training days only, and align next-day categories. Chronological split: 255 training, 39 validation, and 70 test days.';
        $result = 'Illustrative scores: HMM 0.74 accuracy and 0.71 macro F1. Persistence 0.67 accuracy and 0.63 macro F1.';
        $limitation = 'One synthetic station and split, with no uncertainty intervals or evidence of performance on real observations.';
        $resources = [
            'RT-DATA-001' => ['kind' => 'dataset', 'title' => $dataset, 'source' => $source, 'license' => 'No public license assigned to this example record.'],
            'RT-PUB-001' => ['kind' => 'publication', 'title' => 'Evaluating Temporal Air Quality Models',
                'authors' => 'ResearchTrace student demonstration team', 'locator' => 'Illustrative publication, 2024. Describes the chronological HMM and persistence comparison. No DOI assigned.'],
            'RT-CLAIM-001' => ['kind' => 'claim', 'title' => 'Performance on held-out synthetic days', 'statement' => $claim],
            'RT-RUN-001' => ['kind' => 'run', 'title' => 'HMM versus persistence', 'method' => $method,
                'configuration' => $configuration, 'result' => $result, 'datasetId' => $this->recordId('RT-DATA-001')],
            'RT-EV-JKT-001' => $this->evidence('Run supports the claim', 'Supports', 'RT-RUN-001', $limitation),
            'RT-EV-JKT-002' => $this->evidence('Dataset provides observational context', 'Provides context', 'RT-DATA-001', 'Synthetic daily records are described as part of the example.'),
            'RT-EV-JKT-003' => $this->evidence('Publication qualifies the scope', 'Provides context', 'RT-PUB-001', 'The illustrative publication describes one chronological evaluation.'),
        ];
        $records = [];
        foreach ($resources as $id => $resource) {
            $records[] = ['id' => $this->recordId($id), ...$resource];
        }

        return [
            'title' => 'Air Quality Prediction Using Temporal Probabilistic Models',
            'question' => 'Can a hidden Markov model predict next-day PM2.5 categories better than persistence?',
            'claim' => $claim, 'relationship' => 'Supports', 'limitation' => $limitation,
            'dataset' => $dataset, 'source' => $source, 'method' => $method,
            'configuration' => $configuration, 'result' => $result, 'resources' => $records,
        ];
    }

    private function evidence(string $title, string $relationship, string $source, string $limitation): array
    {
        return ['kind' => 'evidence', 'title' => $title, 'relationship' => $relationship,
            'claimId' => $this->recordId('RT-CLAIM-001'), 'sourceId' => $this->recordId($source), 'limitation' => $limitation];
    }

    private function recordId(string $id): string
    {
        return Uuid::uuid5(Uuid::NAMESPACE_URL, 'researchtrace:'.self::EXHIBIT_ID.':'.$id)->toString();
    }
}
