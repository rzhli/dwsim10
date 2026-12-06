# Introdução

Os modelos dinâmicos de processo diferem dos modelos em estado estacionário pela capacidade de capturar o comportamento dependente do tempo. A diferença vai além de simplesmente acrescentar uma dimensão de tempo: os modelos dinâmicos incorporam termos de acúmulo de matéria e de energia, a dinâmica das malhas de controle e a retenção (holdup) dos equipamentos, e assim fornecem uma representação mais realista da operação real da planta.

Enquanto a análise em estado estacionário é usada principalmente no projeto do fluxograma do processo, em geral para determinar os balanços de massa e energia e os tamanhos aproximados dos equipamentos, ou talvez as propriedades das correntes, a capacidade dos modelos dinâmicos de modelar o comportamento transiente abre um mundo inteiramente novo de aplicações. As aplicações típicas dos modelos dinâmicos são as seguintes:

- análise do comportamento transiente, incluindo o desempenho durante a partida, a parada e as mudanças de carga;

- análise e projeto de esquemas de controle regulatório (isto é, PID);

- projeto de procedimentos operacionais ótimos, por exemplo, para otimizar a transição entre graus de produto;

- projeto de processos em batelada;

- projeto de processos contínuos inerentemente dinâmicos;

- ajuste de dados de operações fora do estado estacionário, por exemplo, de experimentos dinâmicos, que contêm muito mais informação que os experimentos em estado estacionário, ou estimativa de parâmetros do processo a partir de dados transientes da planta;

- análise de segurança;

- contabilização de inventário e reconciliação de dados da planta;

- reestimativa de parâmetros online ou offline para determinar parâmetros operacionais importantes;

- sensores virtuais (soft sensors) online;

- treinamento de operadores.

A simulação dinâmica exige mais esforço computacional e é matematicamente mais complexa que a análise em estado estacionário. Conceitualmente, ela pode ser vista como uma sequência de avaliações quase estacionárias em passos de tempo discretos, com as variáveis de estado atualizadas em cada passo de acordo com as variações acumuladas de matéria e de energia.

O modelo dinâmico usa os mesmos pacotes de propriedades físicas do modelo em estado estacionário e simula o comportamento do sistema químico de forma semelhante. Por outro lado, o modelo dinâmico usa um conjunto diferente de equações de conservação, que consideram as variações que ocorrem ao longo do tempo.

As equações dos balanços de matéria, de energia e de composição incluem um termo adicional de acúmulo (volume), que é derivado em relação ao tempo. A integração numérica é usada para determinar o comportamento do processo em passos de tempo sucessivos. Quanto menor o passo, mais a solução calculada se aproxima da solução analítica. No entanto, esse ganho de rigor é compensado pelo tempo de cálculo adicional necessário para simular o mesmo intervalo de tempo real. Um compromisso razoável é obtido quando se usa o maior passo possível que mantenha um grau aceitável de precisão sem tornar o cálculo instável.

No DWSIM, a modelagem dinâmica é feita pelo **Gerenciador de Dinâmica** (*Dynamics Manager*). Os componentes da modelagem dinâmica incluem **Eventos** (*Events*) e **Conjuntos de Eventos** (*Event Sets*), **Matrizes de Causa e Efeito** (*Cause-and-Effect Matrices*), **Integradores** (*Integrators*), **Variáveis Monitoradas** (*Monitored Variables*) e **Cronogramas** (*Schedules*).

