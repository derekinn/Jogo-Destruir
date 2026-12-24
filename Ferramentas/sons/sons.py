# Sons provisorios feitos do zero: impacto + ressonancias do material + pedacos caindo
import numpy as np
from scipy.signal import butter,sosfilt,fftconvolve
from scipy.io import wavfile
SR=44100; rng=np.random.default_rng(7)
n=lambda s:int(s*SR); t=lambda s:np.arange(n(s))/SR
def filt(x,lo=None,hi=None,o=2):
    if lo and hi: s=butter(o,[lo,hi],'bandpass',fs=SR,output='sos')
    elif lo: s=butter(o,lo,'highpass',fs=SR,output='sos')
    else: s=butter(o,hi,'lowpass',fs=SR,output='sos')
    return sosfilt(s,x)
def ruido(dur,dec,lo=None,hi=None,atk=.0008): x=rng.standard_normal(n(dur)); T=t(dur); return filt(x,lo,hi)*np.exp(-T/dec)*np.minimum(1,T/atk)
def modos(dur,fs,decs,amps,atk=.0005):
    T=t(dur); y=np.zeros(n(dur))
    for f,d,a in zip(fs,decs,amps): y+=a*np.sin(2*np.pi*f*T+rng.uniform(0,6.28))*np.exp(-T/d)
    return y*np.minimum(1,T/atk)
def poe(y,x,em,g=1.0):
    i=n(em); m=min(len(x),len(y)-i)
    if m>0: y[i:i+m]+=g*x[:m]
def baque(f0,f1,dur,dec): T=t(dur); f=f1+(f0-f1)*np.exp(-T/.018); return np.sin(2*np.pi*np.cumsum(f)/SR)*np.exp(-T/dec)*np.minimum(1,T/.0015)
def sala(x,wet=.1,rt=.22):
    ir=rng.standard_normal(n(rt*1.6))*np.exp(-t(rt*1.6)/(rt/3)); ir=filt(ir,250,6000); ir/=np.sqrt((ir**2).sum()); w=fftconvolve(x,ir)[:len(x)]; return x+wet*w*(np.abs(x).max()/(np.abs(w).max()+1e-9))*2
def salva(nome,x,pico=.82,wet=.1):
    x=sala(x,wet); x=filt(x,35); fim=n(.03); x[-fim:]*=np.linspace(1,0,fim); x=np.tanh(1.25*x/np.abs(x).max()); x=x/np.abs(x).max()*pico
    wavfile.write(f'{nome}.wav',SR,(x*32767).astype(np.int16)); X=np.abs(np.fft.rfft(x)); f=np.fft.rfftfreq(len(x),1/SR); e=np.cumsum(x**2)/np.sum(x**2)
    print(f'{nome:20s} {len(x)/SR:.2f}s centro {int((X*f).sum()/X.sum()):5d} Hz  90% da energia em {np.searchsorted(e,.9)/SR*1000:.0f} ms  DC {x.mean():+.4f}')
def toc(fbase,espalha,dec,k=5,dur=.18,ruid=.25,hp=None):
    fs=fbase*np.sort(rng.uniform(1,espalha,k)); x=modos(dur,fs,dec*rng.uniform(.5,1.2,k),rng.uniform(.4,1,k)/k*2.2); x+=ruid*ruido(dur,.006,hp or fbase,min(12000,fbase*9)); return x
def cacos(y,ini,fim,qtd,f,g0,**k):
    for em in np.sort(ini+(fim-ini)*rng.beta(1.1,2.4,qtd)): poe(y,toc(f*rng.uniform(.7,1.6),3.2,**k),em,g0*rng.uniform(.25,1)*np.exp(-(em-ini)/(fim-ini)*1.6))
for v in(1,2,3):
    y=np.zeros(n(.32)); poe(y,baque(150+12*v,62,.3,.055),0,1.0); poe(y,ruido(.08,.011,180,1900),0,.75); poe(y,toc(330+40*v,3,.02,ruid=.3),.001,.38); salva(f'golpe_{v}',y,.8,.06)
    y=np.zeros(n(1.15)); poe(y,baque(130,58,.35,.07),0,.85)
    for k in range(5): poe(y,ruido(.09,.007+.004*rng.random(),700,5200),[0,.012,.035,.06,.1][k]+rng.uniform(0,.008),[1,.8,.9,.55,.4][k])
    poe(y,modos(.4,[190,311,468,640,905,1230],[.07,.06,.045,.035,.025,.02],[.6,.55,.5,.4,.3,.25]),.002,.7); cacos(y,.13,1.0,11,520,.5,dec=.026,ruid=.28); salva(f'quebra_madeira_{v}',y,.88)
    y=np.zeros(n(1.25)); poe(y,ruido(.2,.016,2000,8500),0,.6); poe(y,baque(190,80,.2,.035),0,.45)
    for k in range(46): f=rng.uniform(2300,9200); poe(y,modos(.45,[f,f*rng.uniform(1.3,1.7)],[rng.uniform(.02,.11)]*2,[1,.5]),abs(rng.normal(0,.05)),.13*rng.uniform(.3,1))
    cacos(y,.1,1.1,20,3100,.34,dec=.035,ruid=.1,k=4); salva(f'quebra_tela_{v}',y,.8,.12)
    y=np.zeros(n(.95)); poe(y,baque(210,95,.2,.03),0,.55)
    for k in range(4): poe(y,ruido(.06,.005,1100,6500),[0,.014,.03,.055][k]+rng.uniform(0,.006),[1,.75,.6,.4][k])
    poe(y,modos(.2,[620,985,1490,2140,2900],[.028,.022,.018,.014,.01],[.6,.6,.5,.4,.3]),.001,.8); cacos(y,.09,.85,11,1250,.5,dec=.014,ruid=.32); salva(f'quebra_plastico_{v}',y,.86)
for v in(1,2):
    y=np.zeros(n(1.7)); f=np.array([148,236,391,562,811,1130,1587,2210,3050])*(1+.05*v); poe(y,baque(120,48,.5,.1),0,.9); poe(y,ruido(.12,.014,500,7000),0,.7); poe(y,modos(1.6,f,[.5,.42,.36,.3,.25,.2,.15,.11,.08],[.6,.6,.55,.5,.45,.4,.3,.25,.2]),0,.75); cacos(y,.16,1.45,9,900,.42,dec=.11,ruid=.2,dur=.4); salva(f'quebra_metal_{v}',y,.88,.14)
    y=np.zeros(n(.95)); poe(y,baque(140,66,.25,.05),0,.8); poe(y,ruido(.08,.008,1500,9000),0,.8); poe(y,modos(.3,np.array([1080,1740,2630,3580,4700])*(1+.06*v),[.05,.04,.03,.022,.016],[.6,.55,.45,.35,.25]),0,.7); cacos(y,.07,.7,12,1900,.42,dec=.022,ruid=.2); poe(y,ruido(.5,.13,300,2600,.03),.08,.16); salva(f'quebra_vaso_{v}',y,.84)
    T=t(.24); x=rng.standard_normal(len(T)); e=np.sin(np.pi*np.minimum(1,T/.21))**2; w=.5+.5*np.sin(np.pi*T/.24); y=(filt(x,300,900)*(1-w)+filt(x,900,2300)*w)*e; salva(f'vento_{v}',y,.3,.02)
y=np.zeros(n(.6)); poe(y,ruido(.03,.004,1500,9000),0,.5); poe(y,modos(.6,[742,1190,1893,2741,3905,5210],[.16,.13,.1,.07,.05,.03],[.7,.65,.55,.4,.3,.2]),0,1); salva('sem_efeito',y,.55,.1)
def nota(f,d,dec): T=t(d); return (np.sin(2*np.pi*f*T)+.35*np.sin(4*np.pi*f*T)+.12*np.sin(6*np.pi*f*T))*np.exp(-T/dec)*np.minimum(1,T/.004)
y=np.zeros(n(.5)); poe(y,nota(783.99,.3,.09),0,.8); poe(y,nota(1174.66,.4,.13),.085,1); salva('pegar',y,.5,.08)
y=np.zeros(n(2.0))
for i,f in enumerate((523.25,659.25,783.99)): poe(y,nota(f,.5,.16),.12*i,.8)
for f in(523.25,659.25,783.99,1046.5): poe(y,nota(f,1.5,.5),.38,.55)
salva('sala_destruida',y,.6,.12)
