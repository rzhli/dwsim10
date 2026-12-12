# Modelado de procesos (diagramas de flujo)

#### Inserción de objetos en el diagrama de flujo

Un objeto se agrega al diagrama de flujo de cualquiera de estas tres formas:

- Arrastre su icono desde la paleta **Objetos** (*Objects*) hasta el diagrama.

- Haga doble clic en su icono en la paleta, y el objeto se colocará en el centro de la vista actual.

- Haga clic con el botón derecho en un área vacía del diagrama y elíjalo en **Agregar nuevo objeto** (*Add New Object*).

Las corrientes de materia y de energía, las tablas de propiedades, los gráficos y los bloques de texto también están en el menú **Insertar** (*Insert*), que los coloca en el centro de la vista. La paleta agrupa los objetos por categoría; la categoría se elige en la parte superior del panel.

Los elementos de una simulación (objetos) que se pueden agregar al diagrama de flujo son:

- **Corriente de materia (*Material Stream*):** se usa para representar la materia que entra y sale de los límites de la simulación y que pasa por las operaciones unitarias. El usuario debe definir sus condiciones y su composición para que DWSIM calcule sus propiedades en consecuencia;

- **Corriente de energía (*Energy Stream*):** se usa para representar la energía que entra y sale de los límites de la simulación y que pasa por las operaciones unitarias;

- **Mezclador (*Mixer*):** se usa para mezclar hasta tres corrientes de materia en una sola, y realiza todos los balances de masa y energía;

- **Divisor (*Splitter*):** operación unitaria de balance de masa - divide una corriente de materia en otras dos o tres corrientes;

- **Válvula (*Valve*):** funciona como una caída de presión fija para el proceso, y las propiedades de la corriente de materia de salida se calculan partiendo del principio de que la expansión es un proceso isentálpico;

- **Tubería (*Pipe*):** simula un proceso de flujo de fluidos (monofásico o bifásico). La implementación de la tubería en DWSIM ofrece al usuario varias opciones de configuración, incluida la transferencia de calor al ambiente o incluso al suelo en tuberías enterradas. Hay dos correlaciones disponibles para calcular la caída de presión: Beggs-Brill y Lockhart-Martinelli. Ambas se reducen a la ecuación de Darcy en el caso de flujo monofásico;

- **Bomba (*Pump*):** se usa para suministrar energía a una corriente líquida en forma de presión. El proceso es isentálpico, y las no idealidades se consideran según la eficiencia de la bomba, que define el usuario;

- **Recipiente separador (*Separator Vessel*):** se usa para separar las fases vapor y líquida de una corriente en otras dos corrientes distintas;

- **Compresor (*Compressor*):** se usa para suministrar energía a una corriente de vapor en forma de presión. El proceso ideal es isentrópico (entropía constante), y las no idealidades se consideran según la eficiencia del compresor, que define el usuario;

- **Expansor (*Expander*):** el expansor se usa para extraer energía de una corriente de vapor a alta presión. El proceso ideal es isentrópico (entropía constante), y las no idealidades se consideran según la eficiencia del expansor, que define el usuario;

- **Calentador (*Heater*):** simula un proceso de calentamiento de una corriente;

- **Enfriador (*Cooler*):** simula un proceso de enfriamiento de una corriente;

- **Reactor de conversión (*Conversion Reactor*):** simula un reactor en el que ocurren reacciones de conversión;

- **Reactor de equilibrio (*Equilibrium Reactor*):** simula un reactor en el que ocurren reacciones de equilibrio;

- **PFR:** simula un reactor de flujo pistón (PFR);

- **CSTR:** simula un reactor continuo de tanque agitado (CSTR);

- **Columna shortcut (*Shortcut Column*):** simula una columna de destilación simple con resultados aproximados mediante cálculos shortcut;

- **Columna de destilación (*Distillation Column*):** simula una columna de destilación con modelos termodinámicos rigurosos;

- **Columna de absorción (*Absorption Column*):** simula una columna de absorción con modelos termodinámicos rigurosos;

- **Intercambiador de calor (*Heat Exchanger*):** simula un intercambiador de calor en contracorriente con modelos termodinámicos rigurosos.

- **Separador de componentes (*Component Separator*):** modelo para simular un proceso genérico de separación de componentes.

- **Separador de sólidos (*Solids Separator*):** modelo para simular un proceso genérico de separación de compuestos sólidos.

Además, en DWSIM están disponibles las siguientes operaciones lógicas:

- **Ajuste (*Adjust*):** se usa para hacer que una variable sea igual a un valor definido por el usuario, modificando el valor de otra variable (independiente);

- **Reciclo (*Recycle*):** se usa para mezclar material de aguas abajo con material de aguas arriba en un diagrama de flujo.

#### Conexión/desconexión de objetos

Las corrientes de materia y de energía representan la masa y la energía que fluyen entre las operaciones unitarias. Hay dos formas de conectarlas:

- Seleccione el objeto y use los cuadros combinados de la pestaña **Conexiones** (*Connections*) del panel Editor. Hay un cuadro combinado por cada puerto de entrada y de salida, que enumera las corrientes que se pueden conectar a él; si se elige la entrada en blanco, el puerto se desconecta.

- Haga clic en **Connect Objects** en la barra de herramientas y, a continuación, haga clic en el objeto de origen y en el objeto de destino, uno después del otro. El modo permanece activo hasta que se vuelve a hacer clic en el botón o se pulsa Esc.

Si mantiene pulsada la tecla Shift mientras hace doble clic en un objeto, se abre directamente su pestaña Conexiones. **Desconectar todo** (*Disconnect All*), en el menú Editar y en el menú contextual del diagrama de flujo, quita a la vez todas las conexiones del objeto seleccionado.




![La pestaña Conexiones (<em>Connections</em>) del panel Editor.](images/screens102/Captura de tela 2026-08-21 101928.png)

*La pestaña Conexiones (<em>Connections</em>) del panel Editor.*



#### Gestión de los datos de proceso

##### Introducción de los datos de proceso

Los datos de proceso de un objeto - temperatura, presión, caudal, composición y cualquier otro parámetro - se introducen en el panel **Editor**, acoplado a la izquierda de la ventana. Al hacer clic en un objeto del diagrama, se abre su editor; lo mismo ocurre al hacer doble clic en él o al elegir **Editar/Ver** (*Edit/View*) en el menú contextual del objeto. Las corrientes y las operaciones unitarias abren un editor organizado como el de la Interfaz clásica (*Classic UI*): una operación unitaria muestra sus conexiones, sus parámetros de cálculo y sus resultados como secciones de una sola página, y el editor de una corriente tiene las pestañas Datos de entrada (*Input Data*), Resultados (*Results*), Anotaciones (*Annotations*), Tablas flotantes (*Floating Tables*) y Utilidades (*Utilities*). Los demás objetos usan un editor genérico dividido en pestañas:

- **Conexiones** (*Connections*) - los puertos de entrada y de salida.

- **Propiedades** (*Properties*) - el modo de cálculo y los datos de entrada que requiere, además del paquete de propiedades asignado al objeto.

- **Custom Properties** - las propiedades agregadas por una extensión asociada al objeto.

- **Dinámica** (*Dynamics*) - los parámetros que solo se usan en el modo dinámico.

- **Resultados** - los valores calculados, que están disponibles una vez que el objeto se ha resuelto.

- **Apariencia** (*Appearance*) - el tamaño, la rotación, los colores y la etiqueta del dibujo en el diagrama.

Solo se muestran las pestañas que corresponden al objeto seleccionado. **Ver \> Cerrar todos los editores abiertos** (*View \> Close All Opened Editors*) vacía el panel.




![El panel Editor.](images/screens102/Captura de tela 2026-08-21 101949.png)

*El panel Editor.*



#### Ejecución de una simulación

DWSIM es un simulador de procesos modular secuencial, es decir, todos los cálculos se realizan módulo por módulo, según las conexiones entre los objetos. El calculador comprueba si un objeto tiene todas sus propiedades definidas y, en caso afirmativo, pasa los datos al objeto aguas abajo y lo calcula, y repite el proceso en un bucle hasta llegar a un objeto que no tiene ninguna de sus conexiones aguas abajo unida a otro objeto. De este modo, todo el diagrama de flujo se puede calcular tantas veces como sea necesario sin tener que "decirle" a DWSIM qué objeto debe calcularse. De hecho, esto se hace indirectamente si el usuario define todas las propiedades y realiza correctamente todas las conexiones entre los objetos.

Para resolver el diagrama de flujo, pulse F5, haga clic en **Resolver** (*Solve*) en la barra de herramientas o use **Solver \> Resolver**. A medida que el solver de DWSIM realiza su trabajo, se muestran mensajes en el panel Registro. Estos mensajes indican al usuario si el objeto se calculó correctamente o si hubo un error al calcularlo, y si el cálculo de un objeto falla, el objeto se marca en rojo en el diagrama.

Junto a él hay tres comandos más:

- **Abortar** (*Abort*) detiene una ejecución en curso.

- **Forzar cálculo** (*Force Solve*) recalcula todos los objetos, incluidos los que el solver considera actualizados.

- **Calculador del diagrama de flujo activo** (*Flowsheet Calculator Active*) (F6) suspende el recálculo automático. Desactívelo mientras realiza una serie de cambios, y luego vuelva a activarlo y resuelva una sola vez.

Si el cálculo termina sin errores, puede pasar a ver los resultados.




![El solver del diagrama de flujo realizando su trabajo.](images/screens58/cpui_solving.png)

*El solver del diagrama de flujo realizando su trabajo.*



#### Visualización de los resultados

Los resultados se pueden consultar en cuatro lugares:

- El panel **Resultados** (*Results*): elija un objeto de la lista de la parte superior y consulte sus propiedades calculadas, ya sea como una tabla de propiedad, valor y unidades, o como un informe de texto.

- El panel **Corrientes de materia** (*Material Streams*): todas las corrientes de materia una al lado de la otra, una columna para cada una, con una fila por propiedad. Las propiedades especificadas de las corrientes de alimentación también se pueden editar aquí.

- La pestaña **Resultados** del panel Editor, para el objeto seleccionado actualmente.

- **Resultados \> Visor de informes Markdown** (*Results \> Markdown Report Viewer*), que construye un informe sobre los objetos y las propiedades que elija.

El propio diagrama se puede exportar como imagen PNG, dibujo SVG o archivo PDF desde **Archivo \> Exportar diagrama de flujo** (*File \> Export Flowsheet*).




![El panel Resultados (<em>Results</em>).](images/screens58/cpui_results.png)

*El panel Resultados (<em>Results</em>).*






![La pestaña Resultados (<em>Results</em>) del panel Editor.](images/screens58/cpui_objresults.png)

*La pestaña Resultados (<em>Results</em>) del panel Editor.*



#### Estados del diagrama de flujo

El grupo **Estados del diagrama de flujo** (*Flowsheet States*) de la barra de herramientas guarda instantáneas con nombre del diagrama de flujo resuelto. **Almacenar actual** (*Store Current*) guarda la solución actual con un nombre, **Restaurar seleccionado** (*Restore Selected*) la restablece y **Eliminar seleccionados** (*Remove Selected*) la descarta. Es una forma rápida de comparar casos de operación sin tener que mantener varios archivos.

#### La hoja de cálculo

El panel **Hoja de cálculo** (*Spreadsheet*) es una hoja de cálculo común cuyas celdas también pueden leer del diagrama de flujo y escribir en él. Seis funciones establecen el vínculo:

- **GETOBJID** y **GETOBJNAME** - el identificador y el nombre de un objeto.

- **GETNAME** - el nombre del objeto que tiene un identificador dado.

- **GETPROPVAL** y **GETPROPUNITS** - el valor de una propiedad de un objeto y la unidad en la que se expresa.

- **SETPROPVAL** - escribe un valor en una propiedad de un objeto.

Los valores que se leen y se escriben mediante estas funciones se convierten desde y hacia el sistema de unidades de la simulación, de modo que una hoja de cálculo sigue funcionando cuando se cambian las unidades.

La barra de herramientas que está encima de la hoja agrega, renombra y quita hojas de cálculo, las recalcula, importa y exporta datos desde y hacia el diagrama de flujo, crea un gráfico a partir del intervalo seleccionado, abre y guarda la hoja como un archivo separado, y define la alineación, el número de decimales y la combinación de celdas. El contenido se guarda dentro del archivo de la simulación.

#### Scripts

Los scripts pertenecen a la simulación y se guardan con ella. Se escriben y se ejecutan en **Herramientas \> Administrador de scripts** (*Tools \> Script Manager*), en Python, C# o Visual Basic, con resaltado de sintaxis, una lista editable de fragmentos de código y un enlace a la documentación de la API de scripts. Los scripts de Python se ejecutan con el intérprete IronPython incluido con DWSIM o con la instalación de CPython configurada en la ventana Preferencias.

Un script se ejecuta con **Ejecutar** (*Run*), o con **Run Async**, que mantiene la interfaz receptiva mientras se ejecuta un script largo. También se puede asociar a un evento del diagrama de flujo - la casilla **Ejecutar en evento** (*Run on event*) y los selectores de objeto y de evento que están junto a ella - para que se ejecute por sí solo cuando ocurre ese evento.

#### Análisis del diagrama de flujo

El menú **Análisis** (*Flowsheet Analysis*) contiene los estudios que ejecutan el solver repetidamente:

- **Análisis de sensibilidad** (*Sensitivity Analysis*) - varía una variable independiente entre dos límites en un número de puntos, resuelve el diagrama de flujo en cada uno y registra las variables elegidas para observación.

- **Optimizador multivariable** (*Multivariate Optimizer*) - minimiza o maximiza una función objetivo ajustando un conjunto de variables de decisión dentro de sus límites.

- **Resumen de balances de masa y energía** (*Mass and Energy Balance Summary*) - lo que entra y lo que sale por los límites del diagrama de flujo, y el desbalance resultante.

- **Gráfico de propiedades** (*Property Chart*) - un gráfico de una propiedad a lo largo de todos los objetos de un tipo dado.

Los casos de sensibilidad y de optimización se almacenan en el archivo de la simulación, de modo que un estudio configurado una vez sigue allí la próxima vez que se abre el archivo.

#### El inspector

El **Inspector** registra lo que ocurrió dentro de cada cálculo: qué rutina se llamó, con qué argumentos y los valores intermedios que produjo. Se activa con el botón de la lupa de la barra de herramientas y se consulta en **Herramientas \> Informes del inspector** (*Tools \> Inspector Reports*), que muestra el informe del objeto seleccionado a la izquierda. Como guarda un rastreo completo de cada llamada, ralentiza el solver, y se debe volver a desactivar cuando se haya respondido la pregunta para la que se activó.

#### Utilidades del diagrama de flujo

DWSIM incluye varias utilidades que proporcionan al usuario más información sobre el proceso que se simula. Se reúnen en el menú **Utilidades** (*Utilities*):

- **Envolvente de fases** (*Phase Envelope*) - la envolvente de equilibrio de fases de una corriente de materia, en cualquiera de doce pares de propiedades.

- **Envolvente binaria** (*Binary Envelope*) - diagramas Txy, Pxy y xy de una mezcla binaria.

- **Envolvente ternaria (LLE)** (*Ternary Envelope (LLE)*) - la envolvente líquido-líquido de una mezcla ternaria a temperatura y presión fijas.

- **Punto crítico verdadero** (*True Critical Point*) - el punto crítico verdadero de una mezcla (solo Peng-Robinson y Soave-Redlich-Kwong).

- **Hidratos de gas natural** (*Natural Gas Hydrates*) - las condiciones de formación de hidratos de una corriente.

- **Propiedades de flujo en frío del petróleo** (*Petroleum Cold Flow Properties*) - las propiedades de flujo en frío de una corriente de petróleo.

- **Curvas de destilación** (*Distillation Curves*) - las curvas de destilación de una corriente y las propiedades de un producto de petróleo. Cada punto de la curva y cada propiedad se convierten en una propiedad de la corriente.

- **Dimensionamiento de válvulas de seguridad de presión** (*Pressure Safety Valve Sizing*) - el área de orificio que requiere una válvula de alivio.

- **Dimensionamiento de separadores gas-líquido** (*Gas-Liquid Separator Sizing*) - las dimensiones de separadores verticales y horizontales.

- **Despresurización de recipientes** (*Vessel Depressurization*) - la evolución de la presión, la temperatura, el caudal liberado y la temperatura de la pared de un recipiente que se despresuriza a través de un orificio o una válvula, o que alivia bajo un incendio de charco; está en el menú Dinámica (consulte la Sección[Despresurización de recipientes (blowdown)](23-operaciones-unitarias.md#sec:vessel_depressurization)).

- **Internos de la columna** (*Column Internals*) - la fracción de inundación, la caída de presión, el lloriqueo, el arrastre y el nivel de líquido en el bajante de los platos, o la caída de presión, la retención, la HETP y la altura de lecho de los rellenos de una columna rigurosa resuelta, etapa por etapa, con dimensionamiento para una fracción de inundación objetivo (consulte la Sección[Internos de la columna (platos y rellenos)](23-operaciones-unitarias.md#sec:column_internals)).

**Propiedades de componentes puros** (*Pure Compound Properties*), que no necesita ninguna corriente, está en el menú **Herramientas** (*Tools*), junto con las herramientas de creación de compuestos y de caracterización de petróleo.

Las utilidades calculan sus propiedades para una sola corriente. En la mayoría de los casos, este objeto debe estar calculado para que se pueda seleccionar en la ventana de la utilidad.

##### Propiedades de componentes puros

La utilidad Propiedades de componentes puros (*Pure Compound Properties*) se usa para ver y editar las constantes de los componentes puros, y para ver las propiedades moleculares y las propiedades generales dependientes de la temperatura, como el Cp de gas ideal, la presión de vapor, la viscosidad del líquido y la entalpía de vaporización.




![Visor de propiedades de compuestos puros (<em>Pure Compound Property Viewer</em>).](images/screens58/cpui_pcpv.png)

*Visor de propiedades de compuestos puros (<em>Pure Compound Property Viewer</em>).*



##### Envolvente de fases

La utilidad Envolvente de fases (*Phase Envelope*) permite visualizar las relaciones existentes entre las propiedades termodinámicas de una mezcla de componentes en una corriente de materia. En DWSIM se pueden generar las siguientes envolventes de fases: presión-temperatura, presión-entalpía, presión-entropía, presión-volumen, temperatura-presión, temperatura-entalpía, temperatura-entropía, temperatura-volumen, volumen-presión, volumen-temperatura, volumen-entalpía y volumen-entropía.

###### Opciones de la envolvente

Para el tipo de envolvente presión-temperatura, se pueden habilitar las siguientes curvas y superposiciones adicionales desde la pestaña Envelope Options:

- **Línea de calidad** (*Quality Line*) - agrega una línea de isocalidad (fracción de vapor constante) dentro de la región bifásica. El valor de la fracción molar de vapor se puede configurar entre 0 y 1.

- **Curva de estabilidad** (*Stability Curve*) - traza el límite de inestabilidad del equilibrio líquido-líquido (LLE). Funciona con los paquetes de propiedades Peng-Robinson (PR) y Soave-Redlich-Kwong (SRK).

- **Curva de identificación de fases** (*Phase Identification Curve*) - separa el comportamiento monofásico de tipo líquido del de tipo vapor con la EOS de Peng-Robinson. La región por encima de la curva corresponde a una fase de tipo líquido.

- **Punto de operación** (*Operating Point*) - marca en el diagrama la temperatura y la presión actuales de la corriente de materia.

- **Equilibrio sólido-líquido** (*Solid-Liquid Equilibrium*) - dibuja las curvas de sólidus y líquidus, que muestran dónde comienzan a formarse las fases sólidas y dónde se produce la solidificación completa. Requiere compuestos con datos de fusión (temperatura de fusión y entalpía de fusión).

- **Línea de Widom** (*Widom Line*) - traza los lugares geométricos de los máximos de la capacidad calorífica (Cp) y de la compresibilidad isotérmica en la región supercrítica, a partir del punto crítico. También se muestra una curva promediada de ambos. Estas líneas dividen la región supercrítica en zonas de tipo líquido y de tipo vapor.

###### Relleno de las regiones de fases

El diagrama presión-temperatura muestra regiones coloreadas semitransparentes con etiquetas que identifican el estado termodinámico: sólido (S), sólido+líquido (S+L), líquido (L), vapor+líquido (V+L), vapor (V) y sólido+vapor+líquido (S+V+L). Cuando la línea de Widom está habilitada, la región supercrítica se divide además en zonas de tipo líquido (L-like) y de tipo vapor (V-like).

###### Inicialización personalizada

Las pestañas BP Initialization y DP Initialization permiten definir parámetros iniciales personalizados (temperatura y presión iniciales, tamaños de paso y número máximo de puntos) para los algoritmos de trazado de las curvas de punto de burbuja y de punto de rocío. Use estas opciones cuando la inicialización automática predeterminada produzca curvas incompletas o no válidas.




![Utilidad Envolvente de fases (<em>Phase Envelope</em>).](images/screens58/cpui_penv.png)

*Utilidad Envolvente de fases (<em>Phase Envelope</em>).*



##### Envolvente binaria

La utilidad Envolvente binaria (*Binary Envelope*) es un generador de envolventes de fases especializado para ver diagramas específicos de dos componentes (T-x-y, P-x-y, etc.). Para el tipo de diagrama T-x-y, se pueden calcular diferentes líneas de equilibrio, según el paquete de propiedades y el algoritmo de flash seleccionados.




![Utilidad Envolvente binaria (<em>Binary Envelope</em>).](images/screens58/cpui_benv.png)

*Utilidad Envolvente binaria (<em>Binary Envelope</em>).*



#### Utilidades de electrolitos

DWSIM incluye tres utilidades a nivel de diagrama de flujo dedicadas a los sistemas de electrolitos acuosos. Se agregan al menú**Utilidades** (*Utilities*) siempre que el paquete de extensión Electrolytes está instalado. Las utilidades son independientes del paquete de propiedades asignado actualmente al diagrama de flujo: operan sobre sus propias bases de datos auxiliares (sidecar) de parámetros, de modo que los archivos JSON canónicos incluidos con DWSIM nunca se modifican.

- Electrolyte Phase Diagram: genera diagramas de solubilidad de sales y diagramas de fases para sistemas de electrolitos acuosos binarios y ternarios con el modelo eNRTL o con el modelo UNIQUAC extendido.

- Extended UNIQUAC Parameter Fitting: ajusta por regresión los parámetros de volumen/superficie de UNIQUAC (r, q) y las energías de interacción binaria (u<sup>0</sup>, u<sup>T</sup>) a datos de coeficiente de actividad iónico medio, coeficiente osmótico y solubilidad.

- eNRTL Parameter Fitting: ajusta por regresión los parámetros de interacción agua–electrolito ( $\tau_{w,ca}$ , $\tau_{ca,w}$ ) y, opcionalmente, el parámetro de no aleatoriedad $\alpha$ a los mismos tipos de datos.

##### Diagrama de fases de electrolitos

La utilidad Electrolyte Phase Diagram dibuja curvas de solubilidad de sales y diagramas de equilibrio de la fase líquida a temperaturas especificadas por el usuario para sistemas binarios sal/agua y para algunos sistemas ternarios. Tanto el modelo eNRTL como el UNIQUAC extendido (*Extended UNIQUAC*) se pueden seleccionar como motor de coeficientes de actividad; en ambos casos, la utilidad lee los valores de los parámetros directamente de las bases de datos JSON de la extensión Electrolytes. Los diagramas se generan con OxyPlot y se pueden exportar como imágenes PNG o como datos tabulares separados por comas para usarlos en herramientas externas.

Flujo de trabajo típico:

1.  Seleccione el modelo de coeficientes de actividad (eNRTL o UNIQUAC extendido).

2.  Elija la sal (o el par de sales) de interés en la base de datos integrada.

3.  Elija el tipo de diagrama (solubilidad frente a temperatura, ternario isotérmico, coeficiente de actividad medio frente a molalidad, coeficiente osmótico frente a molalidad).

4.  Defina la temperatura (o el intervalo de temperaturas) y el intervalo de molalidad.

5.  Haga clic en**Generar** (*Generate*) para construir el diagrama.

##### Ajuste de parámetros de UNIQUAC extendido

La herramienta de ajuste de UNIQUAC extendido (*Extended UNIQUAC*) ajusta por regresión los parámetros del modelo UNIQUAC extendido a datos experimentales de un único sistema binario sal/agua a una sola temperatura. Se puede usar simultáneamente cualquier combinación de los siguientes tipos de datos:

- Coeficiente de actividad iónico medio $\gamma_{\pm}$ en función de la molalidad.

- Coeficiente osmótico $\phi$ en función de la molalidad.

- Producto de solubilidad $K_{\mathrm{sp}}$ en la saturación (residuo en espacio logarítmico).

El usuario introduce la estequiometría de la sal (nombres de las especies, cargas, coeficientes estequiométricos), los parámetros UNIQUAC $r$ y $q$ de los iones, un conjunto base de parámetros de interacción y la lista de pares de interacción que se van a ajustar (energía base $u_{ij}^{0}$ y/o coeficiente de temperatura $u_{ij}^{T}$ , consulte la Ec. $u_{ij}(T)=u_{ij}^{0}+u_{ij}^{T}(T-298.15)$ ). Los puntos experimentales se introducen en una tabla, con pesos por punto e indicadores de cuáles de $\gamma_{\pm}$ , $\phi$ y $K_{\mathrm{sp}}$ se aplican.

La optimización se realiza con un simplex de Nelder–Mead con límites que minimiza la suma de los cuadrados de los residuos relativos en todos los tipos de datos habilitados. El progreso se informa en un registro en tiempo real, y las curvas experimentales y calculadas de $\gamma_{\pm}$ y $\phi$ se trazan una al lado de la otra con los puntos experimentales. El comando**Guardar sidecar…** (*Save sidecar…*) escribe los parámetros ajustados en un archivo JSON elegido por el usuario (sidecar), de modo que la base de datos canónica`ExtendedUNIQUAC_Parameters.json` incluida con DWSIM nunca se sobrescribe. El paquete de propiedades UNIQUAC extendido puede cargar los archivos sidecar en tiempo de ejecución como sustituciones.

##### Ajuste de parámetros de eNRTL

La herramienta de ajuste de eNRTL es la contraparte electrolito-NRTL de la herramienta de UNIQUAC extendido (*Extended UNIQUAC*) y comparte la misma interfaz de usuario, el mismo solver, los mismos gráficos y las mismas convenciones de persistencia en archivos sidecar. Los parámetros ajustables son las dos energías de interacción asimétricas agua–electrolito $\tau_{w,ca}$ (agua alrededor del par catión–anión) y $\tau_{ca,w}$ (par iónico alrededor del agua) y, opcionalmente, el parámetro de no aleatoriedad $\alpha$ . Los valores base se pueden cargar desde la base de datos integrada`ENRTL_Parameters.json` mediante el botón**Populate**; el usuario puede editar las estimaciones iniciales, los límites inferior/superior y un indicador de si el parámetro está activo en la regresión.

Al igual que con la herramienta de UNIQUAC extendido, la función objetivo es la suma de los cuadrados de los residuos relativos sobre los datos de $\gamma_{\pm}$ , $\phi$ y $K_{\mathrm{sp}}$ habilitados en la tabla de datos experimentales, y se minimiza con un simplex de Nelder–Mead con límites. Los parámetros ajustados se escriben en un archivo JSON sidecar que el paquete de propiedades eNRTL puede cargar en tiempo de ejecución.

