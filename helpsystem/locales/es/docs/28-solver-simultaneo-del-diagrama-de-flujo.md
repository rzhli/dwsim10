# Solver simultáneo del diagrama de flujo

#### Descripción general {#descripción-general-24}

El solver secuencial-modular hace converger un diagrama de flujo un bloque a la vez: cada reciclo itera sobre su propia corriente de corte (por sustitución sucesiva o con aceleración de Wegstein o de Broyden), y cada ajuste ejecuta su propio lazo, anidado dentro de los lazos de reciclo que lo rodean. En los diagramas de flujo donde varios reciclos comparten compuestos, o donde un ajuste actúa sobre una variable dentro de un reciclo, los lazos anidados interactúan y pueden requerir muchas pasadas o no converger.

El **solver simultáneo del diagrama de flujo** (edición Patreon) hace converger a la vez todos los reciclos, reciclos de energía y ajustes del diagrama de flujo. Las operaciones unitarias se calculan exactamente igual que antes, con sus propios modelos; solo cambia la iteración externa.

La edición Patreon también tiene un **solver orientado a ecuaciones** (Sección [Solver orientado a ecuaciones](#sec:equation_oriented)), que resuelve las ecuaciones de las propias operaciones unitarias junto con los reciclos y los ajustes, como un único sistema. La Sección [Elección de un solver](#sec:choosing_solver) compara los tres.

#### Selección de la estrategia del solver

La estrategia es una propiedad del diagrama de flujo y se guarda con él:







| **Interfaz** | **Dónde** |
|:---|:---|
| Clásica (Windows) | Botón `Solver:` de la barra de herramientas del diagrama de flujo, junto al botón de ajuste simultáneo |
| Multiplataforma | Menú `Solver > Solver Strategy` |



###### Secuencial-modular (*Sequential-Modular*)

Es la estrategia predeterminada, y la estrategia con la que se abre todo archivo guardado con una versión anterior. Los reciclos y los ajustes convergen mediante sus propios bloques.

###### Simultánea (*Simultaneous*)

Toda resolución en estado estacionario del diagrama de flujo se entrega al solver simultáneo.

###### Automático (*Auto*)

El solver simultáneo toma el diagrama de flujo cuando ya lo ha resuelto una vez (conserva la solución de la resolución anterior; véase más adelante) o cuando un ajuste actúa dentro de un reciclo, donde el solver secuencial anida sus lazos; en los demás casos se ejecuta el solver secuencial.

Si usted no tiene una membresía de Patreon, el registro lo indica y se ejecuta el solver secuencial. Las simulaciones dinámicas siempre se resuelven de forma secuencial, una pasada por paso de tiempo.

#### Método

##### Incógnitas y ecuaciones

Las incógnitas $\mathbf{x}$ son el estado de cada corriente de corte (temperatura, presión y el flujo másico de cada compuesto), cada flujo de energía reciclado y cada variable manipulada de un ajuste. Si DWSIM calcula una corriente de corte a partir de su presión y su entalpía, esa corriente usa su entalpía másica en lugar de la temperatura, porque una temperatura escrita en ella se ignoraría y, en dos fases, no fija el estado. Estas son las corrientes de un único compuesto y todas las corrientes de un paquete de propiedades que trata sus mezclas como un solo fluido (las mezclas incompresibles de CoolProp, entre ellas una solución de bromuro de litio). La función $\mathbf{g}(\mathbf{x})$ es una pasada secuencial del diagrama de flujo sin los bloques de reciclo y de ajuste: el solver escribe $\mathbf{x}$ en las corrientes de corte y en las variables manipuladas, las operaciones unitarias se calculan en el orden habitual, y la pasada devuelve las corrientes de corte recalculadas y las variables controladas. Los residuos son


<a id="eq:simultaneous_residuals"></a>

\[
\mathbf{r}(\mathbf{x}) =
\begin{bmatrix}
\mathbf{g}_{\mathrm{tear}}(\mathbf{x}) - \mathbf{x}_{\mathrm{tear}} \\
y_{\mathrm{adjust}}(\mathbf{x}) - y_{\mathrm{target}}
\end{bmatrix} = \mathbf{0}\tag{1}
\]


y un reciclo o un ajuste se considera convergido con las tolerancias fijadas en su propio bloque, según las mismas reglas que aplica el bloque.

##### Iteración de Newton

El sistema se resuelve con un método de Newton amortiguado,


<a id="eq:simultaneous_newton"></a>

\[
\mathbf{J}\,\Delta\mathbf{x} = -\mathbf{r}(\mathbf{x}_k), \qquad
\mathbf{x}_{k+1} = \mathbf{x}_k + \lambda\,\Delta\mathbf{x}\tag{2}
\]


con una búsqueda lineal con retroceso sobre $\lambda$, límites al cambio de cada variable en un paso y caudales que se mantienen no negativos. La primera matriz es menos la identidad para las variables de corte, de modo que el primer paso es un simple paso de sustitución sucesiva, más una columna de diferencias finitas por cada ajuste. Luego, las actualizaciones de Broyden dan forma a la matriz a partir de las pasadas que la iteración realiza de todos modos. Solo se construye un jacobiano completo por diferencias finitas cuando la búsqueda lineal falla con la matriz actualizada, o cuando la matriz es singular, lo que ocurre cuando la variable controlada de un ajuste está aguas arriba de su variable manipulada a través de una corriente de corte (las columnas de menos la identidad no contienen ninguna derivada de ella). Sus columnas se evalúan en paralelo sobre copias del diagrama de flujo en memoria; si hay una operación unitaria CAPE-OPEN en el lazo, se evalúan una tras otra sobre el propio diagrama de flujo, porque el componente responde a una llamada a la vez y una copia de él falla en su primera resolución. Cuando el jacobiano se debe construir de nuevo en la misma resolución, las columnas que mueven conjuntos disjuntos de residuos en el primero se perturban juntas, con una pasada por grupo.

##### Arranque en caliente

La solución, y el jacobiano cuando se construyó uno, se guardan con el diagrama de flujo. La siguiente resolución, en la misma sesión o después de abrir de nuevo el archivo, parte de ellos, y un pequeño cambio en una alimentación suele converger en una o dos iteraciones. Si el punto actual no se puede evaluar (una operación unitaria falla), el solver prueba la solución guardada y luego puntos situados a mitad y a un cuarto del camino hacia ella.

##### Confirmación

Cuando la resolución converge, el solver vuelve a leer las corrientes de corte del diagrama de flujo y ejecuta una pasada más. Si una respuesta no cierra en esa pasada (porque una operación unitaria transmite un estado de una pasada a la siguiente), se resuelve de nuevo desde allí, y se entrega al solver secuencial si todavía no cierra.

##### Cuando la resolución no converge

###### Reinicio

Si una resolución que partió de la matriz de sustitución se detiene en el umbral de ruido (véase más adelante), comienza de nuevo desde el mismo punto con un jacobiano por diferencias finitas. Los dos arranques siguen caminos distintos, y el ruido de una columna puede detener a uno de ellos antes de alcanzar las tolerancias y no al otro. Cuando el reinicio tampoco cierra, el diagrama de flujo vuelve a la primera respuesta.

###### Recurso alternativo

Si una resolución no converge, se entrega al solver secuencial, y el registro lo indica.

###### Umbral de ruido

Las columnas y otras operaciones unitarias que iteran internamente devuelven resultados con un pequeño ruido. Cuando la búsqueda lineal deja de avanzar, después de haberse construido un jacobiano por diferencias finitas, y cada error está dentro de diez veces su tolerancia, el solver se detiene en el mejor punto, sin entregar el diagrama de flujo al solver secuencial, y el registro indica cuántas veces se superó la tolerancia; afloje las tolerancias de los reciclos o de los ajustes, o ajuste más las tolerancias de convergencia de las columnas. Si una matriz formada por actualizaciones de Broyden desde el arranque por sustitución deja de avanzar, primero se reemplaza por un jacobiano por diferencias finitas.

###### Especificaciones sin estado estacionario

Cuando el jacobiano por diferencias finitas está cerca de ser singular (número de condición mayor que $10^{8}$), es posible que las especificaciones no fijen ningún estado estacionario, o que fijen muchos (un lazo cerrado cuyo inventario no fija nada). El registro lo indica y nombra las variables de reciclo o de ajuste a lo largo de la dirección singular, que son las que se deben verificar.

#### Mensajes

Cuando una resolución converge, escribe una línea en el registro con el número de iteraciones de Newton, las pasadas sobre el diagrama de flujo, las columnas del jacobiano construidas (si las hay), si partió en caliente y el tiempo empleado. Cuando una resolución no converge, emite una advertencia con el motivo y lo que se debe cambiar.

#### Desempeño

El número de pasadas depende de la intensidad con la que interactúan los reciclos. Con tolerancias estrictas (0.01 K, 0.1 Pa y $10^{-4}$ kg/s en cada reciclo):







| **Caso** | **Secuencial** | **Simultáneo** |
|:---|---:|---:|
| Problema de Cavett, caudales de corte reducidos a la mitad y 10 K más calientes | 25 pasadas | 11 pasadas |
| Producción de biodiésel (ajuste dentro de un reciclo), alimentaciones $\times$ 1.2 | no converge | 8 pasadas |



En 59 diagramas de flujo de los ejemplos y de la biblioteca de casos, resueltos tal como se guardaron y de nuevo después de un cambio en las alimentaciones, ambos solvers cerraron todos los reciclos y ajustes y coincidieron dentro de las tolerancias; la única excepción fue un diagrama de flujo que estaba cerca de no tener estado estacionario, en el que ambos se detuvieron en puntos distintos dentro de la tolerancia. En los diagramas de flujo con un único reciclo débilmente acoplado, el solver secuencial es igual de rápido.

#### Limitaciones

- Los bloques Spec configurados para ejecutarse después del diagrama de flujo no se repiten dentro de cada pasada; los bloques Spec asociados a un objeto sí se repiten.

- Los reciclos y ajustes marcados como solo dinámicos quedan fuera del sistema en estado estacionario, igual que en el solver secuencial.

- Si la variable manipulada de un ajuste no afecta a su variable controlada en estado estacionario, el sistema se vuelve singular, y ninguno de los dos solvers lo cierra.

- Ninguno de los dos solvers alcanza una tolerancia inferior al ruido de las operaciones unitarias que iteran internamente.

- Si hay una operación unitaria CAPE-OPEN (una columna de ChemSep) en un lazo, el jacobiano se construye una columna a la vez, y una resolución puede detenerse algunas veces por encima de las tolerancias, en la resolución de la propia convergencia de la columna.

#### Especificaciones de diseño, optimización y reconciliación de datos

Con el solver simultáneo, el diagrama de flujo convergido es un modelo que se puede resolver para alcanzar objetivos, optimizar y ajustar a datos de planta (edición Patreon). Los tres problemas se configuran en una sola ventana, **Especificaciones de diseño, optimización y reconciliación** (*Design Specifications, Optimization and Reconciliation*), que se abre desde el menú `Flowsheet Analysis` en la interfaz clásica y desde el menú `Tools` en la multiplataforma. Cada fila de sus tablas elige un objeto y una de sus propiedades en listas; los números se escriben y se muestran en las unidades del diagrama de flujo. El problema, con los resultados de su última ejecución, se guarda con el archivo.

Las figuras siguientes provienen de una planta de flash: dos alimentaciones de hidrocarburos que se mezclan, se enfrían y se separan en vapor y líquido.

##### Especificaciones de diseño



<a id="fig:simultaneous_specifications"></a>
![Especificaciones de diseño: la fracción molar de metano del vapor llevada a su valor objetivo mediante la temperatura de salida del enfriador.](images/screens_simultaneous/editor_specifications.png)

*Figura 1: Especificaciones de diseño: la fracción molar de metano del vapor llevada a su valor objetivo mediante la temperatura de salida del enfriador.*



Una especificación de diseño pide que una propiedad alcance un valor objetivo; el solver lo alcanza moviendo las propiedades listadas en **Variables manipuladas** (*Manipulated variables*), dentro de sus límites, tantas como especificaciones haya (Figura [1](#fig:simultaneous_specifications)). Hace el trabajo de un bloque de ajuste sin el bloque: cada especificación añade la ecuación


<a id="eq:simultaneous_specification"></a>

\[
y_{\mathrm{spec}}(\mathbf{x}) - y_{\mathrm{target}} = 0\tag{3}
\]


a los residuos de la Ecuación [1](#eq:simultaneous_residuals), y cada variable manipulada añade una incógnita, de modo que las especificaciones se cumplen juntas, y junto con los reciclos, en lugar de un lazo dentro de otro. Se emparejan con las variables como un conjunto; una especificación no está ligada a una variable.

###### Objetivo y tolerancia

El objetivo está en las unidades mostradas. Una tolerancia vacía equivale a $10^{-6}$ del objetivo, o de 1 cuando el objetivo es menor.

###### Cuándo se cumplen

En cada resolución en estado estacionario con la estrategia del solver en Simultánea o Automático (Automático usa el solver simultáneo siempre que hay especificaciones activas), mientras **Cumplir las especificaciones en cada resolución del solver simultáneo** (*Meet the specifications on every solve of the simultaneous solver*) esté marcada. La línea debajo de la casilla indica si se cumplen y, cuando no se cumplen, por qué no. Si una resolución con especificaciones no converge, se informa como fallida: el solver secuencial no conoce las especificaciones, de modo que el diagrama de flujo no se le entrega. El motivo habitual es un objetivo inalcanzable dentro de los límites de las variables, y el mensaje nombra la variable que quedó en su límite. Con **Resolver el diagrama de flujo como un único sistema de ecuaciones (orientado a ecuaciones)** (*Solve the flowsheet as one system of equations (equation-oriented)*) marcada, las especificaciones son ecuaciones del solver orientado a ecuaciones (Sección [Solver orientado a ecuaciones](#sec:equation_oriented)).

##### Optimización



<a id="fig:simultaneous_optimization"></a>
![Optimización: el producto líquido, menos la mitad de la alimentación pesada que lo produce, maximizado mediante el caudal de la alimentación pesada, con un límite superior para el líquido.](images/screens_simultaneous/editor_optimization.png)

*Figura 2: Optimización: el producto líquido, menos la mitad de la alimentación pesada que lo produce, maximizado mediante el caudal de la alimentación pesada, con un límite superior para el líquido.*



La optimización mueve propiedades de las alimentaciones y de las unidades, las **Variables**, dentro de sus límites, para maximizar o minimizar un objetivo del diagrama de flujo convergido, con límites para otras propiedades como **Restricciones** (*Constraints*):


<a id="eq:simultaneous_optimization"></a>

\[
\max_{\mathbf{u}}\ \mathrm{or}\ \min_{\mathbf{u}}\ f\left(\mathbf{y}(\mathbf{u})\right)
\quad \mathrm{subject\ to} \quad
\mathbf{u}_{L} \le \mathbf{u} \le \mathbf{u}_{U}, \qquad
\mathbf{c}_{L} \le \mathbf{c}(\mathbf{u}) \le \mathbf{c}_{U}\tag{4}
\]


donde $\mathbf{y}$ y $\mathbf{c}$ son propiedades del diagrama de flujo resuelto en $\mathbf{u}$, con sus reciclos cerrados y sus especificaciones de diseño cumplidas. Si los dos límites de una restricción son iguales, la restricción es una igualdad.

###### Objetivo

Cada fila de **Términos del objetivo** (*Objective terms*) es una propiedad. Si el cuadro de la expresión está vacío, el objetivo es la suma de los términos multiplicados por sus pesos, y cada peso es por unidad mostrada. Con una expresión, cada término entra por su **Nombre** (*Name*), en las unidades de su fila (las unidades en las que se mostraba la propiedad cuando se eligió), y los pesos no se usan: `50.0*L - 0.02*Q`, `(x - 0.95)^2`, `max(a, b)`. La expresión se escribe en el lenguaje del bloque Spec. Dos de sus reglas cambian un número sin dar error, y la línea debajo del cuadro las señala: un signo menos inicial tiene mayor precedencia que la potencia, por lo que `-x^2` es $(-x)^2$ (escriba `0.0 - x^2`), y dos números enteros se dividen como números enteros, por lo que `1/2` es 0 (escriba `1.0/2.0`). La Figura [2](#fig:simultaneous_optimization) maximiza `L - 0.5*F`, el producto líquido menos la mitad de la alimentación pesada, ambos en kg/h.

###### Método

Programación cuadrática secuencial con región de confianza. En cada punto, el gradiente del objetivo y las restricciones linealizadas provienen de las sensibilidades de las operaciones unitarias donde estas lo permiten, y de diferencias finitas en los demás casos; un modelo cuadrático, cuya curvatura se construye con actualizaciones BFGS, se resuelve con el método de punto interior sin resolver el diagrama de flujo, y el diagrama de flujo se resuelve una vez en el paso que el modelo propone. Si un paso no mejora lo suficiente el objetivo y las restricciones a la vez, se rechaza y la región de confianza se reduce.

###### Configuración y resultados

**Número máximo de iteraciones** (*Maximum iterations*); **Tolerancia** (*Tolerance*), el cambio relativo del objetivo por debajo del cual la optimización se detiene; **Tolerancia de las restricciones** (*Constraint tolerance*), la violación relativa permitida; y si las derivadas provienen de las sensibilidades. **Ejecutar** (*Run*) inicia la optimización y **Detener** (*Stop*) la termina antes de su siguiente iteración. La línea debajo de los botones indica las iteraciones, las resoluciones del diagrama de flujo, el tiempo, el objetivo al final y al inicio, y la mayor violación de las restricciones; el registro lista cada término, variable y restricción en las unidades del diagrama de flujo. El diagrama de flujo queda en el mejor punto encontrado. Un objetivo elevado al cuadrado, como una desviación respecto a un valor objetivo, cumple la tolerancia solo con su raíz cuadrada en la propia desviación: ajuste más la tolerancia (a $10^{-10}$, por ejemplo) para reducir la desviación a $10^{-5}$.

##### Reconciliación de datos



<a id="fig:simultaneous_reconciliation"></a>
![Reconciliación de datos: cinco flujos másicos medidos con una desviación estándar del 1 %, el del líquido desviado 12 desviaciones estándar, reconciliados moviendo los dos caudales de alimentación.](images/screens_simultaneous/editor_reconciliation.png)

*Figura 3: Reconciliación de datos: cinco flujos másicos medidos con una desviación estándar del 1 %, el del líquido desviado 12 desviaciones estándar, reconciliados moviendo los dos caudales de alimentación.*



La reconciliación acerca el diagrama de flujo a las mediciones de la planta tanto como lo permiten sus incertidumbres. Mueve las **Entradas ajustadas** (*Adjusted inputs*), las alimentaciones y los parámetros de las unidades que no se conocen con exactitud, dentro de sus límites, para minimizar


<a id="eq:simultaneous_reconciliation"></a>

\[
\sum_{i} \left( \frac{m_i - y_i(\mathbf{u})}{\sigma_i} \right)^2\tag{5}
\]


donde $m_i$ es un valor medido, $\sigma_i$ la desviación estándar de su instrumento y $y_i$ la misma propiedad del diagrama de flujo convergido. Como el diagrama de flujo es el modelo, sus balances de masa y energía se cumplen en cada punto visitado. Las **Restricciones** (*Constraints*) limitan otras propiedades en el punto reconciliado.

###### Mediciones

Cuando se elige una propiedad, el valor medido se llena con el valor que tiene el diagrama de flujo, que se debe reemplazar por el de la planta; la desviación estándar, en las unidades mostradas, se debe indicar. Después de una ejecución, la tabla muestra el valor reconciliado y el residuo normalizado de cada medición, y la tabla de las entradas muestra sus valores reconciliados y sus desviaciones estándar.

###### Método

**Automático** (*Auto*) usa Levenberg-Marquardt sin restricciones y programación cuadrática secuencial de Gauss-Newton con ellas; también se puede elegir el método de punto interior. Las derivadas provienen de las sensibilidades de las operaciones unitarias donde estas lo permiten, y de diferencias finitas en los demás casos.

###### Pruebas

La redundancia es el número de mediciones menos el número de entradas que se mueven (una entrada que termina en un límite cuenta como fija). Si hay redundancia, la prueba global compara la suma ponderada de cuadrados con el cuantil chi-cuadrado al nivel de confianza: si la supera, las mediciones no concuerdan con el modelo dentro de sus desviaciones estándar. El residuo normalizado de una medición es su ajuste dividido por su propia desviación estándar; el mayor de ellos por encima del cuantil normal señala la medición sospechosa, que se resalta en la tabla. En la Figura [3](#fig:simultaneous_reconciliation), la suma de cuadrados es 101.6 frente a un valor crítico de 7.81, y se señala el caudal de líquido con un residuo normalizado de 10.07 frente a 1.96. Con menos mediciones, puede ser imposible ubicar un error grueso: si solo se miden las dos alimentaciones, el vapor y el líquido, el líquido y la alimentación pesada que forma la mayor parte de él resultan con casi el mismo residuo.

###### Resultados

La línea debajo de los botones indica las iteraciones, las resoluciones del diagrama de flujo, el método, la suma de cuadrados, la redundancia, la prueba global y la medición sospechosa; el registro lista cada medición y entrada en las unidades del diagrama de flujo. El diagrama de flujo queda en las entradas reconciliadas.

#### Solver orientado a ecuaciones {#sec:equation_oriented}

El solver orientado a ecuaciones (edición Patreon) resuelve todo el diagrama de flujo como un único sistema de ecuaciones. Sus incógnitas son la temperatura, la presión y el flujo molar de cada compuesto de cada corriente de materia; cada operación unitaria escribe las ecuaciones que relacionan sus salidas con sus entradas, y un método de Newton amortiguado las resuelve todas a la vez, sin ninguna pasada de las operaciones unitarias dentro de la iteración. Se activa con **Resolver el diagrama de flujo como un único sistema de ecuaciones (orientado a ecuaciones)** (*Solve the flowsheet as one system of equations (equation-oriented)*) en la pestaña **Especificaciones de diseño** (*Design Specifications*) de la ventana anterior (Figura [1](#fig:simultaneous_specifications)), y la elección se guarda con el archivo. A partir de entonces, cada resolución en estado estacionario con la estrategia del solver en Simultánea o Automático pasa primero por él; Automático lo usa siempre que la casilla está marcada.

##### Ecuaciones

Cada residuo se divide por la tolerancia de su tipo: $10^{-3}$ K para una temperatura, 1 Pa para una presión, $10^{-7}$ del flujo molar de la corriente para el flujo de un compuesto y $10^{-4}$ kW por mol/s para un balance de energía. El sistema está convergido cuando


<a id="eq:eo_converged"></a>

\[
\max_i \frac{\left|r_i(\mathbf{x})\right|}{\varepsilon_i} \le 1\tag{6}
\]


El equilibrio de fases es un submodelo: el flash PT del paquete de propiedades, con la entalpía y la entropía de cada fase. Las derivadas de la división de fases, la entalpía y la entropía respecto a la temperatura, la presión y los moles se obtienen del teorema de la función implícita aplicado a la igualdad de fugacidades, de modo que las operaciones unitarias siguientes dan su jacobiano de forma analítica:







| **Operación unitaria** | **Modos con ecuaciones propias** |
|:---|:---|
| Mezclador | sin entrada de energía: caudales, presión según su regla, balance de energía |
| Divisor | relaciones de división, o el flujo molar o másico de las primeras salidas, con la última tomando el resto |
| Calentador, enfriador | temperatura de salida, variación de temperatura o la carga térmica (escalada por la eficiencia, como lo hace la unidad) |
| Válvula | caída de presión o presión de salida (isentálpica) |
| Bomba | aumento de presión o presión de salida: el líquido recibe $\Delta P/(\rho_L\,\eta)$ veces su flujo másico |
| Compresor | trayectoria adiabática, con aumento de presión, presión de salida o relación de presiones: el aumento de entalpía isentrópico dividido por la eficiencia |
| Expansor | trayectoria adiabática, con caída de presión, presión de salida o relación de presiones: la eficiencia multiplicada por la caída de entalpía isentrópica, con la salida isentrópica obtenida por el flash PS del paquete |
| Separador de componentes (*Component Separator*) | todos los compuestos con una especificación: ambas salidas a la temperatura y la presión de la entrada, y la salida especificada con el caudal o la proporción fijados para cada compuesto |
| Separador gas-líquido (*Gas-Liquid Separator*) | adiabático o a una temperatura fijada, a la presión de sus entradas, dos salidas |
| Intercambiador de calor (*Heat Exchanger*) | temperatura de salida de un lado, carga térmica, $U$ y $A$ con $Q = U A F\,\Delta T_{\mathrm{lm}}$, o la fracción de vapor de una salida: su temperatura es aquella a la que sus compuestos, a su presión, alcanzan esa fracción en el flash (el punto de burbuja en 0, el punto de rocío en 1) |
| Reactor de conversión (*Conversion Reactor*) | reacciones en la mezcla; adiabático con un grupo de reacciones, isotérmico o a una temperatura de salida |
| Reactor de equilibrio (*Equilibrium Reactor*) | reacciones en el vapor o en el líquido, con actividad, fugacidad, fracción molar o presión parcial como base |
| Reactor de Gibbs (*Gibbs Reactor*) | reacción en el vapor, en el líquido o en las fases que da el flash |
| CSTR | una salida; isotérmico, adiabático o a una temperatura de salida; reacciones cinéticas y catalíticas con velocidades dadas por expresiones |
| Columna de destilación (*Distillation Column*), absorbedor | el solver propio de la columna con las derivadas de las ecuaciones de Naphtali-Sandholm (véase más adelante) |



Las alimentaciones conservan su estado, y un bloque de reciclo hace que su salida sea igual a su entrada.

###### Reactores de equilibrio y de Gibbs

Ambos escriben las mismas ecuaciones. Los moles globales $\mathbf{z}$ de las dos salidas difieren de los de la entrada en una combinación de las columnas de una matriz estequiométrica $\mathbf{S}$, y cada columna está en equilibrio:


<a id="eq:eo_chemical_equilibrium"></a>

\[
\sum_i S_{ir} \ln b_i = \ln K_r\tag{7}
\]


Para el reactor de equilibrio, las columnas son sus reacciones, $K_r$ es la constante de la reacción a la temperatura más su aproximación, y las bases $b_i$ son las del propio reactor, tomadas en la composición global. Para el reactor de Gibbs, las columnas son una base de las reacciones que permiten los elementos de los compuestos reaccionantes, $\ln K_r = -\sum_i S_{ir}\,\Delta G_{f,i}/RT$, y $b_i$ es la fugacidad dividida por 1 atm en la fase reaccionante, de modo que las ecuaciones se cumplen en el mínimo de la energía de Gibbs. Las salidas se separan por el flash de $\mathbf{z}$, y un reactor adiabático incluye el calor de reacción en su balance de energía.

###### CSTR

Los moles de la salida son los de la entrada más lo que las reacciones producen en el reactor en el estado de la salida, el estado estacionario al que se aproxima la integración temporal propia del reactor; las concentraciones, el volumen de reacción y los factores de conversión se calculan a partir de la corriente de salida tal como el reactor los calcula a partir de su contenido.

###### Columnas

Una columna de destilación o un absorbedor (sin eficiencias rate-based, especificaciones secundarias, un producto de agua libre ni un solver externo) da sus productos a partir de sus alimentaciones con su propio solver, en caliente desde la última solución, y sus derivadas a partir del solver Naphtali-Sandholm iniciado en esa solución: las derivadas de los caudales, las temperaturas y las composiciones de cada etapa respecto a los moles y las entalpías de las alimentaciones y a las dos especificaciones, mediante el teorema de la función implícita aplicado a las ecuaciones MESH. Las diferencias finitas costarían dos resoluciones de la columna por cada variable de alimentación.

###### Bloques Spec

Un bloque Spec activo es una ecuación: su propiedad objetivo se convierte en una incógnita, igual a la expresión del bloque en función de la fuente (X) y del propio objetivo (Y) en las unidades del diagrama de flujo, y se mantiene entre los límites del bloque cuando tiene ambos.

###### Cajas negras

Una operación unitaria en otro modo, un tanque, una **Columna shortcut** (*Shortcut Column*), un PFR (cuya integración a lo largo de su longitud es propia) o una columna que las derivadas anteriores no cubren (especificaciones secundarias, eficiencias rate-based, un solver externo) o una operación unitaria CAPE-OPEN (una llamada a la vez, como necesita una columna de ChemSep) entra mediante su propio cálculo: sus entradas se fijan en sus variables y se les aplica un flash allí, la unidad se calcula, y sus residuos son


<a id="eq:eo_blackbox"></a>

\[
\mathbf{r} = \mathbf{x}_{\mathrm{out}} - \mathbf{f}_{\mathrm{unit}}(\mathbf{x}_{\mathrm{in}})\tag{8}
\]


con derivadas por diferencias centrales del 0.1 %, unilaterales cuando el solver propio de la unidad falla del otro lado (y sin derivadas cuando falla de ambos lados, como le ocurre a una columna de ChemSep con un compuesto ausente de una alimentación). El ruido de convergencia propio de la unidad hace que estas sean más lentas que las unidades con ecuaciones. Una unidad CAPE-OPEN cuyo solver se detiene en un cuadro de mensaje se calcula una vez más; un segundo fallo es un error. Los bloques del jacobiano de las cajas negras se calculan por diferencias solo en la primera iteración y se actualizan con la fórmula de Broyden a partir de cada paso posterior; se calculan de nuevo por diferencias cuando la búsqueda lineal falla o recorta un paso dado con ellos, o cuando las iteraciones se estancan. En la primera iteración, el bloque de una caja negra que separa sin reaccionar (una columna), cuando sus diferencias tardarían más de dos segundos y sus alimentaciones contienen seis compuestos o más, se estima en su lugar: cada salida conserva su reparto de cada compuesto, las temperaturas de las alimentaciones y los parámetros de la unidad se calculan por diferencias, y el bloque se corrige a lo largo del caudal de cada alimentación. Eso equivale a cuatro resoluciones de la unidad por alimentación.

###### Reciclos de energía

La potencia de la corriente de energía que escribe un reciclo de energía se convierte en una incógnita, que la unidad aguas abajo (un compresor accionado por un expansor) lee mediante su propio cálculo, y la ecuación del reciclo la iguala a la potencia que la unidad aguas arriba escribe, mediante su propio cálculo, en la corriente que lee el reciclo; un expansor con ecuaciones propias escribe la entalpía que cede su fluido.

###### Ajustes y especificaciones de diseño

Cada ajuste activo y cada especificación de diseño activa añade una incógnita, la propiedad que manipula, y una ecuación, la propiedad controlada en su objetivo dividida por la tolerancia (la tolerancia propia del ajuste). La propiedad manipulada es un número que leen las ecuaciones de la unidad (una temperatura de salida, una caída de presión, una relación de división, el caudal de una alimentación) o, en el caso de una caja negra, una propiedad que se escribe en la unidad antes de calcularla.

###### Corrientes saturadas

Una corriente de un solo compuesto, o de un azeótropo, en dos fases o en su punto de burbuja o de rocío tiene su temperatura de saturación cualquiera que sea su entalpía, de modo que su temperatura, su presión y sus caudales no indican su estado. Una corriente así toma su fracción de vapor $\beta$ como una incógnita más: toda corriente de un compuesto por debajo del 95 % de su presión crítica, en cualquier fase, porque la solución puede llevarla a dos fases, y una mezcla cuyos puntos de burbuja y de rocío están a menos de 0.5 K uno del otro, con su temperatura entre ellos. $\beta$ es una incógnita, y su temperatura se convierte en una ecuación de ella: la temperatura a la que sus compuestos, a su presión, alcanzan $\beta$ en el flash (la temperatura de saturación del compuesto; para una mezcla, el flash PVF del paquete). Su entalpía proviene de las fases de ese estado. Una alimentación saturada mantiene su fracción de vapor en lugar de su temperatura, un reciclo iguala las dos fracciones de vapor, la salida saturada de una caja negra se empareja con la fracción de vapor que calcula la unidad, y una unidad con ecuaciones propias junto a una corriente saturada se trata como una caja negra. $\beta$ es una fracción de vapor extendida: por debajo de 0, la corriente es un líquido 100 K por unidad por debajo de su punto de burbuja; por encima de 1, un vapor 100 K por unidad por encima de su punto de rocío, con la entalpía de esa única fase. La ecuación de la temperatura es la misma en las tres regiones y es continua en 0 y en 1, de modo que una corriente saturada que la solución saca de las dos fases, o vuelve a llevar a ellas, no requiere ningún cambio de formulación.

###### El solver simultáneo toma el control

Si un diagrama de flujo tiene una corriente de un paquete que trata cada corriente como un solo fluido (Steam Tables, CoolProp, agua de mar), una operación unitaria que no está en la tabla ni en la lista de cajas negras (una unidad de script de Python, por ejemplo), dos fases líquidas en un flash, o una iteración de Newton que no converge (o se estanca: cinco iteraciones que no reducen a la mitad la suma de los residuos al cuadrado), se entrega al solver simultáneo, con un mensaje que indica el motivo. Un lazo sin reposición de lo que pierde (un lazo de glicol cuyas únicas pérdidas van a los productos) no tiene un inventario bien definido en estado estacionario, y los pasos de Newton se estancan en él.

###### Después de la resolución

La solución se escribe en las corrientes y se ejecuta una pasada de las operaciones unitarias sobre ella, de modo que cada unidad conserva sus resultados. El registro lista el mayor residuo de cada iteración con su ecuación, y la última línea indica las iteraciones, las ecuaciones, los flashes, los cálculos de cajas negras y el tiempo.

###### Desempeño

En el problema de Cavett (cuatro tambores de flash a temperaturas fijadas, tres compresores, un mezclador y tres reciclos), el solver cierra 360 ecuaciones en 3 iteraciones de Newton y 1.1 s, con los reciclos cerrados a $3\times10^{-10}$ kg/s; el solver simultáneo por pasadas tarda 14 s con el mismo archivo. En diagramas de flujo con columnas de ChemSep (CAPE-OPEN), cada uno resuelto tal como se guardó:







| **Diagrama de flujo** | **Ecuaciones** | **Secuencial** | **Orientado a ecuaciones** |
|:---|---:|---:|---:|
| Síntesis de metanol (lazo del reactor, una columna) | 253 | 119 s | 4.9 s |
| Columnas apiladas (tres columnas) | 61 | 19.5 s | 13.2 s |
| Metanol y cloroformo, oscilación de presión | 26 | 2.8 s | 6.6 s |
| Procesamiento de gas natural con turboexpansión (tres columnas) | 1576 | 5.8 s | 38 s |



El solver orientado a ecuaciones gana cuando el solver secuencial necesita muchas pasadas alrededor de lazos que interactúan, y pierde cuando dedica su tiempo a los solvers propios de las columnas dentro de las iteraciones de Newton y el solver secuencial cierra en una o dos pasadas.

###### Limitaciones

- Una conversión que los reactivos no pueden sostener no se limita de la forma en que la limita el solver propio del reactor de conversión.

- La pasada final recalcula las unidades, cuyos flashes presión-entalpía cierran con su propia tolerancia: una temperatura de salida puede diferir de la solución orientada a ecuaciones en algunas milésimas de kelvin.

- La iteración propia del intercambiador de calor sobre $U$ y $A$ se detiene cuando la carga cambia menos del 0.1 %; el solver orientado a ecuaciones cierra $Q = U A F\,\Delta T_{\mathrm{lm}}$, de modo que ambos difieren en esa cantidad.

- El solver propio del reactor de equilibrio se detiene cuando los cuadrados de $\ln(\prod b_i^{\nu_i}/K)$ suman $10^{-3}$, y la minimización del reactor de Gibbs dentro de un margen similar; la Ecuación [7](#eq:eo_chemical_equilibrium) se cierra a $10^{-6}$, de modo que sus resultados difieren en esa cantidad.

- Un lazo cuyo inventario las especificaciones dejan libre hace que los pasos de Newton se estanquen: un lazo de glicol sin reposición, o dos columnas alrededor de un reciclo que fijan ambas su caudal de fondo, de modo que solo la alimentación cierra el balance global.

- Las unidades con ecuaciones propias junto a una corriente de un solo compuesto se tratan como cajas negras, por lo que los diagramas de flujo de un fluido puro se resuelven más lentamente.

#### Elección de un solver {#sec:choosing_solver}







|  | **Secuencial-modular** | **Simultáneo** | **Orientado a ecuaciones** |
|:---|:---|:---|:---|
| Incógnitas | la corriente de corte de cada reciclo, la variable de cada ajuste, una a la vez | todas las corrientes de corte y variables de ajuste a la vez | T, P y caudales de cada corriente, y las variables de ajuste |
| Operaciones unitarias | sus propios modelos, pasada tras pasada | sus propios modelos, una pasada por evaluación | sus ecuaciones, con derivadas analíticas; las demás, mediante sus propios modelos |
| Iteración | sustitución, Wegstein o Broyden por reciclo; lazos de ajuste anidados | Newton amortiguado sobre pasadas | Newton amortiguado sobre todas las ecuaciones |
| Derivadas | ninguna | diferencias finitas de pasadas, o las sensibilidades de las unidades | analíticas (flash mediante el teorema de la función implícita), diferencias para las cajas negras |
| Reciclos cerrados a | las tolerancias de los reciclos | las tolerancias de los reciclos | $10^{-7}$ del caudal de cada corriente |
| Mejor en | diagramas de flujo débilmente acoplados, un reciclo | reciclos que interactúan, ajustes dentro de reciclos, resoluciones repetidas | diagramas de flujo fuertemente acoplados de unidades con ecuaciones; especificaciones de diseño |
| Débil en | lazos que interactúan, ajustes dentro de reciclos | diagramas de flujo cuyas pasadas son lentas (columnas), porque un jacobiano requiere pasadas | diagramas de flujo dominados por cajas negras (columnas CAPE-OPEN); lazos de inventario libre |



Los tres dan la misma respuesta dentro de sus tolerancias. Cada uno recurre al anterior: el solver orientado a ecuaciones al solver simultáneo, y el solver simultáneo al secuencial.

