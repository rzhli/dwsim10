# Modelos especializados / pacotes de propriedades

#### Tabelas de vapor IAPWS-IF97

A água é usada como meio de resfriamento ou como fluido de transferência de calor e tem um papel importante no condicionamento de ar. Para a conservação ou para alcançar as propriedades desejadas, a água precisa ser removida das substâncias (secagem). Em outros casos, a água precisa ser adicionada (umidificação). Além disso, muitas reações químicas ocorrem em soluções aquosas. Por isso, muito trabalho foi dedicado ao longo dos anos à investigação e à medição das propriedades da água. As propriedades termodinâmicas, de transporte e outras propriedades da água são mais bem conhecidas do que as de qualquer outra substância. Dados precisos são especialmente necessários para o projeto de equipamentos de usinas termelétricas a vapor (caldeiras, turbinas, condensadores). Nessa área, também é importante que todas as partes envolvidas, por exemplo, as empresas que disputam o fornecimento de equipamentos para uma nova usina a vapor, baseiem os seus cálculos nos mesmos valores de propriedades, porque pequenas diferenças podem produzir diferenças apreciáveis.

Um padrão para as propriedades termodinâmicas da água em uma ampla faixa de temperatura e pressão foi desenvolvido na década de 1960, a 1967 IFC Formulation for Industrial Use (IFC-67). Desde 1967, a IFC-67 tem sido usada para cálculos "oficiais", como os cálculos de garantia de desempenho de ciclos de potência.

Em 1997, a IFC-67 foi substituída por uma nova formulação, a IAPWS Industrial Formulation 1997 for the Thermodynamic Properties of Water and Steam, ou **IAPWS-IF97** de forma abreviada. A IAPWS-IF97 foi desenvolvida em um projeto internacional de pesquisa coordenado pela International Association for the Properties of Water and Steam (IAPWS). A formulação é descrita em um artigo de W. Wagner et al., "The IAPWS Industrial Formulation 1997 for the Thermodynamic Properties of Water and Steam," ASME J. Eng. Gas Turbines and Power, Vol. 122 (2000), pp. 150-182, e em vários livros de tabelas de vapor, entre eles ASME Steam Tables e Properties of Water and Steam, de W. Wagner, Springer 1998.

A IAPWS-IF97 divide a superfície termodinâmica em cinco regiões:

- Região 1, para o estado líquido de baixas a altas pressões,

- Região 2, para o estado de vapor e de gás ideal,

- Região 3, para o estado termodinâmico em torno do ponto crítico,

- Região 4, para a curva de saturação (equilíbrio líquido-vapor),

- Região 5, para altas temperaturas acima de 1073.15 K (800 °C) e pressões de até 10 MPa (100 bar).

Para as regiões 1, 2, 3 e 5, os autores da IAPWS-IF97 desenvolveram equações fundamentais de altíssima precisão. As regiões 1, 2 e 5 são cobertas por equações fundamentais para a energia livre de Gibbs g(T,p), e a região 3 por uma equação fundamental para a energia livre de Helmholtz f(T,v). Todas as propriedades termodinâmicas podem então ser calculadas a partir dessas equações fundamentais com as relações termodinâmicas adequadas. Para a região 4, foi desenvolvida uma equação da pressão de saturação.

Nas aplicações de engenharia química, interessam principalmente as regiões 1, 2 e 4 e, em certa medida, também a região 3. A faixa de validade dessas regiões, as equações para o cálculo das propriedades termodinâmicas e as referências estão resumidas no Anexo 1. As equações da região 5, de alta temperatura, devem ser consultadas nas referências. Para as regiões 1 e 2, as propriedades termodinâmicas são dadas em função da temperatura e da pressão, e para a região 3 em função da temperatura e da densidade. Para outras variáveis independentes, normalmente é necessário um cálculo iterativo. A IAPWS-IF97 fornece as chamadas equações inversas, que permitem o cálculo direto das propriedades em função de alguns outros conjuntos de variáveis (veja as referências).

A precisão das equações e a consistência ao longo das fronteiras entre as regiões são mais do que suficientes para as aplicações de engenharia.

Mais informações sobre a formulação das Tabelas de Vapor IAPWS-IF97 (*IAPWS-IF97 Steam Tables*) podem ser encontradas em <http://www.thermo.ruhr-uni-bochum.de/en/prof-w-wagner/software/iapws-if97.html?id=172>.

#### Água do mar IAPWS-08

O pacote de propriedades Água do Mar IAPWS-08 (*IAPWS-08 Seawater*) se baseia na biblioteca **Seawater-Ice-Air (SIA)**. A biblioteca Seawater-Ice-Air (SIA) contém as sub-rotinas **TEOS-10** para avaliar uma ampla gama de propriedades termodinâmicas da água pura (com a IAPWS-95), da água do mar (com a IAPWS-08 para a parte salina), do gelo Ih (com a IAPWS-06) e do ar úmido (com Feistel et al. (2010a), IAPWS (2010)).

A **TEOS-10** se baseia em uma formulação da função de Gibbs, da qual todas as propriedades termodinâmicas da água do mar (densidade, entalpia, entropia, velocidade do som etc.) podem ser derivadas de maneira termodinamicamente consistente. A TEOS-10 foi adotada pela Comissão Oceanográfica Intergovernamental na sua 25ª Assembleia, em junho de 2009, para substituir a EOS-80 como a descrição oficial das propriedades da água do mar e do gelo nas ciências do mar.

Uma mudança significativa em relação à prática anterior é que a TEOS-10 usa a salinidade absoluta SA (fração mássica de sal na água do mar), em vez da salinidade prática SP (que é essencialmente uma medida da condutividade da água do mar), para descrever o teor de sal da água do mar. As salinidades oceânicas agora têm unidades de g/kg.

A salinidade absoluta (g/kg) é uma unidade SI de concentração. As propriedades termodinâmicas da água do mar, como a densidade e a entalpia, agora são expressas corretamente como funções da salinidade absoluta, e não como funções da condutividade da água do mar. Como a composição da água do mar varia no espaço, a salinidade absoluta não é simplesmente proporcional à salinidade prática; a TEOS-10 contém procedimentos para corrigir esses efeitos.

Mais informações sobre a biblioteca SIA podem ser encontradas em <http://www.teos-10.org/software.htm>.

#### Black-Oil

Quando os fluidos escoam de um reservatório de petróleo até a superfície, a pressão e a temperatura diminuem. Isso afeta o equilíbrio gás/líquido e as propriedades das fases gás e líquida. O modelo black-oil permite estimar essas propriedades a partir de um mínimo de dados de entrada.

O modelo black-oil emprega 2 pseudocomponentes:

1.  Óleo, que normalmente é definido como o óleo produzido, nas condições de tanque.

2.  Gás, que então é definido como o gás produzido nas condições padrão atmosféricas.

A hipótese básica do modelo é que o gás pode se dissolver na fase líquida de hidrocarbonetos, mas o óleo não se dissolve na fase gasosa. Isso implica que a composição da fase gasosa é considerada a mesma em todas as pressões e temperaturas.

A hipótese do modelo black-oil é razoável para misturas de componentes pesados e leves, como muitos óleos de reservatório. A hipótese piora para misturas que contêm muitos componentes intermediários (propano, butano), e é diretamente enganosa para misturas de componentes leves e intermediários, típicas de reservatórios de condensado.

No DWSIM, um conjunto de modelos calcula as propriedades de um fluido black oil para que ele possa ser usado em uma simulação de processo. Os fluidos black oil são definidos no DWSIM por meio de um conjunto mínimo de propriedades:

- Densidade relativa do óleo (SGo) nas condições padrão

- Densidade relativa do gás (SGg) nas condições padrão

- Razão gás-óleo (GOR) nas condições padrão

- Sedimentos básicos e água (%)

Os fluidos black oil são definidos e criados com a ferramenta **Criador de Compostos** (*Compound Creator*). Se vários fluidos black oil forem adicionados a uma simulação, um único fluido é calculado (com base nas propriedades black oil médias) e usado para calcular as condições de equilíbrio e as propriedades das fases das correntes.

O pacote de propriedades Black-Oil é um pacote simplificado para cálculos rápidos de processo que envolvem os fluidos black oil descritos acima. Todas as propriedades exigidas pelas operações unitárias são calculadas com base no conjunto das quatro propriedades básicas (SGo, SGg, GOR e BSW), de modo que os resultados dos cálculos não podem ser considerados precisos de forma alguma. Eles podem apresentar erros de várias ordens de grandeza quando comparados a dados reais.

Para simulações mais precisas de fluidos de petróleo, use as ferramentas de caracterização de petróleo disponíveis no DWSIM junto com um modelo de equação de estado, como Peng-Robinson ou Soave-Redlich-Kwong.

#### CoolProp

O CoolProp é uma biblioteca C++ que implementa equações de estado e propriedades de transporte de fluidos puros e pseudopuros para 114 componentes.

A biblioteca CoolProp fornece atualmente dados termofísicos para 114 fluidos de trabalho puros e pseudopuros. As fontes da literatura para as propriedades termodinâmicas e de transporte de cada fluido estão resumidas em uma tabela do material suplementar (Supporting Information) disponível na referência acima.

Para o pacote de propriedades CoolProp, o DWSIM implementa regras de mistura simples baseadas em médias ponderadas pelas frações mássicas para calcular a entalpia, a entropia, as capacidades caloríficas e a densidade da mistura (e, por consequência, o fator de compressibilidade). Para os cálculos de equilíbrio, o DWSIM precisa dos valores dos coeficientes de fugacidade na temperatura e na pressão do sistema. No pacote de propriedades CoolProp, as fases vapor e líquida são consideradas ideais.

Mais informações sobre o CoolProp podem ser encontradas em <http://www.coolprop.org>.

#### NRTL para Eletrólitos (eNRTL) {#sec:enrtl}

##### Visão geral {#visão-geral-76}

O modelo Electrolyte Non-Random Two-Liquid (eNRTL) calcula coeficientes de atividade para soluções aquosas de eletrólitos dividindo a energia de Gibbs em excesso em duas contribuições aditivas :


<a id="eq:enrtl_split"></a>

\[
\ln\gamma_{i} = \ln\gamma_{i}^{\mathrm{LR}} + \ln\gamma_{i}^{\mathrm{SR}}\tag{1}
\]


em que o termo de longo alcance (LR) representa as interações eletrostáticas íon–íon por meio da equação de Pitzer–Debye–Hückel, e o termo de curto alcance (SR) captura os efeitos de composição local por meio da formulação NRTL.

##### Termo de longo alcance: Pitzer–Debye–Hückel

A força iônica em base de fração molar é


\[
I_{x} = \tfrac{1}{2}\sum_{i} x_{i} z_{i}^{2}
\]


em que $x_{i}$ é a fração molar e $z_{i}$ o número de carga da espécie $i$.

Para um *íon* $i$, a contribuição de longo alcance é 


<a id="eq:pdh_ion"></a>

\[
\ln\gamma_{i}^{\mathrm{PDH}} = -A_{\varphi}\, z_{i}^{2}
    \left[
      \frac{\sqrt{I_{x}}}{1+\rho\sqrt{I_{x}}}
      + \frac{2}{\rho}\ln\!\left(1+\rho\sqrt{I_{x}}\right)
    \right]\tag{2}
\]


em que $\rho = 14.9$ Å é o parâmetro de distância de máxima aproximação (padrão).

Para um *solvente* $s$:


\[
\ln\gamma_{s}^{\mathrm{PDH}} =
    \frac{2\,A_{\varphi}\,M_{s}}{\rho^{3}}
    \left[
      1 + \rho\sqrt{I_{x}}
      - \frac{1}{1+\rho\sqrt{I_{x}}}
      - 2\ln\!\left(1+\rho\sqrt{I_{x}}\right)
    \right]
\]


com $M_{s} = 0.018015$ kg/mol para a água.

O parâmetro de Debye–Hückel $A_{\varphi}$ (mol$^{1/2}$ kg$^{-1/2}$) depende da temperatura e das propriedades do solvente:


\[
A_{\varphi} = \frac{1}{3}
    \left(\frac{2\pi N_{\mathrm{A}}\rho_{s}}{1000}\right)^{\!1/2}
    \left(\frac{e^{2}}{\varepsilon\, k_{\mathrm{B}}\, T}\right)^{\!3/2}
\]


em que $N_{\mathrm{A}}$ é o número de Avogadro, $\rho_{s}$ a massa específica do solvente (kg/m$^{3}$), $e$ a carga elementar, $\varepsilon$ a constante dielétrica e $k_{\mathrm{B}}$ a constante de Boltzmann.

##### Termo de curto alcance: NRTL de composição local

A contribuição de curto alcance segue a teoria de dois líquidos de Renon & Prausnitz , estendida a eletrólitos por Chen & Evans . Duas hipóteses principais são adotadas: (1) eletroneutralidade local em torno de cada espécie central, e (2) repulsão entre íons de mesma carga (íons de carga idêntica não são vizinhos imediatos).

O elemento da matriz $G$ do NRTL é


\[
G_{ij} = \exp\!\left(-\alpha\,\tau_{ij}\right)
\]


em que $\alpha = 0.2$ (padrão para pares molécula–íon) é o parâmetro de não aleatoriedade e $\tau_{ij}$ é o parâmetro de energia de interação binária.

###### Parâmetros água–eletrólito

Para um único sal $\ce{C_{\nu+}A_{\nu-}}$ dissolvido em água, são necessários dois parâmetros assimétricos $\tau$: $\tau_{w,ca}$ (água em torno do par cátion–ânion) e $\tau_{ca,w}$ (par iônico em torno da água). A dependência com a temperatura é expressa pela forma de Gibbs–Helmholtz de três parâmetros de Hossain, Bhattacharia e Chen :


<a id="eq:tau_T"></a>

\[
\tau_{ij}(T) = \Delta g_{ij}
                + \Delta h_{ij}\!\left(\frac{1}{T} - \frac{1}{T_\mathrm{ref}}\right)
                + \Delta c_{p,ij}\!\left(\frac{T_\mathrm{ref}-T}{T} + \ln\frac{T}{T_\mathrm{ref}}\right)\tag{3}
\]


com $T_\mathrm{ref} = 298.15$ K. $\tau_{ij}$, $\Delta g_{ij}$ e $\Delta c_{p,ij}$ são adimensionais; $\Delta h_{ij}$ tem unidade de K. Em $T = T_\mathrm{ref}$, a expressão se reduz a $\tau_{ij} = \Delta g_{ij}$, então os coeficientes $\Delta g$ são numericamente idênticos aos valores $\tau_{w,ca}$ e $\tau_{ca,w}$ na temperatura de referência.

###### Coeficiente de atividade de um solvente



\[
\ln\gamma_{m}^{\mathrm{SR}}
  = \sum_{c,a} \left(x_{c} + x_{a}\right)
    \left(
      \frac{x_{m}\,G_{m,c}\,\delta\tau_{m,c}}{D_{c}}
      +\frac{x_{m}\,G_{m,a}\,\delta\tau_{m,a}}{D_{a}}
    \right)
\]


em que $\delta\tau_{m,c} = \tau_{m,c} - \sum_{j} x_{j} G_{j,c}\tau_{j,c} / D_{c}$, $D_{c} = x_{m} G_{m,c} + x_{a} G_{a,c}$, e de forma análoga para o ânion.

###### Coeficiente de atividade de um cátion



\[
\ln\gamma_{c}^{\mathrm{SR}}
  = \sum_{m,a} \frac{G_{m,c}}{D}
    \left(\tau_{m,c} - \frac{\sum_{j} x_{j} G_{j,c}\tau_{j,c}}{D}\right),
  \qquad
  D = \sum_{m} x_{m} G_{m,c} + \sum_{a'} x_{a'} G_{a',c}
\]


A expressão para um ânion é simétrica, com os papéis de cátions e ânions trocados.

##### Coeficiente de atividade iônico médio

O coeficiente de atividade iônico médio do sal $\mathrm{C}_{\nu_{+}}\mathrm{A}_{\nu_{-}}$ é


\[
\ln\gamma_{\pm} =
    \frac{\nu_{+}\ln\gamma_{c} + \nu_{-}\ln\gamma_{a}}{\nu_{+} + \nu_{-}}
\]


##### Parâmetros

| Símbolo | Descrição | Padrão |
|:---|:---|:---|
| $\alpha$ | Parâmetro de não aleatoriedade (molécula–íon) | 0.2 |
| $\varepsilon$ | Constante dielétrica do solvente | 78.54 |
| $\rho_{s}$ | Massa específica do solvente (kg/m$^{3}$) | 997.0 |
| $\rho$ | Parâmetro de máxima aproximação de Pitzer–DH (Å) | 14.9 |
| $\tau_{w,ca}$ | Parâmetro de energia água–eletrólito | ajustado |
| $\tau_{ca,w}$ | Parâmetro de energia eletrólito–água | ajustado |
| $\Delta g_{ij}$ | Coeficiente de energia de Gibbs de $\tau_{ij}(T)$ | ajustado |
| $\Delta h_{ij}$ | Coeficiente entálpico de $\tau_{ij}(T)$ (K) | ajustado |
| $\Delta c_{p,ij}$ | Coeficiente de capacidade calorífica de $\tau_{ij}(T)$ | ajustado |
| $T_\mathrm{ref}$ | Temperatura de referência para $\tau_{ij}(T)$ | 298.15 K |

Parâmetros do modelo eNRTL

##### Faixa de validade e validação {#sec:enrtl_validity}

| Propriedade | Faixa recomendada |
|:---|:---|
| Temperatura | 273–473 K (0–200 $^{\circ}$C) para o conjunto de parâmetros base |
| Força iônica | 0–6 mol/kg para os sais ajustados; até a saturação quando validado |
| Pressão | 1–500 bar (sem parâmetros explícitos de pressão; usa vapor de gás ideal) |
| Solvente | Somente água (a extensão para solventes mistos não está implementada) |
| Equilíbrios ácido–base | Tratados por meio de reações de equilíbrio definidas no fluxograma |

Faixa de operação recomendada do eNRTL

###### Banco de parâmetros

A implementação do eNRTL no DWSIM inclui o arquivo de parâmetros JSON `enrtl_parameters.json`, que contém **137 pares $\tau$ água–eletrólito**: 45 do ajuste original de Chen & Evans  (NaCl, KCl, LiCl, HCl, NaBr, KBr, NaI, NaOH, KOH, NaNO$_3$, KNO$_3$, NH$_4$Cl, Na$_2$SO$_4$, K$_2$SO$_4$, CaCl$_2$, MgCl$_2$, BaCl$_2$, MgSO$_4$, CaSO$_4$, H$_2$SO$_4$, mais 25 pares adicionais 1–1, 1–2, 2–1 e 3–1) e 92 entradas ajustadas automaticamente a partir dos parâmetros de Pitzer de sal único de Kim & Frederick  (haletos de metais de transição, percloratos, nitratos, sulfatos e alguns sais 1–1 de oxoânions). A dependência com a temperatura é codificada com a forma de três parâmetros da Eq. [3](#eq:tau_T) quando há dados calorimétricos medidos disponíveis; caso contrário, os coeficientes $\Delta h$ e $\Delta c_{p}$ valem zero por padrão.

###### Domínios de aplicação

- **Química de água de resfriamento e de água de processo:** soluções diluídas de eletrólitos mistos para análise de pH, condutividade e precursores de corrosão.

- **Manuseio de salmouras e processos geotérmicos:** correntes concentradas de cloretos e sulfatos de Na/K/Ca/Mg até o limite de validade de $\sim$<!-- -->6 mol/kg.

- **Tratamento de gases ácidos com eletrólitos fortes:** sistemas de água ácida e amônia–carbonato em que as reações de dissociação são adicionadas ao conjunto de reações do fluxograma.

- **Cristalização de sais:** fluxogramas de cristalização fracionada acoplados ao solver de equilíbrio, expondo reações de precipitação $\Delta G^{\circ}$.

###### Validação frente a $\gamma_{\pm}$ experimental

Para os sais do conjunto `water_electrolyte_pairs`, a implementação reproduz as correlações publicadas de Chen–Evans dentro da precisão numérica. Para o subconjunto de Kim–Frederick ajustado automaticamente, os resíduos frente aos dados isopiésticos / de FEM de Robinson & Stokes  são tipicamente $\chi^{2} < 10^{-2}$ no intervalo de $m = 0.05\,m_{\max}$ a $0.95\,m_{\max}$ (sendo $m_{\max}$ a molalidade de saturação documentada de cada sal), com os maiores desvios restritos à cauda de $m$ alto dos sistemas com forte pareamento iônico (notadamente FeCl$_3$, ZnBr$_2$, ZnI$_2$).

###### Pitzer como alternativa para pares sem parâmetros

Quando um sal encontrado durante a execução não tem uma entrada $\tau$ em `enrtl_parameters.json`, mas um conjunto de parâmetros de Pitzer de sal único está disponível no arquivo complementar `pitzer_parameters.json` (veja a Seção [Banco de dados de parâmetros de Pitzer para sais simples (`pitzer_parameters.json`)](#sec:pitzer_database)), o pacote de propriedades emite um aviso no log do fluxograma que identifica o par e informa os valores de Pitzer $\beta^{0}$, $\beta^{1}$, $C^{\varphi}$ disponíveis. Fora isso, o par desconhecido contribui com $\tau = 0$ para o termo de curto alcance (contribuição residual ideal; nesse caso, apenas o termo de longo alcance de Pitzer–Debye–Hückel fica ativo).

#### UNIQUAC Estendido {#sec:exuniquac}

##### Visão geral {#visão-geral-77}

O modelo UNIQUAC Estendido (*Extended UNIQUAC*) de Thomsen et al.  calcula coeficientes de atividade para a água e as espécies iônicas em soluções aquosas de eletrólitos. Ele acrescenta um termo eletrostático de Debye–Hückel estendido à expressão UNIQUAC padrão :


<a id="eq:uniquac_split"></a>

\[
\ln\gamma_{i} =
    \ln\gamma_{i}^{\mathrm{comb}}
    + \ln\gamma_{i}^{\mathrm{res}}
    + \ln\gamma_{i}^{\mathrm{DH}}\tag{4}
\]


##### Termo combinatorial

O termo combinatorial (entrópico) tem a forma UNIQUAC padrão:


\[
\ln\gamma_{i}^{\mathrm{comb}}
  = \ln\frac{\Phi_{i}}{x_{i}}
    + 1 - \frac{\Phi_{i}}{x_{i}}
    - \frac{Z}{2}\,q_{i}
      \left[\ln\frac{\Theta_{i}}{\Phi_{i}} + 1 - \frac{\Theta_{i}}{\Phi_{i}}\right]
\]


em que $Z = 10$ é o número de coordenação da rede,


\[
\Phi_{i} = \frac{r_{i}\,x_{i}}{\displaystyle\sum_{j} r_{j}\,x_{j}},
  \qquad
  \Theta_{i} = \frac{q_{i}\,x_{i}}{\displaystyle\sum_{j} q_{j}\,x_{j}}
\]


e $r_{i}$, $q_{i}$ são os parâmetros de volume e de área superficial do UNIQUAC, respectivamente.

###### Correção de diluição infinita para íons

Os íons usam a convenção de referência assimétrica (McInnes). O termo combinatorial em diluição infinita é avaliado em $x_{\mathrm{w}} = 1$:


\[
\ln\gamma_{i}^{\mathrm{comb},\infty}
  = \ln\frac{r_{i}}{r_{\mathrm{w}}}
    + 1 - \frac{r_{i}}{r_{\mathrm{w}}}
    - \frac{Z}{2}\,q_{i}
      \left[
        \ln\frac{q_{i}/q_{\mathrm{w}}}{r_{i}/r_{\mathrm{w}}}
        + 1 - \frac{q_{i}/q_{\mathrm{w}}}{r_{i}/r_{\mathrm{w}}}
      \right]
\]


##### Termo residual

O termo residual (entálpico) é


\[
\ln\gamma_{i}^{\mathrm{res}} = q_{i}
    \left[
      1 - \ln\!\left(\sum_{j}\Theta_{j}\,\psi_{ji}\right)
        - \sum_{j}\frac{\Theta_{j}\,\psi_{ij}}{\sum_{k}\Theta_{k}\,\psi_{kj}}
    \right]
\]


em que o parâmetro de interação de segmentos do UNIQUAC é


\[
\psi_{ji}(T) = \exp\!\left(-\frac{u_{ji}(T) - u_{ii}(T)}{T}\right)
\]


com uma dependência linear das energias de interação com a temperatura:


<a id="eq:uT"></a>

\[
u_{ij}(T) = u_{ij}^{0} + u_{ij}^{T}\,(T - 298.15)\tag{5}
\]


A mesma correção de diluição infinita é aplicada aos íons: $\ln\gamma_{i}^{\mathrm{res},*} =
 \ln\gamma_{i}^{\mathrm{res}} - \ln\gamma_{i}^{\mathrm{res},\infty}$.

##### Termo eletrostático de Debye–Hückel

Seguindo a formulação de Debye–Hückel estendida de Sander et al. , a contribuição eletrostática é:

Para um *íon* $i$:


<a id="eq:dh_ion"></a>

\[
\ln\gamma_{i}^{\mathrm{DH}}
  = -\frac{A(T)\,z_{i}^{2}\,\sqrt{I_{x}}}{1 + b\sqrt{I_{x}}}\tag{6}
\]


Para a *água*:


<a id="eq:dh_water"></a>

\[
\ln\gamma_{\mathrm{w}}^{\mathrm{DH}}
  = \frac{2\,A(T)\,M_{\mathrm{w}}}{b^{3}}
    \left[
      1 + b\sqrt{I_{x}}
      - \frac{1}{1+b\sqrt{I_{x}}}
      - 2\ln\!\left(1+b\sqrt{I_{x}}\right)
    \right]\tag{7}
\]


em que $b = 1.5$ (kg/mol)$^{1/2}$ e $M_{\mathrm{w}} = 0.018015$ kg/mol.

O parâmetro de Debye–Hückel $A(T)$ é dado pelo ajuste polinomial válido de 240 K a 540 K :


<a id="eq:A_T"></a>

\[
A(T) = 1.131 + 1.335\times10^{-3}(T-273.15) + 1.164\times10^{-5}(T-273.15)^{2}\tag{8}
\]


A força iônica em base de fração molar é


\[
I_{x} = \tfrac{1}{2}\sum_{i} x_{i}\,z_{i}^{2}
\]


##### Convenção de referência para os íons

Para as espécies iônicas, o coeficiente de atividade total usa a normalização assimétrica (diluição infinita):


\[
\ln\gamma_{i}^{*} =
    \bigl(\ln\gamma_{i}^{\mathrm{comb}} - \ln\gamma_{i}^{\mathrm{comb},\infty}\bigr)
    + \bigl(\ln\gamma_{i}^{\mathrm{res}} - \ln\gamma_{i}^{\mathrm{res},\infty}\bigr)
    + \ln\gamma_{i}^{\mathrm{DH}}
\]


A água usa a convenção simétrica (Raoult): $\ln\gamma_{\mathrm{w}} =
 \ln\gamma_{\mathrm{w}}^{\mathrm{comb}}
 + \ln\gamma_{\mathrm{w}}^{\mathrm{res}}
 + \ln\gamma_{\mathrm{w}}^{\mathrm{DH}}$.

##### Parâmetros

| Símbolo | Descrição | Padrão / fonte |
|:---|:---|:---|
| $Z$ | Número de coordenação | 10 |
| $r_{i}$ | Parâmetro de volume do UNIQUAC | Thomsen (1997) |
| $q_{i}$ | Parâmetro de área superficial do UNIQUAC | Thomsen (1997) |
| $u_{ij}^{0}$ | Energia de interação base (K) | ajustado |
| $u_{ij}^{T}$ | Coeficiente de temperatura de $u_{ij}$ | ajustado |
| $b$ | Parâmetro $b$ de Debye–Hückel (kg/mol)$^{1/2}$ | 1.5 |
| $A_{0},A_{1},A_{2}$ | Coeficientes polinomiais de $A(T)$ | Eq. [8](#eq:A_T) |

Parâmetros do modelo UNIQUAC Estendido

##### Faixa de validade e validação {#sec:exuniquac_validity}

| Propriedade | Faixa recomendada |
|:---|:---|
| Temperatura | 273–473 K (0–200 $^{\circ}$C) para o conjunto base de Thomsen 1997 |
|  | até 523 K (250 $^{\circ}$C) para os sistemas cobertos por García 2005–2006 |
| Força iônica | 0–6 mol/kg para o conjunto base de 12 íons |
|  | 0–3 mol/kg para metais de transição (quando adicionados a partir de Hashemi 2017) |
| Pressão | 1–1000 bar ($K_{sp}$ dependente da pressão via García 2006, Tabela 5) |
| Solventes | água + metanol + etanol + 1-/2-propanol + 1-/2-butanol |
|  | \+ i-/t-butanol + MEA + MDEA |

Faixa de operação recomendada do UNIQUAC Estendido

###### Abrangência do banco de parâmetros

O arquivo de parâmetros JSON distribuído `ExtendedUNIQUAC_Parameters.json` contém:

- **31 espécies com valores $r,q$ completos:** o conjunto base de 12 íons de Thomsen 1997 (H$_2$O, H$^{+}$, Na$^{+}$, K$^{+}$, NH$_4^{+}$, Cl$^{-}$, SO$_4^{2-}$, HSO$_4^{-}$, NO$_3^{-}$, OH$^{-}$, CO$_3^{2-}$, HCO$_3^{-}$, S$_2$O$_8^{2-}$); a extensão para alcalinoterrosos Ca$^{2+}$, Ba$^{2+}$, Sr$^{2+}$, Mg$^{2+}$ (García 2005, 2006); Cs$^{+}$ (Pereda 2000); os sete álcoois metanol, etanol, 1-/2-propanol, 1-/2-/i-/t-butanol (Thomsen 2004B ); CO$_2$(aq) e H$_2$NCOO$^{-}$ (Faramarzi 2009 ); e as cinco espécies de alcanolaminas MEA, MEAH$^{+}$, carbamato de MEA, MDEA, MDEAH$^{+}$.

- **$\sim$<!-- -->120 parâmetros de interação binária** ($u_{ij}^{0},
          u_{ij}^{T}$): termos cátion–ânion, cátion–neutro, ânion–neutro, íon–solvente e de autointeração que cobrem as combinações de espécies efetivamente ajustadas nas publicações de origem.

- **Parâmetros de dependência com a pressão** ($\alpha$, $\beta$ em $\ln K_{sp}(P)/K_{sp}(P_{0}) = \alpha\,(P{-}P_{0}) +
          \beta\,(P{-}P_{0})^{2}$) para BaSO$_4$, SrSO$_4$, CaSO$_4$, CaSO$_4{\cdot}2$H$_2$O, NaCl e CaCO$_3$ de García 2006, Tabela 5.

- **Dados termodinâmicos de estado padrão** ($\Delta G_{f}^{\circ}$, $\Delta H_{f}^{\circ}$, $C_{p}^{\circ}(T)$) para cada espécie, consistentes com as tabelas originais do NBS de Wagman .

###### Domínios de aplicação

- **Previsão de incrustação geotérmica:** índices de saturação de CaSO$_4$, BaSO$_4$, SrSO$_4$, CaCO$_3$ e MgCO$_3$ em águas produzidas, nas condições de campo ($T,P$) (García 2005, 2006).

- **Cristalização industrial:** cristalização fracionada de Na$_2$SO$_4{\cdot}10$H$_2$O, K$_2$SO$_4$, NaHCO$_3$ e outros hidratos de Thomsen 1997 com equilíbrio sólido–líquido–vapor rigoroso.

- **Processos com sais em solventes mistos:** sistemas metanol-, etanol- e butanol-água-sal para cristalização por deslocamento de solvente (Iliuta 2000 , Thomsen 2004B ).

- **Captura de CO$_2$ pós-combustão:** modelagem de absorvedores e regeneradores com MEA e MDEA aquosas, com especiação explícita do carbamato de MEA (Faramarzi 2009 ).

- **Tratamento de gases ácidos com aminas mistas:** misturas MEA–MDEA para remoção seletiva de H$_2$S/CO$_2$.

###### Validação cruzada com as fontes primárias

O conjunto de parâmetros distribuído foi conferido linha a linha com as publicações originais: os valores $r,q$ do conjunto base de 12 íons coincidem literalmente com a Tabela 1 da tese de Thomsen 1997 (por exemplo, $r_{\mathrm{Na^{+}}} = 1.4034$, $q_{\mathrm{Cl^{-}}} = 10.197$); os valores $u_{ij}^{0}$ reproduzem as Tabelas 2 e 3 da tese em todas as casas decimais mostradas (por exemplo, $u^{0}(\mathrm{H_2O,Na^{+}}) = 733.286$, $u^{0}(\mathrm{Na^{+},Cl^{-}}) = 1443.23$); as extensões para álcoois e alcanolaminas coincidem com Thomsen 2004B e Faramarzi 2009 dentro do arredondamento.

###### Ressalva sobre a convenção: metais de transição

Para Fe$^{2+/3+}$, Cu$^{2+}$, Zn$^{2+}$, Ni$^{2+}$, Co$^{2+}$, Mn$^{2+}$, Cd$^{2+}$, Pb$^{2+}$, Ag$^{+}$, Al$^{3+}$, Cr$^{3+}$ e cátions de metais pesados semelhantes, o JSON **não** contém parâmetros na convenção de Thomsen (os únicos ajustes publicados do UNIQUAC Estendido para essas espécies estão em Hashemi 2017 , que usa uma convenção não padrão para o H$^{+}$ que é incompatível com o restante do conjunto de parâmetros). Durante a execução, os valores $u_{ij}$ ausentes valem zero, então os metais de transição contribuem apenas por meio do termo de longo alcance de Pitzer–Debye–Hückel e do termo combinatorial $r{=}q{=}1$ de reserva. Para esses íons, use o modelo eNRTL, em que os valores $\tau$ derivados de Pitzer estão disponíveis.

#### Água Ácida (modelo de Edwards) {#sec:sourwater}

##### Visão geral {#visão-geral-78}

O modelo Água Ácida (*Sour Water*) é baseado na formulação de ELV em termos de fugacidade de Edwards, Maurer, Newman e Prausnitz . Ele se destina a sistemas aquosos que contêm $\ce{H2S}$, $\ce{NH3}$, $\ce{CO2}$ e $\ce{HCN}$ dissolvidos em água. Os coeficientes de atividade das espécies moleculares dissolvidas são calculados por uma expressão simplificada de Margules–Pitzer. O pacote encontra os cinco componentes pelo nome (`Water`, `Hydrogen sulfide`, `Ammonia`, `Carbon dioxide`, `Hydrogen cyanide`); uma corrente pode conter qualquer subconjunto deles, em qualquer ordem, junto com outros componentes.

##### Equilíbrio líquido–vapor

A relação de ELV para cada espécie molecular volátil é


<a id="eq:sw_vle"></a>

\[
p_{i} = H_{i}(T)\,c_{i}\,\gamma_{i}\tag{9}
\]


em que $H_{i}(T)$ é a constante de Henry (Pa$\cdot$m$^{3}$/mol), $c_{i}$ (mol/m$^{3}$) a concentração da forma molecular (não dissociada) da espécie, e $\gamma_{i}$ o coeficiente de atividade. A concentração total é obtida a partir das frações molares do líquido como $55\,500\,x_{i}/x_{w}$ mol/m$^{3}$ (solução diluída), e a forma molecular é a fração $\alpha_{0}$ dessa concentração dada pelo modelo de especiação abaixo. A água segue a sua pressão de vapor.

##### Coeficientes de atividade

Seguindo Edwards et al. , o coeficiente de atividade de cada espécie molecular dissolvida depende da força iônica por meio de uma expressão simplificada de Pitzer:


<a id="eq:beta_I"></a>

\[
\ln\gamma_{i} = \beta_{i}\,I\tag{10}
\]


em que $I$ (mol/kg) é a força iônica e $\beta_{i}$ é um parâmetro empírico de interação molécula–íon. Os valores de Edwards et al.  estão listados na Tabela [1](#tab:beta).



<a id="tab:beta"></a>



| Espécie      | $\beta_{i}$ |
|:-------------|:-------------:|
| $\ce{H2S}$ |  $-0.324$   |
| $\ce{NH3}$ |  $-0.190$   |
| $\ce{CO2}$ |  $-0.292$   |
| $\ce{HCN}$ |  $-0.160$   |

Tabela 1: Parâmetros de interação molécula–íon $\beta_{i}$ (kg/mol)



##### Força iônica

A força iônica na fase líquida é


<a id="eq:ionic_strength"></a>

\[
I = \tfrac{1}{2}\sum_{i} c_{i}\,z_{i}^{2}\tag{11}
\]


em que a soma abrange todas as espécies iônicas. Para o sistema de água ácida ($\ce{HS-}$, $\ce{S^{2-}}$, $\ce{NH4+}$, $\ce{HCO3-}$, $\ce{CO3^{2-}}$, $\ce{CN-}$, $\ce{H+}$, $\ce{OH-}$):


\[
I = \tfrac{1}{2}\!\left(
      c_{\ce{HS-}}
    + 4\,c_{\ce{S^{2-}}}
    + c_{\ce{NH4+}}
    + c_{\ce{HCO3-}}
    + 4\,c_{\ce{CO3^{2-}}}
    + c_{\ce{CN-}}
    + c_{\ce{H+}}
    + c_{\ce{OH-}}
  \right)
\]


##### Modelo de especiação

As concentrações iônicas são calculadas a partir das concentrações totais de gás dissolvido e do pH da solução por meio das frações de dissociação. Com $h = 10^{-\mathrm{pH}}$ mol/L:

###### Sistema $\ce{H2S}$:



\[
\alpha_{0}^{\ce{H2S}} = \frac{1}{D_{\ce{H2S}}},
  \quad
  \alpha_{1}^{\ce{H2S}} = \frac{K_{a1}/h}{D_{\ce{H2S}}},
  \quad
  \alpha_{2}^{\ce{H2S}} = \frac{K_{a1}\,K_{a2}/h^{2}}{D_{\ce{H2S}}}
\]


com $D_{\ce{H2S}} = 1 + K_{a1}/h + K_{a1}\,K_{a2}/h^{2}$. Expressões análogas se aplicam aos sistemas $\ce{CO2}$ e $\ce{HCN}$.

###### Sistema $\ce{NH3}$:



\[
\alpha_{\ce{NH3}} = \frac{1}{1 + h/K_{a}^{\ce{NH4+}}},
  \qquad
  \alpha_{\ce{NH4+}} = \frac{h/K_{a}^{\ce{NH4+}}}{1 + h/K_{a}^{\ce{NH4+}}}
\]


##### Dependência das constantes de equilíbrio com a temperatura

Todas as constantes de equilíbrio são corrigidas para a temperatura pela equação de van’t Hoff:


\[
K(T) = K_{25}\exp\!\left[
    -\frac{\Delta H_{\mathrm{rxn}}}{R}
    \left(\frac{1}{T} - \frac{1}{298.15}\right)
  \right]
\]


A Tabela [2](#tab:sw_keq) lista as constantes de referência, de Edwards et al. , e as entalpias de reação com as suas fontes.



<a id="tab:sw_keq"></a>



| Reação | $K_{25}$ | $\Delta H_{\mathrm{rxn}}$ (J/mol) | Fonte de $\Delta H_{\mathrm{rxn}}$ |
|:---|:---|:---|:---|
| $\ce{H2S <=> H+ + HS-}$ | $1.02\times10^{-7}$ | $+22{,}100$ |  |
| $\ce{HS- <=> H+ + S^{2-}}$ | $1.30\times10^{-14}$ | $+50{,}600$ |  |
| $\ce{NH3 + H2O <=> NH4+ + OH-}$ | $1.80\times10^{-5}$ | $+3{,}860$ |  |
| $\ce{CO2 + H2O <=> H+ + HCO3-}$ | $4.30\times10^{-7}$ | $+9{,}150$ |  |
| $\ce{HCO3- <=> H+ + CO3^{2-}}$ | $4.70\times10^{-11}$ | $+14{,}900$ |  |
| $\ce{HCN <=> H+ + CN-}$ | $6.20\times10^{-10}$ | $+43{,}500$ |  |
| $\ce{H2O <=> H+ + OH-}$ | $1.01\times10^{-14}$ | $+55{,}800$ |  |

Tabela 2: Constantes de equilíbrio e entalpias de reação a 25 °C



A entalpia de $\ce{NH3}$ é $\Delta H(K_{w}) - \Delta H(\ce{NH4+ <=> NH3 + H+})
= 55.81 - 51.95$ kJ/mol: $K_{b}$ aumenta por um fator de cerca de 1.2 entre 25 e 100 °C.

As constantes de Henry seguem $H_{i}(T) = H_{i,25}\exp\!\left[-C_{H,i}\left(1/T - 1/298.15\right)\right]$, com os valores da Tabela [3](#tab:sw_henry). O $H_{25}$ do $\ce{H2S}$ e do $\ce{CO2}$ vem das suas solubilidades a 25 °C e 1 atm (0.10 e 0.034 mol/L).



<a id="tab:sw_henry"></a>



| Espécie | $H_{25}$ (Pa$\cdot$m$^{3}$/mol) | $C_{H}$ (K) | Fonte |
|:---|:---|:---|:---|
| $\ce{H2S}$ | $1013$ | 2100 | solubilidade; $C_{H}$ |
| $\ce{NH3}$ | $1.76$ | 4100 | ; $C_{H}$ |
| $\ce{CO2}$ | $2980$ | 2400 | solubilidade; $C_{H}$ |
| $\ce{HCN}$ | $8.4$ | 5000 | ; $C_{H}$ |

Tabela 3: Constantes de Henry a 25 °C para o modelo de água ácida



##### Cálculos de flash

Os valores de $K$ dependem da composição do líquido por meio da especiação, então as rotinas de flash do pacote levam essa dependência em conta:

- **Flash PT:** substituição sucessiva nos valores de $K$ com a equação de Rachford–Rice. Os testes de fase única usam o líquido com o qual cada fase estaria em equilíbrio: a própria alimentação no ponto de bolha, o líquido incipiente $z/K$ no ponto de orvalho.

- **Pontos de bolha e de orvalho:** raízes de $\sum_{i} z_{i}K_{i}(\boldsymbol{z}) = 1$ e $\sum_{i} z_{i}/K_{i}(\boldsymbol{x}_{\mathrm{dew}}) = 1$, em que o líquido incipiente $\boldsymbol{x}_{\mathrm{dew}}$ é encontrado por substituição sucessiva. As duas somas são monotônicas em $T$ e em $\ln P$; cada raiz é isolada em um intervalo a partir da estimativa inicial e encontrada por bisseção.

- **Flashes PV e TV:** para uma fração de vapor entre 0 e 1, a temperatura (ou a pressão) é obtida por bisseção entre os pontos de bolha e de orvalho sobre a fração de vapor de flashes PT.

Para a alimentação de uma coluna de esgotamento (stripper) com 0.6 mol/kg de $\ce{NH3}$ e 0.45 mol/kg de $\ce{H2S}$, a pressão de bolha a 40 °C é 0.22 bar e a temperatura de bolha a 1 atm é 72 °C.

#### Convenção de fugacidade da fase vapor {#sec:vapor_fugacity_mode}

Todo pacote de propriedades de eletrólitos herda a configuração `VaporPhaseFugacityCalculationMode` da classe base `PropertyPackage` do núcleo do DWSIM. Dois modos estão disponíveis:

| Modo | $\varphi_{i}^{V}(T,P,\boldsymbol{y})$ | Faixa de pressão recomendada |
|:---|:---|:---|
| `Ideal` (padrão) | $1$ para não íons, $10^{10}$ para íons/sais | $\lesssim 10$ bar |
| `PengRobinson` | avaliado pela EOS `ThermoPlugs.PR` | até $\sim$<!-- -->200 bar |

Opções de coeficiente de fugacidade da fase vapor

##### Comportamento do modo em cada pacote

| Pacote de propriedades | Comportamento da fugacidade do vapor |
|:---|:---|
| NRTL para Eletrólitos | Alterna entre Ideal e PR por meio do auxiliar |
| UNIQUAC Estendido | Alterna entre Ideal e PR por meio do auxiliar |
| Água Ácida (Edwards) | Alterna entre Ideal e PR por meio do auxiliar |
| H$_2$O–HCl (Pitzer) | Alterna entre Ideal e PR por meio do auxiliar |
|  | \+ correção de Poynting em $p_{\mathrm{HCl}}$ independentemente do modo |
| Glicol (TEG/MEG/DEG) | Herda o despacho `ActivityCoefficientPropertyPackage` da base (PR por padrão) |
| Captura de CO$_2$ | EOS de Peng–Robinson (sempre gás real) |
| Armazenamento de CO$_2$ | EOS de Peng–Robinson com $k_{ij}(\ce{CO2}\text{--}\ce{H2O}) = 0.193$ (sempre gás real) |

Como cada pacote de propriedades de eletrólitos respeita o modo de fugacidade do vapor

###### Quando mudar

O modo padrão `Ideal` é adequado para a grande maioria das aplicações com eletrólitos, em que a fase vapor contém vapor d’água e traços de gases ácidos dissolvidos ($\ce{CO2}$, $\ce{H2S}$, $\ce{HCl}$, $\ce{NH3}$) a uma pressão total próxima da atmosférica. A mudança para `PengRobinson` é recomendada quando:

- A pressão total passa de $\sim$<!-- -->30 bar (tratamento de gás ácido, química de cabeça de poço geotérmico, injeção em águas profundas).

- O vapor contém uma fração molar significativa de CO$_2$, N$_2$, metano ou outros gases cujo desvio da idealidade não é desprezível.

- A validação cruzada com medições de processo a alta pressão mostra que a hipótese de gás ideal subestima a partição dos gases ácidos para a fase gás em mais de $\sim$<!-- -->5 %.

A configuração aparece na aba padrão de configurações do pacote de propriedades (o editor multiplataforma usa `EditPP.PopulateCrossPlatformEditor`); ela é salva no XML do fluxograma por meio do gancho herdado `SaveData`, sob o elemento `<VaporPhaseFugacityCalculationMode>`.

###### Nota de implementação

O auxiliar compartilhado `DWSIM.Extensions.PropertyPackages.Electrolytes.PropertyPackages.VaporFugacityHelper.Calculate` encapsula o despacho: quando o modo é `Ideal`, ele retorna $\varphi = 1$; quando o modo é `PengRobinson`, ele instancia `DWSIM.Thermodynamics.PropertyPackages.ThermoPlugs.PR` e chama a sua rotina `CalcLnFug` com os vetores $T_{c}$, $P_{c}$, $\omega$ e $k_{ij}$ do pacote de propriedades. Íons e sais sempre recebem um valor sentinela $10^{10}$ independentemente do modo, o que basta para excluí-los da fase vapor em qualquer algoritmo de flash padrão.

#### Entalpia e capacidade calorífica de excesso {#sec:gE_deriv}

Os três modelos de coeficiente de atividade (eNRTL, UNIQUAC Estendido e o modelo de Edwards) implementam uma interface comum e fornecem propriedades de excesso derivadas por meio de diferenciação numérica.

A entalpia molar de excesso é obtida a partir da equação de Gibbs–Helmholtz:


\[
H^{\mathrm{E}} = -RT^{2} \sum_{i} x_{i}\,\frac{\partial\ln\gamma_{i}}{\partial T}
  \approx -RT^{2} \sum_{i} x_{i}\,
    \frac{\gamma_{i}(T+\varepsilon) - \gamma_{i}(T)}{\varepsilon}
\]


e a capacidade calorífica molar de excesso por uma segunda diferenciação numérica:


\[
C_{p}^{\mathrm{E}} = \frac{\partial H^{\mathrm{E}}}{\partial T}
  \approx \frac{H^{\mathrm{E}}(T+\varepsilon) - H^{\mathrm{E}}(T)}{\varepsilon}
\]


com $\varepsilon = 0.001$ K nos dois casos.

#### Propriedades de transporte da fase aquosa {#sec:transport}

Os íons dissolvidos modificam as propriedades de transporte do solvente aquoso. As seguintes correlações aditivas por íon são aplicadas como fatores de correção multiplicativos à viscosidade e à condutividade térmica do solvente livre de íons: as regras de mistura subjacentes (`AUX_LIQVISCm` e `AUX_CONDTL`) avaliadas sobre os componentes que não são íons nem sais (a água e os solutos moleculares), com as suas frações renormalizadas. Um líquido sem íons mantém os valores das regras de mistura.

##### Viscosidade: equação de Jones–Dole {#sec:jones_dole}

A equação de Jones–Dole , com a extensão de Kaminsky , relaciona a viscosidade de uma solução eletrolítica com o valor do solvente puro $\eta_{0}$:


<a id="eq:jones_dole"></a>

\[
\frac{\eta}{\eta_{0}}
  = 1
    + A\sqrt{I}
    + \sum_{i} B_{i}(T)\,c_{i}
    + D\,c^{2}\tag{12}
\]


em que $I$ (mol/L) é a força iônica, $c_{i}$ (mol/L) a concentração molar do íon $i$, $c = \tfrac{1}{2}\sum_{i} c_{i}$ a concentração do eletrólito (a concentração do sal de um eletrólito 1:1), $A$ o coeficiente eletrostático de Falkenhagen, $B_{i}$ o *coeficiente B* de Jones–Dole específico do íon, e $D$ o coeficiente quadrático empírico de Kaminsky. Para NaCl 1 mol/kg a 25 °C, o pacote fornece 0.979 mPa$\cdot$s, contra 0.974 mPa$\cdot$s medidos.

###### Coeficiente de Falkenhagen

Usa-se uma expressão aproximada dependente da temperatura: $A \approx 0.005\sqrt{298.15/T}$. Para eletrólitos 1:1 típicos a 25 °C, o termo $A\sqrt{I}$ contribui com menos de 0.5% e só é significativo em concentrações muito baixas .

###### Coeficiente de Kaminsky

Uma média global $D = 0.007$ L$^{2}$/mol$^{2}$ é usada para todos os eletrólitos. Este termo quadrático torna-se relevante acima de $\sim\!1$ mol/L de eletrólito.

###### Coeficientes B

O coeficiente $B$ de Jones–Dole é específico do íon e indica se o íon é um *formador de estrutura* ($B > 0$, aumenta a viscosidade) ou um *quebrador de estrutura* ($B < 0$, diminui a viscosidade) em relação à rede de ligações de hidrogênio da água. $B$ tem uma dependência linear fraca da temperatura :


\[
B_{i}(T) = B_{i}^{25} + \frac{dB_{i}}{dT}\,(T - 298.15)
\]


Valores representativos de Marcus  e de Jenkins & Marcus  estão listados na Tabela [4](#tab:jones_dole_B).



<a id="tab:jones_dole_B"></a>



| Cátion           | $B^{25}$ | Ânion             | $B^{25}$ |
|:-----------------|-----------:|:------------------|-----------:|
| $\ce{H+}$      |  $0.068$ | $\ce{Cl-}$      | $-0.007$ |
| $\ce{Li+}$     |  $0.150$ | $\ce{OH-}$      |  $0.112$ |
| $\ce{Na+}$     |  $0.086$ | $\ce{F-}$       |  $0.107$ |
| $\ce{K+}$      | $-0.007$ | $\ce{Br-}$      | $-0.032$ |
| $\ce{NH4+}$    | $-0.007$ | $\ce{I-}$       | $-0.068$ |
| $\ce{Ca^{2+}}$ |  $0.285$ | $\ce{HCO3-}$    |  $0.032$ |
| $\ce{Mg^{2+}}$ |  $0.385$ | $\ce{CO3^{2-}}$ |  $0.294$ |
| $\ce{Ba^{2+}}$ |  $0.220$ | $\ce{SO4^{2-}}$ |  $0.208$ |
| $\ce{Fe^{2+}}$ |  $0.428$ | $\ce{HS-}$      |  $0.030$ |
| $\ce{Al^{3+}}$ |  $0.744$ | $\ce{NO3-}$     | $-0.046$ |
| $\ce{Fe^{3+}}$ |  $0.690$ | $\ce{CN-}$      |  $0.030$ |

Tabela 4: Coeficientes $B$ de Jones–Dole a 25 °C (L/mol)



###### Implementação

Para os pacotes de propriedades eNRTL e UNIQUAC Estendido (*Extended UNIQUAC*), que trazem espécies iônicas explícitas na corrente de matéria, o fator de correção é calculado diretamente a partir da composição da fase. Para o pacote Água Ácida (*Sour Water*), que incorpora a especiação em valores de $K$ modificados, as concentrações iônicas são primeiro obtidas do seu modelo de especiação (Seção [Água Ácida (modelo de Edwards)](#sec:sourwater)) e depois aplicadas na Eq. [12](#eq:jones_dole).

A correção é limitada ao intervalo $[0.5,\;5.0]$ para evitar a extrapolação além da faixa de concentração em que a correlação é válida.

##### Condutividade térmica: equação de Riedel {#sec:riedel}

A equação de Riedel  fornece uma correção análoga, aditiva por íon, para a condutividade térmica de soluções aquosas de eletrólitos:


<a id="eq:riedel"></a>

\[
\frac{\lambda}{\lambda_{0}}
  = 1 - \sum_{i} \alpha_{i}\,c_{i}\tag{13}
\]


em que $\lambda_{0}$ é a condutividade térmica do solvente livre de íons e $\alpha_{i}$ (L/mol) é o coeficiente de decremento da condutividade térmica específico do íon. Para NaCl 1 mol/kg a 25 °C, o pacote fornece 0.604 W/(m$\cdot$K).

A maioria dos íons *diminui* a condutividade térmica ($\alpha > 0$) porque perturba a rede de ligações de hidrogênio que torna a água uma condutora térmica excepcionalmente eficiente. As exceções notáveis são $\ce{H+}$ e $\ce{OH-}$ ($\alpha < 0$), que *aumentam* $\lambda$ pelo mecanismo de salto de prótons de Grotthuss .

Valores representativos de $\alpha$ compilados de Horvath  estão listados na Tabela [5](#tab:riedel_alpha).



<a id="tab:riedel_alpha"></a>



| Cátion           | $\alpha$ | Ânion             | $\alpha$ |
|:-----------------|-----------:|:------------------|-----------:|
| $\ce{H+}$      | $-0.030$ | $\ce{Cl-}$      | $0.0053$ |
| $\ce{Li+}$     |  $0.023$ | $\ce{OH-}$      | $-0.016$ |
| $\ce{Na+}$     | $0.0044$ | $\ce{F-}$       | $-0.002$ |
| $\ce{K+}$      | $-0.010$ | $\ce{Br-}$      |  $0.019$ |
| $\ce{NH4+}$    | $-0.007$ | $\ce{I-}$       |  $0.035$ |
| $\ce{Ca^{2+}}$ | $0.0045$ | $\ce{HCO3-}$    |  $0.010$ |
| $\ce{Mg^{2+}}$ |  $0.003$ | $\ce{CO3^{2-}}$ |  $0.005$ |
| $\ce{Ba^{2+}}$ |  $0.013$ | $\ce{SO4^{2-}}$ | $-0.003$ |
| $\ce{Fe^{2+}}$ |  $0.009$ | $\ce{HS-}$      |  $0.008$ |
| $\ce{Al^{3+}}$ |  $0.012$ | $\ce{NO3-}$     |  $0.011$ |

Tabela 5: Coeficientes $\alpha$ de Riedel a 25 °C (L/mol)



A implementação segue a mesma estratégia de dois caminhos da correção da viscosidade. O resultado é limitado a $[0.5,\;1.5]$ (uma faixa mais estreita que a da viscosidade, porque o efeito sobre a condutividade térmica costuma ter uma magnitude menor).

#### pH e força iônica da fase aquosa {#sec:ph_ionic}

Todos os pacotes de propriedades de eletrólitos calculam e armazenam as seguintes propriedades da fase aquosa na corrente de matéria após cada cálculo de flash:

##### pH

Para os pacotes eNRTL e UNIQUAC Estendido (*Extended UNIQUAC*), o pH é obtido do resultado de especiação do solver de equilíbrio, que leva em conta todas as reações de dissociação e de associação e as correções por coeficiente de atividade:


\[
\mathrm{pH} = -\log_{10}[\ce{H+}]
\]


O íon hidrogênio é o componente `Hydron` ($\ce{H+}$) ou `Hydronium` ($\ce{H3O+}$).

Para o pacote Água Ácida (*Sour Water*), o pH é calculado pelo `PHSolver` do modelo de Edwards, que resolve o balanço de cargas acoplado do sistema $\ce{H2S}$–$\ce{NH3}$–$\ce{CO2}$–$\ce{HCN}$–$\ce{H2O}$ (Seção [Água Ácida (modelo de Edwards)](#sec:sourwater)).

Para o pacote Captura de CO$_2$ com uma amina, o pH vem da especiação do modelo de amina (Seção [Captura de carbono (eNRTL)](#sec:ccus_capture)); para o pacote Armazenamento de CO$_2$, vem da sua especiação de carbonatos (Seção [Armazenamento de CO$_2$ (Duan–Sun)](#sec:ccus_storage)).

Quando ainda não foi feita uma resolução do equilíbrio (p.ex. durante a inicialização), um pH aproximado de reserva é estimado a partir da composição com a calculadora auxiliar de eletrólitos.

##### Coeficiente osmótico e ponto de congelamento

O coeficiente osmótico e o ponto de congelamento vêm da atividade da água do próprio modelo do pacote, $a_{w} = x_{w}\gamma_{w}$, com $\gamma_{w}$ obtido do coeficiente de fugacidade da água no líquido. A depressão do ponto de congelamento é


\[
\Delta T_{f} = -\frac{R\,T_{f}^{2}}{\Delta H_{\mathrm{fus}}}\,\ln a_{w},
  \qquad T_{f}' = T_{f} - \Delta T_{f}
\]


Para NaCl 1 mol/kg, o pacote NRTL para Eletrólitos (*Electrolyte NRTL*) fornece um coeficiente osmótico de 0.933 (0.936 em Robinson e Stokes ) e um ponto de congelamento de $-3.48$ °C.

##### Força iônica

A força iônica da fase aquosa é calculada como


\[
I = \tfrac{1}{2}\sum_{i} c_{i}\,z_{i}^{2}
\]


Para os pacotes eNRTL e UNIQUAC Estendido (*Extended UNIQUAC*), a soma é feita sobre todas as espécies iônicas retornadas pelo solver de equilíbrio. Para o pacote Água Ácida (*Sour Water*), as concentrações iônicas são obtidas do seu modelo de especiação, que fornece uma força iônica consistente com o pH calculado.

#### H$_2$O–HCl (Pitzer) {#sec:hcl_pitzer}

##### Visão geral {#visão-geral-79}

O pacote de propriedades H$_2$O–HCl implementa o modelo binário de interação iônica de Pitzer com o ajuste de parâmetros em alta temperatura de Ruaya & Seward , validado experimentalmente até 350 $^{\circ}$C e 3 mol/kg de HCl. O HCl é tratado como um eletrólito forte 1–1 totalmente dissociado ($\ce{HCl(aq) -> H+ + Cl-}$); o modelo retorna os coeficientes de atividade iônico médio e de cada íon, a atividade da água, o coeficiente osmótico, o pH da solução, a pressão parcial de HCl, e o calor integral de solução e a capacidade calorífica molar aparente do HCl.

O pacote fornece ainda:

- **Acompanhamento das fases de hidratos cristalinos** para HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O e HCl$\cdot$<!-- -->3H$_2$O em temperaturas abaixo de zero.

- **Correção de Poynting** para a pressão parcial de HCl em pressões elevadas do sistema.

- **Regras de mistura de Harvie–Møller–Weare 1984**  para HCl em salmouras com eletrólitos espectadores (HCl + NaCl, KCl, Na$_2$SO$_4$).

##### Coeficiente de atividade de Pitzer

Para um eletrólito 1–1 com força iônica $I = m_{\mathrm{HCl}}$ na escala de molalidade:


\[
\ln\gamma_{\pm} = f^{\gamma}(I,T) + m\,B^{\gamma}(I,T) + m^{2}\,C^{\gamma}(T)
\]


com o núcleo de Pitzer–Debye–Hückel


\[
f^{\gamma}(I,T) = -A_{\varphi}(T)\!\left[\frac{\sqrt{I}}{1+b\sqrt{I}}
                    + \frac{2}{b}\ln\!\left(1+b\sqrt{I}\right)\right]
\]


em que $b = 1.2$ kg$^{1/2}$/mol$^{1/2}$ é a constante universal de Pitzer e $A_{\varphi}(T)$ é a inclinação de Debye–Hückel (ajuste da Tabela B.1 de Pitzer 1991 que reproduz $A_{\varphi}(298.15) = 0.39150$).

O segundo coeficiente virial segue a forma canônica da Eq. 32 de Pitzer :


\[
B^{\gamma}(I,T) = 2\beta^{0}(T)
    + \frac{2\beta^{1}(T)}{\alpha_{1}^{2}I}
      \left[1 - \left(1 + \alpha_{1}\sqrt{I} - \tfrac{1}{2}\alpha_{1}^{2}I\right)e^{-\alpha_{1}\sqrt{I}}\right]
\]


com $\alpha_{1} = 2.0$. O terceiro coeficiente virial é $C^{\gamma}(T) = \tfrac{3}{2}C^{\varphi}(T)$.

###### Dependência da temperatura de Ruaya–Seward 1987

Os parâmetros de Pitzer dependentes da temperatura $\beta^{0}(T)$ e $\beta^{1}(T)$ seguem a Eq. 20 de Ruaya & Seward (parâmetros ancorados em $T_{\mathrm{ref}} =
298.15$ K):


\[
P(T) = q_{1} + q_{2}\left(\frac{1}{T} - \frac{1}{T_{\mathrm{ref}}}\right)
       + q_{3}\ln\!\left(\frac{T}{T_{\mathrm{ref}}}\right)
       + q_{4}\,(T - T_{\mathrm{ref}})
       + q_{5}\,(T^{2} - T_{\mathrm{ref}}^{2})
\]


com os coeficientes $q$ da Tabela 2 de Ruaya & Seward (reproduzidos na Tabela [6](#tab:hcl_pitzer_params)). $C^{\varphi}$ é intencionalmente igual a zero neste ajuste; para sistemas que exigem a precisão do terceiro coeficiente virial em $m > 3$ e $T < 100~^{\circ}$C, o valor de Pitzer & Mayorga 1973  $C^{\varphi}(298) = 8.0\times10^{-4}$ é a referência padrão.



<a id="tab:hcl_pitzer_params"></a>



| Parâmetro | $q_{1}$ | $q_{2}$ | $q_{3}$ | $q_{4}$ | $q_{5}$ |
|:---|---:|---:|---:|---:|---:|
| $\beta^{0}$ | 0.17416 | $-773.62$ | $-4.5174$ | $8.1556\!\times\!10^{-3}$ | $-2.8525\!\times\!10^{-6}$ |
| $\beta^{1}$ | 0.28799 | $-374.50$ | $-4.1319$ | $1.0855\!\times\!10^{-2}$ | $-9.2990\!\times\!10^{-7}$ |

Tabela 6: Coeficientes dos parâmetros de Pitzer do HCl de Ruaya & Seward (1987)



##### Regras de mistura HMW para salmouras com espectadores

Quando a corrente contém outros eletrólitos (NaCl, KCl, Na$_2$SO$_4$, …), o $\gamma_{\pm}$ binário é corrigido pelos termos de mistura de Harvie–Møller–Weare 1984 :


\[
\begin{align}
  \Delta\ln\gamma_{\mathrm{H^{+}}} &= \sum_{M} m_{M}\!\left[2\,\theta_{\mathrm{H,M}}
                                     + \sum_{X} m_{X}\,\psi_{\mathrm{H,M,X}}\right]  \\
                                  &\quad + \sum_{X<X'} m_{X}m_{X'}\,\psi_{X,X',\mathrm{H}} \\
  \Delta\ln\gamma_{\mathrm{Cl^{-}}} &= \sum_{X} m_{X}\!\left[2\,\theta_{\mathrm{Cl,X}}
                                      + \sum_{M} m_{M}\,\psi_{M,\mathrm{Cl},X}\right]  \\
                                  &\quad + \sum_{M<M'} m_{M}m_{M'}\,\psi_{M,M',\mathrm{Cl}} \\
  \Delta\ln\gamma_{\pm}(\mathrm{HCl}) &= \tfrac{1}{2}\!\left(\Delta\ln\gamma_{\mathrm{H^{+}}} + \Delta\ln\gamma_{\mathrm{Cl^{-}}}\right)
\end{align}
\]


A implementação do DWSIM traz valores de $\theta$ e $\psi$ selecionados da literatura primária; os pares que não estão no banco de dados usam $\theta = \psi = 0$ por padrão, e a implementação recai suavemente na previsão do Pitzer binário com blindagem na força iônica total.



<a id="tab:hmw_db"></a>



| Tipo | Par / Trio | Valor | Fonte |
|:---|:---|:---|---:|
| $\theta$ (cátion–cátion) | H$^{+}$ $|$ Na$^{+}$ | $+0.03416$ | Pierrot 1997  |
| $\theta$ (cátion–cátion) | H$^{+}$ $|$ K$^{+}$ | $+0.005$ | Pitzer 1991  |
| $\theta$ (ânion–ânion) | HSO$_4^{-}$ $|$ SO$_4^{2-}$ | $+0.07$ | Clegg 1994  |
| $\psi$ (c–c–a) | H$^{+}$ $|$ Na$^{+}$ $|$ Cl$^{-}$ | $+0.0002$ | Pierrot 1997 |
| $\psi$ (c–c–a) | H$^{+}$ $|$ K$^{+}$ $|$ Cl$^{-}$ | $-0.011$ | Pitzer 1991 |
| $\psi$ (c–a–a) | H$^{+}$ $|$ Cl$^{-}$ $|$ SO$_4^{2-}$ | $-0.006$ | Harvie 1984  |
| $\psi$ (c–a–a) | Na$^{+}$ $|$ Cl$^{-}$ $|$ SO$_4^{2-}$ | $-0.009$ | Møller 1988  |

Tabela 7: Parâmetros de mistura HMW no pacote de propriedades H$_2$O–HCl



##### Equilíbrio de fases de hidratos cristalinos

Três hidratos HCl$\cdot n$H$_2$O são acompanhados quando as opções correspondentes estão ativadas no editor do pacote de propriedades (padrão: *desligado*, porque a maioria das correntes industriais opera acima de 0 $^{\circ}$C):

| Hidrato | Peritético ($^{\circ}$C) | $m_{\mathrm{sat}}$ no peritético (mol/kg) | Estável abaixo de |
|:---|---:|---:|---:|
| HCl$\cdot$H$_2$O | $-15.4$ | $\sim$<!-- -->18.0 | 258 K |
| HCl$\cdot$<!-- -->2H$_2$O | $-17.7$ | $\sim$<!-- -->19.2 | 255 K |
| HCl$\cdot$<!-- -->3H$_2$O | $-24.4$ | $\sim$<!-- -->19.5 | 249 K |

Hidratos HCl$\cdot n$H$_2$O (Linke & Seidell 1965 )

O produto de solubilidade é calibrado no diagrama de fases experimental, no peritético, e extrapolado por van’t Hoff com valores de $\Delta H_{\mathrm{diss}}$ da literatura:


\[
\ln K_{sp}(T) = \ln K_{sp}(T_{\mathrm{anchor}})
    - \frac{\Delta H_{\mathrm{diss}}}{R}\!\left(\frac{1}{T} - \frac{1}{T_{\mathrm{anchor}}}\right)
\]


com $K_{sp} = (\gamma_{\pm}m)^{2}\,a_{w}^{n}$. O flash do pacote é um flash vapor–líquido: os hidratos não formam uma fase sólida nele, e a sua saturação é informada pela razão de saturação $(\gamma_{\pm}m)^{2}a_{w}^{n}/K_{sp}(T)$. Acima do peritético, $K_{sp} \to \infty$ e o hidrato nunca fica saturado.

##### Pressão parcial de HCl

A pressão parcial de HCl sobre a solução é $p_{\mathrm{HCl}} = K_{H}(T)\,m^{2}\gamma_{\pm}^{2}$, em que $K_{H}$ é o inverso da constante de equilíbrio de $\ce{HCl(g) <=> H+(aq) + Cl-(aq)}$ na escala molal. Ela é integrada a partir de 298.15 K com uma capacidade calorífica de reação constante:


\[
\ln\frac{1}{K_{H}} = \frac{\Delta_{r}G^{\circ}}{RT_{0}}
    + \frac{\Delta_{r}H^{\circ}}{R}\left(\frac{1}{T} - \frac{1}{T_{0}}\right)
    - \frac{\Delta_{r}C_{p}^{\circ}}{R}\left(\ln\frac{T}{T_{0}} + \frac{T_{0}}{T} - 1\right)
\]


com $\Delta_{r}G^{\circ} = -35.929$ kJ/mol, $\Delta_{r}H^{\circ} =
-74.852$ kJ/mol e $\Delta_{r}C_{p}^{\circ} = -165.52$ J/(mol$\cdot$K) das tabelas do NBS  ($K_{H}$ em bar$\cdot$kg$^{2}$/mol$^{2}$, multiplicado por $10^{5}$ para Pa). $K_{H}(298.15~\mathrm{K}) =
0.0508$ Pa$\cdot$kg$^{2}$/mol$^{2}$. A capacidade calorífica é considerada constante, o que não foi verificado acima de cerca de 110 °C.

##### Correção de Poynting

Em pressões do sistema acima da saturação da água, a pressão parcial de HCl inclui um termo de Poynting:


\[
p_{\mathrm{HCl}}(T,P) = K_{H}(T)\,m^{2}\,\gamma_{\pm}^{2}
    \cdot \exp\!\left[\frac{\bar{V}_{\mathrm{HCl}}(P-P_{\mathrm{sat}})}{RT}\right]
\]


com o volume molar parcial $\bar{V}_{\mathrm{HCl}} = 17.8\times10^{-6}$ m$^{3}$/mol (Söhnel & Novotný 1985 ). A correção é desprezível a 1 atm ($<0.01\,\%$), chega a $\sim$<!-- -->7 % a 100 bar e a $\sim$<!-- -->2$\times$ a 1000 bar.

##### Densidade do líquido

Na densidade do líquido, o HCl usa o seu volume molar aparente em água, enquanto o restante do líquido mantém o volume do modelo de eletrólitos:


\[
\phi_{V} = 17.8164 + 0.021512\,\Delta T - 4.9124\times10^{-4}\,\Delta T^{2}
    + \left(0.8850 + 0.005858\,\Delta T\right)\sqrt{m} - 0.00842\,m
\]


em cm$^{3}$/mol, com $\Delta T = T - 298.15$ K. A correlação é um ajuste por mínimos quadrados às densidades da Tabela 2-57 do Perry  (1 a 30 % em massa, 0 a 100 °C, 112 pontos, com desvio de até 0.28 %).

##### Entalpia do líquido

O HCl dissolvido usa a sua entalpia molar aparente na referência de gás ideal do vapor, para que o calor de absorção resulte do balanço de entalpia:


\[
H_{\mathrm{HCl}}^{\mathrm{app}}(m,T) = \Delta_{\mathrm{sol}}H^{\infty}
    + \phi_{L}(m) + \phi_{C_p}(m)\,(T - 298.15~\mathrm{K})
\]


com $\Delta_{\mathrm{sol}}H^{\infty} = \Delta_{f}H^{\circ}(\ce{Cl-},\mathrm{aq})
- \Delta_{f}H^{\circ}(\ce{HCl},\mathrm{g}) = -74.852$ kJ/mol e a entalpia molar aparente relativa $\phi_{L}$ das tabelas do NBS  ($\Delta_{f}H$ do HCl em $n$ $\ce{H2O}$, $n$ = 1 a 50 000) e a capacidade calorífica molar aparente $\phi_{C_p}$ de Parker  a 25 °C, ambas interpoladas em $\sqrt{m}$. A água e os outros componentes mantêm a entalpia do modelo de eletrólitos; a capacidade calorífica do líquido soma $n_{\mathrm{HCl}}\,\phi_{C_p}(m)$. Acima de 55.5 mol/kg (um HCl por água), o termo passa linearmente para o HCl líquido puro.



<a id="tab:hcl_enthalpy"></a>



| Caso | Modelo | Referência |
|:---|---:|---:|
| Calor integral de solução, 5.55 mol/kg, 25 °C (kJ/mol) | $-69.011$ | $-69.011$ (NBS) |
| Calor integral de solução, 15 mol/kg, 25 °C (kJ/mol) | $-59.48$ | $-59.46$ (Parker) |
| HCl(g) + água até 1 mol/kg a partir de 25 °C, saída (°C) | 43.07 | 42.96 |
| HCl(g) + água até 3 mol/kg a partir de 25 °C, saída (°C) | 79.12 | 79.65 |
| Diluição de 15 para 4 mol/kg a 25 °C, saída (°C) | 36.46 | 36.40 |
| $C_{p}$ do líquido, 5.55 mol/kg, 25 °C (kJ/(kg$\cdot$K)) | 3.163 | 3.153 |

Tabela 8: H$_2$O–HCl (Pitzer): calor de solução e mistura adiabática a 1 atm



As temperaturas de referência dos misturadores são cálculos manuais feitos com as tabelas do NBS e de Parker.

##### Cálculos de flash

As pressões parciais da água e do HCl dependem apenas da molalidade de HCl do líquido, de modo que os valores de $K$ variam fortemente com a composição do líquido ($K_{\mathrm{HCl}}$ vai de 0.57 a 0.98 entre $x_{\mathrm{HCl}} = 0.100$ e 0.111 no azeótropo). Por isso o pacote tem um flash próprio:

- **Flash PT:** a incógnita é a fração de HCl $s$ na água mais HCl do líquido. Ela fixa a molalidade e, portanto, as frações $y_{w}(s)$ e $y_{\mathrm{HCl}}(s)$ do vapor; os balanços de água e de HCl dão a fração de vapor de forma fechada, e cada um dos outros componentes se distribui pelo seu próprio valor de $K$. O resíduo $\sum y - 1$ é delimitado a partir da alimentação em direção ao lado oposto do azeótropo em que ela está, e é resolvido pelo método de Brent.

- **Pontos de bolha e de orvalho:** raízes dos logaritmos de $\sum z_{i}K_{i}(\boldsymbol{z})$ e da soma de orvalho, em $T$ ou em $\ln P$; o líquido de orvalho é aquele cujo vapor tem a razão entre HCl e água da alimentação.

- **Flashes PV, TV, PH e PS:** a especificação escolhe a região (sub-resfriado, bifásico ou superaquecido), e a temperatura ou a pressão é resolvida dentro dela.

- As correntes sem água ou sem HCl usam o flash padrão.

A Tabela [9](#tab:hcl_txy) mostra os pontos de bolha e de orvalho a 1 atm. As linhas de amarração dos flashes PT caem sobre essas curvas com diferença de até $5\times10^{-10}$ K.



<a id="tab:hcl_txy"></a>



| % em massa de HCl | $T_{\mathrm{bubble}}$ modelo (°C) | $T_{\mathrm{dew}}$ modelo (°C) | $T_{\mathrm{bubble}}$ Perry (°C) |
|---:|---:|---:|---:|
| 6 | 101.87 | 106.62 | 101.65 |
| 10 | 103.69 | 107.31 | 103.12 |
| 14 | 105.91 | 107.64 | 104.98 |
| 18 | 107.67 | 107.75 | 107.50 |
| 20 | 107.51 | 107.74 | 108.19 |
| 22 | 105.72 | 107.71 | 108.10 |
| 26 | 94.13 | 107.54 | 103.34 |
| 30 | 71.73 | 107.28 | 90.33 |

Tabela 9: H$_2$O–HCl (Pitzer): pontos de bolha e de orvalho a 1 atm comparados com as Tabelas 2-9 e 2-10 do Perry



Um absorvedor que recebe 10 mol/s de HCl gasoso em 1 kg/s de água a 25 °C e 1 atm ferve a 103.95 °C com uma fração de vapor de 0.109, e a entalpia da sua saída é igual à das alimentações; para resfriá-la de volta a 25 °C são necessários 646.07 kW (646.1 kW pelas tabelas do NBS).

##### Faixa de validade e validação {#faixa-de-validade-e-validação}

| Propriedade | Faixa recomendada |
|:---|:---|
| Temperatura | 273–623 K (0–350 $^{\circ}$C) para HCl–H$_2$O binário |
|  | 273–373 K (0–100 $^{\circ}$C) quando $m > 3$ mol/kg |
| Molalidade | 0–6 mol/kg (bem validada) |
|  | 6–16 mol/kg (validada até $\pm 5$ % por extrapolação; aviso emitido acima de 16) |
| Pressão | 1–1000 bar com correção de Poynting |
| Espectadores | NaCl, KCl, Na$_2$SO$_4$ (HMW $\theta/\psi$ disponível); outros íons degradam suavemente |
| Hidratos | HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O, HCl$\cdot$<!-- -->3H$_2$O para $T <$ o respectivo peritético |

Faixa de operação recomendada do H$_2$O–HCl (Pitzer)

###### Validação com Robinson & Stokes 1959 a 25 $^{\circ}$C {#validação-com-robinson-stokes-1959-a-25-circc}

| $m$ (mol/kg) | $\gamma_{\pm}$ (modelo) | $\gamma_{\pm}$ (R&S ) | Desvio |
|---:|---:|---:|---:|
| 0.1 | 0.794 | 0.796 | $-0.3\,\%$ |
| 0.5 | 0.755 | 0.757 | $-0.3\,\%$ |
| 1.0 | 0.804 | 0.809 | $-0.6\,\%$ |
| 3.0 | 1.280 | 1.316 | $-2.7\,\%$ |
| 6.0 | 3.040 | 3.22 | $-5.6\,\%$ |
| 10.0 | 10.65 | 10.4 | $+2.4\,\%$ |

Coeficiente de atividade iônico médio do HCl, modelo vs. experimento

###### Validação com as tabelas do Perry

A Tabela [10](#tab:hcl_perry) compara a pressão parcial de HCl a 25 °C (Tabela 2-10 do Perry) e a densidade a 20 °C (Tabela 2-57) . A 1 atm, o azeótropo de máximo ponto de ebulição resulta em 18.9 % em massa de HCl e 107.75 °C, contra 20.22 % em massa e 108.58 °C medidos.



<a id="tab:hcl_perry"></a>



| % em massa de HCl | $m$ (mol/kg) | $p_{\mathrm{HCl}}$ modelo (Pa) | $p_{\mathrm{HCl}}$ Perry (Pa) | $\rho$ modelo (kg/m$^{3}$) | $\rho$ Perry (kg/m$^{3}$) |
|---:|---:|---:|---:|---:|---:|
| 4 | 1.14 | 0.045 | 0.059 | 1017.5 | 1018.1 |
| 10 | 3.05 | 0.79 | 0.89 | 1047.4 | 1047.4 |
| 18 | 6.02 | 17.2 | 19.7 | 1087.6 | 1087.8 |
| 24 | 8.66 | 184 | 199 | 1118.0 | 1118.7 |
| 30 | 11.75 | 2472 | 2013 | 1148.6 | 1149.3 |

Tabela 10: H$_2$O–HCl (Pitzer): pressão parcial de HCl a 25 °C e densidade a 20 °C, modelo vs. Perry



###### Limitações

- A pressão parcial de HCl fica cerca de 22 % abaixo dos valores tabelados a 6 % em massa ou menos, e 23 % acima deles a 30 % em massa.

- Acima de cerca de 22 % em massa, os pontos de bolha ficam abaixo dos medidos (26 % em massa: 94.1 contra 103.3 °C a 1 atm; Tabela [9](#tab:hcl_txy)).

- $\phi_{C_p}$ é mantido no seu valor a 25 °C; os calores de solução longe de 25 °C, e em particular acima de cerca de 110 °C, são extrapolações.

- Acima de 16 mol/kg a molalidade é limitada, e todo líquido mais concentrado se comporta como ácido a 36.8 % em massa.

- Um sal espectador reduz a atividade da água apenas pela força iônica. Quando há sal no ácido, a fração de vapor salta perto do ponto em que a água líquida termina de evaporar (20 % em massa de HCl com 1 mol/kg de NaCl a 1 atm: de 0.234 para 0.969 em 0.006 K); se uma especificação cai dentro desse salto, o cálculo para com um erro.

- Uma alimentação com um gás permanente dissolvido não tem ponto de bolha; as suas especificações de ponto de bolha usam o flash padrão.

###### Domínios de aplicação

- **Corrosão no topo de refinarias:** pressão parcial de HCl e pH do condensado nos topos da destilação de petróleo, onde a condensação de cloretos no ponto de orvalho provoca a corrosão dos equipamentos.

- **Absorvedores / esgotadores de HCl gasoso:** projeto baseado no ELV de colunas de recuperação de HCl a partir de correntes de gás ácido.

- **Armazenamento criogênico de HCl:** equilíbrio de fases de hidratos para análise de segurança de processos em temperaturas abaixo de zero.

- **Concentração de ácido clorídrico:** destilação azeotrópica e concentração por variação de pressão de HCl aquoso.

- **Acidificação de salmoura de cloro-álcalis:** química de eletrólitos mistos HCl + NaCl + Na$_2$SO$_4$ pelas regras de mistura HMW.

#### Banco de dados de componentes eletrolíticos (`electrolyte.xml`) {#sec:electrolyte_db}

Os pacotes de propriedades de eletrólitos do DWSIM compartilham um único banco de dados XML de componentes, localizado em `Assets/Databases/electrolyte.xml`, com 214 entradas classificadas pelos quatro indicadores booleanos `<Ion>`, `<Salt>`, `<HydratedSalt>` e pelo inteiro `<HydrationNumber>`. Cada componente traz os dados termodinâmicos padrão ($\Delta G_{f}^{\circ}$, $\Delta H_{f}^{\circ}$, $C_{p}^{\circ}$, ponto de fusão $T_{f}$, entalpia de fusão $\Delta H_{\mathrm{fus}}$, densidade do sólido $\rho_{S}$) e a decomposição estequiométrica em íons positivos e negativos.

##### Categorias de componentes

| Categoria | Quantidade | Exemplos |
|:---|---:|:---|
| Cátions | 38 | Na$^{+}$, K$^{+}$, NH$_4^{+}$, Ca$^{2+}$, Fe$^{3+}$, Al$^{3+}$, Cu$^{2+}$, Pb$^{2+}$ |
| Ânions | 41 | Cl$^{-}$, SO$_4^{2-}$, HCO$_3^{-}$, PO$_4^{3-}$, F$^{-}$, CN$^{-}$, MnO$_4^{-}$ |
| Sais anidros | 87 | NaCl, K$_2$SO$_4$, FeCl$_3$, ZnSO$_4$, BaSO$_4$, CaCO$_3$, AgNO$_3$ |
| Sais hidratados | 45 | Na$_2$SO$_4{\cdot}10$H$_2$O, MgCl$_2{\cdot}6$H$_2$O, K$_2$CO$_3{\cdot}1.5$H$_2$O |
| Hidratos cristalinos de HCl | 3 | HCl$\cdot$H$_2$O, HCl$\cdot$<!-- -->2H$_2$O, HCl$\cdot$<!-- -->3H$_2$O |

Categorias em `electrolyte.xml`

###### Extensões recentes (ciclo de versões de 2026)

O banco de dados foi ampliado com $\sim$<!-- -->110 novas espécies iônicas para permitir a hidrometalurgia e uma análise mais ampla de corrosão/incrustação:

- **Cátions:** Ca$^{2+}$, Ba$^{2+}$, Sr$^{2+}$, Fe$^{2+}$, Fe$^{3+}$, Cu$^{+}$, Cu$^{2+}$, Zn$^{2+}$, Mn$^{2+}$, Ni$^{2+}$, Co$^{2+}$, Cd$^{2+}$, Hg$^{2+}$, Pb$^{2+}$, Ag$^{+}$, Al$^{3+}$, Cr$^{3+}$, Rb$^{+}$.

- **Ânions:** F$^{-}$, PO$_4^{3-}$, HPO$_4^{2-}$, H$_2$PO$_4^{-}$, CN$^{-}$, SCN$^{-}$, ClO$_3^{-}$, BrO$_3^{-}$, IO$_3^{-}$, NO$_2^{-}$, SO$_3^{2-}$, HSO$_3^{-}$, S$_2$O$_3^{2-}$, MnO$_4^{-}$, CrO$_4^{2-}$, Cr$_2$O$_7^{2-}$, CH$_3$COO$^{-}$ (acetato), HCOO$^{-}$ (formiato), C$_2$O$_4^{2-}$ (oxalato).

- **Sais:** $\sim$<!-- -->75 novas combinações (cloretos, sulfatos, nitratos, percloratos, fluoretos, fosfatos, cianetos, acetatos e cromatos de Ca/Ba/Sr/Fe/Cu/Zn/Mn/Al/Ni/Pb/Ag), além das entradas complementares Na$_2$CO$_3$, NaHCO$_3$, K$_2$CO$_3$ e da série completa do rubídio.

##### Esquema XML

    <compound>
      <Name>Hydrogen Chloride Monohydrate</Name>
      <Formula>HCl.H2O</Formula>
      <MW>54.479</MW>
      <Ion>False</Ion>
      <Salt>True</Salt>
      <HydratedSalt>True</HydratedSalt>
      <PositiveIon>H+</PositiveIon>
      <NegativeIon>Cl-</NegativeIon>
      <HydrationNumber>1</HydrationNumber>
      <PositiveIonStoichCoeff>1</PositiveIonStoichCoeff>
      <NegativeIonStoichCoeff>1</NegativeIonStoichCoeff>
      <StoichSum>2</StoichSum>
      <Charge>0</Charge>
      <DelGF_kJ_mol>-403.30</DelGF_kJ_mol>
      <DelHf_kJ_mol>-481.60</DelHf_kJ_mol>
      <Cp_J_mol_K>97.0</Cp_J_mol_K>
      <Tf_C>-15.4</Tf_C>
      <Hfus_at_Tf_kJ_mol>14.6</Hfus_at_Tf_kJ_mol>
      <DenS_T_C>-25</DenS_T_C>
      <DenS_g_mL>1.49</DenS_g_mL>
    </compound>

#### Banco de dados de parâmetros de Pitzer para sais simples (`pitzer_parameters.json`) {#sec:pitzer_database}

Um arquivo JSON complementar é distribuído junto com `enrtl_parameters.json`, com **107 conjuntos de parâmetros de Pitzer para eletrólitos simples** de Kim & Frederick , Tabelas I–VI, válidos a 25 $^{\circ}$C. Este banco de dados tem duas finalidades:

1.  **Cálculo direto de $\gamma_{\pm}$** para qualquer composição aquosa de um sal simples pelas equações padrão de Pitzer (forma de Pitzer & Mayorga 1973  e de Harvie & Weare 1980 ).

2.  **Fonte para o ajuste em lote dos parâmetros $\tau$ do eNRTL** pela ferramenta de linha de comando `PitzerToENRTLBatch` incluída, que gera $\gamma_{\pm}(m)$ a partir de Pitzer em vários pontos de molalidade e executa o minimizador de Nelder–Mead `FittingCoreENRTL` existente para produzir um par $(\tau_{w,ca}, \tau_{ca,w})$ no estilo de Chen–Evans (107 $\to$ 92 ajustes bem-sucedidos incorporados ao banco de dados do eNRTL).

##### Cobertura

| Tipo de carga | Quantidade | Sais notáveis |
|:---|---:|:---|
| 1–1 | 23 | NaSCN, KSCN, NaH$_2$PO$_4$, KCH$_3$COO, AgNO$_3$, RbCl, LiNO$_2$ |
| 2–1 | 53 | MgBr$_2$, CaBr$_2$, SrCl$_2$, BaCl$_2$, FeCl$_2$, MnCl$_2$, NiCl$_2$, CoCl$_2$, |
|  |  | CuCl$_2$, ZnCl$_2$, CdCl$_2$, PbCl$_2$, UO$_2$Cl$_2$, Mg(NO$_3$)$_2$, etc. |
| 1–2 | 12 | Na$_2$CO$_3$, Na$_2$SO$_3$, K$_2$CrO$_4$, Cs$_2$SO$_4$, (NH$_4$)$_2$HPO$_4$ |
| 2–2 | 11 | ZnSO$_4$, CdSO$_4$, NiSO$_4$, MnSO$_4$, CuSO$_4$, MgSO$_4$, BeSO$_4$ |
| 3–1 | 8 | AlCl$_3$, ScCl$_3$, CrCl$_3$, FeCl$_3$, Na$_3$PO$_4$, K$_3$PO$_4$, Cr(NO$_3$)$_3$ |

Famílias de sais em `pitzer_parameters.json`

##### Esquema JSON

    {
      "salts_2_1": [
        {
          "id": "ZnCl2",
          "cation": "Zn2+",
          "anion": "Cl-",
          "beta0": 0.08887,
          "beta1": 2.94869,
          "Cphi": 0.00095,
          "m_max": 10.0,
          "table": "III"
        }, ...
      ]
    }

Para eletrólitos 2–2, inclui-se um quarto coeficiente $\beta^{2}$, com $\alpha_{1} = 1.4$ e $\alpha_{2} = 12.0$, segundo Pitzer & Mayorga 1974.

#### Captura de carbono (eNRTL) {#sec:ccus_capture}

##### Visão geral {#visão-geral-80}

O pacote de propriedades Captura de CO$_2$ descreve solventes aquosos de aminas carregados com $\ce{CO2}$, como os dos absorvedores e regeneradores das unidades de captura pós-combustão e de tratamento de gás. Ele cobre cinco solventes: monoetanolamina (MEA), dietanolamina (DEA), metildietanolamina (MDEA), piperazina (PZ) e a mistura de MDEA com piperazina.

O flash trabalha com os componentes aparentes da corrente de matéria: a água, a amina, o $\ce{CO2}$ e quaisquer outros gases. Sempre que o flash precisa das fugacidades de um líquido, o pacote divide esse líquido nas suas espécies verdadeiras (as moléculas e os íons em equilíbrio químico) e calcula os coeficientes de atividade delas com um modelo NRTL de eletrólitos generalizado. No equilíbrio químico, o potencial químico de um componente aparente é igual ao da sua forma molecular, de modo que a fugacidade do $\ce{CO2}$ aparente é a fugacidade do $\ce{CO2(aq)}$ no líquido especiado, e o mesmo vale para a água e a amina. As composições das correntes ficam na base aparente, e o equilíbrio de fases carrega a química. Todos os parâmetros estão compilados no pacote; ele não lê arquivos de dados.

##### Espécies verdadeiras

A Tabela [11](#tab:cap_species) lista as espécies verdadeiras de cada solvente. A MDEA é uma amina terciária e não forma carbamato. A piperazina é uma diamina: além do carbamato, ela forma o carbamato protonado $\mathrm{H^{+}PZCOO^{-}}$, um zwitterion que o modelo trata como um soluto molecular, e o dicarbamato $\mathrm{PZ(COO^{-})_2}$. O íon diprotonado $\mathrm{PZH_2^{2+}}$ fica de fora, como nos modelos de Hilliard  e Frailie ; abaixo de 0.5 mol de $\ce{CO2}$ por mol de alcalinidade, a sua quantidade é desprezível. A mistura MDEA + PZ traz as espécies e as reações das duas aminas em um só líquido, com um balanço de massa para cada amina.



<a id="tab:cap_species"></a>



| Solvente | Espécies verdadeiras |
|:---|:---|
| MEA | $\mathrm{H_2O}$, MEA, $\mathrm{CO_2(aq)}$, $\mathrm{MEAH^{+}}$, $\mathrm{MEACOO^{-}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| DEA | $\mathrm{H_2O}$, DEA, $\mathrm{CO_2(aq)}$, $\mathrm{DEAH^{+}}$, $\mathrm{DEACOO^{-}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| MDEA | $\mathrm{H_2O}$, MDEA, $\mathrm{CO_2(aq)}$, $\mathrm{MDEAH^{+}}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| PZ | $\mathrm{H_2O}$, PZ, $\mathrm{CO_2(aq)}$, $\mathrm{PZH^{+}}$, $\mathrm{PZCOO^{-}}$, $\mathrm{H^{+}PZCOO^{-}}$, $\mathrm{PZ(COO^{-})_2}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |
| MDEA + PZ | $\mathrm{H_2O}$, MDEA, PZ, $\mathrm{CO_2(aq)}$, $\mathrm{MDEAH^{+}}$, $\mathrm{PZH^{+}}$, $\mathrm{PZCOO^{-}}$, $\mathrm{H^{+}PZCOO^{-}}$, $\mathrm{PZ(COO^{-})_2}$, $\mathrm{HCO_3^{-}}$, $\mathrm{CO_3^{2-}}$, $\mathrm{OH^{-}}$, $\mathrm{H^{+}}$ |

Tabela 11: Espécies verdadeiras do pacote Captura de CO$_2$



##### Equilíbrios químicos

O líquido contém as seguintes reações, em que Am representa a amina:


<a id="rxn:cap_r1"></a><a id="rxn:cap_r2"></a><a id="rxn:cap_r3"></a><a id="rxn:cap_r4"></a><a id="rxn:cap_r5"></a><a id="rxn:cap_r6"></a><a id="rxn:cap_r7"></a>

\[
\begin{alignat}
{2}
  \mathrm{H_2O}                     &\;\rightleftharpoons\; \mathrm{OH^{-} + H^{+}}
    &&\qquad \tag{14} \\
  \mathrm{CO_2(aq) + H_2O}          &\;\rightleftharpoons\; \mathrm{HCO_3^{-} + H^{+}}
    &&\qquad \tag{15} \\
  \mathrm{HCO_3^{-}}                &\;\rightleftharpoons\; \mathrm{CO_3^{2-} + H^{+}}
    &&\qquad \tag{16} \\
  \mathrm{AmH^{+}}                  &\;\rightleftharpoons\; \mathrm{Am + H^{+}}
    &&\qquad \text{(each amine)} \tag{17} \\
  \mathrm{AmCOO^{-} + H_2O}         &\;\rightleftharpoons\; \mathrm{Am + HCO_3^{-}}
    &&\qquad \text{(MEA, DEA, PZ)} \tag{18} \\
  \mathrm{H^{+}PZCOO^{-}}           &\;\rightleftharpoons\; \mathrm{PZCOO^{-} + H^{+}}
    &&\qquad \text{(PZ)} \tag{19} \\
  \mathrm{PZ(COO^{-})_2 + H_2O}     &\;\rightleftharpoons\; \mathrm{PZCOO^{-} + HCO_3^{-}}
    &&\qquad \text{(PZ)} \tag{20}
\end{alignat}
\]


As constantes de equilíbrio são constantes termodinâmicas na escala de fração molar:


<a id="eq:cap_keq"></a>

\[
\ln K_{x,r}(T) = \sum_{i} \nu_{i,r}\,\ln\!\left(x_{i}\,\gamma_{i}\right)\tag{21}
\]


em que $\nu_{i,r}$ é o coeficiente estequiométrico da espécie verdadeira $i$ na reação $r$. A água e a amina têm como referência o líquido puro; $\ce{CO2(aq)}$, $\mathrm{H^{+}PZCOO^{-}}$ e os íons têm como referência a diluição infinita em água ($\gamma_{i}^{*} \to 1$ quando $x_{\ce{H2O}} \to 1$).

A maioria das constantes publicadas está na escala de molalidade, com todos os solutos em diluição infinita. O pacote as converte com


<a id="eq:cap_kx_km"></a>

\[
\ln K_{x} = \ln K_{m} + \Delta\nu_{s}\,\ln M_{w}\tag{22}
\]


em que $\Delta\nu_{s}$ é o número de espécies de soluto formadas menos o número de espécies consumidas (sem contar a água) e $M_{w} = 0.018015$ kg/mol. Para as constantes de protonação das aminas, reação [17](#rxn:cap_r4), a amina é então levada à sua referência de líquido puro:


<a id="eq:cap_k4"></a>

\[
\ln K_{x,4} = \ln K_{m,4} + \ln M_{w} + \ln\gamma_{\mathrm{Am}}^{\infty}\tag{23}
\]


com $\gamma_{\mathrm{Am}}^{\infty}$ o coeficiente de atividade da amina em diluição infinita em água, obtido do par NRTL água–amina do próprio modelo, para que a constante e os parâmetros binários permaneçam consistentes. A Tabela [12](#tab:cap_constants) lista as constantes e as suas fontes.

As três constantes de carbamato da piperazina vêm das medições de RMN de $^{1}$H de Ermatchkov, Pérez-Salado Kamps e Maurer  (283 a 333 K), conforme tabeladas por Cullinane  na escala de fração molar, com todos os solutos em diluição infinita em água. Elas são dadas a 313.15 K com uma dependência da temperatura de van ’t Hoff:


<a id="eq:cap_vanthoff"></a>

\[
\ln K(T) = \ln K(313.15\,\mathrm{K})
    - \frac{\Delta H}{R}\left(\frac{1}{T} - \frac{1}{313.15\,\mathrm{K}}\right)\tag{24}
\]


Os valores a 313.15 K são os da fonte. As entalpias de reação foram deslocadas em pequenas quantidades no ajuste dos parâmetros dos pares às pressões parciais e aos calores de $\ce{CO2}$ até 150 °C, porque os dados de RMN terminam em 333 K. As reações [18](#rxn:cap_r5) e [20](#rxn:cap_r7) da PZ são obtidas pela combinação dessas constantes com a reação [15](#rxn:cap_r2), e a PZ é levada à sua referência de líquido puro com $\ln\gamma_{\mathrm{PZ}}^{\infty}$, como na Eq. [23](#eq:cap_k4).



<a id="tab:cap_constants"></a>



| Reação | Correlação | Fonte |
|:---|:---|:---|
| [14](#rxn:cap_r1) | $\ln K_{m} = 140.932 - 13445.9/T - 22.4773\ln T$ | Edwards et al.  |
| [15](#rxn:cap_r2) | $\ln K_{m} = 235.482 - 12092.1/T - 36.7816\ln T$ | Edwards et al.  |
| [16](#rxn:cap_r3) | $\ln K_{m} = 220.067 - 12431.7/T - 35.4819\ln T$ | Edwards et al.  |
| [17](#rxn:cap_r4), MEA | $\mathrm{p}K_{m} = 2677.91/T + 0.3869 + 0.0004277\,T$ | Bates e Pinching , Eq. 10 |
| [17](#rxn:cap_r4), DEA | $\ln K_{m} = -26.5 - 4035/T + 3.44\ln T$ | Posey , Tabela 5.8 |
| [17](#rxn:cap_r4), MDEA | $\ln K_{m} = -59.55 - 1709/T + 8.01\ln T$ | Posey , Tabela 5.8 |
| [17](#rxn:cap_r4), PZ | $\mathrm{p}K_{m} = 9.86$ a 20 °C, entalpia de dissociação 42.87 kJ/mol a 25 °C, $\Delta C_{p} = 75$ J/(mol K) | Hetzer, Robinson e Bates , conforme resumido por Cullinane , Tabela 5.9 |
| [18](#rxn:cap_r5), MEA | $\ln K_{x} = 2.8898 - 3635.09/T$ | Austgen , Tabela 4.1 (25 a 120 °C) |
| [18](#rxn:cap_r5), DEA | $\ln K_{x} = 4.5146 - 3417.34/T$ | Austgen , Tabela 4.1 (25 a 120 °C) |
| $\mathrm{PZ + CO_2(aq)} \rightleftharpoons \mathrm{PZCOO^{-} + H^{+}}$ | $K_{x}(313.15\,\mathrm{K}) = 9.24\times10^{-6}$; $\Delta H = -26.64$ kJ/mol (fonte $-25.3$) | Ermatchkov et al. , via Cullinane , Tabela 5.12 |
| [19](#rxn:cap_r6) | $K_{x}(313.15\,\mathrm{K}) = 1.13\times10^{-11}$; $\Delta H = +33.72$ kJ/mol (fonte $+29.0$) | idem |
| $\mathrm{PZCOO^{-} + CO_2(aq)} \rightleftharpoons \mathrm{PZ(COO^{-})_2 + H^{+}}$ | $K_{x}(313.15\,\mathrm{K}) = 8.86\times10^{-7}$; $\Delta H = -7.12$ kJ/mol (fonte $-6.2$) | idem |

Tabela 12: Constantes de equilíbrio do pacote Captura de CO$_2$ ($T$ em K). $K_{m}$: escala de molalidade, convertida com as Eqs. [22](#eq:cap_kx_km) e [23](#eq:cap_k4); $K_{x}$: escala de fração molar.



##### Coeficientes de atividade

Os coeficientes de atividade das espécies verdadeiras vêm do modelo NRTL de eletrólitos na forma generalizada de Chen e Song , escrita para um solvente misto. A energia de Gibbs em excesso é a soma de um termo de longo alcance e de um termo de curto alcance:


<a id="eq:cap_gex"></a>

\[
\frac{G^{\mathrm{ex}}}{RT} = \frac{G^{\mathrm{ex,PDH}}}{RT} + \frac{G^{\mathrm{ex,lc}}}{RT}\tag{25}
\]


###### Termo de longo alcance

O termo de Pitzer–Debye–Hückel é o mesmo do pacote eNRTL (Seção [NRTL para Eletrólitos (eNRTL)](#sec:enrtl)), com a água como solvente:


<a id="eq:cap_pdh"></a>

\[
\frac{G^{\mathrm{ex,PDH}}}{RT} = -\Big(\sum_{k} n_{k}\Big)
    \left(\frac{1}{M_{w}}\right)^{1/2}
    \frac{4A_{\varphi}I_{x}}{\rho}\,\ln\!\left(1 + \rho I_{x}^{1/2}\right),
  \qquad
  I_{x} = \frac{1}{2}\sum_{i} x_{i} z_{i}^{2}\tag{26}
\]


com o parâmetro de máxima aproximação $\rho = 14.9$ e o parâmetro de Debye–Hückel $A_{\varphi}$ calculado a partir da constante dielétrica e da densidade da água na temperatura do sistema. O termo de Born para a mudança de permissividade entre a água e o solvente misto não está incluído.

###### Termo de curto alcance

O termo de composição local tem uma célula para cada espécie molecular $m$ (a água, a amina, $\ce{CO2(aq)}$ e, para a PZ, $\mathrm{H^{+}PZCOO^{-}}$) e uma para cada íon. Com $X_{j} = x_{j}C_{j}$ ($C_{j} = |z_{j}|$ para os íons e 1 para as moléculas), as células moleculares contribuem com


<a id="eq:cap_lc_mol"></a>

\[
\frac{G^{\mathrm{ex,lc}}_{\mathrm{mol}}}{RT} = \sum_{m} n_{m}\,
    \frac{\sum_{j} X_{j}G_{jm}\tau_{jm}}{\sum_{j} X_{j}G_{jm}}\tag{27}
\]


em que $j$ percorre todas as espécies. Para um par molécula–molécula, $G_{jm} = \exp(-\alpha\tau_{jm})$. Para um íon em torno de uma molécula, os parâmetros são médias sobre os pares de íons: $G_{cm} = \sum_{a} Y_{a}G_{ca,m}$ e $\tau_{cm} = -\ln(G_{cm})/\alpha$, com $Y_{a}$ a fração de carga do ânion $a$ entre os ânions (e o mesmo para os ânions com as frações dos cátions). As células de cátion e de ânion seguem Chen e Song ; para um cátion $c$,


<a id="eq:cap_lc_cat"></a>

\[
\frac{G^{\mathrm{ex,lc}}_{c}}{RT} = z_{c}n_{c}\sum_{a'} Y_{a'}\,
    \frac{\sum_{m} X_{m}G_{m c,a'c}\tau_{m c,a'c}}
         {\sum_{m} X_{m}G_{m c,a'c} + \sum_{a} X_{a}},
  \qquad
  \tau_{m c,a'c} = \tau_{cm} - \tau_{ca',m} + \tau_{m,ca'}\tag{28}
\]


e as células de ânion são escritas da mesma forma. O fator de não aleatoriedade é $\alpha = 0.2$ para todos os pares. Os íons, $\ce{CO2(aq)}$ e $\mathrm{H^{+}PZCOO^{-}}$ têm como referência a diluição infinita em água, pela subtração, de $G^{\mathrm{ex}}$, da parte linear nas suas quantidades em diluição infinita em água pura. Os coeficientes de atividade são as derivadas $\ln\gamma_{i} = \partial(G^{\mathrm{ex}}/RT)/\partial n_{i}$, calculadas exatamente em uma passagem sobre as quantidades verdadeiras, de modo que satisfazem a equação de Gibbs–Duhem.

Todo parâmetro de par tem a forma


<a id="eq:cap_tau"></a>

\[
\tau = a + b\left(\frac{1}{T} - \frac{1}{298.15\,\mathrm{K}}\right)\tag{29}
\]


exceto o par água–PZ, que usa $\tau = a + d\,T$ conforme publicado por Hilliard . A Tabela [13](#tab:cap_tau) lista os parâmetros e os dados aos quais cada conjunto foi ajustado. Os pares água–amina da MEA e da MDEA foram ajustados ao equilíbrio líquido–vapor de amina + água; os pares água–DEA e água–PZ são valores publicados, usados como estão. Os parâmetros molécula–par iônico foram ajustados às pressões parciais de $\ce{CO2}$ e aos calores de absorção calorimétricos em conjunto. Todo par que não está listado usa os valores padrão de Chen e Evans : $\tau_{m,ca} = 8$ e $\tau_{ca,m} = -4$ para pares molécula–íon, e zero para pares molécula–molécula (incluindo água–$\ce{CO2}$ e amina–$\ce{CO2}$).



<a id="tab:cap_tau"></a>



<table>
<caption>Tabela 13: Parâmetros NRTL de eletrólitos do pacote Captura de CO<span class="math inline">\(_2\)</span>, <span class="math inline">\(\tau = a + b\,(1/T - 1/298.15\,\mathrm{K})\)</span>. “Água, (MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>)” é <span class="math inline">\(\tau_{m,ca}\)</span> da água em torno do par iônico; a ordem inversa é <span class="math inline">\(\tau_{ca,m}\)</span>.</caption>
<thead>
<tr>
<th style="text-align: left;">Par</th>
<th style="text-align: right;"><span class="math inline">\(a\)</span></th>
<th style="text-align: right;"><span class="math inline">\(b\)</span> (K)</th>
<th style="text-align: left;">Ajustado a</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Par</td>
<td style="text-align: right;"><span class="math inline">\(a\)</span></td>
<td style="text-align: right;"><span class="math inline">\(b\)</span> (K)</td>
<td style="text-align: left;">Ajustado a</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">água, MEA (água em torno da MEA)</td>
<td style="text-align: right;"><span class="math inline">\(0.8270\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1616.5\)</span></td>
<td style="text-align: left;">pressão total de MEA + água, 283–363 K <span class="citation" data-cites="Belabbaci2009"></span>; pressão total e MEA no vapor, 313–373 K <span class="citation" data-cites="KimSvendsen2008"></span></td>
</tr>
<tr>
<td style="text-align: left;">MEA, água</td>
<td style="text-align: right;"><span class="math inline">\(-1.6974\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1422.8\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">água, (MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.6390\)</span></td>
<td style="text-align: right;"><span class="math inline">\(4330.6\)</span></td>
<td style="text-align: left;">pressões parciais de <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Jou1995 Wagner2013"></span>; calores integrais de solução <span class="citation" data-cites="Arcis2011"></span></td>
</tr>
<tr>
<td style="text-align: left;">(MEAH<span class="math inline">\(^{+}\)</span>, MEACOO<span class="math inline">\(^{-}\)</span>), água</td>
<td style="text-align: right;"><span class="math inline">\(-4.3474\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1619.4\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">água, (MEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(6.6966\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-3457.6\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">(MEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), água</td>
<td style="text-align: right;"><span class="math inline">\(-3.2317\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1691.2\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">água, DEA (água em torno da DEA)</td>
<td style="text-align: right;"><span class="math inline">\(4.7593\)</span></td>
<td style="text-align: right;"><span class="math inline">\(175.1\)</span></td>
<td style="text-align: left;">obtido de Posey <span class="citation" data-cites="Posey1996"></span>, Tabela 3.8 (<span class="math inline">\(\tau = 4.172 + 175.1/T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">DEA, água</td>
<td style="text-align: right;"><span class="math inline">\(-3.4116\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-546.4\)</span></td>
<td style="text-align: left;">obtido de Posey <span class="citation" data-cites="Posey1996"></span>, Tabela 3.8 (<span class="math inline">\(\tau = -1.579 - 546.4/T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">água, (DEAH<span class="math inline">\(^{+}\)</span>, DEACOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(11.5183\)</span></td>
<td style="text-align: right;"><span class="math inline">\(554.4\)</span></td>
<td style="text-align: left;">pressões parciais de <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Ghalib2016 Suleman2016"></span>; calores integrais de solução <span class="citation" data-cites="Arcis2012"></span></td>
</tr>
<tr>
<td style="text-align: left;">(DEAH<span class="math inline">\(^{+}\)</span>, DEACOO<span class="math inline">\(^{-}\)</span>), água</td>
<td style="text-align: right;"><span class="math inline">\(-5.4626\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-458.2\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">água, (DEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.2991\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-4494.8\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">(DEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), água</td>
<td style="text-align: right;"><span class="math inline">\(-4.0348\)</span></td>
<td style="text-align: right;"><span class="math inline">\(1674.2\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">água, MDEA (água em torno da MDEA)</td>
<td style="text-align: right;"><span class="math inline">\(-2.8375\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-2679.1\)</span></td>
<td style="text-align: left;">pressão total, 313–373 K <span class="citation" data-cites="KimSvendsen2008"></span>; temperatura de bolha e MDEA no vapor, 5 a 40 kPa <span class="citation" data-cites="Soames2018"></span></td>
</tr>
<tr>
<td style="text-align: left;">MDEA, água</td>
<td style="text-align: right;"><span class="math inline">\(2.5972\)</span></td>
<td style="text-align: right;"><span class="math inline">\(2415.3\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">água, (MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.3416\)</span></td>
<td style="text-align: right;"><span class="math inline">\(3958.8\)</span></td>
<td style="text-align: left;">pressões parciais de <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Dey2018 Najafloo2015 Xiao2018 Shokouhi2015"></span>; calores integrais de solução <span class="citation" data-cites="Arcis2008 Arcis2009"></span></td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), água</td>
<td style="text-align: right;"><span class="math inline">\(-4.0854\)</span></td>
<td style="text-align: right;"><span class="math inline">\(-1532.9\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">MDEA, (MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(14.6616\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, HCO<span class="math inline">\(_3^{-}\)</span>), MDEA</td>
<td style="text-align: right;"><span class="math inline">\(3.9382\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">água, PZ (água em torno da PZ)</td>
<td colspan="2" style="text-align: left;"><span class="math inline">\(-7.68 + 0.0107\,T\)</span></td>
<td style="text-align: left;">obtido de Hilliard <span class="citation" data-cites="Hilliard2008"></span>, Tabela 9.3-4</td>
</tr>
<tr>
<td style="text-align: left;">PZ, água</td>
<td colspan="2" style="text-align: left;"><span class="math inline">\(-6.42 + 0.0249\,T\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">água, (PZH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(6.7270\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">pressões parciais de <span class="math inline">\(\ce{CO2}\)</span> <span class="citation" data-cites="Dugas2011 Ermatchkov2006 Xu2011"></span>; calores diferenciais de absorção medidos por Kim (2007) e tabelados por Hilliard <span class="citation" data-cites="Hilliard2008"></span>; ajustados junto com os três deslocamentos de entalpia do carbamato</td>
</tr>
<tr>
<td style="text-align: left;">(PZH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>), água</td>
<td style="text-align: right;"><span class="math inline">\(-3.8619\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">água, (PZH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(8.3952\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">(PZH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>), água</td>
<td style="text-align: right;"><span class="math inline">\(-5.0428\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: right;"></td>
<td style="text-align: right;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">MDEA, PZ (MDEA em torno da PZ)</td>
<td style="text-align: right;"><span class="math inline">\(-0.0629\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">pressões parciais de <span class="math inline">\(\ce{CO2}\)</span> sobre 7 m MDEA/2 m PZ e 5 m MDEA/5 m PZ <span class="citation" data-cites="ChenX2011"></span>; pressões parciais de PZ e de MDEA sobre as mesmas misturas <span class="citation" data-cites="Nguyen2013"></span></td>
</tr>
<tr>
<td style="text-align: left;">PZ, MDEA</td>
<td style="text-align: right;"><span class="math inline">\(-5.7042\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">água, (MDEAH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(7.0549\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, PZCOO<span class="math inline">\(^{-}\)</span>), água</td>
<td style="text-align: right;"><span class="math inline">\(-4.6114\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">água, (MDEAH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>)</td>
<td style="text-align: right;"><span class="math inline">\(10.3464\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
<tr>
<td style="text-align: left;">(MDEAH<span class="math inline">\(^{+}\)</span>, PZ(COO<span class="math inline">\(^{-}\)</span>)<span class="math inline">\(_2\)</span>), água</td>
<td style="text-align: right;"><span class="math inline">\(-5.3367\)</span></td>
<td style="text-align: right;"><span class="math inline">\(0\)</span></td>
<td style="text-align: left;">idem</td>
</tr>
</tbody>
</table>



###### Notas sobre os pares binários

O par água–PZ de Hilliard reproduz as pressões parciais de PZ sobre PZ não carregada medidas por Hilliard  (0.9 a 5 mol/kg, 33 a 63 °C) com desvio de até 24 % e as de Nguyen  com desvios de até 12 e 21 %, e esses dados não foram usados no ajuste. Não havia à disposição dados abertos de equilíbrio líquido–vapor de DEA + água na faixa do modelo: Austgen  e Posey  ajustaram os seus pares água–DEA principalmente a pressões totais não publicadas. O par de Posey reproduz as entalpias em excesso de DEA + água medidas por Li et al.  com desvio médio de 5.2 % e dá um ajuste de $\ce{CO2}$ melhor que o par de Austgen, por isso o pacote o utiliza.

##### Equilíbrio de fases e flash

As fugacidades no líquido dos componentes aparentes são as das suas espécies moleculares no líquido especiado:


<a id="eq:cap_fw"></a><a id="eq:cap_fa"></a><a id="eq:cap_fc"></a>

\[
\begin{align}
  f_{\ce{H2O}}^{L} &= x_{\ce{H2O}}\,\gamma_{\ce{H2O}}\,P_{\ce{H2O}}^{\mathrm{sat}}(T)
    \tag{30} \\
  f_{\mathrm{Am}}^{L} &= x_{\mathrm{Am}}\,\gamma_{\mathrm{Am}}\,P_{\mathrm{Am}}^{\mathrm{sat}}(T)
    \tag{31} \\
  f_{\ce{CO2}}^{L} &= x_{\ce{CO2(aq)}}\,\gamma_{\ce{CO2(aq)}}^{*}\,H_{\ce{CO2}}(T)\,
    \exp\!\left[\frac{\bar{v}_{\ce{CO2}}^{\infty}\,(P - P_{\ce{H2O}}^{\mathrm{sat}})}{RT}\right]
    \tag{32}
\end{align}
\]


em que $x_{i}$ e $\gamma_{i}$ são a fração molar verdadeira e o coeficiente de atividade. $P^{\mathrm{sat}}$ é a pressão de vapor do líquido puro; para as aminas, é a pressão de vapor do líquido também abaixo do ponto de fusão (a piperazina funde a 106 °C, e a DEA a 28 °C). A constante de Henry do $\ce{CO2}$ em água é a de Carroll, Slupsky e Mather ,


<a id="eq:cap_henry"></a>

\[
\ln\frac{H_{\ce{CO2}}}{\mathrm{MPa}} = -6.8346 + \frac{1.2817\times10^{4}}{T}
    - \frac{3.7668\times10^{6}}{T^{2}} + \frac{2.997\times10^{8}}{T^{3}}\tag{33}
\]


e $\bar{v}_{\ce{CO2}}^{\infty} = 34$ cm$^{3}$/mol é o volume molar parcial do $\ce{CO2}$ em diluição infinita em água. O coeficiente de fugacidade que o flash usa é $\varphi_{i}^{L} = f_{i}^{L}/(x_{i}^{\mathrm{app}}P)$, com $x_{i}^{\mathrm{app}}$ a fração molar aparente. A fase vapor segue a equação de estado de Peng–Robinson .

A especiação resolve as equações de equilíbrio [21](#eq:cap_keq) junto com os balanços de cada amina, do carbono e do oxigênio e com a eletroneutralidade, pelo método de Newton sobre os logaritmos das quantidades verdadeiras (8 a 13 incógnitas), com as derivadas dos coeficientes de atividade no jacobiano e uma busca em linha. Cada especiação parte da mais próxima entre as recentes. Os gases além do $\ce{CO2}$ ($\ce{N2}$, $\ce{O2}$, $\ce{H2S}$ e assim por diante) não participam de nenhuma reação: eles se dissolvem fisicamente (lei de Henry para o $\ce{H2S}$ e os gases supercríticos) e apenas diluem as espécies verdadeiras. Por isso o pacote não descreve o tratamento de $\ce{H2S}$.

O flash PT resolve $\ln K_{i} = \ln\varphi_{i}^{L}(\boldsymbol{x})
- \ln\varphi_{i}^{V}(\boldsymbol{y})$ pelo método de Newton em $\ln K$ após alguns passos de substituição amortecidos. Perto de um carregamento de 0.5 mol/mol, a pressão parcial de $\ce{CO2}$ aumenta dez vezes em poucos centésimos de carregamento, e a substituição sucessiva simples oscila nessa região. A equação de Rachford–Rice é resolvida como um flash negativo, de modo que os flashes PV e TV localizam o ponto de bolha ou de orvalho por delimitação de uma fração de vapor contínua. Os flashes PH e PS chamam o flash PT; para MDEA + PZ, eles delimitam a temperatura diretamente, porque a curva de ebulição íngreme da mistura perto do seu ponto de bolha poderia parar o algoritmo PH padrão em uma temperatura errada. Se em um líquido de teste o $\ce{CO2}$ for mais da metade de água + amina + $\ce{CO2}$, esse líquido fica fora do modelo e usa as fugacidades moleculares descritas abaixo para correntes sem amina.

##### Entalpia e entropia

A entalpia molar parcial de um componente em relação ao seu gás ideal resulta da dependência da sua fugacidade no líquido com a temperatura:


<a id="eq:cap_hbar"></a>

\[
\bar{H}_{i} - H_{i}^{\mathrm{ig}} = -RT^{2}
    \left(\frac{\partial\ln f_{i}^{L}}{\partial T}\right)_{P,\boldsymbol{x}^{\mathrm{app}}}\tag{34}
\]


Para o $\ce{CO2}$, que é mantido na sua referência de gás ideal, esse termo contém o calor de solução física, as entalpias das reações (pelas inclinações das suas constantes com a temperatura) e a entalpia em excesso do modelo NRTL de eletrólitos, de modo que o calor de absorção resulta do balanço de entalpia de qualquer operação unitária. A água e a amina mantêm o calor de vaporização do pacote para a parte $\partial\ln P^{\mathrm{sat}}/\partial T$ e somam $-RT^{2}\,\partial\ln(x\gamma)/\partial T$ das suas espécies verdadeiras. As derivadas são diferenças centrais sobre especiações em $T \pm 0.01$ K. A entropia é consistente com a entalpia por meio de $G^{R} = RT\sum_{i} x_{i}^{\mathrm{app}}\ln(f_{i}/f_{i}^{\mathrm{ref}})$ com as mesmas fugacidades de referência.

Um líquido sem amina usa a entalpia dos pacotes de eletrólitos (gás ideal menos o calor de vaporização), mais a entalpia em excesso da salmoura quando essa opção está ativada (Seção [Armazenamento de CO$_2$ (Duan–Sun)](#sec:ccus_storage)). A entalpia e a entropia do vapor são os valores de gás ideal mais o residual da raiz de vapor de Peng–Robinson, com o mesmo $k_{ij}$ das fugacidades do vapor: para o $\ce{CO2}$ a 40 °C e 30 bar, a entalpia residual é $-28.9$ kJ/kg (CoolProp $-28.1$), e um compressor de $\ce{CO2}$ de 1.5 a 30 bar com 75 % de eficiência consome 1425.4 kW (CoolProp 1423.8 kW).

##### Densidade do líquido

A densidade do líquido vem de um volume molar sobre as frações molares aparentes:


<a id="eq:cap_density"></a>

\[
V = x_{W}V_{W}(T) + x_{A}V_{A}(T) + x_{W}x_{A}(k_{0} + k_{1}\theta)
      + x_{C}(k_{2} + k_{3}\theta),
  \qquad \theta = T - 298.15\,\mathrm{K},
  \qquad \rho = M/V\tag{35}
\]


em que W, A e C representam a água, a amina e o $\ce{CO2}$, $V_{A} = A_{0} + A_{1}\theta$ e $V_{W}$ é um ajuste quadrático à densidade IAPWS-95 da água a 0.1 MPa . O volume molar aparente do $\ce{CO2}$ é próximo de zero (cerca de 0.4 cm$^{3}$/mol para a MEA): o carbamato e o bicarbonato que ele forma ocupam quase nenhum espaço, e é por isso que um solvente carregado é mais denso que um pobre. Os parâmetros foram ajustados a Amundsen, Øi e Eimer  para a MEA, a Han et al.  para a DEA e a MDEA, e a Freeman e Rochelle  com Samanta e Bandyopadhyay  para a PZ. Para a piperazina, $V_{A}$ e $k_{0}$ são constantes ajustadas da solução aquosa e não representam o volume da piperazina líquida. A mistura MDEA + PZ usa os termos de cada amina, com o termo de $\ce{CO2}$ ponderado pelas frações molares das aminas, e um termo cruzado $x_{\mathrm{MDEA}}x_{\mathrm{PZ}}k_{MP}$ ajustado a misturas pobres . Qualquer outro componente dissolvido soma o seu próprio volume molar de líquido.

##### pH e força iônica

O pH e a força iônica de um líquido vêm da sua especiação. O pH está na escala de molalidade,


<a id="eq:cap_ph"></a>

\[
\mathrm{pH} = -\log_{10}\!\left(\frac{x_{\ce{H+}}\,\gamma_{\ce{H+}}^{*}}{M_{w}}\right)\tag{36}
\]


com o coeficiente de atividade do modelo convertido da escala de fração molar para a escala de molalidade.

##### Escopo e limitações

O pacote detecta a amina pelo seu número CAS e depois pelo nome (sem considerar maiúsculas, espaços e pontuação). Conforme a lista de componentes, ele segue um de três caminhos:

- Água com MEA, DEA, MDEA, PZ, ou MDEA com PZ (sem íons ou sais): o modelo NRTL de eletrólitos com o equilíbrio químico descrito acima.

- Água e gases sem amina: um flash molecular, com a pressão de vapor para a água, a lei de Henry para $\ce{CO2}$ e $\ce{H2S}$ (também abaixo da temperatura crítica deles quando há água) e Peng–Robinson para o vapor.

- Água com íons ou sais e sem amina: a especiação eletrolítica do pacote de eletrólitos de base.

O pacote recusa, com uma mensagem no flash, a AMP e toda mistura de aminas que não seja MDEA + PZ, e qualquer amina junto com íons ou sais (sais termicamente estáveis, $\ce{Na+}$, $\ce{Cl-}$ e assim por diante). O modelo não tem parâmetros para outros íons, e a especiação iônica do pacote de base não traz uma química de aminas consistente com ele.

As principais limitações são:

- **Faixas ajustadas.** MEA: 15 e 30 % em massa (2.8 a 7.3 mol/kg), 313 a 393 K. DEA: 2 e 4 M, 303 a 353 K. MDEA: 298 a 363 K, com os calores a 322.5 e 372.9 K; acima de 100 °C, a solubilidade depende da constante de protonação de Posey (dados até 150 °C) e dos calores. PZ: 1 a 12 mol/kg, 313 a 423 K. MDEA + PZ: os parâmetros cruzados dependem de duas composições (7 m/2 m e 5 m/5 m) de 40 a 100 °C; acima de 100 °C, a mistura 7/2 fica cerca de um fator de 2 abaixo de Xu . Pressões parciais de $\ce{CO2}$ até 1.2 MPa (MEA até 500 kPa). Acima de 120 °C, as constantes de carbamato da MEA e da DEA de Austgen são extrapoladas.

- **Piperazina sólida.** O hexa-hidrato sólido de PZ (e, em soluções muito ricas, o hidrato de $\mathrm{H^{+}PZCOO^{-}}$) não é modelado. Freeman  observa que a PZ de 8 a 10 mol/kg é insolúvel abaixo de cerca de 0.22 a 0.25 mol de $\ce{CO2}$ por mol de alcalinidade a 21 °C e abaixo de cerca de 0.05 a 40 °C. Um flash nessas regiões retorna um líquido que na realidade precipitaria.

- **Calor de absorção da PZ a 120 °C.** Os calores diferenciais de Kim (2007) a 393 K ficam 25 a 35 kJ/mol acima do modelo, enquanto os calores dele a 313 e 353 K e a inclinação dos dados de solubilidade com a temperatura situam o calor perto de 70 a 82 kJ/mol. O calor do modelo para PZ 8 mol/kg a 0.5 mol/mol é de 80, 73, 67 e 63 kJ/mol a 40, 80, 120 e 150 °C.

- **Cinética da MDEA.** O flash é um flash de equilíbrio. A reação lenta do $\ce{CO2}$ com a MDEA em um absorvedor real não é modelada; um modelo de coluna baseado em taxas precisa fornecê-la.

- **Par água–DEA.** O par vem de Posey, que o ajustou a pressões totais não publicadas; a única verificação aberta é a entalpia em excesso de DEA + água. As pressões totais de Shin e Kim  a 393 K implicam um coeficiente de atividade da água de 2.5 em $x_{\ce{H2O}} = 0.23$, onde os dois pares água–DEA publicados dão 0.48 a 0.5, e por isso não foram usadas.

- **Calores da MEA.** O calor diferencial a 313 K resulta até 13 kJ/mol mais exotérmico que a calorimetria de Mondal et al.  entre 0.2 e 0.45 mol/mol, enquanto os calores integrais de Arcis et al. a 322.5 K, que o ajuste segue, ficam entre $-88$ e $-97$ kJ/mol.

- **Volatilidade da amina.** Não havia à disposição medições da volatilidade da MEA sobre soluções carregadas; a MEA no vapor resulta dos parâmetros água–MEA e da especiação (cerca de 1.9 Pa sobre MEA a 30 % em massa com 0.4 mol/mol e 40 °C). A MDEA no vapor sobre misturas ricas em MDEA fica cerca de 50 % acima dos dados de Soames et al. (Tabela [16](#tab:capture_amine_volatility)).

- **Velocidade.** A especiação da PZ, com onze espécies verdadeiras, leva cerca do dobro do tempo da MEA; a mistura MDEA + PZ, com treze, cerca do triplo do tempo da MDEA sozinha.

##### Validação

As Tabelas [14](#tab:capture_co2_solubility) a [17](#tab:capture_density) comparam o pacote com dados experimentais. Elas foram geradas pelo script `validate.py` na pasta de ajuste do código-fonte do pacote (`Capture/Fitting`), que chama o pacote distribuído em cada ponto de dados: fugacidades no líquido, entalpias e densidades na composição aparente de cada ponto, sem flash. A mesma pasta contém os arquivos de dados (um por fonte, com a citação, o DOI e o uso de cada linha), os scripts de ajuste e os resultados ponto a ponto.

A coluna *Uso* indica como cada conjunto de dados entrou no pacote: *ajuste* significa que os parâmetros foram regredidos a ele, e *verificação* significa que ele foi apenas comparado. A pressão parcial de $\ce{CO2}$ medida é convertida em uma fugacidade com o segundo coeficiente virial do $\ce{CO2}$ e comparada com a fugacidade do $\ce{CO2}$ no líquido; para os conjuntos de dados que informam a pressão total, a pressão parcial de $\ce{CO2}$ é a pressão total menos a pressão parcial da água pela lei de Raoult. A coluna de carregamento dá a diferença média entre o carregamento medido e o carregamento no qual o pacote atinge a pressão parcial medida. O calor integral de solução é a entalpia do líquido carregado menos a do líquido pobre e a do gás $\ce{CO2}$ a $T$ e $P$, por mol de $\ce{CO2}$; o calor diferencial é o mesmo sobre um passo de carregamento de 0.02 mol/mol.

Alguns pontos foram deixados de fora: os dados de Wagner et al. acima de 500 kPa de $\ce{CO2}$, os outros dados de $\ce{CO2}$ acima de 1.2 MPa, os dados de PZ e de MDEA + PZ acima de 150 °C, e os calores de Arcis et al. além do limite de solubilidade de cada série (incluindo as séries de MEA perto de 5 MPa a 372.9 K).

Vários conjuntos de dados discordam dos demais, e o ajuste segue a maioria:

- MDEA: os conjuntos de Dey et al., Zoghi et al. e Harris et al. ficam a um fator de 2 a 8 dos demais na mesma concentração e temperatura. A 313 K e cerca de 0.47 mol/mol, Dey et al. dão 8 kPa em MDEA a 30 % em massa, enquanto Leontiadis et al. dão 20 kPa a 23.4 % em massa.

- PZ: os conjuntos de Bougie e Iliuta, Dash et al. e Suleman et al. diferem dos dados da University of Texas e de Maurer em uma a três ordens de grandeza na pressão parcial de $\ce{CO2}$ no mesmo carregamento (para PZ 4.35 mol/kg a 0.77 mol/mol e 308 K, 1048 kPa contra cerca de 3 kPa do modelo, que ali segue Dugas e Rochelle).

- DEA: Ghalib et al. e Suleman et al. discordam entre si entre 0.5 e 0.8 mol/mol a 313 K; o modelo fica até 70 % acima do primeiro e até 30 % abaixo do segundo. Os pontos de Han e Wee, lidos como gramas de $\ce{CO2}$ por kg de solvente, ficam 0.1 a 0.15 mol/mol abaixo do modelo acima de 20 % em massa de DEA.

- MEA: perto de 0.5 mol/mol, Jou et al. e Wagner et al. discordam por um fator de cerca de 2 a 313 K; o modelo fica entre eles.

Os nomes curtos nas tabelas se referem às seguintes fontes. Solubilidade de $\ce{CO2}$: Jou 1995 , Tong 2012 , Wagner 2013 , Dugas 2011 , Li 2015 , Bernhardsen 2019 , Ghalib 2016 , Suleman 2016 , Dash 2011 (DEA) , Han 2017 , Dey 2018 , Najafloo 2015 , Xiao 2018 , Shokouhi 2015 , Leontiadis 2019 , Zoghi 2012 , Shirazizadeh 2019 , Harris 2009 , Sairi 2015 , Arcis 2008, 2009 , Ermatchkov 2006 , Xu 2011 , Hilliard 2008 , Bougie 2011 , Dash 2011 (PZ) , Chen 2011 . Calores: Arcis 2008 a 2012 , Mondal 2017 , Ojala 2014  e Kim 2007, tabelado por Hilliard . Amina e água: Belabbaci 2009 , Kim 2008 , Soames 2018 , Barreau 2007 , Li 2015 , Shin 2023 , Hilliard 2008 , Nguyen 2013 . Densidade: Amundsen 2009 , Han 2012 , Jayarathna 2012 , Freeman 2011 , Samanta 2006 , Muhammad 2009 , Derks 2005 , Derks 2008 , Speyer 2010 , Paul 2006 , Böttger 2009 , Kessler 2019 , Frailie 2014 .



<a id="tab:capture_co2_solubility"></a>



| Sistema | Fonte | Condições | Uso | $n$ | $p_{\mathrm{CO_2}}$ AAD (%) | Viés (%) | $|\ln|$ | AAD do carregamento (mol/mol) |
|:---|:---|:---|:--:|---:|---:|---:|---:|---:|
| MEA | Jou 1995 | mol/kg, 313-393 K | ajuste | $17$ | $41$ | $+34$ | $0.31$ | $0.013$ |
| MEA | Tong 2012 | mol/kg, 313-393 K | verificação | $17$ | $35$ | $+7$ | $0.30$ | $0.019$ |
| MEA | Wagner 2013 | -7.3 mol/kg, 313-393 K | ajuste | $59$ | $14$ | $-8$ | $0.15$ | $0.008$ |
| MEA | Dugas 2011 | -13.0 mol/kg, 313-373 K | verificação | $50$ | $18$ | $+3$ | $0.19$ | $0.009$ |
| MEA | Li 2015 | mol/kg, 313-393 K | verificação | $31$ | $18$ | $-12$ | $0.21$ | $0.013$ |
| MEA | Bernhardsen 2019 | mol/kg, 313-393 K | verificação | $50$ | $20$ | $+3$ | $0.18$ | $0.009$ |
| DEA | Ghalib 2016 | mol/kg, 313-353 K | ajuste | $15$ | $29$ | $+8$ | $0.29$ | $0.025$ |
| DEA | Suleman 2016 | -6.4 mol/kg, 303-343 K | ajuste | $18$ | $15$ | $-4$ | $0.15$ | $0.016$ |
| DEA | Dash 2011 | mol/kg, 323 K | verificação | $11$ | $12$ | $-7$ | $0.13$ | $0.011$ |
| DEA | Han 2017 | -9.7 mol/kg, 298 K | verificação | $5$ | $65$ | $-64$ | $1.69$ | $0.111$ |
| MDEA | Dey 2018 | mol/kg, 313 K | ajuste | $9$ | $97$ | $+97$ | $0.67$ | $0.102$ |
| MDEA | Najafloo 2015 | -5.4 mol/kg, 313-358 K | ajuste | $29$ | $12$ | $-7$ | $0.13$ | $0.019$ |
| MDEA | Najafloo 2015, pressão total | mol/kg, 298-348 K | verificação | $25$ | $15$ | $-13$ | $0.18$ | $0.019$ |
| MDEA | Xiao 2018 | mol/kg, 298-313 K | ajuste | $20$ | $20$ | $-19$ | $0.24$ | $0.044$ |
| MDEA | Shokouhi 2015 | mol/kg, 303-363 K | ajuste | $23$ | $12$ | $-2$ | $0.14$ | $0.017$ |
| MDEA | Leontiadis 2019 | -2.6 mol/kg, 298-333 K | verificação | $69$ | $14$ | $-13$ | $0.15$ | $0.019$ |
| MDEA | Suleman 2016 | -7.1 mol/kg, 303-343 K | verificação | $18$ | $40$ | $-6$ | $0.44$ | $0.065$ |
| MDEA | Zoghi 2012 | -8.1 mol/kg, 313-343 K | verificação | $17$ | $71$ | $-71$ | $1.40$ | $0.230$ |
| MDEA | Shirazizadeh 2019 | mol/kg, 313 K | verificação | $5$ | $6$ | $-5$ | $0.07$ | $0.008$ |
| MDEA | Harris 2009 | mol/kg, 313 K | verificação | $3$ | $83$ | $-83$ | $1.99$ | $0.285$ |
| MDEA | Sairi 2015 | mol/kg, 303 K | verificação | $3$ | $18$ | $-11$ | $0.20$ | $0.038$ |
| MDEA | Arcis 2008, 2009, limites de solubilidade | -3.6 mol/kg, 322-373 K | verificação | $8$ | $17$ | $+7$ | $0.16$ | $0.026$ |
| PZ | Dugas 2011 | -12.0 mol/kg, 313-373 K | ajuste | $43$ | $32$ | $+26$ | $0.26$ | $0.028$ |
| PZ | Ermatchkov 2006 | -4.4 mol/kg, 313-393 K | ajuste | $52$ | $16$ | $-9$ | $0.20$ | $0.015$ |
| PZ | Xu 2011 | -9.9 mol/kg, 354-423 K | ajuste | $123$ | $28$ | $+6$ | $0.27$ | $0.034$ |
| PZ | Hilliard 2008 | -5.2 mol/kg, 313-333 K | verificação | $62$ | $28$ | $+20$ | $0.25$ | $0.024$ |
| PZ | Bougie 2011 | -2.0 mol/kg, 287-313 K | verificação | $56$ | $61$ | $-38$ | $1.59$ | $0.125$ |
| PZ | Suleman 2016 | -6.0 mol/kg, 303-343 K | verificação | $15$ | $60$ | $-18$ | $0.78$ | $0.056$ |
| PZ | Dash 2011 | -7.2 mol/kg, 298-328 K | verificação | $293$ | $55$ | $-52$ | $1.42$ | $0.113$ |
| MDEA + PZ | Chen 2011 | m MDEA/2 m PZ, 313-373 K | ajuste | $13$ | $19$ | $-16$ | $0.24$ | $0.011$ |
| MDEA + PZ | Chen 2011 | m MDEA/5 m PZ, 313-373 K | ajuste | $13$ | $20$ | $+17$ | $0.18$ | $0.017$ |
| MDEA + PZ | Xu 2011 | m MDEA/2 m PZ, 373-423 K | verificação | $14$ | $51$ | $-51$ | $0.74$ | $0.111$ |
| MDEA + PZ | Xu 2011 | m MDEA/5 m PZ, 373-423 K | verificação | $10$ | $23$ | $-23$ | $0.28$ | $0.055$ |

Tabela 14: Pressão parcial de CO$_2$ sobre aminas aquosas carregadas com CO$_2$: o pacote Captura de CO$_2$ comparado com dados experimentais. pCO$_2$: 100 (calc/exp - 1) no carregamento medido; $|\ln|$: $|\ln(\mathrm{calc}/\mathrm{exp})|$ médio; carregamento: \|calc - exp\| médio do carregamento no qual o pacote atinge a pCO$_2$ medida. Carregamentos em mol de CO$_2$ por mol de amina (MDEA + PZ: por mol de MDEA + PZ).



ajuste: os parâmetros do pacote foram regredidos a esses dados; verificação: dados apenas comparados. A pCO$_2$ dos conjuntos de pressão total é a pressão total menos a pressão parcial da água (Raoult).



<a id="tab:capture_heat"></a>



| Sistema | Fonte | Calor | Condições | Uso | $n$ | AAD (kJ/mol) | Viés (kJ/mol) | Máx. (kJ/mol) |
|:---|:---|:---|:---|:--:|---:|---:|---:|---:|
| MEA | Arcis 2011 | integral | 2.9-7.0 mol/kg, 322.5 K | ajuste | $46$ | $3.2$ | $+0.5$ | $11.2$ |
| MEA | Arcis 2011 | integral | 2.9-7.0 mol/kg, 372.9 K | ajuste | $90$ | $3.9$ | $-1.3$ | $13.0$ |
| MEA | Mondal 2017 | diferencial | 7.0 mol/kg, 313.1 K | verificação | $10$ | $7.9$ | $-7.3$ | $12.4$ |
| MEA | Ojala 2014 | integral | 1.8-4.1 mol/kg, 298.0 K | verificação | $8$ | $2.1$ | $+2.0$ | $3.7$ |
| DEA | Arcis 2012 | integral | 1.7-4.1 mol/kg, 322.5 K | ajuste | $75$ | $3.3$ | $-0.1$ | $8.4$ |
| DEA | Arcis 2012 | integral | 1.7-4.1 mol/kg, 372.9 K | ajuste | $52$ | $4.3$ | $-1.2$ | $11.2$ |
| MDEA | Arcis 2008 | integral | 1.5-3.6 mol/kg, 322.5 K | ajuste | $61$ | $3.2$ | $+2.8$ | $6.5$ |
| MDEA | Arcis 2009 | integral | 1.5-3.6 mol/kg, 372.9 K | ajuste | $70$ | $3.8$ | $-3.6$ | $13.4$ |
| PZ | Kim 2007 | diferencial | 2.4 mol/kg, 313.1 K | ajuste | $17$ | $6.0$ | $-5.1$ | $9.5$ |
| PZ | Kim 2007 | diferencial | 2.4 mol/kg, 353.1 K | ajuste | $16$ | $7.1$ | $+6.7$ | $13.2$ |
| PZ | Kim 2007 | diferencial | 2.4 mol/kg, 393.1 K | verificação | $14$ | $32.8$ | $+32.8$ | $45.8$ |

Tabela 15: Calor de absorção de CO$_2$ em aminas aquosas: o pacote Captura de CO$_2$ (entalpia do líquido carregado menos a do líquido pobre e a do gás CO$_2$) comparado com dados calorimétricos, calc - exp em kJ/mol de CO$_2$.



Calor integral: do carregamento zero até o carregamento medido; calor diferencial: entalpia molar parcial de absorção no carregamento medido.



<a id="tab:capture_amine_volatility"></a>



| Sistema | Grandeza | Fonte | Condições | Uso | $n$ | AAD | Viés | Máx. | Unidade |
|:---|:---|:---|:---|:---|:--:|---:|---:|---:|:---|
| MEA + água | pressão total | Belabbaci 2009 | -363 K | ajuste | $72$ | $2.7$ | $-0.3$ | $6.4$ | % |
| MEA + água | pressão total | Kim 2008 | -373 K | ajuste | $86$ | $1.2$ | $-0.5$ | $5.3$ | % |
| MEA + água | fração de MEA no vapor | Kim 2008 | -373 K | ajuste | $56$ | $13.7$ | $+1.4$ | $59.6$ | % |
| MDEA + água | pressão total | Kim 2008 | -373 K | ajuste | $58$ | $0.7$ | $+0.1$ | $3.0$ | % |
| MDEA + água | temperatura de bolha | Soames 2018 | -40 kPa | ajuste | $33$ | $0.8$ | $+0.2$ | $2.7$ | K |
| MDEA + água | fração de MDEA no vapor | Soames 2018 | -40 kPa | ajuste | $25$ | $46.9$ | $+46.9$ | $105.1$ | % |
| MDEA + água | temperatura de bolha | Barreau 2007 | -90 kPa | verificação | $9$ | $1.6$ | $-0.3$ | $4.2$ | K |
| DEA + água | entalpia em excesso | Li 2015 | K | verificação | $8$ | $5.2$ | $-4.5$ | $7.2$ | % |
| DEA + água | pressão total | Shin 2023 | K | não usado | $18$ | $35.4$ | $-35.4$ | $80.9$ | % |
| PZ | pressão parcial de PZ | Hilliard 2008 | -5.0 mol/kg, 306-337 K | verificação | $46$ | $23.8$ | $-22.5$ | $47.6$ | % |
| PZ | pressão parcial de PZ | Nguyen 2013 | mol/kg, 313-343 K | verificação | $7$ | $12.2$ | $+2.3$ | $24.6$ | % |
| PZ | pressão parcial de PZ | Nguyen 2013, atividade | -10.0 mol/kg, 333 K | verificação | $4$ | $21.4$ | $-8.0$ | $34.4$ | % |
| MDEA + PZ | pressão parcial de MDEA | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | ajuste | $28$ | $23.0$ | $+21.0$ | $55.5$ | % |
| MDEA + PZ | pressão parcial de PZ | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | ajuste | $28$ | $43.1$ | $-43.1$ | $57.9$ | % |
| MDEA + PZ | pressão parcial de CO$_2$ | Nguyen 2013 | m MDEA/2 m PZ, 5 m MDEA/5 m PZ, 313-343 K | verificação | $14$ | $10.4$ | $+3.9$ | $24.1$ | % |

Tabela 16: Equilíbrio líquido-vapor de amina e água: o pacote Captura de CO$_2$ comparado com dados experimentais (amina + água sem CO$_2$, e as pressões parciais da amina sobre solventes não carregados e carregados).



DEA e PZ: os pares água-amina são usados como foram publicados (Posey 1996; Hilliard 2008). Shin 2023 é informado e não é usado (veja o README dos dados de ajuste).



<a id="tab:capture_density"></a>



| Sistema | Fonte | Condições | Uso | $n$ | AAD (kg/m$^3$) | Viés (kg/m$^3$) | Máx. (kg/m$^3$) |
|:---|:---|:---|:---|:--:|---:|---:|---:|
| MEA | Amundsen 2009 | pobre e carregada, 298-353 K | ajuste | $103$ | $2.6$ | $+0.1$ | $7.2$ |
| DEA | Han 2012 | pobre e carregada, 298-393 K | ajuste | $278$ | $1.2$ | $-0.2$ | $4.6$ |
| DEA | Jayarathna 2012 | pobre e carregada, 293-423 K | verificação | $304$ | $3.8$ | $+3.8$ | $10.8$ |
| MDEA | Han 2012 | pobre e carregada, 298-393 K | ajuste | $271$ | $2.0$ | $-0.4$ | $8.2$ |
| MDEA | Jayarathna 2012 | pobre e carregada, 293-423 K | verificação | $247$ | $2.8$ | $+2.1$ | $11.5$ |
| PZ | Freeman 2011 | pobre e carregada, 293-333 K | ajuste | $147$ | $3.7$ | $+0.1$ | $17.4$ |
| PZ | Samanta 2006 | pobre, 298-333 K | ajuste | $32$ | $0.9$ | $-0.9$ | $2.5$ |
| PZ | Muhammad 2009 | pobre, 298-338 K | verificação | $27$ | $0.7$ | $-0.4$ | $1.0$ |
| PZ | Derks 2005 | pobre, 293-323 K | verificação | $19$ | $0.4$ | $-0.1$ | $0.7$ |
| PZ | Speyer 2010 | pobre, 293 K | verificação | $6$ | $0.2$ | $+0.2$ | $0.6$ |
| MDEA + PZ | Paul 2006 | pobre, 288-333 K | ajuste | $40$ | $1.7$ | $-1.4$ | $3.3$ |
| MDEA + PZ | Muhammad 2009 | pobre, 298-338 K | ajuste | $54$ | $2.4$ | $+1.7$ | $9.7$ |
| MDEA + PZ | Derks 2008 | pobre, 293-323 K | ajuste | $78$ | $1.4$ | $-1.4$ | $2.9$ |
| MDEA + PZ | Böttger 2009 | pobre, 289-303 K | ajuste | $24$ | $1.0$ | $-1.0$ | $2.1$ |
| MDEA + PZ | Kessler 2019 | pobre, 293-353 K | ajuste | $7$ | $3.9$ | $-3.9$ | $4.6$ |
| MDEA + PZ | Speyer 2010 | pobre, 293 K | ajuste | $37$ | $1.1$ | $-0.5$ | $3.1$ |
| MDEA + PZ | Frailie 2014 | pobre e carregada, 293-333 K | verificação | $16$ | $2.0$ | $-1.9$ | $4.9$ |

Tabela 17: Densidade de aminas aquosas, pobres e carregadas com CO$_2$: o pacote Captura de CO$_2$ comparado com dados experimentais, calc - exp em kg/m$^3$.



MDEA + PZ: os parâmetros de cada amina mais um termo MDEA-PZ ajustado às misturas pobres.

###### Domínios de aplicação

- **Captura de CO$_2$ pós-combustão:** projeto de absorvedores e regeneradores com MEA, PZ ou MDEA + PZ, incluindo a carga térmica do refervedor pelo calor de absorção.

- **Remoção de CO$_2$ do gás natural e do gás de síntese:** solventes de MDEA e de MDEA + PZ (apenas equilíbrio; o $\ce{H2S}$ não faz parte da química).

- **Comparação de solventes:** capacidade de $\ce{CO2}$, curvas de pressão parcial e calor de regeneração dos cinco solventes.

#### Transporte de CO$_2$ (Span-Wagner / PR) {#sec:ccus_transport}

##### Visão geral {#visão-geral-81}

O pacote de propriedades Transporte de CO$_2$ fornece propriedades termodinâmicas e de transporte de alta precisão para correntes ricas em CO$_2$ em aplicações de dutos e de transporte marítimo. Dois regimes de equação de estado são usados, conforme a pureza da corrente:

- **CO$_2$ puro** ($x_{\ce{CO2}} > 0.9999$): equação de estado multiparamétrica de Span–Wagner , uma formulação da energia livre de Helmholtz com 42 termos que é o padrão de referência IUPAC/NIST para o CO$_2$.

- **CO$_2$ com impurezas** ($x_{\ce{CO2}} \leq 0.9999$): equação de estado de Peng–Robinson  com parâmetros de interação binária específicos para transporte ($k_{ij}$).

##### Equação de estado de Span–Wagner

A energia livre de Helmholtz adimensional é expressa como


<a id="eq:sw_helmholtz"></a>

\[
\frac{a(\rho,T)}{RT} = \alpha(\delta,\tau) = \alpha^{0}(\delta,\tau) + \alpha^{r}(\delta,\tau)\tag{37}
\]


em que $\delta = \rho/\rho_{c}$ e $\tau = T_{c}/T$ são a densidade reduzida e o inverso da temperatura reduzida, com os parâmetros críticos $T_{c} = 304.1282$ K, $P_{c} = 73.773$ bar, $\rho_{c} = 467.6$ kg/m$^{3}$.

A parte residual $\alpha^{r}$ contém 42 termos : 7 polinomiais, 27 exponenciais, 5 gaussianos em forma de sino e 3 não analíticos:


<a id="eq:sw_residual"></a>

\[
\begin{multline}
  \alpha^{r}(\delta,\tau) =
    \sum_{i=1}^{7} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}
    + \sum_{i=8}^{34} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}\,
      e^{-\delta^{c_{i}}} \\
    + \sum_{i=35}^{39} n_{i}\,\delta^{d_{i}}\,\tau^{t_{i}}\,
      e^{-\alpha_{i}(\delta-\varepsilon_{i})^{2} - \beta_{i}(\tau-\gamma_{i})^{2}}
    + \sum_{i=40}^{42} n_{i}\,\Delta^{b_{i}}\,\delta\,\psi
  \tag{38}
\end{multline}
\]


com $\Delta = \theta^{2} + B_{i}[(\delta-1)^{2}]^{a_{i}}$, $\theta = (1-\tau) + A_{i}[(\delta-1)^{2}]^{1/(2\beta_{i})}$ e $\psi = e^{-C_{i}(\delta-1)^{2} - D_{i}(\tau-1)^{2}}$. Todas as propriedades termodinâmicas (pressão, entalpia, entropia, capacidade calorífica, velocidade do som, coeficiente de fugacidade) são obtidas como derivadas analíticas de $\alpha(\delta,\tau)$. A densidade é determinada pela solução iterativa de $P = \rho RT(1 + \delta\,\partial\alpha^{r}/\partial\delta)$.

O pacote obtém a densidade, a entalpia, a entropia, a fugacidade, as capacidades caloríficas e a velocidade do som de Span–Wagner ($\ce{CO2}$ puro) ou de Peng–Robinson com os $k_{ij}$ de transporte (misturas, com $C_{p}$ e $C_{v}$ exatos da equação de estado). Para o $\ce{CO2}$ puro, as capacidades caloríficas e a velocidade do som concordam com a implementação de referência (CoolProp) com desvio de 0.00 % em 12 pontos das regiões de gás, líquido, fase densa e vizinhança do ponto crítico; a 25 °C e 110 bar, a corrente mostra $C_{p} = 2.694$ kJ/(kg$\cdot$K), $C_{v} = 0.937$ kJ/(kg$\cdot$K) e $w = 456.4$ m/s, que são os valores do NIST. Para 95 % de $\ce{CO2}$ com 5 % de $\ce{N2}$, o $C_{p}$ de Peng–Robinson fica dentro de 1 a 9 %, o $C_{v}$ fica 5 a 10 % abaixo e a velocidade do som fica dentro de 4 % de um modelo multiparamétrico de misturas.

##### Propriedades de transporte

###### Viscosidade

A correlação de Fenghour–Vesovic–Wakeham  decompõe a viscosidade em contribuições de gás diluído, de densidade inicial e residual:


<a id="eq:co2_visc"></a>

\[
\eta(\rho,T) = \eta_{0}(T) + \Delta\eta_{\mathrm{excess}}(\rho,T)\tag{39}
\]


Ela é válida para 200–1500 K e 0–300 MPa, com incerteza $< 5$% na maior parte da faixa.

###### Condutividade térmica

A correlação de Vesovic et al.  segue uma decomposição análoga:


<a id="eq:co2_cond"></a>

\[
\lambda(\rho,T) = \lambda_{0}(T) + \Delta\lambda_{\mathrm{excess}}(\rho,T) + \Delta\lambda_{\mathrm{crit}}(\rho,T)\tag{40}
\]


em que $\Delta\lambda_{\mathrm{crit}}$ é o aumento crítico. O pacote omite este termo, de modo que, perto do ponto crítico, onde ele é significativo, a condutividade calculada fica baixa. A viscosidade também é calculada sem um aumento crítico.

##### Modo de mistura: Peng–Robinson com $k_{ij}$ de transporte

Para correntes de CO$_2$ impuro, a EOS de Peng–Robinson  é usada com parâmetros de interação binária obtidos da literatura para as impurezas usuais de dutos; o editor do pacote mostra a fonte de cada par. A Tabela [18](#tab:transport_kij) lista os valores de $k_{ij}$ distribuídos.



<a id="tab:transport_kij"></a>



| Par                       |  $k_{ij}$ |
|:--------------------------|------------:|
| $\ce{CO2}$–$\ce{N2}$  |  $0.0070$ |
| $\ce{CO2}$–$\ce{O2}$  |  $0.1140$ |
| $\ce{CO2}$–$\ce{Ar}$  |  $0.1150$ |
| $\ce{CO2}$–$\ce{H2S}$ |  $0.0974$ |
| $\ce{CO2}$–$\ce{H2O}$ |  $0.1896$ |
| $\ce{CO2}$–$\ce{SO2}$ |  $0.0440$ |
| $\ce{CO2}$–$\ce{CH4}$ |  $0.0919$ |
| $\ce{CO2}$–$\ce{H2}$  |  $0.0920$ |
| $\ce{CO2}$–$\ce{CO}$  |  $0.0490$ |
| $\ce{CO2}$–$\ce{NO2}$ |  $0.0500$ |
| $\ce{N2}$–$\ce{O2}$   | $-0.0119$ |
| $\ce{N2}$–$\ce{Ar}$   | $-0.0060$ |
| $\ce{N2}$–$\ce{H2}$   | $-0.0200$ |

Tabela 18: Parâmetros de interação binária do Transporte de CO$_2$



##### Faixa de validade e validação {#faixa-de-validade-e-validação-1}

| Propriedade | Faixa recomendada |
|:---|:---|
| Temperatura | 216–1100 K (faixa válida de Span–Wagner) |
| Pressão | 0–800 MPa (Span–Wagner) |
| Pureza do CO$_2$ | $> 90$ % molar para aplicações em dutos |
| Impurezas | N$_2$, O$_2$, Ar, H$_2$S, H$_2$O, SO$_2$, CH$_4$, H$_2$, CO, NO$_2$ |

Faixa de operação recomendada do PP Transporte de CO$_2$

###### Validação com o NIST

A densidade do CO$_2$ puro calculada por Span–Wagner concorda com os dados de referência do NIST WebBook com desvio de $< 0.01$% em toda a faixa de fluido. Pontos de teste específicos: 228.8 kg/m$^{3}$ a 350 K / 100 bar (supercrítico, desvio de $+0.003$%); 938.2 kg/m$^{3}$ a 280 K / 100 bar (líquido, desvio de $+0.001$%).

###### Domínios de aplicação

- **Projeto de dutos de CO$_2$:** cálculo do envelope de fases, propriedades de transporte da fase densa e detecção de duas fases para análise de segurança.

- **Trens de compressão de CO$_2$:** cálculos de compressores isentrópicos e politrópicos com funções de afastamento de gás real.

- **Transporte marítimo:** propriedades do CO$_2$ liquefeito em condições de baixa temperatura e pressão média.

- **Avaliação do impacto de impurezas:** efeito de N$_2$, O$_2$ e H$_2$S sobre o comportamento de fases e as propriedades de transporte.

#### Armazenamento de CO$_2$ (Duan–Sun) {#sec:ccus_storage}

##### Visão geral {#visão-geral-82}

O pacote de propriedades Armazenamento de CO$_2$ descreve o $\ce{CO2}$ com água e salmouras de cloretos nas condições de armazenamento geológico: injeção em aquíferos salinos, recuperação avançada de petróleo com CO$_2$ e a química da salmoura que leva ao aprisionamento mineral. Os componentes aparentes são a água, o $\ce{CO2}$, outros gases e os íons ou sais da salmoura. Os íons e os sais não são voláteis e ficam no líquido.

O equilíbrio de fases combina quatro partes:

- o $\ce{CO2}$ na fase aquosa, pelo modelo de Duan e Sun , com referência a uma fase de $\ce{CO2}$ saturada com água, calculada com Peng–Robinson;

- a água pela IAPWS-IF97 , com a correção de Poynting e a lei de Raoult sobre as partículas dissolvidas;

- a fase rica em $\ce{CO2}$, pela equação de estado de Peng–Robinson  com um $k_{ij}$ $\ce{CO2}$–água ajustado ao teor de água do modelo de Spycher, Pruess e Ennis-King ;

- o $\ce{H2S}$ e os gases supercríticos, pela lei de Henry.

O flash é o algoritmo vapor–líquido padrão do DWSIM para um pacote molecular, executado com esses coeficientes de fugacidade. Se um resultado PT tiver menos de $10^{-5}$ de vapor e a sua alimentação estiver abaixo do ponto de bolha, ele é retornado como todo líquido. Todos os parâmetros estão compilados no pacote; ele não lê arquivos de dados.

##### CO$_2$ na fase aquosa

Duan e Sun  escrevem a solubilidade do $\ce{CO2}$ em uma salmoura como


<a id="eq:duansun"></a>

\[
\ln m_{\ce{CO2}} = \ln\!\left(y_{\ce{CO2}}\,\varphi_{\ce{CO2}}\,P\right)
    - \frac{\mu_{\ce{CO2}}^{l(0)}}{RT} - \ln\gamma_{\ce{CO2}}\tag{41}
\]


em que $m_{\ce{CO2}}$ é a molalidade do $\ce{CO2}$ dissolvido (mol/kg de $\ce{H2O}$), $P$ está em bar, $\mu^{l(0)}/RT$ é o potencial químico padrão do $\ce{CO2}$ dissolvido (uma função de 11 termos de $T$ e $P$ ajustada por Duan e Sun a dados de solubilidade), e $\gamma_{\ce{CO2}}$ é o coeficiente de atividade do $\ce{CO2}$ dissolvido na escala de molalidade, pela Eq. 9 deles:


<a id="eq:duansun_gamma"></a>

\[
\ln\gamma_{\ce{CO2}} = 2\lambda\left(m_{\ce{Na+}} + m_{\ce{K+}}
      + 2m_{\ce{Ca^{2+}}} + 2m_{\ce{Mg^{2+}}}\right)
    + \zeta\,m_{\ce{Cl-}}\left(m_{\ce{Na+}} + m_{\ce{K+}}
      + m_{\ce{Ca^{2+}}} + m_{\ce{Mg^{2+}}}\right)
    - 0.07\,m_{\ce{SO4^{2-}}}\tag{42}
\]


com $\lambda$ e $\zeta$ os parâmetros de interação $\ce{CO2}$–$\ce{Na+}$ e $\ce{CO2}$–$\ce{Na+}$–$\ce{Cl-}$, funções de $T$ e $P$ com a mesma forma. Os íons fora dessas classes são classificados pela carga: um cátion monovalente conta como $\ce{Na+}$, um cátion divalente como $\ce{Ca^{2+}}$, um cátion de carga $z > 2$ como $z$ $\ce{Na+}$, um ânion divalente como $\ce{SO4^{2-}}$ e qualquer outro ânion como $|z|$ $\ce{Cl-}$.

Duan e Sun ajustaram $\mu^{l(0)}/RT$ com a fase de $\ce{CO2}$ tomada como $\ce{CO2}$ puro diluído por água na sua pressão de vapor, $y_{\ce{CO2}} =
(P - P_{w}^{\mathrm{sat}})/P$, e com o coeficiente de fugacidade do $\ce{CO2}$ puro pela equação de estado de Duan, Møller e Weare . O teor real de água de uma fase de $\ce{CO2}$ em condições de reservatório é várias vezes $P_{w}^{\mathrm{sat}}/P$, e o Peng–Robinson dá ao $\ce{CO2}$ um coeficiente de fugacidade próprio. Por isso o pacote escreve a fugacidade do $\ce{CO2}$ no líquido como


<a id="eq:storage_fco2"></a>

\[
f_{\ce{CO2}}^{L} = m_{\ce{CO2}}\,\gamma_{\ce{CO2}}\,
    \exp\!\left(\frac{\mu_{\ce{CO2}}^{l(0)}}{RT}\right) C(T,P),
  \qquad
  C(T,P) = \frac{f_{\ce{CO2}}^{\mathrm{PR}}(T,P)}
               {(P - P_{w}^{\mathrm{sat}})\,\varphi_{\ce{CO2}}^{\mathrm{Duan}}(T,P)}\tag{43}
\]


em que $f_{\ce{CO2}}^{\mathrm{PR}}$ é a fugacidade do $\ce{CO2}$ em uma fase de $\ce{CO2}$ saturada com água, calculada com a fase de Peng–Robinson do próprio pacote sobre água pura. Sob uma fase de $\ce{CO2}$, o flash então retorna a solubilidade de Duan–Sun (com desvio de até 0.25 % em água pura), e $C$ tende a um no limite de gás ideal. O coeficiente de fugacidade que o flash usa é $\varphi_{\ce{CO2}}^{L} = f_{\ce{CO2}}^{L}/(x_{\ce{CO2}}P)$, com $x_{\ce{CO2}}$ a fração molar aparente. Um líquido que não contém água ($\ce{CO2}$ denso) usa a fugacidade do $\ce{CO2}$ puro pela equação de estado de Span–Wagner .

##### Água

A fugacidade da água no líquido é


<a id="eq:storage_fw"></a>

\[
f_{\ce{H2O}}^{L} = a_{w}\,P_{w}^{\mathrm{sat}}\,\varphi_{w}^{\mathrm{sat}}
    \exp\!\left[\frac{V_{w}\,(P - P_{w}^{\mathrm{sat}})}{RT}\right],
  \qquad
  a_{w} = \frac{1}{1 + M_{w}\sum_{i} m_{i}}\tag{44}
\]


com $P_{w}^{\mathrm{sat}}$ e o volume do líquido $V_{w}$ pela IAPWS-IF97 , $\varphi_{w}^{\mathrm{sat}}$ pela equação de estado do vapor na saturação, e a soma sobre todas as partículas dissolvidas (os íons de um sal contados separadamente, o $\ce{CO2}$ dissolvido e os outros solutos). O coeficiente de fugacidade é $\varphi_{\ce{H2O}}^{L} =
f_{\ce{H2O}}^{L}/(x_{\ce{H2O}}P)$, de modo que a diluição da água pelos solutos é contada uma vez. A lei de Raoult não inclui um coeficiente osmótico: a pressão de vapor da água sobre NaCl 3.6 mol/kg resulta 2.2 % alta (Tabela [24](#tab:storage_brine_vapour_pressure)).

##### Fase rica em CO$_2$

O vapor, ou a fase densa rica em $\ce{CO2}$, segue Peng–Robinson sobre os componentes moleculares. O parâmetro binário $\ce{CO2}$–água $k_{ij} = 0.193$ foi ajustado ao teor de água da fase de $\ce{CO2}$ dado por Spycher, Pruess e Ennis-King  de 288 a 373 K e de 75 a 500 bar (desvio médio de 2.6 %); com $k_{ij} = 0$, o teor de água ficava três a quatro vezes alto demais abaixo de 310 K. Usa-se a raiz com a menor energia de Gibbs, exceto para uma fase rica em água, que fica na raiz de vapor: abaixo da temperatura crítica do $\ce{CO2}$ e acima da sua pressão de vapor, a fase rica em $\ce{CO2}$ é um líquido, e a sua raiz de vapor seria um estado metaestável com uma fugacidade cerca de 50 % alta demais. A entalpia e a entropia residuais dessa fase vêm das mesmas fugacidades de Peng–Robinson.

##### Densidade do líquido

A densidade de um líquido aquoso é calculada por quilograma de água:


<a id="eq:storage_density"></a>

\[
V = \frac{1}{\rho_{w}(T,P)} + \sum_{s} m_{s}\,V_{\varphi,s}(T,P,m^{*})
      + m_{\ce{CO2}}\,V_{\varphi,\ce{CO2}}(T,P),
  \qquad
  \rho = \frac{1 + \sum_{s} m_{s}M_{s} + m_{\ce{CO2}}M_{\ce{CO2}}}{V}\tag{45}
\]


em que $\rho_{w}$ é a densidade da água pela IAPWS-IF97. A salmoura é tomada como os cloretos dos seus cátions (regra de Young), com cada volume molar aparente $V_{\varphi,s}$ avaliado na força iônica da salmoura inteira. Os volumes molares aparentes de NaCl, KCl, $\ce{CaCl2}$ e $\ce{MgCl2}$ são polinômios de 13 termos em $T$, $P$ e $\sqrt{m}$ ajustados às densidades de Al Ghafri, Maitland e Trusler  (283 a 473 K, até 68 MPa e 6 mol/kg). O volume molar aparente do $\ce{CO2}$ dissolvido é ajustado a McBride-Wright, Maitland e Trusler  (274 a 449 K, até 70 MPa). Os outros íons são mapeados pela carga: um cátion monovalente diferente de $\ce{Na+}$ e $\ce{K+}$ conta como $\ce{Na+}$, um divalente como $\ce{Ca^{2+}}$ e um trivalente como três $\ce{Na+}$; um ânion diferente de $\ce{Cl-}$ é tomado como os cloretos da sua carga, com a sua própria massa. Dentro de $V_{\varphi}$, a temperatura, a pressão e a molalidade são mantidas nas faixas ajustadas. Os outros solutos moleculares somam o seu próprio volume molar de líquido.

##### Entalpia e calor de solução

O $\ce{CO2}$ dissolvido fica na sua referência de gás ideal, mais a sua entalpia molar parcial de solução, obtida da inclinação do potencial químico de Duan–Sun com a temperatura:


<a id="eq:storage_hsol"></a>

\[
\bar{H}_{\ce{CO2}} - H_{\ce{CO2}}^{\mathrm{ig}} = -RT^{2}
    \left[\frac{\partial}{\partial T}\left(\frac{\mu_{\ce{CO2}}^{l(0)}}{RT}
      + \ln\gamma_{\ce{CO2}}\right)\right]_{P,m}\tag{46}
\]


O restante do líquido usa a entalpia dos pacotes de eletrólitos (gás ideal menos o calor de vaporização). A entalpia em excesso da salmoura é uma opção, desligada por padrão: quando ela está ligada, $H^{E} = -RT^{2}\sum_{i}x_{i}\,\partial\ln\gamma_{i}/\partial T$ pelo modelo NRTL de eletrólitos sobre as espécies verdadeiras (a água, os íons dos sais e os gases dissolvidos), com todo par cátion–ânion nos parâmetros do NaCl, cujos termos de entalpia foram ajustados à entalpia molar aparente relativa de soluções de NaCl de Pitzer, Peiper e Busey  (rms de 119 J/mol a 25 °C, 151 a 60 °C e 169 a 100 °C). Apenas o NaCl é validado, e o KCl fica dentro de 260 J/mol dos dados de Parker  até 2.5 mol/kg. Com a opção ligada, a capacidade calorífica da salmoura se afasta da medida (NaCl 5 mol/kg a 20 °C: 3.550 contra 3.345 kJ/(kg$\cdot$K), e 3.197 com a opção desligada), e é por isso que ela fica desligada. O vapor é o gás ideal mais a entalpia residual das suas fugacidades de Peng–Robinson. Um líquido sem água ($\ce{CO2}$ denso que um flash rotula como líquido) usa a entalpia da equação de estado do vapor, de modo que o rótulo não muda a sua entalpia.

##### pH e especiação de carbonatos

O pH e a força iônica de um líquido vêm de uma especiação de carbonatos no seu carbono dissolvido total. A primeira e a segunda constantes de dissociação do ácido carbônico e o produto iônico da água são os de Edwards et al. ; o balanço de cargas com os íons fortes da salmoura define $m_{\ce{H+}}$. Os íons usam os coeficientes de atividade de Davies ,


<a id="eq:storage_davies"></a>

\[
\log_{10}\gamma_{i} = -A\,z_{i}^{2}\left(\frac{\sqrt{I}}{1 + \sqrt{I}}
    - 0.3\,I\right),
  \qquad A = 0.51,\tag{47}
\]


o $\ce{CO2}$ dissolvido usa o coeficiente de Duan–Sun da Eq. [42](#eq:duansun_gamma), e a atividade da água é a da Eq. [44](#eq:storage_fw). O pH é $-\log_{10}(\gamma_{\ce{H+}}
m_{\ce{H+}})$. A equação de Davies perde precisão acima de uma força iônica de cerca de 0.5 mol/kg, de modo que o pH de salmouras concentradas é indicativo.

##### Aprisionamento mineral

O pacote informa o índice de saturação dos minerais carbonáticos na salmoura,


<a id="eq:storage_si"></a>

\[
\mathrm{SI} = \log_{10}\frac{\mathrm{IAP}}{K_{sp}(T)}\tag{48}
\]


em que IAP é o produto de atividade iônica da especiação (coeficientes de Davies). $\mathrm{SI} > 0$ significa que a salmoura está supersaturada e que o mineral pode precipitar; $\mathrm{SI} < 0$ significa que ele pode se dissolver. Os produtos de solubilidade são escritos na base $\ce{CO3^{2-}}$:


\[
\begin{alignat}
{2}
  $\ce{CaCO3}$             &\;$\ce{<=>}$\; $\ce{Ca^{2+} + CO3^{2-}}$
    &&\qquad \text{calcite~[Plummer1982]} \\
  $\ce{MgCO3}$             &\;$\ce{<=>}$\; $\ce{Mg^{2+} + CO3^{2-}}$
    &&\qquad \text{magnesite~[Benezeth2011]} \\
  $\ce{FeCO3}$             &\;$\ce{<=>}$\; $\ce{Fe^{2+} + CO3^{2-}}$
    &&\qquad \text{siderite~[Benezeth2009]} \\
  $\ce{CaMg(CO3)2}$        &\;$\ce{<=>}$\; $\ce{Ca^{2+} + Mg^{2+} + 2 CO3^{2-}}$
    &&\qquad \text{dolomite~[Benezeth2018]} \\
  $\ce{NaAlCO3(OH)2}$      &\;$\ce{<=>}$\; $\ce{Na+ + Al^{3+} + CO3^{2-} + 2 OH-}$
    &&\qquad \text{dawsonite~[ParkhurstAppelo2013]}
\end{alignat}
\]


com $\log_{10}K_{sp} = a + bT + c/T + d\log_{10}T + eT^{2} + f/T^{2}$. A calcita segue Plummer e Busenberg  (0 a 90 °C), a magnesita, a siderita e a dolomita seguem as medições de Benezeth et al. (50 a 200, 25 a 250 e 50 a 253 °C), e a dawsonita segue o banco de dados `llnl.dat` do PHREEQC , levado a esta base com a segunda constante de dissociação do ácido carbônico de Plummer e Busenberg e o produto iônico da água de `llnl.dat`. Fora dessas faixas, as correlações são extrapoladas. O pacote não tem espécies de alumínio, de modo que a dawsonita tem um produto de solubilidade, mas não tem índice de saturação. A Tabela [25](#tab:storage_ksp) compara as correlações com o `llnl.dat`.

##### Faixa de validade e limitações



<a id="tab:storage_envelope"></a>



| Propriedade | Faixa recomendada |
|:---|:---|
| Temperatura | 273–533 K (Duan–Sun); densidades ajustadas em 283–473 K |
| Pressão | até 2000 bar (Duan–Sun); densidades ajustadas até 700 bar |
| Salinidade | NaCl até cerca de 6 mol/kg; veja as limitações para KCl, $\ce{CaCl2}$, $\ce{MgCl2}$ |
| Teor de CO$_2$ | de traços até a saturação |
| Minerais | calcita, magnesita, siderita, dolomita (dawsonita: apenas $K_{sp}$) |

Tabela 19: Faixa de operação recomendada do PP Armazenamento de CO$_2$



- Duan e Sun contam $\ce{K+}$ como $\ce{Na+}$ e $\ce{Mg^{2+}}$ como $\ce{Ca^{2+}}$ (Eq. [42](#eq:duansun_gamma)). Em salmouras de KCl, $\ce{CaCl2}$ e $\ce{MgCl2}$, o modelo prevê uma solubilidade de $\ce{CO2}$ menor que a medida, principalmente em alta molalidade e baixa temperatura: em média 18 % abaixo em KCl, 11 % em $\ce{CaCl2}$ e 10 % em $\ce{MgCl2}$ (Tabela [20](#tab:storage_co2_solubility)), e até 24 % a 6 mol/kg de $\ce{CaCl2}$ e 15 % a 5 mol/kg de $\ce{MgCl2}$.

- O flash não forma uma fase de sal sólido. A 473 K e 1 bar, uma salmoura pode secar completamente, e o pacote não precipita o sal.

- O teor de água da fase de $\ce{CO2}$ segue Spycher e Pruess e os pontos de orvalho de Kim et al. ; os dados de Raman de Wang et al.  ficam bem acima de ambos (Tabela [23](#tab:storage_water_in_co2)).

- O pH e os índices de saturação usam os coeficientes de atividade de Davies e são indicativos acima de uma força iônica de cerca de 0.5 mol/kg.

##### Validação

As Tabelas [20](#tab:storage_co2_solubility) a [25](#tab:storage_ksp) comparam o pacote com dados experimentais. Elas foram geradas pelo script `validate.py` na pasta de ajuste do código-fonte do pacote (`Storage/Fitting`), que executa cerca de 3000 flashes do pacote distribuído, um ou mais por ponto de dados; a mesma pasta contém os arquivos de dados com as suas citações e DOIs, os scripts de ajuste e os resultados ponto a ponto. Na coluna *Uso*, *ajuste* significa que os parâmetros foram regredidos ao conjunto de dados, e *verificação* significa que ele foi apenas comparado. Nenhum parâmetro foi ajustado aos dados de solubilidade de $\ce{CO2}$: os parâmetros de Duan–Sun são os publicados. Os conjuntos de dados de Song et al., Hebach et al., Kim et al. e Nasirzadeh et al. não foram usados em nenhum ajuste.

O conjunto de NaCl de Mohammadian et al. fica longe dos outros conjuntos de NaCl (24 % acima do modelo em média e até 240 % em pontos isolados, contra 1.5 a 5 % dos outros) e fica fora do total de NaCl. Também ficam de fora: os pontos de McBride-Wright et al. a 100 MPa (o ajuste vai até 70 MPa), os pontos de Kamps et al. sem $\ce{CO2}$, os conjuntos de KI e de $\ce{AlCl3}$ de Al Ghafri et al., e o conjunto 5 de Song et al., que repete os pontos sem $\ce{CO2}$ dos conjuntos 1 a 4 e é usado uma vez como a verificação da salmoura.

Os nomes curtos nas tabelas se referem às seguintes fontes. Solubilidade de $\ce{CO2}$: Messabeb 2016 , Koschel 2006 , Qin 2008 , Lucile 2012 , Tong 2013 , Messabeb 2017 , Wang 2019 , Mohammadian 2015 , Carvalho 2015 , Guo 2016 , Kamps 2007 . Densidade: Al Ghafri 2012 , Song 2013 , McBride-Wright 2015 , Hebach 2004 . Calor de solução: Koschel 2006 . Água na fase de $\ce{CO2}$: Kim 2012 , Wang 2018 . Pressão de vapor da salmoura: Nasirzadeh 2004 .



<a id="tab:storage_co2_solubility"></a>



| Sistema | Fonte | Uso | $n$ | AAD (%) | Viés (%) | Máx. (%) |
|:---|:---|:---|---:|---:|---:|---:|
| Água | Messabeb 2016 | verificação | $4$ | $1.6$ | $-1.6$ | $2.8$ |
| Água | Koschel 2006 | verificação | $8$ | $2.5$ | $+1.1$ | $5.4$ |
| Água | Qin 2008 | verificação | $7$ | $4.1$ | $-4.1$ | $8.4$ |
| Água | Lucile 2012 | verificação | $30$ | $3.0$ | $-0.8$ | $8.4$ |
| Água | Tong 2013 | verificação | $5$ | $0.1$ | $0.0$ | $0.2$ |
| Água | Messabeb 2017 | verificação | $8$ | $2.5$ | $-2.5$ | $3.8$ |
| Água | Wang 2019 | verificação | $198$ | $1.6$ | $-0.7$ | $5.4$ |
| Água | Mohammadian 2015 | verificação | $20$ | $1.0$ | $+0.7$ | $4.1$ |
| Água | Carvalho 2015 | verificação | $66$ | $6.3$ | $-2.5$ | $30.8$ |
| Água | Todos os conjuntos | verificação | $346$ | $2.6$ | $-1.0$ | $30.8$ |
| NaCl | Messabeb 2016 | verificação | $36$ | $3.7$ | $-3.2$ | $10.2$ |
| NaCl | Koschel 2006 | verificação | $14$ | $5.1$ | $-0.9$ | $13.7$ |
| NaCl | Wang 2019 | verificação | $306$ | $1.5$ | $-0.4$ | $7.7$ |
| NaCl | Mohammadian 2015 (fora do total) | verificação | $49$ | $24.2$ | $+24.2$ | $237.8$ |
| NaCl | Carvalho 2015 | verificação | $44$ | $5.2$ | $-3.3$ | $13.8$ |
| NaCl | Guo 2016 | verificação | $180$ | $3.3$ | $-1.4$ | $11.0$ |
| NaCl | Todos os conjuntos | verificação | $580$ | $2.6$ | $-1.1$ | $13.8$ |
| KCl | Kamps 2007 | verificação | $98$ | $17.6$ | $-17.6$ | $35.6$ |
| CaCl$_2$ | Tong 2013 | verificação | $36$ | $8.3$ | $-7.9$ | $24.8$ |
| CaCl$_2$ | Messabeb 2017 | verificação | $36$ | $14.0$ | $-13.9$ | $39.7$ |
| CaCl$_2$ | Todos os conjuntos | verificação | $72$ | $11.1$ | $-10.9$ | $39.7$ |
| MgCl$_2$ | Tong 2013 | verificação | $39$ | $10.2$ | $-9.3$ | $33.5$ |

Tabela 20: Solubilidade de CO$_2$ em água e em salmouras de cloretos: flash do pacote Armazenamento de CO$_2$ comparado com dados experimentais (desvio 100 (calc/exp - 1)). Nenhum parâmetro do pacote foi ajustado a esses dados.



Mohammadian 2015 (NaCl) fica longe dos outros conjuntos de NaCl e fica fora do total de NaCl. Duan e Sun contam K+ como Na+ e Mg2+ como Ca2+ (Eq. 9 deles): o modelo prevê uma solubilidade de CO$_2$ menor que a medida em salmouras de KCl, CaCl$_2$ e MgCl$_2$, principalmente em alta molalidade e baixa temperatura.



<a id="tab:storage_density"></a>



| Líquido | Fonte | Uso | $n$ | AAD (kg/m$^3$) | Viés (kg/m$^3$) | Máx. (kg/m$^3$) |
|:---|:---|:---|---:|---:|---:|---:|
| Salmoura de NaCl | Al Ghafri 2012 | ajuste | $189$ | $0.39$ | $-0.01$ | $2.10$ |
| Salmoura de KCl | Al Ghafri 2012 | ajuste | $189$ | $0.37$ | $0.00$ | $1.84$ |
| Salmoura de CaCl$_2$ | Al Ghafri 2012 | ajuste | $197$ | $0.63$ | $-0.02$ | $3.10$ |
| Salmoura de MgCl$_2$ | Al Ghafri 2012 | ajuste | $204$ | $0.65$ | $0.00$ | $3.30$ |
| Salmoura de NaCl+KCl | Al Ghafri 2012 | verificação | $260$ | $0.45$ | $-0.33$ | $2.44$ |
| Salmoura de NaCl | Song 2013 | verificação | $100$ | $1.36$ | $-0.39$ | $3.83$ |
| CO$_2$ + água | McBride-Wright 2015 | ajuste | $74$ | $0.21$ | $-0.04$ | $0.66$ |
| CO$_2$ + salmoura de NaCl | Song 2013 | verificação | $300$ | $1.59$ | $-1.46$ | $4.61$ |
| Água saturada com CO$_2$ | Hebach 2004 | verificação | $205$ | $1.01$ | $-0.63$ | $2.14$ |

Tabela 21: Densidade do líquido de salmouras e de soluções de CO$_2$: pacote Armazenamento de CO$_2$ comparado com dados experimentais (desvio calc - exp).





<a id="tab:storage_heat_of_solution"></a>



| Solvente | $T$ | Uso | $n$ | AAD (kJ/mol) | Viés (kJ/mol) | Máx. (kJ/mol) |
|:---|:---|:---|---:|---:|---:|---:|
| Água | 323.1 K | verificação | $5$ | $0.33$ | $+0.05$ | $0.54$ |
| NaCl 1 mol/kg | 323.1 K | verificação | $4$ | $0.41$ | $+0.41$ | $1.23$ |
| NaCl 3 mol/kg | 323.1 K | verificação | $4$ | $0.12$ | $-0.10$ | $0.22$ |
| Água | 373.1 K | verificação | $3$ | $0.30$ | $+0.30$ | $0.49$ |
| NaCl 1 mol/kg | 373.1 K | verificação | $3$ | $0.40$ | $+0.40$ | $0.57$ |
| NaCl 3 mol/kg | 373.1 K | verificação | $3$ | $0.23$ | $+0.23$ | $0.33$ |
| Todos |  | verificação | $22$ | $0.30$ | $+0.20$ | $1.23$ |

Tabela 22: Calor de solução de CO$_2$ em água e em salmoura de NaCl em diluição infinita: pacote Armazenamento de CO$_2$ (misturador e aquecedor de volta à temperatura da alimentação) comparado com Koschel et al. (2006), tomado como a média de $H_{mix}/x$(CO$_2$) dos três pontos mais diluídos de cada isoterma e isóbara (desvio calc - exp).





<a id="tab:storage_water_in_co2"></a>



| Fonte     | Uso         |  $n$ |  AAD (%) |  Viés (%) | Máx. (%) |
|:----------|:------------|-------:|---------:|----------:|---------:|
| Kim 2012  | verificação | $25$ |  $7.3$ |  $-7.3$ | $12.1$ |
| Wang 2018 | verificação | $45$ | $34.1$ | $-34.1$ | $48.0$ |

Tabela 23: Teor de água da fase rica em CO$_2$ sobre água: flash do pacote Armazenamento de CO$_2$ comparado com dados experimentais (desvio 100 (calc/exp - 1)). O kij CO$_2$-água de 0.193 foi ajustado à correlação de Spycher, Pruess e Ennis-King (2003), e não a esses dados.



Kim 2012: temperaturas de orvalho a 8.1, 10.1 e 20.1 MPa, 283 a 312 K. Wang 2018: Raman in situ, 313 a 473 K, 10 a 50 MPa.



<a id="tab:storage_brine_vapour_pressure"></a>



| Salmoura           | Uso         |  $n$ | AAD (%) | Viés (%) | Máx. (%) |
|:-------------------|:------------|-------:|--------:|---------:|---------:|
| NaCl 1.0684 mol/kg | verificação | $14$ | $0.1$ |  $0.0$ |  $0.4$ |
| NaCl 2.195 mol/kg  | verificação | $14$ | $0.4$ | $+0.4$ |  $0.6$ |
| NaCl 3.5714 mol/kg | verificação | $14$ | $2.2$ | $+2.2$ |  $2.6$ |
| Todas              | verificação | $42$ | $0.9$ | $+0.9$ |  $2.6$ |

Tabela 24: Pressão de vapor da água sobre salmoura de NaCl, 298 a 363 K: pressão de bolha da salmoura com o pacote Armazenamento de CO$_2$ comparada com Nasirzadeh et al. (2004) (desvio 100 (calc/exp - 1)).



O pacote aplica a lei de Raoult sobre os íons dissolvidos (sem coeficiente osmótico).



<a id="tab:storage_ksp"></a>



| Mineral | Fonte | Faixa ($^\circ$C) | 0 $^\circ$C | 25 $^\circ$C | 50 $^\circ$C | 100 $^\circ$C | 150 $^\circ$C |
|:---|:---|:---|---:|---:|---:|---:|---:|
| Calcita | Plummer e Busenberg 1982 | 0 a 90 | $-8.38$ | $-8.48$ | $-8.66$ | ($-9.27$) | ($-10.16$) |
|  | llnl.dat (PHREEQC) | 0 a 300 | $-8.37$ | $-8.53$ | $-8.73$ | $-9.28$ | $-10.06$ |
| Magnesita | Benezeth et al. 2011 | 50 a 200 | ($-7.40$) | ($-7.80$) | $-8.26$ | $-9.35$ | $-10.57$ |
|  | llnl.dat (PHREEQC) | 0 a 300 | $-7.62$ | $-8.08$ | $-8.53$ | $-9.46$ | $-10.51$ |
| Siderita | Benezeth et al. 2009 | 25 a 250 | ($-10.73$) | $-10.90$ | $-11.18$ | $-11.93$ | $-12.81$ |
|  | llnl.dat (PHREEQC) | 0 a 300 | $-10.30$ | $-10.57$ | $-10.86$ | $-11.55$ | $-12.43$ |
| Dolomita | Benezeth et al. 2018 | 50 a 253 | ($-16.77$) | ($-17.19$) | $-17.82$ | $-19.52$ | $-21.63$ |
|  | llnl.dat (PHREEQC) | 0 a 300 | $-17.78$ | $-18.23$ | $-18.74$ | $-20.01$ | $-21.66$ |
| Dawsonita | llnl.dat, K2 de Plummer e Busenberg | 0 a 200 | $-34.91$ | $-34.02$ | $-33.42$ | $-32.91$ | $-33.10$ |
|  | llnl.dat (PHREEQC) | 0 a 200 | $-34.89$ | $-34.04$ | $-33.44$ | $-32.83$ | $-32.89$ |

Tabela 25: Produtos de solubilidade dos minerais carbonáticos, $\log_{10} K_{sp}$ na base CO$_3^{2-}$ (MineralTrapping.cs), com o banco de dados LLNL do PHREEQC levado à mesma base para comparação. Os valores entre parênteses ficam fora da faixa de temperatura da fonte.



A primeira linha de cada mineral é o pacote. Os valores do llnl.dat são levados à base CO$_3^{2-}$ com K2 e Kw do llnl.dat; a dawsonita do pacote usa o K2 de Plummer e Busenberg (1982). Dolomita comparada com as 14 constantes medidas de Benezeth et al. (2018), Tabela 6: desvio médio de 0.35, viés de -0.02 e maior desvio de 1.03 unidades log.

###### Domínios de aplicação

- **Injeção em aquíferos salinos:** solubilidade do $\ce{CO2}$, densidade da salmoura e teor de água da fase de $\ce{CO2}$ nas condições de $T$, $P$ e salinidade do reservatório.

- **EOR com CO$_2$ e poços de injeção:** comportamento de fases $\ce{CO2}$–salmoura e o calor de solução no balanço de energia.

- **Armazenamento de longo prazo:** índices de saturação dos minerais carbonáticos como triagem para o aprisionamento mineral (apenas equilíbrio, sem cinética de precipitação).

- **Integridade de poços:** pH e química de carbonatos da salmoura perto do poço.

#### PC-SAFT para polímeros {#sec:pcsaft_polymers}

##### Visão geral {#visão-geral-83}

A equação de estado Perturbed-Chain SAFT  escreve a energia de Helmholtz residual de uma mistura como a soma de uma referência de cadeia rígida, de uma contribuição de dispersão e, para espécies com ligações de hidrogênio, de um termo de associação :


<a id="eq:pcsaft_ares"></a>

\[
\tilde{a}^{\mathrm{res}} = \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}}
    + \tilde{a}^{\mathrm{assoc}}\tag{49}
\]


em que cada molécula é uma cadeia de $m$ esferas tangentes de diâmetro $\sigma$ e energia de dispersão $\varepsilon/k$. O DWSIM estende o modelo aos polímeros: ele escala o número de segmentos com a massa molar, acrescenta salvaguardas numéricas que mantêm a solução estável nos números de segmentos muito grandes de uma macromolécula, inicializa o flash líquido–líquido para que uma solução de polímero se separe sem uma estimativa manual, e fornece propriedades de transporte para fases que contêm polímeros. O tratamento dos polímeros segue Tumakaka et al.  e o trabalho de parâmetros de Tihic et al.  e de Kontogeorgis e Folas .

##### Número de segmentos e parâmetros de componentes puros

Um polímero de massa molar numérica média $M_n$ é uma cadeia cujo número de segmentos cresce linearmente com a massa molar. O DWSIM armazena uma razão específica por massa molar $(m/M)$ por unidade de repetição e calcula


<a id="eq:pcsaft_msegment"></a>

\[
m = \left(\frac{m}{M}\right) M_n\tag{50}
\]


de modo que uma única linha de parâmetros cobre qualquer comprimento de cadeia; as moléculas pequenas mantêm o seu $m$ absoluto tabelado. Apenas três parâmetros de componente puro são necessários por polímero: a razão $(m/M)$ e o tamanho $\sigma$ e a energia $\varepsilon/k$ do segmento, todos referidos à unidade de repetição. A Tabela [26](#tab:pcsaft_polymers) lista os polímeros incluídos. As constantes críticas do pseudocomponente inserido servem apenas para as estimativas iniciais; a fugacidade do PC-SAFT usa exclusivamente $(m/M)$, $\sigma$ e $\varepsilon/k$.



<a id="tab:pcsaft_polymers"></a>



| Polímero | $m/M$ (mol/g) | $\sigma$ (Å) | $\varepsilon/k$ (K) | Associação |
|:---|:--:|:--:|:--:|:---|
| Polietileno (HDPE) | 0.0263 | 4.0217 | 252.0 | nenhuma |
| Polietileno (LDPE) | 0.0263 | 4.0217 | 249.5 | nenhuma |
| Polipropileno | 0.02305 | 4.1000 | 217.0 | nenhuma |
| Polibuteno | 0.0140 | 4.2000 | 230.0 | nenhuma |
| Poli-isobuteno | 0.02350 | 4.1000 | 265.5 | nenhuma |
| Poliestireno | 0.0190 | 4.1071 | 267.0 | nenhuma |
| Poli(acetato de vinila) | 0.03211 | 3.3972 | 204.65 | nenhuma |
| Polidimetilsiloxano | 0.0324 | 3.5310 | 204.9 | nenhuma |
| Poli(metacrilato de n-butila) | 0.0241 | 3.8840 | 264.7 | nenhuma |
| Polibutadieno | 0.0245 | 4.0970 | 288.84 | nenhuma |
| Poli($\alpha$-metilestireno) | 0.0204 | 4.2040 | 354.05 | nenhuma |
| Poli(metacrilato de metila) | 0.0270 | 3.5530 | 264.60 | nenhuma |
| Poli(acrilato de metila) | 0.0292 | 3.5110 | 268.3 | nenhuma |
| Poli(etilenoglicol) | 0.0192 | 4.0890 | 322.2 | 4C/ether |

Tabela 26: Parâmetros PC-SAFT dos polímeros incluídos (por unidade de repetição)



Para a maioria dos polímeros, $\sigma$ e $\varepsilon/k$ são tomados como os valores assintóticos de alta massa molar, o que é preciso na faixa macromolecular. Para os glicóis, $\sigma$ e $\varepsilon/k$ dependem de fato da massa molar, de modo que a faixa dos oligômeros exige parâmetros específicos por massa molar em vez da única linha distribuída.

##### Associação com multiplicidade de sítios

Para um polímero com ligações de hidrogênio, o termo de associação usa o modelo de sítios de Chapman e Huang–Radosz . A força de associação entre o sítio $A$ da molécula $i$ e o sítio $B$ da molécula $j$ é


<a id="eq:pcsaft_delta"></a>

\[
\Delta^{A_i B_j} = d_{ij}^{3}\, g_{ij}^{\mathrm{hs}}\, \kappa^{A_i B_j}
    \left[ \exp\!\left(\frac{\varepsilon^{A_i B_j}}{kT}\right) - 1 \right]\tag{51}
\]


em que $\kappa$ e $\varepsilon$ são o volume e a energia de associação, e $g_{ij}^{\mathrm{hs}}$ é a função de distribuição radial de esferas rígidas. As associações cruzadas entre espécies diferentes usam as regras de combinação padrão, $\varepsilon^{A_i B_j} = \tfrac{1}{2}(\varepsilon^{A_i}+\varepsilon^{B_j})$ e um $\kappa$ de média geométrica escalado pelos tamanhos dos segmentos.

A fração $X^{A_i}$ dos sítios do tipo $A$ na molécula $i$ que *não* estão ligados resulta do balanço de ação das massas


<a id="eq:pcsaft_xa"></a>

\[
X^{A_i} = \left[ 1 + \sum_{j} \rho\, x_j \sum_{B_j}
    n_{B_j}\, X^{B_j}\, \Delta^{A_i B_j} \right]^{-1}\tag{52}
\]


em que $\rho$ é a densidade numérica, $x_j$ a fração molar e $n_{B_j}$ a *multiplicidade* do tipo de sítio $B$, isto é, quantos sítios idênticos desse tipo cada molécula tem. A contribuição da associação para a energia de Helmholtz é então


<a id="eq:pcsaft_aassoc"></a>

\[
\tilde{a}^{\mathrm{assoc}} = \sum_i x_i \sum_{A_i} n_{A_i}
    \left[ \ln X^{A_i} - \frac{X^{A_i}}{2} + \frac{1}{2} \right] .\tag{53}
\]


A multiplicidade $n$ permite que um único tipo de sítio doador e um único tipo de sítio aceptor representem muitos sítios idênticos, e é isso que torna tratável uma cadeia longa que se associa: sem ela, uma molécula com centenas de sítios de ligação precisaria de um sistema de frações de sítios igualmente grande. Três esquemas são suportados: *2B* (um doador e um aceptor), *4C* (dois doadores e dois aceptores) e *4C/ether*, o modelo de poli(etilenoglicol) de Kontogeorgis e Folas . No esquema 4C/ether, os dois grupos hidroxila das extremidades dão dois sítios doadores e dois aceptores, e cada oxigênio de éter ao longo da cadeia principal acrescenta um sítio aceptor, com uma contagem que cresce com a massa molar como


<a id="eq:peg_ether"></a>

\[
N_{\mathrm{ether}} = 0.022\, M_n - 1.409 .\tag{54}
\]


Por isso o poli(etilenoglicol) é representado com dois sítios doadores e $2 + N_{\mathrm{ether}}$ sítios aceptores, todos com o mesmo volume de associação $\kappa = 0.0235$ e a mesma energia $\varepsilon/k = 2080$ K.

##### Tratamento numérico em números de segmentos elevados

Três salvaguardas mantêm o cálculo estável quando $m$ é grande.

###### Fugacidade logarítmica

O coeficiente de fugacidade de uma macromolécula sofre underflow para zero em precisão dupla, porque $\ln\varphi_i$ é da ordem do número de segmentos e pode chegar a várias centenas ou a alguns milhares em magnitude. Por isso o DWSIM trabalha com o *logaritmo* do coeficiente de fugacidade em todo o cálculo, e a razão de distribuição entre as fases é obtida como


<a id="eq:pcsaft_kvalue"></a>

\[
K_i = \exp\!\left( \ln\varphi_i^{\,L} - \ln\varphi_i^{\,V} \right)\tag{55}
\]


em vez de uma razão $\varphi_i^{L}/\varphi_i^{V}$ de dois números que são ambos arredondados para zero.

###### Raiz da densidade delimitada

A densidade reduzida (fração de empacotamento $\eta$) é encontrada pela delimitação das mudanças de sinal de $P - P_{\mathrm{calc}}(\eta)$ na faixa física $(0,\,0.7405)$ e pela escolha da raiz do líquido (maior $\eta$) ou do vapor (menor $\eta$). Isso evita as raízes espúrias de baixa densidade e a singularidade de empacotamento compacto em que um minimizador de objetivo quadrático pode cair quando a fase é rica em polímero.

###### Solução limitada das frações de sítios

As frações de sítios da Equação [52](#eq:pcsaft_xa) são resolvidas por substituição sucessiva amortecida, que mantém cada fração em $(0,1]$ por construção. Um minimizador sem restrições pode retornar uma fração negativa e transformar os termos $\ln X^{A_i}$ em um valor não numérico, especialmente quando a cadeia se associa e tem muitos segmentos.

##### Equilíbrio líquido–líquido

Uma solução de polímero se separa em diluição extrema em base molar (a fração molar do polímero na fronteira de fases pode ser da ordem de $10^{-5}$), que a busca de estabilidade comum a partir de estimativas de componentes puros não alcança. O DWSIM inicializa a separação a partir da *espinodal* da equação de estado: o limite da estabilidade intrínseca é localizado pela derivada analítica, em relação à composição, do coeficiente de fugacidade logarítmico, e as duas estimativas de líquido são colocadas logo fora dessa janela. A separação é então convergida pela descida direta da energia de Gibbs bifásica, que se afasta da solução trivial (monofásica) na qual um passo simples de substituição sucessiva ou de Newton nos resíduos colapsa. A identidade das fases é julgada em base *mássica*, porque os dois líquidos de um sistema com polímero são quase indistinguíveis pela fração molar, mas bem separados pela fração mássica. Com essa inicialização, a lacuna de miscibilidade é alcançada automaticamente tanto pelo flash dedicado Simple LLE quanto pelo flash geral Nested Loops (VLLE) usado por uma corrente de matéria, sem uma estimativa manual das fases.

##### Propriedades de fases que contêm polímeros

A densidade de uma fase polimérica vem da equação de estado, $\rho = PM/(ZRT)$, com a compressibilidade $Z$ do PC-SAFT, e não de uma correlação para baixa massa molar. As propriedades de transporte usam os dados fornecidos pelo usuário para cada componente quando eles existem. Quando um polímero não tem dados, usa-se uma estimativa por polímero em vez de uma correlação de estados correspondentes, porque esta depende das constantes críticas do polímero, que são apenas valores provisórios: a condutividade térmica do líquido vem de uma curva reduzida de Van Krevelen ancorada no valor a 298 K, e a tensão superficial vem de um valor de referência a 293 K com uma inclinação linear com a temperatura. As propriedades de transporte das misturas são combinadas em base de fração mássica, de forma logarítmica (Arrhenius) para a viscosidade, cujos valores abrangem ordens de grandeza, e de forma linear para a condutividade térmica e a tensão superficial. Uma média por fração molar deixaria que a fração molar ínfima do polímero apagasse a contribuição do polímero.

##### Polidispersidade

Um polímero real é uma mistura de comprimentos de cadeia, e não uma massa molar única. A ferramenta Caracterização de Polímeros (*Polymer Characterization*), no menu Ferramentas (*Tools*), discretiza uma distribuição de massas molares em um pequeno número de pseudocomponentes com a mesma química e massas molares diferentes, de modo que uma amostra polidispersa pode ser modelada diretamente. Duas distribuições estão disponíveis, Schulz-Zimm (uma distribuição Gama) e log-normal; ambas são definidas pela massa molar numérica média $M_n$ e pelo índice de polidispersidade $M_w/M_n$. As massas molares e as frações molares dos cortes são escolhidas para que as massas molares numérica média e ponderal média dos cortes sejam iguais aos alvos. Os cortes compartilham os parâmetros do polímero de base e diferem apenas na massa molar (e, portanto, no número de segmentos), e o flash líquido–líquido os separa em uma fase diluída e uma fase concentrada, fracionando os comprimentos de cadeia entre as duas.

##### Copolímeros

O PC-SAFT também modela copolímeros aleatórios e alternados, segundo Gross, Spuhl, Tumakaka e Sadowski . Um copolímero é tratado no nível dos *segmentos* das suas unidades de repetição: os termos de cadeia rígida e de dispersão são somados sobre os tipos de segmento em vez de sobre moléculas inteiras, de modo que um copolímero das unidades de repetição R e S reutiliza os parâmetros de componente puro dos dois homopolímeros. Ele é definido pelas duas unidades de repetição, pela composição do copolímero (a fração mássica de cada unidade de repetição) e pela massa molar numérica média; o número de segmentos de cada tipo resulta de $m_{iR} = w_{iR}\,M\,(m/M)_R$, e a fração de ligações entre segmentos iguais e diferentes é fixada pela composição. As interações entre segmentos diferentes usam as mesmas regras de combinação dos homopolímeros, com os parâmetros de interação binária segmento–segmento, incluindo uma correção interna da unidade de repetição, lidos da tabela de parâmetros de interação pelos números CAS dos segmentos (por exemplo, a correção etileno–propileno $k_{ij} = -0.009$ do poli(etileno-co-propileno)). Um copolímero é criado na ferramenta Caracterização de Polímeros (*Polymer Characterization*) pela escolha das duas unidades de repetição, da fração mássica e da sequência, e depois participa dos equilíbrios líquido–vapor e líquido–líquido como qualquer outro componente.

##### Validação

###### Soluções de polímeros sem associação (líquido–líquido)

A Tabela [27](#tab:pcsaft_polymer_val) compara o modelo com dados de ponto de névoa da literatura. As pressões de névoa de polipropileno/$n$-pentano e de polietileno de alta densidade/etileno reproduzem as medições de Tumakaka et al.  com diferenças de poucos bar e de poucas dezenas de bar, respectivamente, e a temperatura crítica superior de solução de poli(metacrilato de metila)/1-clorobutano coincide com a cúpula de Kontogeorgis e Folas  com diferença de cerca de dois kelvin.



<a id="tab:pcsaft_polymer_val"></a>



| Sistema | Grandeza | Experimento | Modelo |
|:---|:---|:---|:---|
| PP/$n$-pentano ($M_w$ 50.4 kg/mol) | $P$ de névoa, 5 % em massa, 177/187/197 °C | 47/59/73 bar | 48/62/72 bar |
| HDPE/etileno ($M_w$ 118 kg/mol) | $P$ de névoa, 5 % em massa, 140/150/170 °C | 1850/1780/1650 bar | 1850/1750/1650 bar |
| PMMA/1-clorobutano ($M_w$ 36.5 kg/mol) | UCST ($k_{ij} = -0.0032$) | $\approx 281$ K | $\approx 283$ K |

Tabela 27: Validação do ELL de polímeros com o PC-SAFT



###### Sistemas associativos (associação cruzada)

O termo de associação governa toda mistura em que dois componentes formam ligações de hidrogênio, incluindo as soluções aquosas de polímeros, e é validado separadamente. Os sítios diferentes se associam de forma cruzada apenas entre um doador e um aceptor, e o potencial químico de associação resulta da energia de Helmholtz de associação sempre que dois ou mais componentes se associam, de modo que o modelo satisfaz a relação de Gibbs-Duhem. A Tabela [28](#tab:pcsaft_assoc_val) compara os pontos de bolha de água com metanol e etanol, calculados com os $k_{ij}$ água–álcool distribuídos na tabela de parâmetros (metanol $-0.06$, etanol $-0.035$, 1-propanol $-0.04$), com os dados isobáricos de Yang et al.  e de Kamihama et al. . As temperaturas de bolha concordam com diferença de até 0.7 K, e as composições do vapor com diferença de até 0.03 em fração molar. Com esses $k_{ij}$, os três álcoois permanecem miscíveis com a água em toda a faixa de composição a 298 K, como acontece na realidade. A água de dois sítios da tabela de parâmetros não consegue reproduzir ao mesmo tempo o equilíbrio líquido-vapor e os coeficientes de atividade em diluição infinita dos álcoois em água; os $k_{ij}$ seguem os dados de equilíbrio líquido-vapor. A mesma associação cruzada dá ao poli(etilenoglicol) em água o *sinal* correto do desvio da lei de Raoult: a atividade da água fica abaixo do valor ideal em toda composição e massa molar, e esse desvio negativo é o que torna o polímero solúvel em água.



<a id="tab:pcsaft_assoc_val"></a>



| Sistema | $x_w$ | $T$ exp. (K) | $T$ modelo (K) | $y_w$ exp. | $y_w$ modelo |
|:---|---:|---:|---:|---:|---:|
| metanol + água, 37.5 kPa | 0.181 | 316.24 | 316.48 | 0.078 | 0.071 |
|  | 0.550 | 322.68 | 322.63 | 0.231 | 0.218 |
|  | 0.926 | 337.78 | 337.72 | 0.596 | 0.623 |
| etanol + água, 101.3 kPa | 0.099 | 351.26 | 350.56 | 0.100 | 0.083 |
|  | 0.430 | 352.39 | 352.75 | 0.312 | 0.312 |
|  | 0.910 | 359.70 | 360.01 | 0.559 | 0.589 |

Tabela 28: Validação da associação cruzada do PC-SAFT: pontos de bolha de água + álcool (fração molar de água no líquido $x_w$, fração molar de água no vapor $y_w$)



###### Copolímeros

O modelo de copolímeros no nível dos segmentos reproduz os dois limites de homopolímero e interpola entre eles. Uma solução de poli(etileno-co-propileno) em $n$-pentano se separa em uma fase rica em polímero cuja composição fica entre as das soluções de polietileno e de polipropileno na mesma temperatura e pressão, com o parâmetro interno etileno–propileno distribuído e os parâmetros homopolímero–solvente.

##### Faixa de validade e limitações

O modelo de polímeros é preciso para sistemas polímero–solvente sem associação e com interações fracas, em que um único parâmetro de interação binária pequeno $k_{ij}$ descreve a mistura, e para o equilíbrio líquido–vapor desses sistemas. Algumas limitações devem ser lembradas. Os sistemas aquosos com ligações de hidrogênio fortes são reproduzidos apenas de forma semiquantitativa. A associação cruzada está incluída e dá o sinal correto do desvio da idealidade, mas a regra de combinação por média aritmética define a energia de associação cruzada como a média das duas energias de autoassociação, que é mais fraca que a autoassociação da água; por isso, o ramo líquido–vapor rico em água do poli(etilenoglicol) em água medido por Herskowitz e Gottlieb  ainda precisa de um $k_{ij}$ ajustado para uma concordância quantitativa, o comportamento líquido–líquido experimental em laço fechado não é reproduzido, e o equilíbrio líquido–vapor água–álcool precisa dos pequenos $k_{ij}$ distribuídos para os álcoois comuns. Os oligômeros exigem $\sigma$ e $\varepsilon/k$ específicos por massa molar em vez dos valores assintóticos distribuídos. Um polímero polidisperso é definido como vários pseudocomponentes, que a ferramenta Caracterização de Polímeros (*Polymer Characterization*) gera a partir de uma distribuição Schulz-Zimm ou log-normal, e o tratamento de copolímeros se limita a duas unidades de repetição.

#### Líquidos iônicos (PC-SAFT) {#sec:ionic_liquids}

##### Visão geral {#visão-geral-84}

O pacote de propriedades Líquidos Iônicos (PC-SAFT) (*Ionic Liquids (PC-SAFT)*, DWSIM Patreon) descreve líquidos iônicos usados como solventes físicos para $\ce{CO2}$, $\ce{H2S}$, $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$ e água: a remoção de $\ce{CO2}$ do gás natural, do gás de síntese ou do biogás, em que o gás se dissolve no líquido sem reagir e é liberado novamente pela redução da pressão ou por aquecimento moderado . Ele é o pacote PC-SAFT da Seção [PC-SAFT para polímeros](#sec:pcsaft_polymers) com duas tabelas de parâmetros próprias e uma regra de viscosidade para fases que contêm um líquido iônico. A equação de estado, o flash e as propriedades calóricas são os do pacote PC-SAFT.

Cada líquido iônico é um único componente neutro, o par iônico, com dois sítios de associação (esquema 2B: um doador e um aceptor). O pacote traz 29 líquidos iônicos:

- tetrafluoroboratos de imidazólio \[emim\], \[bmim\], \[hmim\] e \[omim\]\[BF$_4$\];

- hexafluorofosfatos \[bmim\], \[hmim\] e \[omim\]\[PF$_6$\];

- bis(trifluorometilsulfonil)imidas \[emim\], \[bmim\], \[hmim\], \[omim\] e \[dmim\]\[Tf$_2$N\], \[bmpyrr\]\[Tf$_2$N\], \[N4111\]\[Tf$_2$N\] e \[P66614\]\[Tf$_2$N\];

- trifluorometanossulfonatos \[emim\], \[bmim\] e \[hmim\]\[OTf\];

- acetatos \[emim\] e \[bmim\]\[Ac\];

- dicianamidas, tiocianatos e tricianometanetos de \[emim\] e de \[bmim\] (\[DCA\], \[SCN\], \[TCM\]);

- , \[bmim\]\[MeSO$_4$\] e \[P66614\]\[Cl\].

Os componentes são instalados com o pacote (um arquivo de componente para cada um, na pasta `addcomps`) e aparecem na lista de componentes como qualquer outro. O pacote também fornece parâmetros PC-SAFT para o $\ce{H2}$, que faltam na tabela geral do PC-SAFT.

Os acetatos absorvem $\ce{CO2}$ e $\ce{H2S}$ quimicamente, e o pacote não representa essa reação: os seus pares com $\ce{CO2}$ e $\ce{H2S}$ não têm parâmetro ajustado, e as solubilidades previstas desses dois gases nos acetatos ficam muito abaixo das medidas. Os acetatos podem ser usados com os outros solutos.

##### Parâmetros de componentes puros

O número de segmentos $m$, o diâmetro do segmento $\sigma$ e a energia de dispersão $\varepsilon/k$ de cada líquido iônico foram ajustados às densidades do líquido do banco de dados NIST ILThermo  em função da temperatura e da pressão (até 400 pontos por líquido iônico, 250–480 K e até 300 MPa) e, com um peso pequeno, às entalpias de vaporização. A energia e o volume de associação são os mesmos para todos os líquidos iônicos, $\varepsilon^{AB}/k = 3134$ K e $\kappa^{AB} = 0.026$, que são as medianas dos parâmetros ajustados por Bülow et al. a doze líquidos iônicos \[C$_2$mim\] .

Para as famílias de imidazólio (\[BF$_4$\], \[PF$_6$\], \[Tf$_2$N\], \[OTf\], \[Ac\], \[DCA\], \[SCN\], \[TCM\]), o ajuste é conjunto: $m$, $m\sigma^3$ e $m\varepsilon/k$ são lineares na massa molar, com as inclinações por grupo $\ce{CH2}$ dos $n$-alcanos de Gross e Sadowski , e apenas os três interceptos de cada família são regredidos. Assim, os parâmetros variam suavemente ao longo de uma série homóloga. Os outros líquidos iônicos foram ajustados um a um; \[emim\]\[EtSO$_4$\] e \[bmim\]\[MeSO$_4$\] foram mantidos em $\varepsilon/k \le 400$ K, porque uma energia de dispersão maior dá à equação de estado uma segunda raiz espúria de líquido denso. A Tabela (tab.) lista os parâmetros e os desvios de densidade.

O hidrogênio é um único segmento ($m = 1$) com $\sigma = 2.8183$ Å e $\varepsilon/k = 20.168$ K, ajustados às densidades do hidrogênio normal do NIST Chemistry WebBook (equação de estado de Leachman et al. ), 250–450 K e 1–30 MPa.

###### Arquivos de componentes

As correlações de temperatura dos arquivos de componentes (densidade do líquido, viscosidade na forma de Vogel-Fulcher-Tammann, capacidade calorífica, condutividade térmica e tensão superficial) foram ajustadas aos dados do ILThermo a 0.1 MPa. Neste pacote, a densidade do líquido vem da equação de estado; a correlação de densidade serve a outros pacotes de propriedades. As constantes críticas, o fator acêntrico, o ponto de ebulição normal e a pressão de vapor dos arquivos são os do fluido modelo do PC-SAFT: os líquidos iônicos se decompõem muito antes de ferver, e esses valores servem apenas para as estimativas iniciais do flash. A pressão de vapor do modelo é maior que a medida (em cerca de duas ordens de grandeza para o \[emim\]\[Tf$_2$N\] a 400 K ) e ainda assim desprezível em um processo: o solvente não sai com os gases. A capacidade calorífica de gás ideal é a capacidade calorífica do líquido medida menos a capacidade calorífica residual do PC-SAFT, de modo que o pacote reproduz a capacidade calorífica do líquido (Tabela (tab.)).

###### Viscosidade do líquido

Uma fase líquida que contém um líquido iônico usa uma mistura logarítmica das viscosidades dos componentes ponderada pela fração mássica. Uma mistura por fração molar deixaria que alguns por cento de gás dissolvido, leve e abundante em base molar, reduzissem a viscosidade do solvente muito mais do que o medido. As fases sem líquido iônico usam a regra do pacote PC-SAFT.

##### Parâmetros de interação binária

O parâmetro de interação binária pode depender da temperatura,


<a id="eq:il_kij"></a>

\[
k_{ij}(T) = k_{ij} + k_{ij,T}\,(T - 298.15~\mathrm{K})\tag{56}
\]


e foi ajustado, para cada par de um líquido iônico com $\ce{CO2}$, $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$, $\ce{H2S}$ e água, às solubilidades de gases do ILThermo (fração molar no líquido em $T$ e $P$), às constantes de Henry e aos dados líquido-vapor da água. A inclinação $k_{ij,T}$ foi ajustada quando um par tinha dados em pelo menos 30 K e 15 pontos; caso contrário, $k_{ij}$ é constante. Cerca de um quarto dos conjuntos de dados de cada par (um ponto em quatro para um par com um único conjunto) foi reservado fora do ajuste e usado apenas para verificá-lo. Os conjuntos que discordavam do restante por mais de um fator de 1.6 após um primeiro ajuste foram deixados de fora; para o $\ce{H2}$, apenas pressões de 10 bar ou mais foram usadas, porque as constantes de Henry em baixa pressão de diferentes laboratórios diferem por um fator de dois. A água se associa com o líquido iônico pela regra de associação cruzada doador-aceptor do pacote PC-SAFT .

Um par de $\ce{CH4}$, $\ce{N2}$, $\ce{H2}$ ou $\ce{H2S}$ sem dados usa a mediana dos pares ajustados do mesmo gás (o parâmetro genérico). Os pares de $\ce{CO2}$ e de água sem dados ficam com $k_{ij} = 0$. A Tabela (tab.) resume os pares; o parâmetro de cada par, com os seus desvios, está na pasta de ajuste do código-fonte do pacote.

##### Validação

As Tabelas (tab.) a [29](#tab:il_co2_heat) comparam o pacote com dados experimentais. Elas foram geradas pelo script `validate.py` na pasta de ajuste do código-fonte do pacote (`Fitting`), que chama o pacote distribuído em cada ponto de dados. A mesma pasta contém os arquivos de dados (conjuntos do NIST ILThermo com a sua citação, o DOI e o uso de cada linha), os scripts de ajuste, que reproduzem os parâmetros distribuídos, e os resultados ponto a ponto.

###### Líquidos puros

No conjunto dos líquidos iônicos, a densidade do líquido fica dentro de 0.47 % dos dados aos quais os parâmetros foram ajustados e dentro de 0.52 % dos dados reservados; o desvio mediano é de 4.3 % para a viscosidade, 1.1 % para a capacidade calorífica, 1.7 % para a condutividade térmica e 1.5 % para a tensão superficial. Os maiores desvios de viscosidade, do \[P66614\]\[Cl\] (21 %) e dos acetatos, acompanham a dispersão entre laboratórios e o teor de água das amostras. Um conjunto de capacidade calorífica do \[bmim\]\[MeSO$_4$\] fica cerca de 45 % abaixo dos outros, e a correlação desse componente o segue em parte (desvio de 10.7 %).

###### Gases e água

O desvio mediano da solubilidade do $\ce{CO2}$ é de 9.5 % nos dados ajustados e de 16 % nos dados reservados; parte da diferença é a discordância entre laboratórios. $\ce{H2S}$ e $\ce{H2}$ são reproduzidos com diferença de alguns por cento, e $\ce{CH4}$ e $\ce{N2}$ com diferença de cerca de 6 a 14 %. Para a água, o desvio mediano da pressão parcial é de 9.0 % nos dados ajustados e de 12.9 % nos reservados. O desvio agregado da água nos dados reservados (47.6 %) vem de três conjuntos que discordam dos ajustados (\[bmim\]\[BF$_4$\] até 448 K, \[emim\]\[Ac\] e \[emim\]\[EtSO$_4$\]).

O calor de absorção do $\ce{CO2}$ resulta da dependência da constante de Henry do pacote com a temperatura (Tabela [29](#tab:il_co2_heat)) e concorda com os dados com diferença de 1 a 2 kJ/mol para a maioria dos líquidos iônicos. O \[omim\]\[Tf$_2$N\] é a exceção: o seu $k_{ij,T}$ foi ajustado apenas à solubilidade e dá uma dependência da temperatura fraca demais.



<a id="tab:il_co2_heat"></a>



| Líquido iônico         | Pacote | Dados: conjuntos |  Dados: faixa | Dados: mediana |
|:-----------------------|-------:|-----------------:|--------------:|---------------:|
| \[emim\]\[BF$_4$\]   |  -11.2 |                1 |         -13.3 |          -13.3 |
| \[bmim\]\[BF$_4$\]   |  -14.5 |                4 |  -14.9 a -9.7 |          -14.1 |
| \[omim\]\[BF$_4$\]   |  -10.2 |                2 | -13.8 a -10.9 |          -12.4 |
| \[bmim\]\[PF$_6$\]   |  -13.9 |                6 | -15.5 a -13.3 |          -14.2 |
| \[emim\]\[Tf$_2$N\]  |  -13.9 |                5 | -16.7 a -13.1 |          -14.1 |
| \[bmim\]\[Tf$_2$N\]  |  -13.0 |                4 | -14.5 a -11.3 |          -12.5 |
| \[hmim\]\[Tf$_2$N\]  |  -12.2 |                1 |         -12.0 |          -12.0 |
| \[omim\]\[Tf$_2$N\]  |   -5.5 |                1 |         -12.0 |          -12.0 |
| \[emim\]\[EtSO$_4$\] |  -13.6 |                1 |         -13.0 |          -13.0 |

Tabela 29: Calor de absorção de CO$_2$ (kJ/mol) a partir da dependência da constante de Henry com a temperatura: o pacote (293.15-323.15 K) comparado com os conjuntos de constantes de Henry do NIST ILThermo do mesmo líquido iônico (faixa entre os conjuntos).



##### Escopo e limitações

- Apenas absorção física. A absorção química de $\ce{CO2}$ e de $\ce{H2S}$ pelos acetatos e por outros ânions básicos não é representada.

- Abaixo da temperatura crítica do $\ce{CO2}$ e acima da sua pressão de vapor, a fase rica em $\ce{CO2}$ é um líquido denso, e o flash líquido-vapor a informa como o vapor; a composição da fase rica em líquido iônico não é afetada. Acima de cerca de 190 bar, o modelo pode dar uma única fase, na sua própria região crítica de mistura.

- O equilíbrio líquido-líquido da água com os líquidos iônicos hidrofóbicos não é ajustado. Perto de uma fração molar de água de 0.4 em alta temperatura, o modelo pode prever duas fases líquidas onde os dados mostram uma.

- Os parâmetros genéricos dos pares sem dados são estimativas. Um par de $\ce{CO2}$ ou de água sem dados tem $k_{ij} = 0$.

- A energia e o volume de associação são genéricos, de modo que os resultados para a água dependem do $k_{ij}$ ajustado; fora da faixa dos dados da água, os desvios aumentam.

- Os líquidos iônicos se decompõem bem acima das temperaturas de um processo de absorção física, mas a sua estabilidade de longo prazo fica 100 a 150 K abaixo do início da decomposição medido por termogravimetria . Mantenha a regeneração abaixo de cerca de 150 °C.

##### Adição de um líquido iônico

Um líquido iônico que o pacote não traz pode ser adicionado a uma simulação. Os seus parâmetros são informados no editor do pacote e salvos com o fluxograma; as tabelas de parâmetros do próprio pacote não são editadas.

1.  **Crie o arquivo do componente.** O início mais simples é uma cópia de um dos arquivos de componentes do pacote (pasta `addcomps` da instalação do DWSIM, arquivos `IL_*.json`). Mude o nome e dê ao componente um número CAS próprio: o pacote encontra cada parâmetro pelo número CAS, por isso o número não pode repetir um que já esteja em uso. Mantenha a etiqueta `Ionic liquid`, que dá às fases líquidas a regra de viscosidade por fração mássica. Informe a massa molar e, onde houver dados, as correlações (densidade do líquido, viscosidade, capacidade calorífica, condutividade térmica, tensão superficial, capacidade calorífica de gás ideal). O Criador de Compostos (*Compound Creator*) da interface Clássica também pode exportar um novo componente para um arquivo desse tipo. Os campos PC-SAFT do arquivo do componente não são lidos pelo pacote.

2.  **Leve-o para a simulação.** Nas Configurações da Simulação (*Simulation Settings*), use a opção de importar um componente de um arquivo JSON (interfaces Clássica e multiplataforma). Como alternativa, coloque o arquivo na pasta `addcomps` da instalação, ou (interface Clássica) adicione-o à lista de arquivos de componentes nas Opções Gerais (*General Options*), e reinicie o DWSIM; o componente então aparece na lista de componentes.

3.  **Informe os parâmetros PC-SAFT.** Abra o editor do pacote Líquidos Iônicos (PC-SAFT) (*Ionic Liquids (PC-SAFT)*). O novo componente tem uma linha própria com zeros. Informe $m$, $\sigma$ (Å) e $\varepsilon/k$ (K), e o volume e a energia de associação; os valores dos líquidos iônicos distribuídos, $\kappa^{AB} = 0.026$ e $\varepsilon^{AB}/k = 3134$ K, são uma escolha consistente. Se um componente ficar com parâmetros zerados, o cálculo para com uma mensagem sobre parâmetros PC-SAFT ausentes.

4.  **Informe os parâmetros binários.** No mesmo editor, informe $k_{ij}$ para cada par do novo líquido iônico com os outros componentes, e $k_{ij,T}$ (1/K) quando o parâmetro depende da temperatura (Eq. [56](#eq:il_kij)). Os pares deixados em branco têm $k_{ij} = 0$. Sem dados, os parâmetros genéricos do pacote são um bom ponto de partida: $k_{ij} = -0.0615$ e $k_{ij,T} = 8.90\times10^{-4}$ K$^{-1}$ com $\ce{CH4}$, $-0.0275$ e 0 com $\ce{N2}$, $-0.380$ e $1.21\times10^{-3}$ K$^{-1}$ com $\ce{H2}$, $-0.0151$ e $5.67\times10^{-5}$ K$^{-1}$ com $\ce{H2S}$. Para o $\ce{CO2}$ e a água, os valores ajustados variam demais de um líquido iônico para outro para que haja um valor genérico; use os do líquido iônico distribuído mais próximo.

5.  **Salve o fluxograma.** Os parâmetros ficam no arquivo da simulação. Para reutilizá-los, mantenha um fluxograma modelo com o componente e os seus parâmetros.

O ajuste de $m$, $\sigma$ e $\varepsilon/k$ às densidades do líquido em função da temperatura e da pressão, como para os componentes distribuídos, dá os melhores resultados; os scripts de ajuste da pasta `Fitting` do código-fonte do pacote podem ser usados para isso. Com a associação fixada nos valores acima, os três parâmetros de um líquido iônico de uma família distribuída também podem ser interpolados a partir dos membros da família na Tabela (tab.), que variam linearmente com a massa molar.

#### Asfaltenos (PC-SAFT) {#sec:asphaltenes_pcsaft}

##### Visão geral {#visão-geral-85}

O pacote de propriedades Asfaltenos (PC-SAFT) (*Asphaltenes (PC-SAFT)*, DWSIM Patreon) prevê quando e quanto asfalteno sai de um petróleo como uma fase separada quando a sua pressão, temperatura ou composição mudam: a depleção de um óleo vivo acima do seu ponto de bolha, a injeção de $\ce{CO2}$, $\ce{N2}$ ou de um gás de hidrocarbonetos, e a diluição de um óleo morto com um solvente parafínico. Ele segue a abordagem de Chapman e colaboradores . O óleo é descrito com a equação de estado PC-SAFT da Seção [PC-SAFT para polímeros](#sec:pcsaft_polymers) sem o termo de associação. O asfalteno é um único pseudocomponente de moléculas pré-agregadas, com 1700 g/mol por padrão, e a sua precipitação é uma separação líquido–líquido do óleo no óleo remanescente e em uma fase densa rica em asfalteno. Nessa descrição, a precipitação é reversível: a fase rica em asfalteno se forma abaixo da pressão de onset superior, cresce até o ponto de bolha e se dissolve novamente à medida que o gás sai do óleo, até a pressão de onset inferior.

O pacote é o pacote PC-SAFT com três acréscimos: uma caracterização do óleo a partir da sua análise SARA, uma tabela de parâmetros de interação binária para os pseudocomponentes, e um flash que acrescenta a fase rica em asfalteno ao resultado do flash do PC-SAFT. A fase rica em asfalteno é informada na fase sólida da corrente, de modo que a quantidade precipitada aparece como a vazão de sólidos da corrente, e um filtro ou um separador de sólidos pode retirá-la do fluxograma.

##### Caracterização do óleo

O fluido vivo é definido pelos seus gases leves (componentes do banco de dados como $\ce{N2}$, $\ce{CO2}$, $\ce{H2S}$, metano, etano e propano), por um agrupamento opcional do gás pesado C$_4$–C$_6$ com a sua massa molar, e pelo óleo de tanque com a sua massa molar $M_{\mathrm{oil}}$, a sua densidade a 15 °C e a sua análise SARA (saturados, aromáticos, resinas e asfaltenos, em percentual mássico). Um gás de separador e um óleo de tanque também podem ser recombinados em uma razão gás–óleo. O óleo de tanque se torna três pseudocomponentes, segundo Panuganti et al. : saturados (S), aromáticos + resinas (AR) e asfaltenos (A).

###### Massas molares

O asfalteno usa a massa molar $M_A$ definida pelo usuário (1700 g/mol por padrão). As massas molares dos saturados e dos aromáticos + resinas resultam da massa molar do óleo e de uma razão definida $r = M_{AR}/M_S$ (1.4 por padrão):


<a id="eq:asph_mw"></a>

\[
\frac{1}{M_{\mathrm{oil}}} = \frac{w_S}{M_S} + \frac{w_{AR}}{r\,M_S} + \frac{w_A}{M_A}\tag{57}
\]


em que $w$ são as frações mássicas da análise SARA.

###### Parâmetros PC-SAFT

Os saturados e o gás pesado usam as correlações dos $n$-alcanos, com $M$ em g/mol, $\sigma$ em Å e $\varepsilon/k$ em K:


<a id="eq:asph_sat"></a>

\[
m = 0.0257\,M + 0.8444, \qquad
  \sigma = 4.047 - 4.8013\,\frac{\ln M}{M}, \qquad
  \ln\frac{\varepsilon}{k} = 5.5769 - \frac{9.523}{M}\tag{58}
\]


Os aromáticos + resinas e o asfalteno combinam uma correlação de derivados de benzeno (BD) e uma de aromáticos polinucleares (PNA) por meio de uma aromaticidade $\gamma$, com cada parâmetro dado por $(1-\gamma)\,\theta_{BD} + \gamma\,\theta_{PNA}$:


<a id="eq:asph_bd"></a><a id="eq:asph_pna"></a>

\[
\begin{align}
  m_{BD} &= 0.0223\,M + 0.751, & \sigma_{BD} &= 4.1377 - \frac{38.1483}{M}, &
  (\varepsilon/k)_{BD} &= 0.00436\,M + 283.93 \tag{59}\\
  m_{PNA} &= 0.0101\,M + 1.7296, & \sigma_{PNA} &= 4.6169 - \frac{93.98}{M}, &
  (\varepsilon/k)_{PNA} &= 508 - \frac{234100}{M^{1.5}} \tag{60}
\end{align}
\]


A aromaticidade dos aromáticos + resinas é ajustada, por bisseção entre 0 e 1, até que os três pseudocomponentes deem a densidade medida do óleo de tanque a 15 °C e 1 atm; sem uma densidade medida, ela assume o valor informado (0.35 por padrão). A aromaticidade do asfalteno (0.5 por padrão) é o parâmetro que posiciona as pressões de onset, e ela deve ser ajustada a um onset medido (Seção [Ferramentas](#sec:asph_tools)). Os valores de $m$, $\sigma$ e $\varepsilon/k$ do asfalteno também podem ser informados diretamente.

###### Outras constantes

Para as outras propriedades do pacote, os pseudocomponentes precisam de constantes críticas, de um ponto de ebulição normal e de uma capacidade calorífica de gás ideal. Esses valores vêm das correlações de petróleo do Criador de Compostos (*Compound Creator*) (constantes críticas de Riazi–Daubert, fator acêntrico de Lee–Kesler), com uma densidade relativa calculada a partir da densidade PC-SAFT de cada pseudocomponente. O ponto de ebulição inverte a correlação de massa molar de Riazi–Daubert e é limitado a 1100 K para o asfalteno, que fica muito fora da faixa dessa correlação. Os parâmetros PC-SAFT e a classe SARA são armazenados no próprio componente, de modo que um fluxograma salvo os mantém.

##### Parâmetros de interação binária

Os $k_{ij}$ padrão são os de Panuganti et al. , conforme tabelados por Arya , Tabela [30](#tab:asph_kij). O pacote procura um par primeiro pelos números CAS dos dois componentes e depois pela classe SARA de cada pseudocomponente, de modo que eles se aplicam a qualquer óleo caracterizado com o pacote. Os componentes do banco de dados dos butanos aos hexanos usam a linha do gás pesado contra os pseudocomponentes; o $n$-heptano, usado como precipitante de titulação, tem pares próprios com o asfalteno e com os aromáticos + resinas e segue os saturados nos demais casos. Os pares gás–gás da tabela substituem os do pacote PC-SAFT, para que o lado do gás seja aquele com que o método foi desenvolvido. Qualquer par pode ser alterado no editor do pacote.



<a id="tab:asph_kij"></a>



|                      | Gás pesado | Saturados | Aromáticos + resinas | Asfaltenos |
|:---------------------|-----------:|----------:|---------------------:|-----------:|
| $\ce{N2}$          |      0.075 |      0.14 |                0.158 |       0.16 |
| $\ce{CO2}$         |       0.12 |      0.13 |                 0.10 |      0.191 |
| $\ce{H2S}$         |       0.07 |      0.09 |                0.015 |      0.015 |
| Metano               |       0.03 |      0.03 |                0.029 |       0.07 |
| Etano                |       0.02 |     0.012 |                0.025 |       0.06 |
| Propano              |      0.015 |      0.01 |                 0.01 |       0.01 |
| Gás pesado           |            |     0.005 |                0.012 |       0.01 |
| Saturados            |            |           |                0.007 | $-0.004$ |
| Aromáticos + resinas |            |           |                      |          0 |
| $n$-Heptano        |            |           |                 0.01 |       0.01 |

Tabela 30: Parâmetros de interação binária padrão $k_{ij}$ do pacote Asfaltenos (PC-SAFT) .



##### Cálculos de flash

Cada flash é executado em três etapas.

1.  O flash PC-SAFT do pacote calcula as fases vapor e líquida (e um líquido rico em água, quando houver). O óleo é o líquido que contém a maior parte do asfalteno.

2.  Um teste de estabilidade  no óleo decide se uma fase rica em asfalteno se forma. O teste parte de duas fases de teste ricas em asfalteno (frações molares de asfalteno de 0.3 e 0.05) e minimiza a distância do plano tangente modificada


<a id="eq:asph_tm"></a>

\[
tm^{*}(\mathbf{W}) = 1 + \sum_i W_i \left( \ln W_i + \ln\hat\varphi_i(\mathbf{W}) - d_i - 1 \right),
              \qquad d_i = \ln x_i + \ln\hat\varphi_i(\mathbf{x})\tag{61}
\]


    por substituição sucessiva, acelerada a cada cinco passos pelo método do autovalor dominante geral . O óleo é instável quando $tm^{*} < -10^{-6}$ em uma fase de teste mais rica em asfalteno que o óleo (mais que o dobro da sua fração molar de asfalteno); uma fase de teste que volta para perto da composição do óleo é descartada, de modo que o ruído da solução de densidade nunca divida um óleo estável.

3.  Um óleo instável é dividido no óleo e na fase rica em asfalteno por substituição sucessiva sobre uma equação de Rachford–Rice líquido–líquido, concluída pelo método de Newton sobre os números de mols da fase rica em asfalteno. Abaixo do ponto de bolha, o vapor, o óleo e a fase rica em asfalteno são resolvidos juntos, com uma equação de Rachford–Rice de duas incógnitas e depois o método de Newton, porque retirar o asfalteno do óleo altera a fração de vapor e vice-versa. Quando há um líquido rico em água, o precipitado é retirado do óleo e o restante do fluido passa por um novo flash.

Os flashes pressão–entalpia e pressão–entropia iteram sobre a temperatura com este flash pressão–temperatura, partindo do resultado do flash PC-SAFT; os flashes com volume especificado adicionam a fase rica em asfalteno na temperatura e na pressão que encontram.

###### Propriedades da fase rica em asfalteno

A fase rica em asfalteno é um líquido do modelo. Sua massa específica vem da equação de estado, e sua entalpia e sua entropia são as de um líquido de mesma composição, sem calor de fusão. Para o fluido A da Tabela [31](#tab:asph_envelope), ela contém cerca de 52 wt% de asfalteno, e o restante é principalmente aromáticos + resinas.

##### Ferramentas {#sec:asph_tools}

Três utilitários do menu Utilitários (*Utilities*), nas interfaces clássica e multiplataforma, trabalham com o pacote:

- **Caracterização de Asfaltenos (*Asphaltene Characterization*):** recebe os dados de entrada da caracterização do óleo descrita acima, mostra os pseudocomponentes e seus parâmetros e adiciona ao fluxograma os componentes, o pacote (quando o fluxograma não tem um) e uma corrente com o fluido vivo. Os dados de entrada podem ser salvos em um arquivo de caso (`.dwasph`) e carregados em outro fluxograma.

- **Envelope de Asfaltenos (*Asphaltene Envelope*):** para uma corrente que usa o pacote, a linha de pontos de bolha e as pressões de início de precipitação (onset) superior e inferior em função da temperatura, opcionalmente para várias frações de um gás injetado tirado de outra corrente; a quantidade precipitada ao longo de uma isoterma; e o início de precipitação em uma titulação do óleo morto com um precipitante ($n$-heptano, $n$-pentano), em mL de precipitante por grama de óleo. Os dois inícios são procurados a partir do ponto de bolha, o superior para cima (até 1500 bar) com o teste de estabilidade e o inferior para baixo com o flash, em passos até que o óleo volte a ser estável, e depois são refinados por bissecção.

- **Ajuste de Asfaltenos (*Asphaltene Tuning*):** ajusta a aromaticidade do asfalteno ou a sua energia de dispersão $\varepsilon/k$ a pressões de início medidas (superior ou inferior, em uma ou mais temperaturas, com ou sem gás injetado). Um ponto é ajustado por bissecção a partir de um intervalo em torno do valor atual; vários pontos, por uma busca da seção áurea sobre a soma dos quadrados dos desvios. Se um início superior medido fica abaixo do ponto de bolha do modelo, ele não pode ser alcançado; a ferramenta o ajusta no ponto de bolha e informa isso, porque geralmente indica uma composição de gás ou uma caracterização que não reproduz a pressão de saturação do fluido. O valor ajustado pode ser gravado no componente asfalteno e no pacote.

As configurações do último estudo de envelope e os inícios do último ajuste são salvos com o fluxograma, no pacote, e voltam quando as ferramentas são abertas novamente. Os pontos do envelope, as pressões da isoterma e a titulação são calculados em paralelo.

Os mesmos cálculos estão disponíveis a partir de scripts (`WithAsphalteneOil`, `AsphalteneEnvelope` e `TuneAsphaltene` do fluxograma da FluentAPI). O relatório de garantia de escoamento da Rede de Tubulações (*Pipe Network*) calcula a quantidade precipitada ao longo de uma tubulação cujo fluido usa o pacote, no lugar da triagem de de Boer. O fluxograma de exemplo *Asphaltene Precipitation in a Choke* leva o fluido A de 300 a 200 bar a 400 K, onde 28 % do seu asfalteno precipita, e depois a 170 bar, abaixo do início inferior, onde ele se dissolve novamente.

##### Validação

O pacote foi verificado contra uma implementação independente do mesmo modelo sobre a equação de estado PC-SAFT do ThermoPack , para o fluido A de Jamaluddin , com os parâmetros de Panuganti et al. conforme apresentados por Arya . Os scripts e os dados de referência estão na pasta de ajuste do código-fonte do pacote (`Fitting`). A Tabela [31](#tab:asph_envelope) compara o envelope, e a Tabela [32](#tab:asph_amount), a quantidade precipitada ao longo da isoterma de 400 K. As duas implementações concordam dentro de 0.05 % para as pressões e dentro de 0.01 ponto percentual para as quantidades. Com 10 mol% de $\ce{N2}$ injetado, o início superior a 419 K é 431.3 bar nas duas. Quando o $\varepsilon/k$ do asfalteno é ajustado ao início medido a 361 K (373 bar) com a ferramenta de ajuste, o resultado é 413.4 K, contra os 413.2 K publicados por Panuganti et al. para o mesmo fluido. A titulação do óleo morto com $n$-heptano a 25 °C dá um início em 0.61 mL/g; não há valor medido para este óleo.



<a id="tab:asph_envelope"></a>



<table>
<caption>Tabela 31: Fluido A: pressões de início inferior (LOP), de ponto de bolha (<span class="math inline">\(P_b\)</span>) e de início superior (UOP) em bar, referência ThermoPack e DWSIM, com os inícios superiores medidos <span class="citation" data-cites="Jamaluddin2002Asph"></span>.</caption>
<thead>
<tr>
<th style="text-align: right;"></th>
<th colspan="2" style="text-align: center;">LOP</th>
<th colspan="2" style="text-align: center;"><span class="math inline">\(P_b\)</span></th>
<th colspan="3" style="text-align: center;">UOP</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: right;"><span>2-3</span>(lr)<span>4-5</span>(lr)<span>6-8</span> <span class="math inline">\(T\)</span> (K)</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">ThermoPack</td>
<td style="text-align: right;">DWSIM</td>
<td style="text-align: right;">medido</td>
</tr>
<tr>
<td style="text-align: right;">383</td>
<td style="text-align: right;">159.8</td>
<td style="text-align: right;">159.8</td>
<td style="text-align: right;">189.5</td>
<td style="text-align: right;">189.5</td>
<td style="text-align: right;">274.3</td>
<td style="text-align: right;">274.2</td>
<td style="text-align: right;">280</td>
</tr>
<tr>
<td style="text-align: right;">400</td>
<td style="text-align: right;">175.9</td>
<td style="text-align: right;">175.9</td>
<td style="text-align: right;">197.6</td>
<td style="text-align: right;">197.6</td>
<td style="text-align: right;">248.8</td>
<td style="text-align: right;">248.8</td>
<td style="text-align: right;">251</td>
</tr>
</tbody>
</table>





<a id="tab:asph_amount"></a>



| $P$ (bar) | ThermoPack |  DWSIM |
|------------:|-----------:|-------:|
|         300 |          0 |      0 |
|         240 |      5.572 |  5.573 |
|         220 |     17.506 | 17.506 |
|         200 |     28.495 | 28.495 |
|         190 |     21.358 | 21.357 |
|         180 |      6.844 |  6.844 |
|         170 |          0 |      0 |

Tabela 32: Fluido A a 400 K: asfalteno precipitado, em percentual do asfalteno da alimentação.



Em relação às medições, os parâmetros publicados reproduzem os inícios superiores de 361 a 400 K dentro de 2 % (366.1, 274.3 e 248.8 bar contra 373, 280 e 251 bar) e ficam 8 % abaixo a 422 K (240.2 contra 262 bar). O ponto de bolha a 397 K fica 6 % abaixo dos 209.9 bar medidos nas duas implementações; ele depende dos $k_{ij}$ do gás no método, que foram ajustados aos inícios. Os inícios superiores com 5 a 20 mol% de $\ce{N2}$ ficam de 13 a 19 % abaixo. Esses desvios pertencem à caracterização. O uso esperado do pacote é um ajuste do asfalteno a um início medido e, quando o ponto de bolha é conhecido, uma verificação dos parâmetros do gás com ele.

###### Injeção de gás

O fluido 1 de Arya , um óleo leve estudado por AlHammadi et al. , foi medido com 0 a 30 mol% de um gás de hidrocarbonetos injetado (72 mol% de metano, 4 mol% de $\ce{CO2}$). Os parâmetros de Arya para este óleo foram ajustados aos inícios com 5 mol% de gás, de modo que os outros níveis são previsões. O DWSIM e o ThermoPack concordam dentro de 0.03 % nos dez pontos de bolha e nos oito inícios da Tabela [33](#tab:asph_fluid1), e os dois não encontram um início a 0 mol% e 347 ou 394 K, onde o óleo no seu ponto de bolha é estável. Esses dois inícios medidos ficam abaixo do ponto de bolha do modelo. As previsões com mais gás ficam altas a 347 K e próximas dos dados a 394 K.



<a id="tab:asph_fluid1"></a>



<table>
<caption>Tabela 33: Fluido 1 com gás injetado: pressões de início superior em bar, medidas <span class="citation" data-cites="AlHammadi2015Asph Arya2017Asph"></span> e calculadas (DWSIM, igual ao ThermoPack dentro de 0.03 %), com os parâmetros de Arya e com o óleo caracterizado a partir da sua análise SARA e ajustado aos inícios com 5 mol%.</caption>
<thead>
<tr>
<th style="text-align: right;">Gás (mol%)</th>
<th style="text-align: right;"><span class="math inline">\(T\)</span> (K)</th>
<th style="text-align: right;">medido</th>
<th style="text-align: right;">parâmetros de Arya</th>
<th style="text-align: right;">SARA, ajustado</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: right;">0</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">126</td>
<td style="text-align: right;">nenhum<span class="math inline">\(^a\)</span></td>
<td style="text-align: right;"></td>
</tr>
<tr>
<td style="text-align: right;">0</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">152</td>
<td style="text-align: right;">nenhum<span class="math inline">\(^a\)</span></td>
<td style="text-align: right;"></td>
</tr>
<tr>
<td style="text-align: right;">5</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">193</td>
<td style="text-align: right;">193.2</td>
<td style="text-align: right;">193.9<span class="math inline">\(^b\)</span></td>
</tr>
<tr>
<td style="text-align: right;">5</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">168</td>
<td style="text-align: right;">169.9</td>
<td style="text-align: right;">nenhum<span class="math inline">\(^c\)</span></td>
</tr>
<tr>
<td style="text-align: right;">15</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">296</td>
<td style="text-align: right;">362.2</td>
<td style="text-align: right;">362.5</td>
</tr>
<tr>
<td style="text-align: right;">15</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">257</td>
<td style="text-align: right;">271.4</td>
<td style="text-align: right;">270.6</td>
</tr>
<tr>
<td style="text-align: right;">30</td>
<td style="text-align: right;">347</td>
<td style="text-align: right;">630</td>
<td style="text-align: right;">835.5</td>
<td style="text-align: right;">811.6</td>
</tr>
<tr>
<td style="text-align: right;">30</td>
<td style="text-align: right;">394</td>
<td style="text-align: right;">481</td>
<td style="text-align: right;">471.9</td>
<td style="text-align: right;">472.6</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^a\)</span> o óleo é estável no seu ponto de bolha (132.7 e 147.1 bar).</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^b\)</span> ponto ajustado.</td>
</tr>
<tr>
<td colspan="5" style="text-align: left;"><span class="math inline">\(^c\)</span> o início medido fica abaixo do ponto de bolha desta caracterização (178 bar).</td>
</tr>
</tbody>
</table>



###### Caracterização a partir da análise SARA e ajuste

O uso esperado do pacote parte apenas da análise SARA. Para o fluido A, a caracterização do pacote, com a aromaticidade do asfalteno ajustada ao início a 361 K (aromaticidade 0.64), prevê os inícios a 383, 400 e 422 K em 286.5, 262.6 e 254.9 bar (medidos 280, 251 e 262 bar, dentro de 5 %) e os inícios com 5, 10 e 20 mol% de $\ce{N2}$ a 419 K em 344.2, 446.4 e 703.8 bar (medidos 379, 532 e 804 bar, de 9 a 16 % abaixo, contra 13 a 19 % para os parâmetros publicados). Para o fluido 1, a caracterização a partir da análise SARA (66.26, 25.59, 5.35 e 2.8 wt%, óleo de tanque de 193 g/mol e 823 kg/m$^3$) dá um ponto de bolha de 177.7 bar a 394 K com 5 mol% de gás, acima do início medido de 168 bar; o ajuste sinaliza esse ponto, segue o de 347 K (aromaticidade 0.35), e as previsões com 15 e 30 mol% de gás coincidem com as dos parâmetros de Arya dentro de 3 % (Tabela [33](#tab:asph_fluid1)). Os casos de validação x30 a x34 do conjunto de validação do DWSIM executam todas essas comparações.

##### Escopo e limitações

- Somente equilíbrio termodinâmico. A taxa de agregação, a deposição do precipitado em uma parede e o efeito de inibidores ou dispersantes não são representados. A quantidade informada é a quantidade que pode precipitar no equilíbrio.

- O asfalteno é um único pseudocomponente de massa molar fixa. As pressões de início são bem descritas depois do ajuste; as quantidades precipitadas são menos certas, porque dependem da massa molar do asfalteno e da sua polidispersão.

- O modelo não tem termo de associação. A interação entre resinas e asfaltenos é representada pela energia de dispersão e pelos $k_{ij}$, como no método de Panuganti et al.

- As correlações e os $k_{ij}$ padrão foram desenvolvidos para óleos leves e médios. Para outro óleo, ajuste o asfalteno a um início medido; sem um, as pressões de início são estimativas.

- O precipitado é um líquido do modelo, informado na fase sólida. Sua entalpia não tem calor de fusão, e suas propriedades de transporte são as de um líquido da sua composição.

- Uma titulação com um precipitante diferente do $n$-heptano usa os parâmetros dos saturados para os seus pares; ajuste-os no editor do pacote quando houver dados de titulação.

#### Equação de estado de Patel–Teja {#sec:pt}

##### Visão geral {#visão-geral-86}

A equação de estado de Patel–Teja (PT)  é uma EOS cúbica de três parâmetros que generaliza as formas de Peng–Robinson e de Soave–Redlich–Kwong ao introduzir um parâmetro adicional de translação de volume $c$:


<a id="eq:pt_eos"></a>

\[
P = \frac{RT}{v - b}
    - \frac{a(T)}{v(v+b) + c(v-b)}\tag{62}
\]


Esse grau de liberdade extra melhora substancialmente as previsões de massa específica do líquido para fluidos polares e apolares sem sacrificar a precisão do equilíbrio líquido–vapor .

##### Dependência da temperatura do parâmetro atrativo

O parâmetro atrativo dependente da temperatura é


<a id="eq:pt_alpha"></a>

\[
a(T) = a(T_{\mathrm{c}})\,\alpha(T),
  \qquad
  \alpha(T) = \left[1 + F\!\left(1 - \sqrt{\frac{T}{T_{\mathrm{c}}}}\right)\right]^{2}\tag{63}
\]


em que o parâmetro específico da substância $F$ é correlacionado com o fator acêntrico $\omega$:


<a id="eq:pt_F"></a>

\[
F = 0.452413 + 1.30982\,\omega - 0.295937\,\omega^{2}\tag{64}
\]


##### Restrições críticas

As três constantes $a(T_{\mathrm{c}})$, $b$ e $c$ são obtidas das condições $(\partial P/\partial v)_{T_{\mathrm{c}}} = 0$ e $(\partial^{2} P/\partial v^{2})_{T_{\mathrm{c}}} = 0$, o que resulta em


<a id="eq:pt_abc"></a>

\[
a(T_{\mathrm{c}}) = \Omega_{a}\,\frac{R^{2}T_{\mathrm{c}}^{2}}{P_{\mathrm{c}}},
  \quad
  b = \Omega_{b}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}},
  \quad
  c = \Omega_{c}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}}\tag{65}
\]


Os parâmetros adimensionais $\Omega_{b}$ e $\Omega_{a}$ satisfazem:


<a id="eq:pt_omega"></a>

\[
\Omega_{b}^{3} - (2 - 3\zeta_{\mathrm{c}})\Omega_{b}^{2}
  + 3\zeta_{\mathrm{c}}^{2}\Omega_{b} - \zeta_{\mathrm{c}}^{3} = 0,
  \quad
  \Omega_{c} = 1 - 3\zeta_{\mathrm{c}},
  \quad
  \Omega_{a} = 3\zeta_{\mathrm{c}}^{2} + 3(1-2\zeta_{\mathrm{c}})\Omega_{b}
             + \Omega_{b}^{2} + \Omega_{c}\tag{66}
\]


em que $\zeta_{\mathrm{c}} = P_{\mathrm{c}} v_{\mathrm{c}} / (RT_{\mathrm{c}})$ é o fator de compressibilidade crítico. Se $\zeta_{\mathrm{c}}$ não for conhecido, ele é estimado pela correlação generalizada de Patel–Teja:


\[
\zeta_{\mathrm{c}} = 0.329032 - 0.076799\,\omega + 0.0211947\,\omega^{2}
\]


##### Regras de mistura

Para misturas, são aplicadas as regras de mistura de um fluido de van der Waals:


\[
a = \sum_{i}\sum_{j} x_{i}\,x_{j}\,a_{ij},
  \quad a_{ij} = \sqrt{a_{i}\,a_{j}}\,(1 - k_{ij})
\]




\[
b = \sum_{i} x_{i}\,b_{i},
  \quad
  c = \sum_{i} x_{i}\,c_{i}
\]


em que $k_{ij}$ é o parâmetro de interação binária.

##### Parâmetros

| Símbolo | Descrição | Fonte |
|:---|:---|:---|
| $T_{\mathrm{c}},\,P_{\mathrm{c}}$ | Temperatura e pressão críticas | Banco de dados |
| $\omega$ | Fator acêntrico | Banco de dados |
| $\zeta_{\mathrm{c}}$ | Fator de compressibilidade crítico | Banco de dados ou Eq. (4) |
| $k_{ij}$ | Parâmetro de interação binária | Ajustado ou 0 |

Parâmetros da EOS de Patel–Teja

#### Equação de estado de Schmidt–Wenzel {#sec:sw}

##### Visão geral {#visão-geral-87}

A EOS de Schmidt–Wenzel (SW)  é uma equação cúbica de três parâmetros que incorpora o fator acêntrico $\omega$ diretamente no termo de volume repulsivo/atrativo, o que dá uma forma única de EOS dependente do fator acêntrico:


<a id="eq:sw_eos"></a>

\[
P = \frac{RT}{v - b}
    - \frac{a(T)}{v^{2} + (1 + 3\omega)\,b\,v - 3\omega\,b^{2}}\tag{67}
\]


Quando $\omega = 1/3$, o denominador se reduz a $v(v+2b)$, o que recupera a forma de Peng–Robinson; para $\omega = 0$, ele recupera o denominador de van der Waals .

##### Dependência da temperatura e parâmetros críticos

A função $\alpha$ assume a forma de Soave:


\[
a(T) = a_{c}\,\alpha(T),
  \quad
  \alpha(T) = \left[1 + m\!\left(1 - \sqrt{\frac{T}{T_{\mathrm{c}}}}\right)\right]^{2}
\]


com


\[
m = 0.465 + 1.347\,\omega - 0.528\,\omega^{2}
\]


As constantes críticas são:


\[
a_{c} = \Omega_{a}\,\frac{R^{2}T_{\mathrm{c}}^{2}}{P_{\mathrm{c}}},
  \quad
  b = \Omega_{b}\,\frac{RT_{\mathrm{c}}}{P_{\mathrm{c}}}
\]


em que $\Omega_{a}$ e $\Omega_{b}$ são raízes das condições de criticidade que dependem de $\omega$ .

##### Regras de mistura

As mesmas regras de mistura de um fluido de van der Waals das Eq. [65](#eq:pt_abc)–[66](#eq:pt_omega) são usadas, com $\omega$ avaliado no fator acêntrico médio da mistura $\bar\omega = \sum_{i}x_{i}\omega_{i}$.

#### Equação de estado Cubic-Plus-Association (CPA) {#sec:cpa}

##### Visão geral {#visão-geral-88}

A EOS Cubic-Plus-Association (CPA), proposta por Kontogeorgis et al. , combina uma EOS cúbica padrão com o termo associativo da teoria de perturbação de primeira ordem de Wertheim . Duas variantes estão disponíveis, conforme a cúbica de base:

- **SRK-CPA**: cúbica de Soave–Redlich–Kwong 

- **PR-CPA**: cúbica de Peng–Robinson 

A expressão da pressão é


<a id="eq:cpa_pressure"></a>

\[
P = P_{\mathrm{cubic}}(T,v) + P_{\mathrm{assoc}}(T,v,\mathbf{x})\tag{68}
\]


em que $P_{\mathrm{cubic}}$ é a equação SRK ou PR e $P_{\mathrm{assoc}}$ é a contribuição de associação.

##### Contribuições cúbicas

Para a SRK-CPA:


\[
P_{\mathrm{cubic}}^{\mathrm{SRK}} = \frac{RT}{v-b} - \frac{a(T)}{v(v+b)}
\]


Para a PR-CPA:


\[
P_{\mathrm{cubic}}^{\mathrm{PR}} = \frac{RT}{v-b} - \frac{a(T)}{v(v+b)+b(v-b)}
\]


O parâmetro atrativo dependente da temperatura usa a função $\alpha$ de Soave com os parâmetros específicos da substância $a_{0}$ e $b_{1}$ (que substituem os valores padrão derivados do ponto crítico para componentes associativos) .

##### Contribuição de associação

A energia de Helmholtz residual da associação é :


<a id="eq:cpa_assoc"></a>

\[
\frac{A^{\mathrm{assoc}}}{NkT}
  = \sum_{i} x_{i} \sum_{A_{i}}
    \left[\ln X^{A_{i}} - \frac{X^{A_{i}}}{2} + \frac{1}{2}\right]\tag{69}
\]


em que $X^{A_{i}}$ é a fração de monômeros no sítio de associação $A$ da espécie $i$ (fração de moléculas $i$ *não* ligadas no sítio $A$), obtida ao resolver a equação de ação das massas:


<a id="eq:cpa_XA"></a>

\[
X^{A_{i}} = \frac{1}{1 + \rho\displaystyle\sum_{j}x_{j}
                        \sum_{B_{j}} X^{B_{j}}\,\Delta^{A_{i}B_{j}}}\tag{70}
\]


##### Força de associação

A força de associação entre os sítios $A_{i}$ e $B_{j}$ é


<a id="eq:cpa_delta"></a>

\[
\Delta^{A_{i}B_{j}}
  = g^{\mathrm{hs}}(\bar{\sigma})\,b_{ij}\,\beta^{A_{i}B_{j}}
    \left[\exp\!\left(\frac{\varepsilon^{A_{i}B_{j}}}{kT}\right) - 1\right]\tag{71}
\]


em que $g^{\mathrm{hs}}$ é a função de distribuição radial no contato para esferas rígidas (expressão simplificada de Carnahan–Starling ), $\varepsilon^{AB}$ é a energia de associação e $\beta^{AB}$ é o parâmetro de volume de associação.

##### Esquemas de associação

Os esquemas de associação comuns e os seus tipos de sítio estão listados na Tabela [34](#tab:cpa_schemes).



<a id="tab:cpa_schemes"></a>



| Esquema | Sítios positivos | Sítios negativos |
|:--------|:-----------------|:-----------------|
| 2B      | 1 (doador de H)  | 1 (aceptor de H) |
| 3B      | 1                | 2                |
| 4C      | 2                | 2                |
| 1A      | 1                | 0 (inerte)       |

Tabela 34: Esquemas de associação padrão usados no CPA



##### Parâmetros de componente puro

Cada componente associativo requer cinco parâmetros do CPA: $a_{0}$ (J$\cdot$m$^{3}$/mol$^{2}$), $b$ (m$^{3}$/mol), $b_{1}$ (coeficiente de temperatura de $\alpha$), $\varepsilon^{AB}/k$ (K) e $\beta^{AB}$ (adimensional), ajustados a dados de pressão de saturação e de massa específica do líquido.

#### Teoria Estatística de Fluidos Associativos com Cadeia Perturbada (PC-SAFT) {#sec:pcsaft}

##### Visão geral {#visão-geral-89}

A EOS Perturbed-Chain SAFT (PC-SAFT) de Gross & Sadowski  modela as moléculas como cadeias de segmentos de esferas rígidas com interações dispersivas (de van der Waals) e associativas. A energia de Helmholtz residual total por mol é


<a id="eq:pcsaft_ares"></a>

\[
\tilde{a}^{\mathrm{res}} =
    \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}} + \tilde{a}^{\mathrm{assoc}}\tag{49}
\]


A variante implementada no ThermoPack é a PCP-SAFT , que adiciona uma contribuição polar para moléculas dipolares/quadrupolares: $\tilde{a}^{\mathrm{res}} = \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp}}
+ \tilde{a}^{\mathrm{assoc}} + \tilde{a}^{\mathrm{polar}}$.

##### Termo de cadeia rígida

A contribuição de cadeia rígida é :


\[
\tilde{a}^{\mathrm{hc}} =
    \bar{m}\,\tilde{a}^{\mathrm{hs}} - \sum_{i} x_{i}(m_{i}-1)\ln g_{ii}^{\mathrm{hs}}
\]


em que $\bar{m} = \sum_{i} x_{i}\,m_{i}$ é o número médio de segmentos, $\tilde{a}^{\mathrm{hs}}$ é a energia de Helmholtz de esferas rígidas de Carnahan–Starling e $g_{ii}^{\mathrm{hs}}$ é a função de distribuição radial de esferas rígidas no contato. A fração de empacotamento é definida em termos do diâmetro de segmento dependente da temperatura $d_{i}(T)$:


\[
\eta = \frac{\pi}{6}\,\rho\sum_{i}x_{i}\,m_{i}\,d_{i}^{3}(T),
  \quad
  d_{i}(T) = \sigma_{i}\!\left[1 - 0.12\exp\!\left(-\frac{3\varepsilon_{i}}{kT}\right)\right]
\]


##### Termo de dispersão

A expansão de perturbação de segunda ordem de Barker–Henderson dá :


\[
\tilde{a}^{\mathrm{disp}} =
    -2\pi\rho\,I_{1}(\eta,\bar{m})\,\overline{m^{2}\varepsilon\sigma^{3}}
    - \pi\rho\,\bar{m}\,C_{1}\,I_{2}(\eta,\bar{m})\,\overline{m^{2}\varepsilon^{2}\sigma^{3}}
\]


em que $I_{1}$ e $I_{2}$ são séries de potências em $\eta$ com coeficientes dependentes de $\bar{m}$, $C_{1}$ é um fator de compressibilidade, e as integrais de mistura são:


\[
\overline{m^{2}\varepsilon^{n}\sigma^{3}} =
    \sum_{i}\sum_{j} x_{i}\,x_{j}\,m_{i}\,m_{j}
      \!\left(\frac{\varepsilon_{ij}}{kT}\right)^{\!n} \sigma_{ij}^{3}
\]


com as regras de combinação de Lorentz–Berthelot $\sigma_{ij} = (\sigma_{i}+\sigma_{j})/2$ e $\varepsilon_{ij} = \sqrt{\varepsilon_{i}\varepsilon_{j}}(1-k_{ij})$.

##### Termo de associação

O termo de associação segue as Eq. [69](#eq:cpa_assoc)–[71](#eq:cpa_delta), com a função de distribuição radial de cadeia rígida $g^{\mathrm{hc}}$ no lugar de $g^{\mathrm{hs}}$, e usa regras de combinação do tipo SAFT para pares com associação cruzada .

##### Parâmetros de componente puro

Cada molécula não associativa requer três parâmetros de componente puro: $m$ (número de segmentos), $\sigma$ (diâmetro do segmento, Å) e $\varepsilon/k$ (energia de dispersão, K). As moléculas associativas também requerem $\varepsilon^{AB}/k$ (K) e $\kappa^{AB}$ (volume de associação, adimensional).

#### SAFT com Cadeia Perturbada Simplificada (SPC-SAFT) {#sec:spcsaft}

##### Visão geral {#visão-geral-90}

A SPC-SAFT  mantém os termos de cadeia e de associação da PC-SAFT, mas substitui a dispersão completa por perturbação de segunda ordem por uma expressão simplificada de primeira ordem baseada em uma aproximação de campo médio. A energia de Helmholtz residual é


\[
\tilde{a}^{\mathrm{res}} =
    \tilde{a}^{\mathrm{hc}} + \tilde{a}^{\mathrm{disp,simplified}} + \tilde{a}^{\mathrm{assoc}}
\]


##### Termo de dispersão simplificado

O termo de dispersão simplificado usa a integral de campo médio $J(\eta,\bar{m})$ com um conjunto reduzido de parâmetros :


\[
\tilde{a}^{\mathrm{disp,simplified}}
  = -2\pi\rho\,\bar{m}^{2}\,\varepsilon_{m}\sigma_{m}^{3}\,J(\eta)
\]


Essa formulação reduz o custo computacional e preserva a precisão em cálculos de equilíbrio líquido-vapor de nível industrial, com conjuntos de parâmetros menores que os da PC-SAFT completa. Os parâmetros de componente puro ($m$, $\sigma$, $\varepsilon/k$ e, opcionalmente, os parâmetros de associação) são diretamente transferíveis da PC-SAFT .

#### Equação de estado SAFT-VR Mie {#sec:saftvrmie}

##### Visão geral {#visão-geral-91}

A EOS SAFT-VR Mie de Lafitte et al.  usa o potencial de par de Mie generalizado em vez dos potenciais de esfera rígida/poço quadrado das variantes SAFT anteriores. Isso dá um grau de liberdade adicional para modelar a “suavidade” do núcleo repulsivo e o alcance do poço atrativo.

##### Potencial de Mie

O potencial de interação segmento–segmento é


<a id="eq:mie_potential"></a>

\[
u(r) = C\,\varepsilon
  \left[
    \left(\frac{\sigma}{r}\right)^{\!\lambda_{r}}
    - \left(\frac{\sigma}{r}\right)^{\!\lambda_{a}}
  \right],
  \quad
  C = \frac{\lambda_{r}}{\lambda_{r}-\lambda_{a}}
      \left(\frac{\lambda_{r}}{\lambda_{a}}\right)^{\!\lambda_{a}/(\lambda_{r}-\lambda_{a})}\tag{72}
\]


em que $\lambda_{r}$ e $\lambda_{a}$ são os expoentes repulsivo e atrativo, respectivamente. O potencial de Lennard-Jones 12-6 é recuperado para $\lambda_{r}=12$, $\lambda_{a}=6$.

##### Energia de Helmholtz residual

A energia de Helmholtz residual total por mol é


<a id="eq:saftvrmie_ares"></a>

\[
\tilde{a}^{\mathrm{res}}
  = \tilde{a}^{\mathrm{mono}} + \tilde{a}^{\mathrm{chain}} + \tilde{a}^{\mathrm{assoc}}\tag{73}
\]


O termo de monômero é avaliado com uma expansão de perturbação de Barker–Henderson de terceira ordem aplicada a fluidos de referência de Mie :


\[
\tilde{a}^{\mathrm{mono}} = \tilde{a}^{\mathrm{hs}} + \tilde{a}_{1} + \tilde{a}_{2} + \tilde{a}_{3}
\]


O termo de perturbação de primeira ordem:


\[
\tilde{a}_{1} = 2\pi\rho\sum_{i}\sum_{j}x_{i}x_{j}m_{i}m_{j}
    \int_{0}^{\infty} u_{ij}(r)\,g_{ij}^{\mathrm{hs}}(r)\,r^{2}\,\mathrm{d}r
\]


Os termos de ordem superior $\tilde{a}_{2}$ e $\tilde{a}_{3}$ capturam as flutuações locais de densidade e são avaliados analiticamente com o teorema do valor médio e a aproximação de compressibilidade local .

O termo de cadeia:


\[
\tilde{a}^{\mathrm{chain}} = -\sum_{i} x_{i}(m_{i}-1)\ln\,y_{ii}^{\mathrm{Mie}}(\sigma_{ii})
\]


em que $y_{ii}^{\mathrm{Mie}}$ é a função de correlação de cavidade.

##### Parâmetros de componente puro

| Símbolo                | Descrição                               | Unidade |
|:-----------------------|:----------------------------------------|:--------|
| $m$                  | Número de segmentos por cadeia          | –       |
| $\sigma$             | Diâmetro do segmento                    | Å       |
| $\varepsilon/k$      | Energia de dispersão do segmento        | K       |
| $\lambda_{r}$        | Expoente de Mie repulsivo               | –       |
| $\lambda_{a}$        | Expoente de Mie atrativo (geralmente 6) | –       |
| $\varepsilon^{AB}/k$ | Energia de associação (se associativo)  | K       |
| $\kappa^{AB}$        | Volume de associação (se associativo)   | –       |

Parâmetros de componente puro da SAFT-VR Mie

#### Equação de estado SAFT-VRQ Mie {#sec:saftvrqmie}

##### Visão geral {#visão-geral-92}

A SAFT-VRQ Mie  estende a SAFT-VR Mie a efeitos de mecânica quântica relevantes para moléculas leves como $\ce{H2}$, $\ce{D2}$, $\ce{He}$ e $\ce{Ne}$. As correções quânticas são incorporadas pela abordagem de perturbação de Feynman–Hibbs (FH) .

##### Potencial de par com correção quântica

O potencial de par efetivo em primeira ordem no comprimento de onda térmico de de Broglie é :


<a id="eq:fh1"></a>

\[
u^{\mathrm{FH1}}(r) = u^{\mathrm{Mie}}(r)
    + \frac{\hbar^{2}}{24\mu\,kT}\nabla^{2}u^{\mathrm{Mie}}(r)\tag{74}
\]


em que $\mu = m_{1}m_{2}/(m_{1}+m_{2})$ é a massa reduzida, e o laplaciano do potencial de Mie é:


\[
\nabla^{2}u^{\mathrm{Mie}}(r) = C\,\varepsilon\,\sigma^{2}
    \left[
      \frac{\lambda_{r}(\lambda_{r}+1)}{\sigma^{2}}
      \!\left(\frac{\sigma}{r}\right)^{\!\lambda_{r}+2}
      - \frac{\lambda_{a}(\lambda_{a}+1)}{\sigma^{2}}
      \!\left(\frac{\sigma}{r}\right)^{\!\lambda_{a}+2}
    \right]
\]


Uma correção de segunda ordem $u^{\mathrm{FH2}}$ está disponível para as espécies mais leves ($\ce{H2}$, $\ce{He}$) . O potencial corrigido é então usado no lugar de $u^{\mathrm{Mie}}$ em todas as integrais de perturbação da SAFT-VR Mie.

##### Parâmetro quântico adimensional

A intensidade da correção quântica é caracterizada pelo parâmetro de de Broglie:


\[
Q^{2} = \frac{\hbar^{2}}{m\,\varepsilon\,\sigma^{2}\,k}
\]


Um $Q$ maior (massa menor, poço de potencial menor) indica efeitos quânticos mais fortes. Para o $\ce{H2}$ a 298 K, a correção do segundo coeficiente virial passa de 20% .

#### Equação de Benedict–Webb–Rubin modificada (MBWR) {#sec:mbwr}

##### Visão geral {#visão-geral-93}

A equação de Benedict–Webb–Rubin modificada (MBWR) é uma EOS multiparamétrica de alta precisão expressa como uma série de potências da densidade molar $\rho$. Duas variantes estão disponíveis na biblioteca ThermoPack:

- **MBWR19** : forma de 19 termos, muito usada para fluidos criogênicos (N$_2$, O$_2$, Ar, CH$_4$ etc.)

- **MBWR32** : extensão de 32 termos que oferece maior precisão em faixas amplas de temperatura e pressão

##### Forma MBWR19

A pressão é :


<a id="eq:mbwr19"></a>

\[
P = \rho RT + \sum_{n=2}^{9} a_{n}(T)\,\rho^{n}
    + \exp\!\left(-\gamma\rho^{2}\right)
      \sum_{n=1}^{5} a_{n+9}(T)\,\rho^{2n-1}\tag{75}
\]


em que $\gamma = 1/\rho_{\mathrm{c}}^{2}$, e os coeficientes dependentes da temperatura têm a forma geral:


\[
a_{n}(T) = \sum_{k=1}^{K_{n}}
    \frac{c_{nk}}{T^{k-1}}
\]


com constantes empíricas $c_{nk}$ ajustadas a dados PVT, de saturação e calorimétricos.

##### Forma MBWR32

A equação MBWR32 de Younglove–Ely  usa 32 termos:


<a id="eq:mbwr32"></a>

\[
P = \sum_{n=1}^{9} a_{n}(T)\,\rho^{n}
    + \exp\!\left(-\gamma\rho^{2}\right)
      \sum_{n=10}^{15} a_{n}(T)\,\rho^{2n-21}\tag{76}
\]


Os coeficientes $a_{n}$ são funções polinomiais de $1/T$ com até cinco termos cada, o que dá 32 parâmetros dependentes da temperatura no total. As formas MBWR19 e MBWR32 dão massas específicas, entalpias, entropias e limites de fase com precisão próxima à experimental para componentes puros.

##### Propriedades derivadas

Todas as propriedades termodinâmicas são derivadas analiticamente das Eq. [75](#eq:mbwr19)–[76](#eq:mbwr32) por meio de identidades termodinâmicas padrão. A energia de Helmholtz residual é obtida por integração:


\[
\frac{A^{\mathrm{res}}}{RT}
  = \int_{\infty}^{\rho} \frac{P/(\rho RT) - 1}{\rho}\,\mathrm{d}\rho
\]


#### Equação de estado multiparamétrica do NIST (NIST-MEOS) {#sec:nistmeos}

##### Visão geral {#visão-geral-94}

As equações de estado multiparamétricas do NIST, desenvolvidas principalmente por Span, Lemmon, Wagner e colaboradores , representam o estado da arte em precisão termodinâmica para fluidos puros. Elas são formuladas como funções explícitas da energia de Helmholtz reduzida $\alpha(\delta,\tau)$:


<a id="eq:meos_alpha"></a>

\[
\frac{A(\rho,T)}{RT} = \alpha(\delta,\tau)
    = \alpha^{\mathrm{o}}(\delta,\tau) + \alpha^{\mathrm{r}}(\delta,\tau)\tag{77}
\]


em que $\delta = \rho/\rho_{\mathrm{c}}$ e $\tau = T_{\mathrm{c}}/T$ são a densidade reduzida e o inverso da temperatura reduzida.

##### Parte de gás ideal

A contribuição de gás ideal para a energia de Helmholtz é :


<a id="eq:meos_ideal"></a>

\[
\alpha^{\mathrm{o}}(\delta,\tau)
  = \ln\delta + a_{1} + a_{2}\tau + a_{3}\ln\tau
  + \sum_{k=4}^{K} a_{k}\ln\!\left[1 - \exp(-\vartheta_{k}\tau)\right]\tag{78}
\]


Os termos logarítmicos representam osciladores quânticos (de Einstein) que correspondem aos modos vibracionais da molécula.

##### Parte residual

A energia de Helmholtz residual é um funcional de vários termos da forma:


<a id="eq:meos_residual"></a>

\[
\alpha^{\mathrm{r}}(\delta,\tau)
  = \sum_{k=1}^{K_{1}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
  + \sum_{k=K_{1}+1}^{K_{2}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
    \exp(-\delta^{c_{k}})
  + \sum_{k=K_{2}+1}^{K_{3}} n_{k}\,\delta^{d_{k}}\,\tau^{t_{k}}
    \exp\!\left[-\eta_{k}(\delta-\varepsilon_{k})^{2}-\beta_{k}(\tau-\gamma_{k})^{2}\right]\tag{79}
\]


O terceiro grupo de termos gaussianos (termos “bank”) é usado para representar a região próxima do ponto crítico .

##### Propriedades termodinâmicas a partir das derivadas de Helmholtz

Todas as propriedades de equilíbrio decorrem das derivadas parciais de $\alpha$. Algumas das principais relações são:


\[
Z = \frac{Pv}{RT} = 1 + \delta\,\alpha^{\mathrm{r}}_{\delta}
\]




\[
\frac{H - H^{\mathrm{ig}}}{RT}
  = \tau\!\left(\alpha^{\mathrm{o}}_{\tau} + \alpha^{\mathrm{r}}_{\tau}\right)
    + \delta\,\alpha^{\mathrm{r}}_{\delta} + 1
    - \frac{H^{\mathrm{ig}}}{RT}
  \quad\text{(simplified form)}
\]




\[
\frac{S - S^{\mathrm{ig}}}{R}
  = \tau\!\left(\alpha^{\mathrm{o}}_{\tau} + \alpha^{\mathrm{r}}_{\tau}\right)
    - \alpha^{\mathrm{o}} - \alpha^{\mathrm{r}}
  \quad\text{(simplified form)}
\]


em que os subscritos indicam derivadas parciais: $\alpha^{\mathrm{r}}_{\delta} = (\partial\alpha^{\mathrm{r}}/\partial\delta)_{\tau}$ etc.

##### Precisão e cobertura de componentes

As equações NIST-MEOS estão disponíveis para mais de 200 fluidos no banco de dados do ThermoPack, incluindo refrigerantes, hidrocarbonetos, fluidos criogênicos e gases comuns. Para fluidos de referência como a água (IAPWS-IF97 ), o dióxido de carbono  e o nitrogênio , as equações são válidas em toda a faixa de fluido, do ponto triplo a várias vezes a temperatura crítica, com incertezas na densidade tipicamente abaixo de 0.1% e na velocidade do som abaixo de 0.02%.

#### Backend ThermoPack e recursos computacionais comuns {#sec:thermopack_backend}

Todos os pacotes de propriedades desta seção usam a biblioteca de código aberto ThermoPack  como backend de cálculo, acessada pelo DWSIM por meio da camada de interoperabilidade Python .NET. Os recursos comuns incluem:

- **Fugacidade e equilíbrio de fases:** Os coeficientes de fugacidade $\ln\hat\phi_{i}$ são obtidos analiticamente da respectiva derivada da energia de Helmholtz ou da forma explícita em pressão.

- **Propriedades calóricas:** Os desvios de entalpia e de entropia em relação à referência de gás ideal são calculados analiticamente com identidades termodinâmicas padrão.

- **Correção de Poynting:** Os volumes molares parciais das fases condensadas são usados para aplicar uma correção de pressão de Poynting às fugacidades do líquido.

- **Capacidades caloríficas:** $C_{p}$ e $C_{v}$ são avaliados por meio de derivadas residuais analíticas, complementadas por polinômios de gás ideal ou correlações da NASA.

- **Propriedades de transporte:** A viscosidade, a condutividade térmica e a tensão superficial são fornecidas pela correlação de Lee–Kesler e por outras correlações internas da estrutura padrão de propriedades de transporte do DWSIM.

