from base import *
import base
rx=math.pi/2
def servidor():
    M=mat; led=lambda c:mat(c,4)
    with Peca('base','fixo'): box((.94,.94,.1),(0,0,.05),M('medio')); [cyl(.04,.03,(x*.4,y*.4,.015),M('preto')) for x in(-1,1) for y in(-1,1)]
    with Peca('coluna_tras','fixo'): [box((.06,.06,1.82),(x*.43,.43,1.01),M('escuro')) for x in(-1,1)]
    with Peca('coluna_esq','fixo'): box((.06,.06,1.82),(-.43,-.43,1.01),M('escuro')); box((.016,.012,1.5),(-.43,-.464,1.02),mat('5CC8FF',3),bev=.004)
    with Peca('coluna_dir',frag=2,vel=(.8,-1,.4)): box((.06,.06,1.82),(.43,-.43,1.01),M('escuro')); box((.016,.012,1.5),(.43,-.464,1.02),mat('5CC8FF',3),bev=.004)
    for s,n in((-1,'lateral_esq'),(1,'lateral_dir')):
        with Peca(n,frag=6,fica=(.62 if s<0 else .45),vel=(s*1.3,-.3,.6),seed=4+s): box((.035,.8,1.8),(s*.445,0,1.01),M('petroleo'),bev=.012); [box((.012,.5,.022),(s*.466,0,1.5+i*.07),M('escuro'),bev=0) for i in range(4)]
    with Peca('fundo',frag=5,fica=1.0,vel=(0,.3,.2),seed=3): box((.8,.03,1.8),(0,.445,1.01),M('petroleo'))
    with Peca('tampa',frag=3,vel=(-.3,-.9,1.2),seed=5): box((.94,.94,.07),(0,0,1.955),M('petroleo2'),bev=.02); [cyl(.13,.02,(x*.2,.1,1.995),M('escuro'),n=24) for x in(-1,1)]; [box((.24,.016,.014),(x*.2,.1,2.008),M('metal'),rot=(0,0,a),bev=0) for x in(-1,1) for a in(0,1.05,2.09)]
    ys=-.42
    for i in range(8):
        z=.21+i*.2; fixo=i<3; fr=1 if fixo else(3 if i in(4,6) else 1)
        with Peca(f'modulo_{i+1}','fixo' if fixo else 'caco',frag=fr,vel=((-1)**i*.5,-2.0-.35*(i%3),.5),seed=i+2):
            box((.76,.5,.165),(0,-.16,z),M('medio')); [box((.5,.022,.006),(0,-.3+q*.07,z+.083),M('escuro'),bev=0) for q in range(5)]; box((.2,.1,.006),(.22,.02,z+.083),M('claro'),bev=0); box((.79,.035,.178),(0,ys,z),M('claro' if i%3!=1 else 'metal'),bev=.012)
            for s in(-1,1): box((.022,.03,.11),(s*.355,ys-.028,z),M('escuro'),bev=.006)
            f=ys-.019
            if i%3==1:
                for k in range(4): box((.13,.012,.12),(-.24+k*.145,f,z),M('escuro'),bev=.006); box((.05,.008,.014),(-.24+k*.145,f-.007,z-.035),M('metal'),bev=0)
            else:
                for k in range(5): box((.34,.008,.012),(-.12,f,z-.05+k*.025),M('escuro'),bev=0)
                box((.12,.008,.06),(.15,f,z+.012),mat('9BE0B0',1.2) if i%2 else M('escuro'),bev=0)
            for k,c in enumerate(('6BE37A','6BE37A','FFB03A' if i%2 else '6BE37A')): cyl(.011,.012,(.25+k*.032,f,z+.045),led(c),rot=(rx,0,0),n=10,bev=0)
    with Peca('switch',vel=(.4,-1.6,1.0)):
        box((.79,.3,.1),(0,-.29,1.83),M('petroleo2'),bev=.012); [box((.04,.01,.035),(-.3+k*.066,ys-.022,1.83),M('preto'),bev=0) for k in range(9)]
    for k,(c,x0,z1,x1) in enumerate((('vermelho',-.3,1.05,-.33),('amarelo',-.4,.85,-.36),('azul',.1,1.25,.34),('verde',.23,.65,.36))):
        with Peca(f'cabo_{k+1}','fixo' if k==1 else 'caco',vel=(.3*(-1)**k,-1.2,.2)):
            tubo([(x0,-.44,1.83),(x0,-.56,1.8),(x0+(x1-x0)*.4,-.57,1.62),(x1,-.55,(z1+1.7)/2),(x1,-.56,z1+.1),(x1*.96,-.5,z1),(x1*.94,-.43,z1)],.011,M(c))
    with Peca('aviso',vel=(-.3,-.8,.9)): box((.34,.004,.2),(-.06,-.449,1.41),M('papel'),rot=(0,.07,0),bev=0); texto('NÃO',.085,(-.06,-.4525,1.45),M('vermelho'),(rx,.07,0)); texto('DESLIGAR',.06,(-.065,-.4525,1.37),M('vermelho'),(rx,.07,0))
def gerador():
    M=mat; ry=(0,rx,0)
    with Peca('chassi','fixo'):
        for y in(-1,1): box((2.1,.1,.12),(0,y*.36,.08),M('escuro'),bev=.015)
        for x in(-.85,0,.85): box((.1,.72,.08),(x,0,.08),M('escuro'))
    with Peca('tanque','fixo'):
        box((1.8,.74,.24),(0,0,.26),M('petroleo'),bev=.04,seg=3); cyl(.05,.05,(-.75,-.28,.4),M('vermelho'))
        for i in range(9): box((.07,.006,.16),(-.72+i*.18,-.371,.26),M('amarelo' if i%2==0 else 'escuro'),rot=(0,.5,0),bev=0)
    with Peca('motor',frag=8,fica=.74,vel=(-.3,-.9,1.1),seed=6):
        box((.78,.52,.52),(-.17,0,.65),M('amarelo'),bev=.035,seg=3); box((.7,.36,.12),(-.17,0,.96),M('escuro'),bev=.025)
        for i in range(4): cyl(.055,.06,(-.42+i*.167,0,1.04),M('metal'),n=16)
        for i in range(5): box((.045,.03,.34),(-.45+i*.14,-.268,.65),M('laranja'),bev=.01)
        cyl(.11,.05,(-.17,-.29,.6),M('escuro'),rot=(rx,0,0)); cyl(.05,.07,(-.17,-.3,.6),M('metal'),rot=(rx,0,0))
    with Peca('alternador',frag=6,fica=.5,vel=(1.2,-.7,.8),seed=8):
        cyl(.3,.6,(.53,0,.7),M('laranja'),rot=ry,n=28,bev=.03)
        for i in range(4): tor(.3,.016,(.34+i*.125,0,.7),M('escuro'),rot=ry,n=28)
        cyl(.2,.08,(.86,0,.7),M('escuro'),rot=ry,n=24); [box((.012,.03,.32),(.905,0,.7),M('metal'),rot=(a,0,0),bev=0) for a in(0,1.05,2.09)]
    with Peca('radiador',frag=5,fica=.45,vel=(-1.5,-.5,.6),seed=2):
        box((.16,.78,.82),(-.76,0,.8),M('amarelo'),bev=.03,seg=3); box((.03,.62,.62),(-.845,0,.8),M('preto'),bev=0)
        for i in range(8): box((.03,.62,.022),(-.86,0,.54+i*.075),M('metal'),rot=(0,.35,0),bev=0)
        cyl(.05,.05,(-.76,.2,1.23),M('metal'),n=16)
    with Peca('escapamento',frag=3,vel=(.2,.2,1.8),seed=5):
        tubo([(-.3,.12,1.0),(-.3,.12,1.15),(-.28,.12,1.26),(-.12,.12,1.28),(0,.12,1.28)],.035,M('metal')); cyl(.09,.42,(.18,.12,1.28),M('metal'),rot=ry,n=20,bev=.03); tubo([(.38,.12,1.28),(.47,.12,1.28),(.52,.12,1.34),(.52,.12,1.55)],.032,M('metal'))
    with Peca('painel',vel=(.6,-1.7,1.0)):
        box((.05,.05,.35),(.62,-.36,.55),M('escuro')); box((.46,.16,.4),(.62,-.42,.98),M('petroleo2'),bev=.03,seg=3); box((.4,.01,.34),(.62,-.502,.98),M('escuro'),bev=0)
        for i in range(2):
            x=.53+i*.17; cyl(.062,.02,(x,-.51,1.06),M('claro'),rot=(rx,0,0),n=24,bev=0); box((.008,.006,.05),(x+.012,-.523,1.075),M('vermelho'),rot=(0,.5-i*.9,0),bev=0)
        cyl(.034,.04,(.5,-.52,.9),mat('E0452F',.6),rot=(rx,0,0),n=18); [cyl(.016,.02,(.6+k*.06,-.513,.92),mat(c,4),rot=(rx,0,0),n=10,bev=0) for k,c in enumerate(('6BE37A','FFB03A','6BE37A'))]; box((.17,.01,.03),(.66,-.508,.865),M('claro'),bev=0)
    with Peca('bateria',vel=(-.4,-1.6,.5)):
        box((.3,.2,.2),(-.35,-.52,.12),M('escuro'),bev=.015); box((.3,.2,.04),(-.35,-.52,.235),M('vermelho'),bev=.01); [cyl(.02,.04,(-.35+s*.09,-.52,.27),M('metal'),n=12) for s in(-1,1)]
    with Peca('cabo_bateria','fixo'): tubo([(-.26,-.52,.28),(-.24,-.52,.42),(-.18,-.45,.46),(-.1,-.34,.5),(-.1,-.24,.55)],.013,M('vermelho')); tubo([(-.44,-.52,.28),(-.46,-.52,.4),(-.5,-.42,.45),(-.48,-.3,.52),(-.48,-.24,.56)],.013,M('preto'))
def cofre():
    M=mat; W,D,H,t=1.2,.95,1.6,.11; z0=.08
    with Peca('fundo_base','fixo'):
        box((W,D,t),(0,0,z0+t/2),M('petroleo'),bev=.025); box((W-2*t,t,H-2*t),(0,D/2-t/2,z0+H/2),M('petroleo'),bev=0); [cyl(.07,.08,(x*.48,y*.36,.04),M('escuro')) for x in(-1,1) for y in(-1,1)]
        box((W-2*t,D-t-.18,.03),(0,.04,z0+.62),M('metal'),bev=0)
    for s,n in((-1,'lateral_esq'),(1,'lateral_dir')):
        with Peca(n,frag=7,fica=(1.3 if s<0 else .8),vel=(s*1.0,-.3,.7),seed=7+s): box((t,D,H-t),(s*(W/2-t/2),0,z0+t+(H-t)/2),M('petroleo'),bev=.025)
    with Peca('tampa',frag=5,vel=(.5,-.2,1.3),seed=9): box((W-.01,D-.01,t),(0,0,z0+H-t/2+.012),M('petroleo'),bev=.03)
    dz=z0+H/2; fy=-D/2
    with Peca('porta',vel=(-1.1,-2.2,.5)):
        box((W-2*t+.06,.15,H-2*t+.06),(0,fy-.03,dz),M('petroleo2'),bev=.03,seg=3); box((W-2*t-.12,.03,H-2*t-.12),(0,fy-.115,dz),M('petroleo'),bev=.012)
        for z in(-.42,.42): cyl(.042,.24,(-W/2+t-.03,fy-.09,dz+z),M('latao'),n=18)
        for x in(-1,1):
            for z in(-1,1): cyl(.032,.03,(x*.37,fy-.13,dz+z*.57),M('latao'),rot=(rx,0,0),n=16)
        cyl(.095,.05,(0,fy-.14,dz+.3),M('claro'),rot=(rx,0,0),n=28); cyl(.045,.05,(0,fy-.175,dz+.3),M('escuro'),rot=(rx,0,0),n=20); [box((.007,.006,.022),(.077*math.sin(a),fy-.167,dz+.3+.077*math.cos(a)),M('escuro'),rot=(0,a,0),bev=0) for a in[k*math.tau/12 for k in range(12)]]
        cyl(.05,.12,(0,fy-.17,dz-.1),M('latao'),rot=(rx,0,0),n=20)
    with Peca('volante',vel=(1.2,-2.3,1.2)):
        tor(.2,.022,(0,fy-.225,dz-.1),M('latao'),rot=(rx,0,0),n=32); cyl(.055,.045,(0,fy-.225,dz-.1),M('latao'),rot=(rx,0,0),n=20)
        for k in range(5): a=k*math.tau/5; box((.03,.026,.19),(.1*math.sin(a),fy-.225,dz-.1+.1*math.cos(a)),M('latao'),rot=(0,a,0),bev=.008); 
    random.seed(12); n=0
    for z,qtd in((z0+t,5),(z0+.636,4)):
        for c in range(4):
            for k in range(qtd if c!=2 else 2):
                n+=1; fix=z<.5 and k<3 and c in(0,1)
                with Peca(f'dinheiro_{n:02}','fixo' if fix else 'caco',so_quebrado=True,vel=(random.uniform(-.7,.7),random.uniform(-2.6,-1.1),random.uniform(.1,.9))):
                    x,y,zz=-.33+c*.22,-.08+random.uniform(-.03,.03),z+.035+k*.072; box((.19,.34,.066),(x,y,zz),M('dinheiro'),bev=.006,seg=1); box((.194,.07,.07),(x,y,zz),M('papel'),bev=0)
    for k in range(7):
        with Peca(f'ouro_{k+1}',so_quebrado=True,vel=(random.uniform(-.4,.9),random.uniform(-1.9,-.9),.2)): 
            bpy.ops.mesh.primitive_cone_add(vertices=4,radius1=.075,radius2=.055,depth=.055,location=(0,0,0),rotation=(0,0,math.pi/4)); o=bpy.context.object; bpy.ops.object.transform_apply(); o.scale=(1,2.0,1); o.location=(.3-.13*(k%3)*.95,.18,z0+t+.03+.06*(k//3)) ; add(o,M('ouro'),.006)
    with Peca('pasta_aumentos',so_quebrado=True,vel=(.55,-2.5,1.6)):
        box((.36,.02,.26),(.08,-.2,1.12),M('pasta'),bev=.004); box((.12,.02,.04),(-.03,-.2,1.265),M('pasta'),bev=.004); box((.3,.006,.2),(.08,-.213,1.115),M('papel'),bev=0); texto('AUMENTOS',.05,(.08,-.2175,1.155),M('escuro')); texto('NEGADOS',.056,(.08,-.2175,1.085),M('vermelho'),(rx,-.12,0))
