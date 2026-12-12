# Modelagem de processos (fluxogramas)

#### Inserção de objetos no fluxograma

Um objeto pode ser adicionado ao fluxograma de três maneiras:

- Arraste o ícone dele da paleta **Objetos** (*Objects*) para o diagrama.

- Clique duas vezes no ícone dele na paleta, o que coloca o objeto no centro da vista atual.

- Clique com o botão direito em uma área vazia do diagrama e escolha o objeto em **Adicionar Novo Objeto** (*Add New Object*).

As correntes de matéria e de energia, as tabelas de propriedades, os gráficos e os blocos de texto também estão no menu **Inserir** (*Insert*), que os coloca no centro da vista. A paleta agrupa os objetos por categoria; a categoria é escolhida no topo do painel.

Os elementos de uma simulação (objetos) que podem ser adicionados ao fluxograma são:

- **Corrente de Matéria (*Material Stream*):** usada para representar a matéria que entra e sai dos limites da simulação e passa pelas operações unitárias. O usuário deve definir as suas condições e a sua composição para que o DWSIM calcule as suas propriedades;

- **Corrente de Energia (*Energy Stream*):** usada para representar a energia que entra e sai dos limites da simulação e passa pelas operações unitárias;

- **Misturador (*Mixer*):** usado para misturar até três correntes de matéria em uma só, executando todos os balanços de massa e energia;

- **Divisor (*Splitter*):** operação unitária de balanço de massa - divide uma corrente de matéria em duas ou três outras correntes;

- **Válvula (*Valve*):** funciona como uma queda de pressão fixa para o processo, e as propriedades da corrente de matéria de saída são calculadas a partir do princípio de que a expansão é um processo isentálpico;

- **Tubo (*Pipe*):** simula um processo de escoamento de fluido (monofásico ou bifásico). A implementação de tubulação do DWSIM oferece ao usuário várias opções de configuração, incluindo a transferência de calor para o ambiente ou até para o solo, no caso de tubulações enterradas. Há duas correlações disponíveis para o cálculo da perda de carga: Beggs e Brill e Lockhart e Martinelli. Ambas se reduzem à equação de Darcy no caso de escoamento monofásico;

- **Bomba (*Pump*):** usada para fornecer energia a uma corrente líquida na forma de pressão. O processo é isentálpico, e as não idealidades são consideradas de acordo com a eficiência da bomba, que é definida pelo usuário;

- **Vaso Separador (*Separator Vessel*):** usado para separar as fases vapor e líquida de uma corrente em duas outras correntes distintas;

- **Compressor:** usado para fornecer energia a uma corrente de vapor na forma de pressão. O processo ideal é isentrópico (entropia constante), e as não idealidades são consideradas de acordo com a eficiência do compressor, que é definida pelo usuário;

- **Expansor (*Expander*):** o expansor é usado para extrair energia de uma corrente de vapor de alta pressão. O processo ideal é isentrópico (entropia constante), e as não idealidades são consideradas de acordo com a eficiência do expansor, que é definida pelo usuário;

- **Aquecedor (*Heater*):** simula um processo de aquecimento de uma corrente;

- **Resfriador (*Cooler*):** simula um processo de resfriamento de uma corrente;

- **Reator de Conversão (*Conversion Reactor*):** simula um reator em que ocorrem reações de conversão;

- **Reator de Equilíbrio (*Equilibrium Reactor*):** simula um reator em que ocorrem reações de equilíbrio;

- **PFR:** simula um reator de escoamento pistonado (Plug Flow Reactor, PFR);

- **CSTR:** simula um reator contínuo de tanque agitado (Continuous-Stirred Tank Reactor, CSTR);

- **Coluna Shortcut (*Shortcut Column*):** simula uma coluna de destilação simples, com resultados aproximados obtidos por cálculos shortcut;

- **Coluna de Destilação (*Distillation Column*):** simula uma coluna de destilação com modelos termodinâmicos rigorosos;

- **Coluna de Absorção (*Absorption Column*):** simula uma coluna de absorção com modelos termodinâmicos rigorosos;

- **Trocador de Calor (*Heat Exchanger*):** simula um trocador de calor em contracorrente com modelos termodinâmicos rigorosos.

- **Separador de Componentes (*Component Separator*):** modelo que simula um processo genérico de separação de componentes.

- **Separador de Sólidos (*Solids Separator*):** modelo que simula um processo genérico de separação de componentes sólidos.

Além disso, as seguintes operações lógicas estão disponíveis no DWSIM:

- **Ajuste (*Adjust*):** usado para tornar uma variável igual a um valor definido pelo usuário, alterando o valor de outra variável (independente);

- **Reciclo (*Recycle*):** usado para misturar material de jusante com material de montante em um fluxograma.

#### Conexão e desconexão de objetos

As correntes de matéria e de energia representam a massa e a energia que fluem entre as operações unitárias. Há duas maneiras de conectá-las:

- Selecione o objeto e use as caixas de combinação da aba **Conexões** (*Connections*) do painel Editor. Há uma caixa de combinação para cada porta de entrada e de saída, que lista as correntes que podem ser conectadas a ela; se você escolher a entrada em branco, a porta é desconectada.

- Clique em **Conectar Objetos** (*Connect Objects*) na barra de ferramentas e depois clique no objeto de origem e no objeto de destino, nessa ordem. O modo continua ativo até que o botão seja clicado de novo ou que Esc seja pressionado.

Se você mantiver Shift pressionado enquanto clica duas vezes em um objeto, a aba Conexões dele abre diretamente. **Desconectar Tudo** (*Disconnect All*), no menu Editar e no menu de contexto do fluxograma, remove de uma só vez todas as conexões do objeto selecionado.




![A aba Conexões (<em>Connections</em>) do painel Editor.](images/screens102/Captura de tela 2026-08-21 101928.png)

*A aba Conexões (<em>Connections</em>) do painel Editor.*



#### Gerenciamento dos dados do processo

##### Entrada dos dados de processo

Os dados de processo de um objeto - temperatura, pressão, vazão, composição e qualquer outro parâmetro - são informados no painel **Editor**, encaixado à esquerda da janela. Quando você clica em um objeto no diagrama, o editor dele aparece; o mesmo acontece quando você clica duas vezes no objeto ou escolhe **Editar/Visualizar** (*Edit/View*) no menu de contexto do objeto. As correntes e as operações unitárias abrem um editor organizado como o da Interface Clássica (*Classic UI*): uma operação unitária mostra as suas conexões, os parâmetros de cálculo e os resultados como seções de uma página, e um editor de corrente tem as abas Dados de Entrada (*Input Data*), Resultados (*Results*), Anotações (*Annotations*), Tabelas Flutuantes (*Floating Tables*) e Utilitários (*Utilities*). Os outros objetos usam um editor genérico dividido em abas:

- **Conexões** (*Connections*) - as portas de entrada e de saída.

- **Propriedades** (*Properties*) - o modo de cálculo e os dados de entrada que ele exige, além do pacote de propriedades atribuído ao objeto.

- **Custom Properties** - as propriedades adicionadas por uma extensão anexada ao objeto.

- **Dinâmica** (*Dynamics*) - os parâmetros usados apenas no modo dinâmico.

- **Resultados** - os valores calculados, disponíveis depois que o objeto é resolvido.

- **Aparência** (*Appearance*) - o tamanho, a rotação, as cores e o rótulo do desenho no diagrama.

Apenas as abas que se aplicam ao objeto selecionado são mostradas. **Exibir \> Fechar Todos os Editores Abertos** (*View \> Close All Opened Editors*) limpa o painel.




![O painel Editor.](images/screens102/Captura de tela 2026-08-21 101949.png)

*O painel Editor.*



#### Execução de uma simulação

O DWSIM é um simulador de processos sequencial modular, ou seja, todos os cálculos são feitos módulo a módulo, de acordo com as conexões entre os objetos. O calculador verifica se um objeto tem todas as suas propriedades definidas e, em caso afirmativo, passa os dados para o objeto a jusante e o calcula, repetindo o processo em um laço até chegar a um objeto que não tem nenhuma das suas conexões de jusante ligada a algum objeto. Dessa forma, todo o fluxograma pode ser calculado quantas vezes forem necessárias sem que seja preciso "dizer" ao DWSIM qual objeto deve ser calculado. Na verdade, isso é feito indiretamente se o usuário definir todas as propriedades e fizer todas as conexões entre os objetos corretamente.

Para resolver o fluxograma, pressione F5, clique em **Resolver** (*Solve*) na barra de ferramentas ou use **Solver \> Resolver**. Enquanto o solver do DWSIM trabalha, as mensagens aparecem no painel Log. Essas mensagens informam ao usuário se o objeto foi calculado com sucesso ou se houve um erro no cálculo, e um objeto que falhou é marcado em vermelho no diagrama.

Há mais três comandos ao lado dele:

- **Abortar** (*Abort*) interrompe uma execução em andamento.

- **Forçar Cálculo** (*Force Solve*) recalcula todos os objetos, inclusive os que o solver considera atualizados.

- **Calculadora do Fluxograma Ativa** (*Flowsheet Calculator Active*) (F6) suspende o recálculo automático. Desligue-a enquanto faz uma série de alterações e, depois, ligue-a de novo e resolva o fluxograma uma vez.

Se o cálculo terminar sem erros, você pode passar à visualização dos resultados.




![O solver do fluxograma em ação.](images/screens58/cpui_solving.png)

*O solver do fluxograma em ação.*



#### Visualização dos resultados

Os resultados podem ser lidos em quatro lugares:

- O painel **Resultados** (*Results*): escolha um objeto na lista no topo e leia as propriedades calculadas dele, como uma grade de propriedade, valor e unidades ou como um relatório em texto.

- O painel **Correntes de Matéria** (*Material Streams*): todas as correntes de matéria lado a lado, uma coluna para cada uma, com uma linha por propriedade. As propriedades especificadas das correntes de alimentação também podem ser editadas aqui.

- A aba **Resultados** do painel Editor, para o objeto selecionado no momento.

- **Resultados \> Visualizador de Relatórios Markdown** (*Results \> Markdown Report Viewer*), que monta um relatório com os objetos e as propriedades que você escolher.

O próprio diagrama pode ser gravado como imagem PNG, desenho SVG ou arquivo PDF em **Arquivo \> Exportar Fluxograma** (*File \> Export Flowsheet*).




![O painel Resultados (<em>Results</em>).](images/screens58/cpui_results.png)

*O painel Resultados (<em>Results</em>).*






![A aba Resultados (<em>Results</em>) do painel Editor.](images/screens58/cpui_objresults.png)

*A aba Resultados (<em>Results</em>) do painel Editor.*



#### Estados do fluxograma

O grupo **Estados do Fluxograma** (*Flowsheet States*) da barra de ferramentas guarda instantâneos nomeados do fluxograma resolvido. **Armazenar Atual** (*Store Current*) salva a solução atual com um nome, **Restaurar Selecionado** (*Restore Selected*) a recupera, e **Remover Selecionados** (*Remove Selected*) a descarta. É uma forma rápida de comparar casos de operação sem manter vários arquivos.

#### Planilha

O painel **Planilha** (*Spreadsheet*) é uma planilha comum cujas células também podem ler do fluxograma e escrever nele. Seis funções fazem essa ligação:

- **GETOBJID** e **GETOBJNAME** - o identificador e o nome de um objeto.

- **GETNAME** - o nome do objeto com um determinado identificador.

- **GETPROPVAL** e **GETPROPUNITS** - o valor de uma propriedade de um objeto e a unidade em que ele está expresso.

- **SETPROPVAL** - escreve um valor em uma propriedade de um objeto.

Os valores lidos e escritos por essas funções são convertidos de e para o sistema de unidades da simulação, por isso uma planilha continua funcionando quando as unidades são alteradas.

A barra de ferramentas acima da planilha adiciona, renomeia e remove planilhas, recalcula-as, importa e exporta dados do e para o fluxograma, cria um gráfico a partir do intervalo selecionado, abre e salva a planilha como um arquivo separado e define o alinhamento, o número de casas decimais e a mesclagem de células. O conteúdo é salvo dentro do arquivo da simulação.

#### Scripts

Os scripts pertencem à simulação e são salvos com ela. Eles são escritos e executados em **Ferramentas \> Gerenciador de Scripts** (*Tools \> Script Manager*), em Python, C# ou Visual Basic, com realce de sintaxe, uma lista editável de trechos de código e um link para a documentação da API de scripts. Os scripts em Python rodam no interpretador IronPython que acompanha o DWSIM ou na instalação do CPython configurada na janela Preferências (*Preferences*).

Um script é executado com **Executar** (*Run*) ou com **Executar Assíncrono** (*Run Async*), que mantém a interface responsiva enquanto um script longo trabalha. Ele também pode ser associado a um evento do fluxograma - a caixa de seleção **Executar em evento** (*Run on event*) e os seletores de objeto e de evento ao lado dela - para que rode sozinho quando esse evento acontecer.

#### Análise do fluxograma

O menu **Análise** (*Flowsheet Analysis*) reúne os estudos que acionam o solver repetidamente:

- **Análise de Sensibilidade** (*Sensitivity Analysis*) - varia uma variável independente entre dois limites, em um número de pontos, resolve o fluxograma em cada um deles e registra as variáveis escolhidas para observação.

- **Otimizador Multivariável** (*Multivariate Optimizer*) - minimiza ou maximiza uma função objetivo ajustando um conjunto de variáveis de decisão dentro dos seus limites.

- **Resumo dos Balanços de Massa e Energia** (*Mass and Energy Balance Summary*) - o que entra e o que sai pela fronteira do fluxograma, e o desequilíbrio resultante.

- **Gráfico de Propriedades** (*Property Chart*) - um gráfico de uma propriedade em todos os objetos de um determinado tipo.

Os casos de sensibilidade e de otimização são armazenados no arquivo da simulação, por isso um estudo configurado uma vez continua lá na próxima vez que o arquivo for aberto.

#### Inspetor

O **Inspetor** (*Inspector*) registra o que aconteceu dentro de cada cálculo: qual rotina foi chamada, com quais argumentos, e os valores intermediários que ela produziu. Ele é ligado com o botão de lupa na barra de ferramentas e lido em **Ferramentas \> Relatórios do Inspetor** (*Tools \> Inspector Reports*), que mostra o relatório do objeto selecionado à esquerda. Como ele guarda um rastro completo de cada chamada, o inspetor torna o solver mais lento e deve ser desligado de novo assim que a dúvida que motivou a sua abertura for respondida.

#### Utilitários do fluxograma

O DWSIM inclui vários utilitários que dão ao usuário mais informações sobre o processo simulado. Eles ficam reunidos no menu **Utilitários** (*Utilities*):

- **Envelope de Fases** (*Phase Envelope*) - o envelope de equilíbrio de fases de uma corrente de matéria, em qualquer um de doze pares de propriedades.

- **Envelope Binário** (*Binary Envelope*) - diagramas Txy, Pxy e xy de uma mistura binária.

- **Envelope Ternário (LLE)** (*Ternary Envelope (LLE)*) - o envelope líquido-líquido de uma mistura ternária a temperatura e pressão fixas.

- **Ponto Crítico Verdadeiro** (*True Critical Point*) - o ponto crítico verdadeiro de uma mistura (apenas Peng-Robinson e Soave-Redlich-Kwong).

- **Hidratos de Gás Natural** (*Natural Gas Hydrates*) - as condições de formação de hidratos de uma corrente.

- **Propriedades de Escoamento a Frio de Petróleo** (*Petroleum Cold Flow Properties*) - as propriedades de escoamento a frio de uma corrente de petróleo.

- **Curvas de Destilação** (*Distillation Curves*) - as curvas de destilação de uma corrente e as propriedades de um derivado de petróleo. Cada ponto de curva e cada propriedade se tornam propriedades da corrente.

- **Dimensionamento de Válvulas de Segurança de Pressão** (*Pressure Safety Valve Sizing*) - a área de orifício exigida por uma válvula de alívio.

- **Dimensionamento de Separadores Gás-Líquido** (*Gas-Liquid Separator Sizing*) - as dimensões de separadores verticais e horizontais.

- **Despressurização de Vasos** (*Vessel Depressurization*) - o histórico de pressão, temperatura, vazão liberada e temperatura de parede de um vaso despressurizado por um orifício ou uma válvula, ou aliviado sob incêndio em poça; este utilitário fica no menu Dinâmica (veja a Seção[Despressurização de vasos (blowdown)](23-operacoes-unitarias.md#sec:vessel_depressurization)).

- **Internos da Coluna** (*Column Internals*) - a fração de inundação, a perda de carga, o gotejamento (weeping), o arraste e o nível no downcomer dos pratos, ou a perda de carga, a retenção (holdup), a HETP e a altura de leito dos recheios de uma coluna rigorosa resolvida, estágio por estágio, com dimensionamento para uma fração de inundação alvo (veja a Seção[Internos de colunas (pratos e recheios)](23-operacoes-unitarias.md#sec:column_internals)).

**Propriedades de Componentes Puros** (*Pure Compound Properties*), que não precisa de nenhuma corrente, fica no menu **Ferramentas** (*Tools*), junto com as ferramentas de criação de componentes e de caracterização de petróleo.

Os utilitários calculam suas propriedades para uma única corrente. Na maioria dos casos, esse objeto precisa estar calculado para ficar disponível para seleção na janela do utilitário.

##### Propriedades de componentes puros

O utilitário Propriedades de Componentes Puros (*Pure Component Properties*) é usado para visualizar e editar as constantes dos componentes puros e para visualizar as propriedades moleculares e as propriedades gerais dependentes da temperatura, como o Cp de gás ideal, a pressão de vapor, a viscosidade do líquido e a entalpia de vaporização.




![Visualizador de Propriedades de Componentes Puros (<em>Pure Compound Property Viewer</em>).](images/screens58/cpui_pcpv.png)

*Visualizador de Propriedades de Componentes Puros (<em>Pure Compound Property Viewer</em>).*



##### Envelope de fases

O utilitário Envelope de Fases (*Phase Envelope*) permite visualizar as relações entre as propriedades termodinâmicas de uma mistura de componentes em uma corrente de matéria. Os seguintes envelopes de fases podem ser gerados no DWSIM: pressão-temperatura, pressão-entalpia, pressão-entropia, pressão-volume, temperatura-pressão, temperatura-entalpia, temperatura-entropia, temperatura-volume, volume-pressão, volume-temperatura, volume-entalpia e volume-entropia.

###### Opções do envelope

No tipo de envelope pressão-temperatura, as seguintes curvas e sobreposições adicionais podem ser habilitadas na aba Envelope Options:

- **Linha de Qualidade** (*Quality Line*) - adiciona uma linha de isoqualidade (fração de vapor constante) dentro da região bifásica. O valor da fração molar de vapor pode ser configurado entre 0 e 1.

- **Curva de Estabilidade** (*Stability Curve*) - traça o limite de instabilidade do equilíbrio líquido-líquido (ELL). Funciona com os pacotes de propriedades Peng-Robinson (PR) e Soave-Redlich-Kwong (SRK).

- **Curva de Identificação de Fases** (*Phase Identification Curve*) - separa o comportamento monofásico semelhante a líquido do semelhante a vapor com a EOS de Peng-Robinson. A região acima da curva corresponde a uma fase semelhante a líquido.

- **Ponto de Operação** (*Operating Point*) - marca no diagrama a temperatura e a pressão atuais da corrente de matéria.

- **Equilíbrio Sólido-Líquido** (*Solid-Liquid Equilibrium*) - desenha as curvas solidus e liquidus, que mostram onde as fases sólidas começam a se formar e onde ocorre a solidificação completa. Requer componentes com dados de fusão (temperatura de fusão e entalpia de fusão).

- **Linha de Widom** (*Widom Line*) - traça os lugares geométricos dos máximos da capacidade calorífica (Cp) e da compressibilidade isotérmica na região supercrítica, a partir do ponto crítico. Uma curva média das duas também é exibida. Essas linhas dividem a região supercrítica em zonas semelhantes a líquido e semelhantes a vapor.

###### Preenchimento das regiões de fase

O diagrama pressão-temperatura exibe regiões coloridas semitransparentes com rótulos que identificam o estado termodinâmico: sólido (S), sólido+líquido (S+L), líquido (L), vapor+líquido (V+L), vapor (V) e sólido+vapor+líquido (S+V+L). Quando a linha de Widom está habilitada, a região supercrítica é dividida ainda em zonas semelhante a líquido (L-like) e semelhante a vapor (V-like).

###### Inicialização personalizada

As abas BP Initialization e DP Initialization permitem definir parâmetros iniciais personalizados (temperatura e pressão iniciais, tamanhos de passo e número máximo de pontos) para os algoritmos de traçado das curvas de ponto de bolha e de ponto de orvalho. Use essas opções quando a inicialização automática padrão produzir curvas incompletas ou inválidas.




![Utilitário Envelope de Fases (<em>Phase Envelope</em>).](images/screens58/cpui_penv.png)

*Utilitário Envelope de Fases (<em>Phase Envelope</em>).*



##### Envelope binário

O utilitário Envelope Binário (*Binary Envelope*) é um gerador de envelopes de fases especializado na visualização de diagramas específicos de dois componentes (T-x-y, P-x-y etc.). No tipo de diagrama T-x-y, diferentes linhas de equilíbrio podem ser calculadas, dependendo do pacote de propriedades e do algoritmo de flash selecionados.




![Utilitário Envelope Binário (<em>Binary Envelope</em>).](images/screens58/cpui_benv.png)

*Utilitário Envelope Binário (<em>Binary Envelope</em>).*



#### Utilitários para eletrólitos

O DWSIM traz três utilitários de fluxograma dedicados a sistemas eletrolíticos aquosos. Eles são adicionados ao menu**Utilitários** (*Utilities*) sempre que o pacote de extensão Electrolytes está instalado. Os utilitários são independentes do pacote de propriedades atribuído ao fluxograma: eles trabalham com os seus próprios bancos de dados auxiliares de parâmetros (sidecar), por isso os arquivos JSON canônicos que acompanham o DWSIM nunca são alterados.

- Diagrama de Fases de Eletrólitos (*Electrolyte Phase Diagram*): gera diagramas de solubilidade de sais e de fases para sistemas eletrolíticos aquosos binários e ternários, com o modelo eNRTL ou com o UNIQUAC Estendido (*Extended UNIQUAC*).

- Ajuste de Parâmetros do UNIQUAC Estendido (*Extended UNIQUAC Parameter Fitting*): regride os parâmetros de volume/superfície do UNIQUAC (r, q) e as energias de interação binária (u<sup>0</sup>, u<sup>T</sup>) a partir de dados de coeficiente de atividade iônico médio, coeficiente osmótico e solubilidade.

- Ajuste de Parâmetros do eNRTL (*eNRTL Parameter Fitting*): regride os parâmetros de interação água–eletrólito ( $\tau_{w,ca}$ , $\tau_{ca,w}$ ) e, opcionalmente, o parâmetro de não aleatoriedade $\alpha$ a partir dos mesmos tipos de dados.

##### Diagrama de fases de eletrólitos

O utilitário Diagrama de Fases de Eletrólitos (*Electrolyte Phase Diagram*) desenha curvas de solubilidade de sais e diagramas de equilíbrio da fase líquida, em temperaturas especificadas pelo usuário, para sistemas binários sal/água e alguns sistemas ternários. Tanto o modelo eNRTL quanto o UNIQUAC Estendido (*Extended UNIQUAC*) podem ser selecionados como motor de coeficientes de atividade; em ambos os casos, o utilitário lê os valores dos parâmetros diretamente dos bancos de dados JSON da extensão Electrolytes. Os diagramas são desenhados com o OxyPlot e podem ser exportados como imagens PNG ou como dados tabulares separados por vírgula para uso em ferramentas externas.

Fluxo de trabalho típico:

1.  Selecione o modelo de coeficientes de atividade (eNRTL ou UNIQUAC Estendido).

2.  Escolha o sal (ou o par de sais) de interesse no banco de dados embutido.

3.  Escolha o tipo de diagrama (solubilidade vs. temperatura, ternário isotérmico, coeficiente de atividade médio vs. molalidade, coeficiente osmótico vs. molalidade).

4.  Defina a temperatura (ou a faixa de temperatura) e a faixa de molalidade.

5.  Clique em**Gerar** (*Generate*) para montar o diagrama.

##### Ajuste de parâmetros do UNIQUAC Estendido

A ferramenta de ajuste do UNIQUAC Estendido (*Extended UNIQUAC Fitting*) regride os parâmetros do modelo UNIQUAC Estendido a partir de dados experimentais de um único sistema binário sal/água a uma única temperatura. Qualquer combinação dos seguintes tipos de dados pode ser usada ao mesmo tempo:

- Coeficiente de atividade iônico médio $\gamma_{\pm}$ em função da molalidade.

- Coeficiente osmótico $\phi$ em função da molalidade.

- Produto de solubilidade $K_{\mathrm{sp}}$ na saturação (resíduo em escala logarítmica).

O usuário informa a estequiometria do sal (nomes das espécies, cargas, coeficientes estequiométricos), os parâmetros $r$ e $q$ do UNIQUAC para os íons, um conjunto de base de parâmetros de interação e a lista de pares de interação a regredir (energia de base $u_{ij}^{0}$ e/ou coeficiente de temperatura $u_{ij}^{T}$ , veja a Eq. $u_{ij}(T)=u_{ij}^{0}+u_{ij}^{T}(T-298.15)$ ). Os pontos experimentais são informados em uma grade tabular, com pesos por ponto e indicadores de quais entre $\gamma_{\pm}$ , $\phi$ e $K_{\mathrm{sp}}$ se aplicam.

A otimização é feita por um simplex de Nelder–Mead com limites, que minimiza a soma dos quadrados dos resíduos relativos em todos os tipos de dados habilitados. O progresso é mostrado em um log contínuo, e as curvas experimentais e calculadas de $\gamma_{\pm}$ e $\phi$ são traçadas lado a lado com os pontos experimentais. O comando**Salvar sidecar…** (*Save sidecar…*) grava os parâmetros ajustados em um arquivo JSON escolhido pelo usuário (sidecar), para que o banco de dados canônico`ExtendedUNIQUAC_Parameters.json` que acompanha o DWSIM nunca seja sobrescrito. Os arquivos sidecar podem ser carregados pelo pacote de propriedades UNIQUAC Estendido durante a execução, como substituições.

##### Ajuste de parâmetros do eNRTL

A ferramenta de ajuste do eNRTL (*eNRTL Fitting*) é a contrapartida, para o NRTL de eletrólitos, da ferramenta do UNIQUAC Estendido (*Extended UNIQUAC*), e compartilha com ela as mesmas convenções de interface, solver, gráficos e persistência em sidecar. Os parâmetros ajustáveis são as duas energias de interação assimétricas água–eletrólito $\tau_{w,ca}$ (água em torno do par cátion–ânion) e $\tau_{ca,w}$ (par iônico em torno da água) e, opcionalmente, o parâmetro de não aleatoriedade $\alpha$ . Os valores de base podem ser carregados do banco de dados embutido`ENRTL_Parameters.json` pelo botão**Populate**; as estimativas iniciais, os limites inferior e superior e um indicador de que o parâmetro está ativo na regressão podem ser editados pelo usuário.

Assim como na ferramenta do UNIQUAC Estendido, a função objetivo é a soma dos quadrados dos resíduos relativos sobre os dados de $\gamma_{\pm}$ , $\phi$ e $K_{\mathrm{sp}}$ habilitados na grade de dados experimentais, minimizada por um simplex de Nelder–Mead com limites. Os parâmetros ajustados são gravados em um arquivo JSON sidecar que pode ser lido durante a execução pelo pacote de propriedades eNRTL.

