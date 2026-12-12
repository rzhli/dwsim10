# Resumen

El menú CAD (*CAD Tools*) de la ventana del diagrama de flujo convierte una simulación resuelta en los documentos del diseño de una planta: un modelo 3D de la planta, construido en SolidCraft, y los planos del proceso y de sus equipos, dibujados en CADCraft. Los planos son el diagrama de flujo de proceso (PFD), el diagrama de tuberías e instrumentación (P&ID), un plano de disposición general de cada equipo, un isométrico de cada línea, las hojas de datos y el plano de implantación. El menú y sus diálogos son los mismos en la interfaz Clásica y en la multiplataforma.

SolidCraft y CADCraft son programas independientes que se instalan por separado; CADCraft también viene en la suite ArtCraft, junto a SolidCraft. DWSIM controla sus programas de línea de comandos, `solidcraft-cli` y `cadcraft-cli`, y no enlaza ninguna parte de ellos, de modo que una herramienta solo funciona donde su programa está instalado. DWSIM busca cada programa en la carpeta elegida en un diálogo del menú CAD, luego en la carpeta indicada por la variable de entorno `SOLIDCRAFT_HOME` o `CADCRAFT_HOME`, luego en las carpetas de instalación habituales y en el `PATH`.

|  |  |
|:---|:---|
| **Elemento del menú** | **Qué hace** |
| **Exportar modelo 3D de la planta (*Export 3D Plant Model*)** | Construye el modelo 3D del diagrama de flujo y lo guarda como un diseño de SolidCraft, un archivo STEP, imágenes, la lista de líneas, el listado de materiales y un visor web. |
| **Actualizar los datos del modelo 3D de la planta (*Update 3D Plant Model Data*)** | Envía los datos de operación del diagrama de flujo resuelto al modelo 3D sin volver a construirlo. |
| **Restablecer la disposición 3D de la planta (*Reset 3D Plant Layout*)** | Olvida las posiciones de los elementos movidos en SolidCraft, de modo que el siguiente modelo vuelve a seguir el dibujo del diagrama de flujo. |
| **Exportar diagrama de flujo de proceso (*Export Process Flow Diagram*)** | El PFD con su tabla de corrientes. |
| **Exportar P&ID (*Export P&ID*)** | El P&ID con los números de línea, los lazos de control, los indicadores, las válvulas de alivio y una hoja de leyenda. |
| **Exportar planos de equipos (*Export Equipment Drawings*)** | Un plano de disposición general de cada recipiente, columna, tanque, intercambiador, bomba y compresor. |
| **Exportar isométricos de tuberías (*Export Piping Isometrics*)** | Un isométrico de cada línea del modelo 3D, con los datos de la línea y su listado de materiales. |
| **Exportar hojas de datos (*Export Data Sheets*)** | Una hoja de datos para cada equipo, cada lazo de control y cada indicador local. |
| **Exportar plano de implantación (*Export Plot Plan*)** | El plano de implantación del modelo 3D con las coordenadas de los equipos. |
| **Exportar todos los planos (*Export All Drawings*)** | Todos los planos anteriores en una sola ejecución, reunidos en un único PDF con el juego de planos. |

#### El diálogo de una herramienta

Cada elemento del menú abre un diálogo antes de ejecutarse. Los grupos que muestra dependen de la herramienta:

- **Programa (*Program*):** la carpeta de SolidCraft o de CADCraft que encontró DWSIM, y la versión de su programa de línea de comandos. Examinar... (*Browse...*) elige otra carpeta. Si la versión es más antigua que las versiones con las que se hicieron las exportaciones (SolidCraft 0.30, CADCraft 0.17), se muestra en naranja: la herramienta igualmente se ejecuta, pero algunas partes de la exportación pueden fallar.

- **Salida (*Output*):** la carpeta de salida, o el archivo DXF de un plano de una sola hoja, y si se abre el resultado cuando la herramienta termina. La elección se guarda con la simulación, de forma relativa a su carpeta cuando está dentro de ella, de modo que la siguiente exportación de la misma simulación va al mismo lugar.

- **Plano y Cajetín (*Drawing*, *Title block*):** la norma de dibujo, los archivos que se guardan y los campos del cajetín, que se describen más abajo junto con los planos.

- **Elementos por dibujar (*Items to draw*):** en las herramientas que dibujan una hoja por elemento o por línea, la lista entre la cual se elige.

- **Modelo 3D (*3D model*):** en los isométricos y en el plano de implantación, indica si el modelo 3D cambió en SolidCraft desde la última vez que DWSIM lo leyó.

- **Valores predeterminados (*Defaults*):** vuelve a poner las opciones del diálogo y su salida en sus valores predeterminados.




![El diálogo del diagrama de flujo de proceso, con el cajetín completado.](images/screens_cad/dialog_pfd.png)

*El diálogo del diagrama de flujo de proceso, con el cajetín completado.*



#### Archivos de una exportación anterior

Cuando una exportación reemplazaría los archivos de una anterior, el primer clic en Exportar (*Export*) los lista y convierte el botón en Reemplazar (*Replace*); el segundo clic ejecuta la herramienta. Si un plano se editó en CADCraft o en otro programa de CAD, pierde esas ediciones cuando se reemplaza, por lo que el diálogo ofrece conservar los archivos antiguos: marque *Conservar los archivos antiguos* (*Keep the old files*) y se moverán a una carpeta llamada Superseded, con la fecha y la hora, junto a los nuevos. El modelo 3D queda fuera de esta verificación, porque volver a exportarlo es la forma de actualizarlo y los elementos movidos en SolidCraft se conservan.

#### Progreso y cancelación

Una herramienta se ejecuta en segundo plano, de modo que DWSIM queda libre mientras SolidCraft o CADCraft trabaja. Una ventana pequeña muestra el paso en que está la herramienta (en las herramientas que dibujan muchas hojas, qué hoja de cuántas) y el tiempo transcurrido. Cancelar (*Cancel*) cierra SolidCraft o CADCraft de inmediato y termina la herramienta; lo que se terminó queda en la carpeta de salida. Cuando la herramienta termina, la ventana indica lo que sucedió y puede abrir la carpeta de salida, y los mensajes del diagrama de flujo listan los archivos guardados y todo lo que quedó fuera. Si cierra la ventana, la herramienta sigue ejecutándose.




![La ventana de progreso durante un renderizado.](images/screens_cad/progress.png)

*La ventana de progreso durante un renderizado.*



