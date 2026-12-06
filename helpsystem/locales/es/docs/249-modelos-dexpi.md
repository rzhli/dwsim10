# Modelos DEXPI

DEXPI es el formato abierto de intercambio de la industria de procesos para P&ID y diagramas de flujo de proceso: un archivo que lleva los equipos, las tuberías, la instrumentación y los datos de proceso como objetos, con el plano junto a ellos, para que una herramienta de ingeniería lea lo que escribió otra. Un archivo DEXPI contiene uno de dos modelos. Un modelo de proceso describe el proceso como lo hace un simulador: pasos de proceso, corrientes con sus condiciones y composiciones, flujos de energía y control. Un modelo de planta es el contenido de un P&ID: equipos con boquillas, tuberías con sus válvulas y accesorios, instrumentos y lazos de control.

DWSIM trabaja con ambos, en los dos sentidos, desde el menú CAD (*CAD Tools*):

- **Exportar modelo de proceso DEXPI (*Export DEXPI Process Model*):** escribe el diagrama de flujo como un modelo de proceso.

- **Exportar modelo de P&ID DEXPI (*Export DEXPI P&ID Model*):** escribe el P&ID del diagrama de flujo como un modelo de planta.

- **Importar diagrama de flujo desde un plano (PFD, P&ID) (*Import Flowsheet from Drawing (PFD, P&ID)*):** construye un diagrama de flujo a partir de uno o de varios archivos DEXPI, y actualiza un diagrama de flujo existente con una nueva revisión de su modelo.

Las dos exportaciones forman parte de DWSIM y no necesitan SolidCraft, CADCraft ni el Asistente de IA (*AI Assistant*). La importación lee los archivos con dwsim-dexpi, un pequeño programa que se instala una sola vez y que se describe a continuación.

#### El programa dwsim-dexpi

Los archivos DEXPI los lee dwsim-dexpi, un programa gratuito que se distribuye por separado. Está construido sobre la biblioteca pyDEXPI y tiene, como esa biblioteca, la licencia GNU Affero General Public License; DWSIM solo lo ejecuta y lee el archivo que escribe. Lee archivos DEXPI 2.0 y 2.0.1 y los archivos Proteus XML de DEXPI 1.3, y no necesita que Python ni ninguna otra cosa esté instalada. Para instalarlo:

1.  Descargue el paquete para su sistema (Windows, Linux o macOS) desde https://github.com/DanWBR/dwsim-dexpi/releases/latest.

2.  Descomprímalo en la carpeta `extenders/dexpi` dentro de la carpeta donde está instalado DWSIM. El programa también puede estar en cualquier carpeta indicada por la variable de entorno `DWSIM_DEXPI_HOME`, o en una carpeta del `PATH`.

3.  Lea de nuevo el archivo DEXPI.

Cuando falta el programa, la importación lo indica, con la página de descarga y la carpeta en la que hay que descomprimirlo, y ofrece abrir la página. Cada lectura tarda unos segundos, la mayor parte de ellos para que el programa se inicie.

#### Exportación del diagrama de flujo como modelo de proceso DEXPI

CAD \> Exportar modelo de proceso DEXPI (*CAD Tools \> Export DEXPI Process Model*) pide un nombre de archivo y escribe el diagrama de flujo como un modelo de proceso DEXPI 2.0.1 (un archivo .xml). El registro del diagrama de flujo indica cuántos pasos de proceso, corrientes, flujos de energía y lazos de control se escribieron, y qué se dejó fuera. Resuelva primero el diagrama de flujo, porque los valores escritos son los que tiene en ese momento. El archivo contiene:

- **Pasos de proceso:** cada operación unitaria como el paso de proceso DEXPI de su tipo (una bomba como bombeo, un compresor como compresión, un calentador, un enfriador y un intercambiador de calor como sus pasos de transferencia de calor, una columna como destilación o absorción, un reactor como reacción química, un separador como separación por flash, una válvula como regulación de flujo, mezcladores y divisores, tanques, filtros y tuberías), con el nombre de su tag.

- **Puertos:** uno por cada corriente de materia conectada, con su función cuando el modelo tiene una: las salidas de vapor y de líquido de un recipiente, los productos de tope y de fondo de una columna, las alimentaciones.

- **Alimentaciones y productos:** las corrientes que entran y salen del diagrama de flujo empiezan en una fuente y terminan en un sumidero.

- **Corrientes:** temperatura, presión y flujo másico, cada uno marcado como especificado (una alimentación) o calculado, y la composición como fracciones molares y como el flujo másico de cada compuesto. Se dan para la corriente en su conjunto y para cada fase presente (vapor, líquido, un segundo líquido y sólido), con el caudal, la densidad, la viscosidad, el caudal volumétrico y la entalpía específica de la fase.

- **Compuestos:** listados una vez, cada uno con su número CAS y, para los compuestos de las bases de datos de DWSIM que los tienen, el nombre IUPAC y el identificador ChEBI, los dos identificadores con los que la norma nombra un compuesto puro. Si el usuario agregó un compuesto sin número CAS, este se escribe solo por su nombre.

- **Datos de los equipos:** lo que tiene el diagrama de flujo resuelto para cada elemento: el aumento de presión y la altura de una bomba, la potencia y la eficiencia de un compresor o de un expansor, la carga térmica de un calentador o de un enfriador, la carga térmica y el área de un intercambiador de calor, la caída de presión de una válvula, de una tubería o de un orificio, y el volumen de un CSTR o de un PFR.

- **Columnas rigurosas:** los platos entre el condensador y el rehervidor, cada alimentación y extracción lateral en el plato en el que se encuentra, la relación de reflujo y las cargas térmicas del condensador y del rehervidor. Una alimentación en la etapa del condensador o del rehervidor se escribe como un reflujo o como un vapor de rehervidor (boil-up).

- **Corrientes de energía:** cada una como un flujo de energía con su valor, térmico para las cargas térmicas y mecánico para la potencia en el eje de bombas, compresores y expansores.

- **Control:** cada controlador PID como un sistema de instrumentación: una actividad que mide la presión, la temperatura, el caudal o el nivel de una corriente o de un elemento, una actividad que lo controla, con el punto de consigna, y la válvula sobre la que actúa. Un indicador se escribe como una actividad de medición.

- **Diagrama:** un bloque con el tag de cada elemento donde lo tiene el diagrama de flujo, y las corrientes dibujadas entre sus puertos, para que la disposición acompañe al modelo.

Los ajustes, las especificaciones, los controladores Python y MPC y otros bloques sin corrientes de materia se dejan fuera, y el registro los lista.

#### Exportación del P&ID como modelo de planta DEXPI

CAD \> Exportar modelo de P&ID DEXPI (*CAD Tools \> Export DEXPI P&ID Model*) escribe el P&ID del diagrama de flujo como un modelo de planta DEXPI 2.0.1, la forma en que las herramientas de P&ID intercambian sus planos. Dice lo mismo que el plano P&ID del menú CAD, con los mismos tags, números de línea, marcas de boquillas y números de lazo. El archivo contiene:

- **Equipos:** cada operación unitaria como la clase de equipo de su tipo, con su tag y una boquilla por cada corriente conectada.

- **Piezas en las líneas:** las válvulas, los mezcladores y divisores como tes, las válvulas de alivio y las placas de orificio.

- **Líneas:** cada corriente de materia como una línea con su número, su código de fluido y su tamaño nominal, desde la boquilla o la pieza de la que sale hasta la boquilla o la pieza en la que entra. Las alimentaciones y los productos terminan en conectores de continuación de hoja.

- **Instrumentos:** cada controlador e indicador como un instrumento con sus letras y su número de lazo, el punto que mide (una boquilla de un equipo o una línea) y, en un controlador que mueve una válvula, el actuador y la válvula.

- **Datos de diseño:** la altura, la potencia y el caudal de una bomba, la potencia de un compresor o de una turbina, la carga térmica y el área de un calentador o de un intercambiador y el volumen de un tanque o de un recipiente, a partir del diagrama de flujo resuelto.

- **Diagrama:** cada elemento donde lo tiene el diagrama de flujo, dibujado como un contorno simple con su tag, las líneas con sus números y las burbujas de los instrumentos con sus líneas de señal.

Si una corriente tiene como nombre un número de línea, tal como la nombra la importación de un P&ID (DN80-MNb-47121-75HB13), conserva ese número, con su tamaño, su código de fluido y su clase de tubería, en este modelo, en el plano P&ID y en la lista de líneas. Por eso, un diagrama de flujo construido a partir de un P&ID sale de nuevo con los números de línea con los que llegó. Las corrientes de energía, los ajustes y otros bloques lógicos se dejan fuera, y las notas del registro del diagrama de flujo lo indican. Los símbolos del diagrama son contornos simples, más sencillos que los del plano P&ID.

#### Importación de un modelo DEXPI

Un archivo DEXPI se abre con CAD \> Importar diagrama de flujo desde un plano (PFD, P&ID) (*CAD Tools \> Import Flowsheet from Drawing (PFD, P&ID)*), el asistente de la sección anterior: elija el archivo .xml en la página Plano (*Drawing*) y haga clic en Leer el plano (*Read the drawing*). El archivo se lee tal como es, de modo que no se necesita el Asistente de IA y el mismo archivo siempre da la misma lectura. Luego la página muestra el diagrama del modelo, cuando el archivo tiene uno, con un punto en cada elemento, y las otras cuatro páginas funcionan como para un plano: el equipo y las líneas se pueden corregir, los compuestos y el paquete de propiedades se eligen en la página Proceso (*Process*), y la última página verifica, construye, resuelve y compara.

##### A partir de un modelo de proceso

- **Equipos:** cada paso de proceso como el objeto de DWSIM de su tipo, con el tag del paso. Las fuentes y los sumideros se convierten en los extremos abiertos de las alimentaciones y los productos. Las válvulas de corte y de retención y los pasos de simple transporte se atraviesan, y los pasos de mezcla y de división se convierten en mezcladores y divisores.

- **Corrientes:** temperatura, presión y flujo másico, y la composición, dada como el flujo másico de cada compuesto, como fracciones másicas o como fracciones molares. Las fracciones molares se convierten en flujos másicos con los pesos moleculares de los compuestos, una vez que estos se eligen en la página Proceso. Cuando el modelo da las fases de una corriente, la proporción del vapor va con ella y distingue las salidas de vapor de las de líquido.

- **Salidas:** la función de cada puerto (producto de tope o de fondo, vapor, líquido) coloca la corriente en la salida correspondiente de un recipiente o de una columna.

- **Columnas:** si el modelo da los platos de una columna, esta se convierte en una columna rigurosa con ese número de etapas entre el condensador y el rehervidor y con la relación de reflujo del modelo. Si el puerto de una alimentación o de una extracción lateral pertenece a un plato, esta va en ese plato; si el modelo la deja en la columna misma, va en la etapa del medio, para que se mueva en el editor de la columna.

- **Datos de los equipos:** la carga térmica, la temperatura, la presión, la eficiencia, la relación de presiones, el área, el coeficiente global y el volumen que un paso da para sí mismo. Se usan donde las corrientes dejan el elemento abierto: un calentador o un enfriador sin temperatura de salida toma su carga térmica, un intercambiador de calor sin temperaturas de salida toma su carga térmica o su área y su coeficiente global, y un compresor sin presión de salida toma su relación de presiones. La página Verificar y construir (*Check and build*) lista cada valor tomado del modelo.

- **Lazos de control:** cada sistema de instrumentación que mide una variable y la controla se convierte en un controlador PID que lee la corriente o el elemento medido y mueve la válvula sobre la que actúa la actividad de control.

- **Compuestos:** por sus nombres. Si la base de datos no tiene el nombre de un compuesto, este se busca por los otros nombres que el modelo da para él: su identificador, su nombre IUPAC, su identificador ChEBI o un número CAS en su descripción. Así, si un modelo nombra el agua solo como oxidane o como CHEBI:15377, igual encuentra Water. La página Verificar y construir indica qué compuestos se encontraron de esa manera.

##### A partir de un modelo de planta (un P&ID)

- **Equipos:** los equipos con tag, según su clase: bombas, compresores, intercambiadores de calor, recipientes, tanques, columnas, filtros y los demás.

- **Válvulas:** las válvulas que mueve un actuador se convierten en válvulas de control, con el tag de su lazo, y las válvulas de seguridad se convierten en válvulas de alivio, cada una con su presión de ajuste. Las válvulas de bloqueo, las válvulas de retención, las reducciones y las bridas se atraviesan.

- **Tuberías:** las líneas entre los elementos, cada una con su número de línea (tamaño, código de fluido, número y clase de tubería). Los ramales sin salida, como los drenajes y las conexiones de instrumentos, se dejan fuera, y una te con más de dos líneas se convierte en un mezclador o en un divisor. Los conectores de continuación de hoja son los extremos abiertos de las alimentaciones y los productos.

- **Boquillas:** la altura de cada boquilla en su equipo, que distingue el tope del fondo de un recipiente, de un tanque o de una columna.

- **Datos de diseño:** la carga térmica y el área de diseño de un intercambiador de calor, la altura de diseño de una bomba y la capacidad de un tanque, que se usan como la especificación del elemento. Una bomba toma el aumento de presión que corresponde a su altura con agua (1000 kg/m3), y ese valor se debe corregir para el fluido. La presión y la temperatura de diseño de cada elemento se conservan para la verificación que se describe más adelante.

- **Lazos de control:** cada lazo que controla presión, temperatura, caudal o nivel se convierte en un controlador PID que lee la línea, la boquilla o el elemento que mide su transmisor y mueve su válvula.

Un P&ID no lleva temperaturas, presiones, caudales ni composiciones, de modo que el diagrama de flujo que da consiste en los equipos y sus conexiones: introduzca las alimentaciones y las especificaciones antes de resolver, o léalo junto con un modelo de proceso, como se describe a continuación. El asistente lo trata como trata un plano P&ID y deja fuera las válvulas de alivio y las conexiones a la antorcha, a drenaje y a venteo.

##### Varios archivos como una sola planta

Varios archivos DEXPI se pueden leer como una sola planta: selecciónelos juntos en el diálogo de archivos, y aparecerán en el cuadro separados por punto y coma. Se entienden dos combinaciones:

- **Las hojas de un P&ID:** se unen donde una línea sale de una hoja en un conector de continuación y entra en otra. Los conectores se emparejan por la referencia que uno hace al número del otro, por un número que comparten o por el número de línea de las líneas en que terminan, y solo cuando encaja un único par. La imagen muestra las hojas lado a lado.

- **Un P&ID y un modelo de proceso de la misma planta:** el modelo de proceso aporta sus condiciones de corriente, caudales y composiciones y sus datos de equipos a las líneas y los elementos del P&ID con los mismos tags, para que el diagrama de flujo tenga el detalle del P&ID (válvulas de control, lazos de control, números de línea) y los datos del modelo de proceso. Una corriente va a la línea que une los mismos dos elementos, a través de las piezas que solo tiene el P&ID. Las uniones, que no tienen tags en un P&ID, se emparejan por los elementos que unen. Las notas de la última página indican cuántos elementos y corrientes se emparejaron.

##### Lo que agrega la última página para un modelo

- **Lazos de control:** los controladores PID se construyen inactivos. Una vez resuelto el diagrama de flujo, un lazo de presión, temperatura o caudal toma como punto de consigna el valor resuelto de lo que mide, y cada controlador toma la apertura de su válvula como la salida desde la que parte. Ajuste la sintonía, y el punto de consigna de un lazo de nivel, antes de una ejecución dinámica.

- **Límites de diseño:** cuando un P&ID da la presión y la temperatura de diseño de sus equipos, el diagrama de flujo resuelto se verifica frente a ellas: los resultados listan cada corriente de un elemento que está por encima de su presión o temperatura de diseño, o por debajo de las mínimas. Un intercambiador se verifica frente a los límites más amplios de sus dos lados.

- **Válvulas de alivio:** una válvula de alivio viene con su presión de ajuste, que se muestra en la nota que la deja fuera. Si se marca en la página Equipo (*Equipment*), se construye como un objeto Relief Valve con esa presión de ajuste, totalmente abierta al 10 % por encima de ella.

- **Segmentos de tubería:** cuando las líneas indican su tamaño en el número de línea, Segmentos de tubería para las líneas dimensionadas (*Pipe segments for the sized lines*) crea un Segmento de tubería (*Pipe Segment*) para cada una, con el nombre de la línea, como un tramo recto de 10 m con los diámetros de su tamaño, al que luego se le da su trazado real a mano o con Importar segmento de tubería desde un isométrico (*Import Pipe Segment from Piping Isometric*).

#### Actualización de un diagrama de flujo a partir de una nueva revisión

Un diagrama de flujo construido a partir de un plano o de un modelo DEXPI se puede actualizar cuando llega una nueva revisión. Abra el diagrama de flujo, importe la nueva revisión con CAD \> Importar diagrama de flujo desde un plano (PFD, P&ID) (*CAD Tools \> Import Flowsheet from Drawing (PFD, P&ID)*) y, en la página Verificar y construir (*Check and build*), marque Actualizar los elementos con los mismos tags, sin agregar nada (*Update the items with the same tags, add nothing*). La opción aparece cuando el diagrama de flujo ya tiene elementos con los tags de la lectura, y entonces el botón dice Actualizar el diagrama de flujo (*Update the flowsheet*).

La actualización encuentra cada elemento por su tag, y cada corriente por su tag o por los dos elementos que une. Las alimentaciones toman la temperatura, la presión, el caudal y la composición de la nueva revisión, los elementos toman sus especificaciones (temperaturas y presiones de salida, fracciones de división y los datos de los equipos) y, con Resolver y comparar con la tabla (*Solve and compare with the table*) marcado, el diagrama de flujo se resuelve y se compara con los datos de las corrientes. Los resultados indican cuántos elementos y líneas se encontraron, los elementos y las líneas de la revisión que faltan en el diagrama de flujo, y los elementos del diagrama de flujo que no están en la revisión. Estos se dejan como están: una actualización no agrega, no elimina ni reconecta nada, de modo que un cambio en los equipos o en las tuberías se hace a mano o con una importación nueva.

#### Verificaciones con los ejemplos

Las exportaciones y la importación se verificaron unas con otras con los ejemplos que vienen con DWSIM y con el P&ID de referencia de la especificación DEXPI:

- **Problema de Cavett, modelo de proceso:** exportado e importado de nuevo, da los mismos recipientes, válvulas, compresores y mezcladores con las mismas corrientes, los tres reciclos se encuentran otra vez como lazos, y las corrientes resueltas coinciden con los valores exportados. Los bloques de reciclo se escriben como pasos de simple transporte.

- **Problema de Cavett, P&ID y modelo de proceso juntos:** cuando los dos archivos exportados se leen como una sola planta, devuelven sus 12 elementos y 17 corrientes con sus datos, y el diagrama de flujo reconstruido se resuelve con los valores exportados.

- **Actualización:** con la alimentación aumentada un 10 % en el modelo exportado, la actualización encontró los 12 elementos y las 17 corrientes, no agregó nada y, después de la resolución, el caudal de cada corriente era un 10 % mayor.

- **Columnas:** las dos columnas del ejemplo Extractive Distillation vuelven como columnas rigurosas con sus 18 y 38 platos, sus relaciones de reflujo y sus alimentaciones en las etapas que tenían. El diagrama de flujo reconstruido todavía necesita las estimaciones de su reciclo para resolverse, porque un modelo no las lleva.

- **Control:** los dos controladores del ejemplo Separator Pressure and Level Control vuelven sobre sus válvulas, y el lazo de presión tiene la presión resuelta como punto de consigna.

- **P&ID de referencia:** importado y exportado de nuevo, conservó los números de línea de todas las líneas que se construyeron, y sus dos lazos de control se convirtieron en controladores sobre sus válvulas.

#### Los archivos DEXPI y el Asistente de IA

El Asistente de IA (*AI Assistant*) puede trabajar con un archivo DEXPI junto a la simulación mediante el servidor que viene con pyDEXPI (el Model Context Protocol): carga el archivo, busca elementos por tag, sigue las tuberías y lista los equipos, las líneas y los instrumentos, de modo que en el chat se pueden hacer preguntas como qué líneas llegan a un tanque, o cómo se comparan las presiones de diseño de un P&ID con las presiones del diagrama de flujo. pyDEXPI se instala por separado (`pip install "pydexpi[mcp]"`, con Python 3.12 o posterior) y se agrega al archivo `mcp_servers.json` del asistente como un servidor cuyo comando es `pydexpi-mcp`.

#### Desde scripts

Las mismas herramientas se ejecutan desde scripts, con el diagrama de flujo de la Automation API o con el diagrama de flujo `Inner` de la FluentAPI:

- **CadExport.ExportDexpi(flowsheet, file):** escribe el modelo de proceso.

- **CadExport.ExportDexpiPid(flowsheet, file):** escribe el modelo de P&ID.

- **ImportFromDrawing(flowsheet, file, ...):** de las importaciones CAD acepta un archivo DEXPI .xml donde acepta un plano o una lectura guardada; varios archivos van en un solo texto, separados por punto y coma, y `pipeSegments: true` crea los segmentos de tubería.

- **UpdateFromDrawing(flowsheet, file, ...):** actualiza el diagrama de flujo a partir de una nueva revisión.

El programa dwsim-dexpi también se ejecuta por sí solo: `dwsim-dexpi model.xml -o model.reading.json` escribe la lectura como un archivo JSON, que el asistente abre con Abrir una lectura guardada (*Open a saved reading*), y se pueden dar varios archivos a la vez. Cuando un modelo da sus valores para varios casos (un caso de diseño, un caso de verano y uno de invierno), se lee el valor sin caso o, si no lo hay, el primero; `--case NAME` lee los valores de ese caso, y las notas de la lectura listan los casos que tiene el modelo.

#### Limitaciones

- **Paquete de propiedades y reacciones:** un modelo DEXPI no tiene ninguno de los dos. La importación pide los compuestos y el paquete de propiedades en la página Proceso, y los reactores se construyen sin reacciones.

- **Nombres de los compuestos:** si un modelo nombra sus compuestos con letras o con códigos internos y no da un número CAS ni otro identificador, hay que elegirlos a mano.

- **Modelos incompletos:** muchos modelos de proceso DEXPI llevan condiciones solo para algunas de las corrientes. Las verificaciones listan las alimentaciones a las que les falta temperatura, presión o caudal.

- **Reciclos y estimaciones:** un modelo no lleva las estimaciones desde las que parte un reciclo o una columna, de modo que un diagrama de flujo con reciclos entre columnas puede necesitar que se introduzcan antes de resolverse.

- **Bombas:** la altura de una bomba se convierte en un aumento de presión con la densidad del agua.

- **Lazos de control:** un lazo se lee con una medición y una válvula y llega inactivo; un lazo de nivel conserva el punto de consigna predeterminado, porque un estado estacionario no retiene líquido en un recipiente. Los controladores que no son PID se dejan fuera de la exportación.

- **Válvulas de alivio:** una válvula de alivio se construye sola; no se conecta a una red de antorcha.

- **Intercambiadores de calor:** los dos lados se escriben como entradas y salidas simples, y en la importación se vuelven a identificar por sus temperaturas.

- **Casos:** el asistente de importación lee un caso; otro caso se lee con el programa dwsim-dexpi y se abre como una lectura guardada.

- **Exportación del P&ID:** los símbolos son contornos simples, y la marca de aislamiento de un número de línea se escribe como el tipo de aislamiento de la línea.

