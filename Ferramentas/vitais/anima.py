# animacoes do chefe.  uso: anima.py pasta [destino.fbx]   -> pasta/chefe_anim.blend e o FBX
import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy,math; from mathutils import Matrix,Vector
from chefe import *
OUT=sys.argv[1]; bpy.ops.wm.open_mainfile(filepath=OUT+'/chefe.blend'); sc=bpy.context.scene; sc.render.fps=30; arm=bpy.data.objects['Esqueleto']; corpo=bpy.data.objects['Chefe_corpo']
VEL=1.9                       # metros por segundo que o passo do Andar cobre: o BossBrain usa o mesmo numero
R0={b.name:np.array(b.matrix_local) for b in arm.data.bones}; PAI={b.name:(b.parent.name if b.parent else None) for b in arm.data.bones}; ORDEM=[b.name for b in arm.data.bones]
def base3(d,polo): d=d/np.linalg.norm(d); p=polo-d*(polo@d); p/=np.linalg.norm(p); return np.stack([d,p,np.cross(d,p)],1)
FR=V(0,-1,0); TR=V(0,1,0)
# ---- pose: angulos em graus. x>0 = para a frente. Braco: (frente, abre, gira, cotovelo). Pe: (x, y, z do tornozelo, ponta para cima)
PADRAO=dict(quad=(0,0,-.012),qrot=(0,0,0),col=(0,0,0),pei=(0,0,0),cab=(0,0,0),omb=(0,0),bE=(4,14,0,22),bD=(4,14,0,22),mE=(0,0),mD=(0,0),pE=(.125,.0,.088,0),pD=(-.125,.0,.088,0),jE=(.10,-1,0),jD=(-.10,-1,0),vira=(8,-8))
def eul(r): return rz(r[2])@ry(r[1])@rx(r[0])          # (inclina para a frente, tomba para o lado, gira)
def resolve(p):
    """devolve a transformacao de cada osso em relacao ao repouso: (R, cabeca nova)"""
    D={}
    def poe(b,R,h): D[b]=(R,h)
    def leva(pai,pt): R,h=D[pai]; return h+R@(pt-JH[pai])
    poe('Raiz',np.eye(3),V(0,0,0)); poe('Quadril',eul(p['qrot']),J['Quadril']+V(*p['quad']))
    for b,k in(('Coluna','col'),('Peito','pei')): pai=PAI[b]; poe(b,D[pai][0]@eul(p[k]),leva(pai,JH[b]))
    c=V(*p['cab']); poe('Pescoco',D['Peito'][0]@eul(c*.4),leva('Peito',JH['Pescoco'])); poe('Cabeca',D['Pescoco'][0]@eul(c*.6),leva('Pescoco',JH['Cabeca']))
    for s,L in((1,'E'),(-1,'D')):
        S='_'+L; fr,ab,gi,co=p['b'+L]; o=p['omb'][0 if s>0 else 1]
        sobe=max(0,fr-75)*.26+max(0,ab-50)*.2; Ro=D['Peito'][0]@rz(-s*o*.5)@ry(-s*sobe); poe('Ombro'+S,Ro,leva('Peito',JH['Ombro'+S]))
        G=rx(-fr)@ry(-s*ab)@rz(-s*gi); du=G@V(0,0,-1); pu=G@TR; Gf=G@rx(-co); df=Gf@V(0,0,-1); pf=Gf@TR
        A,B,M,De=[lado(n,s) for n in('Braco','Antebraco','Mao','Dedos')]
        Ru=Ro@base3(du,pu)@base3(B-A,TR).T; poe('Braco'+S,Ru,leva('Ombro'+S,A)); Rf=Ro@base3(df,pf)@base3(M-B,TR).T; poe('Antebraco'+S,Rf,leva('Braco'+S,B))
        d,g=p['m'+L]; Rm=Ro@base3(df,pf)@rz(0)@base3(V(1,0,0),V(0,1,0)).T; eixo=base3(M-B,TR); Rm=Rf@eixo@np.array(Matrix.Rotation(math.radians(g)*s,3,'X'))@np.array(Matrix.Rotation(math.radians(d),3,'Z'))@eixo.T; poe('Mao'+S,Rm,leva('Antebraco'+S,M))
        # perna: joelho pela posicao do tornozelo
        q=leva('Quadril',JH['Coxa'+S]); x,y,z,po=p['p'+L]; t=V(x,y,z); polo=V(*p['j'+L]); H,K,T=[lado(n,s) for n in('Coxa','Canela','Pe')]; a=np.linalg.norm(K-H); b=np.linalg.norm(T-K); v=t-q; d=min(np.linalg.norm(v),(a+b)*.9995); u=v/np.linalg.norm(v); t=q+u*d
        ca=(a*a+d*d-b*b)/(2*a*d); w=polo-u*(polo@u); w/=np.linalg.norm(w); k=q+u*a*ca+w*a*math.sqrt(max(0,1-ca*ca))
        poe('Coxa'+S,base3(k-q,polo)@base3(K-H,FR).T,q); poe('Canela'+S,base3(t-k,polo)@base3(T-K,FR).T,k); poe('Pe'+S,rz(p['vira'][0 if s>0 else 1])@rx(-po),t)
    return D
JH={b:R0[b][:3,3] for b in ORDEM}
def matriz(R,h,rep): M=np.eye(4); M[:3,:3]=R; M[:3,3]=h-R@rep; return M
def mistura(a,b,t): return {k:tuple(np.array(a[k],float)*(1-t)+np.array(b[k],float)*t) for k in a}
def suave(t): return t*t*(3-2*t)
def chaves(lista):
    """lista de (quadro, pose, jeito): jeito 's' suave, 'r' arranca devagar e chega rapido, 'f' chega freando"""
    J_={'s':suave,'r':lambda t:t**2.2,'f':lambda t:1-(1-t)**2.4,'l':lambda t:t}
    def f(q):
        for (q0,a,_),(q1,b,j) in zip(lista,lista[1:]):
            if q<=q1: return mistura(a,b,J_[j]((q-q0)/(q1-q0)))
        return lista[-1][1]
    return f
def P(base=None,**k): d=dict(base or PADRAO); d.update(k); assert set(d)==set(PADRAO),set(d)-set(PADRAO); return d
relat={}
def acao(nome,f,n,ciclo=False):
    a=bpy.data.actions.new(nome); a.use_fake_user=True; arm.animation_data_create(); arm.animation_data.action=a; ant={}; chao=[]
    for q in range(n+1):
        D=resolve(f(q%n if ciclo else q)); M={b:matriz(R,h,JH[b]) for b,(R,h) in D.items()}
        for b in ORDEM:
            pai=PAI[b]; L=np.linalg.inv(R0[b])@(np.linalg.inv(M[pai]) if pai else np.eye(4))@M[b]@R0[b]; L=Matrix(L.tolist()); pb=arm.pose.bones[b]; pb.rotation_mode='QUATERNION'; r=L.to_quaternion()
            if b in ant and ant[b].dot(r)<0: r.negate()
            ant[b]=r; pb.rotation_quaternion=r; pb.keyframe_insert('rotation_quaternion',frame=q)
            if b in('Raiz','Quadril'): pb.location=L.to_translation(); pb.keyframe_insert('location',frame=q)
    relat[nome]=n; return a
# ---------------------------------------------------------------- Parado: respira, bracos abertos de quem malha
def parado(q):
    a=math.sin(q/60*2*math.pi); b=math.sin(q/60*2*math.pi-1.1)
    return P(quad=(.004*b,.0,-.014-.004*a),pei=(-3-1.6*a,0,0),cab=(3+1.2*b,1.2*b,0),omb=(2*a,2*a),bE=(2+1.5*b,17+1.8*a,0,26+3*a),bD=(2-1.5*b,17+1.8*a,0,26+3*a))
# ---------------------------------------------------------------- Andar: 24 quadros, passada larga
N=24; AP=.58; PASSO=VEL*N/30*AP
def pe(f,x):
    f%=1
    if f<AP:
        u=f/AP; y=-PASSO/2+PASSO*u; po=22*(1-u/.14) if u<.14 else 0; z=.088+(.020*(1-u/.14) if u<.14 else 0)
        if u>.68: k=(u-.68)/.32; po=-34*suave(k); z=.088+.072*suave(k)
    else:
        u=(f-AP)/(1-AP); s=suave(u); y=PASSO/2-PASSO*s; po=-34*(1-s)-26*math.sin(math.pi*min(1,u*1.6))*(1-u)+22*suave(u); z=.088+.072*(1-u)**1.5+.105*math.sin(math.pi*u)+.020*u
    return (x,y-.02,z,po)
def andar(q):
    f=q/N; w=2*math.pi*f; c=math.cos(w); s2=math.cos(2*w-.5)      # c=1: pe esquerdo na frente
    return P(quad=(.016*math.sin(w+.3),-.01,-.052-.020*s2),qrot=(5,-2.5*math.sin(w+.2),-8*c),col=(1,1.5*math.sin(w),4*c),pei=(1,1.5*math.sin(w),12*c),cab=(-5,0,-8*c),omb=(0,0),
             bE=(-4-26*c,15,0,34-14*c),bD=(-4+26*c,15,0,34+14*c),pE=pe(f,.100),pD=pe(f+.5,-.100),vira=(6,-6))
# ---------------------------------------------------------------- Socar: 24 quadros, acerta no 11
G_=P(quad=(0,-.02,-.05),qrot=(4,0,-14),pei=(4,0,-6),cab=(-4,0,20),bE=(48,16,-10,104),bD=(30,20,-6,112),pE=(.13,-.17,.088,0),pD=(-.13,.17,.10,-10))
S1=P(G_,quad=(-.03,.06,-.075),qrot=(0,0,-26),col=(0,0,-8),pei=(-2,0,-16),cab=(-2,0,46),omb=(6,-14),bE=(62,14,-10,92),bD=(-24,34,0,118),pD=(-.13,.19,.092,-4))
S2=P(G_,quad=(.02,-.15,-.085),qrot=(10,0,16),col=(4,0,8),pei=(4,0,18),cab=(-12,0,-38),omb=(-8,12),bE=(26,24,-10,116),bD=(88,40,0,6),mD=(0,60),pE=(.13,-.26,.088,0),pD=(-.12,.20,.150,-34))
def mira(p,L,alvo):
    """acha frente e abertura do braco para o punho passar pelo alvo (x,z)"""
    from scipy.optimize import minimize
    f0,a0,g,c=p['b'+L]; s=1 if L=='E' else -1; JD=lado('Dedos',s)
    def onde(v): R,h=resolve(P(p,**{'b'+L:(v[0],v[1],g,c)}))['Mao_'+L]; return h+R@(JD-JH['Mao_'+L])
    r=minimize(lambda v: (onde(v)[0]-alvo[0])**2+(onde(v)[2]-alvo[1])**2,(f0,a0),method='Nelder-Mead',options=dict(xatol=.05,fatol=1e-7)); q=P(p,**{'b'+L:(float(r.x[0]),float(r.x[1]),g,c)}); print('PUNHO',L,onde(r.x).round(2),'angulos',r.x.round(1)); return q
S2=mira(S2,'D',(-.03,1.36))
socar=chaves([(0,PADRAO,'s'),(7,S1,'s'),(11,S2,'r'),(14,P(S2,quad=(.02,-.14,-.09)),'f'),(24,PADRAO,'s')])
# ---------------------------------------------------------------- Arremessar: 36 quadros, solta no 22
A1=P(quad=(0,.05,-.24),qrot=(38,0,0),col=(14,0,0),pei=(12,0,0),cab=(-34,0,0),bE=(66,8,0,30),bD=(66,8,0,30),pE=(.15,-.06,.088,0),pD=(-.15,.04,.088,0))
A2=P(quad=(0,.05,-.045),qrot=(-6,0,0),col=(-8,0,0),pei=(-14,0,0),cab=(16,0,0),bE=(152,10,0,48),bD=(152,10,0,48),pE=(.14,-.10,.088,0),pD=(-.14,.10,.088,0))
A3=P(quad=(0,-.10,-.10),qrot=(18,0,0),col=(12,0,0),pei=(16,0,0),cab=(-30,0,0),bE=(98,10,0,10),bD=(98,10,0,10),pE=(.14,-.22,.088,0),pD=(-.14,.16,.135,-28))
A4=P(A3,quad=(0,-.10,-.13),qrot=(28,0,0),bE=(48,12,0,18),bD=(48,12,0,18))
arremessar=chaves([(0,PADRAO,'s'),(9,A1,'s'),(17,A2,'s'),(19,P(A2,pei=(-18,0,0)),'l'),(22,A3,'r'),(26,A4,'f'),(36,PADRAO,'s')])
# ---------------------------------------------------------------- Cair: 32 quadros, acaba deitado de costas
C1=P(quad=(0,.07,-.06),qrot=(-14,0,0),col=(-8,0,0),pei=(-14,0,8),cab=(-12,0,0),bE=(58,40,0,36),bD=(46,46,0,30),pE=(.13,-.08,.10,14),pD=(-.13,.05,.088,0))
C2=P(quad=(0,.34,-.42),qrot=(-42,0,0),col=(4,0,0),pei=(6,0,0),cab=(26,0,0),bE=(30,62,0,24),bD=(30,62,0,24),pE=(.16,-.20,.10,12),pD=(-.16,-.12,.10,10))
C3=P(quad=(0,.50,-.812),qrot=(-90,0,0),col=(2,0,0),pei=(3,0,0),cab=(2,4,10),omb=(0,0),bE=(-2,72,0,22),bD=(-6,58,0,46),pE=(.17,-.13,.092,4),pD=(-.20,-.30,.100,34),jE=(.30,-.5,1),jD=(-.55,-.4,1),vira=(12,-22))
C4=P(C3,quad=(0,.50,-.785),cab=(14,2,4),pei=(8,0,0),bE=(10,68,0,26),bD=(6,56,0,46))
cair=chaves([(0,PADRAO,'s'),(6,C1,'f'),(13,C2,'r'),(19,C3,'r'),(23,C4,'f'),(28,C3,'r'),(32,C3,'l')])
# ---------------------------------------------------------------- Levantar: 40 quadros, senta, agacha e fica de pe
L1=P(quad=(0,.46,-.80),qrot=(-34,0,0),col=(16,0,0),pei=(18,0,0),cab=(16,0,0),bE=(-30,26,0,18),bD=(-30,26,0,18),pE=(.17,-.08,.088,0),pD=(-.17,-.14,.088,0),jE=(.3,-.6,1),jD=(-.3,-.6,1),vira=(12,-14))
L2=P(quad=(0,.10,-.50),qrot=(44,0,0),col=(12,0,0),pei=(8,0,0),cab=(-34,0,0),bE=(62,14,0,20),bD=(62,14,0,20),pE=(.16,-.05,.088,0),pD=(-.16,.02,.088,0),jE=(.35,-1,0),jD=(-.35,-1,0),vira=(14,-14))
levantar=chaves([(0,C3,'s'),(13,L1,'s'),(24,L2,'s'),(36,P(cab=(8,0,0)),'s'),(40,PADRAO,'s')])
acoes=[acao('Parado',parado,60,True),acao('Andar',andar,N,True),acao('Socar',socar,24),acao('Arremessar',arremessar,36),acao('Cair',cair,32),acao('Levantar',levantar,40)]
# cada animacao vira uma faixa: o exportador faz um clipe por faixa
arm.animation_data.action=None
for a in acoes: t=arm.animation_data.nla_tracks.new(); t.name=a.name; s=t.strips.new(a.name,0,a); s.name=a.name
bpy.ops.wm.save_as_mainfile(filepath=OUT+'/chefe_anim.blend')
if len(sys.argv)>2:
    for pb in arm.pose.bones: pb.rotation_quaternion=(1,0,0,0); pb.location=(0,0,0)
    bpy.ops.object.select_all(action='DESELECT'); arm.select_set(True); corpo.select_set(True); bpy.context.view_layer.objects.active=arm
    bpy.ops.export_scene.fbx(filepath=sys.argv[2],use_selection=True,apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',bake_space_transform=False,use_mesh_modifiers=False,mesh_smooth_type='OFF',add_leaf_bones=False,use_armature_deform_only=False,
        bake_anim=True,bake_anim_use_all_bones=True,bake_anim_use_nla_strips=True,bake_anim_use_all_actions=False,bake_anim_force_startend_keying=True,bake_anim_step=1,bake_anim_simplify_factor=0,object_types={'ARMATURE','MESH'})
    # o exportador grava o caminho do arquivo .blend: troca por um nome neutro do mesmo tamanho
    d=open(sys.argv[2],'rb').read(); cam=bpy.data.filepath.encode(); d=d.replace(cam,b'chefe.blend'.ljust(len(cam))); open(sys.argv[2],'wb').write(d); assert not any(x in d for x in(b'/home/',b'/tmp/',b'claude',b'/root/')),'sobrou caminho no FBX'
print('ACOES',relat,'PASSO',round(PASSO,3))
