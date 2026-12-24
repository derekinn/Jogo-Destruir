# gera_pistola.py saida [amostras [fotos...]]: os FBX da pistola e fotos de conferencia
import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy; bpy.ops.wm.read_factory_settings(use_empty=True)
from monta import *; import base,pistola as R
OUT=sys.argv[1]; os.makedirs(OUT,exist_ok=True)
def so(n): base.pecas.clear(); getattr(R,n)(); o=base.pecas[0].obj; o.name=n; return o
Rx=lambda a:Matrix.Rotation(a,4,'X'); Ry=lambda a:Matrix.Rotation(a,4,'Y'); Rz=lambda a:Matrix.Rotation(a,4,'Z'); T=lambda x,y,z:Matrix.Translation((x,y,z)); I4=Matrix.Identity(4)
def junto(nome,partes):
    os_=[]
    for o,m in partes: n=o.copy(); n.data=o.data.copy(); bpy.context.scene.collection.objects.link(n); n.data.transform(m); n.matrix_world=I4; os_.append(n)
    j=junta(os_,nome); limpa_mats(j); acaba(j,False); return j
arm,fer,pen,cap,mao,ind,esq,pla,cai,cla,fur=[so(n) for n in('armacao','ferrolho','pente','capsula','mao_da_pistola','indicador','mao_do_pente','placa_pistola','caixa_balas','clarao','furo')]
R90=math.pi/2
# a mao fecha no cabo: polegar para cima, antebraco para tras e para baixo. Ferrolho e pente ficam soltos: o jogo mexe neles
out=[junto('Pistola_na_mao',[(arm,I4),(mao,T(-.004,.056,-.03)@Rz(.1)@Rx(-.32)@Ry(-R90)),(ind,I4)]),junto('Pistola',[(arm,I4),(fer,I4),(pen,I4)])]
out+=[junto(n,[(o,I4)]) for n,o in(('Ferrolho',fer),('Pente',pen),('Capsula',cap),('Placa_pistola',pla),('Caixa_balas',cai),('Clarao',cla),('Furo',fur))]
out.append(junto('Mao_do_pente',[(esq,T(.006,.075,-.108)@Rz(-.55)@Rx(-.75)@Ry(R90-.15))]))   # a esquerda, segurando o pente por baixo
for o in(arm,fer,pen,cap,mao,ind,esq,pla,cai,cla,fur): bpy.data.objects.remove(o)
for o in out: fbx([o],f'{OUT}/{o.name}.fbx'); print('TRI',o.name,sum(len(f.vertices)-2 for f in o.data.polygons),[round(d,3) for d in o.dimensions],flush=True); o.hide_render=True
if len(sys.argv)<3: sys.exit()
D={o.name:o for o in out}
def I(n,m): x=poe(D[n],m); x.hide_render=False; return x
bpy.ops.mesh.primitive_plane_add(size=30,location=(0,-4.5,0),rotation=(R90,0,0)); bpy.context.object.data.materials.append(mat('parede'))
mundo('DCE6F0',.75); area((1.5,.8,1.6),(0,-1,0),1.2,60,(1,.9,.76)); area((-2,-1,1.2),(0,-.5,-.2),1.5,14,(.75,.86,1))
c=camera((0,0,0),(0,-1,0),31.18); c.data.sensor_width=36; c.data.sensor_fit='VERTICAL'; c.data.sensor_height=36; c.data.lens=18/math.tan(math.radians(30)); c.data.clip_start=.02
render(960,540,int(sys.argv[2]))
def tira(n,ps,loc=None,alvo=None,lente=None):
    if sys.argv[3:] and n not in sys.argv[3:]: return
    if loc: c.location=loc; c.rotation_euler=(Vector(alvo)-Vector(loc)).to_track_quat('-Z','Y').to_euler(); c.data.lens=lente
    g=[I(a,m) for a,m in ps]; foto(f'{OUT}/{n}.png'); [bpy.data.objects.remove(o) for o in g]
for m in bpy.data.materials:
    if m.name.startswith(('prata','corpo')): m.node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value=.3
POSE=T(-.15,-.42,-.17)@Rz(-.06); MAO=lambda m,tras=0:[('Pistola_na_mao',m),('Ferrolho',m@T(0,tras,0)),('Pente',m)]
tira('v1',MAO(POSE)); tira('v2',MAO(POSE,.045)+[('Clarao',POSE@T(0,-.25,.075))])
PEN=T(0,.0245*3,-.097*3+.17)
tira('v7',MAO(I4)[:2]+[('Pente',PEN),('Mao_do_pente',PEN)],(.42,.12,.12),(0,.0,-.03),45); tira('v8',MAO(POSE)[:2]+[('Pente',POSE),('Mao_do_pente',POSE)])
tira('v3',[('Placa_pistola',T(0,-1,0)),('Pistola',T(-.06,-1.07,.025)@Rz(R90)),('Caixa_balas',T(.5,-1,-.2))],(.25,-2.1,.15),(.15,-1,-.03),45)
tira('v4',[('Pistola',I4)],(-.36,-.36,.17),(0,-.085,.03),62); tira('v5',[('Pistola',I4)],(.42,-.13,.07),(0,-.09,.02),62); tira('v6',MAO(I4),(.12,.34,.2),(0,-.06,.04),55)
