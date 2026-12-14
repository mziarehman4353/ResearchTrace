# ResearchTrace

ResearchTrace explores how students and reviewers can trace a research claim to its evidence and recover the experiment run behind a reported result. The current work connects the Laravel platform, Unity institution, and film. Start with the [integration Phase 1 baseline](docs/Integration%20Phase%201.md).

## Project documents

| Document | Purpose |
| --- | --- |
| [Original plan](plan.docx) | Preserved baseline, RT-BL-001 |
| [Decision register](ResearchTrace%20Decision%20Register.docx) | Evidence, rationale, actions, and decision IDs |
| [Executive project proposal](Executive%20Project%20Proposal%20v0.1.docx) | Proposed problem, users, and demonstration |
| [Project charter](Project%20Charter%20v0.1.docx) | Scope, roles, course deliverables, and revision history |
| [Software requirements analysis](Software%20Project%20Requirements%20Analysis%20v0.1.docx) | Candidate requirements and acceptance criteria |
| [Validation and initial action plan](Validation%20and%20Initial%20Action%20Plan%20v0.1.docx) | Research questions, validation methods, and initial actions |

## First research question

Where do student authors and reviewers lose the trail between a claim, its source, and the experiment that produced the finding?

Start with RT-A-002 in the validation plan. Document candidate sources, exact findings, limitations, and the implications for the proposed workflow. Compare existing tools against the same tasks, then use a sample study to test the author and reviewer journeys. Record observed results and resulting decisions in the register, linking each affected document version to its decision ID.

## Development phases

See the [development roadmap](Development%20Roadmap%20v0.1.docx) for the five phases and their review criteria. The [Phase 01 evidence record](phase-01/Evidence%20Record.md) and [problem and scientific foundation](Problem%20and%20Scientific%20Foundation%20v0.1.docx) support RT-D-010, a decision to start a limited prototype. The [Phase 02 build brief](phase-02/Build%20Brief.md) covers the slice and its acceptance checks. Student workflow validation remains open. Record a proceed, revise, or defer decision after reviewing the outcome of each phase.

## Run the app

The first ResearchTrace prototype is in [apps/researchtrace](apps/researchtrace/README.md). Run the local server with:

    npm --prefix apps/researchtrace start

Open http://127.0.0.1:4173. The prototype saves research traces on the current device and can reopen offline after initial setup. RT-D-011 records the platform choice and RT-E-006 records the verification.

## Web profiles and Unity starters

The [web prototype](apps/researchtrace/README.md) supports local profiles and per-profile projects with linked research records. The [Unity project](unity/ResearchTraceLab/README.md) contains the Virtual World and Computer Animation scene generators and the shared synthetic fixture. See RT-D-012 and RT-D-013 in the decision register.

## Laravel course application

The [Laravel workspace](apps/laravel/README.md) is the main course app. It includes the public lab tour, sign-in, administrator provisioning, and private researcher projects. The [offline workspace](apps/researchtrace/README.md) supports local research and manual project transfer.

## Academic experience design

The [seven academic design documents](ResearchTrace%20Academic%20Experience%20Design/) specify the interactive research institution, directed film, shared visual identity, assets, visitor interactions, assessment evidence, and production phases. RT-D-019 records the design scope and the conditions for moving from design to production.

The [Unity development strategy](ResearchTrace%20Academic%20Experience%20Design/Unity%20Development%20Strategy%20v0.1.docx) maps the seven Unity production phases and their acceptance evidence. Start with Editor readiness and the reception experience.
