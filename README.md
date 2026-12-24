# Jogo-Destruir

Primeira pessoa, em Unity. Prometeram um aumento, não deram, e agora você quebra a empresa inteira até derrubar os três pontos vitais: servidor, gerador e cofre.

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
| R | Recomeça |
| Esc | Solta o mouse; clique no jogo para prender de novo |

Ferramentas e chave são pegas ao chegar perto.

## Mapa

O mapa do canto gira junto com a câmera: o que está em cima dele é o que está na sua frente.

- **Seta e cone claro:** você e o que está vendo.
- **Ícones dourados:** servidor, gerador e cofre. Viram um X vermelho quando caem.
- **Marcas claras:** o que ainda dá para quebrar.

Para mudar, selecione **Tela > Mapa** na cena e, no componente **Minimap**:

| Opção | O que faz |
| --- | --- |
| Rotate | Desligada, o mapa fica parado e só a seta gira |
| Keep Player Centered | Ligada, a seta fica no meio e o mapa anda |
| Zoom | Aproxima ou afasta |

## O caminho

1. A porta do administrativo quebra na mão. Lá dentro, o extintor está na parede.
2. O extintor quebra a porta de vidro do servidor.
3. A terceira mesa ou escrivaninha quebrada solta a chave do almoxarifado.
4. No almoxarifado está a marreta, que quebra a grade do gerador e a porta de aço do cofre.
5. Quando cai o segundo ponto vital, o chefe sai do elevador, vai até a sala do último, arromba a porta se ela ainda estiver inteira e fica de guarda.
6. Por enquanto ele não ataca nem apanha: o jogo termina quando cai o terceiro ponto vital, e ele cai junto.

## O chefe

O modelo, com esqueleto e seis animações (parado, andar, socar, arremessar, cair e levantar), está em `Modelos/Chefe.fbx`. Na cena:

- **Chefe:** o componente **Boss Brain** decide o que ele faz, e o **Nav Mesh Agent** tem a velocidade.
- **Guarda do chefe:** os lugares onde ele fica. Dá para arrastar.
- **Salas > Elevador:** as duas portas e o tempo que levam para abrir.

Ele desvia do que está no chão. Quando um móvel ou uma porta quebra, o caminho por ali abre. Se você ficar na frente dele, ele para e espera.

## Pastas de `Assets/Jogo`

| Pasta | O que tem |
| --- | --- |
| `Editor` | O montador, que cria prefabs, materiais e a cena |
| `Scripts` | As regras do jogo |
| `Modelos` | Objetos, portas e salas em FBX, inteiros e quebrados |
| `Sons` | Sons provisórios |
| `Fontes` | Baloo 2, com a licença OFL |
| `Imagens` | Desenhos do mapa |
| `Ajustes` | Criada pelo montador: visual da câmera, animações do chefe e o chão por onde ele anda |

"Montar empresa" pode rodar de novo, mas refaz os prefabs e a cena: o que você mudou neles se perde. Só os materiais ficam. Faça um commit antes.

## Como o jogo é feito

Os programas que criam os modelos, os sons e o mapa, e os que testam o jogo, estão em [`Ferramentas`](Ferramentas/LEIA-ME.md). Para jogar, você não precisa deles.
