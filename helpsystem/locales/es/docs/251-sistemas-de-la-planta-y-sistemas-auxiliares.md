# Sistemas de la planta y sistemas auxiliares

#### Descripción general {#descripción-general-44}

Una planta de proceso es más que su proceso principal. A su alrededor están el sistema de alivio y antorcha, los drenajes, el tratamiento de efluentes y los servicios auxiliares: agua de enfriamiento, vapor, gas combustible, nitrógeno, aire de instrumentos y agua contra incendios. Cada uno de estos sistemas tiene sus propios diagramas de flujo, listas de líneas y hojas de datos, y los ingenieros que lo diseñan suelen trabajar en él por separado del proceso.

DWSIM mantiene estos sistemas en el mismo diagrama de flujo que el proceso principal. Cada objeto y cada corriente registra el sistema de la planta al que pertenece, y también puede registrar un área o unidad de la planta. Si un objeto no tiene un sistema, pertenece al proceso principal, de modo que un diagrama de flujo guardado con una versión anterior se abre con todo en el proceso principal. Con los sistemas definidos, el diagrama de flujo, la planta 3D, los dibujos CAD y los informes pueden mostrar un sistema a la vez, y DWSIM puede generar los documentos de cada sistema en una carpeta propia.

Los sistemas de la planta, las vistas y los documentos de un sistema forman parte del DWSIM abierto, en ambas interfaces. El asistente de Sistemas Auxiliares (*Auxiliary Systems*), que agrega sistemas completos a la planta, forma parte de DWSIM Patreon, y cada sistema que agrega requiere el nivel de los bloques que utiliza (Sección [El asistente de sistemas auxiliares](#sec:aux-wizard)).

#### Los sistemas de la planta

Un diagrama de flujo siempre tiene el proceso principal. Los demás sistemas son de estos tipos, cada uno con un nombre predeterminado, un código para los números de los dibujos y un color:

- alivio y antorcha (REL);

- drenaje cerrado (CDR), agua aceitosa y drenaje pluvial (ODR, SDR);

- tratamiento de efluentes (ETP);

- agua de enfriamiento (CWS), vapor y condensado (STM), gas combustible (FGS), nitrógeno (NIT), aire de instrumentos (IAS) y agua contra incendios (FWS).

Usted puede cambiar el nombre de un sistema, su código y su color. Si elimina un sistema, sus objetos vuelven al proceso principal, y el propio proceso principal no se puede eliminar.

##### Asignación de los objetos

Abra **Ver \> Sistemas de la Planta \> Administrador de Sistemas de la Planta...** (*View \> Plant Systems \> Plant Systems Manager...*) en la ventana del diagrama de flujo. La ventana muestra los sistemas de la planta en la parte superior, con su nombre, código, tipo y color, y los objetos debajo, filtrados por el sistema seleccionado en la lista. La lista de objetos muestra el sistema y el área de cada objeto, y usted puede cambiar ambos allí. Los botones **Agregar Sistema** (*Add System*) y **Eliminar Sistema** (*Remove System*) gestionan la lista de sistemas.

También puede seleccionar objetos en el diagrama de flujo y usar la entrada **Sistema de la Planta** (*Plant System*) del menú contextual (clic derecho) para ponerlos en un sistema. En la interfaz multiplataforma, la sección Información general (*General Info*) de cada editor tiene las filas **Sistema de la planta** (*Plant system*) y **Área o unidad** (*Area or unit*).

##### Propuestas

DWSIM reconoce algunos objetos y propone un sistema para ellos. Cuando hace clic en **Proponer Sistemas** (*Propose Systems*), la ventana muestra cada propuesta con el motivo y una casilla de verificación, y **Aplicar las Propuestas Marcadas** (*Apply the Checked Proposals*) aplica las que usted conserva. DWSIM propone estos sistemas:

- las redes de antorcha (RELIEF-NET y FLARE) y las antorchas van a alivio y antorcha, y la red de agua contra incendios (FW-NET) va a agua contra incendios;

- la corriente de salida de una válvula de alivio va a alivio y antorcha, mientras que la válvula misma permanece con el equipo que protege, como en un P&ID;

- los bloques de aguas residuales van a tratamiento de efluentes, pero solo si el diagrama de flujo también tiene otras operaciones unitarias, porque en una planta de aguas residuales ellos son el proceso principal;

- una corriente de vapor de agua puro va a vapor, y una corriente de nitrógeno puro va a nitrógeno;

- una corriente entre dos objetos del mismo sistema auxiliar va con ellos, y lo mismo ocurre con una corriente que tiene un objeto auxiliar en un extremo y no está conectada a nada en el otro.

##### Vistas

El menú **Ver \> Sistemas de la Planta** (*View \> Plant Systems*) tiene tres vistas del diagrama de flujo:

- **Colorear por sistema** (*Colour by system*) dibuja un halo del color de su sistema alrededor de cada objeto de un sistema auxiliar, con una leyenda en la esquina inferior derecha;

- **Mostrar un sistema** (*Show one system*) dibuja completo el sistema elegido y atenúa el resto de la planta;

- **Ocultar los sistemas** (*Hide the systems*) vuelve al diagrama de flujo simple.

La ventana 3D sigue la vista: los elementos de cada sistema toman su color, o se atenúan cuando se muestra otro sistema. Cuando usted cambia un sistema o la vista, la escena 3D se vuelve a construir.

#### Los documentos de un sistema

Los diálogos de CAD (*CAD Tools*) (vea la sección Dibujos con CADCraft) tienen una fila **Sistema de la planta** (*Plant system*) cuando la planta tiene sistemas auxiliares. La fila funciona de la siguiente manera:

- para el PFD y el P&ID, DWSIM dibuja solo el sistema elegido. Una línea que cruza el límite del sistema termina en un conector de cambio de hoja que nombra el equipo del otro lado, como “FROM PRO E-101”, y el número del dibujo lleva el código del sistema, como PFD-CWS-001;

- para los dibujos de equipos, los isométricos y las hojas de datos, DWSIM marca solo los elementos del sistema elegido;

- para el plano de implantación (plot plan), DWSIM dibuja toda la planta y da al equipo del sistema elegido contornos más gruesos en su color, con una nota que nombra el sistema.

Las ventanas de informes de ambas interfaces tienen un campo **Sistema de la planta**, con **Planta completa** (*Whole plant*) como valor predeterminado. Si elige un sistema, las secciones que listan todos los objetos listan solo los objetos de ese sistema, la imagen del diagrama de flujo muestra el sistema con el resto atenuado, y el subtítulo nombra el sistema. Las secciones en las que usted eligió los objetos mantienen su elección.

La ventana Sistemas de la Planta (*Plant Systems*) tiene dos botones más para el sistema seleccionado:

- **Generar los Documentos** (*Make the Documents*) genera el PFD, el P&ID, el plano de implantación, las hojas de datos y los dibujos de equipos del sistema, con su lista de equipos y su lista de líneas como archivos CSV y un archivo de simulación del sistema, en una carpeta propia (por ejemplo “CWS - Cooling water”) junto a los demás dibujos, y luego abre la carpeta. Los dibujos requieren CADCraft;

- **Guardar como Simulación...** (*Save as Simulation...*) escribe el sistema en un archivo de simulación propio. El archivo contiene los objetos del sistema y las corrientes que cruzan su límite, con sus condiciones, de modo que se abre con sus propias alimentaciones y productos.

#### El asistente de sistemas auxiliares {#sec:aux-wizard}

El asistente de Sistemas Auxiliares (*Auxiliary Systems*) agrega sistemas completos a la planta. Ábralo desde **Ver \> Sistemas de la Planta \> Agregar Sistemas Auxiliares...** (*View \> Plant Systems \> Add Auxiliary Systems...*) en la ventana del diagrama de flujo, o desde el botón **Agregar Sistemas Auxiliares...** de la ventana Sistemas de la Planta. Resuelva el diagrama de flujo antes de abrir el asistente, porque los sistemas se dimensionan a partir de los resultados del proceso.

El asistente tiene estos pasos:

1.  **Proceso Principal** (*Main Process*) ofrece aplicar primero las propuestas de DWSIM, para que los objetos que reconoce salgan del proceso principal;

2.  **Sistemas** (*Systems*) lista los sistemas que el asistente puede agregar, con una breve descripción de cada uno. Si un sistema no se puede agregar a este diagrama de flujo, aparece como no disponible con el motivo, y si un sistema requiere un nivel más alto de DWSIM Patreon, muestra el nivel y permanece bloqueado;

3.  un paso para cada sistema elegido, con su base y una vista previa de lo que va a agregar;

4.  **Revisar** (*Review*) resume los sistemas antes de que DWSIM los construya.

Cuando hace clic en Finalizar (*Finish*), DWSIM agrega los objetos de cada sistema debajo del dibujo, en una región propia, los conecta entre sí y a las corrientes de la planta, y los pone en su sistema. Los objetos que ya estaban en el diagrama de flujo permanecen donde están. Si una etiqueta ya está en uso, el nuevo objeto recibe un sufijo, como E-1-2. Todo el asistente se deshace en un solo paso.

##### Alivio y antorcha

El paso solicita la contrapresión en las salidas de las válvulas de alivio que descargan a la antorcha (1.5 bar por defecto) y si la planta drena el líquido del colector de la antorcha. La vista previa da el número de válvulas de alivio, la mayor carga a la antorcha, el tipo de antorcha y el tamaño del colector. DWSIM activa el sistema de alivio de la planta 3D (vea la sección DWSIM 3D: el diagrama de flujo como planta 3D) con esta base. En el nivel 3 de DWSIM Patreon, el asistente también puede poner la red de antorcha RELIEF-NET en el diagrama de flujo, con sus corrientes, en el sistema de alivio.

##### Drenaje cerrado

Los drenajes de los fluidos inflamables o tóxicos van a un tambor de drenaje cerrado, y su bomba lo vacía en una hora hacia el tanque de slop. El paso solicita la presión por encima de la cual un drenaje peligroso recibe dos válvulas en serie (10 bar manométricos por defecto). En el diagrama de flujo, la alimentación del tambor es el líquido de la mayor retención (hold-up) peligrosa, al caudal de la bomba. Los objetos son el tambor V-CDR, la bomba P-CDR, el mezclador MIX-SLOP y el tanque de slop TK-SLOP.

##### Agua aceitosa y drenaje pluvial

Los embudos de los drenajes de agua y de fluidos inertes y la lluvia del área pavimentada de proceso van a un separador agua-aceite (API 421). El paso solicita la lluvia de diseño de la curva IDF local (120 mm/h por defecto), el coeficiente de escorrentía (0.9) y el contenido de aceite del agua aceitosa (1 %). La lluvia es Q = C i A sobre el área pavimentada. El separador OWS envía su aceite al tanque de slop, cuando el drenaje cerrado se agrega en la misma ejecución, y su agua OWS-WATER al tratamiento de efluentes. Este sistema requiere agua entre los compuestos.

##### Tratamiento de efluentes

El paso **Fuentes de Efluente** (*Effluent Sources*) lista los productos acuosos de la planta, que son las corrientes de producto que tienen al menos 90 % de agua, y usted puede elegir hasta seis de ellas. El agua del separador agua-aceite está en la lista cuando el drenaje de agua aceitosa se agrega en la misma ejecución.

El paso **Calidad del Efluente** (*Effluent Quality*) da la DQO que DWSIM estima a partir de la demanda teórica de oxígeno de los orgánicos disueltos de las fuentes, y el aceite que estima a partir de los hidrocarburos pesados. Corrija la DQO e ingrese los sólidos suspendidos totales, el nitrógeno total Kjeldahl, el amoníaco, la alcalinidad y el pH a partir de los datos de la planta.

El paso **Tren de Tratamiento** (*Treatment Train*) propone las etapas a partir de esa calidad, y usted puede cambiarlas:

- flotación por aire disuelto cuando hay aceite;

- neutralización del pH cuando el pH está fuera del rango de 6 a 9;

- lodos activados, o un reactor UASB antes de los lodos activados cuando la DQO es mayor que 2 000 mg/L;

- un filtro terciario opcional con desinfección UV.

El tren comienza con la caracterización del afluente de los bloques de aguas residuales (vea la sección sobre la caracterización del afluente de los bloques de aguas residuales) y termina en la corriente ETP-EFFLUENT. El asistente agrega los compuestos de los bloques de aguas residuales a la simulación (y los gases del biogás cuando se elige el reactor UASB), y el tren recibe un paquete de propiedades NRTL propio, de modo que el paquete de propiedades del proceso no cambia. Los lodos activados usan el clarificador ideal dentro del bloque. El tratamiento de efluentes requiere el nivel 2 de DWSIM Patreon.

##### Agua de enfriamiento

Cada enfriador y cada condensador del proceso cuya salida está al menos 5 K por encima de la temperatura de suministro recibe un usuario de agua de enfriamiento. El paso solicita las temperaturas de suministro y de retorno (30 y 40 °C por defecto), y la vista previa da el caudal de agua de enfriamiento, la evaporación de la torre de enfriamiento y su reposición con la purga a 5 ciclos de concentración. Si la salida de un enfriador está demasiado fría para el agua de enfriamiento, la vista previa lo indica y el enfriador queda excluido.

Cada usuario es un calentador que lee su carga térmica de la corriente de energía de su enfriador, de modo que el agua de enfriamiento sigue al proceso cuando cambian sus cargas. Los retornos se unen y pasan por la torre de enfriamiento, que enfría el agua de nuevo hasta la temperatura de suministro, y la bomba P-CW y un reciclo cierran el circuito.

##### Vapor

Cada calentador y rehervidor de hasta 240 °C toma vapor del nivel más bajo que alcanza su salida: baja presión (5 bar) hasta 130 °C, media presión (12 bar) hasta 170 °C y alta presión (42 bar) hasta 240 °C. Una bomba de agua de alimentación y la caldera B-STM producen vapor en el nivel más alto que se necesita, y válvulas reductoras alimentan los niveles inferiores. Cada usuario recibe un condensador de vapor, y el condensado se recoge. El paso solicita la temperatura del agua de alimentación (105 °C por defecto). Los caudales de vapor provienen de las cargas térmicas del diagrama de flujo resuelto, de modo que no siguen al proceso si este cambia después.

##### Gas combustible

Los calentadores por encima de 240 °C son hornos de fuego directo. El gas natural pasa por el tambor separador (knock-out) V-FG y la válvula de control de presión PCV-FG hacia los quemadores de los hornos y de la caldera de vapor, cuando el vapor se agrega en la misma ejecución. El combustible de cada quemador es su carga térmica dividida por la eficiencia (85 % por defecto) y por el poder calorífico del gas natural. El asistente agrega metano a la simulación cuando falta.

##### Nitrógeno

Un compresor de aire, un posenfriador y un generador PSA producen nitrógeno de aproximadamente 99.5 %, que va a los usuarios a través de un pulmón. Cada tanque toma el nitrógeno que reemplaza el líquido que bombea hacia afuera, cada recipiente y columna toma una purga (2 Nm<sup>3</sup>/h por defecto), y usted puede agregar otros usuarios. El asistente agrega nitrógeno y oxígeno a la simulación cuando faltan.

##### Aire de instrumentos

Un compresor, un posenfriador y un pulmón alimentan las válvulas de control de la planta. DWSIM cuenta un lazo de control para cada válvula, recipiente, tanque, calentador, enfriador, intercambiador de calor, bomba y compresor del proceso, y tres para cada columna, y cada válvula de control consume 1.5 Nm<sup>3</sup>/h por defecto. Usted puede agregar otros usuarios, como los analizadores y el aire de planta.

##### Agua contra incendios

El asistente Sistema contra incendios (*Fire Water System*) construye la red FW-NET en la planta con sus valores predeterminados: hidrantes en anillo y la norma más reciente de la ubicación. El paso solicita el tipo de sistema y la ubicación, y la ventana de protección contra incendios edita la red después. El agua contra incendios requiere el nivel 3 de DWSIM Patreon.

#### Desde scripts

La FluentAPI ofrece los sistemas a través de `flowsheet.Systems`: agrega, edita y elimina sistemas, asigna objetos y áreas, lista los miembros de un sistema, y propone y aplica los sistemas que DWSIM reconoce. `flowsheet.Systems.SaveSystem(id, path)` guarda un sistema como simulación, y `CadExport.ExportSystemPFD` y `CadExport.ExportSystemDocuments` generan sus dibujos y documentos.

#### Notas y limitaciones

- Los sistemas auxiliares se dimensionan a partir de los resultados del proceso en el momento en que se ejecuta el asistente. Solo el agua de enfriamiento lee las cargas térmicas del proceso; los demás sistemas conservan los caudales de ese momento, de modo que, después de un cambio grande, ejecute el asistente de nuevo sobre una copia de la planta.

- El reactor de biopelícula de lecho móvil no se ofrece en el tratamiento de efluentes, porque su estado estacionario no converge con un clarificador separado en el primer dimensionamiento.

- El aire de instrumentos y el nitrógeno son estimaciones a partir de reglas prácticas y del recuento de equipos en el diagrama de flujo; reemplácelos con los datos del proyecto cuando los tenga.

- Los editores de objetos clásicos no tienen las filas de sistema y área. En su lugar, use el menú contextual (clic derecho) y la ventana Sistemas de la Planta (*Plant Systems*).

