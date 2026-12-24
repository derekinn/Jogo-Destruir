# prova.py saida [amostras]: o envelope das provas, e uma foto de conferencia
import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy; bpy.ops.wm.read_factory_settings(use_empty=True)
from monta import *; import base; from base import *
OUT=sys.argv[1]; os.makedirs(OUT,exist_ok=True); M=mat; rx=math.pi/2
KRAFT='D9A25C'; ABA='C08A46'
# origem no meio, frente para -Y; o papel aparece em cima e o carimbo fica nos dois lados, porque ele gira
with Peca('Prova'):
    box((.34,.022,.24),(0,0,0),M(KRAFT),bev=.007); box((.29,.008,.2),(.004,0,.045),M('claro'),rot=(0,.05,0),bev=.002); box((.29,.006,.2),(-.006,.005,.036),M('claro'),rot=(0,-.04,0),bev=.002)
    for s in(-1,1):
        box((.3,.004,.062),(0,s*.0125,.082),M(ABA),bev=.002)
        cyl(.017,.006,(0,s*.015,.062),M('vermelho'),rot=(rx,0,0),n=18,bev=.001); box((.005,.004,.05),(0,s*.0145,.036),M('vermelho'),bev=.001)
        box((.2,.003,.062),(0,s*.0118,-.05),M('vermelho'),bev=.001); box((.186,.003,.048),(0,s*.0128,-.05),M(KRAFT),bev=.001)
    texto('PROVA',.044,(0,-.0146,-.05),M('vermelho'))
    texto('PROVA',.044,(0,.0146,-.05),M('vermelho'),rot=(rx,0,math.pi)) if 'rot' in texto.__code__.co_varnames else None
o=base.pecas[0].obj; o.name='Prova'; limpa_mats(o); acaba(o,False)
fbx([o],f'{OUT}/Prova.fbx'); print('TRI',sum(len(f.vertices)-2 for f in o.data.polygons),[round(d,3) for d in o.dimensions],flush=True)
if len(sys.argv)<3: sys.exit()
bpy.ops.mesh.primitive_plane_add(size=30,location=(0,4,0),rotation=(rx,0,0)); bpy.context.object.data.materials.append(mat('parede'))
mundo('DCE6F0',.75); area((1.5,-1.5,1.6),(0,0,0),1.2,60,(1,.9,.76)); area((-2,-1,1.2),(0,0,0),1.5,14,(.75,.86,1))
c=camera((.35,-.9,.2),(0,0,0),45); render(800,500,int(sys.argv[2])); foto(f'{OUT}/v.png')
