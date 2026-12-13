import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

out = Path(sys.argv[sys.argv.index("--") + 1])
out.mkdir(parents=True, exist_ok=True)
preview = Path(sys.argv[sys.argv.index("--") + 2])

def material(name, color, metal=0.25, roughness=0.42):
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1)
    mat.use_nodes = True
    shader = mat.node_tree.nodes.get("Principled BSDF")
    shader.inputs["Base Color"].default_value = (*color, 1)
    shader.inputs["Metallic"].default_value = metal
    shader.inputs["Roughness"].default_value = roughness
    return mat

def mesh(name, verts, faces, mat, collection, smooth=False, bevel=0):
    data = bpy.data.meshes.new(name)
    data.from_pydata(verts, [], faces)
    data.update()
    model = bpy.data.objects.new(name, data)
    collection.objects.link(model)
    data.materials.append(mat)
    for face in data.polygons:
        face.use_smooth = smooth and len(face.vertices) == 4
    if bevel:
        modifier = model.modifiers.new("Edge bevel", "BEVEL")
        modifier.width = bevel
        modifier.segments = 2
        model.modifiers.new("Weighted normals", "WEIGHTED_NORMAL")
    return model

def shell(name, profile, mat, collection, closed=False, sides=64):
    verts = [(r * math.cos(i * math.tau / sides), y, r * math.sin(i * math.tau / sides))
             for y, r in profile for i in range(sides)]
    faces = []
    count = len(profile)
    for row in range(count if closed else count - 1):
        a, b = row * sides, ((row + 1) % count) * sides
        for i in range(sides):
            j = (i + 1) % sides
            faces.append((a+i, b+i, b+j, a+j))
    if not closed:
        faces += [tuple(range(sides)), tuple(reversed(range((count-1)*sides, count*sides)))]
    obj = mesh(name, verts, faces, mat, collection, smooth=True)
    uv = obj.data.uv_layers.new(name="UVMap")
    if mat.name.startswith("MPBM"):
        back, front = -2.31, 2.27
    else:
        back, front = -1.535, 1.573
    for face in obj.data.polygons:
        columns = [obj.data.loops[i].vertex_index % sides for i in face.loop_indices]
        wraps = 0 in columns and sides-1 in columns and len(columns) == 4
        for loop in face.loop_indices:
            vert = obj.data.loops[loop].vertex_index
            col = vert % sides
            turn = (sides if wraps and col == 0 else col)/sides
            uv.data[loop].uv = ((verts[vert][1]-back)/(front-back), turn)
    return obj

def fin_set(name, poly, thickness, angles, mat, collection):
    for index, degrees in enumerate(angles, 1):
        angle = math.radians(degrees)
        verts = [(radius * math.cos(angle) - across * math.sin(angle), y,
                  radius * math.sin(angle) + across * math.cos(angle))
                 for across in (-thickness/2, thickness/2) for y, radius in poly]
        n = len(poly)
        faces = [tuple(reversed(range(n))), tuple(range(n, 2*n))]
        faces += [(i, (i+1)%n, (i+1)%n+n, i+n) for i in range(n)]
        mesh(f"{name}_{index:02}", verts, faces, mat, collection, bevel=0 if name=="Inspection_stencil" else 0.003)

def box(name, center, size, mat, collection):
    x, y, z = center
    a, b, c = (v/2 for v in size)
    verts = [(x-a,y-b,z-c),(x+a,y-b,z-c),(x+a,y+b,z-c),(x-a,y+b,z-c),
             (x-a,y-b,z+c),(x+a,y-b,z+c),(x+a,y+b,z+c),(x-a,y+b,z+c)]
    faces = [(3,2,1,0),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)]
    return mesh(name, verts, faces, mat, collection, bevel=0.007)

def painted_body(kind, out):
    import numpy as np, struct, zlib
    heavy = kind == "MPBM"
    w,h=2048,1024 if heavy else 512
    rng=np.random.default_rng(540 if heavy else 112)
    base=np.array([49,49,51] if heavy else [211,213,210])
    y,x=np.mgrid[:h,:w]
    a=np.zeros((h,w,3),dtype=float)+base
    def rect(l,t,r,b,c):
        a[t:b,l:r]=c
    shade=base*.56
    high=base+23
    for s in ([270,350,760,829,888,1127,1265,1498,1740] if heavy else [135,318,641,863,1318,1632,1828]):
        rect(s-4,0,s+6,h,base-9)
        rect(s,0,s+2,h,shade)
        rect(s+2,0,s+4,h,high)
        for t in range(15,h,32):
            for i in [s-10,s+9]:
                rect(i-2,t-1,i+2,t+3,high)
                rect(i-2,t-2,i+2,t+1,shade*.6)
    if heavy:
        rect(960,0,982,h,[202,156,21])
        rect(982,0,985,h,[238,196,48])
        for i in range(4,h,14): rect(966,i,975,i+6,[65,52,31])
        a[:,1740:]*=.53
        a[:,1910:]*=.62
    for t in range(h//8,h,h//4):
        for l,r,b in [(378,736,43),(779,811,26),(1290,1448,24)]:
            rect(l,t-b,r,t+b,shade)
            rect(l+2,t-b+2,r-2,t+b-2,high)
            rect(l+4,t-b+4,r-3,t+b-3,base+6)
            for k in [l+8,r-10]:
                for j in [t-b+8,t+b-10]: rect(k,j,k+3,j+3,shade)
        for k in range(11):
            rect(403+k*10,t-15,407+k*10,t+15,shade)
        ink=[185,152,65] if heavy else [108,111,112]
        for j in range(5):
            for k in range(10-j):
                i=1007+7*k
                rect(i,t-11+5*j,i+int(rng.integers(2,7)),t-8+5*j,ink)
        for j in range(-22,23):
            i=1176+j
            for v in [t+j,t-j]: rect(i,v-3,i+1,v+4,[168,44,32] if heavy else [157,74,57])
        rect(1173,t-16,1180,t+16,ink)
        rect(1166,t-4,1187,t+4,ink)
        for i in range(1540,1588,14): rect(i,t-6,i+6,t+6,ink)
    grain=rng.normal(0,2.1,(h,w))+rng.normal(0,1.3,(h,1))
    for scale in (8,32,64):
        detail=rng.normal(0,2,(h//scale,w//scale)).repeat(scale,0).repeat(scale,1)
        for k in range(int(math.log2(scale))):
            for axis in (0,1): detail=(detail+np.roll(detail,2**k,axis))/2
        grain+=detail
    for i in range(570):
        l,t=rng.integers(0,w),rng.integers(0,h)
        grain[t,l:l+rng.integers(1,19)]+=rng.uniform(-13,21)
    pixels=np.clip(a+grain[:,:,None],0,255).astype('uint8')
    rows=[bytes([0])+row.tobytes() for row in pixels]
    width,height=w,h
    def chunk(tag, data):
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", zlib.crc32(tag+data))
    path = out / f"{kind}_BaseColor.png"
    path.write_bytes(bytes.fromhex("89504e470d0a1a0a")
                     + chunk(b"IHDR", struct.pack(">IIBBBBB",width,height,8,2,0,0,0))
                     + chunk(b"IDAT", zlib.compress(b"".join(rows), 8)) + chunk(b"IEND", b""))
    mat = material(f"{kind} airframe", (.034,.035,.032) if heavy else (.46,.48,.44),
                   .52 if heavy else .15, .36 if heavy else .50)
    nodes = mat.node_tree.nodes
    tex = nodes.new("ShaderNodeTexImage")
    tex.name = "Airframe Base Color"
    tex.image = bpy.data.images.load(str(path))
    tex.image.pack()
    mat.node_tree.links.new(tex.outputs["Color"], nodes.get("Principled BSDF").inputs["Base Color"])
    return mat



def build(kind):
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    collection = bpy.data.collections.new(kind)
    scene.collection.children.link(collection)
    dark = material("Graphite", (0.029, 0.030, 0.027), 0.48)
    alloy = material("Machined alloy", (0.13, 0.14, 0.14), 0.67)
    throat = material("Nozzle interior", (0.013, 0.015, 0.015), 0.4)
    angles = (45, 135, 225, 315)
    paint = painted_body(kind, out)
    if kind == "MPBM":
        tip = material("Oxide red nose", (.14,.027,.016), .28, .45)
        shell("Motor_casing", [(-2.21,.226),(-2.14,.273),(-1.90,.285),(-1.10,.294),(-.76,.305),(-.42,.340)], paint, collection)
        shell("Burst_section", [(-.43,.339),(-.37,.353),(.28,.353),(.54,.331)], paint, collection)
        shell("Nose_casing", [(.53,.332),(.79,.307),(1.06,.268),(1.34,.224),(1.67,.169),(1.96,.099),(2.04,.078)], paint, collection)
        shell("Sensor_cap", [(2.038,.079),(2.20,.029),(2.27,.004)], tip, collection)
        shell("Aft_joint_collar", [(-1.43,.293),(-1.415,.307),(-1.377,.307),(-1.36,.295)], alloy, collection)
        shell("Forward_joint_collar", [(-.43,.338),(-.408,.348),(-.39,.355)], dark, collection)
        shell("Nozzle", [(-2.31,.215),(-2.17,.235),(-2.17,.134),(-2.31,.164)], alloy, collection, closed=True)
        shell("Motor_throat", [(-2.22,.166),(-2.145,.134)], throat, collection)
        fin_set("Tail_fin", [(-2.13,.232),(-1.48,.281),(-1.58,.453),(-1.98,.527),(-2.17,.501)], .028, angles, dark, collection)
        fin_set("Aft_structural_rail", [(-1.84,.276),(-.48,.331),(-.62,.369),(-1.78,.331)], .061, angles, dark, collection)
        for y,r in [(-1.94,.284),(-.51,.333),(-.346,.354),(.52,.335),(1.057,.269),(1.64,.175)]:
            shell("Panel_rim",[(y-.011,r-.002),(y-.006,r+.005),(y+.008,r+.004),(y+.014,r-.005)],dark,collection)
        for angle in range(0,360,90):
            fin_set("Inset_longeron",[(-1.37,.285),(-.47,.326),(-.53,.351),(-1.36,.31)],.116,[angle],dark,collection)
            fin_set("Rail_highlight",[(-1.315,.305),(-.55,.344),(-.59,.351),(-1.31,.313)],.035,[angle],alloy,collection)
        for y, z in ((-1.00,.306), (-.23,.351)):
            box("Heavy_mount_lug", (0,y,z), (.128,.17,.057), dark, collection)
    else:
        pale = material("Fin enamel", (.51,.53,.49), .18, .51)
        tip = material("Pale seeker window", (.37,.40,.36), .33, .26)
        shell("Motor_casing", [(-1.46,.096),(-1.37,.115),(-1.27,.123),(-.66,.123),(-.60,.119)], paint, collection)
        shell("Control_section", [(-.61,.120),(-.55,.126),(.95,.126),(.99,.121)], paint, collection)
        shell("Nose_casing", [(.98,.122),(1.16,.120),(1.34,.109),(1.47,.088)], paint, collection)
        shell("Seeker_dome", [(1.465,.09),(1.51,.073),(1.552,.044),(1.573,.009)], tip, collection)
        shell("Nozzle", [(-1.535,.101),(-1.437,.104),(-1.42,.061),(-1.535,.076)], alloy, collection, closed=True)
        shell("Motor_throat", [(-1.445,.063),(-1.411,.066)], throat, collection)
        fin_set("Broad_tail", [(-1.47,.097),(-.75,.119),(-.92,.307),(-1.39,.307),(-1.47,.267)], .023, angles, pale, collection)
        fin_set("Nose_control_fin", [(.49,.121),(1.18,.113),(.98,.222),(.81,.226),(.67,.188)], .017, angles, pale, collection)
        for y,r in [(-1.33,.120),(-.58,.125),(.974,.124),(1.457,.092)]:
            shell("Flush_seal",[(y-.005,r-.002),(y-.003,r+.002),(y+.004,r+.002),(y+.006,r-.003)],alloy,collection)
        fin_set("Spine",[(-1.43,.10),(1.30,.102),(1.26,.121),(.86,.139),(-1.29,.139)],.026,[0,180],pale,collection)
        for l,r in [(-1.32,-1.16),(.813,.946)]:
            b=.214 if l<0 else .163
            for start,end,inside,top in [(l,r,b,b+.007),(l,r,b+.042,b+.049),(l,l+.007,b,b+.049),(r-.007,r,b,b+.049)]:
                fin_set("Inspection_stencil",[(start,inside),(end,inside),(end,top),(start,top)],.024 if l<0 else .018,angles,alloy,collection)
        for y in (-.62, .49):
            box("Rail_shoe", (0,y,.132), (.06,.13,.027), pale, collection)

    # Recalculate outward normals, weld each airframe into one mesh object with
    # material slots, and keep its pivot at the center of the preview airframe.
    bpy.ops.object.select_all(action="DESELECT")
    for obj in collection.objects:
        obj.select_set(True)
    body = next(obj for obj in collection.objects if obj.name.startswith("Motor_casing"))
    bpy.context.view_layer.objects.active = body
    for obj in list(collection.objects):
        bpy.context.view_layer.objects.active = obj
        for modifier in list(obj.modifiers):
            bpy.ops.object.modifier_apply(modifier=modifier.name)
    bpy.context.view_layer.objects.active = body
    bpy.ops.object.join()
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.mesh.normals_make_consistent(inside=False)
    bpy.ops.object.mode_set(mode="OBJECT")
    body.name = kind + "_Prototype"
    body.data.name = body.name
    bpy.context.preferences.filepaths.save_version = 0
    bpy.ops.wm.save_as_mainfile(filepath=str(out / f"{kind}_Prototype.blend"))
    bpy.ops.export_scene.fbx(filepath=str(out / f"{kind}_Prototype.fbx"),
                            use_selection=True, object_types={"MESH"},
                            axis_forward="-Z", axis_up="Y", apply_scale_options="FBX_SCALE_UNITS",
                            bake_space_transform=True, add_leaf_bones=False, path_mode="COPY", embed_textures=True)
    print(f"MODEL {kind} {tuple(round(x,3) for x in body.dimensions)} {len(body.data.polygons)} faces")
    return body

build("MPBM")
build("QAAM")
bpy.ops.wm.read_factory_settings(use_empty=True)
for kind, x in (("MPBM", -1.05), ("QAAM", 1.03)):
    with bpy.data.libraries.load(str(out / f"{kind}_Prototype.blend")) as (src, dst):
        dst.objects = [f"{kind}_Prototype"]
    for obj in dst.objects:
        bpy.context.scene.collection.objects.link(obj)
        obj.location.x = x
        obj.location.z = .56 if kind == "MPBM" else .31

floor = material("Studio ground", (.062,.069,.071), .08)
bpy.ops.mesh.primitive_plane_add(size=200)
bpy.context.object.data.materials.append(floor)

def aim(obj, point):
    obj.rotation_euler = (Vector(point) - obj.location).to_track_quat("-Z", "Y").to_euler()

def light(name, pos, power, size, color):
    bpy.ops.object.light_add(type="AREA", location=pos)
    obj = bpy.context.object
    obj.name = name
    obj.data.energy = power
    obj.data.shape = "DISK"
    obj.data.size = size
    obj.data.color = color
    aim(obj, (0,0,0))

light("Key", (0,-1,6), 930, 4.0, (0.94,0.97,1))
light("Rim", (-4,2.5,3), 560, 3.0, (0.52,0.74,1))
light("Fill", (3,-3,3), 280, 3.5, (1,.77,.56))
bpy.ops.object.camera_add(location=(5.5, -4.2, 7.4))
scene = bpy.context.scene
scene.camera = bpy.context.object
aim(scene.camera, (0,0,.22))
scene.camera.rotation_euler.rotate_axis("Z", math.radians(43))
scene.camera.location += scene.camera.rotation_euler.to_matrix() @ Vector((0,0.21,0))
scene.camera.data.type = "ORTHO"
scene.camera.data.ortho_scale = 5.75
scene.render.engine = "CYCLES"
scene.cycles.samples = 9
scene.cycles.use_denoising = True
scene.render.resolution_x = 1650
scene.render.resolution_y = 1120
scene.render.resolution_percentage = 100
scene.render.filepath = str(preview)
bpy.ops.render.render(write_still=True)
