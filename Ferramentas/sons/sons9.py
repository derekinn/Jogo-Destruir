# sons dos tiros no cenario: a explosao do extintor, a luminaria que se solta, a faisca nos fios e o acerto especial
import os; _d=os.path.dirname(os.path.abspath(__file__)); exec(open(os.path.join(_d,'sons.py')).read().split("for v in(1,2,3):")[0])
rng=np.random.default_rng(91)
# explosao: estouro grave, chapa de metal e o gas escapando
y=np.zeros(n(3.2)); poe(y,ruido(.04,.006,700,9000),0,1.1); poe(y,baque(150,26,1.0,.24),0,2.1); poe(y,ruido(.8,.16,60,1800),.002,1.5); poe(y,ruido(1.6,.4,50,600,.03),.03,.7)
for k in range(5): poe(y,modos(.5,[310+90*k,720+140*k,1500+210*k],[.16,.1,.06],[1,.6,.4]),.03+.055*k,.22)
T=t(2.9); g=filt(rng.standard_normal(len(T)),1800,9500)*np.minimum(1,T/.05)*np.exp(-T/.85)*(1+.25*np.sin(2*np.pi*11*T)); poe(y,g,.12,.24); salva('explosao',np.tanh(1.7*y),.95,.5)
def zumbido(d,f=120): T=t(d); s=np.sign(np.sin(2*np.pi*f*T))*(.5+.5*rng.random(len(T))); return filt(s,300,7000)*np.exp(-T/(d*.35))*(rng.random(len(T)//400+1).repeat(400)[:len(T)]>.3)
# luminaria: o suporte estala e a luz faz curto
y=np.zeros(n(.7)); poe(y,modos(.3,[1250,2300,3900],[.05,.03,.02],[1,.7,.4]),0,.9); poe(y,ruido(.03,.006,2000,9500),0,.8); poe(y,zumbido(.4),.03,.55); poe(y,modos(.3,[620,1130],[.08,.05],[1,.6]),.09,.45); salva('luminaria_solta',y,.75,.1)
y=np.zeros(n(.3)); poe(y,ruido(.02,.004,2500,9500),0,.8); poe(y,zumbido(.22),.01,.6); poe(y,ruido(.015,.004,2500,9500),.09,.5); salva('faisca',y,.5,.06)
# acerto especial: duas notas curtas e limpas
def sino(f,d): T=t(d); return (np.sin(2*np.pi*f*T)+.4*np.sin(2*np.pi*2.76*f*T)*np.exp(-T/.04))*np.exp(-T/(.28*d))*np.minimum(1,T/.002)
y=np.zeros(n(.5)); poe(y,sino(1174.7,.3),0,.6); poe(y,sino(1760,.42),.055,.6); salva('acerto',y,.55,.08)
