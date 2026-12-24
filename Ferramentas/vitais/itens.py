from base import *
import base
rx=math.pi/2; M=mat
def papel(n,cx,cy,cz,vel=1.0,seed=1):
    random.seed(seed)
    for i in range(n):
        with Peca(f'papel_{i+1:02}',so_quebrado=True,vel=(random.uniform(-1,1)*vel,random.uniform(-1.8,.4)*vel,random.uniform(.6,1.8))): box((.21,.297,.005),(cx+random.uniform(-.05,.05),cy+random.uniform(-.05,.05),cz+i*.02),M('papel'),rot=(0,0,random.uniform(-.3,.3)),bev=0)
def caixa(n,x,y,z,w,d,h,c,seed):
    t=.024
    with Peca(n+'_base','fixo'): box((w,d,t),(x,y,z+t/2),M(c),bev=.006)
    for s in(-1,1):
        with Peca(n+('_lado1' if s<0 else '_lado2'),frag=3,fica=z+.17 if s<0 else None,vel=(s*1.1,-.2,.5),seed=seed+s): box((t,d,h-t),(x+s*(w/2-t/2),y,z+t+(h-t)/2),M(c),bev=.008)
    with Peca(n+'_fundo',frag=2,vel=(0,.7,.4),seed=seed): box((w-2*t,t,h-2*t),(x,y+d/2-t/2,z+h/2),M(c),bev=0)
    with Peca(n+'_topo',vel=(.2,-.4,1.0)): box((w,d,t),(x,y,z+h-t/2),M(c),bev=.008)
def mesa():
    with Peca('tampo',frag=6,vel=(0,-.5,.7),seed=3): box((1.6,.8,.045),(0,0,.7275),M('madeira'),bev=.014)
    for s,t in((-1,'fixo'),(1,'caco')):
        with Peca('pe_'+('esq' if s<0 else 'dir'),t,vel=(.9*s,-.3,.3)):
            for y in(-.33,.33): box((.05,.05,.7),(s*.73,y,.355),M('medio'))
            box((.05,.7,.05),(s*.73,0,.03),M('medio')); box((.05,.7,.04),(s*.73,0,.685),M('medio'))
    with Peca('painel',frag=3,vel=(0,.6,.2),seed=2): box((1.4,.022,.34),(0,.3,.5),M('azul'))
    caixa('gav',.44,0,.04,.42,.6,.52,'claro',4)
    for i in range(2):
        with Peca(f'gaveta_{i+1}',vel=(.2-.5*i,-1.7,.5)): box((.4,.05,.235),(.44,-.31,.175+i*.25),M('claro'),bev=.012); box((.15,.022,.02),(.44,-.345,.235+i*.25),M('metal'),bev=.006)
    papel(5,.44,-.1,.35,seed=3)
def escrivaninha():
    with Peca('tampo',frag=6,vel=(0,-.6,.8),seed=6): box((1.4,.7,.05),(0,0,.735),M('madeira'),bev=.016)
    with Peca('fundo',frag=3,vel=(0,.3,.2),seed=5): box((.5,.03,.42),(0,.3,.5),M('madeira'))
    for s in(-1,1):
        caixa('corpo_'+('e' if s<0 else 'd'),s*.47,0,.01,.42,.64,.7,'madeira',8+s)
        for i in range(3):
            with Peca(f'gaveta_{"e" if s<0 else "d"}{i+1}','fixo' if(s<0 and i==0) else 'caco',vel=(s*.3+(i-1)*.3,-1.7-.2*i,.5)): box((.38,.05,.2),(s*.47,-.325,.13+i*.222),M('claro'),bev=.012); cyl(.02,.03,(s*.47,-.36,.14+i*.222),M('latao'),rot=(rx,0,0),n=14)
    with Peca('gaveta_centro',vel=(0,-2,.6)): box((.5,.4,.09),(0,-.13,.66),M('madeira')); box((.13,.02,.02),(0,-.34,.66),M('latao'),bev=.005)
    papel(9,0,-.15,.5,1.1,seed=8)
def tela(cx,f,cz,w,h,tv=False):
    e=lambda c:mat(c,.75)
    def px(x,z,a,b,c): box((a,.003,b),(cx+x,f-.003,cz+z),e(c),bev=0)
    if not tv:
        px(0,h/2-.022,w,.044,'2F7D5B')
        for i in range(5): px(-.15,h/2-.075-i*.043,.19,.014,'9FB3BF' if i%2 else 'C5D2DA')
        for i,v in enumerate((.17,.13,.09,.045)): px(.05+i*.052,-h/2+.03+v/2,.036,v,'E0452F' if i==3 else '3E7CA6')
def computador():
    with Peca('suporte',vel=(.1,.2,.3)): cyl(.13,.016,(0,.13,.009),M('escuro'),n=24); box((.05,.03,.2),(0,.15,.11),M('escuro'))
    with Peca('monitor',frag=4,vel=(-.2,-.9,.8),seed=5): box((.6,.03,.37),(0,.12,.31),M('escuro'),bev=.01)
    with Peca('tela',frag=8,vel=(.1,-1.6,.9),seed=9): box((.565,.008,.335),(0,.102,.31),mat('E9F1F5',.75),bev=0); tela(0,.098,.31,.565,.335)
    with Peca('teclado',frag=3,vel=(.2,-1.2,1.0),seed=3):
        box((.44,.15,.02),(-.02,-.17,.012),M('escuro'),bev=.007)
        for i in range(4):
            for j in range(12): box((.028,.026,.009),(-.02-.198+.036*j,-.224+i*.0355,.025),M('medio'),bev=.002,seg=1)
    with Peca('mouse',vel=(.9,-.9,.7)):
        bpy.ops.mesh.primitive_uv_sphere_add(segments=16,ring_count=8,radius=1,location=(.3,-.17,.014)); o=bpy.context.object; o.scale=(.032,.055,.024); add(o,M('escuro'),0)
    random.seed(4)
    for k in range(9):
        with Peca(f'tecla_{k+1}',so_quebrado=True,vel=(random.uniform(-1.4,1.4),random.uniform(-1.6,.2),random.uniform(1,2))): box((.03,.028,.012),(-.2+k*.045,-.17,.05),M('claro' if k%3 else 'vermelho'),bev=.003,seg=1)
def telefone():
    t=.16
    with Peca('base',frag=3,vel=(.3,-.7,.8),seed=4):
        box((.21,.22,.05),(0,0,.04),M('medio'),rot=(t,0,0),bev=.014,seg=3); box((.09,.055,.006),(.038,.062,.075),mat('A9C8B0',.4),rot=(t,0,0),bev=0)
        for i in range(3):
            for j in range(4): box((.022,.018,.009),(.01+.028*i,.012-.026*j,.0665-.0042*j),M('claro'),rot=(t,0,0),bev=.002,seg=1)
    with Peca('gancho',vel=(-1.3,-1.0,1.5)): box((.048,.22,.028),(-.07,0,.093),M('escuro'),rot=(t,0,0),bev=.012,seg=3); box((.058,.058,.042),(-.07,.08,.093),M('escuro'),rot=(t,0,0),bev=.014,seg=3); box((.058,.058,.042),(-.07,-.08,.067),M('escuro'),rot=(t,0,0),bev=.014,seg=3)
    with Peca('fio',vel=(-.6,-.8,.8)): tubo([(-.075+.01*math.cos(q*1.25),-.115-.0016*q,.05-.03*min(1,q/22)+.01*math.sin(q*1.25)) for q in range(0,60)],.0028,M('escuro'),res=2)
def tv():
    with Peca('suporte','fixo'): box((.3,.04,.3),(0,-.02,0),M('medio')); box((.08,.04,.08),(0,-.05,0),M('metal'))
    with Peca('corpo',frag=7,vel=(0,-.8,.2),seed=11): box((1.5,.06,.86),(0,-.09,0),M('escuro'),bev=.014)
    with Peca('tela',frag=11,vel=(0,-1.6,.4),seed=13):
        f=-.121; box((1.44,.008,.8),(0,f,0),mat('17324A',.7),bev=0); e=lambda c:mat(c,1.0)
        for i,v in enumerate((.1,.16,.21,.3,.42)): box((.12,.004,v),(-.42+i*.21,f-.006,-.3+v/2),e('F0BE3C' if i==4 else '4FA3C9'),bev=0)
        box((1.2,.004,.01),(0,f-.006,-.305),e('CFE3EE'),bev=0); texto('LUCRO RECORDE!',.135,(0,f-.007,.27),e('FFFFFF'))
def cadeira():
    with Peca('assento',frag=2,vel=(.4,-.7,.8),seed=2): box((.5,.48,.08),(0,0,.48),M('azul'),bev=.034,seg=3); box((.3,.3,.04),(0,0,.425),M('escuro'))
    with Peca('encosto',frag=2,vel=(-.4,.9,.9),seed=3): box((.47,.08,.54),(0,.25,.86),M('azul'),rot=(-.12,0,0),bev=.034,seg=3)
    with Peca('haste',vel=(.2,.8,.5)): box((.07,.03,.34),(0,.29,.6),M('escuro'),rot=(-.1,0,0))
    for s in(-1,1):
        with Peca('braco_'+('e' if s<0 else 'd'),vel=(s*1.3,-.2,.8)): box((.05,.27,.034),(s*.29,.02,.69),M('escuro'),bev=.013); box((.03,.04,.23),(s*.29,.06,.575),M('escuro'))
    with Peca('base',vel=(.3,-.3,.2)):
        cyl(.028,.34,(0,0,.27),M('metal'),n=16)
        for i in range(5): a=i*math.tau/5+.3; box((.3,.046,.032),(.15*math.cos(a),.15*math.sin(a),.1),M('escuro'),rot=(0,.08,a)); cyl(.034,.046,(.29*math.cos(a),.29*math.sin(a),.034),M('escuro'),rot=(rx,0,a+rx),n=14)
def planta():
    with Peca('vaso',frag=6,fica=.1,vel=(0,-.5,.4),seed=2): cyl(.12,.3,(0,0,.15),M('amarelo'),r2=.17,n=24,bev=.02)
    with Peca('terra',so_quebrado=True,frag=4,vel=(.2,-.4,.3),seed=3): cyl(.11,.2,(0,0,.17),M('3B2A1E'),r2=.14,n=14)
    with Peca('terra_topo'): cyl(.15,.02,(0,0,.285),M('3B2A1E'),n=20,bev=0)
    random.seed(3)
    for i in range(14):
        a=i*2.399; el=.35+.95*((i*.618)%1); Lh=random.uniform(.5,.78); wd=.075; seg=6; v=[];fc=[]
        for s in range(seg+1):
            t=s/seg; w=wd*math.sin(math.pi*min(1,.08+t*.92))**.75*(1 if t<1 else 0); an=el+.8*t*t; x=Lh*t*math.cos(rx-an*.75); z=Lh*t*math.sin(rx-an*.75); v+=[(x,-w,z+.25*w),(x,0,z),(x,w,z+.25*w)]
            if s: b=(s-1)*3; fc+=[(b,b+1,b+4,b+3),(b+1,b+2,b+5,b+4)]
        with Peca(f'folha_{i+1:02}',vel=(math.cos(a)*.6,math.sin(a)*.6-.2,.5)):
            me=bpy.data.meshes.new('f'); me.from_pydata(v,[],fc); o=bpy.data.objects.new('f',me); bpy.context.scene.collection.objects.link(o); o.location=(0,0,.28); o.rotation_euler=(0,0,a); sd=o.modifiers.new('s','SOLIDIFY'); sd.thickness=.006; add(o,M('verde'),0)
def extintor():   # origem no centro do cilindro
    with Peca('extintor'):
        cyl(.075,.38,(0,0,0),M('vermelho'),n=28,bev=.03); cyl(.075,.06,(0,0,.215),M('vermelho'),r2=.028,n=28,bev=0); cyl(.024,.06,(0,0,.262),M('metal'),n=16); box((.034,.14,.02),(0,-.035,.3),M('escuro'),rot=(.25,0,0)); box((.03,.12,.016),(0,-.03,.265),M('escuro'))
        box((.1,.006,.14),(0,-.074,0),M('claro'),bev=0); box((.06,.008,.05),(0,-.076,.02),M('amarelo'),bev=0); tubo([(.02,-.02,.262),(.12,-.03,.24),(.13,-.03,.02),(.1,-.03,-.1)],.012,M('escuro')); cyl(.022,.09,(.098,-.03,-.14),M('escuro'),r2=.013,n=14)
def marreta():    # origem na pegada
    with Peca('marreta'):
        cyl(.019,.86,(0,0,.25),M('madeira'),n=16); cyl(.023,.2,(0,0,-.08),M('vermelho'),n=16); box((.27,.115,.12),(0,0,.7),M('medio'),bev=.018,seg=3); [box((.03,.125,.13),(s*.125,0,.7),M('metal'),bev=.012) for s in(-1,1)]; box((.07,.12,.125),(0,0,.7),M('amarelo'),bev=.006)
def chave():
    with Peca('chave'):
        tor(.032,.008,(0,0,.11),M('latao'),rot=(rx,0,0),n=22); cyl(.0065,.1,(0,0,.03),M('latao'),n=12,bev=0); box((.026,.007,.012),(.015,0,-.008),M('latao'),bev=.002); box((.019,.007,.012),(.011,0,.012),M('latao'),bev=.002)
        tor(.017,.0025,(0,.0,.152),M('metal'),n=16); box((.075,.006,.12),(.03,.002,.225),M('vermelho'),rot=(0,.25,0),bev=.004); texto('ALMOX.',.017,(.03,-.0025,.22),M('claro'),(rx,.25,0))
def relogio():
    q=(rx,0,0)
    with Peca('relogio'):
        cyl(.18,.04,(0,-.02,0),M('escuro'),rot=q,n=32); cyl(.158,.01,(0,-.04,0),M('claro'),rot=q,n=32,bev=0); [box((.009,.004,.024),(.13*math.sin(a),-.047,.13*math.cos(a)),M('escuro'),rot=(0,a,0),bev=0) for a in[i*math.tau/12 for i in range(12)]]
        for a,l,w,c in((.9,.075,.014,'escuro'),(-.35,.115,.01,'vermelho')): box((w,.004,l),(l/2*math.sin(a),-.05,l/2*math.cos(a)),M(c),rot=(0,a,0),bev=0)
def caneca():
    with Peca('caneca'): cyl(.04,.095,(0,0,.0475),M('laranja'),n=22); cyl(.034,.003,(0,0,.0965),M('3A2114'),n=20,bev=0); tor(.026,.0065,(-.045,0,.05),M('laranja'),rot=(rx,0,0),n=18)
def papeis():
    with Peca('papeis'): [box((.21,.297,.007),(0,0,.0035+i*.007),M('papel'),rot=(0,0,(-.12,.05,-.03,.1,-.06)[i]),bev=0) for i in range(5)]
