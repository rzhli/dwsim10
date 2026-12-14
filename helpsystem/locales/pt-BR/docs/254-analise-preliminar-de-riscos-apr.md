# Análise Preliminar de Riscos (APR)

#### Visão geral {#visão-geral-73}

Uma análise preliminar de riscos (APR; em inglês, APR) pergunta o que está armazenado na planta, como pode escapar e o que acontece com as pessoas, as edificações e os equipamentos ao redor quando escapa. Cada linha da sua planilha é uma hipótese acidental: um vazamento de um dado tamanho em um dado item, com as suas causas, como os operadores o detectam, os seus efeitos, a sua frequência, a sua severidade e o risco que o par dá. As diretrizes do CCPS \[1\] descrevem o método.

Uma equipe de APR normalmente preenche os efeitos e as frequências com base na experiência. A APR do DWSIM os calcula a partir do fluxograma. Ela obtém da simulação o inventário retido e as condições de cada vaso e de cada tubulação, abre neles os furos padrão, executa os modelos de liberação e de efeitos e escreve a planilha a partir dos resultados. Quando o fluxograma tem um modelo 3D da planta, o DWSIM sabe onde cada item está, por isso ele também indica quais edificações um efeito atinge, quais áreas são classificadas, se a água de incêndio chega a cada item e se as pessoas conseguem sair a pé. A janela 3D mostra cada um desses resultados sobre a planta. Tudo o que o DWSIM propõe é um rascunho: a equipe lê a planilha, muda aquilo de que discorda e prioriza as recomendações.

A APR faz parte do DWSIM Patreon, nível 2 (Premium), na interface clássica e na interface multiplataforma. Quando a assinatura está ativa, o menu **Segurança** (*Process Safety*) tem a entrada **Análise Preliminar de Riscos (APR)** (*Preliminary Hazard Analysis (PrHA)*). Um fluxograma contém uma APR, que fica guardada dentro do arquivo de simulação. O DWSIM guarda a APR no fluxograma cada vez que a equipe a altera, e **Salvar** (*Save*), no topo, faz o mesmo quando a equipe pede; o arquivo de simulação ainda precisa ser salvo para mantê-la. A janela e os textos que o DWSIM escreve no estudo (os perigos, as causas, os efeitos e as recomendações) seguem o idioma da interface.

#### A janela

Os botões no topo são **Montar o inventário** (*Build the inventory*), **Salvar** (*Save*) e **Exportar para o Excel...** (*Export to Excel...*), e o botão **Dicas** (*Hints*), ao lado deles, mostra e esconde o painel de dicas à direita das abas (seção [Dicas e revisões](#sec:pha_hints)). A linha cinza no rodapé da janela diz em que ponto o estudo está: os itens, as hipóteses acidentais e quantas delas ficam em cada categoria de risco depois das recomendações. As abas vêm em seis grupos, na ordem do trabalho (tabela [1](#tab:pha_tabs)). Quando esta seção cita uma aba, a aba está dentro do seu grupo.



<a id="tab:pha_tabs"></a>



| **Grupo** | **Abas** | **O que elas contêm** |
|:---|:---|:---|
| Planta | Inventário, Áreas, Dados dos compostos | O que a planta contém e onde |
| Liberações e efeitos | Liberações, Efeitos, Edificações | O que pode vazar, até onde seus efeitos chegam e quais edificações eles atingem |
| Arranjo físico | Plano de implantação, Áreas classificadas, Locação de edificações, Cobertura de combate a incêndio, Rotas de fuga, Mapa de risco | Os estudos que dependem da posição dos equipamentos e das edificações, e o mapa de risco da planta |
| Risco | Planilha da PrHA, Matriz de risco, Contornos de risco | As hipóteses acidentais com sua frequência, severidade e risco, e o risco individual e social da planta |
| Saúde ocupacional | Pontos e grupos de trabalho, Ruído, Agentes químicos, Calor, Válvulas manuais, Trabalho em altura, Inventário de riscos | A exposição diária das pessoas que trabalham na planta |
| Configurações |  | As premissas do estudo |

Tabela 1: Os grupos de abas da janela da PrHA.



Quando uma tabela da janela é mais larga que o espaço que tem, a tabela rola lateralmente e mantém inteiros os cabeçalhos das suas colunas. Em uma tela mais estreita que 1400 pixels, a janela abre com o painel de dicas oculto, para que as tabelas tenham toda a largura.

#### O inventário, as áreas e os dados dos componentes

A janela abre na aba **Inventário** (*Inventory*). Quando o estudo é novo, clique em **Montar o inventário** (*Build the inventory*): o DWSIM lê o fluxograma, divide-o em itens e executa todos os modelos do estudo. A linha de status na parte inferior mostra quando o inventário foi montado. Clique no botão de novo sempre que o fluxograma ou o site 3D mudar, para que a APR acompanhe as novas condições.

A tabela tem uma linha por item. Um vaso é um item, e cada tubulação do modelo 3D da planta que sai dele também é. Para cada item, o DWSIM dá o seu volume, o líquido e o vapor que ele contém, quanto disso é inflamável ou tóxico, a sua pressão e temperatura, a energia que a pressão armazena, e os perigos que ele encontra. Se o DWSIM precisa estimar um volume (uma tubulação cujo comprimento vem do arranjo 3D, por exemplo), ele marca o volume com um asterisco. Quando você seleciona uma linha da tabela, o painel abaixo explica cada perigo com os números do item, e a tabela à direita lista os componentes do item e a sua classe.



<a id="fig:pha_inventory"></a>
![A aba Inventário (<em>Inventory</em>) do exemplo: 12 itens em 2 áreas contêm 1945 kg, todos inflamáveis.](images/screens_pha/pha_00_inventory.png)

*Figura 1: A aba Inventário (<em>Inventory</em>) do exemplo: 12 itens em 2 áreas contêm 1945 kg, todos inflamáveis.*



A aba **Áreas** (*Areas*) agrupa os itens. As áreas são os nós de um estudo de HAZOP (seção [§](255-estudo-de-hazop.md#sec:hazop)): se o fluxograma tem um estudo de HAZOP, a APR usa os nós do primeiro, e caso contrário usa os nós que o DWSIM propõe. A lista **Áreas** da aba Configurações (*Settings*) escolhe outro estudo ou os nós propostos. A planilha, a planta de locação e as rotas de fuga usam as áreas.

Os modelos de efeitos precisam dos limites de inflamabilidade, do ponto de fulgor e da temperatura de autoignição de cada componente, e os modelos tóxicos precisam dos limites de exposição e das constantes de probit. A aba **Dados dos componentes** (*Compound data*) os mostra com a sua fonte. Os valores vêm da tabela que acompanha o DWSIM (NIOSH, EPA AEGL, DOE PAC e PubChem), e os probits vêm do Green Book holandês \[2\]. A tabela deixa vazios os ERPGs da AIHA, porque a AIHA os licencia apenas para uso não comercial. Digite um valor em uma célula para substituir o da tabela neste fluxograma, e limpe a célula para voltar ao valor da tabela.

#### Liberações

A aba **Liberações** (*Releases*) abre os furos padrão em cada item: um pequeno vazamento de 6.4 mm, um vazamento médio de 25 mm, um grande vazamento de 102 mm e a ruptura (406 mm, ou o diâmetro interno de uma tubulação quando é menor). Um vaso vaza pelo seu espaço de gás e pelo seu espaço de líquido, e uma tubulação vaza por um ponto. Para cada furo, o DWSIM dá a fase que sai, a vazão, a pressão no furo quando o escoamento é crítico, o inventário que pode escapar, quanto tempo leva, a alimentação que continua entrando e o tipo da liberação. Um gás ou um fluido bifásico passa pelo bocal de equilíbrio homogêneo do pacote de propriedades, por isso a vazão e o flash no furo vêm da mesma termodinâmica do fluxograma. Um líquido segue Bernoulli com a sua carga estática, e depois sofre flash. Uma liberação é instantânea quando libera 4536 kg em menos de 3 minutos (API RP 581 \[3\]).

A última coluna é a frequência da liberação por ano, a partir das tabelas do Purple Book holandês \[4\]: a tabela 3.3 para os vasos e a tabela 3.7 para as tubulações. O Purple Book não dá uma frequência para os furos médio e grande de um vaso, por isso essas linhas têm frequência zero. O DWSIM ainda calcula os seus efeitos, mas eles não contam no risco e não se tornam linhas da planilha.

#### Efeitos

A aba **Efeitos** (*Effects*) acompanha cada liberação em cada caso meteorológico. Uma ignição imediata dá um jato de fogo (Chamberlain), um incêndio em poça ou uma bola de fogo (Yellow Book \[5\]). Uma ignição retardada queima a nuvem como um incêndio em nuvem (flash fire) até o seu limite inferior de inflamabilidade, e a parte da nuvem entre os limites explode (multi-energia do TNO). Se o fluido é tóxico, a nuvem chega ao limite tóxico do seu pior componente. A aba Configurações define os casos meteorológicos.

Para cada efeito, a tabela dá o modelo, o tamanho da chama, da poça ou da bola de fogo, a massa que participa, as distâncias até os níveis do estudo (37.5, 12.5 e 5 kW/m$^{2}$ para o calor, 0.3, 0.1 e 0.03 bar para a sobrepressão, o LII e a metade dele para a nuvem), as distâncias até 1 % e 50 % de letalidade, a severidade e a frequência. A coluna **Anotações** (*Notes*) explica o resultado, por exemplo por que o efeito tem a sua severidade.



<a id="fig:pha_effects"></a>
![A aba Efeitos (<em>Effects</em>), com a bola de fogo do grande vazamento do espaço de gás do V-100 selecionada.](images/screens_pha/pha_04b_effects_fireball.png)

*Figura 2: A aba Efeitos (<em>Effects</em>), com a bola de fogo do grande vazamento do espaço de gás do V-100 selecionada.*



Escolha uma linha e clique em **Mostrar em 3D** (*Show in 3D*), ou clique duas vezes na linha, para ver o efeito na janela 3D. Se a janela 3D não estiver aberta, o DWSIM a abre. A janela desenha a chama, a poça, a bola de fogo ou a nuvem no item que vaza, coloca anéis no chão nos níveis do estudo e escreve o nome do efeito acima dele (figura [3](#fig:pha_3d_fireball)). O efeito permanece na janela até que você mostre outro ou clique em **Limpar a vista 3D** (*Clear the 3D view*). Uma nuvem se desloca na direção que **Vento em direção a, nos desenhos 3D** (*Wind toward, in the 3D drawings*) da aba Configurações dá, em graus a partir do eixo +X do modelo 3D e no sentido anti-horário.



<a id="fig:pha_3d_fireball"></a>
![A bola de fogo do grande vazamento de gás do V-100 na janela 3D, com os anéis de 37.5, 12.5 e 5 kW/m<span class="math inline">\(^{2}\)</span>.](images/screens_pha/pha_3d_fireball.jpg)

*Figura 3: A bola de fogo do grande vazamento de gás do V-100 na janela 3D, com os anéis de 37.5, 12.5 e 5 kW/m<span class="math inline">\(^{2}\)</span>.*



#### O site, as edificações e a planta de locação

A APR posiciona os efeitos na planta com o modelo 3D da planta, que o DWSIM constrói a partir do fluxograma. As edificações, os hidrantes, os pontos de encontro e a cerca vêm do site da janela 3D, onde a barra de construção os posiciona. A APR obtém os efeitos em cada edificação e a sua localização, conta os jatos de mangueira de cada Hidrante (*Fire Hydrant*), usa cada Ponto de encontro (*Assembly Point*) como um ponto de encontro das rotas de fuga, e usa a cerca como o limite do site e os seus portões como as saídas. Quando o site muda, clique em **Montar o inventário** (*Build the inventory*) de novo para que o estudo o leia.

A aba **Edificações** (*Buildings*) lista, para cada edificação, todos os efeitos que a atingem, o pior primeiro. As colunas dão o vazamento, o efeito, a condição meteorológica, a distância do vazamento até a edificação, o efeito na edificação (o calor, a sobrepressão ou a concentração), a probabilidade de morte das pessoas dentro e fora dela, e a probabilidade de dano severo à edificação em uma explosão.

A aba **Planta de locação** (*Plot plan*) desenha a planta vista de cima, com os equipamentos e as tubulações do modelo 3D da planta e as edificações e a cerca do site. Os botões no topo escolhem o que ela mostra (tabela [2](#tab:pha_plot)), e **Salvar PNG...** (*Save PNG...*) grava a imagem em um arquivo. Em todos os modos, uma edificação contornada em vermelho é atingida com 1 % de letalidade ou dano severo.



<a id="tab:pha_plot"></a>



| **Botão** | **O que desenha** |
|:---|:---|
| Visão geral (*Overview*) | A maior distância de 1 % de letalidade de cada item, considerando todos os seus vazamentos que têm frequência e todos os casos meteorológicos |
| Efeito escolhido na aba Efeitos (*Effect picked in the Effects tab*) | Os níveis e a distância de 1 % de letalidade do efeito selecionado na aba Efeitos |
| Áreas classificadas (*Hazardous areas*) | As zonas da classificação de áreas |
| Localização de edificações (*Building siting*) | As edificações coloridas pela sua decisão e a zona 1 da API RP 753 |
| Cobertura de água de incêndio (*Fire water coverage*) | O alcance dos hidrantes, canhões monitores e sistemas de aspersão, e a situação de cada item |
| Rotas de fuga (*Escape routes*) | As rotas de cada edificação e de cada área de processo até o ponto de encontro |

Tabela 2: Os modos da planta de locação.





<a id="fig:pha_plot"></a>
![A planta de locação de um efeito: a bola de fogo do grande vazamento de gás do V-100, com as edificações e a cerca do site.](images/screens_pha/pha_06_plot_effect.png)

*Figura 4: A planta de locação de um efeito: a bola de fogo do grande vazamento de gás do V-100, com as edificações e a cerca do site.*



#### Áreas classificadas

A aba **Áreas classificadas** (*Hazardous areas*) classifica a planta pela IEC 60079-10-1 \[6\]. As fontes de liberação são os flanges, as conexões de instrumentos, as hastes das válvulas e as vedações de cada item, todas de grau secundário (um vazamento que só acontece em operação anormal). Para cada fonte, o DWSIM usa o furo do anexo B, calcula a vazão de liberação do fluido nas condições do item e depois a liberação característica. A velocidade de ventilação do anexo C dá a diluição (alta, média ou baixa), e a diluição e a disponibilidade da ventilação dão a zona (anexo D). A curva da figura D.1 que corresponde à liberação (jato, difusiva ou gás pesado) dá a extensão da zona. A coluna **Anotações** (*Notes*) explica as escolhas da norma, e a aba Configurações contém o coeficiente de descarga, o fator de segurança sobre o LII, a disponibilidade da ventilação e se a planta obstrui o vento.

**Mostrar as zonas em 3D** (*Show the zones in 3D*) desenha cada Zona 2 como um volume amarelo em torno da sua fonte. A classificação é uma primeira proposta para os desenhos de classificação de áreas. A equipe ainda verifica a ventilação, o grau de cada fonte e as zonas que se sobrepõem, como a norma pede.

#### Localização de edificações

A aba **Localização de edificações** (*Building siting*) verifica cada edificação do site 3D em relação a cada cenário que tem frequência, como pedem a API RP 752 \[7\] (edificações permanentes) e a API RP 753 \[8\] (edificações portáteis). Para cada edificação, o DWSIM encontra a pior sobrepressão, o pior calor e a pior dose tóxica, o risco individual das pessoas dentro dela por ano, a perda potencial de vidas (PLL) da edificação, e uma decisão. A vulnerabilidade à explosão vem das curvas da API RP 752 (2003) e da CIA, como a AIGA 093/16 \[9\] as reproduz. Os critérios são os do HSE \[10\]: um risco individual acima de $10^{-3}$ por ano é intolerável, e abaixo de $10^{-6}$ por ano é amplamente aceitável. Entre os dois, o risco precisa ser reduzido tanto quanto razoavelmente praticável (ALARP).

As primeiras colunas descrevem cada edificação, e você pode editá-las: a construção (de API B1, um trailer de madeira, a API B5, uma edificação resistente a explosão), se a edificação é portátil, o número de ocupantes, as horas por semana em que a edificação está ocupada e as horas por semana que cada pessoa passa nela. O DWSIM propõe valores para cada tipo de edificação. A coluna **Motivos** (*Reasons*) explica cada decisão, e a coluna **Afastar** (*Move away*) diz quanto mais longe da planta a edificação teria de ficar para chegar a $10^{-6}$ por ano.



<a id="fig:pha_siting"></a>
![A aba Localização de edificações (<em>Building siting</em>) do exemplo.](images/screens_pha/pha_08_siting.png)

*Figura 5: A aba Localização de edificações (<em>Building siting</em>) do exemplo.*



**Mostrar as edificações em 3D** (*Show the buildings in 3D*) colore as edificações do site pela sua decisão: verde quando o risco é aceitável, âmbar para ALARP, laranja quando a edificação precisa ser reforçada, vermelho quando ela precisa ser mudada de lugar, e cinza quando a edificação não é ocupada. Cada edificação leva um rótulo com a sua decisão e o seu risco individual.

#### Cobertura de água de incêndio

A aba **Cobertura contra incêndio** (*Fire coverage*) verifica os hidrantes, os carretéis de mangueira, os canhões monitores e os esguichos de aspersão das redes de água de incêndio do fluxograma e os hidrantes do site 3D em relação aos itens e aos incêndios da APR. Para cada item, o DWSIM encontra o pior calor que os incêndios dos outros itens e os seus próprios incêndios aplicam sobre ele. Quando o calor passa do limiar de resfriamento, o item precisa de água de resfriamento na sua superfície. Quando passa de 32 kW/m$^{2}$, os jatos de mangueira não são suficientes, e o item precisa de um sistema fixo de aspersão de água. O DWSIM então conta os jatos dos hidrantes e dos canhões monitores que chegam ao item, ao longo do caminho real da mangueira e com o alcance do jato.

A tabela do meio dá a água de incêndio de cada incêndio que tem frequência: o resfriamento de cada item que ele aquece acima do limiar, mais os jatos de mangueira. A maior é a demanda de projeto da planta, e a tabela a destaca. A última tabela lista as saídas que o DWSIM sugere: um hidrante para um item com poucos jatos, um canhão monitor onde os incêndios são quentes demais para uma equipe com mangueira, e um sistema de aspersão para um item que precisa de resfriamento fixo. **Mostrar a cobertura em 3D** (*Show the coverage in 3D*) desenha o alcance de cada hidrante como um círculo azul no chão e colore os itens pela sua situação.



<a id="fig:pha_coverage"></a>
![A aba Cobertura contra incêndio (<em>Fire coverage</em>) do exemplo, com a água de incêndio de cada incêndio e as saídas sugeridas.](images/screens_pha/pha_09_coverage.png)

*Figura 6: A aba Cobertura contra incêndio (<em>Fire coverage</em>) do exemplo, com a água de incêndio de cada incêndio e as saídas sugeridas.*



A APR e a rede de água de incêndio da planta, que é uma rede de tubulações do DWSIM, compartilham os seus resultados por meio do fluxograma. **Enviar para a rede de incêndio** (*Send to the fire network*) escreve no fluxograma os incêndios da APR, as saídas que cada incêndio abre com as suas vazões, e as sugestões. Na janela **Proteção Contra Incêndio** (*Fire Protection*) da rede de tubulações, **Plant from the 3D Model** desenha as áreas da planta do modelo 3D na planta da rede, **Add PrHA Suggestions** acrescenta cada saída sugerida com um novo ramal a partir do nó mais próximo, e **Import PrHA Fires** transforma cada incêndio da APR em um cenário da rede, com as saídas desse incêndio abertas nas vazões de que ele precisa. Quando você monta o inventário da APR de novo depois disso, a cobertura conta as saídas da rede e as suas vazões calculadas.

#### Mapeamento de fogo e gás

A aba **Fogo e gás** (*Fire and gas*) mapeia os detectores de gás e de chama da planta em relação às suas liberações, segundo a ISA TR84.00.07 \[35\]. **Iniciar o mapeamento** (*Start the mapping*) dá uma zona graduada a cada área do inventário que contém um fluido inflamável ou tóxico: o contorno em volta dos seus equipamentos, 3 m além dele, na altura das liberações. Uma zona é graduada como A quando um de seus resultados é catastrófico, como B quando um é crítico, e como C nos demais casos, e uma zona de grau A ou B precisa de dois detectores para atuar (2ooN). Você também pode dar a uma zona o grau A\*, nas áreas cujo risco pede mais do que o grau A; nesse caso, o relatório técnico também pede uma análise quantitativa de risco. O confinamento de uma zona (alto, moderado ou baixo) define o tamanho da sua nuvem de gás de projeto, e ele segue o grau, a menos que você o defina: os graus A e A\* são tratados como de confinamento alto, o grau B como de confinamento moderado e o grau C como área aberta. Quando você muda o grau, a votação, a altura, o confinamento ou a nuvem tóxica de uma zona, a zona fica como você a definiu, e **Voltar às zonas do DWSIM** (*Go back to DWSIM’s zones*) propõe as zonas de novo a partir das liberações.

Os detectores são detectores pontuais de gás para um gás inflamável ou tóxico, detectores de gás de caminho aberto e detectores de chama. Um detector pontual tem um alarme baixo e um alto, em % LFL ou em ppm do seu composto; um de caminho aberto os tem em LFL$\cdot$m; e um detector de chama tem sua direção, seu cone de visão e o alcance em que enxerga o incêndio de referência. Você os adiciona um a um, ou **Propor detectores** (*Propose detectors*) dispõe locais candidatos em cada zona (uma grade na altura das liberações e no lado para onde o gás vai, anéis em volta de cada equipamento e detectores de chama nos cantos e lados da zona) e adiciona, um de cada vez, o detector que mais aumenta a cobertura onde a zona fica aquém. A proposta mantém os detectores pontuais de gás a pelo menos 1.5 m dos equipamentos, porque um detector junto a uma fonte de vazamento tende a não perceber a nuvem que se afasta dela. As propostas esperam em violeta na aba **Detectores** (*Detectors*) até que você as aceite ou descarte.

O DWSIM dá duas coberturas para cada zona e perigo, com a votação da zona:

- **Cobertura geográfica:** a fração do plano da zona em que seria vista uma nuvem de gás com o diâmetro de projeto da zona ou um incêndio do tamanho de projeto do grau da zona. A nuvem de gás de projeto tem 5 m de largura para confinamento alto, 7.5 m para moderado e 10 m para baixo. A nuvem tóxica de projeto é tão larga quanto a distância da menor liberação tóxica da zona até o limite tóxico, no caso de tempo mais frequente, a menos que você digite o seu tamanho. Um detector pontual vê uma nuvem quando a esfera dela o alcança. Um de caminho aberto vê uma nuvem quando a corda dela ao longo do feixe atinge o seu alarme em LFL$\cdot$m com a nuvem no seu LFL, e um detector de chama vê um incêndio dentro do seu cone e do seu alcance quando a linha de visada está livre dos equipamentos do modelo 3D da planta. Os incêndios de projeto são potências radiantes: 50 kW para os graus A\* e A, 100 kW para o B e 250 kW para o C. O alcance de um detector de chama é o seu alcance nominal para o incêndio de teste da FM 3260, uma bandeja de n-heptano de 1 ft por 1 ft que irradia cerca de 45 kW, e ele cresce com a raiz quadrada da potência radiante do incêndio. Nos graus A\* e A, um detector também precisa ver um incêndio menor, de 10 kW, que dispara o alarme; a coluna **Incêndio de alarme** (*Fire alarm*) dá essa cobertura.

- **Cobertura de cenários:** a fração da frequência das liberações da zona que os detectores veem. O DWSIM toma cada liberação do inventário com cada caso de tempo e cada direção da rosa dos ventos. Um detector de gás vê a liberação quando a concentração da sua nuvem no detector alcança o alarme baixo, e um de caminho aberto a vê quando a integral ao longo do seu feixe alcança esse alarme. Um detector de chama vê um jato de fogo ou um incêndio em poça quando qualquer ponto ao longo da sua chama está à vista, dentro do alcance para a potência radiante do incêndio.

- **Eficácia do FGS:** a cobertura (a cobertura de cenários quando a zona tem liberações, e a geográfica nos demais casos) multiplicada pela disponibilidade de segurança das funções do FGS da zona e pela eficácia das suas ações, que você define para cada zona (99 % e 90 % por padrão). A coluna também dá a redução de risco que essa eficácia permite, 1 / (1 $-$ eficácia). Quando a cobertura fica abaixo de 90 %, a redução de risco fica abaixo de 10, qualquer que seja a disponibilidade, e o resumo nomeia essas zonas.



<a id="fig:pha_firegas"></a>
![A aba Fogo e gás do exemplo depois de aceitas as propostas: a cobertura geográfica e a de cenários de cada zona.](images/screens_pha/pha_firegas_tab.png)

*Figura 7: A aba Fogo e gás do exemplo depois de aceitas as propostas: a cobertura geográfica e a de cenários de cada zona.*



A aba **Liberações não vistas** lista as liberações mais frequentes que os detectores não veem, com a condição meteorológica e o vento. **Mostrar em 3D** desenha as zonas, um mapa do plano segundo o número de detectores que veem ali uma nuvem de gás, e cada detector com o que ele vê: a esfera da nuvem de referência, o feixe de um detector de caminho aberto ou o cone de um detector de chama. No modo de edição (F3), você arrasta um detector na janela 3D, e a APR o move e calcula a cobertura de novo. A legenda do mapeamento também tem um botão para cada tipo de detector: clique num deles e depois clique no solo onde o detector fica. As metas, os incêndios de projeto, as nuvens de projeto e os ajustes do mapeamento ficam na aba **Metas e ajustes**. Os valores padrão vêm dos exemplos da ISA TR84.00.07: as metas do Anexo A.8, os incêndios de projeto da Tabela 5 e as nuvens de gás da Tabela 6. O relatório técnico deixa os valores finais para o proprietário da planta, por isso defina os da sua empresa. A janela Relatório tem uma seção **Mapeamento de fogo e gás**.



<a id="fig:pha_3d_firegas"></a>
![O mapeamento de fogo e gás na janela 3D: as zonas coloridas pela cobertura de gás, os detectores de gás com suas esferas e os detectores de chama com seus cones.](images/screens_pha/pha_3d_firegas.jpg)

*Figura 8: O mapeamento de fogo e gás na janela 3D: as zonas coloridas pela cobertura de gás, os detectores de gás com suas esferas e os detectores de chama com seus cones.*



Quando a pluma de um vazamento pequeno é estreita, poucos detectores podem cumprir a meta geográfica e ainda assim ver uma fração pequena desses vazamentos, porque a nuvem gaussiana tem menos de 1 m de largura a poucos metros da liberação. A proposta para quando mais um detector acrescenta menos de 2 % à cobertura da zona, e a mensagem lista as zonas que ficam abaixo de suas metas.

#### Rotas de fuga

A aba **Rotas de fuga** (*Escape routes*) leva as pessoas a pé de cada edificação ocupada e de cada área de processo até os pontos de encontro do site 3D. A rota contorna os equipamentos, as edificações e a cerca, e sai do site pelos portões. O DWSIM calcula a rota sem nenhum perigo e depois em cada zona de perigo que toca o posto ou a sua rota: o calor de um incêndio acima de 4.73 kW/m$^{2}$ (o limite da API Standard 521 \[11\] para uma pessoa que foge), uma bola de fogo, ou uma nuvem inflamável ou tóxica desenhada com o vento soprando em direção ao posto. As pessoas caminham a 1.2 m/s após 60 s para reagir. Cada rota termina com uma situação (tabela [3](#tab:pha_escape)).



<a id="tab:pha_escape"></a>



| **Status** | **O que significa** |
|:---|:---|
| Clear | A rota não toca nenhuma zona de perigo |
| Desvio (*Detour*) | A rota contorna a zona, e a coluna Desvio diz quanto ela fica mais longa |
| Atravessa a zona (*Crosses the zone*) | A única rota atravessa a zona |
| Sem tempo para sair (*No time to leave*) | As pessoas começam dentro da zona e precisam de mais tempo para sair dela do que o efeito lhes dá |
| Sem ponto de encontro seguro (*No safe muster point*) | A zona cobre todos os pontos de encontro |
| Abrigar no prédio (*Shelter in the building*) | As pessoas ficam na edificação enquanto uma bola de fogo ou uma nuvem passa, e a localização de edificações conta o seu risco |

Tabela 3: A situação de uma rota de fuga.



**Mostrar as rotas em 3D** (*Show the routes in 3D*) desenha as rotas sobre o site: verde para as rotas sem perigo, laranja para os desvios e vermelho para as rotas que atravessam uma zona ou saem tarde demais. O botão **Rotas de fuga** (*Escape routes*) da planta de locação desenha as mesmas rotas vistas de cima (figura [9](#fig:pha_escape)).



<a id="fig:pha_escape"></a>
![As rotas de fuga do exemplo na planta de locação.](images/screens_pha/pha_06_plot_escape.png)

*Figura 9: As rotas de fuga do exemplo na planta de locação.*



#### A planilha e a matriz de risco

A aba **Planilha da APR** (*PrHA worksheet*) tem uma linha por hipótese acidental: cada vazamento de cada item que tem frequência. O DWSIM propõe todas as colunas a partir dos resultados das outras abas (tabela [4](#tab:pha_columns)).



<a id="tab:pha_columns"></a>



| **Coluna** | **O que o DWSIM escreve nela** |
|:---|:---|
| Perigo (hipótese acidental) | O furo, o fluido, de onde ele vaza e a taxa de liberação |
| Causas | As causas típicas de um furo desse tamanho e a fonte da sua frequência genérica no Purple Book |
| Detecção | Os instrumentos do fluxograma no item que perceberiam o vazamento, o operador de campo e os detectores de gás onde eles estão instalados |
| Efeitos | Os efeitos do vazamento com as suas distâncias até 5 kW/m$^{2}$, até 1 % de letalidade, até a metade do LII e até 0.03 bar |
| Frequência, Gravidade, Risco | A categoria da frequência do vazamento, a pior gravidade dos seus efeitos e o risco que a matriz atribui ao par |
| Recomendações | As medidas adequadas aos efeitos e às edificações que eles atingem |
| Frequência depois, Gravidade depois, Risco depois | A classificação depois que as recomendações estão implantadas |

Tabela 4: As colunas da planilha da APR.





<a id="fig:pha_worksheet"></a>
![A planilha da APR do exemplo.](images/screens_pha/pha_11_worksheet.png)

*Figura 10: A planilha da APR do exemplo.*



As propostas são um rascunho. Digite em uma célula para substituir a proposta pelo texto da equipe: as células que ainda contêm uma proposta a mostram em azul. Apague uma célula para trazer a proposta de volta. O estudo guarda o que a equipe escreve e o mantém quando você monta o inventário novamente.

A matriz padrão do estudo tem cinco categorias de frequência e quatro categorias de gravidade (tabela [5](#tab:pha_matrix)). O risco é *Tolerável* (*Tolerable*), *Moderado* (*Moderate*) ou *Não tolerável* (*Not tolerable*). Um risco tolerável mantém as salvaguardas existentes, um risco moderado é reduzido onde for praticável, e um risco não tolerável precisa ser reduzido antes que a planta opere. Os limites das categorias de frequência ficam na aba Configurações (*Settings*).



<a id="tab:pha_matrix"></a>



| **Frequência** | **Por ano** | **Gravidade** | **O que significa** |
|:---|:---|:---|:---|
| A, extremamente remota | abaixo de $10^{-4}$ | I, desprezível | Não ocorrem lesões, e o dano fica restrito à planta |
| B, remota | $10^{-4}$ a $10^{-3}$ | II, marginal | Lesões sem letalidade (o efeito atinge pessoas abaixo de 1 % de letalidade) |
| C, improvável | $10^{-3}$ a $10^{-2}$ | III, crítica | Letalidade de 1 % ou mais dentro do terreno |
| D, provável | $10^{-2}$ a $10^{-1}$ | IV, catastrófica | Letalidade de 1 % ou mais além do limite do terreno ou em uma edificação ocupada |
| E, frequente | $10^{-1}$ ou mais |  |  |

Tabela 5: As categorias de frequência e de gravidade da matriz padrão.



O DWSIM não tem como saber quanto cada recomendação reduz a frequência ou a gravidade, então as colunas *depois* (*after*) começam com as mesmas categorias das colunas de antes. A equipe as define quando aceita as recomendações. A aba **Matriz de risco** (*Risk matrix*) conta as hipóteses em cada célula, antes e depois das recomendações, e a legenda abaixo dela apresenta as categorias.

#### Contornos de risco e a curva F-N {#sec:pha_risk}

A planilha classifica cada hipótese acidental isoladamente. A aba **Contornos de risco** (*Risk contours*) do grupo **Risco** (*Risk*) soma todos os cenários, como faz uma análise quantitativa de riscos \[4, 12\]. Para cada local em volta da planta, ela soma a probabilidade de morte de uma pessoa que fica ali o tempo todo sobre todos os vazamentos, todos os desfechos e todos os casos meteorológicos, e isso dá o risco individual por ano. Um jato de fogo, um incêndio em poça, uma bola de fogo e uma explosão agem em volta do item. Um incêndio em nuvem e uma nuvem tóxica viajam a favor do vento, por isso o risco deles em um local depende da frequência com que o vento sopra na direção desse local, que a rosa dos ventos das configurações fornece. O DWSIM soma o risco em uma malha e desenha os contornos em cada década de $10^{-3}$ a $10^{-9}$ por ano.

A tabela à esquerda da aba dá o risco na cerca e em cada edificação: o risco do local de uma pessoa ao ar livre, o risco da pessoa para os ocupantes de uma edificação como a localização de edificações o conta, o critério e a classe (não tolerável, reduzir (ALARP) ou desprezível). A tabela abaixo dela lista as pessoas em volta da planta: as edificações ocupadas do terreno, com as pessoas dentro delas, cada área de processo, com as pessoas ao ar livre, e os locais que a equipe adiciona, como uma vila, uma estrada ou um estacionamento, com a sua posição, raio, pessoas, presença e se elas ficam dentro de uma edificação. O gráfico à direita é a curva F-N, a frequência por ano de um acidente que mata $N$ pessoas ou mais, diante das linhas do risco social não tolerável e desprezível, e a tabela embaixo dele lista os eventos que formam a curva. O DWSIM segue cada efeito até uma probabilidade de morte de um em um milhão, por isso um risco abaixo da soma das frequências vezes $10^{-6}$ não pode ser distinguido de zero, e os contornos abaixo dessa resolução ficam de fora.



<a id="fig:pha_risk"></a>
![A aba Contornos de risco (<em>Risk contours</em>) do exemplo: o risco na cerca e nas edificações, as pessoas em volta da planta e a curva F-N.](images/screens_pha/pha_15_risk.png)

*Figura 11: A aba Contornos de risco (<em>Risk contours</em>) do exemplo: o risco na cerca e nas edificações, as pessoas em volta da planta e a curva F-N.*



**Mostrar na planta de locação** (*Show on the plot plan*) desenha as faixas de cada década com as linhas de contorno, a cerca e os locais, e **Mostrar os contornos em 3D** (*Show the contours in 3D*) desenha as mesmas faixas no solo da janela 3D (figura [12](#fig:pha_3d_risk)). As configurações do risco são a rosa dos ventos (a fração do tempo em que o vento sopra de cada uma de 8 direções), o norte do terreno 3D, a célula da malha, o risco individual ao público ($10^{-5}$ não tolerável e $10^{-6}$ desprezível por ano, por padrão) e as linhas F-N ($F = 10^{-3}/N^{2}$ e $F = 10^{-5}/N^{2}$, por padrão). Os valores padrão dos critérios são os da CETESB P4.261 \[12\], como as fontes secundárias os citam, por isso confira-os com a edição que se aplica à planta.



<a id="fig:pha_3d_risk"></a>
![Os contornos de risco individual do exemplo na janela 3D.](images/screens_pha/pha_3d_risk.jpg)

*Figura 12: Os contornos de risco individual do exemplo na janela 3D.*



#### Integridade e inspeção {#sec:pha_integrity}

A aba **Integridade** é uma inspeção baseada em risco da planta no estilo da API RP 580 e da API RP 581. Ela agrupa as linhas e os equipamentos em circuitos de corrosão, coloca pontos de medição de espessura neles e calcula, a partir das leituras, a taxa de corrosão, a vida remanescente, o risco numa matriz 5x5 e a data da próxima inspeção de cada ponto. **Iniciar o estudo** propõe os circuitos e um ponto de medição de espessura em cada linha do modelo 3D da planta e em cada casco de um vaso, tanque, coluna ou trocador.

- **Circuitos de corrosão:** o DWSIM verifica em cada corrente se há água livre, CO2, H2S, oxigênio e cloretos, e qual é a sua faixa de temperatura (abaixo de 60 °C, de 60 a 260 °C, acima de 260 °C). Uma operação unitária assume o ambiente da sua primeira entrada, e dois vizinhos compartilham um circuito quando os seus ambientes são iguais. Um circuito recebe aço carbono (aço carbono para baixa temperatura abaixo de -29 °C, ou 304L abaixo de -46 °C) e uma sobre-espessura de corrosão de 3 mm, ou de 1.5 mm quando ele é seco, e a equipe pode mudar as duas coisas. **Propor os circuitos de novo** propõe os circuitos a partir das correntes como elas estão agora, para que você os aceite ou descarte.

- **Mecanismos de dano:** corrosão por CO2, H2S e oxigênio em meio úmido e trincamento sob tensão por sulfeto (NACE MR0175 / ISO 15156) para aços carbono e de baixa liga, corrosão sob tensão por cloretos de aços inoxidáveis austeníticos acima de 60 °C, sulfetação em alta temperatura acima de 260 °C com H2S, fratura frágil abaixo do limite do material, uma tensão admissível reduzida acima do seu limite de temperatura, e erosão acima da velocidade erosional da API RP 14E. A taxa prevista do aço carbono e do aço de baixa liga vem dos modelos de CO2, H2S e oxigênio da extensão Corrosion and Scaling, na pior corrente do circuito, e a equipe pode digitar a sua própria taxa para o circuito.

- **Pontos de medição de espessura:** a espessura nominal de uma linha é a parede dela no modelo 3D, e a de um casco é a chapa acima da espessura requerida mais a sobre-espessura de corrosão. A espessura requerida segue o projeto à pressão da ASME B31.3 para tubulação e da ASME VIII UG-27 para cascos, a 1.1 vez a pressão de operação, com um mínimo estrutural de 1.8 mm para tubulação e de 2.5 mm para cascos. As leituras levam a sua data, quem as fez e o método, e **Importar leituras...** as lê de um arquivo de texto com uma leitura por linha (ponto; data; espessura em mm; feita por; método).

- **Taxas e vida remanescente:** a taxa de longo prazo vai da primeira leitura (ou da espessura nominal e da data de entrada em serviço) até a última, e a taxa de curto prazo vai da penúltima leitura até a última (API 570). Um ponto usa a maior entre essas taxas e a taxa do seu circuito. A sua espessura na data do estudo é a última leitura menos a taxa multiplicada pelos anos desde então, e a sua vida remanescente é a espessura acima da requerida dividida pela taxa.

- **Risco:** a categoria de probabilidade vem da vida remanescente (categoria 1 a partir de 20 anos, 2 a partir de 10, 3 a partir de 5, 4 a partir de 2, e 5 abaixo disso). Ela sobe uma categoria quando não há leituras ou quando a última leitura é mais antiga que o maior intervalo, e é pelo menos 3 quando há um mecanismo de trincamento. A categoria de consequência vem da área em que os vazamentos do item na APR atingem 1 % de letalidade ao ar livre, ponderada pelas suas frequências, de A (até 100 ft$^2$, 9.3 m$^2$) a E (acima de 10000 ft$^2$, 929 m$^2$). A soma das duas categorias dá o nível de risco: até 4 é baixo, 5 e 6 é médio, 7 e 8 é médio-alto, e 9 e 10 é alto.

- **Plano de inspeção:** a próxima inspeção é a última leitura mais o menor entre o maior intervalo do nível de risco (10, 5, 3 e 1 anos) e a metade da vida remanescente (API 510, API 570). Um ponto sem leituras pede uma leitura de referência, e um ponto que está na espessura requerida ou abaixo dela pede uma avaliação de adequação ao uso (API 579-1) ou um reparo. A coluna **Método** propõe medição de espessura por ultrassom para perda de espessura generalizada, varredura ultrassônica ou radiografia de perfil para perda de espessura localizada, e as verificações das soldas para trincamento.



<a id="fig:pha_integrity"></a>
![Os pontos de medição de espessura do exemplo com as suas taxas, vidas remanescentes, risco e próximas inspeções, e as leituras do casco de V-100.](images/screens_pha/integrity_points.png)

*Figura 13: Os pontos de medição de espessura do exemplo com as suas taxas, vidas remanescentes, risco e próximas inspeções, e as leituras do casco de V-100.*



**Mostrar em 3D** desenha cada circuito na cor do risco do seu pior ponto e cada ponto de medição de espessura como um marcador que o usuário pode arrastar até o seu lugar no tubo. A janela Relatório tem a seção **Integridade e inspeção**, o assistente de IA lê e altera o estudo com as suas ferramentas de integridade, e o tutorial *Integridade e inspeção da planta* percorre o exemplo. Os limites das categorias, as áreas e os intervalos são os valores padrão do DWSIM, tirados de resumos públicos da API 580/581, da API 510 e da API 570, e a aba **Configurações** do estudo permite que a equipe defina os seus; a probabilidade é uma escala semiquantitativa a partir da vida remanescente e não substitui os fatores de dano da API 581.

#### Saúde ocupacional {#sec:pha_health}

Os acidentes são eventos raros. As pessoas que operam a planta também encontram os seus agentes todos os dias, em pequenas doses: o ruído das válvulas e das máquinas, os vapores que vazam dos acessórios, o calor dos equipamentos quentes e o esforço para operar as válvulas manuais. O grupo **Saúde ocupacional** (*Occupational health*) da janela estima essas exposições a partir do mesmo fluxograma, do mesmo modelo 3D da planta e do mesmo terreno. Os resultados são estimativas de modelos, que servem para planejar as medições e os controles, e eles não substituem as medições que as normas exigem.

##### As normas do estudo

A configuração **Saúde ocupacional: normas aplicadas e citadas** (*Occupational health: standards applied and cited*) escolhe as normas que as abas aplicam e citam (tabela [6](#tab:pha_frames)). Um estudo novo usa o quadro Brasil quando a interface está em português do Brasil, e usa o quadro Internacional nos outros idiomas. A física do ruído, da dispersão e do calor não muda com o quadro, e só mudam os critérios, os nomes e as citações.



<a id="tab:pha_frames"></a>



| **Quadro** | **Ruído** | **Calor** | **Inventário e mapa** |
|:---|:---|:---|:---|
| Brasil | NR-15 Anexo 1 ($q=5$) e NHO-01 ($q=3$) \[15, 17\] | IBUTG da NHO-06, NR-15 Anexo 3 e o nível de ação da NR-09 \[15, 16, 18\] | Inventário do PGR da NR-1, mapa de riscos da NR-5 \[24, 25\] |
| Internacional | 85 dB(A), $q=3$ (ACGIH TLV, ISO 9612) \[26\] | WBGT da ISO 7243, ACGIH TLV \[19, 26\] | Inventário de riscos da ISO 45001 \[27\] |
| Estados Unidos | OSHA PEL ($q=5$) e NIOSH REL ($q=3$) | WBGT da ISO 7243, NIOSH REL \[19\] | Inventário de riscos da ISO 45001 \[27\] |

Tabela 6: Os quadros de normas do estudo de saúde ocupacional.



##### Pontos de trabalho e grupos de exposição

Um ponto de trabalho é um local onde as pessoas passam tempo, e um grupo homogêneo de exposição (GHE) é um conjunto de trabalhadores com as mesmas tarefas e, portanto, com a mesma exposição. Cada grupo tem uma base, onde passa o tempo que as suas tarefas deixam livre, e as suas tarefas: uma permanência em um ponto ou uma ronda por vários pontos, com os minutos em cada ponto, quantas vezes ela acontece por turno e a cada quantos turnos. Uma tarefa pode abrir o processo (amostragem, drenagem, troca de filtro, passagem de pig, manutenção ou carregamento) e tem uma atividade, do repouso ao trabalho muito pesado. **Propor a partir da planta** (*Propose from the plant*), na aba **Pontos de trabalho e grupos** (*Work points and groups*), adiciona um ponto em cada edificação ocupada do terreno e ao lado de cada item que uma pessoa visita, o grupo dos operadores da sala de controle e o grupo dos operadores de campo, que fazem a ronda pelos itens duas vezes por turno. Se o botão for pressionado de novo, o DWSIM adiciona só o que falta, e os pontos que a equipe removeu ou moveu ficam como a equipe os deixou.

A aba **Dados dos componentes** (*Compound data*) guarda os limites ocupacionais que a exposição química usa: a NR-15 Anexo 11, o NIOSH REL e o OSHA PEL. Os TLVs da ACGIH são protegidos por direitos autorais da ACGIH, por isso o DWSIM não os distribui, e a equipe pode digitá-los.

##### Ruído

A aba **Ruído** (*Noise*) calcula a potência sonora das válvulas de controle do fluxograma com a IEC 60534-8-3 para gás e a IEC 60534-8-4 para líquido \[13, 14\], das bombas, dos compressores e dos expansores pela sua potência (Bies e Hansen), e dos resfriadores a ar pela velocidade na ponta das pás do ventilador. Em seguida, ela leva o som até o solo com a ISO 9613-2 \[20\], em oitavas de 63 Hz a 8 kHz, considerando a distância, a absorção do ar, o solo e a barreira que os grandes equipamentos e as edificações formam. A equipe pode digitar a potência sonora do fabricante, deixar uma fonte de fora ou adicionar uma fonte que o DWSIM não modela, como uma tocha (flare) ou um forno. A dose diária de cada grupo segue o seu turno em um dia em que todas as tarefas acontecem, diante dos critérios do quadro de normas, e o nível de ação é uma dose de 50 %. A planta de locação e a janela 3D desenham o mapa de ruído em faixas de 5 dB(A).



<a id="fig:pha_noise"></a>
![A aba Ruído (<em>Noise</em>) do exemplo: as fontes, a dose diária dos grupos e o nível nos pontos de trabalho.](images/screens_pha/pha_17_noise.png)

*Figura 14: A aba Ruído (<em>Noise</em>) do exemplo: as fontes, a dose diária dos grupos e o nível nos pontos de trabalho.*



##### Agentes químicos

A aba **Agentes químicos** (*Chemicals*) estima as emissões fugitivas de cada item a partir dos seus acessórios (válvulas, selos de bombas e de compressores, válvulas de alívio, conexões, linhas com extremidade aberta e pontos de amostragem), do serviço deles e dos fatores de emissão médios da EPA-453/R-95-017 \[21\]. Ela dispersa as emissões até os pontos de trabalho ao ar livre com uma pluma gaussiana, na condição meteorológica que tem o vento mais fraco e na pior direção para cada ponto, e dentro de uma edificação que abriga equipamentos com uma caixa bem misturada. Uma tarefa que abre o processo soma o seu pico no campo próximo do trabalhador, pelo modelo de duas zonas da AIHA. A exposição de um grupo é a sua média ponderada no tempo ao longo do turno, com os seus picos de 15 minutos, e, se o turno for mais longo do que 8 horas, o limite é reduzido por Brief e Scala. Para uma mistura, o DWSIM soma a razão de cada componente sobre o seu limite. O veredito compara a exposição com os limites do quadro de normas: acima do limite, acima do nível de ação (metade do limite) ou abaixo dele.

##### Calor

A aba **Calor** (*Heat*) encontra as superfícies quentes do modelo 3D da planta, que estão mais de 5 °C acima do ar, com o seu isolamento, e calcula em cada ponto de trabalho a temperatura do ar, a temperatura radiante média, a temperatura de globo (ISO 7726) e o bulbo úmido natural (Liljegren et al.), e a partir deles o WBGT \[19\]. Um ponto ao ar livre recebe o sol se as configurações derem a irradiância solar, e um ponto em uma edificação que abriga equipamentos quentes recebe o ar mais quente dela. Os limites se referem à hora mais quente do trabalho, por isso o DWSIM toma os 60 minutos do turno de cada grupo que mais ficam acima do limite da sua própria atividade, e compara o WBGT médio e a taxa metabólica média $M$ (em W) desses minutos com o limite, $56.7 - 11.5\log_{10}M$, e com o nível de ação, $59.9 - 14.1\log_{10}M$. Esses são os números da NR-15 Anexo 3 e da NR-09, do TLV e do limite de ação da ACGIH, e do REL e do RAL do NIOSH, por isso eles são os mesmos nos três quadros.



<a id="fig:pha_heat"></a>
![A aba Calor (<em>Heat</em>) do exemplo: a superfície quente, a hora mais quente de cada grupo e o ambiente térmico nos pontos de trabalho.](images/screens_pha/pha_19_heat.png)

*Figura 15: A aba Calor (<em>Heat</em>) do exemplo: a superfície quente, a hora mais quente de cada grupo e o ambiente térmico nos pontos de trabalho.*



##### Válvulas manuais

A aba **Válvulas manuais** (*Manual valves*) verifica as válvulas manuais do modelo 3D da planta pelo ABS Guide for Ergonomic Notations \[22\] e pela EN 12570 \[23\]. Para cada válvula, o DWSIM encontra a superfície em que o operador fica, que é o nível do solo ou uma plataforma a até 600 mm da válvula, e se o operador precisa se esticar por cima de um guarda-corpo. Ele compara a altura do volante ou da alavanca acima dessa superfície com as faixas da categoria da válvula, e a força no aro com 450 N para iniciar a abertura da válvula e com a força de operação da EN 12570. A força vem de uma estimativa de triagem do torque a partir da pressão sobre a válvula fechada, até que a equipe digite o valor do fabricante. O veredito é *precisa de mudança* (*Needs a change*), *deveria melhorar* (*Should be improved*) ou *adequada* (*Fine*), e os achados dizem o que corrige a válvula.

Quando a drenagem da planta é desenhada na janela 3D, suas válvulas de dreno são válvulas manuais como as outras. Um dreno é aberto raramente, para manutenção, de modo que suas válvulas são da categoria 3. A primeira válvula de cada dreno também indica o que o dreno recebe e para onde ele vai. Um fluido que queima ou envenena enviado a um funil aberto, e um dreno perigoso acima da pressão do bloqueio duplo com uma única válvula, precisam de uma mudança, porque o dreno fechado e duas válvulas em série são a prática usual. Um dreno mais quente que 60 °C deve ser melhorado, porque o fluido queima a pele que ele respinga (ISO 13732-1 \[32\]): o operador precisa de luvas e de protetor facial, ou o dreno precisa de um resfriador.

Um dreno mais frio que 0 °C deve ser melhorado, porque a válvula e a sua linha congelam e o frio queima a pele (ISO 13732-3 \[33\]): o operador precisa de luvas isolantes e de um protetor facial. Um dreno mais frio que $-29$ °C precisa de mudança, porque o aço-carbono de um sistema de drenagem comum fica frágil abaixo do limite que a ASME B31.3 \[34\] fixa para ele sem ensaios de impacto. Esse dreno precisa de um vaso de drenagem fria ou de um vaporizador, ou o vaso deve se aquecer antes de ser drenado.

##### Trabalho em altura

A aba **Trabalho em altura** lista as plataformas, as escadas e as escadarias do modelo 3D da planta: os anéis dos vasos altos, as plataformas que o DWSIM adiciona nas válvulas acima de 1.83 m, e o acesso que o usuário desenha, aceita de uma proposta, ou encontra em um modelo importado ou em uma nuvem de pontos. A coluna Fonte diz de onde vem cada lugar. Uma plataforma onde uma queda é maior que 0.5 m precisa de um guarda-corpo a 1.1 m, um travessão intermediário e um rodapé (ISO 14122-3 \[29\]). Uma escada de marinheiro que sobe mais de 3 m precisa de uma gaiola ou de um sistema de proteção contra quedas, e acima de 10 m ela sobe em lances defasados de no máximo 6 m (ISO 14122-4). Uma escadaria tem inclinação de 20 a 45 graus e largura de pelo menos 600 mm. Uma válvula que trabalha estrangulando é manobrada com frequência, de modo que é melhor alcançá-la por uma escadaria do que por uma escada (ISO 14122-1). O trabalho em um lugar acima de 2 m é trabalho em altura conforme a NR-35 \[30\]. O tempo para chegar a um lugar, e a cada válvula manual, é um valor de triagem: uma caminhada da sala de controle por uma rota 30 % mais longa que a linha reta, 5 s para pegar uma escada, e uma subida de 0.25 m/s em uma escada ou de 0.35 m/s em uma escadaria.

Quando o sistema de alívio da planta é desenhado, a coluna Flare dá a radiação do seu flare elevado em cada lugar enquanto ele queima o alívio de pico, pela abordagem simples da API 521 \[31\]: 20 % do calor do gás é irradiado a partir de um ponto na ponta da chaminé, sem vento e sem sol. As pessoas podem permanecer onde a radiação é de até 1.58 kW/m$^2$, atuar por 2 a 3 minutos até 4.73 kW/m$^2$, e atuar por até 30 s até 6.31 kW/m$^2$, de modo que um lugar acima de 4.73 kW/m$^2$ precisa de uma mudança e um lugar acima de 1.58 kW/m$^2$ deve ser melhorado. Um flare de solo fechado mantém sua chama dentro do seu casco, por isso o estudo não conta sua radiação. Um respiro de uma válvula de alívio para a atmosfera termina 3 m acima das plataformas em um raio de 15 m dele, e uma plataforma que não atende a isso precisa de uma mudança.

##### O inventário de riscos

A aba **Inventário de riscos** (**Inventário do PGR** no referencial do Brasil) reúne os resultados das outras abas em um só inventário: para cada grupo, seu ruído, seu calor, cada composto que ele respira, a mistura deles, as válvulas manuais, o trabalho em altura, os drenos e a radiação do flare quando o grupo trabalha na planta, com a fonte, o possível dano e a exposição em relação ao seu limite. O DWSIM classifica a probabilidade de 1 a 4 a partir da exposição sobre o limite, pelas categorias de exposição da estratégia da AIHA \[28\], e a severidade de 1 a 4 a partir do dano do agente, pelas classificações de efeito à saúde da mesma estratégia. O nível é o produto delas: baixo até 3, moderado até 6, alto até 9 e crítico a partir de 12. A equipe digita suas próprias classificações onde as do DWSIM não se aplicam, os controles existentes e a ação do plano, e o estudo guarda apenas o que a equipe digitou, de modo que o inventário acompanha cada mudança das outras abas.



<a id="fig:pha_pgr"></a>
![O inventário de riscos do exemplo, com a sua matriz de probabilidade e severidade.](images/screens_pha/pha_21_pgr.png)

*Figura 16: O inventário de riscos do exemplo, com a sua matriz de probabilidade e severidade.*



#### O mapa de riscos {#sec:pha_riskmap}

Um mapa de riscos é um desenho da planta com um círculo em cada local onde as pessoas encontram um risco, e ele é afixado na entrada de cada área. As suas cores vêm da Portaria 25/1994 da NR-5 \[25\]: verde para físico, vermelho para químico, marrom para biológico, amarelo para ergonômico e azul para riscos de acidentes. Cada círculo é pequeno, médio ou grande conforme a severidade do risco, e os riscos de um mesmo local e de um mesmo tamanho dividem um círculo em setores. A aba **Mapa de riscos** (*Risk map*) do grupo **Arranjo** (*Layout*), que se chama **Mapa de riscos (NR-5)** (*Risk map (NR-5)*) no quadro Brasil, propõe os riscos a partir do que o estudo já tem: as fontes de ruído, as superfícies quentes e frias, os componentes tóxicos e corrosivos dos itens, a exposição nos pontos de trabalho, as válvulas manuais, o incêndio e a explosão de cada item com material inflamável, a pressão de cada vaso pelo seu equivalente em TNT, as máquinas rotativas, os equipamentos com mais de 4 m de altura, e a sala de controle, o almoxarifado, a oficina, a subestação e o portão do terreno. O comitê de segurança (a CIPA, no Brasil) revisa o mapa: ele muda o tamanho ou o texto de um risco, deixa de lado os riscos que não se aplicam e adiciona os seus próprios.



<a id="fig:pha_riskmap"></a>
![A aba Mapa de riscos (<em>Risk map</em>) do exemplo: os 10 riscos que o DWSIM propõe em 6 locais.](images/screens_pha/pha_22_risk_map.png)

*Figura 17: A aba Mapa de riscos (<em>Risk map</em>) do exemplo: os 10 riscos que o DWSIM propõe em 6 locais.*



**Mostrar na planta de locação** (*Show on the plot plan*) desenha os círculos embaixo de cada local, e **Mostrar em 3D** (*Show in 3D*) desenha um anel no solo para cada risco, na cor do seu grupo (figura [18](#fig:pha_3d_riskmap)). **Salvar o cartaz...** (*Save the poster...*) grava o mapa em páginas A3 em paisagem, como PDF ou PNG, com a planta e a tabela dos riscos (figura [19](#fig:pha_poster)). **Formulário do documento...** (*Document form...*), ao lado de **Exportar para o Excel...**, escolhe o formulário da pasta de trabalho e do cartaz, Petrobras N-381 ou ISO 7200, e preenche os seus campos (seção [Formulários dos documentos](247-desenhos-com-o-cadcraft.md#sec:document_forms)).



<a id="fig:pha_3d_riskmap"></a>
![O mapa de riscos do exemplo na janela 3D.](images/screens_pha/pha_3d_risk_map.jpg)

*Figura 18: O mapa de riscos do exemplo na janela 3D.*





<a id="fig:pha_poster"></a>
![O cartaz do mapa de riscos do exemplo, em uma página A3.](images/screens_pha/pha_22b_poster.png)

*Figura 19: O cartaz do mapa de riscos do exemplo, em uma página A3.*



#### Configurações e exportação

A aba **Configurações** (*Settings*) guarda todas as premissas do estudo: as temperaturas que tornam uma superfície quente ou fria, o critério de toxicidade, as áreas, os diâmetros dos furos, os coeficientes de descarga, os casos meteorológicos, a temperatura e a umidade ambientes, a altura da liberação, os níveis de calor e de sobrepressão, a força da explosão, a profundidade de uma poça sem dique, a liberação mais longa e a exposição mais longa, as trocas de ar de uma edificação, o limite do terreno, a direção do vento dos desenhos 3D e os limites das categorias de frequência. Mais abaixo ficam as configurações das áreas classificadas, da localização de edificações, da água de incêndio, das rotas de fuga, dos contornos de risco e do estudo de saúde ocupacional. Pressione **Aplicar e montar novamente** (*Apply and build again*) para rodar o estudo com os novos valores.

**Exportar para o Excel...** (*Export to Excel...*) grava o estudo inteiro em uma planilha Excel, com uma folha para cada parte: o inventário, as áreas, os componentes por item, os dados dos componentes, as liberações, os efeitos e as suas zonas, as edificações, a planilha da APR, a matriz de risco, as áreas classificadas, a localização de edificações e as suas contribuições, a cobertura contra incêndio, a demanda de água de incêndio, as rotas de fuga e as saídas sugeridas, o risco individual, a população e a curva F-N, as fontes e as doses de ruído, as fontes químicas e a exposição química, as fontes de calor e a sobrecarga térmica, as válvulas manuais, o inventário de riscos e o mapa de riscos. Quando o estudo tem itens do assistente de IA, a planilha os lista em uma folha **Itens assistidos pela IA** (*AI-assisted items*).

A janela de relatórios do menu Resultados (*Results*) tem uma seção para cada parte do estudo que tem um resultado: **Risco quantitativo** (*Quantitative risk*), **Ruído ocupacional** (*Occupational noise*), **Exposição ocupacional a agentes químicos** (*Occupational chemical exposure*), **Sobrecarga térmica ocupacional** (*Occupational heat stress*), **Ergonomia das válvulas manuais** (*Ergonomics of the manual valves*), **Inventário de riscos ocupacionais** (*Occupational risk inventory*) e **Mapa de riscos da planta** (*Risk map of the plant*), cada uma com a sua planta de locação, as suas tabelas e o seu método.

#### Dicas e revisões {#sec:pha_hints}

A janela da APR tem o mesmo painel **Dicas** (*Hints*) da janela do HAZOP (seção [Dicas e revisões](255-estudo-de-hazop.md#sec:hazop_hints)). Quando uma linha da planilha ou uma edificação da localização tem dicas em aberto, uma lâmpada aparece no cabeçalho da sua linha: amarela para informação, laranja quando uma das dicas é um aviso. O painel mostra as dicas da linha selecionada na aba Planilha da APR (*PrHA worksheet*) e da edificação selecionada na aba Localização de edificações (*Building siting*), e nas outras abas ele mostra as dicas do estudo inteiro. O botão **Dicas** no topo conta as dicas em aberto.

As verificações do DWSIM encontram uma edificação ocupada que a localização manda reforçar ou mudar de lugar enquanto as recomendações da planilha não a citam, cada ponto de encontro dentro da zona de perigo de um cenário, o maior incêndio quando ele precisa de mais água do que os pontos de água de incêndio fornecem, categorias depois das recomendações que são piores do que antes ou mais baixas sem uma nota, uma linha da maior gravidade sem uma recomendação que isole o inventário, as categorias da equipe a dois ou mais níveis de distância das do DWSIM, e recomendações do HAZOP para um nó que as suas linhas da APR não mencionam. **Deixar de lado** (*Set aside*) descarta um achado que a equipe já ponderou, e **Mostrar a linha** (*Show the row*) vai para a linha ou para a edificação da dica.

Os botões abaixo do painel enviam ao assistente de IA do DWSIM uma solicitação sobre o que está selecionado: **Revisar esta hipótese** (*Review this hypothesis*) (ou **Revisar esta edificação** (*Review this building*), **Revisar o estudo** (*Review the study*)), **O que está faltando?** (*What’s missing?*) e **Questionar as categorias** (*Challenge the categories*). O assistente escreve os seus pontos no painel como dicas, cada uma com a sua evidência. Uma dica do assistente sobre uma linha pode trazer uma mudança nela: um texto que o DWSIM acrescenta às causas, à detecção, às recomendações ou às notas, e as categorias que ela define. O DWSIM grava a mudança na linha somente quando a equipe clica em **Aceitar a mudança** (*Accept the change*).



<a id="fig:pha_hints"></a>
![A dica da hipótese 3 do exemplo: uma linha de gravidade IV sem uma recomendação que isole o inventário.](images/screens_pha/pha_14_hints.png)

*Figura 20: A dica da hipótese 3 do exemplo: uma linha de gravidade IV sem uma recomendação que isole o inventário.*



#### Exemplo: a planta de separação em dois estágios

O exemplo é a planta de separação em dois estágios do estudo de HAZOP (seção [§](255-estudo-de-hazop.md#sec:hazop)): a alimentação a 30 bar vai para o V-100, e o líquido dele segue pela LV-100 até o V-200 a 8 bar. O seu terreno, montado na janela 3D, tem uma sala de controle 36 m a leste do V-100, um escritório da planta em um trailer 45 m ao norte, um almoxarifado 32 m a oeste, um prédio administrativo a 130 m de distância, a sudeste, dois hidrantes, um ponto de encontro 90 m a oeste e uma cerca de 120 m por 120 m com um portão no lado oeste.

O inventário tem 12 itens em 2 áreas, que contêm 1945 kg, e toda essa massa é inflamável (figura [1](#fig:pha_inventory)). O V-100 contém 1067 kg de líquido e 117 kg de vapor a 29 bar g e 31.5 °C, e os seus perigos são *Inflamável* (*Flammable*), *Acima do ponto de fulgor* (*Above flash point*), *Vaporização súbita* (*Flashing liquid*) e *Pressão* (*Pressure*). O pequeno vazamento do espaço de gás do V-100 libera 0.18 kg/s com frequência de $7.4\times10^{-5}$ por ano, e a ruptura libera 707 kg/s em 0.2 s com frequência de $3.5\times10^{-6}$ por ano. A Tabela [7](#tab:pha_example_effects) apresenta alguns dos efeitos.



<a id="tab:pha_example_effects"></a>



| **Efeito** | **O que ele atinge** | **Gravidade** |
|:---|:---|:---|
| Jato de fogo, pequeno vazamento do espaço de gás do V-100, D 5 m/s | 5 kW/m$^{2}$ a 2.6 m (chama de 6.5 m) | II Marginal |
| Incêndio em poça, pequeno vazamento do espaço de líquido do V-100, D 5 m/s | 12.5 kW/m$^{2}$ a 9.7 m, 1 % de letalidade a 10.5 m | III Crítica |
| Bola de fogo, grande vazamento do espaço de gás do V-100 | 12.5 kW/m$^{2}$ a 47.1 m, 5 kW/m$^{2}$ a 81 m | III Crítica |
| Incêndio em nuvem, pequeno vazamento do espaço de gás do V-200, F 1.5 m/s | LII (3.31 %) a 11.7 m, metade do LII a 16.5 m | III Crítica |
| Explosão, pequeno vazamento do espaço de gás do V-100, D 5 m/s | 0.1 bar a 8.7 m, 0.03 bar a 23.8 m | II Marginal |

Tabela 7: Alguns efeitos do exemplo.



A classificação de áreas encontra 35 fontes de liberação: 22 delas formam uma Zona 2 que se estende até 3.6 m, e 13 têm extensão desprezível. Na localização de edificações (figura [5](#fig:pha_siting)), a sala de controle tem um risco individual de $1.6\times10^{-5}$ por ano e a decisão *Reduzir (ALARP)* (*Reduce (ALARP)*); as explosões respondem por 99 % do seu risco. O escritório da planta é um trailer leve de madeira dentro da zona 1 da API RP 753, e a sua decisão é *Mudar de lugar* (*Relocate*). O almoxarifado não é ocupado, e o prédio administrativo tem $2.0\times10^{-6}$ por ano e *Reduzir (ALARP)*. A perda potencial de vidas de todas as edificações é $4.7\times10^{-4}$ por ano.

Os dois hidrantes alcançam o V-100 e o V-200, mas o incêndio em poça do V-100 impõe 139.1 kW/m$^{2}$ sobre o V-100 e o jato de fogo do V-200 impõe 149.5 kW/m$^{2}$ sobre o V-200, então os dois vasos precisam de resfriamento fixo, e o DWSIM sugere um sistema de aspersão em cada um. O incêndio de projeto é a bola de fogo da ruptura do espaço de gás do V-100, que exige 223 L/min de resfriamento e 1900 L/min de jatos de mangueira, ou 255 m$^{3}$ de água para os 120 minutos do incêndio (figura [6](#fig:pha_coverage)). As rotas de fuga têm 5 postos, 1 ponto de encontro e 24 zonas de perigo. O incêndio em nuvem de uma ruptura da linha 8 cobre o único ponto de encontro na condição meteorológica F, então a recomendação é um segundo ponto de encontro do outro lado da planta.

A planilha tem 28 hipóteses acidentais (figura [10](#fig:pha_worksheet)): 7 são toleráveis e 21 são moderadas, e a matriz não tem nenhum risco não tolerável. Para a ruptura do espaço de gás do V-100, de frequência A e gravidade IV, o DWSIM recomenda detectores de gás inflamável com alarme, uma válvula de bloqueio operada remotamente para isolar o inventário do V-100, proteção passiva contra fogo e o resfriamento dos equipamentos próximos, uma revisão da localização da sala de controle e uma análise quantitativa do risco para o público além do limite do terreno. As verificações do painel de dicas mostram que o escritório da planta precisa ser mudado de lugar, que o incêndio em nuvem da linha 8 cobre o único ponto de encontro e que quatro linhas de gravidade IV não têm uma válvula de bloqueio operada remotamente entre as suas recomendações.

Os contornos de risco contam 172 cenários com frequência (figura [11](#fig:pha_risk)). O maior risco individual é $1.7\times10^{-4}$ por ano, nos itens, e a cerca chega a $6.9\times10^{-6}$ por ano, o que fica na faixa ALARP do critério do público. A sala de controle tem um risco do local de $2.2\times10^{-5}$ e um risco da pessoa de $5.1\times10^{-6}$ por ano. A curva F-N vai até 6 mortes, que vêm das explosões das rupturas das linhas na condição meteorológica F, e fica na faixa ALARP, e a perda potencial de vidas é $1.9\times10^{-4}$ por ano.

Quando o DWSIM propõe os pontos de trabalho e os grupos, ele adiciona 5 pontos e os dois grupos. As cinco válvulas de controle são as únicas fontes de ruído: a PV-200 é a mais ruidosa, com 89.7 dB(A) de potência sonora, e o maior nível do mapa é 80.1 dB(A), ao lado dela (figura [14](#fig:pha_noise)). Os 17 pontos de emissão vazam 0.632 kg/h no total, e os grupos respiram 0.076 e 0.078 ppm de n-hexano diante do NIOSH REL de 50 ppm. O V-100 é a única superfície quente, a 31.5 °C, e a hora mais quente dos dois grupos tem um WBGT de 22.5 °C diante de limites de 30.8 e 30.0 °C (figura [15](#fig:pha_heat)). A única válvula manual, FV-100, tem o seu volante 2020 mm acima do solo, o que fica fora de alcance, por isso ela precisa de uma plataforma, de um volante de corrente ou de uma extensão de haste. O inventário de riscos tem 17 riscos, e todos são baixos, exceto as válvulas manuais dos operadores de campo, que são altas (figura [16](#fig:pha_pgr)). O mapa de riscos tem 10 riscos em 6 locais: 2 grandes, 5 médios e 3 pequenos (figura [17](#fig:pha_riskmap)).

#### Limitações

- As frequências são as genéricas do Purple Book. Os furos médios e grandes de um vaso não têm frequência lá, por isso não viram linhas da planilha.

- Os modelos de efeito são modelos de triagem sobre terreno plano. As nuvens seguem uma pluma gaussiana, e as explosões seguem o método multienergia do TNO com uma força de explosão para a planta toda.

- As posições vêm do modelo 3D da planta e do local da janela 3D. Um volume ou um comprimento que o DWSIM estima a partir do arranjo leva um asterisco.

- A classificação de áreas classificadas é uma primeira proposta, e a equipe a confere com a norma antes de ela ir para os desenhos.

- O DWSIM não sabe quanto uma recomendação reduz a frequência ou a severidade, por isso a equipe define as categorias depois das recomendações.

- A planilha do PrHA é exportada para uma pasta de trabalho do Excel. A janela Relatório tem seções para o risco quantitativo, o estudo de saúde ocupacional e o mapa de risco, e não tem uma para a planilha.

- O risco individual é calculado para uma pessoa ao ar livre que não escapa, a partir dos modelos de triagem sobre terreno plano, por isso os contornos são uma primeira estimativa para a localização e o planejamento do uso do solo.

- As exposições ocupacionais são estimativas de modelos para uma planta em operação normal. Os fatores de emissão descrevem uma planta sem programa de detecção e reparo de vazamentos, a aba de calor toma um único conjunto de condições meteorológicas, e o torque de uma válvula é uma estimativa de triagem. A equipe confere os riscos altos e críticos com medições antes de agir sobre eles.

- O inventário de riscos e o mapa de risco cobrem os agentes que o DWSIM consegue encontrar no estudo, no modelo 3D da planta e no local. Vibração, radiação, espaços confinados, contato com a pele e os riscos das tarefas não estão neles, por isso a equipe os adiciona.

- O mapeamento de fogo e gás toma as nuvens dos modelos de triagem na altura de liberação dos ajustes, sem obstáculos nem confinamento, e o alcance de um detector de chama a partir da raiz quadrada da liberação de calor. Suas metas e fogos de projeto são valores padrão que a equipe define.

#### Referências

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3.ª ed., Wiley/AIChE, Nova York, 2008.

Committee for the Prevention of Disasters, Methods for the Determination of Possible Damage (Green Book), CPR 16E, Haia, 1992.

API Recommended Practice 581, Risk-Based Inspection Methodology, 3.ª ed., American Petroleum Institute, Washington, 2016.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, Haia, 1999.

Committee for the Prevention of Disasters, Methods for the Calculation of Physical Effects (Yellow Book), CPR 14E, 3.ª ed., Haia, 1997.

IEC 60079-10-1:2020, Explosive atmospheres, Part 10-1: Classification of areas, Explosive gas atmospheres, International Electrotechnical Commission, Genebra, 2020.

API Recommended Practice 752, Management of Hazards Associated with Location of Process Plant Permanent Buildings, American Petroleum Institute, Washington.

API Recommended Practice 753, Management of Hazards Associated with Location of Process Plant Portable Buildings, American Petroleum Institute, Washington.

AIGA 093/16, Guideline for the Location of Occupied Buildings in Industrial Gas Plants, Asia Industrial Gases Association, Singapura, 2016.

Health and Safety Executive, Reducing Risks, Protecting People (R2P2), HSE Books, Sudbury, 2001.

API Standard 521, Pressure-relieving and Depressuring Systems, 7.ª ed., American Petroleum Institute, Washington, 2020.

CETESB, Norma P4.261, Risco de Acidente de Origem Tecnológica: Método para Decisão e Termos de Referência, Companhia Ambiental do Estado de São Paulo, São Paulo.

IEC 60534-8-3, Industrial-process control valves, Part 8-3: Noise considerations, Control valve aerodynamic noise prediction method, International Electrotechnical Commission, Genebra.

IEC 60534-8-4, Industrial-process control valves, Part 8-4: Noise considerations, Prediction of noise generated by hydrodynamic flow, International Electrotechnical Commission, Genebra.

Ministério do Trabalho e Emprego, NR-15, Atividades e Operações Insalubres, Anexos 1, 3 e 11, Brasília.

Ministério do Trabalho e Emprego, NR-09, Avaliação e Controle das Exposições Ocupacionais a Agentes Físicos, Químicos e Biológicos, Anexo 3, Brasília.

FUNDACENTRO, NHO 01, Avaliação da Exposição Ocupacional ao Ruído, São Paulo, 2001.

FUNDACENTRO, NHO 06, Avaliação da Exposição Ocupacional ao Calor, 2. ed., São Paulo, 2017.

ISO 7243:2017, Ergonomics of the thermal environment, Assessment of heat stress using the WBGT index, International Organization for Standardization, Genebra, 2017.

ISO 9613-2:1996, Acoustics, Attenuation of sound during propagation outdoors, Part 2: General method of calculation, International Organization for Standardization, Genebra, 1996.

U.S. Environmental Protection Agency, Protocol for Equipment Leak Emission Estimates, EPA-453/R-95-017, Research Triangle Park, 1995.

American Bureau of Shipping, Guide for Ergonomic Notations, Houston, 2021.

EN 12570, Industrial valves, Method for sizing the operating element, European Committee for Standardization, Bruxelas.

Ministério do Trabalho e Emprego, NR-1, Disposições Gerais e Gerenciamento de Riscos Ocupacionais, Brasília.

Ministério do Trabalho e Emprego, NR-5, Comissão Interna de Prevenção de Acidentes, e Portaria 25, de 29 de dezembro de 1994 (mapa de riscos), Brasília.

ACGIH, TLVs and BEIs, American Conference of Governmental Industrial Hygienists, Cincinnati.

ISO 45001:2018, Occupational health and safety management systems, Requirements with guidance for use, International Organization for Standardization, Genebra, 2018.

Jahn, S. D., Bullock, W. H., Ignacio, J. S., A Strategy for Assessing and Managing Occupational Exposures, 4. ed., AIHA, Falls Church, 2015.

ISO 14122, Safety of machinery, Permanent means of access to machinery, Parts 1, 3 and 4, International Organization for Standardization, Geneva, 2016.

Ministério do Trabalho e Emprego, NR-35, Trabalho em Altura.

Norma API 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

ISO 13732-1:2006, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 1: Hot surfaces, International Organization for Standardization, Geneva, 2006.

ISO 13732-3:2005, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 3: Cold surfaces, International Organization for Standardization, Geneva, 2005.

ASME B31.3-2022, Process Piping, The American Society of Mechanical Engineers, New York, 2022.

ISA-TR84.00.07-2026, Guidance on the Evaluation of Fire, Combustible Gas, and Toxic Gas System Effectiveness, International Society of Automation, Research Triangle Park, 2026.

