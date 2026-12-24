# gera_revolver.py saida [amostras]: os FBX do revolver e fotos de conferencia
import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy; bpy.ops.wm.read_factory_settings(use_empty=True)
from monta import *; import base,revolver as R
OUT=sys.argv[1]; os.makedirs(OUT,exist_ok=True)
def so(n): base.pecas.clear(); getattr(R,n)(); o=base.pecas[0].obj; o.name=n; return o
Rx=lambda a:Matrix.Rotation(a,4,'X'); Ry=lambda a:Matrix.Rotation(a,4,'Y'); Rz=lambda a:Matrix.Rotation(a,4,'Z'); T=lambda x,y,z:Matrix.Translation((x,y,z)); I4=Matrix.Identity(4)
def junto(nome,partes):
    os_=[]
    for o,m in partes: n=o.copy(); n.data=o.data.copy(); bpy.context.scene.collection.objects.link(n); n.data.transform(m); n.matrix_world=I4; os_.append(n)
    j=junta(os_,nome); limpa_mats(j); acaba(j,False); return j
rev,mao,pla,cai,cla,fur=[so(n) for n in('revolver','mao_do_revolver','placa_revolver','caixa_balas','clarao','furo')]
R90=math.pi/2
# a mao fecha no cabo: polegar para cima, antebraco para tras e para baixo
na_mao=junto('Revolver_na_mao',[(rev,I4),(mao,T(-.004,.05,-.028)@Rz(.1)@Rx(-.32)@Ry(-R90))])
out=[na_mao]+[junto(n,[(o,I4)]) for n,o in(('Revolver',rev),('Placa_revolver',pla),('Caixa_balas',cai),('Clarao',cla),('Furo',fur))]
for o in(rev,mao,pla,cai,cla,fur): bpy.data.objects.remove(o)
for o in out: fbx([o],f'{OUT}/{o.name}.fbx'); print('TRI',o.name,sum(len(f.vertices)-2 for f in o.data.polygons),[round(d,3) for d in o.dimensions],flush=True); o.hide_render=True
if len(sys.argv)<3: sys.exit()
D={o.name:o for o in out}
def I(n,m): x=poe(D[n],m); x.hide_render=False; return x
bpy.ops.mesh.primitive_plane_add(size=30,location=(0,-4.5,0),rotation=(R90,0,0)); bpy.context.object.data.materials.append(mat('parede'))
mundo('DCE6F0',.75); area((1.5,.8,1.6),(0,-1,0),1.2,60,(1,.9,.76)); area((-2,-1,1.2),(0,-.5,-.2),1.5,14,(.75,.86,1))
c=camera((0,0,0),(0,-1,0),31.18); c.data.sensor_width=36; c.data.sensor_fit='VERTICAL'; c.data.sensor_height=36; c.data.lens=18/math.tan(math.radians(30)); c.data.clip_start=.02
render(960,540,int(sys.argv[2]))
def tira(n,ps,loc=None,alvo=None,lente=None):
    if loc: c.location=loc; c.rotation_euler=(Vector(alvo)-Vector(loc)).to_track_quat('-Z','Y').to_euler(); c.data.lens=lente
    g=[I(a,m) for a,m in ps]; foto(f'{OUT}/{n}.png'); [bpy.data.objects.remove(o) for o in g]
POSE=T(-.15,-.42,-.17)@Rz(-.06)
tira('v1',[('Revolver_na_mao',POSE)]); tira('v2',[('Revolver_na_mao',POSE),('Clarao',POSE@T(0,-.243,.074))])
tira('v3',[('Placa_revolver',T(0,-1,0)),('Revolver',T(-.095,-1.07,.03)@Rz(R90)),('Caixa_balas',T(.5,-1,-.2))],(.25,-2.1,.15),(.15,-1,-.03),45)
tira('v4',[('Revolver_na_mao',I4)],(-.45,-.35,.2),(0,-.03,.02),60)
