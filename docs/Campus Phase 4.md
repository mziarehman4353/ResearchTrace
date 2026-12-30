# Campus Phase 4

Open the Windows preview and choose **Virtual World · Unity → Enter the institution**. Walk into reception as the playable researcher.

| Interaction | Where to try it |
| --- | --- |
| Sit and stand | Look down toward a reception bench, library reading chair, or front-row showcase seat. Press **E** or left-click when **Sit** appears. Move the mouse to look around. Press **E**, left-click, or **Esc** to stand. |
| Fill a cup and drink | Approach the reception water cooler from the front. Use **E** or left-click when prompted. The tap moves, the stream fills the cup, and the researcher raises the cup to drink. |
| Check an instrument | In Dataset Discovery, use the air-quality monitor to move its inlet and open the dataset record. In the Experimental Lab, use the particulate sampler to open its hatch and inspect the experiment record. |
| Inspect a run | Use the Experimental Lab analysis terminal to see the active run's method, configuration and results. The numeric charts accompany the bundled illustrative study. |
| See active equipment | Visit the research assistant's station for its workstation gesture. Visit the Datacenter for the rack cooling fans and activity lights. |

The editable character and cooler are in `ArtSource/ResearchVisitor.blend` and `ArtSource/WaterCooler.blend`. Their authored actions include **Sit**, **Seated**, **Stand**, **Drink**, and **PressTap**. The inlet and hatch clips are in `AirMonitor.blend` and `ParticulateSampler.blend`.

**ResearchTrace → Build Campus Phase 4 Preview** builds the standalone player at `Builds/CampusPhase4/Preview`.

Play Mode verified sit and stand, restoration of the walking controller, the tap and water-stream sequence, the drink animation, and the monitor and sampler record interactions. The exterior loop and all six indoor routes also passed. See `Logs/Campus-Phase4-Checks.log`.
