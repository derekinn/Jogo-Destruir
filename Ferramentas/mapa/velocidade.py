# velocidade.py saida.png: riscos de velocidade nas bordas da tela, durante a investida
import sys,numpy as np
from PIL import Image
W,H=1024,576; rng=np.random.default_rng(4); x=(np.arange(W)+.5)/W*2-1; y=((np.arange(H)+.5)/H*2-1)*H/W
X,Y=np.meshgrid(x,y); r=np.hypot(X,Y); t=np.arctan2(Y,X); a=np.zeros((H,W))
for k in range(74):
    c=rng.uniform(-np.pi,np.pi); g=rng.uniform(.006,.02); r0=rng.uniform(.55,.8); d=np.abs((t-c+np.pi)%(2*np.pi)-np.pi)
    a=np.maximum(a,np.clip(1-d/(g*np.clip((r-r0)/.45,0,1)+1e-6),0,1)**.8*np.clip((r-r0)/.3,0,1)*rng.uniform(.45,1))
im=np.zeros((H,W,4),np.uint8); im[...,:3]=(255,246,224); im[...,3]=(a*235).astype(np.uint8)
Image.fromarray(im).save(sys.argv[1])
