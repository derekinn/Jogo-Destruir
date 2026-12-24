# cola.py saida.png foto1.png foto2.png ...: cola as fotos lado a lado
import sys
from PIL import Image
ims=[Image.open(p).convert('RGB') for p in sys.argv[2:]]; h=max(i.height for i in ims); W=sum(i.width for i in ims); o=Image.new('RGB',(W,h)); x=0
for i in ims: o.paste(i,(x,0)); x+=i.width
o.save(sys.argv[1])
