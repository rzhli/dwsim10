# Estudio HAZOP

#### Descripción general {#descripción-general-45}

Un estudio de peligros y operabilidad (HAZOP) recorre una planta parte por parte y pregunta, para cada variable de proceso, qué ocurre si se desvía de la intención de diseño: más presión, menos flujo, sin nivel, flujo inverso. Para cada desviación, el equipo anota las causas, las consecuencias, las salvaguardas que la detectan o la detienen, el riesgo y las recomendaciones. El método se describe en IEC 61882 \[1\], y las guías del CCPS \[2\] y la guía de HAZOP de Crawley y Tyler \[3\] describen cómo lo lleva a cabo un equipo.

Un equipo de HAZOP dedica gran parte de su tiempo a copiar información que ya está en la simulación: las condiciones de operación de cada línea, los lazos, los límites de alarma, los enclavamientos y las válvulas de alivio. El estudio HAZOP de DWSIM parte de esa información. DWSIM propone los nodos, escribe con sus salvaguardas las causas que puede encontrar en el diagrama de flujo, y da a cada causa sus números a partir del modelo en estado estacionario y, cuando el diagrama de flujo tiene una configuración dinámica, a partir de una ejecución dinámica. El equipo lee, corrige y completa la hoja de trabajo, clasifica los riesgos y escribe las recomendaciones. Todo lo que el programa o el asistente de IA propone sigue siendo un borrador hasta que el equipo lo acepta.

El estudio HAZOP forma parte de DWSIM Patreon, nivel 2 (Premium), en la interfaz clásica y en la interfaz multiplataforma. Una vez que la suscripción está activa, aparece un menú **Seguridad de procesos** (*Process Safety*) en la barra de menú principal con la entrada **Estudio HAZOP** (*HAZOP Study*). Los estudios se guardan dentro del archivo de simulación, de modo que viajan con el diagrama de flujo, y un diagrama de flujo puede contener varios estudios. La línea gris al pie de la ventana indica en qué punto está el estudio: los nodos, las desviaciones sin causa, los borradores por revisar, las causas sin clasificación y las acciones abiertas.

#### El estudio y su plantilla

La pestaña **Estudio** (*Study*) contiene el nombre del estudio, la instalación, el alcance, la base (el caso de diseño y su revisión), el equipo y las sesiones. **Nuevo estudio** (*New study*) inicia un estudio con la plantilla IEC 61882 en inglés, y la lista **Plantilla** (*Template*) con **Usar esta plantilla** (*Use this template*) la cambia. Una plantilla define el idioma del estudio, sus parámetros de proceso, las palabras guía de cada parámetro, las columnas de la hoja de trabajo y la matriz de riesgo.

DWSIM incluye la plantilla IEC 61882 en inglés y en portugués. Tiene las once palabras guía de IEC 61882:2016 (no, más, menos, así como, parte de, inverso, distinto de, temprano, tarde, antes, después), diez parámetros (flujo, presión, temperatura, nivel, composición, reacción, fase, servicios auxiliares, arranque y parada, mantenimiento), las trece columnas de la hoja de trabajo estándar y una matriz de riesgo de 5x5 con las categorías Baja, Media, Alta y Muy alta. Una empresa puede copiar la plantilla, cambiarla y exportarla como un archivo JSON que otros importan. Una vez que un estudio tiene nodos, conserva su plantilla, porque las desviaciones de la hoja de trabajo la siguen.



<a id="fig:hazop_study"></a>
![La pestaña Estudio (<em>Study</em>) del estudio de ejemplo: detalles, plantilla, equipo y sesiones.](images/screens_hazop/hazop_en_01_study.png)

*Figura 1: La pestaña Estudio (<em>Study</em>) del estudio de ejemplo: detalles, plantilla, equipo y sesiones.*



#### Nodos

**Proponer nodos** (*Propose nodes*) divide el diagrama de flujo en nodos. Cada nodo comienza en un equipo principal (un recipiente, un tanque, una columna, un intercambiador, un calentador o un enfriador, un reactor, una bomba, un compresor o un expansor) y toma las líneas a su alrededor hasta un límite. Un límite es una válvula de control, una válvula cuya caída de presión supera un valor límite (3 bar de forma predeterminada), una válvula de alivio u otro equipo principal. La válvula de un límite va con el nodo que está aguas arriba de ella, un mezclador va con el nodo al que alimenta, y un divisor va con el nodo que lo alimenta. Los controladores y los instrumentos van con el nodo de lo que miden, y DWSIM escribe una intención de diseño para cada nodo a partir de sus condiciones de operación.

Luego el equipo da forma a los nodos. Puede fusionar nodos, crear un nodo nuevo con algunos objetos de otro (**Crear un nodo con estos** (*Make a node of these*)), renombrarlos, cambiar su intención de diseño y su color, y agregar o quitar objetos. Los objetos del diagrama de flujo que no están en un nodo se enumeran bajo la cuadrícula de nodos. Cuando se selecciona un nodo, este se muestra en su color en el diagrama de flujo 2D, en la ventana 3D (**Mostrar en 3D** (*Show in 3D*)) y en el P&ID (**P&ID del nodo**, que CADCraft dibuja con cada nodo en su color y con su número).

Bajo los objetos, la pestaña Nodos (*Nodes*) tiene los límites de diseño de los equipos del nodo. Hasta que el equipo de estudio escribe los valores de las hojas de datos, DWSIM los estima como 1.1 veces la presión de operación (al menos 1 bar por encima de ella) y la temperatura de operación más 25 °C, y los marca como estimaciones. Debajo de los límites de diseño, la cuadrícula de aislamiento manual da las válvulas donde el operador de campo puede aislar el nodo y el recorrido a pie hasta cada una (sección [Aislamiento manual y la ventana 3D](#sec:hazop_3d)).



<a id="fig:hazop_nodes"></a>
![La pestaña Nodos (<em>Nodes</em>) con la línea de gas de V-100, un nodo que el equipo creó a partir del nodo V-100.](images/screens_hazop/hazop_en_03_gas_node.png)

*Figura 2: La pestaña Nodos (<em>Nodes</em>) con la línea de gas de V-100, un nodo que el equipo creó a partir del nodo V-100.*



#### Desviaciones, causas y salvaguardas

**Sugerir a partir del modelo** (*Suggest from the model*) en la pestaña Hoja de trabajo (*Worksheet*) completa las desviaciones del nodo a partir de la plantilla y agrega las causas que el modelo puede encontrar por reglas:

- una válvula de control que falla cerrada, falla abierta, se atasca o deja pasar flujo, en la salida de gas o de líquido de un recipiente o en su alimentación;

- una válvula manual cerrada por error o abierta en exceso;

- una válvula del nodo aguas arriba que falla abierta y deja que el gas pase al nodo;

- una bomba o un compresor que se detiene, lo que también provoca flujo inverso;

- la pérdida de enfriamiento o de calentamiento en un enfriador o en un calentador, y el ensuciamiento o una fuga en los tubos de un intercambiador;

- un sensor de lazo que lee bajo o alto, lo que hace que el controlador mueva su válvula en el sentido equivocado;

- un cambio en la alimentación, la falla del aire de instrumentos o de la energía eléctrica, y un incendio de charco bajo cada recipiente.

Cada causa viene con las salvaguardas que el diagrama de flujo tiene para su desviación: las alarmas H, HH, L y LL de los indicadores, los controladores, los enclavamientos del Operator Training Simulator y las válvulas de alivio. Si una salvaguarda depende del objeto que falló, se excluye. Los indicadores que vigilan un nodo son los suyos y cada indicador que mide uno de sus objetos o un objeto conectado a ellos, de modo que un transmisor de presión de un recipiente sigue protegiendo el recipiente cuando el equipo lo coloca en el nodo de la línea de gas del recipiente. Por ejemplo, un enclavamiento que cierra la misma válvula que falló abierta no cuenta, y un controlador no protege contra la falla de su propia válvula o de su propio sensor.

Las causas del modelo entran como borradores, en cursiva, con la fuente “modelo” (*model*). El equipo las acepta una por una (**Aceptar** (*Accept*)) o todas a la vez (**Aceptar todos los borradores** (*Accept all drafts*)), elimina las que no se aplican, edita su texto y agrega sus propias causas, que las reglas no pueden ver: el error humano, el mantenimiento, la corrosión, los eventos externos, los peligros de las sustancias. Una desviación que no se aplica al nodo se puede marcar como tal, y la hoja de trabajo la oculta.

Los botones sobre la hoja de trabajo se organizan en cuatro grupos: **Modelo** (*Model*) para lo que DWSIM calcula (**Sugerir a partir del modelo**, **Cuantificar con el modelo** (*Quantify with the model*) y **Ejecución dinámica...** (*Dynamic run...*)), **Causas** (*Causes*) para lo que el equipo hace con las filas (**Agregar causa** (*Add cause*), **Quitar causa** (*Remove cause*) y **No aplicable** (*Not applicable*)), **Borradores** (*Drafts*) para las causas que escribieron las reglas, y **Asistente** (*Assistant*) para las propuestas del asistente de IA.

#### Cuantificación en estado estacionario

**Cuantificar con el modelo** (*Quantify with the model*) da a cada causa del nodo sus números a partir del modelo en estado estacionario. Los resultados van a la columna Resultado del modelo (*Model result*) y al informe.

Salida bloqueada:  
el recipiente puede alcanzar la presión más alta que hay aguas arriba de él (la presión de equilibrio, settle-out), que el estudio compara con su presión de diseño. Cuando la presión supera la presión de diseño, la carga de alivio es el flujo de la línea bloqueada, y DWSIM dimensiona el orificio con API 520 Parte I \[4\] para la presión de alivio con un 10 % de sobrepresión. En una salida de líquido, el estudio también da el tiempo que tarda el nivel en llegar a la parte superior del recipiente.

Válvula totalmente abierta:  
el flujo se obtiene del Kv de la propia válvula con las ecuaciones de IEC 60534-2-1 \[6\]. En la salida de líquido de un recipiente, el gas pasa al recipiente aguas abajo, y el estudio da el flujo de gas, cuántas veces es el flujo de gas normal de ese recipiente, y la carga de alivio cuando la presión aguas arriba supera su presión de diseño.

Pérdida de enfriamiento o de calentamiento:  
DWSIM resuelve el diagrama de flujo de nuevo con la carga térmica en cero, informa la temperatura de salida antes y después, y deja el diagrama de flujo como estaba.

Incendio de charco:  
el calor aportado sobre el área mojada del recipiente y la carga de alivio siguen API 521 \[5\].

#### Ejecuciones dinámicas

Cuando el diagrama de flujo tiene una programación de dinámica con un integrador, **Ejecutar en el modelo dinámico** (*Run in the dynamic model*) ejecuta cada causa del nodo en el modelo dinámico, a través de la sesión del Operator Training Simulator, mientras el operador no actúa. **Ejecución dinámica...** (*Dynamic run...*), en el grupo Modelo (*Model*) sobre la hoja de trabajo, muestra la configuración de las ejecuciones. En ella se eligen la programación, el estado almacenado desde el que parten las ejecuciones, la duración de cada ejecución (30 min de forma predeterminada), cuándo empieza la falla (1 min de forma predeterminada) y el tiempo que el operador necesita para responder a una alarma (10 min de forma predeterminada). Cada falla se ejecuta una vez, incluso cuando varias desviaciones la comparten, y la planta vuelve a su estado después de cada ejecución.

La ejecución registra las alarmas y los disparos con sus tiempos. El tiempo de seguridad del proceso de una desviación va desde su primera alarma (H o L) hasta su límite, que es la alarma HH o LL o un disparo cuya condición vigila la misma variable. La hoja de trabajo marca en rojo las causas en las que ese tiempo es más corto que el tiempo de respuesta del operador, y las causas cuyo límite llega sin una alarma previa. Para la válvula de nivel LV-100 atascada de la planta de separación en dos etapas, el nivel alcanza H a los 17:05 y HH a los 27:00 de la ejecución: el operador tiene 9.9 minutos, menos que los 10 minutos del tiempo de respuesta.



<a id="fig:hazop_dynamic"></a>
![La hoja de trabajo del nodo V-100 con el resultado de una ejecución dinámica.](images/screens_hazop/hazop_en_05_worksheet_dynamic.png)

*Figura 3: La hoja de trabajo del nodo V-100 con el resultado de una ejecución dinámica.*



#### Aislamiento manual y la ventana 3D {#sec:hazop_3d}

La cuadrícula de aislamiento manual de la pestaña Nodos (*Nodes*) enumera las válvulas donde el operador de campo puede aislar el nodo: sus válvulas manuales, la estación de bypass de cada válvula de control y las válvulas que solo existen en el campo 3D. Para cada una, da el recorrido a pie desde la sala de control. Una vez que se ha abierto la ventana 3D para el diagrama de flujo, esta informa las puertas de sus salas de control, y DWSIM estima el recorrido como el camino más corto a lo largo de los ejes de la planta desde la puerta más cercana, a 1.2 m/s. Cuando alguien camina desde la puerta hasta una válvula en el modo de operador de campo de la ventana 3D y la gira, la ventana cronometra el recorrido, y ese tiempo reemplaza la estimación.

Una vez que se conoce el recorrido, cada causa del modelo recibe una salvaguarda “Aislamiento manual” que indica lo que hace el operador de campo (abrir el bypass de una válvula atascada, cerrar las válvulas de bloqueo de una válvula que falló abierta, cerrar o abrir una válvula manual) y cuánto tarda el recorrido. La ejecución dinámica compara el recorrido más un minuto de preparación con el tiempo que permite el proceso: el tiempo de seguridad del proceso, o el tiempo desde la falla hasta el límite cuando una alarma no llega antes.

Cuando se selecciona una fila de la hoja de trabajo, la ventana 3D coloca marcadores sobre el lugar de la consecuencia (el recipiente cuyo nivel o cuya presión alcanza su límite), el punto de alivio, el objeto que falla y la válvula del aislamiento manual con su recorrido.



<a id="fig:hazop_3d"></a>
![La ventana 3D con el nodo V-100 en su color y los marcadores de LV-100 atascada: el límite de nivel de V-100, y la causa con el recorrido hasta el bypass de LV-100.](images/screens_hazop/hazop_3d_pins.jpg)

*Figura 4: La ventana 3D con el nodo V-100 en su color y los marcadores de LV-100 atascada: el límite de nivel de V-100, y la causa con el recorrido hasta el bypass de LV-100.*



#### Clasificaciones, recomendaciones y acciones

Cada causa tiene una gravedad y una probabilidad antes de las recomendaciones y de nuevo después de ellas, y la matriz de la plantilla da la categoría de riesgo de cada par. La hoja de trabajo colorea las celdas de riesgo según la categoría. Cada línea de la columna Recomendaciones (*Recommendations*) se convierte en una acción con un número, un responsable, una fecha límite, un estado (abierta, en curso, cerrada) y una respuesta. La pestaña **Acciones** (*Actions*) las enumera con filtros por nodo, riesgo y estado, y la pestaña **Matriz de riesgo** (*Risk matrix*) cuenta las causas en cada celda de la matriz, antes y después de las recomendaciones.



<a id="fig:hazop_actions"></a>
![La lista de acciones del estudio de ejemplo.](images/screens_hazop/hazop_en_06_actions.png)

*Figura 5: La lista de acciones del estudio de ejemplo.*





<a id="fig:hazop_matrix"></a>
![La matriz de riesgo del estudio de ejemplo, antes y después de las recomendaciones.](images/screens_hazop/hazop_en_07_matrix.png)

*Figura 6: La matriz de riesgo del estudio de ejemplo, antes y después de las recomendaciones.*



#### Informes

**Exportar informe** (*Export report*) escribe, en una carpeta, el informe en Word y en PDF, el libro de Excel con el estudio, una hoja por nodo y la lista de acciones, la lista de acciones por separado, y los P&ID con los nodos en sus colores (uno con todos los nodos y uno por nodo). El informe tiene los detalles del estudio, el equipo y las sesiones, la plantilla, una imagen del diagrama de flujo con los nodos, una hoja de trabajo por nodo con los números del modelo, los escenarios de las ejecuciones dinámicas agrupados por falla con sus tendencias, la matriz de riesgo y la lista de acciones. Cuando el asistente de IA aportó elementos al estudio, el informe termina con ellos y con la respuesta del equipo a cada uno (sección [Sugerencias y revisiones](#sec:hazop_hints)). **Formato del documento...** (*Document form...*) elige el formato del informe, Petrobras N-381 o ISO 7200, y llena sus campos (sección [Formatos de los documentos](247-planos-con-cadcraft.md#sec:document_forms)).

Los estudios HAZOP también van al informe de la simulación. Cuando el diagrama de flujo tiene un estudio HAZOP y la suscripción es Premium, la ventana Informe (*Report*) del menú Resultados (*Results*) ofrece la sección **Estudio HAZOP** (*HAZOP Study*), en la que usted marca los estudios que incluye el informe. La sección se escribe con las demás secciones del informe, como PDF, Word, Excel o HTML.

#### El asistente de IA

El asistente de IA de DWSIM tiene herramientas para el estudio HAZOP. Lee el estudio, los nodos y los números del modelo, y redacta lo que las reglas no pueden ver. Si el asistente agrega una causa, esta entra como borrador con la fuente “asistente”. Para una causa que la hoja de trabajo ya tiene, lo que el asistente propone (consecuencias, salvaguardas, recomendaciones y clasificaciones) espera en esa causa hasta que el equipo hace clic en **Aceptar propuesta** (*Accept proposal*) o en **Rechazar propuesta** (*Reject proposal*).

#### Sugerencias y revisiones {#sec:hazop_hints}

La ventana del HAZOP tiene un panel **Sugerencias** (*Hints*) junto a sus pestañas. Cuando una fila de la hoja de trabajo o de la lista de nodos tiene sugerencias abiertas, aparece una bombilla en su encabezado: amarilla para información, naranja cuando una de las sugerencias es una advertencia. El panel muestra las sugerencias de la fila seleccionada (la causa, su desviación y su nodo), o las de todo el estudio en las pestañas sin selección. El botón **Sugerencias** de la parte superior cuenta las sugerencias abiertas y oculta o muestra el panel, y la lista que está sobre las sugerencias las muestra todas, solo las advertencias o solo las del asistente. Cuando el equipo selecciona una sugerencia, el panel muestra su texto, su evidencia y de dónde proviene, y tres botones la responden: **Aceptar** (*Accept*) (o **Aceptar la propuesta** (*Accept the proposal*), que escribe la propuesta de la sugerencia en la causa), **Descartar** (*Set aside*) y **Mostrar la fila** (*Show the row*).

##### Verificaciones de DWSIM

DWSIM verifica el estudio por sí mismo cada vez que este cambia, sin el asistente de IA y sin costo. Las verificaciones encuentran:

- una salvaguarda que necesita el objeto que falla, o una alarma o un disparo que lee el mismo transmisor que el lazo de control que falla;

- una alarma que deja al operador menos tiempo que el tiempo de respuesta del operador del estudio antes del disparo, del alivio o del límite de diseño;

- una presión máxima por encima de la presión de diseño sin un dispositivo de alivio;

- causas aceptadas sin clasificación, riesgos altos sin recomendación, y clasificaciones posteriores a las recomendaciones que son peores que antes;

- desviaciones sin causas, y nodos que solo tienen causas de equipos;

- límites de diseño que todavía son estimaciones;

- acciones sin responsable o sin fecha límite, vencidas o redactadas de forma vaga.

Un hallazgo no se puede aceptar. Desaparece cuando el equipo cambia el estudio, o cuando el equipo lo descarta porque no está de acuerdo con él.

##### Revisiones del asistente

Los botones **Revisar este nodo** (*Review this node*), **¿Qué falta?** (*What’s missing?*) y **Cuestionar esta clasificación** (*Challenge this ranking*) envían una solicitud sobre el nodo o la causa seleccionados al asistente de IA, que se abre en el diagrama de flujo con la solicitud como pregunta del usuario. El asistente lee los hallazgos de DWSIM y la hoja de trabajo, y escribe sus puntos como sugerencias en el panel, cada una con su evidencia y, para una causa, una propuesta opcional. Sus sugerencias entran en el estudio solo cuando el equipo las acepta.

La profundidad de la revisión depende del modelo de IA. Si un modelo en la computadora del usuario tiene menos de 30 mil millones de parámetros, revisa con la profundidad básica: explica los hallazgos de DWSIM en el chat y escribe como máximo dos sugerencias, sin propuestas. Un modelo local más grande o un modelo alojado (Claude, GPT, Gemini) revisa con la profundidad completa: también lee las alarmas y los resultados del modelo del nodo, busca en su base de conocimiento la lista de verificación del tipo de equipo, los criterios de las capas de protección independientes y las causas de error humano y de mantenimiento, y escribe sugerencias con propuestas. La página de configuración del asistente tiene la opción **Safety review depth** para fijar la profundidad.

Para la causa “LV-100 fails closed” del ejemplo, una revisión completa de claude-opus-5-5 escribió cuatro sugerencias (figura [7](#fig:hazop_hints)). La primera dice que el bypass manual de LV-100 no puede contar como una capa de protección independiente, porque en la ejecución dinámica una alarma no llama al operador hacia él. La segunda dice que las consecuencias omiten los 37.1 bar g de la ejecución. La tercera propone las clasificaciones 4D antes y 4B después de un disparo por nivel muy alto y una válvula de alivio. La cuarta dice que LIC-100 y las alarmas de nivel leen el mismo transmisor.



<a id="fig:hazop_hints"></a>
![Las sugerencias de la causa “LV-100 fails closed”: los hallazgos de DWSIM (amarillo y naranja) y la revisión del asistente de IA (azul).](images/screens_hazop/hazop_en_08_hints.png)

*Figura 7: Las sugerencias de la causa “LV-100 fails closed”: los hallazgos de DWSIM (amarillo y naranja) y la revisión del asistente de IA (azul).*



##### El análisis preliminar de peligros

La ventana del análisis preliminar de peligros (PrHA, APR en portugués) tiene el mismo panel, con las bombillas en las líneas de su hoja de trabajo y en los edificios de su ubicación. Sus verificaciones encuentran un edificio ocupado que la ubicación pide reforzar o trasladar mientras las recomendaciones de la hoja de trabajo no lo nombran, cada punto de reunión que está dentro de la zona de peligro de un escenario, el incendio mayor cuando necesita más agua de la que dan las salidas contra incendios, categorías posteriores a las recomendaciones que son peores que antes o más bajas sin una nota, una línea de la mayor gravedad sin una recomendación que aísle el inventario, categorías del equipo que están a dos o más pasos de las de DWSIM, y recomendaciones del HAZOP para un nodo que sus líneas del PrHA no mencionan. Una sugerencia del asistente sobre una línea puede llevar un cambio para ella, y DWSIM escribe ese cambio en la línea cuando el equipo lo acepta.

##### El registro en el informe

Cuando el estudio tiene elementos del asistente, el informe termina con una sección **Elementos asistidos por la IA** (*Items assisted by the AI*). Esta enumera cada causa que redactó el asistente, cada propuesta y cada sugerencia que escribió, con el modelo, la fecha y la respuesta del equipo (aceptada, descartada o a la espera del equipo), y los hallazgos de las verificaciones de DWSIM que el equipo descartó. El libro del HAZOP y el libro del PrHA tienen la misma lista en una hoja, y en las hojas de trabajo las causas que redactó el asistente llevan la marca (AI).

#### Ejemplo: la planta de separación en dos etapas

Los tutoriales de DWSIM tienen un estudio de ejemplo de la planta de separación en dos etapas del curso de entrenamiento de operadores (Operator Training), en el archivo `hazop_two_stage_separation.dwxmz`, que contiene el mismo estudio en inglés y en portugués. Una alimentación de 10800 kg/h entra en el separador V-100 a 30 bar a través de la válvula manual FV-100. PIC-100 mantiene la presión de V-100 con PV-100 en la salida de gas, y LIC-100 mantiene su nivel con LV-100, que deja que el líquido se vaporice súbitamente en el separador V-200 a 8 bar.

DWSIM propuso dos nodos, V-100 y V-200, y el equipo creó un tercero a partir del nodo V-100 para la línea de gas (corrientes 3 y 4, PV-100 y su lazo). El modelo encontró 55 causas en los tres nodos, y el equipo agregó dos: un tapón de hidratos en la línea de gas en un día frío, y el drenaje de V-100 dejado abierto después del mantenimiento. Se colocó una puerta de la sala de control a 25 m y 20 m de la esquina de la planta, y se cronometró en el campo un recorrido hasta el bypass de LV-100, que tardó 96 s. La tabla [1](#tab:hazop_example) da algunos de los números del estudio.



<a id="tab:hazop_example"></a>



| **Causa** | **Lo que da el modelo** |
|:---|:---|
| PV-100 falla cerrada | V-100 puede alcanzar 44 bar g, por encima de su presión de diseño de 31.9 bar g (estimada); una carga de alivio de 1.13 t/h necesita 0.07 in$^2$ (API 520, orificio D). PIT-100 alcanza H a los 02:25 y HH a los 03:40 de la ejecución, y el disparo por alta presión actúa a los 03:45: 1.3 min para el operador. |
| LV-100 falla abierta | 2.62 t/h de gas pasan a V-200, 3.9 veces su flujo de gas normal; V-200 necesitaría 0.596 in$^2$ (orificio H) a 8 bar g. LIT-100 alcanza L a los 04:45 y LL a los 06:55, y el disparo por bajo nivel actúa a los 07:00. |
| LV-100 atascada | LIT-100 alcanza H a los 17:05 y HH a los 27:00: 9.9 min, menos que los 10 min de la respuesta del operador. El operador de campo abre el bypass de LV-100 en unos 2.6 min (el recorrido cronometrado más 1 min). |
| LV-100 falla cerrada | El nivel de V-100 llega a la parte superior en unos 15 min (4.2 m$^3$ libres a 16.3 m$^3$/h). |
| Incendio de charco bajo V-100 | 8.3 m$^2$ mojados reciben 245 kW; una carga de alivio de 2.8 t/h necesita 0.158 in$^2$ (API 521 y API 520, orificio E). |

Tabla 1: Números del estudio de ejemplo a partir del modelo en estado estacionario y del modelo dinámico.



El equipo clasificó ocho causas. Antes de las recomendaciones, seis de ellas eran Altas y dos eran Medias; con las recomendaciones implementadas, las ocho son Medias. El informe del estudio de ejemplo (60 páginas) se publica con los tutoriales, junto con el libro de Excel.

#### Limitaciones

- Las reglas solo encuentran las causas que el diagrama de flujo puede mostrar (equipos, válvulas, instrumentos y servicios auxiliares). El error humano, el mantenimiento, la corrosión, los eventos externos y los peligros de las sustancias quedan a cargo del equipo y del asistente de IA.

- Los números en estado estacionario de una salida bloqueada son estimaciones de estudio de alivio: la presión más alta aguas arriba del recipiente y el flujo de la línea bloqueada. Las ejecuciones dinámicas dan los tiempos, y necesitan una programación de dinámica con un integrador.

- Los límites de diseño son estimaciones hasta que el equipo escribe los valores de las hojas de datos.

- Las sugerencias del asistente de IA son tan buenas como el modelo que las escribe. Un modelo local pequeño explica los hallazgos de DWSIM, y el equipo pondera una sugerencia como cualquier otra contribución al estudio.

- La estimación del recorrido sigue los ejes de la planta y no conoce los obstáculos entre la puerta y la válvula; un recorrido cronometrado en el campo es el mejor número.

#### Referencias

IEC 61882:2016, Hazard and operability studies (HAZOP studies), Application guide, International Electrotechnical Commission, Geneva, 2016.

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3rd ed., Wiley/AIChE, New York, 2008.

F. Crawley, B. Tyler, HAZOP: Guide to Best Practice, 3rd ed., Elsevier, Amsterdam, 2015.

API Standard 520, Sizing, Selection, and Installation of Pressure-relieving Devices, Part I, Sizing and Selection, 10th ed., American Petroleum Institute, Washington, 2020.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

IEC 60534-2-1:2011, Industrial-process control valves, Part 2-1, Flow capacity, Sizing equations for fluid flow under installed conditions, International Electrotechnical Commission, Geneva, 2011.

