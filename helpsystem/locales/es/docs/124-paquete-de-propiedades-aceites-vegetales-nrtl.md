# Paquete de propiedades Aceites vegetales (NRTL)

#### Modelo {#modelo-4-.unnumbered}

El paquete es NRTL con un vapor ideal. Lleva tres pares ajustados:







| Par | Datos | Forma | Ajuste |
|:---|:---|:---|:---|
| n-hexano y triglicéridos | 24 puntos de burbuja de hexano y aceite de algodón \[8\] | atérmico, $\alpha$ = 0.10 | media 3.7 K |
| n-hexano y agua | solubilidades mutuas de IUPAC-NIST SDS-81 \[9\] | $A + BT + CT^{2}$, $\alpha$ = 0.2 | dentro de 16 % |
| agua y lípidos | agua en aceite de soja a 25 °C \[10\] | $A + BT + CT^{2}$, $\alpha$ = 0.2 | dentro de 5 % |



Los triglicéridos, los ácidos grasos libres y los componentes menores se mezclan idealmente entre sí, por lo que los volátiles del desodorizador siguen la ley de Raoult. Los pares que el paquete no fija toman la base de datos NRTL de DWSIM o su estimación UNIFAC. El par hexano y aceite es atérmico, porque los datos de punto de burbuja cambian la temperatura y la composición a la vez y no pueden separar sus efectos. Su $\alpha$ de 0.10 es el valor más pequeño para el que el agua disuelta en una miscela cae del valor del aceite al valor del hexano a medida que se agrega hexano. Un $\alpha$ menor ajusta mejor los puntos de burbuja, pero permite que el aceite tome agua sin límite con un pequeño porcentaje de hexano.

#### Propiedades del aceite {#propiedades-del-aceite-.unnumbered}

- **Densidad, capacidad calorífica y viscosidad:** los datos de aceite de soja de Garcia Rojas et al. \[11\], de 293 a 433 K. La viscosidad usa un ajuste de Vogel de sus puntos.

- **Calor de vaporización de los triglicéridos:** la pendiente de la curva de presión de vapor de ChemSep, porque ChemSep no da uno y la estimación de DWSIM da la mitad del valor medido para la triestearina a 25 °C.

- **Viscosidad de la miscela:** el promedio másico de $\ln\mu$ más un término de Grunberg-Nissan ajustado a la tabla de miscelas de Othmer y Agarwal \[12\].

#### Flash {#flash-.unnumbered}

Las mezclas de hexano, agua y aceite forman un vapor, una fase oleosa y una fase acuosa en la mayor parte de una planta de molienda, y los sólidos de la harina están junto a ellas. El paquete tiene su propio flash para ellas:

1.  Los sólidos de la harina y los productos químicos de refinación salen como una fase sólida pura.

2.  El fluido pasa por una sustitución sucesiva trifásica desde varios puntos de partida, incluidas las respuestas de los flashes trifásico y de agua inmiscible de DWSIM.

3.  Entre las respuestas que cierran los balances, el flash conserva aquellas en las que cada compuesto tiene la misma fugacidad en todas las fases y que pasan una prueba de estabilidad para las fases que no tienen. Gana la respuesta de menor energía de Gibbs.

Los flashes PH y PS ejecutan los lazos anidados de DWSIM alrededor de este flash PT.

#### Qué esperar {#qué-esperar-5-.unnumbered}







| Comprobación | Paquete | Referencia |
|:---|:--:|:--:|
| Puntos de burbuja de hexano y aceite a 310 mm Hg | media 3.7 K, máximo 10.2 K | Câmara et al. \[8\] |
| Heteroazeótropo de hexano y agua a 1 atm | 61.5 °C, 5.3 % en peso de agua | 61.6 °C, aproximadamente 5 % \[6\] |
| Agua en hexano a 25, 60 y 100 °C | dentro de 2 % | SDS-81 \[9\] |
| Densidad, capacidad calorífica y viscosidad del aceite de soja | dentro de 0.2, 1.6 y 2.6 % | Garcia Rojas et al. \[11\] |
| Densidad y viscosidad de la miscela | dentro de 2.1 y 14 % | Othmer y Agarwal \[12\] |
| Calor de vaporización de la triestearina, 298 y 539 K | dentro de 3.4 % | Verevkin y Nagrimanov \[13\] |



