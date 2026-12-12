# Configuração de uma simulação

Para executar uma simulação/fluxograma, você precisa adicionar alguns componentes, configurar um pacote de propriedades, adicionar objetos ao fluxograma e conectá-los entre si seguindo o fluxo do processo.

As duas primeiras são feitas em um de dois lugares. O assistente **Nova Simulação** (*New Simulation*) passa por elas em ordem quando uma simulação é criada, e a janela **Configurações da Simulação** (*Simulation Settings*), aberta por Editar \> Configurações da Simulação (*Edit \> Simulation Settings*) ou com Alt+M, guarda as mesmas configurações de forma permanente e é onde elas são alteradas depois. O assistente completa a simulação quando você clica em Concluir (*Finish*), e Cancelar (*Cancel*) desfaz o que ele fez. A janela Configurações da Simulação não tem um botão OK: cada alteração nela é gravada na simulação assim que é feita.

As etapas do assistente são listadas no seu lado esquerdo: Ponto de Partida (*Starting Point*), Processo (*Process*, quando você começa de um processo do catálogo), Componentes (*Compounds*), Reações (*Reactions*, quando o DWSIM encontra reações entre os componentes), Pacote de Propriedades (*Property Package*) e Unidades e opções (*Units and Options*). A janela Configurações da Simulação apresenta o mesmo conteúdo em abas: Componentes, Termodinâmica (*Thermodynamics*), Reações, Balanços de Massa e Energia (*Mass and Energy Balances*), Sistema de Unidades (*System of Units*), Comportamento (*Behavior*), Propriedades dos Objetos (*Object Properties*) e Detalhes (*Details*).

#### Processo {#sec:process-catalog}

A etapa **Processo** (*Process*) permite que o DWSIM configure a simulação para um processo típico. Ela aparece quando você escolhe **Um processo do catálogo** (*A Process of the Catalog*) na etapa Ponto de Partida (*Starting Point*). Com **Simulação em Branco** (*Blank Simulation*), você mesmo escolhe os componentes, o pacote de propriedades e as reações nas etapas seguintes.

Para usá-la, escolha uma indústria na lista acima dos processos (ou mantenha **Todas as indústrias** (*All industries*)) e um processo na lista. A caixa de busca encontra um processo pelo nome, pela descrição, pelos componentes ou pela indústria. O painel à direita descreve o processo e lista os seus componentes, pacote de propriedades, reações, sistema de unidades e fluxograma inicial. Se um processo precisa de uma operação unitária ou de um pacote de propriedades do Patreon, ele mostra o mesmo selo de nível (L1, L2 ou L3) que a paleta de objetos.

Quando você sai da etapa, o DWSIM adiciona os componentes, o pacote de propriedades e as reações do processo à simulação, define o seu sistema de unidades e registra o tipo de processo e os componentes principais nos metadados da simulação. As etapas seguintes mostram o que foi adicionado, e você pode alterar qualquer parte disso. Se você voltar e escolher outro processo, o que o primeiro adicionou é removido de novo e, se você clicar em Cancelar (*Cancel*), tudo isso é removido.

Abaixo da lista, **Quando você clicar em Concluir** (*When you click Finish*) escolhe o que acontece no final do assistente:

- **Deixar o fluxograma vazio (*Leave the flowsheet empty*):** O assistente não adiciona nenhum objeto ao fluxograma. É o padrão para um processo que não tem um fluxograma inicial.

- **Montar o fluxograma inicial (*Build the starting flowsheet*):** O assistente adiciona as correntes de alimentação, as operações unitárias principais e as suas conexões, com especificações que permitem resolver o fluxograma como está, e organiza o layout. É o padrão para um processo que tem um fluxograma inicial. As composições das alimentações e as especificações são apenas um ponto de partida: confira-as com o seu próprio processo antes de usar os resultados.

- **Pedir ao Assistente de IA (*Ask the AI Assistant for it*):** O assistente Nova Simulação envia o processo ao Assistente do DWSIM (*DWSIM Assistant*), que monta um fluxograma inicial. Esta opção aparece quando o Assistente do DWSIM está instalado.

Alguns processos, como a fábrica de celulose kraft ou a refinaria de alumina Bayer, são oferecidos apenas como simulações prontas. O painel de um processo desses informa isso, e as suas simulações estão na página Exemplos e Casos (*Examples and Cases*) da tela de boas-vindas.

Os processos vêm de arquivos de catálogo embutidos no DWSIM. Você pode adicionar seus próprios processos, ou substituir um processo embutido com o mesmo id, colocando arquivos de catálogo (JSON) na pasta Process Catalog de DWSIM Application Data, na sua pasta Documentos.



<a id="fig:newsim-process-cp"></a>
![<span id="fig:newsim-process-cp" data-label="fig:newsim-process-cp"></span>A etapa Processo (<em>Process</em>) do assistente Nova Simulação (<em>New Simulation</em>).](images/screens111/newsim_process_cp.png)

*Figura 1: <span id="fig:newsim-process-cp" data-label="fig:newsim-process-cp"></span>A etapa Processo (<em>Process</em>) do assistente Nova Simulação (<em>New Simulation</em>).*



#### Componentes

O DWSIM precisa de duas informações essenciais para iniciar corretamente uma simulação. A primeira se refere aos componentes disponíveis.

A lista de componentes é a etapa **Componentes** (*Compounds*) do assistente e a aba **Componentes** da janela Configurações da Simulação (*Simulation Settings*). Para adicionar um componente à simulação, encontre-o com a caixa de busca e marque-o na lista. Para remover um componente adicionado, desmarque-o.

Os componentes que não estão nos bancos de dados que acompanham o DWSIM podem ser criados ou importados com as ferramentas do menu **Ferramentas** (*Tools*), descritas mais adiante nesta parte.



<a id="fig:newsim-compounds-cp"></a>
![<span id="fig:newsim-compounds-cp" data-label="fig:newsim-compounds-cp"></span>A etapa Componentes (<em>Compounds</em>) do assistente Nova Simulação (<em>New Simulation</em>).](images/screens111/newsim_compounds_cp.png)

*Figura 2: <span id="fig:newsim-compounds-cp" data-label="fig:newsim-compounds-cp"></span>A etapa Componentes (<em>Compounds</em>) do assistente Nova Simulação (<em>New Simulation</em>).*



#### Pacotes de propriedades

O pacote de propriedades consiste em um conjunto de métodos e modelos para o cálculo das propriedades físicas e químicas das correntes de matéria da simulação. Ele é composto por um modelo termodinâmico - uma equação de estado ou um modelo híbrido - e por métodos de cálculo de propriedades, como a tensão superficial da fase líquida.



<a id="fig:newsim-package-cp"></a>
![<span id="fig:newsim-package-cp" data-label="fig:newsim-package-cp"></span>A etapa Pacote de Propriedades (<em>Property Package</em>) do assistente Nova Simulação (<em>New Simulation</em>).](images/screens111/newsim_package_cp.png)

*Figura 3: <span id="fig:newsim-package-cp" data-label="fig:newsim-package-cp"></span>A etapa Pacote de Propriedades (<em>Property Package</em>) do assistente Nova Simulação (<em>New Simulation</em>).*



Os pacotes de propriedades são adicionados na etapa **Pacote de Propriedades** (*Property Package*) do assistente e na aba **Termodinâmica** (*Thermodynamics*) da janela Configurações da Simulação (*Simulation Settings*). No assistente, se você clicar em um pacote recomendado ou escolher um pacote na lista, ele adiciona uma cópia do pacote à simulação, e, na aba Termodinâmica, uma escolha na caixa de combinação faz o mesmo. O mesmo pacote pode ser adicionado mais de uma vez, com configurações diferentes a cada vez.

Os pacotes adicionados são listados abaixo, em uma grade onde o nome pode ser editado e cada pacote pode ser inspecionado, copiado ou removido.**Configurar** (*Configure*) abre o editor do pacote de propriedades, cujas abas são:

- **Parâmetros de Interação** (*Interaction Parameters*) - os parâmetros binários do modelo, mostrados apenas para os pacotes que os usam. Os pares que faltam podem ser estimados ou regredidos a partir de dados experimentais.

- **Cálculos de Equilíbrio** (*Equilibrium Calculations*) - o método numérico usado nos cálculos de equilíbrio de fases (Nested Loops, Inside-Out ou Gibbs Minimization), o tipo de equilíbrio a forçar, o procedimento de segurança (fail-safe) e as tolerâncias de convergência.

- **Cálculos de Propriedades** (*Property Calculations*) - a correlação usada para cada propriedade física.

- **Configurações de Eletrólitos** (*Electrolyte Settings*) - o conjunto de reações e as configurações do solver dos pacotes de eletrólitos, mostrados apenas para esses pacotes.

- **Configurações Avançadas** (*Advanced Settings*) - os componentes forçados na fase sólida e as substituições de propriedades descritas no capítulo sobre scripts em Python.



<a id="fig:Viewing-Property-Packages"></a>
![<span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Pacotes de propriedades adicionados na aba Termodinâmica (<em>Thermodynamics</em>) da janela Configurações da Simulação (<em>Simulation Settings</em>).](images/screens102/Captura de tela 2026-08-21 101745.png)

*Figura 4: <span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Pacotes de propriedades adicionados na aba Termodinâmica (<em>Thermodynamics</em>) da janela Configurações da Simulação (<em>Simulation Settings</em>).*






![O editor do pacote de propriedades.](images/screens102/Captura de tela 2026-08-21 101759.png)

*O editor do pacote de propriedades.*



###### Múltiplos pacotes de propriedades

O DWSIM permite adicionar vários pacotes de propriedades a uma única simulação (Figura [4](#fig:Viewing-Property-Packages)), e cada um deles pode ser associado individualmente a cada operação unitária e corrente de matéria.

###### Pular o cálculo de equilíbrio em correntes bem definidas

Faz o solver do fluxograma evitar retrabalho e pular os cálculos de equilíbrio nas correntes de matéria conectadas a portas específicas, como as saídas de vasos separadores e de colunas de destilação.

###### Forçar a fase da corrente de matéria

Você pode substituir a fase de equilíbrio de **todas** as correntes de matéria do fluxograma definindo esta propriedade com o valor desejado (*Vapor*, *Líquido* (*Liquid*) ou *Sólido* (*Solid*). O valor padrão é *Não Forçar* (*Do Not Force*).

Quando esta propriedade é definida com o nome de uma das fases (*Vapor*, *Líquido* ou *Sólido*), o cálculo de equilíbrio de todas as correntes de matéria é ignorado, e todos os componentes são colocados na fase selecionada com a mesma composição da mistura.

#### Sistemas de unidades

O DWSIM tem três sistemas de unidades básicos: **Sistema SI** (*SI System*) (selecionado por padrão), **Sistema CGS** (*CGS System*) e **Sistema Inglês (Imperial)** (*English (Imperial) System*). O sistema de unidades em uso é selecionado na aba **Sistema de Unidades** (*System of Units*) da janela Configurações da Simulação (*Simulation Settings*), que também lista a unidade escolhida para cada grandeza.




![A aba Sistema de Unidades (<em>System of Units</em>) da janela Configurações da Simulação (<em>Simulation Settings</em>).](images/screens102/Captura de tela 2026-08-21 101814.png)

*A aba Sistema de Unidades (<em>System of Units</em>) da janela Configurações da Simulação (<em>Simulation Settings</em>).*



Você também pode criar um sistema de unidades personalizado em **Ferramentas \> Sistemas de Unidades** (*Tools \> Systems of Units*). Um novo conjunto começa como cópia de um existente, e então cada grandeza recebe a unidade que você quiser. Vale lembrar que o sistema de unidades pode ser alterado a qualquer momento durante a simulação - todos os valores na tela são convertidos imediatamente.




![Criação de um novo Sistema de Unidades (<em>System of Units</em>).](images/screens102/Captura de tela 2026-08-21 101826.png)

*Criação de um novo Sistema de Unidades (<em>System of Units</em>).*



