# Configuração de uma simulação

Para executar uma simulação/fluxograma, você precisa adicionar alguns componentes, configurar um pacote de propriedades, adicionar objetos ao fluxograma e conectá-los entre si seguindo o fluxo do processo.

As duas primeiras etapas podem ser feitas em dois lugares. O **Assistente de Configuração da Simulação** (*Simulation Setup Wizard*) percorre essas etapas em ordem e aparece sozinho quando uma simulação é criada; a janela **Configurações da Simulação** (*Simulation Settings*), aberta em Editar \> Configurações da Simulação (*Edit \> Simulation Settings*) ou com Alt+M, guarda as mesmas configurações de forma permanente e é onde elas são alteradas depois. Nenhuma das duas tem um botão OK: cada alteração é gravada na simulação assim que é feita, por isso, se o assistente for fechado no meio, ele mantém o que já foi informado.

O assistente tem nove etapas, listadas no seu lado esquerdo: Introdução (*Introduction*), Tipo de Processo (*Process Type*), Componentes (*Compounds*), Reações (*Reactions*), Pacotes de Propriedades (*Property Packages*), Sistema de Unidades (*System of Units*), Comportamento (*Behavior*), Desfazer/Refazer (*Undo/Redo*) e Detalhes (*Details*). A janela Configurações da Simulação apresenta o mesmo conteúdo em abas: Componentes, Termodinâmica (*Thermodynamics*), Reações, Balanços de Massa e Energia (*Mass and Energy Balances*), Sistema de Unidades, Comportamento, Propriedades dos Objetos (*Object Properties*) e Detalhes.

#### Tipo de processo

A etapa **Tipo de Processo** (*Process Type*) permite que o DWSIM prepare a simulação para um processo típico. Tudo nela é opcional: **Simulação em Branco** (*Blank Simulation*) fica selecionada quando a etapa abre e, com essa opção, o assistente segue como sempre, com os componentes, o pacote de propriedades e as reações escolhidos manualmente nas etapas seguintes.

Para usá-la, escolha uma indústria à esquerda (ou mantenha **All industries**) e um processo na lista do meio. A caixa de busca acima da lista encontra um processo pelo nome, pela descrição, pelos componentes ou pela indústria, e Enter seleciona o primeiro encontrado. O painel da direita descreve o processo e lista os seus componentes, pacote de propriedades, reações e sistema de unidades. Se um processo precisar de uma operação unitária ou de um pacote de propriedades do Patreon, ele mostra o mesmo selo de nível (L1, L2 ou L3) da paleta de objetos, com um cadeado quando a assinatura atual não inclui esse nível.

Quando você sai da etapa, o DWSIM adiciona à simulação os componentes, o pacote de propriedades e as reações do processo, define o seu sistema de unidades e registra o tipo de processo e os componentes principais nos metadados da simulação. As etapas seguintes mostram o que foi adicionado, e você pode alterar qualquer item. Se você voltar e escolher outro processo, o que o primeiro adicionou é retirado de novo.

Na parte inferior do painel, **Quando você clicar em Concluir** (*When you click Finish*) define o que acontece no final do assistente:

- **Começar com um fluxograma vazio** (*Start with an empty flowsheet*) (o padrão) deixa o fluxograma vazio.

- **Montar o fluxograma inicial deste processo** (*Build the starting flowsheet of this process*) adiciona as correntes de alimentação, as operações unitárias principais e as suas conexões, com especificações que permitem resolver o fluxograma como está, e organiza o layout. As composições das alimentações e as especificações são apenas um ponto de partida: confira-as com o seu próprio processo antes de usar os resultados.

- **Pedir ao Assistente de IA um fluxograma inicial** (*Ask the AI Assistant for a starting flowsheet*) envia o processo ao Assistente do DWSIM (*DWSIM Assistant*), que monta um fluxograma. Esta opção aparece quando o Assistente está instalado.

**Ou abra uma simulação pronta** (*Or open a ready-made simulation*) lista as simulações do processo que estão na pasta de exemplos e na Biblioteca de Casos (*Case Library*). **Abrir** (*Open*) abre a simulação selecionada no lugar da nova (um caso da Biblioteca de Casos é baixado antes), e a nova simulação vazia é fechada sem pedir para ser salva. Alguns processos, como a fábrica de celulose kraft ou a refinaria de alumina Bayer, são oferecidos apenas dessa forma.

Os processos vêm de arquivos de catálogo embutidos no DWSIM. Você pode adicionar seus próprios processos, ou substituir um processo embutido com o mesmo id, colocando arquivos de catálogo (JSON) na pasta Process Catalog de DWSIM Application Data, na sua pasta Documentos.




![A etapa Tipo de Processo (<em>Process Type</em>) do Assistente de Configuração da Simulação (<em>Simulation Setup Wizard</em>).](images/screens103/process_type.png)

*A etapa Tipo de Processo (<em>Process Type</em>) do Assistente de Configuração da Simulação (<em>Simulation Setup Wizard</em>).*



#### Componentes

O DWSIM precisa de duas informações essenciais para iniciar corretamente uma simulação. A primeira se refere aos componentes disponíveis.

A lista de componentes é a etapa **Componentes** (*Compounds*) do assistente e a aba **Componentes** da janela Configurações da Simulação (*Simulation Settings*). Para adicionar um componente à simulação, encontre-o com a caixa de busca e selecione-o na lista. Para remover um componente adicionado, basta desmarcá-lo.

Os componentes que não estão nos bancos de dados que acompanham o DWSIM podem ser criados ou importados com as ferramentas do menu **Ferramentas** (*Tools*), descritas mais adiante nesta parte.




![Seleção de um componente com o Assistente de Configuração da Simulação (<em>Simulation Setup Wizard</em>).](images/screens102/Captura de tela 2026-08-21 101638.png)

*Seleção de um componente com o Assistente de Configuração da Simulação (<em>Simulation Setup Wizard</em>).*



#### Pacotes de propriedades

O pacote de propriedades consiste em um conjunto de métodos e modelos para o cálculo das propriedades físicas e químicas das correntes de matéria da simulação. Ele é composto por um modelo termodinâmico - uma equação de estado ou um modelo híbrido - e por métodos de cálculo de propriedades, como a tensão superficial da fase líquida.




![Seleção de um pacote de propriedades com o Assistente de Configuração da Simulação (<em>Simulation Setup Wizard</em>).](images/screens102/Captura de tela 2026-08-21 101720.png)

*Seleção de um pacote de propriedades com o Assistente de Configuração da Simulação (<em>Simulation Setup Wizard</em>).*



Os pacotes de propriedades são adicionados na etapa **Pacotes de Propriedades** (*Property Packages*) do assistente e na aba **Termodinâmica** (*Thermodynamics*) da janela Configurações da Simulação (*Simulation Settings*). Quando você escolhe um pacote na caixa de combinação, uma cópia dele é adicionada à simulação; o mesmo pacote pode ser adicionado mais de uma vez, com configurações diferentes a cada vez.

Os pacotes adicionados são listados abaixo, em uma grade onde o nome pode ser editado e cada pacote pode ser inspecionado, copiado ou removido.**Configurar** (*Configure*) abre o editor do pacote de propriedades, cujas abas são:

- **Parâmetros de Interação** (*Interaction Parameters*) - os parâmetros binários do modelo, mostrados apenas para os pacotes que os usam. Os pares que faltam podem ser estimados ou regredidos a partir de dados experimentais.

- **Cálculos de Equilíbrio** (*Equilibrium Calculations*) - o método numérico usado nos cálculos de equilíbrio de fases (Nested Loops, Inside-Out ou Gibbs Minimization), o tipo de equilíbrio a forçar, o procedimento de segurança (fail-safe) e as tolerâncias de convergência.

- **Cálculos de Propriedades** (*Property Calculations*) - a correlação usada para cada propriedade física.

- **Configurações de Eletrólitos** (*Electrolyte Settings*) - o conjunto de reações e as configurações do solver dos pacotes de eletrólitos, mostrados apenas para esses pacotes.

- **Configurações Avançadas** (*Advanced Settings*) - os componentes forçados na fase sólida e as substituições de propriedades descritas no capítulo sobre scripts em Python.



<a id="fig:Viewing-Property-Packages"></a>
![<span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Pacotes de propriedades adicionados na aba Termodinâmica (<em>Thermodynamics</em>) da janela Configurações da Simulação (<em>Simulation Settings</em>).](images/screens102/Captura de tela 2026-08-21 101745.png)

*Figura 1: <span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Pacotes de propriedades adicionados na aba Termodinâmica (<em>Thermodynamics</em>) da janela Configurações da Simulação (<em>Simulation Settings</em>).*






![O editor do pacote de propriedades.](images/screens102/Captura de tela 2026-08-21 101759.png)

*O editor do pacote de propriedades.*



###### Múltiplos pacotes de propriedades

O DWSIM permite adicionar vários pacotes de propriedades a uma única simulação (Figura [1](#fig:Viewing-Property-Packages)), e cada um deles pode ser associado individualmente a cada operação unitária e corrente de matéria.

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



