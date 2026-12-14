# DWSIM 3D: el diagrama de flujo como planta 3D

DWSIM 3D muestra el diagrama de flujo como una planta 3D en una ventana propia, y la ventana se mantiene sincronizada con el diagrama de flujo mientras usted trabaja. Forma parte de DWSIM en ambas interfaces y en Windows, Linux y macOS, y no necesita SolidCraft: DWSIM dimensiona los equipos a partir de la simulación, como lo hace para el modelo 3D de la planta, y la ventana los dibuja con un motor de juegos (Godot), con luces, sombras, clima y sonido. Además de observar la planta, usted puede disponer los equipos, construir el diagrama de flujo en 3D, grabar un video que sobrevuela la planta y construir el área alrededor de la planta, cuyos costos y materiales pueden pasar al Análisis tecnoeconómico (*Techno-Economic Analysis*) y a la Evaluación del ciclo de vida (*Life Cycle Assessment*).

#### Apertura de la ventana

CAD \> Diseñador/Visor 3D (*CAD Tools \> 3D Designer/Viewer*) abre la ventana del diagrama de flujo que tiene delante. DWSIM inicia la ventana como un programa separado y se comunica con ella mediante una conexión local, de modo que si la ventana se cierra o falla, DWSIM sigue funcionando y el menú la vuelve a abrir. La ventana se cierra cuando usted cierra el diagrama de flujo. La ventana usa Vulkan (y Metal en las Mac con Apple Silicon); si la computadora no tiene Vulkan, como ocurre en algunas máquinas virtuales, usa OpenGL con menos efectos.




![La ventana 3D con el ejemplo Natural Gas Processing Unit en modo de edición. La barra izquierda y la barra inferior se unen en la esquina inferior izquierda, la tarjeta del compresor seleccionado está arriba a la derecha, el panel Posición (<em>Place</em>) para coordenadas exactas está abajo a la derecha, y el panel Configuración (<em>Settings</em>), plegado hasta su título, está sobre la barra inferior.](images/screens_3d/window.png)

*La ventana 3D con el ejemplo Natural Gas Processing Unit en modo de edición. La barra izquierda y la barra inferior se unen en la esquina inferior izquierda, la tarjeta del compresor seleccionado está arriba a la derecha, el panel Posición (<em>Place</em>) para coordenadas exactas está abajo a la derecha, y el panel Configuración (<em>Settings</em>), plegado hasta su título, está sobre la barra inferior.*



DWSIM dimensiona cada elemento a partir de la simulación: los recipientes y las columnas a partir de sus diámetros y alturas, los intercambiadores de calor a partir de su área, las bombas, los compresores y los expansores a partir de su potencia, y los reactores a partir de su volumen. Las corrientes de materia se convierten en tuberías que pasan sobre un pipe rack, una corriente de energía es un rayo dorado que gira, con enlaces punteados a las boquillas que une, un bloque lógico (ajuste, especificación, reciclo) es una esfera con dos anillos sobre un poste, y un controlador es un gabinete de computadora antiguo con lámparas que parpadean. Una columna CAPE-OPEN, como una columna de ChemSep, se dibuja como una columna con su condensador, su rehervidor y sus plataformas, con un diámetro estimado a partir de su alimentación. Las operaciones unitarias de las extensiones son bloques de su tamaño, a menos que se dibujen a sí mismas (consulte Operaciones unitarias que se dibujan a sí mismas, más abajo).

#### Las barras, los menús y la búsqueda

La ventana mantiene sus herramientas en dos barras de iconos, al estilo de Stellarium y de los juegos de construcción de ciudades: una barra recorre el borde izquierdo y la otra el borde inferior, y se unen en la esquina inferior izquierda. El botón de la esquina oculta ambas barras y las vuelve a mostrar. Cuando usted deja el mouse sobre un icono, una sugerencia muestra su nombre y su tecla. Un icono hace su tarea de inmediato o abre un menú junto a la barra. Solo un menú permanece abierto a la vez, y Esc o un clic fuera de él lo cierra. Una franja arriba a la izquierda muestra el nombre del diagrama de flujo, cuántos elementos y líneas tiene, las advertencias, el modo de la ventana y un botón para el Asistente de DWSIM (*DWSIM Assistant*).

- **La barra izquierda:** Contiene lo que usted coloca en la escena o muestra en ella. **Equipo** (*Equipment*) (P) lista los grupos de la paleta de DWSIM, **Área de la planta** (*Site*) (U) lista las categorías de los objetos del área de la planta, **Capas** (*Layers*) activa y desactiva las etiquetas, los valores, los indicadores en vivo, el aislamiento, el pipe rack, la cuadrícula y la animación, y **Alrededores** (*Surroundings*) alterna entre el mediodía y la noche, recorre los tipos de clima y activa y desactiva el sonido.

- **La barra inferior:** Contiene lo que usted hace en el momento. El candado activa y desactiva el modo de edición (F3). **Selección** (*Selection*) abre el editor del elemento seleccionado, lo encuadra, le pregunta al Asistente de DWSIM sobre él, lo gira, lo eleva o lo baja, y **Vista** (*View*) tiene las vistas isométricas, la planta, el frente, el lateral, los giros de 90 grados y el zoom. Los iconos siguientes le permiten recorrer la planta como operador de campo (F2), iniciar el sobrevuelo (B), seguir a una persona (J) y conversar con el Asistente de DWSIM (F12). Los últimos iconos pliegan los paneles hasta sus títulos, abren la búsqueda (Ctrl+K) y abren la lista de las teclas y del mouse (F1).

- **Los menús con mosaicos:** En los menús Equipo y Área de la planta, cuando el mouse pasa sobre un grupo, se abre junto al menú un panel de mosaicos, con una imagen y el nombre de cada objeto, y en el menú Área de la planta también su costo. Cuando usted hace clic en un mosaico, los menús se cierran, el objeto queda en el mouse, y una franja en la parte inferior de la ventana indica lo que hace la herramienta en uso. Esc o el botón derecho sueltan la herramienta.

- **El panel Configuración:** El panel sobre la barra inferior contiene las opciones que necesitan un valor: la hora, el ciclo del día, el clima, la calidad de la imagen, las etiquetas, la pantalla HDR, el sonido, el flujo en las tuberías, la parada del sobrevuelo, y las filas del modelo de la planta, de la nube de puntos y de la estación de campo. Un clic en su título lo pliega y lo despliega.




![El menú Equipo (<em>Equipment</em>) con el grupo Intercambiadores (<em>Exchangers</em>) abierto. El cuadro en la parte superior del menú busca en la paleta por nombre o por función.](images/screens_3d/equipment_menu.png)

*El menú Equipo (<em>Equipment</em>) con el grupo Intercambiadores (<em>Exchangers</em>) abierto. El cuadro en la parte superior del menú busca en la paleta por nombre o por función.*



**La búsqueda:** Ctrl+K, o la lupa de la barra inferior, abre un cuadro en la parte superior de la ventana. A medida que usted escribe, el cuadro lista los comandos de todos los menús, con el menú que contiene cada uno y su tecla, los grupos y los objetos de la paleta, y los objetos de la planta por sus etiquetas. Las teclas de flecha recorren la lista, y Enter o un clic ejecuta la línea resaltada. Si es un comando, se ejecuta; si es un grupo, abre el menú Equipo en él; si es un objeto de la paleta, queda en el mouse para colocarlo; y si es una etiqueta, selecciona su objeto y centra la vista en él. Cuando la disposición está bloqueada, los comandos que la cambiarían se marcan con (modo de edición), y solo le indican cómo desbloquear la disposición. Esc primero borra el cuadro y luego lo cierra.




![La búsqueda de exch: los intercambiadores de la paleta, cada uno con su grupo, marcados con (modo de edición) porque la disposición está bloqueada.](images/screens_3d/search.png)

*La búsqueda de exch: los intercambiadores de la paleta, cada uno con su grupo, marcados con (modo de edición) porque la disposición está bloqueada.*



**Modo de simulación y modo de edición:** La ventana se abre en modo de simulación, con la disposición bloqueada, para que un clic o un arrastre no puedan mover los equipos por accidente. En este modo, usted observa, selecciona elementos, abre sus editores, recorre la planta y usa todas las herramientas que no la cambian. F3, el candado de la barra inferior o el botón de modo de la franja superior pasan al modo de edición, donde usted mueve, agrega, conecta y elimina equipos y construye el área de la planta. La franja superior indica qué modo está activo, y si intenta cambiar la planta en modo de simulación, la ventana le indica cómo desbloquearla. Una estación de campo y una pantalla de la sala de control siempre permanecen en modo de simulación.

**Idioma:** La ventana sigue el idioma de DWSIM. Cuando DWSIM se ejecuta en portugués, los menús, los paneles, la ayuda y los mensajes de la ventana están en portugués. Los nombres de los equipos y de sus propiedades vienen de DWSIM tal como están, y lo mismo ocurre con los textos que DWSIM mismo escribe para la ventana, como el estado del gemelo digital, las instrucciones de una ronda, la leyenda de un estudio de antorcha y las advertencias del campo. Estos textos permanecen en inglés.

#### El plano de implantación

Cuando DWSIM coloca los equipos por primera vez, conserva las columnas y las filas del dibujo del diagrama de flujo y las acerca entre sí, para que la planta se parezca al plano de implantación de una planta real. La disposición deja espacio para las personas y los vehículos que tienen que llegar a los equipos:

- **Pasillos:** hay al menos 3 m de espacio libre entre dos elementos, para que las personas y un montacargas puedan llegar a cada elemento.

- **Calles de acceso:** si la planta mide más de 25 m en una dirección, DWSIM abre calles de acceso de 6 m de ancho que la atraviesan, una cada 40 m de planta, para que pueda entrar un camión de bomberos o una grúa móvil.

- **Tuberías elevadas:** cuando una tubería pasaría a baja altura sobre un pasillo o una calle, DWSIM la eleva para que deje 2.5 m de altura libre sobre los pasillos y 5 m sobre las calles. Los tramos que bajan hasta las boquillas permanecen donde están.

- **Soportes de tuberías:** las tuberías que no pasan por el pipe rack se apoyan en soportes de acero en una cuadrícula de 6 m, y cuando varias tuberías corren lado a lado, comparten un marco con un travesaño. Los soportes no se apoyan sobre los elementos, sobre el rack ni en las calles.

Esta disposición es solo un punto de partida. Cuando usted mueve un elemento, DWSIM conserva la posición que le dio, y vuelve a trazar las tuberías y a colocar los soportes a su alrededor.




![El ejemplo Natural Gas Processing Unit with Turbo-Expansion en la ventana 3D: los pasillos entre los elementos, las tuberías elevadas sobre ellos, y los soportes que sostienen las tuberías que salen del rack.](images/screens_3d/layout.jpg)

*El ejemplo Natural Gas Processing Unit with Turbo-Expansion en la ventana 3D: los pasillos entre los elementos, las tuberías elevadas sobre ellos, y los soportes que sostienen las tuberías que salen del rack.*



#### Operaciones unitarias que se dibujan a sí mismas

Una operación unitaria de una extensión puede traer un modelo 3D propio, y en ese caso la ventana dibuja ese modelo en lugar del bloque de la operación. La Red de tuberías (*Pipe Network*) de DWSIM Plus (Patreon) lo hace cuando sus nodos tienen posiciones en la planta: sus tuberías, hidrantes, monitores, bombas, depósitos, tanques protegidos y edificios aparecen donde los puso su diseñador, centrados en el bloque. Si los nodos de una red no tienen posiciones en la planta, la red sigue siendo un bloque.

La ventana muestra este modelo en modo de solo lectura. Cuando usted hace clic en cualquier parte de él, la ventana selecciona la operación completa, de modo que un arrastre la mueve y T la gira como una sola pieza. Un doble clic abre el editor de la operación, donde usted cambia sus tuberías, nodos y equipos, y la vista 3D sigue los cambios que hace allí.




![El ejemplo Pipe Network - Fire Water Network en la ventana 3D: la red se dibuja dentro de su bloque y se selecciona como un solo elemento.](images/screens_3d/network.jpg)

*El ejemplo Pipe Network - Fire Water Network en la ventana 3D: la red se dibuja dentro de su bloque y se selecciona como un solo elemento.*



#### Vistas y teclas

La cámara se mantiene en vistas fijas, como en un dibujo técnico, para que la planta siempre se lea de la misma manera. Con el mouse sobre un elemento o una línea, la ventana lo resalta con un contorno y muestra su etiqueta y su tamaño.

- **Vistas:** las teclas 1 a 4 dan las cuatro vistas isométricas, 5 la planta, y 6 y 7 el frente y el lado derecho. Q y E giran la vista 90 grados, y F ajusta la vista a toda la planta.

- **Mouse:** un clic izquierdo selecciona un elemento (Ctrl lo agrega a la selección), y un doble clic abre su editor. El botón derecho gira la vista, el botón central (o Shift y el botón derecho) la desplaza, y la rueda hace zoom. Cuando usted arrastra el suelo con el botón izquierdo, la vista se desplaza, y con Shift o Alt gira. Shift+F encuadra la selección. Solo los elementos seleccionados muestran sus etiquetas, para que las etiquetas no saturen la planta, y L, o Todas las etiquetas (*All labels*) en el menú Capas, muestra las etiquetas de todos los elementos.

- **Capas (*Layers*):** el menú Capas de la barra izquierda, y sus teclas, muestran u ocultan las etiquetas de todos los elementos (L), los valores en la planta (V), los indicadores en vivo y las etiquetas del gemelo (H), el aislamiento (I), el pipe rack (R), la cuadrícula (G) y la animación (A). O muestra u oculta el área alrededor de la planta, y F1 abre la lista de las teclas y del mouse, agrupadas según lo que hacen.

**Etiquetas que se hacen espacio:** Cuando las etiquetas o los valores saturan la planta, la ventana separa las etiquetas, para que no se cubran entre sí ni cubran los paneles, y oculta las etiquetas que no encuentran espacio. En ese caso, aparece en la barra inferior un botón con la cantidad de etiquetas ocultas. Su menú las lista, y cuando usted hace clic en una línea, la ventana selecciona el objeto y centra la vista en él, o acerca la vista al lugar de la etiqueta.




![Los valores en la planta (V) con la vista alejada. El botón con el número en la barra inferior lista las etiquetas que no encontraron espacio.](images/screens_3d/hidden_labels.png)

*Los valores en la planta (V) con la vista alejada. El botón con el número en la barra inferior lista las etiquetas que no encontraron espacio.*



#### Cómo sigue la ventana al diagrama de flujo

Los objetos y sus conexiones son los mismos en el dibujo 2D y en la ventana 3D. Cuando usted agrega, conecta, renombra o elimina un objeto en el dibujo, la planta 3D cambia un momento después, y cuando hace lo mismo en la ventana 3D, el dibujo también cambia. Una selección en uno de ellos selecciona el mismo objeto en el otro, y los nuevos resultados actualizan la planta después de cada cálculo. Las posiciones son independientes: cuando usted mueve un icono en el dibujo, el equipo permanece donde está en 3D, y viceversa. Cuando un objeto todavía no tiene una posición en 3D, DWSIM lo coloca a partir del dibujo, cerca de los objetos a los que está conectado.

La disposición de los equipos se guarda en el archivo de la simulación, y es la misma disposición que usa Export 3D Plant Model, de modo que la planta que usted dispone en la ventana 3D es la planta que construye SolidCraft. El sitio que usted construye alrededor de ella pasa al plano de implantación, y sus edificios, muros, caminos y pavimento pasan al modelo de SolidCraft como sólidos simples.

#### Disposición de los equipos y construcción del diagrama de flujo

Las herramientas de esta sección cambian la planta, por lo que funcionan en modo de edición (F3). La mayoría de ellas también son filas de los menús Equipo (*Equipment*) y Selección (*Selection*).

- **Mover:** arrastre un elemento para moverlo sobre el suelo en una cuadrícula de 0.5 m (con Alt se mueve libremente). Las teclas de flecha desplazan la selección 0.5 m (con Shift, 0.1 m), Re Pág y Av Pág la elevan y la bajan, y T y Shift+T la giran un cuarto de vuelta. El panel Posición (*Place*) recibe coordenadas exactas y alinea varios elementos.

- **Agregar:** P abre el menú Equipo. Elija el objeto en los mosaicos de su grupo, o escriba parte de su nombre o de su función en el cuadro de la parte superior del menú (cuando la búsqueda deja un único objeto, Enter lo toma), y luego haga clic en el suelo. Los grupos son los de la paleta de DWSIM, con los equipos incorporados y los bloques lógicos, y las operaciones unitarias de las extensiones que cargó DWSIM están en el grupo de su clase, como en la paleta 2D. El nuevo objeto también aparece en el dibujo 2D junto a los demás.

- **Conectar:** C muestra las boquillas de todos los elementos, en verde las salidas, en azul las entradas, en naranja las de energía y en gris las que están en uso. Si hace clic en una boquilla y luego en una boquilla de otro elemento, DWSIM las une con una nueva corriente; si en cambio hace clic en el suelo, crea una alimentación (desde una entrada) o un producto (desde una salida).

- **Eliminar y renombrar:** Supr elimina la selección del diagrama de flujo, y el campo Etiqueta (*Tag*) del panel Posición renombra un elemento.

- **Editores:** un doble clic (o Enter) abre el editor del elemento en una ventana flotante que permanece sobre la vista 3D, el mismo editor que muestra la ventana del diagrama de flujo.

- **Deshacer:** Ctrl+Z y Ctrl+Y deshacen y rehacen lo que usted hizo en la ventana 3D, paso a paso.

#### Entorno

El panel Configuración (*Settings*) define la hora del día (o deja pasar un día en 4 minutos), el clima, la calidad de la imagen y el sonido, y la ventana conserva estas opciones entre ejecuciones. En el menú Alrededores (*Surroundings*) de la barra izquierda, N alterna entre el mediodía y la noche, W recorre los tipos de clima y M desactiva y activa el sonido.

- **Día y noche:** el sol sigue la hora, y la luna y las estrellas iluminan la noche. De noche se encienden los postes de luz, se iluminan las ventanas de los edificios, y una luz roja de advertencia parpadea en lo alto de cada elemento de más de 15 m de altura.

- **Clima (*Weather*):** despejado, nublado, lluvia, tormenta con relámpagos, nieve y niebla. La lluvia oscurece y moja el suelo, la nieve lo blanquea, y el viento inclina la lluvia y la nieve. Los sonidos ambientales siguen la hora y el clima.

- **Calidad (*Quality*):** Baja, Media y Alta equilibran detalle y velocidad. Media y Alta agregan oclusión ambiental y bloom, y Alta agrega antialiasing, luz indirecta y sombras más extensas.

- **Bloom y HDR:** las lámparas, las ventanas iluminadas, las llamas, el arco de soldadura y las alarmas son más brillantes que el suelo iluminado por el sol, por lo que resplandecen. Si la pantalla y el sistema tienen HDR activado, la opción Pantalla HDR (*HDR display*) envía la imagen en alto rango dinámico, de modo que estas luces pueden ser más brillantes que el blanco; si no, la opción aparece atenuada.

- **Logotipo de la empresa:** Elegir, en la fila Logotipo de la empresa, toma una imagen del logotipo de su empresa (PNG, JPEG o WebP, mejor con fondo transparente). Las personas realistas lo llevan entonces en la espalda y en el bolsillo del pecho de sus overoles, y cada tanque lo muestra en el lado de su envolvente que mira hacia fuera de la planta. Las casillas Overoles y Tanques desactivan cada lugar, Quitar retira el logotipo, y la ventana guarda una copia de la imagen entre sesiones.




![La misma planta y su área a las 21:00, con los postes de luz, las ventanas iluminadas y las luces de advertencia encendidas.](images/screens_3d/night.jpg)

*La misma planta y su área a las 21:00, con los postes de luz, las ventanas iluminadas y las luces de advertencia encendidas.*



#### Una planta viva

- **Flujo:** unos trazos recorren cada tubería en la dirección del flujo, a un ritmo que sigue la velocidad de la corriente.

- **Simulaciones dinámicas:** mientras se ejecuta una simulación dinámica, los valores en la planta (V) y la tarjeta del elemento seleccionado siguen la simulación.

- **Alarmas y errores:** cuando un indicador entra en alarma, parpadea en rojo junto con el objeto que mide, y un objeto con un error se pone naranja.

- **Fuego y vapor:** un horno echa humo por su chimenea y brilla en sus quemadores, una antorcha arde con llama y humo, y una torre de enfriamiento despide un penacho de vapor.

- **Sonido (*Sound*):** las bombas zumban, los compresores y los expansores silban, y los quemadores y las antorchas rugen. Usted oye los equipos que están cerca del centro de la vista.

#### Colorear la planta por una variable de proceso

Shift+V, o Colorear la planta por una variable de proceso (Colour the plant by a process variable) en el menú Capas (Layers), colorea cada línea por un valor de la corriente que transporta: temperatura, presión, fracción de vapor, caudal másico, velocidad, densidad, o la fracción molar o másica de un compuesto que usted elija. Cuando la planta se colorea por temperatura o presión, los equipos toman el color de sus condiciones de operación, que DWSIM lee de su primera corriente de salida. Con las otras variables, los equipos se atenúan detrás de las líneas, y una línea que no transporta una corriente queda gris.




![La planta coloreada por temperatura: las líneas y los equipos calientes son rojos, los fríos son azules, y el panel de la esquina inferior izquierda muestra la escala.](images/screens_3d/colour_temperature.jpg)

*La planta coloreada por temperatura: las líneas y los equipos calientes son rojos, los fríos son azules, y el panel de la esquina inferior izquierda muestra la escala.*



- **La escala:** la temperatura y la presión van del azul al rojo pasando por el gris, con el gris en 25 °C y 1 atm, para que distinga de un vistazo las líneas calientes de las frías y la presión del vacío. Las otras variables van de un azul claro a un azul oscuro. El caudal másico empieza en una escala logarítmica, porque los caudales de una planta a menudo abarcan varios órdenes de magnitud, y la casilla Log activa o desactiva esa escala para las otras variables que no pueden ser negativas.

- **El rango:** la escala va del valor más bajo al más alto de la planta. Si escribe una base o un tope en el panel, en las unidades del diagrama de flujo, la escala los mantiene, y Auto la devuelve al rango de la planta.

- **Leer un valor:** cuando pasa el ratón sobre una línea o un elemento, la tarjeta bajo el puntero añade su valor. El aislamiento se oculta mientras el modo está activo, para que vea el color de las líneas.

- **Simulaciones dinámicas:** mientras corre una simulación dinámica, los colores siguen los nuevos valores, y la velocidad es la de la tubería que dibuja la ventana.

- **Guardado y scripts:** DWSIM guarda el modo con la simulación, y la ventana lo vuelve a tomar al abrirse, también cuando graba un vuelo (flyby). En un script, Plant3D.Of(fs).Colour fija el modo (By, ByFraction, Range, Log y Off) y lee el valor que colorea cada línea (Values).




![Las líneas coloreadas por la fracción molar de etanol, con los equipos atenuados detrás de ellas.](images/screens_3d/colour_fraction.jpg)

*Las líneas coloreadas por la fracción molar de etanol, con los equipos atenuados detrás de ellas.*



#### Distancias entre los equipos

X, o Verificación de distancias entre los equipos en el menú Capas, verifica las distancias mínimas entre los equipos y entre los equipos y el área de la planta. DWSIM asigna a cada equipo una clase según su operación unitaria y su tamaño (horno, compresor, bomba, reactor, columna, recipiente, intercambiador de calor, aeroenfriador, tanque, almacenamiento a presión, antorcha, torre de enfriamiento y pipe rack), y también asigna una clase a cada objeto del área de la planta (edificio ocupado, otro edificio, vía y cerca). Una tabla de distancias típicas entre las clases, tomada de la práctica pública, indica a qué distancia deben estar unos de otros, medida de borde a borde en planta. Cuando dos de ellos están más cerca de lo que indica la tabla, una línea roja une sus puntos más próximos y muestra la distancia que hay y la que exige la tabla.




![La verificación de distancias mientras se arrastra una bomba: las líneas ámbar muestran los pares que quedarían demasiado cerca, y el panel lista los pares y permite editar la tabla.](images/screens_3d/spacing.jpg)

*La verificación de distancias mientras se arrastra una bomba: las líneas ámbar muestran los pares que quedarían demasiado cerca, y el panel lista los pares y permite editar la tabla.*



- **Mientras arrastra:** en el modo de edición, la ventana mide en cada fotograma los equipos que usted arrastra respecto a sus vecinos y dibuja en ámbar los pares que quedarían demasiado cerca. Cuando usted los suelta, DWSIM verifica de nuevo la planta, y su resultado es el que cuenta.

- **La tabla:** el panel de la parte inferior izquierda lista los pares (un clic los encuadra), define la distancia de un par de clases o le devuelve el valor predeterminado, y cambia la clase del equipo seleccionado o lo deja fuera de la verificación. Las distancias típicas son un punto de partida, y conviene reemplazarlas por las distancias de su empresa o de la norma del proyecto. En un script, Plant3D.Of(fs).Spacing define las distancias y las clases, verifica la planta, y exporta e importa la tabla como CSV.

- **Verificación del diagrama de flujo:** una vez que la planta se ha dispuesto en la ventana 3D, la Verificación del diagrama de flujo también lista los pares que están demasiado cerca.

#### Envolventes de mantenimiento, áreas de acopio y bases de grúa

Shift+X, o Envolventes de mantenimiento y bases de grúa en el menú Capas, muestra el espacio que necesita el mantenimiento de la planta. DWSIM reserva una envolvente para cada trabajo a partir de la plantilla y del tamaño del equipo: el haz de tubos de un intercambiador de carcasa y tubos sale por el lado del cabezal, los tubos de un aeroenfriador salen a lo largo de su longitud, el rotor y el motor de una bomba o de un compresor salen por el lado del accionamiento, y los internos de una columna y el catalizador de un reactor bajan a una zona de descarga a nivel del suelo. Los filtros reciben el espacio para retirar sus elementos, y las válvulas en líneas de 8 in o más reciben el espacio para izarlas. Una envolvente aparece en verde cuando está libre y en rojo cuando un equipo, una línea o un edificio del área de la planta está dentro de ella, y su etiqueta indica qué la obstruye. Las líneas del propio equipo no cuentan, porque se conectan a sus boquillas.




![La capa de mantenimiento: las envolventes de la bomba y del intercambiador, las áreas de acopio en ámbar y la base de grúa para el haz de tubos, con el recorrido del gancho desde la base hasta el izaje.](images/screens_3d/maintenance.jpg)

*La capa de mantenimiento: las envolventes de la bomba y del intercambiador, las áreas de acopio en ámbar y la base de grúa para el haz de tubos, con el recorrido del gancho desde la base hasta el izaje.*



- **Áreas de acopio:** DWSIM propone un área de acopio junto a cada grupo de equipos, lo bastante larga para que salga la pieza más grande del grupo, en el primer lado que esté libre. En el modo de edición, usted puede arrastrar un área de acopio a otro lugar, y DWSIM la mantiene allí.

- **Acceso:** un vehículo de 3 m de ancho tiene que llegar a cada zona de descarga, haz de tubos y área de acopio desde una vía del área de la planta, sin atravesar equipos, edificios, cercas ni muros. Cuando una vía cruza una cerca, ese cruce es su portón. Si el área de la planta no tiene vías, el vehículo llega desde el borde de la planta. Los lugares a los que un vehículo no llega se vuelven rojos.

- **Bases de grúa:** cada izaje pesado (un haz de tubos, el rotor de un compresor, los internos de una columna o el catalizador de un reactor) recibe una base de grúa de 8 por 8 m en terreno libre, dentro del radio de trabajo de la grúa (20 m por defecto) y con acceso desde una vía. La línea azul muestra el recorrido del gancho: sube desde la base, pasa a la altura del objeto más alto entre la base y el izaje más 3 m de holgura, y baja hasta el izaje. Un izaje se vuelve rojo cuando hay algo encima de él, cuando ese recorrido es más alto que el gancho más alto de la grúa (40 m por defecto) o cuando la base está fuera del radio de trabajo. En el modo de edición, usted puede arrastrar una base a otro lugar. DWSIM no verifica la capacidad de la grúa, porque no conoce los pesos de los equipos.

- **El panel:** el panel de la parte inferior izquierda lista primero los lugares que necesitan espacio o acceso. Cuando usted elige una envolvente, Otro lado la gira al otro lado de su equipo, y Dejar fuera la quita de la planta cuando el equipo de trabajo hace esa tarea de otra forma. La lista que está junto a ellos recupera una envolvente que usted dejó fuera, y debajo se definen el radio de trabajo y el gancho más alto de la grúa.

- **Scripts y el asistente:** Plant3D.Of(fs).Maintenance lista las envolventes, las áreas de acopio, el acceso y las bases de grúa, y permite girarlas, dejarlas fuera y ubicarlas. El asistente de IA lee y cambia lo mismo con sus herramientas spacing, maintenance y maintenance_edit.

- **El área de la planta propia de la ventana:** mientras la ventana dibuja un área de la planta propia (la cerca, la vía, la sala de control y los vehículos) porque usted no adoptó una, DWSIM la tiene en cuenta en las áreas de acopio, el acceso y las bases de grúa, como tiene en cuenta un área de la planta que usted adoptó.

#### Medición y caja de corte

Shift+M, o Medir entre dos puntos de la planta en el menú Capas, mide sobre la planta. Haga clic donde empieza la medida y donde termina: cada clic pone un punto sobre la superficie que está bajo el puntero (un equipo, una línea, una estructura o un edificio del área de la planta, o el suelo donde no hay nada más). La ventana dibuja la distancia con sus tramos horizontal y vertical, y el panel de la parte inferior izquierda da los dos puntos en el sistema de coordenadas de la planta, la distancia, su parte horizontal con sus partes este y norte, y la diferencia de altura. Un tercer clic inicia una nueva medida, y Esc o un clic derecho terminan la medición.




![Una medida entre una plataforma de válvula y un controlador de nivel: la distancia, sus tramos horizontal y vertical, y los dos puntos en el panel.](images/screens_3d/measure.jpg)

*Una medida entre una plataforma de válvula y un controlador de nivel: la distancia, sus tramos horizontal y vertical, y los dos puntos en el panel.*



Shift+S, o Caja de corte en el menú Capas, corta la planta con una caja, para que usted pueda ver el interior de una unidad, un nivel de una estructura o las tuberías detrás de un recipiente. La caja empieza alrededor de toda la planta, y el panel mueve cada una de sus seis caras. Ajustar a la selección la coloca alrededor de los equipos seleccionados, 2 m más allá de ellos, y Planta entera la devuelve alrededor de la planta. La ventana corta las piezas en la tarjeta gráfica y pinta su interior en naranja, para que un recipiente o una tubería cortados se vean macizos. Las etiquetas y las piezas con materiales propios, como el vidrio y las personas, solo se muestran mientras están dentro de la caja, y las nubes de puntos usan la misma caja como corte. Mientras la caja está activa, una medida solo cae sobre lo que la caja muestra, y la caja sigue los cambios de la planta hasta que usted la desactiva.




![La planta cortada a 2.5 m por la caja de corte: los recipientes y las tuberías muestran su interior en naranja.](images/screens_3d/section.jpg)

*La planta cortada a 2.5 m por la caja de corte: los recipientes y las tuberías muestran su interior en naranja.*



#### Exportación de la planta

Exportar la planta, en la barra inferior, escribe la planta en un archivo para otros programas o para personas que no tienen DWSIM. Por defecto, el archivo se guarda junto a la simulación, y usted elige uno de tres formatos:

- **Modelo 3D (glTF, .glb):** la planta tal como se dibuja, con sus equipos, líneas, rack de tuberías, aislamiento, modelo de la planta, estructuras y área de la planta. Cada equipo y cada línea es un nodo con el nombre de su tag, y lleva su tipo y los valores de su tarjeta como extras de glTF. Blender, los visores web, los motores de juegos y PowerPoint lo leen.

- **Modelo IFC 4 (.ifc):** cada equipo y cada línea se convierte en un elemento IFC de su tipo (una bomba, un compresor, un intercambiador de calor, un tanque, una válvula o un segmento de tubería, y si no, un proxy), con sus triángulos en metros en el sistema de coordenadas de la planta, sus colores y un conjunto de propiedades llamado DWSIM con su tag, su tipo y los valores de su tarjeta. El rack de tuberías, las estructuras y los edificios del área de la planta se exportan como proxies. Navisworks, Revit, BIMcollab y otros visores IFC lo abren.

- **Página web para cualquier navegador (.html):** un solo archivo con la planta dentro y un pequeño visor propio, que se abre en cualquier navegador sin DWSIM y sin red. Arrastre para girar la planta, arrastre con el botón derecho para moverla y use la rueda para el zoom. Un clic en un equipo muestra su tarjeta.




![La página web exportada en un navegador: un clic en V-200 muestra su tarjeta.](images/screens_3d/web_page.jpg)

*La página web exportada en un navegador: un clic en V-200 muestra su tarjeta.*



En un script, Plant3D.Of(fs).Export(path) escribe los mismos archivos sin abrir la ventana, según la extensión de la ruta, y el asistente de IA lo hace con su herramienta dwsim_3d_export.

Los árboles, los vehículos y las personas alrededor de la planta quedan fuera del GLB y de la página web, porque hacen los archivos varias veces más grandes. Si los quiere, marque **Incluir los árboles, los vehículos y las personas alrededor de la planta** en el cuadro de diálogo de guardar. El menú CAD del diagrama de flujo tiene la misma exportación en **Exportar planta 3D (GLB, IFC, página web)**, y su cuadro de diálogo de guardar ofrece cada formato con o sin los alrededores. DWSIM escribe el archivo en segundo plano y avisa en el registro cuando está listo.

#### Secuencia de construcción (4D)

Shift+C, o **Secuencia de construcción (4D)** en el menú Capas, muestra la planta en una fecha de su construcción. DWSIM propone la secuencia en seis etapas a lo largo del período de construcción, que es el período del análisis tecnoeconómico (TEA) cuando el diagrama de flujo tiene uno, y si no, 24 meses.

- **Preparación del terreno y cimentaciones:** desde el inicio hasta el 20 % del período: el área de la planta, sus edificios y sus elementos decorativos.

- **Estructuras metálicas y racks de tuberías:** del 12 % al 40 %: los racks de tuberías y las estructuras de acceso.

- **Montaje de los equipos:** del 30 % al 62 %: los equipos uno tras otro, primero los más grandes.

- **Tuberías e instrumentos:** del 45 % al 82 %: las líneas después de los equipos que unen, y luego las válvulas de control y los instrumentos.

- **Aislamiento y pintura:** del 72 % al 92 %: el aislamiento.

- **Puesta en marcha:** del 90 % hasta el final.

El control deslizante del panel elige el día, y **Reproducir** lo hace avanzar a una semana, un mes o tres meses por segundo. Un elemento terminado se muestra como de costumbre, un equipo en construcción tiene una caja naranja translúcida a su alrededor, una línea en construcción es naranja, y un elemento que todavía no ha empezado está oculto. El panel muestra la fecha, la etapa, la fracción de los equipos y las líneas terminados y, cuando el diagrama de flujo tiene un análisis TEA, el costo a la fecha. El costo reparte el precio de compra de cada equipo entre sus días, y el resto del capital entre las demás etapas según su duración. La tabla del panel cambia la etapa, el inicio y la duración de un elemento, y **Volver a las fechas de DWSIM** y **Reiniciar la secuencia** devuelven a DWSIM un elemento o toda la secuencia; cada cambio es un paso de deshacer. El inicio y la duración de la construcción están en la parte superior del panel.




![La planta de separación en dos etapas el primer día de su segundo año de construcción: V-200 se está montando y tres líneas se están tendiendo.](images/screens_3d/construction.jpg)

*La planta de separación en dos etapas el primer día de su segundo año de construcción: V-200 se está montando y tres líneas se están tendiendo.*



En un script, Plant3D.Of(fs).Construction da el plan con sus fechas y su costo, y cambia el inicio, la duración, una etapa o un elemento; el asistente de IA hace lo mismo con sus herramientas de construcción.

#### Realidad virtual

Usted puede recorrer la planta como el operador de campo con un visor de RV para PC, como un Meta Quest con Link o Air Link, un Valve Index, un HTC Vive o un visor Windows Mixed Reality. Primero inicie el runtime OpenXR del visor (SteamVR o la aplicación Meta Quest Link) y configúrelo como el activo. Luego elija **CAD \> Recorrer la planta en RV (DWSIM 3D)** en DWSIM. Si la ventana 3D ya está abierta para el diagrama de flujo, DWSIM la cierra y la vuelve a abrir en RV, porque el visor se inicia junto con la ventana. Usted empieza en la puerta de la sala de control, como lo hace el operador de campo en la pantalla, y el equipo de protección se abre en la tableta. Los controles reemplazan a las teclas:

- **Palanca izquierda:** camina hacia donde usted mira, y corre cuando usted la presiona.

- **Palanca derecha:** lo gira 30 grados a la izquierda o a la derecha. Cuando usted la empuja hacia adelante, apunta un arco de teletransporte, y usted salta a su extremo cuando la suelta.

- **Gatillo derecho:** apunta a un elemento y muestra su tarjeta sobre su muñeca izquierda.

- **A:** usa lo que está cerca: toma una válvula, lee un indicador, y sube o baja de una escalera marinera.

- **B:** suelta una válvula o cierra el panel que está abierto.

- **X:** abre la radio.

- **Y o el botón de menú:** muestra u oculta la tableta en su mano izquierda.

Mientras usted sostiene una válvula, la palanca derecha la abre y la cierra. Cuando usted lee un indicador, aparece un teclado numérico en la tableta, y usted escribe la lectura con el puntero derecho y el gatillo. La tableta lleva los paneles de la ventana, así que la radio, el equipo de protección y los menús funcionan en RV de la misma manera que en la pantalla. En RV, la ventana usa como máximo la calidad media, para que el visor mantenga su tasa de fotogramas. Si el visor no se inicia, la ventana indica el motivo y se queda en la pantalla.




![El operador de campo en RV junto a V-200, con la tarjeta del recipiente sobre la muñeca izquierda.](images/screens_3d/vr.jpg)

*El operador de campo en RV junto a V-200, con la tarjeta del recipiente sobre la muñeca izquierda.*



#### Sala de control, rondas y mantenimiento

Usted puede construir una sala de control a partir de la categoría Edificios (*Buildings*) del menú Área de la planta (*Site*) (consulte Construcción del área de la planta, más abajo). De vez en cuando, un operador o un ingeniero sale de ella, visita de dos a cuatro unidades (primero las que están en alarma), se detiene en cada una para escribir una nota sobre su alarma, su error o sus valores principales, y regresa. También salen cuadrillas de mantenimiento, ponen conos y cinta alrededor de una unidad, y sueldan, amolan, martillan o ajustan pernos allí durante un rato, con chispas y sonidos, y una segunda persona hace guardia de incendio mientras el soldador trabaja. K, o la última fila del menú Área de la planta, muestra el panel con las últimas notas y trabajos.

Las personas tienen todos los tonos de piel y usan el equipo de protección que su trabajo requiere: todos usan casco (blanco para los ingenieros), gafas de seguridad, guantes y chaleco de alta visibilidad, el soldador agrega una máscara de soldar y un delantal de cuero, quien amola agrega un protector facial, y quien amola o martilla agrega protectores auditivos.

Las personas de las rondas son el equipo de la planta, que DWSIM guarda con el diagrama de flujo. Un diagrama de flujo empieza con cuatro personas, Carlos Lima, Ana Ribeiro, Daniel Wagner y Nicolas Spogis, una por cada personaje realista, y el panel de rondas (K) las lista. Allí puede cambiar el nombre de una persona, su función (operador, mecánico o ingeniero), su personaje y el color de su overol, agregar una persona o quitarla. Una persona que está fuera no vuelve a salir hasta que regresa.

La fila Inspección del panel envía a una persona a una inspección de todas las unidades o de las seleccionadas. La persona las visita en el orden del camino, escribe una nota en cada una y, al volver, envía a DWSIM el informe: la nota, el estado y los valores de cada unidad, el tiempo y la distancia recorrida. DWSIM guarda los últimos 50 informes con el diagrama de flujo. La FluentAPI hace lo mismo con Plant3D.Of(flowsheet).Crew: Inspect recorre la inspección en la ventana abierta y espera el informe, o la calcula de inmediato cuando la ventana no está abierta, y Reports lee los informes. El DWSIM Assistant tiene las herramientas dwsim_3d_crew, dwsim_3d_crew_edit, dwsim_3d_crew_inspect y dwsim_3d_crew_inspections.

#### Dentro de la sala de control

La sala de control del sitio tiene un interior al que se puede entrar y desde el cual se puede trabajar. Su edificio tiene la sala principal, una sala de equipos con los racks de servidores y los gabinetes de PLC, una despensa, dos baños y un pasillo que los une. La sala principal tiene los puestos de los operadores a lo largo de tres paredes y deja libre su centro, como las salas de control de las plantas con varias unidades. La cuarta pared tiene la puerta, el reloj y las pantallas de las cámaras de seguridad, y una franja de ventanas altas mira hacia la planta por encima de los puestos.




![La sala de control del sitio, con la planta a su lado.](images/screens_3d/room_building.jpg)

*La sala de control del sitio, con la planta a su lado.*



**Entrar y sentarse:** Entrar en la sala de control y Sentarse en su puesto, en el menú Sala de control (*Control room*) de la barra inferior, llevan a la persona del modo de caminata a la entrada del edificio o al puesto libre. Cuando usted entra, la puerta se abre, la cámara ve solamente el interior y la sala tiene su propia luz. En el puesto libre, E hace que se siente y la vista pasa a los ojos del operador. El botón derecho del ratón gira la cabeza, y E o Esc hacen que se levante de nuevo.

**Los monitores:** cada puesto responde por un área de la planta. DWSIM divide las operaciones unitarias, en el orden en que el material pasa por ellas, en tantas áreas como puestos hay, y los puestos que sobran vigilan todo el diagrama de flujo. En un puesto de cuatro monitores, dos muestran el área del puesto, uno todo el diagrama de flujo y uno las tendencias del área, tal como las dibuja DWSIM. Un clic en un monitor lo acerca: entonces un clic selecciona el objeto que está bajo el puntero, un doble clic abre su editor en DWSIM, arrastrar desplaza la vista, la rueda hace zoom, Inicio vuelve a encuadrar la pantalla y Esc regresa al puesto. La ventana le pide a DWSIM solamente los monitores que ve la cámara, con el tamaño que ocupan en la pantalla.




![La sala principal de la sala de control, con los operadores en sus puestos y el supervisor del turno.](images/screens_3d/room_main.jpg)

*La sala principal de la sala de control, con los operadores en sus puestos y el supervisor del turno.*



**Las cámaras de seguridad:** las pantallas de la pared frontal muestran los objetos Cámara de seguridad (*Security Camera*) del sitio (una cámara en un poste de 6 m, en la categoría Seguridad del menú Área de la planta). Cuando el sitio no tiene ninguna, la ventana pone una cámara junto a cada área de los puestos, mirándola. Cuando hay más cámaras que pantallas, la última pantalla muestra cuatro de ellas a la vez, y el nombre de cada cámara y la hora van sobre su imagen.




![Las pantallas de las cámaras de seguridad en la pared frontal de la sala principal.](images/screens_3d/room_cameras.jpg)

*Las pantallas de las cámaras de seguridad en la pared frontal de la sala principal.*



**La disposición:** Disposición de la sala de control, en el menú Sala de control, define el número de puestos (de 1 a 12), la unidad de la placa de cada puesto, el número de monitores de cada puesto (de 2 a 4) y la cuadrícula de las pantallas de cámaras. Aplicar guarda la disposición en el diagrama de flujo, y el edificio cambia de tamaño según ella.




![La disposición de la sala de control, desde el menú Sala de control.](images/screens_3d/room_arrangement.jpg)

*La disposición de la sala de control, desde el menú Sala de control.*



**Tamaños y personas:** los tamaños siguen valores de referencia ergonómicos. La sala principal tiene al menos 9 m² por cada puesto, los puestos miden 0.74 m de alto, y los monitores están a unos 0.88 m de los ojos de una persona sentada. En una pila de 2 x 2, la fila superior se inclina hacia los ojos, y un puesto de dos o tres monitores los mantiene todos por debajo de la línea de visión. Los operadores están sentados en los puestos, alguien está de pie junto a la cafetera, y el supervisor del turno camina detrás de los puestos. Dentro de la sala de control las personas son siempre las realistas, sea cual sea el estilo de la ventana. De noche, las luces de las salas bajan un poco.

#### Recorrido de la planta

F2, o el caminante de la barra inferior, coloca a una persona en la planta, vista desde atrás: W, A, S y D (o las flechas) caminan, Shift corre, el botón derecho del mouse gira la vista, la rueda acerca la cámara, y Esc sale. Los equipos, los objetos del área de la planta a nivel del suelo y las cercas obstruyen el paso, mientras que las tuberías del rack pasan por encima. La persona sale por la puerta de la sala de control, y cuando hay una pared detrás de ella, la cámara se acerca.

El modo de caminata es el operador de campo del simulador de entrenamiento de operadores (OTS, *Operator Training Simulator*): con él, un alumno gira las válvulas y lee los diales de la planta, habla con la sala de control por radio y usa equipo de protección. La fila Estación de campo (*Field station*) del panel Configuración permite que la ventana 3D de un operador de campo en otra computadora se conecte a la simulación. La sección sobre el simulador de entrenamiento de operadores lo describe todo.

#### Videos de sobrevuelo

B, o el dron de la barra inferior, inicia un sobrevuelo: la cámara comienza con toda la planta, vuela hasta cada unidad en el orden en que el material pasa por ellas (desde las alimentaciones hasta los productos), gira a su alrededor mientras una tarjeta muestra su etiqueta, su tipo y sus valores principales, y termina de nuevo con toda la planta. B o Esc lo detienen. Parada del sobrevuelo (*Flyby stop*), en el panel Configuración (*Settings*), define cuántos segundos permanece la cámara en cada unidad, para que se puedan leer las tarjetas.

CAD \> Grabar video de sobrevuelo 3D (*CAD Tools \> Record 3D Flyby Video*) graba el sobrevuelo a 1920 x 1080 y lo guarda junto a la simulación. Si ffmpeg está instalado y en el path, el video es un archivo MP4; si no, es un archivo AVI.

#### Construcción del área de la planta

U, o el icono Área de la planta (*Site*) de la barra izquierda, abre el menú Área de la planta, al estilo de un juego de construcción de ciudades, para el área alrededor de la planta, y el área se construye en modo de edición. Las categorías son Edificios (*Buildings*), Calles y pavimento (*Roads and paving*), Cercas y barreras (*Fences and barriers*), Naturaleza (*Nature*), Vehículos (*Vehicles*), Seguridad (*Safety*) y Utilidades (*Utilities*), con 60 tipos de objetos en total, desde una sala de control, un almacén y una subestación eléctrica hasta calles, estacionamientos, cercas, árboles, rocas, hidrantes, duchas de seguridad, postes de luz, tanques y un aerogenerador. Otras dos categorías contienen sus propios objetos y los pinceles de terreno. Cuando el mouse pasa sobre una categoría, sus mosaicos se abren junto al menú, cada uno con una imagen del objeto, su nombre y su costo estimado.

- **Colocar:** cuando usted hace clic en un mosaico, un fantasma del objeto sigue al mouse en una cuadrícula de 1 m. El fantasma es verde donde el objeto cabe y rojo donde quedaría sobre los equipos o sobre otro objeto. R lo gira, V muestra su siguiente aspecto (los árboles, las rocas y muchos edificios vienen en varios aspectos), y un clic lo construye.

- **Líneas (*Lines*):** las calles, los senderos, las cercas, los muros, los setos y las hileras de árboles se dibujan arrastrando, o haciendo clic en sus puntos y terminando con un doble clic o Enter. Shift limita la línea a pasos de 45 grados.

- **Áreas (*Areas*):** el pavimento, la grava, el césped, los bosques, los estacionamientos y los diques de contención de tanques se dibujan como un rectángulo arrastrando, o como un contorno haciendo clic en sus esquinas.

- **Modificar:** arrastre un objeto construido para moverlo; T lo gira, Supr lo demuele y Ctrl+Z deshace cada paso. Demoler (*Demolish*), en el menú Área de la planta, es una topadora que quita aquello en lo que usted hace clic, o todo lo que toca un rectángulo arrastrado, y no afecta a los equipos.

- **El área automática:** hasta que usted abre por primera vez una categoría del menú Área de la planta, la ventana dibuja por sí sola una cerca, una calle, autos y bosques alrededor de la planta. Cuando usted abre una, estos elementos se convierten en objetos que puede mover o demoler como cualquier cosa que construya.

- **Los ejemplos:** los ejemplos que vienen con DWSIM, y muchos casos de la Biblioteca de casos (*Case Library*), ya tienen un área construida alrededor de la planta, con una sala de control, un edificio administrativo, un taller, una subestación, una portería, un estacionamiento y bosques, de modo que se abren en la ventana 3D como una planta completa.

Los objetos surgen del suelo con polvo cuando se construyen y se hunden cuando se demuelen, con sonidos que siguen la opción de sonido. El área de la planta se guarda en el archivo de la simulación.




![El menú Área de la planta (<em>Site</em>) con la categoría Edificios (<em>Buildings</em>) abierta. La fila Presupuesto del área de la planta (<em>Site budget</em>) da el costo del área hasta el momento.](images/screens_3d/site_menu.png)

*El menú Área de la planta (<em>Site</em>) con la categoría Edificios (<em>Buildings</em>) abierta. La fila Presupuesto del área de la planta (<em>Site budget</em>) da el costo del área hasta el momento.*



#### Terreno

Terreno (*Terrain*), la última categoría del menú Área de la planta, da forma al suelo con pinceles de tres tamaños: Elevar (*Raise*), Inferior (*Lower*), Nivelar (*Level*) (a la altura donde usted presiona), Suavizar (*Smooth*), Estanque (*Pond*) (que excava una cuenca y la llena de agua) y Drenar (*Drain*). Mantenga presionado el botón izquierdo y muévase sobre el suelo. La plataforma de la planta (los equipos, la losa de concreto y la grava a su alrededor) permanece plana, y el anillo del pincel se pone rojo sobre ella. El suelo pasa de césped a tierra desnuda en las pendientes pronunciadas, y los edificios, árboles, calles y cercas siguen el suelo donde están.




![Un área construida alrededor de la planta: una sala de control, un edificio administrativo, una calle de acceso, un estacionamiento, un estanque y bosques.](images/screens_3d/site.jpg)

*Un área construida alrededor de la planta: una sala de control, un edificio administrativo, una calle de acceso, un estacionamiento, un estanque y bosques.*



#### Sus propios objetos

La categoría Mis objetos (*My objects*) del menú Área de la planta (*Site*) contiene los modelos 3D que usted mismo incorpora, como árboles, vehículos o edificios comprados en una tienda de modelos. Su mosaico Importar... (*Import...*) lee un archivo en los mismos formatos que el modelo de la planta: glTF, GLB, FBX, OBJ, STL, PLY, 3D DWF e IFC, y STEP, IGES, Rhino y FreeCAD mediante SolidCraft. DWSIM apoya el modelo sobre su base, deduce su unidad a partir de su tamaño cuando el archivo no la indica, y lo guarda en una biblioteca en su carpeta de datos de usuario, con una imagen para su mosaico. El nombre del archivo le da al objeto su nombre y una categoría: un árbol es naturaleza, un camión es un vehículo, y cualquier otra cosa es utilidades.

Cuando un objeto está en la biblioteca, usted lo coloca, gira, mueve y demuele como los demás, y también aparece entre los objetos de su categoría. Un clic derecho en su mosaico abre un panel donde usted cambia su nombre, su categoría, su costo y su altura, o lo quita de la biblioteca; el modelo se escala a la nueva altura por igual en todas las direcciones. La categoría decide a qué línea del presupuesto, y del Análisis tecnoeconómico (*Techno-Economic Analysis*), va el costo, y el costo permanece en cero hasta que usted le asigna uno.

La simulación guarda solo el nombre, el tamaño, el costo y una huella digital de cada objeto que usa, y nunca el modelo, porque la licencia de un modelo comprado rara vez permite redistribuirlo. Cuando la simulación se abre en una computadora cuya biblioteca no tiene el objeto, la ventana dibuja una caja transparente de su tamaño con un signo de interrogación, y el presupuesto igualmente lo cuenta.

Un modelo detallado puede tener millones de triángulos. Cuando un objeto se ve pequeño en la pantalla, la ventana dibuja su imagen en su lugar, de modo que un bosque de esos árboles cuesta poco visto de lejos. Visto de cerca, muchas copias de un modelo pesado igualmente hacen más lenta la ventana, y el mensaje de la importación lo advierte cuando un modelo tiene más de 300 000 triángulos.




![La categoría Mis objetos (<em>My objects</em>) del menú Área de la planta (<em>Site</em>), con el mosaico Importar... (<em>Import...</em>) y un árbol importado.](images/screens_3d/site_my_objects.png)

*La categoría Mis objetos (<em>My objects</em>) del menú Área de la planta (<em>Site</em>), con el mosaico Importar... (<em>Import...</em>) y un árbol importado.*



#### Presupuesto del área de la planta, TEA y LCA

Cada tipo de objeto tiene un costo estimado (por unidad, por metro o por metro cuadrado) en dólares estadounidenses de 2026, que se muestra en su mosaico antes de construirlo. La fila Presupuesto del área de la planta (*Site budget*) del menú Área de la planta (*Site*) muestra el costo de toda el área, y un clic en ella abre un panel con la cantidad y el costo de cada categoría, el movimiento de tierra (el volumen de suelo que movieron los pinceles de terreno), y el CO2 incorporado en el concreto, el acero y el asfalto del área y en el diésel del movimiento de tierra. Estas son estimaciones aproximadas para la planificación, y no reemplazan una cotización.

DWSIM guarda un resumen del área de la planta en la simulación, y dos herramientas de DWSIM Plus (Patreon) pueden usarlo:

- **Análisis tecnoeconómico (*Techno-Economic Analysis*):** una opción en la pestaña Costo de capital (*Capital cost*) toma del área de la planta los Auxiliary Buildings (los edificios del área), la Site Preparation (calles, pavimento, cercas, naturaleza y movimiento de tierra) y un rubro Site Facilities (seguridad, utilidades y vehículos), llevados a la fecha, la ubicación y la moneda del caso, en lugar de porcentajes del costo de los equipos comprados. La columna Porcentaje de (*Percentage of*) muestra 3D site en estas líneas, y si se desactiva la opción, vuelven los porcentajes.

- **Evaluación del ciclo de vida (*Life Cycle Assessment*):** una opción agrega la construcción del área de la planta al inventario como el concreto, el acero, el asfalto y el diésel del movimiento de tierra que requiere, distribuidos a lo largo de una vida útil del área que usted define (20 años de forma predeterminada).

Ambas opciones están desactivadas de forma predeterminada, y solo están disponibles cuando la simulación tiene un área construida en la ventana 3D.




![La pestaña Costo de capital (<em>Capital cost</em>) del Análisis tecnoeconómico (<em>Techno-Economic Analysis</em>) con la opción activada: Site Preparation, Auxiliary Buildings y Site Facilities provienen del área construida en la ventana 3D.](images/screens_3d/tea_site.png)

*La pestaña Costo de capital (<em>Capital cost</em>) del Análisis tecnoeconómico (<em>Techno-Economic Analysis</em>) con la opción activada: Site Preparation, Auxiliary Buildings y Site Facilities provienen del área construida en la ventana 3D.*



#### Plataformas, escaleras marineras y escaleras

DWSIM dibuja el acceso que los operadores usan para llegar a los equipos de la planta. Un recipiente vertical de más de 8 m de altura recibe un anillo de plataforma cada 6 m, con pasamanos, barandilla intermedia y rodapié, y una escalera marinera con jaula desde el nivel del suelo. Cuando el volante de una válvula manual está a más de 1.83 m sobre el nivel del suelo y ninguna plataforma lo alcanza, DWSIM agrega una plataforma debajo del volante, con el volante a 300 mm dentro de su borde. El acceso es una escalera cuando la válvula regula el flujo (una válvula de globo o una válvula angular), porque se maniobra con frecuencia, y una escalera marinera para las demás válvulas, con jaula a partir de 3 m (ISO 14122).

Cuando el volante o la palanca está sobre el cabezal de un recipiente que tiene anillos, la plataforma se apoya en el recipiente y se extiende sobre su anillo más alto, donde comienza una escalera marinera corta. El operador sube por la escalera marinera con jaula del recipiente hasta ese anillo y luego por la escalera corta, de modo que un solo tramo no sube más de 10 m (ISO 14122-4).




![El operador del modo de caminata subiendo la escalera marinera con jaula de una columna, con los anillos de plataforma encima.](images/screens_3d/access_climb.jpg)

*El operador del modo de caminata subiendo la escalera marinera con jaula de una columna, con los anillos de plataforma encima.*



**Ascenso:** en el modo de caminata, E al pie de una escalera marinera o sobre una plataforma toma la escalera. W sube a 0.45 m/s y S baja, el ascenso se detiene en cada plataforma, y E permite bajarse allí o al pie. El operador sube y baja por las escaleras y camina sobre los anillos y las plataformas, y la barandilla lo detiene excepto donde llega una escalera marinera o una escalera. Una válvula o un manómetro está al alcance entre 0.6 m por debajo de los pies y 2.4 m por encima de ellos.

**Dibujo de su propio acceso:** cuando importa un modelo de planta o construye uno, la categoría Acceso (*Access*) del menú Área de la planta (*Site*) tiene las herramientas para sus plataformas. Plataforma (*Platform*) dibuja una plataforma como un contorno: haga clic en sus esquinas y termine con un doble clic o con Enter. PgUp y PgDn cambian su altura, un clic sobre el modelo toma la altura del punto en que hace clic, y un clic sobre un volante coloca la plataforma a la altura que lo alcanza. Escalera marinera (*Ladder*) coloca una escalera marinera en el borde de una plataforma, hasta el piso que está debajo, con jaula a partir de 3 m. Escalera (*Stairway*) coloca una escalera en un borde, y \[ y \] cambian su pendiente de 30 a 45 grados. Editar (*Edit*) cambia la protección, el nombre, la altura o la jaula de un elemento, o lo elimina. En un modelo importado, las plataformas son solo datos sobre su estructura de acero: dan el piso, el ascenso y el estudio, y un contorno las muestra mientras usted edita.




![Una plataforma dibujada como un contorno con la herramienta Plataforma de la categoría Acceso.](images/screens_3d/access_platform.jpg)

*Una plataforma dibujada como un contorno con la herramienta Plataforma de la categoría Acceso.*



**Propuestas y reconocimiento:** cuando el diagrama de flujo tiene un modelo importado o un acceso del usuario, DWSIM no agrega plataformas por sí mismo. Propuestas (*Proposals*) enumera las válvulas que un acceso todavía no alcanza, con una plataforma para cada una, y usted acepta o descarta cada propuesta. Buscar en el modelo (*Find in the model*) lee el modelo importado y los planos de las nubes de puntos y encuentra las plataformas (placas planas a más de 0.5 m de altura con más de 1 m²), las escaleras marineras (pares de rieles con peldaños, y sus jaulas) y las escaleras (largueros con escalones). Usted conserva o descarta lo que encuentra. Las clases de un archivo IFC y los nombres de un árbol E3D ayudan cuando la forma sola no decide.




![Las plataformas que DWSIM propone en las válvulas que un acceso no alcanza.](images/screens_3d/access_proposals.jpg)

*Las plataformas que DWSIM propone en las válvulas que un acceso no alcanza.*



**Guardado con el diagrama de flujo:** el acceso del usuario se guarda en el diagrama de flujo con el origen de cada elemento: dibujado por el usuario, aceptado de una propuesta, encontrado en el modelo importado o encontrado en una nube de puntos. El estudio de trabajo en altura del PrHA lee todo esto, junto con el acceso que DWSIM dibuja.

#### El sistema de alivio

La categoría Alivio (*Relief*) del menú Área de la planta dibuja el sistema de alivio que necesita la planta, a partir de un tamizado según API 520 y API 521. Cada recipiente, tambor, columna y tanque presurizado recibe una válvula de alivio de presión calibrada a su presión de diseño, que es la mayor entre la presión de operación más 10 % y más 1.7 bar (manométrica), a menos que usted escriba una. Su carga es la mayor entre el fuego, a partir del área mojada hasta 7.6 m sobre el nivel del suelo, y la salida bloqueada del vapor, y su orificio es la letra API 526 que pide API 520. Un fluido que arde o envenena va a la antorcha, y el agua, el nitrógeno, el oxígeno, el argón, el dióxido de carbono, el helio y el aire van a la atmósfera. Un tanque atmosférico respira a través de válvulas de presión y vacío (API 2000), por lo que no recibe una válvula de alivio.

**El panel:** Sistema de alivio (*Relief system*) abre el panel. Tiene el interruptor que dibuja el sistema en la planta, una oración con la antorcha, los rangos del tipo de antorcha, y una fila para cada válvula con su equipo, su presión de calibración (escriba la suya allí), su carga, el caso que gobierna, su orificio y adónde alivia. Una válvula se puede dejar fuera.




![El panel del sistema de alivio, con las válvulas de la planta y la antorcha que necesitan.](images/screens_3d/relief_panel.png)

*El panel del sistema de alivio, con las válvulas de la planta y la antorcha que necesitan.*



**En la planta:** cada válvula se apoya en un tubo ascendente sobre su equipo, con su palanca de levantamiento, para que el acceso de la planta la alcance. Los ramales descienden 1 en 100 hacia el colector, y el colector corre sobre el puente de tuberías y desciende 1 en 500 hacia el tambor separador, 15 m antes de la antorcha. Una antorcha de piso cerrada recibe hasta 50 t/h, una antorcha elevada hasta 500 t/h, y por encima de eso una antorcha elevada con un tambor separador mayor y un tambor de sello. Puede cambiar estos rangos en el panel. DWSIM coloca la antorcha en el lado de la planta opuesto a la sala de control, a la distancia que mantiene 1.58 kW/m² sobre el equipo más cercano, y Mover la antorcha (*Move the flare*) la coloca donde usted hace clic. Una válvula que alivia a la atmósfera recibe un venteo que termina 3 m por encima de las plataformas situadas a menos de 15 m de ella.




![Las válvulas de alivio en los separadores, el colector hacia el tambor separador y la antorcha elevada.](images/screens_3d/relief_plant.jpg)

*Las válvulas de alivio en los separadores, el colector hacia el tambor separador y la antorcha elevada.*



**La red de antorcha:** con la Red de tuberías (*Pipe Network*) de DWSIM Premium+, Construir la red de antorcha en el diagrama de flujo (*Build the flare network in the flowsheet*) convierte el sistema en una red que el diagrama de flujo calcula (RELIEF-NET). La red tiene un dispositivo de alivio para cada válvula, los ramales y el colector con las longitudes y los desniveles de sus recorridos en la planta, el tambor separador, la línea hacia la antorcha, la chimenea y la punta. Cada válvula alivia su carga gobernante al mismo tiempo, por lo que la red verifica de forma conservadora las contrapresiones del colector, y sus Escenarios de alivio (*Relief Scenarios*) dividen las cargas por contingencia. Para construirla de nuevo, elimine primero la red. Sin Premium+, el panel muestra solo el tamizado.

#### El drenaje

La categoría Drenaje (*Drainage*) del menú Área de la planta dibuja el drenaje de la planta. Una válvula de drenaje manual se coloca en el fondo de cada recipiente, columna y tanque, en la carcasa de cada bomba y en los puntos bajos de las líneas de líquido. Cuando un drenaje recibe un fluido que arde o envenena, va al drenaje cerrado: un colector enterrado hasta el tambor del drenaje cerrado, cuya bomba envía el líquido al tanque de slop. Cuando recibe agua o un fluido inerte, va a un embudo del drenaje de agua aceitosa, que corre hasta el separador de agua y aceite. Un drenaje peligroso de más de 10 barg recibe dos válvulas en serie.

**Aguas pluviales:** el área de proceso pavimentada, 3 m alrededor de los equipos, tiene un borde, y su lluvia corre a través de una caja colectora por cada 400 m² hasta el separador. El caudal sigue el método racional, Q = C i A, con 120 mm/h y C = 0.9 a menos que usted los cambie, y la tubería hacia el separador se dimensiona con Manning, a sección llena. El separador sigue API 421: las gotas de aceite de 150 µm suben a 1.8 mm/s, su área horizontal es 1.6 Q / Vt, y su longitud es cinco veces su ancho. Envía su aceite al tanque de slop y su agua al tratamiento de efluentes, que descarga en el punto de vertido.




![El drenaje junto a la planta: el tambor del drenaje cerrado en su foso con su bomba, el separador de agua y aceite, el tanque de slop en su dique y el tratamiento de efluentes.](images/screens_3d/drainage_plant.jpg)

*El drenaje junto a la planta: el tambor del drenaje cerrado en su foso con su bomba, el separador de agua y aceite, el tanque de slop en su dique y el tratamiento de efluentes.*



**El panel:** Drenaje (*Drainage*) abre el panel. Tiene el interruptor, tres oraciones con el tambor y su bomba, las aguas pluviales y el separador, los campos de la lluvia, el escurrimiento y la presión del doble bloqueo, y una fila para cada punto de drenaje con su tipo, su fluido, su temperatura y presión, el drenaje al que va y sus válvulas. Usted puede enviar un drenaje al otro drenaje o dejarlo fuera, y dos herramientas mueven el separador y el tanque de slop. Las líneas enterradas permanecen bajo tierra, y la ventana mantiene el terreno a nivel del suelo sobre ellas.




![El panel del drenaje, con los puntos de drenaje de la planta.](images/screens_3d/drainage_panel.png)

*El panel del drenaje, con los puntos de drenaje de la planta.*



**En el estudio:** las válvulas de drenaje son válvulas manuales de la planta, por lo que el acceso y la ergonomía del PrHA las encuentran. El PrHA también verifica qué recibe cada drenaje, adónde va y a través de cuántas válvulas.

#### Importación de un modelo 3D de la planta

Cuando la planta ya tiene un modelo 3D, como el modelo de un programa de diseño de plantas, un archivo IFC o STEP de los proyectistas o un escaneo de una planta en operación, la ventana 3D puede mostrar ese modelo en lugar de los equipos que dibuja DWSIM. La ventana divide el modelo en equipos, tuberías, estructura y obras civiles, propone el objeto del diagrama de flujo que representa cada equipo, y le permite verificar y corregir las propuestas en una revisión. El archivo del modelo permanece donde está: la simulación guarda su ruta, tal como es y relativa al archivo de la simulación, y DWSIM guarda una copia preparada del modelo en su carpeta de datos de usuario.

##### Formatos

- **glTF, GLB, OBJ, STL y PLY:** DWSIM los lee, con los nombres y los colores de los objetos cuando el archivo los tiene.

- **FBX:** la ventana 3D lo convierte.

- **3D DWF y DWFX:** los archivos que publican Navisworks y los programas de diseño de plantas. DWSIM lee el árbol del modelo (áreas, equipos, líneas) y el nombre de cada objeto.

- **IFC (IFC2x3 e IFC4):** DWSIM lee la etiqueta y el nombre de cada elemento, los conjuntos que lo contienen, su color y su clase. La clase indica si el elemento es un equipo (un tanque, una bomba), una tubería o una parte de la estructura.

- **STEP, IGES, Rhino (.3dm) y FreeCAD (.fcstd):** SolidCraft los convierte, por lo que debe estar instalado. Los productos del archivo conservan sus nombres.

Cuando un archivo no indica su unidad o su eje vertical, DWSIM los deduce a partir del tamaño del modelo. La primera importación mueve el modelo de modo que el centro de su planta quede en el origen y su punto más bajo quede sobre el suelo.

##### Importación del modelo

Importar... (*Import...*) en la fila Modelo de la planta (*Plant model*) del panel Configuración (*Settings*) abre el diálogo de archivos. DWSIM lee el modelo en segundo plano, y la línea de estado indica cómo avanza la importación; un modelo de unos pocos millones de triángulos tarda desde unos segundos hasta un minuto. Luego, el modelo aparece en la planta, y la fila Mostrar (*Show*) activa y desactiva el modelo y los equipos que dibuja DWSIM. Quitar (*Remove*) saca el modelo de la simulación, y Ctrl+Z lo vuelve a traer.

Cuando usted abre la simulación en otra computadora, DWSIM busca el archivo del modelo en su ruta y junto al archivo de la simulación, y vuelve a preparar el modelo cuando encuentra el archivo. Si DWSIM no encuentra el archivo, la ventana dibuja los equipos como lo hace sin un modelo.

Cuando los proyectistas guardan una nueva revisión del archivo del modelo sobre la anterior, DWSIM lo detecta mientras la ventana 3D está abierta y vuelve a leer el modelo donde estaba el anterior. Los grupos que usted creó conservan sus islas, cada objeto del diagrama de flujo conserva el grupo que contiene la mayoría de sus islas anteriores, y los cortes se vuelven a hacer donde estaban. La línea de estado indica lo que se conservó, y lo que no se volvió a encontrar aparece en la revisión. Ctrl+Z vuelve a la revisión anterior hasta que usted vuelve a abrir la ventana.

##### Equipos, tuberías y estructura

DWSIM divide el modelo en grupos, y cada grupo es un equipo, tuberías, estructura u obras civiles. Cuando el archivo conserva un árbol de objetos, los grupos provienen del árbol: las palabras de los nombres indican lo que contiene una rama (EQUIPMENT, PIPING, STRUCTURE, CIVIL y sus formas en portugués), y si el nombre de un objeto lleva una etiqueta, como V-100 o P-250A, el objeto es un equipo. Cuando el modelo es una única malla, los grupos provienen de las formas. Un cuerpo redondo del tamaño de un recipiente es un recipiente o una columna, y toma las boquillas, los cabezales, las faldas y las plataformas que lo tocan; las tuberías y los accesorios que se tocan entre sí forman líneas; una caja compacta del tamaño de una máquina es una máquina; y el resto es estructura. Cuando una línea toca dos equipos, los une, como lo hace una tubería de la planta.

Luego, DWSIM propone, para cada equipo, el objeto del diagrama de flujo que representa. La etiqueta es lo que más pesa: cuando el equipo y el objeto tienen la misma etiqueta, o cuando el nombre del equipo es la etiqueta del objeto, la propuesta es prácticamente segura. Cuando los equipos no llevan etiquetas, DWSIM compara el tipo de equipo, su tamaño, su posición en la planta y las líneas que lo unen a los demás, y propone solo los casos claros. Hacer coincidir (*Match*) vuelve a proponer después de que usted cambia el diagrama de flujo, y conserva las elecciones que usted ya hizo.

##### La revisión

Revisar (*Review*) muestra el modelo con sus grupos en colores: verde para los equipos que representan un objeto del diagrama de flujo, amarillo para una propuesta, gris para los equipos sin objeto, azul para las tuberías, y arena y marrón para la estructura y las obras civiles. El panel lista los equipos con las propuestas y, para el grupo seleccionado, muestra el tamaño, la cantidad de islas y los motivos de la propuesta.

- **Selección:** un clic selecciona un grupo, Ctrl+clic agrega grupos a la selección, Alt+clic elige islas sueltas de un grupo, y un doble clic encuadra el grupo.

- **Elección del objeto:** Aceptar (*Accept*) toma la propuesta, Borrar (*Clear*) quita el objeto, y Asignar (*Assign*) elige otro objeto de la lista. Agregar (*Add*) hace que el grupo represente un objeto más, como cuando el diagrama de flujo dibuja un intercambiador de calor como dos calentadores. Crear en el diagrama de flujo (*Create in flowsheet*) agrega un objeto del diagrama de flujo del tipo del grupo, en el lugar donde está el grupo.

- **Corrección de los grupos:** Definir función (*Set role*) cambia lo que son los grupos seleccionados (equipo, tuberías, estructura, obras civiles u oculto), Unir (*Join*) convierte los grupos seleccionados en uno solo, y Separar (*Split*) convierte las islas elegidas con Alt+clic en un grupo propio.

- **Conexiones faltantes:** la lista muestra los pares de objetos que une una línea del modelo y que no une ninguna corriente del diagrama de flujo. Conectar -\> (*Connect -\>*) y Conectar \<- (*Connect \<-*) agregan la corriente en la dirección que usted elige.

Cada cambio es un paso de Ctrl+Z en la ventana, y DWSIM guarda los grupos y las elecciones en la simulación.




![La revisión de un modelo exportado del ejemplo Natural Gas Processing Unit. Cada equipo lleva la etiqueta de su objeto del diagrama de flujo, de modo que se proponen los diez equipos (amarillo), y las líneas son azules.](images/screens_3d/model_review.png)

*La revisión de un modelo exportado del ejemplo Natural Gas Processing Unit. Cada equipo lleva la etiqueta de su objeto del diagrama de flujo, de modo que se proponen los diez equipos (amarillo), y las líneas son azules.*



Cuando un grupo representa un objeto del diagrama de flujo, la ventana dibuja el grupo del modelo en lugar del equipo que construye DWSIM, y el objeto toma su posición en la disposición 3D a partir del grupo, por lo que usted no puede moverlo allí a mano. Donde el modelo tiene sus propias tuberías entre dos de sus equipos, las líneas que traza DWSIM entre ellos les ceden el lugar.




![La misma planta después de aceptar las propuestas: el modelo reemplaza a los equipos, y las líneas que traza DWSIM ceden el lugar a las tuberías del modelo.](images/screens_3d/model_in_place.png)

*La misma planta después de aceptar las propuestas: el modelo reemplaza a los equipos, y las líneas que traza DWSIM ceden el lugar a las tuberías del modelo.*



##### Escaneos y mallas fusionadas

Una fotogrametría o un escaneo láser entrega toda la planta como una única superficie continua, y lo mismo ocurre con un programa que fusiona y vuelve a mallar un modelo. En ese caso, DWSIM primero quita el piso, el plano sobre el cual se apoya la mayor parte de la superficie orientada hacia arriba, y luego divide el resto donde la superficie se dobla en un pliegue cóncavo, como donde una tubería entra en un recipiente o donde un recipiente se apoya sobre un skid. Si una región tiene la forma de un tramo de tubería, cuenta como una línea, incluso donde se curva. Luego, las regiones pasan por la misma agrupación y asociación que los objetos de un archivo de CAD.

Cuando una región todavía contiene dos cosas, como un tambor con sus silletas en un escaneo con ruido, la fila Cortar (*Cut*) de la revisión la divide. Seleccione las islas o el grupo, elija Horizontal, Transversal a X (*Across X*) o Transversal a Y (*Across Y*), mueva el plano con el control deslizante y haga clic en Cortar: las caras más allá del plano se convierten en nuevas islas. DWSIM guarda el corte con el modelo y lo vuelve a hacer cada vez que prepara el modelo.




![Una planta mallada como una única superficie continua: el piso, los dos tambores, la línea y el skid de la bomba salen como grupos propios, y el plano de la fila Cortar (<em>Cut</em>) atraviesa el tambor seleccionado.](images/screens_3d/model_scan_cut.png)

*Una planta mallada como una única superficie continua: el piso, los dos tambores, la línea y el skid de la bomba salen como grupos propios, y el plano de la fila Cortar (<em>Cut</em>) atraviesa el tambor seleccionado.*



#### Nubes de puntos: un escaneo láser de la planta

Un escaneo láser de una planta ya construida se puede mostrar en la ventana 3D, sobre la planta del diagrama de flujo. Usted puede medir sobre él, dejar que DWSIM encuentre en él las líneas y los recipientes, llevar los trazados de las líneas escaneadas a los Segmentos de tubería (*Pipe Segments*) de la simulación, y verificar los equipos nuevos frente a lo que ya existe. La simulación solo cambia cuando usted acepta un valor.

##### Importación de una nube

Importar... (*Import...*) en la fila Nube de puntos (*Point cloud*) del panel Configuración (*Settings*) acepta un archivo E57, LAS, PTS, PTX, XYZ (también TXT, ASC y CSV) o PLY. Los programas de los escáneres usan formatos propios (RCP, LGS, LFD, FLS), por lo que debe exportar E57 desde ellos. Los escaneos del archivo ya deben estar registrados, es decir, deben compartir un único sistema de coordenadas.

DWSIM indexa el archivo una vez, y la línea de estado muestra cuánto avanzó. Un escaneo de algunos gigabytes tarda unos minutos, y después la nube se abre de inmediato. El archivo de la simulación guarda la ruta del archivo de la nube y la posición de la nube en la planta, y no guarda los puntos. El índice se guarda en una caché en su computadora. Cuando usted abre la simulación en otra computadora, DWSIM busca el archivo de la nube en su ruta y junto al archivo de la simulación, y vuelve a generar el índice cuando encuentra el archivo.

Una nube nueva se coloca con el centro de su base en el origen de la planta, porque las coordenadas de un sitio pueden estar a kilómetros de él. Las filas en la parte inferior del panel Medir (*Measure*) mueven y giran la nube, y Poner esta altura en cero (*Put this height at zero*), después de medir un punto del suelo, lleva el suelo del escaneo al suelo de la planta.

Las filas bajo Nube de puntos eligen lo que da color a los puntos (el color del escaneo, la intensidad, la altura, la clase o la desviación), el tamaño de un punto, un corte por debajo y por encima de una altura, y una caja de recorte alrededor de los elementos seleccionados, para que usted vea un solo piso o una sola unidad. La ventana dibuja tantos puntos como permite la calidad de la imagen (2 millones en Baja, 5 millones en Media y 10 millones en Alta) y toma más detalle donde la vista está cerca.

##### Medición

Medir (*Measure*) abre un panel arriba a la derecha y, a partir de ese momento, un clic sobre la nube mide. Esc borra lo que se midió.

- **Punto, distancia y ángulo (*Point*, *Distance*, *Angle*):** un punto da su posición y su elevación, dos puntos dan la distancia, la distancia en planta y la diferencia de altura, y tres puntos dan el ángulo en el segundo.

- **Tubería o carcasa (*Pipe or shell*):** un clic sobre el costado de una tubería o de un recipiente ajusta un cilindro a los puntos que lo rodean. El panel muestra el diámetro exterior, la longitud, la inclinación y el error del ajuste.

- **Seguir línea (*Follow line*):** el mismo clic, y luego DWSIM sigue la tubería a través de sus curvas hasta que terminan los puntos. El panel muestra la longitud a lo largo de la línea central y la cantidad de curvas.

- **Plano y esfera (*Plane*, *Sphere*):** un piso, un muro o una placa, y un tanque esférico o un cabezal.

Cuando el diámetro está dentro de 3 mm o del 2 % de un tamaño nominal, el panel muestra ese tamaño. Cuando cae entre dos tamaños, la línea probablemente está aislada, y el panel lista los pares de tamaño y espesor de aislamiento habitual que lo explican. Un escáner en el suelo no ve la parte superior de una línea, así que haga clic en su costado.

Crear (*Create*) genera una operación unitaria a partir de un cilindro o una esfera ajustados, donde los tiene el escaneo: un recipiente toma el diámetro y la longitud de la carcasa y queda horizontal cuando la carcasa lo está. Dar al objeto seleccionado (*Give to the selected object*) da la posición y el tamaño a un objeto que el diagrama de flujo ya tiene.

##### Búsqueda de la planta

Encontrar planta (*Find plant*) busca toda la planta en la nube sin necesidad de un clic. Se ejecuta en segundo plano, y el mismo botón la cancela. DWSIM encuentra el suelo, los muros y las plataformas, ajusta las tuberías y las une en líneas con sus curvas y tes, y toma los cilindros y las esferas más grandes como recipientes, columnas y tanques esféricos. Lo que queda cerca de una carcasa es parte de ella, lo que queda sobre una línea es un accesorio, y lo que está aislado es un cuerpo.

El resultado se abre en la revisión del modelo de la planta, descrita más arriba, donde cada equipo se asocia con un objeto del diagrama de flujo según su tipo, tamaño, posición y líneas, y donde usted acepta, asigna, une, separa o crea objetos. Con Color de la nube \> Clase (*Cloud colour \> Class*), el suelo se muestra en marrón, los muros y las plataformas en gris, las tuberías en verde, las carcasas en azul, las esferas en violeta, los cuerpos en naranja y los accesorios en amarillo. Los puntos que la extracción no usó se muestran en gris oscuro, y son el lugar donde buscar lo que pasó por alto.

##### Del campo a la simulación

A la simulación... (*To the simulation...*) en la fila Datos de campo (*Field data*) muestra lo que encontró Encontrar planta (*Find plant*) junto a lo que tiene el diagrama de flujo.

- **Líneas (*Lines*):** cada línea del campo se convierte en el perfil hidráulico de un Segmento de tubería (*Pipe Segment*): una sección recta por cada tramo, con su longitud y su elevación, un codo en cada cambio de dirección, y las tes y las reducciones de la línea. Un escaneo solo ve el exterior de una tubería, por lo que DWSIM lee el tamaño nominal a partir del diámetro medido y toma la pared del schedule que usted elige. Aplicar (*Apply*) escribe el perfil en un segmento de tubería, o coloca un nuevo segmento de tubería en el lugar de una corriente.

- **Equipo (*Equipment*):** para cada objeto representado por un equipo del escaneo, una tabla muestra el diámetro, la longitud, la orientación y la elevación de la simulación y del campo, y el valor de campo aparece en rojo cuando los dos difieren en más del 2 % o de 2 cm. Escribir (*Write*) da los valores marcados al objeto. Un separador toma el diámetro, la longitud y la orientación, y un tanque toma el volumen que resulta de ellos.

La extracción no distingue válvulas, bridas y soportes, por lo que no están en el perfil: el panel indica cuántos accesorios tiene la línea, y usted agrega las válvulas en el editor del Segmento de tubería (*Pipe Segment*). Resuelva el diagrama de flujo después de Aplicar para ver la caída de presión.

##### Verificación de una planta existente

Planta existente... (*Existing plant...*) en la fila Datos de campo (*Field data*) contiene las verificaciones de una remodelación frente al escaneo de la planta.

- **Volúmenes ocultos:** coloque la caja de recorte alrededor de una parte de la nube que se demolió o que estorba, y presione Ocultar el cuadro de recorte (*Hide the clip box*). Sus puntos quedan fuera del dibujo, de los clics, de la lista de interferencias y del mapa de desviaciones, y Restaurar (*Restore*) los vuelve a mostrar.

- **Interferencias (*Clashes*):** Verificar interferencias (*Check clashes*) prueba los objetos nuevos del diagrama de flujo frente a la nube. Un objeto es nuevo cuando el escaneo no lo vio, es decir, cuando no tomó una pieza de la extracción, una forma ajustada o una línea del campo, y una línea es nueva cuando comienza o termina en un equipo nuevo. La lista contiene los objetos que tienen puntos de la nube bajo su superficie a una profundidad mayor que la tolerancia, y un clic en una fila lleva la vista hasta allí.

- **Mapa de desviaciones:** Comparar (*Compare*) mide la distancia de cada punto de la nube a los equipos y las líneas del diagrama de flujo, o a un modelo de planta importado. Con Color de la nube \> Desviación (*Cloud colour \> Deviation*), la nube es azul sobre la referencia, roja en el rango que usted indicó y gris más allá de él, y el panel indica cuántos puntos están dentro del rango y a qué distancia están en promedio.

- **Posiciones del escáner:** cuando el archivo indica dónde estaba el escáner (un E57 con la pose de cada escaneo, o un PTX), Ir (*Go*) lleva la vista a ese lugar y Caminar (*Walk*) inicia el operador de campo desde allí.

##### El asistente, los scripts y el ejemplo

El Asistente de IA (*The AI Assistant*) lista las nubes, importa un archivo cuya ruta usted indica, mide una tubería, una carcasa o un nivel en un lugar, encuentra la planta, lista lo que tiene el campo frente a la simulación, lista las interferencias y escribe el mapa de desviaciones. Lee las nubes y no escribe en el diagrama de flujo. Los scripts acceden a las mismas herramientas mediante la parte Clouds de la planta 3D en la Fluent API, que también puede escribir un escaneo sintético de la planta de un diagrama de flujo para probar las herramientas.

El ejemplo DWSIM 3D - Existing Plant against a Point Cloud viene con un pequeño escaneo sintético a su lado. Su tambor V-201 es nuevo, por lo que el escaneo no lo tiene, y está atravesado sobre una línea escaneada.

La extracción se probó en escaneos sintéticos, generados a partir de diagramas de flujo con el ruido y las sombras de un instrumento real, donde encuentra entre el 96 y el 100 % de la longitud de tubería y todos los recipientes y columnas. Todavía no se ejecutó sobre un escaneo real. Es de esperar que pase por alto las tuberías más delgadas que tres espaciados de los puntos, las tuberías ocultas detrás de otras y los equipos que no son redondos, como bombas, compresores y aeroenfriadores; quite en la revisión las barandas y los postes que salen como líneas.

#### Notas y limitaciones

- **Modelos:** la ventana dibuja modelos simples de pocos polígonos. Los equipos provienen de sus tamaños simulados, por lo que se parecen a la planta en proporciones pero no en todos los detalles, y las personas y los vehículos están estilizados.

- **Posiciones:** el dibujo 2D y la ventana 3D guardan posiciones separadas, por lo que si se dispone uno, el otro no se reorganiza.

- **Idioma:** la ventana sigue el idioma de DWSIM, pero los nombres de los equipos y de sus propiedades, y los textos que DWSIM escribe para la ventana (el estado del gemelo, las instrucciones de una ronda, la leyenda de un estudio de antorcha, las advertencias del campo), permanecen en inglés.

- **Simulación:** el área de la planta, las personas y los efectos no participan en la simulación.

- **Modelos de planta:** la ventana muestra un modelo importado tal como es y no edita su geometría. Las aberturas de los muros y losas IFC no se recortan, y un borde curvo IFC se dibuja a través de sus puntos de control. Un escaneo sin etiquetas necesita la revisión, porque sus formas indican el tipo de cada equipo pero no indican qué objeto del diagrama de flujo es.

- **Nubes de puntos:** los escaneos de un archivo ya deben estar registrados, ya que DWSIM no alinea un escaneo con otro. Una estación de campo y una pantalla de la sala de control no dibujan la nube, porque su índice está en la computadora que ejecuta DWSIM. La desviación no tiene signo, de modo que un punto dentro de una forma sólida se muestra del mismo color que uno que está a la misma distancia fuera de ella.

