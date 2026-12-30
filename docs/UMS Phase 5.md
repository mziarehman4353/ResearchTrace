# Research evaluation and reviewer workspace

ResearchTrace now has a private Review center for researchers who submit and evaluate studies. The evaluations are academic student-project assessments within the application.

## Researcher workflow

1. Complete the research milestones and set the project to **Ready for review**.
2. Open **Review evidence** and grant read-only access to an existing researcher by email.
3. Select an authorized reviewer, optionally specify a due date and review instructions, and submit the saved revision.
4. Track pending requests, approvals, requested changes and withdrawn evaluations in the dashboard and Review center. If changes are requested, edit the project and submit the revised version for another evaluation.

## Reviewer workflow

The **Review center** lists assigned and submitted evaluations, with status filters, due dates and overdue indicators. An assigned reviewer opens the submitted research snapshot, checks the research question, data provenance, methodology, results and evidence links, and downloads supporting files if they remain available.

Reviewers score four criteria on a four-point rubric and provide written feedback. They can approve a submitted revision or request changes. Submitted evaluations are immutable and can be printed. Each decision identifies its submitted revision; it does not change the researcher's project document or approve a newer revision.

## Data and access

Each request captures the complete research document and a supporting-file manifest with file identifiers, filenames, descriptions, sizes and SHA-256 checksums. The original files remain protected by the project's current read-only access policy. A removed file is indicated as unavailable while its submitted checksum remains in the review history.

Only the project owner can submit or withdraw a request. Only the assigned researcher with active read-only access can evaluate it. One pending request per researcher and project is permitted. Repeated submissions return the existing pending evaluation. Revoking reviewer access withdraws pending requests and removes that reviewer's access to evaluation history; the owner retains the history. Resolved requests preserve their decision and feedback.

The additive migration is `2026_12_23_000002_create_research_reviews`. Existing projects and read-only reviewer access do not require conversion. The live Unity exhibit continues to read research records through its existing API contract.
