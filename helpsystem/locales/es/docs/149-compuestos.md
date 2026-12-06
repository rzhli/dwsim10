# Compuestos

La planta toma la sacarosa, la glucosa y la fructosa de FoodProp, y el agua, el etanol, el metanol, el acetaldehído, el acetato de etilo, el hexanal, el octanal y el decanal de ChemSep. Los compuestos que las bases de datos no tienen están en la carpeta de compuestos adicionales, con la etiqueta *Orange*:







| Compuesto | Fórmula | Tipo | Presión de vapor |
|:---|:---|:---|:---|
| d-Limonene | $\ce{C10H16}$ | líquido | Stejfa et al. y Clara et al. \[1, 2\] |
| alpha-Pinene | $\ce{C10H16}$ | líquido | Antoine del NIST WebBook |
| Myrcene | $\ce{C10H16}$ | líquido | Antoine del NIST WebBook |
| Valencene | $\ce{C15H24}$ | líquido | por verificar (punto de ebullición de Joback) |
| Linalool (aroma) | $\ce{C10H18O}$ | líquido | Zaitsau et al. y Clara et al. \[2, 3\] |
| Ethyl butyrate | $\ce{C6H12O2}$ | líquido | Antoine del NIST WebBook |
| Citric acid (juice) | $\ce{C6H8O7}$ | disuelto | no volátil |
| Orange Juice Non-Sugars | por 100 g | disuelto | no volátil |
| Orange Pulp Solids | $\ce{C6H10O5}$ | sólido | no volátil |



- **Líquidos del aceite y del aroma:** cada uno es un registro de ChemSep de un compuesto similar (p-cimeno para los terpenos, 1-decanol para el linalool, acetato de n-butilo para el butirato de etilo) en el que se reemplazaron la identidad, la presión de vapor, las constantes críticas, el calor de vaporización, la densidad y la entalpía de formación. La presión de vapor es la ecuación 101 de DIPPR ajustada a los datos de cada fuente, con un rms dentro del 3 %. FoodProp ya tiene Limonene, Linalool y Beta-myrcene sin constantes de presión de vapor, por lo que estos compuestos usan otros nombres.

- **Ácido cítrico:** la entalpía de formación del sólido ($-$<!-- -->1543.8 kJ/mol), su capacidad calorífica (226.51 J/(mol K) a 300 K) y su densidad (1665 kg/m$^3$) provienen del NIST WebBook y del CRC Handbook.

- **No azúcares del jugo:** los sólidos solubles que no son azúcares ni ácido cítrico, los aminoácidos y los minerales, agrupados por 100 g en la proporción de la proteína y la ceniza del jugo de naranja crudo (USDA).

- **Sólidos de la pulpa:** las paredes celulares de la pulpa, del bagazo y de la cáscara, como unidades de anhidroglucosa con las propiedades de la fibra de Choi y Okos \[4\]. Siempre son sólidos y no cuentan en el Brix.

