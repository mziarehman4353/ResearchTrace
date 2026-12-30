# Phase 1 evidence record

**RT-E-004 · Technical walkthrough · 8 December 2026**

The synthetic fixture captures a project question, a claim, an evidence relationship and limitation, a single experiment run, and the invented source observations. It can be inspected without a web app, a live integration, or an approved AI dataset.

Run `python phase-01/check_trace.py` from the repository root. The checker follows the claim to its run, checks the run and evidence references, and recalculates the reported count. The first run resolved RT-CL-001 to RT-RUN-001 and RT-DS-001 and reproduced two observations above five.

## Reviewer walkthrough

1. Start with the claim in the fixture.
2. Follow the run ID. Locate the threshold, method, reported count, and dataset ID.
3. Find the four source values and identify the two that meet the rule.
4. Read the evidence relationship and its limitation. Record any ambiguity or missing context.

**Gate status:** The fixture has passed the technical check. Reviewer observation and real-workflow evidence remain open. Capture who performed the walkthrough by role, what they found without help, and any missing fields, then record a proceed, revise, or defer decision using the next decision ID. The fixture provides no user-validation results.

## Phase 01 review

RT-D-010 authorizes a limited Phase 02 prototype from the technical fixture and the [problem and scientific foundation](../Problem%20and%20Scientific%20Foundation%20v0.1.docx), RT-E-005. Participant observations and real-workflow validation remain open. See the [Phase 02 build brief](../phase-02/Build%20Brief.md).
