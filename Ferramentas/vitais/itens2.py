# objetos da recepcao, da copa, do almoxarifado e as portas
import os; AQUI=os.path.dirname(os.path.abspath(__file__))
from base import *
import base
from itens import papel, caixa
rx=math.pi/2; M=mat
L=lambda c,e=1: mat(c,e)
_f=None
def letra(t,size,l,m,rot=(rx,0,0),ext=.002):
    global _f
    if _f is None or _f.name not in bpy.data.fonts: _f=bpy.data.fonts.load(AQUI+'/../../Assets/Jogo/Fontes/Baloo2_700Bold.ttf'); 
    c=bpy.data.curves.new('x','FONT'); c.font=_f; c.body=t; c.size=size; c.align_x='CENTER'; c.align_y='CENTER'; c.extrude=ext; c.resolution_u=2; o=bpy.data.objects.new('x',c); bpy.context.scene.collection.objects.link(o); o.location=l; o.rotation_euler=rot; c.materials.append(m); return add(o,m,0)
def bola(r,l,m,esc=(1,1,1),seg=14,ring=8):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=seg,ring_count=ring,radius=r,location=l); o=bpy.context.object; o.scale=esc; return add(o,m,0)
def emblema(x,y,z,r,fundo='petroleo',fig='ouro'):
    cyl(r,.024,(x,y,z),M(fig),rot=(rx,0,0),n=36,bev=.006); cyl(r*.88,.012,(x,y-.012,z),M(fundo),rot=(rx,0,0),n=36,bev=0)
    for i,h in enumerate((.4,.68,1.0)): box((r*.27,.014,r*h),(x+(i-1)*r*.42,y-.022,z-r*.5+r*h/2),M(fig),bev=.004,seg=1)
def poca(x,y,r,seed=1):
    random.seed(seed)
    with Peca('poca','fixo',so_quebrado=True):
        for i in range(5): a=i*1.3; d=0 if i==0 else r*.62; cyl(r*(1 if i==0 else random.uniform(.35,.55)),.006,(x+d*math.cos(a),y+d*math.sin(a),.004+i*.0004),M('8CCBEA'),n=26,bev=0)

# ------------------------------------------------------------ recepcao
def balcao():
    with Peca('frente',frag=8,vel=(0,-1,.5),seed=3):
        box((2.6,.05,1.03),(0,-.36,.525),M('madeira'),bev=.01)
        for i in range(17): box((.07,.024,.93),(-1.2+i*.15,-.394,.53),M('A9683A'),bev=.006,seg=1)
    for s in(-1,1):
        with Peca('lado_'+('e' if s<0 else 'd'),frag=3,fica=.35 if s<0 else None,vel=(s,.1,.4),seed=5+s): box((.06,.78,1.03),(s*1.3,0,.525),M('petroleo2'),bev=.012)
    with Peca('prateleira',frag=6,vel=(0,-.8,1.0),seed=7): box((2.76,.36,.05),(0,-.3,1.075),M('claro'),bev=.018,seg=3)
    with Peca('tampo',frag=5,vel=(0,.5,.8),seed=9): box((2.52,.62,.04),(0,.08,.74),M('madeira'),bev=.012)
    with Peca('luz',vel=(.3,-1,.3)): box((2.5,.02,.022),(0,-.415,1.03),L('FFD9A0'),bev=0)
    with Peca('emblema',vel=(.4,-1.6,.9)): emblema(0,-.415,.56,.2)
    for i,x in enumerate((-.95,.95)):
        with Peca(f'gaveteiro_{i+1}',frag=4,fica=.2 if i==0 else None,vel=(0,1.0,.4),seed=11+i): box((.46,.5,.62),(x,.1,.36),M('claro'),bev=.012)
        for k in range(2):
            with Peca(f'gaveta_{i+1}{k+1}',vel=((k-.5),1.6,.6)): box((.42,.04,.27),(x,.365,.21+k*.3),M('claro'),bev=.012); box((.15,.022,.02),(x,.395,.29+k*.3),M('metal'),bev=.006)
    papel(6,0,.1,.5,seed=5)
def sofa():
    c='D99A3D'
    with Peca('base',frag=4,fica=.2,vel=(0,-.3,.4),seed=2): box((1.62,.78,.26),(0,0,.23),M(c),bev=.05,seg=3)
    for i,s in enumerate((-1,1)):
        with Peca(f'almofada_{i+1}',frag=2,vel=(s*.4,-1,1),seed=3+i): box((.66,.64,.17),(s*.335,-.06,.43),M('E3AA52'),bev=.06,seg=4)
        with Peca(f'encosto_{i+1}',frag=2,vel=(s*.3,.7,.9),seed=5+i): box((.67,.2,.46),(s*.335,.28,.66),M('E3AA52'),rot=(-.16,0,0),bev=.07,seg=4)
        with Peca('braco_'+('e' if s<0 else 'd'),frag=2,vel=(s*1.2,0,.6),seed=7+i): box((.2,.82,.5),(s*.77,0,.37),M(c),bev=.07,seg=4)
    with Peca('pes','fixo'):
        for a in(-1,1):
            for b in(-1,1): cyl(.022,.1,(a*.72,b*.3,.05),M('madeira'),r2=.034,n=12)
    random.seed(4)
    for k in range(8):
        with Peca(f'espuma_{k+1}',so_quebrado=True,vel=(random.uniform(-1,1),random.uniform(-1.4,.4),random.uniform(1,2))): box((.1,.075,.06),(random.uniform(-.6,.6),random.uniform(-.2,.2),.5),M('EFD289'),rot=(0,0,k),bev=.02)
def mesa_centro():
    with Peca('tampo',frag=11,vel=(0,-.3,1.0),seed=4): box((1.0,.58,.028),(0,0,.402),M('vidro'),bev=.006)
    for s in(-1,1):
        with Peca('pe_'+('e' if s<0 else 'd'),vel=(s*.8,0,.5)):
            for b in(-1,1): box((.045,.045,.39),(s*.4,b*.22,.195),M('madeira'))
            box((.045,.48,.045),(s*.4,0,.362),M('madeira'))
    with Peca('trave',vel=(.1,.6,.5)): box((.8,.045,.045),(0,0,.32),M('madeira'))
def bebedouro():
    with Peca('corpo',frag=5,fica=.4,vel=(.1,-.6,.4),seed=3): box((.33,.33,.94),(0,0,.47),M('claro'),bev=.03,seg=3); box((.25,.02,.32),(0,-.163,.24),M('D8D2C4'),bev=.01)
    with Peca('painel',vel=(.3,-1.2,.8)):
        box((.27,.03,.24),(0,-.165,.77),M('medio'),bev=.012); box((.2,.08,.02),(0,-.195,.665),M('escuro'),bev=.006)
        for s,c in((-1,'3E7CA6'),(1,'vermelho')): cyl(.015,.05,(s*.06,-.2,.8),M(c),rot=(rx,0,0),n=12); box((.02,.02,.035),(s*.06,-.215,.78),M('claro'),bev=.004)
    with Peca('galao',frag=8,vel=(-.2,-.3,1.2),seed=5):
        cyl(.055,.07,(0,0,.965),M('agua'),n=18,bev=0); cyl(.06,.07,(0,0,1.02),M('agua'),r2=.138,n=26,bev=0); cyl(.138,.3,(0,0,1.205),M('agua'),n=26,bev=.03)
        for z in(1.12,1.2,1.28): tor(.138,.008,(0,0,z),M('5FAEDB'),n=26)
    poca(.05,-.25,.34,3)
    random.seed(2)
    for k in range(3):
        with Peca(f'copo_{k+1}',so_quebrado=True,vel=(random.uniform(-1,1),-1,1.3)): cyl(.028,.08,(k*.07-.07,-.2,.9),M('claro'),r2=.036,n=14,bev=0)
def placa(pts,y,esp,cor,bev=0):
    """recorte: contorno (x,z) visto de frente, com a face da frente em y e esp de grossura para tras"""
    area=sum(a[0]*b[1]-b[0]*a[1] for a,b in zip(pts,pts[1:]+pts[:1])); pts=pts if area>0 else pts[::-1]
    bm=bmesh.new(); F_=[bm.verts.new((x,y,z)) for x,z in pts]; T_=[bm.verts.new((x,y+esp,z)) for x,z in pts]; n=len(pts); bm.faces.new(F_); bm.faces.new(T_[::-1])
    for i in range(n): bm.faces.new((F_[i],T_[i],T_[(i+1)%n],F_[(i+1)%n]))
    bmesh.ops.recalc_face_normals(bm,faces=bm.faces[:]); me=bpy.data.meshes.new('placa'); bm.to_mesh(me); bm.free(); o=bpy.data.objects.new('placa',me); bpy.context.scene.collection.objects.link(o); return add(o,mat(cor),bev,1,False)
def quadro():   # na parede, origem no centro
    with Peca('moldura_cima',vel=(.2,-1,.6)): box((.56,.035,.045),(0,-.018,.345),M('madeira'))
    with Peca('moldura_baixo',vel=(-.2,-1,.2)): box((.56,.035,.045),(0,-.018,-.345),M('madeira'))
    for s in(-1,1):
        with Peca('moldura_'+('e' if s<0 else 'd'),vel=(s*.8,-1,.4)): box((.045,.035,.65),(s*.258,-.018,0),M('madeira'))
    with Peca('foto',frag=5,vel=(0,-1.3,.5),seed=3):
        box((.5,.01,.68),(0,-.014,0),M('papel'),bev=0); box((.4,.004,.4),(0,-.021,.09),M('7FB0BE'),bev=0)
        # o chefe, em camadas de recorte: cada uma um pouco mais para a frente, para nenhuma ficar no mesmo plano
        pele,somb,cab,dente='E3AE88','C98F6C','2C211D','F7F4EC'; oval=lambda cx,cz,a,b,n=28,e=1: [(cx+a*math.copysign(abs(math.cos(q))**e,math.cos(q)),cz+b*math.copysign(abs(math.sin(q))**e,math.sin(q))) for q in(2*math.pi*k/n for k in range(n))]
        placa([(-.036,.06),(.036,.06),(.038,-.04),(-.038,-.04)],-.0258,.004,somb)
        placa([(-.178,-.108),(-.172,-.052),(-.150,-.026),(-.100,-.010),(-.046,.004),(-.034,-.012),(0,-.022),(.034,-.012),(.046,.004),(.100,-.010),(.150,-.026),(.172,-.052),(.178,-.108)],-.0290,.006,'2AA04A',.003)
        placa([(-.050,.007),(-.038,-.013),(0,-.024),(.038,-.013),(.050,.007),(.054,-.001),(.042,-.023),(0,-.034),(-.042,-.023),(-.054,-.001)],-.0325,.005,'21863D')
        for s in(-1,1): placa([(s*x,z) for x,z in((.010,-.080),(.060,-.088),(.112,-.078),(.112,-.082),(.060,-.093),(.010,-.085))][::s],-.0310,.003,'21863D')      # peitoral
        for s in(-1,1): placa(oval(s*.080,.112,.016,.024,16),-.0270,.005,somb)
        placa(oval(0,.112,.079,.098,32,.86),-.0305,.009,pele,.003)
        placa([(-.084,.118),(-.089,.165),(-.084,.205),(-.074,.232),(-.056,.250),(-.040,.249),(-.018,.268),(.006,.265),(.034,.279),(.060,.270),(.088,.268),(.096,.246),(.088,.215),(.089,.165),(.084,.118),(.073,.126),(.069,.160),(.056,.182),(.020,.187),(-.020,.184),(-.056,.180),(-.069,.160),(-.073,.126)],-.0345,.013,cab,.003)
        for s in(-1,1):
            placa(oval(s*.031,.122,.0145,.0105,18),-.0350,.003,dente); placa(oval(s*.030,.1215,.0068,.0068,14),-.0372,.003,'3E4A3A')
            placa([(s*x,z) for x,z in((.011,.139),(.030,.148),(.052,.146),(.052,.153),(.030,.158),(.011,.150))][::s],-.0355,.005,cab)
        placa(oval(.001,.095,.0115,.0085,16),-.0360,.006,somb,.002)
        placa([(-.036,.071),(0,.064),(.038,.074),(.030,.054),(.014,.044),(-.012,.043),(-.028,.052)],-.0345,.003,'8A3B34'); placa([(-.030,.0675),(0,.0610),(.032,.0700),(.024,.057),(.010,.0505),(-.010,.050),(-.023,.056)],-.0368,.003,dente)
        letra('FUNCIONÁRIO',.062,(0,-.021,-.185),M('petroleo')); letra('DO MÊS',.082,(0,-.021,-.26),M('vermelho'))
# ------------------------------------------------------------ copa
def geladeira():
    c='A8CFC0'
    with Peca('corpo',frag=7,fica=.45,vel=(0,.4,.4),seed=4): box((.72,.6,1.72),(0,.05,.9),M(c),bev=.05,seg=4)
    with Peca('pes','fixo'): [cyl(.03,.05,(a*.28,b*.22+.04,.025),M('escuro'),n=12) for a in(-1,1) for b in(-1,1)]
    with Peca('porta_baixo',vel=(.5,-1.7,.5)):
        box((.72,.075,1.13),(0,-.295,.625),M(c),bev=.032,seg=3); box((.03,.045,.42),(-.28,-.352,.86),M('metal'),bev=.012)
        box((.2,.004,.25),(.1,-.336,.88),M('papel'),rot=(0,.06,0),bev=0); [letra(t,.05,(.1+i*.003,-.339,.955-i*.05),M('petroleo'),rot=(rx,.06,0)) for i,t in enumerate(('NÃO MEXA','NA MINHA','MARMITA'))]
        for x,z,k in((.1,1.0,'vermelho'),(-.1,1.06,'amarelo'),(.24,.62,'3E7CA6'),(-.02,.5,'verde')): cyl(.02,.014,(x,-.342,z),M(k),rot=(rx,0,0),n=14,bev=.004)
    with Peca('porta_cima',vel=(-.5,-1.7,.9)): box((.72,.075,.5),(0,-.295,1.46),M(c),bev=.032,seg=3); box((.03,.045,.24),(-.28,-.352,1.4),M('metal'),bev=.012); box((.13,.012,.03),(.2,-.336,1.62),M('metal'),bev=.004)
    for k,z in enumerate((.62,.95)):
        with Peca(f'prateleira_{k+1}',so_quebrado=True,vel=(.2,-1.2,.4)): [box((.6,.012,.012),(0,-.1+i*.07,z),M('metal'),bev=0) for i in range(6)]; [box((.012,.4,.012),(s*.29,.07,z),M('metal'),bev=0) for s in(-1,1)]
    for k,(x,z,c1) in enumerate(((-.15,.7,'laranja'),(.12,.7,'verde'),(0,1.03,'3E7CA6'))):
        with Peca(f'marmita_{k+1}',so_quebrado=True,vel=((k-1)*.8,-1.7,1.0)): box((.2,.15,.07),(x,-.08,z),M(c1),bev=.018); box((.21,.16,.02),(x,-.08,z+.042),M('claro'),bev=.008)
    for k,(x,c1) in enumerate(((-.2,'verde'),(.22,'laranja'))):
        with Peca(f'garrafa_{k+1}',so_quebrado=True,vel=((k-.5)*1.4,-1.5,1.0)): cyl(.038,.18,(x,-.05,1.14),M(c1),n=16,bev=.01); cyl(.014,.07,(x,-.05,1.26),M(c1),n=12); cyl(.017,.02,(x,-.05,1.3),M('claro'),n=12)
    for k in range(4):
        with Peca(f'tomate_{k+1}',so_quebrado=True,vel=(k*.7-1,-1.6,1.3)): bola(.036,(k*.08-.12,-.1,.5),M('vermelho'),(1,1,.85),12,6)
def microondas():
    with Peca('corpo',frag=5,vel=(.2,.3,.8),seed=2): box((.52,.35,.3),(0,.015,.158),M('claro'),bev=.02,seg=3)
    with Peca('porta',frag=3,vel=(-.4,-1.6,.6),seed=3): box((.36,.03,.26),(-.065,-.172,.158),M('escuro'),bev=.01); box((.26,.006,.17),(-.075,-.189,.162),M('3B4450'),bev=0); box((.018,.035,.2),(.098,-.2,.158),M('metal'),bev=.007)
    with Peca('painel',vel=(.8,-1.3,.9)):
        box((.12,.03,.26),(.188,-.172,.158),M('medio'),bev=.008); box((.09,.006,.042),(.188,-.189,.25),L('6BE37A',3),bev=0)
        for i in range(3):
            for j in range(4): box((.022,.008,.02),(.16+i*.028,-.19,.2-j*.034),M('claro'),bev=.003,seg=1)
    with Peca('prato',so_quebrado=True,vel=(.1,-1.2,1.5)): cyl(.13,.012,(0,-.02,.1),M('vidro'),n=26,bev=0)
def cafeteira():
    with Peca('corpo',frag=5,vel=(0,.3,.8),seed=3): box((.36,.3,.34),(0,.05,.2),M('escuro'),bev=.03,seg=3)
    with Peca('base',vel=(.2,-.5,.3)): box((.4,.42,.04),(0,-.01,.022),M('metal'),bev=.012); box((.26,.13,.012),(0,-.15,.045),M('preto'),bev=.003)
    with Peca('tampa',vel=(-.2,-.4,1.2)): box((.4,.38,.035),(0,0,.385),M('metal'),bev=.012)
    with Peca('bico',vel=(.4,-1.6,.7)): cyl(.038,.06,(0,-.14,.27),M('metal'),n=18); cyl(.034,.03,(0,-.14,.225),M('preto'),n=18); cyl(.014,.14,(0,-.235,.232),M('madeira'),rot=(rx,0,0),n=12); [cyl(.007,.03,(s*.015,-.14,.2),M('metal'),n=8,bev=0) for s in(-1,1)]
    with Peca('mostrador',vel=(.9,-1.4,.8)): cyl(.036,.014,(.11,-.105,.315),M('claro'),rot=(rx,0,0),n=20); box((.004,.004,.026),(.115,-.115,.322),M('vermelho'),rot=(0,.5,0),bev=0); [cyl(.013,.014,(-.13+i*.036,-.105,.315),L(c,3) if i<2 else M('metal'),rot=(rx,0,0),n=12) for i,c in enumerate(('6BE37A','FFB03A','metal'))]
    for k,(x,c) in enumerate(((-.1,'laranja'),(0,'claro'),(.1,'3E7CA6'))):
        with Peca(f'xicara_{k+1}',vel=((k-1)*1.1,-1.2,1.6)): cyl(.026,.05,(x,.04,.428),M(c),r2=.034,n=16); tor(.014,.004,(x+.038,.04,.43),M(c),rot=(rx,0,0),n=12)
    random.seed(5)
    for k in range(6):
        with Peca(f'grao_{k+1}',so_quebrado=True,vel=(random.uniform(-1.2,1.2),random.uniform(-1.6,.4),1.5)): box((.03,.02,.014),(k*.03-.08,-.05,.35),M('4A2C1A'),bev=.006,seg=1)
def bancada():
    W=2.4
    with Peca('tampo',frag=7,vel=(0,-.6,.9),seed=3): box((W+.04,.64,.05),(0,0,.885),M('claro'),bev=.014)
    with Peca('cuba',vel=(.1,.2,1.0)): box((.52,.4,.016),(-.05,-.02,.915),M('metal'),bev=.006); box((.44,.32,.008),(-.05,-.02,.924),M('medio'),bev=0)
    with Peca('torneira',vel=(.4,-.9,1.6)): cyl(.026,.03,(-.05,.22,.925),M('metal'),n=14); tubo([(-.05,.22,.93),(-.05,.22,1.16),(-.05,.13,1.22),(-.05,.03,1.18),(-.05,.02,1.12)],.013,M('metal'))
    with Peca('base','fixo'): box((W,.56,.09),(0,.02,.045),M('escuro'),bev=.006)
    with Peca('fundo',frag=4,vel=(0,.5,.3),seed=4): box((W-.05,.025,.77),(0,.29,.475),M('petroleo2'),bev=0)
    for k,x in enumerate((-1.19,-.6,0,.6,1.19)):
        with Peca(f'divisoria_{k+1}','caco',frag=2 if k%2 else 3,fica=.42 if k in(0,3) else None,vel=((k-2)*.4,-.2,.4),seed=5+k): box((.026,.56,.77),(x,.02,.475),M('petroleo2'),bev=.004)
    for k in range(4):
        with Peca(f'porta_{k+1}',vel=((k-1.5)*.5,-1.8,.4+.2*(k%2))): x=-.9+k*.6; box((.575,.026,.75),(x,-.275,.475),M('petroleo2'),bev=.01); box((.42,.014,.58),(x,-.29,.475),M('petroleo'),bev=.012); cyl(.017,.03,(x+(.22 if k%2==0 else -.22),-.31,.62),M('latao'),rot=(rx,0,0),n=14)
    with Peca('cano',so_quebrado=True,vel=(0,-.6,.4)): tubo([(-.05,0,.8),(-.05,0,.5),(.05,0,.42),(.2,.05,.42)],.022,M('metal'))
    for k in range(4):
        with Peca(f'prato_{k+1}',so_quebrado=True,vel=((k-1.5)*.9,-1.7,1.2)): cyl(.1,.014,(.5+k*.05,-.05,.4+k*.03),M('claro'),r2=.12,n=20,bev=0)
    poca(-.05,-.35,.42,5)
def prateleira():   # na parede, origem no centro da tabua
    with Peca('tabua',frag=4,vel=(0,-.6,.3),seed=3): box((1.5,.24,.035),(0,-.12,0),M('madeira'),bev=.01)
    for s in(-1,1):
        with Peca('mao_'+('e' if s<0 else 'd'),vel=(s*.4,-.6,.2)): box((.03,.2,.03),(s*.55,-.1,-.035),M('latao'),bev=.005); box((.03,.03,.16),(s*.55,-.015,-.09),M('latao'),bev=.005)
    for k,(x,c) in enumerate(((-.62,'laranja'),(-.48,'claro'),(-.34,'3E7CA6'),(-.2,'amarelo'))):
        with Peca(f'caneca_{k+1}',vel=((k-1.5)*.7,-1.5,1.0)): cyl(.04,.09,(x,-.12,.064),M(c),n=20); tor(.024,.006,(x+.045,-.12,.066),M(c),rot=(rx,0,0),n=14)
    for k in range(3):
        with Peca(f'prato_{k+1}',vel=((k-1)*.8,-1.6,1.3)): cyl(.1,.014,(.06,-.12,.026+k*.016),M('claro'),r2=.12,n=24,bev=0)
    for k,(x,c) in enumerate(((.36,'vermelho2'),(.56,'verde'))):
        with Peca(f'pote_{k+1}',frag=3,vel=((k-.5),-1.5,1.0),seed=5+k): cyl(.06,.17,(x,-.12,.104),M(c),n=20,bev=.012); cyl(.056,.03,(x,-.12,.2),M('madeira'),n=20)
def mesa_copa():
    with Peca('tampo',frag=7,vel=(0,-.3,.8),seed=4): cyl(.56,.04,(0,0,.73),M('madeira'),n=40,bev=.012)
    with Peca('coluna',vel=(.4,.2,.4)): cyl(.045,.66,(0,0,.38),M('claro'),n=18); cyl(.12,.03,(0,0,.695),M('claro'),n=20)
    with Peca('base','fixo'): cyl(.27,.035,(0,0,.018),M('claro'),n=30,bev=.01)
def cadeira_copa():
    with Peca('assento',frag=2,vel=(.3,-.6,.9),seed=2): box((.42,.4,.045),(0,0,.45),M('E3A93B'),bev=.02,seg=3)
    with Peca('encosto',frag=2,vel=(-.2,.9,.9),seed=3): box((.4,.035,.26),(0,.2,.76),M('E3A93B'),rot=(-.14,0,0),bev=.016,seg=3)
    for s in(-1,1):
        with Peca('pe_tras_'+('e' if s<0 else 'd'),vel=(s*.9,.7,.4)): box((.032,.032,.84),(s*.175,.185,.42),M('madeira'),rot=(-.07,0,0))
        with Peca('pe_frente_'+('e' if s<0 else 'd'),vel=(s*.9,-.8,.5)): box((.032,.032,.44),(s*.175,-.16,.22),M('madeira'))
def lixeira():
    with Peca('balde',frag=5,vel=(0,-.4,.6),seed=3): cyl(.115,.34,(0,0,.17),M('medio'),r2=.15,n=22,bev=.012); tor(.15,.01,(0,0,.34),M('claro'),n=24)
    with Peca('fundo','fixo',so_quebrado=True): cyl(.112,.02,(0,0,.011),M('medio'),n=20,bev=0)
    random.seed(6)
    for k in range(7):
        with Peca(f'bolinha_{k+1}',so_quebrado=k>2,vel=(random.uniform(-1.3,1.3),random.uniform(-1.5,.6),random.uniform(1,2))): bola(random.uniform(.035,.05),(random.uniform(-.06,.06),random.uniform(-.06,.06),.32+(k%3)*.02 if k<3 else .2+k*.02),M('papel'),(1,.85,.9),7,5)
# ------------------------------------------------------------ almoxarifado, servidor e gerador
def caixa_papelao():
    c='D0A468'
    with Peca('fundo','fixo'): box((.46,.38,.014),(0,0,.008),M(c),bev=0)
    for s in(-1,1):
        with Peca('lado_'+('e' if s<0 else 'd'),frag=2,vel=(s*1.3,-.2,.6),seed=3+s): box((.014,.38,.32),(s*.223,0,.175),M(c),bev=.004)
        with Peca('face_'+('f' if s<0 else 't'),frag=2,vel=(0,s*1.3,.6),seed=6+s): box((.434,.014,.32),(0,s*.183,.175),M(c),bev=.004)
        with Peca('aba_'+('e' if s<0 else 'd'),vel=(s*.8,-.3,1.6)): box((.228,.38,.012),(s*.115,0,.34),M(c),bev=.003)
    with Peca('fita',vel=(.2,-.8,1.8)): box((.05,.385,.004),(0,0,.349),M('E8D9B0'),bev=0); box((.05,.004,.09),(0,-.192,.305),M('E8D9B0'),bev=0); box((.1,.004,.07),(.13,-.192,.2),M('papel'),bev=0)
    papel(3,0,0,.15,.8,seed=9)
def estante():
    for s in(-1,1):
        with Peca('lateral_'+('e' if s<0 else 'd'),'fixo' if s<0 else 'caco',vel=(s*.7,-.3,.3)):
            for b in(-1,1): box((.035,.035,2.0),(s*.58,b*.2,1.0),M('medio'),bev=.006,seg=1)
            for z in(.35,.95,1.55): box((.02,.4,.03),(s*.58,0,z),M('medio'),bev=0)
    for k,z in enumerate((.18,.76,1.34,1.92)):
        with Peca(f'prateleira_{k+1}','fixo' if k==0 else 'caco',vel=((-1)**k*.3,-.6,.3)): box((1.18,.44,.03),(0,0,z),M('metal'),bev=.006,seg=1); box((1.18,.012,.05),(0,-.22,z-.004),M('medio'),bev=0)
    its=((-.34,.195,.36,.34,.3,'D0A468'),(.12,.195,.4,.34,.34,'C49454'),(-.3,.775,.46,.36,.36,'D0A468'),(.28,.775,.36,.32,.26,'azul'),(-.36,1.355,.3,.3,.24,'C49454'),(.05,1.355,.34,.32,.3,'D0A468'),(.4,1.355,.24,.3,.36,'vermelho2'))
    for k,(x,z,w,d,h,c) in enumerate(its):
        with Peca(f'caixa_{k+1}',frag=2,vel=((-1)**k*.5,-1.7,.7),seed=k+2): box((w,d,h),(x,-.02,z+h/2),M(c),bev=.01); box((.045,d+.004,.004),(x,-.02,z+h+.001),M('E8D9B0'),bev=0); box((.11,.004,.07),(x,-.02-d/2-.002,z+h*.45),M('papel'),bev=0)
    for k,(x,c) in enumerate(((-.3,'verde'),(-.08,'amarelo'),(.14,'3E7CA6'))):
        with Peca(f'lata_{k+1}',vel=((k-1)*.9,-1.5,1.0)): cyl(.085,.17,(x,-.02,2.022),M('metal'),n=20); cyl(.087,.1,(x,-.02,2.02),M(c),n=20,bev=0)
def rack():     # servidor comum, nao e ponto vital
    with Peca('corpo',frag=6,fica=.5,vel=(0,.3,.4),seed=3): box((.62,.78,1.86),(0,.02,.95),M('petroleo'),bev=.02)
    with Peca('porta',frag=4,vel=(-.3,-1.6,.5),seed=4):
        box((.56,.03,1.76),(0,-.385,.95),M('escuro'),bev=.01)
        for i in range(9): box((.46,.012,.1),(0,-.402,.24+i*.178),M('medio'),bev=.004,seg=1)
    with Peca('luzes',vel=(.4,-1.8,.8)):
        random.seed(8)
        for i in range(9):
            for k in range(4): cyl(.009,.012,(-.18+k*.034,-.411,.24+i*.178),L(random.choice(('6BE37A','6BE37A','5CC8FF','FFB03A')),3),rot=(rx,0,0),n=8,bev=0)
            box((.012,.012,.07),(.19,-.411,.24+i*.178),L('5CC8FF',3),bev=0)
    for k in range(3):
        with Peca(f'gaveta_{k+1}',so_quebrado=True,frag=1,vel=((k-1)*.6,-1.8,.8)): box((.48,.5,.09),(0,-.08,.6+k*.4),M('medio'),bev=.01); box((.2,.12,.012),(.1,-.1,.65+k*.4),M('5F9A55'),bev=0)
def tambor():
    with Peca('corpo',frag=6,fica=.25,vel=(0,-.4,.6),seed=4):
        cyl(.29,.86,(0,0,.44),M('3E7CA6'),n=30,bev=.018)
        for z in(.3,.58): tor(.29,.016,(0,0,z),M('3E7CA6'),n=30)
        box((.2,.02,.2),(0,-.285,.46),M('amarelo'),rot=(0,math.pi/4,0),bev=.004); box((.03,.02,.09),(0,-.298,.48),M('preto'),bev=.004); box((.03,.02,.03),(0,-.298,.405),M('preto'),bev=.004)
    with Peca('tampa',vel=(.3,-.5,1.8)): cyl(.27,.02,(0,0,.878),M('3E7CA6'),n=30,bev=0); cyl(.04,.02,(.12,.06,.895),M('metal'),n=14)
    with Peca('poca','fixo',so_quebrado=True): [cyl(r,.006,(x,y,.004+i*.0004),M('2A2320'),n=26,bev=0) for i,(x,y,r) in enumerate(((.05,-.25,.42),(.36,-.4,.22),(-.28,-.42,.2)))]
# ------------------------------------------------------------ portas (vao de 1,40 x 2,17, origem no chao e no meio)
def folha(x,s):
    box((.685,.05,2.15),(x,0,1.08),M('madeira'),bev=.012); box((.36,.062,.78),(x,0,1.55),M('petroleo2'),bev=.02); box((.29,.068,.71),(x,0,1.55),M('C7DDE6'),bev=.008); box((.5,.062,.16),(x,0,.17),M('metal'),bev=.008)
    for y in(-1,1): cyl(.013,.42,(s*.085,y*.07,1.08),M('metal'),n=14,bev=0); [box((.02,.05,.02),(s*.085,y*.045,1.08+z),M('metal'),bev=0) for z in(-.17,.17)]
def porta_madeira():
    for s in(-1,1):
        with Peca('folha_'+('e' if s<0 else 'd'),frag=6,vel=(s*.4,-1.4,.5),seed=4+s): folha(s*.3475,s)
def porta_folha():    # uma folha so, com a dobradica na origem
    with Peca('folha'):
        x=.3475; box((.685,.05,2.15),(x,0,1.08),M('madeira'),bev=.012); box((.36,.062,.5),(x,0,1.6),M('petroleo2'),bev=.02)
        for y in(-1,1): letra('SÓ COM',.075,(x,y*.033,1.68),M('claro'),rot=(rx,0,0 if y<0 else math.pi)); letra('CHAVE',.105,(x,y*.033,1.57),M('ouro'),rot=(rx,0,0 if y<0 else math.pi))
        box((.5,.062,.16),(x,0,.17),M('metal'),bev=.008); box((.09,.07,.18),(.6,0,1.05),M('latao'),bev=.012)
        for y in(-1,1): cyl(.022,.05,(.6,y*.055,1.1),M('latao'),rot=(rx,0,0),n=16); cyl(.03,.03,(.6,y*.085,1.1),M('latao'),rot=(rx,0,0),n=16); box((.012,.01,.035),(.6,y*.037,1.0),M('preto'),bev=0)
def porta_vidro():
    for s in(-1,1):
        n='e' if s<0 else 'd'; x=s*.3475
        with Peca('caixilho_'+n,vel=(s*.8,-.7,.3)):
            for a in(-1,1): box((.05,.05,2.15),(x+a*.317,0,1.08),M('metal'),bev=.008)
            for z in(.04,2.13): box((.685,.05,.08),(x,0,z),M('metal'),bev=.008)
        with Peca('vidro_'+n,frag=13,vel=(s*.3,-1.5,.6),seed=6+s): box((.6,.014,2.03),(x,0,1.08),M('vidro'),bev=0)
        with Peca('puxador_'+n,vel=(s*.4,-1.4,.7)):
            for y in(-1,1): cyl(.014,.6,(s*.09,y*.06,1.08),M('escuro'),n=14,bev=0); [box((.02,.045,.02),(s*.09,y*.04,1.08+z),M('escuro'),bev=0) for z in(-.24,.24)]
    with Peca('faixa_e',frag=2,vel=(-.4,-1.5,.8),seed=3): box((.6,.02,.17),(-.3475,0,1.5),M('5CC8FF'),bev=0); [letra('SERVIDOR',.1,(-.3475,y*.0115,1.495),M('petroleo'),rot=(rx,0,0 if y<0 else math.pi)) for y in(-1,1)]
    with Peca('faixa_d',frag=2,vel=(.4,-1.5,.8),seed=4): box((.6,.02,.17),(.3475,0,1.5),M('5CC8FF'),bev=0); [letra('SÓ T.I.',.1,(.3475,y*.0115,1.495),M('petroleo'),rot=(rx,0,0 if y<0 else math.pi)) for y in(-1,1)]
def grade():
    with Peca('quadro_cima',vel=(0,-.6,.6)): box((1.38,.05,.06),(0,0,2.12),M('escuro'),bev=.008)
    with Peca('quadro_baixo',vel=(0,-.7,.2)): box((1.38,.05,.06),(0,0,.05),M('escuro'),bev=.008)
    with Peca('quadro_meio',vel=(.2,-.9,.4)): box((1.38,.05,.06),(0,0,1.05),M('escuro'),bev=.008)
    for k in range(11):
        with Peca(f'barra_{k+1:02}',vel=((k-5)*.2,-1.0-.3*(k%3),.4)): cyl(.017,2.05,(-.665+k*.133,0,1.085),M('medio'),n=10,bev=0)
    with Peca('cadeado',vel=(.6,-1.6,.6)): box((.16,.09,.2),(.0,0,1.05),M('latao'),bev=.02); tor(.05,.013,(0,0,1.17),M('metal'),rot=(rx,0,0),n=18)
    with Peca('placa',frag=2,vel=(-.4,-1.5,.8),seed=4):
        box((.62,.02,.34),(0,-.04,1.6),M('amarelo'),bev=.012); [box((.07,.024,.42),(-.24+i*.16,-.04,1.47),M('preto'),rot=(0,.7,0),bev=0) for i in()]
        box((.56,.022,.045),(0,-.041,1.475),M('preto'),bev=0); letra('PERIGO',.15,(0,-.052,1.645),M('preto')); letra('ALTA TENSÃO',.062,(0,-.052,1.545),M('preto'))
def porta_aco():
    with Peca('chapa',frag=7,vel=(0,-.6,.3),seed=5):
        box((1.38,.14,2.14),(0,.02,1.08),M('medio'),bev=.02)
        for z in(.35,1.08,1.81): box((1.2,.03,.09),(0,-.055,z),M('metal'),bev=.012)
        for x in(-.6,.6):
            for z in(.14,.58,1.02,1.46,1.9): cyl(.028,.03,(x,-.055,z),M('metal'),rot=(rx,0,0),n=12,bev=.008)
    with Peca('volante',vel=(.5,-1.6,.9)): tor(.2,.024,(0,-.16,1.12),M('latao'),rot=(rx,0,0),n=30); cyl(.055,.1,(0,-.11,1.12),M('latao'),rot=(rx,0,0),n=20); [cyl(.013,.38,(0,-.16,1.12),M('latao'),rot=(0,a,0),n=10,bev=0) for a in(0,math.pi/3,2*math.pi/3)]
    with Peca('placa',vel=(-.5,-1.6,.8)): box((.56,.02,.2),(0,-.06,1.6),M('petroleo'),bev=.012); letra('COFRE',.15,(0,-.072,1.595),M('ouro'))
    for k,z in enumerate((.45,1.75)):
        with Peca(f'dobradica_{k+1}',vel=(-.7,-.8,.4)): cyl(.045,.26,(-.665,-.07,z),M('escuro'),n=16)
def elevador_folha():
    with Peca('folha'): box((.7,.045,2.2),(0,0,1.1),M('metal'),bev=.006); box((.5,.05,1.9),(0,0,1.1),M('BFC5CA'),bev=.012)
# ------------------------------------------------------------ alarme
def alarme():   # na parede, origem no centro da placa: luz vermelha em cima, corneta do alto-falante embaixo
    with Peca('alarme'):
        box((.3,.03,.5),(0,-.015,0),M('claro'),bev=.012,seg=3); [cyl(.012,.012,(x,-.034,z),M('metal'),rot=(rx,0,0),n=10,bev=0) for x in(-.125,.125) for z in(-.225,.225)]
        box((.2,.19,.03),(0,-.115,.055),M('escuro'),bev=.008); cyl(.088,.03,(0,-.12,.083),M('medio'),n=28,bev=.006)
        cyl(.072,.07,(0,-.12,.13),L('FF3B28',4),n=28,bev=0); bola(.072,(0,-.12,.165),L('FF3B28',4),(1,1,.85),28,14)
        cyl(.055,.13,(0,-.09,-.11),M('claro'),rot=(rx,0,0),r2=.125,n=32,bev=0); tor(.125,.012,(0,-.156,-.11),M('claro'),rot=(rx,0,0),n=32)
        cyl(.113,.006,(0,-.156,-.11),M('escuro'),rot=(rx,0,0),n=32,bev=0); bola(.045,(0,-.155,-.11),M('medio'),(1,.7,1),18,10)

# ------------------------------------------------------------ blindagem: caixa de vidro com moldura de aço que sobe do chão
def _blindagem(hx,y0,y1,h):   # origem no chão, no mesmo lugar do ponto vital; y0 é a frente
    e=.055; cy=(y0+y1)/2; ly=y1-y0; A,E=M('medio'),M('escuro')
    with Peca('blindagem'):
        for x in(-hx,hx):
            for y in(y0,y1): box((e,e,h),(x,y,h/2),A,bev=.01)
        for z in(h-e/2,h*.52):
            for y in(y0,y1): box((2*hx-e,e*.8,e if z>h*.6 else e*.6),(0,y,z),A,bev=.008)
            for x in(-hx,hx): box((e*.8,ly-e,e if z>h*.6 else e*.6),(x,cy,z),A,bev=.008)
        # base com listras de perigo
        for y,s in((y0,-1),(y1,1)):
            box((2*hx+.03,.07,.15),(0,y,.075),E,bev=.01); k=round(2*hx/.2); p=2*hx/k
            for i in range(k): box((p*.5,.006,.15*1.02),(-hx+p*(i+.5),y+s*.036,.075),M('amarelo'),rot=(0,.42,0),bev=0)
        for x,s in((-hx,-1),(hx,1)):
            box((.07,ly-.03,.15),(x,cy,.075),E,bev=.01); k=round(ly/.2); p=ly/k
            for i in range(k): box((.006,p*.5,.15*1.02),(x+s*.036,y0+p*(i+.5),.075),M('amarelo'),rot=(.42,0,0),bev=0)
        for y in(y0,y1): box((2*hx-e,.012,h-e-.14),(0,y,.14+(h-e-.14)/2),M('vidro'),bev=0)
        for x in(-hx,hx): box((.012,ly-e,h-e-.14),(x,cy,.14+(h-e-.14)/2),M('vidro'),bev=0)
        box((2*hx-e,ly-e,.012),(0,cy,h-e*.6),M('vidro'),bev=0)
        # cadeado na frente
        z=h*.52; cyl(.15,.03,(0,y0-.03,z),M('vermelho'),rot=(rx,0,0),n=36,bev=.006); cyl(.128,.008,(0,y0-.047,z),M('claro'),rot=(rx,0,0),n=36,bev=0)
        box((.125,.02,.095),(0,y0-.058,z-.03),M('vermelho'),bev=.008); tubo([(-.038,y0-.058,z+.015),(-.038,y0-.058,z+.06),(-.03,y0-.058,z+.085),(0,y0-.058,z+.095),(.03,y0-.058,z+.085),(.038,y0-.058,z+.06),(.038,y0-.058,z+.015)],.011,M('vermelho'))
        cyl(.014,.004,(0,y0-.07,z-.022),M('claro'),rot=(rx,0,0),n=14,bev=0); box((.01,.004,.032),(0,y0-.07,z-.045),M('claro'),bev=0)
def blindagem_servidor(): _blindagem(.62,-.74,.62,2.17)
def blindagem_gerador(): _blindagem(1.2,-.78,.56,1.72)
def blindagem_cofre(): _blindagem(.75,-.88,.62,1.86)
