# Operações unitárias

#### **Misturador**

##### Visão geral

O Misturador (*Mixer*) é uma operação unitária que combina duas ou mais correntes de matéria em uma única corrente de saída. Ele faz balanços rigorosos de massa e energia sobre todas as alimentações conectadas e calcula a composição, a temperatura, a pressão e a entalpia de saída a partir de princípios fundamentais. O misturador é uma unidade passiva: ele não adiciona trabalho de eixo, calor nem pressão, e modela um ponto de mistura adiabático ideal.

##### Conexões

O misturador aceita até seis correntes de matéria de entrada e produz exatamente uma corrente de matéria de saída. Pelo menos uma entrada e a saída precisam estar conectadas para que o cálculo prossiga.

| **Porta**   | **Sentido** | **Tipo** | **Descrição**                     |
|:------------|:------------|:---------|:----------------------------------|
| Entrada 1–6 | Entrada     | Matéria  | Até seis correntes de alimentação |
| Saída       | Saída       | Matéria  | Corrente misturada combinada      |

Conexões do misturador

##### Cálculo

O misturador resolve os seguintes balanços sobre todas as $N$ correntes de entrada conectadas, indexadas por $k$ .

###### Vazão mássica total: {#vazão-mássica-total-.unnumbered}



\[
\dot{m}_{\text{out}}=\sum_{k=1}^{N}\dot{m}_{k}
\]


###### Frações mássicas dos componentes (regra de mistura em base mássica): {#frações-mássicas-dos-componentes-regra-de-mistura-em-base-mássica-.unnumbered}



\[
w_{i,\text{out}}=\frac{{\displaystyle \sum_{k=1}^{N}\dot{m}_{k}\,w_{i,k}}}{\dot{m}_{\text{out}}}
\]


em que $w_{i,k}$ é a fração mássica do componente $i$ na corrente $k$ .

###### Entalpia específica (balanço de energia, adiabático): {#entalpia-específica-balanço-de-energia-adiabático-.unnumbered}



\[
h_{\text{out}}=\frac{{\displaystyle \sum_{k=1}^{N}\dot{m}_{k}\,h_{k}}}{\dot{m}_{\text{out}}}
\]


##### Pressão de saída (configurável pelo usuário)

A temperatura e o estado de fase da saída não são definidos diretamente. A corrente de saída passa por um cálculo de flash nos valores calculados de $(P_{\text{out}},h_{\text{out}})$ , e o pacote de propriedades termodinâmicas determina a temperatura e as frações de fase.

Quando apenas uma corrente de entrada tem vazão diferente de zero, a saída recebe diretamente os valores dessa corrente, sem um flash de mistura, o que melhora a eficiência computacional.

##### Modo de cálculo da pressão

Como as correntes de entrada podem chegar com pressões diferentes, o usuário deve escolher como a pressão de saída é determinada:

| **Modo** | **Descrição** |
|:---|:---|
| Mínimo (*Minimum*) (padrão) | A pressão de saída é igual à menor pressão entre todas as correntes de entrada conectadas. Esta é a escolha fisicamente conservadora, porque representa o nível de pressão em que todas as correntes podem coexistir sem refluxo. |
| Máximo (*Maximum*) | A pressão de saída é igual à maior pressão entre todas as correntes de entrada. É útil para modelar um ponto de mistura a jusante de uma válvula de retenção, em que a corrente de maior pressão define a pressão do sistema. |
| Médio (*Average*) | A pressão de saída é a média aritmética de todas as pressões de entrada. É adequado como aproximação quando as pressões de entrada são próximas umas das outras. |

Modos de cálculo da pressão do misturador

##### Modo dinâmico

O misturador suporta simulação dinâmica. No modo dinâmico, a pressão de saída é propagada de volta para todas as correntes de entrada (em vez de ser derivada delas), por isso os equipamentos a montante determinam a pressão. Os balanços de massa e energia continuam idênticos aos do estado estacionário.

#### **Divisor**

##### Visão geral

O Divisor (*Splitter*) divide uma única corrente de matéria em duas ou três correntes de saída. Todas as saídas têm a mesma temperatura, pressão, composição e entalpia específica da entrada. O divisor não faz separação de fases, troca de calor nem mudança de composição. Ele é um dispositivo puramente mecânico de distribuição de vazão, análogo a um tê de tubulação ou a um manifold.

##### Conexões

O divisor tem uma corrente de matéria de entrada e até três correntes de matéria de saída. As portas de saída devem ser conectadas em sequência: a porta 2 só pode ser usada se a porta 1 já estiver conectada, e a porta 3 só pode ser usada se a porta 2 já estiver conectada.

| **Porta** | **Sentido** | **Tipo** | **Descrição**                           |
|:----------|:------------|:---------|:----------------------------------------|
| Entrada   | Entrada     | Matéria  | Corrente de alimentação única           |
| Saída 1   | Saída       | Matéria  | Primeira corrente de produto            |
| Saída 2   | Saída       | Matéria  | Segunda corrente de produto (opcional)  |
| Saída 3   | Saída       | Matéria  | Terceira corrente de produto (opcional) |

Conexões do divisor

##### Modos de operação

O divisor suporta três modos de operação, que controlam como as vazões de saída são especificadas:

| **Modo** | **Descrição** |
|:---|:---|
| Razões de Divisão (*Split Ratios*) (padrão) | O usuário especifica as frações de divisão adimensionais $\alpha_1, \alpha_2, \ldots$ de cada saída. As frações devem somar 1. A última fração é sempre calculada automaticamente como o complemento das outras. |
| Stream Mass Flow Specification | O usuário especifica a vazão mássica (kg/s) das saídas 1 e (opcionalmente) 2. A saída restante recebe o balanço da vazão mássica de entrada. As vazões especificadas não podem exceder a vazão mássica total de entrada. |
| Stream Mole Flow Specification | O usuário especifica a vazão molar (kmol/s) das saídas 1 e (opcionalmente) 2. A saída restante recebe o balanço da vazão molar de entrada. As vazões especificadas não podem exceder a vazão molar total de entrada. |

Modos de operação do divisor

##### Cálculo

###### Modo Razões de Divisão (*Split Ratios*): vazões mássicas de saída {#modo-razões-de-divisão-split-ratios-vazões-mássicas-de-saída-.unnumbered}



\[
\dot{m}_{i}=\alpha_{i}\,\dot{m}_{\text{in}},\qquad\sum_{i=1}^{n}\alpha_{i}=1
\]


A última fração de divisão é sempre calculada como o complemento:



\[
\alpha_{n}=1-\sum_{i=1}^{n-1}\alpha_{i}
\]


###### Modo Stream Mass Flow Specification: {#modo-stream-mass-flow-specification-.unnumbered}



\[
\begin{align}
\dot{m}_{1} & =\dot{m}_{\text{spec},1}\\
\dot{m}_{2} & =\dot{m}_{\text{spec},2}\quad\text{(if three outlets)}\\
\dot{m}_{n} & =\dot{m}_{\text{in}}-\sum_{i=1}^{n-1}\dot{m}_{\text{spec},i}
\end{align}
\]


com a restrição $\dot{m}{\text{spec},1}+\dot{m}{\text{spec},2}\leq\dot{m}_{\text{in}}$ .

###### Modo Stream Mole Flow Specification {#modo-stream-mole-flow-specification-.unnumbered}

Estrutura idêntica à da especificação de vazão mássica, aplicada às vazões molares $\dot{n}_{i}$ .

###### Propagação das propriedades {#propagação-das-propriedades-.unnumbered}

Para cada saída $i$ , qualquer que seja o modo:



\[
T_{i}=T_{\text{in}},\quad P_{i}=P_{\text{in}},\quad h_{i}=h_{\text{in}},\quad x_{c,i}=x_{c,\text{in}}\;\forall c
\]


As correntes de saída não passam por nenhum cálculo de flash: elas herdam exatamente o estado de fase e a composição da entrada.

##### Especificações das frações de divisão

| **Propriedade** | **Acesso** | **Descrição** |
|:---|:---|:---|
| $\alpha_1$ (SR1) | Leitura/escrita | Fração de divisão da Saída 1 |
| $\alpha_2$ (SR2) | Leitura/escrita | Fração de divisão da Saída 2 (apenas no modo com três saídas) |
| $\alpha_3$ (SR3) | Somente leitura | Complemento calculado automaticamente: $1 - \alpha_1 - \alpha_2$ |

Propriedades das frações de divisão

##### Modo dinâmico

O divisor suporta simulação dinâmica. No modo dinâmico, a vazão de entrada é recalculada como a soma de todas as vazões de saída, o que permite que as especificações de pressão a jusante determinem a divisão. A composição e as propriedades térmicas continuam sendo propagadas sem alteração da entrada para todas as saídas.

##### Restrições e validação

As portas de saída devem ser conectadas em sequência.

No modo Razões de Divisão (*Split Ratios*), todas as frações devem estar em $[0,1]$ e somar 1.

Nos modos de especificação de vazão mássica ou molar, a soma das vazões de saída especificadas não pode exceder a vazão total de entrada; se essa restrição for violada, a simulação gera um erro.

#### **Vaso separador**

##### Visão geral

O Vaso Separador (*Separator Vessel*), também conhecido como tambor de flash, é uma operação unitária que separa uma corrente de alimentação mista nas suas fases vapor e líquida com base no equilíbrio termodinâmico. Ele é um dos equipamentos mais usados na simulação de processos químicos e representa os vasos em que uma redução de pressão ou a adição/remoção de calor faz uma alimentação vaporizar ou condensar parcialmente, para que as fases resultantes sejam coletadas separadamente.

No DWSIM, o vaso separador aceita até seis correntes de matéria de entrada e uma corrente de energia (calor) opcional. Ele produz até quatro correntes de matéria de saída, uma para a fase vapor, uma ou duas para as fases líquidas e uma saída auxiliar, além de uma corrente de energia de saída opcional.

##### Modos de operação

O Vaso Separador (*Separator Vessel*) suporta dois modos de separação de fases:

- **Two-Phase Separation**: o vaso separa a alimentação em uma fase vapor e uma única fase líquida. Este é o modo padrão para a maioria das aplicações de tambores de flash.

- **Three-Phase Separation:** o vaso separa a alimentação em uma fase vapor, uma fase líquida leve e uma fase líquida pesada. Este modo é usado quando se formam duas fases líquidas imiscíveis (por exemplo, uma fase aquosa e uma fase orgânica). O líquido mais leve (menor densidade) vai para a primeira saída de líquido, e o líquido mais pesado (maior densidade) vai para a segunda saída de líquido. Se houver material na fase sólida, ele é distribuído entre as saídas de líquido proporcionalmente às respectivas vazões mássicas.

##### Modos de cálculo

Há quatro modos de cálculo disponíveis, e cada um define como as condições do equilíbrio de flash são determinadas:

- **Adiabático (*Adiabatic*):** O vaso opera sem troca de calor com a vizinhança. Quando há várias correntes de entrada, elas são misturadas, e um flash pressão-entalpia (PH) é realizado nas condições da mistura. Quando há uma única corrente de entrada, as condições de saída são iguais às de entrada, sem um cálculo de equilíbrio adicional.

- **Legado (*Legacy*):** A separação é realizada a uma temperatura e uma pressão especificadas. O usuário pode substituir a temperatura de entrada, a pressão de entrada ou ambas. Se uma corrente de energia estiver conectada, a sua carga térmica é somada ao sistema antes do cálculo de flash.

- **Isotérmico (Aquecimento/Resfriamento)** (*Isothermic (Heating/Cooling)*): Uma quantidade especificada de calor é adicionada ao sistema ou removida dele enquanto a temperatura é mantida constante. O vaso ajusta a sua pressão de operação para satisfazer o balanço de energia na temperatura dada.

- **Isobárico (Aquecimento/Resfriamento) (*Isobaric (Heating/Cooling)*):** Uma quantidade especificada de calor é adicionada ao sistema ou removida dele enquanto a pressão é mantida constante. O vaso ajusta a sua temperatura de operação para satisfazer o balanço de energia na pressão dada.

##### Tratamento da pressão de entrada

Quando várias correntes de entrada estão conectadas, o vaso precisa determinar uma única pressão de operação para o cálculo de flash. Há três opções disponíveis:

- **Mínimo (padrão)** (*Minimum*): Usa a menor pressão entre todas as correntes de entrada conectadas.

- **Máximo (*Maximum*):** Usa a maior pressão entre todas as correntes de entrada conectadas.

- **Médio (*Average*):** Usa a média aritmética das pressões de todas as correntes de entrada.

##### Transferência de calor e correntes de energia

Uma corrente de energia de entrada opcional pode ser conectada para fornecer calor ao vaso ou remover calor dele. Além disso, há uma opção de balanço térmico rigoroso, que considera a transferência de calor através das paredes do vaso, incluindo a condutividade térmica do material da parede, as camadas de isolamento, a temperatura ambiente e, opcionalmente, a radiação solar. Quando essa opção está ativada, o balanço térmico rigoroso calcula os coeficientes de transferência de calor interno e externo e ajusta o balanço de energia do vaso de acordo com eles.

##### Dimensionamento do vaso

O Vaso Separador (*Separator Vessel*) inclui cálculos de dimensionamento embutidos para as orientações vertical e horizontal. A rotina de dimensionamento estima o diâmetro e o comprimento (ou a altura) do vaso com base na velocidade de desprendimento do vapor, que é uma função da diferença entre as densidades do líquido e do vapor. Os principais parâmetros de dimensionamento são:

- **Razão de Dimensões (*Dimension Ratio*):** A razão entre o comprimento e o diâmetro (padrão: 3).

- **Fator de Surge (*Surge Factor*):** Um multiplicador de sobredimensionamento aplicado ao volume calculado (padrão: 1.2).

- **Tempo de Residência (*Residence Time*):** O tempo de residência do líquido necessário, em segundos (padrão: 5 s).

- **Espessura da Parede (*Wall Thickness*):** A espessura do casco do vaso, em metros (padrão: 0.01 m).

- **Material da Parede (*Wall Material*):** As opções são Aço (*Steel*), Aço Carbono (*Carbon Steel*), Ferro Fundido (*Cast Iron*), Aço Inoxidável (*Stainless Steel*) e Cobre Comercial (*Commercial Copper*).

- **Tipo de Tampo (*Head Type*):** A geometria dos tampos do vaso, como elipsoidal (2:1), hemisférico ou torisférico (ASME F&D).

Os diâmetros dos bocais de entrada, de saída de vapor e de saída de líquido também são estimados com base em restrições de velocidade.

##### Modo dinâmico

O Vaso Separador (*Separator Vessel*) permite a simulação dinâmica (dependente do tempo). No modo dinâmico, o vaso acompanha ao longo do tempo o inventário (holdup) de líquido e de vapor no seu interior, e o nível de líquido muda conforme as vazões de entrada e de saída variam. Os principais parâmetros dinâmicos são o volume do vaso, o nível de líquido, a pressão de operação e uma restrição de pressão mínima. O conteúdo do vaso pode ser inicializado a partir de uma corrente de entrada ou zerado (vaso vazio) no início de uma execução dinâmica.

#### Válvula de segurança (válvula de segurança de pressão / válvula de alívio) {#válvula-de-segurança-válvula-de-segurança-de-pressão-válvula-de-alívio}

##### Visão geral

A válvula de segurança (*Safety Valve*), também chamada de válvula de segurança de pressão (PSV, *Pressure Safety Valve*) ou válvula de alívio (*Relief Valve*), é uma operação unitária projetada para simulações dinâmicas. Ela modela um dispositivo de alívio de pressão acionado por mola, destinado a proteger equipamentos pressurizados (como vasos separadores, tubulações, tanques e reatores) contra pressões acima dos limites seguros de operação. Quando a pressão de entrada sobe acima de um set point definido pelo usuário, a válvula abre progressivamente e deixa o fluido escoar até que a pressão seja aliviada. Quando a pressão volta a ficar abaixo do set point, a válvula fecha.

No DWSIM, a válvula de segurança é classificada como um modificador de pressão e usa o prefixo de nome "PSV-". Ela se conecta ao equipamento pressurizado pelo lado de entrada e, pelo lado de saída, a um coletor de alívio a jusante, a um tambor de blowdown ou à atmosfera. Como ela foi construída especificamente para a simulação dinâmica, o seu método Calculate de estado estacionário não faz nenhum cálculo: a válvula só atua durante as execuções do integrador dinâmico.

##### Conexões

A válvula de segurança tem duas portas de conexão:

| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Entrada | Entrada | Conectada ao equipamento pressurizado (vaso, tubulação etc.) |
| Saída | Saída | Conectada ao destino do alívio (sistema de blowdown, tocha, atmosfera) |

Portas de conexão da válvula de segurança

As correntes de entrada e de saída precisam ter o tipo de especificação dinâmica definido como Pressão para que a válvula funcione corretamente durante a simulação dinâmica.

##### Set points de pressão

Dois limites de pressão governam o comportamento da válvula:

- **Pressão de Set-Point (*Set Point Pressure*):** A pressão em que a válvula começa a abrir. Abaixo dessa pressão, a válvula permanece totalmente fechada e não passa nenhuma vazão por ela.

- **Pressão de Abertura Total (*Fully Opened Pressure*):** A pressão em que a válvula atinge a sua abertura máxima. Entre o set point e esse valor, a abertura da válvula varia continuamente.

A porcentagem de abertura da válvula é calculada como:



\[
\text{Opening} (\%) = \frac{P_{\text{inlet}} - P_{\text{set point}}}{P_{\text{fully opened}} - P_{\text{set point}}}
\]


Esse valor é limitado entre 0% (totalmente fechada) e 100% (totalmente aberta), o que fornece uma ação modulante em vez de um simples comportamento liga/desliga.

| **Letra** | **Área (in<sup>2</sup>)** | **Área (cm<sup>2</sup>)** |
|:----------|--------------------------:|--------------------------:|
| D         |                      0.11 |                      0.71 |
| E         |                      0.20 |                      1.26 |
| F         |                      0.31 |                      1.98 |
| G         |                      0.50 |                      3.24 |
| H         |                      0.79 |                      5.06 |
| J         |                      1.29 |                      8.30 |
| K         |                      1.84 |                     11.85 |
| L         |                      2.85 |                     18.40 |
| M         |                      3.60 |                     23.23 |
| N         |                      4.34 |                     28.00 |
| P         |                      6.38 |                     41.16 |
| Q         |                     11.05 |                     71.29 |
| R         |                     16.00 |                    103.22 |
| T         |                     26.00 |                    167.74 |

Tamanhos de orifício padrão da API 526

##### Coeficientes de correção

Três coeficientes adimensionais permitem que o usuário considere os desvios reais em relação ao escoamento ideal em bocal:

- **Coeficiente de Descarga (*Discharge Coefficient*) ( $K_{d}$ ):** Considera as perdas devidas à geometria real da válvula em comparação com um bocal ideal. Padrão: 1.0.

- **Coeficiente de Contrapressão (*Back Pressure Coefficient*) ( $K_{b}$ ):** Corrige o efeito da pressão a jusante (contrapressão) sobre a capacidade de alívio da válvula, o que é particularmente importante para válvulas balanceadas com fole ou operadas por piloto. Padrão: 1.0.

- **Coeficiente de Viscosidade (*Viscosity Coefficient*) ( $K_{v}$ ):** Corrige o efeito da viscosidade do fluido sobre o escoamento pelo orifício, o que é relevante para líquidos muito viscosos. Padrão: 1.0.

##### Curvas características da válvula

A relação entre a porcentagem de abertura da válvula e o seu coeficiente de vazão efetivo ( $K_{v}/K_{v,\text{max}}$ ) pode ser configurada com um de cinco tipos de característica:

- **Linear:** O coeficiente de vazão é diretamente proporcional à porcentagem de abertura. Este é o padrão.

- **Igual Porcentagem (*Equal Percentage*):** O coeficiente de vazão segue uma curva exponencial, que produz pequenas variações de vazão em aberturas pequenas e grandes variações perto da abertura total. Um parâmetro característico controla a forma da curva.

- **Abertura Rápida (*Quick Opening*):** O coeficiente de vazão segue uma curva de raiz quadrada, que produz um grande aumento inicial de vazão em aberturas pequenas, e esse aumento diminui à medida que a válvula abre mais.

- **Expressão Definida pelo Usuário (*User-Defined Expression*):** Uma expressão matemática é avaliada durante a execução. A variável $OP$ representa a porcentagem de abertura (0–100), e as funções matemáticas padrão estão disponíveis.

- **Tabela de Dados (*Data Table*):** O usuário fornece uma tabela de pares de porcentagem de abertura e porcentagem de $K_{v}/K_{v,\text{max}}$ , e a válvula interpola entre eles durante a simulação.

As equações correspondentes são:



\[
K_{vc} = \frac{OP}{100} \quad \text{(Linear)}
\]




\[
K_{vc} = R^{\left(\frac{OP}{100} - 1\right)} \quad \text{(Equal Percentage, where } R \text{ is the characteristic parameter)}
\]




\[
K_{vc} = \sqrt{\frac{OP}{100}} \quad \text{(Quick Opening)}
\]


##### Cálculo da vazão

Em cada passo de tempo dinâmico, a válvula determina a vazão mássica pelo orifício com base na fase do fluido de entrada.

- **Escoamento de vapor (gás)**: A válvula primeiro verifica se o escoamento é crítico (sônico), comparando a razão entre as pressões de saída e de entrada com a razão de pressão crítica:



\[
r_c = \left(\frac{2}{\gamma + 1}\right)^{\frac{\gamma}{\gamma - 1}}
\]


onde $\gamma=C_{p}/C_{v}$ é a razão entre as capacidades caloríficas do gás.

- **Escoamento crítico** (quando $P_{2}/P_{1}\geq r_{c}$ ):



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot K_b \cdot
\sqrt{\frac{P_1 \cdot \gamma}{v_1} \cdot
\left(\frac{2}{\gamma + 1}\right)^{\frac{\gamma - 1}{\gamma + 1}}}
\]


- **Escoamento não crítico** (quando $P_{2}/P_{1}<r_{c}$ ):



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot
\sqrt{\frac{P_1}{v_1} \cdot \frac{2\gamma}{\gamma + 1} \cdot
\left[\left(\frac{P_2}{P_1}\right)^{\frac{2}{\gamma}} -
\left(\frac{P_2}{P_1}\right)^{\frac{\gamma + 1}{\gamma}}\right]}
\]


- **Escoamento de líquido:**



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot K_v \cdot
\sqrt{2 \cdot (P_1 - P_2) \cdot \rho}
\]


onde $A$ é a área do orifício, $P_{1}$ e $P_{2}$ são as pressões de entrada e de saída, $v_{1}$ é o volume específico na entrada e \$\rho\$ é a densidade do líquido na entrada.

A expansão através da válvula é tratada como isentálpica: a entalpia da corrente de saída é igual à entalpia da corrente de entrada, e a composição do fluido é preservada sem alteração.

**Nota:** Atualmente, a válvula não permite o escoamento bifásico (mistura de vapor e líquido). Se a fração de vapor na entrada estiver entre 0.01 e 0.99, o cálculo vai gerar um erro.

##### Resumo das principais especificações

| **Propriedade** | **Descrição** | **Padrão** |
|:---|:---|:--:|
| Pressão de Set-Point | Pressão em que a válvula começa a abrir | 0 Pa |
| Pressão de Abertura Total | Pressão em que a válvula está 100% aberta | 0 Pa |
| Área do Orifício | Área efetiva de escoamento do bocal da válvula | 0.71 cm<sup>2</sup> (letra D) |
| Coeficiente de Descarga ($K_d$) | Correção da perda de escoamento pela geometria | 1.0 |
| Coeficiente de Contrapressão ($K_b$) | Correção pela pressão a jusante | 1.0 |
| Coeficiente de Viscosidade ($K_v$) | Correção pela viscosidade do fluido | 1.0 |
| Tipo de característica | Curva da relação entre abertura e $K_v$ | Linear |

Principais especificações da válvula de segurança

##### Observações de uso

- A válvula de segurança só atua durante as execuções da simulação dinâmica. No modo de estado estacionário, ela não faz nenhum cálculo.

- Conecte a porta de entrada a uma operação unitária pressurizada (vaso separador, segmento de tubulação, tanque) e a saída ao destino do alívio.

- As duas correntes conectadas precisam usar o tipo de especificação dinâmica **Pressão** (*Pressure*).

- Defina a pressão de set point como a pressão máxima de trabalho admissível (PMTA, ou MAWP) do equipamento ou como o limite de alívio desejado, e a pressão de abertura total como a pressão de acumulação (tipicamente 10–21% acima do set point, de acordo com as normas aplicáveis).

- Selecione o tamanho de orifício da API 526 adequado ou use o utilitário embutido de dimensionamento de PSV para determinar a área de orifício correta para o seu cenário.

- Ajuste os coeficientes de correção com base nos dados do fabricante da válvula ou na norma aplicável (API 520/521).

##### Área do orifício

A área do orifício define a área efetiva de escoamento da válvula quando ela está totalmente aberta. O usuário pode informar um valor próprio ou selecionar uma das designações por letra dos orifícios padrão da API 526:

#### **Tanque**

No DWSIM, o modelo de Tanque (*Tank*) aplica uma queda de pressão especificada pelo usuário ao fluido de processo, a temperatura constante (operação adiabática).

###### *Parâmetros de entrada* {#parâmetros-de-entrada-1-.unnumbered}

- Queda de pressão: diferença de pressão entre as correntes de saída e de entrada.

###### *Método de cálculo* {#método-de-cálculo-1-.unnumbered}

A pressão de saída é calculada como a pressão de entrada menos a queda de pressão especificada. A temperatura é considerada constante (sem troca de calor). Em seguida, um flash TP é realizado nas condições de saída para determinar a distribuição de fases e as propriedades termodinâmicas da corrente de saída.

###### *Parâmetros de saída* {#parâmetros-de-saída-2-.unnumbered}

Este objeto não tem parâmetros de saída.

#### **Segmento de tubulação**

A operação unitária Segmento de Tubulação (*Pipe Segment*) modela o escoamento monofásico e bifásico de fluidos em sistemas de tubulação, calculando a queda de pressão e a transferência de calor ao longo do comprimento do tubo. Várias correlações de queda de pressão de uso amplo estão disponíveis (veja abaixo). O perfil térmico pode ser calculado rigorosamente quando o usuário especifica os coeficientes de transferência de calor e as condições ambientes. Quando vários segmentos de tubulação são combinados com a operação lógica Reciclo, é possível modelar redes de tubulação complexas (por exemplo, sistemas de distribuição de água).

A tubulação é dividida em seções, e cada uma delas pode representar um tubo reto, um acessório (válvula, cotovelo, tê etc.) ou uma mudança de elevação. Cada seção é ainda discretizada em um número de incrementos especificado pelo usuário para a integração numérica dos perfis de pressão e de temperatura.

###### *Parâmetros de entrada* {#parâmetros-de-entrada-2-.unnumbered}

- Perfil hidráulico: o editor do perfil hidráulico da tubulação permite que o usuário defina, para cada seção, o tipo (tubo reto, acessório etc.), o número de incrementos de cálculo, o material do tubo, o comprimento, a mudança de elevação, os diâmetros interno e externo e, para uma seção reta, o seu azimute em planta.

- Correlação de queda de pressão: selecione o modelo que será usado no cálculo da queda de pressão no segmento de tubulação.

- Perfil térmico: no editor do perfil térmico, é possível definir como o perfil de temperatura na tubulação deve ser calculado. As configurações desta janela valem para o segmento de tubulação **inteiro**. As alterações são salvas automaticamente.

###### *Desenho do traçado em 2.5D* {#desenho-do-traçado-em-2.5d-.unnumbered}

O botão Desenhar em 2.5D (*Draw in 2.5D*) do editor do perfil hidráulico abre o traçado da tubulação em uma vista 2.5D, na Interface Clássica e na Interface Multiplataforma. A vista funciona como o Editor da Planta (*Plant Designer*) da Rede de Tubulações (*Pipe Network*): cada seção reta é um trecho que começa onde o anterior termina, o seu comprimento e a sua mudança de elevação definem quanto ele avança e quanto ele sobe, e o seu azimute define a sua direção em planta, em graus a partir do leste (+X) em direção ao norte (+Y). Os acessórios ficam nos pontos entre os trechos, e a vista os desenha no plano da tubulação como um isométrico de tubulação faz: as hastes das válvulas apontam para cima, as curvas arredondam os cantos, e as reduções, os tês, os orifícios, a entrada e a saída têm símbolos próprios. O cálculo não lê o azimute, por isso o traçado em planta não altera os resultados.

Com a ferramenta de tubo, o usuário desenha o traçado sobre uma grade de cubos, um canto por clique, e os controles Nível (*Level*), Passo (*Step*), Encaixar (*Snap*) e de eixo funcionam como no Editor da Planta. Quando um acessório é escolhido na caixa Acessório (*Fitting*), um clique em um ponto o coloca ali. As caixas de tubo e de material definem o tamanho e o material da parede dos trechos que o usuário desenhar em seguida e dos trechos que estiverem selecionados. Aplicar ao Perfil (*Apply to Profile*) grava o desenho de volta no perfil como seções, em ordem a partir da entrada, e o editor as mostra imediatamente. Se a opção Cotovelos nos Novos Cantos (*Elbows at New Corners*) estiver marcada, Aplicar ao Perfil também adiciona um cotovelo em cada canto novo que não tiver uma curva. Quando uma seção vem do perfil, ela mantém os seus incrementos, a sua rugosidade e a condutividade da sua parede. Ler Perfil (*Read Profile*) desenha o perfil de novo, e tanto Ler Perfil quanto Fechar (*Close*) perguntam antes de descartar alterações que o usuário ainda não aplicou.

Quando Elevações (*Elevations*) está ativado, a vista marca cada trecho horizontal de tubulação que fica acima ou abaixo do nível 0 com uma linha tracejada até o nível 0 e com a sua elevação em relação a ele, por exemplo EL +5.00 m. O nível 0 é a altura da entrada. Rótulos (*Labels*) mostra os nomes dos acessórios, Tamanhos (*Sizes*) acrescenta os tamanhos dos tubos, e Exportar PNG (*Export PNG*) salva a vista como uma imagem.

O perfil também guarda o ponto em que a tubulação começa na planta. Quando o assistente Importar Segmento de Tubulação de um Isométrico (*Import Pipe Segment from Piping Isometric*) ou a Rede de Tubulações grava um perfil, ele dá a cada trecho o seu azimute e ao perfil o seu ponto inicial, para que a vista 2.5D e o modelo 3D desenhem a tubulação onde o isométrico ou a rede a coloca.




![O traçado de um segmento de tubulação na vista 2.5D da Interface Clássica, com as suas válvulas gaveta, de retenção e de esfera, as curvas nos seus cantos e a elevação do seu trecho superior.](images/screens_pipe/route_designer.png)

*O traçado de um segmento de tubulação na vista 2.5D da Interface Clássica, com as suas válvulas gaveta, de retenção e de esfera, as curvas nos seus cantos e a elevação do seu trecho superior.*



###### *Método de cálculo* {#método-de-cálculo-2-.unnumbered}

O segmento de tubulação é resolvido avançando incrementalmente ao longo do comprimento do tubo e fazendo balanços acoplados de massa e de energia em cada incremento. O algoritmo usa três laços de iteração aninhados: o laço externo avança pelos incrementos sucessivos, o laço intermediário converge a temperatura, e o laço interno converge a pressão. O procedimento em cada incremento é o seguinte:

1.  A temperatura e a pressão de entrada são usadas para estimar a pressão e a temperatura de saída do incremento.

2.  As propriedades do fluido são avaliadas na média aritmética entre as condições de entrada e as condições de saída estimadas.

3.  As propriedades calculadas e a pressão de entrada são usadas para calcular a queda de pressão. Com ela, calcula-se a pressão de saída.

4.  A pressão de saída calculada é comparada com a estimativa inicial; se a diferença for maior que a tolerância de convergência, a estimativa é atualizada e as etapas 2–3 são repetidas.

5.  Depois que o laço interno converge, a temperatura de saída é calculada. Se o coeficiente global de transferência de calor (U) tiver sido informado, a temperatura de saída é calculada pela seguinte equação:\


\[
Q=UA\Delta T_{ml}
\]


    \
    onde: $Q$ = calor transferido, $A$ = área de transferência de calor (superfície externa) e $\Delta T_{ml}$ = média logarítmica das diferenças de temperatura.

6.  A temperatura calculada é comparada com a estimada e, se a diferença entre elas for maior que a tolerância especificada, uma nova temperatura é estimada e novas propriedades são calculadas (volta à etapa 2).

7.  Depois que a pressão e a temperatura convergem dentro das suas respectivas tolerâncias, as condições de saída calculadas se tornam as condições de entrada do próximo incremento, e o procedimento se repete.

###### *Parâmetros de saída* {#parâmetros-de-saída-3-.unnumbered}

- Delta-T: variação de temperatura no segmento de tubulação.

- Delta-P: variação de pressão no segmento de tubulação.

- Calor trocado: quantidade de calor trocada com o ambiente ou perdida por atrito nas paredes da tubulação.

- Resultados (tabela): os resultados são mostrados seção por seção em uma tabela.

- Resultados (gráfico): um gráfico mostra os perfis de temperatura, pressão, holdup de líquido, velocidade e calor trocado.

##### Descrição dos métodos de cálculo

###### Balanço de massa e de energia

Para cada seção de cada segmento, faça:







Etapa 1 Leia as propriedades do fluido que entra na seção

Etapa 2 Para o cálculo da viscosidade de emulsão:





\[
\phi=\frac{Q_{l1}}{Q_{l1}+Q_{l2}}
\]




\[
\eta_{lh}=\eta_{l1}\exp\left[3.6\left(1-\phi\right)\right]
\]




\[
\eta_{ll}=\eta_{l2}\left(1+2.5\phi\frac{\left(\eta_{l1}+0.4\eta_{l2}\right)}{\left(\eta_{l1}+\eta_{l2}\right)}\right)
\]




\[
\begin{align}
\phi & >0.5:\eta_{liq}=\eta_{lh}\\
\phi & <0.33:\eta_{liq}=\eta_{ll}\\
0.33<\phi & <0.5:\eta_{liq}=\frac{\phi-0.33}{0.17}\eta_{lh}+\left(1-\frac{\phi-0.33}{0.17}\right)\eta_{ll}
\end{align}
\]








Etapa 3 Para o cálculo da viscosidade de lama (slurry):





\[
\phi_{s}=\frac{Q_{s}}{Q_{l}+Q_{s}}
\]




\[
\eta_{r}=1+3\frac{\phi_{s}}{1-\frac{\phi_{s}}{0.52}}
\]




\[
\eta_{slurry}=\eta_{liq}\times\eta_{r}
\]








Etapa 4 Inicie o balanço térmico da seção, com uma estimativa inicial para $T_{2}$ :





\[
T_{ext}>T_{1}:T_{2}=1.005T_{1}
\]




\[
T_{ext}<T_{1}:T_{2}=\nicefrac{T_{1}}{1.005}
\]








Etapa 5 Início do laço de convergência da temperatura

Etapa 6 Calcule a queda de pressão da seção com os modelos de Beggs-Brill (), Lockhart-Martinelli () ou Petalas-Aziz (). Para fluidos monofásicos, o cálculo usa a correlação de Darcy-Weisbach por padrão:





\[
\Delta P_{f}=f\frac{Lv^{2}}{2gD}
\]




\[
\begin{align}
Re & <2100:f=\frac{64}{Re}\\
Re & >4000:f=\log\left[\frac{\left(\frac{k}{D}\right)}{2.8257}^{1.1096}+\left(\frac{5.8506}{Re}\right)^{0.8961}\right]\\
2100\leq Re & \leq4000:f=8\left(\frac{\left(\frac{8}{Re}\right)^{12}}{\left(\left(2.457\log\left(\frac{1}{\left(\frac{7}{Re}\right)^{0.9}+0.27\frac{\varepsilon}{D}}\right)^{16}\right)+\left(\frac{37530}{Re}\right)^{16}\right)^{1.5}}\right)^{\frac{1}{12}}
\end{align}
\]




\[
\Delta P_{h}=9.8\rho\sin\left(\arcsin\left(\frac{\Delta h}{L}\right)\right)L
\]




\[
\Delta P_{t}=\Delta P_{h}+\Delta P_{f}
\]








Etapa 7 Calcule a pressão de saída $P_{2}$ e compare-a com o cálculo anterior. Depois de 3 iterações de pressão, acelere a convergência com um procedimento da secante:





\[
P_{2}=P_{1}-\Delta P_{t}
\]




\[
n_{iterations,P}>3:P_{2}=P_{2}-f_{P}\frac{P_{2}-P_{2,i-1}}{f_{P}-f_{P,i-1}}
\]


onde



\[
f_{P}=P_{2}-P_{2,i-1}
\]




\[
f_{P,i-1}=P_{2,i-1}-P_{2,i-2}
\]








Etapa 8 Calcule o coeficiente global de transferência de calor ( $U$ )



Se $U$ tiver sido definido pelo usuário, leia o valor diretamente dos dados de entrada. Caso contrário, calcule-o com



\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{D_{i}}{\log\left(\frac{D_{e}}{D_{i}}\right)k_{wall}}+\frac{D_{e}}{\ln\left(\frac{D_{e}+2L_{ins}}{D_{e}}\right)k_{ins}}+\frac{D_{i}}{\left(D_{e}+2L_{ins}\right)h_{e}}
\]




\[
h_{i}=\frac{k_{fluid}}{D_{i}}\frac{f}{8}\left(Re-1000\right)\frac{Pr}{1+12.7\sqrt{\frac{f}{8}}\left(Pr^{2/3}-1\right)}
\]




\[
h_{e}=0.25\frac{k_{fluid,e}}{D_{e}}Re^{0.6}Pr^{0.38}
\]








Etapa 9 Calcule o calor trocado ( $Q$ )





\[
\Delta Q=\frac{\left(T_{2}-T_{1}\right)}{\ln\left(\frac{T_{ext}-T_{1}}{T_{ext}-T_{2}}\right)}UA
\]




\[
A=\pi D_{e}L
\]


Se a Irradiação Solar (*Solar Irradiation*) estiver incluída, então



\[
\Delta Q=\Delta Q+Q_{solar}
\]




\[
Q_{solar}=\frac{S_{r}}{t_{flux}}A
\]




\[
t_{flux}=\pi\frac{D_{e}^{2}}{4}L\left(Q_{v}+Q_{l}+Q_{s}\right)
\]


$Q_{v}$ , $Q_{l}$ e $Q_{s}$ são as vazões volumétricas de vapor, de líquido e de sólido, respectivamente.







Etapa 8 Calcule a temperatura de saída $T_{2}$ e compare-a com o cálculo anterior:





\[
f_{T}=T_{2}-T_{2,i-1}
\]


Se $f_{T}$ for menor que a tolerância de convergência, a temperatura convergiu e o algoritmo passa para a próxima seção. Caso contrário, calcule as novas propriedades médias do fluido com $P_{avg}=\frac{\left(P_{1}-P_{2}\right)}{2}$ e $T_{avg}=\frac{\left(T_{1}-T_{2}\right)}{2}$ e volte à Etapa 2.

#### **Válvula**

A Válvula (*Valve*) modela um processo de estrangulamento isentálpico: o fluido sofre uma redução de pressão a entalpia constante, e a temperatura de saída e o estado de fases são determinados por um flash pressão–entalpia (PH) na pressão reduzida.

###### *Parâmetros de entrada* {#parâmetros-de-entrada-3-.unnumbered}

- Queda de pressão: diferença de pressão entre as correntes de saída e de entrada.

###### *Método de cálculo* {#método-de-cálculo-3-.unnumbered}

A pressão de saída é calculada como a pressão de entrada menos a queda de pressão especificada. Em seguida, um flash pressão–entalpia (PH) na pressão de saída e com a entalpia de entrada determina a temperatura de saída e o estado de fases. Como o processo é isentálpico, a temperatura de saída é tipicamente igual ou menor que a temperatura de entrada (resfriamento de Joule–Thomson), exceto para fluidos cujo coeficiente de Joule–Thomson é negativo nas condições de operação.

###### *Parâmetros de saída* {#parâmetros-de-saída-4-.unnumbered}

- Delta-T: queda de temperatura observada no processo de expansão na válvula.

##### Tipos de relação entre a abertura (OP) e o coeficiente de vazão (Kv\[Cv\])

- **Linear**



\[
K_{V}=K_{Vmax}\times OP
\]


- **Abertura Rápida (*Quick Opening*)**



\[
K_{V}=K_{Vmax}\times\sqrt{OP}
\]


- **Igual Porcentagem (*Equal Percentage*)**



\[
K_{V}=K_{Vmax}\times R^{OP-1}
\]


onde $R$ é o parâmetro característico (faixa: 20 - 50)

- **Expressão Definida pelo Usuário (*User-Defined Expression*)**



\[
K_{V}=K_{Vmax}\times f(OP)
\]


- **Tabela de Dados (*Data Table*)**

O valor real do coeficiente de vazão é determinado por interpolação dos dados de uma tabela definida pelo usuário.

#### **Bomba**

A Bomba (*Pump*) aumenta a pressão de uma corrente líquida convertendo o trabalho no eixo em energia hidráulica. O trabalho ideal (isentrópico) é corrigido por uma eficiência adiabática especificada pelo usuário para considerar as irreversibilidades (atrito, perdas por recirculação etc.).

###### *Modos de cálculo* {#modos-de-cálculo-1-.unnumbered}

O modo de cálculo decide quais valores o usuário especifica e quais a bomba calcula.

- Aumento de Pressão (*Pressure Increase*): o aumento de pressão é especificado; a pressão de saída, a potência e a temperatura de saída são calculadas.

- Pressão de Saída (*Outlet Pressure*): a pressão de descarga é especificada; o restante é calculado como no modo anterior.

- Potência (*Power*): a potência no eixo é especificada; o aumento de pressão é calculado.

- Corrente de Energia (*Energy Stream*): como no modo Potência, mas a potência é lida da corrente de energia conectada à bomba.

- Curvas de Desempenho (*Performance Curves*): o ponto de operação é lido das curvas de altura manométrica, eficiência, potência e NPSHr (veja abaixo).

- Positive Displacement: a vazão vem do deslocamento, da velocidade e da eficiência volumétrica (veja abaixo).

###### *Parâmetros de entrada* {#parâmetros-de-entrada-4-.unnumbered}

- Eficiência (%) (*Efficiency (%)*): eficiência adiabática da bomba. Ela é usada em todos os modos, exceto em Curvas de Desempenho com uma curva de eficiência.

- Aumento de Pressão, Pressão de Saída ou Potência: a especificação do modo selecionado.

- Curvas de Desempenho: as curvas e a velocidade de operação.

- Positive Displacement: o deslocamento por rotação, a eficiência volumétrica, o ajuste da válvula de alívio, a velocidade de operação e a pressão de saída.

###### *Método de cálculo* {#método-de-cálculo-4-.unnumbered}

Nos modos Aumento de Pressão e Pressão de Saída, a pressão de descarga é conhecida:



\[
P_{2}=P_{1}+\Delta P
\]


A potência no eixo e a entalpia de saída decorrem do aumento de pressão, da densidade do líquido na entrada e da eficiência:



\[
Pot=\frac{W\,\Delta P}{\rho\,\eta}
\]




\[
H_{2}=H_{1}+\frac{Pot}{W}
\]


O trabalho perdido pela eficiência permanece no líquido como calor, por isso a saída fica um pouco mais quente que a entrada. A temperatura de saída vem de um flash PH em $P_{2}$ e $H_{2}$ .

Nos modos Potência e Corrente de Energia, a potência é conhecida e o aumento de pressão é calculado. A parte eficiente da potência eleva a pressão, e toda a potência chega ao líquido como entalpia, sendo o restante na forma de calor, como nos outros dois modos:



\[
P_{2}=P_{1}+\frac{\rho\,\eta\,Pot}{W}
\]




\[
H_{2}=H_{1}+\frac{Pot}{W}
\]


A temperatura de saída também vem de um flash PH. O NPSH disponível é calculado a partir da pressão de bolha da alimentação na temperatura de entrada:



\[
NPSH_{a}=\frac{P_{1}-P_{bub}\left(T_{1}\right)}{\rho\,g}
\]


onde:







$Pot$ potência no eixo

$W$ vazão mássica

$\rho$ densidade do líquido na entrada

$\eta$ eficiência da bomba

$H_{1},H_{2}$ entalpia específica de entrada e de saída

$P_{1},P_{2}$ pressão de entrada e de saída

$P_{bub}$ pressão de bolha da alimentação

$g$ aceleração da gravidade



###### *Parâmetros de saída* {#parâmetros-de-saída-5-.unnumbered}

- Aumento de Pressão e Pressão de Saída, quando eles não são a especificação.

- Potência Requerida (*Power Required*): potência no eixo.

- Diferença de Temperatura (*Temperature Difference*): aumento de temperatura do líquido.

- Altura Manométrica (*Head*): aumento de pressão expresso como uma altura de líquido.

- NPSH disponível (*Available NPSH*).

###### *Curvas de desempenho* {#curvas-de-desempenho-.unnumbered}

No modo de cálculo Curvas de Desempenho (*Performance Curves*), a bomba é descrita pelas suas curvas medidas em vez de uma eficiência fixa: altura manométrica, potência, eficiência e NPSHr em função da vazão, cada uma delas uma tabela de pontos com as suas próprias unidades, editada no editor de curvas de qualquer uma das interfaces. A curva de altura manométrica é obrigatória; se a curva de eficiência estiver desativada, a bomba volta a usar a eficiência digitada no editor, e se a curva de potência estiver desativada, a potência é calculada a partir da altura manométrica e da eficiência. A bomba se recusa a extrapolar: se a vazão estiver fora da faixa de uma curva, ela é informada como um erro em vez de ser estimada.

Uma bomba acionada por um inversor de frequência opera em uma velocidade diferente daquela em que as suas curvas foram medidas. O campo Velocidade de Operação (*Operating Speed*) define essa velocidade; se ele for deixado em zero, a bomba opera na velocidade das suas curvas. Quando a bomba tem um único conjunto de curvas, as outras velocidades são cobertas pelas leis de afinidade: o ponto de operação é lido na vazão dividida pela razão de velocidades, a altura manométrica e o NPSHr são escalados pelo quadrado dessa razão, a potência pelo seu cubo, e a eficiência é considerada invariante ao longo da parábola de afinidade. Essa é a aproximação adequada para uma bomba com uma única curva publicada.

Um fabricante geralmente publica um conjunto de dados para uma bomba de velocidade variável: um conjunto de curvas por velocidade medida. O editor de curvas aceita qualquer número deles, cada um identificado pela velocidade em que foi medido e rotulado com a frequência de alimentação que levaria a bomba a essa velocidade, que é obtida a partir da frequência informada para a velocidade de referência. Entre duas velocidades medidas, a bomba lê o ponto de operação nos dois conjuntos na vazão real e interpola linearmente entre as duas leituras, para que a eficiência e o NPSHr medidos sejam seguidos em vez de supostos. Acima da maior velocidade medida ou abaixo da menor, o conjunto mais próximo é escalado com as leis de afinidade, e o log do fluxograma registra que as curvas foram extrapoladas. Os conjuntos são salvos com a simulação, e o editor de curvas clássico exporta e importa o conjunto de dados inteiro como um arquivo JSON.

###### *Deslocamento positivo* {#deslocamento-positivo-.unnumbered}

Uma bomba dosadora, de medição ou de pistão é o oposto de uma bomba centrífuga: ela entrega o volume que desloca por rotação, vezes a sua velocidade e a sua eficiência volumétrica, por isso a vazão é linear com a rotação e não depende da pressão de descarga. O modo de cálculo Positive Displacement modela a máquina dessa forma. O deslocamento, a eficiência volumétrica e o ajuste de alívio são informados junto com os outros dados da bomba; a pressão na descarga é a que a linha impõe, limitada pelo ajuste de alívio, que representa a válvula de alívio de que toda máquina desse tipo precisa. A potência no eixo é calculada a partir da vazão entregue, do aumento de pressão e da eficiência da bomba.

As vazões volumétrica e mássica entregues são informadas como propriedades da bomba, e o log do fluxograma avisa quando a corrente de alimentação traz uma vazão diferente da que a bomba desloca, diferença que, em uma instalação real, o acumulador de sucção ou a válvula de alívio absorve. No modo dinâmico, a máquina atua como a fonte de vazão da sua linha: a vazão entregue acompanha a velocidade do acionamento através da inércia e do torque do motor, por isso um controlador de vazão que escreve a velocidade é a malha que define a dosagem. As leis de afinidade não se aplicam a essa máquina, e ela não tem uma curva de altura manométrica para escalar.

#### **Compressor/Expansor**

O Compressor/Expansor (*Compressor/Expander*) modela a compressão ou a expansão de uma corrente em fase vapor. O processo ideal de referência é isentrópico (entropia constante); as irreversibilidades são consideradas por meio de uma eficiência especificada pelo usuário. O usuário escolhe entre um caminho termodinâmico adiabático (isentrópico) ou politrópico, de acordo com os dados de desempenho disponíveis.

###### *Parâmetros de entrada* {#parâmetros-de-entrada-5-.unnumbered}

- Delta-P: variação de pressão no equipamento.

- Eficiência (*Efficiency*): eficiência adiabática/politrópica;

- Ignorar Líquido na corrente de entrada (*Ignore liquid in the inlet stream*): define se o cálculo deve ignorar todo o líquido presente na corrente de entrada;

- Caminho Termodinâmico (*Thermodynamic path*): selecione o caminho termodinâmico de acordo com os dados experimentais ou de campo disponíveis.

###### *Método de cálculo* {#método-de-cálculo-5-.unnumbered}

A potência isentrópica (adiabática) ou politrópica é calculada por:



\[
P=\frac{H_{2s}-H_{1}}{\eta}W
\]


para o compressor, e



\[
P=\left(H_{2s}-H_{1}\right)\times W\times\eta
\]


para o expansor, onde:







$H_{2s}$ Entalpia de saída para o processo isentrópico

$H_{1}$ Entalpia de entrada

$W$ Vazão mássica

$\eta$ Eficiência adiabática ou politrópica



Os coeficientes isentrópico (adiabático) e politrópico são calculados por:



\[
n_{i}=\frac{\ln\left(P_{2}/P_{1}\right)}{\ln\left(\rho_{2i}/\rho_{1}\right)}
\]




\[
n_{p}=\frac{\ln\left(P_{2}/P_{1}\right)}{\ln\left(\rho_{2}/\rho_{1}\right)}
\]


onde:







$\rho_{2i}$ Densidade do gás na saída, calculada com a entropia do gás na entrada



As cargas adiabática e politrópica são calculadas por:



\[
H=\frac{P}{W\times g}
\]








onde:

$H$ Carga adiabática ou politrópica

$P$ Potência adiabática ou politrópica

$W$ Vazão mássica

$\eta$ Eficiência adiabática ou politrópica

$g$ Constante gravitacional (9.8 m/s2)



#### **Aquecedor/Resfriador**

O Aquecedor (*Heater*) e o Resfriador (*Cooler*) são modelos de troca de calor de um só lado: eles adicionam energia térmica a uma corrente de processo ou a removem dela sem modelar explicitamente o fluido de utilidade. Eles são usados para representar fornos, aquecedores elétricos, trocadores com água de resfriamento ou qualquer outro equipamento cuja carga térmica ou condição de saída é conhecida, mas cuja corrente de utilidade não precisa ser simulada.

###### *Modos de cálculo* {#modos-de-cálculo-2-.unnumbered}

- **Corrente de Energia (*Energy Stream*):** o fluxo de energia de uma corrente conectada é usado para aquecer ou resfriar a corrente de entrada.

- **Definir a Temperatura de Saída (*Define Outlet Temperature*):** a temperatura de saída é definida, e a quantidade de calor adicionada ou removida é calculada e escrita na corrente de energia.

- **Definir a Fração de Vapor na Saída (*Define Outlet Vapor Fraction*):** o título do fluido de saída é definido, e a quantidade de calor que é necessário adicionar ou remover é escrita na corrente de energia.

- **Variação de Temperatura (*Temperature Change*):** a diferença de temperatura é definida, e a quantidade de calor que é necessário adicionar ou remover é escrita na corrente de energia.

- **Calor Adicionado/Removido (*Heat Added/Removed*):** o calor adicionado ou removido é definido diretamente na operação unitária.

###### *Parâmetros de entrada/saída* {#parâmetros-de-entradasaída-.unnumbered}

- **Queda de Pressão (*Pressure Drop*) (somente entrada):** define a queda de pressão no aquecedor/resfriador.

- **Aquecimento/Resfriamento (*Heating/Cooling*):** usado como dado de entrada no modo de cálculo *Calor Adicionado/Removido*; nos outros modos, é um valor calculado.

- **Eficiência (somente entrada):** eficiência do aquecimento/resfriamento.

- **Fração de Vapor na Saída (*Outlet Vapor Fraction*):** usada como dado de entrada no modo *Definir a Fração de Vapor na Saída*; nos outros modos, é um valor calculado.

- **Temperatura de Saída (*Outlet Temperature*):** usada como dado de entrada no modo *Definir a Temperatura de Saída*; nos outros modos, é um valor calculado.

- **Variação de Temperatura:** usada como dado de entrada no modo *Variação de Temperatura*; nos outros modos, é um valor calculado.

#### Coluna shortcut

##### Visão geral

A Coluna Shortcut (*Shortcut Column*) é uma operação unitária que faz cálculos aproximados de projeto de destilação com métodos shortcut clássicos. Em vez de resolver todas as equações MESH estágio a estágio, como faz uma coluna rigorosa, ela aplica o método de Fenske–Underwood–Gilliland (FUG) para estimar rapidamente o número mínimo de estágios, a razão de refluxo mínima, o número real de estágios ideais, a localização ótima do estágio de alimentação, as vazões internas e as cargas térmicas do condensador e do refervedor. Ela é adequada para o projeto de processos em estágio inicial, para levantamentos de dimensionamento de equipamentos e para gerar estimativas iniciais para simulações de colunas rigorosas.

A Coluna Shortcut aceita uma única corrente de alimentação multicomponente e produz um destilado e um produto de fundo. A separação é caracterizada quando o usuário especifica um componente **chave leve** e um componente **chave pesado**, cujas recuperações nos produtos de topo e de fundo definem a separação desejada. A coluna usa o pacote de propriedades termodinâmicas conectado para calcular os valores K, as volatilidades relativas e as entalpias dos produtos nas condições de operação.

##### Conexões

| **Porta** | **Sentido** | **Tipo** | **Descrição** |
|:---|:---|:---|:---|
| Alimentação | Entrada | Matéria | Corrente de alimentação única |
| Destilado | Saída | Matéria | Produto de topo |
| Fundo | Saída | Matéria | Produto de fundo |
| Carga Térmica do Condensador (*Condenser Duty*) | Saída | Energia | Calor removido pelo condensador (opcional) |
| Carga Térmica do Refervedor (*Reboiler Duty*) | Entrada | Energia | Calor fornecido no refervedor (opcional) |

Conexões da coluna shortcut

##### Tipos de condensador

| **Tipo** | **Descrição** |
|:---|:---|
| Condensador total | Todo o vapor de topo é condensado. O destilado é retirado como líquido saturado ou sub-resfriado. O refluxo retorna como líquido. A temperatura do destilado é calculada no ponto de bolha. |
| Condensador parcial | O vapor de topo é condensado apenas parcialmente. O destilado é retirado como vapor saturado em equilíbrio com o líquido de refluxo. A temperatura do destilado é calculada no ponto de orvalho. |

Tipos de condensador

##### Especificação dos componentes-chave e recuperação

O usuário designa um componente como a **chave leve (LK)**, o mais volátil dos dois componentes-chave, que deve ir principalmente para o destilado, e outro como a **chave pesada (HK)**, o menos volátil dos dois, que deve ir principalmente para o fundo. Todos os componentes mais leves que a LK são considerados como indo inteiramente para o destilado (não chaves leves); todos os componentes mais pesados que a HK são considerados como indo inteiramente para o fundo (não chaves pesados).

A recuperação é controlada indiretamente por meio de duas especificações de pureza:

- **Fração molar da chave pesada no destilado** ( $x_{D,\text{HK}}$ ): controla quanto da HK pode aparecer no produto de topo (padrão: 0.01).

- **Fração molar da chave leve no fundo** ( $x_{B,\text{LK}}$ ): controla quanto da LK pode aparecer no produto de fundo (padrão: 0.01).

A distribuição de todos os demais componentes não chave (distribuídos) entre os dois produtos é então resolvida iterativamente.

##### Sequência de cálculo

###### Etapa 1: Caracterização da alimentação {#etapa-1-caracterização-da-alimentação-.unnumbered}

O parâmetro de condição térmica da alimentação $q$ é calculado a partir da entalpia da alimentação em relação às suas entalpias no ponto de bolha e no ponto de orvalho:



\[
q=1+\frac{h_{\text{bub}}-h_{F}}{h_{\text{dew}}-h_{\text{bub}}}
\]


onde $h_{F}$ é a entalpia molar da alimentação, $h_{\text{bub}}$ é a entalpia no ponto de bolha e $h_{\text{dew}}$ é a entalpia no ponto de orvalho, na pressão da alimentação.

###### Etapa 2: Volatilidades relativas {#etapa-2-volatilidades-relativas-.unnumbered}

Os valores K de todos os componentes são avaliados na temperatura e na pressão da alimentação com o pacote de propriedades selecionado. A volatilidade relativa de cada componente é definida em relação à chave pesada:



\[
\alpha_{i}=\frac{K_{i}}{K_{\text{HK}}}
\]


Os componentes são então classificados como não chaves leves ( $\alpha_{i}>\alpha_{\text{LK}}$ ), não chaves distribuídos ( $\alpha_{\text{HK}}<\alpha_{i}<\alpha_{\text{LK}}$ ) ou não chaves pesados ( $\alpha_{i}<\alpha_{\text{HK}}$ ).

###### Etapa 3: Número mínimo de estágios (equação de Fenske) {#etapa-3-número-mínimo-de-estágios-equação-de-fenske-.unnumbered}

O número mínimo de estágios ideais em refluxo total é:



\[
N_{\min}=\frac{\ln\!\left(\dfrac{x_{D,\text{LK}}}{x_{D,\text{HK}}}\cdot\dfrac{x_{B,\text{HK}}}{x_{B,\text{LK}}}\right)}{\ln\!\left(\dfrac{\alpha_{\text{LK}}}{\alpha_{\text{HK}}}\right)}
\]


A equação de Fenske também é usada iterativamente para distribuir cada componente não chave entre os dois produtos, de forma coerente com as recuperações especificadas para os componentes-chave.

###### Etapa 4: Razão de refluxo mínima (método de Underwood) {#etapa-4-razão-de-refluxo-mínima-método-de-underwood-.unnumbered}

A equação de Underwood encontra a raiz \$\theta\$ (no intervalo $\alpha_{\text{HK}}<\theta<\alpha_{\text{LK}}$ ) de:



\[
\sum_{i=1}^{C}\frac{\alpha_{i}\,z_{i}}{\alpha_{i}-\theta}=1-q
\]


A razão de refluxo mínima é então:



\[
R_{\min}=\sum_{i=1}^{C}\frac{\alpha_{i}\,x_{D,i}}{\alpha_{i}-\theta}-1
\]


Quando há componentes não chave distribuídos, existem várias raízes $\theta$ (uma entre cada par de valores $\alpha$ de componentes adjacentes), e o sistema de equações resultante é resolvido por inversão de matriz. Se a razão de refluxo especificada for menor que $R_{\min}$ , o cálculo gera um erro.

###### Etapa 5: Número real de estágios (correlação de Gilliland) {#etapa-5-número-real-de-estágios-correlação-de-gilliland-.unnumbered}

O número real de estágios ideais é obtido pela correlação de Gilliland:



\[
X=\frac{R-R_{\min}}{R+1}
\]




\[
Y=0.75\left(1-X^{0.5668}\right)
\]




\[
N=\frac{Y+N_{\min}}{1-Y}
\]


onde $R$ é a razão de refluxo de operação especificada.

###### Etapa 6: Vazões internas {#etapa-6-vazões-internas-.unnumbered}

As vazões molares em cada seção da coluna são:



\[
\begin{align}
L &= R \cdot D & &\text{(rectifying liquid)} \\
V &= D + L & &\text{(rectifying vapor)} \\
L' &= L + q \cdot F & &\text{(stripping liquid)} \\
V' &= L' - B & &\text{(stripping vapor)}
\end{align}
\]


onde $D$ é a vazão molar de destilado, $B$ é a vazão molar do produto de fundo e $F$ é a vazão molar da alimentação.

###### Etapa 7: Estágio de alimentação ótimo (Kirkbride/Fenske) {#etapa-7-estágio-de-alimentação-ótimo-kirkbridefenske-.unnumbered}

A localização ótima do estágio de alimentação, contada a partir do topo, é estimada como:



\[
N_{F}=\frac{N_{\min,S}}{N_{\min}}\cdot N
\]


onde $N_{\min,S}$ é o número mínimo de estágios de Fenske apenas para a seção de esgotamento, calculado com a volatilidade relativa da seção de esgotamento e com as composições dos componentes-chave no fundo.

###### Etapa 8: Temperaturas e entalpias dos produtos {#etapa-8-temperaturas-e-entalpias-dos-produtos-.unnumbered}

A temperatura do destilado é calculada por um flash da composição do destilado na pressão do condensador, com fração de vapor igual a 0 (condensador total) ou 1 (condensador parcial).

A temperatura do produto de fundo é calculada por um flash da composição do fundo na pressão do refervedor, com fração de vapor igual a 0 (ponto de bolha).

###### Etapa 9: Cargas térmicas {#etapa-9-cargas-térmicas-.unnumbered}

**Carga térmica do condensador** (negativa, remoção de calor):

Para um condensador total:



\[
Q_{C}=-\left(h_{L}-h_{V}^{\text{sat}}\right)\left(L+D\right)
\]


Para um condensador parcial:



\[
Q_{C}=-\left(h_{L}-h_{D}\right)L
\]


onde $h_{L}$ é a entalpia do líquido saturado na pressão do condensador e $h_{V}^{\text{sat}}$ (ou $h_{D}$ ) é a entalpia do vapor saturado.

**Carga térmica do refervedor** (positiva, fornecimento de calor), a partir do balanço de energia global da coluna:



\[
Q_{R}=D\,h_{D}+B\,h_{B}-F\,h_{F}-Q_{C}
\]


Todas as entalpias estão em base molar.

#### Coluna de destilação rigorosa

##### Visão geral

A coluna de destilação rigorosa é uma operação unitária que modela a separação de uma mistura multicomponente em duas ou mais correntes de produto, explorando as diferenças entre as volatilidades dos componentes ao longo de uma série de estágios de equilíbrio. Ao contrário da Coluna Shortcut (*Shortcut Column*), que se baseia em correlações aproximadas (Fenske, Underwood, Gilliland), o modelo rigoroso resolve simultaneamente, para cada estágio, o conjunto completo das equações MESH (balanços de massa (Material), relações de equilíbrio (Equilibrium), restrições de soma (Summation) e balanços de energia (Heat, entalpia)).

No DWSIM, a Coluna de Destilação (*Distillation Column*) aceita várias correntes de alimentação em estágios quaisquer, retiradas laterais de líquido e de vapor, trocadores de calor entre estágios e pump-arounds. A coluna é limitada por um condensador no topo e por um refervedor no fundo. Ela também pode ser configurada como um Absorvedor com Refervedor (*Reboiled Absorber*), sem condensador, ou como um Absorvedor com Refluxo (*Refluxed Absorber*), sem refervedor, para modelar as seções de esgotamento e de retificação de forma independente.

##### Estrutura da coluna

Uma coluna de destilação rigorosa consiste em $N$ estágios de equilíbrio numerados de cima para baixo. O estágio 1 é o condensador e o estágio $N$ é o refervedor. Cada estágio $j$ recebe líquido do estágio de cima ( $L_{j-1}$ ), vapor do estágio de baixo ( $V_{j+1}$ ) e, opcionalmente, uma corrente de alimentação ( $F_{j}$ ). Também é possível especificar retiradas laterais de líquido e de vapor ( $U_{j}$ e $W_{j}$ , respectivamente) e uma carga térmica no estágio ( $Q_{j}$ ).

##### Equações MESH

Para cada estágio $j$ e cada componente $i$ , o solver rigoroso satisfaz o seguinte sistema de equações:

- **Balanço de massa (M):**



\[
M_{i,j}=L_{j-1}\,x_{i,j-1}+V_{j+1}\,y_{i,j+1}+F_{j}\,z_{i,j}-(L_{j}+U_{j})\,x_{i,j}-(V_{j}+W_{j})\,y_{i,j}=0
\]


onde $x_{i,j}$ e $y_{i,j}$ são as frações molares do componente $i$ no líquido e no vapor do estágio \$j\$, $z_{i,j}$ é a composição da alimentação, $U_{j}$ é a vazão da retirada lateral de líquido e $W_{j}$ é a vazão da retirada lateral de vapor.

- **Relação de equilíbrio (E):**



\[
E_{i,j}=y_{i,j}-\eta_{j}\,K_{i,j}\,x_{i,j}-(1-\eta_{j})\,y_{i,j}^{*}=0
\]


onde $K_{i,j}$ é a razão de equilíbrio líquido-vapor avaliada pelo pacote de propriedades termodinâmicas selecionado e $\eta_{j}$ é a eficiência de Murphree do estágio (padrão: 1.0 para um estágio ideal).

- **Restrições de soma (S):**



\[
S_{j}^{L}=\sum_{i=1}^{C}x_{i,j}-1=0\qquad\qquad S_{j}^{V}=\sum_{i=1}^{C}y_{i,j}-1=0
\]


- **Balanço de energia (H):**



\[
H_{j}=L_{j-1}\,h_{j-1}^{L}+V_{j+1}\,h_{j+1}^{V}+F_{j}\,h_{j}^{F}-(L_{j}+U_{j})\,h_{j}^{L}-(V_{j}+W_{j})\,h_{j}^{V}-Q_{j}=0
\]


onde $h^{L}$ , $h^{V}$ e $h^{F}$ são as entalpias molares do líquido, do vapor e da alimentação.

##### Tipos de condensador

O condensador da coluna pode ser configurado em um de três modos:

| **Tipo** | **Descrição** |
|:---|:---|
| Condensador total | Todo o vapor de topo é condensado a líquido. O destilado |
|  | é retirado como líquido sub-resfriado ou saturado. Um sub-resfriamento |
|  | opcional $\Delta T$ pode ser especificado. |
| Condensador parcial | Apenas parte do vapor de topo é condensada. O destilado |
|  | é retirado como vapor em equilíbrio com o líquido de refluxo. |
| Refluxo Total (*Full Reflux*) | Todo o líquido condensado retorna à coluna como refluxo. |
|  | Nenhum produto destilado é retirado. |

Tipos de condensador

São necessárias duas especificações independentes para definir completamente a coluna: uma associada ao condensador e outra ao refervedor. Os tipos de especificação disponíveis são:

| **Tipo de especificação** | **Descrição** |
|:---|:---|
| Carga Térmica | Carga térmica do condensador ou do refervedor ($Q$, em W) |
| Vazão Molar do Produto | Vazão molar total de destilado ou de produto de fundo (mol/s) |
| Vazão Mássica do Produto | Vazão mássica total de destilado ou de produto de fundo (kg/s) |
| Vazão molar do componente | Vazão molar de um componente específico no produto (mol/s) |
| Vazão mássica do componente | Vazão mássica de um componente específico no produto (kg/s) |
| Fração do componente | Fração molar ou mássica de um componente no produto |
| Recuperação do componente | Fração de um componente da alimentação recuperada no produto (%) |
| Razão de correntes | Razão de refluxo ($L/D$) ou razão de refervimento ($V/B$) |
| Temperatura | Temperatura do estágio (K) |
| Recuperação da Alimentação | Recuperação global da alimentação no produto (%) |

Tipos de especificação da coluna

##### Métodos de resolução

O DWSIM oferece quatro métodos de resolução embutidos para a coluna rigorosa, cada um com pontos fortes diferentes:

| **Método** | **Descrição** |
|:---|:---|
| Wang-Henke (ponto de bolha) | Método clássico da matriz tridiagonal. Usa as temperaturas dos estágios $T_j$ e as vazões de vapor $V_j$ como variáveis de corte. Resolve o balanço de massa linearizado com o algoritmo de Thomas e atualiza as temperaturas por meio de cálculos de ponto de bolha. É mais adequado para sistemas de faixa de ebulição estreita, em que a temperatura é uma função forte da composição. |
| Wang-Henke modificado | Variante aprimorada do método do ponto de bolha, com melhor comportamento de convergência para sistemas difíceis ou de faixa de ebulição larga. |
| Naphtali-Sandholm (correção simultânea) | Resolve todas as equações MESH simultaneamente com um método de Newton-Raphson com a matriz jacobiana completa. É mais robusto para sistemas muito não ideais, colunas com várias alimentações e retiradas laterais e problemas em que o método do ponto de bolha não converge. |
| Burningham-Otto (soma das vazões) | Atualiza as vazões de líquido a partir da soma dos balanços de massa dos componentes, e não a partir dos balanços de energia. Foi projetado para absorvedores e esgotadores em que o perfil de temperatura é relativamente plano e o método do ponto de bolha é mal condicionado. |

Métodos de resolução disponíveis

Solvers externos (de terceiros) também podem ser registrados por meio da interface de plug-ins.

Quando os métodos do ponto de bolha (Wang-Henke e Wang-Henke modificado) não convergem, o DWSIM tenta as etapas a seguir, uma de cada vez, e para na primeira que convergir:

- o solver é executado com o passo de temperatura da própria coluna (a Fração do Passo de Temperatura (*Temperature Step Fraction*) dos parâmetros de convergência) e com o seu limite completo de iterações;

- o passo de temperatura é reduzido para 0.25 e depois para 0.1, e cada tentativa usa um limite menor de iterações;

- o caminho para faixa de ebulição larga, que move as temperaturas dos estágios por passos de Broyden; a sua solução só é aceita quando os pontos de bolha dos estágios fecham dentro da tolerância;

- a coluna é resolvida novamente a partir de novas estimativas iniciais, construídas a partir da divisão dos produtos por volatilidade;

- o solver Naphtali-Sandholm, a partir das mesmas estimativas iniciais.

Um aviso no log informa cada etapa. Se todas as etapas falharem, o erro do solver do ponto de bolha é informado. Se uma coluna converge na primeira etapa, ela é resolvida exatamente como antes.

##### Estratégias de inicialização

Boas estimativas iniciais são fundamentais para a convergência dos cálculos rigorosos de colunas. O DWSIM oferece quatro esquemas de inicialização:

- **Direta:** Usa a especificação original do problema sem modificação.

- **Valores K ideais:** Inicializa as razões de equilíbrio pela lei de Raoult ( $K_{i}=P_{i}^{\text{sat}}/P$ ), o que fornece um ponto de partida simples para o perfil de composição.

- **Entalpias ideais:** Inicializa as entalpias dos estágios por regras de mistura ideais.

- **Valores K e entalpias ideais:** Combina as duas idealizações para a simplificação inicial mais ampla.

O usuário também pode fornecer estimativas iniciais manuais para as temperaturas dos estágios, as vazões de vapor e de líquido e as composições. Se a opção **Atualizar Automaticamente as Estimativas Iniciais** (*Auto-Update Initial Estimates*) estiver ativada, a solução convergida da execução anterior é armazenada e reutilizada como ponto de partida dos cálculos seguintes.

##### Parâmetros de convergência

| **Parâmetro** | **Descrição** | **Padrão** |
|:---|:---|:--:|
| Número Máximo de Iterações | Limite superior de iterações do solver | 100 |
| Tolerância do Laço Interno | Critério de convergência do laço interno | $1 \times 10^{-5}$ |
| Tolerância do Laço Externo | Critério de convergência do laço externo | $1 \times 10^{-5}$ |
| Aceleração de Broyden | Usa o método de Broyden para acelerar | Ativada |
|  | as atualizações por substituição sucessiva |  |

Configurações de convergência

Opcionalmente, é possível gerar um relatório de convergência detalhado, que registra a norma do erro em cada iteração.

##### Propriedades dos estágios

Cada estágio de equilíbrio tem as seguintes propriedades configuráveis:

| **Propriedade** | **Descrição** | **Padrão** |
|:---|:---|:--:|
| Pressão ($P_j$) | Pressão de operação do estágio (Pa) | — |
| Eficiência ($\eta_j$) | Eficiência de prato de Murphree (0–1) | 1.0 |
| Carga Térmica ($Q_j$) | Calor externo adicionado ou removido (W) | 0 |
| Retirada lateral de líquido ($U_j$) | Vazão de retirada de líquido (mol/s) | 0 |
| Retirada lateral de vapor ($W_j$) | Vazão de retirada de vapor (mol/s) | 0 |

Propriedades dos estágios

Há parâmetros hidráulicos de prato adicionais disponíveis para o projeto detalhado: coeficiente de queda de pressão do prato seco, área total dos furos, comprimento do vertedouro, altura do vertedouro e coeficientes da equação da vazão de líquido.

##### Conexões

| **Porta** | **Sentido** | **Tipo** | **Descrição** |
|:---|:---|:---|:---|
| Alimentação(ões) | Entrada | Matéria | Uma ou mais alimentações em qualquer estágio |
| Destilado | Saída | Matéria | Produto líquido de topo (condensador total) |
|  |  |  | ou produto vapor de topo (condensador parcial) |
| Fundo | Saída | Matéria | Produto líquido de fundo |
| Vapor de topo | Saída | Matéria | Vapor do condensador parcial (se aplicável) |
| Retirada(s) lateral(is) de líquido | Saída | Matéria | Líquido retirado de estágios intermediários |
| Retirada(s) lateral(is) de vapor | Saída | Matéria | Vapor retirado de estágios intermediários |
| Carga Térmica do Condensador | Saída | Energia | Calor removido pelo condensador |
| Carga Térmica do Refervedor | Entrada | Energia | Calor fornecido ao refervedor |
| Trocadores intermediários | Entrada/Saída | Energia | Cargas de aquecimento ou resfriamento nos estágios |

Conexões da coluna de destilação

##### Especificações secundárias<span id="sec:column-secondary-specs" label="sec:column-secondary-specs"></span>

As especificações do condensador e do refervedor fixam grandezas da própria coluna: razão de refluxo, vazões dos produtos, cargas térmicas, composições. Uma torre de refinaria é operada para atender a qualidades dos produtos, como o ponto de 95 % da D86 do diesel ou o ponto de fulgor do querosene. As especificações secundárias definem essas qualidades diretamente: cada uma delas indica uma propriedade de um produto da coluna e um valor-alvo, e move uma das variáveis livres da coluna até que o produto atinja o alvo.

**Onde encontrá-las:** na interface do Windows, abra o editor da coluna e selecione a aba Secundárias (*Secondary*) na área das especificações. Na Interface Multiplataforma, a aba Secundárias fica em Especificações (*Specifications*), no editor da coluna. Cada linha é uma especificação, com os seguintes campos:

- **Produto (*Product*):** o produto da coluna em que a propriedade é lida (destilado, vapor de topo, produto de fundo ou uma retirada lateral).

- **Propriedade (*Property*):** um ponto de uma curva de destilação, como `D86 95%` ou `TBP 10%`, uma propriedade de produto do utilitário Curvas de Destilação (*Distillation Curves*), como `Ponto de Fulgor (Vaso Fechado)` (*Flash Point (Closed Cup)*) ou `Density @ 20 C` (Seção [Curvas de destilação e propriedades de derivados de petróleo](266-outras-propriedades.md#sec:distillation-curves)), ou o ID de qualquer propriedade de corrente de matéria.

- **Alvo e tolerância (*Target and tolerance*):** o valor a atingir e a maior diferença aceitável em relação a ele. Se a tolerância for zero, ela passa a ser 0.1 % do alvo.

- **Variável manipulada (*Manipulated variable*):** o valor da especificação do condensador, o valor da especificação do refervedor ou a vazão molar de uma retirada lateral.

- **Mínimo e máximo (*Minimum and maximum*):** limites da variável manipulada, nas suas próprias unidades. Se os limites forem iguais, a variável fica sem limites.

**Solução:** as especificações secundárias formam um laço externo em torno do solver da coluna, e cada avaliação é uma resolução completa da coluna. O laço parte da coluna resolvida nos valores atuais das variáveis, monta uma matriz jacobiana por diferenças finitas (com um passo de 2 % de cada variável) e dá passos de Newton, atualizando a jacobiana pelo método de Broyden depois de cada um deles. Nenhuma variável se move mais que a metade do seu valor em um passo, e o passo é reduzido à metade enquanto os resíduos não diminuem. A propriedade de cada produto é avaliada em uma cópia do produto na temperatura e na pressão do estágio, com os mesmos cálculos do utilitário Curvas de Destilação (*Distillation Curves*). Os produtos são escritos uma única vez, a partir da solução final.

**Regras:** cada variável atende a uma única especificação, e o número de especificações ativas não pode ser maior que o número de variáveis livres da coluna (as especificações do condensador e do refervedor mais uma por retirada lateral). Quando um alvo não é atingido em 30 iterações, a coluna mantém a solução mais próxima encontrada, e um aviso indica as especificações que não foram atendidas. As iterações são listadas no log das especificações secundárias da coluna. Se todos os produtos e retiradas laterais forem especificados por vazão, o balanço de massa global não deixa nenhuma vazão livre para se mover: nesse caso, uma das extremidades da coluna precisa de uma razão de refluxo ou de uma carga térmica como especificação.

**Automação:** a API fluente adiciona uma especificação com `WithSecondarySpec` no construtor da coluna de destilação (alvo e tolerância em unidades SI).

**Exemplo:** em uma torre de destilação atmosférica de petróleo com retiradas laterais de querosene e de diesel, as especificações D86 95 % do querosene = 259 °C e D86 95 % do diesel = 377 °C, movendo as vazões das duas retiradas laterais, convergem em 3 iterações e 7 resoluções da coluna.

##### Dimensões físicas

A coluna estima as suas dimensões físicas a partir da solução convergida:

- **Diâmetro (*Diameter*):** Estimado a partir do tráfego máximo de vapor e de líquido com correlações de inundação.

- **Altura (*Height*):** Calculada como $H=N_{s}\cdot\Delta h+h_{\text{top}}+h_{\text{bottom}}$ , onde $\Delta h$ é o espaçamento entre pratos (padrão 0.5 m), $h_{\text{top}}$ é a folga no topo (padrão 0.1 m) e $h_{\text{bottom}}$ é a altura do fundo (sump) (padrão 0.5 m).

##### Modo dinâmico

A Coluna de Destilação (*Distillation Column*) permite a simulação dinâmica (dependente do tempo). No modo dinâmico, o solver acompanha ao longo do tempo o holdup de líquido e de vapor em cada estágio, usando correntes de acúmulo por estágio. Três parâmetros controlam a variação máxima admissível por passo de tempo:

| **Parâmetro** | **Descrição** | **Padrão** |
|:---|:---|:--:|
| Variação máx. de P (%) | Variação máxima de pressão por passo | 10% |
| Variação máx. de L (%) | Variação máxima da vazão de líquido por passo | 10% |
| Variação máx. de V (%) | Variação máxima da vazão de vapor por passo | 10% |

Parâmetros do modo dinâmico

A coluna pode ser inicializada a partir da sua solução de estado estacionário antes do início de uma execução dinâmica.

#### Coluna de absorção rigorosa

##### Visão geral

A Coluna de Absorção (*Absorption Column*) modela operações de absorção gás-líquido e de extração líquido-líquido com uma abordagem rigorosa estágio a estágio. Ela compartilha a mesma estrutura matemática e a mesma classe base da Coluna de Destilação (*Distillation Column*), mas, por padrão, opera sem condensador e sem refervedor. O produto de topo sai como vapor (no modo de absorção) e o produto de fundo sai como líquido, sem refluxo nem refervimento gerados internamente. A separação é promovida inteiramente pelo contato entre o gás de alimentação e o solvente.

##### Modos de operação

A Coluna de Absorção (*Absorption Column*) tem dois modos de operação:

| **Modo** | **Descrição** |
|:---|:---|
| Absorvedor | Absorção gás-líquido. Uma alimentação gasosa entra perto do fundo e um solvente pobre entra perto do topo. Os componentes solúveis passam da fase gasosa para a fase líquida enquanto as duas correntes escoam em contracorrente pelos estágios. O produto de topo é o gás tratado (vapor) e o produto de fundo é o solvente rico (líquido). |
| Extrator | Extração líquido-líquido. Duas alimentações líquidas imiscíveis entram em contato em contracorrente. Os componentes passam de uma fase líquida para a outra de acordo com os seus coeficientes de partição. O solver usa cálculos de equilíbrio líquido-líquido (ELL) e precisa de composições de tentativa para as duas fases líquidas na inicialização. |

Modos de operação da coluna de absorção

##### Diferenças em relação à coluna de destilação

| **Recurso** | **Coluna de Destilação** | **Coluna de Absorção** |
|:---|:---|:---|
| Condensador | Sim (total, parcial ou Refluxo Total) | Não tem |
| Refervedor | Sim | Não tem |
| Solver padrão | Wang-Henke (ponto de bolha) | Burningham-Otto (soma das vazões) |
| Produto de topo | Destilado (líquido ou vapor) | Vapor de topo (ou líquido |
|  |  | no modo extrator) |
| Extração ELL | Não disponível | Disponível |
| Retiradas laterais | Disponível | Disponível |
| Modo dinâmico | Disponível | Disponível |

Comparação: coluna de destilação vs. coluna de absorção

Duas configurações variantes fazem a ponte entre os dois tipos de coluna:

- **Absorvedor com Refervedor (*Reboiled Absorber*):** Uma coluna de absorção com um refervedor no estágio do fundo, usada em operações de esgotamento em que é necessário gerar vapor adicional para retirar os componentes dissolvidos do solvente rico.

- **Absorvedor com Refluxo (*Refluxed Absorber*):** Uma coluna de absorção com um condensador no estágio do topo, usada quando é necessária a condensação parcial do vapor de topo para melhorar a separação.

##### Métodos de resolução

A Coluna de Absorção (*Absorption Column*) usa os seguintes métodos de resolução:

- **Burningham-Otto (soma das vazões)**: o método padrão. Ele atualiza as vazões de líquido a partir da soma dos balanços de massa dos componentes, o que é adequado para absorvedores e esgotadores em que o perfil de temperatura é quase plano e o balanço de energia tem pouca influência na solução. Se surgirem dificuldades de convergência, o solver tenta novamente de forma automática, com relaxação das atualizações de temperatura e de composição.

- **Naphtali-Sandholm (correção simultânea)**: disponível como alternativa para sistemas mais fortemente acoplados.

No modo Extrator, o solver precisa de vários conjuntos de composições de tentativa para as duas fases líquidas. Ele percorre cada conjunto de estimativas de tentativa até que um deles leve à convergência; se todas as tentativas falharem, o cálculo gera um erro.

##### Conexões

| **Porta** | **Sentido** | **Tipo** | **Descrição** |
|:---|:---|:---|:---|
| Alimentação(ões) | Entrada | Matéria | Alimentações de gás e de solvente em qualquer estágio |
| Produto de topo | Saída | Matéria | Gás tratado (vapor) ou extrato (líquido) |
| Produto de fundo | Saída | Matéria | Solvente rico (líquido) ou rafinado |
| Retirada(s) lateral(is) de líquido | Saída | Matéria | Líquido de estágios intermediários |
| Retirada(s) lateral(is) de vapor | Saída | Matéria | Vapor de estágios intermediários |

Conexões da coluna de absorção

##### Parâmetros de convergência

A Coluna de Absorção (*Absorption Column*) usa as mesmas configurações de convergência da Coluna de Destilação (*Distillation Column*):

| **Parâmetro** | **Descrição** | **Padrão** |
|:---|:---|:--:|
| Número Máximo de Iterações | Limite superior de iterações do solver | 100 |
| Tolerância de Convergência | Limite da norma do erro para a convergência | $1 \times 10^{-5}$ |
| Aceleração de Broyden | Acelera a substituição sucessiva | Ativada |
| Gerar relatório | Gera um relatório de convergência detalhado | Desativado |

Configurações de convergência da coluna de absorção

##### Propriedades dos estágios

Cada estágio da Coluna de Absorção (*Absorption Column*) tem as mesmas propriedades configuráveis que na Coluna de Destilação (*Distillation Column*): pressão, eficiência de Murphree, carga térmica e vazões das retiradas laterais de líquido e de vapor. Os parâmetros hidráulicos de prato (área dos furos, geometria do vertedouro, coeficiente de queda de pressão do prato seco) também estão disponíveis para o projeto detalhado.

##### Modo dinâmico

A Coluna de Absorção (*Absorption Column*) permite a simulação dinâmica com o mesmo acompanhamento do acúmulo por estágio e as mesmas restrições de variação máxima (pressão, vazão de líquido, vazão de vapor) da Coluna de Destilação (*Distillation Column*). Uma corrente de acúmulo de fundo acompanha o holdup de líquido no fundo da coluna. A coluna pode ser inicializada a partir da sua solução de estado estacionário antes do início de uma execução transiente.

##### Observações de uso

Para a absorção de gases, conecte a alimentação de gás a um estágio perto do fundo e o solvente pobre a um estágio perto do topo, para que as duas fases escoem em contracorrente.

- Para a extração líquido-líquido, forneça composições de tentativa para as duas fases líquidas nas estimativas iniciais, para ajudar o solver de ELL a convergir.

- Se o solver Burningham-Otto não convergir, experimente o método de Naphtali-Sandholm ou ajuste as pressões dos estágios e o perfil inicial de temperatura.

- Em aplicações de esgotamento que precisam de uma fonte de calor no fundo, use a variante **Absorvedor com Refervedor** (*Reboiled Absorber*). Em aplicações que precisam de condensação parcial no topo, use a variante **Absorvedor com Refluxo** (*Refluxed Absorber*).

- O perfil de pressão dos estágios deve ser especificado de forma coerente: o DWSIM não calcula automaticamente as quedas de pressão hidráulicas entre os estágios; o usuário precisa definir a pressão de cada estágio ou especificar uma queda de pressão global da coluna.

#### Trocador de calor

O Trocador de Calor (*Heat Exchanger*) modela um equipamento de troca de calor em contracorrente com duas correntes. Ele permite mudança de fase (ebulição, condensação) e escoamento multifásico em qualquer um dos lados, avaliando as variações de entalpia com o pacote de propriedades selecionado para considerar corretamente os efeitos do calor latente.

###### *Parâmetros de entrada* {#parâmetros-de-entrada-6-.unnumbered}

O trocador de calor do DWSIM tem sete modos de cálculo:

1.  Calcular Temperatura de Saída do Fluido Quente (*Calculate hot fluid outlet temperature*): você precisa fornecer a temperatura de saída do fluido frio e a área de troca para calcular a temperatura do fluido quente.

2.  Calcular Temperatura de Saída do Fluido Frio (*Calculate cold fluid outlet temperature*): neste modo, o DWSIM precisa da temperatura de saída do fluido quente e da área de troca para calcular a temperatura do fluido frio.

3.  Calcular Ambas as Temperaturas (*Calculate both temperatures*): neste modo, o DWSIM precisa da área de troca e do calor trocado para calcular as duas temperaturas.

4.  Calcular Área (*Calculate area*): neste modo, você precisa fornecer o coeficiente de transferência de calor (HTC) e as duas temperaturas para calcular a área de troca.

5.  Avaliar um trocador Casco e Tubos (*Rate a Shell and Tube exchanger*): neste modo, você precisa fornecer a geometria do trocador, e o DWSIM calcula as temperaturas de saída, a queda de pressão no casco e nos tubos, o HTC global, a LMTD e a área de troca.

6.  Ponto de Pinch (*Pinch-Point*) (diferença mínima de temperatura entre as correntes de saída)

7.  Especificar Fração de Vapor na Saída (Corrente 1 ou Corrente 2) (*Specify Outlet Vapor Fraction*)

###### *Modo de cálculo* {#modo-de-cálculo-.unnumbered}

Todos os modos de cálculo se baseiam na equação fundamental da taxa de transferência de calor:



\[
Q=UA\Delta T_{ml},
\]


\
onde: $Q$ = calor transferido, $A$ = área de transferência de calor (superfície externa) e $\Delta T_{ml}$ = média logarítmica das diferenças de temperatura (LMTD). O balanço de energia de cada corrente é:



\[
Q=\dot{m}\,\Delta H,
\]


\
onde $\dot{m}$ é a vazão mássica e $\Delta H$ é a variação de entalpia específica entre a saída e a entrada.

Dependendo do modo selecionado, as incógnitas são resolvidas da seguinte forma:

1.  Calcular Temperatura de Saída do Fluido Quente: HTC (coeficiente de transferência de calor), temperatura de saída do fluido quente, carga térmica e LMTD.

2.  Calcular Temperatura de Saída do Fluido Frio: HTC, temperatura de saída do fluido frio, carga térmica e LMTD.

3.  Calcular Ambas as Temperaturas: HTC, temperaturas de saída dos fluidos frio e quente e LMTD.

4.  Calcular Área: área de troca e LMTD.

5.  Avaliar um trocador Casco e Tubos: informações da geometria do trocador.

###### ***Resultados*** {#resultados-1-.unnumbered}

As grandezas de saída calculadas pelo trocador de calor dependem do modo selecionado:

1.  Calcular Temperatura de Saída do Fluido Quente: HTC global, temperatura de saída do fluido quente, carga térmica e LMTD.

2.  Calcular Temperatura de Saída do Fluido Frio: HTC global, temperatura de saída do fluido frio, carga térmica e LMTD.

3.  Calcular Ambas as Temperaturas: HTC global, temperaturas de saída dos fluidos frio e quente e LMTD.

4.  Calcular Área: área de troca e LMTD.

5.  Avaliar um trocador Casco e Tubos: área, LMTD, fator de correção da LMTD (F), HTC global, temperatura de saída do fluido quente, temperatura de saída do fluido frio, queda de pressão do fluido quente (somente casco/tubos), queda de pressão do fluido frio (somente casco/tubos).

##### Descrição dos métodos de cálculo

###### Casco e tubos

O método de cálculo para o projeto e a avaliação de trocadores casco e tubos se baseia no método de Tinker ().

###### Equações fundamentais

A transferência de calor $Q$ entre os fluidos quente e frio em um trocador de calor casco e tubos pode ser escrita como:



\[
Q=m_{t}C_{pt}(T_{t1}-T_{t2})
\]




\[
Q=m_{s}C_{ps}(T_{s1}-T_{s2})
\]




\[
Q=h_{i}A_{ti}(T_{t}-T_{ti})
\]




\[
Q=\frac{2k_{t}\pi nL}{\ln\frac{d_{e}}{d_{i}}}(T_{ti}-T_{te})
\]




\[
Q=h_{e}A_{te}(T_{te}-T_{s})
\]




\[
Q=UA_{te}\Delta T_{m}
\]


As perdas de calor para o ambiente não são consideradas.

Símbolos:







$m_{t}$ vazão do lado dos tubos

$C_{pt}$ capacidade calorífica média do fluido do lado dos tubos

$T_{t1}$ temperatura de entrada do fluido do lado dos tubos

$T_{t2}$ temperatura de saída do fluido do lado dos tubos

$m_{s}$ vazão do lado do casco

$C_{ps}$ capacidade calorífica média do fluido do lado do casco

$T_{s1}$ temperatura de entrada do fluido do lado do casco

$T_{s2}$ temperatura de saída do fluido do lado do casco

$h_{i}$ coeficiente de película médio na parede interna do tubo

$A_{ti}$ área de troca térmica da superfície interna dos tubos

$T_{t}$ temperatura média do fluido nos tubos

$T_{ti}$ temperatura média da superfície interna dos tubos

$k_{t}$ condutividade térmica do tubo

$L$ comprimento total do tubo

$n$ número total de tubos do trocador

$d_{i}$ diâmetro interno do tubo

$d_{e}$ diâmetro externo do tubo

$T_{te}$ temperatura média da superfície externa dos tubos

$h_{e}$ coeficiente de película médio na parede externa do tubo

$A_{te}$ área de troca térmica da superfície externa dos tubos

$T_{s}$ temperatura média do fluido do lado do casco

$U$ coeficiente global de troca térmica

$\triangle T_{m}$ diferença média de temperatura



O fluxo mássico $G_{t}$ do escoamento no lado dos tubos pode ser escrito como:



\[
G_{t}=\rho_{t}V_{t}=\frac{m_{t}}{\frac{n}{N_{t}}S_{ti}}
\]


onde:







$\rho_{t}$ densidade do fluido do lado dos tubos

$V_{t}$ velocidade do escoamento no lado dos tubos

$N_{t}$ número de passes nos tubos

$S_{ti}$ área da seção transversal interna de escoamento dos tubos:


\[
S_{ti}=\frac{\pi d_{i}^{2}}{4}
\]



O fluxo mássico $G_{s}$ do escoamento no lado do casco pode ser escrito como:



\[
G_{s}=\frac{m_{b}}{S_{s}}
\]


onde:







$m_{b}$ fração da vazão total que atravessa o feixe de tubos

$S_{s}$ área da seção de escoamento cruzado através do feixe de tubos:





\[
S_{s}=C_{a}lD_{f}
\]


onde:







$l$ distância entre duas chicanas adjacentes

$D_{f}$ diâmetro do feixe





\[
C_{a}=C_{b}\frac{s-d_{e}}{s}
\]


onde $s$ é o passo dos tubos e







$C_{b}=0.97$ para ▷ e □

$C_{b}=1.37$ para ◇



Para determinar o coeficiente de película do escoamento no lado do casco, temos:



\[
G_{sh}=\frac{m_{s}}{S_{sh}}
\]




\[
S_{sh}=\frac{S_{s}M}{F_{h}}
\]




\[
F_{h}=\frac{1}{1+N_{h}\sqrt{\frac{D_{i}}{s}}}
\]








$S_{sh}$ área efetiva da seção transversal para a troca de calor

$F_{h}$ fração da vazão total que atravessa $S_{s}$



$M$ e $N_{h}$ são fatores de correção obtidos das tabelas das Figuras [1](#fig:Shell-side-heat-transfer), [2](#fig:Shell-side-pressure-drop), [3](#fig:Shell-side-heat-transfer-1), [4](#fig:Shell-side-pressure-drop-1), [5](#fig:Shell-side-heat-transfer-2) e [6](#fig:Shell-side-pressure-drop-2).



<a id="fig:Shell-side-heat-transfer"></a>
![<span id="fig:Shell-side-heat-transfer" data-label="fig:Shell-side-heat-transfer"></span>Característica de transferência de calor do lado do casco para arranjo triangular.](images/screens90/tinker1.png)

*Figura 1: <span id="fig:Shell-side-heat-transfer" data-label="fig:Shell-side-heat-transfer"></span>Característica de transferência de calor do lado do casco para arranjo triangular.*





<a id="fig:Shell-side-pressure-drop"></a>
![<span id="fig:Shell-side-pressure-drop" data-label="fig:Shell-side-pressure-drop"></span>Característica de queda de pressão do lado do casco para arranjo triangular.](images/screens90/tinker2.png)

*Figura 2: <span id="fig:Shell-side-pressure-drop" data-label="fig:Shell-side-pressure-drop"></span>Característica de queda de pressão do lado do casco para arranjo triangular.*





<a id="fig:Shell-side-heat-transfer-1"></a>
![<span id="fig:Shell-side-heat-transfer-1" data-label="fig:Shell-side-heat-transfer-1"></span>Característica de transferência de calor do lado do casco para arranjo quadrado.](images/screens90/tinker3.png)

*Figura 3: <span id="fig:Shell-side-heat-transfer-1" data-label="fig:Shell-side-heat-transfer-1"></span>Característica de transferência de calor do lado do casco para arranjo quadrado.*





<a id="fig:Shell-side-pressure-drop-1"></a>
![<span id="fig:Shell-side-pressure-drop-1" data-label="fig:Shell-side-pressure-drop-1"></span>Característica de queda de pressão do lado do casco para arranjo quadrado.](images/screens90/tinker4.png)

*Figura 4: <span id="fig:Shell-side-pressure-drop-1" data-label="fig:Shell-side-pressure-drop-1"></span>Característica de queda de pressão do lado do casco para arranjo quadrado.*





<a id="fig:Shell-side-heat-transfer-2"></a>
![<span id="fig:Shell-side-heat-transfer-2" data-label="fig:Shell-side-heat-transfer-2"></span>Característica de transferência de calor do lado do casco para arranjo quadrado rodado.](images/screens90/tinker5.png)

*Figura 5: <span id="fig:Shell-side-heat-transfer-2" data-label="fig:Shell-side-heat-transfer-2"></span>Característica de transferência de calor do lado do casco para arranjo quadrado rodado.*





<a id="fig:Shell-side-pressure-drop-2"></a>
![<span id="fig:Shell-side-pressure-drop-2" data-label="fig:Shell-side-pressure-drop-2"></span>Característica de queda de pressão do lado do casco para arranjo quadrado rodado.](images/screens90/tinker6.png)

*Figura 6: <span id="fig:Shell-side-pressure-drop-2" data-label="fig:Shell-side-pressure-drop-2"></span>Característica de queda de pressão do lado do casco para arranjo quadrado rodado.*



###### Coeficiente global de transferência de calor

O HTC global $U$ é dado pela expressão



\[
U=\frac{1}{\frac{d_{e}}{h_{i}d_{i}}+\frac{R_{di}d_{e}}{d_{i}}+\frac{d_{e}}{2k_{t}}\ln\frac{d_{e}}{d_{i}}+R_{de}+\frac{1}{h_{e}}}
\]


onde







$R_{di}$ resistência devida a depósitos na superfície interna dos tubos

$R_{de}$ resistência devida a depósitos na superfície externa dos tubos



###### Diferença média de temperatura

A equação básica de transferência de calor a ser usada no projeto de trocadores de calor é



\[
U=\intop U\Delta TdA
\]


As temperaturas dos fluidos não são constantes e mudam em cada ponto à medida que o calor é transferido do fluido quente para o fluido frio, o que resulta em uma variação das diferenças de temperatura entre os fluidos ao longo do trocador.

Às variações de temperatura estão associadas as propriedades térmicas dos fluidos e dos materiais, o que implica variações nas resistências térmicas e, portanto, no coeficiente global $U$ .

No entanto, no projeto de um trocador, geralmente calculamos um valor médio para $U$ , as propriedades de cada fluido são avaliadas na média aritmética das temperaturas das extremidades, e o valor resultante é considerado constante. Assim, podemos escrever:



\[
Q=UA\Delta T_{m}
\]


onde



\[
\Delta T_{m}=\frac{1}{A}\intop_{0}^{A}\Delta TdA
\]


Quando se conhece como $\Delta T$ varia dentro do trocador, a expressão acima pode ser integrada, o que resulta em algo como



\[
\Delta T_{m}=F\times LMTD
\]


onde $LMTD$ é a média logarítmica das diferenças de temperatura nas condições do trocador, calculada como se o trocador fosse de contracorrente, com apenas um passe no casco e um passe nos tubos.

$F$ é um fator de correção dado por fórmulas e gráficos como o da Figura [7](#fig:Shell-side-heat-transfer-3), onde P e R são dados por



\[
P=\frac{T_{t2}-T_{t1}}{T_{s1}-T_{t1}}
\]




\[
R=\frac{T_{s1}-T_{s2}}{T_{t2}-T_{t1}}
\]




<a id="fig:Shell-side-heat-transfer-3"></a>
![<span id="fig:Shell-side-heat-transfer-3" data-label="fig:Shell-side-heat-transfer-3"></span>Fator de correção da LMTD.](images/screens90/tinker7.png)

*Figura 7: <span id="fig:Shell-side-heat-transfer-3" data-label="fig:Shell-side-heat-transfer-3"></span>Fator de correção da LMTD.*



###### Coeficiente de película

O coeficiente de película $h_{e}$ é obtido dos gráficos das Figuras [1](#fig:Shell-side-heat-transfer), [3](#fig:Shell-side-heat-transfer-1) e [5](#fig:Shell-side-heat-transfer-2) em função do número de Reynolds $Re_{h}$ e do $\nicefrac{s}{d_{e}}$ :



\[
Re_{h}=\frac{G_{sh}d_{e}}{\mu_{s}}
\]


###### Queda de pressão no lado dos tubos



\[
P_{1}-P_{2}=f_{D}\frac{L}{d_{i}}\frac{\rho_{t}V_{t}^{2}}{2}
\]




\[
\frac{1}{\sqrt{f_{d}}}=-2\log\left(\frac{\varepsilon/d_{i}}{3.7}+\frac{2.51}{Re\sqrt{f_{D}}}\right)
\]


Valor inicial de $f_{D}$ :



\[
f_{D0}=0.25\left[\log\left(\frac{\varepsilon/d_{i}}{3.7}+\frac{5.74}{\sqrt{Re}}\right)\right]^{-2}
\]


Correção da viscosidade:



\[
f_{Dc}=f_{D}\left(\frac{\mu_{ti}}{\mu_{t}}\right)^{0.14}
\]


###### Queda de pressão no lado do casco



\[
\Delta P_{s}=4f_{s}\frac{G_{sf}^{2}}{2\rho_{c}}C_{x}\left(1-\frac{H}{D_{i}}\right)\frac{D_{i}}{s}N'_{B}\left(1+\frac{Ys}{D_{i}}\right)\left(\frac{\mu_{te}}{\mu_{s}}\right)^{0.14}
\]








$C_{x}=1.154$ para o arranjo ▷

$C_{x}=1.0$ para o arranjo □

$C_{x}=1.414$ para o arranjo ◇



$\left(1+\frac{Ys}{D_{i}}\right)$ é obtido dos gráficos das Figuras [1](#fig:Shell-side-heat-transfer), [3](#fig:Shell-side-heat-transfer-1) e [5](#fig:Shell-side-heat-transfer-2). $N'_{B}$ é o número de espaços entre chicanas e é dado por $N'_{B}=N_{B}+1$ , onde $N_{B}$ é o número de chicanas.

#### Resfriador a ar




![Modelo do Resfriador a Ar (<em>Air Cooler</em>)](images/screens80/aircooler.png)

*Modelo do Resfriador a Ar (<em>Air Cooler</em>)*



O Resfriador a Ar (*Air Cooler*) modela um trocador de calor do tipo fin-fan em que o fluido de processo escoa através de feixes de tubos e o ar ambiente é o meio de resfriamento no lado do casco (externo). O cálculo se baseia em uma variante simplificada do modelo de transferência de calor de casco e tubos.

###### *Parâmetros de entrada* {#parâmetros-de-entrada-7-.unnumbered}

O modelo de Resfriador a Ar do DWSIM tem três modos de cálculo:

- Especificar Temperatura de Saída (*Specify Outlet Temperature*): você precisa fornecer a temperatura de saída do fluido, e o DWSIM calcula o UA Global (*Overall UA*) e o Calor Trocado (*Heat Exchanged*).

- Especificar Geometria dos Tubos (*Specify Tube Geometry*): neste modo, você precisa fornecer a geometria dos tubos, e o DWSIM calcula as temperaturas de saída, a queda de pressão nos tubos, o HTC global (U), a LMTD e a área de troca. Este modo de cálculo usa uma versão simplificada do método de Tinker para o cálculo de trocadores casco e tubos, com uma modificação no coeficiente de transferência de calor externo (convecção).

- Especificar UA Global (*Specify Overall UA*): neste modo, você precisa fornecer o UA Global, e o DWSIM calcula o Calor Trocado e a Temperatura de Saída.

Você só pode fornecer a queda de pressão do fluido quente no trocador nos modos 1 e 3.

###### *Modo de cálculo* {#modo-de-cálculo-1-.unnumbered}

O Resfriador a Ar é calculado com a equação fundamental da taxa de transferência de calor:



\[
Q=UA\Delta T_{ml},
\]


\
onde: $Q$ = calor transferido, $A$ = área de transferência de calor (superfície externa) e $\Delta T_{ml}$ = média logarítmica das diferenças de temperatura (LMTD). O balanço de energia de cada corrente é:



\[
Q=\dot{m}\,\Delta H,
\]


\
onde $\dot{m}$ é a vazão mássica e $\Delta H$ é a variação de entalpia específica entre a saída e a entrada.

#### Separador de componentes

O Separador de Componentes (*Component Separator*) é uma operação unitária idealizada de balanço de massa que distribui os componentes da alimentação entre duas correntes de produto de acordo com frações de separação ou vazões absolutas especificadas pelo usuário. Nenhum equilíbrio termodinâmico é resolvido para a separação em si; depois que a divisão dos componentes é aplicada, o balanço de energia e os estados de fases das correntes de saída são calculados por cálculos de flash.

###### *Parâmetros de entrada* {#parâmetros-de-entrada-8-.unnumbered}

- Corrente Especificada (*Specified stream*): define a corrente à qual as especificações de separação serão aplicadas. ”0” corresponde à corrente de saída 1 (topo) e ”1” corresponde à corrente de saída 2 (fundo).

###### ***Resultados*** {#resultados-2-.unnumbered}

- Desbalanço de energia (*Energy imbalance*): diferença entre as entalpias das correntes de saída e de entrada. Em alguns casos, ela pode ser interpretada como a energia necessária para fazer a separação.

#### Placa de orifício

Este modelo implementa a norma ISO 5167 para medidores de vazão de placa de orifício fina. Ele calcula a pressão diferencial através do orifício e a perda de pressão permanente. Quando ele é usado em conjunto com a operação lógica Ajuste, é possível empregá-lo para calcular retroativamente as vazões das correntes a partir de uma pressão diferencial medida.

###### *Parâmetros de entrada* {#parâmetros-de-entrada-9-.unnumbered}

- Tomadas de Pressão (*Pressure tappings*): selecione a opção que corresponde ao arranjo das tomadas para a leitura de pressão.

- Diâmetro do Orifício (*Orifice diameter*): diâmetro interno da placa.

- Beta (d/D): razão entre os diâmetros interno e externo da placa.

- Fator de Correção (*Correction factor*): multiplicador da vazão mássica usado no cálculo da queda de pressão através do orifício. O padrão é 1.

###### ***Resultados*** {#resultados-3-.unnumbered}

- Queda de Pressão no Orifício (*Orifice pressure drop*): queda de pressão através do orifício. Este é o valor lido pelas tomadas.

- Queda de Pressão Global (*Overall pressure drop*): perda de pressão permanente depois da recuperação de pressão a jusante. Este valor é sempre menor ou igual à pressão diferencial do orifício.

- Delta T: queda de temperatura através do orifício, considerando que o processo é uma expansão adiabática.

#### Operação unitária personalizada

A Operação Unitária Personalizada (*Custom Unit Operation*) permite que o usuário defina a lógica de cálculo por meio de um script que é executado dentro do método Calculate() chamado pelo solver do fluxograma. Estão disponíveis até seis correntes de matéria: três entradas e três saídas.

As linguagens disponíveis são IronPython, IronRuby, VBScript e JScript. Você pode usar no seu script algumas variáveis de referência predefinidas, definidas como atalhos para os objetos mais comuns:







**ims1** Corrente de matéria de entrada no slot 1 (instância da classe MaterialStream)

**ims2** Corrente de matéria de entrada no slot 2 (instância da classe MaterialStream)

**ims3** Corrente de matéria de entrada no slot 3 (instância da classe MaterialStream)

**oms1** Corrente de matéria de saída no slot 1 (instância da classe MaterialStream)

**oms2** Corrente de matéria de saída no slot 2 (instância da classe MaterialStream)

**oms3** Corrente de matéria de saída no slot 3 (instância da classe MaterialStream)

**Me** Variável de referência à instância do objeto Custom UO (classe CustomUO UnitOperation)

**Flowsheet** Variável de referência ao objeto do fluxograma ativo (classe FormChild)

**Solver** Instância da classe do solver do fluxograma, usada para enviar comandos ao calculador (classe COMSolver)

**Spreadsheet** Variável de referência ao objeto Planilha (Spreadsheet).



#### Separador de sólidos

O Separador de Sólidos (*Solids Separator*) divide uma corrente de alimentação multifásica em um produto líquido e um produto sólido, com base em eficiências de separação especificadas pelo usuário para cada fase.

###### *Parâmetros de entrada* {#parâmetros-de-entrada-10-.unnumbered}

- Eficiência de Separação de Sólidos (*Solids Separation Efficiency*): define a quantidade de sólidos na corrente líquida. Uma eficiência de 100% significa que a corrente líquida não contém sólidos.

- Eficiência de Separação de Líquidos (*Liquids Separation Efficiency*): define a quantidade de líquido na corrente de sólidos. Uma eficiência de 100% significa que a corrente de sólidos não contém líquido.

###### *Método de cálculo* {#método-de-cálculo-6-.unnumbered}

O separador de sólidos faz um balanço de massa por componente, distribuindo as fases sólida e líquida da corrente de entrada em duas correntes de produto distintas de acordo com as eficiências especificadas.

#### Filtro contínuo de torta

Em um filtro contínuo, a alimentação, o filtrado e a torta se movem a vazões constantes e estáveis. É evidente que o processo consiste em várias etapas em série - formação da torta, lavagem, secagem e descarga - e que cada etapa envolve uma mudança progressiva e contínua das condições. A queda de pressão através do filtro durante a formação da torta, no entanto, é mantida constante.

###### *Método de cálculo* {#método-de-cálculo-7-.unnumbered}

Para um filtro contínuo de torta, a equação que relaciona as características do filtro com a taxa de produção de sólidos é



\[
\frac{\dot{m_{c}}}{A_{T}}=\frac{\left[2c\alpha\triangle Pfn/\mu+\left(nR_{m}\right)^{2}\right]^{0,5}-nR_{m}}{\alpha},
\]








onde:

$\dot{m_{c}}$ taxa de produção de sólidos, $kg/s$

$A_{T}$ área total do filtro, $m^{2}$

$\Delta P$ queda de pressão total, $Pa$

$f$ fração da área do filtro disponível para a formação da torta

$c$ concentração de sólidos na corrente de sólidos

$\alpha$ resistência específica da torta, $m/kg$

$R_{m}$ resistência do meio filtrante, $m^{-1}$

$n$ velocidade do tambor, $s^{-1}$



###### *Parâmetros de entrada e de saída* {#parâmetros-de-entrada-e-de-saída-.unnumbered}

- Resistência do Meio Filtrante (*Filter Medium Resistance*): resistência ao escoamento do meio filtrante;

- Resistência Específica da Torta (*Specific Cake Resistance*): resistência específica da torta ao escoamento;

- Tempo de Ciclo (*Cycle Time*): tempo de ciclo do filtro.

- Umidade Relativa da Torta (*Cake Relative Humidity*): umidade da torta do filtro, em % em base úmida;

- Modo de Cálculo do Filtro (*Filter Calculation Mode*): Projeto ou Simulação. Se ***Projeto*** (*Design*) for selecionado, o DWSIM calcula a área do filtro a partir da queda de pressão total. Se ***Simulação*** (*Simulation*) for selecionado, ele faz o contrário;

- Área Total de Filtração (*Total Filter Area*): área do filtro medida perpendicularmente à direção do escoamento;

- Queda de Pressão (*Pressure Drop*): queda de pressão total através do filtro (torta + meio).

#### Operação unitária Excel

A Operação Unitária (*Unit Operation*) Excel (planilha) permite implementar modelos de cálculo definidos pelo usuário em uma pasta de trabalho externa do Microsoft Excel.

Cada instância desta operação unitária é associada a um arquivo Excel próprio, que segue um modelo predefinido. Em cada iteração do solver, o DWSIM escreve os dados das correntes de entrada e os parâmetros definidos pelo usuário na pasta de trabalho, dispara o cálculo da planilha e lê os resultados de volta para preencher as correntes de saída. Os parâmetros definidos pelo usuário podem ser transferidos nos dois sentidos. Até quatro correntes de matéria podem ser conectadas tanto no lado de entrada quanto no lado de saída. Uma corrente de energia recebe a energia calculada pelo balanço de entalpia global.

###### Parâmetros de cálculo

Os parâmetros de cálculo são definidos dentro do arquivo de definição do Excel como parâmetros de entrada.

**Editor:** mostra o arquivo Excel associado a esta operação unitária. Clique no nome do arquivo para abrir o editor da unidade. Depois que o modelo da planilha é avaliado, o DWSIM calcula o balanço de entalpia global entre todas as correntes de entrada e de saída para determinar o calor líquido adicionado ou removido. Os parâmetros de saída adicionais definidos na pasta de trabalho também são lidos de volta no DWSIM.

**Botão Buscar (*Search*):** busca o arquivo Excel que será associado à operação unitária

**Botão Criar Novo (*Create New*):** cria um novo arquivo de definição a partir do modelo embutido. O arquivo pode então ser aberto e editado diretamente no Excel; as alterações são salvas dentro do Excel.

**Arquivo de definição do Excel:** o arquivo de definição do Excel tem uma estrutura fixa que não deve ser alterada. Se o layout for modificado, o DWSIM não vai conseguir ler e escrever os dados corretamente.

###### Aba de entrada

O DWSIM escreve as propriedades de todas as correntes de entrada conectadas na área azul. Da linha 12 para baixo, todos os componentes e as suas vazões molares são listados. A área vermelha contém os parâmetros necessários para o cálculo. Esses parâmetros são mostrados no DWSIM como "Parâmetros de Cálculo" (*Calculation Parameters*) na aba de propriedades da ExcelUO. Você pode listar aqui quantas propriedades quiser. O DWSIM começa a ler a lista abaixo do cabeçalho, para baixo, até encontrar uma célula vazia. Cada parâmetro tem um nome, um valor, uma unidade e uma anotação.

###### Aba de saída

A aba de saída tem a mesma estrutura da aba de entrada. As vazões molares de cada componente de cada corrente de saída devem ser escritas nos seus campos pelos procedimentos de cálculo definidos pelo usuário. Você também precisa calcular a temperatura e a pressão de todas as correntes que saem da unidade. A entalpia de cada corrente é calculada automaticamente pelo DWSIM depois que os cálculos do Excel terminam.

###### Resultados

O DWSIM calcula o balanço de entalpia da unidade como a entalpia das correntes de saída menos a entalpia das correntes de entrada. O resultado desse cálculo é escrito na corrente de energia. Depois que os cálculos no Excel terminam, o DWSIM verifica o balanço de massa da unidade. Se o balanço de massa não estiver correto, o DWSIM emite uma mensagem de erro.

#### Operação unitária de fluxograma

A Operação Unitária de Fluxograma (*Flowsheet Unit Operation*) permite executar um arquivo de simulação XML como um bloco dentro de outro fluxograma. Isso pode ser útil quando você tem uma simulação grande e quer dividi-la em vários blocos menores, que podem ser executados como simulações independentes, o que facilita a manutenção, as modificações e a correção de erros nos blocos menores.

A transferência de massa entre os fluxogramas é feita componente a componente, ou seja, se um componente não estiver presente nas duas simulações, os seus dados de vazão serão apagados no fluxograma interno e ele será ignorado no fluxograma externo. A massa é transferida para o fluxograma interno e a partir dele pela associação entre as correntes de entrada e de saída

de matéria (*Material Streams*) conectadas à Flowsheet UO e as correntes do fluxograma interno. Além das informações de vazão mássica/molar, a temperatura, a pressão e a entalpia também são escritas no fluxograma interno e lidas dele.

O DWSIM usa os modelos de Pacote de Propriedades (*Property Package*) definidos no fluxograma interno para fazer os balanços de massa e de energia. Somente configurações como os cálculos em paralelo na CPU e na GPU afetam a forma como o DWSIM faz os cálculos dentro do bloco, porque ele usa os parâmetros definidos quando o fluxograma interno foi salvo pela última vez.

Você pode selecionar parâmetros/propriedades de objetos do fluxograma interno para expô-los ao fluxograma externo, o que permite usar esses parâmetros em casos de otimização e de Análise de Sensibilidade (*Sensitivity Analysis*), em blocos de script e também para exibi-los no fluxograma externo.

###### Conexões

Há dez portas de entrada e dez portas de saída de Corrente de Matéria (*Material Stream*) disponíveis para a conexão com correntes de matéria do fluxograma interno.

Depois de conectar as correntes às portas, você precisa abrir o Painel de Controle (*Control Panel*) para mapear as correntes conectadas para as correntes do fluxograma interno.

###### Parâmetros de cálculo

**Arquivo da simulação (*Simulation file*):** seleciona o arquivo de simulação XML que será usado como fluxograma interno.

**Painel de Controle (*Control Panel*):** abre o Painel de Controle para inicializar o fluxograma, definir o mapeamento das correntes, expor parâmetros de entrada e de saída do fluxograma interno e definir o modo de transferência de massa.

**Inicializar ao carregar (*Initialize on load*):** se for verdadeiro, inicializa o fluxograma interno durante a abertura do fluxograma principal.

**Atualizar dados de processo ao salvar (*Update process data on saving*):** quando o arquivo da simulação principal é salvo, o DWSIM atualiza os dados de processo do fluxograma interno no arquivo XML selecionado. Somente os dados de processo dos objetos calculados pelo solver são atualizados. As outras configurações permanecem inalteradas.

**Redirecionar mensagens do calculador (*Redirect calculator messages*):** mostra os detalhes dos cálculos do fluxograma interno na janela de log do fluxograma principal.

**Ver fluxograma (*View flowsheet*):** mostra o PFD do fluxograma interno.

###### Parâmetros de entrada vinculados

Esta seção mostra os parâmetros que você selecionou no painel de controle para usar como parâmetros de entrada no fluxograma externo. Eles podem ser alterados a qualquer momento e disparam o cálculo do bloco de fluxograma.

###### Parâmetros de saída vinculados

Esta seção mostra os parâmetros que você selecionou no painel de controle para usar como parâmetros de saída no fluxograma externo. Eles são somente leitura e só são atualizados depois que o bloco de fluxograma é calculado com sucesso.

###### Resultados

**Erro do balanço de massa (*Mass balance error*):** mostra o erro do balanço de massa em %. Ele pode ser útil para detectar correntes órfãs no fluxograma interno, ou seja, correntes que funcionam como correntes de entrada ou de saída no fluxograma interno, mas que não estão conectadas a nenhuma corrente do fluxograma principal, porque isso pode levar a grandes erros no balanço de massa.

**Painel de Controle:** Use o Painel de Controle para inicializar o fluxograma. Somente depois da inicialização você poderá fazer as conexões e expor parâmetros do fluxograma interno. Você também pode usar o botão "Inicializar/Recarregar" (*Initialize/Reload*) para recarregar o arquivo da simulação depois de fazer alterações na simulação abrindo-a em outra janela do DWSIM.

###### Visualização do fluxograma interno

Quando você clica no botão "Ver Fluxograma" (*View Flowsheet*) na grade de propriedades, é possível ver o fluxograma interno, verificar as propriedades dos objetos e o layout geral. Você não pode alterar nada aqui, por isso qualquer tentativa de alteração vai resultar em um erro.

#### Célula a combustível PEM




![Modelo da célula a combustível PEM (<em>PEM Fuel Cell</em>)](images/screens80/pemfc.png)

*Modelo da célula a combustível PEM (<em>PEM Fuel Cell</em>)*



As **células a combustível de membrana de troca de prótons (PEMFC)**, também conhecidas como células a combustível de membrana de eletrólito polimérico (PEM), são um tipo de célula a combustível desenvolvido principalmente para aplicações em transporte, além de aplicações estacionárias e portáteis de células a combustível. As suas características distintivas incluem faixas de temperatura/pressão mais baixas (50 a 100 °C) e uma membrana especial de eletrólito polimérico condutora de prótons. As PEMFCs geram eletricidade e operam pelo princípio oposto ao da eletrólise PEM, que consome eletricidade.

O modelo de célula a combustível PEM do DWSIM é uma interface para o **Amphlett Static Model** da **OPEM Python Library** (<https://www.ecsim.ir/opem/>).

O modelo estático de Amphlett tem sido usado para prever o desempenho de células a combustível de membrana de troca de prótons. Os conceitos principais do modelo estático de Amphlett são a tensão de Nernst, a perda por polarização de ativação, a perda por polarização ôhmica e a perda por polarização de concentração. O modelo estático de Amphlett tem uma abordagem mecanística e empírica para descrever o desempenho das células a combustível de membrana de troca de prótons. O potencial padrão ideal de uma célula a combustível H2/O2 é de 1.229 V, com água líquida como produto. O potencial real da célula é menor que o seu potencial de referência por causa das perdas irreversíveis.

Para mais informações sobre as entradas e as saídas do modelo, visite [https://www.ecsim.ir/opem/doc/Static/Amphlett.html](this link).

#### Eletrolisador de água




![Modelo do Eletrolisador de Água (<em>Water Electrolyzer</em>)](images/screens80/electrolyzer.png)

*Modelo do Eletrolisador de Água (<em>Water Electrolyzer</em>)*



A eletrólise da água, também conhecida como decomposição eletroquímica da água, é o processo em que se usa eletricidade para decompor a água em gás oxigênio e gás hidrogênio por um processo chamado eletrólise. O gás hidrogênio liberado dessa forma pode ser usado como combustível de hidrogênio ou misturado novamente com o oxigênio para formar o gás oxídrico, que é usado em soldagem e em outras aplicações.

A eletrólise da água requer uma diferença de potencial mínima de 1.23 volts, embora, nessa tensão, seja necessário calor externo do ambiente.

###### Guia de configuração e cálculo {#guia-de-configuração-e-cálculo-.unnumbered}

- O modelo do Eletrolisador de Água (*Water Electrolyzer*) precisa que água, hidrogênio e oxigênio sejam adicionados à simulação e que haja água líquida na corrente de entrada.

- Parâmetros de Entrada (*Input Parameters*): tensão total e número de células.

- Parâmetros de Saída (*Output Parameters*): Tensão da Célula (*Cell Voltage*), Corrente (*Current*), Transferência de Elétrons (*Electron Transfer*) e Calor Residual (*Waste Heat*).

- Depois do cálculo, a potência gerada é enviada para a corrente de energia, enquanto o calor residual é adicionado à corrente de matéria de saída, o que aumenta a sua temperatura.

#### Turbina hidrelétrica




![Modelo da Turbina Hidrelétrica (<em>Hydroelectric Turbine</em>)](images/screens80/hydroelectricturbine.png)

*Modelo da Turbina Hidrelétrica (<em>Hydroelectric Turbine</em>)*



Uma turbina hidrelétrica é uma máquina rotativa que converte a energia cinética e a energia potencial da água em trabalho mecânico.

As turbinas hidráulicas foram desenvolvidas no século XIX e foram muito usadas para gerar energia industrial antes das redes elétricas. Hoje, elas são usadas principalmente para a geração de energia elétrica. As turbinas hidráulicas são encontradas principalmente em barragens, para gerar energia elétrica a partir da energia potencial da água.

###### Guia de configuração e cálculo {#guia-de-configuração-e-cálculo-1-.unnumbered}

- O modelo da Turbina Hidrelétrica (*Hydroelectric Turbine*) converte a altura e a velocidade da corrente de entrada em energia utilizável pelo processo.

- Parâmetros de entrada: Altura Estática (*Static Head*), Velocidade de Entrada (*Inlet Velocity*), Velocidade de Saída (*Outlet Velocity*) e Eficiência (*Efficiency*).

- Parâmetros de saída: Carga Cinética (*Velocity Head*), Altura Total (*Total Head*), Potência Gerada (*Generated Power*).

- A potência gerada é calculada por



\[
P=\eta\,\rho\,g\,h\,q
\]


onde:







$P$ potência gerada (W)

$\eta$ eficiência (0.00-1.00)

$\rho$ densidade do fluido (kg/m3)

$g$ aceleração da gravidade (9.81 m/s2)

$h$ altura total (m)



- A altura total é calculada por



\[
h=h_{s}+h_{v}
\]


onde







$h_{s}$ altura estática (m)

$h_{v}$ carga cinética (m), calculada por





\[
h_{v}=\frac{v_{in}^{2}-v_{out}^{2}}{2g}
\]


#### Turbina eólica




![Modelo da Turbina Eólica (<em>Wind Turbine</em>)](images/screens80/windturbine.png)

*Modelo da Turbina Eólica (<em>Wind Turbine</em>)*



Uma turbina eólica é um equipamento que converte a energia cinética do vento em energia elétrica. Há centenas de milhares de turbinas de grande porte, em instalações conhecidas como parques eólicos. Elas são uma fonte cada vez mais importante de energia renovável intermitente e são usadas em muitos países para reduzir os custos de energia e a dependência dos combustíveis fósseis.

###### Guia de configuração e cálculo {#guia-de-configuração-e-cálculo-2-.unnumbered}

- O modelo da Turbina Eólica (*Wind Turbine*) converte a energia do ar (vento) em energia utilizável pelo processo.

- Parâmetros de entrada: Velocidade do Vento (*Wind Speed*), Temperatura Atmosférica (*Atmospheric Temperature*) e Pressão Atmosférica, Umidade Relativa (*Relative Humidity*), Diâmetro do Rotor (*Rotor Diameter*), Eficiência e Número de Unidades (*Number of Units*).

- Parâmetros de saída: Potência Gerada (*Generated Power*), Potência Teórica Máxima (*Maximum Theoretical Power*) e Massa Específica do Ar Calculada (*Calculated Air Density*).

- As condições atmosféricas são usadas para calcular a densidade do ar.

- A conservação da massa exige que a quantidade de ar que entra em uma turbina e que sai dela seja igual. Por isso, a lei de Betz dá a extração máxima possível da potência do vento por uma turbina eólica como 16⁄27 (59.3%) da taxa com que a energia cinética do ar chega à turbina (ref. [T̈he Physics of Wind Turbines Kira Grogg Carleton College, 2005, p. 8̈](http://apps.carleton.edu/campus/library/digitalcommons/assets/pacp_7.pdf)).

- Assim, a potência teórica máxima de uma máquina eólica é 16/27 vezes a taxa com que a energia cinética do ar chega à área efetiva do disco da máquina. Se a área efetiva do disco for $A$ e a velocidade do vento for $v$ , a potência teórica máxima $P_{max}$ é:



\[
{\displaystyle P_{max}=\frac{16}{27}\frac{1}{2}\rho v^{3}A=\frac{8}{27}\rho v^{3}A},
\]


onde $ρ$ é a densidade do ar. A potência real gerada é dada por



\[
{\displaystyle P=}n\,\eta\,P_{max}
\]


#### Painel solar




![Modelo do Painel Solar (<em>Solar Panel</em>)](images/screens80/solarpanel.png)

*Modelo do Painel Solar (<em>Solar Panel</em>)*



Um painel de células solares, painel solar elétrico, módulo fotovoltaico (FV) ou painel solar é um conjunto de células fotovoltaicas montadas em uma estrutura para instalação. Os painéis solares usam a luz do sol como fonte de energia para gerar eletricidade em corrente contínua. Um conjunto de módulos FV é chamado de painel FV, e um sistema de painéis FV é chamado de arranjo. Os arranjos de um sistema fotovoltaico fornecem eletricidade solar para equipamentos elétricos.

###### Guia de configuração e cálculo {#guia-de-configuração-e-cálculo-3-.unnumbered}

- O Painel Solar (*Solar Panel*) converte a energia da irradiação solar em energia utilizável pelo processo.

- Parâmetros de entrada: Irradiação Solar (*Solar Irradiation*) (kW/m2), Área do Painel (*Panel Area*), eficiência do painel e Número de Painéis (*Number of Panels*).

- Parâmetros de saída: Potência Gerada (*Generated Power*).

- A Potência Gerada é calculada por



\[
{\displaystyle P=}\eta\,n\,S\,A\,
\]


onde







$P$ potência gerada (kW)

$\eta$ eficiência do painel

$n$ número de painéis

$S$ irradiação solar (kW/m2)

$A$ área do painel (m2)



#### Forno

##### Visão geral

O Forno (*Fired Heater*), também chamado de forno de processo ou aquecedor de fogo direto, é uma operação unitária muito usada no refino de petróleo e em processos petroquímicos. Ele transfere o calor liberado pela combustão de um combustível, tipicamente gás combustível de refinaria ou gás natural, para um fluido de processo que escoa por tubos dentro do forno.

Esta implementação do DWSIM modela um forno de duas zonas, composto por uma seção de radiação, uma seção de choque (shield) opcional e uma seção de convecção, com uma chaminé no topo. O modelo aceita duas correntes de matéria como entrada: o fluido de processo a ser aquecido e a corrente de gás combustível. Ele produz duas correntes de saída: o fluido de processo aquecido e os gases de combustão.

##### Configurações de forno disponíveis

O modelo permite três geometrias de forno: cilíndrico vertical com queima ascendente (casco cilíndrico com serpentina de tubos verticais e queimadores no piso), caixa horizontal (cabine retangular com passes de tubos horizontais) e caixa vertical (cabine retangular com passes de tubos verticais ao longo das paredes laterais e queimadores no piso, a configuração mais comum no refino de petróleo).

##### Modos de operação

O forno pode ser especificado em três modos. No modo de temperatura de saída, o usuário especifica a temperatura de saída do processo desejada, e o modelo calcula o consumo de combustível necessário. No modo de carga térmica, o usuário especifica a carga térmica total absorvida, e o modelo calcula o consumo de combustível e a temperatura de saída do processo. No modo de vazão de combustível, o usuário especifica a vazão da corrente de combustível como uma corrente de matéria, e o modelo calcula a carga térmica absorvida e a temperatura de saída do processo.

##### Conexões

A operação unitária tem quatro conexões de correntes. A entrada do processo é uma corrente de matéria que leva o fluido de processo frio para a seção de convecção e precisa de temperatura, pressão, vazão e composição. A entrada de combustível é uma corrente de matéria que leva o gás combustível ou o combustível líquido para os queimadores, e a sua composição é usada nos cálculos estequiométricos de combustão. A saída do processo é uma corrente de matéria que leva o fluido de processo quente que sai da seção de radiação. A saída dos gases de combustão é uma corrente de matéria que leva os produtos de combustão que saem da seção de convecção, com uma composição que inclui $CO_{2}$ , $H_{2}O$ , $N_{2}$ , $O_{2}$ e $SO_{2}$ .

##### Modelo de combustão

O modelo de combustão calcula a combustão estequiométrica da corrente de combustível com base na sua composição molar. Cada componente combustível sofre oxidação completa.

###### Reações de combustão

Para um hidrocarboneto genérico $\text{C}_{n}\text{H}_{m}$ :



\[
\text{C}_{n}\text{H}_{m}+\left(n+\frac{m}{4}\right)\text{O}_{2}\rightarrow n\,\text{CO}_{2}+\frac{m}{2}\,\text{H}_{2}\text{O}
\]


Para o hidrogênio:



\[
\text{H}_{2}+\frac{1}{2}\,\text{O}_{2}\rightarrow\text{H}_{2}\text{O}
\]


Para o monóxido de carbono:



\[
\text{CO}+\frac{1}{2}\,\text{O}_{2}\rightarrow\text{CO}_{2}
\]


Para o sulfeto de hidrogênio:



\[
\text{H}_{2}\text{S}+\frac{3}{2}\,\text{O}_{2}\rightarrow\text{SO}_{2}+\text{H}_{2}\text{O}
\]


###### Componentes combustíveis disponíveis

| **Componente** | **Fórmula** | $\nu_{\text{O}_{2}}$ | $\nu_{\text{CO}_{2}}$ | $\nu_{\text{H}_{2}\text{O}}$ | **PCI \[kJ/mol\]** |
|:---|:--:|:--:|:--:|:--:|:--:|
| Metano | CH$_{4}$ | 2.0 | 1 | 2 | 802.3 |
| Etano | C$_{2}$H$_{6}$ | 3.5 | 2 | 3 | 1427.8 |
| Propano | C$_{3}$H$_{8}$ | 5.0 | 3 | 4 | 2043.9 |
| n-Butano | C$_{4}$H$_{10}$ | 6.5 | 4 | 5 | 2657.3 |
| n-Pentano | C$_{5}$H$_{12}$ | 8.0 | 5 | 6 | 3272.1 |
| Hidrogênio | H$_{2}$ | 0.5 | 0 | 1 | 241.8 |
| Monóxido de carbono | CO | 0.5 | 1 | 0 | 283.0 |
| Sulfeto de hidrogênio | H$_{2}$S | 1.5 | 0 | 1 | 518.0 |
| Etileno | C$_{2}$H$_{4}$ | 3.0 | 2 | 2 | 1323.1 |
| Propileno | C$_{3}$H$_{6}$ | 4.5 | 3 | 3 | 1926.4 |

Coeficientes estequiométricos e poderes caloríficos inferiores dos componentes combustíveis disponíveis.

###### Necessidade de ar

A necessidade estequiométrica total de oxigênio é:



\[
\dot{n}_{\text{O}_{2},\text{stoich}}=\sum_{i}\dot{n}_{f,i}\;\nu_{\text{O}_{2},i}
\]


onde $\dot{n}_{f,i}$ é a vazão molar do componente combustível $i$ , $\nu_{\text{O}_{2},i}$ é o coeficiente estequiométrico de $\text{O}_{2}$ para esse componente, e o somatório abrange todas as espécies combustíveis da corrente de combustível.

A vazão molar real de ar, considerando a fração de excesso de ar $e_{a}$ , é:



\[
\dot{n}_{\text{air}}=\frac{\dot{n}_{\text{O}_{2},\text{stoich}}}{y_{\text{O}_{2},\text{air}}}\left(1+e_{a}\right)
\]


onde $y_{\text{O}_{2},\text{air}}=0.2095$ é a fração molar de $\text{O}_{2}$ no ar seco e $e_{a}$ é a fração de excesso de ar (por exemplo, $e_{a}=0.15$ para $15\%$ de excesso). A composição do ar é considerada como $20.95\%$ $\text{O}_{2}$ , $78.08\%$ $\text{N}_{2}$ e $0.93\%$ $\text{Ar}$ em base molar, com aproximadamente $1\%$ de umidade.

###### Calor liberado

O calor total liberado pela combustão, com base no poder calorífico inferior, é:



\[
Q_{\text{rel}}=\sum_{i}\dot{n}_{f,i}\cdot\text{LHV}_{i}
\]


onde $\text{LHV}_{i}$ é o poder calorífico inferior do componente combustível $i$ , em $\text{J}/\text{mol}$ .

###### Temperatura adiabática de chama

A temperatura adiabática de chama $T_{\text{flame}}$ é obtida pela resolução iterativa do balanço de entalpia:



\[
Q_{\text{rel}}+\dot{n}_{\text{air}}\int_{T_{\text{ref}}}^{T_{\text{air}}}C_{p,\text{air}}(T)\,dT=\sum_{j}\dot{n}_{fg,j}\int_{T_{\text{ref}}}^{T_{\text{flame}}}C_{p,j}(T)\,dT
\]


onde $T_{\text{ref}}=298.15\;\text{K}$ é a temperatura de referência, $T_{\text{air}}$ é a temperatura de entrada do ar de combustão, $C_{p,j}(T)$ são funções polinomiais da capacidade calorífica de cada espécie $j$ dos gases de combustão e $\dot{n}_{fg,j}$ é a vazão molar da espécie $j$ dos gases de combustão. O modelo usa a iteração de Newton–Raphson para resolver $T_{\text{flame}}$ .

###### Correlações de capacidade calorífica

As capacidades caloríficas molares $C_{p}$ \[ $\text{J}/(\text{mol}\cdot\text{K})$ \] são expressas como polinômios de terceira ordem da temperatura $T$ \[K\]:



\[
C_{p}(T)=a+bT+cT^{2}+dT^{3}
\]


onde $a$ , $b$ , $c$ e $d$ são coeficientes específicos de cada espécie, listados na Tabela  [1](#tab:Cp_coefficients) .



<a id="tab:Cp_coefficients"></a>



| **Espécie** | $a$ | $b$ | $c$ | $d$ |
|:---|:--:|:--:|:--:|:--:|
| $\text{CO}_{2}$ | 22.26 | $5.981\times10^{-2}$ | $-3.501\times10^{-5}$ | $7.469\times10^{-9}$ |
| $\text{H}_{2}\text{O}$ | 32.24 | $1.924\times10^{-3}$ | $1.055\times10^{-5}$ | $-3.596\times10^{-9}$ |
| $\text{N}_{2}$ | 28.90 | $-1.571\times10^{-3}$ | $8.081\times10^{-6}$ | $-2.873\times10^{-9}$ |
| $\text{O}_{2}$ | 25.48 | $1.520\times10^{-2}$ | $-7.156\times10^{-6}$ | $1.312\times10^{-9}$ |
| $\text{SO}_{2}$ | 25.78 | $5.795\times10^{-2}$ | $-3.812\times10^{-5}$ | $8.612\times10^{-9}$ |
| $\text{Ar}$ | 20.786 | 0 | 0 | 0 |

Tabela 1: Coeficientes polinomiais da capacidade calorífica molar $C_{p}$ \[$\text{J}/(\text{mol}\cdot\text{K})$\].



##### Modelo da seção de radiação

A seção de radiação é a principal zona de transferência de calor, em que o fluido de processo absorve calor predominantemente por radiação térmica dos gases de combustão quentes e das paredes refratárias. O modelo usa o método de Lobo–Evans (Lobo e Evans, 1939).

###### Comprimento médio do feixe

O comprimento médio do feixe $L_{b}$ para o volume de gás de combustão é calculado como:



\[
L_{b}=0.9\times\frac{3.6\,V_{\text{chamber}}}{A_{\text{chamber}}}
\]


onde $V_{\text{chamber}}$ é o volume da câmara \[ $\text{m}^{3}$ \] e $A_{\text{chamber}}$ é a área total da superfície interna \[ $\text{m}^{2}$ \]. O fator $0.9$ é a correção do limite opticamente fino para o comprimento médio real do feixe.

###### Emissividade do gás (método de Hottel)

A emissividade total dos gases de combustão $\varepsilon_{g}$ é calculada como a soma das contribuições de $\text{CO}_{2}$ e de $\text{H}_{2}\text{O}$ , com uma correção de sobreposição $\Delta\varepsilon$ :



\[
\varepsilon_{g}=\varepsilon_{\text{CO}_{2}}+\varepsilon_{\text{H}_{2}\text{O}}-\Delta\varepsilon
\]


As emissividades individuais $\varepsilon_{\text{CO}_{2}}$ e $\varepsilon_{\text{H}_{2}\text{O}}$ são funções do produto entre a pressão parcial e o comprimento do caminho $pL$ \[ $\text{atm}\cdot\text{m}$ \] e da temperatura do gás, avaliadas com correlações de Hottel simplificadas. A correção de sobreposição $\Delta\varepsilon$ considera a interferência entre as bandas espectrais de $\text{CO}_{2}$ e de $\text{H}_{2}\text{O}$ :



\[
\Delta\varepsilon=0.02\;\frac{p_{\text{H}_{2}\text{O}}L}{(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L}\;\left(1-\frac{p_{\text{H}_{2}\text{O}}L}{(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L}\right)\;(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L
\]


onde $p_{\text{CO}_{2}}$ e $p_{\text{H}_{2}\text{O}}$ são as pressões parciais de $\text{CO}_{2}$ e de $\text{H}_{2}\text{O}$ nos gases de combustão \[atm\] e $L$ é o comprimento médio do feixe $L_{b}$ \[m\].

###### Fator de troca

O fator de troca total $\mathcal{F}$ considera o arranjo geométrico dos tubos e das paredes refratárias com a formulação de Lobo–Evans:



\[
\mathcal{F}=\frac{1}{\dfrac{1}{\varepsilon_{g}}+\dfrac{A_{cp}}{A_{cp}+A_{r}}\left(\dfrac{1}{\varepsilon_{t}}-1\right)}
\]


onde $\varepsilon_{g}$ é a emissividade do gás, $\varepsilon_{t}$ é a emissividade da superfície dos tubos (tipicamente $0.9$ para aço oxidado), $A_{cp}$ é a área do plano frio (a área projetada do banco de tubos vista a partir da chama) \[ $\text{m}^{2}$ \] e $A_{r}$ é a área refratária exposta \[ $\text{m}^{2}$ \].

###### Fator de área do plano frio (alfa)

A fração do plano dos tubos que intercepta a radiação é caracterizada pelo fator alfa $\alpha$ , que depende do diâmetro externo dos tubos $D_{o}$ e do passo entre os centros dos tubos $S$ :



\[
\alpha=1-\left(1-\frac{D_{o}}{S}\right)\sqrt{1-\left(\frac{D_{o}}{S}\right)^{2}}-\frac{1}{\pi}\arcsin\left(\frac{D_{o}}{S}\right)
\]


A área efetiva do plano frio é então $A_{cp,\text{eff}}=\alpha\;A_{cp}$ , onde $A_{cp}=N_{t}\;D_{o}\;L_{t}$ é a área plana projetada total, $N_{t}$ é o número de tubos e $L_{t}$ é o comprimento efetivo dos tubos.

###### Transferência de calor por radiação

O calor absorvido na seção de radiação $Q_{\text{rad}}$ é composto por uma parcela radiativa dominante e por uma parcela convectiva menor:



\[
Q_{\text{rad}}=\mathcal{F}\;\sigma\;A_{cp,\text{eff}}\left(T_{g,\text{mean}}^{4}-T_{t}^{4}\right)+h_{c,\text{rad}}\;A_{t}\left(T_{g,\text{mean}}-T_{t}\right)
\]


onde $\sigma=5.67\times10^{-8}$ $\text{W}/(\text{m}^{2}\cdot\text{K}^{4})$ é a constante de Stefan–Boltzmann, $T_{g,\text{mean}}=(T_{\text{flame}}+T_{bw})/2$ é a temperatura média do gás na seção de radiação, $T_{t}$ é a temperatura média da superfície dos tubos \[K\], $A_{t}$ é a área total da superfície externa dos tubos $A_{t}=N_{t}\;\pi\;D_{o}\;L_{t}$ \[ $\text{m}^{2}$ \] e $h_{c,\text{rad}}\approx11.4$ $\text{W}/(\text{m}^{2}\cdot\text{K})$ é o coeficiente de convecção natural dentro da câmara de radiação.

###### Temperatura da parede de ponte (bridgewall)

A temperatura da parede de ponte $T_{bw}$ (temperatura do gás na saída da seção de radiação, na entrada da seção de convecção) é encontrada pela resolução iterativa do balanço de energia:



\[
Q_{\text{rad}}+\dot{n}_{fg}\;C_{p,fg}(T_{bw})\;\left(T_{bw}-T_{\text{ref}}\right)=Q_{\text{rel}}\left(1-f_{\text{wall}}\right)
\]


onde $\dot{n}_{fg}$ é a vazão molar total dos gases de combustão \[ $\text{mol}/\text{s}$ \], $C_{p,fg}(T_{bw})$ é a capacidade calorífica molar média da mistura de gases de combustão avaliada em $T_{bw}$ \[ $\text{J}/(\text{mol}\cdot\text{K})$ \], $T_{\text{ref}}=298.15\;\text{K}$ é a temperatura de referência, $Q_{\text{rel}}$ é o calor total liberado pela combustão \[W\] e $f_{\text{wall}}$ é a fração de calor perdida pelas paredes do forno (tipicamente $0.02$ ). A iteração é feita com o método de Newton–Raphson.

###### Temperatura de pele dos tubos

A temperatura média do metal dos tubos (temperatura de pele) $T_{\text{skin}}$ é fundamental para o projeto metalúrgico e é calculada com o modelo de resistências térmicas de dentro para fora:



\[
T_{\text{skin}}=T_{\text{process}}+\dot{q}_{\text{avg}}\left(\frac{D_{o}}{D_{i}\;h_{\text{int}}}+\frac{D_{o}}{2k_{w}}\ln\frac{D_{o}}{D_{i}}\right)
\]


onde $T_{\text{process}}$ é a temperatura do seio do fluido de processo \[K\], $\dot{q}_{\text{avg}}=Q_{\text{rad}}/A_{t}$ é o fluxo de calor médio \[ $\text{W}/\text{m}^{2}$ \], $D_{o}$ é o diâmetro externo dos tubos \[m\], $D_{i}$ é o diâmetro interno dos tubos \[m\], $h_{\text{int}}$ é o coeficiente de película interno do fluido de processo \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \] e $k_{w}$ é a condutividade térmica do material da parede dos tubos \[ $\text{W}/(\text{m}\cdot\text{K})$ \].

A temperatura de pele máxima $T_{\text{skin,max}}$ considera a variação circunferencial do fluxo de calor com um fator $f_{\text{circ}}\approx1.5$ para tubos em fileira única apoiados no refratário:



\[
T_{\text{skin,max}}=T_{\text{process}}+f_{\text{circ}}\;\dot{q}_{\text{avg}}\left(\frac{D_{o}}{D_{i}\;h_{\text{int}}}+\frac{D_{o}}{2k_{w}}\ln\frac{D_{o}}{D_{i}}\right)
\]


##### Modelo da seção de choque

A seção de choque consiste em uma ou duas fileiras de tubos lisos (sem aletas) localizadas entre as seções de radiação e de convecção. Esses tubos recebem tanto a radiação direta da câmara de radiação quanto a transferência de calor por convecção dos gases de combustão que passam por eles. A carga térmica total absorvida pela seção de choque $Q_{\text{shield}}$ é:



\[
Q_{\text{shield}}=f_{r}\;\varepsilon_{g}\;\sigma\;A_{\text{shield}}\left(T_{bw}^{4}-T_{t,s}^{4}\right)+h_{c,s}\;A_{\text{shield}}\left(T_{bw}-T_{t,s}\right)
\]


onde $f_{r}$ é a fração do calor radiante que chega à seção de choque (tipicamente $0.08$ - $0.12$ ), $A_{\text{shield}}$ é a área total da superfície dos tubos na seção de choque \[ $\text{m}^{2}$ \], $T_{t,s}$ é a temperatura da superfície dos tubos na seção de choque \[K\] e $h_{c,s}$ é o coeficiente de convecção dos gases de combustão que passam pelos tubos da seção de choque \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \].

A temperatura do gás que sai da seção de choque $T_{g,\text{out,shield}}$ é obtida do balanço de energia no lado do gás:



\[
T_{g,\text{out,shield}}=T_{bw}-\frac{Q_{\text{shield}}}{\dot{n}_{fg}\;C_{p,fg}(T_{bw})}
\]


##### Modelo da seção de convecção

A seção de convecção recupera calor adicional dos gases de combustão enquanto eles escoam através de um banco de tubos (muitas vezes aletados) antes de sair pela chaminé. O modelo usa a correlação de Zukauskas para escoamento cruzado sobre bancos de tubos.

###### Coeficiente de transferência de calor externo

O número de Nusselt $\text{Nu}$ para o escoamento cruzado sobre um banco de tubos é:



\[
\text{Nu}=C_{1}\;C_{2}\;\text{Re}^{m}\;\text{Pr}^{0.36}
\]


onde $\text{Re}=\rho_{g}\;V_{\max}\;D_{o}/\mu_{g}$ é o número de Reynolds baseado na velocidade máxima $V_{\max}$ na área mínima de escoamento, $\text{Pr}=\mu_{g}\;C_{p,g}/(k_{g}\;M_{fg})$ é o número de Prandtl dos gases de combustão, $\rho_{g}$ é a densidade do gás \[ $\text{kg}/\text{m}^{3}$ \], $\mu_{g}$ é a viscosidade dinâmica \[ $\text{Pa}\cdot\text{s}$ \], $k_{g}$ é a condutividade térmica \[ $\text{W}/(\text{m}\cdot\text{K})$ \], e as constantes $C_{1}$ e $m$ dependem da faixa de Reynolds e do arranjo dos tubos, como mostra a Tabela  [2](#tab:zukauskas) .



<a id="tab:zukauskas"></a>



<table>
<caption>Tabela 2: Constantes da correlação de Zukauskas para escoamento cruzado sobre bancos de tubos.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Faixa de Re</strong></th>
<th colspan="2" style="text-align: center;"><strong>Em linha</strong></th>
<th style="text-align: center;"></th>
<th colspan="2" style="text-align: center;"><strong>Alternado</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;"><span>2-3</span></td>
<td style="text-align: center;"><span class="math inline">\(C_{1}\)</span></td>
<td style="text-align: center;"><span class="math inline">\(m\)</span></td>
<td style="text-align: center;"></td>
<td style="text-align: center;"><span class="math inline">\(C_{1}\)</span></td>
<td style="text-align: center;"><span class="math inline">\(m\)</span></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\text{Re}&lt;500\)</span></td>
<td style="text-align: center;">0.9</td>
<td style="text-align: center;">0.4</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">1.04</td>
<td style="text-align: center;">0.4</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(500\leq\text{Re}&lt;10^{3}\)</span></td>
<td style="text-align: center;">0.52</td>
<td style="text-align: center;">0.5</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.71</td>
<td style="text-align: center;">0.5</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(10^{3}\leq\text{Re}&lt;2\times10^{5}\)</span></td>
<td style="text-align: center;">0.27</td>
<td style="text-align: center;">0.63</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.35</td>
<td style="text-align: center;">0.63</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\text{Re}\geq2\times10^{5}\)</span></td>
<td style="text-align: center;">0.033</td>
<td style="text-align: center;">0.8</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.031</td>
<td style="text-align: center;">0.8</td>
</tr>
</tbody>
</table>



O fator de correção de fileiras $C_{2}$ considera o número de fileiras de tubos $N_{r}$ :



\[
C_{2}\approx0.70+0.30\;\frac{N_{r}}{20}\quad\text{for }N_{r}<20;\quad C_{2}=1\quad\text{for }N_{r}\geq20
\]


O coeficiente de transferência de calor externo $h_{o}$ \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \] é então:



\[
h_{o}=\frac{\text{Nu}\;k_{g}}{D_{o}}
\]


onde $k_{g}$ é a condutividade térmica dos gases de combustão \[ $\text{W}/(\text{m}\cdot\text{K})$ \] e $D_{o}$ é o diâmetro externo dos tubos \[m\].

###### Eficiência das aletas

Para tubos aletados, a eficiência das aletas anulares $\eta_{f}$ é calculada com a solução de Harper-Brown:



\[
\eta_{f}=\frac{\tanh(m\,r_{1}\,\phi)}{m\,r_{1}\,\phi}
\]


onde o parâmetro $m$ e a correção geométrica $\phi$ são definidos como:



\[
\begin{align}
m & =\sqrt{\frac{2\,h_{o}}{k_{f}\,t_{f}}}\\
\phi & =\left(\frac{r_{2}}{r_{1}}-1\right)\left(1+0.35\ln\frac{r_{2}}{r_{1}}\right)
\end{align}
\]


sendo $r_{1}=D_{o}/2$ o raio externo do tubo \[m\], $r_{2}=r_{1}+H_{f}$ o raio da ponta da aleta \[m\], $H_{f}$ a altura da aleta \[m\], $k_{f}$ a condutividade térmica do material da aleta \[ $\text{W}/(\text{m}\cdot\text{K})$ \] e $t_{f}$ a espessura da aleta \[m\].

###### Coeficiente global de transferência de calor

O coeficiente global de transferência de calor $U$ \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \], baseado na área da superfície externa, é:



\[
U=\frac{1}{\dfrac{1}{h_{o}\,\eta_{f}}+R_{\text{foul}}+\dfrac{D_{o}}{2k_{w}}\ln\dfrac{D_{o}}{D_{i}}+\dfrac{D_{o}}{D_{i}\,h_{\text{int}}}}
\]


onde $h_{o}$ é o coeficiente de transferência de calor externo (lado do gás), $\eta_{f}$ é a eficiência das aletas (igual a $1.0$ para tubos lisos), $R_{\text{foul}}$ é a resistência de incrustação \[ $\text{m}^{2}\cdot\text{K}/\text{W}$ \] (tipicamente $0.0002$ para serviço com gases de combustão limpos), $k_{w}$ é a condutividade térmica da parede dos tubos \[ $\text{W}/(\text{m}\cdot\text{K})$ \], $D_{o}$ e $D_{i}$ são os diâmetros externo e interno dos tubos \[m\] e $h_{\text{int}}$ é o coeficiente de película interno (lado do processo) \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \].

###### Cálculo da carga térmica

O calor transferido na seção de convecção $Q_{\text{conv}}$ \[W\] é:



\[
Q_{\text{conv}}=U\;A_{\text{eff}}\;\Delta T_{\text{lm}}
\]


onde $A_{\text{eff}}$ é a área efetiva da superfície (ponderada pelas aletas) \[ $\text{m}^{2}$ \] e $\Delta T_{\text{lm}}$ é a média logarítmica das diferenças de temperatura para escoamento em contracorrente \[K\]:



\[
\Delta T_{\text{lm}}=\frac{\left(T_{g,\text{in}}-T_{p,\text{out}}\right)-\left(T_{g,\text{out}}-T_{p,\text{in}}\right)}{\ln\dfrac{T_{g,\text{in}}-T_{p,\text{out}}}{T_{g,\text{out}}-T_{p,\text{in}}}}
\]


Aqui, $T_{g,\text{in}}$ é a temperatura de entrada do gás no banco de convecção (igual a $T_{g,\text{out,shield}}$ , a saída da seção de choque) \[K\], $T_{g,\text{out}}$ é a temperatura de saída do gás \[K\], $T_{p,\text{in}}$ é a temperatura de entrada do fluido de processo na seção de convecção \[K\] e $T_{p,\text{out}}$ é a temperatura do fluido de processo que sai da seção de convecção e entra na seção de radiação \[K\].

##### Modelo de tiragem

###### Tiragem natural

A tiragem disponível $\Delta P_{\text{draft}}$ \[Pa\] da chaminé é gerada pela diferença de densidade entre o ar ambiente e os gases de combustão quentes:



\[
\Delta P_{\text{draft}}=g\;H_{\text{stack}}\left(\rho_{\text{amb}}-\rho_{fg}\right)
\]


onde $g=9.81$ $\text{m}/\text{s}^{2}$ é a aceleração da gravidade, $H_{\text{stack}}$ é a altura da chaminé \[m\], $\rho_{\text{amb}}$ é a densidade do ar ambiente \[ $\text{kg}/\text{m}^{3}$ \] e $\rho_{fg}$ é a densidade dos gases de combustão na temperatura da chaminé \[ $\text{kg}/\text{m}^{3}$ \], calculada pela lei dos gases ideais:



\[
\rho_{fg}=\frac{P\;M_{fg}}{R\;T_{\text{stack}}}
\]


onde $P$ é a pressão absoluta \[Pa\], $M_{fg}$ é a massa molar média dos gases de combustão \[ $\text{kg}/\text{mol}$ \], $R=8.314$ $\text{J}/(\text{mol}\cdot\text{K})$ é a constante universal dos gases e $T_{\text{stack}}$ é a temperatura dos gases de combustão na chaminé \[K\]. A lei dos gases ideais é adequada para os cálculos de densidade dos gases de combustão e do ar ambiente porque esses gases estão a uma pressão próxima da atmosférica e a uma temperatura elevada, condições em que o fator de compressibilidade $Z\approx1.000$ . A densidade do lado do processo, por outro lado, é obtida do pacote de propriedades (veja Queda de pressão no lado do processo, abaixo).

###### Quedas de pressão

A queda de pressão na seção de convecção $\Delta P_{\text{conv}}$ \[Pa\] é estimada com uma abordagem baseada no número de Euler:



\[
\Delta P_{\text{conv}}=\text{Eu}\;N_{r}\;\frac{\rho_{g}\;V_{\max}^{2}}{2}
\]


onde $\text{Eu}$ é o número de Euler (aproximadamente $1.0$ para arranjos alternados e $0.7$ para arranjos em linha), $N_{r}$ é o número de fileiras de tubos, $\rho_{g}$ é a densidade do gás na temperatura média da convecção \[ $\text{kg}/\text{m}^{3}$ \] e $V_{\max}$ é a velocidade máxima do gás na seção transversal mínima de escoamento \[ $\text{m}/\text{s}$ \].

A perda por atrito na chaminé $\Delta P_{\text{stack}}$ \[Pa\] é estimada pela equação de Darcy–Weisbach:



\[
\Delta P_{\text{stack}}=f\;\frac{H_{\text{stack}}}{D_{\text{stack}}}\;\frac{\rho_{fg}\;V_{\text{stack}}^{2}}{2}
\]


onde $f$ é o fator de atrito de Darcy (tipicamente $0.02$ ), $D_{\text{stack}}$ é o diâmetro interno da chaminé \[m\], $\rho_{fg}$ é a densidade dos gases de combustão nas condições da chaminé \[ $\text{kg}/\text{m}^{3}$ \] e $V_{\text{stack}}$ é a velocidade dos gases de combustão dentro da chaminé \[ $\text{m}/\text{s}$ \].

A tiragem líquida $\Delta P_{\text{net}}$ \[Pa\] é:



\[
\Delta P_{\text{net}}=\Delta P_{\text{draft}}-\Delta P_{\text{conv}}-\Delta P_{\text{rad}}-\Delta P_{\text{stack}}
\]


onde $\Delta P_{\text{rad}}$ é a queda de pressão na câmara de radiação (tipicamente pequena, em torno de $5\;\text{Pa}$ para uma fornalha aberta). Um valor positivo de $\Delta P_{\text{net}}$ indica que o sistema tem tiragem própria; um valor negativo significa que é necessária tiragem forçada ou induzida.

##### Eficiência térmica

A eficiência térmica global $\eta$ é:



\[
\eta=1-\frac{Q_{\text{stack}}}{Q_{\text{rel}}}-f_{\text{wall}}
\]


onde $Q_{\text{rel}}$ é o calor total liberado pela combustão \[W\], $f_{\text{wall}}$ é a fração de perda pelas paredes, e a perda pela chaminé $Q_{\text{stack}}$ \[W\] é:



\[
Q_{\text{stack}}=\dot{n}_{fg}\;C_{p,fg}(T_{\text{stack}})\;\left(T_{\text{stack}}-T_{\text{amb}}\right)
\]


onde $\dot{n}_{fg}$ é a vazão molar total dos gases de combustão \[ $\text{mol}/\text{s}$ \], $C_{p,fg}(T_{\text{stack}})$ é a capacidade calorífica molar média dos gases de combustão avaliada na temperatura da chaminé \[ $\text{J}/(\text{mol}\cdot\text{K})$ \], $T_{\text{stack}}$ é a temperatura de saída dos gases de combustão \[K\] e $T_{\text{amb}}$ é a temperatura ambiente \[K\]. As eficiências térmicas típicas de fornos de processo bem projetados variam de $80\%$ a $92\%$ , dependendo da temperatura da chaminé e do excesso de ar.

##### Emissões

###### $CO_{2}$ e $SO_{2}$

Essas emissões são calculadas diretamente a partir da estequiometria da combustão:



\[
\begin{align}
\dot{m}_{\text{CO}_{2}} & =\dot{n}_{\text{CO}_{2}}\;M_{\text{CO}_{2}}\\
\dot{m}_{\text{SO}_{2}} & =\dot{n}_{\text{SO}_{2}}\;M_{\text{SO}_{2}}
\end{align}
\]


onde $\dot{n}_{\text{CO}_{2}}$ e $\dot{n}_{\text{SO}_{2}}$ são as vazões molares do modelo de combustão \[ $\text{mol}/\text{s}$ \], $M_{\text{CO}_{2}}=0.04401$ $\text{kg}/\text{mol}$ é a massa molar do dióxido de carbono e $M_{\text{SO}_{2}}=0.06406$ $\text{kg}/\text{mol}$ é a massa molar do dióxido de enxofre.

###### $NO_{x}$

A formação de $\text{NO}_{x}$ é estimada com uma correlação empírica que considera a temperatura de pico da chama $T_{\text{flame}}$ e a concentração de oxigênio em excesso $y_{\text{O}_{2}}$ :



\[
C_{\text{NO}_{x}}\;\text{[mg/Nm}^{3}\text{]}=4.0\times10^{-8}\;\exp\left(0.01\;T_{\text{flame}}\right)\;\sqrt{y_{\text{O}_{2}}\times100}
\]


onde $T_{\text{flame}}$ é a temperatura adiabática de chama \[K\] e $y_{\text{O}_{2}}$ é a fração molar de $\text{O}_{2}$ em excesso nos gases de combustão. Essa é uma estimativa simplificada, adequada para queimadores convencionais a gás. Para o desempenho de queimadores de baixo $\text{NO}_{x}$ , o usuário deve consultar os dados do fabricante.

###### Queda de pressão no lado do processo

A queda de pressão nos tubos de processo $\Delta P_{\text{process}}$ \[Pa\] é calculada pela equação de Darcy–Weisbach, com correções para as curvas de retorno:



\[
\Delta P_{\text{process}}=f\;\frac{L_{\text{total}}+L_{\text{eq,bends}}}{D_{i}}\;\frac{\rho_{p}\;V_{p}^{2}}{2}
\]


onde $f$ é o fator de atrito de Darcy, $L_{\text{total}}=L_{\text{tube}}\times N_{\text{passes}}$ é o comprimento total dos tubos \[m\], $L_{\text{eq,bends}}=(N_{\text{passes}}-1)\times30\;D_{i}$ é o comprimento equivalente das curvas de retorno \[m\], $D_{i}$ é o diâmetro interno dos tubos \[m\], $\rho_{p}$ é a densidade do fluido de processo \[ $\text{kg}/\text{m}^{3}$ \] obtida do pacote de propriedades (densidade da fase global da corrente de entrada do processo), $V_{p}$ é a velocidade do fluido de processo nos tubos \[ $\text{m}/\text{s}$ \], $L_{\text{tube}}$ é o comprimento efetivo dos tubos por passe \[m\] e $N_{\text{passes}}$ é o número de passes do fluido de processo pelo forno. A velocidade do fluido de processo é calculada como:



\[
V_{p}=\frac{\dot{m}_{p}}{\rho_{p}\;A_{\text{flow}}}
\]


onde $\dot{m}_{p}$ é a vazão mássica total do processo \[ $\text{kg}/\text{s}$ \] e $A_{\text{flow}}=N_{\text{tubes/pass}}\;\pi\;D_{i}^{2}/4$ é a área total da seção transversal de escoamento por passe \[ $\text{m}^{2}$ \]. O uso da densidade do pacote de propriedades garante a estimativa correta da queda de pressão tanto para fluidos de processo líquidos quanto para fluidos em fase gasosa, incluindo serviços a alta pressão ou supercríticos, em que a lei dos gases ideais seria imprecisa.

##### Algoritmo de solução

O procedimento de cálculo global segue estas etapas:

1.  Leia as propriedades das correntes de entrada do processo e de combustível (temperatura, pressão, vazão, composição).

2.  Com base no modo de operação, estime a vazão de combustível ou a temperatura de saída.

3.  Calcule a estequiometria da combustão, o calor liberado $Q_{\text{rel}}$ e a temperatura adiabática de chama $T_{\text{flame}}$ .

4.  Suponha uma divisão inicial da carga térmica entre radiação e convecção ( $70/30$ ).

5.  Itere o modelo da seção de radiação para encontrar a temperatura da parede de ponte $T_{bw}$ .

6.  Calcule a carga térmica da seção de choque $Q_{\text{shield}}$ e a temperatura de saída do gás $T_{g,\text{out,shield}}$ .

7.  Calcule a carga térmica da seção de convecção $Q_{\text{conv}}$ , a temperatura de saída do gás $T_{g,\text{out}}$ e o coeficiente global $U$ .

8.  Atualize a divisão da carga térmica e a temperatura intermediária do processo; repita a partir da etapa 5 até a convergência (variação de temperatura $<0.5\;\text{K}$ entre as iterações).

9.  Calcule a tiragem $\Delta P_{\text{net}}$ , as emissões ( $\dot{m}_{\text{CO}_{2}}$ , $\dot{m}_{\text{SO}_{2}}$ , $C_{\text{NO}_{x}}$ ) e a eficiência térmica $\eta$ .

10. Atualize todas as correntes de saída.

A convergência é tipicamente atingida em $10$ – $30$ iterações externas, com um fator de sub-relaxação de $0.4$ para a estabilidade.

##### Parâmetros de entrada



<a id="tab:radiant_params"></a>



| **Parâmetro** | **Descrição** | **Unidade** |
|:---|:---|:--:|
| Length | Comprimento interno da câmara | m |
| Width | Largura interna da câmara | m |
| Height | Altura interna da câmara | m |
| TubeOuterDiameter | Diâmetro externo dos tubos ($D_{o}$) | m |
| TubeWallThickness | Espessura da parede dos tubos | m |
| TubeEffectiveLength | Comprimento aquecido dos tubos ($L_{t}$) | m |
| NumberOfTubes | Total de tubos na seção de radiação ($N_{t}$) | – |
| NumberOfPasses | Passes do fluido de processo ($N_{\text{passes}}$) | – |
| TubePitch | Espaçamento entre centros ($S$) | m |
| TubeToWallDistance | Distância do centro do tubo à parede refratária | m |
| TubeThermalConductivity | Condutividade do material dos tubos ($k_{w}$) | $\text{W}/(\text{m}\cdot\text{K})$ |
| TubeEmissivity | Emissividade da superfície oxidada dos tubos ($\varepsilon_{t}$) | – |
| RefractoryEmissivity | Emissividade da parede refratária | – |
| RefractoryThickness | Espessura do revestimento refratário | m |

Tabela 3: Parâmetros de geometria da seção de radiação.





<a id="tab:convection_params"></a>



| **Parâmetro** | **Descrição** | **Unidade** |
|:---|:---|:--:|
| TubeOuterDiameter | Diâmetro externo dos tubos ($D_{o}$) | m |
| TubeWallThickness | Espessura da parede dos tubos | m |
| TubeEffectiveLength | Comprimento dos tubos | m |
| NumberOfTubes | Total de tubos | – |
| NumberOfRows | Fileiras de tubos perpendiculares ao escoamento do gás ($N_{r}$) | – |
| NumberOfPasses | Passes do fluido de processo | – |
| TransversePitch | Passo perpendicular ao escoamento do gás ($S_{T}$) | m |
| LongitudinalPitch | Passo ao longo do escoamento do gás ($S_{L}$) | m |
| Arrangement | Em linha ou alternado | – |
| FinType | Liso, aleta sólida ou aleta serrilhada | – |
| FinHeight | Altura da aleta a partir da superfície do tubo ($H_{f}$) | m |
| FinThickness | Espessura da aleta ($t_{f}$) | m |
| FinDensity | Aletas por unidade de comprimento | $1/\text{m}$ |
| FinThermalConductivity | Condutividade do material da aleta ($k_{f}$) | $\text{W}/(\text{m}\cdot\text{K})$ |

Tabela 4: Parâmetros de geometria da seção de convecção.





<a id="tab:stack_params"></a>



| **Parâmetro** | **Descrição** | **Unidade** |
|:---|:---|:--:|
| StackHeight | Altura da chaminé ($H_{\text{stack}}$) | m |
| StackInnerDiameter | Diâmetro interno da chaminé ($D_{\text{stack}}$) | m |
| AmbientTemperature | Temperatura do ar ambiente ($T_{\text{amb}}$) | K |
| AmbientPressure | Pressão atmosférica ($P$) | Pa |
| ExcessAir | Fração de excesso de ar ($e_{a}$, por ex. $0.15=15\%$) | – |
| WallHeatLossFraction | Perda de calor como fração de $Q_{\text{rel}}$ ($f_{\text{wall}}$) | – |
| DraftType | Natural, forçada ou induzida | – |

Tabela 5: Parâmetros da chaminé e parâmetros gerais de operação.



##### Variáveis de saída

O modelo informa os seguintes resultados: carga térmica total absorvida $Q_{\text{total}}$ \[W\], eficiência térmica $\eta$ \[ $\%$ \], consumo de combustível \[ $\text{kg}/\text{s}$ \], temperatura da parede de ponte $T_{bw}$ \[K\], temperaturas de pele média e máxima dos tubos $T_{\text{skin}}$ e $T_{\text{skin,max}}$ \[K\], fluxos de calor médio e máximo $\dot{q}_{\text{avg}}$ e $\dot{q}_{\max}$ \[ $\text{W}/\text{m}^{2}$ \], temperatura de saída dos gases de combustão $T_{g,\text{out}}$ \[K\], tiragem disponível e líquida $\Delta P_{\text{draft}}$ e $\Delta P_{\text{net}}$ \[Pa\], velocidade do gás na chaminé $V_{\text{stack}}$ \[ $\text{m}/\text{s}$ \], taxa de emissão de $\text{CO}_{2}$ $\dot{m}_{\text{CO}_{2}}$ \[ $\text{kg}/\text{h}$ \], taxa de emissão de $\text{SO}_{2}$ $\dot{m}_{\text{SO}_{2}}$ \[ $\text{g}/\text{h}$ \], concentração de $\text{NO}_{x}$ $C_{\text{NO}_{x}}$ \[ $\text{mg}/\text{Nm}^{3}$ \] e o perfil completo de temperatura em todas as seções.

#### Adsorvedor de Zeólita

##### Visão geral

O **Adsorvedor de Zeólita** (*Zeolite Adsorber*) é uma operação unitária de adsorção em fase gasosa de uso geral, que modela a separação de misturas gasosas multicomponentes em adsorventes de zeólita (ou de outros materiais microporosos). O modelo tem dois modos de operação:

- **Modo de equilíbrio**: um cálculo shortcut em estado estacionário, baseado na capacidade de trabalho nas condições especificadas de adsorção e de dessorção.

- **Modo Ciclo PSA** (*PSA Cycle*): um ciclo de adsorção de Skarstrom simplificado, em quatro etapas, por variação de pressão (ou de temperatura), que fornece as vazões de rafinado e de dessorvido médias no ciclo.

Há três famílias de isotermas disponíveis: Langmuir de sítio único, Langmuir de dois sítios (DSL) e Freundlich. A competição multicomponente é tratada pelas regras de mistura de Langmuir estendida (competitiva) e de DSL.

##### Topologia das correntes

A operação unitária tem as seguintes portas de conexão:







| **Porta**     | **Sentido**       | **Descrição**                            |
|:--------------|:------------------|:-----------------------------------------|
| Feed Gas In   | Entrada (matéria) | Corrente de alimentação de gás misturado |
| Raffinate Out | Saída (matéria)   | Produto menos adsorvido ou não adsorvido |
| Desorbate Out | Saída (matéria)   | Produto adsorvido (gás de regeneração)   |



##### Modelos de isoterma {#sec:isotherms}

Todos os cálculos de isoterma usam a pressão parcial $p_i = y_i P$ como variável independente, em que $y_i$ é a fração molar do componente $i$ e $P$ é a pressão total. As cargas são expressas em mol kg$^{-1}$ (mol de adsorbato por kg de adsorvente seco).

###### Dependência das constantes de afinidade com a temperatura

Para os modelos de Langmuir e DSL, a constante de afinidade segue uma relação de van’t Hoff:


<a id="eq:vantHoff"></a>

\[
b_i(T) = b_{0,i} \exp\!\left(\frac{\Delta H_i}{R T}\right)\tag{1}
\]


em que $b_{0,i}$ é o fator pré-exponencial (Pa$^{-1}$), $\Delta H_i > 0$ é o calor isostérico de adsorção (J mol$^{-1}$, convenção de sinal: positivo para adsorção exotérmica), $R = 8.314$ J mol$^{-1}$ K$^{-1}$ é a constante universal dos gases e $T$ é a temperatura absoluta (K). Essa convenção garante que $b_i$ aumente quando a temperatura diminui, o que é fisicamente correto para a fisissorção.

###### Langmuir de sítio único (SSL)

A isoterma de Langmuir de sítio único para componente puro é


<a id="eq:langmuir_pure"></a>

\[
q_i = \frac{q_{\mathrm{sat},i}\, b_i(T)\, p_i}
               {1 + b_i(T)\, p_i}\tag{2}
\]


em que $q_{\mathrm{sat},i}$ (mol kg$^{-1}$) é a capacidade de saturação.

Para uma mistura multicomponente, aplica-se a regra de mistura de **Langmuir estendida**:


<a id="eq:langmuir_multi"></a>

\[
q_i = \frac{q_{\mathrm{sat},i}\, b_i(T)\, p_i}
               {1 + \displaystyle\sum_{j=1}^{N} b_j(T)\, p_j}\tag{3}
\]


Essa expressão é termodinamicamente consistente (satisfaz Gibbs–Duhem) apenas quando todas as capacidades de saturação são iguais; ela é usada como uma aproximação prática quando os valores de $q_{\mathrm{sat}}$ são diferentes.

###### Langmuir de dois sítios (DSL)

As zeólitas costumam apresentar dois sítios de adsorção estruturalmente distintos (por exemplo, sítios de cátions e sítios de janela na zeólita 5A, ou sítios de gaiola e de janela na zeólita 13X). A isoterma DSL para componente puro é


<a id="eq:DSL_pure"></a>

\[
q_i = \frac{q_{\mathrm{sat}1,i}\, b_{1,i}(T)\, p_i}
               {1 + b_{1,i}(T)\, p_i}
        + \frac{q_{\mathrm{sat}2,i}\, b_{2,i}(T)\, p_i}
               {1 + b_{2,i}(T)\, p_i}\tag{4}
\]


Para uma mistura, cada tipo de sítio é tratado como independente, e a regra de mistura de Langmuir competitiva é aplicada sítio a sítio:


<a id="eq:DSL_multi"></a>

\[
q_i = \frac{q_{\mathrm{sat}1,i}\, b_{1,i}(T)\, p_i}
               {1 + \displaystyle\sum_j b_{1,j}(T)\, p_j}
        + \frac{q_{\mathrm{sat}2,i}\, b_{2,i}(T)\, p_i}
               {1 + \displaystyle\sum_j b_{2,j}(T)\, p_j}\tag{5}
\]


###### Freundlich

A isoterma de Freundlich é uma expressão empírica em lei de potência:


<a id="eq:freundlich"></a>

\[
q_i = K_i\, p_i^{1/n_i}\tag{6}
\]


em que $K_i$ (mol kg$^{-1}$ Pa$^{-1/n}$) é o pré-fator de Freundlich e $n_i > 0$ é o índice de heterogeneidade. Para $n_i > 1$, a isoterma é sublinear (côncava), o que é típico de superfícies heterogêneas. Como não existe uma extensão IAST rigorosa para a isoterma de Freundlich, usa-se uma aproximação aditiva (independente) para misturas; ela só é válida quando a competição entre os componentes é fraca.

###### Observação sobre a dependência com a temperatura

A implementação atual trata $K_i$ como independente da temperatura. Se o usuário precisar considerar os efeitos da temperatura, deve fornecer valores de $K_i$ medidos na temperatura de operação desejada.

##### Capacidade de trabalho {#sec:working_capacity}

A capacidade de *trabalho* (ou capacidade *delta*) é a diferença de carga de equilíbrio entre as condições de adsorção e de dessorção:


<a id="eq:working_capacity"></a>

\[
\Delta q_i = q_i(T_{\mathrm{ads}}, p_i^{\mathrm{ads}})
               - q_i(T_{\mathrm{des}}, p_i^{\mathrm{des}})\tag{7}
\]


em que as pressões parciais de dessorção são aproximadas como


<a id="eq:des_partial"></a>

\[
p_i^{\mathrm{des}} = y_i^{\mathrm{feed}}\, P_{\mathrm{des}}\tag{8}
\]


Isso supõe que as frações molares da alimentação permanecem inalteradas durante a regeneração, o que é uma aproximação mais exata para sistemas diluídos e para processos PSA em que a despressurização é rápida.

##### Modo de equilíbrio (shortcut) {#sec:equilibrium_mode}

No modo de equilíbrio, o modelo converte a capacidade de trabalho do ciclo em uma vazão molar equivalente em estado estacionário das espécies adsorvidas, usando o tempo de ciclo $t_{\mathrm{cyc}}$ (s) como base de tempo:


<a id="eq:ads_flow"></a>

\[
\dot{n}_{i}^{\mathrm{ads}} = \frac{\Delta q_i\, M_{\mathrm{ads}}}
                                       {t_{\mathrm{cyc}}}\tag{9}
\]


em que $M_{\mathrm{ads}}$ (kg) é a massa total de adsorvente.

A vazão de rafinado antes da correção da purga é


<a id="eq:raff_gross"></a>

\[
\dot{n}_{i}^{\mathrm{raff,0}} = \dot{n}_{i}^{\mathrm{feed}}
                                  - \dot{n}_{i}^{\mathrm{ads}}\tag{10}
\]


Uma fração $\phi_{\mathrm{purge}}$ do rafinado líquido é reciclada como gás de purga para auxiliar a regeneração. As vazões finais de rafinado e de dessorvido são


<a id="eq:raff_net"></a><a id="eq:des_flow"></a>

\[
\begin{align}
    \dot{n}_{i}^{\mathrm{raff}} &= \dot{n}_{i}^{\mathrm{raff,0}}
                                 \left(1 - \phi_{\mathrm{purge}}\right)
    \tag{11}\\[4pt]
    \dot{n}_{i}^{\mathrm{des}}  &= \dot{n}_{i}^{\mathrm{ads}}
                                 + \phi_{\mathrm{purge}}\,
                                   \dot{n}_{i}^{\mathrm{raff,0}}
    \tag{12}
\end{align}
\]


Aplica-se uma restrição física para que a vazão adsorvida não possa exceder a vazão de alimentação ($\dot{n}_{i}^{\mathrm{ads}} \le \dot{n}_{i}^{\mathrm{feed}}$).

##### Modo Ciclo PSA {#sec:psa_mode}

O modo Ciclo PSA (*PSA Cycle*) simula um **ciclo de Skarstrom** simplificado em quatro etapas , que opera em equilíbrio local (aproximação de frente abrupta). As quatro etapas e seus balanços de massa são descritos abaixo. Todas as quantidades em mols se referem a um único leito; as vazões médias no ciclo são obtidas dividindo por $t_{\mathrm{cyc}}$.

O tempo de ciclo é dividido da seguinte forma. Seja $f_{\mathrm{press}}$ a fração do ciclo destinada à pressurização; o tempo restante é dividido igualmente entre adsorção/alimentação e despressurização+purga:


\[
\begin{align*}
    t_{\mathrm{press}} &= f_{\mathrm{press}}\, t_{\mathrm{cyc}} \\
    t_{\mathrm{feed}}  &= \tfrac{1}{2}(1 - f_{\mathrm{press}})\, t_{\mathrm{cyc}} \\
    t_{\mathrm{blow}}  &= t_{\mathrm{purge}}
                        = \tfrac{1}{4}(1 - f_{\mathrm{press}})\, t_{\mathrm{cyc}}
\end{align*}
\]


###### Etapa 1 – Pressurização {#etapa-1-pressurização}

O leito é pressurizado de $P_{\mathrm{des}}$ até $P_{\mathrm{ads}}$ com gás de rafinado (da extremidade de produto). O total de mols consumidos é


<a id="eq:pressurisation"></a>

\[
\Delta n_{\mathrm{press}}
        = \underbrace{\frac{V_{\mathrm{void}}(P_{\mathrm{ads}}-P_{\mathrm{des}})}{Z\,R\,T_{\mathrm{ads}}}}_{\text{void filling}}
        + \underbrace{f_{\mathrm{press}} \sum_i \Delta q_i\, M_{\mathrm{ads}}}_{\text{adsorbent loading}}\tag{13}
\]


em que $Z$ é o fator de compressibilidade do gás nas condições de adsorção, obtido a partir da densidade molar do pacote de propriedades: $Z = P_{\mathrm{ads}} / (\rho_{\mathrm{mol}}\, R\, T_{\mathrm{ads}})$. em que $V_{\mathrm{void}} = V_{\mathrm{bed}}\,\varepsilon$ é o volume de vazios do leito (m$^3$) e $\varepsilon$ é a fração de vazios. O volume do leito é


<a id="eq:bed_volume"></a>

\[
V_{\mathrm{bed}} = \frac{M_{\mathrm{ads}}}{\rho_{\mathrm{bulk}}(1-\varepsilon)}\tag{14}
\]


Nenhum produto é retirado durante esta etapa.

###### Etapa 2 – Alimentação / adsorção {#etapa-2-alimentação-adsorção}

O gás de alimentação entra no leito a $P_{\mathrm{ads}}$. O componente pesado (mais adsorvido) se acumula no adsorvente, e o produto leve sai como rafinado. Mols adsorvidos por componente durante esta etapa:


<a id="eq:adsorption_step"></a>

\[
\Delta n_{i}^{\mathrm{feed}} = \frac{1-f_{\mathrm{press}}}{2}
                                   \Delta q_i\, M_{\mathrm{ads}}\tag{15}
\]


O rafinado por componente desta etapa é


<a id="eq:raff_step"></a>

\[
\Delta n_{i}^{\mathrm{raff}} = \max\!\left(0,\;
        \dot{n}_{i}^{\mathrm{feed}}\, t_{\mathrm{feed}}
        - \Delta n_{i}^{\mathrm{feed}}\right)\tag{16}
\]


###### Etapa 3 – Despressurização {#etapa-3-despressurização}

A pressão cai de $P_{\mathrm{ads}}$ para $P_{\mathrm{des}}$ em cocorrente. O gás liberado é composto pelo gás dos espaços vazios e pelo adsorbato dessorvido. Metade da capacidade de trabalho é atribuída a esta etapa:


<a id="eq:blowdown_void"></a><a id="eq:blowdown_des"></a>

\[
\begin{align}
    \Delta n_{\mathrm{void}}^{\mathrm{blow}}
        &= \frac{V_{\mathrm{void}}(P_{\mathrm{ads}}-P_{\mathrm{des}})}{Z\,R\,T_{\mathrm{des}}}
    \tag{17}\\[4pt]
    \Delta n_{i}^{\mathrm{des,blow}}
        &= \tfrac{1}{2}\,\Delta q_i\, M_{\mathrm{ads}}
    \tag{18}
\end{align}
\]


O efluente da despressurização é adicionado à corrente de dessorvido.

###### Etapa 4 – Purga {#etapa-4-purga}

Uma fração $\phi_{\mathrm{purge}}$ da vazão líquida de rafinado é enviada em contracorrente através do leito a $P_{\mathrm{des}}$ para remover o adsorbato residual. A outra metade da capacidade de trabalho é dessorvida durante esta etapa. O efluente da purga (gás de purga $+$ gás dessorvido) faz parte da corrente de dessorvido.

###### Balanço de massa médio no ciclo

As vazões molares médias no ciclo (mol s$^{-1}$) devolvidas às correntes do DWSIM são:


<a id="eq:des_avg"></a><a id="eq:raff_avg"></a>

\[
\begin{align}
    \dot{n}_{i}^{\mathrm{des}} &=
        \frac{\Delta n_{i}^{\mathrm{blow}} + \Delta n_{i}^{\mathrm{purge,out}}}
             {t_{\mathrm{cyc}}}
    \tag{19}\\[4pt]
    \dot{n}_{i}^{\mathrm{raff}} &=
        \max\!\left(0,\;\frac{\Delta n_{i}^{\mathrm{raff}}}{t_{\mathrm{cyc}}}
        - \frac{\Delta n_{\mathrm{press}}}{t_{\mathrm{cyc}}}\,y_i
        - \phi_{\mathrm{purge}}\,\dot{n}_{i}^{\mathrm{raff}}\right)
    \tag{20}
\end{align}
\]


em que a penalidade da pressurização é distribuída à corrente de rafinado em proporção às frações molares da alimentação.

##### Indicadores de desempenho da separação

O modelo informa os seguintes indicadores-chave de desempenho para o componente mais adsorvido (componente *chave*) $k$:



<a id="eq:recovery"></a><a id="eq:purity_des"></a><a id="eq:purity_raff"></a>

\[
\begin{align}
    \text{Recovery} &= \frac{\dot{n}_k^{\mathrm{des}}}
                            {\dot{n}_k^{\mathrm{feed}}}
    \tag{21}\\[6pt]
    \text{Purity (desorbate)} &= \frac{\dot{n}_k^{\mathrm{des}}}
                                      {\displaystyle\sum_i \dot{n}_i^{\mathrm{des}}}
    \tag{22}\\[6pt]
    \text{Purity (raffinate)} &= \frac{\dot{n}_k^{\mathrm{raff}}}
                                      {\displaystyle\sum_i \dot{n}_i^{\mathrm{raff}}}
    \tag{23}
\end{align}
\]


##### Queda de pressão (equação de Ergun) {#sec:pressure_drop}

Quando os parâmetros de geometria do leito (diâmetro do vaso, comprimento do leito, diâmetro da partícula, esfericidade da partícula) são especificados, o modelo calcula a queda de pressão no leito recheado usando a **equação de Ergun** :


<a id="eq:ergun"></a>

\[
\frac{\Delta P}{L}
    = \frac{150\,\mu\,u\,(1-\varepsilon)^2}
           {\varphi^2\,d_p^2\,\varepsilon^3}
    + \frac{1.75\,\rho\,u^2\,(1-\varepsilon)}
           {\varphi\,d_p\,\varepsilon^3}\tag{24}
\]


em que $L$ (m) é o comprimento do leito, $\mu$ (Pa s) é a viscosidade dinâmica do gás, $u$ (m s$^{-1}$) é a velocidade superficial do gás, $\varepsilon$ é a fração de vazios do leito, $\varphi$ é a esfericidade da partícula, $d_p$ (m) é o diâmetro médio da partícula e $\rho$ (kg m$^{-3}$) é a densidade do gás.

O primeiro termo representa as perdas viscosas (Blake–Kozeny) e o segundo termo representa as perdas inerciais (Burke–Plummer). A queda de pressão total é


<a id="eq:dp_total"></a>

\[
\Delta P = \frac{\Delta P}{L}\, L\tag{25}
\]


A velocidade superficial é calculada *por leito*, a partir da vazão total de alimentação dividida pelo número de leitos em paralelo $N_{\mathrm{beds}}$:


<a id="eq:superficial_vel"></a>

\[
u = \frac{Q_{\mathrm{vol}}}{A_{\mathrm{cross}}}
    \;,\qquad
    Q_{\mathrm{vol}} = \frac{\dot{m}_{\mathrm{total}}}
                            {\rho\, N_{\mathrm{beds}}}
    \;,\qquad
    A_{\mathrm{cross}} = \frac{\pi}{4}\,D^2\tag{26}
\]


em que $D$ (m) é o diâmetro do vaso, $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) é a vazão mássica total e $\rho$ (kg m$^{-3}$) é a densidade do gás obtida do pacote de propriedades (fase vapor).

A pressão de saída (do rafinado) é definida como $P_{\mathrm{raff}} = P_{\mathrm{ads}} - \Delta P$, com um valor mínimo de 1 kPa. Se algum parâmetro de geometria for zero ou não estiver definido, a queda de pressão é considerada zero e a pressão de saída é igual à pressão de entrada.

###### Parâmetros de geometria do leito







| **Parâmetro**             | **Símbolo** | **Unidade SI** | **Padrão** |
|:--------------------------|:------------|:---------------|:-----------|
| Diâmetro do vaso          | $D$       | m              | 1.0        |
| Comprimento do leito      | $L$       | m              | 3.0        |
| Diâmetro da partícula     | $d_p$     | m              | 0.002      |
| Esfericidade da partícula | $\varphi$ | –              | 1.0        |



##### Estimativa do calor de adsorção

Uma carga térmica aproximada associada à adsorção é calculada a partir dos calores isostéricos e das vazões adsorvidas médias no ciclo:


<a id="eq:heat_ads"></a>

\[
\dot{Q}_{\mathrm{ads}} = \sum_i \dot{n}_i^{\mathrm{ads}}\,\Delta H_i\tag{27}
\]


Essa estimativa não considera o calor sensível necessário para aquecer o leito durante a regeneração TSA. Para balanços de energia rigorosos, recomenda-se um modelo dinâmico detalhado.

Com variação de temperatura, o rafinado recebe esse calor: a sua entalpia é a entalpia da alimentação mais $\dot{Q}_{\mathrm{ads}}$, e o calor de regeneração vem de fora. Com variação de pressão, a adsorção e a dessorção ocorrem na mesma temperatura, de modo que, ao longo de um ciclo, a dessorção retira de volta o calor do leito, e o rafinado e o dessorvido saem ambos na temperatura de adsorção.

##### Parâmetros do modelo {#sec:parameters}

###### Parâmetros do leito







| **Parâmetro**       | **Símbolo**              | **Unidade SI** | **Padrão** |
|:--------------------|:-------------------------|:---------------|:-----------|
| Massa de adsorvente | $M_{\mathrm{ads}}$     | kg             | 1000       |
| Fração de vazios    | $\varepsilon$          | –              | 0.40       |
| Densidade aparente  | $\rho_{\mathrm{bulk}}$ | kg m$^{-3}$  | 700        |
| Número de leitos    | $N_{\mathrm{beds}}$    | –              | 2          |



###### Parâmetros do ciclo







| **Parâmetro** | **Símbolo** | **Unidade** | **Padrão** |
|:---|:---|:---|:---|
| Tempo de ciclo | $t_{\mathrm{cyc}}$ | s | 600 |
| Fração de purga | $\phi_{\mathrm{purge}}$ | – | 0.10 |
| Fração do tempo de pressurização | $f_{\mathrm{press}}$ | – | 0.10 |
| Pressão de adsorção | $P_{\mathrm{ads}}$ | Pa | (da corrente de alimentação) |
| Pressão de dessorção | $P_{\mathrm{des}}$ | Pa | 20 000 |
| Temperatura de adsorção | $T_{\mathrm{ads}}$ | K | (da corrente de alimentação) |
| Temperatura de dessorção | $T_{\mathrm{des}}$ | K | 423.15 |



###### Parâmetros da isoterma (por componente)







| **Parâmetro** | **Símbolo** | **Modelo aplicável** | **Unidade** |  |
|:---|:---|:---|:---|:---|
| Capacidade de saturação (sítio 1) | $q_{\mathrm{sat}1}$ | SSL, DSL | mol kg$^{-1}$ |  |
| Afinidade pré-exp. (sítio 1) | $b_{0,1}$ | SSL, DSL | Pa$^{-1}$ |  |
| Calor isostérico (sítio 1) | $\Delta H_1$ | SSL, DSL | J mol$^{-1}$ |  |
| Capacidade de saturação (sítio 2) | $q_{\mathrm{sat}2}$ | apenas DSL | mol kg$^{-1}$ |  |
| Afinidade pré-exp. (sítio 2) | $b_{0,2}$ | apenas DSL | Pa$^{-1}$ |  |
| Calor isostérico (sítio 2) | $\Delta H_2$ | apenas DSL | J mol$^{-1}$ |  |
| Pré-fator de Freundlich | $K$ | Freundlich | mol kg$^{-1}$ Pa$^{-1/n}$ |  |
| Expoente de Freundlich | $n$ | Freundlich | – |  |



##### Predefinições de zeólitas incluídas

Parâmetros indicativos de Langmuir e DSL para sistemas zeólita–gás comuns são fornecidos como predefinições de ponto de partida. Esses valores foram retirados da literatura publicada e devem ser substituídos por dados experimentais antes de qualquer cálculo de engenharia.







| **Predefinição** | **Tamanho de poro** | **Separação visada** |
|:---|:---|:---|
| Zeólita 3A | $\approx 3$ Å | Remoção de água (hidrocarbonetos insaturados) |
| Zeólita 4A | $\approx 4$ Å | Secagem geral, remoção de CO$_2$ |
| Zeólita 5A | $\approx 5$ Å | Separação O$_2$/N$_2$ do ar |
| Zeólita 13X | $\approx 10$ Å | Purificação de biogás (CO$_2$/CH$_4$) |



##### Hipóteses e limitações

1.  **Equilíbrio local**: o modelo supõe equilíbrio instantâneo entre a fase gasosa e a fase adsorvida (taxa de transferência de massa infinita). As colunas reais apresentam zonas de transferência de massa dispersivas; o resultado shortcut representa o melhor desempenho possível para um dado conjunto de dados de equilíbrio.

2.  **Média do ciclo em estado estacionário**: o modo Ciclo PSA (*PSA Cycle*) converte um processo cíclico em vazões equivalentes em estado estacionário. Os perfis instantâneos de concentração dentro de um ciclo não são resolvidos.

3.  **Gás real nos espaços vazios**: o inventário dos espaços vazios usa o fator de compressibilidade $Z$ obtido da densidade molar do pacote de propriedades nas condições de adsorção. O mesmo $Z$ é aplicado nas condições de dessorção como uma aproximação.

4.  **Composição de dessorção simplificada**: as pressões parciais de dessorção são aproximadas usando as frações molares da alimentação ([8](#eq:des_partial)). Na realidade, o dessorvido é enriquecido no componente pesado; um tratamento mais rigoroso exige resolver iterativamente o balanço de massa da coluna.

5.  **Operação isotérmica**: nos cálculos de PSA, a temperatura do leito é mantida constante. Os efeitos térmicos da adsorção e da dessorção não são realimentados no balanço de energia; eles são informados separadamente como $\dot{Q}_{\mathrm{ads}}$ ([27](#eq:heat_ads)).

6.  **Queda de pressão de Ergun**: a queda de pressão é estimada pela equação de Ergun ([24](#eq:ergun)) usando a densidade e a viscosidade do gás obtidas do pacote de propriedades. O cálculo supõe escoamento de gás uniforme, isotérmico e monofásico através de um leito recheado homogêneo.

##### Procedimento de solução numérica

1.  Obtenha as condições da corrente de alimentação: $T$, $P$, $\{y_i\}$, $\dot{n}_{\mathrm{total}}$.

2.  Sincronize a lista de dados de isoterma dos componentes com a lista de componentes da corrente de alimentação.

3.  Calcule as pressões parciais $p_i = y_i P_{\mathrm{ads}}$.

4.  Avalie as cargas de equilíbrio nas condições de adsorção $q_i^{\mathrm{ads}}$ usando a isoterma selecionada ([3](#eq:langmuir_multi), [5](#eq:DSL_multi) ou [6](#eq:freundlich)).

5.  Avalie as cargas de equilíbrio nas condições de dessorção $q_i^{\mathrm{des}}$.

6.  Calcule as capacidades de trabalho $\Delta q_i$ ([7](#eq:working_capacity)).

7.  Obtenha a densidade molar do gás $\rho_{\mathrm{mol}}$ a partir da densidade da fase vapor do pacote de propriedades e das vazões mássica e molar da alimentação. Obtenha $Z = P/({\rho_{\mathrm{mol}}\,R\,T})$ para os cálculos dos espaços vazios.

8.  *Modo de equilíbrio:* aplique [9](#eq:ads_flow)–[12](#eq:des_flow).\
    *Modo Ciclo PSA* (*PSA Cycle*): execute as quatro etapas de Skarstrom e calcule as vazões médias no ciclo ([13](#eq:pressurisation)–[20](#eq:raff_avg)).

9.  Calcule a queda de pressão no leito pela equação de Ergun ([24](#eq:ergun)) se os parâmetros de geometria estiverem especificados.

10. Defina as temperaturas, as pressões e as vazões molares das correntes de saída. A pressão do rafinado é reduzida em $\Delta P$.

11. Calcule os indicadores de desempenho da separação ([21](#eq:recovery)–[23](#eq:purity_raff)) e a estimativa do calor de adsorção ([27](#eq:heat_ads)).

Nenhum dos dois modos precisa de iteração; o cálculo é explícito, dados os parâmetros da isoterma e as condições de operação.

##### Fluxo de trabalho típico

1.  Adicione o bloco *Adsorvedor de Zeólita* (*Zeolite Adsorber*) ao fluxograma e conecte as correntes de matéria de alimentação, de rafinado e de dessorvido.

2.  Especifique o modo de operação (*Equilíbrio* (*Equilibrium*) ou *Ciclo PSA* (*PSA Cycle*)) e o modelo de isoterma na aba **Parâmetros** (*Parameters*).

3.  Selecione uma predefinição de zeólita ou informe parâmetros de isoterma personalizados na aba **Parâmetros da Isoterma** (*Isotherm Parameters*). Se houver uma corrente de alimentação conectada, a tabela de componentes é preenchida automaticamente.

4.  Defina a pressão de adsorção (obtida da corrente de alimentação) e as condições de dessorção ($P_{\mathrm{des}}$, $T_{\mathrm{des}}$).

5.  No modo PSA, ajuste o tempo de ciclo, a fração de purga e a fração do tempo de pressurização.

6.  Execute a simulação e consulte a aba **Resultados** (*Results*) para ver os resumos das correntes, as cargas por componente e os indicadores de desempenho da separação.

#### Adsorvedor de Mercúrio em Leito de Cobre

##### Visão geral

O **Adsorvedor de Mercúrio em Leito de Cobre** (*Copper Bed Mercury Adsorber*) modela um vaso de guarda de leito fixo usado para remover mercúrio elementar ($\ce{Hg^0}$) de correntes de processo de gás natural, LGN e GNL. A unidade representa um leito sorvente de passagem única, não regenerável, à base de sulfeto de cobre (CuS/Al$_2$O$_3$), cobre metálico sobre carvão ativado (Cu/C) ou carvão ativado impregnado com enxofre (SIAC).

O mercúrio ocorre no gás natural em concentrações-traço (tipicamente 0.001–10,000 μg/Nm$^3$) e precisa ser removido para proteger trocadores de calor de alumínio, leitos de catalisador e equipamentos a jusante, e também para atender às especificações de qualidade do produto . O principal mecanismo de remoção é a quimissorção irreversível:


<a id="eq:hg_cus"></a><a id="eq:hg_amal"></a>

\[
\begin{align}
    \ce{Hg^0 + CuS &-> HgS + Cu}      \tag{28}\\
    \ce{Hg^0 + Cu  &-> Cu\text{--}Hg} \quad \text{(amalgam)} \tag{29}
\end{align}
\]


Como a reação é essencialmente irreversível, a regeneração não é praticada; o leito é substituído quando a capacidade de mercúrio se esgota.

Há dois modos de cálculo disponíveis:

- **Modo Baseado na Capacidade** (*Capacity-Based*): um modelo de dimensionamento simplificado que usa a capacidade máxima de mercúrio $q_{\max}$ indicada pelo fornecedor para calcular a vida útil do leito para uma dada concentração de entrada e vazão de gás. Supõe-se remoção completa (concentração de saída igual à especificação de ruptura) até que a capacidade se esgote.

- **Modo Wheeler-Jonas**: um modelo de ruptura rigoroso, baseado na equação de Wheeler-Jonas , combinado com uma isoterma de adsorção de Langmuir ou de Freundlich. O modelo prevê a concentração de Hg na saída ao longo do tempo em função da idade do leito, das condições de entrada e da cinética de transferência de massa.

##### Topologia das correntes

A operação unitária tem as seguintes portas de conexão:







| **Porta**       | **Sentido**       | **Descrição**                       |
|:----------------|:------------------|:------------------------------------|
| Feed Gas In     | Entrada (matéria) | Gás bruto com traços de mercúrio    |
| Treated Gas Out | Saída (matéria)   | Gás tratado com teor de Hg reduzido |



A unidade não tem uma segunda saída, porque o sorvente é um consumível; o leito esgotado é retirado de serviço em vez de ser regenerado.

O mercúrio é identificado na corrente de alimentação pelo nome configurável do componente (padrão: `Mercury`). Se esse componente não estiver na lista de componentes, o usuário pode especificar diretamente a concentração de Hg na entrada em μg/Nm$^3$.

##### Concentrações de mercúrio e conversões de unidades {#sec:hg_units}

As concentrações de mercúrio no gás natural são normalmente informadas em *condições normais* (0 °C, 101 325 Pa), em μg/Nm$^3$. O modelo usa internamente as condições *reais* ($T$ e $P$ de operação) e faz a conversão para exibição.

###### Da fração molar para a concentração real

A concentração mássica de mercúrio nas condições de operação é


<a id="eq:c_act"></a>

\[
C_{\mathrm{act}} \; [\mu\text{g/m}^3]
    = y_{\mathrm{Hg}}\, \rho_{\mathrm{mol}}\, M_{\mathrm{Hg}} \times 10^6\tag{30}
\]


em que $y_{\mathrm{Hg}}$ é a fração molar de mercúrio, $\rho_{\mathrm{mol}}$ (mol m$^{-3}$) é a densidade molar do gás obtida do pacote de propriedades e $M_{\mathrm{Hg}} = 200.59$ g mol$^{-1}$. A densidade molar é calculada como $\rho_{\mathrm{mol}} = \dot{n}_{\mathrm{total}} / Q$, em que $Q$ é a vazão volumétrica real obtida a partir da vazão mássica e da densidade do pacote de propriedades.

###### Das condições reais para as condições normais



<a id="eq:c_norm"></a>

\[
C_{\mathrm{Nm}^3} \; [\mu\text{g/Nm}^3]
    = C_{\mathrm{act}} \cdot \frac{\rho_{\mathrm{mol}}^{\mathrm{NTP}}}
                                   {\rho_{\mathrm{mol}}}\tag{31}
\]


em que $\rho_{\mathrm{mol}}^{\mathrm{NTP}} = P_{\mathrm{NTP}}/(R\,T_{\mathrm{NTP}})
\approx 44.6$ mol m$^{-3}$ é a densidade molar do gás ideal nas condições normais ($T_{\mathrm{NTP}} = 273.15$ K, $P_{\mathrm{NTP}} = 101{,}325$ Pa). A conversão inversa é usada para levar as concentrações de entrada especificadas pelo usuário (dadas em condições normais) para as condições reais no balanço de massa.

##### Modelos de isoterma {#sec:hg_isotherms}

Os dois modelos de isoterma usam a pressão parcial de Hg $p_{\mathrm{Hg}} = y_{\mathrm{Hg}}\,P$ como variável independente. As cargas são expressas em mol kg$^{-1}$ e convertidas para mg Hg g$^{-1}$ para exibição por meio de


<a id="eq:loading_conv"></a>

\[
q \; [\text{mg Hg/g}] = q \; [\text{mol/kg}] \times M_{\mathrm{Hg}} \; [\text{g/mol}]\tag{32}
\]


###### Isoterma de Langmuir

O modelo de Langmuir de sítio único com constante de afinidade dependente da temperatura é


<a id="eq:langmuir_hg"></a>

\[
q = \frac{q_{\mathrm{sat}}\, b(T)\, p_{\mathrm{Hg}}}
             {1 + b(T)\, p_{\mathrm{Hg}}}\tag{33}
\]


em que $q_{\mathrm{sat}}$ (mol kg$^{-1}$) é a capacidade de saturação e a constante de afinidade dependente da temperatura segue uma relação de van’t Hoff:


<a id="eq:vanthoff_hg"></a>

\[
b(T) = b_0 \exp\!\left(\frac{\Delta H}{R T}\right)\tag{34}
\]


Aqui, $b_0$ (Pa$^{-1}$) é o fator pré-exponencial e $\Delta H > 0$ (J mol$^{-1}$) é o calor isostérico de quimissorção (convenção de sinal: positivo para processo exotérmico). Para a quimissorção em sulfeto de cobre, $\Delta H$ fica tipicamente na faixa de 50,000–80,000 J mol$^{-1}$, o que reflete uma ligação Hg–enxofre muito forte.

Nas concentrações-traço encontradas no gás natural ($p_{\mathrm{Hg}} \ll
1/b(T)$), a isoterma de Langmuir se aproxima do comportamento da lei de Henry:


<a id="eq:henry_limit"></a>

\[
q \approx q_{\mathrm{sat}}\, b(T)\, p_{\mathrm{Hg}}
    \qquad (b\,p_{\mathrm{Hg}} \ll 1)\tag{35}
\]


Por outro lado, em concentrações elevadas ou com sorventes de quimissorção forte ($b\,p_{\mathrm{Hg}} \gg 1$), a carga se aproxima de $q_{\mathrm{sat}}$, o que indica que o sorvente está operando na saturação ou perto dela.

###### Isoterma de Freundlich

O modelo empírico de Freundlich é


<a id="eq:freundlich_hg"></a>

\[
q = K_F\, p_{\mathrm{Hg}}^{1/n_F}\tag{36}
\]


em que $K_F$ (mol kg$^{-1}$ Pa$^{-1/n_F}$) é o pré-fator e $n_F > 0$ é o índice de heterogeneidade. Para a quimissorção em concentrações-traço, $n_F > 1$ dá uma isoterma favorável (côncava). A implementação atual trata $K_F$ e $n_F$ como independentes da temperatura; o usuário deve fornecer valores medidos na temperatura de operação de projeto.

##### Modo Baseado na Capacidade {#sec:capacity_mode}

Neste modo simplificado, o sorvente é caracterizado apenas pela sua *capacidade de trabalho máxima* $q_{\max}$ (mg Hg g$^{-1}$), que é normalmente obtida da folha de dados do fornecedor do sorvente ou de ensaios acelerados de laboratório.

A capacidade total de armazenamento de mercúrio do leito é


<a id="eq:total_cap"></a>

\[
\hat{N} = q_{\max} \; [\text{mg/g}] \times W_s \; [\text{kg}] \times 10^3
    \; [\text{g/kg}]  \quad [\text{mg Hg}]\tag{37}
\]


A vazão volumétrica real do gás nas condições de operação é


<a id="eq:vol_flow"></a>

\[
Q = \frac{\dot{m}_{\mathrm{total}}}{\rho}\tag{38}
\]


em que $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) é a vazão mássica total de alimentação e $\rho$ (kg m$^{-3}$) é a densidade do gás obtida do pacote de propriedades.

A vida útil do leito (tempo desde a partida até a ruptura) é


<a id="eq:lifetime_cap"></a>

\[
t_b = \frac{\hat{N} \; [\text{mg Hg}] \times 10^3 \; [\mu\text{g/mg}]}
               {C_{\mathrm{in}} \; [\mu\text{g/m}^3] \times Q \; [\text{m}^3/\text{s}]}
         = \frac{q_{\max}\, W_s \times 10^6}
               {C_{\mathrm{in}}\, Q}\tag{39}
\]


A concentração de saída é definida como igual à especificação de ruptura $C_b$ (o que corresponde a uma média entre o leito novo e a ruptura), que representa o limite de projeto de um leito de guarda em serviço.

##### Modelo de ruptura de Wheeler-Jonas {#sec:wheeler_jonas}

A equação de Wheeler-Jonas fornece uma estimativa em forma fechada do tempo de ruptura de um adsorvedor de leito fixo com cinética de transferência de massa de primeira ordem e uma isoterma favorável (côncava). Ela é amplamente usada no dimensionamento de sistemas sorventes em fase gasosa, incluindo leitos de guarda de mercúrio em serviço de gás natural .

###### Tempo de ruptura estequiométrico

O tempo de ruptura estequiométrico corresponde à frente de transferência de massa ideal (infinitamente abrupta) e é igual à razão entre a capacidade total do leito e a vazão mássica de Hg na alimentação:


<a id="eq:t_stoich"></a>

\[
t_s = \frac{q_e \; [\text{mg/g}] \times W_s \; [\text{kg}] \times 10^6}
               {C_{\mathrm{in}} \; [\mu\text{g/m}^3] \times Q \; [\text{m}^3/\text{s}]}\tag{40}
\]


em que $q_e$ é a carga de equilíbrio na concentração de entrada, obtida da Eq. [33](#eq:langmuir_hg) ou da Eq. [36](#eq:freundlich_hg) e convertida pela Eq. [32](#eq:loading_conv). O fator $10^6$ converte kg mg/g $\to$ μg de forma consistente com $C_{\mathrm{in}}$ expresso em μg/m$^3$.

###### Tempo de ruptura de Wheeler-Jonas

A zona de transferência de massa (MTZ) desloca a curva de ruptura em relação à frente estequiométrica. O tempo de ruptura corrigido de Wheeler-Jonas é


<a id="eq:wj_time"></a>

\[
t_b = t_s - \frac{1}{k_v} \ln\!\left(\frac{C_{\mathrm{in}}}{C_b} - 1\right)\tag{41}
\]


em que $k_v$ (s$^{-1}$) é o coeficiente volumétrico global de transferência de massa de primeira ordem e $C_b$ (μg/m$^3$) é a concentração de ruptura (especificação de saída nas condições reais).

O segundo termo da Eq. [41](#eq:wj_time) é a correção de transferência de massa $\delta t = k_v^{-1} \ln(C_{\mathrm{in}}/C_b - 1)$, que é negativa quando $C_b < C_{\mathrm{in}}/2$ (típico de especificações rigorosas), o que significa que os leitos reais rompem *antes* do que prevê o cálculo estequiométrico. As Equações [40](#eq:t_stoich) e [41](#eq:wj_time) são válidas desde que $C_b < C_{\mathrm{in}}$.

###### Perfil de concentração de ruptura

Em qualquer tempo de serviço decorrido $t$ (s), a concentração de saída é dada pela curva de ruptura logística (em forma de S)


<a id="eq:wj_profile"></a>

\[
C_{\mathrm{out}}(t) = \frac{C_{\mathrm{in}}}
                              {1 + \exp\!\left[k_v \left(t_b - t\right)\right]}\tag{42}
\]


Essa expressão reproduz o comportamento esperado: $C_{\mathrm{out}} \to 0$ para $t \ll t_b$ (leito novo) e $C_{\mathrm{out}} \to C_{\mathrm{in}}$ para $t \gg t_b$ (leito esgotado). A inclinação da curva em S é controlada por $k_v$; quando $k_v \to \infty$, o perfil se aproxima do limite de frente abrupta.

###### Fração de saturação do leito

A fração da capacidade do leito consumida na idade $t$ é aproximada como


<a id="eq:saturation"></a>

\[
f_{\mathrm{sat}} = \min\!\left(1,\; \frac{t}{t_b}\right)\tag{43}
\]


que é informada para fins de monitoramento e é usada para definir a propriedade de saída *Saturação do Leito* (*Bed Saturation*).

##### Balanço de massa do mercúrio {#sec:hg_balance}

A vazão molar de mercúrio removida é calculada a partir da diferença de concentração real e da vazão volumétrica de gás:


<a id="eq:hg_removed_mass"></a><a id="eq:hg_removed_mol"></a>

\[
\begin{align}
    \dot{m}_{\mathrm{Hg}}^{\mathrm{removed}} \; [\mu\text{g/s}]
        &= \left(C_{\mathrm{in}} - C_{\mathrm{out}}\right) \times Q
    \tag{44}\\[6pt]
    \dot{n}_{\mathrm{Hg}}^{\mathrm{removed}} \; [\text{mol/s}]
        &= \frac{\dot{m}_{\mathrm{Hg}}^{\mathrm{removed}}}{M_{\mathrm{Hg}} \times 10^6}
    \tag{45}
\end{align}
\]


em que o fator $10^6$ converte μg mol$^{-1}$ em g mol$^{-1}$. A vazão molar de mercúrio na saída é


<a id="eq:hg_out"></a>

\[
\dot{n}_{\mathrm{Hg}}^{\mathrm{out}} =
        \max\!\left(0,\; \dot{n}_{\mathrm{Hg}}^{\mathrm{feed}}
        - \dot{n}_{\mathrm{Hg}}^{\mathrm{removed}}\right)\tag{46}
\]


Todos os outros componentes atravessam o leito sem alteração.

###### Eficiência de remoção



<a id="eq:removal_eff"></a>

\[
\eta = \frac{C_{\mathrm{in}} - C_{\mathrm{out}}}{C_{\mathrm{in}}}\tag{47}
\]


##### Queda de pressão (equação de Ergun) {#sec:hg_pressure_drop}

Quando os parâmetros de geometria do leito (diâmetro do vaso, comprimento do leito, diâmetro da partícula, esfericidade da partícula) são especificados, a queda de pressão no leito recheado é calculada pela **equação de Ergun** :


<a id="eq:ergun_hg"></a>

\[
\frac{\Delta P}{L}
    = \frac{150\,\mu\,u\,(1-\varepsilon)^2}
           {\varphi^2\,d_p^2\,\varepsilon^3}
    + \frac{1.75\,\rho\,u^2\,(1-\varepsilon)}
           {\varphi\,d_p\,\varepsilon^3}\tag{48}
\]


em que $L$ (m) é o comprimento do leito, $\mu$ (Pa s) é a viscosidade dinâmica do gás, $u$ (m s$^{-1}$) é a velocidade superficial do gás, $\varepsilon$ é a fração de vazios do leito, $\varphi$ é a esfericidade da partícula, $d_p$ (m) é o diâmetro médio da partícula e $\rho$ (kg m$^{-3}$) é a densidade do gás.

O primeiro termo corresponde às perdas viscosas (Blake–Kozeny) e o segundo termo às perdas inerciais (Burke–Plummer). A queda de pressão total é $\Delta P = (\Delta P / L)\, L$.

A velocidade superficial é calculada a partir da vazão mássica e da densidade do gás obtida do pacote de propriedades:


<a id="eq:vel_density_hg"></a>

\[
u = \frac{Q}{A}
    \;,\qquad
    Q = \frac{\dot{m}_{\mathrm{total}}}{\rho}
    \;,\qquad
    A = \frac{\pi}{4}\,D^2\tag{49}
\]


em que $D$ (m) é o diâmetro do vaso, $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) é a vazão mássica total e $\rho$ (kg m$^{-3}$) é a densidade do gás obtida do pacote de propriedades (fase vapor).

A pressão de saída é definida como $P_{\mathrm{out}} = P_{\mathrm{in}} - \Delta P$, com um valor mínimo de 1 kPa. Se algum parâmetro de geometria for zero ou não estiver definido, a queda de pressão é considerada zero.

###### Parâmetros de geometria do leito







| **Parâmetro**             | **Símbolo** | **Unidade SI** | **Padrão** |
|:--------------------------|:------------|:---------------|:-----------|
| Diâmetro do vaso          | $D$       | m              | 1.0        |
| Comprimento do leito      | $L$       | m              | 3.0        |
| Diâmetro da partícula     | $d_p$     | m              | 0.002      |
| Esfericidade da partícula | $\varphi$ | –              | 1.0        |



##### Predefinições de sorventes {#sec:hg_presets}

Parâmetros representativos para três tipos comuns de sorvente são fornecidos como predefinições de ponto de partida. Os valores foram retirados da literatura publicada e de folhas de dados comerciais de leitos de guarda. **Esses parâmetros devem sempre ser substituídos por dados experimentais específicos do local antes de qualquer cálculo de engenharia.**







| **Predefinição** | **Mecanismo** | $q_{\max}$ \[mg/g\] | $k_v$ \[s$^{-1}$\] |
|:---|:---|:---|:---|
| CuS / Al$_2$O$_3$ | Hg + CuS $\to$ HgS + Cu | 100 | 0.002 |
| Cu / Carvão Ativado | Amálgama + sulfeto | 200 | 0.003 |
| Carvão Impregnado com Enxofre | Hg + S $\to$ HgS | 150 | 0.003 |



Os parâmetros da isoterma de Langmuir de cada predefinição correspondem a um comportamento próximo da saturação nas condições típicas do gás natural, o que reflete o mecanismo de quimissorção essencialmente irreversível: $\Delta H \approx 55\text{--}60$ kJ/mol, com valores de $b(T)$ muito grandes (o leito opera na região de platô da isoterma).

##### Parâmetros do modelo {#sec:hg_parameters}

###### Parâmetros do leito







| **Parâmetro**      | **Símbolo**     | **Unidade SI** | **Padrão** |
|:-------------------|:----------------|:---------------|:-----------|
| Massa de sorvente  | $W_s$         | kg             | 1000       |
| Densidade aparente | $\rho_b$      | kg m$^{-3}$  | 700        |
| Fração de vazios   | $\varepsilon$ | –              | 0.40       |



###### Parâmetros do modo Baseado na Capacidade







| **Parâmetro**         | **Símbolo**  | **Unidade** | **Padrão** |
|:----------------------|:-------------|:------------|:-----------|
| Capacidade máx. de Hg | $q_{\max}$ | mg Hg/g     | 100        |



###### Parâmetros da isoterma (modo Wheeler-Jonas)







| **Parâmetro** | **Símbolo** | **Modelo** | **Unidade** | **Padrão** |
|:---|:---|:---|:---|:---|
| Capacidade de saturação | $q_{\mathrm{sat}}$ | Langmuir | mol kg$^{-1}$ | 0.5 |
| Constante de afinidade pré-exp.  | $b_0$ | Langmuir | Pa$^{-1}$ | $2\times 10^{-6}$ |
| Calor isostérico | $\Delta H$ | Langmuir | J mol$^{-1}$ | 60,000 |
| Pré-fator de Freundlich | $K_F$ | Freundlich | mol kg$^{-1}$ Pa$^{-1/n_F}$ | 10 |
| Expoente de Freundlich | $n_F$ | Freundlich | – | 3 |



###### Parâmetros de Wheeler-Jonas e de operação







| **Parâmetro** | **Símbolo** | **Unidade** | **Padrão** |
|:---|:---|:---|:---|
| Coeficiente de transferência de massa | $k_v$ | s$^{-1}$ | 0.002 |
| Idade do leito | $t$ | h | 0 |
| Especificação de ruptura | $C_b$ | μg/Nm$^3$ | 1.0 |
| Concentração de Hg na entrada$^\dagger$ | $C_{\mathrm{in}}$ | μg/Nm$^3$ | 100 |
| Temperatura de operação | $T$ | K | (da corrente de alimentação) |



$^\dagger$Usada apenas quando o componente mercúrio não está na corrente de alimentação; caso contrário, a concentração é obtida da fração molar pela Eq. [30](#eq:c_act).

##### Hipóteses e limitações

1.  **Quimissorção irreversível**: o sorvente é modelado como não regenerável. O modo baseado na capacidade supõe que o sorvente é totalmente eficaz (100 % de remoção) até a ruptura; a cinética de desativação e as reações concorrentes não são modeladas.

2.  **Apenas mercúrio elementar**: apenas o Hg$^0$ elementar é considerado. Os compostos organomercuriais (por exemplo, dimetilmercúrio) e as espécies iônicas (Hg$^{2+}$) têm comportamento de adsorção diferente e exigem tratamento separado.

3.  **Equilíbrio local no modo Wheeler-Jonas**: o modelo supõe que a dispersão axial e a resistência do filme externo estão agrupadas no parâmetro único $k_v$. Uma análise rigorosa da transferência de massa (por exemplo, modelos de força motriz linear ou de difusão nos poros) está fora do escopo desta operação unitária.

4.  **Queda de pressão de Ergun**: a queda de pressão é estimada pela equação de Ergun ([48](#eq:ergun_hg)) usando a densidade e a viscosidade do gás obtidas do pacote de propriedades. O cálculo supõe escoamento de gás uniforme, isotérmico e monofásico através de um leito recheado homogêneo.

5.  **Operação isotérmica**: a temperatura do gás na saída é definida como igual à de entrada. O calor liberado pela quimissorção ($\Delta H \approx 50\text{--}80$ kJ/mol) não é realimentado no balanço de energia; ele é informado implicitamente pela vazão molar removida e pelo parâmetro de calor isostérico.

6.  **Propriedades de gás real**: todas as vazões volumétricas, as densidades do gás e as conversões de concentração de mercúrio usam a densidade molar do gás obtida do pacote de propriedades, que considera os efeitos de compressibilidade do gás real. As grandezas em condições normais (Nm$^3$) usam a densidade molar do gás ideal nas condições normais (NTP), conforme a definição padrão.

7.  **Sem adsorção competitiva**: os parâmetros da isoterma descrevem apenas a interação Hg–sorvente. A adsorção competitiva de H$_2$S, COS ou hidrocarbonetos pesados (que pode reduzir a capacidade efetiva de Hg) não é modelada.

8.  **Perfil de concentração uniforme**: a equação de Wheeler-Jonas supõe uma carga inicial de Hg uniforme na direção axial. Ela não resolve o perfil espacial de concentração dentro do leito.

##### Procedimento de solução numérica

1.  Obtenha as condições da corrente de alimentação: $T$, $P$, $\{y_i\}$, $\dot{n}_{\mathrm{total}}$.

2.  Determine a concentração de Hg na entrada $C_{\mathrm{in,act}}$ (μg/m$^3$) a partir da fração molar da corrente (Eq. [30](#eq:c_act)) ou do valor especificado pelo usuário, convertido pela inversa da Eq. [31](#eq:c_norm).

3.  Calcule a vazão volumétrica real $Q$ a partir da vazão mássica e da densidade do pacote de propriedades (Eq. [38](#eq:vol_flow)) e obtenha a densidade molar do gás $\rho_{\mathrm{mol}} = \dot{n}_{\mathrm{total}} / Q$.

4.  Converta a especificação de ruptura $C_b$ de μg/Nm$^3$ para as condições reais usando a Eq. [31](#eq:c_norm).

5.  *Modo Baseado na Capacidade* (*Capacity-Based*):

    1.  Calcule a capacidade total do leito $\hat{N}$ (Eq. [37](#eq:total_cap)).

    2.  Calcule a vida útil do leito $t_b$ (Eq. [39](#eq:lifetime_cap)).

    3.  Defina $C_{\mathrm{out}} = C_b$ (hipótese de projeto).

6.  *Modo Wheeler-Jonas:*

    1.  Calcule $p_{\mathrm{Hg}} = y_{\mathrm{Hg}} P$ e avalie a carga de equilíbrio $q_e$ pela isoterma selecionada (Eqs. [33](#eq:langmuir_hg) ou [36](#eq:freundlich_hg)).

    2.  Converta $q_e$ para mg/g (Eq. [32](#eq:loading_conv)).

    3.  Calcule o tempo de ruptura estequiométrico $t_s$ (Eq. [40](#eq:t_stoich)) e o tempo de ruptura de Wheeler-Jonas $t_b$ (Eq. [41](#eq:wj_time)).

    4.  Calcule a concentração de saída na idade do leito especificada (Eq. [42](#eq:wj_profile)).

    5.  Calcule a fração de saturação do leito (Eq. [43](#eq:saturation)).

7.  Calcule a eficiência de remoção de Hg $\eta$ (Eq. [47](#eq:removal_eff)) e a vazão molar removida (Eqs. [44](#eq:hg_removed_mass) e [45](#eq:hg_removed_mol)).

8.  Calcule a queda de pressão no leito pela equação de Ergun ([48](#eq:ergun_hg)) se os parâmetros de geometria estiverem especificados.

9.  Defina a corrente de saída: todos os componentes diferentes de Hg passam sem alteração; a vazão molar de mercúrio é igual a $\dot{n}_{\mathrm{Hg}}^{\mathrm{out}}$ (Eq. [46](#eq:hg_out)); $T$ é igual ao valor de entrada; $P_{\mathrm{out}} = P_{\mathrm{in}} - \Delta P$.

O cálculo é explícito (não precisa de iteração) nos dois modos.

##### Fluxo de trabalho típico

1.  Adicione o bloco *Adsorvedor de Hg em Leito de Cobre* (*Copper Bed Hg Adsorber*) ao fluxograma e conecte as correntes de matéria de alimentação e de gás tratado.

2.  Na aba **Parâmetros** (*Parameters*), selecione o modo de operação (*CapacityBased* ou *WheelerJonas*).

3.  Escolha uma predefinição de sorvente ou informe parâmetros personalizados. Se a corrente de gás contiver um componente mercúrio, verifique se o campo **Nome do Componente de Hg** (*Hg Compound Name*) corresponde ao nome do componente no DWSIM e defina **Hg Concentration Source** como *From Stream*. Caso contrário, selecione *Specified* e informe a concentração de entrada em μg/Nm$^3$.

4.  Informe a geometria do leito (massa, densidade aparente, fração de vazios) e a especificação de ruptura $C_b$.

5.  No modo *WheelerJonas*, informe os parâmetros da isoterma (use uma predefinição como ponto de partida) e o coeficiente de transferência de massa $k_v$. Para obter a concentração de saída em uma dada idade do leito, preencha o campo **Bed Age** com as horas de serviço decorridas.

6.  Execute a simulação e consulte a aba **Resultados** (*Results*) para ver as concentrações de Hg na entrada e na saída, a eficiência de remoção, a capacidade de equilíbrio, a capacidade total do leito e a vida útil do leito.

7.  Em estudos de projeto, use a ferramenta *Sensibilidade* (*Sensitivity*) ou *Optimizer* do DWSIM para avaliar como a vida útil do leito varia com a massa de sorvente, a concentração de entrada ou a especificação de ruptura.

##### Exemplo resolvido

Uma corrente de gás natural a 50 bar e 40 °C, com concentração de mercúrio na entrada de 100 μg/Nm$^3$, escoa a 500 Nm$^3$/h através de um leito de guarda de CuS carregado com 500 kg de sorvente ($q_{\max} = 100$ mg/g).

A vazão volumétrica real (supondo $Z \approx 0.9$ obtido do pacote de propriedades a 50 bar e 313 K) é


\[
Q = \frac{500\,\text{Nm}^3/\text{h} \times \tfrac{1}{3600}\,\text{h/s}
              \times 313.15\,\text{K}}
             {273.15\,\text{K}} \times \frac{101\,325\,\text{Pa}}{50 \times 10^5\,\text{Pa}}
             \times Z
      \approx 2.91 \times 10^{-3}\,\text{m}^3/\text{s}
\]


(Na prática, o modelo obtém $Q$ diretamente da vazão mássica da corrente e da densidade do pacote de propriedades; o cálculo acima é apenas ilustrativo.)

A concentração real na entrada usa a densidade molar do pacote de propriedades $\rho_{\mathrm{mol}} = P/(ZRT) \approx 2186$ mol/m$^3$:


\[
C_{\mathrm{in,act}} = 100 \times \frac{\rho_{\mathrm{mol}}}{\rho_{\mathrm{mol}}^{\mathrm{NTP}}}
      \approx 100 \times \frac{2186}{44.6}
      \approx 4899\,\mu\text{g/m}^3
\]


Pela Eq. [39](#eq:lifetime_cap), a vida útil do leito no modo Baseado na Capacidade é


\[
t_b = \frac{100 \times 500 \times 10^6}{4899 \times 2.91 \times 10^{-3}}
        \approx 3.51 \times 10^9\,\text{s}
        \approx 40{,}600\,\text{days}
\]


Essa vida útil irrealisticamente longa mostra que, para essa vazão baixa, o gargalo não é a capacidade volumétrica, mas a massa de mercúrio acumulada. Se a massa do leito for reduzida para 10 kg, o resultado é mais típico, de $\approx 828$ dias.

#### Rede de tubulações

##### Visão geral

A operação unitária **Rede de Tubulações** (*Pipe Network*) faz uma simulação rigorosa em estado estacionário do escoamento de fluidos, da distribuição de pressão e da transferência de calor em sistemas de tubulação com conexões arbitrárias. O modelo resolve simultaneamente os balanços de massa, de quantidade de movimento e de energia de todos os segmentos e nós de junção da rede, e admite escoamentos monofásicos e bifásicos (gás–líquido) com integração completa das propriedades termodinâmicas.

A rede é construída colocando e conectando um conjunto de *objetos de rede* (tubos, nós, bombas, compressores, válvulas, separadores, fontes e sumidouros) em uma área de desenho gráfica. Um solver de equações não lineares determina então as vazões mássicas, as pressões e as temperaturas em toda a rede que satisfazem simultaneamente todos os balanços.

##### Objetos de rede {#sec:network_objects}







| **Objeto** | **Entradas / saídas** | **Função** |
|:---|:---|:---|
| Fonte (*Source*) | 0 entrada / 1 saída | Entrada com condição de contorno |
| Sink | 1 entrada / 0 saída | Saída com condição de contorno |
| Nó (*Node*) | $\le10$ entradas / $\le10$ saídas | Junção de divisão/mistura do escoamento |
| Tubo (*Pipe*) | 1 entrada / 1 saída | Segmento com queda de pressão e transferência de calor |
| Bomba | 1 entrada / 1 saída | Elevação da pressão de líquido |
| Compressor | 1 entrada / 1 saída | Elevação da pressão de gás |
| Válvula | 1 entrada / 1 saída | Elemento de estrangulamento ou de controle |
| Separador | 1 entrada / 2 saídas | Separador flash gás–líquido |
| Bridge | 1 entrada / 1 saída | Conexão de desvio sem mistura |



###### Fonte e sumidouro

As fontes e os sumidouros impõem condições de contorno à rede. Cada um pode ser especificado de forma independente em sete modos:







| **Modo de especificação**  | **Grandezas fixadas** |
|:---------------------------|:----------------------|
| Apenas pressão             | $P$                 |
| Apenas vazão mássica       | $\dot{m}$           |
| Apenas vazão molar         | $\dot{n}$           |
| Apenas vazão volumétrica   | $\dot{V}$           |
| Pressão & vazão mássica    | $P$, $\dot{m}$    |
| Pressão & vazão molar      | $P$, $\dot{n}$    |
| Pressão & vaz. volumétrica | $P$, $\dot{V}$    |
| Nenhuma (totalmente livre) | —                     |



Uma fonte alimentada por outra operação unitária do fluxograma, como um divisor ou um compressor, pode obter a sua vazão dessa corrente: com *Flow from the connected stream* marcada, os valores especificados de vazão mássica, molar e volumétrica são copiados da corrente de matéria associada antes de cada cálculo, e a rede calcula a pressão de que precisa na fonte. Quando essa opção é marcada, uma fonte especificada apenas por pressão (ou livre) passa a ser especificada por vazão mássica. Sem ela, uma fonte especificada por pressão calcula a sua própria vazão e a escreve sobre a vazão da unidade a montante, o que quebra o balanço de massa do fluxograma em torno dessa unidade.

###### Nó

Os nós de junção misturam ou dividem correntes. O modelo impõe, em cada nó, balanços globais de massa, de pressão e de energia (ver [Equações de balanço dos nós](#sec:node_balances)). Um modo opcional de *balanço térmico rigoroso* usa a entalpia completa da corrente, obtida do pacote de propriedades termodinâmicas, em vez de uma aproximação de mistura ideal.

###### Tubo

O segmento de tubulação calcula a queda de pressão e o perfil térmico de um único trecho de tubo, a partir da sua geometria, da sua orientação e da correlação de escoamento bifásico selecionada (ver [Queda de pressão (equação de Ergun)](#sec:pressure_drop)). Um flash de equilíbrio por segmento pode ser feito em intervalos configuráveis para atualizar as propriedades termodinâmicas da corrente ao longo do comprimento do tubo.

###### Bomba, compressor e válvula

Esses objetos encapsulam as operações unitárias básicas correspondentes do DWSIM no modo de cálculo $\Delta P$, o que permite inseri-las diretamente na rede sem conexões separadas no fluxograma.

Uma válvula é resolvida pelo seu coeficiente de vazão, e a forma como a abertura chega a esse coeficiente é assunto da própria válvula: com a relação entre abertura e $K_v$ habilitada, o coeficiente acompanha a abertura pela característica escolhida ali (linear, igual porcentagem, abertura rápida, uma tabela ou uma expressão), e é isso que permite que um controlador, ou o atuador de [Modo dinâmico](#sec:pn_dynamic), mova a válvula durante uma execução. Com a relação desabilitada, que é o padrão, vale o coeficiente informado na válvula, qualquer que seja a abertura. Um coeficiente igual a zero corresponde a um ramal fechado.

###### Separador

Faz uma separação por flash adiabático. A saída de vapor fornece a corrente da fase gasosa e a saída de líquido fornece a corrente da fase líquida para a rede a jusante.

###### Blocos adicionais (solver nodal)

Com o solver nodal de Newton ([Solver da rede](#sec:solver)), a paleta acrescenta blocos para distribuição de água e produção de petróleo: um **Water Pipe** (um tubo monofásico simplificado que usa a correlação de Hazen–Williams  ou de Darcy–Weisbach com carga estática, para redes de água), uma condição de contorno de carga fixa **Reservoir/Tank**, uma **Pressure Control Valve** (uma PRV redutora, que mantém a pressão a jusante, uma PSV sustentadora, que mantém a pressão a montante, ou uma válvula de controle de vazão FCV, que mantém a vazão volumétrica que passa por ela e abre totalmente quando a pressão a montante não consegue impor essa vazão), um bloco de poço **Inflow Performance (IPR)** e uma restrição de orifício **Choke** (ver [Poços produtores e análise nodal](#sec:pn_nodal)).

##### Equações de balanço dos nós {#sec:node_balances}

Para um nó $k$ com $n_{\mathrm{in}}$ entradas e $n_{\mathrm{out}}$ saídas, três resíduos adimensionais são formados e minimizados pelo solver da rede.

###### Balanço de massa



<a id="eq:mass_balance"></a>

\[
r_{m,k} = \frac{\displaystyle\sum_{i \in \mathrm{in}} \dot{m}_i
                  - \displaystyle\sum_{j \in \mathrm{out}} \dot{m}_j}
                   {\dot{m}_{\mathrm{total}}}\tag{50}
\]


###### Balanço de pressão

Todas as correntes que saem de um nó têm a mesma pressão do nó $P_k$. Supõe-se que as correntes que chegam ao nó atingem $P_k$ depois dos elementos de queda de pressão a montante. O resíduo é definido como



<a id="eq:pressure_balance"></a>

\[
r_{P,k} = \frac{1}{n_{\mathrm{in}}}
               \sum_{i \in \mathrm{in}} \left(\frac{P_i}{P_k}\right)^{\!2}
             - \frac{1}{n_{\mathrm{out}}}
               \sum_{j \in \mathrm{out}} \left(\frac{P_j}{P_k}\right)^{\!2}\tag{51}
\]


###### Balanço de energia



<a id="eq:energy_balance"></a>

\[
r_{E,k} = \frac{\displaystyle\sum_{i \in \mathrm{in}} \dot{m}_i h_i
                  - \displaystyle\sum_{j \in \mathrm{out}} \dot{m}_j h_j}
                   {\dot{H}_{\mathrm{total}}}\tag{52}
\]


em que $h_i$ é a entalpia específica da corrente $i$ e $\dot{H}_{\mathrm{total}}$ é uma escala de entalpia de referência para a normalização.

##### Modelos de queda de pressão em tubos {#sec:pressure_drop}

O usuário seleciona uma correlação de queda de pressão de forma independente para cada segmento de tubo. Há três correlações bifásicas disponíveis, além da equação monofásica de Darcy–Weisbach, que está na base delas.

###### Escoamento monofásico (Darcy–Weisbach)

Para um tubo de comprimento $L$, diâmetro interno $D$ e fator de atrito $f$ que transporta um fluido de densidade $\rho$ a uma velocidade média $u$:



<a id="eq:dw"></a>

\[
\Delta P = f \frac{L}{D} \frac{\rho u^2}{2} + \rho g L \sin\theta\tag{53}
\]


em que $\theta$ é o ângulo de inclinação do tubo em relação à horizontal e $g$ é a aceleração da gravidade. O fator de atrito de Fanning $f$ é avaliado pela equação implícita de **Colebrook–White** :



<a id="eq:colebrook"></a>

\[
\frac{1}{\sqrt{f}} = -2\log_{10}\!\left(
        \frac{\varepsilon}{3.7\,D} + \frac{2.51}{Re\sqrt{f}}
    \right)\tag{54}
\]


em que $\varepsilon$ é a rugosidade do tubo e $Re = \rho u D / \mu$ é o número de Reynolds. A Equação [54](#eq:colebrook) é resolvida iterativamente (ou pela aproximação explícita de Swamee–Jain, na inicialização).

###### Beggs e Brill (1973)

A correlação de Beggs–Brill é o método padrão para escoamento bifásico gás–líquido. Ela prevê a retenção de líquido in situ $H_L$ e um multiplicador de atrito bifásico $\phi_{tp}$ a partir do número de Froude da mistura $Fr_m$, da fração volumétrica de líquido na entrada $\lambda_L$ e dos números de velocidade $N_{vL}$, $N_{vG}$.

O gradiente de pressão total é decomposto como



<a id="eq:bb_gradient"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{total}} =
        \left.\frac{dP}{dz}\right|_{\mathrm{fric}}
      + \left.\frac{dP}{dz}\right|_{\mathrm{el}}
      + \left.\frac{dP}{dz}\right|_{\mathrm{acc}}\tag{55}
\]


O termo de atrito usa a densidade da mistura $\rho_m$ e o fator de atrito bifásico $f_{tp}$:


<a id="eq:bb_fric"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{fric}}
        = f_{tp}\,\frac{\rho_m u_m^2}{2D}\tag{56}
\]


O termo de elevação (hidrostático) usa a densidade média in situ:


<a id="eq:bb_el"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{el}}
        = \bar{\rho}\,g\sin\theta,
    \qquad
    \bar{\rho} = \rho_L H_L + \rho_G (1 - H_L)\tag{57}
\]


O mapa de padrões de escoamento identifica quatro regimes (segregado, intermitente, distribuído e de transição), e a correlação de retenção de líquido é aplicada a cada regime com um fator de correção de inclinação $\psi(\theta, H_L)$. O fator de atrito é corrigido por um multiplicador empírico $e^S$ que depende de $\lambda_L / H_L^2$:


<a id="eq:bb_ftwo"></a>

\[
f_{tp} = f_{ns}\,e^S\tag{58}
\]


em que $f_{ns}$ é o fator de atrito sem escorregamento avaliado no número de Reynolds da mistura.

###### Lockhart e Martinelli (1949)

A correlação de Lockhart–Martinelli relaciona o gradiente de pressão bifásico ao gradiente monofásico do líquido por meio do multiplicador bifásico $\phi_L^2$:



<a id="eq:lm_multiplier"></a>

\[
\left.\frac{dP}{dz}\right|_{tp}
        = \phi_L^2 \left.\frac{dP}{dz}\right|_{L}\tag{59}
\]


O multiplicador é correlacionado com o parâmetro de Martinelli $X$:


<a id="eq:martinelli_X"></a>

\[
X = \sqrt{\frac{(dP/dz)_L}{(dP/dz)_G}}\tag{60}
\]


A parametrização de Chisholm  é usada para $\phi_L^2$:


<a id="eq:chisholm"></a>

\[
\phi_L^2 = 1 + \frac{C}{X} + \frac{1}{X^2}\tag{61}
\]


em que a constante $C$ depende de cada fase estar em escoamento laminar ($C$ = 5 ou 10) ou turbulento ($C$ = 12 ou 20).

###### Petalas e Aziz (2000)

O modelo de Petalas–Aziz é uma abordagem mecanicista unificada que usa uma classificação abrangente de padrões de escoamento e relações de fechamento separadas para cada regime, incluindo os escoamentos estratificado, anular com névoa, em golfadas e de bolhas dispersas. Ele é recomendado para aplicações de alta pressão e alta GOR, em que as correlações empíricas podem ser menos confiáveis.

##### Modelo térmico {#sec:thermal}

O perfil de temperatura ao longo de cada segmento de tubo é determinado pelo balanço de energia em estado estacionário:



<a id="eq:energy_pipe"></a>

\[
\dot{m}\,\frac{dh}{dz} = q(z) - \dot{m}\,g\sin\theta\tag{62}
\]


em que $q(z) = U_o \pi D_o [T_{\mathrm{amb}}(z) - T(z)]$ é o fluxo de calor por unidade de comprimento, $U_o$ é o coeficiente global de troca térmica baseado no diâmetro externo $D_o$ e $T_{\mathrm{amb}}(z)$ é a temperatura ambiente.

Uma **correção de Joule-Thomson** opcional considera a variação isentálpica de temperatura que acompanha a queda de pressão em fluidos compressíveis. O coeficiente de Joule-Thomson é avaliado a partir da equação de estado por meio de



<a id="eq:jt"></a>

\[
\mu_{JT} = \left(\frac{\partial T}{\partial P}\right)_h
             = -\frac{1}{\dot{m}\,c_P}\left(\frac{\partial H}{\partial P}\right)_T\tag{63}
\]


Para escoamentos de emulsões óleo-água, uma **correção da viscosidade da emulsão** opcional (Yoshida et al.) ajusta a viscosidade da mistura para considerar o aumento de viscosidade causado pelas gotículas, que pode afetar significativamente a perda de carga por atrito em emulsões com óleo como fase contínua.

##### Solver da rede {#sec:solver}

###### Formulação do problema

A rede é formulada como um problema de otimização não linear. As variáveis de decisão $\mathbf{x}$ são as pressões e/ou vazões mássicas desconhecidas das fontes. Para garantir valores fisicamente significativos (estritamente positivos), as variáveis são transformadas por logaritmo:



<a id="eq:log_transform"></a>

\[
x_i = \ln\!\left(\frac{v_i}{s_i}\right),
    \qquad v_i = s_i\,e^{x_i}\tag{64}
\]


onde $v_i$ é a grandeza física (Pa ou kg s$^{-1}$) e $s_i$ é um fator de escala ($P_{\max}$ ou $\dot{m}_{\max}$).

A função objetivo a ser minimizada é a soma dos quadrados dos resíduos dos nós:



<a id="eq:objective"></a>

\[
F(\mathbf{x}) = \sum_k \left(r_{m,k}^2 + r_{P,k}^2 + r_{E,k}^2\right)\tag{65}
\]


Para cada avaliação de $F$, todos os blocos da rede são calculados sequencialmente (primeiro as fontes, depois as tubulações, bombas, compressores, válvulas e separadores) e os resíduos dos nós são montados a partir das condições das correntes resultantes.

###### Opções do solver

Dois métodos numéricos estão disponíveis:

- **Simplex** (padrão): método simplex de Nelder–Mead, sem derivadas . É robusto para redes de porte moderado e não requer informação de gradiente.

- **IPOPT**: otimização por pontos interiores  com gradientes numéricos calculados por diferenças finitas. Pode convergir mais rápido em redes grandes ou rígidas (stiff).

Os dois métodos acima formulam a rede como um problema de mínimos quadrados sobre as pressões e vazões de contorno e são mantidos por compatibilidade com versões anteriores; eles não representam redes em malha nem a inversão do escoamento e são mais lentos que o solver Newton nodal descrito a seguir.

###### Solver Newton Nodal (*Nodal Newton*, Todini–Pilati)

O padrão recomendado para novas redes é um método de Newton nodal esparso baseado no Algoritmo do Gradiente Global de Todini e Pilati . As incógnitas são as pressões nodais, obtidas pela resolução de um sistema linear reduzido, simétrico e positivo definido a cada iteração; as vazões dos ramos decorrem das pressões nodais. Como a vazão de cada ramo tem sinal, as redes em malha e a inversão do escoamento são tratadas automaticamente, qualquer que seja o sentido em que a tubulação foi desenhada, e o método converge em poucas iterações até uma continuidade com precisão de máquina.

###### Modelos de escoamento

O solver Newton nodal oferece dois modelos de escoamento. No modelo **incompressível** (monofásico), cada tubulação segue uma lei de perda de carga em forma fechada, Hazen–Williams  ou Darcy–Weisbach com o fator de atrito de Churchill , mais a carga estática; este é o modelo para redes de distribuição de água. No modelo **composicional** (multifásico), cada tubulação encapsula o segmento de tubulação bifásico completo ([Queda de pressão (equação de Ergun)](#sec:pressure_drop)) como uma caixa-preta, e um laço externo atualiza a pressão e a temperatura de cada ramo enquanto o passo de Newton interno resolve a hidráulica; este é o modelo para redes de coleta e de produção de petróleo.

###### Discretização espacial e extrapolação de Richardson

No modelo de escoamento composicional, cada tubulação é percorrida incremento a incremento, e esse percurso é de *primeira ordem* no tamanho do incremento: se o incremento for reduzido à metade, cerca de metade do erro restante desaparece. Para uma linha de líquido monofásico a questão é irrelevante, porque o gradiente de pressão é essencialmente constante ao longo da tubulação e qualquer discretização dá a mesma resposta. Para o escoamento multifásico isso não acontece: o holdup, a massa específica in situ e as velocidades das fases variam ao longo da tubulação, e em uma rede de coleta ou de produção a vazão calculada pode mudar alguns por cento entre a discretização com que a rede foi desenhada e uma malha fina o suficiente para ter convergido. Refinar a malha compensa isso mal, porque a convergência de primeira ordem faz com que oito vezes o trabalho rendam cerca de seis vezes menos erro.

Duas malhas e uma extrapolação rendem muito mais. Se $f(h)$ for o estado de saída calculado com o tamanho de incremento $h$, um erro de primeira ordem dá



<a id="eq:richardson"></a>

\[
f_{\mathrm{exact}} \;\approx\; 2\,f(h/2) - f(h),\tag{66}
\]


o que cancela o termo dominante. Quando a **extrapolação de Richardson** (*Richardson extrapolation*) está ativada, cada tubulação é avaliada na sua própria malha e em uma duas vezes mais fina, e a [66](#eq:richardson) é aplicada à pressão e à temperatura de saída. Isso custa três cálculos de tubulação onde havia um e, em troca, normalmente chega a uma resposta convergida com a discretização que a rede já possui.

A extrapolação só é aplicada onde faz sentido. Quando as duas malhas divergem em mais de um quarto da perda de carga, o par não está na faixa assintótica, não há um único termo dominante a cancelar, e a malha mais fina é entregue sem extrapolação; a mesma alternativa se aplica se o estado extrapolado for fisicamente impossível. Isso também define a expectativa honesta para o recurso: ele corrige uma discretização que já está próxima e não substitui uma que seja grossa demais para estar na faixa assintótica. Se a vazão de uma rede ainda muda substancialmente entre refinamentos sucessivos da malha, a rede precisa de mais incrementos, e não de extrapolação.

A opção vem desativada por padrão, porque triplica o custo de cada avaliação de tubulação e muda o resultado de uma rede existente.

###### Graus de liberdade

Antes de resolver, o modelo verifica se a rede está corretamente especificada. Para cada fonte, o número de grandezas fixadas (pressão, vazão mássica ou ambas) determina os graus de liberdade que ela acrescenta ao sistema. Se uma rede tiver fontes desconectadas ou condições de contorno insuficientes, ela não convergirá.

##### Modo dinâmico {#sec:pn_dynamic}

A Rede de Tubulações (*Pipe Network*) participa de uma simulação dinâmica (no domínio do tempo). Ela é uma participante *quase estacionária*: a cada passo de pressão-vazão da integração, a rede é resolvida novamente em estado estacionário com as condições de contorno daquele instante, usando o solver e o modelo de escoamento configurados para ela. A rede em si não tem inventário, então nada se acumula nela entre os passos, e a única memória que ela leva de um passo para o outro é a sua solução convergida.

###### Validade

O tratamento quase estacionário é válido sempre que a dinâmica de interesse for mais lenta que o tempo de trânsito da linha, o que cobre tudo o que é comandado pelo controle: malhas de nível e de pressão, movimentos de válvulas e chokes, fechamento de poços e demanda em rampa. Ele *não* é um modelo hidráulico transiente. O empacotamento da linha (line pack), as ondas de pressão e o golpe de aríete não são representados, e um caso cuja resposta dependa deles deve ser formulado de outra forma. Uma disposição natural é, portanto, aquela em que o inventário fica em outro ponto do fluxograma, em um vaso ou em um tanque, e a rede fornece a hidráulica: a linha se estabiliza em segundos enquanto o vaso leva dezenas de minutos, de modo que a rede é a parte algébrica do problema e o vaso guarda o estado.

###### Estrutura do passo

O integrador do DWSIM separa cada passo em uma parte de pressão-vazão e uma parte de equilíbrio, e pode executá-las com frequências diferentes. A rede só avança na parte de pressão-vazão, porque, sem inventário, não há nada que a parte de equilíbrio possa relaxar. Em um passo em que o equilíbrio não está programado, a rede ainda resolve a sua hidráulica, mas não faz o flash das suas correntes de contorno.

###### Partida a quente

Cada passo inicializa o solver com as pressões nodais, as vazões dos ramos, as temperaturas e as composições de mistura do passo anterior. É isso que torna a operação dinâmica viável em redes composicionais: um caso de campo que precisa de minutos a partir de uma partida a frio resolve um passo em segundos quando passa a acompanhar a sua própria solução.

###### Estado entre tentativas

Uma integração implícita ou com duplicação de passo resolve o mesmo intervalo mais de uma vez a partir do mesmo ponto inicial e restaura o estado de cada objeto entre as tentativas. A rede entrega a partida a quente, os alvos comandados dos atuadores, a fila de comandos ainda dentro do seu tempo morto e as posições atuais dos atuadores. Quando os quatro são restaurados, as tentativas repetidas partem da mesma estimativa e da mesma geometria; sem isso, a estimativa de erro estaria medindo a inicialização do solver, e não a integração.

Como a rede não tem inventário, ela não informa conteúdo ao integrador adaptativo e, portanto, não participa da estimativa de erro do tamanho do passo. O tamanho do passo é governado pelos objetos que acumulam.

###### Dinâmica dos atuadores

Quando um controlador escreve uma mudança em degrau em um bloco da rede, isso é uma descontinuidade: o solver recebe uma rede que saltou, a partida a quente deixa de descrevê-la, e o modelo do ramo pode ser levado a uma região em que não oferece um gradiente para seguir. Os elementos finais de controle reais também não mudam em degrau. Por isso, os blocos cuja grandeza manipulada normalmente é acionada por um controlador se movem em direção a um valor comandado por meio de um atraso de primeira ordem com tempo morto.







| **Bloco** | **Grandeza atuada** |
|:---|:---|
| Válvula | Abertura |
| Choke | Diâmetro do bean |
| Bomba (ESP) | Frequência de operação |
| Válvula de controle de pressão | Pressão de ajuste (set point de vazão no modo FCV) |
| Gas lift | Pressão do revestimento na superfície |



Um comando emitido no instante $t$ torna-se o alvo $x_{\mathrm{sp}}$ depois que o tempo morto $t_d$ passa, e a posição do atuador $x$ então avança ao longo de um passo de integração $\Delta t$ pela solução exata de $\tau\,\dot{x} = x_{\mathrm{sp}} - x$:



<a id="eq:pn_actuator"></a>

\[
x(t + \Delta t) = x(t)
        + \left[x_{\mathrm{sp}} - x(t)\right]
          \left(1 - e^{-\Delta t / \tau}\right)\tag{67}
\]


Como a forma fechada é usada em vez de um incremento explícito, o resultado não depende de como o integrador dividiu o intervalo, e um passo grande não pode ultrapassar o alvo. A constante de tempo $\tau$ e o tempo morto $t_d$ são propriedades de cada bloco e são salvos com o fluxograma. Os dois têm zero como padrão, o que reproduz exatamente o movimento instantâneo, de modo que uma rede construída antes de os atuadores existirem se comporta como sempre se comportou. Os dois não têm efeito em uma solução em estado estacionário.

###### Controle da rede

Cada bloco dentro da rede publica as suas próprias propriedades no fluxograma com um nome composto da forma `<block>: <property>`. Por isso, um controlador PID colocado no fluxograma pode ler uma pressão nodal ou uma vazão de ramo como a sua variável de processo e escrever uma abertura de válvula, um bean de choke ou o ajuste de uma válvula de controle de pressão como a sua variável manipulada, sem que o controlador precise saber que as duas ficam dentro de uma única operação unitária.

Quando as grandezas controlada e manipulada estão em unidades diferentes e têm ordens de grandeza diferentes, o que é o caso usual aqui (uma vazão em kg s$^{-1}$ mantida por uma pressão em Pa), o *manipulated variable span* do controlador deve ser ajustado para que a sua saída seja escalada na própria escala da variável manipulada em torno de um bias, e não em torno do set point da variável controlada.

###### Regras de especificação

O modo dinâmico é mais rigoroso que o estado estacionário quanto às condições de contorno, e as regras são verificadas antes do primeiro passo, e não no meio de uma execução. Pelo menos um contorno deve fixar uma pressão: se todos os contornos estiverem em vazão, a rede não tem nível de pressão e o sistema nodal é singular, algo que uma solução em estado estacionário só fechava por acaso. A rede escreve a vazão mássica das suas correntes de contorno, então essas correntes devem ter uma especificação dinâmica de *vazão* (*flow*); se uma corrente de contorno ficar com uma especificação de pressão, ela disputa com a rede a mesma variável, e a resposta passa a depender da ordem de cálculo.

###### Configurações







| **Configuração**                       | **Unidade** | **Padrão**              |
|:---------------------------------------|:------------|:------------------------|
| Frequência de cálculo de pressão-vazão | passos      | 1                       |
| Modo de falha                          | —           | Manter a última solução |
| Tempo máximo de solução                | s           | 0 (sem limite)          |
| Frequência de atualização do diagrama  | passos      | 1                       |
| Constante de tempo do atuador $\tau$ | s           | 0                       |
| Tempo morto do atuador $t_d$         | s           | 0                       |



As quatro primeiras são propriedades da rede e são ajustadas na aba **Dinâmica** (*Dynamics*) do seu editor; as duas últimas são propriedades de cada bloco atuado. Se a frequência de cálculo de pressão-vazão for aumentada, a rede é resolvida apenas a cada $N$ passos, o que vale a pena quando uma rede composicional grande é lenta demais para ser resolvida a cada passo e a sua hidráulica é muito mais rápida que a malha em estudo. O modo de falha decide o que acontece quando um passo não é resolvido: se a última solução for mantida com um aviso, a integração sobrevive a um único passo ruim, enquanto a opção de abortar interrompe a execução nesse passo. O tempo máximo de solução é um limite de tempo real para um passo, e a frequência de atualização do diagrama limita quantas vezes o editor aberto da rede é reconstruído durante uma execução.

Para executar uma rede de tubulações em modo dinâmico, é preciso o nível de assinatura mais alto. Ao contrário da escolha do solver, que recorre a um método mais lento, aqui não há alternativa a que recorrer.

##### Poços produtores e análise nodal {#sec:pn_nodal}

No solver Newton nodal com o modelo de escoamento composicional, a Rede de Tubulações (*Pipe Network*) funciona também como ferramenta de análise nodal e de redes de produção em estado estacionário. Um poço produtor é montado a partir de uma **relação de desempenho de influxo** (IPR) na face da formação, de uma coluna de produção com um ou mais segmentos de tubulação multifásicos e de um **choke** de cabeça de poço; manifolds e linhas de exportação então reúnem vários poços em um sistema comum.

###### Desempenho de influxo (IPR)

O bloco IPR define a vazão que o reservatório entrega ao fundo do poço em função do diferencial de pressão $P_r - P_{wf}$, onde $P_r$ é a pressão do reservatório e $P_{wf}$ a pressão de fluxo no fundo do poço . Duas formas estão disponíveis: um índice de produtividade linear,


<a id="eq:ipr_pi"></a>

\[
q = J\,(P_r - P_{wf}),\tag{68}
\]


e a relação de Vogel para reservatórios saturados com mecanismo de gás em solução,


<a id="eq:ipr_vogel"></a>

\[
\frac{q}{q_{\max}} = 1 - 0.2\,\frac{P_{wf}}{P_r}
                          - 0.8\left(\frac{P_{wf}}{P_r}\right)^{\!2}.\tag{69}
\]


Quando a IPR é colocada entre o contorno do reservatório e o nó de fundo de poço, ela fecha a análise de oferta e demanda (IPR $\times$ VLP) junto com a coluna de produção que eleva o fluido até a superfície.

###### Choke de cabeça de poço

O choke é uma restrição subcrítica definida por um diâmetro de bean e um coeficiente de descarga. Para escoamento crítico (sônico), ele oferece um modelo mecanístico de orifício, que limita a vazão na queda de pressão crítica através do bean, e uma correlação de choke de cabeça de poço do tipo Gilbert ,


<a id="eq:gilbert"></a>

\[
P_1 = \frac{A\,q_L\,\mathrm{GLR}^{B}}{d^{C}},\tag{70}
\]


onde $P_1$ é a pressão a montante, $q_L$ a vazão bruta de líquido, GLR a razão gás–líquido de produção e $d$ o tamanho do bean, com conjuntos de coeficientes selecionáveis (Gilbert, Ros, Baxendell, Achong ou um conjunto personalizado ajustável). A GLR e a vazão de líquido vêm de um flash do fluido produzido nas condições padrão, de modo que o modelo de Gilbert se aplica em uma rede composicional; se a corrente for de gás seco ou de óleo morto, o bloco recorre ao orifício mecanístico.

###### Elevação artificial

Um bloco **Bomba** (*Pump*) na coluna de produção representa uma bomba centrífuga submersa (ESP). O seu fator opcional de redução por gás livre modela a perda de altura manométrica causada pelo gás livre na sucção: a fração volumétrica de gás (GVF) na sucção é lida de um flash na pressão atual da sucção, e a altura manométrica desenvolvida é multiplicada por um fator que cai linearmente de um (abaixo de uma GVF de início ajustável) até zero em uma GVF de bloqueio por gás ajustável . Como a pressão de sucção é obtida diretamente da solução, a redução acompanha o ponto de operação. A injeção de **gas lift** é modelada em um nó, onde o gás injetado se mistura com o fluido produzido e passa por um flash com ele; a produção então segue a curva clássica de desempenho do gas lift, que sobe com a injeção até um ótimo e cai quando o gás adicionado aumenta o gradiente de atrito .

##### Verificações de garantia de escoamento {#sec:pn_flowassurance}

Quando você seleciona um segmento de tubulação resolvido e escolhe *Garantia de Escoamento* (*Flow Assurance*) no menu Ferramentas (*Tools*) do editor da rede, a tubulação é verificada contra um conjunto de limites de integridade ao longo do seu comprimento. Cada verificação lê o perfil hidráulico convergido do segmento, de modo que os resultados são consistentes com a rede resolvida; se o fluido não tiver a fase ou os dados de que uma verificação precisa, essa verificação simplesmente não indica risco.

- **Erosão**: o limite de velocidade erosional da API RP 14E , $V_e = C/\sqrt{\rho_{ns}}$, avaliado com a massa específica da mistura sem escorregamento $\rho_{ns} = \lambda_L\rho_L + (1-\lambda_L)\rho_g$; o gráfico traça a velocidade da mistura contra o limite e sinaliza cada incremento em que a razão chega a um.

- **Hidrato**: a temperatura de formação de hidrato nas pressões da tubulação, a partir dos modelos de hidratos de gás natural (van der Waals–Platteeuw conforme implementado por Parrish e Prausnitz, Klauda–Sandler e Chen–Guo)  , interpolada ao longo do percurso; a temperatura de escoamento é sobreposta e o trecho que esfria até a região de hidratos é sombreado. Requer água no fluido.

- **Parafina**: a temperatura de início de aparecimento de parafina (ponto de névoa), tomada como a maior temperatura em que uma fase sólida de parafina precipita pela primeira vez na pressão da tubulação no flash de equilíbrio sólido–líquido do programa ; os incrementos em que a temperatura de escoamento cai abaixo dela são sinalizados. Requer componentes com dados de fusão (parafinas pesadas).

- **Asfalteno**: uma triagem indicativa de estabilidade de de Boer  que classifica o óleo (sem problema, leve a moderado ou severo) a partir da sua massa específica nas condições de tanque e da supersaturação $P_r - P_b$ na entrada, e traça o perfil do ponto de bolha calculado rigorosamente contra a pressão de escoamento, sinalizando onde a tubulação cruza o ponto de bolha. O DWSIM não tem um modelo de asfaltenos baseado em primeiros princípios, então os limites de de Boer são uma verificação indicativa que deve ser ajustada à experiência de campo. Requer um óleo com ponto de bolha.

- **Carregamento de líquido**: para poços de gás, o critério de gotas de Turner , com a velocidade crítica do gás


<a id="eq:turner"></a>

\[
V_c = \frac{C\,\sigma^{1/4}(\rho_L - \rho_g)^{1/4}}{\rho_g^{1/2}}\tag{71}
\]


  (constante no SI $C = 6.558$, o valor ajustado em 20%; o valor não ajustado de Coleman é 5.464) traçada contra a velocidade superficial do gás; os incrementos em que a velocidade do gás fica abaixo de $V_c$ são sinalizados como carregamento. Requer escoamento bifásico gás–líquido.

##### Análise de incrustação e corrosão {#sec:pn_scaling}

Quando você seleciona um segmento de tubulação resolvido e escolhe *Incrustação e Corrosão* (*Scaling & Corrosion*) no menu Ferramentas (*Tools*), a química da água com eletrólitos é acoplada à linha de escoamento, um recurso que as ferramentas usuais de redes nodais não têm. Incremento a incremento, a partir do pH in situ e da especiação iônica, a análise calcula a taxa de corrosão por $\mathrm{CO_{2}}$/$\mathrm{H_{2}S}$/$\mathrm{O_{2}}$ (de Waard–Milliams com o fator de filme da NORSOK M-506, e triagem de trincamento sob tensão por sulfeto da NACE MR0175)  e a tendência de incrustação mineral, expressa como índices de saturação para calcita, barita, gipsita, anidrita, celestita, siderita e outros,


<a id="eq:si"></a>

\[
\mathrm{SI} = \log_{10}\!\left(\frac{\mathrm{IAP}}{K_{sp}}\right) > 0\tag{72}
\]


que indicam supersaturação . A janela traça a taxa de corrosão e os índices de saturação contra a distância e mostra o relatório completo da extensão, incluindo a dosagem de inibidor e as estimativas de vida remanescente da API 570/579 . A análise requer que a água produzida contenha os componentes iônicos da salmoura (as espécies *(ion)* do banco de dados de eletrólitos do DWSIM) junto com $\mathrm{CO_{2}}$/$\mathrm{H_{2}S}$, e que a extensão *Corrosion & Scaling* esteja instalada.

##### Fluidos black oil e calibração PVT {#sec:pn_blackoil}

Em redes de petróleo, um fluido pode ser modelado com o pacote de propriedades **Black Oil**, que representa o fluido produzido pela sua razão de solubilidade gás–óleo $R_s$, pelo fator volume-formação do óleo $B_o$, pelo ponto de bolha $P_b$ e pelas viscosidades das fases, em vez de uma descrição composicional completa. As correlações são as de Standing para $R_s$, $P_b$ e $B_o$ , a de Beggs–Robinson para a viscosidade do óleo  e a de Dranchuk–Abou-Kassem para o fator de compressibilidade do gás .

Como essas correlações são genéricas, o criador de componentes Black Oil oferece uma etapa de calibração com PVT de laboratório. Informe os pontos de PVT medidos (pressão, temperatura e qualquer um entre $R_s$, $B_o$ e a viscosidade do óleo) junto com um ponto de bolha medido e a temperatura do reservatório, e *Calibrar com PVT de Laboratório* (*Calibrate*) ajusta um multiplicador de correção para cada grandeza como a média das razões entre os valores medidos e os correlacionados. Os quatro multiplicadores (padrão igual a um, ou seja, sem calibração) são armazenados com o componente (`BO_RsMult`, `BO_BoMult`, `BO_PbMult`, `BO_OilViscMult`) e aplicados a $R_s$, $B_o$, $P_b$ e à viscosidade do óleo em cada avaliação e na separação do flash, de modo que um fluido black oil pode ser ajustado a um relatório de laboratório sem sair do modelo black oil.

##### Ferramentas de análise e gráficos {#sec:pn_tools}

O menu Ferramentas (*Tools*) do editor da rede reúne as janelas de análise. Além de *Garantia de Escoamento* (*Flow Assurance*) e *Incrustação e Corrosão* (*Scaling & Corrosion*), ele oferece:

- **Plotar Perfis da(s) Tubulação(ões) Selecionada(s)** (*Plot Profiles of Selected Pipes*): ordena os segmentos de tubulação selecionados de ponta a ponta pelos nós em comum e concatena os seus perfis por incremento pela distância acumulada, o que dá um único percurso ao longo da coluna de um poço ou de um caminho de escoamento (pressão, temperatura, holdup, velocidades das fases e outros).

- **Gráfico de Análise Nodal (IPR $\times$ VLP)** (*Nodal Analysis Plot*): para um poço produtor, traça as curvas de oferta (IPR) e de demanda (VLP) como pressão de fluxo no fundo do poço versus vazão e marca o ponto de operação na sua interseção. As curvas são construídas com os mesmos modelos de ramo que o solver usa , de modo que o ponto de operação coincide com a rede resolvida.

- **Relatório do Campo** (*Field Report*), **Alocação de Gas Lift** (*Gas Lift Allocation*) e **Meta do Campo** (*Field Target*) completam as ferramentas de análise de produção.

- **Relatório da Rede de Tubulações...** (*Pipe Network Report...*): abre o relatório da rede na janela de relatórios do fluxograma, com tabelas dos blocos por tipo e perfis contínuos ao longo de caminhos de vários segmentos de tubulação (Seção [Relatório da Rede de Tubulações](#sec:pn_report)).

##### Redes de flare e de alívio {#sec:pn_flare}

Uma rede de flare é uma rede de tubulações cujas fontes são dispositivos de alívio de pressão e cuja única condição de contorno de pressão é a atmosfera depois da ponta do flare. O solver nodal então retorna implicitamente a contrapressão desenvolvida em cada dispositivo. Quatro blocos e um modelo de escoamento atendem a esse serviço.

Duas perguntas diferentes são feitas a uma rede como essa, e cada uma tem o seu próprio comando no menu Ferramentas do editor da rede. Quando a rede já existe e a pergunta é se ela suporta as cargas de alívio, *Avaliar Rede de Flare Existente (Avaliação)* (*Rate Existing Flare Network (Rating)*) usa os diâmetros das tubulações e os orifícios como estão, executa os cenários e relata o que passa e o que falha; ele não altera nenhum diâmetro. Quando a rede está sendo projetada e a pergunta é quais diâmetros ela precisa, *Dimensionar a Rede de Flare* aumenta as tubulações até que todos os limites sejam atendidos. Os dois comandos leem as mesmas entradas: os dispositivos de alívio, as tubulações e os cenários de alívio descritos a seguir.

###### Dispositivo de alívio

Uma fonte especializada (PSV, válvula de fole balanceado ou operada por piloto, disco de ruptura) que injeta a sua vazão de alívio, a sua composição (a da corrente associada) e a sua temperatura no nó do seu flange de saída. A partir da pressão resolvida do nó, ela informa, conforme a API 520 Parte I , a contrapressão total e a desenvolvida como porcentagem da pressão de ajuste manométrica, comparadas com o valor admissível do seu tipo: a contrapressão desenvolvida de uma válvula convencional não pode exceder a sua sobrepressão admissível (10 % com 10 % de sobrepressão), a contrapressão total de uma válvula de fole balanceado é limitada a 30 % (com a correção de capacidade $K_b$ da Figura 30 para a sobrepressão admissível de até 50 %) e a de uma válvula operada por piloto é limitada a 50 %. Ela também informa o regime de escoamento (crítico quando a contrapressão está abaixo da pressão de escoamento crítico), a área efetiva de que a sua vazão precisa (gás, líquido com a correção de viscosidade e o fator $K_w$ da Figura 31, ou bifásico pelo método ômega), o orifício da API 526  que a comporta e a capacidade nominal do orifício instalado nessa contrapressão. No modo *Rated Capacity*, a vazão injetada é a capacidade do orifício instalado; no modo *Dimensionamento* (*Sizing*), a vazão é dada e o orifício é informado.

###### Modelo de escoamento de gás compressível

Para coletores de gás, a rede usa o modelo de escoamento *Gás compressível* (*Compressible Gas*): cada tubulação é percorrida em incrementos com o balanço de quantidade de movimento


<a id="eq:pn_gasmarch"></a>

\[
-\mathrm{d}p = \frac{f}{D}\,\frac{\rho v^2}{2}\,\mathrm{d}x
    + K_f\,\frac{\rho v^2}{2}\,\frac{\mathrm{d}x}{L}
    + G^2\,\mathrm{d}\!\left(\frac{1}{\rho}\right) + \rho g\,\mathrm{d}z\tag{73}
\]


onde $G$ é o fluxo mássico, $f$ o fator de atrito de Churchill e $K_f$ a resistência dos acessórios distribuída ao longo do comprimento; o estado do gás segue o caminho isotérmico por padrão, que a API 521 recomenda para a tubulação de descarga como o ligeiramente mais conservador, ou o caminho adiabático (Fanno). Cada tubulação informa o seu número de Mach máximo e o de saída, comparados com um limite por tubulação (0.5 em coletores, 0.7 em ramais para cargas de pico curtas ), a pressão de saída sônica quando o escoamento fica bloqueado, a temperatura mínima ao longo dela e as parcelas de atrito, de aceleração e estática da sua queda de pressão. Uma tubulação com escoamento bloqueado não pode passar mais que a sua vazão sônica, o que o solver impõe por meio de uma barreira suave para que a rede ainda convirja; o alívio bifásico mantém o modelo composicional.

###### Vaso knockout, vaso de selagem e ponta do flare

O vaso knockout é o separador em linha com a verificação de dimensionamento da API 521: a velocidade admissível do vapor a partir da decantação da gota de projeto (300 a 600 $\mu$m) comparada com a velocidade real, e o volume de retenção de que o líquido do cenário precisa comparado com o disponível. O vaso de selagem é um ramo de sentido único cuja queda de pressão é a coluna de selagem $\rho_s g h$ mais uma perda de carga cinética. A ponta do flare perde a carga cinética de saída na massa específica de saída, limita a vazão ao valor sônico da ponta e verifica o número de Mach de saída; ela também calcula a liberação de calor a partir do poder calorífico inferior da mistura, o comprimento da chama $L = 0.00326\,Q^{0.478}$, a chama inclinada pelo vento conforme o gráfico de distorção da API 521 (as suas extensões horizontal e vertical em função da razão entre a velocidade do vento e a velocidade de saída, com o centro da chama na metade de cada uma), o calor radiante em um alvo


<a id="eq:pn_radiation"></a>

\[
K = \frac{\tau F Q}{4 \pi D^2}\tag{74}
\]


com a transmissividade $\tau$ e a fração irradiada $F$ da API 521, a altura da chaminé que reduz $K$ até um limite (4.73 kW m$^{-2}$ onde são necessárias ações de emergência de alguns minutos, 1.58 kW m$^{-2}$ para exposição contínua), e o nível de pressão sonora a 30 m, $L_{30} = L(\mathrm{PR}) + 10\log_{10}(\tfrac{1}{2} m c^2)$, atenuado por $20\log_{10}(r/30)$ até o alvo .

###### Cenários de alívio e casos de carga

Um cenário é uma contingência: os dispositivos que aliviam juntos e as suas vazões; se o cenário não citar um dispositivo, esse dispositivo permanece fechado. *Cenários de Alívio* (*Relief Scenarios*) no menu Ferramentas mantém a tabela de dispositivos por cenário, executa cada cenário por vez (cada solução com partida a quente a partir da anterior) e indica o cenário governante por dispositivo (a maior margem sobre a contrapressão admissível), por tubulação (o maior número de Mach) e no geral; a rede é deixada resolvida sob o cenário governante, e a propriedade *Active Relief Scenario* seleciona o cenário que todas as soluções seguintes impõem. *Casos de Carga de Alívio* (*Relief Load Cases*) calcula as vazões a partir do fluxograma pelos métodos da API 521: fogo em um vaso com superfície molhada ($Q = C F A^{0.82}$ na área molhada dentro da zona de fogo, $W = Q/\lambda$ na pressão de alívio), fogo em um vaso cheio de gás (forma com a temperatura da parede), saída bloqueada depois de uma bomba (curva de carga) ou de uma válvula de controle totalmente aberta (formas ISA para gás, líquido e bifásico), falha aberta de válvula de controle e blow-by de gás, perda de resfriamento e entrada anormal de calor ($W = Q/\lambda$), expansão térmica de um líquido bloqueado ($W = \alpha_v Q/c_p$), ruptura de tubo de trocador (o dobro da área do tubo: gás bloqueado ou subsônico, líquido por orifício, bifásico pelo método ômega) e casos compostos que somam outros. O objeto protegido do fluxograma fornece a geometria, a carga térmica, a curva e as pressões; um caso escrito em um cenário é recalculado a cada execução em lote. O *Relatório da Rede de Flare* (*Flare Network Report*) reúne as tabelas de dispositivos, tubulações, equipamentos e radiação de todos os cenários.

###### Avaliação de uma rede existente

*Avaliar Rede de Flare Existente (Avaliação)* no menu Ferramentas responde se uma rede que já está construída suporta as suas cargas de alívio. O procedimento é o seguinte.

1.  Desenhe a rede como ela está construída: um *Dispositivo de Alívio* por válvula ou disco, as tubulações de descarga, os ramais e os coletores como blocos *Tubo* com o seu comprimento real e o seu diâmetro interno, o vaso de knockout, o selo hidráulico e o queimador da tocha, se o sistema os tiver, e um *Sumidouro* com uma especificação de pressão (a atmosfera) no final.

2.  Em cada dispositivo de alívio, selecione a corrente de matéria associada (o fluido que ele alivia), digite a pressão de ajuste e a sobrepressão, escolha o tipo de dispositivo e selecione o *Orifício Instalado* que consta na sua placa de identificação.

3.  Em *Configurações*, selecione o solucionador *Newton Nodal* e o modelo de escoamento *Gás compressível*.

4.  Abra *Avaliar Rede de Flare Existente (Avaliação)*, clique em *Cenários de Alívio* e adicione um cenário por contingência (incêndio na planta, falta de energia, saída bloqueada), com a vazão de cada dispositivo que alivia nele. Se as vazões não forem conhecidas, *Casos de Carga de Alívio* as calcula a partir do fluxograma pelos métodos da API 521.

5.  Leia a aba *Lista de verificação das entradas*. Cada linha indica um bloco, diz o que está faltando e onde digitar. As linhas marcadas com *Corrigir* impedem a avaliação, as linhas marcadas com *Revisar* merecem uma olhada, e as linhas marcadas com *Nota* são para informação. Clique em *Verificar Entradas* após cada correção.

6.  Clique em *Avaliar Rede*.

Em seguida, a avaliação executa todos os cenários na rede como ela está construída. Se a opção *Executar também cada dispositivo isoladamente na capacidade nominal do seu orifício* estiver marcada, ela acrescenta uma execução por dispositivo na capacidade do seu orifício instalado, porque a API 520 Parte II (Seção 5.3)  verifica o ramal e a tubulação de descarga de um dispositivo na sua capacidade nominal. Os diâmetros das tubulações e os orifícios são os mesmos depois da execução e antes dela, e o diagrama é deixado resolvido sob o pior dos cenários da lista.

Os resultados vêm em cinco abas. *Constatações* lista o que falha como frases: o dispositivo ou a tubulação, o cenário, o valor contra o seu limite e, para um dispositivo acima da sua contrapressão admissível, a tubulação com a maior perda de carga no seu caminho até a tocha, que é a primeira candidata a um diâmetro maior. *Dispositivos de alívio* tem dois veredictos por dispositivo. O veredicto de capacidade compara a área de orifício que a maior carga exige na contrapressão daquele cenário (API 520 Parte I) com a área instalada, em porcentagem: acima de 100 %, o orifício instalado é pequeno demais para a carga. O veredicto de contrapressão compara a contrapressão acumulada de uma válvula convencional, ou a contrapressão total dos outros tipos, com a admissível. Se a contrapressão chega à pressão de alívio em um cenário, o dispositivo não consegue descarregar e a linha informa isso. *Tubulações* apresenta o maior número de Mach de cada tubulação contra o seu limite e se há bloqueio sônico, com o cenário que governa. *Vaso, selo e ponta* apresenta a velocidade do vapor no vaso de knockout, a perda de carga do selo hidráulico e o número de Mach na saída do queimador contra os seus limites. *Relatório* reúne as mesmas tabelas em um documento, que *Copiar Relatório* coloca na área de transferência. *Detalhes do Cenário* abre o Relatório da Rede de Flare com as tabelas de cada cenário, incluindo as de radiação.

A rede passa quando todo dispositivo, tubulação e item de equipamento está dentro dos seus limites em todas as execuções; a propriedade *Flare Rating Pass* do bloco então vale 1. Se um cenário não converge, a avaliação informa isso nas constatações, e os valores desse cenário devem ser lidos como indicativos.

###### Projeto

*Dimensionar a Rede de Flare* é o comando de projeto: ele altera os diâmetros das tubulações, portanto não é o comando a usar em uma rede que está apenas sendo verificada. Ele aumenta as tubulações marcadas para dimensionamento pelos diâmetros nominais da ASME B36.10  (parede padrão ou extrapesada), executando todos os cenários em cada passo, mais um cenário por dispositivo isolado na capacidade nominal do seu orifício instalado, já que a API 520 Parte II (Seção 5.3)  dimensiona os ramais e as tubulações de descarga de um dispositivo pela sua capacidade nominal e os coletores comuns pelas capacidades requeridas, até que nenhuma tubulação exceda o seu limite de Mach ou tenha bloqueio sônico e todo dispositivo esteja dentro da sua contrapressão admissível: uma violação de Mach aumenta o diâmetro interno por um fator de $\sqrt{\mathrm{Ma}/\mathrm{Ma}_{\max}}$, e uma violação de contrapressão aumenta a tubulação de maior perda de carga no caminho do dispositivo até a tocha. Os dispositivos no modo *Sizing* recebem o orifício da API 526 que o cenário que os governa exige. As constatações do vaso, do selo e do queimador permanecem no relatório para o engenheiro.

###### Ferramenta de dimensionamento da chaminé do flare

*Dimensionar a Chaminé do Flare* (*Size Flare Stack*) no menu Ferramentas usa a ponta de flare selecionada (com o gás da última solução) ou dados digitados e percorre as Seções 4.4.2 e 5.4.3 da API RP 521 : o diâmetro da ponta para um número de Mach de projeto (5.4.3.1.1, equação 24; 0.2 para vazões normais, 0.5 para um pico curto), a queda de pressão na ponta, a liberação de calor e o comprimento da chama (Figura 9), a chama inclinada pelo vento (Figura 10), a altura da chaminé que mantém um limite de radiação em um alvo (equação 20 com a transmissividade da C-2, somada a radiação solar), e os perfis radiais a favor e contra o vento da chaminé para o calor radiante, para a temperatura de equilíbrio de uma superfície exposta (o balanço térmico de 4.4.2.3.2, radiação absorvida contra convecção e reirradiação), para o tempo de exposição até o limiar de dor (Tabela 7) e para o ruído (5.4.4.3). A ferramenta também percorre o gás subindo pelo riser, de forma isotérmica ou adiabática, com atrito, acessórios e gravidade, e informa os perfis de pressão, temperatura, velocidade e Mach e a pressão na base que a chaminé impõe ao coletor. A ponta e a chaminé dimensionadas podem ser escritas no bloco.

###### Ferramenta de dimensionamento do vaso knockout

*Dimensionar o Vaso Knockout* (*Size Knockout Drum*) segue a 5.4.2.1: a velocidade de queda da gota de projeto a partir do coeficiente de arrasto (Figura 20, equações 30 e 32), um vaso vertical pela área de vapor e pelo volume de retenção de líquido (equações 46 a 49), e o vaso horizontal pela tabela de tentativas da norma (Tabelas 13 e 14): para cada diâmetro, os segmentos de líquido de slop e de retenção, o espaço de vapor restante, o tempo de queda através dele, a velocidade do vapor com uma ou duas passagens e o comprimento cilíndrico mínimo; o menor casco é escolhido e qualquer tentativa viável pode ser escrita no bloco.

###### O flare na janela 3D

*Flare em 3D* (*Flare in 3D*), que se abre pela janela Dimensionamento da Chaminé do Flare (*Flare Stack Sizing*) e pelo Relatório da Rede de Flare (*Flare Network Report*), desenha a chaminé de uma ponta de flare no seu tamanho real na janela 3D do DWSIM, com a chama ao longo do seu eixo da Figura 10, e o campo de radiação da abordagem simplificada da API RP 521  sobre a planta. A chaminé fica na posição em planta do nó de entrada da ponta, no referencial do modelo 3D da planta, e o usuário pode arrastá-la na janela para um novo lugar, que o nó guarda. O centro da chama fica na metade do eixo da chama (C.2.5), e em qualquer ponto a radiação é $K = \tau F Q / (4 \pi D^2)$, com $D$ medido a partir do centro da chama e $\tau$ obtido da equação C-2. As curvas no solo nos níveis da Tabela 8 (1.58, 4.73, 6.31, 9.46 e 15.77 kW/m$^2$, ou os do próprio usuário) vêm de uma malha pelo método marching squares, no nível do solo ou em uma elevação escolhida, e as isotermas de uma superfície exposta vêm do mesmo balanço térmico da ferramenta de dimensionamento. Quando todas as direções do vento são consideradas, o pior vento inclina o centro da chama em direção a cada ponto, de modo que o campo depende apenas da distância $\rho$ ao eixo da chaminé, com uma distância horizontal $|\rho - \Sigma\Delta x/2|$ até o centro da chama, e as suas curvas são a envoltória a partir da qual se traça uma área estéril. Um corte vertical pela chaminé na direção do vento mostra o campo nas plataformas e na própria chaminé. Os equipamentos do modelo 3D da planta e os edifícios do site 3D são verificados no ponto da sua projeção mais próximo do centro da chama contra um limite para um edifício (1.58 kW/m$^2$, exposição contínua) e outro para um equipamento (9.46 kW/m$^2$, ação de emergência urgente), e os relatórios passam a incluir o alcance de cada nível a favor do vento, contra o vento e com todas as direções do vento, além dessa tabela de exposição. Os níveis podem ser comparados com a chama sozinha, como são a altura da chaminé e a radiação no alvo, ou com a chama e o sol. Ao longo dos eixos a favor e contra o vento, o campo reproduz os perfis radiais da ferramenta de dimensionamento, e as curvas de uma chama sem vento são círculos com o raio analítico. O método mantém as limitações da abordagem simplificada: uma fonte pontual no centro da chama, um terreno plano e a ausência de blindagem pelos equipamentos ou pelos edifícios.

###### Validação com os exemplos resolvidos da API

Os cálculos da rede de alívio foram verificados com os exemplos resolvidos da API RP 520 Parte I  e da API RP 521 , executados pelo mesmo código que os blocos usam. A Tabela [6](#tab:pn_flare_valid) lista os casos, a seção da norma de onde cada um vem, o valor que a norma dá e o valor que o DWSIM retorna.



<a id="tab:pn_flare_valid"></a>



| **Caso** | **Referência** | **Norma** | **DWSIM** |
|:---|:---|:---|:---|
| Área de alívio de gás, escoamento crítico (24 260 kg/h, $M$ = 65, 348 K, 670 kPa, $Z$ = 0.84, $k$ = 1.09) | API 520 Pt I, 3.6.2.2 | 3179 mm$^2$ | 3185 mm$^2$ |
| Área de alívio de gás, escoamento subcrítico (contrapressão de 532 kPa) | API 520 Pt I, 3.6.3.2 | 3610 mm$^2$ | 3644 mm$^2$ |
| Pressão de escoamento crítico do mesmo caso | API 520 Pt I, Tabela 7 | 395 kPa | 393 kPa |
| Área de alívio de líquido (6814 L/min, $G$ = 0.90, $K_d$ = 0.65, $K_w$ = 0.97) | API 520 Pt I, 3.8.2 | 3066 mm$^2$ | 3067 mm$^2$ |
| Idem, com a correção de viscosidade $K_v$ = 0.964 | API 520 Pt I, 3.8.2.5 | 3180 mm$^2$ | 3188 mm$^2$ |
| $K_b$ de fole balanceado, 10 % de sobrepressão, 40 % do ajuste | API 520 Pt I, Fig. 30 | 0.85 | 0.85 |
| $K_w$ de fole balanceado (líquido), 50 % do ajuste | API 520 Pt I, Fig. 31 | 0.67 | 0.67 |
| Comprimento da chama com $Q$ = 6.3 $\times$ 10$^8$ W | API 521, Fig. 9 | 52 m | 52.4 m |
| Distorção da chama, $U_\infty/U_j$ = 0.156 ($\Sigma\Delta x$, $\Sigma\Delta y$) | API 521, C.2.4, Fig. 10 | 44.2 m, 18.2 m | 44.3 m, 18.1 m |
| Distorção da chama, $U_\infty/U_j$ = 0.062 | API 521, C.2.4, Fig. 10 | 37.4 m, 27.6 m | 37.5 m, 27.5 m |
| Altura da chaminé para 6.3 kW/m$^2$ a 45.7 m, Mach 0.2 na ponta | API 521, C.2.5 | 33.7 m | 33.7 m |
| Altura da chaminé para 6.3 kW/m$^2$ a 45.7 m, Mach 0.5 na ponta | API 521, C.2.5 | 27 m | 27.0 m |
| Distância do centro da chama para 9.5 kW/m$^2$ ($Q$ = 6.3 $\times$ 10$^6$ kW, $F$ = 0.3) | API 521, C.3.4 | 126 m | 125.8 m |
| Transmissividade, 50 % de umidade, 30.5 m | API 521, eq. C-2 | 0.825 | 0.825 |
| Diâmetro da ponta para Mach 0.2 e 0.5 (45 455 kg/h, $M$ = 46.1, 422 K) | API 521, C.2.2 | 0.46 m, 0.29 m | 0.457 m, 0.289 m |
| Velocidade de queda no vaso knockout (300 $\mu$m, 496.6 / 2.9 kg/m$^3$, 0.01 cP) | API 521, 5.4.2.1 | 0.71 m/s | 0.69 m/s |
| Tentativa de vaso horizontal, $D$ = 2.44 m: área de vapor, velocidade do vapor, comprimento mínimo | API 521, Tabela 14 | 1.89 m$^2$, 3.9 m/s, 5.6 m | 1.89 m$^2$, 3.88 m/s, 5.83 m |
| Diâmetro do vaso vertical para o mesmo caso | API 521, eq. 49 | 3.6 m | 3.68 m |
| Ruído do flare a 30 m (14.6 kg/s, $c$ = 353 m/s, PR = 3) | API 521, 5.4.4.3 | 114 dB | 113.6 dB |

Tabela 6: Cálculos da rede de flare comparados com os exemplos resolvidos da API RP 520 / 521



A área subcrítica de gás e a velocidade de queda diferem da norma pela leitura de um gráfico: a norma lê $F_2$ = 0.86 na Figura 34 e o coeficiente de arrasto $C$ = 1.3 na Figura 20, enquanto o DWSIM avalia a expressão de $F_2$ e a curva de arrasto padrão de uma esfera. As outras diferenças vêm de arredondamentos nas contas da norma. As cargas de alívio seguem a Seção 3 da API 521: fogo em vaso com superfície molhada pelas equações 3 e 4 com os fatores ambientais da Tabela 5 (3.15.2.1), fogo em vaso cheio de gás pela equação 8 (3.15.2.1.2), o calor latente mínimo de 50 Btu/lb perto do ponto crítico (3.15.3.1), a ruptura de tubo como dois orifícios (3.18.3) e a falta de energia como a soma das cargas afetadas (3.17). A tubulação de descarga segue a Seção 5.4.1.3: escoamento isotérmico por padrão (5.4.1.3.2), a pressão crítica na saída de uma tubulação (equações 25 e 26), as resistências dos acessórios da Tabela 11 informadas como $K_f$, o limite de contrapressão desenvolvida de cerca de 10 % do ajuste para válvulas convencionais e de 30 a 50 % para válvulas balanceadas (5.4.1.3.1), e a velocidade na ponta de até Mach 0.5 para vazões de pico (5.4.3.1.1). A profundidade de selagem segue a equação 51 (5.4.2.2), e a verificação do vaso segue o procedimento da velocidade de queda da 5.4.2.1.

##### Redes de água de combate a incêndio {#sec:pn_fire}

Uma rede de água de combate a incêndio é uma rede de água incompressível cujas saídas são saídas de incêndio: hidrantes, carretéis de mangueira, canhões monitores, bicos aspersores, sprinklers e câmaras de espuma. A rede é verificada contra um *perfil de requisitos*, que é a regulamentação de incêndio de um estado ou a NFPA, na edição que o usuário escolhe para cada área protegida da planta (uma *zona*). Se uma planta for construída em etapas, ela pode ter uma zona por etapa, cada uma com o perfil do ano em que foi aprovada. As ferramentas de proteção contra incêndio ficam no menu Ferramentas do editor da rede, em Proteção Contra Incêndio (*Fire Protection*), nas duas interfaces, e os mesmos cálculos estão disponíveis pela API de automação.

###### Saída de incêndio

Uma saída de incêndio é um ramo do seu nó até a atmosfera. Como *emissor*, a sua vazão segue a pressão na sua válvula, $p_v$:


<a id="eq:pn_fire_k"></a>

\[
q = K \sqrt{p_v}\tag{75}
\]


com $K$ em L min$^{-1}$ bar$^{-1/2}$, a unidade que os catálogos usam, ou por uma mangueira e um esguicho, em que a perda de Hazen-Williams da mangueira e a subida até o esguicho são subtraídas antes que o esguicho descarregue $q = C_d A_t \sqrt{2 p_n / \rho}$ na pressão do esguicho $p_n$. Com uma *demanda imposta*, a saída retira a sua vazão requerida e a verificação é a pressão que a rede lhe dá, que é como as normas expressam o requisito (uma vazão a uma pressão mínima, lida na válvula ou no esguicho). Quando o dispositivo da própria saída é conhecido, a válvula também precisa ter a pressão de que esse dispositivo precisa para passar a vazão requerida, $(Q/K)^2$ para um fator K, de modo que um esguicho subdimensionado é reprovado na verificação mesmo onde a rede atende à pressão mínima da norma. O proporcionador de espuma é um ramo cuja perda cresce com o quadrado da vazão de água a partir do seu ponto nominal; ele informa o concentrado que dosa (a concentração vezes a vazão de solução) e se a vazão de água está dentro da sua faixa de trabalho. Uma tubulação de água usa a forma de Hazen-Williams do seu perfil: a forma do SI $J = 10.67\,Q^{1.852}C^{-1.852}D^{-4.871}$ ou a forma das normas de incêndio brasileiras $J = 605\,Q^{1.85}C^{-1.85}D^{-4.87}\,10^4$ ($Q$ em L min$^{-1}$, $D$ em mm), com os acessórios como comprimento equivalente ou como uma soma de $K$ .

###### Perfis de requisitos

Um perfil é um arquivo JSON em unidades fixas (L min$^{-1}$, mca, m, mm) com os tipos de sistema de hidrantes (a vazão, a pressão e onde ela é lida, a mangueira e o esguicho), o número de saídas abertas simultaneamente, os limites (velocidades, pressões máximas, fatores das bombas, a faixa de pressão do parque de tanques) e as taxas para os riscos protegidos (resfriamento, espuma, linhas suplementares, aspersão em vasos de GLP), cada valor com a sua fonte e uma marcação quando ainda precisa ser conferido com o texto. A biblioteca inclui as instruções técnicas de São Paulo de 2011, 2019 e 2025 , as normas dos outros estados brasileiros (vários dos quais adotam as de São Paulo), a NBR 13714  e a NFPA; uma rede guarda uma cópia dos perfis que as suas zonas usam, de modo que o arquivo leva os seus próprios requisitos, e a cópia pode ser editada e salva como um perfil do usuário. Quando uma rede tem um perfil de comparação, a verificação é executada novamente com ele e o relatório lista os vereditos que mudam.

###### Cenários de incêndio

Um cenário define as saídas abertas em um incêndio, as válvulas de seccionamento ou as tubulações fora de serviço, as bombas indisponíveis e se a reserva está no seu nível mínimo; ele é imposto à rede para uma solução e retirado depois. Uma bomba reserva permanece desligada em um cenário, a menos que uma bomba principal esteja fora. O gerador escreve, para cada zona, o conjunto de hidrantes ou carretéis de mangueira que o perfil abre simultaneamente e que dá a menor margem sobre o requisito (todas as combinações até dez candidatos e, acima disso, uma busca gulosa entre as piores saídas individuais), a mesma busca com cada válvula de seccionamento ou bomba principal fora de serviço (as saídas que a válvula isola ficam de fora), a reserva no seu nível mínimo e um incêndio em cada risco protegido.

###### Riscos protegidos

Um risco protegido é um tanque, uma esfera ou um vaso de pressão com a sua geometria, a classe do produto, a posição na planta baixa e as saídas que o protegem. Um incêndio nele é convertido em demandas das saídas a partir do perfil da zona: cada linha é


<a id="eq:pn_fire_risk"></a>

\[
Q = r\,A\,f\,F\tag{76}
\]


com a taxa $r$ do perfil, a área $A$ (o costado do tanque em chamas, o teto ou a área do selo para a espuma, a superfície de uma esfera), a fração $f$ (metade do costado de um vizinho, por exemplo) e um fator $F$ para o método de aplicação; os vizinhos são os riscos cujos costados ficam dentro do espaçamento do perfil, e as linhas suplementares de espuma seguem o maior tanque do dique. Cada linha tem a sua duração, de modo que a água e o concentrado do cenário são as suas vazões vezes os seus tempos.

###### Verificação

Cada cenário é resolvido e verificado contra o limite mais rigoroso dos perfis das suas zonas: a vazão e a pressão de cada saída aberta, a pressão máxima no esguicho, as velocidades nas tubulações e na sucção das bombas, a faixa de pressão dos hidrantes de um parque de tanques e a pressão estática da rede em repouso, as bombas nas suas curvas (a pressão com vazão nula (churn), a carga a 150 % da vazão nominal comparada com 65 % da carga nominal, o NPSH no ponto de operação e a 150 % da vazão nominal, o ponto nominal sobre a curva) , a bomba jockey, a reserva de incêndio (a tabela do perfil, ou a maior vazão vezes a duração dos cenários) e o concentrado de espuma, o dobro da maior necessidade quando ele precisa cobrir uma reposição. O relatório de cálculo (HTML ou Markdown, em português ou inglês, em unidades métricas ou norte-americanas) traz as bases, o diagrama, a dedução da demanda de cada risco, as tabelas hidráulicas de cada cenário com as margens, as curvas das bombas com os seus pontos de operação, as verificações com as suas fontes e o bloco de assinaturas.

###### Avaliação de uma rede existente

Um teste de vazão de hidrante lê a pressão estática em um manômetro e, depois, a pressão residual enquanto um ou mais hidrantes escoam com vazões medidas. A vazão disponível a uma pressão residual de referência segue a NFPA 291 :


<a id="eq:pn_fire_nfpa291"></a>

\[
Q_R = Q_F \left(\frac{h_R}{h_F}\right)^{0.54}\tag{77}
\]


com as duas quedas contadas a partir da pressão estática. Os testes calibram a rede : as tubulações são agrupadas (por idade, material ou área) e um fator sobre o C de Hazen-Williams de cada grupo é ajustado por Levenberg-Marquardt  no logaritmo dos fatores, para que a queda calculada entre a leitura estática e a residual coincida com a medida; a queda elimina os erros de elevação e da curva da bomba que as duas leituras compartilham. Se os testes não fizerem a água passar por um grupo, esse grupo mantém o seu fator igual a um. Um teste anual de bomba dá a vazão, as pressões de sucção e de descarga e a rotação em cada ponto; a carga líquida soma a altura do manômetro e as cargas cinéticas, os pontos são corrigidos para a rotação da curva pelas leis de afinidade ($Q \propto N$, $H \propto N^2$), comparados com a curva do fabricante (a NFPA 25 pede uma investigação abaixo de 95 % da curva de aceitação ) e ajustados por uma quadrática que o solver pode usar no lugar da curva do fabricante. Quando a rede é reprovada nas suas verificações, um estudo de melhoria dá o menor diâmetro nominal que leva cada tubulação para baixo do seu limite de velocidade e duas alternativas para as saídas abaixo da sua pressão: a razão de rotação das bombas de incêndio que atende a todos os cenários (por bisseção, com os novos pontos de operação) ou tubulações maiores, um diâmetro por vez na tubulação com a maior perda por atrito a montante da saída mais desfavorável.

###### Importação e exportação

Os arquivos de entrada do EPANET  entram na rede com os seus nós, reservatórios, tanques, tubulações (incluindo as válvulas de retenção e as tubulações fechadas), bombas com as suas curvas de carga, válvulas, demandas e emissores, e a rede é escrita de volta como um arquivo do EPANET com as saídas abertas de um cenário como demandas ou emissores. Uma tabela de valas de uma planilha (CSV ou XLSX, com as tabelas de tubulações, nós, saídas e reservatórios) também constrói a rede. A rede de um arquivo do EPANET é resolvida aqui com uma diferença de até 3 mm em relação às pressões que o EPANET dá em cada nó.

Um modelo do AFT Fathom (o arquivo `.fth` do Fathom 12 e posteriores) é importado a partir do seu cenário base. As tubulações trazem o seu comprimento, diâmetro interno, rugosidade ou C de Hazen–Williams, as elevações das suas extremidades e os seus acessórios (curvas e tês como comprimentos equivalentes da NFPA 13 nas tubulações de Hazen–Williams e como valores K da Crane nas demais), e o fator de projeto de atrito de uma tubulação vira comprimento equivalente adicional. Ramificações, tês e curvas viram nós, e o K de uma curva vai para a tubulação que chega a ela. Reservatórios e pressões atribuídas viram reservatórios, e descargas de aspersão e sprinklers viram saídas com o seu fator K. As bombas recebem os polinômios de carga, eficiência e NPSHR da configuração que o modelo usa, as válvulas recebem o seu K, as válvulas de controle o seu modo e set point, e os trocadores de calor entram como válvulas com o Kv da sua curva de queda de pressão. Os outros cenários, as perdas nos tês e a transferência de calor dos trocadores ficam de fora, e o relatório de importação os lista. No exemplo Hot Water System do Fathom, as válvulas de controle de vazão mantêm 220 gal/min, as três bombas operam entre 82 % e 85 % da sua vazão de melhor eficiência e, juntas, consomem 5.668 hp contra os 5.671 hp do exemplo.

###### Dinâmica

Em uma execução dinâmica (Seção [Modo dinâmico](#sec:pn_dynamic)), os pressostatos atuam sobre as bombas de incêndio: uma bomba com pressão de partida inicia a sua temporização depois que a pressão na sua descarga cai abaixo do ajuste, uma bomba jockey para acima da sua pressão de parada, e uma bomba de incêndio sem pressão de parada continua funcionando depois de partir, como a NFPA 20 exige de um controlador automático. O pressostato de uma bomba reserva se rearma quando outra bomba restabelece a pressão antes que o seu temporizador termine. Depois de cada passo, os reservatórios se esvaziam pela sua vazão de saída dividida pela sua área de superfície, $\mathrm{d}L/\mathrm{d}t = -Q/A$, e os tanques de espuma pelo concentrado dosado; a execução registra os acionamentos dos pressostatos, as partidas e paradas, a reserva no seu nível mínimo e o esgotamento do concentrado.

###### Geometria da planta

Os desenhos, o modelo 3D e o alcance das mangueiras precisam da rede posicionada na planta: uma posição (leste, norte e elevação, em m) em cada nó e saída e uma rota em cada tubulação, que é a lista dos seus vértices entre os dois nós. As posições vêm de um arranjo em CAD (DXF, ou DWG pelo CADCraft), em que as saídas são associadas pela tag do seu bloco e os nós por um texto junto à linha, e a topologia posiciona os nós que não têm tag. Elas também vêm de isométricos de tubulação lidos pelas ferramentas do menu CAD (*CAD Tools*), das colunas X, Y e elevação de uma planilha de valas, das coordenadas e dos vértices de um arquivo do EPANET, ou aproximadamente do diagrama da rede, e cada posição registra de onde veio. A planta baixa contém os contornos das áreas protegidas, dos edifícios, dos diques e dos obstáculos. A verificação da geometria compara cada tubulação com a sua rota: se o comprimento hidráulico for menor que a rota, ou se a variação de elevação diferir das elevações dos seus nós, a verificação sinaliza a tubulação, e os comprimentos e as variações de elevação podem ser obtidos das rotas.

###### Alcance das mangueiras

A verificação do alcance das mangueiras cobre cada área protegida com uma malha de pontos e verifica se um hidrante ou carretel de mangueira alcança cada ponto com a sua mangueira mais o jato do perfil . Os pontos dentro do raio de uma saída são então verificados ao longo do caminho que uma mangueira pode seguir: a mangueira segue o caminho mais curto em torno dos edifícios, dos obstáculos e dos tanques, com uma folga nos cantos, e o jato cobre o último trecho reto que tem visada para o ponto. Os diques não bloqueiam a mangueira. A verificação informa a fração de cada área que as mangueiras alcançam e as manchas que elas não alcançam, com a saída mais próxima e o comprimento de mangueira que falta, e a verificação reprova uma zona se a sua área protegida não for totalmente alcançada.

###### Desenhos e modelos

A aba Documentos (*Documents*) da janela Proteção Contra Incêndio desenha a rede no CADCraft e no SolidCraft, os programas da extensão CAD Tools, e cada desenho é salvo como DXF, DWG, PDF e PNG com margem e carimbo:

- O P&ID simplificado é desenhado a partir do diagrama da rede. Cada tubulação vira uma linha entre os seus dois nós com o seu número de linha, diâmetro nominal e seta de fluxo, e o reservatório, as bombas com os seus pontos de operação, as válvulas, os proporcionadores e as saídas recebem os seus símbolos. O P&ID fica mais fácil de ler quando o diagrama já foi organizado ortogonalmente.

- A planta de hidrantes mostra a planta baixa em uma escala que cabe na folha, a rede por diâmetro, as saídas, o círculo de alcance de cada hidrante e as manchas que as mangueiras não alcançam, com a lista de saídas e o resumo do alcance.

- Os isométricos de linha mostram cada linha (as tubulações com a mesma tag de linha, ou um diâmetro entre pontos de ramificação) com a sua rota e as suas dimensões.

- As folhas de dados cobrem as bombas de incêndio (ponto nominal, vazão nula, ponto de 150 %, NPSH, acionador e pressostatos), os proporcionadores, os reservatórios e as saídas.

- A lista de linhas e o levantamento de materiais dão as tubulações por diâmetro e material, as curvas a partir dos vértices das rotas, os tês e as reduções nos nós, as válvulas, os hidrantes, as mangueiras e os esguichos, em XLSX e CSV.

- O modelo 3D é construído no SolidCraft (STEP, arquivo de projeto e imagens), com as vazões de um cenário nas linhas e uma verificação de interferências, e o modelo IFC4  leva os resultados hidráulicos de cada elemento em um conjunto de propriedades.

###### Conjunto de documentos

O conjunto de documentos salva todos os desenhos e modelos em uma pasta e os numera como um único conjunto (a lista de desenhos, o P&ID, a planta de hidrantes, os isométricos, as folhas de dados, os modelos 3D e IFC e o levantamento de materiais), e o nome do arquivo de cada documento começa com o seu número. A lista de desenhos é escrita em XLSX e CSV e é guardada no arquivo da rede, de modo que o relatório de cálculo cita os desenhos na sua própria seção. Os dados do carimbo (projeto, cliente, área, revisão, situação, os nomes de quem elaborou, verificou e aprovou, o prefixo dos números dos documentos e o idioma) também são guardados no arquivo da rede e vão para todas as folhas.

###### Golpe de aríete

A aba Water Hammer da janela Proteção Contra Incêndio executa transientes pelo método das características . Cada tubulação é dividida em seções que uma onda de pressão atravessa em um passo de tempo $\Delta t$, e ao longo das características a pressão piezométrica $P = p + \rho g z$ e a vazão $Q$ obedecem a


<a id="eq:pn_moc"></a>

\[
P_i = C_P - B\,Q_i, \qquad P_i = C_M + B\,Q_i, \qquad B = \frac{\rho a}{A}\tag{78}
\]


onde $C_P$ e $C_M$ levam os valores das seções vizinhas no passo anterior e o atrito do trecho. O atrito é a perda de Hazen-Williams ou de Darcy-Weisbach da própria tubulação na vazão do momento, de modo que o estado estacionário de que o transiente parte é mantido exatamente. A velocidade da onda de cada tubulação é


<a id="eq:pn_wavespeed"></a>

\[
a = \sqrt{\frac{K/\rho}{1 + \dfrac{K}{E}\,\dfrac{D}{e}\,c_1}}\tag{79}
\]


com o módulo de compressibilidade $K$ da água, o módulo $E$ e a espessura $e$ da parede, e o fator $c_1$ de uma tubulação de parede grossa ancorada em toda a extensão, apenas na extremidade de montante ou com juntas de expansão . O passo de tempo acomoda um número inteiro de seções em cada tubulação, e cada velocidade de onda muda no máximo 10 % para acomodá-las. Uma tubulação muito mais curta que as demais se move como uma coluna de água rígida.

Bombas, válvulas, saídas, proporcionadores e os dispositivos de proteção são elementos concentrados entre as extremidades das tubulações. A cada passo, os nós que os elementos unem e as vazões desses elementos são resolvidos juntos pelo método de Newton. Quando a pressão em uma seção ou em um nó cai até a pressão de vapor, uma cavidade de vapor discreta se forma e colapsa quando o seu volume volta a zero (separação de coluna). Uma bomba segue a sua própria curva na sua zona normal pelas leis de afinidade. Fora da zona normal, ela segue os dados publicados de quatro quadrantes de uma bomba radial na forma de Suter (rotação específica 25, SI), e o deslocamento que une as duas curvas se atenua longe das bordas da zona. Depois de um desarme, a bomba desacelera pela sua inércia, $I\,\mathrm{d}\omega/\mathrm{d}t = -T$; quando a inércia não é informada, ela é estimada a partir da potência e da rotação pelas correlações de Thorley . A válvula de retenção da descarga fecha quando o escoamento se inverte, imediatamente ou depois de um atraso, e uma bomba que parte acelera até a sua rotação nominal no seu tempo de partida. Um vaso de ar contém um colchão de gás que segue uma lei politrópica atrás de um orifício com perdas diferentes na entrada do vaso e na saída dele. Uma ventosa admite ar pelo seu orifício de entrada quando a pressão cai abaixo da atmosférica, e o bolsão de ar então sai pelo orifício de saída menor; as vazões de ar são as de um orifício subsônico ou bloqueado. Uma válvula de alívio abre acima do seu ajuste no seu tempo de abertura e descarrega para a atmosfera.

Um caso parte de um cenário de incêndio, com as saídas abertas funcionando como emissores e com as saídas fechadas ou as bombas paradas no início quando o caso as abre ou dá partida nelas. Generate Cases escreve, para cada zona, uma falta de energia, o desarme de cada bomba de incêndio em operação, o fechamento das saídas abertas em 2 s e o início do incêndio (as saídas abrem enquanto as bombas de incêndio partem depois das suas temporizações). Cada execução dá a envoltória de pressão de cada tubulação, os históricos nos nós, as rotações e vazões das bombas e os estados dos dispositivos, e as verificações: a maior pressão contra a pressão admissível de cada tubulação, as cavidades de vapor, as pressões abaixo da atmosférica e as bombas girando ao contrário. O relatório de cálculo as traz na sua própria seção. Em um sistema com um reservatório, uma tubulação e uma saída que fecha, a elevação de pressão é a de Joukowsky, $\rho a \Delta V$, mais o empacotamento da linha, e a onda retorna depois de $2L/a$. Em uma rede em malha, as cargas concordam com o TSNet  dentro de 0.1 % da oscilação.

##### Vista da Planta e Editor da Planta {#sec:pn_plant_designer}

Quando os nós têm posições na planta (veja a geometria da planta na Seção [Redes de água de combate a incêndio](#sec:pn_fire)), a Vista da Planta (*Plant View*) mostra a rede sobre a planta em uma projeção paralela que o usuário gira em torno dela. O Editor da Planta (*Plant Designer*), na mesma janela, permite que o usuário desenhe a rede sobre a planta com o mouse e, em seguida, constrói ou atualiza os blocos da rede a partir do desenho. Os dois se abrem pelo menu Ferramentas (*Tools*) do editor da rede, na interface clássica e na multiplataforma.

###### Vista da Planta

A vista orbita quando se arrasta com o botão direito, se desloca quando se arrasta com o botão do meio (ou com o botão esquerdo a partir de um espaço vazio) e aproxima ou afasta com a roda em torno do cursor. As teclas 1 a 4 a giram para as quatro vistas isométricas, 5 para a planta, 6 e 7 para as elevações frontal e lateral, e Q e E a giram em 90°; a vista passa para a nova direção em uma animação curta. As linhas mais distantes do observador se esmaecem em direção ao fundo, para que a profundidade apareça sem perspectiva. As válvulas, as válvulas de controle de pressão, os chokes e os proporcionadores de espuma são desenhados no plano da sua tubulação, como um isométrico de tubulação os desenha, enquanto as bombas e os compressores ficam voltados para o observador. As tubulações podem ser coloridas pela vazão, pela velocidade ou pela queda de pressão por comprimento da última solução, e os nós pela sua pressão, em cinco faixas de uma única rampa azul com legenda; os resultados também podem vir de um cenário de incêndio, que a vista resolve quando o usuário o escolhe. Um cartão no canto superior direito lista os atalhos de mouse e de teclado da ferramenta em uso, e F1 o oculta. Um minimapa no canto inferior direito mostra a rede inteira com a parte que está na tela, e um clique nele leva a vista até lá. Um clique duplo em uma tubulação, nó ou saída abre o seu bloco no editor da rede. A vista pode ser salva como imagem, e o relatório de cálculo de uma rede de água de combate a incêndio traz uma vista isométrica com as tags e os diâmetros das tubulações ao lado do diagrama da rede.

###### Desenho na malha de cubos

O editor desenha sobre uma malha de cubos cujas arestas horizontais e verticais o usuário define, e sobre um nível de trabalho, que é um plano horizontal a um número inteiro de arestas verticais. Com a ferramenta de tubulação, o primeiro clique pega um ponto: um ponto existente do desenho, um ponto sobre uma tubulação (a um número inteiro de arestas do seu início, o que cria um tê ali) ou um ponto da malha no nível de trabalho. Conforme o mouse se move, o próximo trecho segue o eixo para o qual o mouse aponta, leste-oeste, norte-sul ou vertical, e o seu comprimento se ajusta a arestas inteiras de cubo. Cada clique fixa um vértice e o traçado continua a partir dele. As teclas H e V mantêm o trecho horizontal ou vertical, X, Y e Z o mantêm em um eixo, e PageUp e PageDown movem o nível de trabalho; o nível de trabalho também acompanha a altura do traçado, para que o próximo ponto depois de uma subida fique no topo dela. Se você digitar um número durante um traçado e pressionar Enter, o trecho recebe esse comprimento exato em metros. Se o trecho encontrar um ponto existente no seu eixo, ou cruzar uma tubulação, ele termina ali e se junta à rede, e o traçado acaba; Esc, um clique com o botão direito ou um clique duplo também encerram o traçado.

Com a ferramenta de seleção, um clique seleciona um trecho de tubulação, um ponto ou um item, e quando se arrasta um ponto, ele se move ao longo de um eixo enquanto os seus trechos o acompanham. A tecla Delete remove a seleção, e toda edição pode ser desfeita e refeita com Ctrl+Z e Ctrl+Y. A ferramenta de posicionamento coloca os blocos da rede no desenho: hidrantes, carretéis de mangueira, canhões monitores, bicos aspersores, sprinklers, câmaras de espuma, reservatórios, fontes e sumidouros ficam sobre um ponto, e bombas, válvulas, válvulas de controle de pressão, proporcionadores de espuma, chokes e compressores entram na tubulação sob o mouse, no sentido em que a tubulação foi desenhada. Uma cópia semitransparente do bloco mostra onde o clique o colocaria.

###### Caneta e propriedades

As tubulações são desenhadas com uma caneta: o tipo de tubulação (tubulação de água ou tubulação multifásica), o diâmetro, escolhido entre os diâmetros de parede padrão da ASME B36.10M de DN 15 a DN 600 ou informado como diâmetro interno, o material, a tag da linha e o coeficiente de Hazen-Williams. Um painel à esquerda da janela mostra a caneta quando nada está selecionado e, caso contrário, as propriedades da seleção: a caneta, o comprimento, a direção e a tag de um trecho de tubulação, o tipo, a tag, o comprimento e o sentido do escoamento de um bloco em linha, o tipo e a tag de um item, e a posição de um ponto. Quando o usuário muda o comprimento de um trecho que não faz parte de uma malha, tudo o que está além do trecho se move com a sua extremidade, para que os vértices seguintes permaneçam em esquadro.

###### Atualização da rede

Atualizar o Diagrama 2D (*Update 2D Diagram*) converte o desenho em blocos. Um nó é colocado em cada extremidade, ramificação, item e bloco em linha, e em cada ponto em que a caneta muda; uma tubulação é colocada em cada sequência de trechos entre dois nós, com os seus vértices como a rota. A conversão é incremental, porque cada elemento do desenho guarda o nome do bloco em que se transformou. Os blocos dos elementos novos são criados; os blocos que já existiam recebem a sua geometria, diâmetro, material, tag da linha e posição na planta, e mantêm tudo o mais que o usuário informou neles; as conexões que mudaram são refeitas; e os blocos dos elementos apagados do desenho são removidos depois que o usuário confirma a lista. Uma nova tubulação de água obtém o seu comprimento e a sua variação de elevação da sua rota e conta cada vértice como uma curva de 90°, com $K = 30 f_T$ da Crane TP-410 , somada à resistência dos seus acessórios. Uma tubulação que o desenho não moveu mantém o seu comprimento hidráulico, a sua variação de elevação e as suas curvas, de modo que uma rede posicionada sobre um arranjo em CAD, cujos comprimentos hidráulicos podem diferir das rotas, pode ser estendida no editor sem mudar as tubulações que já tinha. Uma nova tubulação parte do reservatório ou da fonte mais próxima, para que a sua vazão saia positiva. Os novos blocos entram no diagrama no arranjo ortogonal quando o diagrama está vazio, ou como uma planta oblíqua do desenho. Ler a Rede (*Read Network*) faz o contrário: reconstrói o desenho a partir das posições na planta e das rotas da rede depois de mudanças no diagrama, como um único passo que pode ser desfeito.

Um traçado multifásico vira um bloco Tubo (*Pipe*) da rede cujo perfil hidráulico tem uma seção reta por trecho, com o comprimento e a variação de elevação do trecho e os diâmetros da caneta; os vértices vão para as curvas do bloco, que o modelo de gás compressível soma à resistência dos seus acessórios. O perfil também guarda o azimute de cada trecho e o ponto em que o traçado começa, para que Desenhar em 2.5D (*Draw in 2.5D*) no editor de perfil da tubulação e o modelo 3D o desenhem onde a rede o tem. Quando o usuário muda apenas a caneta de um traçado assim, o perfil mantém as seções e os incrementos que o usuário editou, e o editor só o reescreve quando a rota ou o diâmetro mudam. Quando o exemplo da rede de água de combate a incêndio é lido e convertido de volta, a rede mantém todos os blocos, conexões, comprimentos, variações de elevação, diâmetros e acessórios, e é resolvida com as mesmas vazões. A FluentAPI expõe as mesmas operações (`SetPlantPen`, `DrawPlantRun`, `PlacePlantBlock`, `UpdateFromPlantDrawing`, `ReadPlantDrawing` e `RenderPlantView`), e o exemplo `Pipe Network - Plant Designer` foi desenhado com elas.

###### Importação de um isométrico

Importar Isométrico (*Import Isometric*) desenha um isométrico de tubulação no editor. O arquivo é ou uma leitura que CAD \> Importar Isométrico (*CAD Tools \> Import Isometric*) salvou como JSON, ou um PDF ou uma imagem que o Assistente de IA lê pela extensão CAD Tools, trecho por trecho, com a direção, o comprimento e a subida de cada trecho e os acessórios nele. A linha começa no ponto selecionado quando há um ponto selecionado; se não houver, nas coordenadas escritas na folha; e, se a folha também não as tiver, ao lado do desenho no nível de trabalho, e ela se junta ao desenho onde começa ou termina sobre um ponto ou uma tubulação. Quando a folha indica as duas extremidades, o editor avisa se os trechos terminam a mais de 0.1 m das coordenadas finais. As novas tubulações recebem o diâmetro nominal da folha (com o diâmetro externo e a parede, quando ela os indica), o material com uma rugosidade absoluta típica e o seu coeficiente de Hazen-Williams da NFPA 13 para sistemas molhados, e o número da linha como tag da linha. As válvulas gaveta, globo, esfera, borboleta, macho e de retenção de portinhola e os tês (escoamento pela passagem direta) vão para o coeficiente de acessórios do trecho em que ficam, como $K = n f_T$ com os valores da Crane TP-410 , e uma tubulação feita de vários trechos soma os seus coeficientes aos das curvas dos seus vértices. Uma curva no fim do último trecho é contada da mesma forma, enquanto as curvas nos vértices ficam para a conversão. As válvulas de controle viram válvulas em linha no meio do seu trecho, no sentido do escoamento. A importação é um único passo que pode ser desfeito, e o relatório lista as peças que ela não contou (filtros, placas de orifício) para que o usuário possa informar os seus coeficientes. Quando uma linha se estende por várias folhas, o usuário escolhe todas as folhas juntas, ou um PDF com uma página por folha, e o editor as une em uma única linha. As folhas seguem a ordem dos números de folha que os seus carimbos indicam, ou a ordem dada quando as folhas não os indicam, e os seus trechos se encadeiam. O editor avisa quando as folhas têm números de linha ou diâmetros diferentes, quando uma folha não começa onde a anterior termina (quando as duas indicam as suas coordenadas) e quando falta uma folha da linha. A FluentAPI faz o mesmo com `ImportPlantIsometric`.

##### Parâmetros do modelo {#sec:pn_parameters}

###### Configurações do solver







| **Parâmetro**              | **Símbolo**  | **Unidade** | **Padrão**   |
|:---------------------------|:-------------|:------------|:-------------|
| Método do solver           | —            | —           | Newton Nodal |
| Máximo de iterações        | $N_{\max}$ | —           | 1000         |
| Tolerância de convergência | $\epsilon$ | —           | $10^{-4}$  |
| Extrapolação de Richardson | —            | —           | Desativada   |



###### Parâmetros do segmento de tubulação







| **Parâmetro** | **Símbolo** | **Unidade** | **Descrição** |
|:---|:---|:---|:---|
| Diâmetro interno | $D$ | m | Diâmetro de passagem do tubo |
| Comprimento | $L$ | m | Comprimento do segmento |
| Rugosidade da parede | $\varepsilon$ | m | Rugosidade absoluta |
| Ângulo de inclinação | $\theta$ | $^\circ$ | Ângulo em relação à horizontal |
| Temperatura ambiente | $T_{\mathrm{amb}}$ | K | Temperatura do meio externo |
| CTC global | $U_o$ | W m$^{-2}$ K$^{-1}$ | Baseado no diâmetro externo |
| Incrementos por seção | — | — | Células em que o segmento é percorrido |
| Modelo de perda de carga | — | — | BB / LM / PA |
| Correção de Joule-Thomson | — | — | Ativada / Desativada |
| Correção de emulsão | — | — | Ativada / Desativada |
| Máx. de iterações do segmento | — | — | Limite de convergência por tubulação |



###### Abreviaturas:

BB = Beggs & Brill; LM = Lockhart & Martinelli; PA = Petalas & Aziz; CTC = coeficiente de transferência de calor.

##### Resultados informados {#sec:pn_results}

Para cada objeto da rede, o solver informa:







| **Grandeza**                      | **Símbolo**  | **Unidade**        |
|:----------------------------------|:-------------|:-------------------|
| Vazão mássica                     | $\dot{m}$  | kg s$^{-1}$      |
| Vazão molar                       | $\dot{n}$  | mol s$^{-1}$     |
| Vazão volumétrica                 | $\dot{V}$  | m$^3$ s$^{-1}$ |
| Pressão (entrada/saída/média)     | $P$        | Pa                 |
| Temperatura (entrada/saída/média) | $T$        | K                  |
| Queda de pressão                  | $\Delta P$ | Pa                 |
| Variação de temperatura           | $\Delta T$ | K                  |



Para cada nó, o solver também informa os resíduos adimensionais dos balanços de massa, de pressão e de energia ($r_m$, $r_P$, $r_E$) como indicadores de convergência. Em uma solução convergida da rede, os três resíduos ficam abaixo da tolerância especificada $\epsilon$.

##### Relatório da Rede de Tubulações {#sec:pn_report}

O item *Relatório da Rede de Tubulações...* (*Pipe Network Report...*) no topo do menu Ferramentas (*Tools*) do editor da rede abre a janela de relatórios do fluxograma em um relatório chamado *Rede de Tubulações* (*Pipe Network*) seguido da tag do bloco. Se esse relatório ainda não existir, o DWSIM o cria com as seis seções da rede de tubulações e, se ele existir, a janela o seleciona, para que as alterações feitas nele sejam mantidas. O relatório funciona como os outros relatórios do fluxograma: a janela mostra uma prévia das páginas, e *Exportar...* (*Export...*) o grava em PDF, Word (DOCX), Excel (XLSX), HTML, CSV ou texto. No arquivo do Excel, cada tabela e cada gráfico recebe uma aba própria, de modo que os dados da rede podem ir diretamente para uma planilha. As seis seções também estão na lista *Adicionar...* (*Add...*) de todos os relatórios do fluxograma, para que um relatório da simulação possa mostrar as redes de tubulações ao lado do restante da planta. Quando o fluxograma tem mais de uma rede, a opção *Rede de tubulações* (*Pipe network*) de cada seção escolhe uma delas ou todas. O relatório requer uma assinatura Premium ou Premium+ ativa.

- **Resumo da Rede de Tubulações** (*Pipe Network Summary*): o solver, o modelo de escoamento, o status da última solução, os resíduos dos balanços de massa, pressão e energia, o número de blocos de cada tipo e uma tabela das vazões que atravessam a fronteira da rede. Essa tabela agrupa as fontes, os sumidouros e os outros blocos de fronteira por tipo e termina com o total que entra e o total que sai da rede.

- **Diagrama da Rede de Tubulações** (*Pipe Network Diagram*): a imagem do diagrama, ajustada à página. Se a imagem ficar maior quando for girada 90 graus para a esquerda, a seção a gira, e a opção *Girar 90 graus para a esquerda* (*Turn 90 degrees to the left*) pode forçar ou impedir o giro. A opção *Legenda* (*Caption*) escreve um texto abaixo da imagem.

- **Blocos da Rede de Tubulações** (*Pipe Network Blocks*): uma tabela para cada tipo de bloco (fontes, segmentos de tubulação, bombas, válvulas, dispositivos de alívio etc.), com os blocos nas colunas e as suas propriedades nas linhas. A aba *Objetos* (*Objects*) escolhe os blocos, e a aba *Propriedades* (*Properties*) lista as propriedades agrupadas por tipo, para que cada tipo tenha as suas próprias linhas. Se um tipo não tiver uma propriedade marcada, a sua tabela mostra as propriedades padrão, e a opção *Todas as propriedades de cada bloco* (*Every property of each block*) mostra todas elas.

- **Conexões da Rede de Tubulações** (*Pipe Network Connections*): uma linha para cada conexão entre um bloco e um nó, com a vazão mássica, molar e volumétrica, a pressão, a temperatura, a fração mássica de vapor e a densidade da corrente no ponto em que a conexão encontra o seu nó.

- **Perfis da Rede de Tubulações** (*Pipe Network Profiles*): um gráfico para cada segmento de tubulação e variável, ao longo do comprimento do segmento. As variáveis são as mesmas dos gráficos de perfil do editor da rede, incluindo a elevação.

- **Perfis de Caminhos da Rede de Tubulações** (*Pipe Network Path Profiles*): perfis contínuos ao longo de caminhos formados por vários segmentos de tubulação, com uma curva para cada caminho no mesmo gráfico, como nos gráficos de perfil com vários ramos dos simuladores de poços e de dutos. A distância no eixo horizontal vai do início do primeiro segmento ao fim do último.

Como uma rede pode ter centenas de segmentos de tubulação, o relatório padrão da simulação do fluxograma deixa as duas seções de perfis desligadas. Elas ficam ligadas no relatório que o editor da rede abre, e também ficam ligadas quando você as adiciona a um relatório com *Adicionar...*.

###### Caminhos:

Há duas maneiras de informar os caminhos da seção *Perfis de Caminhos da Rede de Tubulações*. Quando a opção *Caminhos* (*Paths*) está vazia, a seção usa os segmentos de tubulação marcados na aba *Objetos*, ou todos eles quando nenhum está marcado, e os encadeia no sentido do escoamento. Ela segue o escoamento de cada segmento pelos nós e pelos blocos que não são tubulações, como bombas, compressores, válvulas e chokes, até chegar ao próximo segmento marcado, de modo que os segmentos de um caminho não precisam se tocar. Um segmento que não tem um segmento marcado a montante inicia um caminho. A opção *Caminhos* também pode listar os caminhos manualmente: as tags dos segmentos vêm na ordem do escoamento, separadas por vírgulas, e um ponto e vírgula separa um caminho do seguinte, como em `FL-W1, SUCTION, EXPORT; FL-W2, SUCTION, EXPORT`. Se uma tag não estiver na rede, ou se um segmento ainda não tiver resultados, o relatório o deixa de fora e escreve um aviso. A seção começa com uma tabela dos caminhos, com os seus segmentos e o comprimento total, e depois desenha um gráfico para cada variável marcada. A opção *Tabela dos pontos abaixo de cada gráfico* (*Table of the points under each chart*) adiciona os valores de cada curva abaixo do seu gráfico, e *Tamanho do gráfico* (*Chart size*) define o tamanho dos gráficos na página.

##### Hipóteses e limitações

1.  **Estado estacionário ou quase estacionário**: o modelo não resolve o comportamento transiente, como ondas de pressão, golpe de aríete ou formação de golfadas. Todas as vazões e pressões representam condições de estado estacionário médias no tempo. Em uma simulação dinâmica, a rede ainda é resolvida em estado estacionário a cada passo, com as condições de contorno daquele instante ([Modo dinâmico](#sec:pn_dynamic)); o que muda com o tempo são os contornos e as posições dos atuadores, e não o estado do fluido na linha.

2.  **Escoamento unidimensional**: cada segmento de tubulação é tratado como um elemento 1-D de escoamento pistonado. Os gradientes radiais de temperatura e de concentração na seção transversal da tubulação são desprezados.

3.  **Mistura homogênea nas tubulações**: a menos que uma correlação bifásica rigorosa seja selecionada, as duas fases são tratadas como uma mistura homogênea para a avaliação das propriedades. O escorregamento entre as fases é capturado pelas correlações de holdup dos métodos de Beggs–Brill e de Lockhart–Martinelli.

4.  **Sem condensação ou vaporização ao longo das tubulações por padrão**: a mudança de fase dentro de uma tubulação só é considerada quando a opção de flash de equilíbrio por segmento está ativada. Sem ela, a composição global da corrente que entra em cada segmento é considerada constante.

5.  **Mistura instantânea nos nós**: supõe-se que as correntes que se misturam em um nó de junção atingem o equilíbrio termodinâmico instantaneamente. A separação de fases nos nós não é modelada; use um objeto *Separador* (*Separator*) para isso.

6.  **Bomba/compressor/válvula adiabáticos por padrão**: os efeitos térmicos nos elementos de bomba, compressor e válvula seguem as hipóteses padrão das operações unitárias base do DWSIM.

7.  **Composição única em toda a rede**: a rede ainda não suporta reações. As mudanças de composição surgem apenas do equilíbrio de fases em separadores ou em tubulações com o flash de equilíbrio ativado.

8.  **Discretização espacial**: o percurso incremental ao longo de uma tubulação é de primeira ordem, então o número de incrementos em que um segmento é dividido é um ajuste de precisão, e não apenas uma resolução de relatório. No escoamento multifásico, a vazão calculada pode mudar alguns por cento entre uma discretização grossa e uma convergida, o que, em uma rede assim, é um erro maior que qualquer uma das tolerâncias numéricas. Refine um segmento até que a resposta pare de mudar, ou ative a extrapolação de Richardson descrita na [Solver da rede](#sec:solver). Uma linha de líquido monofásico não é afetada, porque o seu gradiente é essencialmente constante ao longo da tubulação.

9.  **Faixa das correlações de queda de pressão**: as correlações empíricas (Beggs–Brill, Lockhart–Martinelli) foram desenvolvidas a partir de conjuntos de dados em faixas específicas de pressão, velocidade e propriedades do fluido. A extrapolação além dessas faixas pode reduzir a precisão. O modelo mecanístico de Petalas–Aziz geralmente tem aplicabilidade mais ampla.

##### Procedimento de solução numérica

1.  Analisar a topologia da rede: identificar todos os objetos, conexões, fontes, sumidouros e nós.

2.  Verificar os graus de liberdade: comparar o número de condições de contorno independentes com o de pressões e vazões desconhecidas.

3.  Inicializar todas as condições internas das correntes, propagando os valores de contorno das fontes pela rede.

4.  Formular o vetor de variáveis de decisão $\mathbf{x}$ com as pressões e/ou vazões das fontes transformadas por logaritmo ([64](#eq:log_transform)).

5.  A cada iteração do solver:

    1.  Recuperar os valores físicos $v_i = s_i\,e^{x_i}$.

    2.  Atribuir os valores recuperados às correntes de fonte correspondentes.

    3.  Calcular sequencialmente todos os blocos da rede: tubulações, bombas, compressores, válvulas, separadores.

    4.  Montar os resíduos dos nós $r_{m,k}$, $r_{P,k}$, $r_{E,k}$ ([50](#eq:mass_balance)–[52](#eq:energy_balance)).

    5.  Avaliar a função objetivo $F(\mathbf{x})$ ([65](#eq:objective)).

6.  Continuar até que $F < \epsilon^2$ ou até que o número máximo de iterações $N_{\max}$ seja atingido.

7.  Atualizar os resultados de todos os objetos da rede e informar o estado da convergência.

##### Fluxo de trabalho típico

1.  Abra um fluxograma do DWSIM novo ou existente e adicione o bloco *Rede de Tubulações* (*Pipe Network*) da paleta de operações unitárias.

2.  Clique duas vezes no bloco para abrir o editor de canvas da rede.

3.  Arraste objetos *Fonte* (*Source*) e *Sumidouro* para o canvas e especifique as suas condições de contorno (pressão, vazão e composição). A composição das correntes é herdada das correntes de matéria do DWSIM conectadas.

4.  Adicione *Tubo* (*Pipe*), *Nó* (*Node*), *Bomba* (*Pump*) e outros objetos conforme necessário para montar a topologia da rede. Conecte os objetos desenhando ligações entre as portas de entrada e de saída.

5.  Para cada segmento de tubulação, especifique a geometria (diâmetro, comprimento, rugosidade, ângulo), as condições térmicas (temperatura ambiente, coeficiente global de transferência de calor) e a correlação de perda de carga preferida.

6.  Selecione o método do solucionador e as configurações de convergência na aba **Solver**.

7.  Volte ao fluxograma principal e execute a simulação. O solucionador itera até que a função objetivo fique abaixo da tolerância de convergência ou que o limite de iterações seja atingido.

8.  Inspecione os resultados abrindo o editor da rede: cada objeto exibe os seus resultados de pressão, temperatura e vazão, e os nós mostram os seus resíduos de balanço como indicadores de convergência.

9.  Para uma rede de flare, siga a Seção [Redes de flare e de alívio](#sec:pn_flare): use *Avaliar Rede de Flare Existente (Avaliação)* (*Rate Existing Flare Network (Rating)*) para verificar uma rede que já está construída, ou *Dimensionar a Rede de Flare* para encontrar os diâmetros de uma rede nova.

10. Para levar a rede convergida a uma execução dinâmica, defina as correntes de contorno com uma especificação de vazão, dê aos blocos atuados uma constante de tempo nos seus editores, revise a aba **Dynamics** do editor da rede e conduza-a pelo Gerenciador de Dinâmica (*Dynamics Manager*) do fluxograma ([Modo dinâmico](#sec:pn_dynamic)).

#### Orifício de restrição {#sec:restriction_orifice}

##### Visão geral

A operação unitária **Restriction Orifice** modela uma placa de orifício concêntrica de borda viva instalada em uma tubulação de gás. O bloco serve a dois propósitos ao mesmo tempo: atua como um *elemento de restrição de escoamento*, impondo uma queda de pressão permanente especificada pelo usuário à parte da corrente que passa pelo orifício, e como um *divisor de vazão*, enviando a fração restante da vazão de entrada para uma saída de bypass na pressão de entrada original.

O coeficiente de descarga segue a norma **ISO 5167-2** para placas de orifício concêntricas com tomadas de canto . Um fator de expansão por compressibilidade $Y$ leva em conta as variações da massa específica do gás através do orifício. Dois modos de operação estão disponíveis: o *modo de dimensionamento* (calcula o diâmetro do orifício para uma vazão alvo) e o *modo de operação* (calcula a vazão real através de um orifício conhecido).

##### Topologia das correntes







| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Porta de Entrada 1 | Entrada (matéria) | Corrente de gás a montante, a $P_1$, $T_1$ |
| Porta de Saída 1 | Saída (matéria) | Corrente que passa pelo orifício, a $P_2 = P_1 - \Delta P_{\mathrm{perm}}$ |
| Porta de Saída 2 | Saída (matéria) | Corrente de bypass, a $P_1$ |



A corrente de entrada deve ser 100 % vapor. As duas correntes de saída herdam a composição e a temperatura da entrada; apenas a vazão mássica e a pressão da Saída 1 são modificadas.

##### Modos de cálculo

1.  **Modo de dimensionamento** (`SizingMode = True`): o usuário especifica o diâmetro interno da tubulação $D$, a queda de pressão permanente $\Delta P_{\mathrm{perm}}$ e a vazão mássica *alvo* $\dot{m}_{\mathrm{spec}}$; o modelo itera para encontrar o diâmetro de orifício requerido $d_o$.

2.  **Modo de operação** (`SizingMode = False`): o usuário especifica $D$, $\Delta P_{\mathrm{perm}}$ e o diâmetro do orifício $d_o$; o modelo itera para encontrar a vazão volumétrica real $Q$ (e, portanto, a vazão mássica $\dot{m}$) através do orifício.

##### Geometria do orifício

A razão de diâmetros (razão beta) é


<a id="eq:ro_beta"></a>

\[
\beta = \frac{d_o}{D}\tag{80}
\]


e a área da seção transversal do orifício é


<a id="eq:ro_area"></a>

\[
A_o = \frac{\pi d_o^2}{4}\tag{81}
\]


##### Relações de pressão

O usuário especifica a queda de pressão *permanente* (irrecuperável) $\Delta P_{\mathrm{perm}}$. A pressão diferencial entre as tomadas do orifício, $\Delta P_o$, se relaciona com a perda permanente por


<a id="eq:ro_dp"></a>

\[
\Delta P_o = \frac{\Delta P_{\mathrm{perm}}}{1 - \beta^2}\tag{82}
\]


A pressão a jusante na Saída 1 é


<a id="eq:ro_P2"></a>

\[
P_2 = P_1 - \Delta P_{\mathrm{perm}}\tag{83}
\]


e a razão de pressões usada no cálculo do fator de expansão é


<a id="eq:ro_Pi"></a>

\[
\Pi = \frac{P_2}{P_1}\tag{84}
\]


##### Número de Reynolds do orifício

O número de Reynolds se baseia no diâmetro do orifício e nas condições locais do escoamento:


<a id="eq:ro_Re"></a>

\[
Re = \frac{\dot{m}\,d_o}{A_o\,\mu}\tag{85}
\]


onde $\mu$ (Pa s) é a viscosidade dinâmica da fase gasosa avaliada nas condições de entrada.

##### Coeficiente de descarga (ISO 5167-2, tomadas de canto)

O coeficiente de descarga $C$ é calculado pela correlação da ISO 5167-2 para **tomadas de canto** ($L_1 = L_2 = 0$) . Primeiro, avalia-se o parâmetro auxiliar de rugosidade:


<a id="eq:ro_A1"></a>

\[
A_1 = \left(\frac{19000\,\beta}{Re}\right)^{0.8}\tag{86}
\]


As três parcelas aditivas de $C$ são:

###### Termo base $c_1$



<a id="eq:ro_c1"></a>

\[
c_1 = 0.5961
        + 0.0261\beta^2
        - 0.216\beta^8
        + 0.000521\!\left(\frac{10^6\beta}{Re}\right)^{\!0.7}
        + \left(0.0188 + 0.0063 A_1\right)\beta^{3.5}
          \left(\frac{10^6}{Re}\right)^{\!0.3}\tag{87}
\]


###### Termo de recuperação de pressão das tomadas de canto $c_2$

Para tomadas de canto, os coeficientes de posição das tomadas da ISO 5167-2 valem zero, o que dá


<a id="eq:ro_c2"></a>

\[
c_2 = (0.043 + 0.080 - 0.123)(1 - 0.11 A_1)
          \frac{\beta^4}{1-\beta^4} = 0\tag{88}
\]


###### Correção para orifícios pequenos $c_3$



<a id="eq:ro_c3"></a>

\[
c_3 = \begin{cases}
        0.011(0.75 - \beta)
        \!\left(2.8 - \dfrac{d_o\,[\text{mm}]}{25.4}\right) &
        d_o < 71.12\ \text{mm} \\[8pt]
        0 & d_o \geq 71.12\ \text{mm}
    \end{cases}\tag{89}
\]


###### Coeficiente de descarga combinado



<a id="eq:ro_C"></a>

\[
C = c_1 + c_2 + c_3 = c_1 + c_3\tag{90}
\]


Os valores típicos ficam na faixa $0.60 < C < 0.75$ para $0.10 < \beta < 0.75$ e $Re > 5\times10^3$.

##### Fator de expansão (ISO 5167-2)

O fator de expansão $Y$ corrige a redução da massa específica do gás à medida que ele acelera através do orifício . Duas subcorrelações são usadas, conforme a razão de pressões $\Pi$:

###### Escoamento subsônico ($\Pi \geq 0.63$) {#escoamento-subsônico-pi-geq-0.63}



<a id="eq:ro_Y_sub"></a>

\[
Y = 1 - \frac{1-\Pi}{\kappa}\left(0.41 + 0.35\beta^4\right)\tag{91}
\]


###### Queda de pressão alta ($\Pi < 0.63$) {#queda-de-pressão-alta-pi-0.63}



<a id="eq:ro_Y_hi"></a>

\[
Y = 1 - \frac{0.4604}{\kappa}
          - \frac{0.413}{\kappa}\beta^4
          + \left(0.49 + 0.45\beta^4\right)\frac{\Pi}{\kappa}\tag{92}
\]


Nas duas equações, $\kappa = C_p/C_v$ é o expoente isentrópico do gás avaliado nas condições de entrada. Para um fluido incompressível, $Y \to 1$.

##### Equação fundamental do escoamento

Quando todos os fatores são combinados, a vazão volumétrica através do orifício é


<a id="eq:ro_Q"></a>

\[
Q = A_o\,C\,Y\,\sqrt{\frac{2\,\Delta P_o}{\rho_1}}\tag{93}
\]


e a vazão mássica correspondente é


<a id="eq:ro_mdot"></a>

\[
\dot{m} = \rho_1\,Q\tag{94}
\]


onde $\rho_1$ (kg m$^{-3}$) é a massa específica da fase gasosa na entrada.

##### Procedimento iterativo de solução

Como $C$ depende de $Re$ e $Re$ depende de $\dot{m}$ (ou de $d_o$), o sistema é resolvido por iteração de ponto fixo.

###### Modo de dimensionamento

Quando a [93](#eq:ro_Q) é rearranjada para $d_o$, obtém-se a atualização da iteração:


<a id="eq:ro_iter_sizing"></a>

\[
d_o^{(k+1)} = \left[
        \frac{4Q_{\mathrm{spec}}}{\pi\,C^{(k)}\,Y^{(k)}}
        \sqrt{\frac{\rho_1}{2\,\Delta P_o^{(k)}}}
    \right]^{1/2}\tag{95}
\]


onde $Q_{\mathrm{spec}} = \dot{m}_{\mathrm{spec}}/\rho_1$.

###### Modo de operação

Quando o $d_o$ fixo é substituído diretamente na [93](#eq:ro_Q), obtém-se a atualização:


<a id="eq:ro_iter_op"></a>

\[
Q^{(k+1)} = A_o\,C^{(k)}\,Y^{(k)}
                \sqrt{\frac{2\,\Delta P_o}{\rho_1}}\tag{96}
\]


###### Convergência

Os dois modos iteram até que a variação absoluta da variável principal fique abaixo de $10^{-8}$ (m para $d_o$; m$^3$ s$^{-1}$ para $Q$):


<a id="eq:ro_conv"></a>

\[
\left|x^{(k+1)} - x^{(k)}\right| < 10^{-8}\tag{97}
\]


A iteração é limitada a 100 passos; a convergência normalmente é atingida em 5–15 iterações.

##### Atribuição das correntes de saída

Depois da convergência, as duas correntes de saída são definidas da seguinte forma:







| **Propriedade** | **Saída 1 (pelo orifício)** | **Saída 2 (bypass)** |
|:---|:---|:---|
| Vazão mássica | $\dot{m}$ | $\dot{m}_{\mathrm{in}} - \dot{m}$ |
| Pressão | $P_2 = P_1 - \Delta P_{\mathrm{perm}}$ | $P_1$ |
| Temperatura | $T_1$ (adiabática) | $T_1$ |
| Composição | Igual à da entrada | Igual à da entrada |
| Especificação do flash | Pressão & entalpia | — |



Uma restrição física impõe $\dot{m} \le \dot{m}_{\mathrm{in}}$; uma exceção é lançada se a vazão calculada ou especificada exceder a da entrada.

##### Parâmetros do modelo {#parâmetros-do-modelo}







| **Parâmetro** | **Símbolo** | **Unidade** | **Padrão** |
|:---|:---|:---|:---|
| Diâmetro interno da tubulação | $D$ | m | 0.0254 |
| Queda de pressão permanente | $\Delta P_{\mathrm{perm}}$ | Pa | 0 |
| Diâmetro do orifício | $d_o$ | m | 0.005 |
| Vazão mássica alvo (dimensionamento) | $\dot{m}_{\mathrm{spec}}$ | kg s$^{-1}$ | 0 |
| Modo de dimensionamento | — | — | Ativado |



##### Resultados informados {#resultados-informados}







| **Grandeza**                           | **Símbolo**       | **Unidade**   |
|:---------------------------------------|:------------------|:--------------|
| Razão beta                             | $\beta$         | —             |
| Área do orifício                       | $A_o$           | m$^2$       |
| Número de Reynolds                     | $Re$            | —             |
| Coeficiente de descarga                | $C$             | —             |
| Fator de expansão                      | $Y$             | —             |
| Queda de pressão no orifício           | $\Delta P_o$    | Pa            |
| Razão de pressões                      | $\Pi = P_2/P_1$ | —             |
| Diâmetro do orifício (dimensionamento) | $d_o$           | m             |
| Vazão mássica (operação)               | $\dot{m}$       | kg s$^{-1}$ |



##### Hipóteses e limitações

1.  **Somente fase gasosa**: a corrente de entrada deve ser 100 % vapor. As correntes líquidas ou bifásicas são rejeitadas com uma mensagem de erro.

2.  **Tomadas de canto**: o coeficiente de descarga é avaliado para a geometria de tomadas de canto ($L_1 = L_2 = 0$). O termo de recuperação de pressão $c_2$ se anula identicamente nessa configuração ([88](#eq:ro_c2)).

3.  **Faixa de aplicabilidade da ISO 5167**: a correlação é validada para $0.10 < \beta < 0.75$ e $Re > 4000$ (escoamento turbulento). Os resultados fora dessas faixas não são confiáveis.

4.  **Escoamento subsônico**: o modelo não representa o limite de escoamento bloqueado (sônico). As correlações do fator de expansão supõem $\Pi > 0$; para quedas de pressão muito altas ($\Pi \to 0$), o modelo pode não convergir ou pode produzir resultados sem significado físico.

5.  **Adiabático, sem correção de Joule-Thomson**: a temperatura de saída é igual à temperatura de entrada. A queda de temperatura isentrópica através do orifício não é calculada.

6.  **Propriedades de entrada constantes**: a massa específica $\rho_1$, a viscosidade $\mu$ e o expoente isentrópico $\kappa$ são avaliados uma vez nas condições de entrada e mantidos fixos durante a iteração.

7.  **Sem efeitos de comprimento de aleta ou de descarga**: o modelo se aplica estritamente a uma placa fina de borda viva. Bocais, elementos venturi ou orifícios de furo longo requerem coeficientes diferentes.

8.  **Supõe-se tubulação horizontal**: a correção da carga gravitacional não é aplicada.

9.  **Requisito Premium**: a rotina de cálculo requer uma assinatura ativa do DWSIM Premium Supporter.

##### Fluxo de trabalho típico

1.  Conecte uma corrente de matéria gasosa à **Porta de Entrada 1** (*Inlet Port 1*) e duas correntes de matéria à **Porta de Saída 1** (*Outlet Port 1*, escoamento restrito) e à **Porta de Saída 2** (bypass).

2.  Na aba **Parâmetros** (*Parameters*), informe o diâmetro interno da tubulação e a queda de pressão permanente.

3.  *Modo de dimensionamento*: ative *Modo de Dimensionamento* (*Sizing Mode*), informe a vazão mássica desejada e execute a simulação. Leia nos resultados o diâmetro do orifício calculado.

4.  *Modo de operação*: desative *Modo de Dimensionamento*, informe o diâmetro do orifício obtido na etapa de projeto e execute a simulação. Leia a vazão real através do orifício e a vazão de bypass nas correntes de saída.

5.  Verifique se $\beta$ fica na faixa 0.10–0.75 e se $Re > 4000$ no painel de resultados; ajuste a geometria se necessário.

#### Trocador de Calor Avançado {#sec:ahx}

##### Visão geral

O **Trocador de Calor Avançado** (*Advanced Heat Exchanger*) é um modelo rigoroso de trocador de calor casco e tubo que faz a integração incremental (zona a zona) da transferência de calor e da queda de pressão ao longo do comprimento do trocador. Ao contrário do trocador de calor padrão do DWSIM, esta operação unitária avalia as propriedades termofísicas locais em cada incremento de integração, trata as mudanças de fase (condensação e vaporização) tanto no lado do casco quanto no lado dos tubos e usa o método de Bell–Delaware completo  para os cálculos térmicos e hidráulicos do lado do casco.

Quatro modos de cálculo estão disponíveis:

- **Avaliação** (*Rating*): calcula a carga térmica, as temperaturas de saída e as quedas de pressão a partir de uma geometria totalmente especificada.

- **Projeto** (*Design*): dimensiona o trocador (número de tubos e diâmetro do casco) para atingir uma temperatura de saída especificada.

- **Simulação** (*Simulation*): usa um coeficiente global $U$ fornecido pelo usuário para calcular a carga térmica e as temperaturas de saída.

- **Fator de Incrustação** (*Fouling Factor*): recalcula a resistência global de incrustação a partir das temperaturas de entrada e de saída conhecidas.

##### Topologia das correntes







| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Entrada do lado quente | Entrada (matéria) | Corrente de entrada do lado quente |
| Entrada do lado frio | Entrada (matéria) | Corrente de entrada do lado frio |
| Saída do lado quente | Saída (matéria) | Corrente de saída do lado quente |
| Saída do lado frio | Saída (matéria) | Corrente de saída do lado frio |



Qualquer um dos fluidos pode ser atribuído ao lado do casco ou ao lado dos tubos pelas configurações `Shell_Fluid` e `Tube_Fluid`.

##### Geometria {#sec:ahx:geometry}

A geometria do trocador é definida pela classe de dados `STHXPropertiesAdvanced`. As principais entradas do usuário são:

###### Parâmetros do casco

Diâmetro interno do casco $D_s$ (mm), número de passes no casco, número de cascos em série, designação TEMA do tipo de casco, tipo de chicana (segmentada simples, segmentada dupla ou sem tubos na janela), corte da chicana $B_c$ (%), espaçamento central das chicanas $L_b$ (m), espaçamentos das chicanas de entrada e de saída $L_{bi}$ e $L_{bo}$ (m), folga diametral entre casco e chicana $D_{sb}$ (mm), número de pares de tiras de selagem $N_{ss}$ e fator de incrustação do lado do casco $R_{f,s}$ (m$^2$ K/W).

###### Parâmetros dos tubos

Diâmetro externo do tubo $d_o$ (mm), diâmetro interno $d_i$ (mm), comprimento dos tubos $L_t$ (m), número de tubos $N_t$, passes nos tubos $N_{tp}$, passo dos tubos $P_t$ (mm), arranjo dos tubos (30° triangular, 90° quadrado, 60° triangular rotacionado ou 45° quadrado rotacionado), condutividade térmica da parede do tubo $k_w$ (W/m K), rugosidade interna $\varepsilon$ (mm), folga entre tubo e chicana $d_{tb}$ (mm) e fator de incrustação do lado dos tubos $R_{f,t}$ (m$^2$ K/W).

###### Parâmetros dos bocais

Diâmetros internos dos bocais de entrada/saída do lado do casco e de entrada/saída do lado dos tubos (mm).

###### Grandezas derivadas

As seguintes grandezas intermediárias são calculadas uma vez a partir das entradas do usuário :


<a id="eq:ahx:Dotl"></a><a id="eq:ahx:Dctl"></a><a id="eq:ahx:Nb"></a><a id="eq:ahx:Sm"></a><a id="eq:ahx:Asb"></a><a id="eq:ahx:Atb"></a>

\[
\begin{align}
  D_\mathit{otl}  &= D_s - D_{sb},                              \tag{98} \\
  D_\mathit{ctl}  &= D_\mathit{otl} - d_o,                      \tag{99} \\
  N_b              &= \left\lfloor\frac{L_t - L_{bi} - L_{bo}}{L_b}\right\rfloor + 1,  \tag{100} \\
  S_m              &= L_b\left(D_s - D_\mathit{otl} + D_\mathit{ctl}\,\frac{P_t' - d_o}{P_t'}\right),  \tag{101} \\
  A_\mathit{sb}    &= \pi\,D_s\,\frac{D_{sb}}{2}\,(1 - B_c),   \tag{102} \\
  A_\mathit{tb}    &= \frac{\pi}{4}\bigl[(d_o + d_{tb})^2 - d_o^2\bigr]\,N_t\,(1-F_w),  \tag{103}
\end{align}
\]


onde $P_t'$ é o passo efetivo (ajustado para arranjos rotacionados), $F_w$ é a fração de tubos na zona da janela e $S_m$ é a área de escoamento cruzado na linha de centro do feixe.

A área externa total de transferência de calor é:


<a id="eq:ahx:area"></a>

\[
A = N_t\,\pi\,d_o\,L_t.\tag{104}
\]


##### Integração incremental (modo Avaliação) {#sec:ahx:rating}

O trocador é dividido em $N$ incrementos de mesma área. Em cada incremento $k$, as propriedades termofísicas locais (massa específica, viscosidade, condutividade térmica, capacidade calorífica, fração de vapor) são avaliadas por um flash pressão–temperatura nas condições locais. A carga térmica local é:


<a id="eq:ahx:dQ"></a>

\[
\delta Q_k = U_k\,\delta A\,\Delta T_k,\tag{105}
\]


onde $U_k$ é o coeficiente global local, $\delta A = A/N$ é a área do incremento e $\Delta T_k = T_{h,k} - T_{c,k}$ é a diferença de temperatura local.

Depois de cada incremento, as novas entalpias são:


<a id="eq:ahx:Hh"></a><a id="eq:ahx:Hc"></a>

\[
\begin{align}
  H_{h,k+1} &= H_{h,k} - \frac{\delta Q_k}{\dot{m}_h}, \tag{106} \\
  H_{c,k+1} &= H_{c,k} + \frac{\delta Q_k}{\dot{m}_c}, \tag{107}
\end{align}
\]


e as temperaturas locais são recuperadas por um flash pressão–entalpia. A iteração é repetida até que a carga térmica total $Q = \sum_k \delta Q_k$ convirja.

##### Transferência de calor no lado do casco (método de Bell–Delaware) {#sec:ahx:belldelaware}

###### Coeficiente ideal de escoamento cruzado

O coeficiente de transferência de calor ideal (não corrigido) do lado do casco é calculado pela correlação do fator $j$ de Taborek :


<a id="eq:ahx:hid"></a>

\[
h_\mathit{id} = j_i\,\frac{c_p\,G_s}{\Pr^{2/3}}
                  \left(\frac{\mu}{\mu_w}\right)^{0.14},\tag{108}
\]


onde $G_s = \dot{m}_s / S_m$ é a velocidade mássica no lado do casco, $\Pr$ é o número de Prandtl, $\mu/\mu_w$ é a correção de viscosidade, e o fator $j$ é:


<a id="eq:ahx:ji"></a>

\[
j_i = a_1\left(\frac{1.33}{P_t/d_o}\right)^{a}\,\Re_s^{a_2},
  \qquad
  a = \frac{a_3}{1 + 0.14\,\Re_s^{a_4}},\tag{109}
\]


com as constantes $a_1$–$a_4$ tabeladas por Taborek para cada arranjo de tubos e faixa de número de Reynolds ($\Re_s = d_o\,G_s/\mu$).

###### Fatores de correção

O coeficiente real do lado do casco é:


<a id="eq:ahx:hs"></a>

\[
h_s = h_\mathit{id}\,J_c\,J_l\,J_b\,J_s\,J_r,\tag{110}
\]


onde os cinco fatores de correção de Bell–Delaware levam em conta os seguintes efeitos:







| **Fator** | **Descrição** |
|:---|:---|
| $J_c = 0.55 + 0.72\,F_c$ | Correção do corte da chicana; $F_c$ é a fração de tubos na zona de escoamento cruzado. |
| $J_l$ | Correção dos vazamentos nas chicanas, para as correntes das folgas entre casco e chicana ($A_{sb}$) e entre tubo e chicana ($A_{tb}$). |
| $J_b = \exp\!\bigl[-C_{bh}\,F_{sbp}\,(1 - (2N_{ss}/N_{cl})^{1/3})\bigr]$ | Correção do bypass do feixe; $C_{bh} = 1.35$ (laminar) ou $1.25$ (turbulento); $F_{sbp}$ é a fração de bypass; $N_{ss}$ é o número de pares de tiras de selagem. |
| $J_s$ | Correção do espaçamento desigual das chicanas, para os espaçamentos de entrada/saída vs. o central. |
| $J_r$ | Correção para escoamento laminar ($\Re_s < 100$), para gradientes adversos de temperatura. |



##### Transferência de calor no lado dos tubos {#sec:ahx:tubeside}

O coeficiente monofásico do lado dos tubos é calculado pela correlação de Gnielinski  no regime turbulento ($\Re \geq 10\,000$), pela correlação de Sieder–Tate  no regime laminar ($\Re \leq 2300$) e por interpolação linear na zona de transição:

###### Gnielinski (turbulento)



<a id="eq:ahx:gnielinski"></a>

\[
\Nu = \frac{(f/8)\,(\Re - 1000)\,\Pr}
             {1 + 12.7\,\sqrt{f/8}\,(\Pr^{2/3} - 1)}
       \left(\frac{\mu}{\mu_w}\right)^{0.14},\tag{111}
\]


onde $f = (0.79\ln\Re - 1.64)^{-2}$ é o fator de atrito de Petukhov.

###### Sieder–Tate (laminar)



<a id="eq:ahx:sieder"></a>

\[
\Nu = \max\!\left(3.66,\; 1.86\,\Gz^{1/3}\left(\frac{\mu}{\mu_w}\right)^{0.14}\right),\tag{112}
\]


onde $\Gz = \Re\,\Pr\,(d_i/L_t)$ é o número de Graetz.

##### Correlações bifásicas {#sec:ahx:twophase}

###### Detecção do regime de escoamento

Em cada incremento de integração, as frações de vapor locais dos dois lados são comparadas com as do incremento anterior para classificar o regime de escoamento como líquido monofásico, vapor monofásico, condensação, vaporização ou bifásico (título inalterado). A correlação bifásica adequada é então selecionada.

###### Parâmetro de Lockhart–Martinelli

O parâmetro de Martinelli turbulento–turbulento é usado por várias correlações:


<a id="eq:ahx:Xtt"></a>

\[
X_\mathit{tt} = \left(\frac{1-x}{x}\right)^{0.9}
                  \left(\frac{\rho_V}{\rho_L}\right)^{0.5}
                  \left(\frac{\mu_L}{\mu_V}\right)^{0.1},\tag{113}
\]


onde $x$ é o título de vapor local.

###### Condensação no lado do casco

O coeficiente de condensação no lado do casco é tomado como o maior entre uma contribuição controlada pela gravidade (filme de Nusselt) e uma contribuição controlada pelo cisalhamento (McNaught/Boyko–Kruzhilin) :


<a id="eq:ahx:nusselt_cond"></a><a id="eq:ahx:mcnaught"></a>

\[
\begin{align}
  h_\mathrm{grav} &= 0.725\left[\frac{\rho_L(\rho_L - \rho_V)\,g\,h_{fg}\,k_L^3}
                     {N_r\,\mu_L\,d_o\,\Delta T_\mathrm{film}}\right]^{0.25},
                     \tag{114} \\
  h_\mathrm{shear} &= h_{L}\sqrt{\frac{\rho_L}{\rho_\mathit{TP}}},
                     \tag{115}
\end{align}
\]


onde $N_r$ é o número de fileiras de tubos, $h_{fg}$ é o calor latente e $\rho_\mathit{TP}$ é a massa específica da mistura bifásica.

###### Condensação no lado dos tubos (Shah)

A correlação de condensação de Shah  modifica o coeficiente da fase líquida sozinha:


<a id="eq:ahx:shah_cond"></a>

\[
h_\mathrm{cond} = h_L\left(0.55 + \frac{2.09}{X_\mathit{tt}^{0.38}}\right).\tag{116}
\]


###### Vaporização no lado do casco (Chen)

A ebulição no lado do casco usa a superposição de Chen  entre a ebulição nucleada em piscina (correlação de Mostinski ) e o aumento por convecção forçada:


<a id="eq:ahx:chen_shell"></a>

\[
h_\mathrm{boil} = S\,h_\mathit{nb} + F\,h_L,\tag{117}
\]


onde $h_\mathit{nb}$ é o coeficiente de ebulição nucleada de Mostinski:


<a id="eq:ahx:mostinski"></a>

\[
h_\mathit{nb} = 0.00417\,P_c^{0.69}\,q^{0.7}\,F_P,
  \qquad
  F_P = 1.8\,P_r^{0.17} + 4\,P_r^{1.2} + 10\,P_r^{10},\tag{118}
\]


e o fator de aumento de Chen $F$ e o fator de supressão $S$ são:


<a id="eq:ahx:chen_F"></a><a id="eq:ahx:chen_S"></a>

\[
\begin{align}
  F &= \max\!\left(1,\; 2.35\,(1/X_\mathit{tt} + 0.213)^{0.736}\right),
      \tag{119} \\
  S &= \frac{1}{1 + 2.53 \times 10^{-6}\,\Re_\mathit{TP}^{1.17}},
      \quad \Re_\mathit{TP} = \Re_L\,F^{1.25}.
      \tag{120}
\end{align}
\]


###### Vaporização no lado dos tubos (Chen/Forster–Zuber)

A ebulição em escoamento no lado dos tubos usa a correlação completa de Chen  com o coeficiente de ebulição nucleada de Forster–Zuber:


<a id="eq:ahx:forster_zuber"></a>

\[
h_\mathit{FZ} = 0.00122\,
      \frac{k_L^{0.79}\,c_{p,L}^{0.45}\,\rho_L^{0.49}}
           {\sigma^{0.5}\,\mu_L^{0.29}\,h_{fg}^{0.24}\,\rho_V^{0.24}}
      \,\Delta T_\mathrm{sat}^{0.24}\,\Delta P_\mathrm{sat}^{0.75},\tag{121}
\]


e $h_\mathrm{boil} = S\,h_\mathit{FZ} + F\,h_L$, com os mesmos fatores $F$ e $S$ descritos acima.

###### Fluxo de calor crítico

O fluxo de calor máximo (crítico) é verificado com a correlação de Zuber :


<a id="eq:ahx:zuber"></a>

\[
q_\mathrm{max} = 0.149\,h_{fg}\,\rho_V
      \left[\frac{\sigma\,g\,(\rho_L - \rho_V)}{\rho_V^2}\right]^{0.25}
      \!\cdot f_b,\tag{122}
\]


onde $f_b \approx 0.5$ é um fator de correção para o feixe.

##### Coeficiente global de transferência de calor {#sec:ahx:overallU}

O coeficiente global local baseado na área externa dos tubos é:


<a id="eq:ahx:overallU"></a>

\[
\frac{1}{U} = \frac{1}{h_s} + R_{f,s}
                + \frac{d_o\,\ln(d_o/d_i)}{2\,k_w}
                + \frac{d_o}{d_i}\,R_{f,t}
                + \frac{d_o}{d_i}\,\frac{1}{h_t},\tag{123}
\]


onde $h_s$ e $h_t$ são os coeficientes do lado do casco e do lado dos tubos, $k_w$ é a condutividade térmica da parede do tubo, e $R_{f,s}$ e $R_{f,t}$ são as resistências de incrustação do lado do casco e do lado dos tubos.

##### LMTD e fator de correção F {#sec:ahx:lmtd}

A média logarítmica das diferenças de temperatura (LMTD) para escoamento em contracorrente é:


<a id="eq:ahx:lmtd"></a>

\[
\Delta T_\mathrm{lm} = \frac{(T_{h,\mathrm{in}} - T_{c,\mathrm{out}})
                               - (T_{h,\mathrm{out}} - T_{c,\mathrm{in}})}
                              {\ln\!\dfrac{T_{h,\mathrm{in}} - T_{c,\mathrm{out}}}
                                          {T_{h,\mathrm{out}} - T_{c,\mathrm{in}}}}.\tag{124}
\]


Para configurações com múltiplos passes, o fator de correção da LMTD $F$ é calculado pelo método $P$–$R$ para um trocador casco e tubo 1–$N$:


<a id="eq:ahx:PR"></a>

\[
P = \frac{T_{c,\mathrm{out}} - T_{c,\mathrm{in}}}
           {T_{h,\mathrm{in}} - T_{c,\mathrm{in}}},
  \qquad
  R = \frac{T_{h,\mathrm{in}} - T_{h,\mathrm{out}}}
           {T_{c,\mathrm{out}} - T_{c,\mathrm{in}}},\tag{125}
\]


com a fórmula analítica de $F$ em função de $P$, de $R$ e do número de passes no casco.

##### Queda de pressão {#sec:ahx:pressuredrop}

###### Queda de pressão no lado do casco (Bell–Delaware)

A queda de pressão total no lado do casco tem quatro parcelas:


<a id="eq:ahx:dPs"></a>

\[
\Delta P_s = \Delta P_\mathrm{cross} + \Delta P_\mathrm{window}
             + \Delta P_\mathrm{end} + \Delta P_\mathrm{nozzle}.\tag{126}
\]


A queda ideal de escoamento cruzado por espaço entre chicanas é:


<a id="eq:ahx:dPid"></a>

\[
\Delta P_\mathrm{id} = 2\,f_i\,N_{cl}\,\frac{G_s^2}{\rho_s},\tag{127}
\]


onde $f_i$ é o fator de atrito ideal (tabelado por arranjo e por $\Re_s$) e $N_{cl}$ é o número de fileiras de tubos atravessadas. As parcelas do escoamento cruzado, da janela e das zonas das extremidades são então :


<a id="eq:ahx:dPcross"></a><a id="eq:ahx:dPwin"></a><a id="eq:ahx:dPend"></a>

\[
\begin{align}
  \Delta P_\mathrm{cross}  &= (N_b - 1)\,\Delta P_\mathrm{id}\,R_l\,R_b,
      \tag{128} \\
  \Delta P_\mathrm{window} &= N_b\,(2 + 0.6\,N_{tw})\,\frac{G_w^2}{2\,\rho_s}\,R_l,
      \tag{129} \\
  \Delta P_\mathrm{end}    &= 2\,\Delta P_\mathrm{id}
      \left(1 + \frac{N_{cw}}{N_{cl}}\right) R_b,
      \tag{130}
\end{align}
\]


onde $G_w = \dot{m}_s / \sqrt{S_m\,A_w}$ é a velocidade mássica média geométrica na zona da janela, $N_{tw}$ é o número de fileiras de tubos na janela, $N_{cw}$ é o número de fileiras de escoamento cruzado na zona da extremidade, e $R_l$ e $R_b$ são os fatores de correção de vazamento e de bypass (numericamente iguais a $J_l$ e $J_b$). As perdas nos bocais são calculadas como $\frac{1}{2}\rho v_n^2$ para cada bocal.

###### Queda de pressão no lado dos tubos

A queda de pressão no lado dos tubos é calculada pela equação de Darcy–Weisbach com o fator de atrito de Churchill  (válido para todos os regimes de escoamento):


<a id="eq:ahx:dPt"></a>

\[
\Delta P_t = N_{tp}\,f\,\frac{L_t}{d_i}\,\frac{\rho\,v^2}{2}
             + N_{tp}\,4\,\frac{\rho\,v^2}{2}
             + \Delta P_\mathrm{nozzle},\tag{131}
\]


onde o primeiro termo é a perda por atrito e o segundo é a perda nas curvas de retorno ($4\times$ a carga cinética por passe), e as perdas nos bocais são novamente $\frac{1}{2}\rho v_n^2$ para cada bocal.

###### Queda de pressão bifásica

Quando é detectado escoamento bifásico, as quedas de pressão monofásicas são multiplicadas pelo multiplicador bifásico de Lockhart–Martinelli :


<a id="eq:ahx:LM_mult"></a>

\[
\phi_L^2 = 1 + \frac{C}{X_\mathit{tt}} + \frac{1}{X_\mathit{tt}^2},\tag{132}
\]


com $C = 20$ (turbulento–turbulento). No lado do casco, a correlação de Grant fornece um multiplicador alternativo:


<a id="eq:ahx:grant"></a>

\[
\phi_\mathrm{Grant}^2 = 1 + x\left(\frac{\rho_L}{\rho_V} - 1\right).\tag{133}
\]


##### Análise de vibração {#sec:ahx:vibration}

Uma verificação de vibração dos tubos é feita ao fim de cada cálculo de avaliação. Três mecanismos são avaliados:

1.  **Frequência natural.** A frequência natural do primeiro modo de um vão de tubo engastado–engastado entre chicanas é:


<a id="eq:ahx:fn"></a>

\[
f_n = \frac{22.4}{2\pi}\sqrt{\frac{EI}{m_\mathrm{total}\,L_b^4}},\tag{134}
\]


    onde $E$ é o módulo de Young do tubo (padrão 200 GPa, aço carbono), $I$ é o momento de inércia de área e $m_\mathrm{total}$ é a massa por unidade de comprimento (parede do tubo + fluido interno + massa adicional externa).

2.  **Desprendimento de vórtices.** A frequência de desprendimento de vórtices $f_{vs} = 0.2\,v_\mathrm{cross}/d_o$ é comparada com $f_n$. Um aviso é emitido quando $0.8 < f_{vs}/f_n < 1.2$.

3.  **Instabilidade fluidoelástica (critério de Connors).** A velocidade crítica de escoamento cruzado é:


<a id="eq:ahx:vcrit"></a>

\[
v_\mathrm{crit} = 3.3\,f_n\,d_o
              \sqrt{\frac{2\pi\,\zeta\,m_\mathrm{total}}{\rho_s\,d_o^2}},\tag{135}
\]


    onde $\zeta = 0.01$ é a razão de amortecimento suposta. Um aviso é emitido quando $v_\mathrm{cross}/v_\mathrm{crit} > 0.7$.

##### Modo Projeto {#sec:ahx:design}

No modo Projeto (*Design*), o usuário especifica uma temperatura de saída. O modelo primeiro estima a área requerida por um cálculo simplificado pela LMTD com $U = 500$ W/m$^2$ K suposto, calcula o número inicial de tubos como $N_t = A_\mathrm{req}/(\pi\,d_o\,L_t)$ e obtém o diâmetro do casco pela regra do número de tubos $D_\mathrm{otl}^2 = (4/\pi)(C_L/C_\mathrm{TP})\,N_t\,p_t^2$ ($C_L = 1$ para arranjos quadrados e $0.866$ para triangulares, e $C_\mathrm{TP}$ é o fator de partição de passes), a mesma regra que a verificação da geometria aplica, com uma margem de 2%. Em seguida, ele itera (até 20 vezes), executando um cálculo completo de Avaliação e ajustando $N_t$ pela razão $Q_\mathrm{req}/Q_\mathrm{calc}$ até convergir dentro de 2%. Se uma restrição de queda de pressão máxima no lado do casco estiver ativa, o espaçamento das chicanas é aumentado em 20% em cada iteração em que a restrição for violada.

##### Refervedor kettle {#sec:ahx:kettle}

O trocador pode operar como um refervedor kettle (casco TEMA K), a escolha usual para o refervedor de uma coluna de destilação. A opção fica na página Lado do Casco (*Shell Side*). Nesse modo, o fluido de processo em ebulição é o fluido frio e precisa ficar no lado do casco; o meio de aquecimento (vapor, óleo térmico, corrente de processo quente) passa pelos tubos.

###### Modelo térmico {#modelo-térmico}

O lado do casco de um kettle é uma piscina de líquido a uma única temperatura, sem chicanas e sem escoamento através do feixe. A integração incremental da Seção [Integração incremental (modo Avaliação)](#sec:ahx:rating) é mantida para o lado dos tubos, e o lado do casco é tratado como uma piscina bem misturada no estado de saída do fluido de processo: a temperatura e a fração de vapor da piscina são a temperatura e a fração de vapor de saída, e são acertadas com as iterações externas da avaliação. O coeficiente no feixe é o coeficiente de ebulição nucleada de Mostinski  na pressão pseudocrítica da mistura (a média das pressões críticas ponderada pelas frações molares), resolvido junto com o fluxo de calor local, depois que a piscina atinge o seu ponto de bolha; enquanto a piscina ainda está sub-resfriada, o coeficiente é o de convecção natural sobre um tubo horizontal (Churchill e Chu). As correções de Bell–Delaware, a queda de pressão no lado do casco e as verificações de vibração não se aplicam a uma piscina e não são calculadas.

###### Casco do kettle

O diâmetro interno do casco da página de geometria é o da abertura que recebe o feixe de tubos. O casco do kettle em volta dela é dimensionado a partir do serviço:

- o nível de líquido é o diâmetro do feixe mais a folga inferior mais a altura que o vertedouro mantém acima da fileira superior de tubos (75 mm por padrão), que é a altura do vertedouro;

- a velocidade do vapor na superfície livre do líquido (a corda do casco no nível do líquido vezes o comprimento dos tubos) deve ficar abaixo do valor admissível $u_\mathrm{v} = K \sqrt{(\rho_L - \rho_V)/\rho_V}$, com $K = 0.2$ m/s por padrão ;

- o espaço de vapor acima do líquido não pode ser menor que o mínimo informado (300 mm por padrão).

Quando o diâmetro do casco do kettle é deixado em zero, adota-se o maior valor entre 1.6 vez o diâmetro do feixe, o nível de líquido mais o espaço de vapor mínimo, e o diâmetro que atende ao limite de velocidade, arredondado para cima em múltiplos de 10 mm. Quando um diâmetro é informado, as verificações são relatadas em relação a ele. Os resultados dão o diâmetro do casco do kettle e a sua razão em relação ao feixe, a altura do vertedouro, o espaço de vapor, a área da superfície livre, a velocidade do vapor e o seu valor admissível, o vapor gerado e a fração vaporizada da alimentação, a temperatura da piscina e o inventário de líquido até o vertedouro (o segmento circular abaixo do nível do líquido, descontados os tubos). O volume do lado do casco e os pesos acompanham o casco do kettle.

###### Fluxo de calor

O fluxo de calor de projeto $q = Q/A$ é comparado com o fluxo de calor crítico do feixe,


<a id="eq:ahx:kettlechf"></a>

\[
q_{c,b} = \phi_b \, q_{c,1}, \qquad
  q_{c,1} = 3.67 \times 10^{4}\, P_c\, P_r^{0.35}\,(1 - P_r)^{0.9}, \qquad
  \phi_b = \min\!\left(1,\; 3.1\,\frac{D_b}{N_t\, d_o}\right),\tag{136}
\]


onde $q_{c,1}$ é o fluxo crítico de um tubo isolado de Mostinski ($P_c$ em bar, resultado em W/m$^2$) e $\phi_b$ é o fator de feixe de Palen e Small , a razão entre o envelope do feixe e a superfície dos tubos: os tubos internos de um feixe grande ficam cobertos pelo vapor dos tubos abaixo deles, e o feixe atinge o seu fluxo máximo bem antes de um tubo isolado. Um aviso é emitido quando $q$ excede a fração escolhida de $q_{c,b}$ (70% por padrão), e um limite absoluto para o fluxo pode ser definido para as práticas de empresas que o limitam (os 40 kW/m$^2$ de Kern para orgânicos, por exemplo).

###### Projeto de um kettle

No modo Projeto, a carga térmica pode ser dada como a fração molar do líquido de fundo que precisa ser vaporizada, o número que a coluna fornece (o vapor que retorna à coluna dividido pelo líquido que vai ao refervedor); a carga térmica decorre de um flash de pressão e fração de vapor do fluido do casco. A especificação da temperatura de saída do lado quente da Seção [Modo Projeto](#sec:ahx:design) continua disponível. Depois que o número de tubos é acertado para a carga térmica, o fluxo de calor é verificado; quando ele está acima do limite, o número de tubos é aumentado até que o fluxo fique dentro dele ($q \propto 1/N_t$ enquanto $q_{c,b} \propto 1/\sqrt{N_t}$), e um aviso informa que a área é definida pelo fluxo e que o meio de aquecimento precisa ser estrangulado para manter a vaporização especificada.

###### Metodologia

Para o dimensionamento preliminar do refervedor de uma coluna: obtenha da coluna resolvida a carga térmica do refervedor, o líquido que vai ao refervedor e o vapor gerado; coloque o líquido de fundo no lado do casco e o meio de aquecimento nos tubos de um Trocador de Calor Avançado (*Advanced Heat Exchanger*) com a opção kettle; execute o modo Projeto com a fração de vapor da coluna; leia o número e o comprimento dos tubos, o diâmetro do feixe, o diâmetro do casco do kettle, a altura do vertedouro e o inventário de líquido para a lista de equipamentos e a folha de dados. O casco do kettle é um tamanho conceitual; o projeto mecânico cabe ao fabricante.

##### Modo Simulação {#sec:ahx:simulation}

No modo Simulação (*Simulation*), o usuário fornece um coeficiente global constante $U$. Um cálculo completo de Avaliação é feito para obter a LMTD e o fator $F$, que dependem da geometria, e então a carga térmica é recalculada como $Q = U\,A\,F\,\Delta T_\mathrm{lm}$, e as temperaturas de saída são recuperadas por flashes pressão–entalpia.

##### Modo Fator de Incrustação {#sec:ahx:fouling}

No modo Fator de Incrustação (*Fouling Factor*), as duas temperaturas de saída são especificadas. O modelo calcula $Q$ a partir do balanço de energia do lado quente e depois o coeficiente global “sujo” $U_\mathrm{dirty} = Q/(A\,F\,\Delta T_\mathrm{lm})$. Um cálculo de Avaliação é repetido com incrustação zero para obter $U_\mathrm{clean}$. A resistência global de incrustação é:


<a id="eq:ahx:Rf"></a>

\[
R_f = \frac{1}{U_\mathrm{dirty}} - \frac{1}{U_\mathrm{clean}}.\tag{137}
\]


##### Resumo dos parâmetros

A Tabela [7](#tab:ahx:params) lista os principais parâmetros configuráveis pelo usuário.



<a id="tab:ahx:params"></a>



<table>
<caption>Tabela 7: Principais parâmetros do Trocador de Calor Avançado.</caption>
<thead>
<tr>
<th style="text-align: left;">Parâmetro</th>
<th style="text-align: left;">Unidades</th>
<th style="text-align: left;">Padrão</th>
<th style="text-align: left;">Descrição</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Parâmetro</td>
<td style="text-align: left;">Unidades</td>
<td style="text-align: left;">Padrão</td>
<td style="text-align: left;">Descrição</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;"><em>Continua na próxima página</em></td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Modo de Cálculo</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Avaliação</td>
<td style="text-align: left;">Avaliação, Projeto, Simulação ou Fator de Incrustação</td>
</tr>
<tr>
<td style="text-align: left;">Sentido do Escoamento</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Contracorrente</td>
<td style="text-align: left;">Contracorrente ou Cocorrente</td>
</tr>
<tr>
<td style="text-align: left;">Número de Incrementos</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">20</td>
<td style="text-align: left;">Resolução da integração</td>
</tr>
<tr>
<td style="text-align: left;">Máx. de Iterações</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">100</td>
<td style="text-align: left;">Limite do laço externo de convergência</td>
</tr>
<tr>
<td style="text-align: left;">Tolerância</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(10^{-6}\)</span></td>
<td style="text-align: left;">Tolerância relativa de convergência da carga térmica</td>
</tr>
<tr>
<td style="text-align: left;">Coeficiente global</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span> especificado pelo usuário (modo Simulação)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Casco</em></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(D_s\)</span> do casco</td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">500</td>
<td style="text-align: left;">Diâmetro interno do casco</td>
</tr>
<tr>
<td style="text-align: left;">Passes no casco</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Número de passes no casco</td>
</tr>
<tr>
<td style="text-align: left;">Cascos em série</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Número de cascos em série</td>
</tr>
<tr>
<td style="text-align: left;">Tipo TEMA</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">AEL</td>
<td style="text-align: left;">Designação TEMA</td>
</tr>
<tr>
<td style="text-align: left;">Tipo de chicana</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Segm. simples</td>
<td style="text-align: left;">Segmentada simples, segmentada dupla, NTIW</td>
</tr>
<tr>
<td style="text-align: left;">Corte da chicana <span class="math inline">\(B_c\)</span></td>
<td style="text-align: left;">%</td>
<td style="text-align: left;">25</td>
<td style="text-align: left;">Porcentagem de corte da chicana</td>
</tr>
<tr>
<td style="text-align: left;">Espaçamento das chicanas <span class="math inline">\(L_b\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">0.25</td>
<td style="text-align: left;">Espaçamento central das chicanas</td>
</tr>
<tr>
<td style="text-align: left;">Incrustação no casco</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">0.0002</td>
<td style="text-align: left;">Resistência de incrustação do lado do casco</td>
</tr>
<tr>
<td style="text-align: left;">Tiras de selagem</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Pares de tiras de selagem</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Tubos</em></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(d_o\)</span> do tubo</td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">25.4</td>
<td style="text-align: left;">Diâmetro externo do tubo</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(d_i\)</span> do tubo</td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">21.2</td>
<td style="text-align: left;">Diâmetro interno do tubo</td>
</tr>
<tr>
<td style="text-align: left;">Comprimento dos tubos <span class="math inline">\(L_t\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">4.88</td>
<td style="text-align: left;">Comprimento dos tubos</td>
</tr>
<tr>
<td style="text-align: left;">Número de tubos <span class="math inline">\(N_t\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">100</td>
<td style="text-align: left;">Tubos por casco</td>
</tr>
<tr>
<td style="text-align: left;">Passes nos tubos <span class="math inline">\(N_{tp}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">2</td>
<td style="text-align: left;">Passes nos tubos por casco</td>
</tr>
<tr>
<td style="text-align: left;">Passo dos tubos <span class="math inline">\(P_t\)</span></td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">31.75</td>
<td style="text-align: left;">Passo centro a centro</td>
</tr>
<tr>
<td style="text-align: left;">Arranjo dos tubos</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">30° tri. </td>
<td style="text-align: left;">Padrão de arranjo</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(k_w\)</span> do tubo</td>
<td style="text-align: left;">W/m K</td>
<td style="text-align: left;">50</td>
<td style="text-align: left;">Condutividade térmica da parede do tubo</td>
</tr>
<tr>
<td style="text-align: left;">Incrustação nos tubos</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">0.0002</td>
<td style="text-align: left;">Resistência de incrustação do lado dos tubos</td>
</tr>
</tbody>
</table>



##### Resultados

Depois de um cálculo bem-sucedido, os seguintes resultados ficam disponíveis:

- Carga térmica $Q$ e temperaturas de saída dos lados quente e frio.

- Coeficientes de transferência de calor do lado do casco e do lado dos tubos (locais e médios).

- Coeficiente global $U$ (calculado ou especificado).

- LMTD e fator de correção $F$.

- Eficiência térmica $\varepsilon$.

- Quedas de pressão do lado do casco e do lado dos tubos.

- Fator de incrustação global (no modo Fator de Incrustação).

- Perfis de temperatura, carga térmica e fração de vapor ao longo do trocador.

- Avisos de vibração (se houver).

- Refervedor kettle: diâmetro do casco, altura do vertedouro, espaço de vapor, superfície livre, velocidade do vapor, vapor gerado, fluxo de calor comparado com o fluxo crítico do feixe, inventário de líquido e as verificações do kettle (Seção [Refervedor kettle](#sec:ahx:kettle)).

#### Chiller de Compressão de Vapor {#sec:vcc}

##### Visão geral

O **Chiller de Compressão de Vapor** (*Vapor Compression Chiller*) é uma operação unitária personalizada que simula um ciclo completo de refrigeração mecânica de múltiplos estágios. Ele foi projetado para aplicações de refino e petroquímica em que as correntes de processo precisam ser resfriadas abaixo da temperatura que se consegue apenas com água de resfriamento ou ar, como na recuperação de GLP, no controle do ponto de orvalho de gás, no resfriamento da carga da alquilação e no resfriamento intermediário de unidades de amina.

O modelo cobre o ciclo termodinâmico completo (evaporação, compressão, condensação e expansão) junto com o dimensionamento preliminar dos principais equipamentos: compressores e trocadores de calor. Todos os cálculos termodinâmicos são feitos pelo pacote de propriedades do fluxograma, de modo que qualquer equação de estado ou modelo de coeficiente de atividade disponível no DWSIM pode ser usado para o lado do refrigerante.

##### Topologia das correntes

A operação unitária tem as seguintes portas de conexão:







| **Porta** | **Sentido** | **Tipo** | **Descrição** |
|:---|:---|:---|:---|
| Entrada do processo | Entrada | Matéria | Fluido de processo a ser resfriado (lado do casco do evaporador) |
| Entrada do fluido de resfriamento | Entrada | Matéria | Meio de resfriamento do condensador (água, glicol, ar etc.) |
| Entrada de potência de eixo | Entrada | Energia | Potência elétrica/mecânica que aciona os compressores (opcional) |
| Saída do processo | Saída | Matéria | Fluido de processo resfriado que sai do evaporador |
| Saída do fluido de resfriamento | Saída | Matéria | Meio de resfriamento aquecido que sai do condensador |



##### Configuração

###### Estágios de compressão

Podem ser especificados de um a três estágios de compressão. As pressões intermediárias são distribuídas geometricamente (mesma razão de pressão por estágio):


<a id="eq:vcc:interstage"></a>

\[
r = \left(\frac{P_{\mathrm{cond}}}{P_{\mathrm{evap}}}\right)^{1/N},
  \qquad
  P_i = P_{\mathrm{evap}}\,r^{i}, \quad i = 0, 1, \ldots, N,\tag{138}
\]


onde $N$ é o número de estágios, $P_{\mathrm{evap}}$ é a pressão do evaporador e $P_{\mathrm{cond}}$ é a pressão do condensador.

###### Economizadores de flash

Um economizador de flash de ciclo aberto pode, opcionalmente, ser instalado entre dois estágios adjacentes quaisquer. O refrigerante líquido que sai do condensador a montante ou do coletor de líquido intermediário sofre flash até a pressão intermediária. O vapor resultante é injetado na sucção do estágio seguinte, o que reduz a vazão de circulação de refrigerante no nível do evaporador e melhora o coeficiente de desempenho do ciclo. A fração de vapor na condição de flash é obtida de um flash isentálpico:


<a id="eq:vcc:econ_flash"></a>

\[
H_{\mathrm{in}} = H_{\mathrm{liq}}\,(1-\psi) + H_{\mathrm{vap}}\,\psi,\tag{139}
\]


onde $\psi$ é a fração molar de vapor e $H_{\mathrm{in}}$ é a entalpia do líquido que entra no economizador a entalpia constante (válvula isentálpica a montante).

###### Refrigerante

A composição do refrigerante é definida pela seleção de componentes já presentes no fluxograma e pela especificação das suas frações molares. Qualquer pacote de propriedades registrado no fluxograma pode ser atribuído ao lado do refrigerante de forma independente. A EOS de Peng–Robinson é recomendada para refrigerantes hidrocarbonetos e para os refrigerantes HFC comuns.

##### Modelo termodinâmico

###### Pontos de estado

O ciclo do refrigerante é descrito por quatro pontos de estado canônicos por estágio:

- **Ponto 1**: saída do evaporador: vapor saturado (ou levemente superaquecido) a $P_{\mathrm{evap}}$, obtido de um flash de ponto de orvalho.

- **Ponto 2s**: descarga isentrópica do compressor: a entropia é igual à do Ponto 1 e a pressão é igual à pressão de descarga do estágio. É obtido de um flash $P$–$S$.

- **Ponto 2**: descarga real do compressor: a entalpia é corrigida pela eficiência isentrópica.

- **Ponto 3**: saída do condensador: líquido saturado a $P_{\mathrm{cond}}$, obtido de um flash de ponto de bolha.

- **Ponto 4**: saída da válvula de expansão: flash isentálpico até $P_{\mathrm{evap}}$.

###### Compressor

O trabalho específico real e o estado de descarga de cada estágio são:


<a id="eq:vcc:w_is"></a><a id="eq:vcc:w_act"></a><a id="eq:vcc:h2"></a><a id="eq:vcc:shaft"></a>

\[
\begin{align}
  w_{\mathrm{is}} &= H_{2\mathrm{s}} - H_1, \tag{140} \\
  w_{\mathrm{act}} &= \frac{w_{\mathrm{is}}}{\eta_{\mathrm{is}}}, \tag{141} \\
  H_2 &= H_1 + w_{\mathrm{act}}, \tag{142} \\
  \dot{W}_{\mathrm{shaft},i} &= \dot{n}_{\mathrm{ref},i}\,\frac{w_{\mathrm{act}}}{\eta_{\mathrm{mech}}}, \tag{143}
\end{align}
\]


onde $\eta_{\mathrm{is}}$ e $\eta_{\mathrm{mech}}$ são as eficiências isentrópica e mecânica, respectivamente, e $\dot{n}_{\mathrm{ref},i}$ é a vazão molar de refrigerante no estágio $i$.

###### Vazão de circulação do refrigerante

A vazão molar no nível do evaporador é determinada pelo balanço térmico da corrente de processo:


<a id="eq:vcc:refflow"></a>

\[
\dot{n}_{\mathrm{ref}} = \frac{\dot{Q}_{\mathrm{evap}}}{H_1 - H_4},\tag{144}
\]


onde $\dot{Q}_{\mathrm{evap}} = \dot{n}_{\mathrm{proc}}\,(H_{\mathrm{proc,in}} - H_{\mathrm{proc,out}})$ é a carga térmica do lado do processo. Quando há economizadores, a vazão em cada estágio seguinte é acrescida do vapor de flash injetado.

###### Balanço de energia

O balanço global de energia é:


<a id="eq:vcc:energy"></a>

\[
\dot{Q}_{\mathrm{cond}} = \dot{Q}_{\mathrm{evap}} + \sum_{i=1}^{N} \dot{W}_{\mathrm{shaft},i}.\tag{145}
\]


###### Coeficiente de desempenho



<a id="eq:vcc:cop"></a>

\[
\mathrm{COP} = \frac{\dot{Q}_{\mathrm{evap}}}{\displaystyle\sum_{i=1}^{N} \dot{W}_{\mathrm{shaft},i}}.\tag{146}
\]


##### Especificações do evaporador e do condensador

###### Evaporador

O usuário pode especificar a temperatura do evaporador $T_{\mathrm{evap}}$ (a partir da qual $P_{\mathrm{evap}}$ é obtida por um cálculo de ponto de orvalho) ou diretamente a pressão do evaporador $P_{\mathrm{evap}}$.

###### Condensador

Há três modos de especificação disponíveis:

1.  Temperatura do condensador fixa $T_{\mathrm{cond}}$.

2.  Pressão do condensador fixa $P_{\mathrm{cond}}$.

3.  Diferença de temperatura de aproximação: $T_{\mathrm{cond}} = T_{\mathrm{cool,in}} + \Delta T_{\mathrm{app}}$, onde $T_{\mathrm{cool,in}}$ é a temperatura de entrada da corrente de resfriamento.

##### Dimensionamento dos equipamentos

###### Dimensionamento dos compressores

Para cada estágio, a vazão volumétrica real nas condições de sucção é:


<a id="eq:vcc:vdot"></a>

\[
\dot{V}_{\mathrm{suc}} = \dot{n}_{\mathrm{ref},i}\,\hat{V}_{m,\mathrm{suc}},\tag{147}
\]


onde $\hat{V}_{m,\mathrm{suc}}$ é o volume molar nas condições de sucção obtido do pacote de propriedades.

O índice politrópico $n$ é estimado a partir da razão de temperaturas isentrópica e da razão de temperaturas real:


<a id="eq:vcc:polytropic"></a>

\[
\gamma \approx 1 + \frac{\ln r}{\ln\!\left(T_{2\mathrm{s}}/T_1\right)},
  \qquad
  \eta_p = \frac{\gamma - 1}{\gamma}\,\frac{\ln r}{\ln\!\left(T_2/T_1\right)},
  \qquad
  \frac{n}{n-1} = \eta_p\,\frac{\gamma}{\gamma - 1},\tag{148}
\]


onde $r = P_{\mathrm{dis}}/P_{\mathrm{suc}}$ é a razão de pressão do estágio.

A carga politrópica (método de Schultz, simplificado) é:


<a id="eq:vcc:polhead"></a>

\[
H_p = \frac{R\,T_{\mathrm{suc}}}{M_w}\,\frac{n}{n-1}
        \left[\left(\frac{P_{\mathrm{dis}}}{P_{\mathrm{suc}}}\right)^{(n-1)/n} - 1\right],\tag{149}
\]


em J/kg, onde $M_w$ é a massa molar do refrigerante.

Para compressores *centrífugos*, a rotação específica adimensional é:


<a id="eq:vcc:ns"></a>

\[
N_s = \frac{n_{\mathrm{rev}}\,\sqrt{\dot{V}_{\mathrm{suc}}}}{H_p^{3/4}},\tag{150}
\]


com $n_{\mathrm{rev}}$ em rev/s, $\dot{V}$ em m$^3$/s e $H_p$ em m.

Para compressores *alternativos*, a eficiência volumétrica é:


<a id="eq:vcc:etavol"></a>

\[
\eta_{\mathrm{vol}} = 1 + c - c\,r^{1/n},\tag{151}
\]


onde $c$ é a razão de espaço morto (informada pelo usuário). A taxa de deslocamento dos pistões requerida é:


<a id="eq:vcc:disp"></a>

\[
\dot{V}_{\mathrm{disp}} = \frac{\dot{V}_{\mathrm{suc}}}{\eta_{\mathrm{vol}}}.\tag{152}
\]


###### Dimensionamento dos trocadores de calor

O evaporador e o condensador são dimensionados pelo método da LMTD. Para escoamento em contracorrente:


<a id="eq:vcc:lmtd"></a>

\[
\Delta T_{\mathrm{lm}} = \frac{\Delta T_1 - \Delta T_2}{\ln(\Delta T_1/\Delta T_2)},\tag{153}
\]


onde $\Delta T_1$ e $\Delta T_2$ são as diferenças de temperatura terminais em cada extremidade do trocador.

A área de transferência de calor requerida é:


<a id="eq:vcc:area"></a>

\[
A = \frac{\dot{Q}}{U\,\Delta T_{\mathrm{lm}}},\tag{154}
\]


com o coeficiente global de transferência de calor:


<a id="eq:vcc:U"></a>

\[
\frac{1}{U} = \frac{1}{h_{\mathrm{ref}}} + \frac{1}{h_{\mathrm{fluid}}} + R_f,\tag{155}
\]


onde $R_f$ é a resistência de incrustação combinada (m$^2$ K/W).

###### Evaporador: ebulição no lado do refrigerante. {#evaporador-ebulição-no-lado-do-refrigerante.}

O coeficiente de transferência de calor de ebulição é estimado pela correlação de ebulição em piscina de Cooper, baseada na pressão reduzida :


<a id="eq:vcc:cooper"></a>

\[
h_{\mathrm{boil}} = 55\,P_r^{0.12}\,\bigl(-\log_{10} P_r\bigr)^{-0.55}
                      M_w^{-0.5}\,q^{0.67},\tag{156}
\]


em W/m$^2$ K, onde $P_r = P/P_c$ é a pressão reduzida, $M_w$ é a massa molar em g/mol e $q$ é o fluxo de calor em W/m$^2$. Como $h = q/\Delta T_{\mathrm{lm}}$, se $q = h\,\Delta T_{\mathrm{lm}}$ for substituído e a equação for resolvida para $h$, obtém-se:


<a id="eq:vcc:cooper_solved"></a>

\[
h_{\mathrm{boil}}
    = \left[55\,P_r^{0.12}\,\bigl(-\log_{10} P_r\bigr)^{-0.55} M_w^{-0.5}
      \,\Delta T_{\mathrm{lm}}^{0.67}\right]^{1/0.33}.\tag{157}
\]


A pressão crítica de uma mistura de refrigerantes é estimada pela regra de mistura de Kay: $P_{c,\mathrm{mix}} = \sum_i z_i\,P_{c,i}$.

###### Condensador: condensação do lado do refrigerante. {#condensador-condensação-do-lado-do-refrigerante.}

O coeficiente de transferência de calor na condensação é estimado pela correlação de Shah , avaliada em um título médio de vapor de $x = 0.5$:


<a id="eq:vcc:shah"></a>

\[
h_{\mathrm{cond}} = h_L\left(0.55 + \frac{2.09}{P_r^{0.38}}\right),\tag{158}
\]


onde $h_L$ é o coeficiente de transferência de calor da fase líquida escoando sozinha, aproximado como 800 W/m$^2$ K para refrigerantes típicos nas condições de condensação. Esta correlação é adequada para a estimativa preliminar da área; o dimensionamento rigoroso requer propriedades de transporte específicas do fluido.

###### Lados do fluido de processo e do fluido de resfriamento. {#lados-do-fluido-de-processo-e-do-fluido-de-resfriamento.}

O coeficiente de transferência de calor do lado do fluido de processo (evaporador) ou do fluido de resfriamento (condensador) pode ser informado diretamente pelo usuário ou deixado em um valor padrão conservador. Quando os valores padrão são usados, o modelo adota 2000 W/m$^2$ K para o lado do processo (líquido) e escolhe entre 80 W/m$^2$ K (corrente de gás/ar, identificada pela baixa densidade) e 4000 W/m$^2$ K (corrente líquida) para o lado do resfriamento.

##### Resumo dos parâmetros

A Tabela [8](#tab:vcc:params) lista todos os parâmetros que o usuário pode configurar.



<a id="tab:vcc:params"></a>



<table>
<caption>Tabela 8: Parâmetros do Chiller de Compressão de Vapor.</caption>
<thead>
<tr>
<th style="text-align: left;">Parâmetro</th>
<th style="text-align: left;">Unidades</th>
<th style="text-align: left;">Padrão</th>
<th style="text-align: left;">Descrição</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Parâmetro</td>
<td style="text-align: left;">Unidades</td>
<td style="text-align: left;">Padrão</td>
<td style="text-align: left;">Descrição</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;"><em>Continua na próxima página</em></td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Número de estágios</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Inteiro de 1 a 3</td>
</tr>
<tr>
<td style="text-align: left;">Máscara de economizadores</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">Máscara de bits: bit 0 = após o estágio 1, bit 1 = após o estágio 2</td>
</tr>
<tr>
<td style="text-align: left;">PP do refrigerante</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Nome do pacote de propriedades do refrigerante</td>
</tr>
<tr>
<td style="text-align: left;">Comp. do refrigerante</td>
<td style="text-align: left;">mol/mol</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Frações molares dos componentes do fluxograma</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Evaporador</em></td>
</tr>
<tr>
<td style="text-align: left;">Espec. do evaporador</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Temperatura</td>
<td style="text-align: left;">Temperatura ou pressão</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(T\)</span> do evaporador</td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">258.15</td>
<td style="text-align: left;">Temperatura do evaporador (se espec. = T)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(P\)</span> do evaporador</td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">2  10<span class="math inline">\(^5\)</span></td>
<td style="text-align: left;">Pressão do evaporador (se espec. = P)</td>
</tr>
<tr>
<td style="text-align: left;">Tipo de trocador (evap.)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Shell&amp;Tube</td>
<td style="text-align: left;">Casco e tubos ou placas</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(U\)</span> imposto (evap.)</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = usar a correlação</td>
</tr>
<tr>
<td style="text-align: left;">Incrustação (evap.)</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">2  10<span class="math inline">\(^{-4}\)</span></td>
<td style="text-align: left;">Resistência de incrustação combinada</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(h\)</span> do lado do processo</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = usar o padrão (2000)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Condensador</em></td>
</tr>
<tr>
<td style="text-align: left;">Espec. do condensador</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(T\)</span> fixa</td>
<td style="text-align: left;">T fixa, P fixa ou <span class="math inline">\(\Delta T\)</span> de aproximação</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(T\)</span> do condensador</td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">318.15</td>
<td style="text-align: left;">(se espec. = T fixa)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(P\)</span> do condensador</td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">12  10<span class="math inline">\(^5\)</span></td>
<td style="text-align: left;">(se espec. = P fixa)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\Delta T\)</span> de aproximação</td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">5.0</td>
<td style="text-align: left;">(se espec. = <span class="math inline">\(\Delta T\)</span> de aproximação)</td>
</tr>
<tr>
<td style="text-align: left;">Tipo de trocador (cond.)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Shell&amp;Tube</td>
<td style="text-align: left;">Casco e tubos ou placas</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(U\)</span> imposto (cond.)</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = usar a correlação</td>
</tr>
<tr>
<td style="text-align: left;">Incrustação (cond.)</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">2  10<span class="math inline">\(^{-4}\)</span></td>
<td style="text-align: left;">Resistência de incrustação combinada</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(h\)</span> do lado do resfriamento</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = detecção automática</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Compressores (por estágio, <span class="math inline">\(i\)</span> = 1, 2, 3)</em></td>
</tr>
<tr>
<td style="text-align: left;">Tipo<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Centrífugo</td>
<td style="text-align: left;">Centrífugo ou alternativo</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\eta_{\mathrm{is},i}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.75</td>
<td style="text-align: left;">Eficiência isentrópica</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\eta_{\mathrm{mech},i}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.95</td>
<td style="text-align: left;">Eficiência mecânica</td>
</tr>
<tr>
<td style="text-align: left;">Rotação<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">rpm</td>
<td style="text-align: left;">3000</td>
<td style="text-align: left;">Velocidade de rotação (centrífugo)</td>
</tr>
<tr>
<td style="text-align: left;">Espaço morto<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.05</td>
<td style="text-align: left;">Fração de espaço morto (alternativo)</td>
</tr>
</tbody>
</table>



##### Resultados

Após um cálculo bem-sucedido, os seguintes resultados ficam disponíveis no relatório da operação unitária e na aba Resultados (*Results*) do editor:

- Ciclo: COP, carga térmica do evaporador, carga térmica do condensador, potência total no eixo, vazão molar de refrigerante, pressões intermediárias entre estágios.

- Por estágio: temperatura de sucção e de descarga, pressão, entalpia, entropia; razão de pressão; potência no eixo; índice e head politrópicos; eficiência politrópica; vazão volumétrica na sucção; resultado de dimensionamento específico do tipo de compressor (velocidade específica ou eficiência volumétrica e deslocamento).

- Por economizador: fração de vapor do flash, vapor injetado, arraste de líquido.

- Evaporador e condensador: LMTD, $h$ do lado do refrigerante, $h$ do lado do fluido, $U$ global, resistência de incrustação, área de troca térmica necessária, temperaturas terminais.

#### Resfriador a Ar 2 {#sec:aircooler2}

##### Visão geral. {#visão-geral.}

O **Resfriador a Ar 2** (*Air Cooler 2*) modela um trocador de calor resfriado a ar com tiragem forçada, no qual um fluido de processo (lado quente) escoa por tubos horizontais e o ar ambiente (lado frio) é forçado por um ventilador através da parte externa do feixe de tubos. O modelo é uma simplificação do método de cálculo TEMA para casco e tubos, adaptado para o resfriamento a ar.

##### Topologia das correntes. {#topologia-das-correntes.}







| **Porta**    | **Sentido**       | **Descrição**                             |
|:-------------|:------------------|:------------------------------------------|
| Fluid Inlet  | Entrada (matéria) | Fluido de processo quente                 |
| Power Inlet  | Entrada (energia) | Potência no eixo do ventilador (opcional) |
| Fluid Outlet | Saída (matéria)   | Fluido de processo resfriado              |



As correntes do lado do ar são geradas internamente pelo modelo a partir das condições ambientes especificadas pelo usuário e não são conectadas diretamente ao fluxograma.

##### Modelo da vazão de ar do ventilador. {#modelo-da-vazão-de-ar-do-ventilador.}

A vazão volumétrica real de ar é proporcional à rotação do ventilador em relação a uma condição de referência:


<a id="eq:ac_fan"></a>

\[
\dot{V}_{\mathrm{air}} = \dot{V}_{\mathrm{ref}}
        \frac{N_{\mathrm{actual}}}{N_{\mathrm{ref}}}\tag{159}
\]


onde $\dot{V}_{\mathrm{ref}}$ (m$^3$ s$^{-1}$) e $N_{\mathrm{ref}}$ (rpm) são valores de referência especificados pelo usuário.

##### Modos de cálculo. {#modos-de-cálculo.}

Há três modos de cálculo disponíveis:

1.  **Especificar Temperatura de Saída** (*Specify Outlet Temperature*): o usuário fixa a temperatura de saída do fluido quente $T_{h,\mathrm{out}}$; o modelo calcula a carga térmica $Q$, a temperatura de saída do ar $T_{c,\mathrm{out}}$ e o produto $UA$.

2.  **Specify Geometry**: o usuário informa a geometria do feixe de tubos; o modelo itera para encontrar $T_{h,\mathrm{out}}$ e $T_{c,\mathrm{out}}$ usando o método de Tinker simplificado  para o cálculo de casco e tubos.

3.  **Especificar UA Global** (*Specify Overall UA*): o usuário informa o produto $UA$ (W K$^{-1}$); o modelo aplica o método $\varepsilon$-NTU para encontrar as temperaturas de saída e $Q$.

##### Balanço global de calor. {#balanço-global-de-calor.}

Todos os modos usam as equações fundamentais de trocadores de calor:


<a id="eq:ac_UAFLMTD"></a>

\[
Q = U A F \,\Delta T_{\mathrm{lm}}\tag{160}
\]




<a id="eq:ac_enthalpy"></a>

\[
Q = -\dot{m}_h \bigl(h_{h,\mathrm{out}} - h_{h,\mathrm{in}}\bigr)
      =  \dot{m}_c \bigl(h_{c,\mathrm{out}} - h_{c,\mathrm{in}}\bigr)\tag{161}
\]


onde $U$ (W m$^{-2}$ K$^{-1}$) é o coeficiente global de transferência de calor, $A$ (m$^2$) é a área da superfície externa dos tubos e $F$ é o fator de correção da diferença média logarítmica de temperatura.

##### LMTD e fator de correção. {#lmtd-e-fator-de-correção.}

A diferença média logarítmica de temperatura para escoamento em contracorrente é


<a id="eq:ac_lmtd"></a>

\[
\Delta T_{\mathrm{lm}} =
        \frac{(T_{h,\mathrm{in}}-T_{c,\mathrm{out}})
            - (T_{h,\mathrm{out}}-T_{c,\mathrm{in}})}
             {\ln\!\dfrac{T_{h,\mathrm{in}}-T_{c,\mathrm{out}}}
                         {T_{h,\mathrm{out}}-T_{c,\mathrm{in}}}}\tag{162}
\]


O fator de correção $F$ leva em conta a geometria de múltiplas passagens (1 casco–2 passagens nos tubos) . Definindo


<a id="eq:ac_RP"></a>

\[
R = \frac{T_{h,\mathrm{in}}-T_{h,\mathrm{out}}}
             {T_{c,\mathrm{out}}-T_{c,\mathrm{in}}}, \qquad
    P = \frac{T_{c,\mathrm{out}}-T_{c,\mathrm{in}}}
             {T_{h,\mathrm{in}}-T_{c,\mathrm{in}}}\tag{163}
\]


e a variável auxiliar $S = \dfrac{(1-RP)/(1-P)-1}{(1-RP)/(1-P)-R}$, o fator de correção para $R \neq 1$ é


<a id="eq:ac_F"></a>

\[
F = \frac{\sqrt{R^2+1}\ln\!\dfrac{1-S}{1-RS}}
             {(R-1)\ln\!\dfrac{2-S\!\left(R+1-\sqrt{R^2+1}\right)}
                              {2-S\!\left(R+1+\sqrt{R^2+1}\right)}}\tag{164}
\]


Quando $R = 1$, aplica-se a forma limite $F = \dfrac{S\sqrt{2}}{(1-S)\ln\!
\dfrac{2(1-S)+S\sqrt{2}}{2(1-S)-S\sqrt{2}}}$.

##### Transferência de calor do lado dos tubos (Gnielinski / Petukhov). {#transferência-de-calor-do-lado-dos-tubos-gnielinski-petukhov.}

O coeficiente interno de transferência de calor $h_i$ (W m$^{-2}$ K$^{-1}$) é avaliado pela correlação de Gnielinski–Petukhov :


<a id="eq:ac_hi"></a>

\[
h_i = \frac{k_h}{D_i}\,
          \frac{(f/8)(Re_t - 1000)\,Pr_t}
               {1 + 12.7\sqrt{f/8}\,(Pr_t^{2/3}-1)}\tag{165}
\]


O fator de atrito de Darcy do lado dos tubos $f$ é calculado com uma aproximação explícita ; para escoamento laminar ($Re \le 3250$), $f = 64/Re$.

##### Queda de pressão do lado dos tubos. {#queda-de-pressão-do-lado-dos-tubos.}



<a id="eq:ac_dptube"></a>

\[
\Delta P_{\mathrm{tube}} = f\,\frac{L\,n_{\mathrm{pass}}}{D_i}
        \,\frac{\rho_h u_t^2}{2}\tag{166}
\]


onde $u_t = \dot{m}_h / (\rho_h\,n_t\,\pi D_i^2/4)$ é a velocidade nos tubos e $n_t = N_{\mathrm{tubes}} / n_{\mathrm{pass}}$ é o número de tubos por passagem.

##### Transferência de calor do lado do ar (Holman). {#transferência-de-calor-do-lado-do-ar-holman.}

O coeficiente externo de transferência de calor (lado do ar) $h_e$ (W m$^{-2}$ K$^{-1}$) sobre o feixe de tubos é avaliado pela correlação de Holman :


<a id="eq:ac_he"></a>

\[
\frac{h_e D_e}{k_c} = 0.287\,Re_e^{0.61}\,Pr_c^{1/3}\tag{167}
\]


onde $Re_e = G_s D_e / \mu_c$ é o número de Reynolds do lado do casco e $G_s = \dot{m}_c / S_{\mathrm{flow}}$ é o fluxo mássico através da área mínima livre de escoamento $S_{\mathrm{flow}}$.

##### Coeficiente global de transferência de calor. {#coeficiente-global-de-transferência-de-calor.}

O coeficiente global de transferência de calor baseado na área externa é


<a id="eq:ac_U"></a>

\[
\frac{1}{U} = \frac{D_e}{h_i D_i}
                + r_f \frac{D_e}{D_i}
                + \frac{D_e}{2k_t}\ln\frac{D_e}{D_i}
                + \frac{1}{h_e}\tag{168}
\]


onde $r_f$ (m$^2$ K W$^{-1}$) é a resistência de incrustação do lado dos tubos e $k_t$ (W m$^{-1}$ K$^{-1}$) é a condutividade térmica da parede do tubo.

##### Área da superfície externa. {#área-da-superfície-externa.}



<a id="eq:ac_area"></a>

\[
A = N_{\mathrm{tubes}}\,\pi D_e (L - 2D_e)\tag{169}
\]


##### Método $\varepsilon$-NTU (modo 3). {#método-varepsilon-ntu-modo-3.}

Quando $UA$ é especificado, as temperaturas de saída são obtidas a partir do número de unidades de transferência $NTU = UA / (W \cdot c_p)$ e do parâmetro adimensional de variação de temperatura $P$:


<a id="eq:ac_ntu"></a>

\[
P = \frac{1 - \exp[(R-1)\,NTU]}{1 - R\exp[(R-1)\,NTU]}\tag{170}
\]


onde $R = W_c c_{p,c}/(W_h c_{p,h})$ é a razão entre as taxas de capacidade calorífica. As temperaturas de saída são atualizadas iterativamente até que a carga térmica $Q$ convirja.

##### Parâmetros do modelo. {#parâmetros-do-modelo.}







| **Parâmetro** | **Símbolo** | **Unidade** | **Padrão** |
|:---|:---|:---|:---|
| Diâmetro interno do tubo | $D_i$ | mm | 50 |
| Diâmetro externo do tubo | $D_e$ | mm | 60 |
| Comprimento do tubo | $L$ | m | 5 |
| Passo dos tubos | $p_t$ | mm | 80 |
| Número de tubos por casco | $N_{\mathrm{tubes}}$ | — | 160 |
| Passagens por casco | $n_{\mathrm{pass}}$ | — | 1 |
| Resistência de incrustação do tubo | $r_f$ | m$^2$ K W$^{-1}$ | 0 |
| Rugosidade da parede do tubo | $\varepsilon$ | mm | 0.045 |
| Condutividade térmica do tubo | $k_t$ | W m$^{-1}$ K$^{-1}$ | 70 |
| Temperatura de entrada do ar | $T_{c,\mathrm{in}}$ | K | 298.15 |
| Pressão do ar | $P_c$ | Pa | 101 325 |
| Vazão de ar de referência | $\dot{V}_{\mathrm{ref}}$ | m$^3$ s$^{-1}$ | 1 |
| Rotação de referência do ventilador | $N_{\mathrm{ref}}$ | rpm | 100 |
| Rotação real do ventilador | $N_{\mathrm{actual}}$ | rpm | 100 |
| Queda de pressão do lado quente | $\Delta P_h$ | Pa | 0 |



##### Resultados informados. {#resultados-informados.}







| **Grandeza**               | **Símbolo**                | **Unidade**  |
|:---------------------------|:---------------------------|:-------------|
| Carga térmica              | $Q$                      | kW           |
| UA global                  | $UA$                     | W K$^{-1}$ |
| Área de troca              | $A$                      | m$^2$      |
| LMTD                       | $\Delta T_{\mathrm{lm}}$ | K            |
| Fator de correção da LMTD  | $F$                      | —            |
| Temperatura de saída do ar | $T_{c,\mathrm{out}}$     | K            |
| Troca de calor máxima      | $Q_{\max}$               | kW           |
| Eficiência do trocador     | $Q/Q_{\max}$             | —            |



#### Evaporador de Filme Descendente {#sec:fffe}

##### Visão geral. {#visão-geral.-1}

O **Evaporador de Filme Descendente** (*Falling Film Evaporator*, FFE) modela um evaporador vertical de casco e tubos no qual o líquido de alimentação é distribuído no topo dos tubos de aquecimento e desce como um filme fino pela ação da gravidade e do escoamento cocorrente de vapor. O calor aplicado à parte externa dos tubos evapora parcialmente o filme; a mistura vapor–líquido resultante é separada no fundo da calandra. Um procedimento de integração da entalpia em etapas é usado, o que torna o modelo independente de uma correlação específica de transferência de calor; em vez disso, ele depende do pacote de propriedades termodinâmicas para os cálculos de equilíbrio de fases e de entalpia.

##### Topologia das correntes. {#topologia-das-correntes.-1}







| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Material Inlet | Entrada (matéria) | Alimentação líquida (ou parcialmente vaporizada) |
| Energy Inlet | Entrada (energia) | Carga térmica de aquecimento $Q$ (kW) |
| Vapour Outlet | Saída (matéria) | Produto vapor evaporado |
| Líquido Concentrado (*Concentrated Liquid*) | Saída (matéria) | Concentrado líquido residual |



##### Modos de cálculo. {#modos-de-cálculo.-1}

1.  **Temperatura de Saída** (*Outlet Temperature*): o usuário especifica a temperatura de saída $T_{\mathrm{out}}$; o modelo integra a entalpia em $N_{\mathrm{steps}}$ incrementos iguais de temperatura e informa a carga térmica total.

2.  **Fração de Vapor na Saída** (*Outlet Vapour Fraction*): o usuário especifica a fração molar de vapor na saída $\psi_{\mathrm{out}}$; o modelo integra em $N_{\mathrm{steps}}$ incrementos iguais de fração de vapor.

3.  **Corrente de Energia** (*Energy Stream*): a carga térmica é lida diretamente da corrente de energia de entrada conectada; o modelo avança em incrementos de entalpia até que a carga especificada seja consumida.

##### Integração em etapas. {#integração-em-etapas.}

O caminho de evaporação é dividido em $N_{\mathrm{steps}}$ intervalos. Em cada etapa $i$, a corrente passa por um flash nas condições locais $(T_i, P_i)$ ou $(P_i, H_i)$, com o pacote de propriedades do fluxograma. O calor adicionado na etapa $i$ é


<a id="eq:ffe_dQ"></a>

\[
\delta Q_i = \dot{m}\,(h_i - h_{i-1})\tag{171}
\]


e a carga térmica total é


<a id="eq:ffe_Q"></a>

\[
Q = \sum_{i=1}^{N_{\mathrm{steps}}} \delta Q_i
      = \dot{m}\,(h_{\mathrm{out}} - h_{\mathrm{in}})\tag{172}
\]


A pressão diminui linearmente ao longo do comprimento do tubo:


<a id="eq:ffe_P"></a>

\[
P_i = P_{\mathrm{in}} - \frac{\Delta P_{\mathrm{tube}}}{N_{\mathrm{steps}}}\,i\tag{173}
\]


##### Separação de fases. {#separação-de-fases.}

Após a integração, a corrente de saída é dividida de acordo com a fração mássica de vapor na saída $\psi_v$:


<a id="eq:ffe_vapour"></a><a id="eq:ffe_liquid"></a>

\[
\begin{align}
    \dot{m}_{\mathrm{vapour}} &= \dot{m}\,\psi_v
    \tag{174}\\
    \dot{m}_{\mathrm{liquid}} &= \dot{m}\,(1 - \psi_v)
    \tag{175}
\end{align}
\]


##### Perfil de evaporação. {#perfil-de-evaporação.}

Em cada etapa de integração, o modelo registra um item de perfil que contém: temperatura, pressão, calor acumulado adicionado, calor de vaporização ($\Delta h_{\mathrm{vap}} = h_{\mathrm{vapour}} - h_{\mathrm{liquid}}$), e as frações, densidades, entalpias, capacidades caloríficas e condutividades térmicas das fases vapor e líquida. Este perfil pode ser exportado ou usado em cálculos detalhados de dimensionamento do trocador.

##### Parâmetros do modelo. {#parâmetros-do-modelo.-1}







| **Parâmetro** | **Símbolo** | **Unidade** | **Padrão** |
|:---|:---|:---|:---|
| Modo de cálculo | — | — | Fração de Vapor na Saída |
| Temperatura de saída | $T_{\mathrm{out}}$ | K | 300 |
| Fração de vapor na saída | $\psi_{\mathrm{out}}$ | — | 0.3 |
| Número de etapas de integração | $N_{\mathrm{steps}}$ | — | 10 |
| Queda de pressão nos tubos | $\Delta P_{\mathrm{tube}}$ | Pa | 0 |



#### Misturador de Energia {#sec:emixer}

##### Visão geral. {#visão-geral.-2}

O **Misturador de Energia** (*Energy Mixer*) soma até seis correntes de energia de entrada em uma única corrente de energia de saída. O cálculo é um balanço de energia simples e não tem parâmetros ajustáveis pelo usuário.

##### Topologia das correntes. {#topologia-das-correntes.-2}

Até 6 entradas de energia; 1 saída de energia.

##### Equação governante. {#equação-governante.}



<a id="eq:emix"></a>

\[
\dot{E}_{\mathrm{out}} = \sum_{i=1}^{N} \dot{E}_i\tag{176}
\]


onde $N \le 6$ é o número de correntes de entrada conectadas e $\dot{E}_i$ (kW) é o fluxo de energia de cada corrente.

#### Divisor de Energia {#sec:esplitter}

##### Visão geral. {#visão-geral.-3}

O **Divisor de Energia** (*Energy Splitter*) divide uma corrente de energia de entrada em até três correntes de energia de saída.

##### Topologia das correntes. {#topologia-das-correntes.-3}

1 entrada de energia; de 1 a 3 saídas de energia.

##### Modos de cálculo. {#modos-de-cálculo.-2}

1.  **Razões de Divisão** (*Split Ratios*): o usuário especifica as frações $r_1, r_2, r_3$ com a restrição $\sum r_i = 1$. Cada saída recebe


<a id="eq:esplit_ratio"></a>

\[
\dot{E}_i = r_i\,\dot{E}_{\mathrm{in}}\tag{177}
\]


2.  **Especificação do Fluxo de Energia** (*Energy Flow Specification*): o usuário especifica os fluxos de energia da primeira (e, opcionalmente, da segunda) corrente de saída; a corrente restante é determinada pelo balanço de energia:


<a id="eq:esplit_spec"></a>

\[
\begin{align}
                  \dot{E}_1 &= \dot{E}_{1,\mathrm{spec}} \\
                  \dot{E}_2 &= \dot{E}_{2,\mathrm{spec}} \\
                  \dot{E}_3 &= \dot{E}_{\mathrm{in}}
                               - \dot{E}_{1,\mathrm{spec}}
                               - \dot{E}_{2,\mathrm{spec}}
                  \tag{178}
    \end{align}
\]


    Os valores especificados não podem ultrapassar o fluxo de energia de entrada.

#### Chave de Corrente de Energia {#sec:esswitch}

##### Visão geral. {#visão-geral.-4}

A **Chave de Corrente de Energia** (*Energy Stream Switch*) direciona uma corrente de energia de entrada para uma de duas saídas, de acordo com o resultado de uma expressão booleana definida pelo usuário.

##### Topologia das correntes. {#topologia-das-correntes.-4}

1 entrada de energia; 2 saídas de energia.

##### Lógica de direcionamento. {#lógica-de-direcionamento.}

O usuário fornece uma expressão em texto que é avaliada em tempo de execução. A variável disponível é:







| **Variável** | **Significado**             | **Unidade** |
|:-------------|:----------------------------|:------------|
| `HF`         | Fluxo de energia de entrada | kW          |



A regra de direcionamento é:


<a id="eq:esswitch"></a>

\[
\dot{E}_{\mathrm{out\,1}} = \begin{cases}
        \dot{E}_{\mathrm{in}} & \text{if expression is TRUE} \\
        0 & \text{otherwise}
    \end{cases}
    \quad
    \dot{E}_{\mathrm{out\,2}} = \dot{E}_{\mathrm{in}} - \dot{E}_{\mathrm{out\,1}}\tag{179}
\]


Os operadores aritméticos e de comparação usuais (`+`, `-`, `*`, `/`, `>`, `<`, `=`, `AND`, `OR`, `NOT`) e todas as funções de `System.Math` são aceitos na expressão.

#### Chave de Corrente de Matéria {#sec:msswitch}

##### Visão geral. {#visão-geral.-5}

A **Chave de Corrente de Matéria** (*Material Stream Switch*) direciona uma corrente de matéria de entrada para uma de duas correntes de matéria de saída, com base em uma expressão booleana definida pelo usuário e avaliada a partir das propriedades da corrente de entrada.

##### Topologia das correntes. {#topologia-das-correntes.-5}

1 entrada de matéria; 2 saídas de matéria.

##### Variáveis disponíveis. {#variáveis-disponíveis.}







| **Variável** | **Significado**              | **Unidade SI**     |
|:-------------|:-----------------------------|:-------------------|
| `T`          | Temperatura                  | K                  |
| `P`          | Pressão                      | Pa                 |
| `W`          | Vazão mássica                | kg s$^{-1}$      |
| `M`          | Vazão molar                  | mol s$^{-1}$     |
| `Q`          | Vazão volumétrica            | m$^3$ s$^{-1}$ |
| `VF`         | Fração molar da fase vapor   | —                  |
| `LF`         | Fração molar da fase líquida | —                  |
| `SF`         | Fração molar da fase sólida  | —                  |



##### Lógica de direcionamento. {#lógica-de-direcionamento.-1}



<a id="eq:msswitch"></a>

\[
\text{Outlet 1} \leftarrow \begin{cases}
        \text{inlet stream} & \text{if expression is TRUE} \\
        \text{zero flow}    & \text{otherwise}
    \end{cases}
    \quad
    \text{Outlet 2} \leftarrow \begin{cases}
        \text{zero flow}    & \text{if expression is TRUE} \\
        \text{inlet stream} & \text{otherwise}
    \end{cases}\tag{180}
\]


Todas as propriedades da corrente (composição, temperatura, pressão, entalpia) são copiadas para a saída ativa. A saída inativa recebe vazão mássica zero, com a mesma composição e as mesmas condições da entrada.

##### Exemplos de expressões. {#exemplos-de-expressões.}

- `T > 373.15`: direciona para a Saída 1 se a temperatura ultrapassar 100 $^\circ$C.

- `VF > 0.5 AND P < 500000`: direciona para a Saída 1 se a corrente for predominantemente vapor a uma pressão abaixo de 5 bar.

- `W > 1.0`: direciona para a Saída 1 se a vazão mássica ultrapassar 1 kg s$^{-1}$.

#### Mapeador de Correntes de Matéria {#sec:msmapper}

##### Visão geral. {#visão-geral.-6}

O **Mapeador de Correntes de Matéria** (*Material Stream Mapper*) copia uma corrente de matéria de entrada para uma corrente de saída e, opcionalmente, substitui propriedades selecionadas e vazões de cada componente. Ele é especialmente útil para:

- conectar correntes que usam listas de componentes diferentes (mapeamento de componentes);

- impor uma temperatura, pressão, vazão ou especificação de flash específica a jusante sem alterar a corrente a montante;

- escalar as quantidades de componentes individuais por uma fração fixa ou por um valor absoluto.

##### Topologia das correntes. {#topologia-das-correntes.-6}

1 entrada de matéria (Corrente de Origem, *Source Stream*); 1 saída de matéria (Corrente de Destino, *Target Stream*).

##### Procedimento de cálculo. {#procedimento-de-cálculo.}

1.  Copiar todas as propriedades da entrada para a saída: $\text{outlet} \leftarrow \text{inlet}$.

2.  Aplicar as substituições opcionais de propriedades na seguinte ordem:

    1.  Especificação de flash (T-P, P-H etc.)

    2.  Substituição da temperatura: $T_{\mathrm{out}} = T_{\mathrm{spec}}$

    3.  Substituição da pressão: $P_{\mathrm{out}} = P_{\mathrm{spec}}$

    4.  Substituição da vazão total (mássica, molar ou volumétrica)

3.  Aplicar as substituições de quantidade de cada componente $c$:


<a id="eq:msmap_comp"></a>

\[
\dot{m}_c^{\mathrm{out}} = \begin{cases}
                      \dot{m}_{c,\mathrm{spec}}  & \text{(Mass Flow mode)} \\
                      \dot{n}_{c,\mathrm{spec}} M_c & \text{(Molar Flow mode)} \\
                      \dot{m}_c^{\mathrm{in}} \times v_c/100 &
                                  \text{(Percentage of Source mode)}
                  \end{cases}\tag{181}
\]


    onde $v_c$ é a porcentagem especificada pelo usuário e $M_c$ é a massa molar do componente $c$.

4.  Aplicar os mapeamentos de componentes: transferir a vazão mássica do componente $c_1$ para o componente $c_2$ e zerar $c_1$:


<a id="eq:msmap_remap"></a>

\[
\dot{m}_{c_2}^{\mathrm{out}} \mathrel{+}=
                      \dot{m}_{c_1}^{\mathrm{in}},
                  \qquad
                  \dot{m}_{c_1}^{\mathrm{out}} = 0\tag{182}
\]


Depois que todas as substituições são aplicadas, a corrente de saída é marcada para recálculo, para que o pacote de propriedades termodinâmicas atualize o estado de equilíbrio de forma consistente.

##### Opções de substituição. {#opções-de-substituição.}







| **Substituição** | **Descrição** |
|:---|:---|
| Especificação de flash | Altera o tipo de flash (p.ex. T-P, P-H, P-VF) |
| Temperatura | Fixa a temperatura de saída em um valor especificado |
| Pressão | Fixa a pressão de saída em um valor especificado |
| Vazão | Fixa a vazão total mássica, molar ou volumétrica |
| Quantidade de componente | Fixa a vazão mássica, a vazão molar ou a porcentagem da vazão de entrada de cada componente |
| Mapa de componentes | Renomeia/reatribui um componente por transferência de vazão mássica |



#### Editor de Propriedades Termodinâmicas {#sec:thermopropedit}

##### Visão geral. {#visão-geral.-7}

O **Editor de Propriedades Termodinâmicas** (*Thermo Property Editor*) é um bloco de passagem que oferece uma interface gráfica para visualizar e modificar os parâmetros do pacote de propriedades termodinâmicas (coeficientes de interação binária, parâmetros da equação de estado, parâmetros do modelo de atividade etc.) associados a uma corrente de matéria no fluxograma.

##### Topologia das correntes. {#topologia-das-correntes.-7}

1 entrada de matéria; 1 saída de matéria.

##### Cálculo. {#cálculo.}

A corrente de saída é uma cópia direta da corrente de entrada ($\text{outlet} \leftarrow \text{inlet}$); o bloco não realiza nenhuma transformação de matéria. O único propósito do bloco é expor as configurações do pacote de propriedades para edição interativa, sem que o usuário precise navegar até o editor global de pacotes de propriedades.

##### Casos de uso típicos. {#casos-de-uso-típicos.}

- Ajustar os parâmetros de interação binária ($k_{ij}$) para uma parte específica do fluxograma sem alterar o pacote de propriedades global.

- Inspecionar os parâmetros de componentes puros (propriedades críticas, fator acêntrico etc.) dos componentes de uma corrente específica.

- Comparar as previsões do pacote de propriedades com dados experimentais em um ponto conveniente do fluxograma.

#### Hipóteses e limitações (operações unitárias adicionais)

1.  **Resfriador a Ar 2, hipótese de ar puro**: o fluido do lado frio é tratado como 100 % ar, com o pacote de propriedades de Raoult. O modelo não aceita ar úmido nem outros meios de resfriamento.

2.  **Resfriador a Ar 2, sem modelo de aletas**: o modelo atual calcula a área da superfície externa do tubo liso (Eq. [169](#eq:ac_area)) e não considera superfícies estendidas (aletas). Se os tubos forem aletados, o usuário deve aplicar externamente a $A$ uma correção equivalente de eficiência de aleta.

3.  **Resfriador a Ar 2, correção para escoamento cruzado**: o fator de correção $F$ é deduzido para um arranjo de um casco e duas passagens nos tubos. Outras configurações exigem o ajuste manual de $F$.

4.  **Evaporador de Filme Descendente, sem modelo de temperatura de parede**: o fluxo de calor é distribuído uniformemente ao longo do comprimento do tubo (queda de pressão linear); o modelo não representa a secagem local da parede nem os efeitos de nucleação.

5.  **Evaporador de Filme Descendente, flash de equilíbrio em cada etapa**: o modelo supõe equilíbrio termodinâmico em cada etapa de integração, o que equivale a supor um tempo de residência infinitamente longo. As limitações de transferência de massa não são modeladas.

6.  **Chaves de correntes, avaliação instantânea**: a expressão booleana é avaliada uma vez por iteração do solver com as propriedades atuais da corrente. O bloco não tem lógica de histerese nem de banda morta embutida; se o usuário precisar de histerese, deve implementá-la com um script Python personalizado.

7.  **Mapeador de Correntes de Matéria, sem balanço de energia**: as substituições de propriedades (temperatura, pressão, vazão) são aplicadas diretamente, sem verificar um balanço global de energia ou de massa em torno do bloco. Cabe ao usuário garantir que os valores substituídos sejam fisicamente consistentes.

8.  **Requisito Premium**: todas as operações unitárias adicionais exigem uma assinatura ativa de DWSIM Premium Supporter.

#### Reator de polimerização via radicais livres

##### Visão geral {#visão-geral-18}

O **Reator de Polimerização** (*Polymerization Reactor*) modela uma polimerização via radicais livres homogênea e isotérmica de um ou dois monômeros. Ele resolve os balanços populacionais em estado estacionário ou transientes pelo *método dos momentos* e informa a conversão do monômero, as massas molares médias numérica e ponderal ($M_n$, $M_w$), o índice de polidispersidade (PDI) e, para dois monômeros, a composição do copolímero. Um único vaso pode ser operado de quatro maneiras:

- **Tanque agitado contínuo (CSTR)**: um reator perfeitamente misturado resolvido em estado estacionário; a composição é fixa na condição de saída.

- **Escoamento pistonado / batelada (PFR)** (*Plug flow / batch (PFR)*): os balanços são integrados ao longo do tempo de residência; a composição deriva à medida que o monômero mais reativo se esgota.

- **Semibatelada**: uma carga inicial mais uma alimentação dosada; quando o monômero reativo é alimentado, a composição do copolímero se mantém constante.

- **Modo dinâmico**: o reator é conduzido pelo integrador dinâmico do DWSIM como um inventário bem misturado, o que produz as trajetórias transientes de conversão e de massa molar.

O modelo cinético segue o esquema padrão de radicais livres : decomposição do iniciador, propagação, terminação por combinação e por desproporcionamento, e transferência de cadeia para o monômero e para um solvente ou agente de transferência de cadeia. Para dois monômeros, usa-se o *modelo terminal* , com as médias de massa molar obtidas pelo método das constantes de velocidade pseudocinéticas . O efeito de autoaceleração (efeito gel) está disponível como uma redução opcional, dependente da conversão, das constantes de velocidade.

##### Topologia das correntes {#topologia-das-correntes-5}







| **Porta** | **Sentido** | **Descrição** |
|:---|:---|:---|
| Alimentação (*Feed*) | Entrada (matéria) | Monômero(s), iniciador, solvente / CTA opcional |
| Produto (*Product*) | Saída (matéria) | Alimentação não reagida mais o polímero |
| Energia (*Energy*) | Entrada (energia) | Carga térmica (modos isotérmico / temperatura de saída) |



O monômero, o iniciador, o solvente opcional e o polímero produto são identificados por nomes de componentes configuráveis. O polímero produto é um pseudocomponente não volátil que já existe no fluxograma (por exemplo, um polímero PC-SAFT); sua massa molar é definida como a $M_n$ calculada. As correlações de capacidade calorífica de um pseudocomponente são armazenadas por kmol na sua massa molar, então o reator as escala pelo mesmo fator da massa molar: a capacidade calorífica específica do polímero, e com ela a sua entalpia específica, continua sendo a da sua química, qualquer que seja o comprimento da cadeia. Se um segundo monômero for definido, o reator passa a usar o modelo de copolimerização binária.

##### Esquema cinético {#sec:poly_kinetics}

Toda constante de velocidade tem a forma de Arrhenius $k = A\,\exp(-E/RT)$, com o fator pré-exponencial $A$ em s$^{-1}$ (iniciador) ou L mol$^{-1}$ s$^{-1}$ (bimolecular) e a energia de ativação $E$ em J mol$^{-1}$. Para um único monômero, as etapas elementares são



<a id="eq:poly_init"></a><a id="eq:poly_prop"></a><a id="eq:poly_term"></a><a id="eq:poly_transfer"></a>

\[
\begin{align}
    \text{Initiation:}    &\quad \ce{I ->[k_d] 2R^{.}}, \qquad
                                  \ce{R^{.} + M ->[k_i] P_1^{.}} \tag{183}\\
    \text{Propagation:}   &\quad \ce{P_n^{.} + M ->[k_p] P_{n+1}^{.}} \tag{184}\\
    \text{Termination:}   &\quad \ce{P_n^{.} + P_m^{.} ->[k_{tc}] D_{n+m}}, \quad
                                  \ce{P_n^{.} + P_m^{.} ->[k_{td}] D_n + D_m} \tag{185}\\
    \text{Transfer:}      &\quad \ce{P_n^{.} + M ->[k_{trM}] D_n + P_1^{.}}, \quad
                                  \ce{P_n^{.} + S ->[k_{trS}] D_n + P_1^{.}} \tag{186}
\end{align}
\]


onde $I$ é o iniciador, $M$ o monômero, $S$ o solvente ou agente de transferência de cadeia, $P_n^{.}$ um radical vivo de comprimento $n$ e $D_n$ uma cadeia morta. A constante total de terminação é $k_t = k_{tc} + k_{td}$.

###### População de radicais

A concentração de radicais vivos é obtida pela hipótese do estado pseudoestacionário (o tempo de vida do radical é muito menor que o tempo do reator), o que fornece o resultado clássico


<a id="eq:poly_mu0"></a>

\[
\mu_0 = \sqrt{\frac{f\,k_d\,[I]}{k_t}}\tag{187}
\]


onde $f$ é a eficiência do iniciador e $\mu_0$ é a concentração total de radicais vivos (o momento vivo de ordem zero).

##### CSTR em estado estacionário {#sec:poly_cstr}

Em um reator perfeitamente misturado de volume $V$, alimentado com vazão volumétrica $Q$, o tempo de residência é $\theta = V/Q$. O iniciador se decompõe segundo uma cinética de primeira ordem, então sua concentração de saída tem forma fechada,


<a id="eq:poly_initiator"></a>

\[
[I] = \frac{[I]_{\mathrm{in}}}{1 + k_d\,\theta}\tag{188}
\]


e o monômero, consumido pela propagação e pela transferência para o monômero, segue


<a id="eq:poly_monomer"></a>

\[
[M] = \frac{[M]_{\mathrm{in}}}{1 + \theta\,(k_p + k_{trM})\,\mu_0},
    \qquad
    X = 1 - \frac{[M]}{[M]_{\mathrm{in}}},
    \qquad
    R_p = k_p\,\mu_0\,[M]\tag{189}
\]


onde $X$ é a conversão e $R_p$ a velocidade de polimerização.

###### Método dos momentos

Com o fechamento pela distribuição mais provável (exato no limite de cadeias longas), os momentos vivos são determinados pela probabilidade de propagação


<a id="eq:poly_alpha"></a>

\[
\alpha = \frac{k_p\,[M]}{k_p\,[M] + \Psi},
    \qquad
    \Psi = k_t\,\mu_0 + k_{trM}\,[M] + k_{trS}\,[S]\tag{190}
\]


onde $\Psi$ é a velocidade total de interrupção das cadeias. Os dois primeiros momentos vivos são


<a id="eq:poly_livemoments"></a>

\[
\mu_1 = \frac{\mu_0}{1-\alpha},
    \qquad
    \mu_2 = \frac{\mu_0\,(1+\alpha)}{(1-\alpha)^2}\tag{191}
\]


As cadeias mortas são geradas pela terminação e pela transferência. Escrevendo a velocidade de transferência como $\tau = k_{trM}\,[M] + k_{trS}\,[S]$, os termos de geração dos momentos são


<a id="eq:poly_G0"></a><a id="eq:poly_G1"></a><a id="eq:poly_G2"></a>

\[
\begin{align}
    G_0 &= \tau\,\mu_0 + \left(k_{td} + \tfrac{1}{2}k_{tc}\right)\mu_0^2
    \tag{192}\\
    G_1 &= \tau\,\mu_1 + k_t\,\mu_0\,\mu_1
    \tag{193}\\
    G_2 &= \tau\,\mu_2 + k_t\,\mu_0\,\mu_2 + k_{tc}\,\mu_1^2
    \tag{194}
\end{align}
\]


O fator $\tfrac{1}{2}k_{tc}$ em $G_0$ conta uma cadeia morta por evento de combinação, enquanto o termo $k_{tc}\,\mu_1^2$ em $G_2$ é a convolução de duas cadeias que se combinam. Em um CSTR, as cadeias mortas apenas são geradas e arrastadas para fora, então cada momento morto é explícito,


<a id="eq:poly_deadmoments"></a>

\[
\lambda_k = \theta\,G_k\tag{195}
\]


e as médias de massa molar seguem diretamente:


<a id="eq:poly_mnmw"></a>

\[
M_n = M_0\,\frac{\lambda_1}{\lambda_0},
    \qquad
    M_w = M_0\,\frac{\lambda_2}{\lambda_1},
    \qquad
    \mathrm{PDI} = \frac{\lambda_0\,\lambda_2}{\lambda_1^2}\tag{196}
\]


onde $M_0$ é a massa molar do monômero. No limite de cadeias longas, a polidispersidade atinge os valores teóricos de $3/2$ para terminação exclusivamente por combinação e de $2$ para terminação exclusivamente por desproporcionamento ; a transferência de cadeia a alarga em direção a $2$.

##### Copolimerização binária (modelo terminal) {#sec:poly_copolymer}

Com um segundo monômero, o reator usa o modelo terminal, no qual a reatividade de uma cadeia em crescimento depende apenas da unidade terminal. A propagação é descrita pelas duas constantes de homopropagação $k_{p,11}$, $k_{p,22}$ e pelas duas razões de reatividade


<a id="eq:poly_ratios"></a>

\[
r_1 = \frac{k_{p,11}}{k_{p,12}},
    \qquad
    r_2 = \frac{k_{p,22}}{k_{p,21}}\tag{197}
\]


A fração de radicais que terminam no monômero 1 resulta do estado estacionário dos tipos de radicais,


<a id="eq:poly_phi"></a>

\[
\phi_1 = \frac{k_{p,21}\,[M_1]}{k_{p,21}\,[M_1] + k_{p,12}\,[M_2]}\tag{198}
\]


e a composição instantânea do copolímero é dada pela equação de Mayo-Lewis


<a id="eq:poly_mayolewis"></a>

\[
F_1 = \frac{r_1 f_1^2 + f_1 f_2}
               {r_1 f_1^2 + 2 f_1 f_2 + r_2 f_2^2}\tag{199}
\]


onde $f_i = [M_i]/([M_1]+[M_2])$ é a fração molar do monômero e $F_1$ é a fração molar do monômero 1 no copolímero formado. O reator obtém $F_1$ diretamente das velocidades de consumo dos monômeros, então ela é idêntica à da Eq. [199](#eq:poly_mayolewis) por construção.

###### Massa molar pelo método pseudocinético

As médias de massa molar são obtidas tratando a copolimerização como uma homopolimerização com constantes de velocidade pseudocinéticas (ponderadas pelas frações de radicais) . A constante de pseudopropagação é $\bar{k}_p = R_p/(\mu_0\,[M])$ com $[M] = [M_1]+[M_2]$, a constante média de transferência de cadeia para o monômero é $\bar{k}_{trM} = \phi_1 k_{trM,1} + \phi_2 k_{trM,2}$, e a massa média da unidade repetitiva é


<a id="eq:poly_mbar"></a>

\[
\bar{M} = F_1\,M_{0,1} + (1 - F_1)\,M_{0,2}\tag{200}
\]


As Equações [190](#eq:poly_alpha)–[196](#eq:poly_mnmw) então se aplicam com $k_p \to \bar{k}_p$, $M_0 \to \bar{M}$ e os termos de transferência construídos a partir das constantes médias. As razões de reatividade não são alteradas pela transferência de cadeia nem pelo efeito gel, então a composição e a massa molar ficam desacopladas: a composição sempre segue a Eq. [199](#eq:poly_mayolewis), enquanto a transferência e o efeito gel atuam apenas sobre o comprimento da cadeia.

##### Efeito gel (Trommsdorff) {#sec:poly_gel}

Em conversões altas, o meio fica mais viscoso e a terminação das cadeias passa a ser controlada pela difusão, o que causa autoaceleração . Isso é representado por um fator multiplicativo $g(X) \in (0,1]$ na constante de terminação e, opcionalmente, na constante de propagação perto da vitrificação (o efeito vítreo), com a forma empírica exponencial-polinomial


<a id="eq:poly_gel"></a>

\[
g(X) = \exp\!\left[-\left(c_1 X + c_2 X^2 + c_3 X^3\right)\right]\tag{201}
\]


de modo que $k_t(X) = k_{t,0}\,g_t(X)$ e $k_p(X) = k_{p,0}\,g_p(X)$. Como os fatores dependem da conversão, que por sua vez depende deles, eles são resolvidos por uma iteração de ponto fixo em torno dos balanços do reator; com o modelo padrão desativado ($g \equiv 1$), a cinética não se altera. Um $k_t$ menor aumenta tanto a conversão quanto a massa molar, o que reproduz a autoaceleração observada.

##### Operação em escoamento pistonado e em batelada {#sec:poly_pfr}

Um reator de escoamento pistonado (ou, de forma equivalente, um reator em batelada, com o tempo de residência lido como o tempo de reação) não é perfeitamente misturado na direção do escoamento, então a composição *deriva* à medida que a conversão aumenta. Os balanços do monômero, do iniciador, dos momentos das cadeias mortas e do monômero incorporado são integrados ao longo do tempo de residência por um método de Runge-Kutta de quarta ordem, com a cinética instantânea das Seções [CSTR em estado estacionário](#sec:poly_cstr) e [Copolimerização binária (modelo terminal)](#sec:poly_copolymer) avaliada ponto a ponto. O reator informa tanto a composição *instantânea* (o valor de Mayo-Lewis na razão local entre os monômeros, que muda ao longo do reator) quanto a composição *acumulada* (a média sobre todo o polímero formado),


<a id="eq:poly_cumcomp"></a>

\[
F_1^{\mathrm{cum}} = \frac{\Psi_1}{\Psi_1 + \Psi_2}\tag{202}
\]


onde $\Psi_i$ é o total de mols do monômero $i$ incorporado às cadeias. Para uma alimentação não azeotrópica, as duas divergem à medida que o monômero mais reativo se esgota; na composição azeotrópica ($F_1 = f_1$), a composição não deriva. A polidispersidade acumulada se alarga além do limite instantâneo de combinação de $3/2$ à medida que a batelada acumula cadeias formadas em condições variáveis.

##### Operação em semibatelada e controle da composição {#sec:poly_semibatch}

Em um reator semibatelada, o inventário cresce à medida que a alimentação é adicionada, então os balanços são escritos sobre as quantidades totais (mols, volume) em vez das concentrações e são integrados no tempo. A política de alimentação é uma carga inicial mais vazões molares e volumétricas constantes de alimentação durante uma janela de alimentação. Quando o monômero mais reativo é dosado durante a batelada, a razão entre os monômeros no reator e, portanto, a composição instantânea do copolímero se mantêm aproximadamente constantes. Esse é o caminho industrial para um copolímero uniforme. No limite de *falta* de monômero (um fluxo alto de radicais e uma alimentação lenta), os monômeros reagem tão rápido quanto são alimentados, então a composição do copolímero é igual à composição da *alimentação*, e não ao valor de Mayo-Lewis para essa razão, e a deriva é suprimida.

##### Modo dinâmico {#sec:poly_dynamic}

Quando o fluxograma é resolvido em modo dinâmico, o integrador do DWSIM avança o reator como um inventário bem misturado: em cada passo de integração, a alimentação de entrada é adicionada ao inventário, a reação é integrada ao longo do passo, e a conversão, as médias de massa molar e a composição são atualizadas a partir do estado acumulado. Se o vaso for carregado e a alimentação for depois cortada, o modelo reproduz a trajetória da batelada; se a alimentação for dosada, ele reproduz a trajetória da semibatelada. O passo é subintegrado internamente, então um passo de integração grande continua preciso. A operação é isotérmica.

##### Balanço de energia {#sec:poly_energy}

O calor liberado pela polimerização é proporcional ao monômero convertido,


<a id="eq:poly_qgen"></a>

\[
\dot{Q}_{\mathrm{gen}} = \dot{n}_{\mathrm{conv}}\,(-\Delta H_p)\tag{203}
\]


onde $\dot{n}_{\mathrm{conv}}$ é a vazão molar de monômero adicionado às cadeias (os dois monômeros no modo de copolímero) e $\Delta H_p < 0$ é o calor de polimerização por mol de monômero. Na operação isotérmica ou com temperatura de saída especificada, a carga térmica mantém o reator na temperatura definida, $\dot{Q} = \dot{m}\,c_p\,(T_r - T_{\mathrm{in}}) - \dot{Q}_{\mathrm{gen}}$ (negativa quando o calor é removido, o caso usual de uma polimerização exotérmica). Na operação adiabática, o calor não é removido, e a elevação de temperatura e a conversão ficam acopladas pela Eq. [203](#eq:poly_qgen) e pelas constantes de Arrhenius; elas são resolvidas em conjunto até um ponto fixo.

###### Balanço de massa

O polímero formado carrega a massa do monômero que reagiu, tomada na massa molar do componente monômero, mais a massa do iniciador consumido, cujos fragmentos se tornam grupos terminais das cadeias. O polímero que já está presente na alimentação mantém sua massa e sai como mols do mesmo componente na nova $M_n$. Portanto, a vazão mássica do produto é igual à vazão mássica da alimentação, e o monômero não reagido no produto corresponde à conversão informada.

##### Emissão da distribuição de massas molares {#sec:poly_mwd}

Por padrão, o polímero sai do reator como um único componente agrupado cuja massa molar é definida como $M_n$. Opcionalmente, o reator emite uma distribuição real de massas molares: a distribuição de Schulz-Zimm ou log-normal que reproduz as $M_n$ e $M_w$ calculadas é discretizada em um conjunto de cortes de pseudocomponentes que compartilham os parâmetros do polímero base, e a massa reagida é distribuída entre os cortes de modo que tanto a massa total quanto a massa molar média numérica sejam preservadas. Com um conjunto de cortes não voláteis, o pacote de propriedades a jusante consegue resolver a desvolatilização (a remoção do monômero residual enquanto o polímero permanece no líquido). Cada corte é um clone do polímero base na sua própria massa molar, com as correlações de capacidade calorífica escaladas da mesma forma, então todos os cortes compartilham a capacidade calorífica específica do polímero base.

##### Parâmetros do modelo {#sec:poly_parameters}

###### Configuração







| **Parâmetro**           | **Símbolo**    | **Unidade SI** |
|:------------------------|:---------------|:---------------|
| Volume do reator        | $V$          | m$^3$        |
| Temperatura de operação | $T_r$        | K              |
| Calor de polimerização  | $\Delta H_p$ | J mol$^{-1}$ |
| Eficiência do iniciador | $f$          | –              |



###### Constantes de velocidade de Arrhenius

Cada constante é informada como um fator pré-exponencial $A$ e uma energia de ativação $E$: decomposição do iniciador ($k_d$), propagação ($k_p$), terminação por combinação ($k_{tc}$) e por desproporcionamento ($k_{td}$), transferência para o monômero ($k_{trM}$) e transferência para o solvente ($k_{trS}$). No modo de copolímero, o segundo monômero acrescenta sua constante de propagação $k_{p,22}$, sua constante de transferência para o monômero, sua massa molar e as duas razões de reatividade $r_1$, $r_2$. Um conjunto predefinido de estireno/AIBN (homopolímero) e um de estireno/metacrilato de metila (copolímero) são fornecidos como pontos de partida e devem ser substituídos por dados do sistema de interesse.

###### Efeito gel e distribuição

O modelo de efeito gel vem desativado por padrão. Quando ele é ativado, o usuário informa os coeficientes de terminação $c_1$, $c_2$, $c_3$ (e, opcionalmente, os coeficientes de propagação) da Eq. [201](#eq:poly_gel). A emissão da distribuição é controlada pelo número de cortes e pela forma da distribuição.

##### Hipóteses e limitações

1.  **Meio homogêneo e isotérmico**: o conteúdo do reator é uma única fase bem misturada (CSTR, semibatelada, dinâmico) ou uma corrente em escoamento pistonado (PFR), a uma temperatura uniforme. O modelo não representa as polimerizações em emulsão, em suspensão e por precipitação.

2.  **Radicais em estado pseudoestacionário**: a população de radicais vivos segue a Eq. [187](#eq:poly_mu0); supõe-se que o tempo de vida do radical seja muito menor que o tempo do reator ou do passo.

3.  **Fechamento de cadeias longas / distribuição mais provável**: os momentos dos radicais vivos são fechados com a distribuição mais provável, exata no limite de cadeias longas.

4.  **Modelo de copolimerização terminal**: a reatividade depende apenas da unidade terminal; o modelo não inclui os efeitos da unidade penúltima. A massa molar usa a média pseudocinética, e a transferência para o monômero é considerada independente de qual monômero é abstraído.

5.  **Densidade constante**: a vazão volumétrica (e, na semibatelada, o volume do inventário) é aditiva na alimentação; a variação de volume com a reação é desprezada.

6.  **Efeito gel empírico**: os fatores de gel e de vitrificação são uma correlação empírica em função da conversão (Eq. [201](#eq:poly_gel)); os coeficientes são específicos de cada sistema e precisam ser ajustados a dados.

##### Procedimento de solução numérica

1.  Ler as condições da alimentação e as vazões molares do monômero, do iniciador e do solvente opcional; calcular as concentrações de entrada e o tempo de residência $\theta = V/Q$.

2.  Determinar a temperatura de reação $T_r$ a partir do modo de operação (isotérmico, temperatura de saída ou adiabático); na operação adiabática, iterar $T_r$ e a conversão até um ponto fixo por meio do balanço de energia.

3.  Resolver a cinética em $T_r$:

    1.  *CSTR:* os balanços em forma fechada (Eqs. [188](#eq:poly_initiator)–[195](#eq:poly_deadmoments)), com um ponto fixo externo para os fatores de gel e, no modo de copolímero, uma iteração interna para os balanços acoplados dos monômeros.

    2.  *PFR / batelada:* integrar os balanços ao longo do tempo de residência por Runge-Kutta.

    3.  *Semibatelada / dinâmico:* integrar os balanços de quantidades totais no tempo, adicionando a alimentação a cada passo.

4.  Calcular $M_n$, $M_w$, o PDI (Eq. [196](#eq:poly_mnmw)) e, no modo de copolímero, a composição (Eq. [199](#eq:poly_mayolewis) ou [202](#eq:poly_cumcomp)).

5.  Aplicar o balanço de energia (Eq. [203](#eq:poly_qgen)) e definir a carga térmica.

6.  Escrever a saída: monômero(s) e iniciador não reagidos, mais o polímero (o monômero que reagiu e o iniciador consumido, e qualquer polímero da alimentação com a sua própria massa) como um componente agrupado em $M_n$ ou como a distribuição emitida.

##### Fluxo de trabalho típico

1.  Adicione o polímero produto ao fluxograma como um componente não volátil (por exemplo, um polímero PC-SAFT) e adicione o(s) monômero(s) e o iniciador.

2.  Insira o bloco *Reator de Polimerização* (*Polymerization Reactor*) e conecte as correntes de alimentação, de produto e (na operação isotérmica ou com temperatura de saída especificada) de energia.

3.  No editor, selecione o modelo de escoamento (CSTR, PFR/batelada) e o modo de operação (isotérmico, adiabático, temperatura de saída). Atribua os componentes monômero, iniciador, solvente opcional e polímero produto; para um copolímero, atribua também o segundo monômero e as razões de reatividade.

4.  Carregue um conjunto predefinido ou informe as constantes de Arrhenius, a eficiência do iniciador, o calor de polimerização e (opcionalmente) os coeficientes de efeito gel.

5.  Para emitir uma distribuição de massas molares, defina o número de cortes e a forma, gere os cortes e ative a emissão da distribuição.

6.  Execute a simulação e leia a conversão, $M_n$, $M_w$, o PDI e a composição do copolímero na aba **Resultados** (*Results*). Para um estudo transiente, configure uma programação dinâmica e acompanhe a conversão e a massa molar ao longo do tempo.

##### Exemplo resolvido

Uma polimerização de estireno em massa, iniciada por AIBN a 60 °C em um CSTR com tempo de residência de uma hora e 0.02 mol L$^{-1}$ de iniciador, fornece uma conversão de poucos por cento, uma massa molar média numérica da ordem de $10^5$ g mol$^{-1}$ e uma polidispersidade próxima do limite de combinação de $1.5$, um pouco alargada pela transferência para o monômero. Se o estireno for substituído por uma alimentação de estireno/metacrilato de metila e forem atribuídas as razões de reatividade $r_1 = 0.52$, $r_2 = 0.46$, o reator produz um copolímero quase alternado (as duas razões são menores que um): para uma alimentação equimolar, a composição instantânea fica próxima de $0.5$, e a mesma alimentação operada como batelada até alta conversão mostra a fração de estireno derivando para baixo à medida que o monômero mais rápido se esgota, enquanto uma alimentação semibatelada com falta de monômero na razão desejada mantém a composição constante.

#### Despressurização de vasos (blowdown) {#sec:vessel_depressurization}

##### Visão geral {#visão-geral-19}

A ferramenta **Despressurização de Vasos** (*Vessel Depressurization*), no menu Dinâmica (*Dynamics*), nas interfaces clássica e multiplataforma, calcula o histórico de pressão, temperatura, vazão liberada e temperatura da parede de um vaso que é despressurizado através de um orifício de restrição ou de uma válvula de blowdown, ou que está exposto a um incêndio em poça enquanto alivia. Ela responde às perguntas que um estudo de despressurização faz no sentido da API Standard 521 : quanto tempo o vaso leva para atingir uma pressão-alvo, quais são as menores temperaturas do fluido e do metal (a verificação da temperatura mínima de projeto do metal), que vazão de alívio um incêndio impõe e quanto se aquece o metal não molhado.

A ferramenta usa como origem uma corrente de matéria do fluxograma, que fornece a composição e o pacote de propriedades (na interface clássica, ela também pode ser anexada a uma corrente por meio de Utilitários, Adicionar Utilitário (*Utilities, Add Utility*)). Todo o resto é informado no próprio utilitário: pressão e temperatura iniciais, nível inicial de líquido, orientação e dimensões do vaso, tipo de tampo, espessura e material da parede, altura do bocal de saída, diâmetro do orifício e coeficiente de descarga (ou o $C_v$ de uma válvula), contrapressão, tempo de abertura da válvula, caso térmico (adiabático, incêndio ou isotérmico), temperatura ambiente, parâmetros de incêndio da API 521, passo de tempo e duração. Os resultados são um resumo (tempo até a pressão de parada, vazão de pico, massa liberada, temperaturas mínimas do fluido e da parede, temperatura máxima da parede seca), três gráficos (pressão, temperaturas, vazão liberada) e as séries temporais completas, que podem ser exportadas.

O utilitário executa os mesmos modelos dinâmicos de vaso e de válvula que um fluxograma dinâmico usa; ele monta um fluxograma privado com um vaso, uma válvula de blowdown e um sumidouro, e o integra com o integrador padrão. Por isso, as propriedades dinâmicas descritas a seguir também estão disponíveis em um bloco de vaso em uma simulação dinâmica.

##### Conteúdo do vaso

O vaso é um volume rígido $V$ que contém uma massa $m$ do fluido a uma temperatura $T$ e uma pressão $P$ uniformes. Ao longo de um passo de tempo $\Delta t$, o conteúdo varia de acordo com as vazões de entrada e de saída,


\[
m_{1} = m_{0} + \sum_{\text{in}} \dot{m}_{i}\,\Delta t
              - \sum_{\text{out}} \dot{m}_{o}\,\Delta t ,
\]


e, com a propriedade **Rigorous Energy Balance (UV)** ativada, a energia interna varia de acordo com a entalpia que entra e sai e com o calor recebido através da parede,


<a id="eq:blowdown_uv"></a>

\[
U_{1} = m_{0}\,h_{0} - P_{0}\,V
            + \sum_{\text{in}} \dot{m}_{i} h_{i}\,\Delta t
            - \sum_{\text{out}} \dot{m}_{o} h_{o}\,\Delta t
            + Q\,\Delta t .\tag{204}
\]


O novo estado é a solução de um flash volume-energia interna: a temperatura e a pressão nas quais a mistura de massa $m_{1}$ ocupa exatamente $V$ com a energia interna $U_{1}$. O flash é resolvido como uma busca externa na temperatura, fechada por um flash volume-temperatura para a pressão, de modo que o conteúdo fica sempre na própria superfície pressão-volume-temperatura-energia do pacote de propriedades. Por isso, um gás que se expande através do orifício se resfria ao longo da isentrópica corrigida pelo calor que recebe, um líquido em ebulição se resfria ao longo da sua curva de bolha, e um incêndio aquece o conteúdo e eleva a sua pressão. Com o balanço de energia desativado, o comportamento antigo é mantido: o conteúdo passa por um flash a temperatura constante, que é o caso isotérmico.

Dois detalhes dos flashes de volume são importantes para um blowdown. Um componente puro (ou uma mistura com mais de 99.9 % de um componente, como acaba ficando um inventário de CO$_2$ ou de vapor d’água após o esgotamento) não tem uma janela de pressão bifásica: a uma dada temperatura, ele é líquido acima da sua pressão de vapor, vapor abaixo dela e qualquer divisão exatamente nela. O flash volume-temperatura trata esse caso com a pressão de bolha do pacote e a regra da alavanca entre os volumes do líquido saturado e do vapor saturado. Um líquido comprimido obtém o seu volume saturado da correlação de densidade de líquido do pacote e a sua compressão da equação de estado, para que a pressão, o volume e a energia interna venham de uma única superfície consistente; a correção de pressão das correlações de densidade é rígida demais perto do ponto crítico e, se for usada sozinha, faz um vaso cheio de líquido perder a maior parte da sua pressão no primeiro passo. Acima do lugar geométrico crítico da mistura, onde o ponto de bolha não existe, a fase densa obtém o seu volume da equação de estado.

A propriedade **Minimum Pressure** é um piso: um vaso ventilado para a atmosfera, ou equipado com um quebrador de vácuo, permanece nessa pressão e mantém o seu nível de líquido depois que o blowdown termina.

##### Saídas

O nível de líquido resulta do volume de líquido do flash e da geometria do vaso (cilindro vertical ou horizontal com os tampos selecionados). A saída de gás conduz vapor enquanto o nível está abaixo do seu bocal e líquido depois que o nível o alcança, com uma mistura ponderada pela massa ao longo de uma faixa curta de transição, para que a integração nunca veja um degrau. Com o bocal no topo (o padrão), um vaso cheio de líquido é despressurizado como líquido até que se forme um espaço de gás; com o bocal a meia altura, uma tubulação despressurizada por um furo na sua extremidade deixa passar líquido até que o nível caia abaixo do furo; um bocal abaixo do topo é tratado como um furo que abrange o seu próprio diâmetro, então a saída deixa passar uma mistura enquanto o nível está dentro dele. Com a opção **Gas Outlet Homogeneous**, a saída retira o conteúdo com o seu título global enquanto as duas fases existem, o que corresponde ao escoamento bifásico homogêneo de uma tubulação despressurizada por um furo na sua extremidade, onde o escoamento arrasta o líquido até o furo. A saída de líquido é a imagem espelhada: ela conduz líquido enquanto o nível está acima do seu bocal e gás depois que o nível cai abaixo dele, o que corresponde ao caso de blow-by de gás para o qual um sistema de baixa pressão a jusante precisa ser verificado. A fração de gás da saída de líquido e a fração de líquido da saída de gás são informadas como propriedades somente leitura.

##### Orifício de blowdown

A válvula de blowdown é um bloco de válvula no modo $K_v$ com a opção **Use Orifice Flow**, definida pelo seu diâmetro $d$ e pelo seu coeficiente de descarga $C_d$. A vazão mássica é a de um bocal em equilíbrio homogêneo sobre a própria isentrópica do pacote de propriedades. O fluido se expande do estado do vaso $(h_{0}, s_{0})$ até uma pressão na garganta $P_{t}$ ao longo da isentrópica, e o fluxo mássico é


<a id="eq:blowdown_hem"></a>

\[
G(P_{t}) = \frac{\sqrt{2\,\left[h_{0} - h(P_{t}, s_{0})\right]}}
                    {v(P_{t}, s_{0})} ,
    \qquad
    \dot{m} = C_d\,\frac{\pi d^{2}}{4}\,\max_{P_{2} \le P_{t} \le P_{1}} G(P_{t}) ,\tag{205}
\]


onde $v$ é o volume específico da mistura (possivelmente bifásica) na garganta. O fluxo aumenta à medida que a pressão na garganta cai, até que a mistura atinja a sua própria velocidade do som; ali o escoamento fica bloqueado e deixa de responder à contrapressão. Para um gás ideal, isso se reduz à fórmula clássica do bocal com a razão crítica de pressão $(2/(k+1))^{k/(k-1)}$. Para um fluido supercrítico denso ou um líquido que sofre flash, o bloqueio fica muito acima da razão do gás ideal, e esse é o caso para o qual uma válvula de blowdown ou um vazamento em uma linha de alta pressão precisa ser dimensionado . A pressão na garganta é buscada pelo método da seção áurea sobre o logaritmo da pressão, ou por uma subida de encosta curta a partir da garganta do passo de tempo anterior, e é informada pela válvula. Quando o flash isentrópico não pode ser seguido, as formas fechadas são usadas como alternativa: o bocal de gás ideal para um gás e $C_d A \sqrt{2 \rho \Delta P}$ para um líquido. A abertura da válvula pode ser variada linearmente ao longo de um tempo dado, o que escala a área aberta.

Uma válvula definida pelo seu coeficiente de vazão usa, em vez disso, as fórmulas de dimensionamento ISA/IEC 60534 do bloco de válvula, com bloqueio para gás e a forma bifásica para uma entrada mista.

##### Parede e transferência de calor

Com a propriedade **Split Wall (Wetted/Dry)** ativada, a parede é composta de dois segmentos de metal, o molhado pelo líquido e o que está em contato com o vapor, com áreas que acompanham o nível de líquido. Cada segmento é uma placa de condução unidimensional ao longo da espessura da parede, discretizada em três a doze nós e integrada implicitamente (Euler implícito com uma solução tridiagonal), para que paredes finas não precisem de um passo de tempo menor que o do próprio vaso. O nó interno troca calor com o fluido através do coeficiente de película da fase com que está em contato, e o nó externo troca calor com o ambiente através do coeficiente externo e recebe qualquer fluxo solar ou de incêndio. As temperaturas da superfície interna são as que são informadas e acompanhadas como as temperaturas mínimas da parede molhada e da parede seca, que é o que um termopar ou uma verificação da temperatura mínima de projeto do metal examina; o nó mais quente do segmento seco fornece a temperatura máxima da parede seca no caso de incêndio.

Um vaso parado não tem convecção forçada, então os coeficientes de película são os da convecção natural turbulenta em uma parede,


<a id="eq:blowdown_natconv"></a>

\[
\mathrm{Nu} = 0.13\,(\mathrm{Gr}\,\mathrm{Pr})^{1/3}
    \quad \Rightarrow \quad
    h = 0.13\,k\left(\frac{g\,\beta\,|T_{w} - T|\,\rho^{2}}{\mu^{2}}\,\mathrm{Pr}\right)^{1/3} ,\tag{206}
\]


na qual a escala de comprimento se cancela . As propriedades são as do líquido para o segmento molhado e as do vapor para o segmento seco, avaliadas na pressão do vaso, então o coeficiente do lado do gás cai com a densidade à medida que o vaso se esvazia. Um piso de 50 e de 5 W/(m$^2$K) impede que a troca se anule. O **Internal Heat Transfer Factor** multiplica os dois coeficientes; ele é o ajuste para um estudo de sensibilidade, e a validação abaixo mostra o efeito de um fator de 0.5 a 0.7 em um blowdown frio. Quando o perfil térmico do vaso é definido com um coeficiente global informado pelo usuário, esse valor é usado para os dois segmentos.

No caso de incêndio, o calor absorvido pelo líquido segue a API 521 ,


<a id="eq:blowdown_fire"></a>

\[
Q_{\text{fire}} = C\,F\,A_{w}^{0.82} ,\tag{207}
\]


com $C = 43\,200$ W/m$^{1.64}$ quando há drenagem adequada e combate imediato ao incêndio e $70\,900$ nos demais casos, $F$ o fator ambiental e $A_{w}$ a área molhada até 7.6 m acima do piso, contada a partir da **Vessel Bottom Elevation**. O metal molhado permanece na temperatura do líquido, como a API 521 supõe para uma parede em contato com líquido em ebulição. A parede seca recebe o **Fire Dry Wall Heat Flux** informado pelo usuário na sua face externa e passa calor ao vapor através da placa de condução, então o vapor fica superaquecido e a temperatura do metal não molhado é acompanhada.

##### Integração

O vaso é integrado com um passo explícito de primeira ordem do comprimento escolhido; os flashes e a parede são resolvidos implicitamente dentro do passo. Um passo de 0.5 a 1 s é adequado para um blowdown de gás de alguns minutos; um vaso cheio de líquido, cuja pressão cai megapascals por quilograma liberado, precisa de 0.1 a 0.2 s até que se forme um espaço de gás. A execução para na duração dada ou quando a pressão de parada é atingida, e um aviso é emitido se a integração parar antes.

##### Validação

O modelo foi verificado contra uma solução em forma fechada, contra o seu próprio pacote de propriedades e contra os casos publicados a seguir. Todas as execuções usam o pacote Peng-Robinson. Os testes fazem parte do conjunto de testes do motor de cálculo (`DepressurizationValidationTests`), então os números são reproduzidos em cada compilação.

###### Blowdown de gás ideal

O blowdown adiabático de um gás ideal através de um orifício bloqueado tem uma forma fechada: com $a = (C_d A/V)\,c_0\,\psi$, $\psi = (2/(k+1))^{(k+1)/(2(k-1))}$ e $c_0 = \sqrt{k R T_0/M}$,


\[
\frac{P}{P_0} = \left[1 + \tfrac{k-1}{2}\,a\,t\right]^{-2k/(k-1)},
    \qquad
    \frac{T}{T_0} = \left[1 + \tfrac{k-1}{2}\,a\,t\right]^{-2} .
\]


O metano a 10 bar e 300 K está a menos de 2 % do comportamento ideal. Ao longo de um blowdown de 280 s até 2 bar, o modelo acompanha a curva de pressão com desvio inferior a 0.8 % e a temperatura com desvio inferior a 5 K (a forma fechada usa um $k$ constante; o $c_p$ do pacote varia com a temperatura).

###### Isentrópica de gás real

Com a parede desativada, o conteúdo de um blowdown precisa permanecer na isentrópica do pacote de propriedades. Um blowdown de 60 a 5 bar de um gás real fica a menos de 1.4 K da temperatura que um flash pressão-entropia fornece na mesma pressão, e essa é a deriva do passo explícito.

###### Blowdown de nitrogênio de Haque et al. {#blowdown-de-nitrogênio-de-haque-et-al.}

Haque, Richardson, Saville, Chamberlain e Shirvill despressurizaram nitrogênio a partir de 150 bar e cerca de 20 $^{\circ}$C em um vaso vertical de 0.273 m DI $\times$ 1.524 m com parede de aço carbono de 25 mm, através de um orifício de 6.35 mm no topo; o registro é redesenhado na revisão de Shafiq et al. , Fig. 5b, como variações em relação à temperatura inicial. A Tabela [9](#tab:blowdown_haque) compara a execução com a figura. A parede é reproduzida, a pressão é reproduzida, e o mínimo do gás fica 15 a 20 K mais quente que o medido com o coeficiente de convecção natural estimado; um fator de 0.6 a 0.7 sobre o coeficiente reproduz a curva medida do gás, e é por isso que o fator é exposto. O limite adiabático é dado como referência.



<a id="tab:blowdown_haque"></a>



| Grandeza | Medido | Modelo, fator 1.0 | Modelo, fator 0.5 | Adiabático |
|:---|:--:|:--:|:--:|:--:|
| Queda da temperatura do gás no seu mínimo | 108 K em $\approx$<!-- -->40 s | 90 K em 32 s | 115 K em 42 s | 230 K |
| Queda da temperatura do gás em 100 s | 60 K | 43 K | 76 K | 214 K |
| Queda da temperatura da parede interna | 5.5 K | 4 K | 2.6 K | 0 |
| Tempo até a pressão atmosférica | $\approx$<!-- -->100 s | 2 bar em 82 s, 1 bar em 100 s | 2 bar em 84 s | 2 bar em 78 s |

Tabela 9: Blowdown de nitrogênio de Haque et al. : 150 bar, orifício de 6.35 mm, 0.0892 m$^3$, parede de 25 mm.



###### Blowdown de CO$_2$ de Fredenhagen e Eggers

Fredenhagen e Eggers despressurizaram CO$_2$ com uma impureza de nitrogênio a partir de um vaso de 0.05 m$^3$, cheio de líquido e com saída no topo (0.242 m DI), a 14 MPa e 298 K, através de um orifício de 17 mm$^2$; os transientes de pressão e de temperatura são redesenhados em , Figs. 10 e 11. O teor de nitrogênio não é dado na revisão e foi inferido a partir da mudança de inclinação do registro de pressão em 8 MPa, o fim da etapa com o vaso cheio de líquido: 6 mol% fornece uma pressão de bolha de 7.3 MPa a 286 K, e a curva de bolha de Peng-Robinson termina entre 7 e 8 % nessa temperatura. O vaso foi simulado com uma parede de aço carbono de 25 mm e $C_d = 0.8$. A Tabela [10](#tab:blowdown_co2) apresenta a comparação para CO$_2$ puro e para a mistura inferida. A etapa bifásica, que é a de interesse, é reproduzida com desvio inferior a 0.5 MPa e 5 K até 100 s. A duração da etapa com o vaso cheio de líquido está correta para CO$_2$ puro e curta demais para a mistura, cuja fase densa o Peng-Robinson torna compressível demais perto do lugar geométrico crítico; no fim da execução, a mistura se resfria rápido demais à medida que se aproxima do ponto triplo do CO$_2$, que o modelo não representa.



<a id="tab:blowdown_co2"></a>



| Grandeza | Medido | CO$_2$ puro | CO$_2$ + 6 % N$_2$ |
|:---|:--:|:--:|:--:|
| Fim da etapa com o vaso cheio de líquido | $\approx$<!-- -->3 s, a 8 MPa | 3.5 s, a 4.8 MPa | $<$<!-- -->1 s, a 6.7 MPa |
| Pressão em 20 / 40 / 80 s, MPa | 5.6 / 3.9 / 2.05 | 4.0 / 3.3 / 2.2 | 4.8 / 3.4 / 1.9 |
| Temperatura em 20 / 40 / 80 s, K | 277 / 270 / 255 | 279 / 271 / 257 | 275 / 266 / 251 |
| Temperatura em 150 s, K | 236 | 241 | 225 |

Tabela 10: Blowdown de CO$_2$ de Fredenhagen e Eggers : 0.05 m$^3$, 14 MPa, 298 K, orifício de 17 mm$^2$, vaso cheio de líquido.



###### Vazões de etileno por furos de Saville, Richardson e Barker

Saville, Richardson e Barker calcularam com o programa BLOWDOWN a vazão de etileno a 10 $^{\circ}$C de um duto através de furos de 10 e 50 mm para a atmosfera, com o fluido supercrítico (90, 79, 69 e 59.6 bar) ou gasoso (44 e 28 bar), e verificaram que o furo fica bloqueado mesmo para a fase densa toda líquida, a uma pressão na garganta de 41 a 45 bar, muito acima da razão crítica do gás ideal. Estas são previsões de um modelo de equilíbrio homogêneo, e não medições, então a comparação da Tabela [11](#tab:blowdown_ethylene) é entre duas implementações da mesma física. O modelo de orifício da equação ([205](#eq:blowdown_hem)) com $C_d = 1$ reproduz as vazões com desvio inferior a 8 % para a fase densa e a 3 % para o gás, e a garganta da fase densa com desvio inferior a 4 bar. O modelo fica 3 a 8 % acima na fase densa, o que é coerente com a densidade de Peng-Robinson a 90 bar (367 kg/m$^3$, cerca de 6 % abaixo do valor real). Nos casos de gás, a curva de fluxo é bimodal, com um máximo do lado do gás perto de 27 bar e um máximo bifásico perto de 15 bar da mesma altura; o artigo informa o bifásico.



<a id="tab:blowdown_ethylene"></a>



| $P_0$ (bar) | Furo (mm) | Estado | $\dot{m}$ BLOWDOWN (kg/s) | $\dot{m}$ DWSIM (kg/s) | Desvio | $P_t$ BLOWDOWN (bar) | $P_t$ DWSIM (bar) |
|:--:|:--:|:--:|:--:|:--:|:--:|:--:|:--:|
| 90 | 10 | densa | 4.40 | 4.75 | +7.9 % | 41.4 | 37.9 |
| 79 | 10 | densa | 3.80 | 4.05 | +6.5 % | 43.1 | 39.4 |
| 69 | 10 | densa | 3.20 | 3.31 | +3.4 % | 45.4 | 41.1 |
| 59.6 | 10 | densa | 2.30 | 2.45 | +6.4 % | n/d | 43.6 |
| 44 | 10 | gás | 0.95 | 0.98 | +2.7 % | 15.5 | 27.3 |
| 28 | 10 | gás | 0.55 | 0.56 | +2.6 % | n/d | 15.7 |
| 90 | 50 | densa | 114 | 118 | +3.6 % | 45.4 | 37.8 |
| 44 | 50 | gás | 24 | 24.4 | +1.7 % | 17.7 | 27.4 |

Tabela 11: Etileno a 283 K através de um furo para a atmosfera, $C_d = 1$: previsões do BLOWDOWN comparadas com o modelo de orifício. $\dot{m}$ é a vazão mássica e $P_t$ a pressão na garganta.



###### Blowdown de duto de GLP de Richardson e Saville

Richardson e Saville compararam o BLOWDOWN com os testes de Isle of Grain, nos quais linhas de 100 m cheias de GLP (95 mol% de propano, 5 % de butano) foram despressurizadas através de orifícios na sua extremidade. O teste P47 usou a linha de 154 mm DI (parede de 7.3 mm, 1.86 m$^3$) a 21.3 bar e 14.6 $^{\circ}$C, com ambiente a 15.4 $^{\circ}$C e um orifício nominal de 50 mm para o qual o artigo adota um diâmetro equivalente de 70.4 mm e $C_d = 0.80$. O orifício é pequeno em relação ao diâmetro interno, e o artigo observa que as pressões nas extremidades aberta e fechada praticamente coincidem neste teste, então a linha pode ser tratada como um vaso. O BLOWDOWN considera o escoamento ao longo da linha como bifásico homogêneo, e a Tabela [12](#tab:blowdown_lpg) compara o registro medido (Fig. 4 do artigo, extremidade fechada) com o modelo executado da mesma forma, com a saída retirando o título global, e com a execução estratificada, na qual o furo deixa passar a fase que está no seu nível. A execução homogênea acompanha a medição até cerca de 60 s, com desvio inferior a 0.6 bar, 3 K e 0.07 t; depois ela esvazia a linha, como a previsão do BLOWDOWN também fazia, enquanto o inventário medido mantém um resíduo de cerca de 0.1 t porque o orifício atua como uma barragem, e a pressão e a temperatura medidas caem mais devagar no final. A execução estratificada retém o líquido abaixo do furo e deixa a pressão cair rápido demais, e é por isso que a opção homogênea existe.



<a id="tab:blowdown_lpg"></a>



<table>
<caption>Tabela 12: Teste P47 de Isle of Grain <span class="citation" data-cites="Richardson1996"></span>: GLP, 21.3 bar, 14.6 <span class="math inline">\(^{\circ}\)</span>C, orifício equivalente de 70.4 mm, <span class="math inline">\(C_d = 0.80\)</span>. Pressão e temperatura na extremidade fechada; inventário em toneladas. A pressão medida em 0 s é o valor após a expansão do líquido comprimido, que dura menos de um segundo.</caption>
<tbody>
<tr>
<td style="text-align: center;">Tempo (s)</td>
<td colspan="3" style="text-align: center;">Medido</td>
<td colspan="3" style="text-align: center;">Modelo, saída homogênea</td>
</tr>
<tr>
<td style="text-align: center;"></td>
<td style="text-align: center;"><span class="math inline">\(P\)</span> (bar)</td>
<td style="text-align: center;"><span class="math inline">\(T\)</span> (<span class="math inline">\(^{\circ}\)</span>C)</td>
<td style="text-align: center;">Inventário (t)</td>
<td style="text-align: center;"><span class="math inline">\(P\)</span> (bar)</td>
<td style="text-align: center;"><span class="math inline">\(T\)</span> (<span class="math inline">\(^{\circ}\)</span>C)</td>
<td style="text-align: center;">Inventário (t)</td>
</tr>
<tr>
<td style="text-align: center;">0</td>
<td style="text-align: center;">7.4</td>
<td style="text-align: center;">14.6</td>
<td style="text-align: center;">0.95</td>
<td style="text-align: center;">21.3</td>
<td style="text-align: center;">14.6</td>
<td style="text-align: center;">0.97</td>
</tr>
<tr>
<td style="text-align: center;">20</td>
<td style="text-align: center;">7.0</td>
<td style="text-align: center;">11</td>
<td style="text-align: center;">0.60</td>
<td style="text-align: center;">6.4</td>
<td style="text-align: center;">11.7</td>
<td style="text-align: center;">0.64</td>
</tr>
<tr>
<td style="text-align: center;">40</td>
<td style="text-align: center;">6.3</td>
<td style="text-align: center;">5</td>
<td style="text-align: center;">0.37</td>
<td style="text-align: center;">5.8</td>
<td style="text-align: center;">8.1</td>
<td style="text-align: center;">0.36</td>
</tr>
<tr>
<td style="text-align: center;">60</td>
<td style="text-align: center;">5.0</td>
<td style="text-align: center;">–3</td>
<td style="text-align: center;">0.22</td>
<td style="text-align: center;">4.5</td>
<td style="text-align: center;">–0.5</td>
<td style="text-align: center;">0.15</td>
</tr>
<tr>
<td style="text-align: center;">80</td>
<td style="text-align: center;">3.3</td>
<td style="text-align: center;">–13</td>
<td style="text-align: center;">0.15</td>
<td style="text-align: center;">2.1</td>
<td style="text-align: center;">–23</td>
<td style="text-align: center;">0.03</td>
</tr>
<tr>
<td style="text-align: center;">100</td>
<td style="text-align: center;">2.0</td>
<td style="text-align: center;">–24</td>
<td style="text-align: center;">0.11</td>
<td style="text-align: center;">1.0</td>
<td style="text-align: center;">–40</td>
<td style="text-align: center;">0.01</td>
</tr>
<tr>
<td style="text-align: center;">Mínimo</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">–33</td>
<td style="text-align: center;"></td>
<td style="text-align: center;"></td>
<td style="text-align: center;">–40</td>
<td style="text-align: center;"></td>
</tr>
<tr>
<td colspan="7" style="text-align: center;">Saída estratificada, para comparação: 4.3 bar, –1.4 <span class="math inline">\(^{\circ}\)</span>C e 0.50 t em 40 s; 1.8 bar, –26 <span class="math inline">\(^{\circ}\)</span>C e 0.37 t em 80 s.</td>
</tr>
</tbody>
</table>



##### Limitações

O conteúdo é uma zona de gás bem misturada e uma zona de líquido bem misturada a uma temperatura comum; o modelo não tem estratificação térmica do gás, nem flash fora do equilíbrio (metaestável) no orifício, nem formação de sólidos (gelo seco, hidratos), nem zona de água livre, nem perda de carga ao longo de um duto. Uma tubulação só é representada como um vaso quando o furo é pequeno em relação ao diâmetro interno. A parede é uma placa: os tampos usam a espessura do casco, e o modelo não tem condução axial. A correlação de convecção natural fica quente demais no mínimo do gás de um blowdown frio, como mostrado acima; uma temperatura mínima conservadora do fluido é obtida com o fator de transferência de calor em 0.5.

#### Internos de colunas (pratos e recheios) {#sec:column_internals}

##### Visão geral {#visão-geral-20}

A ferramenta **Internos da Coluna** (*Column Internals*), no menu Utilitários (*Utilities*), nas interfaces clássica e multiplataforma, avalia os internos de uma coluna rigorosa estágio por estágio depois que a coluna é resolvida. Para uma seção com pratos, ela informa a fração de inundação, a queda de pressão, a margem de gotejamento, o arraste fracionário, o nível de líquido no downcomer e o tempo de residência no downcomer de cada prato, além do estado das válvulas de um prato valvulado e da abertura das fendas de um prato com borbulhadores; para uma seção recheada, ela informa a fração de inundação, a queda de pressão por metro, a retenção de líquido, a razão de molhamento, o HETP e a altura de leito de que os estágios da seção precisam. Se o diâmetro de uma seção for deixado em zero, ela é dimensionada para que o seu pior estágio fique em uma fração de inundação desejada; uma seção com diâmetro é avaliada como está.

A ferramenta também existe como um utilitário anexado a uma coluna (Adicionar Utilitário (*Add Utility*) na interface clássica, a aba Utilitários do editor da coluna na multiplataforma). O utilitário anexado guarda o caso no arquivo da simulação, publica a maior fração de inundação, a queda de pressão da coluna, o diâmetro necessário e a altura dos internos entre as propriedades da coluna, e avalia a coluna de novo sempre que o fluxograma é resolvido com a opção de atualização ativada.

A ferramenta lê tudo de que precisa da última solução da coluna: o vapor que sobe para cada estágio, o líquido que sai dele, e as densidades, viscosidades e tensão superficial das duas fases na temperatura, pressão e composições do estágio, calculadas pelo pacote de propriedades da coluna. A coluna é dividida em **seções**, faixas de estágios que têm um tipo de interno (prato perfurado, valvulado ou com borbulhadores, recheio randômico ou estruturado) com uma geometria. O estágio 1 é o estágio do topo; em uma coluna de destilação, o condensador e o refervedor são os estágios 1 e $N$ e normalmente ficam fora das seções.

As entradas são as metas de projeto (fração de inundação para dimensionar pratos e recheios, tempo mínimo de residência no downcomer, razão de redução de carga verificada quanto ao gotejamento), as configurações da iteração com o solver e, para cada seção, a geometria: para todo prato, o espaçamento entre pratos, a fração de área do downcomer, a altura do vertedouro, a folga do downcomer, a espessura da placa, a correlação de inundação e um fator de sistema (formação de espuma); para pratos perfurados, o diâmetro dos furos e a fração de área de furos; para pratos valvulados, as válvulas por unidade de área ativa, o diâmetro dos furos do deck, a espessura da válvula, a densidade do material, as pernas e o formato do orifício; para pratos com borbulhadores, os diâmetros da campânula e da chaminé, o passo, as fendas (número, largura, altura), a selagem estática, a folga da saia e, opcionalmente, o gradiente de líquido; para recheios, o recheio do catálogo embutido ou um definido pelo usuário, a altura do leito, o modelo de capacidade e de queda de pressão, o modelo de HETP e as difusividades do componente que é transferido. Os casos são salvos em arquivos `.dwint`, e um arquivo de caso que tem o mesmo nome do fluxograma e está ao lado dele é carregado quando a ferramenta é aberta.

##### Pratos perfurados

A avaliação dos pratos segue o procedimento de projeto de Towler e Sinnott (também o volume 6 de Coulson e Richardson), com as alternativas que Kister recomenda . Todas as alturas estão em milímetros de líquido claro, como os livros as tabelam.

###### Áreas

Com o diâmetro da coluna $D_c$, a área total $A_c$, a área do downcomer $A_d = f_d A_c$ (um segmento do círculo; o comprimento do vertedouro $l_w$ resulta da geometria da corda, $A_d/A_c = (\theta - \sin\theta)/2\pi$ com $l_w/D_c = \sin(\theta/2)$), a área líquida $A_n = A_c - A_d$ disponível para o vapor acima do prato, a área ativa $A_a = A_c - 2A_d$ e a área de furos $A_h = f_h A_a$.

###### Inundação por arraste

O parâmetro de escoamento é $F_{LV} = (L_w/V_w)\sqrt{\rho_V/\rho_L}$, com as vazões mássicas. Com a correlação padrão de Fair (1961), a velocidade de inundação na área líquida é


\[
u_f = K_1 \left(\frac{\sigma}{0.02}\right)^{0.2}
          \sqrt{\frac{\rho_L - \rho_V}{\rho_V}} ,
\]


onde $K_1(F_{LV}, l_t)$ é o gráfico de Fair (Towler, Figura 11.29) na forma analítica de Lygeros e Magoulas ,


\[
K_1 = 0.0105 + 8.127\times10^{-4}\, l_t^{\,0.755}
          \exp\left(-1.463\,F_{LV}^{\,0.842}\right) ,
\]


com $l_t$ o espaçamento entre pratos em milímetros e $K_1$ em m/s. O ajuste reproduz o gráfico com desvio inferior a 3 % em $0.01 \le F_{LV} \le 1$. A alternativa é a correlação de Kister e Haas , que Kister recomenda para pratos perfurados e valvulados,


\[
C_{SB} = 0.144 \left(\frac{d_h^2 \sigma}{\rho_L}\right)^{0.125}
             \left(\frac{\rho_V}{\rho_L}\right)^{0.1}
             \left(\frac{S}{h_{ct}}\right)^{0.5} ,
\]


em ft/s, com $d_h$, $S$ e $h_{ct}$ em polegadas, $\sigma$ em dyn/cm (limitada a 25) e as densidades em lb/ft$^3$; $h_{ct}$ é a altura de líquido claro na transição de espuma para spray, pela correlação de Jeronimo e Sawistowski com a correção de propriedades de Kister e Haas (equações de Kister 6.68 a 6.70). Para pratos valvulados, a área aberta das válvulas substitui a área de furos. A fração de inundação é $u_n/u_f$, com $u_n$ a velocidade do vapor na área líquida, após o fator de sistema.

###### Arraste

O arraste fracionário $\psi$ (kg arrastados por kg da vazão bruta de líquido) é lido do gráfico de Fair (Towler, Figura 11.31), digitalizado como uma tabela em $F_{LV}$ e em porcentagem de inundação. O seu efeito sobre a eficiência do prato é o de Colburn, $E_a = E_{mv}/[1 + E_{mv}\psi/(1-\psi)]$.

###### Gotejamento

A crista do vertedouro é dada pela fórmula de Francis para um vertedouro segmentado, $h_{ow} = 750\,[L_w/(\rho_L l_w)]^{2/3}$, e a velocidade nos furos no ponto de gotejamento é


\[
u_{h,\min} = \frac{K_2 - 0.90\,(25.4 - d_h)}{\sqrt{\rho_V}} ,
\]


com $d_h$ em mm e $K_2$ a constante de Eduljee lida da Figura 11.32 de Towler na profundidade de líquido claro $h_w + h_{ow}$ da vazão de redução de carga. A ferramenta informa a razão entre a velocidade real nos furos e a do ponto de gotejamento na vazão de projeto e na redução de carga.

###### Queda de pressão {#queda-de-pressão}

A queda no prato seco é dada pela forma de orifício $h_d = 51\,(u_h/C_0)^2\,\rho_V/\rho_L$, com o coeficiente de Liebson $C_0$ (Towler, Figura 11.36) em função da razão entre a espessura da placa e o diâmetro do furo e da fração de área de furos; a altura residual é $h_r = 12500/\rho_L$; a altura total é $h_t = h_d + h_w + h_{ow} + h_r$ e a queda de pressão é $9.81\times10^{-3}\,h_t\rho_L$ Pa.

###### Downcomer

A perda de carga sob o avental é $h_{dc} = 166\,[L_w/(\rho_L A_m)]^2$, com $A_m$ a menor entre a área do downcomer e a área sob o avental; o nível de líquido no downcomer é $h_b = h_w + h_{ow} + h_t + h_{dc}$ e precisa ficar abaixo da metade do espaçamento entre pratos mais a altura do vertedouro; o tempo de residência é $A_d h_b \rho_L/L_w$ e deve ser maior que 3 s.

###### Eficiência

Cada prato também informa a eficiência global de O’Connell na forma de Eduljee usada por Towler e Sinnott (equação 11.67), $E_o = 0.51 - 0.325\log_{10}(\mu_L \alpha)$, com $\mu_L$ a viscosidade do líquido em mPa$\cdot$s e $\alpha$ a volatilidade relativa dos dois componentes-chave no estágio (o componente que mais se transfere para o vapor comparado com o que mais se transfere para o líquido).

###### Transferência da avaliação de volta para a coluna

Dois botões enviam a avaliação para a coluna. **Pressões para a coluna** (*Pressures to column*) mantém a pressão do estágio do topo, soma a queda de pressão avaliada de cada prato (ou da parcela do leito de cada estágio recheado) ao estágio abaixo, e desativa a queda de pressão linear da coluna, para que o solver use as pressões dos estágios. **Eficiências para a coluna** (*Efficiencies to column*) escreve o valor de O’Connell de cada prato avaliado na eficiência do estágio. A coluna fica pronta para ser resolvida de novo; uma nova avaliação fecha o ciclo, e uma segunda passagem normalmente altera a queda de pressão em apenas alguns por cento.

###### Leitos recheados e o número de estágios

Uma seção recheada cuja altura de leito é informada tem o seu próprio número de estágios teóricos: a altura do leito dividida pelo HETP médio da seção. **Estágios para a coluna** (*Stages to column*) define esse número na coluna, inserindo estágios teóricos de forma uniforme na seção ou removendo estágios que não têm alimentação, retirada nem carga térmica, para que cada corrente continue no estágio a que está conectada; as faixas de estágios das outras seções se deslocam para acompanhar. A avaliação também escreve na coluna o diâmetro dimensionado, a altura dos internos e a altura de cada estágio avaliado (o espaçamento entre pratos, ou o HETP de um estágio recheado), onde o cálculo de custos e as retenções dinâmicas os leem, e define a eficiência de um estágio recheado como 1, porque o HETP já incorpora a eficiência do leito. O próprio caso (seções, geometria, modelos) é guardado na coluna e salvo com a simulação; a ferramenta o carrega de volta quando a coluna é escolhida, antes de procurar um arquivo de caso ao lado do fluxograma.

###### Estágios recheados na coluna dinâmica

A avaliação também marca cada estágio de uma seção recheada como recheado e registra no estágio o seu recheio (o nome do catálogo, ou as constantes de um recheio definido pelo usuário) e o seu modelo de capacidade, e esses dados são salvos com a coluna. No modo dinâmico, um estágio desse tipo é uma fatia do leito com altura igual ao seu HETP: o vapor que sobe através dele vem da correlação de queda de pressão do leito da seção (Robbins, Billet e Schultes ou Rocha, Bravo e Fair, na vazão de líquido do momento), invertida para a diferença de pressão entre o estágio abaixo e o estágio, e o líquido que escoa dele vem da correlação de retenção do leito (Rocha, Bravo e Fair para um recheio estruturado com o lado da sua corrugação, Billet e Schultes nos demais casos), invertida para o líquido que a fatia retém, no lugar das equações de orifício e de vertedouro de um prato. Quando a dinâmica começa, o conteúdo de um estágio recheado é escalado para que o seu volume de líquido seja igual à retenção do leito na vazão de líquido do estado estacionário. O alarme Flooding da coluna dispara quando um estágio recheado ultrapassa o ponto de inundação da correlação do seu recheio, e o alarme Weeping dispara quando ele cai abaixo da taxa mínima de molhamento do recheio; os estágios com pratos mantêm a verificação de Souders-Brown.

###### Iteração com o solver

**Avaliar e iterar com o solver** (*Rate and iterate with the solver*) fecha esse ciclo sozinho: ele avalia a coluna, refaz os estágios dos leitos recheados que têm altura de leito (isso pode ser desativado), escreve as pressões e as eficiências (cada uma pode ser desativada), resolve o fluxograma, avalia de novo e repete até que a queda de pressão da coluna varie menos que a tolerância (2 % por padrão), a eficiência de nenhum estágio se mova mais de 0.01 e o número de estágios pare de mudar, ou até que as passagens se esgotem (seis por padrão). O resumo lista todas as passagens. No exemplo de destilação extrativa, o perfil se estabiliza após uma única passagem.

##### Pratos valvulados

Os pratos valvulados compartilham as áreas, a crista do vertedouro, o downcomer e o arraste do procedimento dos pratos perfurados, e qualquer uma das correlações de inundação: Fair, ou Kister e Haas sobre a área aberta das válvulas. A queda de pressão no prato seco segue Klein , o procedimento que Kister recomenda (seção 6.3.2 e Tabela 6.9 de ), que refina o modelo de Bolles (1976). A velocidade nos furos $u_h$ é tomada nos furos do deck, $A_h = n_v\,\pi d_v^2/4$, com $n_v$ o número de válvulas e $d_v$ o diâmetro dos furos do deck (padronizado em 1.5 in). Dois pontos de equilíbrio resultam do peso da válvula: no ponto de equilíbrio fechado, o vapor começa a levantar as válvulas,


\[
u_{h,CBP} = \sqrt{t_v R_{vw}\,\frac{C_{vw}}{K_c}\,\frac{\rho_{vm}}{\rho_V}}
    \quad\text{(ft/s, $t_v$ in inches)},
\]


com $t_v$ a espessura da válvula, $R_{vw}$ a razão entre o peso com pernas e o peso sem pernas (1.23, 1.34 e 1.00 para válvulas planas com três pernas, quatro pernas e engaioladas; 1.29, 1.45 e 1.00 para válvulas venturi), $C_{vw} = 1.3$ o coeficiente de perda por turbilhões, $K_c$ o coeficiente de perda com a válvula fechada (6.154 plana, 3.077 venturi) e $\rho_{vm}$ a densidade do metal da válvula; no ponto de equilíbrio aberto, todas as válvulas estão abertas, $u_{h,OBP} = u_{h,CBP}\sqrt{K_c/K_o}$, com o coeficiente de perda com a válvula aberta $K_o$ (0.448 para válvulas venturi; 0.821, 0.931 e 1.104 para válvulas planas em decks de 0.134, 0.104 e 0.074 in, escalado com $1/\sqrt{t}$ para outras espessuras de deck). A queda no prato seco é então $h_d = K\,(\rho_V/\rho_L)\,u_h^2$ em polegadas, com $K = K_c$ abaixo do ponto de equilíbrio fechado, $K = K_o$ acima do ponto de equilíbrio aberto e, entre eles, o valor constante do ponto de equilíbrio fechado. O líquido aerado é $h_L = \beta\,(h_w + h_{ow})$, com o fator de aeração $\beta = 0.5 + 0.48\exp(-1.4 F_{va})$, um ajuste da curva de Fair e Bolles (Kister, Figura 6.22) que passa pelo ponto de prato valvulado do exemplo de Klein, $F_{va} = u_a\sqrt{\rho_V}$ em ft/s(lb/ft$^3$)$^{0.5}$ na área ativa. O gotejamento é avaliado em relação ao ponto de equilíbrio fechado: abaixo dele, as válvulas assentam no deck e o líquido encontra as frestas, então o prato emite um aviso quando $u_h$ na redução de carga fica abaixo de $u_{h,CBP}$, e quando a referência unitária $u_h/u_{h,OBP}$ na redução de carga fica abaixo de 40 % (Kister pede 40, 60 e 80 % para pratos de um, dois e quatro passes, para evitar a canalização do vapor). A tabela informa o estado das válvulas e a referência unitária de cada prato.

###### Procedimento da Glitsch

A alternativa para pratos valvulados é o procedimento do Glitsch Ballast Tray Design Manual , nas unidades do manual (carga de vapor $V_{load} = CFS\sqrt{D_V/(D_L - D_V)}$ em ft$^3$/s, líquido em gpm, áreas em ft$^2$, comprimentos em polegadas, alturas em polegadas de líquido). O fator de capacidade de vapor com carga de líquido zero, $CAF_0$, é lido da Figura 5 do manual para o espaçamento entre pratos e a densidade do vapor (as curvas do gráfico para 12 a 48 in, tabeladas e interpoladas; a equação para baixa densidade $CAF_0 = TS^{0.63} D_V^{1/6}/12$ abaixo de 0.17 lb/ft$^3$; a linha limite acima de 4 lb/ft$^3$; o menor dos três), $CAF = CAF_0$ vezes o fator de sistema, e a porcentagem de inundação a V/L constante é


\[
\frac{\%\,\text{flood}}{100} = \frac{V_{load} + GPM\,FPL/13000}{AA\,CAF} ,
\]


com $AA$ a área ativa e $FPL$ o comprimento do caminho de escoamento de um prato de um passe, $12 D_T$ menos duas vezes a largura do downcomer. Um vertedouro mais alto que 15 % do espaçamento reduz o espaçamento usado em $CAF_0$ pelo excesso. O downcomer é verificado em relação à sua velocidade de projeto, a menor entre 250, $41\sqrt{D_L - D_V}$ e $7.5\sqrt{TS}\sqrt{D_L - D_V}$ gpm/ft$^2$ vezes o fator de sistema. A queda de pressão no prato seco é a maior entre $1.35\,t_m D_m/D_L + K_1 V_H^2 D_V/D_L$ (unidades parcialmente abertas) e $K_2 V_H^2 D_V/D_L$ (unidades totalmente abertas), com a velocidade nos furos $V_H$ em $NU/78.5$ ft$^2$ de furos para $NU$ unidades Ballast, $K_1 = 0.20$ e $K_2 = 1.18$, 0.95, 0.86, 0.67 e 0.61 em decks de 0.074 a 0.250 in para unidades V-1 (orifício plano), $K_1 = 0.10$ e $K_2 = 0.68$ para unidades V-4 (venturi); a queda total é $\Delta P = \Delta P_{dry} + 0.4\,(GPM/L_{wi})^{2/3}
+ 0.4 H_w$ e o nível de líquido no downcomer é $H_{dc} = H_w + 0.4\,(GPM/L_{wi})^{2/3} + (\Delta P + H_{ud})\,D_L/(D_L - D_V)$ com $H_{ud} = 0.65 V_{ud}^2$ sob o downcomer, limitado a 40, 50 ou 60 % do espaçamento conforme a densidade do vapor seja maior que 3, entre 1 e 3 ou menor que 1 lb/ft$^3$. O ponto de vazamento é dado pela tabela do manual de $V_H\sqrt{D_V/D_L}$ em função do nível de líquido para unidades V-1 e V-4, e uma queda no prato seco acima de 0.2 vez o espaçamento é o limite de capacidade do manual por queda de pressão.

##### Pratos com borbulhadores

Os pratos com borbulhadores seguem o método de Bolles (1956) , como Ludwig o apresenta (capítulo 8, equações 8-225 a 8-245, Figuras 8-108, 8-113 e 8-114), nas unidades americanas do original: alturas em polegadas de líquido, $V$ a carga de vapor em ft$^3$/s, áreas em ft$^2$. As campânulas são dispostas em passo triangular sobre a área ativa, $N_c$ campânulas de diâmetro interno $d_c$ com chaminés de diâmetro interno $d_r$ (paredes das campânulas de 2 mm, paredes das chaminés de 1 mm). A queda na chaminé, na reversão e no espaço anular é


\[
h_{pc} = K_c\,\frac{\rho_V}{\rho_L - \rho_V}\left(\frac{V}{A_r}\right)^2 ,
\]


com $A_r$ a área total das chaminés e $K_c$ lido do gráfico de Bolles em função da razão entre a área anular e a área da chaminé (0.65 em 1.0, 0.515 em 1.2, 0.42 em 1.5); a abertura das fendas retangulares, $N_s$ por campânula, de largura $w_s$ (em polegadas) e altura $H_s$,


\[
h_s = 32\left(\frac{\rho_V}{\rho_L - \rho_V}\right)^{1/3}
          \left(\frac{V}{N_c N_s w_s}\right)^{2/3} ,
\]


é comparada com a altura da fenda (Bolles projeta as fendas 50 a 60 % abertas; uma fenda totalmente aberta sopra vapor por baixo da saia da campânula, e uma abertura menor que 0.5 in na redução de carga faz o prato pulsar) e a carga de vapor com a capacidade máxima das fendas $V_m = 0.79 A_s [H_s(\rho_L - \rho_V)/\rho_V]^{1/2}$. As fendas trapezoidais, com a largura do topo igual a $R_s$ vezes a largura da base, usam a equação 8-227 de Bolles para a capacidade, $V_m = 2.36 A_s\,[\tfrac{2}{3}R_s/(1+R_s) + \tfrac{4}{15}(1-R_s)/(1+R_s)]
[H_s(\rho_L - \rho_V)/\rho_V]^{1/2}$ (0.63, 0.74 e 0.79 vez $A_s[\ldots]^{1/2}$ para $R_s$ = 0, 0.5 e 1), e a abertura vem da correlação generalizada da sua Figura 8-107, que resulta da integração do escoamento pelo orifício sobre a faixa aberta da fenda, com a profundidade de líquido abaixo do topo da fenda como altura,


\[
\frac{V}{V_m} = \frac{\tfrac{2}{3}R_s\,x^{3/2} + \tfrac{4}{15}(1-R_s)\,x^{5/2}}
                        {\tfrac{2}{3}R_s + \tfrac{4}{15}(1-R_s)} , \qquad x = \frac{h_s}{H_s} ;
\]


para $R_s = 1$, isso dá $x = (V/V_m)^{2/3}$, a equação da fenda retangular acima, e para uma fenda triangular dá $x = (V/V_m)^{0.4}$. A queda total no prato é dada pela equação 8-239 de Bolles, $h_t = h_{pc} + h_s + h_{ss} + h_{ow} + \Delta/2$, com $h_{ss}$ a selagem estática (topo do vertedouro acima do topo das fendas) e $\Delta$ o gradiente de líquido através do prato; $h_{ss} + h_{ow} + \Delta/2$ é a selagem dinâmica que Bolles tabela por pressão de operação.

As relações de **Dauphine modificadas** (Bolles a partir de Dauphine, equações de Ludwig 8-232 a 8-237) são a alternativa para a queda de pressão na campânula: a queda na chaminé é $h_r = 0.111\,(d_r/\rho_L)\,[\rho_V^{1/2} V/A_r]^{2.09}$ quando a área de reversão é maior que a área da chaminé (com $(a_r/a_x)^{1/2}$ e o expoente 2.1 nos demais casos), a queda na reversão e no espaço anular é $h_{ra} = 0.68/\rho_L\,[(2a_r^2/a_x a_c)\,\rho_V^{1/2} V/A_r]^{1.71}$ para chaminés mais altas que 2.5 in, e a queda seca nas fendas é $h'_s = 0.163/\rho_L\,[(d_c\rho_V)^{1/2} V/A_s]^{1.73}$, com $d_r$ e $d_c$ os diâmetros internos da chaminé e da campânula em polegadas e $a_r$, $a_x$ e $a_c$ as áreas da chaminé, da reversão (o cilindro entre o topo da chaminé e o teto da campânula, que exige a altura da chaminé e a altura interna da campânula) e interna da campânula, por campânula. A queda seca na campânula $h'_c = h_r + h_{ra} + h'_s$ dividida pela correção de campânula molhada $C_w$ do gráfico de Dauphine (Ludwig, Figura 8-115, em função de $(V/A_s)\,[(\rho_V/\rho_L)(a_s/a_{an})]^{1/2}$) é a queda na campânula molhada $h_c$, e a queda no prato é $h_c + h_{ss} + h_{ow} + \Delta/2$. A queda na campânula não pode ultrapassar $h_r + h_{ra}$ mais a altura da fenda (e o anel de proteção), senão o vapor sopra por baixo do anel de proteção; a ferramenta emite um aviso. O gradiente é informado pelo usuário ou estimado pela equação de Davies, como Bolles a apresenta em gráfico: o gradiente por fileira de campânulas $\Delta'_r$ resolve


\[
\frac{Q/L_w}{C_d} = 25.8\,\frac{\gamma}{1+\gamma}\,\Delta_r'^{\,1/2}
    \left[1.6\Delta'_r + 3\left(h_l + \frac{0.3 s}{\gamma}\right)\right] ,
\]


com o lado esquerdo lido da Figura 8-108 de Bolles em função da carga de líquido por pé de largura média do prato, $\gamma$ a distância entre campânulas dividida pelo diâmetro da campânula, $h_l$ a profundidade de líquido claro e $s$ a folga da saia em polegadas; o gradiente é o valor por fileira vezes o número de fileiras de campânulas ao longo do caminho de escoamento, vezes a correção de carga de vapor de Davies (Figura 8-113). Bolles mantém a razão de distribuição de vapor $\Delta/h_c$, com $h_c = h_{pc} + h_s$ a queda na campânula, abaixo de 0.5; acima desse valor, as campânulas da entrada param de borbulhar, e a ferramenta emite um aviso. O nível de líquido no downcomer é dado pela equação 8-245 de Ludwig, $H_d = h_w + h_{ow} + \Delta + h_{dc} + h_t$. A inundação é avaliada pelo gráfico de Fair, que foi traçado para pratos com borbulhadores e pratos perfurados; a selagem positiva das fendas dispensa a verificação de gotejamento.

##### Recheios

###### Robbins e Kister-Gill

O caminho padrão para a capacidade precisa apenas do fator de recheio. A queda de pressão é dada pela correlação de Robbins nas formas gerais do Perry’s Handbook :


\[
\begin{align}
    \Delta P &= C_3 G_f^2 10^{C_4 L_f}
              + 0.4 \left(\frac{L_f}{20000}\right)^{0.1}
                \left[C_3 G_f^2 10^{C_4 L_f}\right]^4 , \\
    G_f &= 986\,F_s \left(\frac{F_{pd}}{20}\right)^{0.5} 10^{0.3\rho_G} ,
\end{align}
\]


com $C_3 = 7.4\times10^{-8}$, $C_4 = 2.7\times10^{-5}$, o fator de carga de líquido $L_f = L\,(62.4/\rho_L)(F_{pd}/20)^{0.5}\mu_L^{0.2}$ para $F_{pd} > 200$ ou $L\,(62.4/\rho_L)(20/F_{pd})^{0.5}\mu_L^{0.1}$ abaixo desse valor, e as unidades americanas do original ($\Delta P$ em polegadas de água por pé, $F_s$ em ft/s(lb/ft$^3$)$^{0.5}$, $L$ em lb/h ft$^2$, $\mu_L$ em cP, $F_{pd}$ em 1/ft). O ponto de inundação é a velocidade do vapor na qual essa queda de pressão atinge o valor de Kister e Gill , $\Delta P_{flood} = 0.115\,F_p^{0.7}$ polegadas de água por pé, com $F_p$ em 1/ft.

###### Billet e Schultes

Quando o recheio tem as constantes de Billet e Schultes , o modelo deles fornece a retenção abaixo do ponto de carga,


\[
h_L = \left(12\,\frac{Fr_L}{Re_L}\right)^{1/3}
          \left(\frac{a_h}{a}\right)^{2/3} , \qquad
    \frac{a_h}{a} = C_h Re_L^{0.15} Fr_L^{0.1}\ (Re_L < 5),\quad
    0.85\,C_h Re_L^{0.25} Fr_L^{0.1}\ (Re_L \ge 5),
\]


a velocidade de carga (Seader e Henley , equações 6-105 a 6-108), a velocidade de inundação $u_{V,f} = u_{V,l}/0.7$, a queda de pressão no leito seco $\Delta P_0/l = \Psi_0\,(a/\varepsilon^3)(u_V^2\rho_V/2)/K_W$ com $\Psi_0 = C_p\,(64/Re_V + 1.8/Re_V^{0.08})$ e o fator de parede $K_W$, e a queda de pressão no leito irrigado $\Delta P/\Delta P_0 = [\varepsilon/(\varepsilon - h_L)]^{1.5}
\exp(13300\,Fr_L^{0.5}/a^{1.5})$. As alturas de uma unidade de transferência são as equações 6-132 e 6-133 deles, com as constantes $C_L$ e $C_V$ e a razão de área interfacial das equações 6-136 a 6-140.

###### Rocha, Bravo e Fair

Os recheios estruturados (de chapas corrugadas) são avaliados com o modelo de Rocha, Bravo e Fair , na forma em que Kooijman e Taylor o apresentam . A geometria é dada pelo lado da corrugação $S$ (valores de catálogo de Fair e Bravo para Flexipac 2, Gempak 2A, Intalox 2T, Montz B1-200, Mellapak 250Y e Sulzer BX; $4.5\varepsilon/a$ para os demais, o que reproduz aqueles valores com desvio de cerca de 15 %), pelo ângulo de corrugação $\theta$ (45$^\circ$, 60$^\circ$ para os tipos X), pela fração de vazios e pela área específica. O fator de correção da retenção


\[
F_t = \frac{29.12\,(We_L Fr_L)^{0.15} S^{0.359}}
               {Re_L^{0.2}\,\varepsilon^{0.6}\,(\sin\theta)^{0.3}\,(1 - 0.93\cos\gamma)} ,
\]


com $\cos\gamma = 0.9$ abaixo de 0.0453 N/m e $5.211\times10^{-16.835\sigma}$ acima, fornece a retenção $h_t = (4F_t/S)^{2/3}[3\mu_L u_L/(\rho_L\sin\theta\,\varepsilon\,g_{eff})]^{1/3}$ na gravidade efetiva $g_{eff} = g\,[(\rho_L - \rho_V)/\rho_L]\,[1 - (\Delta P/\Delta z)/(\Delta P/\Delta z)_{flood}]$, e a queda de pressão


\[
\frac{\Delta P}{\Delta z} = \left[\frac{0.177\rho_V}{S\varepsilon^2\sin^2\theta}\,u_V^2
        + \frac{88.774\mu_V}{S^2\varepsilon\sin\theta}\,u_V\right]
        \left(\frac{1}{1 - K_2 h_t}\right)^5 , \qquad K_2 = 0.614 + 71.35 S .
\]


A retenção e a queda de pressão são resolvidas em conjunto; a queda de pressão de inundação é o valor de Kister e Gill do fator de recheio (1025 Pa/m, o valor dos autores, quando o recheio não tem fator), e a velocidade de inundação é a vazão de vapor acima da qual o par não tem solução abaixo dela. Para o HETP, as velocidades efetivas $u_{Le} = u_L/(\varepsilon h_t\sin\theta)$ e $u_{Ge} = u_V/[\varepsilon(1 - h_t)\sin\theta]$ fornecem $k_G = 0.054\,(D_G/S)\,Re_G^{0.8}Sc_G^{0.33}$, com $Re_G$ baseado em $u_{Ge} + u_{Le}$, $k_L = 2\sqrt{D_L C_E u_{Le}/(\pi S)}$, com $C_E = 0.9$, e a área efetiva $a_e = F_{SE}F_t a_p$, com o fator de aumento de superfície $F_{SE} = 0.35$ da chapa metálica gofrada. Uma seção estruturada usa este modelo por padrão; se ele for pedido para um recheio randômico, a ferramenta recorre a Robbins e Onda e emite uma nota.

###### Onda

Para recheios randômicos sem constantes de transferência de massa, o HETP vem das correlações de Onda, Takeuchi e Okumoto para a área molhada, $k_L$ e $k_G$, com $H_L = u_L/(k_L a_w)$, $H_G = u_V/(k_G a_w)$, $H_{OG} = H_G + \lambda H_L$ e $\text{HETP} = H_{OG}\ln\lambda/(\lambda - 1)$, onde $\lambda = K V/L$ é o fator de esgotamento do componente que se transfere para o vapor no estágio.

###### Regras práticas e molhamento

O HETP pela regra prática é sempre informado ao lado do valor do modelo, como Kister aconselha : $1.5\,d_p$ para anéis Pall e recheios randômicos semelhantes, $100/a + 4/12$ ft (com $a$ em ft$^2$/ft$^3$) para recheios estruturados, e no mínimo o diâmetro da coluna abaixo de 2 ft (equações de Seader 6-116 a 6-118). A velocidade do líquido é verificada em relação às taxas mínimas de molhamento do material do recheio (cerâmica 0.15, metal oxidado 0.3, metal polido 0.9, plástico 1.2 mm/s). A altura do leito de uma seção é a soma dos HETPs dos seus estágios, ou a altura informada pelo usuário.

###### Catálogo

O catálogo de recheios contém os recheios randômicos e estruturados da Tabela 6.8 de Seader e Henley (área específica, fração de vazios, $F_p$ e as constantes de Billet e Schultes) e das Tabelas 14-7a e 14-7b do Perry’s Handbook ($F_p$ de Kister e Gill e $F_{pd}$ de Robbins), cada linha com a sua fonte, além dos lados de corrugação de Fair e Bravo para os recheios estruturados que eles mediram. Um recheio definido pelo usuário usa os mesmos campos, com o lado da corrugação, o ângulo e o fator de aumento de superfície no caso de um recheio estruturado.

##### Coluna baseada em taxas

Com a opção **Rate-based** ativada no editor da coluna, a coluna rigorosa mantém os seus solvers de estágios de equilíbrio (Wang-Henke, Naphtali-Sandholm), mas obtém a eficiência de Murphree do vapor de cada componente em cada estágio a partir da transferência de massa e deixa que ela acompanhe a solução: a coluna é resolvida, avalia os seus estágios a partir das vazões, composições e propriedades que acabou de encontrar, é resolvida de novo com as novas eficiências e repete até que nenhuma eficiência se mova mais que a tolerância (0.01 por padrão, no máximo oito passagens). Os solvers incorporam as eficiências por componente nas suas equações de equilíbrio, $y_{ij} = E_{ij} K_{ij} x_{ij} + (1 - E_{ij})\,y_{i+1,j}$, inclusive no jacobiano de Naphtali-Sandholm. A geometria dos pratos e os recheios vêm do caso de internos da coluna salvo na coluna; um estágio fora do caso é um prato perfurado padrão (vertedouro de 50 mm, downcomer de 12 %) com o diâmetro estimado da coluna.

###### Pratos

A eficiência pontual é $E_{OG,j} = 1 - \exp(-N_{OG,j})$, com $1/N_{OG,j} = 1/N_{G,j} + \lambda_j/N_{L,j}$ e $\lambda_j = K_j V/L$ o fator de esgotamento do componente no estágio (Perry’s Handbook , equações 14-132 a 14-142). As unidades de transferência são as do AIChE Bubble-Tray Design Manual, $N_{G} = (0.776 + 4.57 h_w - 0.238 F_{va} + 104.8 Q_L/W_l)/\sqrt{Sc_G}$ e $N_L = 19700\sqrt{D_L}\,(0.4 F_{va} + 0.17)\,t_L$ (SI, com $F_{va} = u_a\sqrt{\rho_V}$ na área ativa e $t_L = h_L A_a/Q_L$), ou, para a fase gasosa de pratos perfurados, as de Chan e Fair, $k_G a = 316\sqrt{D_G}\,(1030 f - 867 f^2)/\sqrt{h_L}$, com $h_L$ em mm e $f$ a fração de inundação da avaliação do prato, $N_G = k_G a\,t_G$, com $t_G = (1 - \phi_e) h_L A_a/(\phi_e Q_G)$. A altura de líquido claro é a de Bennett, $h_L = \phi_e [h_w + C (Q_L/W_l\phi_e)^{0.67}]$, com a densidade da espuma $\phi_e = \exp(-12.55 K_s^{0.91})$ e $C = 0.5 + 0.438 e^{-137.8 h_w}$. A eficiência de Murphree do prato resulta da eficiência pontual pela relação de mistura parcial de Gerster et al. (Seader e Henley , equações 6-34 a 6-36), com o número de Peclet $Pe = Z_L^2/(D_E t_L)$ e a difusividade turbulenta do AIChE $D_E = (3.93\times10^{-3} + 0.0171 u_a + 3.67 Q_L/W_l + 0.18 h_w)^2$. Um caminho de escoamento longo com pouca retromistura fornece uma eficiência de Murphree acima de 1 (o exemplo de Seader chega a 1.25), e a coluna a aplica como calculada, mantida entre 0.02 e 3. Em um componente que o estágio esgota (o seu valor de equilíbrio no vapor abaixo do vapor que chega do estágio de baixo), uma eficiência acima de 1 ultrapassa esse valor, e além de $y_{n+1}/(y_{n+1} - y^*)$ a fração de saída ficaria negativa; os solvers limitam a ultrapassagem à metade do valor de equilíbrio, para que os componentes em traços continuem positivos. A altura de líquido claro, as unidades de transferência, a eficiência pontual, o número de Peclet e a eficiência de Murphree de cada prato são listados nas notas de estágio do relatório de propriedades.

###### Estágios recheados

Um estágio recheado é uma fatia do leito de altura $H$ (a sua altura de estágio, definida pela avaliação como o HETP). Para cada componente, o modelo de recheio da seção (Onda, Billet e Schultes ou Rocha, Bravo e Fair) fornece o HETP com as difusividades e o fator de esgotamento desse componente, a fatia contém $n_j = H/\text{HETP}_j$ estágios teóricos dele, e a eficiência de Murphree equivalente é a relação de Lewis invertida, $E_j = (\lambda_j^{n_j} - 1)/(\lambda_j - 1)$ (igual a $n_j$ quando $\lambda_j = 1$), mantida entre 0.02 e 1.

###### Difusividades

A menos que a seção de internos as informe, as difusividades no gás vêm de Fuller, Schettler e Giddings, $D_{AB} = 1.013\times10^{-2}\,T^{1.75}(1/M_A + 1/M_B)^{1/2}/[P (v_A^{1/3} + v_B^{1/3})^2]$, combinadas na difusividade de cada componente através da mistura pela regra de Wilke e Fairbanks, e as difusividades no líquido vêm de Wilke e Chang com a mistura como solvente (fator de associação 2.6 quando a água representa mais da metade dos mols). Os volumes molares no ponto de ebulição são estimativas de Tyn e Calus a partir do volume crítico, $V_b = 0.285 V_c^{1.048}$, e os volumes de difusão de Fuller são tomados como 0.8 desses valores, então estes valores são apenas uma ordem de grandeza; para obter resultados melhores, informe difusividades medidas na seção. As eficiências de cada passagem e os valores finais por componente são listados no relatório de propriedades da coluna.

##### Validação

A hidráulica dos pratos reproduz o Exemplo 11.11 de Towler e Sinnott , o prato do fundo de uma coluna acetona-água (Tabela [13](#tab:internals_towler)). As diferenças vêm das leituras de gráficos do livro e do arredondamento das áreas que ele faz (o livro arredonda a área líquida para 0.44 m$^2$ e a área de furos para 0.038 m$^2$).



<a id="tab:internals_towler"></a>



| Grandeza | Livro | DWSIM |
|:---|:---|:---|
| Parâmetro de escoamento $F_{LV}$ | 0.14 | 0.137 |
| $K_1$ com espaçamento de 0.5 m (gráfico, ajuste) | 0.075 | 0.078 |
| Velocidade de inundação, m/s | 3.38 | 3.49 |
| Crista do vertedouro $h_{ow}$, mm | 27 | 27.6 |
| $K_2$ em 72 mm, velocidade no ponto de gotejamento, m/s | 30.6, 14 | 30.6, 14.5 |
| Velocidade nos furos, m/s | 29.7 | 30.3 |
| $C_0$, queda no prato seco $h_d$, mm | 0.84, 48 | 0.839, 50 |
| Altura total $h_t$, mm | 138 | 141 |
| Nível de líquido no downcomer $h_b$, mm | 221 | 223 |
| Tempo de residência no downcomer, s | 3.1 | 3.09 |
| Porcentagem de inundação | 76 | 75 |
| Arraste $\psi$ | 0.018 | 0.016 |
| Diâmetro para 85 % de inundação, m | 0.77 | 0.74 |

Tabela 13: Prato perfurado do Exemplo 11.11 de Towler e Sinnott: diâmetro de 0.79 m, espaçamento de 0.5 m, downcomer de 12 %, vertedouro de 50 mm, furos de 5 mm em 10 % da área ativa; vapor 0.81 kg/s a 0.72 kg/m$^3$, líquido 4.06 kg/s a 954 kg/m$^3$, $\sigma$ = 57 mN/m.



A altura de transição de Kister e Haas coincide com a primeira tentativa do exemplo de dimensionamento de Kister (seção 6.5 de ): com furos de 0.5 in, uma área de furos de 10 % e 6.45 gpm por polegada de vertedouro, o valor para a água é 0.937 in no livro e 0.950 in aqui.

A implementação de Billet e Schultes reproduz os exemplos resolvidos de Seader e Henley (Tabela [14](#tab:internals_seader)). No Exemplo 6.15, o livro imprime uma retenção de 0.0128 para os anéis semelhantes a Pall de 1.5 in, enquanto as suas próprias equações 6-97 e 6-101 com os números informados fornecem 0.0182; as unidades de transferência da tabela foram verificadas com a retenção do livro, para que as equações 6-132 e 6-133 sejam comparadas isoladamente.



<a id="tab:internals_seader"></a>



| Grandeza | Livro | DWSIM |
|:---|:---|:---|
| Ex. 6.12, retenção de anéis Hiflow metálicos de 50 mm, m$^3$/m$^3$ | 0.0637 | 0.0637 |
| Ex. 6.12, retenção de Montz B1-200, m$^3$/m$^3$ | 0.0722 | 0.0721 |
| Ex. 6.14, anéis Bialecki metálicos de 25 mm: velocidade de carga, m/s | 1.46 | 1.463 |
| Ex. 6.14, velocidade de inundação, m/s | 2.09 | 2.09 |
| Ex. 6.14, retenção no ponto de carga | 0.0440 | 0.0440 |
| Ex. 6.14, fator de parede $K_W$ | 0.944 | 0.945 |
| Ex. 6.14, queda de pressão seca e irrigada, Pa/m | 281, 331 | 282, 332 |
| Ex. 6.15, razão de área interfacial $a_{Ph}/a$ | 0.242 | 0.242 |
| Ex. 6.15, $H_L$, $H_G$, m | 0.26, 1.03 | 0.260, 1.031 |
| Ex. 6.15, $H_{OG}$, HETP, ft | 3.96, 4.73 | 3.97, 4.75 |

Tabela 14: Exemplos de Billet e Schultes de Seader e Henley.



Para o caminho de Robbins, o Exemplo 6.13 do mesmo livro avalia IMTP metálico de 1 in a 70 % de inundação e $F_{LV}$ = 0.092: o gráfico GPDC fornece 0.88 polegada de água por pé e os dados do fabricante 0.63; Robbins fornece 0.56, e o ponto de inundação de Kister e Gill coloca a velocidade de inundação em 2.58 m/s, contra os 8.5 ft/s (2.59 m/s) que o livro lê no gráfico.

As propriedades dos estágios são tomadas da coluna exatamente como o próprio perfil de propriedades da coluna as calcula; um teste no exemplo de destilação extrativa verifica que todo prato entre o condensador e o refervedor contém as duas fases com densidades, viscosidades e tensão superficial físicas, e que uma seção de pratos perfurados dimensionada para 80 % de inundação coloca o seu pior estágio nesse valor.

Os pontos de equilíbrio do prato valvulado reproduzem o exemplo resolvido de Klein (Ludwig, Exemplo 8-41): válvulas venturi de bitola 16 com quatro pernas em aço carbono, $\rho_V = 1.91$ e $\rho_L = 31.0$ lb/ft$^3$, fornecem 3.06 ft/s no ponto de equilíbrio fechado e 8.01 ft/s no aberto e uma queda no prato seco de 1.77 in de líquido enquanto as válvulas abrem, com o fator de aeração 0.61 em $F_{va} = 1.04$. O procedimento da Glitsch reproduz o próprio exemplo de projeto do manual (um splitter de C$_3$ com espaçamento de 20 in, vapor a 2.75 e líquido a 29.33 lb/ft$^3$): $CAF_0$ 0.395 pelo gráfico, uma velocidade de projeto do downcomer de 170 gpm/ft$^2$, 68.6 % de inundação, uma queda no prato seco de 1.75 in através de 534 unidades V-1, 3.88 in no total e um nível no downcomer de 7.88 in. O prato com borbulhadores reproduz o prato do topo do Exemplo 8-36 de Ludwig (a torre de acabamento a vácuo de 6 ft com 129 campânulas de 3 7/8 in com centros a 5.5 in, 50 fendas de 1/8 por 1.5 in, selagem estática de 0.5 in): com o número de campânulas distribuído pela ferramenta (132), $h_{pc}$ 0.11 contra 0.118 in, $h_s$ 0.61 contra 0.626 in, $h_{ow}$ 0.10 contra 0.099 in, um gradiente de 0.09 contra 0.12 in e um total de 1.37 contra 1.50 in; a ferramenta, assim como o livro, encontra a abertura das fendas no lado baixo. Pelas relações de Dauphine modificadas, o mesmo prato fornece $h_r$ 0.063, $h_{ra}$ 0.045 e $h'_s$ 0.031 in, como o livro, $C_w$ 0.18 contra 0.16, uma queda na campânula molhada a menos de 0.1 in dos 0.87 in do livro e um total a menos de 0.2 in dos seus 1.53 in. Rocha, Bravo e Fair em Mellapak 250Y com refluxo total e propriedades semelhantes às de ciclohexano / n-heptano a 1 atm fornece um fator F de inundação de 2.5 Pa$^{0.5}$, 212 Pa/m e uma retenção de 0.08 em $F = 2$, e um HETP de 0.41 m contra os 0.50 m da regra prática. A transferência de massa nos pratos reproduz o Exemplo 12 do Perry’s Handbook (prato perfurado etilbenzeno-estireno a 74 % de inundação): $N_G$ 1.51, $N_L$ 18.6 e uma eficiência pontual de 0.75 por Chan e Fair. No exemplo de destilação extrativa, a coluna baseada em taxas estabiliza as suas eficiências em poucas passagens, em valores da mesma ordem que os de O’Connell.

##### Modelo dinâmico da coluna

A geometria de pratos e recheios que a avaliação escreve nos estágios é a base do modelo dinâmico da coluna. Cada estágio contém um conteúdo (uma corrente de matéria submetida a flash na sua própria pressão e entalpia), o estágio do condensador funciona também como tambor de refluxo (o seu volume é a área da coluna vezes o Bottom Spacing, o seu líquido sai pela relação de vertedouro, de modo que um Comprimento do Downcomer (*Downcomer Length*) curto, com uma Altura do Downcomer (*Downcomer Height*) igual à altura morta do tambor, forma uma linha de refluxo cuja vazão responde suavemente ao nível do tambor) e, na formulação quase estacionária, o estágio do refervedor funciona também como fundo da coluna (ele mantém o seu líquido, o seu volume é a altura do estágio mais o Top Spacing, ele recebe a carga térmica do refervedor e fornece o produto de fundo, como faz um refervedor kettle ou termossifão com o fundo da coluna). Os níveis dos estágios, o nível do fundo, as temperaturas dos estágios e as vazões de vapor e de líquido que cada estágio envia para cima e para baixo são propriedades da coluna (`Stage_LiquidLevel_i`, `Sump_LiquidLevel`, `Stage_Temperature_i`, `Stage_VaporFlow_i`, `Stage_LiquidFlow_i`) que um integrador pode monitorar e um controlador pode ler.

###### Vapor quase estacionário

Com a opção **Quasi-Steady Vapor** ativada, as retenções de líquido são os estados e o vapor não é: um estágio mantém o vapor que o seu volume livre comporta na sua pressão e envia o resto para cima dentro do subpasso, varrendo do fundo até o topo, de modo que uma mudança na vaporização chega ao condensador imediatamente, como acontece em uma coluna real, onde o tempo de trânsito do vapor é muito menor que qualquer constante de tempo do líquido. O tambor do condensador é o único estado de pressão, na pressão de bolha do seu líquido (um pouco acima dela), e cada estágio abaixo fica na pressão do tambor mais a queda seca do vapor através do prato acima dele e a coluna de líquido nesse prato, de cima para baixo, a partir das vazões de vapor do subpasso anterior. A formulação explícita (com a opção desativada) integra a retenção de vapor de cada prato com a lei de escoamento movida pela pressão, que tem uma constante de tempo de milissegundos em uma coluna real e não pode ser executada com nenhum passo que um usuário escolheria. O passo de integração é dividido em subpassos (**Time step discretization**); subpassos de um segundo são suficientes quando o vapor é quase estacionário, porque a constante de tempo do líquido de um prato é da ordem de dez segundos.

###### Estado inicial

O primeiro passo dinâmico inicializa as retenções a partir do estado estacionário: cada estágio na sua composição e temperatura de estado estacionário, os pratos no nível que faz passar a vazão de líquido do estado estacionário pelo vertedouro, o espaço de vapor cheio na pressão do estágio, o fundo pela metade. Com **Calibrate Tray Coefficients**, o coeficiente de queda de pressão no prato seco de cada prato é ajustado para que a vazão de vapor do estado estacionário atravesse os seus furos com a queda de pressão do estágio no estado estacionário, e então a coluna permanece onde está quando nada muda, que é a primeira coisa a verificar em qualquer coluna dinâmica.

###### Partida a partir de uma coluna vazia

Com **Start Empty**, o primeiro passo inicializa, em vez disso, uma coluna vazia: uma película de líquido com a composição da alimentação em cada estágio e no fundo (ou o **Initial Sump Level**), na **Pressão Inicial** (*Initial Pressure*) (o colchão de inerte) e na **Temperatura Inicial** (*Initial Temperature*), sem vapor e sem vazões. A execução é então uma partida conduzida pela programação, do jeito que um operador a faria: a alimentação é ligada, o líquido cai pelos furos dos pratos que o vapor ainda não sustenta (**Tray Weeping**: a vazão de orifício da coluna de líquido claro através da área de furos, escalada pelo quanto a queda de pressão seca do vapor fica abaixo de 0.4 dessa coluna, o ponto de gotejamento de Fair), a carga térmica do refervedor sobe em rampa quando o seu estágio está coberto, o vapor sobe e enche o tambor, o refluxo começa pelo nível do tambor, a coluna se pressuriza do colchão de inerte até o set point do controlador de pressão, e os controladores de nível passam de manual para automático por eventos (a propriedade `ManualOverride` do controlador PID; em manual, o controlador escreve a sua saída manual, zero por padrão, na válvula). A **Minimum Pressure** é a pressão abaixo da qual o tambor não pode cair, um colchão de inerte ou um respiro para a atmosfera; a **Coolant Temperature** impede que o condensador retire calor de uma retenção que já está mais fria que o seu fluido refrigerante, e um estágio com carga térmica que contém apenas uma película de líquido aquece ou resfria no máximo 25 K por subpasso. Tanto a partida quanto o gotejamento precisam do vapor quase estacionário. A coluna benzeno-tolueno da biblioteca de casos parte desta forma de uma coluna vazia e fria até o seu estado estacionário de projeto em duas horas de tempo simulado.

##### Escopo e limites

Os pratos valvulados usam a queda de pressão no prato seco de Klein e a extensão de Bolles do ponto de gotejamento pelo ponto de equilíbrio fechado, com a velocidade de inundação de Fair ou de Kister e Haas sobre a área aberta das válvulas, ou o procedimento da Glitsch para pratos Ballast V-1 e V-4 de um passe; o modelo não inclui a distribuição de áreas de downcomer para múltiplos passes da Glitsch nem o seu gráfico de eficiência de pratos. Os pratos com borbulhadores usam o método de Bolles com fendas retangulares ou trapezoidais e, como alternativa, as relações de Dauphine modificadas com a correção de campânula molhada; o modelo não inclui os gráficos de gradiente de Bolles por espaçamento entre campânulas, e o gradiente vem da equação de Davies a partir da qual eles foram traçados (ou do usuário). O modelo de Rocha, Bravo e Fair precisa do lado da corrugação, que o catálogo contém para seis recheios e estima para os demais; os recheios de tela usam as mesmas equações com o fator de aumento de superfície da chapa metálica. A coluna baseada em taxas é um modelo de não equilíbrio por meio de eficiências por componente calculadas a partir da transferência de massa em cada estágio, com o equilíbrio na interface implícito nos valores K; ela não resolve as composições na interface nem as equações de filme de um modelo de Maxwell-Stefan, então o modelo não representa o acoplamento entre os fluxos de uma mistura multicomponente. A iteração com o solver escreve as eficiências de O’Connell dos pratos e o perfil de pressão; ela não redimensiona as seções entre as passagens.

#### Blocos de treinamento de operadores {#sec:ots_blocks}

A extensão de Treinamento de Operadores (*Operator Training*) acrescenta quatro blocos para plantas dinâmicas que um operador conduz a partir da sala de controle: o Flow-Through Exchanger, a Quasi-Steady Column, o Refrigeration System e o Vapor Pressure Analyzer. Eles vêm com o Operator Training Simulator (OTS), que faz parte da edição Patreon para membros Premium+, e funcionam em qualquer fluxograma dinâmico. O Refrigeration System e o Vapor Pressure Analyzer são atualizados antes de cada passo de uma sessão do OTS, então, em uma execução dinâmica fora de uma sessão, eles mantêm os valores do último cálculo estacionário. Os blocos abrem o mesmo editor, que lista as suas entradas e, abaixo delas, os seus resultados.

##### Flow-Through Exchanger

O Flow-Through Exchanger é um trocador casco e tubos ou kettle sem retenção, avaliado pelo seu UA. Cada lado passa a sua vazão de entrada diretamente, então uma válvula a montante ou a jusante define a vazão, e o trocador repassa a pressão do equipamento a jusante de volta para a sua entrada. Ele foi feito para trens de gás, onde as pequenas retenções dos trocadores comuns entre válvulas faziam a vazão oscilar.

###### Portas:

Side 1 Inlet e Side 1 Outlet, Side 2 Inlet e Side 2 Outlet. No serviço Two Streams, o lado 1 é o lado quente e cede calor ao lado 2. No serviço Utility, apenas o lado 1 é conectado.

###### Duas correntes:

a carga térmica segue a relação efetividade-NTU em contracorrente. A taxa de capacidade calorífica de cada lado é a sua variação de entalpia entre as duas temperaturas de entrada dividida por essa diferença, então um gás que condensa ou um líquido que ferve é considerado com o seu calor latente:


\[
C_h = \frac{w_h\,[h_h(T_h) - h_h(T_c)]}{T_h - T_c}, \qquad
C_c = \frac{w_c\,[h_c(T_h) - h_c(T_c)]}{T_h - T_c}, \qquad
Q = \varepsilon\, C_{\min} (T_h - T_c)
\]




\[
\varepsilon = \frac{1 - e^{-\mathrm{NTU}(1 - C_r)}}{1 - C_r\, e^{-\mathrm{NTU}(1 - C_r)}}, \qquad
\mathrm{NTU} = \frac{UA\,(1 - f)}{C_{\min}}, \qquad
C_r = \frac{C_{\min}}{C_{\max}}
\]


onde $f$ é a incrustação. Quando o lado 1 não está mais quente que o lado 2, a carga térmica é zero.

###### Utilidade:

a corrente troca calor com uma utilidade a uma temperatura fixa $T_u$, como um refrigerante em ebulição em um kettle ou um meio de aquecimento, e não consegue ultrapassar essa temperatura:


\[
Q_{\max} = w\,[h(T) - h(T_u)], \qquad
Q = Q_{\max}\left[1 - e^{-UA(1-f)(T - T_u)/Q_{\max}}\right] a
\]


onde $a$ é a disponibilidade da utilidade. Um controlador de temperatura pode limitar a carga térmica por meio de Duty Demand, como faz a válvula de refrigerante de um chiller. Enquanto nada escrever em Duty Demand, a carga térmica não é limitada. Um Refrigeration System que lista o trocador como membro escreve a sua temperatura de evaporação na Utility Temperature a cada passo.







| **Entrada** | **Padrão** | **Descrição** |
|:---|:---|:---|
| Service | Two Streams | Two Streams ou Utility |
| UA | 50000 W/K | Coeficiente global vezes a área |
| Fouling | 0 | O UA em uso é UA (1 $-$ Fouling), de 0 a 0.95 |
| Pressure Drop 1, 2 | 0 | De cada lado |
| Utility Temperature | $-$<!-- -->34 $^\circ$C | Serviço Utility |
| Duty Demand | sem limite | Serviço Utility: a maior carga térmica que a utilidade aceita |
| Availability | 1 | Serviço Utility: 1 normal, 0 perdida |



Os resultados são a Duty (positiva quando o calor sai do lado 1) e a Effectiveness.

##### Quasi-Steady Column

A Quasi-Steady Column é uma coluna de pratos para uma planta dinâmica, uma absorvedora ou uma absorvedora com refervedor, que o DWSIM resolve rigorosamente de tempos em tempos. Uma cópia privada da coluna, com o solver Napthali-Sandholm para uma absorvedora e o solver Inside-Out com refervedor, é resolvida de novo a partir das alimentações atuais a cada Refresh Interval de tempo simulado, ou antes quando a alimentação total, a pressão do topo ou a carga térmica do refervedor variam mais de 5 % (mas não com frequência maior que a cada 5 s). A solução é executada fora da thread de integração, então a planta continua andando enquanto a coluna é resolvida. Entre as soluções, cada passo divide cada componente das alimentações entre o vapor do topo e o fundo com as frações da última solução, e as saídas acompanham uma nova solução com um atraso de primeira ordem, a Constante de Tempo (*Time Constant*), que representa a inércia dos pratos.

###### Portas:

quatro entradas de alimentação, cada uma para o estágio que Feed Stages indica para ela (0 é o prato do topo), a saída de vapor do topo e a saída de fundo.

###### Condensador, tambor e fundo:

o condensador e o tambor de refluxo não ficam dentro da coluna. O vapor do topo vai para o próprio tambor da planta, e o refluxo volta como uma alimentação para o estágio do topo. Se você definir uma Carga Térmica do Condensador (*Condenser Duty*), a coluna retira esse calor do vapor do topo antes que ele saia, sem retenção, para que uma malha de temperatura no tambor possa manipulá-la, e a Condenser Coolant Temperature impede que o vapor do topo seja resfriado abaixo do fluido refrigerante. Se você definir um Sump Volume, o produto de fundo vai para um vaso de fundo abaixo dos pratos: a saída de fundo leva o que a válvula a jusante retira, na pressão do fundo mais a coluna de líquido, e o nível do fundo sobe e desce com a diferença.

###### Pressão:

em uma execução dinâmica, a coluna obtém a sua pressão do topo da corrente de saída do topo, que o tambor a jusante escreve, e repassa a cada alimentação a pressão do seu estágio.

###### Refervedor:

quando você define Reboiler como Yes, o estágio do fundo se torna um refervedor, e a coluna é resolvida como uma absorvedora com refervedor. O refervedor recebe a carga térmica da sua válvula de aquecimento, que é a Maximum Duty vezes a Heating Valve Opening vezes a Heating Availability, então uma malha de temperatura manipula a abertura, e o mau funcionamento Heating medium loss reduz a disponibilidade. Quando um cálculo estacionário é executado com uma Steady Bottom Temperature, a coluna atende a essa temperatura e dimensiona a válvula de aquecimento: se a Maximum Duty for zero, ela passa a ser o dobro da carga térmica encontrada, e a abertura assume o valor que fornece essa carga. Quando você liga ou desliga o refervedor, a coluna descarta a sua última solução e é resolvida de novo do zero.

###### Pratos sem líquido:

se o refluxo for perdido, os pratos entre o topo e a próxima alimentação abaixo dele secam, e um solver rigoroso não consegue resolver pratos sem líquido. A coluna então resolve sozinha a seção abaixo deles, com os pratos secos na temperatura do vapor que passa por eles, e o status informa quais estágios estão secos. Com um refervedor, se essa seção falhar com a carga térmica atual, a coluna mantém a temperatura atual do fundo, que a malha de temperatura do fundo então desloca.







| **Entrada** | **Padrão** | **Descrição** |
|:---|:---|:---|
| Stages | 10 | Pratos, incluindo o refervedor |
| Reboiler | No | Yes torna o estágio do fundo um refervedor |
| Feed Stages | 0,9 | Estágio de cada entrada, separados por vírgula |
| Top Pressure, Queda de Pressão | 20 bar, 0.2 bar | Para o cálculo estacionário |
| Refresh Interval | 20 s | Tempo simulado entre soluções |
| Constante de Tempo | 120 s | Atraso das saídas após uma solução |
| Steady Bottom Temperature | 0 (desligada) | Temperatura do fundo no cálculo estacionário |
| Maximum Duty | 0 | Carga térmica do refervedor com a válvula totalmente aberta |
| Heating Valve Opening | 50 % | Manipulada pela malha de temperatura do fundo |
| Heating Availability | 1 | 1 normal, 0 perdida |
| Carga Térmica do Condensador | 0 (nenhuma) | Calor retirado do vapor do topo |
| Condenser Coolant Temperature | 0 (sem limite) | Menor temperatura do vapor do topo |
| Sump Volume, Height, Initial Level | 0, 1 m, 0.5 m | O vaso de fundo abaixo dos pratos |
| Solver | automático | O solver da coluna privada |
| Pacote de Propriedades | automático | O pacote da primeira alimentação quando vazio |



Os resultados são as temperaturas do topo e do fundo, a carga térmica do refervedor, as vazões de vapor do topo e de fundo, a carga térmica do condensador aplicada, o nível do fundo, a temperatura de cada estágio, o momento da última solução e o status da coluna. A coluna guarda a sua última solução no arquivo da simulação, então uma planta que você carrega parte dela.

##### Refrigeration System

O Refrigeration System é um pacote de refrigeração mecânica (compressores parafuso, condensador e acumulador) como o processo o enxerga. Os evaporadores que ele atende retiram calor na temperatura de evaporação e, enquanto os compressores em operação conseguem suportar a carga, essa temperatura permanece no seu valor de projeto. Quando a carga fica acima do que eles suportam, porque um compressor desarma ou o processo traz mais calor, o refrigerante nos kettles se aquece, e a temperatura de evaporação sobe:


\[
\frac{dT_{\mathrm{evap}}}{dt} = \frac{Q_{\mathrm{load}} - n_{\mathrm{running}}\,Q_{\mathrm{compressor}}}{C_{\mathrm{inventory}}}
\]


então os evaporadores perdem carga térmica até que a carga e a capacidade se igualem de novo. Quando um compressor volta a partir, a temperatura cai da mesma forma. Ela permanece entre o valor de projeto e 15 $^\circ$C.

O bloco não tem portas. Members lista, separadas por vírgulas, as tags das unidades que ele atende: Flow-Through Exchangers no serviço Utility e Quasi-Steady Columns com condensador. Antes de cada passo, o bloco soma as suas cargas térmicas como a carga e escreve a temperatura de evaporação na Utility Temperature ou na Condenser Coolant Temperature delas.







| **Entrada** | **Padrão** | **Descrição** |
|:---|:---|:---|
| Members |  | Tags das unidades atendidas |
| Compressors Installed | 2 | De 1 a 6 |
| Compressor $i$ Running | 1, 0 | 1 põe o compressor em operação, 0 o para |
| Capacity per Compressor | 820 kW | Na temperatura de evaporação de projeto |
| Design Evaporating Temperature | $-$<!-- -->34 $^\circ$C |  |
| Inventory Heat Capacity | 7.5 MJ/K | Refrigerante nos kettles e na tubulação |



Os resultados são a temperatura de evaporação, a carga e a capacidade de refrigeração, e o número de compressores em operação. O faceplate do bloco tem botões de partida e de parada para cada compressor. O mau funcionamento Desarme do compressor de refrigeração (*Refrigeration compressor trip*) para um compressor, e o treinando só pode partir o compressor de novo depois que o instrutor elimina a falha.

##### Vapor Pressure Analyzer

O Vapor Pressure Analyzer é um analisador em linha em uma corrente de produto, como o que monitora a pressão de vapor do C5+ ou do GLP de uma unidade de processamento de gás. Uma vez por ciclo, ele toma a composição da corrente, calcula a sua pressão de ponto de bolha na temperatura de referência e mantém o resultado até o próximo ciclo, como faz um analisador por amostragem ou um resultado de laboratório. O resultado é a pressão de vapor verdadeira na temperatura de referência, e ele não é a pressão de vapor Reid do ensaio normalizado. Um transmissor lê a propriedade Pressão de Vapor (*Vapor Pressure*) do bloco, então o analisador pode alimentar alarmes, tendências e os objetivos de um exercício.

O bloco não tem portas: Sample Stream recebe a tag da corrente que ele amostra.







| **Entrada** | **Padrão** | **Descrição** |
|:---|:---|:---|
| Sample Stream |  | Tag da corrente amostrada |
| Reference Temperature | 37.8 $^\circ$C | 100 $^\circ$F |
| Tempo de Ciclo (*Cycle Time*) | 180 s | O resultado muda uma vez por ciclo |



