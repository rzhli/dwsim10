# Essence Recovery

The block takes the first effect condensate of the evaporator and makes the water phase essence and the essence oil. The strip and the reboiler heat (an energy stream) enter; the water phase essence, the essence oil and the stripped water leave.

- **Column:** a distillation column with a reboiler and a total condenser, 10 rectifying and 6 stripping stages by default. The block solves the component balances of the stages with constant molar flows, one compound at a time, and updates the K-values of each stage from its liquid.

- **K-values:** the block takes bubble points of the package at 14 ethanol contents of the liquid, from pure water to 55 % ethanol, and each stage takes the K-values at its own ethanol content.

- **Oil compounds:** the terpenes, linalool and the aldehydes are steam distilled. Free oil above its solubility boils with the water, so they leave with the distillate.

- **Specification:** the ethanol of the water phase essence (13 % by default; 12 to 15 % in plants \[11\]) or the fold over the feed. The vapour boil-up sets the stripping and the reflux.

- **Chiller and decanter:** the distillate is chilled to 4 °C \[14\], and a decanter separates the water phase essence from the essence oil by the liquid-liquid equilibrium of the package. The oil phase takes part of the ethanol, so the block corrects the column until the water phase essence meets the specification.

#### Results {#results-27-.unnumbered}

The block reports the duties of the reboiler, the condenser and the chiller, the boil-up and the reflux ratio, the top and bottom temperatures, the flows and the fold, the ethanol of the essence and of the stripped water, the recovery of each aroma compound, the acetaldehyde/ethanol and ethyl butyrate/ethanol ratios of the essence, the d-limonene of the essence oil, and the column size.







| Water phase essence at 13 % ethanol | Block | Reference       |
|:------------------------------------|:------|:----------------|
| Volume fold over the juice          |       | to 150 \[15\]   |
| Acetaldehyde/ethanol                |       | to 0.05 \[16\]  |
| Ethyl butyrate/ethanol              |       | to 0.005 \[16\] |
| Methanol/ethanol                    |       | \[11\]          |
| d-Limonene of the essence oil       | %     | % \[11\]        |



The fold is higher than the typical 150 because the strip of the DOE evaporator carries 76 % of the ethanol of the juice; if the strip took all of it, the same essence would be about 145-fold.

