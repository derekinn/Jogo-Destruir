# a pistola prateada do chefe, em partes que se mexem, e o que vem com ela: placa da parede, caixa de balas, capsula, clarao do tiro e furo na parede
from base import *
import base
C.update(vermelho2='B8492F',prata='AEB6C0',prata_claro='D5DBE2',prata_fio='F7FAFC',prata_escuro='727B87',corpo='8E97A3',corpo_claro='AEB7C1',corpo_fio='D3DAE1',corpo_escuro='5D6570',borracha='23262C',borracha2='34383F')
from maos import punho
M=mat; rx=math.pi/2
NOGUEIRA='5A3420'
# cano para -Y (frente), origem na pegada: onde a mao fecha. A direita do jogador e -X
Z=.074   # altura do centro do cano
def solido(v,f):
    me=bpy.data.meshes.new('p'); me.from_pydata(v,[],f); b=bmesh.new(); b.from_mesh(me); bmesh.ops.recalc_face_normals(b,faces=b.faces); b.to_mesh(me); b.free()
    o=bpy.data.objects.new('p',me); bpy.context.scene.collection.objects.link(o); return o
def estica(perfil,a,b,ponto):
    n=len(perfil); return solido([ponto(p,t) for t in(a,b) for p in perfil],[tuple(range(n)),tuple(range(n,2*n))]+[(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)])
def prisma(perfil,y0,y1): return estica(perfil,y0,y1,lambda p,t:(p[0],t,p[1]))          # perfil (x,z) visto de frente
def chapa(perfil,meia,x=0): return estica(perfil,x-meia,x+meia,lambda p,t:(t,p[0],Z+p[1]))   # perfil (y,z) visto de lado, z contado do cano
def curva(pts,r=.004,n=4):      # arredonda os cantos de um perfil
    o=[]
    for k,(a,b,c) in enumerate(zip(pts[-1:]+pts[:-1],pts,pts[1:]+pts[:1])):
        a,b,c=(Vector((*p,0)) for p in(a,b,c)); u=(a-b); v=(c-b); d=min(r,u.length*.45,v.length*.45); p=b+u.normalized()*d; q=b+v.normalized()*d
        o+=[tuple((p.lerp(b,t).lerp(b.lerp(q,t),t))[:2]) for t in [i/n for i in range(n+1)]]
    return o
def bloco(s,l,rot=(0,0,0)): bpy.ops.mesh.primitive_cube_add(size=1,location=l,rotation=rot); o=bpy.context.object; o.scale=s; return o
def rolo(r,h,l,rot=(rx,0,0),n=28): bpy.ops.mesh.primitive_cylinder_add(vertices=n,radius=r,depth=h,location=l,rotation=rot); return bpy.context.object
# metal: corta, chanfra as quinas e da um tom para cada lado. O chanfro fica com o tom mais claro, como fio de aco polido
def metal(o,tom='prata',bev=.0014,cortes=(),seg=2):
    for c in cortes: m=o.modifiers.new('c','BOOLEAN'); m.operation='DIFFERENCE'; m.object=c; m.solver='EXACT'
    bpy.context.view_layer.update(); n=baked(o); [bpy.data.objects.remove(c) for c in cortes]
    n.data.materials.clear(); [n.data.materials.append(M(tom+t)) for t in('','_claro','_escuro','_fio')]
    for p in n.data.polygons: p.material_index=0
    m=n.modifiers.new('b','BEVEL'); m.width=bev; m.segments=seg; m.limit_method='ANGLE'; m.angle_limit=.6; m.material=3; m.use_clamp_overlap=True
    bpy.context.view_layer.update(); n=baked(n)
    for p in n.data.polygons:
        p.use_smooth=True
        if p.material_index!=3: p.material_index=1 if p.normal.z>.3 else 2 if p.normal.z<-.3 else 0
    base.cur.parts.append(n); return n
def liso(o,m,bev=.001,seg=2): return add(o,M(m),bev,seg)
def perfil(b,meia,ombro,topo,alto): return [(-meia,b),(meia,b),(meia,ombro),(topo,alto),(-topo,alto),(-meia,ombro)]   # caixa com o alto em rampa
CABO=[(-.007,-.043),(-.001,-.060),(.003,-.078),(.011,-.108),(.018,-.140),(.061,-.151),(.057,-.118),(.049,-.086),(.043,-.062),(.050,-.043)]
def armacao():      # cano fixo, corpo, guarda-mato e cabo: tudo o que nao se mexe
    with Peca('armacao'):
        trilho=[bloco((.03,.0042,.006),(0,-.222+.0112*k,Z+.0305)) for k in range(9)]
        metal(prisma(perfil(Z-.0165,.0148,Z+.0065,.0068,Z+.0265),-.248,-.094),cortes=[rolo(.0082,.06,(0,-.25,Z))],bev=.0018)                        # cano em rampa, com o furo
        rolo_=rolo(.0081,.002,(0,-.222,Z)); liso(rolo_,'preto',0); metal(prisma([(-.0062,Z+.0255),(.0062,Z+.0255),(.005,Z+.0305),(-.005,Z+.0305)],-.24,-.1),'corpo',.0006,trilho,1)   # trilho dentado
        liso(chapa([(-.2415,.030),(-.2245,.030),(-.2275,.0385),(-.2335,.0385)],.0022),'preto',.0006); liso(rolo(.0013,.001,(0,-.2245,Z+.0355),(rx,0,0),12),'FF7A3C',0)     # massa de mira
        metal(chapa(curva([(-.226,-.0165),(-.226,-.030),(-.215,-.0385),(-.098,-.0385),(-.096,-.046),(.046,-.046),(.066,-.050),(.071,-.043),(.056,-.031),(.044,-.026),(.044,-.0165)],.005),.0150),'corpo',.0022)   # corpo, com a cauda por cima da mao
        metal(chapa(curva([(-.103,-.040),(-.0985,-.082),(-.108,-.0935),(-.101,-.1035),(-.012,-.1035),(.012,-.09),(.012,-.040)],.006),.0082),'corpo',.0018,
              [chapa(curva([(-.0905,-.046),(-.028,-.046),(-.008,-.056),(-.004,-.088),(-.012,-.0955),(-.084,-.0955),(-.090,-.088)],.008),.03)])      # guarda-mato quadrado, com o bico na frente
        for s in(-1,1): metal(chapa(curva([(-.205,-.021),(-.105,-.021),(-.11,-.0335),(-.2,-.0335)],.003),.0006,s*.0152),'corpo',.0004,seg=1)       # rebaixo lateral
        liso(chapa(curva([(-.049,-.040),(-.040,-.040),(-.043,-.056),(-.050,-.069),(-.060,-.078),(-.0635,-.0755),(-.056,-.064),(-.0515,-.052)],.003),.0042),'borracha',.0012,3)     # gatilho curvo
        liso(chapa(curva(CABO,.008,5),.0162),'borracha',.007,4)                                                                                       # cabo de borracha
        for s in(-1,1):
            liso(chapa(curva([(.0065,-.066),(.043,-.066),(.0545,-.137),(.0215,-.131)],.006),.0009,s*.0163),'borracha2',.0006,1)
            for k in range(9): liso(bloco((.0016,.027-.0004*k,.0026),(s*.0174,.0262+.0021*k,Z-.0725-.0066*k),(.25,0,0)),'borracha',.0004,1)
            liso(rolo(.0072,.0022,(s*.0178,.0338,Z-.099),(0,rx,0),24),'ouro',.0006); texto('C',.0098,(s*.0190,.0338,Z-.0992),M('borracha'),rot=(rx,0,s*rx))
        for y,z,r in((-.072,-.0285,.0036),(.02,-.0375,.0028),(.0385,-.036,.0028)):
            for s in(-1,1): liso(rolo(r,.0014,(s*.0154,y,Z+z),(0,rx,0),18),'corpo_escuro',.0004); liso(bloco((.0006,r*1.5,.0006),(s*.0161,y,Z+z),(.6,0,0)),'preto',0)     # pinos com fenda
        liso(chapa(curva([(-.058,-.0225),(-.026,-.0215),(-.024,-.0275),(-.046,-.0295),(-.06,-.0285)],.002),.0014,.0160),'borracha',.0005,1)          # retem do ferrolho
        liso(rolo(.0046,.004,(.0160,-.0135,Z-.0535),(0,rx,0),18),'corpo_escuro',.0008)                                                              # botao que solta o pente
        liso(chapa(curva([(.030,-.012),(.044,-.010),(.0445,-.014),(.056,-.0165),(.061,-.006),(.0665,-.0085),(.0625,-.0245),(.05,-.030),(.034,-.028)],.0025),.0044),'borracha',.0012,2)     # cao armado
        metal(prisma(perfil(Z-.010,.0118,Z+.005,.0062,Z+.0222),-.1,-.032),'corpo',.001)                                                              # camara, que aparece na janela e quando o ferrolho recua
def ferrolho():     # recua a cada tiro
    with Peca('ferrolho'):
        ranhura=[bloco((.0022,.0021,.034),(s*.0176,.0095+.0046*k,Z-.004),(-.2,0,0)) for s in(-1,1) for k in range(7)]
        janela=[bloco((.0185,.046,.05),(-.0125,-.0585,Z+.0235))]; tras=[bloco((.06,.03,.08),(0,.0585,Z+.004),(.16,0,0))]
        for s in(-1,1):
            for k in range(7): liso(bloco((.0012,.0021,.029),(s*.0166,.0095+.0046*k,Z-.0035),(-.2,0,0)),'borracha',0)      # fundo escuro das ranhuras
        metal(prisma(perfil(Z-.0168,.0176,Z+.0062,.0092,Z+.0285),-.0935,.046),bev=.0013,cortes=ranhura+janela+tras)
        for s in(-1,1): metal(chapa(curva([(-.21,-.0145),(-.09,-.0145),(-.09,-.0022),(-.202,-.0022)],.002),.0016,s*.0162),bev=.0009)                  # os bracos ao lado do cano
        liso(prisma([(-.0095,Z+.0275),(.0095,Z+.0275),(.0085,Z+.0365),(.0022,Z+.0365),(.0022,Z+.0318),(-.0022,Z+.0318),(-.0022,Z+.0365),(-.0085,Z+.0365)],.021,.032),'borracha',.0007,1)   # alca de mira com o entalhe
        for s in(-1,1): liso(rolo(.0012,.001,(s*.0053,.0323,Z+.0342),(rx,0,0),12),'claro',0)
        for s in(-1,1): liso(chapa(curva([(.019,-.0105),(.0365,-.0085),(.0365,-.0135),(.019,-.0150)],.0018),.0016,s*.0186),'borracha',.0005,1); liso(rolo(.0042,.0036,(s*.0186,.0345,Z-.011),(0,rx,0),18),'borracha',.0006)   # trava
        texto('CHEFE .50',.0118,(.0177,-.044,Z-.0052),M('borracha'),rot=(rx,0,rx)); texto('CHEFE .50',.0068,(-.0177,-.058,Z-.0102),M('borracha'),rot=(rx,0,-rx))
def pente():        # no lugar, dentro do cabo; a base aparece embaixo. Desce por (0,.027,-.108)
    with Peca('pente'):
        metal(chapa(curva([(.004,-.036),(.034,-.036),(.057,-.146),(.026,-.139)],.002),.0098),'corpo',.0014); liso(chapa(curva([(.0135,-.1405),(.0625,-.1530),(.0645,-.1625),(.0125,-.1500)],.003),.0168),'borracha',.0025,3)
        for k in range(5): liso(rolo(.0022,.0004,(.0100,.0245+.0044*k,Z-.062-.0170*k),(0,rx,0),14),'preto',0); liso(rolo(.0022,.0004,(-.0100,.0245+.0044*k,Z-.062-.0170*k),(0,rx,0),14),'latao',0)
        liso(rolo(.0068,.028,(0,.0205,Z-.0335),(rx+.12,0,0),18),'latao',.0008); cyl(.0064,.0145,(0,-.0005,Z-.031),M('B0693A'),rot=(rx+.12,0,0),r2=.003,n=18,bev=0)
def capsula():      # vazia, deitada para -Y
    with Peca('capsula'):
        cyl(.0078,.034,(0,0,0),M('latao'),rot=(rx,0,0),n=14,bev=.0008); cyl(.0084,.003,(0,.0165,0),M('latao'),rot=(rx,0,0),n=14,bev=0); cyl(.006,.001,(0,-.0172,0),M('preto'),rot=(rx,0,0),n=12,bev=0)
def mao_da_pistola(): punho(False,range(3))   # o indicador e outro: vai no gatilho
def mao_do_pente(): punho(True)
def indicador():
    with Peca('indicador'):
        for a,b,r in(((-.0225,.024,Z-.064),(-.0215,-.018,Z-.061),.0112),((-.0215,-.018,Z-.061),(-.0125,-.049,Z-.0615),.0104),((-.0125,-.049,Z-.0615),(.0035,-.0605,Z-.0625),.0095)):   # tres falanges, da mao ate o gatilho
            a,b=Vector(a),Vector(b); d=b-a; bpy.ops.mesh.primitive_uv_sphere_add(segments=16,ring_count=10,radius=r,location=(a+b)/2); o=bpy.context.object; o.scale=(1,1,(d.length/2+r*.75)/r); o.rotation_euler=d.to_track_quat('Z','Y').to_euler(); add(o,M('pele'),0)
# origem na parede, frente para -Y
def placa_pistola():
    with Peca('placa'):
        box((.62,.03,.4),(0,-.015,0),M(NOGUEIRA),bev=.014,seg=3); box((.56,.012,.34),(0,-.032,0),M('verde'),bev=.006)
        for x,z in((.115,.071),(-.04,.071)): box((.014,.05,.014),(x,-.055,z),M('latao'),bev=.004)      # ganchos
        box((.34,.008,.062),(0,-.04,-.125),M('latao'),bev=.004); texto('TIRO AO ALVO DA FIRMA',.021,(0,-.0445,-.115),M('preto')); texto('1º LUGAR: O CHEFE',.017,(0,-.0445,-.14),M('preto'))
def caixa_balas():   # origem embaixo: um pente, sete balas
    with Peca('caixa'):
        box((.26,.17,.1),(0,0,.05),M('vermelho2'),bev=.008); box((.22,.003,.055),(0,-.0855,.05),M('claro'),bev=.001); texto('BALAS .50',.04,(0,-.0875,.05),M('vermelho2')); box((.235,.145,.004),(0,0,.0995),M('preto'),bev=0)
        for i in range(7): x=(i%4-1.5)*.056+(.028 if i>3 else 0); y=.034-(i//4)*.068; cyl(.0175,.045,(x,y,.118),M('latao'),n=16,bev=.001); cyl(.0165,.03,(x,y,.155),M('B0693A'),r2=.006,n=16,bev=0)
def clarao():   # pontas saindo da boca do cano, para -Y
    m=M('FFB03A',3)
    with Peca('clarao'):
        cyl(.034,.2,(0,-.1,0),m,rot=(rx,0,0),r2=.002,n=10,bev=0)
        for k in range(5): a=k*math.tau/5; d=Vector((math.sin(a),-.75,math.cos(a))).normalized(); cyl(.018,.11,tuple(d*.055),m,rot=tuple(d.to_track_quat('Z','Y').to_euler()),r2=.001,n=8,bev=0)
def furo():     # deitado na parede, frente para -Y
    with Peca('furo'): cyl(.021,.0016,(0,-.0008,0),M('miolo'),rot=(rx,0,0),n=11,bev=0); cyl(.0115,.0022,(0,-.0011,0),M('preto'),rot=(rx,0,0),n=12,bev=0)
