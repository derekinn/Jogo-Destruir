import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy,os; bpy.ops.wm.read_factory_settings(use_empty=True)
from monta import *; import base,itens,maos
OUT=AQUI+'/maos'; os.makedirs(OUT,exist_ok=True)
def so(mod,n): base.pecas.clear(); getattr(mod,n)(); o=base.pecas[0].obj; o.name=n; return o
D=so(maos,'punho_direito'); E=so(maos,'punho_esquerdo'); X=so(itens,'extintor'); K=so(itens,'marreta'); P=so(maos,'porta')
Rx=lambda a:Matrix.Rotation(a,4,'X'); Ry=lambda a:Matrix.Rotation(a,4,'Y'); Rz=lambda a:Matrix.Rotation(a,4,'Z'); T=lambda x,y,z:Matrix.Translation((x,y,z))
def junto(nome,partes):
    os_=[]
    for o,m in partes: n=o.copy(); n.data=o.data.copy(); bpy.context.scene.collection.objects.link(n); n.data.transform(m); n.matrix_world=Matrix.Identity(4); os_.append(n)
    j=junta(os_,nome); limpa_mats(j); acaba(j,False); return j
# extintor como ariete: fundo do cilindro para a frente (-Y), um pouco inclinado
GR=T(0,.044,.02)            # leva o centro da pegada para a origem
def pega(lado,pos,roll,pitch,yaw): return T(*pos)@Rz(yaw)@Rx(pitch)@Ry(roll)@GR
R90=math.pi/2
# extintor como ariete: fundo para a frente (-Y), mao direita no gargalo, esquerda embaixo do corpo
ext=junto('Extintor_na_mao',[(X,T(0,0,0)@Rx(math.radians(-80))@Rz(math.pi)),(D,pega('d',(-.005,.315,.075),-.2,-.6,.3)),(E,pega('e',(.085,-.02,-.035),1.15,-.55,-.62))])
# marreta: cabo em pe, mao direita embaixo e esquerda em cima
mar=junto('Marreta_na_mao',[(K,T(0,0,0)),(D,pega('d',(0,0,-.13),-R90,-1.0,.3)),(E,pega('e',(0,0,.06),R90,-1.12,-.5))])
dr=junto('Punho_direito',[(D,Matrix.Identity(4))]); es=junto('Punho_esquerdo',[(E,Matrix.Identity(4))]); po=junto('Porta',[(P,Matrix.Identity(4))])
tri=lambda o:sum(len(f.vertices)-2 for f in o.data.polygons)
for o in(D,E,X,K,P): bpy.data.objects.remove(o)
for o in(dr,es,ext,mar,po): fbx([o],f'{OUT}/{o.name}.fbx'); print('TRI',o.name,tri(o),[round(d,3) for d in o.dimensions],flush=True); o.hide_render=True
bpy.ops.wm.save_as_mainfile(filepath=AQUI+'/maos.blend')
# visao em primeira pessoa: camera na origem olhando para -Y (frente). Direita da tela = -X
def I(o,m): n=poe(o,m); n.hide_render=False; return n
bpy.ops.mesh.primitive_plane_add(size=30,location=(0,-4.5,0),rotation=(rx_ if False else math.pi/2,0,0)); bpy.context.object.data.materials.append(mat('parede'))
bpy.ops.mesh.primitive_plane_add(size=30,location=(0,0,-1.65)); bpy.context.object.data.materials.append(mat('piso'))
mundo('DCE6F0',.75); area((1.5,.8,1.6),(0,-1,0),1.2,60,(1,.9,.76)); area((-2,-1,1.2),(0,-.5,-.2),1.5,14,(.75,.86,1))
c=camera((0,0,0),(0,-1,0),31.18); c.data.sensor_width=36; c.data.sensor_fit='VERTICAL'; c.data.sensor_height=36; c.data.lens=18/math.tan(math.radians(30)); c.data.clip_start=.02
render(960,540,int(sys.argv[1]))
poses=dict(
 v1=[(dr,T(-.16,-.45,-.17)@Rz(.22)@Rx(-.46)@Ry(-.16)),(es,T(.16,-.43,-.18)@Rz(-.22)@Rx(-.46)@Ry(.16))],
 v2=[(dr,T(-.035,-.72,-.065)@Rz(.16)@Rx(-.36)@Ry(-.3)),(es,T(.17,-.41,-.2)@Rz(-.22)@Rx(-.46)@Ry(.16))],
 v3=[(ext,T(-.16,-.62,-.2)@Rz(-.16)@Rx(-.12))],
 v4=[(mar,T(-.17,-.5,-.2)@Rx(.62)@Ry(-.28))])
for k,ps in poses.items():
    g=[I(o,m) for o,m in ps]; foto(f'{OUT}/{k}.png')
    for o in g: bpy.data.objects.remove(o)
if len(sys.argv)>2:
    c.location=(.16,-.42,.34); c.rotation_euler=(Vector((-.0,-.0,-.0))-c.location).to_track_quat('-Z','Y').to_euler(); c.data.lens=60; g=[I(dr,T(-.08,0,0)),I(es,T(.08,0,0))]; foto(f'{OUT}/v5.png')
    c.location=(.0,.5,.42); c.rotation_euler=(Vector((-.0,-.0,-.0))-c.location).to_track_quat('-Z','Y').to_euler(); foto(f'{OUT}/v6.png')

# converte as poses para o espaco da camera do Unity: x=-x, y=z, z=-y
S=Matrix(((-1,0,0),(0,0,1),(0,-1,0)))
import json
out={}
for k,ps in poses.items():
    for o,m in ps:
        R=S@m.to_3x3()@S.inverted(); t=S@m.to_translation(); q=R.to_quaternion()
        # Euler do Unity: Z, depois X, depois Y (matriz = Ry*Rx*Rz)
        import math as _m
        x=_m.asin(max(-1,min(1,-R[1][2]))); y=_m.atan2(R[0][2],R[2][2]); z=_m.atan2(R[1][0],R[1][1])
        out[k+'_'+o.name]=dict(pos=[round(v,3) for v in t],euler=[round(_m.degrees(v),1) for v in(x,y,z)],quat=[round(v,4) for v in(q.x,q.y,q.z,q.w)])
print('POSES',json.dumps(out))
