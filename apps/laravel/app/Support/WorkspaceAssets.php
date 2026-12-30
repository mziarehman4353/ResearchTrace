<?php

namespace App\Support;

use Symfony\Component\HttpFoundation\BinaryFileResponse;

class WorkspaceAssets
{
    private const TYPES = [
        'styles.css' => 'text/css',
        'trace-example.json' => 'application/json',
        'fki-projects.json' => 'application/json',
        'src/app.js' => 'text/javascript',
        'src/trace.js' => 'text/javascript',
        'src/resources.js' => 'text/javascript',
        'src/storage.js' => 'text/javascript',
    ];

    public function fixture(): array
    {
        return json_decode(file_get_contents($this->source('trace-example.json')), true, flags: JSON_THROW_ON_ERROR);
    }

    public function markup(): string
    {
        $page = file_get_contents($this->source('index.html'));
        $start = strpos($page, '<main class="workspace">');
        $end = strpos($page, '</body>');
        abort_if($start === false || $end === false || $end <= $start, 500, 'Workspace markup is unavailable.');

        return substr($page, $start, $end - $start);
    }

    public function asset(string $asset): BinaryFileResponse
    {
        abort_unless(array_key_exists($asset, self::TYPES), 404);
        $path = $asset === 'src/storage.js' ? resource_path('js/server-storage.js') : $this->source($asset);

        return response()->file($path, [
            'Content-Type' => self::TYPES[$asset].'; charset=UTF-8',
            'Cache-Control' => 'no-cache',
            'X-Content-Type-Options' => 'nosniff',
        ]);
    }

    private function source(string $file): string
    {
        return base_path('../researchtrace/'.$file);
    }
}
