# gera_cenario.py saida [amostras]: luminaria, fios, extintor de parede e fumaca, inteiros e quebrados, e fotos de conferencia
import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy; bpy.ops.wm.read_factory_settings(use_empty=True)
from monta import *; import base,cenario
OUT=sys.argv[1]; os.makedirs(OUT,exist_ok=True); D={}
for n in('luminaria','luminaria_fios','extintor_parede','fumaca'):
    d=D[n]=cria(cenario,n)
    for o,_,_,_ in d['quebrado']:            # apagada: o vidro quebrado nao brilha
        for k in o.material_slots:
            if k.material.name=='FFF1D6_luz': k.material=mat('E4DCC8')
    if d['quebrado'] and len(base.pecas)>1:
        for o,_,_,_ in d['quebrado']: o.location+=Vector((0,0,50))
        r=bpy.data.objects.new(d['nome']+'_quebrado',None); bpy.context.scene.collection.objects.link(r); q=[o for o,_,_,_ in d['quebrado']]
        for o in q: o.parent=r; o.hide_render=False
        bpy.context.view_layer.update(); fbx([r]+q,f"{OUT}/{d['nome']}_quebrado.fbx")
        for o in q: o.parent=None; o.hide_render=True
        bpy.data.objects.remove(r)
    i=d['inteiro']; i.location=(0,0,0); fbx([i],f"{OUT}/{d['nome']}.fbx")
if len(sys.argv)<3: sys.exit()
T=lambda x,y,z:Matrix.Translation((x,y,z))
def I(o,m): x=poe(o,m); x.hide_render=False; return x
def folha(n,m,abre=.12):
    d=D[n]; I(d['inteiro'],m)
    c=Vector((0,0,0))
    for o,fx,v,loc in d['quebrado']: I(o,m@T(.95 if n!='luminaria' else 0,0 if n!='luminaria' else -.0,0 if n!='luminaria' else -.45)@Matrix.Translation(loc*(1 if fx else 1+abre)))
bpy.ops.mesh.primitive_plane_add(size=30,location=(0,.001,0),rotation=(math.pi/2,0,0)); bpy.context.object.data.materials.append(mat('parede'))
folha('extintor_parede',T(-.5,0,0)); T2=T(-2.1,-.6,.3); folha('luminaria',T2@Matrix.Rotation(-.5,4,'X')); I(D['luminaria_fios']['inteiro'],T(-3.1,-.5,.3)@Matrix.Rotation(-.3,4,'X'))
mundo('DCE6F0',.8); area((1.5,-2.5,2),(0,0,0),1.5,70,(1,.9,.76)); area((-3.5,-2.5,1),(-2,0,0),1.5,40,(.85,.9,1)); camera((-1.1,-3.3,.05),(-1.1,0,-.02),36); render(1600,700,int(sys.argv[2])); foto(OUT+'/cenario.png')
