# FKI research collection

The sample collection contains five synthetic academic research projects inspired by the work of informatics and communication students. No sample claims to be a completed UMS research study, official finding, real participant dataset or published paper.

| ID | Topic |
| --- | --- |
| RT-FKI-001 | Indonesian student feedback sentiment classification |
| RT-FKI-002 | Campus Wi-Fi coverage and network quality |
| RT-FKI-003 | Student portal accessibility evaluation |
| RT-FKI-004 | Campus phishing awareness message design |
| RT-FKI-005 | IoT water quality monitoring for a campus lake |

## Access

- Laravel: open `/research-examples` from the navigation. Browse each example's research brief, provenance, methodology and limitations. Sign in and add individual examples or all five to the private workspace; each imported project supports editing, read-only reviewer access and token-based Unity connections.
- Offline app: open the workspace and select an example from the project list. Choose **Use as template** to save an editable copy with its seven linked records.
- Unity: enter the campus, press Tab, then choose **FKI sample studies**. Selecting a title updates the six station records. The Jakarta illustrative charts remain associated with the original bundled study. Choose the Jakarta option to restore that study or use **Study connection** for a live Laravel exhibit.

## Data synchronization

`apps/researchtrace/fki-projects.json` contains the canonical sample research documents. The public API `/api/v1/exhibits` lists the six bundled and sample studies. `/api/v1/exhibits/samples/RT-FKI-001` through `RT-FKI-005` expose read-only synthetic exhibit records. Regenerate the bundled Unity snapshots by running `php scripts/export-fki-exhibits.php` from the repository root when the canonical sample data changes. The catalog test compares all five bundled snapshots with the corresponding API responses.

Imported projects have owner-specific identifiers. Re-adding the same sample preserves the existing edit and revision. All five canonical documents include a dataset, publication reference, claim, run and three evidence links.
