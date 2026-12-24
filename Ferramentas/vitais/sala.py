import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy
bpy.ops.wm.open_mainfile(filepath=AQUI+'/adm.blend')
import base; from monta import *
base.mats.update({m.name:m for m in bpy.data.materials})
W,H,SPP,modo=int(sys.argv[1]),int(sys.argv[2]),int(sys.argv[3]),sys.argv[4]
O=bpy.data.objects
def pega(N):
    q=sorted([o for o in O if (o.name.startswith('Caco_'+N+'_') or o.name.startswith('Fixo_'+N+'_'))],key=lambda o:o.name)
    return O[N],q
PQ={n:pega(n)[1] for n in('Mesa','Escrivaninha','Computador','Telefone','Tv','Cadeira','Planta')}
# sala: x -6..6, y -4.5..4.5, altura 3
sala=[]
def S(s,l,m,bev=.0,rot=(0,0,0)): o=box(s,l,m,bev=bev,rot=rot); sala.append(o); return o
mp,mr,mf=mat('parede'),mat('rodape'),mat('petroleo2')
S((12.4,9.4,.2),(0,0,-.1),mat('piso')); 
for i in range(-5,6): S((.012,9,.004),(i*1.0+.0,0,.001),mat('557480'))
for j in range(-4,5): S((12,.012,.004),(0,j*1.0,.001),mat('557480'))
S((12.4,9.4,.2),(0,0,3.1),mat('claro'))
# parede norte com duas janelas (x -4.9..-1.7 e 2.3..5.3), z .95..2.45
def norte(x0,x1,z0,z1,m=mp): S((x1-x0,.2,z1-z0),((x0+x1)/2,4.6,(z0+z1)/2),m)
norte(-6.2,6.2,0,.95); norte(-6.2,6.2,2.45,3); norte(-6.2,-4.9,.95,2.45); norte(-1.7,2.3,.95,2.45); norte(5.3,6.2,.95,2.45)
for a,b in((-4.9,-1.7),(2.3,5.3)):
    for z in(.95,2.45): S((b-a+.12,.26,.06),((a+b)/2,4.55,z),mr,.012)
    for x in(a,(a+b)/2,b): S((.06,.2,1.5),(x,4.57,1.7),mr,.012)
    for k in range(9): S((b-a-.05,.05,.008),((a+b)/2,4.48,2.38-k*.075),mat('claro'),rot=(.5,0,0))
S((.2,9.4,3),(-6.1,0,1.5),mp); S((.2,9.4,3),(6.1,0,1.5),mp)
S((5.5,.2,3),(-3.25-.2,-4.6,1.5),mp); S((5.5,.2,3),(3.45,-4.6,1.5),mp); S((1.6,.2,.85),(0,-4.6,2.6),mp)
for l,s in(((0,4.48,.06),(12,.03,.12)),((-5.985,0,.06),(.03,9,.12)),((5.985,0,.06),(.03,9,.12))): S(s,l,mr,.008)
# faixa colorida na altura do meio
S((.012,9,.09),(-5.992,0,1.1),mat('azul')); S((.012,9,.09),(5.992,0,1.1),mat('azul'))
# luminarias
for x in(-3,3):
    for y in(-1.6,2.0): S((1.3,.35,.05),(x,y,2.985),mr,.012); S((1.2,.27,.01),(x,y,2.955),mat('FFF1D6',5))
# quadro de avisos na parede direita
S((.03,1.7,1.0),(5.98,1.6,1.7),mat('madeira'),.01); S((.012,1.6,.9),(5.962,1.6,1.7),mat('C9A06B'))
for k,(y,z,c) in enumerate(((1.1,1.9,'papel'),(1.45,1.62,'amarelo'),(1.75,1.92,'papel'),(2.1,1.58,'vermelho'),(2.12,1.95,'papel'),(1.12,1.5,'verde'))): S((.006,.2,.26 if c=='papel' else .2),(5.95,y,z),mat(c),rot=(.08*(-1)**k,0,0))
# placa do extintor
S((.27,.012,.27),(1.55,4.494,2.0),mat('vermelho'),.004); S((.235,.014,.235),(1.55,4.493,2.0),mat('papel')); S((.215,.016,.215),(1.55,4.492,2.0),mat('vermelho'))
sala.append(texto('EXTINTOR',.042,(1.55,4.4825,2.07),mat('papel'))); S((.02,.018,.075),(1.55,4.491,1.985),mat('papel'))
for s in(-1,1): S((.02,.018,.06),(1.55+s*.0165,4.491,1.955),mat('papel'),rot=(0,s*.75,0))
R=lambda a:Matrix.Rotation(a,4,'Z'); T=lambda x,y,z=0:Matrix.Translation((x,y,z)); z=.75
U=[]
for k,(x,y) in enumerate(((-2,1.5),(2,1.5),(-2,-1.1),(2,-1.1))):
    b=T(x,y); U+=[('Mesa',b),('Computador',b@T(-.3,.05,z)@R(.05*(-1)**k)),('Telefone',b@T(.5,.05,z)@R(-.3)),('Cadeira',b@T(-.25+.1*k*(-1)**k,-.85)@R(math.pi+.35*(-1)**k))]
for sx in(-1,1):
    b=T(sx*5.6,.2)@R(-sx*math.pi/2) if False else T(sx*5.6,.2)@R(math.pi/2 if sx<0 else -math.pi/2); U+=[('Escrivaninha',b),('Telefone',b@T(.35,.05,.76)@R(-.2)),('Cadeira',b@T(0,-.85)@R(math.pi-.4*sx))]
U+=[('Tv',T(0,4.5,1.85)),('Planta',T(-5.4,3.9)),('Planta',T(5.45,3.95)@R(1))]
DECO=[('Relogio',T(-5.45,4.5,2.25)),('Extintor',T(1.55,4.4,1.35)),('Papeis',T(-2.62,1.35,z)@R(.3)),('Caneca',T(-1.72,1.2,z)),('Papeis',T(1.4,-1.0,z)@R(-.2)),('Caneca',T(-1.6,-1.3,z)@R(2)),('Papeis',T(5.55,.6,.76)@R(1.4)),('Caneca',T(2.3,1.3,z))]
if modo=='exporta':
    s=junta(sala,'Sala_administrativo'); limpa_mats(s); acaba(s,False); fbx([s],AQUI+'/adm/Sala_administrativo.fbx'); print('SALA',[round(d,2) for d in s.dimensions]); sys.exit()
mundo('CFE8F7',1.5)
if modo=='inteira':
    for N,m in U: poe(O[N],m)
    for N,m in DECO: poe(O[N],m)
else:
    rw=fisica(); up=T(0,0,50)
    for o in sala: rb(rw,o,'PASSIVE','MESH')
    n=0
    for idx,(N,m) in enumerate(U):
        c=m@Vector((0,0,.4 if N in('Mesa','Escrivaninha','Cadeira','Planta') else 0)); rnd=random.Random(idx*7+1)
        for o in PQ[N]:
            if '_terra' in o.name and n%2: pass
            ob=poe(o,m@up@o.matrix_world); n+=1
            if o.name.startswith('Fixo_'): rb(rw,ob,'PASSIVE','MESH'); continue
            d=(ob.location-c); d.z=0; d=d.normalized() if d.length>.01 else Vector((rnd.uniform(-1,1),rnd.uniform(-1,1),0))
            f=dict(Mesa=1.5,Escrivaninha=1.4,Computador=1.9,Telefone=1.6,Tv=.9,Cadeira=1.6,Planta=.9)[N]; v=d*f*rnd.uniform(.4,1.2)+Vector((rnd.uniform(-.6,.6),rnd.uniform(-.9,.3),rnd.uniform(.2,1.7)))
            if N=='Tv': v=Vector((rnd.uniform(-.7,.7),-rnd.uniform(.4,1.7),rnd.uniform(-.2,.5)))
            solta(rw,ob,v,o.name+str(idx))
    for i,(N,m) in enumerate(DECO):
        if N in('Relogio','Extintor'): poe(O[N],m); continue
        ob=poe(O[N],m); solta(rw,ob,(random.uniform(-1,1),-1.2,1),i)
    print('PECAS',n,flush=True)
    for f in range(1,168): bpy.context.scene.frame_set(f)
l=bpy.data.lights.new('s','SUN'); l.energy=8; l.color=(1,.82,.58); l.angle=.02; o=O.new('s',l); bpy.context.scene.collection.objects.link(o); o.rotation_euler=Vector((-.5,-1.35,-1.15)).to_track_quat('-Z','Y').to_euler()
for x in(-3,3):
    for y in(-1.6,2.0): area((x,y,2.9),(x,y,0),1.0,62,(1,.88,.7))
area((0,-4.2,2.4),(0,1,.8),1.8,130,(1,.9,.76))
camera((.0,-4.25,1.68),(0,1.2,1.02),19.5); render(W,H,SPP); foto(AQUI+f'/sala_{modo}.png')
