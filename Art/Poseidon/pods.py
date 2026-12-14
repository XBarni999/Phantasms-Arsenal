"""Build the cosmetic twin pod mesh in TEL-local coordinates."""
import bpy,math
from math import sin,cos,pi
from pathlib import Path
from mathutils import Vector
from PIL import Image,ImageDraw,ImageFont
import numpy as np
root=Path(__file__).resolve().parents[2]
pack=root/'UnityAssets/PhantasmsArsenal/Packs/Poseidon'
bpy.ops.wm.read_factory_settings(use_empty=True)
a=Image.new('RGB',(2048,1024),(89,94,72))
d=ImageDraw.Draw(a)
for i,c in enumerate([(53,60,48),(103,107,86),(45,48,42),(127,126,107),(22,24,22),(162,159,130),(174,139,61),(68,74,60)]):
    d.rectangle((i*256,768,(i+1)*256-1,1023),fill=c)
for y in (5,188,380,573,760):
    d.line((0,y,2047,y),(49,55,45),3)
    d.line((0,y+2,2047,y+2),(122,125,101),2)
    for x in range(9,2040,21):
        d.ellipse((x,y+4,x+3,y+7),fill=(48,52,45))
for x in (180,780,1280,1890):
    d.line((x,0,x,767),(41,46,34),3)
for y in (70,442):
    stamp=Image.new('L',(206,32),0)
    ImageDraw.Draw(stamp).text((0,0),'R-460   //   02',font=ImageFont.truetype('C:/Windows/Fonts/consolab.ttf',23),fill=255)
    stamp=stamp.transpose(Image.Transpose.FLIP_TOP_BOTTOM if y==442 else Image.Transpose.FLIP_LEFT_RIGHT)
    a.paste((191,190,159),(1508,393 if y==442 else 728,1714,425 if y==442 else 760),stamp)

    for x in (225,1830): d.rectangle((x,y-25,x+22,y+65),fill=(178,152,83))
rng=np.random.default_rng(46)
noise=rng.normal(0,3,(1024,2048))+rng.normal(0,1.6,(1024,1))
for i in range(2600):
    y,x=rng.integers(1024),rng.integers(2048)
    noise[y,x:x+rng.integers(1,24)]+=rng.uniform(-25,31)
path=pack/'Materials/PoseidonPod.png'
Image.fromarray(np.clip(np.asarray(a,dtype=float)+noise[:,:,None],0,255).astype('uint8')).save(path)
mat=bpy.data.materials.new('PoseidonPod')
mat.use_nodes=True
tex=mat.node_tree.nodes.new('ShaderNodeTexImage')
tex.image=bpy.data.images.load(str(path))
tex.image.pack()
bs=mat.node_tree.nodes.get('Principled BSDF')
bs.inputs['Metallic'].default_value=.32
bs.inputs['Roughness'].default_value=.5
mat.node_tree.links.new(tex.outputs[0],bs.inputs['Base Color'])
def piece(v,f,index,smooth=False):
    m=bpy.data.meshes.new('pod')
    m.from_pydata(v,[],f)
    obj=bpy.data.objects.new('pod',m)
    bpy.context.collection.objects.link(obj)
    m.materials.append(mat)
    uv=m.uv_layers.new()
    for p in m.polygons:
        p.use_smooth=smooth
        wrap=any(i%48==47 for i in p.vertices)
        for loop,i in zip(p.loop_indices,p.vertices):
            x,y,z=v[i]
            turn=(48 if wrap and i%48==0 else i%48)/48
            uv.data[loop].uv=(.015+z*.138, .256+.74*turn) if index<0 else ((index+.5)/8+(z-3.4)*.014,.11+.04*y)
    return obj
def band(z,r,b,s,index):
    v=[(cx+rad*cos(i*pi/24),cy+rad*sin(i*pi/24),depth) for depth,rad in [(z,r),(b,s)] for i in range(48)]
    return piece(v,[(i,(i+1)%48,(i+1)%48+48,i+48) for i in range(48)],index,z!=b)
def box(x,y,z,w,h,l,col):
    v=[(x+w*i/2,y+h*j/2,z+l*k/2) for i in (-1,1) for j in (-1,1) for k in (-1,1)]
    obj=piece(v,[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)],col)
    bpy.context.view_layer.objects.active=obj
    mod=obj.modifiers.new('edge','BEVEL')
    mod.width=.012
    bpy.ops.object.modifier_apply(modifier=mod.name)
for cx,cy,end in [(-.65,.89,6.86),(.44,.83,6.93)]:
    body=band(-.08,.491,end,.491,-1)
    band(end,.441,-.08,.441,4)
    band(end,.491,end,.441,3)
    band(-.08,.441,-.08,.491,2)
    for z,sign in [(-.08,-1)]:
        profile=[(0,.441),(.018,.466),(.046,.466),(.058,.445),(.058,.399),(.046,.39),(.046,.365),(.062,.35),(.079,0)]
        if sign<0: profile=profile[::-1]
        for (a,r),(b,s) in zip(profile,profile[1:]):
            band(z+sign*a,r,z+sign*b,s,2 if max(r,s)==.399 else 7 if max(r,s)<=.365 else 1)
        for i in range(8):
            ang=i*pi/4
            box(cx+.422*cos(ang),cy+.422*sin(ang),z+sign*.062,.032,.032,.014,2)
        box(cx,cy,z+sign*.08,.27,.047,.018,0)
        box(cx,cy,z+sign*.091,.13,.021,.008,6)
    for z in (-.06,.36,1.54,3.18,4.85,6.36,end-.12):
        band(z,.49,z+.014,.524,3)
        band(z+.014,.524,z+.10,.524,0)
        band(z+.10,.524,z+.115,.49,1)
        for angle in range(0,360,45):
            a=math.radians(angle)
            box(cx+.523*cos(a),cy+.523*sin(a),z+.054,.026,.026,.049,3)
    for y in [.23,-.23]:
        box(cx+(-.44 if cx<0 else .44),cy+y,3.42,.036,.045,6.5,7)
    box(cx,.19,3.43,.36,.22,6.9,0)
    for z in (.43,1.59,3.23,4.9,6.4):
        box(cx,.33,z,.72,.18,.17,7)
        box(cx,.22,z,.82,.078,.21,1)
for z in (.43,1.59,3.23,4.9,6.4):
    box(-.105,.09,z,2.12,.18,.17,0)
box(-.105,.005,3.42,.75,.23,6.91,7)
bpy.ops.object.select_all(action='SELECT')
bpy.context.view_layer.objects.active=body
bpy.ops.object.join()
body.name=body.data.name='PoseidonPod'
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(Path(__file__).parent/'PoseidonPod.blend'))
# Mirror vertices directly. Applying negative object scale can already
# reverse the winding in Blender, so avoid a second implicit reversal.
for vertex in body.data.vertices:
    vertex.co.x *= -1
body.data.flip_normals()
body.data.update()
walls = [p for p in body.data.polygons if p.use_smooth and p.area > .42]
assert len(walls) == 96 and all(
    p.normal.x * (p.center.x - (-.44 if p.center.x < .105 else .65))
    + p.normal.y * (p.center.y - (.83 if p.center.x < .105 else .89)) > .48
    for p in walls), "Inverted exterior"
bpy.ops.export_scene.fbx(filepath=str(pack/'Models/PoseidonPod.fbx'),use_selection=True,apply_scale_options='FBX_SCALE_UNITS',axis_forward='-Z',axis_up='Y',bake_space_transform=False,path_mode='STRIP')

# Independent cosmetic cap, local +Z is the front of the pod.
bpy.ops.object.select_all(action='DESELECT')
cx=cy=0
cap=band(0,0,0,.441,2)
for (a,r),(b,s) in zip(profile[::-1],profile[::-1][1:]):
    band(a,r,b,s,2 if max(r,s)==.399 else 7 if max(r,s)<=.365 else 1)
for i in range(8):
    ang=i*pi/4
    box(.422*cos(ang),.422*sin(ang),.062,.032,.032,.014,2)
box(0,0,.08,.27,.047,.018,0)
box(0,0,.091,.13,.021,.008,6)
for obj in bpy.context.scene.objects:
    obj.select_set(obj != body)
bpy.context.view_layer.objects.active=cap
bpy.ops.object.join()
cap.name=cap.data.name='PoseidonPodCap'
bpy.ops.export_scene.fbx(filepath=str(pack/'Models/PoseidonPodCap.fbx'),use_selection=True,apply_scale_options='FBX_SCALE_UNITS',axis_forward='-Z',axis_up='Y',bake_space_transform=False,path_mode='STRIP')
