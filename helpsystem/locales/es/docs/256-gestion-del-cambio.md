# Gestión del cambio

#### Descripción general {#descripción-general-47}

Una planta cambia después de sus estudios de peligros: un punto de consigna sube, una alarma se mueve, una válvula se reemplaza, entra un compuesto. OSHA 29 CFR 1910.119(l) \[1\] y las guías del CCPS \[2, 3\] piden a la empresa que revise cada cambio antes de que entre en servicio, y que capacite a los operadores y verifique la planta antes del arranque (la revisión de seguridad previa al arranque de 1910.119(i)). La revisión necesita saber qué toca el cambio.

La gestión del cambio (MOC) de DWSIM compara el diagrama de flujo abierto, que es la planta después del cambio, con la planta antes del cambio. Evalúa cada condición de operación frente a sus límites, y encuentra lo que el cambio alcanza en el estudio HAZOP (Sección [§](254-estudio-hazop.md#sec:hazop)), en el PrHA, en el estudio LOPA (Sección [§](255-estudio-lopa.md#sec:lopa)) y en el entrenamiento de operadores. Vuelve a ejecutar las causas alcanzadas en la nueva planta, y conserva el registro del cambio hasta su cierre. Todo lo que el asistente de IA propone espera la decisión del equipo.

La gestión del cambio forma parte de DWSIM Patreon, nivel 2 (Premium), en la interfaz clásica y en la interfaz multiplataforma. Una vez que la suscripción está activa, el menú **Seguridad de procesos** (*Process Safety*) tiene la entrada **Gestión del cambio** (*Management of Change*). La ventana tiene las pestañas **Líneas base** (*Baselines*), **Cambios** (*Changes*), **Comparación** (*Comparison*), **Impacto** (*Impact*), **Recuantificación** (*Requantification*), **Documentos** (*Documents*) y **Registro** (*Record*), en el orden del trabajo, y los botones **Nuevo cambio** (*New change*), **Eliminar** (*Delete*), **Guardar** (*Save*) y **Exportar informe...** (*Export report...*) en la parte superior. El botón **Sugerencias** (*Hints*), junto a ellos, muestra y oculta el panel de sugerencias a la derecha de las pestañas. La ventana se abre en la pestaña Líneas base mientras el diagrama de flujo no tiene un cambio, y en la pestaña Cambios una vez que tiene uno. La línea gris al pie de la ventana indica en qué punto está el cambio seleccionado: si se comparó, las líneas de impacto y los documentos aún pendientes, y los puntos del registro aún abiertos. Las etiquetas de la ventana están en inglés, y cada cambio tiene su propio idioma (inglés o portugués) para el informe y para las respuestas de DWSIM. Los cambios y las líneas base se guardan dentro del archivo de simulación.

#### Líneas base

Una línea base es una copia del diagrama de flujo que se guarda dentro del archivo de simulación: los objetos y sus conexiones, los compuestos, los paquetes de propiedades, las reacciones, y los enclavamientos y escenarios del entrenamiento de operadores. Los estudios quedan fuera de ella, porque los números de los estudios ya corresponden a la planta antes del cambio. El equipo toma una línea base en la pestaña Líneas base (*Baselines*) cuando el diagrama de flujo es la planta que estudió, y marca los estudios de los que la línea base es la planta. En el ejemplo de esta sección, la planta de separación en dos etapas de las secciones de HAZOP y LOPA, la línea base guarda 31 objetos en 137 kB. Cuando se cierra un cambio, una nueva línea base de la planta después del cambio pasa a ser la más reciente.

#### Los cambios y la planta antes de ellos

**Nuevo cambio** (*New change*) numera el cambio (MOC-001, MOC-002, ...) y lo compara con la línea base más reciente. La pestaña Cambios (*Changes*) contiene el título, la descripción, quién solicita el cambio, su tipo (permanente, temporal, de emergencia o reemplazo equivalente), la fecha en la que un cambio temporal deja de existir, el estado (borrador, evaluación preliminar, revisión, aprobado, implementado, cerrado) y el idioma. En lugar de una línea base, la planta antes del cambio puede ser otro archivo de simulación, que DWSIM lee como XML sin abrirlo. El diagrama de flujo abierto siempre es la planta después del cambio.



<a id="fig:moc_changes"></a>
![La pestaña Cambios (<em>Changes</em>) con el cambio del ejemplo, MOC-001, en inglés, y el mismo cambio en portugués, MOC-002.](images/screens_moc/moc_01_changes.png)

*Figura 1: La pestaña Cambios (<em>Changes</em>) con el cambio del ejemplo, MOC-001, en inglés, y el mismo cambio en portugués, MOC-002.*



En el ejemplo, operaciones quiere enviar más gas al cabezal de gas combustible, por lo que solicita subir el punto de consigna del PIC-200, que mantiene la presión del V-200, de 8 a 9 bar. El cambio también sube la alarma H del PIT-200 de 10.5 a 11 bar, para que no suene en operación normal. La alarma HH a 12 bar y el disparo por alta presión del V-200 se mantienen como están.

#### La comparación

La pestaña Comparación (*Comparison*) reconstruye los objetos de la planta antes del cambio a partir de su XML, con los tipos del diagrama de flujo abierto, de modo que ambas plantas leen sus valores a través de las mismas propiedades, nombres y unidades. La Tabla [1](#tab:moc_kinds) enumera lo que examina la comparación.



<a id="tab:moc_kinds"></a>



| **Tipo** | **Qué compara** |
|:---|:---|
| Objetos | Objetos agregados, eliminados y renombrados; las conexiones, por id de objeto |
| Entradas | Las propiedades editables de las operaciones unitarias y de las corrientes de alimentación; el punto de consigna, las ganancias, el modo y el rango de salida de los controladores; la presión de ajuste y el orificio de las válvulas de alivio |
| Alarmas | Las alarmas H, HH, L y LL de los instrumentos y la variable que miden |
| Enclavamientos | Los enclavamientos del entrenamiento de operadores, campo por campo |
| Modelos | Compuestos, paquetes de propiedades y reacciones |
| Condiciones de operación | Se comparan con sus límites |

Tabla 1: Lo que examina la comparación.



Una condición de operación cuenta cuando un límite la vigila y el cambio cruza el límite, o quita más del 25 % del margen hasta él. Los límites son las alarmas de los instrumentos, la presión de ajuste de una válvula de alivio frente a la presión de su entrada, y los límites de diseño de los estudios HAZOP frente a la mayor presión y temperatura de las corrientes del equipo. La condición antes del cambio se compara con el límite anterior, y la condición después del cambio, con el límite posterior, de modo que, si baja la presión de ajuste de una válvula de alivio, la diferencia aparece aunque la presión se mantenga. Si ningún límite vigila una corriente, esta cuenta cuando su presión varía más del 5 %, su temperatura más de 10 K, su flujo másico más del 10 % o una fracción molar más de 0.02. Cada diferencia está *más allá de un límite*, requiere *atención* (un margen que se redujo, una salvaguarda que cambió), o ha *cambiado*. En el ejemplo, la comparación encuentra las dos modificaciones, y ambas requieren atención.



<a id="fig:moc_comparison"></a>
![La comparación de MOC-001: la alarma H del PIT-200 y el punto de consigna del PIC-200.](images/screens_moc/moc_03_comparison.png)

*Figura 2: La comparación de MOC-001: la alarma H del PIT-200 y el punto de consigna del PIC-200.*



#### Lo que alcanza el cambio

La pestaña Impacto (*Impact*) enumera las partes de los estudios, del entrenamiento de operadores o de una evaluación preliminar que el cambio alcanza, cada una con su motivo. Un nodo HAZOP se alcanza cuando uno de sus objetos cambió; una causa, cuando su objeto o una de sus salvaguardas cambió; y una desviación, cuando una condición del nodo se movió hacia un límite en su dirección. El PrHA enumera las fugas de cada línea o equipo cuyo inventario o condiciones cambiaron. El LOPA enumera los escenarios cuyos objetos o capas cambiaron, y las SIF cuyo enclavamiento, sensores o elementos finales cambiaron. El entrenamiento enumera los operadores de las alarmas, enclavamientos y controladores cambiados, y los escenarios OTS que usan los objetos cambiados. Un cambio de una alarma alcanza solo lo que depende de ese nivel de alarma: una salvaguarda de alarma que indica ese nivel, y un enclavamiento o una SIF que lo lee. Cuando el diagrama de flujo no tiene un estudio, una evaluación preliminar sobre el modelo ocupa su lugar, y recomienda un estudio HAZOP cuando encuentra algo grave.

El equipo marca cada ítem como revalidado o no aplicable, con una nota, y una nueva comparación conserva las respuestas. Las listas **Estudio** (*Study*) y **Estado** (*Status*) de la parte superior muestran las líneas de un estudio o las que siguen pendientes, y los botones junto a **Marcar las líneas seleccionadas** (*Mark the selected lines*) responden varias líneas seleccionadas a la vez. En el ejemplo, el cambio alcanza 20 ítems: el nodo 3 V-200 y seis de sus causas en cada estudio HAZOP, el escenario 6 (PV-200 falla cerrada) en cada estudio LOPA a través de su capa de alarma del PIT-200, y cuatro ítems de entrenamiento.



<a id="fig:moc_impact"></a>
![El impacto de MOC-001.](images/screens_moc/moc_04_impact.png)

*Figura 3: El impacto de MOC-001.*



#### Los números antes y después

La pestaña Recuantificación (*Requantification*) vuelve a ejecutar, sobre el diagrama de flujo abierto, la cuantificación en estado estacionario y, cuando se solicita, las simulaciones dinámicas de las causas HAZOP alcanzadas, y vuelve a verificar las capas de los escenarios LOPA que les siguen. Trabaja sobre copias de los estudios, de modo que los estudios conservan los números que aprobó el equipo, y esos son los números antes del cambio. Un estudio HAZOP inicia sus simulaciones dinámicas desde un estado guardado, lo que desharía el cambio. Por eso, las simulaciones parten de una copia temporal del estado con los campos que el cambio alteró aplicados encima, y DWSIM elimina la copia después de las simulaciones. La Tabla [2](#tab:moc_example) da los números del ejemplo para la causa en la que la PV-200 falla cerrada.



<a id="tab:moc_example"></a>



| **Número**                         | **Antes** | **Después** |
|:-----------------------------------|:----------|:------------|
| Primera alarma (H del PIT-200)     | 02:15     | 02:25       |
| Límite (HH y el disparo a 12 bar)  | 03:00     | 02:55       |
| Tiempo de seguridad del proceso    | 00:45     | 00:30       |
| Disparo por alta presión del V-200 | 03:05     | 03:00       |

Tabla 2: PV-200 falla cerrada, antes y después de MOC-001 (simulación dinámica, falla a las 01:00).



Con el V-200 a 9 bar, la alarma H llega más tarde y el límite llega antes, de modo que el operador dispone de 30 s en lugar de 45 s. El disparo sigue actuando antes de que se supere el límite HH, por lo que la verificación de la SIF en el estudio LOPA sigue siendo satisfactoria. Si un límite llega más tarde, se interpreta como cambiado y no como mejor, porque el cambio puede haber movido la alarma o el disparo que fija el límite.



<a id="fig:moc_before_after"></a>
![La pestaña Recuantificación (<em>Requantification</em>) de MOC-001: 12 causas, 8 simulaciones dinámicas y 2 escenarios LOPA.](images/screens_moc/moc_05_before_after.png)

*Figura 4: La pestaña Recuantificación (<em>Requantification</em>) de MOC-001: 12 causas, 8 simulaciones dinámicas y 2 escenarios LOPA.*



#### Los documentos

La pestaña Documentos (*Documents*) enumera los documentos que el cambio pide al equipo revisar, cada uno con su motivo. DWSIM construye la lista a partir de tres fuentes:

- **Las diferencias:** si se agrega, se elimina o se conecta de otra forma un objeto, la lista incluye el diagrama de flujo de proceso, el P&ID, la lista de líneas, de equipos o de instrumentos, los isométricos, el plano de implantación o la configuración del sistema de control, y la hoja de datos de un equipo nuevo. Una alarma cambiada pide la lista de alarmas y puntos de consigna; un enclavamiento cambiado, la matriz de causa y efecto; la presión de ajuste o el orificio de una válvula de alivio, los cálculos y las hojas de datos de los dispositivos de alivio; una condición de una corriente, el balance de materia y energía; y una entrada de un equipo, su hoja de datos.

- **Los estudios:** el informe de cada estudio HAZOP, PrHA y LOPA con ítems en la pestaña Impacto (*Impact*), y el material de entrenamiento de operadores cuando el cambio alcanza escenarios de entrenamiento.

- **La evaluación preliminar:** los documentos de cada pregunta del cuestionario respondida con Sí, como las hojas de datos de seguridad para un compuesto nuevo, la especificación de requisitos de seguridad para una SIF, y los procedimientos.

En cada línea, el equipo escribe el número del documento, la revisión que incorpora el cambio, el responsable y una nota, y establece el estado como Pendiente, Revisado o No aplicable. **Revisado** (*Revised*), **No aplicable** (*Not applicable*) y **Pendiente** (*Pending*) marcan todas las líneas seleccionadas, y la lista **Estado** (*Status*) filtra la tabla. **Agregar documento** (*Add document*) agrega un documento que solo el equipo conoce, y **Quitar documento** (*Remove document*) lo quita. Si una línea que DWSIM listó no necesita una revisión, márquela como No aplicable con una nota. La lista sigue al cambio mientras está abierto: cuando el equipo compara de nuevo o responde la evaluación preliminar, las líneas conservan sus respuestas, entran líneas nuevas y sale cada línea cuyo motivo desapareció. Una vez que se cierra el cambio, la lista queda como estaba.

**Escribir borradores...** (*Write drafts...*) escribe, a partir del diagrama de flujo abierto, los documentos que DWSIM puede generar, en una carpeta que usted elige. Si hay más de una línea seleccionada, escribe esas líneas; en caso contrario, escribe todas las líneas que puede. La columna Borrador (*Draft*) indica lo que DWSIM puede escribir para cada línea y, una vez que los escribió, los archivos y la fecha. Los borradores son:

- el PFD con la tabla de corrientes, el P&ID con los objetos cambiados y agregados marcados, la hoja de datos de un ítem, el plano de implantación y los isométricos de tuberías, todos dibujados por CADCraft (si CADCraft no está instalado, el PFD es la imagen del diagrama de flujo con el cambio marcado);

- el balance de materia y energía del generador de informes, en PDF y Excel;

- la lista de equipos, la lista de instrumentos, la lista de alarmas y puntos de consigna y la matriz de causa y efecto, como libros de Excel escritos a partir del modelo, en los que las filas de los objetos que el cambio tocó están completadas e indican qué cambió;

- la lista de líneas, como archivo CSV;

- el borrador de la especificación de requisitos de seguridad de cada SIF del estudio LOPA, como libro de Excel;

- el informe de cada estudio HAZOP y LOPA, y el libro de inventario de un PrHA.

DWSIM no tiene un generador para la configuración del sistema de control, los cálculos de los dispositivos de alivio, las hojas de datos de seguridad, el material de entrenamiento, los procedimientos y el plan de emergencia, ni para los documentos que agregó el equipo. Un borrador es el punto de partida de la revisión, por lo que el estado de la línea queda en manos del equipo.



<a id="fig:moc_documents"></a>
![La pestaña Documentos (<em>Documents</em>) de MOC-001: ocho documentos de DWSIM y uno que agregó el equipo.](images/screens_moc/moc_07_documents.png)

*Figura 5: La pestaña Documentos (<em>Documents</em>) de MOC-001: ocho documentos de DWSIM y uno que agregó el equipo.*



#### El registro y el cierre

La pestaña Registro (*Record*) contiene la evaluación preliminar (doce preguntas, que DWSIM responde a partir de la comparación y del impacto cuando puede, y que el equipo responde o cambia), las acciones, las aprobaciones y la revisión de seguridad previa al arranque (ocho puntos). Una línea sobre estas partes enumera lo que todavía se interpone entre el cambio y su cierre, incluidos los documentos que siguen pendientes. **Cerrar el cambio...** (*Close the change...*) lo cierra, y los puntos que seguían abiertos quedan escritos en la nota de cierre. Cada estudio HAZOP, PrHA y LOPA que el cambio alcanzó recibe una revisión con el número del cambio y sus ítems, que muestran los informes de esos estudios. Una nueva línea base de la planta después del cambio pasa a ser la más reciente.



<a id="fig:moc_record"></a>
![La evaluación preliminar de MOC-001, con las respuestas de DWSIM y del equipo.](images/screens_moc/moc_06_record.png)

*Figura 6: La evaluación preliminar de MOC-001, con las respuestas de DWSIM y del equipo.*



La evaluación preliminar y la revisión previa al arranque hacen las preguntas de un cuestionario, y la línea sobre la tabla de la evaluación preliminar lo nombra. Una empresa que tiene su propio cuestionario de gestión del cambio puede cargarlo en lugar del de DWSIM. **Exportar cuestionario...** (*Export questionnaire...*) escribe el cuestionario actual en un archivo JSON, que es el punto de partida para el cuestionario propio de la empresa, e **Importar cuestionario...** (*Import questionnaire...*) carga un archivo. El archivo tiene un campo `Name`, una lista `Screening` y una lista `Pssr`. Cada pregunta tiene un campo `Key`, su `Text` en inglés y su `TextPt` en portugués, un campo `Rule` y una lista `Documents`. La regla es la clave de la pregunta de DWSIM cuya respuesta automática toma la pregunta (`chemistry`, `limits`, `safeguards`, `equipment`, `studies`, `sif`, `training`, `documents`, `temporary`, `people` o `newstudy` en la evaluación preliminar); si está vacía, solo responde el equipo. La lista `Documents` contiene lo que va a la pestaña Documentos cuando la respuesta es Sí: un tipo que DWSIM conoce (`pfd`, `pid`, `balance`, `equipment`, `lines`, `instruments`, `alarms`, `cause-effect`, `control`, `relief`, `layout`, `isometrics`, `sds`, `srs`, `training`, `procedures`, `emergency`) o el nombre de un documento de la empresa. El cambio actual toma el cuestionario importado mientras está abierto, y también lo toman los cambios nuevos del diagrama de flujo; las respuestas a las preguntas que conservan su clave se mantienen. Cada cambio conserva su propia copia, de modo que un cuestionario cargado más tarde no reescribe el registro de un cambio cerrado. **Usar el de DWSIM** (*Use DWSIM’s*) vuelve al cuestionario de DWSIM.

#### Marcas, informe y el asistente de IA

**Marcar en el diagrama de flujo y en 3D** (*Mark on the flowsheet and in 3D*) pone un halo en los objetos cambiados (naranja) y agregados (verde) del diagrama de flujo, y los resalta y etiqueta en la ventana 3D. **Exportar informe...** (*Export report...*), en la parte superior de la ventana, escribe el informe en Word y PDF, el libro de Excel y el P&ID con el cambio marcado. El informe tiene una sección con los documentos y nombra el cuestionario de la evaluación preliminar. En el P&ID, las líneas, los equipos y los instrumentos marcados toman el color de su marca. El panel Sugerencias (*Hints*) enumera los hallazgos de las verificaciones de DWSIM sobre el cambio: una comparación que falta, una condición más allá de un límite, una válvula de alivio o un enclavamiento con ítems pendientes, números que empeoran sin una acción, un objetivo SIL que subió, un cambio temporal que superó su fecha, entrenamiento pendiente una vez que se aprueba el cambio, documentos pendientes una vez que se implementa el cambio, y un cambio en servicio sin su revisión previa al arranque. El asistente de IA lee el cambio a través de sus herramientas, escribe sugerencias y puede dejar una propuesta (una descripción, respuestas de la evaluación preliminar y acciones), que entra en el cambio solo cuando el equipo la acepta. Solo el equipo aprueba, implementa o cierra un cambio, responde los ítems de impacto, marca los documentos y firma las aprobaciones. **Formato del documento...** (*Document form...*) elige el formato del informe, Petrobras N-381 o ISO 7200, y llena sus campos (sección [Formatos de los documentos](247-planos-con-cadcraft.md#sec:document_forms)).

Los cambios también van al informe de la simulación. Cuando el diagrama de flujo tiene un cambio y la suscripción es Premium, la ventana Informe (*Report*) del menú Resultados (*Results*) ofrece la sección **Gestión del cambio** (*Management of Change*), en la que usted marca los cambios que incluye el informe. La sección se escribe junto con las otras secciones del informe, como PDF, Word, Excel o HTML.

#### Limitaciones

- La comparación lee lo que contiene el diagrama de flujo. Si un cambio está fuera del modelo, como un procedimiento nuevo, un material de construcción nuevo o un cambio de personal, necesita las respuestas del equipo en la evaluación preliminar.

- El modelo en estado estacionario toma las condiciones del diagrama de flujo abierto tal como están. Si el cambio mueve el punto de operación, el diagrama de flujo debe resolverse en el nuevo punto antes de la comparación.

- La recuantificación ejecuta las causas que alcanza el cambio. Si el cambio afecta a una causa por otro camino, que los vínculos del estudio no muestran, esa causa necesita la revisión del equipo o una recuantificación de todo el estudio en la ventana HAZOP.

- DWSIM guarda nombres y fechas como aprobaciones; no tiene usuarios, firmas ni notificaciones. Si una empresa los necesita, mantiene el cambio también en su sistema de flujo de trabajo y adjunta el informe.

#### Referencias

OSHA 29 CFR 1910.119, Process Safety Management of Highly Hazardous Chemicals, párrafos (i) Pre-startup safety review y (l) Management of change, Departamento de Trabajo de los EE. UU.

Center for Chemical Process Safety, Guidelines for the Management of Change for Process Safety, Wiley/AIChE, Hoboken, 2008.

Center for Chemical Process Safety, Guidelines for Risk Based Process Safety, Wiley/AIChE, Hoboken, 2007.

