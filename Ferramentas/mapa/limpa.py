# Pixels transparentes ficam com a cor do vizinho mais próximo: sem isso a borda escurece quando o Unity reduz a imagem.
import sys,glob,numpy as np
from PIL import Image
for f in sorted(glob.glob(sys.argv[1]+'/*.png')):
    a=np.array(Image.open(f).convert('RGBA')).astype(float);rgb,al=a[...,:3].copy(),a[...,3];ok=al>0
    for _ in range(64):
        if ok.all():break
        s=np.zeros_like(rgb);n=np.zeros(al.shape)
        for dy,dx in((0,1),(0,-1),(1,0),(-1,0)):
            o=np.roll(ok,(dy,dx),(0,1));c=np.roll(rgb,(dy,dx),(0,1));s+=c*o[...,None];n+=o
        novo=(~ok)&(n>0);rgb[novo]=s[novo]/n[novo][:,None];ok|=novo
    rgb[~ok]=rgb[ok].mean(0)
    Image.fromarray(np.dstack([rgb,al]).round().astype(np.uint8),'RGBA').save(f,optimize=True)
    print(f.split('/')[-1],a.shape[1],'x',a.shape[0],'opaco',round(float((al>0).mean()),2))
