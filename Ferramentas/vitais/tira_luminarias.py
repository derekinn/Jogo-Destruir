# tira_luminarias.py origem saida: tira das salas as luminarias do teto, que agora sao objetos soltos (Luminaria.fbx), e confere que o resto ficou igual
import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy,bmesh
from monta import fbx
ORI,OUT=sys.argv[1:3]; os.makedirs(OUT,exist_ok=True)
def le(a): bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=a); return next(o for o in bpy.data.objects if o.type=='MESH')
def retrato(o,fora=()):   # cada canto de cada face, em ordem: material, lugar e normal
    me=o.data; M=o.matrix_world; N=M.to_3x3(); return [(me.materials[p.material_index].name,M@me.vertices[me.loops[i].vertex_index].co,(N@me.corner_normals[i].vector).normalized()) for p in me.polygons if p.index not in fora for i in p.loop_indices]
def luminarias(o):
    bm=bmesh.new(); bm.from_mesh(o.data); M=o.matrix_world; visto=set(); f=[]; q=0; lugares=[]
    for v in bm.verts:
        if v in visto: continue
        st=[v]; visto.add(v); ilha=[]
        while st:
            a=st.pop(); ilha.append(a)
            for e in a.link_edges:
                b=e.other_vert(a)
                if b not in visto: visto.add(b); st.append(b)
        c=[M@a.co for a in ilha]; lo=[min(p[i] for p in c) for i in range(3)]; hi=[max(p[i] for p in c) for i in range(3)]; t=sorted((round(hi[0]-lo[0],2),round(hi[1]-lo[1],2)))
        if lo[2]>2.94 and hi[2]<3.02 and t in([.35,1.3],[.27,1.2],[.25,1.22]): f+=[x.index for x in {x for a in ilha for x in a.link_faces}]; q+=1; lugares.append((round((lo[0]+hi[0])/2,2),round((lo[1]+hi[1])/2,2),hi[1]-lo[1]>1)) if t[0]==.35 else None
    bm.free(); return set(f),q,lugares
for s in 'administrativo corredor recepcao copa almoxarifado servidor gerador cofre'.split():
    o=le(f'{ORI}/Sala_{s}.fbx'); f,q,l=luminarias(o); antes=retrato(o,f)
    bm=bmesh.new(); bm.from_mesh(o.data); bm.faces.ensure_lookup_table(); M=o.matrix_world.copy(); N=M.to_3x3(); eixo=M.copy(); nor=[[tuple((N@o.data.corner_normals[i].vector).normalized()) for i in p.loop_indices] for p in o.data.polygons if p.index not in f]
    bmesh.ops.delete(bm,geom=[x for x in bm.faces if x.index in f],context='FACES'); bm.to_mesh(o.data); bm.free(); o.data.transform(M); o.matrix_world.identity();   # sem giro no objeto: so assim o arquivo sai com o eixo para cima dentro da malha, como o Unity espera
    o.data.normals_split_custom_set([n for p in nor for n in p])
    bpy.context.view_layer.objects.active=o; o.select_set(True); bpy.ops.object.material_slot_remove_unused(); fbx([o],f'{OUT}/Sala_{s}.fbx')
    n=le(f'{OUT}/Sala_{s}.fbx'); assert max(abs(a-b) for x,y in zip(eixo,n.matrix_world) for a,b in zip(x,y))<1e-5,s+': eixo trocado'; d=retrato(n); assert len(d)==len(antes) and all(x[0]==y[0] for x,y in zip(antes,d)),s
    print('SALA',s,'pecas tiradas',q,'luminarias',l,'cantos',len(d),'maior diferenca: lugar',round(max((x[1]-y[1]).length for x,y in zip(antes,d)),6),'normal',round(max((x[2]-y[2]).length for x,y in zip(antes,d)),4),flush=True)
