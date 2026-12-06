# Análisis preliminar de peligros (PHA)

#### Descripción general {#descripción-general-44}

Un análisis preliminar de peligros (PHA, llamado APR en Brasil) pregunta qué se almacena en la planta, cómo puede escapar y qué les ocurre a las personas, a los edificios y a los equipos de su alrededor cuando escapa. Cada línea de su hoja de trabajo es una hipótesis de accidente: una fuga de un tamaño dado desde un elemento dado, con sus causas, cómo la detectan los operadores, sus efectos, su frecuencia, su gravedad y el riesgo que da el par. Las guías del CCPS \[1\] describen el método.

Un equipo de PHA suele completar los efectos y las frecuencias a partir de la experiencia. El PHA de DWSIM los calcula a partir del diagrama de flujo. Toma de la simulación la retención y las condiciones de cada recipiente y de cada línea, abre en ellos los orificios estándar, ejecuta los modelos de liberación y de efectos, y escribe la hoja de trabajo a partir de los resultados. Cuando el diagrama de flujo tiene un modelo 3D de la planta, DWSIM sabe dónde está cada elemento, de modo que también indica a qué edificios llega un efecto, qué áreas son peligrosas, si el agua contra incendios llega a cada elemento y si las personas pueden salir a pie. La ventana 3D muestra cada uno de estos resultados sobre la planta. Todo lo que DWSIM propone es un borrador: el equipo lee la hoja de trabajo, cambia aquello con lo que no está de acuerdo y prioriza las recomendaciones.

El PHA forma parte de DWSIM Patreon, nivel 3 (Premium+), en la interfaz clásica y en la interfaz multiplataforma. Una vez que la suscripción está activa, el menú **Seguridad de procesos** (*Process Safety*) tiene la entrada **Análisis preliminar de peligros (PHA)** (*Preliminary Hazard Analysis (PHA)*). Un diagrama de flujo contiene un PHA, que se guarda dentro del archivo de simulación. DWSIM guarda el PHA en el diagrama de flujo cada vez que el equipo lo cambia, y **Guardar** (*Save*), en la parte superior, hace lo mismo a demanda; aun así, hay que guardar el archivo de simulación para conservarlo. Las etiquetas de la ventana están en inglés, y la lista **Idioma** (*Language*), en la parte superior, escribe los textos generados (los peligros, las causas, los efectos y las recomendaciones) en inglés o en portugués.

#### La ventana

Los botones de la parte superior son **Construir el inventario** (*Build the inventory*), **Guardar** (*Save*) y **Exportar a Excel...** (*Export to Excel...*), y el botón **Sugerencias** (*Hints*), junto a ellos, muestra y oculta el panel de sugerencias a la derecha de las pestañas (sección [Sugerencias y revisiones](#sec:pha_hints)). La línea gris al pie de la ventana indica en qué punto está el estudio: los elementos, las hipótesis de accidente y cuántas de ellas caen en cada categoría de riesgo después de las recomendaciones. Las pestañas se organizan en cinco grupos, en el orden del trabajo (tabla [1](#tab:pha_tabs)). Cuando esta sección nombra una pestaña, la pestaña está dentro de su grupo.



<a id="tab:pha_tabs"></a>



| **Grupo** | **Pestañas** | **Qué contienen** |
|:---|:---|:---|
| Planta (*Plant*) | Inventario (*Inventory*), Áreas (*Areas*), Datos de los compuestos (*Compound data*) | Lo que contiene la planta y dónde |
| Liberaciones y efectos (*Releases and effects*) | Liberaciones (*Releases*), Efectos (*Effects*), Edificios (*Buildings*) | Lo que puede fugarse, hasta dónde llegan sus efectos y a qué edificios llegan |
| Disposición (*Layout*) | Plano de implantación (*Plot plan*), Áreas peligrosas (*Hazardous areas*), Ubicación de edificios (*Building siting*), Cobertura contra incendios (*Fire coverage*), Rutas de escape (*Escape routes*) | Los estudios que dependen de la posición de los equipos y de los edificios |
| Riesgo (*Risk*) | Hoja de trabajo del PHA (*PHA worksheet*), Matriz de riesgo (*Risk matrix*) | Las hipótesis de accidente con su frecuencia, gravedad y riesgo |
| Configuración (*Settings*) |  | Las suposiciones del estudio |

Tabla 1: Los grupos de pestañas de la ventana del PHA.



Cuando una tabla de la ventana es más ancha que el espacio que tiene, la tabla se desplaza hacia los lados y mantiene completos los encabezados de sus columnas. En una pantalla de menos de 1400 píxeles de ancho, la ventana se abre con el panel de sugerencias oculto, para que las tablas tengan todo el ancho.

#### El inventario, las áreas y los datos de los compuestos

La ventana se abre en la pestaña **Inventario** (*Inventory*). Cuando el estudio es nuevo, pulse **Construir el inventario** (*Build the inventory*): DWSIM lee el diagrama de flujo, lo divide en elementos y ejecuta todos los modelos del estudio. La línea de estado de la parte inferior muestra cuándo se construyó el inventario. Pulse el botón de nuevo cada vez que cambien el diagrama de flujo o el sitio 3D, para que el PHA siga las nuevas condiciones.

La tabla tiene una fila por elemento. Un recipiente es un elemento, y también lo es cada línea del modelo 3D de la planta que sale de él. Para cada elemento, DWSIM da su volumen, el líquido y el vapor que contiene, qué parte de ellos es inflamable o tóxica, su presión y su temperatura, la energía que almacena la presión y los peligros que encuentra. Si DWSIM tiene que estimar un volumen (por ejemplo, el de una línea cuya longitud proviene de la disposición 3D), marca el volumen con un asterisco. Cuando usted selecciona una fila, el panel de abajo explica cada peligro con los números del elemento, y la tabla de la derecha enumera los compuestos del elemento y su clase.



<a id="fig:pha_inventory"></a>
![La pestaña Inventario (<em>Inventory</em>) del ejemplo: 12 elementos en 2 áreas contienen 1945 kg, todo inflamable.](images/screens_pha/pha_00_inventory.png)

*Figura 1: La pestaña Inventario (<em>Inventory</em>) del ejemplo: 12 elementos en 2 áreas contienen 1945 kg, todo inflamable.*



La pestaña **Áreas** (*Areas*) agrupa los elementos. Las áreas son los nodos de un estudio HAZOP (sección [§](254-estudio-hazop.md#sec:hazop)): si el diagrama de flujo tiene un estudio HAZOP, el PHA toma los nodos del primero, y si no lo tiene, toma los nodos que DWSIM propone. La lista **Áreas** de la pestaña Configuración (*Settings*) elige otro estudio o los nodos propuestos. La hoja de trabajo, el plano de implantación y las rutas de escape usan las áreas.

Los modelos de efectos necesitan los límites de inflamabilidad, el punto de inflamación y la temperatura de autoignición de cada compuesto, y los modelos tóxicos necesitan los límites de exposición y las constantes probit. La pestaña **Datos de los compuestos** (*Compound data*) los muestra con su fuente. Los valores provienen de la tabla que se distribuye con DWSIM (NIOSH, EPA AEGL, DOE PAC y PubChem), y los probits provienen del Green Book neerlandés \[2\]. La tabla deja vacíos los ERPG de la AIHA, porque la AIHA los licencia solo para uso no comercial. Escriba un valor en una celda para reemplazar el de la tabla en este diagrama de flujo, y borre la celda para recuperar el valor de la tabla.

#### Liberaciones

La pestaña **Liberaciones** (*Releases*) abre los orificios estándar en cada elemento: una fuga pequeña de 6.4 mm, una fuga mediana de 25 mm, una fuga grande de 102 mm y la ruptura (406 mm, o el diámetro interno de una línea cuando es menor). Un recipiente fuga desde su espacio de gas y desde su espacio de líquido, y una línea fuga desde un punto. Para cada orificio, DWSIM da la fase que sale, el caudal, la presión en el orificio cuando el flujo es crítico, el inventario que puede escapar, cuánto tarda, la alimentación que sigue entrando y el tipo de liberación. Un gas o un fluido bifásico pasa por la tobera de equilibrio homogéneo del paquete de propiedades, de modo que el caudal y el flash en el orificio provienen de la misma termodinámica que el diagrama de flujo. Un líquido sigue la ecuación de Bernoulli con su carga estática, y luego se vaporiza súbitamente. Una liberación es instantánea cuando libera 4536 kg en menos de 3 minutos (API RP 581 \[3\]).

La última columna es la frecuencia de la liberación por año, de las tablas del Purple Book neerlandés \[4\]: la tabla 3.3 para los recipientes y la tabla 3.7 para las líneas. El Purple Book no asigna una frecuencia a los orificios mediano y grande de un recipiente, por lo que esas filas tienen una frecuencia de cero. DWSIM igualmente calcula sus efectos, pero no cuentan en el riesgo y no se convierten en líneas de la hoja de trabajo.

#### Efectos

La pestaña **Efectos** (*Effects*) sigue cada liberación en cada caso meteorológico. Una ignición inmediata da un incendio de chorro (Chamberlain), un incendio de charco o una bola de fuego (Yellow Book \[5\]). Una ignición retardada quema la nube como una llamarada hasta su límite inferior de inflamabilidad, y la parte de la nube entre los límites explota (multienergía de TNO). Si el fluido es tóxico, la nube llega hasta el límite tóxico de su peor compuesto. La pestaña Configuración (*Settings*) define los casos meteorológicos.

Para cada efecto, la tabla da el modelo, el tamaño de la llama, del charco o de la bola de fuego, la masa que participa, las distancias hasta los niveles del estudio (37.5, 12.5 y 5 kW/m$^{2}$ para el calor, 0.3, 0.1 y 0.03 bar para la sobrepresión, el LFL y la mitad de este para la nube), las distancias hasta el 1 % y el 50 % de letalidad, la gravedad y la frecuencia. La columna **Notas** (*Notes*) explica el resultado, por ejemplo por qué el efecto tiene su gravedad.



<a id="fig:pha_effects"></a>
![La pestaña Efectos (<em>Effects</em>), con la bola de fuego de la fuga grande del espacio de gas de V-100 seleccionada.](images/screens_pha/pha_04b_effects_fireball.png)

*Figura 2: La pestaña Efectos (<em>Effects</em>), con la bola de fuego de la fuga grande del espacio de gas de V-100 seleccionada.*



Elija una fila y pulse **Mostrar en 3D** (*Show in 3D*), o haga doble clic en la fila, para ver el efecto en la ventana 3D. Si la ventana 3D no está abierta, DWSIM la abre. La ventana dibuja la llama, el charco, la bola de fuego o la nube en el elemento que fuga, pone anillos en el suelo en los niveles del estudio y escribe el nombre del efecto encima de él (figura [3](#fig:pha_3d_fireball)). El efecto permanece en la ventana hasta que usted muestre otro o pulse **Borrar la vista 3D** (*Clear the 3D view*). Una nube se desplaza en la dirección que indica **Viento hacia, en los dibujos 3D** (*Wind toward, in the 3D drawings*) de la pestaña Configuración (*Settings*), en grados desde el eje +X del modelo 3D y en sentido antihorario.



<a id="fig:pha_3d_fireball"></a>
![La bola de fuego de la fuga grande de gas de V-100 en la ventana 3D, con los anillos de 37.5, 12.5 y 5 kW/m<span class="math inline">\(^{2}\)</span>.](images/screens_pha/pha_3d_fireball.jpg)

*Figura 3: La bola de fuego de la fuga grande de gas de V-100 en la ventana 3D, con los anillos de 37.5, 12.5 y 5 kW/m<span class="math inline">\(^{2}\)</span>.*



#### El sitio, los edificios y el plano de implantación

El PHA ubica los efectos en la planta con el modelo 3D de la planta, que DWSIM construye a partir del diagrama de flujo. Los edificios, los hidrantes, los puntos de reunión y la cerca provienen del sitio de la ventana 3D, donde la barra de construcción los coloca. El PHA toma los efectos en cada edificio y su ubicación, cuenta los chorros de manguera de cada Hidrante (*Fire Hydrant*), toma cada Punto de reunión (*Assembly Point*) como punto de reunión de las rutas de escape, y toma la cerca como el límite del sitio y sus puertas como las salidas. Una vez que el sitio cambia, pulse **Construir el inventario** (*Build the inventory*) de nuevo para que el estudio lo lea.

La pestaña **Edificios** (*Buildings*) enumera, para cada edificio, cada efecto que llega a él, el peor primero. Las columnas dan la fuga, el efecto, las condiciones meteorológicas, la distancia de la fuga al edificio, el efecto en el edificio (el calor, la sobrepresión o la concentración), la probabilidad de muerte de las personas que están dentro y fuera, y la probabilidad de daño grave al edificio en una explosión.

La pestaña **Plano de implantación** (*Plot plan*) dibuja la planta vista desde arriba, con los equipos y las líneas del modelo 3D de la planta y los edificios y la cerca del sitio. Los botones de la parte superior eligen lo que muestra (tabla [2](#tab:pha_plot)), y **Guardar PNG...** (*Save PNG...*) escribe la imagen en un archivo. En todos los modos, si un edificio está contorneado en rojo, el edificio queda alcanzado por el 1 % de letalidad o por un daño grave.



<a id="tab:pha_plot"></a>



| **Botón** | **Qué dibuja** |
|:---|:---|
| Resumen (*Overview*) | El alcance más lejano del 1 % de letalidad de cada elemento, entre todas sus fugas que tienen una frecuencia y todos los casos meteorológicos |
| Efecto elegido en la pestaña Efectos (*Effect picked in the Effects tab*) | Los niveles y el 1 % de letalidad del efecto seleccionado en la pestaña Efectos |
| Áreas peligrosas (*Hazardous areas*) | Las zonas de la clasificación de áreas peligrosas |
| Ubicación de edificios (*Building siting*) | Los edificios coloreados según su decisión y la zona 1 de API RP 753 |
| Cobertura de agua contra incendios (*Fire water coverage*) | El alcance de los hidrantes, los monitores y los sistemas de rociado, y el estado de cada elemento |
| Rutas de escape (*Escape routes*) | Las rutas desde cada edificio y cada área de proceso hasta el punto de reunión |

Tabla 2: Los modos del plano de implantación.





<a id="fig:pha_plot"></a>
![El plano de implantación de un efecto: la bola de fuego de la fuga grande de gas de V-100, con los edificios y la cerca del sitio.](images/screens_pha/pha_06_plot_effect.png)

*Figura 4: El plano de implantación de un efecto: la bola de fuego de la fuga grande de gas de V-100, con los edificios y la cerca del sitio.*



#### Áreas peligrosas

La pestaña **Áreas peligrosas** (*Hazardous areas*) clasifica la planta según IEC 60079-10-1 \[6\]. Las fuentes de liberación son las bridas, las conexiones de instrumentos, los vástagos de las válvulas y los sellos de cada elemento, todas ellas de grado secundario (una fuga que solo ocurre en operación anormal). Para cada fuente, DWSIM toma el orificio del anexo B, calcula el caudal de liberación del fluido en las condiciones del elemento y, luego, la liberación característica. La velocidad de ventilación del anexo C da la dilución (alta, media o baja), y la dilución y la disponibilidad de la ventilación dan la zona (anexo D). La curva de la figura D.1 que corresponde a la liberación (chorro, difusiva o gas pesado) da la extensión de la zona. La columna **Notas** (*Notes*) explica las elecciones de la norma, y la pestaña Configuración (*Settings*) contiene el coeficiente de descarga, el factor de seguridad sobre el LFL, la disponibilidad de la ventilación y si la planta obstruye el viento.

**Mostrar las zonas en 3D** (*Show the zones in 3D*) dibuja cada Zona 2 como un volumen amarillo alrededor de su fuente. La clasificación es una primera propuesta para los planos de clasificación de áreas. El equipo aún verifica la ventilación, el grado de cada fuente y las zonas que se superponen, como pide la norma.

#### Ubicación de edificios

La pestaña **Ubicación de edificios** (*Building siting*) verifica cada edificio del sitio 3D frente a cada escenario que tiene una frecuencia, como piden API RP 752 \[7\] (edificios permanentes) y API RP 753 \[8\] (edificios portátiles). Para cada edificio, DWSIM encuentra la peor sobrepresión, el peor calor y la peor dosis tóxica, el riesgo individual de las personas que están dentro por año, la pérdida potencial de vidas (PLL) del edificio y una decisión. La vulnerabilidad a la explosión proviene de las curvas de API RP 752 (2003) y de la CIA, tal como las reproduce AIGA 093/16 \[9\]. Los criterios son los del HSE \[10\]: un riesgo individual por encima de $10^{-3}$ por año es intolerable, y por debajo de $10^{-6}$ por año es ampliamente aceptable. Entre ambos, el riesgo debe reducirse tanto como sea razonablemente factible (ALARP).

Las primeras columnas describen cada edificio, y usted puede editarlas: la construcción (desde API B1, un tráiler de madera, hasta API B5, un edificio resistente a explosiones), si el edificio es portátil, el número de ocupantes, las horas por semana que el edificio está ocupado y las horas por semana que cada persona pasa en él. DWSIM propone valores para cada tipo de edificio. La columna **Motivos** (*Reasons*) explica cada decisión, y la columna **Alejar** (*Move away*) indica cuánto más lejos de la planta tendría que estar el edificio para llegar a $10^{-6}$ por año.



<a id="fig:pha_siting"></a>
![La pestaña Ubicación de edificios (<em>Building siting</em>) del ejemplo.](images/screens_pha/pha_08_siting.png)

*Figura 5: La pestaña Ubicación de edificios (<em>Building siting</em>) del ejemplo.*



**Mostrar los edificios en 3D** (*Show the buildings in 3D*) colorea los edificios del sitio según su decisión: verde cuando el riesgo es aceptable, ámbar para ALARP, naranja cuando el edificio tiene que reforzarse, rojo cuando tiene que trasladarse y gris cuando el edificio no está ocupado. Cada edificio lleva una etiqueta con su decisión y su riesgo individual.

#### Cobertura de agua contra incendios

La pestaña **Cobertura contra incendios** (*Fire coverage*) verifica los hidrantes, los carretes de manguera, los monitores y las boquillas de rociado de las redes de agua contra incendios del diagrama de flujo y los hidrantes del sitio 3D frente a los elementos y los incendios del PHA. Para cada elemento, DWSIM encuentra el peor calor que ponen sobre él los incendios de los otros elementos y sus propios incendios. Cuando el calor supera el umbral de enfriamiento, el elemento necesita agua de enfriamiento sobre su superficie. Cuando supera 32 kW/m$^{2}$, los chorros de manguera no bastan, y el elemento necesita un sistema fijo de rociado de agua. Luego DWSIM cuenta los chorros de los hidrantes y de los monitores que llegan al elemento, a lo largo del recorrido real de la manguera y con el alcance del chorro.

La tabla del medio da el agua contra incendios de cada incendio que tiene una frecuencia: el enfriamiento de cada elemento que el incendio calienta por encima del umbral, más los chorros de manguera. La mayor es la demanda de diseño de la planta, y la tabla la resalta. La última tabla enumera las salidas que DWSIM sugiere: un hidrante para un elemento con muy pocos chorros, un monitor donde los incendios son demasiado calientes para un equipo con manguera, y un sistema de rociado para un elemento que necesita enfriamiento fijo. **Mostrar la cobertura en 3D** (*Show the coverage in 3D*) dibuja el alcance de cada hidrante como un círculo azul en el suelo y colorea los elementos según su estado.



<a id="fig:pha_coverage"></a>
![La pestaña Cobertura contra incendios (<em>Fire coverage</em>) del ejemplo, con el agua contra incendios de cada incendio y las salidas sugeridas.](images/screens_pha/pha_09_coverage.png)

*Figura 6: La pestaña Cobertura contra incendios (<em>Fire coverage</em>) del ejemplo, con el agua contra incendios de cada incendio y las salidas sugeridas.*



El PHA y la red de agua contra incendios de la planta, que es una red de tuberías de DWSIM, comparten sus resultados a través del diagrama de flujo. **Enviar a la red contra incendios** (*Send to the fire network*) escribe en el diagrama de flujo los incendios del PHA, las salidas que abre cada incendio con sus caudales, y las sugerencias. En la ventana **Protección contra incendios** (*Fire Protection*) de la red de tuberías, **Plant from the 3D Model** dibuja las áreas de planta del modelo 3D en el plano de la red, **Add PHA Suggestions** agrega cada salida sugerida con una nueva rama desde el nodo más cercano, e **Import PHA Fires** convierte cada incendio del PHA en un escenario de la red, con las salidas de ese incendio abiertas con los caudales que necesita. Cuando usted vuelve a construir el inventario del PHA después de esto, la cobertura cuenta las salidas de la red y sus caudales resueltos.

#### Rutas de escape

La pestaña **Rutas de escape** (*Escape routes*) lleva a pie a las personas desde cada edificio ocupado y cada área de proceso hasta los puntos de reunión del sitio 3D. La ruta rodea los equipos, los edificios y la cerca, y sale del sitio por las puertas. DWSIM calcula la ruta sin ningún peligro y luego en cada zona de peligro que toca el puesto o su ruta: el calor de un incendio por encima de 4.73 kW/m$^{2}$ (el límite de API Standard 521 \[11\] para una persona que escapa), una bola de fuego, o una nube inflamable o tóxica dibujada con el viento soplando hacia el puesto. Las personas caminan a 1.2 m/s después de 60 s para reaccionar. Cada ruta termina con un estado (tabla [3](#tab:pha_escape)).



<a id="tab:pha_escape"></a>



| **Estado** | **Qué significa** |
|:---|:---|
| Despejado (*Clear*) | La ruta no toca ninguna zona de peligro |
| Desvío (*Detour*) | La ruta rodea la zona, y la columna Desvío indica cuánto más larga es |
| Atraviesa la zona (*Crosses the zone*) | La única ruta atraviesa la zona |
| Sin tiempo para salir (*No time to leave*) | Las personas empiezan dentro de la zona y necesitan para salir de ella más tiempo del que les da el efecto |
| Sin punto de reunión seguro (*No safe muster point*) | La zona cubre todos los puntos de reunión |
| Refugiarse en el edificio (*Shelter in the building*) | Las personas permanecen en el edificio mientras pasa una bola de fuego o una nube, y la ubicación de edificios cuenta su riesgo |

Tabla 3: El estado de una ruta de escape.



**Mostrar las rutas en 3D** (*Show the routes in 3D*) dibuja las rutas sobre el sitio: verde para las rutas sin peligro, naranja para los desvíos y rojo para las rutas que atraviesan una zona o salen demasiado tarde. El botón **Rutas de escape** (*Escape routes*) del plano de implantación dibuja las mismas rutas vistas desde arriba (figura [7](#fig:pha_escape)).



<a id="fig:pha_escape"></a>
![Las rutas de escape del ejemplo en el plano de implantación.](images/screens_pha/pha_06_plot_escape.png)

*Figura 7: Las rutas de escape del ejemplo en el plano de implantación.*



#### La hoja de trabajo y la matriz de riesgo

La pestaña **Hoja de trabajo del PHA** (*PHA worksheet*) tiene una línea por hipótesis de accidente: cada fuga de cada elemento que tiene una frecuencia. DWSIM propone cada columna a partir de los resultados de las otras pestañas (tabla [4](#tab:pha_columns)).



<a id="tab:pha_columns"></a>



| **Columna** | **Lo que DWSIM escribe en ella** |
|:---|:---|
| Peligro (hipótesis de accidente) (*Hazard (accident hypothesis)*) | El orificio, el fluido, desde dónde fuga y el caudal de liberación |
| Causas (*Causes*) | Las causas típicas de un orificio de ese tamaño, y la fuente de su frecuencia genérica en el Purple Book |
| Detección (*Detection*) | Los instrumentos del diagrama de flujo en el elemento que detectarían la fuga, el operador de campo y los detectores de gas donde están instalados |
| Efectos (*Effects*) | Los efectos de la fuga con sus distancias hasta 5 kW/m$^{2}$, hasta el 1 % de letalidad, hasta la mitad del LFL y hasta 0.03 bar |
| Frecuencia, Gravedad, Riesgo (*Frequency, Severity, Risk*) | La categoría de la frecuencia de la fuga, la peor gravedad de sus efectos y el riesgo que la matriz asigna al par |
| Recomendaciones (*Recommendations*) | Las medidas que corresponden a los efectos y a los edificios a los que llegan |
| Frecuencia posterior, Severidad posterior, Riesgo posterior (*Frequency after, Severity after, Risk after*) | La clasificación una vez que las recomendaciones están implementadas |

Tabla 4: Las columnas de la hoja de trabajo del PHA.





<a id="fig:pha_worksheet"></a>
![La hoja de trabajo del PHA del ejemplo.](images/screens_pha/pha_11_worksheet.png)

*Figura 8: La hoja de trabajo del PHA del ejemplo.*



Las propuestas son un borrador. Escriba en una celda para reemplazar la propuesta por el texto del equipo: las celdas que aún contienen una propuesta la muestran en azul. Borre una celda para recuperar la propuesta. El estudio conserva lo que escribe el equipo, y lo conserva cuando usted vuelve a construir el inventario.

La matriz predeterminada del estudio tiene cinco categorías de frecuencia y cuatro categorías de gravedad (tabla [5](#tab:pha_matrix)). El riesgo es *Tolerable*, *Moderado* (*Moderate*) o *No tolerable* (*Not tolerable*). Un riesgo tolerable mantiene las salvaguardas existentes, uno moderado se reduce donde sea factible, y un riesgo que no es tolerable debe reducirse antes de que la planta opere. Los límites de las categorías de frecuencia están en la pestaña Configuración (*Settings*).



<a id="tab:pha_matrix"></a>



| **Frecuencia** | **Por año** | **Gravedad** | **Qué significa** |
|:---|:---|:---|:---|
| A, extremadamente remota | menos de $10^{-4}$ | I, despreciable | No se producen lesiones, y el daño queda dentro de la planta |
| B, remota | $10^{-4}$ a $10^{-3}$ | II, marginal | Lesiones sin letalidad (el efecto llega a las personas por debajo del 1 % de letalidad) |
| C, improbable | $10^{-3}$ a $10^{-2}$ | III, crítica | Letalidad del 1 % o más dentro del sitio |
| D, probable | $10^{-2}$ a $10^{-1}$ | IV, catastrófica | Letalidad del 1 % o más más allá del límite del sitio o en un edificio ocupado |
| E, frecuente | $10^{-1}$ o más |  |  |

Tabla 5: Las categorías de frecuencia y de gravedad de la matriz predeterminada.



DWSIM no puede saber cuánto reduce cada recomendación la frecuencia o la gravedad, por lo que las columnas *posteriores* (*after*) comienzan con las mismas categorías que las columnas anteriores. El equipo las ajusta una vez que acepta las recomendaciones. La pestaña **Matriz de riesgo** (*Risk matrix*) cuenta las hipótesis en cada celda, antes y después de las recomendaciones, y la leyenda de abajo da las categorías.

#### Configuración y exportación

La pestaña **Configuración** (*Settings*) contiene todas las suposiciones del estudio: las temperaturas que hacen que una superficie sea caliente o fría, el criterio tóxico, las áreas, los diámetros de los orificios, los coeficientes de descarga, los casos meteorológicos, la temperatura y la humedad ambiente, la altura de la liberación, los niveles de calor y de sobrepresión, la intensidad de la explosión, la profundidad de un charco sin dique, la liberación más larga y la exposición más larga, las renovaciones de aire de un edificio, el límite del sitio, la dirección del viento de los dibujos 3D y los límites de las categorías de frecuencia. Más abajo están las configuraciones de las áreas peligrosas, de la ubicación de edificios, del agua contra incendios y de las rutas de escape. Pulse **Aplicar y construir de nuevo** (*Apply and build again*) para ejecutar el estudio con los nuevos valores.

**Exportar a Excel...** (*Export to Excel...*) escribe todo el estudio en un libro, con una hoja para cada parte: el inventario, las áreas, los compuestos por elemento, los datos de los compuestos, las liberaciones, los efectos y sus zonas, los edificios, la hoja de trabajo del PHA, la matriz de riesgo, las áreas peligrosas, la ubicación de edificios y sus contribuciones, la cobertura contra incendios, la demanda de agua contra incendios, las rutas de escape y las salidas sugeridas. Cuando el estudio tiene elementos del asistente de IA, el libro los enumera en una hoja **Ítems asistidos por IA** (*AI-assisted items*).

#### Sugerencias y revisiones {#sec:pha_hints}

La ventana del PHA tiene el mismo panel **Sugerencias** (*Hints*) que la ventana del HAZOP (sección [Sugerencias y revisiones](254-estudio-hazop.md#sec:hazop_hints)). Cuando una línea de la hoja de trabajo o un edificio de la ubicación tiene sugerencias abiertas, aparece una bombilla en el encabezado de su fila: amarilla para información, naranja cuando una de las sugerencias es una advertencia. El panel muestra las sugerencias de la línea seleccionada en la pestaña Hoja de trabajo del PHA (*PHA worksheet*) y del edificio seleccionado en la pestaña Ubicación de edificios (*Building siting*), y en las demás pestañas muestra las sugerencias de todo el estudio. El botón **Sugerencias** de la parte superior cuenta las sugerencias abiertas.

Las verificaciones de DWSIM encuentran un edificio ocupado que la ubicación pide reforzar o trasladar mientras las recomendaciones de la hoja de trabajo no lo nombran, cada punto de reunión que está dentro de la zona de peligro de un escenario, el incendio mayor cuando necesita más agua de la que dan las salidas contra incendios, categorías posteriores a las recomendaciones que son peores que antes o más bajas sin una nota, una línea de la mayor gravedad sin una recomendación que aísle el inventario, categorías del equipo que están a dos o más pasos de las de DWSIM, y recomendaciones del HAZOP para un nodo que sus líneas del PHA no mencionan. **Descartar** (*Set aside*) elimina un hallazgo que el equipo ya ha ponderado, y **Mostrar la fila** (*Show the row*) va a la línea o al edificio de la sugerencia.

Los botones bajo el panel envían una solicitud al asistente de IA de DWSIM sobre lo que está seleccionado: **Revisar esta hipótesis** (*Review this hypothesis*) (o **Revisar este edificio** (*Review this building*), **Revisar el estudio** (*Review the study*)), **¿Qué falta?** (*What’s missing?*) y **Cuestionar las categorías** (*Challenge the categories*). El asistente escribe sus puntos en el panel como sugerencias, cada una con su evidencia. Una sugerencia del asistente sobre una línea puede llevar un cambio para ella: texto que DWSIM agrega a las causas, a la detección, a las recomendaciones o a las notas, y las categorías que asigna. DWSIM escribe el cambio en la línea solo cuando el equipo pulsa **Aceptar el cambio** (*Accept the change*).



<a id="fig:pha_hints"></a>
![La sugerencia de la hipótesis 3 del ejemplo: una línea de gravedad IV sin una recomendación que aísle el inventario.](images/screens_pha/pha_14_hints.png)

*Figura 9: La sugerencia de la hipótesis 3 del ejemplo: una línea de gravedad IV sin una recomendación que aísle el inventario.*



#### Ejemplo: la planta de separación en dos etapas

El ejemplo es la planta de separación en dos etapas del estudio HAZOP (sección [§](254-estudio-hazop.md#sec:hazop)): la alimentación a 30 bar va a V-100, y su líquido pasa por LV-100 hacia V-200 a 8 bar. Su sitio, construido en la ventana 3D, tiene una sala de control 36 m al este de V-100, una oficina de planta en un tráiler 45 m al norte, un almacén 32 m al oeste, un edificio de administración a 130 m hacia el sureste, dos hidrantes, un punto de reunión 90 m al oeste y una cerca de 120 m por 120 m con una puerta en su lado oeste.

El inventario tiene 12 elementos en 2 áreas, que contienen 1945 kg, todo inflamable (figura [1](#fig:pha_inventory)). V-100 contiene 1067 kg de líquido y 117 kg de vapor a 29 bar g y 31.5 °C, y sus peligros son *Inflamable* (*Flammable*), *Sobre el punto de inflamación* (*Above flash point*), *Vaporización súbita* (*Flashing liquid*) y *Presión* (*Pressure*). La fuga pequeña del espacio de gas de V-100 libera 0.18 kg/s con una frecuencia de $7.4\times10^{-5}$ por año, y la ruptura libera 707 kg/s en 0.2 s con una frecuencia de $3.5\times10^{-6}$ por año. La tabla [6](#tab:pha_example_effects) da algunos de los efectos.



<a id="tab:pha_example_effects"></a>



| **Efecto** | **Hasta dónde llega** | **Gravedad** |
|:---|:---|:---|
| Incendio de chorro, fuga pequeña del espacio de gas de V-100, D 5 m/s | 5 kW/m$^{2}$ a 2.6 m (llama de 6.5 m) | II Marginal |
| Incendio de charco, fuga pequeña del espacio de líquido de V-100, D 5 m/s | 12.5 kW/m$^{2}$ a 9.7 m, 1 % de letalidad a 10.5 m | III Crítica |
| Bola de fuego, fuga grande del espacio de gas de V-100 | 12.5 kW/m$^{2}$ a 47.1 m, 5 kW/m$^{2}$ a 81 m | III Crítica |
| Llamarada, fuga pequeña del espacio de gas de V-200, F 1.5 m/s | LFL (3.31 %) a 11.7 m, mitad del LFL a 16.5 m | III Crítica |
| Explosión, fuga pequeña del espacio de gas de V-100, D 5 m/s | 0.1 bar a 8.7 m, 0.03 bar a 23.8 m | II Marginal |

Tabla 6: Algunos efectos del ejemplo.



La clasificación de áreas peligrosas encuentra 35 fuentes de liberación: 22 de ellas forman una Zona 2 que llega hasta 3.6 m, y 13 son de extensión despreciable. En la ubicación de edificios (figura [5](#fig:pha_siting)), la sala de control tiene un riesgo individual de $1.6\times10^{-5}$ por año y la decisión *Reducir (ALARP)* (*Reduce (ALARP)*); las explosiones dan el 99 % de su riesgo. La oficina de planta es un tráiler ligero de madera dentro de la zona 1 de API RP 753, y su decisión es *Reubicar* (*Relocate*). El almacén no está ocupado, y el edificio de administración tiene $2.0\times10^{-6}$ por año y *Reducir (ALARP)*. La pérdida potencial de vidas de todos los edificios es $4.7\times10^{-4}$ por año.

Ambos hidrantes llegan a V-100 y a V-200, pero el incendio de charco de V-100 pone 139.1 kW/m$^{2}$ sobre V-100 y el incendio de chorro de V-200 pone 149.5 kW/m$^{2}$ sobre V-200, de modo que ambos recipientes necesitan enfriamiento fijo, y DWSIM sugiere un sistema de rociado en cada uno. El incendio de diseño es la bola de fuego de la ruptura del espacio de gas de V-100, que requiere 223 L/min de enfriamiento y 1900 L/min de chorros de manguera, o 255 m$^{3}$ de agua para los 120 minutos del incendio (figura [6](#fig:pha_coverage)). Las rutas de escape tienen 5 puestos, 1 punto de reunión y 24 zonas de peligro. La llamarada de una ruptura de la línea 8 cubre el único punto de reunión con las condiciones meteorológicas F, por lo que la recomendación es un segundo punto de reunión al otro lado de la planta.

La hoja de trabajo tiene 28 hipótesis de accidente (figura [8](#fig:pha_worksheet)): 7 son tolerables y 21 son moderadas, y la matriz no tiene ningún riesgo que no sea tolerable. Para la ruptura del espacio de gas de V-100, de frecuencia A y gravedad IV, DWSIM recomienda detectores de gas inflamable con alarma, una válvula de bloqueo operada a distancia para aislar el inventario de V-100, protección pasiva contra incendios y el enfriamiento de los equipos cercanos, una revisión de la ubicación de la sala de control y un análisis cuantitativo del riesgo para el público más allá del límite del sitio. Las verificaciones del panel de sugerencias encuentran que la oficina de planta tiene que trasladarse, que la llamarada de la línea 8 cubre el único punto de reunión y que cuatro líneas de gravedad IV no tienen una válvula de bloqueo operada a distancia entre sus recomendaciones.

#### Limitaciones

- Las frecuencias son las genéricas del Purple Book. Los orificios mediano y grande de un recipiente no tienen una frecuencia allí, por lo que no se convierten en líneas de la hoja de trabajo.

- Los modelos de efectos son modelos de evaluación preliminar sobre terreno plano. Las nubes siguen una pluma gaussiana, y las explosiones siguen el método multienergía de TNO con una sola intensidad de explosión para toda la planta.

- Las posiciones provienen del modelo 3D de la planta y del sitio de la ventana 3D. Si DWSIM estima un volumen o una longitud a partir de la disposición, el valor lleva un asterisco.

- La clasificación de áreas peligrosas es una primera propuesta, y el equipo la verifica frente a la norma antes de que pase a los planos.

- DWSIM no sabe cuánto reduce una recomendación la frecuencia o la gravedad, por lo que el equipo ajusta las categorías posteriores a las recomendaciones.

- El PHA se exporta a un libro de Excel; no tiene un informe en Word o en PDF.

#### Referencias

Center for Chemical Process Safety, Guidelines for Hazard Evaluation Procedures, 3rd ed., Wiley/AIChE, New York, 2008.

Committee for the Prevention of Disasters, Methods for the Determination of Possible Damage (Green Book), CPR 16E, The Hague, 1992.

API Recommended Practice 581, Risk-Based Inspection Methodology, 3rd ed., American Petroleum Institute, Washington, 2016.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, The Hague, 1999.

Committee for the Prevention of Disasters, Methods for the Calculation of Physical Effects (Yellow Book), CPR 14E, 3rd ed., The Hague, 1997.

IEC 60079-10-1:2020, Explosive atmospheres, Part 10-1: Classification of areas, Explosive gas atmospheres, International Electrotechnical Commission, Geneva, 2020.

API Recommended Practice 752, Management of Hazards Associated with Location of Process Plant Permanent Buildings, American Petroleum Institute, Washington.

API Recommended Practice 753, Management of Hazards Associated with Location of Process Plant Portable Buildings, American Petroleum Institute, Washington.

AIGA 093/16, Guideline for the Location of Occupied Buildings in Industrial Gas Plants, Asia Industrial Gases Association, Singapore, 2016.

Health and Safety Executive, Reducing Risks, Protecting People (R2P2), HSE Books, Sudbury, 2001.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

