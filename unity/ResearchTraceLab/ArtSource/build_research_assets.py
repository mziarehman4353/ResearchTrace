"""Run with Blender --background --factory-startup --python this_script."""

import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector


PROJECT = Path(__file__).resolve().parent.parent
SOURCE = PROJECT / "ArtSource"
EXPORT = PROJECT / "Assets/ResearchTrace/Shared/Resources/ResearchAssets"
COLORS = {
    "Coat": (.73, .83, .79), "Pine": (.09, .26, .20), "Slate": (.09, .13, .17),
    "Skin": (.50, .29, .19), "Hair": (.075, .045, .035), "Eye": (.88, .94, .91),
    "Mint": (.20, .83, .56), "Glass": (.055, .17, .19), "Metal": (.28, .34, .37),
    "Gold": (.77, .50, .19),
}


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.scene.unit_settings.system = "METRIC"
    bpy.context.scene.render.fps = 30
    bpy.context.preferences.filepaths.save_version = 0
    for name, rgb in COLORS.items():
        material = bpy.data.materials.new(name)
        material.diffuse_color = (*rgb, 1)
        material.use_nodes = True
        shader = material.node_tree.nodes.get("Principled BSDF")
        shader.inputs["Base Color"].default_value = (*rgb, 1)
        shader.inputs["Roughness"].default_value = .47
        shader.inputs["Metallic"].default_value = .32 if name in ("Metal", "Gold") else 0
        if name == "Mint":
            shader.inputs["Emission Color"].default_value = (*rgb, 1)
            shader.inputs["Emission Strength"].default_value = .2


def finish(name, size, material, parent=None, bone=None, bevel=0):
    item = bpy.context.object
    item.name = name
    item.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    item.data.materials.append(bpy.data.materials[material])
    if bevel:
        modifier = item.modifiers.new("Rounded edges", "BEVEL")
        modifier.width = bevel
        modifier.segments = 2
        bpy.ops.object.modifier_apply(modifier=modifier.name)
    if parent:
        item.parent = parent
        weights = item.vertex_groups.new(name=bone)
        weights.add(list(range(len(item.data.vertices))), 1, "REPLACE")
        item.modifiers.new("Deform", "ARMATURE").object = parent
    return item


def box(name, at, size, color, rig=None, bone=None, bevel=.015):
    bpy.ops.mesh.primitive_cube_add(size=1, location=at)
    return finish(name, size, color, rig, bone, bevel)


def oval(name, at, radii, color, rig, bone):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=10, location=at)
    item = finish(name, radii, color, rig, bone)
    for polygon in item.data.polygons:
        polygon.use_smooth = True
    return item


def armature(name, bones):
    data = bpy.data.armatures.new(name)
    rig = bpy.data.objects.new(name, data)
    bpy.context.collection.objects.link(rig)
    bpy.context.view_layer.objects.active = rig
    rig.select_set(True)
    bpy.ops.object.mode_set(mode="EDIT")
    for name, head, tail, parent in bones:
        bone = data.edit_bones.new(name)
        bone.head, bone.tail = head, tail
        if parent:
            bone.parent = data.edit_bones[parent]
    bpy.ops.object.mode_set(mode="OBJECT")
    rig.show_in_front = True
    return rig


def action(rig, name, frames, height=None):
    rig.animation_data_create()
    clip = bpy.data.actions.new(name)
    clip.use_fake_user = True
    rig.animation_data.action = clip
    for frame, rotations in frames:
        for bone in rig.pose.bones:
            bone.rotation_mode = "XYZ"
            bone.rotation_euler = tuple(math.radians(v) for v in rotations.get(bone.name, (0, 0, 0)))
            bone.keyframe_insert("rotation_euler", frame=frame, group=bone.name)
        root = rig.pose.bones.get("Root")
        if root is not None:
            offset = height.get(frame, 0) if height is not None else 0
            root.location = root.bone.matrix_local.to_3x3().inverted() @ Vector((0, 0, offset))
            root.keyframe_insert("location", frame=frame, group=root.name)
    return clip


def export(name, rig, default, end):
    rig.animation_data.action = default
    bpy.context.scene.frame_end = end
    bpy.context.scene.frame_set(1)
    bpy.ops.object.select_all(action="SELECT")
    bpy.context.view_layer.objects.active = rig
    bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE / f"{name}.blend"))
    bpy.ops.export_scene.fbx(
        filepath=str(EXPORT / f"{name}.fbx"), use_selection=True,
        object_types={"ARMATURE", "MESH"}, axis_forward="-Z", axis_up="Y",
        apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS", add_leaf_bones=False, bake_anim=True,
        bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False,
        bake_anim_simplify_factor=.1,
    )
    assert (EXPORT / f"{name}.fbx").stat().st_size > 1000


def assistant(visitor=False):
    reset()
    bones = [("Root", (0, 0, 0), (0, 0, .86), None),
             ("Pelvis", (0, 0, .86), (0, 0, 1.0), "Root"),
             ("Spine", (0, 0, 1.0), (0, 0, 1.44), "Pelvis"),
             ("Head", (0, 0, 1.44), (0, 0, 1.73), "Spine")]
    for side, sign in (("L", -1), ("R", 1)):
        x = .105 * sign
        shoulder = (.205 * sign, 0, 1.37)
        elbow = (.255 * sign, 0, 1.10)
        wrist = (.27 * sign, -.035, .9)
        bones.extend([
            (f"UpperArm.{side}", shoulder, elbow, "Spine"),
            (f"Forearm.{side}", elbow, wrist, f"UpperArm.{side}"),
            (f"Hand.{side}", wrist, (.27 * sign, -.045, .82), f"Forearm.{side}"),
            (f"Thigh.{side}", (x, 0, .88), (x, 0, .47), "Pelvis"),
            (f"Shin.{side}", (x, 0, .47), (x, 0, .10), f"Thigh.{side}"),
            (f"Foot.{side}", (x, 0, .10), (x, -.13, .06), f"Shin.{side}"),
        ])
    rig = armature("VisitorRig" if visitor else "AssistantRig", bones)
    box("Hip line", (0, 0, .87), (.36, .235, .18), "Slate", rig, "Pelvis", .045)
    box("Tailored coat", (0, 0, 1.23), (.435, .245, .48), "Coat", rig, "Spine", .07)
    box("Shirt inset", (0, -.127, 1.27), (.13, .025, .33), "Pine", rig, "Spine")
    box("Coat hem", (0, 0, .98), (.39, .23, .18), "Coat", rig, "Pelvis", .035)
    box("Staff badge", (-.125, -.132, 1.32), (.079, .016, .059), "Mint", rig, "Spine", .008)
    badge_image = bpy.data.images.new("StaffBadge", width=64, height=64, alpha=False)
    pixels = []
    for y in range(64):
        for x in range(64):
            background = (0.18, 0.62, 0.40)
            mark = 13 <= x <= 46 and 16 <= y <= 20
            mark = mark or any(left <= x < left + 6 and 27 <= y < top
                               for left, top in ((19, 38), (29, 43), (39, 50)))
            pixels.extend((.91, .98, .93, 1) if mark else (*background, 1))
    badge_image.pixels[:] = pixels
    badge_image.filepath_raw = str(EXPORT / "StaffBadge.png")
    badge_image.file_format = "PNG"
    if not visitor:
        badge_image.save()
    badge_image.pack()
    badge = bpy.data.materials.new("StaffBadge")
    badge.use_nodes = True
    badge.diffuse_color = (1, 1, 1, 1)
    image_node = badge.node_tree.nodes.new("ShaderNodeTexImage")
    image_node.image = badge_image
    badge.node_tree.links.new(image_node.outputs["Color"], badge.node_tree.nodes.get("Principled BSDF").inputs["Base Color"])
    bpy.ops.mesh.primitive_plane_add(size=1, location=(-.125, -.142, 1.32), rotation=(math.pi / 2, 0, 0))
    finish("UV-mapped staff card", (.067, .050, 1), "StaffBadge", rig, "Spine")
    ums = bpy.data.images.load(str(EXPORT.parent / "UMS" / "ums-emblem.png"))
    ums.pack()
    ums_material = bpy.data.materials.new("UMSEmblem")
    ums_material.use_nodes = True
    ums_material.diffuse_color = (1, 1, 1, 1)
    ums_node = ums_material.node_tree.nodes.new("ShaderNodeTexImage")
    ums_node.image = ums
    ums_shader = ums_material.node_tree.nodes.get("Principled BSDF")
    ums_material.node_tree.links.new(ums_node.outputs["Color"], ums_shader.inputs["Base Color"])
    ums_material.node_tree.links.new(ums_node.outputs["Alpha"], ums_shader.inputs["Alpha"])
    box("UMS chest badge backing", (.125, -.132, 1.32), (.077, .016, .077), "Coat", rig, "Spine", .005)
    bpy.ops.mesh.primitive_plane_add(size=1, location=(.125, -.143, 1.32), rotation=(math.pi / 2, 0, 0))
    finish("Official UMS chest emblem", (.067, .067, 1), "UMSEmblem", rig, "Spine")
    oval("Neck", (0, 0, 1.46), (.053, .054, .076), "Skin", rig, "Head")
    oval("Face", (0, -.008, 1.605), (.113, .096, .143), "Skin", rig, "Head")
    oval("Hair cap", (0, .018, 1.675), (.117, .096, .091), "Hair", rig, "Head")
    oval("Side-swept hair", (-.043, -.057, 1.703), (.080, .053, .043), "Hair", rig, "Head")
    oval("Nose", (0, -.104, 1.594), (.028, .032, .031), "Skin", rig, "Head")
    oval("Mouth", (0, -.096, 1.553), (.032, .009, .009), "Hair", rig, "Head")
    for side, sign in (("L", -1), ("R", 1)):
        x = .105 * sign
        oval("Ear", (.11*sign, .001, 1.596), (.023,.028,.037), "Skin", rig,"Head")
        oval("Eye", (.043*sign, -.095, 1.63), (.027,.012,.014), "Eye", rig,"Head")
        oval("Pupil", (.043*sign, -.106, 1.63), (.011,.004,.011), "Hair", rig,"Head")
        box("Brow", (.046*sign,-.094,1.653), (.043,.009,.008), "Hair", rig,"Head", .002)
        oval("Upper sleeve", (.225*sign, 0, 1.235), (.080,.091,.165), "Coat", rig, f"UpperArm.{side}")
        oval("Lower sleeve", (.263*sign, -.012, 1.015), (.060,.065,.132), "Coat", rig, f"Forearm.{side}")
        oval("Hand", (.27*sign, -.04, .855), (.047,.042,.073), "Skin", rig, f"Hand.{side}")
        oval("Trouser upper", (x, 0, .675), (.087,.096,.244), "Slate", rig, f"Thigh.{side}")
        oval("Trouser lower", (x, 0, .285), (.070,.077,.216), "Slate", rig, f"Shin.{side}")
        box("Shoe", (x, -.06, .050), (.135,.24,.10), "Hair", rig, f"Foot.{side}", .035)
    idle = action(rig, "Idle", [(1, {}), (45, {"Spine": (2,0,1), "Head": (-2,4,0)}), (90, {})])
    stride_a = {"Thigh.L": (24,0,0), "Thigh.R": (-24,0,0), "Shin.R": (26,0,0),
                "UpperArm.L": (-15,0,0), "UpperArm.R": (15,0,0)}
    stride_b = {name[:-1] + ("R" if name.endswith("L") else "L"): value for name,value in stride_a.items()}
    action(rig, "Walk", [(1,stride_a),(8,{"Shin.L": (16,0,0)}),(16,stride_b),
                         (23,{"Shin.R": (16,0,0)}),(31,stride_a)])
    action(rig, "Turn", [(1,{}),(18,{"Head": (0,24,0),"Spine": (0,16,0)}),
                         (34,{"Head": (0,-18,0),"Spine": (0,-10,0)}),(52,{})])
    work = {"Forearm.L": (-76,0,0), "Forearm.R": (-76,0,0), "Head": (10,0,0)}
    action(rig, "Workstation", [(1,{}),(23,work),(31,{**work,"Hand.L": (12,0,0)}),
                                (40,{**work,"Hand.R": (12,0,0)}),(54,work),(75,{})])
    if visitor:
        for piece in rig.children:
            if piece.type == "MESH" and piece.data.materials[0].name == "Coat":
                piece.data.materials[0] = bpy.data.materials["Pine"]
        box("Visitor shoulder yoke", (0, .118, 1.39), (.36, .035, .096), "Coat", rig, "Spine", .013)
        box("UMS uniform backing", (0, .139, 1.25), (.174, .025, .174), "Coat", rig, "Spine", .01)
        bpy.ops.mesh.primitive_plane_add(size=1, location=(0, .155, 1.25), rotation=(-math.pi / 2, 0, 0))
        finish("Official UMS uniform emblem", (.154, .154, 1), "UMSEmblem", rig, "Spine")
        reach = {"UpperArm.R": (-36,0,-7), "Forearm.R": (-62,0,0), "Head": (8,0,0)}
        action(rig, "Reach", [(1,{}),(12,reach),(17,{**reach,"Hand.R": (18,0,0)}),(30,{})])
        seated = {"Thigh.L": (-86,0,0), "Thigh.R": (-86,0,0),
                  "Shin.L": (86,0,0), "Shin.R": (86,0,0),
                  "UpperArm.L": (-12,0,0), "UpperArm.R": (-12,0,0),
                  "Forearm.L": (-32,0,0), "Forearm.R": (-32,0,0)}
        action(rig, "Sit", [(1,{}),(22,seated)], {22:-.34})
        action(rig, "Seated", [(1,seated),(40,{**seated,"Head": (0,6,0)}),(80,seated)],
               {1:-.34,40:-.34,80:-.34})
        action(rig, "Stand", [(1,seated),(22,{})], {1:-.34})
        sip = {"UpperArm.R": (-80,0,-35), "Forearm.R": (-115,0,0), "Head": (-8,0,0)}
        action(rig, "Drink", [(1,reach),(21,sip),(36,sip),(58,reach),(73,{})])
        export("ResearchVisitor", rig, idle, 90)
    else:
        export("ResearchAssistant", rig, idle, 90)


def rack():
    reset()
    rig = armature("RackRig", [("Housing", (0,0,0), (0,0,1), None),
                            ("Fan", (0,-.36,1.61), (0,-.55,1.61), "Housing")])
    box("Rack housing", (0,0,1.03), (.72,.65,2.06), "Slate", rig,"Housing", .034)
    for side in (-1, 1):
        box("Frame rail", (.32*side,-.34,1.02), (.043,.06,1.94), "Metal", rig,"Housing")
    for index in range(8):
        z = .26 + index*.129
        box("Replaceable compute tray", (0,-.34,z), (.54,.065,.103), "Glass", rig,"Housing", .008)
        for light in range(3):
            box("Status light", (.134+light*.043,-.378,z), (.017,.018,.028), "Mint", rig,"Housing", .004)
    oval("Fan hub", (0,-.365,1.61), (.07,.028,.07), "Metal", rig,"Fan")
    for index in range(5):
        angle = index*math.tau/5
        blade = box("Cooling fan blade", (.097*math.cos(angle),-.368,1.61+.097*math.sin(angle)),
                    (.17,.033,.061), "Metal", rig,"Fan", .012)
        blade.rotation_euler.y = -angle
    clip = action(rig,"Cooling",[(1,{}),(9,{"Fan":(0,90,0)}),(17,{"Fan":(0,180,0)}),
                               (25,{"Fan":(0,270,0)}),(33,{"Fan":(0,360,0)})])
    export("ServerRack",rig,clip,33)


def terminal():
    reset()
    rig = armature("TerminalRig", [("Base", (0,0,0),(0,0,1),None),
                                  ("Display", (0,-.035,1.11),(0,-.035,1.57),"Base")])
    box("Foot", (0,0,.07),(.65,.56,.14),"Slate",rig,"Base",.04)
    box("Column", (0,.08,.57),(.29,.29,1.03),"Metal",rig,"Base",.032)
    box("Input shelf", (0,-.13,1.02),(.67,.35,.095),"Slate",rig,"Base")
    for i in range(8):
        box("Input key", ((i-3.5)*.065,-.22,1.074),(.05,.057,.013),"Coat",rig,"Base",.003)
    box("Screen shell", (0,-.035,1.39),(.72,.12,.5),"Slate",rig,"Display",.032)
    box("Display panel", (0,-.101,1.39),(.645,.023,.425),"Glass",rig,"Display",.014)
    for i, height in enumerate((.075,.136,.108,.204,.165,.246)):
        box("Visualization column", ((i-2.5)*.083,-.118,1.233+height/2),(.046,.011,height),
            "Mint",rig,"Display",.002)
    clip=action(rig,"DisplaySurvey",[(1,{"Display":(-4,0,0)}),(60,{"Display":(7,0,0)}),
                                    (120,{"Display":(-4,0,0)})])
    export("ScientificTerminal",rig,clip,120)


def air_monitor():
    reset()
    rig = armature("MonitorRig", [("Housing", (0,0,0), (0,0,1), None),
                                  ("Inlet", (0,-.12,1.39), (0,-.12,1.59), "Housing")])
    box("Stand foot", (0,0,.07), (.75,.65,.14), "Slate", rig, "Housing", .055)
    box("Instrument support", (0,.07,.49), (.16,.19,.85), "Metal", rig, "Housing")
    box("Sensor enclosure", (0,0,1.13), (.65,.51,.52), "Coat", rig, "Housing", .06)
    box("Readout glass", (0,-.265,1.19), (.46,.035,.18), "Glass", rig, "Housing")
    for i, height in enumerate((.035,.07,.097,.06,.09)):
        box("Readout bar", ((i-2)*.062,-.286,1.124+height/2),
            (.038,.01,height), "Mint", rig, "Housing", .003)
    for i in range(5):
        box("Inlet grille", ((i-2)*.068,-.264,.985), (.038,.034,.105), "Slate", rig, "Housing", .007)
    box("Shielded inlet", (0,-.12,1.49), (.30,.26,.22), "Metal", rig, "Inlet", .035)
    tilt = action(rig, "InletCheck", [(1,{}),(30,{"Inlet": (0,0,18)}),(60,{})])
    export("AirMonitor", rig, tilt, 60)


def particulate_sampler():
    reset()
    rig = armature("SamplerRig", [("Housing", (0,0,0), (0,0,1), None),
                                  ("Hatch", (0,.19,1.30), (.25,.19,1.30), "Housing")])
    box("Base plate", (0,0,.075), (.82,.79,.15), "Slate", rig, "Housing", .05)
    box("Bench column", (0,0,.46), (.49,.54,.63), "Metal", rig, "Housing", .065)
    box("Sampling chamber", (0,0,1.045), (.76,.69,.50), "Coat", rig, "Housing", .055)
    box("Hatch plate", (0,0,1.30), (.69,.65,.09), "Pine", rig, "Hatch", .025)
    box("Hatch window", (0,-.013,1.35), (.47,.33,.025), "Glass", rig, "Hatch")
    box("Hatch grip", (0,-.283,1.374), (.23,.055,.066), "Gold", rig, "Hatch", .012)
    box("Readout", (-.11,-.354,1.095), (.37,.028,.13), "Glass", rig, "Housing")
    for i in range(3):
        box("Status indicator", (.18+i*.05,-.37,1.08), (.026,.023,.027), "Mint", rig, "Housing", .005)
    lid = action(rig, "OpenHatch", [(1,{}),(24,{"Hatch":(-65,0,0)}),
                                   (48,{"Hatch":(-65,0,0)}),(72,{})])
    export("ParticulateSampler", rig, lid, 72)


def water_cooler():
    reset()
    rig = armature("CoolerRig", [("Body", (0,0,0), (0,0,1), None),
                                 ("Lever", (0,-.31,.98), (0,-.42,.98), "Body")])
    box("Cooler plinth", (0,0,.07), (.63,.60,.14), "Slate", rig, "Body", .058)
    box("Cooler cabinet", (0,0,.60), (.59,.55,1.06), "Coat", rig, "Body", .068)
    box("Cup alcove", (0,-.285,.86), (.37,.035,.39), "Slate", rig, "Body", .042)
    box("Drip tray", (0,-.33,.682), (.36,.18,.06), "Metal", rig, "Body", .02)
    box("Tap", (0,-.367,1.01), (.055,.12,.078), "Metal", rig, "Body", .008)
    box("Tap lever", (0,-.416,.963), (.10,.06,.065), "Mint", rig, "Lever", .012)
    oval("Bottle", (0,.015,1.39), (.233,.226,.33), "Glass", rig, "Body")
    box("Bottle neck", (0,.015,1.14), (.23,.22,.15), "Metal", rig, "Body", .053)
    for z in (1.33,1.50):
        oval("Bottle band", (0,.015,z), (.225,.225,.032), "Coat", rig, "Body")
    lever = action(rig, "PressTap", [(1,{}),(10,{"Lever":(16,0,0)}),(29,{"Lever":(16,0,0)}),(40,{})])
    export("WaterCooler", rig, lever, 28)


def room_equipment():
    air_monitor()
    particulate_sampler()
    water_cooler()


if __name__ == "__main__":
    EXPORT.mkdir(parents=True, exist_ok=True)
    if "--visitor" in sys.argv:
        assistant(visitor=True)
    elif "--ums-uniforms" in sys.argv:
        assistant()
        assistant(visitor=True)
    elif "--room-equipment" in sys.argv:
        room_equipment()
    elif "--interactions" in sys.argv:
        assistant(visitor=True)
        water_cooler()
    else:
        assistant()
        rack()
        terminal()
        assistant(visitor=True)
        room_equipment()
