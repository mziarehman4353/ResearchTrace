<?php

namespace Database\Seeders;

use App\Models\ResearchProject;
use App\Models\User;
use App\Support\FkiProjects;
use App\Support\ResearchTraceDocument;
use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\DB;

class AcademicDemoSeeder extends Seeder
{
    public function run(): void
    {
        if (!app()->environment('local', 'testing')) {
            throw new \RuntimeException('Academic demo initialization is only available in a local environment.');
        }

        DB::transaction(function () {
            if (User::query()->exists()) {
                $this->command?->info('Existing accounts found. Demo initialization skipped.');
                return;
            }

            $owner = User::create(['name' => 'Demo Researcher', 'email' => 'researcher@researchtrace.example', 'password' => 'ResearchTrace-Demo-2026!']);
            $reviewer = User::create(['name' => 'Demo Reviewer', 'email' => 'reviewer@researchtrace.example', 'password' => 'ResearchTrace-Demo-2026!']);
            $samples = app(FkiProjects::class);
            $documents = app(ResearchTraceDocument::class);
            $samples->addFor($owner, $documents);

            foreach (['RT-FKI-001' => 'pending', 'RT-FKI-002' => 'approved'] as $sampleId => $status) {
                $sample = $samples->find($sampleId);
                $project = ResearchProject::query()->where('user_id', $owner->id)->get()->first(fn ($item) => $item->document['title'] === $sample['trace']['title']);
                $trace = $documents->validate(['revision' => $project->revision, 'trace' => [...$project->document, 'stage' => 'ready']])['document'];
                $project->update(['document' => $trace, 'revision' => $project->revision + 1]);
                $project->reviewers()->attach($reviewer->id);
                $notes = "ResearchTrace synthetic academic example\n\n".$trace['title']."\n\nSource: ".$trace['source']."\n\nLimitations: ".$trace['limitation']."\n";
                $file = $project->files()->create(['filename' => 'synthetic-source-notes.txt', 'description' => 'Illustrative source and limitation notes for the academic demonstration.', 'size' => strlen($notes), 'sha256' => hash('sha256', $notes), 'contents' => base64_encode($notes)]);
                $project->reviews()->create([
                    'reviewer_id' => $reviewer->id, 'submitted_revision' => $project->revision, 'snapshot' => $trace,
                    'file_manifest' => [$file->only(['id', 'filename', 'description', 'size', 'sha256'])], 'status' => $status,
                    'pending_key' => $status === 'pending' ? $project->id.':'.$reviewer->id : null,
                    'request_note' => 'Synthetic demonstration evaluation. Please consider the source and limitations.',
                    'due_date' => today()->addDays(7),
                    'ratings' => $status === 'approved' ? ['question' => 3, 'provenance' => 3, 'method' => 3, 'evidence' => 3] : null,
                    'feedback' => $status === 'approved' ? 'Illustrative review: the research question, synthetic provenance and evidence limitations are documented.' : null,
                    'resolved_at' => $status === 'approved' ? now() : null,
                ]);
            }
        });
    }
}
