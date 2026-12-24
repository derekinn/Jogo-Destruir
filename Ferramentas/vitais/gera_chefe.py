# modela o chefe, prende no esqueleto e guarda em chefe.blend.  uso: gera_chefe.py pasta
import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy,math; bpy.ops.wm.read_factory_settings(use_empty=True)
from base import *; import base,chefe as K; from chefe import *
OUT=sys.argv[1]; os.makedirs(OUT,exist_ok=True)
partes=[]
def obj(nome,v,t,cor,pesos,suave=True,tri=None):
    """pesos: funcao P -> (ossos, matriz)"""
    v=np.asarray(v,float); t=np.asarray(t); vol=np.einsum('ij,ij->i',v[t[:,0]],np.cross(v[t[:,1]],v[t[:,2]])).sum()
    if vol<0: t=t[:,::-1]                                   # face para fora: o Unity nao desenha o avesso
    me=bpy.data.meshes.new(nome); me.from_pydata([tuple(p) for p in v],[],[tuple(int(i) for i in f) for f in t]); o=bpy.data.objects.new(nome,me); bpy.context.scene.collection.objects.link(o)
    if tri and len(me.polygons)>tri: m=o.modifiers.new('d','DECIMATE'); m.ratio=tri/len(me.polygons); m.use_symmetry=False; o=baked(o)
    me=o.data; me.materials.clear(); me.materials.append(mat(COR[cor])); [setattr(p,'use_smooth',suave) for p in me.polygons]
    P=np.array([p.co for p in me.vertices]); os_,W=pesos(P)
    for i,b in enumerate(os_):
        g=o.vertex_groups.new(name=b)
        for j in np.nonzero(W[:,i])[0]: g.add([int(j)],float(W[j,i]),'REPLACE')
    partes.append(o); return o
def rigido(b): return lambda P: ([b],np.ones((len(P),1)))
def forma(nome,F,lo,hi,passo,cor,tri,maciez=.022): v,t=malha(F,lo,hi,passo); return obj(nome,v,t,cor,lambda P:F.pesos(P,maciez),tri=tri)
def junta_f(*fs): return lambda P: np.min([f(P) for f in fs],axis=0)
C='Cabeca'; H=cabeca()
forma('cabeca',H,(-.13,-.16,1.45),(.13,.15,1.88),.0036,'pele',4200)
hc=cabelo(); v,t=malha(hc,(-.13,-.16,1.60),(.13,.16,1.97),.0036); obj('cabelo',v,t,'cabelo',rigido(C),tri=3000)
CA=camisa()
def pesos_camisa(P):
    # do meio da manga para baixo o pano segue so o braco: assim manga, barra e pele andam juntas
    os_,W=CA.pesos(P,.03); os_=list(os_); sv=lambda a,b,x: (lambda t: t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
    for s in(1,-1):
        A,B=lado('Braco',s),lado('Antebraco',s); D=B-A; t=((P-A)@D)/(D@D); f=(sv(.12,.46,t)*sv(.030,.008,np.abs(cap(A,A+D*.75,.080,.0815)(P))))[:,None]; alvo=np.zeros_like(W); alvo[:,os_.index('Braco'+SFX[s])]=1; W=W*(1-f)+alvo*f
    W[W<.02]=0; corte=-np.sort(-W,axis=1)[:,3][:,None]; W[W<corte]=0; return os_,W/W.sum(1,keepdims=True)
v,t=malha(CA,(-.42,-.22,.86),(.42,.24,1.62),.0062); obj('camisa',v,t,'camisa',pesos_camisa,tri=4200)
forma('barras',dobras(),(-.42,-.19,.87),(.42,.20,1.42),.0036,'camisa2',1500,.03)
forma('gola',gola(),(-.11,-.11,1.49),(.11,.12,1.61),.0036,'camisa2',700)
for s in(1,-1):
    x0,x1=sorted((s*.18,s*.56)); forma('braco'+SFX[s],braco(s),(x0,-.14,.83),(x1,.12,1.52),.0040,'pele',2300,.024)
    x0,x1=sorted((s*.02,s*.22)); forma('tenis'+SFX[s],tenis(s),(x0,-.21,.0),(x1,.12,.14),.0040,'tenis',900); forma('sola'+SFX[s],tenis(s,True),(x0-.01,-.22,-.01),(x1+.01,.13,.05),.0040,'sola',500)
forma('calca',calca(),(-.24,-.18,.06),(.24,.22,1.10),.0062,'jeans',3000,.03)
forma('barra',barra(),(-.20,-.08,.08),(.20,.12,.125),.0036,'jeans2',700)
# rosto
def bola(nome,c,r,cor,n=16,ach=(1,1,1),corte=None):
    bm=bmesh.new(); bmesh.ops.create_uvsphere(bm,u_segments=n,v_segments=n//2+2,radius=1); 
    if corte: bmesh.ops.bisect_plane(bm,geom=bm.verts[:]+bm.edges[:]+bm.faces[:],plane_co=(0,0,0),plane_no=corte,clear_inner=True)
    me=bpy.data.meshes.new('x'); bm.to_mesh(me); bm.free(); v=np.array([p.co for p in me.vertices])*r*V(*ach)+V(*c); t=[]
    for p in me.polygons: q=list(p.vertices); t+=[(q[0],q[i],q[i+1]) for i in range(1,len(q)-1)]
    bpy.data.meshes.remove(me); return obj(nome,v,t,cor,rigido(C))
for s in(1,-1):
    e=V(s*.0365,-.0895,1.7215); olho=e+V(-s*.0005,-.0012,0)
    bola('olho'+SFX[s],e,.0182,'olho',20); bola('iris'+SFX[s],e+V(-s*.0005,-.0106,0),.0096,'iris',16,(1,.95,1)); bola('pupila'+SFX[s],e+V(-s*.0005,-.0152,0),.0056,'preto',12); bola('brilho'+SFX[s],e+V(.0030,-.0196,.0036),.0019,'olho',8)
    bola('palpebra'+SFX[s],e,.0200,'pele',20,corte=tuple((rx(-22)@ry(s*9))@V(0,0,1)))
    # sobrancelha grossa, um pouco baixa no meio: cara de convencido
    xs=np.array([.0135,.027,.043,.058,.069])*s; zs=np.array([1.7445,1.7515,1.7575,1.7550,1.7470]); r=[.0062,.0072,.0070,.0055,.0034]; ys=frente(H,xs,zs)-.0015
    S_=Forma(.004); [S_.mais(C,cap((xs[i],ys[i],zs[i]),(xs[i+1],ys[i+1],zs[i+1]),r[i],r[i+1])) for i in range(4)]
    lo=V(xs.min(),ys.min(),zs.min())-.012; hi=V(xs.max(),ys.max(),zs.max())+.012; v,t=malha(S_,lo,hi,.0021); obj('sobrancelha'+SFX[s],v,t,'cabelo',rigido(C),tri=320)
# sorriso: duas folhas que acompanham o rosto, a boca escura e os dentes na frente dela
def folha(nome,cor,larg,cima,baixo,sai,nu=20,nv=5):
    u=np.linspace(-1,1,nu+1); v=[]; t=[]
    for j in range(nv+1):
        k=j/nv; x=u*larg; z=cima(u)*(1-k)+baixo(u)*k; v+=list(np.stack([x,frente(H,x,z)-sai,z],1))
    w=nu+1
    for j in range(nv):
        for i in range(nu): a=j*w+i; t+=[(a,a+w,a+1),(a+1,a+w,a+w+1)]
    return obj(nome,v,t,cor,rigido(C))
canto=lambda u: .0075*u*u+.0016*u      # os cantos sobem; um sobe mais que o outro
folha('boca','boca',.0335,lambda u:1.6545+canto(u)+.0012*(1-u*u),lambda u:1.6545+canto(u)-.0155*(1-u*u)**.8,.0016)
folha('dentes','olho',.0300,lambda u:1.6540+canto(u)*.93,lambda u:1.6540+canto(u)*.93-.0098*np.maximum(1-u*u,0)**.7,.0032)
def labio(nome,f,larg,r):
    u=np.linspace(-1,1,9); x=u*larg; z=f(u); y=frente(H,x,z)-.0005; L=Forma(.002)
    for i in range(8): ra,rb=[r*(.45+.55*(1-u[j]**2)) for j in(i,i+1)]; L.mais(C,cap((x[i],y[i],z[i]),(x[i+1],y[i+1],z[i+1]),ra,rb))
    v,t=malha(L,V(x.min(),y.min(),z.min())-.01,V(x.max(),y.max(),z.max())+.01,.0019); obj(nome,v,t,'labio',rigido(C),tri=360)
labio('labio_cima',lambda u:1.6562+canto(u)+.0014*(1-u*u),.0345,.0036); labio('labio_baixo',lambda u:1.6530+canto(u)-.0165*(1-u*u)**.8,.0315,.0046)
# junta tudo e prende no esqueleto
corpo=junta(partes,'Chefe_corpo'); corpo.data.name='Chefe_corpo'
a=bpy.data.armatures.new('Esqueleto'); arm=bpy.data.objects.new('Esqueleto',a); bpy.context.scene.collection.objects.link(arm); sel([arm]); bpy.ops.object.mode_set(mode='EDIT')
def osso(n,p,q,pai=None):
    b=a.edit_bones.new(n); b.head=tuple(p); b.tail=tuple(q); b.roll=0; b.parent=a.edit_bones[pai] if pai else None; return b
osso('Raiz',(0,0,0),(0,0,.2)).use_deform=False; osso('Quadril',J['Quadril'],J['Coluna'],'Raiz'); osso('Coluna',J['Coluna'],J['Peito'],'Quadril'); osso('Peito',J['Peito'],J['Pescoco'],'Coluna'); osso('Pescoco',J['Pescoco'],J['Cabeca'],'Peito'); osso('Cabeca',J['Cabeca'],J['Topo'],'Pescoco')
for s in(1,-1):
    S=SFX[s]; osso('Ombro'+S,lado('Ombro',s),lado('Braco',s),'Peito'); osso('Braco'+S,lado('Braco',s),lado('Antebraco',s),'Ombro'+S); osso('Antebraco'+S,lado('Antebraco',s),lado('Mao',s),'Braco'+S); osso('Mao'+S,lado('Mao',s),lado('Dedos',s),'Antebraco'+S)
    osso('Coxa'+S,lado('Coxa',s),lado('Canela',s),'Quadril'); osso('Canela'+S,lado('Canela',s),lado('Pe',s),'Coxa'+S); osso('Pe'+S,lado('Pe',s),lado('Ponta',s),'Canela'+S)
bpy.ops.object.mode_set(mode='OBJECT')
m=corpo.modifiers.new('Esqueleto','ARMATURE'); m.object=arm
tri=len(corpo.data.polygons); vs=np.array([p.co for p in corpo.data.vertices]); print('CHEFE tri',tri,'verts',len(vs),'materiais',[x.name for x in corpo.data.materials],'min',vs.min(0).round(3),'max',vs.max(0).round(3))
sem=[p.index for p in corpo.data.vertices if abs(sum(g.weight for g in p.groups)-1)>.01 or len(p.groups)>4]; print('vertices com peso errado',len(sem))
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/chefe.blend')
