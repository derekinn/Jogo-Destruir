# sons da raiva: a barra enchendo, o grito da investida e a trombada
import os; _d=os.path.dirname(os.path.abspath(__file__)); exec(open(os.path.join(_d,'sons.py')).read().split("for v in(1,2,3):")[0])
_t=open(os.path.join(_d,'sons3.py')).read(); exec(_t[_t.index('# --- a voz'):_t.index('bronca=')])
rng=np.random.default_rng(47)
def zumbido(f,dur): T=t(dur); return (np.sin(2*np.pi*f*T)+.4*np.sin(4*np.pi*f*T)+.2*np.sin(6*np.pi*f*T))*np.minimum(1,T/.22)*np.exp(-T/.3)
def sopro(dur,f0,f1,pico=.5):   # vento que sobe e desce
    T=t(dur); x=rng.standard_normal(n(dur)); e=np.where(T<pico*dur,(T/(pico*dur))**2,np.clip((dur-T)/((1-pico)*dur),0,1)**1.5); return filt(x,f0,f1)*e
# coracao duas vezes e uma bufada
y=np.zeros(n(1.05))
for em,g in((.02,.8),(.17,.6),(.46,1),(.61,.75)): poe(y,baque(92,46,.2,.05),em,g); poe(y,ruido(.05,.012,90,700),em,.3*g)
poe(y,.35*zumbido(98,.55)+.25*zumbido(147,.55),.42); poe(y,sopro(.34,500,3200,.25),.66,.5); salva('raiva_cheia',y,.62,.08)
# grito, passos pesados e o vento
g=voz([('','a',.16,1.15,.8),('','a',.42,1.5,1.15),('','a',.22,1.2,.8)],165,1.1,53); y=np.zeros(n(1.25)); poe(y,np.tanh(2.6*g/np.abs(g).max()),0,.75)
for k in range(6): poe(y,baque(125,52,.16,.035),.06+.165*k,.7-.05*k); poe(y,ruido(.05,.012,200,2200),.06+.165*k,.4-.03*k)
poe(y,sopro(1.15,300,2600,.45),.02,.45); salva('investida',y,.75,.1)
# o corpo inteiro contra algo que nao cede
y=np.zeros(n(.8)); poe(y,baque(150,40,.45,.09),0,1.2); poe(y,ruido(.09,.016,140,1700),0,.9); poe(y,modos(.4,[118,203,322,497],[.09,.06,.045,.03],[.6,.5,.35,.25]),.003,.5)
g=voz([('','u',.13,1.0,.9)],150,1.1,61); poe(y,g/np.abs(g).max(),.03,.35); poe(y,ruido(.3,.07,600,3500,.02),.06,.12); salva('trombada',y,.85,.12)
