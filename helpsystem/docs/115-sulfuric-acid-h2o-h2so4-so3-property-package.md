# Sulfuric Acid (H2O-H2SO4-SO3) property package

#### Compounds and model {#compounds-and-model-.unnumbered}

The flowsheet holds three apparent compounds: Water, Sulfuric acid and Sulfur trioxide. A liquid can be written as $\ce{H2SO4}$ and water or as water and $\ce{SO3}$, because the package reads only its $\ce{H2O}$ and $\ce{SO3}$ units. Inside the liquid, a chemical-NRTL model speciates the acid into eight true species: $\ce{H2O}$, $\ce{H2SO4}$, $\ce{H3O+}$, $\ce{HSO4-}$, $\ce{SO4^2-}$, $\ce{H5O2+}$, $\ce{SO3}$ and $\ce{H2S2O7}$, the last one for oleum. The equilibrium constants and the NRTL parameters were regressed on open data: the activities of Zeleznik \[1\], the partial pressures of Gmitro and Vermeulen \[2\], the boiling points of Li et al. \[3\], the heats of dilution of NBS \[4\] and the oleum vapour pressures of a product bulletin \[5\]. Below 5 mol/kg (about 33 wt %), the Gibbs energy of mixing blends smoothly into the Pitzer model of Sippola \[6\], which carries the long-range electrostatic term that dilute acid needs.

#### Vapour {#vapour-.unnumbered}

The vapour is an ideal gas in which $\ce{H2SO4 <=> H2O + SO3}$ is at equilibrium, with the constant of Gmitro and Vermeulen \[2\]. So a stream of water and $\ce{H2SO4}$ alone puts $\ce{SO3}$ in its vapour, as strong acid does. The package has its own flash, which searches the strength of the liquid and closes the balances of the $\ce{H2O}$ and $\ce{SO3}$ units. It then writes the vapour with the compounds of the feed, so that each compound balances.

#### Enthalpy {#enthalpy-.unnumbered}

The liquid enthalpy is that of its pure liquids (water and 100 % acid from JANAF \[7\], liquid $\ce{SO3}$ from NBS \[4\]) plus the mixing enthalpy of the model. The vapour enthalpy is the formation enthalpy of the reacted gas plus its ideal gas heat. Both are then brought to DWSIM’s ideal-gas reference, so the heats of absorption and dilution appear in every block that uses the package. For example, $\ce{SO3(g) + H2O(l) -> H2SO4(l)}$ releases 132.39 kJ/mol, as NBS and JANAF give.

#### Other properties {#other-properties-.unnumbered}

- **Density:** the tables of Domke for acid and of Knietsch for oleum.

- **Heat capacity:** the derivative of the enthalpy.

- **Viscosity and thermal conductivity:** the base methods of DWSIM, which aren’t fitted to acid data.

- **Other compounds:** $\ce{N2}$, $\ce{O2}$, $\ce{SO2}$ and the rest follow the ideal gas in the vapour, and Henry’s law or their vapour pressure in the liquid.

#### What to expect {#what-to-expect-4-.unnumbered}







| Check | Package | Reference |
|:---|:--:|:--:|
| Azeotrope at 1 atm | 98.5 wt %, 322 °C | Gmitro and Vermeulen \[2\] |
| Boiling points, 8.9 and 28.2 wt % | within 0.4 K | Li et al. \[3\] |
| Heat of solution at 25 °C, n = 1, 10, 1000 | $-$<!-- -->29.2, $-$<!-- -->66.9, $-$<!-- -->77.8 kJ/mol | $-$<!-- -->27.8, $-$<!-- -->66.5, $-$<!-- -->78.4 \[4\] |
| $\ce{SO3(g) + H2O(l)}$ at 25 °C | $-$<!-- -->132.39 kJ/mol | $-$<!-- -->132.4 \[4, 7\] |
| Heat capacity of 96 % acid at 60 °C | 1.544 J/(g K) | 1.523 (Savarizky) |
| Air with 3 % water over 96 % acid at 40 °C | 1.9 mg $\ce{H2O}$/Nm<sup>3</sup> | below 50 \[8\] |
| 65 % oleum at 30 °C | 199 mm Hg | 186.5 (Miles et al.) \[5\] |
| 20 % oleum at 1 atm | boils at 144 °C | 142 °C \[5\] |



Between 88 and 96 wt % and below 75 °C, the water pressure sits 1.1 to 1.5 times above Zeleznik’s, because the sources disagree there and the model follows the azeotrope side. The oleum data were read from charts, so the oleum pressures are good to about 20 %.

