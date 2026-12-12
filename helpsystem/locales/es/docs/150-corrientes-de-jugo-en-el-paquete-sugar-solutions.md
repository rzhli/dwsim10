# Corrientes de jugo en el paquete Sugar Solutions

El jugo de naranja no necesita un paquete propio. El paquete Sugar Solutions reconoce los compuestos del jugo por sus funciones:







| Función | Compuestos | Tratamiento |
|:---|:---|:---|
| Ácido cítrico | Citric acid (juice) | sólido disuelto, término de Margules con el agua |
| No azúcares del jugo | Orange Juice Non-Sugars | sólido disuelto, término de Margules con el agua |
| Sólidos insolubles | Orange Pulp Solids | siempre sólido, fuera del modelo del líquido |
| Aroma | metanol, acetaldehído, los ésteres, los aldehídos, el linalool y los terpenos, cuando el compuesto tiene una presión de vapor | soluto de Henry en el agua del jugo |



El agua, los azúcares y el etanol conservan sus funciones, y el etanol conserva su NRTL con el agua, por lo que los casos de caña y de maíz no cambian. El ácido cítrico y los no azúcares cuentan en el Brix.

**Ácido cítrico:** una constante de Margules con el agua, $g/RT = x_w x_c A (x_w + x_c)$ con $A = -3.9624$, ajustada a la actividad del agua en los 28 puntos de congelación de Apelblat y Manzurola \[5\] de 0.05 a 4.5 mol/kg. La actividad del agua se desvía 0.0013 en promedio y 0.0034 como máximo.

**No azúcares del jugo:** un jugo se escribe con los azúcares y el ácido del concentrado de Valencia de Florida de Chen et al. \[6\] como el 94 % de sus sólidos solubles y un 6 % de no azúcares. Su constante, $A = -0.5587$, está ajustada a la elevación del punto de ebullición del jugo de naranja de Moresi y Spinosi \[7\] de 40 a 65 Brix:







| Brix | Paquete | Moresi y Spinosi \[7\] | Curva de congelación de Chen \[6\] |
|:----:|:-------:|:----------------------:|:----------------------------------:|
|  12  | 0.27 °C |        0.37 °C         |              0.30 °C               |
|  40  | 1.51 °C |        1.79 °C         |              1.56 °C               |
|  60  | 4.01 °C |        4.07 °C         |              3.68 °C               |
|  65  | 5.21 °C |        4.90 °C         |              4.61 °C               |



**Compuestos del aroma:** los compuestos del aroma y el solvente acuoso $S$ (el agua y todos los sólidos disueltos) forman un único término de energía de Gibbs de exceso,


\[
\frac{G^E}{RT} = \sum_a A_a(T)\, x_a x_S,\qquad
A_a(T) = \ln H_{px,a}(T) - \ln p^*_a(T),
\]


con $H_{px}$ la constante de Henry en base de fracción molar y $p^*$ la presión de vapor del compuesto. A dilución infinita en agua, la presión parcial del compuesto es $x_a H_{px,a}$, cualquiera que sea su propia presión de vapor. En una fase oleosa ($x_S$ cercano a cero), los compuestos del aroma se mezclan idealmente y rechazan el agua, por lo que el d-limoneno y el agua se separan en dos líquidos. Las constantes de Henry del metanol, del acetato de etilo y del butirato de etilo son ajustes a coeficientes de actividad a dilución infinita medidos \[8, 9\]; las demás siguen la ecuación de van ’t Hoff a partir de los valores recomendados de Sander \[10\].

Por encima de 330 K, las constantes de Henry extrapolan su pendiente a 298 K, lo que sobreestima la volatilidad de los alcoholes en el primer efecto de un evaporador entre un 27 y un 51 %. Los bloques lo indican en sus notas.

Cuando una corriente lleva compuestos de jugo de naranja, el paquete escribe las propiedades de corriente *Orange: ...* después de cada cálculo (el Brix del suero, la acidez, la relación Brix/ácido, los sólidos insolubles, el aceite recuperable, el etanol y el flujo de sólidos solubles), para que los ajustes, las especificaciones y la hoja de cálculo puedan leerlas.

