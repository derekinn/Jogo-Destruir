# o revolver do chefe e o que vem com ele: placa da parede, caixa de balas, clarao do tiro e furo na parede
from base import *
import base
C.update(vermelho2='B8492F')
from maos import punho
M=mat; rx=math.pi/2
NOGUEIRA='5A3420'
# cano para -Y (frente), origem na pegada: onde a mao fecha
def revolver():
    q=(rx,0,0); Z=.062   # altura do cano acima da pegada
    with Peca('revolver'):
        cyl(.0125,.17,(0,-.155,Z+.012),M('metal'),rot=q,n=20,bev=.002); cyl(.0085,.004,(0,-.2405,Z+.012),M('preto'),rot=q,n=16,bev=0)     # cano e boca
        box((.02,.14,.018),(0,-.15,Z-.008),M('latao'),bev=.005); box((.006,.13,.01),(0,-.15,Z+.027),M('latao'),bev=.002)                  # embaixo e em cima do cano
        box((.005,.02,.014),(0,-.225,Z+.034),M('ouro'),bev=.002)                                                                       # mira
        box((.026,.018,.066),(0,-.071,Z-.002),M('ouro'),bev=.006); box((.026,.05,.012),(0,-.035,Z+.03),M('ouro'),bev=.004)                # armacao
        box((.026,.03,.066),(0,-.001,Z-.002),M('ouro'),bev=.007); box((.024,.07,.012),(0,-.035,Z-.032),M('ouro'),bev=.004)
        cyl(.0255,.047,(0,-.039,Z),M('metal'),rot=q,n=24,bev=.003)                                                                      # tambor
        for k in range(6): a=k*math.tau/6; cyl(.0055,.044,(.0245*math.sin(a+.52),-.041,Z+.0245*math.cos(a+.52)),M('medio'),rot=q,n=10,bev=0)
        box((.01,.014,.026),(0,.018,Z+.03),M('metal'),rot=(-.5,0,0),bev=.003)                                                             # cao
        tor(.02,.0032,(0,-.028,Z-.052),M('ouro'),rot=(0,rx,0),n=22); box((.005,.007,.022),(0,-.026,Z-.046),M('metal'),rot=(.3,0,0),bev=.002)   # guarda e gatilho
        box((.027,.036,.05),(0,.014,Z-.05),M(NOGUEIRA),rot=(.32,0,0),bev=.011,seg=3); box((.03,.038,.06),(0,.03,Z-.095),M(NOGUEIRA),rot=(.32,0,0),bev=.013,seg=3)   # cabo
        for s in(-1,1): cyl(.007,.004,(s*.0148,.024,Z-.075),M('ouro'),rot=(0,rx,0),n=14,bev=.001)
def mao_do_revolver(): punho(False)
# origem na parede, frente para -Y
def placa_revolver():
    with Peca('placa'):
        box((.62,.03,.4),(0,-.015,0),M(NOGUEIRA),bev=.014,seg=3); box((.56,.012,.34),(0,-.032,0),M('verde'),bev=.006)
        for x,z in((.07,.062),(-.045,.044)): box((.014,.05,.014),(x,-.055,z),M('latao'),bev=.004)      # ganchos
        box((.34,.008,.062),(0,-.04,-.125),M('latao'),bev=.004); texto('TIRO AO ALVO DA FIRMA',.021,(0,-.0445,-.115),M('preto')); texto('1º LUGAR: O CHEFE',.017,(0,-.0445,-.14),M('preto'))
def caixa_balas():   # origem embaixo
    with Peca('caixa'):
        box((.24,.17,.1),(0,0,.05),M('vermelho2'),bev=.008); box((.2,.003,.055),(0,-.0855,.05),M('claro'),bev=.001); texto('BALAS',.045,(0,-.0875,.05),M('vermelho2'))
        for i in range(5):
            for j in range(3): x=(i-2)*.042; y=(j-1)*.047; cyl(.0135,.03,(x,y,.108),M('latao'),n=12,bev=0); cyl(.0125,.02,(x,y,.132),M('vermelho2'),r2=.005,n=12,bev=0)
def clarao():   # pontas saindo da boca do cano, para -Y
    m=M('FFB03A',3)
    with Peca('clarao'):
        cyl(.034,.2,(0,-.1,0),m,rot=(rx,0,0),r2=.002,n=10,bev=0)
        for k in range(5): a=k*math.tau/5; d=Vector((math.sin(a),-.75,math.cos(a))).normalized(); cyl(.018,.11,tuple(d*.055),m,rot=tuple(d.to_track_quat('Z','Y').to_euler()),r2=.001,n=8,bev=0)
def furo():     # deitado na parede, frente para -Y
    with Peca('furo'): cyl(.021,.0016,(0,-.0008,0),M('miolo'),rot=(rx,0,0),n=11,bev=0); cyl(.0115,.0022,(0,-.0011,0),M('preto'),rot=(rx,0,0),n=12,bev=0)
