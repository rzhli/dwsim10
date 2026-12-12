# Avaliação do Ciclo de Vida (LCA)

#### Visão geral

A extensão **Avaliação do Ciclo de Vida** (*Life Cycle Assessment*, LCA) faz a avaliação de impacto ambiental de processos químicos segundo a estrutura da ISO 14040/14044 . Ela automatiza a construção de um Inventário do Ciclo de Vida (LCI) a partir do fluxograma convergido do DWSIM, aplica o método de caracterização de ponto médio CML 2001 baseline  e normaliza os resultados para uma unidade funcional definida pelo usuário.

#### Metodologia da LCA {#sec:lca_method}

A estrutura em quatro fases da ISO 14040 é implementada da seguinte forma:

##### Fase 1: definição do objetivo e do escopo

Configurada no painel esquerdo da janela da LCA:

- **Unidade funcional**: o usuário seleciona uma corrente de produto e uma quantidade (padrão: 1 kg da maior corrente de produto).

- **Fronteira do sistema** (*System boundary*): do berço ao portão (inclui a produção a montante das matérias-primas) ou do portão ao portão (apenas o processo no local).

- **Alocação** (*Allocation*): mássica, econômica ou energética para sistemas com vários produtos.

- **Matriz elétrica** (*Electricity grid mix*): selecionável entre 20 perfis de países/regiões.

##### Fase 2: Inventário do Ciclo de Vida (LCI)

O inventário é construído automaticamente a partir do grafo do fluxograma. Os seguintes tipos de fluxo são identificados:









As operações unitárias que não têm carga de energia (válvulas, misturadores, divisores, separadores de sólidos/de componentes, placas de orifício, Product Blender etc.) são ignoradas automaticamente.

###### Associação dos componentes

Cada componente das correntes de alimentação é associado ao banco de dados embutido de fatores de emissão (cerca de 50 produtos químicos de processo comuns), usando o número CAS como chave principal e o nome do componente como alternativa. Os fatores de emissão representam os impactos do berço ao portão por quilograma de substância produzida e são obtidos do ecoinvent 3.9  e do GREET 2023 .

###### Emissões das utilidades

Os fatores de emissão da eletricidade são fornecidos para 20 matrizes elétricas de países/regiões, com base em dados da IEA . As emissões de aquecimento supõem uma caldeira industrial a gás natural com eficiência térmica de 85 % ($0.217$ kg CO$_2$-eq/kWh$_{\mathrm{th}}$, incluindo os impactos a montante). As emissões de resfriamento são obtidas do consumo de eletricidade de torres de resfriamento de tiragem mecânica ($\sim$<!-- -->0.02 kWh$_e$/kWh$_{\mathrm{th}}$).

###### Operações de refino {#sec:lca_refinery}

As 11 operações unitárias shortcut de refino do pacote *Refining Unit Operations* emitem ou consomem utilidades que são capturadas automaticamente durante a construção do inventário:

- **Consumidores de hidrogênio**: as unidades HDS e Hydrocracker informam o consumo de hidrogênio por meio de `Results.H2Consumption­KgPerS`. Esse consumo é adicionado como um item de inventário *Matéria-prima* com CAS 1333-74-0, o que permite atribuir a essas unidades a carga ambiental do berço ao portão da produção industrial de H$_2$.

- **Reatores endotérmicos com fornos**: o Catalytic Reformer, o Isomerization e o Delayed Coker informam a carga térmica do forno de carga por meio de `Results.HeaterDuty`. Essa carga é adicionada como um item de inventário *Heating* (aquecimento) e usa o fator de emissão de caldeira a gás natural.

- **Emissões diretas do regenerador do FCC**: o Fluid Catalytic Cracker queima o coque do catalisador regenerado. As emissões de CO$_2$ são calculadas a partir de $m_{\mathrm{coke}} \times 0.85 \times (44/12)$ (supondo que o coque tenha $\sim$<!-- -->85 % em massa de carbono) e as de SO$_2$ a partir de $m_{\mathrm{coke}} \times w_{\mathrm{S,coke}} \times (64/32)$. As duas são marcadas como itens *DirectEmission*.

- **Gás de cauda da Claus SRU**: supõe-se que a fração não recuperada do H$_2$S alimentado seja enviada à tocha, o que produz SO$_2$. O SO$_2$ do gás de cauda é calculado como $m_{\mathrm{H_2S}}(1 - \eta_{\mathrm{rec}}) \times (64/34)$.

- **Resfriamento do Alkylation e do Hydrocracker**: a carga térmica exotérmica da reação é tratada como uma demanda de utilidade de resfriamento (fator de emissão de torre de resfriamento de tiragem mecânica).

- **Bomba de circulação de amina**: a demanda de eletricidade é estimada em $\sim$<!-- -->2 kW/(L/s) da vazão de amina informada por `Results.AmineCirculationLPerS`.

- **Forno de cru da CDU Shortcut**: a carga térmica do forno é aproximada como $\sim$<!-- -->300 kJ/kg de carga de cru (uma demanda de calor típica de destilação atmosférica) e tratada como um item de utilidade de aquecimento.

- **Unidades passivas**: o Product Blender não contribui com energia nem com emissões e é ignorado.

###### Sensibilidade do inventário à composição PNA

Os itens de inventário de hidrogênio, coque e forno acima são calculados a partir dos resultados dos blocos de refino e, portanto, herdam qualquer modulação dos rendimentos subjacentes causada pela composição PNA (ver a subseção *PNA-Aware Yield Modulation* do capítulo Operações Unitárias de Refino). Em particular, uma carga rica em aromáticos no Hydrocracker ou no HDS aumenta `H2ConsumptionKgPerS` e, com ele, a carga de H$_2$ como matéria-prima, em relação a uma carga parafínica com a mesma vazão; uma carga rica em aromáticos no Coker ou no FCC aumenta o rendimento de coque e as emissões associadas do regenerador ou do manuseio do coque. Não é preciso fazer nenhuma configuração adicional: o inventário da LCA é reconstruído a partir dos `Results` atuais de cada bloco a cada execução.

###### Operações biológicas {#sec:lca_bio}

As seis operações unitárias bio/biotecnológicas são detectadas pelo nome da classe (independentemente de `ObjectType`, porque herdam das classes-base genéricas de reator / operação unitária) e encaminhadas a um tratador bio dedicado. As suas emissões e demandas de utilidades são capturadas da seguinte forma:

- **Biorreator** (*BioReactor*): a carga térmica líquida `Result_Q_duty_kW` (calculada a partir do balanço térmico metabólico e do modo térmico) é adicionada como um item *Heating* (aquecimento) ou *Resfriamento* (*Cooling*), conforme o sinal. Na fermentação aeróbia, costuma ser um item de resfriamento, porque a oxidação metabólica é exotérmica ($\sim$<!-- -->450 kJ/mol de O$_2$). A eletricidade de agitação/aeração é estimada em $\sim$<!-- -->1 kW/m$^3$ de volume útil (base de projeto padrão de biorreatores de tanque agitado).

- **Digestor Anaeróbio** (*Anaerobic Digester*): a carga de aquecimento para manter a temperatura de operação mesofílica ($\sim$<!-- -->35 °C) ou termofílica ($\sim$<!-- -->55 °C) é obtida de `Result_Q_duty_kW`. A saída de CO$_2$ biogênico (`Result_CO2_kgs`) é marcada como uma *DirectEmission* com CAS 124-38-9; o fator de caracterização biogênico é zero por convenção na ISO 14067, mas o fluxo é listado por transparência. A eletricidade de mistura é estimada em $\sim$<!-- -->0.2 kW/m$^3$.

- **Biomass Pretreatment**: a carga de aquecimento varia com a vazão mássica da alimentação por meio de uma energia específica própria de cada tecnologia (DiluteAcid 500 kJ/kg, SteamExplosion 1500 kJ/kg, Alkaline 300 kJ/kg, Organosolv 800 kJ/kg). O consumo de produtos químicos é adicionado como uma entrada *Matéria-prima* com o seu fator de emissão do berço ao portão a montante: 1 % em massa de H$_2$SO$_4$ para DiluteAcid (CAS 7664-93-9), 2 % em massa de NaOH para Alkaline (CAS 1310-73-2) ou 5 % de 0.5 kg/kg de reposição de etanol para Organosolv (CAS 64-17-5).

- **Lise Celular** (*Cell Lysis*): a eletricidade depende da tecnologia: o homogeneizador de alta pressão usa $0.0005 \times\mathrm{passes}\times
      p_{\mathrm{MPa}}$ kWh/kg (o que dá $\sim$<!-- -->0.08 kWh/kg com 2 passes e 80 MPa); o moinho de esferas, $\sim$<!-- -->0.1 kWh/kg; o ultrassom usa `Ultrasound_PowerDensity_WmL`, escalonado diretamente pela vazão; os modos químico, enzimático e osmótico têm energia direta desprezível.

- **Purificador de Biogás** (*Biogas Upgrader*): eletricidade e calor que dependem da tecnologia (por kg de biogás bruto):

  - *WaterScrubbing*: 0.25 kWh$_e$/kg, sem calor.

  - *Amina* (*Amine*): 0.15 kWh$_e$/kg + 0.6 kWh$_{\mathrm{th}}$/kg (regenerador).

  - *PSA*: 0.30 kWh$_e$/kg.

  - *MembraneSeparation*: 0.20 kWh$_e$/kg.

  A perda de CH$_4$ (de `CH4LossFraction`) é adicionada como uma *DirectEmission* com CAS 74-82-8 para capturar o seu impacto de GWP$_{100}$ = 28, que é o ponto crítico de uma LCA de purificação de biogás.

- **Pirólise Rápida CFB** (*CFB Fast Pyrolysis*): o LCI é dividido pelo modo de suprimento de areia (`SandMode`):

  - modo *Externo* (*External*): a carga térmica líquida da pirólise `Result_PyrolysisDuty_kW` é fornecida por uma fonte externa de calor (caldeira a gás natural ou areia como utilidade de alta temperatura) e é adicionada como um item *Heating*.

  - modo *InternalCharCombustor*: o reator é autotérmico, porque o char é queimado no local para regenerar a areia quente. O reator não consome calor externo, mas a combustão gera uma emissão direta de CO$_2$ biogênico estimada em $m_{\mathrm{CO_2}} = 3.12 \, m_{\mathrm{char}}$ (a partir de $m_{\mathrm{char}} = m_{\mathrm{biomass}} \times
            w_{\mathrm{char,yield}}$, supondo $\sim$<!-- -->85 % de carbono no char e conversão total em CO$_2$). O CO$_2$ biogênico tem um fator de caracterização igual a 0 na ISO 14067, mas é listado por transparência.

  Os dois modos compartilham a eletricidade do soprador do gás de arraste para a corrente de N$_2$ de fluidização ($\sim$<!-- -->0.05 kWh por kg de biomassa alimentada) e a eletricidade da elevação pneumática de areia ($\sim$<!-- -->0.02 kWh por kg de areia circulada, usando `Result_SandCirculation_kgps`). O reator também é coberto pela proteção contra dupla contagem.

Para evitar a dupla contagem, o verificador de emissões nas saídas de reatores do construtor do inventário ignora qualquer objeto cujo nome de classe corresponda a uma operação unitária bio; as emissões dessas operações já foram capturadas explicitamente acima.

##### Fase 3: Avaliação de Impacto do Ciclo de Vida (LCIA)

A LCIA aplica o método de ponto médio CML 2001 baseline . Para cada categoria de impacto $j$, o impacto total é calculado como:


<a id="eq:lcia"></a>

\[
I_j = \sum_{i} m_i \times \mathrm{CF}_{i,j}\tag{1}
\]


em que $m_i$ é a massa anual da substância $i$ (kg/ano) e $\mathrm{CF}_{i,j}$ é o fator de caracterização da substância $i$ na categoria de impacto $j$.

As sete categorias de impacto são:







| **Categoria** | **Abreviação** | **Unidade** | **Substância de referência** |
|:---|:---|:---|:---|
| Potencial de aquecimento global | GWP$_{100}$ | kg CO$_2$-eq | CO$_2$ ($\mathrm{CF}=1$) |
| Potencial de acidificação | AP | kg SO$_2$-eq | SO$_2$ ($\mathrm{CF}=1$) |
| Potencial de eutrofização | EP | kg PO$_4$-eq | PO$_4^{3-}$ |
| Potencial de depleção do ozônio | ODP | kg CFC-11-eq | CFC-11 ($\mathrm{CF}=1$) |
| Criação fotoquímica de ozônio | POCP | kg C$_2$H$_4$-eq | Etileno ($\mathrm{CF}=1$) |
| Potencial de toxicidade humana | HTP | kg DCB-eq | 1,4-Diclorobenzeno |
| Depleção abiótica (combustíveis fósseis) | ADP$_{\mathrm{fossil}}$ | MJ | Energia de combustíveis fósseis |



###### Potencial de aquecimento global

Os valores de GWP$_{100}$ seguem o IPCC AR5 : CO$_2 = 1$, CH$_4 = 28$, N$_2$O $= 265$, CFC-11 $= 4660$, CFC-12 $= 10200$, HCFC-22 $= 1760$, CO $= 1.57$.

###### Normalização para a unidade funcional

Os impactos anuais totais são normalizados para a unidade funcional:


<a id="eq:norm"></a>

\[
I_j^{\mathrm{FU}} = I_j \times \frac{m_{\mathrm{FU}}}{m_{\mathrm{product,annual}}}\tag{2}
\]


em que $m_{\mathrm{FU}}$ é a massa da unidade funcional (por exemplo, 1 kg) e $m_{\mathrm{product,annual}}$ é a produção anual total.

##### Fase 4: interpretação

O formulário de toda a planta fornece:

- **Análise de contribuição**: detalhamento, por operação unitária, de todas as categorias de impacto (GWP, AP, EP, ADP), com as contribuições percentuais e a identificação da categoria dominante.

- **Identificação de pontos críticos**: destaque automático dos 3 maiores contribuintes em *cada* categoria de impacto.

- **Sensibilidade à matriz elétrica**: o usuário pode mudar a região da matriz elétrica e executar novamente para avaliar o efeito nos resultados.

- **Interpretação assistida por IA**: análise especializada dos resultados, gerada por LLM, com recomendações de melhoria.

#### Normalização e ponderação {#sec:lca_normweight}

Os impactos caracterizados podem ser normalizados e agregados em uma pontuação única.

###### Normalização

Os impactos normalizados são calculados como:


<a id="eq:lca_norm"></a>

\[
I_j^{\mathrm{norm}} = \frac{I_j^{\mathrm{FU}}}{R_j}\tag{3}
\]


em que $R_j$ é o valor de referência mundial do CML 2001 para a categoria de impacto $j$ (total mundial, ano 2000):







| **Categoria** | **Valor de referência** | **Unidade**             |
|:--------------|:------------------------|:------------------------|
| GWP           | $4.22 \times 10^{13}$ | kgCO$_2$-eq/ano       |
| AP            | $2.39 \times 10^{11}$ | kgSO$_2$-eq/ano       |
| EP            | $1.58 \times 10^{11}$ | kgPO$_4$-eq/ano       |
| ODP           | $2.27 \times 10^{8}$  | kgCFC-11-eq/ano         |
| POCP          | $3.68 \times 10^{10}$ | kgC$_2$H$_4$-eq/ano |
| HTP           | $2.58 \times 10^{12}$ | kgDCB-eq/ano            |
| ADP           | $3.80 \times 10^{14}$ | MJ/ano                  |



###### Ponderação

A pontuação única ponderada é:


<a id="eq:lca_single"></a>

\[
S = \sum_j I_j^{\mathrm{norm}} \times \frac{w_j}{100}\tag{4}
\]


em que $w_j$ é o peso (%) atribuído pelo usuário à categoria $j$. Os pesos padrão são: GWP = 30, HTP = 20, AP/EP/ODP/POCP/ADP = 10 cada. Os pesos podem ser editados na aba Normalização e ponderação (*Normalization and weighting*), são salvos com o estudo, e **Pesos padrão** (*Default weights*) os restaura.

#### Fronteira do sistema {#sec:lca_boundary}

Há duas opções de fronteira disponíveis :

###### Do berço ao portão

Inclui a carga ambiental da produção de todas as matérias-primas (impactos a montante, do banco de dados de fatores de emissão) mais os impactos do processo no local (utilidades, emissões diretas).

###### Do portão ao portão

Inclui apenas os impactos do processo no local. Os impactos a montante das matérias-primas são excluídos; os fluxos de matérias-primas continuam listados no inventário para fins de balanço de massa, mas a sua carga ambiental é zero.

#### Banco de dados de fatores de caracterização

O banco de dados embutido de fatores de caracterização contém fatores de ponto médio CML 2001 baseline para 15 substâncias comuns de emissão direta (para o compartimento ar). Entre as principais entradas estão:







| **Substância** | **GWP** | **AP** | **EP** | **ODP** | **POCP** |
|:---------------|:-------:|:------:|:------:|:-------:|:--------:|
| CO$_2$       |   1.0   |   —    |   —    |    —    |  0.006   |
| CH$_4$       |   28    |   —    |   —    |    —    |  0.006   |
| N$_2$O       |   265   |   —    |   —    |  0.017  |    —     |
| SO$_2$       |    —    |  1.0   |   —    |    —    |  0.048   |
| NO$_x$       |    —    |  0.7   |  0.13  |    —    |  0.028   |
| NH$_3$       |    —    |  1.88  |  0.35  |    —    |    —     |



#### Banco de dados de matrizes elétricas

Os valores de intensidade de carbono (kg CO$_2$-eq/kWh) são fornecidos para 20 regiões, com base em dados da IEA e de redes nacionais :







| **Região**     | **kg CO$_2$/kWh** | **Região**  | **kg CO$_2$/kWh** |
|:---------------|:-------------------:|:------------|:-------------------:|
| Média mundial  |        0.475        | França      |        0.052        |
| Estados Unidos |        0.386        | Reino Unido |        0.193        |
| União Europeia |        0.231        | Noruega     |        0.017        |
| China          |        0.555        | Suécia      |        0.013        |
| Índia          |        0.708        | Brasil      |        0.074        |



#### Interface do usuário {#sec:lca_ui}

A LCA de toda a planta é aberta pelo menu **Análise** (*Flowsheet Analysis*) da janela do fluxograma na interface clássica, e pelo menu **Ferramentas** (*Tools*) na interface multiplataforma, em **Avaliação do Ciclo de Vida $\rightarrow$ Avaliação do Ciclo de Vida de Toda a Planta** (*Life Cycle Assessment*, *Plant-Wide Life Cycle Assessment*). A janela segue o layout da janela da TEA (§[Interface do usuário](18-analise-tecnoeconomica-tea.md#sec:tea_ui)):

- **Painel esquerdo**: **Carregar caso...** (*Load case...*) e **Salvar caso...** (*Save case...*) no topo; nome e descrição do estudo, corrente de produto (ou o produto principal, detectado automaticamente), quantidade da unidade funcional, fronteira do sistema (do berço ao portão ou do portão ao portão), método de alocação, região da matriz elétrica, horas de operação por ano, alíquota do imposto sobre carbono e opções de inclusão (emissões a montante, diretas, de utilidades); **Executar** (*Run*) e **Exportar CSV...** (*Export CSV...*) na parte de baixo, sobre uma linha de status que mostra a unidade funcional e a produção anual.

- **Painel direito**: as sete categorias de impacto por unidade funcional e por ano, e a pontuação única, no topo; abaixo de um divisor, as abas listadas a seguir.

<!-- -->

- **Inventário** (*Inventory*): todos os fluxos de matéria e de energia que atravessam a fronteira, com vazões, quantidades anuais, operações unitárias de origem e a indicação de que um fator de emissão foi associado ou não, e uma contagem de cada tipo de fluxo.

- **Contribuição** (*Contribution*): impactos por operação unitária nas sete categorias, com a participação na categoria escolhida acima do gráfico e a categoria dominante. O gráfico mostra os doze maiores contribuintes e soma o restante em uma única barra (Figura [1](#fig:lca_contribution)).

- **Pontos críticos** (*Hotspots*): os 3 maiores contribuintes por categoria de impacto.

- **Normalização e ponderação** (*Normalization and weighting*): pontuações normalizadas com as referências mundiais do CML 2001, com pesos editáveis por categoria e a pontuação única agregada (ver §[Normalização e ponderação](#sec:lca_normweight)). Um peso editado atualiza a pontuação imediatamente; **Pesos padrão** (*Default weights*) restaura os valores padrão.

- **Relatório** (*Report*): a avaliação completa em um único documento (resultados de impacto, análise de contribuição, pontos críticos por categoria, inventário do ciclo de vida completo e resultados de normalização/ponderação). **Copiar relatório** (*Copy report*) copia o relatório para a área de transferência em Markdown.



<a id="fig:lca_contribution"></a>
![A janela Avaliação do Ciclo de Vida (<em>Life Cycle Assessment</em>) da interface clássica: impactos por unidade funcional no topo e a aba Contribuição (<em>Contribution</em>) abaixo.](images/screens_tealca/lca_contribution.png)

*Figura 1: A janela Avaliação do Ciclo de Vida (<em>Life Cycle Assessment</em>) da interface clássica: impactos por unidade funcional no topo e a aba Contribuição (<em>Contribution</em>) abaixo.*





<a id="fig:lca_norm"></a>
![A aba Normalização e ponderação (<em>Normalization and weighting</em>).](images/screens_tealca/lca_normalization_and_weighting.png)

*Figura 2: A aba Normalização e ponderação (<em>Normalization and weighting</em>).*



##### Arquivos de caso

O estudo (nome, descrição, configurações e pesos) é armazenado no fluxograma e salvo com ele; quando a janela é aberta em um fluxograma que contém um estudo, a avaliação é executada automaticamente. **Salvar caso...** (*Save case...*) e **Carregar caso...** (*Load case...*) gravam e leem o mesmo estudo como um arquivo `.dwlca`.

##### Análise assistida por IA

O botão “Analisar com IA” (*Analyze with AI*) da aba Relatório (*Report*) envia o relatório completo ao assistente de IA do DWSIM, que fornece análises especializadas sobre os principais pontos críticos ambientais, oportunidades de melhoria, comparação com valores típicos, avaliação da qualidade dos dados e recomendações priorizadas. A resposta da IA é transmitida em tempo real e acrescentada ao relatório.

##### Exportação para CSV

O botão “Exportar CSV...” (*Export CSV...*) exporta a análise completa para um arquivo separado por ponto e vírgula que contém os resultados de impacto, o inventário do ciclo de vida, o detalhamento por operação unitária e a tabela de normalização e ponderação.

##### Relatório da simulação

Quando o fluxograma tem uma avaliação do ciclo de vida salva e a assinatura é Premium+, a janela Relatório (*Report*) do menu Resultados (*Results*) oferece a seção **Avaliação do Ciclo de Vida** (*Life Cycle Assessment*). Ela escreve as categorias de impacto por unidade funcional e por ano, a contribuição de cada operação unitária para uma categoria que você escolher, com o seu gráfico, os pontos críticos, o inventário do ciclo de vida e a normalização e ponderação. As opções da seção omitem as partes que você não quer. A seção calcula a avaliação novamente a partir do caso salvo e deixa o fluxograma como estava.

##### Interface multiplataforma

A interface multiplataforma tem a mesma janela e as mesmas entradas, abas e gráfico (Figura [3](#fig:lca_av)). A sua aba Relatório (*Report*) mostra o relatório como texto Markdown.



<a id="fig:lca_av"></a>
![A janela Avaliação do Ciclo de Vida (<em>Life Cycle Assessment</em>) da interface multiplataforma.](images/screens_tealca/av_lca_contribution.png)

*Figura 3: A janela Avaliação do Ciclo de Vida (<em>Life Cycle Assessment</em>) da interface multiplataforma.*



#### Chaves de ExtraProperties

Os resultados da LCA por equipamento são armazenados em `ExtraProperties` de cada operação unitária, com as chaves a seguir:







| **Chave** | **Descrição** |
|:---|:---|
| `LCA_{Tag}_GWP_kgCO2eq` | Potencial de aquecimento global (kg CO$_2$-eq/ano) |
| `LCA_{Tag}_AP_kgSO2eq` | Potencial de acidificação (kg SO$_2$-eq/ano) |
| `LCA_{Tag}_EP_kgPO4eq` | Potencial de eutrofização (kg PO$_4$-eq/ano) |
| `LCA_{Tag}_ODP_kgCFC11eq` | Potencial de depleção do ozônio (kg CFC-11-eq/ano) |
| `LCA_{Tag}_POCP_kgC2H4eq` | Criação fotoquímica de ozônio (kg C$_2$H$_4$-eq/ano) |
| `LCA_{Tag}_HTP_kgDCBeq` | Potencial de toxicidade humana (kg DCB-eq/ano) |
| `LCA_{Tag}_ADP_MJ` | Depleção abiótica, fóssil (MJ/ano) |
| `LCA_{Tag}_DominantCategory` | Nome da categoria de impacto dominante |
| `LCA_{Tag}_MarkdownReport` | Relatório de impacto por equipamento (Markdown) |



###### Resultados de toda a planta

Quando a análise de toda a planta ou a API é executada, as chaves a seguir são armazenadas em `ExtraProperties` *do próprio fluxograma*:









#### API programática {#sec:lca_api}

A classe estática `LCAApi` fornece uma interface programática para executar uma avaliação do ciclo de vida completa a partir de código.

##### Uso básico

    using DWSIM.Extensions.LifeCycleAssessment;

    // Run LCA with default settings
    LCAApiResult result = LCAApi.Analyze(flowsheet);

    // Access key impacts (per functional unit)
    double gwp = result.GWP;   // kg CO2-eq per FU
    double ap  = result.AP;    // kg SO2-eq per FU
    double ep  = result.EP;    // kg PO4-eq per FU

    // Access annual totals
    double gwpAnnual = result.GWP_Annual;

    // Identify hotspots
    foreach (string hotspot in result.Hotspots)
        Console.WriteLine($"Hotspot: {hotspot}");

    // Get the full Markdown report
    string report = result.MarkdownReport;

##### Configurações personalizadas

    var settings = new LCASettings
    {
        SystemBoundary = SystemBoundaryType.CradleToGate,
        ElectricityGridRegion = "European Union",
        OperatingHoursPerYear = 8000,
        IncludeUpstreamEmissions = true,
        IncludeDirectEmissions = true,
        IncludeUtilityEmissions = true
    };
    LCAApiResult result = LCAApi.Analyze(flowsheet, settings);

##### Estrutura do resultado

A classe `LCAApiResult` contém:

- **Escopo**: `FunctionalUnit` (texto de descrição), `AnnualProductionFU` (produção anual em unidades funcionais).

- **Impactos por UF**: `GWP`, `AP`, `EP`, `ODP`, `POCP`, `HTP`, `ADP`.

- **Impactos anuais**: `GWP_Annual`, `AP_Annual`, `EP_Annual`, `ODP_Annual`, `POCP_Annual`, `HTP_Annual`, `ADP_Annual`.

- **Detalhamento**: `Impacts`, `Contributions`, `Hotspots` (nomes dos 3 maiores contribuintes).

- **Inventário**: `InventorySummary` (contagens por tipo de fluxo) e `Inventory` (lista completa dos itens do inventário).

- **Relatório**: `MarkdownReport`, a análise completa em formato Markdown.

A API armazena automaticamente todos os resultados em `ExtraProperties` do fluxograma (ver a tabela acima), o que os torna acessíveis a outras extensões, a scripts e ao assistente de IA do DWSIM.

