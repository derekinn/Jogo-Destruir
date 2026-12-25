# lista o que o Unity veria em cada FBX: nos, malhas (no espaco do Unity), materiais e numero de vertices
import os; AQUI=os.path.dirname(os.path.abspath(__file__))
import bpy,glob,json,os,sys
# malhas.py [nome,nome]: so esses, mantendo o resto do modelos.json
ARQ=AQUI+'/../fake/modelos.json'; so=sys.argv[1].split(',') if len(sys.argv)>1 else None; out=json.load(open(ARQ)) if so else {}
def maos():   # onde as maos, a cabeca e o pescoco do chefe estao em cada quadro de cada animacao, para o Unity de mentira
    sc=bpy.context.scene; arm=next(o for o in bpy.data.objects if o.type=='ARMATURE'); R={}
    for ac in bpy.data.actions:
        arm.animation_data.action=ac; arm.animation_data.action_slot=ac.slots[0]; q0,q1=(round(q) for q in ac.frame_range); R[ac.name.split('|')[-1]]=L=[]
        for q in range(q0,q1+1):
            sc.frame_set(q); w=[arm.matrix_world@arm.pose.bones[n].head for n in('Mao_E','Mao_D','Cabeca','Pescoco')]; L.append([round(v,4) for p in w for v in(-p.x,p.z,-p.y)])
    return R
for a in sorted(glob.glob(AQUI+'/../../Assets/Jogo/Modelos/*.fbx')):
    if so and os.path.basename(a)[:-4] not in so: continue
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=a); L=[]
    for o in bpy.data.objects:
        if o.type!='MESH': continue
        me=o.data; M=o.matrix_world; t=M.to_translation(); uv=me.uv_layers.active; S=set(); used=[]
        # Unity: x=-x, y=z, z=-y ; a malha fica no espaco do no (rotacao identidade)
        P=[((M@v.co)-t) for v in me.vertices]; U=[(-p.x,p.z,-p.y) for p in P]
        for p in me.polygons:
            if p.material_index not in used: used.append(p.material_index)
            for li in p.loop_indices:
                l=me.loops[li]; n=me.corner_normals[li].vector; u=uv.data[li].uv if uv else(0,0); S.add((l.vertex_index,round(n.x,3),round(n.y,3),round(n.z,3),round(u[0],4),round(u[1],4),p.material_index))
        L.append(dict(nome=o.name,pos=[round(-t.x,5),round(t.z,5),round(-t.y,5)],min=[round(min(q[i] for q in U),5) for i in range(3)],max=[round(max(q[i] for q in U),5) for i in range(3)],verts=len(S),mats=[me.materials[i].name for i in sorted(used)]))
    L.sort(key=lambda d:d['nome'])
    if bpy.data.armatures: L.append(dict(clipes=[[x.name,round((x.frame_range[1]-x.frame_range[0])/bpy.context.scene.render.fps,4)] for x in bpy.data.actions],maos=maos()))
    out[os.path.basename(a)[:-4]]=L
json.dump(out,open(ARQ,'w')); print('MODELOS',len(out),'malhas',sum(len(v) for v in out.values()))
