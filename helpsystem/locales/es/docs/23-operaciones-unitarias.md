# Operaciones unitarias

#### **Mezclador**

##### Resumen

El mezclador (*Mixer*) es una operación unitaria que combina dos o más corrientes de materia en una única corriente de salida. Realiza balances rigurosos de materia y energía en todas las alimentaciones conectadas y calcula la composición, la temperatura, la presión y la entalpía de salida a partir de primeros principios. El mezclador es una unidad pasiva. No agrega trabajo de eje, calor ni presión, y modela un punto de mezcla adiabático ideal.

##### Conexiones

El mezclador acepta hasta seis corrientes de materia de entrada y produce exactamente una corriente de materia de salida. Para que el cálculo se pueda realizar, deben estar conectadas al menos una entrada y la salida.

| **Puerto**  | **Sentido** | **Tipo** | **Descripción**                       |
|:------------|:------------|:---------|:--------------------------------------|
| Entrada 1–6 | Entrada     | Materia  | Hasta seis corrientes de alimentación |
| Salida      | Salida      | Materia  | Corriente mezclada combinada          |

Conexiones del mezclador

##### Cálculo

El mezclador resuelve los siguientes balances en todas las $N$ corrientes de entrada conectadas, indexadas por $k$ .

###### Flujo másico total: {#flujo-másico-total-.unnumbered}



\[
\dot{m}_{\text{out}}=\sum_{k=1}^{N}\dot{m}_{k}
\]


###### Fracciones másicas de los componentes (regla de mezcla en base másica): {#fracciones-másicas-de-los-componentes-regla-de-mezcla-en-base-másica-.unnumbered}



\[
w_{i,\text{out}}=\frac{{\displaystyle \sum_{k=1}^{N}\dot{m}_{k}\,w_{i,k}}}{\dot{m}_{\text{out}}}
\]


donde $w_{i,k}$ es la fracción másica del componente $i$ en la corriente $k$ .

###### Entalpía específica (balance de energía, adiabático): {#entalpía-específica-balance-de-energía-adiabático-.unnumbered}



\[
h_{\text{out}}=\frac{{\displaystyle \sum_{k=1}^{N}\dot{m}_{k}\,h_{k}}}{\dot{m}_{\text{out}}}
\]


##### Presión de salida (configurable por el usuario)

La temperatura y el estado de fases de la salida no se establecen directamente. La corriente de salida se envía a un cálculo flash en los valores calculados de $(P_{\text{out}},h_{\text{out}})$ , y el paquete de propiedades termodinámicas determina la temperatura y las fracciones de las fases.

Cuando solo una corriente de entrada tiene un flujo distinto de cero, la salida se asigna directamente a partir de esa corriente sin un flash de mezcla, lo que mejora la eficiencia computacional.

##### Modo de cálculo de la presión

Como las corrientes de entrada pueden llegar a presiones diferentes, el usuario debe elegir cómo se determina la presión de salida:

| **Modo** | **Descripción** |
|:---|:---|
| Mínimo (*Minimum*), predeterminado | La presión de salida es igual a la presión más baja entre todas las corrientes de entrada conectadas. Es la opción conservadora desde el punto de vista físico, porque representa el nivel de presión en el que todas las corrientes pueden coexistir sin contraflujo. |
| Máximo (*Maximum*) | La presión de salida es igual a la presión más alta entre todas las corrientes de entrada. Es útil cuando se modela un punto de mezcla aguas abajo de una válvula de retención, donde la corriente de mayor presión fija la presión del sistema. |
| Medio (*Average*) | La presión de salida es la media aritmética de todas las presiones de entrada. Es adecuado como aproximación cuando las presiones de entrada son parecidas entre sí. |

Modos de cálculo de la presión del mezclador

##### Modo dinámico

El mezclador admite la simulación dinámica. En modo dinámico, la presión de salida se propaga hacia atrás a todas las corrientes de entrada (en lugar de derivarse de ellas), de modo que el equipo aguas arriba impone la presión. Los balances de materia y energía siguen siendo idénticos a los del estado estacionario.

#### **Divisor**

##### Resumen

El divisor (*Splitter*) divide una única corriente de materia en dos o tres corrientes de salida. Todas las salidas tienen la misma temperatura, presión, composición y entalpía específica que la entrada. El divisor no realiza separación de fases, intercambio de calor ni cambio de composición. Es un dispositivo de distribución de flujo puramente mecánico, análogo a una te de tubería o a un colector.

##### Conexiones

El divisor tiene una corriente de materia de entrada y hasta tres corrientes de materia de salida. Los puertos de salida se deben conectar en orden: el puerto 2 no se puede usar si el puerto 1 todavía no está conectado, y el puerto 3 no se puede usar si el puerto 2 todavía no está conectado.

| **Puerto** | **Sentido** | **Tipo** | **Descripción**                          |
|:-----------|:------------|:---------|:-----------------------------------------|
| Entrada    | Entrada     | Materia  | Corriente de alimentación única          |
| Salida 1   | Salida      | Materia  | Primera corriente de producto            |
| Salida 2   | Salida      | Materia  | Segunda corriente de producto (opcional) |
| Salida 3   | Salida      | Materia  | Tercera corriente de producto (opcional) |

Conexiones del divisor

##### Modos de operación

El divisor admite tres modos de operación que controlan cómo se especifican los flujos de salida:

| **Modo** | **Descripción** |
|:---|:---|
| Relaciones de división (*Split Ratios*), predeterminado | El usuario especifica las fracciones de división adimensionales $\alpha_1, \alpha_2, \ldots$ para cada salida. Las fracciones deben sumar 1. La última fracción siempre se calcula automáticamente como el complemento de las demás. |
| Especificación del flujo másico de las corrientes (*Stream Mass Flow Specification*) | El usuario especifica el flujo másico (kg/s) de las salidas 1 y (opcionalmente) 2. La salida restante recibe el resto del flujo másico de entrada. Los flujos especificados no deben superar el flujo másico total de entrada. |
| Especificación del flujo molar de las corrientes (*Stream Mole Flow Specification*) | El usuario especifica el flujo molar (kmol/s) de las salidas 1 y (opcionalmente) 2. La salida restante recibe el resto del flujo molar de entrada. Los flujos especificados no deben superar el flujo molar total de entrada. |

Modos de operación del divisor

##### Cálculo

###### Modo Relaciones de división (*Split Ratios*): flujos másicos de salida {#modo-relaciones-de-división-split-ratios-flujos-másicos-de-salida-.unnumbered}



\[
\dot{m}_{i}=\alpha_{i}\,\dot{m}_{\text{in}},\qquad\sum_{i=1}^{n}\alpha_{i}=1
\]


La última fracción de división siempre se calcula como el complemento:



\[
\alpha_{n}=1-\sum_{i=1}^{n-1}\alpha_{i}
\]


###### Modo Especificación del flujo másico de las corrientes (*Stream Mass Flow Specification*): {#modo-especificación-del-flujo-másico-de-las-corrientes-stream-mass-flow-specification-.unnumbered}



\[
\begin{align}
\dot{m}_{1} & =\dot{m}_{\text{spec},1}\\
\dot{m}_{2} & =\dot{m}_{\text{spec},2}\quad\text{(if three outlets)}\\
\dot{m}_{n} & =\dot{m}_{\text{in}}-\sum_{i=1}^{n-1}\dot{m}_{\text{spec},i}
\end{align}
\]


con la restricción $\dot{m}{\text{spec},1}+\dot{m}{\text{spec},2}\leq\dot{m}_{\text{in}}$ .

###### Modo Especificación del flujo molar de las corrientes (*Stream Mole Flow Specification*) {#modo-especificación-del-flujo-molar-de-las-corrientes-stream-mole-flow-specification-.unnumbered}

Tiene la misma estructura que la especificación del flujo másico, aplicada a los flujos molares $\dot{n}_{i}$ .

###### Propagación de las propiedades {#propagación-de-las-propiedades-.unnumbered}

Para cada salida $i$ , independientemente del modo:



\[
T_{i}=T_{\text{in}},\quad P_{i}=P_{\text{in}},\quad h_{i}=h_{\text{in}},\quad x_{c,i}=x_{c,\text{in}}\;\forall c
\]


No se realiza ningún cálculo flash en las corrientes de salida: heredan de forma idéntica el estado de fases y la composición de la entrada.

##### Especificaciones de las fracciones de división

| **Propiedad** | **Acceso** | **Descripción** |
|:---|:---|:---|
| $\alpha_1$ (SR1) | Lectura/escritura | Fracción de división de la salida 1 |
| $\alpha_2$ (SR2) | Lectura/escritura | Fracción de división de la salida 2 (solo en el modo de tres salidas) |
| $\alpha_3$ (SR3) | Solo lectura | Complemento calculado automáticamente: $1 - \alpha_1 - \alpha_2$ |

Propiedades de las fracciones de división

##### Modo dinámico

El divisor admite la simulación dinámica. En modo dinámico, el flujo de entrada se recalcula como la suma de todos los flujos de salida, para que las especificaciones de presión aguas abajo determinen la división. La composición y las propiedades térmicas se siguen propagando sin cambios desde la entrada hasta todas las salidas.

##### Restricciones y validación

Los puertos de salida se deben conectar en orden.

En el modo Relaciones de división (*Split Ratios*), todas las fracciones deben estar en $[0,1]$ y sumar 1.

En los modos de especificación del flujo másico o molar, la suma de los flujos de salida especificados no debe superar el flujo total de entrada; si se infringe esta restricción, la simulación genera un error.

#### **Recipiente separador**

##### Resumen

El recipiente separador (*Separator Vessel*), también conocido como tambor flash, es una operación unitaria que separa una corriente de alimentación mixta en sus fases vapor y líquida a partir del equilibrio termodinámico. Es uno de los equipos más utilizados en la simulación de procesos químicos y representa los recipientes en los que una reducción de presión o la adición o eliminación de calor hace que una alimentación se vaporice o se condense parcialmente, de modo que las fases resultantes se pueden recoger por separado.

En DWSIM, el recipiente separador acepta hasta seis corrientes de materia de entrada y una corriente de energía (calor) opcional. Produce hasta cuatro corrientes de materia de salida, una para la fase vapor, una o dos para las fases líquidas y una salida auxiliar, además de una corriente de energía de salida opcional.

##### Modos de operación

El recipiente separador (*Separator Vessel*) admite dos modos de separación de fases:

- **Separación bifásica**: el recipiente separa la alimentación en una fase vapor y una única fase líquida. Es el modo estándar para la mayoría de las aplicaciones de tambores flash.

- **Separación trifásica:** el recipiente separa la alimentación en una fase vapor, una fase líquida ligera y una fase líquida pesada. Este modo se usa cuando se forman dos fases líquidas inmiscibles (p. ej., una fase acuosa y una fase orgánica). El líquido más ligero (de menor densidad) se dirige a la primera salida de líquido, y el líquido más pesado (de mayor densidad) se dirige a la segunda salida de líquido. Si hay material en fase sólida, se distribuye proporcionalmente entre las salidas de líquido según sus respectivas relaciones de flujo másico.

##### Modos de cálculo

Hay cuatro modos de cálculo disponibles, y cada uno define cómo se determinan las condiciones del equilibrio flash:

- **Adiabático (*Adiabatic*):** el recipiente opera sin intercambio de calor con el entorno. Cuando hay varias corrientes de entrada, se mezclan y se realiza un flash presión-entalpía (PH) en las condiciones de la mezcla. Si hay una sola corriente de entrada, las condiciones de salida coinciden con las de la entrada sin un cálculo de equilibrio adicional.

- **Heredado (*Legacy*):** la separación se realiza a una temperatura y una presión especificadas. El usuario puede sobrescribir la temperatura de entrada, la presión de entrada o ambas. Si hay una corriente de energía conectada, su carga térmica se agrega al sistema antes del cálculo flash.

- **Calentamiento/enfriamiento isotérmico (*Isothermic (Heating/Cooling)*)**: se agrega o se retira del sistema una cantidad de calor especificada mientras la temperatura se mantiene constante. El recipiente ajusta su presión de operación para satisfacer el balance de energía a la temperatura dada.

- **Calentamiento/enfriamiento isobárico (*Isobaric (Heating/Cooling)*):** se agrega o se retira del sistema una cantidad de calor especificada mientras la presión se mantiene constante. El recipiente ajusta su temperatura de operación para satisfacer el balance de energía a la presión dada.

##### Tratamiento de la presión de entrada

Cuando hay varias corrientes de entrada conectadas, el recipiente debe determinar una única presión de operación para el cálculo flash. Hay tres opciones disponibles:

- **Mínimo (*Minimum*), predeterminado**: usa la presión más baja entre todas las corrientes de entrada conectadas.

- **Máximo (*Maximum*):** usa la presión más alta entre todas las corrientes de entrada conectadas.

- **Medio (*Average*):** usa la media aritmética de las presiones de todas las corrientes de entrada.

##### Transferencia de calor y corrientes de energía

Se puede conectar una corriente de energía de entrada opcional para suministrar calor al recipiente o retirarlo. Además, hay disponible una opción de balance de calor riguroso, que tiene en cuenta la transferencia de calor a través de las paredes del recipiente, incluidas la conductividad térmica del material de la pared, las capas de aislamiento, la temperatura ambiente y, opcionalmente, la radiación solar. Cuando se activa, el balance de calor riguroso calcula los coeficientes de transferencia de calor interno y externo y ajusta en consecuencia el balance de energía del recipiente.

##### Dimensionamiento del recipiente

El recipiente separador (*Separator Vessel*) incluye cálculos de dimensionamiento integrados para las orientaciones vertical y horizontal. La rutina de dimensionamiento estima el diámetro y la longitud (o altura) del recipiente a partir de la velocidad de separación del vapor, que es función de la diferencia de densidad entre el líquido y el vapor. Los principales parámetros de dimensionamiento son:

- **Dimension Ratio:** relación entre la longitud y el diámetro (predeterminado: 3).

- **Factor de oleada (*Surge Factor*):** multiplicador de sobredimensionamiento que se aplica al volumen calculado (predeterminado: 1.2).

- **Tiempo de residencia (*Residence Time*):** tiempo de residencia del líquido requerido, en segundos (predeterminado: 5 s).

- **Espesor de la pared (*Wall Thickness*):** espesor de la carcasa del recipiente, en metros (predeterminado: 0.01 m).

- **Material de la pared (*Wall Material*):** las opciones son Steel, Acero al carbono (*Carbon Steel*), Hierro fundido (*Cast Iron*), Acero inoxidable (*Stainless Steel*) y Cobre comercial (*Commercial Copper*).

- **Tipo de cabezal (*Head Type*):** geometría de los cabezales del recipiente, como Ellipsoidal (2:1), Hemisférico (*Hemispherical*) o Torispherical (ASME F&D).

Los diámetros de las boquillas de la entrada, de la salida de vapor y de la salida de líquido también se estiman a partir de restricciones de velocidad.

##### Modo dinámico

El recipiente separador (*Separator Vessel*) admite la simulación dinámica (dependiente del tiempo). En modo dinámico, el recipiente sigue a lo largo del tiempo la acumulación (holdup) de líquido y de vapor en su interior, y el nivel de líquido cambia cuando varían los flujos de entrada y de salida. Los principales parámetros dinámicos son el volumen del recipiente, el nivel de líquido, la presión de operación y una restricción de presión mínima. El contenido del recipiente se puede inicializar a partir de una corriente de entrada o vaciar al comienzo de una ejecución dinámica.

#### Válvula de seguridad (válvula de seguridad de presión / válvula de alivio) {#válvula-de-seguridad-válvula-de-seguridad-de-presión-válvula-de-alivio}

##### Resumen

La válvula de seguridad (*Safety Valve*), también llamada válvula de seguridad de presión (PSV) o válvula de alivio, es una operación unitaria diseñada para simulaciones dinámicas. Modela un dispositivo de alivio de presión accionado por resorte, cuya función es evitar que los equipos presurizados (como recipientes separadores, tuberías, tanques y reactores) superen los límites seguros de presión de operación. Cuando la presión de entrada sube por encima de un punto de consigna definido por el usuario, la válvula se abre progresivamente y deja que el fluido se descargue hasta que se alivia la presión. Cuando la presión vuelve a bajar del punto de consigna, la válvula se cierra.

En DWSIM, la válvula de seguridad se clasifica como un cambiador de presión y usa el prefijo de nombre “PSV-”. Se conecta al equipo presurizado por su lado de entrada y a un colector de alivio, un tambor de purga (blowdown) o la atmósfera por su lado de salida. Como está diseñada específicamente para la simulación dinámica, su método Calculate de estado estacionario no realiza ningún cálculo: la válvula solo actúa durante las ejecuciones del integrador dinámico.

##### Conexiones

La válvula de seguridad tiene dos puertos de conexión:

| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Entrada | Entra | Conectada al equipo presurizado (recipiente, tubería, etc.) |
| Salida | Sale | Conectada al destino del alivio (sistema de purga, antorcha, atmósfera) |

Puertos de conexión de la válvula de seguridad

Para que la válvula funcione correctamente durante la simulación dinámica, las corrientes de entrada y de salida deben tener su tipo de especificación dinámica establecido en Presión (*Pressure*).

##### Puntos de consigna de presión

Dos umbrales de presión rigen el comportamiento de la válvula:

- **Presión de punto de consigna (*Set Point Pressure*):** presión a la que la válvula empieza a abrirse. Por debajo de esta presión, la válvula permanece completamente cerrada y el flujo no pasa a través de ella.

- **Presión de apertura total (*Fully Opened Pressure*):** presión a la que la válvula alcanza su apertura máxima. Entre el punto de consigna y este valor, la apertura de la válvula varía de forma continua.

El porcentaje de apertura de la válvula se calcula como:



\[
\text{Opening} (\%) = \frac{P_{\text{inlet}} - P_{\text{set point}}}{P_{\text{fully opened}} - P_{\text{set point}}}
\]


Este valor se limita entre 0% (completamente cerrada) y 100% (completamente abierta), de modo que la válvula tiene una acción modulante en lugar de un simple comportamiento todo/nada.

| **Letra** | **Área (in<sup>2</sup>)** | **Área (cm<sup>2</sup>)** |
|:----------|--------------------------:|--------------------------:|
| D         |                      0.11 |                      0.71 |
| E         |                      0.20 |                      1.26 |
| F         |                      0.31 |                      1.98 |
| G         |                      0.50 |                      3.24 |
| H         |                      0.79 |                      5.06 |
| J         |                      1.29 |                      8.30 |
| K         |                      1.84 |                     11.85 |
| L         |                      2.85 |                     18.40 |
| M         |                      3.60 |                     23.23 |
| N         |                      4.34 |                     28.00 |
| P         |                      6.38 |                     41.16 |
| Q         |                     11.05 |                     71.29 |
| R         |                     16.00 |                    103.22 |
| T         |                     26.00 |                    167.74 |

Tamaños de orificio estándar según API 526

##### Coeficientes de corrección

Tres coeficientes adimensionales permiten al usuario tener en cuenta las desviaciones reales respecto del flujo ideal en una boquilla:

- **Coeficiente de descarga (*Discharge Coefficient*) ( $K_{d}$ ):** tiene en cuenta las pérdidas debidas a la geometría real de la válvula en comparación con una boquilla ideal. Predeterminado: 1.0.

- **Coeficiente de contrapresión (*Back Pressure Coefficient*) ( $K_{b}$ ):** corrige el efecto de la presión aguas abajo (contrapresión) sobre la capacidad de alivio de la válvula, lo que es especialmente importante en las válvulas de fuelle balanceado o pilotadas. Predeterminado: 1.0.

- **Coeficiente de viscosidad (*Viscosity Coefficient*) ( $K_{v}$ ):** corrige el efecto de la viscosidad del fluido sobre el flujo a través del orificio, lo que es relevante para líquidos muy viscosos. Predeterminado: 1.0.

##### Curvas características de la válvula

La relación entre el porcentaje de apertura de la válvula y su coeficiente de flujo efectivo ( $K_{v}/K_{v,\text{max}}$ ) se puede configurar con uno de cinco tipos de característica:

- **Lineal (*Linear*):** el coeficiente de flujo es directamente proporcional al porcentaje de apertura. Es la opción predeterminada.

- **Igual porcentaje (*Equal Percentage*):** el coeficiente de flujo sigue una curva exponencial, que produce cambios de flujo pequeños con aperturas bajas y cambios grandes cerca de la apertura total. Un parámetro característico controla la forma de la curva.

- **Apertura rápida (*Quick Opening*):** el coeficiente de flujo sigue una curva de raíz cuadrada, que produce un gran aumento inicial del flujo con aperturas bajas, y ese aumento se atenúa a medida que la válvula se abre más.

- **Expresión definida por el usuario (*User-Defined Expression*):** se evalúa una expresión matemática durante la ejecución. La variable $OP$ representa el porcentaje de apertura (0–100), y están disponibles las funciones matemáticas estándar.

- **Tabla de datos (*Data Table*):** el usuario proporciona una tabla de pares de porcentaje de apertura y porcentaje de $K_{v}/K_{v,\text{max}}$ , y la válvula interpola entre ellos durante la simulación.

Las ecuaciones correspondientes son:



\[
K_{vc} = \frac{OP}{100} \quad \text{(Linear)}
\]




\[
K_{vc} = R^{\left(\frac{OP}{100} - 1\right)} \quad \text{(Equal Percentage, where } R \text{ is the characteristic parameter)}
\]




\[
K_{vc} = \sqrt{\frac{OP}{100}} \quad \text{(Quick Opening)}
\]


##### Cálculo del flujo

En cada paso de tiempo dinámico, la válvula determina el flujo másico a través del orificio según la fase del fluido de entrada.

- **Flujo de vapor (gas)**: primero, la válvula comprueba si el flujo es crítico (sónico); para ello compara la relación entre la presión de salida y la de entrada con la relación de presión crítica:



\[
r_c = \left(\frac{2}{\gamma + 1}\right)^{\frac{\gamma}{\gamma - 1}}
\]


donde $\gamma=C_{p}/C_{v}$ es la relación de capacidades caloríficas del gas.

- **Flujo crítico** (cuando $P_{2}/P_{1}\geq r_{c}$ ):



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot K_b \cdot
\sqrt{\frac{P_1 \cdot \gamma}{v_1} \cdot
\left(\frac{2}{\gamma + 1}\right)^{\frac{\gamma - 1}{\gamma + 1}}}
\]


- **Flujo no crítico** (cuando $P_{2}/P_{1}<r_{c}$ ):



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot
\sqrt{\frac{P_1}{v_1} \cdot \frac{2\gamma}{\gamma + 1} \cdot
\left[\left(\frac{P_2}{P_1}\right)^{\frac{2}{\gamma}} -
\left(\frac{P_2}{P_1}\right)^{\frac{\gamma + 1}{\gamma}}\right]}
\]


- **Flujo de líquido:**



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot K_v \cdot
\sqrt{2 \cdot (P_1 - P_2) \cdot \rho}
\]


donde $A$ es el área del orificio, $P_{1}$ y $P_{2}$ son las presiones de entrada y de salida, $v_{1}$ es el volumen específico de entrada y \$\rho\$ es la densidad del líquido de entrada.

La expansión a través de la válvula se trata como isentálpica: la entalpía de la corriente de salida es igual a la entalpía de la corriente de entrada, y la composición del fluido se mantiene sin cambios.

**Nota:** Actualmente, el flujo bifásico (mezcla de vapor y líquido) a través de la válvula no es compatible. Si la fracción de vapor de entrada está entre 0.01 y 0.99, el cálculo generará un error.

##### Resumen de las especificaciones principales

| **Propiedad** | **Descripción** | **Predeterminado** |
|:---|:---|:--:|
| Presión de punto de consigna (*Set Point Pressure*) | Presión a la que la válvula empieza a abrirse | 0 Pa |
| Presión de apertura total (*Fully Opened Pressure*) | Presión a la que la válvula está abierta al 100% | 0 Pa |
| Área del orificio (*Orifice Area*) | Área de flujo efectiva de la boquilla de la válvula | 0.71 cm<sup>2</sup> (letra D) |
| Coeficiente de descarga ($K_d$) | Corrección de las pérdidas de flujo por la geometría | 1.0 |
| Coeficiente de contrapresión ($K_b$) | Corrección por la presión aguas abajo | 1.0 |
| Coeficiente de viscosidad ($K_v$) | Corrección por la viscosidad del fluido | 1.0 |
| Characteristic Type | Curva de la relación entre la apertura y $K_v$ | Lineal |

Especificaciones principales de la válvula de seguridad

##### Notas de uso

- La válvula de seguridad solo está activa durante las ejecuciones de simulación dinámica. En modo de estado estacionario, no realiza ningún cálculo.

- Conecte el puerto de entrada a una operación unitaria presurizada (recipiente separador, segmento de tubería, tanque) y la salida al destino del alivio.

- Las dos corrientes conectadas deben usar el tipo de especificación dinámica **Presión** (*Pressure*).

- Establezca la presión de punto de consigna en la presión máxima de trabajo admisible (MAWP) del equipo o en el umbral de alivio deseado, y la presión de apertura total en la presión de acumulación (normalmente 10–21% por encima del punto de consigna, según los códigos aplicables).

- Seleccione el tamaño de orificio API 526 adecuado o use la herramienta integrada de dimensionamiento de PSV para determinar el área de orificio correcta para su escenario.

- Ajuste los coeficientes de corrección según los datos del fabricante de la válvula o la norma aplicable (API 520/521).

##### Área del orificio

El área del orificio (*Orifice Area*) define el área de flujo efectiva de la válvula cuando está completamente abierta. El usuario puede introducir un valor personalizado o elegir una de las designaciones con letras de los orificios estándar según API 526:

#### **Tanque**

En DWSIM, el modelo Tanque (*Tank*) aplica una caída de presión especificada por el usuario al fluido de proceso a temperatura constante (operación adiabática).

###### *Parámetros de entrada* {#parámetros-de-entrada-1-.unnumbered}

- Caída de presión: diferencia de presión entre las corrientes de salida y de entrada.

###### *Método de cálculo* {#método-de-cálculo-1-.unnumbered}

La presión de salida se calcula como la presión de entrada menos la caída de presión especificada. Se supone que la temperatura es constante (sin intercambio de calor). Después se realiza un flash TP en las condiciones de salida para determinar la distribución de fases y las propiedades termodinámicas de la corriente de salida.

###### *Parámetros de salida* {#parámetros-de-salida-2-.unnumbered}

Este objeto no tiene parámetros de salida.

#### **Segmento de tubería**

La operación unitaria Segmento de tubería (*Pipe Segment*) modela el flujo monofásico y bifásico de fluidos en sistemas de tuberías, y calcula la caída de presión y la transferencia de calor a lo largo de la tubería. Hay varias correlaciones de caída de presión de uso común disponibles (véase más abajo). El perfil térmico se puede calcular de forma rigurosa si se especifican los coeficientes de transferencia de calor y las condiciones ambientales. Si se combinan varios segmentos de tubería con la operación lógica Reciclo, se pueden modelar redes de tuberías complejas (p. ej., sistemas de distribución de agua).

La tubería se subdivide en secciones, y cada una de ellas puede representar un tubo recto, un accesorio (válvula, codo, te, etc.) o un cambio de elevación. Cada sección se discretiza a su vez en un número de incrementos especificado por el usuario para la integración numérica de los perfiles de presión y temperatura.

###### *Parámetros de entrada* {#parámetros-de-entrada-2-.unnumbered}

- Perfil hidráulico (*Hydraulic profile*): el editor del perfil hidráulico permite al usuario definir el tipo de cada sección (tubo recto, accesorio, etc.), el número de incrementos de cálculo, el material de la tubería, la longitud, el cambio de elevación, los diámetros interno y externo y, para una sección recta, su azimut en planta.

- Correlación de caída de presión (*Pressure drop correlation*): seleccione el modelo que se usará para calcular la caída de presión en el segmento de tubería.

- Perfil térmico (*Thermal profile*): en el editor del perfil térmico se puede definir cómo se debe calcular el perfil de temperatura en la tubería. La configuración de esta ventana es válida para **todo** el segmento de tubería. Los cambios se guardan automáticamente.

###### *Dibujo del trazado en 2.5D* {#dibujo-del-trazado-en-2.5d-.unnumbered}

El botón Dibujar en 2.5D (*Draw in 2.5D*) del editor del perfil hidráulico abre el trazado de la tubería en una vista 2.5D, tanto en la interfaz clásica como en la multiplataforma. La vista funciona como el Diseñador de la planta (*Plant Designer*) de la Red de tuberías (*Pipe Network*): cada sección recta es un tramo que empieza donde termina el anterior; su longitud y su cambio de elevación fijan cuánto avanza y cuánto sube, y su azimut fija su dirección en planta, en grados desde el este (+X) hacia el norte (+Y). Los accesorios se sitúan en los puntos entre los tramos, y la vista los dibuja en el plano de la tubería como lo hace un isométrico de tuberías: los vástagos de las válvulas apuntan hacia arriba, las curvas redondean sus esquinas, y las reducciones, las tes, los orificios, la entrada y la salida tienen sus propios símbolos. Como el cálculo no lee el azimut, el trazado en planta no cambia los resultados.

Con la herramienta Tubería (*Pipe*), el usuario dibuja el trazado en una cuadrícula de cubos, una esquina por clic, y los controles Nivel (*Level*), Paso (*Step*), Ajustar (*Snap*) y de eje funcionan como en el Diseñador de la planta. Cuando se elige un accesorio en el cuadro Accesorio (*Fitting*), un clic en un punto lo coloca allí. Los cuadros de tubería y de material fijan el tamaño y el material de la pared de los tramos que el usuario dibuje a continuación y de los tramos que estén seleccionados. Aplicar al perfil (*Apply to Profile*) escribe el dibujo de vuelta en el perfil como secciones, en orden desde la entrada, y el editor las muestra de inmediato. Si la casilla Codos en las nuevas esquinas (*Elbows at New Corners*) está marcada, Aplicar al perfil también agrega un codo en cada nueva esquina que no tenga una curva. Cuando una sección viene del perfil, conserva sus incrementos, su rugosidad y la conductividad de su pared. Leer perfil (*Read Profile*) vuelve a dibujar el perfil, y tanto Leer perfil como Cerrar (*Close*) preguntan antes de descartar los cambios que el usuario todavía no ha aplicado.

Cuando Elevaciones (*Elevations*) está activado, la vista marca cada tramo horizontal de tubería que está por encima o por debajo del nivel 0 con una línea discontinua hasta el nivel 0 y con su elevación respecto de ese nivel, por ejemplo EL +5.00 m. El nivel 0 es la altura de la entrada. Etiquetas (*Labels*) muestra los nombres de los accesorios, Tamaños (*Sizes*) agrega los tamaños de las tuberías y Exportar PNG (*Export PNG*) guarda la vista como una imagen.

El perfil también guarda el punto donde empieza la tubería en la planta. Cuando el asistente Importar segmento de tubería desde un isométrico (*Import Pipe Segment from Piping Isometric*) o la Red de tuberías escriben un perfil, asignan a cada tramo su azimut y al perfil su punto de inicio, para que la vista 2.5D y el modelo 3D dibujen la tubería donde la sitúan el isométrico o la red.




![El trazado de un segmento de tubería en la vista 2.5D de la interfaz clásica, con sus válvulas de compuerta, de retención y de bola, las curvas en sus esquinas y la elevación de su tramo superior.](images/screens_pipe/route_designer.png)

*El trazado de un segmento de tubería en la vista 2.5D de la interfaz clásica, con sus válvulas de compuerta, de retención y de bola, las curvas en sus esquinas y la elevación de su tramo superior.*



###### *Método de cálculo* {#método-de-cálculo-2-.unnumbered}

El segmento de tubería se resuelve avanzando por incrementos a lo largo de la tubería, con balances acoplados de materia y energía en cada incremento. El algoritmo usa tres bucles de iteración anidados: el bucle externo avanza por los incrementos sucesivos, el bucle intermedio hace converger la temperatura y el bucle interno hace converger la presión. El procedimiento en cada incremento es el siguiente:

1.  La temperatura y la presión de entrada se usan para estimar la presión y la temperatura de salida del incremento.

2.  Las propiedades del fluido se evalúan en la media aritmética de las condiciones de entrada y de las condiciones de salida estimadas.

3.  Las propiedades calculadas y la presión de entrada se usan para calcular la caída de presión. Con ella se calcula la presión de salida.

4.  La presión de salida calculada se compara con la estimación inicial; si la diferencia supera la tolerancia de convergencia, se actualiza la estimación y se repiten los pasos 2–3.

5.  Una vez que el bucle interno ha convergido, se calcula la temperatura de salida. Si se dio el coeficiente global de transferencia de calor (U), la temperatura de salida se calcula con la siguiente ecuación:\


\[
Q=UA\Delta T_{ml}
\]


    \
    donde: $Q$ = calor transferido, $A$ = área de transferencia de calor (superficie externa) y $\Delta T_{ml}$ = diferencia de temperatura media logarítmica.

6.  La temperatura calculada se compara con la estimada y, si su diferencia supera la tolerancia especificada, se estima una nueva temperatura y se calculan nuevas propiedades (se vuelve al paso 2).

7.  Una vez que la presión y la temperatura han convergido dentro de sus respectivas tolerancias, las condiciones de salida calculadas pasan a ser las condiciones de entrada del siguiente incremento, y el procedimiento se repite.

###### *Parámetros de salida* {#parámetros-de-salida-3-.unnumbered}

- Delta-T: variación de temperatura en el segmento de tubería.

- Delta-P: variación de presión en el segmento de tubería.

- Calor intercambiado (*Heat exchanged*): cantidad de calor intercambiada con el entorno o perdida por fricción en las paredes de la tubería.

- Resultados (tabla): los resultados se muestran sección por sección en una tabla.

- Resultados (gráfico): un gráfico muestra los perfiles de temperatura, presión, retención de líquido (holdup), velocidad y calor intercambiado.

##### Descripción de los métodos de cálculo

###### Balance de materia y de calor

Para cada sección de cada segmento, haga lo siguiente:







Paso 1 Leer las propiedades del fluido que entra en la sección

Paso 2 Para el cálculo de la viscosidad de la emulsión:





\[
\phi=\frac{Q_{l1}}{Q_{l1}+Q_{l2}}
\]




\[
\eta_{lh}=\eta_{l1}\exp\left[3.6\left(1-\phi\right)\right]
\]




\[
\eta_{ll}=\eta_{l2}\left(1+2.5\phi\frac{\left(\eta_{l1}+0.4\eta_{l2}\right)}{\left(\eta_{l1}+\eta_{l2}\right)}\right)
\]




\[
\begin{align}
\phi & >0.5:\eta_{liq}=\eta_{lh}\\
\phi & <0.33:\eta_{liq}=\eta_{ll}\\
0.33<\phi & <0.5:\eta_{liq}=\frac{\phi-0.33}{0.17}\eta_{lh}+\left(1-\frac{\phi-0.33}{0.17}\right)\eta_{ll}
\end{align}
\]








Paso 3 Para el cálculo de la viscosidad de la suspensión (slurry):





\[
\phi_{s}=\frac{Q_{s}}{Q_{l}+Q_{s}}
\]




\[
\eta_{r}=1+3\frac{\phi_{s}}{1-\frac{\phi_{s}}{0.52}}
\]




\[
\eta_{slurry}=\eta_{liq}\times\eta_{r}
\]








Paso 4 Iniciar el balance de calor de la sección, con una estimación inicial de $T_{2}$ :





\[
T_{ext}>T_{1}:T_{2}=1.005T_{1}
\]




\[
T_{ext}<T_{1}:T_{2}=\nicefrac{T_{1}}{1.005}
\]








Paso 5 Comienza el bucle de convergencia de la temperatura

Paso 6 Calcular la caída de presión de la sección con los modelos de Beggs-Brill (), Lockhart-Martinelli () o Petalas-Aziz (). Para fluidos monofásicos, el cálculo usa de forma predeterminada la correlación de Darcy-Weisbach:





\[
\Delta P_{f}=f\frac{Lv^{2}}{2gD}
\]




\[
\begin{align}
Re & <2100:f=\frac{64}{Re}\\
Re & >4000:f=\log\left[\frac{\left(\frac{k}{D}\right)}{2.8257}^{1.1096}+\left(\frac{5.8506}{Re}\right)^{0.8961}\right]\\
2100\leq Re & \leq4000:f=8\left(\frac{\left(\frac{8}{Re}\right)^{12}}{\left(\left(2.457\log\left(\frac{1}{\left(\frac{7}{Re}\right)^{0.9}+0.27\frac{\varepsilon}{D}}\right)^{16}\right)+\left(\frac{37530}{Re}\right)^{16}\right)^{1.5}}\right)^{\frac{1}{12}}
\end{align}
\]




\[
\Delta P_{h}=9.8\rho\sin\left(\arcsin\left(\frac{\Delta h}{L}\right)\right)L
\]




\[
\Delta P_{t}=\Delta P_{h}+\Delta P_{f}
\]








Paso 7 Calcular la presión de salida $P_{2}$ y compararla con el cálculo anterior. Después de 3 iteraciones de presión, acelerar la convergencia con un procedimiento de la secante:





\[
P_{2}=P_{1}-\Delta P_{t}
\]




\[
n_{iterations,P}>3:P_{2}=P_{2}-f_{P}\frac{P_{2}-P_{2,i-1}}{f_{P}-f_{P,i-1}}
\]


donde



\[
f_{P}=P_{2}-P_{2,i-1}
\]




\[
f_{P,i-1}=P_{2,i-1}-P_{2,i-2}
\]








Paso 8 Calcular el coeficiente global de transferencia de calor ( $U$ )



Si el usuario definió $U$ , leer el valor directamente de los datos de entrada. En caso contrario, calcularlo con



\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{D_{i}}{\log\left(\frac{D_{e}}{D_{i}}\right)k_{wall}}+\frac{D_{e}}{\ln\left(\frac{D_{e}+2L_{ins}}{D_{e}}\right)k_{ins}}+\frac{D_{i}}{\left(D_{e}+2L_{ins}\right)h_{e}}
\]




\[
h_{i}=\frac{k_{fluid}}{D_{i}}\frac{f}{8}\left(Re-1000\right)\frac{Pr}{1+12.7\sqrt{\frac{f}{8}}\left(Pr^{2/3}-1\right)}
\]




\[
h_{e}=0.25\frac{k_{fluid,e}}{D_{e}}Re^{0.6}Pr^{0.38}
\]








Paso 9 Calcular el calor intercambiado ( $Q$ )





\[
\Delta Q=\frac{\left(T_{2}-T_{1}\right)}{\ln\left(\frac{T_{ext}-T_{1}}{T_{ext}-T_{2}}\right)}UA
\]




\[
A=\pi D_{e}L
\]


Si se incluye la irradiación solar, entonces



\[
\Delta Q=\Delta Q+Q_{solar}
\]




\[
Q_{solar}=\frac{S_{r}}{t_{flux}}A
\]




\[
t_{flux}=\pi\frac{D_{e}^{2}}{4}L\left(Q_{v}+Q_{l}+Q_{s}\right)
\]


$Q_{v}$ , $Q_{l}$ y $Q_{s}$ son los flujos volumétricos de vapor, líquido y sólido, respectivamente.







Paso 8 Calcular la temperatura de salida $T_{2}$ y compararla con el cálculo anterior:





\[
f_{T}=T_{2}-T_{2,i-1}
\]


Si $f_{T}$ es menor que la tolerancia de convergencia, la temperatura ha convergido y el algoritmo pasa a la siguiente sección. En caso contrario, calcular las nuevas propiedades medias del fluido con $P_{avg}=\frac{\left(P_{1}-P_{2}\right)}{2}$ y $T_{avg}=\frac{\left(T_{1}-T_{2}\right)}{2}$ y volver al paso 2.

#### **Válvula**

La válvula (*Valve*) modela un proceso de estrangulamiento isentálpico: el fluido sufre una reducción de presión a entalpía constante, y un flash presión–entalpía (PH) a la presión reducida determina la temperatura y el estado de fases de salida.

###### *Parámetros de entrada* {#parámetros-de-entrada-3-.unnumbered}

- Caída de presión: diferencia de presión entre las corrientes de salida y de entrada.

###### *Método de cálculo* {#método-de-cálculo-3-.unnumbered}

La presión de salida se calcula como la presión de entrada menos la caída de presión especificada. Después, un flash presión–entalpía (PH) a la presión de salida y con la entalpía de entrada determina la temperatura y el estado de fases de salida. Como el proceso es isentálpico, la temperatura de salida suele ser igual o inferior a la de entrada (enfriamiento de Joule–Thomson), excepto en los fluidos cuyo coeficiente de Joule–Thomson es negativo en las condiciones de operación.

###### *Parámetros de salida* {#parámetros-de-salida-4-.unnumbered}

- Delta-T: caída de temperatura observada en el proceso de expansión en la válvula.

##### Tipos de relación entre la apertura (OP) y el coeficiente de flujo (Kv\[Cv\])

- **Lineal (*Linear*)**



\[
K_{V}=K_{Vmax}\times OP
\]


- **Apertura rápida (*Quick Opening*)**



\[
K_{V}=K_{Vmax}\times\sqrt{OP}
\]


- **Igual porcentaje (*Equal Percentage*)**



\[
K_{V}=K_{Vmax}\times R^{OP-1}
\]


donde $R$ es el parámetro característico (intervalo: 20 - 50)

- **Expresión definida por el usuario (*User-Defined Expression*)**



\[
K_{V}=K_{Vmax}\times f(OP)
\]


- **Tabla de datos (*Data Table*)**

El valor real del coeficiente de flujo se determina por interpolación de los datos de una tabla definida por el usuario.

#### **Bomba**

La bomba (*Pump*) aumenta la presión de una corriente líquida convirtiendo trabajo de eje en energía hidráulica. El trabajo ideal (isentrópico) se corrige con una eficiencia adiabática especificada por el usuario para tener en cuenta las irreversibilidades (fricción, pérdidas por recirculación, etc.).

###### *Modos de cálculo* {#modos-de-cálculo-1-.unnumbered}

El modo de cálculo decide qué valores especifica el usuario y cuáles calcula la bomba.

- Aumento de presión (*Pressure Increase*): se especifica el aumento de presión; se calculan la presión de salida, la potencia y la temperatura de salida.

- Presión de salida (*Outlet Pressure*): se especifica la presión de descarga; el resto se obtiene como en el modo anterior.

- Potencia (*Power*): se especifica la potencia en el eje; se calcula el aumento de presión.

- Corriente de energía (*Energy Stream*): como en el modo Potencia, con la potencia leída de la corriente de energía conectada a la bomba.

- Curvas de rendimiento (*Performance Curves*): el punto de operación se lee de las curvas de altura, eficiencia, potencia y NPSHr (véase más abajo).

- Positive Displacement: el flujo se obtiene del desplazamiento, la velocidad y la eficiencia volumétrica (véase más abajo).

###### *Parámetros de entrada* {#parámetros-de-entrada-4-.unnumbered}

- Eficiencia (%) (*Efficiency (%)*): eficiencia adiabática de la bomba. Se usa en todos los modos excepto en Curvas de rendimiento con una curva de eficiencia.

- Aumento de presión, Presión de salida o Potencia: la especificación del modo seleccionado.

- Curvas de rendimiento: las curvas y la velocidad de operación.

- Positive Displacement: el desplazamiento por revolución, la eficiencia volumétrica, el ajuste de la válvula de alivio, la velocidad de operación y la presión de salida.

###### *Método de cálculo* {#método-de-cálculo-4-.unnumbered}

En los modos Aumento de presión y Presión de salida, la presión de descarga es conocida:



\[
P_{2}=P_{1}+\Delta P
\]


La potencia en el eje y la entalpía de salida se obtienen del aumento de presión, la densidad del líquido a la entrada y la eficiencia:



\[
Pot=\frac{W\,\Delta P}{\rho\,\eta}
\]




\[
H_{2}=H_{1}+\frac{Pot}{W}
\]


El trabajo que se pierde por la eficiencia queda en el líquido como calor, por lo que la salida está ligeramente más caliente que la entrada. La temperatura de salida se obtiene de un flash PH a $P_{2}$ y $H_{2}$ .

En los modos Potencia y Corriente de energía, la potencia es conocida y se calcula el aumento de presión. La parte eficiente de la potencia eleva la presión, y toda la potencia llega al líquido como entalpía, el resto como calor, igual que en los otros dos modos:



\[
P_{2}=P_{1}+\frac{\rho\,\eta\,Pot}{W}
\]




\[
H_{2}=H_{1}+\frac{Pot}{W}
\]


La temperatura de salida se obtiene de nuevo de un flash PH. El NPSH disponible se calcula a partir de la presión de burbuja de la alimentación a la temperatura de entrada:



\[
NPSH_{a}=\frac{P_{1}-P_{bub}\left(T_{1}\right)}{\rho\,g}
\]


donde:







$Pot$ potencia en el eje

$W$ flujo másico

$\rho$ densidad del líquido a la entrada

$\eta$ eficiencia de la bomba

$H_{1},H_{2}$ entalpía específica de entrada y de salida

$P_{1},P_{2}$ presión de entrada y de salida

$P_{bub}$ presión de burbuja de la alimentación

$g$ aceleración de la gravedad



###### *Parámetros de salida* {#parámetros-de-salida-5-.unnumbered}

- Aumento de presión y Presión de salida, cuando no son la especificación.

- Potencia requerida (*Power Required*): potencia en el eje.

- Diferencia de temperatura (*Temperature Difference*): aumento de temperatura del líquido.

- Altura manométrica (*Head*): aumento de presión expresado como altura de líquido.

- NPSH disponible (*Available NPSH*).

###### *Curvas de rendimiento* {#curvas-de-rendimiento-.unnumbered}

En el modo de cálculo Curvas de rendimiento, la bomba se describe mediante sus curvas medidas en lugar de una eficiencia fija: altura, potencia, eficiencia y NPSHr frente al flujo, cada una como una tabla de puntos con sus propias unidades, que se edita en el editor de curvas de cualquiera de las dos interfaces. La curva de altura es obligatoria; si la curva de eficiencia está desactivada, la bomba usa la eficiencia introducida en el editor, y si la curva de potencia está desactivada, la potencia se obtiene de la altura y la eficiencia. La bomba no extrapola: si un flujo está fuera del intervalo de una curva, la bomba lo informa como un error en lugar de estimar el valor.

Una bomba accionada por un variador de frecuencia funciona a una velocidad distinta de aquella a la que se midieron sus curvas. El campo Velocidad de operación (*Operating Speed*) fija esa velocidad; si se deja en cero, la bomba funciona a la velocidad de sus curvas. Cuando la bomba tiene un único conjunto de curvas, las demás velocidades se cubren con las leyes de afinidad: el punto de operación se lee en el flujo dividido por la relación de velocidades, la altura y el NPSHr se escalan con el cuadrado de esa relación, la potencia con su cubo, y la eficiencia se considera invariable a lo largo de la parábola de afinidad. Es la aproximación adecuada para una bomba con una sola curva publicada.

Para una bomba de frecuencia variable, el fabricante suele publicar un conjunto de datos: un conjunto de curvas por cada velocidad medida. El editor de curvas acepta cualquier número de ellos, cada uno identificado por la velocidad a la que se midió y etiquetado con la frecuencia de alimentación que haría funcionar la bomba a esa velocidad, que se obtiene a partir de la frecuencia indicada para la velocidad de referencia. Entre dos velocidades medidas, la bomba lee el punto de operación en ambos conjuntos al flujo real e interpola linealmente entre las dos lecturas, de modo que sigue la eficiencia y el NPSHr medidos en lugar de suponerlos. Por encima de la velocidad medida más alta o por debajo de la más baja, el conjunto más cercano se escala con las leyes de afinidad, y el registro del diagrama de flujo indica que las curvas se extrapolaron. Los conjuntos se guardan con la simulación, y el editor de curvas clásico exporta e importa todo el conjunto de datos como un archivo JSON.

###### *Desplazamiento positivo* {#desplazamiento-positivo-.unnumbered}

Una bomba de medición, dosificadora o de émbolo es lo opuesto a una bomba centrífuga: entrega el volumen que barre por revolución, multiplicado por su velocidad y su eficiencia volumétrica, de modo que el flujo es lineal con la rotación y no depende de la presión de descarga. El modo de cálculo Positive Displacement modela la máquina de esa manera. El desplazamiento, la eficiencia volumétrica y el ajuste de alivio se introducen con los demás datos de la bomba; la presión en la descarga es la que impone la línea, limitada por el ajuste de alivio, que representa la válvula de alivio que necesita toda máquina de este tipo. La potencia en el eje se obtiene del flujo entregado, el aumento de presión y la eficiencia de la bomba.

Los flujos volumétrico y másico entregados se informan como propiedades de la bomba, y el registro del diagrama de flujo indica cuándo la corriente de alimentación trae un flujo distinto del que desplaza la bomba; en una instalación real, esa diferencia es lo que absorben el acumulador de succión o la válvula de alivio. En modo dinámico, la máquina actúa como la fuente de flujo de su línea: el flujo entregado sigue la velocidad del accionamiento a través de la inercia y el par del motor, de modo que un controlador de flujo que escribe la velocidad es el lazo que fija la dosis. Las leyes de afinidad no se aplican a esta máquina, y la bomba no tiene una curva de altura que se pueda escalar.

#### **Compresor/expansor**

El compresor/expansor (*Compressor/Expander*) modela la compresión o la expansión de una corriente en fase vapor. El proceso de referencia ideal es isentrópico (entropía constante); las irreversibilidades se tienen en cuenta mediante una eficiencia especificada por el usuario. El usuario elige entre una trayectoria termodinámica adiabática (isentrópica) o politrópica, según los datos de rendimiento disponibles.

###### *Parámetros de entrada* {#parámetros-de-entrada-5-.unnumbered}

- Delta-P: variación de presión en el equipo.

- Eficiencia (*Efficiency*): eficiencia adiabática/politrópica;

- Ignore liquid in the inlet stream: define si el cálculo debe ignorar el líquido que haya en la corriente de entrada;

- Trayectoria termodinámica (*Thermodynamic path*): seleccione la trayectoria termodinámica según los datos experimentales o de campo disponibles.

###### *Método de cálculo* {#método-de-cálculo-5-.unnumbered}

La potencia isentrópica (adiabática) o politrópica se calcula a partir de:



\[
P=\frac{H_{2s}-H_{1}}{\eta}W
\]


para el compresor, y



\[
P=\left(H_{2s}-H_{1}\right)\times W\times\eta
\]


para el expansor, donde:







$H_{2s}$ Entalpía de salida para el proceso isentrópico

$H_{1}$ Entalpía de entrada

$W$ Flujo másico

$\eta$ Eficiencia adiabática o politrópica



Los coeficientes isentrópico (adiabático) y politrópico se calculan a partir de:



\[
n_{i}=\frac{\ln\left(P_{2}/P_{1}\right)}{\ln\left(\rho_{2i}/\rho_{1}\right)}
\]




\[
n_{p}=\frac{\ln\left(P_{2}/P_{1}\right)}{\ln\left(\rho_{2}/\rho_{1}\right)}
\]


donde:







$\rho_{2i}$ Densidad del gas de salida calculada con la entropía del gas de entrada



Las alturas adiabática y politrópica se calculan a partir de:



\[
H=\frac{P}{W\times g}
\]








donde:

$H$ Altura adiabática o politrópica

$P$ Potencia adiabática o politrópica

$W$ Flujo másico

$\eta$ Eficiencia adiabática o politrópica

$g$ Constante gravitacional (9.8 m/s2)



#### **Calentador/enfriador**

El calentador (*Heater*) y el enfriador (*Cooler*) son modelos de intercambio de calor de un solo lado: agregan o retiran energía térmica de una corriente de proceso sin modelar explícitamente el fluido de servicio. Se usan para representar hornos, calentadores eléctricos, intercambiadores con agua de enfriamiento o cualquier otro dispositivo cuya carga térmica o condición de salida se conoce, cuando no es necesario simular su corriente de servicio.

###### *Modos de cálculo* {#modos-de-cálculo-2-.unnumbered}

- **Corriente de energía (*Energy Stream*):** el flujo de energía de una corriente conectada se usa para calentar o enfriar la corriente de entrada.

- **Define Outlet Temperature:** se define la temperatura de salida, y la cantidad de calor agregada o retirada se calcula y se escribe en la corriente de energía.

- **Define Outlet Vapor Fraction:** se define la calidad del fluido de salida, y la cantidad de calor que se debe agregar o retirar se escribe en la corriente de energía.

- **Variación de temperatura (*Temperature Change*):** se define la diferencia de temperatura, y la cantidad de calor que se debe agregar o retirar se escribe en la corriente de energía.

- **Calor agregado/retirado (*Heat Added/Removed*):** el calor agregado o retirado se define directamente en la operación unitaria.

###### *Parámetros de entrada/salida* {#parámetros-de-entradasalida-.unnumbered}

- **Caída de presión (*Pressure Drop*) (solo entrada):** define la caída de presión en el calentador/enfriador.

- **Calentamiento/enfriamiento (*Heating/Cooling*):** se usa como dato de entrada en el modo de cálculo *Calor agregado/retirado*; en los demás casos es un valor calculado.

- **Eficiencia (*Efficiency*) (solo entrada):** eficiencia del calentamiento/enfriamiento.

- **Fracción de vapor a la salida (*Outlet Vapor Fraction*):** se usa como dato de entrada en el modo *Define Outlet Vapor Fraction*; en los demás casos es un valor calculado.

- **Temperatura de salida (*Outlet Temperature*):** se usa como dato de entrada en el modo *Define Outlet Temperature*; en los demás casos es un valor calculado.

- **Variación de temperatura:** se usa como dato de entrada en el modo *Variación de temperatura*; en los demás casos es un valor calculado.

#### Columna shortcut

##### Resumen

La columna shortcut (*Shortcut Column*) es una operación unitaria que realiza cálculos aproximados de diseño de destilación mediante métodos shortcut clásicos. En lugar de resolver las ecuaciones MESH completas etapa por etapa de una columna rigurosa, aplica el método de Fenske–Underwood–Gilliland (FUG) para estimar rápidamente el número mínimo de etapas, la relación de reflujo mínima, el número real de etapas ideales, la ubicación óptima de la etapa de alimentación, los flujos internos y las cargas térmicas del condensador y del rehervidor. Es muy adecuada para el diseño de procesos en etapas tempranas, los estudios de dimensionamiento de equipos y la generación de estimaciones iniciales para simulaciones de columnas rigurosas.

La columna shortcut acepta una única corriente de alimentación multicomponente y produce un destilado y un producto de fondo. La separación se caracteriza especificando un componente **clave ligero** y un componente **clave pesado**, cuyas recuperaciones en los productos de cabeza y de fondo definen la separación deseada. La columna usa el paquete de propiedades termodinámicas conectado para calcular los valores K, las volatilidades relativas y las entalpías de los productos en las condiciones de operación.

##### Conexiones

| **Puerto** | **Sentido** | **Tipo** | **Descripción** |
|:---|:---|:---|:---|
| Alimentación | Entrada | Materia | Corriente de alimentación única |
| Destilado | Salida | Materia | Producto de cabeza |
| Fondo | Salida | Materia | Producto de fondo |
| Carga térmica del condensador (*Condenser Duty*) | Salida | Energía | Calor retirado por el condensador (opcional) |
| Carga térmica del rehervidor (*Reboiler Duty*) | Entrada | Energía | Calor agregado en el rehervidor (opcional) |

Conexiones de la columna shortcut

##### Tipos de condensador

| **Tipo** | **Descripción** |
|:---|:---|
| Condensador total | Todo el vapor de cabeza se condensa. El destilado se extrae como líquido saturado o subenfriado. El reflujo se devuelve como líquido. La temperatura del destilado se calcula en el punto de burbuja. |
| Condensador parcial | El vapor de cabeza solo se condensa parcialmente. El destilado se extrae como vapor saturado en equilibrio con el líquido de reflujo. La temperatura del destilado se calcula en el punto de rocío. |

Tipos de condensador

##### Especificación y recuperación de los componentes clave

El usuario designa un componente como **clave ligero (LK)**, el más volátil de los dos componentes clave, que debe ir principalmente al destilado, y otro como **clave pesado (HK)**, el menos volátil de los dos, que debe ir principalmente al fondo. Se supone que todos los componentes más ligeros que el LK van completamente al destilado (no clave ligeros), y que todos los componentes más pesados que el HK van completamente al fondo (no clave pesados).

La recuperación se controla indirectamente mediante dos especificaciones de pureza:

- **Fracción molar del clave pesado en el destilado** ( $x_{D,\text{HK}}$ ): controla cuánto HK puede aparecer en el producto de cabeza (predeterminado: 0.01).

- **Fracción molar del clave ligero en el fondo** ( $x_{B,\text{LK}}$ ): controla cuánto LK puede aparecer en el producto de fondo (predeterminado: 0.01).

Después se resuelve de forma iterativa la distribución de todos los demás componentes no clave (distribuidos) entre los dos productos.

##### Secuencia de cálculo

###### Paso 1: caracterización de la alimentación {#paso-1-caracterización-de-la-alimentación-.unnumbered}

El parámetro de condición térmica de la alimentación $q$ se calcula a partir de la entalpía de la alimentación con respecto a sus entalpías en el punto de burbuja y en el punto de rocío:



\[
q=1+\frac{h_{\text{bub}}-h_{F}}{h_{\text{dew}}-h_{\text{bub}}}
\]


donde $h_{F}$ es la entalpía molar de la alimentación, $h_{\text{bub}}$ es la entalpía en el punto de burbuja y $h_{\text{dew}}$ es la entalpía en el punto de rocío, a la presión de la alimentación.

###### Paso 2: volatilidades relativas {#paso-2-volatilidades-relativas-.unnumbered}

Los valores K de todos los componentes se evalúan a la temperatura y la presión de la alimentación con el paquete de propiedades seleccionado. La volatilidad relativa de cada componente se define con respecto al clave pesado:



\[
\alpha_{i}=\frac{K_{i}}{K_{\text{HK}}}
\]


Después, los componentes se clasifican como no clave ligeros ( $\alpha_{i}>\alpha_{\text{LK}}$ ), no clave distribuidos ( $\alpha_{\text{HK}}<\alpha_{i}<\alpha_{\text{LK}}$ ) o no clave pesados ( $\alpha_{i}<\alpha_{\text{HK}}$ ).

###### Paso 3: número mínimo de etapas (ecuación de Fenske) {#paso-3-número-mínimo-de-etapas-ecuación-de-fenske-.unnumbered}

El número mínimo de etapas ideales a reflujo total es:



\[
N_{\min}=\frac{\ln\!\left(\dfrac{x_{D,\text{LK}}}{x_{D,\text{HK}}}\cdot\dfrac{x_{B,\text{HK}}}{x_{B,\text{LK}}}\right)}{\ln\!\left(\dfrac{\alpha_{\text{LK}}}{\alpha_{\text{HK}}}\right)}
\]


La ecuación de Fenske también se usa de forma iterativa para distribuir cada componente no clave entre los dos productos, de forma coherente con las recuperaciones especificadas de los componentes clave.

###### Paso 4: relación de reflujo mínima (método de Underwood) {#paso-4-relación-de-reflujo-mínima-método-de-underwood-.unnumbered}

La ecuación de Underwood encuentra la raíz \$\theta\$ (en el intervalo $\alpha_{\text{HK}}<\theta<\alpha_{\text{LK}}$ ) de:



\[
\sum_{i=1}^{C}\frac{\alpha_{i}\,z_{i}}{\alpha_{i}-\theta}=1-q
\]


La relación de reflujo mínima es entonces:



\[
R_{\min}=\sum_{i=1}^{C}\frac{\alpha_{i}\,x_{D,i}}{\alpha_{i}-\theta}-1
\]


Cuando hay componentes no clave distribuidos, existen varias raíces $\theta$ (una entre cada par de valores $\alpha$ de componentes adyacentes), y el sistema de ecuaciones resultante se resuelve por inversión de matrices. Si la relación de reflujo especificada es menor que $R_{\min}$ , el cálculo genera un error.

###### Paso 5: número real de etapas (correlación de Gilliland) {#paso-5-número-real-de-etapas-correlación-de-gilliland-.unnumbered}

El número real de etapas ideales se obtiene de la correlación de Gilliland:



\[
X=\frac{R-R_{\min}}{R+1}
\]




\[
Y=0.75\left(1-X^{0.5668}\right)
\]




\[
N=\frac{Y+N_{\min}}{1-Y}
\]


donde $R$ es la relación de reflujo de operación especificada.

###### Paso 6: flujos internos {#paso-6-flujos-internos-.unnumbered}

Los flujos molares en cada sección de la columna son:



\[
\begin{align}
L &= R \cdot D & &\text{(rectifying liquid)} \\
V &= D + L & &\text{(rectifying vapor)} \\
L' &= L + q \cdot F & &\text{(stripping liquid)} \\
V' &= L' - B & &\text{(stripping vapor)}
\end{align}
\]


donde $D$ es el flujo molar de destilado, $B$ es el flujo molar de fondo y $F$ es el flujo molar de alimentación.

###### Paso 7: etapa de alimentación óptima (Kirkbride/Fenske) {#paso-7-etapa-de-alimentación-óptima-kirkbridefenske-.unnumbered}

La ubicación óptima de la etapa de alimentación, contada desde la parte superior, se estima como:



\[
N_{F}=\frac{N_{\min,S}}{N_{\min}}\cdot N
\]


donde $N_{\min,S}$ es el número mínimo de etapas de Fenske solo para la sección de agotamiento, calculado con la volatilidad relativa de la sección de agotamiento y las composiciones de los componentes clave en el fondo.

###### Paso 8: temperaturas y entalpías de los productos {#paso-8-temperaturas-y-entalpías-de-los-productos-.unnumbered}

La temperatura del destilado se calcula mediante un flash de la composición del destilado a la presión del condensador con una fracción de vapor de 0 (condensador total) o 1 (condensador parcial).

La temperatura del fondo se calcula mediante un flash de la composición del fondo a la presión del rehervidor con una fracción de vapor de 0 (punto de burbuja).

###### Paso 9: cargas térmicas {#paso-9-cargas-térmicas-.unnumbered}

**Carga térmica del condensador** (negativa, retirada de calor):

Para un condensador total:



\[
Q_{C}=-\left(h_{L}-h_{V}^{\text{sat}}\right)\left(L+D\right)
\]


Para un condensador parcial:



\[
Q_{C}=-\left(h_{L}-h_{D}\right)L
\]


donde $h_{L}$ es la entalpía del líquido saturado a la presión del condensador y $h_{V}^{\text{sat}}$ (o $h_{D}$ ) es la entalpía del vapor saturado.

**Carga térmica del rehervidor** (positiva, aporte de calor), a partir del balance de energía global de la columna:



\[
Q_{R}=D\,h_{D}+B\,h_{B}-F\,h_{F}-Q_{C}
\]


Todas las entalpías están en base molar.

#### Columna de destilación rigurosa

##### Resumen

La columna de destilación (*Distillation Column*) rigurosa es una operación unitaria que modela la separación de una mezcla multicomponente en dos o más corrientes de producto, aprovechando las diferencias de volatilidad de los componentes a lo largo de una serie de etapas de equilibrio. A diferencia de la columna shortcut (*Shortcut Column*), que se basa en correlaciones aproximadas (Fenske, Underwood, Gilliland), el modelo riguroso resuelve simultáneamente para cada etapa el conjunto completo de ecuaciones MESH (balances de materia, relaciones de equilibrio, restricciones de suma y balances de calor (entalpía)).

En DWSIM, la columna de destilación admite varias corrientes de alimentación en etapas arbitrarias, extracciones laterales de líquido y de vapor, intercambiadores de calor entre etapas y pump-arounds. La columna está delimitada por un condensador en la parte superior y un rehervidor en el fondo. También se puede configurar como absorbedor con rehervidor (*Reboiled Absorber*), sin condensador, o como absorbedor con reflujo (*Refluxed Absorber*), sin rehervidor, para modelar de forma independiente secciones de agotamiento y de enriquecimiento.

##### Estructura de la columna

Una columna de destilación rigurosa consta de $N$ etapas de equilibrio numeradas de arriba abajo. La etapa 1 es el condensador y la etapa $N$ es el rehervidor. Cada etapa $j$ recibe líquido de la etapa superior ( $L_{j-1}$ ), vapor de la etapa inferior ( $V_{j+1}$ ) y, opcionalmente, una corriente de alimentación ( $F_{j}$ ). También se pueden especificar extracciones laterales de líquido y de vapor ( $U_{j}$ y $W_{j}$ , respectivamente) y una carga térmica de la etapa ( $Q_{j}$ ).

##### Ecuaciones MESH

Para cada etapa $j$ y cada componente $i$ , el solver riguroso satisface el siguiente sistema de ecuaciones:

- **Balance de materia (M):**



\[
M_{i,j}=L_{j-1}\,x_{i,j-1}+V_{j+1}\,y_{i,j+1}+F_{j}\,z_{i,j}-(L_{j}+U_{j})\,x_{i,j}-(V_{j}+W_{j})\,y_{i,j}=0
\]


donde $x_{i,j}$ y $y_{i,j}$ son las fracciones molares del componente $i$ en el líquido y en el vapor de la etapa \$j\$, $z_{i,j}$ es la composición de la alimentación, $U_{j}$ es el flujo de la extracción lateral de líquido y $W_{j}$ es el flujo de la extracción lateral de vapor.

- **Relación de equilibrio (E):**



\[
E_{i,j}=y_{i,j}-\eta_{j}\,K_{i,j}\,x_{i,j}-(1-\eta_{j})\,y_{i,j}^{*}=0
\]


donde $K_{i,j}$ es la relación de equilibrio líquido-vapor que evalúa el paquete de propiedades termodinámicas seleccionado y $\eta_{j}$ es la eficiencia de etapa de Murphree (predeterminado: 1.0 para una etapa ideal).

- **Restricciones de suma (S):**



\[
S_{j}^{L}=\sum_{i=1}^{C}x_{i,j}-1=0\qquad\qquad S_{j}^{V}=\sum_{i=1}^{C}y_{i,j}-1=0
\]


- **Balance de energía (H):**



\[
H_{j}=L_{j-1}\,h_{j-1}^{L}+V_{j+1}\,h_{j+1}^{V}+F_{j}\,h_{j}^{F}-(L_{j}+U_{j})\,h_{j}^{L}-(V_{j}+W_{j})\,h_{j}^{V}-Q_{j}=0
\]


donde $h^{L}$ , $h^{V}$ y $h^{F}$ son las entalpías molares del líquido, del vapor y de la alimentación.

##### Tipos de condensador

El condensador de la columna se puede configurar en uno de tres modos:

| **Tipo** | **Descripción** |
|:---|:---|
| Condensador total | Todo el vapor de cabeza se condensa a líquido. El destilado |
|  | se extrae como líquido subenfriado o saturado. Se puede especificar |
|  | un subenfriamiento $\Delta T$ opcional. |
| Condensador parcial | Solo se condensa una parte del vapor de cabeza. El destilado |
|  | se extrae como vapor en equilibrio con el líquido de reflujo. |
| Reflujo total (*Full Reflux*) | Todo el líquido condensado vuelve a la columna como reflujo. |
|  | No se extrae producto destilado. |

Tipos de condensador

Se necesitan dos especificaciones independientes para definir completamente la columna: una asociada al condensador y otra al rehervidor. Los tipos de especificación disponibles son:

| **Tipo de especificación** | **Descripción** |
|:---|:---|
| Carga térmica (*Heat Duty*) | Carga térmica del condensador o del rehervidor ($Q$, en W) |
| Flujo molar del producto (*Product Molar Flow Rate*) | Flujo molar total de destilado o de fondo (mol/s) |
| Flujo másico del producto (*Product Mass Flow Rate*) | Flujo másico total de destilado o de fondo (kg/s) |
| Component Molar Flow Rate | Flujo molar de un componente específico en el producto (mol/s) |
| Component Mass Flow Rate | Flujo másico de un componente específico en el producto (kg/s) |
| Component Fraction | Fracción molar o másica de un componente en el producto |
| Component Recovery | Fracción de un componente de la alimentación que se recupera en el producto (%) |
| Stream Ratio | Relación de reflujo ($L/D$) o relación de vapor del rehervidor ($V/B$) |
| Temperatura | Temperatura de la etapa (K) |
| Recuperación de la alimentación (*Feed Recovery*) | Recuperación global de la alimentación en el producto (%) |

Tipos de especificación de la columna

##### Métodos de resolución

DWSIM ofrece cuatro métodos de resolución integrados para la columna rigurosa, y cada uno tiene distintos puntos fuertes:

| **Método** | **Descripción** |
|:---|:---|
| Wang-Henke (Bubble Point) | Método clásico de matriz tridiagonal. Usa las temperaturas de las etapas $T_j$ y los flujos de vapor $V_j$ como variables de corte. Resuelve el balance de materia linealizado con el algoritmo de Thomas y actualiza las temperaturas mediante cálculos de punto de burbuja. Es el más adecuado para sistemas de intervalo de ebullición estrecho, en los que la temperatura depende fuertemente de la composición. |
| Modified Wang-Henke | Variante mejorada del método del punto de burbuja, con un mejor comportamiento de convergencia en sistemas difíciles o de intervalo de ebullición amplio. |
| Naphtali-Sandholm (Simultaneous Correction) | Resuelve todas las ecuaciones MESH simultáneamente con un método de Newton-Raphson y una matriz jacobiana completa. Es más robusto para sistemas muy no ideales, columnas con varias alimentaciones y extracciones laterales, y problemas en los que el método del punto de burbuja no converge. |
| Burningham-Otto (Sum-Rates) | Actualiza los flujos de líquido a partir de la suma de los balances de materia de los componentes en lugar de los balances de energía. Está diseñado para absorbedores y columnas de agotamiento en los que el perfil de temperatura es relativamente plano y el método del punto de burbuja está mal condicionado. |

Métodos de resolución disponibles

También se pueden registrar solvers externos (de terceros) mediante la interfaz de plug-ins.

Cuando los métodos de punto de burbuja (Wang-Henke y Modified Wang-Henke) no convergen, DWSIM prueba sucesivamente los siguientes pasos y se detiene en el primero que converge:

- el solver se ejecuta con el paso de temperatura propio de la columna (la Fracción del paso de temperatura (*Temperature Step Fraction*) de los parámetros de convergencia) y con todas sus iteraciones disponibles;

- el paso de temperatura se reduce a 0.25 y después a 0.1, y cada intento dispone de menos iteraciones;

- la ruta para intervalos de ebullición amplios, que mueve las temperaturas de las etapas mediante pasos de Broyden; su solución solo se acepta cuando los puntos de burbuja de las etapas cierran dentro de la tolerancia;

- la columna se resuelve de nuevo a partir de nuevas estimaciones iniciales, construidas con los productos separados por volatilidad;

- el solver Naphtali-Sandholm, a partir de las mismas estimaciones iniciales.

Una advertencia en el registro informa de cada paso. Si todos los pasos fallan, se informa el error del solver de punto de burbuja. Si una columna converge en el primer paso, se resuelve exactamente igual que antes.

##### Estrategias de inicialización

Unas buenas estimaciones iniciales son fundamentales para la convergencia de los cálculos rigurosos de columnas. DWSIM ofrece cuatro esquemas de inicialización:

- **Direct:** usa la especificación del problema tal cual, sin modificaciones.

- **Ideal K-values:** inicializa las relaciones de equilibrio a partir de la ley de Raoult ( $K_{i}=P_{i}^{\text{sat}}/P$ ), lo que proporciona un punto de partida sencillo para el perfil de composición.

- **Ideal Enthalpies:** inicializa las entalpías de las etapas a partir de reglas de mezcla ideales.

- **Ideal K-values and Enthalpies:** combina ambas idealizaciones para obtener la simplificación inicial más amplia.

El usuario también puede proporcionar estimaciones iniciales manuales de las temperaturas de las etapas, de los flujos de vapor y de líquido y de las composiciones. Si la opción **Auto-Update Initial Estimates** está activada, la solución convergida de la ejecución anterior se guarda y se reutiliza como punto de partida para los cálculos siguientes.

##### Parámetros de convergencia

| **Parámetro** | **Descripción** | **Predeterminado** |
|:---|:---|:--:|
| Número máximo de iteraciones (*Maximum Iterations*) | Límite superior de iteraciones del solver | 100 |
| Tolerancia del lazo interno (*Internal Loop Tolerance*) | Criterio de convergencia del lazo interno | $1 \times 10^{-5}$ |
| Tolerancia del lazo externo (*External Loop Tolerance*) | Criterio de convergencia del lazo externo | $1 \times 10^{-5}$ |
| Broyden Acceleration | Usar el método de Broyden para acelerar | Activada |
|  | las actualizaciones por sustitución sucesiva |  |

Parámetros de convergencia

Opcionalmente, se puede generar un informe detallado de convergencia que registra la norma del error en cada iteración.

##### Propiedades de las etapas

Cada etapa de equilibrio tiene las siguientes propiedades configurables:

| **Propiedad** | **Descripción** | **Predeterminado** |
|:---|:---|:--:|
| Presión ($P_j$) | Presión de operación de la etapa (Pa) | — |
| Eficiencia ($\eta_j$) | Eficiencia de plato de Murphree (0–1) | 1.0 |
| Carga térmica (*Heat Duty*, $Q_j$) | Calor externo agregado o retirado (W) | 0 |
| Extracción lateral de líquido ($U_j$) | Flujo de extracción de líquido (mol/s) | 0 |
| Extracción lateral de vapor ($W_j$) | Flujo de extracción de vapor (mol/s) | 0 |

Propiedades de las etapas

Para el diseño detallado hay disponibles parámetros hidráulicos adicionales de los platos: coeficiente de caída de presión del plato seco, área total de los orificios, longitud del bajante, altura del bajante y coeficientes de la ecuación del flujo de líquido.

##### Conexiones

| **Puerto** | **Sentido** | **Tipo** | **Descripción** |
|:---|:---|:---|:---|
| Alimentación(es) | Entrada | Materia | Una o más alimentaciones en cualquier etapa |
| Destilado | Salida | Materia | Producto líquido de cabeza (condensador total) |
|  |  |  | o producto vapor de cabeza (condensador parcial) |
| Fondo | Salida | Materia | Producto líquido de fondo |
| Vapor de cabeza | Salida | Materia | Vapor del condensador parcial (si corresponde) |
| Extracción(es) lateral(es) de líquido | Salida | Materia | Líquido extraído de etapas intermedias |
| Extracción(es) lateral(es) de vapor | Salida | Materia | Vapor extraído de etapas intermedias |
| Carga térmica del condensador (*Condenser Duty*) | Salida | Energía | Calor retirado por el condensador |
| Carga térmica del rehervidor (*Reboiler Duty*) | Entrada | Energía | Calor suministrado al rehervidor |
| Intercambiadores intermedios | Entrada/Salida | Energía | Cargas de calentamiento o enfriamiento por etapa |

Conexiones de la columna de destilación

##### Especificaciones secundarias<span id="sec:column-secondary-specs" label="sec:column-secondary-specs"></span>

Las especificaciones del condensador y del rehervidor fijan magnitudes de la propia columna: relación de reflujo, caudales de los productos, cargas térmicas, composiciones. Una torre de refinería se opera para cumplir calidades de producto, como el punto D86 95 % del diésel o el punto de inflamación del queroseno. Las especificaciones secundarias fijan directamente estas calidades: cada una indica una propiedad de un producto de la columna y un valor objetivo, y mueve una de las variables libres de la columna hasta que el producto alcanza el objetivo.

**Dónde encontrarlas:** en la interfaz de Windows, abra el editor de la columna y seleccione la pestaña Secundarias (*Secondary*) en el área de especificaciones. En la interfaz multiplataforma, la pestaña Secundarias está en Especificaciones (*Specifications*), en el editor de la columna. Cada fila es una especificación, con los siguientes campos:

- **Producto (*Product*):** el producto de la columna en el que se lee la propiedad (destilado, vapor de cabeza, fondo o una extracción lateral).

- **Propiedad (*Property*):** un punto de una curva de destilación, como `D86 95%` o `TBP 10%`, una propiedad de producto de la herramienta Curvas de destilación (*Distillation Curves*), como `Punto de inflamación (copa cerrada)` (*Flash Point (Closed Cup)*) o `Density @ 20 C` (Sección [Curvas de destilación y propiedades de productos del petróleo](266-otras-propiedades.md#sec:distillation-curves)), o el ID de cualquier propiedad de corriente de materia.

- **Objetivo y tolerancia:** el valor que se debe alcanzar y la mayor diferencia aceptable respecto de él. Si la tolerancia es cero, se toma el 0.1 % del objetivo.

- **Variable manipulada (*Manipulated variable*):** el valor de la especificación del condensador, el valor de la especificación del rehervidor o el flujo molar de una extracción lateral.

- **Mínimo y máximo:** límites de la variable manipulada, en sus propias unidades. Si los límites son iguales, la variable queda sin límites.

**Solución:** las especificaciones secundarias forman un bucle externo alrededor del solver de la columna, y cada evaluación es una resolución completa de la columna. El bucle parte de la columna resuelta con los valores actuales de las variables, construye un jacobiano por diferencias finitas (con un paso del 2 % de cada variable) y da pasos de Newton; después de cada paso, actualiza el jacobiano por el método de Broyden. Ninguna variable se mueve más de la mitad de su valor en un paso, y el paso se reduce a la mitad mientras los residuos no disminuyan. La propiedad de cada producto se evalúa en una copia del producto a la temperatura y la presión de la etapa, con los mismos cálculos que la herramienta Curvas de destilación. Los productos se escriben una sola vez, a partir de la solución final.

**Reglas:** cada variable sirve a una sola especificación, y el número de especificaciones activas no puede superar las variables libres de la columna (las especificaciones del condensador y del rehervidor más una por cada extracción lateral). Si un objetivo no se alcanza en 30 iteraciones, la columna conserva la solución más cercana que encontró y una advertencia indica las especificaciones que no se cumplieron. Las iteraciones se enumeran en el registro de especificaciones secundarias de la columna. Si todos los productos y las extracciones laterales se especifican por flujo, el balance de materia global no deja ningún caudal libre para moverse: en ese caso, uno de los extremos de la columna necesita una relación de reflujo o una carga térmica como especificación.

**Automatización:** la API fluida agrega una especificación con `WithSecondarySpec` en el constructor de la columna de destilación (objetivo y tolerancia en unidades SI).

**Ejemplo:** en una torre de destilación atmosférica de crudo con extracciones laterales de queroseno y diésel, las especificaciones D86 95 % del queroseno = 259 °C y D86 95 % del diésel = 377 °C, que mueven los dos caudales de extracción lateral, convergen en 3 iteraciones y 7 resoluciones de la columna.

##### Dimensiones físicas

La columna estima sus dimensiones físicas a partir de la solución convergida:

- **Diámetro (*Diameter*):** se estima a partir del tráfico máximo de vapor y de líquido mediante correlaciones de inundación.

- **Alto (*Height*):** se calcula como $H=N_{s}\cdot\Delta h+h_{\text{top}}+h_{\text{bottom}}$ , donde $\Delta h$ es el espaciado entre platos (predeterminado 0.5 m), $h_{\text{top}}$ es el espacio libre superior (predeterminado 0.1 m) y $h_{\text{bottom}}$ es la altura del sumidero inferior (predeterminado 0.5 m).

##### Modo dinámico

La columna de destilación (*Distillation Column*) admite la simulación dinámica (dependiente del tiempo). En modo dinámico, el solver sigue a lo largo del tiempo la retención de líquido y de vapor en cada etapa mediante corrientes de acumulación por etapa. Tres parámetros controlan el cambio máximo admisible por paso de tiempo:

| **Parámetro** | **Descripción** | **Predeterminado** |
|:---|:---|:--:|
| Max. P change (%) | Cambio máximo de presión por paso | 10% |
| Max. L change (%) | Cambio máximo del flujo de líquido por paso | 10% |
| Max. V change (%) | Cambio máximo del flujo de vapor por paso | 10% |

Parámetros del modo dinámico

La columna se puede inicializar a partir de su solución en estado estacionario antes de iniciar una ejecución dinámica.

#### Columna de absorción rigurosa

##### Resumen

La columna de absorción (*Absorption Column*) modela operaciones de absorción gas-líquido y de extracción líquido-líquido mediante un enfoque riguroso etapa por etapa. Comparte el mismo marco matemático y la misma clase base que la columna de destilación (*Distillation Column*), pero de forma predeterminada opera sin condensador ni rehervidor. El producto de cabeza sale como vapor (en modo de absorción) y el producto de fondo sale como líquido, y la columna no genera internamente reflujo ni vapor de rehervidor. La separación se debe enteramente al contacto entre el gas de alimentación y el disolvente.

##### Modos de operación

La columna de absorción (*Absorption Column*) admite dos modos de operación:

| **Modo** | **Descripción** |
|:---|:---|
| Absorbedor (*Absorber*) | Absorción gas-líquido. Una alimentación gaseosa entra cerca del fondo y un disolvente pobre entra cerca de la parte superior. Los componentes solubles pasan de la fase gaseosa a la fase líquida mientras las dos corrientes fluyen en contracorriente a través de las etapas. El producto de cabeza es el gas depurado (vapor) y el producto de fondo es el disolvente rico (líquido). |
| Extractor | Extracción líquido-líquido. Dos alimentaciones líquidas inmiscibles entran en contacto en contracorriente. Los componentes pasan de una fase líquida a la otra según sus coeficientes de reparto. El solver usa cálculos de equilibrio líquido-líquido (ELL) y necesita composiciones de prueba de ambas fases líquidas para la inicialización. |

Modos de operación de la columna de absorción

##### Diferencias con la columna de destilación

| **Característica** | **Columna de destilación** | **Columna de absorción** |
|:---|:---|:---|
| Condensador | Sí (total, parcial o reflujo total) | No |
| Rehervidor | Sí | No |
| Solver predeterminado | Wang-Henke (Bubble Point) | Burningham-Otto (Sum-Rates) |
| Producto de cabeza | Destilado (líquido o vapor) | Vapor de cabeza (o líquido |
|  |  | en modo extractor) |
| Extracción ELL | No compatible | Compatible |
| Extracciones laterales | Compatible | Compatible |
| Modo dinámico | Compatible | Compatible |

Comparación: columna de destilación vs. columna de absorción

Dos configuraciones variantes cubren el espacio entre los dos tipos de columna:

- **Absorbedor con rehervidor (*Reboiled Absorber*):** columna de absorción con un rehervidor en la etapa inferior, que se usa en operaciones de agotamiento (stripping) cuando se necesita generar vapor adicional para despojar los componentes disueltos del disolvente rico.

- **Absorbedor con reflujo (*Refluxed Absorber*):** columna de absorción con un condensador en la etapa superior, que se usa cuando se necesita una condensación parcial del vapor de cabeza para mejorar la separación.

##### Métodos de resolución

La columna de absorción (*Absorption Column*) usa los siguientes métodos de resolución:

- **Burningham-Otto (Sum-Rates)**: el método predeterminado. Actualiza los flujos de líquido a partir de la suma de los balances de materia de los componentes, lo que es muy adecuado para absorbedores y columnas de agotamiento en los que el perfil de temperatura es casi plano y el balance de energía tiene poca influencia en la solución. Si surgen dificultades de convergencia, el solver vuelve a intentarlo automáticamente con relajación de las actualizaciones de temperatura y composición.

- **Naphtali-Sandholm (Simultaneous Correction)**: disponible como alternativa para sistemas con un acoplamiento más fuerte.

En el modo Extractor, el solver necesita varios conjuntos de composiciones de prueba para las dos fases líquidas. Recorre cada conjunto de estimaciones de prueba hasta que uno conduce a la convergencia; si todos los intentos fallan, el cálculo genera un error.

##### Conexiones

| **Puerto** | **Sentido** | **Tipo** | **Descripción** |
|:---|:---|:---|:---|
| Alimentación(es) | Entrada | Materia | Alimentaciones de gas y de disolvente en cualquier etapa |
| Producto de cabeza | Salida | Materia | Gas depurado (vapor) o extracto (líquido) |
| Producto de fondo | Salida | Materia | Disolvente rico (líquido) o refinado |
| Extracción(es) lateral(es) de líquido | Salida | Materia | Líquido de etapas intermedias |
| Extracción(es) lateral(es) de vapor | Salida | Materia | Vapor de etapas intermedias |

Conexiones de la columna de absorción

##### Parámetros de convergencia

La columna de absorción (*Absorption Column*) usa los mismos parámetros de convergencia que la columna de destilación (*Distillation Column*):

| **Parámetro** | **Descripción** | **Predeterminado** |
|:---|:---|:--:|
| Número máximo de iteraciones (*Maximum Iterations*) | Límite superior de iteraciones del solver | 100 |
| Tolerancia de convergencia (*Convergence Tolerance*) | Umbral de la norma del error para la convergencia | $1 \times 10^{-5}$ |
| Broyden Acceleration | Acelerar la sustitución sucesiva | Activada |
| Generate Report | Generar un informe detallado de convergencia | Desactivado |

Parámetros de convergencia de la columna de absorción

##### Propiedades de las etapas

Cada etapa de la columna de absorción (*Absorption Column*) tiene las mismas propiedades configurables que en la columna de destilación (*Distillation Column*): presión, eficiencia de Murphree, carga térmica y flujos de extracción lateral de líquido/vapor. También hay parámetros hidráulicos de los platos (área de los orificios, geometría de los bajantes, coeficiente de caída de presión del plato seco) disponibles para el diseño detallado.

##### Modo dinámico

La columna de absorción (*Absorption Column*) admite la simulación dinámica con el mismo seguimiento de la acumulación por etapa y las mismas restricciones de cambio máximo (presión, flujo de líquido, flujo de vapor) que la columna de destilación (*Distillation Column*). Una corriente de acumulación de fondo sigue la retención de líquido en el sumidero de la columna. La columna se puede inicializar a partir de su solución en estado estacionario antes de iniciar una ejecución transitoria.

##### Notas de uso

Para la absorción de gases, conecte la alimentación de gas a una etapa cerca del fondo y el disolvente pobre a una etapa cerca de la parte superior, para que las dos fases fluyan en contracorriente.

- Para la extracción líquido-líquido, proporcione composiciones de prueba para ambas fases líquidas en las estimaciones iniciales, para ayudar a que el solver de ELL converja.

- Si el solver Burningham-Otto no converge, pruebe el método Naphtali-Sandholm o ajuste las presiones de las etapas y el perfil inicial de temperatura.

- Para aplicaciones de agotamiento que requieren una fuente de calor en el fondo, use la variante **Absorbedor con rehervidor** (*Reboiled Absorber*). Para aplicaciones que requieren condensación parcial en la parte superior, use la variante **Absorbedor con reflujo** (*Refluxed Absorber*).

- El perfil de presión de las etapas se debe especificar de forma coherente: DWSIM no calcula automáticamente las caídas de presión hidráulicas entre etapas; el usuario debe establecer la presión de cada etapa o especificar una caída de presión global de la columna.

#### Intercambiador de calor

El intercambiador de calor (*Heat Exchanger*) modela un equipo de intercambio de calor en contracorriente con dos corrientes. Admite cambio de fase (ebullición, condensación) y flujo multifásico en cualquiera de los dos lados, y evalúa los cambios de entalpía con el paquete de propiedades seleccionado para tener en cuenta correctamente los efectos del calor latente.

###### *Parámetros de entrada* {#parámetros-de-entrada-6-.unnumbered}

El intercambiador de calor de DWSIM tiene siete modos de cálculo:

1.  Calculate hot fluid outlet temperature: debe proporcionar la temperatura de salida del fluido frío y el área de intercambio para calcular la temperatura del fluido caliente.

2.  Calculate cold fluid outlet temperature: en este modo, DWSIM necesita la temperatura de salida del fluido caliente y el área de intercambio para calcular la temperatura del fluido frío.

3.  Calcular ambas temperaturas (*Calculate both temperatures*): en este modo, DWSIM necesita el área de intercambio y el calor intercambiado para calcular ambas temperaturas.

4.  Calcular área (*Calculate area*): en este modo debe proporcionar el HTC y ambas temperaturas para calcular el área de intercambio.

5.  Rate a Shell and Tube exchanger: en este modo debe proporcionar la geometría del intercambiador, y DWSIM calculará las temperaturas de salida, la caída de presión en la carcasa y en los tubos, el HTC global, la LMTD y el área de intercambio.

6.  Punto de pinch (*Pinch-Point*) (diferencia mínima de temperatura entre las corrientes de salida)

7.  Specify Outlet Vapor Fraction (especificar la fracción de vapor a la salida de la corriente 1 o de la corriente 2)

###### *Modo de cálculo* {#modo-de-cálculo-.unnumbered}

Todos los modos de cálculo se basan en la ecuación fundamental de la tasa de transferencia de calor:



\[
Q=UA\Delta T_{ml},
\]


\
donde: $Q$ = calor transferido, $A$ = área de transferencia de calor (superficie externa) y $\Delta T_{ml}$ = diferencia de temperatura media logarítmica (LMTD). El balance de energía de cada corriente es:



\[
Q=\dot{m}\,\Delta H,
\]


\
donde $\dot{m}$ es el flujo másico y $\Delta H$ es la variación de entalpía específica entre la salida y la entrada.

Según el modo seleccionado, las incógnitas se resuelven de la siguiente manera:

1.  Calculate hot fluid outlet temperature: HTC (coeficiente de transferencia de calor), temperatura de salida del fluido caliente, carga térmica y LMTD.

2.  Calculate cold fluid outlet temperature: HTC, temperatura de salida del fluido frío, carga térmica y LMTD.

3.  Calcular ambas temperaturas: HTC, temperaturas de salida de los fluidos frío y caliente y LMTD.

4.  Calcular área: área de intercambio y LMTD.

5.  Rate Shell and Tube exchanger: información de la geometría del intercambiador.

###### ***Resultados*** {#resultados-1-.unnumbered}

Las magnitudes de salida que calcula el intercambiador de calor dependen del modo seleccionado:

1.  Calculate hot fluid outlet temperature: HTC global, temperatura de salida del fluido caliente, carga térmica y LMTD.

2.  Calculate cold fluid outlet temperature: HTC global, temperatura de salida del fluido frío, carga térmica y LMTD.

3.  Calcular ambas temperaturas: HTC global, temperaturas de salida de los fluidos frío y caliente y LMTD.

4.  Calcular área: área de intercambio y LMTD.

5.  Rate Shell and Tube exchanger: área, LMTD, factor de corrección de la LMTD (F), HTC global, temperatura de salida del fluido caliente, temperatura de salida del fluido frío, caída de presión del fluido caliente (solo carcasa/tubos), caída de presión del fluido frío (solo carcasa/tubos).

##### Descripción de los métodos de cálculo

###### Carcasa y tubos

El método de cálculo para el diseño y la evaluación de intercambiadores de carcasa y tubos se basa en el método de Tinker ().

###### Ecuaciones fundamentales

La transferencia de calor $Q$ entre los fluidos caliente y frío en un intercambiador de calor de carcasa y tubos se puede escribir:



\[
Q=m_{t}C_{pt}(T_{t1}-T_{t2})
\]




\[
Q=m_{s}C_{ps}(T_{s1}-T_{s2})
\]




\[
Q=h_{i}A_{ti}(T_{t}-T_{ti})
\]




\[
Q=\frac{2k_{t}\pi nL}{\ln\frac{d_{e}}{d_{i}}}(T_{ti}-T_{te})
\]




\[
Q=h_{e}A_{te}(T_{te}-T_{s})
\]




\[
Q=UA_{te}\Delta T_{m}
\]


No se consideran las pérdidas de calor al entorno.

Símbolos:







$m_{t}$ flujo del lado de los tubos

$C_{pt}$ capacidad calorífica media del fluido del lado de los tubos

$T_{t1}$ temperatura del fluido a la entrada del lado de los tubos

$T_{t2}$ temperatura del fluido a la salida del lado de los tubos

$m_{s}$ flujo del lado de la carcasa

$C_{ps}$ capacidad calorífica media del fluido del lado de la carcasa

$T_{s1}$ temperatura del fluido a la entrada del lado de la carcasa

$T_{s2}$ temperatura del fluido a la salida del lado de la carcasa

$h_{i}$ coeficiente de película medio en la pared interna del tubo

$A_{ti}$ área de intercambio de calor de la superficie interna de los tubos

$T_{t}$ temperatura media del fluido en los tubos

$T_{ti}$ temperatura media de la superficie interna de los tubos

$k_{t}$ conductividad térmica del tubo

$L$ longitud total de los tubos

$n$ número total de tubos del intercambiador

$d_{i}$ diámetro interno del tubo

$d_{e}$ diámetro externo del tubo

$T_{te}$ temperatura media de la superficie externa de los tubos

$h_{e}$ coeficiente de película medio en la pared externa del tubo

$A_{te}$ área de intercambio de calor de la superficie externa de los tubos

$T_{s}$ temperatura media del fluido del lado de la carcasa

$U$ coeficiente global de intercambio de calor

$\triangle T_{m}$ diferencia de temperatura media



El flux másico $G_{t}$ del flujo del lado de los tubos se puede escribir:



\[
G_{t}=\rho_{t}V_{t}=\frac{m_{t}}{\frac{n}{N_{t}}S_{ti}}
\]


donde:







$\rho_{t}$ densidad del fluido del lado de los tubos

$V_{t}$ velocidad del flujo del lado de los tubos

$N_{t}$ número de pasos por los tubos

$S_{ti}$ área de la sección transversal interna del tubo:


\[
S_{ti}=\frac{\pi d_{i}^{2}}{4}
\]



El flux másico $G_{s}$ del flujo del lado de la carcasa se puede escribir:



\[
G_{s}=\frac{m_{b}}{S_{s}}
\]


donde:







$m_{b}$ fracción del flujo total que atraviesa el haz de tubos

$S_{s}$ área de la sección de flujo cruzado a través del haz de tubos:





\[
S_{s}=C_{a}lD_{f}
\]


donde:







$l$ distancia entre dos deflectores adyacentes

$D_{f}$ diámetro del haz





\[
C_{a}=C_{b}\frac{s-d_{e}}{s}
\]


donde $s$ es el paso entre tubos y







$C_{b}=0.97$ para ▷ y □

$C_{b}=1.37$ para ◇



Para determinar el coeficiente de película del flujo del lado de la carcasa, se tiene:



\[
G_{sh}=\frac{m_{s}}{S_{sh}}
\]




\[
S_{sh}=\frac{S_{s}M}{F_{h}}
\]




\[
F_{h}=\frac{1}{1+N_{h}\sqrt{\frac{D_{i}}{s}}}
\]








$S_{sh}$ área efectiva de la sección transversal para el intercambio de calor

$F_{h}$ fracción del flujo total que atraviesa $S_{s}$



$M$ y $N_{h}$ son factores de corrección que se obtienen de las tablas de las Figuras [1](#fig:Shell-side-heat-transfer), [2](#fig:Shell-side-pressure-drop), [3](#fig:Shell-side-heat-transfer-1), [4](#fig:Shell-side-pressure-drop-1), [5](#fig:Shell-side-heat-transfer-2) y [6](#fig:Shell-side-pressure-drop-2).



<a id="fig:Shell-side-heat-transfer"></a>
![<span id="fig:Shell-side-heat-transfer" data-label="fig:Shell-side-heat-transfer"></span>Característica de transferencia de calor del lado de la carcasa para la disposición triangular.](images/screens90/tinker1.png)

*Figura 1: <span id="fig:Shell-side-heat-transfer" data-label="fig:Shell-side-heat-transfer"></span>Característica de transferencia de calor del lado de la carcasa para la disposición triangular.*





<a id="fig:Shell-side-pressure-drop"></a>
![<span id="fig:Shell-side-pressure-drop" data-label="fig:Shell-side-pressure-drop"></span>Característica de caída de presión del lado de la carcasa para la disposición triangular.](images/screens90/tinker2.png)

*Figura 2: <span id="fig:Shell-side-pressure-drop" data-label="fig:Shell-side-pressure-drop"></span>Característica de caída de presión del lado de la carcasa para la disposición triangular.*





<a id="fig:Shell-side-heat-transfer-1"></a>
![<span id="fig:Shell-side-heat-transfer-1" data-label="fig:Shell-side-heat-transfer-1"></span>Característica de transferencia de calor del lado de la carcasa para la disposición cuadrada.](images/screens90/tinker3.png)

*Figura 3: <span id="fig:Shell-side-heat-transfer-1" data-label="fig:Shell-side-heat-transfer-1"></span>Característica de transferencia de calor del lado de la carcasa para la disposición cuadrada.*





<a id="fig:Shell-side-pressure-drop-1"></a>
![<span id="fig:Shell-side-pressure-drop-1" data-label="fig:Shell-side-pressure-drop-1"></span>Característica de caída de presión del lado de la carcasa para la disposición cuadrada.](images/screens90/tinker4.png)

*Figura 4: <span id="fig:Shell-side-pressure-drop-1" data-label="fig:Shell-side-pressure-drop-1"></span>Característica de caída de presión del lado de la carcasa para la disposición cuadrada.*





<a id="fig:Shell-side-heat-transfer-2"></a>
![<span id="fig:Shell-side-heat-transfer-2" data-label="fig:Shell-side-heat-transfer-2"></span>Característica de transferencia de calor del lado de la carcasa para la disposición cuadrada rotada.](images/screens90/tinker5.png)

*Figura 5: <span id="fig:Shell-side-heat-transfer-2" data-label="fig:Shell-side-heat-transfer-2"></span>Característica de transferencia de calor del lado de la carcasa para la disposición cuadrada rotada.*





<a id="fig:Shell-side-pressure-drop-2"></a>
![<span id="fig:Shell-side-pressure-drop-2" data-label="fig:Shell-side-pressure-drop-2"></span>Característica de caída de presión del lado de la carcasa para la disposición cuadrada rotada.](images/screens90/tinker6.png)

*Figura 6: <span id="fig:Shell-side-pressure-drop-2" data-label="fig:Shell-side-pressure-drop-2"></span>Característica de caída de presión del lado de la carcasa para la disposición cuadrada rotada.*



###### Coeficiente global de transferencia de calor

El HTC global $U$ viene dado por la expresión



\[
U=\frac{1}{\frac{d_{e}}{h_{i}d_{i}}+\frac{R_{di}d_{e}}{d_{i}}+\frac{d_{e}}{2k_{t}}\ln\frac{d_{e}}{d_{i}}+R_{de}+\frac{1}{h_{e}}}
\]


donde







$R_{di}$ resistencia debida a los depósitos en la superficie interna del tubo

$R_{de}$ resistencia debida a los depósitos en la superficie externa del tubo



###### Diferencia de temperatura media

La ecuación básica de transferencia de calor que se usa en el diseño de intercambiadores de calor es



\[
U=\intop U\Delta TdA
\]


Las temperaturas de los fluidos no son constantes: cambian en cada punto a medida que el calor se transfiere del fluido caliente al fluido frío, de modo que las diferencias de temperatura entre los fluidos varían a lo largo del intercambiador.

Las variaciones de temperatura llevan asociadas variaciones de las propiedades térmicas de los fluidos y de los materiales, lo que implica variaciones de las resistencias térmicas y, por tanto, del coeficiente global $U$ .

Sin embargo, cuando se diseña un intercambiador, normalmente se calcula un valor medio de $U$ : las propiedades de cada fluido se evalúan en la media aritmética de las temperaturas extremas, y el valor resultante se supone constante. Así, se puede escribir:



\[
Q=UA\Delta T_{m}
\]


donde



\[
\Delta T_{m}=\frac{1}{A}\intop_{0}^{A}\Delta TdA
\]


Si se conoce cómo cambia $\Delta T$ dentro del intercambiador, la expresión anterior se puede integrar, lo que da algo como



\[
\Delta T_{m}=F\times LMTD
\]


donde $LMTD$ es la diferencia de temperatura media logarítmica para las condiciones del intercambiador, calculada como si el intercambiador fuera en contracorriente, con un solo paso por la carcasa y un solo paso por los tubos.

$F$ es un factor de corrección que se obtiene de fórmulas y gráficos como los de la Figura [7](#fig:Shell-side-heat-transfer-3), donde P y R vienen dados por



\[
P=\frac{T_{t2}-T_{t1}}{T_{s1}-T_{t1}}
\]




\[
R=\frac{T_{s1}-T_{s2}}{T_{t2}-T_{t1}}
\]




<a id="fig:Shell-side-heat-transfer-3"></a>
![<span id="fig:Shell-side-heat-transfer-3" data-label="fig:Shell-side-heat-transfer-3"></span>Factor de corrección de la LMTD.](images/screens90/tinker7.png)

*Figura 7: <span id="fig:Shell-side-heat-transfer-3" data-label="fig:Shell-side-heat-transfer-3"></span>Factor de corrección de la LMTD.*



###### Coeficiente de película

El coeficiente de película $h_{e}$ se obtiene de los gráficos de las Figuras [1](#fig:Shell-side-heat-transfer), [3](#fig:Shell-side-heat-transfer-1) y [5](#fig:Shell-side-heat-transfer-2) en función del número de Reynolds $Re_{h}$ y de $\nicefrac{s}{d_{e}}$ :



\[
Re_{h}=\frac{G_{sh}d_{e}}{\mu_{s}}
\]


###### Caída de presión del lado de los tubos



\[
P_{1}-P_{2}=f_{D}\frac{L}{d_{i}}\frac{\rho_{t}V_{t}^{2}}{2}
\]




\[
\frac{1}{\sqrt{f_{d}}}=-2\log\left(\frac{\varepsilon/d_{i}}{3.7}+\frac{2.51}{Re\sqrt{f_{D}}}\right)
\]


Valor inicial de $f_{D}$ :



\[
f_{D0}=0.25\left[\log\left(\frac{\varepsilon/d_{i}}{3.7}+\frac{5.74}{\sqrt{Re}}\right)\right]^{-2}
\]


Corrección por viscosidad:



\[
f_{Dc}=f_{D}\left(\frac{\mu_{ti}}{\mu_{t}}\right)^{0.14}
\]


###### Caída de presión del lado de la carcasa



\[
\Delta P_{s}=4f_{s}\frac{G_{sf}^{2}}{2\rho_{c}}C_{x}\left(1-\frac{H}{D_{i}}\right)\frac{D_{i}}{s}N'_{B}\left(1+\frac{Ys}{D_{i}}\right)\left(\frac{\mu_{te}}{\mu_{s}}\right)^{0.14}
\]








$C_{x}=1.154$ para la disposición ▷

$C_{x}=1.0$ para la disposición □

$C_{x}=1.414$ para la disposición ◇



$\left(1+\frac{Ys}{D_{i}}\right)$ se obtiene de los gráficos de las Figuras [1](#fig:Shell-side-heat-transfer), [3](#fig:Shell-side-heat-transfer-1) y [5](#fig:Shell-side-heat-transfer-2). $N'_{B}$ es el número de espacios entre deflectores y viene dado por $N'_{B}=N_{B}+1$ , donde $N_{B}$ es el número de deflectores.

#### Aeroenfriador




![Modelo de aeroenfriador (<em>Air Cooler</em>)](images/screens80/aircooler.png)

*Modelo de aeroenfriador (<em>Air Cooler</em>)*



El aeroenfriador (*Air Cooler*) modela un intercambiador de calor de tubos aleteados con ventilador, en el que el fluido de proceso circula por haces de tubos y el aire ambiente es el medio de enfriamiento en el lado de la carcasa (externo). El cálculo se basa en una variante simplificada del modelo de transferencia de calor de carcasa y tubos.

###### *Parámetros de entrada* {#parámetros-de-entrada-7-.unnumbered}

El modelo de aeroenfriador de DWSIM tiene tres modos de cálculo:

- Especificar temperatura de salida (*Specify Outlet Temperature*): debe proporcionar la temperatura de salida del fluido, y DWSIM calculará el UA global (*Overall UA*) y el calor intercambiado (*Heat Exchanged*).

- Especificar la geometría de los tubos (*Specify Tube Geometry*): en este modo debe proporcionar la geometría de los tubos, y DWSIM calculará las temperaturas de salida, la caída de presión en los tubos, el HTC global (U), la LMTD y el área de intercambio. Este modo de cálculo usa una versión simplificada del método de Tinker para el cálculo de intercambiadores de carcasa y tubos, con una modificación para el coeficiente de transferencia de calor externo (convección).

- Especificar el UA global (*Specify Overall UA*): en este modo debe proporcionar el UA global, y DWSIM calculará el calor intercambiado y la temperatura de salida (*Outlet Temperature*).

Solo puede proporcionar la caída de presión del fluido caliente en el intercambiador en los modos 1 y 3.

###### *Modo de cálculo* {#modo-de-cálculo-1-.unnumbered}

El aeroenfriador se calcula con la ecuación fundamental de la tasa de transferencia de calor:



\[
Q=UA\Delta T_{ml},
\]


\
donde: $Q$ = calor transferido, $A$ = área de transferencia de calor (superficie externa) y $\Delta T_{ml}$ = diferencia de temperatura media logarítmica (LMTD). El balance de energía de cada corriente es:



\[
Q=\dot{m}\,\Delta H,
\]


\
donde $\dot{m}$ es el flujo másico y $\Delta H$ es la variación de entalpía específica entre la salida y la entrada.

#### Separador de componentes

El separador de componentes (*Component Separator*) es una operación unitaria idealizada de balance de materia que reparte los componentes de la alimentación entre dos corrientes de producto según fracciones de separación o flujos absolutos que especifica el usuario. Para la separación en sí no se resuelve ningún equilibrio termodinámico; después de aplicar la separación de componentes, el balance de energía y los estados de fases de las corrientes de salida se calculan mediante cálculos flash.

###### *Parámetros de entrada* {#parámetros-de-entrada-8-.unnumbered}

- Corriente especificada (*Specified stream*): fija la corriente a la que se aplicarán las especificaciones de separación. ”0” corresponde a la corriente de salida 1 (cabeza) y ”1” corresponde a la corriente de salida 2 (fondo).

###### ***Resultados*** {#resultados-2-.unnumbered}

- Desbalance de energía (*Energy imbalance*): diferencia entre la entalpía de las corrientes de salida y la de las corrientes de entrada. En algunos casos se puede interpretar como la energía necesaria para realizar la separación.

#### Placa de orificio

Este modelo implementa la norma ISO 5167 para medidores de flujo de placa de orificio delgada. Calcula la presión diferencial a través del orificio, así como la pérdida de presión permanente. Cuando se usa junto con la operación lógica Ajuste (*Adjust*), permite calcular de forma inversa los flujos de las corrientes a partir de una presión diferencial medida.

###### *Parámetros de entrada* {#parámetros-de-entrada-9-.unnumbered}

- Tomas de presión (*Pressure tappings*): seleccione la opción que corresponde a la disposición de las tomas para la lectura de presión.

- Diámetro del orificio (*Orifice diameter*): diámetro interno de la placa.

- Beta (d/D): relación entre los diámetros interno y externo de la placa.

- Factor de corrección (*Correction factor*): multiplicador del flujo másico que se usa en el cálculo de la caída de presión a través del orificio. El valor predeterminado es 1.

###### ***Resultados*** {#resultados-3-.unnumbered}

- Caída de presión en el orificio (*Orifice pressure drop*): caída de presión a través del orificio. Es el valor que se lee a través de las tomas.

- Caída de presión global (*Overall pressure drop*): pérdida de presión permanente después de la recuperación de presión aguas abajo. Este valor siempre es menor o igual que la presión diferencial del orificio.

- Delta T: caída de temperatura a través del orificio, considerando que el proceso es una expansión adiabática.

#### Operación unitaria personalizada

La operación unitaria personalizada (*Custom Unit Operation*) permite al usuario definir la lógica de cálculo mediante un script que se ejecuta dentro del método Calculate() que llama el solver del diagrama de flujo. Hay hasta seis corrientes de materia disponibles: tres entradas y tres salidas.

Los lenguajes admitidos son IronPython, IronRuby, VBScript y JScript. Dentro del script se pueden usar algunas variables de referencia predefinidas, definidas como atajos a los objetos más comunes:







**ims1** Corriente de materia de entrada en la posición 1 (instancia de la clase MaterialStream)

**ims2** Corriente de materia de entrada en la posición 2 (instancia de la clase MaterialStream)

**ims3** Corriente de materia de entrada en la posición 3 (instancia de la clase MaterialStream)

**oms1** Corriente de materia de salida en la posición 1 (instancia de la clase MaterialStream)

**oms2** Corriente de materia de salida en la posición 2 (instancia de la clase MaterialStream)

**oms3** Corriente de materia de salida en la posición 3 (instancia de la clase MaterialStream)

**Me** Variable de referencia a la instancia del objeto Custom UO (clase CustomUO UnitOperation)

**Flowsheet** Variable de referencia al objeto del diagrama de flujo activo (clase FormChild)

**Solver** Instancia de la clase del solver del diagrama de flujo, que se usa para enviar comandos al calculador (clase COMSolver)

**Spreadsheet** Variable de referencia al objeto de la hoja de cálculo.



#### Separador de sólidos

El separador de sólidos (*Solids Separator*) divide una corriente de alimentación multifásica en un producto líquido y un producto sólido, según las eficiencias de separación que especifica el usuario para cada fase.

###### *Parámetros de entrada* {#parámetros-de-entrada-10-.unnumbered}

- Eficiencia de separación de sólidos (*Solids Separation Efficiency*): define la cantidad de sólidos en la corriente líquida. Una eficiencia del 100% significa que la corriente líquida no contiene sólidos.

- Eficiencia de separación de líquidos (*Liquids Separation Efficiency*): define la cantidad de líquido en la corriente de sólidos. Una eficiencia del 100% significa que la corriente de sólidos no contiene líquido.

###### *Método de cálculo* {#método-de-cálculo-6-.unnumbered}

El separador de sólidos realiza un balance de materia por componente y distribuye las fases sólida y líquida de la corriente de entrada en dos corrientes de producto distintas, según las eficiencias especificadas.

#### Filtro continuo de torta

En un filtro continuo, la alimentación, el filtrado y la torta se mueven a velocidades constantes y estables. Es evidente que el proceso consta de varias etapas en serie - formación de la torta, lavado, secado y descarga - y que cada etapa implica un cambio progresivo y continuo de las condiciones. Sin embargo, la caída de presión a través del filtro durante la formación de la torta se mantiene constante.

###### *Método de cálculo* {#método-de-cálculo-7-.unnumbered}

Para un filtro continuo de torta, la ecuación que relaciona las características del filtro con la tasa de producción de sólidos es



\[
\frac{\dot{m_{c}}}{A_{T}}=\frac{\left[2c\alpha\triangle Pfn/\mu+\left(nR_{m}\right)^{2}\right]^{0,5}-nR_{m}}{\alpha},
\]








donde:

$\dot{m_{c}}$ tasa de producción de sólidos, $kg/s$

$A_{T}$ área total del filtro, $m^{2}$

$\Delta P$ caída de presión total, $Pa$

$f$ fracción del área del filtro disponible para la formación de la torta

$c$ concentración de sólidos en la corriente de sólidos

$\alpha$ resistencia específica de la torta, $m/kg$

$R_{m}$ resistencia del medio filtrante, $m^{-1}$

$n$ velocidad del tambor, $s^{-1}$



###### *Parámetros de entrada y de salida* {#parámetros-de-entrada-y-de-salida-.unnumbered}

- Resistencia del medio filtrante (*Filter Medium Resistance*): resistencia al flujo del medio filtrante;

- Resistencia específica de la torta (*Specific Cake Resistance*): resistencia específica al flujo de la torta;

- Tiempo de ciclo (*Cycle Time*): tiempo de ciclo del filtro.

- Humedad relativa de la torta (*Cake Relative Humidity*): humedad de la torta del filtro en % en base húmeda;

- Modo de cálculo del filtro (*Filter Calculation Mode*): Diseño o Simulación. Si se selecciona ***Diseño*** (*Design*), DWSIM calculará el área del filtro a partir de la caída de presión total. Si se selecciona ***Simulación*** (*Simulation*), hará lo contrario;

- Área total de filtración (*Total Filter Area*): área del filtro medida perpendicularmente a la dirección del flujo;

- Caída de presión (*Pressure Drop*): caída de presión total a través del filtro (torta + medio).

#### Operación unitaria de Excel

La operación unitaria de Excel (hoja de cálculo) permite implementar modelos de cálculo definidos por el usuario en un libro externo de Microsoft Excel.

Cada instancia de esta operación unitaria está asociada a un archivo de Excel independiente que sigue una plantilla predefinida. En cada iteración del solver, DWSIM escribe en el libro los datos de las corrientes de entrada y los parámetros definidos por el usuario, ejecuta el cálculo de la hoja y lee los resultados para rellenar las corrientes de salida. Los parámetros definidos por el usuario se pueden transferir en ambos sentidos. Se pueden conectar hasta cuatro corrientes de materia tanto en el lado de entrada como en el de salida. Una corriente de energía recibe la energía calculada a partir del balance global de entalpía.

###### Parámetros de cálculo

Los parámetros de cálculo se definen dentro del archivo de definición de Excel como parámetros de entrada.

**Editor:** muestra el archivo de Excel asociado a esta operación unitaria. Haga clic en el nombre del archivo para abrir el editor de la unidad. Una vez evaluado el modelo de la hoja de cálculo, DWSIM calcula el balance global de entalpía entre todas las corrientes de entrada y de salida para determinar el calor neto agregado o retirado. Los parámetros de salida adicionales definidos en el libro también se leen de vuelta en DWSIM.

**Botón Buscar (*Search*):** para buscar el archivo de Excel que se asociará con la operación unitaria

**Botón Crear nuevo (*Create New*):** crea un nuevo archivo de definición a partir de la plantilla integrada. El archivo se puede abrir y editar directamente en Excel; los cambios se guardan desde Excel.

**Archivo de definición de Excel:** el archivo de definición de Excel tiene una estructura fija que no se debe modificar. Si se modifica la disposición, DWSIM no podrá leer ni escribir los datos correctamente.

###### Pestaña de entrada (Input)

DWSIM escribe las propiedades de todas las corrientes de entrada conectadas en el área azul. A partir de la línea 12 hacia abajo se enumeran todos los componentes y sus flujos molares. El área roja contiene los parámetros necesarios para el cálculo. Estos parámetros se muestran en DWSIM como “Parámetros de cálculo” (*Calculation Parameters*) dentro de la pestaña de propiedades de ExcelUO. Puede enumerar aquí tantas propiedades como desee. DWSIM empieza a leer la lista debajo del encabezado, hacia abajo, hasta que encuentra una celda vacía. Cada parámetro tiene un nombre, un valor, una unidad y una anotación.

###### Pestaña de salida (Output)

La pestaña de salida tiene la misma estructura que la pestaña de entrada. Los procedimientos de cálculo definidos por el usuario deben escribir en sus campos los flujos molares de cada componente de cada corriente de salida. También debe calcular la temperatura y la presión de todas las corrientes que salen de la unidad. DWSIM calcula automáticamente la entalpía de cada corriente después de terminar los cálculos de Excel.

###### Resultados

DWSIM calcula el balance de entalpía de la unidad a partir de la entalpía de las corrientes de salida menos la entalpía de las corrientes de entrada. El resultado de este cálculo se escribe en la corriente de energía. Después de terminar los cálculos en Excel, DWSIM verifica el balance de masa de esa unidad. Si el balance de masa no es correcto, DWSIM emitirá un mensaje de error.

#### Operación unitaria de diagrama de flujo

La Operación unitaria de diagrama de flujo (*Flowsheet Unit Operation*) permite ejecutar un archivo de simulación XML como un bloque dentro de otro diagrama de flujo. Esto puede ser útil si usted tiene una simulación grande y desea dividirla en varios bloques más pequeños que se pueden ejecutar como simulaciones independientes, porque así resulta más fácil mantener, modificar y corregir errores en los bloques más pequeños.

La transferencia de masa entre diagramas de flujo se realiza compuesto por compuesto, es decir, cualquier compuesto que no coincida en ambas simulaciones tendrá sus datos de flujo borrados en el diagrama de flujo interno y será ignorado en el externo. La masa se transfiere hacia y desde el diagrama de flujo interno al hacer corresponder las corrientes de entrada y de salida

de materia conectadas a la OU de diagrama de flujo con las corrientes del diagrama de flujo interno. Además de la información de flujo másico/molar, la temperatura, la presión y la entalpía también se escriben y se leen hacia y desde el diagrama de flujo interno.

DWSIM usa los modelos de paquete de propiedades definidos en el diagrama de flujo interno para realizar los balances de masa y energía. Solo configuraciones como los cálculos paralelos en CPU y en GPU afectan la manera en que DWSIM realiza sus cálculos dentro del bloque, porque usará los parámetros definidos cuando el diagrama de flujo interno se guardó por última vez.

Usted puede seleccionar parámetros/propiedades de objetos del diagrama de flujo interno para exponerlos al diagrama de flujo externo, lo que permite usar estos parámetros en casos de optimización y de análisis de sensibilidad, en bloques de script y también para mostrarlos en el diagrama de flujo externo.

###### Conexiones

Hay diez puertos de entrada y diez puertos de salida de corriente de materia disponibles para conectar con corrientes de materia del diagrama de flujo interno.

Después de conectar las corrientes a los puertos, debe abrir el Panel de control (*Control Panel*) para asociar las corrientes conectadas con corrientes del diagrama de flujo interno.

###### Parámetros de cálculo

**Archivo de simulación** (*Simulation file*): selecciona el archivo de simulación XML que se usará como diagrama de flujo interno.

**Panel de control:** abre el Panel de control para inicializar el diagrama de flujo, definir la asociación de corrientes, exponer parámetros de entrada y de salida del diagrama de flujo interno y definir el modo de transferencia de masa.

**Inicializar al cargar** (*Initialize on load*): si es verdadero, inicializa el diagrama de flujo interno durante la apertura del diagrama de flujo principal.

**Actualizar los datos de proceso al guardar** (*Update process data on saving*): al guardar el archivo de simulación principal, DWSIM actualizará los datos de proceso del diagrama de flujo interno en el archivo XML seleccionado. Solo se actualizarán los datos de proceso de los objetos calculados por el solver. Las demás configuraciones permanecerán sin cambios.

**Redirigir los mensajes del calculador** (*Redirect calculator messages*): muestra los detalles de cálculo del diagrama de flujo interno en la ventana de registro del diagrama de flujo principal.

**Ver diagrama de flujo** (*View flowsheet*): muestra el PFD del diagrama de flujo interno.

###### Parámetros de entrada vinculados

Esta sección mostrará los parámetros que usted seleccionó en el panel de control para usarlos como parámetros de entrada en el diagrama de flujo externo. Se pueden cambiar en cualquier momento y desencadenarán el cálculo del bloque de diagrama de flujo.

###### Parámetros de salida vinculados

Esta sección mostrará los parámetros que usted seleccionó en el panel de control para usarlos como parámetros de salida en el diagrama de flujo externo. Son de solo lectura y se actualizarán solo después de que el bloque de diagrama de flujo se calcule con éxito.

###### Resultados

**Error del balance de masa** (*Mass balance error*): muestra el error del balance de masa en %. Puede ser útil para detectar corrientes huérfanas en el diagrama de flujo interno, es decir, corrientes que funcionan como corrientes de entrada o de salida en el diagrama de flujo interno pero que no están conectadas a ninguna corriente del diagrama de flujo principal, porque esto puede provocar grandes errores en el balance de masa.

**Panel de control:** use el Panel de control para inicializar el diagrama de flujo. Solo después de la inicialización podrá realizar la conexión y exponer parámetros del diagrama de flujo interno. También puede usar el botón "Inicializar/Recargar" (*Initialize/Reload*) para recargar el archivo de simulación después de haber cambiado la simulación al abrirla en otra ventana de DWSIM.

###### Visualización del diagrama de flujo interno

Al hacer clic en el botón "Ver diagrama de flujo" (*View Flowsheet*) de la cuadrícula de propiedades, usted podrá ver el diagrama de flujo interno y verificar las propiedades de los objetos y la disposición general. Aquí no puede cambiar nada, así que cualquier intento de hacerlo resultará en un error.

#### Celda de combustible PEM




![Modelo de celda de combustible PEM](images/screens80/pemfc.png)

*Modelo de celda de combustible PEM*



**Las celdas de combustible de membrana de intercambio de protones (PEMFC)**, también conocidas como celdas de combustible de membrana de electrolito polimérico (PEM), son un tipo de celda de combustible que se desarrolla principalmente para aplicaciones de transporte, así como para aplicaciones estacionarias y portátiles. Entre sus características distintivas están los rangos de temperatura/presión más bajos (50 a 100 °C) y una membrana especial de electrolito polimérico conductora de protones. Las PEMFC generan electricidad y operan según el principio opuesto al de la electrólisis PEM, que consume electricidad.

El modelo de celda de combustible PEM de DWSIM es una interfaz para el **modelo estático de Amphlett** de la **biblioteca de Python OPEM** (<https://www.ecsim.ir/opem/>).

El modelo estático de Amphlett se ha usado para predecir el desempeño de la celda de combustible de membrana de intercambio de protones. Los conceptos clave del modelo estático de Amphlett son el voltaje de Nernst, la pérdida por polarización de activación, la pérdida por polarización óhmica y la pérdida por polarización de concentración. El modelo estático de Amphlett tiene un enfoque mecanicista y empírico para describir el desempeño de la celda de combustible de membrana de intercambio de protones. El potencial estándar ideal de una celda de combustible H2/O2 es 1.229 V con agua líquida como producto. El potencial real de la celda disminuye respecto de su potencial de referencia debido a pérdidas irreversibles.

Para obtener más información sobre las entradas y salidas del modelo, visite [https://www.ecsim.ir/opem/doc/Static/Amphlett.html](this link).

#### Electrolizador de agua




![Modelo de electrolizador de agua](images/screens80/electrolyzer.png)

*Modelo de electrolizador de agua*



La electrólisis del agua, también conocida como disociación electroquímica del agua, es el proceso que usa electricidad para descomponer el agua en oxígeno e hidrógeno gaseosos mediante un proceso llamado electrólisis. El hidrógeno gaseoso liberado de esta manera se puede usar como combustible de hidrógeno, o se puede recombinar con el oxígeno para crear gas oxhídrico, que se usa en soldadura y otras aplicaciones.

La electrólisis del agua requiere una diferencia de potencial mínima de 1.23 voltios, aunque a ese voltaje se requiere calor externo del entorno.

###### Guía de configuración y cálculo {#guía-de-configuración-y-cálculo-.unnumbered}

- El modelo de Electrolizador de agua (*Water Electrolyzer*) requiere que se agreguen agua, hidrógeno y oxígeno a la simulación, con agua líquida presente en la corriente de entrada.

- Parámetros de entrada (*Input Parameters*): Total Voltage y Número de celdas (*Number of Cells*).

- Parámetros de salida (*Output Parameters*): Tensión de la celda (*Cell Voltage*), Corriente (*Current*), Transferencia de electrones (*Electron Transfer*) y Calor residual (*Waste Heat*).

- Después del cálculo, la potencia generada se dirige a la corriente de energía, mientras que el calor residual se agrega a la corriente de materia de salida, lo que aumenta su temperatura.

#### Turbina hidroeléctrica




![Modelo de turbina hidroeléctrica](images/screens80/hydroelectricturbine.png)

*Modelo de turbina hidroeléctrica*



Una Turbina hidroeléctrica (*Hydroelectric Turbine*) es una máquina rotativa que convierte la energía cinética y la energía potencial del agua en trabajo mecánico.

Las turbinas hidráulicas se desarrollaron en el siglo XIX y se usaron ampliamente para generar energía industrial antes de que existieran las redes eléctricas. Hoy se usan principalmente para generar energía eléctrica. Las turbinas hidráulicas se encuentran sobre todo en represas, donde generan energía eléctrica a partir de la energía potencial del agua.

###### Guía de configuración y cálculo {#guía-de-configuración-y-cálculo-1-.unnumbered}

- El modelo de Turbina hidroeléctrica convierte la altura y la velocidad de la corriente de entrada en energía utilizable para el proceso.

- Parámetros de entrada: Altura estática (*Static Head*), Velocidad de entrada (*Inlet Velocity*), Velocidad de salida (*Outlet Velocity*) y Eficiencia (*Efficiency*).

- Parámetros de salida: Altura de velocidad (*Velocity Head*), Altura total (*Total Head*), Potencia generada (*Generated Power*).

- La potencia generada se calcula a partir de



\[
P=\eta\,\rho\,g\,h\,q
\]


donde:







$P$ potencia generada (W)

$\eta$ eficiencia (0.00-1.00)

$\rho$ densidad del fluido (kg/m3)

$g$ aceleración de la gravedad (9.81 m/s2)

$h$ altura total (m)



- La altura total se calcula a partir de



\[
h=h_{s}+h_{v}
\]


donde







$h_{s}$ altura estática (m)

$h_{v}$ altura de velocidad (m), calculada a partir de





\[
h_{v}=\frac{v_{in}^{2}-v_{out}^{2}}{2g}
\]


#### Turbina eólica




![Modelo de turbina eólica](images/screens80/windturbine.png)

*Modelo de turbina eólica*



Una turbina eólica es un dispositivo que convierte la energía cinética del viento en energía eléctrica. Hay cientos de miles de turbinas grandes, en instalaciones conocidas como parques eólicos. Son una fuente cada vez más importante de energía renovable intermitente y se usan en muchos países para reducir los costos de la energía y la dependencia de los combustibles fósiles.

###### Guía de configuración y cálculo {#guía-de-configuración-y-cálculo-2-.unnumbered}

- El modelo de Turbina eólica (*Wind Turbine*) convierte la energía del aire (viento) en energía utilizable para el proceso.

- Parámetros de entrada: Velocidad del viento (*Wind Speed*), Temperatura atmosférica (*Atmospheric Temperature*) y Presión atmosférica (*Atmospheric Pressure*), Humedad relativa (*Relative Humidity*), Diámetro del rotor (*Rotor Diameter*), Eficiencia (*Efficiency*) y Número de unidades (*Number of Units*).

- Parámetros de salida: Potencia generada (*Generated Power*), Potencia teórica máxima (*Maximum Theoretical Power*) y Densidad del aire calculada (*Calculated Air Density*).

- Las condiciones atmosféricas se usan para calcular la densidad del aire.

- La conservación de la masa requiere que la cantidad de aire que entra en una turbina y la que sale de ella sean iguales. En consecuencia, la ley de Betz establece que la extracción máxima alcanzable de energía eólica por una turbina eólica es 16⁄27 (59.3%) de la tasa a la que la energía cinética del aire llega a la turbina (ref. [T̈he Physics of Wind Turbines Kira Grogg Carleton College, 2005, p. 8̈](http://apps.carleton.edu/campus/library/digitalcommons/assets/pacp_7.pdf)).

- Por lo tanto, la potencia teórica máxima de una máquina eólica es 16/27 veces la tasa a la que la energía cinética del aire llega al área efectiva del disco de la máquina. Si el área efectiva del disco es $A$ y la velocidad del viento es $v$ , la potencia teórica máxima $P_{max}$ es:



\[
{\displaystyle P_{max}=\frac{16}{27}\frac{1}{2}\rho v^{3}A=\frac{8}{27}\rho v^{3}A},
\]


donde $ρ$ es la densidad del aire. La potencia generada real está dada por



\[
{\displaystyle P=}n\,\eta\,P_{max}
\]


#### Panel solar




![Modelo de panel solar](images/screens80/solarpanel.png)

*Modelo de panel solar*



Un panel de celdas solares, panel eléctrico solar, módulo fotovoltaico (PV) o panel solar es un conjunto de celdas fotovoltaicas montadas en una estructura para su instalación. Los paneles solares usan la luz solar como fuente de energía para generar electricidad de corriente continua. Un conjunto de módulos PV se llama panel PV, y un sistema de paneles PV se llama arreglo. Los arreglos de un sistema fotovoltaico suministran electricidad solar a los equipos eléctricos.

###### Guía de configuración y cálculo {#guía-de-configuración-y-cálculo-3-.unnumbered}

- El Panel solar (*Solar Panel*) convierte la energía de la irradiación solar en energía utilizable para el proceso.

- Parámetros de entrada: Irradiación solar (*Solar Irradiation*) (kW/m2), Área del panel (*Panel Area*), Panel Efficiency y Número de paneles (*Number of Panels*).

- Parámetros de salida: Potencia generada (*Generated Power*).

- La Potencia generada se calcula a partir de



\[
{\displaystyle P=}\eta\,n\,S\,A\,
\]


donde







$P$ potencia generada (kW)

$\eta$ eficiencia del panel

$n$ número de paneles

$S$ irradiación solar (kW/m2)

$A$ área del panel (m2)



#### Horno

##### Resumen

El Horno (*Fired Heater*), también llamado horno de proceso u horno de fuego directo, es una operación unitaria muy usada en la refinación de petróleo y en los procesos petroquímicos. Transfiere el calor liberado por la combustión de un combustible, normalmente gas combustible de refinería o gas natural, a un fluido de proceso que circula por tubos dentro del horno.

Esta implementación de DWSIM modela un horno de dos zonas que consiste en una sección radiante, una sección de choque (shield) opcional y una sección de convección, coronadas por una chimenea. El modelo acepta dos corrientes de materia como entrada: el fluido de proceso que se va a calentar y la corriente de gas combustible. Produce dos corrientes de salida: el fluido de proceso calentado y los gases de combustión de escape.

##### Configuraciones de horno admitidas

El modelo admite tres geometrías de horno: cilíndrico vertical con quemadores en el piso (carcasa cilíndrica con un serpentín de tubos vertical y quemadores en el piso), caja horizontal (cabina rectangular con pasos de tubos horizontales) y caja vertical (cabina rectangular con pasos de tubos verticales a lo largo de las paredes laterales y quemadores en el piso, que es la configuración más común en la refinación de petróleo).

##### Modos de operación

El horno se puede especificar en tres modos. En el modo de temperatura de salida, el usuario especifica la temperatura de salida del proceso deseada y el modelo calcula el consumo de combustible requerido. En el modo de carga térmica, el usuario especifica la carga térmica total absorbida y el modelo calcula el consumo de combustible y la temperatura de salida del proceso. En el modo de caudal de combustible, el usuario especifica el caudal de la corriente de combustible como una corriente de materia y el modelo calcula la carga térmica absorbida y la temperatura de salida del proceso.

##### Conexiones

La operación unitaria tiene cuatro conexiones de corrientes. La entrada de proceso es una corriente de materia que transporta el fluido de proceso frío que entra en la sección de convección, y requiere temperatura, presión, caudal y composición. La entrada de combustible es una corriente de materia que transporta el gas combustible o el combustible líquido que entra en los quemadores, y su composición se usa para los cálculos de combustión estequiométrica. La salida de proceso es una corriente de materia que transporta el fluido de proceso caliente que sale de la sección radiante. La salida de gases de combustión es una corriente de materia que transporta los productos de combustión que salen de la sección de convección, con una composición que incluye $CO_{2}$ , $H_{2}O$ , $N_{2}$ , $O_{2}$ y $SO_{2}$ .

##### Modelo de combustión

El modelo de combustión calcula la combustión estequiométrica de la corriente de combustible a partir de su composición molar. Cada componente combustible se oxida por completo.

###### Reacciones de combustión

Para un hidrocarburo general $\text{C}_{n}\text{H}_{m}$ :



\[
\text{C}_{n}\text{H}_{m}+\left(n+\frac{m}{4}\right)\text{O}_{2}\rightarrow n\,\text{CO}_{2}+\frac{m}{2}\,\text{H}_{2}\text{O}
\]


Para el hidrógeno:



\[
\text{H}_{2}+\frac{1}{2}\,\text{O}_{2}\rightarrow\text{H}_{2}\text{O}
\]


Para el monóxido de carbono:



\[
\text{CO}+\frac{1}{2}\,\text{O}_{2}\rightarrow\text{CO}_{2}
\]


Para el sulfuro de hidrógeno:



\[
\text{H}_{2}\text{S}+\frac{3}{2}\,\text{O}_{2}\rightarrow\text{SO}_{2}+\text{H}_{2}\text{O}
\]


###### Componentes de combustible admitidos

| **Componente** | **Fórmula** | $\nu_{\text{O}_{2}}$ | $\nu_{\text{CO}_{2}}$ | $\nu_{\text{H}_{2}\text{O}}$ | **LHV \[kJ/mol\]** |
|:---|:--:|:--:|:--:|:--:|:--:|
| Metano | CH$_{4}$ | 2.0 | 1 | 2 | 802.3 |
| Etano | C$_{2}$H$_{6}$ | 3.5 | 2 | 3 | 1427.8 |
| Propano | C$_{3}$H$_{8}$ | 5.0 | 3 | 4 | 2043.9 |
| n-Butano | C$_{4}$H$_{10}$ | 6.5 | 4 | 5 | 2657.3 |
| n-Pentano | C$_{5}$H$_{12}$ | 8.0 | 5 | 6 | 3272.1 |
| Hidrógeno | H$_{2}$ | 0.5 | 0 | 1 | 241.8 |
| Monóxido de carbono | CO | 0.5 | 1 | 0 | 283.0 |
| Sulfuro de hidrógeno | H$_{2}$S | 1.5 | 0 | 1 | 518.0 |
| Etileno | C$_{2}$H$_{4}$ | 3.0 | 2 | 2 | 1323.1 |
| Propileno | C$_{3}$H$_{6}$ | 4.5 | 3 | 3 | 1926.4 |

Coeficientes estequiométricos y poderes caloríficos inferiores de los componentes de combustible admitidos.

###### Requerimiento de aire

El requerimiento total de oxígeno estequiométrico es:



\[
\dot{n}_{\text{O}_{2},\text{stoich}}=\sum_{i}\dot{n}_{f,i}\;\nu_{\text{O}_{2},i}
\]


donde $\dot{n}_{f,i}$ es el flujo molar del componente de combustible $i$ , $\nu_{\text{O}_{2},i}$ es el coeficiente estequiométrico de $\text{O}_{2}$ para ese componente, y la sumatoria abarca todas las especies combustibles de la corriente de combustible.

El flujo molar real de aire, que tiene en cuenta la fracción de exceso de aire $e_{a}$ , es:



\[
\dot{n}_{\text{air}}=\frac{\dot{n}_{\text{O}_{2},\text{stoich}}}{y_{\text{O}_{2},\text{air}}}\left(1+e_{a}\right)
\]


donde $y_{\text{O}_{2},\text{air}}=0.2095$ es la fracción molar de $\text{O}_{2}$ en el aire seco y $e_{a}$ es la fracción de exceso de aire (p. ej., $e_{a}=0.15$ para un exceso de $15\%$ ). Se supone que la composición del aire es $20.95\%$ $\text{O}_{2}$ , $78.08\%$ $\text{N}_{2}$ y $0.93\%$ $\text{Ar}$ en base molar, con aproximadamente $1\%$ de humedad.

###### Calor liberado

El calor total liberado por la combustión, en base al poder calorífico inferior, es:



\[
Q_{\text{rel}}=\sum_{i}\dot{n}_{f,i}\cdot\text{LHV}_{i}
\]


donde $\text{LHV}_{i}$ es el poder calorífico inferior del componente de combustible $i$ en $\text{J}/\text{mol}$ .

###### Temperatura de llama adiabática

La temperatura de llama adiabática $T_{\text{flame}}$ se obtiene al resolver iterativamente el balance de entalpía:



\[
Q_{\text{rel}}+\dot{n}_{\text{air}}\int_{T_{\text{ref}}}^{T_{\text{air}}}C_{p,\text{air}}(T)\,dT=\sum_{j}\dot{n}_{fg,j}\int_{T_{\text{ref}}}^{T_{\text{flame}}}C_{p,j}(T)\,dT
\]


donde $T_{\text{ref}}=298.15\;\text{K}$ es la temperatura de referencia, $T_{\text{air}}$ es la temperatura de entrada del aire de combustión, $C_{p,j}(T)$ son funciones polinómicas de capacidad calorífica para cada especie $j$ de los gases de combustión, y $\dot{n}_{fg,j}$ es el flujo molar de la especie $j$ de los gases de combustión. El modelo usa la iteración de Newton–Raphson para resolver $T_{\text{flame}}$ .

###### Correlaciones de capacidad calorífica

Las capacidades caloríficas molares $C_{p}$ \[ $\text{J}/(\text{mol}\cdot\text{K})$ \] se expresan como polinomios de tercer orden en la temperatura $T$ \[K\]:



\[
C_{p}(T)=a+bT+cT^{2}+dT^{3}
\]


donde $a$ , $b$ , $c$ y $d$ son coeficientes específicos de cada especie que se listan en la Tabla  [1](#tab:Cp_coefficients) .



<a id="tab:Cp_coefficients"></a>



| **Especie** | $a$ | $b$ | $c$ | $d$ |
|:---|:--:|:--:|:--:|:--:|
| $\text{CO}_{2}$ | 22.26 | $5.981\times10^{-2}$ | $-3.501\times10^{-5}$ | $7.469\times10^{-9}$ |
| $\text{H}_{2}\text{O}$ | 32.24 | $1.924\times10^{-3}$ | $1.055\times10^{-5}$ | $-3.596\times10^{-9}$ |
| $\text{N}_{2}$ | 28.90 | $-1.571\times10^{-3}$ | $8.081\times10^{-6}$ | $-2.873\times10^{-9}$ |
| $\text{O}_{2}$ | 25.48 | $1.520\times10^{-2}$ | $-7.156\times10^{-6}$ | $1.312\times10^{-9}$ |
| $\text{SO}_{2}$ | 25.78 | $5.795\times10^{-2}$ | $-3.812\times10^{-5}$ | $8.612\times10^{-9}$ |
| $\text{Ar}$ | 20.786 | 0 | 0 | 0 |

Tabla 1: Coeficientes polinómicos de la capacidad calorífica molar $C_{p}$ \[$\text{J}/(\text{mol}\cdot\text{K})$\].



##### Modelo de la sección radiante

La sección radiante es la zona principal de transferencia de calor, donde el fluido de proceso absorbe calor predominantemente por radiación térmica de los gases de combustión calientes y de las paredes refractarias. El modelo usa el método de Lobo–Evans (Lobo y Evans, 1939).

###### Longitud media del haz

La longitud media del haz $L_{b}$ para el volumen de gas de combustión se calcula como:



\[
L_{b}=0.9\times\frac{3.6\,V_{\text{chamber}}}{A_{\text{chamber}}}
\]


donde $V_{\text{chamber}}$ es el volumen de la cámara \[ $\text{m}^{3}$ \] y $A_{\text{chamber}}$ es el área superficial interna total \[ $\text{m}^{2}$ \]. El factor $0.9$ es la corrección del límite ópticamente delgado a la longitud media del haz real.

###### Emisividad del gas (método de Hottel)

La emisividad total de los gases de combustión $\varepsilon_{g}$ se calcula como la suma de las contribuciones de $\text{CO}_{2}$ y $\text{H}_{2}\text{O}$ con una corrección por superposición $\Delta\varepsilon$ :



\[
\varepsilon_{g}=\varepsilon_{\text{CO}_{2}}+\varepsilon_{\text{H}_{2}\text{O}}-\Delta\varepsilon
\]


Las emisividades individuales $\varepsilon_{\text{CO}_{2}}$ y $\varepsilon_{\text{H}_{2}\text{O}}$ son funciones del producto presión parcial–longitud de trayectoria $pL$ \[ $\text{atm}\cdot\text{m}$ \] y de la temperatura del gas, y se evalúan a partir de correlaciones de Hottel simplificadas. La corrección por superposición $\Delta\varepsilon$ tiene en cuenta la interferencia de las bandas espectrales entre $\text{CO}_{2}$ y $\text{H}_{2}\text{O}$ :



\[
\Delta\varepsilon=0.02\;\frac{p_{\text{H}_{2}\text{O}}L}{(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L}\;\left(1-\frac{p_{\text{H}_{2}\text{O}}L}{(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L}\right)\;(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L
\]


donde $p_{\text{CO}_{2}}$ y $p_{\text{H}_{2}\text{O}}$ son las presiones parciales de $\text{CO}_{2}$ y $\text{H}_{2}\text{O}$ en los gases de combustión \[atm\] y $L$ es la longitud media del haz $L_{b}$ \[m\].

###### Factor de intercambio

El factor de intercambio total $\mathcal{F}$ tiene en cuenta la disposición geométrica de los tubos y de las paredes refractarias mediante la formulación de Lobo–Evans:



\[
\mathcal{F}=\frac{1}{\dfrac{1}{\varepsilon_{g}}+\dfrac{A_{cp}}{A_{cp}+A_{r}}\left(\dfrac{1}{\varepsilon_{t}}-1\right)}
\]


donde $\varepsilon_{g}$ es la emisividad del gas, $\varepsilon_{t}$ es la emisividad de la superficie de los tubos (normalmente $0.9$ para acero oxidado), $A_{cp}$ es el área del plano frío (el área proyectada del banco de tubos vista desde la llama) \[ $\text{m}^{2}$ \], y $A_{r}$ es el área refractaria expuesta \[ $\text{m}^{2}$ \].

###### Factor de área del plano frío (alfa)

La fracción del plano de tubos que intercepta la radiación se caracteriza por el factor alfa $\alpha$ , que depende del diámetro externo del tubo $D_{o}$ y del paso entre centros de los tubos $S$ :



\[
\alpha=1-\left(1-\frac{D_{o}}{S}\right)\sqrt{1-\left(\frac{D_{o}}{S}\right)^{2}}-\frac{1}{\pi}\arcsin\left(\frac{D_{o}}{S}\right)
\]


El área efectiva del plano frío es entonces $A_{cp,\text{eff}}=\alpha\;A_{cp}$ , donde $A_{cp}=N_{t}\;D_{o}\;L_{t}$ es el área total del plano proyectado, $N_{t}$ es el número de tubos y $L_{t}$ es la longitud efectiva del tubo.

###### Transferencia de calor radiante

El calor absorbido en la sección radiante $Q_{\text{rad}}$ comprende un componente radiativo dominante y un componente convectivo menor:



\[
Q_{\text{rad}}=\mathcal{F}\;\sigma\;A_{cp,\text{eff}}\left(T_{g,\text{mean}}^{4}-T_{t}^{4}\right)+h_{c,\text{rad}}\;A_{t}\left(T_{g,\text{mean}}-T_{t}\right)
\]


donde $\sigma=5.67\times10^{-8}$ $\text{W}/(\text{m}^{2}\cdot\text{K}^{4})$ es la constante de Stefan–Boltzmann, $T_{g,\text{mean}}=(T_{\text{flame}}+T_{bw})/2$ es la temperatura media del gas en la sección radiante, $T_{t}$ es la temperatura promedio de la superficie de los tubos \[K\], $A_{t}$ es el área superficial externa total de los tubos $A_{t}=N_{t}\;\pi\;D_{o}\;L_{t}$ \[ $\text{m}^{2}$ \], y $h_{c,\text{rad}}\approx11.4$ $\text{W}/(\text{m}^{2}\cdot\text{K})$ es el coeficiente de convección natural dentro de la cámara radiante.

###### Temperatura de la pared puente (bridgewall)

La temperatura de la pared puente $T_{bw}$ (temperatura del gas a la salida de la sección radiante, cuando entra en la sección de convección) se obtiene mediante la solución iterativa del balance de energía:



\[
Q_{\text{rad}}+\dot{n}_{fg}\;C_{p,fg}(T_{bw})\;\left(T_{bw}-T_{\text{ref}}\right)=Q_{\text{rel}}\left(1-f_{\text{wall}}\right)
\]


donde $\dot{n}_{fg}$ es el flujo molar total de gases de combustión \[ $\text{mol}/\text{s}$ \], $C_{p,fg}(T_{bw})$ es la capacidad calorífica molar media de la mezcla de gases de combustión evaluada a $T_{bw}$ \[ $\text{J}/(\text{mol}\cdot\text{K})$ \], $T_{\text{ref}}=298.15\;\text{K}$ es la temperatura de referencia, $Q_{\text{rel}}$ es el calor total liberado por la combustión \[W\], y $f_{\text{wall}}$ es la fracción de calor perdida a través de las paredes del horno (normalmente $0.02$ ). La iteración se realiza con el método de Newton–Raphson.

###### Temperatura de piel del tubo

La temperatura promedio del metal del tubo (temperatura de piel) $T_{\text{skin}}$ es crítica para el diseño metalúrgico y se calcula con el modelo de resistencias térmicas de adentro hacia afuera:



\[
T_{\text{skin}}=T_{\text{process}}+\dot{q}_{\text{avg}}\left(\frac{D_{o}}{D_{i}\;h_{\text{int}}}+\frac{D_{o}}{2k_{w}}\ln\frac{D_{o}}{D_{i}}\right)
\]


donde $T_{\text{process}}$ es la temperatura global del fluido de proceso \[K\], $\dot{q}_{\text{avg}}=Q_{\text{rad}}/A_{t}$ es el flujo de calor promedio \[ $\text{W}/\text{m}^{2}$ \], $D_{o}$ es el diámetro externo del tubo \[m\], $D_{i}$ es el diámetro interno del tubo \[m\], $h_{\text{int}}$ es el coeficiente de película interno del fluido de proceso \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \], y $k_{w}$ es la conductividad térmica del material de la pared del tubo \[ $\text{W}/(\text{m}\cdot\text{K})$ \].

La temperatura de piel máxima $T_{\text{skin,max}}$ tiene en cuenta la variación circunferencial del flujo de calor con un factor $f_{\text{circ}}\approx1.5$ para tubos de una sola fila respaldados por refractario:



\[
T_{\text{skin,max}}=T_{\text{process}}+f_{\text{circ}}\;\dot{q}_{\text{avg}}\left(\frac{D_{o}}{D_{i}\;h_{\text{int}}}+\frac{D_{o}}{2k_{w}}\ln\frac{D_{o}}{D_{i}}\right)
\]


##### Modelo de la sección de choque

La sección de choque consiste en una o dos filas de tubos desnudos (sin aletas) ubicadas entre las secciones radiante y de convección. Estos tubos reciben tanto radiación directa de la cámara radiante como transferencia de calor por convección de los gases de combustión que los atraviesan. La carga térmica total absorbida por la sección de choque $Q_{\text{shield}}$ es:



\[
Q_{\text{shield}}=f_{r}\;\varepsilon_{g}\;\sigma\;A_{\text{shield}}\left(T_{bw}^{4}-T_{t,s}^{4}\right)+h_{c,s}\;A_{\text{shield}}\left(T_{bw}-T_{t,s}\right)
\]


donde $f_{r}$ es la fracción del calor radiante que llega a la sección de choque (normalmente $0.08$ - $0.12$ ), $A_{\text{shield}}$ es el área superficial total de los tubos en la sección de choque \[ $\text{m}^{2}$ \], $T_{t,s}$ es la temperatura de la superficie de los tubos en la sección de choque \[K\], y $h_{c,s}$ es el coeficiente convectivo de los gases de combustión que atraviesan los tubos de la sección de choque \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \].

La temperatura del gas a la salida de la sección de choque $T_{g,\text{out,shield}}$ se obtiene del balance de energía del lado del gas:



\[
T_{g,\text{out,shield}}=T_{bw}-\frac{Q_{\text{shield}}}{\dot{n}_{fg}\;C_{p,fg}(T_{bw})}
\]


##### Modelo de la sección de convección

La sección de convección recupera calor adicional de los gases de combustión mientras fluyen a través de un banco de tubos (a menudo aletados), antes de que salgan por la chimenea. El modelo usa la correlación de Zukauskas para flujo cruzado sobre bancos de tubos.

###### Coeficiente de transferencia de calor externo

El número de Nusselt $\text{Nu}$ para flujo cruzado sobre un banco de tubos es:



\[
\text{Nu}=C_{1}\;C_{2}\;\text{Re}^{m}\;\text{Pr}^{0.36}
\]


donde $\text{Re}=\rho_{g}\;V_{\max}\;D_{o}/\mu_{g}$ es el número de Reynolds basado en la velocidad máxima $V_{\max}$ en el área mínima de flujo, $\text{Pr}=\mu_{g}\;C_{p,g}/(k_{g}\;M_{fg})$ es el número de Prandtl de los gases de combustión, $\rho_{g}$ es la densidad del gas \[ $\text{kg}/\text{m}^{3}$ \], $\mu_{g}$ es la viscosidad dinámica \[ $\text{Pa}\cdot\text{s}$ \], $k_{g}$ es la conductividad térmica \[ $\text{W}/(\text{m}\cdot\text{K})$ \], y las constantes $C_{1}$ y $m$ dependen del rango de Reynolds y de la disposición de los tubos, como se muestra en la Tabla  [2](#tab:zukauskas) .



<a id="tab:zukauskas"></a>



<table>
<caption>Tabla 2: Constantes de la correlación de Zukauskas para flujo cruzado sobre bancos de tubos.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Rango de Re</strong></th>
<th colspan="2" style="text-align: center;"><strong>En línea</strong></th>
<th style="text-align: center;"></th>
<th colspan="2" style="text-align: center;"><strong>Escalonada</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;"><span>2-3</span></td>
<td style="text-align: center;"><span class="math inline">\(C_{1}\)</span></td>
<td style="text-align: center;"><span class="math inline">\(m\)</span></td>
<td style="text-align: center;"></td>
<td style="text-align: center;"><span class="math inline">\(C_{1}\)</span></td>
<td style="text-align: center;"><span class="math inline">\(m\)</span></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\text{Re}&lt;500\)</span></td>
<td style="text-align: center;">0.9</td>
<td style="text-align: center;">0.4</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">1.04</td>
<td style="text-align: center;">0.4</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(500\leq\text{Re}&lt;10^{3}\)</span></td>
<td style="text-align: center;">0.52</td>
<td style="text-align: center;">0.5</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.71</td>
<td style="text-align: center;">0.5</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(10^{3}\leq\text{Re}&lt;2\times10^{5}\)</span></td>
<td style="text-align: center;">0.27</td>
<td style="text-align: center;">0.63</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.35</td>
<td style="text-align: center;">0.63</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\text{Re}\geq2\times10^{5}\)</span></td>
<td style="text-align: center;">0.033</td>
<td style="text-align: center;">0.8</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.031</td>
<td style="text-align: center;">0.8</td>
</tr>
</tbody>
</table>



El factor de corrección por filas $C_{2}$ tiene en cuenta el número de filas de tubos $N_{r}$ :



\[
C_{2}\approx0.70+0.30\;\frac{N_{r}}{20}\quad\text{for }N_{r}<20;\quad C_{2}=1\quad\text{for }N_{r}\geq20
\]


El coeficiente de transferencia de calor externo $h_{o}$ \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \] es entonces:



\[
h_{o}=\frac{\text{Nu}\;k_{g}}{D_{o}}
\]


donde $k_{g}$ es la conductividad térmica de los gases de combustión \[ $\text{W}/(\text{m}\cdot\text{K})$ \] y $D_{o}$ es el diámetro externo del tubo \[m\].

###### Eficiencia de aleta

Para tubos aletados, la eficiencia de la aleta anular $\eta_{f}$ se calcula con la solución de Harper-Brown:



\[
\eta_{f}=\frac{\tanh(m\,r_{1}\,\phi)}{m\,r_{1}\,\phi}
\]


donde el parámetro $m$ y la corrección geométrica $\phi$ se definen como:



\[
\begin{align}
m & =\sqrt{\frac{2\,h_{o}}{k_{f}\,t_{f}}}\\
\phi & =\left(\frac{r_{2}}{r_{1}}-1\right)\left(1+0.35\ln\frac{r_{2}}{r_{1}}\right)
\end{align}
\]


donde $r_{1}=D_{o}/2$ es el radio externo del tubo \[m\], $r_{2}=r_{1}+H_{f}$ el radio de la punta de la aleta \[m\], $H_{f}$ la altura de la aleta \[m\], $k_{f}$ la conductividad térmica del material de la aleta \[ $\text{W}/(\text{m}\cdot\text{K})$ \], y $t_{f}$ el espesor de la aleta \[m\].

###### Coeficiente global de transferencia de calor

El coeficiente global de transferencia de calor $U$ \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \] basado en el área superficial externa es:



\[
U=\frac{1}{\dfrac{1}{h_{o}\,\eta_{f}}+R_{\text{foul}}+\dfrac{D_{o}}{2k_{w}}\ln\dfrac{D_{o}}{D_{i}}+\dfrac{D_{o}}{D_{i}\,h_{\text{int}}}}
\]


donde $h_{o}$ es el coeficiente de transferencia de calor externo (del lado del gas), $\eta_{f}$ es la eficiencia de aleta (igual a $1.0$ para tubos desnudos), $R_{\text{foul}}$ es la resistencia de ensuciamiento \[ $\text{m}^{2}\cdot\text{K}/\text{W}$ \] (normalmente $0.0002$ para servicio con gases de combustión limpios), $k_{w}$ es la conductividad térmica de la pared del tubo \[ $\text{W}/(\text{m}\cdot\text{K})$ \], $D_{o}$ y $D_{i}$ son los diámetros externo e interno del tubo \[m\], y $h_{\text{int}}$ es el coeficiente de película interno (del lado del proceso) \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \].

###### Cálculo de la carga térmica

El calor transferido en la sección de convección $Q_{\text{conv}}$ \[W\] es:



\[
Q_{\text{conv}}=U\;A_{\text{eff}}\;\Delta T_{\text{lm}}
\]


donde $A_{\text{eff}}$ es el área superficial efectiva (ponderada por las aletas) \[ $\text{m}^{2}$ \] y $\Delta T_{\text{lm}}$ es la diferencia de temperatura media logarítmica para flujo a contracorriente \[K\]:



\[
\Delta T_{\text{lm}}=\frac{\left(T_{g,\text{in}}-T_{p,\text{out}}\right)-\left(T_{g,\text{out}}-T_{p,\text{in}}\right)}{\ln\dfrac{T_{g,\text{in}}-T_{p,\text{out}}}{T_{g,\text{out}}-T_{p,\text{in}}}}
\]


Aquí $T_{g,\text{in}}$ es la temperatura de entrada del gas al banco de convección (igual a $T_{g,\text{out,shield}}$ , la salida de la sección de choque) \[K\], $T_{g,\text{out}}$ es la temperatura de salida del gas \[K\], $T_{p,\text{in}}$ es la temperatura de entrada del fluido de proceso a la sección de convección \[K\], y $T_{p,\text{out}}$ es la temperatura del fluido de proceso que sale de la sección de convección y entra en la sección radiante \[K\].

##### Modelo de tiro

###### Tiro natural

El tiro disponible $\Delta P_{\text{draft}}$ \[Pa\] de la chimenea se genera por la diferencia de densidad entre el aire ambiente y los gases de combustión calientes:



\[
\Delta P_{\text{draft}}=g\;H_{\text{stack}}\left(\rho_{\text{amb}}-\rho_{fg}\right)
\]


donde $g=9.81$ $\text{m}/\text{s}^{2}$ es la aceleración de la gravedad, $H_{\text{stack}}$ es la altura de la chimenea \[m\], $\rho_{\text{amb}}$ es la densidad del aire ambiente \[ $\text{kg}/\text{m}^{3}$ \], y $\rho_{fg}$ es la densidad de los gases de combustión a la temperatura de la chimenea \[ $\text{kg}/\text{m}^{3}$ \], calculada con la ley de los gases ideales:



\[
\rho_{fg}=\frac{P\;M_{fg}}{R\;T_{\text{stack}}}
\]


donde $P$ es la presión absoluta \[Pa\], $M_{fg}$ es la masa molar media de los gases de combustión \[ $\text{kg}/\text{mol}$ \], $R=8.314$ $\text{J}/(\text{mol}\cdot\text{K})$ es la constante universal de los gases, y $T_{\text{stack}}$ es la temperatura de los gases de combustión en la chimenea \[K\]. La ley de los gases ideales es adecuada para calcular la densidad de los gases de combustión y del aire ambiente porque estos gases están a una presión cercana a la atmosférica y a temperatura elevada, donde el factor de compresibilidad $Z\approx1.000$ . En cambio, la densidad del lado del proceso se obtiene del paquete de propiedades (consulte Caída de presión del lado del proceso más abajo).

###### Caídas de presión

La caída de presión de la sección de convección $\Delta P_{\text{conv}}$ \[Pa\] se estima con un enfoque basado en el número de Euler:



\[
\Delta P_{\text{conv}}=\text{Eu}\;N_{r}\;\frac{\rho_{g}\;V_{\max}^{2}}{2}
\]


donde $\text{Eu}$ es el número de Euler (aproximadamente $1.0$ para disposición escalonada y $0.7$ para disposición en línea), $N_{r}$ es el número de filas de tubos, $\rho_{g}$ es la densidad del gas a la temperatura media de convección \[ $\text{kg}/\text{m}^{3}$ \], y $V_{\max}$ es la velocidad máxima del gas en la sección transversal mínima de flujo \[ $\text{m}/\text{s}$ \].

La pérdida por fricción en la chimenea $\Delta P_{\text{stack}}$ \[Pa\] se estima con la ecuación de Darcy–Weisbach:



\[
\Delta P_{\text{stack}}=f\;\frac{H_{\text{stack}}}{D_{\text{stack}}}\;\frac{\rho_{fg}\;V_{\text{stack}}^{2}}{2}
\]


donde $f$ es el factor de fricción de Darcy (normalmente $0.02$ ), $D_{\text{stack}}$ es el diámetro interno de la chimenea \[m\], $\rho_{fg}$ es la densidad de los gases de combustión en las condiciones de la chimenea \[ $\text{kg}/\text{m}^{3}$ \], y $V_{\text{stack}}$ es la velocidad de los gases de combustión dentro de la chimenea \[ $\text{m}/\text{s}$ \].

El tiro neto $\Delta P_{\text{net}}$ \[Pa\] es:



\[
\Delta P_{\text{net}}=\Delta P_{\text{draft}}-\Delta P_{\text{conv}}-\Delta P_{\text{rad}}-\Delta P_{\text{stack}}
\]


donde $\Delta P_{\text{rad}}$ es la caída de presión a través de la cámara radiante (normalmente pequeña, alrededor de $5\;\text{Pa}$ para una cámara de combustión abierta). Si el valor de $\Delta P_{\text{net}}$ es positivo, el sistema tiene tiro propio; si es negativo, se requiere tiro forzado o inducido.

##### Eficiencia térmica

La eficiencia térmica global $\eta$ es:



\[
\eta=1-\frac{Q_{\text{stack}}}{Q_{\text{rel}}}-f_{\text{wall}}
\]


donde $Q_{\text{rel}}$ es el calor total liberado por la combustión \[W\], $f_{\text{wall}}$ es la fracción de pérdida por las paredes, y la pérdida por la chimenea $Q_{\text{stack}}$ \[W\] es:



\[
Q_{\text{stack}}=\dot{n}_{fg}\;C_{p,fg}(T_{\text{stack}})\;\left(T_{\text{stack}}-T_{\text{amb}}\right)
\]


donde $\dot{n}_{fg}$ es el flujo molar total de gases de combustión \[ $\text{mol}/\text{s}$ \], $C_{p,fg}(T_{\text{stack}})$ es la capacidad calorífica molar media de los gases de combustión evaluada a la temperatura de la chimenea \[ $\text{J}/(\text{mol}\cdot\text{K})$ \], $T_{\text{stack}}$ es la temperatura de salida de los gases de combustión \[K\], y $T_{\text{amb}}$ es la temperatura ambiente \[K\]. Las eficiencias térmicas típicas de los hornos de proceso bien diseñados van de $80\%$ a $92\%$ , según la temperatura de la chimenea y el exceso de aire.

##### Emisiones

###### $CO_{2}$ y $SO_{2}$

Estos se calculan directamente a partir de la estequiometría de la combustión:



\[
\begin{align}
\dot{m}_{\text{CO}_{2}} & =\dot{n}_{\text{CO}_{2}}\;M_{\text{CO}_{2}}\\
\dot{m}_{\text{SO}_{2}} & =\dot{n}_{\text{SO}_{2}}\;M_{\text{SO}_{2}}
\end{align}
\]


donde $\dot{n}_{\text{CO}_{2}}$ y $\dot{n}_{\text{SO}_{2}}$ son los flujos molares del modelo de combustión \[ $\text{mol}/\text{s}$ \], $M_{\text{CO}_{2}}=0.04401$ $\text{kg}/\text{mol}$ es la masa molar del dióxido de carbono, y $M_{\text{SO}_{2}}=0.06406$ $\text{kg}/\text{mol}$ es la masa molar del dióxido de azufre.

###### $NO_{x}$

La formación de $\text{NO}_{x}$ se estima con una correlación empírica que tiene en cuenta la temperatura máxima de llama $T_{\text{flame}}$ y la concentración de oxígeno en exceso $y_{\text{O}_{2}}$ :



\[
C_{\text{NO}_{x}}\;\text{[mg/Nm}^{3}\text{]}=4.0\times10^{-8}\;\exp\left(0.01\;T_{\text{flame}}\right)\;\sqrt{y_{\text{O}_{2}}\times100}
\]


donde $T_{\text{flame}}$ es la temperatura de llama adiabática \[K\] y $y_{\text{O}_{2}}$ es la fracción molar de $\text{O}_{2}$ en exceso en los gases de combustión. Esta es una estimación simplificada adecuada para quemadores convencionales a gas. Para el desempeño de quemadores de bajo $\text{NO}_{x}$ , el usuario debe consultar los datos del fabricante.

###### Caída de presión del lado del proceso

La caída de presión a través de los tubos de proceso $\Delta P_{\text{process}}$ \[Pa\] se calcula con la ecuación de Darcy–Weisbach con correcciones para las curvas de retorno:



\[
\Delta P_{\text{process}}=f\;\frac{L_{\text{total}}+L_{\text{eq,bends}}}{D_{i}}\;\frac{\rho_{p}\;V_{p}^{2}}{2}
\]


donde $f$ es el factor de fricción de Darcy, $L_{\text{total}}=L_{\text{tube}}\times N_{\text{passes}}$ es la longitud total del tubo \[m\], $L_{\text{eq,bends}}=(N_{\text{passes}}-1)\times30\;D_{i}$ es la longitud equivalente de las curvas de retorno \[m\], $D_{i}$ es el diámetro interno del tubo \[m\], $\rho_{p}$ es la densidad del fluido de proceso \[ $\text{kg}/\text{m}^{3}$ \] obtenida del paquete de propiedades (densidad de la fase global de la corriente de entrada del proceso), $V_{p}$ es la velocidad del fluido de proceso en los tubos \[ $\text{m}/\text{s}$ \], $L_{\text{tube}}$ es la longitud efectiva del tubo por paso \[m\], y $N_{\text{passes}}$ es el número de pasos del fluido de proceso a través del horno. La velocidad del fluido de proceso se calcula como:



\[
V_{p}=\frac{\dot{m}_{p}}{\rho_{p}\;A_{\text{flow}}}
\]


donde $\dot{m}_{p}$ es el caudal másico total del proceso \[ $\text{kg}/\text{s}$ \] y $A_{\text{flow}}=N_{\text{tubes/pass}}\;\pi\;D_{i}^{2}/4$ es el área total de la sección transversal de flujo por paso \[ $\text{m}^{2}$ \]. Como se usa la densidad del paquete de propiedades, la caída de presión se estima correctamente tanto para fluidos de proceso líquidos como gaseosos, incluidos los servicios a alta presión o supercríticos, donde la ley de los gases ideales sería imprecisa.

##### Algoritmo de solución

El procedimiento global de cálculo sigue estos pasos:

1.  Leer las propiedades de las corrientes de entrada de proceso y de combustible (temperatura, presión, flujo, composición).

2.  Según el modo de operación, estimar el caudal de combustible o la temperatura de salida.

3.  Calcular la estequiometría de la combustión, el calor liberado $Q_{\text{rel}}$ y la temperatura de llama adiabática $T_{\text{flame}}$ .

4.  Suponer una distribución inicial de la carga térmica radiante/convectiva ( $70/30$ ).

5.  Iterar el modelo de la sección radiante para encontrar la temperatura de la pared puente $T_{bw}$ .

6.  Calcular la carga térmica de la sección de choque $Q_{\text{shield}}$ y la temperatura de salida del gas $T_{g,\text{out,shield}}$ .

7.  Calcular la carga térmica de la sección de convección $Q_{\text{conv}}$ , la temperatura de salida del gas $T_{g,\text{out}}$ y el coeficiente global $U$ .

8.  Actualizar la distribución de la carga térmica y la temperatura intermedia del proceso; repetir desde el paso 5 hasta la convergencia (cambio de temperatura $<0.5\;\text{K}$ entre iteraciones).

9.  Calcular el tiro $\Delta P_{\text{net}}$ , las emisiones ( $\dot{m}_{\text{CO}_{2}}$ , $\dot{m}_{\text{SO}_{2}}$ , $C_{\text{NO}_{x}}$ ) y la eficiencia térmica $\eta$ .

10. Actualizar todas las corrientes de salida.

La convergencia se alcanza normalmente en $10$ – $30$ iteraciones externas con un factor de subrelajación de $0.4$ para mayor estabilidad.

##### Parámetros de entrada



<a id="tab:radiant_params"></a>



| **Parámetro** | **Descripción** | **Unidad** |
|:---|:---|:--:|
| Length | Longitud interna de la cámara | m |
| Width | Ancho interno de la cámara | m |
| Height | Altura interna de la cámara | m |
| TubeOuterDiameter | Diámetro externo del tubo ($D_{o}$) | m |
| TubeWallThickness | Espesor de la pared del tubo | m |
| TubeEffectiveLength | Longitud calentada del tubo ($L_{t}$) | m |
| NumberOfTubes | Total de tubos en la sección radiante ($N_{t}$) | – |
| NumberOfPasses | Pasos del fluido de proceso ($N_{\text{passes}}$) | – |
| TubePitch | Espaciado entre centros ($S$) | m |
| TubeToWallDistance | Distancia del centro del tubo a la pared refractaria | m |
| TubeThermalConductivity | Conductividad del material del tubo ($k_{w}$) | $\text{W}/(\text{m}\cdot\text{K})$ |
| TubeEmissivity | Emisividad de la superficie oxidada del tubo ($\varepsilon_{t}$) | – |
| RefractoryEmissivity | Emisividad de la pared refractaria | – |
| RefractoryThickness | Espesor del revestimiento refractario | m |

Tabla 3: Parámetros de geometría de la sección radiante.





<a id="tab:convection_params"></a>



| **Parámetro** | **Descripción** | **Unidad** |
|:---|:---|:--:|
| TubeOuterDiameter | Diámetro externo del tubo ($D_{o}$) | m |
| TubeWallThickness | Espesor de la pared del tubo | m |
| TubeEffectiveLength | Longitud del tubo | m |
| NumberOfTubes | Total de tubos | – |
| NumberOfRows | Filas de tubos perpendiculares al flujo de gas ($N_{r}$) | – |
| NumberOfPasses | Pasos del fluido de proceso | – |
| TransversePitch | Paso perpendicular al flujo de gas ($S_{T}$) | m |
| LongitudinalPitch | Paso a lo largo del flujo de gas ($S_{L}$) | m |
| Arrangement | En línea o escalonada | – |
| FinType | Desnudo, aleta sólida o aleta dentada | – |
| FinHeight | Altura de la aleta desde la superficie del tubo ($H_{f}$) | m |
| FinThickness | Espesor de la aleta ($t_{f}$) | m |
| FinDensity | Aletas por unidad de longitud | $1/\text{m}$ |
| FinThermalConductivity | Conductividad del material de la aleta ($k_{f}$) | $\text{W}/(\text{m}\cdot\text{K})$ |

Tabla 4: Parámetros de geometría de la sección de convección.





<a id="tab:stack_params"></a>



| **Parámetro** | **Descripción** | **Unidad** |
|:---|:---|:--:|
| StackHeight | Altura de la chimenea ($H_{\text{stack}}$) | m |
| StackInnerDiameter | Diámetro interno de la chimenea ($D_{\text{stack}}$) | m |
| AmbientTemperature | Temperatura del aire circundante ($T_{\text{amb}}$) | K |
| AmbientPressure | Presión atmosférica ($P$) | Pa |
| ExcessAir | Fracción de exceso de aire ($e_{a}$, p. ej. $0.15=15\%$) | – |
| WallHeatLossFraction | Pérdida de calor como fracción de $Q_{\text{rel}}$ ($f_{\text{wall}}$) | – |
| DraftType | Natural, forzado o inducido | – |

Tabla 5: Parámetros de la chimenea y parámetros generales de operación.



##### Variables de salida

El modelo informa los siguientes resultados: carga térmica total absorbida $Q_{\text{total}}$ \[W\], eficiencia térmica $\eta$ \[ $\%$ \], consumo de combustible \[ $\text{kg}/\text{s}$ \], temperatura de la pared puente $T_{bw}$ \[K\], temperaturas de piel de tubo promedio y máxima $T_{\text{skin}}$ y $T_{\text{skin,max}}$ \[K\], flujo de calor promedio y máximo $\dot{q}_{\text{avg}}$ y $\dot{q}_{\max}$ \[ $\text{W}/\text{m}^{2}$ \], temperatura de salida de los gases de combustión $T_{g,\text{out}}$ \[K\], tiro disponible y neto $\Delta P_{\text{draft}}$ y $\Delta P_{\text{net}}$ \[Pa\], velocidad del gas en la chimenea $V_{\text{stack}}$ \[ $\text{m}/\text{s}$ \], tasa de emisión de $\text{CO}_{2}$ $\dot{m}_{\text{CO}_{2}}$ \[ $\text{kg}/\text{h}$ \], tasa de emisión de $\text{SO}_{2}$ $\dot{m}_{\text{SO}_{2}}$ \[ $\text{g}/\text{h}$ \], concentración de $\text{NO}_{x}$ $C_{\text{NO}_{x}}$ \[ $\text{mg}/\text{Nm}^{3}$ \], y el perfil completo de temperatura en todas las secciones.

#### Adsorbedor de zeolita

##### Descripción general

El **Adsorbedor de zeolita** (*Zeolite Adsorber*) es una operación unitaria de adsorción en fase gas de uso general que modela la separación de mezclas gaseosas multicomponentes sobre adsorbentes de zeolita (u otros adsorbentes microporosos). El modelo admite dos modos de operación:

- **Modo de equilibrio**: un cálculo shortcut en estado estacionario basado en la capacidad de trabajo en las condiciones de adsorción y desorción especificadas.

- **Modo Ciclo PSA** (*PSA Cycle*): un ciclo simplificado de Skarstrom de cuatro pasos de adsorción por oscilación de presión (o de temperatura) que produce flujos de refinado y de desorbato promediados en el ciclo.

Hay tres familias de isotermas disponibles: Langmuir de un sitio, Langmuir de dos sitios (DSL) y Freundlich. La competencia multicomponente se trata mediante las reglas de mezcla de Langmuir extendida (competitiva) y de DSL.

##### Topología de las corrientes

La operación unitaria tiene los siguientes puertos de conexión:







| **Puerto**    | **Sentido**       | **Descripción**                           |
|:--------------|:------------------|:------------------------------------------|
| Feed Gas In   | Entrada (materia) | Corriente de alimentación de gas mezclado |
| Raffinate Out | Salida (materia)  | Producto poco adsorbido o no adsorbido    |
| Desorbate Out | Salida (materia)  | Producto adsorbido (gas de regeneración)  |



##### Modelos de isotermas {#sec:isotherms}

Todos los cálculos de isotermas usan la presión parcial $p_i = y_i P$ como variable independiente, donde $y_i$ es la fracción molar del componente $i$ y $P$ es la presión total. Las cargas se expresan en mol kg$^{-1}$ (mol de adsorbato por kg de adsorbente seco).

###### Dependencia de la temperatura de las constantes de afinidad

Para los modelos de Langmuir y DSL, la constante de afinidad sigue una relación de van’t Hoff:


<a id="eq:vantHoff"></a>

\[
b_i(T) = b_{0,i} \exp\!\left(\frac{\Delta H_i}{R T}\right)\tag{1}
\]


donde $b_{0,i}$ es el factor preexponencial (Pa$^{-1}$), $\Delta H_i > 0$ es el calor isostérico de adsorción (J mol$^{-1}$, convención de signos: positivo para la adsorción exotérmica), $R = 8.314$ J mol$^{-1}$ K$^{-1}$ es la constante universal de los gases y $T$ es la temperatura absoluta (K). Esta convención garantiza que $b_i$ aumente cuando la temperatura disminuye, lo que es físicamente correcto para la fisisorción.

###### Langmuir de un sitio (SSL)

La isoterma de Langmuir de un sitio para un componente puro es


<a id="eq:langmuir_pure"></a>

\[
q_i = \frac{q_{\mathrm{sat},i}\, b_i(T)\, p_i}
               {1 + b_i(T)\, p_i}\tag{2}
\]


donde $q_{\mathrm{sat},i}$ (mol kg$^{-1}$) es la capacidad de saturación.

Para una mezcla multicomponente, se aplica la regla de mezcla de **Langmuir extendida**:


<a id="eq:langmuir_multi"></a>

\[
q_i = \frac{q_{\mathrm{sat},i}\, b_i(T)\, p_i}
               {1 + \displaystyle\sum_{j=1}^{N} b_j(T)\, p_j}\tag{3}
\]


Esta expresión es termodinámicamente consistente (cumple Gibbs–Duhem) solo cuando todas las capacidades de saturación son iguales; se usa como una aproximación práctica para valores de $q_{\mathrm{sat}}$ diferentes.

###### Langmuir de dos sitios (DSL)

Las zeolitas suelen presentar dos sitios de adsorción estructuralmente distintos (por ejemplo, sitios de cationes y sitios de ventana en la zeolita 5A, o sitios de cavidad y de ventana en la zeolita 13X). La isoterma DSL para un componente puro es


<a id="eq:DSL_pure"></a>

\[
q_i = \frac{q_{\mathrm{sat}1,i}\, b_{1,i}(T)\, p_i}
               {1 + b_{1,i}(T)\, p_i}
        + \frac{q_{\mathrm{sat}2,i}\, b_{2,i}(T)\, p_i}
               {1 + b_{2,i}(T)\, p_i}\tag{4}
\]


Para una mezcla, cada tipo de sitio se trata como independiente y la regla de mezcla de Langmuir competitiva se aplica sitio por sitio:


<a id="eq:DSL_multi"></a>

\[
q_i = \frac{q_{\mathrm{sat}1,i}\, b_{1,i}(T)\, p_i}
               {1 + \displaystyle\sum_j b_{1,j}(T)\, p_j}
        + \frac{q_{\mathrm{sat}2,i}\, b_{2,i}(T)\, p_i}
               {1 + \displaystyle\sum_j b_{2,j}(T)\, p_j}\tag{5}
\]


###### Freundlich

La isoterma de Freundlich es una expresión empírica de tipo ley de potencia:


<a id="eq:freundlich"></a>

\[
q_i = K_i\, p_i^{1/n_i}\tag{6}
\]


donde $K_i$ (mol kg$^{-1}$ Pa$^{-1/n}$) es el prefactor de Freundlich y $n_i > 0$ es el índice de heterogeneidad. Para $n_i > 1$, la isoterma es sublineal (cóncava), lo que es típico de superficies heterogéneas. Como no existe una extensión IAST rigurosa para la isoterma de Freundlich, para las mezclas se usa una aproximación aditiva (independiente); esta aproximación solo es válida cuando la competencia entre componentes es débil.

###### Nota sobre la dependencia de la temperatura

La implementación actual trata $K_i$ como independiente de la temperatura. Si los usuarios necesitan tener en cuenta los efectos de la temperatura, deben proporcionar valores de $K_i$ medidos a la temperatura de operación deseada.

##### Capacidad de trabajo {#sec:working_capacity}

La capacidad *de trabajo* (o capacidad *delta*) es la diferencia en la carga de equilibrio entre las condiciones de adsorción y de desorción:


<a id="eq:working_capacity"></a>

\[
\Delta q_i = q_i(T_{\mathrm{ads}}, p_i^{\mathrm{ads}})
               - q_i(T_{\mathrm{des}}, p_i^{\mathrm{des}})\tag{7}
\]


donde las presiones parciales de desorción se aproximan como


<a id="eq:des_partial"></a>

\[
p_i^{\mathrm{des}} = y_i^{\mathrm{feed}}\, P_{\mathrm{des}}\tag{8}
\]


Esto supone que las fracciones molares de la alimentación no cambian durante la regeneración, lo que es una aproximación más exacta para sistemas diluidos y para procesos PSA en los que la despresurización es rápida.

##### Modo de equilibrio (simplificado) {#sec:equilibrium_mode}

En el modo de equilibrio, el modelo convierte la capacidad de trabajo del ciclo en un flujo molar equivalente en estado estacionario de las especies adsorbidas, con el tiempo de ciclo $t_{\mathrm{cyc}}$ (s) como base de tiempo:


<a id="eq:ads_flow"></a>

\[
\dot{n}_{i}^{\mathrm{ads}} = \frac{\Delta q_i\, M_{\mathrm{ads}}}
                                       {t_{\mathrm{cyc}}}\tag{9}
\]


donde $M_{\mathrm{ads}}$ (kg) es la masa total de adsorbente.

El flujo de refinado antes de la corrección por purga es


<a id="eq:raff_gross"></a>

\[
\dot{n}_{i}^{\mathrm{raff,0}} = \dot{n}_{i}^{\mathrm{feed}}
                                  - \dot{n}_{i}^{\mathrm{ads}}\tag{10}
\]


Una fracción $\phi_{\mathrm{purge}}$ del refinado neto se recircula como gas de purga para ayudar a la regeneración. Los flujos finales de refinado y de desorbato son


<a id="eq:raff_net"></a><a id="eq:des_flow"></a>

\[
\begin{align}
    \dot{n}_{i}^{\mathrm{raff}} &= \dot{n}_{i}^{\mathrm{raff,0}}
                                 \left(1 - \phi_{\mathrm{purge}}\right)
    \tag{11}\\[4pt]
    \dot{n}_{i}^{\mathrm{des}}  &= \dot{n}_{i}^{\mathrm{ads}}
                                 + \phi_{\mathrm{purge}}\,
                                   \dot{n}_{i}^{\mathrm{raff,0}}
    \tag{12}
\end{align}
\]


Se aplica una restricción física para que el flujo adsorbido no pueda superar el flujo de alimentación ($\dot{n}_{i}^{\mathrm{ads}} \le \dot{n}_{i}^{\mathrm{feed}}$).

##### Modo Ciclo PSA {#sec:psa_mode}

El modo Ciclo PSA (*PSA Cycle*) simula un **ciclo de Skarstrom** simplificado de cuatro pasos que opera en equilibrio local (aproximación de frente abrupto). Los cuatro pasos y sus balances de masa se describen a continuación. Todas las cantidades molares se refieren a un solo lecho; los flujos promediados en el ciclo se obtienen al dividir por $t_{\mathrm{cyc}}$.

El tiempo de ciclo se divide de la siguiente manera. Sea $f_{\mathrm{press}}$ la fracción del ciclo asignada a la presurización; el tiempo restante se reparte por igual entre adsorción/alimentación y despresurización+purga:


\[
\begin{align*}
    t_{\mathrm{press}} &= f_{\mathrm{press}}\, t_{\mathrm{cyc}} \\
    t_{\mathrm{feed}}  &= \tfrac{1}{2}(1 - f_{\mathrm{press}})\, t_{\mathrm{cyc}} \\
    t_{\mathrm{blow}}  &= t_{\mathrm{purge}}
                        = \tfrac{1}{4}(1 - f_{\mathrm{press}})\, t_{\mathrm{cyc}}
\end{align*}
\]


###### Paso 1 – Presurización {#paso-1-presurización}

El lecho se presuriza de $P_{\mathrm{des}}$ a $P_{\mathrm{ads}}$ con gas de refinado (del extremo de producto). Los moles totales consumidos son


<a id="eq:pressurisation"></a>

\[
\Delta n_{\mathrm{press}}
        = \underbrace{\frac{V_{\mathrm{void}}(P_{\mathrm{ads}}-P_{\mathrm{des}})}{Z\,R\,T_{\mathrm{ads}}}}_{\text{void filling}}
        + \underbrace{f_{\mathrm{press}} \sum_i \Delta q_i\, M_{\mathrm{ads}}}_{\text{adsorbent loading}}\tag{13}
\]


donde $Z$ es el factor de compresibilidad del gas en las condiciones de adsorción, obtenido a partir de la densidad molar del paquete de propiedades: $Z = P_{\mathrm{ads}} / (\rho_{\mathrm{mol}}\, R\, T_{\mathrm{ads}})$. donde $V_{\mathrm{void}} = V_{\mathrm{bed}}\,\varepsilon$ es el volumen vacío del lecho (m$^3$) y $\varepsilon$ es la fracción de vacío. El volumen del lecho es


<a id="eq:bed_volume"></a>

\[
V_{\mathrm{bed}} = \frac{M_{\mathrm{ads}}}{\rho_{\mathrm{bulk}}(1-\varepsilon)}\tag{14}
\]


Durante este paso no se extrae producto.

###### Paso 2 – Alimentación / adsorción {#paso-2-alimentación-adsorción}

El gas de alimentación entra en el lecho a $P_{\mathrm{ads}}$. El componente pesado (más adsorbido) carga el adsorbente y el producto ligero sale como refinado. Moles adsorbidos por componente durante este paso:


<a id="eq:adsorption_step"></a>

\[
\Delta n_{i}^{\mathrm{feed}} = \frac{1-f_{\mathrm{press}}}{2}
                                   \Delta q_i\, M_{\mathrm{ads}}\tag{15}
\]


El refinado por componente de este paso es


<a id="eq:raff_step"></a>

\[
\Delta n_{i}^{\mathrm{raff}} = \max\!\left(0,\;
        \dot{n}_{i}^{\mathrm{feed}}\, t_{\mathrm{feed}}
        - \Delta n_{i}^{\mathrm{feed}}\right)\tag{16}
\]


###### Paso 3 – Despresurización {#paso-3-despresurización}

La presión cae de $P_{\mathrm{ads}}$ a $P_{\mathrm{des}}$ en cocorriente. El gas liberado comprende el gas del espacio vacío y el adsorbato desorbido. La mitad de la capacidad de trabajo se atribuye a este paso:


<a id="eq:blowdown_void"></a><a id="eq:blowdown_des"></a>

\[
\begin{align}
    \Delta n_{\mathrm{void}}^{\mathrm{blow}}
        &= \frac{V_{\mathrm{void}}(P_{\mathrm{ads}}-P_{\mathrm{des}})}{Z\,R\,T_{\mathrm{des}}}
    \tag{17}\\[4pt]
    \Delta n_{i}^{\mathrm{des,blow}}
        &= \tfrac{1}{2}\,\Delta q_i\, M_{\mathrm{ads}}
    \tag{18}
\end{align}
\]


El efluente de la despresurización se suma a la corriente de desorbato.

###### Paso 4 – Purga {#paso-4-purga}

Una fracción $\phi_{\mathrm{purge}}$ del flujo neto de refinado se envía en contracorriente a través del lecho a $P_{\mathrm{des}}$ para arrastrar el adsorbato residual. La mitad restante de la capacidad de trabajo se desorbe durante este paso. El gas de salida de la purga (gas de purga $+$ gas desorbido) forma parte de la corriente de desorbato.

###### Balance de masa promediado en el ciclo

Los flujos molares promediados en el ciclo (mol s$^{-1}$) que se devuelven a las corrientes de DWSIM son:


<a id="eq:des_avg"></a><a id="eq:raff_avg"></a>

\[
\begin{align}
    \dot{n}_{i}^{\mathrm{des}} &=
        \frac{\Delta n_{i}^{\mathrm{blow}} + \Delta n_{i}^{\mathrm{purge,out}}}
             {t_{\mathrm{cyc}}}
    \tag{19}\\[4pt]
    \dot{n}_{i}^{\mathrm{raff}} &=
        \max\!\left(0,\;\frac{\Delta n_{i}^{\mathrm{raff}}}{t_{\mathrm{cyc}}}
        - \frac{\Delta n_{\mathrm{press}}}{t_{\mathrm{cyc}}}\,y_i
        - \phi_{\mathrm{purge}}\,\dot{n}_{i}^{\mathrm{raff}}\right)
    \tag{20}
\end{align}
\]


donde la penalización por presurización se distribuye a la corriente de refinado en proporción a las fracciones molares de la alimentación.

##### Indicadores de desempeño de la separación

El modelo informa los siguientes indicadores clave de desempeño para el componente más adsorbido (componente *clave*) $k$:



<a id="eq:recovery"></a><a id="eq:purity_des"></a><a id="eq:purity_raff"></a>

\[
\begin{align}
    \text{Recovery} &= \frac{\dot{n}_k^{\mathrm{des}}}
                            {\dot{n}_k^{\mathrm{feed}}}
    \tag{21}\\[6pt]
    \text{Purity (desorbate)} &= \frac{\dot{n}_k^{\mathrm{des}}}
                                      {\displaystyle\sum_i \dot{n}_i^{\mathrm{des}}}
    \tag{22}\\[6pt]
    \text{Purity (raffinate)} &= \frac{\dot{n}_k^{\mathrm{raff}}}
                                      {\displaystyle\sum_i \dot{n}_i^{\mathrm{raff}}}
    \tag{23}
\end{align}
\]


##### Caída de presión (ecuación de Ergun) {#sec:pressure_drop}

Cuando se especifican los parámetros de geometría del lecho (diámetro del recipiente, longitud del lecho, diámetro de partícula, esfericidad de partícula), el modelo calcula la caída de presión a través del lecho empacado con la **ecuación de Ergun** :


<a id="eq:ergun"></a>

\[
\frac{\Delta P}{L}
    = \frac{150\,\mu\,u\,(1-\varepsilon)^2}
           {\varphi^2\,d_p^2\,\varepsilon^3}
    + \frac{1.75\,\rho\,u^2\,(1-\varepsilon)}
           {\varphi\,d_p\,\varepsilon^3}\tag{24}
\]


donde $L$ (m) es la longitud del lecho, $\mu$ (Pa s) es la viscosidad dinámica del gas, $u$ (m s$^{-1}$) es la velocidad superficial del gas, $\varepsilon$ es la fracción de vacío del lecho, $\varphi$ es la esfericidad de partícula, $d_p$ (m) es el diámetro medio de partícula y $\rho$ (kg m$^{-3}$) es la densidad del gas.

El primer término representa las pérdidas viscosas (Blake–Kozeny) y el segundo término representa las pérdidas inerciales (Burke–Plummer). La caída de presión total es


<a id="eq:dp_total"></a>

\[
\Delta P = \frac{\Delta P}{L}\, L\tag{25}
\]


La velocidad superficial se calcula *por lecho* a partir del flujo total de alimentación dividido por el número de lechos en paralelo $N_{\mathrm{beds}}$:


<a id="eq:superficial_vel"></a>

\[
u = \frac{Q_{\mathrm{vol}}}{A_{\mathrm{cross}}}
    \;,\qquad
    Q_{\mathrm{vol}} = \frac{\dot{m}_{\mathrm{total}}}
                            {\rho\, N_{\mathrm{beds}}}
    \;,\qquad
    A_{\mathrm{cross}} = \frac{\pi}{4}\,D^2\tag{26}
\]


donde $D$ (m) es el diámetro del recipiente, $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) es el flujo másico total y $\rho$ (kg m$^{-3}$) es la densidad del gas obtenida del paquete de propiedades (fase vapor).

La presión de salida (refinado) se fija en $P_{\mathrm{raff}} = P_{\mathrm{ads}} - \Delta P$, con un valor mínimo de 1 kPa. Si algún parámetro de geometría es cero o no está definido, la caída de presión se toma como cero y la presión de salida es igual a la presión de entrada.

###### Parámetros de geometría del lecho







| **Parámetro**            | **Símbolo** | **Unidad SI** | **Predeterminado** |
|:-------------------------|:------------|:--------------|:-------------------|
| Diámetro del recipiente  | $D$       | m             | 1.0                |
| Longitud del lecho       | $L$       | m             | 3.0                |
| Diámetro de partícula    | $d_p$     | m             | 0.002              |
| Esfericidad de partícula | $\varphi$ | –             | 1.0                |



##### Estimación del calor de adsorción

Se calcula una carga térmica aproximada asociada a la adsorción a partir de los calores isostéricos y de los flujos adsorbidos promediados en el ciclo:


<a id="eq:heat_ads"></a>

\[
\dot{Q}_{\mathrm{ads}} = \sum_i \dot{n}_i^{\mathrm{ads}}\,\Delta H_i\tag{27}
\]


Esta estimación no tiene en cuenta el calor sensible necesario para calentar el lecho durante la regeneración TSA. Para balances de energía rigurosos, se recomienda un modelo dinámico detallado.

Con oscilación de temperatura, el refinado toma este calor: su entalpía es la entalpía de la alimentación más $\dot{Q}_{\mathrm{ads}}$, y el calor de regeneración viene del exterior. Con oscilación de presión, la adsorción y la desorción ocurren a la misma temperatura, de modo que a lo largo de un ciclo la desorción vuelve a tomar el calor del lecho, y tanto el refinado como el desorbato salen a la temperatura de adsorción.

##### Parámetros del modelo {#sec:parameters}

###### Parámetros del lecho







| **Parámetro** | **Símbolo** | **Unidad SI** | **Predeterminado** |
|:---|:---|:---|:---|
| Masa de adsorbente | $M_{\mathrm{ads}}$ | kg | 1000 |
| Fracción de vacío | $\varepsilon$ | – | 0.40 |
| Densidad aparente | $\rho_{\mathrm{bulk}}$ | kg m$^{-3}$ | 700 |
| Número de lechos | $N_{\mathrm{beds}}$ | – | 2 |



###### Parámetros del ciclo







| **Parámetro** | **Símbolo** | **Unidad** | **Predeterminado** |
|:---|:---|:---|:---|
| Tiempo de ciclo | $t_{\mathrm{cyc}}$ | s | 600 |
| Fracción de purga | $\phi_{\mathrm{purge}}$ | – | 0.10 |
| Fracción de tiempo de presurización | $f_{\mathrm{press}}$ | – | 0.10 |
| Presión de adsorción | $P_{\mathrm{ads}}$ | Pa | (de la corriente de alimentación) |
| Presión de desorción | $P_{\mathrm{des}}$ | Pa | 20 000 |
| Temperatura de adsorción | $T_{\mathrm{ads}}$ | K | (de la corriente de alimentación) |
| Temperatura de desorción | $T_{\mathrm{des}}$ | K | 423.15 |



###### Parámetros de la isoterma (por componente)







| **Parámetro** | **Símbolo** | **Modelo aplicable** | **Unidad** |  |
|:---|:---|:---|:---|:---|
| Capacidad de saturación (sitio 1) | $q_{\mathrm{sat}1}$ | SSL, DSL | mol kg$^{-1}$ |  |
| Afinidad preexp. (sitio 1) | $b_{0,1}$ | SSL, DSL | Pa$^{-1}$ |  |
| Calor isostérico (sitio 1) | $\Delta H_1$ | SSL, DSL | J mol$^{-1}$ |  |
| Capacidad de saturación (sitio 2) | $q_{\mathrm{sat}2}$ | solo DSL | mol kg$^{-1}$ |  |
| Afinidad preexp. (sitio 2) | $b_{0,2}$ | solo DSL | Pa$^{-1}$ |  |
| Calor isostérico (sitio 2) | $\Delta H_2$ | solo DSL | J mol$^{-1}$ |  |
| Prefactor de Freundlich | $K$ | Freundlich | mol kg$^{-1}$ Pa$^{-1/n}$ |  |
| Exponente de Freundlich | $n$ | Freundlich | – |  |



##### Valores predefinidos de zeolitas incluidos

Se proporcionan parámetros indicativos de Langmuir y DSL para sistemas zeolita–gas comunes como valores predefinidos de partida. Estos valores provienen de la literatura publicada y deben reemplazarse por datos experimentales antes de realizar cálculos de ingeniería.







| **Valor predefinido** | **Tamaño de poro** | **Separación objetivo** |
|:---|:---|:---|
| Zeolita 3A | $\approx 3$ Å | Eliminación de agua (hidrocarburos insaturados) |
| Zeolita 4A | $\approx 4$ Å | Secado general, eliminación de CO$_2$ |
| Zeolita 5A | $\approx 5$ Å | Separación de aire O$_2$/N$_2$ |
| Zeolita 13X | $\approx 10$ Å | Mejoramiento de biogás CO$_2$/CH$_4$ |



##### Supuestos y limitaciones

1.  **Equilibrio local**: el modelo supone un equilibrio instantáneo entre la fase gaseosa y la fase adsorbida (velocidad de transferencia de masa infinita). Las columnas reales presentan zonas de transferencia de masa dispersivas; el resultado simplificado representa el mejor desempeño alcanzable para un conjunto dado de datos de equilibrio.

2.  **Promedio del ciclo en estado estacionario**: el modo Ciclo PSA (*PSA Cycle*) convierte un proceso cíclico en flujos equivalentes en estado estacionario. Los perfiles de concentración instantáneos dentro de un ciclo no se resuelven.

3.  **Gas real en el espacio vacío**: el inventario del espacio vacío usa el factor de compresibilidad $Z$ obtenido de la densidad molar del paquete de propiedades en las condiciones de adsorción. El mismo $Z$ se aplica en las condiciones de desorción como aproximación.

4.  **Composición de desorción simplificada**: las presiones parciales de desorción se aproximan con las fracciones molares de la alimentación ([8](#eq:des_partial)). En realidad, el desorbato se enriquece en el componente pesado; un tratamiento más riguroso requiere resolver el balance de materia de la columna de forma iterativa.

5.  **Operación isotérmica**: en los cálculos PSA la temperatura del lecho se mantiene constante. Los efectos térmicos de la adsorción y la desorción no se reintroducen en el balance de energía; se informan por separado como $\dot{Q}_{\mathrm{ads}}$ ([27](#eq:heat_ads)).

6.  **Caída de presión de Ergun**: la caída de presión se estima con la ecuación de Ergun ([24](#eq:ergun)) a partir de la densidad y la viscosidad del gas del paquete de propiedades. El cálculo supone un flujo de gas uniforme, isotérmico y monofásico a través de un lecho empacado homogéneo.

##### Procedimiento de solución numérica

1.  Resolver las condiciones de la corriente de alimentación: $T$, $P$, $\{y_i\}$, $\dot{n}_{\mathrm{total}}$.

2.  Sincronizar la lista de datos de isotermas de los componentes con la lista de compuestos de la corriente de alimentación.

3.  Calcular las presiones parciales $p_i = y_i P_{\mathrm{ads}}$.

4.  Evaluar las cargas de equilibrio en las condiciones de adsorción $q_i^{\mathrm{ads}}$ con la isoterma seleccionada ([3](#eq:langmuir_multi), [5](#eq:DSL_multi) o [6](#eq:freundlich)).

5.  Evaluar las cargas de equilibrio en las condiciones de desorción $q_i^{\mathrm{des}}$.

6.  Calcular las capacidades de trabajo $\Delta q_i$ ([7](#eq:working_capacity)).

7.  Obtener la densidad molar del gas $\rho_{\mathrm{mol}}$ a partir de la densidad de la fase vapor del paquete de propiedades y de los flujos másico y molar de la alimentación. Obtener $Z = P/({\rho_{\mathrm{mol}}\,R\,T})$ para los cálculos del espacio vacío.

8.  *Modo de equilibrio:* aplicar [9](#eq:ads_flow)–[12](#eq:des_flow).\
    *Modo Ciclo PSA* (*PSA Cycle*): ejecutar los cuatro pasos de Skarstrom y calcular los flujos promediados en el ciclo ([13](#eq:pressurisation)–[20](#eq:raff_avg)).

9.  Calcular la caída de presión del lecho con la ecuación de Ergun ([24](#eq:ergun)) si se especifican los parámetros de geometría.

10. Fijar las temperaturas, presiones y flujos molares de las corrientes de salida. La presión del refinado se reduce en $\Delta P$.

11. Calcular los indicadores de desempeño de la separación ([21](#eq:recovery)–[23](#eq:purity_raff)) y la estimación del calor de adsorción ([27](#eq:heat_ads)).

No se requiere iteración en ninguno de los dos modos; el cálculo es explícito dados los parámetros de la isoterma y las condiciones de operación.

##### Flujo de trabajo típico

1.  Agregue el bloque *Adsorbedor de zeolita* (*Zeolite Adsorber*) al diagrama de flujo y conecte las corrientes de materia de alimentación, refinado y desorbato.

2.  Especifique el modo de operación (*Equilibrio* (*Equilibrium*) o *Ciclo PSA* (*PSA Cycle*)) y el modelo de isoterma en la pestaña **Parámetros** (*Parameters*).

3.  Seleccione un valor predefinido de zeolita o introduzca parámetros de isoterma personalizados en la pestaña **Parámetros de la isoterma** (*Isotherm Parameters*). Si hay una corriente de alimentación conectada, la tabla de componentes se completa automáticamente.

4.  Fije la presión de adsorción (tomada de la corriente de alimentación) y las condiciones de desorción ($P_{\mathrm{des}}$, $T_{\mathrm{des}}$).

5.  Para el modo PSA, ajuste el tiempo de ciclo, la fracción de purga y la fracción de tiempo de presurización.

6.  Ejecute la simulación y revise la pestaña **Resultados** (*Results*) para ver los resúmenes de las corrientes, las cargas por componente y los indicadores de desempeño de la separación.

#### Adsorbedor de mercurio de lecho de cobre

##### Descripción general

El **Adsorbedor de mercurio de lecho de cobre** (*Copper Bed Mercury Adsorber*) modela un recipiente de guarda de lecho fijo que se usa para eliminar el mercurio elemental ($\ce{Hg^0}$) de corrientes de proceso de gas natural, LGN y GNL. La unidad representa un lecho de sorbente de un solo paso y no regenerable basado en sulfuro de cobre (CuS/Al$_2$O$_3$), cobre metálico sobre carbón activado (Cu/C) o carbón activado impregnado con azufre (SIAC).

El mercurio se encuentra en el gas natural en concentraciones traza (típicamente 0.001–10,000 μg/Nm$^3$) y debe eliminarse para proteger los intercambiadores de calor de aluminio, los lechos de catalizador y los equipos aguas abajo, así como para cumplir con las especificaciones de calidad del producto . El mecanismo principal de eliminación es la quimisorción irreversible:


<a id="eq:hg_cus"></a><a id="eq:hg_amal"></a>

\[
\begin{align}
    \ce{Hg^0 + CuS &-> HgS + Cu}      \tag{28}\\
    \ce{Hg^0 + Cu  &-> Cu\text{--}Hg} \quad \text{(amalgam)} \tag{29}
\end{align}
\]


Como la reacción es esencialmente irreversible, no se practica la regeneración; el lecho se reemplaza cuando se agota la capacidad de mercurio.

Hay dos modos de cálculo disponibles:

- **Modo basado en la capacidad**: un modelo de dimensionamiento simplificado que usa la capacidad máxima de mercurio indicada por el proveedor $q_{\max}$ para calcular la vida útil del lecho a una concentración de entrada y un caudal de gas dados. Se supone una eliminación completa (concentración de salida igual a la especificación de ruptura) hasta que se agota la capacidad.

- **Modo Wheeler-Jonas**: un modelo riguroso de ruptura basado en la ecuación de Wheeler-Jonas , combinada con una isoterma de adsorción de Langmuir o de Freundlich. El modelo predice la concentración de Hg a la salida, variable en el tiempo, en función de la edad del lecho, las condiciones de entrada y la cinética de transferencia de masa.

##### Topología de las corrientes

La operación unitaria tiene los siguientes puertos de conexión:







| **Puerto**      | **Dirección**     | **Descripción**                      |
|:----------------|:------------------|:-------------------------------------|
| Feed Gas In     | Entrada (materia) | Gas crudo con trazas de mercurio     |
| Treated Gas Out | Salida (materia)  | Gas limpio con menor contenido de Hg |



No se proporciona una segunda salida porque el sorbente es un consumible; el lecho agotado se retira de servicio en lugar de regenerarse.

El mercurio se identifica en la corriente de alimentación mediante el nombre de compuesto configurable (predeterminado: `Mercury`). Si ese compuesto no está en la lista de componentes, el usuario puede especificar directamente la concentración de Hg de entrada en μg/Nm$^3$.

##### Concentraciones de mercurio y conversiones de unidades {#sec:hg_units}

Las concentraciones de mercurio en el gas natural se informan con mayor frecuencia en *condiciones normales* (0 °C, 101 325 Pa) en unidades de μg/Nm$^3$. El modelo usa internamente condiciones *reales* ($T$, $P$ de operación) y las convierte para la presentación.

###### De fracción molar a concentración real

La concentración másica de mercurio en las condiciones de operación es


<a id="eq:c_act"></a>

\[
C_{\mathrm{act}} \; [\mu\text{g/m}^3]
    = y_{\mathrm{Hg}}\, \rho_{\mathrm{mol}}\, M_{\mathrm{Hg}} \times 10^6\tag{30}
\]


donde $y_{\mathrm{Hg}}$ es la fracción molar de mercurio, $\rho_{\mathrm{mol}}$ (mol m$^{-3}$) es la densidad molar del gas del paquete de propiedades y $M_{\mathrm{Hg}} = 200.59$ g mol$^{-1}$. La densidad molar se calcula como $\rho_{\mathrm{mol}} = \dot{n}_{\mathrm{total}} / Q$, donde $Q$ es el flujo volumétrico real obtenido del flujo másico y de la densidad del paquete de propiedades.

###### De condiciones reales a condiciones normales



<a id="eq:c_norm"></a>

\[
C_{\mathrm{Nm}^3} \; [\mu\text{g/Nm}^3]
    = C_{\mathrm{act}} \cdot \frac{\rho_{\mathrm{mol}}^{\mathrm{NTP}}}
                                   {\rho_{\mathrm{mol}}}\tag{31}
\]


donde $\rho_{\mathrm{mol}}^{\mathrm{NTP}} = P_{\mathrm{NTP}}/(R\,T_{\mathrm{NTP}})
\approx 44.6$ mol m$^{-3}$ es la densidad molar de gas ideal en condiciones normales ($T_{\mathrm{NTP}} = 273.15$ K, $P_{\mathrm{NTP}} = 101{,}325$ Pa). La conversión inversa se usa para llevar las concentraciones de entrada especificadas por el usuario (dadas en condiciones normales) a condiciones reales para el balance de masa.

##### Modelos de isotermas {#sec:hg_isotherms}

Ambos modelos de isoterma usan la presión parcial de Hg $p_{\mathrm{Hg}} = y_{\mathrm{Hg}}\,P$ como variable independiente. Las cargas se expresan en mol kg$^{-1}$ y se convierten a mg Hg g$^{-1}$ para la presentación mediante


<a id="eq:loading_conv"></a>

\[
q \; [\text{mg Hg/g}] = q \; [\text{mol/kg}] \times M_{\mathrm{Hg}} \; [\text{g/mol}]\tag{32}
\]


###### Isoterma de Langmuir

El modelo de Langmuir de un solo sitio con constante de afinidad dependiente de la temperatura es


<a id="eq:langmuir_hg"></a>

\[
q = \frac{q_{\mathrm{sat}}\, b(T)\, p_{\mathrm{Hg}}}
             {1 + b(T)\, p_{\mathrm{Hg}}}\tag{33}
\]


donde $q_{\mathrm{sat}}$ (mol kg$^{-1}$) es la capacidad de saturación y la constante de afinidad dependiente de la temperatura sigue una relación de van’t Hoff:


<a id="eq:vanthoff_hg"></a>

\[
b(T) = b_0 \exp\!\left(\frac{\Delta H}{R T}\right)\tag{34}
\]


Aquí $b_0$ (Pa$^{-1}$) es el factor preexponencial y $\Delta H > 0$ (J mol$^{-1}$) es el calor isostérico de quimisorción (convención de signos: positivo para exotérmico). Para la quimisorción en sulfuro de cobre, $\Delta H$ está típicamente en el intervalo 50,000–80,000 J mol$^{-1}$, lo que refleja un enlace Hg–azufre muy fuerte.

A las concentraciones traza que se encuentran en el gas natural ($p_{\mathrm{Hg}} \ll
1/b(T)$), la isoterma de Langmuir se aproxima al comportamiento de la ley de Henry:


<a id="eq:henry_limit"></a>

\[
q \approx q_{\mathrm{sat}}\, b(T)\, p_{\mathrm{Hg}}
    \qquad (b\,p_{\mathrm{Hg}} \ll 1)\tag{35}
\]


Por el contrario, a concentraciones elevadas o con sorbentes fuertemente quimisorbentes ($b\,p_{\mathrm{Hg}} \gg 1$), la carga se aproxima a $q_{\mathrm{sat}}$, lo que indica que el sorbente opera en saturación o cerca de ella.

###### Isoterma de Freundlich

El modelo empírico de Freundlich es


<a id="eq:freundlich_hg"></a>

\[
q = K_F\, p_{\mathrm{Hg}}^{1/n_F}\tag{36}
\]


donde $K_F$ (mol kg$^{-1}$ Pa$^{-1/n_F}$) es el prefactor y $n_F > 0$ es el índice de heterogeneidad. Para la quimisorción a concentraciones traza, $n_F > 1$ da una isoterma favorable (cóncava). La implementación actual trata $K_F$ y $n_F$ como independientes de la temperatura; los usuarios deben proporcionar valores medidos a la temperatura de operación de diseño.

##### Modo basado en la capacidad {#sec:capacity_mode}

En este modo simplificado, el sorbente se caracteriza únicamente por su *capacidad de trabajo máxima* $q_{\max}$ (mg Hg g$^{-1}$), que se obtiene típicamente de la hoja de datos del proveedor del sorbente o de ensayos acelerados de laboratorio.

La capacidad total de almacenamiento de mercurio del lecho es


<a id="eq:total_cap"></a>

\[
\hat{N} = q_{\max} \; [\text{mg/g}] \times W_s \; [\text{kg}] \times 10^3
    \; [\text{g/kg}]  \quad [\text{mg Hg}]\tag{37}
\]


El flujo volumétrico real de gas en las condiciones de operación es


<a id="eq:vol_flow"></a>

\[
Q = \frac{\dot{m}_{\mathrm{total}}}{\rho}\tag{38}
\]


donde $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) es el flujo másico total de alimentación y $\rho$ (kg m$^{-3}$) es la densidad del gas del paquete de propiedades.

La vida útil del lecho (tiempo desde el arranque hasta la ruptura) es


<a id="eq:lifetime_cap"></a>

\[
t_b = \frac{\hat{N} \; [\text{mg Hg}] \times 10^3 \; [\mu\text{g/mg}]}
               {C_{\mathrm{in}} \; [\mu\text{g/m}^3] \times Q \; [\text{m}^3/\text{s}]}
         = \frac{q_{\max}\, W_s \times 10^6}
               {C_{\mathrm{in}}\, Q}\tag{39}
\]


La concentración de salida se fija igual a la especificación de ruptura $C_b$ (que corresponde a un promedio entre lecho nuevo y ruptura), lo que representa el límite de diseño de un lecho de guarda en servicio.

##### Modelo de ruptura de Wheeler-Jonas {#sec:wheeler_jonas}

La ecuación de Wheeler-Jonas proporciona una estimación en forma cerrada del tiempo de ruptura de un adsorbedor de lecho fijo con cinética de transferencia de masa de primer orden y una isoterma favorable (cóncava). Se usa ampliamente para dimensionar sistemas de sorbentes en fase gas, incluidos los lechos de guarda de mercurio en servicio de gas natural .

###### Tiempo estequiométrico de ruptura

El tiempo estequiométrico de ruptura corresponde al frente de transferencia de masa ideal (infinitamente abrupto) y es igual al cociente entre la capacidad total del lecho y el flujo másico de Hg alimentado:


<a id="eq:t_stoich"></a>

\[
t_s = \frac{q_e \; [\text{mg/g}] \times W_s \; [\text{kg}] \times 10^6}
               {C_{\mathrm{in}} \; [\mu\text{g/m}^3] \times Q \; [\text{m}^3/\text{s}]}\tag{40}
\]


donde $q_e$ es la carga de equilibrio a la concentración de entrada, obtenida de la Ec. [33](#eq:langmuir_hg) o de la Ec. [36](#eq:freundlich_hg) y convertida con la Ec. [32](#eq:loading_conv). El factor $10^6$ convierte kg mg/g $\to$ μg de forma coherente con $C_{\mathrm{in}}$ expresada en μg/m$^3$.

###### Tiempo de ruptura de Wheeler-Jonas

La zona de transferencia de masa (MTZ) desplaza la curva de ruptura respecto al frente estequiométrico. El tiempo de ruptura corregido de Wheeler-Jonas es


<a id="eq:wj_time"></a>

\[
t_b = t_s - \frac{1}{k_v} \ln\!\left(\frac{C_{\mathrm{in}}}{C_b} - 1\right)\tag{41}
\]


donde $k_v$ (s$^{-1}$) es el coeficiente volumétrico global de transferencia de masa de primer orden y $C_b$ (μg/m$^3$) es la concentración de ruptura (especificación de salida en condiciones reales).

El segundo término de la Ec. [41](#eq:wj_time) es la corrección por transferencia de masa $\delta t = k_v^{-1} \ln(C_{\mathrm{in}}/C_b - 1)$, que es negativa cuando $C_b < C_{\mathrm{in}}/2$ (típico de especificaciones estrictas), lo que significa que los lechos reales alcanzan la ruptura *antes* que la predicción estequiométrica. Las ecuaciones [40](#eq:t_stoich) y [41](#eq:wj_time) son válidas siempre que $C_b < C_{\mathrm{in}}$.

###### Perfil de concentración de ruptura

En cualquier tiempo de servicio transcurrido $t$ (s), la concentración de salida viene dada por la curva de ruptura logística (en forma de S)


<a id="eq:wj_profile"></a>

\[
C_{\mathrm{out}}(t) = \frac{C_{\mathrm{in}}}
                              {1 + \exp\!\left[k_v \left(t_b - t\right)\right]}\tag{42}
\]


Esta expresión reproduce el comportamiento esperado: $C_{\mathrm{out}} \to 0$ para $t \ll t_b$ (lecho nuevo) y $C_{\mathrm{out}} \to C_{\mathrm{in}}$ para $t \gg t_b$ (lecho agotado). La pendiente de la curva en S está controlada por $k_v$; cuando $k_v \to \infty$, el perfil se aproxima al límite de frente abrupto.

###### Fracción de saturación del lecho

La fracción de la capacidad del lecho consumida a la edad $t$ se aproxima como


<a id="eq:saturation"></a>

\[
f_{\mathrm{sat}} = \min\!\left(1,\; \frac{t}{t_b}\right)\tag{43}
\]


que se informa con fines de seguimiento y se usa para fijar la propiedad de salida *Saturación del lecho* (*Bed Saturation*).

##### Balance de masa de mercurio {#sec:hg_balance}

El flujo molar de mercurio eliminado se calcula a partir de la diferencia de concentración real y del flujo volumétrico de gas:


<a id="eq:hg_removed_mass"></a><a id="eq:hg_removed_mol"></a>

\[
\begin{align}
    \dot{m}_{\mathrm{Hg}}^{\mathrm{removed}} \; [\mu\text{g/s}]
        &= \left(C_{\mathrm{in}} - C_{\mathrm{out}}\right) \times Q
    \tag{44}\\[6pt]
    \dot{n}_{\mathrm{Hg}}^{\mathrm{removed}} \; [\text{mol/s}]
        &= \frac{\dot{m}_{\mathrm{Hg}}^{\mathrm{removed}}}{M_{\mathrm{Hg}} \times 10^6}
    \tag{45}
\end{align}
\]


donde el factor $10^6$ convierte μg mol$^{-1}$ a g mol$^{-1}$. El flujo molar de mercurio a la salida es


<a id="eq:hg_out"></a>

\[
\dot{n}_{\mathrm{Hg}}^{\mathrm{out}} =
        \max\!\left(0,\; \dot{n}_{\mathrm{Hg}}^{\mathrm{feed}}
        - \dot{n}_{\mathrm{Hg}}^{\mathrm{removed}}\right)\tag{46}
\]


Todos los demás componentes atraviesan el lecho sin cambios.

###### Eficiencia de eliminación



<a id="eq:removal_eff"></a>

\[
\eta = \frac{C_{\mathrm{in}} - C_{\mathrm{out}}}{C_{\mathrm{in}}}\tag{47}
\]


##### Caída de presión (ecuación de Ergun) {#sec:hg_pressure_drop}

Cuando se especifican los parámetros de geometría del lecho (diámetro del recipiente, longitud del lecho, diámetro de partícula, esfericidad de partícula), la caída de presión a través del lecho empacado se calcula con la **ecuación de Ergun** :


<a id="eq:ergun_hg"></a>

\[
\frac{\Delta P}{L}
    = \frac{150\,\mu\,u\,(1-\varepsilon)^2}
           {\varphi^2\,d_p^2\,\varepsilon^3}
    + \frac{1.75\,\rho\,u^2\,(1-\varepsilon)}
           {\varphi\,d_p\,\varepsilon^3}\tag{48}
\]


donde $L$ (m) es la longitud del lecho, $\mu$ (Pa s) es la viscosidad dinámica del gas, $u$ (m s$^{-1}$) es la velocidad superficial del gas, $\varepsilon$ es la fracción de vacío del lecho, $\varphi$ es la esfericidad de partícula, $d_p$ (m) es el diámetro medio de partícula y $\rho$ (kg m$^{-3}$) es la densidad del gas.

El primer término corresponde a las pérdidas viscosas (Blake–Kozeny) y el segundo a las pérdidas inerciales (Burke–Plummer). La caída de presión total es $\Delta P = (\Delta P / L)\, L$.

La velocidad superficial se calcula a partir del flujo másico y de la densidad del gas obtenida del paquete de propiedades:


<a id="eq:vel_density_hg"></a>

\[
u = \frac{Q}{A}
    \;,\qquad
    Q = \frac{\dot{m}_{\mathrm{total}}}{\rho}
    \;,\qquad
    A = \frac{\pi}{4}\,D^2\tag{49}
\]


donde $D$ (m) es el diámetro del recipiente, $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) es el flujo másico total y $\rho$ (kg m$^{-3}$) es la densidad del gas del paquete de propiedades (fase vapor).

La presión de salida se fija en $P_{\mathrm{out}} = P_{\mathrm{in}} - \Delta P$, con un valor mínimo de 1 kPa. Si algún parámetro de geometría es cero o no está definido, la caída de presión es cero por defecto.

###### Parámetros de geometría del lecho







| **Parámetro**            | **Símbolo** | **Unidad SI** | **Predeterminado** |
|:-------------------------|:------------|:--------------|:-------------------|
| Diámetro del recipiente  | $D$       | m             | 1.0                |
| Longitud del lecho       | $L$       | m             | 3.0                |
| Diámetro de partícula    | $d_p$     | m             | 0.002              |
| Esfericidad de partícula | $\varphi$ | –             | 1.0                |



##### Valores predefinidos de sorbentes {#sec:hg_presets}

Se proporcionan parámetros representativos de tres tipos comunes de sorbente como valores predefinidos de partida. Los valores provienen de la literatura publicada y de hojas de datos comerciales de lechos de guarda. **Estos parámetros siempre deben reemplazarse por datos experimentales específicos del sitio antes de realizar cálculos de ingeniería.**







| **Valor predefinido** | **Mecanismo** | $q_{\max}$ \[mg/g\] | $k_v$ \[s$^{-1}$\] |
|:---|:---|:---|:---|
| CuS / Al$_2$O$_3$ | Hg + CuS $\to$ HgS + Cu | 100 | 0.002 |
| Cu / carbón activado | Amalgama + sulfuro | 200 | 0.003 |
| Carbón impregnado con azufre (*Sulphur-Impregnated Carbon*) | Hg + S $\to$ HgS | 150 | 0.003 |



Los parámetros de la isoterma de Langmuir de cada valor predefinido corresponden a un comportamiento cercano a la saturación en condiciones típicas de gas natural, lo que refleja el mecanismo de quimisorción esencialmente irreversible: $\Delta H \approx 55\text{--}60$ kJ/mol con valores de $b(T)$ muy grandes (el lecho opera en la región de meseta de la isoterma).

##### Parámetros del modelo {#sec:hg_parameters}

###### Parámetros del lecho







| **Parámetro**     | **Símbolo**     | **Unidad SI** | **Predeterminado** |
|:------------------|:----------------|:--------------|:-------------------|
| Masa de sorbente  | $W_s$         | kg            | 1000               |
| Densidad aparente | $\rho_b$      | kg m$^{-3}$ | 700                |
| Fracción de vacío | $\varepsilon$ | –             | 0.40               |



###### Parámetros del modo basado en la capacidad







| **Parámetro**        | **Símbolo**  | **Unidad** | **Predeterminado** |
|:---------------------|:-------------|:-----------|:-------------------|
| Capacidad máx. de Hg | $q_{\max}$ | mg Hg/g    | 100                |



###### Parámetros de la isoterma (modo Wheeler-Jonas)







| **Parámetro** | **Símbolo** | **Modelo** | **Unidad** | **Predeterminado** |
|:---|:---|:---|:---|:---|
| Capacidad de saturación | $q_{\mathrm{sat}}$ | Langmuir | mol kg$^{-1}$ | 0.5 |
| Constante de afinidad preexp.  | $b_0$ | Langmuir | Pa$^{-1}$ | $2\times 10^{-6}$ |
| Calor isostérico | $\Delta H$ | Langmuir | J mol$^{-1}$ | 60,000 |
| Prefactor de Freundlich | $K_F$ | Freundlich | mol kg$^{-1}$ Pa$^{-1/n_F}$ | 10 |
| Exponente de Freundlich | $n_F$ | Freundlich | – | 3 |



###### Parámetros de Wheeler-Jonas y parámetros operativos







| **Parámetro** | **Símbolo** | **Unidad** | **Predeterminado** |
|:---|:---|:---|:---|
| Coeficiente de transferencia de masa | $k_v$ | s$^{-1}$ | 0.002 |
| Edad del lecho | $t$ | h | 0 |
| Espec. de ruptura | $C_b$ | μg/Nm$^3$ | 1.0 |
| Concentración de Hg en la entrada$^\dagger$ | $C_{\mathrm{in}}$ | μg/Nm$^3$ | 100 |
| Temperatura de operación | $T$ | K | (de la corriente de alimentación) |



$^\dagger$Se usa solo cuando el compuesto Mercury no está en la corriente de alimentación; en caso contrario, la concentración se obtiene de la fracción molar mediante la Ec. [30](#eq:c_act).

##### Supuestos y limitaciones

1.  **Quimisorción irreversible**: el sorbente se modela como no regenerable. El modo basado en la capacidad supone que el sorbente es totalmente eficaz (eliminación del 100 %) hasta la ruptura; no se modelan la cinética de desactivación ni las reacciones competitivas.

2.  **Solo mercurio elemental**: solo se considera el Hg$^0$ elemental. Los compuestos organomercúricos (p. ej. dimetilmercurio) y las especies iónicas (Hg$^{2+}$) tienen un comportamiento de adsorción distinto y requieren un tratamiento aparte.

3.  **Equilibrio local en el modo Wheeler-Jonas**: el modelo supone que la dispersión axial y la resistencia de película externa se agrupan en el parámetro único $k_v$. Un análisis riguroso de la transferencia de masa (p. ej. modelos de fuerza impulsora lineal o de difusión en poros) está fuera del alcance de esta operación unitaria.

4.  **Caída de presión de Ergun**: la caída de presión se estima con la ecuación de Ergun ([48](#eq:ergun_hg)) a partir de la densidad y la viscosidad del gas del paquete de propiedades. El cálculo supone un flujo de gas uniforme, isotérmico y monofásico a través de un lecho empacado homogéneo.

5.  **Operación isotérmica**: la temperatura del gas de salida se fija igual al valor de entrada. El calor liberado por la quimisorción ($\Delta H \approx 50\text{--}80$ kJ/mol) no se reintroduce en el balance de energía; se refleja implícitamente en el flujo molar eliminado y en el parámetro de calor isostérico.

6.  **Propiedades de gas real**: todos los flujos volumétricos, las densidades del gas y las conversiones de concentración de mercurio usan la densidad molar del gas del paquete de propiedades, que tiene en cuenta los efectos de compresibilidad del gas real. Las magnitudes en condiciones normales (Nm$^3$) usan la densidad molar de gas ideal a NTP según la definición estándar.

7.  **Sin adsorción competitiva**: los parámetros de la isoterma describen solo la interacción Hg–sorbente. La adsorción competitiva de H$_2$S, COS o hidrocarburos pesados (que puede reducir la capacidad efectiva de Hg) no se modela.

8.  **Perfil de concentración uniforme**: la ecuación de Wheeler-Jonas supone una carga inicial de Hg uniforme en sentido axial. No resuelve el perfil espacial de concentración dentro del lecho.

##### Procedimiento de solución numérica

1.  Resolver las condiciones de la corriente de alimentación: $T$, $P$, $\{y_i\}$, $\dot{n}_{\mathrm{total}}$.

2.  Determinar la concentración de Hg de entrada $C_{\mathrm{in,act}}$ (μg/m$^3$) a partir de la fracción molar de la corriente (Ec. [30](#eq:c_act)) o a partir del valor especificado por el usuario, convertido con la inversa de la Ec. [31](#eq:c_norm).

3.  Calcular el flujo volumétrico real $Q$ a partir del flujo másico y de la densidad del paquete de propiedades (Ec. [38](#eq:vol_flow)), y obtener la densidad molar del gas $\rho_{\mathrm{mol}} = \dot{n}_{\mathrm{total}} / Q$.

4.  Convertir la especificación de ruptura $C_b$ de μg/Nm$^3$ a condiciones reales con la Ec. [31](#eq:c_norm).

5.  *Modo basado en la capacidad:*

    1.  Calcular la capacidad total del lecho $\hat{N}$ (Ec. [37](#eq:total_cap)).

    2.  Calcular la vida útil del lecho $t_b$ (Ec. [39](#eq:lifetime_cap)).

    3.  Fijar $C_{\mathrm{out}} = C_b$ (supuesto de diseño).

6.  *Modo Wheeler-Jonas:*

    1.  Calcular $p_{\mathrm{Hg}} = y_{\mathrm{Hg}} P$ y evaluar la carga de equilibrio $q_e$ con la isoterma seleccionada (Ecs. [33](#eq:langmuir_hg) o [36](#eq:freundlich_hg)).

    2.  Convertir $q_e$ a mg/g (Ec. [32](#eq:loading_conv)).

    3.  Calcular el tiempo estequiométrico de ruptura $t_s$ (Ec. [40](#eq:t_stoich)) y el tiempo de ruptura de Wheeler-Jonas $t_b$ (Ec. [41](#eq:wj_time)).

    4.  Calcular la concentración de salida a la edad del lecho especificada (Ec. [42](#eq:wj_profile)).

    5.  Calcular la fracción de saturación del lecho (Ec. [43](#eq:saturation)).

7.  Calcular la eficiencia de eliminación de Hg $\eta$ (Ec. [47](#eq:removal_eff)) y el flujo molar eliminado (Ecs. [44](#eq:hg_removed_mass) y [45](#eq:hg_removed_mol)).

8.  Calcular la caída de presión del lecho con la ecuación de Ergun ([48](#eq:ergun_hg)) si se especifican los parámetros de geometría.

9.  Fijar la corriente de salida: todos los componentes distintos del Hg sin cambios; flujo molar de mercurio fijado en $\dot{n}_{\mathrm{Hg}}^{\mathrm{out}}$ (Ec. [46](#eq:hg_out)); $T$ igual al valor de entrada; $P_{\mathrm{out}} = P_{\mathrm{in}} - \Delta P$.

El cálculo es explícito (no requiere iteración) en ambos modos.

##### Flujo de trabajo típico

1.  Agregue el bloque *Adsorbedor de Hg de lecho de cobre* (*Copper Bed Hg Adsorber*) al diagrama de flujo y conecte las corrientes de materia de alimentación y de gas tratado.

2.  En la pestaña **Parámetros** (*Parameters*), seleccione el modo de operación (*CapacityBased* o *WheelerJonas*).

3.  Elija un valor predefinido de sorbente o introduzca parámetros personalizados. Si la corriente de gas incluye un compuesto Mercury, asegúrese de que el campo **Nombre del compuesto de Hg** (*Hg Compound Name*) coincida con el nombre del compuesto en DWSIM y fije **Hg Concentration Source** en *From Stream*. En caso contrario, seleccione *Specified* e introduzca la concentración de entrada en μg/Nm$^3$.

4.  Introduzca la geometría del lecho (masa, densidad aparente, fracción de vacío) y la especificación de ruptura $C_b$.

5.  Para el modo *WheelerJonas*, introduzca los parámetros de la isoterma (use un valor predefinido como punto de partida) y el coeficiente de transferencia de masa $k_v$. Para obtener la concentración de salida a una edad del lecho dada, fije el campo **Edad del lecho** (*Bed Age*) en las horas de servicio transcurridas.

6.  Ejecute la simulación y revise la pestaña **Resultados** (*Results*) para ver las concentraciones de Hg de entrada y de salida, la eficiencia de eliminación, la capacidad de equilibrio, la capacidad total del lecho y la vida útil del lecho.

7.  En estudios de diseño, use la herramienta *Sensibilidad* (*Sensitivity*) u *Optimizer* de DWSIM para evaluar cómo varía la vida útil del lecho con la masa de sorbente, la concentración de entrada o la especificación de ruptura.

##### Ejemplo resuelto

Una corriente de gas natural a 50 bar y 40 °C con una concentración de mercurio de entrada de 100 μg/Nm$^3$ fluye a 500 Nm$^3$/h a través de un lecho de guarda de CuS cargado con 500 kg de sorbente ($q_{\max} = 100$ mg/g).

El flujo volumétrico real (si se supone $Z \approx 0.9$ del paquete de propiedades a 50 bar y 313 K) es


\[
Q = \frac{500\,\text{Nm}^3/\text{h} \times \tfrac{1}{3600}\,\text{h/s}
              \times 313.15\,\text{K}}
             {273.15\,\text{K}} \times \frac{101\,325\,\text{Pa}}{50 \times 10^5\,\text{Pa}}
             \times Z
      \approx 2.91 \times 10^{-3}\,\text{m}^3/\text{s}
\]


(En la práctica, el modelo obtiene $Q$ directamente del flujo másico de la corriente y de la densidad del paquete de propiedades; el cálculo anterior es ilustrativo.)

La concentración de entrada real usa la densidad molar del paquete de propiedades $\rho_{\mathrm{mol}} = P/(ZRT) \approx 2186$ mol/m$^3$:


\[
C_{\mathrm{in,act}} = 100 \times \frac{\rho_{\mathrm{mol}}}{\rho_{\mathrm{mol}}^{\mathrm{NTP}}}
      \approx 100 \times \frac{2186}{44.6}
      \approx 4899\,\mu\text{g/m}^3
\]


A partir de la Ec. [39](#eq:lifetime_cap), la vida útil del lecho en el modo basado en la capacidad es


\[
t_b = \frac{100 \times 500 \times 10^6}{4899 \times 2.91 \times 10^{-3}}
        \approx 3.51 \times 10^9\,\text{s}
        \approx 40{,}600\,\text{days}
\]


Esta vida útil irrealmente larga revela que, para este caudal bajo, el cuello de botella no es la capacidad volumétrica sino la masa de mercurio acumulada. Si se reduce la masa del lecho a 10 kg, se obtiene un resultado más típico de $\approx 828$ días.

#### Red de tuberías

##### Descripción general

La operación unitaria **Red de tuberías** (*Pipe Network*) realiza una simulación rigurosa en estado estacionario del flujo de fluidos, la distribución de presiones y la transferencia de calor en sistemas de tuberías conectados de forma arbitraria. El modelo resuelve simultáneamente los balances de masa, cantidad de movimiento y energía de todos los segmentos y nodos de unión de la red, y admite flujos monofásicos y bifásicos (gas–líquido) con integración completa de las propiedades termodinámicas.

La red se construye al colocar y conectar un conjunto de *objetos de red* (tuberías, nodos, bombas, compresores, válvulas, separadores, fuentes y sumideros) en un lienzo gráfico. Luego, un solver de ecuaciones no lineales determina los flujos másicos, las presiones y las temperaturas en toda la red que satisfacen simultáneamente todos los balances.

##### Objetos de la red {#sec:network_objects}







| **Objeto** | **Entradas / salidas** | **Función** |
|:---|:---|:---|
| Fuente | 0 ent. / 1 sal. | Entrada con condición de contorno |
| Sumidero | 1 ent. / 0 sal. | Salida con condición de contorno |
| Nodo | $\le10$ ent. / $\le10$ sal. | Unión de división/mezcla de flujo |
| Tubería | 1 ent. / 1 sal. | Segmento con caída de presión y transferencia de calor |
| Bomba | 1 ent. / 1 sal. | Elevación de presión de líquido |
| Compresor | 1 ent. / 1 sal. | Elevación de presión de gas |
| Válvula | 1 ent. / 1 sal. | Elemento de estrangulamiento o de control |
| Separador | 1 ent. / 2 sal. | Separador flash gas–líquido |
| Puente | 1 ent. / 1 sal. | Conexión de derivación sin mezcla |



###### Fuente y sumidero

Las fuentes y los sumideros imponen condiciones de contorno a la red. Cada uno puede especificarse de forma independiente en siete modos:







| **Modo de especificación** | **Magnitudes fijadas** |
|:---------------------------|:-----------------------|
| Solo presión               | $P$                  |
| Solo flujo másico          | $\dot{m}$            |
| Solo flujo molar           | $\dot{n}$            |
| Solo flujo volumétrico     | $\dot{V}$            |
| Presión & flujo másico     | $P$, $\dot{m}$     |
| Presión & flujo molar      | $P$, $\dot{n}$     |
| Presión & flujo vol.       | $P$, $\dot{V}$     |
| Ninguno (totalmente libre) | —                      |



Una fuente alimentada por otra operación unitaria del diagrama de flujo, como un divisor o un compresor, puede tomar su caudal de esa corriente: si se marca *Flow from the connected stream*, los puntos de consigna de flujo másico, molar y volumétrico se copian de la corriente de materia asociada antes de cada resolución, y la red calcula la presión que necesita en la fuente. Si se marca esta opción, una fuente solo de presión (o libre) se convierte en una fuente de flujo másico. Sin ella, una fuente especificada por presión calcula su propio caudal y lo escribe sobre el caudal de la unidad aguas arriba, lo que rompe el balance de masa del diagrama de flujo alrededor de esa unidad.

###### Nodo

Los nodos de unión mezclan o dividen corrientes. El modelo impone en cada nodo los balances globales de masa, presión y energía (véase [Ecuaciones de balance en los nodos](#sec:node_balances)). Un modo opcional de *balance de calor riguroso* usa la entalpía completa de la corriente del paquete de propiedades termodinámicas en lugar de una aproximación de mezcla ideal.

###### Tubería

El segmento de tubería calcula la caída de presión y el perfil térmico de un único tramo de tubería a partir de su geometría, su orientación y la correlación de flujo bifásico seleccionada (véase [Caída de presión (ecuación de Ergun)](#sec:pressure_drop)). Se puede realizar un flash de equilibrio por segmento a intervalos configurables para actualizar las propiedades termodinámicas de la corriente a lo largo de la tubería.

###### Bomba, compresor y válvula

Estos objetos encapsulan las operaciones unitarias base correspondientes de DWSIM en el modo de cálculo $\Delta P$, lo que permite integrarlas directamente en la red sin conexiones separadas en el diagrama de flujo.

Una válvula se resuelve sobre su coeficiente de flujo, y la forma en que la apertura alcanza ese coeficiente le corresponde a la propia válvula: si la relación entre la apertura y $K_v$ está habilitada, el coeficiente sigue a la apertura a través de la característica elegida allí (lineal, isoporcentual, de apertura rápida, una tabla o una expresión), y eso es lo que permite que un controlador, o el actuador de [Modo dinámico](#sec:pn_dynamic), mueva la válvula durante una ejecución. Si la relación está deshabilitada, que es el valor predeterminado, el coeficiente introducido en la válvula se mantiene sea cual sea la apertura. Un coeficiente igual a cero corresponde a una rama cerrada.

###### Separador

Realiza una separación por flash adiabático. La salida de vapor suministra la corriente de fase gaseosa y la salida de líquido suministra la corriente de fase líquida a la red aguas abajo.

###### Bloques adicionales (solver nodal)

Con el solver Newton nodal ([Solver de la red](#sec:solver)), la paleta añade bloques para distribución de agua y producción de petróleo: una **Tubería de agua** (*Water Pipe*) (una tubería monofásica ligera que usa la correlación de Hazen–Williams  o la de Darcy–Weisbach con carga estática, para redes de agua), una condición de contorno de carga fija **Reservoir/Tank**, una **Válvula de control de presión** (*Pressure Control Valve*) (una PRV reductora que mantiene la presión aguas abajo, una PSV sostenedora que mantiene la presión aguas arriba, o una válvula de control de flujo FCV que mantiene el caudal volumétrico a través de ella y se abre por completo cuando la presión aguas arriba no puede impulsar ese caudal), un bloque de pozo **Desempeño de afluencia (IPR)** (*Inflow Performance (IPR)*) y una restricción de orificio **Choke** (véase [Pozos productores y análisis nodal](#sec:pn_nodal)).

##### Ecuaciones de balance en los nodos {#sec:node_balances}

Para un nodo $k$ con $n_{\mathrm{in}}$ entradas y $n_{\mathrm{out}}$ salidas, se forman tres residuos adimensionales que el solver de la red minimiza.

###### Balance de masa



<a id="eq:mass_balance"></a>

\[
r_{m,k} = \frac{\displaystyle\sum_{i \in \mathrm{in}} \dot{m}_i
                  - \displaystyle\sum_{j \in \mathrm{out}} \dot{m}_j}
                   {\dot{m}_{\mathrm{total}}}\tag{50}
\]


###### Balance de presión

Todas las corrientes que salen de un nodo comparten la misma presión de nodo $P_k$. Se supone que las corrientes que llegan al nodo igualan $P_k$ después de los elementos de caída de presión aguas arriba. El residuo se define como



<a id="eq:pressure_balance"></a>

\[
r_{P,k} = \frac{1}{n_{\mathrm{in}}}
               \sum_{i \in \mathrm{in}} \left(\frac{P_i}{P_k}\right)^{\!2}
             - \frac{1}{n_{\mathrm{out}}}
               \sum_{j \in \mathrm{out}} \left(\frac{P_j}{P_k}\right)^{\!2}\tag{51}
\]


###### Balance de energía



<a id="eq:energy_balance"></a>

\[
r_{E,k} = \frac{\displaystyle\sum_{i \in \mathrm{in}} \dot{m}_i h_i
                  - \displaystyle\sum_{j \in \mathrm{out}} \dot{m}_j h_j}
                   {\dot{H}_{\mathrm{total}}}\tag{52}
\]


donde $h_i$ es la entalpía específica de la corriente $i$ y $\dot{H}_{\mathrm{total}}$ es una escala de entalpía de referencia para la normalización.

##### Modelos de caída de presión en tuberías {#sec:pressure_drop}

El usuario selecciona una correlación de caída de presión de forma independiente para cada segmento de tubería. Hay tres correlaciones bifásicas disponibles, además de la ecuación monofásica de Darcy–Weisbach en la que se basan.

###### Flujo monofásico (Darcy–Weisbach)

Para una tubería de longitud $L$, diámetro interno $D$ y factor de fricción $f$ que transporta un fluido de densidad $\rho$ a una velocidad media $u$:



<a id="eq:dw"></a>

\[
\Delta P = f \frac{L}{D} \frac{\rho u^2}{2} + \rho g L \sin\theta\tag{53}
\]


donde $\theta$ es el ángulo de inclinación de la tubería respecto a la horizontal y $g$ es la aceleración de la gravedad. El factor de fricción de Fanning $f$ se evalúa con la ecuación implícita de **Colebrook–White** :



<a id="eq:colebrook"></a>

\[
\frac{1}{\sqrt{f}} = -2\log_{10}\!\left(
        \frac{\varepsilon}{3.7\,D} + \frac{2.51}{Re\sqrt{f}}
    \right)\tag{54}
\]


donde $\varepsilon$ es la rugosidad de la tubería y $Re = \rho u D / \mu$ es el número de Reynolds. La ecuación [54](#eq:colebrook) se resuelve de forma iterativa (o con la aproximación explícita de Swamee–Jain para la inicialización).

###### Beggs y Brill (1973)

La correlación de Beggs–Brill es el método predeterminado para el flujo bifásico gas–líquido. Predice la retención de líquido in situ $H_L$ y un multiplicador de fricción bifásico $\phi_{tp}$ a partir del número de Froude de la mezcla $Fr_m$, la fracción volumétrica de líquido de entrada $\lambda_L$ y los números de velocidad $N_{vL}$, $N_{vG}$.

El gradiente de presión total se descompone como



<a id="eq:bb_gradient"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{total}} =
        \left.\frac{dP}{dz}\right|_{\mathrm{fric}}
      + \left.\frac{dP}{dz}\right|_{\mathrm{el}}
      + \left.\frac{dP}{dz}\right|_{\mathrm{acc}}\tag{55}
\]


El término de fricción usa la densidad de la mezcla $\rho_m$ y el factor de fricción bifásico $f_{tp}$:


<a id="eq:bb_fric"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{fric}}
        = f_{tp}\,\frac{\rho_m u_m^2}{2D}\tag{56}
\]


El término de elevación (hidrostático) usa la densidad media in situ:


<a id="eq:bb_el"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{el}}
        = \bar{\rho}\,g\sin\theta,
    \qquad
    \bar{\rho} = \rho_L H_L + \rho_G (1 - H_L)\tag{57}
\]


El mapa de patrones de flujo identifica cuatro regímenes (segregado, intermitente, distribuido y de transición), y la correlación de retención se aplica a cada régimen con un factor de corrección por inclinación $\psi(\theta, H_L)$. El factor de fricción se corrige con un multiplicador empírico $e^S$ que depende de $\lambda_L / H_L^2$:


<a id="eq:bb_ftwo"></a>

\[
f_{tp} = f_{ns}\,e^S\tag{58}
\]


donde $f_{ns}$ es el factor de fricción sin deslizamiento evaluado al número de Reynolds de la mezcla.

###### Lockhart y Martinelli (1949)

La correlación de Lockhart–Martinelli relaciona el gradiente de presión bifásico con el gradiente monofásico del líquido mediante el multiplicador bifásico $\phi_L^2$:



<a id="eq:lm_multiplier"></a>

\[
\left.\frac{dP}{dz}\right|_{tp}
        = \phi_L^2 \left.\frac{dP}{dz}\right|_{L}\tag{59}
\]


El multiplicador se correlaciona con el parámetro de Martinelli $X$:


<a id="eq:martinelli_X"></a>

\[
X = \sqrt{\frac{(dP/dz)_L}{(dP/dz)_G}}\tag{60}
\]


Se usa la parametrización de Chisholm  para $\phi_L^2$:


<a id="eq:chisholm"></a>

\[
\phi_L^2 = 1 + \frac{C}{X} + \frac{1}{X^2}\tag{61}
\]


donde la constante $C$ depende de si cada fase está en flujo laminar ($C$ = 5 o 10) o turbulento ($C$ = 12 o 20).

###### Petalas y Aziz (2000)

El modelo de Petalas–Aziz es un enfoque mecanicista unificado que usa una clasificación completa de patrones de flujo y relaciones de cierre separadas para cada régimen, incluidos el flujo estratificado, anular-niebla, tapón (slug) y de burbujas dispersas. Se recomienda para aplicaciones de alta presión y alto GOR en las que las correlaciones empíricas pueden ser menos fiables.

##### Modelo térmico {#sec:thermal}

El perfil de temperatura a lo largo de cada segmento de tubería se determina a partir del balance de energía en estado estacionario:



<a id="eq:energy_pipe"></a>

\[
\dot{m}\,\frac{dh}{dz} = q(z) - \dot{m}\,g\sin\theta\tag{62}
\]


donde $q(z) = U_o \pi D_o [T_{\mathrm{amb}}(z) - T(z)]$ es el flujo de calor por unidad de longitud, $U_o$ es el coeficiente global de transferencia de calor referido al diámetro exterior $D_o$ y $T_{\mathrm{amb}}(z)$ es la temperatura ambiente.

Una **corrección de Joule-Thomson** opcional tiene en cuenta el cambio de temperatura isentálpico que acompaña a la caída de presión en fluidos compresibles. El coeficiente de Joule-Thomson se evalúa a partir de la ecuación de estado mediante



<a id="eq:jt"></a>

\[
\mu_{JT} = \left(\frac{\partial T}{\partial P}\right)_h
             = -\frac{1}{\dot{m}\,c_P}\left(\frac{\partial H}{\partial P}\right)_T\tag{63}
\]


Para flujos emulsionados de petróleo y agua, una **corrección de la viscosidad de emulsión** opcional (Yoshida et al.) ajusta la viscosidad de la mezcla para tener en cuenta el aumento de viscosidad inducido por las gotas, que puede afectar significativamente a la caída de presión por fricción en emulsiones de fase continua oleosa.

##### Solver de la red {#sec:solver}

###### Formulación del problema

La red se plantea como un problema de optimización no lineal. Las variables de decisión $\mathbf{x}$ son las presiones y/o los flujos másicos desconocidos de las fuentes. Para garantizar valores con sentido físico (estrictamente positivos), las variables se transforman logarítmicamente:



<a id="eq:log_transform"></a>

\[
x_i = \ln\!\left(\frac{v_i}{s_i}\right),
    \qquad v_i = s_i\,e^{x_i}\tag{64}
\]


donde $v_i$ es la magnitud física (Pa o kg s$^{-1}$) y $s_i$ es un factor de escala ($P_{\max}$ o $\dot{m}_{\max}$).

La función objetivo que se minimiza es la suma de los cuadrados de los residuos de los nodos:



<a id="eq:objective"></a>

\[
F(\mathbf{x}) = \sum_k \left(r_{m,k}^2 + r_{P,k}^2 + r_{E,k}^2\right)\tag{65}
\]


En cada evaluación de $F$, todos los bloques de la red se calculan de forma secuencial (primero las fuentes, luego las tuberías, bombas, compresores, válvulas y separadores) y los residuos de los nodos se ensamblan a partir de las condiciones resultantes de las corrientes.

###### Opciones del solver

Hay dos métodos numéricos disponibles:

- **Simplex** (predeterminado): método simplex de Nelder–Mead sin derivadas . Es robusto para redes de tamaño moderado y no requiere información de gradiente.

- **IPOPT**: optimización de punto interior  con gradientes numéricos calculados por diferencias finitas. Puede converger más rápido en redes grandes o rígidas.

Los dos métodos anteriores plantean la red como un problema de mínimos cuadrados sobre las presiones y los flujos de contorno, y se conservan por compatibilidad con versiones anteriores; no representan redes malladas ni la inversión del flujo, y son más lentos que el solver Newton nodal que se describe a continuación.

###### Solver Newton nodal (Todini–Pilati)

La opción predeterminada recomendada para redes nuevas es un método Newton nodal disperso basado en el algoritmo de gradiente global de Todini y Pilati . Las incógnitas son las presiones nodales, que se obtienen al resolver en cada iteración un sistema lineal reducido, simétrico y definido positivo; los flujos de las ramas se deducen de las presiones nodales. Como cada flujo de rama lleva un signo, las redes malladas y la inversión del flujo se tratan automáticamente, sea cual sea la dirección en la que se dibujó la tubería, y el método converge en pocas iteraciones hasta una continuidad con precisión de máquina.

###### Modelos de flujo

El solver Newton nodal ofrece dos modelos de flujo. En el modelo **incompresible** (monofásico), cada tubería es una ley de caída de presión en forma cerrada, Hazen–Williams  o Darcy–Weisbach con el factor de fricción de Churchill , más la carga estática; este es el modelo para las redes de distribución de agua. En el modelo **composicional** (multifásico), cada tubería encapsula el segmento de tubería bifásico completo ([Caída de presión (ecuación de Ergun)](#sec:pressure_drop)) como una caja negra, y un lazo externo actualiza la presión y la temperatura de cada rama mientras el paso de Newton interno resuelve la hidráulica; este es el modelo para las redes de recolección y producción de petróleo.

###### Discretización espacial y extrapolación de Richardson

En el modelo de flujo composicional, cada tubería se recorre incremento a incremento, y ese recorrido es de *primer orden* en el tamaño del incremento: si el incremento se reduce a la mitad, se elimina aproximadamente la mitad del error restante. En una línea de líquido monofásico la cuestión es irrelevante, porque el gradiente de presión es prácticamente constante a lo largo de la tubería y cualquier discretización da la misma respuesta. En el flujo multifásico no es así: la retención, la densidad in situ y las velocidades de fase varían a lo largo de la tubería, y en una red de recolección o de producción el caudal calculado puede variar unos pocos por ciento entre la discretización con la que se dibujó la red y una malla lo bastante fina como para haber convergido. Refinar la malla sale caro para eso, ya que, con una convergencia de primer orden, ocho veces más trabajo compra aproximadamente seis veces menos error.

Dos mallas y una extrapolación consiguen bastante más. Si se escribe $f(h)$ para el estado de salida calculado con un tamaño de incremento $h$, un error de primer orden da



<a id="eq:richardson"></a>

\[
f_{\mathrm{exact}} \;\approx\; 2\,f(h/2) - f(h),\tag{66}
\]


lo que cancela el término principal. Con la **extrapolación de Richardson** habilitada, cada tubería se evalúa en su propia malla y en otra el doble de fina, y [66](#eq:richardson) se aplica a la presión y la temperatura de salida. Cuesta tres cálculos de tubería donde antes había uno y, a cambio, normalmente alcanza una respuesta convergida con la discretización que la red ya tiene.

La extrapolación se aplica solo donde tiene sentido. Cuando las dos mallas difieren en más de un cuarto de la caída de presión, el par no está en el intervalo asintótico, no hay un único término principal que cancelar y se entrega el resultado de la malla más fina sin extrapolar; se aplica el mismo recurso si el estado extrapolado no fuera físico. Esto también fija una expectativa realista para la función: corrige una discretización que ya está cerca, y no sustituye a una que es demasiado gruesa para estar en el intervalo asintótico. Si el caudal de una red todavía cambia de forma sustancial entre refinamientos sucesivos de la malla, la red necesita más incrementos, no extrapolación.

La opción está desactivada por defecto, porque triplica el costo de cada evaluación de tubería y cambia el resultado de una red existente.

###### Grados de libertad

Antes de resolver, el modelo comprueba que la red esté correctamente especificada. Para cada fuente, el número de magnitudes fijadas (presión, flujo másico o ambas) determina los grados de libertad que aporta al sistema. Una red con fuentes no conectadas o con condiciones de contorno insuficientes no convergerá.

##### Modo dinámico {#sec:pn_dynamic}

La Red de tuberías (*Pipe Network*) participa en una simulación dinámica (en el dominio del tiempo). Es un participante *cuasiestacionario*: en cada paso de presión-flujo de la integración, la red se vuelve a resolver en estado estacionario con las condiciones de contorno de ese instante, con el solver y el modelo de flujo configurados para ella. La red en sí no tiene inventario, por lo que nada se acumula en ella entre pasos y la única memoria que lleva de un paso al siguiente es su solución convergida.

###### Validez

El tratamiento cuasiestacionario es válido siempre que la dinámica de interés sea más lenta que el tiempo de tránsito de la línea, lo que cubre todo lo que se rige por el control: lazos de nivel y de presión, movimientos de válvulas y de chokes, cierres de pozos, demanda en rampa. *No* es un modelo hidráulico transitorio. El empaquetamiento de la línea (line pack), las oscilaciones y el golpe de ariete no se representan, y un caso cuya respuesta dependa de ellos debe plantearse de otra manera. Por eso, una disposición natural es aquella en la que el inventario está en otro lugar del diagrama de flujo, en un recipiente o un tanque, y la red aporta la hidráulica: la línea se estabiliza en segundos mientras que el recipiente tarda decenas de minutos, de modo que la red es la parte algebraica del problema y el recipiente guarda el estado.

###### Estructura del paso

El integrador de DWSIM separa cada paso en una parte de presión-flujo y una parte de equilibrio, y puede ejecutarlas a frecuencias distintas. La red solo avanza en la parte de presión-flujo, porque, como no tiene inventario, la parte de equilibrio no tiene nada que relajar. En un paso en el que el equilibrio no está programado, la red sigue resolviendo su hidráulica, pero omite el flash de sus corrientes de contorno.

###### Arranque en caliente

Cada paso inicializa el solver con las presiones de nodo, los flujos de rama, las temperaturas y las composiciones mezcladas del paso anterior. Esto es lo que hace viable la operación dinámica en redes composicionales: un caso de campo que necesita minutos desde un arranque en frío resuelve un paso en segundos una vez que sigue su propia solución.

###### Estado entre intentos

Una integración implícita o con duplicación de paso resuelve el mismo intervalo más de una vez desde el mismo punto de partida, y restaura el estado de cada objeto entre un intento y otro. La red entrega el arranque en caliente, los objetivos de los actuadores comandados, la cola de comandos que siguen dentro de su tiempo muerto y las posiciones actuales de los actuadores. Como se restauran los cuatro, los intentos repetidos parten de la misma estimación y de la misma geometría; sin ello, la estimación del error mediría la inicialización del solver en lugar de la integración.

Como la red no tiene inventario, no informa ningún contenido al integrador adaptativo y, por lo tanto, no participa en la estimación del error del tamaño de paso. El tamaño de paso lo rigen los objetos que sí acumulan.

###### Dinámica de los actuadores

Cuando un controlador escribe un cambio en escalón en un bloque de la red, se produce una discontinuidad: el solver recibe una red que saltó, el arranque en caliente ya no la describe y el modelo de la rama puede quedar en una región en la que no ofrece un gradiente que seguir. Los elementos finales de control reales tampoco pueden cambiar en escalón. Por eso, los bloques cuya magnitud manipulada suele mover un controlador avanzan hacia un valor comandado a través de un retardo de primer orden con tiempo muerto.







| **Bloque** | **Magnitud accionada** |
|:---|:---|
| Válvula | Apertura |
| Choke | Diámetro del orificio (bean) |
| Bomba (ESP) | Frecuencia de operación |
| Válvula de control de presión | Presión de ajuste (punto de consigna de flujo en el modo FCV) |
| Gas lift | Presión del revestimiento en superficie |



Un comando emitido en el instante $t$ se convierte en el objetivo $x_{\mathrm{sp}}$ una vez transcurrido el tiempo muerto $t_d$, y la posición del actuador $x$ avanza entonces a lo largo de un paso de integración $\Delta t$ según la solución exacta de $\tau\,\dot{x} = x_{\mathrm{sp}} - x$:



<a id="eq:pn_actuator"></a>

\[
x(t + \Delta t) = x(t)
        + \left[x_{\mathrm{sp}} - x(t)\right]
          \left(1 - e^{-\Delta t / \tau}\right)\tag{67}
\]


Como se usa la forma cerrada en lugar de un incremento explícito, el resultado no depende de cómo el integrador dividió el intervalo, y un paso grande no puede sobrepasar el objetivo. La constante de tiempo $\tau$ y el tiempo muerto $t_d$ son propiedades de cada bloque y se guardan con el diagrama de flujo. Ambos valen cero por defecto, lo que reproduce exactamente un movimiento instantáneo, de modo que una red construida antes de que existieran los actuadores se comporta como siempre. Ninguno de los dos tiene efecto en una resolución en estado estacionario.

###### Control de la red

Cada bloque dentro de la red publica sus propias propiedades en el diagrama de flujo con un nombre compuesto de la forma `<block>: <property>`. Por eso, un controlador PID colocado en el diagrama de flujo puede leer la presión de un nodo o el flujo de una rama como su variable de proceso y escribir la apertura de una válvula, el orificio de un choke o el ajuste de una válvula de control de presión como su variable manipulada, sin que el controlador necesite saber que ambos están dentro de una única operación unitaria.

Cuando las magnitudes controlada y manipulada están en unidades distintas y tienen órdenes de magnitud diferentes, que es el caso habitual aquí (un flujo en kg s$^{-1}$ que se mantiene con una presión en Pa), el *rango de la variable manipulada* (*Manipulated Variable Span*) del controlador debe fijarse de modo que su salida se escale en la propia escala de la variable manipulada en torno a un sesgo, y no en torno al punto de consigna de la variable controlada.

###### Reglas de especificación

El modo dinámico es más estricto que el estado estacionario con las condiciones de contorno, y las reglas se comprueban antes del primer paso y no en medio de una ejecución. Al menos un contorno debe fijar una presión: si todos los contornos están en flujo, la red no tiene nivel de presión y el sistema nodal es singular, algo que una resolución en estado estacionario solo cerraba por casualidad. La red escribe el flujo másico de sus corrientes de contorno, por lo que esas corrientes deben tener una especificación dinámica de *caudal* (*flow*); si una corriente de contorno se deja con una especificación de presión, compite con la red por la misma variable y la respuesta pasa a depender del orden de cálculo.

###### Configuración







| **Configuración** | **Unidad** | **Predeterminado** |
|:---|:---|:---|
| Frecuencia de cálculo de presión-flujo | pasos | 1 |
| Modo de fallo | — | Mantener la última solución |
| Tiempo máximo de resolución | s | 0 (sin límite) |
| Frecuencia de actualización del diagrama | pasos | 1 |
| Constante de tiempo del actuador $\tau$ | s | 0 |
| Tiempo muerto del actuador $t_d$ | s | 0 |



Los cuatro primeros son propiedades de la red y se fijan en la pestaña **Dinámica** (*Dynamics*) de su editor; los dos últimos son propiedades de cada bloque accionado. Si se aumenta la frecuencia de cálculo de presión-flujo, la red se vuelve a resolver solo cada $N$ pasos, lo que vale la pena cuando una red composicional grande es demasiado lenta para resolverse en cada paso y su hidráulica es mucho más rápida que el lazo que se estudia. El modo de fallo decide qué ocurre cuando un paso no se resuelve: si se mantiene la última solución y se emite un aviso, una integración puede sobrevivir a un único paso malo, mientras que si se aborta, la ejecución se detiene en ese paso. El tiempo máximo de resolución es un límite de tiempo real para un paso, y la frecuencia de actualización del diagrama limita la frecuencia con la que el editor abierto de la red se reconstruye durante una ejecución.

Para ejecutar una red de tuberías en modo dinámico se requiere el nivel de suscripción superior. A diferencia de la elección del solver, que se degrada a un método más lento, aquí no hay ninguna alternativa a la que recurrir.

##### Pozos productores y análisis nodal {#sec:pn_nodal}

Con el solver Newton nodal y el modelo de flujo composicional, la Red de tuberías (*Pipe Network*) sirve también como herramienta de redes de producción en estado estacionario y de análisis nodal. Un pozo productor se arma con una **relación de desempeño de afluencia** (IPR) en la cara de la arena, una sarta de tubería de producción con uno o más segmentos de tubería multifásicos y un **choke** de cabeza de pozo; luego, los manifolds y las líneas de exportación reúnen varios pozos en un sistema común.

###### Desempeño de afluencia (IPR)

El bloque IPR fija el caudal que el yacimiento entrega al fondo del pozo en función de la caída de presión (drawdown) $P_r - P_{wf}$, donde $P_r$ es la presión del yacimiento y $P_{wf}$ la presión de fondo fluyente . Hay dos formas disponibles: un índice de productividad lineal,


<a id="eq:ipr_pi"></a>

\[
q = J\,(P_r - P_{wf}),\tag{68}
\]


y la relación de Vogel para yacimientos saturados con empuje por gas en solución,


<a id="eq:ipr_vogel"></a>

\[
\frac{q}{q_{\max}} = 1 - 0.2\,\frac{P_{wf}}{P_r}
                          - 0.8\left(\frac{P_{wf}}{P_r}\right)^{\!2}.\tag{69}
\]


Cuando se coloca entre el contorno del yacimiento y el nodo de fondo, el IPR cierra el análisis de afluencia–efluencia (IPR $\times$ VLP) junto con la tubería de producción que eleva el fluido a la superficie.

###### Choke de cabeza de pozo

El choke es una restricción subcrítica definida por un diámetro de orificio (bean) y un coeficiente de descarga. Para el flujo crítico (sónico) ofrece un modelo mecanicista de orificio, que limita el caudal a la caída de presión crítica a través del orificio, y una correlación de choke de cabeza de pozo de tipo Gilbert ,


<a id="eq:gilbert"></a>

\[
P_1 = \frac{A\,q_L\,\mathrm{GLR}^{B}}{d^{C}},\tag{70}
\]


donde $P_1$ es la presión aguas arriba, $q_L$ el caudal bruto de líquido, GLR la relación gas–líquido de producción y $d$ el tamaño del orificio, con conjuntos de coeficientes seleccionables (Gilbert, Ros, Baxendell, Achong o un conjunto personalizado ajustable). La GLR y el caudal de líquido provienen de un flash en condiciones estándar del fluido producido, de modo que el modelo de Gilbert se aplica en una red composicional; una corriente de gas seco o de petróleo muerto recurre al orificio mecanicista.

###### Levantamiento artificial

Un bloque **Bomba** (*Pump*) en la tubería de producción representa una bomba electrosumergible (ESP). Su reducción opcional por gas libre modela la pérdida de carga por gas libre en la succión: la fracción volumétrica de gas (GVF) en la succión se lee de un flash a la presión de succión actual, y la carga desarrollada se escala con un factor que cae linealmente desde la unidad (por debajo de un GVF de inicio ajustable) hasta cero en un GVF de bloqueo por gas ajustable . Como la presión de succión se toma en vivo de la resolución, la reducción sigue el punto de operación. La inyección de **gas lift** se modela en un nodo, donde el gas inyectado se mezcla y se somete a flash con el fluido producido; la producción sigue entonces la curva clásica de desempeño del gas lift: aumenta con la inyección hasta un óptimo y disminuye cuando el gas añadido eleva el gradiente de fricción .

##### Evaluaciones de aseguramiento de flujo {#sec:pn_flowassurance}

Si se selecciona un segmento de tubería resuelto y se elige *Aseguramiento de flujo* (*Flow Assurance*) en el menú Herramientas (*Tools*) del diseñador, la tubería se evalúa frente a un conjunto de límites de integridad a lo largo de su longitud. Cada evaluación lee el perfil hidráulico convergido del segmento, por lo que los resultados son coherentes con la red resuelta; si a un fluido le falta la fase o los datos que necesita una evaluación, esa evaluación simplemente no informa ningún riesgo.

- **Erosión**: el límite de velocidad erosional de API RP 14E , $V_e = C/\sqrt{\rho_{ns}}$, evaluado con la densidad de la mezcla sin deslizamiento $\rho_{ns} = \lambda_L\rho_L + (1-\lambda_L)\rho_g$; el gráfico dibuja la velocidad de la mezcla frente al límite y marca todo incremento en el que la relación llega a la unidad.

- **Hidrato**: la temperatura de formación de hidratos a las presiones de la tubería, a partir de los modelos de hidratos de gas natural (van der Waals–Platteeuw según la implementación de Parrish y Prausnitz, Klauda–Sandler y Chen–Guo)  , interpolada a lo largo del recorrido; se superpone la temperatura de flujo y se sombrea el tramo que se enfría hasta la región de hidratos. Requiere agua en el fluido.

- **Cera**: la temperatura de aparición de cera (punto de nube), tomada como la temperatura más alta a la que una fase sólida de cera precipita por primera vez a la presión de la tubería en el flash de equilibrio sólido–líquido del motor ; se marcan los incrementos en los que la temperatura de flujo cae por debajo de ella. Requiere compuestos con datos de fusión (parafinas pesadas).

- **Asfalteno**: una evaluación indicativa de estabilidad de de Boer  que clasifica el petróleo (sin problemas, leve a moderado o grave) a partir de su densidad en tanque y de la sobresaturación $P_r - P_b$ a la entrada, y dibuja el perfil del punto de burbuja calculado rigurosamente frente a la presión de flujo, para marcar dónde la tubería cruza el punto de burbuja. DWSIM no tiene un modelo de asfaltenos de primeros principios, por lo que los límites de de Boer son una evaluación indicativa que debe ajustarse con la experiencia de campo. Requiere un petróleo con punto de burbuja.

- **Carga de líquido**: para pozos de gas, el criterio de gotas de Turner , con la velocidad crítica del gas


<a id="eq:turner"></a>

\[
V_c = \frac{C\,\sigma^{1/4}(\rho_L - \rho_g)^{1/4}}{\rho_g^{1/2}}\tag{71}
\]


  (constante SI $C = 6.558$, el valor ajustado en un 20%; el valor sin ajustar de Coleman es 5.464) dibujada frente a la velocidad superficial del gas; los incrementos en los que la velocidad del gas cae por debajo de $V_c$ se marcan como carga de líquido. Requiere flujo bifásico gas–líquido.

##### Análisis de incrustaciones y corrosión {#sec:pn_scaling}

Si se selecciona un segmento de tubería resuelto y se elige *Incrustaciones y corrosión* (*Scaling & Corrosion*) en el menú Herramientas (*Tools*), la química del agua con electrolitos se acopla a la línea de flujo, una capacidad de la que carecen las herramientas estándar de redes nodales. Incremento a incremento, a partir del pH in situ y de la especiación iónica, se calcula la velocidad de corrosión por $\mathrm{CO_{2}}$/$\mathrm{H_{2}S}$/$\mathrm{O_{2}}$ (de Waard–Milliams con el factor de película de NORSOK M-506, y evaluación de agrietamiento por tensión en presencia de sulfuros según NACE MR0175)  y la tendencia a la formación de incrustaciones minerales, expresada como índices de saturación de calcita, barita, yeso, anhidrita, celestita, siderita y otros,


<a id="eq:si"></a>

\[
\mathrm{SI} = \log_{10}\!\left(\frac{\mathrm{IAP}}{K_{sp}}\right) > 0\tag{72}
\]


que indica sobresaturación . La vista representa la velocidad de corrosión y los índices de saturación frente a la distancia y muestra el informe completo de la extensión, incluidas la dosificación de inhibidor y las estimaciones de vida remanente según API 570/579 . Requiere que el agua producida contenga los compuestos iónicos de la salmuera (las especies *(ion)* de la base de datos de electrolitos de DWSIM) junto con $\mathrm{CO_{2}}$/$\mathrm{H_{2}S}$, y que la extensión *Corrosion & Scaling* esté instalada.

##### Fluidos Black Oil y calibración PVT {#sec:pn_blackoil}

En redes de petróleo, un fluido puede modelarse con el paquete de propiedades **Black Oil**, que representa el fluido producido mediante su relación gas–petróleo en solución $R_s$, su factor volumétrico de formación del petróleo $B_o$, su punto de burbuja $P_b$ y las viscosidades de las fases en lugar de una descripción composicional completa. Las correlaciones son las de Standing para $R_s$, $P_b$ y $B_o$ , la de Beggs–Robinson para la viscosidad del petróleo  y la de Dranchuk–Abou-Kassem para el factor de compresibilidad del gas .

Como esas correlaciones son genéricas, el creador de compuestos Black Oil ofrece un paso de calibración con PVT de laboratorio. Introduzca los puntos PVT medidos (presión, temperatura y cualquiera de $R_s$, $B_o$ y la viscosidad del petróleo) junto con un punto de burbuja medido y la temperatura del yacimiento, y *Calibrar* (*Calibrate*) ajustará un multiplicador de corrección para cada magnitud como la media de los cocientes entre los valores medidos y los correlacionados. Los cuatro multiplicadores (por defecto, la unidad, que significa sin calibrar) se guardan con el compuesto (`BO_RsMult`, `BO_BoMult`, `BO_PbMult`, `BO_OilViscMult`) y se aplican a $R_s$, $B_o$, $P_b$ y la viscosidad del petróleo en cada evaluación y en la separación del flash, de modo que un fluido black oil puede ajustarse a un informe de laboratorio sin salir del modelo black oil.

##### Herramientas de análisis y gráficos {#sec:pn_tools}

El menú Herramientas (*Tools*) del diseñador reúne las vistas de análisis. Además de *Aseguramiento de flujo* (*Flow Assurance*) y *Incrustaciones y corrosión* (*Scaling & Corrosion*), ofrece:

- **Plot Profiles of Selected Pipes**: ordena los segmentos de tubería seleccionados uno tras otro según sus nodos compartidos y concatena sus perfiles por incremento según la distancia acumulada, lo que da un único recorrido a lo largo de una sarta de pozo o de una trayectoria de flujo (presión, temperatura, retención, velocidades de fase y más).

- **Gráfico de análisis nodal (IPR $\times$ VLP)** (*Nodal Analysis Plot*): para un pozo productor, representa las curvas de afluencia (IPR) y de efluencia (VLP) como presión de fondo fluyente frente al caudal y marca el punto de operación en su intersección. Las curvas se construyen con los mismos modelos de rama que usa el solver , por lo que el punto de operación coincide con la red resuelta.

- **Informe del campo** (*Field Report*), **Asignación de gas lift** (*Gas Lift Allocation*) y **Meta del campo** (*Field Target*) completan las herramientas de análisis de producción.

- **Informe de la red de tuberías...** (*Pipe Network Report...*): abre el informe de la red en la ventana de informes del diagrama de flujo, con tablas de los bloques por tipo y perfiles continuos a lo largo de trayectos de varios segmentos de tubería (Sección [Informe de la red de tuberías](#sec:pn_report)).

##### Redes de antorcha y de alivio {#sec:pn_flare}

Una red de antorcha es una red de tuberías cuyas fuentes son dispositivos de alivio de presión y cuyo único contorno de presión es la atmósfera detrás de la punta de la antorcha. El solver nodal devuelve entonces la contrapresión acumulada en cada dispositivo de forma implícita. Cuatro bloques y un modelo de flujo atienden este servicio.

A una red de este tipo se le plantean dos preguntas distintas, y cada una tiene su propio comando en el menú Herramientas del editor de la red. Cuando la red ya existe y se quiere saber si soporta las cargas de alivio, *Verificar la red de antorcha existente (verificación)* (*Rate Existing Flare Network (Rating)*) toma los tamaños de las tuberías y los orificios tal como están, ejecuta los escenarios e informa qué cumple y qué falla; no cambia ningún tamaño. Cuando la red se está diseñando y se quiere saber qué tamaños necesita, *Dimensionar la red de antorcha* agranda las tuberías hasta que se cumplan todos los límites. Ambos comandos leen los mismos datos: los dispositivos de alivio, las tuberías y los escenarios de alivio que se describen a continuación.

###### Dispositivo de alivio

Una fuente especializada (PSV, válvula de fuelle balanceado o válvula operada por piloto, disco de ruptura) que inyecta su caudal de alivio, su composición (la de su corriente asociada) y su temperatura en el nodo de su brida de salida. A partir de la presión de nodo resuelta, informa, según API 520 Parte I , la contrapresión total y la acumulada como porcentaje de la presión de ajuste manométrica frente al valor admisible de su tipo: la contrapresión acumulada de una válvula convencional no puede superar su sobrepresión admisible (10 % con 10 % de sobrepresión), la contrapresión total de una válvula de fuelle balanceado se limita al 30 % (con la corrección de capacidad de la Figura 30 $K_b$ para la sobrepresión admisible de hasta el 50 %) y la de una válvula operada por piloto al 50 %. También informa el régimen de flujo (crítico cuando la contrapresión está por debajo de la presión de flujo crítico), el área efectiva que necesita su caudal (gas; líquido con la corrección de viscosidad y el factor $K_w$ de la Figura 31; o bifásico por el método omega), el orificio API 526  que lo admite y la capacidad nominal del orificio instalado a esa contrapresión. En el modo *Rated Capacity*, el caudal inyectado es la capacidad del orificio instalado; en el modo *Dimensionamiento* (*Sizing*), el caudal es un dato y se informa el orificio.

###### Modelo de flujo de gas compresible

En los colectores de gas, la red usa el modelo de flujo *Gas compresible* (*Compressible Gas*): cada tubería se recorre en incrementos con el balance de cantidad de movimiento


<a id="eq:pn_gasmarch"></a>

\[
-\mathrm{d}p = \frac{f}{D}\,\frac{\rho v^2}{2}\,\mathrm{d}x
    + K_f\,\frac{\rho v^2}{2}\,\frac{\mathrm{d}x}{L}
    + G^2\,\mathrm{d}\!\left(\frac{1}{\rho}\right) + \rho g\,\mathrm{d}z\tag{73}
\]


donde $G$ es el flujo másico por unidad de área, $f$ el factor de fricción de Churchill y $K_f$ la resistencia de los accesorios distribuida a lo largo de la longitud; el estado del gas sigue por defecto la trayectoria isotérmica, que API 521 recomienda para las tuberías de descarga por ser ligeramente más conservadora, o la trayectoria adiabática (Fanno). Cada tubería informa su número de Mach máximo y de salida frente a un límite por tubería (0.5 en colectores, 0.7 en ramales laterales para cargas pico cortas ), la presión de salida sónica cuando el flujo se bloquea, la temperatura mínima a lo largo de ella y las partes de fricción, aceleración y estática de su caída de presión. Una tubería con flujo bloqueado no puede dejar pasar más que su caudal sónico, lo que el solver impone mediante una barrera suave para que la red siga convergiendo; el alivio bifásico mantiene el modelo composicional.

###### Tambor knockout, tambor de sello y punta de la antorcha

El tambor knockout es el separador en línea con la verificación de dimensionamiento de API 521: la velocidad admisible del vapor según la sedimentación de la gota de diseño (300 a 600 $\mu$m) frente a la velocidad real, y el volumen de retención que necesita el líquido del escenario frente al disponible. El tambor de sello es una rama unidireccional cuya caída de presión es la carga del sello $\rho_s g h$ más una pérdida por carga de velocidad. La punta de la antorcha descuenta la carga de velocidad de salida a la densidad de salida, limita el caudal al valor sónico de la punta y verifica el número de Mach de salida; también calcula la liberación de calor a partir del poder calorífico inferior de la mezcla, la longitud de la llama $L = 0.00326\,Q^{0.478}$, la llama inclinada por el viento según el gráfico de distorsión de API 521 (sus extensiones horizontal y vertical frente a la relación entre la velocidad del viento y la de salida, con el centro de la llama en la mitad de cada una), el calor radiante en un objetivo


<a id="eq:pn_radiation"></a>

\[
K = \frac{\tau F Q}{4 \pi D^2}\tag{74}
\]


con la transmisividad $\tau$ y la fracción radiada $F$ de API 521, la altura de la chimenea que reduce $K$ hasta un límite (4.73 kW m$^{-2}$ donde se necesitan acciones de emergencia de pocos minutos, 1.58 kW m$^{-2}$ para exposición continua) y el nivel de presión sonora a 30 m, $L_{30} = L(\mathrm{PR}) + 10\log_{10}(\tfrac{1}{2} m c^2)$, atenuado en $20\log_{10}(r/30)$ hasta el objetivo .

###### Escenarios de alivio y casos de carga

Un escenario es una contingencia: los dispositivos que alivian juntos y sus caudales; si el escenario no nombra un dispositivo, este permanece cerrado. *Escenarios de alivio* (*Relief Scenarios*) en el menú Herramientas (*Tools*) mantiene la tabla de dispositivos por escenario, ejecuta cada escenario por turno (cada resolución arranca en caliente desde la anterior) y nombra el escenario determinante por dispositivo (el mayor margen sobre la contrapresión admisible), por tubería (el mayor número de Mach) y en total; la red queda resuelta con el escenario determinante, y la propiedad *Active Relief Scenario* selecciona el escenario que impone cada resolución posterior. *Casos de carga de alivio* (*Relief Load Cases*) calcula los caudales a partir del diagrama de flujo con los métodos de API 521: fuego sobre un recipiente mojado ($Q = C F A^{0.82}$ sobre el área mojada dentro de la zona de fuego, $W = Q/\lambda$ a la presión de alivio), fuego sobre un recipiente lleno de gas (forma con la temperatura de pared), salida bloqueada detrás de una bomba (curva de carga) o de una válvula de control totalmente abierta (formas ISA para gas, líquido y bifásico), falla en apertura de la válvula de control y paso de gas (blow-by), pérdida de enfriamiento y aporte de calor anormal ($W = Q/\lambda$), expansión térmica de un líquido bloqueado ($W = \alpha_v Q/c_p$), rotura de tubos de intercambiador (dos veces el área del tubo: gas con flujo bloqueado o subsónico, líquido por orificio, bifásico por omega) y casos compuestos que suman otros. El objeto protegido del diagrama de flujo aporta la geometría, la carga térmica, la curva y las presiones; un caso escrito en un escenario se recalcula en cada ejecución por lotes. El *Informe de la red de flare* (*Flare Network Report*) reúne las tablas de dispositivos, tuberías, equipos y radiación de todos los escenarios.

###### Verificación de una red existente

*Verificar la red de antorcha existente (verificación)* en el menú Herramientas responde si una red que ya está construida soporta sus cargas de alivio. El procedimiento es el siguiente.

1.  Dibuje la red tal como está construida: un *Dispositivo de alivio* por cada válvula o disco, las tuberías de descarga, los ramales y los colectores como bloques *Tubería* (*Pipe*) con su longitud real y su diámetro interno, el tambor de separación, el tambor de sello y la punta de la antorcha si el sistema los tiene, y un *Sumidero* con una especificación de presión (la atmósfera) al final.

2.  En cada dispositivo de alivio, seleccione la corriente de materia asociada (el fluido que alivia), escriba la presión de ajuste y la sobrepresión, elija el tipo de dispositivo y seleccione el *Orificio instalado* que figura en su placa de datos.

3.  En *Configuración* (*Settings*), seleccione el solver *Newton nodal* (*Nodal Newton*) y el modelo de flujo *Gas compresible*.

4.  Abra *Verificar la red de antorcha existente (verificación)*, haga clic en *Escenarios de alivio* (*Relief Scenarios*) y agregue un escenario por cada contingencia (incendio en la planta, falla de energía, salida bloqueada), con el caudal de cada dispositivo que alivia en ella. Si los caudales no se conocen, *Casos de carga de alivio* (*Relief Load Cases*) los calcula a partir del diagrama de flujo con los métodos de API 521.

5.  Lea la pestaña *Lista de verificación de datos* (*Input checklist*). Cada fila nombra un bloque, indica qué falta y dónde escribirlo. Las filas marcadas *Corregir* (*Fix*) detienen la verificación, las filas marcadas *Revisar* (*Review*) merecen una mirada, y las filas marcadas *Nota* (*Note*) son informativas. Haga clic en *Revisar datos* (*Check Inputs*) después de cada corrección.

6.  Haga clic en *Verificar red* (*Rate Network*).

A continuación, la verificación ejecuta cada escenario sobre la red tal como está construida. Si la opción *Ejecutar también cada dispositivo por separado a la capacidad nominal de su orificio* (*Also run each device alone at the rated capacity of its orifice*) está marcada, agrega una ejecución por dispositivo a la capacidad de su orificio instalado, porque API 520 Parte II (Sección 5.3)  verifica el ramal y la tubería de descarga de un dispositivo a su capacidad nominal. Los tamaños de las tuberías y los orificios son los mismos después de la ejecución que antes de ella, y el diagrama queda resuelto bajo el peor de los escenarios de la lista.

Los resultados se presentan en cinco pestañas. *Hallazgos* (*Findings*) enumera lo que falla en forma de oraciones: el dispositivo o la tubería, el escenario, el valor frente a su límite y, para un dispositivo que supera su contrapresión admisible, la tubería con la mayor caída de presión en su trayecto hacia la antorcha, que es la primera candidata para un tamaño mayor. *Dispositivos de alivio* (*Relief devices*) tiene dos veredictos por dispositivo. El veredicto de capacidad compara el área de orificio que necesita la mayor carga a la contrapresión de ese escenario (API 520 Parte I) con el área instalada, como porcentaje: si supera 100 %, el orificio instalado es demasiado pequeño para la carga. El veredicto de contrapresión compara la contrapresión acumulada de una válvula convencional, o la contrapresión total de los otros tipos, con la admisible. Si la contrapresión alcanza la presión de alivio en un escenario, el dispositivo no puede descargar en absoluto y la fila lo indica. *Tuberías* (*Pipes*) da el mayor número de Mach de cada tubería frente a su límite, si se bloquea y el escenario que gobierna. *Tambor, sello y punta* (*Drum, seal and tip*) da la velocidad del vapor del tambor de separación, la caída de presión del tambor de sello y el número de Mach de salida de la punta frente a sus límites. *Informe* (*Report*) contiene las mismas tablas como un solo documento, que *Copiar informe* (*Copy Report*) coloca en el portapapeles. *Detalles del escenario* (*Scenario Details*) abre el Informe de la red de flare (*Flare Network Report*) con las tablas de todos los escenarios, incluidos los de radiación.

La red cumple cuando cada dispositivo, tubería y equipo está dentro de sus límites en todas las ejecuciones; entonces la propiedad *Flare Rating Pass* del bloque vale 1. Si un escenario no converge, la verificación lo indica en los hallazgos y las cifras de ese escenario deben leerse como indicativas.

###### Diseño

*Dimensionar la red de antorcha* es el comando de diseño: cambia los tamaños de las tuberías, de modo que no es el que se debe usar en una red que solo se está verificando. Agranda las tuberías marcadas para dimensionamiento recorriendo los tamaños nominales de ASME B36.10  (pared estándar o extrarresistente), ejecutando todos los escenarios en cada pasada, más un escenario por cada dispositivo solo a la capacidad nominal de su orificio instalado, porque API 520 Parte II (Sección 5.3)  dimensiona los ramales y las tuberías de descarga de un dispositivo con su capacidad nominal y los colectores comunes con las capacidades requeridas, hasta que ninguna tubería supere su límite de Mach ni se bloquee y todos los dispositivos estén dentro de su contrapresión admisible: si se viola el límite de Mach, el diámetro interno aumenta en un factor de $\sqrt{\mathrm{Ma}/\mathrm{Ma}_{\max}}$, y si se viola la contrapresión, se agranda la tubería de mayor caída de presión en el trayecto del dispositivo hacia la antorcha. Los dispositivos en modo de dimensionamiento reciben el orificio API 526 que necesita su escenario determinante. Los hallazgos del tambor, el sello y la punta permanecen en el informe para el ingeniero.

###### Herramienta de dimensionamiento de la chimenea de la antorcha

*Dimensionar la chimenea de la antorcha* (*Size Flare Stack*) en el menú Herramientas toma la punta de antorcha seleccionada (con su gas de la última resolución) o datos introducidos y aplica las secciones 4.4.2 y 5.4.3 de API RP 521 : el diámetro de la punta para un número de Mach de diseño (5.4.3.1.1, ecuación 24; 0.2 para flujos normales, 0.5 para un pico corto), la caída de presión en la punta, la liberación de calor y la longitud de la llama (Figura 9), la llama inclinada por el viento (Figura 10), la altura de la chimenea que mantiene un límite de radiación en un objetivo (ecuación 20 con la transmisividad C-2, con la radiación solar añadida) y los perfiles radiales a sotavento y a barlovento de la chimenea del calor radiante, de la temperatura de equilibrio de una superficie expuesta (el balance de calor de 4.4.2.3.2, radiación absorbida frente a convección y rerradiación), del tiempo de exposición hasta el umbral de dolor (Tabla 7) y del ruido (5.4.4.3). También recorre el gas por el riser, de forma isotérmica o adiabática con fricción, accesorios y gravedad, e informa el perfil de presión, temperatura, velocidad y Mach y la presión en la base que la chimenea impone al colector. La punta y la chimenea dimensionadas pueden escribirse en el bloque.

###### Herramienta de dimensionamiento del tambor knockout

*Dimensionar el recipiente knockout* (*Size Knockout Drum*) sigue 5.4.2.1: la velocidad de caída de la gota de diseño a partir del coeficiente de arrastre (Figura 20, ecuaciones 30 y 32), un tambor vertical por el área de vapor y la retención de líquido (ecuaciones 46 a 49), y el tambor horizontal mediante la tabla de tanteo de la norma (Tablas 13 y 14): para cada diámetro, los segmentos de líquido de slop y de retención, el espacio de vapor restante, el tiempo de caída a través de él, la velocidad del vapor con uno o dos pasos y la longitud cilíndrica mínima; se elige la carcasa más pequeña y cualquier tanteo factible puede escribirse en el bloque.

###### La antorcha en la ventana 3D

*Flare en 3D* (*Flare in 3D*), que se abre desde el diálogo Dimensionamiento de la chimenea del flare (*Flare Stack Sizing*) y desde el Informe de la red de flare (*Flare Network Report*), dibuja la chimenea de una punta de antorcha a su tamaño real en la ventana 3D de DWSIM, con la llama a lo largo de su eje de la Figura 10, y el campo de radiación del método simple de API RP 521  sobre la planta. La chimenea se ubica en la posición en planta del nodo de entrada de la punta, en el sistema de referencia del modelo 3D de la planta, y el usuario puede arrastrarla en la ventana a otro lugar, que el nodo conserva. El centro de la llama está a mitad del eje de la llama (C.2.5), y en cualquier punto la radiación es $K = \tau F Q / (4 \pi D^2)$, con $D$ medida desde el centro de la llama y $\tau$ según la ecuación C-2. Las curvas a nivel del suelo para los niveles de la Tabla 8 (1.58, 4.73, 6.31, 9.46 y 15.77 kW/m$^2$, o los del propio usuario) se obtienen de una malla por marching squares, a nivel del terreno o a una elevación elegida, y las isotermas de una superficie expuesta provienen del mismo balance de calor que la herramienta de dimensionamiento. Si se consideran todas las direcciones del viento, el peor viento inclina el centro de la llama hacia cada punto, de modo que el campo depende solo de la distancia $\rho$ al eje de la chimenea, con una distancia horizontal $|\rho - \Sigma\Delta x/2|$ al centro de la llama, y sus curvas son la envolvente a partir de la cual se traza un área estéril. Una sección vertical por la chimenea en la dirección del viento muestra el campo en las plataformas y en la propia chimenea. Los equipos del modelo 3D de la planta y los edificios del emplazamiento 3D se verifican en el punto de su huella más cercano al centro de la llama frente a un límite para un edificio (1.58 kW/m$^2$, exposición continua) y otro para un equipo (9.46 kW/m$^2$, acción de emergencia urgente), y los informes añaden el alcance de cada nivel a sotavento, a barlovento y con todas las direcciones del viento, y esta tabla de exposición. Los niveles pueden compararse con la llama sola, como se hace con la altura de la chimenea y la radiación en el objetivo, o con la llama y el sol. A lo largo de los ejes a sotavento y a barlovento, el campo reproduce los perfiles radiales de la herramienta de dimensionamiento, y las curvas de una llama sin viento son círculos con el radio analítico. El método conserva las limitaciones del método simple: una fuente puntual en el centro de la llama, terreno llano y ningún apantallamiento por los equipos o los edificios.

###### Validación con los ejemplos resueltos de API

Los cálculos de la red de alivio se verificaron con los ejemplos resueltos de API RP 520 Parte I  y API RP 521 , ejecutados con el mismo código que usan los bloques. La Tabla [6](#tab:pn_flare_valid) enumera los casos, la sección de la norma de la que procede cada uno, el valor que da la norma y el valor que devuelve DWSIM.



<a id="tab:pn_flare_valid"></a>



| **Caso** | **Referencia** | **Norma** | **DWSIM** |
|:---|:---|:---|:---|
| Área de alivio de gas, flujo crítico (24 260 kg/h, $M$ = 65, 348 K, 670 kPa, $Z$ = 0.84, $k$ = 1.09) | API 520 Pt I, 3.6.2.2 | 3179 mm$^2$ | 3185 mm$^2$ |
| Área de alivio de gas, flujo subcrítico (contrapresión 532 kPa) | API 520 Pt I, 3.6.3.2 | 3610 mm$^2$ | 3644 mm$^2$ |
| Presión de flujo crítico del mismo caso | API 520 Pt I, Tabla 7 | 395 kPa | 393 kPa |
| Área de alivio de líquido (6814 L/min, $G$ = 0.90, $K_d$ = 0.65, $K_w$ = 0.97) | API 520 Pt I, 3.8.2 | 3066 mm$^2$ | 3067 mm$^2$ |
| Ídem, con la corrección de viscosidad $K_v$ = 0.964 | API 520 Pt I, 3.8.2.5 | 3180 mm$^2$ | 3188 mm$^2$ |
| $K_b$ de fuelle balanceado, 10 % de sobrepresión, 40 % de la presión de ajuste | API 520 Pt I, Fig. 30 | 0.85 | 0.85 |
| $K_w$ de fuelle balanceado (líquido), 50 % de la presión de ajuste | API 520 Pt I, Fig. 31 | 0.67 | 0.67 |
| Longitud de la llama con $Q$ = 6.3 $\times$ 10$^8$ W | API 521, Fig. 9 | 52 m | 52.4 m |
| Distorsión de la llama, $U_\infty/U_j$ = 0.156 ($\Sigma\Delta x$, $\Sigma\Delta y$) | API 521, C.2.4, Fig. 10 | 44.2 m, 18.2 m | 44.3 m, 18.1 m |
| Distorsión de la llama, $U_\infty/U_j$ = 0.062 | API 521, C.2.4, Fig. 10 | 37.4 m, 27.6 m | 37.5 m, 27.5 m |
| Altura de la chimenea para 6.3 kW/m$^2$ a 45.7 m, Mach 0.2 en la punta | API 521, C.2.5 | 33.7 m | 33.7 m |
| Altura de la chimenea para 6.3 kW/m$^2$ a 45.7 m, Mach 0.5 en la punta | API 521, C.2.5 | 27 m | 27.0 m |
| Distancia desde el centro de la llama para 9.5 kW/m$^2$ ($Q$ = 6.3 $\times$ 10$^6$ kW, $F$ = 0.3) | API 521, C.3.4 | 126 m | 125.8 m |
| Transmisividad, 50 % de humedad, 30.5 m | API 521, ec. C-2 | 0.825 | 0.825 |
| Diámetro de la punta para Mach 0.2 y 0.5 (45 455 kg/h, $M$ = 46.1, 422 K) | API 521, C.2.2 | 0.46 m, 0.29 m | 0.457 m, 0.289 m |
| Velocidad de caída en el tambor knockout (300 $\mu$m, 496.6 / 2.9 kg/m$^3$, 0.01 cP) | API 521, 5.4.2.1 | 0.71 m/s | 0.69 m/s |
| Tanteo de tambor horizontal, $D$ = 2.44 m: área de vapor, velocidad del vapor, longitud mínima | API 521, Tabla 14 | 1.89 m$^2$, 3.9 m/s, 5.6 m | 1.89 m$^2$, 3.88 m/s, 5.83 m |
| Diámetro de tambor vertical para el mismo caso | API 521, ec. 49 | 3.6 m | 3.68 m |
| Ruido de la antorcha a 30 m (14.6 kg/s, $c$ = 353 m/s, PR = 3) | API 521, 5.4.4.3 | 114 dB | 113.6 dB |

Tabla 6: Cálculos de la red de antorcha frente a los ejemplos resueltos de API RP 520 / 521



El área subcrítica de gas y la velocidad de caída difieren de la norma por la lectura de un gráfico: la norma lee $F_2$ = 0.86 en la Figura 34 y el coeficiente de arrastre $C$ = 1.3 en la Figura 20, mientras que DWSIM evalúa la expresión de $F_2$ y la curva de arrastre estándar de la esfera. Las demás diferencias provienen del redondeo en la aritmética de la norma. Las cargas de alivio siguen la Sección 3 de API 521: fuego sobre un recipiente mojado con las ecuaciones 3 y 4 y los factores ambientales de la Tabla 5 (3.15.2.1), fuego sobre un recipiente lleno de gas con la ecuación 8 (3.15.2.1.2), el calor latente mínimo de 50 Btu/lb cerca del punto crítico (3.15.3.1), la rotura de tubos como dos orificios (3.18.3) y la falla eléctrica como la suma de las cargas afectadas (3.17). Las tuberías de descarga siguen la Sección 5.4.1.3: flujo isotérmico por defecto (5.4.1.3.2), la presión crítica a la salida de una tubería (ecuaciones 25 y 26), las resistencias de accesorios de la Tabla 11 introducidas como $K_f$, el límite de contrapresión acumulada de aproximadamente el 10 % de la presión de ajuste para válvulas convencionales y del 30 al 50 % para válvulas balanceadas (5.4.1.3.1), y la velocidad en la punta de hasta Mach 0.5 para flujos pico (5.4.3.1.1). La profundidad del sello sigue la ecuación 51 (5.4.2.2) y la verificación del tambor sigue el procedimiento de velocidad de caída de 5.4.2.1.

##### Redes de agua contra incendios {#sec:pn_fire}

Una red de agua contra incendios es una red de agua incompresible cuyas salidas son salidas de incendio: hidrantes, carretes de manguera, monitores, boquillas de aspersión, rociadores y cámaras de espuma. La red se verifica frente a un *perfil de requisitos*, que es el código de incendios de un estado o de NFPA en la edición que el usuario elige para cada área protegida de la planta (una *zona*). Una planta construida por etapas puede tener una zona por etapa, cada una con el perfil del año en que se aprobó. Las herramientas de protección contra incendios están en el menú Herramientas (*Tools*) del diseñador, en la entrada Protección contra incendios (*Fire Protection*), en ambas interfaces, y los mismos cálculos están disponibles a través de la API de automatización.

###### Salida de incendio

Una salida de incendio es una rama desde su nodo hasta la atmósfera. Como *emisor*, su flujo sigue la presión en su válvula, $p_v$:


<a id="eq:pn_fire_k"></a>

\[
q = K \sqrt{p_v}\tag{75}
\]


con $K$ en L min$^{-1}$ bar$^{-1/2}$, la unidad que usan los catálogos, o a través de una manguera y una boquilla, donde la pérdida de Hazen-Williams de la manguera y la elevación hasta la boquilla se restan antes de que la boquilla descargue $q = C_d A_t \sqrt{2 p_n / \rho}$ a la presión de boquilla $p_n$. Con una *demanda impuesta*, la salida toma su flujo requerido y la verificación es la presión que le da la red, que es como los códigos expresan el requisito (un flujo a una presión mínima, leída en la válvula o en la boquilla). Cuando se conoce el dispositivo propio de la salida, la válvula también debe tener la presión que ese dispositivo necesita para dejar pasar el flujo requerido, $(Q/K)^2$ para un factor K, de modo que una boquilla subdimensionada no supera la verificación aunque la red cumpla la presión mínima del código. El proporcionador de espuma es una rama cuya pérdida crece con el cuadrado del flujo de agua a partir de su punto nominal; informa el concentrado que dosifica (la concentración por el flujo de solución) y si el flujo de agua está dentro de su intervalo de trabajo. Una tubería de agua toma la forma de Hazen-Williams de su perfil: la forma SI $J = 10.67\,Q^{1.852}C^{-1.852}D^{-4.871}$ o la forma de los códigos de incendio brasileños $J = 605\,Q^{1.85}C^{-1.85}D^{-4.87}\,10^4$ ($Q$ en L min$^{-1}$, $D$ en mm), con los accesorios como longitud equivalente o como suma de $K$ .

###### Perfiles de requisitos

Un perfil es un archivo JSON en unidades fijas (L min$^{-1}$, mca, m, mm) con los tipos de sistema de hidrantes (el flujo, la presión y dónde se lee, la manguera y la boquilla), el número de salidas abiertas a la vez, los límites (velocidades, presiones máximas, factores de bombas, el intervalo de presión del parque de tanques) y las tasas de los riesgos protegidos (enfriamiento, espuma, líneas suplementarias, aspersión sobre recipientes de GLP), cada valor con su fuente y una marca cuando todavía debe verificarse con el texto. La biblioteca incluye las instrucciones de São Paulo de 2011, 2019 y 2025 , los códigos de los demás estados brasileños (varios de los cuales adoptan los de São Paulo), la NBR 13714  y NFPA; una red guarda una copia de los perfiles que usan sus zonas, de modo que el archivo lleva sus propios requisitos, y la copia puede editarse y guardarse como perfil de usuario. Cuando una red tiene un perfil de comparación, la verificación se ejecuta de nuevo con él y el informe enumera los veredictos que cambian.

###### Escenarios de incendio

Un escenario nombra las salidas abiertas en un incendio, las válvulas de seccionamiento o las tuberías fuera de servicio, las bombas no disponibles y si la reserva está en su nivel mínimo; se impone a la red durante una resolución y se retira después. Una bomba de reserva permanece apagada en un escenario salvo que una bomba principal esté fuera de servicio. El generador escribe, para cada zona, el conjunto de hidrantes o carretes de manguera que el perfil abre a la vez y que da el menor margen sobre el requisito (todas las combinaciones hasta diez candidatos y, por encima de eso, una búsqueda voraz sobre las peores salidas individuales), la misma búsqueda con cada válvula de seccionamiento o bomba principal fuera de servicio (se excluyen las salidas que la válvula aísla), la reserva en su nivel mínimo y un incendio en cada riesgo protegido.

###### Riesgos protegidos

Un riesgo protegido es un tanque, una esfera o un recipiente a presión con su geometría, clase de producto, posición en el plano de la planta y las salidas que lo protegen. Un incendio en él se convierte en demandas de las salidas a partir del perfil de la zona: cada línea es


<a id="eq:pn_fire_risk"></a>

\[
Q = r\,A\,f\,F\tag{76}
\]


con la tasa $r$ del perfil, el área $A$ (la envolvente del tanque en llamas, el techo o el área del sello para la espuma, la superficie de una esfera), la fracción $f$ (la mitad de la envolvente de un vecino, por ejemplo) y un factor $F$ para el método de aplicación; los vecinos son los riesgos cuyas envolventes están dentro del espaciamiento del perfil, y las líneas suplementarias de espuma siguen al tanque más grande del dique. Cada línea lleva su duración, de modo que el agua y el concentrado del escenario son sus flujos por sus tiempos.

###### Verificación

Cada escenario se resuelve y se verifica frente al límite más estricto de los perfiles de sus zonas: el flujo y la presión de cada salida abierta, la presión máxima en la boquilla, las velocidades en las tuberías y en la succión de la bomba, el intervalo de presión de los hidrantes de un parque de tanques y la presión estática de la red en reposo, las bombas sobre sus curvas (la presión a caudal nulo, la carga al 150 % del flujo nominal frente al 65 % de la carga nominal, el NPSH en el punto de operación y al 150 % del flujo nominal, el punto nominal sobre la curva) , la bomba jockey, la reserva de incendio (la tabla del perfil, o el mayor flujo por duración de los escenarios) y el concentrado de espuma, el doble de la mayor necesidad cuando debe cubrir una recarga. El informe de cálculo (HTML o Markdown, en portugués o inglés, en unidades métricas o de EE. UU.) contiene las bases, el diagrama, la deducción de la demanda de cada riesgo, las tablas hidráulicas de cada escenario con los márgenes, las curvas de las bombas con sus puntos de operación, las verificaciones con sus fuentes y el bloque de firmas.

###### Evaluación de una red existente

Una prueba de flujo de hidrantes lee la presión estática en un manómetro y luego la presión residual mientras uno o más hidrantes descargan a caudales medidos. El flujo disponible a una presión residual de referencia sigue NFPA 291 :


<a id="eq:pn_fire_nfpa291"></a>

\[
Q_R = Q_F \left(\frac{h_R}{h_F}\right)^{0.54}\tag{77}
\]


con ambas caídas contadas desde la presión estática. Las pruebas calibran la red : las tuberías se agrupan (por antigüedad, material o área) y se ajusta un factor sobre el C de Hazen-Williams de cada grupo mediante Levenberg-Marquardt  sobre el logaritmo de los factores, de modo que la caída calculada desde la lectura estática hasta la residual coincida con la medida; la caída elimina los errores de elevación y de la curva de la bomba que comparten ambas lecturas. Si las pruebas no hacen circular agua por un grupo, este conserva su factor igual a uno. Una prueba anual de la bomba da el flujo, las presiones de succión y de descarga y la velocidad en cada punto; la carga neta suma la altura del manómetro y las cargas de velocidad, los puntos se corrigen a la velocidad de la curva con las leyes de afinidad ($Q \propto N$, $H \propto N^2$), se comparan con la curva del fabricante (NFPA 25 exige una investigación por debajo del 95 % de la curva de aceptación ) y se ajustan con una cuadrática que el solver puede usar en lugar de la curva del fabricante. Cuando la red no supera sus verificaciones, un estudio de mejora da el menor tamaño nominal que lleva cada tubería por debajo de su límite de velocidad y dos alternativas para las salidas que están por debajo de su presión: la relación de velocidad de las bombas de incendio que cumple todos los escenarios (por bisección, con los nuevos puntos de trabajo) o tuberías más grandes, un tamaño cada vez en la tubería con la mayor pérdida por fricción aguas arriba de la salida más desfavorable.

###### Importación y exportación

Los archivos de entrada de EPANET  entran en la red con sus uniones, embalses, tanques, tuberías (incluidas las válvulas de retención y las tuberías cerradas), bombas con sus curvas de carga, válvulas, demandas y emisores, y la red se escribe de vuelta como archivo de EPANET con las salidas abiertas de un escenario como demandas o emisores. Una tabla de zanjas de una hoja de cálculo (CSV o XLSX, con las tablas de tuberías, nodos, salidas y embalses) también construye la red. La red de un archivo de EPANET se resuelve aquí con una diferencia de hasta 3 mm respecto de las presiones que da EPANET en cada unión.

Un modelo de AFT Fathom (el archivo `.fth` de Fathom 12 y posteriores) se importa a partir de su escenario base. Las tuberías traen su longitud, diámetro interno, rugosidad o C de Hazen–Williams, las elevaciones de sus extremos y sus accesorios (codos y tes como longitudes equivalentes de NFPA 13 en tuberías de Hazen–Williams, y como valores K de Crane en las demás), y el factor de diseño de fricción de una tubería se convierte en longitud equivalente adicional. Las ramificaciones, las tes y las curvas se convierten en nodos, y la K de una curva pasa a la tubería que entra en ella. Los embalses y las presiones asignadas se convierten en embalses, y las descargas de aspersión y los rociadores se convierten en salidas con su factor K. Las bombas toman los polinomios de carga, eficiencia y NPSHR de la configuración que usa el modelo, las válvulas su K, las válvulas de control su modo y su punto de consigna, y los intercambiadores de calor entran como válvulas con el Kv de su curva de caída de presión. Los demás escenarios, las pérdidas en las tes y la transferencia de calor de los intercambiadores quedan fuera, y el informe de importación los enumera. En el ejemplo Hot Water System de Fathom, las válvulas de control de flujo mantienen 220 gal/min, las tres bombas funcionan entre el 82 % y el 85 % de su flujo de máxima eficiencia, y juntas consumen 5.668 hp frente a los 5.671 hp del ejemplo.

###### Dinámica

En una ejecución dinámica (Sección [Modo dinámico](#sec:pn_dynamic)), los presostatos actúan sobre las bombas de incendio: una bomba con presión de arranque inicia su retardo cuando la presión en su descarga cae por debajo del ajuste, una bomba jockey se detiene por encima de su presión de parada, y una bomba de incendio sin presión de parada sigue funcionando una vez arrancada, como exige NFPA 20 a un controlador automático. El presostato de una bomba de reserva se rearma cuando otra bomba restablece la presión antes de que termine su temporizador. Después de cada paso, los embalses se vacían según su caudal de salida sobre su área superficial, $\mathrm{d}L/\mathrm{d}t = -Q/A$, y los tanques de espuma según el concentrado dosificado; la ejecución registra los presostatos, los arranques y paradas, la reserva en su nivel mínimo y el concentrado agotado.

###### Geometría de la planta

Los planos, el modelo 3D y el alcance de las mangueras necesitan la red sobre la planta: una posición (este, norte y elevación, en m) en cada nodo y salida y un recorrido en cada tubería, que es la lista de sus vértices entre los dos nodos. Las posiciones provienen de un arreglo CAD (DXF, o DWG a través de CADCraft), donde las salidas se emparejan por la etiqueta de su bloque y los nodos por un texto junto a la línea, y la topología ubica los nodos que no tienen etiqueta. También provienen de isométricos de tuberías leídos por las herramientas CAD (*CAD Tools*), de las columnas X, Y y elevación de una hoja de cálculo de zanjas, de las coordenadas y los vértices de un archivo de EPANET, o de forma aproximada del diagrama de la red, y cada posición registra su procedencia. El plano de la planta contiene los contornos de las áreas protegidas, los edificios, los diques y los obstáculos. La verificación de geometría compara cada tubería con su recorrido: si la longitud hidráulica es menor que el recorrido, o si el cambio de elevación difiere de las elevaciones de sus nodos, la verificación marca la tubería, y las longitudes y los cambios de elevación pueden tomarse de los recorridos.

###### Alcance de las mangueras

La verificación del alcance de las mangueras cubre cada área protegida con una malla de puntos y comprueba si un hidrante o un carrete de manguera alcanza cada punto con su manguera más el chorro del perfil . Los puntos dentro del radio de una salida se verifican luego a lo largo del camino que puede seguir una manguera: la manguera sigue el camino más corto alrededor de los edificios, los obstáculos y los tanques, con una holgura en las esquinas, y el chorro cubre el último tramo recto a la vista del punto. Los diques no bloquean la manguera. La verificación informa la fracción de cada área que alcanzan las mangueras y las zonas que no alcanzan, con la salida más cercana y la longitud de manguera que falta, y la verificación rechaza una zona cuya área protegida no está alcanzada por completo.

###### Planos y modelos

La pestaña Documentos (*Documents*) de la ventana Protección contra incendios dibuja la red en CADCraft y SolidCraft, los programas de la extensión de herramientas CAD, y cada plano se guarda como DXF, DWG, PDF y PNG con un marco y un cuadro de rótulo:

- El P&ID simplificado se dibuja a partir del diagrama de la red. Cada tubería se convierte en una línea entre sus dos nodos con su número de línea, tamaño nominal y flecha de flujo, y el embalse, las bombas con sus puntos de trabajo, las válvulas, los proporcionadores y las salidas reciben sus símbolos. El P&ID es más fácil de leer si antes se ha ordenado el diagrama de forma ortogonal.

- El plano de hidrantes muestra el plano de la planta a una escala que cabe en la hoja, la red por tamaño, las salidas, el círculo de alcance de cada hidrante y las zonas que las mangueras no alcanzan, con la lista de salidas y el resumen de alcance.

- Los isométricos de línea toman cada línea (las tuberías con la misma etiqueta de línea, o un mismo tamaño entre puntos de ramificación) con su recorrido y sus dimensiones.

- Las hojas de datos cubren las bombas de incendio (punto nominal, caudal nulo, punto al 150 %, NPSH, accionamiento y presostatos), los proporcionadores, los embalses y las salidas.

- La lista de líneas y el cómputo de materiales dan las tuberías por tamaño y material, los codos a partir de los vértices del recorrido, las tes y reducciones en los nodos, las válvulas, los hidrantes, las mangueras y las boquillas, en XLSX y CSV.

- El modelo 3D se construye en SolidCraft (STEP, archivo de diseño e imágenes), con los flujos de un escenario en las líneas y una verificación de interferencias, y el modelo IFC4  lleva los resultados hidráulicos de cada elemento en un conjunto de propiedades.

###### Conjunto de documentos

El conjunto de documentos guarda todos los planos y modelos en una carpeta y los numera como un solo conjunto (la lista de planos, el P&ID, el plano de hidrantes, los isométricos, las hojas de datos, los modelos 3D e IFC y el cómputo de materiales), y el nombre de archivo de cada documento empieza con su número. La lista de planos se escribe en XLSX y CSV y se guarda en el archivo de la red, de modo que el informe de cálculo cita los planos en su propia sección. Los datos del cuadro de rótulo (proyecto, propietario, área, revisión, estado, los nombres de quien elaboró, revisó y aprobó, el prefijo de los números de documento y el idioma) también se guardan en el archivo de la red y figuran en cada hoja.

###### Golpe de ariete

La pestaña Water Hammer de la ventana Protección contra incendios ejecuta transitorios con el método de las características . Cada tubería se divide en secciones que una onda de presión cruza en un paso de tiempo $\Delta t$, y a lo largo de las características la presión piezométrica $P = p + \rho g z$ y el flujo $Q$ obedecen


<a id="eq:pn_moc"></a>

\[
P_i = C_P - B\,Q_i, \qquad P_i = C_M + B\,Q_i, \qquad B = \frac{\rho a}{A}\tag{78}
\]


donde $C_P$ y $C_M$ llevan los valores de las secciones vecinas en el paso anterior y la fricción del tramo. La fricción es la propia pérdida de Hazen-Williams o de Darcy-Weisbach de la tubería al flujo del momento, de modo que el estado estacionario del que parte el transitorio se conserva exactamente. La velocidad de onda de cada tubería es


<a id="eq:pn_wavespeed"></a>

\[
a = \sqrt{\frac{K/\rho}{1 + \dfrac{K}{E}\,\dfrac{D}{e}\,c_1}}\tag{79}
\]


con el módulo de compresibilidad $K$ del agua, el módulo $E$ y el espesor $e$ de la pared, y el factor $c_1$ de una tubería de pared gruesa anclada en toda su longitud, solo en su extremo aguas arriba o con juntas de dilatación . El paso de tiempo hace caber un número entero de secciones en cada tubería, y cada velocidad de onda cambia como máximo un 10 % para lograrlo. Una tubería mucho más corta que las demás se mueve como una columna de agua rígida.

Las bombas, las válvulas, las salidas, los proporcionadores y los dispositivos de protección son elementos concentrados entre los extremos de las tuberías. En cada paso, los nodos que unen los elementos y los flujos de esos elementos se resuelven juntos por el método de Newton. Donde la presión en una sección o en un nodo cae hasta la presión de vapor, se forma una cavidad de vapor discreta que colapsa cuando su volumen vuelve a cero (separación de columna). Una bomba sigue su propia curva en su zona normal mediante las leyes de afinidad. Fuera de la zona normal, sigue los datos publicados de cuatro cuadrantes de una bomba radial en la forma de Suter (velocidad específica 25, SI), y el desplazamiento que une las dos curvas se atenúa lejos de los bordes de la zona. Después de un disparo, la bomba se desacelera por su inercia, $I\,\mathrm{d}\omega/\mathrm{d}t = -T$; cuando no se da la inercia, se estima a partir de la potencia y la velocidad con las correlaciones de Thorley . La válvula de retención de la descarga se cierra cuando el flujo se invierte, de inmediato o tras un retardo, y una bomba que arranca acelera hasta su velocidad nominal en su tiempo de aceleración. Un recipiente de aire contiene un colchón de gas que sigue una ley politrópica detrás de un orificio con pérdidas distintas hacia el recipiente y desde él. Una válvula de aire deja entrar aire por su orificio de entrada cuando la presión cae por debajo de la atmosférica, y la bolsa de aire sale luego por el orificio de salida más pequeño; los flujos de aire son los de un orificio subsónico o con flujo bloqueado. Una válvula de alivio se abre por encima de su ajuste en su tiempo de apertura y descarga a la atmósfera.

Un caso parte de un escenario de incendio, con las salidas abiertas funcionando como emisores y con salidas cerradas o bombas detenidas al inicio cuando el caso las abre o las arranca. Generate Cases escribe, para cada zona, una falla eléctrica, el disparo de cada bomba de incendio en funcionamiento, el cierre de las salidas abiertas en 2 s y el inicio del incendio (las salidas se abren mientras las bombas de incendio arrancan después de sus retardos). Cada ejecución da la envolvente de presión de cada tubería, los historiales en los nodos, las velocidades y los flujos de las bombas y los estados de los dispositivos, y las verificaciones: la mayor presión frente a la presión admisible de cada tubería, las cavidades de vapor, las presiones por debajo de la atmosférica y las bombas que giran en sentido inverso. El informe de cálculo las incluye en su propia sección. Con un embalse, una tubería y una salida que se cierra, la sobrepresión es la de Joukowsky, $\rho a \Delta V$, más el empaquetamiento de la línea, y la onda vuelve después de $2L/a$. En una red mallada, las cargas coinciden con TSNet  dentro del 0.1 % de la oscilación.

##### Vista de la planta y diseñador de la planta {#sec:pn_plant_designer}

Cuando los nodos tienen posiciones en la planta (véase la geometría de la planta en la sección [Redes de agua contra incendios](#sec:pn_fire)), la Vista de la planta (*Plant View*) muestra la red sobre la planta en una proyección paralela que el usuario gira a su alrededor. El Diseñador de la planta (*Plant Designer*), en la misma ventana, permite al usuario dibujar la red sobre la planta con el ratón y luego construye o actualiza los bloques de la red a partir del dibujo. Ambos se abren desde el menú Herramientas (*Tools*) del diseñador de la red, tanto en la interfaz clásica como en la multiplataforma.

###### Vista de la planta

La vista orbita al arrastrar con el botón derecho, se desplaza al arrastrar con el botón central (o al arrastrar con el izquierdo desde un espacio vacío) y hace zoom con la rueda alrededor del cursor. Las teclas 1 a 4 la giran a las cuatro vistas isométricas, 5 a la planta, 6 y 7 a las elevaciones frontal y lateral, y Q y E la giran 90°; la vista pasa a la nueva dirección en una breve animación. Las líneas más alejadas del observador se desvanecen hacia el fondo, de modo que la profundidad se aprecia sin perspectiva. Las válvulas, las válvulas de control de presión, los chokes y los proporcionadores de espuma se dibujan en el plano de su tubería, como los dibuja un isométrico de tuberías, mientras que las bombas y los compresores miran al observador. Las tuberías pueden colorearse según el flujo, la velocidad o la caída de presión por longitud de la última resolución, y los nodos según su presión, en cinco bandas de una única rampa azul con una leyenda; los resultados también pueden provenir de un escenario de incendio, que la vista resuelve cuando el usuario lo elige. Una tarjeta en la esquina superior derecha enumera los atajos de ratón y de teclado de la herramienta en uso, y F1 la oculta. Un minimapa en la esquina inferior derecha muestra toda la red con la parte que está en pantalla, y al hacer clic en él la vista se mueve allí. Un doble clic en una tubería, un nodo o una salida abre su bloque en el diseñador de la red. La vista puede guardarse como imagen, y el informe de cálculo de una red de agua contra incendios incluye una vista isométrica con las etiquetas y los tamaños de las tuberías junto al diagrama de la red.

###### Dibujo en la malla de cubos

El diseñador dibuja sobre una malla de cubos cuyas aristas horizontales y verticales fija el usuario, y sobre un nivel de trabajo, que es un plano horizontal a un número entero de aristas verticales. Con la herramienta de tubería, el primer clic toma un punto: un punto existente del dibujo, un punto sobre una tubería (a un número entero de aristas desde su inicio, lo que crea allí una te) o un punto de la malla del nivel de trabajo. Al mover el ratón, el siguiente tramo sigue el eje hacia el que apunta el ratón, este-oeste, norte-sur o vertical, y su longitud se ajusta a aristas enteras de cubo. Cada clic fija un vértice y el trazado continúa desde él. Las teclas H y V mantienen el tramo horizontal o vertical, X, Y y Z lo mantienen en un eje, y PageUp y PageDown mueven el nivel de trabajo; el nivel de trabajo también sigue la altura del trazado, de modo que el siguiente punto después de un tramo vertical queda en la parte superior de él. Si se escribe un número durante un trazado y luego se pulsa Enter, el tramo toma exactamente esa longitud en metros. Si el tramo encuentra un punto existente en su eje, o cruza una tubería, termina allí y se une a la red, y el trazado finaliza; Esc, un clic derecho o un doble clic también finalizan el trazado.

Con la herramienta de selección, un clic selecciona un tramo de tubería, un punto o un elemento, y si se arrastra un punto, este se mueve a lo largo de un eje mientras sus tramos lo siguen. La tecla Delete elimina la selección, y cada edición puede deshacerse y rehacerse con Ctrl+Z y Ctrl+Y. La herramienta de colocación pone los bloques de la red en el dibujo: los hidrantes, carretes de manguera, monitores, boquillas de aspersión, rociadores, cámaras de espuma, embalses, fuentes y sumideros se ubican sobre un punto, y las bombas, válvulas, válvulas de control de presión, proporcionadores de espuma, chokes y compresores van dentro de la tubería bajo el ratón, en la dirección en que se dibujó la tubería. Una copia semitransparente del bloque muestra dónde lo pondría el clic.

###### Lápiz y propiedades

Las tuberías se dibujan con un lápiz: el tipo de tubería (tubería de agua o tubería multifásica), el tamaño, elegido entre los tamaños de pared estándar de ASME B36.10M de DN 15 a DN 600 o dado como diámetro interno, el material, la etiqueta de línea y el coeficiente de Hazen-Williams. Un panel a la izquierda de la ventana muestra el lápiz cuando no hay nada seleccionado y, en caso contrario, las propiedades de la selección: el lápiz, la longitud, la dirección y la etiqueta de un tramo de tubería; el tipo, la etiqueta, la longitud y la dirección de flujo de un bloque en línea; el tipo y la etiqueta de un elemento; y la posición de un punto. Cuando el usuario cambia la longitud de un tramo que no forma parte de un lazo, todo lo que está más allá del tramo se mueve con su extremo, de modo que los vértices siguientes siguen en escuadra.

###### Actualización de la red

Actualizar diagrama 2D (*Update 2D Diagram*) convierte el dibujo en bloques. Se coloca un nodo en cada extremo, ramificación, elemento y bloque en línea, y en cada punto donde cambia el lápiz; se coloca una tubería en cada trazado de tramos entre dos nodos, con sus vértices como recorrido. La conversión es incremental, porque cada elemento del dibujo conserva el nombre del bloque en el que se convirtió. Se crean los bloques de los elementos nuevos; los bloques ya existentes reciben su geometría, tamaño, material, etiqueta de línea y posición en la planta, y conservan todo lo demás que el usuario introdujo en ellos; se vuelven a cablear las conexiones que cambiaron; y los bloques de los elementos eliminados del dibujo se eliminan después de que el usuario confirma la lista. Una tubería de agua nueva toma su longitud y su cambio de elevación de su recorrido y cuenta cada vértice como un codo de 90°, con $K = 30 f_T$ de Crane TP-410 , sumado a la resistencia de sus accesorios. Si el dibujo no movió una tubería, esta conserva su longitud hidráulica, su cambio de elevación y sus codos, de modo que una red ubicada sobre un arreglo CAD, cuyas longitudes hidráulicas pueden diferir de los recorridos, puede ampliarse en el diseñador sin cambiar las tuberías que ya tenía. Una tubería nueva parte del embalse o de la fuente más cercanos, de modo que su flujo resulta positivo. Los bloques nuevos se colocan en el diagrama con la disposición ortogonal cuando el diagrama está vacío, o como una planta oblicua del dibujo. Leer la red (*Read Network*) hace lo contrario: reconstruye el dibujo a partir de las posiciones en la planta y los recorridos de la red después de cambios en el diagrama, como un solo paso que puede deshacerse.

Un trazado multifásico se convierte en una tubería de la red cuyo perfil hidráulico tiene una sección recta por tramo, con la longitud y el cambio de elevación del tramo y los diámetros del lápiz; los vértices van a los codos del bloque, que el modelo de gas compresible suma a la resistencia de sus accesorios. El perfil también conserva el azimut de cada tramo y el punto donde empieza el trazado, de modo que Dibujar en 2.5D (*Draw in 2.5D*) en el editor de perfil de la tubería y el modelo 3D lo dibujan donde la red lo tiene. Cuando el usuario solo cambia el lápiz de ese trazado, el perfil conserva las secciones y los incrementos que el usuario editó, y el diseñador lo reescribe solo cuando cambian el recorrido o el diámetro. Si la red del ejemplo de agua contra incendios se lee y se vuelve a convertir, conserva cada bloque, conexión, longitud, cambio de elevación, diámetro y accesorio, y se resuelve con los mismos flujos. La FluentAPI expone las mismas operaciones (`SetPlantPen`, `DrawPlantRun`, `PlacePlantBlock`, `UpdateFromPlantDrawing`, `ReadPlantDrawing` y `RenderPlantView`), y el ejemplo `Pipe Network - Plant Designer` se dibujó con ellas.

###### Importación de un isométrico

Importar isométrico (*Import Isometric*) dibuja un isométrico de tuberías en el diseñador. El archivo es o bien una lectura que CAD \> Importar isométrico (*CAD Tools \> Import Isometric*) guardó como JSON, o bien un PDF o una imagen que el Asistente de IA lee a través de la extensión de herramientas CAD (*CAD Tools*), tramo a tramo, con la dirección, la longitud y la subida de cada tramo y los accesorios que tiene. La línea empieza en el punto seleccionado cuando hay un punto seleccionado; si no, en las coordenadas escritas en la hoja; y si no, junto al dibujo en el nivel de trabajo; y se une al dibujo donde empieza o termina sobre un punto o una tubería. Cuando la hoja escribe ambos extremos, el diseñador avisa si los tramos terminan a más de 0.1 m de las coordenadas del extremo. Las tuberías nuevas toman el tamaño nominal de la hoja (con el diámetro exterior y el espesor de pared cuando los escribe), el material con una rugosidad absoluta típica y su coeficiente de Hazen-Williams de NFPA 13 para sistemas húmedos, y el número de línea como etiqueta de línea. Las válvulas de compuerta, de globo, de bola, de mariposa, de macho y de retención de clapeta, y las tes (flujo directo) van al coeficiente de accesorios del tramo en el que están, como $K = n f_T$ con los valores de Crane TP-410 , y una tubería formada por varios tramos suma sus coeficientes además de los codos de sus vértices. Un codo al final del último tramo se cuenta de la misma manera, mientras que los codos en los vértices se dejan a la conversión. Las válvulas de control se convierten en válvulas en línea en el medio de su tramo, en la dirección del flujo. La importación es un solo paso que puede deshacerse, y el informe enumera las piezas que no contó (filtros, placas de orificio) para que el usuario pueda introducir sus coeficientes. Cuando una línea ocupa varias hojas, el usuario elige todas las hojas juntas, o un PDF con una página por hoja, y el diseñador las une en una sola línea. Las hojas se ordenan según los números de hoja que escriben sus cuadros de rótulo, o en el orden dado cuando las hojas no los escriben, y sus tramos se suceden. El diseñador avisa cuando las hojas tienen números de línea o tamaños distintos, cuando una hoja no empieza donde termina la anterior (cuando ambas escriben sus coordenadas) y cuando falta una hoja de la línea. La FluentAPI hace lo mismo con `ImportPlantIsometric`.

##### Parámetros del modelo {#sec:pn_parameters}

###### Configuración del solver







| **Parámetro**               | **Símbolo**  | **Unidad** | **Predeterminado** |
|:----------------------------|:-------------|:-----------|:-------------------|
| Método del solver           | —            | —          | Newton nodal       |
| Iteraciones máximas         | $N_{\max}$ | —          | 1000               |
| Tolerancia de convergencia  | $\epsilon$ | —          | $10^{-4}$        |
| Extrapolación de Richardson | —            | —          | Desactivada        |



###### Parámetros del segmento de tubería







| **Parámetro** | **Símbolo** | **Unidad** | **Descripción** |
|:---|:---|:---|:---|
| Diámetro interno | $D$ | m | Diámetro interior de la tubería |
| Longitud | $L$ | m | Longitud del segmento |
| Rugosidad de la pared | $\varepsilon$ | m | Rugosidad absoluta |
| Ángulo de inclinación | $\theta$ | $^\circ$ | Ángulo respecto a la horizontal |
| Temperatura ambiente | $T_{\mathrm{amb}}$ | K | Temperatura del entorno |
| HTC global | $U_o$ | W m$^{-2}$ K$^{-1}$ | Referido al diámetro exterior |
| Incrementos por sección | — | — | Celdas en las que se recorre el segmento |
| Modelo de caída de presión | — | — | BB / LM / PA |
| Corrección de Joule-Thomson | — | — | Activada / Desactivada |
| Corrección de emulsión | — | — | Activada / Desactivada |
| Iteraciones máx. del segmento | — | — | Límite de convergencia por tubería |



###### Abreviaturas:

BB = Beggs & Brill; LM = Lockhart & Martinelli; PA = Petalas & Aziz; HTC = coeficiente de transferencia de calor.

##### Resultados informados {#sec:pn_results}

Para cada objeto de la red, el solver informa:







| **Magnitud**                       | **Símbolo**  | **Unidad**         |
|:-----------------------------------|:-------------|:-------------------|
| Flujo másico                       | $\dot{m}$  | kg s$^{-1}$      |
| Flujo molar                        | $\dot{n}$  | mol s$^{-1}$     |
| Flujo volumétrico                  | $\dot{V}$  | m$^3$ s$^{-1}$ |
| Presión (entrada/salida/media)     | $P$        | Pa                 |
| Temperatura (entrada/salida/media) | $T$        | K                  |
| Caída de presión                   | $\Delta P$ | Pa                 |
| Cambio de temperatura              | $\Delta T$ | K                  |



Para cada nodo, el solver también informa los residuos adimensionales de los balances de masa, presión y energía ($r_m$, $r_P$, $r_E$) como indicadores de convergencia. Una solución convergida de la red tiene los tres residuos por debajo de la tolerancia especificada $\epsilon$.

##### Informe de la red de tuberías {#sec:pn_report}

El elemento *Informe de la red de tuberías...* (*Pipe Network Report...*) en la parte superior del menú Herramientas (*Tools*) del diseñador abre la ventana de informes del diagrama de flujo en un informe llamado *Red de tuberías* (*Pipe Network*) seguido de la etiqueta del bloque. Si ese informe todavía no existe, DWSIM lo crea con las seis secciones de la red de tuberías, y si ya existe, la ventana lo selecciona, para que se conserven los cambios hechos en él. El informe funciona como los demás informes del diagrama de flujo: la ventana muestra una vista previa de las páginas, y *Exportar...* (*Export...*) lo guarda en PDF, Word (DOCX), Excel (XLSX), HTML, CSV o texto. En el archivo de Excel, cada tabla y cada gráfico recibe una hoja propia, de modo que los datos de la red pueden pasar directamente a una hoja de cálculo. Las seis secciones también están en la lista *Agregar...* (*Add...*) de cada informe del diagrama de flujo, para que un informe de simulación pueda mostrar las redes de tuberías junto al resto de la planta. Cuando el diagrama de flujo tiene más de una red, la opción *Red de tuberías* (*Pipe network*) de cada sección elige una de ellas o todas. El informe requiere una suscripción Premium o Premium+ activa.

- **Resumen de la red de tuberías** (*Pipe Network Summary*): el solver, el modelo de flujo, el estado de la última solución, los residuos de los balances de masa, presión y energía, el número de bloques de cada tipo y una tabla de los flujos que cruzan la frontera de la red. Esa tabla agrupa las fuentes, los sumideros y los demás bloques de frontera por tipo y termina con el total que entra y el total que sale de la red.

- **Diagrama de la red de tuberías** (*Pipe Network Diagram*): la imagen del diagrama, ajustada a la página. Si la imagen queda más grande cuando se gira 90 grados a la izquierda, la sección la gira, y la opción *Girar 90 grados a la izquierda* (*Turn 90 degrees to the left*) puede forzar o impedir el giro. La opción *Leyenda* (*Caption*) escribe un texto debajo de la imagen.

- **Bloques de la red de tuberías** (*Pipe Network Blocks*): una tabla para cada tipo de bloque (fuentes, segmentos de tubería, bombas, válvulas, dispositivos de alivio, etc.), con los bloques en columnas y sus propiedades en filas. La pestaña *Objetos* (*Objects*) elige los bloques, y la pestaña *Propiedades* (*Properties*) enumera las propiedades agrupadas por tipo, para que cada tipo tenga sus propias filas. Si un tipo no tiene una propiedad marcada, su tabla muestra las propiedades predeterminadas, y la opción *Todas las propiedades de cada bloque* (*Every property of each block*) las muestra todas.

- **Conexiones de la red de tuberías** (*Pipe Network Connections*): una fila para cada conexión entre un bloque y un nodo, con el flujo másico, molar y volumétrico, la presión, la temperatura, la fracción másica de vapor y la densidad de la corriente en el punto donde la conexión se une a su nodo.

- **Perfiles de la red de tuberías** (*Pipe Network Profiles*): un gráfico para cada segmento de tubería y variable, a lo largo de la longitud del segmento. Las variables son las mismas que en los gráficos de perfiles del diseñador, incluida la elevación.

- **Perfiles de trayectos de la red de tuberías** (*Pipe Network Path Profiles*): perfiles continuos a lo largo de trayectos formados por varios segmentos de tubería, con una curva para cada trayecto en el mismo gráfico, como en los gráficos de perfiles de varias ramas de los simuladores de pozos y de tuberías. La distancia en el eje horizontal va desde el inicio del primer segmento hasta el final del último.

Como una red puede tener cientos de segmentos de tubería, el informe de simulación predeterminado del diagrama de flujo deja desactivadas las dos secciones de perfiles. Están activadas en el informe que abre el diseñador, y también lo están cuando usted las agrega a un informe con *Agregar...*.

###### Trayectos:

Hay dos formas de indicar los trayectos de la sección *Perfiles de trayectos de la red de tuberías*. Cuando la opción *Trayectos* (*Paths*) está vacía, la sección toma los segmentos de tubería marcados en la pestaña *Objetos*, o todos ellos cuando no hay ninguno marcado, y los encadena en el sentido del flujo. Sigue el flujo desde cada segmento a través de los nodos y de los bloques que no son tuberías, como bombas, compresores, válvulas y estranguladores, hasta llegar al siguiente segmento marcado, por lo que los segmentos de un trayecto no necesitan tocarse entre sí. Un segmento que no tiene un segmento marcado aguas arriba inicia un trayecto. La opción *Trayectos* también puede enumerar los trayectos a mano: las etiquetas de los segmentos van en el orden del flujo, separadas por comas, y un punto y coma separa un trayecto del siguiente, como en `FL-W1, SUCTION, EXPORT; FL-W2, SUCTION, EXPORT`. Si una etiqueta no está en la red, o un segmento todavía no tiene resultados, el informe lo omite y escribe una advertencia. La sección comienza con una tabla de los trayectos, con sus segmentos y su longitud total, y luego dibuja un gráfico para cada variable marcada. La opción *Tabla de los puntos debajo de cada gráfico* (*Table of the points under each chart*) agrega los valores de cada curva debajo de su gráfico, y *Tamaño del gráfico* (*Chart size*) define el tamaño de los gráficos en la página.

##### Supuestos y limitaciones

1.  **Estado estacionario o cuasiestacionario**: el modelo no resuelve comportamientos transitorios como oscilaciones, golpe de ariete o inicio de flujo tapón (slug). Todos los flujos y presiones representan condiciones de estado estacionario promediadas en el tiempo. En una simulación dinámica, la red sigue resolviéndose en estado estacionario en cada paso, con las condiciones de contorno de ese instante ([Modo dinámico](#sec:pn_dynamic)); lo que cambia con el tiempo son los contornos y las posiciones de los actuadores, no el estado del fluido en la línea.

2.  **Flujo unidimensional**: cada segmento de tubería se trata como un elemento de flujo pistón 1-D. Se desprecian los gradientes radiales de temperatura y de concentración dentro de la sección transversal de la tubería.

3.  **Mezcla homogénea en las tuberías**: salvo que se seleccione una correlación bifásica rigurosa, las dos fases se tratan como una mezcla homogénea para la evaluación de propiedades. El deslizamiento entre fases se capta mediante las correlaciones de retención de los métodos de Beggs–Brill y Lockhart–Martinelli.

4.  **Sin condensación ni vaporización a lo largo de las tuberías por defecto**: el cambio de fase dentro de una tubería se tiene en cuenta solo cuando la opción de flash de equilibrio por segmento está habilitada. Sin ella, se supone constante la composición global de la corriente que entra en cada segmento.

5.  **Mezcla instantánea en los nodos**: se supone que las corrientes que se mezclan en un nodo de unión alcanzan el equilibrio termodinámico de forma instantánea. La separación de fases en los nodos no se modela; use un objeto *Separador* (*Separator*) para este fin.

6.  **Bomba/compresor/válvula adiabáticos por defecto**: los efectos térmicos en los elementos de bomba, compresor y válvula siguen los supuestos estándar de las operaciones unitarias base de DWSIM.

7.  **Composición única en toda la red**: actualmente la red no admite reacciones. Los cambios de composición solo se producen por el equilibrio de fases en separadores o en tuberías con el flash de equilibrio habilitado.

8.  **Discretización espacial**: el avance por incrementos a lo largo de una tubería es de primer orden, por lo que el número de incrementos en que se divide un segmento es un ajuste de precisión y no solo una resolución del informe. En flujo multifásico, el caudal calculado puede variar algunos puntos porcentuales entre una discretización gruesa y una convergida, y en una red de ese tipo ese error es mayor que cualquiera de las tolerancias numéricas. Refine un segmento hasta que la respuesta deje de cambiar, o active la extrapolación de Richardson descrita en [Solver de la red](#sec:solver). Una línea de líquido monofásico no se ve afectada, porque su gradiente es prácticamente constante a lo largo de la tubería.

9.  **Rango de las correlaciones de caída de presión**: las correlaciones empíricas (Beggs–Brill, Lockhart–Martinelli) se desarrollaron a partir de conjuntos de datos en rangos específicos de presión, velocidad y propiedades del fluido. La extrapolación fuera de estos rangos puede reducir la precisión. El modelo mecanicista de Petalas–Aziz tiene, en general, una aplicabilidad más amplia.

##### Procedimiento de solución numérica

1.  Se analiza la topología de la red: se identifican todos los objetos, conexiones, fuentes, sumideros y nodos.

2.  Se verifican los grados de libertad: se cuentan las condiciones de contorno independientes frente a las presiones y caudales desconocidos.

3.  Se inicializan las condiciones de todas las corrientes internas propagando los valores de contorno desde las fuentes a través de la red.

4.  Se formula el vector de variables de decisión $\mathbf{x}$ con las presiones y/o caudales de las fuentes transformados logarítmicamente ([64](#eq:log_transform)).

5.  En cada iteración del solver:

    1.  Se recuperan los valores físicos $v_i = s_i\,e^{x_i}$.

    2.  Se asignan los valores recuperados a las corrientes de fuente correspondientes.

    3.  Se calculan secuencialmente todos los bloques de la red: tuberías, bombas, compresores, válvulas, separadores.

    4.  Se ensamblan los residuos de los nodos $r_{m,k}$, $r_{P,k}$, $r_{E,k}$ ([50](#eq:mass_balance)–[52](#eq:energy_balance)).

    5.  Se evalúa la función objetivo $F(\mathbf{x})$ ([65](#eq:objective)).

6.  Se continúa hasta que $F < \epsilon^2$ o hasta alcanzar el número máximo de iteraciones $N_{\max}$.

7.  Se actualizan los resultados de todos los objetos de la red y se informa el estado de convergencia.

##### Flujo de trabajo típico

1.  Abra un diagrama de flujo nuevo o existente de DWSIM y agregue el bloque *Red de tuberías* (*Pipe Network*) desde la paleta de operaciones unitarias.

2.  Haga doble clic en el bloque para abrir el editor de lienzo de la red.

3.  Arrastre objetos *Fuente* (*Source*) y *Sumidero* al lienzo y especifique sus condiciones de frontera (presión, caudal y composición). La composición de las corrientes se hereda de las corrientes de materia de DWSIM conectadas.

4.  Agregue objetos *Tubería* (*Pipe*), *Nodo* (*Node*), *Bomba* (*Pump*) y otros según sea necesario para construir la topología de la red. Conecte los objetos dibujando vínculos entre los puertos de entrada y de salida.

5.  Para cada segmento de tubería, especifique la geometría (diámetro, longitud, rugosidad, ángulo), las condiciones térmicas (temperatura ambiente, coeficiente global de transferencia de calor) y la correlación de caída de presión preferida.

6.  Seleccione el método del solver y los ajustes de convergencia en la pestaña **Solver**.

7.  Vuelva al diagrama de flujo principal y ejecute la simulación. El solver itera hasta que la función objetivo cae por debajo de la tolerancia de convergencia o se alcanza el límite de iteraciones.

8.  Inspeccione los resultados abriendo el editor de la red: cada objeto muestra sus resultados de presión, temperatura y flujo, y los nodos muestran sus residuos de balance como indicadores de convergencia.

9.  Para una red de antorcha, siga la Sección [Redes de antorcha y de alivio](#sec:pn_flare): use *Verificar la red de antorcha existente (verificación)* (*Rate Existing Flare Network (Rating)*) para comprobar una red que ya está construida, o *Dimensionar la red de antorcha* para encontrar los tamaños de una nueva.

10. Para llevar la red convergida a una ejecución dinámica, establezca las corrientes de frontera con una especificación de flujo, dé a los bloques accionados una constante de tiempo en sus editores, revise la pestaña **Dinámica** (*Dynamics*) del editor de la red y manéjela desde el Administrador de dinámica (*Dynamics Manager*) del diagrama de flujo ([Modo dinámico](#sec:pn_dynamic)).

#### Orificio de restricción {#sec:restriction_orifice}

##### Descripción general

La operación unitaria **Restriction Orifice** modela una placa de orificio concéntrica de borde afilado instalada en una tubería de gas. El bloque cumple dos funciones a la vez: actúa como *elemento de restricción de flujo* al imponer una caída de presión permanente especificada por el usuario a la parte de la corriente que pasa por el orificio, y como *divisor de flujo* al enviar la fracción restante del flujo de entrada a una salida de bypass a la presión de entrada original.

El coeficiente de descarga sigue la norma **ISO 5167-2** para placas de orificio concéntricas con tomas en las esquinas . Un factor de expansión por compresibilidad $Y$ tiene en cuenta los cambios de densidad del gas a través del orificio. Hay dos modos de operación disponibles: el *modo de dimensionamiento* (calcula el diámetro del orificio para un caudal objetivo) y el *modo de operación* (calcula el caudal real a través de un orificio conocido).

##### Topología de las corrientes







| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Puerto de entrada 1 (*Inlet Port 1*) | Entrada (materia) | Corriente de gas aguas arriba a $P_1$, $T_1$ |
| Puerto de salida 1 (*Outlet Port 1*) | Salida (materia) | Corriente a través del orificio a $P_2 = P_1 - \Delta P_{\mathrm{perm}}$ |
| Puerto de salida 2 | Salida (materia) | Corriente de bypass a $P_1$ |



La corriente de entrada debe ser 100 % fase vapor. Ambas corrientes de salida heredan la composición y la temperatura de la entrada; solo se modifican el flujo másico y la presión de la Salida 1.

##### Modos de cálculo

1.  **Modo de dimensionamiento** (`SizingMode = True`): el usuario especifica el diámetro interno de la tubería $D$, la caída de presión permanente $\Delta P_{\mathrm{perm}}$ y el flujo másico *objetivo* $\dot{m}_{\mathrm{spec}}$; el modelo itera para hallar el diámetro de orificio requerido $d_o$.

2.  **Modo de operación** (`SizingMode = False`): el usuario especifica $D$, $\Delta P_{\mathrm{perm}}$ y el diámetro del orificio $d_o$; el modelo itera para hallar el caudal volumétrico real $Q$ (y, por lo tanto, el flujo másico $\dot{m}$) a través del orificio.

##### Geometría del orificio

La relación de diámetros (relación beta) es


<a id="eq:ro_beta"></a>

\[
\beta = \frac{d_o}{D}\tag{80}
\]


y el área de la sección transversal del orificio es


<a id="eq:ro_area"></a>

\[
A_o = \frac{\pi d_o^2}{4}\tag{81}
\]


##### Relaciones de presión

El usuario especifica la caída de presión *permanente* (irrecuperable) $\Delta P_{\mathrm{perm}}$. La presión diferencial entre las tomas del orificio, $\Delta P_o$, se relaciona con la pérdida permanente mediante


<a id="eq:ro_dp"></a>

\[
\Delta P_o = \frac{\Delta P_{\mathrm{perm}}}{1 - \beta^2}\tag{82}
\]


La presión aguas abajo en la Salida 1 es


<a id="eq:ro_P2"></a>

\[
P_2 = P_1 - \Delta P_{\mathrm{perm}}\tag{83}
\]


y la relación de presiones que se usa en el cálculo del factor de expansión es


<a id="eq:ro_Pi"></a>

\[
\Pi = \frac{P_2}{P_1}\tag{84}
\]


##### Número de Reynolds del orificio

El número de Reynolds se basa en el diámetro del orificio y en las condiciones locales del flujo:


<a id="eq:ro_Re"></a>

\[
Re = \frac{\dot{m}\,d_o}{A_o\,\mu}\tag{85}
\]


donde $\mu$ (Pa s) es la viscosidad dinámica de la fase gaseosa evaluada en las condiciones de entrada.

##### Coeficiente de descarga (ISO 5167-2, tomas en las esquinas)

El coeficiente de descarga $C$ se calcula con la correlación de ISO 5167-2 para **tomas en las esquinas** ($L_1 = L_2 = 0$) . Primero se evalúa el parámetro auxiliar de rugosidad:


<a id="eq:ro_A1"></a>

\[
A_1 = \left(\frac{19000\,\beta}{Re}\right)^{0.8}\tag{86}
\]


Los tres componentes aditivos de $C$ son:

###### Término base $c_1$



<a id="eq:ro_c1"></a>

\[
c_1 = 0.5961
        + 0.0261\beta^2
        - 0.216\beta^8
        + 0.000521\!\left(\frac{10^6\beta}{Re}\right)^{\!0.7}
        + \left(0.0188 + 0.0063 A_1\right)\beta^{3.5}
          \left(\frac{10^6}{Re}\right)^{\!0.3}\tag{87}
\]


###### Término de recuperación de presión de las tomas en las esquinas $c_2$

Para tomas en las esquinas, los coeficientes de posición de las tomas de ISO 5167-2 valen cero, lo que da


<a id="eq:ro_c2"></a>

\[
c_2 = (0.043 + 0.080 - 0.123)(1 - 0.11 A_1)
          \frac{\beta^4}{1-\beta^4} = 0\tag{88}
\]


###### Corrección por orificio pequeño $c_3$



<a id="eq:ro_c3"></a>

\[
c_3 = \begin{cases}
        0.011(0.75 - \beta)
        \!\left(2.8 - \dfrac{d_o\,[\text{mm}]}{25.4}\right) &
        d_o < 71.12\ \text{mm} \\[8pt]
        0 & d_o \geq 71.12\ \text{mm}
    \end{cases}\tag{89}
\]


###### Coeficiente de descarga combinado



<a id="eq:ro_C"></a>

\[
C = c_1 + c_2 + c_3 = c_1 + c_3\tag{90}
\]


Los valores típicos están en el rango $0.60 < C < 0.75$ para $0.10 < \beta < 0.75$ y $Re > 5\times10^3$.

##### Factor de expansión (ISO 5167-2)

El factor de expansión $Y$ corrige la reducción de la densidad del gas cuando este se acelera a través del orificio . Se usan dos subcorrelaciones según la relación de presiones $\Pi$:

###### Flujo subsónico ($\Pi \geq 0.63$) {#flujo-subsónico-pi-geq-0.63}



<a id="eq:ro_Y_sub"></a>

\[
Y = 1 - \frac{1-\Pi}{\kappa}\left(0.41 + 0.35\beta^4\right)\tag{91}
\]


###### Caída de presión elevada ($\Pi < 0.63$) {#caída-de-presión-elevada-pi-0.63}



<a id="eq:ro_Y_hi"></a>

\[
Y = 1 - \frac{0.4604}{\kappa}
          - \frac{0.413}{\kappa}\beta^4
          + \left(0.49 + 0.45\beta^4\right)\frac{\Pi}{\kappa}\tag{92}
\]


En ambas ecuaciones, $\kappa = C_p/C_v$ es el exponente isentrópico del gas evaluado en las condiciones de entrada. Para un fluido incompresible, $Y \to 1$.

##### Ecuación fundamental de flujo

Al combinar todos los factores, el caudal volumétrico a través del orificio es


<a id="eq:ro_Q"></a>

\[
Q = A_o\,C\,Y\,\sqrt{\frac{2\,\Delta P_o}{\rho_1}}\tag{93}
\]


y el flujo másico correspondiente es


<a id="eq:ro_mdot"></a>

\[
\dot{m} = \rho_1\,Q\tag{94}
\]


donde $\rho_1$ (kg m$^{-3}$) es la densidad de la fase gaseosa en la entrada.

##### Procedimiento de solución iterativo

Como $C$ depende de $Re$ y $Re$ depende de $\dot{m}$ (o de $d_o$), el sistema se resuelve por iteración de punto fijo.

###### Modo de dimensionamiento

Al despejar $d_o$ de [93](#eq:ro_Q) se obtiene la actualización de la iteración:


<a id="eq:ro_iter_sizing"></a>

\[
d_o^{(k+1)} = \left[
        \frac{4Q_{\mathrm{spec}}}{\pi\,C^{(k)}\,Y^{(k)}}
        \sqrt{\frac{\rho_1}{2\,\Delta P_o^{(k)}}}
    \right]^{1/2}\tag{95}
\]


donde $Q_{\mathrm{spec}} = \dot{m}_{\mathrm{spec}}/\rho_1$.

###### Modo de operación

Al sustituir el valor fijo de $d_o$ directamente en [93](#eq:ro_Q) se obtiene la actualización:


<a id="eq:ro_iter_op"></a>

\[
Q^{(k+1)} = A_o\,C^{(k)}\,Y^{(k)}
                \sqrt{\frac{2\,\Delta P_o}{\rho_1}}\tag{96}
\]


###### Convergencia

Ambos modos iteran hasta que el cambio absoluto de la variable principal queda por debajo de $10^{-8}$ (m para $d_o$; m$^3$ s$^{-1}$ para $Q$):


<a id="eq:ro_conv"></a>

\[
\left|x^{(k+1)} - x^{(k)}\right| < 10^{-8}\tag{97}
\]


La iteración se limita a 100 pasos; la convergencia suele alcanzarse en 5–15 iteraciones.

##### Asignación de las corrientes de salida

Después de la convergencia, las dos corrientes de salida se definen de la siguiente manera:







| **Propiedad** | **Salida 1 (a través del orificio)** | **Salida 2 (bypass)** |
|:---|:---|:---|
| Flujo másico | $\dot{m}$ | $\dot{m}_{\mathrm{in}} - \dot{m}$ |
| Presión | $P_2 = P_1 - \Delta P_{\mathrm{perm}}$ | $P_1$ |
| Temperatura | $T_1$ (adiabática) | $T_1$ |
| Composición | Igual que la entrada | Igual que la entrada |
| Especificación del flash | Presión & entalpía | — |



Una restricción física impone $\dot{m} \le \dot{m}_{\mathrm{in}}$; se lanza una excepción si el caudal calculado o especificado supera el de la entrada.

##### Parámetros del modelo {#parámetros-del-modelo}







| **Parámetro** | **Símbolo** | **Unidad** | **Valor predeterminado** |
|:---|:---|:---|:---|
| Diámetro interno de la tubería | $D$ | m | 0.0254 |
| Caída de presión permanente | $\Delta P_{\mathrm{perm}}$ | Pa | 0 |
| Diámetro del orificio | $d_o$ | m | 0.005 |
| Flujo másico objetivo (dimensionamiento) | $\dot{m}_{\mathrm{spec}}$ | kg s$^{-1}$ | 0 |
| Modo de dimensionamiento | — | — | True |



##### Resultados informados {#resultados-informados}







| **Magnitud**                             | **Símbolo**       | **Unidad**    |
|:-----------------------------------------|:------------------|:--------------|
| Relación beta                            | $\beta$         | —             |
| Área del orificio                        | $A_o$           | m$^2$       |
| Número de Reynolds                       | $Re$            | —             |
| Coeficiente de descarga                  | $C$             | —             |
| Factor de expansión                      | $Y$             | —             |
| Caída de presión en el orificio          | $\Delta P_o$    | Pa            |
| Relación de presiones                    | $\Pi = P_2/P_1$ | —             |
| Diámetro del orificio (dimensionamiento) | $d_o$           | m             |
| Flujo másico (operación)                 | $\dot{m}$       | kg s$^{-1}$ |



##### Supuestos y limitaciones

1.  **Solo fase gaseosa**: la corriente de entrada debe ser 100 % vapor. Las corrientes líquidas o bifásicas se rechazan con un mensaje de error.

2.  **Tomas en las esquinas**: el coeficiente de descarga se evalúa para la geometría de tomas en las esquinas ($L_1 = L_2 = 0$). El término de recuperación de presión $c_2$ se anula idénticamente en esta configuración ([88](#eq:ro_c2)).

3.  **Rango de aplicabilidad de ISO 5167**: la correlación está validada para $0.10 < \beta < 0.75$ y $Re > 4000$ (flujo turbulento). Los resultados fuera de estos rangos no son fiables.

4.  **Flujo subsónico**: el modelo no incluye un límite de flujo crítico (sónico). Las correlaciones del factor de expansión suponen $\Pi > 0$; para caídas de presión muy elevadas ($\Pi \to 0$), el modelo puede no converger o puede producir resultados sin sentido físico.

5.  **Adiabático, sin corrección de Joule-Thomson**: la temperatura de salida es igual a la temperatura de entrada. La caída de temperatura isentrópica a través del orificio no se calcula.

6.  **Propiedades de entrada constantes**: la densidad $\rho_1$, la viscosidad $\mu$ y el exponente isentrópico $\kappa$ se evalúan una sola vez en las condiciones de entrada y se mantienen fijos durante la iteración.

7.  **Sin efectos de aletas ni de longitud de descarga**: el modelo es aplicable estrictamente a una placa delgada de borde afilado. Las toberas, los elementos venturi o los orificios de taladro largo requieren otros coeficientes.

8.  **Se supone una tubería horizontal**: no se aplica una corrección por altura gravitacional.

9.  **Requisito Premium**: la rutina de cálculo requiere una suscripción activa de DWSIM Premium Supporter.

##### Flujo de trabajo típico

1.  Conecte una corriente de materia de gas al **Puerto de entrada 1** (*Inlet Port 1*) y dos corrientes de materia al **Puerto de salida 1** (*Outlet Port 1*) (flujo restringido) y al **Puerto de salida 2** (bypass).

2.  En la pestaña **Parámetros** (*Parameters*), introduzca el diámetro interno de la tubería y la caída de presión permanente.

3.  *Modo de dimensionamiento*: active *Modo de dimensionamiento* (*Sizing Mode*), introduzca el flujo másico deseado y ejecute la simulación. Lea el diámetro de orificio calculado en los resultados.

4.  *Modo de operación*: desactive *Modo de dimensionamiento*, introduzca el diámetro de orificio obtenido en la etapa de diseño y ejecute la simulación. Lea el flujo real a través del orificio y el flujo de bypass en las corrientes de salida.

5.  Verifique que $\beta$ esté entre 0.10–0.75 y que $Re > 4000$ en el panel de resultados; ajuste la geometría si es necesario.

#### Intercambiador de calor avanzado {#sec:ahx}

##### Descripción general

El **Intercambiador de calor avanzado** (*Advanced Heat Exchanger*) es un modelo riguroso de intercambiador de calor de carcasa y tubos que realiza una integración incremental (zona por zona) de la transferencia de calor y de la caída de presión a lo largo del intercambiador. A diferencia del intercambiador de calor estándar de DWSIM, esta operación unitaria evalúa las propiedades termofísicas locales en cada incremento de integración, trata los cambios de fase (condensación y vaporización) tanto del lado de la carcasa como del de los tubos, y usa el método completo de Bell–Delaware  para los cálculos termohidráulicos del lado de la carcasa.

Hay cuatro modos de cálculo disponibles:

- **Evaluando** (*Rating*): calcula la carga térmica, las temperaturas de salida y las caídas de presión a partir de una geometría totalmente especificada.

- **Diseño** (*Design*): dimensiona el intercambiador (número de tubos y diámetro de la carcasa) para alcanzar una temperatura de salida especificada.

- **Simulación** (*Simulation*): usa un coeficiente global $U$ suministrado por el usuario para calcular la carga térmica y las temperaturas de salida.

- **Factor de ensuciamiento** (*Fouling Factor*): calcula de forma inversa la resistencia global por ensuciamiento a partir de temperaturas de entrada y salida conocidas.

##### Topología de las corrientes







| **Puerto**    | **Sentido**       | **Descripción**                        |
|:--------------|:------------------|:---------------------------------------|
| Hot Side In   | Entrada (materia) | Corriente de entrada del lado caliente |
| Cold Side In  | Entrada (materia) | Corriente de entrada del lado frío     |
| Hot Side Out  | Salida (materia)  | Corriente de salida del lado caliente  |
| Cold Side Out | Salida (materia)  | Corriente de salida del lado frío      |



Cualquiera de los fluidos puede asignarse al lado de la carcasa o al lado de los tubos mediante los ajustes `Shell_Fluid` y `Tube_Fluid`.

##### Geometría {#sec:ahx:geometry}

La geometría del intercambiador se define en la clase de datos `STHXPropertiesAdvanced`. Los principales datos de entrada del usuario son:

###### Parámetros de la carcasa

Diámetro interior de la carcasa $D_s$ (mm), número de pasos por la carcasa, número de carcasas en serie, designación TEMA del tipo de carcasa, tipo de deflector (segmentado simple, segmentado doble o sin tubos en la ventana), corte del deflector $B_c$ (%), espaciado central de los deflectores $L_b$ (m), espaciados de los deflectores de entrada y de salida $L_{bi}$ y $L_{bo}$ (m), holgura diametral entre carcasa y deflector $D_{sb}$ (mm), número de pares de tiras de sellado $N_{ss}$ y factor de ensuciamiento del lado de la carcasa $R_{f,s}$ (m$^2$ K/W).

###### Parámetros de los tubos

Diámetro exterior de los tubos $d_o$ (mm), diámetro interior $d_i$ (mm), longitud de los tubos $L_t$ (m), número de tubos $N_t$, pasos por los tubos $N_{tp}$, paso entre tubos $P_t$ (mm), disposición de los tubos (30° triangular, 90° cuadrada, 60° triangular rotada o 45° cuadrada rotada), conductividad térmica de la pared del tubo $k_w$ (W/m K), rugosidad interior $\varepsilon$ (mm), holgura entre tubo y deflector $d_{tb}$ (mm) y factor de ensuciamiento del lado de los tubos $R_{f,t}$ (m$^2$ K/W).

###### Parámetros de las boquillas

Diámetros interiores de las boquillas de entrada/salida del lado de la carcasa y de entrada/salida del lado de los tubos (mm).

###### Magnitudes derivadas

Las siguientes magnitudes intermedias se calculan una sola vez a partir de los datos del usuario :


<a id="eq:ahx:Dotl"></a><a id="eq:ahx:Dctl"></a><a id="eq:ahx:Nb"></a><a id="eq:ahx:Sm"></a><a id="eq:ahx:Asb"></a><a id="eq:ahx:Atb"></a>

\[
\begin{align}
  D_\mathit{otl}  &= D_s - D_{sb},                              \tag{98} \\
  D_\mathit{ctl}  &= D_\mathit{otl} - d_o,                      \tag{99} \\
  N_b              &= \left\lfloor\frac{L_t - L_{bi} - L_{bo}}{L_b}\right\rfloor + 1,  \tag{100} \\
  S_m              &= L_b\left(D_s - D_\mathit{otl} + D_\mathit{ctl}\,\frac{P_t' - d_o}{P_t'}\right),  \tag{101} \\
  A_\mathit{sb}    &= \pi\,D_s\,\frac{D_{sb}}{2}\,(1 - B_c),   \tag{102} \\
  A_\mathit{tb}    &= \frac{\pi}{4}\bigl[(d_o + d_{tb})^2 - d_o^2\bigr]\,N_t\,(1-F_w),  \tag{103}
\end{align}
\]


donde $P_t'$ es el paso efectivo (ajustado para disposiciones rotadas), $F_w$ es la fracción de tubos en la zona de ventana y $S_m$ es el área de flujo cruzado en la línea central del haz.

El área total exterior de transferencia de calor es:


<a id="eq:ahx:area"></a>

\[
A = N_t\,\pi\,d_o\,L_t.\tag{104}
\]


##### Integración incremental (modo de evaluación) {#sec:ahx:rating}

El intercambiador se divide en $N$ incrementos de igual área. En cada incremento $k$, las propiedades termofísicas locales (densidad, viscosidad, conductividad térmica, capacidad calorífica, fracción de vapor) se evalúan mediante un flash presión–temperatura en las condiciones locales. La carga térmica local es:


<a id="eq:ahx:dQ"></a>

\[
\delta Q_k = U_k\,\delta A\,\Delta T_k,\tag{105}
\]


donde $U_k$ es el coeficiente global local, $\delta A = A/N$ es el área incremental y $\Delta T_k = T_{h,k} - T_{c,k}$ es la diferencia de temperatura local.

Después de cada incremento, las nuevas entalpías son:


<a id="eq:ahx:Hh"></a><a id="eq:ahx:Hc"></a>

\[
\begin{align}
  H_{h,k+1} &= H_{h,k} - \frac{\delta Q_k}{\dot{m}_h}, \tag{106} \\
  H_{c,k+1} &= H_{c,k} + \frac{\delta Q_k}{\dot{m}_c}, \tag{107}
\end{align}
\]


y las temperaturas locales se recuperan mediante un flash presión–entalpía. La iteración se repite hasta que la carga térmica total $Q = \sum_k \delta Q_k$ converge.

##### Transferencia de calor del lado de la carcasa (método de Bell–Delaware) {#sec:ahx:belldelaware}

###### Coeficiente ideal de flujo cruzado

El coeficiente de transferencia de calor ideal (sin corregir) del lado de la carcasa se calcula con la correlación del factor $j$ de Taborek :


<a id="eq:ahx:hid"></a>

\[
h_\mathit{id} = j_i\,\frac{c_p\,G_s}{\Pr^{2/3}}
                  \left(\frac{\mu}{\mu_w}\right)^{0.14},\tag{108}
\]


donde $G_s = \dot{m}_s / S_m$ es la velocidad másica del lado de la carcasa, $\Pr$ es el número de Prandtl, $\mu/\mu_w$ es la corrección por viscosidad, y el factor $j$ es:


<a id="eq:ahx:ji"></a>

\[
j_i = a_1\left(\frac{1.33}{P_t/d_o}\right)^{a}\,\Re_s^{a_2},
  \qquad
  a = \frac{a_3}{1 + 0.14\,\Re_s^{a_4}},\tag{109}
\]


con las constantes $a_1$–$a_4$ tabuladas por Taborek para cada disposición de tubos y rango de número de Reynolds ($\Re_s = d_o\,G_s/\mu$).

###### Factores de corrección

El coeficiente real del lado de la carcasa es:


<a id="eq:ahx:hs"></a>

\[
h_s = h_\mathit{id}\,J_c\,J_l\,J_b\,J_s\,J_r,\tag{110}
\]


donde los cinco factores de corrección de Bell–Delaware tienen en cuenta los siguientes efectos:







| **Factor** | **Descripción** |
|:---|:---|
| $J_c = 0.55 + 0.72\,F_c$ | Corrección por corte del deflector; $F_c$ es la fracción de tubos en la zona de flujo cruzado. |
| $J_l$ | Corrección por fugas en los deflectores para las corrientes de holgura carcasa–deflector ($A_{sb}$) y tubo–deflector ($A_{tb}$). |
| $J_b = \exp\!\bigl[-C_{bh}\,F_{sbp}\,(1 - (2N_{ss}/N_{cl})^{1/3})\bigr]$ | Corrección por bypass del haz; $C_{bh} = 1.35$ (laminar) o $1.25$ (turbulento); $F_{sbp}$ es la fracción de bypass; $N_{ss}$ es el número de pares de tiras de sellado. |
| $J_s$ | Corrección por espaciado desigual de los deflectores, para los espaciados de entrada/salida frente al central. |
| $J_r$ | Corrección por flujo laminar ($\Re_s < 100$) para gradientes de temperatura adversos. |



##### Transferencia de calor del lado de los tubos {#sec:ahx:tubeside}

El coeficiente monofásico del lado de los tubos se calcula con la correlación de Gnielinski  en el régimen turbulento ($\Re \geq 10\,000$), con la correlación de Sieder–Tate  en el régimen laminar ($\Re \leq 2300$) y con una interpolación lineal en la zona de transición:

###### Gnielinski (turbulento)



<a id="eq:ahx:gnielinski"></a>

\[
\Nu = \frac{(f/8)\,(\Re - 1000)\,\Pr}
             {1 + 12.7\,\sqrt{f/8}\,(\Pr^{2/3} - 1)}
       \left(\frac{\mu}{\mu_w}\right)^{0.14},\tag{111}
\]


donde $f = (0.79\ln\Re - 1.64)^{-2}$ es el factor de fricción de Petukhov.

###### Sieder–Tate (laminar)



<a id="eq:ahx:sieder"></a>

\[
\Nu = \max\!\left(3.66,\; 1.86\,\Gz^{1/3}\left(\frac{\mu}{\mu_w}\right)^{0.14}\right),\tag{112}
\]


donde $\Gz = \Re\,\Pr\,(d_i/L_t)$ es el número de Graetz.

##### Correlaciones bifásicas {#sec:ahx:twophase}

###### Detección del régimen de flujo

En cada incremento de integración, las fracciones de vapor locales de ambos lados se comparan con las del incremento anterior para clasificar el régimen de flujo como líquido monofásico, vapor monofásico, en condensación, en vaporización o bifásico (calidad sin cambios). Luego se selecciona la correlación bifásica adecuada.

###### Parámetro de Lockhart–Martinelli

Varias correlaciones usan el parámetro de Martinelli turbulento–turbulento:


<a id="eq:ahx:Xtt"></a>

\[
X_\mathit{tt} = \left(\frac{1-x}{x}\right)^{0.9}
                  \left(\frac{\rho_V}{\rho_L}\right)^{0.5}
                  \left(\frac{\mu_L}{\mu_V}\right)^{0.1},\tag{113}
\]


donde $x$ es la calidad local del vapor.

###### Condensación del lado de la carcasa

El coeficiente de condensación del lado de la carcasa se toma como el máximo entre una contribución controlada por la gravedad (película de Nusselt) y una contribución controlada por el esfuerzo cortante (McNaught/Boyko–Kruzhilin) :


<a id="eq:ahx:nusselt_cond"></a><a id="eq:ahx:mcnaught"></a>

\[
\begin{align}
  h_\mathrm{grav} &= 0.725\left[\frac{\rho_L(\rho_L - \rho_V)\,g\,h_{fg}\,k_L^3}
                     {N_r\,\mu_L\,d_o\,\Delta T_\mathrm{film}}\right]^{0.25},
                     \tag{114} \\
  h_\mathrm{shear} &= h_{L}\sqrt{\frac{\rho_L}{\rho_\mathit{TP}}},
                     \tag{115}
\end{align}
\]


donde $N_r$ es el número de filas de tubos, $h_{fg}$ es el calor latente y $\rho_\mathit{TP}$ es la densidad de la mezcla bifásica.

###### Condensación del lado de los tubos (Shah)

La correlación de condensación de Shah  modifica el coeficiente de solo líquido:


<a id="eq:ahx:shah_cond"></a>

\[
h_\mathrm{cond} = h_L\left(0.55 + \frac{2.09}{X_\mathit{tt}^{0.38}}\right).\tag{116}
\]


###### Vaporización del lado de la carcasa (Chen)

La ebullición del lado de la carcasa usa la superposición de Chen  de la ebullición nucleada en piscina (correlación de Mostinski ) y del aumento por convección forzada:


<a id="eq:ahx:chen_shell"></a>

\[
h_\mathrm{boil} = S\,h_\mathit{nb} + F\,h_L,\tag{117}
\]


donde $h_\mathit{nb}$ es el coeficiente de ebullición nucleada de Mostinski:


<a id="eq:ahx:mostinski"></a>

\[
h_\mathit{nb} = 0.00417\,P_c^{0.69}\,q^{0.7}\,F_P,
  \qquad
  F_P = 1.8\,P_r^{0.17} + 4\,P_r^{1.2} + 10\,P_r^{10},\tag{118}
\]


y el factor de aumento $F$ y el factor de supresión $S$ de Chen son:


<a id="eq:ahx:chen_F"></a><a id="eq:ahx:chen_S"></a>

\[
\begin{align}
  F &= \max\!\left(1,\; 2.35\,(1/X_\mathit{tt} + 0.213)^{0.736}\right),
      \tag{119} \\
  S &= \frac{1}{1 + 2.53 \times 10^{-6}\,\Re_\mathit{TP}^{1.17}},
      \quad \Re_\mathit{TP} = \Re_L\,F^{1.25}.
      \tag{120}
\end{align}
\]


###### Vaporización del lado de los tubos (Chen/Forster–Zuber)

La ebullición en flujo del lado de los tubos usa la correlación completa de Chen  con el coeficiente de ebullición nucleada de Forster–Zuber:


<a id="eq:ahx:forster_zuber"></a>

\[
h_\mathit{FZ} = 0.00122\,
      \frac{k_L^{0.79}\,c_{p,L}^{0.45}\,\rho_L^{0.49}}
           {\sigma^{0.5}\,\mu_L^{0.29}\,h_{fg}^{0.24}\,\rho_V^{0.24}}
      \,\Delta T_\mathrm{sat}^{0.24}\,\Delta P_\mathrm{sat}^{0.75},\tag{121}
\]


y $h_\mathrm{boil} = S\,h_\mathit{FZ} + F\,h_L$ con los mismos factores $F$ y $S$ indicados arriba.

###### Flujo de calor crítico

El flujo de calor máximo (crítico) se verifica con la correlación de Zuber :


<a id="eq:ahx:zuber"></a>

\[
q_\mathrm{max} = 0.149\,h_{fg}\,\rho_V
      \left[\frac{\sigma\,g\,(\rho_L - \rho_V)}{\rho_V^2}\right]^{0.25}
      \!\cdot f_b,\tag{122}
\]


donde $f_b \approx 0.5$ es un factor de corrección del haz.

##### Coeficiente global de transferencia de calor {#sec:ahx:overallU}

El coeficiente global local referido al área exterior de los tubos es:


<a id="eq:ahx:overallU"></a>

\[
\frac{1}{U} = \frac{1}{h_s} + R_{f,s}
                + \frac{d_o\,\ln(d_o/d_i)}{2\,k_w}
                + \frac{d_o}{d_i}\,R_{f,t}
                + \frac{d_o}{d_i}\,\frac{1}{h_t},\tag{123}
\]


donde $h_s$ y $h_t$ son los coeficientes del lado de la carcasa y del lado de los tubos, $k_w$ es la conductividad térmica de la pared del tubo y $R_{f,s}$, $R_{f,t}$ son las resistencias por ensuciamiento del lado de la carcasa y del lado de los tubos.

##### LMTD y factor de corrección F {#sec:ahx:lmtd}

La diferencia de temperatura media logarítmica para flujo en contracorriente es:


<a id="eq:ahx:lmtd"></a>

\[
\Delta T_\mathrm{lm} = \frac{(T_{h,\mathrm{in}} - T_{c,\mathrm{out}})
                               - (T_{h,\mathrm{out}} - T_{c,\mathrm{in}})}
                              {\ln\!\dfrac{T_{h,\mathrm{in}} - T_{c,\mathrm{out}}}
                                          {T_{h,\mathrm{out}} - T_{c,\mathrm{in}}}}.\tag{124}
\]


Para configuraciones de varios pasos, el factor de corrección de la LMTD $F$ se calcula con el método $P$–$R$ para un intercambiador de carcasa y tubos 1–$N$:


<a id="eq:ahx:PR"></a>

\[
P = \frac{T_{c,\mathrm{out}} - T_{c,\mathrm{in}}}
           {T_{h,\mathrm{in}} - T_{c,\mathrm{in}}},
  \qquad
  R = \frac{T_{h,\mathrm{in}} - T_{h,\mathrm{out}}}
           {T_{c,\mathrm{out}} - T_{c,\mathrm{in}}},\tag{125}
\]


con la fórmula analítica de $F$ en función de $P$, $R$ y el número de pasos por la carcasa.

##### Caída de presión {#sec:ahx:pressuredrop}

###### Caída de presión del lado de la carcasa (Bell–Delaware)

La caída de presión total del lado de la carcasa comprende cuatro contribuciones:


<a id="eq:ahx:dPs"></a>

\[
\Delta P_s = \Delta P_\mathrm{cross} + \Delta P_\mathrm{window}
             + \Delta P_\mathrm{end} + \Delta P_\mathrm{nozzle}.\tag{126}
\]


La caída de presión ideal de flujo cruzado por espacio entre deflectores es:


<a id="eq:ahx:dPid"></a>

\[
\Delta P_\mathrm{id} = 2\,f_i\,N_{cl}\,\frac{G_s^2}{\rho_s},\tag{127}
\]


donde $f_i$ es el factor de fricción ideal (tabulado según la disposición y $\Re_s$) y $N_{cl}$ es el número de filas de tubos atravesadas. Las contribuciones de flujo cruzado, de ventana y de las zonas extremas son entonces :


<a id="eq:ahx:dPcross"></a><a id="eq:ahx:dPwin"></a><a id="eq:ahx:dPend"></a>

\[
\begin{align}
  \Delta P_\mathrm{cross}  &= (N_b - 1)\,\Delta P_\mathrm{id}\,R_l\,R_b,
      \tag{128} \\
  \Delta P_\mathrm{window} &= N_b\,(2 + 0.6\,N_{tw})\,\frac{G_w^2}{2\,\rho_s}\,R_l,
      \tag{129} \\
  \Delta P_\mathrm{end}    &= 2\,\Delta P_\mathrm{id}
      \left(1 + \frac{N_{cw}}{N_{cl}}\right) R_b,
      \tag{130}
\end{align}
\]


donde $G_w = \dot{m}_s / \sqrt{S_m\,A_w}$ es la velocidad másica media geométrica en la zona de ventana, $N_{tw}$ es el número de filas de tubos en la ventana, $N_{cw}$ es el número de filas de flujo cruzado en la zona extrema y $R_l$, $R_b$ son los factores de corrección por fugas y por bypass (numéricamente iguales a $J_l$ y $J_b$). Las pérdidas en las boquillas se calculan como $\frac{1}{2}\rho v_n^2$ para cada boquilla.

###### Caída de presión del lado de los tubos

La caída de presión del lado de los tubos se calcula con la ecuación de Darcy–Weisbach y el factor de fricción de Churchill  (válido para todos los regímenes de flujo):


<a id="eq:ahx:dPt"></a>

\[
\Delta P_t = N_{tp}\,f\,\frac{L_t}{d_i}\,\frac{\rho\,v^2}{2}
             + N_{tp}\,4\,\frac{\rho\,v^2}{2}
             + \Delta P_\mathrm{nozzle},\tag{131}
\]


donde el primer término es la pérdida por fricción, el segundo la pérdida en los codos de retorno ($4\times$ alturas de velocidad por paso), y las pérdidas en las boquillas son de nuevo $\frac{1}{2}\rho v_n^2$ para cada boquilla.

###### Caída de presión bifásica

Cuando se detecta un flujo bifásico, las caídas de presión monofásicas se multiplican por el multiplicador bifásico de Lockhart–Martinelli :


<a id="eq:ahx:LM_mult"></a>

\[
\phi_L^2 = 1 + \frac{C}{X_\mathit{tt}} + \frac{1}{X_\mathit{tt}^2},\tag{132}
\]


con $C = 20$ (turbulento–turbulento). En el lado de la carcasa, la correlación de Grant proporciona un multiplicador alternativo:


<a id="eq:ahx:grant"></a>

\[
\phi_\mathrm{Grant}^2 = 1 + x\left(\frac{\rho_L}{\rho_V} - 1\right).\tag{133}
\]


##### Análisis de vibración {#sec:ahx:vibration}

Al final de cada cálculo de evaluación se realiza una verificación de la vibración de los tubos. Se evalúan tres mecanismos:

1.  **Frecuencia natural.** La frecuencia natural del primer modo de un tramo de tubo empotrado–empotrado entre deflectores es:


<a id="eq:ahx:fn"></a>

\[
f_n = \frac{22.4}{2\pi}\sqrt{\frac{EI}{m_\mathrm{total}\,L_b^4}},\tag{134}
\]


    donde $E$ es el módulo de Young del tubo (200 GPa por defecto, acero al carbono), $I$ es el segundo momento de área y $m_\mathrm{total}$ es la masa por unidad de longitud (pared del tubo + fluido interno + masa añadida externa).

2.  **Desprendimiento de vórtices.** La frecuencia de desprendimiento de vórtices $f_{vs} = 0.2\,v_\mathrm{cross}/d_o$ se compara con $f_n$. Se emite una advertencia cuando $0.8 < f_{vs}/f_n < 1.2$.

3.  **Inestabilidad fluidoelástica (criterio de Connors).** La velocidad crítica de flujo cruzado es:


<a id="eq:ahx:vcrit"></a>

\[
v_\mathrm{crit} = 3.3\,f_n\,d_o
              \sqrt{\frac{2\pi\,\zeta\,m_\mathrm{total}}{\rho_s\,d_o^2}},\tag{135}
\]


    donde $\zeta = 0.01$ es la relación de amortiguamiento supuesta. Se emite una advertencia cuando $v_\mathrm{cross}/v_\mathrm{crit} > 0.7$.

##### Modo de diseño {#sec:ahx:design}

En el modo de diseño, el usuario especifica una temperatura de salida. El modelo primero estima el área requerida con un cálculo abreviado de LMTD con un valor supuesto $U = 500$ W/m$^2$ K, calcula el número inicial de tubos como $N_t = A_\mathrm{req}/(\pi\,d_o\,L_t)$ y obtiene el diámetro de la carcasa con la regla de número de tubos $D_\mathrm{otl}^2 = (4/\pi)(C_L/C_\mathrm{TP})\,N_t\,p_t^2$ ($C_L = 1$ para disposiciones cuadradas y $0.866$ para triangulares, $C_\mathrm{TP}$ es el factor de partición de pasos), la misma regla que aplica la verificación de geometría, con un margen del 2%. Luego itera (hasta 20 veces): ejecuta un cálculo completo de evaluación y ajusta $N_t$ por la relación $Q_\mathrm{req}/Q_\mathrm{calc}$ hasta converger dentro del 2%. Si hay una restricción activa de caída de presión máxima del lado de la carcasa, el espaciado de los deflectores se aumenta un 20% en cada iteración en la que se viola la restricción.

##### Rehervidor kettle {#sec:ahx:kettle}

El intercambiador puede funcionar como rehervidor kettle (carcasa TEMA K), la opción habitual para el rehervidor de una columna de destilación. La opción está en la página Lado de la carcasa (*Shell Side*). En este modo, el fluido de proceso en ebullición es el fluido frío y tiene que estar en el lado de la carcasa; el medio de calentamiento (vapor de agua, aceite térmico, corriente de proceso caliente) circula por los tubos.

###### Modelo térmico {#modelo-térmico}

El lado de la carcasa de un kettle es una piscina de líquido a una sola temperatura, sin deflectores y sin flujo a través del haz. La integración incremental de la Sección [Integración incremental (modo de evaluación)](#sec:ahx:rating) se mantiene para el lado de los tubos, y el lado de la carcasa se toma como una piscina perfectamente mezclada en el estado de salida del fluido de proceso: la temperatura y la fracción de vapor de la piscina son la temperatura y la fracción de vapor de salida, y se ajustan con las iteraciones externas de la evaluación. El coeficiente sobre el haz es el coeficiente de ebullición nucleada de Mostinski  a la presión pseudocrítica de la mezcla (el promedio de las presiones críticas ponderado por las fracciones molares), y se resuelve junto con el flujo de calor local una vez que la piscina está en su punto de burbuja; mientras la piscina sigue subenfriada, el coeficiente es el de la convección natural sobre un tubo horizontal (Churchill y Chu). Las correcciones de Bell–Delaware, la caída de presión del lado de la carcasa y las verificaciones de vibración no se aplican a una piscina y no se calculan.

###### Carcasa del kettle

El diámetro interior de la carcasa de la página de geometría es el de la boca que aloja el haz de tubos. La carcasa del kettle que lo rodea se dimensiona a partir del servicio:

- el nivel de líquido es el diámetro del haz más la holgura inferior más la altura que el vertedero mantiene por encima de la fila superior de tubos (75 mm por defecto), que es la altura del vertedero;

- la velocidad del vapor a través de la superficie libre del líquido (la cuerda de la carcasa al nivel del líquido multiplicada por la longitud de los tubos) debe mantenerse por debajo del valor admisible $u_\mathrm{v} = K \sqrt{(\rho_L - \rho_V)/\rho_V}$, con $K = 0.2$ m/s por defecto ;

- el espacio de vapor por encima del líquido no debe ser menor que el mínimo indicado (300 mm por defecto).

Cuando el diámetro de la carcasa del kettle se deja en cero, se toma el mayor entre 1.6 veces el diámetro del haz, el nivel de líquido más el espacio de vapor mínimo y el diámetro que cumple el límite de velocidad, redondeado hacia arriba a 10 mm. Cuando se indica un diámetro, las verificaciones se informan con respecto a él. Los resultados incluyen el diámetro de la carcasa del kettle y su relación con el haz, la altura del vertedero, el espacio de vapor, el área de la superficie libre, la velocidad del vapor y su valor admisible, el vapor generado y la fracción de la alimentación vaporizada, la temperatura de la piscina y el inventario de líquido hasta el vertedero (el segmento circular por debajo del nivel de líquido menos los tubos). El volumen del lado de la carcasa y los pesos corresponden a la carcasa del kettle.

###### Flujo de calor

El flujo de calor de diseño $q = Q/A$ se compara con el flujo de calor crítico del haz,


<a id="eq:ahx:kettlechf"></a>

\[
q_{c,b} = \phi_b \, q_{c,1}, \qquad
  q_{c,1} = 3.67 \times 10^{4}\, P_c\, P_r^{0.35}\,(1 - P_r)^{0.9}, \qquad
  \phi_b = \min\!\left(1,\; 3.1\,\frac{D_b}{N_t\, d_o}\right),\tag{136}
\]


donde $q_{c,1}$ es el flujo crítico de un solo tubo de Mostinski ($P_c$ en bar, resultado en W/m$^2$) y $\phi_b$ es el factor de haz de Palen y Small , la relación entre la envolvente del haz y la superficie de los tubos: los tubos interiores de un haz grande quedan cubiertos por el vapor de los tubos que están debajo de ellos, y el haz alcanza su flujo máximo mucho antes de lo que lo haría un solo tubo. Se emite una advertencia cuando $q$ supera la fracción elegida de $q_{c,b}$ (70% por defecto), y se puede fijar un límite absoluto del flujo para las prácticas de empresa que lo limitan (por ejemplo, los 40 kW/m$^2$ de Kern para los compuestos orgánicos).

###### Diseño de un kettle

En el modo de diseño, la carga térmica puede darse como la fracción molar del líquido de fondo que se tiene que vaporizar, que es el número que da la columna (el vapor devuelto a la columna sobre el líquido que va al rehervidor); la carga térmica se obtiene con un flash presión y fracción de vapor del fluido de la carcasa. La especificación de temperatura de salida caliente de la Sección [Modo de diseño](#sec:ahx:design) sigue disponible. Una vez fijado el número de tubos para la carga térmica, se verifica el flujo de calor; si está por encima del límite, el número de tubos se aumenta hasta que el flujo quede dentro de él ($q \propto 1/N_t$ mientras $q_{c,b} \propto 1/\sqrt{N_t}$), y una advertencia indica que el área queda determinada por el flujo y que el medio de calentamiento se tiene que estrangular para mantener la vaporización especificada.

###### Metodología

Para el dimensionamiento preliminar del rehervidor de una columna: tome la carga térmica del rehervidor, el líquido que va al rehervidor y el vapor generado de la columna resuelta; coloque el líquido de fondo en el lado de la carcasa y el medio de calentamiento en los tubos de un Intercambiador de calor avanzado (*Advanced Heat Exchanger*) con la opción kettle; ejecute el modo de diseño con la fracción de vapor de la columna; lea el número y la longitud de los tubos, el diámetro del haz, el diámetro de la carcasa del kettle, la altura del vertedero y el inventario de líquido para la lista de equipos y la hoja de datos. La carcasa del kettle es un tamaño conceptual; el diseño mecánico le corresponde al fabricante.

##### Modo de simulación {#sec:ahx:simulation}

En el modo de simulación, el usuario proporciona un coeficiente global constante $U$. Se realiza un cálculo completo de evaluación para obtener la LMTD y el factor $F$, que dependen de la geometría; luego la carga térmica se recalcula como $Q = U\,A\,F\,\Delta T_\mathrm{lm}$, y las temperaturas de salida se recuperan mediante flashes presión–entalpía.

##### Modo de factor de ensuciamiento {#sec:ahx:fouling}

En el modo Factor de ensuciamiento (*Fouling Factor*) se especifican ambas temperaturas de salida. El modelo calcula $Q$ a partir del balance de energía del lado caliente y luego el coeficiente global “sucio” $U_\mathrm{dirty} = Q/(A\,F\,\Delta T_\mathrm{lm})$. Se repite un cálculo de evaluación con ensuciamiento nulo para obtener $U_\mathrm{clean}$. La resistencia global por ensuciamiento es:


<a id="eq:ahx:Rf"></a>

\[
R_f = \frac{1}{U_\mathrm{dirty}} - \frac{1}{U_\mathrm{clean}}.\tag{137}
\]


##### Resumen de parámetros

La Tabla [7](#tab:ahx:params) enumera los principales parámetros configurables por el usuario.



<a id="tab:ahx:params"></a>



<table>
<caption>Tabla 7: Principales parámetros del Intercambiador de calor avanzado.</caption>
<thead>
<tr>
<th style="text-align: left;">Parámetro</th>
<th style="text-align: left;">Unidades</th>
<th style="text-align: left;">Valor predeterminado</th>
<th style="text-align: left;">Descripción</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Parámetro</td>
<td style="text-align: left;">Unidades</td>
<td style="text-align: left;">Valor predeterminado</td>
<td style="text-align: left;">Descripción</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;"><em>Continúa en la página siguiente</em></td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Modo de cálculo (<em>Calculation Mode</em>)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Rating</td>
<td style="text-align: left;">Rating, Design, Simulation o FoulingFactor</td>
</tr>
<tr>
<td style="text-align: left;">Sentido del flujo (<em>Flow Direction</em>)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Contracorriente</td>
<td style="text-align: left;">Contracorriente o en paralelo</td>
</tr>
<tr>
<td style="text-align: left;">Número de incrementos (<em>Number of Increments</em>)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">20</td>
<td style="text-align: left;">Resolución de la integración</td>
</tr>
<tr>
<td style="text-align: left;">Máx. de iteraciones (<em>Max Iterations</em>)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">100</td>
<td style="text-align: left;">Límite del lazo externo de convergencia</td>
</tr>
<tr>
<td style="text-align: left;">Tolerancia</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(10^{-6}\)</span></td>
<td style="text-align: left;">Tolerancia relativa de convergencia de la carga térmica</td>
</tr>
<tr>
<td style="text-align: left;">Coeficiente global</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span> especificado por el usuario (modo de simulación)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Carcasa</em></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(D_s\)</span> de la carcasa</td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">500</td>
<td style="text-align: left;">Diámetro interior de la carcasa</td>
</tr>
<tr>
<td style="text-align: left;">Pasos por la carcasa</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Número de pasos por la carcasa</td>
</tr>
<tr>
<td style="text-align: left;">Carcasas en serie</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Número de carcasas en serie</td>
</tr>
<tr>
<td style="text-align: left;">Tipo TEMA</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">AEL</td>
<td style="text-align: left;">Designación TEMA</td>
</tr>
<tr>
<td style="text-align: left;">Tipo de deflector</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Segm. simple</td>
<td style="text-align: left;">Segmentado simple, segmentado doble, NTIW</td>
</tr>
<tr>
<td style="text-align: left;">Corte del deflector <span class="math inline">\(B_c\)</span></td>
<td style="text-align: left;">%</td>
<td style="text-align: left;">25</td>
<td style="text-align: left;">Porcentaje de corte del deflector</td>
</tr>
<tr>
<td style="text-align: left;">Espaciado de deflectores <span class="math inline">\(L_b\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">0.25</td>
<td style="text-align: left;">Espaciado central de los deflectores</td>
</tr>
<tr>
<td style="text-align: left;">Ensuciamiento de la carcasa</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">0.0002</td>
<td style="text-align: left;">Resistencia por ensuciamiento del lado de la carcasa</td>
</tr>
<tr>
<td style="text-align: left;">Tiras de sellado</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Pares de tiras de sellado</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Tubos</em></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(d_o\)</span> del tubo</td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">25.4</td>
<td style="text-align: left;">Diámetro exterior del tubo</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(d_i\)</span> del tubo</td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">21.2</td>
<td style="text-align: left;">Diámetro interior del tubo</td>
</tr>
<tr>
<td style="text-align: left;">Longitud del tubo <span class="math inline">\(L_t\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">4.88</td>
<td style="text-align: left;">Longitud del tubo</td>
</tr>
<tr>
<td style="text-align: left;">Número de tubos <span class="math inline">\(N_t\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">100</td>
<td style="text-align: left;">Tubos por carcasa</td>
</tr>
<tr>
<td style="text-align: left;">Pasos por los tubos <span class="math inline">\(N_{tp}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">2</td>
<td style="text-align: left;">Pasos por los tubos por carcasa</td>
</tr>
<tr>
<td style="text-align: left;">Paso entre tubos <span class="math inline">\(P_t\)</span></td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">31.75</td>
<td style="text-align: left;">Paso entre centros</td>
</tr>
<tr>
<td style="text-align: left;">Disposición de los tubos</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">30° triang. </td>
<td style="text-align: left;">Patrón de disposición</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(k_w\)</span> del tubo</td>
<td style="text-align: left;">W/m K</td>
<td style="text-align: left;">50</td>
<td style="text-align: left;">Conductividad térmica de la pared del tubo</td>
</tr>
<tr>
<td style="text-align: left;">Ensuciamiento de los tubos</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">0.0002</td>
<td style="text-align: left;">Resistencia por ensuciamiento del lado de los tubos</td>
</tr>
</tbody>
</table>



##### Resultados

Después de un cálculo exitoso, están disponibles los siguientes resultados:

- Carga térmica $Q$, temperaturas de salida del lado caliente y del lado frío.

- Coeficientes de transferencia de calor del lado de la carcasa y del lado de los tubos (locales y promedio).

- Coeficiente global $U$ (calculado o especificado).

- LMTD y factor de corrección $F$.

- Eficiencia térmica $\varepsilon$.

- Caídas de presión del lado de la carcasa y del lado de los tubos.

- Factor de ensuciamiento global (modo Factor de ensuciamiento (*Fouling Factor*)).

- Perfiles de temperatura, carga térmica y fracción de vapor a lo largo del intercambiador.

- Advertencias de vibración (si las hay).

- Rehervidor kettle: diámetro de la carcasa, altura del vertedero, espacio de vapor, superficie libre, velocidad del vapor, vapor generado, flujo de calor frente al flujo crítico del haz, inventario de líquido y las verificaciones del kettle (Sección [Rehervidor kettle](#sec:ahx:kettle)).

#### Enfriador por compresión de vapor {#sec:vcc}

##### Descripción general

El **Enfriador por compresión de vapor** (*Vapor Compression Chiller*) es una operación unitaria personalizada que simula un ciclo completo de refrigeración mecánica de varias etapas. Está diseñado para aplicaciones de refinería y petroquímica en las que las corrientes de proceso deben enfriarse por debajo de la temperatura que se puede alcanzar solo con agua de enfriamiento o aire, como en la recuperación de GLP, el control del punto de rocío del gas, el enfriamiento de la alimentación de alquilación y el enfriamiento intermedio de unidades de aminas.

El modelo abarca el ciclo termodinámico completo (evaporación, compresión, condensación y expansión) junto con el dimensionamiento preliminar de los equipos principales: compresores e intercambiadores de calor. Todos los cálculos termodinámicos se realizan con el paquete de propiedades del diagrama de flujo, por lo que cualquier ecuación de estado o modelo de coeficientes de actividad disponible en DWSIM se puede usar para el lado del refrigerante.

##### Topología de las corrientes

La operación unitaria tiene los siguientes puertos de conexión:







| **Puerto** | **Sentido** | **Tipo** | **Descripción** |
|:---|:---|:---|:---|
| Process In | Entrada | Materia | Fluido de proceso que se va a enfriar (lado de la carcasa del evaporador) |
| Cooling Fluid In | Entrada | Materia | Medio de enfriamiento del condensador (agua, glicol, aire, etc.) |
| Shaft Power In | Entrada | Energía | Potencia eléctrica/mecánica que acciona los compresores (opcional) |
| Process Out | Salida | Materia | Fluido de proceso enfriado que sale del evaporador |
| Cooling Fluid Out | Salida | Materia | Medio de enfriamiento calentado que sale del condensador |



##### Configuración

###### Etapas de compresión

Se pueden especificar entre una y tres etapas de compresión. Las presiones intermedias se distribuyen geométricamente (igual relación de presiones por etapa):


<a id="eq:vcc:interstage"></a>

\[
r = \left(\frac{P_{\mathrm{cond}}}{P_{\mathrm{evap}}}\right)^{1/N},
  \qquad
  P_i = P_{\mathrm{evap}}\,r^{i}, \quad i = 0, 1, \ldots, N,\tag{138}
\]


donde $N$ es el número de etapas, $P_{\mathrm{evap}}$ es la presión del evaporador y $P_{\mathrm{cond}}$ es la presión del condensador.

###### Economizadores flash

Opcionalmente se puede instalar un economizador flash de ciclo abierto entre dos etapas adyacentes cualesquiera. El refrigerante líquido que sale del condensador aguas arriba o del colector de líquido intermedio se expande súbitamente a la presión intermedia. El vapor resultante se inyecta en la succión de la etapa siguiente, lo que reduce el caudal de circulación de refrigerante en el nivel del evaporador y mejora el coeficiente de rendimiento del ciclo. La fracción de vapor en la condición del flash se obtiene con un flash isentálpico:


<a id="eq:vcc:econ_flash"></a>

\[
H_{\mathrm{in}} = H_{\mathrm{liq}}\,(1-\psi) + H_{\mathrm{vap}}\,\psi,\tag{139}
\]


donde $\psi$ es la fracción molar de vapor y $H_{\mathrm{in}}$ es la entalpía del líquido que entra al economizador a entalpía constante (válvula isentálpica aguas arriba).

###### Refrigerante

La composición del refrigerante se define seleccionando compuestos ya presentes en el diagrama de flujo y especificando sus fracciones molares. Cualquier paquete de propiedades registrado en el diagrama de flujo puede asignarse al lado del refrigerante de forma independiente. Se recomienda la EOS de Peng–Robinson para los hidrocarburos y los refrigerantes HFC comunes.

##### Modelo termodinámico

###### Puntos de estado

El ciclo de refrigeración se describe con cuatro puntos de estado canónicos por etapa:

- **Punto 1**: salida del evaporador: vapor saturado (o ligeramente sobrecalentado) a $P_{\mathrm{evap}}$, obtenido con un flash de punto de rocío.

- **Punto 2s**: descarga isentrópica del compresor: la entropía es igual a la del Punto 1 y la presión es igual a la presión de descarga de la etapa. Se obtiene con un flash $P$–$S$.

- **Punto 2**: descarga real del compresor: entalpía corregida por la eficiencia isentrópica.

- **Punto 3**: salida del condensador: líquido saturado a $P_{\mathrm{cond}}$, obtenido con un flash de punto de burbuja.

- **Punto 4**: salida de la válvula de expansión: flash isentálpico a $P_{\mathrm{evap}}$.

###### Compresor

El trabajo específico real y el estado de descarga de cada etapa son:


<a id="eq:vcc:w_is"></a><a id="eq:vcc:w_act"></a><a id="eq:vcc:h2"></a><a id="eq:vcc:shaft"></a>

\[
\begin{align}
  w_{\mathrm{is}} &= H_{2\mathrm{s}} - H_1, \tag{140} \\
  w_{\mathrm{act}} &= \frac{w_{\mathrm{is}}}{\eta_{\mathrm{is}}}, \tag{141} \\
  H_2 &= H_1 + w_{\mathrm{act}}, \tag{142} \\
  \dot{W}_{\mathrm{shaft},i} &= \dot{n}_{\mathrm{ref},i}\,\frac{w_{\mathrm{act}}}{\eta_{\mathrm{mech}}}, \tag{143}
\end{align}
\]


donde $\eta_{\mathrm{is}}$ y $\eta_{\mathrm{mech}}$ son las eficiencias isentrópica y mecánica, respectivamente, y $\dot{n}_{\mathrm{ref},i}$ es el flujo molar de refrigerante a través de la etapa $i$.

###### Caudal de circulación del refrigerante

El flujo molar en el nivel del evaporador se determina a partir del balance de calor de la corriente de proceso:


<a id="eq:vcc:refflow"></a>

\[
\dot{n}_{\mathrm{ref}} = \frac{\dot{Q}_{\mathrm{evap}}}{H_1 - H_4},\tag{144}
\]


donde $\dot{Q}_{\mathrm{evap}} = \dot{n}_{\mathrm{proc}}\,(H_{\mathrm{proc,in}} - H_{\mathrm{proc,out}})$ es la carga térmica del lado del proceso. Cuando hay economizadores, el flujo a través de cada etapa siguiente aumenta con el vapor de flash inyectado.

###### Balance de energía

El balance de energía global es:


<a id="eq:vcc:energy"></a>

\[
\dot{Q}_{\mathrm{cond}} = \dot{Q}_{\mathrm{evap}} + \sum_{i=1}^{N} \dot{W}_{\mathrm{shaft},i}.\tag{145}
\]


###### Coeficiente de rendimiento



<a id="eq:vcc:cop"></a>

\[
\mathrm{COP} = \frac{\dot{Q}_{\mathrm{evap}}}{\displaystyle\sum_{i=1}^{N} \dot{W}_{\mathrm{shaft},i}}.\tag{146}
\]


##### Especificaciones del evaporador y del condensador

###### Evaporador

El usuario puede especificar la temperatura del evaporador $T_{\mathrm{evap}}$ (a partir de la cual $P_{\mathrm{evap}}$ se obtiene con un cálculo de punto de rocío) o directamente la presión del evaporador $P_{\mathrm{evap}}$.

###### Condensador

Hay tres modos de especificación disponibles:

1.  Temperatura del condensador fija $T_{\mathrm{cond}}$.

2.  Presión del condensador fija $P_{\mathrm{cond}}$.

3.  Diferencia de temperatura de aproximación: $T_{\mathrm{cond}} = T_{\mathrm{cool,in}} + \Delta T_{\mathrm{app}}$, donde $T_{\mathrm{cool,in}}$ es la temperatura de entrada de la corriente de enfriamiento.

##### Dimensionamiento de equipos

###### Dimensionamiento de los compresores

Para cada etapa, el flujo volumétrico real en las condiciones de succión es:


<a id="eq:vcc:vdot"></a>

\[
\dot{V}_{\mathrm{suc}} = \dot{n}_{\mathrm{ref},i}\,\hat{V}_{m,\mathrm{suc}},\tag{147}
\]


donde $\hat{V}_{m,\mathrm{suc}}$ es el volumen molar en las condiciones de succión obtenido del paquete de propiedades.

El índice politrópico $n$ se estima a partir de la relación de temperaturas isentrópica y de la relación de temperaturas real:


<a id="eq:vcc:polytropic"></a>

\[
\gamma \approx 1 + \frac{\ln r}{\ln\!\left(T_{2\mathrm{s}}/T_1\right)},
  \qquad
  \eta_p = \frac{\gamma - 1}{\gamma}\,\frac{\ln r}{\ln\!\left(T_2/T_1\right)},
  \qquad
  \frac{n}{n-1} = \eta_p\,\frac{\gamma}{\gamma - 1},\tag{148}
\]


donde $r = P_{\mathrm{dis}}/P_{\mathrm{suc}}$ es la relación de presiones de la etapa.

La altura politrópica (método de Schultz, simplificado) es:


<a id="eq:vcc:polhead"></a>

\[
H_p = \frac{R\,T_{\mathrm{suc}}}{M_w}\,\frac{n}{n-1}
        \left[\left(\frac{P_{\mathrm{dis}}}{P_{\mathrm{suc}}}\right)^{(n-1)/n} - 1\right],\tag{149}
\]


en J/kg, donde $M_w$ es la masa molar del refrigerante.

Para los compresores *centrífugos*, la velocidad específica adimensional es:


<a id="eq:vcc:ns"></a>

\[
N_s = \frac{n_{\mathrm{rev}}\,\sqrt{\dot{V}_{\mathrm{suc}}}}{H_p^{3/4}},\tag{150}
\]


con $n_{\mathrm{rev}}$ en rev/s, $\dot{V}$ en m$^3$/s y $H_p$ en m.

Para los compresores *alternativos*, la eficiencia volumétrica es:


<a id="eq:vcc:etavol"></a>

\[
\eta_{\mathrm{vol}} = 1 + c - c\,r^{1/n},\tag{151}
\]


donde $c$ es la relación de espacio muerto (dato del usuario). El caudal de desplazamiento del pistón requerido es:


<a id="eq:vcc:disp"></a>

\[
\dot{V}_{\mathrm{disp}} = \frac{\dot{V}_{\mathrm{suc}}}{\eta_{\mathrm{vol}}}.\tag{152}
\]


###### Dimensionamiento de los intercambiadores de calor

Tanto el evaporador como el condensador se dimensionan con el método de la LMTD. Para flujo en contracorriente:


<a id="eq:vcc:lmtd"></a>

\[
\Delta T_{\mathrm{lm}} = \frac{\Delta T_1 - \Delta T_2}{\ln(\Delta T_1/\Delta T_2)},\tag{153}
\]


donde $\Delta T_1$ y $\Delta T_2$ son las diferencias de temperatura terminales en cada extremo del intercambiador.

El área de transferencia de calor requerida es:


<a id="eq:vcc:area"></a>

\[
A = \frac{\dot{Q}}{U\,\Delta T_{\mathrm{lm}}},\tag{154}
\]


con el coeficiente global de transferencia de calor:


<a id="eq:vcc:U"></a>

\[
\frac{1}{U} = \frac{1}{h_{\mathrm{ref}}} + \frac{1}{h_{\mathrm{fluid}}} + R_f,\tag{155}
\]


donde $R_f$ es la resistencia combinada por ensuciamiento (m$^2$ K/W).

###### Evaporador: ebullición del lado del refrigerante. {#evaporador-ebullición-del-lado-del-refrigerante.}

El coeficiente de transferencia de calor en ebullición se estima con la correlación de ebullición en piscina de presión reducida de Cooper :


<a id="eq:vcc:cooper"></a>

\[
h_{\mathrm{boil}} = 55\,P_r^{0.12}\,\bigl(-\log_{10} P_r\bigr)^{-0.55}
                      M_w^{-0.5}\,q^{0.67},\tag{156}
\]


en W/m$^2$ K, donde $P_r = P/P_c$ es la presión reducida, $M_w$ es la masa molar en g/mol y $q$ es el flujo de calor en W/m$^2$. Como $h = q/\Delta T_{\mathrm{lm}}$, al sustituir $q = h\,\Delta T_{\mathrm{lm}}$ y despejar $h$ se obtiene:


<a id="eq:vcc:cooper_solved"></a>

\[
h_{\mathrm{boil}}
    = \left[55\,P_r^{0.12}\,\bigl(-\log_{10} P_r\bigr)^{-0.55} M_w^{-0.5}
      \,\Delta T_{\mathrm{lm}}^{0.67}\right]^{1/0.33}.\tag{157}
\]


La presión crítica de una mezcla de refrigerantes se estima con la regla de mezcla de Kay: $P_{c,\mathrm{mix}} = \sum_i z_i\,P_{c,i}$.

###### Condensador: condensación del lado del refrigerante. {#condensador-condensación-del-lado-del-refrigerante.}

El coeficiente de transferencia de calor en condensación se estima con la correlación de Shah  evaluada a una calidad media del vapor de $x = 0.5$:


<a id="eq:vcc:shah"></a>

\[
h_{\mathrm{cond}} = h_L\left(0.55 + \frac{2.09}{P_r^{0.38}}\right),\tag{158}
\]


donde $h_L$ es el coeficiente de transferencia de calor de la fase líquida sola, aproximado como 800 W/m$^2$ K para los refrigerantes típicos en condiciones de condensación. Esta correlación es adecuada para una estimación preliminar del área; un dimensionamiento riguroso requiere propiedades de transporte específicas del fluido.

###### Lados del fluido de proceso y del fluido de enfriamiento. {#lados-del-fluido-de-proceso-y-del-fluido-de-enfriamiento.}

El coeficiente de transferencia de calor del lado del fluido de proceso (evaporador) o del fluido de enfriamiento (condensador) puede ser suministrado directamente por el usuario o dejarse en un valor predeterminado conservador. Cuando se usan los valores predeterminados, el modelo adopta 2000 W/m$^2$ K para el lado del proceso (líquido) y elige entre 80 W/m$^2$ K (corriente de gas/aire, identificada por su baja densidad) y 4000 W/m$^2$ K (corriente líquida) para el lado de enfriamiento.

##### Resumen de parámetros

La Tabla [8](#tab:vcc:params) enumera todos los parámetros configurables por el usuario.



<a id="tab:vcc:params"></a>



<table>
<caption>Tabla 8: Parámetros del Enfriador por compresión de vapor.</caption>
<thead>
<tr>
<th style="text-align: left;">Parámetro</th>
<th style="text-align: left;">Unidades</th>
<th style="text-align: left;">Valor predeterminado</th>
<th style="text-align: left;">Descripción</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Parámetro</td>
<td style="text-align: left;">Unidades</td>
<td style="text-align: left;">Valor predeterminado</td>
<td style="text-align: left;">Descripción</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;"><em>Continúa en la página siguiente</em></td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Número de etapas</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Entero 1–3</td>
</tr>
<tr>
<td style="text-align: left;">Máscara de economizadores</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">Máscara de bits: bit 0 = después de la etapa 1, bit 1 = después de la etapa 2</td>
</tr>
<tr>
<td style="text-align: left;">PP del refrigerante</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Nombre del paquete de propiedades del refrigerante</td>
</tr>
<tr>
<td style="text-align: left;">Comp. del refrigerante</td>
<td style="text-align: left;">mol/mol</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Fracciones molares de los compuestos del diagrama de flujo</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Evaporador</em></td>
</tr>
<tr>
<td style="text-align: left;">Espec. del evaporador</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Temperatura</td>
<td style="text-align: left;">Temperatura o presión</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(T\)</span> del evaporador</td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">258.15</td>
<td style="text-align: left;">Temperatura del evaporador (si espec. = T)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(P\)</span> del evaporador</td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">2  10<span class="math inline">\(^5\)</span></td>
<td style="text-align: left;">Presión del evaporador (si espec. = P)</td>
</tr>
<tr>
<td style="text-align: left;">Tipo de HX (evap.)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Carcasa&amp;tubos</td>
<td style="text-align: left;">Carcasa y tubos o de placas</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(U\)</span> impuesto (evap.)</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = usar la correlación</td>
</tr>
<tr>
<td style="text-align: left;">Ensuciamiento (evap.)</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">2  10<span class="math inline">\(^{-4}\)</span></td>
<td style="text-align: left;">Resistencia combinada por ensuciamiento</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(h\)</span> del lado del proceso</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = usar el valor predeterminado (2000)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Condensador</em></td>
</tr>
<tr>
<td style="text-align: left;">Espec. del condensador</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(T\)</span> fija</td>
<td style="text-align: left;">T fija, P fija o <span class="math inline">\(\Delta T\)</span> de aproximación</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(T\)</span> del condensador</td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">318.15</td>
<td style="text-align: left;">(si espec. = T fija)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(P\)</span> del condensador</td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">12  10<span class="math inline">\(^5\)</span></td>
<td style="text-align: left;">(si espec. = P fija)</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\Delta T\)</span> de aproximación</td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">5.0</td>
<td style="text-align: left;">(si espec. = <span class="math inline">\(\Delta T\)</span> de aproximación)</td>
</tr>
<tr>
<td style="text-align: left;">Tipo de HX (cond.)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Carcasa&amp;tubos</td>
<td style="text-align: left;">Carcasa y tubos o de placas</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(U\)</span> impuesto (cond.)</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = usar la correlación</td>
</tr>
<tr>
<td style="text-align: left;">Ensuciamiento (cond.)</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">2  10<span class="math inline">\(^{-4}\)</span></td>
<td style="text-align: left;">Resistencia combinada por ensuciamiento</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(h\)</span> del lado de enfriamiento</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = detección automática</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Compresores (por etapa, <span class="math inline">\(i\)</span> = 1, 2, 3)</em></td>
</tr>
<tr>
<td style="text-align: left;">Tipo<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Centrífugo</td>
<td style="text-align: left;">Centrífugo o alternativo</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\eta_{\mathrm{is},i}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.75</td>
<td style="text-align: left;">Eficiencia isentrópica</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\eta_{\mathrm{mech},i}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.95</td>
<td style="text-align: left;">Eficiencia mecánica</td>
</tr>
<tr>
<td style="text-align: left;">Velocidad<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">rpm</td>
<td style="text-align: left;">3000</td>
<td style="text-align: left;">Velocidad de rotación (centrífugo)</td>
</tr>
<tr>
<td style="text-align: left;">Espacio muerto<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.05</td>
<td style="text-align: left;">Relación de espacio muerto (alternativo)</td>
</tr>
</tbody>
</table>



##### Resultados

Después de un cálculo exitoso, los siguientes resultados están disponibles en el informe de la operación unitaria y en la pestaña Resultados (*Results*) del editor:

- Ciclo: COP, carga térmica del evaporador, carga térmica del condensador, potencia total en el eje, flujo molar de refrigerante, presiones intermedias.

- Por etapa: temperatura, presión, entalpía y entropía de succión y de descarga; relación de presiones; potencia en el eje; índice y altura politrópicos; eficiencia politrópica; flujo volumétrico de succión; resultado de dimensionamiento específico del tipo de compresor (velocidad específica o eficiencia volumétrica y desplazamiento).

- Por economizador: fracción de vapor del flash, vapor inyectado, arrastre de líquido.

- Evaporador y condensador: LMTD, $h$ del lado del refrigerante, $h$ del lado del fluido, $U$ global, resistencia por ensuciamiento, área de transferencia de calor requerida, temperaturas terminales.

#### Aeroenfriador 2 {#sec:aircooler2}

##### Descripción general. {#descripción-general.}

El **Aeroenfriador 2** (*Air Cooler 2*) modela un intercambiador de calor enfriado por aire de tiro forzado en el que un fluido de proceso (lado caliente) circula por tubos horizontales y un ventilador impulsa el aire ambiente (lado frío) por el exterior del haz de tubos. El modelo es una simplificación del método de cálculo TEMA de carcasa y tubos adaptado al enfriamiento por aire.

##### Topología de las corrientes. {#topología-de-las-corrientes.}







| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Fluid Inlet | Entrada (materia) | Fluido de proceso caliente |
| Power Inlet | Entrada (energía) | Potencia en el eje del ventilador (opcional) |
| Fluid Outlet | Salida (materia) | Fluido de proceso enfriado |



El modelo genera internamente las corrientes del lado del aire a partir de las condiciones ambientales especificadas por el usuario, y esas corrientes no se conectan directamente al diagrama de flujo.

##### Modelo de flujo de aire del ventilador. {#modelo-de-flujo-de-aire-del-ventilador.}

El flujo volumétrico real de aire es proporcional a la velocidad del ventilador con respecto a una condición de referencia:


<a id="eq:ac_fan"></a>

\[
\dot{V}_{\mathrm{air}} = \dot{V}_{\mathrm{ref}}
        \frac{N_{\mathrm{actual}}}{N_{\mathrm{ref}}}\tag{159}
\]


donde $\dot{V}_{\mathrm{ref}}$ (m$^3$ s$^{-1}$) y $N_{\mathrm{ref}}$ (rpm) son valores de referencia especificados por el usuario.

##### Modos de cálculo. {#modos-de-cálculo.}

Hay tres modos de cálculo disponibles:

1.  **Especificar temperatura de salida** (*Specify Outlet Temperature*): el usuario fija la temperatura de salida del fluido caliente $T_{h,\mathrm{out}}$; el modelo calcula la carga térmica $Q$, la temperatura de salida del aire $T_{c,\mathrm{out}}$ y el producto $UA$.

2.  **Specify Geometry**: el usuario proporciona la geometría del haz de tubos; el modelo itera para hallar $T_{h,\mathrm{out}}$ y $T_{c,\mathrm{out}}$ con el método simplificado de Tinker  para el cálculo de carcasa y tubos.

3.  **Especificar el UA global** (*Specify Overall UA*): el usuario proporciona el producto $UA$ (W K$^{-1}$); el modelo aplica el método $\varepsilon$-NTU para hallar las temperaturas de salida y $Q$.

##### Balance de calor global. {#balance-de-calor-global.}

Todos los modos usan las ecuaciones fundamentales de los intercambiadores de calor:


<a id="eq:ac_UAFLMTD"></a>

\[
Q = U A F \,\Delta T_{\mathrm{lm}}\tag{160}
\]




<a id="eq:ac_enthalpy"></a>

\[
Q = -\dot{m}_h \bigl(h_{h,\mathrm{out}} - h_{h,\mathrm{in}}\bigr)
      =  \dot{m}_c \bigl(h_{c,\mathrm{out}} - h_{c,\mathrm{in}}\bigr)\tag{161}
\]


donde $U$ (W m$^{-2}$ K$^{-1}$) es el coeficiente global de transferencia de calor, $A$ (m$^2$) es el área de la superficie externa de los tubos y $F$ es el factor de corrección de la diferencia de temperatura media logarítmica.

##### LMTD y factor de corrección. {#lmtd-y-factor-de-corrección.}

La diferencia de temperatura media logarítmica para flujo en contracorriente es


<a id="eq:ac_lmtd"></a>

\[
\Delta T_{\mathrm{lm}} =
        \frac{(T_{h,\mathrm{in}}-T_{c,\mathrm{out}})
            - (T_{h,\mathrm{out}}-T_{c,\mathrm{in}})}
             {\ln\!\dfrac{T_{h,\mathrm{in}}-T_{c,\mathrm{out}}}
                         {T_{h,\mathrm{out}}-T_{c,\mathrm{in}}}}\tag{162}
\]


El factor de corrección $F$ tiene en cuenta la geometría de varios pasos (1 paso por la carcasa–2 pasos por los tubos) . Al definir


<a id="eq:ac_RP"></a>

\[
R = \frac{T_{h,\mathrm{in}}-T_{h,\mathrm{out}}}
             {T_{c,\mathrm{out}}-T_{c,\mathrm{in}}}, \qquad
    P = \frac{T_{c,\mathrm{out}}-T_{c,\mathrm{in}}}
             {T_{h,\mathrm{in}}-T_{c,\mathrm{in}}}\tag{163}
\]


y la variable auxiliar $S = \dfrac{(1-RP)/(1-P)-1}{(1-RP)/(1-P)-R}$, el factor de corrección para $R \neq 1$ es


<a id="eq:ac_F"></a>

\[
F = \frac{\sqrt{R^2+1}\ln\!\dfrac{1-S}{1-RS}}
             {(R-1)\ln\!\dfrac{2-S\!\left(R+1-\sqrt{R^2+1}\right)}
                              {2-S\!\left(R+1+\sqrt{R^2+1}\right)}}\tag{164}
\]


Cuando $R = 1$, se aplica la forma límite $F = \dfrac{S\sqrt{2}}{(1-S)\ln\!
\dfrac{2(1-S)+S\sqrt{2}}{2(1-S)-S\sqrt{2}}}$.

##### Transferencia de calor del lado de los tubos (Gnielinski / Petukhov). {#transferencia-de-calor-del-lado-de-los-tubos-gnielinski-petukhov.}

El coeficiente interno de transferencia de calor $h_i$ (W m$^{-2}$ K$^{-1}$) se evalúa con la correlación de Gnielinski–Petukhov :


<a id="eq:ac_hi"></a>

\[
h_i = \frac{k_h}{D_i}\,
          \frac{(f/8)(Re_t - 1000)\,Pr_t}
               {1 + 12.7\sqrt{f/8}\,(Pr_t^{2/3}-1)}\tag{165}
\]


El factor de fricción de Darcy del lado de los tubos $f$ se calcula con una aproximación explícita ; para flujo laminar ($Re \le 3250$), $f = 64/Re$.

##### Caída de presión del lado de los tubos. {#caída-de-presión-del-lado-de-los-tubos.}



<a id="eq:ac_dptube"></a>

\[
\Delta P_{\mathrm{tube}} = f\,\frac{L\,n_{\mathrm{pass}}}{D_i}
        \,\frac{\rho_h u_t^2}{2}\tag{166}
\]


donde $u_t = \dot{m}_h / (\rho_h\,n_t\,\pi D_i^2/4)$ es la velocidad en los tubos y $n_t = N_{\mathrm{tubes}} / n_{\mathrm{pass}}$ es el número de tubos por paso.

##### Transferencia de calor del lado del aire (Holman). {#transferencia-de-calor-del-lado-del-aire-holman.}

El coeficiente externo de transferencia de calor (lado del aire) $h_e$ (W m$^{-2}$ K$^{-1}$) sobre el haz de tubos se evalúa con la correlación de Holman :


<a id="eq:ac_he"></a>

\[
\frac{h_e D_e}{k_c} = 0.287\,Re_e^{0.61}\,Pr_c^{1/3}\tag{167}
\]


donde $Re_e = G_s D_e / \mu_c$ es el número de Reynolds del lado de la carcasa y $G_s = \dot{m}_c / S_{\mathrm{flow}}$ es el flujo másico por unidad de área a través del área mínima de paso libre $S_{\mathrm{flow}}$.

##### Coeficiente global de transferencia de calor. {#coeficiente-global-de-transferencia-de-calor.}

El coeficiente global de transferencia de calor referido al área externa es


<a id="eq:ac_U"></a>

\[
\frac{1}{U} = \frac{D_e}{h_i D_i}
                + r_f \frac{D_e}{D_i}
                + \frac{D_e}{2k_t}\ln\frac{D_e}{D_i}
                + \frac{1}{h_e}\tag{168}
\]


donde $r_f$ (m$^2$ K W$^{-1}$) es la resistencia por ensuciamiento del lado de los tubos y $k_t$ (W m$^{-1}$ K$^{-1}$) es la conductividad térmica de la pared del tubo.

##### Área de la superficie externa. {#área-de-la-superficie-externa.}



<a id="eq:ac_area"></a>

\[
A = N_{\mathrm{tubes}}\,\pi D_e (L - 2D_e)\tag{169}
\]


##### Método $\varepsilon$-NTU (modo 3). {#método-varepsilon-ntu-modo-3.}

Cuando se especifica $UA$, las temperaturas de salida se obtienen a partir del número de unidades de transferencia $NTU = UA / (W \cdot c_p)$ y del parámetro adimensional de cambio de temperatura $P$:


<a id="eq:ac_ntu"></a>

\[
P = \frac{1 - \exp[(R-1)\,NTU]}{1 - R\exp[(R-1)\,NTU]}\tag{170}
\]


donde $R = W_c c_{p,c}/(W_h c_{p,h})$ es la relación de capacidades caloríficas de flujo. Las temperaturas de salida se actualizan iterativamente hasta que la carga térmica $Q$ converge.

##### Parámetros del modelo. {#parámetros-del-modelo.}







| **Parámetro** | **Símbolo** | **Unidad** | **Valor predeterminado** |
|:---|:---|:---|:---|
| Diámetro interno del tubo | $D_i$ | mm | 50 |
| Diámetro externo del tubo | $D_e$ | mm | 60 |
| Longitud del tubo | $L$ | m | 5 |
| Paso entre tubos | $p_t$ | mm | 80 |
| Número de tubos por carcasa | $N_{\mathrm{tubes}}$ | — | 160 |
| Pasos por carcasa | $n_{\mathrm{pass}}$ | — | 1 |
| Resistencia por ensuciamiento de los tubos | $r_f$ | m$^2$ K W$^{-1}$ | 0 |
| Rugosidad de la pared del tubo | $\varepsilon$ | mm | 0.045 |
| Conductividad térmica del tubo | $k_t$ | W m$^{-1}$ K$^{-1}$ | 70 |
| Temperatura de entrada del aire | $T_{c,\mathrm{in}}$ | K | 298.15 |
| Presión del aire | $P_c$ | Pa | 101 325 |
| Flujo de aire de referencia | $\dot{V}_{\mathrm{ref}}$ | m$^3$ s$^{-1}$ | 1 |
| Velocidad de referencia del ventilador | $N_{\mathrm{ref}}$ | rpm | 100 |
| Velocidad real del ventilador | $N_{\mathrm{actual}}$ | rpm | 100 |
| Caída de presión del lado caliente | $\Delta P_h$ | Pa | 0 |



##### Resultados informados. {#resultados-informados.}







| **Magnitud**                    | **Símbolo**                | **Unidad**   |
|:--------------------------------|:---------------------------|:-------------|
| Carga térmica                   | $Q$                      | kW           |
| UA global (*Overall UA*)        | $UA$                     | W K$^{-1}$ |
| Área de intercambio             | $A$                      | m$^2$      |
| LMTD                            | $\Delta T_{\mathrm{lm}}$ | K            |
| Factor de corrección de la LMTD | $F$                      | —            |
| Temperatura de salida del aire  | $T_{c,\mathrm{out}}$     | K            |
| Intercambio de calor máximo     | $Q_{\max}$               | kW           |
| Eficiencia del intercambiador   | $Q/Q_{\max}$             | —            |



#### Evaporador de película descendente {#sec:fffe}

##### Descripción general. {#descripción-general.-1}

El **Evaporador de película descendente** (*Falling Film Evaporator*, FFE) modela un evaporador vertical de carcasa y tubos en el que el líquido de alimentación se distribuye en la parte superior de los tubos de calentamiento y desciende como una película delgada por gravedad y con un flujo de vapor en paralelo. El calor aplicado al exterior de los tubos evapora parcialmente la película; la mezcla vapor–líquido resultante se separa en la parte inferior de la calandria. Se usa un procedimiento de integración de la entalpía por pasos, por lo que el modelo no depende de una correlación específica de transferencia de calor y, en cambio, se apoya en el paquete de propiedades termodinámicas para los cálculos de equilibrio de fases y de entalpía.

##### Topología de las corrientes. {#topología-de-las-corrientes.-1}







| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Material Inlet | Entrada (materia) | Alimentación líquida (o parcialmente vapor) |
| Energy Inlet | Entrada (energía) | Carga térmica de calentamiento $Q$ (kW) |
| Vapour Outlet | Salida (materia) | Producto de vapor evaporado |
| Líquido concentrado (*Concentrated Liquid*) | Salida (materia) | Concentrado líquido residual |



##### Modos de cálculo. {#modos-de-cálculo.-1}

1.  **Temperatura de salida** (*Outlet Temperature*): el usuario especifica la temperatura de salida $T_{\mathrm{out}}$; el modelo integra la entalpía en $N_{\mathrm{steps}}$ incrementos iguales de temperatura e informa la carga térmica total.

2.  **Fracción de vapor a la salida** (*Outlet Vapour Fraction*): el usuario especifica la fracción molar de vapor a la salida $\psi_{\mathrm{out}}$; el modelo integra en $N_{\mathrm{steps}}$ incrementos iguales de fracción de vapor.

3.  **Corriente de energía** (*Energy Stream*): la carga térmica se lee directamente de la corriente de energía de entrada conectada; el modelo avanza en incrementos de entalpía hasta consumir la carga térmica especificada.

##### Integración por pasos. {#integración-por-pasos.}

La trayectoria de evaporación se divide en $N_{\mathrm{steps}}$ intervalos. En cada paso $i$, se realiza un flash de la corriente en las condiciones locales $(T_i, P_i)$ o $(P_i, H_i)$ con el paquete de propiedades del diagrama de flujo. El calor añadido en el paso $i$ es


<a id="eq:ffe_dQ"></a>

\[
\delta Q_i = \dot{m}\,(h_i - h_{i-1})\tag{171}
\]


y la carga térmica total es


<a id="eq:ffe_Q"></a>

\[
Q = \sum_{i=1}^{N_{\mathrm{steps}}} \delta Q_i
      = \dot{m}\,(h_{\mathrm{out}} - h_{\mathrm{in}})\tag{172}
\]


La presión disminuye linealmente a lo largo del tubo:


<a id="eq:ffe_P"></a>

\[
P_i = P_{\mathrm{in}} - \frac{\Delta P_{\mathrm{tube}}}{N_{\mathrm{steps}}}\,i\tag{173}
\]


##### Separación de fases. {#separación-de-fases.}

Después de la integración, la corriente de salida se divide según la fracción másica de vapor a la salida $\psi_v$:


<a id="eq:ffe_vapour"></a><a id="eq:ffe_liquid"></a>

\[
\begin{align}
    \dot{m}_{\mathrm{vapour}} &= \dot{m}\,\psi_v
    \tag{174}\\
    \dot{m}_{\mathrm{liquid}} &= \dot{m}\,(1 - \psi_v)
    \tag{175}
\end{align}
\]


##### Perfil de evaporación. {#perfil-de-evaporación.}

En cada paso de integración, el modelo registra un elemento del perfil que contiene: temperatura, presión, calor acumulado añadido, calor de vaporización ($\Delta h_{\mathrm{vap}} = h_{\mathrm{vapour}} - h_{\mathrm{liquid}}$), y fracciones, densidades, entalpías, capacidades caloríficas y conductividades térmicas de las fases vapor y líquida. Este perfil se puede exportar o usar para cálculos detallados de dimensionamiento del intercambiador.

##### Parámetros del modelo. {#parámetros-del-modelo.-1}







| **Parámetro** | **Símbolo** | **Unidad** | **Valor predeterminado** |
|:---|:---|:---|:---|
| Modo de cálculo | — | — | Fracción de vapor a la salida |
| Temperatura de salida | $T_{\mathrm{out}}$ | K | 300 |
| Fracción de vapor a la salida | $\psi_{\mathrm{out}}$ | — | 0.3 |
| Número de pasos de integración | $N_{\mathrm{steps}}$ | — | 10 |
| Caída de presión en los tubos | $\Delta P_{\mathrm{tube}}$ | Pa | 0 |



#### Mezclador de energía {#sec:emixer}

##### Descripción general. {#descripción-general.-2}

El **Mezclador de energía** (*Energy Mixer*) suma hasta seis corrientes de energía de entrada en una sola corriente de energía de salida. El cálculo es un balance de energía simple y no tiene parámetros que el usuario pueda ajustar.

##### Topología de las corrientes. {#topología-de-las-corrientes.-2}

Hasta 6 entradas de energía; 1 salida de energía.

##### Ecuación de gobierno. {#ecuación-de-gobierno.}



<a id="eq:emix"></a>

\[
\dot{E}_{\mathrm{out}} = \sum_{i=1}^{N} \dot{E}_i\tag{176}
\]


donde $N \le 6$ es el número de corrientes de entrada conectadas y $\dot{E}_i$ (kW) es el flujo de energía de cada corriente.

#### Divisor de energía {#sec:esplitter}

##### Descripción general. {#descripción-general.-3}

El **Energy Splitter** divide una corriente de energía de entrada en hasta tres corrientes de energía de salida.

##### Topología de las corrientes. {#topología-de-las-corrientes.-3}

1 entrada de energía; 1–3 salidas de energía.

##### Modos de cálculo. {#modos-de-cálculo.-2}

1.  **Relaciones de división** (*Split Ratios*): el usuario especifica las fracciones $r_1, r_2, r_3$ con la restricción $\sum r_i = 1$. Cada salida recibe


<a id="eq:esplit_ratio"></a>

\[
\dot{E}_i = r_i\,\dot{E}_{\mathrm{in}}\tag{177}
\]


2.  **Especificación del flujo de energía** (*Energy Flow Specification*): el usuario especifica los flujos de energía de la primera corriente de salida (y, opcionalmente, de la segunda); la corriente restante se determina mediante el balance de energía:


<a id="eq:esplit_spec"></a>

\[
\begin{align}
                  \dot{E}_1 &= \dot{E}_{1,\mathrm{spec}} \\
                  \dot{E}_2 &= \dot{E}_{2,\mathrm{spec}} \\
                  \dot{E}_3 &= \dot{E}_{\mathrm{in}}
                               - \dot{E}_{1,\mathrm{spec}}
                               - \dot{E}_{2,\mathrm{spec}}
                  \tag{178}
    \end{align}
\]


    Los valores especificados no deben superar el flujo de energía de entrada.

#### Interruptor de corriente de energía {#sec:esswitch}

##### Descripción general. {#descripción-general.-4}

El **Interruptor de corriente de energía** (*Energy Stream Switch*) envía una corriente de energía de entrada a una de dos salidas según el resultado de una expresión booleana definida por el usuario.

##### Topología de las corrientes. {#topología-de-las-corrientes.-4}

1 entrada de energía; 2 salidas de energía.

##### Lógica de enrutamiento. {#lógica-de-enrutamiento.}

El usuario proporciona una expresión de texto que se evalúa en tiempo de ejecución. La variable disponible es:







| **Variable** | **Significado**             | **Unidad** |
|:-------------|:----------------------------|:-----------|
| `HF`         | Flujo de energía de entrada | kW         |



La regla de enrutamiento es:


<a id="eq:esswitch"></a>

\[
\dot{E}_{\mathrm{out\,1}} = \begin{cases}
        \dot{E}_{\mathrm{in}} & \text{if expression is TRUE} \\
        0 & \text{otherwise}
    \end{cases}
    \quad
    \dot{E}_{\mathrm{out\,2}} = \dot{E}_{\mathrm{in}} - \dot{E}_{\mathrm{out\,1}}\tag{179}
\]


En la expresión se admiten los operadores aritméticos y de comparación estándar (`+`, `-`, `*`, `/`, `>`, `<`, `=`, `AND`, `OR`, `NOT`) y todas las funciones de `System.Math`.

#### Interruptor de corriente de materia {#sec:msswitch}

##### Descripción general. {#descripción-general.-5}

El **Interruptor de corriente de materia** (*Material Stream Switch*) envía una corriente de materia de entrada a una de dos corrientes de materia de salida según una expresión booleana definida por el usuario, evaluada con las propiedades de la corriente de entrada.

##### Topología de las corrientes. {#topología-de-las-corrientes.-5}

1 entrada de materia; 2 salidas de materia.

##### Variables disponibles. {#variables-disponibles.}







| **Variable** | **Significado**                   | **Unidad SI**      |
|:-------------|:----------------------------------|:-------------------|
| `T`          | Temperatura                       | K                  |
| `P`          | Presión                           | Pa                 |
| `W`          | Flujo másico                      | kg s$^{-1}$      |
| `M`          | Flujo molar                       | mol s$^{-1}$     |
| `Q`          | Flujo volumétrico                 | m$^3$ s$^{-1}$ |
| `VF`         | Fracción molar de la fase vapor   | —                  |
| `LF`         | Fracción molar de la fase líquida | —                  |
| `SF`         | Fracción molar de la fase sólida  | —                  |



##### Lógica de enrutamiento. {#lógica-de-enrutamiento.-1}



<a id="eq:msswitch"></a>

\[
\text{Outlet 1} \leftarrow \begin{cases}
        \text{inlet stream} & \text{if expression is TRUE} \\
        \text{zero flow}    & \text{otherwise}
    \end{cases}
    \quad
    \text{Outlet 2} \leftarrow \begin{cases}
        \text{zero flow}    & \text{if expression is TRUE} \\
        \text{inlet stream} & \text{otherwise}
    \end{cases}\tag{180}
\]


Todas las propiedades de la corriente (composición, temperatura, presión, entalpía) se copian a la salida activa. A la salida inactiva se le asigna un flujo másico nulo con la misma composición y las mismas condiciones que la entrada.

##### Ejemplos de expresiones. {#ejemplos-de-expresiones.}

- `T > 373.15`: envía a la Salida 1 si la temperatura supera 100 $^\circ$C.

- `VF > 0.5 AND P < 500000`: envía a la Salida 1 si la corriente es predominantemente vapor a una presión inferior a 5 bar.

- `W > 1.0`: envía a la Salida 1 si el flujo másico supera 1 kg s$^{-1}$.

#### Asignador de corrientes de materia {#sec:msmapper}

##### Descripción general. {#descripción-general.-6}

El **Asignador de corrientes de materia** (*Material Stream Mapper*) copia una corriente de materia de entrada a una corriente de salida y, opcionalmente, sustituye propiedades seleccionadas y los flujos de compuestos individuales. Es especialmente útil para:

- conectar corrientes que usan listas de compuestos diferentes (asignación de compuestos);

- imponer una temperatura, presión, caudal o especificación de flash específicos aguas abajo sin cambiar la corriente aguas arriba;

- escalar las cantidades de compuestos individuales por una fracción fija o un valor absoluto.

##### Topología de las corrientes. {#topología-de-las-corrientes.-6}

1 entrada de materia (Corriente de origen (*Source Stream*)); 1 salida de materia (Corriente de destino (*Target Stream*)).

##### Procedimiento de cálculo. {#procedimiento-de-cálculo.}

1.  Se copian todas las propiedades de la entrada a la salida: $\text{outlet} \leftarrow \text{inlet}$.

2.  Se aplican las sustituciones de propiedades opcionales en el siguiente orden:

    1.  Especificación de flash (T-P, P-H, etc.)

    2.  Sustitución de la temperatura: $T_{\mathrm{out}} = T_{\mathrm{spec}}$

    3.  Sustitución de la presión: $P_{\mathrm{out}} = P_{\mathrm{spec}}$

    4.  Sustitución del flujo total (másico, molar o volumétrico)

3.  Se aplican las sustituciones de cantidad por compuesto para cada compuesto $c$:


<a id="eq:msmap_comp"></a>

\[
\dot{m}_c^{\mathrm{out}} = \begin{cases}
                      \dot{m}_{c,\mathrm{spec}}  & \text{(Mass Flow mode)} \\
                      \dot{n}_{c,\mathrm{spec}} M_c & \text{(Molar Flow mode)} \\
                      \dot{m}_c^{\mathrm{in}} \times v_c/100 &
                                  \text{(Percentage of Source mode)}
                  \end{cases}\tag{181}
\]


    donde $v_c$ es el porcentaje especificado por el usuario y $M_c$ es la masa molar del compuesto $c$.

4.  Se aplican las asignaciones de compuestos: se transfiere el flujo másico del compuesto $c_1$ al compuesto $c_2$ y se anula $c_1$:


<a id="eq:msmap_remap"></a>

\[
\dot{m}_{c_2}^{\mathrm{out}} \mathrel{+}=
                      \dot{m}_{c_1}^{\mathrm{in}},
                  \qquad
                  \dot{m}_{c_1}^{\mathrm{out}} = 0\tag{182}
\]


Después de aplicar todas las sustituciones, la corriente de salida se marca para recálculo, de modo que el paquete de propiedades termodinámicas actualice el estado de equilibrio de forma coherente.

##### Opciones de sustitución. {#opciones-de-sustitución.}







| **Sustitución** | **Descripción** |
|:---|:---|
| Especificación de flash | Cambia el tipo de flash (p. ej. T-P, P-H, P-VF) |
| Temperatura | Fija la temperatura de salida en un valor especificado |
| Presión | Fija la presión de salida en un valor especificado |
| Caudal | Fija el flujo total másico, molar o volumétrico |
| Cantidad de compuesto | Fija el flujo másico, el flujo molar o el porcentaje del flujo de entrada de cada compuesto |
| Asignación de compuestos | Renombra/reasigna un compuesto mediante transferencia de flujo másico |



#### Editor de propiedades termodinámicas {#sec:thermopropedit}

##### Descripción general. {#descripción-general.-7}

El **Editor de propiedades termodinámicas** (*Thermo Property Editor*) es un bloque de paso que ofrece una interfaz gráfica para ver y modificar los parámetros del paquete de propiedades termodinámicas (coeficientes de interacción binaria, parámetros de la ecuación de estado, parámetros del modelo de actividad, etc.) asociados a una corriente de materia del diagrama de flujo.

##### Topología de las corrientes. {#topología-de-las-corrientes.-7}

1 entrada de materia; 1 salida de materia.

##### Cálculo. {#cálculo.}

La corriente de salida es una copia directa de la corriente de entrada ($\text{outlet} \leftarrow \text{inlet}$); no se realiza ninguna transformación de la materia. El único propósito del bloque es exponer los ajustes del paquete de propiedades para editarlos de forma interactiva sin que el usuario tenga que ir al editor global del paquete de propiedades.

##### Casos de uso típicos. {#casos-de-uso-típicos.}

- Ajustar los parámetros de interacción binaria ($k_{ij}$) para una parte específica del diagrama de flujo sin alterar el paquete de propiedades global.

- Revisar los parámetros de componente puro (propiedades críticas, factor acéntrico, etc.) de los componentes de una corriente específica.

- Comparar las predicciones del paquete de propiedades con datos experimentales en un punto conveniente del diagrama de flujo.

#### Suposiciones y limitaciones (operaciones unitarias adicionales)

1.  **Aeroenfriador 2, suposición de aire puro**: el fluido del lado frío se trata como 100 % aire con el paquete de propiedades de Raoult. El modelo no admite aire húmedo ni otros medios de enfriamiento.

2.  **Aeroenfriador 2, sin modelo de aletas**: el modelo actual calcula el área de la superficie externa del tubo liso (Ec. [169](#eq:ac_area)) y no tiene en cuenta las superficies extendidas (aletas). Si los usuarios tienen tubos aleteados, deben aplicar externamente a $A$ una corrección equivalente por eficiencia de aleta.

3.  **Aeroenfriador 2, corrección por flujo cruzado**: el factor de corrección $F$ se deduce para una disposición de una carcasa y dos pasos por los tubos. Otras configuraciones requieren un ajuste manual de $F$.

4.  **Evaporador de película descendente, sin modelo de temperatura de pared**: el flujo de calor se distribuye uniformemente a lo largo del tubo (caída de presión lineal); el modelo no captura el secado local ni los efectos de nucleación.

5.  **Evaporador de película descendente, flash de equilibrio en cada paso**: el modelo supone equilibrio termodinámico en cada paso de integración, lo que equivale a suponer un tiempo de residencia infinitamente largo. Las limitaciones de transferencia de masa no se modelan.

6.  **Interruptores de corrientes, evaluación instantánea**: la expresión booleana se evalúa una vez por iteración del solver con las propiedades actuales de la corriente. El modelo no incluye lógica de histéresis ni de banda muerta; si los usuarios necesitan histéresis, deben implementarla con un script de Python personalizado.

7.  **Asignador de corrientes de materia, sin balance de energía**: las sustituciones de propiedades (temperatura, presión, flujo) se aplican directamente sin verificar un balance global de energía o de masa alrededor del bloque. Es responsabilidad del usuario asegurarse de que los valores sustituidos sean físicamente coherentes.

8.  **Requisito Premium**: todas las operaciones unitarias adicionales requieren una suscripción activa de DWSIM Premium Supporter.

#### Reactor de polimerización por radicales libres

##### Descripción general {#descripción-general-9}

El **Reactor de polimerización** (*Polymerization Reactor*) modela una polimerización por radicales libres homogénea e isotérmica de uno o dos monómeros. Resuelve los balances de población en estado estacionario o transitorios por el *método de los momentos* e informa la conversión del monómero, las masas molares promedio en número y en peso ($M_n$, $M_w$), el índice de polidispersidad (PDI) y, para dos monómeros, la composición del copolímero. Un mismo recipiente puede operarse de cuatro formas:

- **Tanque agitado continuo (CSTR)**: un reactor perfectamente mezclado resuelto en estado estacionario; la composición se fija en la condición de salida.

- **Flujo pistón / por lotes (PFR)** (*Plug flow / batch (PFR)*): los balances se integran a lo largo del tiempo de residencia; la composición deriva a medida que se agota el monómero más reactivo.

- **Semicontinuo**: una carga inicial más una alimentación dosificada; si se alimenta el monómero reactivo, la composición del copolímero se mantiene constante.

- **Modo dinámico**: el integrador dinámico de DWSIM conduce el reactor como un volumen retenido perfectamente mezclado, y se obtienen las trayectorias transitorias de la conversión y de la masa molar.

El modelo cinético sigue el esquema estándar de radicales libres : descomposición del iniciador, propagación, terminación por combinación y por desproporción, y transferencia de cadena al monómero y a un solvente o agente de transferencia de cadena. Para dos monómeros se usa el *modelo terminal* , y los promedios de la masa molar se obtienen con el método de las constantes de velocidad pseudocinéticas . El efecto de autoaceleración (gel) está disponible como una reducción opcional de las constantes de velocidad en función de la conversión.

##### Topología de las corrientes {#topología-de-las-corrientes-5}







| **Puerto** | **Sentido** | **Descripción** |
|:---|:---|:---|
| Alimentación | Entrada (materia) | Monómero(s), iniciador, solvente / CTA opcional |
| Producto | Salida (materia) | Alimentación sin reaccionar más el polímero |
| Energía | Entrada (energía) | Carga térmica (modos isotérmico / de temperatura de salida) |



El monómero, el iniciador, el solvente opcional y el polímero producto se identifican por nombres de compuestos configurables. El polímero producto es un pseudocomponente no volátil que ya está presente en el diagrama de flujo (por ejemplo, un polímero de PC-SAFT); su masa molar se fija en el valor calculado de $M_n$. Las correlaciones de capacidad calorífica de un pseudocomponente se almacenan por kmol a su masa molar, por lo que el reactor las escala por el mismo factor que la masa molar: la capacidad calorífica específica del polímero, y con ella su entalpía específica, sigue siendo la de su química, sea cual sea la longitud de la cadena. Si se define un segundo monómero, el reactor pasa al modelo de copolimerización binaria.

##### Esquema cinético {#sec:poly_kinetics}

Cada constante de velocidad tiene la forma de Arrhenius $k = A\,\exp(-E/RT)$, con el factor preexponencial $A$ en s$^{-1}$ (iniciador) o L mol$^{-1}$ s$^{-1}$ (bimolecular) y la energía de activación $E$ en J mol$^{-1}$. Para un solo monómero, las etapas elementales son



<a id="eq:poly_init"></a><a id="eq:poly_prop"></a><a id="eq:poly_term"></a><a id="eq:poly_transfer"></a>

\[
\begin{align}
    \text{Initiation:}    &\quad \ce{I ->[k_d] 2R^{.}}, \qquad
                                  \ce{R^{.} + M ->[k_i] P_1^{.}} \tag{183}\\
    \text{Propagation:}   &\quad \ce{P_n^{.} + M ->[k_p] P_{n+1}^{.}} \tag{184}\\
    \text{Termination:}   &\quad \ce{P_n^{.} + P_m^{.} ->[k_{tc}] D_{n+m}}, \quad
                                  \ce{P_n^{.} + P_m^{.} ->[k_{td}] D_n + D_m} \tag{185}\\
    \text{Transfer:}      &\quad \ce{P_n^{.} + M ->[k_{trM}] D_n + P_1^{.}}, \quad
                                  \ce{P_n^{.} + S ->[k_{trS}] D_n + P_1^{.}} \tag{186}
\end{align}
\]


donde $I$ es el iniciador, $M$ el monómero, $S$ el solvente o agente de transferencia de cadena, $P_n^{.}$ un radical vivo de longitud $n$ y $D_n$ una cadena muerta. La constante de terminación total es $k_t = k_{tc} + k_{td}$.

###### Población de radicales

La concentración de radicales vivos se obtiene con la suposición de estado cuasiestacionario (la vida de los radicales es mucho más corta que el tiempo del reactor), lo que da el resultado clásico


<a id="eq:poly_mu0"></a>

\[
\mu_0 = \sqrt{\frac{f\,k_d\,[I]}{k_t}}\tag{187}
\]


donde $f$ es la eficiencia del iniciador y $\mu_0$ es la concentración total de radicales vivos (el momento vivo de orden cero).

##### CSTR en estado estacionario {#sec:poly_cstr}

En un reactor perfectamente mezclado de volumen $V$ alimentado a un caudal volumétrico $Q$, el tiempo de residencia es $\theta = V/Q$. El iniciador se descompone con cinética de primer orden, por lo que su salida tiene forma cerrada,


<a id="eq:poly_initiator"></a>

\[
[I] = \frac{[I]_{\mathrm{in}}}{1 + k_d\,\theta}\tag{188}
\]


y el monómero, que se consume por propagación y por transferencia al monómero, sigue


<a id="eq:poly_monomer"></a>

\[
[M] = \frac{[M]_{\mathrm{in}}}{1 + \theta\,(k_p + k_{trM})\,\mu_0},
    \qquad
    X = 1 - \frac{[M]}{[M]_{\mathrm{in}}},
    \qquad
    R_p = k_p\,\mu_0\,[M]\tag{189}
\]


donde $X$ es la conversión y $R_p$ la velocidad de polimerización.

###### Método de los momentos

Con el cierre de distribución más probable (exacto en el límite de cadenas largas), los momentos vivos quedan determinados por la probabilidad de propagación


<a id="eq:poly_alpha"></a>

\[
\alpha = \frac{k_p\,[M]}{k_p\,[M] + \Psi},
    \qquad
    \Psi = k_t\,\mu_0 + k_{trM}\,[M] + k_{trS}\,[S]\tag{190}
\]


donde $\Psi$ es la velocidad total de detención de cadenas. Los dos primeros momentos vivos son


<a id="eq:poly_livemoments"></a>

\[
\mu_1 = \frac{\mu_0}{1-\alpha},
    \qquad
    \mu_2 = \frac{\mu_0\,(1+\alpha)}{(1-\alpha)^2}\tag{191}
\]


Las cadenas muertas se generan por terminación y por transferencia. Si se escribe la velocidad de transferencia como $\tau = k_{trM}\,[M] + k_{trS}\,[S]$, los términos fuente de los momentos son


<a id="eq:poly_G0"></a><a id="eq:poly_G1"></a><a id="eq:poly_G2"></a>

\[
\begin{align}
    G_0 &= \tau\,\mu_0 + \left(k_{td} + \tfrac{1}{2}k_{tc}\right)\mu_0^2
    \tag{192}\\
    G_1 &= \tau\,\mu_1 + k_t\,\mu_0\,\mu_1
    \tag{193}\\
    G_2 &= \tau\,\mu_2 + k_t\,\mu_0\,\mu_2 + k_{tc}\,\mu_1^2
    \tag{194}
\end{align}
\]


El factor $\tfrac{1}{2}k_{tc}$ en $G_0$ cuenta una cadena muerta por cada evento de combinación, mientras que el término $k_{tc}\,\mu_1^2$ en $G_2$ es la convolución de dos cadenas que se combinan. En un CSTR, las cadenas muertas solo se generan y se arrastran hacia la salida, por lo que cada momento muerto es explícito,


<a id="eq:poly_deadmoments"></a>

\[
\lambda_k = \theta\,G_k\tag{195}
\]


y los promedios de la masa molar se obtienen directamente:


<a id="eq:poly_mnmw"></a>

\[
M_n = M_0\,\frac{\lambda_1}{\lambda_0},
    \qquad
    M_w = M_0\,\frac{\lambda_2}{\lambda_1},
    \qquad
    \mathrm{PDI} = \frac{\lambda_0\,\lambda_2}{\lambda_1^2}\tag{196}
\]


donde $M_0$ es la masa molar del monómero. En el límite de cadenas largas, la polidispersidad alcanza los valores teóricos de $3/2$ para una terminación únicamente por combinación y de $2$ para una terminación únicamente por desproporción ; la transferencia de cadena la ensancha hacia $2$.

##### Copolimerización binaria (modelo terminal) {#sec:poly_copolymer}

Con un segundo monómero, el reactor usa el modelo terminal, en el que la reactividad de una cadena en crecimiento depende solo de la unidad terminal. La propagación se describe con las dos constantes de homopropagación $k_{p,11}$, $k_{p,22}$ y las dos relaciones de reactividad


<a id="eq:poly_ratios"></a>

\[
r_1 = \frac{k_{p,11}}{k_{p,12}},
    \qquad
    r_2 = \frac{k_{p,22}}{k_{p,21}}\tag{197}
\]


La fracción de radicales que terminan en el monómero 1 se obtiene del estado estacionario de los tipos de radicales,


<a id="eq:poly_phi"></a>

\[
\phi_1 = \frac{k_{p,21}\,[M_1]}{k_{p,21}\,[M_1] + k_{p,12}\,[M_2]}\tag{198}
\]


y la composición instantánea del copolímero es la ecuación de Mayo-Lewis


<a id="eq:poly_mayolewis"></a>

\[
F_1 = \frac{r_1 f_1^2 + f_1 f_2}
               {r_1 f_1^2 + 2 f_1 f_2 + r_2 f_2^2}\tag{199}
\]


donde $f_i = [M_i]/([M_1]+[M_2])$ es la fracción molar del monómero y $F_1$ es la fracción molar del monómero 1 en el copolímero formado. El reactor obtiene $F_1$ directamente de las velocidades de consumo de los monómeros, por lo que es idéntica a la Ec. [199](#eq:poly_mayolewis) por construcción.

###### Masa molar por el método pseudocinético

Los promedios de la masa molar se obtienen al tratar la copolimerización como una homopolimerización con constantes de velocidad pseudocinéticas (promediadas por fracción de radicales) . La constante de pseudopropagación es $\bar{k}_p = R_p/(\mu_0\,[M])$ con $[M] = [M_1]+[M_2]$, la constante promedio de transferencia de cadena al monómero es $\bar{k}_{trM} = \phi_1 k_{trM,1} + \phi_2 k_{trM,2}$, y la masa promedio de la unidad repetitiva es


<a id="eq:poly_mbar"></a>

\[
\bar{M} = F_1\,M_{0,1} + (1 - F_1)\,M_{0,2}\tag{200}
\]


Las Ecuaciones [190](#eq:poly_alpha)–[196](#eq:poly_mnmw) se aplican entonces con $k_p \to \bar{k}_p$, $M_0 \to \bar{M}$ y los términos de transferencia construidos a partir de las constantes promediadas. La transferencia de cadena y el efecto gel no cambian las relaciones de reactividad, por lo que la composición y la masa molar están desacopladas: la composición siempre sigue la Ec. [199](#eq:poly_mayolewis), mientras que la transferencia y el efecto gel actúan solo sobre la longitud de la cadena.

##### Efecto gel (Trommsdorff) {#sec:poly_gel}

A conversión elevada, el medio se espesa y la terminación de las cadenas pasa a estar controlada por la difusión, lo que causa autoaceleración . Esto se representa con un factor multiplicativo $g(X) \in (0,1]$ sobre la constante de terminación y, opcionalmente, sobre la constante de propagación cerca de la vitrificación (el efecto vítreo), con la forma empírica exponencial-polinómica


<a id="eq:poly_gel"></a>

\[
g(X) = \exp\!\left[-\left(c_1 X + c_2 X^2 + c_3 X^3\right)\right]\tag{201}
\]


de modo que $k_t(X) = k_{t,0}\,g_t(X)$ y $k_p(X) = k_{p,0}\,g_p(X)$. Como los factores dependen de la conversión, que a su vez depende de ellos, se resuelven con una iteración de punto fijo alrededor de los balances del reactor; cuando el modelo está desactivado, que es el valor predeterminado ($g \equiv 1$), la cinética no cambia. Un valor menor de $k_t$ aumenta tanto la conversión como la masa molar, y así reproduce la autoaceleración observada.

##### Operación en flujo pistón y por lotes {#sec:poly_pfr}

Un reactor de flujo pistón (o, de forma equivalente, un reactor por lotes, si el tiempo de residencia se lee como tiempo de reacción) no está perfectamente mezclado en la dirección del flujo, por lo que la composición *deriva* a medida que aumenta la conversión. Los balances del monómero, del iniciador, de los momentos de las cadenas muertas y del monómero incorporado se integran a lo largo del tiempo de residencia con un método de Runge-Kutta de cuarto orden, y la cinética instantánea de las Secciones [CSTR en estado estacionario](#sec:poly_cstr) y [Copolimerización binaria (modelo terminal)](#sec:poly_copolymer) se evalúa punto a punto. El reactor informa tanto la composición *instantánea* (el valor de Mayo-Lewis a la relación local de monómeros, que cambia a lo largo del reactor) como la composición *acumulada* (el promedio sobre todo el polímero formado),


<a id="eq:poly_cumcomp"></a>

\[
F_1^{\mathrm{cum}} = \frac{\Psi_1}{\Psi_1 + \Psi_2}\tag{202}
\]


donde $\Psi_i$ son los moles totales del monómero $i$ incorporados a las cadenas. Para una alimentación no azeotrópica, las dos divergen a medida que se agota el monómero más reactivo; en la composición azeotrópica ($F_1 = f_1$), la composición no deriva. La polidispersidad acumulada se ensancha más allá del límite instantáneo por combinación de $3/2$ a medida que el lote acumula cadenas formadas en condiciones cambiantes.

##### Operación semicontinua y control de la composición {#sec:poly_semibatch}

En un reactor semicontinuo, el volumen retenido crece a medida que se añade alimentación, por lo que los balances se escriben sobre cantidades totales (moles, volumen) y no sobre concentraciones, y se integran en el tiempo. La política de alimentación es una carga inicial más caudales molares y volumétricos de alimentación constantes durante una ventana de alimentación. Si se dosifica el monómero más reactivo durante la operación, la relación de monómeros en el reactor y, por lo tanto, la composición instantánea del copolímero se mantienen aproximadamente constantes. Esa es la vía industrial para obtener un copolímero uniforme. En el límite de *escasez* de monómero (un flujo de radicales alto y una alimentación lenta), los monómeros reaccionan tan rápido como se alimentan, por lo que la composición del copolímero es igual a la composición de la *alimentación* y no al valor de Mayo-Lewis de esa relación, y la deriva se suprime.

##### Modo dinámico {#sec:poly_dynamic}

Cuando el diagrama de flujo se resuelve en modo dinámico, el integrador de DWSIM hace avanzar el reactor como un volumen retenido perfectamente mezclado: en cada paso de integración, la alimentación de entrada se añade al volumen retenido, la reacción se integra a lo largo del paso, y la conversión, los promedios de la masa molar y la composición se actualizan a partir del estado acumulado. Si se carga el recipiente y luego se corta la alimentación, se reproduce la trayectoria por lotes; si se dosifica la alimentación, se reproduce la trayectoria semicontinua. El paso se subintegra internamente, por lo que un paso de integración grueso sigue siendo preciso. La operación es isotérmica.

##### Balance de energía {#sec:poly_energy}

El calor liberado por la polimerización es proporcional al monómero convertido,


<a id="eq:poly_qgen"></a>

\[
\dot{Q}_{\mathrm{gen}} = \dot{n}_{\mathrm{conv}}\,(-\Delta H_p)\tag{203}
\]


donde $\dot{n}_{\mathrm{conv}}$ es la velocidad molar de monómero incorporado a las cadenas (ambos monómeros en el modo de copolímero) y $\Delta H_p < 0$ es el calor de polimerización por mol de monómero. En la operación isotérmica o de temperatura de salida, la carga térmica mantiene el reactor a la temperatura fijada, $\dot{Q} = \dot{m}\,c_p\,(T_r - T_{\mathrm{in}}) - \dot{Q}_{\mathrm{gen}}$ (negativa cuando se extrae calor, el caso habitual de una polimerización exotérmica). En la operación adiabática no se extrae calor, y el aumento de temperatura y la conversión están acoplados mediante la Ec. [203](#eq:poly_qgen) y las constantes de Arrhenius; se resuelven juntos hasta un punto fijo.

###### Balance de masa

El polímero formado lleva la masa del monómero que reaccionó, tomada a la masa molar del compuesto monómero, más la masa del iniciador consumido, cuyos fragmentos pasan a ser grupos terminales de las cadenas. El polímero que ya está presente en la alimentación conserva su masa y sale como moles del mismo compuesto al nuevo valor de $M_n$. Por lo tanto, el flujo másico del producto es igual al flujo másico de la alimentación, y el monómero sin reaccionar en el producto coincide con la conversión informada.

##### Emisión de la distribución de masas molares {#sec:poly_mwd}

De forma predeterminada, el polímero sale del reactor como un solo compuesto agrupado cuya masa molar se fija en $M_n$. Opcionalmente, el reactor emite una distribución real de masas molares: la distribución de Schulz-Zimm o log-normal que reproduce los valores calculados de $M_n$ y $M_w$ se discretiza en un conjunto de cortes de pseudocomponentes que comparten los parámetros del polímero base, y la masa que reaccionó se distribuye entre los cortes de modo que se conserven tanto la masa total como la masa molar promedio en número. Un conjunto de cortes no volátiles permite que el paquete de propiedades aguas abajo resuelva la desvolatilización (la eliminación del monómero residual mientras el polímero permanece en el líquido). Cada corte es un clon del polímero base a su propia masa molar, con sus correlaciones de capacidad calorífica escaladas de la misma manera, por lo que todos los cortes comparten la capacidad calorífica específica del polímero base.

##### Parámetros del modelo {#sec:poly_parameters}

###### Configuración







| **Parámetro**            | **Símbolo**    | **Unidad SI**  |
|:-------------------------|:---------------|:---------------|
| Volumen del reactor      | $V$          | m$^3$        |
| Temperatura de operación | $T_r$        | K              |
| Calor de polimerización  | $\Delta H_p$ | J mol$^{-1}$ |
| Eficiencia del iniciador | $f$          | –              |



###### Constantes de velocidad de Arrhenius

Cada constante se introduce como un factor preexponencial $A$ y una energía de activación $E$: descomposición del iniciador ($k_d$), propagación ($k_p$), terminación por combinación ($k_{tc}$) y por desproporción ($k_{td}$), transferencia al monómero ($k_{trM}$) y transferencia al solvente ($k_{trS}$). En el modo de copolímero, el segundo monómero añade su constante de propagación $k_{p,22}$, su constante de transferencia al monómero, su masa molar y las dos relaciones de reactividad $r_1$, $r_2$. Se incluyen como puntos de partida un ajuste predefinido de estireno/AIBN (homopolímero) y uno de estireno/metacrilato de metilo (copolímero), y se deben reemplazar con datos del sistema de interés.

###### Efecto gel y distribución

El modelo de gel está desactivado de forma predeterminada. Cuando se activa, el usuario suministra los coeficientes de terminación $c_1$, $c_2$, $c_3$ (y, opcionalmente, los coeficientes de propagación) de la Ec. [201](#eq:poly_gel). La emisión de la distribución se controla con el número de cortes y la forma de la distribución.

##### Supuestos y limitaciones

1.  **Medio homogéneo e isotérmico**: el contenido del reactor es una sola fase perfectamente mezclada (CSTR, semicontinuo, dinámico) o una corriente en flujo pistón (PFR), a una temperatura uniforme. El modelo no representa las polimerizaciones en emulsión, en suspensión ni por precipitación.

2.  **Radicales en estado cuasiestacionario**: la población de radicales vivos sigue la Ec. [187](#eq:poly_mu0); se supone que la vida de los radicales es mucho más corta que el tiempo del reactor o del paso.

3.  **Cierre de cadenas largas / más probable**: los momentos de los radicales vivos se cierran con la distribución más probable, exacta en el límite de cadenas largas.

4.  **Modelo de copolimerización terminal**: la reactividad depende solo de la unidad terminal; el modelo no incluye los efectos de la penúltima unidad. La masa molar usa el promedio pseudocinético, y la transferencia al monómero se considera independiente de cuál sea el monómero abstraído.

5.  **Densidad constante**: el flujo volumétrico (y, en semicontinuo, el volumen retenido) es aditivo en la alimentación; se desprecia el cambio de volumen por la reacción.

6.  **Efecto gel empírico**: los factores de gel y vítreo son una correlación empírica en la conversión (Ec. [201](#eq:poly_gel)); los coeficientes son específicos de cada sistema y se deben ajustar a datos.

##### Procedimiento de solución numérica

1.  Se leen las condiciones de la alimentación y los flujos molares del monómero, del iniciador y del solvente opcional; se forman las concentraciones de entrada y el tiempo de residencia $\theta = V/Q$.

2.  Se determina la temperatura de reacción $T_r$ a partir del modo de operación (isotérmico, temperatura de salida o adiabático); en la operación adiabática, se itera $T_r$ y la conversión hasta un punto fijo mediante el balance de energía.

3.  Se resuelve la cinética a $T_r$:

    1.  *CSTR:* los balances en forma cerrada (Ecs. [188](#eq:poly_initiator)–[195](#eq:poly_deadmoments)), con un punto fijo externo para los factores de gel y, en el modo de copolímero, una iteración interna para los balances acoplados de los monómeros.

    2.  *PFR / por lotes:* se integran los balances a lo largo del tiempo de residencia por Runge-Kutta.

    3.  *Semicontinuo / dinámico:* se integran en el tiempo los balances de cantidades totales, y se añade la alimentación en cada paso.

4.  Se forman $M_n$, $M_w$, el PDI (Ec. [196](#eq:poly_mnmw)) y, en el modo de copolímero, la composición (Ec. [199](#eq:poly_mayolewis) o [202](#eq:poly_cumcomp)).

5.  Se aplica el balance de energía (Ec. [203](#eq:poly_qgen)) y se fija la carga térmica.

6.  Se escribe la salida: monómero(s) e iniciador sin reaccionar, más el polímero (el monómero que reaccionó y el iniciador consumido, y el polímero de la alimentación con su propia masa) como un compuesto agrupado a $M_n$ o como la distribución emitida.

##### Flujo de trabajo típico

1.  Agregue el polímero producto como un compuesto no volátil al diagrama de flujo (por ejemplo, un polímero de PC-SAFT), y agregue el o los monómeros y el iniciador.

2.  Coloque el bloque *Reactor de polimerización* (*Polymerization Reactor*) y conecte las corrientes de alimentación, de producto y (para la operación isotérmica o de temperatura de salida) de energía.

3.  En el editor, seleccione el modelo de flujo (CSTR, PFR/por lotes) y el modo de operación (isotérmico, adiabático, temperatura de salida). Asigne los compuestos monómero, iniciador, solvente opcional y polímero producto; para un copolímero, asigne también el segundo monómero y las relaciones de reactividad.

4.  Cargue un ajuste predefinido o introduzca las constantes de Arrhenius, la eficiencia del iniciador, el calor de polimerización y (opcionalmente) los coeficientes de gel.

5.  Para emitir una distribución de masas molares, fije el número de cortes y la forma, genere los cortes y active la emisión de la distribución.

6.  Ejecute la simulación y lea la conversión, $M_n$, $M_w$, el PDI y la composición del copolímero en la pestaña **Resultados** (*Results*). Para un estudio transitorio, configure un programa dinámico y observe la conversión y la masa molar a lo largo del tiempo.

##### Ejemplo resuelto

Una polimerización de estireno en masa iniciada con AIBN a 60 °C en un CSTR con un tiempo de residencia de una hora y 0.02 mol L$^{-1}$ de iniciador da una conversión de unos pocos por ciento, una masa molar promedio en número del orden de $10^5$ g mol$^{-1}$ y una polidispersidad cercana al límite por combinación de $1.5$, ligeramente ensanchada por la transferencia al monómero. Si se reemplaza el estireno por una alimentación de estireno/metacrilato de metilo y se asignan las relaciones de reactividad $r_1 = 0.52$, $r_2 = 0.46$, se obtiene un copolímero casi alternado (ambas relaciones son menores que uno): para una alimentación equimolar, la composición instantánea es cercana a $0.5$, y si la misma alimentación se opera por lotes hasta una conversión elevada, la fracción de estireno deriva hacia abajo a medida que se agota el monómero más rápido, mientras que una alimentación semicontinua con escasez de monómero a la relación objetivo mantiene constante la composición.

#### Despresurización de recipientes (blowdown) {#sec:vessel_depressurization}

##### Descripción general {#descripción-general-10}

La herramienta **Despresurización de recipientes** (*Vessel Depressurization*) (menú Dinámica (*Dynamics*), tanto en la interfaz clásica como en la multiplataforma) calcula la historia de la presión, la temperatura, el flujo liberado y la temperatura de la pared de un recipiente que se despresuriza a través de un orificio de restricción o de una válvula de blowdown, o que está expuesto a un incendio de charco mientras alivia. Responde a las preguntas que plantea un estudio de despresurización en el sentido de la norma API Standard 521 : cuánto tarda el recipiente en llegar a una presión objetivo, cuáles son las temperaturas mínimas del fluido y del metal (la verificación de la temperatura mínima de diseño del metal), qué caudal de alivio impone un incendio y cuánto se calienta el metal no mojado.

La herramienta toma como origen una corriente de materia del diagrama de flujo, que aporta la composición y el paquete de propiedades (en la interfaz clásica también se puede asociar a una corriente mediante Utilidades (*Utilities*), Agregar utilidad (*Add Utility*)). Todo lo demás se introduce en la propia utilidad: la presión y la temperatura iniciales, el nivel de líquido inicial, la orientación y las dimensiones del recipiente, el tipo de cabezal, el espesor y el material de la pared, la altura de la boquilla de salida, el diámetro del orificio y el coeficiente de descarga (o el $C_v$ de una válvula), la contrapresión, el tiempo de apertura de la válvula, el caso térmico (adiabático, incendio o isotérmico), la temperatura ambiente, los parámetros de incendio de API 521, el paso de tiempo y la duración. Los resultados son un resumen (tiempo hasta la presión de parada, flujo máximo, masa liberada, temperaturas mínimas del fluido y de la pared, temperatura máxima de la pared seca), tres gráficos (presión, temperaturas, flujo liberado) y la serie temporal completa, que se puede exportar.

La utilidad ejecuta los mismos modelos dinámicos de recipiente y de válvula que usa un diagrama de flujo dinámico; construye un diagrama de flujo privado con un recipiente, una válvula de blowdown y un sumidero, y lo integra con el integrador estándar. Por lo tanto, las propiedades dinámicas que se describen a continuación también están disponibles en un bloque Recipiente (*Vessel*) de una simulación dinámica.

##### Contenido del recipiente

El recipiente es un volumen rígido $V$ que contiene una masa $m$ del fluido a una temperatura $T$ y una presión $P$ uniformes. Durante un paso de tiempo $\Delta t$, el contenido cambia según los flujos de entrada y de salida,


\[
m_{1} = m_{0} + \sum_{\text{in}} \dot{m}_{i}\,\Delta t
              - \sum_{\text{out}} \dot{m}_{o}\,\Delta t ,
\]


y, con la propiedad **Rigorous Energy Balance (UV)** activada, la energía interna cambia según la entalpía que entra y sale y según el calor recibido a través de la pared,


<a id="eq:blowdown_uv"></a>

\[
U_{1} = m_{0}\,h_{0} - P_{0}\,V
            + \sum_{\text{in}} \dot{m}_{i} h_{i}\,\Delta t
            - \sum_{\text{out}} \dot{m}_{o} h_{o}\,\Delta t
            + Q\,\Delta t .\tag{204}
\]


El nuevo estado es la solución de un flash volumen-energía interna: la temperatura y la presión a las que la mezcla de masa $m_{1}$ ocupa exactamente $V$ con la energía interna $U_{1}$. El flash se resuelve como una búsqueda externa de la temperatura cerrada por un flash volumen-temperatura para la presión, de modo que el contenido siempre está sobre la superficie presión-volumen-temperatura-energía del propio paquete de propiedades. Por lo tanto, un gas que se expande a través del orificio se enfría a lo largo de la isentrópica corregida por el calor que recibe, un líquido en ebullición se enfría a lo largo de su curva de burbuja, y un incendio calienta el contenido y eleva su presión. Si el balance de energía está desactivado, se mantiene el comportamiento anterior: el contenido se somete a un flash a temperatura constante, que es el caso isotérmico.

Dos detalles de los flashes de volumen son importantes para un blowdown. Un compuesto puro (o una mezcla con más del 99.9 % de un compuesto, en la que se convierte un inventario de CO$_2$ o de vapor de agua despojado) no tiene una ventana de presión bifásica: a una temperatura dada es líquido por encima de su presión de vapor, vapor por debajo de ella, y cualquier división es posible exactamente en ella. El flash volumen-temperatura trata ese caso con la presión de burbuja del paquete y la regla de la palanca entre los volúmenes del líquido y del vapor saturados. Un líquido comprimido toma su volumen saturado de la correlación de densidad del líquido del paquete y su compresión de la ecuación de estado, de modo que la presión, el volumen y la energía interna provienen de una sola superficie coherente; la corrección por presión de las correlaciones de densidad es demasiado rígida cerca del punto crítico, y si se usa sola, hace que un recipiente lleno de líquido pierda la mayor parte de su presión en el primer paso. Por encima del lugar crítico de la mezcla, donde no existe un punto de burbuja, la fase densa toma su volumen de la ecuación de estado.

La propiedad **Minimum Pressure** es un piso: un recipiente venteado a la atmósfera, o equipado con un rompedor de vacío, se queda a esa presión y conserva su nivel de líquido una vez que termina el blowdown.

##### Salidas

El nivel de líquido se obtiene del volumen de líquido del flash y de la geometría del recipiente (cilindro vertical u horizontal con los cabezales seleccionados). La salida de gas lleva vapor mientras el nivel está por debajo de su boquilla y líquido una vez que el nivel la alcanza, con una mezcla ponderada por masa en una banda de transición corta para que la integración nunca vea un escalón. Con la boquilla en la parte superior (el valor predeterminado), un recipiente lleno de líquido se despresuriza como líquido hasta que se forma un espacio de gas; con la boquilla a media altura, una tubería despresurizada a través de un orificio en su extremo deja pasar líquido hasta que el nivel baja por debajo del orificio; una boquilla por debajo de la parte superior se toma como un orificio que abarca su propio diámetro, de modo que la salida deja pasar una mezcla mientras el nivel está dentro de ella. Con la opción **Gas Outlet Homogeneous**, la salida toma el contenido con su calidad global mientras existen ambas fases, que es el flujo bifásico homogéneo de una tubería despresurizada a través de un orificio en su extremo, donde el flujo arrastra el líquido hacia el orificio. La salida de líquido es la imagen especular: lleva líquido mientras el nivel está por encima de su boquilla y gas una vez que el nivel ha bajado por debajo de ella, que es el caso de gas blow-by que se tiene que verificar en un sistema de baja presión aguas abajo. La fracción de gas de la salida de líquido y la fracción de líquido de la salida de gas se informan como propiedades de solo lectura.

##### Orificio de blowdown

La válvula de blowdown es un bloque Válvula (*Valve*) en modo $K_v$ con la opción **Use Orifice Flow**, definida por su diámetro $d$ y su coeficiente de descarga $C_d$. El flujo másico es el de una tobera de equilibrio homogéneo sobre la isentrópica del propio paquete de propiedades. El fluido se expande desde el estado del recipiente $(h_{0}, s_{0})$ hasta una presión en la garganta $P_{t}$ a lo largo de la isentrópica, y el flujo másico por unidad de área es


<a id="eq:blowdown_hem"></a>

\[
G(P_{t}) = \frac{\sqrt{2\,\left[h_{0} - h(P_{t}, s_{0})\right]}}
                    {v(P_{t}, s_{0})} ,
    \qquad
    \dot{m} = C_d\,\frac{\pi d^{2}}{4}\,\max_{P_{2} \le P_{t} \le P_{1}} G(P_{t}) ,\tag{205}
\]


donde $v$ es el volumen específico de la mezcla (posiblemente bifásica) en la garganta. El flujo por unidad de área aumenta a medida que baja la presión en la garganta, hasta que la mezcla alcanza su propia velocidad del sonido; allí el flujo queda bloqueado y ya no responde a la contrapresión. Para un gas ideal, esto se reduce a la fórmula de tobera de los libros de texto con la relación de presión crítica $(2/(k+1))^{k/(k-1)}$. Para un fluido supercrítico denso o un líquido que se vaporiza súbitamente, el bloqueo se produce muy por encima de la relación del gas ideal, y ese es el caso para el que se tiene que dimensionar una válvula de blowdown o una fuga en una línea de alta presión . La presión en la garganta se busca con un método de sección áurea sobre el logaritmo de la presión, o con un breve ascenso de colina desde la garganta del paso de tiempo anterior, y la válvula la informa. Si no se puede seguir el flash isentrópico, se usan las formas cerradas como alternativa: la tobera de gas ideal para un gas y $C_d A \sqrt{2 \rho \Delta P}$ para un líquido. La apertura de la válvula puede variar linealmente durante un tiempo dado, lo que escala el área abierta.

Si una válvula se define por su coeficiente de flujo, usa en cambio las formas de dimensionamiento ISA/IEC 60534 del bloque Válvula, con bloqueo para el gas y la forma bifásica para una entrada mixta.

##### Pared y transferencia de calor

Con la propiedad **Split Wall (Wetted/Dry)** activada, la pared se compone de dos segmentos metálicos, el mojado por el líquido y el que está en contacto con el vapor, con áreas que siguen el nivel de líquido. Cada segmento es una placa de conducción unidimensional a través del espesor de la pared, discretizada en tres a doce nodos e integrada de forma implícita (Euler hacia atrás con una resolución tridiagonal), de modo que las paredes delgadas no necesitan un paso de tiempo menor que el del propio recipiente. El nodo interior intercambia calor con el fluido a través del coeficiente de película de la fase que toca, y el nodo exterior con el ambiente a través del coeficiente externo, y recibe el flujo solar o de incendio que haya. Las temperaturas de la superficie interior son las que se informan y se siguen como las temperaturas mínimas de la pared mojada y de la pared seca, que es lo que mira un termopar o una verificación de la temperatura mínima de diseño del metal; el nodo más caliente del segmento seco da la temperatura máxima de la pared seca del caso de incendio.

Un recipiente en reposo no tiene convección forzada, por lo que los coeficientes de película son los de la convección natural turbulenta sobre una pared,


<a id="eq:blowdown_natconv"></a>

\[
\mathrm{Nu} = 0.13\,(\mathrm{Gr}\,\mathrm{Pr})^{1/3}
    \quad \Rightarrow \quad
    h = 0.13\,k\left(\frac{g\,\beta\,|T_{w} - T|\,\rho^{2}}{\mu^{2}}\,\mathrm{Pr}\right)^{1/3} ,\tag{206}
\]


en la que la escala de longitud se cancela . Las propiedades son las del líquido para el segmento mojado y las del vapor para el seco, evaluadas a la presión del recipiente, por lo que el coeficiente del lado del gas disminuye con la densidad a medida que el recipiente se vacía. Un mínimo de 50 y 5 W/(m$^2$K) evita que el intercambio se anule. El **Internal Heat Transfer Factor** multiplica ambos coeficientes; es el parámetro que se ajusta en un estudio de sensibilidad, y la validación de más abajo muestra el efecto de un factor de 0.5 a 0.7 en un blowdown frío. Cuando el perfil térmico del recipiente se define con un coeficiente global especificado por el usuario, ese valor se usa en cambio para ambos segmentos.

En el caso de incendio, el calor absorbido por el líquido sigue API 521 ,


<a id="eq:blowdown_fire"></a>

\[
Q_{\text{fire}} = C\,F\,A_{w}^{0.82} ,\tag{207}
\]


con $C = 43\,200$ W/m$^{1.64}$ cuando hay un drenaje adecuado y una lucha contra incendios rápida, y $70\,900$ en caso contrario, $F$ el factor ambiental y $A_{w}$ el área mojada dentro de los 7.6 m sobre el nivel del suelo, contada desde la **Vessel Bottom Elevation**. El metal mojado se mantiene a la temperatura del líquido, como supone API 521 para una pared respaldada por líquido en ebullición. La pared seca recibe en su cara exterior el **Fire Dry Wall Heat Flux** indicado por el usuario y transmite calor al vapor a través de la placa de conducción, por lo que el vapor se sobrecalienta y se sigue la temperatura del metal no mojado.

##### Integración

El recipiente se integra con un paso explícito de primer orden de la longitud elegida; los flashes y la pared se resuelven de forma implícita dentro del paso. Un paso de 0.5 a 1 s es adecuado para un blowdown de gas de varios minutos; un recipiente lleno de líquido, cuya presión cae megapascales por cada kilogramo liberado, necesita 0.1 a 0.2 s hasta que se forma un espacio de gas. La ejecución se detiene al cumplirse la duración indicada o al alcanzar la presión de parada, y se emite una advertencia si la integración se detiene antes de tiempo.

##### Validación

El modelo se verificó frente a una solución en forma cerrada, frente a su propio paquete de propiedades y frente a los casos publicados que se presentan a continuación. Todas las ejecuciones usan el paquete Peng-Robinson. Las pruebas forman parte del conjunto de pruebas del motor (`DepressurizationValidationTests`), por lo que las cifras se reproducen en cada compilación.

###### Blowdown de un gas ideal

El blowdown adiabático de un gas ideal a través de un orificio bloqueado tiene una forma cerrada: con $a = (C_d A/V)\,c_0\,\psi$, $\psi = (2/(k+1))^{(k+1)/(2(k-1))}$ y $c_0 = \sqrt{k R T_0/M}$,


\[
\frac{P}{P_0} = \left[1 + \tfrac{k-1}{2}\,a\,t\right]^{-2k/(k-1)},
    \qquad
    \frac{T}{T_0} = \left[1 + \tfrac{k-1}{2}\,a\,t\right]^{-2} .
\]


El metano a 10 bar y 300 K está a menos del 2 % del comportamiento ideal. Durante un blowdown de 280 s hasta 2 bar, el modelo sigue la curva de presión con un error inferior al 0.8 % y la temperatura con un error inferior a 5 K (la forma cerrada toma un valor constante de $k$; el $c_p$ del paquete varía con la temperatura).

###### Isentrópica de un gas real

Con la pared desactivada, el contenido de un blowdown debe mantenerse sobre la isentrópica del paquete de propiedades. Un blowdown de un gas real de 60 a 5 bar se mantiene a menos de 1.4 K de la temperatura que da un flash presión-entropía a la misma presión, que es la deriva del paso explícito.

###### Blowdown de nitrógeno de Haque et al. {#blowdown-de-nitrógeno-de-haque-et-al.}

Haque, Richardson, Saville, Chamberlain y Shirvill despresurizaron nitrógeno desde 150 bar y unos 20 $^{\circ}$C en un recipiente vertical de 0.273 m DI $\times$ 1.524 m con una pared de acero al carbono de 25 mm a través de un orificio superior de 6.35 mm; el registro se reproduce en la revisión de Shafiq et al. , Fig. 5b, como variaciones respecto de la temperatura inicial. La Tabla [9](#tab:blowdown_haque) compara la ejecución con la figura. La pared se reproduce, la presión se reproduce, y el mínimo del gas resulta entre 15 y 20 K más caliente que el medido con el coeficiente de convección natural estimado; un factor de 0.6 a 0.7 sobre el coeficiente reproduce la curva medida del gas, y por eso el factor está expuesto. El límite adiabático se da como referencia.



<a id="tab:blowdown_haque"></a>



| Magnitud | Medido | Modelo, factor 1.0 | Modelo, factor 0.5 | Adiabático |
|:---|:--:|:--:|:--:|:--:|
| Descenso de la temperatura del gas en su mínimo | 108 K a $\approx$<!-- -->40 s | 90 K a 32 s | 115 K a 42 s | 230 K |
| Descenso de la temperatura del gas a 100 s | 60 K | 43 K | 76 K | 214 K |
| Descenso de la temperatura de la pared interior | 5.5 K | 4 K | 2.6 K | 0 |
| Tiempo hasta la presión atmosférica | $\approx$<!-- -->100 s | 2 bar a 82 s, 1 bar a 100 s | 2 bar a 84 s | 2 bar a 78 s |

Tabla 9: Blowdown de nitrógeno de Haque et al. : 150 bar, orificio de 6.35 mm, 0.0892 m$^3$, pared de 25 mm.



###### Blowdown de CO$_2$ de Fredenhagen y Eggers

Fredenhagen y Eggers despresurizaron CO$_2$ con una impureza de nitrógeno desde un recipiente de 0.05 m$^3$ lleno de líquido y venteado por arriba (0.242 m DI) a 14 MPa y 298 K a través de un orificio de 17 mm$^2$; los transitorios de presión y temperatura se reproducen en , Figs. 10 y 11. La revisión no indica el contenido de nitrógeno, y se dedujo del quiebre del registro de presión a 8 MPa, el final de la etapa en que el recipiente está lleno de líquido: un 6 mol% da una presión de burbuja de 7.3 MPa a 286 K, y la curva de burbuja de Peng-Robinson termina entre el 7 y el 8 % a esa temperatura. El recipiente se simuló con una pared de acero al carbono de 25 mm y $C_d = 0.8$. La Tabla [10](#tab:blowdown_co2) presenta la comparación para CO$_2$ puro y para la mezcla deducida. La etapa bifásica, que es la de interés, se reproduce con un error inferior a 0.5 MPa y 5 K hasta 100 s. La duración de la etapa llena de líquido es correcta para CO$_2$ puro y demasiado corta para la mezcla, cuya fase densa Peng-Robinson hace demasiado compresible cerca del lugar crítico; al final de la ejecución, la mezcla se enfría demasiado rápido a medida que se acerca al punto triple del CO$_2$, que el modelo no representa.



<a id="tab:blowdown_co2"></a>



| Magnitud | Medido | CO$_2$ puro | CO$_2$ + 6 % N$_2$ |
|:---|:--:|:--:|:--:|
| Final de la etapa llena de líquido | $\approx$<!-- -->3 s, a 8 MPa | 3.5 s, a 4.8 MPa | $<$<!-- -->1 s, a 6.7 MPa |
| Presión a 20 / 40 / 80 s, MPa | 5.6 / 3.9 / 2.05 | 4.0 / 3.3 / 2.2 | 4.8 / 3.4 / 1.9 |
| Temperatura a 20 / 40 / 80 s, K | 277 / 270 / 255 | 279 / 271 / 257 | 275 / 266 / 251 |
| Temperatura a 150 s, K | 236 | 241 | 225 |

Tabla 10: Blowdown de CO$_2$ de Fredenhagen y Eggers : 0.05 m$^3$, 14 MPa, 298 K, orificio de 17 mm$^2$, lleno de líquido.



###### Flujos de etileno por orificios de Saville, Richardson y Barker

Saville, Richardson y Barker calcularon con el programa BLOWDOWN el flujo de etileno a 10 $^{\circ}$C desde una tubería a través de orificios de 10 y 50 mm hacia la atmósfera, con el fluido supercrítico (90, 79, 69 y 59.6 bar) o gaseoso (44 y 28 bar), y encontraron que el orificio estaba bloqueado incluso para la fase densa totalmente líquida, a una presión en la garganta de 41 a 45 bar, muy por encima de la relación crítica del gas ideal. Son predicciones de un modelo de equilibrio homogéneo y no mediciones, por lo que la comparación de la Tabla [11](#tab:blowdown_ethylene) es entre dos implementaciones de la misma física. El modelo de orificio de la ecuación ([205](#eq:blowdown_hem)) con $C_d = 1$ reproduce los flujos con un error inferior al 8 % para la fase densa y al 3 % para el gas, y la garganta de la fase densa con un error inferior a 4 bar. El modelo da valores entre un 3 y un 8 % más altos en la fase densa, lo que es coherente con la densidad de Peng-Robinson a 90 bar (367 kg/m$^3$, alrededor de un 6 % por debajo del valor real). En los casos de gas, la curva del flujo por unidad de área es bimodal, con un máximo del lado del gas cerca de 27 bar y uno bifásico cerca de 15 bar de la misma altura; el artículo informa el bifásico.



<a id="tab:blowdown_ethylene"></a>



| $P_0$ (bar) | Orificio (mm) | Estado | $\dot{m}$ BLOWDOWN (kg/s) | $\dot{m}$ DWSIM (kg/s) | Desviación | $P_t$ BLOWDOWN (bar) | $P_t$ DWSIM (bar) |
|:--:|:--:|:--:|:--:|:--:|:--:|:--:|:--:|
| 90 | 10 | denso | 4.40 | 4.75 | +7.9 % | 41.4 | 37.9 |
| 79 | 10 | denso | 3.80 | 4.05 | +6.5 % | 43.1 | 39.4 |
| 69 | 10 | denso | 3.20 | 3.31 | +3.4 % | 45.4 | 41.1 |
| 59.6 | 10 | denso | 2.30 | 2.45 | +6.4 % | n/d | 43.6 |
| 44 | 10 | gas | 0.95 | 0.98 | +2.7 % | 15.5 | 27.3 |
| 28 | 10 | gas | 0.55 | 0.56 | +2.6 % | n/d | 15.7 |
| 90 | 50 | denso | 114 | 118 | +3.6 % | 45.4 | 37.8 |
| 44 | 50 | gas | 24 | 24.4 | +1.7 % | 17.7 | 27.4 |

Tabla 11: Etileno a 283 K a través de un orificio hacia la atmósfera, $C_d = 1$: predicciones de BLOWDOWN frente al modelo de orificio. $\dot{m}$ es el flujo másico y $P_t$ la presión en la garganta.



###### Blowdown de una tubería de GLP de Richardson y Saville

Richardson y Saville compararon BLOWDOWN con los ensayos de Isle of Grain, en los que líneas de 100 m llenas de GLP (95 mol% de propano, 5 % de butano) se despresurizaron a través de orificios en su extremo. El ensayo P47 usó la línea de 154 mm DI (pared de 7.3 mm, 1.86 m$^3$) a 21.3 bar y 14.6 $^{\circ}$C, con 15.4 $^{\circ}$C de temperatura ambiente y un orificio nominal de 50 mm para el que el artículo adopta un diámetro equivalente de 70.4 mm y $C_d = 0.80$. El orificio es pequeño frente al diámetro interior, y el artículo señala que las presiones del extremo abierto y del extremo cerrado casi coinciden en este ensayo, por lo que la línea se puede tratar como un recipiente. BLOWDOWN considera el flujo a lo largo de la línea como bifásico homogéneo, y la Tabla [12](#tab:blowdown_lpg) compara el registro medido (Fig. 4 del artículo, extremo cerrado) con el modelo ejecutado de la misma manera, con la salida tomando la calidad global, y con la ejecución estratificada, en la que el orificio deja pasar la fase que está a su nivel. La ejecución homogénea sigue la medición hasta unos 60 s, con errores inferiores a 0.6 bar, 3 K y 0.07 t; luego vacía la línea, como también hizo la predicción de BLOWDOWN, mientras que el inventario medido conserva un residuo de unas 0.1 t porque el orificio actúa como una presa, y la presión y la temperatura medidas decaen más lentamente. La ejecución estratificada retiene el líquido por debajo del orificio y deja caer la presión demasiado rápido, y por eso existe la opción homogénea.



<a id="tab:blowdown_lpg"></a>



<table>
<caption>Tabla 12: Ensayo P47 de Isle of Grain <span class="citation" data-cites="Richardson1996"></span>: GLP, 21.3 bar, 14.6 <span class="math inline">\(^{\circ}\)</span>C, orificio equivalente de 70.4 mm, <span class="math inline">\(C_d = 0.80\)</span>. Presión y temperatura en el extremo cerrado; inventario en toneladas. La presión medida a 0 s es el valor después de la expansión en menos de un segundo del líquido comprimido.</caption>
<tbody>
<tr>
<td style="text-align: center;">Tiempo (s)</td>
<td colspan="3" style="text-align: center;">Medido</td>
<td colspan="3" style="text-align: center;">Modelo, salida homogénea</td>
</tr>
<tr>
<td style="text-align: center;"></td>
<td style="text-align: center;"><span class="math inline">\(P\)</span> (bar)</td>
<td style="text-align: center;"><span class="math inline">\(T\)</span> (<span class="math inline">\(^{\circ}\)</span>C)</td>
<td style="text-align: center;">Inventario (t)</td>
<td style="text-align: center;"><span class="math inline">\(P\)</span> (bar)</td>
<td style="text-align: center;"><span class="math inline">\(T\)</span> (<span class="math inline">\(^{\circ}\)</span>C)</td>
<td style="text-align: center;">Inventario (t)</td>
</tr>
<tr>
<td style="text-align: center;">0</td>
<td style="text-align: center;">7.4</td>
<td style="text-align: center;">14.6</td>
<td style="text-align: center;">0.95</td>
<td style="text-align: center;">21.3</td>
<td style="text-align: center;">14.6</td>
<td style="text-align: center;">0.97</td>
</tr>
<tr>
<td style="text-align: center;">20</td>
<td style="text-align: center;">7.0</td>
<td style="text-align: center;">11</td>
<td style="text-align: center;">0.60</td>
<td style="text-align: center;">6.4</td>
<td style="text-align: center;">11.7</td>
<td style="text-align: center;">0.64</td>
</tr>
<tr>
<td style="text-align: center;">40</td>
<td style="text-align: center;">6.3</td>
<td style="text-align: center;">5</td>
<td style="text-align: center;">0.37</td>
<td style="text-align: center;">5.8</td>
<td style="text-align: center;">8.1</td>
<td style="text-align: center;">0.36</td>
</tr>
<tr>
<td style="text-align: center;">60</td>
<td style="text-align: center;">5.0</td>
<td style="text-align: center;">–3</td>
<td style="text-align: center;">0.22</td>
<td style="text-align: center;">4.5</td>
<td style="text-align: center;">–0.5</td>
<td style="text-align: center;">0.15</td>
</tr>
<tr>
<td style="text-align: center;">80</td>
<td style="text-align: center;">3.3</td>
<td style="text-align: center;">–13</td>
<td style="text-align: center;">0.15</td>
<td style="text-align: center;">2.1</td>
<td style="text-align: center;">–23</td>
<td style="text-align: center;">0.03</td>
</tr>
<tr>
<td style="text-align: center;">100</td>
<td style="text-align: center;">2.0</td>
<td style="text-align: center;">–24</td>
<td style="text-align: center;">0.11</td>
<td style="text-align: center;">1.0</td>
<td style="text-align: center;">–40</td>
<td style="text-align: center;">0.01</td>
</tr>
<tr>
<td style="text-align: center;">Mínimo</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">–33</td>
<td style="text-align: center;"></td>
<td style="text-align: center;"></td>
<td style="text-align: center;">–40</td>
<td style="text-align: center;"></td>
</tr>
<tr>
<td colspan="7" style="text-align: center;">Salida estratificada, para comparación: 4.3 bar, –1.4 <span class="math inline">\(^{\circ}\)</span>C y 0.50 t a 40 s; 1.8 bar, –26 <span class="math inline">\(^{\circ}\)</span>C y 0.37 t a 80 s.</td>
</tr>
</tbody>
</table>



##### Limitaciones

El contenido es una zona de gas perfectamente mezclada y una zona de líquido perfectamente mezclada a una temperatura común; el modelo no tiene estratificación térmica del gas, ni vaporización súbita fuera del equilibrio (metaestable) en el orificio, ni formación de sólidos (hielo seco, hidratos), ni zona de agua libre, ni caída de presión a lo largo de una tubería. Una tubería se representa como un recipiente solo cuando el orificio es pequeño frente al diámetro interior. La pared es una placa: los cabezales toman el espesor de la envolvente, y el modelo no incluye conducción axial. La correlación de convección natural da valores calientes para el mínimo del gas de un blowdown frío, como se mostró arriba; se obtiene una temperatura mínima del fluido conservadora con el factor de transferencia de calor en 0.5.

#### Internos de la columna (platos y rellenos) {#sec:column_internals}

##### Descripción general {#descripción-general-11}

La herramienta **Internos de la columna** (*Column Internals*) (menú Utilidades (*Utilities*), tanto en la interfaz clásica como en la multiplataforma) evalúa los internos de una columna rigurosa etapa por etapa después de que la columna se ha resuelto. Para una sección de platos, informa la fracción de inundación, la caída de presión, el margen de lloriqueo, el arrastre fraccional, el retroceso en el bajante y el tiempo de residencia en el bajante de cada plato, además del estado de las válvulas de un plato de válvulas y la apertura de las ranuras de un plato de campanas; para una sección de relleno, informa la fracción de inundación, la caída de presión por metro, la retención de líquido, la relación de mojado, la HETP y la altura de lecho que necesitan las etapas de la sección. Si el diámetro de una sección se deja en cero, la sección se dimensiona para que su peor etapa quede en una fracción de inundación objetivo; si una sección tiene un diámetro, se evalúa tal como está.

La herramienta también existe como una utilidad asociada a una columna (Agregar utilidad (*Add Utility*) en la interfaz clásica, la pestaña Utilidades del editor de la columna en la multiplataforma). La utilidad asociada guarda el caso en el archivo de simulación, publica la mayor fracción de inundación, la caída de presión de la columna, el diámetro requerido y la altura de los internos entre las propiedades de la columna, y vuelve a evaluar la columna cada vez que se resuelve el diagrama de flujo con la opción de actualización activada.

La herramienta lee todo lo que necesita de la última solución de la columna: el vapor que sube a cada etapa, el líquido que sale de ella, y las densidades, viscosidades y tensión superficial de ambas fases a la temperatura, presión y composiciones de la etapa, calculadas con el paquete de propiedades de la columna. La columna se divide en **secciones**, rangos de etapas que llevan un tipo de interno (plato perforado, de válvulas o de campanas, relleno aleatorio o estructurado) con una geometría. La etapa 1 es la etapa superior; en una columna de destilación, el condensador y el rehervidor son las etapas 1 y $N$ y normalmente se dejan fuera de las secciones.

Los datos de entrada son los objetivos de diseño (fracción de inundación para dimensionar platos y rellenos, tiempo de residencia mínimo en el bajante, relación de reducción de carga verificada para el lloriqueo), los ajustes de la iteración con el solver y, por sección, la geometría: para todos los platos, el espaciado entre platos, la fracción de área del bajante, la altura del vertedero, la holgura del bajante, el espesor de la placa, la correlación de inundación y un factor de sistema (de espumación); para los platos perforados, el diámetro de los orificios y la fracción de área de orificios; para los platos de válvulas, las válvulas por unidad de área activa, el diámetro de los orificios del piso, el espesor de la válvula, la densidad del material, las patas y la forma del orificio; para los platos de campanas, los diámetros de la campana y de la chimenea, el paso, las ranuras (número, ancho, altura), el sello estático, la holgura de la falda y, opcionalmente, el gradiente de líquido; para los rellenos, el relleno del catálogo incorporado o uno definido por el usuario, la altura del lecho, el modelo de capacidad y de caída de presión, el modelo de HETP y las difusividades del componente que se transfiere. Los casos se guardan en archivos `.dwint`, y cuando se abre la herramienta se carga un archivo de caso que lleva el nombre del propio diagrama de flujo y está junto a él.

##### Platos perforados

La evaluación de los platos sigue el procedimiento de diseño de Towler y Sinnott (también Coulson y Richardson, volumen 6), con las alternativas que recomienda Kister . Todas las alturas están en milímetros de líquido claro, como las tabulan los libros.

###### Áreas

Con el diámetro de la columna $D_c$, el área total $A_c$, el área del bajante $A_d = f_d A_c$ (un segmento del círculo; la longitud del vertedero $l_w$ se obtiene de la geometría de la cuerda, $A_d/A_c = (\theta - \sin\theta)/2\pi$ con $l_w/D_c = \sin(\theta/2)$), el área neta $A_n = A_c - A_d$ disponible para el vapor por encima del plato, el área activa $A_a = A_c - 2A_d$ y el área de orificios $A_h = f_h A_a$.

###### Inundación por arrastre

El parámetro de flujo es $F_{LV} = (L_w/V_w)\sqrt{\rho_V/\rho_L}$ sobre los flujos másicos. Con la correlación predeterminada de Fair (1961), la velocidad de inundación sobre el área neta es


\[
u_f = K_1 \left(\frac{\sigma}{0.02}\right)^{0.2}
          \sqrt{\frac{\rho_L - \rho_V}{\rho_V}} ,
\]


donde $K_1(F_{LV}, l_t)$ es el gráfico de Fair (Towler, Figura 11.29) en la forma analítica de Lygeros y Magoulas ,


\[
K_1 = 0.0105 + 8.127\times10^{-4}\, l_t^{\,0.755}
          \exp\left(-1.463\,F_{LV}^{\,0.842}\right) ,
\]


con $l_t$ el espaciado entre platos en milímetros y $K_1$ en m/s. El ajuste reproduce el gráfico con un error inferior al 3 % en $0.01 \le F_{LV} \le 1$. La alternativa es la correlación de Kister y Haas , que Kister recomienda para platos perforados y de válvulas,


\[
C_{SB} = 0.144 \left(\frac{d_h^2 \sigma}{\rho_L}\right)^{0.125}
             \left(\frac{\rho_V}{\rho_L}\right)^{0.1}
             \left(\frac{S}{h_{ct}}\right)^{0.5} ,
\]


en ft/s, con $d_h$, $S$ y $h_{ct}$ en pulgadas, $\sigma$ en dyn/cm (limitada a 25) y las densidades en lb/ft$^3$; $h_{ct}$ es la altura de líquido claro en la transición de espuma a rocío según la correlación de Jeronimo y Sawistowski con la corrección de propiedades de Kister y Haas (ecuaciones de Kister 6.68 a 6.70). Para los platos de válvulas, el área de válvulas abiertas reemplaza al área de orificios. La fracción de inundación es $u_n/u_f$, con $u_n$ la velocidad del vapor sobre el área neta, después del factor de sistema.

###### Arrastre

El arrastre fraccional $\psi$ (kg arrastrados por kg de flujo de líquido bruto) se lee del gráfico de Fair (Towler, Figura 11.31), digitalizado como una tabla en $F_{LV}$ y porcentaje de inundación. Su efecto sobre la eficiencia del plato es el de Colburn, $E_a = E_{mv}/[1 + E_{mv}\psi/(1-\psi)]$.

###### Lloriqueo

La cresta sobre el vertedero se calcula con la fórmula de Francis para un vertedero segmentado, $h_{ow} = 750\,[L_w/(\rho_L l_w)]^{2/3}$, y la velocidad en los orificios en el punto de lloriqueo es


\[
u_{h,\min} = \frac{K_2 - 0.90\,(25.4 - d_h)}{\sqrt{\rho_V}} ,
\]


con $d_h$ en mm y $K_2$ la constante de Eduljee leída de la Figura 11.32 de Towler a la profundidad de líquido claro $h_w + h_{ow}$ del caudal de reducción de carga. La herramienta informa la relación entre la velocidad real en los orificios y el punto de lloriqueo en el caudal de diseño y en la reducción de carga.

###### Caída de presión {#caída-de-presión}

La caída en el plato seco es la forma de orificio $h_d = 51\,(u_h/C_0)^2\,\rho_V/\rho_L$ con el coeficiente de Liebson $C_0$ (Towler, Figura 11.36) en función de la relación entre el espesor de la placa y el diámetro de los orificios y de la fracción de área de orificios; la altura residual es $h_r = 12500/\rho_L$; la altura total es $h_t = h_d + h_w + h_{ow} + h_r$ y la caída de presión es $9.81\times10^{-3}\,h_t\rho_L$ Pa.

###### Bajante

La pérdida de carga bajo el faldón es $h_{dc} = 166\,[L_w/(\rho_L A_m)]^2$, con $A_m$ el menor entre el área del bajante y el área bajo el faldón; el retroceso es $h_b = h_w + h_{ow} + h_t + h_{dc}$ y debe mantenerse por debajo de la mitad del espaciado entre platos más la altura del vertedero; el tiempo de residencia es $A_d h_b \rho_L/L_w$ y debe superar 3 s.

###### Eficiencia

Cada plato también informa la eficiencia global de O’Connell en la forma de Eduljee que usan Towler y Sinnott (ecuación 11.67), $E_o = 0.51 - 0.325\log_{10}(\mu_L \alpha)$, con $\mu_L$ la viscosidad del líquido en mPa$\cdot$s y $\alpha$ la volatilidad relativa de los dos componentes clave de la etapa (el componente que más se transfiere al vapor frente al que más se transfiere al líquido).

###### Escritura de la evaluación en la columna

Dos botones envían la evaluación a la columna. **Presiones a la columna** (*Pressures to column*) mantiene la presión de la etapa superior y suma la caída de presión evaluada de cada plato (o de la parte del lecho que corresponde a cada etapa de relleno) a la etapa inferior, y desactiva la caída de presión lineal de la columna para que el solver use las presiones de las etapas. **Eficiencias a la columna** (*Efficiencies to column*) escribe el valor de O’Connell de cada plato evaluado en la eficiencia de la etapa. La columna queda pendiente de resolverse de nuevo; si se evalúa una vez más, se cierra el lazo, y una segunda pasada normalmente cambia la caída de presión solo en unos pocos puntos porcentuales.

###### Lechos de relleno y número de etapas

Si se indica la altura del lecho de una sección de relleno, la sección tiene su propio número de etapas teóricas: la altura del lecho dividida por la HETP promedio de la sección. **Etapas a la columna** (*Stages to column*) lo fija en la columna: inserta etapas teóricas de forma uniforme en la sección o elimina etapas que no tienen alimentación, extracción ni carga térmica, de modo que cada corriente mantiene la etapa a la que está conectada; los rangos de etapas de las demás secciones se desplazan en consecuencia. La evaluación también escribe en la columna el diámetro dimensionado, la altura de los internos y la altura de cada etapa evaluada (el espaciado entre platos, o la HETP de una etapa de relleno), donde los leen el cálculo de costos y las retenciones dinámicas, y fija en 1 la eficiencia de una etapa de relleno, porque la HETP ya incluye la eficiencia del lecho. El caso en sí (secciones, geometría, modelos) se guarda en la columna y con la simulación; la herramienta lo vuelve a cargar cuando se elige la columna, antes de buscar un archivo de caso junto al diagrama de flujo.

###### Etapas de relleno en la columna dinámica

La evaluación también marca cada etapa de una sección de relleno como de relleno y registra en la etapa su relleno (el nombre del catálogo, o las constantes de un relleno definido por el usuario) y su modelo de capacidad, y estos datos se guardan con la columna. En modo dinámico, una etapa de ese tipo es una porción de lecho de altura igual a su HETP: el vapor que sube a través de ella se obtiene de la correlación de caída de presión del lecho de la sección (Robbins, Billet y Schultes o Rocha, Bravo y Fair, al caudal de líquido del momento) invertida para la diferencia de presión entre la etapa inferior y la etapa, y el líquido que drena de ella se obtiene de la correlación de retención del lecho (Rocha, Bravo y Fair para un relleno estructurado con su lado de corrugación, Billet y Schultes en los demás casos) invertida para el líquido que retiene la porción, en lugar de las ecuaciones de orificio y de vertedero de un plato. Cuando se inicia la dinámica, el contenido de una etapa de relleno se escala para que su volumen de líquido sea igual a la retención del lecho al caudal de líquido de estado estacionario. La alarma Flooding de la columna se activa cuando una etapa de relleno supera el punto de inundación de la correlación de su relleno, y la alarma Weeping, cuando queda por debajo del caudal mínimo de mojado del relleno; las etapas de platos mantienen la verificación de Souders-Brown.

###### Iteración con el solver

**Evaluar e iterar con el solver** (*Rate and iterate with the solver*) cierra ese lazo por sí mismo: evalúa la columna, redefine las etapas de los lechos de relleno que tienen altura de lecho (esto se puede desactivar), escribe las presiones y las eficiencias (cada una se puede desactivar), resuelve el diagrama de flujo, evalúa de nuevo y repite hasta que la caída de presión de la columna cambia menos que la tolerancia (2 % por defecto), ninguna eficiencia de etapa varía más de 0.01 y el número de etapas deja de cambiar, o hasta que se agotan las pasadas (seis por defecto). El resumen enumera cada pasada. En el ejemplo de destilación extractiva, el perfil se estabiliza después de una sola pasada.

##### Platos de válvulas

Los platos de válvulas comparten las áreas, la cresta sobre el vertedero, el bajante y el arrastre del procedimiento de los platos perforados, y cualquiera de las dos correlaciones de inundación: Fair, o Kister y Haas sobre el área de válvulas abiertas. La caída de presión en seco sigue a Klein , el procedimiento que recomienda Kister (sección 6.3.2 y Tabla 6.9 de ), que afina el modelo de Bolles (1976). La velocidad en los orificios $u_h$ se toma sobre los orificios del piso, $A_h = n_v\,\pi d_v^2/4$, con $n_v$ el número de válvulas y $d_v$ el diámetro de los orificios del piso (estandarizado en 1.5 in). Dos puntos de equilibrio provienen del peso de la válvula: en el punto de equilibrio cerrado, el vapor empieza a levantar las válvulas,


\[
u_{h,CBP} = \sqrt{t_v R_{vw}\,\frac{C_{vw}}{K_c}\,\frac{\rho_{vm}}{\rho_V}}
    \quad\text{(ft/s, $t_v$ in inches)},
\]


con $t_v$ el espesor de la válvula, $R_{vw}$ la relación entre el peso con patas y el peso sin ellas (1.23, 1.34 y 1.00 para válvulas planas con tres patas, cuatro patas y enjauladas; 1.29, 1.45 y 1.00 para válvulas venturi), $C_{vw} = 1.3$ el coeficiente de pérdida por remolinos, $K_c$ el coeficiente de pérdida cerrado (6.154 planas, 3.077 venturi) y $\rho_{vm}$ la densidad del metal de la válvula; en el punto de equilibrio abierto, todas las válvulas están abiertas, $u_{h,OBP} = u_{h,CBP}\sqrt{K_c/K_o}$ con el coeficiente de pérdida abierto $K_o$ (0.448 para válvulas venturi; 0.821, 0.931 y 1.104 para válvulas planas en pisos de 0.134, 0.104 y 0.074 in, escalado con $1/\sqrt{t}$ para otros espesores de piso). La caída en seco es entonces $h_d = K\,(\rho_V/\rho_L)\,u_h^2$ en pulgadas, con $K = K_c$ por debajo del punto de equilibrio cerrado, $K = K_o$ por encima del punto de equilibrio abierto y, entre ambos, el valor constante del punto de equilibrio cerrado. El líquido aireado es $h_L = \beta\,(h_w + h_{ow})$, con el factor de aireación $\beta = 0.5 + 0.48\exp(-1.4 F_{va})$, un ajuste de la curva de Fair y Bolles (Kister, Figura 6.22) que pasa por el punto de plato de válvulas del ejemplo de Klein, $F_{va} = u_a\sqrt{\rho_V}$ en ft/s(lb/ft$^3$)$^{0.5}$ sobre el área activa. El lloriqueo se evalúa frente al punto de equilibrio cerrado: por debajo de él, las válvulas se apoyan en el piso y el líquido encuentra las rendijas, por lo que el plato advierte cuando $u_h$ en la reducción de carga cae por debajo de $u_{h,CBP}$, y cuando la referencia unitaria $u_h/u_{h,OBP}$ en la reducción de carga cae por debajo del 40 % (Kister pide 40, 60 y 80 % para platos de uno, dos y cuatro pasos para evitar la canalización del vapor). La tabla informa el estado de las válvulas y la referencia unitaria de cada plato.

###### Procedimiento de Glitsch

La alternativa para los platos de válvulas es el procedimiento del Glitsch Ballast Tray Design Manual , en las unidades del manual (carga de vapor $V_{load} = CFS\sqrt{D_V/(D_L - D_V)}$ en ft$^3$/s, líquido en gpm, áreas en ft$^2$, longitudes en pulgadas, alturas en pulgadas de líquido). El factor de capacidad del vapor con carga de líquido nula, $CAF_0$, se lee de la Figura 5 del manual para el espaciado entre platos y la densidad del vapor (las curvas del gráfico para 12 a 48 in, tabuladas e interpoladas; la ecuación de baja densidad $CAF_0 = TS^{0.63} D_V^{1/6}/12$ por debajo de 0.17 lb/ft$^3$; la línea límite por encima de 4 lb/ft$^3$; el menor de los tres), $CAF = CAF_0$ por el factor de sistema, y el porcentaje de inundación a V/L constante es


\[
\frac{\%\,\text{flood}}{100} = \frac{V_{load} + GPM\,FPL/13000}{AA\,CAF} ,
\]


con $AA$ el área activa y $FPL$ la longitud de la trayectoria de flujo de un plato de un solo paso, $12 D_T$ menos dos veces el ancho del bajante. Si el vertedero es más alto que el 15 % del espaciado, el espaciado que se usa para $CAF_0$ se acorta en el exceso. El bajante se verifica frente a su velocidad de diseño, la menor entre 250, $41\sqrt{D_L - D_V}$ y $7.5\sqrt{TS}\sqrt{D_L - D_V}$ gpm/ft$^2$ por el factor de sistema. La caída de presión en seco es la mayor entre $1.35\,t_m D_m/D_L + K_1 V_H^2 D_V/D_L$ (unidades parcialmente abiertas) y $K_2 V_H^2 D_V/D_L$ (unidades totalmente abiertas), con la velocidad en los orificios $V_H$ sobre $NU/78.5$ ft$^2$ de orificios para $NU$ unidades Ballast, $K_1 = 0.20$ y $K_2 = 1.18$, 0.95, 0.86, 0.67 y 0.61 en pisos de 0.074 a 0.250 in para unidades V-1 (orificio plano), $K_1 = 0.10$ y $K_2 = 0.68$ para unidades V-4 (venturi); el total es $\Delta P = \Delta P_{dry} + 0.4\,(GPM/L_{wi})^{2/3}
+ 0.4 H_w$ y el retroceso es $H_{dc} = H_w + 0.4\,(GPM/L_{wi})^{2/3} + (\Delta P + H_{ud})\,D_L/(D_L - D_V)$ con $H_{ud} = 0.65 V_{ud}^2$ bajo el bajante, limitado al 40, 50 o 60 % del espaciado según que la densidad del vapor sea mayor que 3, esté entre 1 y 3 o sea menor que 1 lb/ft$^3$. El punto de fuga es la tabla del manual de $V_H\sqrt{D_V/D_L}$ frente al nivel de líquido para las unidades V-1 y V-4, y una caída en seco superior a 0.2 veces el espaciado es el límite de capacidad del manual por caída de presión.

##### Platos de campanas

Los platos de campanas siguen el método de Bolles (1956) tal como lo presenta Ludwig (capítulo 8, ecuaciones 8-225 a 8-245, Figuras 8-108, 8-113 y 8-114), en las unidades estadounidenses del original: alturas en pulgadas de líquido, $V$ la carga de vapor en ft$^3$/s, áreas en ft$^2$. Las campanas se disponen en un paso triangular sobre el área activa, $N_c$ campanas de diámetro interior $d_c$ con chimeneas de diámetro interior $d_r$ (paredes de la campana de 2 mm, paredes de la chimenea de 1 mm). La caída en la chimenea, en la inversión y en el anillo es


\[
h_{pc} = K_c\,\frac{\rho_V}{\rho_L - \rho_V}\left(\frac{V}{A_r}\right)^2 ,
\]


con $A_r$ el área total de las chimeneas y $K_c$ leído del gráfico de Bolles en función de la relación entre el área anular y el área de la chimenea (0.65 a 1.0, 0.515 a 1.2, 0.42 a 1.5); la apertura de las ranuras rectangulares, $N_s$ por campana, de ancho $w_s$ (en pulgadas) y altura $H_s$,


\[
h_s = 32\left(\frac{\rho_V}{\rho_L - \rho_V}\right)^{1/3}
          \left(\frac{V}{N_c N_s w_s}\right)^{2/3} ,
\]


se compara con la altura de la ranura (Bolles diseña las ranuras abiertas entre un 50 y un 60 %; una ranura totalmente abierta deja escapar vapor por debajo de la falda de la campana, y una apertura menor de 0.5 in en la reducción de carga hace que el plato pulse) y la carga de vapor con la capacidad máxima de las ranuras $V_m = 0.79 A_s [H_s(\rho_L - \rho_V)/\rho_V]^{1/2}$. Las ranuras trapezoidales, con el ancho superior igual a $R_s$ veces el ancho de la base, toman la ecuación 8-227 de Bolles para la capacidad, $V_m = 2.36 A_s\,[\tfrac{2}{3}R_s/(1+R_s) + \tfrac{4}{15}(1-R_s)/(1+R_s)]
[H_s(\rho_L - \rho_V)/\rho_V]^{1/2}$ (0.63, 0.74 y 0.79 veces $A_s[\ldots]^{1/2}$ para $R_s$ = 0, 0.5 y 1), y la apertura de la correlación generalizada de su Figura 8-107, que se obtiene al integrar el flujo por orificio sobre la franja abierta de la ranura con la profundidad de líquido por debajo de la parte superior de la ranura como altura,


\[
\frac{V}{V_m} = \frac{\tfrac{2}{3}R_s\,x^{3/2} + \tfrac{4}{15}(1-R_s)\,x^{5/2}}
                        {\tfrac{2}{3}R_s + \tfrac{4}{15}(1-R_s)} , \qquad x = \frac{h_s}{H_s} ;
\]


para $R_s = 1$ esto es $x = (V/V_m)^{2/3}$, la ecuación de la ranura rectangular anterior, y para una ranura triangular, $x = (V/V_m)^{0.4}$. La caída total del plato es la ecuación 8-239 de Bolles, $h_t = h_{pc} + h_s + h_{ss} + h_{ow} + \Delta/2$, con $h_{ss}$ el sello estático (la parte superior del vertedero por encima de la parte superior de las ranuras) y $\Delta$ el gradiente de líquido a través del plato; $h_{ss} + h_{ow} + \Delta/2$ es el sello dinámico que Bolles tabula según la presión de operación.

Las relaciones de **Dauphine modificadas** (Bolles a partir de Dauphine, ecuaciones 8-232 a 8-237 de Ludwig) son la alternativa para la caída de presión del capuchón: la caída en la chimenea $h_r = 0.111\,(d_r/\rho_L)\,[\rho_V^{1/2} V/A_r]^{2.09}$ cuando el área de inversión supera el área de la chimenea (con $(a_r/a_x)^{1/2}$ y el exponente 2.1 en caso contrario), la caída en la inversión y en el anillo $h_{ra} = 0.68/\rho_L\,[(2a_r^2/a_x a_c)\,\rho_V^{1/2} V/A_r]^{1.71}$ para chimeneas de más de 2.5 in de altura, y la caída en las ranuras secas $h'_s = 0.163/\rho_L\,[(d_c\rho_V)^{1/2} V/A_s]^{1.73}$, donde $d_r$ y $d_c$ son los diámetros interiores de la chimenea y del capuchón en pulgadas y $a_r$, $a_x$ y $a_c$ son las áreas por capuchón de la chimenea, de la inversión (el cilindro entre la parte superior de la chimenea y el techo del capuchón, que requiere la altura de la chimenea y la altura interior del capuchón) y del interior del capuchón. La caída en el capuchón seco $h'_c = h_r + h_{ra} + h'_s$ dividida por la corrección de capuchón húmedo $C_w$ del gráfico de Dauphine (Figura 8-115 de Ludwig, en función de $(V/A_s)\,[(\rho_V/\rho_L)(a_s/a_{an})]^{1/2}$) es la caída en el capuchón húmedo $h_c$, y la caída del plato es $h_c + h_{ss} + h_{ow} + \Delta/2$. La caída en el capuchón no debe superar $h_r + h_{ra}$ más la altura de las ranuras (y del anillo de protección), porque de lo contrario el vapor pasa por debajo del anillo de protección; la herramienta emite una advertencia. El gradiente lo introduce el usuario o se estima con la ecuación de Davies tal como la grafica Bolles: el gradiente por fila de capuchones $\Delta'_r$ resuelve


\[
\frac{Q/L_w}{C_d} = 25.8\,\frac{\gamma}{1+\gamma}\,\Delta_r'^{\,1/2}
    \left[1.6\Delta'_r + 3\left(h_l + \frac{0.3 s}{\gamma}\right)\right] ,
\]


donde el lado izquierdo se lee en la Figura 8-108 de Bolles en función de la carga de líquido por pie de ancho medio del plato, $\gamma$ es la separación entre capuchones dividida por el diámetro del capuchón, $h_l$ es la altura de líquido claro y $s$ es la holgura del faldón en pulgadas; el gradiente es el valor por fila multiplicado por las filas de capuchones a lo largo de la trayectoria del flujo y por la corrección de carga de vapor de Davies (Figura 8-113). Bolles mantiene la relación de distribución de vapor $\Delta/h_c$, donde $h_c = h_{pc} + h_s$ es la caída en el capuchón, por debajo de 0.5; por encima de ese valor los capuchones de la entrada dejan de burbujear, y la herramienta emite una advertencia. La altura de líquido en el bajante es la ecuación 8-245 de Ludwig, $H_d = h_w + h_{ow} + \Delta + h_{dc} + h_t$. La inundación se calcula con el gráfico de Fair, que se trazó para platos de capuchones y platos perforados; como las ranuras tienen un sello positivo, no se verifica el goteo.

##### Empaques

###### Robbins y Kister-Gill

La ruta de capacidad predeterminada solo necesita el factor de empaque. La caída de presión es la correlación de Robbins en las formas generales del Perry’s Handbook :


\[
\begin{align}
    \Delta P &= C_3 G_f^2 10^{C_4 L_f}
              + 0.4 \left(\frac{L_f}{20000}\right)^{0.1}
                \left[C_3 G_f^2 10^{C_4 L_f}\right]^4 , \\
    G_f &= 986\,F_s \left(\frac{F_{pd}}{20}\right)^{0.5} 10^{0.3\rho_G} ,
\end{align}
\]


con $C_3 = 7.4\times10^{-8}$, $C_4 = 2.7\times10^{-5}$, el factor de carga de líquido $L_f = L\,(62.4/\rho_L)(F_{pd}/20)^{0.5}\mu_L^{0.2}$ para $F_{pd} > 200$ o $L\,(62.4/\rho_L)(20/F_{pd})^{0.5}\mu_L^{0.1}$ por debajo de ese valor, y las unidades estadounidenses del original ($\Delta P$ en pulgadas de agua por pie, $F_s$ en ft/s(lb/ft$^3$)$^{0.5}$, $L$ en lb/h ft$^2$, $\mu_L$ en cP, $F_{pd}$ en 1/ft). El punto de inundación es la velocidad del vapor a la que esta caída de presión alcanza el valor de Kister y Gill , $\Delta P_{flood} = 0.115\,F_p^{0.7}$ pulgadas de agua por pie, con $F_p$ en 1/ft.

###### Billet y Schultes

Cuando el empaque tiene las constantes de Billet y Schultes , su modelo da la retención por debajo del punto de carga,


\[
h_L = \left(12\,\frac{Fr_L}{Re_L}\right)^{1/3}
          \left(\frac{a_h}{a}\right)^{2/3} , \qquad
    \frac{a_h}{a} = C_h Re_L^{0.15} Fr_L^{0.1}\ (Re_L < 5),\quad
    0.85\,C_h Re_L^{0.25} Fr_L^{0.1}\ (Re_L \ge 5),
\]


la velocidad de carga (Seader y Henley , ecuaciones 6-105 a 6-108), la velocidad de inundación $u_{V,f} = u_{V,l}/0.7$, la caída de presión del lecho seco $\Delta P_0/l = \Psi_0\,(a/\varepsilon^3)(u_V^2\rho_V/2)/K_W$ con $\Psi_0 = C_p\,(64/Re_V + 1.8/Re_V^{0.08})$ y el factor de pared $K_W$, y la caída de presión del lecho irrigado $\Delta P/\Delta P_0 = [\varepsilon/(\varepsilon - h_L)]^{1.5}
\exp(13300\,Fr_L^{0.5}/a^{1.5})$. Las alturas de una unidad de transferencia son sus ecuaciones 6-132 y 6-133 con las constantes $C_L$ y $C_V$ y la relación de área interfacial de las ecuaciones 6-136 a 6-140.

###### Rocha, Bravo y Fair

Los empaques estructurados (de chapa corrugada) se evalúan con el modelo de Rocha, Bravo y Fair , en la forma en que lo presentan Kooijman y Taylor . La geometría es el lado de la corrugación $S$ (valores de catálogo de Fair y Bravo para Flexipac 2, Gempak 2A, Intalox 2T, Montz B1-200, Mellapak 250Y y Sulzer BX; $4.5\varepsilon/a$ para los demás, que reproduce esos valores con un margen de aproximadamente 15 %), el ángulo de corrugación $\theta$ (45$^\circ$, 60$^\circ$ para los tipos X), la fracción de vacío y el área específica. El factor de corrección de la retención


\[
F_t = \frac{29.12\,(We_L Fr_L)^{0.15} S^{0.359}}
               {Re_L^{0.2}\,\varepsilon^{0.6}\,(\sin\theta)^{0.3}\,(1 - 0.93\cos\gamma)} ,
\]


con $\cos\gamma = 0.9$ por debajo de 0.0453 N/m y $5.211\times10^{-16.835\sigma}$ por encima de ese valor, da la retención $h_t = (4F_t/S)^{2/3}[3\mu_L u_L/(\rho_L\sin\theta\,\varepsilon\,g_{eff})]^{1/3}$ a la gravedad efectiva $g_{eff} = g\,[(\rho_L - \rho_V)/\rho_L]\,[1 - (\Delta P/\Delta z)/(\Delta P/\Delta z)_{flood}]$, y la caída de presión


\[
\frac{\Delta P}{\Delta z} = \left[\frac{0.177\rho_V}{S\varepsilon^2\sin^2\theta}\,u_V^2
        + \frac{88.774\mu_V}{S^2\varepsilon\sin\theta}\,u_V\right]
        \left(\frac{1}{1 - K_2 h_t}\right)^5 , \qquad K_2 = 0.614 + 71.35 S .
\]


La retención y la caída de presión se resuelven juntas; la caída de presión de inundación es el valor de Kister y Gill del factor de empaque (1025 Pa/m, el valor de los autores, cuando el empaque no tiene factor), y la velocidad de inundación es la velocidad del vapor por encima de la cual el par no tiene solución por debajo de ese valor. Para el HETP, las velocidades efectivas $u_{Le} = u_L/(\varepsilon h_t\sin\theta)$ y $u_{Ge} = u_V/[\varepsilon(1 - h_t)\sin\theta]$ dan $k_G = 0.054\,(D_G/S)\,Re_G^{0.8}Sc_G^{0.33}$ con $Re_G$ basado en $u_{Ge} + u_{Le}$, $k_L = 2\sqrt{D_L C_E u_{Le}/(\pi S)}$ con $C_E = 0.9$, y el área efectiva $a_e = F_{SE}F_t a_p$ con el factor de aumento de superficie $F_{SE} = 0.35$ de la chapa metálica gofrada. Una sección estructurada usa este modelo de forma predeterminada; si se pide para un empaque aleatorio, se recurre a Robbins y Onda con una nota.

###### Onda

Para empaques aleatorios sin constantes de transferencia de masa, el HETP se obtiene de las correlaciones de Onda, Takeuchi y Okumoto para el área mojada, $k_L$ y $k_G$, con $H_L = u_L/(k_L a_w)$, $H_G = u_V/(k_G a_w)$, $H_{OG} = H_G + \lambda H_L$ y $\text{HETP} = H_{OG}\ln\lambda/(\lambda - 1)$, donde $\lambda = K V/L$ es el factor de agotamiento del componente que se transfiere al vapor en la etapa.

###### Reglas prácticas y mojado

El HETP de la regla práctica se informa siempre junto al valor del modelo, como recomienda Kister : $1.5\,d_p$ para anillos Pall y empaques aleatorios similares, $100/a + 4/12$ ft (con $a$ en ft$^2$/ft$^3$) para empaques estructurados, y como mínimo el diámetro de la columna por debajo de 2 ft (ecuaciones de Seader 6-116 a 6-118). La velocidad del líquido se compara con las velocidades mínimas de mojado del material del empaque (cerámica 0.15, metal oxidado 0.3, metal brillante 0.9, plástico 1.2 mm/s). La altura del lecho de una sección es la suma de los HETP de sus etapas, o la altura que indica el usuario.

###### Catálogo

El catálogo de empaques contiene los empaques aleatorios y estructurados de la Tabla 6.8 de Seader y Henley (área específica, fracción de vacío, $F_p$ y las constantes de Billet y Schultes) y de las Tablas 14-7a y 14-7b del Perry’s Handbook ($F_p$ de Kister y Gill y $F_{pd}$ de Robbins), cada fila con su fuente, además de los lados de corrugación de Fair y Bravo para los empaques estructurados que ellos midieron. Un empaque definido por el usuario tiene los mismos campos, con el lado de corrugación, el ángulo y el factor de aumento de superficie en el caso de uno estructurado.

##### Columna rate-based

Cuando se activa **Rate-based** en el editor de la columna, la columna rigurosa conserva sus solvers de etapas de equilibrio (Wang-Henke, Naphtali-Sandholm), pero toma la eficiencia de Murphree de vapor de cada componente en cada etapa a partir de la transferencia de masa, y la deja seguir la solución: la columna se resuelve, evalúa sus etapas a partir de los caudales, las composiciones y las propiedades que acaba de obtener, se resuelve de nuevo con las nuevas eficiencias y repite hasta que ninguna eficiencia cambie más que la tolerancia (0.01 de forma predeterminada, ocho pasadas como máximo). Los solvers incluyen las eficiencias por componente en sus ecuaciones de equilibrio, $y_{ij} = E_{ij} K_{ij} x_{ij} + (1 - E_{ij})\,y_{i+1,j}$, también en el jacobiano de Naphtali-Sandholm. La geometría de los platos y los empaques provienen del caso de internos de columna guardado en la columna; una etapa que está fuera del caso es un plato perforado estándar (vertedero de 50 mm, bajante del 12 %) con el diámetro estimado de la columna.

###### Platos

La eficiencia puntual es $E_{OG,j} = 1 - \exp(-N_{OG,j})$, con $1/N_{OG,j} = 1/N_{G,j} + \lambda_j/N_{L,j}$ y $\lambda_j = K_j V/L$ el factor de agotamiento del componente en la etapa (Perry’s Handbook , ecuaciones 14-132 a 14-142). Las unidades de transferencia son las del AIChE Bubble-Tray Design Manual, $N_{G} = (0.776 + 4.57 h_w - 0.238 F_{va} + 104.8 Q_L/W_l)/\sqrt{Sc_G}$ y $N_L = 19700\sqrt{D_L}\,(0.4 F_{va} + 0.17)\,t_L$ (SI, con $F_{va} = u_a\sqrt{\rho_V}$ en el área activa y $t_L = h_L A_a/Q_L$), o, para la fase gaseosa de los platos perforados, las de Chan y Fair, $k_G a = 316\sqrt{D_G}\,(1030 f - 867 f^2)/\sqrt{h_L}$ con $h_L$ en mm y $f$ la fracción de inundación de la evaluación del plato, $N_G = k_G a\,t_G$ con $t_G = (1 - \phi_e) h_L A_a/(\phi_e Q_G)$. La altura de líquido claro es la de Bennett, $h_L = \phi_e [h_w + C (Q_L/W_l\phi_e)^{0.67}]$, con la densidad de la espuma $\phi_e = \exp(-12.55 K_s^{0.91})$ y $C = 0.5 + 0.438 e^{-137.8 h_w}$. La eficiencia de Murphree del plato se obtiene de la eficiencia puntual con la relación de mezcla parcial de Gerster et al. (Seader y Henley , ecuaciones 6-34 a 6-36), con el número de Peclet $Pe = Z_L^2/(D_E t_L)$ y la difusividad turbulenta del AIChE $D_E = (3.93\times10^{-3} + 0.0171 u_a + 3.67 Q_L/W_l + 0.18 h_w)^2$. Una trayectoria de flujo larga con poca retromezcla da una eficiencia de Murphree mayor que 1 (el ejemplo de Seader llega a 1.25), y la columna la aplica tal como se calcula, limitada entre 0.02 y 3. Si la etapa agota un componente (su valor de vapor en equilibrio está por debajo del vapor que llega de la etapa inferior), una eficiencia mayor que 1 sobrepasa ese valor, y por encima de $y_{n+1}/(y_{n+1} - y^*)$ la fracción de salida sería negativa; los solvers detienen el sobrepaso en la mitad del valor de equilibrio, para que los componentes traza se mantengan positivos. La altura de líquido claro, las unidades de transferencia, la eficiencia puntual, el número de Peclet y la eficiencia de Murphree de cada plato se listan en las notas de las etapas del informe de propiedades.

###### Etapas empacadas

Una etapa empacada es una rebanada de lecho de altura $H$ (su altura de etapa, que la evaluación fija en el HETP). Para cada componente, el modelo de empaque de la sección (Onda, Billet y Schultes o Rocha, Bravo y Fair) da el HETP con las difusividades y el factor de agotamiento de ese componente, la rebanada contiene $n_j = H/\text{HETP}_j$ etapas teóricas de él, y la eficiencia de Murphree equivalente es la relación de Lewis invertida, $E_j = (\lambda_j^{n_j} - 1)/(\lambda_j - 1)$ (igual a $n_j$ con $\lambda_j = 1$), limitada entre 0.02 y 1.

###### Difusividades

Si la sección de internos no las proporciona, las difusividades del gas se obtienen de Fuller, Schettler y Giddings, $D_{AB} = 1.013\times10^{-2}\,T^{1.75}(1/M_A + 1/M_B)^{1/2}/[P (v_A^{1/3} + v_B^{1/3})^2]$, combinadas en la difusividad de cada componente a través de la mezcla mediante la regla de Wilke y Fairbanks, y las difusividades del líquido se obtienen de Wilke y Chang con la mezcla como disolvente (factor de asociación 2.6 cuando el agua aporta más de la mitad de los moles). Los volúmenes molares en el punto de ebullición son estimaciones de Tyn y Calus a partir del volumen crítico, $V_b = 0.285 V_c^{1.048}$, y los volúmenes de difusión de Fuller se toman como 0.8 de ellos, de modo que estos valores solo dan el orden de magnitud; para obtener mejores resultados, introduzca difusividades medidas en la sección. Las eficiencias de cada pasada y los valores finales de los componentes se listan en el informe de propiedades de la columna.

##### Validación

La hidráulica de platos reproduce el Ejemplo 11.11 de Towler y Sinnott , el plato inferior de una columna de acetona-agua (Tabla [13](#tab:internals_towler)). Las diferencias provienen de las lecturas de gráficos del libro y de su redondeo de las áreas (el libro redondea el área neta a 0.44 m$^2$ y el área de los orificios a 0.038 m$^2$).



<a id="tab:internals_towler"></a>



| Magnitud                                           | Libro    | DWSIM      |
|:---------------------------------------------------|:---------|:-----------|
| Parámetro de flujo $F_{LV}$                      | 0.14     | 0.137      |
| $K_1$ con espaciado de 0.5 m (gráfico, ajuste)   | 0.075    | 0.078      |
| Velocidad de inundación, m/s                       | 3.38     | 3.49       |
| Cresta sobre el vertedero $h_{ow}$, mm           | 27       | 27.6       |
| $K_2$ a 72 mm, velocidad del punto de goteo, m/s | 30.6, 14 | 30.6, 14.5 |
| Velocidad en los orificios, m/s                    | 29.7     | 30.3       |
| $C_0$, caída en seco $h_d$, mm                 | 0.84, 48 | 0.839, 50  |
| Carga total $h_t$, mm                            | 138      | 141        |
| Altura de líquido en el bajante $h_b$, mm        | 221      | 223        |
| Tiempo de residencia en el bajante, s              | 3.1      | 3.09       |
| Porcentaje de inundación                           | 76       | 75         |
| Arrastre $\psi$                                  | 0.018    | 0.016      |
| Diámetro para el 85 % de inundación, m             | 0.77     | 0.74       |

Tabla 13: Plato perforado del Ejemplo 11.11 de Towler y Sinnott: diámetro de 0.79 m, espaciado de 0.5 m, bajante del 12 %, vertedero de 50 mm, orificios de 5 mm en el 10 % del área activa; vapor de 0.81 kg/s a 0.72 kg/m$^3$, líquido de 4.06 kg/s a 954 kg/m$^3$, $\sigma$ = 57 mN/m.



La altura de transición de Kister y Haas coincide con el primer intento del ejemplo de dimensionamiento de Kister (sección 6.5 de ): con orificios de 0.5 in, un área de orificios del 10 % y 6.45 gpm por pulgada de vertedero, el valor para agua es 0.937 in en el libro y 0.950 in aquí.

La implementación de Billet y Schultes reproduce los ejemplos resueltos de Seader y Henley (Tabla [14](#tab:internals_seader)). En el Ejemplo 6.15 el libro indica una retención de 0.0128 para los anillos de 1.5 in similares a Pall, mientras que sus propias ecuaciones 6-97 y 6-101 con los números indicados dan 0.0182; las unidades de transferencia de la tabla se verificaron con la retención del libro, para que las ecuaciones 6-132 y 6-133 se comparen por sí solas.



<a id="tab:internals_seader"></a>



| Magnitud | Libro | DWSIM |
|:---|:---|:---|
| Ej. 6.12, retención de anillos Hiflow metálicos de 50 mm, m$^3$/m$^3$ | 0.0637 | 0.0637 |
| Ej. 6.12, retención de Montz B1-200, m$^3$/m$^3$ | 0.0722 | 0.0721 |
| Ej. 6.14, anillos Bialecki metálicos de 25 mm: velocidad de carga, m/s | 1.46 | 1.463 |
| Ej. 6.14, velocidad de inundación, m/s | 2.09 | 2.09 |
| Ej. 6.14, retención en el punto de carga | 0.0440 | 0.0440 |
| Ej. 6.14, factor de pared $K_W$ | 0.944 | 0.945 |
| Ej. 6.14, caída de presión en seco e irrigada, Pa/m | 281, 331 | 282, 332 |
| Ej. 6.15, relación de área interfacial $a_{Ph}/a$ | 0.242 | 0.242 |
| Ej. 6.15, $H_L$, $H_G$, m | 0.26, 1.03 | 0.260, 1.031 |
| Ej. 6.15, $H_{OG}$, HETP, ft | 3.96, 4.73 | 3.97, 4.75 |

Tabla 14: Ejemplos de Billet y Schultes de Seader y Henley.



Para la ruta de Robbins, el Ejemplo 6.13 del mismo libro evalúa IMTP metálico de 1 in al 70 % de inundación y $F_{LV}$ = 0.092: el gráfico GPDC da 0.88 pulgadas de agua por pie y los datos del fabricante 0.63; Robbins da 0.56, y el punto de inundación de Kister y Gill sitúa la velocidad de inundación en 2.58 m/s frente a los 8.5 ft/s (2.59 m/s) que el libro lee en el gráfico.

Las propiedades de las etapas se toman de la columna exactamente como las calcula el propio perfil de propiedades de la columna; una prueba con el ejemplo de destilación extractiva verifica que cada plato entre el condensador y el rehervidor contiene ambas fases con densidades, viscosidades y tensión superficial físicas, y que una sección de platos perforados dimensionada para el 80 % de inundación sitúa su peor etapa en ese valor.

Los puntos de equilibrio de los platos de válvulas reproducen el ejemplo resuelto de Klein (Ejemplo 8-41 de Ludwig): válvulas venturi de calibre 16 con cuatro patas en acero al carbono, $\rho_V = 1.91$ y $\rho_L = 31.0$ lb/ft$^3$, dan 3.06 ft/s en el punto de equilibrio cerrado y 8.01 ft/s en el abierto, y una caída en seco de 1.77 in de líquido mientras las válvulas se abren, con el factor de aireación 0.61 a $F_{va} = 1.04$. El procedimiento de Glitsch reproduce el ejemplo de diseño del propio manual (un separador de C$_3$ con espaciado de 20 in, vapor a 2.75 y líquido a 29.33 lb/ft$^3$): $CAF_0$ 0.395 del gráfico, una velocidad de diseño del bajante de 170 gpm/ft$^2$, 68.6 % de inundación, una caída en seco de 1.75 in a través de 534 unidades V-1, 3.88 in en total y una altura en el bajante de 7.88 in. El plato de capuchones reproduce el plato superior del Ejemplo 8-36 de Ludwig (la torre de acabado al vacío de 6 ft con 129 capuchones de 3 7/8 in con centros a 5.5 in, 50 ranuras de 1/8 por 1.5 in, sello estático de 0.5 in): con el número de capuchones que dispone la herramienta (132), $h_{pc}$ 0.11 frente a 0.118 in, $h_s$ 0.61 frente a 0.626 in, $h_{ow}$ 0.10 frente a 0.099 in, un gradiente de 0.09 frente a 0.12 in y un total de 1.37 frente a 1.50 in; la herramienta, al igual que el libro, encuentra la abertura de las ranuras en el lado bajo. Con las relaciones de Dauphine modificadas, el mismo plato da $h_r$ 0.063, $h_{ra}$ 0.045 y $h'_s$ 0.031 in como el libro, $C_w$ 0.18 frente a 0.16, una caída en el capuchón húmedo a menos de 0.1 in de los 0.87 in del libro y un total a menos de 0.2 in de sus 1.53 in. Rocha, Bravo y Fair en Mellapak 250Y a reflujo total con propiedades similares a las de ciclohexano / n-heptano a 1 atm da un factor F de inundación de 2.5 Pa$^{0.5}$, 212 Pa/m y una retención de 0.08 con $F = 2$, y un HETP de 0.41 m frente a los 0.50 m de la regla práctica. La transferencia de masa en los platos reproduce el Ejemplo 12 del Perry’s Handbook (plato perforado de etilbenceno-estireno al 74 % de inundación): $N_G$ 1.51, $N_L$ 18.6 y una eficiencia puntual de 0.75 con Chan y Fair. En el ejemplo de destilación extractiva, la columna rate-based estabiliza sus eficiencias en pocas pasadas, en valores del mismo orden que los de O’Connell.

##### Modelo dinámico de la columna

La geometría de platos y empaques que la evaluación escribe en las etapas es la base sobre la que funciona el modelo dinámico de la columna. Cada etapa tiene un contenido (una corriente de materia sometida a flash a su propia presión y entalpía); la etapa del condensador hace también de tambor de reflujo (su volumen es el área de la columna multiplicada por el Bottom Spacing, y su líquido sale por la relación del vertedero, de modo que una **Longitud del bajante** (*Downcomer Length*) corta con una **Altura del bajante** (*Downcomer Height*) igual a la altura muerta del tambor forma una línea de reflujo cuyo caudal responde suavemente al nivel del tambor) y, en la formulación cuasiestacionaria, la etapa del rehervidor hace también de fondo (conserva su líquido, su volumen es la altura de la etapa más el Top Spacing, recibe la carga térmica del rehervidor y entrega el producto de fondo, como lo hace un rehervidor kettle o termosifón con el fondo de la columna). Los niveles de las etapas, el nivel del fondo, las temperaturas de las etapas y los caudales de vapor y de líquido que cada etapa envía hacia arriba y hacia abajo son propiedades de la columna (`Stage_LiquidLevel_i`, `Sump_LiquidLevel`, `Stage_Temperature_i`, `Stage_VaporFlow_i`, `Stage_LiquidFlow_i`) que un integrador puede monitorear y que un controlador puede leer.

###### Vapor cuasiestacionario

Con **Quasi-Steady Vapor** activado, las retenciones de líquido son los estados y el vapor no lo es: una etapa conserva el vapor que su volumen libre contiene a su presión y envía el resto hacia arriba dentro del subpaso, recorriendo la columna desde el fondo hasta el tope, de modo que un cambio del vapor del rehervidor llega de inmediato al condensador, como ocurre en una columna real, donde el tiempo de tránsito del vapor es muy inferior a cualquier constante de tiempo del líquido. El tambor del condensador es el único estado de presión, a la presión de burbuja de su líquido (apenas por encima de ella), y cada etapa inferior está a la presión del tambor más la caída en seco del vapor a través del plato superior y la carga de líquido sobre ese plato, de arriba hacia abajo, a partir de los caudales de vapor del subpaso anterior. La formulación explícita (con la opción desactivada) integra la retención de vapor de cada plato con la ley de flujo impulsado por la presión, que tiene una constante de tiempo de milisegundos en una columna real y no se puede ejecutar con ningún paso que un usuario elegiría. El paso de integración se divide en subpasos (**Time step discretization**); los subpasos de un segundo son suficientes cuando el vapor es cuasiestacionario, porque la constante de tiempo del líquido de un plato es del orden de diez segundos.

###### Estado inicial

El primer paso dinámico inicializa las retenciones a partir del estado estacionario: cada etapa con su composición y temperatura de estado estacionario, los platos en el nivel que hace pasar el caudal de líquido del estado estacionario sobre el vertedero, el espacio de vapor lleno a la presión de la etapa y el fondo lleno hasta la mitad. Con **Calibrate Tray Coefficients**, el coeficiente de caída de presión en seco de cada plato se ajusta para que el caudal de vapor del estado estacionario atraviese sus orificios con la caída de presión de la etapa en estado estacionario, y entonces la columna permanece donde está cuando no cambia nada, que es lo primero que se debe verificar en cualquier columna dinámica.

###### Arranque desde una columna vacía

Con **Start Empty**, el primer paso inicializa en cambio una columna vacía: una película de líquido con la composición de la alimentación en cada etapa y en el fondo (o el **Initial Sump Level**), a la **Presión inicial** (*Initial Pressure*) (el colchón de inerte) y a la **Temperatura inicial** (*Initial Temperature*), sin vapor y sin caudales. La corrida es entonces un arranque guiado por el programa de eventos, tal como lo haría un operador: se abre la alimentación, el líquido cae a través de los orificios de los platos que el vapor todavía no sostiene (**Tray Weeping**: el caudal por orificio de la carga de líquido claro a través del área de los orificios, escalado según cuánto le falta a la caída de presión en seco del vapor para llegar a 0.4 de esa carga, el punto de goteo de Fair), la carga térmica del rehervidor aumenta en rampa cuando su etapa queda cubierta, el vapor sube y llena el tambor, el reflujo comienza según el nivel del tambor, la columna se presuriza desde el colchón de inerte hasta el punto de consigna del controlador de presión, y los controladores de nivel pasan de manual a automático mediante eventos (la propiedad `ManualOverride` del controlador PID; en manual, el controlador escribe en la válvula su salida manual, cero de forma predeterminada). La **Minimum Pressure** es la presión por debajo de la cual el tambor no puede bajar, un colchón de inerte o un venteo a la atmósfera; la **Coolant Temperature** impide que el condensador retire calor de una retención que ya está más fría que su refrigerante, y una etapa con carga térmica que contiene solo una película de líquido se calienta o se enfría como máximo 25 K por subpaso. Tanto el arranque como el goteo requieren el vapor cuasiestacionario. La columna de benceno-tolueno de la biblioteca de casos se arranca de esta forma desde una columna vacía y fría hasta su estado estacionario de diseño en dos horas de tiempo simulado.

##### Alcance y límites

Los platos de válvulas usan la caída de presión en seco de Klein y la extensión de Bolles del punto de goteo a través del punto de equilibrio cerrado, con la velocidad de inundación de Fair o de Kister y Haas sobre el área de válvulas abiertas, o el procedimiento de Glitsch para platos Ballast V-1 y V-4 de un solo paso; no se incluyen la asignación de áreas de bajante de Glitsch para varios pasos ni su gráfico de eficiencia de platos. Los platos de capuchones usan el método de Bolles con ranuras rectangulares o trapezoidales y, como alternativa, las relaciones de Dauphine modificadas con la corrección de capuchón húmedo; no se incluyen los gráficos de gradiente de Bolles por espaciado de capuchones, porque el gradiente se obtiene de la ecuación de Davies a partir de la cual se trazaron (o lo indica el usuario). El modelo de Rocha, Bravo y Fair necesita el lado de la corrugación, que el catálogo contiene para seis empaques y estima para los demás; los empaques de malla usan las mismas ecuaciones con el factor de aumento de superficie de la chapa metálica. La columna rate-based es un modelo de no equilibrio a través de eficiencias por componente calculadas a partir de la transferencia de masa en cada etapa, con el equilibrio en la interfaz implícito en los valores K; no resuelve las composiciones de la interfaz ni las ecuaciones de película de un modelo de Maxwell-Stefan, por lo que el acoplamiento entre los flujos de una mezcla multicomponente no se representa. La iteración con el solver escribe las eficiencias de O’Connell de los platos y el perfil de presión; no redimensiona las secciones entre pasadas.

#### Bloques de entrenamiento de operadores {#sec:ots_blocks}

La extensión OTS (*Operator Training*) añade cuatro bloques para plantas dinámicas que un operador maneja desde la sala de control: el Flow-Through Exchanger, la Quasi-Steady Column, el Refrigeration System y el Vapor Pressure Analyzer. Se incluyen con el simulador de entrenamiento de operadores (OTS), que forma parte de la edición Patreon para los miembros Premium+, y funcionan en cualquier diagrama de flujo dinámico. El Refrigeration System y el Vapor Pressure Analyzer se actualizan antes de cada paso de una sesión de OTS, de modo que, en una corrida dinámica fuera de una sesión, conservan los valores del último cálculo en estado estacionario. Los bloques abren el mismo editor, que lista sus entradas y, debajo de ellas, sus resultados.

##### Flow-Through Exchanger

El Flow-Through Exchanger es un intercambiador de carcasa y tubos o de tipo kettle sin retención, evaluado por su UA. Cada lado deja pasar directamente su caudal de entrada, de modo que una válvula aguas arriba o aguas abajo fija el caudal, y el intercambiador transmite a su entrada la presión del equipo aguas abajo. Se creó para trenes de gas, donde las pequeñas retenciones de los intercambiadores comunes entre válvulas hacían oscilar el caudal.

###### Puertos:

Side 1 Inlet y Side 1 Outlet, Side 2 Inlet y Side 2 Outlet. En el servicio Two Streams, el lado 1 es el lado caliente, y cede calor al lado 2. En el servicio Utility, solo se conecta el lado 1.

###### Dos corrientes:

la carga térmica sigue la relación efectividad-NTU en contracorriente. La capacidad calorífica de flujo de cada lado es su variación de entalpía entre las dos temperaturas de entrada dividida por esa diferencia, de modo que un gas que condensa o un líquido que hierve se considera con su calor latente:


\[
C_h = \frac{w_h\,[h_h(T_h) - h_h(T_c)]}{T_h - T_c}, \qquad
C_c = \frac{w_c\,[h_c(T_h) - h_c(T_c)]}{T_h - T_c}, \qquad
Q = \varepsilon\, C_{\min} (T_h - T_c)
\]




\[
\varepsilon = \frac{1 - e^{-\mathrm{NTU}(1 - C_r)}}{1 - C_r\, e^{-\mathrm{NTU}(1 - C_r)}}, \qquad
\mathrm{NTU} = \frac{UA\,(1 - f)}{C_{\min}}, \qquad
C_r = \frac{C_{\min}}{C_{\max}}
\]


donde $f$ es el ensuciamiento. Cuando el lado 1 no está más caliente que el lado 2, la carga térmica es cero.

###### Servicio auxiliar:

la corriente intercambia calor con un servicio auxiliar a una temperatura fija $T_u$, como un refrigerante en ebullición en un kettle o un medio de calentamiento, y no puede sobrepasar esa temperatura:


\[
Q_{\max} = w\,[h(T) - h(T_u)], \qquad
Q = Q_{\max}\left[1 - e^{-UA(1-f)(T - T_u)/Q_{\max}}\right] a
\]


donde $a$ es la disponibilidad del servicio auxiliar. Un controlador de temperatura puede limitar la carga térmica mediante Duty Demand, como lo hace la válvula de refrigerante de un enfriador de agua. Mientras nada escriba en Duty Demand, la carga térmica no está limitada. Un Refrigeration System que tiene el intercambiador entre sus miembros escribe su temperatura de evaporación en Utility Temperature en cada paso.







| **Entrada** | **Valor predeterminado** | **Descripción** |
|:---|:---|:---|
| Service | Two Streams | Two Streams o Utility |
| UA | 50000 W/K | Coeficiente global multiplicado por el área |
| Fouling | 0 | El UA en uso es UA (1 $-$ Fouling), de 0 a 0.95 |
| Caída de presión 1, 2 (*Pressure Drop 1, 2*) | 0 | De cada lado |
| Utility Temperature | $-$<!-- -->34 $^\circ$C | Servicio Utility |
| Duty Demand | sin límite | Servicio Utility: la mayor carga térmica que admite el servicio auxiliar |
| Availability | 1 | Servicio Utility: 1 normal, 0 perdido |



Los resultados son Duty (positivo cuando el calor sale del lado 1) y Effectiveness.

##### Quasi-Steady Column

La Quasi-Steady Column es una columna de platos para una planta dinámica, un absorbedor o un absorbedor con rehervidor, que DWSIM resuelve de forma rigurosa cada cierto tiempo. Una copia privada de la columna, con el solver Napthali-Sandholm para un absorbedor y el solver Inside-Out con rehervidor, se resuelve de nuevo a partir de las alimentaciones actuales cada Refresh Interval de tiempo simulado, o antes si la alimentación total, la presión del tope o la carga térmica del rehervidor cambian más del 5 % (pero no con más frecuencia que cada 5 s). La solución se ejecuta fuera del hilo de integración, de modo que la planta sigue avanzando mientras la columna se resuelve. Entre soluciones, cada paso reparte cada compuesto de las alimentaciones entre el vapor del tope y el fondo con las fracciones de la última solución, y las salidas siguen una nueva solución con un retardo de primer orden, la **Constante de tiempo** (*Time Constant*), que representa la inercia de los platos.

###### Puertos:

cuatro entradas de alimentación, cada una a la etapa que Feed Stages indica para ella (0 es el plato superior), la salida de vapor del tope y la salida de fondo.

###### Condensador, tambor y fondo:

el condensador y el tambor de reflujo no están dentro de la columna. El vapor del tope va al tambor propio de la planta, y el reflujo vuelve como una alimentación a la etapa superior. Si usted define una **Carga térmica del condensador** (*Condenser Duty*), la columna extrae ese calor del vapor del tope antes de que salga, sin retención, de modo que un lazo de temperatura en el tambor puede manipularla, y la Condenser Coolant Temperature impide que el vapor del tope se enfríe por debajo de la temperatura del refrigerante. Si usted define un Sump Volume, el fondo va a un depósito debajo de los platos: la salida de fondo lleva lo que extrae la válvula aguas abajo, a la presión del fondo más la carga de líquido, y el nivel del depósito sube y baja según la diferencia.

###### Presión:

en una corrida dinámica, la columna toma la presión del tope de la corriente de salida del tope, en la que escribe el tambor aguas abajo, y transmite a cada alimentación la presión de su etapa.

###### Rehervidor:

cuando usted pone Reboiler en Yes, la etapa inferior se convierte en un rehervidor, y la columna se resuelve como un absorbedor con rehervidor. El rehervidor recibe la carga térmica de su válvula de calentamiento, que es la Maximum Duty multiplicada por la Heating Valve Opening y por la Heating Availability, de modo que un lazo de temperatura manipula la apertura, y la falla Heating medium loss reduce la disponibilidad. Cuando un cálculo en estado estacionario se ejecuta con una Steady Bottom Temperature, la columna alcanza esa temperatura y dimensiona la válvula de calentamiento: si la Maximum Duty es cero, pasa a ser el doble de la carga térmica encontrada, y la apertura toma el valor que da esa carga. Cuando usted activa o desactiva el rehervidor, la columna descarta su última solución y se resuelve de nuevo desde cero.

###### Platos sin líquido:

si se pierde el reflujo, los platos entre el tope y la siguiente alimentación por debajo de él se secan, y un solver riguroso no puede resolver platos sin líquido. La columna resuelve entonces sola la sección que está debajo de ellos, con los platos secos a la temperatura del vapor que pasa por ellos, y el estado indica qué etapas están secas. Con rehervidor, si esa sección falla con la carga térmica actual, la columna mantiene la temperatura actual del fondo, que el lazo de temperatura del fondo luego modifica.







| **Entrada** | **Valor predeterminado** | **Descripción** |
|:---|:---|:---|
| Stages | 10 | Platos, incluido el rehervidor |
| Reboiler | No | Yes convierte la etapa inferior en un rehervidor |
| Feed Stages | 0,9 | Etapa de cada entrada, separadas por comas |
| Top Pressure, Caída de presión | 20 bar, 0.2 bar | Para el cálculo en estado estacionario |
| Refresh Interval | 20 s | Tiempo simulado entre soluciones |
| Constante de tiempo | 120 s | Retardo de las salidas después de una solución |
| Steady Bottom Temperature | 0 (desactivado) | Temperatura del fondo en el cálculo en estado estacionario |
| Maximum Duty | 0 | Carga térmica del rehervidor con la válvula totalmente abierta |
| Heating Valve Opening | 50 % | La manipula el lazo de temperatura del fondo |
| Heating Availability | 1 | 1 normal, 0 perdida |
| Carga térmica del condensador | 0 (ninguna) | Calor extraído del vapor del tope |
| Condenser Coolant Temperature | 0 (sin límite) | Temperatura mínima del vapor del tope |
| Sump Volume, Height, Initial Level | 0, 1 m, 0.5 m | El depósito de fondo debajo de los platos |
| Solver | automático | El solver de la columna privada |
| Paquete de propiedades (*Property Package*) | automático | El paquete de la primera alimentación cuando está vacío |



Los resultados son las temperaturas del tope y del fondo, la carga térmica del rehervidor, los caudales del vapor del tope y del fondo, la carga térmica aplicada en el condensador, el nivel del depósito de fondo, la temperatura de cada etapa, el instante de la última solución y el estado de la columna. La columna guarda su última solución en el archivo de la simulación, de modo que una planta que usted carga parte de ella.

##### Refrigeration System

El Refrigeration System es un paquete de refrigeración mecánica (compresores de tornillo, condensador y acumulador) tal como lo ve el proceso. Los evaporadores que atiende toman calor a la temperatura de evaporación y, mientras los compresores en marcha puedan soportar la carga, esa temperatura se mantiene en su valor de diseño. Cuando la carga supera lo que soportan, porque un compresor se dispara o el proceso aporta más calor, el refrigerante de los kettles se calienta y la temperatura de evaporación sube:


\[
\frac{dT_{\mathrm{evap}}}{dt} = \frac{Q_{\mathrm{load}} - n_{\mathrm{running}}\,Q_{\mathrm{compressor}}}{C_{\mathrm{inventory}}}
\]


de modo que los evaporadores pierden carga térmica hasta que la carga y la capacidad se igualan de nuevo. Cuando un compresor vuelve a arrancar, la temperatura baja de la misma forma. Se mantiene entre el valor de diseño y 15 $^\circ$C.

El bloque no tiene puertos. Members lista, separados por comas, los tags de las unidades que atiende: Flow-Through Exchangers en servicio Utility y Quasi-Steady Columns con condensador. Antes de cada paso, el bloque suma sus cargas térmicas como la carga y escribe la temperatura de evaporación en su Utility Temperature o en su Condenser Coolant Temperature.







| **Entrada** | **Valor predeterminado** | **Descripción** |
|:---|:---|:---|
| Members |  | Tags de las unidades atendidas |
| Compressors Installed | 2 | De 1 a 6 |
| Compressor $i$ Running | 1, 0 | 1 pone en marcha el compresor, 0 lo detiene |
| Capacity per Compressor | 820 kW | A la temperatura de evaporación de diseño |
| Design Evaporating Temperature | $-$<!-- -->34 $^\circ$C |  |
| Inventory Heat Capacity | 7.5 MJ/K | Refrigerante en los kettles y las tuberías |



Los resultados son la temperatura de evaporación, la carga y la capacidad de refrigeración, y el número de compresores en marcha. El panel frontal del bloque tiene botones de arranque y parada para cada compresor. La falla Refrigeration compressor trip detiene un compresor, y el alumno solo puede volver a arrancarlo después de que el instructor elimina la falla.

##### Vapor Pressure Analyzer

El Vapor Pressure Analyzer es un analizador en línea en una corriente de producto, como el que vigila la presión de vapor del C5+ o del GLP de una planta de gas. Una vez por ciclo, toma la composición de la corriente, calcula su presión de punto de burbuja a la temperatura de referencia y conserva el resultado hasta el ciclo siguiente, como lo hace un analizador por muestreo o un resultado de laboratorio. El resultado es la presión de vapor verdadera a la temperatura de referencia, y no es la presión de vapor Reid del ensayo normalizado. Un transmisor lee la propiedad **Presión de vapor** (*Vapor Pressure*) del bloque, de modo que el analizador puede alimentar alarmas, tendencias y los objetivos de un ejercicio.

El bloque no tiene puertos: Sample Stream recibe el tag de la corriente que muestrea.







| **Entrada** | **Valor predeterminado** | **Descripción** |
|:---|:---|:---|
| Sample Stream |  | Tag de la corriente muestreada |
| Reference Temperature | 37.8 $^\circ$C | 100 $^\circ$F |
| Tiempo de ciclo (*Cycle Time*) | 180 s | El resultado cambia una vez por ciclo |



