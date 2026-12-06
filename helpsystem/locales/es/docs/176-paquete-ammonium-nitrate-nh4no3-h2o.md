# Paquete Ammonium Nitrate (NH4NO3-H2O)

#### Líquido

El agua y el nitrato de amonio (AN) forman un solo líquido desde la solución diluida hasta el fundido seco, con los líquidos puros como referencias; por debajo de su punto de fusión el fundido está subenfriado. Un NRTL molecular erraba las actividades del agua en un 5 a 10 %, porque la solución diluida reduce la actividad del agua como una sal que da dos iones, mientras que el fundido se comporta como un líquido molecular. Por lo tanto, el paquete especia la sal en iones libres y pares iónicos,


\[
\ce{NH4+ + NO3- <=> NH4NO3}^{\circ},\qquad
K = \frac{x_{pair}}{x_+x_-} = \exp\left(K_A + \frac{K_B}{T}\right)
\]


con $K_A = 1.8867$ y $K_B = -0.13247$ K. Para $n$ mol de AN en $n_w$ mol de agua, la fracción disociada $\alpha$ resuelve


\[
(K+1)\,n\,\alpha^2 + n_w\alpha - (n_w + n) = 0
\]


Los iones libres, los pares y el agua se mezclan idealmente, y el fundido puro con su propio apareamiento es la referencia del AN, de modo que $\ln a_{AN} = 2\ln(x_{ion}/x_{ion}^0)$. Una serie de Redlich-Kister de cuatro términos en las fracciones molares de fórmula agrega el exceso:


\[
\frac{g^E}{RT} = x_1x_2\sum_{k=0}^{3}\left(A_k + \frac{B_k}{T}\right)(x_1-x_2)^k
\]


Su entalpía de exceso no depende de la temperatura, por lo que la capacidad calorífica de las soluciones es la ideal. Un NRTL con términos de temperatura daba a las soluciones de 60 a 90 % 4 J/(g K) a 150 °C, y por esa razón el exceso tiene esta forma.

#### Cristal y fundido

El cristal es el cristal de NBS 1982 ($-365.56$ kJ/mol, 151.08 J/(mol K), $c_p$ 139.3 J/(mol K)) con las transiciones de Kiiski \[13\] en el calentamiento, cada una repartida en 1 K para que un flash PH pueda detenerse dentro de una transición:







| Transición  | T (°C) | Calor (J/mol) |
|:------------|:-------|:--------------|
| IV a III    | 32.3   | 1473          |
| III a II    | 84.2   | 1241          |
| II a I      | 125.2  | 4210          |
| I a fundido | 169.6  | 5899          |



La capacidad calorífica del fundido, 146.7 J/(mol K), proviene del ajuste. El líquido está saturado cuando $\ln a_{AN} = -(G_l - G_s)/RT$, y entonces el flash cristaliza AN hasta que el líquido está saturado. La caliza y los demás compuestos sólidos permanecen sólidos, de modo que una mezcla de nitrato de amonio cálcico conserva su carga inerte.

#### Vapor

**Nitrato de amonio:** El NH<sub>4</sub>NO<sub>3</sub> sale del líquido por su disociación, $\ce{NH4NO3(l) <=> NH3(g) + HNO3(g)}$, con $K$ obtenida de los gases de NBS 1982 y del fundido. El vapor transporta el par como el compuesto AN. El amoníaco libre en el líquido reduce la presión del HNO<sub>3</sub>, ya que $p_{HNO3}(p_{HNO3} + p_{NH3}) = K a_{AN}$.

**Amoníaco:** El NH<sub>3</sub> libre sigue la ley de Henry (Sander, 2015) cuando está diluido y su presión de vapor cuando está puro, con


\[
\ln\gamma_{NH3} = \ln\frac{H}{P^{sat}}\,(1-x_{NH3})^2
\]


entre ambos extremos, de modo que una alimentación de amoníaco permanece como gas o como líquido igual que el amoníaco puro. Solo con la ley de Henry, la alimentación de amoníaco gaseoso de un neutralizador resultaba líquida y el lazo de US 4,645,656 operaba 12 K más frío.

**Ácido nítrico:** El HNO<sub>3</sub> no se vaporiza en este paquete. Diluye el líquido idealmente y lleva el calor de dilución de NBS 1982 del HNO<sub>3</sub> en $n$ H<sub>2</sub>O.

#### Regresión y verificaciones







| Datos | Puntos | Desviación |
|:---|:---|:---|
| actividades isopiésticas del agua a 25 °C | 53 | rms 0.5 % |
| Campbell et al. (1956), 40, 60, 70 y 80 % | 29 | dentro de 1.8 % |
| Campbell et al. (1956), 90 % | 7 | de 9 a 10 % por debajo |
| Othmer y Frohlich (1960) | 35 | rms 2.5 % |
| Estados de ebullición de US 4,645,656, 76.9 a 98 % | 4 | dentro de 1.5 K |
| Solubilidad de Linke (1965), 0 a 160 °C | 32 | dentro de 0.7 % hasta 70 °C, de 1.0 a 1.4 % demasiado soluble de 80 a 130 °C |
| Calores de solución de NBS 1982, 3 a 20 H<sub>2</sub>O | 12 | dentro de 0.42 kJ/mol |



La serie de Campbell al 90 % y el estado de la patente de 94.1 % a 121 °C no concuerdan entre sí, y el ajuste conserva los estados de la patente, porque provienen de una planta.

- **Estados de ebullición:** El neutralizador del BREF al 76 % y 180 °C hierve a 4.22 bar (BREF 4 bar), y la solución al 73.5 % a 169.5 °C hierve a 3.55 bar (BREF 3.5 bar).

- **Calores de reacción:** El NH<sub>3</sub>(g) y el HNO<sub>3</sub>(l) hasta el cristal dan -145.56 kJ/mol (NBS -145.35), y con ácido al 54 % hasta la solución dan -104.52 kJ/mol (US 4,645,656: unos 104 MJ/kmol).

- **Cristalización:** Las temperaturas de cristalización son 117.7, 133.2, 157.2 y 167.1 °C para AN al 95, 97, 99 y 99.8 %, frente a 126, 141, 157 y 168 °C de Linke y Kiiski.

- **Del fundido a las perlas:** Desde un fundido a 175 °C hasta el sólido a 30 °C, el AN libera 408 kJ/kg (unos 420 kJ/kg estimados a partir de la capacidad calorífica del sólido).

- **Disociación:** El fundido puro tiene 99, 161 y 402 Pa de cada gas a 170, 180 y 200 °C. Sobre AN al 97 % a 160 °C el vapor lleva 1284 ppm (mol) de AN, y un 0.1 % de NH<sub>3</sub> libre lo reduce a 9 ppm.

