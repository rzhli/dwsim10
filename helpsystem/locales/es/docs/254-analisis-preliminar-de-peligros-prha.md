# Análisis preliminar de peligros (PrHA)

#### Descripción general {#descripción-general-45}

Un análisis preliminar de peligros (PrHA, llamado APR en Brasil) pregunta qué se almacena en la planta, cómo puede escapar y qué les ocurre a las personas, a los edificios y a los equipos de su alrededor cuando escapa. Cada línea de su hoja de trabajo es una hipótesis de accidente: una fuga de un tamaño dado desde un elemento dado, con sus causas, cómo la detectan los operadores, sus efectos, su frecuencia, su gravedad y el riesgo que da el par. Las guías del CCPS \[1\] describen el método.

Un equipo de PrHA suele completar los efectos y las frecuencias a partir de la experiencia. El PrHA de DWSIM los calcula a partir del diagrama de flujo. Toma de la simulación la retención y las condiciones de cada recipiente y de cada línea, abre en ellos los orificios estándar, ejecuta los modelos de liberación y de efectos, y escribe la hoja de trabajo a partir de los resultados. Cuando el diagrama de flujo tiene un modelo 3D de la planta, DWSIM sabe dónde está cada elemento, de modo que también indica a qué edificios llega un efecto, qué áreas son peligrosas, si el agua contra incendios llega a cada elemento y si las personas pueden salir a pie. La ventana 3D muestra cada uno de estos resultados sobre la planta. Todo lo que DWSIM propone es un borrador: el equipo lee la hoja de trabajo, cambia aquello con lo que no está de acuerdo y prioriza las recomendaciones.

El PrHA forma parte de DWSIM Patreon, nivel 2 (Premium), en la interfaz clásica y en la interfaz multiplataforma. Cuando la suscripción está activa, el menú **Seguridad de procesos** (*Process Safety*) tiene la entrada **Análisis preliminar de peligros (PrHA)** (*Preliminary Hazard Analysis (PrHA)*). Un diagrama de flujo contiene un PrHA, que se guarda dentro del archivo de simulación. DWSIM guarda el PrHA en el diagrama de flujo cada vez que el equipo lo cambia, y **Guardar** (*Save*) en la parte superior hace lo mismo a pedido; el archivo de simulación todavía tiene que guardarse para conservarlo. La ventana y los textos que DWSIM escribe en el estudio (los peligros, las causas, los efectos y las recomendaciones) siguen el idioma de la interfaz.

#### La ventana

Los botones de la parte superior son **Construir el inventario** (*Build the inventory*), **Guardar** (*Save*) y **Exportar a Excel...** (*Export to Excel...*), y el botón **Sugerencias** (*Hints*), junto a ellos, muestra y oculta el panel de sugerencias a la derecha de las pestañas (sección [Sugerencias y revisiones](#sec:pha_hints)). La línea gris al pie de la ventana indica en qué punto está el estudio: los equipos, las hipótesis de accidente y cuántas de ellas caen en cada categoría de riesgo después de las recomendaciones. Las pestañas están en seis grupos, en el orden del trabajo (tabla [1](#tab:pha_tabs)). Cuando esta sección nombra una pestaña, la pestaña está dentro de su grupo.



<a id="tab:pha_tabs"></a>



| **Grupo** | **Pestañas** | **Qué contienen** |
|:---|:---|:---|
| Planta | Inventario, Áreas, Datos de los compuestos | Qué contiene la planta y dónde |
| Liberaciones y efectos | Liberaciones, Efectos, Edificios | Qué puede fugarse, hasta dónde llegan sus efectos y a qué edificios llegan |
| Distribución | Plano de implantación, Áreas peligrosas, Ubicación de edificios, Cobertura contra incendios, Rutas de escape, Mapa de riesgos | Los estudios que dependen de la posición de los equipos y de los edificios, y el mapa de riesgos de la planta |
| Riesgo | Hoja de trabajo del PrHA, Matriz de riesgo, Contornos de riesgo | Las hipótesis de accidente con su frecuencia, severidad y riesgo, y el riesgo individual y social de la planta |
| Salud ocupacional | Puntos de trabajo y grupos, Ruido, Agentes químicos, Calor, Válvulas manuales, Trabajo en altura, Inventario de riesgos | La exposición diaria de las personas que trabajan en la planta |
| Configuración |  | Los supuestos del estudio |

Tabla 1: Los grupos de pestañas de la ventana del PrHA.



Cuando una tabla de la ventana es más ancha que el espacio que tiene, la tabla se desplaza hacia los lados y mantiene completos los encabezados de sus columnas. En una pantalla de menos de 1400 píxeles de ancho, la ventana se abre con el panel de sugerencias oculto, para que las tablas tengan todo el ancho.

#### El inventario, las áreas y los datos de los compuestos

La ventana se abre en la pestaña **Inventario** (*Inventory*). Cuando el estudio es nuevo, pulse **Construir el inventario** (*Build the inventory*): DWSIM lee el diagrama de flujo, lo divide en elementos y ejecuta todos los modelos del estudio. La línea de estado de la parte inferior muestra cuándo se construyó el inventario. Pulse el botón de nuevo cada vez que cambien el diagrama de flujo o el sitio 3D, para que el PrHA siga las nuevas condiciones.

La tabla tiene una fila por elemento. Un recipiente es un elemento, y también lo es cada línea del modelo 3D de la planta que sale de él. Para cada elemento, DWSIM da su volumen, el líquido y el vapor que contiene, qué parte de ellos es inflamable o tóxica, su presión y su temperatura, la energía que almacena la presión y los peligros que encuentra. Si DWSIM tiene que estimar un volumen (por ejemplo, el de una línea cuya longitud proviene de la disposición 3D), marca el volumen con un asterisco. Cuando usted selecciona una fila, el panel de abajo explica cada peligro con los números del elemento, y la tabla de la derecha enumera los compuestos del elemento y su clase.



<a id="fig:pha_inventory"></a>
![La pestaña Inventario (<em>Inventory</em>) del ejemplo: 12 elementos en 2 áreas contienen 1945 kg, todo inflamable.](images/screens_pha/pha_00_inventory.png)

*Figura 1: La pestaña Inventario (<em>Inventory</em>) del ejemplo: 12 elementos en 2 áreas contienen 1945 kg, todo inflamable.*



La pestaña **Áreas** (*Areas*) agrupa los elementos. Las áreas son los nodos de un estudio HAZOP (sección [§](255-estudio-hazop.md#sec:hazop)): si el diagrama de flujo tiene un estudio HAZOP, el PrHA toma los nodos del primero, y si no lo tiene, toma los nodos que DWSIM propone. La lista **Áreas** de la pestaña Configuración (*Settings*) elige otro estudio o los nodos propuestos. La hoja de trabajo, el plano de implantación y las rutas de escape usan las áreas.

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

El PrHA ubica los efectos en la planta con el modelo 3D de la planta, que DWSIM construye a partir del diagrama de flujo. Los edificios, los hidrantes, los puntos de reunión y la cerca provienen del sitio de la ventana 3D, donde la barra de construcción los coloca. El PrHA toma los efectos en cada edificio y su ubicación, cuenta los chorros de manguera de cada Hidrante (*Fire Hydrant*), toma cada Punto de reunión (*Assembly Point*) como punto de reunión de las rutas de escape, y toma la cerca como el límite del sitio y sus puertas como las salidas. Una vez que el sitio cambia, pulse **Construir el inventario** (*Build the inventory*) de nuevo para que el estudio lo lea.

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

La pestaña **Cobertura contra incendios** (*Fire coverage*) verifica los hidrantes, los carretes de manguera, los monitores y las boquillas de rociado de las redes de agua contra incendios del diagrama de flujo y los hidrantes del sitio 3D frente a los elementos y los incendios del PrHA. Para cada elemento, DWSIM encuentra el peor calor que ponen sobre él los incendios de los otros elementos y sus propios incendios. Cuando el calor supera el umbral de enfriamiento, el elemento necesita agua de enfriamiento sobre su superficie. Cuando supera 32 kW/m$^{2}$, los chorros de manguera no bastan, y el elemento necesita un sistema fijo de rociado de agua. Luego DWSIM cuenta los chorros de los hidrantes y de los monitores que llegan al elemento, a lo largo del recorrido real de la manguera y con el alcance del chorro.

La tabla del medio da el agua contra incendios de cada incendio que tiene una frecuencia: el enfriamiento de cada elemento que el incendio calienta por encima del umbral, más los chorros de manguera. La mayor es la demanda de diseño de la planta, y la tabla la resalta. La última tabla enumera las salidas que DWSIM sugiere: un hidrante para un elemento con muy pocos chorros, un monitor donde los incendios son demasiado calientes para un equipo con manguera, y un sistema de rociado para un elemento que necesita enfriamiento fijo. **Mostrar la cobertura en 3D** (*Show the coverage in 3D*) dibuja el alcance de cada hidrante como un círculo azul en el suelo y colorea los elementos según su estado.



<a id="fig:pha_coverage"></a>
![La pestaña Cobertura contra incendios (<em>Fire coverage</em>) del ejemplo, con el agua contra incendios de cada incendio y las salidas sugeridas.](images/screens_pha/pha_09_coverage.png)

*Figura 6: La pestaña Cobertura contra incendios (<em>Fire coverage</em>) del ejemplo, con el agua contra incendios de cada incendio y las salidas sugeridas.*



El PrHA y la red de agua contra incendios de la planta, que es una red de tuberías de DWSIM, comparten sus resultados a través del diagrama de flujo. **Enviar a la red contra incendios** (*Send to the fire network*) escribe en el diagrama de flujo los incendios del PrHA, las salidas que abre cada incendio con sus caudales, y las sugerencias. En la ventana **Protección contra incendios** (*Fire Protection*) de la red de tuberías, **Plant from the 3D Model** dibuja las áreas de planta del modelo 3D en el plano de la red, **Add PrHA Suggestions** agrega cada salida sugerida con una nueva rama desde el nodo más cercano, e **Import PrHA Fires** convierte cada incendio del PrHA en un escenario de la red, con las salidas de ese incendio abiertas con los caudales que necesita. Cuando usted vuelve a construir el inventario del PrHA después de esto, la cobertura cuenta las salidas de la red y sus caudales resueltos.

#### Mapeo de fuego y gas

La pestaña **Fuego y gas** (*Fire and gas*) mapea los detectores de gas y de llama de la planta frente a sus liberaciones, según ISA TR84.00.07 \[35\]. **Iniciar el mapeo** (*Start the mapping*) asigna una zona graduada a cada área del inventario que contiene un fluido inflamable o tóxico: el contorno alrededor de sus equipos, 3 m más allá, a la altura de las liberaciones. Una zona se gradúa como A cuando uno de sus resultados es catastrófico, como B cuando uno es crítico, y como C en los demás casos, y una zona de grado A o B necesita dos detectores para actuar (2ooN). También puede asignar a una zona el grado A\*, para las áreas cuyo riesgo exige más que el grado A; en ese caso, el informe técnico también exige un análisis cuantitativo de riesgos. El confinamiento de una zona (alto, moderado o bajo) define el tamaño de su nube de gas de diseño, y sigue el grado a menos que usted lo defina: A y A\* se consideran de confinamiento alto, B de confinamiento moderado y C abierto. Cuando usted cambia el grado, la votación, la altura, el confinamiento o la nube tóxica de una zona, la zona se queda como usted la definió, y **Volver a las zonas de DWSIM** (*Go back to DWSIM’s zones*) las propone de nuevo a partir de las liberaciones.

Los detectores son detectores puntuales de gas para un gas inflamable o tóxico, detectores de gas de camino abierto y detectores de llama. Un detector puntual tiene una alarma baja y una alta, en % LFL o en ppm de su compuesto; uno de camino abierto las tiene en LFL$\cdot$m; y un detector de llama tiene su orientación, su cono de visión y el alcance al que ve el incendio de referencia. Usted los agrega uno por uno, o **Proponer detectores** (*Propose detectors*) dispone lugares candidatos en cada zona (una cuadrícula a la altura de las liberaciones y en el lado hacia el que va el gas, anillos alrededor de cada equipo y detectores de llama en las esquinas y los lados de la zona) y agrega, de uno en uno, el detector que más aumenta la cobertura donde la zona se queda corta. La propuesta mantiene los detectores puntuales de gas a por lo menos 1.5 m de los equipos, porque un detector situado en una fuente de fuga tiende a no ver la nube que se aleja de ella. Las propuestas esperan en violeta en la pestaña **Detectores** (*Detectors*) hasta que usted las acepte o las descarte.

DWSIM da dos coberturas para cada zona y peligro, con la votación de la zona:

- **Cobertura geográfica:** la fracción del plano de la zona en la que se vería una nube de gas del diámetro de diseño de la zona o un incendio del tamaño de diseño del grado de la zona. La nube de gas de diseño tiene 5 m de ancho con confinamiento alto, 7.5 m con confinamiento moderado y 10 m con confinamiento bajo. La nube tóxica de diseño es tan ancha como la distancia desde la liberación tóxica más pequeña de la zona hasta el límite tóxico, en el caso meteorológico más frecuente, a menos que usted escriba su tamaño. Un detector puntual ve una nube cuando la esfera de la nube lo alcanza. Uno de camino abierto ve una nube cuando la cuerda de la nube a lo largo de su haz alcanza su alarma en LFL$\cdot$m con la nube en su LFL. Un detector de llama ve un incendio cuando el incendio está dentro de su cono y de su alcance, con la línea de visión libre de los equipos del modelo 3D de la planta. Los incendios de diseño son potencias radiantes: 50 kW para los grados A\* y A, 100 kW para B y 250 kW para C. El alcance de un detector de llama es su alcance nominal para el incendio de prueba de FM 3260, una bandeja de n-heptano de 1 ft por 1 ft que irradia unos 45 kW, y crece con la raíz cuadrada de la potencia radiante del incendio. En los grados A\* y A, un detector también debe ver un incendio más pequeño, de 10 kW, que activa la alarma; la columna **Incendio de alarma** (*Fire alarm*) da esa cobertura.

- **Cobertura de escenarios:** la fracción de la frecuencia de las liberaciones de la zona que los detectores ven. DWSIM toma cada liberación del inventario con cada caso meteorológico y cada dirección de la rosa de los vientos. Un detector de gas ve la liberación cuando la concentración de su nube en el detector alcanza la alarma baja, y uno de camino abierto la ve cuando la integral a lo largo de su haz alcanza esa alarma. Un detector de llama ve un incendio de chorro o de charco cuando cualquier punto a lo largo de su llama está a la vista, dentro del alcance que corresponde a la potencia radiante del incendio.

- **Eficacia del FGS:** la cobertura (la cobertura de escenarios cuando la zona tiene liberaciones, y si no, la geográfica) multiplicada por la disponibilidad de seguridad de las funciones FGS de la zona y por la eficacia de sus acciones, que usted define para cada zona (99 % y 90 % por defecto). La columna también da la reducción de riesgo que esta eficacia permite, 1 / (1 $-$ eficacia). Si la cobertura está por debajo del 90 %, la reducción de riesgo se queda por debajo de 10, sea cual sea la disponibilidad, y el resumen nombra esas zonas.



<a id="fig:pha_firegas"></a>
![La pestaña Fuego y gas del ejemplo después de aceptar las propuestas: la cobertura geográfica y la de escenarios de cada zona.](images/screens_pha/pha_firegas_tab.png)

*Figura 7: La pestaña Fuego y gas del ejemplo después de aceptar las propuestas: la cobertura geográfica y la de escenarios de cada zona.*



La pestaña **Liberaciones no vistas** lista las liberaciones más frecuentes que los detectores no ven, con el clima y el viento. **Mostrar en 3D** dibuja las zonas, un mapa del plano según el número de detectores que ven allí una nube de gas, y cada detector con lo que ve: la esfera de la nube de referencia, el haz de uno de camino abierto o el cono de un detector de llama. En el modo de edición (F3), usted arrastra un detector en la ventana 3D, y el PrHA lo mueve y vuelve a calcular la cobertura. La leyenda del mapeo también tiene un botón para cada tipo de detector: haga clic en uno y luego haga clic en el suelo donde está el detector. Las metas, los incendios de diseño, las nubes de diseño y los ajustes del mapeo están en la pestaña **Metas y ajustes**. Sus valores por defecto provienen de los ejemplos de ISA TR84.00.07: las metas del anexo A.8, los incendios de diseño de la tabla 5 y las nubes de gas de la tabla 6. El informe técnico deja los valores finales al propietario de la planta, así que defina los de su empresa. La ventana Informe tiene una sección **Mapeo de fuego y gas**.



<a id="fig:pha_3d_firegas"></a>
![El mapeo de fuego y gas en la ventana 3D: las zonas coloreadas por la cobertura de gas, los detectores de gas con sus esferas y los detectores de llama con sus conos.](images/screens_pha/pha_3d_firegas.jpg)

*Figura 8: El mapeo de fuego y gas en la ventana 3D: las zonas coloreadas por la cobertura de gas, los detectores de gas con sus esferas y los detectores de llama con sus conos.*



Cuando la pluma de una fuga pequeña es estrecha, unos pocos detectores pueden cumplir la meta geográfica y aun así ver una proporción pequeña de esas fugas, porque la nube gaussiana tiene menos de 1 m de ancho a pocos metros de la liberación. La propuesta se detiene cuando un detector más agrega menos de 2 % a la cobertura de la zona, y el mensaje lista las zonas que se quedan por debajo de sus metas.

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



**Mostrar las rutas en 3D** (*Show the routes in 3D*) dibuja las rutas sobre el sitio: verde para las rutas sin peligro, naranja para los desvíos y rojo para las rutas que atraviesan una zona o salen demasiado tarde. El botón **Rutas de escape** (*Escape routes*) del plano de implantación dibuja las mismas rutas vistas desde arriba (figura [9](#fig:pha_escape)).



<a id="fig:pha_escape"></a>
![Las rutas de escape del ejemplo en el plano de implantación.](images/screens_pha/pha_06_plot_escape.png)

*Figura 9: Las rutas de escape del ejemplo en el plano de implantación.*



#### La hoja de trabajo y la matriz de riesgo

La pestaña **Hoja de trabajo del PrHA** (*PrHA worksheet*) tiene una línea por hipótesis de accidente: cada fuga de cada elemento que tiene una frecuencia. DWSIM propone cada columna a partir de los resultados de las otras pestañas (tabla [4](#tab:pha_columns)).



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

Tabla 4: Las columnas de la hoja de trabajo del PrHA.





<a id="fig:pha_worksheet"></a>
![La hoja de trabajo del PrHA del ejemplo.](images/screens_pha/pha_11_worksheet.png)

*Figura 10: La hoja de trabajo del PrHA del ejemplo.*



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

#### Contornos de riesgo y curva F-N {#sec:pha_risk}

La hoja de trabajo clasifica cada hipótesis de accidente por separado. La pestaña **Contornos de riesgo** (*Risk contours*) del grupo **Riesgo** (*Risk*) suma todos los escenarios, como lo hace un análisis cuantitativo de riesgos \[4, 12\]. Para cada lugar alrededor de la planta, suma la probabilidad de muerte de una persona que permanece allí todo el tiempo sobre todas las fugas, todos los desenlaces y todos los casos meteorológicos, lo que da el riesgo individual por año. Un dardo de fuego, un incendio de charco, una bola de fuego y una explosión actúan alrededor del equipo. Una llamarada y una nube tóxica se desplazan a favor del viento, así que su riesgo en un lugar depende de la frecuencia con que el viento sopla hacia él, que da la rosa de los vientos de la configuración. DWSIM suma el riesgo en una malla y dibuja los contornos en cada década de $10^{-3}$ a $10^{-9}$ por año.

La tabla de la izquierda de la pestaña da el riesgo en la cerca y en cada edificio: el riesgo del lugar de una persona al aire libre, el riesgo de la persona de los ocupantes de un edificio tal como lo cuenta la ubicación de edificios, el criterio y la clase (no tolerable, reducir (ALARP) o despreciable). La tabla de debajo lista las personas alrededor de la planta: los edificios ocupados del sitio, en el interior, cada área de proceso, al aire libre, y los lugares que agrega el equipo, como un pueblo, una carretera o un estacionamiento, con su posición, su radio, sus personas, su presencia y si están en el interior. El gráfico de la derecha es la curva F-N, la frecuencia por año de un accidente que mata a $N$ personas o más, frente a las líneas del riesgo social no tolerable y despreciable, y la tabla de debajo lista los eventos que forman la curva. DWSIM sigue cada efecto hasta una probabilidad de muerte de uno en un millón, así que un riesgo por debajo de la suma de las frecuencias por $10^{-6}$ no se puede distinguir de cero, y los contornos por debajo de esa resolución quedan fuera.



<a id="fig:pha_risk"></a>
![La pestaña Contornos de riesgo del ejemplo: el riesgo en la cerca y en los edificios, las personas alrededor de la planta y la curva F-N.](images/screens_pha/pha_15_risk.png)

*Figura 11: La pestaña Contornos de riesgo del ejemplo: el riesgo en la cerca y en los edificios, las personas alrededor de la planta y la curva F-N.*



**Mostrar en el plano de implantación** (*Show on the plot plan*) dibuja las bandas de cada década con las líneas de contorno, la cerca y los lugares, y **Mostrar los contornos en 3D** (*Show the contours in 3D*) dibuja las mismas bandas sobre el suelo de la ventana 3D (figura [12](#fig:pha_3d_risk)). La configuración del riesgo es la rosa de los vientos (la fracción del tiempo en que el viento sopla desde cada una de 8 direcciones), el norte del sitio 3D, la celda de la malla, el riesgo individual al público ($10^{-5}$ no tolerable y $10^{-6}$ despreciable por año por defecto) y las líneas F-N ($F = 10^{-3}/N^{2}$ y $F = 10^{-5}/N^{2}$ por defecto). Los valores predeterminados de los criterios son los de CETESB P4.261 \[12\] tal como los citan fuentes secundarias, así que verifíquelos con la edición que se aplica a la planta.



<a id="fig:pha_3d_risk"></a>
![Los contornos de riesgo individual del ejemplo en la ventana 3D.](images/screens_pha/pha_3d_risk.jpg)

*Figura 12: Los contornos de riesgo individual del ejemplo en la ventana 3D.*



#### Integridad e inspección {#sec:pha_integrity}

La pestaña **Integridad** es una inspección basada en riesgo de la planta al estilo de API RP 580 y API RP 581. Agrupa las líneas y los equipos en circuitos de corrosión, coloca puntos de medición de espesor en ellos y calcula, a partir de las lecturas, la velocidad de corrosión, la vida remanente, el riesgo en una matriz de 5x5 y la fecha de la próxima inspección de cada punto. **Iniciar el estudio** propone los circuitos y un punto de medición de espesor en cada línea del modelo 3D de la planta y en cada carcasa de un recipiente, tanque, columna o intercambiador.

- **Circuitos de corrosión:** DWSIM examina en cada corriente si hay agua libre, CO2, H2S, oxígeno y cloruros, y su banda de temperatura (por debajo de 60 °C, de 60 a 260 °C, por encima de 260 °C). Una operación unitaria toma el ambiente de su primera entrada, y dos vecinos comparten un circuito cuando sus ambientes son iguales. Un circuito recibe acero al carbono (acero al carbono para baja temperatura por debajo de -29 °C, o 304L por debajo de -46 °C) y un sobreespesor de corrosión de 3 mm, o de 1.5 mm cuando está seco; el equipo de trabajo puede cambiar ambos. **Volver a proponer circuitos** propone los circuitos a partir de las corrientes tal como están ahora, para que usted los acepte o los descarte.

- **Mecanismos de daño:** corrosión húmeda por CO2, H2S y oxígeno y agrietamiento por tensión en presencia de sulfuros (NACE MR0175 / ISO 15156) en los aceros al carbono y de baja aleación, agrietamiento por corrosión bajo tensión por cloruros de los aceros inoxidables austeníticos por encima de 60 °C, sulfidación a alta temperatura por encima de 260 °C con H2S, fractura frágil por debajo del límite del material, una tensión admisible reducida por encima de su límite de temperatura, y erosión por encima de la velocidad erosional de API RP 14E. La velocidad prevista del acero al carbono y de baja aleación proviene de los modelos de CO2, H2S y oxígeno de la extensión de corrosión e incrustaciones en la peor corriente del circuito, y el equipo de trabajo puede escribir su propia velocidad para el circuito.

- **Puntos de medición de espesor:** el espesor nominal de una línea es su pared en el modelo 3D, y el de una carcasa es la chapa por encima del espesor requerido más el sobreespesor de corrosión. El espesor requerido sigue el diseño a presión de ASME B31.3 para las tuberías y de ASME VIII UG-27 para las carcasas, a 1.1 veces la presión de operación, con un mínimo estructural de 1.8 mm para las tuberías y de 2.5 mm para las carcasas. Las lecturas llevan su fecha, quién las tomó y el método, y **Importar lecturas...** las lee de un archivo de texto con una lectura por línea (punto; fecha; espesor en mm; tomada por; método).

- **Velocidades y vida remanente:** la velocidad a largo plazo va desde la primera lectura (o desde el espesor nominal y la fecha de puesta en servicio) hasta la última, y la velocidad a corto plazo va desde la penúltima lectura (API 570). Un punto toma la mayor de estas velocidades y la de su circuito. Su espesor en la fecha del estudio es la última lectura menos la velocidad multiplicada por los años transcurridos desde entonces, y su vida remanente es el espesor por encima del requerido dividido por la velocidad.

- **Riesgo:** la categoría de probabilidad proviene de la vida remanente (categoría 1 desde 20 años, 2 desde 10, 3 desde 5, 4 desde 2, y 5 por debajo de eso). Sube una categoría cuando el punto no tiene lecturas o cuando su última lectura es más antigua que el intervalo máximo, y es por lo menos 3 cuando hay un mecanismo de agrietamiento. La categoría de consecuencia proviene del área en la que las liberaciones del equipo en el PrHA alcanzan el 1 % de letalidad al aire libre, ponderadas por sus frecuencias, desde A (hasta 100 ft$^2$, 9.3 m$^2$) hasta E (más de 10000 ft$^2$, 929 m$^2$). La suma de las dos categorías da el nivel de riesgo: hasta 4 es bajo, 5 y 6 es medio, 7 y 8 es medio-alto, y 9 y 10 es alto.

- **Plan de inspección:** la próxima inspección es la última lectura más el menor valor entre el intervalo máximo del nivel de riesgo (10, 5, 3 y 1 años) y la mitad de la vida remanente (API 510, API 570). Un punto sin lecturas necesita una lectura de referencia, y un punto que está en su espesor requerido o por debajo de él necesita una evaluación de aptitud para el servicio (API 579-1) o una reparación. La columna **Método** propone espesor por ultrasonido para el adelgazamiento general, barrido ultrasónico o radiografía de perfil para el adelgazamiento localizado, y las verificaciones de las soldaduras para el agrietamiento.



<a id="fig:pha_integrity"></a>
![Los puntos de medición de espesor del ejemplo con sus velocidades, vidas remanentes, riesgo y próximas inspecciones, y las lecturas de la carcasa de V-100.](images/screens_pha/integrity_points.png)

*Figura 13: Los puntos de medición de espesor del ejemplo con sus velocidades, vidas remanentes, riesgo y próximas inspecciones, y las lecturas de la carcasa de V-100.*



**Mostrar en 3D** dibuja cada circuito en el color del riesgo de su peor punto, y cada punto de medición de espesor como un marcador que el usuario puede arrastrar a su lugar en la tubería. La ventana Informe tiene la sección **Integridad e inspección**, el asistente de IA lee y cambia el estudio con sus herramientas de integridad, y el tutorial *Integridad e inspección de la planta* recorre el ejemplo. Los límites de las categorías, las áreas y los intervalos son los valores por defecto de DWSIM, tomados de resúmenes públicos de API 580/581, API 510 y API 570, y la pestaña **Configuración** del estudio permite que el equipo de trabajo defina los suyos. La probabilidad es una escala semicuantitativa basada en la vida remanente y no reemplaza los factores de daño de API 581.

#### Salud ocupacional {#sec:pha_health}

Los accidentes son eventos raros. Las personas que operan la planta también se encuentran con sus agentes todos los días, en dosis pequeñas: el ruido de las válvulas y las máquinas, los vapores que se fugan de los accesorios, el calor de los equipos calientes y el esfuerzo de accionar las válvulas manuales. El grupo **Salud ocupacional** (*Occupational health*) de la ventana estima estas exposiciones a partir del mismo diagrama de flujo, el mismo modelo 3D de la planta y el mismo sitio. Los resultados son estimaciones a partir de modelos, que sirven para planificar las mediciones y los controles, y no reemplazan las mediciones que piden las normas.

##### Las normas del estudio

La opción **Salud ocupacional: normas aplicadas y citadas** (*Occupational health: standards applied and cited*) elige las normas que las pestañas aplican y citan (tabla [6](#tab:pha_frames)). Un estudio nuevo toma el marco Brasil cuando la interfaz está en portugués de Brasil, y el marco Internacional en los demás idiomas. La física del ruido, de la dispersión y del calor no cambia con el marco, y solo cambian los criterios, los nombres y las citas.



<a id="tab:pha_frames"></a>



| **Marco** | **Ruido** | **Calor** | **Inventario y mapa** |
|:---|:---|:---|:---|
| Brasil | NR-15 Anexo 1 ($q=5$) y NHO-01 ($q=3$) \[15, 17\] | IBUTG de la NHO-06, NR-15 Anexo 3 y el nivel de acción de la NR-09 \[15, 16, 18\] | Inventario del PGR de la NR-1, mapa de riesgos de la NR-5 \[24, 25\] |
| Internacional | 85 dB(A), $q=3$ (ACGIH TLV, ISO 9612) \[26\] | WBGT de la ISO 7243, ACGIH TLV \[19, 26\] | Inventario de riesgos de la ISO 45001 \[27\] |
| Estados Unidos | OSHA PEL ($q=5$) y NIOSH REL ($q=3$) | WBGT de la ISO 7243, NIOSH REL \[19\] | Inventario de riesgos de la ISO 45001 \[27\] |

Tabla 6: Los marcos de normas del estudio de salud ocupacional.



##### Puntos de trabajo y grupos de exposición

Un punto de trabajo es un lugar donde las personas pasan tiempo, y un grupo homogéneo de exposición es un conjunto de trabajadores con las mismas tareas, y por lo tanto con la misma exposición. Cada grupo tiene una base, donde pasa el tiempo que sus tareas dejan libre, y sus tareas: una permanencia en un punto o una ronda por varios puntos, con los minutos en cada punto, cuántas veces por turno y cada cuántos turnos. Una tarea puede abrir el proceso (muestreo, drenaje, un cambio de filtro, el paso de un pig, mantenimiento o carga) y tiene una actividad, desde el reposo hasta el trabajo muy pesado. **Proponer a partir de la planta** (*Propose from the plant*), en la pestaña **Puntos de trabajo y grupos** (*Work points and groups*), agrega un punto en cada edificio ocupado del sitio y al lado de cada equipo que una persona visita, el grupo de los operadores de la sala de control y el grupo de los operadores de campo, que recorren los equipos dos veces por turno. Si se pulsa el botón de nuevo, DWSIM agrega solo lo que falta, y los puntos que el equipo quitó o movió quedan como el equipo los dejó.

La pestaña **Datos de los compuestos** (*Compound data*) contiene los límites ocupacionales que usa la exposición química: NR-15 Anexo 11, el REL de NIOSH y el PEL de OSHA. Los TLV de la ACGIH están protegidos por los derechos de autor de la ACGIH, por eso DWSIM no los incluye, y el equipo puede escribirlos.

##### Ruido

La pestaña **Ruido** (*Noise*) calcula la potencia sonora de las válvulas de control del diagrama de flujo con la IEC 60534-8-3 para gas y la IEC 60534-8-4 para líquido \[13, 14\], de las bombas, los compresores y los expansores según su potencia (Bies y Hansen), y de los aeroenfriadores según la velocidad de la punta del ventilador. Después lleva el sonido hasta el suelo con la ISO 9613-2 \[20\], en octavas de 63 Hz a 8 kHz, con la distancia, la absorción del aire, el suelo y el apantallamiento de los equipos grandes y de los edificios. El equipo puede escribir la potencia sonora del fabricante, dejar una fuente fuera o agregar una fuente que DWSIM no modela, como una antorcha o un horno. La dosis diaria de cada grupo sigue su turno en un día en que se realizan todas las tareas, frente a los criterios del marco, y el nivel de acción es una dosis del 50 %. El plano de implantación y la ventana 3D dibujan el mapa de ruido en bandas de 5 dB(A).



<a id="fig:pha_noise"></a>
![La pestaña Ruido del ejemplo: las fuentes, la dosis diaria de los grupos y el nivel en los puntos de trabajo.](images/screens_pha/pha_17_noise.png)

*Figura 14: La pestaña Ruido del ejemplo: las fuentes, la dosis diaria de los grupos y el nivel en los puntos de trabajo.*



##### Agentes químicos

La pestaña **Agentes químicos** (*Chemicals*) estima las emisiones fugitivas de cada equipo a partir de sus accesorios (válvulas, sellos de bombas y compresores, válvulas de alivio, conectores, líneas abiertas y conexiones de muestreo), su servicio y los factores de emisión promedio de EPA-453/R-95-017 \[21\]. Las distribuye hasta los puntos de trabajo al aire libre con una pluma gaussiana en la condición meteorológica con el viento más bajo y la peor dirección para cada punto, y dentro de un edificio que contiene equipos con una caja bien mezclada. Una tarea que abre el proceso agrega su pico en el campo cercano del trabajador, según el modelo de dos zonas de la AIHA. La exposición de un grupo es su promedio ponderado en el tiempo durante el turno con sus picos de 15 minutos, y en un turno de más de 8 horas el límite baja según Brief y Scala. En una mezcla se suma la razón de cada compuesto sobre su límite. El veredicto compara la exposición con los límites del marco: por encima del límite, por encima del nivel de acción (la mitad del límite) o por debajo de él.

##### Calor

La pestaña **Calor** (*Heat*) encuentra las superficies calientes del modelo 3D de la planta, a más de 5 °C por encima del aire, con su aislamiento, y calcula en cada punto de trabajo la temperatura del aire, la temperatura radiante media, la temperatura de globo (ISO 7726) y la de bulbo húmedo natural (Liljegren et al.), y a partir de ellas el WBGT \[19\]. Un punto al aire libre recibe el sol si la configuración da la irradiancia solar, y un punto en un edificio que contiene equipos calientes toma su aire más caliente. Los límites se refieren a la hora más calurosa del trabajo, así que DWSIM toma los 60 minutos del turno de cada grupo que más superan el límite de su propia actividad, y compara su WBGT promedio y su tasa metabólica $M$ (en W) con el límite, $56.7 - 11.5\log_{10}M$, y el nivel de acción, $59.9 - 14.1\log_{10}M$. Estos son los números de la NR-15 Anexo 3 y la NR-09, del TLV y el límite de acción de la ACGIH, y del REL y el RAL de NIOSH, así que son los mismos en los tres marcos.



<a id="fig:pha_heat"></a>
![La pestaña Calor del ejemplo: la superficie caliente, la hora más calurosa de cada grupo y el ambiente térmico en los puntos de trabajo.](images/screens_pha/pha_19_heat.png)

*Figura 15: La pestaña Calor del ejemplo: la superficie caliente, la hora más calurosa de cada grupo y el ambiente térmico en los puntos de trabajo.*



##### Válvulas manuales

La pestaña **Válvulas manuales** (*Manual valves*) verifica las válvulas manuales del modelo 3D de la planta según la ABS Guide for Ergonomic Notations \[22\] y la EN 12570 \[23\]. Para cada válvula, DWSIM encuentra la superficie sobre la que está de pie el operador, el nivel del suelo o una plataforma a menos de 600 mm de la válvula, y si el operador tiene que alcanzarla por encima de una barandilla. Compara la altura del volante o de la palanca sobre esa superficie con las bandas de la categoría de la válvula, y la fuerza en el aro con 450 N para despegar la válvula y con la fuerza de accionamiento de la EN 12570. La fuerza viene de una estimación de cribado del par a partir de la presión sobre la válvula cerrada, hasta que el equipo escribe el valor del fabricante. El veredicto es *necesita un cambio*, *debería mejorarse* o *adecuada*, y los hallazgos dicen qué corrige la válvula.

Cuando el drenaje de la planta se dibuja en la ventana 3D, sus válvulas de drenaje son válvulas manuales como las demás. Un drenaje se abre pocas veces, para mantenimiento, por lo que sus válvulas son de categoría 3. La primera válvula de cada drenaje también indica qué recibe el drenaje y adónde va. Un fluido que arde o envenena enviado a un embudo abierto, y un drenaje peligroso por encima de la presión del doble bloqueo con una sola válvula, necesitan un cambio, porque el drenaje cerrado y dos válvulas en serie son la práctica habitual. Un drenaje más caliente que 60 °C debe mejorarse, porque el fluido quema la piel que salpica (ISO 13732-1 \[32\]): el operador necesita guantes y una careta, o el drenaje necesita un enfriador.

Un drenaje más frío que 0 °C debería mejorarse, porque la válvula y su línea se congelan y el frío quema la piel (ISO 13732-3 \[33\]): el operador necesita guantes aislantes y una careta. Un drenaje más frío que $-29$ °C necesita un cambio, porque el acero al carbono de un sistema de drenaje común se vuelve frágil por debajo del límite que ASME B31.3 \[34\] fija para él sin ensayos de impacto. Ese drenaje necesita un tambor de drenaje frío o un vaporizador, o que el recipiente se caliente antes de drenarlo.

##### Trabajo en altura

La pestaña **Trabajo en altura** (*Work at height*) enumera las plataformas, las escaleras marineras y las escaleras del modelo 3D de la planta: los anillos de los recipientes altos, las plataformas que DWSIM agrega en las válvulas a más de 1.83 m, y el acceso que el usuario dibuja, acepta de una propuesta, o encuentra en un modelo importado o en una nube de puntos. La columna Fuente indica de dónde viene cada lugar. Una plataforma donde una caída es mayor que 0.5 m necesita un pasamanos a 1.1 m, una barandilla intermedia y un rodapié (ISO 14122-3 \[29\]). Una escalera marinera que sube más de 3 m necesita una jaula o un sistema anticaídas, y por encima de 10 m sube en tramos desplazados de 6 m como máximo (ISO 14122-4). Una escalera tiene una pendiente de 20 a 45 grados y un ancho de al menos 600 mm. Una válvula que regula el flujo se maniobra con frecuencia, por lo que se alcanza mejor por una escalera que por una escalera marinera (ISO 14122-1). El trabajo en un lugar a más de 2 m es trabajo en altura según la NR-35 \[30\]. El tiempo para llegar a un lugar, y a cada válvula manual, es una cifra de tamizado: una caminata desde la sala de control por una ruta 30 % más larga que la línea recta, 5 s para tomar una escalera marina, y un ascenso de 0.25 m/s en una escalera marinera o de 0.35 m/s en una escalera.

Cuando el sistema de alivio de la planta está dibujado, la columna Antorcha da la radiación de su antorcha elevada en cada lugar mientras quema el alivio máximo, con el método simple de API 521 \[31\]: 20 % del calor del gas se irradia desde un punto en la punta de la chimenea, sin viento y sin sol. Las personas pueden permanecer donde la radiación llega hasta 1.58 kW/m$^2$, actuar durante 2 a 3 minutos hasta 4.73 kW/m$^2$, y actuar hasta 30 s hasta 6.31 kW/m$^2$, por lo que un lugar por encima de 4.73 kW/m$^2$ necesita un cambio y un lugar por encima de 1.58 kW/m$^2$ debe mejorarse. Una antorcha de piso cerrada mantiene su llama dentro de su carcasa, por lo que el estudio no cuenta su radiación. Un venteo de una válvula de alivio a la atmósfera termina 3 m por encima de las plataformas situadas a menos de 15 m de él, y una plataforma que no cumple esto necesita un cambio.

##### El inventario de riesgos

La pestaña **Inventario de riesgos** (**Inventario del PGR** en el marco de Brasil) reúne los resultados de las otras pestañas en un solo inventario: para cada grupo, su ruido, su calor, cada compuesto que respira, su mezcla, las válvulas manuales, el trabajo en altura, los drenajes y la radiación de la antorcha cuando el grupo trabaja en la planta, con la fuente, el posible daño y la exposición frente a su límite. DWSIM califica la probabilidad de 1 a 4 a partir de la exposición sobre el límite, según las categorías de exposición de la estrategia de la AIHA \[28\], y la severidad de 1 a 4 a partir del daño del agente, según las calificaciones de efecto sobre la salud de la misma estrategia. El nivel es su producto: bajo hasta 3, moderado hasta 6, alto hasta 9 y crítico desde 12. El equipo escribe sus propias calificaciones donde las de DWSIM no se aplican, los controles existentes y la acción del plan, y el estudio conserva solo lo que el equipo escribió, por lo que el inventario sigue todos los cambios de las otras pestañas.



<a id="fig:pha_pgr"></a>
![El inventario de riesgos del ejemplo, con su matriz de probabilidad y severidad.](images/screens_pha/pha_21_pgr.png)

*Figura 16: El inventario de riesgos del ejemplo, con su matriz de probabilidad y severidad.*



#### El mapa de riesgos {#sec:pha_riskmap}

Un mapa de riesgos es un dibujo de la planta con un círculo en cada lugar donde las personas se encuentran con un riesgo, que se coloca a la entrada de cada área. Sus colores vienen de la Portaria 25/1994 de la NR-5 \[25\]: verde para los riesgos físicos, rojo para los químicos, marrón para los biológicos, amarillo para los ergonómicos y azul para los de accidentes. Cada círculo es pequeño, mediano o grande según la severidad del riesgo, y los riesgos de un mismo lugar y un mismo tamaño comparten un círculo dividido en sectores. La pestaña **Mapa de riesgos** (*Risk map*) del grupo **Disposición** (*Layout*) (**Mapa de riesgos (NR-5)** (*Risk map (NR-5)*) en el marco Brasil) propone los riesgos a partir de lo que el estudio ya tiene: las fuentes de ruido, las superficies calientes y frías, los compuestos tóxicos y corrosivos de los equipos, la exposición en los puntos de trabajo, las válvulas manuales, el incendio y la explosión de cada equipo con material inflamable, la presión de cada recipiente según su equivalente en TNT, las máquinas rotativas, los equipos de más de 4 m de altura, y la sala de control, el almacén, el taller, la subestación y el portón del sitio. El comité de seguridad (la CIPA en Brasil) revisa el mapa: cambia el tamaño o el texto de un riesgo, deja de lado los que no se aplican y agrega los suyos.



<a id="fig:pha_riskmap"></a>
![La pestaña Mapa de riesgos del ejemplo: los 10 riesgos que DWSIM propone en 6 lugares.](images/screens_pha/pha_22_risk_map.png)

*Figura 17: La pestaña Mapa de riesgos del ejemplo: los 10 riesgos que DWSIM propone en 6 lugares.*



**Mostrar en el plano de implantación** (*Show on the plot plan*) dibuja los círculos debajo de cada lugar, y **Mostrar en 3D** (*Show in 3D*) dibuja un anillo sobre el suelo para cada riesgo en el color de su grupo (figura [18](#fig:pha_3d_riskmap)). **Guardar el cartel...** (*Save the poster...*) escribe el mapa en páginas A3 apaisadas, en PDF o PNG, con el plano y la tabla de los riesgos (figura [19](#fig:pha_poster)). **Formato del documento...** (*Document form...*), junto a **Exportar a Excel...**, elige el formato del libro y del cartel, Petrobras N-381 o ISO 7200, y llena sus campos (sección [Formatos de los documentos](247-planos-con-cadcraft.md#sec:document_forms)).



<a id="fig:pha_3d_riskmap"></a>
![El mapa de riesgos del ejemplo en la ventana 3D.](images/screens_pha/pha_3d_risk_map.jpg)

*Figura 18: El mapa de riesgos del ejemplo en la ventana 3D.*





<a id="fig:pha_poster"></a>
![El cartel del mapa de riesgos del ejemplo, en una página A3.](images/screens_pha/pha_22b_poster.png)

*Figura 19: El cartel del mapa de riesgos del ejemplo, en una página A3.*



#### Configuración y exportación

La pestaña **Configuración** (*Settings*) contiene todos los supuestos del estudio: las temperaturas que hacen que una superficie sea caliente o fría, el criterio de toxicidad, las áreas, los diámetros de los orificios, los coeficientes de descarga, los casos meteorológicos, la temperatura y la humedad ambiente, la altura de la liberación, los niveles de calor y de sobrepresión, la intensidad de la explosión, la profundidad de un charco sin dique, la liberación más larga y la exposición más larga, las renovaciones de aire de un edificio, el límite del sitio, la dirección del viento de los dibujos 3D y los límites de las categorías de frecuencia. Más abajo está la configuración de las áreas peligrosas, la ubicación de edificios, el agua contra incendios, las rutas de escape, los contornos de riesgo y el estudio de salud ocupacional. Pulse **Aplicar y construir de nuevo** (*Apply and build again*) para ejecutar el estudio con los nuevos valores.

**Exportar a Excel...** (*Export to Excel...*) escribe todo el estudio en un libro de trabajo, con una hoja para cada parte: el inventario, las áreas, los compuestos por equipo, los datos de los compuestos, las liberaciones, los efectos y sus zonas, los edificios, la hoja de trabajo del PrHA, la matriz de riesgo, las áreas peligrosas, la ubicación de edificios y sus contribuciones, la cobertura contra incendios, la demanda de agua contra incendios, las rutas de escape y las salidas sugeridas, el riesgo individual, la población y la curva F-N, las fuentes y las dosis de ruido, las fuentes y la exposición química, las fuentes de calor y el estrés térmico, las válvulas manuales, el inventario de riesgos y el mapa de riesgos. Cuando el estudio tiene ítems del asistente de IA, el libro de trabajo los lista en una hoja **Ítems asistidos por IA** (*AI-assisted items*).

La ventana Informe (*Report*) del menú Resultados (*Results*) tiene una sección para cada parte del estudio que tiene un resultado: **Riesgo cuantitativo** (*Quantitative risk*), **Ruido ocupacional** (*Occupational noise*), **Exposición ocupacional a agentes químicos** (*Occupational chemical exposure*), **Estrés térmico ocupacional** (*Occupational heat stress*), **Ergonomía de las válvulas manuales** (*Ergonomics of the manual valves*), **Inventario de riesgos laborales** (*Occupational risk inventory*) y **Mapa de riesgos de la planta** (*Risk map of the plant*), cada una con su plano de implantación, sus tablas y su método.

#### Sugerencias y revisiones {#sec:pha_hints}

La ventana del PrHA tiene el mismo panel **Sugerencias** (*Hints*) que la ventana del HAZOP (sección [Sugerencias y revisiones](255-estudio-hazop.md#sec:hazop_hints)). Cuando una línea de la hoja de trabajo o un edificio de la ubicación tiene sugerencias abiertas, aparece una bombilla en el encabezado de su fila: amarilla para información, naranja cuando una de las sugerencias es una advertencia. El panel muestra las sugerencias de la línea seleccionada en la pestaña Hoja de trabajo del PrHA (*PrHA worksheet*) y del edificio seleccionado en la pestaña Ubicación de edificios (*Building siting*), y en las demás pestañas muestra las sugerencias de todo el estudio. El botón **Sugerencias** de la parte superior cuenta las sugerencias abiertas.

Las verificaciones de DWSIM encuentran un edificio ocupado que la ubicación pide reforzar o trasladar mientras las recomendaciones de la hoja de trabajo no lo nombran, cada punto de reunión que está dentro de la zona de peligro de un escenario, el incendio mayor cuando necesita más agua de la que dan las salidas contra incendios, categorías posteriores a las recomendaciones que son peores que antes o más bajas sin una nota, una línea de la mayor gravedad sin una recomendación que aísle el inventario, categorías del equipo que están a dos o más pasos de las de DWSIM, y recomendaciones del HAZOP para un nodo que sus líneas del PrHA no mencionan. **Descartar** (*Set aside*) elimina un hallazgo que el equipo ya ha ponderado, y **Mostrar la fila** (*Show the row*) va a la línea o al edificio de la sugerencia.

Los botones bajo el panel envían una solicitud al asistente de IA de DWSIM sobre lo que está seleccionado: **Revisar esta hipótesis** (*Review this hypothesis*) (o **Revisar este edificio** (*Review this building*), **Revisar el estudio** (*Review the study*)), **¿Qué falta?** (*What’s missing?*) y **Cuestionar las categorías** (*Challenge the categories*). El asistente escribe sus puntos en el panel como sugerencias, cada una con su evidencia. Una sugerencia del asistente sobre una línea puede llevar un cambio para ella: texto que DWSIM agrega a las causas, a la detección, a las recomendaciones o a las notas, y las categorías que asigna. DWSIM escribe el cambio en la línea solo cuando el equipo pulsa **Aceptar el cambio** (*Accept the change*).



<a id="fig:pha_hints"></a>
![La sugerencia de la hipótesis 3 del ejemplo: una línea de gravedad IV sin una recomendación que aísle el inventario.](images/screens_pha/pha_14_hints.png)

*Figura 20: La sugerencia de la hipótesis 3 del ejemplo: una línea de gravedad IV sin una recomendación que aísle el inventario.*



#### Ejemplo: la planta de separación en dos etapas

El ejemplo es la planta de separación en dos etapas del estudio HAZOP (sección [§](255-estudio-hazop.md#sec:hazop)): la alimentación a 30 bar va a V-100, y su líquido pasa por LV-100 hacia V-200 a 8 bar. Su sitio, construido en la ventana 3D, tiene una sala de control 36 m al este de V-100, una oficina de planta en un tráiler 45 m al norte, un almacén 32 m al oeste, un edificio de administración a 130 m hacia el sureste, dos hidrantes, un punto de reunión 90 m al oeste y una cerca de 120 m por 120 m con una puerta en su lado oeste.

El inventario tiene 12 elementos en 2 áreas, que contienen 1945 kg, todo inflamable (figura [1](#fig:pha_inventory)). V-100 contiene 1067 kg de líquido y 117 kg de vapor a 29 bar g y 31.5 °C, y sus peligros son *Inflamable* (*Flammable*), *Sobre el punto de inflamación* (*Above flash point*), *Vaporización súbita* (*Flashing liquid*) y *Presión* (*Pressure*). La fuga pequeña del espacio de gas de V-100 libera 0.18 kg/s con una frecuencia de $7.4\times10^{-5}$ por año, y la ruptura libera 707 kg/s en 0.2 s con una frecuencia de $3.5\times10^{-6}$ por año. La tabla [7](#tab:pha_example_effects) da algunos de los efectos.



<a id="tab:pha_example_effects"></a>



| **Efecto** | **Hasta dónde llega** | **Gravedad** |
|:---|:---|:---|
| Incendio de chorro, fuga pequeña del espacio de gas de V-100, D 5 m/s | 5 kW/m$^{2}$ a 2.6 m (llama de 6.5 m) | II Marginal |
| Incendio de charco, fuga pequeña del espacio de líquido de V-100, D 5 m/s | 12.5 kW/m$^{2}$ a 9.7 m, 1 % de letalidad a 10.5 m | III Crítica |
| Bola de fuego, fuga grande del espacio de gas de V-100 | 12.5 kW/m$^{2}$ a 47.1 m, 5 kW/m$^{2}$ a 81 m | III Crítica |
| Llamarada, fuga pequeña del espacio de gas de V-200, F 1.5 m/s | LFL (3.31 %) a 11.7 m, mitad del LFL a 16.5 m | III Crítica |
| Explosión, fuga pequeña del espacio de gas de V-100, D 5 m/s | 0.1 bar a 8.7 m, 0.03 bar a 23.8 m | II Marginal |

Tabla 7: Algunos efectos del ejemplo.



La clasificación de áreas peligrosas encuentra 35 fuentes de liberación: 22 de ellas forman una Zona 2 que llega hasta 3.6 m, y 13 son de extensión despreciable. En la ubicación de edificios (figura [5](#fig:pha_siting)), la sala de control tiene un riesgo individual de $1.6\times10^{-5}$ por año y la decisión *Reducir (ALARP)* (*Reduce (ALARP)*); las explosiones dan el 99 % de su riesgo. La oficina de planta es un tráiler ligero de madera dentro de la zona 1 de API RP 753, y su decisión es *Reubicar* (*Relocate*). El almacén no está ocupado, y el edificio de administración tiene $2.0\times10^{-6}$ por año y *Reducir (ALARP)*. La pérdida potencial de vidas de todos los edificios es $4.7\times10^{-4}$ por año.

Ambos hidrantes llegan a V-100 y a V-200, pero el incendio de charco de V-100 pone 139.1 kW/m$^{2}$ sobre V-100 y el incendio de chorro de V-200 pone 149.5 kW/m$^{2}$ sobre V-200, de modo que ambos recipientes necesitan enfriamiento fijo, y DWSIM sugiere un sistema de rociado en cada uno. El incendio de diseño es la bola de fuego de la ruptura del espacio de gas de V-100, que requiere 223 L/min de enfriamiento y 1900 L/min de chorros de manguera, o 255 m$^{3}$ de agua para los 120 minutos del incendio (figura [6](#fig:pha_coverage)). Las rutas de escape tienen 5 puestos, 1 punto de reunión y 24 zonas de peligro. La llamarada de una ruptura de la línea 8 cubre el único punto de reunión con las condiciones meteorológicas F, por lo que la recomendación es un segundo punto de reunión al otro lado de la planta.

La hoja de trabajo tiene 28 hipótesis de accidente (figura [10](#fig:pha_worksheet)): 7 son tolerables y 21 son moderadas, y la matriz no tiene ningún riesgo que no sea tolerable. Para la ruptura del espacio de gas de V-100, de frecuencia A y gravedad IV, DWSIM recomienda detectores de gas inflamable con alarma, una válvula de bloqueo operada a distancia para aislar el inventario de V-100, protección pasiva contra incendios y el enfriamiento de los equipos cercanos, una revisión de la ubicación de la sala de control y un análisis cuantitativo del riesgo para el público más allá del límite del sitio. Las verificaciones del panel de sugerencias encuentran que la oficina de planta tiene que trasladarse, que la llamarada de la línea 8 cubre el único punto de reunión y que cuatro líneas de gravedad IV no tienen una válvula de bloqueo operada a distancia entre sus recomendaciones.

Los contornos de riesgo cuentan 172 escenarios con una frecuencia (figura [11](#fig:pha_risk)). El mayor riesgo individual es $1.7\times10^{-4}$ por año, en los equipos, y la cerca llega a $6.9\times10^{-6}$ por año, lo que está en la banda ALARP del criterio para el público. La sala de control tiene un riesgo del lugar de $2.2\times10^{-5}$ y un riesgo de la persona de $5.1\times10^{-6}$ por año. La curva F-N llega a 6 muertes, por las explosiones de las rupturas de las líneas con la condición meteorológica F, y se mantiene en la banda ALARP, y la pérdida potencial de vidas es $1.9\times10^{-4}$ por año.

Cuando DWSIM propone los puntos de trabajo y los grupos, agrega 5 puntos y los dos grupos. Las cinco válvulas de control son las únicas fuentes de ruido: PV-200 es la más ruidosa, con 89.7 dB(A) de potencia sonora, y el nivel más alto del mapa es 80.1 dB(A) junto a ella (figura [14](#fig:pha_noise)). Los 17 puntos de emisión se fugan 0.632 kg/h en total, y los grupos respiran 0.076 y 0.078 ppm de n-hexano frente al REL de NIOSH de 50 ppm. V-100 es la única superficie caliente, a 31.5 °C, y la hora más calurosa de los dos grupos tiene un WBGT de 22.5 °C frente a límites de 30.8 y 30.0 °C (figura [15](#fig:pha_heat)). La única válvula manual, FV-100, tiene su volante a 2020 mm sobre el nivel del suelo, lo que está fuera de alcance, así que necesita una plataforma, una rueda de cadena o un vástago de extensión. El inventario de riesgos tiene 17 riesgos, todos bajos salvo las válvulas manuales de los operadores de campo, que son altos (figura [16](#fig:pha_pgr)). El mapa de riesgos tiene 10 riesgos en 6 lugares: 2 grandes, 5 medianos y 3 pequeños (figura [17](#fig:pha_riskmap)).

#### Limitaciones

- Las frecuencias son las genéricas del Purple Book. Los orificios medianos y grandes de un recipiente no tienen allí una frecuencia, por lo que no se convierten en líneas de la hoja de trabajo.

- Los modelos de efectos son modelos de cribado sobre terreno plano. Las nubes siguen una pluma gaussiana, y las explosiones siguen el método multienergía de TNO con una fuerza de explosión para toda la planta.

- Las posiciones vienen del modelo 3D de la planta y del sitio de la ventana 3D. Un volumen o una longitud que DWSIM estima a partir de la disposición lleva un asterisco.

- La clasificación de áreas peligrosas es una primera propuesta, y el equipo la verifica con la norma antes de que pase a los planos.

- DWSIM no sabe cuánto reduce una recomendación la frecuencia o la severidad, por lo que el equipo define las categorías después de las recomendaciones.

- La hoja de trabajo del PrHA se exporta a un libro de Excel. La ventana Informe tiene secciones para el riesgo cuantitativo, el estudio de salud ocupacional y el mapa de riesgo, y no tiene una para la hoja de trabajo.

- El riesgo individual se calcula para una persona al aire libre que no escapa, con los modelos de cribado sobre terreno plano, por lo que los contornos son una primera estimación para la ubicación y la planificación del uso del suelo.

- Las exposiciones ocupacionales son estimaciones de modelos para una planta en operación normal. Los factores de emisión describen una planta sin programa de detección y reparación de fugas, la pestaña de calor toma un solo conjunto de condiciones meteorológicas, y el par de una válvula es una estimación de cribado. El equipo verifica los riesgos altos y críticos con mediciones antes de actuar sobre ellos.

- El inventario de riesgos y el mapa de riesgo cubren los agentes que DWSIM puede encontrar en el estudio, el modelo 3D de la planta y el sitio. La vibración, la radiación, los espacios confinados, el contacto con la piel y los riesgos de las tareas no están en ellos, por lo que el equipo los agrega.

- El mapeo de fuego y gas toma las nubes de los modelos de cribado a la altura de liberación de los ajustes, sin obstáculos ni confinamiento, y el alcance de un detector de llama a partir de la raíz cuadrada de la liberación de calor. Sus metas y fuegos de diseño son valores por defecto que el equipo define.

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

CETESB, Norma P4.261, Risco de Acidente de Origem Tecnológica: Método para Decisão e Termos de Referência, Companhia Ambiental do Estado de São Paulo, São Paulo.

IEC 60534-8-3, Industrial-process control valves, Part 8-3: Noise considerations, Control valve aerodynamic noise prediction method, International Electrotechnical Commission, Ginebra.

IEC 60534-8-4, Industrial-process control valves, Part 8-4: Noise considerations, Prediction of noise generated by hydrodynamic flow, International Electrotechnical Commission, Ginebra.

Ministério do Trabalho e Emprego, NR-15, Atividades e Operações Insalubres, Anexos 1, 3 e 11, Brasilia.

Ministério do Trabalho e Emprego, NR-09, Avaliação e Controle das Exposições Ocupacionais a Agentes Físicos, Químicos e Biológicos, Anexo 3, Brasilia.

FUNDACENTRO, NHO 01, Avaliação da Exposição Ocupacional ao Ruído, São Paulo, 2001.

FUNDACENTRO, NHO 06, Avaliação da Exposição Ocupacional ao Calor, 2.ª ed., São Paulo, 2017.

ISO 7243:2017, Ergonomics of the thermal environment, Assessment of heat stress using the WBGT index, International Organization for Standardization, Ginebra, 2017.

ISO 9613-2:1996, Acoustics, Attenuation of sound during propagation outdoors, Part 2: General method of calculation, International Organization for Standardization, Ginebra, 1996.

U.S. Environmental Protection Agency, Protocol for Equipment Leak Emission Estimates, EPA-453/R-95-017, Research Triangle Park, 1995.

American Bureau of Shipping, Guide for Ergonomic Notations, Houston, 2021.

EN 12570, Industrial valves, Method for sizing the operating element, European Committee for Standardization, Bruselas.

Ministério do Trabalho e Emprego, NR-1, Disposições Gerais e Gerenciamento de Riscos Ocupacionais, Brasilia.

Ministério do Trabalho e Emprego, NR-5, Comissão Interna de Prevenção de Acidentes, y Portaria 25 del 29 de diciembre de 1994 (mapa de riesgos), Brasilia.

ACGIH, TLVs and BEIs, American Conference of Governmental Industrial Hygienists, Cincinnati.

ISO 45001:2018, Occupational health and safety management systems, Requirements with guidance for use, International Organization for Standardization, Ginebra, 2018.

Jahn, S. D., Bullock, W. H., Ignacio, J. S., A Strategy for Assessing and Managing Occupational Exposures, 4.ª ed., AIHA, Falls Church, 2015.

ISO 14122, Safety of machinery, Permanent means of access to machinery, Parts 1, 3 and 4, International Organization for Standardization, Geneva, 2016.

Ministério do Trabalho e Emprego, NR-35, Trabalho em Altura.

API Standard 521, Pressure-relieving and Depressuring Systems, 7th ed., American Petroleum Institute, Washington, 2020.

ISO 13732-1:2006, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 1: Hot surfaces, International Organization for Standardization, Geneva, 2006.

ISO 13732-3:2005, Ergonomics of the thermal environment, Methods for the assessment of human responses to contact with surfaces, Part 3: Cold surfaces, International Organization for Standardization, Geneva, 2005.

ASME B31.3-2022, Process Piping, The American Society of Mechanical Engineers, New York, 2022.

ISA-TR84.00.07-2026, Guidance on the Evaluation of Fire, Combustible Gas, and Toxic Gas System Effectiveness, International Society of Automation, Research Triangle Park, 2026.

