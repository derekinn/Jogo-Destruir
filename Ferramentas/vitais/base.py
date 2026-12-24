import bpy, bmesh, math, random
from mathutils import Vector, Matrix
hexc=lambda h: tuple((lambda c: c/12.92 if c<=.04045 else ((c+.055)/1.055)**2.4)(int(h[i:i+2],16)/255) for i in (0,2,4))+(1,)
C=dict(parede='E3D3B4',piso='5E7F8C',rodape='F1EDE3',escuro='2B2F36',medio='59616B',claro='EEEAE0',metal='A9B0B6',vermelho='E0452F',azul='2F6E86',amarelo='E3A93B',verde='5F9A55',laranja='E4772E',petroleo='34525F',petroleo2='446B7C',latao='D9A441',dinheiro='6FA868',ouro='F0BE3C',papel='F7F1DF',pasta='E8C07A',miolo='8B929A',madeira='C4824A',preto='17191D',concreto='B9AF9C')
mats={}
def mat(k,emit=0,rough=.6):
    n=k+(f'_luz' if emit else '')
    if n in mats: return mats[n]
    m=bpy.data.materials.new(n); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']
    b.inputs['Base Color'].default_value=hexc(C.get(k,k)); b.inputs['Roughness'].default_value=rough
    m.diffuse_color=hexc(C.get(k,k))
    if emit: b.inputs['Emission Color'].default_value=hexc(C.get(k,k)); b.inputs['Emission Strength'].default_value=emit
    mats[n]=m; return m
cur=None; pecas=[]
class Peca:
    def __init__(s,nome,tipo='caco',frag=1,fica=None,so_quebrado=False,vel=None,seed=1):
        s.nome,s.tipo,s.frag,s.fica,s.so,s.vel,s.seed=nome,tipo,frag,fica,so_quebrado,vel,seed; s.parts=[]
    def __enter__(s):
        global cur; cur=s; return s
    def __exit__(s,*a):
        global cur; cur=None; s.obj=junta(s.parts,s.nome); pecas.append(s)
def baked(o):
    dg=bpy.context.evaluated_depsgraph_get(); me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); me.transform(o.matrix_world)
    n=bpy.data.objects.new(o.name,me); bpy.data.objects.remove(o); bpy.context.scene.collection.objects.link(n); return n
def add(o,m,bev=.01,seg=2,smooth=True):
    if o.type=='MESH':
        o.data.materials.clear(); o.data.materials.append(m)
        for p in o.data.polygons: p.use_smooth=smooth
        bpy.context.view_layer.update()
        if bev:
            md=o.modifiers.new('b','BEVEL'); md.width=min(bev,min(o.dimensions)*.45); md.segments=seg; md.limit_method='ANGLE'; md.angle_limit=.7
    bpy.context.view_layer.update(); n=baked(o)
    if cur: cur.parts.append(n)
    return n
def box(s,l,m,rot=(0,0,0),bev=.01,seg=2):
    bpy.ops.mesh.primitive_cube_add(size=1,location=l,rotation=rot); o=bpy.context.object; o.scale=s; bpy.ops.object.transform_apply(location=False,rotation=False,scale=True); return add(o,m,bev,seg)
def cyl(r,h,l,m,rot=(0,0,0),r2=None,n=20,bev=.008):
    bpy.ops.mesh.primitive_cone_add(vertices=n,radius1=r,radius2=r if r2 is None else r2,depth=h,location=l,rotation=rot); return add(bpy.context.object,m,bev)
def tor(R,r,l,m,rot=(0,0,0),n=24):
    bpy.ops.mesh.primitive_torus_add(major_radius=R,minor_radius=r,major_segments=n,minor_segments=8,location=l,rotation=rot); return add(bpy.context.object,m,0)
def tubo(pts,r,m,res=6):
    c=bpy.data.curves.new('c','CURVE'); c.dimensions='3D'; c.bevel_depth=r; c.bevel_resolution=2; c.resolution_u=res; c.use_fill_caps=True; s=c.splines.new('NURBS'); s.points.add(len(pts)-1)
    for p,q in zip(s.points,pts): p.co=(*q,1)
    s.use_endpoint_u=True; s.order_u=min(4,len(pts)); o=bpy.data.objects.new('t',c); bpy.context.scene.collection.objects.link(o); c.materials.append(m); n=add(o,m,0)
    for p in n.data.polygons: p.use_smooth=True
    return n
def texto(t,size,l,m,rot=(math.pi/2,0,0)):
    c=bpy.data.curves.new('x','FONT'); c.body=t; c.size=size; c.align_x='CENTER'; c.align_y='CENTER'; c.extrude=.0012; c.resolution_u=2; o=bpy.data.objects.new('x',c); bpy.context.scene.collection.objects.link(o); o.location=l; o.rotation_euler=rot; c.materials.append(m); return add(o,m,0)
def sel(objs):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active=objs[0]
def junta(objs,nome):
    if len(objs)>1: sel(objs); bpy.ops.object.join()
    o=objs[0]; o.name=nome; o.data.name=nome; return o
def acaba(o,origem=True):
    o.data.set_sharp_from_angle(angle=math.radians(48)); w=o.modifiers.new('w','WEIGHTED_NORMAL'); w.keep_sharp=True
    dg=bpy.context.evaluated_depsgraph_get(); me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); o.data=me; me.name=o.name
    if origem:
        vs=[v.co for v in me.vertices]; c=sum(vs,Vector())/len(vs); me.transform(Matrix.Translation(-c)); o.location=o.location+c
def copia(o,nome):
    n=bpy.data.objects.new(nome,o.data.copy()); bpy.context.scene.collection.objects.link(n); return n
def fratura(o,n,seed,miolo):
    random.seed(seed); vs=[v.co for v in o.data.vertices]; lo=Vector([min(v[i] for v in vs) for i in range(3)]); hi=Vector([max(v[i] for v in vs) for i in range(3)])
    S=[]
    while len(S)<n:
        p=Vector([random.uniform(lo[i],hi[i]) for i in range(3)])
        if all((p-q).length>(hi-lo).length*.55/n**.62 for q in S) or random.random()<.02: S.append(p)
    out=[]
    for i,a in enumerate(S):
        bm=bmesh.new(); bm.from_mesh(o.data)
        for j,b in enumerate(S):
            if i==j: continue
            r=bmesh.ops.bisect_plane(bm,geom=bm.verts[:]+bm.edges[:]+bm.faces[:],dist=1e-5,plane_co=(a+b)/2,plane_no=(b-a).normalized(),clear_outer=True)
            ed=[g for g in r['geom_cut'] if isinstance(g,bmesh.types.BMEdge)]
            if ed: bmesh.ops.edgeloop_fill(bm,edges=ed,mat_nr=len(o.data.materials),use_smooth=False)
        if len(bm.faces)>3:
            me=bpy.data.meshes.new(o.name); 
            for m in o.data.materials: me.materials.append(m)
            me.materials.append(miolo); bm.to_mesh(me); p=bpy.data.objects.new(f'{o.name}_{i+1}',me); bpy.context.scene.collection.objects.link(p); out.append(p)
        bm.free()
    return out
def limpa_mats(o):
    sel([o]); bpy.ops.object.material_slot_remove_unused()
