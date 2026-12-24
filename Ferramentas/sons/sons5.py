# sons da luta final: a fala que comeca a briga e o carimbo da vitoria
import os; _d=os.path.dirname(os.path.abspath(__file__)); exec(open(os.path.join(_d,'sons.py')).read().split("for v in(1,2,3):")[0])
_t=open(os.path.join(_d,'sons3.py')).read(); exec(_t[_t.index('# --- a voz'):_t.index('bronca=')])   # a voz do chefe
rng=np.random.default_rng(29)
fala=voz([('','a',.11,1.1,.85),('g','O',.20,1.4,1.05),('r','a',.10,1.15,.8),('','E',.13,1.25,.95),('p','e',.10,1.2,.85),('s','o',.12,1.25,.9),('','A',.27,1.5,1.1),
    ('_','i',.09,1.2,.85),('s','a',.02,1.2,.4),('t','A',.16,1.55,1.1),('d','e',.12,1.4,1),('m','i',.10,1.45,1),('t','i',.30,1.95,1.25),('d','u',.20,1.0,.85)],150,1.25,17)
y=np.zeros(n(len(fala)/SR+.35)); poe(y,np.tanh(1.7*fala),.02,1); salva('chefe_demitido',filt(y,110,7500),.88,.16)
# --- carimbo: madeira batendo na mesa, com o papel embaixo
y=np.zeros(n(.7)); poe(y,baque(190,58,.35,.07),0,1); poe(y,modos(.3,[310,520,870],[.05,.035,.02],[1,.6,.35]),0,.5); poe(y,ruido(.09,.014,700,6500),0,.65); poe(y,ruido(.16,.05,2500,9000,.02),.09,.09); salva('carimbo',y,.85,.1)
