# Building a plant

The *Soybean crushing plant with an oil refinery* case of the Case Library processes 3000 t/d of beans into hipro meal and crude oil, and refines 330 t/d of the oil:

- the beans are dried, dehulled, conditioned and extracted with hexane;

- the lex goes through the Desolventizer-Toaster and the Meal Dryer-Cooler, and part of the hulls is blended back into the meal to hold 48 % protein;

- the miscella goes through a pre-evaporator heated by the DT vapour, a second evaporator and the oil stripper, and the hexane is condensed, decanted and recycled with a make-up;

- the crude oil is water-degummed, and part of it is neutralized, bleached and deodorized.







| Quantity | Case | Reference |
|:---|:--:|:--:|
| Crude oil, t/t of beans | 0.191 | 0.198 (NOPA \[23\]) |
| Meal protein, moisture, oil | 48.0, 11.95, 0.53 % | at least 48, 12 to 12.5, about 0.5 % |
| Hexane in the crude oil | 1448 ppm | 1360 ppm (Paraíso et al. \[22\]) |
| RBD oil FFA, phosphorus | 0.034 %, 2 ppm | at most 0.05 %, 5 ppm |
| RBD yield on the crude oil | 0.956 | 0.9645 (NOPA \[23\]) |
| DT steam, kg/t of beans | 122 | 90 to 190 (EU BREF \[21\]) |
| Crushing heat, MJ/t of beans | 772 | 691 (NOPA \[23\]) |
| Crushing and refining, MWh/t of oil | 1.23 | 0.65 to 1.65 (EU BREF \[21\]) |



Two points need care when a plant is built:

- DWSIM carries the pressure of a vacuum vessel downstream. Pump the solvent from the decanter before it is heated, and pump the crude oil out of the stripper, or the heaters and the neutralizer work under vacuum and boil the hexane or the wash water.

- If steam is fed exactly at its saturation temperature, the flash can make it liquid water. Feed the sparge and stripping steam slightly superheated.

