# Bloques del diagrama de flujo para la simulación dinámica

#### Indicador analógico

Muestra un Indicador analógico (*Analog Gauge*) en el diagrama de flujo. El indicador está asociado a una propiedad de un objeto del diagrama de flujo.

#### Indicador digital

Muestra un Indicador digital (*Digital Gauge*) en el diagrama de flujo. El indicador está asociado a una propiedad de un objeto del diagrama de flujo.

#### Indicador de nivel

Muestra un Indicador de nivel (*Level Gauge*) en el diagrama de flujo. El indicador está asociado a una propiedad de un objeto del diagrama de flujo.

#### Controlador PID

Texto introductorio tomado de Wikipedia: <https://en.wikipedia.org/wiki/PID_controller>

##### Introducción

Un controlador proporcional–integral–derivativo (controlador PID o controlador de tres términos) es un mecanismo de lazo de control con realimentación que se usa ampliamente en sistemas de control industrial y en una variedad de otras aplicaciones que requieren un control modulado de forma continua. Un controlador PID calcula continuamente un valor de error ${\displaystyle e(t)}$ como la diferencia entre un punto de consigna deseado (SP) y una variable de proceso medida (PV), y aplica una corrección basada en términos proporcional, integral y derivativo (indicados como P, I y D, respectivamente), de ahí su nombre.

En términos prácticos, aplica automáticamente una corrección precisa y rápida a una función de control. Un ejemplo cotidiano es el control de crucero de un automóvil, en el que subir una cuesta reduciría la velocidad si solo se aplicara una potencia constante del motor. El algoritmo PID del controlador restablece la velocidad medida a la velocidad deseada con un retardo y un sobreimpulso mínimos, porque aumenta la potencia del motor.

##### Funcionamiento fundamental

La característica distintiva del controlador PID es la capacidad de usar los tres términos de control, de influencia proporcional, integral y derivativa sobre la salida del controlador, para aplicar un control preciso y óptimo. El diagrama de bloques en ([1](#fig:dyn1-1)) muestra los principios de cómo se generan y se aplican estos términos. Muestra un controlador PID que calcula continuamente un valor de error $e(t)$ como la diferencia entre un punto de consigna deseado $\textrm{SP}=r(t)$ y una variable de proceso medida $\textrm{PV}=y(t)$ , y que aplica una corrección basada en términos proporcional, integral y derivativo. El controlador intenta minimizar el error a lo largo del tiempo mediante el ajuste de una variable de control $u(t)$ , como la apertura de una válvula de control, a un nuevo valor determinado por una suma ponderada de los términos de control.



<a id="fig:dyn1-1"></a>
![<span id="fig:dyn1-1" data-label="fig:dyn1-1"></span>Diagrama de bloques de un controlador PID en un lazo de realimentación. r(t) es el valor deseado del proceso o punto de consigna (SP), e y(t) es el valor medido del proceso (PV). (fuente: wikipedia)](images/screens60/PID_en.png)

*Figura 1: <span id="fig:dyn1-1" data-label="fig:dyn1-1"></span>Diagrama de bloques de un controlador PID en un lazo de realimentación. r(t) es el valor deseado del proceso o punto de consigna (SP), e y(t) es el valor medido del proceso (PV). (fuente: wikipedia)*



En este modelo:

- El término **P** es proporcional al valor actual del error PV − SP $e(t)$ . Por ejemplo, si el error es grande y positivo, la salida de control será proporcionalmente grande y positiva, teniendo en cuenta el factor de ganancia "K". Si se usa solo el control proporcional, quedará un error entre el punto de consigna y el valor real del proceso, porque se necesita un error para generar la respuesta proporcional. Si no hay error, no hay respuesta correctiva.

- El término **I** tiene en cuenta los valores pasados del error PV − SP y los integra a lo largo del tiempo para producir el término I. Por ejemplo, si queda un error PV − SP residual después de aplicar el control proporcional, el término integral busca eliminar el error residual agregando un efecto de control debido al valor acumulado histórico del error. Cuando se elimina el error, el término integral deja de crecer. Esto hará que el efecto proporcional disminuya a medida que el error decrece, pero esta disminución se compensa con el efecto integral creciente.

- El término **D** es la mejor estimación de la tendencia futura del error PV − SP, basada en su tasa de cambio actual. A veces se denomina "control anticipativo", ya que efectivamente busca reducir el efecto del error SP − PV ejerciendo una influencia de control generada por la tasa de cambio del error. Cuanto más rápido es el cambio, mayor es el efecto de control o de amortiguamiento.







Sintonización El equilibrio de estos efectos se logra mediante la sintonización del lazo para producir la función de control óptima. Las constantes de sintonización se muestran como "K" y deben obtenerse para cada aplicación de control, ya que dependen de las características de respuesta del lazo completo externo al controlador. Estas características dependen del comportamiento del sensor de medición, del elemento final de control (como una válvula de control), de los retardos de la señal de control y del propio proceso. Por lo general, se pueden ingresar inicialmente valores aproximados de las constantes si se conoce el tipo de aplicación, pero normalmente se refinan, o sintonizan, "perturbando" el proceso en la práctica mediante un cambio del punto de consigna y observando la respuesta del sistema.

Acción de control El modelo matemático y el lazo práctico anteriores usan una acción de control "directa" para todos los términos, lo que significa que un error positivo creciente produce una salida de control positiva creciente de los términos sumados para aplicar la corrección. Sin embargo, la salida se denomina de acción "inversa" si es necesario aplicar una acción correctiva negativa. Por ejemplo, si la válvula del lazo de flujo tuviera una apertura de 100–0% para una salida de control de 0–100%, la acción del controlador tendría que invertirse. Algunos esquemas de control de procesos y algunos elementos finales de control requieren esta acción inversa. Un ejemplo sería una válvula de agua de enfriamiento, cuyo modo a prueba de fallas, en caso de pérdida de señal, sería la apertura del 100% de la válvula; por lo tanto, una salida del controlador de 0% debe provocar una apertura de la válvula de 100%.

Saturación integral La saturación integral (integral wind-up), también conocida como saturación del integrador o reset wind-up, se refiere a la situación de un controlador PID por realimentación en la que ocurre un gran cambio del punto de consigna (por ejemplo, un cambio positivo) y el término integral acumula un error significativo durante la subida (wind-up), con lo que la salida sobrepasa el valor y sigue aumentando mientras este error acumulado se deshace (compensado por errores en la otra dirección). El problema específico es el sobreimpulso excesivo. Este problema se puede resolver si se impide que el término integral se acumule por encima o por debajo de límites predeterminados (protección contra el wind-up).



##### Forma matemática

La función de control global


\[
{\displaystyle u(t)=K_{\text{p}}e(t)+K_{\text{i}}\int_{0}^{t}e(t')\,dt'+K_{\text{d}}{\frac{de(t)}{dt}},}
\]


donde ${\displaystyle K_{\text{p}}}$ , ${\displaystyle K_{\text{i}}}$ y ${\displaystyle K_{\text{d}}}$ , todos no negativos, denotan los coeficientes de los términos proporcional, integral y derivativo, respectivamente (a veces indicados como P, I y D).

##### Uso selectivo de los términos de control

Aunque un controlador PID tiene tres términos de control, algunas aplicaciones necesitan solo uno o dos términos para proporcionar un control adecuado. Esto se logra si se fijan en cero los parámetros no utilizados, y en ausencia de las otras acciones de control se habla de un controlador PI, PD, P o I. Los controladores PI son bastante comunes en aplicaciones en las que la acción derivativa sería sensible al ruido de medición, pero el término integral suele ser necesario para que el sistema alcance su valor objetivo.

##### Descripción general de los métodos de sintonización

Existen varios métodos para sintonizar un lazo PID. Los métodos más eficaces generalmente implican el desarrollo de algún tipo de modelo del proceso y luego la elección de P, I y D a partir de los parámetros del modelo dinámico. Los métodos de sintonización manual pueden llevar relativamente mucho tiempo, en particular en sistemas con tiempos de lazo largos.

La elección del método dependerá en gran medida de si el lazo se puede poner fuera de línea para la sintonización y del tiempo de respuesta del sistema. Si el sistema se puede poner fuera de línea, el mejor método de sintonización a menudo consiste en someter el sistema a un cambio en escalón en la entrada, medir la salida en función del tiempo y usar esta respuesta para determinar los parámetros de control.

###### Sintonización manual

Si el sistema debe permanecer en línea, un método de sintonización consiste en fijar primero en cero los valores de $K_{i}$ y $K_{d}$ . Aumente $K_{p}$ hasta que la salida del lazo oscile; luego, $K_{p}$ se debe fijar en aproximadamente la mitad de ese valor para obtener una respuesta del tipo "decaimiento a un cuarto de amplitud". Luego aumente $K_{i}$ hasta que cualquier desviación se corrija en un tiempo suficiente para el proceso. Sin embargo, un valor excesivo de $K_{i}$ causará inestabilidad. Por último, aumente $K_{d}$ , si es necesario, hasta que el lazo alcance su referencia con una rapidez aceptable después de una perturbación de carga. Sin embargo, un valor excesivo de $K_{d}$ causará una respuesta excesiva y sobreimpulso. Una sintonización rápida de un lazo PID normalmente produce un ligero sobreimpulso para alcanzar el punto de consigna más rápido; sin embargo, algunos sistemas no pueden aceptar sobreimpulso, y en ese caso se necesita un sistema de lazo cerrado sobreamortiguado, que requerirá un ajuste de $K_{p}$ significativamente menor que la mitad del ajuste de $K_{p}$ que causaba la oscilación.




![Resumen de la sintonización manual de un PID.](images/screens60/table2_pid.png)

*Resumen de la sintonización manual de un PID.*



###### Método de Ziegler–Nichols

Otro método heurístico de sintonización se conoce formalmente como el método de Ziegler–Nichols, introducido por John G. Ziegler y Nathaniel B. Nichols en la década de 1940. Al igual que en el método anterior, las ganancias $K_{i}$ y $K_{d}$ se fijan primero en cero. La ganancia proporcional se aumenta hasta que alcanza la ganancia última, $K_{u}$ , a la cual la salida del lazo comienza a oscilar de forma constante. $K_{u}$ y el período de oscilación $T_{u}$ se usan para fijar las ganancias de la siguiente manera:




![Sintonización de Ziegler-Nichols.](images/screens60/table1_pid.png)

*Sintonización de Ziegler-Nichols.*



Estas ganancias se aplican a la forma ideal, en paralelo, del controlador PID. Cuando se aplican a la forma PID estándar, solo los parámetros de tiempo integral y derivativo ${\displaystyle T_{i}}$ y $T_{d}$ dependen del período de oscilación $T_{u}$ .

##### Implementación en DWSIM

El modelo Controlador PID (*PID Controller*) de DWSIM le permite configurar $K_{p}$ , $K_{i}$ y $K_{d}$ , fijar el tipo de acción (directa o inversa), fijar el valor de Protección contra wind-up (*Integral Wind-Up Guard*) y activar o desactivar el controlador. En el modo Panel de control (*Control Panel*) en tiempo real, si hace clic sobre el ícono del Controlador PID, se muestra un pequeño panel en el que puede activarlo o desactivarlo, ponerlo en el modo de operación AUTO o MANUAL y cambiar los valores de SP y/o MV.

###### Formas del PID

DWSIM admite dos formas del controlador PID. La forma **Parallel** (predeterminada) calcula los tres términos de forma independiente:



\[
u=K_{p}\,e+K_{i}\int e\,dt+K_{d}\,\frac{de}{dt}+\mathrm{offset}
\]


La forma **ISA/Standard** expresa el controlador en términos de la ganancia proporcional $K_{p}$ , el tiempo integral $T_{i}=K_{p}/K_{i}$ y el tiempo derivativo $T_{d}=K_{d}/K_{p}$ :



\[
u=K_{p}\left(\beta\,e+\frac{1}{T_{i}}\int e\,dt+T_{d}\,\frac{de}{dt}\right)+\mathrm{offset}
\]


donde $\beta$ es el peso del punto de consigna para el término proporcional (véase más abajo).

###### Mejoras del término derivativo

Dos opciones reducen la sensibilidad al ruido y el golpe derivativo (derivative kick) en el término derivativo:

- **Coeficiente del filtro derivativo** (*Derivative Filter Coefficient*, $\alpha$ , rango de 0 a 1): aplica un filtro exponencial de primer orden a la derivada sin filtrar. $D_{\mathrm{filt}}=\alpha\,D_{\mathrm{filt}}+(1-\alpha)\,D_{\mathrm{raw}}$ . Un valor de 0 desactiva el filtro (valor predeterminado).

- **Derivative on PV**: cuando está activado, el término derivativo se calcula a partir del cambio de la variable de proceso en lugar del cambio de la señal de error. Esto elimina el golpe derivativo cuando el punto de consigna cambia bruscamente.

###### Ponderación del punto de consigna

Dos factores de ponderación permiten que el controlador responda de manera diferente a los cambios del punto de consigna y a las perturbaciones de carga:

- **Setpoint Weight P** ( $\beta$ , valor predeterminado 1.0): escala la contribución del punto de consigna en el término proporcional. Si se reduce $\beta$ por debajo de 1.0, se suaviza la respuesta inicial a los cambios del punto de consigna, lo que reduce el sobreimpulso y mantiene el rechazo completo de las perturbaciones.

- **Setpoint Weight D** ( $\gamma$ , valor predeterminado 1.0): escala la contribución del punto de consigna en el término derivativo, lo que proporciona un control adicional sobre la respuesta transitoria.

###### Transferencia sin saltos

Cuando el controlador pasa del modo manual al modo automático, el término integral se recalcula automáticamente para que la salida del controlador coincida con el valor actual de la salida manual en el momento del cambio. Esto evita saltos bruscos de la salida durante las transiciones de modo.

###### Límites de la salida

La salida del controlador se puede restringir entre valores mínimo y máximo configurables. Además, la protección contra wind-up integral limita el término integral acumulado para evitar un sobreimpulso excesivo después de grandes cambios del punto de consigna o de errores sostenidos.

###### Control en cascada

DWSIM admite el control en cascada mediante la vinculación de dos controladores PID. Establezca la propiedad **Maestro de la cascada** (*Cascade Master ID*) del controlador interno (esclavo) en el nombre del controlador externo (maestro). La salida del controlador maestro pasa entonces a ser el punto de consigna del controlador esclavo en cada paso de tiempo. Use la propiedad **Orden de ejecución** (*Execution Order*) para asegurarse de que el controlador maestro se ejecute antes que el esclavo.

###### Control feedforward

Se puede agregar una trayectoria de compensación feedforward a cualquier controlador PID para mejorar el rechazo de perturbaciones. Configure las siguientes propiedades:

- **Variable de perturbación** (*Disturbance Variable*): la perturbación medida (objeto de la simulación y propiedad).

- **Ganancia feedforward** (*Feedforward Gain*): la ganancia estática que relaciona el cambio de la perturbación con la corrección necesaria de la salida.

- **Feedforward Lag Time**: aplica un filtro de retardo de primer orden a la medición de la perturbación para suavizar la acción feedforward.

La salida feedforward se suma a la salida del PID antes de aplicar la limitación de la salida.




![Parámetros del Controlador PID (<em>PID Controller</em>).](images/screens60/pid_props.png)

*Parámetros del Controlador PID (<em>PID Controller</em>).*






![Editor del PID en el modo Panel de control (<em>Control Panel</em>) en tiempo real.](images/screens60/pid_cp.png)

*Editor del PID en el modo Panel de control (<em>Control Panel</em>) en tiempo real.*



#### Controlador MPC

##### Introducción

El control predictivo basado en modelos (MPC) es una estrategia avanzada de control de procesos que usa un modelo dinámico del proceso para predecir el comportamiento futuro y optimizar las acciones de control en un horizonte de tiempo finito. A diferencia de los controladores PID de lazo simple, el MPC puede manejar sistemas de múltiples entradas y múltiples salidas (MIMO) con restricciones simultáneas en las entradas y en las salidas.

DWSIM implementa el algoritmo de control por matriz dinámica (DMC), una de las formulaciones de MPC más usadas en las industrias de procesos. El controlador usa modelos de respuesta al escalón para relacionar los cambios de las variables manipuladas (MV) con sus efectos sobre las variables controladas (CV). Las perturbaciones medidas (DV) que tienen sus propios modelos agregan una acción feedforward.

##### Parámetros de configuración

El controlador MPC tiene los siguientes parámetros principales de sintonización:

- **Horizonte de predicción** (*Prediction Horizon*, $P$ ): el número de pasos de tiempo futuros en los que el controlador predice la salida del proceso. Un horizonte más largo captura una mayor parte de la dinámica del proceso, pero aumenta el cálculo. Valor predeterminado: 30.

- **Horizonte de control** (*Control Horizon*, $M$ ): el número de movimientos de control futuros que calcula el optimizador. Después de $M$ pasos, el movimiento de control se mantiene constante durante el resto del horizonte de predicción. Valor predeterminado: 5.

- **Tiempo de muestreo** (*Sample Time*): el intervalo de tiempo en segundos entre acciones de control consecutivas. En una corrida dinámica, el controlador actúa en múltiplos enteros del intervalo de control del integrador (el paso de integración multiplicado por la tasa de cálculo del control): el tiempo de muestreo se redondea al múltiplo más cercano, y si el tiempo de muestreo es menor que un intervalo, el controlador actúa en cada intervalo. Los coeficientes de respuesta al escalón se generan con el intervalo que realmente se usa. Valor predeterminado: 1.0 s.

- **Peso de supresión de movimiento** (*Move Suppression Weight*, $\lambda$ ): penaliza los movimientos de control grandes para producir trayectorias más suaves de las MV. Los valores más altos dan un control más conservador y más lento. El peso es relativo a la diagonal media de $A^{T}QA$ para cada MV, por lo que no tiene unidades y conserva su significado cualquiera que sea la magnitud de la ganancia del proceso. Los valores entre 0.1 y 1 son adecuados para la mayoría de los lazos; $\lambda=0$ da la respuesta más rápida y es demasiado agresivo para los procesos integradores. Valor predeterminado: 0.1.

- **Usar perturbaciones medidas** (*Use Measured Disturbances*): activa o desactiva la acción feedforward de los modelos de perturbación. Si se desactiva, el controlador sigue leyendo y registrando las perturbaciones. Valor predeterminado: activado.

El horizonte de predicción multiplicado por el tiempo de muestreo debe cubrir la mayor parte de la respuesta del proceso (el tiempo muerto más tres a cuatro constantes de tiempo). Un horizonte de control de 1 da una respuesta suave y más lenta; de 3 a 5 movimientos dan una respuesta más rápida.

##### Variables controladas y manipuladas

Cada variable controlada (CV) está vinculada a una propiedad de un objeto de la simulación y se puede configurar con:

- **Valor mín./máx.** (*Min/Max Value*): el rango de operación deseado para la CV. El controlador lleva la CV hacia el punto medio de este rango.

- **Peso** (*Weight*): la importancia relativa de esta CV en el objetivo de control. Las CV con mayor peso tienen prioridad cuando el controlador debe hacer concesiones.

Cada variable manipulada (MV) también está vinculada a una propiedad de un objeto de la simulación y se puede configurar con restricciones mínima y máxima que limitan el rango físico de la MV.

##### Modelos de respuesta al escalón

El controlador MPC requiere un modelo de respuesta al escalón para cada par CV-MV, que describe cómo un cambio en escalón unitario de la MV afecta a la CV a lo largo del tiempo. Cada modelo se define mediante una función de transferencia de primer orden más tiempo muerto (FOPDT):



\[
G(s)=\frac{K}{\tau\,s+1}\,e^{-\theta\,s}
\]


donde $K$ es la ganancia del proceso, $\tau$ es la constante de tiempo y $\theta$ es el tiempo muerto. Los coeficientes de respuesta al escalón se generan automáticamente a partir de estos parámetros mediante:



\[
y(t)=K\left(1-e^{-(t-\theta)/\tau}\right),\quad t\geq\theta
\]


Para identificar los parámetros FOPDT de un par CV-MV dado, realice una prueba de escalón: haga un pequeño cambio en escalón de la MV y registre la respuesta de la CV a lo largo del tiempo. A partir de la curva de respuesta, determine la ganancia (relación entre el cambio de la CV en estado estacionario y el cambio de la MV), la constante de tiempo (tiempo para alcanzar el 63.2% del valor final después de que comienza la respuesta) y el tiempo muerto (retardo inicial antes de que la CV comience a responder).

Un nivel que se mueve con una válvula de salida sigue subiendo o bajando después de un escalón de la MV. Para una CV de este tipo, marque el modelo como **Integrador** (*Integrating*): la ganancia es entonces la pendiente de la respuesta, en unidades de la CV por unidad de la MV por segundo (para un nivel, menos el cambio del caudal de salida por unidad de apertura dividido por la densidad del líquido y por el área de la sección transversal del tanque), la constante de tiempo es un retardo opcional antes de la rampa, y la respuesta al escalón pasa a ser



\[
y(t)=K\left[(t-\theta)-\tau\left(1-e^{-(t-\theta)/\tau}\right)\right],\quad t\geq\theta
\]


El controlador también trata el error del modelo de una CV integradora como una rampa, de modo que el nivel vuelve a su punto de consigna después de un cambio del caudal de entrada.

##### Ley de control

En cada paso de control $k$ , el controlador mantiene $\hat{y}(k+i)$ , los valores de las CV predichos a partir de todos los movimientos pasados de las MV. La predicción se desplaza una muestra, se actualiza con los movimientos de las MV medidos desde el último paso y se lleva hasta la medición mediante el error del modelo $d(k)=y(k)-\hat{y}(k)$ . La respuesta libre en el horizonte de predicción es



\[
\hat{y}^{0}(k+i)=\hat{y}(k+i)+d(k)\quad\left(+\,i\,d(k)\ \text{for an integrating CV}\right),\quad i=1\ldots P
\]


Los $M$ movimientos futuros $\Delta u$ minimizan $\left\Vert r-\hat{y}^{0}-A\Delta u\right\Vert _{Q}^{2}+\Delta u^{T}R\,\Delta u$ , donde $r$ es el punto de consigna (el centro del rango de la CV), $A$ es la matriz dinámica construida a partir de los coeficientes de respuesta al escalón ( $A_{ij}=s_{i-j+1}$ para $i\geq j$ , cero en los demás casos), $Q$ contiene los pesos de las CV y $R$ es $\lambda$ multiplicado por la diagonal media de $A^{T}QA$ :



\[
\Delta u=\left(A^{T}QA+R\right)^{-1}A^{T}Q\left(r-\hat{y}^{0}\right)
\]


Solo se aplica el primer movimiento de cada MV, limitado a los límites de la MV, y el cálculo se repite en el paso siguiente. Los movimientos que hace el operador o que la limitación recorta entran en la predicción tal como se midieron.

##### Perturbaciones medidas

Una perturbación medida (DV) es una propiedad del diagrama de flujo que el controlador lee y no mueve, como el flujo de alimentación a un tanque. Cuando se vincula a una CV mediante un modelo de perturbación, actúa como feedforward: el controlador mueve las MV en cuanto cambia la perturbación, antes de que la CV se haya alejado de su objetivo.

Un modelo de perturbación tiene la misma forma que un modelo de respuesta al escalón, de primer orden más tiempo muerto o integrador, con la ganancia en unidades de la CV por unidad de la DV (por unidad de la DV por segundo en un modelo integrador). En cada paso de control, el cambio de cada DV desde el último paso, $\Delta v(k)=v(k)-v(k-1)$ , entra en la predicción del mismo modo que un movimiento de una MV:



\[
\hat{y}(k+i)\leftarrow\hat{y}(k+i)+s_{i+1}^{d}\,\Delta v(k),\quad i=0,1,\ldots
\]


donde $s^{d}$ son los coeficientes de respuesta al escalón del modelo de perturbación. La perturbación se mantiene constante en el horizonte, de modo que la respuesta libre lleva todo el efecto predicho de sus cambios pasados y el error del modelo $d(k)$ conserva solo lo que los modelos no explican. La matriz dinámica y la ley de control no cambian, ya que una perturbación no es una variable de decisión. Un modelo de perturbación integrador convierte su CV en una CV integradora, con la extrapolación en rampa del error del modelo. El cambio se ubica una muestra en el pasado, como un movimiento de una MV, lo que es exacto cuando el tiempo de muestreo es igual al paso de integración: los eventos de un programa dinámico se aplican justo después de los controladores.

El feedforward da resultado cuando la perturbación llega a la CV a través de un retardo o de un tiempo muerto. En un nivel alimentado directamente por el flujo de la perturbación, la extrapolación en rampa del error del modelo ya ve la nueva pendiente una muestra después de un escalón, y el controlador mueve la válvula de la misma manera con o sin el modelo de perturbación. Con un segundo tanque delante del tanque controlado, con un retardo de unos 115 s, el modelo de perturbación redujo la mayor desviación del nivel después de un escalón de la alimentación de 10 a 15 kg/s de 0.027 m a 0.009 m.

Si una perturbación no tiene modelo, o si Usar perturbaciones medidas (*Use Measured Disturbances*) está desactivado, los movimientos quedan exactamente iguales que sin perturbaciones. Si una perturbación no se puede leer (porque se eliminó su objeto), no produce ningún movimiento. El gráfico DV Trends muestra los valores de las perturbaciones registrados en cada paso de control.

##### Implementación en DWSIM

El Controlador MPC (*MPC Controller*) está disponible en la paleta de bloques del diagrama de flujo para simulación dinámica. Para configurar un controlador MPC:

1.  Agregue las variables controladas (CV) seleccionando objetos de la simulación y sus propiedades. Fije el rango de operación deseado (mín./máx.) y el peso relativo de cada CV.

2.  Agregue las variables manipuladas (MV) seleccionando los objetos de la simulación y las propiedades que el controlador ajustará. Fije las restricciones físicas (mín./máx.) de cada MV.

3.  Agregue un modelo de respuesta al escalón para cada par CV-MV. Ingrese los parámetros FOPDT (ganancia, constante de tiempo, tiempo muerto) obtenidos de pruebas de escalón o del conocimiento del proceso, y marque el modelo como integrador para un nivel u otra CV que integre la MV. El controlador genera automáticamente los coeficientes discretos de respuesta al escalón.

4.  Opcionalmente, agregue perturbaciones medidas (DV) y un modelo de perturbación para cada CV afectada por una perturbación, con su ganancia, su constante de tiempo, su tiempo muerto y la opción de integrador, como en los modelos de respuesta al escalón.

5.  Configure el horizonte de predicción, el horizonte de control, el tiempo de muestreo y el peso de supresión de movimiento.

El controlador MPC se llama en cada cálculo de control del integrador dinámico y actúa según el tiempo de muestreo. Lee los valores actuales de las CV, calcula los movimientos óptimos de las MV a partir de los modelos de respuesta al escalón y de los pesos y restricciones configurados, y aplica el primer movimiento de control a la simulación. La propiedad Orden de ejecución (*Execution Order*) determina la secuencia en que se evalúan los controladores cuando hay más de uno en el diagrama de flujo. Las variables, los modelos de respuesta al escalón y de perturbación y la sintonización se guardan con el archivo de la simulación.

#### Controlador Python

El **Controlador Python** (*Python Controller*) es un controlador personalizado para el modo dinámico en el que la relación entre la variable de proceso, el punto de consigna y la variable manipulada se define mediante un script de IronPython.

Para obtener más información, consulte el ejemplo *Dynamic Water Tank Level Control with Custom Controller*.




![Código de ejemplo del Controlador Python (<em>Python Controller</em>).](images/screens83/v83-5.png)

*Código de ejemplo del Controlador Python (<em>Python Controller</em>).*



#### Cuadro de entrada

El Cuadro de entrada (*Input Box*) se puede asociar a una propiedad de un objeto del diagrama de flujo. Si hace clic en el cuadro, se muestra un campo de entrada desde el que el usuario puede actualizar directamente el valor de la propiedad.

#### Interruptor

El Interruptor (*Switch*) se puede asociar a una propiedad de un objeto del diagrama de flujo. Si se cambia el valor del interruptor, la propiedad asociada se actualiza entre dos valores predefinidos.

