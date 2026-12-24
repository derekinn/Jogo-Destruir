# O chefe: corpo em formas que se fundem (SDF), esqueleto e pesos. Frente = -Y, esquerda dele = +X, metros.
import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import numpy as np, math
from skimage.measure import marching_cubes
V=lambda *a: np.array(a,float)
COR=dict(pele='E3AE88',labio='C9826A',camisa='2AA04A',camisa2='21863D',jeans='4A7AA6',jeans2='38618A',cabelo='2C211D',tenis='F1EEE6',sola='C9CDD1',olho='F7F4EC',iris='5F7A5A',preto='17191D',boca='6E2A2A')
# ---------------------------------------------------------------- formas: cada uma devolve a distancia ate a superficie
def cap(a,b,ra,rb=None,ach=None):
    """capsula que afina de ra para rb; ach=(x,y,z) achata os eixos"""
    a,b=V(*a),V(*b); rb=ra if rb is None else rb; s=V(1,1,1) if ach is None else V(*ach)
    def f(P):
        p=(P-a)/s; d=(b-a)/s; t=np.clip(p@d/max(d@d,1e-9),0,1); return (np.linalg.norm(p-t[:,None]*d,axis=1)-(ra+(rb-ra)*t))*s.min()
    return f
def eli(c,r,rot=None):
    c,r=V(*c),V(*r); R=np.eye(3) if rot is None else rot
    def f(P):
        p=(P-c)@R; k0=np.linalg.norm(p/r,axis=1); k1=np.linalg.norm(p/r**2,axis=1); return np.where(k1>1e-9,k0*(k0-1)/np.maximum(k1,1e-9),-r.min())
    return f
def caixa(c,h,r,rot=None):
    c,h=V(*c),V(*h)-r; R=np.eye(3) if rot is None else rot
    def f(P):
        q=np.abs((P-c)@R)-h; return np.linalg.norm(np.maximum(q,0),axis=1)+np.minimum(q.max(1),0)-r
    return f
def anel(c,R_,r,n=(0,0,1),ach=(1,1)):
    c=V(*c); n=V(*n)/np.linalg.norm(n); u=V(1,0,0)-n*n[0]; u/=np.linalg.norm(u); w=np.cross(n,u)
    def f(P):
        p=P-c; return np.hypot(np.hypot(p@u/ach[0],p@w/ach[1])-R_,p@n)-r
    return f
def rx(g): a=math.radians(g); return np.array([[1,0,0],[0,math.cos(a),-math.sin(a)],[0,math.sin(a),math.cos(a)]])
def ry(g): a=math.radians(g); return np.array([[math.cos(a),0,math.sin(a)],[0,1,0],[-math.sin(a),0,math.cos(a)]])
def rz(g): a=math.radians(g); return np.array([[math.cos(a),-math.sin(a),0],[math.sin(a),math.cos(a),0],[0,0,1]])
def smin(a,b,k): h=np.maximum(k-np.abs(a-b),0)/k; return np.minimum(a,b)-h*h*k*.25
def smax(a,b,k): return -smin(-a,-b,k)
def cortada(f,p,n,k):
    n=V(*n)/np.linalg.norm(V(*n)); p=V(*p); return lambda P: smax(f(P),(P-p)@n,k)
class Forma:
    """soma de formas com osso; corte = lista de meio-espacos (ponto, normal para fora)"""
    def __init__(s,k): s.k=k; s.itens=[]; s.cortes=[]; s.tira=[]
    def mais(s,osso,f,k=None): s.itens.append((osso,f,s.k if k is None else k)); return s
    def __call__(s,P):
        d=None
        for _,f,k in s.itens: e=f(P); d=e if d is None else smin(d,e,k)
        for f,k in s.tira: d=smax(d,-f(P),k)
        for p,n,k in s.cortes: n=V(*n)/np.linalg.norm(n); d=smax(d,(P-V(*p))@n,k)
        return d
    def pesos(s,P,maciez):
        ossos=sorted({o for o,_,_ in s.itens}); D=np.stack([np.min([f(P) for o2,f,_ in s.itens if o2==o],axis=0) for o in ossos],1)
        W=np.exp(-(D-D.min(1,keepdims=True))/maciez); W[W<.02]=0
        corte=-np.sort(-W,axis=1)[:,min(3,W.shape[1]-1)][:,None]; W[W<corte]=0; return ossos,W/W.sum(1,keepdims=True)
def malha(f,lo,hi,passo):
    lo,hi=V(*lo),V(*hi); n=np.ceil((hi-lo)/passo).astype(int)+1; ax=[lo[i]+passo*np.arange(n[i]) for i in range(3)]
    G=np.stack(np.meshgrid(*ax,indexing='ij'),-1).reshape(-1,3); d=np.concatenate([f(g) for g in np.array_split(G,max(1,len(G)//400000))]).reshape(n)
    v,t,_,_=marching_cubes(d,0,spacing=(passo,)*3); return v+lo,t[:,::-1]
# ---------------------------------------------------------------- juntas (lado esquerdo; o direito e espelho)
J=dict(Quadril=(0,.01,.95),Coluna=(0,.012,1.08),Peito=(0,.015,1.25),Pescoco=(0,.022,1.52),Cabeca=(0,.012,1.62),Topo=(0,.012,1.9),
 Ombro=(.05,.012,1.46),Braco=(.212,.012,1.440),Antebraco=(.345,.016,1.188),Mao=(.450,-.012,.956),Dedos=(.488,-.022,.869),
 Coxa=(.098,.008,.925),Canela=(.106,-.004,.505),Pe=(.112,.018,.088),Ponta=(.125,-.13,.03))
J={k:V(*v) for k,v in J.items()}
def lado(n,s): return J[n]*V(s,1,1)
SFX={1:'_E',-1:'_D'}
# ---------------------------------------------------------------- cabeca
def cranio(P): return smin(eli((0,.014,1.752),(.099,.119,.110))(P),eli((0,-.012,1.69),(.083,.094,.10))(P),.05)
def cabeca():
    F=Forma(.03); C='Cabeca'
    F.mais(C,eli((0,.014,1.752),(.099,.119,.110))).mais(C,eli((0,-.012,1.69),(.083,.094,.10)),.05).mais(C,cap((-.030,-.042,1.637),(.030,-.042,1.637),.041),.045)
    F.mais(C,eli((0,-.088,1.614),(.03,.022,.021)),.03)
    for s in(1,-1):
        F.mais(C,cap((s*.064,.0,1.668),(s*.032,-.06,1.624),.028),.035).mais(C,eli((s*.053,-.066,1.69),(.03,.026,.023)),.03)
        F.mais(C,cap((s*.058,-.086,1.752),(s*.014,-.104,1.746),.0125),.022)
        F.mais(C,eli((s*.105,.020,1.712),(.0115,.023,.036),rz(-s*28)@ry(s*12)),.008).mais(C,cap((s*.0975,.012,1.69),(s*.1,.008,1.684),.009),.008)
        F.mais(C,eli((s*.0125,-.114,1.682),(.0115,.012,.0095)),.009)
    F.mais(C,cap((0,-.104,1.742),(0,-.125,1.694),.0085,.0125),.016).mais(C,eli((0,-.127,1.689),(.0135,.0125,.0115)),.01)
    F.tira=[(eli((s*.037,-.122,1.722),(.021,.02,.0145)),.016) for s in(1,-1)]
    F.mais('Pescoco',cap((0,.014,1.47),(0,.018,1.63),.060,.060),.03)
    return F
def frente(F,x,z):
    """y da pele vista de frente, em (x,z)"""
    x=np.atleast_1d(x).astype(float); z=np.atleast_1d(z).astype(float); y=np.full(len(x),-.2)
    for _ in range(60): y+=np.clip(F(np.stack([x,y,z],1)),-.02,.02)*.8
    return y
def cabelo():
    zh_a=np.radians([0,30,50,60,70,80,92,106,120,140,180]); zh=[1.815,1.812,1.800,1.780,1.735,1.712,1.752,1.752,1.700,1.655,1.640]
    M=[]; rng=np.random.default_rng(7); n=9
    for i in range(n):          # mechas: nascem na testa, sobem e caem para tras e para a esquerda dele
        u=i/(n-1)*2-1; x=-u*.070; m=1-u*u; j=rng.uniform(-1,1,(3,3))*V(.004,.004,.005)
        a=V(x,-.090+.30*abs(x),1.822-.10*abs(x)); b=V(x+.004,-.112+.42*abs(x),1.848+.010*m); c=V(x+.016,-.086+.30*abs(x),1.872+.024*m+.006*u)+j[0]; e=V(x+.026,-.022+.1*abs(x),1.880+.020*m)+j[1]; g=V(x*.95+.020,.052,1.866+.006*m)+j[2]; h=V(x*.75+.008,.104,1.812)
        M+=[(a,b,.0125,.0165),(b,c,.0165,.0165),(c,e,.0165,.0160),(e,g,.0160,.0135),(g,h,.0135,.0070)]
    def f(P):
        ang=np.abs(np.arctan2(P[:,0],-(P[:,1]-.014))); h=np.interp(ang,zh_a,zh); lados=np.clip((P[:,2]-1.70)/.12,0,1)
        d=smax(cranio(P)-(.0045+.0085*lados),(h-P[:,2])*.8,.007)
        d=smin(d,eli((.004,-.002,1.828),(.082,.100,.044))(P),.03)
        for p,q,r0,r1 in M: d=smin(d,cap(p,q,r0,r1)(P),.0055)
        return d
    return f
# ---------------------------------------------------------------- corpo
def camisa():
    F=Forma(.045); P_='Peito'
    F.mais(P_,eli((0,.020,1.330),(.182,.120,.20))).mais('Coluna',eli((0,.012,1.14),(.160,.114,.18)),.07).mais('Quadril',cap((0,.012,1.02),(0,.012,.84),.170,.191,(1,.77,1)),.06)
    F.mais(P_,cap((0,.016,1.44),(0,.016,1.535),.112,.066),.05)                                               # sobe ate a gola
    for s in(1,-1):
        S=SFX[s]
        F.mais(P_,caixa((s*.084,-.084,1.394),(.082,.040,.062),.036,rz(s*13)@rx(10)@ry(-s*8)),.030)           # peitoral largo e reto
        F.mais(P_,eli((s*.132,.045,1.325),(.078,.075,.15),ry(s*12)),.05)                                     # costas largas
        F.mais('Ombro'+S,cap((s*.055,.024,1.505),(s*.160,.014,1.462),.045,.056),.045)                        # trapezio
        A,B=lado('Braco',s),lado('Antebraco',s); D=B-A
        F.mais('Braco'+S,eli(A+V(s*.014,0,-.012),(.077,.080,.084)),.045).mais('Braco'+S,cortada(cap(A,A+D*.75,.080,.0815),A+D*.60,D,.006),.035)
    F.tira=[(cap((0,-.150,1.345),(0,-.150,1.43),.012),.030)]                                                 # vinco entre os peitorais
    F.cortes=[((0,0,.885),(0,0,-1),.008),((0,.016,1.543),(0,-.28,.96),.006)]
    return F
def dobras():
    """barra da camiseta, barra das mangas e gola"""
    G=Forma(.004).mais('Quadril',anel((0,.012,.894),.1880,.0065,ach=(1,.77)))
    for s in(1,-1):
        A,B=lado('Braco',s),lado('Antebraco',s); D=B-A; G.mais('Braco'+SFX[s],anel(A+D*.575,.0808,.0055,D/np.linalg.norm(D)))
    return G
def gola(): return Forma(.01).mais('Peito',anel((0,.016,1.543),.0725,.0105,(0,-.28,.96),(1,1.0)))
def braco(s):
    F=Forma(.03); S=SFX[s]; A,B,M,D=[lado(n,s) for n in('Braco','Antebraco','Mao','Dedos')]
    F.mais('Braco'+S,cap(A+(B-A)*.15,B,.066,.051)).mais('Braco'+S,eli(A+(B-A)*.62+V(0,-.020,0),(.046,.046,.088),ry(-s*28)),.03).mais('Braco'+S,eli(A+(B-A)*.62+V(0,.020,0),(.044,.042,.085),ry(-s*28)),.03)
    F.mais('Antebraco'+S,cap(B,M,.050,.0335)).mais('Antebraco'+S,eli(B+(M-B)*.28+V(s*.010,-.008,0),(.049,.053,.086),ry(-s*25)),.03)
    u=(D-M)/np.linalg.norm(D-M); w=V(0,-1,0)-u*(-u[1]); w/=np.linalg.norm(w); v=np.cross(u,w)*s; v=v if v[0]*s<0 else -v   # u: para os dedos, w: polegar, v: palma
    R=np.stack([u,v,w],1); L=lambda a,b,c: M+u*a+v*b+w*c; H='Mao'+S
    F.mais('Antebraco'+S,cap(M-u*.03,M,.0335,.031),.02).mais(H,caixa(L(.046,.004,0),(.046,.0175,.041),.016,R),.018)
    for i,c in enumerate((.0305,.0105,-.0095,-.0290)):
        e=(.0,.004,.001,-.006)[i]; k=.0045
        F.mais(H,cap(L(.078+e,-.003,c),L(.112+e,.010,c),.0122,.0115),.008).mais(H,cap(L(.112+e,.010,c),L(.108+e,.038,c),.0115,.0108),k).mais(H,cap(L(.108+e,.038,c),L(.078+e,.041,c),.0108,.0098),k)
    F.cortes=[(A+(B-A)*.43,A-B,.012)]                 # o resto do braco fica escondido na manga: sem ele, nada fura o pano
    F.mais(H,cap(L(.022,.008,.030),L(.056,.026,.050),.0155,.0128),.012).mais(H,cap(L(.056,.026,.050),L(.088,.044,.034),.0125,.0108),.005)
    return F
def calca():
    F=Forma(.05); F.mais('Quadril',eli((0,.012,.955),(.145,.108,.12)))
    for s in(1,-1):
        S=SFX[s]; q,k,t=lado('Coxa',s),lado('Canela',s),lado('Pe',s)
        F.mais('Quadril',eli((s*.068,.052,.90),(.080,.072,.085)),.05).mais('Coxa'+S,cap(q+V(-s*.013,0,-.01),k,.0865,.0665,(1,1.04,1)),.035)
        F.mais('Canela'+S,cap(k,t+V(0,0,-.03),.0665,.0560,(1,1.06,1)),.03).mais('Canela'+S,eli(k+V(0,.022,-.13),(.05,.052,.11)),.03)
    F.cortes=[((0,0,.082),(0,0,-1),.008)]; F.tira=[(cap((0,-.06,.80),(0,.08,.80),.012),.03)]
    return F
def barra():
    G=Forma(.004)
    for s in(1,-1): t=lado('Pe',s); G.mais('Canela'+SFX[s],anel((t[0],t[1],.103),.0585,.0080,ach=(1,1.06)))
    return G
def tenis(s,sola=False):
    t=lado('Pe',s); R=rz(s*6); c=lambda x,y,z: t*V(1,1,0)+R@V(x*s,y,0)+V(0,0,z); F=Forma(.03); O='Pe'+SFX[s]
    if sola:
        F.mais(O,cap(c(.004,-.128,.016),c(-.004,.045,.016),.056,.044,(1,1,.62))); F.cortes=[((0,0,0),(0,0,-1),.003),((0,0,.032),(0,0,1),.004)]; return F
    F.mais(O,cap(c(.003,-.122,.036),c(-.003,.04,.044),.047,.042,(1,1,.9))).mais(O,cap(c(0,-.045,.066),c(0,.012,.088),.036,.046),.035); F.cortes=[((0,0,.024),(0,0,-1),.004),((0,0,.118),(0,0,1),.008)]
    return F
