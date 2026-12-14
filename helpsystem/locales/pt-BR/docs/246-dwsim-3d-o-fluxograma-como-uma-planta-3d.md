# DWSIM 3D: o fluxograma como uma planta 3D

O DWSIM 3D mostra o fluxograma como uma planta 3D em uma janela própria, e a janela acompanha o fluxograma enquanto você trabalha. Ele faz parte do DWSIM nas duas interfaces e no Windows, Linux e macOS, e não precisa do SolidCraft: o DWSIM dimensiona os equipamentos a partir da simulação, como faz para o modelo 3D da planta, e a janela os desenha com um motor de jogos (Godot), com luzes, sombras, clima e som. Além de olhar a planta, você pode arranjar os equipamentos, construir o fluxograma em 3D, gravar um vídeo que sobrevoa a planta e construir a área da planta em volta dos equipamentos, cujos custos e materiais podem entrar na Análise Tecnoeconômica (*Techno-Economic Analysis*) e na Avaliação do Ciclo de Vida (*Life Cycle Assessment*).

#### Abertura da janela

CAD \> Designer/Visualizador 3D (*CAD Tools \> 3D Designer/Viewer*) abre a janela do fluxograma que está à sua frente. O DWSIM inicia a janela como um programa separado e se comunica com ela por uma conexão local, então, se a janela fechar ou falhar, o DWSIM continua funcionando e o menu a abre de novo. A janela fecha quando você fecha o fluxograma. A janela usa Vulkan (e Metal nos Macs com Apple Silicon); se o computador não tiver Vulkan, como em algumas máquinas virtuais, ela usa OpenGL com menos efeitos.




![A janela 3D com o exemplo Natural Gas Processing Unit no modo de edição. A barra esquerda e a barra inferior se encontram no canto inferior esquerdo, o cartão do compressor selecionado está no canto superior direito, o painel Posição (<em>Place</em>) para coordenadas exatas está no canto inferior direito, e o painel Configurações (<em>Settings</em>), recolhido até o título, está acima da barra inferior.](images/screens_3d/window.png)

*A janela 3D com o exemplo Natural Gas Processing Unit no modo de edição. A barra esquerda e a barra inferior se encontram no canto inferior esquerdo, o cartão do compressor selecionado está no canto superior direito, o painel Posição (<em>Place</em>) para coordenadas exatas está no canto inferior direito, e o painel Configurações (<em>Settings</em>), recolhido até o título, está acima da barra inferior.*



O DWSIM dimensiona cada item a partir da simulação: vasos e colunas pelos seus diâmetros e alturas, trocadores de calor pela sua área, bombas, compressores e expansores pela sua potência, e reatores pelo seu volume. As correntes de matéria se tornam tubos que passam sobre um pipe rack, uma corrente de energia é um raio dourado girando com ligações tracejadas até os bocais que ela une, um bloco lógico (ajuste, especificação, reciclo) é uma esfera com dois anéis sobre um poste, e um controlador é um antigo gabinete de computador com lâmpadas piscando. Uma coluna CAPE-OPEN, como uma coluna do ChemSep, é desenhada como uma coluna com o seu condensador, o seu refervedor e as suas plataformas, com um diâmetro estimado a partir da sua alimentação. As operações unitárias das extensões são blocos do seu tamanho, a menos que desenhem a si mesmas (veja Operações unitárias que desenham a si mesmas, mais adiante).

#### As barras, os menus e a busca

A janela guarda as suas ferramentas em duas barras de ícones, à maneira do Stellarium e dos jogos de construção de cidades: uma barra desce pela borda esquerda e a outra corre ao longo da parte inferior, e elas se encontram no canto inferior esquerdo. O botão do canto oculta as duas barras e as mostra de novo. Quando você deixa o mouse sobre um ícone, uma dica mostra o nome e a tecla dele. Um ícone faz a sua tarefa na hora ou abre um menu ao lado da barra. Só um menu fica aberto de cada vez, e Esc ou um clique fora o fecha. Uma faixa no canto superior esquerdo mostra o nome do fluxograma, quantos itens e linhas ele tem, os avisos, o modo da janela e um botão para o Assistente do DWSIM (*DWSIM Assistant*).

- **A barra esquerda:** Ela guarda o que você coloca na cena ou mostra nela. **Equipamentos** (*Equipment*) (P) lista os grupos da paleta do DWSIM, **Área da planta** (*Site*) (U) lista as categorias dos objetos da área da planta, **Camadas** (*Layers*) liga e desliga os rótulos, os valores, os indicadores ao vivo, o isolamento, o pipe rack, a grade e a animação, e **Arredores** (*Surroundings*) alterna entre meio-dia e noite, percorre as condições do clima e liga e desliga o som.

- **A barra inferior:** Ela guarda o que você faz agora. O cadeado liga e desliga o modo de edição (F3). **Seleção** (*Selection*) abre o editor do item selecionado, enquadra o item, pergunta sobre ele ao Assistente do DWSIM, gira-o, levanta-o ou abaixa-o, e **Vista** (*View*) tem as vistas isométricas, a planta, a frente, o lado, os giros de 90 graus e o zoom. Os próximos ícones permitem andar pela planta como operador de campo (F2), iniciar o sobrevoo (B), seguir uma pessoa (J) e conversar com o Assistente do DWSIM (F12). Os últimos ícones recolhem os painéis até os títulos, abrem a busca (Ctrl+K) e abrem a lista das teclas e do mouse (F1).

- **Os menus com miniaturas:** Nos menus Equipamentos e Área da planta, quando o mouse passa sobre um grupo, um painel de miniaturas abre ao lado do menu, com uma imagem e o nome de cada objeto e, no menu Área da planta, também o custo. Quando você clica em uma miniatura, os menus fecham, o objeto vem até o mouse, e uma faixa na parte inferior da janela diz o que faz a ferramenta em mãos. Esc ou o botão direito larga a ferramenta.

- **O painel Configurações (*Settings*):** O painel acima da barra inferior guarda as configurações que precisam de um valor: a hora, o ciclo do dia, o clima, a qualidade da imagem, os rótulos, a tela HDR, o som, o escoamento nos tubos, a parada do sobrevoo, e as linhas do modelo da planta, da nuvem de pontos e da estação de campo. Um clique no título do painel o recolhe e o expande.




![O menu Equipamentos (<em>Equipment</em>) com o grupo Trocadores (<em>Exchangers</em>) aberto. A caixa no topo do menu busca na paleta pelo nome ou pela função.](images/screens_3d/equipment_menu.png)

*O menu Equipamentos (<em>Equipment</em>) com o grupo Trocadores (<em>Exchangers</em>) aberto. A caixa no topo do menu busca na paleta pelo nome ou pela função.*



**A busca:** Ctrl+K, ou a lupa da barra inferior, abre uma caixa no topo da janela. À medida que você digita, a caixa lista os comandos de todos os menus, com o menu que contém cada um e a tecla dele, os grupos e os objetos da paleta, e os objetos da planta pelas suas tags. As teclas de seta percorrem a lista, e Enter ou um clique executa a linha destacada. Um comando é executado, um grupo abre o menu Equipamentos nele, um objeto da paleta vem até o mouse para ser posicionado, e uma tag seleciona o seu objeto e centraliza a vista nele. Quando o arranjo está travado, os comandos que o alterariam aparecem marcados com (modo de edição) (*edit mode*), e eles só dizem como destravar o arranjo. Esc primeiro limpa a caixa e depois a fecha.




![A busca por exch: os trocadores da paleta, cada um com o seu grupo, marcados com (modo de edição) (<em>edit mode</em>) porque o arranjo está travado.](images/screens_3d/search.png)

*A busca por exch: os trocadores da paleta, cada um com o seu grupo, marcados com (modo de edição) (<em>edit mode</em>) porque o arranjo está travado.*



**Modo de simulação e modo de edição:** A janela abre no modo de simulação, com o arranjo travado, para que um clique ou um arraste não mova os equipamentos por acidente. Nesse modo você olha em volta, seleciona itens, abre os editores deles, anda pela planta e usa toda ferramenta que não altera a planta. F3, o cadeado da barra inferior ou o botão de modo da faixa superior passam para o modo de edição, onde você move, adiciona, conecta e exclui equipamentos e constrói a área da planta. A faixa superior diz qual modo está ativo, e, se você tentar alterar a planta no modo de simulação, a janela diz como destravá-la. Uma estação de campo e uma tela da sala de controle sempre ficam no modo de simulação.

**Idioma:** A janela segue o idioma do DWSIM. Quando o DWSIM roda em português, os menus, os painéis, a ajuda e as mensagens da janela ficam em português. Os nomes dos equipamentos e das suas propriedades vêm do DWSIM como estão, assim como os textos que o próprio DWSIM escreve para a janela, como o status do gêmeo digital, as instruções de uma ronda, a legenda de um estudo de tocha e os avisos do campo. Esses textos ficam em inglês.

#### A planta de locação

Quando o DWSIM posiciona os equipamentos pela primeira vez, ele mantém as colunas e as linhas do desenho do fluxograma e as aproxima, para que a planta se pareça com a planta de locação de uma planta real. O arranjo deixa espaço para as pessoas e os veículos que precisam chegar aos equipamentos:

- **Corredores:** há pelo menos 3 m de espaço livre entre dois itens, para que pessoas e uma empilhadeira possam chegar a cada item.

- **Vias de acesso:** se a planta tiver mais de 25 m de comprimento em uma direção, o DWSIM abre vias de acesso de 6 m de largura através dela, uma a cada 40 m de planta, para que um caminhão de bombeiros ou um guindaste móvel possa entrar.

- **Tubos elevados:** quando um tubo passaria baixo através de um corredor ou de uma via, o DWSIM o eleva para que ele deixe 2.5 m de altura livre sobre os corredores e 5 m sobre as vias. Os trechos que descem até os bocais ficam onde estão.

- **Suportes de tubulação:** os tubos que não passam pelo pipe rack apoiam-se em suportes de aço dispostos em uma malha de 6 m, e, quando vários tubos correm lado a lado, eles compartilham um pórtico com uma travessa. Os suportes não ficam sobre os itens, sobre o rack ou nas vias.

Esse arranjo é só um ponto de partida. Quando você move um item, o DWSIM mantém a posição que você deu a ele, e roteia os tubos e posiciona os suportes de novo em volta dele.




![O exemplo Natural Gas Processing Unit with Turbo-Expansion na janela 3D: os corredores entre os itens, os tubos elevados sobre eles e os suportes que carregam os tubos que saem do rack.](images/screens_3d/layout.jpg)

*O exemplo Natural Gas Processing Unit with Turbo-Expansion na janela 3D: os corredores entre os itens, os tubos elevados sobre eles e os suportes que carregam os tubos que saem do rack.*



#### Operações unitárias que desenham a si mesmas

Uma operação unitária de uma extensão pode trazer um modelo 3D próprio, e então a janela desenha esse modelo no lugar do bloco da operação. A Rede de Tubulações (*Pipe Network*) do DWSIM Plus (Patreon) faz isso quando os seus nós têm posições na planta: os seus tubos, hidrantes, canhões monitores, bombas, reservatórios, tanques protegidos e edificações aparecem onde o projetista os colocou, centrados no bloco. Se os nós de uma rede não tiverem posições na planta, a rede continua sendo um bloco.

A janela mostra esse modelo somente para leitura. Quando você clica em qualquer parte dele, a janela seleciona a operação inteira, então um arraste a move e T a gira como uma peça só. Um clique duplo abre o editor da operação, onde você altera os seus tubos, nós e equipamentos, e a vista 3D acompanha as alterações que você faz lá.




![O exemplo Pipe Network - Fire Water Network na janela 3D: a rede é desenhada dentro do seu bloco e selecionada como um item só.](images/screens_3d/network.jpg)

*O exemplo Pipe Network - Fire Water Network na janela 3D: a rede é desenhada dentro do seu bloco e selecionada como um item só.*



#### Vistas e teclas

A câmera se mantém em vistas fixas, como em um desenho técnico, para que a planta seja sempre lida da mesma forma. Com o mouse sobre um item ou uma linha, a janela contorna esse objeto e mostra a sua tag e o seu tamanho.

- **Vistas:** as teclas 1 a 4 dão as quatro vistas isométricas, 5 a planta, e 6 e 7 a frente e o lado direito. Q e E giram a vista em 90 graus, e F enquadra a planta inteira.

- **Mouse:** um clique esquerdo seleciona um item (Ctrl adiciona à seleção), e um clique duplo abre o editor dele. O botão direito gira a vista, o botão do meio (ou Shift e o botão direito) a desloca, e a roda dá zoom. Quando você arrasta o solo com o botão esquerdo, a vista se desloca, e com Shift ou Alt ela gira. Shift+F enquadra a seleção. Só os itens selecionados mostram as suas tags, para que as tags não poluam a planta, e L, ou Todos os rótulos (*All labels*) no menu Camadas (*Layers*), mostra as tags de todos os itens.

- **Camadas:** o menu Camadas da barra esquerda, e as suas teclas, mostram ou ocultam as tags de todos os itens (L), os valores na planta (V), os indicadores ao vivo e os rótulos do gêmeo (H), o isolamento (I), o pipe rack (R), a grade (G) e a animação (A). A tecla O mostra ou oculta a área em volta da planta, e F1 abre a lista das teclas e do mouse, agrupadas pelo que fazem.

**Rótulos que abrem espaço:** Quando as tags ou os valores poluem a planta, a janela afasta os rótulos uns dos outros, para que eles não cubram uns aos outros nem os painéis, e oculta os rótulos que não encontram espaço. Nesse caso, um botão com o número de rótulos ocultos aparece na barra inferior. O menu desse botão lista os rótulos, e, quando você clica em uma linha, a janela seleciona o objeto e centraliza a vista nele, ou aproxima a vista do lugar do rótulo.




![Os valores na planta (V) com a vista afastada. O botão com o número na barra inferior lista os rótulos que não encontraram espaço.](images/screens_3d/hidden_labels.png)

*Os valores na planta (V) com a vista afastada. O botão com o número na barra inferior lista os rótulos que não encontraram espaço.*



#### Como a janela acompanha o fluxograma

Os objetos e as suas conexões são os mesmos no desenho 2D e na janela 3D. Quando você adiciona, conecta, renomeia ou exclui um objeto no desenho, a planta 3D muda um instante depois, e, quando você faz o mesmo na janela 3D, o desenho também muda. Uma seleção em um deles seleciona o mesmo objeto no outro, e novos resultados atualizam a planta depois de cada cálculo. As posições são independentes: quando você move um ícone no desenho, o equipamento fica onde está em 3D, e vice-versa. Quando um objeto ainda não tem um lugar em 3D, o DWSIM o posiciona a partir do desenho, perto dos objetos aos quais ele está conectado.

O arranjo dos equipamentos é salvo no arquivo da simulação e é o mesmo arranjo que Export 3D Plant Model usa, de modo que a planta que você organiza na janela 3D é a planta que o SolidCraft constrói. O terreno que você constrói ao redor dela entra na planta de locação, e os seus prédios, muros, estradas e pavimentos entram no modelo do SolidCraft como sólidos simples.

#### Arranjo dos equipamentos e construção do fluxograma

As ferramentas desta seção alteram a planta, por isso funcionam no modo de edição (F3). A maioria delas também é uma linha dos menus Equipamentos (*Equipment*) e Seleção (*Selection*).

- **Movimentação:** arraste um item para movê-lo sobre o solo em uma grade de 0.5 m (com Alt, ele se move livremente). As teclas de seta deslocam a seleção em 0.5 m (com Shift, 0.1 m), Page Up e Page Down a levantam e a abaixam, e T e Shift+T a giram em um quarto de volta. O painel Posição (*Place*) recebe coordenadas exatas e alinha vários itens.

- **Adição:** P abre o menu Equipamentos. Escolha o objeto nas miniaturas do seu grupo, ou digite parte do nome ou da função dele na caixa no topo do menu (quando a busca deixar um único objeto, Enter o escolhe), e depois clique no solo. Os grupos são os da paleta do DWSIM, com os equipamentos nativos e os blocos lógicos, e as operações unitárias das extensões que o DWSIM carregou ficam no grupo da sua classe, como na paleta 2D. O novo objeto também aparece no desenho 2D ao lado dos outros.

- **Conexão:** C mostra os bocais de todos os itens, verdes para as saídas, azuis para as entradas, laranja para energia e cinza para os que estão em uso. Se você clicar em um bocal e depois em um bocal de outro item, o DWSIM os une com uma nova corrente; se, em vez disso, você clicar no solo, ele cria uma alimentação (a partir de uma entrada) ou um produto (a partir de uma saída).

- **Exclusão e renomeação:** Delete remove a seleção do fluxograma, e o campo Tag do painel Posição renomeia um item.

- **Editores:** um clique duplo (ou Enter) abre o editor do item em uma janela flutuante que fica acima da vista 3D, o mesmo editor que a janela do fluxograma mostra.

- **Desfazer:** Ctrl+Z e Ctrl+Y desfazem e refazem o que você fez na janela 3D, passo a passo.

#### Ambiente

O painel Configurações (*Settings*) define a hora do dia (ou deixa um dia passar em 4 minutos), o clima, a qualidade da imagem e o som, e a janela guarda essas configurações entre as execuções. No menu Arredores (*Surroundings*) da barra esquerda, N alterna entre meio-dia e noite, W percorre as condições do clima e M desliga e liga o som.

- **Dia e noite:** o sol segue a hora, e a lua e as estrelas iluminam a noite. À noite, os postes de luz acendem, as janelas das edificações se iluminam, e uma luz vermelha de advertência pisca no topo de cada item com mais de 15 m de altura.

- **Clima** (*Weather*): céu limpo, nublado, chuva, tempestade com raios, neve e neblina. A chuva escurece e molha o solo, a neve o embranquece, e o vento inclina a chuva e a neve. Os sons ambientes seguem a hora e o clima.

- **Qualidade** (*Quality*): Baixa, Média e Alta trocam detalhe por velocidade. Média e Alta acrescentam oclusão de ambiente e bloom, e Alta acrescenta antialiasing, luz indireta e sombras maiores.

- **Bloom e HDR:** lâmpadas, janelas iluminadas, chamas, o arco de solda e os alarmes são mais brilhantes que o solo iluminado pelo sol, então eles brilham. Se a tela e o sistema tiverem o HDR ligado, a opção Tela HDR (*HDR display*) envia a imagem em alta faixa dinâmica, para que essas luzes possam ser mais brilhantes que o branco; caso contrário, a opção fica desabilitada.

- **Logotipo da empresa:** Escolher, na linha Logotipo da empresa, pega uma imagem do logotipo da sua empresa (PNG, JPEG ou WebP, de preferência com fundo transparente). As pessoas realistas passam a usá-lo nas costas e no bolso do peito do macacão, e cada tanque o mostra no lado do costado que dá para fora da planta. As caixas Macacões e Tanques desligam cada lugar, Remover tira o logotipo, e a janela guarda uma cópia da imagem entre as sessões.




![A mesma planta e a sua área às 21:00, com os postes de luz, as janelas iluminadas e as luzes de advertência brilhando.](images/screens_3d/night.jpg)

*A mesma planta e a sua área às 21:00, com os postes de luz, as janelas iluminadas e as luzes de advertência brilhando.*



#### Uma planta viva

- **Escoamento:** traços correm ao longo de cada tubo no sentido do escoamento, em um ritmo que segue a velocidade da corrente.

- **Simulações dinâmicas:** enquanto uma simulação dinâmica roda, os valores na planta (V) e o cartão do item selecionado acompanham a simulação.

- **Alarmes e erros:** quando um medidor entra em alarme, ele pisca em vermelho junto com o objeto que mede, e um objeto com erro fica laranja.

- **Fogo e vapor:** um forno solta fumaça pela chaminé e brilha nos queimadores, uma tocha queima com chama e fumaça, e uma torre de resfriamento solta uma pluma de vapor.

- **Som:** as bombas zumbem, os compressores e os expansores assobiam, e os queimadores e as tochas rugem. Você ouve os equipamentos que estão perto do centro da vista.

#### Colorindo a planta por uma variável de processo

Shift+V, ou Colorir a planta por uma variável de processo (Colour the plant by a process variable) no menu Camadas (Layers), colore cada linha por um valor da corrente que ela transporta: temperatura, pressão, fração de vapor, vazão mássica, velocidade, densidade, ou a fração molar ou mássica de um composto que você escolher. Quando a planta é colorida por temperatura ou pressão, os equipamentos assumem a cor das suas condições de operação, que o DWSIM lê da primeira corrente de saída. Com as outras variáveis, os equipamentos ficam esmaecidos atrás das linhas, e uma linha que não transporta uma corrente fica cinza.




![A planta colorida por temperatura: as linhas e os equipamentos quentes ficam vermelhos, os frios ficam azuis, e o painel no canto inferior esquerdo mostra a escala.](images/screens_3d/colour_temperature.jpg)

*A planta colorida por temperatura: as linhas e os equipamentos quentes ficam vermelhos, os frios ficam azuis, e o painel no canto inferior esquerdo mostra a escala.*



- **A escala:** temperatura e pressão vão do azul ao vermelho passando pelo cinza, com o cinza em 25 °C e 1 atm, para que você distinga as linhas quentes das frias e a pressão do vácuo num relance. As outras variáveis vão de um azul claro a um azul escuro. A vazão mássica começa numa escala logarítmica, porque as vazões de uma planta muitas vezes abrangem várias ordens de grandeza, e a caixa Log liga ou desliga essa escala para as outras variáveis que não podem ser negativas.

- **A faixa:** a escala vai do menor ao maior valor da planta. Se você digitar uma base ou um topo no painel, nas unidades do fluxograma, a escala os mantém, e Auto a leva de volta à faixa da planta.

- **Lendo um valor:** quando você passa o mouse sobre uma linha ou um item, o cartão sob o ponteiro acrescenta o seu valor. O isolamento fica oculto enquanto o modo está ligado, para que você veja a cor das linhas.

- **Simulações dinâmicas:** enquanto uma simulação dinâmica roda, as cores acompanham os novos valores, e a velocidade é a do tubo que a janela desenha.

- **Salvamento e scripts:** o DWSIM salva o modo com a simulação, e a janela o assume de novo quando abre, inclusive quando grava um voo (flyby). Num script, Plant3D.Of(fs).Colour define o modo (By, ByFraction, Range, Log e Off) e lê o valor que colore cada linha (Values).




![As linhas coloridas pela fração molar de etanol, com os equipamentos esmaecidos atrás delas.](images/screens_3d/colour_fraction.jpg)

*As linhas coloridas pela fração molar de etanol, com os equipamentos esmaecidos atrás delas.*



#### Espaçamento entre os equipamentos

X, ou Verificação de espaçamento entre os equipamentos (Spacing check between the equipment) no menu Camadas (Layers), verifica as distâncias mínimas entre os equipamentos e entre os equipamentos e a área da planta. O DWSIM atribui a cada item uma classe a partir da sua operação unitária e do seu tamanho (forno, compressor, bomba, reator, coluna, vaso, trocador de calor, resfriador a ar, tanque, armazenamento pressurizado, tocha, torre de resfriamento e pipe rack), e atribui também uma classe a cada objeto da área da planta (edificação ocupada, outra edificação, via e cerca). Uma tabela de distâncias típicas entre as classes, extraída de práticas públicas, diz a que distância eles precisam ficar uns dos outros, medida de borda a borda em planta. Quando dois deles estão mais próximos do que isso, uma linha vermelha liga os seus pontos mais próximos e mostra a distância que existe e a que a tabela exige.




![A verificação de espaçamento enquanto uma bomba é arrastada: as linhas âmbar mostram os pares que ficariam próximos demais, e o painel lista os pares e edita a tabela.](images/screens_3d/spacing.jpg)

*A verificação de espaçamento enquanto uma bomba é arrastada: as linhas âmbar mostram os pares que ficariam próximos demais, e o painel lista os pares e edita a tabela.*



- **Enquanto você arrasta:** no modo de edição, a janela mede a cada quadro a distância entre os itens que você arrasta e os seus vizinhos, e desenha em âmbar os pares que ficariam próximos demais. Quando você os solta, o DWSIM verifica a planta de novo, e o resultado dessa verificação é o que vale.

- **A tabela:** o painel no canto inferior esquerdo lista os pares (um clique os enquadra na vista), define a distância de um par de classes ou a devolve ao valor padrão, e muda a classe do item selecionado ou o deixa de fora da verificação. As distâncias típicas são um ponto de partida, por isso substitua-as pelas distâncias da sua empresa ou da norma do projeto. Num script, Plant3D.Of(fs).Spacing define as distâncias e as classes, verifica a planta, e exporta e importa a tabela como CSV.

- **Verificação do Fluxograma:** depois que a planta é arranjada na janela 3D, a Verificação do Fluxograma (Flowsheet Check) também lista os pares que estão próximos demais.

#### Envelopes de manutenção, áreas de apoio e bases de guindaste

Shift+X, ou Envelopes de manutenção e bases de guindaste (Maintenance envelopes and crane pads) no menu Camadas (Layers), mostra o espaço de que a manutenção da planta precisa. O DWSIM reserva um envelope para cada serviço a partir do gabarito e do tamanho do item: o feixe tubular de um trocador casco e tubo sai pelo lado do carretel, os tubos de um resfriador a ar saem ao longo do seu comprimento, o rotor e o motor de uma bomba ou de um compressor saem pelo lado do acionador, e os internos de uma coluna e o catalisador de um reator descem até uma área de descida no nível do solo. Os filtros recebem o espaço para a retirada dos seus elementos, e as válvulas em linhas a partir de 8 in recebem o espaço para serem içadas. Um envelope fica verde quando está livre e vermelho quando um item, uma linha ou uma edificação da área da planta está dentro dele, e o seu rótulo diz o que está atrapalhando. As linhas do próprio item não contam, porque elas se conectam aos bocais dele.




![A camada de manutenção: os envelopes da bomba e do trocador, as áreas de apoio em âmbar, e a base de guindaste do feixe tubular, com o caminho do gancho desde a base até o içamento.](images/screens_3d/maintenance.jpg)

*A camada de manutenção: os envelopes da bomba e do trocador, as áreas de apoio em âmbar, e a base de guindaste do feixe tubular, com o caminho do gancho desde a base até o içamento.*



- **Áreas de apoio:** o DWSIM propõe uma área de apoio ao lado de cada grupo de equipamentos, no primeiro lado que estiver livre, com comprimento suficiente para que a maior peça do grupo possa sair. No modo de edição, você pode arrastar uma área de apoio para outro lugar, e o DWSIM a mantém lá.

- **Acesso:** um veículo de 3 m de largura precisa chegar a cada área de descida, feixe e área de apoio a partir de uma via da área da planta, sem passar por itens, edificações, cercas ou muros. Uma via que cruza uma cerca é o portão dessa cerca. Quando a área da planta não tem vias, o veículo vem da borda da planta. Os lugares que um veículo não alcança ficam vermelhos.

- **Bases de guindaste:** cada içamento pesado (um feixe tubular, um rotor de compressor, os internos de uma coluna ou o catalisador de um reator) recebe uma base de guindaste de 8 por 8 m em terreno livre, dentro do raio de trabalho do guindaste, que é de 20 m por padrão, e com acesso a partir de uma via. A linha azul mostra o caminho do gancho: ele sobe a partir da base, passa por cima na altura da coisa mais alta entre a base e o içamento mais 3 m de folga, e desce até o içamento. Um içamento fica vermelho quando alguma coisa está acima dele, quando esse giro passa do gancho mais alto do guindaste (40 m por padrão) ou quando a base está além do raio de trabalho. No modo de edição, você pode arrastar uma base para outro lugar. O DWSIM não verifica a capacidade do guindaste, porque não conhece os pesos dos equipamentos.

- **O painel:** o painel no canto inferior esquerdo lista primeiro os lugares que precisam de espaço ou de acesso. Quando você escolhe um envelope, Outro lado (Other side) o vira para o outro lado do seu item, e Deixar de fora (Leave out) o retira da planta quando a equipe faz esse serviço de outra maneira. A lista ao lado desses botões traz de volta um envelope que você deixou de fora, e o raio de trabalho e o gancho mais alto do guindaste são definidos logo abaixo.

- **Scripts e o assistente:** Plant3D.Of(fs).Maintenance lista os envelopes, as áreas de apoio, o acesso e as bases de guindaste, e também os vira, os deixa de fora e os posiciona. O assistente de IA lê e altera as mesmas coisas com as suas ferramentas spacing, maintenance e maintenance_edit.

- **A área da planta própria da janela:** enquanto a janela desenha uma área da planta própria (a cerca, a via, a sala de controle e os veículos) porque você não adotou uma, o DWSIM considera essa área nas áreas de apoio, no acesso e nas bases de guindaste, como considera uma área da planta que você adotou.

#### Medição e caixa de corte

Shift+M, ou Medir entre dois pontos da planta (Measure between two points of the plant) no menu Camadas (Layers), faz medições na planta. Clique onde a medida começa e onde ela termina: cada clique põe um ponto na superfície sob o ponteiro (um item, uma linha, uma estrutura ou uma edificação da área da planta, ou o solo onde não há mais nada). A janela desenha a distância com os seus catetos horizontal e vertical, e o painel no canto inferior esquerdo mostra os dois pontos no sistema de coordenadas da planta, a distância, a sua parte horizontal com as suas componentes leste e norte, e a diferença de altura. Um terceiro clique começa uma nova medida, e Esc ou um clique direito encerra a medição.




![Uma medida entre uma plataforma de válvula e um controlador de nível: a distância, os seus catetos horizontal e vertical, e os dois pontos no painel.](images/screens_3d/measure.jpg)

*Uma medida entre uma plataforma de válvula e um controlador de nível: a distância, os seus catetos horizontal e vertical, e os dois pontos no painel.*



Shift+S, ou Caixa de corte (Section box) no menu Camadas (Layers), corta a planta com uma caixa, para que você possa ver o interior de uma unidade, um nível de uma estrutura ou as tubulações atrás de um vaso. A caixa começa em volta da planta inteira, e o painel move cada uma das suas seis faces. Ajustar à seleção (Fit to the selection) a coloca em volta dos equipamentos selecionados, 2 m além deles, e Planta inteira (Whole plant) a coloca de volta em volta da planta. A janela corta as peças na placa de vídeo e pinta o interior delas de laranja, para que um vaso ou um tubo cortado pareça sólido. Os rótulos e as peças com materiais próprios, como vidro e pessoas, só aparecem enquanto estão dentro da caixa, e as nuvens de pontos usam a mesma caixa como corte. Enquanto a caixa está ligada, uma medida só cai sobre o que a caixa mostra, e a caixa acompanha as mudanças da planta até você desligá-la.




![A planta cortada a 2.5 m pela caixa de corte: os vasos e os tubos mostram o seu interior em laranja.](images/screens_3d/section.jpg)

*A planta cortada a 2.5 m pela caixa de corte: os vasos e os tubos mostram o seu interior em laranja.*



#### Exportando a planta

Exportar a planta (Export the plant), na barra inferior, grava a planta num arquivo para outros programas, ou para pessoas que não têm o DWSIM. Por padrão, o arquivo vai para a pasta da simulação, e você escolhe um de três formatos:

- **Modelo 3D (glTF, .glb):** a planta como ela é desenhada, com os seus equipamentos, linhas, pipe rack, isolamento, modelo da planta, estruturas e área da planta. Cada item e cada linha é um nó com o nome da sua tag, e ele leva o seu tipo e os valores do seu cartão como extras do glTF. O Blender, os visualizadores web, os motores de jogos e o PowerPoint leem esse formato.

- **Modelo IFC 4 (.ifc):** cada item e cada linha se torna um elemento IFC do seu tipo (uma bomba, um compressor, um trocador de calor, um tanque, uma válvula ou um segmento de tubo, ou então um proxy), com os seus triângulos em metros no sistema de coordenadas da planta, as suas cores e um conjunto de propriedades chamado DWSIM com a sua tag, o seu tipo e os valores do seu cartão. O pipe rack, as estruturas e as edificações da área da planta entram como proxies. O Navisworks, o Revit, o BIMcollab e outros visualizadores de IFC abrem esse arquivo.

- **Página web para qualquer navegador (.html):** um único arquivo com a planta dentro e um pequeno visualizador próprio, que abre em qualquer navegador sem o DWSIM e sem a rede. Arraste para girar a planta, arraste com o botão direito para movê-la e use a roda para dar zoom. Quando você clica num item, a página mostra o cartão dele.




![A página web exportada num navegador: um clique em V-200 mostra o cartão dele.](images/screens_3d/web_page.jpg)

*A página web exportada num navegador: um clique em V-200 mostra o cartão dele.*



Num script, Plant3D.Of(fs).Export(path) grava os mesmos arquivos sem abrir a janela, no formato que a extensão do caminho indica, e o assistente de IA faz o mesmo com a sua ferramenta dwsim_3d_export.

As árvores, os veículos e as pessoas em volta da planta ficam fora do GLB e da página web, porque deixam os arquivos várias vezes maiores. Se você os quiser, marque **Incluir as árvores, os veículos e as pessoas em volta da planta** na caixa de diálogo de salvar. O menu CAD do fluxograma tem a mesma exportação em **Exportar Planta 3D (GLB, IFC, Página Web)**, e a sua caixa de diálogo de salvar oferece cada formato com ou sem os arredores. O DWSIM grava o arquivo em segundo plano e avisa no registro quando ele está pronto.

#### Sequência de construção (4D)

Shift+C, ou **Sequência de construção (4D)** no menu Camadas (Layers), mostra a planta numa data da sua construção. O DWSIM propõe a sequência em seis etapas ao longo do período de construção, que é o período da análise técnico-econômica (TEA) quando o fluxograma tem uma, ou 24 meses quando ele não tem.

- **Preparação do terreno e fundações:** do início até 20 % do período, com a área da planta, as suas edificações e os seus objetos.

- **Estruturas metálicas e racks de tubulação:** de 12 % a 40 %, com os pipe racks e as estruturas de acesso.

- **Montagem dos equipamentos:** de 30 % a 62 %, com os equipamentos um após o outro, começando pelos maiores.

- **Tubulação e instrumentos:** de 45 % a 82 %, com as linhas depois dos equipamentos que elas ligam e, em seguida, as válvulas de controle e os instrumentos.

- **Isolamento e pintura:** de 72 % a 92 %, com o isolamento.

- **Comissionamento:** de 90 % até o fim.

O controle deslizante do painel escolhe o dia, e **Reproduzir** avança no tempo a uma semana, um mês ou três meses por segundo. Um item concluído aparece normalmente, um equipamento em construção tem uma caixa laranja translúcida em volta dele, uma linha em construção fica laranja, e um item que ainda não começou fica oculto. O painel mostra a data, a etapa, a fração dos equipamentos e das linhas concluídos e, quando o fluxograma tem uma análise TEA, o custo até a data. O custo distribui o preço de compra de cada equipamento pelos seus dias e o restante do capital pelas outras etapas, na proporção da duração delas. A tabela do painel muda a etapa, o início e a duração de um item, e **Voltar às datas do DWSIM** e **Reiniciar a sequência** devolvem ao DWSIM um item ou a sequência inteira; cada mudança é um passo do desfazer. O início e a duração da construção ficam no alto do painel.




![A planta de separação em dois estágios no primeiro dia do segundo ano da sua construção: V-200 está sendo montado e três linhas estão sendo tubuladas.](images/screens_3d/construction.jpg)

*A planta de separação em dois estágios no primeiro dia do segundo ano da sua construção: V-200 está sendo montado e três linhas estão sendo tubuladas.*



Num script, Plant3D.Of(fs).Construction dá o plano com as suas datas e o seu custo, e muda o início, a duração, uma etapa ou um item; o assistente de IA faz o mesmo com as suas ferramentas de construção.

#### Realidade virtual

Você pode percorrer a planta como o operador de campo num headset de RV para PC, como um Meta Quest com Link ou Air Link, um Valve Index, um HTC Vive ou um headset Windows Mixed Reality. Primeiro, inicie o runtime OpenXR do headset (o SteamVR ou o aplicativo Meta Quest Link) e defina-o como o runtime ativo. Depois escolha **CAD \> Andar pela Planta em RV (DWSIM 3D)** no DWSIM. Se a janela 3D já estiver aberta para o fluxograma, o DWSIM a fecha e a abre de novo em RV, porque o headset inicia junto com a janela. Você começa na porta da sala de controle, como o operador de campo faz na tela, e o kit de equipamento de proteção se abre no tablet. Os controles tomam o lugar das teclas:

- **Analógico esquerdo:** anda na direção para onde você olha, e corre quando você o pressiona.

- **Analógico direito:** gira você 30 graus para a esquerda ou para a direita. Quando você o empurra para a frente, ele mira um arco de teletransporte, e você salta para o fim do arco quando o solta.

- **Gatilho direito:** aponta para um item e mostra o cartão dele sobre o seu pulso esquerdo.

- **A:** usa o que está perto: segura uma válvula, lê um mostrador, e segura ou solta uma escada.

- **B:** solta uma válvula ou fecha o painel que está aberto.

- **X:** abre o rádio.

- **Y ou o botão de menu:** mostra ou oculta o tablet na sua mão esquerda.

Enquanto você segura uma válvula, o analógico direito a abre e a fecha. Quando você lê um mostrador, um teclado numérico aparece no tablet, e você digita a leitura com o ponteiro direito e o gatilho. O tablet leva os painéis da janela, por isso o rádio, o kit e os menus funcionam em RV do mesmo jeito que na tela. Em RV, a janela usa no máximo a qualidade média, para que o headset mantenha a sua taxa de quadros. Se o headset não iniciar, a janela diz o motivo e continua na tela.




![O operador de campo em RV ao lado de V-200, com o cartão do vaso sobre o pulso esquerdo.](images/screens_3d/vr.jpg)

*O operador de campo em RV ao lado de V-200, com o cartão do vaso sobre o pulso esquerdo.*



#### Sala de controle, rondas e manutenção

Você pode construir uma sala de controle a partir da categoria Edificações (*Buildings*) do menu Área da planta (*Site*) (veja Construção da área da planta, mais adiante). De tempos em tempos, um operador ou um engenheiro sai dela, visita de duas a quatro unidades (primeiro as que estão em alarme), para em cada uma para escrever uma nota sobre o alarme, o erro ou os principais valores dela, e volta. Equipes de manutenção também saem, colocam cones e fitas em volta de uma unidade e soldam, esmerilham, martelam ou apertam parafusos lá por um tempo, com faíscas e sons, e uma segunda pessoa faz a vigia de incêndio enquanto o soldador trabalha. K, ou a última linha do menu Área da planta, mostra o painel com as últimas notas e os últimos serviços.

As pessoas têm todos os tons de pele e usam o equipamento de proteção que o seu trabalho exige: todos usam capacete (branco para os engenheiros), óculos de segurança, luvas e colete de alta visibilidade, o soldador acrescenta uma máscara de solda e um avental de couro, quem esmerilha acrescenta um protetor facial, e quem esmerilha ou martela acrescenta protetores auriculares.

As pessoas das rondas são a equipe da planta, que o DWSIM salva com o fluxograma. Um fluxograma começa com quatro pessoas, Carlos Lima, Ana Ribeiro, Daniel Wagner e Nicolas Spogis, uma para cada personagem realista, e o painel das rondas (K) as lista. Ali você pode renomear uma pessoa, mudar a função (operador, mecânico ou engenheiro), o personagem e a cor do macacão, acrescentar uma pessoa ou tirá-la. Uma pessoa que está fora não sai de novo até voltar.

A linha Vistoria do painel manda uma pessoa vistoriar todas as unidades ou as selecionadas. A pessoa as visita na ordem do caminho, escreve uma anotação em cada uma e, de volta, manda o relatório ao DWSIM: a anotação, o estado e os valores de cada unidade, o tempo e a distância percorrida. O DWSIM guarda os últimos 50 relatórios com o fluxograma. A FluentAPI faz o mesmo com Plant3D.Of(flowsheet).Crew: Inspect faz a pessoa andar a vistoria na janela aberta e espera o relatório, ou a calcula na hora quando a janela não está aberta, e Reports lê os relatórios. O DWSIM Assistant tem as ferramentas dwsim_3d_crew, dwsim_3d_crew_edit, dwsim_3d_crew_inspect e dwsim_3d_crew_inspections.

#### Dentro da sala de controle

A sala de controle da planta tem um interior em que você pode entrar e de onde pode trabalhar. O seu prédio tem a sala principal, uma sala de equipamentos com os racks de servidores e os gabinetes dos CLPs, uma copa, dois banheiros e um corredor que os liga. A sala principal tem as mesas dos operadores ao longo de três paredes e mantém o seu centro livre, como as salas de controle de plantas com várias unidades. A quarta parede tem a porta, o relógio e as telas das câmeras de segurança, e uma faixa de janelas altas olha para a planta por cima das mesas.




![A sala de controle da planta, com a planta ao lado.](images/screens_3d/room_building.jpg)

*A sala de controle da planta, com a planta ao lado.*



**Entrar e sentar:** Entrar na sala de controle (*Go into the control room*) e Sentar na sua mesa (*Sit at your desk*), no menu Sala de controle (*Control room*) da barra inferior, levam a pessoa do modo de caminhada até a entrada do prédio ou até a mesa livre. Quando você entra, a porta se abre, a câmera enxerga apenas o interior, e a sala tem a sua própria luz. Na mesa livre, a tecla E senta e a vista vai para os olhos do operador. O botão direito do mouse gira a cabeça, e a tecla E ou Esc levanta de novo.

**Os monitores:** cada mesa responde por uma área da planta. O DWSIM divide as operações unitárias, na ordem em que o material passa por elas, em tantas áreas quantas são as mesas, e as mesas que sobram, além das unidades, observam o fluxograma inteiro. Em uma mesa de quatro monitores, dois mostram a área da mesa, um mostra o fluxograma inteiro e um mostra as tendências da área, como o DWSIM as desenha. Um clique em um monitor o aproxima: então um clique seleciona o objeto sob o ponteiro, um clique duplo abre o seu editor no DWSIM, arrastar desloca a vista, a roda aplica zoom, a tecla Home enquadra a tela de novo, e Esc volta para a mesa. A janela pede ao DWSIM apenas os monitores que a câmera enxerga, no tamanho que eles ocupam na tela.




![A sala principal da sala de controle, com os operadores nas suas mesas e o supervisor do turno.](images/screens_3d/room_main.jpg)

*A sala principal da sala de controle, com os operadores nas suas mesas e o supervisor do turno.*



**As câmeras de segurança:** as telas da parede da frente mostram os objetos Câmera de segurança (*Security Camera*) da planta (uma câmera em um poste de 6 m, na categoria Segurança do menu Área da planta). Quando a planta não tem nenhuma, a janela coloca uma câmera ao lado de cada área das mesas, olhando para ela. Quando há mais câmeras do que telas, a última tela mostra quatro delas ao mesmo tempo, e o nome de cada câmera e a hora aparecem sobre a sua imagem.




![As telas das câmeras de segurança na parede da frente da sala principal.](images/screens_3d/room_cameras.jpg)

*As telas das câmeras de segurança na parede da frente da sala principal.*



**O arranjo:** Arranjo da sala de controle (*Arrangement of the control room*), no menu Sala de controle, define o número de mesas (1 a 12), a unidade na placa de cada mesa, o número de monitores de cada mesa (2 a 4) e a grade das telas das câmeras. Aplicar salva o arranjo no fluxograma, e o prédio muda de tamanho de acordo com ele.




![O arranjo da sala de controle, a partir do menu Sala de controle.](images/screens_3d/room_arrangement.jpg)

*O arranjo da sala de controle, a partir do menu Sala de controle.*



**Tamanhos e pessoas:** os tamanhos seguem valores de referência ergonômicos. A sala principal tem pelo menos 9 m² para cada mesa, as mesas têm 0,74 m de altura, e os monitores ficam a cerca de 0,88 m dos olhos de quem está sentado. Em uma pilha de 2 x 2, a fileira de cima se inclina em direção aos olhos, e uma mesa de dois ou três monitores mantém todos abaixo da linha de visão. Os operadores se sentam nas mesas, alguém fica em pé junto à cafeteira, e o supervisor do turno caminha atrás das mesas. Dentro da sala de controle as pessoas são sempre as realistas, qualquer que seja o estilo da janela. À noite as luzes das salas baixam um pouco.

#### Caminhada pela planta

F2, ou o caminhante da barra inferior, coloca uma pessoa na planta, vista por trás: W, A, S e D (ou as setas) andam, Shift corre, o botão direito do mouse gira a vista, a roda aproxima a câmera, e Esc sai. Os equipamentos, os objetos da área da planta no nível do solo e as cercas bloqueiam a passagem, enquanto os tubos no rack passam por cima. A pessoa sai pela porta da sala de controle, e, quando uma parede fica atrás dela, a câmera se aproxima.

O modo de caminhada é o operador de campo do Simulador de Treinamento de Operadores (*Operator Training Simulator*): com ele, um treinando gira as válvulas e lê os mostradores da planta, fala com o painel por rádio e usa equipamento de proteção. A linha Estação de campo (*Field station*) do painel Configurações permite que a janela 3D de um operador de campo em outro computador se conecte à simulação. A seção sobre o Simulador de Treinamento de Operadores descreve tudo isso.

#### Vídeos de sobrevoo

B, ou o drone da barra inferior, inicia um sobrevoo: a câmera abre na planta inteira, voa até cada unidade na ordem em que o material passa por elas (das alimentações até os produtos), circula em volta da unidade enquanto um cartão mostra a tag, o tipo e os principais valores dela, e termina de novo na planta inteira. B ou Esc interrompe o sobrevoo. Parada do sobrevoo (*Flyby stop*), no painel Configurações (*Settings*), define quantos segundos a câmera fica em cada unidade, para que os cartões possam ser lidos.

CAD \> Gravar Vídeo de Sobrevoo 3D (*CAD Tools \> Record 3D Flyby Video*) grava o sobrevoo em 1920 x 1080 e o salva ao lado da simulação. Se o ffmpeg estiver instalado e no path, o vídeo é um arquivo MP4; caso contrário, é um arquivo AVI.

#### Construção da área da planta

U, ou o ícone Área da planta (*Site*) da barra esquerda, abre o menu Área da planta, à maneira de um jogo de construção de cidades, para a área em volta da planta, e a área da planta é construída no modo de edição. As categorias são Edificações (*Buildings*), Vias e pavimentação (*Roads and paving*), Cercas e barreiras (*Fences and barriers*), Natureza (*Nature*), Veículos (*Vehicles*), Segurança (*Safety*) e Utilidades (*Utilities*), com 60 tipos de objeto ao todo, desde uma sala de controle, um almoxarifado e uma subestação elétrica até vias, estacionamentos, cercas, árvores, rochas, hidrantes, chuveiros de emergência, postes de luz, tanques e uma turbina eólica. Mais duas categorias guardam os seus próprios objetos e os pincéis de terreno. Quando o mouse passa sobre uma categoria, as miniaturas dela abrem ao lado do menu, cada uma com uma imagem do objeto, o nome e o custo estimado dele.

- **Posicionamento:** quando você clica em uma miniatura, um fantasma do objeto segue o mouse em uma grade de 1 m. O fantasma fica verde onde o objeto cabe e vermelho onde ele ficaria sobre os equipamentos ou sobre outro objeto. R o gira, V mostra a próxima aparência dele (árvores, rochas e muitas edificações vêm em várias aparências), e um clique o constrói.

- **Linhas:** vias, caminhos de pedestres, cercas, muros, sebes e fileiras de árvores são desenhados arrastando o mouse, ou clicando nos seus pontos e terminando com um clique duplo ou Enter. Shift prende a linha a passos de 45 graus.

- **Áreas:** pavimentação, cascalho, gramados, bosques, estacionamentos e diques de tanques são desenhados como um retângulo arrastando o mouse, ou como um contorno clicando nos seus cantos.

- **Alteração:** arraste um objeto construído para movê-lo; T o gira, Del o demole e Ctrl+Z desfaz cada passo. Demolir (*Demolish*), no menu Área da planta, é um trator de esteira que remove o que você clica, ou tudo o que um retângulo arrastado toca, e ele não mexe nos equipamentos.

- **A área automática:** até você abrir uma categoria do menu Área da planta pela primeira vez, a janela desenha por conta própria uma cerca, uma via, carros e bosques em volta da planta. Quando você abre uma categoria, esses elementos se tornam objetos que você pode mover ou demolir como qualquer coisa que construir.

- **Os exemplos:** os exemplos que acompanham o DWSIM, e muitos casos da Biblioteca de Casos (*Case Library*), já têm uma área construída em volta da planta, com uma sala de controle, um prédio administrativo, uma oficina, uma subestação, uma portaria, estacionamento e bosques, então eles abrem na janela 3D como uma planta completa.

Os objetos sobem do solo com poeira quando são construídos e afundam quando são demolidos, com sons que seguem a configuração de som. A área da planta é salva no arquivo da simulação.




![O menu Área da planta (<em>Site</em>) com a categoria Edificações (<em>Buildings</em>) aberta. A linha Orçamento da área da planta (<em>Site budget</em>) mostra o custo da área até o momento.](images/screens_3d/site_menu.png)

*O menu Área da planta (<em>Site</em>) com a categoria Edificações (<em>Buildings</em>) aberta. A linha Orçamento da área da planta (<em>Site budget</em>) mostra o custo da área até o momento.*



#### Terreno

Terreno (*Terrain*), a última categoria do menu Área da planta (*Site*), modela o solo com pincéis de três tamanhos: Elevar (*Raise*), Rebaixar (*Lower*), Nivelar (*Level*) (até a altura onde você pressiona), Suavizar (*Smooth*), Lago (*Pond*) (que escava uma bacia e a enche de água) e Drenar (*Drain*). Segure o botão esquerdo e mova o mouse sobre o solo. A plataforma da planta (os equipamentos, a base de concreto e o cascalho em volta dela) fica plana, e o anel do pincel fica vermelho sobre ela. O solo passa de grama a terra nua nas encostas íngremes, e as edificações, as árvores, as vias e as cercas acompanham o solo onde estão.




![Uma área construída em volta da planta: uma sala de controle, um prédio administrativo, uma via de acesso, um estacionamento, um lago e bosques.](images/screens_3d/site.jpg)

*Uma área construída em volta da planta: uma sala de controle, um prédio administrativo, uma via de acesso, um estacionamento, um lago e bosques.*



#### Objetos próprios

A categoria Meus objetos (*My objects*) do menu Área da planta (*Site*) guarda os modelos 3D que você mesmo traz, como árvores, veículos ou edificações comprados em uma loja de modelos. A miniatura Importar... (*Import...*) dessa categoria lê um arquivo nos mesmos formatos do modelo da planta: glTF, GLB, FBX, OBJ, STL, PLY, 3D DWF e IFC, e STEP, IGES, Rhino e FreeCAD por meio do SolidCraft. O DWSIM apoia o modelo na sua base, deduz a unidade dele pelo tamanho quando o arquivo não a informa, e o guarda em uma biblioteca na sua pasta de dados de usuário, com uma imagem para a miniatura. O nome do arquivo dá ao objeto o seu nome e uma categoria: uma árvore é natureza, um caminhão é um veículo, e qualquer outra coisa é utilidades.

Quando um objeto está na biblioteca, você o posiciona, gira, move e demole como os outros, e ele também aparece entre os objetos da sua categoria. Um clique direito na miniatura dele abre um painel onde você muda o nome, a categoria, o custo e a altura dele, ou o retira da biblioteca; o modelo é escalado para a nova altura igualmente em todas as direções. A categoria decide para qual linha do orçamento, e da Análise Tecnoeconômica (*Techno-Economic Analysis*), o custo vai, e o custo fica em zero até você informar um valor.

A simulação guarda só o nome, o tamanho, o custo e uma impressão digital de cada objeto que usa, e nunca o modelo, porque a licença de um modelo comprado raramente permite repassá-lo. Quando a simulação abre em um computador cuja biblioteca não tem o objeto, a janela desenha uma caixa transparente do tamanho dele com um ponto de interrogação, e o orçamento continua a contá-lo.

Um modelo detalhado pode ter milhões de triângulos. Quando um objeto fica pequeno na tela, a janela desenha a imagem dele no seu lugar, então um bosque dessas árvores custa pouco quando visto de longe. Vistas de perto, muitas cópias de um modelo pesado ainda deixam a janela lenta, e a mensagem da importação avisa isso quando um modelo tem mais de 300 000 triângulos.




![A categoria Meus objetos (<em>My objects</em>) do menu Área da planta (<em>Site</em>), com a miniatura Importar... (<em>Import...</em>) e uma árvore importada.](images/screens_3d/site_my_objects.png)

*A categoria Meus objetos (<em>My objects</em>) do menu Área da planta (<em>Site</em>), com a miniatura Importar... (<em>Import...</em>) e uma árvore importada.*



#### Orçamento da área da planta, TEA e LCA

Cada tipo de objeto tem um custo estimado (por unidade, por metro ou por metro quadrado) em dólares americanos de 2026, mostrado na miniatura dele antes de você construí-lo. A linha Orçamento da área da planta (*Site budget*) do menu Área da planta (*Site*) mostra o custo de toda a área, e um clique nela abre um painel com a quantidade e o custo de cada categoria, a terraplenagem (o volume de solo que os pincéis de terreno moveram), e o CO2 incorporado no concreto, no aço e no asfalto da área e no diesel da terraplenagem. Essas são estimativas grosseiras para planejamento, e elas não substituem uma cotação.

O DWSIM guarda um resumo da área da planta na simulação, e duas ferramentas do DWSIM Plus (Patreon) podem usá-lo:

- **Análise Tecnoeconômica** (*Techno-Economic Analysis*): uma opção na aba Custo de capital (*Capital cost*) obtém da área da planta as Edificações Auxiliares (*Auxiliary Buildings*) (as edificações da área), a Preparação do Terreno (*Site Preparation*) (vias, pavimentação, cercas, natureza e terraplenagem) e um item Instalações do Terreno (*Site Facilities*) (segurança, utilidades e veículos), trazidos para a data, o local e a moeda do caso, em vez de percentuais do custo dos equipamentos comprados. A coluna Percentual de (*Percentage of*) mostra 3D site nessas linhas, e, se você desligar a opção, os percentuais voltam.

- **Avaliação do Ciclo de Vida** (*Life Cycle Assessment*): uma opção acrescenta ao inventário a construção da área da planta, como o concreto, o aço, o asfalto e o diesel de terraplenagem que ela consome, distribuída ao longo de uma vida útil da área que você define (20 anos por padrão).

As duas opções vêm desligadas por padrão, e elas só ficam disponíveis quando a simulação tem uma área da planta construída na janela 3D.




![A aba Custo de capital (<em>Capital cost</em>) da Análise Tecnoeconômica (<em>Techno-Economic Analysis</em>) com a opção ligada: Preparação do Terreno (<em>Site Preparation</em>), Edificações Auxiliares (<em>Auxiliary Buildings</em>) e Instalações do Terreno (<em>Site Facilities</em>) vêm da área construída na janela 3D.](images/screens_3d/tea_site.png)

*A aba Custo de capital (<em>Capital cost</em>) da Análise Tecnoeconômica (<em>Techno-Economic Analysis</em>) com a opção ligada: Preparação do Terreno (<em>Site Preparation</em>), Edificações Auxiliares (<em>Auxiliary Buildings</em>) e Instalações do Terreno (<em>Site Facilities</em>) vêm da área construída na janela 3D.*



#### Plataformas, escadas e escadarias

O DWSIM desenha o acesso que os operadores usam para chegar aos equipamentos da planta. Um vaso vertical com mais de 8 m de altura recebe um anel de plataforma a cada 6 m, com guarda-corpo, travessão intermediário e rodapé, e uma escada de marinheiro com gaiola a partir do piso. Quando o volante de uma válvula manual fica a mais de 1.83 m acima do piso e nenhuma plataforma o alcança, o DWSIM adiciona uma plataforma sob o volante, com o volante a 300 mm da borda. O acesso é uma escadaria quando a válvula é de controle de vazão por estrangulamento (uma válvula globo ou angular), porque ela é manobrada com frequência, e uma escada de marinheiro para as outras válvulas, com gaiola acima de 3 m (ISO 14122).

Quando o volante ou a alavanca fica sobre o tampo de um vaso que tem anéis, a plataforma se apoia no vaso e avança sobre o seu anel mais alto, onde começa uma escada de marinheiro curta. O operador sobe a escada com gaiola do vaso até esse anel e depois a escada curta, de modo que um único lance não sobe mais de 10 m (ISO 14122-4).




![O operador do modo caminhada subindo a escada de marinheiro com gaiola de uma coluna, com os anéis de plataforma acima.](images/screens_3d/access_climb.jpg)

*O operador do modo caminhada subindo a escada de marinheiro com gaiola de uma coluna, com os anéis de plataforma acima.*



**Subida:** no modo caminhada, E ao pé de uma escada ou sobre uma plataforma pega a escada. W sobe a 0.45 m/s e S desce, a subida para em cada plataforma, e E desembarca ali ou ao pé da escada. O operador sobe e desce as escadarias e caminha sobre os anéis e as plataformas, e o guarda-corpo segura o operador, exceto onde chega uma escada ou uma escadaria. Uma válvula ou um manômetro está ao alcance entre 0.6 m abaixo dos pés e 2.4 m acima deles.

**Desenho do seu próprio acesso:** quando você importa um modelo de planta ou constrói um, a categoria Acesso (*Access*) do menu Área da planta (*Site*) tem as ferramentas para as plataformas. Plataforma desenha uma plataforma como um contorno: clique nos cantos e termine com um clique duplo ou Enter. PgUp e PgDn mudam a altura, um clique no modelo adota a altura do ponto clicado, e um clique em um volante coloca a plataforma na altura que o alcança. Escada de marinheiro coloca uma escada de marinheiro na borda de uma plataforma, descendo até o piso abaixo dela, com gaiola acima de 3 m. Escada coloca uma escadaria em uma borda, e \[ e \] mudam a inclinação de 30 a 45 graus. Editar muda a proteção, o nome, a altura ou a gaiola de um item, ou o remove. Em um modelo importado, as plataformas são apenas dados sobre a estrutura de aço: elas fornecem o piso, a subida e o estudo, e um contorno as mostra enquanto você edita.




![Uma plataforma desenhada como um contorno com a ferramenta Plataforma da categoria Acesso.](images/screens_3d/access_platform.jpg)

*Uma plataforma desenhada como um contorno com a ferramenta Plataforma da categoria Acesso.*



**Propostas e reconhecimento:** quando o fluxograma tem um modelo importado ou um acesso do usuário, o DWSIM não adiciona plataformas por conta própria. Propostas lista as válvulas que um acesso ainda não alcança, com uma plataforma para cada uma, e você aceita ou descarta cada proposta. Procurar no modelo lê o modelo importado e os planos das nuvens de pontos e encontra as plataformas (chapas planas acima de 0.5 m com mais de 1 m²), as escadas (pares de montantes com degraus, e suas gaiolas) e as escadarias (longarinas com degraus). Você mantém ou descarta o que ele encontra. As classes de um arquivo IFC e os nomes de uma árvore E3D ajudam onde a forma sozinha não decide.




![As plataformas que o DWSIM propõe nas válvulas que um acesso não alcança.](images/screens_3d/access_proposals.jpg)

*As plataformas que o DWSIM propõe nas válvulas que um acesso não alcança.*



**Salvo com o fluxograma:** o acesso do usuário é salvo no fluxograma com a origem de cada item: desenhado pelo usuário, aceito de uma proposta, encontrado no modelo importado ou encontrado em uma nuvem de pontos. O estudo de trabalho em altura da PrHA lê tudo isso, junto com o acesso que o DWSIM desenha.

#### O sistema de alívio

A categoria Alívio (*Relief*) do menu Área da planta desenha o sistema de alívio de que a planta precisa, a partir de uma triagem pelas normas API 520 e API 521. Todo vaso, tambor, coluna e tanque pressurizado recebe uma válvula de alívio de pressão ajustada na sua pressão de projeto, que é o maior valor entre a pressão de operação mais 10 % e mais 1.7 bar (manométrico), a menos que você digite uma. Sua carga é a maior entre a do fogo, a partir da área molhada até 7.6 m acima do piso, e a do bloqueio da saída de vapor, e seu orifício é a letra da API 526 que a API 520 pede. Um fluido que queima ou envenena vai para o flare, e água, nitrogênio, oxigênio, argônio, dióxido de carbono, hélio e ar vão para a atmosfera. Um tanque atmosférico respira por válvulas de pressão e vácuo (API 2000), por isso não recebe válvula de alívio.

**O painel:** Sistema de alívio abre o painel. Ele tem a chave que desenha o sistema na planta, uma frase com o flare, as faixas do tipo de flare, e uma linha para cada válvula com seu equipamento, sua pressão de ajuste (digite a sua ali), sua carga, o caso que governa, seu orifício e para onde ela alivia. Uma válvula pode ser deixada de fora.




![O painel do sistema de alívio, com as válvulas da planta e o flare de que elas precisam.](images/screens_3d/relief_panel.png)

*O painel do sistema de alívio, com as válvulas da planta e o flare de que elas precisam.*



**Na planta:** cada válvula fica sobre um tubo de subida no topo do seu equipamento, com sua alavanca de acionamento, para que o acesso da planta a alcance. Os ramais descem 1 em 100 até o header, e o header corre sobre o pipe rack e desce 1 em 500 até o vaso de knock-out, 15 m antes do flare. Um flare de solo fechado atende até 50 t/h, um flare elevado até 500 t/h, e acima disso um flare elevado com um vaso de knock-out maior e um vaso de selagem. Você pode mudar essas faixas no painel. O DWSIM coloca o flare no lado da planta oposto à sala de controle, na distância que mantém 1.58 kW/m² no equipamento mais próximo, e Mover o flare o coloca onde você clicar. Uma válvula que alivia para a atmosfera recebe um respiro que termina 3 m acima das plataformas em um raio de 15 m dele.




![As válvulas de alívio nos separadores, o header até o vaso de knock-out e o flare elevado.](images/screens_3d/relief_plant.jpg)

*As válvulas de alívio nos separadores, o header até o vaso de knock-out e o flare elevado.*



**A rede de flare:** com a Rede de Tubulações (*Pipe Network*) do DWSIM Premium+, Montar a rede de flare no fluxograma transforma o sistema em uma rede que o fluxograma calcula (RELIEF-NET). A rede tem um dispositivo de alívio para cada válvula, os ramais e o header com os comprimentos e as elevações de seus trajetos na planta, o vaso de knock-out, a linha até o flare, a chaminé e o queimador. Todas as válvulas aliviam sua carga governante ao mesmo tempo, de modo que a rede verifica as contrapressões do header de forma conservadora, e seus Cenários de Alívio (*Relief Scenarios*) dividem as cargas por contingência. Para montá-la de novo, exclua primeiro a rede. Sem o Premium+, o painel mostra apenas a triagem.

#### A drenagem

A categoria Drenagem (*Drainage*) do menu Área da planta desenha a drenagem da planta. Uma válvula de dreno manual fica no fundo de cada vaso, coluna e tanque, na carcaça de cada bomba e nos pontos baixos das linhas de líquido. Quando um dreno recebe um fluido que queima ou envenena, ele vai para o dreno fechado: um header enterrado até o vaso de dreno fechado, cuja bomba envia o líquido para o tanque de slop. Quando recebe água ou um fluido inerte, ele vai para um funil do dreno de água oleosa, que segue para o separador água-óleo. Um dreno perigoso acima de 10 barg recebe duas válvulas em série.

**Águas pluviais:** a área de processo pavimentada, 3 m ao redor dos equipamentos, tem uma mureta, e sua chuva escoa por uma caixa coletora a cada 400 m² até o separador. A vazão segue o método racional, Q = C i A, com 120 mm/h e C = 0.9, a menos que você os mude, e a tubulação até o separador é dimensionada por Manning, a seção plena. O separador segue a API 421: gotas de óleo de 150 µm sobem a 1.8 mm/s, sua área horizontal é 1.6 Q / Vt, e seu comprimento é cinco vezes sua largura. Ele envia seu óleo para o tanque de slop e sua água para o tratamento de efluentes, que descarta no ponto de lançamento.




![A drenagem ao lado da planta: o vaso de dreno fechado em seu poço com sua bomba, o separador água-óleo, o tanque de slop em sua bacia de contenção e o tratamento de efluentes.](images/screens_3d/drainage_plant.jpg)

*A drenagem ao lado da planta: o vaso de dreno fechado em seu poço com sua bomba, o separador água-óleo, o tanque de slop em sua bacia de contenção e o tratamento de efluentes.*



**O painel:** Drenagem abre o painel. Ele tem a chave, três frases com o vaso e sua bomba, as águas pluviais e o separador, os campos da chuva, do escoamento superficial e da pressão do bloqueio duplo, e uma linha para cada ponto de dreno com seu tipo, seu fluido, sua temperatura e pressão, o dreno para onde ele vai e suas válvulas. Você pode enviar um dreno para o outro dreno ou deixá-lo de fora, e duas ferramentas movem o separador e o tanque de slop. As linhas enterradas ficam sob a terra, e a janela mantém o terreno ao nível do piso sobre elas.




![O painel da drenagem, com os pontos de dreno da planta.](images/screens_3d/drainage_panel.png)

*O painel da drenagem, com os pontos de dreno da planta.*



**No estudo:** as válvulas de dreno são válvulas manuais da planta, de modo que o acesso e a ergonomia da PrHA as encontram. A PrHA também verifica o que cada dreno recebe, para onde ele vai e por quantas válvulas.

#### Importação de um modelo 3D da planta

Quando a planta já tem um modelo 3D, como o modelo de um programa de projeto de plantas, um arquivo IFC ou STEP dos projetistas ou um escaneamento de uma planta em operação, a janela 3D pode mostrar esse modelo no lugar dos equipamentos que o DWSIM desenha. A janela divide o modelo em equipamentos, tubulação, estrutura e obras civis, propõe o objeto do fluxograma que cada item de equipamento representa, e permite que você verifique e corrija as propostas em uma revisão. O arquivo do modelo fica onde está: a simulação guarda o caminho dele, tanto como está quanto relativo ao arquivo da simulação, e o DWSIM guarda uma cópia preparada do modelo na sua pasta de dados de usuário.

##### Formatos

- **glTF, GLB, OBJ, STL e PLY:** o DWSIM os lê, com os nomes e as cores dos objetos quando o arquivo os tem.

- **FBX:** a janela 3D o converte.

- **3D DWF e DWFX:** os arquivos que o Navisworks e os programas de projeto de plantas publicam. O DWSIM lê a árvore do modelo (áreas, equipamentos, linhas) e o nome de cada objeto.

- **IFC (IFC2x3 e IFC4):** o DWSIM lê a tag e o nome de cada elemento, os conjuntos que o contêm, a cor e a classe dele. A classe diz se o elemento é um equipamento (um tanque, uma bomba), um tubo ou uma parte da estrutura.

- **STEP, IGES, Rhino (.3dm) e FreeCAD (.fcstd):** o SolidCraft os converte, então ele precisa estar instalado. Os produtos do arquivo mantêm os seus nomes.

Quando um arquivo não informa a sua unidade ou o seu eixo vertical, o DWSIM os deduz pelo tamanho do modelo. A primeira importação move o modelo para que o centro da sua planta fique na origem e o seu ponto mais baixo fique no solo.

##### Importação do modelo

Importar... (*Import...*) na linha Modelo da planta (*Plant model*) do painel Configurações (*Settings*) abre o diálogo de arquivos. O DWSIM lê o modelo em segundo plano, e a linha de status mostra o andamento da importação; um modelo de alguns milhões de triângulos leva de alguns segundos a um minuto. O modelo então aparece na planta, e a linha Mostrar (*Show*) liga e desliga o modelo e os equipamentos que o DWSIM desenha. Remover (*Remove*) retira o modelo da simulação, e Ctrl+Z o traz de volta.

Quando você abre a simulação em outro computador, o DWSIM procura o arquivo do modelo no caminho dele e ao lado do arquivo da simulação, e prepara o modelo de novo quando encontra o arquivo. Se o DWSIM não encontrar o arquivo, a janela desenha os equipamentos como faz sem um modelo.

Quando os projetistas salvam uma nova revisão do arquivo do modelo sobre a antiga, o DWSIM percebe isso enquanto a janela 3D está aberta e lê o modelo de novo no lugar do antigo. Os grupos que você criou mantêm as suas ilhas, cada objeto do fluxograma mantém o grupo que contém a maioria das suas ilhas antigas, e os cortes são refeitos onde estavam. A linha de status diz o que foi mantido, e o que não foi encontrado de novo aparece na revisão. Ctrl+Z volta à revisão anterior até você abrir a janela de novo.

##### Equipamentos, tubulação e estrutura

O DWSIM divide o modelo em grupos, e cada grupo é equipamento, tubulação, estrutura ou obras civis. Quando o arquivo guarda uma árvore de objetos, os grupos vêm da árvore: as palavras dos nomes dizem o que um ramo contém (EQUIPMENT, PIPING, STRUCTURE, CIVIL e as formas delas em português), e um objeto cujo nome traz uma tag, como V-100 ou P-250A, é um item de equipamento. Quando o modelo é uma malha única, os grupos vêm das formas. Um corpo redondo do tamanho de um vaso é um vaso ou uma coluna, e ele leva os bocais, os tampos, as saias e as plataformas que o tocam; os tubos e as conexões que se tocam formam linhas; uma caixa compacta do tamanho de uma máquina é uma máquina; e o resto é estrutura. Quando uma linha toca dois itens de equipamento, ela os une, como faz um tubo da planta.

Em seguida, o DWSIM propõe, para cada item de equipamento, o objeto do fluxograma que ele representa. A tag é o que mais pesa: quando o item e o objeto têm a mesma tag, ou quando o nome do item é a tag do objeto, a proposta é praticamente certa. Quando os itens não trazem tags, o DWSIM compara o tipo de equipamento, o tamanho, a posição na planta e as linhas que o ligam aos outros, e só propõe os casos claros. Corresponder (*Match*) propõe de novo depois que você altera o fluxograma, e mantém as escolhas que você já fez.

##### A revisão

Revisar (*Review*) mostra o modelo com os seus grupos em cores: verde para os equipamentos que representam um objeto do fluxograma, amarelo para uma proposta, cinza para os equipamentos sem objeto, azul para a tubulação, e areia e marrom para a estrutura e as obras civis. O painel lista os equipamentos com as propostas e, para o grupo selecionado, mostra o tamanho, o número de ilhas e os motivos da proposta.

- **Seleção:** um clique seleciona um grupo, Ctrl+clique adiciona grupos à seleção, Alt+clique escolhe ilhas isoladas de um grupo, e um clique duplo enquadra o grupo.

- **Escolha do objeto:** Aceitar (*Accept*) aceita a proposta, Limpar (*Clear*) descarta o objeto, e Atribuir (*Assign*) escolhe outro objeto da lista. Adicionar (*Add*) faz o grupo representar mais um objeto, como quando o fluxograma desenha um trocador de calor como dois aquecedores. Criar no fluxograma (*Create in flowsheet*) adiciona um objeto do fluxograma do tipo do grupo, onde o grupo está.

- **Correção dos grupos:** Definir papel (*Set role*) muda o que os grupos selecionados são (equipamento, tubulação, estrutura, obras civis ou oculto), Unir (*Join*) junta os grupos selecionados em um só, e Separar (*Split*) faz das ilhas escolhidas com Alt+clique um grupo próprio.

- **Conexões faltando:** a lista mostra os pares de objetos que uma linha do modelo une enquanto uma corrente do fluxograma não os une. Conectar -\> (*Connect -\>*) e Conectar \<- (*Connect \<-*) adicionam a corrente no sentido que você escolher.

Cada alteração é um passo de Ctrl+Z na janela, e o DWSIM guarda os grupos e as escolhas na simulação.




![A revisão de um modelo exportado a partir do exemplo Natural Gas Processing Unit. Cada item traz a tag do seu objeto do fluxograma, então todos os dez itens são propostos (amarelo), e as linhas são azuis.](images/screens_3d/model_review.png)

*A revisão de um modelo exportado a partir do exemplo Natural Gas Processing Unit. Cada item traz a tag do seu objeto do fluxograma, então todos os dez itens são propostos (amarelo), e as linhas são azuis.*



Quando um grupo representa um objeto do fluxograma, a janela desenha o grupo do modelo no lugar do equipamento que o DWSIM constrói, e o objeto recebe do grupo a sua posição no arranjo 3D, então você não pode movê-lo lá à mão. Onde o modelo tem a sua própria tubulação entre dois dos seus itens, as linhas que o DWSIM roteia entre eles dão lugar a essa tubulação.




![A mesma planta depois que as propostas foram aceitas: o modelo substitui os equipamentos, e as linhas que o DWSIM roteia dão lugar à tubulação do modelo.](images/screens_3d/model_in_place.png)

*A mesma planta depois que as propostas foram aceitas: o modelo substitui os equipamentos, e as linhas que o DWSIM roteia dão lugar à tubulação do modelo.*



##### Escaneamentos e malhas fundidas

Uma fotogrametria ou um escaneamento a laser fornece a planta inteira como uma única superfície contínua, e um programa que funde e refaz a malha de um modelo também. Nesse caso, o DWSIM primeiro retira o piso, o plano em que está a maior parte da superfície voltada para cima, e depois divide o resto onde a superfície se dobra em um vinco côncavo, como onde um tubo entra em um vaso ou um vaso se apoia em um skid. Uma região com a forma de um trecho de tubo conta como uma linha, mesmo onde ela faz curva. As regiões então passam pelo mesmo agrupamento e pela mesma correspondência que os objetos de um arquivo de CAD.

Quando uma região ainda contém duas coisas, como um tambor com as suas selas em um escaneamento com ruído, a linha Cortar (*Cut*) da revisão a divide. Selecione as ilhas ou o grupo, escolha Horizontal, Transversal a X (*Across X*) ou Transversal a Y (*Across Y*), mova o plano com o controle deslizante e clique em Cortar: as faces além do plano se tornam novas ilhas. O DWSIM guarda o corte com o modelo e o refaz cada vez que prepara o modelo.




![Uma planta com a malha de uma única superfície contínua: o piso, os dois tambores, a linha e o skid da bomba saem como grupos próprios, e o plano da linha Cortar (<em>Cut</em>) atravessa o tambor selecionado.](images/screens_3d/model_scan_cut.png)

*Uma planta com a malha de uma única superfície contínua: o piso, os dois tambores, a linha e o skid da bomba saem como grupos próprios, e o plano da linha Cortar (<em>Cut</em>) atravessa o tambor selecionado.*



#### Nuvens de pontos: um escaneamento a laser da planta

Um escaneamento a laser de uma planta que já está construída pode ser mostrado na janela 3D, sobre a planta do fluxograma. Você pode medir sobre ele, deixar o DWSIM encontrar as linhas e os vasos nele, levar as rotas das linhas escaneadas aos Segmentos de Tubulação (*Pipe Segments*) da simulação e verificar novos equipamentos contra o que já existe lá. A simulação só muda quando você aceita um valor.

##### Importação de uma nuvem

Importar... (*Import...*) na linha Nuvem de pontos (*Point cloud*) do painel Configurações (*Settings*) aceita um arquivo E57, LAS, PTS, PTX, XYZ (também TXT, ASC e CSV) ou PLY. Os programas de scanner usam formatos próprios (RCP, LGS, LFD, FLS), então exporte E57 a partir deles. Os escaneamentos do arquivo já precisam estar registrados, ou seja, eles precisam compartilhar um único sistema de coordenadas.

O DWSIM indexa o arquivo uma vez, e a linha de status mostra o andamento. Um escaneamento de alguns gigabytes leva alguns minutos, e depois disso a nuvem abre na hora. O arquivo da simulação guarda o caminho do arquivo da nuvem e onde a nuvem fica na planta, e ele não guarda os pontos. O índice fica em um cache no seu computador. Quando você abre a simulação em outro computador, o DWSIM procura o arquivo da nuvem no caminho dele e ao lado do arquivo da simulação, e refaz o índice quando encontra o arquivo.

Uma nova nuvem é colocada com o centro da sua base na origem da planta, porque as coordenadas de um local podem estar a quilômetros dela. As linhas na parte inferior do painel Medir (*Measure*) movem e giram a nuvem, e Pôr esta altura no zero (*Put this height at zero*), depois que você mediu um ponto do solo, leva o solo do escaneamento ao solo da planta.

As linhas sob Nuvem de pontos escolhem o que dá cor aos pontos (a cor do escaneamento, a intensidade, a altura, a classe ou o desvio), o tamanho de um ponto, um corte abaixo e acima de uma altura, e uma caixa de recorte em volta dos itens selecionados, para que você veja um piso ou uma unidade isoladamente. A janela desenha tantos pontos quanto a qualidade da imagem permite (2 milhões em Baixa, 5 milhões em Média e 10 milhões em Alta) e mostra mais detalhes onde a vista está próxima.

##### Medição

Medir (*Measure*) abre um painel no canto superior direito, e a partir daí um clique na nuvem faz uma medição. Esc limpa o que foi medido.

- **Ponto, distância e ângulo:** um ponto dá a sua posição e a sua elevação, dois pontos dão a distância, a distância em planta e a diferença de altura, e três pontos dão o ângulo no segundo ponto.

- **Tubo ou casco** (*Pipe or shell*): um clique na lateral de um tubo ou de um vaso ajusta um cilindro aos pontos em volta dele. O painel mostra o diâmetro externo, o comprimento, a inclinação e o erro do ajuste.

- **Seguir linha** (*Follow line*): o mesmo clique, e então o DWSIM segue o tubo pelas suas curvas até os pontos acabarem. O painel mostra o comprimento ao longo da linha de centro e o número de curvas.

- **Plano e esfera:** um piso, uma parede ou uma chapa, e um tanque esférico ou um tampo.

Quando o diâmetro está a até 3 mm ou 2 % de um diâmetro nominal, o painel mostra esse diâmetro. Quando ele fica entre dois diâmetros, a linha provavelmente tem isolamento, e o painel lista os pares de diâmetro e espessura usual de isolamento que o explicam. Um scanner no solo não vê o topo de uma linha, então clique na lateral dela.

Criar (*Create*) cria uma operação unitária a partir de um cilindro ou de uma esfera ajustados, onde o escaneamento os tem: um vaso recebe o diâmetro e o comprimento do casco e fica deitado quando o casco está deitado. Dar ao objeto selecionado (*Give to the selected object*) dá a posição e o tamanho a um objeto que o fluxograma já tem.

##### Detecção da planta

Encontrar planta (*Find plant*) procura a planta inteira na nuvem sem que você precise clicar. A busca roda em segundo plano, e o mesmo botão a cancela. O DWSIM encontra o solo, as paredes e as plataformas, ajusta os tubos e os une em linhas com as suas curvas e tês, e toma os cilindros e as esferas maiores como vasos, colunas e tanques esféricos. O que sobra perto de um casco faz parte dele, o que sobra em uma linha é uma conexão, e o que fica isolado é um corpo.

O resultado abre na revisão do modelo da planta, descrita acima, onde cada equipamento é associado a um objeto do fluxograma pelo tipo, pelo tamanho, pela posição e pelas linhas, e onde você aceita, atribui, une, separa ou cria objetos. Com Cor da nuvem \> Classe (*Cloud colour \> Class*), o solo aparece marrom, as paredes e as plataformas cinza, os tubos verdes, os cascos azuis, as esferas violeta, os corpos laranja e as conexões amarelas. Os pontos que a extração não usou aparecem em cinza-escuro, e é neles que se deve procurar o que ela deixou passar.

##### Do campo para a simulação

Para a simulação... (*To the simulation...*) na linha Dados de campo (*Field data*) mostra o que Encontrar planta (*Find plant*) encontrou ao lado do que o fluxograma tem.

- **Linhas:** cada linha do campo se torna o perfil hidráulico de um Segmento de Tubulação (*Pipe Segment*): um trecho reto para cada perna, com o seu comprimento e o seu desnível, um cotovelo em cada mudança de direção, e os tês e as reduções da linha. Um escaneamento só vê o lado de fora de um tubo, então o DWSIM deduz o diâmetro nominal a partir do diâmetro medido e toma a espessura da parede do schedule que você escolher. Aplicar (*Apply*) grava o perfil em um Segmento de Tubulação, ou coloca um novo Segmento de Tubulação no lugar de uma corrente.

- **Equipamentos:** para cada objeto que um equipamento do escaneamento representa, uma tabela mostra o diâmetro, o comprimento, a orientação e a elevação da simulação e do campo, e o valor do campo fica vermelho quando os dois diferem em mais de 2 % ou 2 cm. Gravar (*Write*) dá os valores marcados ao objeto. Um vaso separador recebe o diâmetro, o comprimento e a orientação, e um tanque recebe o volume que eles dão.

A extração não distingue válvulas, flanges e suportes, então eles não estão no perfil: o painel diz quantas conexões a linha tem, e você adiciona as válvulas no editor do Segmento de Tubulação. Resolva o fluxograma depois de Aplicar para ver a perda de carga.

##### Verificação de uma planta existente

Planta existente... (*Existing plant...*) na linha Dados de campo (*Field data*) tem as verificações de um revamp em relação ao escaneamento da planta.

- **Volumes ocultos:** coloque a caixa de recorte em volta de uma parte da nuvem que foi demolida ou que atrapalha, e pressione Ocultar a caixa de recorte (*Hide the clip box*). Os pontos dela ficam fora do desenho, dos cliques, da lista de interferências e do mapa de desvios, e Restaurar (*Restore*) os mostra de novo.

- **Interferências** (*Clashes*): Verificar interferências (*Check clashes*) testa os novos objetos do fluxograma contra a nuvem. Um objeto é novo quando o escaneamento não o viu, ou seja, quando ele não ficou com uma peça da extração, uma forma ajustada ou uma linha do campo, e uma linha é nova quando começa ou termina em um equipamento novo. A lista tem os objetos com pontos da nuvem mais fundos que a tolerância sob a sua superfície, e um clique em uma linha da lista leva a vista até lá.

- **Mapa de desvios:** Comparar (*Compare*) mede a distância de cada ponto da nuvem aos equipamentos e às linhas do fluxograma, ou a um modelo de planta importado. Com Cor da nuvem \> Desvio (*Cloud colour \> Deviation*), a nuvem fica azul sobre a referência, vermelha na faixa que você informou e cinza além dela, e o painel diz quantos pontos estão dentro da faixa e a que distância eles estão em média.

- **Posições do scanner:** quando o arquivo diz onde o scanner estava (um E57 com a pose de cada escaneamento, ou um PTX), Ir (*Go*) leva a vista até esse lugar e Andar (*Walk*) inicia o operador de campo a partir dele.

##### O assistente, os scripts e o exemplo

O Assistente de IA (*AI Assistant*) lista as nuvens, importa um arquivo cujo caminho você informa, mede um tubo, um casco ou um nível em um lugar, encontra a planta, lista o que o campo tem em relação à simulação, lista as interferências e escreve o mapa de desvios. Ele lê as nuvens e não escreve no fluxograma. Os scripts chegam às mesmas ferramentas pela parte Clouds da planta 3D na Fluent API, que também pode escrever um escaneamento sintético da planta de um fluxograma para testar as ferramentas.

O exemplo DWSIM 3D - Existing Plant against a Point Cloud vem com um pequeno escaneamento sintético ao lado. O tambor V-201 desse exemplo é novo, então o escaneamento não o tem, e ele fica atravessado sobre uma linha escaneada.

A extração foi testada em escaneamentos sintéticos, gerados a partir de fluxogramas com o ruído e as sombras de um instrumento real, nos quais ela encontra de 96 a 100 % do comprimento de tubo e todos os vasos e colunas. Ela ainda não foi rodada em um escaneamento real. Espere que ela deixe passar tubos mais finos que três espaçamentos entre os pontos, tubos escondidos atrás de outros e equipamentos que não são redondos, como bombas, compressores e resfriadores a ar, e retire na revisão os corrimãos e os postes que saírem como linhas.

#### Notas e limitações

- **Modelos:** a janela desenha modelos simples, com poucos polígonos. Os equipamentos vêm dos seus tamanhos simulados, então se parecem com a planta nas proporções, mas não em todos os detalhes, e as pessoas e os veículos são estilizados.

- **Posições:** o desenho 2D e a janela 3D guardam posições separadas, então arranjar um deles não rearranja o outro.

- **Idioma:** a janela segue o idioma do DWSIM, mas os nomes dos equipamentos e das suas propriedades, e os textos que o DWSIM escreve para a janela (o status do gêmeo, as instruções de uma ronda, a legenda de um estudo de tocha, os avisos do campo), ficam em inglês.

- **Simulação:** a área da planta, as pessoas e os efeitos não participam da simulação.

- **Modelos de planta:** a janela mostra um modelo importado como ele é e não edita a sua geometria. As aberturas das paredes e das lajes IFC não são recortadas, e uma aresta curva IFC é desenhada pelos seus pontos de controle. Um escaneamento sem tags precisa da revisão, porque as suas formas dizem o tipo de cada equipamento, mas deixam em aberto qual objeto do fluxograma ele é.

- **Nuvens de pontos:** os escaneamentos de um arquivo já precisam estar registrados, já que o DWSIM não alinha um escaneamento com outro. Uma estação de campo e uma tela da sala de controle não desenham a nuvem, porque o índice dela fica no computador que roda o DWSIM. O desvio não tem sinal, então um ponto dentro de um sólido aparece com a mesma cor que um ponto à mesma distância fora dele.

