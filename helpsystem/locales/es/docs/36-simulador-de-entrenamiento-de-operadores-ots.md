# Simulador de entrenamiento de operadores (OTS)

#### Qué es

Un simulador de procesos responde a la pregunta *¿qué haría la planta?* Un simulador de entrenamiento de operadores plantea otra: *¿qué haría el operador?* El simulador de entrenamiento de operadores (OTS) convierte un diagrama de flujo dinámico de DWSIM en un equipo de entrenamiento. Un instructor opera la planta a la velocidad elegida, la congela mientras explica, inyecta fallas y califica al alumno. El alumno opera la planta desde una pantalla de sala de control con faceplates, alarmas, tendencias y enclavamientos, y nunca ve el diagrama de flujo. Los simuladores de entrenamiento de este tipo son una práctica estándar en las industrias de procesos, y las razones para usarlos (arranques más seguros, menos paradas por disparo, operadores que ya vieron la situación anormal antes de que ocurra) están bien documentadas .

El OTS forma parte de DWSIM Patreon, nivel 3 (Premium+), en ambas interfaces: la interfaz clásica en Windows y la interfaz multiplataforma en Windows, Linux y macOS. Una vez que la suscripción está activa, aparece en la barra de menú principal un menú **OTS** (*Operator Training*) con cinco entradas: **Estación del instructor** (*Instructor Station*), **Panel del operador** (*Operator Panel*), **Pantallas del operador** (*Operator Screens*), **Editor de pantallas del operador** (*Operator Screens Designer*) y **Estación del operador (remota)** (*Operator Station (Remote)*). Los archivos, los escenarios y las pantallas son los mismos en ambas interfaces, de modo que un instructor que usa una de ellas puede entregar un caso a un alumno que usa la otra.

El sistema tiene seis partes, todas construidas sobre el diagrama de flujo dinámico descrito anteriormente en este capítulo:

- **La sesión de entrenamiento**, que controla el reloj: una integración a un ritmo marcado por un factor de velocidad, congelamiento y paso a paso, instantáneas y retroceso, y un registro de todo lo que ocurre.

- **La Estación del instructor**, la ventana desde la que el instructor conduce la sesión: escenarios, fallas, instantáneas, el registro y la calificación.

- **El lado del operador**: un Panel del operador generado, con un mosaico por cada controlador, válvula y equipo, y Pantallas del operador diseñadas que se parecen al P&ID de la planta, ambos con faceplates, una franja de alarmas y tendencias.

- **Alarmas y enclavamientos**: un resumen de alarmas con reconocimiento, y un sistema de seguridad con lógica de disparo, retención (latching), bypass, reinicio y primera alarma (first-out).

- **Salidas de la sesión**: un servidor OPC UA para HMI externas y bancos de prueba de PLC, y estaciones de operador remotas que replican la sesión en otras PC.

- **Un solver de red presión-flujo** que balancea en cada paso los flujos a través de válvulas en serie y alrededor de mezcladores.

Los escenarios, las pantallas del operador y la lógica de enclavamientos se almacenan dentro del archivo del diagrama de flujo (.dwxmz). Si guarda el diagrama de flujo después de editar cualquiera de ellos, un colega que abra el mismo archivo obtendrá los mismos ejercicios, pantallas y disparos.

Las secciones siguientes siguen el orden en que se prepararía un curso: preparar la planta, aprender los controles del instructor, agregar fallas, agruparlas en escenarios con calificación, construir lo que ve el alumno y, por último, ejecutar una sesión. En el sitio DWSIM Tutorials, en la sección Operator Training, hay disponible un curso práctico completo con una planta de ejemplo.

#### Preparación del modelo de la planta

Un simulador de entrenamiento es tan bueno como la planta que tiene detrás. En el modo dinámico, dos tipos de objetos se reparten el trabajo: los **equipos con retención** (holdups; separadores, tanques, bombas, calentadores, enfriadores, intercambiadores de calor, reactores) acumulan masa y energía y fijan la presión de las corrientes que los rodean; las **válvulas** convierten una diferencia de presión en un flujo mediante la ecuación de Kv. Por lo tanto, una corriente entre un equipo con retención y una válvula tiene una presión dada por el equipo y un flujo dado por la válvula. Las corrientes de alimentación y de producto que no están conectadas a nada por uno de sus lados conservan la especificación que usted les da: una presión fija (un cabezal) o un flujo fijo.

Antes de que el OTS pueda usar un diagrama de flujo, recorra una vez esta lista:

1.  Resuélvalo primero en estado estacionario. Una corrida dinámica necesita un punto de partida consistente.

2.  Asigne a cada equipo con retención un volumen y una altura (pestaña Dinámica (*Dynamics*) del editor del objeto). Los recipientes tienen un volumen cero por defecto, lo que produce picos de presión inmediatos.

3.  Ponga cada válvula de control en un modo Kv (Kv general, líquido, gas o vapor de agua) e ingrese un Kv realista; la herramienta de dimensionamiento en estado estacionario de la válvula le da uno. Configure la relación apertura/Kv y, si desea un actuador realista, una constante de tiempo y un retardo.

4.  Asigne a las bombas una conductancia de flujo, un volumen, una velocidad nominal y una velocidad objetivo, para que un disparo pueda detenerlas; agregue inercia y par del motor si desea una desaceleración por inercia.

5.  Configure las especificaciones de las corrientes: Flujo en las alimentaciones fijas y Presión en todas las demás.

6.  Agregue un indicador (analógico, digital o de nivel) para cada variable que el alumno deba ver, con sus límites de alarma LL, L, H y HH.

7.  Cree un programa con un integrador y un paso (5 s es un buen comienzo), ejecútelo durante unos minutos de tiempo simulado y almacene el estado resultante como el estado inicial del diagrama de flujo del programa. El OTS restaura este estado cada vez que una sesión comienza desde cero; sin él, cada corrida comienza donde terminó la anterior.

8.  Guarde el archivo.




![La planta de ejemplo del curso de tutoriales en modo dinámico: un separador gas-líquido con un lazo de presión, un lazo de nivel, tres válvulas Kv y cinco indicadores.](images/screens_ots/01_01_flowsheet.png)

*La planta de ejemplo del curso de tutoriales en modo dinámico: un separador gas-líquido con un lazo de presión, un lazo de nivel, tres válvulas Kv y cinco indicadores.*



#### La Estación del instructor

La Estación del instructor (*Instructor Station*) controla la sesión de entrenamiento. Ábrala desde el menú OTS (*Operator Training*); la ventana puede permanecer abierta junto al diagrama de flujo, y las ventanas del alumno son independientes.




![La Estación del instructor (<em>Instructor Station</em>): la barra de herramientas, la línea de estado y la pestaña Escenarios (<em>Scenarios</em>).](images/screens_ots/02_01_instructor.png)

*La Estación del instructor (<em>Instructor Station</em>): la barra de herramientas, la línea de estado y la pestaña Escenarios (<em>Scenarios</em>).*



##### La barra de herramientas

|  |  |
|:---|:---|
| **Control** | **Qué hace** |
| **Iniciar (*Start*)** | Inicia una sesión desde cero: restaura el estado inicial del programa, reinicia las alarmas, las tendencias y la calificación, y comienza a ejecutar. Después de Congelar, el mismo botón reanuda la sesión. |
| **Congelar (*Freeze*)** | Se detiene al final del paso actual y conserva todo. Úselo para explicar algo, para tomar una instantánea o antes de restaurar una. |
| **Paso (*Step*)** | Resuelve exactamente un paso. Si la sesión está inactiva, también inicia una sesión desde cero. |
| **Detener (*Stop*)** | Termina la sesión. El siguiente Iniciar comienza de nuevo desde el estado inicial. |
| **Velocidad (x) (*Speed (x)*)** | Segundos simulados por segundo de reloj real, de 0.1 a 20. Con un paso de 5 s, 1x significa un paso cada 5 s de su tiempo y 10x, un paso cada 0.5 s. Se puede cambiar durante la ejecución. |
| **Cronograma (*Schedule*)** | El programa de dinámica que ejecuta la sesión (su integrador, su estado inicial y su lista de eventos). |
| **Diagrama de flujo en modo de panel de control (*Flowsheet in control panel mode*)** | Cambia la ventana del diagrama de flujo al modo de panel de control, en el que el alumno puede manipular controladores y válvulas sobre el dibujo. Las ventanas del operador descritas más adelante son mejores para el alumno; esta casilla sirve para demostraciones rápidas. |
| **Panel del operador..., Enclavamientos..., OPC UA..., Estaciones... (*Operator panel..., Interlocks..., OPC UA..., Stations...*)** | Abren el panel del operador, el editor de enclavamientos, el servidor OPC UA y la ventana de estaciones remotas. |
| **Red P-F (*P-F network*)** | Activa (opción predeterminada) o desactiva el solver de red presión-flujo. |

##### La línea de estado

Mientras la sesión se ejecuta, la línea de estado muestra algo como *RUNNING, Time 00:02:35, Step 31, 180 ms/step, Overruns 0, Failed steps 0, Alarms 1, Network: no junctions*. Time es el tiempo simulado desde Iniciar. Los milisegundos por paso indican cuánto tardó el último paso en tiempo de reloj real; la sesión espera durante el resto del presupuesto del paso, que es el paso dividido por el factor de velocidad. **Excesos de tiempo** (*Overruns*) cuenta los pasos que tardaron más que su presupuesto. Unos pocos son inofensivos; si aparecen de forma continua, significa que el factor de velocidad es mayor que lo que la PC puede entregar, así que redúzcalo o aumente el paso de integración en el Administrador de dinámica (*Dynamics Manager*). **Pasos fallidos** (*Failed steps*) cuenta los pasos que el solver no pudo completar.

##### Instantáneas y retroceso

La pestaña **Instantáneas** (*Snapshots*) almacena y restaura el estado completo de la planta. **Guardar instantánea** (*Save snapshot*), con un nombre, solo funciona mientras la sesión está congelada. **Restaurar** (*Restore*) devuelve la planta a una instantánea y deja la sesión congelada para que pueda reanudarla desde allí. **Retroceder** (*Backtrack*) hace retroceder la planta un número de segundos simulados mediante el historiador, lo que requiere **Enable historian** en el Administrador de dinámica (*Dynamics Manager*). Las instantáneas son estados almacenados comunes del diagrama de flujo, por lo que se guardan con el archivo y pueden servir como estado inicial de un escenario.

Un buen uso del retroceso: cuando el alumno acaba de hacer un movimiento incorrecto, congele, retroceda 60 segundos, explique y reanude. El registro conserva ambos intentos.

##### El registro

La pestaña **Registro** (*Journal*) enumera todo lo que ocurrió, con su tiempo simulado y su tiempo de reloj real, en categorías que se pueden filtrar: Sesión (*Session*; inicio, parada, reanudación, escenario cargado, estaciones que se conectan), Instructor (congelamiento, paso, instantáneas, retroceso, fallas activadas a mano), Operador (*Operator*; cambio del punto de consigna, controlador a manual, válvula abierta, bomba arrancada, alarma reconocida), Alarma (*Alarm*; activa o despejada, con el valor), Disparo (*Trip*; enclavamiento disparado, reiniciado, puenteado, primera alarma), Falla (*Malfunction*; armada, activada, despejada) y Solver (pasos que fallaron y el motivo, notas de la red). **Exportar CSV** (*Export CSV*) escribe la lista completa para la sesión de análisis posterior (debriefing).

Las acciones del operador se detectan de dos maneras. Todo lo que se hace a través de las ventanas del OTS se registra directamente con la redacción del alumno, por ejemplo *PID-012 set point -\> 2.5 bar*. Los cambios realizados en el diagrama de flujo en modo de panel de control se detectan comparando los controladores, las válvulas y los interruptores entre un paso y el siguiente.

##### Cuando falla un paso

Las resoluciones dinámicas fallan de vez en cuando: un flash no converge, un recipiente se vacía. El integrador estándar se detiene. En cambio, la sesión del OTS restaura el estado anterior al paso, escribe *Step failed to solve, plant held at the last good state* con el motivo en la categoría Solver, lo cuenta en Pasos fallidos e intenta el siguiente paso. Después de diez fallas consecutivas, la sesión se congela a sí misma e indica el motivo, para que una planta averiada no se descontrole mientras usted habla con el alumno. Las causas habituales son una válvula completamente cerrada en una alimentación de flujo fijo o un equipo con retención que se vació.

#### Fallas

Una sesión de entrenamiento trata de cosas que salen mal. El instructor inyecta fallas en la planta en ejecución desde la pestaña **Fallas** (*Malfunctions*): una válvula que se atasca, una bomba que se dispara, un sensor que miente. Seleccione el objeto del diagrama de flujo (la lista de fallas muestra entonces solo los tipos que se aplican a él; las dos fallas de toda la planta aparecen cuando no hay ningún objeto seleccionado), fije una **gravedad** (*severity*) de 0 a 1 y una **rampa** (*ramp*) en segundos simulados durante la cual se desarrolla la falla (cero significa un cambio en escalón), y presione **Activar** (*Activate*). **Desactivar** (*Deactivate*) elimina la falla y la planta se recupera hasta donde la física lo permite.

Las fallas se pueden activar mientras la sesión se ejecuta o mientras está congelada. Se aplican al comienzo de cada paso, antes de que actúen los controladores, de modo que un controlador no puede deshacerlas.




![La pestaña Fallas (<em>Malfunctions</em>) con una falla activa de válvula de nivel atascada.](images/screens_ots/03_01_malfunctions_tab.png)

*La pestaña Fallas (<em>Malfunctions</em>) con una falla activa de válvula de nivel atascada.*



|  |  |  |
|:---|:---|:---|
| **Falla** | **Se aplica a** | **Qué ocurre** |
| Válvula atascada (*Valve stuck*) | Válvula | El vástago se detiene donde está. La válvula rechaza lo que escribe el controlador, de modo que la apertura que se muestra es la real. |
| Valve fails closed, fails open (la válvula falla cerrada o falla abierta) | Válvula | El vástago se desplaza hasta 0 % o 100 % a lo largo de la rampa e ignora al controlador mientras tanto. |
| Pase en la válvula (*Valve passing*) | Válvula | La válvula ya no cierra herméticamente: la apertura no puede bajar de la gravedad multiplicada por 100 %. |
| Disparo de bomba (*Pump trip*) | Bomba (*Pump*) | La velocidad objetivo pasa a cero y la bomba se desacelera al ritmo que permite su inercia; el aumento de presión sigue al cuadrado de la velocidad. Si se elimina la falla, el motor vuelve a arrancar. |
| Ensuciamiento del intercambiador (*Exchanger fouling*) | Intercambiador de calor | La resistencia de ensuciamiento crece a una tasa proporcional a la gravedad. |
| Pérdida de servicio (*Utility loss*) | Calentador, enfriador en modo de carga térmica fija | La carga térmica cae a (1 - gravedad) de su valor anterior, a lo largo de la rampa. |
| Sensor frozen, drift, bias, full scale, zero (sensor congelado, con deriva, con sesgo, a escala completa o en cero) | Transmisor | La lectura deja de actualizarse, deriva, tiene un desplazamiento o se fija en el extremo superior o inferior del rango. |
| Falla de energía eléctrica (*Power failure*) | Toda la planta | Todas las bombas se disparan y todos los calentadores y enfriadores pierden su carga térmica. |
| Falla de aire de instrumentos (*Instrument air failure*) | Toda la planta | Todas las válvulas de control van a su posición de falla (cerrada, salvo que figuren como fail-open). |

#### El bloque Transmisor

Los controladores y los indicadores de DWSIM leen el valor verdadero del proceso. Los instrumentos reales tienen retardos y tiempos muertos, agregan ruido y fallan. El **Transmisor** (*Transmitter*) es una operación unitaria que el OTS agrega a la paleta de objetos (su etiqueta comienza con XT-): se ubica entre una variable de proceso y quien la lee. En su editor, **Variable de proceso y alarmas...** (*Process value and alarms...*) abre el mismo editor que tiene un indicador, en el que se eligen el objeto y la propiedad que se van a medir, las unidades y los límites de alarma. El **rango** (span; bajo y alto, en unidades de visualización), una **constante de tiempo** de primer orden, un **tiempo muerto** y una desviación estándar de **ruido** completan el instrumento. Mientras la sesión se ejecuta, el editor muestra el valor verdadero y el valor medido uno al lado del otro.




![El editor del Transmisor (<em>Transmitter</em>).](images/screens_ots/03_02_transmitter.png)

*El editor del Transmisor (<em>Transmitter</em>).*



Para que un controlador lea el instrumento, abra el controlador y cambie su variable controlada al Monitored Value del transmisor. A partir de entonces, cada falla de sensor se convierte en una lección. Con un transmisor de presión congelado, el controlador cree que nada cambia, la presión real deriva y un indicador que todavía lee el valor verdadero no coincide con el faceplate; el alumno tiene que notar la discrepancia y pasar a manual. Con un transmisor que deriva, el controlador aleja lentamente la presión real del punto de consigna mientras su propia pantalla parece perfecta. Las alarmas de un transmisor se calculan sobre el valor medido, como en un DCS real.

#### Escenarios, objetivos y calificación

Un **escenario** es un ejercicio guardado: dónde comienza la planta, a qué velocidad corre el reloj, qué fallas entran y cuándo, y qué debe lograr el alumno para aprobar. Los escenarios se guardan dentro del archivo del diagrama de flujo, de modo que cualquier instructor que tenga el archivo puede ejecutar el mismo ejercicio. La pestaña **Escenarios** (*Scenarios*) los enumera; **Nuevo** (*New*) agrega uno, **Guardar todo** (*Save all*) los escribe en el diagrama de flujo, y **Cargar** (*Load*) convierte el escenario seleccionado en el escenario activo, restaura su estado inicial, arma sus fallas y reinicia sus objetivos.

Un escenario tiene un nombre y una descripción, un programa, un estado inicial (cualquier estado almacenado del diagrama de flujo, incluidas las instantáneas), un factor de velocidad inicial, una lista de **fallas programadas** (falla, objeto afectado, gravedad, rampa y el tiempo simulado después de Iniciar en el que se dispara) y una lista de **objetivos**.

Cada objetivo tiene un tipo, una condición (una etiqueta de destino, una propiedad, un operador de comparación y un valor; o un nivel de alarma de un indicador; o el nombre de un enclavamiento), puntos por cumplirlo y, en dos de los tipos, una penalización. Los plazos y los tiempos de permanencia son segundos simulados después de Iniciar; los valores están en las unidades de visualización del diagrama de flujo.

|  |  |  |
|:---|:---|:---|
| **Tipo** | **Se cumple cuando** | **Puntuación** |
| **Reach** | La condición se vuelve verdadera antes del plazo y se mantiene verdadera durante el tiempo de permanencia. | Todos los puntos si se cumple; cero si vence el plazo. |
| **Avoid** | La condición nunca se vuelve verdadera. | Cada ocurrencia cuesta la penalización; con una penalización de cero, una sola ocurrencia hace fallar el objetivo. |
| **KeepInRange** | La propiedad se mantiene entre Min y Max durante al menos la fracción requerida del ejercicio (90 % por defecto). | Cada segundo fuera del rango cuesta la penalización; la fracción decide si se aprueba o se falla. |
| **OperatorAction** | El alumno hace algo cuyo texto en el registro contiene el texto de la acción, antes del plazo. | Todos los puntos si se cumple. |

El texto que busca un objetivo OperatorAction es el texto que queda en el registro. Realice la acción una vez en el panel del operador, lea su línea en la pestaña Registro (*Journal*) y copie la parte que la identifica: *PID-012 set point* coincide con cualquier cambio del punto de consigna de ese controlador; *PID-012 mode -\> MANUAL* coincide con el paso a manual. Las penalizaciones nunca llevan un objetivo por debajo de cero.

Mientras se ejecuta el ejercicio, la pestaña **Ejercicio** (*Exercise*) muestra cada objetivo con su estado (pendiente, aprobado o fallido), los puntos obtenidos hasta el momento y un detalle como *outside for 42 s* o *met at 00:03:10*. **Finalizar el ejercicio y puntuar** (*End exercise and score*) congela la sesión y decide los objetivos pendientes según lo ocurrido hasta entonces: un Reach que no se cumplió falla, y un Avoid que nunca se disparó se aprueba. **Informe...** (*Report...*) abre el informe del ejercicio, un documento Markdown con la puntuación, el resultado de cada objetivo, los conteos (acciones del operador, alarmas activadas, disparos de enclavamientos, fallas inyectadas, pasos fallidos) y la línea de tiempo completa, listo para guardarse y entregarse al alumno.




![La pestaña Ejercicio (<em>Exercise</em>) durante un escenario.](images/screens_ots/04_02_exercise_tab.png)

*La pestaña Ejercicio (<em>Exercise</em>) durante un escenario.*



Algunas reglas permiten hacer buenos escenarios. Al principio, use una falla por escenario; combine fallas solo después de que el alumno maneje cada una por separado. Dé al alumno un minuto tranquilo antes de la primera falla. Use rampas: un cambio en escalón es un acertijo, una rampa es una planta. Califique lo que importa: un Avoid en la alarma HH, un KeepInRange en la especificación del producto, un OperatorAction para el paso del procedimiento que está enseñando. Sea generoso con el plazo la primera vez y redúzcalo en el escenario siguiente.

#### El Panel del operador y los faceplates

El alumno nunca necesita ver el diagrama de flujo. El **Panel del operador** (*Operator Panel*) es una ventana de sala de control que se construye automáticamente a partir de la planta: un mosaico por cada controlador, válvula, interruptor, bloque de entrada y equipo, una franja de alarmas y un reloj. Ábralo desde el menú OTS (*Operator Training*) o con **Panel del operador...** en la Estación del instructor (*Instructor Station*). En una sola PC, colóquelo en un segundo monitor; la sección sobre estaciones remotas explica cómo ejecutarlo en la PC del alumno. El reloj muestra el tiempo simulado y se vuelve ámbar con FROZEN o STOPPED cuando el instructor detiene la planta.




![El Panel del operador (<em>Operator Panel</em>) durante una excursión de presión, con un disparo activo.](images/screens_ots/05_01_operator_panel.png)

*El Panel del operador (<em>Operator Panel</em>) durante una excursión de presión, con un disparo activo.*



Un mosaico de controlador muestra PV, SP (escriba un valor y presione Enter), OUT, la salida manual (editable mientras el controlador está en manual) y el modo, con un botón para cambiar entre AUTO y MANUAL; el paso a manual se hace sin saltos. Un mosaico de válvula muestra la apertura (con *stuck* en rojo cuando una falla ha bloqueado el vástago), el flujo que la atraviesa y, o bien una entrada Set para una válvula manual, o bien una nota que indica que la mueve un controlador. Los mosaicos Switch e Input hacen lo mismo que los bloques del diagrama de flujo. Los mosaicos de equipos son valores de solo lectura con una o dos acciones: una bomba tiene una velocidad objetivo y botones Start/Stop, un calentador o enfriador en modo de carga térmica fija tiene una entrada Set duty, los recipientes muestran presión, temperatura y nivel, y las columnas muestran sus condiciones de tope y de fondo y sus cargas térmicas. Los indicadores muestran su valor monitoreado en sus propias unidades, con el nivel de alarma en rojo cuando están en alarma. La disposición sigue las recomendaciones habituales para las HMI de procesos : grises tranquilos, el valor del proceso en texto brillante y el color reservado para las alarmas.

Cada entrada, botón y conmutador pasa por la sesión como una **acción del operador**: se aplica al comienzo del paso siguiente y se escribe en el registro con la redacción del alumno, de modo que los objetivos pueden buscarla.

En las pantallas del operador que se describen a continuación, si hace clic en un símbolo de equipo, en una burbuja de instrumento o en un botón configurado para ello, se abre un **faceplate**: una pequeña ventana con el mismo mosaico que mostraría el panel para ese objeto. Los faceplates son la forma habitual de operar desde una pantalla de tipo P&ID, y el panel se reserva para una vista general.




![Un faceplate de controlador abierto desde su burbuja de instrumento en una pantalla del operador.](images/screens_ots/05_02_faceplate.png)

*Un faceplate de controlador abierto desde su burbuja de instrumento en una pantalla del operador.*



#### Pantallas del operador

El panel se genera; las **Pantallas del operador** (*Operator Screens*) se diseñan. Son páginas de tipo P&ID con símbolos de equipos, tuberías que cambian de color según la corriente, burbujas de instrumentos dibujadas según ISA-5.1 , valores en vivo, botones, tendencias y banderas que saltan de una pantalla a otra. Abra el **Editor de pantallas del operador** (*Operator Screens Designer*) desde el menú OTS (*Operator Training*).




![El Editor de pantallas del operador (<em>Operator Screens Designer</em>) con un widget de tendencia seleccionado.](images/screens_ots/06_01_designer.png)

*El Editor de pantallas del operador (<em>Operator Screens Designer</em>) con un widget de tendencia seleccionado.*



El editor tiene una lista de pantallas (una de ellas marcada como Inicio), una paleta de widgets, una lista de los objetos del diagrama de flujo, el lienzo (arrastre para mover, use los tiradores para cambiar el tamaño, la rueda para hacer zoom y el botón central para desplazarse) y una cuadrícula de propiedades para el widget seleccionado. **Importar disposición del diagrama de flujo** (*Import layout from flowsheet*) construye una primera pantalla a partir de lo que hay en el dibujo: un símbolo de equipo para cada operación unitaria en su posición del diagrama de flujo, y una tubería para cada corriente de materia, ya vinculada a la corriente y coloreada según la fase. A partir de allí, elimine lo que el operador no necesita y agregue lo que muestra una sala de control. **Guardar pantallas** (*Save screens*) las almacena en el archivo del diagrama de flujo.

|  |  |
|:---|:---|
| **Widget** | **Qué muestra o hace** |
| Equipment symbol | El dibujo del objeto en el diagrama de flujo, con hasta tres valores en vivo debajo; si se hace clic en él en la vista del operador, se abre su faceplate. |
| Value box | Una propiedad de un objeto, con sus unidades. |
| Text label, box | Texto estático; un rectángulo para agrupar elementos. |
| Tubería (*Pipe*) | Una polilínea con una punta de flecha. Si está vinculada a una corriente de materia, se colorea según la fase, la temperatura, la presión, la fracción de vapor o el flujo másico, con las mismas escalas que usa el diagrama de flujo; una corriente sin flujo se dibuja atenuada, de modo que una válvula cerrada se ve como una línea muerta. Hay estilos de línea para líneas de proceso, señales eléctricas (discontinuas), señales neumáticas y enlaces de software, como en un P&ID. |
| Navigation flag | Un botón con forma de etiqueta que abre otra pantalla. |
| Botón (*Button*) | Una acción sobre un objeto: abrir el faceplate, arrancar o detener una bomba, abrir o cerrar una válvula, o fijar una propiedad en un valor. |
| Bar indicator | Una barra vertical entre un mínimo y un máximo para una propiedad. |
| ISA instrument bubble | Un círculo (instrumento de campo), un círculo dentro de un cuadrado (pantalla compartida), un hexágono (computadora) o un rombo dentro de un cuadrado (PLC), con la marca de ubicación y el texto de la etiqueta; si está vinculada a un indicador o a un transmisor, muestra el valor en vivo y el nivel de alarma. Las burbujas también pueden quedar sin vincular, como un dibujo, para que la pantalla muestre la instrumentación tal como la documenta la planta. |
| Tendencia (*Trend*) | Un gráfico de registro continuo de hasta cuatro plumas en una ventana de tiempo. |

**Abrir vista del operador** (*Open operator view*) en el editor, o **Pantallas del operador** (*Operator Screens*) en el menú, abre el lado del alumno: la pantalla de inicio con los botones Inicio y Atrás, un selector de pantallas, el reloj, la línea de alarmas y botones para el panel de faceplates y el estado de los enclavamientos. Si se hace clic en un símbolo, se abre su faceplate; si se hace clic en una bandera, se cambia de pantalla; si se hace clic en un botón, se ejecuta su acción y se registra con el texto del botón.




![Una pantalla de vista general en la vista del operador, con burbujas de instrumentos, líneas de señal y una tendencia.](images/screens_ots/06_02_operator_view.png)

*Una pantalla de vista general en la vista del operador, con burbujas de instrumentos, líneas de señal y una tendencia.*



#### Alarmas

Las alarmas son la forma en que la planta le habla al operador. En el OTS provienen de los límites de alarma de los indicadores y transmisores (LL, L, H y HH, cada uno con su propia casilla de activación en el editor del objeto), se anuncian en el panel y en las pantallas, y se mantienen en un **resumen de alarmas** con la disciplina de reconocimiento de una sala de control, en el espíritu de ISA-18.2 y EEMUA 191 .

El indicador calcula sus banderas de alarma en cada paso; la sesión observa las banderas y convierte cada cambio en un registro de alarma y en una línea del registro de la sesión, por ejemplo *PIT-001 H alarm ACTIVE (value 752.3 kPa)* y luego *PIT-001 H alarm cleared*. HH y LL tienen prioridad alta, y H y L tienen prioridad baja. Una alarma sale del resumen solo cuando ha vuelto a la normalidad y además fue reconocida. Si una alarma vuelve a la normalidad antes de que alguien la reconozca, permanece en la lista como *normal, unacked*, de modo que una excursión fugaz sigue visible cuando el alumno regresa.

La franja del panel del operador y la línea de alarmas de las pantallas muestran la alarma no reconocida más reciente y parpadean en rojo hasta que se reconoce todo. **Reconocer** (*Acknowledge*) en el panel reconoce todo a la vez. **Resumen...** (*Summary...*) abre el resumen de alarmas, con la hora de activación, la etiqueta, el nivel, la prioridad, el valor en el momento de la activación, el estado, la hora de despeje y la hora de reconocimiento; **Reconocer las seleccionadas** (*Acknowledge selected*) y **Reconocer todas** (*Acknowledge all*) hacen lo que dicen. Cada reconocimiento es una acción del operador en el registro.




![El resumen de alarmas con H y HH activas en dos instrumentos.](images/screens_ots/07_01_alarm_summary.png)

*El resumen de alarmas con H y HH activas en dos instrumentos.*



#### Enclavamientos

Un sistema instrumentado de seguridad dispara la planta cuando el operador y los controladores no lograron mantenerla dentro de los límites . El OTS tiene un motor de enclavamientos: lógica de disparo con condiciones, un retardo, retención (latching), acciones que se imponen sobre todo lo demás mientras dura el disparo, bypass, restablecimiento y registro de la primera alarma (first-out). **Enclavamientos...** (*Interlocks...*) en la Estación del instructor (*Instructor Station*) abre el editor; el mismo botón en el panel del operador y en las pantallas lo abre en modo operador (solo estado, sin restablecimiento forzado).




![Un enclavamiento en la pestaña Configuración (<em>Configuration</em>): una condición, dos acciones.](images/screens_ots/08_01_interlocks_config.png)

*Un enclavamiento en la pestaña Configuración (<em>Configuration</em>): una condición, dos acciones.*



Cada enclavamiento tiene un nombre, un indicador de activación, un indicador de retención (un disparo retenido permanece disparado hasta que se restablece; uno sin retención se despeja cuando se despejan sus condiciones), una regla All/Any sobre sus condiciones y un retardo: las condiciones deben mantenerse durante esa cantidad de segundos simulados antes del disparo. Las condiciones son de tres tipos: **Comparar** (*Compare*; una propiedad de una etiqueta frente a un valor), **Alarm active** (un nivel de un indicador) e **Interlock tripped** (otro enclavamiento, para disparos en cascada). Las acciones son **CloseValve** y **OpenValve** (la válvula se lleva a 0 % o 100 % y su vástago se bloquea, de modo que ni los controladores ni el operador pueden moverla), **StopPump** (la velocidad objetivo se mantiene en cero), **ControllerToManual** (con una salida dada) y **SetProperty** (una propiedad que se escribe en cada paso). Las acciones se vuelven a aplicar al comienzo de cada paso, después de los controladores y del operador, de modo que nada las deshace hasta que se libera el disparo.

La pestaña **Estado** (*Status*) enumera cada enclavamiento con su estado (normal; condiciones cumplidas, en temporización; TRIPPED; en bypass), la hora del disparo, la condición de **primera alarma** (first-out, la que completó el disparo, con su valor) y las acciones. **Restablecer** (*Reset*) libera un disparo retenido y se rechaza mientras las condiciones todavía se cumplen; el rechazo se registra junto con la primera alarma. **Forzar rearme** (*Force reset*) lo libera de todos modos y solo se ofrece al instructor. **Bypass** mantiene la lógica evaluando y registrando lo que habría hecho, sin actuar, para escenarios de mantenimiento. **Disparar ahora** (*Trip now*) dispara a mano para hacer pruebas.

#### Tendencias

La sesión registra cada pluma que solicita cualquier widget de tendencia de cualquier pantalla, una muestra por paso, desde el momento en que se inicia la sesión (las últimas 7200 muestras por pluma: diez horas con un paso de 5 s). Una pantalla que se abre más tarde muestra la historia ya registrada. Un widget de tendencia dibuja hasta cuatro plumas, cada una escalada a su propio rango, de modo que una presión en kPa y un nivel en metros comparten un gráfico sin que uno aplane al otro; el ancho del eje de tiempo es una propiedad del widget, y el gráfico se llena desde la izquierda y luego se desplaza. Las tendencias son la mejor herramienta que tiene el alumno para detectar una falla lenta (una falla de válvula en rampa, un sensor que deriva) antes de la alarma. Coloque una en la pantalla de inicio.




![Una tendencia con la presión y el nivel del separador durante quince minutos.](images/screens_ots/09_01_trend.png)

*Una tendencia con la presión y el nivel del separador durante quince minutos.*



#### El servidor OPC UA

La sesión puede publicarse como un servidor OPC UA . Úselo para manejar una HMI de terceros, para registrar el ejercicio en un historiador, para conectar un emulador de PLC que ejecute una lógica de enclavamiento real, o simplemente para observar la planta desde un cliente como UaExpert. **OPC UA...** en la Estación del instructor (*Instructor Station*) abre la ventana: elija un puerto (4840 es el puerto predeterminado de OPC UA) y las políticas de seguridad que se ofrecerán (sin seguridad, firma y cifrado con Basic256Sha256, o ambas), y presione **Iniciar servidor** (*Start server*). El primer inicio crea un certificado autofirmado en la carpeta DWSIM de los datos locales de la aplicación; los inicios posteriores lo reutilizan. La ventana muestra el endpoint, el número de etiquetas y las sesiones de clientes conectadas. El servidor sigue funcionando cuando se cierra la ventana y se detiene con DWSIM.




![La ventana del servidor OPC UA con una sesión de cliente.](images/screens_ots/09_02_opc_server.png)

*La ventana del servidor OPC UA con una sesión de cliente.*



El espacio de direcciones, bajo *Objects / DWSIM OTS*, tiene tres carpetas. **Session** publica el tiempo simulado, el estado, el paso, el factor de velocidad (escribible), los conteos de alarmas activas y no reconocidas, un nodo para reconocer todas las alarmas, los enclavamientos disparados y la puntuación del ejercicio. **Interlocks** tiene una carpeta por enclavamiento con los nodos tripped, bypassed (escribible), reset y first-out. **Plant** tiene una carpeta por etiqueta: PV, SP, OUT, manual y active para un controlador (SP, OUT, manual y active son escribibles), el valor y las cuatro banderas de alarma para un indicador o transmisor, la apertura y la bandera de bloqueo para una válvula (la apertura es escribible cuando ningún controlador la mueve), el estado de un interruptor, la velocidad y la velocidad objetivo de una bomba, la carga térmica de un calentador o enfriador, y la presión, el nivel y la temperatura de un recipiente. Los valores están en las unidades de visualización del diagrama de flujo y se actualizan dos veces por segundo. Cada escritura se pone en cola como una acción del operador, se aplica en el paso siguiente y se registra como *OPC UA write*, de modo que los objetivos y el informe ven a los clientes OPC del mismo modo que ven al alumno.

#### Instructor y operador en PC separadas

En una sola PC, el instructor y el alumno comparten la pantalla y el mouse. Un banco de entrenamiento los separa: el DWSIM del instructor ejecuta la planta, y una o más **estaciones de operador**, cada una con su propio DWSIM en cualquier PC de la red, replican la sesión y envían de vuelta las acciones del alumno. No se necesita nada más: ni una base de datos compartida ni derechos de administrador, solo un puerto TCP abierto desde la estación hacia la PC del instructor (4850 por defecto). Ambos DWSIM necesitan la suscripción de nivel 3.

**Estaciones...** (*Stations...*) en la Estación del instructor (*Instructor Station*) abre la ventana del servidor: elija el puerto y presione **Iniciar** (*Start*); la ventana enumera las direcciones a las que se pueden conectar las estaciones y, a medida que llegan, cada estación con su nombre, su dirección, las tramas enviadas y los comandos recibidos. **Iniciar una estación del operador en este PC** (*Launch an operator station on this PC*) inicia un segundo DWSIM con el mismo archivo, con la instrucción de volver a conectarse automáticamente: es útil para un segundo monitor o para probar la configuración antes de que llegue la segunda PC.




![La ventana Estaciones (<em>Stations</em>) con una estación conectada.](images/screens_ots/10_01_stations.png)

*La ventana Estaciones (<em>Stations</em>) con una estación conectada.*



En la PC del alumno, abra el mismo archivo del diagrama de flujo (en una carpeta compartida o una copia; los objetos deben ser los mismos, y las pantallas y los enclavamientos provienen del instructor), elija **Estación del operador (remota)** (*Operator Station (Remote)*) en el menú OTS (*Operator Training*), ingrese la dirección de la PC del instructor, el puerto y un nombre de estación, y presione **Conectar** (*Connect*). Se abre el panel del operador y, si el archivo las tiene, también las pantallas. La ventana permanece como monitor del enlace, con las tramas recibidas y la antigüedad de la última trama.




![El lado de la estación en el enlace.](images/screens_ots/10_02_station.png)

*El lado de la estación en el enlace.*



Una estación mantiene una copia local de la planta sincronizada con el instructor: cada trama lleva el estado completo del proceso, comprimido, y la estación lo carga en sus propios objetos, de modo que su panel, sus pantallas, sus faceplates, su resumen de alarmas, el estado de sus enclavamientos y sus tendencias funcionan exactamente igual que en la PC del instructor. Todo lo que hace el alumno vuelve como un comando, lo aplica la sesión del instructor y se registra con el nombre de la estación. Iniciar, Congelar y Detener, las fallas, los escenarios, las instantáneas, el editor de pantallas, la configuración de los enclavamientos y el restablecimiento forzado quedan en manos del instructor. Las tramas se limitan para que la serialización de la planta le cueste al instructor como máximo un quinto del tiempo del paso; una estación muestra la planta con un retardo de una trama, y los comandos se aplican en el paso siguiente del instructor.

#### El solver de red presión-flujo

El modo dinámico de DWSIM decide los flujos válvula por válvula. Eso funciona mientras cada válvula esté entre dos elementos que conocen su presión. Donde dos válvulas se encuentran sin nada entre ellas, o donde las válvulas alimentan un mezclador o vacían un divisor, la presión intermedia no tiene dueño: cada válvula calcula su flujo a partir de una suposición diferente y la masa no se conserva entre ellas. Físicamente, la presión intermedia es la que iguala los flujos, lo que constituye un pequeño problema algebraico: una presión desconocida por nodo y un balance de masa por nodo. Es la misma idea que la formulación nodal que se usa para las redes de tuberías , aplicada a un puñado de corrientes.

Antes de cada paso, después de que las fallas y los enclavamientos han fijado las aperturas de las válvulas, el OTS encuentra los nodos (las corrientes alrededor de cada mezclador y divisor, y cada corriente entre dos válvulas Kv, agrupadas en conjuntos que comparten una presión; un nodo que toca un equipo con retención o una frontera con presión especificada toma esa presión), escribe el balance de masa de cada nodo desconocido con las ecuaciones de flujo de las propias válvulas y resuelve las presiones por iteraciones de Newton, con un barrido de bisección como alternativa. Las presiones de los equipos con retención en los extremos fijos se extrapolan desde el paso anterior, y a las corrientes de los nodos se les vuelve a calcular el flash a la presión resuelta, con la resolución repetida una vez, porque el flujo de una válvula depende de la división de fases en su entrada. Luego, las presiones se escriben en las corrientes de los nodos y el paso se ejecuta como de costumbre.

La casilla **Red P-F** (*P-F network*) de la Estación del instructor (*Instructor Station*) activa (opción predeterminada) o desactiva el solver. La línea de estado muestra el número de nodos, las iteraciones y el tiempo de la última resolución, y *NOT CONVERGED* si falló; al Iniciar, el registro enumera lo que se encontró y qué nodos no se pudieron resolver (los que no reciben nada a través de una válvula o los que tienen dos anclajes), que se dejan como están especificados. Solo las válvulas en un modo Kv son elementos de flujo; las tuberías, las placas de orificio y las válvulas de alivio conservan sus propios modelos dinámicos y se tratan como elementos que fijan la presión. No hay flujo inverso, y un nodo alimentado directamente por un equipo con retención sin válvula no tiene ecuación para ese flujo, así que coloque una válvula en cada salida de un equipo con retención. En una planta en la que cada válvula está entre un equipo con retención y un cabezal no hay nodos, y el solver no hace nada.




![Un nodo resuelto en cada paso, informado en la línea de estado y en el registro.](images/screens_ots/11_01_network_status.png)

*Un nodo resuelto en cada paso, informado en la línea de estado y en el registro.*



#### El operador de campo

Una sala de control trabaja con personas en el campo. Cuando una válvula se atasca, alguien sale, abre su bypass a mano y lee el manómetro local. El OTS entrena a ambas personas a la vez: el operador de consola trabaja en el Panel del operador (*Operator Panel*), y un operador de campo recorre la planta en la ventana DWSIM 3D, gira válvulas manuales, lee diales analógicos y habla con la consola por una radio de texto. La computadora del operador de campo ejecuta solo la ventana DWSIM 3D, que se conecta al DWSIM de la consola a través de la red con un puerto y una contraseña. Todo lo que hace el operador de campo va a la sesión del DWSIM de la consola, y el registro lo guarda con el nombre del operador de campo.

**Inicio de la estación de campo:** en la computadora de la consola, abra la ventana DWSIM 3D con CAD \> Diseñador/Visor 3D (*CAD Tools \> 3D Designer/Viewer*). En Estación de campo (*Field station*), dentro de su panel Configuración (*Settings*), mantenga el puerto 4851 o escriba uno libre, mantenga la contraseña sugerida o escriba la suya, y presione Iniciar. La línea debajo del botón muestra las direcciones de la computadora. En la computadora del operador de campo, inicie `DWSIM3D.exe -- --field` desde la carpeta `viewer3d` de la instalación de DWSIM, y escriba en su panel la dirección, el puerto, su nombre y la contraseña. La línea de comandos también puede conectarse directamente, como en `DWSIM3D.exe -- --connect=192.168.0.10:4851 --password=valve-42 --station-name=Ana`. La ventana descarga una vez la escena, el modelo de la planta y los objetos 3D del sitio y los conserva, de modo que la siguiente conexión es rápida. La estación de campo no muestra el menú Equipo (*Equipment*) y mantiene la disposición bloqueada, porque construir la planta es tarea de la consola. La propia ventana 3D de la consola tiene el mismo modo de recorrido, y allí F2 entra en él y sale de él.

**El reloj:** mientras un operador de campo está conectado, el reloj de la sesión corre en tiempo real, cualquiera que sea la velocidad que pida el escenario. Caminar hasta una válvula lleva el tiempo que lleva, y el registro guarda cuándo llega el operador de campo y cuándo se va. Mientras un operador de campo está conectado, la consola ya no puede fijar el bypass de una válvula de control desde su faceplate, así que la consola lo pide por radio.




![El operador de campo sale de la sala de control con el equipo de protección puesto.](images/screens_ots/field_walk.png)

*El operador de campo sale de la sala de control con el equipo de protección puesto.*



**Equipo de protección:** la primera vez que el operador de campo sale de la sala de control, el kit se abre en la puerta, con el casco, las gafas de seguridad y el chaleco de alta visibilidad marcados. El operador de campo agrega guantes, un detector de gas H2S o protección auditiva cuando la tarea lo requiere, y P vuelve a abrir el kit, aunque solo cerca de la puerta. Dos situaciones cuentan como faltas de seguridad, que el registro guarda en la categoría Seguridad (*Safety*). Si el operador de campo entra en un área de EPP (un área de H2S o un área de ruido dibujada en el suelo con un letrero) sin lo que esta exige, la sesión registra una falta. Si el operador de campo choca con un equipo a más de 60 °C sin guantes, la sesión también registra una falta; DWSIM toma la temperatura de la corriente más caliente del equipo. En ambos casos, la ventana advierte al operador de campo.




![El equipo de protección en la puerta de la sala de control.](images/screens_ots/field_kit.png)

*El equipo de protección en la puerta de la sala de control.*



**Válvulas:** el operador de campo gira las válvulas manuales del diagrama de flujo (las válvulas que no mueve un controlador), el bypass junto a cada válvula de control y las válvulas que existen solo en el campo. Cerca de una válvula, E toma su volante rojo; W la abre y S la cierra a una velocidad que depende de su tamaño, ya que una carrera completa tarda 6 s más 0.12 s por milímetro. La apertura se envía a DWSIM cuando las manos se detienen, y cada 3 s mientras siguen girando, de modo que el registro recibe una línea por movimiento.




![Giro de una válvula manual: la etiqueta sobre el volante muestra la apertura.](images/screens_ots/field_valve.png)

*Giro de una válvula manual: la etiqueta sobre el volante muestra la apertura.*



**Diales y registro de ronda:** cada indicador local del diagrama de flujo, y cada indicador que existe solo en el campo, tiene un dial analógico con su escala y sus unidades, y la aguja tiembla un poco con el proceso. Cerca de un dial, E acerca la cámara y abre un cuadro para el valor. El valor va al registro de ronda y a DWSIM, y el registro de la sesión lo guarda junto a lo que mostraba el dial.




![Un dial, el cuadro de lectura y el registro de ronda.](images/screens_ots/field_dial.png)

*Un dial, el cuadro de lectura y el registro de ronda.*



**La radio:** en el campo, T abre la radio, con frases listas y un cuadro para un mensaje propio; los mensajes de la consola se muestran abajo a la derecha y parpadean cuando llegan. En la consola, Radio... en la franja del Panel del operador (*Operator Panel*) abre la ventana de radio, y la Estación del instructor (*Instructor Station*) tiene la misma ventana, cuyos mensajes salen como Instructor. Cada mensaje va al registro en la categoría Radio.




![La ventana de radio de la consola.](images/screens_ots/field_radio_board.png)

*La ventana de radio de la consola.*



**Elementos de campo:** Elementos de campo... (*Field items...*) en la Estación del instructor (*Instructor Station*) abre el editor de lo que existe solo en el campo. Una válvula de campo se ubica junto a un objeto (o en un lugar) y mueve una propiedad de un objeto entre su valor cerrado y su valor totalmente abierto, en línea recta con la apertura. Un indicador de campo lee una propiedad de un objeto en sus unidades, en una escala con su número de divisiones. Un área de EPP tiene un tipo (h2s, noise u other), rodea un objeto o un lugar con su radio y exige una lista de equipos (h2s, ears, gloves). Los elementos se guardan con el diagrama de flujo y aparecen entre los destinos de los objetivos.




![El editor de elementos de campo (<em>Field items</em>): válvulas, indicadores y áreas de EPP que existen solo en el campo.](images/screens_ots/field_items.png)

*El editor de elementos de campo (<em>Field items</em>): válvulas, indicadores y áreas de EPP que existen solo en el campo.*



**Objetivos de campo:** cuatro tipos de objetivos evalúan al operador de campo. FieldAction pide que se gire una válvula a una apertura entre Min y Max antes del plazo. FieldReading pide que se lea un dial dentro de la tolerancia indicada en Value, o dentro de media división de su escala cuando Value es cero, y cada lectura incorrecta cuesta la penalización. FieldArrive pide que el operador de campo llegue a menos de Value metros de un objeto o de un elemento de campo (3 m cuando Value es cero). FieldSafety cuesta la penalización por cada falta de seguridad, y falla en la primera cuando la penalización es cero. El informe muestra por separado la puntuación del operador de consola y la del operador de campo.

**El ejemplo:** el escenario 8 de la planta de separación en dos etapas entrena a ambas estaciones. LV-100 se atasca a las 01:00 y la alimentación aumenta a las 01:30. La consola pasa LIC-100 a manual y llama al campo, y el operador de campo camina hasta LV-100, abre su bypass, lee el manómetro local PI-150 y se mantiene fuera del área de ruido de PV-100, ya que no tiene protección auditiva. El sitio de tutoriales describe el ejercicio completo, con el registro de una corrida.

#### La sala de control en DWSIM 3D

Mientras se ejecuta una sesión de entrenamiento, los puestos de la sala de control de DWSIM 3D se convierten en estaciones de operador. La sección sobre DWSIM 3D describe la sala en sí (sus puestos, sus áreas y su disposición); aquí, los monitores muestran las pantallas de la sesión, los puestos tienen su baliza de alarma y sus botones, y los aprendices que están en otras computadoras pueden sentarse en los puestos como consolas.

**Los monitores:** un puesto de cuatro monitores muestra la pantalla de operador de su área (la pantalla cuyos widgets nombran la mayoría de las unidades del puesto), la pantalla de inicio del Panel del operador (*Operator Panel*), el resumen de alarmas de su área y el dibujo del área. Un clic en un widget navega o abre su faceplate junto al monitor, con sus campos, botones y lámparas. Cada comando va al registro con el nombre del puesto, como en la placa (`Console 1` o su unidad), y el registro marca un comando sobre un objeto que está fuera del área del puesto.




![Un puesto durante una sesión: las pantallas de operador, el resumen de alarmas del área, la baliza y la radio.](images/screens_ots/room_desk.jpg)

*Un puesto durante una sesión: las pantallas de operador, el resumen de alarmas del área, la baliza y la radio.*






![Un faceplate abierto desde un monitor, visto de cerca.](images/screens_ots/room_faceplate.png)

*Un faceplate abierto desde un monitor, visto de cerca.*



**Alarmas y botones:** cada alarma pertenece al área del objeto que lee su indicador. La baliza de un puesto parpadea en rojo cuando hay una alarma alta de su área sin reconocer, parpadea en ámbar cuando es una alarma baja, y queda fija en ámbar mientras haya alarmas reconocidas que siguen activas, y la bocina suena en la sala mientras una alarma espera. El botón amarillo del puesto reconoce las alarmas de su área. El botón rojo bajo su cubierta transparente requiere dos clics, porque el primero levanta la cubierta, y dispara los enclavamientos que tienen marcada la opción El botón de emergencia de la sala de control lo dispara en la ventana Enclavamientos.

**Áreas y puntajes:** la columna Mesa de los objetivos en la Estación del instructor (*Instructor Station*) nombra el puesto al que se refiere un objetivo, tal como lo muestra su placa. El informe del ejercicio da el puntaje de cada puesto junto al total.

**Consolas:** los aprendices que están en otras computadoras se sientan en los puestos como consolas. En la computadora del instructor, inicie las consolas en Consolas (*Consoles*), en el panel Configuración de la ventana 3D (puerto 4853, una contraseña, TLS cuando se desee). Cada aprendiz inicia la ventana con `DWSIM3D.exe -- --console` y escribe la dirección, el puerto, el nombre y la contraseña, o se conecta desde la línea de comandos, como en `DWSIM3D.exe -- --console --connect=192.168.0.10:4853 --password=room-12 --station-name=Ana --desk=3`. Una consola ocupa el puesto que pide, o el primero libre, y dos consolas nunca comparten un puesto. Maneja solamente los monitores, los faceplates y los botones de su propio puesto, y el registro la nombra como el puesto con el nombre del aprendiz, como en `Console 3 (Ana)`. Cada ventana muestra a los aprendices en sus puestos con sus nombres sobre la cabeza, y Expulsar, junto a cada nombre en la fila Consolas, expulsa a una consola. Cuando varias ventanas ven la misma pantalla con el mismo tamaño, DWSIM la dibuja una sola vez.




![Las filas Estación de campo, Pantallas y Consolas del panel Configuración, con dos consolas conectadas.](images/screens_ots/room_stations.png)

*Las filas Estación de campo, Pantallas y Consolas del panel Configuración, con dos consolas conectadas.*



**El campo y la radio:** cuando hay una estación de campo conectada, el operador de campo camina en la planta de todas las demás ventanas, con el nombre sobre la cabeza, para que las ventanas y las cámaras de seguridad muestren dónde está el operador. El panel Radio de un puesto guarda los mensajes entre el tablero y el campo. T, un mensaje escrito o una frase lista habla con el campo, y el registro guarda el mensaje con el nombre del puesto, igual que la radio del tablero. Cuando el campo llama, la cámara más cercana al operador de campo gira hacia él durante un minuto, en la primera pantalla de la pared.




![El operador de campo visto en la planta desde la ventana del instructor.](images/screens_ots/room_field.jpg)

*El operador de campo visto en la planta desde la ventana del instructor.*



#### Conducción de un curso de entrenamiento

Todo lo anterior es equipamiento. Un curso es una secuencia de sesiones de 45 a 60 minutos cada una: unos diez minutos de instrucción previa, veinticinco de ejercicio a entre dos y cinco veces el tiempo real y quince de análisis posterior sobre el registro y el informe. Comience con una o dos sesiones sin ninguna falla, para que el alumno aprenda cómo se ve la normalidad: si un alumno no ha visto la planta comportarse normalmente, no puede reconocer cuándo se comporta de forma anormal. Luego, use una falla por sesión, ordenadas por dificultad (una válvula que se atasca, un instrumento que miente, una perturbación de la alimentación, un disparo), y por último una evaluación calificada y sin previo aviso.

Antes de que llegue el alumno, abra el archivo y la Estación del instructor (*Instructor Station*), cargue el escenario, inicie el servidor de estaciones y conecte la estación del alumno. En la instrucción previa, explique al alumno qué es la planta, cómo se ve la normalidad, cuáles son los límites de alarma y qué hace el disparo; no le diga cuál es la falla. Durante el ejercicio, hable poco y observe la pestaña Ejercicio y el registro; congele para preguntar qué ve, retroceda para deshacer un error que valga la pena discutir y agregue fallas a mano si el alumno va adelantado respecto del plan. En el análisis posterior, finalice el ejercicio y puntúelo, abra el informe y recorran juntos la línea de tiempo: cada alarma, cada acción y el tiempo entre ellas. Los tiempos simulados del registro convierten *usted tuvo noventa segundos entre la alarma H y la alarma HH* en un hecho medido.

Cuando diseñe ejercicios para su propia planta: modele primero y ejecute el modelo durante una hora de tiempo simulado sin fallas; instruméntelo con un indicador para cada variable que observa el operador y con transmisores en las variables cuyos instrumentos fallan en la vida real; construya una pantalla de vista general y una pantalla de detalle por unidad, cada una con una tendencia; transcriba la matriz de causa y efecto de la planta a enclavamientos y pruebe cada uno con Disparar ahora; escriba un escenario por falla, que califique tanto el resultado (Avoid, KeepInRange) como el procedimiento (OperatorAction); y juegue usted mismo cada escenario en una estación antes de que lo vea un alumno. Una falla que dispara la planta antes de que el alumno pueda reaccionar no enseña nada.

