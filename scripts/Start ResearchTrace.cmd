@echo off
setlocal
title ResearchTrace UMS FKI - Local academic demonstration
set "RT_ROOT=%~dp0"
set "RT_PHP=%RT_ROOT%runtime\php\php.exe"
set "RT_INI=%RT_ROOT%runtime\php\php.ini"
set "RT_EXT=%RT_ROOT%runtime\php\ext"
set "RT_PORT=%~1"
if not defined RT_PORT set "RT_PORT=8000"
for /f "delims=0123456789" %%G in ("%RT_PORT%") do goto :badport
if not exist "%RT_PHP%" goto :missing
if not exist "%RT_ROOT%apps\laravel\artisan" goto :missing
set "APP_URL=http://127.0.0.1:%RT_PORT%"
set "APP_DEBUG=false"
set "VIEW_COMPILED_PATH=%TEMP%\ResearchTrace-views"
if not exist "%VIEW_COMPILED_PATH%" mkdir "%VIEW_COMPILED_PATH%"
if not exist "%VIEW_COMPILED_PATH%" exit /b 1
pushd "%RT_ROOT%apps\laravel"
if not exist .env copy /Y .env.example .env >nul
if not exist database\database.sqlite type nul > database\database.sqlite
findstr /R /C:"^APP_KEY=." .env >nul
if errorlevel 1 (
  "%RT_PHP%" -c "%RT_INI%" -d "extension_dir=%RT_EXT%" artisan key:generate --force
  if errorlevel 1 goto :failed
)
"%RT_PHP%" -c "%RT_INI%" -d "extension_dir=%RT_EXT%" artisan migrate --force
if errorlevel 1 goto :failed
"%RT_PHP%" -c "%RT_INI%" -d "extension_dir=%RT_EXT%" artisan db:seed --class=AcademicDemoSeeder --force
if errorlevel 1 goto :failed
echo.
echo ResearchTrace is ready at %APP_URL%
echo Open that address in your browser. Keep this window open while presenting.
echo Press Ctrl+C to stop the local server.
echo.
pushd public
"%RT_PHP%" -c "%RT_INI%" -d "extension_dir=%RT_EXT%" -S 127.0.0.1:%RT_PORT% "%RT_ROOT%apps\laravel\vendor\laravel\framework\src\Illuminate\Foundation\resources\server.php"
popd
popd
exit /b %ERRORLEVEL%

:failed
popd
echo ResearchTrace setup encountered an error. See the information above.
pause
exit /b 1

:missing
echo Extract the complete portable web archive before running this launcher.
pause
exit /b 1

:badport
echo Specify a numeric local port, for example 8001.
exit /b 1
