from base import *
import base
C.update(pele='C98A5E',pele2='B87849',camisa='A9C6DC',punhoc='F4F1E8')
rx=math.pi/2; M=mat
# mao direita vista de cima, dedos para -Y (frente). No Unity, -X do Blender vira a direita.
def punho(esq=False,dedos=range(4)):
    s=1 if esq else -1           # lado de fora da mao: direita do Unity = -X
    n='punho_esquerdo' if esq else 'punho_direito'
    with Peca(n):
        box((.09,.088,.056),(0,.004,.002),M('pele'),bev=.024,seg=4)                               # costas da mao
        for i in dedos:
            x=-s*(-.0355+.0237*i); l=(.001,.006,.004,-.004)[i]; z=(-.001,.002,.001,-.004)[i]
            box((.0222,.034,.03),(x,-.05-l,z+.004),M('pele'),rot=(.35,0,0),bev=.0108,seg=4)      # no do dedo
            box((.0222,.03,.052),(x,-.066-l,z-.018),M('pele'),rot=(-.06,0,0),bev=.0108,seg=4)    # dedo dobrado para baixo
            box((.0215,.04,.024),(x,-.046-l,-.04),M('pele2'),bev=.0095,seg=3)                    # ponta fechando
        box((.027,.045,.028),(-s*.05,-.018,-.016),M('pele'),rot=(.1,0,s*.25),bev=.013,seg=4)     # base do polegar
        box((.025,.048,.025),(-s*.041,-.056,-.03),M('pele'),rot=(0,.2*s,s*.95),bev=.0118,seg=4)  # polegar por cima dos dedos
        cyl(.031,.07,(0,.066,0),M('pele'),rot=(rx,0,0),r2=.028,n=24,bev=0)
        cyl(.042,.042,(0,.104,0),M('punhoc'),rot=(rx,0,0),n=28,bev=.009); cyl(.0055,.006,(-s*.012,.106,.0425),M('metal'),n=12,bev=0)
        cyl(.054,.62,(0,.425,0),M('camisa'),rot=(-rx,0,0),r2=.0395,n=28,bev=.01)
        for k,(y,r) in enumerate(((.15,.041),(.21,.0432),(.29,.0455),(.38,.048))): tor(r,.0035,(0,y,0),M('camisa'),rot=(rx+.14*(-1)**k,0,.12*(-1)**k),n=24)
        if esq: tor(.0325,.0065,(0,.07,0),M('escuro'),rot=(rx,0,0),n=24); cyl(.019,.01,(0,.07,.036),M('metal'),n=22,bev=.002); cyl(.0152,.003,(0,.07,.042),M('claro'),n=20,bev=0); box((.002,.011,.002),(0,.066,.0445),M('preto'),bev=0); box((.008,.002,.002),(.004,.07,.0445),M('vermelho'),bev=0)
def punho_direito(): punho(False)
def punho_esquerdo(): punho(True)
def porta():
    # vao de 1,40 x 2,17; origem no chao, no meio do vao
    with Peca('porta'):
        for x in(-1,1): box((.06,.26,2.2),(x*.73,0,1.1),M('rodape'),bev=.012)
        box((1.52,.26,.07),(0,0,2.2),M('rodape'),bev=.012)
        for x in(-1,1):
            box((.685,.05,2.15),(x*.3475,0,1.08),M('madeira'),bev=.012); box((.36,.062,.78),(x*.3475,0,1.55),M('petroleo2'),bev=.02); box((.29,.068,.71),(x*.3475,0,1.55),M('C7DDE6'),bev=.008)
            box((.5,.062,.16),(x*.3475,0,.17),M('metal'),bev=.008)
            for y in(-1,1): cyl(.013,.42,(x*.085,y*.07,1.08),M('metal'),n=14,bev=0); [box((.02,.05,.02),(x*.085,y*.045,1.08+z),M('metal'),bev=0) for z in(-.17,.17)]
