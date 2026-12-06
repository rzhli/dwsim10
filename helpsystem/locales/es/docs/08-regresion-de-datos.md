# Regresión de datos

![](images/screens64/Regression01.png)



La utilidad Regresión de datos (*Data Regression*) permite hacer la regresión de datos binarios experimentales para determinar los parámetros de interacción de los siguientes modelos:

- PC-SAFT

- Peng-Robinson

- Peng-Robinson-Stryjek-Vera 2

- Soave-Redlich-Kwong

- UNIQUAC

- NRTL

- Lee-Kesler-Plöcker

El intervalo predeterminado del parámetro de Lee-Kesler-Plöcker es de 0.5 a 4, que abarca el hidrógeno y los gases ligeros con hidrocarburos pesados; comience con el valor que muestra el editor de parámetros.

Se admiten los siguientes conjuntos de datos:

- VLE: temperatura y fracciones molares (Txy)

- VLE: presión y fracciones molares (Pxy)

- VLE: temperatura, presión y fracciones molares (TPxy)

- LLE: temperatura y fracciones molares (Txx)

- LLE: presión y fracciones molares (Pxx)

- LLE: temperatura, presión y fracciones molares (TPxx)

La utilidad Regresión de datos también tiene algunas funciones adicionales útiles, como:

- Cálculo de los valores iniciales de los parámetros binarios con la información de la estructura UNIFAC/MODFAC

- Cálculo de los datos experimentales que faltan con modelos/parámetros binarios conocidos, para determinar los parámetros de otros modelos

- Selección del método de optimización

- Selección de la función objetivo (*Objective Function*) (mínimos cuadrados de temperatura/presión más fracciones de vapor)

La utilidad Regresión de datos también permite cargar y guardar un estudio/caso de regresión para usarlo más adelante. Actualmente no es posible exportar los parámetros binarios generados a una simulación o a una base de datos - tendrá que hacerlo manualmente.

#### Regresión de datos - Procedimiento

En este ejemplo haremos la regresión de datos experimentales Txy para determinar los parámetros de interacción UNIQUAC del sistema binario 1-propanol/agua.

###### Título y descripción

Introduzca un título y una descripción para su caso de regresión.




![](images/screens64/Regression002.png)



###### Selección de compuestos

Seleccione los compuestos 1-Propanol y Water en los cuadros combinados correspondientes.




![](images/screens64/Regression003.png)



###### Selección del modelo

Seleccione UNIQUAC en el cuadro combinado Thermo Model. En la tabla de abajo puede introducir sus propias estimaciones iniciales de los parámetros binarios, para ayudar al optimizador a encontrar los valores que minimizan la diferencia entre los valores calculados y los experimentales. También puede usar la información de la estructura UNIFAC para estimar los valores iniciales mediante los modelos UNIFAC y/o UNIFAC modificado.

Si la opción ***Usar modelo de fase vapor ideal*** (*Use Ideal Vapor Phase Model*) está marcada, DWSIM calculará las fugacidades de la fase vapor con el modelo ideal ( $\phi=1$ ); de lo contrario, las calculará con la EOS de Peng-Robinson.




![](images/screens64/Regression004.png)



###### Introducción de los datos experimentales

En la sección ’Datos experimentales’ (*Experimental Data*), seleccione el tipo de datos (Txy) y las unidades de temperatura y presión. x1, x2 e y1 siempre estarán en fracciones molares.

Introduzca sus datos experimentales en la tabla de abajo. Si seleccionó el tipo de datos Txy, la presión solo se debe indicar en la primera celda de la columna correspondiente. Lo mismo se aplica a los datos Pxy: introducirá todas las presiones, y la temperatura solo se debe indicar en la primera celda.




![](images/screens64/Regression005.png)



###### Borrado de celdas y filas

DWSIM solo acepta la última línea en blanco. Si desea quitar datos de la tabla, pulse la tecla "Del" después de seleccionar las celdas que desea borrar. Para quitar una fila completa, seleccione todas las celdas de la fila y pulse "Shift+Del".

###### Cálculo de los datos que faltan

DWSIM puede "completar" su conjunto de datos experimentales con modelos cuyos parámetros de interacción son conocidos. Supongamos, por ejemplo, que desea agregar algunos pares de datos, pero solo tiene la fracción molar de la fase líquida y la presión. En este caso, puede usar DWSIM para estimar la fracción molar de la fase vapor y la temperatura que faltan.




![](images/screens64/Regression009.png)



Para estimar los datos que faltan, seleccione las celdas correspondientes, haga clic con el botón derecho del ratón y seleccione el modelo que desea usar para calcular los valores. Entonces DWSIM completará las celdas seleccionadas con los datos calculados.




![](images/screens64/Regression008.png)



###### Regresión de los datos

En la sección "Parámetros de la regresión" (*Regression Parameters*), seleccione el método de optimización en el cuadro combinado "Método" (*Method*) y la Función objetivo (*Objective Function*) en el cuadro combinado correspondiente. Actualmente solo está disponible la función objetivo de mínimos cuadrados (Least Squares). Aquí tendrá las siguientes opciones:

- Least Squares (min T/P): minimiza SOLO la diferencia entre las presiones/temperaturas calculadas y las experimentales

- Least Squares (min y): minimiza SOLO la diferencia entre las fracciones molares de la fase vapor calculadas y las experimentales

- Least Squares (min T/P+y): minimiza la diferencia entre las presiones/temperaturas calculadas y las experimentales más las fracciones molares de la fase vapor

  


![](images/screens64/Regression006.png)



Ahora haga clic en "Ejecutar regresión" (*Run Regression*). Entonces DWSIM ejecutará el optimizador para encontrar los valores óptimos de los parámetros binarios con los datos que proporcionó. DWSIM le avisará cuando termine, y después podrá guardar su caso de regresión para usarlo más adelante.

IMPORTANTE: los parámetros de interacción calculados no se copian a las bases de datos de BIP - sus valores solo se "muestran" en el cuadro de texto de resultados. Tendrá que introducirlos manualmente en su simulación.




![](images/screens64/Regression009.png)



Los archivos de Regresión de datos de DWSIM tienen la extensión ".dwrsd".




![](images/screens64/Regression010.png)



#### Búsqueda de datos de equilibrio de fases binarios

La utilidad Regresión de datos (*Data Regression*) incluye una búsqueda integrada de conjuntos de datos experimentales de equilibrio de fases binarios, respaldada por una caché sin conexión de los datos de mezclas de NIST ThermoML. Ábrala desde la ventana Regresión de datos mediante **Search Online \> Search ThermoML Archive**.

Puede hacer consultas por uno o dos identificadores de compuesto (nombre, número CAS o InChIKey) y, opcionalmente, filtrar por tipo de datos (VLE / LLE / SLE), método de medición (celda estática, ebullómetro, GC de espacio de cabeza, DSC, etc.) e intervalo de temperatura o de presión. Los resultados se ordenan por número de puntos experimentales, para que los conjuntos de datos más informativos aparezcan primero.

Cada resultado muestra el par de componentes, el tipo de equilibrio de fases, el número de puntos, los intervalos de T/P, el método de medición y la cita bibliográfica completa enriquecida con Crossref (autores, revista, año, DOI). Al hacer doble clic en un resultado, el conjunto completo de puntos experimentales se carga directamente en la tabla de regresión: temperatura, presión, fracciones molares de la fase líquida (x) y, para los conjuntos de datos VLE, fracciones molares de la fase vapor (y). Entonces la tabla queda lista para el ajuste de parámetros con cualquiera de los modelos termodinámicos admitidos (PC-SAFT, Peng-Robinson, PRSV2, SRK, UNIQUAC, NRTL, Lee-Kesler-Plöcker).

Al igual que con el importador de compuestos puros, el archivo LiteDB subyacente se guarda en caché localmente en` %LOCALAPPDATA%/DWSIM/PhaseEquilibrium` y se descarga en el primer uso. Después, las búsquedas se realizan completamente sin conexión.

