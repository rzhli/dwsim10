# Visão geral

As ferramentas de efluentes modelam estações de tratamento municipais e industriais: a caracterização do afluente, o processo de lodo ativado com remoção de nitrogênio e fósforo, os decantadores, a linha de lodo com o digestor anaeróbio, os reatores UASB e o pós-tratamento que a maioria das estações de esgoto brasileiras usa, o pré-tratamento físico-químico de efluentes industriais e o polimento e a desinfecção do efluente. Elas fazem parte da edição Patreon, para membros Premium, nas interfaces Clássica e Multiplataforma:

- sessenta e três **componentes de efluentes**: as frações dos modelos da IWA, as espécies de nitrogênio do modelo de N2O e os íons e sólidos da físico-química de toda a planta;

- o utilitário **Análise de Correntes de Efluentes** (*Wastewater Stream Analysis*);

- trinta operações unitárias: **Afluente de Águas Residuárias** (*Wastewater Influent*), **Biorreator de Lodo Ativado** (*Activated Sludge Bioreactor*), **Decantador Secundário** (*Secondary Clarifier*), **Decantador Primário** (*Primary Clarifier*), **Adensador de Lodo** (*Sludge Thickener*), **Desaguamento de Lodo** (*Sludge Dewatering*), **Digestor de Lodo (ADM1)** (*Sludge Digester (ADM1)*), **Reator UASB** (*UASB Reactor*), **Filtro Biológico Percolador** (*Trickling Filter*), **Lagoa de Estabilização** (*Stabilization Pond*), **Separador Água-Óleo API** (*API Oil-Water Separator*), **Flotação por Ar Dissolvido** (*Dissolved Air Flotation*), **Dosagem Química** (*Chemical Dosing*), **Neutralização de pH** (*pH Neutralization*), **Tanque de Equalização** (*Equalization Tank*), **Filtro Terciário** (*Tertiary Filter*), **Contato com Cloro** (*Chlorine Contact*), **Desinfecção UV** (*UV Disinfection*), **Reator de Biofilme de Leito Móvel** (*Moving Bed Biofilm Reactor*), **Reator de Biofilme Aerado por Membrana** (*Membrane Aerated Biofilm Reactor*), **Reator em Batelada Sequencial** (*Sequencing Batch Reactor*), **Reator de Desamonificação** (*Deammonification Reactor*), **Reator de Precipitação Química** (*Chemical Precipitation Reactor*), **Sensor de Águas Residuárias** (*Wastewater Sensor*), **Monitor de Qualidade do Efluente** (*Effluent Quality Monitor*), **Gasômetro de Biogás** (*Biogas Holder*), **Motor de Cogeração a Biogás** (*Biogas CHP Engine*), **Caldeira a Biogás** (*Biogas Boiler*), **Tocha de Biogás** (*Biogas Flare*) e o **Projetista de Lodo Ativado** (*Activated Sludge Designer*);

- o utilitário **Incerteza e Calibração** (*Uncertainty and Calibration*);

- as linhas de efluentes da Análise Tecnoeconômica (*Techno-Economic Analysis*) e da Avaliação do Ciclo de Vida (*Life Cycle Assessment*);

- dezessete estações de tratamento na Biblioteca de Casos (*Case Library*) e quatro processos no assistente de simulação.

Os blocos ficam em *Água e Eletrólitos* (*Water and Electrolytes*) e *Bioprocessos* (*Bioprocess*) na paleta. Todos os blocos também funcionam no modo dinâmico do DWSIM (Seção [§](214-modo-dinamico.md#sec:ww-dynamic)).

#### Componentes e correntes

Os componentes de efluentes vêm na pasta de componentes adicionais com a etiqueta *Wastewater*. Cada um é uma fração dos modelos de lodo ativado da IWA (ASM1, ASM2d), das interfaces do digestor do BSM2 ou da desinfecção, e a sua massa segue a base que um laboratório informa, para que uma corrente seja lida diretamente em mg/L:







| Frações | Base | Tipo |
|:---|:---|:---|
| Inertes solúveis, substrato fermentável, ácidos graxos voláteis | g DQO | solutos |
| Inertes particulados, substrato lentamente biodegradável, heterotróficas, autotróficas, organismos acumuladores de fósforo, PHA, produtos do decaimento | g DQO | sempre sólidos |
| Amônio, nitrato, $\ce{N2}$ dissolvido, N orgânico solúvel e particulado | g N | solutos ou sólido |
| Ortofosfato, polifosfato | g P | soluto, sólido |
| Alcalinidade | g $\ce{HCO3-}$ | soluto |
| Carbono inorgânico | g C | soluto |
| Oxigênio dissolvido, metano dissolvido | g $\ce{O2}$, g DQO | solutos |
| Sulfato, sulfeto | g S | solutos |
| Hidróxido metálico e fosfato metálico (ASM2d), sólidos inorgânicos | massa física | sempre sólidos |
| Coliformes fecais | $10^{12}$ organismos por g | soluto |
| Nitrito, NO e $\ce{N2O}$ dissolvidos, hidroxilamina | g N | solutos |
| Bactérias oxidantes de amônia e de nitrito, bactérias anammox | g DQO | sempre sólidos |
| Cálcio, magnésio, potássio, sódio, cloreto, ferro, alumínio | g do elemento | solutos |
| Treze minerais, óxidos férricos hidratados, enxofre elementar | g de mineral, g Fe, g S | sempre sólidos |



Os solutos têm uma pressão de vapor desprezível, por isso permanecem na água. Os casos usam NRTL ou a lei de Raoult para a água e os gases, porque o Peng-Robinson acrescentaria cerca de 1.6 % ao calor de uma corrente por meio da sua entalpia de líquido. Os blocos leem a concentração de uma fração como a sua vazão mássica dividida pela vazão volumétrica da corrente, $C = \dot m/Q$.

#### Análise de Correntes de Efluentes

*Utilitários \> Ferramentas de Efluentes \> Análise de Correntes de Efluentes* (*Utilities \> Wastewater Tools \> Wastewater Stream Analysis*) dá as grandezas de uma estação de tratamento para qualquer corrente: DQO e DQO solúvel, DBO$_5$ (pelas fórmulas do BSM para o afluente e o efluente, ou como uma fração da DQO biodegradável), NTK, nitrogênio total, amônia e nitrato, fósforo total e fosfato, SST e SSV, alcalinidade em mg $\ce{CaCO3}$/L, o pH de carbonatos e os coliformes fecais. Ela compara a corrente com os Artigos 16 e 21 da Resolução CONAMA 430/2011 e com os limites de efluente do BSM1.

