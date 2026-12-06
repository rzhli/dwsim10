# Qué se convierte

#### Operaciones unitarias

Las tablas listan las unidades de cada simulador que tienen un equivalente definido. Cualquier otra unidad se convierte en un marcador de posición.

###### Aspen Plus







| **Bloque de Aspen Plus** | **Objeto de DWSIM** |
|:---|:---|
| Mixer, FSplit | Mezclador, divisor |
| Heater | Calentador o enfriador. Dos heaters unidos por una corriente de calor se convierten en un intercambiador de calor (*Heat Exchanger*). |
| Flash2, Flash3 | Recipiente separador (*Separator Vessel*) |
| Valve, Pump, Compr | Válvula, bomba, compresor o expansor |
| HeatX | Intercambiador de calor |
| RadFrac | Columna de destilación (*Distillation Column*) o columna de absorción (*Absorption Column*) |
| RStoic | Reactor de conversión (*Conversion Reactor*) |
| RYield | Reactor de conversión, con las reacciones escritas manualmente: el bloque da rendimientos y no estequiometría |
| REquil | Reactor de equilibrio (*Equilibrium Reactor*) |
| RGibbs | Reactor de Gibbs (*Gibbs Reactor*) |
| RPlug, RCSTR | PFR, CSTR, con cinética de ley de potencia |
| Sep | Separador de compuestos (*Compound Separator*) |



###### Aspen HYSYS







| **Operación de HYSYS** | **Objeto de DWSIM** |
|:---|:---|
| Mixer, Tee | Mezclador, Divisor |
| Valve, Pump, Compressor, Expander | el mismo objeto |
| Cooler, Heater, Heat Exchanger | Enfriador, Calentador, Intercambiador de calor |
| Separator, 3-Phase Separator, Tank | Recipiente separador |
| Conversion, Equilibrium and Gibbs Reactor | el mismo reactor, con las reacciones de su conjunto |
| Plug Flow Reactor, CSTR | PFR, CSTR, con su tamaño |
| Component Splitter | Separador de compuestos |
| Distillation, Absorber, Reboiled and Refluxed Absorber | Columna de destilación o Columna de absorción |
| Recycle | un bloque Reciclo de DWSIM, en la misma corriente |
| Sub-flowsheet (template) | sus unidades, llevadas al diagrama de flujo principal |



###### AVEVA Process Simulation







| **Modelo de AVEVA** | **Objeto de DWSIM** |
|:---|:---|
| Source, Sink | las propias corrientes de alimentación y de producto |
| Mix, Split, Header | Mezclador, Divisor |
| Valve, Pump, Compressor, Expander, Turbine, Pipe | Válvula, Bomba, Compresor, Expansor |
| HX, HXU, HXTR | Calentador, Enfriador o Intercambiador de calor |
| Drum, Separator | Recipiente separador |
| CompSplit | Separador de compuestos |
| Column | Columna de destilación o Columna de absorción |
| CNVR, EQR, GMR | Reactor de conversión, de equilibrio y de Gibbs |
| PFR, CSTR | PFR, CSTR, con su tamaño |



###### COCO







| **Unidad de COCO** | **Objeto de DWSIM** |
|:---|:---|
| Mixer, Splitter, Heater/Cooler, Flash, Valve, Pump, Compressor, Expander, Heat Exchanger, Compound Splitter | el mismo objeto |
| Fixed Conversion Reactor, Gibbs Reactor, PFR, CSTR | el mismo reactor |
| ChemSep column | Columna de destilación o Columna de absorción |
| Flowsheet unit operation | sus unidades, llevadas al diagrama de flujo principal |



###### CHEMCAD







| **Unidad de CHEMCAD** | **Objeto de DWSIM** |
|:---|:---|
| Mixer (MIXE), Divider (DIVI) | Mezclador, Divisor |
| Flash (FLAS) | Recipiente separador |
| Valve (VALV), Pump (PUMP) | el mismo objeto |
| Compressor (COMP), Expander (EXPN) | Compresor o Expansor |
| Heat Exchanger (HTXR) | Calentador, Enfriador o Intercambiador de calor |
| Fired Heater (FIRE) | Calentador |
| SCDS and Tower (TOWR) columns | Columna de destilación o Columna de absorción |
| Equilibrium Reactor (EREA) | Reactor de conversión o Reactor de equilibrio |
| Gibbs Reactor (GIBS) | Reactor de Gibbs |



Una simulación de CHEMCAD se guarda con sus resultados, por lo que las corrientes del diagrama de flujo importado se comparan con ellos. Los controladores y las referencias de corrientes se listan como no convertidos.

###### PRO/II







| **Unidad de PRO/II** | **Objeto de DWSIM** |
|:---|:---|
| Mixer, Splitter | Mezclador, Divisor |
| Flash | Recipiente separador |
| Valve, Pump, Compressor, Expander | el mismo objeto |
| HX | Calentador, Enfriador o Intercambiador de calor |
| Column | Columna de destilación o Columna de absorción |



#### Paquetes de propiedades

El método de propiedades del origen se traduce al paquete de DWSIM que le corresponde. Peng-Robinson, Soave-Redlich-Kwong, NRTL, UNIQUAC, Wilson, UNIFAC, Chao-Seader, Grayson-Streed y las tablas de vapor van al paquete del mismo nombre. Una variante de un método (una función alfa modificada, una regla de mezcla propia, un modelo distinto de la fase vapor) va al paquete estándar y se marca como aproximada. Los paquetes de aminas y de gases ácidos van al paquete Captura de CO2 (*CO2 Capture*), los métodos de agua ácida a Agua ácida (*Sour Water*), los paquetes de glicol a Glicol (NRTL) y los métodos de electrolitos a NRTL de electrolitos (*Electrolyte NRTL*). Estos paquetes requieren el nivel de membresía que los incluye.

Los parámetros de interacción no se importan: DWSIM usa los valores de sus propias bases de datos, y la página Construir (*Build*) indica cuántos parámetros tenía el archivo de origen. Después de la importación, revise los parámetros binarios de los pares que importan para el proceso.

#### Operaciones lógicas

Las especificaciones de diseño, las calculadoras, las hojas de cálculo, las operaciones set y adjust y los controladores se listan en la página Unidades (*Units*) como no convertidos, junto con lo que cada uno hace en el origen. El valor que encontró una de esas operaciones suele estar ya en el archivo, como la especificación de la unidad sobre la que actúa, por lo que el diagrama de flujo importado se resuelve en el mismo punto. Para que DWSIM siga un cambio como lo hace el origen, agregue un Ajuste, un bloque de Especificación o un script después de la importación.

