# Análise Tecnoeconômica (TEA)

#### Visão geral

A extensão **Análise Tecnoeconômica** (*Techno-Economic Analysis*, TEA) faz a avaliação econômica de toda a planta diretamente no ambiente de simulação do DWSIM. Ela estima os custos de capital (CAPEX) e os custos operacionais (OPEX) de todas as operações unitárias de um fluxograma e, em seguida, faz uma análise de fluxo de caixa descontado (DCF) para calcular os principais indicadores de rentabilidade: valor presente líquido (NPV), taxa interna de retorno (IRR), período de payback e retorno sobre o investimento (ROI).

O mecanismo de estimativa de custos de equipamentos implementa a metodologia baseada em correlações de Towler & Sinnott , com escalonamento pelo Chemical Engineering Plant Cost Index (CEPCI) . O banco de dados de correlações contém mais de 150 entradas, que abrangem compressores, trocadores de calor, bombas, vasos, colunas, reatores e filtros.

#### Correlações de custo de equipamentos {#sec:tea_correlations}

Cada operação unitária é associada a uma correlação de custo publicada da forma :


<a id="eq:tea_cost"></a>

\[
C_{\mathrm{p}}^{0} = a + b\,S^{n}\tag{1}
\]


em que $C_{\mathrm{p}}^{0}$ é o custo de compra do equipamento (em um ano de referência), $S$ é o parâmetro de capacidade ou de tamanho, e $a$, $b$, $n$ são constantes específicas da correlação.

##### Extração do parâmetro de capacidade

O parâmetro de capacidade $S$ é extraído automaticamente das propriedades da operação unitária convergida do DWSIM:









Para aquecedores e resfriadores que não têm uma área diretamente disponível, a área de troca térmica é estimada a partir da carga térmica:


\[
A = \frac{|\Delta Q|}{U \, \Delta T}
\]


usando um coeficiente global de troca térmica padrão $U = 0.3$ kW/(m$^2$ K).

##### Correção pelo índice de custo

Os custos dos equipamentos são atualizados do ano-base da correlação para o ano corrente usando o CEPCI :


<a id="eq:cepci"></a>

\[
C_{\mathrm{p}} = C_{\mathrm{p}}^{0} \times
    \frac{\mathrm{CEPCI}_{\mathrm{current}}}{\mathrm{CEPCI}_{\mathrm{base}}}\tag{2}
\]


O índice-base padrão é $\mathrm{CEPCI}_{2010} = 550.8$. Fatores de localização e fatores de correção do material de construção podem ser aplicados de forma multiplicativa .

##### Substituição do custo do equipamento

Cada item de equipamento aceita um *Override Price* (preço informado pelo usuário) opcional. Quando ele é definido, o preço informado substitui por completo o custo baseado em correlação:


<a id="eq:effective_price"></a>

\[
C_{\mathrm{effective}} =
  \begin{cases}
    C_{\mathrm{override}} & \text{if override is set,}\\
    C_{\mathrm{base}} \times f_{\mathrm{correction}} & \text{otherwise.}
  \end{cases}\tag{3}
\]


Isso é útil quando há cotações de fornecedores ou preços de catálogo disponíveis para equipamentos específicos. Todos os cálculos seguintes (CAPEX, fluxo de caixa, NPV) usam o preço efetivo.

##### Equipamentos com vários itens {#sec:tea_multiitem}

Algumas operações unitárias contêm várias peças de equipamento relevantes para o custo. Em vez de agrupá-las em uma única entrada de custo, a extensão as decompõe em linhas separadas na grade de mapeamento de equipamentos (*Equipment Mapping*), cada uma com seu próprio parâmetro de dimensionamento e sua própria correlação.

###### Colunas de destilação e de absorção

Todos os tipos de coluna (destilação, absorção, absorvedora com refluxo, absorvedora com refervedor, coluna shortcut) são divididos em até três itens de equipamento:







| **Item**    | **Parâmetro $S$** | **Unidade** | **Correlação**    |
|:------------|:--------------------|:------------|:------------------|
| Casco       | Peso do casco       | kg          | Separador         |
| Condensador | Área estimada       | m$^2$     | Trocador de Calor |
| Refervedor  | Área estimada       | m$^2$     | Trocador de Calor |



As áreas do condensador e do refervedor são estimadas a partir da carga térmica convergida, usando coeficientes globais de troca térmica típicos ($U \cdot \Delta T \approx 15$ kW/m$^2$ para condensadores, $\approx 10$ kW/m$^2$ para refervedores). O usuário deve refinar esses valores na grade de mapeamento de equipamentos com base em cálculos de projeto detalhados. Os itens com carga térmica nula ou desprezível são omitidos automaticamente.

###### Resfriador a ar

O resfriador a ar é dividido em dois itens:







| **Item**   | **Parâmetro $S$** | **Unidade** | **Correlação**  |
|:-----------|:--------------------|:------------|:----------------|
| Resfriador | Carga térmica       | kW          | Resfriador a Ar |
| Ventilador | Potência elétrica   | kW          | Compressor      |



Na grade de mapeamento de equipamentos, as linhas dos equipamentos com vários itens recebem um sufixo entre parênteses, por exemplo, “Coluna de Destilação – DC-001 (Casco)”, “Coluna de Destilação – DC-001 (Condensador)”.

##### Operações de refino {#sec:tea_refinery}

As 11 operações unitárias shortcut de refino do pacote *Refining Unit Operations* são custeadas com as seguintes correlações e parâmetros de tamanho:

###### Reatores catalíticos de leito fixo

Hydrodesulfurizer (HDS), Hydrocracker (HCR), Catalytic Reformer, Isomerization e Alkylation são custeados com a correlação *Reator* (*Reactor*), com o volume do reator estimado a partir da velocidade espacial :


<a id="eq:reactor_volume"></a>

\[
V_{\mathrm{reactor}} = \frac{\dot V_{\mathrm{feed}}}{\mathrm{LHSV}}\tag{4}
\]


em que $\dot V_{\mathrm{feed}}$ é a vazão volumétrica de entrada (m$^3$/h) e LHSV é a velocidade espacial horária do líquido (1/h), obtida da configuração da unidade. Se $\dot V_{\mathrm{feed}}$ ou LHSV não estiverem disponíveis, o valor padrão de 1 m$^3$ é usado.

###### Reatores grandes escalonados pela carga processada

O FCC e o Delayed Coker são custeados com a correlação *Reator*, usando a vazão mássica de carga (kg/h) como parâmetro de capacidade, de forma coerente com o escalonamento industrial usado no dimensionamento de risers e tambores.

###### Amine Treater e CDU Shortcut

Essas unidades do tipo coluna são custeadas com a correlação *Separador* (*Separator*), usando um peso estimado do casco (kg). Para a absorvedora de amina, o volume da coluna é dimensionado a partir da vazão volumétrica de entrada, supondo um tempo de residência de 2 minutos; o peso do casco é então calculado como $\sim$<!-- -->2 % de aço em volume ($\rho_{\mathrm{steel}} = 7850$ kg/m$^3$). Para a CDU Shortcut (*Shortcut CDU*), o peso do casco é aproximado como $W \approx 2 \times \dot m_{\mathrm{crude,kg/h}}$, o que reflete dados industriais típicos de escalonamento de CDUs.

###### Unidade de recuperação de enxofre Claus

É custeada com a correlação *Reator*, com a taxa de produção de enxofre (tonelada/dia) como parâmetro de capacidade, de forma coerente com as cotações de fornecedores de SRU, que se correlacionam com a vazão de enxofre elementar.

###### Product Blender

É custeado com a correlação *Tanque* (*Tank*) (com a correlação *Separador* como alternativa), usando a vazão mássica total misturada. O misturador tem a menor intensidade de capital entre as operações de refino, porque contém apenas tubulações, válvulas e um tanque pulmão.

##### Operações biológicas {#sec:tea_bio}

As cinco operações unitárias bio/biotecnológicas (Biorreator (*BioReactor*), Digestor Anaeróbio (*Anaerobic Digester*), Biomass Pretreatment, Lise Celular (*Cell Lysis*), Purificador de Biogás (*Biogas Upgrader*)) são detectadas pelo nome da classe e encaminhadas a um tratador de custos dedicado às operações bio. Isso contorna o switch de `ObjectType`, porque as operações bio herdam da classe genérica `Reactor` ou `UnitOpBaseClass` e não têm um valor próprio no enum `ObjectType`.

###### Biorreator

É custeado com a correlação *Reator* (*Reactor*), usando o *volume útil* (m$^3$) como parâmetro de capacidade em todos os modos de operação (CSTR contínuo, batelada, batelada alimentada). O modo de operação e o modelo cinético (Monod, Contois, Moser, Haldane, UserScript, EnzymaticHydrolysis) são registrados nos comentários do relatório de custos, mas não alteram a correlação-base. Ajuste o fator do material de construção para aço 316L ou para construção farmacêutica cGMP.

###### Digestor Anaeróbio

É custeado com a correlação *Reator*, usando o volume do vaso (m$^3$). O tipo de modelo (BlackBox, ADM1Lite, ADM1Full) é registrado nos comentários. A intensidade de capital costuma ser menor que a de um biorreator aeróbio, porque o digestor não precisa de impelidor, aspersor, suprimento de oxigênio nem sistema de esterilização; o usuário pode aplicar um fator de correção de 0.6–0.8 para tanques de digestores agrícolas ou de efluentes.

###### Biomass Pretreatment

É custeado com a correlação *Reator*, usando o volume do reator (m$^3$). A tecnologia de pré-tratamento (DiluteAcid, SteamExplosion, Alkaline, Organosolv) é registrada nos comentários. O usuário deve ajustar o fator de correção do material para ligas resistentes a ácidos (Hastelloy, inox duplex), usadas em pré-tratamentos químicos agressivos.

###### Lise Celular

Os modos mecânicos (HighPressureHomogenizer, BeadMill) são custeados com a correlação *Compressor*, usando a vazão mássica de alimentação (kg/h); os outros modos (Chemical, Enzymatic, Osmotic, Ultrasound) recorrem à correlação *Tanque* (*Tank*). O usuário pode refinar a escolha da correlação por meio do fator de correção.

###### Purificador de Biogás

É custeado com a correlação *Separador* (*Separator*) (skid de absorção/separação), usando a vazão mássica de alimentação (kg/h). A escolha da tecnologia (WaterScrubbing, Amine, PSA, MembraneSeparation) é registrada nos comentários; os fatores do material de construção diferem entre sistemas com solvente aquoso e sistemas de membrana.

###### Pirólise Rápida CFB (*CFB Fast Pyrolysis*)

O riser é um vaso de pressão cilíndrico vertical; o parâmetro de capacidade é o volume interno do riser, calculado a partir do diâmetro e da altura fornecidos pelo usuário ($V_\mathrm{riser} = \pi (D/2)^2 H$) e associado à correlação *Reator*. Quando o modo de suprimento de areia é `InternalCharCombustor`, o volume efetivo é multiplicado por um fator de $1.3$ para cobrir o vaso adicional do combustor de char, o ciclone e o downcomer; no modo `External`, nenhum escalonamento é aplicado e apenas o riser é custeado (o aquecedor externo e o circuito de areia são contabilizados como uma utilidade de aquecimento do OPEX no LCI; ver §[Operações biológicas](19-avaliacao-do-ciclo-de-vida-lca.md#sec:lca_bio)).

#### Dimensionamento de vasos {#sec:tea_vessel}

Para vasos, separadores e colunas de destilação, a extensão dimensiona o casco usando regras padrão de projeto de separadores bifásicos :

###### Vaso vertical

A velocidade admissível do vapor é :


<a id="eq:souders_brown"></a>

\[
u_{\mathrm{v}} = K \sqrt{\frac{\rho_L - \rho_V}{\rho_V}}\tag{5}
\]


em que $K$ é a constante de Souders–Brown (padrão de $K = 0.0305$ m/s para vasos verticais). O diâmetro mínimo do vaso decorre da vazão volumétrica de vapor:


\[
D = \sqrt{\frac{4\,Q_V}{\pi\,u_{\mathrm{v}}}}
\]


O tempo de retenção do líquido ($t_h = 300$ s por padrão) define a altura do líquido:


\[
h_L = \frac{Q_L \times t_h}{\tfrac{1}{4}\pi D^2}
\]


A altura total do vaso inclui as folgas para o desprendimento do vapor e para o volume pulmão.

###### Vaso horizontal

O procedimento segue Arnold , com uma fração de nível de líquido de 50 % do diâmetro.

###### Peso do casco

O peso do casco é estimado a partir das dimensões do vaso, da espessura da parede (pelas regras da ASME para vasos de pressão) e da densidade do aço ($\rho_{\mathrm{steel}} = 7850$ kg/m$^3$):


<a id="eq:shell_weight"></a>

\[
W = \rho_{\mathrm{steel}} \left[
    \pi\,D\,t\,L + 2 \times \tfrac{\pi}{4}D^2 \times t
  \right]\tag{6}
\]


em que $t$ é a espessura da parede e $L$ é o comprimento entre tangentes.

#### Estimativa do custo de capital {#sec:tea_capex}

O investimento total de capital (TCI) é construído a partir do custo de compra dos equipamentos pelo método fatorial (de Lang) :

##### Capital direto







| **Item**                  | **% padrão do custo de equipamentos** |
|:--------------------------|:-------------------------------------:|
| Montagem dos equipamentos |                 45 %                  |
| Tubulação                 |                 70 %                  |
| Instrumentação & controle |                 20 %                  |
| Elétrica                  |                 12 %                  |
| Civil / estrutural        |                 10 %                  |
| Edificações & estruturas  |                 20 %                  |
| Isolamento & pintura      |                  5 %                  |





<a id="eq:direct_capital"></a>

\[
C_{\mathrm{DC}} = C_{\mathrm{equip}} \left(1 + \sum_{i} f_{i}^{\mathrm{direct}}\right)\tag{7}
\]


##### Capital indireto







| **Item**             | **% padrão do capital direto** |
|:---------------------|:------------------------------:|
| Projeto & engenharia |              25 %              |
| Taxa do contratante  |              5 %               |
| Contingência         |              10 %              |





<a id="eq:tci"></a>

\[
\mathrm{TCI} = C_{\mathrm{DC}} \left(1 + \sum_{j} f_{j}^{\mathrm{indirect}}\right) + C_{\mathrm{WC}}\tag{8}
\]


em que $C_{\mathrm{WC}}$ é o capital de giro (padrão de 15 % do TCI).

Todos os percentuais dos fatores de CAPEX e os modos absoluto/percentual podem ser editados na aba Custo de capital (*Capital cost*).

#### Estimativa do custo operacional {#sec:tea_opex}

Os custos operacionais anuais são divididos nas categorias de custos fixos, variáveis e diversos :

###### Custos fixos

Mão de obra, manutenção (padrão de 6 % do CAPEX), seguro (1.5 %), despesas gerais da planta e encargos de capital (depreciação + juros).

###### Custos variáveis

Custos de matérias-primas (a partir das vazões mássicas das correntes de alimentação e dos preços definidos pelo usuário), custos de utilidades (eletricidade, vapor, água de resfriamento, a partir das cargas das correntes de energia) e descarte de resíduos.

###### Custo operacional total



<a id="eq:opex"></a>

\[
C_{\mathrm{OPEX}} = C_{\mathrm{fixed}} + C_{\mathrm{variable}} + C_{\mathrm{misc}}\tag{9}
\]


#### Análise de fluxo de caixa {#sec:tea_cashflow}

A extensão faz uma análise de fluxo de caixa descontado ano a ano ao longo da vida útil da planta .

##### Valor presente líquido

O fluxo de caixa líquido anual no ano de operação $k$ é:


<a id="eq:ncf"></a>

\[
\mathrm{NCF}_k = (R - C_{\mathrm{OPEX}} - D)(1 - t) + D\tag{10}
\]


em que $R$ é a receita anual, $D$ é a depreciação anual (linear) e $t$ é a alíquota do imposto sobre a renda da empresa. Durante o período de construção, os fluxos de caixa são frações negativas do TCI.

O NPV é:


<a id="eq:npv"></a>

\[
\mathrm{NPV} = \sum_{k=0}^{N} \frac{\mathrm{NCF}_k}{(1 + r)^k}\tag{11}
\]


em que $r$ é a taxa de desconto e $N$ é a vida total do projeto, incluindo a construção.

##### Taxa interna de retorno

A IRR é a taxa de desconto $r^{*}$ que torna $\mathrm{NPV} = 0$:


<a id="eq:irr"></a>

\[
\mathrm{NPV}(r^{*}) = 0\tag{12}
\]


##### Período de payback

O período de payback é o menor ano $k$ em que o fluxo de caixa acumulado não descontado se torna positivo:


<a id="eq:pbp"></a>

\[
\mathrm{PBP} = \min\left\{k : \sum_{i=0}^{k} \mathrm{NCF}_i \geq 0 \right\}\tag{13}
\]


##### Retorno sobre o investimento



<a id="eq:roi"></a>

\[
\mathrm{ROI} = \frac{\overline{\mathrm{NCF}}}{\mathrm{TCI}}\tag{14}
\]


em que $\overline{\mathrm{NCF}}$ é o fluxo de caixa líquido anual médio durante o período de operação.

#### Custo de produção

O custo de produção por unidade de produto é:


<a id="eq:prod_cost"></a>

\[
c_{\mathrm{prod}} = \frac{C_{\mathrm{OPEX}} + C_{\mathrm{capital\,charge}}}{m_{\mathrm{product}}}\tag{15}
\]


em que $m_{\mathrm{product}}$ é a massa produzida por ano (kg/ano) e $C_{\mathrm{capital\,charge}}$ inclui o CAPEX anualizado (fator de recuperação de capital $\times$ TCI).

#### Análise de ponto de equilíbrio {#sec:tea_breakeven}

A análise de ponto de equilíbrio determina três limites críticos nos quais NPV = 0:

1.  **Preço de venda de equilíbrio**: preço mínimo do produto (\$/kg) para que o projeto atinja o equilíbrio ao longo da vida útil da planta.

2.  **Taxa de produção de equilíbrio**: produção anual mínima (kg/ano) ao preço de venda atual.

3.  **CAPEX de equilíbrio**: investimento total de capital (TCI) máximo que o projeto suporta e com o qual ainda atinge NPV $\geq$ 0.

Cada limite é encontrado por bissecção sobre a função do NPV, com 100 iterações.

#### Análise de sensibilidade {#sec:tea_sensitivity}

A análise de sensibilidade de um parâmetro por vez varia cada um de sete parâmetros principais pela faixa de sensibilidade (padrão $\pm 20\%$) em torno do seu valor-base e registra o NPV resultante. Os parâmetros analisados são:

- Investimento total de capital (TCI)

- Receita anual

- OPEX anual

- Taxa de desconto

- Alíquota de imposto

- Vida útil da planta (anos)

- Horas de operação por ano

Os resultados são ordenados em ordem decrescente da variação do NPV ($|\text{NPV}_{\mathrm{high}} - \text{NPV}_{\mathrm{low}}|$) e desenhados em um gráfico tornado, com a maior variação no topo.

#### Análise de incerteza de Monte Carlo {#sec:tea_montecarlo}

A análise de Monte Carlo executa um número definido de iterações estocásticas da análise DCF (padrão de 1000). Cada iteração amostra de forma independente o TCI, a receita anual e o OPEX anual a partir de distribuições triangulares simétricas cujos limites são a dispersão de Monte Carlo em torno do valor do caso-base (padrão $\pm 15\%$; o caso-base é a moda). O número de amostras e a dispersão são definidos no painel esquerdo da janela. Os resultados são:

- Média e desvio-padrão do NPV

- Percentis P10, P50 (mediana) e P90

- Probabilidade de NPV positivo (%)

- IRR média e período de payback médio

- Histograma da distribuição de frequências do NPV (20 classes)

#### Comparação de cenários {#sec:tea_scenarios}

O usuário pode salvar o resultado da análise atual como um cenário com nome. Vários cenários são mostrados em uma grade de comparação com colunas para custo de equipamentos, CAPEX, TCI, OPEX, receita, NPV, IRR, payback, ROI e custo de produção. Isso facilita a comparação rápida de alternativas de projeto, variações de parâmetros ou configurações de processo.

#### Índice de ecoeficiência {#sec:tea_ecoeff}

Quando a TEA e a LCA tiverem sido executadas, o índice de ecoeficiência combina o desempenho econômico (custo de produção por kg) com o impacto ambiental (GWP por kg):


<a id="eq:ecoeff"></a>

\[
\text{EEI} = \frac{1}{c_{\mathrm{prod}} \times \text{GWP}_{\mathrm{per\,kg}}}
  \quad [\text{kg}/(\$ \cdot \text{kgCO}_2\text{eq})]\tag{16}
\]


Valores mais altos indicam melhor ecoeficiência. Essa métrica é mostrada no resumo dos resultados da janela da TEA e exige que a LCA tenha sido executada antes.

#### Interface do usuário {#sec:tea_ui}

A TEA de toda a planta é aberta pelo menu **Análise** (*Flowsheet Analysis*) da janela do fluxograma na interface clássica, e pelo menu **Ferramentas** (*Tools*) na interface multiplataforma, em **Análise Tecnoeconômica $\rightarrow$ Análise Tecnoeconômica de Toda a Planta** (*Techno-Economic Analysis*, *Plant-Wide Techno-Economic Analysis*). A janela tem o mesmo layout nas duas interfaces e nas outras ferramentas de estudo do DWSIM, como a ferramenta de despressurização de vasos (Figura [1](#fig:tea_window)):

- **Painel esquerdo**: as entradas do estudo. **Carregar caso...** (*Load case...*) e **Salvar caso...** (*Save case...*) no topo; em seguida, os dados do estudo (nome, descrição, data-base, índice de custo CEPCI ou IPC e seu valor atual, moeda e localização-base), os parâmetros econômicos (taxa de desconto, alíquota de imposto, vida útil da planta, períodos de construção e de depreciação, capital de giro, valor residual, horas de operação), o produto (preço de venda, produção anual, imposto sobre carbono) e as configurações das análises de sensibilidade e de Monte Carlo; **Executar** (*Run*), **Refazer o mapeamento** (*Reset mapping*) e **Exportar CSV...** (*Export CSV...*) na parte de baixo, sobre uma linha de status.

- **Painel direito**: o resumo dos resultados no topo (investimento de capital, custo de capital e de equipamentos, custo operacional, receita, NPV, IRR, payback, ROI, custo de produção, os três valores de equilíbrio, a probabilidade de NPV positivo e, depois de uma LCA, o GWP por kg e o índice de ecoeficiência) e, abaixo de um divisor, as abas listadas a seguir.

**Executar** mapeia o fluxograma e calcula tudo. Depois da primeira execução, uma edição em qualquer tabela do painel direito é aplicada imediatamente: os custos de capital e operacionais, o fluxo de caixa, os gráficos, o resumo e o relatório acompanham a edição. **Executar** mantém os preços, as substituições, as escolhas de materiais e de utilidades e os comentários digitados nas abas de mapeamento, e lê novamente as vazões e os tamanhos; **Refazer o mapeamento** descarta essas edições e mapeia o fluxograma novamente a partir dos bancos de dados de preços.



<a id="fig:tea_window"></a>
![A janela Análise Tecnoeconômica (<em>Techno-Economic Analysis</em>) da interface clássica, no exemplo de síntese de metanol: entradas à esquerda, resumo dos resultados e aba Equipamento (<em>Equipment</em>) à direita.](images/screens_tealca/tea_equipment.png)

*Figura 1: A janela Análise Tecnoeconômica (<em>Techno-Economic Analysis</em>) da interface clássica, no exemplo de síntese de metanol: entradas à esquerda, resumo dos resultados e aba Equipamento (<em>Equipment</em>) à direita.*



As abas do painel direito são:

- **Equipamento** (*Equipment*): todas as operações unitárias associadas a uma correlação. Cada linha mostra o tipo de equipamento, a propriedade de dimensionamento, um valor de dimensionamento editável, as unidades, o preço-base calculado, um fator de correção editável, o preço corrigido, um preço de substituição opcional (um preço fixo que ignora a correlação) e o preço efetivo. **Ativo** (*Active*) retira uma unidade da estimativa. Os equipamentos com vários itens (colunas, resfriadores a ar) geram linhas separadas para cada subitem (ver §[Equipamentos com vários itens](#sec:tea_multiitem)).

- **Materiais** (*Materials*): correntes de alimentação e de produto, com vazões mássicas e custos anuais. Cada linha inclui o tipo de material (matéria-prima ou produto), o material selecionado no banco de dados de custos, o componente principal, o preço unitário por quilograma e um fator de correção editável. Um preço digitado é considerado em moeda corrente, por isso o índice de custo não é aplicado a ele.

- **Utilitários** (*Utilities*): correntes de energia (com preço por kJ) e correntes de matéria cobradas como utilidades (com preço por kg), com o tipo de utilidade, o preço unitário, o custo anual e o fator de correção. As linhas de correntes de matéria vêm inativas por padrão.

- **Custo de capital** (*Capital cost*) e **Custo operacional** (*Operating cost*): os itens de custo de §[Estimativa do custo de capital](#sec:tea_capex) e de §[Estimativa do custo operacional](#sec:tea_opex). Cada fator é um percentual ou um valor absoluto (coluna **Base** (*Basis*)); a coluna **Percentual de** (*Percentage of*) indica a sua base, e os totais acompanham cada edição.

- **Fluxo de caixa** (*Cash flow*): tabela de fluxo de caixa descontado ano a ano e um gráfico do fluxo de caixa líquido de cada ano com o fluxo de caixa acumulado e o fluxo de caixa acumulado descontado (Figura [3](#fig:tea_cashflow)).

- **Sensibilidade** (*Sensitivity*): os resultados de §[Análise de sensibilidade](#sec:tea_sensitivity) em uma tabela e em um gráfico tornado (Figura [4](#fig:tea_tornado)).

- **Monte Carlo**: as estatísticas de §[Análise de incerteza de Monte Carlo](#sec:tea_montecarlo) e o histograma do NPV, com o NPV zero e a mediana marcados (Figura [5](#fig:tea_mc)).

- **Cenários** (*Scenarios*): **Salvar os resultados atuais** (*Save current results*) guarda os principais resultados com um nome, para comparar alternativas de projeto lado a lado (§[Comparação de cenários](#sec:tea_scenarios)).

- **Relatório** (*Report*): a análise completa em um único documento (indicadores, custos dos equipamentos, materiais, utilidades, detalhamento de CAPEX/OPEX, tabela de fluxo de caixa, sensibilidade, resumo de Monte Carlo e cenários), gerado novamente a cada alteração. **Copiar relatório** (*Copy report*) copia o relatório para a área de transferência em Markdown.



<a id="fig:tea_capital"></a>
![A aba Custo de capital (<em>Capital cost</em>): fatores de custo, suas bases e os custos resultantes.](images/screens_tealca/tea_capital_cost.png)

*Figura 2: A aba Custo de capital (<em>Capital cost</em>): fatores de custo, suas bases e os custos resultantes.*





<a id="fig:tea_cashflow"></a>
![A aba Fluxo de caixa (<em>Cash flow</em>).](images/screens_tealca/tea_cash_flow.png)

*Figura 3: A aba Fluxo de caixa (<em>Cash flow</em>).*





<a id="fig:tea_tornado"></a>
![O gráfico tornado da aba Sensibilidade (<em>Sensitivity</em>).](images/screens_tealca/tea_sensitivity.png)

*Figura 4: O gráfico tornado da aba Sensibilidade (<em>Sensitivity</em>).*





<a id="fig:tea_mc"></a>
![A distribuição do NPV na aba Monte Carlo.](images/screens_tealca/tea_monte_carlo.png)

*Figura 5: A distribuição do NPV na aba Monte Carlo.*



##### Arquivos de caso

O estudo (configuração, parâmetros econômicos, fatores de custo e todas as edições nas abas de mapeamento) é armazenado no fluxograma e salvo com ele. Quando a janela é aberta em um fluxograma que contém um estudo, a análise é executada automaticamente. **Salvar caso...** (*Save case...*) e **Carregar caso...** (*Load case...*) gravam e leem o mesmo estudo como um arquivo `.dwtea`, o que permite levá-lo de um fluxograma para outro.

##### Análise assistida por IA

O botão “Analisar com IA” (*Analyze with AI*) da aba Relatório (*Report*) envia o relatório completo ao assistente de IA do DWSIM, que fornece análises especializadas sobre viabilidade econômica, fatores de custo, sensibilidade, oportunidades de otimização, comparação com referências e avaliação de riscos. A resposta da IA é transmitida em tempo real e acrescentada ao relatório.

##### Exportação para CSV

O botão “Exportar CSV...” (*Export CSV...*) exporta a análise completa para um arquivo separado por ponto e vírgula: resumo, custos dos equipamentos (incluindo os preços de substituição e os preços efetivos), matérias-primas e produtos, utilidades, itens de custo de capital e de custo operacional, tabela de fluxo de caixa, resultados de sensibilidade e de Monte Carlo.

##### Relatório da simulação

Quando o fluxograma tem um estudo tecnoeconômico salvo e a assinatura é Premium+, a janela Relatório (*Report*) do menu Resultados (*Results*) oferece a seção **Análise Tecnoeconômica** (*Techno-Economic Analysis*). Ela escreve os indicadores econômicos, as tabelas de equipamentos, materiais e utilidades, os custos de capital e operacionais, o fluxo de caixa descontado com o seu gráfico, a análise de sensibilidade e a distribuição de Monte Carlo do valor presente líquido. As opções da seção omitem as partes que você não quer. A seção calcula o estudo novamente a partir do caso salvo e deixa o fluxograma como estava.

##### Interface multiplataforma

A interface multiplataforma tem a mesma janela e as mesmas entradas, abas e gráficos (Figura [6](#fig:tea_av)). A sua aba Relatório (*Report*) mostra o relatório como texto Markdown.



<a id="fig:tea_av"></a>
![A janela Análise Tecnoeconômica (<em>Techno-Economic Analysis</em>) da interface multiplataforma.](images/screens_tealca/av_tea_capital_cost.png)

*Figura 6: A janela Análise Tecnoeconômica (<em>Techno-Economic Analysis</em>) da interface multiplataforma.*



#### Chaves de ExtraProperties

Os resultados por equipamento são armazenados em `ExtraProperties` de cada operação unitária, com as chaves a seguir (em que `{Tag}` é o rótulo gráfico da operação unitária):







| **Chave** | **Descrição** |
|:---|:---|
| `TEA_{Tag}_Price_USD` | Custo de compra corrigido pelo CEPCI (USD) |
| `TEA_{Tag}_BasePrice_USD` | Custo de compra no ano-base (USD) |
| `TEA_{Tag}_EquipmentType` | Nome da correlação associada |
| `TEA_{Tag}_CapacityParam` | Valor de capacidade extraído |
| `TEA_{Tag}_CapacityUnit` | Unidade da capacidade (kW, m$^2$, kg etc.) |
| `TEA_{Tag}_MarkdownReport` | Detalhamento do custo por equipamento (Markdown) |



###### Resultados de toda a planta

Quando a análise de toda a planta ou a API é executada, as chaves a seguir são armazenadas em `ExtraProperties` *do próprio fluxograma*:









#### API programática {#sec:tea_api}

A classe estática `TEAApi` fornece uma interface programática para executar uma análise tecnoeconômica completa a partir de código (por exemplo, scripts IronPython, fluxos de automação ou aplicações externas).

##### Uso básico

    using DWSIM.Extensions.TechnoEconomicAnalysis;

    // Run TEA with default settings
    TEAApiResult result = TEAApi.Analyze(flowsheet);

    // Access key indicators
    double npv = result.NPVUSD;
    double irr = result.IRR;
    double payback = result.PaybackPeriodYears;
    double roi = result.ROI;
    double costPerKg = result.ProductionCostPerKg;

    // Access CAPEX/OPEX
    double capex = result.TotalCapitalInvestmentUSD;
    double opex = result.AnnualOperatingCostsUSD;
    double revenue = result.AnnualRevenueUSD;

    // Get the full Markdown report
    string report = result.MarkdownReport;

##### Configurações personalizadas

    var settings = new TEASettings
    {
        DiscountRate = 0.10,
        PlantLifeYears = 25,
        TaxRate = 0.25,
        OperatingHoursPerYear = 8000
    };
    TEAApiResult result = TEAApi.Analyze(flowsheet, settings);

##### Estrutura do resultado

A classe `TEAApiResult` contém:

- **Indicadores principais**: `NPVUSD`, `IRR`, `PaybackPeriodYears`, `ROI`, `ProductionCostPerKg`, `ProductionCostPerTonne`.

- **Detalhamento do CAPEX**: `TotalEquipmentCostUSD`, `TotalDirectCapitalUSD`, `TotalIndirectCapitalUSD`, `TotalCapitalCostUSD`, `WorkingCapitalUSD`, `TotalCapitalInvestmentUSD`.

- **Detalhamento do OPEX**: `AnnualFixedCostsUSD`, `AnnualVariableCostsUSD`, `AnnualMiscCostsUSD`, `AnnualOperatingCostsUSD`, `AnnualRevenueUSD`.

- **Listas detalhadas**: `Equipment`, `Materials`, `Utilities`, `CashFlow`.

- **Relatório**: `MarkdownReport`, a análise completa em formato Markdown.

A API armazena automaticamente todos os resultados em `ExtraProperties` do fluxograma (ver a tabela acima), o que os torna acessíveis a outras extensões, a scripts e ao assistente de IA do DWSIM.

