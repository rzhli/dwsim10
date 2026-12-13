# Monitor de Corrosão e Incrustação (Corrosion & Scaling Monitor)

O *Monitor de Corrosão e Incrustação* (*Corrosion & Scaling Monitor*, CSM) avalia os riscos de corrosão e de incrustação em tubulações, trocadores de calor e equipamentos metálicos a partir de uma corrente de matéria aquosa do DWSIM. Ele é uma extensão de operação unitária: é anexado a um Segmento de Tubulação (*Pipe Segment*), a um Trocador de Calor (*Heat Exchanger*) ou a um Trocador de Calor Casco e Tubos Avançado (*Advanced Shell-and-Tube Heat Exchanger*) por meio de **Ferramentas** $\rightarrow$ **Gerenciador de Extensões de Operações Unitárias** (*Tools \> Unit Operation Extension Manager*), e é executado cada vez que a operação unitária hospedeira é calculada. Ele lê a corrente de entrada da hospedeira e os seus perfis calculados de temperatura, pressão e velocidade, e deixa todas as correntes inalteradas. Os resultados são gravados como propriedades extras da operação unitária hospedeira (chaves que começam com `CSA_`) e como um relatório Markdown em `CSA_MarkdownReport`, que abre no Visualizador de Relatórios Markdown (*Markdown Report Viewer*).

O cálculo é organizado em quatro módulos sequenciais: (1) especiação iônica; (2) taxas de corrosão; (3) índices de incrustação; (4) vida útil remanescente e dosagem de inibidor.

#### Especiação iônica {#sec:csm:speciation}

A especiação iônica determina as concentrações e as atividades dos íons em solução a partir da composição analítica (total) da corrente (concentrações de carbono total, sulfeto, sulfato e cátions metálicos) e das condições de operação $T$ e $P$.

##### Força iônica {#força-iônica-2-.unnumbered}

A força iônica $I$ (mol kg$^{-1}$) é calculada como:


<a id="eq:ionic_strength"></a>

\[
I = \frac{1}{2}\sum_{i} m_i z_i^2\tag{1}
\]


em que $m_i$ é a molalidade do íon $i$ (mol kg$^{-1}$) e $z_i$ é o seu número de carga.

##### Coeficientes de atividade {#coeficientes-de-atividade-2-.unnumbered}

O modelo de Debye–Hückel estendido (EDHE) é usado com parâmetros individuais de tamanho iônico $a_i$ :


<a id="eq:edhe"></a>

\[
\log_{10}\gamma_i
    = -\frac{A\,z_i^2\,\sqrt{I}}{1 + B\,a_i\,\sqrt{I}}\tag{2}
\]


Os parâmetros de Debye–Hückel $A$ e $B$ variam com a temperatura de acordo com as correlações de :


<a id="eq:A_DH"></a><a id="eq:B_DH"></a>

\[
\begin{align}
  A(T) &= 1.131 + 1.335\times10^{-3}(T-298.15)
            + 1.164\times10^{-5}(T-298.15)^2
  \tag{3} \\
  B(T) &= 3.281 + 5.793\times10^{-3}(T-298.15)
  \tag{4}
\end{align}
\]


em que $T$ é a temperatura em kelvin. Para forças iônicas acima de 0.5 mol kg$^{-1}$, o modelo de Davies é usado como alternativa:


<a id="eq:davies"></a>

\[
\log_{10}\gamma_i
    = -A\,z_i^2
      \left(\frac{\sqrt{I}}{1+\sqrt{I}} - 0.3\,I\right)\tag{5}
\]


##### Constantes de equilíbrio {#constantes-de-equilíbrio-.unnumbered}

Todas as constantes de equilíbrio são corrigidas para a temperatura. A constante de ionização da água segue :


<a id="eq:Kw"></a>

\[
\ln K_w(T)
    = -\frac{4808.1}{T} - 7.077\ln T + 26.88\tag{6}
\]


Para o sistema carbonato, a primeira e a segunda constantes de dissociação do ácido carbônico são:


<a id="eq:Ka1"></a><a id="eq:Ka2"></a>

\[
\begin{align}
  \log_{10}K_{a1,\mathrm{CO_{2}}}(T)
    &\approx -6.35 + 5.0\times10^{-3}(T-298.15)
  \tag{7} \\
  \log_{10}K_{a2,\mathrm{CO_{2}}}(T)
    &\approx -10.33 - 1.4\times10^{-2}(T-298.15)
  \tag{8}
\end{align}
\]


e, para o sistema sulfeto :


<a id="eq:Ka1H2S"></a>

\[
\log_{10}K_{a1,\mathrm{H_{2}S}}(T)
    \approx -6.99 - 6.0\times10^{-3}(T-298.15)\tag{9}
\]


##### Procedimento de solução {#procedimento-de-solução-.unnumbered}

O balanço de cargas elétricas da solução é:


<a id="eq:charge_balance"></a>

\[
\sum_{\mathrm{cations}} z_i m_i
    = \sum_{\mathrm{anions}} |z_j| m_j\tag{10}
\]


O pH é determinado iterativamente por Newton–Raphson até que $|\Delta\mathrm{pH}| < 10^{-8}$ e $|\Delta I| < 10^{-6}$, e os coeficientes de atividade são recalculados a cada iteração. A atividade de cada espécie é então:


<a id="eq:activity"></a>

\[
a_i = \gamma_i \, m_i\tag{11}
\]


A Tabela [1](#tab:ion_params) lista os parâmetros de tamanho iônico $a_i$ e as cargas $z_i$ usados no modelo EDHE.



<a id="tab:ion_params"></a>



| Íon         | Fórmula         | $z_i$ | $a_i$ (Å) |
|:------------|:----------------|:-------:|:-----------:|
| Hidrogênio  | H$^{+}$       |    1    |     9.0     |
| Hidróxido   | OH$^{-}$      |   -1    |     3.5     |
| Cálcio      | Ca$^{2+}$     |    2    |     6.0     |
| Magnésio    | Mg$^{2+}$     |    2    |     8.0     |
| Bário       | Ba$^{2+}$     |    2    |     5.0     |
| Estrôncio   | Sr$^{2+}$     |    2    |     5.0     |
| Ferro(II)   | Fe$^{2+}$     |    2    |     6.0     |
| Ferro(III)  | Fe$^{3+}$     |    3    |     9.0     |
| Sódio       | Na$^{+}$      |    1    |     4.0     |
| Potássio    | K$^{+}$       |    1    |     3.0     |
| Cloreto     | Cl$^{-}$      |   -1    |     3.0     |
| Sulfato     | SO$_{4}^{2-}$ |   -2    |     4.0     |
| Bicarbonato | HCO$_{3}^{-}$ |   -1    |     4.0     |
| Carbonato   | CO$_{3}^{2-}$ |   -2    |     4.5     |
| Bissulfeto  | HS$^{-}$      |   -1    |     3.5     |
| Sulfeto     | S$^{2-}$      |   -2    |     5.0     |

Tabela 1: Parâmetros iônicos do modelo de Debye–Hückel estendido .



#### Modelos de taxa de corrosão {#sec:csm:corrosion}

Três mecanismos de corrosão são avaliados de forma independente. A taxa de corrosão total é estimada de forma conservadora como a soma das contribuições individuais:


<a id="eq:CR_total"></a>

\[
\mathrm{CR}_{\mathrm{total}} = \mathrm{CR}_{\mathrm{CO_{2}}}
                               + \mathrm{CR}_{\mathrm{O_{2}}}
                               + \mathrm{CR}_{\mathrm{H_{2}S}}\tag{12}
\]


O risco é classificado de acordo com os limites da NACE SP0775 (Tabela [2](#tab:corr_risk)).



<a id="tab:corr_risk"></a>



| Classificação | $\mathrm{CR}_{\mathrm{total}}$ (mm/ano) |
|:--------------|:-----------------------------------------:|
| Desprezível   |                $<0.025$                 |
| Baixo         |             $0.025$–$0.1$             |
| Moderado      |             $0.1$–$0.25$              |
| Alto          |             $0.25$–$1.0$              |
| Severo        |                 $>1.0$                  |

Tabela 2: Classificação do risco de corrosão .



##### Corrosão por CO$_{2}$: modelo de de Waard & Milliams {#sec:csm:co2}

A taxa de corrosão por CO$_{2}$ é calculada com o modelo de de Waard & Milliams , amplamente validado para sistemas de petróleo e gás:


<a id="eq:CR_CO2_base"></a>

\[
\log_{10}\mathrm{CR}_{\mathrm{base}}
    = 5.8 - \frac{1710}{T} + 0.67\,\log_{10}p_{\mathrm{CO_{2}}}\tag{13}
\]


em que $T$ é a temperatura em kelvin e $p_{\mathrm{CO_{2}}}$ é a pressão parcial de CO$_{2}$ em bar. Esta é a equação por trás do nomograma de de Waard–Milliams. O resultado é em mm/ano para aço-carbono sem revestimento na condição de referência ($\mathrm{pH} \approx 3.8$, sem filme protetor).

A taxa corrigida é:


<a id="eq:CR_CO2"></a>

\[
\mathrm{CR}_{\mathrm{CO_{2}}}
    = \mathrm{CR}_{\mathrm{base}}\;
      f_{T}\; f_{\mathrm{pH}}\; f_{m}\; f_{\mathrm{mat}}\tag{14}
\]


**Fator de temperatura** $f_{T}$: acima de aproximadamente 60 °C, uma camada precipitada de FeCO$_{3}$ se torna protetora e reduz a taxa de corrosão. Os valores se baseiam na NORSOK M-506 (Tabela [3](#tab:fT)).



<a id="tab:fT"></a>



| Temperatura (°C) | $f_{T}$ |
|:----------------:|:---------:|
|     $<60$      |   1.00    |
|      60–80       |   0.80    |
|      80–100      |   0.60    |
|     100–120      |   0.30    |
|     $>120$     |   0.15    |

Tabela 3: Fator de temperatura $f_{T}$ para a corrosão por CO$_{2}$ .



**Fator de pH** $f_{\mathrm{pH}}$: correção em relação ao pH de referência de uma solução que contém apenas CO$_{2}$ (sem alcalinidade adicionada):


<a id="eq:f_pH"></a>

\[
f_{\mathrm{pH}}
    = \min\!\left(10,\;
        10^{0.317\,(\mathrm{pH}_{\mathrm{ref}} - \mathrm{pH})}\right)\tag{15}
\]


O limite superior de 10 impede que o pH reduza a taxa em mais de uma ordem de grandeza abaixo da referência.

**Fator de transferência de massa** $f_{m}$: a reação na superfície do aço e o transporte do CO$_{2}$ dissolvido até a parede atuam como resistências em série :


<a id="eq:resistances"></a><a id="eq:Vm"></a><a id="eq:fm"></a>

\[
\begin{align}
  \frac{1}{\mathrm{CR}} &= \frac{1}{V_{r}} + \frac{1}{V_{m}} \tag{16} \\
  V_{m} &= 2.45\,\frac{U^{0.8}}{d^{0.2}}\,p_{\mathrm{CO_{2}}} \tag{17} \\
  f_{m} &= \frac{V_{m}}{V_{r} + V_{m}} \tag{18}
\end{align}
\]


em que $V_{r} = \mathrm{CR}_{\mathrm{base}}\,f_{\mathrm{pH}}$ é a taxa controlada pela reação (mm/ano), $V_{m}$ é a taxa limitada pela transferência de massa (mm/ano), $U$ é a velocidade do líquido (m s$^{-1}$), $d$ é o diâmetro interno (m) e $p_{\mathrm{CO_{2}}}$ está em bar. O fator se aproxima de 1 quando a transferência de massa é rápida ($V_{m} \gg V_{r}$) e diminui à medida que o escoamento fica mais lento. Quando a velocidade não está disponível, o fator é 1.

**Fator de material** $f_{\mathrm{mat}}$: as ligas resistentes à corrosão apresentam taxas substancialmente menores que o aço-carbono (Tabela [4](#tab:fmat)).



<a id="tab:fmat"></a>



| Material                     | $f_{\mathrm{mat}}$ |
|:-----------------------------|:--------------------:|
| Aço-carbono (API 5L X52/X65) |        1.000         |
| Aço-liga martensítico 13% Cr |        0.050         |
| Aço inoxidável duplex 2205   |        0.010         |
| Inconel 625                  |        0.001         |
| Titânio Gr. 2                |        0.000         |

Tabela 4: Fator de material $f_{\mathrm{mat}}$ para a corrosão por CO$_{2}$.



##### Corrosão por O$_{2}$ dissolvido {#sec:csm:o2}

A corrosão por oxigênio é controlada pela corrente limite catódica da redução do O$_{2}$:


<a id="eq:iL_O2"></a>

\[
i_{L} = 4F\,k_{m,\mathrm{O_{2}}}\,[\mathrm{O_{2}}]\tag{19}
\]


em que $F = 96485$ C mol$^{-1}$, $k_{m,\mathrm{O_{2}}}$ é o coeficiente de transferência de massa do O$_{2}$ (m s$^{-1}$) e $[\mathrm{O_{2}}]$ é a concentração molar (mol L$^{-1}$). Conversão em taxa de corrosão (fator da NACE RP0176 para o ferro, $n=2$):


<a id="eq:CR_O2"></a>

\[
\mathrm{CR}_{\mathrm{O_{2}}}
    = i_{L}\,f_{T}\,f_{\mathrm{Cl}}\,f_{\mathrm{mat}}
      \times 1.16\times10^{-3}\tag{20}
\]


O fator de cloreto leva em conta a ruptura do filme passivo:


<a id="eq:f_Cl"></a>

\[
f_{\mathrm{Cl}}
    = 1 + 0.5\,\log_{10}\!\left(1 + \frac{m_{\mathrm{Cl^{-}}}}{0.1}\right)\tag{21}
\]


##### Corrosão por H$_{2}$S e avaliação de SSC {#sec:csm:h2s}

A taxa de corrosão uniforme por H$_{2}$S segue :


<a id="eq:CR_H2S"></a>

\[
\mathrm{CR}_{\mathrm{H_{2}S}}
    = 0.1\,p_{\mathrm{H_{2}S}}^{0.36}\,
      \exp\!\left[-3200\!\left(\frac{1}{T}-\frac{1}{298.15}\right)\right]
      f_{v}\,f_{\mathrm{pH}}\,f_{\mathrm{mat}}\tag{22}
\]


em que $p_{\mathrm{H_{2}S}}$ está em kPa e:


<a id="eq:fv_H2S"></a>

\[
f_{v} = 1 + 0.15\,v^{1.2}\tag{23}
\]


com $v$ a velocidade do fluido em m s$^{-1}$.

A **avaliação de trincamento sob tensão por sulfeto (SSC, Sulfide Stress Cracking)** segue a NACE MR0175 / ISO 15156 . O índice de severidade é:


<a id="eq:SSC_IS"></a><a id="eq:pH_lim"></a>

\[
\begin{align}
  \mathrm{IS} &= \mathrm{pH}_{\mathrm{lim}} - \mathrm{pH}
  \tag{24} \\
  \mathrm{pH}_{\mathrm{lim}}
    &= 3.5 + 0.5\,\log_{10}\!\left(\frac{p_{\mathrm{H_{2}S}}}{100}\right)
  \tag{25}
\end{align}
\]


O risco de SSC é sinalizado quando IS $>0$, $p_{\mathrm{H_{2}S}} \geq 0.3$ kPa, a dureza passa de 250 HB (22 HRC) ou a tensão de trabalho passa de 450 MPa, e o material é suscetível (aço-carbono ou 13% Cr).

#### Índices de incrustação {#sec:csm:scaling}

O índice de saturação geral $\mathrm{SI}_{i}$ da espécie mineral $i$ é:


<a id="eq:SI"></a>

\[
\mathrm{SI}_{i} = \log_{10}\!\frac{Q_{i}}{K_{\mathrm{sp},i}(T)}\tag{26}
\]


em que $Q_{i}$ é o produto iônico calculado a partir das atividades iônicas e $K_{\mathrm{sp},i}(T)$ é o produto de solubilidade. $\mathrm{SI} > 0$ indica supersaturação (risco de precipitação); $\mathrm{SI} < 0$ indica subsaturação.

##### Produtos de solubilidade {#produtos-de-solubilidade-.unnumbered}

Os valores de $K_{\mathrm{sp}}$ dependentes da temperatura são dados na Tabela [5](#tab:Ksp).



<a id="tab:Ksp"></a>



| Mineral | Fórmula | $\log_{10}K_{\mathrm{sp}}(T)$ |
|:---|:---|:---|
| Calcita | CaCO$_{3}$ | $-171.91 - 0.0780\,T + 2839.3/T + 71.60\log_{10}T$ |
| Gipsita | CaSO$_{4}{\cdot}2$H$_{2}$O | $-4.481 + 9.516\times10^{-3}T_{C} - 1.077\times10^{-4}T_{C}^{2}$ |
| Anidrita | CaSO$_{4}$ | $-4.268 - 1.869\times10^{-3}T_{C} + 2.577\times10^{-7}T_{C}^{2}$ |
| Barita | BaSO$_{4}$ | $-9.90 - 1.24\times10^{-2}T_{C} + 5.9\times10^{-5}T_{C}^{2}$ |
| Celestita | SrSO$_{4}$ | $-6.63 - 6.7\times10^{-3}T_{C}$ |
| Siderita | FeCO$_{3}$ | $-10.89 + 3.0\times10^{-3}(T-298.15)$ |
| Mackinawita | FeS | $-3.60 - 8.0\times10^{-3}(T-298.15)$ |

Tabela 5: Correlações do produto de solubilidade das principais fases minerais.



$T$ em kelvin; $T_{C} = T - 273.15$ em °C.

##### Índice de Saturação de Langelier (LSI) {#índice-de-saturação-de-langelier-lsi-.unnumbered}

O LSI quantifica a tendência de precipitação do CaCO$_{3}$:


<a id="eq:LSI"></a>

\[
\mathrm{LSI} = \mathrm{pH} - \mathrm{pH}_{s}\tag{27}
\]




<a id="eq:pHs"></a>

\[
\mathrm{pH}_{s}
    = \log_{10}\!\frac{K_{a2}}{K_{\mathrm{sp,calcite}}}
      - \log_{10}(a_{\mathrm{Ca^{2+}}})
      - \log_{10}(a_{\mathrm{HCO_{3}^{-}}})\tag{28}
\]


LSI $> 0$: formador de incrustação; LSI $< 0$: corrosivo (subsaturado).

##### Índice de Estabilidade de Ryznar (RSI) {#índice-de-estabilidade-de-ryznar-rsi-.unnumbered}

O RSI tem uma correlação com os dados de campo melhor que a do LSI:


<a id="eq:RSI"></a>

\[
\mathrm{RSI} = 2\,\mathrm{pH}_{s} - \mathrm{pH}\tag{29}
\]


A interpretação é dada na Tabela [6](#tab:RSI).



<a id="tab:RSI"></a>



|   RSI    | Tendência                              |
|:--------:|:---------------------------------------|
| $<4.5$ | Incrustação severa                     |
| 4.5–5.5  | Incrustação intensa                    |
| 5.5–6.5  | Alguma incrustação                     |
| 6.5–7.0  | Estável / leve tendência à incrustação |
| 7.0–8.0  | Estável / levemente corrosivo          |
| 8.0–9.0  | Corrosivo                              |
| $>9.0$ | Altamente corrosivo                    |

Tabela 6: Interpretação do Índice de Estabilidade de Ryznar .



##### Índice de Stiff–Davis (SDI) {#índice-de-stiffdavis-sdi-.unnumbered}

Para soluções de alta força iônica ($I > 0.5$ mol kg$^{-1}$, por exemplo, água do mar e salmouras produzidas), o SDI corrige o efeito da salinidade sobre a solubilidade da calcita:


<a id="eq:SDI"></a>

\[
\mathrm{SDI} = \mathrm{pH} - (p\mathrm{Ca} + p\mathrm{Alk} + K')\tag{30}
\]




<a id="eq:Kprime_SD"></a>

\[
K'(T,I)
    = \bigl[1.845 + 8.0\times10^{-3}\,T_{C}
            - 1.0\times10^{-4}\,T_{C}^{2}\bigr]
      - 0.45\,\sqrt{I} - 0.06\,I\tag{31}
\]


#### Vida útil remanescente {#sec:csm:rul}

A análise de vida útil remanescente (RUL, Remaining Useful Life) segue a API570 e a API 579-1 / ASME FFS-1 .

##### Espessura de retirada {#espessura-de-retirada-.unnumbered}

A espessura mínima requerida conforme a ASME B31.3 §304.1.2 é:


<a id="eq:t_req"></a>

\[
t_{\mathrm{req}}
    = \frac{P\,D}{2(SE + PY)}\tag{32}
\]


em que $P$ é a pressão de projeto (MPa), $D$ o diâmetro externo (mm), $S$ a tensão admissível (MPa), $E$ a eficiência da junta soldada, e $Y = 0.4$ para aço-carbono/aço-liga abaixo de 482 °C. A espessura de retirada é $t_{\mathrm{ret}} = \max(t_{\min}, t_{\mathrm{req}})$.

##### Taxa de corrosão de projeto {#taxa-de-corrosão-de-projeto-.unnumbered}

A taxa de projeto é a mais conservadora entre a taxa do modelo mecanístico e a taxa derivada da inspeção:


<a id="eq:CR_design"></a>

\[
\mathrm{CR}_{\mathrm{design}}
    = \max(\mathrm{CR}_{\mathrm{model}},\;\mathrm{CR}_{\mathrm{measured}})\tag{33}
\]




<a id="eq:CR_measured"></a>

\[
\mathrm{CR}_{\mathrm{measured}}
    = \frac{t_{\mathrm{prev}} - t_{\mathrm{last}}}
           {\Delta t_{\mathrm{insp}}}\tag{34}
\]


##### Cálculo da RUL (API 570 Eq. 6.1) {#cálculo-da-rul-api-570-eq.-6.1-.unnumbered}

A espessura atual estimada é:


<a id="eq:t_current"></a>

\[
t_{\mathrm{current}}
    = t_{\mathrm{last}} - \mathrm{CR}_{\mathrm{design}}\,\Delta t\tag{35}
\]


e a vida útil remanescente:


<a id="eq:RUL"></a>

\[
\mathrm{RUL}
    = \frac{t_{\mathrm{current}} - t_{\mathrm{ret}}}
           {\mathrm{CR}_{\mathrm{design}}}\tag{36}
\]


A vida projetada é limitada a 100 anos, porque uma taxa de corrosão próxima de zero dá um valor ilimitado.

##### Base do componente na execução como extensão {#base-do-componente-na-execução-como-extensão-.unnumbered}

Quando o monitor é executado como extensão, a vida remanescente é avaliada onde a taxa de corrosão é mais alta: a seção da tubulação com a maior taxa ou o segmento do trocador com a maior taxa. A parede é considerada nova, com a sua espessura nominal, porque o fluxograma não guarda um histórico de inspeção, e a pressão de projeto é a pressão de entrada da tubulação ou do lado de processo do trocador. Para uma tubulação, $t_{\min}$ é um mínimo estrutural por diâmetro nominal (1.8 mm até NPS 2, 2.0 mm para NPS 3, 2.3 mm para NPS 4, 2.8 mm para NPS 6 a 18 e 3.1 mm acima), limitado à metade da parede nominal. Para um tubo de trocador, $t_{\min}$ é 60 % da parede nominal, o que corresponde ao critério usual de tamponamento de 40 % de perda de parede. Quando o trocador não tem uma geometria casco e tubos, adota-se um tubo de 19.05 mm $\times$ 2.11 mm.

##### MAWP e intervalo de inspeção {#mawp-e-intervalo-de-inspeção-.unnumbered}

A pressão máxima de trabalho admissível (MAWP) na espessura atual (ASME B31.3) é:


<a id="eq:MAWP"></a>

\[
\mathrm{MAWP}
    = \frac{2\,S\,E\,t_{\mathrm{current}}}{D - 2\,Y\,t_{\mathrm{current}}}\tag{37}
\]


Se $\mathrm{MAWP} < P_{\mathrm{design}}$, é gerado um alerta de redução da classificação (de-rating).

O intervalo de inspeção é definido como o menor valor entre o máximo da categoria de risco e metade da RUL :


<a id="eq:t_insp"></a>

\[
t_{\mathrm{insp}}
    = \min\!\bigl(t_{\mathrm{max,cat}},\;\tfrac{1}{2}\,\mathrm{RUL}\bigr)\tag{38}
\]




<a id="tab:insp_intervals"></a>



| Risco de corrosão | $t_{\mathrm{max,cat}}$ (anos) |
|:------------------|:-------------------------------:|
| Desprezível       |               15                |
| Baixo             |               10                |
| Moderado          |                5                |
| Alto              |                2                |
| Severo            |                1                |

Tabela 7: Intervalos máximos de inspeção por categoria de risco .



#### Dosagem de inibidores químicos {#sec:csm:inhibitors}

Na execução como extensão, o inibidor de corrosão é dimensionado no ponto com a maior taxa de corrosão, e os inibidores de incrustação, no ponto com o maior LSI. Os volumes de injeção usam a vazão volumétrica de líquido da corrente de entrada da hospedeira, com as metas padrão da Tabela [9](#tab:params).

##### Inibidor de corrosão {#inibidor-de-corrosão-.unnumbered}

A eficiência de inibição de aminas e fosfatos formadores de filme segue o modelo de adsorção de Langmuir :


<a id="eq:IE"></a>

\[
\eta = 100\,\bigl[1 - e^{-k_{\mathrm{ads}}\,C_{\mathrm{inh}}}\bigr]\tag{39}
\]




<a id="eq:kads"></a>

\[
k_{\mathrm{ads}}(T)
    = k_{\mathrm{ads}}^{0}\,
      \exp\!\left[-E_{a}\!\left(\frac{1}{T}-\frac{1}{298.15}\right)\right]\tag{40}
\]


Os parâmetros por família de inibidor estão listados na Tabela [8](#tab:inh_params).



<a id="tab:inh_params"></a>



| Tipo | Aplicação | $k_{\mathrm{ads}}^{0}$ (L mg$^{-1}$) | $E_{a}$ (K) |
|:---|:--:|:--:|:--:|
| Imidazolina + amida | CO$_{2}$ | 0.060 | 1200 |
| Imidazolina quaternária | CO$_{2}$/H$_{2}$S | 0.055 | 1500 |
| Sal de zinco + fosfato | O$_{2}$ | 0.040 | — |
| Formador de filme de fosfato de zinco | Geral | 0.050 | — |

Tabela 8: Parâmetros de adsorção das principais famílias de inibidores de corrosão .



A dose requerida e o volume diário de produto são:


<a id="eq:C_inh"></a>

\[
C_{\mathrm{inh}}
    = -\frac{1}{k_{\mathrm{ads}}}\,
       \ln(1 - \eta^{*}), \qquad
  \eta^{*} = 1 - \frac{\mathrm{CR}^{*}}{\mathrm{CR}_{\mathrm{total}}}\tag{41}
\]




<a id="eq:V_prod"></a>

\[
V_{\mathrm{prod}}
    = \frac{C_{\mathrm{inh}}\,Q}{1000\,\chi_{\mathrm{active}}}\tag{42}
\]


em que $Q$ é a vazão do fluido (m$^{3}$ dia$^{-1}$) e $\chi_{\mathrm{active}}$ é a fração mássica do princípio ativo no produto comercial.

##### Inibidores de incrustação: modelo de limiar {#inibidores-de-incrustação-modelo-de-limiar-.unnumbered}

A inibição por limiar se baseia em concentrações subestequiométricas de fosfonato ou de polímero para bloquear o crescimento dos cristais . A dose de limiar para o CaCO$_{3}$ é:


<a id="eq:Cth_CaCO3"></a>

\[
C_{\mathrm{th,CaCO_{3}}}
    = A\,
      \sqrt{\frac{c_{\mathrm{Ca^{2+}}}}{1000}
            \cdot
            \frac{c_{\mathrm{HCO_{3}^{-}}}}{1000}}\;
      (\mathrm{LSI})^{0.6}\;
      e^{0.02(T_{C} - 25)}\;
      (1 + 0.3\sqrt{I})\tag{43}
\]


em que $c$ está em mg L$^{-1}$ e $A = 0.8$ para o HEDP (LSI $< 1.5$) ou $A = 1.8$ para o DTPMP (LSI $\geq 1.5$).

Para o BaSO$_{4}$ :


<a id="eq:Cth_BaSO4"></a>

\[
C_{\mathrm{th,BaSO_{4}}}
    = 0.45\,
      \sqrt{c_{\mathrm{Ba^{2+}}}}\;
      \mathrm{SI}_{\mathrm{Barite}}^{0.7}\;
      e^{0.025(T_{C} - 25)}\;
      (1 + 0.5\sqrt{I})\tag{44}
\]


Quando $\mathrm{SI}_{\mathrm{Barite}} > 2.0$, a inibição por limiar sozinha pode ser insuficiente, e deve-se avaliar a remoção de sulfato por nanofiltração ou a diluição com água produzida.

Para o CaSO$_{4}$ (gipsita / anidrita), são preferidas as misturas de ATMP e poliacrilato:


<a id="eq:Cth_CaSO4"></a>

\[
C_{\mathrm{th,CaSO_{4}}}
    = 1.5\,
      \sqrt{\frac{c_{\mathrm{Ca^{2+}}}}{1000}
            \cdot
            \frac{c_{\mathrm{SO_{4}^{2-}}}}{1000}}\;
      (\mathrm{SI}_{\mathrm{max}} + 1)^{0.7}\;
      e^{0.015(T_{C} - 25)}\tag{45}
\]


O custo diário estimado de produtos químicos é:


<a id="eq:cost"></a>

\[
C_{\mathrm{chem}}
    = c_{\mathrm{unit}}\,
      \sum_{j} V_{\mathrm{prod},j}\tag{46}
\]


em que $c_{\mathrm{unit}}$ é o custo unitário do produto (USD L$^{-1}$; padrão: 3.50 USD L$^{-1}$).

#### Análise incremental em trocadores de calor {#sec:csm:hx}

O gradiente de temperatura ao longo de um trocador de calor altera as constantes de equilíbrio locais, os índices de saturação e as taxas de corrosão. O CSM divide o trocador em $N$ segmentos ($N = 20$ por padrão) com interpolação linear:


<a id="eq:T_segment"></a><a id="eq:Tw_segment"></a>

\[
\begin{align}
  T_{\mathrm{fluid},i}
    &= T_{\mathrm{in}} + \frac{i}{N-1}\,(T_{\mathrm{out}} - T_{\mathrm{in}})
  \tag{47} \\
  T_{\mathrm{wall},i}
    &= T_{w,\mathrm{in}} + \frac{i}{N-1}\,(T_{w,\mathrm{out}} - T_{w,\mathrm{in}})
  \tag{48}
\end{align}
\]


Em cada segmento $i$, a especiação é recalculada na temperatura local com as concentrações analíticas da entrada mantidas (sem precipitação acumulada), e todos os módulos de corrosão e de incrustação são avaliados na temperatura local da parede $T_{\mathrm{wall},i}$.

A frente de precipitação é definida como a posição axial relativa $x_{f}$ em que o LSI cruza o zero, o que indica o início da deposição de CaCO$_{3}$ ao longo do feixe de tubos.

#### Parâmetros de configuração {#sec:csm:params}

Todos os parâmetros configuráveis e os seus valores padrão estão listados na Tabela [9](#tab:params). Quando o monitor é executado como extensão, a geometria, a velocidade, a pressão e a vazão vêm da operação unitária hospedeira (Seções [Vida útil remanescente](#sec:csm:rul) e [Dosagem de inibidores químicos](#sec:csm:inhibitors)), e as outras entradas mantêm os seus valores padrão.



<a id="tab:params"></a>



<table>
<caption>Tabela 9: Parâmetros de configuração do Monitor de Corrosão &amp; Incrustação (Corrosion and Scaling Monitor).</caption>
<thead>
<tr>
<th style="text-align: left;">Parâmetro</th>
<th style="text-align: center;">Unidade</th>
<th style="text-align: center;">Padrão</th>
<th style="text-align: left;">Descrição</th>
</tr>
</thead>
<tbody>
<tr>
<td colspan="4" style="text-align: center;">Table <a href="#tab:params" data-reference-type="ref" data-reference="tab:params">85</a> (continuação)</td>
</tr>
<tr>
<td style="text-align: left;">Parâmetro</td>
<td style="text-align: center;">Unidade</td>
<td style="text-align: center;">Padrão</td>
<td style="text-align: left;">Descrição</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;">Continua na próxima página…</td>
</tr>
<tr>
<td style="text-align: left;">Diâmetro interno</td>
<td style="text-align: center;">m</td>
<td style="text-align: center;">0.1016</td>
<td style="text-align: left;">Diâmetro interno da tubulação</td>
</tr>
<tr>
<td style="text-align: left;">Velocidade do fluido</td>
<td style="text-align: center;">m s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">1.0</td>
<td style="text-align: left;">Velocidade média do escoamento</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(p_{\mathrm{CO_{2}}}\)</span></td>
<td style="text-align: center;">bar</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Pressão parcial de CO<span class="math inline">\(_{2}\)</span> (0 = calcular)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(p_{\mathrm{H_{2}S}}\)</span></td>
<td style="text-align: center;">kPa</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Pressão parcial de H<span class="math inline">\(_{2}\)</span>S (0 = calcular)</td>
</tr>
<tr>
<td style="text-align: left;">O<span class="math inline">\(_{2}\)</span> dissolvido</td>
<td style="text-align: center;">ppb</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Oxigênio dissolvido</td>
</tr>
<tr>
<td style="text-align: left;">Material</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">Aço-carbono</td>
<td style="text-align: left;">Grau do material</td>
</tr>
<tr>
<td style="text-align: left;">Tensão de trabalho</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">200</td>
<td style="text-align: left;">Tensão de operação</td>
</tr>
<tr>
<td style="text-align: left;">Dureza</td>
<td style="text-align: center;">HB</td>
<td style="text-align: center;">200</td>
<td style="text-align: left;">Dureza Brinell</td>
</tr>
<tr>
<td style="text-align: left;">Espessura nominal</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">9.53</td>
<td style="text-align: left;">Espessura nominal da parede</td>
</tr>
<tr>
<td style="text-align: left;">Espessura mínima</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">3.0</td>
<td style="text-align: left;">Espessura mínima admissível</td>
</tr>
<tr>
<td style="text-align: left;">Diâmetro externo</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">114.3</td>
<td style="text-align: left;">Diâmetro externo</td>
</tr>
<tr>
<td style="text-align: left;">Pressão de projeto</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">5.0</td>
<td style="text-align: left;">Pressão de projeto</td>
</tr>
<tr>
<td style="text-align: left;">Tensão admissível</td>
<td style="text-align: center;">MPa</td>
<td style="text-align: center;">138.0</td>
<td style="text-align: left;">Tensão admissível do material</td>
</tr>
<tr>
<td style="text-align: left;">Última espessura medida</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Espessura da última inspeção por UT</td>
</tr>
<tr>
<td style="text-align: left;">Data da última medição</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Data da última inspeção por UT</td>
</tr>
<tr>
<td style="text-align: left;">Espessura anterior</td>
<td style="text-align: center;">mm</td>
<td style="text-align: center;">0</td>
<td style="text-align: left;">Espessura da inspeção anterior</td>
</tr>
<tr>
<td style="text-align: left;">Data da medição anterior</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Data da inspeção anterior</td>
</tr>
<tr>
<td style="text-align: left;">Data de instalação</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">—</td>
<td style="text-align: left;">Data de instalação do componente</td>
</tr>
<tr>
<td style="text-align: left;">Vazão do fluido</td>
<td style="text-align: center;">m<span class="math inline">\(^{3}\)</span> dia<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">100</td>
<td style="text-align: left;">Vazão volumétrica total</td>
</tr>
<tr>
<td style="text-align: left;">Taxa de corrosão alvo</td>
<td style="text-align: center;">mm/ano</td>
<td style="text-align: center;">0.10</td>
<td style="text-align: left;">Meta de taxa de corrosão após a inibição</td>
</tr>
<tr>
<td style="text-align: left;">LSI alvo</td>
<td style="text-align: center;">—</td>
<td style="text-align: center;">0.0</td>
<td style="text-align: left;">Meta do índice de Langelier</td>
</tr>
<tr>
<td style="text-align: left;">Custo do produto químico</td>
<td style="text-align: center;">USD L<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: center;">3.50</td>
<td style="text-align: left;">Custo unitário do produto químico</td>
</tr>
</tbody>
</table>



#### Propriedades de saída {#sec:csm:outputs}

Depois do cálculo, os resultados ficam disponíveis como `ExtraProperties` da operação unitária hospedeira e podem ser acessados pelo editor de objetos do DWSIM, pelo console IronPython e pela API CAPE-OPEN (Tabela [10](#tab:outputs)). Um segmento de tubulação também tem chaves por seção (`CSA_Sec{n}_…`) e perfis por incremento (`CSA_Inc…`); um trocador de calor tem as condições dos seus segmentos com a pior corrosão e a pior incrustação (`CSA_WorstCR_…`, `CSA_WorstLSI_…`).



<a id="tab:outputs"></a>



| Propriedade | Unidade | Descrição |
|:---|:---|:---|
| `CSA_MaxCR_mmyr` | mm/ano | Maior taxa de corrosão total |
| `CSA_MaxLSI` | — | Maior Índice de Saturação de Langelier |
| `CSA_MaxSI_Barite` | — | Maior índice de saturação da barita |
| `CSA_MaxSI_Gypsum` | — | Maior índice de saturação da gipsita |
| `CSA_HasSSCRisk` | — | 1 = risco de SSC; 0 = sem risco |
| `CSA_RUL_yr` | ano | Vida útil remanescente |
| `CSA_CurrentThickness_mm` | mm | Espessura atual estimada |
| `CSA_RetirementThickness_mm` | mm | Espessura de retirada |
| `CSA_MAWP_MPa` | MPa | MAWP na espessura atual |
| `CSA_IntegrityStatus` | — | Situação de integridade (API 570) |
| `CSA_NextInspection` | — | Data da próxima inspeção |
| `CSA_CorrInhib_Dose_ppm` | ppm | Dose de inibidor de corrosão |
| `CSA_ChemCost_USD_day` | USD/dia | Custo diário de produtos químicos |
| `CSA_TreatmentStrategy` | — | Estratégia principal de tratamento |
| `CSA_MarkdownReport` | — | Relatório completo (Markdown) |

Tabela 10: Principais propriedades de saída do Monitor de Corrosão & Incrustação.



