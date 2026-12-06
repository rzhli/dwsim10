# Interfaz principal

#### Pantalla de bienvenida

DWSIM se abre con una pantalla de bienvenida. Esta pantalla está en la misma ventana que las propias simulaciones: la primera simulación que cree o abra la reemplaza, y la pantalla vuelve a aparecer cuando se cierra la última simulación.

La columna de la izquierda agrupa todo lo que se puede hacer antes de que exista una simulación:

- **Modelado de procesos** (*Process Modeling*) - Crear nuevo (*Create New*), Crear nuevo con el asistente (*Create New with Wizard*), Create New with AI Assistant y Cargar archivo (*Load File*).

- **Creación de componentes de usuario / regresión de datos** (*User Compound Creation / Data Regression*) - crear un nuevo estudio de regresión de datos o cargar uno desde un archivo, crear un compuesto a mano, crear rápidamente un sólido o iniciar el asistente de creación de compuestos.

- **Documentación** (*Documentation*) - esta guía del usuario en formato HTML y PDF, los tutoriales en línea, los recursos de aprendizaje, la lista de publicaciones y la documentación de la API.

- **Apoyar/patrocinar** (*Support/Sponsor*) - GitHub Sponsors, Patreon y Buy Me a Coffee.

- **Aplicación** (*Application*) - Preferencias (*Preferences*) y Acerca de DWSIM (*About DWSIM*).

La parte derecha tiene cuatro pestañas:

- **Archivos recientes** (*Recent Files*) - las últimas quince simulaciones que se abrieron, empezando por la más reciente. Haga doble clic en una para abrirla. La lista se puede vaciar desde Archivo \> Abrir recientes \> Borrar lista (*File \> Open Recent \> Clear List*).

- **Ejemplos** (*Samples*) - las simulaciones de ejemplo que se incluyen con DWSIM.

- **Diagramas de flujo de FOSSEE** (*FOSSEE Flowsheets*) - los diagramas de flujo aportados al Proyecto de diagramas de flujo de FOSSEE (*FOSSEE Flowsheeting Project*). Al hacer doble clic en uno, se descarga y se abre.

- **Biblioteca de casos** (*Case Library*) - los casos resueltos de la Biblioteca de casos de DWSIM, una colección en línea; la lista se descarga cuando se abre la pestaña. Al hacer doble clic en un caso, se descarga y se abre.




![La pantalla de bienvenida de DWSIM.](images/screens102/Captura de tela 2026-08-21 101615.png)

*La pantalla de bienvenida de DWSIM.*



#### La ventana de simulación

Las simulaciones se abren como pestañas de una única ventana, no como ventanas separadas. La pestaña que está al frente proporciona la barra de menús, las barras de herramientas y los paneles, y el título de la ventana muestra su nombre. Cuando desee ver dos simulaciones una al lado de la otra, puede arrastrar una pestaña fuera de la ventana y volver a soltarla dentro después. Al cerrar una pestaña se pide confirmación, porque los cambios sin guardar se pierden.

Una nueva simulación comienza con un diagrama de flujo vacío y con el **Asistente de configuración de la simulación** (*Simulation Setup Wizard*) encima de él.




![Una nueva simulación con el Asistente de configuración de la simulación (<em>Simulation Setup Wizard</em>).](images/screens102/Captura de tela 2026-08-21 101702.png)

*Una nueva simulación con el Asistente de configuración de la simulación (<em>Simulation Setup Wizard</em>).*



#### Paneles

La ventana de simulación es un conjunto de paneles acoplables. Cualquiera de ellos se puede redimensionar, mover a otro borde, apilar como pestaña junto a otro panel o fijar para que se contraiga en una franja cuando no está en uso. La disposición predeterminada es:

- **Editor** (izquierda) - el editor de propiedades del objeto seleccionado en el diagrama de flujo. Las corrientes y las operaciones unitarias abren un editor organizado como el de la Interfaz clásica (*Classic UI*); los demás objetos usan un editor genérico con las pestañas Conexiones, Propiedades, Custom Properties, Dinámica, Resultados y Apariencia, que muestra solo las pestañas que corresponden.

- **Diagrama de flujo** (*Flowsheet*) (centro) - el diagrama de flujo del proceso.

- **Resultados** (*Results*) (centro) - la lista de objetos del diagrama de flujo, con una tabla de propiedades y un informe de texto del objeto seleccionado.

- **Corrientes de materia** (*Material Streams*) (centro) - una columna por corriente de materia y una fila por propiedad. Las propiedades especificadas de las corrientes de alimentación se pueden editar directamente en esta tabla.

- **Hoja de cálculo** (*Spreadsheet*) (centro) - una hoja de cálculo cuyas celdas pueden leer del diagrama de flujo y escribir en él.

- **Administrador de dinámica** (*Dynamics Manager*) (centro) - conjuntos de eventos, matrices de causa y efecto, integradores y programaciones.

- **Objetos** (*Objects*) (derecha) - la paleta de objetos, agrupada por categoría. Los objetos se agregan arrastrándolos al diagrama o haciendo doble clic en ellos.

- **Registro** (*Log*) (abajo) - los mensajes del solver y de la aplicación, con los más recientes primero.

- **Controles del integrador** (*Integrator Controls*) (abajo) - ejecuta una programación de simulación dinámica.

Los paneles se muestran y se ocultan desde el menú **Ver** (*View*). Su disposición se guarda dentro del archivo de la simulación, de modo que un diagrama de flujo se vuelve a abrir con la disposición con la que se guardó. La Interfaz clásica guarda su propia disposición en el mismo archivo, y ninguna de las dos interfaces altera la de la otra.

#### Menús y barras de herramientas

La barra de menús pertenece a la simulación que está al frente:

- **Archivo** (*File*) - nuevo, abrir y archivos recientes, guardar y guardar como, exportar el diagrama de flujo como imagen PNG, dibujo SVG o archivo PDF, y cerrar.

- **Editar** (*Edit*) - deshacer y rehacer, los comandos del portapapeles y de selección, clonar y desconectar, y las dos ventanas de configuración: Configuración de la simulación (*Simulation Settings*) (Alt+M) y Configuración general (*General Settings*) (Alt+G).

- **Solver** - Resolver (F5), Forzar cálculo (*Force Solve*) y Abortar, además de los interruptores Calculador del diagrama de flujo activo (*Flowsheet Calculator Active*) (F6) y Solver de ajuste simultáneo (*Simultaneous Adjust Solver*) (F7).

- **Insertar** (*Insert*) - corrientes de materia y de energía, tablas de propiedades, tablas maestras de propiedades, tablas de hoja de cálculo, gráficos y bloques de texto.

- **Herramientas** (*Tools*) - el administrador de extensiones de operaciones unitarias, las herramientas de creación de compuestos y de caracterización de petróleo, el administrador de reacciones, la regresión de datos, el administrador de scripts, el editor de sistemas de unidades, los informes del inspector y las herramientas de IA.

- **Dinámica** (*Dynamics*) - el interruptor del modo dinámico, el administrador de dinámica, los controles del integrador y la herramienta de sintonización de controladores PID.

- **Utilidades** (*Utilities*) - los cálculos independientes que se describen más adelante en esta parte.

- **Análisis** (*Flowsheet Analysis*) - el análisis de sensibilidad, el optimizador multivariable, el resumen de balances de masa y energía y el gráfico de propiedades.

- **Resultados** (*Results*) - el visor de informes Markdown.

- **Plugins** - los plugins que se encuentran en la carpeta de plugins, junto a la aplicación.

- **Ver** (*View*) - mostrar u ocultar el panel Editor, la paleta de objetos, el panel Registro y la subbarra de herramientas, cerrar todos los editores abiertos, y los comandos de zoom.

- **Ayuda** (*Help*) - la guía del usuario, el soporte, el informe de errores y la ventana Acerca de.

Las extensiones instaladas agregan sus propias entradas a los menús Archivo, Editar, Ver, Herramientas, Utilidades, Dinámica, Resultados y Ayuda, según la categoría que declara cada una.

La barra de herramientas principal, debajo del menú, se divide en grupos: guardar y configuración de la simulación; el solver de estado estacionario, con el interruptor del calculador, Forzar cálculo, Resolver y Abortar; deshacer y rehacer; el solver dinámico; los **estados del diagrama de flujo**, donde la solución actual se puede almacenar con un nombre, restaurar más tarde o eliminar; y los comandos de zoom, conectar, eliminar e inspector.

Una segunda barra de herramientas, que está oculta de forma predeterminada y se activa desde Ver \> Mostrar subbarra de herramientas (*View \> Show Sub-Toolbar*), contiene los interruptores Cuadrícula (*Grid*), Ajustar (*Snap*) y Selección múltiple (*Multi-Select*), los ocho comandos de alineación y espaciado, y un cuadro que busca un objeto por su nombre y lo muestra en la vista.

La barra de estado, en la parte inferior de la ventana, informa la última acción a la izquierda y el nivel de zoom actual a la derecha.

#### Apariencia

El aspecto de la aplicación se define en la pestaña **Interfaz** (*Interface*) de la ventana Preferencias (*Preferences*):

- **Tema** (*Theme*) - Claro (*Light*), Oscuro (*Dark*) o Predeterminado del sistema (*System default*). Los temas Claro y Oscuro se recuerdan entre sesiones y se aplican desde la pantalla de presentación en adelante.

- **Factor de escala** (*Scaling Factor*) - entre 0.2 y 3.0, para pantallas de alta densidad. Surte efecto la próxima vez que se inicia DWSIM.

- **Culture** - inglés, portugués (Brasil), alemán, español, ruso, francés y chino simplificado.

Los tamaños de fuente que usan los editores de objetos y los informes de texto están en la pestaña **Diagrama de flujo** (*Flowsheet*) de la misma ventana.

