# Integration Phase 3

Open `Assets/ResearchTrace/Menu/ResearchTrace.unity` in Unity 6000.6.7f1 and enter the institution. The Datacenter is the last room at the east end of the concourse. The existing Workspace, Dataset Discovery Center, Library, Lab, and Showcase retain their locations. In the Datacenter, look at **Snapshot Origin** or **Revision & Access** and press **E** or click to read the exhibit. Press **Tab** for the directory and return-to-reception control.

The Datacenter shows the bundled study's ID, revision, and availability. The other stations read the same bundled JSON for record panels, monthly PM2.5 values, and experiment metrics. The film's metric animation uses those same scores. The bundle describes synthetic records and has no private Laravel data. The Unity runtime runs offline during this phase.

| Binding | What it displays |
| --- | --- |
| Project | Research question, objective, team, and linked records |
| Dataset | Source, license status, preprocessing, and illustrative monthly PM2.5 values |
| Evidence | Publication, claim, supporting run, and qualifications |
| Experiment | Method, configuration, and HMM versus persistence metrics |
| Showcase | The tour of project, dataset, evidence, and experiment views |
| Datacenter | Snapshot provenance, access status, project ID, and bundled revision |

## Verification

The licensed Unity Editor imported the snapshot and passed integrated configuration validation. The Play Mode visitor controller reached all six room entrances, crossed both reception passages, stayed on supported floors, and collided with the new concourse perimeter. See `unity/ResearchTraceLab/Logs/Integration-Phase3.log`. This automated check covers walking and bundled data. Manual keyboard and mouse station checks in a new Windows player were outside this run.

## Phase 4 handoff

Keep the station bindings and offline JSON. Build the versioned Laravel exhibit response and connect it to the Unity reader. Start with creating a project and dataset, editing the dataset, and observing the newer revision in Unity. Keep the bundled public example available whenever the server is unavailable.
