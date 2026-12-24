# sons das provas: pegar o papel, abrir a pasta, a pasta completa e a fala do chefe
import os; _d=os.path.dirname(os.path.abspath(__file__)); exec(open(os.path.join(_d,'sons.py')).read().split("for v in(1,2,3):")[0])
_t=open(os.path.join(_d,'sons3.py')).read(); exec(_t[_t.index('# --- a voz'):_t.index('bronca=')])
rng=np.random.default_rng(83)
def folha(dur,estalos):   # papel: chiado que muda de forca, com estalinhos
    T=t(dur); m=len(T); e=np.interp(np.arange(m),np.linspace(0,m,14),np.r_[0,rng.uniform(.25,1,12),0]); y=filt(rng.standard_normal(m),1800,9000)*e*np.sin(np.pi*T/dur)**.5*.5
    for em in rng.uniform(.02,dur-.05,estalos): poe(y,ruido(.03,.004,1500,8000),em,.5)
    return y
def sino(f,dur,g=1.): T=t(dur); return g*(np.sin(2*np.pi*f*T)+.35*np.sin(2*np.pi*2.01*f*T)*np.exp(-T/.12)+.12*np.sin(2*np.pi*3.9*f*T)*np.exp(-T/.05))*np.exp(-T/(.3*dur))*np.minimum(1,T/.004)
y=np.zeros(n(1.1)); poe(y,folha(.32,7),0,.9); poe(y,sino(659.3,.7),.16,.32); poe(y,sino(987.8,.8),.28,.34); salva('prova',y,.6,.1)
y=np.zeros(n(.45)); poe(y,folha(.3,9),.02,1); poe(y,baque(170,90,.09,.02),0,.45); salva('pasta',y,.45,.08)
y=np.zeros(n(2.3)); poe(y,folha(.3,6),0,.6)
for k,f in enumerate((523.3,659.3,784,1046.5)): poe(y,sino(f,1.6),.12+.13*k,.3)
for f in(523.3,659.3,784): poe(y,sino(f,1.5),.72,.2)
salva('pasta_completa',y,.65,.15)
# "Quem está mexendo nos meus papéis?"
q=voz([('k','e',.17,1.35,1.05),('_','i',.05,1.2,.7),('s','a',.05,1.25,.7),('t','a',.14,1.45,.95),('m','e',.09,1.3,.85),('x','e',.15,1.55,1),('n','u',.09,1.35,.75),('n','u',.10,1.25,.75),('m','e',.09,1.3,.8),('','u',.08,1.25,.75),('p','a',.11,1.4,.9),('p','E',.17,1.85,1.15),('','i',.17,2.05,1)],150,1.15,71)
y=np.zeros(n(len(q)/SR+.8)); poe(y,baque(240,120,.1,.02),0,.35); poe(y,q,.12,1); y+=.008*filt(rng.standard_normal(len(y)),500,4000); y=filt(np.tanh(2.2*filt(y,300,3800,3)),260,4200,2); eco=y.copy(); poe(eco,y,.11,.25); poe(eco,y,.23,.1); salva('chefe_papeis',eco,.85,.16)
