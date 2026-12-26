import bpy
from mathutils import Vector
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=r'Assets/Resources/Runner.fbx')
for n in ['Hero','Torso','ArmR','ElbowR','LegR']:
 o=bpy.data.objects.get(n)
 print('CHECK',n, 'local',tuple(round(v,3) for v in o.location), 'rotation',tuple(round(v,3) for v in o.rotation_euler), 'world',tuple(round(v,3) for v in o.matrix_world.translation))
verts=[o.matrix_world @ Vector(c) for o in bpy.context.scene.objects if o.type=='MESH' for c in o.bound_box]
print('BOUNDS',tuple(round(min(v[i] for v in verts),3) for i in range(3)),tuple(round(max(v[i] for v in verts),3) for i in range(3)))
