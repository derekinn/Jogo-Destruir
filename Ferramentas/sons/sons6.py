# sons do que o jogador pega: a mao fechando num objeto
import os; _d=os.path.dirname(os.path.abspath(__file__)); exec(open(os.path.join(_d,'sons.py')).read().split("for v in(1,2,3):")[0])
rng=np.random.default_rng(31)
y=np.zeros(n(.28)); poe(y,ruido(.05,.012,500,3800),0,.8); poe(y,baque(210,120,.12,.03),.012,.7); poe(y,ruido(.12,.035,1500,6500,.015),.03,.22); salva('agarrar',y,.6,.05)
# --- o revolver: tiro, gatilho sem bala, recarregar e puxar
y=np.zeros(n(1.1)); poe(y,ruido(.05,.006,900,11000),0,1.3); poe(y,baque(150,42,.42,.075),0,1.25); poe(y,ruido(.3,.05,180,3800),.004,.9); poe(y,ruido(.9,.22,220,1900,.05),.03,.22); salva('tiro',np.tanh(1.5*y),.9,.3)
def clique(f,d=.012): return modos(.08,[f,f*1.63,f*2.4],[d,d*.7,d*.5],[1,.6,.4])
y=np.zeros(n(.16)); poe(y,clique(2100),0,.8); poe(y,ruido(.012,.003,2500,9000),0,.5); poe(y,clique(1300),.035,.5); salva('tiro_seco',y,.45,.04)
y=np.zeros(n(1.6)); poe(y,clique(1500,.02),.05,.8); poe(y,ruido(.06,.02,1800,7000,.02),.1,.35)
for k in range(6): poe(y,clique(2500+130*(k%3),.01),.34+.135*k,.42); poe(y,ruido(.03,.008,2000,8000),.33+.135*k,.2)
for k in range(9): poe(y,clique(3100,.006),1.16+.022*k*(1+.05*k),.2)
poe(y,clique(1150,.03),1.46,1); poe(y,baque(240,150,.08,.02),1.46,.5); salva('recarrega',y,.6,.08)
y=np.zeros(n(.4)); poe(y,ruido(.14,.05,900,5200,.05),0,.5); poe(y,clique(1700,.018),.13,.7); poe(y,clique(2300,.014),.2,.8); salva('sacar',y,.5,.05)
