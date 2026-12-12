# Simulación

#### Interfaz de usuario

Cuando usted crea una simulación, con la tarjeta Nueva simulación (*New Simulation*) de la pantalla de bienvenida o con el menú Archivo (*File*), DWSIM abre sobre ella el asistente **Nueva simulación** (Sección [Asistente Nueva simulación](#sec:new-simulation-wizard)). Los ajustes que escribe el asistente quedan en la **ventana de configuración** (Figura [3](#fig:figura-config)), donde puede cambiarlos en cualquier momento. La ventana de configuración tiene las siguientes pestañas:

- ***Compuestos* (Compounds) -** Agregar compuestos a la simulación o quitarlos de ella, y utilidades de fracciones de petróleo (pseudocomponentes).

- ***Base* (Basis) -** Configuración del paquete de propiedades, selección del algoritmo de flash de equilibrio de fases y otros ajustes avanzados del modelo termodinámico.

- ***Sistema* **de unidades** (System of Units) -** Gestión de los sistemas de unidades.

- ***Comportamiento*** (*Behavior*) - Opciones para controlar ciertos comportamientos del entorno del diagrama de flujo.

- ***Propiedades de los objetos*** (*Object Properties*) - Definición de las propiedades de los objetos que se muestran en las tablas flotantes del diagrama de flujo.

- ***Información* (Information) -** Información de la simulación (título, autor y descripción), formato numérico y configuración de la contraseña.

#### Asistente Nueva simulación {#sec:new-simulation-wizard}

El asistente Nueva simulación (*New Simulation*) configura una nueva simulación en unos pocos pasos, que se enumeran en su lado izquierdo (Figura [1](#fig:newsim-start)). Atrás (*Back*) y Siguiente (*Next*) permiten pasar de un paso a otro, y puede hacer clic en un paso que ya visitó para volver a él. Cuando hace clic en **Finalizar** (*Finish*), el asistente completa la simulación. Si hace clic en **Cancelar** (*Cancel*), el asistente deshace lo que hizo, y la simulación queda como estaba antes de que se abriera el asistente. La Interfaz clásica y la Interfaz multiplataforma muestran el mismo asistente, con los mismos pasos.



<a id="fig:newsim-start"></a>
![<span id="fig:newsim-start" data-label="fig:newsim-start"></span>El paso Punto de partida (<em>Starting Point</em>) del asistente Nueva simulación (<em>New Simulation</em>).](images/screens111/newsim_start.png)

*Figura 1: <span id="fig:newsim-start" data-label="fig:newsim-start"></span>El paso Punto de partida (<em>Starting Point</em>) del asistente Nueva simulación (<em>New Simulation</em>).*



Los pasos son los siguientes:

- **Punto de partida (*Starting Point*):** Usted parte de una simulación en blanco, de un proceso del catálogo o de un ejemplo listo. Si elige un ejemplo, el asistente cierra la nueva simulación y la pantalla de bienvenida muestra su página Ejemplos y casos (*Examples and Cases*). Esta opción aparece cuando la nueva simulación es la única abierta. Cuando el Asistente de IA (*AI Assistant*) está instalado, también puede describirle el proceso, y el asistente construye la simulación a partir de su descripción.

- **Proceso (*Process*):** Este paso aparece cuando usted parte de un proceso del catálogo. Usted elige una industria y un proceso, o encuentra el proceso con el cuadro de búsqueda, y el panel de la derecha lo describe y enumera sus compuestos, su paquete de propiedades, sus reacciones, su sistema de unidades y su diagrama de flujo inicial. Debajo de la lista, **Al hacer clic en Finalizar** (*When you click Finish*) elige si el asistente deja el diagrama de flujo vacío, construye el diagrama de flujo inicial del proceso o le pide al Asistente de IA que lo construya. La subsección Proceso de Configuración de una simulación, en la parte de la Interfaz multiplataforma, describe este paso en detalle (Sección [Proceso](12-configuracion-de-una-simulacion.md#sec:process-catalog)).

- **Compuestos (*Compounds*):** Usted marca los compuestos de la simulación. El cuadro de búsqueda encuentra un compuesto por su nombre, su fórmula o su número CAS, y Enter marca el primer resultado. **Mostrar las propiedades** (*Show the Properties*) muestra los datos del compuesto seleccionado. **Agregar desde otras fuentes** (*Add From Other Sources*) agrega compuestos de las bibliotecas Thermo y Chemicals, de fuentes en línea, de un archivo JSON o del índice local de ThermoData, crea fracciones de petróleo y crea un compuesto a partir de grupos UNIFAC. Cuando usted parte de un proceso, sus compuestos ya están marcados.

- **Reacciones (*Reactions*):** Este paso aparece solo cuando DWSIM encuentra reacciones entre los compuestos elegidos en su biblioteca de reacciones de combustión, cinéticas, catalíticas, ácido-base y de precipitación. Usted marca las reacciones que necesita la simulación, y cuando hace clic en Finalizar, el asistente las agrega al conjunto de reacciones predeterminado.

- **Paquete de propiedades (*Property Package*):** El asistente recomienda hasta tres paquetes de propiedades para los compuestos elegidos, cada uno con el motivo de la elección (Figura [2](#fig:newsim-package)), y la lista de abajo tiene todos los demás paquetes. Si hace clic en una recomendación o elige un paquete de la lista, el asistente lo agrega a la tabla de los paquetes de propiedades de la simulación, donde puede cambiarle el nombre, configurarlo o quitarlo. **Fases en el flash** (*Phases in the flash*) define las fases que calcula el flash.

- **Unidades y opciones (*Units and Options*):** Usted elige el sistema de unidades, y puede editarlo o crear uno nuevo. El paso también define cómo se comporta DWSIM mientras usted construye el diagrama de flujo (la edición de un objeto con un doble clic, la resolución inteligente, el flash a prueba de fallos, deshacer y rehacer), el nombre de la simulación y los formatos de número.



<a id="fig:newsim-package"></a>
![<span id="fig:newsim-package" data-label="fig:newsim-package"></span>El paso Paquete de propiedades (<em>Property Package</em>) del asistente Nueva simulación (<em>New Simulation</em>).](images/screens111/newsim_package.png)

*Figura 2: <span id="fig:newsim-package" data-label="fig:newsim-package"></span>El paso Paquete de propiedades (<em>Property Package</em>) del asistente Nueva simulación (<em>New Simulation</em>).*



La recomendación sigue reglas simples sobre los compuestos. Por ejemplo, el agua sola recibe las tablas de vapor, las sales o los iones en agua reciben un paquete de electrolitos, los hidrocarburos con gases ligeros reciben una ecuación de estado cúbica, y los compuestos polares reciben un modelo de coeficientes de actividad. Si un paquete recomendado no está instalado, el asistente lo omite.

Cuando usted hace clic en **Finalizar**, el asistente agrega a la simulación los compuestos, los paquetes de propiedades y las reacciones, define las unidades y las opciones, y construye el diagrama de flujo inicial si usted lo pidió. Después puede cambiar todo lo que define el asistente, en la ventana de configuración.

#### Configuración



<a id="fig:figura-config"></a>
![<span id="fig:figura-config" data-label="fig:figura-config"></span>Ventana de configuración de la simulación.](images/screens84/1.png)

*Figura 3: <span id="fig:figura-config" data-label="fig:figura-config"></span>Ventana de configuración de la simulación.*



La ventana de configuración de la simulación (Figura [3](#fig:figura-config)) es la interfaz donde se encuentran todas las funciones de configuración y personalización de una simulación en DWSIM. En esta ventana, el usuario puede gestionar los componentes de la simulación y el paquete de propiedades (modelo termodinámico), y configurar el entorno de reacciones, el sistema de unidades y el formato numérico, entre otras opciones.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">Se puede acceder a la ventana de configuración de la simulación en cualquier momento mientras haya una simulación abierta en DWSIM. Los cambios realizados en ella tienen efecto inmediato en la simulación.</span> |
> |:---|:--:|

##### Componentes/Compuestos

DWSIM necesita dos informaciones esenciales para iniciar correctamente una simulación. La primera se refiere a los ***componentes*** (o ***compuestos***) disponibles. DWSIM incluye seis bases de datos de compuestos predeterminadas (DWSIM, ChemSep, Biodiesel, CoolProp, ChEDL y Electrolytes), con un total de más de 1500 compuestos disponibles para su simulación.

Para agregar un compuesto a la simulación, selecciónelo en la lista de la izquierda y haga clic en **Agregar \>** (*Add \>*). Para quitar un compuesto agregado, selecciónelo en la lista de la derecha y haga clic en **\< Quitar** (*\< Remove*). Para ver los datos de un compuesto de una de las listas, haga clic en el botón **View Data** correspondiente.

DWSIM también permite importar los datos completos de compuestos desde **Fuentes en línea** (*Online Sources*) o desde **archivos JSON**, con el menú Agregar desde otras fuentes (*Add From Other Sources*) del asistente Nueva simulación (*New Simulation*) o con los botones del panel Configuración de la simulación (*Simulation Settings*). Si logra encontrar un compuesto en estas fuentes con un conjunto mínimo de datos, se puede agregar directamente a la simulación sin hacer nada más.

Los **archivos** **JSON** se exportan desde la utilidad Creador de compuestos (*Compound Creator*) o desde la herramienta Visor de propiedades de compuestos puros (*Pure Compound Property Viewer*).

##### Base

###### Paquetes de propiedades

El paquete de propiedades consiste en un conjunto de métodos y modelos para el cálculo de las propiedades físicas y químicas de las corrientes de materia de la simulación. Se compone de un modelo termodinámico - una ecuación de estado o un modelo híbrido - y de métodos para el cálculo de propiedades, como la tensión superficial de la fase líquida. La figura [4](#fig:figura-PP) muestra la interfaz de configuración del paquete de propiedades.

DWSIM permite agregar varios paquetes de propiedades a una misma simulación. Los paquetes de propiedades se pueden asociar a cualquier operación unitaria y a cualquier corriente de materia de forma individual. Cada paquete de propiedades tiene su propia configuración, aunque dos o más paquetes sean del mismo tipo.



<a id="fig:figura-PP"></a>
![<span id="fig:figura-PP" data-label="fig:figura-PP"></span>Interfaz de configuración del paquete de propiedades.](images/screens100/16.png)

*Figura 4: <span id="fig:figura-PP" data-label="fig:figura-PP"></span>Interfaz de configuración del paquete de propiedades.*



Si el paquete de propiedades seleccionado tiene alguna propiedad editable, el botón "Configurar" (*Configure*) se habilita y el usuario puede hacer clic en él para mostrar la ventana de configuración del paquete de propiedades.



<a id="fig:figura-PP3"></a>
![<span id="fig:figura-PP3" data-label="fig:figura-PP3"></span>Ventana de configuración del paquete de propiedades (1).](images/screens64/ppconfig_new1.png)

*Figura 5: <span id="fig:figura-PP3" data-label="fig:figura-PP3"></span>Ventana de configuración del paquete de propiedades (1).*



###### Opciones de configuración del paquete de propiedades

Algunos paquetes de propiedades tienen opciones de configuración adicionales para que el usuario pueda controlar con más detalle los cálculos termodinámicos. Son las siguientes:

- *Usar la corrección de traslación de volumen de Peneloux (solo EOS PR/SRK) (Use Peneloux Volume Translation correction*)

Esta opción está disponible para los paquetes de propiedades PR y SRK. Permite corregir las densidades calculadas por la EOS mediante un factor de corrección denominado *coeficiente de traslación de volumen*. Esta opción solo tendrá efecto si se selecciona la EOS como método de cálculo de la Densidad del líquido (*Liquid Density*).

- *Ignorar el límite máximo de salinidad (solo paquete de propiedades Agua de mar IAPWS-08) (Ignore maximum salinity limit*)

Ignora el valor máximo de salinidad admitido (0.12 kg/kg) en los cálculos y no muestra advertencias. Use 0 para deshabilitar esta opción y 1 para habilitarla. Si está habilitada, la salinidad calculada se envía directamente a las rutinas de cálculo de propiedades sin más comprobaciones. Si está deshabilitada, se usará el valor máximo de 0.12 cuando la salinidad calculada sea mayor, y se mostrará un mensaje de advertencia en la ventana de registro del diagrama de flujo.

- *Calculate Bubble and Dew points at stream conditions*

Marque esta casilla si desea que DWSIM calcule los puntos de burbuja y de rocío en las condiciones especificadas en cada corriente de materia. Los valores calculados solo se mostrarán si la corriente está en equilibrio líquido-vapor (VLE). Estos cálculos no son precisamente rápidos, así que use esta opción con precaución y solo cuando sea necesario.

###### Configuración del cálculo de flash (equilibrio) del paquete de propiedades



<a id="fig:figura-PP3-1"></a>
![<span id="fig:figura-PP3-1" data-label="fig:figura-PP3-1"></span>Configuración del cálculo de equilibrio (<em>Equilibrium Calculation Settings</em>) del paquete de propiedades.](images/screens84/3.png)

*Figura 6: <span id="fig:figura-PP3-1" data-label="fig:figura-PP3-1"></span>Configuración del cálculo de equilibrio (<em>Equilibrium Calculation Settings</em>) del paquete de propiedades.*



- ***Tipo de cálculo de equilibrio de fases (Phase Equilibria Calculation Type*)**

El tipo de cálculo predeterminado considera una fase vapor y dos fases líquidas. Marque la casilla "Tratar sólidos" (*Handle Solids*) para incluir la fase sólida en el modo de cálculo de equilibrio predeterminado.

Cambie este ajuste a otro valor si el ajuste predeterminado le produce errores de convergencia en la simulación.

- ***Método numérico (Numerical Method*)**

Puede elegir entre tres enfoques diferentes para calcular el equilibrio de fases: Nested Loops (predeterminado), Inside-Out y Gibbs Minimization. Si hay un optimizador externo disponible, puede seleccionarlo en la lista desplegable Solver externo (*External Solver*) para usarlo en el modo Gibbs Minimization.

- ***Procedimiento a prueba de fallos (Fail-Safe Procedure*)**

Seleccione un modo de cálculo a prueba de fallos para el caso en que falle el cálculo principal del equilibrio de fases. Puede seleccionar una de las siguientes opciones:

1.  Rigorous VLE: realiza un cálculo de VLE con el paquete de propiedades seleccionado actualmente.

2.  Ideal VLE: realiza un cálculo de VLE con el paquete de propiedades de la Ley de Raoult.

3.  Do Not Calculate Equilibrium: no realiza ningún cálculo de equilibrio.

4.  Throw error/exception: era el comportamiento predeterminado en las versiones anteriores de DWSIM.

- ***Force Pressure-Enthalpy (PH) Flash calculations***

Si está habilitada, todas las solicitudes de flashes presión-temperatura que hagan las operaciones unitarias se reemplazarán por flashes presión-entalpía.

- ***Validar los resultados del cálculo de flash de equilibrio (Validate Equilibrium Flash Calculation Results*)**

Si está habilitada, DWSIM comprobará la energía de Gibbs de la mezcla antes y después del cálculo de flash de equilibrio. Si la energía de Gibbs *aumenta* después del cálculo (siempre debería *disminuir* cuando hay separación de fases), se mostrará un mensaje de error y se abortará el cálculo del diagrama de flujo.

- ***Aplicar un algoritmo de identificación de fases después de los cálculos de equilibrio (Apply a Phase Identification Algorithm after Equilibrium Calculations*)**

Marque esta opción para aplicar un algoritmo de identificación a cada fase cuando termine el cálculo de equilibrio. Esto puede ser útil para compuestos supercríticos que se comportan como líquidos a altas presiones y temperaturas, o para mezclas especiales que presentan comportamiento LLE a bajas temperaturas y que los algoritmos de flash identifican incorrectamente como VLE.

Visite la wiki de DWSIM para obtener más información sobre el algoritmo de identificación de fases.

###### Sólidos forzados

Use la opción Sólidos forzados (*Forced Solids*) para definir los compuestos que siempre estarán en la fase sólida.

###### Sustituciones de propiedades

Desde la versión 5.1 de DWSIM, puede sustituir las propiedades de fase calculadas mediante scripts de Python. Esto puede ser útil si la propiedad calculada está lejos del valor esperado, o si necesita incluir reglas de mezcla avanzadas al calcular las propiedades de las fases mezcladas.

Para obtener más información, vaya a la página [Overriding Calculated Properties](https://dwsim.inforside.com.br/wiki/index.php?title=Overriding_Calculated_Properties) de la wiki.

###### Guía de selección del paquete de propiedades

La mayoría de los modelos termodinámicos tienen parámetros de interacción binaria que se ajustan a datos experimentales. Compruebe siempre si el modelo termodinámico seleccionado tiene parámetros de interacción para los compuestos de la simulación, cuando sean necesarios. Para ver la lista de parámetros de interacción, abra la ventana de configuración del paquete de propiedades y vaya a la pestaña Parámetros de interacción (*Interaction Parameters*).

Siempre que sea posible, se deben usar datos experimentales para verificar las propiedades predichas, o bien usar esos datos para ajustar modelos termodinámicos adecuados. DWSIM tiene una herramienta para hacer la regresión de datos experimentales y calcular parámetros de interacción binaria para varios modelos termodinámicos.

###### Gases no polares a bajas presiones (\< 10 atm) {#gases-no-polares-a-bajas-presiones-10-atm}

Use el paquete de propiedades de la Ley de Raoult. Este paquete supone que ambas fases (gas y líquido) son ideales.

###### Gases no polares a altas presiones (\> 10 atm) {#gases-no-polares-a-altas-presiones-10-atm}

Use uno de los modelos de ecuación de estado, como Peng-Robinson, Soave-Redlich-Kwong y PRSV2.

###### Gases polares a altas presiones (\> 10 atm) {#gases-polares-a-altas-presiones-10-atm}

Use el paquete de propiedades PRSV2. Compruebe si tiene los parámetros necesarios para su sistema, porque a DWSIM le faltan muchos parámetros de este modelo. Si no los tiene, recurra a un modelo de EOS como PR o SRK.

###### Sistemas con alto contenido de hidrógeno

Puede usar el modelo de Chao-Seader, el de Grayson-Streed o el de Lee-Kesler-Plöcker. El modelo LKP es muy lento, pero puede ser más fiable según el sistema. El modelo LKP es muy sensible a los valores de los parámetros de interacción que se usan. LKP asigna al hidrógeno las constantes críticas efectivas de Gunn, Chueh y Prausnitz, con las que se ajustaron los parámetros de interacción del hidrógeno de su tabla, y estima el parámetro de un par que falta en la tabla cuando un compuesto es un hidrocarburo o una fracción de petróleo y el otro es hidrógeno, un hidrocarburo más ligero, nitrógeno, monóxido de carbono, dióxido de carbono o sulfuro de hidrógeno. Los hidrocarburos cuyas temperaturas críticas están dentro de un factor de 1.3, y todos los demás pares, toman el valor 1. El editor de parámetros muestra las estimaciones, y se conservan los valores de la tabla y los valores introducidos por el usuario.

###### Sistemas de separación de aire / refrigeración {#sistemas-de-separación-de-aire-refrigeración}

Use el paquete de propiedades CoolProp.

###### Simulaciones de vapor de agua/agua

Use el paquete de propiedades Steam Tables.

###### Productos químicos polares

Use uno de los modelos de coeficientes de actividad, como NRTL o UNIQUAC. Si no hay parámetros de interacción disponibles para su sistema, puede recurrir a uno de los modelos de tipo UNIFAC. Se recomienda Modified UNIFAC (NIST).

###### Sistemas sal/agua

Use el paquete de propiedades Seawater.

##### Sistemas de unidades

En DWSIM hay tres sistemas de unidades básicos: ***Sistema SI*** (*SI System*) (seleccionado de forma predeterminada), ***Sistema CGS*** (*CGS System*) y ***Sistema inglés (imperial)***. El sistema de unidades de la simulación se puede ver o modificar en la sección "Sistema de unidades" (*Units System*) de la pestaña "Opciones" (*Options*) de la ventana de configuración de la simulación (Figura [7](#fig:figura-SU)).



<a id="fig:figura-SU"></a>
![<span id="fig:figura-SU" data-label="fig:figura-SU"></span>Interfaz de configuración del sistema de unidades (<em>System of Units</em>).](images/screens84/7.png)

*Figura 7: <span id="fig:figura-SU" data-label="fig:figura-SU"></span>Interfaz de configuración del sistema de unidades (<em>System of Units</em>).*



En esta interfaz hay botones para crear sistemas de unidades personalizados y para guardarlos y cargarlos. Conviene recordar que los sistemas de unidades también se pueden modificar en cualquier momento durante la simulación - los cambios se aplican inmediatamente.

##### Comportamiento

###### Opciones de comportamiento de los objetos del diagrama de flujo

- ***Omitir el cálculo de equilibrio en corrientes bien definidas (Skip Equilibrium Calculation in Well-Defined Streams*)**

Indica al solver del diagrama de flujo que evite el trabajo innecesario y omita los cálculos de equilibrio en las corrientes de materia conectadas a puertos específicos, como las salidas de los separadores y de las columnas de destilación.

- ***Force Material Stream Phase***

Puede sustituir la fase de equilibrio de **todas** las corrientes de materia del diagrama de flujo si asigna a esta propiedad el valor deseado (*Vapor*, *Líquido* o *Sólido*. El valor predeterminado es *No forzar* (*Do Not Force*).

Cuando esta propiedad tiene uno de los nombres de fase (*Vapor*, *Líquido* o *Sólido*), se omite el cálculo de equilibrio de todas las corrientes de materia y todos los compuestos se colocan en la fase seleccionada, con la misma composición que la mezcla.

- ***Forzar el cálculo del objeto aunque los parámetros de entrada no cambien (Force object calculation even when input parameters don’t change*)**

Esta es la función principal del solver inteligente de objetos (*Smart Object Solver*) que se agregó en la versión 8.4. Puede desactivarla si desmarca la casilla correspondiente.

- ***Modo de cálculo de los bloques de especificación (Specification Blocks calculation mode*)**

Puede definir cómo y cuándo se calculan los bloques de especificación en el diagrama de flujo.

###### Formato numérico

- ***Esquema de formato de los valores numéricos (Numerical Values Formatting Scheme):*** seleccione el formato de los números en general.

- ***Esquema de formato de la composición de las corrientes (Stream Composition Formatting Scheme):*** seleccione el formato de las composiciones de las corrientes.

###### General

- ***Habilitar Deshacer/Rehacer (Enable Undo/Redo):*** permite que el diagrama de flujo vuelva rápidamente a un estado anterior.

- ***Incluir los mensajes del diagrama de flujo al guardar el archivo (Include flowsheet messages when saving file):*** con fines de depuración, los mensajes de registro se agregan de forma predeterminada al archivo del diagrama de flujo.



<a id="fig:figura-NF-2"></a>
![<span id="fig:figura-NF-2" data-label="fig:figura-NF-2"></span>Interfaz de configuración del comportamiento.](images/screens86/behavior_86.png)

*Figura 8: <span id="fig:figura-NF-2" data-label="fig:figura-NF-2"></span>Interfaz de configuración del comportamiento.*



##### Información

En el cuadro de grupo "Descripción" (*Description*) se puede editar cierta información sobre la simulación activa (título, autor y descripción). También puede definir una contraseña para impedir que cualquier persona abra la simulación, pero esta función solo funciona con el formato de archivo de simulación XML comprimido (\*.dwxmz).



<a id="fig:figura-NF"></a>
![<span id="fig:figura-NF" data-label="fig:figura-NF"></span>Interfaz de configuración de la información.](images/screens100/04.png)

*Figura 9: <span id="fig:figura-NF" data-label="fig:figura-NF"></span>Interfaz de configuración de la información.*



##### Tablas de propiedades

En la sección "Property Tables" puede definir qué propiedades se mostrarán para cada tipo de objeto cuando pase el ratón sobre los objetos del diagrama de flujo. La lista de propiedades se guarda para cada simulación.



<a id="fig:figura-NF-1"></a>
![<span id="fig:figura-NF-1" data-label="fig:figura-NF-1"></span>Interfaz de configuración de las tablas de propiedades.](images/screens84/8.png)

*Figura 10: <span id="fig:figura-NF-1" data-label="fig:figura-NF-1"></span>Interfaz de configuración de las tablas de propiedades.*





<a id="fig:figura-NF-1-1"></a>
![<span id="fig:figura-NF-1-1" data-label="fig:figura-NF-1-1"></span>Las propiedades seleccionadas en la imagen anterior se muestran en el diagrama de flujo para las corrientes de materia.](images/screens84/9.png)

*Figura 11: <span id="fig:figura-NF-1-1" data-label="fig:figura-NF-1-1"></span>Las propiedades seleccionadas en la imagen anterior se muestran en el diagrama de flujo para las corrientes de materia.*



#### Modelado de procesos (diagramas de flujo)

Después de configurar la simulación, el usuario pasa a la ventana principal de la simulación (Figura [12](#fig:figura-JanelaSImulacao)). En esta ventana se pueden destacar las siguientes áreas:



<a id="fig:figura-JanelaSImulacao"></a>
![<span id="fig:figura-JanelaSImulacao" data-label="fig:figura-JanelaSImulacao"></span>Ventana de simulación de DWSIM.](images/screens88/Captura de tela 2024-07-09 141013.png)

*Figura 12: <span id="fig:figura-JanelaSImulacao" data-label="fig:figura-JanelaSImulacao"></span>Ventana de simulación de DWSIM.*



- ***Barra de menús***: manejo de archivos, disposición de las ventanas, ayuda, configuración de la simulación, controles del solver y botones de deshacer/rehacer.

- Ventana ***Paleta de objetos del diagrama de flujo (Flowsheet Objects Palette)***: muestra los objetos que se pueden agregar arrastrándolos al PFD;

- Ventana ***Lista de objetos del diagrama de flujo (Flowsheet Objects List)***: contiene una lista con búsqueda de los objetos del diagrama de flujo, que incluye accesos directos para editar, renombrar y eliminar elementos;

- Ventana ***Corrientes de materia (Material Streams)***: enumera las corrientes de materia del diagrama de flujo y sus propiedades calculadas;

- Ventana ***Diagrama de flujo (Flowsheet)***: área de construcción y edición del diagrama de flujo del proceso;

- Ventana ***Información (Information)***: información general sobre la simulación activa;

- Ventana ***Hoja de cálculo (Spreadsheet)***: muestra la hoja de cálculo, una utilidad para realizar operaciones matemáticas con los datos que proporcionan los objetos de la simulación actual;

- Ventana ***Gráficos (Charts)***: se usa para crear y ver gráficos a partir de los objetos del diagrama de flujo o de los datos de la hoja de cálculo;

- Ventana ***Administrador de scripts (Script Manager)***: muestra el administrador de scripts, que se puede usar para escribir scripts de Python que automaticen ciertas tareas de la simulación.

Cuando DWSIM se ejecuta en una plataforma Windows, las ventanas de la simulación se pueden reubicar libremente, y la información de su disposición se guarda junto con el resto de los datos de la simulación. Para reubicar una ventana, el usuario debe hacer clic con el botón izquierdo del ratón en la barra superior de la ventana y arrastrarla hasta el lugar deseado. Se muestra en azul una vista previa de cómo quedará la ventana (Figura [13](#fig:figura-posicaojanelas)).



<a id="fig:figura-posicaojanelas"></a>
![<span id="fig:figura-posicaojanelas" data-label="fig:figura-posicaojanelas"></span>Reubicación de ventanas.](images/screens40/000036.png)

*Figura 13: <span id="fig:figura-posicaojanelas" data-label="fig:figura-posicaojanelas"></span>Reubicación de ventanas.*



##### Inserción de objetos en el diagrama de flujo

Para agregar un objeto al diagrama de flujo, puede:

- Usar el elemento de menú **Insertar \> Objeto del diagrama de flujo** (*Insert \> Flowsheet Object*) (atajo de teclado: Ctrl+A):




![Inserción de un objeto en el diagrama de flujo.](images/screens40/000021.png)

*Inserción de un objeto en el diagrama de flujo.*



- Arrastrar un elemento desde la ventana **Paleta de objetos** (*Object Palette*), ubicada en la parte inferior del panel del diagrama de flujo:




![Inserción de un objeto en el diagrama de flujo arrastrándolo desde la ventana Paleta de objetos (<em>Object Palette</em>).](images/screens88/Captura de tela 2024-07-09 141219.png)

*Inserción de un objeto en el diagrama de flujo arrastrándolo desde la ventana Paleta de objetos (<em>Object Palette</em>).*



Los elementos de una simulación (objetos) que se pueden agregar al diagrama de flujo son:

- ***Corriente de materia*** (*Material Stream*): se usa para representar la materia que entra y sale de los límites de la simulación y que pasa por las operaciones unitarias. El usuario debe definir sus condiciones y su composición para que DWSIM calcule sus propiedades en consecuencia;

- ***Corriente de energía*** (*Energy Stream*): se usa para representar la energía que entra y sale de los límites de la simulación y que pasa por las operaciones unitarias;

- ***Mezclador*** (*Mixer*): se usa para mezclar hasta tres corrientes de materia en una sola, y realiza todos los balances de masa y energía;

- ***Mezclador de energía (Energy Mixer):*** mezcla hasta tres corrientes de energía en una sola;

- ***Divisor*** (*Splitter*): operación unitaria de balance de masa - divide una corriente de materia en otras dos o tres corrientes;

- ***Válvula*** (*Valve*): funciona como una caída de presión fija para el proceso, y las propiedades de la corriente de materia de salida se calculan partiendo del principio de que la expansión es un proceso isentálpico;

- ***Tubería*** (*Pipe*): simula un proceso de flujo de fluidos (monofásico o bifásico). La implementación de la tubería en DWSIM ofrece al usuario varias opciones de configuración, incluida la transferencia de calor al ambiente o incluso al suelo en tuberías enterradas. Hay dos correlaciones disponibles para calcular la caída de presión: Beggs & Brill y Lockhart & Martinelli. Ambas se reducen a la ecuación de Darcy en el caso de flujo monofásico;

- ***Bomba*** (*Pump*): se usa para suministrar energía a una corriente líquida en forma de presión. El proceso es isentálpico, y las no idealidades se consideran según la eficiencia de la bomba, que define el usuario;

- ***Tanque*** (*Tank*): en la versión actual de DWSIM, el tanque funciona como una caída de presión fija para el proceso;

- ***Recipiente separador*** (*Separator Vessel*): se usa para separar las fases vapor y líquida de una corriente en otras dos corrientes distintas;

- ***Compresor*** (*Compressor*): se usa para suministrar energía a una corriente de vapor en forma de presión. El proceso ideal es isentrópico (entropía constante), y las no idealidades se consideran según la eficiencia del compresor, que define el usuario;

- ***Expansor*** (*Expander*): el expansor se usa para extraer energía de una corriente de vapor a alta presión. El proceso ideal es isentrópico (entropía constante), y las no idealidades se consideran según la eficiencia del expansor, que define el usuario;

- ***Calentador*** (*Heater*): simula un proceso de calentamiento de una corriente;

- ***Enfriador*** (*Cooler*): simula un proceso de enfriamiento de una corriente;

- ***Reactor de conversión*** (*Conversion Reactor*): simula un reactor en el que ocurren reacciones de conversión;

- ***Reactor de equilibrio*** (*Equilibrium Reactor*): simula un reactor en el que ocurren reacciones de equilibrio;

- ***PFR***: simula un reactor de flujo pistón (PFR);

- ***CSTR***: simula un reactor continuo de tanque agitado (CSTR);

- ***Columna shortcut*** (*Shortcut Column*): simula una columna de destilación simple con resultados aproximados mediante cálculos shortcut;

- ***Columna de destilación*** (*Distillation Column*): simula una columna de destilación con modelos termodinámicos rigurosos;

- ***Columna de absorción*** (*Absorption Column*): simula una columna de absorción con modelos termodinámicos rigurosos;

- ***Absorbedor con reflujo*** (*Refluxed Absorber*): simula una columna de absorción con reflujo con modelos termodinámicos rigurosos;

- ***Placa de orificio (Orifice Plate):*** modelo para simular una placa de orificio, que se usa para medir caudales;

- ***Separador de componentes (Component Separator):*** modelo para simular un proceso genérico de separación de componentes;

- ***Operación unitaria personalizada (Custom Unit Operation):*** un modelo definido por el usuario y basado en scripts de Python;

- ***Operación unitaria CAPE-OPEN (CAPE-OPEN Unit Operation):*** conector externo para agregar operaciones unitarias CAPE-OPEN (CO) en DWSIM;

- ***Operación unitaria de hoja de cálculo (Spreadsheet Unit Operation):*** operación unitaria cuyo modelo se define y se calcula en archivos de hoja de cálculo (XLS/XLSX/ODS);

- ***Separador de sólidos (Solids Separator):*** modelo para simular un proceso genérico de separación de compuestos sólidos;

- ***Filtro continuo de torta (Continuous Cake Filter):*** modelo de filtro continuo de torta para la separación de sólidos;

- ***Aeroenfriador 2 (Air Cooler 2):*** operación unitaria que se usa para enfriar una corriente de materia con aire;

- ***Electrolizador de agua (Water Electrolyzer):*** modelo de electrólisis para generar H2 a partir de agua;

- ***Celda de combustible PEM (PEM Fuel Cell):*** modelo de celda de combustible de membrana de intercambio de protones para generar energía a partir de H2 y O2;

- ***Turbina hidroeléctrica (Hydroelectric Turbine):*** genera energía a partir de una corriente de agua;

- ***Turbina eólica (Wind Turbine):*** genera energía a partir del viento;

- ***Panel solar (Solar Panel):*** genera energía a partir de la energía solar;

- ***Reactor de Gibbs (Reaktoro) (Gibbs Reactor (Reaktoro)):*** reactor químico de uso general basado en Reaktoro.

Además, en DWSIM están disponibles las siguientes operaciones lógicas:

- ***Controller:*** se usa para hacer que una variable sea igual a un valor definido por el usuario, modificando el valor de otra variable (independiente);

- ***Especificación*** (*Specification*): se usa para hacer que una variable sea igual a un valor que es función de otra variable, de otra corriente;

- ***Reciclo*** (*Recycle*): se usa para mezclar material de aguas abajo con material de aguas arriba en un diagrama de flujo,

- ***Reciclo de energía*** (*Energy Recycle*): se usa para mezclar energía de aguas abajo con energía de aguas arriba en un diagrama de flujo.

- ***Cuadro de entrada (Input Box):*** se usa para cambiar rápidamente una propiedad de un objeto;

- ***Interruptor (Switch):*** se usa para alternar el valor de una propiedad de un objeto entre dos valores;

La Figura [14](#fig:figura-matno-fluxog) muestra una corriente de materia agregada al diagrama de flujo mediante uno de los métodos descritos anteriormente. Se puede observar que la corriente está seleccionada y que su editor de propiedades se muestra como un panel en la parte izquierda de la ventana principal.



<a id="fig:figura-matno-fluxog"></a>
![<span id="fig:figura-matno-fluxog" data-label="fig:figura-matno-fluxog"></span>Una corriente de materia en el diagrama de flujo.](images/screens58/cui_msonfs.png)

*Figura 14: <span id="fig:figura-matno-fluxog" data-label="fig:figura-matno-fluxog"></span>Una corriente de materia en el diagrama de flujo.*



###### *Conexión de objetos* {#conexión-de-objetos-.unnumbered}

Las corrientes de materia representan la masa que fluye entre las operaciones unitarias. Hay dos formas diferentes de conectar una corriente de materia a una operación unitaria (o *viceversa*):

- Mediante el menú contextual que se activa al hacer clic con el botón derecho del ratón sobre el objeto (Figura [15](#fig:figura-contextmenu));



<a id="fig:figura-contextmenu"></a>
![<span id="fig:figura-contextmenu" data-label="fig:figura-contextmenu"></span>Menú contextual del objeto seleccionado.](images/screens58/cui_connect.png)

*Figura 15: <span id="fig:figura-contextmenu" data-label="fig:figura-contextmenu"></span>Menú contextual del objeto seleccionado.*



- Mediante la ventana del editor de propiedades, en la sección Conexiones.



<a id="fig:figura-contextmenu2"></a>
![<span id="fig:figura-contextmenu2" data-label="fig:figura-contextmenu2"></span>Menú de selección de conexiones.](images/screens40/000039.png)

*Figura 16: <span id="fig:figura-contextmenu2" data-label="fig:figura-contextmenu2"></span>Menú de selección de conexiones.*



- Mediante los botones "Crear y conectar" (*Create and Connect*) de los editores de objetos. Cuando hace clic en estos botones, DWSIM crea corrientes automáticamente y las conecta a los puertos asociados del objeto seleccionado.



<a id="fig:figura-contextmenu2-1"></a>
![<span id="fig:figura-contextmenu2-1" data-label="fig:figura-contextmenu2-1"></span>Herramienta Crear y conectar (<em>Create and Connect</em>).](images/screens40/000040.png)

*Figura 17: <span id="fig:figura-contextmenu2-1" data-label="fig:figura-contextmenu2-1"></span>Herramienta Crear y conectar (<em>Create and Connect</em>).*



En la Figura [18](#fig:figura-conexaorapida3) se muestra un sistema con un expansor y sus conexiones.



<a id="fig:figura-conexaorapida3"></a>
![<span id="fig:figura-conexaorapida3" data-label="fig:figura-conexaorapida3"></span>Expansor con todas las conexiones configuradas correctamente.](images/screens58/cui_xpcon.png)

*Figura 18: <span id="fig:figura-conexaorapida3" data-label="fig:figura-conexaorapida3"></span>Expansor con todas las conexiones configuradas correctamente.*



###### *Desconexión de objetos* {#desconexión-de-objetos-.unnumbered}

Las herramientas para desconectar objetos entre sí se encuentran en los mismos lugares que las de conexión.

###### *Eliminación de objetos del diagrama de flujo* {#eliminación-de-objetos-del-diagrama-de-flujo-.unnumbered}

El objeto seleccionado se puede eliminar del diagrama de flujo pulsando la tecla DEL del teclado o mediante el elemento "Eliminar" (*Delete*) del menú contextual (Figura [15](#fig:figura-contextmenu)).

###### Conectar automáticamente los objetos agregados

Esta es una función nueva de DWSIM v7.4.0. Permite conectar automáticamente los objetos agregados con los objetos cercanos.

Hay tres opciones diferentes para este ajuste:

- **No**: cuando agrega un objeto al diagrama de flujo, no se realiza ninguna conexión automática.

- **Sí** (*Yes*): cuando agrega una nueva operación unitaria, se agregan automáticamente corrientes al diagrama de flujo y se conectan a sus puertos.

- **Inteligente** (*Smart*): cuando agrega una nueva operación unitaria, las corrientes cercanas se conectan a ella y se crean nuevas corrientes para conectarlas a los puertos restantes.

##### Gestión de los datos de proceso

###### Introducción de los datos de proceso {#introducción-de-los-datos-de-proceso-.unnumbered}

Los datos de proceso de los objetos (temperatura, presión, caudal, composición y/u otros parámetros) se pueden introducir en la ventana del editor de propiedades (Figura [19](#fig:figura-visual1)). Las propiedades que no se pueden editar (de solo lectura) aparecen en gris.



<a id="fig:figura-visual1"></a>
![<span id="fig:figura-visual1" data-label="fig:figura-visual1"></span>Visualización de las propiedades del objeto en la ventana del editor.](images/screens58/cui_edit1.png)

*Figura 19: <span id="fig:figura-visual1" data-label="fig:figura-visual1"></span>Visualización de las propiedades del objeto en la ventana del editor.*



La mayoría de las propiedades se pueden editar directamente si se escribe un valor en el cuadro de texto y se pulsa ENTER. Entonces DWSIM confirma el nuevo valor de la propiedad y activa el solver del diagrama de flujo.



<a id="fig:figura-editando1"></a>
![<span id="fig:figura-editando1" data-label="fig:figura-editando1"></span>Edición directa de una propiedad.](images/screens40/000042.png)

*Figura 20: <span id="fig:figura-editando1" data-label="fig:figura-editando1"></span>Edición directa de una propiedad.*



También puede usar el convertidor de unidades en línea para convertir el valor de una propiedad desde las unidades deseadas a las unidades seleccionadas actualmente. Escriba el valor de la propiedad en el cuadro de texto y seleccione en el cuadro combinado de la derecha la unidad desde la que se va a convertir. Entonces DWSIM convierte el valor desde las unidades seleccionadas en el cuadro combinado a las unidades actuales del sistema de unidades de la simulación.



<a id="fig:figura-editando2"></a>
![<span id="fig:figura-editando2" data-label="fig:figura-editando2"></span>Conversión de 50 C a las unidades de temperatura actuales (K).](images/screens40/000017.png)

*Figura 21: <span id="fig:figura-editando2" data-label="fig:figura-editando2"></span>Conversión de 50 C a las unidades de temperatura actuales (K).*





<a id="fig:figura-editando3"></a>
![<span id="fig:figura-editando3" data-label="fig:figura-editando3"></span>Valor de temperatura convertido (323.15 K).](images/screens40/000018.png)

*Figura 22: <span id="fig:figura-editando3" data-label="fig:figura-editando3"></span>Valor de temperatura convertido (323.15 K).*



Si todas las propiedades del objeto se definieron correctamente, DWSIM lo calculará y su representación en el diagrama de flujo tendrá un borde azul en lugar de uno rojo, lo que indica que el objeto se calculó correctamente (Figura [23](#fig:figura-objcalc)).



<a id="fig:figura-objcalc"></a>
![<span id="fig:figura-objcalc" data-label="fig:figura-objcalc"></span>Objetos calculados.](images/screens58/cui_calcobj.png)

*Figura 23: <span id="fig:figura-objcalc" data-label="fig:figura-objcalc"></span>Objetos calculados.*



##### Cortar/copiar/pegar objetos

DWSIM también permite cortar, copiar y pegar objetos del diagrama de flujo dentro de un diagrama de flujo o entre diagramas de flujo diferentes. Cuando se copian objetos entre diagramas de flujo, DWSIM también puede copiar compuestos y paquetes de propiedades de un diagrama de flujo a otro. El comportamiento de cortar/copiar/pegar es un ajuste de la aplicación y se puede definir en el menú Configuración general (*General Settings*) (Sección [Otros](09-configuracion-general.md#subsec:Other)).

##### Simulación

DWSIM es un simulador de procesos modular secuencial, es decir, todos los cálculos se realizan módulo por módulo, según las conexiones entre los objetos. El calculador comprueba si un objeto tiene todas sus propiedades definidas y, en caso afirmativo, pasa los datos al objeto aguas abajo y lo calcula, y repite el proceso en un bucle hasta llegar a un objeto que no tiene ninguna de sus conexiones aguas abajo unida a otro objeto. De este modo, todo el diagrama de flujo se puede calcular tantas veces como sea necesario sin tener que "decirle" a DWSIM qué objeto debe calcularse. De hecho, esto se hace indirectamente si el usuario define todas las propiedades y realiza correctamente todas las conexiones entre los objetos.

**El cálculo de DWSIM comienza cuando el usuario edita una propiedad que define un objeto.** Por ejemplo, si se edita el flujo másico de una corriente cuya temperatura, presión y composición ya están bien definidas, se activa el calculador de DWSIM.

Es posible controlar el calculador de DWSIM mediante su barra de botones (Figura [24](#fig:figura-calculador)). Al hacer clic en el botón <span class="image placeholder" original-image-src="screens58/cui_enablesolver.png" original-image-title="">image</span>, se activa o se desactiva el calculador. El botón <span class="image placeholder" original-image-src="screens58/cui_solvebtn.png" original-image-title="">image</span> realiza un recálculo completo del diagrama de flujo. El calculador de DWSIM está habilitado de forma predeterminada - si está deshabilitado, se acepta la modificación de una propiedad, pero **no** se recalcula el objeto ni los que están aguas abajo en el diagrama de flujo. El botón <span class="image placeholder" original-image-src="screens58/cui_abortsolver.png" original-image-title="">image</span> detiene cualquier cálculo en curso.



<a id="fig:figura-calculador"></a>
![<span id="fig:figura-calculador" data-label="fig:figura-calculador"></span>Barra de control del calculador de DWSIM.](images/screens58/cui_solverpanel.png)

*Figura 24: <span id="fig:figura-calculador" data-label="fig:figura-calculador"></span>Barra de control del calculador de DWSIM.*



A medida que el calculador de DWSIM realiza su trabajo, se agregan mensajes a la ventana "Información" (*Information*). Estos mensajes indican al usuario, entre otras cosas, si el objeto se calculó correctamente o si hubo un error al calcularlo (Figura [25](#fig:figura-mensagem)).



<a id="fig:figura-mensagem"></a>
![<span id="fig:figura-mensagem" data-label="fig:figura-mensagem"></span>Un mensaje del calculador de DWSIM.](images/screens84/10.png)

*Figura 25: <span id="fig:figura-mensagem" data-label="fig:figura-mensagem"></span>Un mensaje del calculador de DWSIM.*



##### Resultados

Los resultados de una simulación van a un informe que se construye en la ventana Informe (*Report*), que se abre desde el menú Resultados (*Results*) en ambas interfaces (Figura [26](#fig:figura-relat)). Un informe es una lista de secciones, y cada sección escribe una parte del documento:

- **Diagrama de flujo de proceso (*Process Flow Diagram*):** la imagen de todo el diagrama de flujo, ajustada a la página. Cuando un diagrama de flujo ancho cabe mejor en la página si se gira, el informe lo gira 90 grados hacia la izquierda.

- **Base de la simulación (*Simulation Basis*):** la identificación de la simulación, sus compuestos, paquetes de propiedades y reacciones.

- **Tabla de corrientes (*Stream Table*):** las corrientes de materia en columnas y sus propiedades en filas, seguidas de las corrientes de energía.

- **Resumen de equipos (*Equipment Summary*):** los resultados de cada operación unitaria.

- **Balance de materia y energía (*Mass and Energy Balance*):** las alimentaciones, los productos y la diferencia entre ellos, para el diagrama de flujo y para cada operación unitaria.

- **Perfiles y curvas (*Profiles and Curves*):** los gráficos de los objetos, como las etapas de una columna, la longitud de una tubería o de un reactor de flujo pistón y las curvas de una bomba o de un compresor.

- **Utilidades (*Utilities*):** los resultados de las utilidades asociadas a los objetos, como las envolventes de fases.

- **Análisis de sensibilidad y optimización (*Sensitivity Analysis and Optimization*):** los resultados de la última ejecución de cada estudio, como tablas y gráficos. El archivo de la simulación conserva estos resultados, por lo que el informe los muestra después de volver a abrir el archivo.

- **Simulación dinámica (*Dynamic Simulation*):** las variables monitorizadas a lo largo de la ejecución y los eventos de las programaciones.

- **Diagnósticos (*Diagnostics*):** lo que la Verificación del diagrama de flujo (*Flowsheet Check*) encuentra en el diagrama de flujo.

Una sección aparece en la lista cuando el diagrama de flujo tiene lo que esa sección informa, de modo que un diagrama de flujo sin estudio de sensibilidad no ofrece la sección Análisis de sensibilidad. En la edición Patreon, los estudios HAZOP, LOPA y de Gestión del cambio (*Management of Change*) del diagrama de flujo también son secciones con una suscripción Premium, y su Análisis tecnoeconómico (*Techno-Economic Analysis*) y su Evaluación del ciclo de vida son secciones con una suscripción Premium+.

Para cada sección se elige su encabezado, la orientación de la página, si comienza en una página nueva, los objetos y las propiedades que informa y sus propias opciones. Cuando no se marca ningún objeto, la sección los abarca todos.

La pestaña Documento (*Document*) define el título, el tamaño de la página, la portada, la tabla de contenido, el sistema de unidades y los formatos numéricos del informe, y su identidad visual: empresa, proyecto, número de documento, revisión, autor, logotipo, el color de los títulos y de los encabezados de las tablas, la fuente del texto y una nota para el pie de cada página. La lista Fuente (*Font*) contiene las fuentes que tiene la computadora, y el informe usa Calibri si se deja en Predeterminado (*Default*). El PDF se dibuja con la fuente elegida, mientras que los archivos de Word, Excel y HTML llevan su nombre, por lo que la computadora que los abra necesita tenerla. La opción Usar esta identidad visual en los informes nuevos (*Use This Branding in New Reports*) conserva la empresa, el autor, el color, la fuente, la nota del pie y el logotipo como punto de partida de cada informe nuevo.

El botón Nuevo (*New*) inicia un informe a partir de una plantilla: Informe completo (*Complete Report*), Resumen de corrientes (*Stream Summary*), Balance de materia y energía (*Heat and Material Balance*), Informe de equipos (*Equipment Report*) o Solución de problemas (*Troubleshooting*). Guardar plantilla (*Save Template*) guarda el informe actual como una plantilla propia, que luego aparece en la misma lista para todas las simulaciones. Cuando una plantilla proviene de otra simulación, DWSIM omite las secciones y los objetos que la simulación actual no tiene. Una simulación conserva todos los informes que cree, y estos se guardan en el archivo de la simulación.

Actualizar vista previa (*Update Preview*) muestra las páginas del informe (Figura [27](#fig:figura-relat2)), y Exportar (*Export*) lo escribe como PDF, Word (DOCX), Excel (XLSX), HTML, CSV o texto sin formato. El archivo de Excel tiene una hoja de cálculo por tabla, con los números como números. Un script escribe el mismo informe con el método GenerateReport de la FluentAPI, y un asistente de IA lo escribe con las herramientas de informes del servidor MCP.



<a id="fig:figura-relat"></a>
![<span id="fig:figura-relat" data-label="fig:figura-relat"></span>La ventana Informe (<em>Report</em>), con las secciones del informe y la vista previa de una página.](images/screens_report/report-window.png)

*Figura 26: <span id="fig:figura-relat" data-label="fig:figura-relat"></span>La ventana Informe (<em>Report</em>), con las secciones del informe y la vista previa de una página.*





<a id="fig:figura-relat2"></a>
![<span id="fig:figura-relat2" data-label="fig:figura-relat2"></span>Una página del informe.](images/screens_report/report-page.png)

*Figura 27: <span id="fig:figura-relat2" data-label="fig:figura-relat2"></span>Una página del informe.*



#### Estudio de sensibilidad

La utilidad de estudio de sensibilidad realiza barridos paramétricos de hasta dos variables independientes para evaluar su efecto sobre una o más variables dependientes del diagrama de flujo. Cada variable independiente se barre en un intervalo definido por el usuario, en puntos equiespaciados. Por ejemplo, si se barre la temperatura de 200 a 400 K en 9 puntos y la presión de 100 a 1000 kPa en 5 puntos, se obtiene una malla de 9 x 5 = 45 puntos, y todo el diagrama de flujo se vuelve a resolver en cada punto de la malla. El tiempo total de cálculo crece linealmente con el número de puntos de la malla, por lo que las mallas grandes se deben usar con criterio.



<a id="fig:figura-SA1"></a>
![<span id="fig:figura-SA1" data-label="fig:figura-SA1"></span>Utilidad Análisis de sensibilidad (<em>Sensitivity Analysis</em>) (1).](images/screens30/image0020.png)

*Figura 28: <span id="fig:figura-SA1" data-label="fig:figura-SA1"></span>Utilidad Análisis de sensibilidad (<em>Sensitivity Analysis</em>) (1).*



La utilidad de análisis de sensibilidad se basa en casos de estudio. En una misma simulación se pueden definir varios casos, cada uno con sus propias variables, intervalos y resultados. Estos casos se guardan junto con la simulación y no se pueden exportar a otras simulaciones. Los resultados se muestran en una tabla, de modo que los datos se pueden copiar y pegar en otro software especializado de análisis de datos o enviar directamente al plugin de regresión de datos.

#### Optimización del diagrama de flujo

El Optimizador multivariable (*Multivariate Optimizer*) de DWSIM resuelve problemas de optimización de una o de varias variables, con o sin restricciones de límites. La función objetivo puede ser una variable del diagrama de flujo o una expresión en función de tantas variables como necesite.

La interfaz es muy similar a la del Análisis de sensibilidad (*Sensitivity Analysis*). Se pueden definir varios casos, cada uno con sus propias variables, intervalos y resultados. Estos casos se guardan junto con la simulación actual y no se pueden exportar a otras simulaciones.



<a id="fig:figura-MO-1"></a>
![<span id="fig:figura-MO-1" data-label="fig:figura-MO-1"></span>Utilidad Optimización multivariable (<em>Multivariate Optimization</em>) (1).](images/imagens16/0009.png)

*Figura 29: <span id="fig:figura-MO-1" data-label="fig:figura-MO-1"></span>Utilidad Optimización multivariable (<em>Multivariate Optimization</em>) (1).*



El optimizador permite minimizar o maximizar una función objetivo, que puede ser una única variable del diagrama de flujo o una expresión definida por el usuario que involucra varias variables del diagrama de flujo. Las variables independientes pueden tener límites (restricciones de caja). La convergencia se controla mediante un número máximo de iteraciones y una tolerancia sobre el cambio del valor de la función objetivo entre iteraciones sucesivas. Hay una opción para restaurar el diagrama de flujo a su estado original después de la optimización, de modo que los resultados optimizados se informan solo en la ventana del optimizador, sin alterar el diagrama de flujo de forma permanente.

Para definir las variables que se usarán en el proceso de optimización, se puede agregar una variable haciendo clic en el botón "+". Una vez agregada la fila de la variable a la lista, se elige un objeto, luego la propiedad deseada y el tipo de variable (IND para independiente, AUX para auxiliar o DEP para variables dependientes). Si es necesario, se puede definir un límite inferior y/o superior para las variables IND, según el sistema de unidades actual. El nombre de la variable es el que se usará en la expresión.

DWSIM solo considera límites para las variables independientes. Además, si la función objetivo es una variable DEP y se definieron varias variables DEP, solo se usará la primera. Una expresión usa las variables AUX cuando la función objetivo está configurada para evaluar la expresión. Para quitar una variable, se debe seleccionar una fila haciendo clic en el encabezado de la fila antes de pulsar el botón "-".



<a id="fig:figura-MO-2"></a>
![<span id="fig:figura-MO-2" data-label="fig:figura-MO-2"></span>Utilidad Optimización multivariable (<em>Multivariate Optimization</em>) (2).](images/imagens16/0010.png)

*Figura 30: <span id="fig:figura-MO-2" data-label="fig:figura-MO-2"></span>Utilidad Optimización multivariable (<em>Multivariate Optimization</em>) (2).*



Cuando todas las variables están definidas y el caso está configurado, la optimización se puede realizar haciendo clic en el botón correspondiente - el botón se deshabilitará. Después de un tiempo, si la optimización converge, el botón volverá a activarse, lo que indica que el proceso de optimización terminó.



<a id="fig:figura-MO-3"></a>
![<span id="fig:figura-MO-3" data-label="fig:figura-MO-3"></span>Utilidad Optimización multivariable (<em>Multivariate Optimization</em>) (3).](images/imagens16/0011.png)

*Figura 31: <span id="fig:figura-MO-3" data-label="fig:figura-MO-3"></span>Utilidad Optimización multivariable (<em>Multivariate Optimization</em>) (3).*



#### Resumen de balances de masa y energía

Encontrará la **herramienta Resumen de balances de masa y energía** (*Mass and Energy Balance Summary*) en el menú Análisis (*Flowsheet Analysis*):



<a id="fig:figura-MO-3-1"></a>
![<span id="fig:figura-MO-3-1" data-label="fig:figura-MO-3-1"></span>Ubicación de la herramienta Resumen de balances de masa y energía (<em>Mass and Energy Balance Summary</em>).](images/screens75/mebs1.png)

*Figura 32: <span id="fig:figura-MO-3-1" data-label="fig:figura-MO-3-1"></span>Ubicación de la herramienta Resumen de balances de masa y energía (<em>Mass and Energy Balance Summary</em>).*



Esta herramienta ofrece una vista global de los equipos y de su consumo/generación de energía, así como de las eficiencias definidas o calculadas, cuando corresponda. También hay una lista de todas las corrientes de materia y de sus flujos de energía asociados (en el SI, flujo de energía = entalpía x flujo másico = kJ/kg x kg/s = kJ/s = kW).

En la parte inferior de la ventana de la herramienta se encuentran el residuo del balance de masa global del diagrama de flujo y el consumo/generación total de energía del diagrama de flujo.



<a id="fig:figura-MO-3-2"></a>
![<span id="fig:figura-MO-3-2" data-label="fig:figura-MO-3-2"></span>Herramienta Resumen de balances de masa y energía (<em>Mass and Energy Balance Summary</em>).](images/screens75/mebs2.png)

*Figura 33: <span id="fig:figura-MO-3-2" data-label="fig:figura-MO-3-2"></span>Herramienta Resumen de balances de masa y energía (<em>Mass and Energy Balance Summary</em>).*



#### Utilidades

DWSIM incluye algunas utilidades que proporcionan al usuario más información sobre el proceso que se simula.

Las utilidades se pueden agregar y asociar a los objetos del diagrama de flujo (elemento de menú **Utilidades \> Agregar utilidad** (*Utilities \> Add Utility*)). Una vez asociadas, se guardan junto con los datos de la simulación y se restauran al volver a abrirla. Algunos datos de las utilidades asociadas se pueden mostrar en las tablas de propiedades y usar en estudios de análisis de sensibilidad y de optimización.




![Asociación de utilidades mediante la ventana "Agregar utilidad" (<em>Add Utility</em>).](images/screens40/000044.png)

*Asociación de utilidades mediante la ventana "Agregar utilidad" (<em>Add Utility</em>).*






![Asociación de utilidades mediante los editores de objetos.](images/screens40/000019.png)

*Asociación de utilidades mediante los editores de objetos.*



Las utilidades agregadas/adjuntas se ven en el menú contextual ubicado en los editores de objetos, a la derecha del cuadro de texto del nombre del objeto.



<a id="fig:figura-utPCV-1-2"></a>
![<span id="fig:figura-utPCV-1-2" data-label="fig:figura-utPCV-1-2"></span>Acceso a las utilidades adjuntas.](images/screens40/000045.png)

*Figura 34: <span id="fig:figura-utPCV-1-2" data-label="fig:figura-utPCV-1-2"></span>Acceso a las utilidades adjuntas.*



- ***Punto crítico verdadero*** (*True Critical Point*) - utilidad para calcular el punto crítico verdadero de una mezcla (Figura [35](#fig:figura-utPCV)).



<a id="fig:figura-utPCV"></a>
![<span id="fig:figura-utPCV" data-label="fig:figura-utPCV"></span>Utilidades - Punto crítico verdadero (<em>True Critical Point</em>).](images/screens/snap0020.png)

*Figura 35: <span id="fig:figura-utPCV" data-label="fig:figura-utPCV"></span>Utilidades - Punto crítico verdadero (<em>True Critical Point</em>).*



- ***Envolvente de fases*** (*Phase Envelope*) - cálculo de la envolvente de equilibrio de fases de una corriente de materia (Figura [36](#fig:figura-utDF));



<a id="fig:figura-utDF"></a>
![<span id="fig:figura-utDF" data-label="fig:figura-utDF"></span>Utilidades - Envolvente de fases (<em>Phase Envelope</em>).](images/screens34/0004.png)

*Figura 36: <span id="fig:figura-utDF" data-label="fig:figura-utDF"></span>Utilidades - Envolvente de fases (<em>Phase Envelope</em>).*



- ***Envolvente binaria*** (*Binary Envelope*) - envolventes especiales para mezclas binarias (Figura [37](#fig:figura-utDB)).



<a id="fig:figura-utDB"></a>
![<span id="fig:figura-utDB" data-label="fig:figura-utDB"></span>Utilidades - Envolvente binaria (<em>Binary Envelope</em>).](images/screens36/snap019_.png)

*Figura 37: <span id="fig:figura-utDB" data-label="fig:figura-utDB"></span>Utilidades - Envolvente binaria (<em>Binary Envelope</em>).*



- ***Curvas de destilación*** (*Distillation Curves*) - las curvas TBP, ASTM D86, D1160, D2887 y EFV de una corriente, con las propiedades de un producto de petróleo (punto de inflamación, densidades, viscosidades, puntos de flujo en frío e índice de cetano). Consulte la Sección [Curvas de destilación y propiedades de productos del petróleo](266-otras-propiedades.md#sec:distillation-curves).

- ***Propiedades de flujo en frío del petróleo*** (*Petroleum Cold Flow Properties*) - propiedades especiales de las fracciones de petróleo, como el índice de cetano, el punto de inflamación, el índice de refracción, etc. (Figura [38](#fig:figura-utDB-1)).



<a id="fig:figura-utDB-1"></a>
![<span id="fig:figura-utDB-1" data-label="fig:figura-utDB-1"></span>Utilidades - Propiedades de flujo en frío del petróleo (<em>Petroleum Cold Flow Properties</em>).](images/snaps/pic0011.png)

*Figura 38: <span id="fig:figura-utDB-1" data-label="fig:figura-utDB-1"></span>Utilidades - Propiedades de flujo en frío del petróleo (<em>Petroleum Cold Flow Properties</em>).*



Las utilidades calculan sus propiedades para un solo objeto, que se selecciona dentro de sus propias ventanas. En la mayoría de los casos, este objeto debe estar calculado para que se pueda seleccionar en la ventana de la utilidad.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Consulte el Manual técnico de DWSIM para obtener más detalles sobre los modelos y métodos que usan las utilidades.*</span> |
> |:---|:--:|

#### Reacciones químicas

DWSIM clasifica las reacciones químicas en tres tipos diferentes: Conversión, en la que la conversión de un reactivo se puede especificar en función de la temperatura; Equilibrio, en la que la reacción se caracteriza por una constante de equilibrio K; y Cinética/Catalítica heterogénea (*Kinetic/Heterogeneous Catalytic*), en la que la reacción se rige por una expresión de velocidad que es función de la concentración de los reactivos y/o de los productos y/o de un catalizador.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Consulte el Manual técnico y la Guía de equipos y utilidades de DWSIM para obtener más detalles sobre las reacciones químicas y los reactores, respectivamente.*</span> |
> |:---|:--:|

En DWSIM, las reacciones químicas se gestionan mediante el **Administrador de reacciones químicas** (*Chemical Reactions Manager*) (panel **Configuración de la simulación \> Reacciones** (*Simulation Settings \> Reactions*)) (Figura [39](#fig:Chemical-Reactions-Manager.)):



<a id="fig:Chemical-Reactions-Manager."></a>
![<span id="fig:Chemical-Reactions-Manager." data-label="fig:Chemical-Reactions-Manager."></span>Administrador de reacciones químicas (<em>Chemical Reactions Manager</em>).](images/screens58/cui_rm.png)

*Figura 39: <span id="fig:Chemical-Reactions-Manager." data-label="fig:Chemical-Reactions-Manager."></span>Administrador de reacciones químicas (<em>Chemical Reactions Manager</em>).*



El usuario puede definir varias reacciones, que se agrupan en *Conjuntos de reacciones* (*Reaction Sets*). Estos conjuntos de reacciones enumeran todas las reacciones químicas, y el usuario debe activar solo aquellas que desea que estén disponibles para uno o más reactores, porque el parámetro del reactor es el **conjunto de reacciones** y no las reacciones químicas en sí. En la ventana de configuración del conjunto de reacciones también es posible definir el orden de las reacciones. Los índices iguales definen reacciones en paralelo (Figura [40](#fig:Reaction-Set-editor.)):



<a id="fig:Reaction-Set-editor."></a>
![<span id="fig:Reaction-Set-editor." data-label="fig:Reaction-Set-editor."></span>Editor del conjunto de reacciones (<em>Reaction Set</em>).](images/snaps/pic0015.png)

*Figura 40: <span id="fig:Reaction-Set-editor." data-label="fig:Reaction-Set-editor."></span>Editor del conjunto de reacciones (<em>Reaction Set</em>).*



Cuando las reacciones y sus respectivos conjuntos de reacciones están correctamente definidos, los conjuntos estarán disponibles para su selección en la ventana de propiedades de un reactor de la simulación. Cuando se le solicite un cálculo, el reactor buscará las reacciones activas dentro del conjunto seleccionado.

#### <span id="subsec:Componentes-hipotéticos-e" label="subsec:Componentes-hipotéticos-e"></span>Caracterización de fracciones de petróleo

DWSIM ofrece tres herramientas para la caracterización de fracciones de petróleo. Una de ellas caracteriza fracciones C7+ a partir de propiedades globales (Figura [41](#fig:figura-ps1)). La otra caracteriza el petróleo a partir de una curva de destilación ASTM o TBP (Figura [42](#fig:Characterizing-petroleum-from)). También hay una herramienta para crear pseudocomponentes a partir de datos tabulados.

###### ***- Caracterización a partir de propiedades globales*** {#caracterización-a-partir-de-propiedades-globales-.unnumbered}

El método en sí requiere un mínimo de información para generar los pseudocomponentes, aunque cuantos más datos proporcione el usuario, mejores serán los resultados (Figura [41](#fig:figura-ps1)). Se recomienda que el usuario proporcione al menos la densidad relativa de la fracción C7+. Los datos de viscosidad también son muy importantes.

La herramienta divide solo la fracción plus, y las fracciones que produce son fracciones de esa fracción plus. El resto del fluido, que un análisis de yacimiento o de gas informa compuesto por compuesto, los inertes y los hidrocarburos ligeros, va en la lista Composición definida (*Defined Composition*) que está a su lado: una fila por compuesto, con su porcentaje del fluido total, en base molar, másica o de volumen líquido. Después, los pseudocomponentes se reducen a lo que esa composición les deja, en las proporciones que les dio la distribución, y los compuestos definidos se seleccionan en la simulación y se escriben en la corriente. Si se deja la lista vacía, se caracteriza solo la fracción plus.

Lo que se puede declarar ahí se mide con respecto a la fracción plus y no con respecto a un punto de ebullición fijo, porque el límite se desplaza con el fluido: los heptanos pertenecen a la composición definida de un fluido C10+ y quedan dentro de los pseudocomponentes de uno C7+. El peso molecular del compuesto más ligero de la fracción plus, que la herramienta ya pide, es lo que separa ambos grupos, y la lista de compuestos que se ofrece en cada fila depende de él.



<a id="fig:figura-ps1"></a>
![<span id="fig:figura-ps1" data-label="fig:figura-ps1"></span>Utilidad de caracterización de fracciones de petróleo C7+.](images/snaps/pic0009.png)

*Figura 41: <span id="fig:figura-ps1" data-label="fig:figura-ps1"></span>Utilidad de caracterización de fracciones de petróleo C7+.*



###### ***- Caracterización a partir de curvas de destilación*** {#caracterización-a-partir-de-curvas-de-destilación-.unnumbered}

Esta herramienta toma los datos de una curva de destilación ASTM o TBP para generar pseudocomponentes. También es posible incluir curvas de viscosidad, peso molecular y densidad relativa para mejorar la caracterización.

La interfaz tiene un estilo de asistente, con varias opciones de personalización (Figura [42](#fig:Characterizing-petroleum-from)):



<a id="fig:Characterizing-petroleum-from"></a>
![<span id="fig:Characterizing-petroleum-from" data-label="fig:Characterizing-petroleum-from"></span>Caracterización del petróleo a partir de curvas de destilación.](images/snaps/pf5.jpg)

*Figura 42: <span id="fig:Characterizing-petroleum-from" data-label="fig:Characterizing-petroleum-from"></span>Caracterización del petróleo a partir de curvas de destilación.*



Después de crear los pseudocomponentes, también se crea una corriente de materia con una composición definida, que representa la fracción de petróleo caracterizada.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-warning.png" original-image-title="">image</span>* | <span class="sans-serif">*Los hipocomponentes y los pseudocomponentes solo están disponibles en la simulación en la que se generaron, aunque haya más de una simulación abierta en DWSIM. No obstante, el usuario puede exportar estos componentes a un archivo e importarlos en otra simulación.*</span> |
> |:---|:--:|

###### ***- Creación en lote de pseudocomponentes*** {#creación-en-lote-de-pseudocomponentes-.unnumbered}

La herramienta Crear pseudocomponentes en lote (*Bulk Create Pseudocompounds*) se puede usar para crear pseudocomponentes en lote cuando se tienen los datos necesarios en formato tabular, o solo una parte de ellos. Si faltan algunos datos, DWSIM puede estimarlos antes de exportar los compuestos a XML o JSON o de agregarlos al diagrama de flujo (Figura [43](#fig:figura-ps1-1)).



<a id="fig:figura-ps1-1"></a>
![<span id="fig:figura-ps1-1" data-label="fig:figura-ps1-1"></span>Creación en lote de pseudocomponentes.](images/screens82/bulkcreatepseudos.png)

*Figura 43: <span id="fig:figura-ps1-1" data-label="fig:figura-ps1-1"></span>Creación en lote de pseudocomponentes.*



###### ***- Fracciones ligeras*** {#fracciones-ligeras-.unnumbered}

Un ensayo de crudo informa sus fracciones ligeras aparte de la curva de destilación. La curva se obtiene con lo que queda después de separarlas, y las fracciones ligeras vienen como una lista corta de compuestos reales, del metano a los pentanos, cada uno con su fracción del crudo total. Son solo un pequeño porcentaje, pero determinan el inicio del flash: si un crudo se caracteriza solo a partir de la curva, no producirá el gas que produce el crudo real, y los números no lo indican, porque los cortes siguen sumando uno.

La sección Fracciones ligeras (*Light Ends*) de la herramienta de caracterización las recibe. Cada fila es un compuesto elegido de la base de datos y su porcentaje del crudo total; si un compuesto todavía no está en la simulación, se selecciona en ella cuando se ejecuta la caracterización. Los porcentajes se leen en la base elegida al lado de la lista, que puede ser molar, másica o de volumen líquido, y esto importa más de lo que parece: las dos mitades de un ensayo rara vez se informan en la misma base. Un cinco por ciento en peso de propano en un crudo con un promedio de 200 kg/kmol equivale a un diecinueve por ciento molar, y la herramienta hace la conversión entre ambas bases en lugar de dejarle el cálculo al usuario.

Lo que ocurre después depende de cómo se midió la curva, y para eso sirve la casilla que está al lado de la lista. En un ensayo ordinario, en el que la curva abarca solo el material que quedó después de retirar las fracciones ligeras, los pseudocomponentes se reducen a la parte que les dejan las fracciones ligeras, en las proporciones que les dio la curva, y las fracciones ligeras se escriben en la corriente como los compuestos reales que son. Cuando la curva se obtuvo con el crudo completo y ya abarca las fracciones ligeras, si se marca la casilla, los cortes comienzan por encima de ellas en lugar de al pie de la curva, para que el mismo material no se cuente dos veces; en ese caso, ambas mitades se deben dar en la misma base, y la herramienta lo indica cuando no es así.

Solo se acepta un compuesto que pueda ser una fracción ligera. Si un compuesto hierve por encima del intervalo del n-heptano, es material que la curva de destilación ya incluye y se rechaza, al igual que un pseudocomponente o un compuesto indicado dos veces. Un compuesto entre los pentanos y ese límite se acepta con una advertencia, porque algunos ensayos sí informan los hexanos con las fracciones ligeras. La verificación de calidad enumera lo que se incluyó, y cuando una curva comienza por debajo del punto de ebullición del n-pentano y no se declararon fracciones ligeras, lo indica: o bien la curva ya las abarca, o bien se omitieron.

Las fracciones ligeras pertenecen al ensayo, así que se guardan con la simulación y se pueden consultar en el Administrador de ensayos de petróleo (*Petroleum Assay Manager*) junto con la curva y los contaminantes.

###### ***- Composición de contaminantes y PNA en los pseudocomponentes*** {#composición-de-contaminantes-y-pna-en-los-pseudocomponentes-.unnumbered}

A partir de DWSIM 8.9, cada pseudocomponente generado puede llevar un *vector de contaminantes* (azufre total y mercaptánico, nitrógeno, Ni/V/Fe/Na, carbono Conradson, asfaltenos, TAN) y un *triplete de parafinas/naftenos/aromáticos (PNA).* Estas propiedades opcionales se almacenan en las constantes del compuesto junto con el peso molecular, la densidad relativa y el NBP, y todas las operaciones unitarias de refinación las propagan por el diagrama de flujo (consulte el capítulo Operaciones unitarias de refinación).

- **Propiedades globales (C7+)**: la herramienta correspondiente ( *FormPCBulk*ofrece tres campos opcionales para las fracciones másicas globales de parafinas, naftenos y aromáticos. Cuando se proporcionan, cada pseudocomponente generado recibe el mismo triplete PNA, renormalizado a la unidad.

- **Curvas de destilación**: el asistente Caracterización por curva de destilación (*Distillation Curve Characterization*) agrega tres columnas opcionales ( *xP* *xN* *xA* en la tabla del ensayo. Cuando se introducen al menos dos puntos indexados por temperatura, la composición PNA se interpola en el punto de ebullición medio de cada pseudocomponente con el mismo esquema baricéntrico (Floater–Hormann) que ya se usa para las curvas de peso molecular y de densidad relativa.

- **Creación en lote**: la tabla de Crear pseudocomponentes en lote (*Bulk Create Pseudocompounds*) acepta columnas PNA por fila y un bloque opcional de contaminantes; los valores que faltan se dejan vacíos (y las unidades aguas abajo simplemente los ignoran).

Los bloques de refinación que tienen en cuenta la composición PNA (reformado, isomerización, FCC, HCR, HDS, coquización) agregan la composición PNA de la alimentación como una media ponderada por masa sobre los compuestos de fracciones de petróleo que tienen un triplete definido, y la usan para modular los rendimientos y el consumo de hidrógeno/coque. Si ningún pseudocomponente de la alimentación lleva datos PNA, se omite la corrección PNA y se usan los rendimientos base (independientes de PNA), de modo que la mejora es estrictamente aditiva con respecto al comportamiento anterior a la versión 8.9.

