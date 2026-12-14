<?php

namespace App\Support;

class Presentation
{
    public function data(WorkspaceAssets $assets): array
    {
        $fixture = $assets->fixture();
        $path = base_path('../../unity/ResearchTraceLab/Assets/Resources/presentation.json');
        $scene = json_decode(file_get_contents($path), true, flags: JSON_THROW_ON_ERROR);
        abort_unless($scene['fixtureId'] === $fixture['fixture_id'], 500, 'The presentation fixture has changed.');

        $details = [
            'question' => [$fixture['project']['id'], $fixture['project']['question'], 'Research question'],
            'dataset' => [$fixture['dataset']['id'], implode(' · ', $fixture['dataset']['observations']), $fixture['dataset']['origin']],
            'experiment' => [$fixture['run']['id'], $fixture['run']['method'], 'Threshold '.$fixture['run']['threshold'].' · Count '.$fixture['run']['reported_count']],
            'evidence' => [$fixture['claim']['id'], $fixture['claim']['text'], ucfirst($fixture['claim']['evidence']['relationship']).' · '.$fixture['claim']['evidence']['limitation']],
        ];
        foreach ($scene['stations'] as &$station) {
            [$station['ref'], $station['caption'], $station['detail']] = $details[$station['id']];
        }
        unset($station);
        $scene['values'] = $fixture['dataset']['observations'];
        $scene['threshold'] = $fixture['run']['threshold'];

        return $scene;
    }
}