<?php

// Lambda keeps only temporary framework caches between warm requests.
$cache = sys_get_temp_dir().'/researchtrace';
foreach (['views', 'cache'] as $directory) {
    $path = $cache.'/'.$directory;
    if (!is_dir($path) && !mkdir($path, 0700, true) && !is_dir($path)) {
        throw new RuntimeException('Unable to initialize Laravel runtime cache.');
    }
}

$settings = [
    'VIEW_COMPILED_PATH' => $cache.'/views',
    'APP_SERVICES_CACHE' => $cache.'/cache/services.php',
    'APP_PACKAGES_CACHE' => $cache.'/cache/packages.php',
    'APP_CONFIG_CACHE' => $cache.'/cache/config.php',
    'APP_EVENTS_CACHE' => $cache.'/cache/events.php',
    'APP_ROUTES_CACHE' => $cache.'/cache/routes.php',
];
$settings['DB_URL'] = getenv('DATABASE_URL') ?: ($_ENV['DATABASE_URL'] ?? $_SERVER['DATABASE_URL'] ?? '');
foreach ($settings as $name => $value) {
    $_SERVER[$name] = $_ENV[$name] = $value;
}
$_SERVER['HTTPS'] = 'on';
$_SERVER['SERVER_PORT'] = '443';
$_SERVER['SCRIPT_NAME'] = '/index.php';
require __DIR__.'/../vendor/autoload.php';
$app = require __DIR__.'/../bootstrap/app.php';

// Keep errors compact. Long traces are truncated by the PHP runtime.
$app->make(Illuminate\Contracts\Debug\ExceptionHandler::class)->reportable(function (Throwable $exception) {
    $cause = $exception->getPrevious() ?: $exception;
    $reason = preg_replace('/(postgres(?:ql)?:\/\/|password=)\S+/i', '[redacted]', $cause->getMessage());
    error_log(get_class($cause).' '.substr(explode(' (Connection:', $reason)[0], 0, 170));
    return false;
});
$app->handleRequest(Illuminate\Http\Request::capture());
