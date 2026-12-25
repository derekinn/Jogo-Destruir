# Jogo-Destruir

Primeira pessoa, em Unity. Prometeram um aumento, não deram, e agora você quebra a empresa inteira até derrubar os três pontos vitais, servidor, gerador e cofre, e vencer o chefe.

## Abrir pela primeira vez

O repositório traz a pasta `Assets/Jogo`. O resto do projeto quem cria é o Unity.

1. No Unity Hub, instale o Unity 6.7 LTS e crie um projeto com o modelo **Universal 3D**.
2. Feche o Unity e, no terminal, dentro da pasta do projeto:

   ```
   git init -b main
   git remote add origin https://github.com/derekinn/Jogo-Destruir.git
   git pull origin main
   ```

3. Abra o projeto de novo e espere a importação terminar.
4. No menu do topo, clique em **Jogo > Montar empresa**. Quando aparecer "Pronto!", aperte Play.
5. Guarde o projeto completo no repositório:

   ```
   git add -A
   git commit -m "Projeto Unity criado"
   git push -u origin main
   ```

Se o menu **Jogo** não aparecer, abra **Window > General > Console** e veja a primeira mensagem vermelha.

## Controles

| Tecla | O que faz |
| --- | --- |
| WASD ou setas | Anda |
| Mouse | Olha |
| Botão esquerdo | Bate; pode segurar |
| Botão direito | Pega o objeto leve que está na mira; depois, qualquer botão arremessa. Com a pistola na mão, segurar mira |
| Espaço | Com a raiva cheia, dá uma investida |
| Tab | Enquanto está apertado, abre a pasta de provas |
| Q | Puxa e guarda a pistola, depois que você acha |
| R | Recarrega a pistola. Segurar por um segundo e meio recomeça a partida |
| Esc | Solta o mouse; clique no jogo para prender de novo |

Ferramentas, chave, pistola e balas são pegos ao chegar perto.

## Mapa

O mapa do canto gira junto com a câmera: o que está em cima dele é o que está na sua frente.

- **Seta e cone claro:** você e o que está vendo.
- **Ícones dourados:** servidor, gerador e cofre. Viram um X vermelho quando caem.
- **Marcas claras:** o que ainda dá para quebrar.
- **Rosto vermelho:** o chefe, depois que ele chega.

Para mudar, selecione **Tela > Mapa** na cena e, no componente **Minimap**:

| Opção | O que faz |
| --- | --- |
| Rotate | Desligada, o mapa fica parado e só a seta gira |
| Keep Player Centered | Ligada, a seta fica no meio e o mapa anda |
| Zoom | Aproxima ou afasta |

## O caminho

1. A porta do administrativo quebra na mão. Lá dentro, o extintor está na parede.
2. O extintor quebra a porta de vidro do servidor. Uma cadeira arremessada também.
3. A terceira mesa ou escrivaninha quebrada solta a chave do almoxarifado.
4. No almoxarifado está a marreta, que quebra a grade do gerador e a porta de aço do cofre. Na parede da sala do cofre está a pistola do chefe.
5. Quando cai o primeiro ponto vital, a luz falha e volta mais fraca, a sirene toca e o chefe ameaça pelo alto-falante.
6. Quando cai o segundo, a luz falha de novo. O chefe sai do elevador pedindo calma, vai até a sala do último, arromba a porta se ela ainda estiver inteira e fica de guarda. A ordem não importa: ele vai sempre para o que sobrou.
7. O último ponto vital fica dentro de uma blindagem de vidro. Bater nela não adianta: ela só abre enquanto o chefe está caído.
8. Quando o último cai, quase toda a luz apaga e a luta final começa. O chefe levanta, a barra de vida dele aparece e ele persegue você pela empresa.
9. Quando a vida dele acaba, você vence: o seu pedido de aumento aparece com o carimbo "AUMENTO APROVADO" e o prejuízo total. Com as seis provas na pasta, o final é outro. Aperte R para jogar de novo ou continue quebrando.

## Provas

O reajuste da equipe foi aprovado e sumiu. Seis papéis contam para onde foram os R$ 120.000, um em cada lugar: administrativo, recepção, copa, corredor, almoxarifado e cofre. O móvel que esconde cada um é sorteado a cada partida, menos o cofre.

- **Achar:** quebre o móvel e o envelope cai. Ele fica girando e aparece no mapa até você encostar. Não importa quem quebrou: se o chefe arremessar o quadro certo, a prova cai do mesmo jeito.
- **Ler:** o papel aparece na tela por 9 segundos, sem parar o jogo. Segurando **Tab**, a pasta mostra os que você já tem e uma dica de onde estão os outros.
- **O outro final:** com as seis na pasta, a história sai no jornal e o chefe leva justa causa. A última prova também vale depois da vitória.

Para mudar um texto ou os esconderijos, abra **Provas** na cena e veja o componente **Evidence** de cada uma. O texto não quebra a linha sozinho: use Enter e, no máximo, cinco linhas.

## Arremesso

A mira fica dourada quando dá para pegar alguma coisa.

- **O que dá para pegar:** cadeiras, computadores, telefones, plantas, quadros, lixeiras, caixas, a cafeteira e o micro-ondas. São as mesmas coisas que o chefe arremessa: o que você joga, ele não joga mais.
- **Força:** 6, contra 4 da marreta. O objeto se quebra junto e também conta no prejuízo.
- **O que quebra:** tudo o que o extintor quebra, com vidro e servidor. A grade, a porta de aço, o gerador e o cofre continuam pedindo a marreta.
- **No chefe:** conta como um golpe na defesa e tira 6 de vida na luta final.

Para mudar a força, a velocidade ou o alcance, selecione **Jogador** na cena e veja o componente **Player Grab**.

## Raiva e investida

A barra de raiva fica embaixo, à esquerda. Cada objeto quebrado enche 8 dos 100 pontos, cada golpe no chefe enche 6, e apanhar enche 20. Com ela cheia, **Espaço** dá uma investida: uma corrida de um segundo, uns 10 metros, com os punhos na frente.

- **Atravessa** todos os móveis e as portas que quebram, inclusive a grade e a porta de aço, mesmo sem a marreta. O que ela quebra não enche a barra de novo.
- **Param a corrida:** paredes, a porta trancada do almoxarifado, que ainda precisa da chave, e os pontos vitais, que perdem 12 dos 40 pontos.
- **No chefe:** na defesa, derruba de uma vez, sem precisar dos três golpes. Na luta final, tira 12 de vida e deixa ele no chão por uns três segundos e meio.

Para mudar o quanto enche, a velocidade ou a força, selecione **Jogador** na cena e veja o componente **Player Rage**.

## Pistola

É a Desert Eagle prateada do chefe, exposta numa placa na sala do cofre. Vem com 7 balas, e há três caixas com mais 7 cada: no almoxarifado, na sala do servidor e na copa. Não tem mais balas que isso: são 28 tiros por partida.

- **Força:** 5, de qualquer distância. Quebra o mesmo que o extintor, com vidro e servidor; a grade, a porta de aço, o gerador e o cofre continuam pedindo a marreta.
- **No chefe:** conta como um golpe na defesa e tira 5 de vida na luta final.
- **Mirar:** segure o botão direito. A visão aproxima, e você anda e vira mais devagar. Para pegar objetos com o botão direito, guarde a pistola com Q.
- **Na cabeça:** conta como dois golpes na defesa e tira 10 na luta final, mirando ou não.
- **No ar:** um tiro quebra o que o chefe arremessa, na mão dele ou voando.
- **Coice:** a mira pula e volta sozinha para o lugar antes do tiro seguinte. Um tiro a cada meio segundo.
- **Recarregar:** leva 1,6 segundo. Com o pente vazio, o ferrolho trava atrás e ela recarrega sozinha.
- **Sem balas:** o jogador guarda a pistola e volta para a ferramenta.
- **No meio dos golpes:** quem pega a pistola com o botão apertado continua com a ferramenta na mão. É só apertar Q.

As cápsulas e os pentes vazios ficam no chão por 20 segundos.

Para mudar a força, o coice, o tempo entre tiros ou a recarga, selecione **Jogador** na cena e veja o componente **Player Gun**. As caixas de balas ficam em **Salas** e podem ser arrastadas.

## O que reage a tiro

Com a pistola na mão, a mira avisa nas três primeiras vezes o que dá para atirar.

- **Luminárias do teto:** com um tiro, caem. No chefe, derrubam de uma vez na defesa e tiram 18 na luta final. Em você, tiram 10. Há uma bem em cima de cada lugar onde o chefe fica de guarda.
- **Escuro:** a luz de cada luminária que cai apaga. Numa sala apagada, o chefe não arremessa em quem está a mais de 5 metros.
- **Extintores com a placa amarela:** são oito, um em cada sala e dois no corredor, menos no almoxarifado. Explodem, quebram o que está em volta e derrubam o chefe a menos de 2,7 metros: de uma vez na defesa e tirando 25 na luta final. Em você, a menos de 1,9 metro, tiram 15.
- **Fumaça:** dura uns 11 segundos. O chefe não vê através dela: não arremessa e, na luta final, vai até onde viu você por último. De perto, ele ainda acerta.

Eles também caem ou explodem com um golpe de extintor ou de marreta ou com um objeto arremessado. O preço entra no prejuízo, mas eles não contam nos objetos inteiros.

Ficam em **Reagem a tiro** na cena. A força e o alcance estão nos componentes **Ceiling Lamp** e **Pressure Tank**, e o tempo da fumaça, no prefab **Nuvem**.

## A defesa

- **Derrubar o chefe:** três golpes, com qualquer ferramenta, objeto arremessado ou tiro. Ele fica 4 segundos no chão, com a blindagem aberta, e depois levanta. São uns três tombos até o último ponto cair.
- **Soco:** tira 25 de vida. Dá para escapar recuando quando ele arma o braço.
- **Arremesso:** tira 15. Ele pega cadeiras, computadores, plantas e outras coisas que você deixou inteiras. Saia da frente ou fique atrás de uma parede.
- **Quanto mais você quebrou antes, menos ele arremessa:** com mais de 60% da empresa inteira, um arremesso a cada 2 segundos; entre 30% e 60%, a cada 3; abaixo disso, a cada 5. O que ele arremessa também conta no prejuízo.
- **Sua vida:** 100 pontos, que aparecem quando ele chega. Se acabar, você desmaia e acorda na recepção com a vida cheia. O que quebrou continua quebrado.

## A luta final

- **Vida do chefe:** 100 pontos. Um golpe de marreta tira 4, um tiro tira 5, na cabeça 10, e um objeto arremessado tira 6.
- **Ele não para:** vai atrás de você em qualquer sala. Você anda mais rápido que ele.
- **Soco e arremesso:** iguais aos da defesa, mas a menos de 4 metros ele não arremessa: vem direto dar soco. Quem fica parado trocando golpes perde: recue quando ele armar o braço e volte a bater.
- **Se você desmaiar:** acorda na recepção com a vida cheia, e o chefe também recupera a dele. O que quebrou continua quebrado.

## O chefe

O modelo, com esqueleto e seis animações (parado, andar, socar, arremessar, cair e levantar), está em `Modelos/Chefe.fbx`. Na cena:

- **Chefe:** o componente **Boss Brain** decide o que ele faz e tem a força do soco e do arremesso. **Boss Health** tem os golpes para derrubar, o tempo no chão e a vida dele na luta (**Max Health**). A velocidade está no **Nav Mesh Agent** e, na luta, em **Chase Speed**, no **Boss Brain**.
- **Jogador:** o componente **Player Health** tem a sua vida.
- **Blindagens:** as três caixas de vidro. Só a do último ponto vital sobe.
- **Guarda do chefe:** os lugares onde ele fica. Dá para arrastar.
- **Salas > Elevador:** as duas portas e o tempo que levam para abrir.
- **Alarme:** o componente **Office Alarm** tem quanto sobra de luz depois de cada ponto (**Power Left**), o tempo da sirene e a força das luzes vermelhas. As sirenes podem ser arrastadas.

Ele desvia do que está no chão. Quando um móvel ou uma porta quebra, o caminho por ali abre. Se você chegar perto, ele vai para cima.

A voz dele ainda é provisória: um resmungo feito no computador, com a fala escrita na tela. Para usar uma gravação sua, troque os arquivos em `Sons`, com o mesmo nome. As letras acompanham a duração do som.

| Arquivo | Fala |
| --- | --- |
| `chefe_bronca.wav` | "Isso vai sair do seu salário!" |
| `chefe_pedido.wav` | "Tá bom, a gente conversa sobre o aumento! Só não encosta no último!" |
| `chefe_custo.wav` | "Você sabe quanto isso custa?", no primeiro tombo |
| `chefe_papeis.wav` | "Quem está mexendo nos meus papéis?", na terceira prova |
| `chefe_demitido.wav` | "Agora é pessoal. Está demitido!", no começo da luta |

## Pastas de `Assets/Jogo`

| Pasta | O que tem |
| --- | --- |
| `Editor` | O montador, que cria prefabs, materiais e a cena |
| `Scripts` | As regras do jogo |
| `Modelos` | Objetos, portas e salas em FBX, inteiros e quebrados |
| `Sons` | Sons provisórios |
| `Fontes` | Baloo 2, com a licença OFL |
| `Imagens` | Desenhos do mapa, o rosto do chefe, as bordas vermelhas da pancada, os carimbos e a foto do jornal |
| `Ajustes` | Criada pelo montador: visual da câmera, animações do chefe e o chão por onde ele anda |

"Montar empresa" pode rodar de novo, mas refaz os prefabs e a cena: o que você mudou neles se perde. Só os materiais ficam. Faça um commit antes.

## Como o jogo é feito

Os programas que criam os modelos, os sons e o mapa, e os que testam o jogo, estão em [`Ferramentas`](Ferramentas/LEIA-ME.md). Para jogar, você não precisa deles.
