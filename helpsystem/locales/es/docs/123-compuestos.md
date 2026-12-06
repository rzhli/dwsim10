# Compuestos

El aceite se escribe como los cinco triglicéridos simples de la base de datos ChemSep (tripalmitina, triestearina, trioleína, trilinoleína y trilinolenina, esta última escrita *Trilenollenin*) y los cinco ácidos grasos libres correspondientes. El solvente es n-hexano. Los compuestos que las bases de datos no tienen están en la carpeta de compuestos adicionales, con la etiqueta *Soybean*:







| Compuesto | Fórmula | Fuente principal |
|:---|:---|:---|
| Soybean Protein | por 100 g, 16 % de N | Domalski \[1\]; Choi y Okos \[2\] |
| Soybean Soluble Sugars | $\ce{C12H22O11}$ | unidades de sacarosa; Choi y Okos \[2\] |
| Soybean Fibre | $\ce{C6H10O5}$ | unidades de celulosa; Choi y Okos \[2\] |
| Soybean Ash | $\ce{K2O}$ | minerales agrupados; Choi y Okos \[2\] |
| Squalene | $\ce{C30H50}$ | presión de vapor de Zafar y Chickos \[3\] |
| alpha-Tocopherol, gamma-Tocopherol | $\ce{C29H50O2}$, $\ce{C28H48O2}$ | puntos de ebullición de Damaceno et al. \[4\] |
| beta-Sitosterol | $\ce{C29H50O}$ | presión de vapor por analogía (por verificar) |
| Linoleic y Linolenic acid (Wilson-Chickos) | $\ce{C18H32O2}$, $\ce{C18H30O2}$ | presión de vapor de Wilson y Chickos \[5\] |
| Soybean Phosphatides | mezcla de PC, PE, PI y PA | lecitina de soja, AOCS \[6\] |
| Soybean Sodium Soaps | linoleato de sodio |  |
| Caustic Soda, Phosphoric Acid, Sodium Phosphate | $\ce{NaOH}$, $\ce{H3PO4}$, $\ce{Na3PO4}$ | NBS 1982 \[7\] |
| Bleaching Earth | $\ce{Al2Si4O10(OH)2}$ | bentonita activada con ácido |



- **Sólidos de la harina:** la proteína, los azúcares solubles, la fibra y la ceniza toman los polinomios de capacidad calorífica y densidad de Choi y Okos \[2\]. Siempre son sólidos y no reaccionan en la planta.

- **Ácidos grasos:** los ácidos linoleico y linolénico de ChemSep dan 2.40 y 2.26 veces la presión de vapor de Wilson y Chickos \[5\] a 250 °C, lo que importa en el desodorizador. Las dos copias Wilson-Chickos llevan la curva corregida, y todas las demás propiedades son las de ChemSep. Si un diagrama de flujo tiene ambas copias, el compositor de corrientes y los bloques usan la corregida.

- **Fosfátidos:** un ppm de fósforo equivale a 25.13 ppm de Soybean Phosphatides, frente al factor de aproximadamente 25 de AOCS \[6\]. Son un lípido no volátil.

- **Productos químicos de refinación:** el jabón, la soda cáustica, el ácido, el fosfato y la tierra de blanqueo siempre son sólidos, por lo que el flash los mantiene fuera del equilibrio de fases. La base de datos de electrolitos ya tiene *Sodium Hydroxide* y *Trisodium Phosphate*, por lo que estos archivos usan otros nombres.

- **Glicerol** proviene de ChemSep. El neutralizador y el blanqueador lo necesitan cuando saponifican o hidrolizan aceite.

