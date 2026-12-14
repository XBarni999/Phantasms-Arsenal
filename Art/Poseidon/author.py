"""Blender 5.2 procedural R-460 art. Run from the repository root."""
import bpy, math, numpy as np, struct, zlib
from pathlib import Path
from mathutils import Vector
from math import sin,cos,pi
root=Path(__file__).resolve().parents[2]
pack=root/'UnityAssets/PhantasmsArsenal/Packs/Poseidon'
art=Path(__file__).parent
stem='R_460_Poseidon'
bpy.ops.wm.read_factory_settings(use_empty=True)
rng=np.random.default_rng(460)
from PIL import Image,ImageDraw,ImageFont,ImageFilter
w,h=4096,2048
base=Image.new('RGB',(w,h),(208,212,211))
draw=ImageDraw.Draw(base)
relief=Image.new('L',(w,h),128)
depth=ImageDraw.Draw(relief)
finish=Image.new('RGBA',(w,h),(14,14,14,110))
pbr=ImageDraw.Draw(finish)
ink=(58,65,69)
dim=(142,150,152)
light=(236,238,232)
def seam(x,y,r,b):
    draw.line((x+2,y+2,r+2,b+2),light,2)
    draw.line((x,y,r,b),dim,3)
    draw.line((x,y,r,b),(87,95,97),1)
    depth.line((x,y,r,b),48,3)
def screw(x,y):
    draw.ellipse((x-3,y-2,x+3,y+4),fill=light)
    draw.ellipse((x-3,y-3,x+3,y+3),fill=(133,141,143),outline=(106,114,118))
    draw.line((x-1,y+1,x+1,y-1),ink)
    depth.ellipse((x-3,y-3,x+3,y+3),fill=78)
def hatch(x,y,r,b):
    draw.rounded_rectangle((x,y,r,b),10,fill=(199,204,204),outline=(97,103,105),width=2)
    draw.rounded_rectangle((x+3,y+3,r-3,b-3),8,outline=light,width=2)
    depth.rounded_rectangle((x,y,r,b),10,outline=34,width=3)
    for i in (x+11,r-11):
        for j in (y+11,b-11):screw(i,j)
def label(x,y,text,size,color=ink):
    draw.text((x,y),text,font=ImageFont.truetype('C:/Windows/Fonts/bahnschrift.ttf',size),fill=color,anchor='lt')
for i,(x,r) in enumerate(zip([0,182,554,910,1682,2310,2880,3230,3588,3702],[182,554,910,1682,2310,2880,3230,3588,3702,4096])):
    val=[155,201,208,202,211,205,211,207,199,223][i]
    draw.rectangle((x,0,r,1006),fill=(val,val+4,val+5) if i<9 else (223,222,214))
    pbr.rectangle((x,0,r,1006),fill=(18,18,18,[160,104,111,96,123,117,106,96,122,78][i]))
    if x:
        seam(x,0,x,1002)
        for j in range(6,1000,23):screw(x-9,j)
for y in (124,375,625,876):
    seam(174,y,3587,y)
    for i in range(246,3590,41):screw(i,y-8)
for y in (183,817):
    hatch(581,y-43,836,y+43)
    for i in range(12):
        x=613+i*17
        draw.rounded_rectangle((x,y-27,x+7,y+27),3,fill=ink)
        depth.rectangle((x,y-27,x+7,y+27),16)
for y in (55,458,545,941):
    hatch(1783,y-35,2167,y+35)
    hatch(2965,y-28,3128,y+28)
for y in (250,750):
    hatch(3294,y-50,3564,y+50)
    hatch(1103,y-61,1257,y+61)
    hatch(1926,y-46,2212,y+46)
    hatch(3011,y-40,3163,y+40)
    for x in (935,972):
        for j in range(y-65,y+65,25):screw(x,j)
# Paint the port side first, then lay out the starboard stencils in its own orientation.
for y,mirror in [(750,False),(250,True)]:
    if mirror:
        base=base.transpose(Image.Transpose.FLIP_LEFT_RIGHT)
        draw=ImageDraw.Draw(base)
    x=2376 if not mirror else 4096-2810
    label(x,y-94,'R-460',44,(68,78,83))
    label(x+151,y-91,'POSEIDON',16)
    label(x+151,y-70,'UA   /   0460-17',12)
    draw.line((x,y-47,x+260,y-47),dim,2)
    x=967 if not mirror else 4096-1068
    draw.rectangle((x,y-22,x+84,y+22),fill=(192,162,56))
    draw.rectangle((x,y-22,x+84,y),fill=(46,97,137))
    x=2936 if not mirror else 4096-3170
    label(x,y-101,'СЕРІЯ   04     № 017',17)
    for j in range(34):
        draw.line((x+j*4,y-78,x+j*4,y-58),ink,int(rng.integers(1,4)))
    if mirror:
        base=base.transpose(Image.Transpose.FLIP_LEFT_RIGHT)
        draw=ImageDraw.Draw(base)
for i,col in enumerate([(193,199,199),(87,92,96),(38,41,42),(121,119,114),(154,39,31),(213,216,212),(16,20,23),(197,151,79)]):
    draw.rectangle((i*512,1030,(i+1)*512-1,1310),fill=col)
    if i in (1,2,3,7):pbr.rectangle((i*512,1030,(i+1)*512-1,1310),fill=(206,206,206,169))
for offset in (0,1024,2048,3072):
    draw.rectangle((offset,1320,offset+1023,2047),fill=(208,213,214))
    for x in (145,186):
        seam(offset+x,1340,offset+x,2020)
        for j in range(1355,2010,28):screw(offset+x+9,j)
    seam(offset+92,1462,offset+950,1462)
    seam(offset+122,1920,offset+930,1920)
    for j in range(216,809,26):screw(offset+j,1911)
    hatch(offset+229,1750,offset+332,1834)
    label(offset+240,1706,'04  /  17',16)
    for j in range(3):draw.line((offset+244,1727+j*4,offset+312-j*11,1727+j*4),dim,2)
    for j in range(80):
        x=offset+int(rng.integers(100,840))
        y=int(rng.integers(1430,1915))
        draw.line((x,y,x+int(rng.integers(3,19)),y),(183,189,188))
paint=np.asarray(base,dtype='float32')
metal=np.array(finish)
height=(np.asarray(relief,dtype='float32')-128)/90
grain=rng.normal(0,2.2,(h,w)).astype('float32')
for scale,amount in [(12,2),(60,2.4),(173,2)]:
    noise=Image.fromarray(np.clip(rng.normal(128,25,(h//scale,w//scale)),0,255).astype('uint8'))
    grain+=(np.asarray(noise.resize((w,h),Image.Resampling.BICUBIC),dtype='float32')-128)*amount/25
for j in (250,750):
    for i in range(1010,2870):
        fade=min(1,(i-1010)/200,(2870-i)/200)
        grain[j-52:j+53,i]-=np.exp(-((np.abs(np.arange(-52,53))-28)/12)**2)*fade*24
for i in (182,554,910,1682,2310,2880,3230,3588,3702):
    grain[:1000,i-18:i+19]-=13*np.exp(-(np.arange(-18,19)/7)**2)
for i in range(2700):
    y,x=rng.integers(h),rng.integers(w)
    grain[y,x:x+rng.integers(1,24)]-=rng.uniform(3,26)
paint+=grain[:,:,None]
metal[:,:,3]=np.clip(metal[:,:,3]+grain*2,0,255)
dy,dx=np.gradient(height)
norm=np.stack([-dx,dy,np.ones_like(dx)],2)
norm=127.5+127.5*norm/np.linalg.norm(norm,axis=2,keepdims=True)
def save(tag,arr):
    def chunk(key,data):
        return struct.pack('>I',len(data))+key+data+struct.pack('>I',zlib.crc32(key+data))
    path=pack/'Materials'/(stem+'_'+tag+'.png')
    data=b''.join(bytes([0])+row.tobytes() for row in np.clip(arr,0,255).astype('uint8'))
    path.write_bytes(bytes.fromhex('89504e470d0a1a0a')+chunk(b'IHDR',struct.pack('>IIBBBBB',w,h,8,6 if arr.shape[2]==4 else 2,0,0,0))+chunk(b'IDAT',zlib.compress(data))+chunk(b'IEND',b''))
    return path
albedo=save('Albedo',paint)
save('Normal',norm)
save('MetallicSmoothness',metal)
mat=bpy.data.materials.new('M_R460_Poseidon')
mat.use_nodes=True
nodes=mat.node_tree.nodes
bs=nodes.get('Principled BSDF')
tex=nodes.new('ShaderNodeTexImage')
tex.image=bpy.data.images.load(str(albedo))
tex.image.pack()
mat.node_tree.links.new(tex.outputs[0],bs.inputs['Base Color'])
bs.inputs['Roughness'].default_value=.36
bs.inputs['Metallic'].default_value=.19
def part(verts,faces,color,bevel=0):
    mesh=bpy.data.meshes.new('panel')
    mesh.from_pydata(verts,[],faces)
    mesh.materials.append(mat)
    obj=bpy.data.objects.new('panel',mesh)
    bpy.context.collection.objects.link(obj)
    uv=mesh.uv_layers.new()
    for p in mesh.polygons:
        indices=list(p.vertices)
        seam=any(i%64==63 for i in indices)
        for loop,i in zip(p.loop_indices,indices):
            x,y,z=verts[i]
            if color is None:
                spin=(64 if seam and i%64==0 else i%64)/64
                uv.data[loop].uv=(z/5.67,1-(.001+spin*.486))
            elif color in (8,9):
                r=math.hypot(x,y)
                u=(z-1.54)/.79 if color==8 else (z-.13)/.66
                v=(r-.202)/.492 if color==8 else (r-.18)/.296
                region=(2 if color==9 else 0)+(1 if x*y<0 else 0)
                uv.data[loop].uv=((region*1024+128+u*730)/4096,1-(1940-v*510)/2048)
            else:uv.data[loop].uv=((color+.5)/8+.018*(z-2.8),.43+.06*(x+y))
    if bevel:
        bpy.context.view_layer.objects.active=obj
        mod=obj.modifiers.new('Edge','BEVEL')
        mod.width=bevel
        mod.segments=2
        bpy.ops.object.modifier_apply(modifier=mod.name)
    return obj
def tube(profile,col,cy=0):
    verts=[(r*cos((j-16)*pi/32),cy+r*sin((j-16)*pi/32),z) for z,r in profile for j in range(64)]
    faces=[]
    for i in range(len(profile)-1):
        for j in range(64):
            a=i*64+j
            b=i*64+(j+1)%64
            faces.append((a,b,b+64,a+64))
    faces.extend([tuple(reversed(range(64))),tuple(range(len(verts)-64,len(verts)))])
    obj=part(verts,faces,col)
    for p in obj.data.polygons:p.use_smooth=len(p.vertices)==4
    return obj
body=tube([(.09,.153),(.145,.184),(.24,.204),(.96,.212),(1.32,.219),(4.95,.219),(5.12,.214),(5.18,.208)]+[(5.18+.49*sin(i*pi/40),max(.001,.208*cos(i*pi/40))) for i in range(1,21)],None)
tube([(0,.155),(.018,.162),(.105,.16),(.115,.15)],3)
tube([(-.001,.135),(.006,.139)],6)
tube([(-.002,.069),(.004,.07)],2)
for z,r in [(.13,.18),(.25,.205),(1.26,.22),(4.967,.22),(5.125,.215)]:
    tube([(z,r-.003),(z+.004,r+.001),(z+.012,r+.001),(z+.015,r-.003)],1)
def blade(angle,poly,t,col,bevel=.004):
    a=angle*pi/180
    verts=[(r*cos(a)-s*sin(a),r*sin(a)+s*cos(a),z) for s in [-t/2,t/2] for z,r in poly]
    n=len(poly)
    part(verts,[tuple(reversed(range(n))),tuple(range(n,n*2))]+[(i,(i+1)%n,(i+1)%n+n,i+n) for i in range(n)],col,bevel)
for a in (45,135,225,315):
    blade(a,[(1.56,.202),(2.33,.207),(1.897,.694),(1.54,.694)],.028,8,.008)
    blade(a,[(1.49,.201),(2.41,.202),(2.27,.246),(1.58,.246)],.081,0)
    blade(a,[(.13,.179),(.79,.204),(.432,.476),(.189,.476)],.028,9)
    blade(a,[(.08,.172),(.89,.191),(.72,.244),(.18,.244)],.07,5)
    blade(a,[(1.55,.67),(1.912,.67),(1.9,.69),(1.55,.69)],.029,0,.001)

for a in [0,180]:
    blade(a,[(1.43,.196),(3.96,.208),(3.76,.262),(1.62,.251)],.088,0,.012)
    blade(a,[(1.56,.247),(3.8,.255),(3.7,.267),(1.72,.26)],.046,5)
    blade(a,[(4.62,.212),(4.88,.212),(4.87,.235),(4.64,.235)],.068,4)
    blade(a,[(.18,.178),(.99,.205),(.81,.261),(.28,.245)],.085,5,.015)
blade(270,[(.51,.18),(2.56,.208),(2.49,.333),(1.86,.342),(.83,.282)],.215,0,.032)
blade(270,[(2.49,.238),(2.551,.23),(2.498,.324),(2.47,.324)],.174,6)
bpy.ops.object.select_all(action='SELECT')
bpy.context.view_layer.objects.active=body
bpy.ops.object.join()
bpy.ops.object.mode_set(mode='EDIT')
bpy.ops.mesh.select_all(action='SELECT')
bpy.ops.mesh.normals_make_consistent(inside=False)
bpy.ops.object.mode_set(mode='OBJECT')
body.name=body.data.name='R460_Poseidon'
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(art/'Poseidon.blend'))
bpy.ops.export_scene.fbx(filepath=str(pack/'Models'/(stem+'.fbx')),use_selection=True,apply_scale_options='FBX_SCALE_UNITS',axis_forward='-Z',axis_up='Y',bake_space_transform=False,add_leaf_bones=False,path_mode='STRIP')
bpy.ops.wm.obj_export(filepath=str(pack/'Models'/(stem+'.obj')),export_materials=False,forward_axis='Y',up_axis='Z')
