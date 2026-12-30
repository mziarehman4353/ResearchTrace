"""Run in Blender background mode to validate the editable research assets."""

from pathlib import Path
import bpy


ROOT = Path(__file__).resolve().parents[1] / "unity/ResearchTraceLab/ArtSource"
EXPECTED = {
    "ResearchAssistant": {"Idle", "Walk", "Turn", "Workstation"},
    "ResearchVisitor": {"Idle", "Walk", "Turn", "Reach", "Sit", "Seated", "Stand", "Drink"},
    "AirMonitor": {"InletCheck"}, "ParticulateSampler": {"OpenHatch"},
    "ScientificTerminal": {"DisplaySurvey"}, "ServerRack": {"Cooling"}, "WaterCooler": {"PressTap"},
}

for name, expected in EXPECTED.items():
    bpy.ops.wm.open_mainfile(filepath=str(ROOT / (name + ".blend")))
    rigs = [obj for obj in bpy.data.objects if obj.type == "ARMATURE" and len(obj.data.bones)]
    meshes = [obj for obj in bpy.data.objects if obj.type == "MESH" and obj.data.uv_layers and
              any(modifier.type == "ARMATURE" for modifier in obj.modifiers)]
    actions = {action.name for action in bpy.data.actions if action.frame_range[1] > action.frame_range[0]}
    if not rigs or not meshes or not expected.issubset(actions):
        raise RuntimeError(f"{name}: editable rig, UV-mapped mesh or required actions are missing")
    if name in {"ResearchAssistant", "ResearchVisitor"}:
        if not any("ums-emblem" in image.name.lower() and image.packed_file for image in bpy.data.images):
            raise RuntimeError(f"{name}: packed UMS emblem is missing")
    print(f"PASS: {name} — {len(rigs)} editable rig(s), {len(meshes)} rigged meshes, {len(expected)} required actions", flush=True)

print("PASS: all seven Blender models, seventeen required animation clips and packed university emblems", flush=True)
