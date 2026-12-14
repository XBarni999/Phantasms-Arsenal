"""Rebuild game art, keeping original prefab object names and local axes."""
from pathlib import Path
import bpy,bmesh,math
from PIL import Image,ImageDraw,ImageFont
import numpy as np
home=Path(__file__).resolve().parent
pack=home.parents[1]/'UnityAssets/PhantasmsArsenal/Packs/Apex'
bpy.context.preferences.filepaths.save_version=0
def export(name):
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(home/(name+'.blend')))
    bpy.ops.export_scene.fbx(filepath=str(pack/'Models'/(name+'.fbx')),apply_scale_options='FBX_SCALE_UNITS',axis_forward='-Z',axis_up='Y',path_mode='STRIP',bake_anim=False)
def surface(im,name):
    a=np.asarray(im).astype(float)
    a+=np.random.default_rng(17).normal(0,3,(*a.shape[:2],1))
    p=pack/'Textures'/(name+'.png')
    Image.fromarray(a.clip(0,255).astype('uint8')).save(p)
    return p
def material(m,path):
    m.use_nodes=True
    tree=m.node_tree
    t=tree.nodes.new('ShaderNodeTexImage')
    t.image=bpy.data.images.load(str(path))
    t.image.pack()
    bs=tree.nodes.get('Principled BSDF')
    tree.links.new(t.outputs[0],bs.inputs['Base Color'])
    bs.inputs['Roughness'].default_value=.48
def mesh(name,v,f):
    m=bpy.data.meshes.new(name)
    m.from_pydata(v,[],f)
    bm=bmesh.new()
    bm.from_mesh(m)
    bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
    bm.to_mesh(m)
    bm.free()
    return m
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(home/'Original.fbx'))
h=bpy.data.objects['Apex_Kamikaze_Airframe']
paint=h.data.materials[0]
im=Image.new('RGB',(2048,2048),(117,131,139))
d=ImageDraw.Draw(im)
def pt(x,y):return (round(1024+x*840),round(1120-y*840))
ink=(35,44,51)
light=(202,208,202)
gold=(232,157,49)
def label(x,y,text,size,color):
    font=ImageFont.truetype('C:/Windows/Fonts/consolab.ttf',size)
    t=Image.new('L',(size*len(text),size*2))
    ImageDraw.Draw(t).text((0,0),text,font=font,fill=255)
    t=t.crop(t.getbbox()).rotate(180)
    u,v=pt(x,y)
    im.paste(color,(u-t.width//2,v-t.height//2),t)
for s in [-1,1]:
    def poly(points,c):d.polygon([pt(s*x,y) for x,y in points],fill=c)
    def line(points,c=ink,w=2):d.line([pt(s*x,y) for x,y in points],c,w)
    def seam(points):
        line([(x,y-.003) for x,y in points],(162,173,177),2)
        line(points,(54,65,72),2)
    poly([(0,1.25),(.28,1.25),(.24,.46),(.49,.04),(.79,-.32),(1.16,-.74),(1.16,1.28)],(73,88,98))
    poly([(0,1.02),(.29,1.04),(.23,1.24),(0,1.24)],(64,74,81))
    poly([(.49,-.19),(.64,-.27),(.97,-.68),(.91,-1.04),(.76,-.78),(.76,-.61)],(68,81,91))
    poly([(.83,-.28),(1.17,-.64),(1.18,-1.14),(.91,-1.14)],(45,58,67))
    line([(.83,-.33),(.92,-.87)],gold,19)
    line([(.814,-.33),(.904,-.87)],ink,4)
    line([(.97,-.78),(1.15,-.91)],gold,21)
    seam([(0,.945),(.17,.945)])
    seam([(.023,.92),(.086,.75),(.125,.42),(.229,.17),(.229,-.4),(.12,-.56),(.12,-.8)])
    seam([(.23,.17),(.39,-.074),(.71,-.457),(.88,-.487)])
    seam([(.165,.48),(.28,.32),(.43,.15)])
    seam([(.23,-.4),(.44,-.4),(.51,-.51),(.8,-.51),(.84,-.66)])
    seam([(.44,-.4),(.44,-.14),(.55,-.04)])
    seam([(.53,-.51),(.53,-.72)])
    seam([(0,-.58),(.32,-.58),(.36,-.62),(.54,-.62)])
    for x,y,w,hh in [(.156,.055,34,70),(.322,-.475,49,24),(.364,-.18,22,47),(.069,.562,16,37)]:
        u,v=pt(s*x,y)
        d.rounded_rectangle((u-w,v-hh,u+w,v+hh),radius=9,fill=(102,117,125),outline=(55,66,73),width=2)
        for dx in (-w+7,w-7):
            for dy in (-hh+7,hh-7):d.ellipse((u+dx-2,v+dy-2,u+dx+2,v+dy+2),fill=ink)
    for i in range(9):
        y=-.338+i*.017
        line([(.263,y),(.33,y+.02)],(176,188,188),8)
        line([(.263,y+.003),(.33,y+.023)],ink,6)
    for i in range(18):
        u,v=pt(s*(.28+.028*i),-.557)
        d.ellipse((u-1,v-1,u+1,v+1),fill=ink)
    for y in [.34,-.51]:
        label(s*.16,y,'SERVICE',10,light)
    label(s*.658,-.437,'A6  027',33,light)
    label(s*.663,-.477,'PHANTASM  /  SERIES 06',10,light)
    line([(.16,-.195),(.20,-.195)],gold,6)
    line([(.16,-.21),(.20,-.21)],ink,3)
    line([(.49,-.335),(.514,-.295),(.54,-.335),(.49,-.335)],light,3)
    poly([(0,-.4),(.085,-.39),(.104,-.31),(.088,.02),(.05,.083),(0,.083)],(62,74,81))
    line([(.072,-.33),(.072,-.02)],(27,36,40),3)
    for y in [-.306,-.09]:line([(0,y),(.091,y)],ink,3)
label(0,.762,'06',48,ink)
label(0,.717,'A P E X',13,ink)
rng=np.random.default_rng(28)
a=np.asarray(im,dtype='float32')
for n,amp in [(24,2.1),(86,1.6),(430,1.2)]:
    cloud=Image.fromarray(rng.normal(0,amp,(n,n)).astype('float32')).resize(im.size,Image.Resampling.BICUBIC)
    a+=np.asarray(cloud)[:,:,None]
im=Image.fromarray(a.clip(0,255).astype('uint8'))
material(paint,surface(im,'T_Airframe_Albedo'))
def loft(rows):
    n=len(rows[0])
    v=sum(rows,[])
    f=[list(range(n)),list(range(len(v)-n,len(v)))]
    for j in range(len(rows)-1):
        for i in range(n):
            a=j*n+i;b=j*n+(i+1)%n
            f.append((a,b,b+n,a+n))
    return v,f
def replace(o,rows):
    old=o.data
    vertices,faces=loft(rows)
    if o==h:
        hood=[]
        for y,r in [(.078,.078),(.052,.085),(-.045,.101),(-.27,.104),(-.336,.097),(-.395,.074)]:
            arc=[(r*math.cos(i*math.pi/16),y,.125+r*math.sin(i*math.pi/16)) for i in range(17)]
            hood.append(arc+[(-r*1.4,y,.047),(-r*1.34,y,.022),(r*1.34,y,.022),(r*1.4,y,.047)])
        extra,cap=loft(hood)
        faces.extend([[len(vertices)+i for i in face] for face in cap])
        vertices.extend(extra)
    m=mesh('temp',vertices,faces)

    m.materials.append(paint)
    o.data=m
    name=old.name
    bpy.data.meshes.remove(old)
    m.name=name
    bpy.context.view_layer.objects.active=o
    mod=o.modifiers.new('Rounded skin','SUBSURF')
    mod.levels=2
    bpy.ops.object.modifier_apply(modifier=mod.name)
    m=o.data
    for face in m.polygons:face.use_smooth=True
    uv=m.uv_layers.new()
    for loop in m.loops:
        x,y,z=m.vertices[loop.vertex_index].co+o.location
        u,v=pt(x,y)
        uv.data[loop.index].uv=(u/2048,1-v/2048)
# Sculpted manta silhouette with a raised centre spine and cranked tips.
rows=[]
for x,front,rear,top,base in [(0,1.204,-.71,.132,-.088),(.064,1.16,-.71,.108,-.077),(.135,.91,-.67,.077,-.048),(.215,.56,-.63,.052,-.026),(.38,.2,-.62,.041,-.014),(.59,-.038,-.727,.035,-.009),(.85,-.357,-.717,.029,-.003),(.98,-.515,-.82,.025,.001),(1.03,-.59,-.866,.021,.006)]:
    rows.append([(x,front+(rear-front)*t,z) for t,z in [(0,.01),(.012,.024),(.075,top*.65),(.32,top),(.66,top*.85),(.92,.022),(1,.012),(.94,.004),(.58,base),(.22,base*.88),(.032,base*.44)]])
h=bpy.data.objects['Apex_Kamikaze_Airframe']
replace(h,[[(-x,y,z) for x,y,z in r] for r in rows[:0:-1]]+rows)
for s,side in [(-1,'L'),(1,'R')]:
    o=bpy.data.objects['Main_Winglet_'+side]
    replace(o,[[(s*x-o.location.x,y-o.location.y,z-o.location.z) for x,y in [(a-.011,b),(a+.011,b),(a+.011,c),(a-.011,c)]] for a,b,c,z in [(.995,-.558,-.849,-.019),(1.019,-.58,-.866,.013),(1.047,-.644,-.90,.062),(1.114,-.813,-.947,.215),(1.126,-.865,-.956,.235)]])
# Paint the existing disk, keeping its original topology and prefab pivot.
disk=bpy.data.objects['Fullsize_Turbine_Face'].data
uv=disk.uv_layers.active or disk.uv_layers.new()
for v in disk.vertices:
    v.co.y+=.031
for loop in disk.loops:
    x,_,z=disk.vertices[loop.vertex_index].co
    uv.data[loop.index].uv=(.5+x/.145,.5+z/.145)
for p in disk.polygons:p.use_smooth=False
disk.update()
y,x=np.mgrid[-512:512,-512:512]/502.
r=np.hypot(x,y)
u=(np.arctan2(y,x)*23/(math.pi*2)+.62*r*r+.18*r)%1
shade=22+114*(1-u)**1.6+83*np.exp(-((u-.09)/.041)**2)
shade*=np.clip((.96-r)*13,.15,1)*np.clip((r-.16)*9,.18,1)
shade+=np.cos(2*np.arctan2(y,x)+.6)*shade*.15
shade=np.where(r>.937,38+94*np.exp(-((r-.95)/.009)**2),shade)
shade=np.where(r<.23,42+100*np.exp(-((r-.211)/.012)**2),shade)
rgb=shade[:,:,None]*np.array([.89,.97,1.06])
tex=surface(Image.fromarray(rgb.clip(0,255).astype('uint8')),'T_Turbine_Albedo')
material(disk.materials[0],tex)
export('Apex-6')

# Single atlas and single draw per rack. Local coordinates match the rack transforms.
im=Image.new('RGB',(1024,1024))
d=ImageDraw.Draw(im)
for j,color in enumerate([(99,104,76),(58,65,54),(38,44,45),(156,153,118),(214,155,52),(132,141,135),(117,107,79),(198,202,183)]):
    d.rectangle((0,128*j,1024,128*j+127),fill=color)
    for u in range(20,1024,75):
        d.ellipse((u,j*128+12,u+6,j*128+18),fill=(39,42,34))
        d.ellipse((u,j*128+109,u+6,j*128+115),fill=(39,42,34))
    d.line((0,128*j+22,1024,128*j+22),fill=tuple(int(c*.85) for c in color),width=2)
path=surface(im,'ApexRack')
for id in [6,8]:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    v=[];f=[];colors=[]
    def box(x,y,z,w,h,l,c,tilt=0):
        k=len(v)
        for i in (-w/2,w/2):
            for j in (-h/2,h/2):
                for t in (-l/2,l/2):
                    v.append((x+i,y+j*math.cos(tilt)-t*math.sin(tilt),z+t*math.cos(tilt)+j*math.sin(tilt)))
        for face in [(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)]:
            f.append([k+i for i in face])
            colors.append(c)
    small=id==6
    half,depth,step,levels=(1.02,1.29,.58,3) if small else (1.2,1.61,.63,4)
    col=0 if small else 6
    box(0,-.16,0,half*2+.09,.115,depth*2+.12,1)
    for sign in [-1,1]:
        x=sign*half
        box(x,-.115,0,.15,.14,depth*2+.18,col)
        for z in [-depth+.14,depth-.14]:
            box(x,.5*step*(levels-1),z,.092,step*(levels-1)+.25,.126,col)
            box(x,-.068,z,.157,.22,.235,2)
            for k in range(levels):
                y=k*step
                box(x,y,z,.123,.131,.19,1)
                box(x+sign*.065,y,z,.016,.065,.086,5)
                box(x,y+.087,z,.099,.031,.133,4)
        for k in range(levels):
            y=k*step
            box(x,y-.056,0,.075,.086,2*depth,col)
            box(x,y-.056,-depth,.106,.104,.075,2)
            if k<levels-1 and not small:
                for side in [-1,1]:
                    span=depth-.14
                    box(x,y+step*.5-.054,side*span/2,.048,.061,math.hypot(span,step),1,-side*math.atan(step/span))
            for z in (-depth+.14,0,depth-.14):
                if sign==1:box(0,y-.076,z,2*half,.067,.099,1)
            for mid in ([-.84,.84] if small else [0]):
                dx=mid+sign*(.105 if small else .2)
                box(dx,y-.012,0,.06,.076,2*depth,2)
                box(dx,y+.022,0,.079,.02,2*depth,5)
                for end in [-1,1]:
                    box(dx,y,end*(depth-.05),.087,.09,.097,col)
                    box(dx,y,end*depth,.065,.04,.011,4)
        for z in [-.7,.7]:
            box(x,-.16,z,.17,.19,.36,col)
            for j in range(4):box(x+sign*.088,-.16,z-.09+j*.06,.012,.095,.028,2)
    if small:
        for z in [-depth+.14,depth-.14]:box(0,.54,z,.068,1.26,.09,1)
    name='Apex%dRack'%id
    m=mesh(name,v,f)
    o=bpy.data.objects.new(name,m)
    bpy.context.collection.objects.link(o)
    mat=bpy.data.materials.new(name)
    material(mat,path)
    m.materials.append(mat)
    uv=m.uv_layers.new()
    for p,c in zip(m.polygons,colors):
        for i,(u,w) in zip(p.loop_indices,[(0,0),(1,0),(1,1),(0,1)]):
            uv.data[i].uv=(.01+.98*u,1-(c+.05+.9*w)/8)
    bpy.context.view_layer.objects.active=o
    mod=o.modifiers.new('edge','BEVEL')
    mod.width=.006
    mod.use_clamp_overlap=False
    bpy.ops.object.modifier_apply(modifier=mod.name)
    export(name)
