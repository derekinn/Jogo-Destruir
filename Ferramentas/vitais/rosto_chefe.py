# rosto_chefe.py chefe.blend saida.png: o rosto que aparece ao lado das falas
import bpy,sys,os; from mathutils import Vector; from PIL import Image,ImageDraw
import tempfile
bpy.ops.wm.open_mainfile(filepath=sys.argv[1]); sc=bpy.context.scene; N=256
w=sc.world or bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; b=w.node_tree.nodes['Background']; b.inputs[0].default_value=(.9,.94,1,1); b.inputs[1].default_value=.7
def luz(p,e,t,c):
    l=bpy.data.objects.new('l',bpy.data.lights.new('l','AREA')); l.data.energy=e; l.data.size=t; l.data.color=c; sc.collection.objects.link(l); l.location=p; l.rotation_euler=(Vector((0,0,1.7))-l.location).to_track_quat('-Z','Y').to_euler()
luz((-1.5,-2,2.7),75,1,(1,.94,.85)); luz((1.6,-1,1.3),22,1.5,(1,.75,.6)); luz((.9,1.6,2.4),70,.8,(1,1,1))
cam=bpy.data.objects.new('c',bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera=cam; cam.location=(-.62,-1.75,1.62); cam.data.lens=112; cam.rotation_euler=(Vector((.012,0,1.725))-cam.location).to_track_quat('-Z','Y').to_euler()
sc.render.engine='CYCLES'; sc.cycles.samples=96; sc.cycles.use_denoising=True; sc.render.resolution_x=sc.render.resolution_y=N*2; sc.view_settings.view_transform='Standard'; sc.render.film_transparent=True; sc.render.image_settings.color_mode='RGBA'
t=os.path.join(tempfile.mkdtemp(),'r.png'); sc.render.filepath=t; bpy.ops.render.render(write_still=True)
f=Image.new('RGBA',(N*2,N*2)); d=ImageDraw.Draw(f)
for y in range(N*2): k=y/(N*2); d.line([(0,y),(N*2,y)],fill=(int(214-70*k),int(86-38*k),int(56-22*k),255))
f.alpha_composite(Image.open(t).convert('RGBA')); m=Image.new('L',(N*2,N*2),0); ImageDraw.Draw(m).rounded_rectangle((0,0,N*2-1,N*2-1),56,fill=255); f.putalpha(m)
f.resize((N,N),Image.LANCZOS).save(sys.argv[2])
