# Urea property packages

The two packages take Ammonia, Carbon dioxide, Water, Urea and Biuret as apparent compounds and speciate the liquid internally into $\ce{NH4+}$, $\ce{NH2COO-}$, $\ce{HCO3-}$ and the free molecules, so a stream never needs an ion or a carbamate compound:


\[
\ce{2NH3 + CO2 <=> NH4+ + NH2COO-}\qquad
\ce{NH3 + CO2 + H2O <=> NH4+ + HCO3-}
\]


Carbamate formation and the bicarbonate equilibrium are fast and stay at equilibrium in every flash. Carbamate dehydration to urea is slow, so only the Urea Reactor and the Urea Stripper change the amount of urea. Other gases (N<sub>2</sub>, O<sub>2</sub>, H<sub>2</sub>, Ar, CH<sub>4</sub>) follow Henry’s law or their vapour pressure, and the vapour is SRK without binary parameters.

One liquid model can’t cover both pressure regions of a urea plant. Refitted to the 5 to 30 bar data alone, the synthesis model kept 22 % rms in pressure, so each region has its own package on the same ideal gas enthalpy reference. Streams of the two packages therefore mix without an enthalpy jump.

#### Urea (Synthesis Loop)

The liquid is the electrolyte UNIQUAC of Isla and Irazoqui \[1\] as transcribed by Santos \[2\], with the equilibrium constants of Anderson, the standard fugacity of NH<sub>3</sub> and the Henry constant of CO<sub>2</sub>. As transcribed, the model gives bubble pressures of 82 to 93 bar where Ramasamy \[3\] gives 136 to 160 bar. Five constant shifts were therefore fitted: $\ln K$ of carbamate formation +1.000, $\ln K$ of carbamate dehydration -0.426, $\ln K$ of bicarbonate formation +2.508, $\ln f^0$ of NH<sub>3</sub> +0.501 and $\ln H$ of CO<sub>2</sub> -0.513. The targets were the conversion and the bubble pressure of the five optimum points of Ramasamy’s Table 6.2, the Inoue correlation and a pool condenser liquid (N/C 2.95, H/C 0.4, 36 % conversion) that boils near 140 bar at 170 °C. The shifts don’t depend on temperature, so the reaction enthalpies stay those of the Anderson constants.







| Table 6.2 point \[3\]   | Conversion | Table  | Bubble P (bar) | Table |
|:------------------------|:-----------|:-------|:---------------|:------|
| W 0.0, L 2.91, 194.2 °C | 74.4 %     | 77.3 % | 147.6          | 160.0 |
| W 0.2, L 3.04, 192.9 °C | 71.3 %     | 72.6 % | 145.5          | 154.5 |
| W 0.4, L 3.06, 191.6 °C | 67.4 %     | 67.8 % | 141.5          | 148.2 |
| W 0.6, L 3.08, 190.5 °C | 63.8 %     | 63.5 % | 137.6          | 142.8 |
| W 0.8, L 3.10, 188.9 °C | 60.4 %     | 59.6 % | 132.2          | 135.9 |



The conversions on the Inoue grid fall within 1.8 points. If 2 NH<sub>3</sub>(g) and CO<sub>2</sub>(g) form urea(l) and water(l) at 185 °C, the package gives -112.5 kJ/mol against -110.5 kJ/mol from the NIST and JANAF data.

#### Urea (Recirculation and Finishing)

The liquid is the Extended UNIQUAC of Darde \[4\] as published, with the water symmetric, the solutes rational unsymmetric and the Debye-Hückel term. The equilibrium constants of water, ammonium, CO<sub>2</sub> and bicarbonate come from the USGS PHREEQC database, the carbamate constant from the Darde formation data of $\ce{NH2COO-}$ with NBS 1982, and the Henry constants of NH<sub>3</sub> and CO<sub>2</sub> from Rumpf and Maurer as Darde quotes them. Urea and biuret take the pure liquid as reference and the pairs of water against NH<sub>3</sub>, CO<sub>2</sub> and the ions. The urea-water pair was fitted to the IUPAC solubility from 0 to 100 °C and to the melt of the final evaporator of US 5,273,623 (99.75 % at 138 °C and 0.03 bar).

Against the 45 liquids of Ramasamy’s Table 4.1 (5.41 to 30 bar), which Darde didn’t fit, the mean pressure error is -2 % with 38 % rms. The liquids with CO<sub>2</sub>/NH<sub>3</sub> up to 0.45 lie 16 % low, and the richer ones scatter more. In the evaporators the liquid is mostly urea and water with a few percent of NH<sub>3</sub> and CO<sub>2</sub>, closer to the dilute range of Darde’s own data.

#### What both packages add

**Enthalpy:** The liquid enthalpy is the sum of the standard state enthalpies of the true species plus the excess enthalpy of the activity model. Urea and biuret come from their NIST crystals with the fusion data. The package then subtracts the formation enthalpy that DWSIM holds for each compound.

**Urea vapour pressure:** DWSIM’s urea boils at 465 K, which would send the melt into the vapour. The packages use Clausius-Clapeyron with the NIST sublimation and fusion enthalpies, anchored at 34 Pa at 138 °C from the urea that leaves the US 5,273,623 evaporator. That vapour includes entrainment, so the anchor is an upper bound.

**Crystallization:** The flash precipitates urea and biuret until the liquid is saturated, with the NIST fusion enthalpy (13.9 kJ/mol at 405.8 K). An 80 % solution cooled to 50 °C leaves a liquid of 66.96 % against 67.03 % (IUPAC).

**Flash:** The packages have their own flash: successive substitution with adaptive damping and the Rachford-Rice split, a tangent plane test of the feed as a vapour and as a liquid, the candidate with the lowest Gibbs energy, and then the crystallization. PH, PS, PV and TV flashes search the temperature or the pressure around it.

**Density:** The liquid uses ideal mixing of estimated molar volumes, because the open sources don’t give urea solution densities; the vapour uses the SRK compressibility.

