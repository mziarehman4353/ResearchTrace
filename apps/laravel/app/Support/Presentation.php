<?php

namespace App\Support;

class Presentation
{
    public function artifact(string $asset): ?string
    {
        $paths = match ($asset) {
            'film' => ['ResearchTrace.mp4', 'UMSPhase1/ResearchTrace.mp4', 'CampusPhase6/ResearchTrace.mp4', 'IntegrationPhase7/ResearchTrace.mp4'],
            'walkthrough' => ['ResearchTrace-Walkthrough.mp4', 'UMSPhase6/ResearchTrace-Walkthrough.mp4'],
            'walkthrough-poster' => ['ResearchTrace-Walkthrough.jpg', 'UMSPhase6/ResearchTrace-Walkthrough.jpg'],
            'walkthrough-captions' => ['ResearchTrace-Walkthrough.vtt', 'UMSPhase6/ResearchTrace-Walkthrough.vtt'],
            'walkthrough-chapters' => ['ResearchTrace-Walkthrough.json', 'UMSPhase6/ResearchTrace-Walkthrough.json'],
            'windows' => ['ResearchTrace-Windows-x64.zip', 'UMSPhase7/ResearchTrace-Windows-x64.zip', 'UMSPhase6/ResearchTrace-Windows-x64.zip', 'UMSPhase3/ResearchTrace-Windows-x64.zip', 'UMSPhase2/ResearchTrace-Windows-x64.zip', 'UMSPhase1/ResearchTrace-Windows-x64.zip', 'CampusPhase6/ResearchTrace-Windows-x64.zip', 'CampusPhase4/ResearchTrace-Windows-x64.zip',
                'Presentation/ResearchTrace-Windows-x64.zip'],
            default => null,
        };
        if ($paths === null) {
            return null;
        }

        $filename = array_shift($paths);
        $installed = storage_path('app/presentation/'.$filename);
        $local = array_map(fn (string $path) => base_path('../../unity/ResearchTraceLab/Builds/'.$path), $paths);
        foreach ([$installed, public_path('media/'.$filename), ...$local] as $path) {
            if (is_file($path) && is_readable($path)) {
                return $path;
            }
        }

        return null;
    }

    public function walkthroughChapters(): array
    {
        $path = $this->artifact('walkthrough-chapters');
        if ($path === null || $this->artifact('walkthrough') === null) return [];

        return json_decode(file_get_contents($path), true, flags: JSON_THROW_ON_ERROR)['chapters'];
    }

    public function experience(JakartaStudy $study, UnityExhibit $exhibit, FkiProjects $samples, mixed $id): array
    {
        abort_unless(is_string($id), 404);
        $sample = $id === JakartaStudy::EXHIBIT_ID ? null : $samples->find($id);

        return [
            'scene' => $this->data($study, $exhibit, $sample),
            'studies' => [
                ['id' => JakartaStudy::EXHIBIT_ID, 'title' => 'Jakarta air-quality study'],
                ...array_map(fn ($item) => ['id' => $item['id'], 'title' => $item['trace']['title']], $samples->all()),
            ],
            'walkthroughAvailable' => $this->walkthroughChapters() !== [],
        ];
    }

    public function data(JakartaStudy $study, UnityExhibit $exhibit, ?array $sample = null): array
    {
        $trace = $sample['trace'] ?? $study->trace();
        $snapshot = $sample === null ? $exhibit->jakarta($trace) : $exhibit->fromDocument($sample['id'], 1, $trace);
        $path = base_path('../../unity/ResearchTraceLab/Assets/Resources/presentation.json');
        $scene = json_decode(file_get_contents($path), true, flags: JSON_THROW_ON_ERROR);
        $scene['fixtureId'] = $snapshot['projectId'];
        $scene['studyTitle'] = $trace['title'];
        $scene['discipline'] = $sample['discipline'] ?? 'Environmental research';
        $scene['illustrative'] = $snapshot['hasIllustrativeCharts'];
        $details = [
            'question' => [$snapshot['projectId'], $trace['question'], $trace['title']],
            'dataset' => ['RT-DATA-001', $trace['dataset'], ($sample === null ? 'Illustrative monthly PM2.5 in '.$snapshot['unit'].'. ' : '').$trace['source']],
            'experiment' => ['RT-RUN-001', $trace['method'], $trace['configuration']."\n\n".$trace['result']],
            'evidence' => ['RT-CLAIM-001', $trace['claim'], $trace['limitation']],
        ];
        foreach ($scene['stations'] as &$station) {
            [$station['ref'], $station['caption'], $station['detail']] = $details[$station['id']];
            if ($sample !== null) $station['ref'] = $sample['id'].' · '.$station['label'];
            $station['room'] = match ($station['id']) { 'question' => 'workspace', 'dataset' => 'dataset', 'experiment' => 'experiment', 'evidence' => 'evidence' };
        }
        unset($station);
        $scene['values'] = $snapshot['monthlyPm25'] ?? [];

        return $scene;
    }
}
