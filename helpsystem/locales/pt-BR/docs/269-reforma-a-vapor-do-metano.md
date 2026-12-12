# Reforma a vapor do metano

#### Introdução

Este tutorial se baseia no documento intitulado ”Simulation of a Methane Steam Reforming Reactor”, que pode ser encontrado [here](http://www.chem.mtu.edu/~jmkeith/fuel_cell_curriculum/kinetics/module8/ALL.doc).

Ele mostra como construir um modelo de simulação que prevê a conversão do metano e o rendimento de hidrogênio em um reator catalítico de reforma a vapor.

#### Contexto

O gás natural é amplamente usado como fonte de hidrogênio para células a combustível e aplicações industriais por causa da infraestrutura de distribuição existente. Na reforma a vapor, o gás natural (principalmente metano) reage com vapor sobre um catalisador para produzir um gás de síntese (syngas) rico em hidrogênio e monóxido de carbono, com dióxido de carbono como subproduto. Normalmente, a corrente reformada contém um excesso de vapor que não reagiu.

A reação de reforma a vapor é dada por:

CH4 + H2O ↔ 3 H2 + CO (1)

No reformador a vapor, também ocorre a reação de deslocamento gás-água:

CO + H2O ↔ H2 + CO2 (2)

Quando se somam as reações de reforma a vapor e de deslocamento gás-água, obtém-se a reação global:

CH4 + 2 H2O ↔ 4 H2 + CO2 (3)

As constantes de equilíbrio podem ser expressas em termos de pressões parciais (em atm) e da temperatura em kelvin. O subscrito das constantes de equilíbrio a seguir se refere ao número da equação dada acima:

<span class="image placeholder" original-image-src="screens58/eq1.png" original-image-title="" width="40%">image</span>

No reator, metano (CH4) e água (H2O) são alimentados como reagentes, e dióxido de carbono (CO2), monóxido de carbono (CO) e hidrogênio (H2) são produzidos sobre um catalisador de níquel suportado em alumina.

Em experimentos de laboratório, também pode estar presente um gás inerte que não reage, como o hélio (He). Na forma mais geral, as equações de conservação de cada uma dessas espécies são dadas abaixo, onde ***Fi*** é a vazão molar da espécie i em mol/h, ***W*** é a massa de catalisador em g, e ***Ri*** é a taxa da reação da equação i em unidades de mol/(g-h):

<span class="image placeholder" original-image-src="screens58/eq2.png" original-image-title="" width="50%">image</span>

As taxas de reação são dadas por:

<span class="image placeholder" original-image-src="screens58/eq3.png" original-image-title="" width="50%">image</span>

Além disso, os coeficientes das equações acima são dados pelas relações de Arrhenius:

<span class="image placeholder" original-image-src="screens58/eq4.png" original-image-title="" width="40%">image</span>

Observe que, nas expressões acima, R = 8.314 J/(mol-K) é a constante dos gases.

#### Enunciado do problema

Considere uma alimentação de 10000 mol/h de CH4, 10000 mol/h de H2O e 100 mol/h de H2 em um reator de reforma a vapor que opera a 1000 K e com pressão de alimentação de 1 atm. Determine a conversão global do metano em função da massa de catalisador, até 382 g.

A conversão global do metano encontrada na referência original é igual a **76%**. Vamos tentar obter o mesmo resultado no DWSIM.

#### Modelo no DWSIM (Interface Clássica)

1.  Crie uma Nova Simulação em Estado Estacionário (*New Steady-State Simulation*). Clique em Cancelar (*Cancel*) no assistente Nova Simulação (*New Simulation*).

    > 
    >
    > | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Lembre-se de* **Salvar <span class="sans-serif"></span>(Save**) a sua simulação ao final de cada etapa.</span> |
    > |:---|:--:|

2.  Vá em **Editar** \> **Configurações da Simulação** \> **Componentes** (*Edit \> Simulation Settings \> Compounds*) e selecione metano (*Methane*), hidrogênio (*Hydrogen*), água (*Water*), monóxido de carbono (*Carbon Monoxide*) e dióxido de carbono (*Carbon Dioxide*) para adicionar esses componentes à simulação. Adicione o metano antes da água: as expressões das taxas de reação se referem aos reagentes e aos produtos pela sua posição na lista de componentes.

    


![Seleção dos componentes](images/screens58/tut1/tut1-1.png)

*Seleção dos componentes*



3.  Vá até a aba **Termodinâmica** (*Thermodynamics*) e selecione **Peng-Robinson (PR)** na lista de pacotes de propriedades; o DWSIM o adiciona à simulação imediatamente, e ele aparece em **Pacotes de Propriedades Adicionados** (*Added Property Packages*).

    


![Seleção do pacote de propriedades](images/screens58/tut1/tut1-2.png)

*Seleção do pacote de propriedades*



4.  Vá até a aba **Sistema de Unidades** (*System of Units*) e crie um novo sistema de unidades com a seguinte configuração:

    


![Novo sistema de unidades](images/screens58/tut1/tut1-6.png)

*Novo sistema de unidades*



5.  Depois de criar esse sistema de unidades, selecione-o na caixa de seleção Sistema de Unidades.

6.  Vá até **Reações** (*Reactions*) e crie três reações do tipo Catalítica Heterogênea (*Heterogeneous Catalytic*), com a seguinte configuração (Base (*Basis*): Partial Pressures, Fase (*Phase*): Vapor, Unidades de Quantidade (*Amount Units*): atm, Unidades de Taxa (*Rate Units*): kmol/\[kg.h\]; os numeradores aparecem nas figuras). Cada reação tem o seu próprio denominador: as variáveis R1, R2 (reagentes) e P1, P2 (produtos) são numeradas na ordem dos componentes na lista, e um componente que não participa de uma reação não tem variável, de modo que o seu termo de adsorção fica de fora. As figuras cortam os denominadores; digite-os da seguinte forma. Overall Reaction: (1+6.65E-4\*exp(38280/8.314/T)\*R1+1.77E+5\*exp(-88680/8.314/T)\*R2/P1+6.12E-9\*exp(82900/8.314/T)\*P1)^2. Steam Reforming: (1+8.23E-5\*exp(70650/8.314/T)\*P2+6.65E-4\*exp(38280/8.314/T)\*R1+1.77E+5\*exp(-88680/8.314/T)\*R2/P1+6.12E-9\*exp(82900/8.314/T)\*P1)^2. Water Gas Shift: **(1+1.77E+5\*exp(-88680/8.314/T)\*R1/P1+6.12E-9\*exp(82900/8.314/T)\*P1+8.23E-5\*exp(70650/8.314/T)\*R2)^2**

    


![Configuração da reação global](images/screens58/tut1/tut1-3.png)

*Configuração da reação global*



    


![Configuração da reação de reforma a vapor](images/screens58/tut1/tut1-4.png)

*Configuração da reação de reforma a vapor*



    


![Configuração da reação de deslocamento gás-água](images/screens58/tut1/tut1-5.png)

*Configuração da reação de deslocamento gás-água*



7.  Feche o painel de configurações e arraste duas correntes de matéria, uma corrente de energia e um PFR para o fluxograma (PFD). Conecte as correntes ao PFR como mostra a figura a seguir:

    


![Configuração do PFD](images/screens58/tut1/tut1-19.png)

*Configuração do PFD*



8.  Configure a corrente de entrada (MSTR-000) da seguinte forma: temperatura 726.85 C (1000 K), pressão 1.01325 bar (1 atm) e as quantidades dos componentes na aba Quantidades dos Componentes (*Compound Amounts*), com a Base (*Basis*) definida como Mole Flows (clique em Aceitar Alterações (*Accept Changes*)):

    


![Configuração da corrente de entrada](images/screens58/tut1/tut1-9.png)

*Configuração da corrente de entrada*



9.  Configure o PFR da seguinte forma. Na aba Geral (*General*), defina o Modo de Cálculo (*Calculation Mode*) como Isotérmico (*Isothermic*). Mantenha os valores padrão da aba Dimensões (*Dimensions*) (Volume Reativo (*Reactive Volume*) 1 m3, Comprimento dos Tubos (*Tube Length*) 1 m). Na aba Informações do Catalisador (*Catalyst Info*), informe uma Carga de Catalisador (*Catalyst Loading*) de 0.386 kg/m3, um Diâmetro da Partícula de Catalisador (*Catalyst Particle Diameter*) de 2 mm e uma Fração de Vazios do Catalisador (*Catalyst Void Fraction*) de 0.4. A massa de catalisador é a Carga de Catalisador vezes o Volume Reativo, 0.386 kg, próxima dos 382 g do enunciado do problema:

    


![Configuração do PFR](images/screens58/tut1/tut1-7.png)

*Configuração do PFR*



10. **Nota:** quando você cria novas reações, elas são adicionadas automaticamente ao **Conjunto de Reações Padrão** (*Default Reaction Set*). Quando você adiciona novos reatores ao fluxograma, eles são configurados automaticamente para usar todas as reações suportadas e ativas do Conjunto de Reações Padrão. Você pode criar, editar e remover Conjuntos de Reações (*Reaction Sets*) a qualquer momento, e também associar cada reator a um conjunto de reações diferente.

11. Execute a simulação (pressione F5 ou clique no botão Resolver (*Solve*) da barra de ferramentas). Aguarde até que o cálculo termine.

12. Quando o cálculo terminar, você deve obter os seguintes resultados (conversão do metano ~ **76.1%**):

    


![Conversão final do metano](images/screens58/tut1/tut1-11.png)

*Conversão final do metano*



13. Crie um novo caso de análise de sensibilidade para estudar a influência da temperatura sobre a conversão do metano de 700 a 1000 C. Vá em **Análise** \> **Análise de Sensibilidade** (*Flowsheet Analysis \> Sensitivity Analysis*) e clique em **New Case**.

14. Configure a Variável Independente (*Independent Variable*) (MSTR-000, Temperatura, Limite Inferior (*Lower Limit*) 700, Limite Superior (*Upper Limit*) 1000, 5 pontos) e a Variável Dependente (*Dependent Variable*) (PFR-000, Methane: Conversão) da seguinte forma:

    


![Configuração do caso de análise de sensibilidade](images/screens58/tut1/tut1-13.png)

*Configuração do caso de análise de sensibilidade*



15. Vá até a aba Resultados (*Results*) e clique em Start Sensitivity Analysis. Aguarde até que os cálculos terminem.

16. Quando os cálculos terminarem, clique em **Send Data to New Worksheet**.

    


![Resultados da análise](images/screens58/tut1/tut1-15.png)

*Resultados da análise*



17. Com o intervalo de dados selecionado na planilha, clique nele com o botão direito e selecione **Criar um Gráfico XY 2D a partir da Seleção** (*Create 2D XY Chart from Selection*).

    


![Criação de um gráfico a partir de um intervalo da planilha](images/screens58/tut1/tut1-17.png)

*Criação de um gráfico a partir de um intervalo da planilha*



    


![Gráfico criado](images/screens58/tut1/tut1-18.png)

*Gráfico criado*



18. Você também pode ver o perfil de concentração do PFR com o utilitário de gráficos. Vá até a aba Gráficos (*Charts*) da janela do fluxograma e clique em **Adicionar Novo Gráfico XY 2D** (*Add New 2D XY Chart*); nas propriedades do gráfico, defina Data Source como FlowsheetObject e Objeto de Origem (*Source Object*) como PFR-000, selecione *Perfil de Concentração* (*Concentration Profile*) como **Chart Type** e clique em **Atualizar Dados do Gráfico** (*Update Chart Data*):

    


![Perfil de concentração do PFR](images/screens58/tut1/tut1-12.png)

*Perfil de concentração do PFR*



