# Regresión

#### Objetivo

El ajuste minimiza la suma de los cuadrados de las desviaciones ponderadas,


\[
F=\sum_{k}\left[w_{k}\,\frac{y_{k}^{\mathrm{calc}}-y_{k}^{\mathrm{meas}}}{y_{\max}}\right]^{2},
\]


donde $y_{\max}$ es el mayor valor medido de la columna del punto. Si se divide por el mayor valor de la columna, los puntos cercanos a cero (el primer líquido por debajo de un punto de rocío, el último gas en solución) no dominan. Si la simulación no puede producir un valor medido, este cuenta como una desviación del 100 %. Con un peso de cero, la magnitud se muestra en los resultados sin ajustarla.

Un experimento nuevo comienza con peso 5 en la presión de saturación y 3 en las densidades. La relación gas-petróleo en solución, Bo y Bt de una liberación diferencial dependen del petróleo residual de la última etapa, que el laboratorio mide con la menor precisión; cuando el informe lo permita, ajuste el volumen de petróleo y el gas retirado, referidos al punto de burbuja, y ponga esas tres magnitudes en cero.

#### Variables

Parámetros de interacción del metano (multiplicador) (*Methane interaction parameters (multiplier)*):  
es lo que más mueve la presión de saturación.

Traslación de volumen de las fracciones pesadas (multiplicador) (*Volume translation of the heavy fractions (multiplier)*):  
mueve las densidades del líquido sin cambiar el equilibrio de fases.

Tc, pc y factor acéntrico de las fracciones pesadas (multiplicadores) (*Tc, pc and acentric factor of the heavy fractions (multipliers)*):  
cambian el equilibrio y los volúmenes a la vez.

Forma de la distribución del extremo pesado (*Shape of the heavy end distribution*):  
redistribuye el extremo pesado entre fracciones livianas y pesadas. Suele ser lo que necesita un gas condensado para reproducir su condensación retrógrada de líquido.

Masa molar del extremo pesado (multiplicador) (*Molar mass of the heavy end (multiplier)*):  
la masa molar medida de un C7+ puede tener un error de varios por ciento, y los límites de esta variable deben reflejarlo.

Viscosidad (LBC): volumen crítico de las fracciones pesadas (multiplicador) (*Viscosity (LBC): critical volume of the heavy fractions (multiplier)*):  
la variable habitual para reproducir las viscosidades medidas con la correlación de Lohrenz-Bray-Clark. Solo cambia la viscosidad.

Viscosidad (LBC): coeficientes 2 a 5 (multiplicadores) (*Viscosity (LBC): coefficients 2 to 5 (multipliers)*):  
los coeficientes del polinomio de la correlación. Están fuertemente correlacionados entre sí y con el volumen crítico: use uno o dos.

Viscosidad (estados correspondientes): coeficiente y exponente de la masa molar (multiplicadores) (*Viscosity (corresponding states): molar mass coefficient and exponent (multipliers)*):  
los dos parámetros de la masa molar de la mezcla del modelo de Pedersen.

Las viscosidades medidas entran en el objetivo solo cuando se está ajustando una variable del modelo de viscosidad, para que no arrastren el comportamiento de fases. Cuando solo se ajustan variables de viscosidad, no entra ninguna otra magnitud.

La minimización es un método de Levenberg-Marquardt sobre las variables escaladas por sus límites. Los pasos sugeridos ajustan la presión de saturación con el multiplicador de interacción del metano, luego las densidades con la traslación de volumen, luego todas las magnitudes con esas dos y Tc, y por último las viscosidades con el volumen crítico de las fracciones pesadas (Lohrenz-Bray-Clark) o el coeficiente de masa molar (estados correspondientes).

#### Lo que informa el ajuste

Después de un ajuste, la pestaña Resumen (*Summary*) lista la sensibilidad de los datos a cada variable y las alertas:

- una variable que terminó en uno de sus límites;

- una variable a la que los datos no responden;

- dos variables con una correlación superior a 0.95 en valor absoluto: los datos fijan una combinación de las dos, y una de ellas debería quedar fuera del ajuste.

Ajuste tan pocas variables como pidan los datos. Con la traslación de volumen y la presión crítica libres a la vez, por ejemplo, los datos de densidad rara vez separan las dos.

