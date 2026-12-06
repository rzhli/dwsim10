# Paquete de propiedades Ácido sulfúrico (H2O-H2SO4-SO3)

#### Compuestos y modelo {#compuestos-y-modelo-.unnumbered}

El diagrama de flujo contiene tres compuestos aparentes: agua, ácido sulfúrico y trióxido de azufre. Un líquido puede escribirse como $\ce{H2SO4}$ y agua o como agua y $\ce{SO3}$, porque el paquete lee solo sus unidades de $\ce{H2O}$ y $\ce{SO3}$. Dentro del líquido, un modelo NRTL químico especia el ácido en ocho especies verdaderas: $\ce{H2O}$, $\ce{H2SO4}$, $\ce{H3O+}$, $\ce{HSO4-}$, $\ce{SO4^2-}$, $\ce{H5O2+}$, $\ce{SO3}$ y $\ce{H2S2O7}$, la última para el óleum. Las constantes de equilibrio y los parámetros NRTL se regresaron con datos abiertos: las actividades de Zeleznik \[1\], las presiones parciales de Gmitro y Vermeulen \[2\], los puntos de ebullición de Li et al. \[3\], los calores de dilución de NBS \[4\] y las presiones de vapor del óleum de un boletín de producto \[5\]. Por debajo de 5 mol/kg (aproximadamente 33 % en peso), la energía de Gibbs de mezcla se une suavemente al modelo de Pitzer de Sippola \[6\], que lleva el término electrostático de largo alcance que necesita el ácido diluido.

#### Vapor {#vapor-.unnumbered}

El vapor es un gas ideal en el que $\ce{H2SO4 <=> H2O + SO3}$ está en equilibrio, con la constante de Gmitro y Vermeulen \[2\]. Por eso, una corriente que solo tiene agua y $\ce{H2SO4}$ pone $\ce{SO3}$ en su vapor, como lo hace el ácido fuerte. El paquete tiene su propio flash, que busca la concentración del líquido y cierra los balances de las unidades de $\ce{H2O}$ y $\ce{SO3}$. Después escribe el vapor con los compuestos de la alimentación, para que cada compuesto quede balanceado.

#### Entalpía {#entalpía-.unnumbered}

La entalpía del líquido es la de sus líquidos puros (agua y ácido al 100 % de JANAF \[7\], $\ce{SO3}$ líquido de NBS \[4\]) más la entalpía de mezcla del modelo. La entalpía del vapor es la entalpía de formación del gas reaccionado más su calor de gas ideal. Después, ambas se llevan a la referencia de gas ideal de DWSIM, por lo que los calores de absorción y dilución aparecen en cada bloque que usa el paquete. Por ejemplo, $\ce{SO3(g) + H2O(l) -> H2SO4(l)}$ libera 132.39 kJ/mol, como dan NBS y JANAF.

#### Otras propiedades {#otras-propiedades-.unnumbered}

- **Densidad:** las tablas de Domke para el ácido y de Knietsch para el óleum.

- **Capacidad calorífica:** la derivada de la entalpía.

- **Viscosidad y conductividad térmica:** los métodos base de DWSIM, que no están ajustados a datos de ácido.

- **Otros compuestos:** $\ce{N2}$, $\ce{O2}$, $\ce{SO2}$ y el resto siguen el gas ideal en el vapor, y la ley de Henry o su presión de vapor en el líquido.

#### Qué esperar {#qué-esperar-4-.unnumbered}







| Comprobación | Paquete | Referencia |
|:---|:--:|:--:|
| Azeótropo a 1 atm | 98.5 % en peso, 322 °C | Gmitro y Vermeulen \[2\] |
| Puntos de ebullición, 8.9 y 28.2 % en peso | dentro de 0.4 K | Li et al. \[3\] |
| Calor de disolución a 25 °C, n = 1, 10, 1000 | $-$<!-- -->29.2, $-$<!-- -->66.9, $-$<!-- -->77.8 kJ/mol | $-$<!-- -->27.8, $-$<!-- -->66.5, $-$<!-- -->78.4 \[4\] |
| $\ce{SO3(g) + H2O(l)}$ a 25 °C | $-$<!-- -->132.39 kJ/mol | $-$<!-- -->132.4 \[4, 7\] |
| Capacidad calorífica del ácido al 96 % a 60 °C | 1.544 J/(g K) | 1.523 (Savarizky) |
| Aire con 3 % de agua sobre ácido al 96 % a 40 °C | 1.9 mg $\ce{H2O}$/Nm<sup>3</sup> | menos de 50 \[8\] |
| Óleum al 65 % a 30 °C | 199 mm Hg | 186.5 (Miles et al.) \[5\] |
| Óleum al 20 % a 1 atm | hierve a 144 °C | 142 °C \[5\] |



Entre 88 y 96 % en peso y por debajo de 75 °C, la presión del agua queda entre 1.1 y 1.5 veces por encima de la de Zeleznik, porque las fuentes discrepan allí y el modelo sigue el lado del azeótropo. Los datos del óleum se leyeron de gráficos, por lo que las presiones del óleum tienen una precisión de aproximadamente 20 %.

