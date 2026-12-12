# Biorreactor de lodos activados

#### Tanques y cinética

El bloque contiene de uno a diez tanques completamente mezclados en serie. Cada tanque $t$ sigue


<a id="eq:ww-tank"></a>

\[
\frac{dC_{t}}{dt}=\frac{Q_{t}}{V_{t}}\left(C_{t,in}-C_{t}\right)+r\left(C_{t}\right)+K_{L}a_{t}\left(S_{O}^{*}-S_{O,t}\right)\tag{1}
\]


donde el término de transferencia se aplica solo al oxígeno. Un tanque es anóxico, aireado con un $K_{L}a$ fijado, o mantenido en un punto de consigna de oxígeno disuelto; con un punto de consigna, el bloque calcula la transferencia que lo mantiene,


\[
K_{L}a=\frac{Q\left(S_{O}-S_{O,in}\right)+\mathrm{OUR}\,V}{V\left(S_{O}^{*}-S_{O}\right)}.
\]


La recirculación interna toma licor mezclado del último tanque y lo lleva a un tanque elegido (el primer tanque anóxico de una planta de eliminación de nutrientes), y el lodo de retorno entra en el primer tanque.

Las velocidades $r$ provienen de ASM1 (Henze et al. 1987, en la forma de BSM1, con los parámetros de BSM a 15 C o el conjunto de Henze a 20 C, corregidos por la ley de temperatura de BSM), o de ASM2d (Henze et al. 2000, STR 9), con eliminación biológica de fósforo y la precipitación de fosfato sobre hidróxido metálico. El bloque construye la estequiometría de ASM2d a partir de la continuidad de COD, N, P y carga, de modo que un rendimiento o un contenido calibrado mantiene cerrados los balances, y escribe las velocidades anóxicas de los organismos acumuladores de fósforo con el interruptor $K_{O}/(K_{O}+S_{O})$, que se mantiene finito en un tanque anaerobio. Los nitrificantes pueden ralentizarse por el fenol y el sulfuro de la entrada mediante términos de inhibición no competitiva ($K_{I}$ 7 mg/L para el fenol, de modo que 3 mg/L reducen la nitrificación en un 30 % como indica el BREF CWW, y 5 mg S/L para el sulfuro).

#### Clarificador

Con el clarificador incluido, el bloque incorpora el clarificador de diez capas de Takacs et al. (1991) tal como se usa en BSM1. La velocidad de sedimentación es


\[
v_{s}=\max\left[0,\min\left(v_{0}',\,v_{0}\left(e^{-r_{h}\left(X-X_{min}\right)}-e^{-r_{p}\left(X-X_{min}\right)}\right)\right)\right],\qquad X_{min}=f_{ns}X_{f}
\]


y las capas por encima de la alimentación transportan el flujo de clarificación solo mientras la capa inferior contiene menos que el umbral $X_{t}$. El bloque suaviza este cambio en 2 g/m3 y el mínimo de dos flujos en 0.05 g/(m$^{2}$ d), lo que no cambia una capa alejada del umbral y evita que las iteraciones de Newton oscilen. Las fracciones particuladas del flujo inferior y del efluente mantienen las proporciones de la alimentación, como en BSM1. La otra opción es un clarificador ideal con fracciones fijadas de solubles, particulados y purga.

#### Aireación, energía y emisiones

El flujo de aire se deduce del oxígeno transferido, la eficiencia estándar de transferencia de oxígeno por metro de sumergencia, $\alpha$, $\beta$, el factor de ensuciamiento y la temperatura, y la potencia del soplador se deduce de la compresión adiabática hasta la sumergencia más la pérdida del difusor,


\[
P=\frac{\dot m_{air}RT_{1}}{0.283\,M_{air}\,\eta}\left[\left(\frac{p_{2}}{p_{1}}\right)^{0.283}-1\right].
\]


El puerto de potencia lleva la potencia del soplador más la energía de bombeo de BSM. El bloque también da las energías de aireación y de bombeo de BSM, el índice de calidad del efluente, la edad del lodo, la relación F/M y la producción de lodos, y estima los gases de efecto invernadero con los factores Tier 1 del IPCC 2019, que el usuario puede reemplazar:


\[
\dot m_{N_{2}O}=EF\cdot\frac{44}{28}\,N_{in},\qquad\dot m_{CH_{4}}=MCF\cdot B_{o}\left(\mathrm{COD}_{in}-\mathrm{COD}_{sludge}\right)
\]


con $EF=0.016$ kg $\ce{N2O}$-N/kg N, $MCF=0.03$ para una planta aerobia centralizada y $B_{o}=0.25$ kg $\ce{CH4}$/kg COD.

#### Solución

El estado estacionario se obtiene mediante una continuación pseudotransitoria: pasos de Euler implícito con un paso de tiempo creciente, cada uno resuelto por Newton con un jacobiano por diferencias finitas, y una resolución final por Newton de las ecuaciones estacionarias. Los pasos siguen el arranque de la planta, de modo que la solución permanece en la rama con biomasa. Si una biomasa se lava por el camino, el bloque la repone cuando una semilla de ella crecería en la solución. El bloque guarda su último estado en el archivo, de modo que una resolución posterior parte de él.

