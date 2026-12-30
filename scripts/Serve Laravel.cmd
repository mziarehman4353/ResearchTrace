@echo off
setlocal
set "RT_ROOT=%~dp0.."
set "RT_PHP=%RT_ROOT%\.tools\php-8.4.28"
set "VIEW_COMPILED_PATH=%TEMP%\ResearchTrace-views"
if not exist "%VIEW_COMPILED_PATH%" mkdir "%VIEW_COMPILED_PATH%"
if not exist "%VIEW_COMPILED_PATH%" exit /b 1
set "APP_URL=http://127.0.0.1:8000"
set "APP_DEBUG=false"
pushd "%RT_ROOT%\apps\laravel\public" || exit /b 1
"%RT_PHP%\php.exe" -d "zend_extension=%RT_PHP%\ext\php_opcache.dll" -d opcache.enable_cli=1 -d opcache.revalidate_freq=0 -S 127.0.0.1:8000 ..\vendor\laravel\framework\src\Illuminate\Foundation\resources\server.php
popd
