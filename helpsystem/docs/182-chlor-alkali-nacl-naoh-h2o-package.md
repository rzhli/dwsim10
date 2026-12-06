# Chlor-Alkali (NaCl-NaOH-H2O) package

#### Liquid

Water, Sodium Hydroxide and Sodium Chloride form the liquid. The water activity and the solubility of halite come from the Pitzer model of Lach et al. (2015), which includes the ion pair $\ce{NaOH^0}$ and holds from 0 to 250 °C for NaOH and up to 150 °C for the NaOH-NaCl mixtures. The activity coefficients and the water activity are derivatives of one excess Gibbs energy, so they agree with each other. Sodium Chloride above saturation goes to the solid phase as halite: the flash moves the amount of halite that leaves the liquid saturated.

The other salts and solutes (chlorate, sulfate, carbonate, sulfite, hypochlorite, hypochlorous acid, HCl, the calcium and magnesium chlorides) stay dissolved and don’t vaporize. Calcite, barite, witherite, gypsum, anhydrite, fluorite and magnesium hydroxide stay solid. Chlorine dissolves by Henry’s law with the constant of NBS 1982 (6.08 $\times$ 10<sup>-4</sup> mol/(m<sup>3</sup> Pa) at 25 °C and -23.4 kJ/mol), and the other gases follow the Henry constants of DWSIM or their vapour pressure.

The existing Extended UNIQUAC package was tested first. It reproduces NaCl brine, but for strong caustic it doesn’t: 50 % NaOH boils 5.6 K too cold, its heat of dilution comes out 60 % low, and the mean activity coefficient at 20 mol/kg comes out 46 % low. That is why the new package uses Lach’s model.

#### Enthalpy

Lach et al. fitted water activities only, and the heat capacities of their model at 40 to 50 % NaOH are erratic. The package therefore builds the enthalpy of the liquid from data: the formation enthalpy of NaOH and NaCl dissolved in $n$ mol of water at 25 °C (NBS 1982), plus the sensible heat at constant composition, from the specific heats of a caustic soda handbook (0 to 50 % NaOH, 16 to 149 °C) and the specific enthalpies of NaCl solutions of Pitzer, Peiper and Busey (1984, 0 to 6 mol/kg, 0 to 170 °C). It subtracts the formation enthalpy that DWSIM holds for each compound, as the sulfuric and phosphoric acid packages do, so the heats of solution, dilution and vaporization come out and a reactor or the electrolyzer that adds the reaction heat from those formation enthalpies gets the true heat. Halite takes its crystal enthalpy from NBS 1982.

#### Checks







| Quantity | Package | Reference |
|:---|:---|:---|
| NaCl, 1 to 6.1 mol/kg, 25 °C: $\gamma_\pm$ | within 0.2 % | Hamer and Wu (1972) |
| NaOH, 0.1 to 29 mol/kg, 25 °C: $\gamma_\pm$ | within 2.5 % | Hamer and Wu (1972) |
| NaCl, 3 to 6 mol/kg, 25 to 100 °C: $\phi$ | within 0.006 | PPB (1984) |
| 10, 20, 30 % NaOH, boiling at 1 atm | -1.2, -0.4, +0.7 K | caustic soda handbook |
| 40, 50 % NaOH, boiling at 1 atm | +3.4, +3.2 K | caustic soda handbook |
| 210 g/L brine boiling at 49 and 60 kPa | 84.9 and 90.1 °C | 85 and 90 °C |
| NaCl solubility at 25, 60, 90 °C | within 0.11 wt % | Potter et al. (1977) |
| 50 % NaOH at 120 °F diluted to 20 % with water at 80 °F | 143.1 °F | 143 °F (handbook chart) |
| 32 % NaOH and 300 g/L brine heated 25 to 90 °C | within 0.06 % | handbook, PPB |
| heat of solution of NaCl in 555 H<sub>2</sub>O | 4.25 kJ/mol | 4.22 (NBS 1982) |
| water in chlorine cooled to 15 and 20 °C at 1 atm | 1.68, 2.31 vol % | 1.7 to 2.3 (BREF) |



