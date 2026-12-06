# Importación de documentos con el Asistente de IA

Tres herramientas del menú CAD (*CAD Tools*) trabajan en sentido inverso: leen los documentos de una planta y los llevan a la simulación. Importar diagrama de flujo desde un plano (PFD, P&ID) (*Import Flowsheet from Drawing (PFD, P&ID)*) construye un diagrama de flujo a partir de un diagrama de flujo de proceso o de un P&ID, Importar segmento de tubería desde un isométrico (*Import Pipe Segment from Piping Isometric*) crea el perfil hidráulico de un Segmento de tubería (*Pipe Segment*) a partir de un isométrico, y Configurar equipo desde una hoja de datos (*Set Equipment up from Data Sheet*) configura una bomba, un compresor, un expansor, un intercambiador de carcasa y tubos, un recipiente o una válvula de control a partir de su hoja de datos. Cada una funciona como un asistente con la misma disposición que el Asistente de simulación (*Simulation Wizard*), con los pasos listados a la izquierda, igual en la interfaz clásica y en la multiplataforma, y permite avanzar y retroceder entre los pasos mientras se corrige la lectura.

El Asistente de IA (*AI Assistant*) lee el documento: una imagen, un PDF, o un plano DXF o DWG, que CADCraft traza primero y cuyos textos DWSIM lee del archivo para verificar los tags que informa el modelo. La página se envía al modelo completa y también en mosaicos con todo el detalle; en una hoja de datos en PDF, el texto de la página se envía junto con ella, para que los números se lean tal como están escritos. El modelo solo lee. DWSIM verifica la lectura, la muestra para su corrección y construye a partir de ella, y la lectura se puede guardar en un archivo y abrir de nuevo más tarde, sin leer el documento una segunda vez.

La lectura necesita un modelo que lea imágenes (un modelo de visión, como Claude, GPT-4o o Gemini), elegido en la configuración del Asistente de IA. La primera página de cada asistente lo indica, muestra el modelo con el que lee el Asistente de IA y tiene un botón que abre esa configuración: la ventana de configuración en la interfaz clásica y la página de configuración en el navegador web en la interfaz multiplataforma. El Asistente de IA conserva el modelo y las claves de API elegidos allí de una ejecución a la siguiente (en Windows las claves se cifran para el usuario), de modo que la elección se mantiene aunque no se abra el panel de chat. Cuando está configurado con un modelo que se ejecuta en la computadora (Ollama, LM Studio o llama.cpp), es raro que ese modelo lea bien un documento: el primer clic en el botón de lectura se detiene con una nota, y el botón pasa a ser Leer con el modelo local (*Read with the local model*), para leer con él de todos modos.

Mientras el Asistente de IA lee, una barra en movimiento junto a los botones, el paso en curso y el tiempo transcurrido muestran que está trabajando; una lectura tarda de uno a tres minutos, y Cancelar (*Cancel*) la detiene en cualquier momento. Cuando termina, el estado indica qué modelo leyó el documento y cuánto tardó. Si la lectura falla, el estado da el motivo y el registro del diagrama de flujo tiene los detalles.

#### Diagrama de flujo a partir de un PFD o P&ID

El asistente tiene cinco páginas:

- **Plano (*Drawing*):** el archivo y su tipo (detectar, PFD o P&ID), la lectura y el plano tal como lo vio el modelo.

- **Equipo (*Equipment*):** los elementos leídos, con sus tags, la categoría dibujada y el objeto de DWSIM en que se convierte cada uno, que se puede cambiar; un punto marca cada elemento sobre el plano. Desmarque un elemento para dejarlo fuera.

- **Líneas (*Lines*):** cada línea con su origen y su destino (un elemento o el límite de batería) y los valores de la tabla de corrientes, dibujadas como flechas sobre el plano.

- **Proceso (*Process*):** el tipo de proceso que el modelo deduce del texto del plano (servicios de los equipos, nombres de las corrientes, servicios auxiliares, notas), que elige el paquete de propiedades a partir de una tabla de procesos y paquetes (el procesamiento de gas natural usa Peng-Robinson, por ejemplo), los compuestos y las unidades del plano. Cada elección se puede cambiar aquí o en el Asistente de simulación (*Simulation Wizard*), que la página abre.

- **Verificar y construir (*Check and build*):** las verificaciones de la lectura y la construcción. Las verificaciones señalan las líneas que no terminan en ningún lugar, los elementos con más líneas que las boquillas que tiene su objeto, los elementos a los que no entra ni de los que sale nada, una tabla de corrientes que no cierra el balance alrededor de un elemento y, en un plano CAD, los tags que no están escritos en él.

La construcción ubica cada elemento donde lo tiene el plano, crea una corriente para cada línea en la boquilla que muestra el plano (la parte superior o inferior de un recipiente o de una columna, el lado de un intercambiador, la salida de vapor o de líquido según la fracción de vapor o la temperatura de la tabla), y agrega las corrientes de energía que necesitan los elementos y un reciclo en cada lazo. Con Configurar los elementos a partir de la tabla de corrientes (*Set the items up from the stream table*) marcado, las alimentaciones toman su temperatura, presión, caudal y composición de la tabla, y los elementos toman sus temperaturas y presiones de salida, sus fracciones de división y los componentes clave de una columna shortcut. Una columna con una alimentación y dos productos se convierte en una columna shortcut; con más alimentaciones, extracciones laterales o más productos, se convierte en una columna de destilación, o en una columna de absorción cuando entran líneas desde fuera por su tope o su fondo (reflujo, vapor de rehervidor, solvente o gas), con cada alimentación en la etapa a la que apunta su boquilla y con tantas etapas como platos están escritos en el plano. Luego se resuelve el diagrama de flujo y se compara con la tabla de corrientes, y el nombre de la simulación, los comentarios y los metadatos del diagrama de flujo (el tipo de proceso, su descripción y los compuestos clave, reactivos y productos) se completan a partir del plano.

Un P&ID se dibuja tal como se construye la planta, y el asistente lo ordena antes de las verificaciones: se dejan fuera las válvulas de alivio y las conexiones a la antorcha, a drenaje y a venteo (no llevan flujo en la operación normal), se dejan fuera el gas combustible, el gas piloto, el aire de combustión y el aire de instrumentos de un horno para que conserve su serpentín de proceso, un elemento que solo quema lo que recibe (una turbina de gas) termina sus líneas, y las uniones donde se encuentran líneas se convierten en mezcladores y divisores. Cada uno de estos cambios aparece entre las verificaciones, y cualquier cosa que se haya dejado fuera se puede marcar para construirla.

Se puede elegir un modelo DEXPI en lugar de un plano: el programa dwsim-dexpi lee un archivo .xml, o varios seleccionados juntos, sin el Asistente de IA, y el modelo pasa por las mismas páginas. La sección Modelos DEXPI describe lo que aporta un modelo.

La última página tiene, además de la construcción, las opciones que se aplican a la lectura en cuestión. Actualizar los elementos con los mismos tags, sin agregar nada (*Update the items with the same tags, add nothing*) aparece cuando el diagrama de flujo ya tiene elementos con los tags de la lectura: actualiza esos elementos y sus corrientes y deja el resto como está, para una nueva revisión de un plano ya importado. Segmentos de tubería para las líneas dimensionadas (*Pipe segments for the sized lines*) aparece cuando las líneas indican su tamaño en el número de línea (DN80-..., 6"-P-1234): crea un Segmento de tubería (*Pipe Segment*) para cada una, un tramo recto de 10 m con los diámetros de su tamaño. Si se marca una válvula de alivio en la página Equipo, se construye como un objeto Relief Valve; allí todavía se puede elegir una válvula simple.




![La página de líneas de la importación del diagrama de flujo, con la lectura del problema de Cavett dibujada sobre el plano.](images/screens_cad/import_lines.png)

*La página de líneas de la importación del diagrama de flujo, con la lectura del problema de Cavett dibujada sobre el plano.*



#### Ajuste a la tabla de corrientes (Patreon Edition)

Un plano rara vez indica las eficiencias de sus máquinas o la relación de reflujo de sus columnas. En la Patreon Edition, la última página de la importación del diagrama de flujo lista lo que puede ajustar a la tabla de corrientes una vez que el diagrama de flujo está construido y resuelto: la eficiencia adiabática de cada compresor y expansor cuya temperatura de salida está en la tabla, la eficiencia de cada bomba (que se ofrece desmarcada, porque una bomba apenas calienta lo que mueve) y la relación de reflujo de cada columna rigurosa que opera con una. Ajustar a la tabla (*Fit to the table*) ejecuta la reconciliación de datos sobre las temperaturas, presiones y caudales de la tabla, y sobre las composiciones de lo que sale de una columna ajustada, con el diagrama de flujo resuelto por el solver simultáneo en cada punto. Los valores ajustados quedan en los elementos, el diagrama de flujo se resuelve una vez más y la página informa cada valor, el que reemplazó y su desviación estándar.




![El ajuste del tutorial del ciclo de refrigeración: la eficiencia del compresor vuelve a 80 %, el valor del diagrama de flujo original, y las cuatro corrientes coinciden con la tabla.](images/screens_cad/import_fit.png)

*El ajuste del tutorial del ciclo de refrigeración: la eficiencia del compresor vuelve a 80 %, el valor del diagrama de flujo original, y las cuatro corrientes coinciden con la tabla.*



#### Segmento de tubería a partir de un isométrico de tuberías

El modelo sigue la línea desde su inicio hasta su final e informa cada tramo recto con su dirección (norte, sur, este, oeste, arriba o abajo), su longitud y cuánto sube, los accesorios y válvulas a lo largo de él, y el número de línea, el tamaño, el diámetro exterior y el espesor de pared, el schedule, el material, las elevaciones de inicio y de fin y la lista de materiales. La página Trazado (*Route*) muestra los tramos para su corrección junto a un croquis isométrico que redibuja el trazado a medida que cambian. La página Segmento de tubería (*Pipe segment*) verifica el trazado frente a la lista de materiales (la longitud de tubería y el número de codos) y frente a las elevaciones de inicio y de fin, lista las secciones que recibe el perfil y las coloca en el Segmento de tubería (*Pipe Segment*) elegido o en uno nuevo con el nombre de la línea:

- **Secciones rectas:** una por cada tramo, con su longitud, su elevación y su azimut (el rumbo de su dirección en la hoja), en tantos incrementos como metros tenga (al menos cinco).

- **Accesorios:** codos, curvas, tes, reducciones y válvulas de compuerta, de globo, de bola, de mariposa, de retención y de ángulo; si el mismo accesorio se repite en fila, forma una sección de esa cantidad. Se dejan fuera las bridas, las soldaduras, los soportes y los instrumentos.

- **Diámetros:** a partir del diámetro exterior y del espesor de pared cuando el isométrico los indica, o si no, a partir del tamaño nominal y del schedule en la tabla de tuberías del Segmento de tubería.

- **Material:** acero al carbono, acero inoxidable, PVC, cobre o hierro fundido, a partir del material o de la clase de tubería, que define la rugosidad.

Cuando una línea ocupa varias hojas, el usuario las elige todas en la primera página, o un PDF con una página por hoja, y el asistente lee cada hoja y las une en una sola línea. Las hojas van en el orden de los números de hoja que indican sus rótulos, o en el orden dado cuando las hojas no los indican, y las verificaciones advierten cuando las hojas llevan números de línea o tamaños distintos, cuando una hoja no empieza donde termina la anterior y cuando falta una hoja de la línea. El Perfil hidráulico (*Hydraulic Profile*) del editor del Segmento de tubería abre el mismo asistente con Importar desde isométrico (*Import from Isometric*), en ambas interfaces, y el perfil que escribe aparece en el editor en cuanto se cierra el asistente. Cuando la hoja indica las coordenadas del inicio de la línea, el perfil empieza allí, para que Dibujar en 2.5D (*Draw in 2.5D*) en el editor del perfil y el modelo 3D dibujen la línea donde la ubica la hoja.




![El trazado de una línea del tutorial de lazos de reciclo, leído de su isométrico.](images/screens_cad/import_isometric.png)

*El trazado de una línea del tutorial de lazos de reciclo, leído de su isométrico.*



#### Equipo a partir de una hoja de datos

El modelo informa cada valor de la hoja con su rótulo, su unidad y la clave estándar que representa, el caso de operación al que pertenece cuando la hoja tiene varias columnas, el lado de un intercambiador y la corriente de un valor dado corriente por corriente. La página Valores (*Values*) los muestra para su corrección. La página Equipo (*Equipment*) elige el elemento al que va la hoja (primero se elige el que tiene el tag de la hoja) y el caso de operación, y lista los cambios, cada uno con el valor que reemplaza, para marcarlos uno por uno:

- **Bomba:** la eficiencia y el aumento de presión (o la altura con la densidad); con curvas de desempeño en la hoja, las curvas de altura, eficiencia, potencia y NPSH con la velocidad y el diámetro del impulsor, y la bomba sobre sus curvas.

- **Compresor y expansor:** las eficiencias adiabática y politrópica, la presión de salida (o la relación de presiones) y la velocidad.

- **Intercambiador de carcasa y tubos:** evaluación de carcasa y tubos con el tipo TEMA, el diámetro de la carcasa, los tubos, sus pasos, su paso entre tubos y su disposición, los deflectores, el ensuciamiento y el lado por el que circula el fluido caliente; sin la geometría, o como alternativa desmarcada, el área y el coeficiente global.

- **Recipiente:** el diámetro interior, la longitud entre tangentes, los cabezales y la orientación, con el volumen y la altura de líquido que se obtienen de ellos en modo dinámico.

- **Válvula de control:** el Kv o Cv nominal, la característica y la apertura: tal como la indica la hoja o, si no, aquella con la que la propia válvula, resuelta con su entrada, lleva su salida a la presión de la hoja. Si un líquido se vaporiza al pasar por la válvula, la ahoga en su coeficiente de flujo, de modo que esa válvula conserva su especificación de presión y los cambios de coeficiente se ofrecen desmarcados.

Las verificaciones comparan la hoja consigo misma (el aumento de presión frente a la altura y la densidad, la potencia en el eje frente a la potencia hidráulica y la eficiencia, el área frente a los tubos, la carga térmica frente a U, el área y la LMTD, el Kv nominal frente al necesario) y con el punto de operación de la simulación. Una vez hechos los cambios, se resuelve el diagrama de flujo y se compara la salida con la hoja. Con la opción de equipo nuevo, se crea un elemento nuevo con sus corrientes de entrada y de salida nombradas como en la hoja y con las entradas ajustadas a la temperatura, la presión y el caudal del caso de operación; su composición se ajusta a mano, a menos que el fluido lleve el nombre de uno de los compuestos.




![La hoja de datos de un compresor del ejemplo de procesamiento de gas natural aplicada a su compresor: la salida coincide con la hoja.](images/screens_cad/import_datasheet.png)

*La hoja de datos de un compresor del ejemplo de procesamiento de gas natural aplicada a su compresor: la salida coincide con la hoja.*



#### Limitaciones

- Si un plano no tiene datos de corrientes, se construye la topología, y las composiciones y las especificaciones se ajustan a mano.

- Los reactores se construyen sin reacciones; agregue las reacciones y las especificaciones de cada reactor después de la construcción.

- Un intercambiador configurado con evaluación de carcasa y tubos puede no resolverse cuando su solución anterior tenía la salida caliente a la temperatura de la entrada fría, o cuando su lado caliente condensa.

