# Extractor por percolación (*Percolation Extractor*)

Las hojuelas entran por el extremo de la miscela y el solvente por el otro extremo, y se encuentran en contracorriente en una cascada de etapas ideales (Earle \[14\]). En cada etapa, la solución retenida por los sólidos tiene el contenido de aceite de la miscela que drena de ellos, y los sólidos retienen la misma masa de solución por kg de sólidos libres de aceite y de solvente en todas las etapas. Por eso, las etapas de lavado siguen la ecuación de Kremser, y el número de etapas puede ser fraccionario.

#### Datos de entrada {#datos-de-entrada-1-.unnumbered}

- **Especificación (*Specification*):** el número de etapas ideales, la recuperación de aceite o el aceite residual en la harina (aceite sobre aceite y sólidos una vez eliminado el solvente). Para las dos últimas, el bloque encuentra el número de etapas.

- **Solución retenida por los sólidos:** 0.5 kg/kg por defecto; 0.45 a 0.65 en plantas.

- **Tiempo de residencia, densidad aparente del lecho y profundidad del lecho**, para el volumen del lecho y el diámetro de un extractor rotativo.

#### Resultados {#resultados-21-.unnumbered}

El bloque informa el aceite en la miscela completa, la recuperación de aceite, el aceite y el solvente en el lex, el aceite residual en la harina, la relación solvente/hojuelas, las etapas ideales, el factor de agotamiento, la temperatura de salida, el volumen del lecho y el diámetro. Las notas indican el aceite en la miscela de cada etapa. El bloque advierte cuando la relación solvente/hojuelas está fuera del intervalo de 0.6 a 1.5, porque los extractores industriales operan entre 0.8 y 1.0.

Para el extractor de una planta de 125 t/h descrita por Potrich \[15\], el bloque da una miscela de 75.68 t/h con 32.96 % de aceite (75.76 t/h y 32.93 % en la tesis) y un lex con 31.98 % de hexano y 0.540 % de aceite (31.90 % y 0.54 %). La planta funciona como 4.15 etapas ideales.

