# carimbo.py saida.png [linha1 linha2 cor]: o "AUMENTO APROVADO" da tela de vitoria, ou outro texto, com a tinta falhada de carimbo de borracha
import sys,os,numpy as np
from PIL import Image,ImageDraw,ImageFont,ImageFilter
A=os.path.dirname(os.path.abspath(__file__))+'/../../Assets/Jogo/Fontes/Baloo2_700Bold.ttf'; W,H=1024,512; k=2
L1,L2,COR=(sys.argv[2:5] if len(sys.argv)>4 else ('AUMENTO','APROVADO','2E8B57'))
m=Image.new('L',(W*k,H*k),0); d=ImageDraw.Draw(m)
d.rounded_rectangle((20*k,20*k,(W-20)*k,(H-20)*k),54*k,outline=255,width=20*k); d.rounded_rectangle((54*k,54*k,(W-54)*k,(H-54)*k),30*k,outline=255,width=7*k)
for t,y in((L1,172),(L2,342)):
    f=ImageFont.truetype(A,(300 if len(L2)>5 else 214)*k)
    while f.getlength(t)>(W-190)*k: f=ImageFont.truetype(A,f.size-4)
    x0,y0,x1,y1=d.textbbox((0,0),t,font=f); d.text((W*k/2-(x0+x1)/2,y*k-(y0+y1)/2),t,font=f,fill=255); print(t,f.size/k,(y1-y0)/k)
a=np.array(m.resize((W,H),Image.LANCZOS)).astype(float)/255; R=np.random.default_rng(5)
def mancha(raio): x=np.array(Image.fromarray((R.random((H,W))*255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(raio))).astype(float); return (x-x.mean())/x.std()
falha=np.clip((mancha(2)*.75+mancha(26)*.8-1.15)*1.6,0,.85)          # tinta que nao pegou
im=np.zeros((H,W,4),np.uint8); im[...,:3]=tuple(bytes.fromhex(COR)); im[...,3]=(a*(1-falha)*238).astype(np.uint8); Image.fromarray(im).save(sys.argv[1])
