# El modelo 3D de la planta

#### Lo que construye

En los nombres de archivo siguientes, *name* representa el nombre del archivo de la simulación. Exportar modelo 3D de la planta (*Export 3D Plant Model*) convierte cada operación unitaria en un equipo, dimensionado a partir de sus propios datos o, cuando no los tiene, estimado a partir de sus corrientes, y lo coloca donde está su icono en el diagrama de flujo, con una escala tal que los elementos vecinos mantengan la separación mínima definida en el diálogo. Cada corriente de materia se convierte en una tubería entre las boquillas de los elementos que conecta, trazada en tramos rectos y curvas a lo largo de un pipe rack, y dimensionada como la tubería estándar para una velocidad típica de su fase: alrededor de 2 m/s para un líquido, 10 m/s para una corriente bifásica y 20 m/s para un vapor.

Si el perfil hidráulico de un Segmento de tubería (*Pipe Segment*) contiene un trazado en planta (un azimut en uno de sus tramos, o un punto de inicio, tal como los escriben la vista 2.5D, la importación de isométricos y la Red de tuberías (*Pipe Network*)), el modelo dibuja el segmento de tubería a lo largo de ese trazado como una línea propia. Sus tramos tienen sus longitudes, elevaciones y rumbos reales, sus válvulas reciben sus cuerpos, vástagos y bridas, unos postes sostienen los tramos que pasan por encima del suelo, y las líneas de entrada y de salida se unen a él en los dos extremos del trazado. El trazado solo gira en cuartos de vuelta, para que su entrada quede a la izquierda y su salida a la derecha, como en el diagrama de flujo. Cuando el perfil no contiene un trazado en planta, o cuando el trazado abarca más de 250 m, el segmento de tubería conserva el carrete corto que dibujaban las versiones anteriores. DWSIM 3D dibuja el segmento de tubería de la misma manera, y su ventana no puede cambiar el tamaño de un segmento de tubería con trazado, porque su tamaño proviene del perfil.

|  |  |
|:---|:---|
| **Archivo** | **Lo que contiene** |
| **`name.sc`** | El diseño de SolidCraft: un cuerpo por elemento y por línea, con los datos de operación de cada uno y, en el caso de una línea, la composición de su corriente en % molar (los diez compuestos mayoritarios a partir del 0.1 %, y el resto sumado como otros compuestos). |
| **`name.step`** | La geometría, para otros programas de CAD. |
| **`name.png`** | Una imagen del modelo desde la vista isométrica. |
| **`name - render.png`** | La imagen fotorrealista, cuando se pidió. |
| **`name - line list.csv`** | Las líneas con su tamaño, fase, extremos, datos de operación y composición, en el formato regional de la computadora. |
| **`name - material take-off.csv`** | Las longitudes de tubería y los accesorios por tamaño, y el acero del pipe rack por su perfil estándar. |
| **`name - 3D viewer.html`** | El modelo en una página web que se abre en cualquier navegador: gire a su alrededor, señale un elemento o una línea para leer sus datos, y observe cómo el flujo se mueve a lo largo de las líneas. No necesita SolidCraft. |
| **`name - general arrangement.pdf`** | El plano de disposición general: la planta y las elevaciones frontal y derecha del modelo en una hoja A1, con las etiquetas de los elementos y el cajetín. SolidCraft lo dibuja, y también se guarda un DXF del plano cuando SolidCraft puede escribirlo. |
| **`name.glb`** | El modelo como glTF binario, para Blender, motores de juegos y otros visores 3D, cuando se elige en el diálogo. |
| **`name - clashes.csv`** | Los lugares donde una línea atraviesa un elemento, dos líneas se cruzan o dos elementos se superponen, cuando la verificación encuentra alguno. |
| **`name - flow.gif`** | La animación del flujo, cuando se pidió. |

Las opciones del diálogo:

- **Etiquetas sobre los elementos (*Labels over the items*):** la etiqueta y los principales datos de operación de cada elemento, sobre él.

- **Animación del flujo (*Flow animation*):** bandas que se deslizan a lo largo de las líneas, más rápido donde la velocidad es mayor. En SolidCraft, reproduzca el estudio de movimiento llamado Flow.

- **Aislamiento (*Insulation*):** una camisa en las líneas que operan calientes o frías.

- **Plataformas y escaleras (*Platforms and ladders*):** en los recipientes y las columnas que las necesitan.

- **Instrumentos (*Instruments*):** un transmisor donde cada controlador toma su medición, un indicador local para cada medidor, y válvulas de control en las válvulas que mueve un controlador.

- **Reproducción de la última ejecución dinámica (*Replay of the last dynamic run*):** las variables monitoreadas de la última ejecución dinámica mueven marcadores en indicadores del modelo (un nivel sube y baja en el frente de su recipiente). Reproduzca el estudio de movimiento llamado Dynamic Replay; también se guarda un GIF. Los datos de una ejecución se conservan en memoria, por lo que debe ejecutar el cronograma antes de exportar.

- **Plano de disposición general** (*General arrangement drawing*): la planta y las elevaciones frontal y derecha en una hoja A1, dibujadas por SolidCraft a partir del modelo antes de que se le agreguen las etiquetas y las marcas de flujo. Las etiquetas de los elementos se escriben debajo de ellos en la planta y debajo de la línea del terreno en la elevación, y el cuadro de rotulación toma el número del proyecto, la revisión, el estado, las personas y el propietario de los ajustes del plano, con el logotipo cuando es una imagen. Si un objeto del sitio está a más de 15 m de la planta, el plano lo omite, para que un camino o un edificio lejano no reduzca la planta en la hoja. Esto agrega unos 40 s a la exportación.

- **Modelo glTF (.glb, grande) (*glTF model (.glb, large)*):** el modelo como glTF binario. SolidCraft malla las caras curvas con mucho detalle, de modo que el archivo llega a unos 100 MB para una planta pequeña, y la opción está desactivada a menos que usted la active.

- **Sitio de la ventana 3D (edificios, muros, caminos y pavimento):** el sitio que usted construyó alrededor de la planta en DWSIM 3D pasa al modelo como sólidos simples en un componente llamado Site. Cada edificio y cada servicio auxiliar grande se convierte en un bloque de su huella y su altura, cada muro en una banda de su ancho, cada camino y cada acera en una losa bajo la línea del terreno, y cada área pavimentada en una losa delgada. Los árboles, los vehículos y los objetos pequeños quedan fuera del modelo. Cuando la simulación no tiene un sitio, el modelo es el mismo que antes.

- **Parte superior del pipe rack** (*Top of the pipe rack*) y **Separación mínima entre elementos (*Smallest gap between items*):** en las unidades de longitud del diagrama de flujo.

Durante la exportación se ejecutan dos verificaciones, y sus resultados se informan en los mensajes del diagrama de flujo. La verificación de interferencias encuentra las líneas que atraviesan elementos, las líneas que se cruzan y los elementos que se superponen. Cuando la simulación tiene un sitio, también encuentra los elementos que están sobre un camino o una acera, los elementos que chocan con un edificio o un muro, y las líneas que atraviesan un edificio o un muro; como las líneas cruzan los caminos por arriba, ahí no se informan. La evaluación preliminar de la hidráulica de las líneas estima la caída de presión a lo largo de cada línea trazada (Darcy-Weisbach con el factor de fricción de Churchill, los codos como longitudes equivalentes, la carga estática, y una línea bifásica tomada como homogénea) e indica las líneas en las que importa: como la simulación asigna una sola presión a cada corriente, estas son las líneas que necesitan un cálculo hidráulico adecuado.




![El modelo 3D del ejemplo de biodiésel en SolidCraft, con etiquetas sobre los elementos y el pipe rack.](images/screens_cad/model_snapshot.png)

*El modelo 3D del ejemplo de biodiésel en SolidCraft, con etiquetas sobre los elementos y el pipe rack.*



#### Mover elementos en SolidCraft

Los elementos se pueden mover y girar en SolidCraft. La siguiente exportación lee adónde fue cada elemento a partir del último diseño guardado y conserva esas posiciones con la simulación (guarde la simulación para conservarlas), de modo que una nueva exportación nunca pierde una disposición hecha a mano. Solo se conservan los cuartos de vuelta alrededor de la vertical; una inclinación se descarta, y ambos casos se informan. Restablecer la disposición 3D de la planta (*Reset 3D Plant Layout*) olvida las posiciones, de modo que el siguiente modelo vuelve a seguir el dibujo del diagrama de flujo; el último diseño se guarda aparte como `name - before layout reset.sc`.

#### Actualización de los datos

Actualizar los datos del modelo 3D de la planta (*Update 3D Plant Model Data*) envía los datos de operación del diagrama de flujo resuelto al modelo sin volver a construirlo: a la ventana de SolidCraft cuando el modelo está abierto allí y, si no, al diseño guardado. Las etiquetas sobre los elementos y a lo largo de las líneas muestran las nuevas temperaturas y presiones, y la lista de líneas y el listado de materiales se vuelven a escribir. Si el modelo se exportó con una versión de DWSIM anterior a la 11.0, sus etiquetas conservan los valores de la exportación hasta que el modelo se vuelva a exportar. Cuando el caudal actual pide otro tamaño para una línea, la línea conserva el tamaño con el que se dibujó, su etiqueta muestra ese tamaño, el nuevo tamaño se guarda en su propiedad Size for the current flow, y un mensaje lista las líneas que necesitan una nueva exportación para volver a dibujarse.

#### La imagen fotorrealista

Con la casilla *Renderizar una imagen fotorrealista del modelo* (*Render a photorealistic picture*) marcada, SolidCraft renderiza el modelo por path tracing en la tarjeta gráfica, bajo un cielo que lo ilumina y que los metales reflejan. El diálogo define la imagen:

- **Resolución (*Resolution*):** uno de los valores preestablecidos, o un tamaño escrito como ancho x alto, desde 320 x 200 hasta 7680 x 4320 píxeles.

- **Muestras por píxel (*Samples per pixel*):** con más muestras hay menos ruido y el renderizado tarda más. 64 es el valor propio de SolidCraft; 16 produce un borrador y 4096 una imagen final.

- **Vista (*View*):** cuatro vistas isométricas (frontal derecha, frontal izquierda, posterior izquierda, posterior derecha), las elevaciones frontal y lateral, y la planta.

El diálogo estima el tiempo de renderizado para el tamaño y las muestras elegidos: alrededor de 25 s para cargar la escena y 0.03 s por millón de muestras de píxel en una tarjeta gráfica reciente, de modo que una imagen Full HD con 256 muestras tarda menos de un minuto y una imagen 4K con 4096 muestras alrededor de 17 minutos. La estimación se pone naranja por encima de 10 minutos; con una tarjeta más lenta, el renderizado tarda más. *Vista previa de la vista* (*Preview the view*) renderiza la vista elegida a partir del último modelo 3D guardado, a 800 x 500 con 16 muestras, en alrededor de medio minuto, y abre la imagen.




![El diálogo del modelo 3D de la planta.](images/screens_cad/dialog_plant_model.png)

*El diálogo del modelo 3D de la planta.*






![La imagen fotorrealista del ejemplo de biodiésel, vista isométrica desde el frente a la derecha.](images/screens_cad/model_render.png)

*La imagen fotorrealista del ejemplo de biodiésel, vista isométrica desde el frente a la derecha.*



