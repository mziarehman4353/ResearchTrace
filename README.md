# ResearchTrace

An evidence-centered research workspace and interactive 3D institution developed in the context of the Faculty of Communication and Informatics, Universitas Muhammadiyah Surakarta.

![Exterior of the ResearchTrace virtual institution](apps/laravel/public/ui/campus/campus.jpg)

[Web application](https://researchtrace-fki.vercel.app) · [Release downloads](https://github.com/mziarehman4353/ResearchTrace/releases) ·

## From a claim to its evidence

Researchers document a question, dataset, experiment configuration, claim, and supporting sources in Laravel. A reviewer evaluates a snapshot of the submitted revision. A Unity visitor can inspect six stations, open a bundled study offline, or refresh an authorized private exhibit. The desktop institution includes original Blender characters, instruments, and animations.

| Dataset discovery | Experiment inspection |
| --- | --- |
| ![Dataset station](apps/laravel/public/ui/campus/dataset.jpg) | ![Experiment station](apps/laravel/public/ui/campus/experiment.jpg) |

## Repository guide

| Directory | Contents |
| --- | --- |
| [apps/laravel](apps/laravel/) | Main web application, exhibit API, migrations and tests |
| [apps/researchtrace](apps/researchtrace/) | Offline workspace, shared interface and sample fixtures |
| [unity/ResearchTraceLab](unity/ResearchTraceLab/) | Unity scenes, scripts, project settings and import metadata |
| [ArtSource](unity/ResearchTraceLab/ArtSource/) | Editable Blender models, rigs and animations |
| [scripts](scripts/) | Packaging, asset verification and Vercel staging |
| [docs](docs/) | Integration guides, verification records and [planning documents](docs/planning/) |
| [phases](phases/) | Original requirements, design documents and prototype milestones |

## Run locally

Clone the complete repository. Laravel reads fixtures from its sibling application and Unity resources. The web workspace uses PHP 8.4, Composer and SQLite. From the repository root run

    cd apps/laravel
    composer setup
    php artisan researchtrace:admin
    php artisan serve

Open the address printed by Artisan. Run the tests with **php artisan test**. See the [Laravel guide](apps/laravel/README.md) for account setup and project transfer.

Open **unity/ResearchTraceLab** using Unity Hub and editor **6000.6.7f1**. For a packaged demonstration, see the [Windows presentation guide](docs/UMS%20Phase%208.md). The [deployment guide](scripts/vercel/README.md) covers hosting and migrations.
