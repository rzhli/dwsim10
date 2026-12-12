# Stripper de urea

El efluente del reactor entra por la parte superior y el gas de stripping (CO<sub>2</sub>) por el fondo de etapas de equilibrio en contracorriente (8 de forma predeterminada). El bloque toma los valores K de cada etapa del paquete y resuelve las etapas por uno de dos métodos:

- **Suma de caudales (*Sum-rates*):** el método de Burningham y Otto \[7\] para el stripper de alta presión, cuyas etapas llevan mucho gas y componentes con un amplio rango de ebullición;

- **Punto de burbuja (*Bubble point*):** el método de Wang y Henke \[8\] para una columna diluida con un rango de ebullición estrecho, como el desorbedor de condensado de proceso.

El calor proviene del caudal de vapor por tonelada de urea y de la presión del vapor, o de una corriente de energía. El calor puede repartirse por igual entre las etapas, aplicarse en la etapa del fondo, o repartirse según la diferencia de temperatura con el vapor: en ese caso una etapa recibe su parte completa mientras está 10 K o más por debajo del vapor, y menos a medida que se acerca a la temperatura del vapor, como en una película descendente. El área de los tubos proviene de la carga térmica, de un coeficiente global y de la diferencia de temperatura con el vapor.

**Verificación:** En el stripper de US 4,321,410 con 0.72 t de vapor por t de urea, la solución despojada conserva 7.2 t/d de NH<sub>3</sub> y 8.7 t/d de CO<sub>2</sub> frente a 11.5 y 7.5 t/d, y el fondo opera a 209 °C frente a 190 °C. Las etapas de equilibrio despojan más NH<sub>3</sub> que la película descendente real.

