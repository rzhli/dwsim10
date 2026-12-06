# O que é convertido

#### Operações unitárias

As tabelas listam as unidades de cada simulador que têm um equivalente definido. Todo o resto se torna um marcador de posição.

###### Aspen Plus







| **Bloco do Aspen Plus** | **Objeto do DWSIM** |
|:---|:---|
| Mixer, FSplit | Misturador (*Mixer*), Divisor (*Splitter*) |
| Heater | Aquecedor (*Heater*) ou Resfriador (*Cooler*). Dois aquecedores unidos por uma corrente de calor se tornam um Trocador de Calor (*Heat Exchanger*). |
| Flash2, Flash3 | Vaso Separador (*Separator Vessel*) |
| Valve, Pump, Compr | Válvula (*Valve*), Bomba (*Pump*), Compressor ou Expansor (*Expander*) |
| HeatX | Trocador de Calor |
| RadFrac | Coluna de Destilação (*Distillation Column*) ou Coluna de Absorção (*Absorption Column*) |
| RStoic | Reator de Conversão (*Conversion Reactor*) |
| RYield | Reator de Conversão, com as reações a serem escritas manualmente, porque o bloco fornece rendimentos e não fornece estequiometria |
| REquil | Reator de Equilíbrio (*Equilibrium Reactor*) |
| RGibbs | Reator de Gibbs (*Gibbs Reactor*) |
| RPlug, RCSTR | PFR, CSTR, com cinética de lei de potência |
| Sep | Separador de Componentes (*Compound Separator*) |



###### Aspen HYSYS







| **Operação do HYSYS** | **Objeto do DWSIM** |
|:---|:---|
| Mixer, Tee | Misturador, Divisor |
| Valve, Pump, Compressor, Expander | o mesmo objeto |
| Cooler, Heater, Heat Exchanger | Resfriador, Aquecedor, Trocador de Calor |
| Separator, 3-Phase Separator, Tank | Vaso Separador |
| Conversion, Equilibrium and Gibbs Reactor | o mesmo reator, com as reações de seu conjunto |
| Plug Flow Reactor, CSTR | PFR, CSTR, com seu tamanho |
| Component Splitter | Separador de Componentes |
| Distillation, Absorber, Reboiled and Refluxed Absorber | Coluna de Destilação ou Coluna de Absorção |
| Recycle | um bloco de Reciclo do DWSIM, na mesma corrente |
| Sub-flowsheet (template) | suas unidades, trazidas para o fluxograma principal |



###### AVEVA Process Simulation







| **Modelo do AVEVA** | **Objeto do DWSIM** |
|:---|:---|
| Source, Sink | as próprias correntes de alimentação e de produto |
| Mix, Split, Header | Misturador, Divisor |
| Valve, Pump, Compressor, Expander, Turbine, Pipe | Válvula, Bomba, Compressor, Expansor |
| HX, HXU, HXTR | Aquecedor, Resfriador ou Trocador de Calor |
| Drum, Separator | Vaso Separador |
| CompSplit | Separador de Componentes |
| Column | Coluna de Destilação ou Coluna de Absorção |
| CNVR, EQR, GMR | Reator de Conversão, Reator de Equilíbrio e Reator de Gibbs |
| PFR, CSTR | PFR, CSTR, com seu tamanho |



###### COCO







| **Unidade do COCO** | **Objeto do DWSIM** |
|:---|:---|
| Mixer, Splitter, Heater/Cooler, Flash, Valve, Pump, Compressor, Expander, Heat Exchanger, Compound Splitter | o mesmo objeto |
| Fixed Conversion Reactor, Gibbs Reactor, PFR, CSTR | o mesmo reator |
| ChemSep column | Coluna de Destilação ou Coluna de Absorção |
| Flowsheet unit operation | suas unidades, trazidas para o fluxograma principal |



###### CHEMCAD







| **Unidade do CHEMCAD** | **Objeto do DWSIM** |
|:---|:---|
| Mixer (MIXE), Divider (DIVI) | Misturador, Divisor |
| Flash (FLAS) | Vaso Separador |
| Valve (VALV), Pump (PUMP) | o mesmo objeto |
| Compressor (COMP), Expander (EXPN) | Compressor ou Expansor |
| Heat Exchanger (HTXR) | Aquecedor, Resfriador ou Trocador de Calor |
| Fired Heater (FIRE) | Aquecedor |
| Colunas SCDS e Tower (TOWR) | Coluna de Destilação ou Coluna de Absorção |
| Equilibrium Reactor (EREA) | Reator de Conversão ou Reator de Equilíbrio |
| Gibbs Reactor (GIBS) | Reator de Gibbs |



Uma simulação do CHEMCAD é salva com seus resultados, portanto as correntes do fluxograma importado são comparadas com eles. Os controladores e as referências de correntes são listados como não convertidos.

###### PRO/II







| **Unidade do PRO/II** | **Objeto do DWSIM** |
|:---|:---|
| Mixer, Splitter | Misturador, Divisor |
| Flash | Vaso Separador |
| Valve, Pump, Compressor, Expander | o mesmo objeto |
| HX | Aquecedor, Resfriador ou Trocador de Calor |
| Column | Coluna de Destilação ou Coluna de Absorção |



#### Pacotes de propriedades

O método de propriedades da origem é traduzido para o pacote do DWSIM que o representa. Peng-Robinson, Soave-Redlich-Kwong, NRTL, UNIQUAC, Wilson, UNIFAC, Chao-Seader, Grayson-Streed e as tabelas de vapor vão para o pacote de mesmo nome. Uma variante de um método (uma função alfa modificada, uma regra de mistura própria, um modelo diferente para a fase vapor) vai para o pacote padrão e é marcada como aproximada. Os pacotes de aminas e de gases ácidos vão para o pacote CO2 Capture, os métodos de água ácida para Água Ácida (*Sour Water*), os pacotes de glicol para Glicol (NRTL) (*Glycol (NRTL)*) e os métodos de eletrólitos para NRTL para Eletrólitos (*Electrolyte NRTL*). Esses pacotes exigem o nível de assinatura que os inclui.

Os parâmetros de interação são deixados de fora: o DWSIM usa os valores de seus próprios bancos de dados, e a página Build diz quantos parâmetros o arquivo de origem tinha. Após a importação, verifique os parâmetros binários dos pares que importam para o processo.

#### Operações lógicas

As especificações de projeto, as calculadoras, as planilhas, as operações set e adjust e os controladores são listados na página Unidades (*Units*) como não convertidos, com o que cada um faz na origem. O valor que essa operação encontrou geralmente já está no arquivo, como a especificação da unidade sobre a qual ela atua, portanto o fluxograma importado é resolvido no mesmo ponto. Para que o DWSIM acompanhe uma mudança da mesma forma que a origem, adicione um Ajuste (*Adjust*), um Bloco de Especificação (*Specification block*) ou um script após a importação.

