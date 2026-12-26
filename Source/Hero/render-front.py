import bpy, math
from mathutils import Vector
bpy.ops.wm.open_mainfile(filepath=r'Source/Hero/Courier.blend')
scene=bpy.context.scene
bpy.ops.object.camera_add(location=(3,-5,2.6)); cam=bpy.context.object; cam.rotation_euler=(Vector((0,0,1.05))-cam.location).to_track_quat('-Z','Y').to_euler(); cam.data.type='ORTHO'; cam.data.ortho_scale=2.7; scene.camera=cam
for loc,power,size in [((2,-4,5),600,4),((-3,-2,3),400,3),((0,3,4),700,3)]:
 bpy.ops.object.light_add(type='AREA',location=loc); o=bpy.context.object; o.data.energy=power; o.data.shape='DISK'; o.data.size=size; o.rotation_euler=(Vector((0,0,1))-o.location).to_track_quat('-Z','Y').to_euler()
scene.render.engine='CYCLES'; scene.cycles.samples=24; scene.render.resolution_x=700; scene.render.resolution_y=700; scene.render.resolution_percentage=100; scene.world.color=(.12,.12,.12); scene.render.filepath=bpy.path.abspath('//preview-front.png'); bpy.ops.render.render(write_still=True)
