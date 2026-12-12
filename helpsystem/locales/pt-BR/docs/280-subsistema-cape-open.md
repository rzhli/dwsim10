# Subsistema CAPE-OPEN

#### Introdução

O CAPE-OPEN (Computer-Aided Process Engineering – Open) é um conjunto internacional de padrões de interface para a interoperabilidade entre componentes de software de modelagem de processos. Construído sobre o middleware COM (e, historicamente, CORBA), o CAPE-OPEN permite que pacotes de propriedades termodinâmicas, modelos de operações unitárias e objetos de monitoramento de fluxograma de diferentes fornecedores sejam combinados em uma única simulação. Os padrões são abertos, independentes de plataforma e disponíveis gratuitamente.

O DWSIM suporta vários recursos do CAPE-OPEN, incluindo:

###### Pacotes de propriedades (Thermo Specs 1.0 e 1.1) {#pacotes-de-propriedades-thermo-specs-1.0-e-1.1}

Você pode usar calculadoras externas CAPE-OPEN de equilíbrio termodinâmico e de propriedades como pacotes de propriedades no DWSIM. A integração é feita de forma transparente. Você só precisa mapear os componentes e as fases do pacote de propriedades externo para os componentes e as fases dos bancos de dados internos do DWSIM.




![](images/screens64/Snap0038.png)



###### Operações unitárias

As Operações Unitárias CAPE-OPEN (*CAPE-OPEN Unit Operations*) podem ser adicionadas aos fluxogramas do DWSIM e conectadas a correntes de energia e de matéria como as operações unitárias normais do DWSIM. O DWSIM também implementa as interfaces de reação do CAPE-OPEN, de modo que você pode usar o seu modelo de reator CAPE-OPEN junto com o DWSIM e gerenciar as suas reações com o Gerenciador de Reações (*Reactions Manager*), como de costume.




![](images/screens64/Snap0042.png)



###### Objetos de monitoramento de fluxograma

O DWSIM suporta os objetos de monitoramento de fluxograma (FMOs) do CAPE-OPEN, como o WAR Add-in criado por William Barrett, da USEPA:




![](images/screens64/Snap0043.png)



Os pacotes de propriedades CAPE-OPEN, as operações unitárias CAPE-OPEN, os pacotes de propriedades do DWSIM e as operações unitárias do DWSIM podem trabalhar juntos em qualquer combinação possível. Por exemplo, você pode usar um pacote de propriedades do DWSIM como fornecedor de termodinâmica para uma operação unitária CAPE-OPEN, da mesma forma que pode usar um pacote de propriedades CAPE-OPEN como fornecedor de termodinâmica para uma operação unitária do DWSIM.

#### Uso de componentes externos

##### Pacotes de propriedades

Para usar pacotes de propriedades CAPE-OPEN externos no DWSIM, adicione ao fluxograma um pacote de propriedades do tipo “CAPE-OPEN”:




![](images/screens64/Snap0051.png)



Em seguida, clique em “Configurar” (*Configure*) para configurar o seu pacote de propriedades. Na janela que aparece, selecione um Thermo Server ou Property Package Manager, dependendo da versão do CAPE que você escolheu. Depois de selecionar o servidor, uma lista dos pacotes de propriedades disponíveis para esse servidor/fornecedor deve ficar disponível para seleção na caixa de combinação PP:




![](images/screens64/Snap0052.png)



Depois de selecionar o seu pacote de propriedades, você pode editá-lo clicando no botão “Editar” (*Edit*). Se o pacote acabou de ser selecionado ou se você fez alterações nos seus componentes ou fases, você DEVE mapear os componentes e as fases para os equivalentes do DWSIM nas abas “Mapeamento de Compostos/Componentes” (*Compound/Component Mapping*) e “Mapeamento de Fases” (*Phase Mapping*):




![](images/screens64/Snap0053.png)






![](images/screens64/Snap0054.png)



**Atenção:** se o seu PP lista “Overall” ou “Mixture” como uma fase, você não deve associá-la a nenhuma das fases do DWSIM. Se uma fase do DWSIM não existir no PP, selecione “Disable” como o seu rótulo - NÃO a deixe em branco! O DWSIM e o PP CAPE-OPEN devem ter exatamente o mesmo número de componentes, mesmo que alguns deles não sejam usados pelo DWSIM ou pelo pacote de propriedades. Depois das etapas de mapeamento de componentes e de fases, clique em “OK” e pronto.

##### Operações unitárias

Para adicionar Operações Unitárias CAPE-OPEN (*CAPE-OPEN Unit Operations*) aos fluxogramas do DWSIM, arraste e solte o ícone “CAPEOPEN Unit Operation no fluxograma. Aparece uma janela de seleção em que você deve escolher qual operação será adicionada:




![](images/screens64/Snap0048.png)



Depois que a operação é adicionada, ela funciona da mesma forma que uma operação unitária do DWSIM. Você pode editar as suas conexões com correntes de matéria e de energia e os seus parâmetros, e acessar a sua janela ‘Editar’ (*Edit*) pelo editor de propriedades.

**Atenção:** a configuração “Pacote de Propriedades” (*Property Package*) da operação unitária CAPE-OPEN não tem efeito. A operação acessa os pacotes de propriedades associados às correntes de matéria para fazer os cálculos. Recomenda-se que todas as correntes conectadas a uma UO CAPE-OPEN tenham o mesmo pacote de propriedades associado, para garantir a consistência dos resultados obtidos depois do cálculo do fluxograma.

##### Objetos de monitoramento de fluxograma

Os suplementos (add-ins) CAPE-OPEN podem ser acessados pelo item de menu “Plugins”:




![](images/screens64/Snap0050.png)



#### Outros recursos

##### Uso do DWSIM como gerenciador de pacotes de propriedades CAPE-OPEN (Thermo 1.1) {#uso-do-dwsim-como-gerenciador-de-pacotes-de-propriedades-cape-open-thermo-1.1}

Se você registrou os tipos do DWSIM durante o processo de instalação, o DWSIM expõe os seus pacotes de propriedades aos simuladores compatíveis com CAPE-OPEN por meio das interfaces Thermo 1.1 (se o seu simulador for compatível apenas com Thermo 1.0, o DWSIM Thermo Server não poderá ser selecionado). A janela de configuração permite adicionar/remover componentes, configurar as opções de flash, definir o idioma da interface e editar os parâmetros dos modelos e os parâmetros de interação binária (BIPs). Você pode baixar no SourceForge um exemplo de pacotes de propriedades do DWSIM usados como calculadoras de propriedades e de equilíbrio no COCO/COFE.




![](images/screens64/Snap0045.png)



##### Uso da operação unitária de script em simuladores compatíveis com CAPE-OPEN

Se você registrou os tipos do DWSIM durante o processo de instalação, a Operação Unitária Personalizada (*Custom Unit Operation*) é exposta aos simuladores compatíveis com CAPE-OPEN como “IronPython Script Unit Operation”. Você pode baixar no SourceForge um exemplo da UO de script sendo usada para modelar um processo simples de separação por membrana no COCO/COFE.




![](images/screens64/Snap0056.png)






![](images/screens64/Snap0044.png)



