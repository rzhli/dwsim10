# Operações unitárias de refino

Esta seção descreve um conjunto de modelos shortcut de operações unitárias destinados ao projeto conceitual, ao fechamento de balanços de massa e energia e à triagem técnico-econômica de refinarias de petróleo. Cada modelo é um cálculo explícito em estado estacionário que captura o principal comportamento de rendimento, conversão e partição de contaminantes de seu processo de referência sem exigir um ajuste detalhado de parâmetros cinéticos. Todos os modelos compartilham um vetor comum de contaminantes (enxofre, nitrogênio, enxofre mercaptídico, Ni/V/Fe, CCR, asfaltenos, TAN) que é transportado pelo fluxograma por meio de uma partição de pseudocomponentes ponderada pela massa.

#### Unidade de destilação de petróleo shortcut (CDU)

##### Visão geral {#visão-geral-36}

A **CDU Shortcut** (*Shortcut CDU*) modela uma torre de destilação atmosférica de petróleo (opcionalmente acoplada a uma torre a vácuo) como um conjunto de separações por pontos de corte TBP. O ensaio do petróleo da carga é caracterizado por um conjunto de pseudocomponentes gerados a partir da curva TBP global segundo o método de Riazi e Daubert . Não é feito um cálculo prato a prato; a torre é tratada como uma sequência idealizada de cortes nítidos com uma sobreposição especificada pelo usuário, expressa por uma faixa de incerteza do ponto de corte.

##### Topologia das correntes {#topologia-das-correntes-6}







| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Crude In | Entrada (matéria) | Petróleo preaquecido (após a dessalgadora) |
| LPG / OffGas | Saída (matéria) | Frações leves do topo da torre |
| Naphtha | Saída (matéria) | Corte combinado de nafta leve + pesada |
| Kerosene | Saída (matéria) | Retirada lateral de querosene / QAV |
| Diesel | Saída (matéria) | Retirada lateral de diesel leve + pesado (AGO) |
| AR / Bottoms | Saída (matéria) | Resíduo atmosférico |



##### Distribuição por pontos de corte

Cada pseudocomponente $c$ da carga é atribuído ao corte de produto cuja janela TBP contém seu ponto de ebulição normal $T_{b,c}$:


<a id="eq:cdu_cutweight"></a>

\[
w_{c \rightarrow k}
      = \tfrac{1}{2}\!\left[
          \mathrm{erf}\!\left(\frac{T_{b,c} - T_{k-1}}{\sigma\sqrt{2}}\right)
        - \mathrm{erf}\!\left(\frac{T_{b,c} - T_{k}}{\sigma\sqrt{2}}\right)
        \right]\tag{1}
\]


onde $T_{k-1}$ e $T_{k}$ são os pontos de corte TBP inferior e superior do produto $k$ e $\sigma$ (K) é a incerteza do ponto de corte. Quando $\sigma \rightarrow 0$, [1](#eq:cdu_cutweight) se reduz a uma atribuição de corte nítido.

A vazão mássica de cada produto é obtida pela soma das frações de corte de todos os pseudocomponentes:


<a id="eq:cdu_mprod"></a>

\[
\dot m_k = \sum_{c} w_{c \rightarrow k}\, \dot m_c\tag{2}
\]


##### Partição de contaminantes

Os contaminantes (S, N, Ni, V, Fe, CCR, asfaltenos) são distribuídos de acordo com curvas de concentração em função do ponto de ebulição fornecidas pelo usuário ou, alternativamente, com as correlações padrão de Gary, Handwerk & Kaiser . Os metais e o CCR se concentram no resíduo de acordo com


<a id="eq:cdu_contam"></a>

\[
x_k^{\mathrm{cont}} = f_{\mathrm{cont}}(T_{b,k})\tag{3}
\]


com uma etapa de fechamento do balanço de massa que renormaliza a distribuição para que a massa total de contaminantes em todos os produtos seja igual à da carga.

#### Reator de hidrodessulfurização (HDS)

##### Visão geral {#visão-geral-37}

O modelo **Reator HDS Shortcut** (*Shortcut HDS*) representa um reator de hidrotratamento de leito fixo que opera com cargas de destilados médios. A conversão de enxofre segue uma expressão cinética de lei de potência de ordem $n$ com dependência explícita da pressão parcial de hidrogênio , avaliada na velocidade espacial horária do líquido (LHSV). A remoção de nitrogênio pode ser calculada opcionalmente com uma lei de Arrhenius independente.

##### Topologia das correntes {#topologia-das-correntes-7}







| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Feed In | Entrada (matéria) | Carga de hidrocarbonetos |
| H$_2$ Make-up | Entrada (matéria) | Alimentação de hidrogênio |
| Product Out | Saída (matéria) | Hidrocarboneto dessulfurizado |
| Sour Gas Out | Saída (matéria) | H$_2$S + NH$_3$ + H$_2$ não reagido |



##### Cinética

A taxa pseudo-homogênea de conversão de enxofre é


<a id="eq:hds_rate"></a>

\[
r_{\mathrm{S}} = k(T)\, C_{\mathrm{S}}^{\,n}\, P_{\mathrm{H_2}}^{\,m}\tag{4}
\]


com


<a id="eq:hds_arrhenius"></a>

\[
k(T) = k_0\, \exp\!\left(-\frac{E_a}{R T}\right)\tag{5}
\]


onde $n$ é a ordem de reação em relação ao enxofre (tipicamente 1.5–2), $m$ é a ordem em relação à pressão parcial de hidrogênio, $k_0$ é o fator pré-exponencial, $E_a$ é a energia de ativação aparente, $T$ é a temperatura do reator e $C_{\mathrm{S}}$ é a concentração mássica de enxofre na fase líquida.

A integração de [4](#eq:hds_rate) ao longo do tempo de residência no reator $\tau = 1/\mathrm{LHSV}$ para $n \ne 1$ fornece a conversão de enxofre:


<a id="eq:hds_conversion"></a>

\[
X_{\mathrm{S}} = 1 - \left[\,1 + (n-1)\, k\, P_{\mathrm{H_2}}^m
          \, C_{\mathrm{S,0}}^{\,n-1}\, \tau\,\right]^{-1/(n-1)}\tag{6}
\]


O enxofre mercaptídico é removido em uma fração especificada pelo usuário $X_{\mathrm{RSH}}$, e o enxofre removido é adicionado à corrente de gás ácido como H$_2$S.

##### Balanço de hidrogênio

O consumo químico de hidrogênio é proporcional à massa de enxofre e (opcionalmente) de nitrogênio removidos:


<a id="eq:hds_h2cons"></a>

\[
\dot n_{\mathrm{H_2}}^{\mathrm{chem}}
        = \alpha_{\mathrm{S}}\, \dot m_{\mathrm{S,rem}}
        + \alpha_{\mathrm{N}}\, \dot m_{\mathrm{N,rem}}\tag{7}
\]


com os coeficientes estequiométricos $\alpha_{\mathrm{S}}$ (mol H$_2$ / kg S) e $\alpha_{\mathrm{N}}$ (mol H$_2$ / kg N).

#### Unidade de craqueamento catalítico fluido (FCC)

##### Visão geral {#visão-geral-38}

A **Unidade de FCC Shortcut** (*Shortcut FCC*) oferece dois métodos de rendimento: uma *tabela de rendimentos* empírica ajustada pela qualidade da carga (CCR) e um modelo *cinético de Weekman* simplificado de três lumps . A unidade modela o par riser/regenerador agrupado como um único volume de conversão que opera a temperatura, pressão e razão catalisador/óleo especificadas.

##### Topologia das correntes {#topologia-das-correntes-8}







| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Feed In | Entrada (matéria) | Carga de VGO / gasóleo |
| Dry Gas | Saída (matéria) | Gás craqueado C$_2^-$ |
| LPG | Saída (matéria) | Corte C$_3$–C$_4$ rico em olefinas |
| Gasoline | Saída (matéria) | Gasolina de FCC (faixa da nafta) |
| LCO | Saída (matéria) | Óleo leve de reciclo |
| Slurry | Saída (matéria) | Óleo pesado de reciclo / slurry |
| Flue Gas | Saída (matéria) | Efluente do regenerador (CO$_2$, O$_2$, N$_2$) |



##### Cinética de três lumps de Weekman

A formulação clássica de três lumps de Weekman & Nace acompanha o gasóleo ($A$), a gasolina ($B$) e o coque+gás ($C$):


<a id="eq:fcc_lumps"></a>

\[
\begin{align}
    A \xrightarrow{k_1} B, \qquad
    A \xrightarrow{k_3} C, \qquad
    B \xrightarrow{k_2} C
    \tag{8}
\end{align}
\]


Supondo craqueamento de segunda ordem do gasóleo e sobrecraqueamento de primeira ordem da gasolina, os balanços dos lumps ao longo do riser são


<a id="eq:fcc_odes"></a>

\[
\begin{align}
    \frac{\mathrm d A}{\mathrm d\tau} &= -(k_1 + k_3)\, A^2 \\
    \frac{\mathrm d B}{\mathrm d\tau} &= k_1\, A^2 - k_2\, B
    \tag{9}
\end{align}
\]


onde $\tau$ é o tempo de residência no riser. Todas as constantes de taxa são moduladas por uma função de desativação do catalisador $\phi(t_c)$ que depende do tempo de exposição do catalisador $t_c$ . A conversão $X = 1 - A/A_0$ é obtida por integração explícita.

##### Método da tabela de rendimentos

Quando o método *Slate* é selecionado, os rendimentos dos produtos $Y_i^0$ em um CCR de referência são tabelados e corrigidos pelo CCR da carga de acordo com


<a id="eq:fcc_cokeccr"></a>

\[
Y_{\mathrm{coke}} = Y_{\mathrm{coke}}^0 + \beta_{\mathrm{CCR}}
                        \left(\mathrm{CCR}_{\mathrm{feed}}
                            - \mathrm{CCR}_{\mathrm{ref}}\right)\tag{10}
\]


e todos os outros rendimentos são rebalanceados para fechar o balanço de massa.

##### Calor liberado no regenerador

A carga térmica de combustão do coque no regenerador é


<a id="eq:fcc_regenduty"></a>

\[
\dot Q_{\mathrm{regen}} = \dot m_{\mathrm{coke}}\,
                              \Delta H_{\mathrm{coke}}^{\mathrm{comb}}\tag{11}
\]


com $\Delta H_{\mathrm{coke}}^{\mathrm{comb}}$ um calor de combustão do coque editável pelo usuário (padrão 32 500 kJ kg$^{-1}$).

#### Hidrocraqueamento (HCR)

##### Visão geral {#visão-geral-39}

O **Hidrocraqueamento Shortcut** (*Shortcut HCR*) converte VGO / resíduo atmosférico em frações leves, nafta, querosene, diesel e óleo não convertido (UCO) de acordo com uma conversão alvo e uma tabela de rendimentos que é ajustada conforme a conversão se afasta do ponto de referência. O consumo de hidrogênio é derivado da conversão e do calor de reação.

##### Topologia das correntes {#topologia-das-correntes-9}







| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Feed In | Entrada (matéria) | Carga de VGO / DAO |
| H$_2$ Make-up | Entrada (matéria) | Hidrogênio |
| Frações Leves (*Light Ends*) | Saída (matéria) | C$_1$–C$_4$ |
| Naphtha | Saída (matéria) | C$_5$–C$_{11}$ |
| Kerosene | Saída (matéria) | C$_{11}$–C$_{14}$ |
| Diesel | Saída (matéria) | C$_{14}$–C$_{20}$ |
| UCO | Saída (matéria) | Óleo não convertido |
| Sour Gas | Saída (matéria) | H$_2$S + NH$_3$ + H$_2$ não reagido |



##### Modelo de rendimentos

Na conversão alvo $X$, o rendimento de cada corte leve é


<a id="eq:hcr_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
         \left( 1 + \gamma_i \left( X - X_{\mathrm{base}} \right) \right)\tag{12}
\]


onde $Y_i^{\mathrm{base}}$ é o rendimento tabelado na conversão de referência $X_{\mathrm{base}}$ e $\gamma_i$ é a sensibilidade à conversão. O rendimento de UCO é obtido pelo fechamento do balanço de massa. O enxofre e o nitrogênio são removidos em frações especificadas pelo usuário $X_{\mathrm{S}}$ e $X_{\mathrm{N}}$, e a massa removida é reportada como H$_2$S e NH$_3$.

##### Calor de reação

A exotermia líquida do reator é


<a id="eq:hcr_duty"></a>

\[
\dot Q_{\mathrm{rxn}} = - \dot m_{\mathrm{feed}}\, X\,
                              \Delta H_{\mathrm{conv}}\tag{13}
\]


com $\Delta H_{\mathrm{conv}}$ a entalpia liberada por kg de gasóleo convertido.

#### Coqueamento retardado

##### Visão geral {#visão-geral-40}

O **Coqueamento Retardado Shortcut** (*Shortcut Coker*) modela um tambor de coqueamento retardado a uma temperatura de saída do forno e uma pressão do tambor especificadas. Os rendimentos dos produtos são calculados por correlações empíricas baseadas no CCR no estilo de Gary, Handwerk & Kaiser, com partição explícita do gás seco a partir do gás total e do LGO a partir do gasóleo total.

##### Topologia das correntes {#topologia-das-correntes-10}







| **Porta** | **Sentido**       | **Descrição**              |
|:----------|:------------------|:---------------------------|
| Feed In   | Entrada (matéria) | Resíduo de vácuo           |
| Dry Gas   | Saída (matéria)   | C$_2^-$                  |
| LPG       | Saída (matéria)   | C$_3$–C$_4$            |
| Naphtha   | Saída (matéria)   | Nafta de coqueamento       |
| LGO       | Saída (matéria)   | Gasóleo leve               |
| HGO       | Saída (matéria)   | Gasóleo pesado             |
| Coke Out  | Saída (matéria)   | Coque de petróleo (sólido) |



##### Correlações de rendimento

O rendimento de coque é uma função linear do resíduo de carbono Conradson (CCR) da carga:


<a id="eq:coker_cokeyield"></a>

\[
Y_{\mathrm{coke}} = f_{\mathrm{coke}}\,\mathrm{CCR}_{\mathrm{feed}}\tag{14}
\]


O gás total e a nafta total são expressos como


<a id="eq:coker_gasnph"></a>

\[
\begin{align}
    Y_{\mathrm{gas}} &= a_{\mathrm{gas}}
                     + b_{\mathrm{gas}}\,\mathrm{CCR}_{\mathrm{feed}} \\
    Y_{\mathrm{nph}} &= a_{\mathrm{nph}}
                     + b_{\mathrm{nph}}\,\mathrm{CCR}_{\mathrm{feed}}
    \tag{15}
\end{align}
\]


O gás total é dividido em gás seco e GLP por meio da fração $\phi_{\mathrm{dg}}$; o gasóleo total (obtido pelo fechamento do balanço de massa) é dividido em LGO e HGO por meio de $\phi_{\mathrm{LGO}}$. Os metais (Ni, V, Fe) se concentram quantitativamente no coque. A carga térmica do forno é $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$.

#### Reformador catalítico

##### Visão geral {#visão-geral-41}

O **Reformador Catalítico Shortcut** (*Shortcut Reformer*) modela um reformador catalítico de leito fixo que opera com carga de nafta pesada. Os rendimentos dos produtos (H$_2$, frações leves, reformado) dependem da severidade RON alvo; os coeficientes de sensibilidade ao RON permitem que o usuário calibre o modelo para uma geração específica de catalisador (semirregenerativo, cíclico ou CCR).

##### Topologia das correntes {#topologia-das-correntes-11}







| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Feed In | Entrada (matéria) | Nafta pesada hidrotratada |
| H$_2$ Rich | Saída (matéria) | Produção líquida de hidrogênio gasoso |
| Frações Leves (*Light Ends*) | Saída (matéria) | C$_1$–C$_4$ |
| Reformate | Saída (matéria) | Produto aromático de alta octanagem |



##### Correlação entre rendimento e severidade

Seja $R$ o RON alvo do reformado e $R_{\mathrm{base}}$ a severidade de referência. Os rendimentos dos produtos são


<a id="eq:reformer_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
        + s_i\,(R - R_{\mathrm{base}}),\qquad i \in \{\mathrm{H_2, LE, Reformate}\}\tag{16}
\]


onde $s_i$ é a sensibilidade ao RON (tipicamente $s_{\mathrm{H_2}}>0$, $s_{\mathrm{LE}}>0$, $s_{\mathrm{Reformate}}<0$). A carga térmica do forno é $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$.

#### Tratamento com amina

##### Visão geral {#visão-geral-42}

O **Tratamento com Amina Shortcut** (*Shortcut Amine Treater*) separa H$_2$S e CO$_2$ de um gás ácido usando um solvente aquoso de alcanolamina. Em vez de resolver o equilíbrio líquido–vapor do sistema reativo H$_2$S/CO$_2$/amina, a unidade usa frações de remoção especificadas pelo usuário, calibradas com simulações rigorosas de colunas ou com dados de operação.

##### Topologia das correntes {#topologia-das-correntes-12}







| **Porta**   | **Sentido**       | **Descrição**                              |
|:------------|:------------------|:-------------------------------------------|
| Sour Gas In | Entrada (matéria) | Gás contendo H$_2$S/CO$_2$             |
| Sweet Gas   | Saída (matéria)   | Gás tratado                                |
| Acid Gas    | Saída (matéria)   | Topo da regeneradora (H$_2$S + CO$_2$) |



##### Remoção de componentes

Para cada componente de gás ácido $i \in \{\mathrm{H_2S, CO_2}\}$,


<a id="eq:amine_removal"></a>

\[
\begin{align}
    \dot n_{i}^{\mathrm{acid}} &= X_i^{\mathrm{rem}}\,
                                  \dot n_{i}^{\mathrm{feed}}\\
    \dot n_{i}^{\mathrm{sweet}} &= (1 - X_i^{\mathrm{rem}})\,
                                   \dot n_{i}^{\mathrm{feed}}
    \tag{17}
\end{align}
\]


Um pequeno arraste de hidrocarbonetos $\phi_{\mathrm{HC}}$ (fração molar dos hidrocarbonetos do gás tratado) é coabsorvido e vai para a corrente de gás ácido. A vazão de circulação de amina é calculada a partir de


<a id="eq:amine_circ"></a>

\[
\dot V_{\mathrm{amine}} = \lambda\, \dot n_{\mathrm{H_2S}}^{\mathrm{acid}}\tag{18}
\]


onde $\lambda$ é a circulação de amina especificada pelo usuário (L de solução de amina por mol de H$_2$S absorvido, tipicamente 25–50 para MDEA).

#### Unidade de recuperação de enxofre Claus

##### Visão geral {#visão-geral-43}

A **URE Claus Shortcut** (*Shortcut Claus*) modela uma URE Claus modificada de dois ou três estágios como um reator de conversão agrupado. A unidade recebe gás ácido (H$_2$S + CO$_2$, tipicamente da regeneradora de amina) e converte H$_2$S em enxofre elementar a uma fração de recuperação especificada que reflete as limitações globais de equilíbrio + cinéticas dos reatores e condensadores Claus.

##### Topologia das correntes {#topologia-das-correntes-13}







| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Acid Gas In | Entrada (matéria) | Carga rica em H$_2$S |
| Sulfur Out | Saída (matéria) | Enxofre elementar (substituto S$_n$) |
| Tail Gas Out | Saída (matéria) | H$_2$S + SO$_2$ não convertidos + inertes |
| Calor Residual (*Waste Heat*) | Saída (energia) | Carga térmica do gerador de vapor |



##### Estequiometria da reação

A reação Claus global é


<a id="eq:claus_overall"></a>

\[
3\,\mathrm{H_2S} + \tfrac{3}{2}\,\mathrm{O_2}
        \rightarrow \tfrac{3}{n}\,\mathrm{S}_n + 3\,\mathrm{H_2O}\tag{19}
\]


Os mols de H$_2$S que reagem são


<a id="eq:claus_hsrxn"></a>

\[
\dot n_{\mathrm{H_2S}}^{\mathrm{rxn}} = X_{\mathrm{rec}}\,
                                            \dot n_{\mathrm{H_2S}}^{\mathrm{feed}}\tag{20}
\]


onde $X_{\mathrm{rec}}$ é a fração de recuperação de enxofre (tipicamente 0.95–0.99). O enxofre produzido é reportado com um substituto de enxofre elementar escolhido pelo usuário (padrão S$_1$).

##### Calor residual

A reação libera um calor ajustável pelo usuário por mol de H$_2$S que reage $\Delta H_{\mathrm{rxn}}$ (padrão 220 kJ/mol):


<a id="eq:claus_whb"></a>

\[
\dot Q_{\mathrm{WHB}} = \dot n_{\mathrm{H_2S}}^{\mathrm{rxn}}\,
                             \Delta H_{\mathrm{rxn}}\tag{21}
\]


#### Misturador de produtos

##### Visão geral {#visão-geral-44}

O **Misturador de Produtos Shortcut** (*Product Blender*) reúne várias entradas de corrente de matéria em uma única saída, agregando massa, energia, composição e carga de contaminantes. Ele é usado com mais frequência a montante de um tanque de armazenamento ou para formar uma carga combinada de off-site em fechamentos de fluxograma de TEA/LCA.

##### Topologia das correntes {#topologia-das-correntes-14}

O misturador tem um número variável de portas de entrada ($n_{\mathrm{inlets}} \ge 2$) e uma única saída.

##### Equações de mistura

A massa e a entalpia de saída seguem uma conservação simples:


<a id="eq:blender_mass"></a>

\[
\begin{align}
    \dot m_{\mathrm{out}} &= \sum_{j=1}^{n_{\mathrm{inlets}}} \dot m_j \\
    \dot H_{\mathrm{out}} &= \sum_{j=1}^{n_{\mathrm{inlets}}} \dot H_j
    \tag{22}
\end{align}
\]


A pressão de saída é, conforme a opção,


<a id="eq:blender_pressure"></a>

\[
\begin{align}
    P_{\mathrm{out}} &= \min_{j}\, P_j
        \qquad\text{(mode \textit{Min}, conservative)} \\
    P_{\mathrm{out}} &= \frac{\sum_j \dot m_j\, P_j}{\sum_j \dot m_j}
        \qquad\text{(mode \textit{Average}, mass-weighted)}
    \tag{23}
\end{align}
\]


A temperatura de saída é a média das temperaturas de entrada ponderada pela vazão mássica. As concentrações de contaminantes do pool são ponderadas pela massa:


<a id="eq:blender_contam"></a>

\[
x_{\mathrm{out}}^{\mathrm{cont}}
        = \frac{\displaystyle\sum_{j} \dot m_j\, x_j^{\mathrm{cont}}}
               {\displaystyle\sum_{j} \dot m_j}\tag{24}
\]


##### Mistura de octanagem e RVP

Quando um pool de gasolina é misturado, o misturador também pode estimar as octanagens e a pressão de vapor Reid (RVP) do produto a partir de valores por entrada, segundo as correlações de Gary e Handwerk (capítulo 12). Cada entrada $j$ tem uma octanagem de pesquisa $r_j$, uma octanagem motor $m_j$, uma RVP e os teores de olefinas e aromáticos $O_j$, $A_j$ (% vol). Os valores são lidos das propriedades extras da corrente de entrada (`RON`, `MON`, `RVP` em Pa, `OlefinsVolPct`, `AromaticsVolPct`) quando existem e, caso contrário, da configuração por porta. Se uma entrada não tiver um valor, ela fica fora dessa mistura, e a parcela do pool que ela representa é reportada como não coberta. Quando o MON não é informado, assume-se $m_j = r_j$. Quando o teor de aromáticos não é informado e a entrada tem dados PNA, a fração mássica de aromáticos da carga é usada.

As frações de mistura $f_j$ são as vazões volumétricas das entradas nas condições da corrente (base *Volume*, o padrão) ou as vazões mássicas das entradas (base *Mássica* (*Mass*)); a base volumétrica passa para a base mássica quando a vazão volumétrica não está disponível. Com as barras indicando médias ponderadas pelas frações, $\bar r = \sum_j f_j r_j$, $\bar m = \sum_j f_j m_j$, $\overline{rs} = \sum_j f_j r_j s_j$ e assim por diante, onde $s_j = r_j - m_j$ é a sensibilidade, os métodos de octanagem são:

- *Linear*: $R = \bar r$, $M = \bar m$.

- *Ethyl* (método de interação Ethyl RT-70):


<a id="eq:blender_ethyl"></a>

\[
\begin{align}
          R &= \bar r + a_1 \left(\bar r\,\bar s - \overline{rs}\right)
                      + a_2 \left(\bar O^2 - \overline{O^2}\right)
                      + a_3 \left(\bar A^2 - \overline{A^2}\right) \
          M &= \bar m + b_1 \left(\bar m\,\bar s - \overline{ms}\right)
                      + b_2 \left(\bar O^2 - \overline{O^2}\right)
                      + b_3 \left[\frac{\bar A^2 - \overline{A^2}}{100}\right]^2
          \tag{25}
  \end{align}
\]


  com $a_1 = 0.03324$, $a_2 = 0.00085$, $a_3 = 0$, $b_1 = 0.04285$, $b_2 = 0.00066$ e $b_3 = -0.00632$.

- *User Coefficients*: equação [25](#eq:blender_ethyl) com os seis coeficientes informados pelo usuário (o padrão é o conjunto publicado).

O índice antidetonante $(R + M)/2$, a sensibilidade $R - M$ e as médias lineares são reportados junto com os valores da mistura.

Os métodos de RVP são *Linear*, $\mathrm{RVP} = \sum_j f_j\,
\mathrm{RVP}_j$, e *Chevron Index*, que mistura linearmente o índice de mistura Chevron $\mathrm{RVPBI} = \mathrm{RVP}^{1.25}$:


<a id="eq:blender_rvp"></a>

\[
\mathrm{RVP}_{\mathrm{blend}}
        = \left(\sum_j f_j\, \mathrm{RVP}_j^{1.25}\right)^{1/1.25}\tag{26}
\]


A lei de potência é invariante à escala, de modo que a unidade de pressão não importa.

O RON, o MON, as olefinas, os aromáticos e a RVP da mistura são gravados nas propriedades extras da corrente de saída com as mesmas chaves, de modo que um misturador a jusante os utiliza automaticamente.

#### Unidade de isomerização

##### Visão geral {#visão-geral-45}

A **Unidade de Isomerização Shortcut** (*Shortcut Isomerization*) converte nafta leve de destilação direta (C$_5$–C$_6$) em um isomerizado de alta octanagem por meio do rearranjo de $n$-parafinas em isoparafinas sobre um catalisador de Pt/Al$_2$O$_3$-Cl ou zeolítico. Os rendimentos são parametrizados em função do ganho de octanagem entre o RON da carga e o RON do isomerizado.

##### Topologia das correntes {#topologia-das-correntes-15}







| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Feed In | Entrada (matéria) | Nafta leve de destilação direta |
| Isomerate | Saída (matéria) | Produto iC$_5$/iC$_6$ de alta octanagem |
| Frações Leves (*Light Ends*) | Saída (matéria) | Subprodutos C$_1$–C$_4$ |



##### Modelo de rendimentos

Sejam $R_{\mathrm{iso}}$ e $R_{\mathrm{feed}}$ o RON do isomerizado e o RON da carga. Os rendimentos são


<a id="eq:isom_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
        + s_i\,(R_{\mathrm{iso}} - R_{\mathrm{feed}}),\qquad i \in
        \{\mathrm{Isomerate, LightEnds}\}\tag{27}
\]


A carga térmica do forno é $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$. O enxofre e o nitrogênio da carga se distribuem entre os produtos de acordo com frações especificadas pelo usuário ($\mathrm{SFrac}_{\mathrm{iso}}$, $\mathrm{SFrac}_{\mathrm{LE}}$, $\mathrm{NFrac}_{\mathrm{iso}}$, $\mathrm{NFrac}_{\mathrm{LE}}$).

#### Unidade de alquilação

##### Visão geral {#visão-geral-46}

A **Unidade de Alquilação Shortcut** (*Shortcut Alkylation*) modela a alquilação de isobutano catalisada por ácido com olefinas leves (propeno e butenos) para produzir um alquilado de alta octanagem e baixo teor de enxofre. O modelo é um cálculo agrupado de rendimento por conversão de olefinas a temperatura do reator, pressão, razão molar iC$_4$/olefina e conversão de olefinas especificadas.

##### Topologia das correntes {#topologia-das-correntes-16}







| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Olefin Feed | Entrada (matéria) | Corte de propeno / buteno |
| iC$_4$ Feed | Entrada (matéria) | Isobutano (novo + reciclo) |
| Alkylate | Saída (matéria) | Alquilado de alta octanagem |
| Purge | Saída (matéria) | Purga de nC$_4$ + frações pesadas |
| Cooler Duty | Saída (energia) | Carga térmica de remoção de calor do reator |



##### Rendimento e carga térmica

Seja $\dot m_{\mathrm{ol}}$ a vazão mássica de olefinas e $X_{\mathrm{ol}}$ a conversão de olefinas. A massa de alquilado é


<a id="eq:alk_mass"></a>

\[
\dot m_{\mathrm{alk}} = y_{\mathrm{alk}}\, X_{\mathrm{ol}}\,
                            \dot m_{\mathrm{ol}}\tag{28}
\]


onde $y_{\mathrm{alk}}$ (tipicamente 1.7–2.2) é o rendimento de alquilado por kg de olefina que reage. As olefinas não reagidas, mais todo o nC$_4$ que vai para a purga, formam a corrente de purga. A exotermia do reator é


<a id="eq:alk_duty"></a>

\[
\dot Q_{\mathrm{cool}} = -\, X_{\mathrm{ol}}\, \dot m_{\mathrm{ol}}\,
                              \Delta H_{\mathrm{alk}}\tag{29}
\]


com $\Delta H_{\mathrm{alk}}$ o calor liberado por kg de olefina que reage (tipicamente 1350–1500 kJ kg$^{-1}$).

#### Vetor comum de contaminantes

Todos os blocos de refino acima transportam e atualizam um **vetor comum de contaminantes** que acompanha cada corrente de matéria:







| **Propriedade**                | **Símbolo**           | **Unidade** |
|:-------------------------------|:----------------------|:------------|
| Enxofre total                  | $x_{\mathrm{S}}$    | wt%         |
| Nitrogênio total               | $x_{\mathrm{N}}$    | wt%         |
| Enxofre mercaptídico           | $x_{\mathrm{RSH}}$  | wt%         |
| Níquel                         | $x_{\mathrm{Ni}}$   | ppm mássico |
| Vanádio                        | $x_{\mathrm{V}}$    | ppm mássico |
| Ferro                          | $x_{\mathrm{Fe}}$   | ppm mássico |
| Carbono Conradson              | $x_{\mathrm{CCR}}$  | wt%         |
| Asfaltenos (insol. em C$_7$) | $x_{\mathrm{asph}}$ | wt%         |
| Número de acidez total         | $\mathrm{TAN}$      | mg KOH/g    |



Em qualquer operação unitária, o vetor de contaminantes da corrente de saída é calculado por partição ponderada pela massa, com frações de divisão padrão ou editáveis pelo usuário; os contaminantes removidos (por exemplo, o enxofre que vai para H$_2$S) são convertidos no substituto molecular correspondente e reportados na corrente de subproduto.

#### Modulação de rendimentos sensível ao PNA {#sec:refining_pna}

Além do vetor de contaminantes, cada pseudocomponente pode ter uma tripla de composição parafinas / naftênicos / aromáticos (PNA) $(x_{\mathrm{P}}, x_{\mathrm{N}}, x_{\mathrm{A}})$ estimada no momento da caracterização a partir da curva TBP e da SG global (veja a seção de caracterização de petróleo) ou definida pelo usuário. A composição PNA média da carga é agregada como uma média ponderada pela massa sobre os pseudocomponentes da carga que têm uma tripla PNA definida:


<a id="eq:pna_agg"></a>

\[
\bar{x}_{i} \;=\;
        \frac{\displaystyle\sum_{c \in \mathcal{C}_{\mathrm{PF}}}
              \dot m_{c}\, x_{i,c}}
             {\displaystyle\sum_{c \in \mathcal{C}_{\mathrm{PF}}} \dot m_{c}},
        \qquad i \in \{\mathrm{P}, \mathrm{N}, \mathrm{A}\}\tag{30}
\]


onde $\mathcal{C}_{\mathrm{PF}}$ é o conjunto de pseudocomponentes de frações de petróleo para os quais pelo menos um de $x_{\mathrm{P}},\,x_{\mathrm{N}},\,
x_{\mathrm{A}}$ está definido. Quando $\mathcal{C}_{\mathrm{PF}} = \varnothing$, o mecanismo PNA fica inativo e são usados os rendimentos padrão (independentes do PNA). As triplas são renormalizadas para somar um antes do uso. A tripla PNA da carga é reportada por toda operação unitária sensível ao PNA (propriedades de saída `Feed xP`, `Feed xN`, `Feed xA`).

Cada unidade sensível ao PNA aplica uma modulação multiplicativa da forma


<a id="eq:pna_mod"></a>

\[
y'_{j} \;=\; y_{j}\,\bigl(1 + \alpha_{j}\,(\bar{x}_{i} - \bar{x}^{\mathrm{ref}}_{i})\bigr),
    \qquad
    \bar{x}^{\mathrm{ref}}_{i} \;\text{user-configurable}\tag{31}
\]


a um rendimento ou consumo base $y_{j}$ (com o conjunto de rendimentos modulados renormalizado quando $j$ indexa uma tabela completa de produtos). O coeficiente de sensibilidade $\alpha_{j}$ e a fração PNA de referência $\bar{x}^{\mathrm{ref}}_{i}$ são parâmetros de configuração específicos de cada unidade. O comportamento de cada bloco em função do PNA está resumido abaixo:







| **Unidade** | **Efeito do PNA da carga** |
|:---|:---|
| Reformador | Os rendimentos de H$_2$ e de frações leves variam com $(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}})$, de modo que as naftas ricas em parafinas sofrem desidrociclização a aromáticos e liberam H$_2$ e gás. |
| Isomerização | Os aromáticos são inertes na isomerização de C$_5$/C$_6$; uma fração de aromáticos acima de $\bar{x}^{\mathrm{ref}}_{\mathrm{A}}$ penaliza linearmente o rendimento de isomerizado e aumenta o arraste de frações leves. |
| FCC | A conversão alvo no riser é multiplicada por $(1 + \alpha_{X}(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}}))$ (gasóleos ricos em parafinas craqueiam com mais facilidade); o rendimento de coque recebe um acréscimo de $(1 + \alpha_{\mathrm{coke}}(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}}))$ sobre a base dada pelo CCR. |
| HCR | A conversão por passe é acelerada pelas parafinas por meio de $(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}})$; o consumo químico de H$_2$ por kg de carga é acelerado pelos aromáticos por meio de $(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}})$ para levar em conta a saturação dos anéis. |
| HDS | Um termo de saturação de aromáticos soma $\dot m_{\mathrm{feed}}\,\bar{x}_{\mathrm{A}}\,f_{\mathrm{sat}}\,(\mathrm{H}_2/\mathrm{kg~Ar})$ à demanda de hidrogênio calculada pela cinética de HDS/HDN do enxofre/nitrogênio. |
| Coqueamento | O rendimento de coque é aumentado por $(1 + \alpha_{\mathrm{coke}}(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}}))$ além da âncora do CCR; os rendimentos de gás e nafta são aumentados por $(1 + \alpha_{\mathrm{gas}}(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}}))$. Os rendimentos são renormalizados para que $\sum_j y_j + y_{\mathrm{coke}} = 1$. |



A sensibilidade ao PNA pode ser desativada em cada unidade por meio da opção `UseFeedPNA`; ela também fica inativa sempre que a carga não tem dados PNA associados, o que torna a correlação estritamente aditiva em relação às tabelas de rendimentos base.

#### Hipóteses e limitações comuns

1.  **Estado estacionário.** Todos os blocos são resolvidos como modelos de conservação em estado estacionário; os efeitos de inventário dinâmico e de partida não são capturados.

2.  **Volume de conversão agrupado.** Os reatores são tratados como um único lump; os perfis de temperatura, pressão ou composição dentro do reator não são resolvidos. A LHSV e o tempo de residência entram apenas pelo seu efeito integrado na conversão global.

3.  **Base de pseudocomponentes.** As correntes de carga são caracterizadas pelo mecanismo padrão de pseudocomponentes do DWSIM; a precisão do modelo depende, portanto, da qualidade do ensaio da carga (curva TBP, enxofre global, nitrogênio, CCR, metais).

4.  **Sem ELV detalhado para sistemas reativos.** Os sistemas reativos (Amina, Claus) são modelados por frações de remoção / recuperação calibradas pelo usuário, e não por ELV reativo rigoroso. Isso é adequado para o projeto conceitual, mas deve ser verificado com simulações rigorosas de colunas/reatores antes da engenharia de detalhamento.

5.  **As frações de divisão de contaminantes são dados do usuário.** Os coeficientes de partição padrão são apenas indicativos e devem ser calibrados com dados de operação de cada refinaria.

6.  **Fechamento do balanço de energia.** As exotermias / endotermias dos reatores são retornadas como correntes laterais (portas de energia ou resultados de carga térmica). O usuário é responsável por colocar as correntes de utilidades correspondentes (forno, resfriador, gerador de vapor) no fluxograma para fechar o balanço térmico global.

#### Procedimento de solução numérica

Todas as operações unitárias de refino seguem o mesmo padrão de cálculo explícito:

1.  Resolve as correntes de matéria e de energia de entrada conectadas e lê temperatura, pressão, composição e vetor de contaminantes.

2.  Inicializa a lista de pseudocomponentes a partir da coleção `SelectedCompounds` da carga.

3.  Avalia as equações de conversão / rendimento da unidade em função das condições de operação configuradas ([6](#eq:hds_conversion), [8](#eq:fcc_lumps), [12](#eq:hcr_yield), [16](#eq:reformer_yield), [20](#eq:claus_hsrxn) etc.).

4.  Distribui a massa da carga entre as correntes de saída e fecha o balanço de massa ajustando a corrente de resíduo / UCO / purga.

5.  Atualiza o vetor de contaminantes de cada saída aplicando as frações de divisão especificadas pelo usuário e contabilizando os contaminantes convertidos no reator (S $\rightarrow$ H$_2$S, N $\rightarrow$ NH$_3$, S $\rightarrow$ S$_n$).

6.  Define a temperatura e a pressão da corrente de saída; quando elas não são especificadas de forma independente, a temperatura de saída é calculada por um flash $(P, H)$ que reflete a exotermia do reator.

7.  Escreve as cargas térmicas do balanço de energia em qualquer corrente de energia de saída conectada (forno, resfriador, caldeira de recuperação de calor).

8.  Reúne os indicadores-chave de desempenho de cada unidade (conversão, severidade, recuperação, CCR, RON) no objeto de resultados para exibição no editor e para uso posterior em TEA / LCA.

Os modelos shortcut de refino não precisam de iterações; todas as equações admitem uma avaliação explícita em forma fechada ou em uma única passagem, dadas as condições das correntes de entrada e os parâmetros de configuração.

#### Fluxo de trabalho típico

1.  Monte o ensaio do petróleo adicionando pseudocomponentes a partir de uma curva TBP (veja *Characterise Crude Assay* no menu principal Ferramentas (*Tools*)) e defina as propriedades globais de contaminantes da corrente de matéria de alimentação.

2.  Coloque a *CDU Shortcut* (*Shortcut CDU*) no fluxograma e conecte a carga de petróleo; verifique se os cortes de produto fecham o balanço de massa da carga e a distribuição de contaminantes.

3.  Monte a refinaria a jusante encadeando as demais operações unitárias de refino (HDS, FCC, HCR, coqueamento, reforma, isomerização, alquilação) aos cortes da CDU, conforme o caso.

4.  Conecte um *Tratamento com Amina Shortcut* (*Amine Treater*) a qualquer corrente de gás ácido que precise de remoção de H$_2$S e envie o gás ácido para a *URE Claus Shortcut* (*Claus SRU*).

5.  Use *Misturadores de Produtos* (*Product Blenders*) para reunir correntes em pools de gasolina, diesel e óleo combustível antes da armazenagem.

6.  Revise a aba **Resultados** (*Results*) de cada unidade para ver os resumos de conversão, rendimento, severidade e vetor de contaminantes, e passe as qualidades dos pools resultantes para as extensões de TEA / LCA do DWSIM para a avaliação econômica e ambiental.

