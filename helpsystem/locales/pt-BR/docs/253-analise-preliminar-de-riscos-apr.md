# Análise Preliminar de Riscos (APR)

#### Visão geral {#visão-geral-72}

Uma análise preliminar de riscos (APR; em inglês, PHA) pergunta o que está armazenado na planta, como pode escapar e o que acontece com as pessoas, as edificações e os equipamentos ao redor quando escapa. Cada linha da sua planilha é uma hipótese acidental: um vazamento de um dado tamanho em um dado item, com as suas causas, como os operadores o detectam, os seus efeitos, a sua frequência, a sua severidade e o risco que o par dá. As diretrizes do CCPS \[1\] descrevem o método.

Uma equipe de APR normalmente preenche os efeitos e as frequências com base na experiência. A APR do DWSIM os calcula a partir do fluxograma. Ela obtém da simulação o inventário retido e as condições de cada vaso e de cada tubulação, abre neles os furos padrão, executa os modelos de liberação e de efeitos e escreve a planilha a partir dos resultados. Quando o fluxograma tem um modelo 3D da planta, o DWSIM sabe onde cada item está, por isso ele também indica quais edificações um efeito atinge, quais áreas são classificadas, se a água de incêndio chega a cada item e se as pessoas conseguem sair a pé. A janela 3D mostra cada um desses resultados sobre a planta. Tudo o que o DWSIM propõe é um rascunho: a equipe lê a planilha, muda aquilo de que discorda e prioriza as recomendações.

A APR faz parte do DWSIM Patreon, nível 3 (Premium+), na interface Clássica e na interface multiplataforma. Quando a assinatura está ativa, o menu **Segurança** (*Process Safety*) tem a opção **Análise Preliminar de Riscos (APR)** (*Preliminary Hazard Analysis (PHA)*). Um fluxograma contém uma APR, que é guardada dentro do arquivo da simulação. O DWSIM guarda a APR no fluxograma cada vez que a equipe a altera, e o botão **Salvar** (*Save*) no topo faz o mesmo sob demanda; o arquivo da simulação ainda precisa ser salvo para mantê-la. Os rótulos da janela estão em inglês, e a lista **Idioma** (*Language*) no topo escreve os textos gerados (os perigos, as causas, os efeitos e as recomendações) em inglês ou em português.

#### A janela

Os botões no topo são **Montar o inventário** (*Build the inventory*), **Salvar** (*Save*) e **Exportar para o Excel...** (*Export to Excel...*), e o botão **Dicas** (*Hints*) ao lado deles mostra e oculta o painel de dicas à direita das abas (seção [Dicas e revisões](#sec:pha_hints)). A linha cinza no rodapé da janela diz em que ponto o estudo está: os itens, as hipóteses acidentais e quantas delas ficam em cada categoria de risco após as recomendações. As abas vêm em cinco grupos, na ordem do trabalho (tabela [1](#tab:pha_tabs)). Quando esta seção cita uma aba, a aba está dentro do seu grupo.



<a id="tab:pha_tabs"></a>



| **Grupo** | **Abas** | **O que contêm** |
|:---|:---|:---|
| Planta (*Plant*) | Inventário (*Inventory*), Áreas (*Areas*), Dados dos componentes (*Compound data*) | O que a planta contém e onde |
| Liberações e efeitos (*Releases and effects*) | Liberações (*Releases*), Efeitos (*Effects*), Edificações (*Buildings*) | O que pode vazar, até onde os seus efeitos chegam e quais edificações eles atingem |
| Arranjo (*Layout*) | Planta de locação (*Plot plan*), Áreas classificadas (*Hazardous areas*), Localização de edificações (*Building siting*), Cobertura contra incêndio (*Fire coverage*), Rotas de fuga (*Escape routes*) | Os estudos que dependem da posição dos equipamentos e das edificações |
| Risco (*Risk*) | Planilha da APR (*PHA worksheet*), Matriz de risco (*Risk matrix*) | As hipóteses acidentais com a sua frequência, severidade e risco |
| Configurações (*Settings*) |  | As premissas do estudo |

Tabela 1: Os grupos de abas da janela da APR.



Quando uma tabela da janela é mais larga que o espaço que tem, a tabela rola lateralmente e mantém inteiros os cabeçalhos das suas colunas. Em uma tela mais estreita que 1400 pixels, a janela abre com o painel de dicas oculto, para que as tabelas tenham toda a largura.

#### O inventário, as áreas e os dados dos componentes

A janela abre na aba **Inventário** (*Inventory*). Quando o estudo é novo, clique em **Montar o inventário** (*Build the inventory*): o DWSIM lê o fluxograma, divide-o em itens e executa todos os modelos do estudo. A linha de status na parte inferior mostra quando o inventário foi montado. Clique no botão de novo sempre que o fluxograma ou o site 3D mudar, para que a APR acompanhe as novas condições.

A tabela tem uma linha por item. Um vaso é um item, e cada tubulação do modelo 3D da planta que sai dele também é. Para cada item, o DWSIM dá o seu volume, o líquido e o vapor que ele contém, quanto disso é inflamável ou tóxico, a sua pressão e temperatura, a energia que a pressão armazena, e os perigos que ele encontra. Se o DWSIM precisa estimar um volume (uma tubulação cujo comprimento vem do arranjo 3D, por exemplo), ele marca o volume com um asterisco. Quando você seleciona uma linha da tabela, o painel abaixo explica cada perigo com os números do item, e a tabela à direita lista os componentes do item e a sua classe.



<a id="fig:pha_inventory"></a>
![A aba Inventário (<em>Inventory</em>) do exemplo: 12 itens em 2 áreas contêm 1945 kg, todos inflamáveis.](images/screens_pha/pha_00_inventory.png)

*Figura 1: A aba Inventário (<em>Inventory</em>) do exemplo: 12 itens em 2 áreas contêm 1945 kg, todos inflamáveis.*



A aba **Áreas** (*Areas*) agrupa os itens. As áreas são os nós de um estudo de HAZOP (seção [§](254-estudo-de-hazop.md#sec:hazop)): se o fluxograma tem um estudo de HAZOP, a APR usa os nós do primeiro, e caso contrário usa os nós que o DWSIM propõe. A lista **Áreas** da aba Configurações (*Settings*) escolhe outro estudo ou os nós propostos. A planilha, a planta de locação e as rotas de fuga usam as áreas.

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



A APR e a rede de água de incêndio da planta, que é uma rede de tubulações do DWSIM, compartilham os seus resultados por meio do fluxograma. **Enviar para a rede de incêndio** (*Send to the fire network*) escreve no fluxograma os incêndios da APR, as saídas que cada incêndio abre com as suas vazões, e as sugestões. Na janela **Proteção Contra Incêndio** (*Fire Protection*) da rede de tubulações, **Plant from the 3D Model** desenha as áreas da planta do modelo 3D na planta da rede, **Add PHA Suggestions** acrescenta cada saída sugerida com um novo ramal a partir do nó mais próximo, e **Import PHA Fires** transforma cada incêndio da APR em um cenário da rede, com as saídas desse incêndio abertas nas vazões de que ele precisa. Quando você monta o inventário da APR de novo depois disso, a cobertura conta as saídas da rede e as suas vazões calculadas.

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



**Mostrar as rotas em 3D** (*Show the routes in 3D*) desenha as rotas sobre o site: verde para as rotas sem perigo, laranja para os desvios e vermelho para as rotas que atravessam uma zona ou saem tarde demais. O botão **Rotas de fuga** (*Escape routes*) da planta de locação desenha as mesmas rotas vistas de cima (figura [7](#fig:pha_escape)).



<a id="fig:pha_escape"></a>
![As rotas de fuga do exemplo na planta de locação.](images/screens_pha/pha_06_plot_escape.png)

*Figura 7: As rotas de fuga do exemplo na planta de locação.*



#### A planilha e a matriz de risco

A aba **Planilha da APR** (*PHA worksheet*) tem uma linha por hipótese acidental: cada vazamento de cada item que tem frequência. O DWSIM propõe todas as colunas a partir dos resultados das outras abas (tabela [4](#tab:pha_columns)).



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

*Figura 8: A planilha da APR do exemplo.*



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

#### Configurações e exportação

A aba **Configurações** (*Settings*) contém todas as premissas do estudo: as temperaturas que tornam uma superfície quente ou fria, o critério tóxico, as áreas, os diâmetros dos furos, os coeficientes de descarga, os casos meteorológicos, a temperatura e a umidade ambientes, a altura da liberação, os níveis de radiação térmica e de sobrepressão, a intensidade da explosão, a profundidade de uma poça sem dique, a liberação mais longa e a exposição mais longa, as trocas de ar de uma edificação, o limite do terreno, a direção do vento dos desenhos 3D e os limites das categorias de frequência. Mais abaixo ficam as configurações das áreas classificadas, da localização de edificações, da água de incêndio e das rotas de fuga. Clique em **Aplicar e montar novamente** (*Apply and build again*) para executar o estudo com os novos valores.

**Exportar para o Excel...** (*Export to Excel...*) grava o estudo inteiro em uma pasta de trabalho, com uma planilha para cada parte: o inventário, as áreas, os componentes por item, os dados dos componentes, as liberações, os efeitos e as suas zonas, as edificações, a planilha da APR, a matriz de risco, as áreas classificadas, a localização de edificações e as suas contribuições, a cobertura de água de incêndio, a demanda de água de incêndio, as rotas de fuga e os pontos de água de incêndio sugeridos. Quando o estudo tem itens do assistente de IA, a pasta de trabalho os lista em uma planilha **Itens assistidos pela IA** (*AI-assisted items*).

#### Dicas e revisões {#sec:pha_hints}

A janela da APR tem o mesmo painel **Dicas** (*Hints*) da janela do HAZOP (seção [Dicas e revisões](254-estudo-de-hazop.md#sec:hazop_hints)). Quando uma linha da planilha ou uma edificação da localização tem dicas em aberto, uma lâmpada aparece no cabeçalho da sua linha: amarela para informação, laranja quando uma das dicas é um aviso. O painel mostra as dicas da linha selecionada na aba Planilha da APR (*PHA worksheet*) e da edificação selecionada na aba Localização de edificações (*Building siting*), e nas outras abas ele mostra as dicas do estudo inteiro. O botão **Dicas** no topo conta as dicas em aberto.

As verificações do DWSIM encontram uma edificação ocupada que a localização manda reforçar ou mudar de lugar enquanto as recomendações da planilha não a citam, cada ponto de encontro dentro da zona de perigo de um cenário, o maior incêndio quando ele precisa de mais água do que os pontos de água de incêndio fornecem, categorias depois das recomendações que são piores do que antes ou mais baixas sem uma nota, uma linha da maior gravidade sem uma recomendação que isole o inventário, as categorias da equipe a dois ou mais níveis de distância das do DWSIM, e recomendações do HAZOP para um nó que as suas linhas da APR não mencionam. **Deixar de lado** (*Set aside*) descarta um achado que a equipe já ponderou, e **Mostrar a linha** (*Show the row*) vai para a linha ou para a edificação da dica.

Os botões abaixo do painel enviam ao assistente de IA do DWSIM uma solicitação sobre o que está selecionado: **Revisar esta hipótese** (*Review this hypothesis*) (ou **Revisar esta edificação** (*Review this building*), **Revisar o estudo** (*Review the study*)), **O que está faltando?** (*What’s missing?*) e **Questionar as categorias** (*Challenge the categories*). O assistente escreve os seus pontos no painel como dicas, cada uma com a sua evidência. Uma dica do assistente sobre uma linha pode trazer uma mudança nela: um texto que o DWSIM acrescenta às causas, à detecção, às recomendações ou às notas, e as categorias que ela define. O DWSIM grava a mudança na linha somente quando a equipe clica em **Aceitar a mudança** (*Accept the change*).



<a id="fig:pha_hints"></a>
![A dica da hipótese 3 do exemplo: uma linha de gravidade IV sem uma recomendação que isole o inventário.](images/screens_pha/pha_14_hints.png)

*Figura 9: A dica da hipótese 3 do exemplo: uma linha de gravidade IV sem uma recomendação que isole o inventário.*



#### Exemplo: a planta de separação em dois estágios

O exemplo é a planta de separação em dois estágios do estudo de HAZOP (seção [§](254-estudo-de-hazop.md#sec:hazop)): a alimentação a 30 bar vai para o V-100, e o líquido dele segue pela LV-100 até o V-200 a 8 bar. O seu terreno, montado na janela 3D, tem uma sala de controle 36 m a leste do V-100, um escritório da planta em um trailer 45 m ao norte, um almoxarifado 32 m a oeste, um prédio administrativo a 130 m de distância, a sudeste, dois hidrantes, um ponto de encontro 90 m a oeste e uma cerca de 120 m por 120 m com um portão no lado oeste.

O inventário tem 12 itens em 2 áreas, que contêm 1945 kg, e toda essa massa é inflamável (figura [1](#fig:pha_inventory)). O V-100 contém 1067 kg de líquido e 117 kg de vapor a 29 bar g e 31.5 °C, e os seus perigos são *Inflamável* (*Flammable*), *Acima do ponto de fulgor* (*Above flash point*), *Vaporização súbita* (*Flashing liquid*) e *Pressão* (*Pressure*). O pequeno vazamento do espaço de gás do V-100 libera 0.18 kg/s com frequência de $7.4\times10^{-5}$ por ano, e a ruptura libera 707 kg/s em 0.2 s com frequência de $3.5\times10^{-6}$ por ano. A Tabela [6](#tab:pha_example_effects) apresenta alguns dos efeitos.



<a id="tab:pha_example_effects"></a>



| **Efeito** | **O que ele atinge** | **Gravidade** |
|:---|:---|:---|
| Jato de fogo, pequeno vazamento do espaço de gás do V-100, D 5 m/s | 5 kW/m$^{2}$ a 2.6 m (chama de 6.5 m) | II Marginal |
| Incêndio em poça, pequeno vazamento do espaço de líquido do V-100, D 5 m/s | 12.5 kW/m$^{2}$ a 9.7 m, 1 % de letalidade a 10.5 m | III Crítica |
| Bola de fogo, grande vazamento do espaço de gás do V-100 | 12.5 kW/m$^{2}$ a 47.1 m, 5 kW/m$^{2}$ a 81 m | III Crítica |
| Incêndio em nuvem, pequeno vazamento do espaço de gás do V-200, F 1.5 m/s | LII (3.31 %) a 11.7 m, metade do LII a 16.5 m | III Crítica |
| Explosão, pequeno vazamento do espaço de gás do V-100, D 5 m/s | 0.1 bar a 8.7 m, 0.03 bar a 23.8 m | II Marginal |

Tabela 6: Alguns efeitos do exemplo.



A classificação de áreas encontra 35 fontes de liberação: 22 delas formam uma Zona 2 que se estende até 3.6 m, e 13 têm extensão desprezível. Na localização de edificações (figura [5](#fig:pha_siting)), a sala de controle tem um risco individual de $1.6\times10^{-5}$ por ano e a decisão *Reduzir (ALARP)* (*Reduce (ALARP)*); as explosões respondem por 99 % do seu risco. O escritório da planta é um trailer leve de madeira dentro da zona 1 da API RP 753, e a sua decisão é *Mudar de lugar* (*Relocate*). O almoxarifado não é ocupado, e o prédio administrativo tem $2.0\times10^{-6}$ por ano e *Reduzir (ALARP)*. A perda potencial de vidas de todas as edificações é $4.7\times10^{-4}$ por ano.

Os dois hidrantes alcançam o V-100 e o V-200, mas o incêndio em poça do V-100 impõe 139.1 kW/m$^{2}$ sobre o V-100 e o jato de fogo do V-200 impõe 149.5 kW/m$^{2}$ sobre o V-200, então os dois vasos precisam de resfriamento fixo, e o DWSIM sugere um sistema de aspersão em cada um. O incêndio de projeto é a bola de fogo da ruptura do espaço de gás do V-100, que exige 223 L/min de resfriamento e 1900 L/min de jatos de mangueira, ou 255 m$^{3}$ de água para os 120 minutos do incêndio (figura [6](#fig:pha_coverage)). As rotas de fuga têm 5 postos, 1 ponto de encontro e 24 zonas de perigo. O incêndio em nuvem de uma ruptura da linha 8 cobre o único ponto de encontro na condição meteorológica F, então a recomendação é um segundo ponto de encontro do outro lado da planta.

A planilha tem 28 hipóteses acidentais (figura [8](#fig:pha_worksheet)): 7 são toleráveis e 21 são moderadas, e a matriz não tem nenhum risco não tolerável. Para a ruptura do espaço de gás do V-100, de frequência A e gravidade IV, o DWSIM recomenda detectores de gás inflamável com alarme, uma válvula de bloqueio operada remotamente para isolar o inventário do V-100, proteção passiva contra fogo e o resfriamento dos equipamentos próximos, uma revisão da localização da sala de controle e uma análise quantitativa do risco para o público além do limite do terreno. As verificações do painel de dicas mostram que o escritório da planta precisa ser mudado de lugar, que o incêndio em nuvem da linha 8 cobre o único ponto de encontro e que quatro linhas de gravidade IV não têm uma válvula de bloqueio operada remotamente entre as suas recomendações.

#### Limitações

- As frequências são as genéricas do Purple Book. Os furos médios e grandes de um vaso não têm frequência lá, então eles não viram linhas da planilha.

- Os modelos de efeito são modelos de triagem sobre terreno plano. As nuvens seguem uma pluma gaussiana, e as explosões seguem o método multi-energia da TNO com uma única intensidade de explosão para a planta inteira.

- As posições vêm do modelo 3D da planta e do terreno da janela 3D. Quando o DWSIM estima um volume ou um comprimento a partir do arranjo, o valor leva um asterisco.

- A classificação de áreas é uma primeira proposta, e a equipe a confere com a norma antes que ela vá para os desenhos.

- O DWSIM não sabe quanto uma recomendação reduz a frequência ou a gravidade, então a equipe define as categorias depois das recomendações.

- A APR é exportada para uma pasta de trabalho do Excel; ela não tem um relatório em Word ou em PDF.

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

