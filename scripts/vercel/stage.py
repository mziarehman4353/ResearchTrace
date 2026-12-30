"""Prepare only the web application and its public demonstration assets for Vercel."""
from pathlib import Path
import shutil

here = Path(__file__).resolve().parent
root = here.parents[1]
app = root / 'apps/laravel'
target = root / '.tools/researchtrace-vercel'
assets = root / 'unity/ResearchTraceLab/Assets'
builds = assets.parent / 'Builds'


def copy(source, name):
    destination = target / name
    destination.parent.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(source, destination)


# Keep the Vercel project link on rebuild. Never copy .env, local accounts or caches.
for folder in ('app', 'bootstrap', 'config', 'database', 'public', 'resources', 'routes', 'storage', 'shared', 'api', 'web'):
    directory = target / folder
    if directory.is_dir():
        shutil.rmtree(directory)
for folder in ('app', 'config', 'database/migrations', 'public/ui', 'resources', 'routes'):
    for source in (app / folder).rglob('*'):
        if source.is_file() and not source.name.startswith('.'):
            copy(source, source.relative_to(app))
for name in ('public/robots.txt', 'artisan', 'bootstrap/app.php',
             'bootstrap/providers.php', 'composer.json', 'composer.lock'):
    copy(app / name, name)
for folder in ('bootstrap/cache', 'storage/framework/views', 'storage/framework/cache/data',
               'storage/framework/sessions', 'storage/logs'):
    path = target / folder
    path.mkdir(parents=True, exist_ok=True)
    (path / 'placeholder.txt').touch()
copy(here / 'index.php', 'api/index.php')
copy(here / 'vercel.json', 'vercel.json')
copy(here / 'vercelignore', '.vercelignore')

for name in ('index.html', 'styles.css', 'trace-example.json', 'fki-projects.json',
             'src/app.js', 'src/trace.js', 'src/resources.js', 'src/storage.js'):
    copy(root / 'apps/researchtrace' / name, 'shared/researchtrace/' + name)
for name in ('Resources/presentation.json', 'ResearchTrace/Shared/Resources/JakartaStudy.json'):
    copy(assets / name, 'shared/unity/' + name)

# The function root cannot address sibling folders outside the deployment.
for file in (target / 'app/Support').glob('*.php'):
    content = file.read_text(encoding='utf8')
    content = content.replace("base_path('../researchtrace/", "base_path('shared/researchtrace/")
    content = content.replace("base_path('../../unity/ResearchTraceLab/Assets/", "base_path('shared/unity/")
    file.write_text(content, encoding='utf8')

for extension in ('jpg', 'vtt', 'json', 'mp4'):
    name = 'ResearchTrace-Walkthrough.' + extension
    destination = 'public/media/' if extension == 'mp4' else 'storage/app/presentation/'
    copy(app / 'storage/app/presentation' / name, destination + name)
for phase, name in [('UMSPhase1', 'ResearchTrace.mp4'), ('UMSPhase7', 'ResearchTrace-Windows-x64.zip')]:
    copy(builds / phase / name, 'public/media/' + name)
print('Vercel bundle prepared in', target)
