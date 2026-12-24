import sys,os; AQUI=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,AQUI)
import bpy,os; bpy.ops.wm.read_factory_settings(use_empty=True)
from monta import *; import itens2,base
OUT=sys.argv[1]; os.makedirs(OUT,exist_ok=True); quais=sys.argv[2].split(',') if len(sys.argv)>2 else None
MI=dict(balcao='D8AE80',sofa='EFD289',mesa_centro='D8F0F4',geladeira='E8EEF0',bancada='D8AE80',prateleira='D8AE80',mesa_copa='D8AE80',cadeira_copa='F0CE7A',lixeira='7A828C',caixa_papelao='E2BE88',estante='E2BE88',porta_madeira='D8AE80',porta_vidro='D8F0F4',quadro='claro',bebedouro='B9E2F5',tambor='5E97BC',porta_aco='8B929A')
T=('balcao','sofa','mesa_centro','bebedouro','quadro','geladeira','microondas','cafeteira','bancada','prateleira','mesa_copa','cadeira_copa','lixeira','caixa_papelao','estante','rack','tambor','porta_madeira','porta_vidro','grade','porta_aco','porta_folha','elevador_folha','alarme','blindagem_servidor','blindagem_gerador','blindagem_cofre')
base.C.update(vidro='BFE6EE',agua='6FBFE8',vermelho2='B8492F')
for n in(quais or T): cria(itens2,n,MI.get(n,'miolo'),saida=OUT)
