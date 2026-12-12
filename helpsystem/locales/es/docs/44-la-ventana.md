# La ventana

Las entradas están a la izquierda y los resultados a la derecha. **Cargar caso** (*Load case*) y **Guardar caso** (*Save case*) leen y escriben todo lo que contiene la ventana en un archivo con la extensión `.dwrsc`. Si hay un archivo de caso con el nombre del diagrama de flujo, guardado junto a él, se carga cuando se abre la ventana.

#### Simulador de yacimiento

**Verificación** (*Check*) busca el shell de Linux, Python y los paquetes de OPM en el entorno de Python cuya ruta se indica, e informa lo que falta. **Instalar** (*Install*) crea el entorno y descarga OPM Flow. La ruta está dentro del entorno Linux (`~/dwsim-opm/venv` por defecto) y admite letras, dígitos y los caracteres `/ . _ - ~`.

#### Modelo de yacimiento

El modelo de yacimiento se indica por su ruta de Windows, o por una ruta dentro de WSL cuando esta comienza con `/` o `~`. La carpeta de salida del simulador de yacimientos es `rc_out` junto al modelo de yacimiento, a menos que se indique otra. **Leer el modelo de yacimiento** (*Read the reservoir model*) inicia el simulador, lista las unidades del modelo de yacimiento, sus pasos de informe, pozos y grupos, y lo detiene.

La herramienta ejecuta una copia del modelo de yacimiento (con `_RC` en su nombre) que solicita los vectores de resumen que lee el acoplamiento. El archivo original queda como estaba.

#### Diagrama de flujo

Red de tuberías de los pozos (*Pipe Network of the wells*):  
la red cuyos bloques Fuente representan a los productores.

Composición del petróleo en tanque de almacenamiento a partir de, Composición del gas del separador a partir de (*Stock tank oil composition from, Separator gas composition from*):  
dos corrientes de materia del diagrama de flujo. Solo se usan sus composiciones. Los caudales de petróleo y de gas del yacimiento son volúmenes en superficie; se convierten en moles de estas dos mezclas, y en agua cuando el pozo la produce.

Componente agua (*Water compound*):  
el componente que recibe el agua producida.

Densidad del petróleo en tanque (*Stock tank oil density*):  
convierte el volumen de petróleo en masa. Debe ser la densidad que usa el modelo de yacimiento (palabra clave `DENSITY`). Con cero, se toma del paquete de propiedades del diagrama de flujo.

#### Pozos

Cada productor del modelo de yacimiento se asocia con un bloque Fuente (*Source*) de la red. **Asociar los pozos con las fuentes por nombre** (*Map the wells to the sources by name*) llena la tabla para las fuentes cuya etiqueta contiene el nombre del pozo. Durante la ejecución, la fuente toma el flujo másico del pozo, y la presión que la red encuentra en ella es lo que vuelve al yacimiento.

#### Acoplamiento

Relajación del límite de THP (*Relaxation of the THP limit*):  
la fracción de la distancia entre el límite actual y la presión de la red que el límite avanza en cada paso. Un valor de 0.5 es un buen comienzo; con 1, se toma la presión de la red tal como es.

Mayor variación del límite de THP por paso (*Largest THP limit change per step*):  
en la unidad de presión del modelo de yacimiento. Si un límite salta por encima de lo que un pozo puede entregar, el simulador de yacimientos cierra el pozo, y el pozo sigue cerrado cuando el límite vuelve a bajar. Si se limita a unos pocos bar por paso, el caudal puede seguir al límite. Con cero, no se limita.

Reutilizar la solución del diagrama de flujo (*Reuse the flowsheet solution*):  
omite la resolución del diagrama de flujo en un paso en el que los caudales de todos los pozos cambiaron menos que esta fracción desde la última solución.

Tiempo límite de una resolución del diagrama de flujo (*Time limit of a flowsheet solve*):  
si el diagrama de flujo de un paso no se resuelve en este tiempo, el paso cuenta como fallido.

Pasos de informe por ejecutar (*Report steps to run*):  
con cero, se ejecuta el modelo de yacimiento hasta el final.

Ejecutar solo el yacimiento (*Run the reservoir alone*):  
conserva los límites de THP del modelo de yacimiento y deja fuera el diagrama de flujo. Es la referencia con la que se compara una ejecución acoplada.

#### Retornos del diagrama de flujo al yacimiento

Un retorno lee un valor del diagrama de flujo después de cada paso y lo establece en el yacimiento para el siguiente.







| **Retorno** | **Lo que establece** |
|:---|:---|
| Inyección de gas, Inyección de agua | El caudal de inyección de un grupo (`GCONINJE`; los inyectores del grupo pasan a control de grupo) o de un inyector (`WCONINJE`). |
| Límite de producción de petróleo, gas, agua o líquido | El límite de un grupo (`GCONPROD`). El simulador de yacimientos reparte el recorte entre los pozos según las reglas de grupo del modelo de yacimiento. |
| Suministro de gas de levantamiento | El caudal de gas de levantamiento de cada productor de un grupo (`WELTARG ... LIFT`), repartido por igual o según los pesos indicados. Las tablas de levantamiento de los pozos necesitan el eje de gas de levantamiento. |



El valor proviene de una corriente de materia leída como gas, como agua o como petróleo en tanque (volumen estándar), de una propiedad de cualquier objeto o de una constante. Se multiplica por el factor, se mantiene entre el mínimo y el máximo, y se le puede aplicar subrelajación. Las constantes y los límites están en las unidades del modelo de yacimiento; un máximo de cero significa sin límite. El destino es un grupo del modelo de yacimiento, o un inyector para los retornos de inyección.

#### Tablas para el modelo de yacimiento

Se pueden generar dos tablas a partir del fluido del diagrama de flujo, para que el yacimiento y la superficie trabajen con el mismo fluido.

PVT black-oil (*Black-oil PVT*):  
las palabras clave `DENSITY`, `PVTO`, `PVDG` y `PVTW`, por recombinación del petróleo en tanque con el gas del separador en cada relación gas-petróleo, llevada al punto de burbuja a la temperatura del yacimiento con el paquete de propiedades del diagrama de flujo. La densidad del petróleo en tanque de la tabla se copia en la ventana.

Tabla de levantamiento (*Lift table*):  
una tabla `VFPPROD` para una tubería de producción definida por su longitud, elevación vertical y diámetro, calculada con la operación unitaria de tubería sobre los caudales de petróleo, presiones en cabeza de pozo, cortes de agua, relaciones gas-petróleo y caudales de gas de levantamiento indicados. Los puntos en los que el pozo no puede fluir se extrapolan y se cuentan en la línea de estado.

Cada tabla se guarda como un archivo de inclusión. La tabla PVT va en la sección `PROPS` del modelo de yacimiento, en el lugar de las palabras clave que reemplaza; la tabla de levantamiento va en la sección `SCHEDULE`, antes de los controles de pozo que la usan.

#### Ejecución y resultados

**Ejecutar** (*Run*) guarda una copia privada del diagrama de flujo y trabaja sobre ella, por lo que el diagrama de flujo abierto queda como estaba y se puede seguir usando durante la ejecución. **Detener** (*Stop*) termina la ejecución después del paso actual y conserva lo que se calculó. Los resultados siguen a la ejecución:

Resumen (*Summary*):  
petróleo acumulado, caudal y presión finales, resoluciones del diagrama de flujo que tuvieron éxito y que fallaron, y las notas de la ejecución.

Campo (*Field*):  
petróleo, gas y agua de los pozos acoplados en función del tiempo, con la inyección y la presión media del yacimiento.

Pozos (*Wells*):  
caudal de petróleo y límite de THP de cada pozo en función del tiempo, y una tabla con la relación gas-petróleo, el corte de agua, la presión de fondo, el límite de THP y la presión de la red por paso.

Retornos (*Returns*):  
el valor que cada retorno tenía en vigor y el valor leído del diagrama de flujo, paso a paso.

Registro (*Log*):  
los mensajes de la ejecución.

**Exportar CSV** (*Export CSV*) escribe las tres tablas en un archivo.

#### Notas de una ejecución

Las notas de la pestaña Resumen (*Summary*) señalan lo que merece una revisión:

El diagrama de flujo no se resolvió en algunos pasos:  
en esos pasos, los límites de THP y los retornos conservaron los valores del último paso correcto. La copia del diagrama de flujo se vuelve a cargar antes del siguiente paso. Una Red de tuberías (*Pipe Network*) se resuelve mal con caudales muy bajos; los pozos que el modelo de yacimiento reduce a un caudal pequeño pueden perder producción mientras el límite se mantiene en el valor del último paso correcto.

El yacimiento inyectó menos que el objetivo:  
el inyector está cerrado o en su límite de presión.

El límite nunca actuó:  
el grupo se mantuvo por debajo del límite durante toda la ejecución.

Pozos que dejaron de producir:  
con el paso en el que cada uno se detuvo.

