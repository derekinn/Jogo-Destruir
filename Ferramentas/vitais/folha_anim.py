# folha_anim.py blend saida.png Acao q1,q2,...  [vista]: varios quadros lado a lado
import bpy,sys,math; from mathutils import Vector
bpy.ops.wm.open_mainfile(filepath=sys.argv[1]); sc=bpy.context.scene; arm=bpy.data.objects['Esqueleto']; corpo=bpy.data.objects['Chefe_corpo']
for t in arm.animation_data.nla_tracks: t.mute=True
arm.animation_data.action=bpy.data.actions[sys.argv[3]]; arm.animation_data.action_slot=bpy.data.actions[sys.argv[3]].slots[0]
qs=[int(x) for x in sys.argv[4].split(',')]; vista=sys.argv[5] if len(sys.argv)>5 else 'lado'
mats=corpo.data.materials
for m in mats: m.diffuse_color=m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value
passo=1.15
for i,q in enumerate(qs):
    sc.frame_set(q); dg=bpy.context.evaluated_depsgraph_get(); me=bpy.data.meshes.new_from_object(corpo.evaluated_get(dg)); o=bpy.data.objects.new('f',me); sc.collection.objects.link(o); x=(i-(len(qs)-1)/2)*passo
    o.location=(0,-x*-1,0) if False else (0,0,0)
    if vista=='lado': o.rotation_euler=(0,0,math.radians(-62)); o.location=(x,0,0)
    elif vista=='tres': o.rotation_euler=(0,0,math.radians(28)); o.location=(x,0,0)
    else: o.location=(x,0,0)
corpo.hide_render=True
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; b=w.node_tree.nodes['Background']; b.inputs[0].default_value=(.86,.92,1,1); b.inputs[1].default_value=.75
l=bpy.data.objects.new('l',bpy.data.lights.new('l','SUN')); l.data.energy=2.2; l.data.angle=.2; sc.collection.objects.link(l); l.rotation_euler=(.8,-.3,.3)
bpy.ops.mesh.primitive_plane_add(size=60); m=bpy.data.materials.new('chao'); m.use_nodes=True; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(.35,.43,.47,1); bpy.context.object.data.materials.append(m)
cam=bpy.data.objects.new('c',bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera=cam; cam.data.type='ORTHO'; L=len(qs)*passo+.3; cam.data.ortho_scale=L; cam.location=(0,-8,2.6); cam.rotation_euler=(Vector((0,0,.95))-cam.location).to_track_quat('-Z','Y').to_euler()
sc.render.engine='CYCLES'; sc.cycles.samples=10; sc.cycles.use_denoising=True; sc.render.resolution_x=1800; sc.render.resolution_y=int(1800*2.5/L); sc.view_settings.view_transform='Standard'; sc.render.filepath=sys.argv[2]; bpy.ops.render.render(write_still=True)
