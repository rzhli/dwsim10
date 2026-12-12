# Operaciones lógicas

#### Reciclo

Principio de funcionamiento

En cada iteración k, el bloque Reciclo (*Recycle*) lee las propiedades de la corriente de entrada (que viene de aguas abajo) y las compara con las propiedades de la corriente de salida (que va aguas arriba). Los errores de convergencia se definen como:



\[
\varepsilon_{T}^{(k)}=T_{\mathrm{in}}^{(k)}-T_{\mathrm{out}}^{(k)}
\]




\[
\varepsilon_{P}^{(k)}=P_{\mathrm{in}}^{(k)}-P_{\mathrm{out}}^{(k)}
\]




\[
\varepsilon_{W}^{(k)}=\sum_{i=1}^{N_{c}}\left|\dot{m}_{i,\mathrm{in}}^{(k)}-\dot{m}_{i,\mathrm{out}}^{(k)}\right|
\]


donde $T$ es la temperatura, $P$ es la presión, $m_{i}$ es el flujo másico del componente i y $N_{c}$ es el número de componentes.

Se alcanza la convergencia cuando todos los errores quedan simultáneamente por debajo de sus respectivas tolerancias:



\[
\left|\varepsilon_{T}^{(k)}\right|\leq\delta_{T}\quad\wedge\quad\left|\varepsilon_{P}^{(k)}\right|\leq\delta_{P}\quad\wedge\quad\left|\varepsilon_{W}^{(k)}\right|\leq\delta_{W}
\]


##### Suavizado (modo no heredado)

Cuando el Modo heredado (*Legacy Mode*) está desactivado, el bloque Reciclo aplica un factor de suavizado alfa para amortiguar las oscilaciones:



\[
T_{\mathrm{out}}^{(k+1)}=\alpha\,T_{\mathrm{in}}^{(k)}+(1-\alpha)\,T_{\mathrm{in}}^{(k-1)}
\]




\[
P_{\mathrm{out}}^{(k+1)}=\alpha\,P_{\mathrm{in}}^{(k)}+(1-\alpha)\,P_{\mathrm{in}}^{(k-1)}
\]




\[
\dot{m}_{i,\mathrm{out}}^{(k+1)}=\alpha\,\dot{m}_{i,\mathrm{in}}^{(k)}+(1-\alpha)\,\dot{m}_{i,\mathrm{out}}^{(k)}
\]


donde alfa está en (0, 1\] (valor predeterminado alfa = 1.0, que equivale a la sustitución directa).

##### Parámetros

| **Parámetro** | **Símbolo** | **Valor predeterminado** | **Unidad** |
|:---|:---|:---|:---|
| Tolerancia de temperatura (*Temperature Tolerance*) | $\delta_{T}$ | 0.1 | K |
| Tolerancia de presión (*Pressure Tolerance*) | $\delta_{P}$ | 0.1 | Pa |
| Tolerancia del flujo másico (*Mass Flow Tolerance*) | $\delta_{W}$ | 0.01 | kg/s |
| Número máximo de iteraciones (*Maximum Iterations*) | $N_{\max}$ | 50 | – |
| Factor de suavizado (*Smoothing Factor*) | $\alpha$ | 1.0 | – |

Parámetros del bloque de reciclo

| **Parámetro** | **Valor predeterminado** | **Descripción** |
|:---|:---|:---|
| Frecuencia de aceleración (*Acceleration Frequency*) | 4 | Aplica la aceleración cada $n$ iteraciones |
| Retardo de aceleración (*Acceleration Delay*) | 2 | Iteraciones iniciales antes de que comience la aceleración |
| $q_{\max}$ | 0 | Límite superior del factor $q$ de Wegstein |
| $q_{\min}$ | $-20$ | Límite inferior del factor $q$ de Wegstein |

Parámetros de la aceleración de Wegstein

| **Propiedad** | **Descripción** |
|:---|:---|
| Error de temperatura (*Temperature Error*) | $\left|\varepsilon_{T}\right|$ en la convergencia |
| Error de presión (*Pressure Error*) | $\left|\varepsilon_{P}\right|$ en la convergencia |
| Error del flujo másico (*Mass Flow Error*) | $\left|\varepsilon_{W}\right|$ en la convergencia |
| Iteraciones realizadas (*Iterations Taken*) | Número de iteraciones hasta la convergencia |

Propiedades de salida del bloque de reciclo

#### Reciclo de energía

##### Resumen

El bloque lógico Reciclo de energía (*Energy Recycle*) es análogo al bloque Reciclo, pero opera sobre corrientes de energía en lugar de corrientes de materia. Se usa cuando una corriente de energía de una unidad aguas abajo debe volver a una unidad aguas arriba.

##### Principio de funcionamiento

El bloque compara el flujo de energía de las corrientes de energía de entrada y de salida. El error de convergencia es:



\[
\varepsilon_{E}^{(k)}=\dot{E}_{\mathrm{in}}^{(k)}-\dot{E}_{\mathrm{out}}^{(k-1)}
\]


Se alcanza la convergencia cuando:



\[
\left|\varepsilon_{E}^{(k)}\right|\leq\delta_{E}
\]


##### Aceleración de Wegstein

El método de aceleración de Wegstein está disponible y se aplica de forma idéntica al caso del Reciclo de materia, pero opera sobre la única variable de flujo de energía:



\[
s_{E}^{(k)}=\frac{\varepsilon_{E}^{(k)}-\varepsilon_{E}^{(k-1)}}{\dot{E}^{(k)}-\dot{E}^{(k-1)}}
\]




\[
q_{E}^{(k)}=\frac{s_{E}^{(k)}}{s_{E}^{(k)}-1}
\]




\[
\dot{E}_{\mathrm{out}}^{(k+1)}=\varepsilon_{E}^{(k)}\left(1-q_{E}^{(k)}\right)+\dot{E}^{(k)}\,q_{E}^{(k)}
\]


Se aplican las mismas condiciones de acotamiento sobre $q_{E}$ y los mismos parámetros de retardo y de frecuencia que en el bloque Reciclo de materia.

##### Parámetros

| **Parámetro** | **Símbolo** | **Valor predeterminado** | **Unidad** |
|:---|:---|:---|:---|
| Energy Tolerance | $\delta_{E}$ | 0.1 | kW |
| Número máximo de iteraciones (*Maximum Iterations*) | $N_{\max}$ | 100 | – |

Parámetros del bloque de reciclo de energía

#### Ajuste

##### Resumen

El bloque lógico Ajuste (*Adjust*) implementa un controlador por realimentación que manipula una variable de un objeto para llevar una variable controlada de otro objeto a un punto de consigna deseado. Conceptualmente equivale a un controlador de lazo simple y se puede usar, por ejemplo, para ajustar la carga térmica de un calentador hasta que una corriente alcance una temperatura objetivo.

Definiciones

El bloque Ajuste involucra tres objetos:

| **Rol** | **Descripción** |
|:---|:---|
| Variable manipulada (*Manipulated Variable*, MV) | La variable que modifica el solver (p. ej., la carga térmica) |
| Variable controlada (*Controlled Variable*, CV) | La variable que se lleva hacia el objetivo (p. ej., la temperatura de salida) |
| Reference Variable (RV) | Opcional. Cuando se define una referencia, el objetivo pasa a ser $\mathrm{RV}+\Delta$ |

Roles de los objetos del bloque Ajuste

##### Objetivo

El solver busca satisfacer CV = Punto de consigna (*Set Point*), donde el punto de consigna se define como:



\[
\mathrm{Set\;Point}=\begin{cases}
V_{\mathrm{adj}} & \text{if no reference object is used}\\
\mathrm{RV}+V_{\mathrm{adj}} & \text{if a reference object is used}
\end{cases}
\]


y $V_{a}dj$ es el valor de ajuste que especifica el usuario.

Parámetros

| **Parámetro** | **Valor predeterminado** | **Descripción** |
|:---|:---|:---|
| Valor del ajuste (*Adjust Value*, $V_{\mathrm{adj}}$) | 1.0 | Valor objetivo o desplazamiento respecto de la referencia |
| Tamaño de paso (*Step Size*) | 0.1 | Paso de perturbación para las derivadas numéricas |
| Tolerancia | 0.0001 | Tolerancia de convergencia para $\left|\mathrm{CV}-\mathrm{Set\;Point}\right|$ |
| Número máximo de iteraciones (*Maximum Iterations*) | 10 | Número máximo de iteraciones del solver |
| Valor mínimo (*Minimum Value*) | – | Límite inferior opcional para la variable manipulada |
| Valor máximo (*Maximum Value*) | – | Límite superior opcional para la variable manipulada |

Parámetros del bloque Ajuste

##### Modo de ajuste simultáneo

Cuando este modo está activado, varios bloques Ajuste se resuelven simultáneamente como un sistema de ecuaciones, en lugar de resolverse en secuencia. Se recomienda cuando las variables manipuladas de distintos bloques Ajuste interactúan entre sí (p. ej., dos controladores que afectan a la misma operación unitaria).

#### Especificación (Spec)

##### Resumen

El bloque lógico Especificación (*Specification*, Spec) establece una relación algebraica entre una variable de origen y una variable de destino mediante una expresión matemática que define el usuario. A diferencia del bloque Ajuste (que itera), el bloque Spec calcula directamente el valor de la variable de destino a partir de la expresión y se lo asigna. Un objeto puede ser el origen o el destino de varios bloques Spec, por ejemplo una corriente de energía que alimenta tanto una estimación de electricidad como una de calor recuperado; cada bloque se ejecuta en su propio punto de cálculo.

##### Evaluación de la expresión

El usuario define una expresión f(X, Y), donde X es el valor actual de la variable de origen (solo lectura) e Y es el valor actual de la variable de destino (antes de la asignación). Luego, la variable de destino se establece en:



\[
Y_{\mathrm{new}}=f(X,Y)
\]


La expresión admite todas las funciones matemáticas estándar de System.Math, incluidas Abs, Sqrt, Log, Log10, Exp, Sin, Cos, Tan, Pow, Min y Max, entre otras.

##### Ejemplos de expresiones {#ejemplos-de-expresiones}

| **Expresión** | **Significado** |
|:---|:---|
| `X` | El destino es igual al origen |
| `X ``*`` 1.05` | El destino es 5% mayor que el origen |
| `X + 10` | El destino es el origen más 10 (en unidades de visualización) |
| `Sqrt(X ``*`` Y)` | El destino es la media geométrica del origen y del destino anterior |
| `Max(X, 300)` | El destino es como mínimo 300 |

Ejemplos de expresiones Spec

##### Limitación de los valores

Se pueden especificar límites mínimo y máximo opcionales. Cuando los límites están activos, el valor asignado se limita:



\[
Y_{\mathrm{new}}=\begin{cases}
Y_{\min} & \text{if }f(X,Y)<Y_{\min}\\
Y_{\max} & \text{if }f(X,Y)>Y_{\max}\\
f(X,Y) & \text{otherwise}
\end{cases}
\]


##### Parámetros

| **Parámetro** | **Descripción** |
|:---|:---|
| Objeto de origen (*Source Object*) / Propiedad | El objeto y la propiedad que se leen como $X$ |
| Objeto de destino (*Target Object*) / Propiedad | El objeto y la propiedad que se escriben como $Y$ |
| Expresión | Expresión matemática $f(X,Y)$ |
| Valor mínimo (*Minimum Value*, $Y_{\min}$) | Límite inferior opcional para el destino |
| Valor máximo (*Maximum Value*, $Y_{\max}$) | Límite superior opcional para el destino |

Parámetros del bloque Spec

#### Information Carrier

##### Resumen

El bloque lógico Information Carrier transfiere el valor de una propiedad desde un objeto de origen hasta un máximo de tres objetos de destino. Se usa para propagar información a través del diagrama de flujo sin necesidad de una conexión física mediante corrientes, lo que permite flujos de datos no estándar entre operaciones unitarias.

##### Configuración

| **Parámetro** | **Descripción** |
|:---|:---|
| Objeto de origen (*Source Object*) / Propiedad | El objeto y la propiedad que se leen |
| Objeto de destino 1 (*Target Object 1*) / Propiedad | Primer destino: el objeto y la propiedad que se escriben |
| Objeto de destino 2 / Propiedad | Segundo destino (opcional) |
| Objeto de destino 3 / Propiedad | Tercer destino (opcional) |

Configuración del bloque Information Carrier

##### Comportamiento

El Information Carrier lee la propiedad especificada del objeto de origen y la escribe directamente en la propiedad correspondiente de cada objeto de destino configurado. No se aplica ninguna transformación matemática. Este bloque admite tanto el modo de simulación en estado estacionario como el modo dinámico.

##### Resumen

| **Bloque** | **Tipo de corriente** | **Propósito** | **Soporte dinámico** |
|:---|:---|:---|:---|
| Reciclo | Materia | Converger los lazos de reciclo de materia | Sí |
| Reciclo de energía | Energía | Converger los lazos de reciclo de energía | Sí |
| Ajuste | – | Control por realimentación (MV $\to$ CV) | No |
| Spec | – | Asignación algebraica de variables | Sí |
| Information Carrier | – | Propagación de propiedades a varios destinos | Sí |

Resumen de los bloques lógicos de DWSIM

