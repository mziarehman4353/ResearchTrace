<?php

use App\Support\FkiProjects;
use App\Support\ResearchTraceDocument;
use App\Support\UnityExhibit;
use Illuminate\Contracts\Console\Kernel;

$root = dirname(__DIR__);
require $root.'/apps/laravel/vendor/autoload.php';
$app = require $root.'/apps/laravel/bootstrap/app.php';
$app->make(Kernel::class)->bootstrap();

$projects = [];
foreach ($app->make(FkiProjects::class)->all() as $sample) {
    $trace = $app->make(ResearchTraceDocument::class)->validate(['revision' => 0, 'trace' => $sample['trace']])['document'];
    $snapshot = $app->make(UnityExhibit::class)->fromDocument($sample['id'], 1, $trace);
    $snapshot['records'][5]['fields'][0]['value'] = 'Synthetic FKI sample catalog';
    $projects[] = $snapshot;
}
$target = $root.'/unity/ResearchTraceLab/Assets/ResearchTrace/Shared/Resources/FkiStudies.json';
file_put_contents($target, json_encode(['projects' => $projects], JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_THROW_ON_ERROR).PHP_EOL);
echo 'Exported '.count($projects)." FKI sample exhibits.\n";
