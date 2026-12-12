# Planos con CADCraft

#### Normas de dibujo y cajetín

Cada plano tiene una hoja con un margen, zonas de referencia, una tabla de revisiones y un cajetín según una de tres normas:

- **ISO:** hojas de la serie A con el margen de ISO 5457 y el cajetín de ISO 7200.

- **ASME:** hojas ANSI en pulgadas según ASME Y14.1, con aprobaciones y un bloque de revisiones.

- **Petrobras:** hojas de la serie A con la leyenda de N-381 y el código de documento de N-1710.

Los planos se rotulan en osifont, la fuente libre ISO 3098 para CAD. Donde no está instalada, CADCraft los rotula con su propia fuente y DWSIM guarda el archivo de la fuente en la carpeta de salida, para que se pueda instalar. El cajetín toma los campos del diálogo:

|  |  |
|:---|:---|
| **Campo** | **En el cajetín** |
| **Empresa (*Company*)** | El propietario legal (cliente). |
| **Número de proyecto (*Project number*)** | Se antepone a cada número de documento: P-1234-PFD-001. |
| **Revisión (*Revision*) y su descripción** | El campo de revisión y la primera línea de la tabla de revisiones. |
| **Estado (*Status*)** | Preliminar, para revisión, para aprobación, aprobado, para construcción, conforme a obra, o cualquier texto. |
| **Elaborado, revisado y aprobado por (*Prepared, checked and approved by*)** | Las personas; si Elaborado por (*Prepared by*) está vacío, queda el autor de la simulación. |
| **Departamento y área (*Department and area*)** | Donde la norma tiene esos campos. |
| **Logotipo (*Logo*)** | Un plano DXF o DWG, o una imagen PNG, JPEG o BMP, escalada dentro del campo junto al propietario (ISO, ASME) o dentro del campo de la marca (Petrobras). Una imagen también va al cajetín del plano de disposición general del modelo 3D. |

Cada plano se guarda como un archivo DXF; el DWG, el PDF y el PNG que lo acompañan se pueden omitir por separado. Las herramientas de dibujo comparten estas opciones, que se guardan en la configuración.




![Un cajetín ISO completado desde el diálogo, con un logotipo.](images/screens_cad/title_block.png)

*Un cajetín ISO completado desde el diálogo, con un logotipo.*



#### Formatos de los documentos<span id="sec:document_forms" label="sec:document_forms"></span>

El botón Formato del documento... (*Document form...*) del diálogo abre los campos que comparten los formatos de los documentos. El mismo botón está en las ventanas de los estudios HAZOP y LOPA, de la Gestión del cambio y del Análisis preliminar de peligros, para que los dibujos y los informes de las herramientas de Seguridad de procesos usen los mismos datos. DWSIM guarda los campos con la configuración de las herramientas CAD.

- **Proyecto** (*Project*): la empresa propietaria del documento, el número de proyecto, el cliente, el programa, el área, el departamento, la solicitud de cambio, la confidencialidad, un campo libre y el logotipo. La lista de confidencialidad tiene los cuatro niveles de la N-381 (PÚBLICA, INTERNA, RESERVADA y CONFIDENCIAL), y puede escribir otro.

- **Revisión y responsables** (*Revision and people*): la letra o el número de la revisión actual, su estado y su descripción, y quién la elaboró, revisó y aprobó.

- **Contratista:** la empresa, el contrato, el responsable técnico, el registro y el número del documento en el contratista, que llenan el campo 18 de la N-381.

- **Revisiones anteriores** (*Earlier revisions*): las revisiones anteriores a la actual, de la más antigua a la más reciente. La primera hoja de la N-381 las lista en su índice de revisiones, y los dibujos las listan en la tabla de revisiones.

- **Pie de página de la N-381** (*Footer of N-381*): el texto al pie de la primera hoja y de la leyenda (ítem 4.3.3 de la norma). Cuando lo deja vacío, los formatos usan el texto de la norma.

Formato de los informes (*Form of the reports*) elige el formato de los archivos Word, PDF y Excel que escriben las herramientas de Seguridad de procesos:

- **Ninguno** (*None*): el diseño de DWSIM, que los informes tenían antes.

- **Petrobras N-381:** los archivos Word y PDF empiezan con la primera hoja del Anexo A (Figura A.1), con el índice de revisiones. Las páginas siguientes llevan el encabezado de la Figura A.2 cuando están en vertical y la leyenda de la Figura A.3 cuando están en horizontal. Las etiquetas del formato están en portugués, como las escribe la norma, y el texto está en Arial.

- **ISO 7200:** la primera página empieza con el encabezado de documento de la ISO 7200, y las páginas siguientes llevan una franja con el propietario, el título, el número, la revisión y la página. Las etiquetas están en inglés.

Cuando se elige un formato, los libros de Excel llevan el propietario, el título, el número y la revisión en el encabezado de página, y el número de página en el pie. El cartel del mapa de riesgos de la NR-5 lleva la leyenda de la N-381 o el encabezado de la ISO 7200 en su esquina inferior derecha. Las revisiones de un estudio se vuelven las revisiones de su informe: la primera es la emisión original (0), y las siguientes son A, B, C en la N-381 o 1, 2, 3 en la ISO 7200. El logotipo va al campo 1 de la N-381 y al campo junto al propietario en la ISO 7200. DWSIM no dibuja la marca de Petrobras, así que la empresa pone allí su propio logotipo, y DWSIM deja en blanco el campo 31 (el código QR).

#### Diagrama de flujo de proceso

Cada operación unitaria se dibuja como su símbolo de equipo donde está su icono en el diagrama de flujo, y cada corriente a lo largo de un trazado de segmentos horizontales y verticales que mantiene una separación respecto de los elementos y de las demás líneas (la separación de líneas del diálogo, en mm sobre la hoja). Las corrientes están numeradas, y una tabla de corrientes da las condiciones, los caudales y los caudales por compuesto de cada corriente en las unidades del diagrama de flujo.




![El diagrama de flujo de proceso del ejemplo de biodiésel.](images/screens_cad/pfd.png)

*El diagrama de flujo de proceso del ejemplo de biodiésel.*



#### Diagrama de tuberías e instrumentación

El P&ID agrega lo que el PFD omite: números de línea con la forma tamaño, servicio, número y aislamiento (2"-P-14-H), las boquillas de los elementos, los lazos de control con sus transmisores, controladores y válvulas de control, los indicadores locales, las válvulas de alivio y las conexiones de servicios. Una hoja de leyenda muestra los símbolos que usa el diagrama; se guarda como un PDF y un PNG propios, `name - PID legend`.




![El P&amp;ID del ejemplo de biodiésel.](images/screens_cad/pid.png)

*El P&amp;ID del ejemplo de biodiésel.*



#### Planos de equipos

Cada recipiente, columna, tanque, intercambiador, bomba y compresor recibe un plano de disposición general a partir de la geometría del modelo 3D: una vista frontal y una vista en planta a una escala estándar, las dimensiones principales, las boquillas marcadas N1, N2, etc., con una tabla de boquillas, los datos del elemento obtenidos de la simulación y sus condiciones de diseño preliminares. Estas toman la presión de diseño un 10 % por encima de la de operación (al menos 1 bar), la temperatura de diseño 25 °C por encima de la de operación, el material según la temperatura y la clase de brida según las clasificaciones de ASME B16.5.




![La disposición general de un separador gas-líquido.](images/screens_cad/ga_separator.png)

*La disposición general de un separador gas-líquido.*



#### Isométricos de tuberías

Cada línea del modelo 3D recibe un isométrico: su trazado de boquilla a boquilla, o hasta el límite de batería, en proyección isométrica y sin escala, con los codos, las bridas y las soldaduras (de taller y de campo), los carretes de hasta 12 m, la longitud real de cada tramo, las elevaciones, las coordenadas de los extremos, la dirección del flujo y una flecha que indica el norte. Junto al dibujo se incluyen los datos de la línea (condiciones de operación y de diseño preliminares, material, clase de brida, velocidad, caída de presión) y el listado de materiales.




![El isométrico de la línea de producto de biodiésel.](images/screens_cad/isometric.png)

*El isométrico de la línea de producto de biodiésel.*



#### Hojas de datos

Hay una hoja de datos para cada equipo (sus condiciones de operación corriente por corriente, los datos de proceso, las condiciones de diseño preliminares y los materiales, las dimensiones principales y las boquillas), para cada lazo de control (transmisor, controlador y válvula de control, con el coeficiente de flujo de la válvula) y para cada indicador local, en unidades métricas de ingeniería.




![La hoja de datos de una bomba.](images/screens_cad/datasheet_pump.png)

*La hoja de datos de una bomba.*



#### Plano de implantación

El plano de implantación muestra cada elemento en planta donde lo coloca el modelo 3D, con su etiqueta y sus coordenadas, el puente de tuberías con sus vanos, el límite de batería, una cuadrícula de coordenadas, las dimensiones generales, una flecha del norte y la tabla de ubicación de los equipos, a una escala estándar. También dibuja el sitio que usted construyó en DWSIM 3D: los edificios con sus nombres y una etiqueta (B-1, B-2 y así sucesivamente) que figura en la tabla de ubicación, los caminos con sus ejes, las áreas pavimentadas, las cercas y los muros, los árboles y las curvas de nivel del terreno cuando usted le dio forma. Mientras la ventana 3D todavía dibuja su propio sitio alrededor de la planta, el plano de implantación también dibuja un camino de acceso alrededor de la planta; una vez que usted adopta el sitio como objetos, el plano de implantación dibuja solamente sus caminos.




![El plano de implantación del ejemplo de biodiésel.](images/screens_cad/plot_plan.png)

*El plano de implantación del ejemplo de biodiésel.*



#### Elección de lo que se dibuja

Los planos de equipos, los isométricos y las hojas de datos listan sus elementos, líneas u hojas en el diálogo. Los que están seleccionados en el diagrama de flujo aparecen marcados, o todos cuando no hay nada seleccionado, de modo que, si se seleccionan dos elementos y se abre Exportar planos de equipos (*Export Equipment Drawings*), se dibujan esos dos. Una exportación parcial reemplaza solo las hojas de los elementos elegidos.




![Dos elementos de la lista marcados, los que están seleccionados en el diagrama de flujo.](images/screens_cad/dialog_items.png)

*Dos elementos de la lista marcados, los que están seleccionados en el diagrama de flujo.*



#### Los isométricos, el plano de implantación y el modelo 3D

Los isométricos y el plano de implantación ubican los elementos donde los tiene el modelo 3D, a partir de las posiciones guardadas con la simulación. Si el diseño se guardó en SolidCraft después de que DWSIM lo leyó por última vez, los elementos pueden haberse movido allí desde entonces: el diálogo lo indica en naranja y ofrece leer las posiciones primero, lo que requiere SolidCraft y tarda unos segundos. La exportación del modelo 3D también las lee.

Si usted mueve o cambia el tamaño de elementos en DWSIM 3D, o cambia el sitio, después de exportar el modelo 3D, el diseño en SolidCraft todavía tiene las ubicaciones anteriores. Los planos siempre usan las ubicaciones que tiene DWSIM, de modo que están actualizados, y el cuadro de diálogo indica que el modelo de SolidCraft mostrará los cambios después de la próxima exportación. Actualizar los datos del modelo 3D de la planta (*Update 3D Plant Model Data*) también lo advierte, porque una actualización de datos no mueve nada.

#### Exportar todos los planos y el conjunto de planos

Exportar todos los planos (*Export All Drawings*) genera los seis tipos de plano en una sola ejecución, en una carpeta. Si no se puede generar un tipo (un diagrama de flujo sin líneas no tiene isométricos), se informa y los demás continúan. Con *Conjunto de planos* (*Drawing set*) marcado, los PDF se encuadernan en un solo archivo, `name - drawing set.pdf`, que se abre con una lista de planos (cada plano, el elemento o la línea que muestra, la página en la que empieza y su archivo) y tiene un marcador para cada tipo de plano y para cada hoja. El conjunto de planos necesita los archivos PDF.




![Exportar todos los planos (<em>Export All Drawings</em>) sobre una exportación anterior, con el modelo 3D guardado en SolidCraft después de que DWSIM lo leyó por última vez.](images/screens_cad/dialog_all.png)

*Exportar todos los planos (<em>Export All Drawings</em>) sobre una exportación anterior, con el modelo 3D guardado en SolidCraft después de que DWSIM lo leyó por última vez.*






![La primera página de la lista de planos del ejemplo de biodiésel.](images/screens_cad/drawing_list.png)

*La primera página de la lista de planos del ejemplo de biodiésel.*



