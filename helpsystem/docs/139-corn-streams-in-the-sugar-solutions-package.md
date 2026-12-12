# Corn streams in the Sugar Solutions package

Corn mash doesn’t need a package of its own. The Sugar Solutions package recognizes the corn compounds by their roles:







| Role | Compounds | Treatment |
|:---|:---|:---|
| Maltose, maltotriose, dextrins | Maltose, Maltotriose (DP3), Corn Dextrins (DP10) | dissolved solids, Margules term with water |
| Insoluble solids | every compound flagged as a solid (starch, protein, ash, cellulose, xylan) and the yeast cells | always solid, outside the liquid model |



Glucose, water and ethanol keep their roles, and glycerol and the organic acids stay in the NRTL part. The oligosaccharides count as dissolved solids for the density, heat capacity, viscosity, thermal conductivity and surface tension of the solution, as the cane impurities do, and they never crystallize.

**Water activity:** written as glucans in the groups of S-UNIFAC, the oligosaccharides came out too ideal, and a DP10 chain put the water activity above 1. So each one takes a Margules term with water, $g/RT = x_w x_s (A_{21} x_w + A_{12} x_s)$, with one constant $A_{12} = A_{21} = -4.4679$ fitted to the 25 maltose points of Jamehbozorg and Sadeghi \[4\] (298 to 308 K, up to 1.8 mol/kg). Maltotriose and the dextrins take 1.5 and 5 times the maltose constant, because the hydration of a chain grows with its length. The open sources don’t give water activities for these two, so they are to be checked.

**Yeast:** the yeast biomass compounds (CAS numbers that start with *BIO-*) are insoluble solids, so the yeast of a wine or a beer stays in the solid phase. The cane cases of the earlier versions give the same ethanol with this change.







| Check | Package | Reference |
|:---|:---|:---|
| Maltose water activity, mean and largest deviation | and 0.0013 | Jamehbozorg and Sadeghi \[4\] |
| Boiling point of a beer with 14 % ethanol and 4.3 % dissolved solids | K above water and ethanol |  |
| Density of 7 and 26 % dextrin solutions at 25 °C | within 3 % | thin stillage and syrup \[21\] |



When a stream carries corn compounds, the package writes the stream properties *Corn: ...* after each calculation (total and suspended solids, moisture, starch, crude protein and oil on a dry basis, ethanol in g/L and % by volume, glucose, glycerol and the dextrose equivalent), so that adjusts, specifications and the spreadsheet can read them. A cane flowsheet doesn’t get them.

