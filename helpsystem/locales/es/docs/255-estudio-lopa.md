# Estudio LOPA

#### Descripción general {#descripción-general-46}

Un análisis de capas de protección (LOPA) toma los escenarios de un estudio de peligros que tienen las peores consecuencias y les asigna números. Para cada escenario, parte de la frecuencia del evento iniciador, la multiplica por las condiciones habilitantes y los modificadores condicionales, y luego por la probabilidad de falla bajo demanda (PFD) de cada capa de protección independiente. El resultado es la frecuencia mitigada, que el estudio compara con la frecuencia tolerable de la gravedad de la consecuencia. Cuando la frecuencia mitigada supera la tolerable, la brecha da la reducción de riesgo que debe aportar una función instrumentada de seguridad (SIF), y por lo tanto su nivel de integridad de la seguridad (SIL). El método se describe en los libros del CCPS sobre LOPA \[1, 2, 3\], e IEC 61511-1 \[4\] establece los requisitos de las SIF.

El estudio LOPA de DWSIM sigue a un estudio HAZOP del mismo diagrama de flujo (Sección [§](254-estudio-hazop.md#sec:hazop)). Toma sus escenarios de las causas aceptadas del estudio HAZOP y sus capas candidatas de las salvaguardas de esas causas, y toma sus números de un catálogo en el que cada entrada lleva su fuente. Antes de que el estudio acredite una capa, DWSIM verifica la capa frente al diagrama de flujo y frente a las ejecuciones dinámicas del estudio HAZOP. Todo lo que el asistente de IA propone espera la decisión del equipo.

El estudio LOPA forma parte de DWSIM Patreon, nivel 2 (Premium), en la interfaz clásica y en la interfaz multiplataforma. Una vez que la suscripción está activa, el menú **Seguridad de procesos** (*Process Safety*) tiene la entrada **Estudio LOPA** (*LOPA Study*). La ventana tiene las pestañas **Estudio** (*Study*), **Criterio** (*Criterion*), **Catálogo** (*Catalog*), **Escenarios** (*Scenarios*) y **Resultados** (*Results*), en el orden del trabajo, y los botones **Nuevo estudio** (*New study*), **Eliminar** (*Delete*), **Guardar** (*Save*) y **Exportar informe...** (*Export report...*) en la parte superior. El botón **Sugerencias** (*Hints*), junto a ellos, muestra y oculta el panel de sugerencias a la derecha de las pestañas. La línea gris al pie de la ventana indica en qué punto está el estudio: los escenarios, los que no tienen la frecuencia de su evento iniciador, y los eventos peligrosos que están por encima del criterio. Las etiquetas de la ventana están en inglés en ambos idiomas. Los estudios se guardan dentro del archivo de simulación, de modo que viajan con el diagrama de flujo.

#### El estudio

**Nuevo estudio** (*New study*) inicia un estudio que sigue al primer estudio HAZOP del diagrama de flujo. El nuevo estudio toma el idioma de ese estudio HAZOP y los niveles de su matriz de riesgo. Cuando el diagrama de flujo tiene más de un estudio HAZOP, la lista **Estudio HAZOP** (*HAZOP study*) de la pestaña Estudio (*Study*) elige el que se sigue, y la línea que está debajo de ella resume ese estudio. Una vez que el estudio LOPA tiene escenarios, conserva su estudio HAZOP, por lo que el equipo inicia un nuevo estudio para seguir otro. La pestaña Estudio también contiene el nombre, la instalación, el alcance, la descripción, el equipo y las sesiones.



<a id="fig:lopa_study"></a>
![La pestaña Estudio (<em>Study</em>) del estudio de ejemplo, que sigue al estudio HAZOP “Unit 100 HAZOP”.](images/screens_lopa/lopa_01_study.png)

*Figura 1: La pestaña Estudio (<em>Study</em>) del estudio de ejemplo, que sigue al estudio HAZOP “Unit 100 HAZOP”.*



#### El criterio

La pestaña **Criterio** (*Criterion*) da la frecuencia tolerable de cada nivel de gravedad y la frecuencia más alta de cada nivel de probabilidad. Los niveles son los de la matriz de riesgo del estudio HAZOP. Cuando la matriz no da los números, DWSIM propone $10^{-2}$ por año para la gravedad más baja y diez veces menos para cada nivel superior, y 1 por año para la probabilidad más alta y diez veces menos para cada nivel inferior. La tabla [1](#tab:lopa_criterion) da los valores predeterminados para la plantilla IEC 61882 del estudio HAZOP. Una empresa escribe su propio criterio de riesgo en las celdas.



<a id="tab:lopa_criterion"></a>



| **Gravedad** | **Frecuencia tolerable** | **Probabilidad** | **Frecuencia más alta** |
|:---|:---|:---|:---|
| 1 Despreciable | $10^{-2}$ | A Remota | $10^{-4}$ |
| 2 Menor | $10^{-3}$ | B Improbable | $10^{-3}$ |
| 3 Moderada | $10^{-4}$ | C Posible | $10^{-2}$ |
| 4 Mayor | $10^{-5}$ | D Probable | $10^{-1}$ |
| 5 Catastrófica | $10^{-6}$ | E Frecuente | 1 |

Tabla 1: El criterio predeterminado para la plantilla IEC 61882, por año.



Las frecuencias tolerables deciden si un evento peligroso cumple el criterio. Las frecuencias más altas de los niveles de probabilidad convierten la frecuencia mitigada de un escenario en un nivel de probabilidad, que el estudio puede proponer a la hoja de trabajo del HAZOP. Bajo las tablas, el equipo fija la gravedad a partir de la cual los escenarios pasan al LOPA. De forma predeterminada es el segundo nivel más alto, de modo que los escenarios de los dos niveles más altos pasan al LOPA. Cuando la opción **Los escenarios del mismo evento peligroso se suman frente a su frecuencia tolerable** (*The scenarios of the same hazardous event add up against its tolerable frequency*) está activada, los escenarios que conducen al mismo evento peligroso suman sus frecuencias, y la suma debe cumplir la frecuencia tolerable más baja entre ellos.



<a id="fig:lopa_criterion"></a>
![La pestaña Criterio (<em>Criterion</em>) con los niveles de la plantilla IEC 61882.](images/screens_lopa/lopa_07_criterion.png)

*Figura 2: La pestaña Criterio (<em>Criterion</em>) con los niveles de la plantilla IEC 61882.*



#### El catálogo

La pestaña **Catálogo** (*Catalog*) muestra el catálogo que da al estudio sus números. DWSIM incluye el catálogo “Open sources (DWSIM)”, con 18 eventos iniciadores y 16 capas de protección. Sus valores provienen de documentos que cualquiera puede leer gratuitamente, y cada valor lleva su fuente: la mayoría proviene de la guía LOPA EGPC-PSM-GL-015 \[5\], que reproduce las tablas del CCPS \[2\], y los demás provienen de la edición gratuita del Kenexis SIS Engineering Handbook \[6\]. Cada evento iniciador enumera los fallos de funcionamiento del modelo HAZOP que lo toman, y cada capa de protección da el tipo de salvaguarda que la toma de forma predeterminada. Entre las entradas están la falla de un lazo de control del BPCS (que incluye su transmisor y su válvula de control) con 0.1 por año, la falla de una bomba, un compresor, un ventilador o un soplador, la pérdida de un servicio auxiliar y la pérdida de energía eléctrica con 0.1 por año, la falla del operador al realizar una tarea de rutina con 0.01 por oportunidad, la respuesta del operador a una alarma con 10 min o más con una PFD de 0.1, una válvula de alivio de resorte con 0.01, y una SIF de SIL 1, 2 y 3 con 0.1, 0.01 y 0.001.

El catálogo de DWSIM permanece tal como está. El equipo lo copia para introducir los números de la empresa, exporta un catálogo como un archivo JSON que otros importan, y asigna un catálogo al estudio, como hace con las plantillas del estudio HAZOP.



<a id="fig:lopa_catalog"></a>
![La pestaña Catálogo (<em>Catalog</em>) con el catálogo de DWSIM de eventos iniciadores y capas de protección.](images/screens_lopa/lopa_08_catalog.png)

*Figura 3: La pestaña Catálogo (<em>Catalog</em>) con el catálogo de DWSIM de eventos iniciadores y capas de protección.*



#### Escenarios

**Tomar los escenarios del estudio HAZOP** (*Take the scenarios from the HAZOP study*) en la pestaña Escenarios (*Scenarios*) toma cada causa aceptada cuya gravedad antes de las recomendaciones es igual o superior a la del criterio. Las causas que el equipo no ha clasificado quedan fuera hasta que el equipo las clasifica, y el mismo botón las toma después sin tocar los escenarios existentes. Cuando la causa es un fallo de funcionamiento del modelo, DWSIM da al escenario su evento iniciador del catálogo: una válvula de control que falla o un sensor de un lazo que lee mal toma la falla del lazo de control del BPCS, una bomba o un compresor que se detiene toma la falla de una bomba o de un compresor, y la pérdida de un servicio auxiliar o de la energía eléctrica toma su propia entrada. Para las causas que escribió el equipo, el equipo elige una entrada del catálogo o escribe su propia frecuencia. Un error del operador ocurre una vez en cierto número de tareas, por lo que su entrada es una probabilidad por demanda, y la frecuencia es esa probabilidad multiplicada por las demandas por año.

Cada escenario tiene su descripción (el nodo, la desviación y la causa), la consecuencia, el evento peligroso, la gravedad, el evento iniciador con las palabras del catálogo y con las del equipo, la frecuencia, las demandas por año, la fuente de la frecuencia y las notas. También guarda una huella de su causa: el texto, las consecuencias, la gravedad, el fallo de funcionamiento y el objeto. Cuando el equipo cambia la causa en el estudio HAZOP, el escenario muestra “Cambiado en el HAZOP” (*Changed in the HAZOP*), y cuando la causa sale del estudio HAZOP o queda por debajo del criterio, muestra “No está en el HAZOP” (*Not in the HAZOP*). **Take the change from the HAZOP** trae al escenario el nuevo texto, la consecuencia y la gravedad, y conserva su evento iniciador y sus factores.

La pestaña Escenarios muestra la lista de escenarios arriba y las partes del escenario seleccionado en cuatro subpestañas debajo de ella: **Escenario** (*Scenario*) (sus campos y la propuesta del asistente), **Factores** (*Factors*), **Capas de protección** (*Protection layers*) y **Hipótesis del APR** (*PrHA hypotheses*). Cada parte cabe en la pantalla de una computadora portátil, de modo que la lista y la parte en la que trabaja el equipo permanecen visibles a la vez.



<a id="fig:lopa_scenarios"></a>
![Los seis escenarios del estudio de ejemplo, con el escenario de PV-200 que falla cerrada seleccionado.](images/screens_lopa/lopa_02_scenarios.png)

*Figura 4: Los seis escenarios del estudio de ejemplo, con el escenario de PV-200 que falla cerrada seleccionado.*



El PrHA del diagrama de flujo también puede dar escenarios. **Leer el APR** (*Read the PrHA*) enumera sus líneas, y **Agregar las líneas seleccionadas como escenarios** (*Add the selected lines as scenarios*) crea un escenario a partir de cada línea seleccionada, con la frecuencia de la fuga como evento iniciador y la ignición de la fuga como un factor. El equipo da la gravedad, porque el PrHA clasifica con su propia matriz de 5x4.

#### Condiciones habilitantes y modificadores condicionales

Cada escenario tiene una lista de factores, cada uno con un tipo (habilitante, ignición, presencia, fatalidad u otro), un texto, una probabilidad y una fuente \[3\]. Una condición habilitante es un estado en el que debe estar la planta para que el evento iniciador conduzca al peligro, y un modificador condicional es la probabilidad de que el peligro dañe a alguien: la liberación se enciende, una persona está en el área, o la exposición es fatal. La frecuencia antes de las capas es el evento iniciador multiplicado por todos los factores.

Cuando se ha leído el PrHA, el estudio ofrece como factores la ignición de las fugas de los objetos del escenario. Para cada fuga hay dos: la ignición total, inmediata y retardada, que es 1 con la configuración predeterminada de ignición retardada del PrHA (método B del Purple Book \[7\], en el que toda nube que no se enciende de inmediato se enciende después), y la ignición inmediata por sí sola.



<a id="fig:lopa_factors"></a>
![El escenario del drenaje de V-100 dejado abierto después del mantenimiento, con su evento iniciador por demanda y sus tres factores.](images/screens_lopa/lopa_04_factors.png)

*Figura 5: El escenario del drenaje de V-100 dejado abierto después del mantenimiento, con su evento iniciador por demanda y sus tres factores.*



#### Capas de protección y verificaciones de DWSIM

Las capas candidatas de un escenario son las salvaguardas de su causa, y cada una toma la entrada del catálogo de su tipo: una alarma toma la respuesta del operador a una alarma, un controlador toma el lazo de control del BPCS, un enclavamiento toma el enclavamiento del BPCS y una válvula de alivio toma la válvula de alivio de resorte. El equipo agrega capas, cambia su entrada del catálogo o su PFD, y acredita o excluye cada una. Cuando un enclavamiento es una SIF, el equipo le asigna una de las entradas de SIF del catálogo, y el estudio lo trata como una SIF.

DWSIM verifica cada capa antes de que el estudio la acredite, y la columna Verificación (*Check*) indica si la capa pasó, fue rechazada o no se verificó, con el motivo en la columna Motivo (*Why*).

Independencia del evento iniciador:  
una capa no puede necesitar el objeto que falla, ni una parte del lazo de control de ese objeto, porque la falla del lazo del BPCS del catálogo cubre el transmisor, el controlador y la válvula del lazo.

Independencia de las demás capas:  
cuando dos capas comparten un sensor o un elemento final, cuentan una sola vez. DWSIM conserva una de ellas en este orden: dispositivo de alivio, SIF, disparo del BPCS, alarma, válvula de retención, controlador.

El BPCS:  
según IEC 61511-1:2016, cláusula 9.3.4 \[4\], un escenario acredita como máximo una capa del BPCS cuando el BPCS es el evento iniciador, y dos cuando no lo es. Las alarmas con la respuesta del operador y los disparos que no son SIF cuentan como capas del BPCS.

Procedimientos y aislamiento manual:  
un procedimiento no es una capa de protección por sí mismo \[1\]. Un aislamiento manual necesita una alarma que avise al operador, y cuando el escenario tiene una, el aislamiento manual es la respuesta a esa alarma y cuenta una sola vez con ella.

La ejecución dinámica:  
cuando el estudio HAZOP ejecutó la causa en el modelo dinámico, una alarma debe dejar al operador el tiempo de respuesta del estudio HAZOP (10 min de forma predeterminada) antes del límite, incluido el recorrido del operador de campo hasta la válvula, y un disparo debe ocurrir en la ejecución.

La válvula de alivio:  
el orificio instalado de la PSV debe cubrir el área según API 520 \[8\] de la carga de alivio que el modelo en estado estacionario del estudio HAZOP calculó para la causa.

DWSIM retira el crédito de una capa rechazada. El equipo aún puede acreditarla una vez que escribe su motivo, y la siguiente verificación conserva esa decisión.



<a id="fig:lopa_layers"></a>
![Las capas de protección del escenario de PV-200 que falla cerrada: DWSIM rechazó la alarma de PIT-200, que comparte su transmisor con el disparo, y el aislamiento manual, y el disparo pasó.](images/screens_lopa/lopa_03_layers.png)

*Figura 6: Las capas de protección del escenario de PV-200 que falla cerrada: DWSIM rechazó la alarma de PIT-200, que comparte su transmisor con el disparo, y el aislamiento manual, y el disparo pasó.*



#### Resultados y SIL objetivo

**Calcular** (*Compute*) en la pestaña Resultados (*Results*) multiplica la frecuencia de cada escenario antes de las capas por la PFD de cada capa acreditada, lo que da la frecuencia mitigada del escenario y su nivel de probabilidad. Los escenarios de un evento peligroso se suman, y la relación entre la suma y la frecuencia tolerable más baja entre ellos indica si el evento está dentro del criterio. La frecuencia sin las SIF cuenta solo las capas acreditadas que no son SIF, y la reducción de riesgo que debe aportar una SIF es esa frecuencia dividida entre la frecuencia tolerable. Su banda da el SIL objetivo del evento (tabla [2](#tab:lopa_sil)), y la ventana escribe una recomendación para cada evento que está por encima del criterio.



<a id="tab:lopa_sil"></a>



| **Reducción de riesgo para una SIF** | **SIL objetivo** |
|:---|:---|
| Hasta 10 | No se necesita una SIF; cuando el evento está por encima del criterio, otra capa puede cerrar la brecha |
| Más de 10, hasta 100 | SIL 1 |
| Más de 100, hasta 1000 | SIL 2 |
| Más de 1000, hasta 10000 | SIL 3 |
| Más de 10000 | Más allá de SIL 3: cambie el diseño |

Tabla 2: El SIL objetivo a partir de la reducción de riesgo que debe aportar una SIF (IEC 61511-1, modo de baja demanda).





<a id="fig:lopa_results"></a>
![La pestaña Resultados (<em>Results</em>) del estudio de ejemplo: los eventos peligrosos, los escenarios y las SIF.](images/screens_lopa/lopa_05_results.png)

*Figura 7: La pestaña Resultados (<em>Results</em>) del estudio de ejemplo: los eventos peligrosos, los escenarios y las SIF.*



#### Funciones instrumentadas de seguridad

Cada capa acreditada cuya entrada del catálogo es una SIF pertenece a la SIF de su nombre, y el SIL objetivo de una SIF es el objetivo más alto entre los eventos que protege. La cuadrícula de SIF da el SIL que acreditan las capas, el objetivo y el estado (suficiente, elevar a un SIL más alto o cambiar el diseño). DWSIM redacta la especificación de requisitos de seguridad (SRS) de cada SIF: los sensores, la lógica, los elementos finales y el estado seguro provienen del enclavamiento del mismo nombre en el Operator Training Simulator, y el tiempo del disparo después de la falla proviene de las ejecuciones dinámicas del estudio HAZOP. El equipo escribe el estado seguro, el tiempo de seguridad del proceso, el tiempo de respuesta requerido y el intervalo de prueba de verificación, para el que DWSIM propone 12 meses. El borrador es un punto de partida que el equipo completa y verifica frente a la cláusula 10 de IEC 61511-1 \[4\].

#### Propuestas al estudio HAZOP

**Proponer los resultados al estudio HAZOP** (*Propose the results to the HAZOP study*) envía, para cada escenario completo que provino de una causa, la clasificación después de las capas (la gravedad y el nivel de probabilidad de la frecuencia mitigada) y la recomendación de su evento a esa causa, como una propuesta marcada como LOPA. El equipo la acepta o la rechaza en la hoja de trabajo del HAZOP. El LOPA no es el asistente de IA, por lo que estas propuestas quedan fuera de los elementos asistidos por la IA.

#### Sugerencias

El panel **Sugerencias** (*Hints*), a la derecha de las pestañas, enumera las verificaciones de DWSIM del estudio junto a las sugerencias del asistente de IA. El botón **Sugerencias** de la parte superior muestra cuántas sugerencias están abiertas, y muestra y oculta el panel. Cada sugerencia tiene una bombilla: naranja para una advertencia de las verificaciones de DWSIM, amarilla para un dato informativo y azul para una sugerencia del asistente. Cuando el equipo selecciona una sugerencia, el cuadro que está bajo la lista muestra su texto completo, y los botones **Aceptar** (*Accept*), **Descartar** (*Set aside*), **Mostrar el escenario** (*Show the scenario*) y **Pedir una revisión al asistente** (*Ask the assistant for a review*) la responden. Las verificaciones de DWSIM se ejecutan cada vez que se abre una pestaña. Encuentran los escenarios a los que les falta un número, los escenarios cuya causa cambió en el estudio HAZOP o salió de él, las frecuencias propias del equipo para un evento iniciador, los factores que juntos reducen la frecuencia más de 100 veces, las capas rechazadas que el equipo acredita, los eventos peligrosos por encima del criterio, y las SIF que están más allá de SIL 3, por debajo de su objetivo, sin un tiempo de seguridad del proceso o con una respuesta más lenta que la mitad de este.



<a id="fig:lopa_hints"></a>
![El panel Sugerencias (<em>Hints</em>) del estudio de ejemplo, junto a la pestaña Resultados (<em>Results</em>), con los cinco hallazgos de las verificaciones de DWSIM.](images/screens_lopa/lopa_06_hints.png)

*Figura 8: El panel Sugerencias (<em>Hints</em>) del estudio de ejemplo, junto a la pestaña Resultados (<em>Results</em>), con los cinco hallazgos de las verificaciones de DWSIM.*



#### Informes

**Exportar informe** (*Export report*) escribe, en una carpeta, el informe en Word y en PDF, el libro de Excel con las hojas Study, Scenarios, Layers, Events, SIF y Catalog, y el P&ID que CADCraft dibuja con los sensores y los elementos finales de cada SIF marcados (por ahora, sus burbujas de instrumento quedan en negro). El informe tiene el estudio y el equipo, el criterio, los resultados por evento, cada escenario con sus factores, sus capas, las verificaciones de DWSIM y la tendencia de la ejecución dinámica del HAZOP que las verifica, las SIF con el borrador de su SRS, las recomendaciones, los escenarios aún por completar, los elementos asistidos por la IA y las entradas del catálogo que usa el estudio con sus fuentes. **Formato del documento...** (*Document form...*) elige el formato del informe, Petrobras N-381 o ISO 7200, y llena sus campos (sección [Formatos de los documentos](247-planos-con-cadcraft.md#sec:document_forms)).

Los estudios LOPA también van al informe de la simulación. Cuando el diagrama de flujo tiene un estudio LOPA y la suscripción es Premium, la ventana Informe (*Report*) del menú Resultados (*Results*) ofrece la sección **Estudio LOPA** (*LOPA Study*), en la que usted marca los estudios que incluye el informe. La sección se escribe con las demás secciones del informe, como PDF, Word, Excel o HTML.

#### El asistente de IA

El asistente de IA de DWSIM tiene nueve herramientas para el estudio LOPA. Sus nombres empiezan con `dwsim_lopa_` y terminan en inspect, study, import, scenario, results, draft, tips, tip y export. Con ellas, el asistente lee los estudios y el catálogo, inicia un estudio, toma los escenarios, lee un escenario con sus verificaciones, lee los resultados, propone un evento iniciador, factores, capas o una recomendación para un escenario, escribe sugerencias y exporta el informe. Todo lo que escribe espera la decisión del equipo: una propuesta espera en su escenario con **Aceptar propuesta** (*Accept proposal*) y **Rechazar propuesta** (*Reject proposal*), y una sugerencia espera en el panel Sugerencias (*Hints*). **Pedir al asistente que revise este escenario** (*Ask the assistant to review this scenario*), en la pestaña Escenarios (*Scenarios*), envía el escenario seleccionado al asistente.

#### Ejemplo: la planta de separación en dos etapas

El archivo `hazop_two_stage_separation.dwxmz` de los tutoriales contiene, junto a los estudios HAZOP de la planta de separación en dos etapas, un estudio LOPA en cada idioma (“Unit 100 LOPA” y “LOPA da Unidade 100”). El estudio toma las 6 causas de gravedad 4 y 5. Dos causas de gravedad 3 quedan por debajo del criterio, y 49 causas aceptadas quedan fuera porque todavía no están clasificadas. La tabla [3](#tab:lopa_example) da los cuatro eventos peligrosos.



<a id="tab:lopa_example"></a>



|  |  |  |  |  |  |
|:---|:---|:---|:---|:---|:---|
| **Evento peligroso** | **Tolerable** |  |  |  |  |
| **SIF** | **Mitigada** |  |  |  |  |
| **de riesgo** |  |  |  |  |  |
| **objetivo** |  |  |  |  |  |
| Sobrepresión de V-200 por paso de gas | $10^{-5}$ | $10^{-3}$ | $10^{-3}$ | 100 | SIL 1 |
| Pérdida de contención de V-100 en el drenaje | $10^{-6}$ | $2\times10^{-3}$ | $2\times10^{-3}$ | 2000 | SIL 3 |
| Sobrepresión de V-100 | $10^{-6}$ | $3\times10^{-1}$ | $3\times10^{-3}$ | 300000 | más allá de SIL 3 |
| Sobrepresión de V-200 | $10^{-5}$ | $3\times10^{-3}$ | $9\times10^{-6}$ | 300 | SIL 2 |

Tabla 3: Los eventos peligrosos del estudio de ejemplo, por año.



Sobrepresión de V-200 por paso de gas:  
cuando LV-100 falla abierta, que es una falla del lazo del BPCS con 0.1 por año, 2.62 t/h de gas pasan a V-200. DWSIM rechazó el aislamiento manual de LV-100, porque en ese escenario una alarma no avisa al operador. El equipo agregó una PSV-200 planificada, dimensionada para el paso de gas (orificio H), con una PFD de 0.01, lo que lleva el evento a $10^{-3}$ por año. El evento aún necesita una SIF de SIL 1 con una reducción de riesgo de 100.

Pérdida de contención de V-100 en el drenaje:  
el operador deja abierto el drenaje de V-100 después del mantenimiento, con una probabilidad de 0.01 por tarea y 4 tareas al año. Los factores son el mantenimiento con la unidad en operación (0.5), la ignición inmediata de la fuga pequeña desde el espacio de líquido de V-100 que calcula el PrHA (0.4), y un técnico cerca del drenaje (0.25). DWSIM rechazó la lista de verificación de retorno del mantenimiento porque es un procedimiento, por lo que el evento llega a $2\times10^{-3}$ por año y necesita SIL 3. Cuando el evento iniciador es un error del operador, las soluciones inherentes van primero: un precinto o un candado en la válvula de drenaje, o una segunda válvula de bloqueo, reducen la frecuencia del propio error.

Sobrepresión de V-100:  
tres escenarios conducen a ella: un tapón de hidratos en la línea 3 (el valor propio del equipo de 0.1 por año, dos tapones en 20 años), PV-100 que falla cerrada, y la medición de PIC-100 que falla baja. El disparo por alta presión de V-100 (PIT-100 HH, que cierra FV-100) se acredita en cada uno como una SIF de SIL 2. En los escenarios de PV-100 y de PIC-100, DWSIM rechazó la alarma de PIT-100 porque comparte PIT-100 con el disparo. En el escenario de PV-100 que falla cerrada, el disparo pasó porque llega a los 03:45 en la ejecución dinámica, con la falla a los 01:00. Los tres escenarios suman $3\times10^{-3}$ por año frente a $10^{-6}$, la frecuencia tolerable más baja de los tres. El evento necesita una reducción de riesgo de 300000, más allá de SIL 3, por lo que el diseño debe cambiar. El modelo en estado estacionario del estudio HAZOP muestra que V-100 puede alcanzar 44 bar g frente a su presión de diseño estimada de 31.9 bar g, de modo que el equipo mira primero una válvula de alivio dimensionada para la salida bloqueada (1.13 t/h, orificio D) o una presión de diseño superior a 44 bar g.

Sobrepresión de V-200:  
cuando PV-200 falla cerrada, la falla del lazo del BPCS con 0.1 por año se multiplica por la presencia de alguien en el área (0.1, porque las rondas toman 2.4 h al día) y por la ignición de la liberación (0.3). El disparo por alta presión de V-200 (PIT-200 HH, que cierra LV-100 y pone PIC-200 en manual) se acredita como una SIF de SIL 2 con una PFD de $3\times10^{-3}$, y DWSIM rechazó la alarma de PIT-200 porque comparte el transmisor. El evento llega a $9\times10^{-6}$ por año, dentro de $10^{-5}$, y el SIL 2 acreditado es suficiente. Su borrador de SRS da el disparo 02:05 después de la falla, un tiempo de seguridad del proceso de 600 s, un tiempo de respuesta de 60 s y un intervalo de prueba de verificación de 12 meses.

En total, un evento peligroso está dentro del criterio y tres están por encima de él. Las sugerencias de DWSIM repiten los tres eventos que están por encima del criterio, el disparo por alta presión de V-100 que tendría que ir más allá de SIL 3, y la frecuencia propia del equipo para el escenario de hidratos. El informe del estudio de ejemplo (14 páginas) se publica con los tutoriales, junto con el libro de Excel.

#### Limitaciones

- Los números del catálogo son valores típicos de fuentes abiertas. Si una empresa tiene sus propios datos o su propio criterio de riesgo, los introduce en una copia del catálogo y en la pestaña Criterio (*Criterion*).

- DWSIM verifica una capa frente al modelo solo cuando el estudio HAZOP ejecutó su causa: los disparos y las alarmas necesitan una ejecución dinámica, y las válvulas de alivio necesitan el dimensionamiento en estado estacionario de la causa. Si el diagrama de flujo no tiene una capa, como una válvula de alivio planificada, esa capa queda sin verificar.

- Los factores y las PFD que escribe el equipo son responsabilidad del equipo. Si una SIF se acredita por debajo de la PFD del catálogo para su SIL, necesita la verificación del SIL de su diseño.

- La SRS es un borrador. El equipo la completa y la verifica frente a IEC 61511-1 antes del diseño de la SIF.

#### Referencias

Center for Chemical Process Safety, Layer of Protection Analysis: Simplified Process Risk Assessment, AIChE, New York, 2001.

Center for Chemical Process Safety, Guidelines for Initiating Events and Independent Protection Layers in Layer of Protection Analysis, Wiley/AIChE, Hoboken, 2015.

Center for Chemical Process Safety, Guidelines for Enabling Conditions and Conditional Modifiers in Layer of Protection Analysis, Wiley/AIChE, Hoboken, 2013.

IEC 61511-1:2016, Functional safety, Safety instrumented systems for the process industry sector, Part 1: Framework, definitions, system, hardware and application programming requirements, International Electrotechnical Commission, Geneva, 2016.

EGPC-PSM-GL-015, Layer of Protection Analysis (LOPA) Guideline, EGPC PSM committee.

Kenexis, SIS Engineering Handbook, free edition.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, The Hague, 1999.

API Standard 520, Sizing, Selection, and Installation of Pressure-relieving Devices, Part I, Sizing and Selection, 10th ed., American Petroleum Institute, Washington, 2020.

