# Correntes

#### Corrente de matéria

A Corrente de Matéria (*Material Stream*) representa um fluxo de matéria que entra, sai ou passa entre as operações unitárias do fluxograma. O seu estado termodinâmico é determinado por um cálculo de flash cujo tipo é selecionado entre as seguintes opções:

- Temperatura e pressão

- Pressão e entalpia

- Pressão e entropia

- Pressão e fração de vapor

- Temperatura e fração de vapor

A especificação de flash selecionada determina quais duas variáveis de estado intensivas devem ser informadas; o DWSIM calcula as demais propriedades termodinâmicas a partir delas:

- Temperatura: temperatura da corrente

- Pressão: pressão absoluta da corrente

- Entalpia: entalpia específica da corrente

- Entropia: entropia específica da corrente

- Fração Molar (Fase Vapor) (*Molar Fraction (Vapor Phase)*): a fração molar da fase vapor da corrente

###### Composição

A composição da corrente pode ser especificada em qualquer uma das seguintes bases: fração molar, fração mássica, vazão molar, vazão mássica, fração volumétrica de líquido padrão, molalidade ou molaridade. A composição e as variáveis de estado de uma corrente de matéria só podem ser editadas quando ela não tem conexão a montante, isto é, quando ela é uma alimentação do fluxograma e não a saída de uma operação unitária. Quando uma corrente recebe as suas propriedades de uma operação unitária a montante, ela passa a ser somente leitura: todas as suas propriedades são calculadas por esse bloco a montante.

Quando a composição é especificada em frações molares ou mássicas, os valores devem somar um. O DWSIM só normaliza os valores informados depois que o usuário pressiona o botão "Apply / Commit Changes".

As opções de entrada por molaridade e por molalidade se destinam a simulações com eletrólitos. Na molaridade, as quantidades de soluto são informadas em mols e o volume de solvente em litros; na molalidade, as quantidades de soluto são informadas em mols e a massa de solvente em quilogramas.

###### Vazão

Pelo menos uma especificação de vazão (mássica, molar ou volumétrica) deve ser informada. As outras duas são calculadas pela equação de estado depois que a temperatura e a pressão são conhecidas. Quando a composição é informada como vazões molares ou mássicas de cada componente, a vazão total da corrente é calculada como a soma delas. Quando a composição é informada como frações, é preciso especificar uma vazão total separada no nível da corrente.

##### Método de cálculo

Depois que as variáveis de estado, a composição e a vazão necessárias são especificadas, a corrente de matéria é resolvida na seguinte sequência:

1.  Um cálculo de equilíbrio de fases (flash) determina o número de fases e a distribuição de cada componente entre elas.

2.  As propriedades termodinâmicas e de transporte de cada fase (densidade, entalpia, viscosidade etc.) são avaliadas individualmente com o pacote de propriedades selecionado.

3.  As propriedades globais da mistura são calculadas como médias das propriedades das fases, ponderadas pelas frações de fase.

Por padrão, é feito um flash temperatura–pressão (TP), mas uma especificação alternativa (por exemplo, pressão–entalpia) pode ser selecionada na configuração da simulação. Quando a corrente está em modo somente leitura (isto é, quando ela é a saída de uma operação unitária a montante), o tipo de flash é determinado pelos parâmetros fornecidos por essa operação; na maioria dos casos, também é um flash TP.

###### Substituição da fase de equilíbrio

Você pode substituir a fase de equilíbrio definindo a propriedade **Forçar Fase** (*Force Phase*) com o valor desejado (*Definição Global* (*Global Definition*), *Vapor*, *Líquido* (*Liquid*) ou *Sólido* (*Solid*). *Definição Global* fica selecionada por padrão e lê o valor das configurações do fluxograma. O valor padrão da propriedade válida para todo o fluxograma é *Não Forçar* (*Do Not Force*).

Quando esta propriedade é definida com um dos nomes de fase (*Vapor*, *Líquido* ou *Sólido*), o cálculo de equilíbrio é ignorado e todos os componentes são colocados na fase selecionada, com a mesma composição da mistura.

##### Parâmetros de saída

Os seguintes itens são calculados:

- Distribuição dos componentes entre as fases. As composições podem ser exibidas como frações molares ou mássicas pela lista suspensa Base da Composição (*Composition Basis*).

- Propriedades das fases: entalpia específica, entropia específica, massa molar, densidade, vazão volumétrica @ T e P, fração molar e mássica da fase, fator de compressibilidade, capacidade calorífica a pressão constante (Cp), Cp/Cv, condutividade térmica, tensão superficial (apenas fase líquida), viscosidade cinemática, viscosidade dinâmica.

- Propriedades da mistura: entalpia específica, entropia específica, massa molar, densidade, condutividade térmica.

Se a opção do algoritmo de flash ”Calculate bubble and dew points at stream conditions” estiver ativada, esses pontos também são mostrados na seção de propriedades ”Mistura” (*Mixture*).

#### Corrente de energia

A Corrente de Energia (*Energy Stream*) representa uma taxa de transferência de energia (potência) que entra ou sai da fronteira da simulação. Ela transporta cargas térmicas, trabalho de eixo ou potência elétrica consumidos ou produzidos pelas operações unitárias. Como o DWSIM resolve balanços em estado estacionário, a corrente de energia é especificada como potência (energia por unidade de tempo), e não como uma quantidade total de energia.

O valor da potência é especificado diretamente pelo usuário (por exemplo, para impor uma carga térmica fixa a um aquecedor) ou calculado pela operação unitária conectada como resultado do seu balanço de energia.

###### Parâmetros de entrada

Energia: energia por unidade de tempo (potência) representada pela corrente;

###### Parâmetros de saída

Este objeto não tem parâmetros de saída.

