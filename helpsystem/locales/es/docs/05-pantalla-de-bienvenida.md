# Pantalla de bienvenida

Cuando DWSIM se inicia, muestra la pantalla de bienvenida (Figura [1](#fig:figura-boasvindas)). La pantalla ocupa la ventana principal hasta que usted crea o abre una simulación. Puede cerrarla con el botón de su esquina superior derecha, y el menú Ver \> Pantalla de inicio (*View \> Home Screen*) la vuelve a mostrar.



<a id="fig:figura-boasvindas"></a>
![La Página de inicio (<em>Start Page</em>) de la pantalla de bienvenida de DWSIM.](images/screens110/welcome_classic.png)

*Figura 1: La Página de inicio (<em>Start Page</em>) de la pantalla de bienvenida de DWSIM.*



La barra de la izquierda muestra el nombre y la versión de DWSIM y las cuatro páginas de la pantalla. En la parte inferior de la barra, DWSIM muestra su nivel de membresía y un enlace que compara los niveles. Las cuatro páginas son las siguientes:

- **Página de inicio (*Start Page*):** Esta página muestra las últimas simulaciones que usted abrió, en una fila, y las tarjetas que inician las tareas principales. Las tarjetas están en cinco grupos: Simular (*Simulate*), Seguridad y alivio (*Safety and Relief*), Flujo y producción (*Flow and Production*), Operación de planta (*Plant Operation*) y Datos (*Data*).

- **Archivos recientes (*Recent Files*):** Esta página lista todas las simulaciones que usted abrió recientemente. Cuando hace clic en una, el panel de la derecha muestra su paquete de propiedades, sus compuestos y un resumen del diagrama de flujo, y un doble clic la abre.

- **Ejemplos y casos (*Examples and Cases*):** Esta página lista los ejemplos instalados con DWSIM y los casos de la Biblioteca de casos (*Case Library*) en línea (Figura [2](#fig:welcome-examples)). Puede filtrarlos por industria, por tipo de estudio y por origen. Los enlaces junto al filtro de origen abren el repositorio de la Biblioteca de casos y la página donde puede contribuir con un caso.

- **Aprender (*Learn*):** Esta página enlaza esta guía del usuario en PDF y en HTML, los tutoriales en línea, la documentación de la API, la literatura sobre DWSIM y la página donde puede apoyar el proyecto.



<a id="fig:welcome-examples"></a>
![La página Ejemplos y casos (<em>Examples and Cases</em>) de la pantalla de bienvenida.](images/screens110/welcome_examples_classic.png)

*Figura 2: La página Ejemplos y casos (<em>Examples and Cases</em>) de la pantalla de bienvenida.*



Cuando usted hace clic en una tarjeta, DWSIM abre un asistente corto. El asistente pide los pocos datos que la tarea necesita, construye el diagrama de flujo y luego abre la herramienta. Las tarjetas son las siguientes:

- **Nueva simulación (*New Simulation*):** Usted elige los compuestos, el paquete de propiedades y un proceso típico, y DWSIM parte de un diagrama de flujo listo.

- **Nueva simulación dinámica (*New Dynamic Simulation*):** El asistente convierte un diagrama de flujo en estado estacionario ya convergido en un modelo dinámico con controladores, eventos y un integrador.

- **Desde un dibujo u otro simulador (*From a Drawing or Another Simulator*):** DWSIM construye el diagrama de flujo a partir de un PFD o de un P&ID, o importa una simulación hecha en otro simulador. La tarjeta aparece cuando la importación de dibujos o la importación de simulaciones está instalada.

- **Descríbalo al asistente de IA (*Describe It to the AI Assistant*):** Usted describe el proceso con sus propias palabras, y el asistente construye el diagrama de flujo. La tarjeta aparece cuando el asistente de IA está instalado.

- **Estudio de despresurización (*Depressurization Study*):** El estudio sigue la presión y la temperatura de un recipiente durante la despresurización, con o sin fuego.

- **Red de antorcha (*Flare Network*):** Usted evalúa una red de antorcha existente, o diseña una nueva a partir de las cargas de alivio. Esta tarjeta necesita el nivel 3.

- **Sistema contra incendios (*Fire Water System*):** Usted diseña o verifica un sistema de hidrantes, rociadores, diluvio o espuma según la norma del sitio. Esta tarjeta necesita el nivel 3.

- **Estudio de seguridad de procesos (*Process Safety Study*):** Usted realiza un HAZOP, un análisis preliminar de peligros, un LOPA o una gestión del cambio sobre un diagrama de flujo. Esta tarjeta necesita el nivel 2.

- **Producción integrada (*Integrated Production*):** DWSIM acopla el yacimiento, los pozos y la red de recolección hasta la entrada de la planta. Esta tarjeta necesita el nivel 3.

- **Gemelo digital (*Digital Twin*):** Usted conecta un diagrama de flujo a los datos de la planta y sigue el proceso mientras opera. Esta tarjeta necesita el nivel 3.

- **Entrenamiento de operadores (*Operator Training*):** Usted construye un simulador de entrenamiento de operadores a partir de un diagrama de flujo dinámico, con una HMI y ejercicios guiados. Esta tarjeta necesita el nivel 3.

- **Compuestos y datos (*Compounds and Data*):** Usted crea compuestos y sólidos, regresa parámetros de interacción y gestiona las bases de datos de compuestos.

Si una tarjeta necesita un nivel de membresía, muestra el nivel en una insignia (L2 o L3). Cuando su nivel es menor que el que la tarjeta necesita, la tarjeta también muestra un candado, y un clic en ella abre la comparación de los niveles.

En la ventana principal de DWSIM se muestran los siguientes elementos:

- ***Barra de menús***, con botones para abrir/guardar/crear simulaciones y casos del creador de componentes y de regresión de datos, configurar la simulación activa y las preferencias generales, iniciar herramientas, configurar el modo de vista de las ventanas secundarias, etc.;

- ***Barra de botones,*** para abrir, guardar y crear nuevas simulaciones en estado estacionario y casos del creador de componentes y de regresión de datos.

Hay varias formas de acceder a las operaciones más comunes con los archivos de simulación y los casos del creador de componentes/regresión de datos - abrir, guardar y crear. En las próximas secciones se le guiará por algunos pasos necesarios para crear y configurar una simulación en estado estacionario, un caso del creador de compuestos y/o un caso de regresión de datos.

