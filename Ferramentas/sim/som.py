# som.py saida.wav: mistura os sons do filme.json na posicao de cada um
import json,wave,os,sys,numpy as np
A=os.path.dirname(os.path.abspath(__file__))+'/../'
F=json.load(open(A+'fake/filme.json'));sr=48000;V=[q for q in F['quadros'] if not q['oculto']];n=len(V)/30
L=np.zeros((int((n+1.2)*sr),2))
def le(nome):
    w=wave.open(A+f'../Assets/Jogo/Sons/{nome}.wav');a=np.frombuffer(w.readframes(w.getnframes()),dtype=np.int16).astype(float)/32768
    if w.getnchannels()==2:a=a.reshape(-1,2).mean(1)
    r=w.getframerate();return np.interp(np.arange(int(len(a)*sr/r))/sr,np.arange(len(a))/r,a) if r!=sr else a
def rot(q,v):
    u=np.array(q[:3]);t=2*np.cross(u,v);return np.array(v)+q[3]*t+np.cross(u,t)
for t,nome,p,vol in F['sons']:
    i=min(len(V)-1,int(round(t*30)));c,q=V[i]['cam'];d=np.array(p)-np.array(c);dist=np.linalg.norm(d);g=vol/max(1,dist)
    pan=float(np.dot(d/dist,rot(q,[1,0,0]))) if dist>.05 else 0
    a=le(nome);k=int(t*sr);e=min(len(L)-k,len(a));th=(pan*.8+1)*np.pi/4
    L[k:k+e,0]+=a[:e]*g*np.cos(th)*1.414;L[k:k+e,1]+=a[:e]*g*np.sin(th)*1.414
for f in F.get('fontes',[]):   # sons iguais no andar inteiro, com o volume de cada quadro
    a=le(f['som']);m=int(len(f['vols'])/30*sr);x0=int(f['pula']*sr);ix=x0+np.arange(m);ix=ix%len(a) if f['loop'] else ix;x=np.where(ix<len(a),a[np.minimum(ix,len(a)-1)],0)*np.interp(np.arange(m)/sr*30,np.arange(len(f['vols'])),f['vols'])
    b=min(m,int(.004*sr));x[-b:]*=np.linspace(1,0,b);k=int(f['v']/30*sr);e=min(len(L)-k,m);L[k:k+e]+=x[:e,None]
print('pico',np.abs(L).max());L=np.tanh(L*.95)
w=wave.open(sys.argv[1],'w');w.setnchannels(2);w.setsampwidth(2);w.setframerate(sr);w.writeframes((L*32000).astype(np.int16).tobytes());w.close()
