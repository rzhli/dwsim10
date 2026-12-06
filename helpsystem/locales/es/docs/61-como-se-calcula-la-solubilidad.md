# Cómo se calcula la solubilidad

La fase sólida se toma como el soluto puro. En la saturación, la actividad del soluto en el líquido es igual a la relación entre las fugacidades del sólido puro y del líquido subenfriado puro, que proviene de los datos de fusión:



<a id="eq:solscreen_sle"></a>

\[
\ln\left(x_{1}\gamma_{1}\right)=-\frac{\Delta H_{fus}}{R\,T}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta C_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)\tag{1}
\]


donde $x_{1}$ es la fracción molar del soluto en la solución saturada, $\gamma_{1}$ su coeficiente de actividad, $T_{f}$ el punto de fusión, $\Delta H_{fus}$ la entalpía de fusión en el punto de fusión y $\Delta C_{p}$ la diferencia entre las capacidades caloríficas del líquido y del sólido en el punto de fusión. El último término se omite cuando el compuesto no tiene $\Delta C_{p}$.

Con un paquete de coeficientes de actividad, la herramienta toma $\gamma_{1}$ del modelo. Con una ecuación de estado, toma la relación entre el coeficiente de fugacidad del soluto en la mezcla y el del soluto líquido puro. Como $\gamma_{1}$ depende de la composición, la ecuación se resuelve para $x_{1}$: la herramienta recorre la composición desde la dilución infinita hacia arriba y conserva la raíz más baja, que es la solución saturada del lado del solvente incluso cuando el modelo predice dos fases líquidas.

Con $\gamma_{1}=1$, la ecuación da la solubilidad ideal, que es la misma en todos los solventes. La herramienta la muestra junto a las curvas, en base de fracción molar, como referencia.

