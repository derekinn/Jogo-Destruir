import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy
from base import *; import base
def cria(mod,nome,miolo='miolo',saida=None):
    base.pecas.clear(); getattr(mod,nome)(); mi=mat(miolo); q=[]; so1=len(base.pecas)==1
    for p in base.pecas:
        if p.frag>1:
            for f in fratura(p.obj,p.frag,p.seed,mi):
                c=sum((v.co for v in f.data.vertices),Vector())/len(f.data.vertices); q.append((f,p.fica is not None and c.z<p.fica,p))
        elif not so1: q.append((copia(p.obj,p.nome),p.tipo=='fixo',p))
    i=junta([p.obj for p in base.pecas if not p.so],nome)
    for p in base.pecas:
        if p.so: bpy.data.objects.remove(p.obj)
    limpa_mats(i); acaba(i,False); N=nome.capitalize(); i.name=N
    for k,(o,fx,p) in enumerate(q): limpa_mats(o); acaba(o); o.name=f"{'Fixo' if fx else 'Caco'}_{N}_{k+1:02}_{p.nome}"
    tri=lambda o:sum(len(f.vertices)-2 for f in o.data.polygons)
    print('TRI',N,tri(i),'quebrado',sum(tri(o) for o,_,_ in q),'pecas',len(q),[round(d,2) for d in i.dimensions],flush=True)
    if saida:
        fbx([i],f'{saida}/{N}.fbx')
        if q:
            r=bpy.data.objects.new(N+'_quebrado',None); bpy.context.scene.collection.objects.link(r)
            for o,_,_ in q: o.parent=r
            fbx([r]+[o for o,_,_ in q],f'{saida}/{N}_quebrado.fbx')
            for o,_,_ in q: o.parent=None
            bpy.data.objects.remove(r)
    for o in [i]+[o for o,_,_ in q]: o.hide_render=True; o.location+=Vector((0,0,-50))
    return dict(nome=N,inteiro=i,quebrado=[(o,fx,p.vel,o.location+Vector((0,0,50))) for o,fx,p in q])
def fbx(objs,arq):
    sel(objs); bpy.ops.export_scene.fbx(filepath=arq,use_selection=True,apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',bake_space_transform=True,use_mesh_modifiers=True,mesh_smooth_type='OFF',add_leaf_bones=False,bake_anim=False,object_types={'MESH','EMPTY'})
def poe(o,mw):
    n=bpy.data.objects.new(o.name,o.data); bpy.context.scene.collection.objects.link(n); n.matrix_world=mw; return n
def fisica():
    sc=bpy.context.scene; bpy.ops.rigidbody.world_add(); rw=sc.rigidbody_world; rw.substeps_per_frame=16; rw.solver_iterations=25; rw.point_cache.frame_end=170
    if not rw.collection: rw.collection=bpy.data.collections.new('rb')
    return rw
def rb(rw,o,t,sh):
    rw.collection.objects.link(o); r=o.rigid_body; r.type=t; r.collision_shape=sh; r.use_margin=True; r.collision_margin=.002; r.friction=.75; r.restitution=.08; return r
def solta(rw,o,v,seed,T=4):
    r=rb(rw,o,'ACTIVE','CONVEX_HULL'); r.mass=max(.1,o.dimensions.x*o.dimensions.y*o.dimensions.z*60); r.linear_damping=.14; r.angular_damping=.4; random.seed(seed)
    v=Vector(v)*random.uniform(.8,1.15); v=Vector((v.x*.6,v.y*.55,v.z*.8)); o.rotation_mode='XYZ'
    o.keyframe_insert('location',frame=1); o.keyframe_insert('rotation_euler',frame=1); o.location+=v*(T-1)/24; o.rotation_euler=[a+random.uniform(-.16,.16) for a in o.rotation_euler]; o.keyframe_insert('location',frame=T); o.keyframe_insert('rotation_euler',frame=T)
    r.kinematic=True; r.keyframe_insert('kinematic',frame=1); r.keyframe_insert('kinematic',frame=T); r.kinematic=False; r.keyframe_insert('kinematic',frame=T+1)
def area(loc,tgt,size,e,c):
    l=bpy.data.lights.new('a','AREA'); l.energy=e; l.size=size; l.color=c; o=bpy.data.objects.new('a',l); bpy.context.scene.collection.objects.link(o); o.location=loc; o.rotation_euler=(Vector(tgt)-Vector(loc)).to_track_quat('-Z','Y').to_euler(); return o
def render(W,H,SPP):
    sc=bpy.context.scene; sc.render.engine='CYCLES'; sc.cycles.samples=SPP; sc.cycles.use_denoising=True; sc.cycles.device='CPU'; sc.render.resolution_x=W; sc.render.resolution_y=H; sc.view_settings.view_transform='Standard'
def mundo(c,s):
    w=bpy.data.worlds.new('w'); bpy.context.scene.world=w; w.use_nodes=True; bg=[n for n in w.node_tree.nodes if n.type=='BACKGROUND'][0]; bg.inputs[0].default_value=hexc(c); bg.inputs[1].default_value=s
def camera(loc,tgt,lens):
    sc=bpy.context.scene; cd=bpy.data.cameras.new('c'); c=bpy.data.objects.new('c',cd); sc.collection.objects.link(c); sc.camera=c; c.location=loc; c.rotation_euler=(Vector(tgt)-Vector(loc)).to_track_quat('-Z','Y').to_euler(); cd.lens=lens; return c
def foto(a): bpy.context.scene.render.filepath=a; bpy.ops.render.render(write_still=True)
