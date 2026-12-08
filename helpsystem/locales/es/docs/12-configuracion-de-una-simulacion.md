# Configuración de una simulación

Para ejecutar una simulación/diagrama de flujo, debe agregar algunos compuestos, configurar un paquete de propiedades, agregar objetos al diagrama de flujo y conectarlos entre sí siguiendo el flujo del proceso.

Las dos primeras tareas se realizan en uno de dos lugares. El asistente **Nueva simulación** (*New Simulation*) las recorre en orden cuando se crea una simulación, y la ventana **Configuración de la simulación** (*Simulation Settings*), que se abre desde Editar \> Configuración de la simulación (*Edit \> Simulation Settings*) o con Alt+M, contiene los mismos ajustes de forma permanente y es donde se cambian después. El asistente completa la simulación cuando usted hace clic en Finalizar (*Finish*), y Cancelar (*Cancel*) deshace lo que hizo. La ventana Configuración de la simulación no tiene un botón Aceptar: cada cambio que se hace en ella se escribe en la simulación en cuanto se realiza.

Los pasos del asistente se enumeran en su lado izquierdo: Punto de partida (*Starting Point*), Proceso (*Process*) (cuando usted parte de un proceso del catálogo), Compuestos (*Compounds*), Reacciones (*Reactions*) (cuando DWSIM encuentra reacciones entre los compuestos), Paquete de propiedades (*Property Package*) y Unidades y opciones (*Units and Options*). La ventana Configuración de la simulación presenta el mismo contenido como pestañas: Compuestos, Termodinámica (*Thermodynamics*), Reacciones, Balances de masa y energía (*Mass and Energy Balances*), Sistema de unidades (*System of Units*), Comportamiento (*Behavior*), Propiedades de los objetos (*Object Properties*) y Detalles (*Details*).

#### Proceso {#sec:process-catalog}

El paso **Proceso** (*Process*) permite que DWSIM configure la simulación para un proceso típico. Aparece cuando usted elige **Un proceso del catálogo** (*A Process of the Catalog*) en el paso Punto de partida (*Starting Point*). Con **Simulación en blanco** (*Blank Simulation*), usted mismo elige los compuestos, el paquete de propiedades y las reacciones en los pasos siguientes.

Para usarlo, elija una industria en la lista que está encima de los procesos (o mantenga **Todas las industrias** (*All industries*)) y un proceso en la lista. El cuadro de búsqueda encuentra un proceso por su nombre, su descripción, sus compuestos o su industria. El panel de la derecha describe el proceso y enumera sus compuestos, su paquete de propiedades, sus reacciones, su sistema de unidades y su diagrama de flujo inicial. Si un proceso necesita una operación unitaria o un paquete de propiedades de Patreon, muestra la misma insignia de nivel (L1, L2 o L3) que la paleta de objetos.

Cuando sale del paso, DWSIM agrega a la simulación los compuestos, el paquete de propiedades y las reacciones del proceso, define su sistema de unidades y registra el tipo de proceso y los compuestos clave en los metadatos de la simulación. Los pasos siguientes muestran lo que se agregó, y puede cambiar cualquier parte de ello. Si vuelve atrás y elige otro proceso, se quita de nuevo lo que había agregado el primero, y si hace clic en Cancelar, se quita todo.

Debajo de la lista, **Al hacer clic en Finalizar** (*When you click Finish*) elige lo que ocurre al final del asistente:

- **Dejar el diagrama de flujo vacío (*Leave the flowsheet empty*):** El asistente no agrega ningún objeto al diagrama de flujo. Es la opción predeterminada para un proceso que no tiene un diagrama de flujo inicial.

- **Construir el diagrama de flujo inicial (*Build the starting flowsheet*):** El asistente agrega las corrientes de alimentación, las operaciones unitarias principales y sus conexiones, con especificaciones que permiten que el diagrama de flujo se resuelva tal como está, y los organiza en el diagrama. Es la opción predeterminada para un proceso que tiene un diagrama de flujo inicial. Las composiciones de las alimentaciones y las especificaciones son solo un punto de partida: compárelas con su propio proceso antes de usar los resultados.

- **Pedírselo al asistente de IA (*Ask the AI Assistant for it*):** El asistente envía el proceso al Asistente de DWSIM (*DWSIM Assistant*), que construye un diagrama de flujo inicial. Esta opción aparece cuando el Asistente está instalado.

Algunos procesos, como la planta de celulosa kraft o la refinería de alúmina Bayer, solo se ofrecen como simulaciones listas. El panel de un proceso así lo indica, y sus simulaciones están en la página Ejemplos y casos (*Examples and Cases*) de la pantalla de bienvenida.

Los procesos provienen de archivos de catálogo integrados en DWSIM. Puede agregar procesos propios, o reemplazar uno integrado con el mismo id, si coloca archivos de catálogo (JSON) en la carpeta Process Catalog de DWSIM Application Data, dentro de su carpeta Documentos.



<a id="fig:newsim-process-cp"></a>
![<span id="fig:newsim-process-cp" data-label="fig:newsim-process-cp"></span>El paso Proceso (<em>Process</em>) del asistente Nueva simulación (<em>New Simulation</em>).](images/screens111/newsim_process_cp.png)

*Figura 1: <span id="fig:newsim-process-cp" data-label="fig:newsim-process-cp"></span>El paso Proceso (<em>Process</em>) del asistente Nueva simulación (<em>New Simulation</em>).*



#### Componentes/Compuestos

DWSIM necesita dos informaciones esenciales para iniciar correctamente una simulación. La primera se refiere a los componentes (o compuestos) disponibles.

La lista de compuestos es el paso **Compuestos** (*Compounds*) del asistente y la pestaña **Compuestos** de la ventana Configuración de la simulación (*Simulation Settings*). Para agregar un compuesto a la simulación, búsquelo con el cuadro de búsqueda y márquelo en la lista. Para quitar un compuesto agregado, desmárquelo.

Los compuestos que no están en las bases de datos incluidas con DWSIM se pueden crear o importar con las herramientas del menú **Herramientas** (*Tools*), que se describen más adelante en esta parte.



<a id="fig:newsim-compounds-cp"></a>
![<span id="fig:newsim-compounds-cp" data-label="fig:newsim-compounds-cp"></span>El paso Compuestos (<em>Compounds</em>) del asistente Nueva simulación (<em>New Simulation</em>).](images/screens111/newsim_compounds_cp.png)

*Figura 2: <span id="fig:newsim-compounds-cp" data-label="fig:newsim-compounds-cp"></span>El paso Compuestos (<em>Compounds</em>) del asistente Nueva simulación (<em>New Simulation</em>).*



#### Paquetes de propiedades

El paquete de propiedades consiste en un conjunto de métodos y modelos para el cálculo de las propiedades físicas y químicas de las corrientes de materia de la simulación. Se compone de un modelo termodinámico - una ecuación de estado o un modelo híbrido - y de métodos para el cálculo de propiedades, como la tensión superficial de la fase líquida.



<a id="fig:newsim-package-cp"></a>
![<span id="fig:newsim-package-cp" data-label="fig:newsim-package-cp"></span>El paso Paquete de propiedades (<em>Property Package</em>) del asistente Nueva simulación (<em>New Simulation</em>).](images/screens111/newsim_package_cp.png)

*Figura 3: <span id="fig:newsim-package-cp" data-label="fig:newsim-package-cp"></span>El paso Paquete de propiedades (<em>Property Package</em>) del asistente Nueva simulación (<em>New Simulation</em>).*



Los paquetes de propiedades se agregan en el paso **Paquete de propiedades** (*Property Package*) del asistente y en la pestaña **Termodinámica** (*Thermodynamics*) de la ventana Configuración de la simulación (*Simulation Settings*). En el asistente, un clic en un paquete recomendado o una elección en la lista agrega una copia de él a la simulación, y en la pestaña Termodinámica, una elección en el cuadro combinado hace lo mismo. El mismo paquete se puede agregar más de una vez, con ajustes diferentes cada vez.

Los paquetes agregados se enumeran debajo en una tabla, donde se puede editar el nombre y cada uno se puede inspeccionar, copiar o quitar.**Configurar** (*Configure*) abre el editor del paquete de propiedades, cuyas pestañas son:

- **Parámetros de interacción** (*Interaction Parameters*) - los parámetros binarios del modelo, que solo se muestran para los paquetes que los usan. Los pares que faltan se pueden estimar o ajustar por regresión a partir de datos experimentales.

- **Cálculos de equilibrio** (*Equilibrium Calculations*) - el método numérico que se usa para los cálculos de equilibrio de fases (Nested Loops, Inside-Out o Gibbs Minimization), el tipo de equilibrio que se debe forzar, el procedimiento a prueba de fallos y las tolerancias de convergencia.

- **Cálculos de propiedades** (*Property Calculations*) - la correlación que se usa para cada propiedad física.

- **Configuración de electrolitos** (*Electrolyte Settings*) - el conjunto de reacciones y la configuración del solver de los paquetes de electrolitos, que solo se muestra para ellos.

- **Configuración avanzada** (*Advanced Settings*) - los compuestos forzados a la fase sólida y las sustituciones de propiedades que se describen en el capítulo de scripts de Python.



<a id="fig:Viewing-Property-Packages"></a>
![<span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Paquetes de propiedades agregados en la pestaña Termodinámica (<em>Thermodynamics</em>) de la ventana Configuración de la simulación (<em>Simulation Settings</em>).](images/screens102/Captura de tela 2026-08-21 101745.png)

*Figura 4: <span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Paquetes de propiedades agregados en la pestaña Termodinámica (<em>Thermodynamics</em>) de la ventana Configuración de la simulación (<em>Simulation Settings</em>).*






![El editor del paquete de propiedades.](images/screens102/Captura de tela 2026-08-21 101759.png)

*El editor del paquete de propiedades.*



###### Varios paquetes de propiedades

DWSIM permite agregar varios paquetes de propiedades a una misma simulación (Figura [4](#fig:Viewing-Property-Packages)), y estos se pueden asociar a cada operación unitaria y a cada corriente de materia de forma individual.

###### Omitir el cálculo de equilibrio en corrientes bien definidas

Indica al solver del diagrama de flujo que evite repetir trabajo y omita los cálculos de equilibrio en las corrientes de materia conectadas a puertos específicos, como las salidas de los separadores y de las columnas de destilación.

###### Force Material Stream Phase

Puede sustituir la fase de equilibrio de **todas** las corrientes de materia del diagrama de flujo si asigna a esta propiedad el valor deseado (*Vapor*, *Líquido* o *Sólido*. El valor predeterminado es *No forzar* (*Do Not Force*).

Cuando esta propiedad tiene uno de los nombres de fase (*Vapor*, *Líquido* o *Sólido*), se omite el cálculo de equilibrio de todas las corrientes de materia y todos los compuestos se colocan en la fase seleccionada, con la misma composición que la mezcla.

#### Sistemas de unidades

En DWSIM hay tres sistemas de unidades básicos: **Sistema SI** (*SI System*) (seleccionado de forma predeterminada), **Sistema CGS** (*CGS System*) y **Sistema inglés (imperial)**. El sistema de unidades en uso se selecciona en la pestaña **Sistema de unidades** (*System of Units*) de la ventana Configuración de la simulación (*Simulation Settings*), que también enumera la unidad elegida para cada magnitud.




![La pestaña Sistema de unidades (<em>System of Units</em>) de la ventana Configuración de la simulación (<em>Simulation Settings</em>).](images/screens102/Captura de tela 2026-08-21 101814.png)

*La pestaña Sistema de unidades (<em>System of Units</em>) de la ventana Configuración de la simulación (<em>Simulation Settings</em>).*



También puede crear un sistema de unidades personalizado desde **Herramientas \> Sistemas de unidades** (*Tools \> Systems of Units*). Un conjunto nuevo comienza como copia de uno existente, y después se asigna a cada magnitud la unidad que desee. Conviene recordar que el sistema de unidades se puede cambiar en cualquier momento durante la simulación - todos los valores en pantalla se convierten inmediatamente.




![Creación de un nuevo sistema de unidades (<em>System of Units</em>).](images/screens102/Captura de tela 2026-08-21 101826.png)

*Creación de un nuevo sistema de unidades (<em>System of Units</em>).*



