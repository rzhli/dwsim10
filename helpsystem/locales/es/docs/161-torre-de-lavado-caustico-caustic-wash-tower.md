# Torre de lavado cáustico (*Caustic Wash Tower*)

#### Modelo

El gas entra por debajo de la etapa inferior y el cáustico por encima de la etapa superior. En cada etapa $j$, el CO<sub>2</sub> del gas se acerca a la presión de CO<sub>2</sub> sobre el líquido de esa etapa según la eficiencia de Murphree $E$, en la relación molar de CO<sub>2</sub> al gas inerte:


\[
Y_j = Y_{j+1} + E\left(Y^*_j - Y_{j+1}\right)
\]


Las incógnitas son el carbono del líquido que sale de cada etapa. El bloque ejecuta unas pocas sustituciones amortiguadas y después Newton con un jacobiano por diferencias finitas. La sustitución sola oscila una vez que el cáustico se agota.

**Especiación:** $Y^*_j$ proviene de la especiación de Na<sup>+</sup>, H<sup>+</sup>, OH<sup>-</sup>, $\ce{CO3^{2-}}$, $\ce{HCO3^-}$ y CO<sub>2</sub> disuelto en el agua de la etapa. El balance de cargas


\[
m_{Na} + m_H = m_{OH} + m_{HCO3} + 2m_{CO3}
\]


se resuelve en $\log a_H$, con el balance de carbono y los equilibrios


\[
K_w = \frac{a_Ha_{OH}}{a_w},\quad K_1 = \frac{a_Ha_{HCO3}}{a_{CO2}a_w},\quad
K_2 = \frac{a_Ha_{CO3}}{a_{HCO3}},\quad K_H = \frac{m_{CO2}}{P_{CO2}}
\]


Las constantes son las expresiones analíticas de la base de datos PHREEQC del USGS (phreeqc.dat), que para el sistema carbonato son las de Plummer y Busenberg \[6\]. A 25 °C dan $\log K_w=-14.00$, $\log K_1=-6.352$, $\log K_2=-10.329$ y $\log K_H=-1.468$. Los coeficientes de actividad de los iones y la actividad del agua provienen del modelo UNIQUAC extendido (*Extended UNIQUAC*) del paquete de electrolitos de Plus, con los parámetros de Thomsen \[7\] de su base de datos. El CO<sub>2</sub> disuelto toma un coeficiente de actividad de 1.

**Corrientes:** Las corrientes llevan los compuestos aparentes Sodium Hydroxide, Sodium Carbonate y Sodium Bicarbonate, con CO<sub>2</sub> disuelto y agua; Peng-Robinson mantiene las sales en el líquido. Si no hay un compuesto Sodium Bicarbonate, el bloque escribe cada 2 mol de bicarbonato como 1 mol de carbonato con CO<sub>2</sub> y agua. El gas lavado sale saturado sobre la etapa superior. Los otros compuestos del gas no se disuelven. Ambas salidas salen a una misma temperatura, dada por el balance de energía con el calor de reacción, y las etapas operan a esa temperatura.

**Resultados:** El bloque informa el CO<sub>2</sub> de entrada y de salida (ppm molar y másico), el NaOH alimentado y consumido, el NaOH sobre los 2 mol estequiométricos por mol de CO<sub>2</sub>, el NaOH libre, el carbonato y el bicarbonato del cáustico agotado, el pH de las etapas superior e inferior, el CO<sub>2</sub> en equilibrio con la etapa superior, el calor de reacción, el agua que toma el gas, y el diámetro de la torre (factor de capacidad) y su altura.

#### Por qué un bloque

El paquete UNIQUAC extendido (*Extended UNIQUAC*) de Plus no puede llevar el gas de una planta de etileno verde a través de una columna de absorción de DWSIM, por dos razones. Su tabla de Henry no incluye el etileno, por lo que el paquete trataría el etileno como una especie neutra disuelta. Con el etileno registrado, el flash del etileno crudo (99.8 % de etileno, 30 kg/h de agua, 21.8 bar) no converge. El bloque mantiene el gas en el paquete del diagrama de flujo y usa el modelo de electrolitos solo para el líquido.

#### Comprobaciones

- Las cuatro constantes de equilibrio coinciden con los valores log_k de phreeqc.dat a 25 °C dentro de 0.006, y $K_2$ coincide con la expresión de \[6\] a 10, 40 y 80 °C.

- Una solución de NaHCO<sub>3</sub> de 0.01 mol/kg tiene un pH de 8.25, frente a $(pK_1+pK_2)/2=8.34$.

- La torre cáustica de Maia \[2\] (756 ppm de CO<sub>2</sub> a 21.8 bar, 5 etapas, 0.10 t/h de NaOH) da 1.84 ppm frente a 2.05 ppm, con la eficiencia de etapa del 70 % ajustada a ella. El NaOH es 3 veces la cantidad estequiométrica, y reacciona un tercio de él.

- Con menos sodio que CO<sub>2</sub>, el cáustico se agota en bicarbonato y el CO<sub>2</sub> pasa a través de la torre (233 ppm molar).

- El sodio, el carbono, la masa y la energía cierran en todos los casos.

