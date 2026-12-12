# Reatores

Os modelos de reatores do DWSIM resolvem sistemas de reações químicas acoplados aos balanços de massa e de energia. Há seis tipos de reator disponíveis, e cada um deles é adequado a diferentes classes de reações e de necessidades de modelagem:

- Reator de Tanque Agitado Contínuo (CSTR) (*Continuous Stirred Tank Reactor*)

- Reator de Fluxo Pistonado (PFR) (*Plug Flow Reactor*)

- Reator de Gibbs (minimização da energia de Gibbs) (*Gibbs Minimization Reactor*)

- Reator de Equilíbrio (*Equilibrium Reactor*)

- Reator de Conversão (*Conversion Reactor*)

- Biorreator (*Bioreactor*)

Para simular um reator, o usuário precisa definir as reações químicas que vão ocorrer no reator. Isso é feito no **Gerenciador de Reações** (*Reactions Manager*), acessível pelo painel **Configurações da Simulação** (*Simulation Settings*) (Interface Clássica) ou por **Ferramentas \> Gerenciador de Reações** (*Tools \> Reaction Manager*) (Interface Multiplataforma), que é também a aba **Reações** (*Reactions*) da janela Configurações da Simulação.

As reações podem ser do tipo de Equilíbrio, de Conversão, Cinética ou Catalítica Heterogênea (*Heterogeneous Catalytic*). Uma ou mais reações são agrupadas em um Conjunto de Reações (*Reaction Set*), que é então atribuído a um bloco de reator. Um reator resolve somente as reações contidas no conjunto de reações atribuído a ele.

As reações de equilíbrio são caracterizadas por uma constante de equilíbrio $K$ . A constante de equilíbrio pode ser obtida da energia de Gibbs padrão de reação, de uma expressão definida pelo usuário (por exemplo, um polinômio da temperatura) ou como um valor numérico fixo. As reações de equilíbrio são usadas nos reatores de Equilíbrio e de Gibbs.

As reações de conversão são definidas pela conversão fracionária de um reagente base designado. A conversão pode ser um valor fixo ou uma função da temperatura do sistema. As reações de conversão são usadas exclusivamente no reator de Conversão.

As reações cinéticas são definidas por expressões de taxa (tipicamente nas formas de lei de potência ou de Arrhenius). Essas reações são aceitas pelos reatores CSTR e PFR.

No DWSIM, as reações Catalíticas Heterogêneas (*Heterogeneous Catalytic*) precisam obedecer ao mecanismo de Langmuir–Hinshelwood, em que os componentes reagem sobre a superfície de um catalisador sólido. Nesse modelo, as taxas de reação são uma função da quantidade de catalisador (ou seja, mol/kg cat.s). Essas reações são aceitas pelos reatores PFR e CSTR.

#### Reatores cinéticos

O DWSIM oferece dois modelos de reatores cinéticos para simular sistemas governados por expressões de taxa de reação: o Reator de Tanque Agitado Contínuo (CSTR) e o Reator de Fluxo Pistonado (PFR). Os dois aceitam reações cinéticas e catalíticas heterogêneas e podem operar em vários modos térmicos.

##### Visão geral {#visão-geral-21}

###### Tipos de reação disponíveis {#tipos-de-reação-disponíveis-.unnumbered}

O CSTR e o PFR aceitam os seguintes tipos de reação:

- Reações cinéticas: definidas por constantes de taxa direta e inversa e por dependências das concentrações na forma de lei de potência.

- Reações catalíticas heterogêneas: definidas por uma expressão de taxa de Langmuir–Hinshelwood (na forma numerador/denominador), com taxas proporcionais à massa de catalisador.

- Cinética por script: scripts IronPython definidos pelo usuário que retornam a taxa de reação a partir das concentrações e da temperatura.

Esses dois modelos de reator não aceitam reações de equilíbrio e de conversão; elas são tratadas pelas operações unitárias reator de Equilíbrio, reator de Gibbs e reator de Conversão.

###### Expressões da taxa de reação {#expressões-da-taxa-de-reação-.unnumbered}

###### Reações cinéticas {#reações-cinéticas-.unnumbered}

Para uma reação cinética com o componente base B, a taxa volumétrica líquida de reação é



\[
r=k_{f}\prod_{i}\bigl(C_{i}\,\alpha_{i}\bigr)^{n_{f,i}}-k_{r}\prod_{i}\bigl(C_{i}\,\alpha_{i}\bigr)^{n_{r,i}}
\]


onde $C_{i}$ é a concentração molar do componente $i$ na fase reacional (mol/m³), $alpha_{i}$ é um fator de conversão de unidades (veja Base de concentração e fatores de conversão), $n_{f,i}$ e $n_{r,i}$ são as ordens cinéticas direta e inversa, e $k_{f}$ , $k_{r}$ são as constantes de taxa direta e inversa.







Forma de Arrhenius Quando a opção Arrhenius é selecionada, a constante de taxa é calculada como





\[
k=A\exp\!\left(-\frac{E_{a}}{R\,T}\right)
\]


onde $A$ é o fator pré-exponencial, $E_{a}$ a energia de ativação (J/mol), $R$ = 8.314 J/(mol·K) a constante universal dos gases e $T$ a temperatura da reação (K).







Expressão definida pelo usuário Alternativamente, $k_{f}$ ou $k_{r}$ podem ser dados por uma expressão analítica arbitrária da temperatura $T$ , compilada e avaliada durante a execução.

Limites de temperatura Se $T<T_{min}$ ou $T>T_{max}$ (limites especificados pelo usuário), as duas constantes de taxa são definidas como zero, o que efetivamente desativa a reação fora da faixa válida.



###### Reações catalíticas heterogêneas {#reações-catalíticas-heterogêneas-.unnumbered}

Para reações que seguem o mecanismo de Langmuir–Hinshelwood, a taxa é expressa como



\[
r=\frac{f_{\text{num}}(R_{1},R_{2},\ldots,P_{1},P_{2},\ldots,T)}{f_{\text{den}}(R_{1},R_{2},\ldots,P_{1},P_{2},\ldots,T)}
\]


onde $R_{j}$ e $P_{j}$ denotam as concentrações do j-ésimo reagente e do j-ésimo produto, respectivamente, e $T$ é a temperatura. Tanto o numerador quanto o denominador são expressões analíticas fornecidas pelo usuário. As variáveis $R_{1}$ , $R_{2}$ , ... e $P_{1}$ , $P_{2}$ , ... são atribuídas na ordem em que os componentes aparecem na definição da reação.

###### Taxas de produção dos componentes {#taxas-de-produção-dos-componentes-.unnumbered}

Depois que a taxa da reação base r é determinada e convertida para unidades SI, a taxa molar de produção (ou de consumo) de cada componente i que participa da reação j é



\[
R_{i,j}=\begin{cases}
\dfrac{\nu_{i}}{|\nu_{B}|}\;r_{j}\;V_{r} & \text{(kinetic reaction)}\\[10pt]
\dfrac{\nu_{i}}{|\nu_{B}|}\;r_{j}\;W_{\text{cat}} & \text{(heterogeneous catalytic)}
\end{cases}
\]


onde $\nu_{i}$ é o coeficiente estequiométrico do componente $i$ (negativo para os reagentes, positivo para os produtos), $\nu_{B}$ é o coeficiente estequiométrico do componente base, $V_{r}$ é o volume da fase reacional (m³) e $W_{cat}$ é a massa de catalisador (kg).

###### Calor de reação {#calor-de-reação-.unnumbered}

O calor liberado ou absorvido por cada reação é calculado como



\[
\dot{Q}_{\text{rxn},j}=\Delta H_{\text{rxn},j}\;\dot{\xi}_{j}\times10^{-3}
\]


onde $\Delta H_{rxn,j}$ é o calor de reação fornecido pelo usuário (kJ/kmol) e $\xi_{j}$ é o avanço molar da reação j (mol/s). O fator $10^{-3}$ converte da base kmol para a base mol.

###### Base de concentração e fatores de conversão {#base-de-concentração-e-fatores-de-conversão-.unnumbered}

Internamente, as concentrações são sempre armazenadas como concentrações molares (mol/m³). O usuário pode, no entanto, definir as expressões de taxa de reação em outra base. O fator de conversão $\alpha_{i}$ aplicado ao componente $i$ transforma a concentração molar interna na base selecionada pelo usuário, de acordo com a tabela a seguir.



<a id="tab:convfactors"></a>



| **Base** | **Vapor** | **Líquido** | **Mistura** |
|:---|:---|:---|:---|
| Concentração molar | $1$ | $1$ | $1$ |
| Fração molar | $\dfrac{ZRT}{P}$ | $\dfrac{\bar{M}}{1000\,\rho}$ | $\dfrac{\bar{M}}{1000\,\rho}$ |
| Concentração mássica | $\dfrac{1000}{\bar{M}}$ | $\dfrac{1000}{\bar{M}}$ | $\dfrac{1000}{\bar{M}}$ |
| Fração mássica | $\dfrac{ZRT}{P}\,\dfrac{1000}{\bar{M}}$ | $\dfrac{1000\,\rho}{\bar{M}}$ | $\dfrac{1000\,\rho}{\bar{M}}$ |
| Atividade | — | $\dfrac{\gamma_i \bar{M}}{1000\,\rho}$ | — |
| Fugacidade | $\gamma_i Z R T$ | $\dfrac{\gamma_i \bar{M}\,P}{1000\,\rho}$ | $\dfrac{\gamma_i \bar{M}\,P}{1000\,\rho}$ |
| Pressão parcial | $ZRT$ | — | — |

Tabela 1: Fatores de conversão de concentração $\alpha_i$ para as diferentes bases de reação. $Z$: fator de compressibilidade; $\bar{M}$: massa molar média da fase (kg kmol$^{-1}$); $\rho$: densidade da fase (kg m$^{-3}$); $\gamma_i$: coeficiente de atividade/fugacidade do componente $i$; $P$: pressão (Pa).



###### Fases de reação e volume de reação {#fases-de-reação-e-volume-de-reação-.unnumbered}

Cada reação é atribuída a uma fase de reação, que determina o volume em que a reação ocorre e a origem das concentrações dos componentes.



<a id="tab:rxn_phases"></a>



| **Fase** | **Volume de reação $V_r$** | **Origem da concentração** |
|:---|:---|:---|
| Líquido | $\dfrac{Q_L}{Q_L + Q_S}\,V$ $\dfrac{Q_L}{Q}\,V$ | Molaridade da fase líquida |
| Vapor | $V_h$ $\dfrac{Q_V}{Q}\,V$ | Molaridade da fase vapor |
| Mistura | $V + V_h$ | $C_i = \dot{n}_i / Q$ |
| Sólido | $\dfrac{Q_S}{Q_L + Q_S}\,V$ $\dfrac{Q_S}{Q}\,V$ | $C_i = \dot{n}_{i,S} / Q_S$ |
| Vapor–Sólido | $\dfrac{Q_S}{Q_L + Q_S}\,V$ $\dfrac{Q_S}{Q}\,V$ | $C_i = (\dot{n}_{i,V} + \dot{n}_{i,S}) / (Q_V + Q_S)$ |
| Líquido–Sólido | $V$ | $C_i = (\dot{n}_{i,L} + \dot{n}_{i,S}) / (Q_L + Q_S)$ |

Tabela 2: Volume de reação $V_r$ e origem das concentrações para cada fase de reação. $V$: volume de líquido no reator; $V_h$: volume do espaço livre (headspace); $Q_L, Q_V, Q_S, Q$: vazões volumétricas de líquido, de vapor, de sólido e da mistura total.



No modo de saída única, o volume de reação é a fração do volume total do reator $V$ que cabe a cada fase (com a vazão total $Q$ como denominador). No modo de duas saídas, o volume de líquido $V$ é dividido entre o líquido e o sólido de acordo com as frações de vazão de cada um, e a reação da fase vapor ocorre no espaço livre superior $V_{h}$ .

##### Reator contínuo de tanque agitado (CSTR)

O CSTR modela um reator de mistura ideal, em que a composição e a temperatura dentro do vaso são uniformes e iguais às condições de saída. No DWSIM, a solução em estado estacionário é obtida por um algoritmo pseudotransiente que integra o balanço molar transiente no tempo até que o estado estacionário seja atingido.

###### Parâmetros de entrada {#parâmetros-de-entrada-12-.unnumbered}



<a id="tab:cstr_params"></a>



<table>
<caption>Tabela 3: Parâmetros de entrada do CSTR.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Parâmetro</strong></th>
<th style="text-align: left;"><strong>Símbolo</strong></th>
<th style="text-align: left;"><strong>Unidade</strong></th>
<th style="text-align: left;"><strong>Descrição</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Volume do reator</td>
<td style="text-align: left;"><span class="math inline">\(V\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Volume ativo de reação das fases líquida e sólida</td>
</tr>
<tr>
<td style="text-align: left;">Espaço livre superior</td>
<td style="text-align: left;"><span class="math inline">\(V_h\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Volume da fase vapor (acima do nível do líquido)</td>
</tr>
<tr>
<td style="text-align: left;">Quantidade de catalisador</td>
<td style="text-align: left;"><span class="math inline">\(W_{\text{cat}}\)</span></td>
<td style="text-align: left;">kg</td>
<td style="text-align: left;">Massa de catalisador para reações catalíticas heterogêneas</td>
</tr>
<tr>
<td style="text-align: left;">Queda de pressão</td>
<td style="text-align: left;"><span class="math inline">\(\Delta P\)</span></td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">Queda de pressão especificada no reator</td>
</tr>
<tr>
<td style="text-align: left;">Temperatura de saída</td>
<td style="text-align: left;"><span class="math inline">\(T_{\text{out}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Temperatura de saída especificada (somente no modo de temperatura de saída)</td>
</tr>
<tr>
<td style="text-align: left;">Tolerância de convergência</td>
<td style="text-align: left;"><span class="math inline">\(\varepsilon\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Critério de convergência da composição (padrão <span class="math inline">\(10^{-5}\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Máx. de iterações</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Número máximo de iterações de convergência (padrão 1000)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Somente no modo Troca Térmica (<em>Heat Exchange</em>) (veja a Seção <a href="#eq:cstr_hx" data-reference-type="ref" data-reference="eq:cstr_hx">[eq:cstr_hx]</a>)</em></td>
</tr>
<tr>
<td style="text-align: left;">CTC global (<em>Overall HTC</em>)</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coeficiente global de transferência de calor (padrão 500)</td>
</tr>
<tr>
<td style="text-align: left;">Área de troca térmica</td>
<td style="text-align: left;"><span class="math inline">\(A\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span></td>
<td style="text-align: left;">Área de troca térmica especificada pelo usuário</td>
</tr>
<tr>
<td style="text-align: left;">Temperatura de entrada do fluido de resfriamento</td>
<td style="text-align: left;"><span class="math inline">\(T_{c,\text{in}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Temperatura de entrada do fluido de resfriamento</td>
</tr>
<tr>
<td style="text-align: left;">Vazão mássica do fluido de resfriamento</td>
<td style="text-align: left;"><span class="math inline">\(\dot{m}_c\)</span></td>
<td style="text-align: left;">kg s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Vazão mássica do fluido de resfriamento (modos com <span class="math inline">\(T_c\)</span> variável)</td>
</tr>
<tr>
<td style="text-align: left;">Calor específico do fluido de resfriamento</td>
<td style="text-align: left;"><span class="math inline">\(c_{p,c}\)</span></td>
<td style="text-align: left;">J kg<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Calor específico do fluido de resfriamento (padrão 4180, água)</td>
</tr>
<tr>
<td style="text-align: left;">Sentido de escoamento do fluido de resfriamento</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Temperatura constante, cocorrente ou contracorrente</td>
</tr>
<tr>
<td style="text-align: left;">Modo de cálculo da área</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Automático pela geometria (<span class="math inline">\(A=4V/D\)</span>) ou especificado pelo usuário</td>
</tr>
<tr>
<td style="text-align: left;">Usar corrente de utilidade</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Lê as propriedades do fluido de resfriamento da corrente de matéria de utilidade conectada</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Resistência térmica da parede (opcional)</em></td>
</tr>
<tr>
<td style="text-align: left;">Usar propriedades da parede</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Ativa o cálculo da resistência da parede para <span class="math inline">\(U\)</span></td>
</tr>
<tr>
<td style="text-align: left;">Material da parede</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Aço, aço carbono, ferro fundido, aço inoxidável, PVC ou cobre</td>
</tr>
<tr>
<td style="text-align: left;">Espessura da parede</td>
<td style="text-align: left;"><span class="math inline">\(\delta_w\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Espessura da parede do reator (padrão 0.005)</td>
</tr>
<tr>
<td style="text-align: left;">CTC Interno (<em>Internal HTC</em>)</td>
<td style="text-align: left;"><span class="math inline">\(h_i\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coeficiente de transferência de calor do lado do processo (do usuário ou automático)</td>
</tr>
<tr>
<td style="text-align: left;">CTC Externo (<em>External HTC</em>)</td>
<td style="text-align: left;"><span class="math inline">\(h_o\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coeficiente de transferência de calor do lado do fluido de resfriamento (do usuário ou automático)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Cálculo automático do CTC (opcional, exige as propriedades da parede)</em></td>
</tr>
<tr>
<td style="text-align: left;">Diâmetro do impelidor</td>
<td style="text-align: left;"><span class="math inline">\(d_{imp}\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diâmetro do impelidor para <span class="math inline">\(h_i\)</span> em vaso agitado (padrão 0.05)</td>
</tr>
<tr>
<td style="text-align: left;">Rotação do impelidor</td>
<td style="text-align: left;"><span class="math inline">\(N\)</span></td>
<td style="text-align: left;">RPM</td>
<td style="text-align: left;">Velocidade de rotação do impelidor (padrão 100)</td>
</tr>
<tr>
<td style="text-align: left;">Tipo de impelidor</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Seleção do tipo de impelidor (Flat Blade, Rushton, Pitched Blade, Propeller, Anchor, Helical Ribbon); determina automaticamente a constante de Nusselt <span class="math inline">\(C\)</span></td>
</tr>
<tr>
<td style="text-align: left;">Diâmetro da camisa</td>
<td style="text-align: left;"><span class="math inline">\(D_j\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diâmetro externo da camisa anular (padrão 0.15)</td>
</tr>
<tr>
<td style="text-align: left;">Massa específica do fluido de resfriamento</td>
<td style="text-align: left;"><span class="math inline">\(\rho_c\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Massa específica do fluido de resfriamento (padrão 998, ou da corrente de utilidade)</td>
</tr>
<tr>
<td style="text-align: left;">Viscosidade do fluido de resfriamento</td>
<td style="text-align: left;"><span class="math inline">\(\mu_c\)</span></td>
<td style="text-align: left;">Pa s</td>
<td style="text-align: left;">Viscosidade dinâmica do fluido de resfriamento (padrão 0.001, ou da corrente de utilidade)</td>
</tr>
<tr>
<td style="text-align: left;">Condutividade térmica do fluido de resfriamento</td>
<td style="text-align: left;"><span class="math inline">\(k_c\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Condutividade térmica do fluido de resfriamento (padrão 0.6, ou da corrente de utilidade)</td>
</tr>
</tbody>
</table>



###### Equações do modelo {#equações-do-modelo-.unnumbered}

Em estado estacionário, o balanço molar de cada componente i no reator é



<a id="eq:cstr_balance"></a>

\[
\dot{n}_{i,\text{out}}=\dot{n}_{i,\text{in}}+\sum_{j}R_{i,j}\tag{1}
\]


em que $n_{i,in}$ e $n_{i,out}$ são as vazões molares de entrada e de saída e $R_{i,j}$ é a taxa de produção do componente $i$ na reação $j$ , dada pela expressão de taxa da reação aplicada ao volume de reação.

###### Tempo de residência {#tempo-de-residência-.unnumbered}

Os tempos de residência do líquido e do vapor são definidos como



<a id="eq:cstr_restime"></a>

\[
\tau_{L}=\frac{V}{Q_{L}+Q_{S}},\qquad\tau_{V}=\frac{V_{h}}{Q_{V}}\tag{2}
\]


No modo de saída única (quando não há uma saída de vapor separada), $tau_{L}=tau_{V}=V/Q$ .

###### Modos de operação e balanço de energia {#modos-de-operação-e-balanço-de-energia-.unnumbered}

###### Modo isotérmico {#modo-isotérmico-.unnumbered}

A temperatura do reator é mantida constante e igual à temperatura de entrada $T_{0}$ . A carga térmica necessária é



<a id="eq:cstr_iso"></a>

\[
\dot{Q}=\sum_{i}\Delta H_{f,i}^{\circ}\,M_{i}\,\frac{\dot{n}_{i,\text{out}}-\dot{n}_{i,\text{in}}}{1000}+\dot{H}_{\text{out}}-\dot{H}_{\text{in}}\tag{3}
\]


em que <span class="roman">$\Delta H_{f,i}^{\circ}$</span> é a entalpia padrão de formação a 25 °C (kJ/kmol), $M_{i}$ é a massa molar (kg/kmol) e <span class="roman">$\mathring{H}$</span> representa a vazão de entalpia (kW).

###### Modo adiabático {#modo-adiabático-.unnumbered}

Não há troca de calor com a vizinhança (Q = 0). A temperatura de saída é determinada por um flash entalpia–pressão. Em cada iteração do laço de convergência, a entalpia dos produtos é calculada a partir de



<a id="eq:cstr_adiabatic"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\dot{Q}_{\text{rxn}}\tag{4}
\]


em que $\dot{Q}_{\text{rxn}}=\sum_{j}\dot{Q}_{\text{rxn},j}$ é o calor total liberado pelas reações. Em seguida, um flash pressão–entalpia é feito para obter a nova temperatura.

###### Modo de temperatura de saída {#modo-de-temperatura-de-saída-.unnumbered}

A temperatura de saída $T_{out}$ é especificada pelo usuário. A carga térmica é calculada pela Eq.  [3](#eq:cstr_iso) , com a entalpia de saída avaliada em $T_{out}$ .

###### Modo de troca térmica {#modo-de-troca-térmica-.unnumbered}

Neste modo, o reator troca calor com um fluido de utilidade (camisa ou trocador de calor externo). A taxa de transferência de calor é calculada pela lei de resfriamento de Newton:



<a id="eq:cstr_hx"></a>

\[
\dot{Q}=U\,A\,(T_{c}-T)\tag{5}
\]


em que $U$ é o coeficiente global de transferência de calor (W/m $^{2}$ /K), $A$ é a área de troca térmica (m $^{2}$ ), $T_{c}$ é a temperatura efetiva do fluido de resfriamento e $T$ é a temperatura do reator (igual à temperatura de saída, porque o CSTR é bem misturado). A entalpia dos produtos em cada iteração passa a ser



<a id="eq:cstr_hx_balance"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\dot{Q}_{\text{rxn}}+\frac{\dot{Q}}{1000}\tag{6}
\]


Há três configurações de escoamento do fluido de resfriamento:

- **Temperatura Constante** (*Constant Temperature*): a temperatura do fluido de resfriamento é fixada em $T_{c,in}$ (por exemplo, uma utilidade em ebulição ou condensação, ou uma vazão muito grande de fluido de resfriamento).

- **Cocorrente** (*Co-current*) ou **Contracorrente** (*Counter-current*): a temperatura do fluido de resfriamento varia à medida que ele absorve ou libera calor. Como o CSTR é perfeitamente misturado (a temperatura é uniforme no lado do processo), as configurações em cocorrente e em contracorrente dão o mesmo resultado. A temperatura efetiva do fluido de resfriamento é a média aritmética:



<a id="eq:cstr_Tc_eff"></a>

\[
T_{c,\text{eff}}=\frac{T_{c,\text{in}}+T_{c,\text{out}}}{2},\qquad T_{c,\text{out}}=T_{c,\text{in}}+\frac{\dot{Q}}{\dot{m}_{c}\,c_{p,c}}\tag{7}
\]


em que $\dot{m}_{c}$ é a vazão mássica do fluido de resfriamento (kg/s) e $c_{p,c}$ é o calor específico do fluido de resfriamento (J/kg/K). A temperatura de saída do fluido de resfriamento $T_{c,out}$ é calculada iterativamente junto com a temperatura do reator.

As propriedades do fluido de resfriamento podem ser especificadas como parâmetros simples (temperatura de entrada, vazão mássica, calor específico) ou lidas de uma corrente de matéria de utilidade conectada. Quando uma corrente de utilidade é usada, as propriedades das fases da corrente determinam $c_{p,c}$ e $\dot{m}_{c}$ , e a corrente de utilidade de saída é atualizada com a temperatura de saída calculada do fluido de resfriamento.

Quando o modo de cálculo da área está definido como **Auto from Geometry**, a área de troca térmica é calculada a partir da superfície lateral do vaso cilíndrico:



<a id="eq:cstr_hx_area"></a>

\[
A=\pi\,D\,H=\frac{4\,V}{D}\tag{8}
\]


em que $D$ é o diâmetro do reator e $V$ é o volume do reator. Como alternativa, o usuário pode especificar a área diretamente.

###### Resistência térmica da parede {#resistência-térmica-da-parede-.unnumbered}

Quando **Usar Propriedades da Parede** (*Use Wall Properties*) está ativado, o coeficiente global de transferência de calor $U$ é calculado a partir das resistências individuais do filme interno, da parede do reator e do filme externo:



<a id="eq:cstr_wall_resistance"></a>

\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{\delta_{w}}{k_{w}}+\frac{1}{h_{o}}\tag{9}
\]


em que $h_{i}$ é o coeficiente de transferência de calor do lado do processo (interno), $h_{o}$ é o coeficiente de transferência de calor do lado do fluido de resfriamento (externo), $\delta_{w}$ é a espessura da parede e $k_{w}$ é a condutividade térmica da parede. A condutividade térmica da parede depende da temperatura e é determinada a partir do material de parede selecionado (com as mesmas correlações da operação unitária de tubulação). Os materiais disponíveis são Steel, Aço Carbono (*Carbon Steel*), Ferro Fundido (*Cast Iron*), Aço Inoxidável (*Stainless Steel*), PVC e Cobre Comercial (*Commercial Copper*).

###### Cálculo automático do CTC {#cálculo-automático-do-ctc-.unnumbered}

Quando as propriedades da parede estão ativadas, o DWSIM pode, opcionalmente, calcular automaticamente os coeficientes de transferência de calor interno e externo a partir das propriedades do fluido de processo e do fluido de resfriamento.

**CTC Interno (lado do processo)** (*Internal HTC*). Usa-se uma correlação de Nusselt para vasos agitados:



<a id="eq:cstr_stirred_htc"></a>

\[
\text{Nu}=C\,\text{Re}_{imp}^{2/3}\,\text{Pr}^{1/3},\qquad h_{i}=\frac{\text{Nu}\,k}{D}\tag{10}
\]


em que o número de Reynolds do impelidor é $\text{Re}_{imp}=\rho\,N\,d_{imp}^{2}/\mu$ , $N$ é a rotação do impelidor (rev/s), $d_{imp}$ é o diâmetro do impelidor, $C$ é a constante de Nusselt, que depende do impelidor (e é determinada automaticamente a partir do tipo de impelidor selecionado), e $\rho$ , $\mu$ , $k$ , $D$ são, respectivamente, a massa específica, a viscosidade e a condutividade térmica do fluido de processo e o diâmetro do reator.

**CTC Externo (lado do fluido de resfriamento)** (*External HTC*). Usa-se uma correlação de Dittus–Boelter para camisa anular:



<a id="eq:cstr_jacket_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{0.4},\qquad h_{o}=\frac{\text{Nu}\,k_{c}}{D_{h}}\tag{11}
\]


em que $D_{h}=D_{j}-D_{o}$ é o diâmetro hidráulico da camisa anular, $D_{j}$ é o diâmetro da camisa, $D_{o}=D+2\delta_{w}$ é o diâmetro externo da parede, e o número de Reynolds é calculado a partir da vazão, da massa específica e da viscosidade do fluido de resfriamento na seção transversal anular $A_{ann}=\tfrac{\pi}{4}(D_{j}^{2}-D_{o}^{2})$ . As propriedades do fluido de resfriamento (massa específica, viscosidade, condutividade térmica, calor específico) podem ser especificadas manualmente ou lidas de uma corrente de utilidade conectada.

###### Algoritmo de solução {#algoritmo-de-solução-1-.unnumbered}

Como a composição de saída depende das taxas de reação, que por sua vez dependem da composição de saída (pela hipótese de mistura perfeita), o balanço em estado estacionário (Eq.  [1](#eq:cstr_balance) ) é resolvido iterativamente com uma abordagem pseudotransiente. O algoritmo acompanha o inventário molar $N_{i}$ (mol) de cada componente dentro do reator e avança no tempo em passos discretos até que a composição atinja o estado estacionário.







Passo 1: Inicialização O inventário do reator é inicializado a partir da corrente de entrada e do tempo de residência:





<a id="eq:cstr_init"></a>

\[
N_{i}^{(0)}=\dot{n}_{i,\text{in}}\;\tau\tag{12}
\]


O passo de tempo inicial é $\Delta t=0.2\,\tau_{L}$ , e o valor de reserva de 1 s é usado quando $\tau_{L}=0$ .







Passo 2: Balanço molar Em cada iteração $k$ , as taxas de reação $R_{i}$ são avaliadas na composição e na temperatura atuais. O resíduo do balanço molar (mol/s) é





<a id="eq:cstr_residual"></a>

\[
b_{i}=\dot{n}_{i,\text{in}}+R_{i}-\dot{n}_{i,\text{out}}\tag{13}
\]








Passo 3: Passo de tempo adaptativo. O passo de tempo é redefinido como $\Delta t=0.2\,\tau_{L}$ no início de cada iteração e depois é limitado para impedir que qualquer componente seja consumido em mais de 80%:





<a id="eq:cstr_dt_limit"></a>

\[
\Delta t\leq\min_{i}\left\{ \frac{0.8\,N_{i}^{(k)}}{|b_{i}|}\;\bigg|\;b_{i}<0,\;N_{i}^{(k)}>0\right\}\tag{14}
\]


Quando o passo de tempo é redefinido a cada iteração (em vez de apenas ser reduzido), o algoritmo pode dar passos grandes quando as reações são lentas e passos pequenos quando elas são rápidas.







Passo 4: Atualização do inventário O inventário é atualizado e limitado a valores não negativos:





<a id="eq:cstr_update"></a>

\[
N_{i}^{(k+1)}=\max\!\left(0,\;N_{i}^{(k)}+b_{i}\,\Delta t\right)\tag{15}
\]


As frações molares atualizadas $y_{i}=N_{i}^{(k+1)}/\sum N_{j}^{(k+1)}$ são convertidas em frações mássicas, e as vazões molares de saída são recalculadas.







Passo 5: Amortecimento de oscilações Se o erro de composição $E^{(k)}$ aumentar em relação à iteração anterior $E^{(k-1)}$ , a solução é amortecida por uma combinação com a composição anterior:





<a id="eq:cstr_damping"></a>

\[
y_{i}^{(k+1)}\leftarrow(1-\lambda)\,y_{i}^{(k+1)}+\lambda\,y_{i}^{(k)},\qquad\lambda=\max\!\left(0.3,\;0.5^{n_{\text{osc}}}\right)\tag{16}
\]


em que $n_{osc}$ é o número de iterações consecutivas com oscilação. Isso impede que o algoritmo oscile indefinidamente entre dois estados.







Passo 6: Cálculo de flash As propriedades das correntes são atualizadas. Nos modos isotérmico e de temperatura de saída, é feito um flash temperatura–pressão. Nos modos adiabático e de troca térmica, um flash pressão–entalpia determina a nova temperatura. Para reduzir o tempo de cálculo, os cálculos de flash são pulados em algumas iterações quando a solução está longe da convergência nos modos não adiabáticos (o flash é sempre feito nos modos adiabático e de troca térmica, porque neles a temperatura é uma variável acoplada).

Passo 7: Verificação da convergência O erro de composição é





<a id="eq:cstr_comperr"></a>

\[
E^{(k)}=\sum_{i}\left|y_{i}^{(k+1)}-y_{i}^{(k)}\right|\tag{17}
\]


O laço termina quando $E^{(k)}<\epsilon$ . Nos modos adiabático e de troca térmica, aplica-se uma verificação adicional sobre a variação relativa da temperatura:



<a id="eq:cstr_temperr"></a>

\[
\frac{\left|T^{(k+1)}-T^{(k)}\right|}{T^{(k)}}<\varepsilon\tag{18}
\]


Nos modos adiabático e de troca térmica, as duas condições devem ser satisfeitas ao mesmo tempo para que o algoritmo convirja.

###### Conversões dos componentes {#conversões-dos-componentes-.unnumbered}

Após a convergência, a conversão de cada componente é calculada como



<a id="eq:cstr_conversion"></a>

\[
X_{i}=\frac{|\dot{n}_{i,\text{in}}-\dot{n}_{i,\text{out}}|}{\dot{n}_{i,\text{in}}},\qquad\dot{n}_{i,\text{in}}>0\tag{19}
\]


###### Modos de saída {#modos-de-saída-.unnumbered}

- Saída única: todas as fases saem por uma única corrente; a composição de saída é igual à composição global da mistura no reator.

- Duas saídas: o vapor sai pela saída 2; o líquido e o sólido saem pela saída 1. As reações da fase vapor ocorrem no volume do espaço livre superior V_h; as reações das fases líquida e sólida ocorrem no volume do reator V.

###### Modo dinâmico {#modo-dinâmico-5-.unnumbered}

Quando o CSTR roda em modo dinâmico, ele faz uma única iteração por passo de integração (o passo de tempo é definido pelo integrador do fluxograma). A corrente de acúmulo acompanha o conteúdo do reator ao longo do tempo, e a temperatura e a pressão são atualizadas por cálculos de flash em cada passo.

##### Reator de Fluxo Pistonado (PFR) (*Plug Flow Reactor*)

O PFR modela um reator tubular em que o fluido escoa pelo tubo sem mistura axial. A composição e a temperatura variam ao longo do comprimento do reator. As equações do modelo formam um sistema de equações diferenciais ordinárias (EDOs), que é integrado ao longo do volume do reator.

###### Parâmetros de entrada {#parâmetros-de-entrada-13-.unnumbered}



<a id="tab:pfr_params"></a>



<table>
<caption>Tabela 4: Parâmetros de entrada do PFR.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Parâmetro</strong></th>
<th style="text-align: left;"><strong>Símbolo</strong></th>
<th style="text-align: left;"><strong>Unidade</strong></th>
<th style="text-align: left;"><strong>Descrição</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Volume do reator</td>
<td style="text-align: left;"><span class="math inline">\(V\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Volume ativo total de todos os tubos</td>
</tr>
<tr>
<td style="text-align: left;">Comprimento</td>
<td style="text-align: left;"><span class="math inline">\(L\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Comprimento do tubo</td>
</tr>
<tr>
<td style="text-align: left;">Diâmetro</td>
<td style="text-align: left;"><span class="math inline">\(D\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diâmetro interno do tubo</td>
</tr>
<tr>
<td style="text-align: left;">Número de tubos</td>
<td style="text-align: left;"><span class="math inline">\(N_t\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Número de tubos em paralelo</td>
</tr>
<tr>
<td style="text-align: left;">Passo de volume</td>
<td style="text-align: left;"><span class="math inline">\(\delta V\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Passo de volume fracionário da integração (padrão 0.01)</td>
</tr>
<tr>
<td style="text-align: left;">Carga de catalisador</td>
<td style="text-align: left;"><span class="math inline">\(w_{\text{cat}}\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Massa de catalisador por unidade de volume do reator</td>
</tr>
<tr>
<td style="text-align: left;">Porosidade do catalisador</td>
<td style="text-align: left;"><span class="math inline">\(\varepsilon_b\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Porosidade do leito</td>
</tr>
<tr>
<td style="text-align: left;">Diâmetro da partícula de catalisador</td>
<td style="text-align: left;"><span class="math inline">\(d_p\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diâmetro da partícula de catalisador (para a queda de pressão)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Somente no modo Troca Térmica (<em>Heat Exchange</em>) (veja a Seção <a href="#eq:pfr_hx" data-reference-type="ref" data-reference="eq:pfr_hx">[eq:pfr_hx]</a>)</em></td>
</tr>
<tr>
<td style="text-align: left;">CTC global (<em>Overall HTC</em>)</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coeficiente global de transferência de calor (padrão 500)</td>
</tr>
<tr>
<td style="text-align: left;">Área de troca térmica</td>
<td style="text-align: left;"><span class="math inline">\(A\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span></td>
<td style="text-align: left;">Área de troca térmica especificada pelo usuário (ou automática pela geometria)</td>
</tr>
<tr>
<td style="text-align: left;">Modo de cálculo da área</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Automático pela geometria dos tubos ou especificado pelo usuário</td>
</tr>
<tr>
<td style="text-align: left;">Temperatura de entrada do fluido de resfriamento</td>
<td style="text-align: left;"><span class="math inline">\(T_{c,\text{in}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Temperatura de entrada do fluido de resfriamento</td>
</tr>
<tr>
<td style="text-align: left;">Vazão mássica do fluido de resfriamento</td>
<td style="text-align: left;"><span class="math inline">\(\dot{m}_c\)</span></td>
<td style="text-align: left;">kg s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Vazão mássica do fluido de resfriamento (modos com <span class="math inline">\(T_c\)</span> variável)</td>
</tr>
<tr>
<td style="text-align: left;">Calor específico do fluido de resfriamento</td>
<td style="text-align: left;"><span class="math inline">\(c_{p,c}\)</span></td>
<td style="text-align: left;">J kg<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Calor específico do fluido de resfriamento (padrão 4180, água)</td>
</tr>
<tr>
<td style="text-align: left;">Sentido de escoamento do fluido de resfriamento</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Temperatura constante, cocorrente ou contracorrente</td>
</tr>
<tr>
<td style="text-align: left;">Usar corrente de utilidade</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Lê as propriedades do fluido de resfriamento da corrente de matéria de utilidade conectada</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Resistência térmica da parede (opcional)</em></td>
</tr>
<tr>
<td style="text-align: left;">Usar propriedades da parede</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Ativa o cálculo da resistência da parede para <span class="math inline">\(U\)</span></td>
</tr>
<tr>
<td style="text-align: left;">Material da parede</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Aço, aço carbono, ferro fundido, aço inoxidável, PVC ou cobre</td>
</tr>
<tr>
<td style="text-align: left;">Espessura da parede</td>
<td style="text-align: left;"><span class="math inline">\(\delta_w\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Espessura da parede do tubo (padrão 0.005)</td>
</tr>
<tr>
<td style="text-align: left;">CTC Interno (<em>Internal HTC</em>)</td>
<td style="text-align: left;"><span class="math inline">\(h_i\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coeficiente de transferência de calor do lado do processo (do usuário ou automático)</td>
</tr>
<tr>
<td style="text-align: left;">CTC Externo (<em>External HTC</em>)</td>
<td style="text-align: left;"><span class="math inline">\(h_o\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coeficiente de transferência de calor do lado do fluido de resfriamento (do usuário ou automático)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Cálculo automático do CTC (opcional, exige as propriedades da parede)</em></td>
</tr>
<tr>
<td style="text-align: left;">Diâmetro da camisa</td>
<td style="text-align: left;"><span class="math inline">\(D_j\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diâmetro externo da camisa anular (padrão 0.15)</td>
</tr>
<tr>
<td style="text-align: left;">Massa específica do fluido de resfriamento</td>
<td style="text-align: left;"><span class="math inline">\(\rho_c\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Massa específica do fluido de resfriamento (padrão 998, ou da corrente de utilidade)</td>
</tr>
<tr>
<td style="text-align: left;">Viscosidade do fluido de resfriamento</td>
<td style="text-align: left;"><span class="math inline">\(\mu_c\)</span></td>
<td style="text-align: left;">Pa s</td>
<td style="text-align: left;">Viscosidade dinâmica do fluido de resfriamento (padrão 0.001, ou da corrente de utilidade)</td>
</tr>
<tr>
<td style="text-align: left;">Condutividade térmica do fluido de resfriamento</td>
<td style="text-align: left;"><span class="math inline">\(k_c\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Condutividade térmica do fluido de resfriamento (padrão 0.6, ou da corrente de utilidade)</td>
</tr>
</tbody>
</table>



A geometria do reator satisfaz



<a id="eq:pfr_geometry"></a>

\[
V=N_{t}\cdot\frac{\pi D^{2}}{4}\cdot L\tag{20}
\]


e $L$ ou $D$ pode ser calculado a partir das outras duas grandezas.

###### Equações do modelo {#equações-do-modelo-1-.unnumbered}

A vazão molar de cada componente i varia ao longo do volume do reator de acordo com



<a id="eq:pfr_ode"></a>

\[
\frac{d\dot{n}_{i}}{dV}=-R_{i}\tag{21}
\]


em que $R_{i}$ é a taxa líquida de consumo do componente $i$ (mol/(m³·s)), avaliada a partir das expressões de taxa das reações. O sistema é integrado de $V=0$ (entrada) até $V=V_{total}$ (saída).

###### Tempo de residência {#tempo-de-residência-1-.unnumbered}



<a id="eq:pfr_restime"></a>

\[
\tau=\frac{V}{Q}\tag{22}
\]


em que $Q$ é a vazão volumétrica total na entrada.

###### Modos de operação e balanço de energia {#modos-de-operação-e-balanço-de-energia-1-.unnumbered}

###### Modo isotérmico {#modo-isotérmico-1-.unnumbered}

A temperatura é constante ao longo do reator: $T(V)=T_{0}$ . A carga térmica necessária para manter essa condição é



<a id="eq:pfr_iso"></a>

\[
\dot{Q}=\sum_{i}\Delta H_{f,i}^{\circ}\,M_{i}\,\frac{\dot{n}_{i,\text{out}}-\dot{n}_{i,\text{in}}}{1000}+\dot{H}_{\text{out}}-\dot{H}_{\text{in}}\tag{23}
\]


###### Modo adiabático {#modo-adiabático-1-.unnumbered}

Não há troca de calor ( $Q=0$ ). Em cada passo de volume, a temperatura é atualizada pelo balanço de entalpia:



<a id="eq:pfr_adiabatic"></a>

\[
H_{\text{out}}(V+\Delta V)=H_{\text{in}}(V)-\Delta H_{\text{rxn}}(V)\tag{24}
\]


Um flash pressão–entalpia em cada passo fornece a nova temperatura T(V + Delta V).

###### Modo não isotérmico e não adiabático {#modo-não-isotérmico-e-não-adiabático-.unnumbered}

Uma corrente de energia externa fornece uma carga térmica $Q_{ext}$ . Em cada passo de volume, o incremento de entalpia inclui o calor externo proporcional à fração de volume:



<a id="eq:pfr_noniso"></a>

\[
H_{\text{out}}=H_{\text{in}}-\Delta H_{\text{rxn}}+\dot{Q}_{\text{ext}}\cdot\delta V\tag{25}
\]


###### Modo de temperatura de saída {#modo-de-temperatura-de-saída-1-.unnumbered}

A temperatura é interpolada linearmente de $T_{0}$ na entrada até $T_{out}$ na saída:



<a id="eq:pfr_outletT"></a>

\[
T(V)=T_{0}+(T_{\text{out}}-T_{0})\cdot\frac{V}{V_{\text{total}}}\tag{26}
\]


A carga térmica necessária é calculada após a integração, a partir do balanço global de entalpia.

###### Modo de troca térmica {#modo-de-troca-térmica-1-.unnumbered}

Neste modo, o reator troca calor com um fluido de utilidade que escoa por uma camisa ou pelo lado do casco. Em cada passo de volume $\delta V$ , a taxa local de transferência de calor é



<a id="eq:pfr_hx"></a>

\[
\delta\dot{Q}=U\,\delta A\,(T_{c}-T)\tag{27}
\]


em que $U$ é o coeficiente global de transferência de calor (W/m $^{2}$ /K), $T_{c}$ é a temperatura local do fluido de resfriamento e $T$ é a temperatura local do reator. A área local de troca térmica $\delta A$ pode ser calculada automaticamente a partir da geometria dos tubos:



<a id="eq:pfr_dA"></a>

\[
\delta A=\pi\,D\,L\,\delta V\,N_{t}\tag{28}
\]


ou como uma fração da área total especificada pelo usuário: $\delta A=A_{\text{user}}\cdot\delta V$ . O balanço de entalpia em cada passo de volume passa a ser



<a id="eq:pfr_hx_balance"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\Delta H_{\text{rxn}}+\frac{\delta\dot{Q}}{1000}\tag{29}
\]


Há três configurações de escoamento do fluido de resfriamento:

- **Temperatura Constante** (*Constant Temperature*): a temperatura do fluido de resfriamento $T_{c}$ é fixa ao longo de todo o comprimento do reator.

- **Cocorrente** (*Co-current*): o fluido de resfriamento escoa no mesmo sentido do fluido de processo. A temperatura do fluido de resfriamento é atualizada em cada passo de volume:



<a id="eq:pfr_cocurrent"></a>

\[
T_{c}(V+\delta V)=T_{c}(V)-\frac{\delta\dot{Q}}{\dot{m}_{c}\,c_{p,c}}\tag{30}
\]


- **Contracorrente** (*Counter-current*): o fluido de resfriamento escoa no sentido oposto. Isso exige um método iterativo de tiro (shooting): a temperatura de saída do fluido de resfriamento (na extremidade de entrada do reator) é estimada, o reator é integrado para a frente acompanhando as temperaturas do processo e do fluido de resfriamento, e a temperatura de entrada do fluido de resfriamento na saída do reator é comparada com o valor especificado. A estimativa é atualizada com relaxação até a convergência (tolerância de 0.1 K, fator de relaxação de 0.5, até 50 iterações).

As propriedades do fluido de resfriamento podem ser especificadas como parâmetros simples (temperatura de entrada, vazão mássica, calor específico) ou lidas de uma corrente de matéria de utilidade conectada. Quando uma corrente de utilidade está conectada, as propriedades das suas fases são usadas para $c_{p,c}$ e $\dot{m}_{c}$ , e a corrente de utilidade de saída é atualizada com as condições de saída calculadas do fluido de resfriamento.

###### Resistência térmica da parede {#resistência-térmica-da-parede-1-.unnumbered}

Quando **Usar Propriedades da Parede** (*Use Wall Properties*) está ativado, o coeficiente global de transferência de calor $U$ é calculado a partir das resistências individuais em cada passo de volume:



<a id="eq:pfr_wall_resistance"></a>

\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{\delta_{w}}{k_{w}}+\frac{1}{h_{o}}\tag{31}
\]


em que $h_{i}$ é o coeficiente de transferência de calor do lado dos tubos (interno), $h_{o}$ é o coeficiente de transferência de calor do lado do casco ou da camisa (externo), $\delta_{w}$ é a espessura da parede do tubo e $k_{w}$ é a condutividade térmica da parede. A condutividade térmica da parede depende da temperatura e é determinada a partir do material de parede selecionado (com as mesmas correlações da operação unitária de tubulação). Os materiais disponíveis são Steel, Aço Carbono (*Carbon Steel*), Ferro Fundido (*Cast Iron*), Aço Inoxidável (*Stainless Steel*), PVC e Cobre Comercial (*Commercial Copper*). Como $U$ depende da temperatura por meio de $k_{w}(T)$ , ele é recalculado em cada passo de volume.

###### Cálculo automático do CTC {#cálculo-automático-do-ctc-1-.unnumbered}

Quando as propriedades da parede estão ativadas, o DWSIM pode, opcionalmente, calcular automaticamente os coeficientes de transferência de calor interno e externo em cada passo de volume a partir das propriedades locais do fluido de processo e do fluido de resfriamento.

**CTC Interno (lado dos tubos)** (*Internal HTC*). Usa-se a correlação de Dittus–Boelter:



<a id="eq:pfr_tube_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{n},\qquad h_{i}=\frac{\text{Nu}\,k}{D}\tag{32}
\]


em que $n=0.4$ no aquecimento ( $T_{c}>T$ ) e $n=0.3$ no resfriamento, o número de Reynolds é $\text{Re}=\rho\,v\,D/\mu$ , com a velocidade $v=\dot{m}/(\rho\,N_{t}\,\pi D^{2}/4)$ por tubo, e um número de Nusselt mínimo de 3.66 é imposto no escoamento laminar. As propriedades do fluido de processo (massa específica $\rho$ , viscosidade $\mu$ , capacidade calorífica $c_{p}$ , condutividade térmica $k$ ) são obtidas da corrente de processo em cada passo.

**CTC Externo (lado da camisa ou do casco)** (*External HTC*). Usa-se uma correlação de Dittus–Boelter para camisa anular:



<a id="eq:pfr_jacket_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{0.4},\qquad h_{o}=\frac{\text{Nu}\,k_{c}}{D_{h}}\tag{33}
\]


em que $D_{h}=D_{j}-D_{o}$ é o diâmetro hidráulico da camisa anular, $D_{j}$ é o diâmetro da camisa, $D_{o}=D+2\delta_{w}$ é o diâmetro externo do tubo, e o número de Reynolds é calculado a partir do escoamento do fluido de resfriamento na seção transversal anular $A_{ann}=\tfrac{\pi}{4}(D_{j}^{2}-D_{o}^{2})$ . As propriedades do fluido de resfriamento (massa específica, viscosidade, condutividade térmica) podem ser especificadas manualmente ou lidas de uma corrente de utilidade conectada.

###### Métodos de integração das EDOs {#métodos-de-integração-das-edos-.unnumbered}

O DWSIM oferece cinco integradores numéricos para o PFR, que podem ser selecionados pela opção do solver:



<a id="tab:pfr_solvers"></a>



| **Índice** | **Método** | **Observações** |
|:--:|:---|:---|
| 0 | Runge–Kutta implícito (5ª ordem) | Recomendado para sistemas rígidos |
| 1 | Runge–Kutta explícito 4(5) | Para problemas não rígidos |
| 2 | Adams–Moulton | Preditor–corretor de múltiplos passos |
| 3 | BDF de Gear | Para sistemas muito rígidos |
| 4 | OSLO RK4(5) | Runge–Kutta adaptativo com controle de passo embutido |

Tabela 5: Solvers de EDO disponíveis para o PFR.



###### Controle adaptativo do tamanho do passo {#controle-adaptativo-do-tamanho-do-passo-.unnumbered}

O PFR usa uma estratégia adaptativa em dois níveis para garantir soluções fisicamente válidas (vazões molares não negativas).







Nível externo Se forem detectadas vazões molares negativas após a integração com o passo de volume padrão delta V, todo o cálculo é repetido com uma fração menor:





<a id="eq:pfr_outer_adapt"></a>

\[
\delta V\;\longrightarrow\;0.1\,\delta V\;\longrightarrow\;0.05\,\delta V\tag{34}
\]








Nível interno Em cada passo de volume, se forem encontradas concentrações negativas, o passo é dividido pela metade repetidamente:





<a id="eq:pfr_inner_adapt"></a>

\[
\delta V\;\leftarrow\;\frac{\delta V}{2}\tag{35}
\]


até 30 vezes. Se uma concentração for negativa, mas estiver abaixo do limite $|C_{i}|<10^{-6}$ mol/m³, ela é ajustada para zero em vez de provocar uma redução do passo.

###### Cálculo da queda de pressão {#cálculo-da-queda-de-pressão-.unnumbered}

O PFR tem duas correlações de queda de pressão, que são escolhidas automaticamente conforme haja ou não um leito catalítico.

###### Leito recheado: equação de Ergun {#leito-recheado-equação-de-ergun-.unnumbered}

Em reatores com leito catalítico, a queda de pressão por unidade de comprimento é



<a id="eq:ergun"></a>

\[
-\frac{dP}{dL}=\frac{150\,\mu\,(1-\varepsilon_{b})^{2}}{\varepsilon_{b}^{3}\,d_{p}^{2}}\,u+\frac{1.75\,\rho\,(1-\varepsilon_{b})}{\varepsilon_{b}^{3}\,d_{p}}\,u^{2}\tag{36}
\]


em que $\mu$ é a viscosidade do fluido (Pa·s), $\epsilon_{b}$ a porosidade do leito, $d_{p}$ o diâmetro da partícula (m), $\rho$ a massa específica do fluido (kg/m³) e $u$ a velocidade superficial (m/s).

###### Tubo vazio: correlação de Beggs & Brill {#tubo-vazio-correlação-de-beggs-brill-.unnumbered}

Em tubos vazios (sem catalisador), usa-se a correlação de escoamento multifásico de Beggs & Brill, que considera a fração de líquido retida (holdup), o padrão de escoamento e o atrito em sistemas gás–líquido.

###### Conversões dos componentes {#conversões-dos-componentes-1-.unnumbered}



<a id="eq:pfr_conversion"></a>

\[
X_{i}=\frac{|\dot{n}_{i,\text{in}}-\dot{n}_{i,\text{out}}|}{\dot{n}_{i,\text{in}}}\tag{37}
\]


###### Perfis de saída {#perfis-de-saída-.unnumbered}

O PFR registra a concentração, a temperatura e a pressão em cada passo de volume, e assim produz perfis axiais que podem ser visualizados na interface gráfica do DWSIM.

##### Comparação entre CSTR e PFR



<a id="tab:comparison"></a>



| **Característica** | **CSTR** | **PFR** |
|:---|:---|:---|
| Hipótese de mistura | Mistura perfeita | Sem mistura axial |
| Método de solução | Iteração pseudotransiente | Integração das EDOs ao longo do volume |
| Variação espacial | Nenhuma (uniforme) | Ao longo do comprimento do reator |
| Opções de solver de EDO | N/A | 5 solvers disponíveis |
| Duas saídas (separação V/L) | Sim | Não |
| Volume do espaço livre superior | Sim | Não |
| Modo dinâmico | Sim | Não |
| Queda de pressão | Especificada pelo usuário | Ergun / Beggs & Brill |
| Especificação do catalisador | Massa total (kg) | Carga (kg m$^{-3}$) |
| Perfis axiais | N/A | T, P, composição vs. volume |
| Troca térmica | $U\!\cdot\!A\!\cdot\!(T_c-T)$ | $U\!\cdot\!\delta A\!\cdot\!(T_c-T)$ por passo |
| Configurações de escoamento do fluido de resfriamento | $T_c$ constante, cocorrente/contracorrente | $T_c$ constante, cocorrente/contracorrente |
| Corrente de utilidade | Opcional | Opcional |
| Resistência térmica da parede | $1/U = 1/h_i +\delta_w/k_w + 1/h_o$ | Igual |
| CTC interno automático | Vaso agitado (Nu $= C\,\text{Re}_{imp}^{2/3}\,\text{Pr}^{1/3}$) | Dittus–Boelter (lado dos tubos) |
| CTC externo automático | Camisa anular (Dittus–Boelter) | Camisa anular (Dittus–Boelter) |

Tabela 6: Comparação resumida dos modelos CSTR e PFR no DWSIM.



#### Reatores gerais

##### Reator de Conversão (*Conversion Reactor*)

###### Visão geral {#visão-geral-22-.unnumbered}

O Reator de Conversão (*Conversion Reactor*) é o modelo de reação mais simples disponível no DWSIM. O usuário especifica diretamente a conversão fracionária de uma ou mais reações, e o modelo calcula a composição de saída e o balanço de energia resultantes. Como ele não exige expressões cinéticas nem dados de equilíbrio, é ideal para estudos preliminares, verificação de balanços de massa ou situações em que só se conhece a conversão global.

###### Princípio de funcionamento {#princípio-de-funcionamento-.unnumbered}

Para cada reação atribuída ao reator, o usuário define um valor de conversão entre 0 e 1 (ou uma expressão dependente da temperatura). O modelo consome o componente base de acordo com essa conversão e ajusta todas as outras espécies pela estequiometria da reação.

Quando há várias reações, elas são agrupadas por ordem (prioridade). Todas as reações da mesma ordem são resolvidas simultaneamente com um algoritmo de otimização Simplex, que encontra o conjunto de extensões de reação que satisfaz as conversões especificadas. Reações de ordens diferentes são resolvidas sequencialmente, da menor para a maior ordem, para que os produtos de um grupo se tornem os reagentes do grupo seguinte.

###### Definição da conversão {#definição-da-conversão-.unnumbered}

A conversão do componente base da reação \$j\$ é definida como:



<a id="eq:conv_def"></a>

\[
X_{j}=\frac{n_{0,j}-n_{f,j}}{n_{0,j}}\tag{38}
\]


em que $n_{0,j}$ é a vazão molar inicial do componente base e $n_{f,j}$ é a sua vazão molar final. A conversão pode ser um valor fixo ou uma função da temperatura $T$ (em Kelvin), inserida como uma expressão matemática nas configurações da reação.

###### Cálculo das vazões molares {#cálculo-das-vazões-molares-.unnumbered}

Para uma reação com coeficientes estequiométricos $\nu_{i}$ (negativos para os reagentes, positivos para os produtos) e componente base $b$ , a vazão molar de cada espécie na saída é:



<a id="eq:conv_moles"></a>

\[
n_{i,\text{out}}=n_{i,\text{in}}+\frac{\nu_{i}}{\left|\nu_{b}\right|}\cdot X_{j}\cdot n_{b,\text{in}}\tag{39}
\]


###### Reações paralelas e otimização Simplex {#reações-paralelas-e-otimização-simplex-.unnumbered}

Quando duas ou mais reações da mesma ordem têm reagentes em comum, as suas extensões são determinadas simultaneamente. O modelo monta uma função objetivo que minimiza a soma dos quadrados das diferenças entre as conversões calculadas e as conversões desejadas:



<a id="eq:conv_simplex"></a>

\[
\min_{\xi_{1},\dots,\xi_{m}}\sum_{j=1}^{m}\left(X_{j}^{\text{calc}}-X_{j}^{\text{target}}\right)^{2}\tag{40}
\]


Esse problema é resolvido pelo método Simplex de Nelder-Mead.

###### Balanço de energia {#balanço-de-energia-2-.unnumbered}

Depois que a composição de saída é determinada, um cálculo de flash termodinâmico (T-P ou P-H, conforme o modo de operação) fornece a distribuição final das fases e as propriedades. O calor de reação $\Delta H_{r}$ de cada reação é calculado a partir das entalpias dos componentes.

No modo isotérmico, o reator calcula a carga térmica $Q$ necessária para manter a temperatura especificada:



<a id="eq:conv_energy"></a>

\[
Q=H_{\text{out}}-H_{\text{in}}\tag{41}
\]


No modo adiabático ( $Q=0$ ), a temperatura de saída é encontrada iterativamente com um flash P-H.

###### Modos de operação disponíveis {#modos-de-operação-disponíveis-.unnumbered}



<a id="tab:conv_modes"></a>



| **Modo**                      | **Especificado**          | **Calculado**      |
|:------------------------------|:--------------------------|:-------------------|
| Isotérmico                    | $T_{\text{out}}$, $P$ | $Q$              |
| Adiabático                    | $P$ ($Q=0$)           | $T_{\text{out}}$ |
| Não isotérmico/não adiabático | $Q$, $P$              | $T_{\text{out}}$ |

Tabela 7: Modos de operação do Reator de Conversão



###### Dicas práticas {#dicas-práticas-.unnumbered}

- Certifique-se de que a conversão especificada respeita o limite imposto pelo reagente limitante; caso contrário, o modelo pode produzir vazões molares negativas.

- Nas conversões dependentes da temperatura, a expressão deve usar $T$ como variável (temperatura em Kelvin). Exemplo: `0.5 + 0.001*(T - 300)` .

- Use as ordens das reações para modelar etapas de reação sequenciais (por exemplo, A → B → C), e atribua a ordem mais baixa à primeira etapa.

##### Reator de Equilíbrio (*Equilibrium Reactor*)

###### Visão geral {#visão-geral-23-.unnumbered}

O Reator de Equilíbrio (*Equilibrium Reactor*) calcula a composição de saída com base no equilíbrio químico. Em vez de especificar com que rapidez ou até onde uma reação avança, o usuário define a relação de equilíbrio, e o modelo encontra o conjunto de extensões de reação que satisfaz essas condições de equilíbrio simultaneamente.

Esse modelo é adequado quando as reações são rápidas o suficiente para que a corrente de saída se aproxime do equilíbrio termodinâmico, o que é comum em processos de alta temperatura, como reforma, deslocamento gás-água (water-gas shift) e combustão.

###### Princípio de funcionamento {#princípio-de-funcionamento-1-.unnumbered}

Para cada reação de equilíbrio, o modelo precisa da constante de equilíbrio \$K\_{eq}\$ em função da temperatura. Com base nas expressões de equilíbrio e na composição da alimentação, o modelo resolve um sistema de equações não lineares para encontrar as extensões de reação \$\xi_j\$ que satisfazem todas as condições de equilíbrio simultaneamente.

###### Constante de equilíbrio {#constante-de-equilíbrio-.unnumbered}

A constante de equilíbrio pode ser fornecida de várias formas:



<a id="tab:eq_Ke_bases"></a>



| **Base**           | **Expressão**                       |
|:-------------------|:------------------------------------|
| Atividade          | $K_a = \prod_i a_i^{\nu_i}$       |
| Fugacidade         | $K_f = \prod_i \hat{f}_i^{\nu_i}$ |
| Concentração molar | $K_c = \prod_i C_i^{\nu_i}$       |
| Fração molar       | $K_x = \prod_i x_i^{\nu_i}$       |
| Pressão parcial    | $K_p = \prod_i p_i^{\nu_i}$       |

Tabela 8: Bases disponíveis para a constante de equilíbrio



A dependência de $K_{eq}$ com a temperatura pode ser fornecida de três formas:

1.  Valor constante: um único número.

2.  Expressão: uma fórmula matemática em função de \$T\$ (em Kelvin).

3.  A partir da energia de Gibbs: calculada automaticamente a partir da energia de Gibbs padrão de formação das espécies:



<a id="eq:eq_Ke_gibbs"></a>

\[
\ln K_{eq}(T)=-\frac{\Delta G_{r}^{\circ}(T)}{RT}\tag{42}
\]


em que $\Delta G_{r}^{\circ}=\sum_{i}\nu_{i},G_{f,i}^{\circ}$ é a energia de Gibbs padrão de reação.

###### Equação de equilíbrio {#equação-de-equilíbrio-.unnumbered}

Para cada reação $j$ , a condição de equilíbrio escrita na forma logarítmica é:



<a id="eq:eq_condition"></a>

\[
f_{j}(\boldsymbol{\xi})=\sum_{i}\nu_{i,j}\ln\!\left(\frac{n_{i}(\boldsymbol{\xi})}{n_{\text{total}}(\boldsymbol{\xi})}\right)-\ln K_{eq,j}(T)=0\tag{43}
\]


em que $n_{i}(\boldsymbol{\xi})$ são as vazões molares em função de todas as extensões de reação e $n_{\text{total}}$ é a vazão molar total. A forma exata depende da base escolhida (atividade, fugacidade etc.).

###### Método de solução {#método-de-solução-.unnumbered}

O sistema de \$m\$ equações não lineares (uma por reação) em $m$ incógnitas (as extensões de reação $\xi_{1},\dots,\xi_{m}$ ) é resolvido pelo método de Newton-Raphson. O jacobiano é estimado numericamente, e as extensões são atualizadas iterativamente:



<a id="eq:eq_newton"></a>

\[
\boldsymbol{\xi}^{(k+1)}=\boldsymbol{\xi}^{(k)}-\mathbf{J}^{-1}\cdot\mathbf{f}\!\left(\boldsymbol{\xi}^{(k)}\right)\tag{44}
\]


A iteração continua até que os resíduos fiquem abaixo da tolerância especificada (padrão: $10^{-6}$ ). Para aumentar a robustez, o modelo limita o tamanho do passo de cada atualização das extensões, para que a solução não avance para regiões sem significado físico (vazões molares negativas).

###### Balanço de energia {#balanço-de-energia-3-.unnumbered}

O balanço de energia funciona da mesma forma que no Reator de Conversão (*Conversion Reactor*):

- **Modo isotérmico:** o modelo calcula a carga térmica $Q$ necessária para manter a temperatura especificada.

- **Modo adiabático:** a temperatura de saída é encontrada iterativamente (o equilíbrio precisa ser resolvido novamente em cada temperatura candidata até que $Q=0$ ).

###### Dicas práticas {#dicas-práticas-1-.unnumbered}

- Quando se usa a opção "From Gibbs energy" para $K_{eq}$ , a precisão depende da qualidade dos dados de energia de Gibbs de formação no banco de dados de componentes.

- Em reações com constantes de equilíbrio muito grandes ou muito pequenas, a formulação logarítmica ajuda a evitar o estouro numérico (overflow).

- O solver de Newton-Raphson pode precisar de boas estimativas iniciais; em casos difíceis, tente fornecer uma temperatura inicial mais próxima ou começar com um conjunto de reações mais simples.

##### Reator de Gibbs

###### Visão geral {#visão-geral-24-.unnumbered}

O Reator de Gibbs (*Gibbs Reactor*) encontra a composição de saída que minimiza a energia de Gibbs total do sistema, sujeita às restrições de balanço de elementos. Ao contrário do Reator de Equilíbrio (*Equilibrium Reactor*), ele não exige que o usuário especifique quais reações ocorrem: o modelo determina a composição de equilíbrio automaticamente com base em princípios termodinâmicos.

Este é o modelo de equilíbrio mais geral disponível. Ele é especialmente útil quando a rede de reações é complexa ou desconhecida, porque só é preciso definir a lista das espécies que podem aparecer como produtos.

###### Fundamentos termodinâmicos {#fundamentos-termodinâmicos-.unnumbered}

A temperatura e pressão constantes, um sistema fechado atinge o equilíbrio quando a sua energia de Gibbs total é mínima. A energia de Gibbs total da mistura é:



<a id="eq:gibbs_total"></a>

\[
G_{\text{total}}=\sum_{i=1}^{N}n_{i}\,\mu_{i}=\sum_{i=1}^{N}n_{i}\left[G_{f,i}^{\circ}+RT\ln\!\left(\frac{n_{i}}{\sum_{k}n_{k}}\right)\right]\tag{45}
\]


em que $n_{i}$ é a quantidade molar da espécie \$i\$, \$\mu_i\$ é o seu potencial químico, $G_{f,i}^{\circ}$ é a energia de Gibbs padrão de formação, $R$ é a constante dos gases e $T$ é a temperatura absoluta.

###### Problema de otimização {#problema-de-otimização-.unnumbered}

O modelo resolve a seguinte minimização com restrições:



<a id="eq:gibbs_min"></a>

\[
\min_{\mathbf{n}}\;G_{\text{total}}(\mathbf{n})\tag{46}
\]


sujeita às restrições de balanço de elementos:



<a id="eq:gibbs_elem"></a>

\[
\sum_{i=1}^{N}a_{e,i}\,n_{i}=b_{e},\quad e=1,\dots,E\tag{47}
\]


e de não negatividade:



<a id="eq:gibbs_nonneg"></a>

\[
n_{i}\geq0,\quad i=1,\dots,N\tag{48}
\]


em que $a_{e,i}$ é o número de átomos do elemento $e$ na espécie $i$ , $b_{e}$ é a quantidade total do elemento $e$ na alimentação (conservada) e $E$ é o número de elementos distintos.

###### Método de solução {#método-de-solução-1-.unnumbered}

O DWSIM usa o solver IPOPT (Interior Point OPTimizer), um algoritmo de programação não linear de última geração. As principais características da implementação são:

- **Construção da matriz de elementos:** o modelo monta a matriz $\mathbf{A}=[a_{e,i}]$ automaticamente a partir das fórmulas moleculares de todas as espécies presentes.

- **Estimativa inicial por programação linear:** antes de chamar o IPOPT, o modelo resolve um problema de PL simplificado para obter um ponto de partida viável, o que aumenta muito a confiabilidade da convergência.

- **Suporte a várias fases:** a energia de Gibbs inclui as contribuições das fases vapor, líquida e sólida, com modelos de fugacidade adequados a cada uma.

###### Modos de operação {#modos-de-operação-4-.unnumbered}

O Reator de Gibbs oferece duas abordagens de cálculo distintas:



<a id="tab:gibbs_modes"></a>



| **Modo** | **Descrição** |
|:---|:---|
| Minimização direta | Minimiza a energia de Gibbs total sem precisar de definições de reações. O usuário só seleciona as espécies que podem estar presentes. |
| Extensões das reações | Usa as reações especificadas e minimiza $G$ em relação às extensões de reação $\xi_j$, de forma semelhante ao Reator de Equilíbrio, mas resolve o problema por otimização em vez de busca de raízes. |

Tabela 9: Modos de cálculo do Reator de Gibbs



Nos modos térmicos, valem as mesmas opções dos outros reatores (isotérmico, adiabático e carga térmica especificada).

###### Dicas práticas {#dicas-práticas-2-.unnumbered}

- No modo de minimização direta, o conjunto de espécies incluídas determina a solução. Se uma espécie que pode ser produto não estiver na lista, ela não poderá aparecer na saída. Por outro lado, quando se incluem muitas espécies termodinamicamente desprezíveis, isso normalmente não causa problemas; as suas quantidades de equilíbrio serão simplesmente muito pequenas.

- O Reator de Gibbs tende a ter um custo computacional maior que o do Reator de Equilíbrio, porque resolve um problema completo de otimização não linear. Em sistemas de reação simples e bem definidos, o Reator de Equilíbrio pode ser mais eficiente.

- O modo adiabático exige um laço de iteração externo na temperatura, o que aumenta o tempo de cálculo. Se você fornecer uma estimativa inicial razoável da temperatura, a convergência fica mais fácil.

- Se o solver informar que o problema é inviável, verifique se os balanços de elementos são consistentes (isto é, se todos os elementos presentes na alimentação podem ser distribuídos entre as espécies de produto selecionadas).

##### Reator de Gibbs (Reaktoro)




![Modelo do Reator de Gibbs (Reaktoro)](images/screens80/reaktorogibbs.png)

*Modelo do Reator de Gibbs (Reaktoro)*



A versão Reaktoro do Reator de Gibbs (*Gibbs Reactor*) é um reator isotérmico de uso geral em que as espécies produzidas são determinadas durante o cálculo. O usuário define os componentes reativos, os elementos ativos e outros parâmetros. Os produtos formados dependem da energia livre de Gibbs global do sistema, de acordo com os reagentes e os elementos selecionados.

###### Guia de configuração e cálculo {#guia-de-configuração-e-cálculo-4-.unnumbered}

1.  Configure as conexões do reator.

2.  Fases (*Phases*): selecione as fases ativas (Aquoso, Gasoso, Líquido e Mineral) na saída do reator. É preciso selecionar pelo menos uma fase.

3.  Queda de Pressão (*Pressure Drop*): defina a queda de pressão no reator.

4.  Banco de Dados de Componentes (*Component Database*): selecione o banco de dados de componentes que será usado.

5.  Pacote de Propriedades (*Property Package*): selecione o pacote de propriedades que será usado.

6.  Componentes (*Compounds*): selecione os componentes que serão alimentados ao reator.

7.  Elementos (*Elements*): selecione os elementos ativos no reator.

8.  Compound Names: você pode alterar a associação dos nomes dos componentes para que correspondam a componentes específicos do banco de dados selecionado.

9.  Execute o cálculo uma vez para obter a lista de espécies produzidas.

10. Volte ao editor e associe as espécies produzidas aos componentes do DWSIM. Se mais de uma espécie for associada ao mesmo componente, a vazão de saída do componente será a soma das vazões das espécies associadas.

11. Execute o cálculo novamente para obter as vazões corretas dos produtos.

