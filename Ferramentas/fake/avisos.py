# avisos.py: mede os avisos dos scripts com a letra do jogo. A caixa tem 1160 de largura e nao quebra linha
import re,glob,os,sys
from PIL import ImageFont
A=os.path.dirname(os.path.abspath(__file__))+'/../../Assets/Jogo/'; f=ImageFont.truetype(A+'Fontes/Baloo2_700Bold.ttf',38)
ruim=0
for a in sorted(glob.glob(A+'Scripts/*.cs')):
    for m in re.finditer(r'\bSay\((.*?)\);',open(a).read(),re.S):
        t=re.sub(r'"\s*\+\s*[\w.]+\s*\+\s*"','3',m.group(1))   # numero no meio da frase
        for s in re.findall(r'"([^"]+)"',t):
            w=f.getlength(s+(' Pagava seu aumento por 166 anos' if s.endswith('em pé. ') else ''))
            if w>1100: ruim+=1
            print('%5.0f %s %s'%(w,'LARGO' if w>1100 else 'ok   ',s))
sys.exit(ruim>0)
