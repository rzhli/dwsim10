# Estrutura e configuração da simulação dinâmica

#### Configuração do modelo dinâmico

Um modelo dinâmico no DWSIM pode ser configurado a partir de um fluxograma resolvido no modo de estado estacionário. Além disso, cada Corrente de Matéria (*Material Stream*) de fronteira deve ter uma especificação de pressão ou de vazão. No modo dinâmico, uma operação unitária Válvula (*Valve*) conectada a essas correntes determina as relações pressão-vazão do resto do fluxograma à medida que os demais blocos de Operação Unitária (*Unit Operation*) são resolvidos em cada passo de tempo (Figura [1](#fig:dyn1)).



<a id="fig:dyn1"></a>
![<span id="fig:dyn1" data-label="fig:dyn1"></span>Exemplo de um fluxograma válido para o modo dinâmico. As duas correntes de fronteira estão conectadas a válvulas. A corrente de entrada tem uma especificação de vazão, enquanto a corrente de saída tem a pressão especificada.](images/screens60/dyn1.png)

*Figura 1: <span id="fig:dyn1" data-label="fig:dyn1"></span>Exemplo de um fluxograma válido para o modo dinâmico. As duas correntes de fronteira estão conectadas a válvulas. A corrente de entrada tem uma especificação de vazão, enquanto a corrente de saída tem a pressão especificada.*



#### Conjuntos de eventos

Os eventos dinâmicos são mudanças de propriedades que ocorrem em um passo de tempo definido. Um grupo de eventos dinâmicos é chamado de Conjunto de Eventos (*Event Set*).

As mudanças de propriedade podem passar do estado anterior para o novo ’subitamente’ (mudança em degrau), linearmente, log-linearmente, log-linearmente inverso ou aleatoriamente entre os dois estados (o estado de referência e o estado definido pelo próprio evento).

#### Matrizes de causa e efeito

As Matrizes de Causa e Efeito (*Cause-and-Effect Matrices*) consistem em um conjunto de mudanças de propriedades que ocorrem depois que um alarme é ativado durante a simulação dinâmica. Cada ativação de alarme dispara uma mudança de propriedade definida pelo usuário.

#### Integradores

Os integradores são os componentes responsáveis por executar o fluxograma sequencialmente em uma simulação dinâmica. Eles podem ser configurados para rodar durante um tempo especificado, em intervalos fixos, e acionam os solvers de balanço de massa e de energia conforme a preferência do usuário.

##### Variáveis monitoradas

Cada integrador pode ter um conjunto de variáveis monitoradas, isto é, um conjunto de propriedades de objetos cujos valores são armazenados após cada passo de integração. Os valores das variáveis monitoradas podem ser exportados para visualização posterior na Planilha (*Spreadsheet*).

#### Cronogramas

O Cronograma (*Schedule*) é um conjunto de definições que, em conjunto, pode ser considerado um *estudo de caso* no contexto de uma simulação dinâmica. Para que um cronograma seja executado, os seguintes itens devem estar definidos:

- Integrador Associado (*Associated Integrator*) (obrigatório)

- Conjunto de Eventos (*Event Set*) (opcional)

- Matriz de Causa e Efeito (*Cause-and-Effect Matrix*) (opcional)

- Estado Inicial do Fluxograma (*Initial Flowsheet State*) (opcional)

Um cronograma pode ser executado na janela **Controles do Integrador** (*Integrator Controls*). Depois que um cronograma é executado, os resultados (os valores das variáveis monitoradas em cada passo) podem ser copiados para uma nova planilha.

