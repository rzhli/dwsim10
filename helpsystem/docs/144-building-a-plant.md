# Building a plant

The *Corn-only dry-grind ethanol plant* case of the Case Library grinds 143 t/h of corn (1.2 Mt per year), the size of a Brazilian corn-only plant that burns eucalyptus chips:

- the corn is slurried with cook water and backset to 32 % solids, liquefied to DE 15 and fermented in 60 h batches;

- the beer column strips the beer with live steam, and the rectifier and the molecular sieve make anhydrous ethanol;

- paddle screens take the fibre out of the whole stillage, a decanter splits the rest into the protein cake and the thin stillage \[9\], 30 % of the thin stillage returns as backset, and the rest is evaporated to syrup, from which a centrifuge takes the corn oil;

- one dryer makes the high-protein DDG from the cake, and another one dries the fibre with the syrup into a fibre product.







| Quantity | Case | Reference |
|:---|:---|:---|
| Anhydrous ethanol, L/t of corn |  | to 445 (Brazilian plants 420 to 440) |
| Beer ethanol, % v/v of the liquid |  | \[13\] |
| Corn oil, kg/t of corn |  | (RenovaCalc form \[20\]) |
| High-protein DDG, kg/t and crude protein as fed | , 42.9 % | \[20\], 42.9 % \[19\] |
| Fibre product, kg/t and crude protein as fed | , 12.4 % | \[20\], 13.9 % \[19\] |
| Co-products on a dry basis, kg/t of corn |  | \[20\] |
| Thermal energy, MJ/L of ethanol |  | for a plant that dries all its DG \[18\] |
| Eucalyptus chips at 35 % moisture, kg/t of corn |  | to 464 in Brazil |



Three points need care when a plant is built:

- DWSIM columns don’t carry solids. Take the non-volatile solids around the beer column with a component separator, heat them to the bottoms temperature, and join them to the bottoms as the whole stillage.

- The rectifier converges best with its feeds as liquids, so condense the phlegm and the regeneration stream of the molecular sieve. The energy of a plant then has to leave out the vaporization that the model repeats: in a plant the rectifier vapour goes straight to the sieves.

- If the sieve regeneration is closed with a recycle while the rectifier has a bottoms flow specification, the water that the regeneration brings back goes to the distillate, and the loop drifts to wet hydrated ethanol. The case holds the regeneration as a feed at its converged value.

