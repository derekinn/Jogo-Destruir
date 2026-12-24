import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy
bpy.ops.wm.read_factory_settings(use_empty=True)
from base import *; import base, modelos
nome,SPP,W,H=sys.argv[1],int(sys.argv[2]),int(sys.argv[3]),int(sys.argv[4]); sc=bpy.context.scene
getattr(modelos,nome)()
tri=lambda o:sum(len(p.vertices)-2 for p in o.data.polygons)
miolo=mat({'servidor':'miolo','gerador':'miolo','cofre':'concreto'}[nome])
quebrado=[]
for p in base.pecas:
    if p.frag>1:
        for q in fratura(p.obj,p.frag,p.seed,miolo):
            c=sum((v.co for v in q.data.vertices),Vector())/len(q.data.vertices); fx=p.fica is not None and c.z<p.fica
            quebrado.append((q,fx,p))
    else: quebrado.append((copia(p.obj,p.nome),p.tipo=='fixo',p))
inteiro=junta([p.obj for p in base.pecas if not p.so],nome); 
for p in base.pecas:
    if p.so: bpy.data.objects.remove(p.obj)
limpa_mats(inteiro); acaba(inteiro,False); inteiro.name=nome.capitalize()
for i,(q,fx,p) in enumerate(quebrado): limpa_mats(q); acaba(q); q.name=('Fixo_' if fx else 'Caco_')+f'{i+1:02}_{p.nome}'
print('TRI',nome,'inteiro',tri(inteiro),'quebrado',sum(tri(q) for q,_,_ in quebrado),'pecas',len(quebrado),'soltas',sum(not f for _,f,_ in quebrado),'dim',[round(d,2) for d in inteiro.dimensions])
def fbx(objs,arq):
    sel(objs); bpy.ops.export_scene.fbx(filepath=arq,use_selection=True,apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',bake_space_transform=True,use_mesh_modifiers=True,mesh_smooth_type='OFF',add_leaf_bones=False,bake_anim=False,object_types={'MESH','EMPTY'})
fbx([inteiro],f'{inteiro.name}.fbx')
raiz=bpy.data.objects.new(inteiro.name+'_quebrado',None); sc.collection.objects.link(raiz)
for q,_,_ in quebrado: q.parent=raiz
fbx([raiz]+[q for q,_,_ in quebrado],f'{inteiro.name}_quebrado.fbx')
for q,_,_ in quebrado: q.parent=None
# cenario
def cen(s,l,m,bev=0): return box(s,l,m,bev=bev)
chao=cen((9,9,.2),(0,-1,-.1),mat('piso')); par=cen((9,.2,3.4),(0,1.0,1.7),mat('parede')); rod=cen((9,.03,.1),(0,.885,.05),mat('rodape'),.008); lat=cen((.2,9,3.4),(-2.4,-1,1.7),mat('parede')); rl=cen((.03,9,.1),(-2.285,-1,.05),mat('rodape'),.008)
# fisica
bpy.ops.rigidbody.world_add(); rw=sc.rigidbody_world; rw.enabled=True; rw.substeps_per_frame=20; rw.solver_iterations=30; rw.point_cache.frame_end=170
if not rw.collection: rw.collection=bpy.data.collections.new('rb')
def rb(o,t,sh): 
    rw.collection.objects.link(o); r=o.rigid_body; r.type=t; r.collision_shape=sh; r.use_margin=True; r.collision_margin=.002; r.friction=.75; r.restitution=.08; return r
for o in(chao,par,lat): rb(o,'PASSIVE','MESH')
for q,fx,p in quebrado:
    if fx: rb(q,'PASSIVE','MESH'); continue
    r=rb(q,'ACTIVE','CONVEX_HULL'); r.mass=max(.2,q.dimensions.x*q.dimensions.y*q.dimensions.z*60); r.linear_damping=.12; r.angular_damping=.35
    random.seed(q.name); v=Vector(p.vel or(0,-1,.5))*random.uniform(.8,1.15); v.x*=.5; v.y*=.42; v.z*=.7; T=4
    if p.nome=='porta': q.location+=Vector((-1.22,-.55,.02)); q.rotation_euler=(-.3,0,.25); v=Vector()
    if p.nome=='pasta_aumentos': q.location=Vector((.2,-1.3,1.5)); q.rotation_euler=(-1.5,0,.2); v=Vector(); T=100
    q.keyframe_insert('location',frame=1); q.keyframe_insert('rotation_euler',frame=1); q.location+=v*(T-1)/24; q.rotation_euler=[a+(random.uniform(-.14,.14) if v.length else 0) for a in q.rotation_euler]; q.rotation_euler.x-=.3 if p.nome.startswith('modulo') else 0; q.keyframe_insert('location',frame=T); q.keyframe_insert('rotation_euler',frame=T)
    r.kinematic=True; r.keyframe_insert('kinematic',frame=1); r.keyframe_insert('kinematic',frame=T); r.kinematic=False; r.keyframe_insert('kinematic',frame=T+1)
inteiro.hide_render=True
for f in range(1,166): sc.frame_set(f)
# luz do estilizado
def area(loc,tgt,size,e,c):
    l=bpy.data.lights.new('a','AREA'); l.energy=e; l.size=size; l.color=c; o=bpy.data.objects.new('a',l); sc.collection.objects.link(o); o.location=loc; o.rotation_euler=(Vector(tgt)-Vector(loc)).to_track_quat('-Z','Y').to_euler()
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; bg=[n for n in w.node_tree.nodes if n.type=='BACKGROUND'][0]; bg.inputs[0].default_value=hexc('DCE6F0'); bg.inputs[1].default_value=.5
area((-1.7,-3.4,3.0),(0,0,.7),1.2,170,(1,.88,.72)); area((3.4,-1.8,2.2),(0,0,.8),2,40,(.7,.84,1))
cd=bpy.data.cameras.new('c'); cam=bpy.data.objects.new('c',cd); sc.collection.objects.link(cam); sc.camera=cam; cam.location=(1.7,-3.9,1.75); cam.rotation_euler=(Vector((.05,-.45,.86 if nome=='servidor' else .66))-cam.location).to_track_quat('-Z','Y').to_euler(); cd.lens=39 if nome!='servidor' else 36
sc.render.engine='CYCLES'; sc.cycles.samples=SPP; sc.cycles.use_denoising=True; sc.cycles.device='CPU'; sc.render.resolution_x=W; sc.render.resolution_y=H; sc.view_settings.view_transform='Standard'
def foto(a): sc.render.filepath=AQUI+f'/{a}.png'; bpy.ops.render.render(write_still=True)
foto(nome+'_quebrado')
for q,_,_ in quebrado: q.hide_render=True
inteiro.hide_render=False; foto(nome+'_inteiro')
