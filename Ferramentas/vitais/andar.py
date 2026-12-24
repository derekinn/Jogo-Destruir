# as salas do andar, todas nas coordenadas da cena: x = X do Unity, y = Z do Unity
import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy; bpy.ops.wm.read_factory_settings(use_empty=True)
from monta import *; import base
from itens2 import letra,emblema,bola,L
OUT=sys.argv[1]; base.C.update(vidro='BFE6EE',agua='6FBFE8',vermelho2='B8492F'); rx=math.pi/2; M=mat; H=3.0; P=[]
LAMP=lambda: mat('FFF1D6',5)
def S(s,l,m,bev=0,rot=(0,0,0)): o=box(s,l,M(m) if isinstance(m,str) else m,bev=bev,rot=rot); P.append(o); return o
def A(o): P.append(o); return o
def G(f,*a):   # guarda tudo o que a funcao criou
    antes=set(bpy.data.objects); f(*a); P.extend(o for o in bpy.data.objects if o not in antes)
def E(ex,s,l,m,bev=0): # ex='x': parede corre em x; 'y': troca os eixos
    if ex=='y': s,l=(s[1],s[0],s[2]),(l[1],l[0],l[2])
    return S(s,l,m,bev)
def salva(n):
    o=junta(P[:],'Sala_'+n); P.clear(); limpa_mats(o); acaba(o,False); print('SALA',n,sum(len(f.vertices)-2 for f in o.data.polygons),[round(d,2) for d in o.dimensions],flush=True); fbx([o],f'{OUT}/{o.name}.fbx'); bpy.data.objects.remove(o)
def muro(ex,f0,f1,a0,a1,m,furos=(),dentro=0,rod='rodape',faixa=None):
    """parede entre f0 e f1 (espessura), de a0 a a1; dentro=+1/-1 diz de que lado fica a sala (rodape)"""
    def b(p,q,z0,z1):
        if q-p>.001 and z1-z0>.001: E(ex,(q-p,f1-f0,z1-z0),((p+q)/2,(f0+f1)/2,(z0+z1)/2),m)
    x=a0
    for p,q,z0,z1 in sorted(furos): b(x,p,0,H); b(p,q,0,z0); b(p,q,z1,H); x=q
    b(x,a1,0,H)
    if dentro:
        f=f1 if dentro>0 else f0
        def tira(z,h,e,c,folga):
            x=a0
            for p,q,z0,z1 in sorted(furos)+[(a1,a1,0,9)]:
                if z0<=z-h/2 and z1>z or p==a1:
                    if p-folga-x>.02: E(ex,(p-folga*(p!=a1)-x,e,h),((x+p-folga*(p!=a1))/2,f+dentro*e/2,z),c,.006 if h>.1 else 0)
                    x=q+folga
        if rod: tira(.06,.12,.028,rod,.06)
        if faixa: tira(1.1,.09,.012,faixa,.06)
def piso(x0,x1,y0,y1,m,grade=None,passo=1.0,teto='claro'):
    S((x1-x0,y1-y0,.2),((x0+x1)/2,(y0+y1)/2,-.1),m)
    if teto: S((x1-x0,y1-y0,.2),((x0+x1)/2,(y0+y1)/2,H+.1),teto)
    if grade:
        n=int((x1-x0)/passo)
        for i in range(1,n+1): S((.012,y1-y0,.004),(x0+i*passo,(y0+y1)/2,.001),grade)
        for j in range(1,int((y1-y0)/passo)+1): S((x1-x0,.012,.004),((x0+x1)/2,y0+j*passo,.001),grade)
def lamp(x,y,gira=False):
    a,b=(.35,1.3) if gira else (1.3,.35); S((a,b,.05),(x,y,2.985),'rodape',.012); S((a-.1,b-.08,.01),(x,y,2.955),LAMP())
def janela(ex,a,b,f,fora,z0=.95,z1=2.45,persiana=True,m='rodape'):
    """f = face interna da parede; fora=+1 se o lado de fora fica no sentido positivo"""
    y=f+fora*.1; zc=(z0+z1)/2
    for z in(z0,z1): E(ex,(b-a+.12,.26,.06),((a+b)/2,f+fora*.05,z),m,.012)
    n=max(2,round((b-a)/1.6)+1)
    for i in range(n): E(ex,(.06,.2,z1-z0),(a+(b-a)*i/(n-1),f+fora*.07,zc),m,.012)
    if persiana:
        for k in range(9): E(ex,(b-a-.05,.05,.008),((a+b)/2,f-fora*.02,z1-.07-k*.075),'claro')
def batente(ex,c,f0,f1,w=1.4,h=2.17,m='rodape'):
    e=f1-f0+.06; f=(f0+f1)/2
    for s in(-1,1): E(ex,(.06,e,h+.03),(c+s*(w/2+.03),f,(h+.03)/2),m,.012)
    E(ex,(w+.12,e,.07),(c,f,h+.03),m,.012)
def placa(t,x,y,vira,w=1.2,z=2.47,cor='petroleo',tinta='claro',tam=.15):
    s=1 if vira else -1; S((w,.03,.24),(x,y+s*.015,z),cor,.01); A(letra(t,tam,(x,y+s*.032,z-.005),M(tinta),rot=(rx,0,math.pi if vira else 0)))
PORTA=lambda c,w=1.4,h=2.175:(c-w/2,c+w/2,0,h)

# ---------------------------------------------------------------- corredor
piso(-14,14,-7.6,-4.7,'CDBFA5','BBAD92',1.4)
S((28,1.05,.006),(0,-6.1,.003),'azul'); [S((28,.05,.008),(0,-6.1+s*.52,.004),'latao') for s in(-1,1)]
N=-4.7; muro('x',N,N+.1,-14.2,-6.2,'parede',[PORTA(-10)],-1,faixa='azul'); muro('x',N,N+.1,6.2,14.2,'parede',[PORTA(10)],-1,faixa='azul')
for a,b in((-6.2,-.76),(.76,6.2)): S((b-a,.028,.12),((a+b)/2,N-.014,.06),'rodape',.006); S((b-a,.012,.09),((a+b)/2,N-.006,1.1),'azul')
D=-7.5; muro('x',D-.1,D,-14.2,14.2,'parede',[PORTA(-10),PORTA(-4),PORTA(2.5,1.8,2.4),PORTA(10.5,1.8,2.4)],1,faixa='azul')
muro('y',-14.2,-14,-7.5,-4.7,'parede',[(-6.9,-5.3,.95,2.45)],1); janela('y',-6.9,-5.3,-14,-1,persiana=False)
muro('y',14,14.2,-7.5,-4.7,'parede',[(-6.8,-5.4,0,2.23)],-1)
for c in(-10,0,10): batente('x',c,-4.7,-4.5)
for c in(-10,-4): batente('x',c,-7.7,-7.5)
for c in(2.5,10.5): batente('x',c,-7.7,-7.5,1.8,2.4,'madeira')
placa('ADMINISTRATIVO',0,N,False,1.75); placa('SERVIDOR',-10,N,False); placa('COFRE',10,N,False)
placa('GERADOR',-10,D,True); placa('ALMOXARIFADO',-4,D,True,1.55); placa('RECEPÇÃO',2.5,D,True,1.35,2.68); placa('COPA',10.5,D,True,.9,2.68)
for x in(-12,-7,-2,3,8,12.4): lamp(x,-6.1)
salva('corredor')
# ---------------------------------------------------------------- recepcao
x0,x1,y0,y1=-1.9,6.9,-14.5,-7.7
piso(x0-.1,x1+.1,y0-.2,y1+.1,'D8CFBF','C7BDAB',1.1)
muro('x',y1,y1+.1,x0-.1,x1+.1,'parede',[PORTA(2.5,1.8,2.4)],-1); muro('y',x0-.1,x0,y0,y1,'parede',(),1); muro('y',x1,x1+.1,y0,y1,'parede',(),-1)
J=[(-1.3,1.1,.45,2.5),(3.9,6.3,.45,2.5)]; muro('x',y0-.2,y0,x0-.1,x1+.1,'parede',J+[PORTA(2.5,1.8,2.4)],1)
for a,b,_,_ in J: janela('x',a,b,y0,-1,.45,2.5,False,'madeira')
batente('x',2.5,y0-.2,y0,1.8,2.4,'madeira')
for s in(-1,1):   # porta da rua, de vidro
    for a in(-1,1): S((.05,.05,2.38),(2.5+s*.45+a*.42,y0-.1,1.19),'metal',.008)
    for z in(.05,2.33): S((.88,.05,.09),(2.5+s*.45,y0-.1,z),'metal',.008)
    S((.8,.012,2.24),(2.5+s*.45,y0-.1,1.19),'vidro'); A(cyl(.014,.7,(2.5+s*.12,y0-.04,1.1),M('escuro'),n=14,bev=0))
S((1.7,.012,.4),(2.5,y0+.6,.006),'escuro'); A(letra('BEM-VINDO',.2,(2.5,y0+.6,.0135),M('D9A441'),rot=(0,0,math.pi),ext=.0006))
# parede de destaque atras do balcao
S((3.3,.03,2.88),(-.25,y1-.015,1.56),'azul'); [S((.05,.025,2.88),(-1.82+i*.196,y1-.04,1.56),'petroleo2',.004) for i in range(17)]
S((2.6,.03,.86),(.13,y1-.065,2.44),'azul',.01); G(emblema,-1.48,y1-.08,2.44,.33)
A(letra('AQUI SOMOS',.3,(.2,y1-.083,2.62),M('ouro'),ext=.012)); A(letra('UMA FAMÍLIA',.3,(.2,y1-.083,2.28),M('ouro'),ext=.012))
# tapete da espera e luzes
S((3.1,3.6,.012),(5.1,-11.1,.006),'petroleo2',.004); S((2.8,3.3,.014),(5.1,-11.1,.008),'D9C7A2',.004); S((2.5,3.0,.016),(5.1,-11.1,.009),'petroleo2',.004)
for x in(-1.3,-.65,0): A(cyl(.007,1.05,(x,-9.35,2.45),M('escuro'),n=6,bev=0)); A(cyl(.17,.17,(x,-9.35,1.87),M('latao'),r2=.05,n=24,bev=0)); A(cyl(.12,.012,(x,-9.35,1.787),LAMP(),n=20,bev=0))
for x,y in((2.5,-12.6),(2.5,-9.6),(5.4,-11.1)): lamp(x,y)
salva('recepcao')
# ---------------------------------------------------------------- copa
x0,x1,y0,y1=7.1,14,-14.5,-7.7
piso(x0-.1,x1+.2,y0-.2,y1+.1,'EFE8DA'); q=.7
for i in range(10):
    for j in range(10):
        if (i+j)%2 and x0+i*q<x1-.01 and y0+j*q<y1-.01: a,b=min(x0+(i+1)*q,x1),min(y0+(j+1)*q,y1); S((a-x0-i*q,b-y0-j*q,.004),((x0+i*q+a)/2,(y0+j*q+b)/2,.0015),'93B5A9')
muro('x',y1,y1+.1,x0-.1,x1+.2,'EAD9B0',[PORTA(10.5,1.8,2.4)],-1); muro('y',x0-.1,x0,y0,y1,'EAD9B0',(),1); muro('x',y0-.2,y0,x0-.1,x1+.2,'EAD9B0',(),1)
muro('y',x1,x1+.2,y0,y1,'EAD9B0',[(-12.6,-9.4,.95,2.45)],-1); janela('y',-12.6,-9.4,x1,1)
S((2.9,.012,.72),(9.45,y0+.006,1.27),'F7F4EC'); [S((.01,.014,.72),(8.0+i*.2075,y0+.007,1.27),'D9D2C2') for i in range(1,14)]; [S((2.9,.014,.01),(9.45,y0+.007,.91+k*.18),'D9D2C2') for k in range(1,5)]
for x,y in((9,-11.1),(12.2,-11.1)): lamp(x,y,True)
salva('copa')
# ---------------------------------------------------------------- almoxarifado
x0,x1,y0,y1=-5.9,-2.1,-14.5,-7.7; c='C4B9A6'
piso(x0-.1,x1+.1,y0-.2,y1+.1,'A39A8B','948B7C',1.3,'B9AF9C')
muro('x',y1,y1+.1,x0-.1,x1+.1,c,[PORTA(-4)],-1,'medio'); muro('y',x0-.1,x0,y0,y1,c,(),1,'medio'); muro('y',x1,x1+.1,y0,y1,c,(),-1,'medio'); muro('x',y0-.2,y0,x0-.1,x1+.1,c,(),1,'medio')
S((1.5,.03,1.25),(-4,y0+.015,1.45),'madeira',.01); [A(cyl(.008,.012,(-4.6+i*.15,y0+.034,.95+k*.15),M('8E5A30'),rot=(rx,0,0),n=6,bev=0)) for i in range(9) for k in range(8)]
S((.62,.02,.2),(-4,y0+.04,2.28),'vermelho',.006); A(letra('MARRETA',.12,(-4,y0+.052,2.275),M('papel'),rot=(rx,0,math.pi)))
for y in(-9.6,-12.6): lamp(-4,y,True)
salva('almoxarifado')
# ---------------------------------------------------------------- servidor
x0,x1,y0,y1=-14,-6.3,-4.5,4.5; c='3F5A67'
piso(x0-.2,x1+.1,y0-.2,y1+.2,'3B4754','2C3640',.9,'2B343D')
muro('x',y0-.1,y0,x0-.2,x1+.1,c,[PORTA(-10)],1,'escuro'); muro('y',x0-.2,x0,y0,y1,c,(),1,'escuro'); muro('y',x1,x1+.1,y0,y1,c,(),-1,'escuro'); muro('x',y1,y1+.2,x0-.2,x1+.1,c,(),-1,'escuro')
az=mat('5CC8FF',3)
for s in(-1,1): S((.045,5.2,.008),(-10.15+s*.62,-1.9,.005),az); S((1.6,.045,.008),(-10.15+s*1.42,.7,.005),az); S((.045,2.6,.008),(-10.15+s*2.2,2.0,.005),az)
for x in(-13.98,-6.32): S((.02,7.6,.05),(x,0,2.5),az)
S((.5,7.6,.08),(-10.15,.4,2.86),'medio',.01); [S((.02,7.6,.14),(-10.15+s*.25,.4,2.86),'metal') for s in(-1,1)]
for k,(d,col) in enumerate(((-.12,'vermelho'),(-.04,'amarelo'),(.05,'azul'),(.13,'verde'))): A(tubo([(-10.15+d,2.3,2.05),(-10.15+d*2,2.35,2.45),(-10.15+d,2.2,2.8),(-10.15+d,-3,2.92)],.02,M(col)))
S((1.7,.26,.42),(-10.15,y1-.13,2.45),'claro',.03); [S((1.5,.02,.012),(-10.15,y1-.265,2.32+i*.04),'medio') for i in range(4)]; S((.1,.01,.02),(-9.5,y1-.265,2.58),mat('6BE37A',3))
for x in(-12.3,-8): lamp(x,-1.6,True); lamp(x,2.4,True)
salva('servidor')
# ---------------------------------------------------------------- gerador
x0,x1,y0,y1=-14,-6.1,-14.5,-7.7; c='AEA592'
piso(x0-.2,x1+.1,y0-.2,y1+.1,'99917F','8A8272',1.5,'8D8576')
muro('x',y1,y1+.1,x0-.2,x1+.1,c,[PORTA(-10)],-1,'escuro'); muro('y',x0-.2,x0,y0,y1,c,(),1,'escuro'); muro('y',x1,x1+.1,y0,y1,c,(),-1,'escuro'); muro('x',y0-.2,y0,x0-.2,x1+.1,c,(),1,'escuro')
cx,cy,w,d=-10.05,-11.6,3.4,2.4      # faixa zebrada em volta do gerador
for s in(-1,1): S((w,.16,.006),(cx,cy+s*d/2,.004),'amarelo'); S((.16,d+.16,.006),(cx+s*w/2,cy,.004),'amarelo')
for i in range(12):
    for s in(-1,1): S((.12,.155,.008),(cx-w/2+.2+i*.27,cy+s*d/2,.005),'preto')
for i in range(8):
    for s in(-1,1): S((.155,.12,.008),(cx+s*w/2,cy-d/2+.25+i*.27,.005),'preto')
for z,col in((2.62,'vermelho2'),(2.42,'metal'),(2.26,'3E7CA6')): A(cyl(.055,7.7,(-10.05,y0+.12,z),M(col),rot=(0,rx,0),n=14,bev=0)); [S((.05,.15,.15),(x,y0+.09,z),'medio') for x in(-13,-10,-7.2)]
A(tubo([(-11.0,-11.5,1.35),(-11.0,-11.5,2.2),(-11.0,-12.6,2.62),(-11.0,-14.3,2.62)],.06,M('metal')))
for i,y in enumerate((-9.6,-10.9)):     # quadros de luz
    S((.2,.95,1.5),(x0+.1,y,1.45),'medio',.02); S((.03,.8,1.34),(x0+.21,y,1.45),'claro',.012)
    for k in range(3):
        for j in range(2): S((.03,.12,.2),(x0+.235,y-.2+j*.4,1.75-k*.32),'escuro',.008); S((.02,.03,.03),(x0+.24,y-.2+j*.4,1.9-k*.32),mat(('6BE37A','FFB03A')[(k+j)%2],3))
    S((.012,.3,.26),(x0+.232,y,.98),'amarelo'); S((.014,.05,.12),(x0+.233,y,1.0),'preto'); S((.014,.05,.04),(x0+.233,y,.9),'preto')
for x in(-12,-8.2): lamp(x,-9.6); lamp(x,-13.0)
salva('gerador')
# ---------------------------------------------------------------- cofre
x0,x1,y0,y1=6.3,14,-4.5,4.5; c='5B6B58'
piso(x0-.1,x1+.2,y0-.2,y1+.2,'7A5236','69452C',.6,'D9CDB4')
muro('x',y0-.1,y0,x0-.1,x1+.2,c,[PORTA(10)],1,None); muro('y',x0-.1,x0,y0,y1,c,(),1,None); muro('y',x1,x1+.2,y0,y1,c,(),-1,None); muro('x',y1,y1+.2,x0-.1,x1+.2,c,(),-1,None)
def lambri(ex,f,s,a,b): E(ex,(b-a,.03,1.05),((a+b)/2,f+s*.015,.525),'8A5A36'); E(ex,(b-a,.05,.06),((a+b)/2,f+s*.025,1.07),'latao',.008); n=int((b-a)/.55); [E(ex,(.4,.02,.7),(a+(i+.5)*(b-a)/n,f+s*.035,.5),'7A4E2E',.01) for i in range(n)]
lambri('x',y1,-1,x0,x1); lambri('y',x0,1,y0,y1); lambri('y',x1,-1,y0,y1); lambri('x',y0,1,x0,9.24); lambri('x',y0,1,10.76,x1)
S((1.7,6.6,.012),(10,-1.2,.006),'8E2F2A',.004); [S((.06,6.6,.014),(10+s*.76,-1.2,.007),'ouro') for s in(-1,1)]
for x in(8.75,11.25):
    for y in(-.6,.8): A(cyl(.13,.03,(x,y,.015),M('latao'),n=24)); A(cyl(.022,.9,(x,y,.46),M('latao'),n=12)); A(bola(.045,(x,y,.94),M('ouro')))
    A(tubo([(x,-.6,.85),(x,-.25,.62),(x,.1,.56),(x,.45,.62),(x,.8,.85)],.022,M('vermelho')))
S((2.3,.05,1.12),(10,y1-.025,2.34),'ouro',.02); S((2.14,.02,.96),(10,y1-.055,2.34),'petroleo'); G(emblema,10,y1-.075,2.5,.27); A(letra('NOSSO DINHEIRO',.21,(10,y1-.07,2.03),M('ouro'),ext=.006))
for x in(8.3,11.8): lamp(x,-1.8); lamp(x,2.2)
salva('cofre')
# ---------------------------------------------------------------- elevador
y0,y1=-6.8,-5.4; yc=-6.1
for s in(-1,1): S((.3,.1,2.33),(14.08,yc+s*.75,1.165),'medio',.01)
S((.3,1.6,.12),(14.08,yc,2.29),'medio',.01)
S((1.9,1.9,.2),(15.15,yc,-.1),'escuro'); S((1.9,1.9,.1),(15.15,yc,2.5),'claro'); S((.1,1.9,2.6),(16.05,yc,1.2),'madeira'); [S((1.9,.1,2.6),(15.15,yc+s*.95,1.2),'A9B0B6') for s in(-1,1)]; S((1.0,1.0,.02),(15.15,yc,2.44),LAMP()); S((.05,1.5,.06),(15.96,yc,1.0),'latao',.01)
S((.05,.62,.24),(13.98,yc,2.55),'preto',.012); A(letra('5º ANDAR',.13,(13.95,yc,2.55),mat('FFB03A',3),rot=(rx,0,-rx)))
S((.03,.13,.26),(13.985,-7.1,1.15),'metal',.01); [A(cyl(.026,.02,(13.965,-7.1,1.1+k*.1),mat('FFB03A',3) if k else M('claro'),rot=(0,rx,0),n=14,bev=0)) for k in(0,1)]
S((.03,.9,.2),(13.985,yc,2.83),'petroleo',.008); A(letra('DIRETORIA',.13,(13.965,yc,2.825),M('ouro'),rot=(rx,0,-rx)))
salva('elevador')
# ---------------------------------------------------------------- rua, arvores e predios la fora
def quad(x0,x1,y0,y1,z,m): S((x1-x0,y1-y0,.02),((x0+x1)/2,(y0+y1)/2,z),m)
quad(-70,70,-60,60,-.24,'A8B98F'); quad(-70,70,-18.5,-14.7,-.17,'CFC8BA'); quad(-70,70,-27,-18.5,-.2,'6E747C'); quad(-70,70,-31,-27,-.17,'CFC8BA'); quad(14.2,17,-16,8,-.17,'CFC8BA')
for i in range(-11,12): quad(i*6-1.4,i*6+1.4,-22.85,-22.65,-.18,'EEEAE0')
random.seed(11)
def predio(x,y,w,d,h,m,eixo):
    S((w,d,h),(x,y,h/2-.2),m); S((w+.4,d+.4,.4),(x,y,h-.1),'E6E0D4')
    nx=int((w if eixo=='x' else d)/2.2); nz=int(h/2.6); s=1 if (y if eixo=='x' else x)<0 else -1
    for i in range(nx):
        for k in range(nz):
            a=(i+.5)*(w if eixo=='x' else d)/nx-(w if eixo=='x' else d)/2
            if eixo=='x': S((1.2,.06,1.5),(x+a,y+s*(d/2+.02),1.6+k*2.6),'8FB1C0')
            else: S((.06,1.2,1.5),(x+s*(w/2+.02),y+a,1.6+k*2.6),'8FB1C0')
for i,(x,w,h,c) in enumerate(((-34,13,12,'B9C7CC'),(-19,12,17,'CDBFA8'),(-5,11,10,'A9BCC4'),(8,12,14,'D2C4B0'),(22,13,19,'B4C3CA'),(37,13,11,'C8BBA6'))): predio(x,-37,w,9,h,c,'x')
for i,(x,w,h,c) in enumerate(((-26,13,15,'BFCBCF'),(-9,14,11,'CFC2AD'),(9,13,18,'B2C2C9'),(26,14,12,'CDBFA8'))): predio(x,36,w,9,h,c,'x')
for y,d,h,c in((-22,12,13,'C9BDA9'),(-4,12,17,'B6C5CB'),(14,13,12,'CFC2AD')): predio(44,y,9,d,h,c,'y'); predio(-44,y,9,d,h+3,c,'y')
def arvore(x,y,e=1): A(cyl(.14*e,1.7*e,(x,y,.6*e),M('8A5F3C'),n=8,bev=0)); [A(bola(r*e,(x+dx*e,y+dy*e,z*e),M(col),(1,1,.92),10,7)) for dx,dy,z,r,col in((0,0,2.3,1.05,'7FA765'),(.55,.2,1.85,.7,'8DB573'),(-.5,-.25,1.95,.75,'75A05C'))]
for x,y,e in((-12,13,1.2),(-5.5,11.5,1),(-1,15,1.3),(4,12,1.1),(10,14,1.2),(-9,-17,1),(-1.5,-17.1,.95),(6.6,-17,1),(13,-17,1),(19,-12,1.1),(20,-9.5,1.2),(19,-5,1),(21,1,1.2),(-19,-6,1.1),(-20,-3,1.2)): arvore(x,y,e)
salva('exterior')
