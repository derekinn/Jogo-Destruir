# fotos do chefe: foto_chefe.py arquivo.blend saida.png  vista[,vista...]  [acao quadro]
import bpy,sys,math,os
from mathutils import Vector
bpy.ops.wm.open_mainfile(filepath=sys.argv[1]); sc=bpy.context.scene; out=sys.argv[2]; vistas=sys.argv[3].split(',')
w=sc.world or bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; b=w.node_tree.nodes['Background']; b.inputs[0].default_value=(.86,.92,1,1); b.inputs[1].default_value=.75
def luz(p,e,t,cor=(1,1,1)):
    l=bpy.data.objects.new('l',bpy.data.lights.new('l','AREA')); l.data.energy=e; l.data.size=t; l.data.color=cor; sc.collection.objects.link(l); l.location=p; l.rotation_euler=(Vector((0,0,1.2))-l.location).to_track_quat('-Z','Y').to_euler()
luz((-1.8,-2.6,3),120,1.4,(1,.93,.82)); luz((2.4,-1.4,1.8),35,2,(.8,.9,1)); luz((.8,2.6,2.6),90,1.2)
bpy.ops.mesh.primitive_plane_add(size=30); m=bpy.data.materials.new('chao'); m.use_nodes=True; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(.35,.43,.47,1); bpy.context.object.data.materials.append(m)
cam=bpy.data.objects.new('c',bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera=cam
V=dict(frente=((0,-5,1.35),(0,0,.97),58),tres=((-2.6,-4.2,1.5),(0,0,.97),58),lado=((-5,0,1.3),(0,0,.97),58),costas=((1.6,-0-4.6,1.4),(0,0,.97),58),tras=((1.8,4.6,1.5),(0,0,.97),58),rosto=((-.35,-1.7,1.74),(0,0,1.73),95),rostof=((0,-1.75,1.73),(0,0,1.73),95),perfil=((-1.7,-.1,1.73),(0,0,1.73),95),mao=((-1.1,-.9,1.05),(-.42,0,.95),80),peito=((-.9,-2.2,1.5),(0,0,1.33),75))
sc.render.engine='CYCLES'; sc.cycles.samples=int(os.environ.get('AM',20)); sc.cycles.use_denoising=True; sc.render.resolution_x,sc.render.resolution_y=[int(x) for x in os.environ.get('TAM','480x720').split('x')]; sc.view_settings.view_transform='Standard'; sc.render.film_transparent=False
for i,v in enumerate(vistas):
    p,q,l=V[v]; cam.location=p; cam.data.lens=l; cam.rotation_euler=(Vector(q)-Vector(p)).to_track_quat('-Z','Y').to_euler(); sc.render.filepath=f'{out}_{v}.png'; bpy.ops.render.render(write_still=True)
