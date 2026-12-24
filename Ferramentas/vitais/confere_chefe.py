# reimporta o FBX do zero e mede: clipes, ossos, pes no chao, escorregao do passo, emenda do ciclo.  uso: confere_chefe.py Chefe.fbx
import bpy,sys,numpy as np
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.context.scene.render.fps=30; bpy.ops.import_scene.fbx(filepath=sys.argv[1]); sc=bpy.context.scene
arm=[o for o in bpy.data.objects if o.type=='ARMATURE'][0]; corpo=[o for o in bpy.data.objects if o.type=='MESH'][0]
print('objetos',[(o.name,o.type,o.parent.name if o.parent else None,[round(x,3) for x in o.scale],[round(x,2) for x in o.rotation_euler]) for o in bpy.data.objects]); print('ossos',len(arm.data.bones),'tri',sum(len(p.vertices)-2 for p in corpo.data.polygons),'grupos max',max(len(v.groups) for v in corpo.data.vertices))
ruim=0
# lado de fora: volume com sinal de cada pedaco solto (negativo = do avesso, some no Unity)
def pedacos():
    me=corpo.data; pai=list(range(len(me.vertices)))
    def raiz(i):
        while pai[i]!=i: pai[i]=pai[pai[i]]; i=pai[i]
        return i
    for p in me.polygons:
        vs=p.vertices; r=raiz(vs[0])
        for v in vs[1:]: pai[raiz(v)]=r
    V={}; co=np.array([v.co for v in me.vertices])
    for p in me.polygons:
        a=co[p.vertices[0]]; k=raiz(p.vertices[0]); s=0
        for i in range(1,len(p.vertices)-1): s+=np.dot(a,np.cross(co[p.vertices[i]],co[p.vertices[i+1]]))/6
        d=V.setdefault(k,[0,0,set()]); d[0]+=s; d[1]+=1; d[2].add(me.materials[p.material_index].name)
    return V
for k,(v,n,m) in pedacos().items():
    if v<0 and n>3: ruim+=1; print('   ATENCAO: pedaco do avesso',sorted(m),n,'faces',round(v*1e6),'cm3')
def malha_em(q):
    sc.frame_set(q); dg=bpy.context.evaluated_depsgraph_get(); e=corpo.evaluated_get(dg); me=e.to_mesh(); n=len(me.vertices); v=np.empty(n*3,'f'); me.vertices.foreach_get('co',v); e.to_mesh_clear(); M=np.array(corpo.matrix_world); return v.reshape(-1,3)@M[:3,:3].T+M[:3,3]
if not arm.animation_data: arm.animation_data_create()
for a in sorted(bpy.data.actions,key=lambda a:a.name):
    arm.animation_data.action=a; arm.animation_data.action_slot=a.slots[0]; q0,q1=[int(round(x)) for x in a.frame_range]; zs=[]; topo=[]
    for q in range(q0,q1+1,2): v=malha_em(q); zs.append(v[:,2].min()); topo.append(v[:,2].max())
    d=np.abs(malha_em(q0)-malha_em(q1)).max(); print(f'{a.name:28s} quadros {q0}-{q1}  mais baixo {min(zs):+.3f}..{max(zs):+.3f}  altura {min(topo):.2f}..{max(topo):.2f}  emenda {d:.4f}')
    if min(zs)<-.03 or max(zs)>.03: ruim+=1; print('   ATENCAO: pe fora do chao')
    if 'Andar' in a.name:
        P=[]
        for q in range(q0,q1+1): sc.frame_set(q); P.append(np.array(arm.matrix_world@arm.pose.bones['Pe_E'].head))
        P=np.array(P); v=np.diff(P[:,1])*30; ap=v[1:9]; print('   pe apoiado anda para tras a',ap.round(2),'m/s')
    if ('Andar' in a.name or 'Parado' in a.name) and d>.002: ruim+=1; print('   ATENCAO: ciclo nao fecha')
print('FBX DO CHEFE OK' if not ruim else f'PROBLEMAS {ruim}')
