# Confere a imagem do mapa com os colisores de verdade e com o chao por onde o jogador anda.
import json,sys,os,numpy as np
A=os.path.dirname(os.path.abspath(__file__))+'/../'
from collections import Counter
from PIL import Image
jogo=sys.argv[1] if len(sys.argv)>1 else A+'../Assets/Jogo'
im=np.array(Image.open(jogo+'/Imagens/Mapa_andar.png').convert('RGBA')).astype(int)
px=lambda x,z: im[int(round(256-25*(z+5))),int(round(512+25*x))]
def tipo(p,lim=450):
    r,g,b,a=p
    if a<150: return 'fora'
    if r>235 and g>235: return 'parede'
    if r+g+b>lim: return 'janela'
    return 'piso'
liv=json.load(open(A+'fake/livre.json'));c=Counter(tipo(px(x,z),620) for x,z in liv);print('chao livre no mapa:',dict(c));ok=set(c)=={'piso'}
cena=json.load(open(A+'fake/cena.json'));w=Counter();ruins=[]
for k in cena['caixas']:
    if k['camada']!=0 or k['nome'] in('Piso','Teto','Porta_folha'): continue
    (cx,cy,cz),(sx,sy,sz)=k['c'],k['s']
    if cy-sy/2>1: continue
    fora={'Norte':('z',4.6),'Sul':('z',-14.6),'Leste':('x',14.1),'Oeste':('x',-14.1)}.get(k['nome'])
    if fora: pts=[(x,fora[1]) for x in np.arange(-14,14.01,.1)] if fora[0]=='z' else [(fora[1],z) for z in np.arange(-14.5,4.51,.1)]
    elif sx>sz: pts=[(x,cz) for x in np.arange(max(-14,cx-sx/2)+.06,min(14,cx+sx/2)-.05,.1)]
    else: pts=[(cx,z) for z in np.arange(cz-sz/2+.06,cz+sz/2-.05,.1)]
    for x,z in pts:
        t=tipo(px(x,z));w[t]+=1
        if t not in('parede','janela') and not(k['nome']=='Leste' and -6.9<z<-5.3): ruins.append((k['nome'],round(float(x),1),round(float(z),1),t))
print('paredes:',dict(w),'| erradas:',ruins[:6],len(ruins));sys.exit(0 if ok and not ruins else 1)
