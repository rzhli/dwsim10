# Substituição de propriedades calculadas

Introdução A partir da versão 5.1 do DWSIM, você pode substituir as propriedades de fase calculadas por meio de scripts Python. Isso pode ser útil se a propriedade calculada estiver longe do valor esperado, ou se você precisar incluir regras de mistura avançadas no cálculo das propriedades das fases mistas.

#### Acesso ao recurso

###### Interface Clássica

Clique no item de menu ’Editar’ (*Edit*) \> ’Configurações da Simulação’ (*Simulation Settings*) \> ’Base’ (*Basis*) e, na seção Pacotes de Propriedades Adicionados (*Added Property Packages*), selecione um pacote de propriedades adicionado, clique em ’Configurações’ (*Settings*) e vá até ’Substituições de Propriedades’ (*Property Overrides*).

###### Interface Multiplataforma

Clique no item de menu ’Editar’ \> ’Configurações da Simulação’, vá até a aba ’Termodinâmica’ (*Thermodynamics*), clique em ’Configurar’ (*Configure*) em um pacote de propriedades adicionado e vá até ’Configurações Avançadas’ \> ’Substituir Propriedades de Fase’ (*Advanced Settings \> Override Phase Properties*).




![](images/screens64/Propovrr.jpg)



#### Exemplos de scripts de substituição

##### Densidade do sólido

Se houver uma fase sólida na sua simulação, experimente o seguinte:




![](images/screens64/Propovrr2.jpg)



Clique em ’Salvar’ (*Save*) para armazenar o script de substituição no pacote de propriedades. Resolva a simulação e verifique o valor calculado. Essa substituição funciona em todas as correntes de matéria associadas ao pacote de propriedades modificado.




![](images/screens64/Propovrr3.jpg)



#### Viscosidade de emulsões água/hidrocarboneto

Neste exemplo, vamos usar um script para atualizar o método de cálculo da viscosidade da fase líquida global quando há duas fases líquidas na mistura, para levar em conta os efeitos de emulsão em uma simulação de escoamento em tubulação.

Vamos substituir o método atual de cálculo da viscosidade da mistura líquida (uma média simples ponderada pelas frações mássicas) por esta equação de emulsão:

$μ=(μ_{w}/δ_{w})[1+1.5μ_{h}δ_{h}(μ_{w}+μ_{h})]$

onde $μ$ é a viscosidade e $δ$ é a fração volumétrica. Os subscritos $w$ e $h$ se referem às fases água e hidrocarboneto, respectivamente.

Abra o editor de substituição de propriedades e digite o seguinte script para a propriedade "OverallLiquid/viscosity":

    # properties are nullable values, so we need to check if they have a value first.
     
    viscobj = matstr.GetPhase('OverallLiquid').Properties.viscosity
     
    if (viscobj <> None):
     
        currval = viscobj
         
        # write current value to the flowsheet (Pa.s)
        flowsheet.WriteMessage('current liquid mixture viscosity value (Pa.s): ' + str(currval))
         
        # get viscosity of the liquid hydrocarbon phase
        mu_h = matstr.GetPhase('Liquid1').Properties.viscosity
         
        # get viscosity of the liquid water phase
        mu_w = matstr.GetPhase('Liquid2').Properties.viscosity
     
        # get volumetric flow of the liquid hydrocarbon phase
        vflow_h = matstr.GetPhase('Liquid1').Properties.volumetric_flow
     
        # get volumetric flow of the liquid water phase
        vflow_w = matstr.GetPhase('Liquid2').Properties.volumetric_flow
     
        # calculate volumetric fraction of the liquid hydrocarbon phase
        vf_h = matstr.GetPhase('Liquid1').Properties.volumetric_flow / (vflow_h + vflow_w)
     
        # calculate volumetric fraction of the liquid water phase
        vf_w = matstr.GetPhase('Liquid2').Properties.volumetric_flow / (vflow_h + vflow_w)
     
        # update liquid mixture viscosity with the result from emulsion equation (Pa.s)
        propval = (mu_w/vf_w)*(1.0+1.5*mu_h*vf_h/(mu_w+mu_h))
     
        flowsheet.WriteMessage('updated liquid mixture (emulsion) viscosity value (Pa.s): ' + str(propval))
     
    else:
     
        propval = 0.0




![](images/screens64/Propovrr4.jpg)



Execute a simulação novamente e armazene os resultados. Você pode ver o efeito da viscosidade atualizada no perfil de pressão da tubulação:




![](images/screens64/Propovrr5.jpg)



