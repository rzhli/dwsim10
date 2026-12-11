# Simulador de Treinamento de Operadores (OTS)

#### O que é

Um simulador de processos responde à pergunta *o que a planta faria?* Um simulador de treinamento de operadores faz uma pergunta diferente: *o que o operador faria?* O Simulador de Treinamento de Operadores (OTS) transforma um fluxograma dinâmico do DWSIM em uma bancada de treinamento. Um instrutor executa a planta em uma velocidade escolhida, congela-a enquanto explica algo, injeta falhas e avalia o treinando. O treinando opera a planta a partir de uma tela de sala de controle com faceplates, alarmes, tendências e intertravamentos, e nunca vê o fluxograma. Simuladores de treinamento desse tipo são prática padrão nas indústrias de processo, e os motivos para usá-los (partidas mais seguras, menos paradas, operadores que já viram a situação anormal antes que ela aconteça) estão bem documentados .

O OTS faz parte do DWSIM Patreon, nível 3 (Premium+), nas duas interfaces: a interface Clássica no Windows e a interface multiplataforma no Windows, Linux e macOS. Quando a assinatura está ativa, um menu **OTS** (*Operator Training*) aparece na barra de menus principal com cinco entradas: **Estação do Instrutor** (*Instructor Station*), **Painel do Operador** (*Operator Panel*), **Telas do Operador** (*Operator Screens*), **Editor das Telas do Operador** (*Operator Screens Designer*) e **Estação do Operador (Remota)** (*Operator Station (Remote)*). Os arquivos, os cenários e as telas são os mesmos nas duas interfaces, de modo que um instrutor em uma delas pode passar um caso para um treinando na outra.

O sistema tem seis partes, todas construídas sobre o fluxograma dinâmico descrito anteriormente neste capítulo:

- **A sessão de treinamento**, que controla o relógio: uma integração cadenciada com fator de velocidade, congelamento e passo único, instantâneos e retrocesso, e um diário de tudo o que acontece.

- **A Estação do Instrutor** (*Instructor Station*), a janela na qual o instrutor conduz a sessão: cenários, malfunções, instantâneos, o diário e a pontuação.

- **O lado do operador**: um Painel do Operador (*Operator Panel*) gerado, com um bloco por controlador, válvula e equipamento, e Telas do Operador (*Operator Screens*) desenhadas que se parecem com o P&ID da planta, ambos com faceplates, uma faixa de alarmes e tendências.

- **Alarmes e intertravamentos**: um resumo de alarmes com reconhecimento, e um sistema de segurança com lógica de trip, travamento (latching), bypass, reset e first-out.

- **Saídas da sessão**: um servidor OPC UA para IHMs externas e bancadas de teste de CLP, e estações de operador remotas que espelham a sessão em outros PCs.

- **Um solucionador de rede pressão-vazão** que equilibra as vazões através de válvulas em série e em torno de misturadores, a cada passo.

Os cenários, as telas do operador e a lógica de intertravamento são armazenados dentro do arquivo do fluxograma (.dwxmz). Se você salvar o fluxograma depois de editar qualquer um deles, um colega que abrir o mesmo arquivo terá os mesmos exercícios, telas e trips.

As seções abaixo seguem a ordem em que você montaria um curso: preparar a planta, aprender os controles do instrutor, adicionar falhas, reuni-las em cenários com pontuação, construir o que o treinando vê e, por fim, executar uma sessão. Um curso prático completo com uma planta de exemplo está disponível no site DWSIM Tutorials, na seção Operator Training.

#### Preparação do modelo da planta

Um simulador de treinamento é tão bom quanto a planta por trás dele. No modo dinâmico, dois tipos de objetos dividem o trabalho: os **holdups** (vasos separadores, tanques, bombas, aquecedores, resfriadores, trocadores de calor, reatores) acumulam massa e energia e definem a pressão das correntes ao seu redor; as **válvulas** transformam uma diferença de pressão em uma vazão por meio da equação do Kv. Uma corrente entre um holdup e uma válvula tem, portanto, a pressão dada pelo holdup e a vazão dada pela válvula. As correntes de alimentação e de produto que não tocam nada de um dos lados mantêm a especificação que você lhes dá: uma pressão fixa (um coletor) ou uma vazão fixa.

Antes que um fluxograma possa ser usado pelo OTS, percorra esta lista uma vez:

1.  Resolva-o primeiro em estado estacionário. Uma execução dinâmica precisa de um ponto de partida consistente.

2.  Dê a cada holdup um volume e uma altura (aba Dinâmica (*Dynamics*) do editor do objeto). Os vasos têm volume zero por padrão, o que produz picos imediatos de pressão.

3.  Coloque cada válvula de controle em um modo Kv (Kv general, liquid, gas ou steam) e informe um Kv realista; a ferramenta de dimensionamento em estado estacionário da válvula fornece um. Defina a relação abertura/Kv e, se quiser um atuador realista, uma constante de tempo e um atraso.

4.  Dê às bombas uma condutância de vazão, um volume, uma velocidade nominal e uma velocidade-alvo, para que um trip possa pará-las; adicione inércia e torque do motor se quiser uma parada por inércia (coast-down).

5.  Defina as especificações das correntes: Vazão (*Flow*) nas alimentações fixas e Pressão (*Pressure*) em todas as outras.

6.  Adicione um medidor (analógico, digital ou de nível) para cada variável que o treinando precisa ver, com os seus limites de alarme LL, L, H e HH.

7.  Crie um cronograma com um integrador e um passo (5 s é um bom começo), execute-o por alguns minutos de tempo simulado e armazene o estado resultante como o estado inicial do fluxograma no cronograma. O OTS restaura esse estado sempre que uma sessão começa do zero; sem ele, cada execução começa onde a anterior terminou.

8.  Salve o arquivo.




![A planta de exemplo do curso tutorial no modo dinâmico: um vaso separador gás-líquido com uma malha de pressão, uma malha de nível, três válvulas Kv e cinco medidores.](images/screens_ots/01_01_flowsheet.png)

*A planta de exemplo do curso tutorial no modo dinâmico: um vaso separador gás-líquido com uma malha de pressão, uma malha de nível, três válvulas Kv e cinco medidores.*



#### A Estação do Instrutor

A Estação do Instrutor (*Instructor Station*) controla a sessão de treinamento. Abra-a a partir do menu OTS (*Operator Training*); a janela pode ficar aberta ao lado do fluxograma, e as janelas do treinando são separadas.




![A Estação do Instrutor (<em>Instructor Station</em>): barra de ferramentas, linha de status e a aba Cenários (<em>Scenarios</em>).](images/screens_ots/02_01_instructor.png)

*A Estação do Instrutor (<em>Instructor Station</em>): barra de ferramentas, linha de status e a aba Cenários (<em>Scenarios</em>).*



##### A barra de ferramentas

|  |  |
|:---|:---|
| **Controle** | **O que faz** |
| **Iniciar (*Start*)** | Inicia uma nova sessão: restaura o estado inicial do cronograma, zera os alarmes, as tendências e a pontuação, e executa. Depois de um Congelar, o mesmo botão retoma a sessão. |
| **Congelar (*Freeze*)** | Para no fim do passo atual e mantém tudo. Use-o para explicar algo, para tirar um instantâneo ou antes de restaurar um. |
| **Passo (*Step*)** | Resolve exatamente um passo. Se a sessão estiver ociosa, ele também inicia uma nova sessão. |
| **Parar (*Stop*)** | Encerra a sessão. O próximo Iniciar começa de novo a partir do estado inicial. |
| **Velocidade (x) (*Speed (x)*)** | Segundos simulados por segundo de relógio, de 0.1 a 20. Com um passo de 5 s, 1x significa um passo a cada 5 s do seu tempo, e 10x, um passo a cada 0.5 s. A velocidade pode ser alterada durante a execução. |
| **Cronograma (*Schedule*)** | O cronograma de dinâmica que a sessão executa (o seu integrador, o estado inicial e a lista de eventos). |
| **Fluxograma no modo painel de controle (*Flowsheet in control panel mode*)** | Coloca a janela do fluxograma no modo painel de controle, no qual o treinando pode mexer nos controladores e nas válvulas no desenho. As janelas do operador descritas abaixo são melhores para o treinando; esta caixa de seleção serve para demonstrações rápidas. |
| **Painel do operador..., Intertravamentos..., OPC UA..., Estações... (*Operator panel..., Interlocks..., OPC UA..., Stations...*)** | Abrem o painel do operador, o editor de intertravamentos, o servidor OPC UA e a janela das estações remotas. |
| **Rede P-F (*P-F network*)** | Liga (o padrão) ou desliga o solucionador de rede pressão-vazão. |

##### A linha de status

Enquanto a sessão está em execução, a linha de status mostra algo como *EM EXECUÇÃO, Tempo 00:02:35, Passo 31, 180 ms/passo, Estouros 0, Passos com falha 0, Alarmes 1, Rede: sem junções*. O tempo é o tempo simulado desde o Iniciar. Os milissegundos por passo informam quanto tempo de relógio o último passo levou; a sessão dorme pelo restante do orçamento do passo, que é o passo dividido pelo fator de velocidade. **Estouros** (*Overruns*) conta os passos que levaram mais tempo que o seu orçamento. Alguns são inofensivos; se eles aparecerem continuamente, o fator de velocidade está mais alto do que o PC consegue entregar, então reduza-o ou aumente o passo de integração no Gerenciador de Dinâmica (*Dynamics Manager*). **Passos com falha** (*Failed steps*) conta os passos que o solver não conseguiu completar.

##### Instantâneos e retrocesso

A aba **Instantâneos** (*Snapshots*) armazena e restaura todo o estado da planta. **Salvar instantâneo** (*Save snapshot*) (com um nome) funciona somente enquanto a sessão está congelada. **Restaurar** (*Restore*) traz a planta de volta a um instantâneo e deixa a sessão congelada para que você possa retomá-la a partir dali. **Retroceder** (*Backtrack*) volta a planta um certo número de segundos simulados usando o historiador, o que exige a opção **Enable historian** no Gerenciador de Dinâmica (*Dynamics Manager*). Os instantâneos são estados comuns do fluxograma armazenados, então eles são salvos com o arquivo e podem servir como estado inicial de um cenário.

Um bom uso do retrocesso: quando o treinando acabou de fazer um movimento errado, congele, retroceda 60 segundos, explique e retome. O diário guarda as duas tentativas.

##### O diário

A aba **Diário** (*Journal*) lista tudo o que aconteceu, com o tempo simulado e o tempo de relógio, em categorias que você pode filtrar: Sessão (iniciada, parada, retomada, cenário carregado, estações se conectando), Instrutor (congelar, passo, instantâneos, retrocesso, malfunções ativadas manualmente), Operador (set point alterado, controlador em manual, válvula aberta, bomba ligada, alarme reconhecido), Alarme (ativo ou normalizado, com o valor), Trip (intertravamento disparado, resetado, em bypass, first-out), Malfunção (armada, ativada, removida) e Solver (passos que falharam e o motivo, notas da rede). **Exportar CSV** (*Export CSV*) grava a lista inteira para o debriefing.

As ações do operador são detectadas de duas maneiras. Tudo o que é feito pelas janelas do OTS é registrado diretamente no diário com a redação do treinando, por exemplo *Set point de PID-012 -\> 2.5 bar*. As alterações feitas no fluxograma no modo painel de controle são detectadas pela comparação dos controladores, das válvulas e dos interruptores entre os passos.

##### Quando um passo falha

As resoluções dinâmicas falham de vez em quando: um flash não converge, um vaso esvazia. O integrador padrão para. A sessão do OTS, em vez disso, restaura o estado de antes do passo, escreve *Step failed to solve, plant held at the last good state* com o motivo na categoria Solver, conta o passo em Passos com falha e tenta o passo seguinte. Depois de dez falhas consecutivas, ela se congela e informa o motivo, para que uma planta com problema não dispare enquanto você conversa com o treinando. As causas usuais são uma válvula totalmente fechada em uma alimentação de vazão fixa ou um holdup que esvaziou.

#### Malfunções

Uma sessão de treinamento trata de coisas que dão errado. O instrutor injeta malfunções na planta em execução a partir da aba **Malfunções** (*Malfunctions*): uma válvula que emperra, uma bomba que desarma, um sensor que mente. Escolha o objeto do fluxograma (a lista de malfunções passa então a mostrar apenas os tipos que se aplicam a ele; as duas falhas que afetam a planta inteira aparecem quando nenhum objeto está selecionado), defina uma **gravidade** de 0 a 1 e uma **rampa** em segundos simulados, ao longo da qual a falha se desenvolve (zero significa uma mudança em degrau), e pressione **Ativar** (*Activate*). **Desativar** (*Deactivate*) remove a falha, e a planta se recupera até onde a física permite.

As malfunções podem ser ativadas com a sessão em execução ou congelada. Elas são aplicadas no início de cada passo, antes que os controladores atuem, de modo que um controlador não consegue desfazê-las.




![A aba Malfunções (<em>Malfunctions</em>) com uma malfunção de válvula de nível travada ativa.](images/screens_ots/03_01_malfunctions_tab.png)

*A aba Malfunções (<em>Malfunctions</em>) com uma malfunção de válvula de nível travada ativa.*



|  |  |  |
|:---|:---|:---|
| **Malfunção** | **Aplica-se a** | **O que acontece** |
| Válvula travada (*Valve stuck*) | Válvula | A haste para onde está. A válvula rejeita o que o controlador escreve, de modo que a abertura exibida é a real. |
| Valve fails closed, fails open | Válvula | A haste vai até 0 % ou 100 % ao longo da rampa e, enquanto isso, ignora o controlador. |
| Passagem na válvula (*Valve passing*) | Válvula | A válvula deixa de fechar de forma estanque: a abertura não pode cair abaixo da gravidade vezes 100 %. |
| Desarme de bomba (*Pump trip*) | Bomba (*Pump*) | A velocidade-alvo vai a zero e a bomba desacelera na taxa que a sua inércia permite; o aumento de pressão acompanha o quadrado da velocidade. Quando a falha é removida, o motor parte de novo. |
| Incrustação do trocador (*Exchanger fouling*) | Trocador de calor | A resistência de incrustação cresce a uma taxa proporcional à gravidade. |
| Perda de utilidade (*Utility loss*) | Aquecedor, resfriador no modo de carga térmica fixa | A carga térmica cai para (1 - gravidade) do que era, ao longo da rampa. |
| Sensor frozen, drift, bias, full scale, zero | Transmissor (*Transmitter*) | A leitura para de ser atualizada, deriva, fica deslocada ou trava no topo ou na base da faixa. |
| Falha de energia elétrica (*Power failure*) | Toda a planta | Todas as bombas desarmam e todos os aquecedores e resfriadores perdem a sua carga térmica. |
| Falha de ar de instrumentos (*Instrument air failure*) | Toda a planta | Todas as válvulas de controle vão para a sua posição de falha (fechada, a menos que estejam listadas como falha-aberta). |

#### O bloco Transmissor

Os controladores e os medidores do DWSIM leem o valor real do processo. Os instrumentos reais atrasam, têm tempo morto, acrescentam ruído e falham. O **Transmissor** (*Transmitter*) é uma operação unitária que o OTS adiciona à paleta de objetos (a sua tag começa com XT-): ele fica entre uma variável de processo e quem a lê. No seu editor, **Variável de processo e alarmes...** (*Process value and alarms...*) abre o mesmo editor que um medidor tem, no qual você escolhe o objeto e a propriedade a medir, as unidades e os limites de alarme. A **faixa** (limites inferior e superior, em unidades de exibição), uma **constante de tempo** de primeira ordem, um **tempo morto** e um desvio padrão de **ruído** completam o instrumento. Enquanto a sessão está em execução, o editor mostra o valor real e o valor medido lado a lado.




![O editor do Transmissor (<em>Transmitter</em>).](images/screens_ots/03_02_transmitter.png)

*O editor do Transmissor (<em>Transmitter</em>).*



Para que um controlador leia o instrumento, abra o controlador e mude a sua variável controlada para o Monitored Value do transmissor. A partir daí, cada malfunção de sensor se torna uma lição. Com um transmissor de pressão congelado, o controlador acha que nada muda, a pressão real deriva, e um medidor que ainda lê o valor real discorda do faceplate; o treinando precisa perceber a discordância e passar para manual. Com um transmissor que deriva, o controlador afasta lentamente a pressão real do set point enquanto o seu próprio display parece perfeito. Os alarmes de um transmissor são calculados sobre o valor medido, como em um SDCD real.

#### Cenários, objetivos e pontuação

Um **cenário** é um exercício salvo: onde a planta começa, a que velocidade o relógio anda, quais falhas entram e quando, e o que o treinando precisa alcançar para ser aprovado. Os cenários ficam dentro do arquivo do fluxograma, de modo que o mesmo exercício pode ser executado por qualquer instrutor que tenha o arquivo. A aba **Cenários** (*Scenarios*) lista os cenários; **Novo** (*New*) adiciona um, **Salvar todos** (*Save all*) grava-os no fluxograma, e **Carregar** (*Load*) torna ativo o cenário selecionado, restaurando o seu estado inicial, armando as suas falhas e zerando os seus objetivos.

Um cenário tem um nome e uma descrição, um cronograma, um estado inicial (qualquer estado armazenado do fluxograma, inclusive instantâneos), um fator de velocidade inicial, uma lista de **malfunções programadas** (malfunção, alvo, gravidade, rampa e o tempo simulado, contado a partir do Iniciar, em que ela é disparada) e uma lista de **objetivos**.

Cada objetivo tem um tipo, uma condição (uma tag-alvo, uma propriedade, um operador de comparação e um valor; ou um nível de alarme em um medidor; ou o nome de um intertravamento), pontos pela aprovação e, para dois dos tipos, uma penalidade. Os prazos e os tempos de permanência são segundos simulados após o Iniciar; os valores estão nas unidades de exibição do fluxograma.

|  |  |  |
|:---|:---|:---|
| **Tipo** | **É aprovado quando** | **Pontuação** |
| **Reach** | A condição se torna verdadeira antes do prazo e permanece verdadeira durante o tempo de permanência. | Pontos integrais em caso de sucesso; zero se o prazo passar. |
| **Avoid** | A condição nunca se torna verdadeira. | Cada ocorrência custa a penalidade; com uma penalidade igual a zero, uma única ocorrência reprova o objetivo. |
| **KeepInRange** | A propriedade permanece entre Mín e Máx durante pelo menos a fração exigida do exercício (90 % por padrão). | Cada segundo fora da faixa custa a penalidade; a fração decide a aprovação ou a reprovação. |
| **OperatorAction** | O treinando faz, antes do prazo, algo cujo texto no diário contém o texto da ação. | Pontos integrais em caso de sucesso. |

O texto que um objetivo OperatorAction procura é o texto que o diário registra. Faça a ação uma vez no painel do operador, leia a linha dela na aba Diário e copie a parte que a identifica: *Set point de PID-012* corresponde a qualquer mudança de set point nesse controlador; *Modo de PID-012 -\> MANUAL* corresponde à passagem para manual. As penalidades nunca levam um objetivo abaixo de zero.

Enquanto o exercício é executado, a aba **Exercício** (*Exercise*) mostra cada objetivo com o seu status (Pending, Passed, Failed), os pontos obtidos até o momento e um detalhe como *fora por 42 s* ou *atingido em 00:03:10*. **Encerrar exercício e pontuar** (*End exercise and score*) congela a sessão e decide os objetivos pendentes com base no que aconteceu até então: um Reach que não aconteceu é reprovado, e um Avoid que nunca disparou é aprovado. **Relatório...** (*Report...*) abre o relatório do exercício, um documento Markdown com a pontuação, o resultado de cada objetivo, contagens (ações do operador, alarmes disparados, trips de intertravamentos, falhas injetadas, passos com falha) e a linha do tempo completa, pronto para ser salvo e entregue ao treinando.




![A aba Exercício (<em>Exercise</em>) durante um cenário.](images/screens_ots/04_02_exercise_tab.png)

*A aba Exercício (<em>Exercise</em>) durante um cenário.*



Algumas regras ajudam a fazer bons cenários. No início, use uma falha por cenário; combine falhas somente depois que o treinando lidar com cada uma isoladamente. Dê ao treinando um minuto tranquilo antes da primeira falha. Use rampas: uma mudança em degrau é um quebra-cabeça, uma rampa é uma planta. Pontue o que importa: um Avoid no alarme HH, um KeepInRange na especificação do produto, um OperatorAction para o passo do procedimento que você está ensinando. Deixe o prazo generoso na primeira vez e aperte-o no cenário seguinte.

#### O Painel do Operador e os faceplates

O treinando nunca precisa ver o fluxograma. O **Painel do Operador** (*Operator Panel*) é uma janela de sala de controle construída automaticamente a partir da planta: um bloco por controlador, válvula, interruptor, bloco de entrada e equipamento, uma faixa de alarmes e um relógio. Abra-o a partir do menu OTS (*Operator Training*) ou com **Painel do operador...** (*Operator panel...*) na Estação do Instrutor (*Instructor Station*). Em um único PC, coloque-o em um segundo monitor; a seção sobre estações remotas explica como executá-lo no PC do treinando. O relógio mostra o tempo simulado e fica âmbar, com FROZEN ou STOPPED, quando o instrutor segura a planta.




![O Painel do Operador (<em>Operator Panel</em>) durante uma excursão de pressão, com um trip ativo.](images/screens_ots/05_01_operator_panel.png)

*O Painel do Operador (<em>Operator Panel</em>) durante uma excursão de pressão, com um trip ativo.*



Um bloco de controlador mostra PV, SP (digite um valor e pressione Enter), OUT, a saída manual (editável enquanto o controlador está em manual) e o modo, com um botão para alternar entre AUTO e MANUAL; a passagem para manual é sem solavancos. Um bloco de válvula mostra a abertura (com *stuck* em vermelho quando uma malfunção travou a haste), a vazão através dela e, conforme o caso, uma entrada Definir para uma válvula manual ou uma nota informando que um controlador a aciona. Os blocos de interruptor e de entrada fazem o que os blocos do fluxograma fazem. Os blocos de equipamento são valores somente leitura com uma ou duas ações: uma bomba tem uma velocidade-alvo e botões de partida e parada, um aquecedor ou resfriador no modo de carga térmica fixa tem uma entrada Set duty, os vasos mostram pressão, temperatura e nível, e as colunas mostram as condições e as cargas térmicas do topo e do fundo. Os medidores mostram o seu valor monitorado nas suas próprias unidades, com o nível de alarme em vermelho quando estão em alarme. O layout segue as recomendações usuais para IHMs de processo : cinzas discretos, o valor do processo em texto claro e cores reservadas para os alarmes.

Cada entrada, botão e chave passa pela sessão como uma **ação do operador**: ela é aplicada no início do passo seguinte e escrita no diário com a redação do treinando, para que os objetivos possam buscá-la.

Nas telas do operador descritas a seguir, se você clicar em um símbolo de equipamento, em um balão de instrumento ou em um botão configurado para isso, o DWSIM abrirá um **faceplate**: uma pequena janela com o mesmo bloco que o painel mostraria para aquele objeto. Os faceplates são a forma usual de operar a partir de uma tela no estilo P&ID, e o painel fica para a visão geral.




![Um faceplate de controlador aberto a partir do seu balão de instrumento em uma tela do operador.](images/screens_ots/05_02_faceplate.png)

*Um faceplate de controlador aberto a partir do seu balão de instrumento em uma tela do operador.*



#### Telas do operador

O painel é gerado; as **Telas do Operador** (*Operator Screens*) são desenhadas. Elas são páginas no estilo P&ID, com símbolos de equipamentos, tubulações que mudam de cor com a corrente, balões de instrumentos desenhados segundo a ISA-5.1 , valores ao vivo, botões, tendências e bandeiras que saltam de uma tela para outra. Abra o **Editor das Telas do Operador** (*Operator Screens Designer*) a partir do menu OTS (*Operator Training*).




![O Editor das Telas do Operador (<em>Operator Screens Designer</em>) com um widget de tendência selecionado.](images/screens_ots/06_01_designer.png)

*O Editor das Telas do Operador (<em>Operator Screens Designer</em>) com um widget de tendência selecionado.*



O editor tem uma lista de telas (uma delas marcada como Início (*Home*)), uma paleta de widgets, uma lista dos objetos do fluxograma, a área de desenho (arraste para mover, use as alças para redimensionar, a roda para aplicar zoom e o botão do meio para deslocar) e uma grade de propriedades para o widget selecionado. **Importar layout do fluxograma** (*Import layout from flowsheet*) constrói uma primeira tela a partir do que está no desenho: um símbolo de equipamento para cada operação unitária na sua posição no fluxograma, e uma tubulação para cada corrente de matéria, já ligada à corrente e colorida pela fase. A partir daí, exclua o que o operador não precisa e adicione o que uma sala de controle mostra. **Salvar telas** (*Save screens*) armazena as telas no arquivo do fluxograma.

|  |  |
|:---|:---|
| **Widget** | **O que mostra ou faz** |
| Equipment symbol | O desenho do objeto no fluxograma, com até três valores ao vivo abaixo dele; se você clicar nele na vista do operador, o DWSIM abrirá o seu faceplate. |
| Value box | Uma propriedade de um objeto, com unidades. |
| Text label, box | Texto estático; um retângulo para agrupar elementos. |
| Pipe | Uma polilinha com ponta de seta. Quando ela está ligada a uma corrente de matéria, é colorida pela fase, temperatura, pressão, fração de vapor ou vazão mássica, com as mesmas escalas que o fluxograma usa; uma corrente sem vazão é desenhada esmaecida, de modo que uma válvula fechada aparece como uma linha morta. Há estilos de linha para linhas de processo, sinais elétricos (tracejados), sinais pneumáticos e ligações de software, como em um P&ID. |
| Navigation flag | Um botão em forma de etiqueta que abre outra tela. |
| Button | Uma ação sobre um objeto: abrir o faceplate, dar partida ou parar uma bomba, abrir ou fechar uma válvula, ou definir uma propriedade com um valor. |
| Bar indicator | Uma barra vertical entre um mínimo e um máximo para uma propriedade. |
| ISA instrument bubble | Um círculo (instrumento de campo), um círculo dentro de um quadrado (display compartilhado), um hexágono (computador) ou um losango dentro de um quadrado (CLP), com a marca de localização e o texto da tag; quando ligado a um medidor ou a um transmissor, ele mostra o valor ao vivo e o nível de alarme. Os balões também podem ficar sem ligação, como um desenho, para que a tela possa mostrar a instrumentação da forma como os documentos da planta a mostram. |
| Tendência (*Trend*) | Um registrador gráfico de até quatro penas ao longo de uma janela de tempo. |

**Abrir vista do operador** (*Open operator view*) no editor, ou **Telas do Operador** no menu, abre o lado do treinando: a tela inicial com os botões Início e Voltar (*Back*), um seletor de telas, o relógio, a linha de alarmes e botões para o painel de faceplates e para o status dos intertravamentos. Se você clicar em um símbolo, o DWSIM abrirá o seu faceplate; se você clicar em uma bandeira, a tela muda; se você clicar em um botão, o DWSIM executará a sua ação e a registrará no diário com o texto do botão.




![Uma tela de visão geral na vista do operador, com balões de instrumentos, linhas de sinal e uma tendência.](images/screens_ots/06_02_operator_view.png)

*Uma tela de visão geral na vista do operador, com balões de instrumentos, linhas de sinal e uma tendência.*



#### Alarmes

Os alarmes são a forma como a planta fala com o operador. No OTS, eles vêm dos limites de alarme dos medidores e dos transmissores (LL, L, H e HH, cada um com a sua própria caixa de ativação no editor do objeto), são anunciados no painel e nas telas, e ficam em um **resumo de alarmes** com a disciplina de reconhecimento de uma sala de controle, no espírito da ISA-18.2 e da EEMUA 191 .

O medidor calcula os seus indicadores a cada passo; a sessão observa os indicadores e transforma cada mudança em um registro de alarme e em uma linha do diário, por exemplo *PIT-001 H alarm ACTIVE (value 752.3 kPa)* e depois *PIT-001 H alarm cleared*. HH e LL têm prioridade alta (High), e H e L têm prioridade baixa (Low). Um alarme sai do resumo somente quando ele voltou ao normal e também foi reconhecido. Se um alarme voltar ao normal antes que alguém o reconheça, ele continua listado como *normal, unacked*, de modo que uma excursão passageira continua visível quando o treinando volta.

A faixa no painel do operador e a linha de alarmes nas telas mostram o alarme não reconhecido mais recente e piscam em vermelho até que tudo seja reconhecido. **Reconhecer** (*Acknowledge*) no painel reconhece tudo de uma vez. **Resumo...** (*Summary...*) abre o resumo de alarmes, com a hora de disparo, a tag, o nível, a prioridade, o valor no disparo, o estado, a hora de normalização e a hora de reconhecimento; **Reconhecer selecionados** (*Acknowledge selected*) e **Reconhecer todos** (*Acknowledge all*) fazem o que o nome diz. Cada reconhecimento é uma ação do operador no diário.




![O resumo de alarmes com H e HH ativos em dois instrumentos.](images/screens_ots/07_01_alarm_summary.png)

*O resumo de alarmes com H e HH ativos em dois instrumentos.*



#### Intertravamentos

Um sistema instrumentado de segurança desarma a planta quando o operador e os controladores não conseguiram mantê-la dentro dos limites . O OTS tem um mecanismo de intertravamentos: lógica de trip com condições, um atraso, retenção (latching), ações que se sobrepõem a tudo enquanto o trip dura, bypass, rearme e registro da primeira causa (first-out). **Intertravamentos...** (*Interlocks...*) na Estação do Instrutor (*Instructor Station*) abre o editor; o mesmo botão no painel do operador e nas telas abre o editor no modo do operador (somente status, sem rearme forçado).




![Um intertravamento na aba Configuração (<em>Configuration</em>): uma condição, duas ações.](images/screens_ots/08_01_interlocks_config.png)

*Um intertravamento na aba Configuração (<em>Configuration</em>): uma condição, duas ações.*



Cada intertravamento tem um nome, um indicador de ativação, um indicador de retenção (um trip com retenção continua disparado até ser rearmado; um trip sem retenção é normalizado quando as suas condições são normalizadas), uma regra All/Any sobre as suas condições e um atraso: as condições precisam se manter por esse número de segundos simulados antes do trip. As condições são de três tipos: **Comparar** (*Compare*) (uma propriedade de uma tag comparada com um valor), **Alarm active** (um nível de um medidor) e **Interlock tripped** (outro intertravamento, para trips em cascata). As ações são **CloseValve** e **OpenValve** (a válvula é levada a 0 % ou 100 % e a sua haste é travada, de modo que os controladores e o operador não conseguem movê-la), **StopPump** (a velocidade-alvo é mantida em zero), **ControllerToManual** (com uma saída dada) e **SetProperty** (uma propriedade escrita a cada passo). As ações são reaplicadas no início de cada passo, depois dos controladores e do operador, de modo que nada as desfaz até que o trip seja liberado.

A aba **Status** lista cada intertravamento com o seu estado (normal; condições atendidas, em temporização; TRIPPED; em bypass), a hora do trip, a condição de **primeira causa** (*first-out*) (a que completou o trip, com o seu valor) e as ações. **Redefinir** (*Reset*) libera um trip com retenção e é recusado enquanto as condições ainda se mantêm, e a recusa é registrada no diário junto com a primeira causa. **Forçar rearme** (*Force reset*) libera o trip mesmo assim e só é oferecido ao instrutor. **Bypass** mantém a lógica avaliando e registrando no diário o que ela teria feito, sem atuar, para cenários de manutenção. **Disparar agora** (*Trip now*) dispara o trip manualmente, para testes.

#### Tendências

A sessão registra cada pena que algum widget de tendência em alguma tela solicita, uma amostra por passo, a partir do momento em que a sessão começa (as últimas 7200 amostras por pena: dez horas com um passo de 5 s). Uma tela aberta mais tarde mostra o histórico já registrado. Um widget de tendência desenha até quatro penas, cada uma escalada para a sua própria faixa, de modo que uma pressão em kPa e um nível em metros compartilham um gráfico sem que um achate o outro; a largura do eixo do tempo é uma propriedade do widget, e o gráfico é preenchido a partir da esquerda e depois rola. As tendências são a melhor ferramenta que o treinando tem para perceber uma malfunção lenta (uma falha de válvula em rampa, um sensor que deriva) antes do alarme. Coloque uma tendência na tela inicial.




![Uma tendência com a pressão e o nível do separador ao longo de quinze minutos.](images/screens_ots/09_01_trend.png)

*Uma tendência com a pressão e o nível do separador ao longo de quinze minutos.*



#### O servidor OPC UA

A sessão pode se publicar como um servidor OPC UA . Use-o para acionar uma IHM de terceiros, para registrar o exercício em um historiador, para conectar um emulador de CLP que executa a lógica real de intertravamento, ou simplesmente para observar a planta a partir de um cliente como o UaExpert. **OPC UA...** na Estação do Instrutor (*Instructor Station*) abre a janela: escolha uma porta (4840 é o padrão do OPC UA), as políticas de segurança a oferecer (sem segurança, ou assinatura e criptografia com Basic256Sha256, ou ambas) e pressione **Iniciar servidor** (*Start server*). Na primeira vez em que o servidor é iniciado, ele cria um certificado autoassinado na pasta DWSIM dos dados locais de aplicativos; nas vezes seguintes, ele reutiliza esse certificado. A janela mostra o endpoint, o número de tags e as sessões de cliente conectadas. O servidor continua em execução quando a janela é fechada e para junto com o DWSIM.




![A janela do servidor OPC UA com uma sessão de cliente.](images/screens_ots/09_02_opc_server.png)

*A janela do servidor OPC UA com uma sessão de cliente.*



O espaço de endereços, em *Objects / DWSIM OTS*, tem três pastas. **Session** publica o tempo simulado, o estado, o passo, o fator de velocidade (gravável), as contagens de alarmes ativos e não reconhecidos, um nó para reconhecer todos, os intertravamentos disparados e a pontuação do exercício. **Interlocks** tem uma pasta por intertravamento, com os nós tripped, bypassed (gravável), reset e first-out. **Plant** tem uma pasta por tag: PV, SP, OUT, manual e active para um controlador (SP, OUT, manual e active graváveis), o valor e os quatro indicadores de alarme para um medidor ou transmissor, a abertura e o indicador de travamento para uma válvula (abertura gravável quando nenhum controlador a aciona), o estado de um interruptor, a velocidade e a velocidade-alvo de uma bomba, a carga térmica de um aquecedor ou resfriador, e a pressão, o nível e a temperatura de um vaso. Os valores estão nas unidades de exibição do fluxograma e são atualizados duas vezes por segundo. Cada escrita é enfileirada como uma ação do operador, aplicada no passo seguinte e registrada no diário como *OPC UA write*, de modo que os objetivos e o relatório enxergam os clientes OPC da mesma forma que enxergam o treinando.

#### Instrutor e operador em PCs separados

Em um único PC, o instrutor e o treinando compartilham a tela e o mouse. Uma bancada de treinamento os separa: o DWSIM do instrutor executa a planta, e uma ou mais **estações do operador**, cada uma com o seu próprio DWSIM em qualquer PC da rede, espelham a sessão e enviam de volta as ações do treinando. Não é preciso mais nada: nenhum banco de dados compartilhado, nenhum direito de administrador, apenas uma porta TCP aberta da estação para o PC do instrutor (4850 por padrão). Os dois DWSIMs precisam da assinatura de nível 3.

**Estações...** (*Stations...*) na Estação do Instrutor (*Instructor Station*) abre a janela do servidor: escolha a porta, pressione **Iniciar** (*Start*), e a janela lista os endereços aos quais as estações podem se conectar e, à medida que elas chegam, cada estação com o seu nome, endereço, quadros enviados e comandos recebidos. **Iniciar uma estação do operador neste PC** (*Launch an operator station on this PC*) inicia um segundo DWSIM com o mesmo arquivo, instruído a se conectar de volta automaticamente: isso é útil para um segundo monitor, ou para testar a configuração antes que o segundo PC chegue.




![A janela Estações (<em>Stations</em>) com uma estação conectada.](images/screens_ots/10_01_stations.png)

*A janela Estações (<em>Stations</em>) com uma estação conectada.*



No PC do treinando, abra o mesmo arquivo de fluxograma (de uma pasta compartilhada ou como uma cópia; os objetos precisam ser os mesmos, e as telas e os intertravamentos vêm do instrutor), escolha **Estação do Operador (Remota)** (*Operator Station (Remote)*) no menu OTS (*Operator Training*), informe o endereço do PC do instrutor, a porta e um nome de estação, e pressione **Conectar** (*Connect*). O painel do operador se abre, e também as telas, se o arquivo tiver alguma. A janela permanece como um monitor da ligação, com os quadros recebidos e a idade do último quadro.




![O lado da estação na ligação.](images/screens_ots/10_02_station.png)

*O lado da estação na ligação.*



Uma estação mantém uma cópia local da planta sincronizada com o instrutor: cada quadro leva todo o estado do processo, comprimido, e a estação o carrega nos seus próprios objetos, de modo que o seu painel, as telas, os faceplates, o resumo de alarmes, o status dos intertravamentos e as tendências funcionam exatamente como no PC do instrutor. Tudo o que o treinando faz volta como um comando, é aplicado pela sessão do instrutor e é registrado no diário com o nome da estação. Iniciar, Congelar e Parar, as malfunções, os cenários, os instantâneos, o editor de telas, a configuração dos intertravamentos e o rearme forçado ficam com o instrutor. Os quadros são limitados para que a serialização da planta custe ao instrutor no máximo um quinto do tempo do passo; uma estação mostra a planta com um atraso de um quadro, e os comandos são aplicados no passo seguinte do instrutor.

#### O solucionador de rede pressão-vazão

O modo dinâmico do DWSIM decide as vazões válvula por válvula. Isso funciona enquanto cada válvula fica entre duas coisas que conhecem a sua pressão. Onde duas válvulas se encontram sem nada entre elas, ou onde válvulas alimentam um misturador ou drenam um divisor, a pressão intermediária não tem dono: cada válvula calcula a sua vazão a partir de uma suposição diferente, e a massa não é conservada entre elas. Fisicamente, a pressão intermediária é aquela que iguala as vazões, o que é um pequeno problema algébrico: uma pressão desconhecida por junção, um balanço de massa por junção. É a mesma ideia da formulação nodal usada em redes de tubulações , aplicada a um punhado de correntes.

Antes de cada passo, depois que as malfunções e os intertravamentos definiram as aberturas das válvulas, o OTS encontra as junções (as correntes em torno de cada misturador e divisor, e cada corrente entre duas válvulas Kv, agrupadas em conjuntos que compartilham uma pressão; uma junção que toca um holdup ou uma fronteira com pressão especificada assume essa pressão), escreve o balanço de massa de cada junção desconhecida com as equações de vazão das próprias válvulas e resolve as pressões por iterações de Newton, com uma varredura por bisseção como alternativa. As pressões dos holdups nas extremidades fixas são extrapoladas a partir do passo anterior, e as correntes das junções passam por um novo flash na pressão resolvida, com a resolução repetida uma vez, porque a vazão de uma válvula depende da divisão de fases na sua entrada. As pressões são então escritas nas correntes das junções e o passo é executado como de costume.

A caixa de seleção **Rede P-F** (*P-F network*) na Estação do Instrutor (*Instructor Station*) liga (o padrão) ou desliga o solucionador. A linha de status mostra o número de junções, as iterações e o tempo da última resolução, e *NOT CONVERGED* se ela falhou; no Iniciar, o diário lista o que foi encontrado e quais junções não puderam ser resolvidas (porque não recebem alimentação através de uma válvula, ou porque têm duas âncoras), e essas junções ficam como especificadas. Somente as válvulas em um modo Kv são elementos de vazão; as tubulações, as placas de orifício e as válvulas de alívio mantêm os seus próprios modelos dinâmicos e são tratadas como definidoras de pressão. Não há fluxo reverso, e uma junção alimentada diretamente por um holdup sem válvula não tem equação para essa vazão, então coloque uma válvula em cada saída de holdup. Em uma planta em que cada válvula fica entre um holdup e um coletor, não há junções e o solucionador não faz nada.




![Uma junção resolvida a cada passo, informada na linha de status e no diário.](images/screens_ots/11_01_network_status.png)

*Uma junção resolvida a cada passo, informada na linha de status e no diário.*



#### O operador de campo

Uma sala de controle trabalha com pessoas no campo. Quando uma válvula trava, alguém vai até lá, abre o bypass manualmente e lê o manômetro local. O OTS treina as duas pessoas ao mesmo tempo: o operador de painel trabalha no Painel do Operador (*Operator Panel*), e um operador de campo percorre a planta na janela do DWSIM 3D, gira válvulas manuais, lê mostradores analógicos e conversa com o painel por um rádio de texto. O computador do operador de campo executa somente a janela do DWSIM 3D, que se conecta ao DWSIM do painel pela rede com uma porta e uma senha. Tudo o que o operador de campo faz vai para a sessão do DWSIM do painel, e o diário registra cada ação com o nome do operador de campo.

**Início da estação de campo:** no computador do painel, abra a janela do DWSIM 3D (CAD \> Designer/Visualizador 3D (*CAD Tools \> 3D Designer/Viewer*)). Em Estação de campo (*Field station*), no painel Configurações (*Settings*), mantenha a porta 4851 ou digite uma porta livre, mantenha a senha sugerida ou digite a sua própria, e pressione Iniciar (*Start*). A linha abaixo do botão mostra os endereços do computador. No computador do operador de campo, execute `DWSIM3D.exe -- --field` a partir da pasta `viewer3d` da instalação do DWSIM, e digite o endereço, a porta, o seu nome e a senha no painel. A linha de comando também pode se conectar diretamente, como em `DWSIM3D.exe -- --connect=192.168.0.10:4851 --password=valve-42 --station-name=Ana`. A janela baixa uma única vez a cena, o modelo da planta e os objetos 3D do local e os guarda, para que a conexão seguinte seja rápida. A estação de campo não mostra o menu Equipamentos (*Equipment*) e mantém o layout travado, porque construir a planta é tarefa do painel. A própria janela 3D do painel tem o mesmo modo de caminhada, e ali a tecla F2 entra nele e sai dele.

**O relógio:** enquanto um operador de campo está conectado, o relógio da sessão anda em tempo real, qualquer que seja a velocidade pedida pelo cenário. Caminhar até uma válvula leva o tempo que leva, e o diário registra quando o operador de campo chega e quando sai. Enquanto um operador de campo está conectado, o painel não pode mais definir o bypass de uma válvula de controle a partir do seu faceplate, então o painel o pede pelo rádio.




![O operador de campo sai da sala de controle com o equipamento de proteção.](images/screens_ots/field_walk.png)

*O operador de campo sai da sala de controle com o equipamento de proteção.*



**Equipamento de proteção:** na primeira vez em que o operador de campo sai da sala de controle, o kit se abre na porta, com o capacete, os óculos de segurança e o colete de alta visibilidade marcados. O operador de campo adiciona luvas, um detector de gás H2S ou protetor auricular quando a tarefa pede, e a tecla P abre o kit de novo, mas somente perto da porta. Duas coisas contam como faltas de segurança, que o diário registra na categoria Segurança (*Safety*). Se o operador de campo entrar em uma área de EPI (uma área de H2S ou uma área de ruído desenhada no chão com uma placa) sem o que ela exige, a sessão registra uma falta. Se o operador de campo esbarrar em um equipamento mais quente que 60 °C sem luvas, a sessão também registra uma falta; o DWSIM usa a temperatura da corrente mais quente do equipamento. A janela avisa o operador de campo nos dois casos.




![O equipamento de proteção na porta da sala de controle.](images/screens_ots/field_kit.png)

*O equipamento de proteção na porta da sala de controle.*



**Válvulas:** o operador de campo gira as válvulas manuais do fluxograma (válvulas que um controlador não move), o bypass ao lado de cada válvula de controle e as válvulas que existem somente no campo. Perto de uma válvula, a tecla E pega o seu volante vermelho; W abre e S fecha a válvula, a uma velocidade definida pelo seu tamanho, já que um curso completo leva 6 s mais 0.12 s por milímetro. A abertura vai para o DWSIM quando as mãos param, e a cada 3 s enquanto elas continuam girando, de modo que o diário recebe uma linha por movimento.




![Giro de uma válvula manual: o rótulo acima do volante mostra a abertura.](images/screens_ots/field_valve.png)

*Giro de uma válvula manual: o rótulo acima do volante mostra a abertura.*



**Mostradores e o registro de ronda:** cada indicador local do fluxograma, e cada medidor que existe somente no campo, tem um mostrador analógico com a sua escala e unidades, e o ponteiro treme um pouco com o processo. Perto de um mostrador, a tecla E aproxima a câmera e abre uma caixa para o valor. O valor vai para o registro de ronda e para o DWSIM, e o diário o registra ao lado do que o mostrador indicava.




![Um mostrador, a caixa de leitura e o registro de ronda.](images/screens_ots/field_dial.png)

*Um mostrador, a caixa de leitura e o registro de ronda.*



**O rádio:** no campo, a tecla T abre o rádio, com frases prontas e uma caixa para uma mensagem própria; as mensagens do painel aparecem no canto inferior direito e piscam quando chegam. No painel, Rádio... (*Radio...*) na faixa do Painel do Operador (*Operator Panel*) abre a janela do rádio, e a Estação do Instrutor (*Instructor Station*) tem a mesma janela, cujas mensagens saem como Instrutor. Cada mensagem vai para o diário na categoria Rádio.




![A janela do rádio do painel.](images/screens_ots/field_radio_board.png)

*A janela do rádio do painel.*



**Itens de campo:** Itens de campo... (*Field items...*) na Estação do Instrutor (*Instructor Station*) abre o editor do que existe somente no campo. Uma válvula de campo fica ao lado de um objeto (ou em um local) e move uma propriedade de um objeto entre o seu valor fechado e o totalmente aberto, em linha reta com a abertura. Um indicador de campo lê uma propriedade de um objeto nas suas unidades, em uma escala com o seu número de divisões. Uma área de EPI tem um tipo (h2s, noise ou other), envolve um objeto ou um local com o seu raio, e exige uma lista de equipamentos (h2s, ears, gloves). Os itens são salvos com o fluxograma e aparecem entre os alvos dos objetivos.




![O editor de itens de campo: válvulas, indicadores e áreas de EPI que existem somente no campo.](images/screens_ots/field_items.png)

*O editor de itens de campo: válvulas, indicadores e áreas de EPI que existem somente no campo.*



**Objetivos de campo:** quatro tipos de objetivos avaliam o operador de campo. FieldAction pede uma válvula girada até uma abertura entre Mín e Máx antes do prazo. FieldReading pede a leitura de um mostrador dentro da tolerância em Valor, ou dentro de meia divisão da sua escala quando Valor é zero, e cada leitura errada custa a penalidade. FieldArrive pede que o operador de campo chegue a menos de Valor metros de um objeto ou de um item de campo (3 m quando Valor é zero). FieldSafety custa a penalidade a cada falta de segurança e é reprovado na primeira falta quando a penalidade é zero. O relatório mostra separadamente a pontuação do operador de painel e a do operador de campo.

**O exemplo:** o cenário 8 da planta de separação em dois estágios treina as duas estações. A LV-100 trava em 01:00 e a alimentação sobe em 01:30. O painel passa a LIC-100 para manual e chama o campo, e o operador de campo caminha até a LV-100, abre o bypass, lê o manômetro local PI-150 e fica fora da área de ruído da PV-100, porque está sem protetor auricular. O site Tutorials descreve o exercício completo, com o diário de uma execução.

#### A sala de controle no DWSIM 3D

Enquanto uma sessão de treinamento está em andamento, as mesas da sala de controle do DWSIM 3D se tornam estações de operação. A seção sobre o DWSIM 3D descreve a sala em si (suas mesas, suas áreas e seu arranjo). Aqui, os monitores mostram as telas da sessão, as mesas têm seu sinalizador de alarme e seus botões, e os treinandos em outros computadores podem se sentar nas mesas como consoles.

**Os monitores:** uma mesa de quatro monitores mostra a tela de operação da sua área (a tela cujos widgets citam a maioria das unidades da mesa), a tela inicial do Painel do Operador (*Operator Panel*), o resumo de alarmes da sua área e o desenho da área. Um clique em um widget navega ou abre a sua faceplate ao lado do monitor, com seus campos, botões e lâmpadas. Todo comando vai para o diário com o nome da mesa, como na placa (`Console 1` ou a sua unidade), e o diário marca um comando dado a um objeto fora da área da mesa.




![Uma mesa durante uma sessão: as telas de operação, o resumo de alarmes da área, o sinalizador e o rádio.](images/screens_ots/room_desk.jpg)

*Uma mesa durante uma sessão: as telas de operação, o resumo de alarmes da área, o sinalizador e o rádio.*






![Uma faceplate aberta a partir de um monitor, vista de perto.](images/screens_ots/room_faceplate.png)

*Uma faceplate aberta a partir de um monitor, vista de perto.*



**Alarmes e botões:** cada alarme pertence à área do objeto que o seu medidor lê. O sinalizador de uma mesa pisca em vermelho para um alarme alto da sua área que não foi reconhecido, pisca em âmbar para um alarme baixo, e fica em âmbar fixo enquanto houver alarmes reconhecidos ainda ativos, e a buzina soa na sala enquanto um alarme estiver esperando. O botão amarelo da mesa reconhece os alarmes da sua área. O botão vermelho sob a sua tampa transparente exige dois cliques, pois o primeiro levanta a tampa, e ele dispara os intertravamentos que têm a opção O botão de emergência da sala de controle o dispara marcada na janela Intertravamentos.

**Áreas e pontuações:** a coluna Mesa dos objetivos na Estação do Instrutor (*Instructor Station*) informa a mesa a que um objetivo se refere, como a sua placa a mostra. O relatório do exercício dá a pontuação de cada mesa ao lado do total.

**Consoles:** os treinandos em outros computadores se sentam nas mesas como consoles. No computador do instrutor, inicie os consoles em Consoles, no painel Configurações da janela 3D (porta 4853, uma senha e TLS quando desejado). Cada treinando inicia a janela com `DWSIM3D.exe -- --console` e digita o endereço, a porta, o nome e a senha, ou então se conecta pela linha de comando, como em `DWSIM3D.exe -- --console --connect=192.168.0.10:4853 --password=room-12 --station-name=Ana --desk=3`. Um console ocupa a mesa que pediu ou a primeira mesa livre, e dois consoles nunca dividem uma mesa. Ele opera apenas os monitores, as faceplates e os botões da sua própria mesa, e o diário o identifica como a mesa com o nome do treinando, como em `Console 3 (Ana)`. Todas as janelas mostram os treinandos nas suas mesas com os seus nomes sobre as cabeças, e Remover, ao lado de cada nome na linha Consoles, remove um console. Quando várias janelas veem a mesma tela no mesmo tamanho, o DWSIM a desenha uma só vez.




![As linhas Estação de campo, Telas e Consoles do painel Configurações, com dois consoles conectados.](images/screens_ots/room_stations.png)

*As linhas Estação de campo, Telas e Consoles do painel Configurações, com dois consoles conectados.*



**O campo e o rádio:** quando uma estação de campo está conectada, o operador de campo caminha na planta de todas as outras janelas, com o nome sobre a cabeça, de modo que as janelas e as câmeras de segurança mostram onde o operador está. O painel Rádio de uma mesa guarda as mensagens entre a sala de controle e o campo. A tecla T, uma mensagem digitada ou uma frase pronta fala com o campo, e o diário guarda a mensagem com o nome da mesa, como faz o rádio da sala de controle. Quando o campo chama, a câmera mais próxima do operador de campo se vira para ele por um minuto, na primeira tela da parede.




![O operador de campo visto na planta a partir da janela do instrutor.](images/screens_ots/room_field.jpg)

*O operador de campo visto na planta a partir da janela do instrutor.*



#### Condução de um curso de treinamento

Tudo o que foi descrito acima é equipamento. Um curso é uma sequência de sessões de 45 a 60 minutos cada: cerca de dez minutos de briefing, vinte e cinco de exercício a duas a cinco vezes o tempo real e quinze de debriefing sobre o diário e o relatório. Comece com uma ou duas sessões sem nenhuma falha, para que o treinando aprenda como é o normal: um treinando que não viu a planta se comportar normalmente não consegue reconhecer quando ela se comporta de forma anormal. Depois, use uma falha por sessão, em ordem de dificuldade (uma válvula que trava, um instrumento que mente, uma perturbação na alimentação, um trip), e, por fim, uma avaliação sem aviso prévio e com pontuação.

Antes que o treinando chegue, abra o arquivo e a Estação do Instrutor (*Instructor Station*), carregue o cenário, inicie o servidor de estações e conecte a estação do treinando. No briefing, diga ao treinando o que é a planta, como é o normal, quais são os limites de alarme e o que o trip faz; não conte qual é a falha. Durante o exercício, fale pouco e acompanhe a aba Exercício e o diário; congele para perguntar o que ele está vendo, retroceda para desfazer um erro que valha a pena discutir e adicione falhas manualmente se ele estiver adiantado em relação ao plano. No debriefing, encerre o exercício e pontue-o, abra o relatório e percorra a linha do tempo junto com o treinando: cada alarme, cada ação e o tempo entre eles. Os tempos simulados do diário transformam *você teve noventa segundos entre o alarme H e o alarme HH* em um fato medido.

Quando você projetar exercícios para a sua própria planta: modele primeiro e execute o modelo por uma hora de tempo simulado sem falhas; instrumente-o com um medidor para cada variável que o operador observa e com transmissores nas variáveis que falham na vida real; construa uma tela de visão geral e uma tela de detalhe por unidade, cada uma com uma tendência; transcreva a matriz de causa e efeito da planta em intertravamentos e teste cada um com Disparar agora; escreva um cenário por falha, pontuando tanto o resultado (Avoid, KeepInRange) quanto o procedimento (OperatorAction); e jogue cada cenário você mesmo em uma estação antes que um treinando o veja. Uma falha que desarma a planta antes que o treinando possa reagir não ensina nada.

