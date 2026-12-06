# Vegetable Oils (NRTL) property package

#### Model {#model-4-.unnumbered}

The package is NRTL with an ideal vapour. It carries three fitted pairs:







| Pair | Data | Form | Fit |
|:---|:---|:---|:---|
| n-hexane and triglycerides | 24 bubble points of hexane and cottonseed oil \[8\] | athermal, $\alpha$ = 0.10 | mean 3.7 K |
| n-hexane and water | mutual solubilities of IUPAC-NIST SDS-81 \[9\] | $A + BT + CT^{2}$, $\alpha$ = 0.2 | within 16 % |
| water and lipids | water in soybean oil at 25 °C \[10\] | $A + BT + CT^{2}$, $\alpha$ = 0.2 | within 5 % |



The triglycerides, the free fatty acids and the minor components mix ideally with each other, so the deodorizer volatiles follow Raoult’s law. The pairs that the package doesn’t set take the NRTL database of DWSIM or its UNIFAC estimate. The hexane and oil pair is athermal, because the bubble point data move through temperature and composition together and can’t separate their effects. Its $\alpha$ of 0.10 is the smallest value for which the water dissolved in a miscella falls from the oil value to the hexane value as hexane is added. A smaller $\alpha$ fits the bubble points better, but it lets the oil take water without limit at a few percent of hexane.

#### Oil properties {#oil-properties-.unnumbered}

- **Density, heat capacity and viscosity:** the soybean oil data of Garcia Rojas et al. \[11\], from 293 to 433 K. The viscosity takes a Vogel fit of their points.

- **Heat of vaporization of the triglycerides:** the slope of the ChemSep vapor pressure curve, because ChemSep doesn’t give one and the DWSIM estimate gives half of the measured value for tristearin at 25 °C.

- **Miscella viscosity:** the mass average of $\ln\mu$ plus a Grunberg-Nissan term fitted to the miscella table of Othmer and Agarwal \[12\].

#### Flash {#flash-.unnumbered}

Mixtures of hexane, water and oil form a vapour, an oil phase and a water phase over most of a crushing plant, and the meal solids sit next to them. The package has its own flash for them:

1.  The meal solids and the refining chemicals leave as a pure solid phase.

2.  The fluid goes through a three-phase successive substitution from several starting points, including the answers of the DWSIM three-phase and immiscible water flashes.

3.  Among the answers that close the balances, the flash keeps those in which each compound has the same fugacity in every phase and which pass a stability test for the phases they don’t have. The answer of lowest Gibbs energy wins.

The PH and PS flashes run the DWSIM nested loops around this PT flash.

#### What to expect {#what-to-expect-5-.unnumbered}







| Check | Package | Reference |
|:---|:--:|:--:|
| Hexane and oil bubble points at 310 mm Hg | mean 3.7 K, largest 10.2 K | Câmara et al. \[8\] |
| Hexane and water heteroazeotrope at 1 atm | 61.5 °C, 5.3 wt % water | 61.6 °C, about 5 % \[6\] |
| Water in hexane at 25, 60 and 100 °C | within 2 % | SDS-81 \[9\] |
| Soybean oil density, heat capacity, viscosity | within 0.2, 1.6 and 2.6 % | Garcia Rojas et al. \[11\] |
| Miscella density and viscosity | within 2.1 and 14 % | Othmer and Agarwal \[12\] |
| Tristearin heat of vaporization, 298 and 539 K | within 3.4 % | Verevkin and Nagrimanov \[13\] |



