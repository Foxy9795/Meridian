import bpy, math, os
from mathutils import Vector
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
project=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'))
def mat(n,c,metal=0,rough=.55):
 m=bpy.data.materials.new(n); m.diffuse_color=(*c,1); m.use_nodes=True; p=m.node_tree.nodes.get('Principled BSDF'); p.inputs['Base Color'].default_value=(*c,1); p.inputs['Metallic'].default_value=metal; p.inputs['Roughness'].default_value=rough; return m
suit=mat('01 carbon woven textile',(.047,.075,.088),.05,.82); panelmat=mat('02 reinforced fabric',(.078,.116,.135),.08,.65); rubber=mat('03 graphite rubber',(.012,.015,.015),.05,.85); brass=mat('04 worn brass',(.69,.39,.105),.65,.43); visor=mat('05 smoked visor',(.035,.055,.056),.65,.19)
def pivot(n,pos,parent=None):
 o=bpy.data.objects.new(n,None); bpy.context.collection.objects.link(o); o.location=pos; o.parent=parent; return o
def uv(n,pos,scale,ma,parent):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=20); o=bpy.context.object; o.name=n; o.parent=parent; o.location=pos; o.scale=scale; o.data.materials.append(ma); bpy.ops.object.transform_apply(location=False,rotation=False,scale=True); bpy.ops.object.shade_smooth(); return o
def form(n, rings, ma, parent):
 # Rings: center x,y,z and x/y radii; smooth variable anatomical cross-section.
 verts=[]; faces=[]; count=24
 for x,y,z,rx,ry in rings:
  for j in range(count):
   a=2*math.pi*j/count; verts.append((x+rx*math.cos(a),y+ry*math.sin(a),z))
 for i in range(len(rings)-1):
  for j in range(count): a=i*count+j; b=i*count+(j+1)%count; faces.append((a,b,b+count,a+count))
 faces.extend([tuple(reversed(range(count))),tuple((len(rings)-1)*count+j for j in range(count))])
 mesh=bpy.data.meshes.new(n); mesh.from_pydata(verts,[],faces); mesh.materials.append(ma); mesh.update(); o=bpy.data.objects.new(n,mesh); bpy.context.collection.objects.link(o); o.parent=parent
 for f in mesh.polygons:f.use_smooth=True
 sub=o.modifiers.new('Subtle tailored smoothing','SUBSURF'); sub.levels=2
 return o
def strip(n,a,b,r,ma,parent):
 d=Vector(b)-Vector(a); mid=(Vector(a)+Vector(b))/2
 bpy.ops.mesh.primitive_cylinder_add(vertices=12,radius=r,depth=d.length); o=bpy.context.object; o.name=n; o.parent=parent; o.location=mid; o.rotation_mode='QUATERNION'; o.rotation_quaternion=Vector((0,0,1)).rotation_difference(d); o.data.materials.append(ma); return o
root=pivot('Hero',(0,0,0)); torso=pivot('Torso',(0,0,.96),root)
form('Tailored torso',[(0,0,-.08,.16,.105),(0,0,0,.21,.13),(0,0,.14,.19,.12),(0,0,.30,.22,.135),(0,0,.46,.27,.13),(0,0,.53,.25,.115),(0,0,.58,.14,.09)],suit,torso)
form('Hip suit',[(0,0,-.14,.17,.11),(0,0,-.06,.23,.14),(0,0,.03,.21,.13)],suit,torso)
form('Back harness panel',[(0,.118,.12,.12,.018),(0,.13,.25,.16,.02),(0,.13,.44,.19,.02),(0,.11,.49,.12,.02)],panelmat,torso)
# restrained back chevron and harness lines
for side in [-1,1]:
 strip('Stitched harness', (side*.18,.115,.46),(side*.10,.135,.14),.008,brass,torso)
 strip('Courier chevron', (0,.155,.32),(side*.12,.145,.40),.012,brass,torso)
 strip('Courier chevron', (side*.12,.145,.40),(side*.075,.15,.30),.012,brass,torso)
head=pivot('Head',(0,0,.546),torso)
form('High fabric neck',[(0,0,-.066,.14,.114),(0,0,.034,.108,.095),(0,0,.15,.087,.085)],suit,head)
uv('Collar gasket',(0,0,.028),(.134,.119,.060),rubber,head)
uv('Helmet shell',(0,0,.245),(.124,.128,.166),panelmat,head)
uv('Smoked face shield',(0,-.115,.245),(.116,.038,.103),visor,head)
for side in [-1,1]:
 uv('Comms earpiece',(side*.12,0,.23),(.018,.06,.065),rubber,head)
 x=side*.235; arm=pivot('ArmL' if side<0 else 'ArmR',(x,0,.48),torso)
 form('Upper arm suit',[(0,0,.035,.075,.085),(side*.018,0,-.05,.086,.085),(side*.035,0,-.17,.073,.074),(side*.04,0,-.29,.055,.06),(side*.04,0,-.32,.055,.06)],suit,arm)
 uv('Shoulder reinforcement',(0,.012,-.025),(.085,.09,.10),panelmat,arm)
 elbow=pivot('ElbowL' if side<0 else 'ElbowR',(side*.04,0,-.30),arm)
 form('Forearm suit',[(0,0,.02,.056,.06),(0,0,-.07,.065,.065),(0,0,-.18,.052,.054),(0,0,-.28,.042,.045),(0,0,-.30,.043,.045)],suit,elbow)
 form('Glove cuff',[(0,0,-.25,.052,.055),(0,0,-.29,.05,.05),(0,0,-.32,.048,.048)],rubber,elbow)
 uv('Glove' if side<0 else 'Glove.001',(0,-.005,-.35),(.052,.04,.08),rubber,elbow)
 for i in range(4):
  xx=(i-1.5)*.023; uv('Glove finger',(xx,-.005,-.405),(.012,.015,.045),rubber,elbow)
 uv('Glove thumb',(side*.05,-.014,-.35),(.016,.02,.04),rubber,elbow)
 leg=pivot('LegL' if side<0 else 'LegR',(side*.115,0,-.10),torso)
 form('Thigh suit',[(0,0,.03,.10,.115),(0,0,-.06,.115,.12),(side*.006,0,-.20,.105,.11),(side*.008,0,-.32,.083,.09),(side*.008,0,-.39,.067,.073)],suit,leg)
 knee=pivot('KneeL' if side<0 else 'KneeR',(side*.008,0,-.38),leg)
 form('Calf suit',[(0,0,.035,.07,.075),(0,0,-.04,.075,.075),(0,.01,-.14,.08,.08),(0,.01,-.27,.061,.065),(0,0,-.38,.048,.05)],suit,knee)
 uv('Knee reinforcement',(0,-.06,.01),(.062,.022,.075),panelmat,knee)
 form('Boot ankle',[(0,0,-.32,.055,.06),(0,0,-.38,.06,.07),(0,-.02,-.43,.07,.08)],rubber,knee)
 uv('Boot',(0,-.055,-.435),(.075,.145,.055),rubber,knee)
 strip('Reflective calf seam',(side*.06,.04,-.08),(side*.05,.04,-.29),.004,brass,knee)
# Tiny stitched seams on chest, calves and sleeves, avoiding armor-like segmentation.
for side in [-1,1]: strip('Chest seam',(side*.11,-.125,.13),(side*.19,-.115,.45),.004,panelmat,torso)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(project,'Source/Hero/Courier.blend'))
bpy.ops.export_scene.fbx(filepath=os.path.join(project,'Assets/Resources/Runner.fbx'),add_leaf_bones=False,axis_forward='-Z',axis_up='Y',apply_unit_scale=True)

