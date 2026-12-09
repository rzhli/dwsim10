# O modelo 3D da planta

#### O que é construído

Nos nomes de arquivo abaixo, *nome* representa o nome do arquivo da simulação. Exportar Modelo 3D da Planta (*Export 3D Plant Model*) transforma cada operação unitária em um item de equipamento, dimensionado a partir dos seus próprios dados ou, quando ela não os tiver, estimado a partir das suas correntes, e o posiciona onde está o ícone dela no fluxograma, em uma escala que faz os itens vizinhos manterem o menor espaçamento definido no diálogo. Cada corrente de matéria se torna um tubo entre os bocais dos itens que ela conecta, roteado em trechos retos e curvas ao longo de um pipe rack, e dimensionado como o tubo padrão para uma velocidade típica da sua fase: cerca de 2 m/s para um líquido, 10 m/s para uma corrente bifásica e 20 m/s para um vapor.

Se o perfil hidráulico de um Segmento de Tubulação (*Pipe Segment*) trouxer uma rota em planta (um azimute em um dos seus trechos, ou um ponto de partida, da forma como a vista 2.5D, a importação de isométricos e a Rede de Tubulações (*Pipe Network*) os escrevem), o modelo desenha o segmento de tubulação ao longo dessa rota como uma linha própria. Os trechos têm os seus comprimentos, desníveis e rumos verdadeiros, as válvulas ganham corpos, hastes e flanges, suportes sustentam os trechos que passam acima do solo, e as linhas de entrada e de saída se juntam a ele nas duas pontas da rota. A rota só gira em quartos de volta, para que a entrada fique à esquerda e a saída à direita, como no fluxograma. Quando o perfil não traz uma rota em planta, ou quando a rota se estende por mais de 250 m, o segmento de tubulação mantém o spool curto que as versões anteriores desenhavam. O DWSIM 3D desenha o segmento de tubulação da mesma forma, e a janela dele não consegue redimensionar um segmento de tubulação roteado, porque o seu tamanho vem do perfil.

|  |  |
|:---|:---|
| **Arquivo** | **Conteúdo** |
| **`nome.sc`** | O projeto do SolidCraft: um corpo por item e por linha, com os dados de operação de cada um e, para uma linha, a composição da sua corrente em % molar (os dez maiores componentes a partir de 0.1 %, e o restante somado como outros componentes). |
| **`nome.step`** | A geometria, para outros programas de CAD. |
| **`nome.png`** | Uma imagem do modelo na vista isométrica. |
| **`nome - render.png`** | A imagem fotorrealista, quando ela foi pedida. |
| **`nome - line list.csv`** | As linhas com o diâmetro, a fase, as extremidades, os dados de operação e a composição, no formato regional do computador. |
| **`nome - material take-off.csv`** | Os comprimentos de tubo e as conexões por diâmetro, e o aço do pipe rack pelo seu perfil padrão. |
| **`nome - 3D viewer.html`** | O modelo em uma única página web que abre em qualquer navegador: gire em torno dele, aponte para um item ou uma linha para ler os seus dados e veja o escoamento se mover ao longo das linhas. Ele não precisa do SolidCraft. |
| **`nome - general arrangement.pdf`** | O desenho de arranjo geral: a planta e as elevações frontal e lateral direita do modelo em uma folha A1, com as tags dos itens e o carimbo. O SolidCraft o desenha, e um DXF dele também é salvo quando o SolidCraft consegue escrever um. |
| **`nome.glb`** | O modelo em glTF binário, para o Blender, motores de jogos e outros visualizadores 3D, quando essa opção for escolhida no diálogo. |
| **`nome - clashes.csv`** | Onde uma linha atravessa um item, duas linhas se encontram ou dois itens se sobrepõem, quando a verificação encontra algum caso. |
| **`nome - flow.gif`** | A animação do escoamento, quando ela foi pedida. |

As opções do diálogo:

- **Rótulos sobre os itens** (*Labels over the items*): a tag e os principais dados de operação de cada item, acima dele.

- **Animação do escoamento** (*Flow animation*): faixas que deslizam ao longo das linhas, mais rápidas onde a velocidade é maior. No SolidCraft, reproduza o estudo de movimento chamado Flow.

- **Isolamento** (*Insulation*): um revestimento nas linhas que operam quentes ou frias.

- **Plataformas e escadas** (*Platforms and ladders*): nos vasos e nas colunas que precisam delas.

- **Instrumentos** (*Instruments*): um transmissor onde cada controlador faz a sua medição, um indicador local para cada medidor, e válvulas de controle nas válvulas que um controlador move.

- **Reprodução da última execução dinâmica** (*Replay of the last dynamic run*): as variáveis monitoradas da última execução dinâmica movem marcadores em medidores no modelo (um nível sobe e desce na frente do seu vaso). Reproduza o estudo de movimento chamado Dynamic Replay; um GIF também é salvo. Os dados de uma execução ficam na memória, então rode o cronograma antes de exportar.

- **Desenho de arranjo geral** (*General arrangement drawing*): a planta baixa e as elevações frontal e lateral direita em uma folha A1, desenhadas pelo SolidCraft a partir do modelo antes que os rótulos e as marcas de escoamento sejam incluídos nele. As tags dos itens são escritas sob eles na planta e sob a linha do solo na elevação, e o carimbo recebe o número do projeto, a revisão, o status, as pessoas e o proprietário a partir das configurações do desenho, com o logotipo quando ele é uma imagem. Se um objeto do terreno estiver a mais de 15 m da planta, o desenho o omite, para que uma estrada ou um prédio distante não reduza a planta na folha. A exportação leva cerca de 40 s a mais.

- **Modelo glTF (.glb, grande)** (*glTF model (.glb, large)*): o modelo em glTF binário. O SolidCraft gera uma malha fina nas faces curvas, então o arquivo chega a cerca de 100 MB para uma planta pequena, e a opção fica desligada a menos que você a ligue.

- **Terreno da janela 3D (prédios, muros, estradas e pavimentação):** o terreno que você construiu ao redor da planta no DWSIM 3D entra no modelo como sólidos simples em um componente chamado Site. Cada prédio e cada grande utilidade vira um bloco com a sua área e a sua altura, cada muro vira uma faixa com a sua largura, cada estrada e cada calçada viram uma laje sob a linha do solo, e cada área pavimentada vira uma laje fina. Árvores, veículos e objetos pequenos ficam fora do modelo. Quando a simulação não tem um terreno, o modelo é o mesmo de antes.

- **Topo do pipe rack** (*Top of the pipe rack*) e **Menor espaço entre os itens** (*Smallest gap between items*): nas unidades de comprimento do fluxograma.

Duas verificações são executadas durante a exportação e relatam nas mensagens do fluxograma. A verificação de interferências encontra linhas que atravessam itens, linhas que se encontram e itens que se sobrepõem. Quando a simulação tem um terreno, ela também encontra itens que ficam sobre uma estrada ou uma calçada, itens que colidem com um prédio ou um muro e linhas que atravessam um prédio ou um muro; as linhas cruzam as estradas por cima, por isso não são relatadas ali. A triagem hidráulica das linhas estima a perda de carga ao longo de cada linha roteada (Darcy-Weisbach com o fator de atrito de Churchill, curvas como comprimentos equivalentes, a carga estática e uma linha bifásica tratada como homogênea) e indica as linhas em que ela é relevante: a simulação atribui uma única pressão a cada corrente, portanto estas são as linhas que precisam de um cálculo hidráulico adequado.




![O modelo 3D do exemplo de biodiesel no SolidCraft, com rótulos sobre os itens e o pipe rack.](images/screens_cad/model_snapshot.png)

*O modelo 3D do exemplo de biodiesel no SolidCraft, com rótulos sobre os itens e o pipe rack.*



#### Movimentação de itens no SolidCraft

Os itens podem ser movidos e girados no SolidCraft. A próxima exportação lê para onde cada item foi a partir do último projeto salvo e guarda essas posições com a simulação (salve a simulação para mantê-las), para que uma nova exportação nunca perca um arranjo feito à mão. Somente os quartos de volta em torno da vertical são mantidos; uma inclinação é descartada, e as duas coisas são informadas. Redefinir o Arranjo 3D da Planta (*Reset 3D Plant Layout*) esquece as posições, para que o próximo modelo volte a seguir o desenho do fluxograma; o último projeto é guardado à parte como `nome - before layout reset.sc`.

#### Atualização dos dados

Atualizar os Dados do Modelo 3D da Planta (*Update 3D Plant Model Data*) envia os dados de operação do fluxograma resolvido ao modelo sem construí-lo de novo: para a janela do SolidCraft quando o modelo estiver aberto lá, ou, caso contrário, para o projeto salvo. Os rótulos sobre os itens e ao longo das linhas mostram as novas temperaturas e pressões, e a lista de linhas e o levantamento de materiais são escritos de novo. Se o modelo foi exportado com uma versão do DWSIM anterior à 11.0, os seus rótulos mantêm os valores da exportação até que o modelo seja exportado de novo. Quando a vazão atual pede outro diâmetro em uma linha, a linha mantém o diâmetro com que foi desenhada, o seu rótulo mostra esse diâmetro, o novo diâmetro vai para a propriedade Size for the current flow da linha, e uma mensagem lista as linhas que precisam de uma nova exportação para serem redesenhadas.

#### A imagem fotorrealista

Com *Renderizar uma imagem fotorrealista do modelo* (*Render a photorealistic picture*) marcada, o SolidCraft renderiza o modelo por path tracing na placa de vídeo, sob um céu que o ilumina e que os metais refletem. O diálogo define a imagem:

- **Resolução** (*Resolution*): uma das predefinições, ou um tamanho digitado como largura x altura, de 320 x 200 até 7680 x 4320 pixels.

- **Amostras por pixel** (*Samples per pixel*): mais amostras dão menos ruído e demoram mais. 64 é o valor padrão do SolidCraft; 16 produz um rascunho e 4096 uma imagem final.

- **Vista** (*View*): quatro vistas isométricas (frontal direita, frontal esquerda, traseira esquerda, traseira direita), as elevações frontal e lateral, e a planta.

O diálogo estima o tempo de renderização para o tamanho e as amostras escolhidos: cerca de 25 s para carregar a cena e 0.03 s por milhão de amostras-pixel em uma placa de vídeo recente, então uma imagem Full HD com 256 amostras leva menos de um minuto e uma imagem 4K com 4096 amostras leva cerca de 17 minutos. A estimativa fica laranja acima de 10 minutos; uma placa mais lenta demora mais. *Pré-visualizar a vista* (*Preview the view*) renderiza a vista escolhida a partir do último modelo 3D salvo, em 800 x 500 com 16 amostras, em cerca de meio minuto, e abre a imagem.




![O diálogo do modelo 3D da planta.](images/screens_cad/dialog_plant_model.png)

*O diálogo do modelo 3D da planta.*






![A imagem fotorrealista do exemplo de biodiesel, na vista isométrica frontal direita.](images/screens_cad/model_render.png)

*A imagem fotorrealista do exemplo de biodiesel, na vista isométrica frontal direita.*



