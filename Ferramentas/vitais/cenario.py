# o que reage a tiro: a luminaria do teto, os fios que ficam quando ela cai, o extintor de parede e a fumaca
from base import *
import base
from itens2 import letra
C.update(fumaca='E9EDEE',vermelho2='B8492F'); M=mat; rx=math.pi/2
def luminaria():     # origem no teto; 1,30 m em x
    with Peca('carcaca',frag=4,vel=(0,0,-.5),seed=4):
        box((1.3,.35,.045),(0,0,-.0225),M('rodape'),bev=.012); [box((1.3,.03,.05),(0,s*.16,-.06),M('rodape'),bev=.01) for s in(-1,1)]
        for s in(-1,1): box((.035,.35,.062),(s*.6325,0,-.057),M('metal'),bev=.01); [cyl(.009,.008,(s*.6325,t*.11,-.09),M('medio'),n=10,bev=0) for t in(-1,1)]
    with Peca('vidro',frag=6,vel=(0,0,-.8),seed=8): box((1.232,.292,.012),(0,0,-.074),M('FFF1D6',5),bev=0)
    with Peca('aletas',frag=2,vel=(0,0,-.4),seed=5):
        [box((.012,.292,.016),(x,0,-.084),M('metal'),bev=0) for x in(-.41,0,.41)]; box((1.232,.01,.014),(0,0,-.084),M('metal'),bev=0)
def luminaria_fios():
    with Peca('fios'):
        box((.3,.1,.01),(0,0,-.005),M('medio'),bev=.003); [cyl(.007,.006,(s*.12,0,-.012),M('metal'),n=8,bev=0) for s in(-1,1)]
        for x,c,p in((-.035,'vermelho',(-.09,.03)),(0,'preto',(.015,-.05)),(.035,'azul',(.1,.02))):
            tubo([(x,0,-.008),(x*1.2,0,-.09),(x+p[0]*.5,p[1],-.13),(x+p[0],p[1]*1.4,-.2)],.0065,M(c)); tubo([(x+p[0],p[1]*1.4,-.2),(x+p[0]*1.12,p[1]*1.5,-.222)],.0035,M('laranja'))
def casca(z0,z1,r=.088):   # um anel do cilindro
    return cyl(r,z1-z0,(0,-.135,(z0+z1)/2),M('vermelho'),n=28,bev=.012)
def extintor_parede():     # origem na parede, na altura do meio do cilindro; frente para -Y
    with Peca('placa','fixo'):
        box((.42,.016,1.0),(0,-.008,.1),M('amarelo'),bev=.006)
        for i in range(5):       # faixa de perigo em cima e embaixo
            for z in(-.357,.557): box((.034,.004,.074),(-.16+i*.08,-.017,z),M('preto'),rot=(0,.5,0),bev=0)
        box((.4,.004,.12),(0,-.0175,.447),M('preto'),bev=0); letra('SOB PRESSÃO',.062,(0,-.0205,.447),M('amarelo'))
        for z in(-.13,.13): box((.24,.03,.03),(0,-.03,z),M('escuro'),bev=.006)
    with Peca('cilindro',frag=5,vel=(0,-1.6,1),seed=6):
        casca(-.27,.2); cyl(.088,.08,(0,-.135,.236),M('vermelho'),r2=.032,n=28,bev=0)
        for z in(-.13,.13): tor(.0885,.007,(0,-.135,z),M('escuro'),n=28)
        cyl(.0895,.13,(0,-.135,0),M('claro'),n=28,bev=0); cyl(.0902,.02,(0,-.135,.045),M('amarelo'),n=28,bev=0)
        letra('CO2',.075,(0,-.2262,-.02),M('vermelho2'))
    with Peca('valvula',vel=(0,-1,1.8)):
        cyl(.026,.06,(0,-.135,.3),M('latao'),n=16); box((.036,.15,.02),(0,-.17,.345),M('preto'),rot=(.28,0,0)); box((.032,.13,.016),(0,-.165,.305),M('preto')); tor(.018,.004,(.03,-.135,.325),M('metal'),rot=(0,rx,0),n=14)
    with Peca('difusor',vel=(.9,-1,.8)):
        tubo([(0,-.135,.29),(.1,-.15,.31),(.15,-.17,.16),(.128,-.18,-.02)],.013,M('preto')); cyl(.03,.22,(.128,-.18,-.1),M('preto'),r2=.018,n=18,bev=0); cyl(.045,.02,(.128,-.18,-.215),M('escuro'),r2=.03,n=18,bev=0)
def fumaca():        # um bolo de fumaca de 1 m, que o jogo copia, cresce e encolhe
    with Peca('fumaca'):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=3,radius=.4); o=bpy.context.object; random.seed(12); B=[Vector([random.gauss(0,1) for _ in range(3)]).normalized() for _ in range(13)]
        for v in o.data.vertices: n=v.co.normalized(); v.co=n*(.36+.14*max(math.exp(-((n-b).length/.52)**2) for b in B))
        add(o,M('fumaca'),0)
