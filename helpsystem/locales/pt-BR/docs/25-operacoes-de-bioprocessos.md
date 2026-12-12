# Operações de bioprocessos

Esta seção reúne as operações unitárias voltadas a bioprocessos que foram adicionadas ao DWSIM para apoiar fluxos de trabalho de biorrefinaria, fermentação e produtos biológicos. Em conjunto, elas permitem modelar de ponta a ponta três trens de processo representativos: (i) etanol de segunda geração / combustível sustentável de aviação (Pré-tratamento → Hidrólise Enzimática (*Enzymatic Hydrolysis*) → Fermentação → Centrífuga → UF/DF → Destilação); (ii) fabricação de proteínas recombinantes e enzimas (Fermentação → Centrífuga → Lise → UF/DF → Cromatografia → Cristalização); e (iii) gás natural renovável (Digestor Anaeróbio (*Anaerobic Digester*) → Purificador de Biogás (*Biogas Upgrader*)). As unidades reativas compartilham um modelo comum de Balanço Térmico (*Thermal Balance*) (Isotérmico / Adiabático / Temperatura de Saída Definida) e publicam a carga térmica líquida na corrente de energia Carga Térmica (*Heat Duty*) conectada.

#### Pré-tratamento de biomassa

###### Visão geral {#visão-geral-25-.unnumbered}

O bloco Pré-tratamento (*Pretreatment*) converte uma suspensão lignocelulósica (celulose + hemicelulose + lignina) em uma suspensão pré-tratada adequada para a hidrólise enzimática a jusante ou para a fermentação direta. Quatro tecnologias podem ser selecionadas pelo parâmetro **Tecnologia** (*Technology*): Ácido Diluído (*Dilute Acid*), Explosão a Vapor (*Steam Explosion*), Alcalino (*Alkaline*) e Organosolv. Quando você seleciona uma delas, o modelo carrega um conjunto típico de frações de conversão que o usuário pode alterar.

###### Reações e estequiometria {#reações-e-estequiometria-.unnumbered}

- **Celulose → Glicose** (hidrólise): $(C_{6}H_{10}O_{5})_{n}+n\,H_{2}O\rightarrow n\,C_{6}H_{12}O_{6}$ , 1.111 g de glicose por g de celulose consumida.

- **Glicose → HMF** (desidratação): C $_{6}$ H $_{12}$ O $_{6}\rightarrow$ C $_{6}$ H $_{6}$ O $_{3}+3\,H_{2}O$ , um inibidor furânico.

- **Hemicelulose → Xilose**: $(C_{5}H_{8}O_{4})_{n}+n\,H_{2}O\rightarrow n\,C_{5}H_{10}O_{5}$ , 1.136 g de xilose por g de xilana.

- **Xilose → Furfural**: C $_{5}$ H $_{10}$ O $_{5}\rightarrow$ C $_{5}$ H $_{4}$ O $_{2}+3\,H_{2}O$ .

- **Liberação de ácido acético**: proporcional à hemicelulose consumida, por meio do parâmetro Acetic Acid Yield on Hemi (padrão 0.12 g/g).

- **Solubilização da lignina**: uma fração da lignina definida pelo usuário é convertida no pseudocomponente lignina solúvel (Soluble Lignin).

###### Portas {#portas-2-.unnumbered}

- **Biomass Slurry (entrada)**: lignocelulose suspensa em água.

- **Pretreated Slurry (saída)**: açúcares, inibidores, sólidos residuais e lignina solúvel.

###### Parâmetros de entrada {#parâmetros-de-entrada-14-.unnumbered}

- **Geral** (*General*): Tecnologia, Gravidade log R $_{0}$ , Tempo de Residência (*Residence Time*), Solids Loading e, opcionalmente, Temperatura de Saída (*Outlet Temperature*).

- **Compound Roles**: Celulose, Hemicelulose, Lignina, Glicose, Xilose, HMF, Furfural, Ácido Acético, Água, Soluble Lignin.

- **Conversion Fractions** (0–1): Celulose → Glicose, Glicose → HMF, Hemicelulose → Xilose, Xilose → Furfural, Solubilização da Lignina (*Lignin Solubilization*), Acetic Acid Yield on Hemi.

###### Resultados {#resultados-8-.unnumbered}

- Vazões mássicas (kg/s) de celulose e hemicelulose consumidas, de lignina solubilizada e de glicose, xilose, HMF, furfural e ácido acético produzidos.

###### Observações práticas {#observações-práticas-.unnumbered}

- As frações de conversão do pré-tratamento dependem da tecnologia selecionada; os conjuntos predefinidos Alcalino e Organosolv favorecem a remoção da lignina em relação à liberação de açúcares, enquanto o Ácido Diluído maximiza a recuperação de xilose (à custa de mais furfural).

- Um baixo rendimento de HMF e furfural é desejável, porque esses inibidores suprimem o crescimento microbiano a jusante; eles são informados explicitamente para que o modelo do fermentador possa considerá-los (por exemplo, por meio de uma expressão cinética UserScript no Biorreator).

#### Biorreator (*Bioreactor*)

###### Visão geral {#visão-geral-26-.unnumbered}

O Biorreator modela um sistema de cultura microbiana em que a biomassa (células) cresce sobre um substrato limitante e, opcionalmente, produz um ou mais produtos metabólicos. Ao contrário dos reatores químicos descritos acima, o Biorreator não usa as reações definidas no Gerenciador de Reações (*Reactions Manager*) do fluxograma. Em vez disso, ele usa expressões cinéticas da família de Monod junto com funções de componentes selecionadas pelo usuário (biomassa, substrato, produto, O $_{2}$ , CO $_{2}$ , fonte de N, água) para calcular o crescimento celular, o consumo de substrato, a formação de produto e, em culturas aeróbias, o consumo de oxigênio e a produção de dióxido de carbono.

O Biorreator tem três modos de operação:

- **Contínuo** (*Continuous*): quimiostato em estado estacionário com vazões constantes de alimentação e de saída do caldo.

- **Batelada** (*Batch*): representa um reator descontínuo em batelada como um estado estacionário médio por ciclo para o fluxograma ao redor. Os balanços microbianos são integrados a partir das concentrações de substrato e biomassa na entrada ao longo da *Duração da Batelada* (*Batch Duration*) $t_{b}$ especificada pelo usuário; as concentrações finais $S(t_{b}),\,X(t_{b}),\,P(t_{b})$ são escritas na saída do caldo, e a vazão volumétrica equivalente vista pelo fluxograma é $Q_{eff}=V/t_{b}$ (uma carga de volume V processada a cada $t_{b}$ segundos). As vazões mássicas da corrente de entrada são escaladas por $Q_{eff}/Q_{in}$ para que a entrada média por ciclo corresponda a $Q_{eff}$ ; um aviso é emitido quando $Q_{in}$ da corrente a montante difere de $V/t_{b}$ em mais de 5%.

- **Batelada Alimentada** (*Fed-Batch*): neste modelo simplificado, usa a mesma representação em estado estacionário médio por ciclo da Batelada: o reator recebe substrato continuamente, enche até o volume útil $V$ ao longo de $t_{b}$ e é descarregado no final. A vazão equivalente vista pelo fluxograma é novamente $Q_{eff}=V/t_{b}$ . Um tratamento rigoroso com volume crescente (com diluição das concentrações) ainda não foi implementado.

###### Modelos cinéticos {#modelos-cinéticos-.unnumbered}

A taxa específica de crescimento $\mu$ (1/h) pode ser descrita por uma das seguintes expressões:

- **Monod**: $\mu=\mu_{max}\,S/(K_{s}+S)$ .

- **Contois**: $\mu=\mu_{max}\,S/(K_{s}\,X+S)$ , em que a constante de saturação é proporcional à concentração de biomassa; é útil para culturas densas.

- **Moser**: $\mu=\mu_{max}\,S^{n}/(K_{s}+S^{n})$ , uma generalização do modelo de Monod com o expoente $n$ .

- **Haldane**: $\mu=\mu_{max}\,S/(K_{s}+S+S^{2}/K_{i})$ , que inclui a inibição pelo substrato por meio de $K_{i}$ .

- **Script do Usuário** (*User Script*): avalia um script IronPython em cada passo de integração; o script recebe os valores atuais de $X$ , $S$ , $P$ , $T$ , $p$ e deve retornar a taxa específica de crescimento $\mu$ (1/s). Isso permite usar modelos arbitrários (Luedeking–Piret, Andrews, limitação por vários substratos etc.). As seguintes variáveis Python estão disponíveis no escopo do script:

- `S`: concentração de substrato (g/L)

- `X`: concentração de biomassa (g/L)

- `Px`: concentração de produto (g/L)

- `T`: temperatura (K)

- `P`: pressão (Pa)

- `mu_max`: taxa específica máxima de crescimento (1/s)

- `Ks`: constante de saturação (g/L)

- `Ki`: constante de inibição (g/L)

- `reactor`: referência ao objeto Biorreator

- `Flowsheet`: referência ao objeto do fluxograma

O script deve atribuir à variável `mu` a taxa específica de crescimento calculada, em 1/s.

###### Balanços de massa {#balanços-de-massa-.unnumbered}

O modelo não estruturado integra o seguinte sistema de EDOs:



\[
\begin{align*}
\frac{dX}{dt} & =\mu X-k_{d}X-\frac{F_{out}}{V}X\\
\frac{dS}{dt} & =-\frac{\mu X}{Y_{x/s}}-m_{s}X+\frac{F_{in}}{V}\bigl(S_{in}-S\bigr)\\
\frac{dP}{dt} & =Y_{p/s}\frac{\mu X}{Y_{x/s}}-\frac{F_{out}}{V}P
\end{align*}
\]


em que $X$ , $S$ e $P$ são as concentrações de biomassa, substrato e produto (g/L), $Y_{x/s}$ e $Y_{p/s}$ são coeficientes de rendimento (g/g), $m_{s}$ é o coeficiente de manutenção (g/g/h), $k_{d}$ é a taxa de morte endógena (1/h) e $V$ é o volume útil (m $^{3}$ ).

###### Operação aeróbia e troca gasosa {#operação-aeróbia-e-troca-gasosa-.unnumbered}

Quando a opção **Aeróbio** (*Aerobic*) está ativada, o Biorreator fecha automaticamente o balanço elementar (C/H/O/N) da estequiometria de crescimento com as fórmulas dos componentes atribuídos para biomassa, substrato, oxigênio, dióxido de carbono, fonte de nitrogênio e água. A reação de crescimento é escrita na forma generalizada



\[
\mathrm{Substrate}+a\,\mathrm{O_{2}}+b\,\mathrm{NH_{3}}\;\longrightarrow\;Y_{x/s}\,\mathrm{Biomass}+Y_{p/s}\,\mathrm{Product}+c\,\mathrm{CO_{2}}+d\,\mathrm{H_{2}O}
\]


e os coeficientes $a$ , $b$ , $c$ , $d$ são obtidos dos quatro balanços elementares. A partir deles, o modelo informa:

- **Taxa de consumo de oxigênio (OUR)**, g O $_{2}$ /L/h

- **Taxa de produção de dióxido de carbono (CER)**, g CO $_{2}$ /L/h

- **Quociente respiratório** $RQ=CER/OUR$ (mol/mol)

O coeficiente volumétrico de transferência de oxigênio $k_{L}a$ (1/h) é usado para verificar se a OUR especificada pode ser mantida com a saturação de oxigênio dissolvido assumida; se não puder, a taxa de crescimento é limitada pela transferência máxima de oxigênio.

###### Operação anaeróbia {#operação-anaeróbia-.unnumbered}

Quando a opção **Aeróbio** está desativada, o consumo de oxigênio é forçado a zero e o balanço elementar é resolvido na forma fermentativa: com $a=0$ , o balanço de oxigênio fecha pelo coeficiente da água $d$ , que pode ficar negativo quando o substrato está mais oxidado do que o necessário para fornecer o conjunto assumido de CO $_{2}$ , biomassa e produto (isto é, há consumo líquido de água, como na equação de Buswell). O balanço de hidrogênio deixa de ser imposto estritamente, porque o hidrogênio sai do reator implicitamente na forma de produtos reduzidos que não são modelados (H $_{2}$ , ácidos graxos voláteis, álcoois); para manter o balanço fechado, o usuário deve configurar o componente **Produto** (*Product*) e o rendimento **Y $_{p/s}$** de forma consistente com a fermentação pretendida (por exemplo, etanol com Y $_{p/s}\approx0.51$ g/g para glicose). No modo anaeróbio, o termo de calor metabólico é zerado, porque a maior parte da entalpia de combustão é levada pelos produtos reduzidos.

###### Correntes de saída {#correntes-de-saída-.unnumbered}

O Biorreator tem duas saídas de matéria:

- **Broth Outlet** (porta 0, lateral): leva a fase líquida principal, com o substrato residual, a biomassa, o produto, a água e a fonte de nitrogênio dissolvida.

- **Offgas Outlet** (porta 1, topo): leva as espécies voláteis, ou seja, o CO $_{2}$ produzido pelo metabolismo e, no modo aeróbio, o oxigênio que não foi consumido. A porta de gás de exaustão é opcional; se nenhuma corrente estiver conectada, esses componentes permanecem no dicionário do caldo, mas não são escritos a jusante.

###### Balanço térmico {#balanço-térmico-.unnumbered}

As fermentações são exotérmicas: em culturas aeróbias, a liberação de calor metabólico está fortemente ligada à taxa de consumo de oxigênio (OUR). O Biorreator estima o calor metabólico pela correlação de Cooney-Wang-Mateles,



\[
\dot{Q}_{met}=\Delta H_{O_{2}}\cdot\dot{n}_{O_{2},\,consumed}\quad\mathrm{with}\quad\Delta H_{O_{2}}\approx460\;\mathrm{kJ/mol\,O_{2}}
\]


em que $\dot{n}_{O_{2}}$ é a taxa molar de consumo de oxigênio obtida na etapa do balanço elementar. O calor específico por mol de O $_{2}$ é um dado do usuário (padrão 460 kJ/mol). Em culturas anaeróbias, o termo de calor metabólico é zerado, porque a maior parte da entalpia de combustão sai do reator nos produtos reduzidos (etanol, lactato etc.).

Há três modos térmicos disponíveis no parâmetro **Modo Térmico** (*Thermal Mode*):

- **Isotérmico** (*Isothermal*): a temperatura do caldo é mantida igual à temperatura de entrada, e a carga líquida necessária é informada como resfriamento ( $\dot{Q}_{duty}$ negativo). Este é o modo padrão e o modo de operação industrial mais comum.

- **Adiabático** (*Adiabatic*): nenhuma carga externa é aplicada; o calor metabólico eleva a temperatura de saída de acordo com $\Delta T=\dot{Q}_{met}/(\dot{m}\,c_{p})$ na operação contínua, ou com $\Delta T=\dot{Q}_{met}\tau/(m_{holdup}\,c_{p})$ em batelada e batelada alimentada.

- **Temperatura de Saída Definida** (*Defined Outlet Temperature*): o usuário impõe a temperatura de saída, e o Biorreator calcula de volta a carga térmica líquida a partir do balanço de entalpia $\dot{m}\,c_{p}(T_{out}-T_{in})=\dot{Q}_{met}+\dot{Q}_{duty}$ .

Em todos os modos, a $\dot{Q}_{duty}$ calculada (kW, positiva = aquecimento, negativa = resfriamento) é publicada pela corrente de energia **Carga Térmica** (*Heat Duty*) conectada.

###### Componentes e o Criador de Compostos de Biomassa {#componentes-e-o-criador-de-compostos-de-biomassa-.unnumbered}

A biomassa é tratada como um componente comum do DWSIM, com uma fórmula elementar definida pelo usuário (normalmente C $_{a}$ H $_{b}$ O $_{c}$ N $_{d}$ , por exemplo, CH $_{1.8}$ O $_{0.5}$ N $_{0.2}$ para uma célula seca representativa). Um formulário auxiliar, o *Criador de Compostos de Biomassa* (*Biomass Compound Creator*), está disponível entre as ferramentas do banco de dados de componentes: o usuário informa a fórmula, a massa molar por C e alguns valores cinéticos padrão, e a ferramenta gera uma definição de componente em JSON (que inclui uma estimativa do calor de formação no estilo de Heijnen). O componente gerado mantém uma temperatura crítica de 8000 K, de modo que ele nunca vaporiza, e obtém a sua pressão crítica do volume molar a uma massa específica de líquido de 1100 kg/m $^{3}$ , o que dá a uma equação de estado cúbica (Peng-Robinson, SRK) um covolume do tamanho da molécula. Assim, uma suspensão que contém esses componentes permanece líquida com esses pacotes.

Um pequeno banco de dados de microrganismos comuns acompanha o DWSIM, e eles podem ser adicionados a uma simulação como qualquer componente comum: *Escherichia coli*, *Saccharomyces cerevisiae* (levedura de panificação), *Pichia pastoris* (Komagataella phaffii), *CHO* (células de mamífero), *Microalgae* fotossintéticas genéricas, *Activated Sludge* de cultura mista e um marcador genérico *Biomass* (CH $_{1.8}$ O $_{0.5}$ N $_{0.2}$ ).

###### Portas {#portas-3-.unnumbered}

O Biorreator tem duas correntes de entrada e duas de saída:

- **Inlet (Feed)**: alimentação líquida (substrato, inóculo, nutrientes, água).

- **Sparger Gas Inlet (Optional)**: alimentação de gás (normalmente ar) para culturas aeróbias; fornece O $_{2}$ e arrasta o CO $_{2}$ .

- **Broth Outlet**: saída de líquido com o substrato residual, a biomassa e os produtos.

- **Offgas Outlet**: saída de gás com o CO $_{2}$ , o O $_{2}$ que não reagiu e o vapor d’água.

- **Carga Térmica** (corrente de energia): publica a carga térmica líquida $\dot{Q}_{duty}$ (kW, positiva = aquecimento, negativa = resfriamento) necessária para satisfazer o modo térmico selecionado.

###### Parâmetros de entrada {#parâmetros-de-entrada-15-.unnumbered}

O editor está organizado em quatro abas, Conexões, Parâmetros, Resultados e Anotações (*Connections, Parameters, Results, Annotations*). Os parâmetros de entrada são:

- **Geral** (*General*): Pacote de Propriedades (*Property Package*), Modo de Operação (*Operating Mode*), Modelo Cinético (*Kinetic Model*), opção Aeróbio, Volume Útil (*Working Volume*), Duração da Batelada.

- **Compound Roles**: componentes de biomassa, substrato, produto, oxigênio, CO $_{2}$ , fonte de N e água.

- **Cinética** (*Kinetics*): $\mu_{max}$ (1/h), $K_{s}$ (g/L), $K_{i}$ (g/L, Haldane), expoente de Moser $n$ .

- **Stoichiometry / Yields**: $Y_{x/s}$ (g/g), $Y_{p/s}$ (g/g), manutenção $m_{s}$ (g/g/h), taxa de morte $k_{d}$ (1/h).

- **Oxygen Transfer**: $k_{L}a$ (1/h).

- **Balanço Térmico** (*Thermal Balance*): Modo Térmico (Isotérmico / Adiabático / DefinedOutletTemperature), Heat per mol O $_{2}$ (J/mol, padrão de Cooney 460 000), Set Point da Temperatura de Saída (*Outlet Temperature Setpoint*) (K, usado somente quando Modo Térmico = DefinedOutletTemperature).

- **User Kinetics Script**: script do fluxograma que é avaliado quando o Modelo Cinético está definido como UserScript.

###### Resultados {#resultados-9-.unnumbered}

Após o cálculo, a aba Resultados informa:

- Concentrações de biomassa, substrato e produto na saída (g/L).

- Taxa específica de crescimento média $\mu$ (1/h).

- Taxas de consumo de oxigênio e de produção de CO $_{2}$ (g/L/h) e quociente respiratório.

- Liberação de calor metabólico $\dot{Q}_{met}$ (kW), estimada pela correlação de Cooney.

- Carga térmica líquida $\dot{Q}_{duty}$ (kW, positiva = aquecimento, negativa = resfriamento) publicada na corrente de energia Carga Térmica.

- Temperatura de saída (K): igual à temperatura de entrada no modo Isotérmico, obtida do balanço de entalpia no modo Adiabático, ou igual ao set point do usuário no modo Temperatura de Saída Definida.

###### Observações práticas {#observações-práticas-1-.unnumbered}

- Forneça um conjunto consistente de funções de componentes: no mínimo, os componentes de biomassa e de substrato devem estar definidos; oxigênio, CO $_{2}$ , fonte de N e água só são necessários quando **Aeróbio** está ativado.

- Nos modos Batelada e Batelada Alimentada, a Duração da Batelada $t_{b}$ define tanto o intervalo de integração quanto o período do ciclo da representação equivalente em estado estacionário: a vazão volumétrica equivalente trocada com o fluxograma é $Q_{eff}=V/t_{b}$ . Para manter fechado o balanço de massa do fluxograma, defina a vazão volumétrica da corrente a montante de modo que $Q_{in}\approx V/t_{b}$ (caso contrário, um aviso é emitido). Durações menores com tolerâncias mais apertadas melhoram a precisão perto da fase de crescimento exponencial.

- Quando você usa um modelo cinético UserScript, mantenha o script curto e sem efeitos colaterais, porque ele é chamado em cada passo de integração.

- Se o balanço elementar não puder ser fechado (por exemplo, quando falta uma função de componente necessária ou a sua fórmula está incompleta), o Biorreator passa a usar um balanço puramente cinético e não informa OUR, CER e RQ.

###### Trajetórias dinâmicas e gráficos {#trajetórias-dinâmicas-e-gráficos-.unnumbered}

Cada cálculo do Biorreator agora registra a trajetória interna completa do integrador de Euler explícito em um objeto transitório `LastTrajectory`. Nos modos de cinética de crescimento (Monod, Contois, Moser, Haldane), as séries armazenadas são X(t), S(t), P(t), a taxa específica de crescimento μ(t), as taxas específicas de substrato e de produto q $_{S}$ / q $_{P}$ e os fluxos metabólicos OUR, CER e RQ. No modo Hidrólise Enzimática (*Enzymatic Hydrolysis*), as séries acompanham as concentrações de celulose, hemicelulose, glicose e xilose ao longo do tempo. Dois novos botões na parte de baixo da aba Parâmetros abrem os resultados: **Resultados & Gráficos…** (*Results & Charts…*) abre uma janela modal do OxyPlot com abas para Growth, Specific Rates, Metabolic Fluxes (ou Hydrolysis), uma aba Personalizado para escolher e plotar séries e uma grade Tabela de Dados (*Data Table*); a barra de ferramentas exporta CSV e PNG (1600×900) do gráfico atual e copia o CSV para a área de transferência. **Exportar Séries Temporais…** (*Export Time Series…*) é um atalho de um clique para CSV. A trajetória é limitada a 2000 amostras, com duplicação geométrica do intervalo, e é marcada como ` XmlIgnore` / `JsonIgnore`, de modo que é preenchida novamente a cada cálculo e nunca é gravada no arquivo do fluxograma.

#### Reator de Pirólise Rápida CFB

###### Visão geral {#visão-geral-27-.unnumbered}

O Reator de Pirólise Rápida CFB (*CFB Fast Pyrolysis*), de leito fluidizado circulante, modela um reator do tipo riser diluído para a conversão termoquímica rápida de biomassa lignocelulósica seca em bio-óleo, gás não condensável e carvão (char). A areia quente circulante (normalmente sílica ou olivina) fornece o calor endotérmico da pirólise; a areia retorna a uma temperatura fixada pelo usuário (modo externo) ou é reaquecida pela combustão do carvão produzido em um regenerador acoplado (modo de combustor interno de carvão). O bloco foi pensado para substituir diretamente as caixas-pretas de equilíbrio no estilo do Aspen/CHEMCAD, que não conseguem resolver perfis axiais de temperatura, de tempo de residência ou de rendimento.

###### Esquema cinético {#esquema-cinético-.unnumbered}

O reator usa uma versão reduzida do esquema de pirólise de lignocelulose em várias etapas de Ranzi et al.. A celulose, a hemicelulose e a lignina primeiro se ativam em um sólido intermediário (CELLA, HCEA, LIGA) e depois se decompõem, em ramos paralelos, em vapores primários (pseudocomponente de bio-óleo), gás não condensável e carvão, com uma etapa secundária de craqueamento dos vapores BIO_OIL $\rightarrow$ GAS que se torna importante para tempos de residência do vapor acima de 2 s. Cada etapa elementar é de primeira ordem na fração mássica do sólido ou do vapor correspondente e segue uma forma de Arrhenius $k=A\exp(-E_{a}/RT)$ . Os fatores pré-exponenciais e as energias de ativação padrão reproduzem a faixa de rendimento de bio-óleo de 65–75 % em massa relatada para pinus e madeira dura a 773–823 K e tempos de residência do vapor abaixo de 2 s, e recaem suavemente no comportamento clássico de três pseudocomponentes de Shafizadeh quando as taxas de ativação das espécies intermediárias são grandes. As propriedades do carvão usam as correlações de Debiagi et al..

###### Hidrodinâmica e balanço de energia {#hidrodinâmica-e-balanço-de-energia-.unnumbered}

O riser é discretizado em *NumAxialCells* (padrão 50) células PFR unidimensionais de comprimento $\Delta z=H/N$ . Cada célula é resolvida com um subintegrador RK2 para os balanços de massa acoplados das espécies e com um balanço de energia célula a célula entre os sólidos (biomassa + intermediários + carvão) e o gás de arraste mais a areia. A retenção de sólidos (hold-up) é um valor de riser diluído definido pelo usuário (padrão 0.05, areia Geldart-A). A corrente de areia quente entra a *SandInletTemperature_K* com uma razão mássica areia/biomassa *SandToBiomassRatio* (padrão 15 kg/kg) e é resfriada adiabaticamente (menos uma fração *HeatLossFraction*) à medida que fornece o calor endotérmico de $\Delta H_{pyr}\approx250$ kJ/kg. A velocidade do gás em cada célula é aumentada com o vapor acumulado gerado a montante, de modo que o tempo de residência efetivo do vapor informado na saída se autocorrige para o aumento de massa causado pela devolatilização primária.

###### Combustor interno de carvão opcional {#combustor-interno-de-carvão-opcional-.unnumbered}

Quando *SandMode = InternalCharCombustor*, o reator itera a razão areia/biomassa (a partir da estimativa inicial fornecida pelo usuário) até que a carga do combustor de carvão se iguale ao calor endotérmico líquido do riser dentro de 0.5 %. O combustor é dimensionado estequiometricamente com base no carvão produzido (considerado carbono puro), com um excesso de ar *CharCombustorExcessAir* definido pelo usuário (padrão 20 %) e uma pequena fração de perda de calor; a temperatura adiabática dos gases de combustão e a vazão mássica de ar são informadas na aba Resultados e exportadas para o conector de saída dos gases de combustão, quando ele existe. Neste modo, o conector de energia leva carga zero (o sistema é autotérmico); o modo externo informa a carga líquida de pirólise no conector de energia, como em uma configuração clássica de leito aquecido.

###### Trajetória axial, gráficos e exportação {#trajetória-axial-gráficos-e-exportação-.unnumbered}

Cada cálculo registra o perfil axial completo, a temperatura $T(z)$ , o tempo de residência acumulado do vapor $\tau(z)$ , as velocidades do sólido e do gás, a retenção de sólidos e as curvas de fração mássica das 9 espécies (CELL, CELLA, HCE, HCEA, LIG, LIGA, CHAR, BIO_OIL, GAS) em uma propriedade transitória `LastTrajectory` do tipo `CFBPyrolysisTrajectoryResult`. A aba Parâmetros do editor tem dois botões: *Resultados“ Gráficos…* (*Results & Charts…*) abre uma janela com várias abas baseada no OxyPlot (Temperatura, Espécies, Hydrodynamics, Vapor Residence, Resumo, Personalizado, Tabela de Dados (*Data Table*)), com exportação em PNG a 1600×900 e exportação em CSV do perfil completo mais o resumo da saída; *Exportar Séries Temporais…* (*Export Time Series…*) é um atalho de um clique para CSV. A trajetória é marcada como `XmlIgnore` / `JsonIgnore` e é preenchida novamente a cada cálculo (ela não é gravada no arquivo do fluxograma).

#### Digestor Anaeróbio

###### Visão geral {#visão-geral-28-.unnumbered}

O Digestor Anaeróbio (*Anaerobic Digester*) converte um único componente de Substrato Orgânico (*Organic Substrate*), selecionado pelo usuário, em biogás (CH $_{4}$ + CO $_{2}$ ) e biomassa de lodo, com uma estequiometria do tipo Buswell definida pela fórmula elementar do substrato e escalada por uma eficiência de remoção de DQO especificada pelo usuário. O modelo é uma representação caixa-preta de nível A (Tier-A), adequada para balanços de massa e energia no nível do fluxograma e para a estimativa do rendimento de biogás.

###### Estequiometria e balanço de DQO {#estequiometria-e-balanço-de-dqo-.unnumbered}

Para um substrato C $_{a}$ H $_{b}$ O $_{c}$ N $_{d}$ , a equação de Buswell fornece



\[
C_{a}H_{b}O_{c}N_{d}S_{e}+\bigl(a-\tfrac{b}{4}-\tfrac{c}{2}+\tfrac{3d}{4}+\tfrac{e}{2}\bigr)\,H_{2}O\;\longrightarrow\;\bigl(\tfrac{a}{2}-\tfrac{b}{8}+\tfrac{c}{4}+\tfrac{3d}{8}+\tfrac{e}{4}\bigr)\,CO_{2}+\bigl(\tfrac{a}{2}+\tfrac{b}{8}-\tfrac{c}{4}-\tfrac{3d}{8}-\tfrac{e}{4}\bigr)\,CH_{4}+d\,NH_{3}+e\,H_{2}S
\]


A DQO teórica do substrato é calculada a partir da sua fórmula e usada para escalar a extensão da reação: DQO removida real = DQO da alimentação × **CODRemovalEfficiency**. Uma fração da DQO removida é destinada à síntese de biomassa por meio do parâmetro **Rendimento de Biomassa** (*Biomass Yield on COD*) (≈ 1.42 g DQO por g SSV); o restante gera a produção de biogás. O usuário pode impor a fração molar de CH $_{4}$ no biogás (caso contrário, ela segue a divisão de Buswell).

O enxofre ligado à fórmula do substrato não precisa de um tratamento separado aqui: a equação de Buswell o libera como H $_{2}$ S, e o termo $-e/4$ no coeficiente do CH $_{4}$ é o metano que ele custa. O sulfato, que não faz parte da molécula, é tratado pelo balanço de enxofre descrito abaixo.

###### Portas {#portas-4-.unnumbered}

- **Alimentação (entrada)**: efluente orgânico, lodo ou suspensão de resíduos agrícolas.

- **Efluente (saída)**: líquido estabilizado com DQO residual, NH $_{3}$ e biomassa (lodo).

- **Biogás (saída)**: mistura de CH $_{4}$ / CO $_{2}$ , mais H $_{2}$ S se a alimentação contiver enxofre (veja Balanço de Enxofre (*Sulfur Balance*) abaixo), mais qualquer gás dissolvido trazido pela alimentação. Quando Saturar o Biogás com Água (*Saturate Biogas with Water*) está ativado, o biogás também leva vapor d’água até o seu ponto de orvalho na temperatura de saída.

- **Carga Térmica (corrente de energia)** (*Heat Duty*): carga térmica líquida necessária para manter o Modo Térmico (*Thermal Mode*) selecionado.

###### Parâmetros de entrada {#parâmetros-de-entrada-16-.unnumbered}

- **Geral** (*General*): Volume Útil (*Working Volume*), HRT.

- **Compound Roles**: substrato orgânico, metano, CO $_{2}$ , água, NH $_{3}$ , biomassa (lodo), H $_{2}$ S. O último é opcional: sem ele, o balanço de enxofre continua sendo calculado e informado, mas o H $_{2}$ S não é escrito nas correntes de saída. O ADM1-S acrescenta mais uma função opcional, o portador de sulfato, que leva com o efluente o sulfato que os redutores não respiraram; ácido sulfúrico ou qualquer sal de sulfato serve, porque o enxofre é convertido pela fórmula elementar do próprio componente.

- **Digester Parameters**: Eficiência de Remoção de COD (0–1), Rendimento de Biomassa (g SSV / g DQO), Fração de Metano Imposta.

- **Balanço Térmico** (*Thermal Balance*): Modo Térmico, Calor por g de COD removida (J/g, padrão -500), Saturar o Biogás com Água (desativado por padrão). A digestão anaeróbia é quase termoneutra: o calor liberado é o calor de combustão do substrato menos o do metano formado, cerca de -700 J/g DQO para carboidratos e próximo de zero, ou levemente endotérmico, para ácidos graxos, lipídios e proteínas; a faixa de -200 a -800 J/g DQO cobre a maioria das alimentações. Quando a opção está ativada, a água passa do efluente para o biogás até que o gás atinja o seu ponto de orvalho na temperatura e na pressão de saída; o ponto de orvalho vem de um flash do biogás seco com excesso de água no pacote de propriedades do reator. O calor de vaporização dessa água é somado à carga térmica ou, no modo adiabático, reduz a temperatura de saída. Ative a opção quando as unidades a jusante (dessulfurização, gasômetro, compressão) precisarem ver a carga real de água do biogás; quando ela está desativada, o biogás sai seco, como nas versões anteriores.

###### Balanço de enxofre {#balanço-de-enxofre-.unnumbered}

O ADM1 padrão (Batstone et al. 2002) deixa a redução de sulfato fora do escopo, de modo que os quatro modelos não acompanham o enxofre por conta própria. O DWSIM acrescenta por cima um balanço de enxofre, disponível nos quatro: você declara o enxofre que entra no digestor, e o modelo o mineraliza a sulfeto e o divide entre o biogás (como H $_{2}$ S) e o efluente. Isso é importante para o biogás, porque é o H $_{2}$ S que dimensiona o estágio primário de dessulfurização antes de qualquer purificação, e substratos como o dejeto de suínos carregam muito enxofre.

O sulfato e o enxofre orgânico são declarados separadamente porque se comportam de forma diferente, e essa distinção é justamente o objetivo:

- O **enxofre de sulfato** não tem DQO própria. Para reduzi-lo a sulfeto são necessários oito elétrons por enxofre, 64 kg DQO por kmol S, ou 2 g DQO por g S, retirados do mesmo conjunto que, de outra forma, teria produzido metano. Espere uma perda real de CH $_{4}$ .

- O **enxofre orgânico** chega já reduzido dentro da molécula do substrato. A sua mineralização não é uma etapa redox, de modo que ela produz H $_{2}$ S sem custo em metano.

- **Entradas**: Enxofre de Sulfato no Afluente (*Influent Sulfate Sulfur*) (mg S/L, como S e não como SO $_{4}$ ), Enxofre Orgânico do Substrato (*Substrate Organic Sulfur*) (g S/kg de substrato), pH Assumido para o Sulfeto (*Assumed pH for Sulfide Speciation*) e a função de componente H $_{2}$ S.

Deixe Enxofre Orgânico do Substrato em $-1$ para que o valor seja lido da fórmula elementar do componente substrato, o que o mantém consistente com a DQO teórica; defina um valor somente para declarar o enxofre que a fórmula omite. Somente o H $_{2}$ S não dissociado é volátil, e o seu pK $_{a1}$ de cerca de 7 fica bem dentro da faixa de operação, de modo que a divisão gás/líquido depende fortemente do pH: o pH assumido é usado pelos modelos BlackBox e ADM1-Lite, que não têm um pH mecanístico, enquanto o ADM1-Full e o ADM1-S o ignoram e usam o seu próprio pH obtido do balanço de cargas.

O sulfeto já dissolvido na alimentação entra no mesmo conjunto em vez de passar sem alteração. Nos modelos BlackBox, ADM1-Lite e ADM1-Full, esse balanço é estequiométrico: a contabilidade de elétrons está correta, mas todo o sulfato alimentado é considerado reduzido e não há uma dinâmica de populações por trás disso. A competição cinética entre as bactérias redutoras de sulfato e as metanogênicas pelo hidrogênio e pelo acetato é o tema do quarto modelo, o ADM1-S, descrito no final desta seção.

###### Resultados {#resultados-10-.unnumbered}

- DQO da Alimentação (*Feed COD*), DQO removida, substrato consumido, vazão molar de biogás, vazões mássicas de CH $_{4}$ e CO $_{2}$ , fração molar de CH $_{4}$ , rendimento específico de CH $_{4}$ (Nm³/kg DQO), produção de lodo, calor metabólico, carga térmica líquida, temperatura de saída.

- Enxofre: H $_{2}$ S no biogás (ppmv, base seca, o número que dimensiona o estágio de dessulfurização), vazão mássica de H $_{2}$ S e sulfeto dissolvido no efluente (kg S/m³).

###### Observações práticas {#observações-práticas-2-.unnumbered}

- Um digestor anaeróbio mesofílico típico opera a 35 °C com CODRemovalEfficiency de 0.75–0.90 e BiomassYield_gVSS de 0.04–0.10. A operação termofílica (55 °C) dá uma remoção maior, mas exige uma carga térmica significativa.

###### Modelo ADM1-Lite (ADM1 reduzido) {#modelo-adm1-lite-adm1-reduzido-.unnumbered}

Um segundo modo de fidelidade (**Digester Model = ADM1Lite**) substitui a estequiometria caixa-preta de Buswell por uma versão reduzida do Anaerobic Digestion Model No. 1 da IWA. O modelo reduzido acompanha quatro substratos solúveis agrupados (açúcares S $_{s}$ , ácidos graxos voláteis S $_{VFA}$ , acetato S $_{Ac}$ e hidrogênio S $_{H_{2}}$ ) e quatro populações microbianas (hidrolisadoras/acidogênicas X $_{hyd}$ , acetogênicas X $_{ace}$ , metanogênicas acetoclásticas X $_{am}$ , metanogênicas hidrogenotróficas X $_{hm}$ ). A cinética de Monod governa cada etapa de consumo, com inibição não competitiva por H $_{2}$ na acetogênese:



\[
\rho_{j}=k_{m,j}\,\frac{S_{j}}{K_{S,j}+S_{j}}\,X_{j}\,I_{H_{2}},\qquad I_{H_{2}}=\frac{1}{1+S_{H_{2}}/K_{I,H_{2}}}
\]


A biomassa cresce com rendimentos Y $_{j}$ em cada substrato e decai com cinética de primeira ordem (k $_{dec}$ ). O sistema é integrado ao longo de 10× o HRT (contínuo) ou da BatchDuration (batelada) com um integrador de Euler explícito (20 000 passos) até obter uma composição de saída quase estacionária; a geração de CH $_{4}$ e de CO $_{2}$ é então calculada pelo balanço de DQO (4 g DQO / g CH $_{4}$ ). O modelo fornece uma estimativa grosseira do pH, com base na concentração acumulada de AGV.

###### Entradas do ADM1-Lite {#entradas-do-adm1-lite-.unnumbered}

- **Estado inicial (8)**: S $_{s,0}$ , S $_{VFA,0}$ , S $_{Ac,0}$ , S $_{H_{2},0}$ , X $_{hyd,0}$ , X $_{ace,0}$ , X $_{am,0}$ , X $_{hm,0}$ (todos em g DQO / L ou g SSV / L).

- **Cinética (15)**: k $_{hyd}$ , k $_{m,su}$ / K $_{S,su}$ / Y $_{su}$ , k $_{m,vfa}$ / K $_{S,vfa}$ / Y $_{ace}$ , K $_{I,H_{2}}$ , k $_{m,ac}$ / K $_{S,ac}$ / Y $_{am}$ , k $_{m,h_{2}}$ / K $_{S,h_{2}}$ / Y $_{hm}$ , k $_{dec}$ . Os valores padrão seguem os parâmetros mesofílicos de Batstone.

###### Resultados do ADM1-Lite {#resultados-do-adm1-lite-.unnumbered}

- Valores finais de S $_{s}$ , S $_{VFA}$ , S $_{Ac}$ , S $_{H_{2}}$ , X $_{hyd}$ , X $_{ace}$ , X $_{am}$ , X $_{hm}$ ; estimativa grosseira do pH. As vazões mássicas de biogás, o balanço de DQO e a parte térmica são compartilhados com o caminho BlackBox.

###### Modelo ADM1-Full (Batstone 2002 / BSM2) {#modelo-adm1-full-batstone-2002-bsm2-.unnumbered}

Um terceiro modo de fidelidade (**Digester Model = ADM1Full**) ativa o Anaerobic Digestion Model No. 1 da IWA completo, como especificado por Batstone et al. e implementado conforme Rosen & Jeppsson para o benchmark BSM2 da IWA. O caminho ADM1-Full integra 31 variáveis de estado dinâmicas: 12 espécies solúveis (monossacarídeos, aminoácidos, AGCL, valerato, butirato, propionato, acetato, H $_{2}$ dissolvido, CH $_{4}$ dissolvido, C inorgânico, N inorgânico, inertes solúveis), 12 particulados (compostos particulados, carboidratos, proteínas, lipídios, sete populações de biomassa, inertes particulados), 2 substitutos de íons (S $_{cat}$ , S $_{an}$ ), 4 espécies da fase gasosa (H $_{2}$ , CH $_{4}$ , CO $_{2}$ , H $_{2}$ S) e o sulfeto inorgânico dissolvido. Os dois últimos formam a extensão de enxofre, que se reduz exatamente ao ADM1 padrão quando nenhum enxofre é declarado; o vetor de estado tem mais cinco variáveis (o sulfato dissolvido e quatro populações redutoras de sulfato), que só o ADM1-S movimenta. A integração usa 19 processos bioquímicos, envelopes de pH de Hill para os três grupos de acidogênicas/acetoclásticas/hidrogenotróficas, inibição por NH $_{3}$ livre e por H $_{2}$ e transferência gás-líquido com constantes de Henry por espécie. O carbono e o nitrogênio inorgânicos são fechados em todos os 19 processos a partir do teor de carbono e de nitrogênio de cada componente, de modo que o CO $_{2}$ no biogás é o carbono que as reações de fato liberam e a amônia aumenta à medida que a lise celular a devolve. Um pH algébrico de balanço de cargas é resolvido por Newton-Raphson (com bisseção como alternativa) em cada estágio da EDO, e as constantes ácido-base e de Henry são corrigidas da referência de 25 °C para a temperatura do reator pela equação de van’t Hoff, de modo que, quando se define a temperatura de operação, toda a química acompanha a mudança.

É sobre esse pH de balanço de cargas que atua a entrada Alcalinidade da Alimentação (*Feed Alkalinity*) (eq/L). Ela representa os cátions minerais fortes que o líquido da alimentação carrega (potássio, sódio, cálcio, magnésio) além da amônia e do bicarbonato, e não a alcalinidade total que uma titulação informa. A alcalinidade titulada de uma suspensão já conta o bicarbonato e a amônia, e o modelo gera esses dois por conta própria a partir do carbono e do nitrogênio do substrato; por isso, quando se insere o valor titulado, eles são contados duas vezes e o pH sobe demais (um sobrenadante de esterco com 457 meq/L, inserido como está, leva o digestor a pH 12). Defina a Alcalinidade da Alimentação por calibração: aumente-a até que o pH informado pelo digestor coincida com o pH medido no substrato ou no digestato, que em um digestor saudável fica perto de 7. Em um substrato rico em amônia, como o dejeto de suínos, o valor calibrado é uma pequena fração da alcalinidade titulada, porque a maior parte dessa alcalinidade titulada é a amônia que o modelo já está contabilizando.

O sistema avança com um integrador adaptativo RK45 embutido de Cash-Karp. O H $_{2}$ dissolvido não é integrado, mas resolvido a partir do seu próprio balanço de massa em cada estágio (a forma DAE de Rosen & Jeppsson): ele fica perto de $2.5\times10^{-7}$ kg DQO/m³, contra uma constante de meia saturação de $7\times10^{-6}$ , o que lhe dá uma constante de tempo de uma fração de segundo em um modelo cujo tempo de retenção é de semanas, e um método explícito precisa resolver o modo mais rápido que recebe. Se ele for integrado diretamente, o passo fica preso em cerca de $2\times10^{-6}$ d e a simulação nunca termina.

O resultado da trajetória informa se a simulação convergiu, o tempo que ela de fato atingiu, o número de passos e, se ela parou antes, o motivo. Se uma simulação não atingir o seu horizonte, ela gera um erro em vez de informar um transiente incompleto como resposta. A amostragem é desacoplada do passo adaptativo: os passos aceitos são interpolados em uma grade fixa de amostras (padrão de 500 pontos, com limite de 2000) para os relatórios e os gráficos.

Validação: o modelo reproduz o estado estacionário publicado do BSM2 em malha aberta (Rosen & Jeppsson 2006; 3400 m³ de líquido, 178.47 m³/d, 35 °C) com desvio de até 0.25 % em todo o vetor de estado: os ácidos graxos voláteis, as populações de biomassa, o carbono e o nitrogênio inorgânicos, as concentrações da fase gasosa, o pH e a amônia livre. Ele também converge de volta para esse estado estacionário a partir de um ponto de partida perturbado. Um teste de regressão automatizado aciona o integrador com o afluente exato do benchmark e compara o efluente completo com a tabela de estado estacionário publicada em cada build, de modo que a concordância fica protegida contra mudanças futuras.

###### O que a corrente de alimentação deve fornecer {#o-que-a-corrente-de-alimentação-deve-fornecer-.unnumbered}

- Uma única corrente de matéria (MaterialStream) conectada à entrada 0 (Input 0), com T, P e vazão mássica totalmente especificadas.

- Uma vazão volumétrica de líquido diferente de zero (obtida da fase líquida, com a vazão volumétrica global como alternativa). Ela passa a ser a Q $_{in}$ do balanço de massa do CSTR.

- O componente de substrato orgânico deve estar presente na corrente com uma vazão mássica positiva e uma DQO teórica que possa ser calculada (isto é, com átomos de C/H/O/N definidos nas suas ConstantProperties; o S também é lido quando está presente e contribui para a DQO). A DQO da Alimentação (*Feed COD*) é obtida como m $_{sub}\times\text{TheoreticalCOD}$ .

- Os componentes metano e CO $_{2}$ devem estar mapeados (eles são usados para escrever a saída de biogás). Os mapeamentos de água e de NH $_{3}$ são opcionais, mas recomendados para uma composição realista do efluente líquido; o componente biomassa (lodo) é opcional e, quando definido, recebe a vazão mássica total de biomassa (ΣX $_{*}$ ) na saída de líquido.

- Duas correntes de matéria de produto devem estar conectadas às saídas do digestor: Output 0 = efluente líquido (digestato), Output 1 = biogás. Uma Corrente de Energia (*Energy Stream*) pode ser conectada opcionalmente para receber a carga térmica.

A opção de operação **UseInfluentFromFeedStream** (na janela Parâmetros do ADM1 (*ADM1 Parameters*), aba Operating) seleciona como o vetor de afluente S $_{in}$ é montado: quando ela é **true**, toda a DQO da alimentação é direcionada para a posição de carboidratos hidrolisáveis X $_{ch}$ (padrão pragmático para qualquer substrato orgânico), enquanto o C/N inorgânico, os cátions, os ânions e os inertes vêm dos valores padrão do JSON. Quando ela é **false**, o afluente detalhado completo (Sin\_ $\ast$ , Xin\_ $\ast$ ) e a vazão Q $_{in}$ são ambos obtidos do conjunto de parâmetros, e não da corrente. Este é o modo usado nas simulações no estilo do BSM2, em que o afluente é o do benchmark, e não o do fluxograma. Em qualquer caso, a temperatura de operação que governa a cinética e a química ácido-base vem do Modo Térmico (*Thermal Mode*) do reator: é a temperatura da alimentação na operação isotérmica ou adiabática, ou a temperatura fixa do reator quando o Modo Térmico define uma.

Observe que, neste modo, não há uma posição para o sulfato no afluente: o conjunto de parâmetros tem Sin_IS, que é sulfeto, já reduzido, e o débito de DQO não se aplica a ele, porque você está informando diretamente o estado do afluente. Para modelar a redução de sulfato e o metano que ela custa, use o modo com a corrente de alimentação e a entrada Enxofre de Sulfato no Afluente.

###### Janelas e resultados do ADM1-Full {#janelas-e-resultados-do-adm1-full-.unnumbered}

Quando **Digester Model = ADM1Full** está selecionado, três botões aparecem na parte de baixo da aba Parâmetros do formulário de edição:

- **Parâmetros do ADM1…** (*ADM1 Parameters…*): abre uma janela modal com sete abas (Stoichiometry, Kinetics, Inhibition & pH, Physicochemical, Initial Conditions, Operating, Numerics) que expõem cada um dos ~100 parâmetros. Observe que as constantes físico-químicas são dadas a 25 °C e corrigidas para a temperatura de operação pelo modelo, de modo que, quando você as edita, está editando a química a 25 °C. Ações do rodapé: Redefinir para o Benchmark (*Reset to Benchmark*), Carregar JSON (*Load JSON*), Salvar JSON (*Save JSON*), OK, Cancelar. Os conjuntos de parâmetros são salvos e recarregados por meio de uma string JSON gravada na operação unitária e, portanto, acompanham o arquivo do fluxograma.

- **ADM1 Results & Charts…**: abre uma janela modal com gráficos de séries temporais do OxyPlot em abas para Biogas (Q $_{gas}$ , x $_{CH_{4}}$ , x $_{CO_{2}}$ , x $_{H_{2}}$ ), VFAs & Acids, pH & Inorganic, Biomass, Substrates, Dissolved gases, mais uma aba Personalizado (para escolher e plotar qualquer série), uma aba Tabela de Dados (*Data Table*) (a trajetória completa em uma grade) e uma barra de ferramentas com Exportar CSV (*Export CSV*), Exportar PNG (*Export PNG*) (gráfico atual) e Copiar CSV (*Copy CSV*) para a área de transferência.

- **Exportar Séries Temporais…** (*Export Time Series…*): atalho que grava a trajetória completa dos 29 estados (mais o pH e a composição do biogás derivados) em um arquivo CSV.

Os botões de resultados e de exportação ficam desativados até que um cálculo bem-sucedido tenha preenchido uma trajetória.

- **Regressão do ADM1…** (*ADM1 Regression…*): abre uma janela modal de ajuste de parâmetros. O usuário carrega (ou cola) um conjunto de dados CSV com observações medidas em séries temporais, em qualquer combinação de pH, vazão de biogás Q_gas, frações de CH4/CO2/H2, estados individuais do ADM1 (por exemplo, S_ac, S_pro, X_ac) ou o Total_VFA derivado, e depois seleciona os parâmetros do ADM1 a ajustar pelo seu caminho de reflexão com pontos (por exemplo, `Kinetics.k_m_ac`, `Kinetics.K_S_ac`, `Inhibition.K_I_nh3`, `GasTransfer.k_La`), com limites inferior e superior e uma opção de escala logarítmica. Um simplex de Nelder-Mead (DotNumerics) minimiza a soma ponderada, normalizada pela faixa, dos quadrados dos resíduos entre a trajetória simulada (interpolada linearmente nos instantes das medições) e as observações. A otimização roda em um processo em segundo plano, com um gráfico logarítmico ao vivo da convergência da SSR e um registro por iteração. Quando ela termina, a aba Resultados mostra uma tabela Initial / Fitted / Ratio e permite que o usuário sobreponha os pontos medidos à curva simulada ajustada para qualquer grandeza observável. Aplicar grava os valores ajustados de volta nos `ADM1Params` do digestor (e no seu instantâneo JSON); Exportar Relatório (*Export Report*) grava um CSV com várias seções contendo o conjunto de dados, a tabela de parâmetros, o RMSE por série, o histórico completo das iterações e a trajetória ajustada.

###### Conjuntos de parâmetros de exemplo {#conjuntos-de-parâmetros-de-exemplo-.unnumbered}

Três arquivos JSON prontos para carregar são instalados junto com o motor de cálculo, em ` Reactors\ADM1\Samples`, e podem ser carregados a partir da janela **Parâmetros do ADM1…** pelo botão **Carregar JSON** (*Load JSON*):

- `ADM1_BSM2_Mesophilic.json`: o benchmark BSM2 de Rosen & Jeppsson a 35 °C (V $_{liq}$ = 3400 m $^{3}$ , V $_{gas}$ = 300 m $^{3}$ , Q $_{in}$ = 178.47 m $^{3}$ /d). Estado estacionário esperado: pH ≈ 7.47, Q $_{gas}$ ≈ 2955 Nm $^{3}$ /d, x $_{CH_{4}}$ ≈ 0.650.

- `ADM1_Thermophilic_55C.json`: mesma geometria do reator, com operação termofílica a 55 °C. K $_{w}$ , pK $_{a}$ (CO $_{2}$ /NH $_{3}$ ), constantes de Henry e P $_{gas,H_{2}O}$ corrigidos para a temperatura; taxas cinéticas ~1.75× as mesofílicas; K $_{I,NH_{3}}$ mais baixo para mostrar os efeitos da inibição por amônia sobre as acetoclásticas.

- `ADM1_SwineManure_Mesophilic.json`: digestor mesofílico de alta carga em escala de fazenda (V $_{liq}$ = 1000 m $^{3}$ , V $_{gas}$ = 100 m $^{3}$ , Q $_{in}$ = 50 m $^{3}$ /d, HRT ≈ 20 d) com um afluente rico em proteínas e em N, para exercitar a inibição por NH $_{3}$ da população degradadora de acetato.

###### Resultados do ADM1-Full {#resultados-do-adm1-full-.unnumbered}

- Vetor final dos 29 estados (última linha da trajetória), mais o pH derivado, a divisão entre NH $_{3}$ livre / NH $_{4}^{+}$ , as espécies de AGV dissociadas, o HCO $_{3}^{-}$ e a composição do biogás (x $_{CH_{4}}$ , x $_{CO_{2}}$ , x $_{H_{2}}$ , Q $_{gas}$ em Nm $^{3}$ /d).

- Séries temporais completas disponíveis na janela Resultados & Gráficos e na exportação em CSV (~500 linhas por padrão, configuráveis pelo parâmetro Operating.SimulationTime_d e pelo sampleInterval interno). O balanço de DQO (DQO da Alimentação (*Feed COD*), DQO do efluente líquido, DQO do biogás) e a parte térmica reutilizam o mesmo mecanismo dos caminhos BlackBox e ADM1-Lite.

###### Modelo ADM1-S (redução cinética de sulfato) {#modelo-adm1-s-redução-cinética-de-sulfato-.unnumbered}

Um quarto modo de fidelidade (**Digester Model = ADM1Sulfate**) roda o ADM1 completo da seção anterior com a redução de sulfato acrescentada como um processo cinético, no lugar da hipótese estequiométrica que os outros três modelos adotam. Use-o quando a alimentação contiver sulfato, e não apenas enxofre orgânico: vinhaça de melaço de cana e vinhoto de destilaria, efluentes de fábricas de papel e de curtumes, purga de lavadores de gases ou qualquer corrente em que o sulfato e a metanogênese disputam os mesmos elétrons.

###### Populações e reações {#populações-e-reações-.unnumbered}

Quatro populações redutoras de sulfato se juntam aos sete grupos do ADM1, e cada uma vive de um dos doadores de elétrons que os grupos padrão usam:



\[
\begin{aligned}4\,H_{2}+SO_{4}^{2-} & \longrightarrow HS^{-}+4\,H_{2}O\\
CH_{3}COO^{-}+SO_{4}^{2-} & \longrightarrow2\,HCO_{3}^{-}+HS^{-}\\
4\,CH_{3}CH_{2}COO^{-}+3\,SO_{4}^{2-} & \longrightarrow4\,CH_{3}COO^{-}+4\,HCO_{3}^{-}+3\,HS^{-}\\
2\,CH_{3}(CH_{2})_{2}COO^{-}+SO_{4}^{2-} & \longrightarrow4\,CH_{3}COO^{-}+HS^{-}
\end{aligned}
\]


Os redutores de propionato e de butirato são oxidantes incompletos: eles param no acetato e repassam os elétrons restantes, e é por isso que o sulfato pode aumentar a concentração de acetato em vez de reduzi-la. Toda a estequiometria consiste em dividir a DQO de cada doador entre o sulfeto em que ela se transforma e o acetato que ela deixa para trás, e as duas divisões são exatas. Dos 112 kg DQO por kmol de propionato, 64 saem como acetato e 48 vão para o sulfato; dos 160 por kmol de butirato, 128 saem como acetato e 32 vão para o sulfato. O hidrogênio e o acetato são oxidados completamente, aos 64 kg DQO por kmol S que um sulfato aceita.

###### Taxas e inibição {#taxas-e-inibição-.unnumbered}

Cada consumo segue um duplo Monod, no doador de elétrons e no sulfato, sob os mesmos envelopes de pH e de nitrogênio inorgânico dos grupos do ADM1 e sob a inibição por H $_{2}$ S dos próprios redutores. É o termo do sulfato que devolve o substrato às metanogênicas quando o sulfato acaba, de modo que um digestor que começa rico em sulfato e termina limitado por sulfato passa sozinho por essa transição.

É o H $_{2}$ S livre, e não o sulfeto total, que envenena as células: só o ácido não dissociado atravessa a membrana. Por isso, o modelo aplica a inibição sobre a fração não dissociada que o balanço de cargas deixa após a especiação, o que faz todo o efeito variar com o pH. Ela se aplica às acetogênicas, aos dois grupos de metanogênicas e aos próprios redutores, estes últimos com uma constante cerca de três vezes maior. Os valores padrão são 0.003 kmol/m $^{3}$ para os grupos do ADM1, cerca de 96 mg S/L e o meio da faixa de IC $_{50}$ relatada para as metanogênicas acetoclásticas, e 0.009 kmol/m $^{3}$ para os redutores.

###### O que muda em relação aos outros três modelos {#o-que-muda-em-relação-aos-outros-três-modelos-.unnumbered}

Os modelos BlackBox, ADM1-Lite e ADM1-Full debitam os elétrons do sulfato da DQO da alimentação antes do início da simulação e consideram reduzido todo o sulfato alimentado; quando o débito não cabe, eles o limitam e emitem um aviso. O ADM1-S alimenta o sulfato como sulfato e deixa que os próprios redutores retirem os seus elétrons do conjunto de doadores. Disso resultam três consequências: a perda de metano é o que a competição produzir, e não uma hipótese; o sulfato que os redutores não conseguiram alcançar sobrevive até o efluente e é informado; e um digestor limitado por sulfato se torna um estado que o modelo pode de fato atingir.

O sulfato da alimentação chega com os seus contraíons, de modo que o afluente é eletricamente neutro e o aumento da alcalinidade vem da própria redução, em que um sulfato divalente se torna um bissulfeto monovalente. Se apenas o ânion fosse carregado, seria o mesmo que alimentar ácido sulfúrico.

Se uma população redutora de sulfato começa exatamente em zero, ela permanece em zero, porque o seu crescimento é proporcional à sua própria biomassa. Por isso, o digestor semeia cada um dos quatro grupos com 0.01 kg DQO/m $^{3}$ quando os quatro são deixados em zero nas condições iniciais, e nunca sobrescreve um inóculo definido deliberadamente. A semente não decide a resposta: no estado estacionário, a população presente é definida pela carga de sulfato, pelo rendimento e pela soma das taxas de diluição e de decaimento.

###### Parâmetros e resultados do ADM1-S {#parâmetros-e-resultados-do-adm1-s-.unnumbered}

- **Parâmetros** (*Parameters*): uma aba Sulfate Reduction na janela Parâmetros do ADM1 (*ADM1 Parameters*) contém as taxas máximas de consumo e as constantes de meia saturação dos doadores dos quatro grupos, as suas constantes de meia saturação do sulfato, os rendimentos e as taxas de decaimento, as duas constantes de inibição por H $_{2}$ S e o sulfato do afluente. Os valores cinéticos padrão são os valores mesofílicos de Fedorovich et al.

- **Resultados** (*Results*): além das saídas de H $_{2}$ S compartilhadas com os outros modelos, o ADM1-S informa Residual Sulfate (kg S/m $^{3}$ ), Sulfate Reduction (a fração do sulfato do afluente que foi de fato respirada) e SRB Biomass (kg DQO/m $^{3}$ ).

- **Sulfato no efluente**: o sulfato não reduzido sai pela função de componente portador de sulfato. Se nenhum componente estiver selecionado, o digestor avisa que o enxofre está saindo do fluxograma sem ser contabilizado, o que só pode acontecer no ADM1-S, porque os outros três assumem a redução completa.

#### Centrífuga

###### Visão geral {#visão-geral-29-.unnumbered}

A Centrífuga (*Centrifuge*) é um separador sólido/líquido normalmente usado como a primeira etapa a jusante de um biorreator (colheita de células) ou para o desaguamento de lodo a jusante de um digestor anaeróbio. Há três tecnologias predefinidas: De Discos (*Disk-Stack*) (clarificação contínua), Decantadora (*Decanter*) (desaguamento com alto teor de sólidos) e Tubular (alta força G em pequena escala).

###### Modelo {#modelo-.unnumbered}

Cada componente é dividido entre uma saída Pesado (*Heavy*) (concentrado) e uma saída Leve (*Light*) (clarificado) por meio de uma fração **RecoveryToHeavy** por componente $r_{i}\in[0,1]$ : $\dot{m}_{i,heavy}=r_{i}\,\dot{m}_{i,feed}$ . Os valores padrão de recuperação são sugeridos a partir da massa molar: MW \> 10 kDa → 0.95 (macromoléculas e células vão para a fase pesada); 1–10 kDa → 0.60 (coloides); menores → valor padrão do usuário (0.05 por padrão, isto é, os solutos ficam na fase leve). O usuário pode alterar explicitamente a recuperação de cada componente. O fator sigma (Σ, área de sedimentação equivalente) e a rotação do tambor são informados, mas não são usados na divisão em si; eles servem como dados para o dimensionamento e o aumento de escala.

###### Portas {#portas-5-.unnumbered}

- **Alimentação (entrada)**: caldo de células ou suspensão.

- **Pesado / Concentrado (saída)**: células, sólidos, torta.

- **Leve / Clarificado (saída)**: sobrenadante / centrifugado.

###### Parâmetros de entrada {#parâmetros-de-entrada-17-.unnumbered}

- Tecnologia, Bowl Speed (rpm), Sigma Factor Σ (m²), Default Recovery to Heavy, tabela de recuperação por componente.

###### Resultados {#resultados-11-.unnumbered}

- Vazões mássicas da alimentação, da fase pesada e da fase leve; recuperação de sólidos (fração dos componentes com MW \> 10 kDa capturada na fase pesada).

#### Lise Celular / Homogeneizador de Alta Pressão {#lise-celular-homogeneizador-de-alta-pressão}

###### Visão geral {#visão-geral-30-.unnumbered}

A unidade Lise Celular (*Cell Lysis*) modela a liberação de produtos intracelulares (proteínas recombinantes, PHB, pigmentos, DNA) por ruptura mecânica, química ou enzimática das células. O modelo de liberação de primeira ordem de Hetherington é usado para calcular a liberação em função do número de passes e da pressão de operação:



\[
R=1-\exp\!\bigl(-k\,N\,P^{\alpha}\bigr)
\]


em que $N$ é o número de passes e $P$ é a pressão de operação. A constante de taxa $k$ e o expoente da pressão $\alpha$ podem ser ajustados pelo usuário (os valores padrão visam a homogeneização comercial de levedura e de E. coli a 60–100 MPa).

###### Divisão das correntes {#divisão-das-correntes-.unnumbered}

Cada componente é direcionado para uma saída Lisado (*Lysate*) (sobrenadante sem células) ou para uma saída Detritos (*Debris*) (células não rompidas ou parcialmente rompidas + paredes celulares). Os valores padrão são sugeridos pela massa molar: as macromoléculas (MW \> 5 kDa) seguem a curva de liberação de Hetherington; os solutos pequenos se difundem livremente e vão inteiramente para o lisado; o componente marcado como **Biomass** é direcionado inteiramente para a corrente de detritos. O usuário pode alterar explicitamente cada fração.

###### Portas {#portas-6-.unnumbered}

- **Cell Broth (entrada)**: suspensão de células vinda da centrífuga ou do biorreator.

- **Lisado (saída)**: fração sem células com o conteúdo intracelular liberado.

- **Detritos (saída)**: células inteiras ou parcialmente rompidas mais o material não liberado.

###### Parâmetros de entrada {#parâmetros-de-entrada-18-.unnumbered}

- Tecnologia (HighPressureHomogenizer / BeadMill / Chemical / Enzymatic / Osmotic / Ultrasound), Número de Passes (*Number of Passes*), Pressão de Operação (*Operating Pressure*), k e α de Hetherington, Componente de Biomassa (*Biomass Compound*), Default Release Fraction, tabela de liberação por componente.

- **Específicos do ultrassom** (quando Tecnologia = Ultrasound): Acoustic Power Density P $_{a}$ (W/mL), Sonication Time t (s), constante de taxa k $_{u}$ , expoente da potência β.

###### Modo de ultrassom {#modo-de-ultrassom-.unnumbered}

Quando a Tecnologia está definida como **Ultrassom** (*Ultrasound*), a curva de liberação passa da correlação pressão–passes de Hetherington para uma lei cinética de cavitação acústica governada pelo tempo de sonicação e pela densidade de potência acústica:



\[
R_{u}=1-\exp\!\bigl(-k_{u}\,P_{a}^{\beta}\,t\bigr)
\]


em que $P_{a}$ é a densidade de potência acústica (W/mL), t é o tempo total de sonicação (s), e k $_{u}$ e β são parâmetros empíricos de ajuste (os valores padrão 0.008 e 1.2 visam a sonicação com sonda em bancada de células microbianas moderadamente resistentes). Todo o resto (divisão das correntes, liberação padrão baseada na massa molar, valores alterados por componente e direcionamento da biomassa) é idêntico aos modos mecânicos, de modo que valem as mesmas saídas Lisado/Detritos e a mesma tabela de liberação.

###### Resultados {#resultados-12-.unnumbered}

- Vazões mássicas da alimentação, do lisado e dos detritos; liberação intrínseca R (%), com o rótulo *Hetherington R* nos modos mecânicos e *Ultrasound R* na sonicação; liberação global de macromoléculas (%).

#### Ultrafiltração / diafiltração de fluxo tangencial (UF/DF) {#ultrafiltração-diafiltração-de-fluxo-tangencial-ufdf}

###### Visão geral {#visão-geral-31-.unnumbered}

A unidade UF/DF de Fluxo Tangencial (*Crossflow UF/DF*) concentra uma corrente líquida ou faz a troca do seu tampão com uma membrana descrita por coeficientes de peneiramento por componente $\sigma_{i}\in[0,1]$ (0 = totalmente retido, 1 = passa livremente). Há dois modos de operação.

- **Concentração** (*Concentration*): o volume do retentado é reduzido por um fator de concentração volumétrica VCF (volume da alimentação / volume do retentado) definido pelo usuário. Por componente, $\dot{m}_{ret,i}/\dot{m}_{feed,i}=VCF^{-\sigma_{i}}$ .

- **Diafiltração a volume constante** (*Constant-Volume Diafiltration*): N diavolumes de tampão são trocados com o volume do retentado constante. $\dot{m}_{ret,i}/\dot{m}_{in,i}=\exp\!\bigl(-N\cdot(1-\sigma_{i})\bigr)$ .

###### Valores padrão dos coeficientes de peneiramento {#valores-padrão-dos-coeficientes-de-peneiramento-.unnumbered}

Os valores sugeridos de σ dependem da massa molar: MW \< 200 Da → σ = 1 (passa livremente); 200–1000 Da → σ = 0.5 (massa molar intermediária); \> 1000 Da → σ = 0 (retido). Cada valor pode ser alterado por componente.

###### Portas {#portas-7-.unnumbered}

- **Alimentação (entrada)**.

- **Diafiltration Buffer (entrada, opcional)**: só tem sentido no modo DF; a sua composição é somada ao conteúdo do retentado antes de a lei de peneiramento ser aplicada.

- **Retentate (saída)**: produto concentrado.

- **Permeate (saída)**: líquido que atravessou a membrana + solutos removidos.

###### Parâmetros de entrada {#parâmetros-de-entrada-19-.unnumbered}

- Modo de Operação (*Operating Mode*), VCF, Diavolumes, σ padrão, Permeate Flux (kg/m²/s), Pressão Transmembrana (*Transmembrane Pressure*); tabela de σ por componente.

###### Resultados {#resultados-13-.unnumbered}

- Vazões mássicas da alimentação, do tampão, do retentado e do permeado; VCF efetivo; área de membrana necessária (calculada a partir do fluxo).

###### Modos dinâmicos de concentração e de diafiltração {#modos-dinâmicos-de-concentração-e-de-diafiltração-.unnumbered}

Dois modos de operação adicionais, **ConcentrationDynamic** e **DiafiltrationDynamic**, integram o balanço de massa da batelada no domínio do tempo com um declínio de fluxo por filtração de torta de Hermia, J(t) = J $_{0}$ / (1 + t/τ), em que o único parâmetro de incrustação ` FoulingHalfLife_s` define τ (deixe em 0 para desativar a incrustação e obter uma integração com fluxo constante). Um valor de ` MembraneArea_m2` definido pelo usuário fecha o balanço dV/dt = −J·A/ρ; a massa de cada componente no retentado segue dm $_{i}$ /dt = −σ $_{i}$ ·J·A·c $_{i}$ , o que recupera o limite analítico clássico VCF $^{1-\sigma_{i}}$ quando t → ∞. Na diafiltração dinâmica, V $_{ret}$ é mantido constante enquanto tampão novo substitui o permeado, até atingir o valor desejado de ` Diavolumes`. Quando um dos modos dinâmicos está ativo, a aba Parâmetros mostra os botões **Resultados & Gráficos…** (*Results & Charts…*) e **Exportar Séries Temporais…** (*Export Time Series…*), que abrem uma janela do OxyPlot com abas para Flux & Volume, VCF & Diavolumes, concentrações por componente, uma aba Personalizado para escolher e plotar séries e uma grade Tabela de Dados (*Data Table*), além da exportação em CSV / PNG. Os modos antigos **Concentration** e **DiafiltrationConstantVolume** foram mantidos sem alteração e produzem correntes de saída idênticas às das versões anteriores.

#### Cromatografia

###### Visão geral {#visão-geral-32-.unnumbered}

A unidade Cromatografia (*Chromatography*) modela uma coluna de leito recheado com adsorção do tipo Langmuir. Há dois modos de operação e cinco químicas predefinidas.

- **Ligação-Eluição** (*Bind-Elute*): os alvos se ligam à resina durante a carga e são recuperados no Produto durante a eluição.

- **Passagem Direta** (*Flow-Through*): os contaminantes se ligam; o produto passa sem ser retido.

- **Químicas predefinidas**: IonExchange, Affinity, HIC (interação hidrofóbica), SizeExclusion, MixedMode.

###### Modelo {#modelo-1-.unnumbered}

Cada componente recebe uma fração **RecoveryToProduct**. Os valores padrão baseados na massa molar se invertem com o modo de operação: em Ligação-Eluição, as macromoléculas se ligam e são eluídas para o produto; em Passagem Direta, as macromoléculas se ligam e ficam na coluna enquanto o produto passa. Uma **Dynamic Binding Capacity** (g/L de resina), combinada com o volume da coluna (Column Volume), dá a massa total que pode ser ligada por ciclo. A razão de carga = massa de macromoléculas na alimentação ÷ (DBC × CV) é informada, e a unidade indica **Saturated = YES** quando ela passa de 1.0, para avisar o usuário de que a capacidade da coluna foi ultrapassada e de que os cálculos de rendimento serão otimistas.

###### Portas {#portas-8-.unnumbered}

- **Alimentação (entrada)**: corrente de carga.

- **Produto (saída)**: eluato (BindElute) ou passagem direta (FlowThrough).

- **Waste (saída)**: frações de passagem direta, de stripping e de regeneração agrupadas.

###### Parâmetros de entrada {#parâmetros-de-entrada-20-.unnumbered}

- Modo de Operação (*Operating Mode*), Química, Column Volume, Dynamic Binding Capacity, Default Recovery to Product, tabela de recuperação por componente.

###### Resultados {#resultados-14-.unnumbered}

- Vazões mássicas da alimentação, do produto e do resíduo; recuperação do alvo (%), razão de carga, indicador de saturação.

###### Curva de ruptura de Thomas (modo dinâmico) {#curva-de-ruptura-de-thomas-modo-dinâmico-.unnumbered}

Um terceiro modo de operação, **BindElute_Dynamic**, substitui a verificação da razão de carga no equilíbrio por uma curva de ruptura analítica de Thomas para a etapa de carga:


\[
\frac{C}{C_{0}}=\frac{1}{1+\exp\left(\frac{k_{Th}}{Q}\left(q_{max}\,m_{resin}-C_{0}\,Q\,t\right)\right)}
\]


em que k $_{Th}$ é a constante de taxa de Thomas (`ThomasRateConstant_Lgs`, L/(g·s)), q $_{max}$ reutiliza o valor de ` DynamicBindingCapacity_gL`, m $_{resin}$ = V $_{col}$ ·ρ $_{resin}$ (com ` ResinDensity_gL`), e Q e C $_{0}$ são obtidos da alimentação do componente alvo (MW \> 5 kDa). ` LoadingTime_s` = 0 seleciona automaticamente uma duração que atinge ≈ 99 % de saturação. A rotina gera 500 amostras de t, volumes de leito Q·t/V $_{col}$ , C/C $_{0}$ , q $_{loaded}$ (t) acumulado e fração de ruptura. A aba Parâmetros mostra os botões **Resultados & Gráficos…** (*Results & Charts…*) e **Exportar Séries Temporais…** (*Export Time Series…*), que abrem uma janela do OxyPlot com uma aba Breakthrough Curve (C/C $_{0}$ em função dos volumes de leito), uma aba Cumulative Load, abas Personalizado e Tabela de Dados (*Data Table*) e exportação em CSV / PNG. Os modos antigos **BindElute** e **FlowThrough** permanecem sem alteração.

#### Cristalizador

###### Visão geral {#visão-geral-33-.unnumbered}

O Cristalizador (*Crystallizer*) divide uma corrente líquida entre uma saída Crystals e uma saída Licor-mãe (*Mother Liquor*), com base na solubilidade de um soluto selecionado em um solvente selecionado. Há três modos de operação.

- **Cristalização por resfriamento**: a temperatura de saída é especificada pelo usuário (normalmente bem abaixo da T da alimentação).

- **Cristalização evaporativa**: uma fração do solvente definida pelo usuário (Evaporation Fraction) é removida antes da verificação da solubilidade.

- **Cristalização por antissolvente**: uma segunda entrada (Antissolvente) é misturada com a alimentação; a solubilidade efetiva é reduzida pelo fator Solubility Reduction definido pelo usuário.

###### Solubilidade e rendimento {#solubilidade-e-rendimento-.unnumbered}

A solubilidade do soluto no solvente na temperatura $T$ (em K) segue a forma modificada de Van’t Hoff/Apelblat



\[
C_{sat}(T)=A+B\,(T-298)+C\,(T-298)^{2}\quad[\mathrm{g\,solute/g\,solvent}]
\]


A massa cristalizada é $\max(0,\,\dot{m}_{solute,in}-C_{sat}\cdot\dot{m}_{solvent,eff})$ , em que $\dot{m}_{solvent,eff}$ considera a evaporação, quando for o caso. O tamanho médio dos cristais é informado como um dado para o dimensionamento dos equipamentos a jusante, mas não é usado no cálculo do rendimento.

###### Solubilidade a partir do pacote de propriedades {#solubilidade-a-partir-do-pacote-de-propriedades-.unnumbered}

Quando Solubility Source está definida como Pacote de Propriedades (*Property Package*), a correlação acima não é usada. A saturação vem do equilíbrio sólido-líquido do pacote de propriedades no licor tal como ele está, com todos os componentes da alimentação e do antissolvente:



\[
\ln\left(x_{1}\gamma_{1}\right)=-\frac{\Delta H_{fus}}{R\,T}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta C_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)
\]


em que $x_{1}$ e $\gamma_{1}$ são a fração molar e o coeficiente de atividade do soluto no licor saturado, $T_{f}$ é o seu ponto de fusão, $\Delta H_{fus}$ é a sua entalpia de fusão e $\Delta C_{p}$ é a diferença entre as capacidades caloríficas do líquido e do sólido no ponto de fusão. O soluto precisa ter um ponto de fusão e uma entalpia de fusão.

Nesta opção, os três modos operam na Temperatura de Operação (*Operating Temperature*), o fator Antisolvent Solubility Reduction não é lido e o Componente Solvente (*Solvent Compound*) só é necessário no modo Evaporativo. Somente o soluto selecionado cristaliza; um aviso é mostrado quando outro componente está acima da sua própria solubilidade no licor-mãe. A saída Crystals é escrita como uma fase sólida, de modo que a Carga Térmica (*Heat Duty*) inclui o calor de cristalização. A ferramenta Solubilidade e Triagem de Solventes (*Solubility and Solvent Screening*) usa o mesmo cálculo.

Quando o soluto tem uma lista de formas sólidas (polimorfos), inserida no grupo de sólidos do editor de componentes, o campo Forma Cristalina (*Crystal Form*) seleciona a forma que cristaliza, que pode ser metaestável. Se o campo ficar vazio, são usados os dados de fusão do componente. Os resultados indicam a forma que é estável na temperatura de operação. Em qualquer caso, a Carga Térmica usa os dados de fusão do componente.

###### Portas {#portas-9-.unnumbered}

- **Alimentação (entrada)**: solução supersaturada ou que pode ser saturada.

- **Antissolvente (entrada, opcional)**: usada somente no modo Antissolvente.

- **Crystals (saída)**: produto sólido cristalino.

- **Licor-mãe (saída)**: restante saturado que contém o soluto residual, o solvente e as impurezas.

###### Parâmetros de entrada {#parâmetros-de-entrada-21-.unnumbered}

- Modo, Solubility Source (Correlação ou Pacote de Propriedades), Forma Cristalina, Componente Soluto (*Solute Compound*), Componente Solvente, Temperatura de Operação, constantes de Apelblat A/B/C, Evaporation Fraction, Antisolvent Solubility Reduction, Mean Crystal Size.

###### Resultados {#resultados-15-.unnumbered}

- C $_{sat}$ na T de operação, soluto na alimentação, massa cristalizada, massa de licor-mãe, rendimento de cristalização (%), razão de supersaturação da alimentação, cristais na suspensão (% em massa), Carga Térmica e, quando o pacote de propriedades é a fonte da solubilidade, a fração molar e o coeficiente de atividade do soluto na saturação e a temperatura de saturação do licor.

#### Purificador de Biogás

###### Visão geral {#visão-geral-34-.unnumbered}

O Purificador de Biogás (*Biogas Upgrader*) processa uma corrente de biogás bruto (normalmente 50–65 % de CH $_{4}$ , 35–50 % de CO $_{2}$ , traços de H $_{2}$ S e água) para produzir gás natural renovável (RNG) com especificação de gasoduto. Há quatro tecnologias de purificação selecionáveis, e cada uma carrega eficiências de remoção e perdas de CH $_{4}$ (slip) típicas: Lavagem com Água (*WaterScrubbing*), absorção com Amina (*Amine*), adsorção por variação de pressão (PSA) e Separação por Membranas (*MembraneSeparation*).

###### Modelo {#modelo-2-.unnumbered}

Um modelo algébrico de dois estágios divide cada componente entre uma saída de Gás Purificado (RNG) e uma saída de Gás Residual (*Off-gas*):

- **Polimento de H $_{2}$ S**: leito de ZnO ou lavagem cáustica; remoção padrão de 99 %.

- **Remoção principal de CO $_{2}$** : eficiência específica da tecnologia; a perda de CH $_{4}$ associada é enviada para o gás residual.

- **Polimento de H $_{2}$ O**: etapa opcional de secagem; remoção padrão de 98 %.

- Os inertes (N $_{2}$ , O $_{2}$ ) seguem por padrão para a corrente purificada.

###### Portas {#portas-10-.unnumbered}

- **Biogás (entrada)**: biogás bruto, normalmente vindo do Digestor Anaeróbio (*Anaerobic Digester*).

- **Gás Purificado / RNG (saída)**: metano com especificação de gasoduto (normalmente \> 95 % de CH $_{4}$ ).

- **Gás Residual (saída)**: CO $_{2}$ , H $_{2}$ S, água e o CH $_{4}$ perdido.

###### Parâmetros de entrada {#parâmetros-de-entrada-22-.unnumbered}

- Tecnologia, remoção de H $_{2}$ S, remoção de CO $_{2}$ , perda de CH $_{4}$ , remoção de H $_{2}$ O, pureza alvo de CH $_{4}$ (apenas informativa), funções de componentes para CH $_{4}$ , CO $_{2}$ , H $_{2}$ S, H $_{2}$ O, N $_{2}$ .

###### Resultados {#resultados-16-.unnumbered}

- Vazões mássicas da alimentação, do gás purificado e do gás residual; fração mássica de CH $_{4}$ no gás purificado; recuperação de CH $_{4}$ (%).

###### Observações práticas {#observações-práticas-3-.unnumbered}

- A absorção com amina oferece a maior remoção de CO $_{2}$ (\> 99 %) com perda mínima de CH $_{4}$ (\< 0.2 %), mas tem o maior custo de regeneração térmica. Os sistemas PSA e de membranas são mais simples e mais baratos de operar, mas perdem 2–3 % do CH $_{4}$ para o gás residual; esse gás costuma ser queimado ou reciclado para um oxidador a jusante.

#### Fermentador alcoólico {#sec:alcoholic_fermenter}

##### Visão geral {#visão-geral-35}

O **Fermentador Alcoólico** (*Alcoholic Fermenter*) modela a fermentação do mosto de cana em uma destilaria brasileira por rendimentos, da forma como a própria usina a contabiliza. Ele inverte a sacarose, consome uma fração definida dos açúcares redutores totais (ART, *açúcares redutores totais*) e envia o açúcar consumido para etanol, glicerol, levedura, ácido acético e álcoois superiores em parcelas definidas, enquanto o resto do açúcar consumido vai para ácido lático, que representa a contaminação bacteriana. O vinho e o gás saem na temperatura de fermentação, e o calor que as dornas precisam perder para permanecer nessa temperatura vai para uma corrente de energia.

O bloco faz parte da edição Patreon, para membros Premium+, e a paleta de objetos o lista em Açúcar e Etanol (*Sugar and Ethanol*).

##### Portas







| **Porta** | **Tipo** | **Descrição** |
|:---|:---|:---|
| Must | Entrada de matéria | O mosto de cana (caldo, melaço ou uma mistura) |
| Nutrients or Yeast | Entrada de matéria | Opcional: amônia, nutrientes ou o fermento tratado que retorna |
| Wine | Saída de matéria | O líquido fermentado |
| Gas (CO2) | Saída de matéria | O dióxido de carbono com o etanol e a água que ele arrasta |
| Calor Removido (*Heat Removed*) | Saída de energia | Opcional: a carga térmica de resfriamento das dornas |



##### Componentes

O bloco encontra cada componente pelo seu número CAS e, quando o número CAS não corresponde, pelo seu nome: água, sacarose, glicose, frutose, etanol, dióxido de carbono, amônia, glicerol, ácido acético e ácido lático. Um componente cujo nome contém “yeast” (ou cujo número CAS começa com BIO-YEAST) é a levedura, e os álcoois superiores são um único componente que representa o óleo fúsel. Se você deixar o Componente de Álcool Superior (*Higher Alcohol Compound*) em automático, o bloco usa o primeiro que encontrar entre álcool isoamílico, 2-metil-1-butanol, isobutanol e 1-propanol.

A simulação deve ter água, etanol, dióxido de carbono e glicose ou frutose. Cada produto com uma fração acima de zero também deve estar na simulação, portanto, se você não quiser um produto, defina sua fração como zero. O nitrogênio da levedura (e de qualquer produto com nitrogênio) vem da amônia. Se a simulação não tiver amônia e tiver os não-açúcares orgânicos da cana do pacote de açúcar, o bloco retira o nitrogênio da levedura dos não-açúcares, em massa.

##### Modelo

###### Inversão:

a fração definida da sacarose consome água e se transforma em glicose e frutose:


\[
\mathrm{C_{12}H_{22}O_{11} + H_2O \rightarrow C_6H_{12}O_6\ (glucose) + C_6H_{12}O_6\ (fructose)}
\]


###### Consumo:

o bloco consome a fração definida da glicose e da frutose, na proporção de suas vazões. O ART alimentado é a hexose da alimentação após a inversão, em base de hexose (C$_6$H$_{12}$O$_6$).

###### Destino do açúcar consumido:

cada produto $p$ recebe sua fração $s_p$ da hexose consumida, e o ácido lático fica com o que as outras frações deixam:


\[
s_{\mathrm{lactic}} = 1 - s_{\mathrm{ethanol}} - s_{\mathrm{glycerol}} - s_{\mathrm{yeast}} - s_{\mathrm{acetic}} - s_{\mathrm{higher\ alcohols}}
\]


Cada rota converte a hexose em seu produto apenas com dióxido de carbono e água (e amônia para o nitrogênio), sem oxigênio, como faz uma fermentação anaeróbia. Os mols de produto por mol de hexose conservam os elétrons do açúcar:


\[
\gamma_p = 4C + H - 2O - 3N, \qquad
\nu_p = \frac{24}{\gamma_p}, \qquad
\nu_{\mathrm{CO_2}} = 6 - \nu_p C, \qquad
\nu_{\mathrm{H_2O}} = \frac{12 + 3\nu_p N - \nu_p H}{2}
\]


onde $C$, $H$, $O$ e $N$ são os átomos do produto e 24 é o grau de redução da hexose. O etanol fornece a equação de Gay-Lussac, C$_6$H$_{12}$O$_6$ $\rightarrow$ 2 C$_2$H$_5$OH + 2 CO$_2$; o glicerol fornece 7 C$_6$H$_{12}$O$_6$ + 6 H$_2$O $\rightarrow$ 12 C$_3$H$_8$O$_3$ + 6 CO$_2$; o ácido acético rende 3 mols e o ácido lático 2 mols por mol de hexose, sem dióxido de carbono. A levedura segue sua fórmula no banco de dados de componentes, com seu nitrogênio vindo da amônia ou dos não-açúcares.

###### Vinho e gás:

o bloco faz o flash dos produtos na temperatura de fermentação e na pressão de entrada menos a queda de pressão. O vapor vai para a saída de gás, de modo que o gás leva o etanol e a água que o dióxido de carbono arrasta, e o líquido vai para o vinho.

###### Calor removido:

o calor que sai das dornas é a entalpia da alimentação menos a entalpia do vinho e do gás, menos o calor de reação a 25 $^\circ$C:


\[
Q_{\mathrm{removed}} = H_{\mathrm{in}} - H_{\mathrm{wine}} - H_{\mathrm{gas}} - \sum_i (n_i^{\mathrm{out}} - n_i^{\mathrm{in}})\,\Delta H_{f,i}
\]


As entalpias de formação dos açúcares em água e dos produtos líquidos vêm das tabelas NBS de propriedades termodinâmicas químicas (Wagman et al., 1982), porque os valores de gás ideal dos bancos de dados de componentes vêm de estimativas que não capturam o calor de fermentação dos açúcares. O bloco leva cada valor ao estado de referência do pacote de propriedades, de modo que o resultado concorda com as entalpias das correntes.

###### Tamanho das dornas:

após cada cálculo, o bloco estima as dornas para as ferramentas de CAD e para a estimativa de custo: o vinho permanece 8 horas em dornas que ficam 85 % cheias, com até 1500 m$^3$ cada e uma altura de 1.2 diâmetros.

##### Entradas







| **Entrada** | **Padrão** | **Descrição** |
|:---|:---|:---|
| Fermentation Temperature | 34 $^\circ$C | Temperatura do vinho e do gás |
| Queda de Pressão (*Pressure Drop*) | 0 | A partir da menor pressão de entrada |
| Sucrose Inversion | 100 % | Fração da sacarose invertida |
| Consumption of the Total Reducing Sugars (ART) | 99.5 % | Fração da hexose consumida |
| Ethanol (Fermentation Efficiency) | 90 % do ART | Fração do ART consumido que vai para etanol |
| Glycerol | 4 % do ART |  |
| Yeast Growth | 1.5 % do ART |  |
| Ácido Acético (*Acetic Acid*) | 0.4 % do ART |  |
| Higher Alcohols | 0.3 % do ART |  |
| Componente de Álcool Superior (*Higher Alcohol Compound*) | Automático | O componente que representa o óleo fúsel |



Com os valores padrão, 3.8 % do ART consumido vai para ácido lático.

##### Resultados

Ver Resultados (*View Results*) mostra o ART alimentado, consumido e restante no vinho; a fração que foi para ácido lático; o etanol produzido, o etanol teórico do ART alimentado (0.511 kg por kg de ART) e o rendimento da fermentação, que é a razão entre os dois; o teor de etanol do vinho e a fração do etanol que o gás leva; o dióxido de carbono e cada subproduto formado; o calor removido, por kg de ART consumido e por kg de etanol produzido; e o erro do balanço de massa. O gráfico Destination of the Consumed Sugars mostra as frações em escala logarítmica.

##### Limitações

- O bloco trabalha por rendimentos. Ele não modela a cinética, a inibição pelo etanol nem o crescimento da levedura no tempo, portanto você define os rendimentos a partir da planta ou da literatura.

- A levedura que volta das centrífugas entra pela segunda entrada e sai no vinho. O bloco não a separa.

