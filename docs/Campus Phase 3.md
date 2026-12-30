# Campus Phase 3

Use **Virtual World · Unity → Enter the institution** to start on the campus approach. Every research room and reception have a wall clock that reads local time and a poster that explains what visitors do there.

| Space | Phase 3 furnishings |
| --- | --- |
| Reception | Visitor guide poster, tabletop flower and Blender water cooler |
| Research Workspace | Research brief poster and a planted collaboration table beside the assistant |
| Dataset Discovery | Data-collection poster and a Blender air-quality monitor with a linked dataset station |
| Evidence Library | Evidence review poster, reading table plant and reference volume |
| Experimental Laboratory | Reproduction poster, Blender particulate sampler and animated run analysis terminal, both linked to experiment records |
| Research Showcase | Findings poster and planted display pedestal |
| Datacenter | Exhibit-delivery poster beside the animated server racks and provenance stations |

Look at the monitor, sampler or terminal from the front and press **E** or left-click to inspect the corresponding record. The water cooler, monitor inlet and sampler lid have authored Blender actions for Phase 4 object interactions.

Editable sources are `ArtSource/AirMonitor.blend`, `ArtSource/ParticulateSampler.blend` and `ArtSource/WaterCooler.blend`. Rebuild the three from the Unity project root using:

```text
blender --background --factory-startup --python ArtSource/build_research_assets.py -- --room-equipment
```

**ResearchTrace → Build Campus Phase 3 Preview** builds the standalone player at `Builds/CampusPhase3/Preview`.

Play Mode verified seven furnished spaces and reachable monitor, sampler and terminal stations. The outdoor loop, all six room routes and the researcher camera checks passed. Unity also validated the three new asset rigs, materials, scale and prepared clips. See `Logs/Campus-Phase3-Checks.log`.
