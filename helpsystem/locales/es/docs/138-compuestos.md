# Compuestos

La planta toma la glucosa y la maltosa de FoodProp, el agua, el etanol, el $\ce{CO2}$, el glicerol y el ácido acético de ChemSep, el ácido L-láctico de FoodProp, la fibra como los compuestos adicionales *Cellulose* y *Xylan*, la levadura como *Biomass_Yeast*, y el aceite de maíz como trilinoleína y trioleína. Los compuestos que las bases de datos no tienen están en la carpeta de compuestos adicionales, con la etiqueta *Corn*:







| Compuesto | Fórmula | Tipo | Entalpía de formación |
|:---|:---|:---|:---|
| Corn Starch | $\ce{C6H10O5}$ (unidad de anhidroglucosa) | sólido | anclada en la glucosa \[1\] |
| Corn Protein | por 100 g, 16.0 % de N | sólido | combustión del gluten \[2\] |
| Corn Ash | $\ce{K2O}$ | sólido | NBS 1982 |
| Corn Dextrins (DP10) | $\ce{C60H102O51}$ | disuelto | anclada en la glucosa \[1\] |
| Maltotriose (DP3) | $\ce{C18H32O16}$ | disuelto | anclada en la glucosa \[1\] |
| Succinic acid | $\ce{C4H6O4}$ | disuelto | NIST WebBook |



- **Entalpías de los carbohidratos:** las entalpías de formación del almidón, las dextrinas y la maltotriosa están ancladas en la glucosa cristalina ($-$<!-- -->1271.1 kJ/mol) y en los calores calorimétricos de hidrólisis de Goldberg y Tewari \[1\], $-$<!-- -->4.31 kJ/mol por enlace glucosídico. Si la entalpía del almidón viniera de su calor de combustión, la hidrólisis liberaría $-$<!-- -->43.8 kJ/mol, diez veces el calor medido. El almidón anclado todavía se quema con 17.33 kJ/g, 1.4 % por debajo del valor de Domalski \[2\].

- **Azúcares de las bases de datos:** la glucosa y la maltosa de las bases de datos llevan entalpías de formación que no son las de los sólidos ($-$<!-- -->1035.0 kJ/mol para la glucosa), por lo que los bloques de maíz calculan sus calores de reacción a partir de los valores anclados a 25 °C y de los avances de reacción.

- **Dextrinas:** las dextrinas agrupadas son una cadena lineal de 10 unidades de glucosa con un DE de 10.99. Con 1 % de glucosa, 4 % de maltosa y 6 % de maltotriosa, dan un licuado de DE 15.

- **Maltotriosa:** el registro de FoodProp llamado Maltotriose es una maltotriosa permetilada ($\ce{C29H54O16}$), por lo que el compuesto de maíz tiene su propio nombre, Maltotriose (DP3).

- **Sólidos:** el almidón, la proteína y la ceniza toman la capacidad calorífica y la densidad de los componentes carbohidrato, proteína y ceniza de Choi y Okos \[3\]. El almidón nativo y el gelatinizado no se distinguen, porque las fuentes abiertas no dan un calor de gelatinización.

