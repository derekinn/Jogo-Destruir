# dano.py saida.png: bordas vermelhas da tela quando o jogador apanha
import sys,numpy as np
from PIL import Image
W,H=512,288; u=np.abs((np.arange(W)+.5)/W*2-1)[None,:]; v=np.abs((np.arange(H)+.5)/H*2-1)[:,None]
a=np.clip(((u**3+v**3)**(1/3)-.55)/.5,0,1)**1.6; im=np.zeros((H,W,4),np.uint8); im[...,:3]=(214,38,26); im[...,3]=(a*235).astype(np.uint8)
Image.fromarray(im).save(sys.argv[1])
