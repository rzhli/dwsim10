# Destilação com variação de pressão

#### Introdução

Esta simulação é um exemplo de destilação azeotrópica com variação de pressão (pressure swing). Caso de teste retirado do COCO Simulator ([link](http://www.cocosimulator.org/down.php?dl=CScasebook_MA.fsd)) (autor original: Harry Kooijman - [www.chemsep.org](http://www.chemsep.org)). Adaptado do fluxograma com variação de pressão de W. L. Luyben, Comparison of Extractive Distillation and Pressure-Swing Distillation for Acetone-Methanol Separation, Ind. Eng. Chem. Res. (2008) 47 pp. 2696-2707, doi:10.1021/ie701695u.

#### Contexto

O metanol e a acetona formam um azeótropo de temperatura mínima, mas a composição desse azeótropo é sensível à pressão. Podemos aproveitar isso para separar os dois componentes em produtos puros, operando duas colunas em pressões diferentes.




![Fluxograma do processo.](images/screens58/tut2/Pressure_Swing_MA_iecr47p2696.png)

*Fluxograma do processo.*



#### Modelo no DWSIM (Interface Clássica)

1.  Crie uma Nova Simulação em Estado Estacionário (*New Steady-State Simulation*). Clique em Cancelar (*Cancel*) no assistente Nova Simulação (*New Simulation*).

    > 
    >
    > | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Lembre-se de* **Salvar <span class="sans-serif"></span>(Save**) a sua simulação ao final de cada etapa.</span> |
    > |:---|:--:|

2.  Vá em **Editar** \> **Configurações da Simulação** \> **Componentes** (*Edit \> Simulation Settings \> Compounds*) e selecione metanol (*Methanol*) e acetona (*Acetone*) para adicionar esses componentes à simulação.

    


![Seleção dos componentes](images/screens58/tut2/tut2-1.png)

*Seleção dos componentes*



3.  Vá até a aba **Termodinâmica** (*Thermodynamics*) e selecione **NRTL** na lista do alto da aba (Selecione um Pacote de Propriedades da lista para adicioná-lo à simulação (*Select a Property Package from the list to add it to the simulation*)). O DWSIM o adiciona imediatamente à grade Pacotes de Propriedades Adicionados (*Added Property Packages*), como **NRTL (1)**. Clique em Copiar (*Copy*) na sua linha para adicionar uma segunda cópia, depois clique no nome da cópia e renomeie-a para **NRTL (Inside-Out)** na grade Pacotes de Propriedades Adicionados; em seguida, clique em **Configurar** (*Configure*) nela e, na aba **Configurações do Cálculo de Equilíbrio** (*Equilibrium Calculation Settings*), defina **Método Numérico** (*Numerical Method*) como **Inside-Out**. O algoritmo de flash é uma configuração do pacote de propriedades, por isso é a segunda cópia que permite que uma parte do fluxograma use um algoritmo diferente.

    


![Seleção do pacote de propriedades](images/screens58/tut2/tut2-30.png)

*Seleção do pacote de propriedades*



4.  Verifique se todos os Parâmetros de Interação (*Interaction Parameters*) do NRTL estão definidos (clique em **Configurar** (*Configure*) na seção Pacotes de Propriedades Adicionados (*Added Property Packages*)).

    


![Parâmetros de interação do NRTL para metanol/acetona](images/screens58/tut2/tut2-3.png)

*Parâmetros de interação do NRTL para metanol/acetona*



5.  Vá até a aba **Sistema de Unidades** (*System of Units*) e crie um novo sistema de unidades com a seguinte configuração (clique em Criar Novo... (*Create New...*), informe um nome, escolha as unidades e clique em Criar e Adicionar (*Create and Add*)). As unidades que importam aqui são C para Temperatura (*Temperature*), bar para Pressão (*Pressure*), kmol/h para Vazão Molar (*Molar Flow Rate*) e MW para Fluxo de Energia (*Energy Flow*), de modo que as cargas térmicas saiam nas unidades do problema original:

    


![Novo sistema de unidades](images/screens58/tut2/tut2-4.png)

*Novo sistema de unidades*



6.  Depois de criar esse sistema de unidades, selecione-o na caixa de seleção Sistema de Unidades.

7.  Adicione os objetos ao fluxograma (correntes, bomba, válvula, reciclo e colunas de destilação) como mostra a figura a seguir, renomeando-os conforme necessário. Você vai configurar as conexões entre eles mais adiante neste tutorial.

    


![Diagrama do fluxograma do processo](images/screens58/tut2/tut2-24.png)

*Diagrama do fluxograma do processo*



8.  Desative o cálculo automático do fluxograma.

    


![Ativar/desativar o calculador/solver do fluxograma](images/screens58/tut2/tut2-23.png)

*Ativar/desativar o calculador/solver do fluxograma*



9.  Configure as colunas e as suas conexões da seguinte forma:

    1.  Methanol Column: na aba Geral (*General*), 52 estágios, Solver da Coluna em Estado Estacionário (*Steady-State Column Solver*) Wang-Henke (Bubble Point), Número Máximo de Iterações (*Maximum Number of Iterations*) 1000, Pressão do Condensador/Topo (*Condenser/Top Pressure*) 1.01325 bar e Queda de Pressão na Coluna (*Column Pressure Drop*) 0; na aba Especificações (*Specifications*), um condensador Total com Razão de Refluxo (*Reflux Ratio*) 2.36 e um refervedor com Vazão Molar do Produto (*Product Molar Flow*) 269 kmol/h; na aba Conexões (*Connections*), Methanol Column Inlet alimentada no Stage37, Methanol Recycle alimentada no Stage41, MSTR-001 como destilado, Methanol Product como produto de fundo, C. Duty 1 e R. Duty 1 como cargas térmicas do condensador e do refervedor. Essa coluna precisa de cerca de 140 iterações quando o reciclo se aproxima da sua composição final, por isso mantenha o limite bem acima do padrão de 100.

        


![Configuração da coluna de metanol](images/screens58/tut2/tut2-25.png)

*Configuração da coluna de metanol*



    2.  Acetone Column: 61 estágios, Wang-Henke (Bubble Point), Número Máximo de Iterações (*Maximum Number of Iterations*) 1000, Pressão do Condensador/Topo (*Condenser/Top Pressure*) 10 bar e Queda de Pressão na Coluna (*Column Pressure Drop*) 0; um condensador Total com Razão de Refluxo (*Reflux Ratio*) 3.11 e um refervedor com Vazão Molar do Produto (*Product Molar Flow*) 271 kmol/h; Acetone Column Inlet alimentada no Stage41, Recycle (3) como destilado, Acetone Product como produto de fundo, C. Duty 2 e R. Duty 2 como cargas térmicas do condensador e do refervedor.

        


![Configuração da coluna de acetona](images/screens58/tut2/tut2-33.png)

*Configuração da coluna de acetona*



10. Na aba Estimativas (*Estimates*) do editor da Acetone Column, informe as estimativas iniciais do perfil de temperatura e marque a caixa **Temperaturas** (*Temperatures*) para que o DWSIM possa usá-las. Insira apenas os valores das extremidades (133 C para o condensador e 142 C para o refervedor, próximos da solução a 10 bar) e clique no botão **Interpolar Temperatura (células vazias)** (*Interpolate Temperature (empty cells)*) para calcular os valores dos estágios internos.

    


![Estimativas iniciais do perfil de temperatura da coluna de acetona](images/screens58/tut2/tut2-31.png)

*Estimativas iniciais do perfil de temperatura da coluna de acetona*



11. Depois que as colunas estiverem configuradas corretamente e conectadas às suas correntes, configure as conexões da bomba, da válvula e do reciclo nos seus painéis de edição.

12. Configure as propriedades da bomba e da válvula da seguinte forma: PUMP-003 com Tipo de Cálculo (*Calculation Type*) Pressão de Saída (*Outlet Pressure*), 10 bar, Eficiência (*Efficiency*) 75 % e ESTR-011 como Corrente de Energia (*Energy Stream*); VALV-018 com Tipo de Cálculo Pressão de Saída, 1.0325 bar.

    


![Propriedades da bomba e da válvula](images/screens58/tut2/tut2-21.png)

*Propriedades da bomba e da válvula*



13. Configure a corrente Methanol Column Inlet da seguinte forma: 43 C, 1.01325 bar, 540 kmol/h, frações molares de 0.5 de metanol e 0.5 de acetona.

    


![Configuração da corrente de entrada de metanol](images/screens58/tut2/tut2-35.png)

*Configuração da corrente de entrada de metanol*



14. Configure a corrente Methanol Recycle (estimativas iniciais do reciclo) da seguinte forma: 54 C, 1.01325 bar, 187 kmol/h, frações molares de 0.61 de metanol e 0.39 de acetona. Comece com uma composição próxima da final: se o reciclo começar com metanol puro, como nas versões anteriores deste tutorial, a primeira passagem envia à Acetone Column uma alimentação que ela leva horas para resolver.

    


![Configuração da corrente Methanol Recycle](images/screens58/tut2/tut2-17.png)

*Configuração da corrente Methanol Recycle*



15. Atribua o pacote de propriedades **NRTL (Inside-Out)** às seguintes correntes, na seção **Configurações do Pacote de Propriedades** (*Property Package Settings*) do editor de cada uma: **MSTR-001**, **Methanol Product**, **Acetone Product** e **Recycle (3)**. As versões anteriores precisavam disso para evitar erros no flash PH; o DWSIM 10.2.10 também resolve o caso com NRTL em todas as correntes e dá os mesmos resultados, de modo que esta etapa agora apenas mostra como uma corrente pode usar o seu próprio pacote de propriedades.

    


![Atribuição do pacote de propriedades Inside-Out às correntes](images/screens58/tut2/tut2-34.png)

*Atribuição do pacote de propriedades Inside-Out às correntes*



16. Reative o solver (pressione F6) e calcule o fluxograma (pressione F5). Aguarde a convergência do reciclo. Isso leva duas passagens do reciclo e alguns segundos.

17. Depois que o fluxograma for resolvido, insira uma nova Tabela de Propriedades (*Property Table*):

    


![Inserção de uma tabela de propriedades](images/screens58/tut2/tut2-28.png)

*Inserção de uma tabela de propriedades*



18. Clique duas vezes na tabela inserida, procure as correntes de energia das colunas e selecione Fluxo de Energia (*Energy Flow*) para todas elas, para que esses valores possam ser mostrados na Tabela de Propriedades (*Property Table*).

    


![Configuração de uma tabela de propriedades](images/screens58/tut2/tut2-36.png)

*Configuração de uma tabela de propriedades*



19. Compare os resultados obtidos com as cargas térmicas especificadas no problema original.

    


![Resultados finais](images/screens58/tut2/tut2-29.png)

*Resultados finais*



