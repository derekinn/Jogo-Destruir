# sons da defesa: blindagem, pancadas no chefe e no jogador, arremesso e a fala do primeiro tombo
import os; _d=os.path.dirname(os.path.abspath(__file__)); exec(open(os.path.join(_d,'sons.py')).read().split("for v in(1,2,3):")[0])
_t=open(os.path.join(_d,'sons3.py')).read(); exec(_t[_t.index('# --- a voz'):_t.index('bronca=')])   # a voz do chefe
rng=np.random.default_rng(23)
# --- blindagem: motor e batida de aco. Fecha e abre em 0,6 s, como no VitalShield
def motor(dur,f0,f1):
    T=t(dur); f=np.linspace(f0,f1,len(T)); q=np.cumsum(f)/SR; e=np.minimum(1,T/.05)*np.minimum(1,(dur-T)/.05); return (filt(np.sign(np.sin(2*np.pi*q)),120,1500)*.6+filt(rng.standard_normal(len(T)),500,3200)*.35*(1+.6*np.sin(2*np.pi*q/3)))*e
aco=lambda f,d: modos(d*3,[f,f*1.51,f*2.32,f*3.17,f*4.41],[d,d*.7,d*.5,d*.3,d*.2],[1,.7,.55,.35,.2])
y=np.zeros(n(1.5)); poe(y,motor(.6,70,150),0,.5); poe(y,baque(120,46,.4,.09),.6,1); poe(y,aco(210,.22),.6,.55); poe(y,ruido(.08,.012,500,5000),.6,.6); poe(y,aco(640,.06),.72,.3); salva('blindagem_fecha',y,.75,.14)
y=np.zeros(n(1.3)); poe(y,aco(640,.05),0,.45); poe(y,filt(rng.standard_normal(n(.55)),1800,8500)*np.exp(-t(.55)/.16),.03,.4); poe(y,motor(.6,150,65),.05,.45); poe(y,baque(100,44,.3,.07),.64,.7); poe(y,aco(170,.12),.64,.3); salva('blindagem_abre',y,.7,.14)
# --- chefe apanha: pancada seca e um gemido curto
for v,(c,vo,d,h) in enumerate((('','u',.16,1.25),('','A',.15,1.4),('','O',.17,1.15)),1):
    g=voz([(c,vo,d,h,1),('','u',.07,h*.75,.5)],150,1.1,20+v); y=np.zeros(n(.55)); poe(y,baque(170+10*v,60,.25,.05),0,1); poe(y,ruido(.06,.009,250,2600),0,.7); poe(y,g,.03,.55); salva(f'chefe_apanha_{v}',y,.8,.07)
# --- chefe cai: gemido, e o corpo no chao no quadro 19 do "Cair" (0,63 s)
g=voz([('','u',.12,1.3,.9),('','o',.34,1.05,1),('','u',.10,.6,.6)],140,1.2,31); y=np.zeros(n(1.5)); poe(y,g,.02,.6); poe(y,baque(110,40,.5,.12),.63,1.1); poe(y,ruido(.14,.03,90,900),.63,.8); poe(y,baque(130,52,.25,.05),.78,.45); poe(y,ruido(.08,.02,150,1400),.79,.3); salva('chefe_cai',y,.88,.12)
# --- arremesso: forca e vento
g=voz([('','u',.07,1.2,.7),('','a',.13,1.55,1)],155,1.2,41); y=np.zeros(n(.7)); T=t(.42); w=rng.standard_normal(len(T)); poe(y,filt(w,250,900)*np.sin(np.pi*T/.42)**2,.06,.9); poe(y,filt(w,900,2600)*np.sin(np.pi*T/.42)**3,.08,.45); poe(y,g,0,.35); salva('arremesso',y,.7,.08)
# --- jogador apanha: abafado, por dentro da cabeca
for v in(1,2):
    y=np.zeros(n(.6)); poe(y,baque(140+20*v,48,.4,.08),0,1); poe(y,ruido(.1,.02,100,900),0,.8); T=t(.45); poe(y,np.sin(2*np.pi*(2350+150*v)*T)*np.exp(-T/.13)*np.minimum(1,T/.02),.03,.06); salva(f'jogador_apanha_{v}',y,.85,.05)
y=np.zeros(n(2.4)); poe(y,baque(120,38,.6,.14),0,.7); poe(y,baque(100,40,.5,.12),.62,1); poe(y,ruido(.12,.03,80,700),.62,.7); T=t(2.1); poe(y,np.sin(2*np.pi*(150-38*T)*T)*np.exp(-T/.8)*np.minimum(1,T/.1),.1,.22)
for em,g in((1.15,.5),(1.33,.35),(1.85,.4),(2.03,.26)): poe(y,baque(70,42,.2,.06),em,g)
salva('jogador_cai',y,.85,.14)
custa=voz([('v','o',.09,1.15,.85),('s','e',.18,1.45,1.05),('s','a',.14,1.35,1),('b','i',.07,1.15,.7),('k','A',.17,1.5,1.05),('t','u',.08,1.2,.7),('','i',.10,1.3,.85),('s','u',.09,1.2,.75),('k','u',.13,1.55,1),('s','u',.04,1.5,.5),('t','a',.26,2.05,1.1)],150,1.2,9)
y=np.zeros(n(len(custa)/SR+.35)); poe(y,custa,.02,1); salva('chefe_custo',filt(y,110,7500),.85,.16)
