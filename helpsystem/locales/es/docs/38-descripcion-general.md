# Descripción general

El importador de simulaciones lee un caso creado en otro simulador de procesos y construye el mismo diagrama de flujo en DWSIM: los compuestos, el paquete de propiedades, las corrientes con sus condiciones, las operaciones unitarias con sus especificaciones y las conexiones entre ellas. Luego resuelve el diagrama de flujo y, cuando el archivo de origen contiene resultados, compara las dos soluciones corriente por corriente.

El importador forma parte de la edición Patreon y está disponible para todos los niveles de membresía. Es el elemento **Importar archivos de otros simuladores de procesos** (*Import files from other process simulators*) del menú **Archivo** (*File*), en las interfaces clásica y multiplataforma. En la interfaz multiplataforma, el menú pertenece a la ventana de la simulación, de modo que el elemento aparece cuando hay un diagrama de flujo abierto.

El importador lee los archivos directamente. Se desarrolló sin la interfaz de programación (API) de ninguno de los otros programas, y no necesita que ninguno de ellos esté instalado en la computadora. Los nombres de los simuladores son marcas registradas de sus propietarios.

#### Archivos que se pueden importar







| **Simulador** | **Archivo** | **Cómo obtenerlo** |
|:---|:---|:---|
| Aspen Plus | `.bkp` | En Aspen Plus, guarde el caso como archivo de respaldo (backup). El formato de documento (`.apw`) es binario y primero se debe exportar como respaldo. |
| Aspen HYSYS | `.xml` | En HYSYS, guarde el caso como XML. El formato de caso (`.hsc`) es binario y primero se debe guardar como XML. |
| AVEVA Process Simulation | `.simx` | El archivo de la simulación tal como está. |
| CHEMCAD | `.cc7`, `.xlsx` | El archivo de la simulación de CHEMCAD 7 tal como está. Para CHEMCAD 8 y NXT, cuyo archivo de simulación (`.ccsim`) no se puede leer, envíe el informe de la simulación a Excel con la topología, la termodinámica, los resúmenes de los equipos y las composiciones de las corrientes, e importe el libro. |
| COCO (COFE) | `.fsd` | El documento del diagrama de flujo tal como está. |
| PRO/II | `.prz`, `.inp` | El archivo comprimido del caso, que contiene su archivo de palabras clave, o el archivo de palabras clave exportado desde PRO/II. |



El importador reconoce el formato por el contenido del archivo, de modo que un archivo renombrado se sigue reconociendo. Cuando un archivo es de un programa conocido y no se puede leer tal como está, la primera página del asistente indica cómo exportarlo.

#### Qué produce una conversión

Un caso convertido es una simulación común de DWSIM, guardada como un archivo `.dwxmz`. El archivo de origen no se modifica. Cada decisión de la conversión se muestra antes de construir nada, con uno de cuatro estados:

Converted:  
(convertida) la unidad tiene un equivalente directo en DWSIM y toma la especificación del origen tal como está.

Approximate:  
(aproximada) la unidad se convirtió con una diferencia que las observaciones explican, por ejemplo una ecuación de estado modificada que se reemplazó por la estándar, o una especificación tomada de las corrientes resueltas del origen.

Suggested:  
(sugerida) la elección provino del Asistente de IA y se debe revisar.

Not converted:  
(no convertida) DWSIM no tiene un equivalente definido para la unidad, o su especificación no se pudo traducir. Un marcador de posición ocupa su lugar.

Una unidad que queda como marcador de posición no se calcula. Las corrientes que salen de ella conservan los valores que el archivo de origen tiene para ellas, para que el resto del diagrama de flujo se pueda construir y resolver de todos modos.

