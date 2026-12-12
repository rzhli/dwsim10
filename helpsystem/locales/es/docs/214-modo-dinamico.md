# Modo dinámico

Todos los bloques de aguas residuales funcionan en el modo dinámico de DWSIM. Una resolución en estado estacionario borra el estado dinámico, de modo que una ejecución dinámica parte de la última solución estacionaria. Cada paso mantiene la entrada y da un paso TR-BDF2 de longitud $h$: una etapa trapezoidal hasta $t_{n}+\gamma h$ y una etapa BDF2 a través de $t_{n}$, $t_{n}+\gamma h$ y $t_{n+1}$,


\[
\begin{align}
y_{\gamma}-\frac{\gamma h}{2}f\left(y_{\gamma}\right) & =y_{n}+\frac{\gamma h}{2}f\left(y_{n}\right),\\
y_{n+1}-\frac{1-\gamma}{2-\gamma}\,h\,f\left(y_{n+1}\right) & =\frac{y_{\gamma}-\left(1-\gamma\right)^{2}y_{n}}{\gamma\left(2-\gamma\right)},
\end{align}
\]


con $\gamma=2-\sqrt{2}$, de modo que ambas etapas tienen el mismo factor $\gamma h/2$ y comparten la matriz de Newton. El método es de segundo orden y L-estable, y no usa ningún estado anterior al paso, por lo que una entrada que cambia en cada paso, como ocurre con un afluente medido, no reduce su orden. Cuando Newton falla en el paso completo, el bloque lo cubre con subpasos que empiezan pequeños y se duplican. El Biorreactor de lodos activados (*Activated Sludge Bioreactor*) y el Clarificador secundario (*Secondary Clarifier*) integran los tanques y las capas del clarificador; en el clarificador, diez capas también transportan cada fracción soluble con los flujos globales, como en BSM1, de modo que los solubles del efluente y del lodo de retorno se retrasan y se mezclan. El Digestor de lodos (*Sludge Digester*) y el UASB cinético integran ADM1. El Tanque de ecualización (*Equalization Tank*) contiene un volumen de líquido y la masa de cada compuesto: con una salida por rebose permanece lleno, y con una salida bombeada su nivel sigue el caudal de entrada menos el caudal de salida. El Clarificador primario (*Primary Clarifier*), la Laguna de estabilización (*Stabilization Pond*), el separador API, el Contacto con cloro (*Chlorine Contact*) y el UASB empírico retrasan sus salidas según el tiempo de residencia de su volumen,


\[
C_{n+1}=\frac{C_{n}+\left(\Delta t/\tau\right)C_{ss}}{1+\Delta t/\tau},
\]


y los demás bloques siguen su entrada en cada paso.

