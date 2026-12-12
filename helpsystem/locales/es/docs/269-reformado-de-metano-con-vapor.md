# Reformado de metano con vapor

#### Introducción

Este tutorial se basa en el documento titulado ”Simulation of a Methane Steam Reforming Reactor”, que se puede encontrar [here](http://www.chem.mtu.edu/~jmkeith/fuel_cell_curriculum/kinetics/module8/ALL.doc).

Muestra cómo construir un modelo de simulación que predice la conversión de metano y el rendimiento de hidrógeno en un reactor catalítico de reformado con vapor.

#### Antecedentes

El gas natural se usa ampliamente como fuente de hidrógeno para celdas de combustible y para aplicaciones industriales, gracias a la infraestructura de distribución existente. En el reformado con vapor, el gas natural (principalmente metano) reacciona con vapor de agua sobre un catalizador para producir un gas de síntesis (syngas) rico en hidrógeno y monóxido de carbono, con dióxido de carbono como subproducto. En la corriente reformada suele haber un exceso de vapor que no reaccionó.

La reacción de reformado con vapor es:

CH4 + H2O ↔ 3 H2 + CO (1)

En el reformador con vapor también tiene lugar la reacción de desplazamiento de agua-gas:

CO + H2O ↔ H2 + CO2 (2)

Si se suman las reacciones de reformado con vapor y de desplazamiento de agua-gas, se obtiene la reacción global:

CH4 + 2 H2O ↔ 4 H2 + CO2 (3)

Las constantes de equilibrio se pueden expresar en función de las presiones parciales (en atm) y de la temperatura en kelvin. El subíndice de las constantes de equilibrio siguientes se refiere al número de ecuación dado arriba:

<span class="image placeholder" original-image-src="screens58/eq1.png" original-image-title="" width="40%">image</span>

En el reactor, el metano (CH4) y el agua (H2O) se alimentan como reactivos, y se producen dióxido de carbono (CO2), monóxido de carbono (CO) e hidrógeno (H2) sobre un catalizador de níquel con soporte de alúmina.

En los experimentos de laboratorio, también puede estar presente un gas inerte que no reacciona, como el helio (He). En su forma más general, las ecuaciones de conservación de cada una de estas especies se dan a continuación, donde ***Fi*** denota el caudal molar de la especie i en mol/h, ***W*** denota el peso del catalizador en g, y ***Ri*** denota la velocidad de reacción de la ecuación i en unidades de mol/(g-h):

<span class="image placeholder" original-image-src="screens58/eq2.png" original-image-title="" width="50%">image</span>

Las velocidades de reacción están dadas por:

<span class="image placeholder" original-image-src="screens58/eq3.png" original-image-title="" width="50%">image</span>

Además, los coeficientes de las ecuaciones anteriores están dados por las relaciones de Arrhenius:

<span class="image placeholder" original-image-src="screens58/eq4.png" original-image-title="" width="40%">image</span>

Observe que, en las expresiones anteriores, R = 8.314 J/(mol-K) es la constante de los gases.

#### Planteamiento del problema

Considere una alimentación de 10000 mol/h de CH4, 10000 mol/h de H2O y 100 mol/h de H2 a un reactor de reformado con vapor que opera a 1000 K y a una presión de alimentación de 1 atm. Determine la conversión global de metano en función del peso de catalizador hasta 382 g.

La conversión global de metano que se encuentra en la referencia original es igual a **76%**. Intentaremos obtener el mismo resultado en DWSIM.

#### Modelo de DWSIM (interfaz clásica)

1.  Cree una Nueva simulación en estado estacionario (*New Steady-State Simulation*). Haga clic en Cancelar (*Cancel*) en el asistente Nueva simulación (*New Simulation*).

    > 
    >
    > | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Recuerde* **Guardar <span class="sans-serif"></span>(Save**) la simulación al final de cada paso.</span> |
    > |:---|:--:|

2.  Vaya a **Editar** \> **Configuración de la simulación** \> **Compuestos** (*Edit \> Simulation Settings \> Compounds*) y seleccione metano, hidrógeno, agua, monóxido de carbono y dióxido de carbono (*Methane, Hydrogen, Water, Carbon Monoxide, Carbon Dioxide*) para agregar estos compuestos a la simulación. Agregue el metano antes que el agua, porque las expresiones de velocidad de reacción se refieren a los reactivos y a los productos por su posición en la lista de compuestos.

    


![Selección de compuestos](images/screens58/tut1/tut1-1.png)

*Selección de compuestos*



3.  Vaya a la pestaña **Termodinámica** (*Thermodynamics*) y seleccione **Peng-Robinson (PR)** en la lista de paquetes de propiedades; DWSIM lo agrega de inmediato a la simulación, y aparece en **Paquetes de propiedades agregados** (*Added Property Packages*).

    


![Selección del paquete de propiedades](images/screens58/tut1/tut1-2.png)

*Selección del paquete de propiedades*



4.  Vaya a la pestaña **Sistema de unidades** (*System of Units*) y cree un nuevo sistema de unidades con la siguiente configuración:

    


![Nuevo sistema de unidades](images/screens58/tut1/tut1-6.png)

*Nuevo sistema de unidades*



5.  Después de crear este sistema de unidades, selecciónelo en el cuadro combinado Sistema de unidades.

6.  Vaya a **Reacciones** (*Reactions*) y cree tres reacciones de tipo Catalítica heterogénea (*Heterogeneous Catalytic*) con la siguiente configuración (Base (*Basis*): Partial Pressures, Fase (*Phase*): Vapor, Unidades de cantidad (*Amount Units*): atm, Unidades de velocidad (*Rate Units*): kmol/\[kg.h\]; los numeradores se muestran en las figuras). Cada reacción tiene su propio denominador: las variables R1, R2 (reactivos) y P1, P2 (productos) se numeran en el orden de los compuestos en la lista, y si un compuesto no participa en una reacción, no tiene variable, de modo que su término de adsorción se omite. Las figuras cortan los denominadores; escríbalos de la siguiente manera. Overall Reaction: (1+6.65E-4\*exp(38280/8.314/T)\*R1+1.77E+5\*exp(-88680/8.314/T)\*R2/P1+6.12E-9\*exp(82900/8.314/T)\*P1)^2. Steam Reforming: (1+8.23E-5\*exp(70650/8.314/T)\*P2+6.65E-4\*exp(38280/8.314/T)\*R1+1.77E+5\*exp(-88680/8.314/T)\*R2/P1+6.12E-9\*exp(82900/8.314/T)\*P1)^2. Water Gas Shift: **(1+1.77E+5\*exp(-88680/8.314/T)\*R1/P1+6.12E-9\*exp(82900/8.314/T)\*P1+8.23E-5\*exp(70650/8.314/T)\*R2)^2**

    


![Configuración de la reacción global (Overall Reaction)](images/screens58/tut1/tut1-3.png)

*Configuración de la reacción global (Overall Reaction)*



    


![Configuración de la reacción de reformado con vapor (Steam Reforming)](images/screens58/tut1/tut1-4.png)

*Configuración de la reacción de reformado con vapor (Steam Reforming)*



    


![Configuración de la reacción de desplazamiento de agua-gas (Water Gas Shift)](images/screens58/tut1/tut1-5.png)

*Configuración de la reacción de desplazamiento de agua-gas (Water Gas Shift)*



7.  Cierre el panel de configuración y arrastre dos corrientes de materia, una corriente de energía y un PFR al diagrama de flujo (PFD). Conecte las corrientes al PFR como se muestra en la siguiente figura:

    


![Configuración del PFD](images/screens58/tut1/tut1-19.png)

*Configuración del PFD*



8.  Configure la corriente de entrada (MSTR-000) de la siguiente manera: temperatura 726.85 C (1000 K), presión 1.01325 bar (1 atm), y las cantidades de los compuestos en la pestaña Cantidades de los compuestos (*Compound Amounts*), con Base (*Basis*) ajustada en Mole Flows (haga clic en Aceptar cambios, *Accept Changes*):

    


![Configuración de la corriente de entrada](images/screens58/tut1/tut1-9.png)

*Configuración de la corriente de entrada*



9.  Configure el PFR de la siguiente manera. En la pestaña General, ajuste el Modo de cálculo (*Calculation Mode*) en Isotérmico (*Isothermic*). Mantenga los valores predeterminados de la pestaña Dimensiones (*Dimensions*): Volumen reactivo (*Reactive Volume*) de 1 m3 y Longitud de los tubos (*Tube Length*) de 1 m. En la pestaña Información del catalizador (*Catalyst Info*), introduzca una Carga de catalizador (*Catalyst Loading*) de 0.386 kg/m3, un Diámetro de la partícula de catalizador (*Catalyst Particle Diameter*) de 2 mm y una Fracción de huecos del catalizador (*Catalyst Void Fraction*) de 0.4. El peso del catalizador es la Carga de catalizador multiplicada por el Volumen reactivo, 0.386 kg, cercano a los 382 g del planteamiento del problema:

    


![Configuración del PFR](images/screens58/tut1/tut1-7.png)

*Configuración del PFR*



10. **Nota:** cuando crea reacciones nuevas, se agregan automáticamente al **Conjunto de reacciones predeterminado** (*Default Reaction Set*). Cuando agrega reactores nuevos al diagrama de flujo, se configuran automáticamente para usar todas las reacciones admitidas y activas del Conjunto de reacciones predeterminado. Puede crear, editar y eliminar Conjuntos de reacciones (*Reaction Sets*) en cualquier momento, y también puede asociar cada reactor a un conjunto de reacciones distinto.

11. Ejecute la simulación (pulse F5 o haga clic en el botón Resolver (*Solve*) de la barra de herramientas). Espere a que termine el cálculo.

12. Una vez terminado, debería obtener los siguientes resultados (conversión de metano ~ **76.1%**):

    


![Conversión final de metano](images/screens58/tut1/tut1-11.png)

*Conversión final de metano*



13. Cree un nuevo caso de Análisis de sensibilidad para estudiar la influencia de la temperatura sobre la conversión de metano entre 700 y 1000 C. Vaya a **Análisis** \> **Análisis de sensibilidad** (*Flowsheet Analysis \> Sensitivity Analysis*) y haga clic en **New Case**.

14. Configure la Variable independiente (*Independent Variable*) con MSTR-000, Temperatura, Límite inferior (*Lower Limit*) 700, Límite superior (*Upper Limit*) 1000 y 5 puntos, y la variable dependiente (*Dependent Variable*) con PFR-000, Methane: Conversión, de la siguiente manera:

    


![Configuración del caso de análisis de sensibilidad](images/screens58/tut1/tut1-13.png)

*Configuración del caso de análisis de sensibilidad*



15. Vaya a la pestaña Resultados (*Results*) y haga clic en Start Sensitivity Analysis. Espere a que terminen los cálculos.

16. Una vez terminado, haga clic en **Send Data to New Worksheet**.

    


![Resultados del análisis](images/screens58/tut1/tut1-15.png)

*Resultados del análisis*



17. Con el rango de datos seleccionado en la hoja de cálculo, haga clic con el botón derecho sobre él y seleccione **Crear gráfico XY 2D a partir de la selección** (*Create 2D XY Chart from Selection*).

    


![Creación de un gráfico a partir de un rango de la hoja de cálculo](images/screens58/tut1/tut1-17.png)

*Creación de un gráfico a partir de un rango de la hoja de cálculo*



    


![Gráfico creado](images/screens58/tut1/tut1-18.png)

*Gráfico creado*



18. También puede ver el perfil de concentración del PFR con la herramienta de gráficos. Vaya a la pestaña Gráficos (*Charts*) de la ventana del diagrama de flujo y haga clic en **Agregar nuevo gráfico XY 2D** (*Add New 2D XY Chart*); en las propiedades del gráfico, ajuste Data Source en FlowsheetObject y Objeto de origen (*Source Object*) en PFR-000, seleccione *Perfil de concentración* (*Concentration Profile*) como **Chart Type** y haga clic en **Actualizar datos del gráfico (*Update Chart Data*):**

    


![Perfil de concentración del PFR](images/screens58/tut1/tut1-12.png)

*Perfil de concentración del PFR*



