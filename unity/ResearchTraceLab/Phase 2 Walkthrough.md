# Phase 2 walkthrough

The ResearchTrace menu opens onto reception. Choose **Enter ResearchTrace**, walk past the information desk and directory, and take either opening beside the identity wall. Both entrances lead to the same concourse, with the following rooms arranged from west to east.

| Room | What to look for |
| --- | --- |
| Research Workspace | Timber workstations, a collaboration table, project progress stations, and the air-quality prediction overview wall. |
| Dataset Discovery Center | Blue catalog and provenance stations, a variable index, and a central display with an illustrative air-quality series. |
| Scientific Evidence and Publication Library | Plum publication stations, reading tables, and a wall connecting claims with supporting evidence, observations, and qualifying evidence. |
| Experimental Research Laboratory | Amber configuration, seed, metrics, and experiment history stations, a compute rack, and a central HMM and persistence comparison display. |
| Scientific Exhibition and Research Showcase | Copper project and evidence displays, visitor seating, and a presentation stage. |

Follow the **Concourse / Reception** sign above each room exit to retrace your route. Pause with **Esc** to resume or return to the menu. The current displays communicate the layout and content of the future interactive stations. Object selection and information panels are scheduled for Phase 3.

## Acceptance checks

The reopened Unity 6000.6.7f1 Editor loaded the updated reception in Play Mode. **ResearchTrace → Verify Phase 2 walking routes** passed using the live visitor controller. It checked entry and exit for all five rooms, both reception passages, continuous floor support along the route, and collision at the end of the concourse.

Unity generated an updated Windows development player through the existing build command. It contains the Phase 2 institution even though the command writes to Builds/Phase1/ResearchTrace.exe. The player reached initialization and logged two unsupported URP shaders on this GPU: Sampling and ComputeScreenSpaceReflection. Standalone visual inspection and the remaining manual checks below are pending.

- Enter each room on foot, confirm its location label, and return through the same opening.
- Complete a loop using both reception passages. Confirm that portal thresholds, room floors, and the exhibition stage can be crossed on foot.
- Walk against the perimeter and furnishings to confirm collision and check the signs at the normal viewing distance.
- Verify the lighting, pause and resume behavior, and startup scene in the Windows player when the DirectX shader build issue is resolved.
