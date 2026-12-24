# provas.py pasta: o envelope do mapa e a foto do jornal (o rosto do chefe em pontos de tinta)
import sys,os,numpy as np
from PIL import Image,ImageDraw,ImageFilter
A=os.path.dirname(os.path.abspath(__file__))+'/../../Assets/Jogo/Imagens/'; D=sys.argv[1]
k=8; im=Image.new('RGBA',(64*k,64*k)); d=ImageDraw.Draw(im); E=(0x17,0x19,0x1d,255)
d.ellipse((1*k,1*k,63*k,63*k),fill=E); d.ellipse((4*k,4*k,60*k,60*k),fill=(0xFF,0xF6,0xE0,255))
d.rounded_rectangle((14*k,20*k,50*k,45*k),3*k,fill=E); d.rounded_rectangle((17*k,23*k,47*k,42*k),k,fill=(0xE4,0x77,0x2E,255))
d.line((17*k,23*k,32*k,34*k,47*k,23*k),fill=E,width=3*k,joint='curve'); im.resize((64,64),Image.LANCZOS).save(D+'/Mapa_prova.png')
N=512; r=Image.open(A+'Chefe_rosto.png').convert('RGBA').crop((14,14,242,242)).resize((N,N),Image.LANCZOS); g=np.array(r.convert('L')).astype(float)/255
c=np.array(r).astype(float); fundo=(c[...,0]>c[...,1]*2.1)&(c[...,0]>c[...,2]*2.1); g[fundo]=.62      # o fundo vermelho vira cinza
bor=np.array(Image.fromarray((g*255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(9))).astype(float)/255; g=np.clip((g+1.6*(g-bor)-.12)/.74,.02,.97)**1.45; y,x=np.mgrid[0:N,0:N]; p=5.2; a=np.pi/4; u=(x*np.cos(a)+y*np.sin(a))/p; v=(-x*np.sin(a)+y*np.cos(a))/p
t=(np.cos(2*np.pi*u)+np.cos(2*np.pi*v))/4+.5; tinta=np.clip((t-g)*4+.5,0,1)*.9
papel=np.array([0xEF,0xE6,0xCF]); preto=np.array([0x2B,0x2F,0x36]); o=papel*(1-tinta[...,None])+preto*tinta[...,None]
b=10; o[:b]=o[-b:]=preto; o[:,:b]=o[:,-b:]=preto; Image.fromarray(np.dstack([o,np.full((N,N),255.)]).astype(np.uint8)).save(D+'/Jornal_chefe.png')
