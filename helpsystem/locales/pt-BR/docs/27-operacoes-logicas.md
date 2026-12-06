# Operações lógicas

#### Reciclo

Princípio de funcionamento

Em cada iteração k, o bloco Reciclo (*Recycle*) lê as propriedades da corrente de entrada (que vem de jusante) e as compara com as propriedades da corrente de saída (que vai para montante). Os erros de convergência são definidos como:



\[
\varepsilon_{T}^{(k)}=T_{\mathrm{in}}^{(k)}-T_{\mathrm{out}}^{(k)}
\]




\[
\varepsilon_{P}^{(k)}=P_{\mathrm{in}}^{(k)}-P_{\mathrm{out}}^{(k)}
\]




\[
\varepsilon_{W}^{(k)}=\sum_{i=1}^{N_{c}}\left|\dot{m}_{i,\mathrm{in}}^{(k)}-\dot{m}_{i,\mathrm{out}}^{(k)}\right|
\]


em que $T$ é a temperatura, $P$ é a pressão, $m_{i}$ é a vazão mássica do componente i e $N_{c}$ é o número de componentes.

A convergência é atingida quando todos os erros ficam abaixo das respectivas tolerâncias ao mesmo tempo:



\[
\left|\varepsilon_{T}^{(k)}\right|\leq\delta_{T}\quad\wedge\quad\left|\varepsilon_{P}^{(k)}\right|\leq\delta_{P}\quad\wedge\quad\left|\varepsilon_{W}^{(k)}\right|\leq\delta_{W}
\]


##### Suavização (modo não legado)

Quando o Modo Legado (*Legacy Mode*) está desativado, o bloco Reciclo aplica um fator de suavização alfa para amortecer as oscilações:



\[
T_{\mathrm{out}}^{(k+1)}=\alpha\,T_{\mathrm{in}}^{(k)}+(1-\alpha)\,T_{\mathrm{in}}^{(k-1)}
\]




\[
P_{\mathrm{out}}^{(k+1)}=\alpha\,P_{\mathrm{in}}^{(k)}+(1-\alpha)\,P_{\mathrm{in}}^{(k-1)}
\]




\[
\dot{m}_{i,\mathrm{out}}^{(k+1)}=\alpha\,\dot{m}_{i,\mathrm{in}}^{(k)}+(1-\alpha)\,\dot{m}_{i,\mathrm{out}}^{(k)}
\]


em que alfa está em (0, 1\] (padrão alfa = 1.0, equivalente à substituição direta).

##### Parâmetros

| **Parâmetro** | **Símbolo** | **Padrão** | **Unidade** |
|:---|:---|:---|:---|
| Tolerância de Temperatura (*Temperature Tolerance*) | $\delta_{T}$ | 0.1 | K |
| Tolerância de Pressão (*Pressure Tolerance*) | $\delta_{P}$ | 0.1 | Pa |
| Tolerância de Vazão Mássica (*Mass Flow Tolerance*) | $\delta_{W}$ | 0.01 | kg/s |
| Número Máximo de Iterações (*Maximum Iterations*) | $N_{\max}$ | 50 | – |
| Fator de Suavização (*Smoothing Factor*) | $\alpha$ | 1.0 | – |

Parâmetros do Bloco de Reciclo

| **Parâmetro** | **Padrão** | **Descrição** |
|:---|:---|:---|
| Frequência de aceleração (*Acceleration Frequency*) | 4 | Aplica a aceleração a cada $n$ iterações |
| Atraso na Aceleração (*Acceleration Delay*) | 2 | Iterações iniciais antes do início da aceleração |
| $q_{\max}$ | 0 | Limite superior do fator $q$ de Wegstein |
| $q_{\min}$ | $-20$ | Limite inferior do fator $q$ de Wegstein |

Parâmetros da aceleração de Wegstein

| **Propriedade** | **Descrição** |
|:---|:---|
| Erro de Temperatura (*Temperature Error*) | $\left|\varepsilon_{T}\right|$ na convergência |
| Erro de Pressão (*Pressure Error*) | $\left|\varepsilon_{P}\right|$ na convergência |
| Erro de Vazão Mássica (*Mass Flow Error*) | $\left|\varepsilon_{W}\right|$ na convergência |
| Iterações Realizadas (*Iterations Taken*) | Número de iterações até a convergência |

Propriedades de saída do Bloco de Reciclo

#### Reciclo de Energia

##### Visão geral {#visão-geral-47}

O bloco lógico Reciclo de Energia (*Energy Recycle*) é análogo ao bloco Reciclo, mas atua sobre correntes de energia em vez de correntes de matéria. Ele é usado quando uma corrente de energia de uma unidade a jusante precisa realimentar uma unidade a montante.

##### Princípio de funcionamento

O bloco compara o fluxo de energia das correntes de energia de entrada e de saída. O erro de convergência é:



\[
\varepsilon_{E}^{(k)}=\dot{E}_{\mathrm{in}}^{(k)}-\dot{E}_{\mathrm{out}}^{(k-1)}
\]


A convergência é atingida quando:



\[
\left|\varepsilon_{E}^{(k)}\right|\leq\delta_{E}
\]


##### Aceleração de Wegstein

O método de aceleração de Wegstein está disponível e é aplicado da mesma forma que no caso do Reciclo de matéria, mas atua sobre a única variável de fluxo de energia:



\[
s_{E}^{(k)}=\frac{\varepsilon_{E}^{(k)}-\varepsilon_{E}^{(k-1)}}{\dot{E}^{(k)}-\dot{E}^{(k-1)}}
\]




\[
q_{E}^{(k)}=\frac{s_{E}^{(k)}}{s_{E}^{(k)}-1}
\]




\[
\dot{E}_{\mathrm{out}}^{(k+1)}=\varepsilon_{E}^{(k)}\left(1-q_{E}^{(k)}\right)+\dot{E}^{(k)}\,q_{E}^{(k)}
\]


Valem as mesmas condições de limite para $q_{E}$ e os mesmos parâmetros de atraso e de frequência do bloco Reciclo de matéria.

##### Parâmetros

| **Parâmetro** | **Símbolo** | **Padrão** | **Unidade** |
|:---|:---|:---|:---|
| Tolerância de energia (*Energy Tolerance*) | $\delta_{E}$ | 0.1 | kW |
| Número Máximo de Iterações (*Maximum Iterations*) | $N_{\max}$ | 100 | – |

Parâmetros do bloco Reciclo de Energia

#### Ajuste

##### Visão geral {#visão-geral-48}

O bloco lógico Ajuste (*Adjust*) implementa um controlador por realimentação que manipula uma variável em um objeto para levar uma variável controlada em outro objeto a um set point desejado. Conceitualmente, ele equivale a um controlador de malha única e pode ser usado, por exemplo, para ajustar a carga de um aquecedor até que uma corrente atinja uma temperatura desejada.

Definições

O bloco Ajuste envolve três objetos:

| **Função** | **Descrição** |
|:---|:---|
| Variável Manipulada (*Manipulated Variable*, MV) | A variável que o solver modifica (por exemplo, a carga térmica) |
| Variável Controlada (*Controlled Variable*, CV) | A variável levada até o valor desejado (por exemplo, a temperatura de saída) |
| Variável de referência (RV) | Opcional. Quando há uma referência, o valor desejado passa a ser $\mathrm{RV}+\Delta$ |

Funções dos objetos do bloco Ajuste

##### Objetivo

O solver procura satisfazer CV = Set Point, em que o set point é definido como:



\[
\mathrm{Set\;Point}=\begin{cases}
V_{\mathrm{adj}} & \text{if no reference object is used}\\
\mathrm{RV}+V_{\mathrm{adj}} & \text{if a reference object is used}
\end{cases}
\]


e $V_{a}dj$ é o valor do ajuste especificado pelo usuário.

Parâmetros

| **Parâmetro** | **Padrão** | **Descrição** |
|:---|:---|:---|
| Valor do ajuste ($V_{\mathrm{adj}}$) | 1.0 | Valor desejado ou deslocamento em relação à referência |
| Tamanho do Passo (*Step Size*) | 0.1 | Passo de perturbação para as derivadas numéricas |
| Tolerância | 0.0001 | Tolerância de convergência para $\left|\mathrm{CV}-\mathrm{Set\;Point}\right|$ |
| Número Máximo de Iterações (*Maximum Iterations*) | 10 | Número máximo de iterações do solver |
| Valor Mínimo (*Minimum Value*) | – | Limite inferior opcional para a variável manipulada |
| Valor Máximo (*Maximum Value*) | – | Limite superior opcional para a variável manipulada |

Parâmetros do bloco Ajuste

##### Modo de ajuste simultâneo

Quando este modo está ativado, vários blocos Ajuste são resolvidos simultaneamente como um sistema de equações, em vez de sequencialmente. Isso é recomendado quando as variáveis manipuladas de diferentes blocos Ajuste interagem entre si (por exemplo, dois controladores que afetam a mesma operação unitária).

#### Especificação (Spec)

##### Visão geral {#visão-geral-49}

O bloco lógico Especificação (*Specification*, Spec) estabelece uma relação algébrica entre uma variável de origem e uma variável de destino por meio de uma expressão matemática definida pelo usuário. Ao contrário do bloco Ajuste (que itera), o bloco Especificação calcula diretamente o valor da variável de destino a partir da expressão e o atribui. Um objeto pode ser a origem ou o destino de vários blocos Especificação, por exemplo, uma corrente de energia que alimenta tanto uma estimativa de eletricidade quanto uma de calor recuperado; cada bloco roda no seu próprio ponto de cálculo.

##### Avaliação da expressão

O usuário define uma expressão f(X, Y), em que X é o valor atual da variável de origem (somente leitura) e Y é o valor atual da variável de destino (antes da atribuição). A variável de destino passa então a ser:



\[
Y_{\mathrm{new}}=f(X,Y)
\]


A expressão aceita todas as funções matemáticas padrão de System.Math, incluindo Abs, Sqrt, Log, Log10, Exp, Sin, Cos, Tan, Pow, Min, Max, entre outras.

##### Exemplos de expressões {#exemplos-de-expressões}

| **Expressão** | **Significado** |
|:---|:---|
| `X` | O destino é igual à origem |
| `X ``*`` 1.05` | O destino é 5% maior que a origem |
| `X + 10` | O destino é a origem mais 10 (nas unidades de exibição) |
| `Sqrt(X ``*`` Y)` | O destino é a média geométrica da origem e do destino anterior |
| `Max(X, 300)` | O destino é no mínimo 300 |

Exemplos de expressões do bloco Especificação

##### Limitação do valor

É possível especificar limites mínimo e máximo opcionais. Quando os limites estão ativos, o valor atribuído é limitado:



\[
Y_{\mathrm{new}}=\begin{cases}
Y_{\min} & \text{if }f(X,Y)<Y_{\min}\\
Y_{\max} & \text{if }f(X,Y)>Y_{\max}\\
f(X,Y) & \text{otherwise}
\end{cases}
\]


##### Parâmetros

| **Parâmetro** | **Descrição** |
|:---|:---|
| Objeto de Origem (*Source Object*) / Propriedade | O objeto e a propriedade lidos como $X$ |
| Objeto de Destino (*Target Object*) / Propriedade | O objeto e a propriedade escritos como $Y$ |
| Expressão | Expressão matemática $f(X,Y)$ |
| Valor Mínimo (*Minimum Value*, $Y_{\min}$) | Limite inferior opcional para o destino |
| Valor Máximo (*Maximum Value*, $Y_{\max}$) | Limite superior opcional para o destino |

Parâmetros do bloco Especificação

#### Portador de Informação

##### Visão geral {#visão-geral-50}

O bloco lógico Portador de Informação (*Information Carrier*) transfere o valor de uma propriedade de um objeto de origem para até três objetos de destino. Ele é usado para propagar informações pelo fluxograma sem precisar de uma conexão física por corrente, o que permite fluxos de dados não convencionais entre operações unitárias.

##### Configuração

| **Parâmetro** | **Descrição** |
|:---|:---|
| Objeto de Origem (*Source Object*) / Propriedade | O objeto e a propriedade que são lidos |
| Objeto de Destino (*Target Object*) 1 / Propriedade | Primeiro destino: o objeto e a propriedade que são escritos |
| Objeto de Destino 2 / Propriedade | Segundo destino (opcional) |
| Objeto de Destino 3 / Propriedade | Terceiro destino (opcional) |

Configuração do bloco Portador de Informação

##### Comportamento

O Portador de Informação lê a propriedade especificada do objeto de origem e a escreve diretamente na propriedade correspondente de cada objeto de destino configurado. Nenhuma transformação matemática é aplicada. Este bloco funciona tanto em simulações em estado estacionário quanto em simulações dinâmicas.

##### Resumo

| **Bloco** | **Tipo de corrente** | **Finalidade** | **Suporte dinâmico** |
|:---|:---|:---|:---|
| Reciclo (*Recycle*) | Matéria | Converge laços de reciclo de matéria | Sim |
| Reciclo de Energia (*Energy Recycle*) | Energia | Converge laços de reciclo de energia | Sim |
| Ajuste (*Adjust*) | – | Controle por realimentação (MV $\to$ CV) | Não |
| Especificação (*Spec*) | – | Atribuição algébrica de variável | Sim |
| Portador de Informação (*Information Carrier*) | – | Propagação de propriedades para vários destinos | Sim |

Resumo dos blocos lógicos do DWSIM

