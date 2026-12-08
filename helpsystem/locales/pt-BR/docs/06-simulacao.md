# Simulação

#### Interface do usuário

Quando você cria uma simulação, pelo cartão Nova Simulação (*New Simulation*) da tela de boas-vindas ou pelo menu Arquivo (*File*), o DWSIM abre o assistente **Nova Simulação** sobre ela (Seção [Assistente Nova Simulação](#sec:new-simulation-wizard)). As configurações que o assistente grava ficam na **janela de configuração** (Figura [3](#fig:figura-config)), onde você pode alterá-las a qualquer momento. A janela de configuração tem as seguintes abas:

- ***Componentes* (Compounds) -** Adicionar ou remover componentes da simulação e utilitários de frações de petróleo (pseudocomponentes).

- ***Base* (Basis) -** Configuração do pacote de propriedades, seleção do algoritmo de flash de equilíbrio de fases e outras configurações avançadas do modelo termodinâmico.

- ***Sistema* **de Unidades** (System of Units) -** Gerenciamento dos sistemas de unidades.

- ***Comportamento*** (*Behavior*) - Opções para controlar certos comportamentos do ambiente de fluxogramas.

- ***Propriedades dos Objetos*** (*Object Properties*) - Definição das propriedades dos objetos que serão exibidas nas tabelas flutuantes do fluxograma.

- ***Informação* (Information) -** Informações da simulação (título, autor e descrição), formatação numérica e configurações de senha.

#### Assistente Nova Simulação {#sec:new-simulation-wizard}

O assistente Nova Simulação (*New Simulation*) configura uma nova simulação em poucas etapas, que são listadas no seu lado esquerdo (Figura [1](#fig:newsim-start)). Voltar (*Back*) e Avançar (*Next*) passam de uma etapa a outra, e você pode clicar em uma etapa que já visitou para voltar a ela. Quando você clica em **Concluir** (*Finish*), o assistente completa a simulação. Se você clicar em **Cancelar** (*Cancel*), o assistente desfaz o que fez, e a simulação fica como estava antes de o assistente abrir. As interfaces Clássica e Multiplataforma mostram o mesmo assistente, com as mesmas etapas.



<a id="fig:newsim-start"></a>
![<span id="fig:newsim-start" data-label="fig:newsim-start"></span>A etapa Ponto de Partida (<em>Starting Point</em>) do assistente Nova Simulação (<em>New Simulation</em>).](images/screens111/newsim_start.png)

*Figura 1: <span id="fig:newsim-start" data-label="fig:newsim-start"></span>A etapa Ponto de Partida (<em>Starting Point</em>) do assistente Nova Simulação (<em>New Simulation</em>).*



As etapas são as seguintes:

- **Ponto de Partida (*Starting Point*):** Você começa de uma simulação em branco, de um processo do catálogo ou de um exemplo pronto. Se você escolher um exemplo, o assistente fecha a nova simulação e a tela de boas-vindas mostra a sua página Exemplos e Casos (*Examples and Cases*). Esta opção aparece quando a nova simulação é a única aberta. Quando o Assistente de IA está instalado, você também pode descrever o processo para ele, e o Assistente de IA monta a simulação a partir da sua descrição.

- **Processo (*Process*):** Esta etapa aparece quando você começa de um processo do catálogo. Você escolhe uma indústria e um processo, ou encontra o processo com a caixa de busca, e o painel à direita descreve o processo e lista os seus componentes, pacote de propriedades, reações, sistema de unidades e fluxograma inicial. Abaixo da lista, **Quando você clicar em Concluir** (*When you click Finish*) escolhe se o assistente deixa o fluxograma vazio, monta o fluxograma inicial do processo ou pede ao Assistente de IA que o monte. A subseção Processo de Configuração de uma simulação, na parte da interface multiplataforma, descreve esta etapa em detalhe (Seção [Processo](12-configuracao-de-uma-simulacao.md#sec:process-catalog)).

- **Componentes (*Compounds*):** Você marca os componentes da simulação. A caixa de busca encontra um componente pelo nome, pela fórmula ou pelo número CAS, e Enter marca o primeiro resultado. **Mostrar as propriedades** (*Show the Properties*) mostra os dados do componente selecionado. **Adicionar de outras fontes** (*Add From Other Sources*) adiciona componentes das bibliotecas Thermo e Chemicals, de fontes online, de um arquivo JSON ou do índice local do ThermoData, cria frações de petróleo e cria um componente a partir de grupos UNIFAC. Quando você começa de um processo, os seus componentes já estão marcados.

- **Reações (*Reactions*):** Esta etapa aparece somente quando o DWSIM encontra reações entre os componentes escolhidos na sua biblioteca de reações de combustão, cinéticas, catalíticas, ácido-base e de precipitação. Você marca as reações de que a simulação precisa e, quando você clica em Concluir, o assistente as adiciona ao conjunto de reações padrão.

- **Pacote de Propriedades (*Property Package*):** O assistente recomenda até três pacotes de propriedades para os componentes escolhidos, cada um com o motivo da escolha (Figura [2](#fig:newsim-package)), e a lista abaixo tem todos os outros pacotes. Se você clicar em uma recomendação ou escolher um pacote da lista, o assistente o adiciona à tabela de pacotes de propriedades da simulação, onde você pode renomeá-lo, configurá-lo ou removê-lo. **Fases no flash** (*Phases in the flash*) define as fases que o flash calcula.

- **Unidades e opções (*Units and Options*):** Você escolhe o sistema de unidades e pode editá-lo ou criar um novo. A etapa também define como o DWSIM se comporta enquanto você monta o fluxograma (edição de um objeto com um clique duplo, resolução inteligente, flash à prova de falhas, desfazer e refazer), o nome da simulação e os formatos de números.



<a id="fig:newsim-package"></a>
![<span id="fig:newsim-package" data-label="fig:newsim-package"></span>A etapa Pacote de Propriedades (<em>Property Package</em>) do assistente Nova Simulação (<em>New Simulation</em>).](images/screens111/newsim_package.png)

*Figura 2: <span id="fig:newsim-package" data-label="fig:newsim-package"></span>A etapa Pacote de Propriedades (<em>Property Package</em>) do assistente Nova Simulação (<em>New Simulation</em>).*



A recomendação segue regras simples sobre os componentes. Por exemplo, a água pura recebe as tabelas de vapor, sais ou íons em água recebem um pacote de eletrólitos, hidrocarbonetos com gases leves recebem uma equação de estado cúbica, e componentes polares recebem um modelo de coeficiente de atividade. Se um pacote recomendado não estiver instalado, o assistente o ignora.

Quando você clica em **Concluir**, o assistente adiciona os componentes, os pacotes de propriedades e as reações à simulação, define as unidades e as opções e monta o fluxograma inicial, se você o pediu. Depois, você pode alterar tudo o que o assistente define na janela de configuração.

#### Configuração



<a id="fig:figura-config"></a>
![<span id="fig:figura-config" data-label="fig:figura-config"></span>Janela de configuração da simulação.](images/screens84/1.png)

*Figura 3: <span id="fig:figura-config" data-label="fig:figura-config"></span>Janela de configuração da simulação.*



A janela de configuração da simulação (Figura [3](#fig:figura-config)) é a interface onde se encontram todas as funções de configuração e personalização de uma simulação no DWSIM. Nessa janela, o usuário pode gerenciar os componentes da simulação e o pacote de propriedades (modelo termodinâmico), configurar o ambiente de reações, o sistema de unidades e o formato dos números, entre outras opções.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">A janela de configuração da simulação pode ser acessada a qualquer momento quando uma simulação está aberta no DWSIM. As alterações feitas por meio dela têm efeito imediato na simulação.</span> |
> |:---|:--:|

##### Componentes

Há duas informações essenciais que o DWSIM exige para iniciar corretamente uma simulação. A primeira se refere aos ***componentes*** (ou ***compostos***) disponíveis. O DWSIM vem com seis bancos de dados de componentes padrão (DWSIM, ChemSep, Biodiesel, CoolProp, ChEDL e Electrolytes), com um total de mais de 1500 componentes disponíveis para a sua simulação.

Para adicionar um componente à simulação, selecione-o na lista à esquerda e clique em **Adicionar \>** (*Add \>*). Para remover um componente adicionado, selecione-o na lista à direita e clique em **\< Remover** (*\< Remove*). Para ver os dados de um componente de uma lista, clique no botão **View Data** correspondente.

O DWSIM também permite importar dados completos de componentes de **Fontes online** (*Online Sources*) ou de **arquivos JSON**, pelo menu Adicionar de outras fontes (*Add From Other Sources*) do assistente Nova Simulação (*New Simulation*) ou pelos botões do painel Configurações da Simulação (*Simulation Settings*). Se você encontrar um componente nessas fontes com um conjunto mínimo de dados, ele pode ser adicionado diretamente à simulação, sem outra ação.

Os **arquivos** **JSON** são exportados pelo utilitário Criador de Compostos (*Compound Creator*) ou pela ferramenta Visualizador de Propriedades de Componentes Puros (*Pure Compound Property Viewer*).

##### Base

###### Pacotes de propriedades

O pacote de propriedades consiste em um conjunto de métodos e modelos para o cálculo das propriedades físicas e químicas das correntes de matéria da simulação. Ele é composto por um modelo termodinâmico - uma equação de estado ou um modelo híbrido - e por métodos de cálculo de propriedades, como a tensão superficial da fase líquida. A Figura [4](#fig:figura-PP) mostra a interface de configuração do pacote de propriedades.

O DWSIM permite adicionar vários pacotes de propriedades a uma única simulação. Os pacotes de propriedades podem ser associados individualmente a qualquer operação unitária e a qualquer corrente de matéria. Cada pacote de propriedades tem as suas próprias configurações, mesmo que dois ou mais pacotes sejam do mesmo tipo.



<a id="fig:figura-PP"></a>
![<span id="fig:figura-PP" data-label="fig:figura-PP"></span>Interface de configuração do pacote de propriedades.](images/screens100/16.png)

*Figura 4: <span id="fig:figura-PP" data-label="fig:figura-PP"></span>Interface de configuração do pacote de propriedades.*



Se o pacote de propriedades selecionado tiver alguma propriedade editável, o botão "Configurar" (*Configure*) fica habilitado, e o usuário pode clicar nele para abrir a janela de configuração do pacote de propriedades.



<a id="fig:figura-PP3"></a>
![<span id="fig:figura-PP3" data-label="fig:figura-PP3"></span>Janela de configuração do pacote de propriedades (1).](images/screens64/ppconfig_new1.png)

*Figura 5: <span id="fig:figura-PP3" data-label="fig:figura-PP3"></span>Janela de configuração do pacote de propriedades (1).*



###### Opções de configuração do pacote de propriedades

Alguns pacotes de propriedades têm opções de configuração extras para que o usuário tenha um controle mais profundo dos cálculos termodinâmicos. São elas:

- *Usar a Translação de Volume de Peneloux (Use Peneloux Volume Translation correction*) (somente EOS PR/SRK)

Esta opção está disponível para os pacotes de propriedades PR e SRK. Ela permite corrigir as densidades calculadas pela EOS com a inclusão de um fator de correção chamado *coeficiente de translação de volume*. Esta opção só terá efeito se a EOS estiver selecionada como método de cálculo da Densidade do Líquido (*Liquid Density*).

- *Ignorar o Limite Máximo de Salinidade (Ignore maximum salinity limit*) (somente para o pacote de propriedades Água do Mar IAPWS-08 (*IAPWS-08 Seawater*))

Ignora o valor máximo de salinidade suportado (0.12 kg/kg) nos cálculos e não exibe nenhum aviso. Use 0 para desabilitar e 1 para habilitar esta opção. Se ela estiver habilitada, a salinidade calculada será enviada diretamente às rotinas de cálculo de propriedades sem nenhuma outra verificação. Se ela estiver desabilitada, o valor máximo de 0.12 será usado quando a salinidade calculada for maior, e uma mensagem de aviso será exibida na janela de log do fluxograma.

- *Calculate Bubble and Dew points at stream conditions (calcular os pontos de bolha e de orvalho nas condições das correntes)*

Marque esta caixa se você quiser que o DWSIM calcule os pontos de bolha e de orvalho nas condições especificadas em cada corrente de matéria. Os valores calculados só serão exibidos se a corrente estiver em equilíbrio líquido-vapor. Esses cálculos não são exatamente rápidos, por isso use esta opção com cautela e somente se for necessário.

###### Configurações do cálculo de flash (equilíbrio) do pacote de propriedades



<a id="fig:figura-PP3-1"></a>
![<span id="fig:figura-PP3-1" data-label="fig:figura-PP3-1"></span>Configurações do Cálculo de Equilíbrio do pacote de propriedades (<em>Property Package Equilibrium Calculation Settings</em>).](images/screens84/3.png)

*Figura 6: <span id="fig:figura-PP3-1" data-label="fig:figura-PP3-1"></span>Configurações do Cálculo de Equilíbrio do pacote de propriedades (<em>Property Package Equilibrium Calculation Settings</em>).*



- ***Tipo de Cálculo de Equilíbrio de Fases (Phase Equilibria Calculation Type*)**

O tipo de cálculo padrão considera uma fase vapor e duas fases líquidas. Marque a caixa "Tratar Sólidos" (*Handle Solids*) para incluir a fase sólida no modo de cálculo de equilíbrio Padrão (*Default*).

Altere esta configuração para outro valor se a configuração padrão causar erros de convergência na simulação.

- ***Método Numérico (Numerical Method*)**

Você pode escolher entre três abordagens diferentes para calcular o equilíbrio de fases: Nested Loops (padrão), Inside-Out e Gibbs Minimization. Se houver um otimizador externo disponível, você pode selecioná-lo na lista suspensa Solver Externo (*External Solver*) para usá-lo no modo Gibbs Minimization.

- ***Procedimento à Prova de Falhas (Fail-Safe Procedure*)**

Selecione um modo de cálculo à prova de falhas para quando o cálculo principal de equilíbrio de fases falhar. Você pode selecionar uma das seguintes opções:

1.  Rigorous VLE: faz um cálculo de equilíbrio líquido-vapor (VLE) com o pacote de propriedades selecionado no momento.

2.  Ideal VLE: faz um cálculo de equilíbrio líquido-vapor (VLE) com o pacote de propriedades Lei de Raoult (*Raoult’s Law*).

3.  Do Not Calculate Equilibrium: não faz nenhum cálculo de equilíbrio.

4.  Throw error/exception: este era o comportamento padrão nas versões mais antigas do DWSIM.

- ***Force Pressure-Enthalpy (PH) Flash calculations (forçar cálculos de flash pressão-entalpia)***

Se esta opção estiver habilitada, todas as solicitações de flash pressão-temperatura feitas pelas operações unitárias serão substituídas por flashes pressão-entalpia.

- ***Validar os Resultados do Cálculo de Equilíbrio (Validate Equilibrium Flash Calculation Results*)**

Se esta opção estiver habilitada, o DWSIM verificará a energia de Gibbs da mistura antes e depois do cálculo de flash de equilíbrio. Se a energia de Gibbs *aumentar* após o cálculo (ela deve sempre *diminuir* quando há separação de fases), uma mensagem de erro será exibida e o cálculo do fluxograma será interrompido.

- ***Apply a Phase Identification Algorithm after Equilibrium Calculations (aplicar um algoritmo de identificação de fases após os cálculos de equilíbrio)***

Marque esta opção para aplicar um algoritmo de identificação a cada fase depois que o cálculo de equilíbrio terminar. Isso pode ser útil para componentes supercríticos que se comportam como líquidos a altas pressões e temperaturas, ou para misturas especiais que apresentam comportamento de equilíbrio líquido-líquido a baixas temperaturas e que os algoritmos de flash identificam incorretamente como equilíbrio líquido-vapor.

Visite o wiki do DWSIM para mais informações sobre o algoritmo de identificação de fases.

###### Sólidos forçados

Use a opção Sólidos Forçados (*Forced Solids*) para definir os componentes que estarão sempre na fase sólida.

###### Substituições de propriedades

Desde a versão 5.1 do DWSIM, você pode substituir as propriedades de fase calculadas por meio de scripts Python. Isso pode ser útil se a propriedade calculada estiver longe do valor esperado, ou se você precisar incluir regras de mistura avançadas no cálculo das propriedades das fases misturadas.

Para mais informações, acesse a página [Overriding Calculated Properties](https://dwsim.inforside.com.br/wiki/index.php?title=Overriding_Calculated_Properties) no Wiki.

###### Guia de seleção do pacote de propriedades

A maioria dos modelos termodinâmicos tem parâmetros de interação binária que são ajustados para reproduzir dados experimentais. Sempre verifique se o modelo termodinâmico selecionado tem parâmetros de interação para os componentes da simulação, quando eles forem necessários. Para ver a lista de parâmetros de interação, abra a janela de configuração do pacote de propriedades e vá até a aba Parâmetros de Interação (*Interaction Parameters*).

Sempre que possível, deve-se usar dados experimentais para verificar as propriedades previstas, ou usar esses dados para ajustar modelos termodinâmicos adequados. O DWSIM tem uma ferramenta para fazer a regressão de dados experimentais e calcular parâmetros de interação binária para vários modelos termodinâmicos.

###### Gases apolares a baixas pressões (\< 10 atm) {#gases-apolares-a-baixas-pressões-10-atm}

Use o pacote de propriedades Lei de Raoult. Ele considera que as duas fases (gás e líquido) são ideais.

###### Gases apolares a altas pressões (\> 10 atm) {#gases-apolares-a-altas-pressões-10-atm}

Use um dos modelos de equação de estado, como Peng-Robinson, Soave-Redlich-Kwong e PRSV2.

###### Gases polares a altas pressões (\> 10 atm) {#gases-polares-a-altas-pressões-10-atm}

Use o pacote de propriedades PRSV2. Verifique se ele tem os parâmetros necessários para o seu sistema, porque o DWSIM não tem muitos parâmetros para esse modelo. Se ele não tiver, recorra a um modelo de EOS como PR ou SRK.

###### Sistemas com alto teor de hidrogênio

Você pode usar o modelo Chao-Seader, Grayson-Streed ou Lee-Kesler-Plöcker. O modelo LKP é muito lento, mas pode ser mais confiável dependendo do sistema. O modelo LKP é muito sensível aos valores dos parâmetros de interação usados. O LKP atribui ao hidrogênio as constantes críticas efetivas de Gunn, Chueh e Prausnitz, com as quais os parâmetros de interação do hidrogênio da sua tabela foram ajustados, e estima o parâmetro de um par que não está na tabela quando um componente é um hidrocarboneto ou uma fração de petróleo e o outro é hidrogênio, um hidrocarboneto mais leve, nitrogênio, monóxido de carbono, dióxido de carbono ou sulfeto de hidrogênio. Os hidrocarbonetos cujas temperaturas críticas estão dentro de um fator de 1.3, e todos os outros pares, recebem o valor 1. O editor de parâmetros mostra as estimativas; os valores da tabela e os valores informados pelo usuário são mantidos.

###### Sistemas de separação de ar / refrigeração {#sistemas-de-separação-de-ar-refrigeração}

Use o pacote de propriedades CoolProp.

###### Simulações de vapor/água

Use o pacote de propriedades Tabelas de Vapor (*Steam Tables*).

###### Produtos químicos polares

Use um dos modelos de coeficiente de atividade, como NRTL ou UNIQUAC. Se não houver parâmetros de interação disponíveis para o seu sistema, você pode recorrer a um dos modelos do tipo UNIFAC. Recomenda-se o UNIFAC Modificado (NIST) (*Modified UNIFAC (NIST)*).

###### Sistemas sal/água

Use o pacote de propriedades Água do Mar (*Seawater*).

##### Sistemas de unidades

Há três sistemas de unidades básicos no DWSIM: ***Sistema SI*** (*SI System*) (selecionado por padrão), ***Sistema CGS*** (*CGS System*) e ***English (Imperial) System***. O sistema de unidades da simulação pode ser visto e modificado na seção "Units System" da aba "Opções" (*Options*) da janela de configuração da simulação (Figura [7](#fig:figura-SU)).



<a id="fig:figura-SU"></a>
![<span id="fig:figura-SU" data-label="fig:figura-SU"></span>Interface de configuração do Sistema de Unidades (<em>System of Units</em>).](images/screens84/7.png)

*Figura 7: <span id="fig:figura-SU" data-label="fig:figura-SU"></span>Interface de configuração do Sistema de Unidades (<em>System of Units</em>).*



Essa interface tem botões para criar sistemas de unidades personalizados e para salvá-los e carregá-los. Vale lembrar que os sistemas de unidades também podem ser modificados a qualquer momento durante a simulação - as alterações são aplicadas imediatamente.

##### Comportamento

###### Opções de comportamento dos objetos do fluxograma

- ***Pular os cálculos de equilíbrio em correntes de matéria bem definidas (Skip Equilibrium Calculation in Well-Defined Streams*)**

Indica ao solver do fluxograma que evite trabalho desnecessário e pule os cálculos de equilíbrio nas correntes de matéria conectadas a portas específicas, como as saídas de vasos separadores e de colunas de destilação.

- ***Force Material Stream Phase (forçar a fase das correntes de matéria)***

Você pode substituir a fase de equilíbrio de **todas** as correntes de matéria do fluxograma definindo esta propriedade com o valor desejado (*Vapor*, *Líquido* (*Liquid*) ou *Sólido* (*Solid*). O valor padrão é *Não Forçar* (*Do Not Force*).

Quando esta propriedade é definida com o nome de uma das fases (*Vapor*, *Líquido* ou *Sólido*), o cálculo de equilíbrio de todas as correntes de matéria é ignorado, e todos os componentes são colocados na fase selecionada com a mesma composição da mistura.

- ***Forçar o cálculo do objeto mesmo quando os parâmetros de entrada não mudam (Force object calculation even when input parameters don’t change*)**

Este é o principal recurso do Smart Object Solver, adicionado na v8.4. Você pode desativá-lo desmarcando a caixa correspondente.

- ***Modo de Cálculo dos Blocos de Especificação (Specification Blocks calculation mode*)**

Você pode definir como e quando os blocos de especificação são calculados no fluxograma.

###### Formatação numérica

- ***Esquema de Formatação de Valores Numéricos (Numerical Values Formatting Scheme):*** selecione a formatação dos números em geral.

- ***Esquema de Formatação da Composição de Correntes (Stream Composition Formatting Scheme):*** selecione a formatação das composições das correntes.

###### Geral

- ***Habilitar Desfazer/Refazer (Enable Undo/Redo):*** permite que o fluxograma retorne rapidamente a um estado anterior.

- ***Incluir as mensagens do fluxograma ao salvar o arquivo (Include flowsheet messages when saving file):*** para fins de depuração, as mensagens de log são adicionadas ao arquivo do fluxograma por padrão.



<a id="fig:figura-NF-2"></a>
![<span id="fig:figura-NF-2" data-label="fig:figura-NF-2"></span>Interface das configurações de comportamento.](images/screens86/behavior_86.png)

*Figura 8: <span id="fig:figura-NF-2" data-label="fig:figura-NF-2"></span>Interface das configurações de comportamento.*



##### Informação

Na caixa de grupo "Descrição" (*Description*), é possível editar algumas informações sobre a simulação ativa (título, autor e descrição). Você também pode definir uma senha para impedir que qualquer pessoa abra a simulação, mas esse recurso só funciona com o formato de arquivo de simulação XML compactado (\*.dwxmz).



<a id="fig:figura-NF"></a>
![<span id="fig:figura-NF" data-label="fig:figura-NF"></span>Interface das configurações de informação.](images/screens100/04.png)

*Figura 9: <span id="fig:figura-NF" data-label="fig:figura-NF"></span>Interface das configurações de informação.*



##### Tabelas de propriedades

Na seção "Property Tables", você pode definir quais propriedades serão exibidas para cada tipo de objeto quando você passar o mouse sobre os objetos do fluxograma. A lista de propriedades é salva separadamente para cada simulação.



<a id="fig:figura-NF-1"></a>
![<span id="fig:figura-NF-1" data-label="fig:figura-NF-1"></span>Interface das configurações das tabelas de propriedades.](images/screens84/8.png)

*Figura 10: <span id="fig:figura-NF-1" data-label="fig:figura-NF-1"></span>Interface das configurações das tabelas de propriedades.*





<a id="fig:figura-NF-1-1"></a>
![<span id="fig:figura-NF-1-1" data-label="fig:figura-NF-1-1"></span>As propriedades selecionadas na imagem anterior são exibidas no fluxograma para as correntes de matéria.](images/screens84/9.png)

*Figura 11: <span id="fig:figura-NF-1-1" data-label="fig:figura-NF-1-1"></span>As propriedades selecionadas na imagem anterior são exibidas no fluxograma para as correntes de matéria.*



#### Modelagem de processos (construção de fluxogramas)

Depois de configurar a simulação, o usuário é levado à janela principal da simulação (Figura [12](#fig:figura-JanelaSImulacao)). Nessa janela, podemos destacar as seguintes áreas:



<a id="fig:figura-JanelaSImulacao"></a>
![<span id="fig:figura-JanelaSImulacao" data-label="fig:figura-JanelaSImulacao"></span>Janela de simulação do DWSIM.](images/screens88/Captura de tela 2024-07-09 141013.png)

*Figura 12: <span id="fig:figura-JanelaSImulacao" data-label="fig:figura-JanelaSImulacao"></span>Janela de simulação do DWSIM.*



- ***Barra de menus***: manipulação de arquivos, organização das janelas, ajuda, configurações da simulação, controles do solver, botões de desfazer/refazer.

- Janela ***Paleta de Objetos do Fluxograma*** (*Flowsheet Objects Palette*): mostra os objetos que podem ser adicionados arrastando-os para o PFD;

- Janela ***Lista de Objetos do Fluxograma*** (*Flowsheet Objects List*): contém uma lista pesquisável dos objetos do fluxograma, com atalhos para editar, renomear e excluir itens;

- Janela ***Correntes de Matéria*** (*Material Streams*): lista as correntes de matéria do fluxograma e as suas propriedades calculadas;

- Janela ***Fluxograma*** (*Flowsheet*): área de construção e edição do fluxograma do processo;

- Janela ***Informação*** (*Information*): informações gerais sobre a simulação ativa;

- Janela ***Planilha*** (*Spreadsheet*): mostra a planilha, um utilitário para fazer operações matemáticas com dados fornecidos pelos objetos da simulação atual;

- Janela ***Gráficos*** (*Charts*): usada para criar e visualizar gráficos a partir dos objetos do fluxograma ou de dados da planilha;

- Janela ***Gerenciador de Scripts*** (*Script Manager*): exibe o gerenciador de scripts, que pode ser usado para escrever scripts Python que automatizam certas tarefas da simulação.

Quando o DWSIM é executado no Windows, as janelas da simulação podem ser reposicionadas livremente, e as informações da disposição são salvas junto com os demais dados da simulação. Para reposicionar uma janela, o usuário deve clicar com o botão esquerdo do mouse na barra superior da janela e arrastá-la até o lugar desejado. Uma prévia de como a janela ficará é exibida em azul (Figura [13](#fig:figura-posicaojanelas)).



<a id="fig:figura-posicaojanelas"></a>
![<span id="fig:figura-posicaojanelas" data-label="fig:figura-posicaojanelas"></span>Reposicionamento de janelas.](images/screens40/000036.png)

*Figura 13: <span id="fig:figura-posicaojanelas" data-label="fig:figura-posicaojanelas"></span>Reposicionamento de janelas.*



##### Inserção de objetos no fluxograma

Para adicionar um objeto ao fluxograma, você pode:

- Usar o item de menu **Inserir \> Objeto do Fluxograma** (*Insert \> Flowsheet Object*) (atalho de teclado: Ctrl+A):




![Inserção de um objeto no fluxograma.](images/screens40/000021.png)

*Inserção de um objeto no fluxograma.*



- Arrastar um item da janela **Paleta de Objetos** (*Object Palette*), localizada na parte inferior do painel do fluxograma:




![Inserção de um objeto no fluxograma arrastando-o da janela Paleta de Objetos (<em>Object Palette</em>).](images/screens88/Captura de tela 2024-07-09 141219.png)

*Inserção de um objeto no fluxograma arrastando-o da janela Paleta de Objetos (<em>Object Palette</em>).*



Os elementos de uma simulação (objetos) que podem ser adicionados ao fluxograma são:

- ***Corrente de Matéria*** (*Material Stream*): usada para representar a matéria que entra e sai dos limites da simulação e passa pelas operações unitárias. O usuário deve definir as suas condições e a sua composição para que o DWSIM calcule as suas propriedades;

- ***Corrente de Energia*** (*Energy Stream*): usada para representar a energia que entra e sai dos limites da simulação e passa pelas operações unitárias;

- ***Misturador*** (*Mixer*): usado para misturar até três correntes de matéria em uma só, fazendo todos os balanços de massa e energia;

- ***Misturador de Energia (Energy Mixer):*** mistura até três correntes de energia em uma só;

- ***Divisor*** (*Splitter*): operação unitária de balanço de massa - divide uma corrente de matéria em duas ou três outras correntes;

- ***Válvula*** (*Valve*): funciona como uma queda de pressão fixa para o processo, e as propriedades da corrente de matéria de saída são calculadas a partir do princípio de que a expansão é um processo isentálpico;

- ***Tubo*** (*Pipe*): simula um processo de escoamento de fluido (monofásico ou bifásico). A implementação de tubulação no DWSIM oferece ao usuário várias opções de configuração, incluindo a troca de calor com o ambiente ou até com o solo, no caso de tubulações enterradas. Há duas correlações disponíveis para o cálculo da perda de carga: Beggs & Brill e Lockhart & Martinelli. As duas se reduzem à equação de Darcy no caso de escoamento monofásico;

- ***Bomba*** (*Pump*): usada para fornecer energia a uma corrente líquida na forma de pressão. O processo é isentálpico, e as não idealidades são consideradas de acordo com a eficiência da bomba, que é definida pelo usuário;

- ***Tanque*** (*Tank*): na versão atual do DWSIM, o tanque funciona como uma queda de pressão fixa para o processo;

- ***Vaso Separador*** (*Separator Vessel*): usado para separar as fases vapor e líquida de uma corrente em duas outras correntes distintas;

- ***Compressor***: usado para fornecer energia a uma corrente de vapor na forma de pressão. O processo ideal é isentrópico (entropia constante), e as não idealidades são consideradas de acordo com a eficiência do compressor, que é definida pelo usuário;

- ***Expansor*** (*Expander*): o expansor é usado para extrair energia de uma corrente de vapor de alta pressão. O processo ideal é isentrópico (entropia constante), e as não idealidades são consideradas de acordo com a eficiência do expansor, que é definida pelo usuário;

- ***Aquecedor*** (*Heater*): simula um processo de aquecimento de uma corrente;

- ***Resfriador*** (*Cooler*): simula um processo de resfriamento de uma corrente;

- ***Reator de Conversão*** (*Conversion Reactor*): simula um reator onde ocorrem reações de conversão;

- ***Reator de Equilíbrio*** (*Equilibrium Reactor*): simula um reator onde ocorrem reações de equilíbrio;

- ***PFR***: simula um reator tubular de escoamento pistonado (PFR);

- ***CSTR***: simula um reator contínuo de tanque agitado (CSTR);

- ***Coluna Shortcut*** (*Shortcut Column*): simula uma coluna de destilação simples com resultados aproximados, usando cálculos shortcut;

- ***Coluna de Destilação*** (*Distillation Column*): simula uma coluna de destilação usando modelos termodinâmicos rigorosos;

- ***Coluna de Absorção*** (*Absorption Column*): simula uma coluna de absorção usando modelos termodinâmicos rigorosos;

- ***Absorvedor com Refluxo*** (*Refluxed Absorber*): simula uma coluna absorvedora com refluxo usando modelos termodinâmicos rigorosos;

- ***Placa de Orifício (Orifice Plate):*** modelo para simular uma placa de orifício, usada para medição de vazão;

- ***Separador de Componentes (Component Separator):*** modelo para simular um processo genérico de separação de componentes;

- ***Operação Unitária Personalizada (Custom Unit Operation):*** um modelo definido pelo usuário com base em scripts Python;

- ***Operação Unitária CAPE-OPEN (CAPE-OPEN Unit Operation):*** soquete externo de operação unitária CAPE-OPEN para adicionar operações unitárias CO ao DWSIM;

- ***Operação Unitária de Planilha (Spreadsheet Unit Operation):*** operação unitária cujo modelo é definido e calculado em arquivos de planilha (XLS/XLSX/ODS);

- ***Separador de Sólidos (Solids Separator):*** modelo para simular um processo genérico de separação de componentes sólidos;

- ***Filtro Contínuo de Torta (Continuous Cake Filter):*** modelo de filtro contínuo de torta para separação de sólidos;

- ***Resfriador a Ar 2 (Air Cooler 2):*** operação unitária usada para resfriar uma corrente de matéria com ar;

- ***Eletrolisador de Água (Water Electrolyzer):*** modelo de eletrólise para a produção de H2 a partir de água;

- ***Célula a Combustível PEM (PEM Fuel Cell):*** modelo de célula a combustível de membrana de troca de prótons para a geração de energia a partir de H2 e O2;

- ***Turbina Hidrelétrica (Hydroelectric Turbine):*** gera energia a partir de uma corrente de água;

- ***Turbina Eólica (Wind Turbine):*** gera energia a partir do vento;

- ***Painel Solar (Solar Panel):*** gera energia a partir da energia solar;

- ***Reator de Gibbs (Reaktoro) (Gibbs Reactor (Reaktoro)):*** reator químico de uso geral baseado no Reaktoro.

Além disso, as seguintes operações lógicas estão disponíveis no DWSIM:

- ***Controller:*** usado para fazer com que uma variável seja igual a um valor definido pelo usuário, alterando o valor de outra variável (independente);

- ***Especificação*** (*Specification*): usada para fazer com que uma variável seja igual a um valor que é função de outra variável, de outra corrente;

- ***Reciclo*** (*Recycle*): usado para misturar material de jusante com material de montante em um fluxograma,

- ***Reciclo de Energia*** (*Energy Recycle*): usado para misturar energia de jusante com energia de montante em um fluxograma.

- ***Caixa de Entrada (Input Box):*** usada para alterar rapidamente uma propriedade de um objeto;

- ***Interruptor (Switch):*** usado para alternar o valor de uma propriedade de um objeto entre dois valores;

A Figura [14](#fig:figura-matno-fluxog) mostra uma corrente de matéria adicionada ao fluxograma por um dos métodos descritos acima. Pode-se observar que a corrente está selecionada e que o seu editor de propriedades é exibido como um painel na parte esquerda da janela principal.



<a id="fig:figura-matno-fluxog"></a>
![<span id="fig:figura-matno-fluxog" data-label="fig:figura-matno-fluxog"></span>Uma corrente de matéria no fluxograma.](images/screens58/cui_msonfs.png)

*Figura 14: <span id="fig:figura-matno-fluxog" data-label="fig:figura-matno-fluxog"></span>Uma corrente de matéria no fluxograma.*



###### *Conexão de objetos* {#conexão-de-objetos-.unnumbered}

As correntes de matéria representam a massa que escoa entre as operações unitárias. Há duas formas diferentes de conectar uma corrente de matéria a uma operação unitária (ou *vice-versa*):

- Pelo menu de contexto, que é aberto com um clique do botão direito do mouse sobre o objeto (Figura [15](#fig:figura-contextmenu));



<a id="fig:figura-contextmenu"></a>
![<span id="fig:figura-contextmenu" data-label="fig:figura-contextmenu"></span>Menu de contexto do objeto selecionado.](images/screens58/cui_connect.png)

*Figura 15: <span id="fig:figura-contextmenu" data-label="fig:figura-contextmenu"></span>Menu de contexto do objeto selecionado.*



- Pela janela do editor de propriedades - seção Conexões (*Connections*).



<a id="fig:figura-contextmenu2"></a>
![<span id="fig:figura-contextmenu2" data-label="fig:figura-contextmenu2"></span>Menu de seleção de conexões.](images/screens40/000039.png)

*Figura 16: <span id="fig:figura-contextmenu2" data-label="fig:figura-contextmenu2"></span>Menu de seleção de conexões.*



- Pelos botões "Criar e Conectar" (*Create and Connect*) dos editores dos objetos. Quando você clica nesses botões, o DWSIM cria automaticamente correntes e as conecta às portas associadas do objeto selecionado.



<a id="fig:figura-contextmenu2-1"></a>
![<span id="fig:figura-contextmenu2-1" data-label="fig:figura-contextmenu2-1"></span>Ferramenta Criar e Conectar (<em>Create and Connect</em>).](images/screens40/000040.png)

*Figura 17: <span id="fig:figura-contextmenu2-1" data-label="fig:figura-contextmenu2-1"></span>Ferramenta Criar e Conectar (<em>Create and Connect</em>).*



Um sistema com expansor e as suas conexões é mostrado na Figura [18](#fig:figura-conexaorapida3).



<a id="fig:figura-conexaorapida3"></a>
![<span id="fig:figura-conexaorapida3" data-label="fig:figura-conexaorapida3"></span>Expansor com todas as conexões configuradas corretamente.](images/screens58/cui_xpcon.png)

*Figura 18: <span id="fig:figura-conexaorapida3" data-label="fig:figura-conexaorapida3"></span>Expansor com todas as conexões configuradas corretamente.*



###### *Desconexão de objetos* {#desconexão-de-objetos-.unnumbered}

As ferramentas para desconectar objetos uns dos outros estão nos mesmos lugares que as ferramentas de conexão.

###### *Remoção de objetos do fluxograma* {#remoção-de-objetos-do-fluxograma-.unnumbered}

O objeto selecionado pode ser removido do fluxograma quando você pressiona a tecla DEL do teclado ou usa o item "Excluir" (*Delete*) do menu de contexto (Figura [15](#fig:figura-contextmenu)).

###### Conectar automaticamente os objetos adicionados

Este é um recurso novo do DWSIM v7.4.0. Ele permite conexões automáticas entre os objetos adicionados e os objetos próximos.

Há três opções diferentes para esta configuração:

- **Não** (*No*): nenhuma conexão automática é feita quando você adiciona um objeto ao fluxograma.

- **Sim** (*Yes*): quando você adiciona uma nova operação unitária, correntes são adicionadas automaticamente ao fluxograma e conectadas às suas portas.

- **Inteligente** (*Smart*): quando você adiciona uma nova operação unitária, as correntes próximas são conectadas a ela, e novas correntes são criadas para conectar as portas restantes.

##### Gerenciamento dos dados de processo

###### Entrada dos dados de processo {#entrada-dos-dados-de-processo-.unnumbered}

Os dados de processo dos objetos (temperatura, pressão, vazão, composição e/ou outros parâmetros) podem ser informados na janela do editor de propriedades (Figura [19](#fig:figura-visual1)). As propriedades que não podem ser editadas (somente leitura) aparecem em cinza.



<a id="fig:figura-visual1"></a>
![<span id="fig:figura-visual1" data-label="fig:figura-visual1"></span>Visualização das propriedades de um objeto na janela do editor.](images/screens58/cui_edit1.png)

*Figura 19: <span id="fig:figura-visual1" data-label="fig:figura-visual1"></span>Visualização das propriedades de um objeto na janela do editor.*



A maioria das propriedades pode ser editada diretamente quando você digita um valor na caixa de texto e pressiona ENTER. O DWSIM então confirma o novo valor da propriedade e aciona o solver do fluxograma.



<a id="fig:figura-editando1"></a>
![<span id="fig:figura-editando1" data-label="fig:figura-editando1"></span>Edição direta de uma propriedade.](images/screens40/000042.png)

*Figura 20: <span id="fig:figura-editando1" data-label="fig:figura-editando1"></span>Edição direta de uma propriedade.*



Você também pode usar o conversor de unidades em linha para converter o valor de uma propriedade das unidades desejadas para as unidades selecionadas no momento. Digite o valor da propriedade na caixa de texto e selecione, na caixa de combinação à direita, a unidade de origem da conversão. O DWSIM então converte o valor das unidades selecionadas na caixa de combinação para as unidades do sistema de unidades da simulação.



<a id="fig:figura-editando2"></a>
![<span id="fig:figura-editando2" data-label="fig:figura-editando2"></span>Conversão de 50 C para as unidades de temperatura atuais (K).](images/screens40/000017.png)

*Figura 21: <span id="fig:figura-editando2" data-label="fig:figura-editando2"></span>Conversão de 50 C para as unidades de temperatura atuais (K).*





<a id="fig:figura-editando3"></a>
![<span id="fig:figura-editando3" data-label="fig:figura-editando3"></span>Valor de temperatura convertido (323.15 K).](images/screens40/000018.png)

*Figura 22: <span id="fig:figura-editando3" data-label="fig:figura-editando3"></span>Valor de temperatura convertido (323.15 K).*



Se todas as propriedades do objeto foram definidas corretamente, o DWSIM calculará o objeto, e a sua representação no fluxograma terá uma borda azul em vez de vermelha, o que indica que o objeto foi calculado com sucesso (Figura [23](#fig:figura-objcalc)).



<a id="fig:figura-objcalc"></a>
![<span id="fig:figura-objcalc" data-label="fig:figura-objcalc"></span>Objetos calculados.](images/screens58/cui_calcobj.png)

*Figura 23: <span id="fig:figura-objcalc" data-label="fig:figura-objcalc"></span>Objetos calculados.*



##### Recortar/copiar/colar objetos

O DWSIM também permite recortar, copiar e colar objetos do fluxograma dentro de um fluxograma ou entre fluxogramas diferentes. Quando você copia objetos entre fluxogramas, o DWSIM também pode copiar componentes e pacotes de propriedades de um fluxograma para o outro. O comportamento de recortar/copiar/colar é uma configuração do aplicativo e pode ser definido no menu Configurações Gerais (*General Settings*) (Seção [Outros](09-configuracoes-gerais.md#subsec:Other)).

##### Simulação

O DWSIM é um simulador de processos sequencial modular, ou seja, todos os cálculos são feitos módulo a módulo, de acordo com as conexões entre os objetos. O calculador verifica se um objeto tem todas as suas propriedades definidas e, em caso afirmativo, passa os dados para o objeto a jusante e o calcula, repetindo o processo em um laço até chegar a um objeto que não tem nenhuma das suas conexões de jusante ligada a algum objeto. Dessa forma, todo o fluxograma pode ser calculado quantas vezes forem necessárias sem que seja preciso "dizer" ao DWSIM qual objeto deve ser calculado. Na verdade, isso é feito indiretamente se o usuário definir todas as propriedades e fizer todas as conexões entre os objetos corretamente.

**O cálculo do DWSIM começa quando o usuário edita uma propriedade que define um objeto.** Por exemplo, quando você edita a vazão mássica de uma corrente cuja temperatura, pressão e composição já estão bem definidas, o calculador do DWSIM é ativado.

É possível controlar o calculador do DWSIM pela sua barra de botões (Figura [24](#fig:figura-calculador)). Quando você clica no botão <span class="image placeholder" original-image-src="screens58/cui_enablesolver.png" original-image-title="">image</span>, o calculador é ativado ou desativado. O botão <span class="image placeholder" original-image-src="screens58/cui_solvebtn.png" original-image-title="">image</span> faz um recálculo completo do fluxograma. O calculador do DWSIM vem habilitado por padrão - se ele estiver desabilitado, a modificação de uma propriedade é aceita, mas **não** recalcula o objeto nem os objetos que estão a jusante no fluxograma. O botão <span class="image placeholder" original-image-src="screens58/cui_abortsolver.png" original-image-title="">image</span> interrompe qualquer cálculo em andamento.



<a id="fig:figura-calculador"></a>
![<span id="fig:figura-calculador" data-label="fig:figura-calculador"></span>Barra de controle do calculador do DWSIM.](images/screens58/cui_solverpanel.png)

*Figura 24: <span id="fig:figura-calculador" data-label="fig:figura-calculador"></span>Barra de controle do calculador do DWSIM.*



À medida que o calculador do DWSIM faz o seu trabalho, mensagens são adicionadas à janela "Informação" (*Information*). Essas mensagens informam ao usuário, entre outras coisas, se o objeto foi calculado com sucesso ou se houve um erro no seu cálculo (Figura [25](#fig:figura-mensagem)).



<a id="fig:figura-mensagem"></a>
![<span id="fig:figura-mensagem" data-label="fig:figura-mensagem"></span>Uma mensagem do calculador do DWSIM.](images/screens84/10.png)

*Figura 25: <span id="fig:figura-mensagem" data-label="fig:figura-mensagem"></span>Uma mensagem do calculador do DWSIM.*



##### Resultados

Os resultados de uma simulação vão para um relatório que você monta na janela Relatório (*Report*), que o menu Resultados (*Results*) abre nas duas interfaces (Figura [26](#fig:figura-relat)). Um relatório é uma lista de seções, e cada seção escreve uma parte do documento:

- **Diagrama de Fluxo de Processo (*Process Flow Diagram*):** a imagem de todo o fluxograma, ajustada à página. Quando um fluxograma largo cabe melhor na página se for girado, o relatório o gira 90 graus para a esquerda.

- **Base da Simulação (*Simulation Basis*):** a identificação da simulação, os seus componentes, pacotes de propriedades e reações.

- **Tabela de Correntes (*Stream Table*):** as correntes de matéria em colunas e as suas propriedades em linhas, seguidas das correntes de energia.

- **Resumo dos Equipamentos (*Equipment Summary*):** os resultados de cada operação unitária.

- **Balanço de Massa e Energia (*Mass and Energy Balance*):** as alimentações, os produtos e a diferença entre eles, para o fluxograma e para cada operação unitária.

- **Perfis e Curvas (*Profiles and Curves*):** os gráficos dos objetos, como os estágios de uma coluna, o comprimento de uma tubulação ou de um reator de escoamento pistonado e as curvas de uma bomba ou de um compressor.

- **Utilitários (*Utilities*):** os resultados dos utilitários associados aos objetos, como os envelopes de fases.

- **Análise de Sensibilidade e Otimização (*Sensitivity Analysis and Optimization*):** os resultados da última execução de cada estudo, em tabelas e gráficos. O arquivo da simulação guarda esses resultados, por isso o relatório os mostra depois que você reabre o arquivo.

- **Simulação Dinâmica (*Dynamic Simulation*):** as variáveis monitoradas ao longo da execução e os eventos dos cronogramas.

- **Diagnósticos (*Diagnostics*):** o que a Verificação do Fluxograma (*Flowsheet Check*) encontra no fluxograma.

Uma seção aparece na lista quando o fluxograma tem o que ela relata, por isso um fluxograma sem estudo de sensibilidade não oferece a seção Análise de Sensibilidade. Na edição Patreon, os estudos de HAZOP, LOPA e Gestão de Mudanças (*Management of Change*) do fluxograma também são seções com uma assinatura Premium, e a sua Análise Tecnoeconômica (*Techno-Economic Analysis*) e a sua Avaliação do Ciclo de Vida (*Life Cycle Assessment*) são seções com uma assinatura Premium+.

Para cada seção, você escolhe o título, a orientação da página, se ela começa em uma nova página, os objetos e as propriedades que ela relata e as suas próprias opções. Quando nenhum objeto está marcado, a seção abrange todos eles.

A aba Documento (*Document*) define o título, o tamanho da página, a capa, o sumário, o sistema de unidades e os formatos numéricos do relatório, e também a sua identidade visual: empresa, projeto, número do documento, revisão, autor, logotipo, a cor dos títulos e dos cabeçalhos das tabelas, a fonte do texto e uma nota para o rodapé de todas as páginas. A lista Fonte (*Font*) tem as fontes instaladas no computador, e o relatório usa Calibri quando você a deixa em Padrão (*Default*). O PDF é desenhado com a fonte escolhida, enquanto os arquivos Word, Excel e HTML levam apenas o nome dela, por isso o computador que os abre precisa ter essa fonte. Usar Esta Identidade Visual em Novos Relatórios (*Use This Branding in New Reports*) guarda a empresa, o autor, a cor, a fonte, a nota de rodapé e o logotipo como ponto de partida de todo novo relatório.

O botão Novo (*New*) inicia um relatório a partir de um modelo: Relatório Completo (*Complete Report*), Resumo das Correntes (*Stream Summary*), Balanço de Massa e Energia (*Heat and Material Balance*), Relatório de Equipamentos (*Equipment Report*) ou Diagnóstico de Problemas (*Troubleshooting*). Salvar Modelo (*Save Template*) salva o relatório atual como um modelo seu, e então esse modelo aparece na mesma lista em todas as simulações. Quando um modelo vem de outra simulação, o DWSIM deixa de fora as seções e os objetos que a simulação atual não tem. Uma simulação guarda quantos relatórios você criar, e eles são salvos no arquivo da simulação.

Atualizar Visualização (*Update Preview*) mostra as páginas do relatório (Figura [27](#fig:figura-relat2)), e Exportar (*Export*) grava o relatório como PDF, Word (DOCX), Excel (XLSX), HTML, CSV ou texto simples. O arquivo do Excel tem uma planilha por tabela, com os números gravados como números. Um script gera o mesmo relatório com o método GenerateReport da FluentAPI, e um assistente de IA o gera com as ferramentas de relatório do servidor MCP.



<a id="fig:figura-relat"></a>
![<span id="fig:figura-relat" data-label="fig:figura-relat"></span>A janela Relatório (<em>Report</em>), com as seções do relatório e a visualização de uma página.](images/screens_report/report-window.png)

*Figura 26: <span id="fig:figura-relat" data-label="fig:figura-relat"></span>A janela Relatório (<em>Report</em>), com as seções do relatório e a visualização de uma página.*





<a id="fig:figura-relat2"></a>
![<span id="fig:figura-relat2" data-label="fig:figura-relat2"></span>Uma página do relatório.](images/screens_report/report-page.png)

*Figura 27: <span id="fig:figura-relat2" data-label="fig:figura-relat2"></span>Uma página do relatório.*



#### Estudo de sensibilidade

O utilitário de estudo de sensibilidade faz varreduras paramétricas de até duas variáveis independentes para avaliar o seu efeito sobre uma ou mais variáveis dependentes do fluxograma. Cada variável independente é varrida em uma faixa definida pelo usuário, em pontos igualmente espaçados. Por exemplo, quando a temperatura é varrida de 200 a 400 K em 9 pontos e a pressão de 100 a 1000 kPa em 5 pontos, o resultado é uma grade de 9 x 5 = 45 pontos, e todo o fluxograma é resolvido novamente em cada ponto da grade. O tempo total de cálculo cresce linearmente com o número de pontos da grade, por isso grades grandes devem ser usadas com critério.



<a id="fig:figura-SA1"></a>
![<span id="fig:figura-SA1" data-label="fig:figura-SA1"></span>Utilitário de Análise de Sensibilidade (<em>Sensitivity Analysis Utility</em>) (1).](images/screens30/image0020.png)

*Figura 28: <span id="fig:figura-SA1" data-label="fig:figura-SA1"></span>Utilitário de Análise de Sensibilidade (<em>Sensitivity Analysis Utility</em>) (1).*



O utilitário de análise de sensibilidade é baseado em estudos de caso. Em uma única simulação, é possível definir vários casos, cada um com suas próprias variáveis, faixas e resultados. Esses casos são salvos junto com a simulação e não podem ser exportados para outras. Os resultados são mostrados em uma tabela, de modo que os dados podem ser copiados e colados em outro software especializado em análise de dados ou enviados diretamente para o plugin de regressão de dados.

#### Otimização do fluxograma

O Otimizador Multivariável (*Multivariate Optimizer*) do DWSIM resolve problemas de otimização univariável e multivariável, com ou sem restrições de limites. A função objetivo pode ser uma variável do fluxograma ou uma expressão em função de quantas variáveis forem necessárias.

A interface é muito parecida com a da Análise de Sensibilidade (*Sensitivity Analysis*). É possível definir vários casos, cada um com suas próprias variáveis, faixas e resultados. Esses casos são salvos junto com a simulação atual e não podem ser exportados para outras simulações.



<a id="fig:figura-MO-1"></a>
![<span id="fig:figura-MO-1" data-label="fig:figura-MO-1"></span>Utilitário de Otimização Multivariável (<em>Multivariate Optimization</em>) (1).](images/imagens16/0009.png)

*Figura 29: <span id="fig:figura-MO-1" data-label="fig:figura-MO-1"></span>Utilitário de Otimização Multivariável (<em>Multivariate Optimization</em>) (1).*



O otimizador permite minimizar ou maximizar uma função objetivo, que pode ser uma única variável do fluxograma ou uma expressão definida pelo usuário que envolve várias variáveis do fluxograma. As variáveis independentes podem ter limites (restrições de caixa). A convergência é controlada por um número máximo de iterações e por uma tolerância na variação do valor da função objetivo entre iterações sucessivas. Há uma opção para restaurar o fluxograma ao seu estado original após a otimização, para que os resultados otimizados sejam mostrados apenas na janela do otimizador, sem alterar o fluxograma de forma permanente.

Para definir as variáveis que serão usadas no processo de otimização, adicione uma variável clicando no botão "+". Com a linha da variável adicionada à lista, escolha um objeto, depois a propriedade desejada e o tipo de variável (IND para independente, AUX para auxiliar ou DEP para dependente). Se necessário, defina um limite inferior e/ou superior para as variáveis IND, de acordo com o sistema de unidades atual. O nome da variável é o que será usado na expressão.

O DWSIM só considera limites para as variáveis independentes. Além disso, se a função objetivo for uma variável DEP e você tiver definido várias variáveis DEP, apenas a primeira será usada. As variáveis AUX são usadas por uma expressão quando a função objetivo está configurada para avaliar a expressão. Para remover uma variável, selecione a linha clicando no cabeçalho da linha antes de pressionar o botão "-".



<a id="fig:figura-MO-2"></a>
![<span id="fig:figura-MO-2" data-label="fig:figura-MO-2"></span>Utilitário de Otimização Multivariável (<em>Multivariate Optimization</em>) (2).](images/imagens16/0010.png)

*Figura 30: <span id="fig:figura-MO-2" data-label="fig:figura-MO-2"></span>Utilitário de Otimização Multivariável (<em>Multivariate Optimization</em>) (2).*



Com todas as variáveis definidas e o caso configurado, a otimização pode ser executada clicando no botão correspondente - o botão fica desabilitado. Depois de algum tempo, se a otimização convergir, o botão fica ativo novamente, o que indica que o processo de otimização terminou.



<a id="fig:figura-MO-3"></a>
![<span id="fig:figura-MO-3" data-label="fig:figura-MO-3"></span>Utilitário de Otimização Multivariável (<em>Multivariate Optimization</em>) (3).](images/imagens16/0011.png)

*Figura 31: <span id="fig:figura-MO-3" data-label="fig:figura-MO-3"></span>Utilitário de Otimização Multivariável (<em>Multivariate Optimization</em>) (3).*



#### Resumo dos balanços de massa e energia

Você encontra a **ferramenta Resumo dos Balanços de Massa e Energia** (*Mass and Energy Balance Summary*) no menu Análise (*Flowsheet Analysis*):



<a id="fig:figura-MO-3-1"></a>
![<span id="fig:figura-MO-3-1" data-label="fig:figura-MO-3-1"></span>Localização da ferramenta Resumo dos Balanços de Massa e Energia (<em>Mass and Energy Balance Summary</em>).](images/screens75/mebs1.png)

*Figura 32: <span id="fig:figura-MO-3-1" data-label="fig:figura-MO-3-1"></span>Localização da ferramenta Resumo dos Balanços de Massa e Energia (<em>Mass and Energy Balance Summary</em>).*



Esta ferramenta dá uma visão geral dos equipamentos e do seu consumo/geração de energia, assim como das eficiências definidas ou calculadas, quando aplicável. Há também uma lista de todas as correntes de matéria e dos fluxos de energia associados a elas (no SI, fluxo de energia = entalpia x vazão mássica = kJ/kg x kg/s = kJ/s = kW).

Na parte inferior da janela da ferramenta, você encontra o resíduo do balanço de massa global do fluxograma e o consumo/geração total de energia do fluxograma.



<a id="fig:figura-MO-3-2"></a>
![<span id="fig:figura-MO-3-2" data-label="fig:figura-MO-3-2"></span>Ferramenta Resumo dos Balanços de Massa e Energia (<em>Mass and Energy Balance Summary</em>).](images/screens75/mebs2.png)

*Figura 33: <span id="fig:figura-MO-3-2" data-label="fig:figura-MO-3-2"></span>Ferramenta Resumo dos Balanços de Massa e Energia (<em>Mass and Energy Balance Summary</em>).*



#### Utilitários

O DWSIM inclui alguns utilitários que fornecem ao usuário mais informações sobre o processo simulado.

Os utilitários podem ser adicionados e anexados a objetos do fluxograma (item de menu **Utilitários \> Adicionar Utilitário** (*Utilities \> Add Utility*)). Depois de anexados, eles são salvos junto com os dados da simulação e restaurados quando a simulação é reaberta. Alguns dados dos utilitários anexados ficam disponíveis para exibição nas tabelas de propriedades e para uso em estudos de análise de sensibilidade e de otimização.




![Anexação de utilitários pela janela "Adicionar Utilitário" (<em>Add Utility</em>).](images/screens40/000044.png)

*Anexação de utilitários pela janela "Adicionar Utilitário" (<em>Add Utility</em>).*






![Anexação de utilitários pelos editores de objetos.](images/screens40/000019.png)

*Anexação de utilitários pelos editores de objetos.*



Os utilitários adicionados/anexados ficam visíveis no menu de contexto dos editores de objetos, à direita da caixa de texto do nome do objeto.



<a id="fig:figura-utPCV-1-2"></a>
![<span id="fig:figura-utPCV-1-2" data-label="fig:figura-utPCV-1-2"></span>Acesso aos utilitários anexados.](images/screens40/000045.png)

*Figura 34: <span id="fig:figura-utPCV-1-2" data-label="fig:figura-utPCV-1-2"></span>Acesso aos utilitários anexados.*



- ***Ponto Crítico Verdadeiro*** (*True Critical Point*) - utilitário para calcular o ponto crítico verdadeiro de uma mistura (Figura [35](#fig:figura-utPCV)).



<a id="fig:figura-utPCV"></a>
![<span id="fig:figura-utPCV" data-label="fig:figura-utPCV"></span>Utilitários - Ponto Crítico Verdadeiro (<em>True Critical Point</em>).](images/screens/snap0020.png)

*Figura 35: <span id="fig:figura-utPCV" data-label="fig:figura-utPCV"></span>Utilitários - Ponto Crítico Verdadeiro (<em>True Critical Point</em>).*



- ***Envelope de Fases*** (*Phase Envelope*) - cálculo do envelope de equilíbrio de fases de uma corrente de matéria (Figura [36](#fig:figura-utDF));



<a id="fig:figura-utDF"></a>
![<span id="fig:figura-utDF" data-label="fig:figura-utDF"></span>Utilitários - Envelope de Fases (<em>Phase Envelope</em>).](images/screens34/0004.png)

*Figura 36: <span id="fig:figura-utDF" data-label="fig:figura-utDF"></span>Utilitários - Envelope de Fases (<em>Phase Envelope</em>).*



- ***Envelope Binário*** (*Binary Envelope*) - envelopes especiais para misturas binárias (Figura [37](#fig:figura-utDB)).



<a id="fig:figura-utDB"></a>
![<span id="fig:figura-utDB" data-label="fig:figura-utDB"></span>Utilitários - Envelope Binário (<em>Binary Envelope</em>).](images/screens36/snap019_.png)

*Figura 37: <span id="fig:figura-utDB" data-label="fig:figura-utDB"></span>Utilitários - Envelope Binário (<em>Binary Envelope</em>).*



- ***Curvas de Destilação*** (*Distillation Curves*) - as curvas TBP, ASTM D86, D1160, D2887 e EFV de uma corrente, com as propriedades de um derivado de petróleo (ponto de fulgor, densidades, viscosidades, pontos de escoamento a frio e índice de cetano). Veja a Seção [Curvas de destilação e propriedades de derivados de petróleo](266-outras-propriedades.md#sec:distillation-curves).

- ***Propriedades de Escoamento a Frio de Petróleo*** (*Petroleum Cold Flow Properties*) - propriedades especiais de frações de petróleo, como índice de cetano, ponto de fulgor, índice de refração etc. (Figura [38](#fig:figura-utDB-1)).



<a id="fig:figura-utDB-1"></a>
![<span id="fig:figura-utDB-1" data-label="fig:figura-utDB-1"></span>Utilitários - Propriedades de Escoamento a Frio de Petróleo (<em>Petroleum Cold Flow Properties</em>).](images/snaps/pic0011.png)

*Figura 38: <span id="fig:figura-utDB-1" data-label="fig:figura-utDB-1"></span>Utilitários - Propriedades de Escoamento a Frio de Petróleo (<em>Petroleum Cold Flow Properties</em>).*



Os utilitários calculam suas propriedades para um único objeto, que é selecionado na própria janela do utilitário. Na maioria dos casos, esse objeto precisa estar calculado para ficar disponível para seleção na janela do utilitário.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Consulte o Manual Técnico do DWSIM para mais detalhes sobre os modelos e métodos usados pelos utilitários.*</span> |
> |:---|:--:|

#### Reações químicas

O DWSIM classifica as reações químicas em três tipos: Conversão (*Conversion*), em que a conversão de um reagente pode ser especificada como função da temperatura; Equilíbrio (*Equilibrium*), em que a reação é caracterizada por uma constante de equilíbrio K; e Cinética/Catalítica Heterogênea (*Kinetic/Heterogeneous Catalytic*), em que a reação é regida por uma expressão de velocidade que é função da concentração de reagentes e/ou produtos e/ou de um catalisador.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Consulte o Manual Técnico e o Guia de Equipamentos e Utilitários do DWSIM para mais detalhes sobre reações químicas e reatores, respectivamente.*</span> |
> |:---|:--:|

As reações químicas no DWSIM são gerenciadas pelo **Gerenciador de Reações Químicas** (*Chemical Reactions Manager*) (painel **Configurações da Simulação \> Reações** (*Simulation Settings \> Reactions*)) (Figura [39](#fig:Chemical-Reactions-Manager.)):



<a id="fig:Chemical-Reactions-Manager."></a>
![<span id="fig:Chemical-Reactions-Manager." data-label="fig:Chemical-Reactions-Manager."></span>Gerenciador de Reações Químicas (<em>Chemical Reactions Manager</em>).](images/screens58/cui_rm.png)

*Figura 39: <span id="fig:Chemical-Reactions-Manager." data-label="fig:Chemical-Reactions-Manager."></span>Gerenciador de Reações Químicas (<em>Chemical Reactions Manager</em>).*



O usuário pode definir várias reações, que são agrupadas em *Conjuntos de Reações* (*Reaction Sets*). Esses conjuntos de reações listam todas as reações químicas, e o usuário deve ativar apenas as que deseja disponibilizar para um ou mais reatores, porque o parâmetro do reator é o **conjunto de reações**, e não as próprias reações químicas. Na janela de configuração do conjunto de reações, também é possível definir a ordem das reações. Índices iguais definem reações paralelas (Figura [40](#fig:Reaction-Set-editor.)):



<a id="fig:Reaction-Set-editor."></a>
![<span id="fig:Reaction-Set-editor." data-label="fig:Reaction-Set-editor."></span>Editor de Conjunto de Reações (<em>Reaction Set</em>).](images/snaps/pic0015.png)

*Figura 40: <span id="fig:Reaction-Set-editor." data-label="fig:Reaction-Set-editor."></span>Editor de Conjunto de Reações (<em>Reaction Set</em>).*



Quando as reações e os respectivos conjuntos de reações estão definidos corretamente, os conjuntos ficam disponíveis para seleção na janela de propriedades de um reator da simulação. Quando o reator é chamado para um cálculo, ele procura as reações ativas dentro do conjunto selecionado.

#### <span id="subsec:Componentes-hipotéticos-e" label="subsec:Componentes-hipotéticos-e"></span>Caracterização de frações de petróleo

O DWSIM oferece três ferramentas para a caracterização de frações de petróleo. Uma delas caracteriza frações C7+ a partir de propriedades globais (Figura [41](#fig:figura-ps1)). A outra caracteriza o óleo a partir de uma curva de destilação ASTM ou TBP (Figura [42](#fig:Characterizing-petroleum-from)). Há também uma ferramenta para criar pseudocomponentes a partir de dados tabulados.

###### ***- Caracterização a partir de propriedades globais*** {#caracterização-a-partir-de-propriedades-globais-.unnumbered}

O método em si requer um mínimo de informações para gerar os pseudocomponentes, mas, quanto mais dados o usuário fornecer, melhores serão os resultados (Figura [41](#fig:figura-ps1)). Recomenda-se que o usuário forneça pelo menos a densidade relativa da fração C7+. Os dados de viscosidade também são muito importantes.

A ferramenta divide apenas a fração pesada (fração plus), e as frações que ela produz são frações dessa fração pesada. O restante do fluido, que uma análise de reservatório ou de gás informa componente por componente, isto é, os inertes e os hidrocarbonetos leves, vai na lista Composição Definida (*Defined Composition*) ao lado: uma linha por componente, com o seu percentual do fluido total, em base molar, mássica ou de volume de líquido. Os pseudocomponentes são então reduzidos à parcela que essa composição lhes deixa, nas proporções que a distribuição lhes deu, e os componentes definidos são selecionados na simulação e escritos na corrente. Se a lista ficar vazia, a ferramenta caracteriza a fração pesada sozinha.

O que pode ser declarado ali é medido em relação à fração pesada, e não a um ponto de ebulição fixo, porque o limite muda com o fluido: os heptanos pertencem à composição definida de um fluido C10+ e ficam dentro dos pseudocomponentes de um fluido C7+. A massa molar do componente mais leve da fração pesada, que a ferramenta já pede, é o que separa os dois, e a lista de componentes oferecida em cada linha acompanha esse valor.



<a id="fig:figura-ps1"></a>
![<span id="fig:figura-ps1" data-label="fig:figura-ps1"></span>Utilitário de caracterização de frações de petróleo C7+.](images/snaps/pic0009.png)

*Figura 41: <span id="fig:figura-ps1" data-label="fig:figura-ps1"></span>Utilitário de caracterização de frações de petróleo C7+.*



###### ***- Caracterização a partir de curvas de destilação*** {#caracterização-a-partir-de-curvas-de-destilação-.unnumbered}

Esta ferramenta usa os dados de uma curva de destilação ASTM ou TBP para gerar pseudocomponentes. Também é possível incluir curvas de viscosidade, massa molar e densidade relativa para melhorar a caracterização.

A interface tem o estilo de um assistente, com várias opções de personalização (Figura [42](#fig:Characterizing-petroleum-from)):



<a id="fig:Characterizing-petroleum-from"></a>
![<span id="fig:Characterizing-petroleum-from" data-label="fig:Characterizing-petroleum-from"></span>Caracterização de petróleo a partir de curvas de destilação.](images/snaps/pf5.jpg)

*Figura 42: <span id="fig:Characterizing-petroleum-from" data-label="fig:Characterizing-petroleum-from"></span>Caracterização de petróleo a partir de curvas de destilação.*



Depois que os pseudocomponentes são criados, também é criada uma corrente de matéria com composição definida, que representa a fração de petróleo caracterizada.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-warning.png" original-image-title="">image</span>* | <span class="sans-serif">*Os componentes hipotéticos e os pseudocomponentes ficam disponíveis apenas na simulação em que foram gerados, mesmo que haja mais de uma simulação aberta no DWSIM. No entanto, o usuário pode exportar esses componentes para um arquivo e importá-los em outra simulação.*</span> |
> |:---|:--:|

###### ***- Criação em lote de pseudocomponentes*** {#criação-em-lote-de-pseudocomponentes-.unnumbered}

A ferramenta Criar Pseudocomponentes em Lote (*Bulk Create Pseudocompounds*) pode ser usada para criar pseudocomponentes em lote quando você tem os dados necessários em formato tabular, ou apenas parte deles. Se faltarem alguns dados, o DWSIM pode estimá-los antes de exportar os componentes para XML ou JSON ou de adicioná-los ao fluxograma (Figura [43](#fig:figura-ps1-1)).



<a id="fig:figura-ps1-1"></a>
![<span id="fig:figura-ps1-1" data-label="fig:figura-ps1-1"></span>Criação em lote de pseudocomponentes.](images/screens82/bulkcreatepseudos.png)

*Figura 43: <span id="fig:figura-ps1-1" data-label="fig:figura-ps1-1"></span>Criação em lote de pseudocomponentes.*



###### ***- Frações leves*** {#frações-leves-.unnumbered}

Um ensaio de petróleo informa as frações leves separadamente da curva de destilação. A curva é obtida com o que sobra depois que elas são retiradas, e as frações leves vêm como uma lista curta de componentes reais, do metano aos pentanos, cada um com a sua fração do petróleo total. Elas são apenas alguns por cento, mas definem o início do flash: se um petróleo for caracterizado apenas a partir da curva, ele não vai produzir o gás que o petróleo real produz, e os números não mostram isso, porque os cortes continuam somando um.

A seção Frações Leves (*Light Ends*) da ferramenta de caracterização recebe esses componentes. Cada linha é um componente escolhido do banco de dados e o seu percentual do petróleo total; se um componente ainda não estiver na simulação, ele é selecionado quando a caracterização é executada. Os percentuais são lidos na base escolhida ao lado da lista, que pode ser molar, mássica ou de volume de líquido, e isso importa mais do que parece, porque as duas metades de um ensaio raramente são informadas na mesma base. Cinco por cento em massa de propano em um petróleo com massa molar média de 200 kg/kmol correspondem a dezenove por cento em mol, e a ferramenta faz a conversão entre as duas bases em vez de deixar a conta para o usuário.

O que acontece em seguida depende de como a curva foi medida, e é para isso que serve a caixa de seleção ao lado da lista. Em um ensaio comum, em que a curva cobre apenas o material que sobrou depois da retirada das frações leves, os pseudocomponentes são reduzidos à parcela que as frações leves lhes deixam, nas proporções que a curva lhes deu, e as frações leves são escritas na corrente como os componentes reais que são. Quando a curva foi obtida com o petróleo inteiro e já cobre as frações leves, marcar a caixa faz os cortes começarem acima delas, e não no início da curva, para que o mesmo material não seja contado duas vezes; nesse caso, as duas metades precisam ser informadas na mesma base, e a ferramenta avisa quando não estão.

Só é aceito um componente que possa ser uma fração leve. Se um componente ferver acima da faixa do n-heptano, ele é material que a curva de destilação já contém e é recusado, assim como um pseudocomponente ou um componente informado duas vezes. Um componente entre os pentanos e esse limite é aceito com um aviso, porque alguns ensaios informam os hexanos junto com as frações leves. A verificação de qualidade lista o que foi incluído e, quando uma curva começa abaixo do ponto de ebulição do n-pentano sem frações leves declaradas, ela avisa: ou a curva já as cobre, ou elas foram deixadas de fora.

As frações leves pertencem ao ensaio, por isso são guardadas com a simulação e podem ser consultadas no Gerenciador de Ensaios de Petróleo (*Petroleum Assay Manager*), junto com a curva e os contaminantes.

###### ***- Composição de contaminantes e PNA nos pseudocomponentes*** {#composição-de-contaminantes-e-pna-nos-pseudocomponentes-.unnumbered}

A partir do DWSIM 8.9, cada pseudocomponente gerado pode ter um *vetor de contaminantes* (enxofre total e mercaptídico, nitrogênio, Ni/V/Fe/Na, carbono Conradson, asfaltenos, TAN) e um *trio parafinas/naftênicos/aromáticos (PNA).* Essas propriedades opcionais são armazenadas nas constantes do componente, junto com a massa molar, a densidade relativa e o NBP, e são propagadas pelo fluxograma por todas as operações unitárias de refino (veja o capítulo Operações unitárias de refino).

- **Propriedades globais (C7+)**: a ferramenta correspondente ( *FormPCBulk*tem três campos opcionais para as frações mássicas globais de parafinas, naftênicos e aromáticos. Quando esses campos são informados, cada pseudocomponente gerado recebe o mesmo trio PNA, renormalizado para a unidade.

- **Curvas de destilação**: o assistente Caracterização por Curva de Destilação (*Distillation Curve Characterization*) adiciona três colunas opcionais ( *xP* *xN* *xA* na grade do ensaio. Quando pelo menos dois pontos indexados por temperatura são informados, a composição PNA é interpolada no ponto de ebulição médio de cada pseudocomponente com o mesmo esquema baricêntrico (Floater–Hormann) já usado para as curvas de massa molar e de densidade relativa.

- **Criação em lote**: a grade de Criar Pseudocomponentes em Lote aceita colunas PNA por linha e um bloco opcional de contaminantes; os valores ausentes ficam vazios (e são simplesmente ignorados pelas unidades a jusante).

Os blocos de refino que consideram a composição PNA (Reformador, Isomerização, FCC, HCR, HDS, Coqueamento) agregam a composição PNA da carga como uma média ponderada pela massa sobre os componentes de frações de petróleo que têm um trio definido, e a usam para modular os rendimentos e o consumo de hidrogênio/formação de coque. Se nenhum pseudocomponente da carga tiver dados PNA, a correção PNA é ignorada e as tabelas de rendimento de base (independentes de PNA) são usadas, de modo que a melhoria é estritamente aditiva em relação ao comportamento anterior à versão 8.9.

