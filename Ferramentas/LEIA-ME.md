# Ferramentas do jogo

Tudo o que está em `Assets/Jogo` foi feito com estes programas: modelos, sons, mapa e testes. **Para jogar, você não precisa de nada daqui.** A pasta fica fora de `Assets`, então o Unity nem olha para ela.

| Pasta | O que faz |
| --- | --- |
| `vitais` | Cria os modelos 3D em Python, com o Blender: móveis, salas, mãos e o chefe |
| `sons` | Cria os sons |
| `mapa` | Desenha as imagens do mapa e da pancada, e confere se o mapa bate com as paredes |
| `fake` | Um Unity de mentira, só com o que o jogo usa. Monta a empresa e joga partidas inteiras sem abrir o Unity |
| `tc` | Confere os scripts contra as classes de verdade do Unity 6.7 |
| `sim` | Desenha as cenas do teste no navegador, em foto ou vídeo |

## O que instalar

Foi tudo feito no Linux.

```
sudo apt install dotnet-sdk-8.0 ffmpeg
pip install bpy==5.3.1 numpy scipy pillow scikit-image
cd sim && npm install && npm install --no-save playwright && npx playwright install chromium
```

## Testar

```
fake/compila.sh        # compila o jogo e os testes
fake/roda.sh           # roda tudo, em uns 4 minutos
fake/roda.sh chefe     # só o chefe
fake/roda.sh chegada   # só a chegada dele: luz, sirene, falas e elevador, nas seis ordens
fake/roda.sh defesa    # só a defesa: blindagem, tombos, socos, arremessos, desmaio e o fim
fake/roda.sh luta      # só a luta final: perseguição, vida, desmaio, vitória e três partidas inteiras seguidas
fake/roda.sh arremesso # só o que o jogador pega e arremessa: cada objeto, os alvos, o chefe e 200 direções sorteadas
fake/roda.sh pistola  # só a pistola: achar, as partes que se mexem, atirar, recarregar, ficar sem bala e a luta com ela
fake/roda.sh cenario   # só a mira, o tiro na cabeça e no ar, as luminárias, os extintores, a fumaça e o escuro
fake/roda.sh raiva     # só a raiva: encher, atravessar, 240 investidas sorteadas e o chefe
fake/roda.sh provas    # só as provas: cair, pegar, a pasta, os dois finais e 60 partidas sorteadas
python3 fake/avisos.py # mede se os avisos cabem na caixa da tela
tc/confere.sh          # confere os tipos; na primeira vez baixa o código de referência do Unity
```

Com `V=1` antes, o `roda.sh` mostra cada verificação. O código de referência do Unity é só para consulta: fica em `tc/ref`, que não vai para o repositório, e nada dele pode ser copiado para o jogo.

## Ver uma cena

```
python3 sim/serve.py &
cd fake && dotnet bin/teste.dll foto q.json 2.5 -6.3 0 -2     # arquivo, x, z, giro e inclinação
cd ../sim && ./tira.sh q.json saida.png "&som=10"
```

`dotnet bin/teste.dll defesa-foto` grava as cenas da defesa: cada blindagem, cada objeto na mão do chefe, o tombo e o desmaio. `luta-foto` grava a fala, a perseguição, o soco e a vitória, e `arremesso-foto`, os objetos nas mãos do jogador. `pistola-foto` grava a placa, as balas, o tiro, cada momento da recarga e as cápsulas no chão. `cenario-foto` grava a mira, o tiro no ar, a luminária caindo, o escuro, a explosão e a fumaça. `raiva-foto` grava a barra, a investida e o chefe caído. `provas-foto` grava o envelope, a pasta e os dois finais.

Para vídeo, `dotnet bin/teste.dll filme chefe` (ou `filme chegada`, `filme defesa`, `filme luta`, `filme cenario`) grava a partida, `node filme.js 0 200 quadros` desenha os quadros e `python3 som.py som.wav` mistura o som.

## Mudar um som ou uma imagem

Cada programa de `sons` grava na pasta em que é chamado; os da defesa estão no `sons4.py` os da luta, no `sons5.py`, e os de pegar um objeto e da pistola, no `sons6.py`; os da raiva, no `sons7.py`; os das provas, no `sons8.py`; os da explosão, da luminária e do acerto especial, no `sons9.py`. `python3 mapa/dano.py Dano.png` refaz as bordas vermelhas, `python3 mapa/velocidade.py Velocidade.png`, os riscos da investida, e `python3 mapa/carimbo.py Carimbo.png`, o carimbo da vitória. Com `JUSTA CAUSA D0382A` no fim, o mesmo programa faz o `Carimbo_demissao.png`, e `python3 mapa/provas.py pasta` faz o ícone do envelope e a foto do jornal.

## Mudar um modelo

```
python3 vitais/gera2.py saida quadro,sofa       # refaz só estes dois; os do administrativo saem do catalogo.py
python3 vitais/andar.py saida                   # refaz as salas
python3 vitais/gera_chefe.py saida && python3 vitais/anima.py saida saida/Chefe.fbx
python3 vitais/confere_chefe.py saida/Chefe.fbx
python3 vitais/gera_pistola.py saida 24         # a pistola em partes, a placa, as balas, o clarão e o furo, com fotos. Com v4 v6 no fim, só essas fotos
python3 vitais/prova.py saida 16                # o envelope das provas
python3 vitais/gera_cenario.py saida 24         # a luminária, o extintor de parede e a fumaça
python3 vitais/rosto_chefe.py saida/chefe.blend Chefe_rosto.png   # o rosto ao lado das falas
python3 vitais/avesso.py saida/*.fbx            # procura faces viradas para dentro
python3 vitais/malhas.py                        # depois de copiar para Assets/Jogo/Modelos
```

A frente dos modelos é -Y no Blender e +Z no Unity. O nome de cada material é a cor dele, e o montador cria o material a partir do nome.

Objeto importado de um FBX vem girado. Antes de regravar, aplique o giro na malha, como faz o `tira_luminarias.py`: senão a sala sai deitada no Unity, e só a foto da cena mostra.

Antes de um commit, procure `/home/` dentro dos FBX: o Blender guarda ali o caminho da pasta de quem exportou.
