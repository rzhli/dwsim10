# Paquetes de propiedades de urea

Los dos paquetes toman amoníaco, dióxido de carbono, agua, urea y biuret como compuestos aparentes y especian internamente el líquido en $\ce{NH4+}$, $\ce{NH2COO-}$, $\ce{HCO3-}$ y las moléculas libres, de modo que una corriente nunca necesita un compuesto iónico ni de carbamato:


\[
\ce{2NH3 + CO2 <=> NH4+ + NH2COO-}\qquad
\ce{NH3 + CO2 + H2O <=> NH4+ + HCO3-}
\]


La formación del carbamato y el equilibrio del bicarbonato son rápidos y permanecen en equilibrio en cada flash. La deshidratación del carbamato a urea es lenta, por lo que solo el Reactor de urea (*Urea Reactor*) y el Stripper de urea (*Urea Stripper*) cambian la cantidad de urea. Los demás gases (N<sub>2</sub>, O<sub>2</sub>, H<sub>2</sub>, Ar, CH<sub>4</sub>) siguen la ley de Henry o su presión de vapor, y el vapor es SRK sin parámetros binarios.

Un solo modelo de líquido no puede cubrir las dos regiones de presión de una planta de urea. Cuando se reajustó solo a los datos de 5 a 30 bar, el modelo de síntesis mantuvo un 22 % rms en la presión, por lo que cada región tiene su propio paquete con la misma referencia de entalpía de gas ideal. Por lo tanto, las corrientes de los dos paquetes se mezclan sin un salto de entalpía.

#### Urea (Synthesis Loop)

El líquido es el UNIQUAC de electrolitos de Isla e Irazoqui \[1\] según la transcripción de Santos \[2\], con las constantes de equilibrio de Anderson, la fugacidad estándar del NH<sub>3</sub> y la constante de Henry del CO<sub>2</sub>. Tal como fue transcrito, el modelo da presiones de burbuja de 82 a 93 bar, mientras que Ramasamy \[3\] da de 136 a 160 bar. Por lo tanto, se ajustaron cinco desplazamientos constantes: $\ln K$ de la formación del carbamato +1.000, $\ln K$ de la deshidratación del carbamato -0.426, $\ln K$ de la formación del bicarbonato +2.508, $\ln f^0$ del NH<sub>3</sub> +0.501 y $\ln H$ del CO<sub>2</sub> -0.513. Los objetivos fueron la conversión y la presión de burbuja de los cinco puntos óptimos de la Tabla 6.2 de Ramasamy, la correlación de Inoue y un líquido de condensador de piscina (N/C 2.95, H/C 0.4, 36 % de conversión) que hierve cerca de 140 bar a 170 °C. Los desplazamientos no dependen de la temperatura, por lo que las entalpías de reacción siguen siendo las de las constantes de Anderson.







| Punto de la Tabla 6.2 \[3\] | Conversión | Tabla  | P de burbuja (bar) | Tabla |
|:----------------------------|:-----------|:-------|:-------------------|:------|
| W 0.0, L 2.91, 194.2 °C     | 74.4 %     | 77.3 % | 147.6              | 160.0 |
| W 0.2, L 3.04, 192.9 °C     | 71.3 %     | 72.6 % | 145.5              | 154.5 |
| W 0.4, L 3.06, 191.6 °C     | 67.4 %     | 67.8 % | 141.5              | 148.2 |
| W 0.6, L 3.08, 190.5 °C     | 63.8 %     | 63.5 % | 137.6              | 142.8 |
| W 0.8, L 3.10, 188.9 °C     | 60.4 %     | 59.6 % | 132.2              | 135.9 |



Las conversiones en la malla de Inoue quedan dentro de 1.8 puntos. Si 2 NH<sub>3</sub>(g) y CO<sub>2</sub>(g) forman urea(l) y agua(l) a 185 °C, el paquete da -112.5 kJ/mol frente a -110.5 kJ/mol de los datos de NIST y JANAF.

#### Urea (Recirculation and Finishing)

El líquido es el UNIQUAC extendido (*Extended UNIQUAC*) de Darde \[4\] tal como fue publicado, con el agua simétrica, los solutos con la convención racional asimétrica y el término de Debye-Hückel. Las constantes de equilibrio del agua, el amonio, el CO<sub>2</sub> y el bicarbonato provienen de la base de datos PHREEQC del USGS, la constante del carbamato proviene de los datos de formación de Darde para $\ce{NH2COO-}$ con NBS 1982, y las constantes de Henry del NH<sub>3</sub> y del CO<sub>2</sub> provienen de Rumpf y Maurer, según las cita Darde. La urea y el biuret toman el líquido puro como referencia y los parámetros de los pares del agua con NH<sub>3</sub>, CO<sub>2</sub> y los iones. El par urea-agua se ajustó a la solubilidad de la IUPAC de 0 a 100 °C y al fundido del evaporador final de US 5,273,623 (99.75 % a 138 °C y 0.03 bar).

Frente a los 45 líquidos de la Tabla 4.1 de Ramasamy (5.41 a 30 bar), que Darde no ajustó, el error medio de presión es de -2 % con un 38 % rms. Los líquidos con CO<sub>2</sub>/NH<sub>3</sub> hasta 0.45 quedan un 16 % por debajo, y los más ricos presentan más dispersión. En los evaporadores el líquido es principalmente urea y agua con un pequeño porcentaje de NH<sub>3</sub> y CO<sub>2</sub>, más cerca del rango diluido de los propios datos de Darde.

#### Lo que agregan ambos paquetes

**Entalpía:** La entalpía del líquido es la suma de las entalpías de estado estándar de las especies verdaderas más la entalpía de exceso del modelo de actividad. La urea y el biuret parten de sus cristales del NIST con los datos de fusión. Luego el paquete resta la entalpía de formación que DWSIM contiene para cada compuesto.

**Presión de vapor de la urea:** La urea de DWSIM hierve a 465 K, lo que enviaría el fundido al vapor. Los paquetes usan Clausius-Clapeyron con las entalpías de sublimación y fusión del NIST, ancladas en 34 Pa a 138 °C a partir de la urea que sale del evaporador de US 5,273,623. Ese vapor incluye arrastre, por lo que el punto de anclaje es un límite superior.

**Cristalización:** El flash precipita urea y biuret hasta que el líquido está saturado, con la entalpía de fusión del NIST (13.9 kJ/mol a 405.8 K). Si una solución al 80 % se enfría a 50 °C, deja un líquido de 66.96 % frente a 67.03 % (IUPAC).

**Flash:** Los paquetes tienen su propio flash: sustitución sucesiva con amortiguamiento adaptativo y la división de Rachford-Rice, una prueba del plano tangente de la alimentación como vapor y como líquido, el candidato con la menor energía de Gibbs, y luego la cristalización. Los flashes PH, PS, PV y TV buscan la temperatura o la presión alrededor de él.

**Densidad:** El líquido usa la mezcla ideal de volúmenes molares estimados, porque las fuentes abiertas no dan densidades de soluciones de urea; el vapor usa la compresibilidad de SRK.

