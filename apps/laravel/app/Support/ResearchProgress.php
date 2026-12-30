<?php

namespace App\Support;

class ResearchProgress
{
    public const STAGES = ['draft' => 'Draft', 'active' => 'In progress', 'ready' => 'Ready for review'];

    public static function stage(array $trace): string
    {
        return $trace['stage'] ?? 'active';
    }

    public static function checklist(array $trace): array
    {
        $records = collect($trace['resources'] ?? []);
        $complete = fn (array $keys) => collect($keys)->every(fn ($key) => filled($trace[$key] ?? null));

        return [
            'Research brief' => $complete(['title', 'question']),
            'Data and provenance' => $complete(['dataset', 'source']) && $records->contains('kind', 'dataset'),
            'Method and results' => $complete(['method', 'configuration', 'result']) && $records->contains('kind', 'run'),
            'Claim and evidence' => $complete(['claim', 'relationship', 'limitation']) && $records->contains('kind', 'claim') && $records->contains('kind', 'evidence'),
        ];
    }

    public static function ready(array $trace): bool
    {
        return !in_array(false, self::checklist($trace), true);
    }
}
