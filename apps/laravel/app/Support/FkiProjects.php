<?php

namespace App\Support;

use App\Models\ResearchProject;
use App\Models\User;
use Illuminate\Support\Facades\DB;
use Ramsey\Uuid\Uuid;

class FkiProjects
{
    public function all(): array
    {
        return json_decode(file_get_contents(base_path('../researchtrace/fki-projects.json')), true, flags: JSON_THROW_ON_ERROR);
    }

    public function find(string $id): array
    {
        $project = collect($this->all())->firstWhere('id', $id);
        abort_if($project === null, 404);

        return $project;
    }

    public function addFor(User $owner, ResearchTraceDocument $documents, ?string $id = null): int
    {
        $samples = $id === null ? $this->all() : [$this->find($id)];

        return DB::transaction(function () use ($owner, $documents, $samples) {
            $created = 0;
            foreach ($samples as $sample) {
                $projectId = Uuid::uuid5(Uuid::NAMESPACE_URL, 'researchtrace:'.$sample['id'].':'.$owner->getKey())->toString();
                $document = $documents->validate(['revision' => 0, 'trace' => [...$sample['trace'], 'discipline' => $sample['discipline'], 'stage' => 'active']])['document'];
                $project = ResearchProject::query()->where('user_id', $owner->getKey())
                    ->firstOrCreate(['id' => $projectId, 'user_id' => $owner->getKey()], ['revision' => 1, 'document' => $document]);
                $created += (int) $project->wasRecentlyCreated;
            }

            return $created;
        });
    }
}
