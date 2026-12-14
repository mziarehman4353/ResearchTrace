# Phase 02 build brief

**RT-D-010 · Local prototype**

Build the smallest author-to-reviewer flow using RT-FX-001. The author saves a project, dataset source, claim, evidence relationship, and run. The reviewer opens the claim and follows both its evidence and the run behind the reported result.

## Records and behavior

- Project carries a title and research question. Dataset belongs to the project and contains a source locator or explicit source status.
- Claim belongs to the project. Its evidence link identifies a source, its relationship, and any limitation. Its run link identifies the exact run behind the result.
- Run belongs to the project and records its input dataset, method, configuration, and reported result. Related records must belong to the same project.
- Keep fixture IDs visible so the reviewer can reconcile the web walkthrough with RT-E-004. Use local persistence so refresh and restart exercise actual retrieval.
- Start with the existing Laravel candidate once PHP and Composer availability is established. Record any framework change and why before adopting it.

## Acceptance checks

1. Save the example and reopen it after restarting the app. Claim, evidence, run, and source remain linked.
2. Start from the claim and recover the evidence relationship, limitation, source, threshold, and reported count.
3. Attempt to save a run or evidence link with a missing or different-project target. Verify the app rejects the change and preserves the existing trace.
4. Verify the displayed result matches the fixture checker. Record the run commands and outcomes.
5. Capture which steps a reviewer completed unaided and which fields caused confusion. Keep technical checks and participant observations identified by their evidence sources.

At review, decide whether to keep or revise the record model and workflow. Access roles, integrations, and broader data coverage have their own later reviews.

## Implemented prototype

RT-D-011 chose an installable web app with device-local storage for this slice. See the [app README](../apps/researchtrace/README.md). The current model stores one complete trace per record, so it has no selectors for cross-project references. Reusable source and run entities, permissions, and cross-device synchronization require additional design and verification.

**RT-E-006** records the technical result. Automated Chromium checks passed online save and offline reload, edit, and reopening after the server stopped. Chromium found no installability errors. Mobile and desktop layouts were inspected. Reviewer observation and tests on real Android and iPhone devices remain open.

## Laravel implementation

RT-D-015 confirms Laravel as the required course framework. RT-D-016 records the public tour and separate administrator and researcher views. The [Laravel app](../apps/laravel/README.md) provides sign-in, password setup, and server-side ownership and link validation. The original app remains available for device-local work, with manual transfer into Laravel.
