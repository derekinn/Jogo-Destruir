import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy,os; bpy.ops.wm.read_factory_settings(use_empty=True)
from monta import *; import itens,time
W,H,SPP=map(int,sys.argv[1:4]); os.makedirs(AQUI+'/adm',exist_ok=True)
A={n:cria(itens,n,dict(mesa='D8AE80',escrivaninha='D8AE80',cadeira='EFD289',planta='B0752B').get(n,'miolo'),saida=AQUI+'/adm') for n in('mesa','escrivaninha','computador','telefone','tv','cadeira','planta','extintor','marreta','chave','relogio','caneca','papeis')}
bpy.ops.wm.save_as_mainfile(filepath=AQUI+'/adm.blend')
box((40,40,.2),(0,0,-.1),mat('piso'),bev=0); box((40,.2,14),(0,6,7),mat('parede'),bev=0)
mundo('DCE6F0',.6); area((-4,-6,7),(0,0,.4),3,900,(1,.88,.72)); area((6,-4,4),(0,0,.5),4,160,(.7,.84,1))
def I(n,x,y,z=0,rz=0,s=1,rot=None): o=poe(A[n]['inteiro'],Matrix.Translation((x,y,z))@(rot or Matrix.Rotation(rz,4,'Z'))@Matrix.Scale(s,4))
I('mesa',-3.1,1.5,rz=.15); I('escrivaninha',-1.0,1.55,rz=.1); I('cadeira',.45,1.35,rz=.5); I('planta',1.4,1.6); I('tv',3.1,1.9,.62,rz=-.12)
I('computador',-2.6,-.5,0,rz=.1); I('telefone',-1.55,-.55,rz=-.3); I('extintor',-.75,-.5,.19,rz=.2); I('caneca',-.2,-.65); I('papeis',.25,-.55,rz=.3); I('marreta',1.35,-.45,.06,rot=Matrix.Rotation(.35,4,'Z')@Matrix.Rotation(-rx_ if False else math.radians(-90),4,'X')@Matrix.Translation((0,0,-.3))); I('relogio',2.35,-.45,.18,rz=0); I('chave',3.15,-.75,.03,rz=-.1,s=2.2)
camera((0,-7.2,3.0),(-.02,.5,.5),35.5); render(W,H,SPP); foto(AQUI+'/catalogo.png')
