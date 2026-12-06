# Solver simultâneo de fluxogramas

#### Visão geral {#visão-geral-51}

O solver sequencial-modular converge um fluxograma um bloco de cada vez: cada Reciclo (*Recycle*) itera sobre sua própria corrente de corte (por substituição sucessiva, aceleração de Wegstein ou de Broyden), e cada Ajuste (*Adjust*) executa seu próprio laço, aninhado dentro dos laços de reciclo que o envolvem. Em fluxogramas em que vários reciclos compartilham componentes, ou em que um ajuste atua sobre uma variável dentro de um reciclo, os laços aninhados interagem e podem levar muitas passagens ou não convergir.

O **Solver simultâneo de fluxogramas** (Patreon Edition) converge todos os Reciclos, Reciclos de Energia (*Energy Recycle*) e Ajustes do fluxograma ao mesmo tempo. As operações unitárias são calculadas exatamente como antes, por seus próprios modelos; apenas a iteração externa muda.

A Patreon Edition também tem um **solver orientado a equações** (Seção [Solver orientado a equações](#sec:equation_oriented)), que resolve as equações das próprias operações unitárias junto com os reciclos e ajustes, como um único sistema. A Seção [Escolha de um solver](#sec:choosing_solver) compara os três.

#### Seleção da estratégia do solver

A estratégia é uma propriedade do fluxograma e é salva com ele:







| **Interface** | **Onde** |
|:---|:---|
| Clássica (Windows) | Botão `Solver:` na barra de ferramentas do fluxograma, ao lado do botão de ajuste simultâneo |
| Multiplataforma | Menu `Solver > Solver Strategy` |



###### Sequencial-Modular (*Sequential-Modular*)

É o padrão, e é a estratégia com que abre todo arquivo salvo com uma versão anterior. Os reciclos e ajustes são convergidos por seus próprios blocos.

###### Simultânea (*Simultaneous*)

Todo cálculo em estado estacionário do fluxograma é entregue ao solver simultâneo.

###### Automático (*Auto*)

O solver simultâneo assume o fluxograma quando já o resolveu uma vez (ele guarda a solução do cálculo anterior, veja abaixo) ou quando um Ajuste atua dentro de um reciclo, onde o solver sequencial aninha seus laços; caso contrário, o solver sequencial é executado.

Se você não tiver uma assinatura Patreon, o log informa isso e o solver sequencial é executado. As simulações dinâmicas são sempre resolvidas sequencialmente, com uma passagem por passo de tempo.

#### Método

##### Incógnitas e equações

As incógnitas $\mathbf{x}$ são o estado de cada corrente de corte (temperatura, pressão e a vazão mássica de cada componente), cada vazão de energia reciclada e cada variável manipulada de um Ajuste. Quando o DWSIM calcula uma corrente de corte a partir de sua pressão e entalpia, a incógnita dessa corrente é sua entalpia mássica no lugar da temperatura, porque uma temperatura escrita nela seria ignorada e, em duas fases, ela não fixa o estado. Essas são as correntes de um único componente e todas as correntes de um pacote de propriedades que trata suas misturas como um único fluido (as misturas incompressíveis do CoolProp, entre elas uma solução de brometo de lítio). A função $\mathbf{g}(\mathbf{x})$ é uma passagem sequencial do fluxograma com os blocos de reciclo e ajuste retirados: o solver escreve $\mathbf{x}$ nas correntes de corte e nas variáveis manipuladas, as operações unitárias são calculadas na ordem usual e a passagem retorna as correntes de corte recalculadas e as variáveis controladas. Os resíduos são


<a id="eq:simultaneous_residuals"></a>

\[
\mathbf{r}(\mathbf{x}) =
\begin{bmatrix}
\mathbf{g}_{\mathrm{tear}}(\mathbf{x}) - \mathbf{x}_{\mathrm{tear}} \\
y_{\mathrm{adjust}}(\mathbf{x}) - y_{\mathrm{target}}
\end{bmatrix} = \mathbf{0}\tag{1}
\]


e um reciclo ou ajuste é considerado convergido com as tolerâncias definidas em seu próprio bloco, pelas mesmas regras que o bloco aplica.

##### Iteração de Newton

O sistema é resolvido por um método de Newton amortecido,


<a id="eq:simultaneous_newton"></a>

\[
\mathbf{J}\,\Delta\mathbf{x} = -\mathbf{r}(\mathbf{x}_k), \qquad
\mathbf{x}_{k+1} = \mathbf{x}_k + \lambda\,\Delta\mathbf{x}\tag{2}
\]


com uma busca linear com retrocesso em $\lambda$, limites na variação de cada variável em um passo e vazões mantidas não negativas. A primeira matriz é menos a identidade para as variáveis de corte, de modo que o primeiro passo é um passo simples de substituição sucessiva, mais uma coluna de diferenças finitas para cada ajuste. Em seguida, atualizações de Broyden moldam a matriz a partir das passagens que a iteração faz de qualquer forma. Um Jacobiano completo por diferenças finitas só é montado quando a busca linear falha com a matriz atualizada, ou quando a matriz é singular, o que acontece quando a variável controlada de um ajuste fica a montante de sua variável manipulada através de uma corrente de corte (as colunas de menos a identidade não carregam nenhuma derivada dela). Suas colunas são avaliadas em paralelo em cópias do fluxograma mantidas na memória; quando há uma operação unitária CAPE-OPEN no laço, elas são avaliadas uma após a outra no próprio fluxograma, porque o componente responde a uma chamada de cada vez e uma cópia dele falha em seu primeiro cálculo. Quando o Jacobiano precisa ser montado novamente no mesmo cálculo, as colunas que movem conjuntos disjuntos de resíduos no primeiro Jacobiano são perturbadas juntas, com uma passagem por grupo.

##### Partida a quente

A solução, e o Jacobiano quando um foi montado, são salvos com o fluxograma. O próximo cálculo, na mesma sessão ou depois que o arquivo é aberto novamente, parte deles, e uma pequena mudança em uma alimentação geralmente converge em uma ou duas iterações. Se o ponto atual não puder ser avaliado (porque uma operação unitária falha), o solver tenta a solução salva e, em seguida, pontos a meio caminho e a um quarto do caminho em direção a ela.

##### Confirmação

Quando o cálculo converge, o solver lê de volta as correntes de corte do fluxograma e executa mais uma passagem. Se uma resposta não fechar nessa passagem (por causa de uma operação unitária que leva um estado de uma passagem para a seguinte), ela é resolvida novamente a partir dali e entregue ao solver sequencial se ainda não fechar.

##### Quando o cálculo não converge

###### Reinício

Se um cálculo começou com a matriz de substituição e para no piso de ruído (abaixo), ele recomeça do mesmo ponto com um Jacobiano por diferenças finitas. As duas partidas seguem caminhos diferentes, e o ruído de uma coluna pode parar uma delas antes das tolerâncias e a outra não. Se o reinício também não fechar, o fluxograma volta à primeira resposta.

###### Alternativa

Se um cálculo não converge, ele é entregue ao solver sequencial, e o log informa isso.

###### Piso de ruído

As colunas e outras operações unitárias que iteram internamente retornam resultados com um pequeno ruído. Quando a busca linear deixa de progredir depois que um Jacobiano por diferenças finitas foi montado, e cada erro está dentro de dez vezes sua tolerância, o solver para no melhor ponto, sem entregar o fluxograma ao solver sequencial, e o log informa quantas vezes maior que a tolerância ficou o erro; afrouxe as tolerâncias do reciclo ou do ajuste, ou aperte as tolerâncias de convergência das colunas. Se uma matriz moldada por atualizações de Broyden a partir da partida por substituição deixa de progredir, ela é substituída primeiro por um Jacobiano por diferenças finitas.

###### Especificações sem um estado estacionário

Quando o Jacobiano por diferenças finitas é quase singular (número de condição acima de $10^{8}$), as especificações podem não fixar nenhum estado estacionário, ou fixar muitos (um laço fechado cujo inventário não é definido por nada). O log informa isso e cita as variáveis de reciclo ou ajuste ao longo da direção singular, que são as que devem ser verificadas.

#### Mensagens

Quando um cálculo converge, o solver escreve uma linha no log com o número de iterações de Newton, as passagens pelo fluxograma, as colunas do Jacobiano montadas (se houver), se ele partiu a quente e o tempo gasto. Os cálculos que não convergem emitem um aviso com o motivo e o que deve ser alterado.

#### Desempenho

O número de passagens depende de quanto os reciclos interagem. Com tolerâncias apertadas (0.01 K, 0.1 Pa e $10^{-4}$ kg/s em todos os reciclos):







| **Caso** | **Sequencial** | **Simultânea** |
|:---|---:|---:|
| Problema de Cavett, vazões de corte reduzidas à metade e 10 K mais quentes | 25 passagens | 11 passagens |
| Produção de biodiesel (ajuste dentro de um reciclo), alimentações $\times$ 1.2 | não convergiu | 8 passagens |



Em 59 fluxogramas dos exemplos e da biblioteca de casos, resolvidos como foram salvos e novamente após uma mudança nas alimentações, os dois solvers fecharam todos os reciclos e ajustes e concordaram dentro das tolerâncias; a única exceção foi um fluxograma perto de não ter estado estacionário, em que os dois pararam em pontos diferentes dentro da tolerância. Em fluxogramas com um único reciclo fracamente acoplado, o solver sequencial é tão rápido quanto o simultâneo.

#### Limitações

- Os blocos de especificação (*Spec*) configurados para executar após o fluxograma não são repetidos dentro de cada passagem; os blocos de especificação associados a um objeto são.

- Os reciclos e ajustes marcados como exclusivos do modo dinâmico ficam fora do sistema em estado estacionário, como no solver sequencial.

- Se a variável manipulada de um ajuste não afeta sua variável controlada em estado estacionário, o sistema fica singular, e nenhum dos dois solvers o fecha.

- Nenhum dos dois solvers alcança uma tolerância abaixo do ruído das operações unitárias que iteram internamente.

- Quando há uma operação unitária CAPE-OPEN (uma coluna do ChemSep) em um laço, o Jacobiano é montado uma coluna de cada vez, e um cálculo pode parar algumas vezes acima das tolerâncias, na resolução da própria convergência da coluna.

#### Especificações de projeto, otimização e reconciliação de dados

Com o solver simultâneo, o fluxograma convergido é um modelo que pode ser resolvido para metas, otimizado e ajustado a dados de planta (Patreon Edition). Os três problemas são configurados em uma única janela, **Especificações de Projeto, Otimização e Reconciliação** (*Design Specifications, Optimization and Reconciliation*), aberta pelo menu `Flowsheet Analysis` na interface clássica e pelo menu Ferramentas (`Tools`) na interface multiplataforma. Cada linha de suas tabelas escolhe em listas um objeto e uma de suas propriedades; os números são digitados e mostrados nas unidades do fluxograma. O problema, com os resultados de sua última execução, é salvo com o arquivo.

As figuras abaixo vêm de uma planta de flash: duas cargas de hidrocarbonetos são misturadas, resfriadas e separadas em vapor e líquido.

##### Especificações de projeto



<a id="fig:simultaneous_specifications"></a>
![Especificações de projeto: a fração molar de metano do vapor levada à sua meta pela temperatura de saída do resfriador.](images/screens_simultaneous/editor_specifications.png)

*Figura 1: Especificações de projeto: a fração molar de metano do vapor levada à sua meta pela temperatura de saída do resfriador.*



Uma especificação de projeto pede que uma propriedade alcance uma meta; o solver a alcança movendo as propriedades listadas em **Variáveis manipuladas** (*Manipulated variables*), dentro de seus limites, tantas quantas forem as especificações (Figura [1](#fig:simultaneous_specifications)). Ela faz o trabalho de um bloco Ajuste sem o bloco: cada especificação adiciona a equação


<a id="eq:simultaneous_specification"></a>

\[
y_{\mathrm{spec}}(\mathbf{x}) - y_{\mathrm{target}} = 0\tag{3}
\]


aos resíduos da Equação [1](#eq:simultaneous_residuals), e cada variável manipulada adiciona uma incógnita, de modo que as especificações são atendidas juntas, e junto com os reciclos, em vez de um laço dentro de outro. Elas são associadas às variáveis como um conjunto; uma especificação não está ligada a uma única variável.

###### Meta e tolerância

A meta está nas unidades mostradas. Uma tolerância vazia equivale a $10^{-6}$ da meta, ou de 1 quando a meta é menor.

###### Quando são atendidas

Em todo cálculo em estado estacionário com a estratégia do solver definida como Simultânea (*Simultaneous*) ou Automático (*Auto*) (Automático usa o solver simultâneo sempre que há especificações ativas), enquanto **Atender às especificações em cada resolução do solver simultâneo** (*Meet the specifications on every solve of the simultaneous solver*) estiver marcado. A linha abaixo da caixa de seleção diz se elas são atendidas e, quando não são, por quê. Se um cálculo com especificações não converge, ele é reportado como falho: o solver sequencial não sabe nada sobre elas, portanto o fluxograma não é entregue a ele. O motivo usual é uma meta fora de alcance dentro dos limites das variáveis, e a mensagem cita a variável presa em seu limite. Com **Resolver o fluxograma como um único sistema de equações (orientado a equações)** (*Solve the flowsheet as one system of equations (equation-oriented)*) marcado, as especificações são equações do solver orientado a equações (Seção [Solver orientado a equações](#sec:equation_oriented)).

##### Otimização



<a id="fig:simultaneous_optimization"></a>
![Otimização: o produto líquido, menos metade da carga pesada que o forma, maximizado pela vazão da carga pesada, com um limite superior no líquido.](images/screens_simultaneous/editor_optimization.png)

*Figura 2: Otimização: o produto líquido, menos metade da carga pesada que o forma, maximizado pela vazão da carga pesada, com um limite superior no líquido.*



A otimização move propriedades das alimentações e das unidades, as **Variáveis** (*Variables*), dentro de seus limites, para maximizar ou minimizar um objetivo do fluxograma convergido, com limites em outras propriedades como **Restrições** (*Constraints*):


<a id="eq:simultaneous_optimization"></a>

\[
\max_{\mathbf{u}}\ \mathrm{or}\ \min_{\mathbf{u}}\ f\left(\mathbf{y}(\mathbf{u})\right)
\quad \mathrm{subject\ to} \quad
\mathbf{u}_{L} \le \mathbf{u} \le \mathbf{u}_{U}, \qquad
\mathbf{c}_{L} \le \mathbf{c}(\mathbf{u}) \le \mathbf{c}_{U}\tag{4}
\]


onde $\mathbf{y}$ e $\mathbf{c}$ são propriedades do fluxograma resolvido em $\mathbf{u}$, com seus reciclos fechados e suas especificações de projeto atendidas. Limites iguais em uma restrição formam uma igualdade.

###### Objetivo

Cada linha de **Termos do objetivo** (*Objective terms*) é uma propriedade. Com a caixa de expressão vazia, o objetivo é a soma dos termos vezes seus pesos, e cada peso é por unidade mostrada. Com uma expressão, cada termo entra por seu **Nome** (*Name*), nas unidades de sua linha (as unidades em que a propriedade foi mostrada quando foi escolhida), e os pesos não são usados: `50.0*L - 0.02*Q`, `(x - 0.95)^2`, `max(a, b)`. A expressão é escrita na linguagem do bloco de especificação. Duas de suas regras alteram um número sem um erro, e a linha abaixo da caixa as aponta: um sinal de menos inicial tem precedência sobre a potência, portanto `-x^2` é $(-x)^2$ (escreva `0.0 - x^2`), e dois números inteiros se dividem como números inteiros, portanto `1/2` é 0 (escreva `1.0/2.0`). A Figura [2](#fig:simultaneous_optimization) maximiza `L - 0.5*F`, o produto líquido menos metade da carga pesada, ambos em kg/h.

###### Método

Programação quadrática sequencial com região de confiança. Em cada ponto, o gradiente do objetivo e as restrições linearizadas vêm das sensibilidades das operações unitárias onde elas permitem, e de diferenças finitas nos demais casos; um modelo quadrático, com sua curvatura construída por atualizações BFGS, é resolvido pelo método de pontos interiores sem resolver o fluxograma, e o fluxograma é resolvido uma vez no passo que ele propõe. Se um passo não melhora o objetivo e as restrições juntos o suficiente, ele é recusado e a região de confiança diminui.

###### Configurações e resultados

**Número máximo de iterações** (*Maximum iterations*); **Tolerância** (*Tolerance*), a variação relativa do objetivo abaixo da qual a otimização para; **Tolerância das restrições** (*Constraint tolerance*), a violação relativa permitida; e se as derivadas vêm das sensibilidades. **Executar** (*Run*) inicia a otimização e **Parar** (*Stop*) a encerra antes de sua próxima iteração. A linha abaixo dos botões informa as iterações, os cálculos do fluxograma, o tempo, o objetivo no fim e no início e a maior violação das restrições; o log lista cada termo, variável e restrição nas unidades do fluxograma. O fluxograma fica no melhor ponto encontrado. Um objetivo quadrático, como um desvio em relação a uma meta, atende à tolerância com apenas sua raiz quadrada no próprio desvio: aperte a tolerância (para $10^{-10}$, por exemplo) para levar o desvio até $10^{-5}$.

##### Reconciliação de dados



<a id="fig:simultaneous_reconciliation"></a>
![Reconciliação de dados: cinco vazões mássicas medidas com um desvio padrão de 1 %, a do líquido afastada 12 desvios padrão, reconciliadas pelo movimento das duas vazões de alimentação.](images/screens_simultaneous/editor_reconciliation.png)

*Figura 3: Reconciliação de dados: cinco vazões mássicas medidas com um desvio padrão de 1 %, a do líquido afastada 12 desvios padrão, reconciliadas pelo movimento das duas vazões de alimentação.*



A reconciliação aproxima o fluxograma das medições da planta tanto quanto suas incertezas permitem. Ela move as **Entradas ajustadas** (*Adjusted inputs*), as alimentações e os parâmetros de unidades que não são conhecidos exatamente, dentro de seus limites, para minimizar


<a id="eq:simultaneous_reconciliation"></a>

\[
\sum_{i} \left( \frac{m_i - y_i(\mathbf{u})}{\sigma_i} \right)^2\tag{5}
\]


onde $m_i$ é um valor medido, $\sigma_i$ o desvio padrão de seu instrumento e $y_i$ a mesma propriedade do fluxograma convergido. Como o fluxograma é o modelo, seus balanços de massa e energia valem em todo ponto visitado. As **Restrições** (*Constraints*) limitam outras propriedades no ponto reconciliado.

###### Medições

Quando você escolhe uma propriedade, o valor medido é preenchido com o valor que o fluxograma tem, para ser substituído pelo da planta; o desvio padrão, nas unidades mostradas, precisa ser informado. Após uma execução, a tabela mostra o valor reconciliado e o resíduo normalizado de cada medição, e a tabela das entradas mostra seus valores reconciliados e desvios padrão.

###### Método

**Automático** (*Auto*) usa Levenberg-Marquardt sem restrições e programação quadrática sequencial de Gauss-Newton com elas; o método de pontos interiores também pode ser escolhido. As derivadas vêm das sensibilidades das operações unitárias onde elas permitem, e de diferenças finitas nos demais casos.

###### Testes

A redundância é o número de medições menos o número de entradas movidas (uma entrada que termina em um limite conta como fixa). Quando há redundância, o teste global compara a soma ponderada dos quadrados com o quantil qui-quadrado no nível de confiança: acima dele, as medições não concordam com o modelo dentro de seus desvios padrão. O resíduo normalizado de uma medição é seu ajuste dividido por seu próprio desvio padrão; o maior resíduo acima do quantil normal marca a medição suspeita, destacada na tabela. Na Figura [3](#fig:simultaneous_reconciliation), a soma dos quadrados é 101.6 contra um valor crítico de 7.81, e a vazão de líquido é apontada com um resíduo normalizado de 10.07 contra 1.96. Com menos medições, pode ser impossível localizar um erro grosseiro: se forem medidos apenas as duas alimentações, o vapor e o líquido, o líquido e a carga pesada que forma a maior parte dele saem com praticamente o mesmo resíduo.

###### Resultados

A linha abaixo dos botões informa as iterações, os cálculos do fluxograma, o método, a soma dos quadrados, a redundância, o teste global e a medição suspeita; o log lista cada medição e entrada nas unidades do fluxograma. O fluxograma fica nas entradas reconciliadas.

#### Solver orientado a equações {#sec:equation_oriented}

O solver orientado a equações (Patreon Edition) resolve todo o fluxograma como um único sistema de equações. Suas incógnitas são a temperatura, a pressão e a vazão molar de cada componente de toda corrente de matéria; cada operação unitária escreve as equações que ligam suas saídas às suas entradas, e um método de Newton amortecido resolve todas elas de uma vez, sem nenhuma passagem pelas operações unitárias dentro da iteração. Ele é ativado com **Resolver o fluxograma como um único sistema de equações (orientado a equações)** (*Solve the flowsheet as one system of equations (equation-oriented)*) na aba **Especificações de Projeto** (*Design Specifications*) da janela acima (Figura [1](#fig:simultaneous_specifications)), e a escolha é salva com o arquivo. A partir daí, todo cálculo em estado estacionário com a estratégia do solver definida como Simultânea ou Automático vai primeiro para ele; Automático o usa sempre que a caixa está marcada.

##### Equações

Cada resíduo é dividido pela tolerância de seu tipo: $10^{-3}$ K para uma temperatura, 1 Pa para uma pressão, $10^{-7}$ da vazão molar da corrente para a vazão de um componente e $10^{-4}$ kW por mol/s para um balanço de energia. O sistema está convergido quando


<a id="eq:eo_converged"></a>

\[
\max_i \frac{\left|r_i(\mathbf{x})\right|}{\varepsilon_i} \le 1\tag{6}
\]


O equilíbrio de fases é um submodelo: o flash PT do pacote de propriedades, com a entalpia e a entropia de cada fase. As derivadas da divisão de fases, da entalpia e da entropia em relação à temperatura, à pressão e aos mols vêm do teorema da função implícita aplicado à igualdade das fugacidades, de modo que as operações unitárias abaixo fornecem seu Jacobiano analiticamente:







| **Operação unitária** | **Modos com equações próprias** |
|:---|:---|
| Misturador (*Mixer*) | sem uma entrada de energia: vazões, pressão pela sua regra, balanço de energia |
| Divisor (*Splitter*) | razões de divisão, ou a vazão molar ou mássica das primeiras saídas, com a última recebendo o restante |
| Aquecedor (*Heater*), Resfriador (*Cooler*) | temperatura de saída, variação de temperatura ou carga térmica (multiplicada pela eficiência, como a unidade faz) |
| Válvula (*Valve*) | queda de pressão ou pressão de saída (isentálpica) |
| Bomba (*Pump*) | aumento de pressão ou pressão de saída: o líquido recebe $\Delta P/(\rho_L\,\eta)$ vezes sua vazão mássica |
| Compressor | caminho adiabático, com aumento de pressão, pressão de saída ou razão de pressão: a elevação de entalpia isentrópica dividida pela eficiência |
| Expansor (*Expander*) | caminho adiabático, com queda de pressão, pressão de saída ou razão de pressão: a eficiência vezes a queda de entalpia isentrópica, com a saída isentrópica pelo flash PS do pacote |
| Separador de Componentes (*Component Separator*) | todo componente com uma especificação: as duas saídas à temperatura e à pressão da entrada, a saída especificada com a vazão ou a fração definida de cada componente |
| Vaso Separador Gás-Líquido (*Gas-Liquid Separator*) | adiabático ou a uma temperatura definida, à pressão de suas entradas, duas saídas |
| Trocador de Calor (*Heat Exchanger*) | temperatura de saída de um lado, carga térmica, $U$ e $A$ com $Q = U A F\,\Delta T_{\mathrm{lm}}$, ou a fração de vapor de uma saída: a temperatura em que seus componentes, à sua pressão, fazem flash até essa fração (o ponto de bolha em 0, o ponto de orvalho em 1) |
| Reator de Conversão (*Conversion Reactor*) | reações na mistura; adiabático com um grupo de reações, isotérmico ou a uma temperatura de saída |
| Reator de Equilíbrio (*Equilibrium Reactor*) | reações no vapor ou no líquido, com atividade, fugacidade, fração molar ou pressão parcial como base |
| Reator de Gibbs (*Gibbs Reactor*) | reação no vapor, no líquido ou nas fases que o flash fornece |
| CSTR | uma saída; isotérmico, adiabático ou a uma temperatura de saída; reações cinéticas e catalíticas com taxas por expressão |
| Coluna de Destilação (*Distillation Column*), Absorvedor (*Absorber*) | o próprio solver da coluna com as derivadas das equações de Naphtali-Sandholm (abaixo) |



As alimentações mantêm seu estado, e um bloco de Reciclo (*Recycle*) torna sua saída igual à sua entrada.

###### Reatores de equilíbrio e de Gibbs

Os dois escrevem as mesmas equações. Os mols globais $\mathbf{z}$ das duas saídas diferem dos da entrada por uma combinação das colunas de uma matriz estequiométrica $\mathbf{S}$, e cada coluna está em equilíbrio:


<a id="eq:eo_chemical_equilibrium"></a>

\[
\sum_i S_{ir} \ln b_i = \ln K_r\tag{7}
\]


Para o Reator de Equilíbrio, as colunas são suas reações, $K_r$ é a constante da reação na temperatura acrescida de sua aproximação, e as bases $b_i$ são as do próprio reator, tomadas na composição global. Para o Reator de Gibbs, as colunas são uma base das reações que os elementos dos componentes reagentes permitem, $\ln K_r = -\sum_i S_{ir}\,\Delta G_{f,i}/RT$, e $b_i$ é a fugacidade sobre 1 atm na fase reagente, de modo que as equações valem no mínimo da energia de Gibbs. As saídas se dividem pelo flash de $\mathbf{z}$, e um reator adiabático leva o calor de reação em seu balanço de energia.

###### CSTR

Os mols da saída são os da entrada mais o que as reações produzem no reator no estado da saída, que é o estado estacionário de que se aproxima a integração no tempo do próprio reator; as concentrações, o volume reacional e os fatores de conversão são calculados a partir da corrente de saída como o reator os calcula a partir de seu conteúdo.

###### Colunas

Uma coluna de destilação ou um absorvedor (sem eficiências rate-based, especificações secundárias, produto de água livre ou solver externo) fornece seus produtos a partir de suas alimentações com seu próprio solver, partindo a quente da última solução, e suas derivadas a partir do solver de Naphtali-Sandholm iniciado nessa solução: as derivadas das vazões, temperaturas e composições de cada estágio em relação aos mols e às entalpias das alimentações e às duas especificações, pelo teorema da função implícita aplicado às equações MESH. As diferenças finitas custariam dois cálculos da coluna por variável de alimentação.

###### Blocos de especificação

Um bloco de especificação (*Spec*) ativo é uma equação: sua propriedade alvo se torna uma incógnita, igual à expressão do bloco em função da origem (X) e do próprio alvo (Y) nas unidades do fluxograma, mantida entre os limites do bloco quando ele tem os dois.

###### Caixas-pretas

Uma operação unitária em outro modo, um Tanque (*Tank*), uma Coluna Shortcut (*Shortcut Column*), um PFR (cuja integração ao longo de seu comprimento é própria), uma coluna que as derivadas acima não cobrem (especificações secundárias, eficiências rate-based, um solver externo) ou uma operação unitária CAPE-OPEN (uma chamada de cada vez, como uma coluna do ChemSep exige) entra por seu próprio cálculo: suas entradas são colocadas em suas variáveis e submetidas a flash ali, a unidade é calculada, e seus resíduos são


<a id="eq:eo_blackbox"></a>

\[
\mathbf{r} = \mathbf{x}_{\mathrm{out}} - \mathbf{f}_{\mathrm{unit}}(\mathbf{x}_{\mathrm{in}})\tag{8}
\]


com derivadas por diferenças centrais de 0.1 %, unilaterais onde o próprio solver da unidade falha do outro lado (e nenhuma onde ele falha dos dois lados, como uma coluna do ChemSep faz para um componente ausente de uma alimentação). O próprio ruído de convergência da unidade torna essas unidades mais lentas que as unidades com equações. Se o solver de uma unidade CAPE-OPEN para em uma caixa de mensagem, a unidade é calculada mais uma vez; uma segunda falha é um erro. Os blocos do Jacobiano das caixas-pretas são diferenciados somente na primeira iteração e atualizados pela fórmula de Broyden a cada passo seguinte; eles são diferenciados novamente quando a busca linear falha ou corta um passo dado com eles, ou quando as iterações estagnam. Na primeira iteração, se uma caixa-preta separa sem reagir (uma coluna), suas diferenças levariam mais de dois segundos e suas alimentações têm seis componentes ou mais, seu bloco é estimado: cada saída mantém sua divisão de cada componente, as temperaturas das alimentações e os parâmetros da unidade são diferenciados, e o bloco é corrigido ao longo da vazão de cada alimentação. Isso dá quatro cálculos da unidade por alimentação.

###### Reciclos de energia

A potência da corrente de energia que um reciclo de energia escreve se torna uma incógnita, que a unidade a jusante (um compressor acionado por um expansor) lê por meio de seu próprio cálculo, e a equação do reciclo a torna igual à potência que a unidade a montante escreve, por meio de seu próprio cálculo, na corrente que o reciclo lê; um expansor com equações próprias escreve a entalpia que seu fluido cede.

###### Ajustes e especificações de projeto

Cada Ajuste ativo e cada especificação de projeto ativa adiciona uma incógnita, a propriedade que manipula, e uma equação, a diferença entre a propriedade controlada e sua meta, dividida pela tolerância (a tolerância do próprio Ajuste). A propriedade manipulada é um número que as equações da unidade leem (uma temperatura de saída, uma queda de pressão, uma razão de divisão, a vazão de uma alimentação) ou, para uma caixa-preta, uma propriedade escrita na unidade antes de ela ser calculada.

###### Correntes saturadas

Uma corrente de um único componente, ou de um azeótropo, em duas fases ou em seu ponto de bolha ou de orvalho tem sua temperatura de saturação qualquer que seja sua entalpia, de modo que sua temperatura, pressão e vazões não definem seu estado. Essa corrente usa sua fração de vapor $\beta$ como mais uma incógnita. Isso vale para toda corrente de um único componente abaixo de 95 % de sua pressão crítica, em qualquer fase, porque a solução pode levá-la a duas fases, e para uma mistura cujos pontos de bolha e de orvalho estão a menos de 0.5 K um do outro, quando sua temperatura está entre eles. $\beta$ é uma incógnita, e sua temperatura se torna uma equação dela: a temperatura em que seus componentes, à sua pressão, fazem flash até $\beta$ (a temperatura de saturação do componente; para uma mistura, o flash PVF do pacote). Sua entalpia vem das fases desse estado. Uma alimentação saturada mantém sua fração de vapor no lugar de sua temperatura, um reciclo iguala as duas frações de vapor, a saída saturada de uma caixa-preta é igualada à fração de vapor que a unidade calcula, e uma unidade com equações próprias ao lado de uma corrente saturada é tratada como uma caixa-preta. $\beta$ é uma fração de vapor estendida: abaixo de 0, a corrente é um líquido 100 K por unidade abaixo de seu ponto de bolha e, acima de 1, um vapor 100 K por unidade acima de seu ponto de orvalho, com a entalpia dessa única fase. A equação da temperatura é a mesma nas três regiões e contínua em 0 e em 1, de modo que, se a solução tira uma corrente saturada das duas fases, ou a leva de volta a elas, a formulação não precisa de nenhuma mudança.

###### O solver simultâneo assume

Um fluxograma é entregue ao solver simultâneo, com uma mensagem que informa o motivo, se tiver uma corrente de um pacote que trata toda corrente como um único fluido (Steam Tables, CoolProp, água do mar), uma operação unitária fora da tabela e da lista de caixas-pretas (uma unidade de script Python, por exemplo), duas fases líquidas em um flash, ou se a iteração de Newton não convergir (ou estagnar: cinco iterações que não reduzem à metade a soma dos quadrados dos resíduos). Um laço sem reposição do que ele perde (um laço de glicol cujas únicas perdas vão para os produtos) não tem um inventário bem definido em estado estacionário, e os passos de Newton estagnam nele.

###### Após o cálculo

A solução é escrita nas correntes e uma passagem das operações unitárias é executada sobre ela, para que cada unidade guarde seus resultados. O log lista o maior resíduo de cada iteração com sua equação, e a última linha informa as iterações, as equações, os flashes, os cálculos de caixas-pretas e o tempo.

###### Desempenho

No problema de Cavett (quatro vasos de flash a temperaturas definidas, três compressores, um misturador e três reciclos), o solver fecha 360 equações em 3 iterações de Newton e 1.1 s, com os reciclos fechados a $3\times10^{-10}$ kg/s; o solver simultâneo por passagens leva 14 s no mesmo arquivo. Em fluxogramas com colunas do ChemSep (CAPE-OPEN), cada um resolvido como foi salvo:







| **Fluxograma** | **Equações** | **Sequencial** | **Orientado a equações** |
|:---|---:|---:|---:|
| Síntese de metanol (laço do reator, uma coluna) | 253 | 119 s | 4.9 s |
| Colunas empilhadas (três colunas) | 61 | 19.5 s | 13.2 s |
| Metanol e clorofórmio, destilação com variação de pressão | 26 | 2.8 s | 6.6 s |
| Processamento de gás natural com turboexpansão (três colunas) | 1576 | 5.8 s | 38 s |



O solver orientado a equações ganha quando o solver sequencial precisa de muitas passagens em torno de laços que interagem, e perde quando gasta seu tempo nos próprios solvers das colunas dentro das iterações de Newton enquanto o solver sequencial fecha em uma ou duas passagens.

###### Limitações

- Se os reagentes não conseguem sustentar uma conversão, ela não é limitada da forma como o próprio solver do Reator de Conversão a limita.

- A passagem final recalcula as unidades, cujos flashes pressão-entalpia fecham em sua própria tolerância: uma temperatura de saída pode diferir da solução orientada a equações em alguns milésimos de kelvin.

- A iteração própria do Trocador de Calor em $U$ e $A$ para quando a carga varia menos de 0.1 %; o solver orientado a equações fecha $Q = U A F\,\Delta T_{\mathrm{lm}}$, então os dois diferem nessa medida.

- O próprio solver do Reator de Equilíbrio para quando os quadrados de $\ln(\prod b_i^{\nu_i}/K)$ somam $10^{-3}$, e a minimização do Reator de Gibbs para dentro de uma margem semelhante; a Equação [7](#eq:eo_chemical_equilibrium) é fechada a $10^{-6}$, então seus resultados diferem nessa medida.

- Se as especificações deixam livre o inventário de um laço, os passos de Newton estagnam: um laço de glicol sem reposição, ou duas colunas em torno de um reciclo que definem ambas sua vazão de fundo, de modo que somente a alimentação fecha o balanço global.

- As unidades com equações próprias ao lado de uma corrente de um único componente são tratadas como caixas-pretas, portanto os fluxogramas de um fluido puro são resolvidos mais lentamente.

#### Escolha de um solver {#sec:choosing_solver}







|  | **Sequencial-modular** | **Simultâneo** | **Orientado a equações** |
|:---|:---|:---|:---|
| Incógnitas | a corrente de corte de cada reciclo e a variável de cada ajuste, uma de cada vez | todas as correntes de corte e variáveis de ajuste de uma vez | T, P e vazões de todas as correntes, e as variáveis de ajuste |
| Operações unitárias | seus próprios modelos, passagem após passagem | seus próprios modelos, uma passagem por avaliação | suas equações, com derivadas analíticas; as demais por seus próprios modelos |
| Iteração | substituição, Wegstein ou Broyden por reciclo; laços de ajuste aninhados | Newton amortecido sobre passagens | Newton amortecido sobre todas as equações |
| Derivadas | não usa | diferenças finitas de passagens, ou as sensibilidades das unidades | analíticas (flash pelo teorema da função implícita), diferenças para caixas-pretas |
| Reciclos fechados até | as tolerâncias dos reciclos | as tolerâncias dos reciclos | $10^{-7}$ da vazão de cada corrente |
| Melhor em | fluxogramas fracamente acoplados, um reciclo | reciclos que interagem, ajustes dentro de reciclos, cálculos repetidos | fluxogramas fortemente acoplados de unidades com equações; especificações de projeto |
| Fraco em | laços que interagem, ajustes dentro de reciclos | fluxogramas cujas passagens são lentas (colunas), porque um Jacobiano exige passagens | fluxogramas dominados por caixas-pretas (colunas CAPE-OPEN); laços de inventário livre |



Os três fornecem a mesma resposta dentro de suas tolerâncias. Cada um recorre ao anterior: o solver orientado a equações recorre ao solver simultâneo, e o solver simultâneo recorre ao sequencial.

