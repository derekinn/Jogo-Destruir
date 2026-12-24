# sons da chegada do chefe: queda de luz, sirene, elevador e a voz dele (mesma receita dos primeiros)
import os; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'sons.py')).read().split("for v in(1,2,3):")[0])
rng=np.random.default_rng(11)
# --- a luz falha: nos mesmos tempos do OfficeAlarm (apaga em 0,05, 0,50 e 1,20 s; volta em 1,80 s)
y=np.zeros(n(2.7)); T=t(1.9); f=100*np.exp(-T/1.1)+22; ron=sum(np.sin(2*np.pi*k*np.cumsum(f)/SR)/k for k in(1,2,3,5)); poe(y,ron*np.exp(-T/.75)*np.minimum(1,T/.01),.04,.5)
for em,g in((.04,1),(.49,.8),(1.19,.9)): poe(y,baque(150,52,.4,.07),em,.9*g); poe(y,ruido(.12,.012,700,6500),em,.7*g); poe(y,modos(.3,[310,507,840,1290],[.07,.05,.035,.02],[.6,.5,.4,.3]),em,.5*g)
for em in(.30,.36,1.0,1.06,1.12): poe(y,filt(np.sign(np.sin(2*np.pi*120*t(.05)))*rng.uniform(.3,1,n(.05)),900,6000)*np.exp(-t(.05)/.02),em,.35)
T=t(.8); poe(y,sum(np.sin(2*np.pi*60*k*T)/k for k in(1,2,4))*np.sin(np.pi*T/.8)**2,1.85,.16); poe(y,baque(120,60,.3,.05),1.82,.45); salva('apagao',y,.8,.12)
# --- sirene: uma volta inteira de 1,5 s, com a emenda perfeita para repetir
N=n(1.5); T=np.arange(N)/SR; fase=2*np.pi*(720*T-240/(2*np.pi/1.5)*(np.cos(2*np.pi*T/1.5)-1)); x=sum(np.sin(k*fase)/k**.8 for k in range(1,8)); X=np.fft.rfft(x); f=np.fft.rfftfreq(N,1/SR)
X*=1/(1+(380/np.maximum(f,1))**4)**.5/(1+(f/3400)**4)**.5; ir=np.zeros(N); m=n(.5); ir[:m]=rng.standard_normal(m)*np.exp(-t(.5)[:m]/.13); ir/=np.sqrt((ir**2).sum()); x=np.fft.irfft(X*(1+.45*np.fft.rfft(ir)),N); x=np.tanh(1.1*x/np.abs(x).max()); x*=.6/np.abs(x).max()
wavfile.write('alarme.wav',SR,(x*32767).astype(np.int16)); print('alarme emenda',abs(x[0]-x[-1]).round(4),'passo medio',np.abs(np.diff(x)).mean().round(4))
# --- elevador
y=np.zeros(n(1.6))
for em,f in((0,1318.5),(.22,1046.5)): poe(y,modos(1.3,[f,2*f,2.76*f,5.4*f],[.42,.2,.12,.05],[1,.3,.22,.1],.002),em,.8)
salva('elevador_chega',y,.55,.14)
y=np.zeros(n(1.35)); T=t(1.15); e=np.minimum(1,T/.12)*np.minimum(1,(1.15-T)/.16); poe(y,filt(rng.standard_normal(len(T)),70,420)*e,.02,.6); poe(y,filt(rng.standard_normal(len(T)),900,2600)*e*(1+.5*np.sin(2*np.pi*17*T)),.02,.1); poe(y,baque(130,60,.2,.04),0,.5); poe(y,baque(110,48,.3,.06),1.13,.9); poe(y,ruido(.08,.01,300,2600),1.13,.5); salva('elevador_porta',y,.6,.1)
# --- a voz: sintese por formantes, silaba por silaba. E um resmungo de desenho animado com o ritmo da frase
FM=dict(a=(760,1250,2500),E=(560,1750,2500),e=(430,1950,2550),i=(300,2150,2900),O=(570,950,2450),o=(430,850,2400),u=(320,780,2300),A=(520,1300,2400))
def voz(silabas,f0,expr,semente):
    """silabas: (consoante, vogal, duracao, altura relativa, forca)"""
    R=np.random.default_rng(semente); alvo=[]; som=[]; chi=[]; k=0
    for c,v,d,h,g in silabas:
        dc={'':0,'p':.07,'t':.07,'k':.075,'b':.05,'d':.045,'g':.05,'s':.095,'x':.09,'v':.05,'z':.06,'l':.045,'r':.03,'m':.06,'n':.055,'_':.16}[c]
        alvo.append((k,dc,d,v,h,g,c)); k+=dc+d
    M=n(k+.12); amp=np.zeros(M); alt=np.zeros(M); F=np.zeros((3,M)); ch=np.zeros(M); pts=[]
    for i,(em,dc,d,v,h,g,c) in enumerate(alvo):
        a,b,z=n(em),n(em+dc),n(em+dc+d); voc=dict(l=.45,r=.3,m=.4,n=.4,v=.35,z=.35,b=.15,d=.15,g=.15).get(c,0); amp[a:b]=voc*g; amp[b:z]=g*np.linspace(1,.72,z-b); pts+=[(a,h*.96,v),((b+z)//2,h,v)]
        if c in 'szx' and c: m=b-a; cor=(4300,9000) if c!='x' else (2300,5500); ch[a:b]+=filt(R.standard_normal(m),*cor)*np.sin(np.pi*np.arange(m)/m)**.7*g*.5
        if c in 'ptk' and c: m=n(.022); ch[b-m:b]+=filt(R.standard_normal(m),*dict(p=(500,2500),t=(2800,7500),k=(1300,3600))[c])*np.exp(-np.arange(m)/m*3)*g*.9
        if c in 'v' and c: m=b-a; ch[a:b]+=filt(R.standard_normal(m),1500,6500)*g*.12
    px=[p[0] for p in pts]; alt=np.interp(np.arange(M),px,[p[1] for p in pts]); amp=filt(amp,None,22,1)
    for j in range(3): F[j]=filt(np.interp(np.arange(M),px,[FM[p[2]][j] for p in pts])-FM[pts[0][2]][j],None,16,1)+FM[pts[0][2]][j]
    T=np.arange(M)/SR; hz=f0*2**(expr*(alt-1))*(1+.012*np.sin(2*np.pi*5.6*T)+.010*filt(R.standard_normal(M),None,30,1)*20); fase=np.cumsum(hz)/SR; q=fase%1; pulso=np.where(q<.42,.5*(1-np.cos(np.pi*q/.42)),np.where(q<.56,np.cos(np.pi/2*(np.minimum(q,.56)-.42)/.14),0)); src=np.diff(pulso,prepend=0)*SR/hz.mean()/8+.02*R.standard_normal(M)*pulso
    x=src*amp; out=np.zeros(M)
    for j,(bw,g) in enumerate(((85,1),(110,1.5),(180,1.3))):   # tres ressonancias em paralelo, com a frequencia andando
        r=np.exp(-np.pi*bw/SR); c1=2*r*np.cos(2*np.pi*F[j]/SR); ga=(1-r)*np.sqrt(1-2*r*np.cos(4*np.pi*F[j]/SR)+r*r); o=np.zeros(M); y1=y2=0.
        for i in range(M): yy=ga[i]*x[i]+c1[i]*y1-r*r*y2; o[i]=yy; y2=y1; y1=yy
        out+=g*(-1)**j*o
    out/=np.abs(out).max(); return out+.35*ch
bronca=voz([('','i',.13,1.25,1),('s','u',.10,1.1,.75),('v','a',.13,1.35,1),('','i',.07,1.3,.8),('s','a',.10,1.2,.85),('','i',.16,1.5,1),('d','u',.08,1.2,.7),('s','e',.11,1.3,.9),('','u',.07,1.2,.7),('s','a',.12,1.35,.9),('l','a',.27,1.75,1.15),('r','i',.07,1.2,.75),('','u',.17,.8,.7)],150,1.15,3)
y=np.zeros(n(.62+len(bronca)/SR+.75)); poe(y,baque(240,120,.1,.02),0,.5); poe(y,ruido(.05,.006,900,5000),0,.6); T=t(.3); poe(y,np.sin(2*np.pi*(1900+260*T/.3)*T)*np.sin(np.pi*T/.3)**2,.13,.12); poe(y,bronca,.55,1)
y+=.012*filt(rng.standard_normal(len(y)),500,4000); y=filt(np.tanh(2.6*filt(y,380,3100,3)),330,3600,2); eco=y.copy(); poe(eco,y,.11,.34); poe(eco,y,.23,.17); poe(eco,y,.37,.08); salva('chefe_bronca',eco,.85,.16)
pedido=voz([('t','a',.15,1.3,1),('b','o',.22,1.1,1),('_','a',.08,1.2,.8),('x','e',.14,1.35,.95),('t','i',.07,1.2,.7),('k','o',.12,1.25,.9),('v','E',.14,1.45,1),('s','a',.10,1.25,.8),('s','o',.11,1.3,.85),('b','i',.07,1.2,.7),('','u',.08,1.2,.7),('','a',.09,1.35,.85),('','u',.06,1.3,.75),('m','e',.21,1.7,1.1),('t','u',.12,1.1,.75),
    ('_','O',.20,1.75,1.1),('n','A',.13,1.55,1),('','u',.06,1.45,.8),('','e',.09,1.4,.85),('k','O',.16,1.75,1.1),('s','a',.10,1.45,.85),('n','u',.09,1.4,.75),('','u',.17,1.95,1.15),('t','i',.08,1.5,.8),('m','u',.18,1.05,.75)],165,1.2,5)
y=np.zeros(n(len(pedido)/SR+.35)); poe(y,pedido,.02,1); salva('chefe_pedido',filt(y,110,7500),.85,.16)
