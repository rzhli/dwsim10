# Juice streams in the Sugar Solutions package

Orange juice doesn’t need a package of its own. The Sugar Solutions package recognizes the juice compounds by their roles:







| Role | Compounds | Treatment |
|:---|:---|:---|
| Citric acid | Citric acid (juice) | dissolved solid, Margules term with water |
| Juice non-sugars | Orange Juice Non-Sugars | dissolved solid, Margules term with water |
| Insoluble solids | Orange Pulp Solids | always solid, outside the liquid model |
| Aroma | methanol, acetaldehyde, the esters, the aldehydes, linalool and the terpenes, when the compound has a vapour pressure | Henry solute in the juice water |



Water, the sugars and ethanol keep their roles, and ethanol keeps its NRTL with water, so the cane and corn cases don’t change. Citric acid and the non-sugars count in the Brix.

**Citric acid:** one Margules constant with water, $g/RT = x_w x_c A (x_w + x_c)$ with $A = -3.9624$, fitted to the water activity at the 28 freezing points of Apelblat and Manzurola \[5\] from 0.05 to 4.5 mol/kg. The water activity deviates by 0.0013 on average and 0.0034 at most.

**Juice non-sugars:** a juice is written with the sugars and the acid of the Florida Valencia concentrate of Chen et al. \[6\] as 94 % of its soluble solids and 6 % of non-sugars. Their constant, $A = -0.5587$, is fitted to the boiling point rise of orange juice of Moresi and Spinosi \[7\] from 40 to 65 Brix:







| Brix | Package | Moresi and Spinosi \[7\] | Chen freezing curve \[6\] |
|:----:|:-------:|:------------------------:|:-------------------------:|
|  12  | 0.27 °C |         0.37 °C          |          0.30 °C          |
|  40  | 1.51 °C |         1.79 °C          |          1.56 °C          |
|  60  | 4.01 °C |         4.07 °C          |          3.68 °C          |
|  65  | 5.21 °C |         4.90 °C          |          4.61 °C          |



**Aroma compounds:** the aroma compounds and the aqueous solvent $S$ (water and every dissolved solid) form one excess Gibbs energy term,


\[
\frac{G^E}{RT} = \sum_a A_a(T)\, x_a x_S,\qquad
A_a(T) = \ln H_{px,a}(T) - \ln p^*_a(T),
\]


with $H_{px}$ the Henry constant on the mole fraction basis and $p^*$ the vapour pressure of the compound. At infinite dilution in water, the partial pressure of the compound is $x_a H_{px,a}$, whatever its own vapour pressure. In an oil phase ($x_S$ near zero) the aroma compounds mix ideally and reject the water, so d-limonene and water split into two liquids. The Henry constants of methanol, ethyl acetate and ethyl butyrate are fits to measured infinite dilution activity coefficients \[8, 9\]; the others follow van ’t Hoff from the recommended values of Sander \[10\].

Above 330 K the Henry constants extrapolate their slope at 298 K, which overstates the volatility of the alcohols at the first effect of an evaporator by 27 to 51 %. The blocks say so in their notes.

When a stream carries orange juice compounds, the package writes the stream properties *Orange: ...* after each calculation (the Brix of the serum, the acidity, the Brix/acid ratio, the insoluble solids, the recoverable oil, the ethanol and the soluble solids flow), so that adjusts, specifications and the spreadsheet can read them.

