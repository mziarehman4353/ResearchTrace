# Researcher workspace and project development

The Laravel researcher workspace and the offline editor now support planning a research project before a dataset, result or claim is available. Existing project documents remain compatible.

## Research workflow

1. Create a draft with a title. Add the discipline, keywords, abstract or objective, and optional target date.
2. Develop the question, data provenance, method and experiment configuration using the three-section project editor. Save at any stage.
3. Add dataset, publication, experiment, claim and evidence records. Record reported results and limitations when available.
4. Mark the study ready for review when all four milestones are complete. The server validates the brief and required linked records, and the workspace shows progress.
5. Share read-only reviewer access or generate a Unity exhibit token. A draft exhibits its recorded information and identifies missing fields as pending.

The dashboard includes a personal project count, stage counts, a stage filter, and title, question, discipline and keyword search. The offline editor has the same stage and milestone workflow, including importable FKI templates.

## Supporting files

From an owned project's evidence review page, upload PDF, CSV, TXT, XLSX, DOCX, JSON or ZIP supporting material up to 2 MB per file. This limit matches the installed PHP upload configuration. Each file has a description, size, timestamp and SHA-256 checksum. The project owner can upload and remove files; authorized reviewers can download them. Files are stored privately with the project in the database, and project deletion removes the file records through the foreign key. Unity and exported JSON carry the research record metadata; supporting files are available through the authorized Laravel workspace.

The additive migration is `2026_12_23_000001_create_research_project_files`. No existing project document migration is required.
