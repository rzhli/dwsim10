# Notes and limitations

- The vapour is always an ideal gas, whatever the vapour setting of the package.

- If a feed without $\ce{SO3}$ is stronger than the azeotrope and boils above about 250 °C, its vapour is richer in $\ce{SO3}$ than $\ce{H2SO4}$ itself. The flash can’t write that vapour with water and $\ce{H2SO4}$ alone, so the vapour’s $\ce{SO3}$ units come out short.

- The dissolved gases ($\ce{SO2}$, $\ce{O2}$, $\ce{N2}$) follow Henry’s law in water, without anything specific to strong acid.

- The converter bed models equilibrium with an approach; it doesn’t integrate a rate law along the catalyst.

- DWSIM’s databases don’t have usable data for elemental sulfur. The case gives the sulfur it embeds the data of $\ce{S8}$, so that the burner releases the heat that JANAF gives.

- The database record of Sulfuric acid carries an ideal-gas formation enthalpy of $-$<!-- -->801.14 kJ/mol, while JANAF gives $-$<!-- -->735.13 for $\ce{H2SO4}$ gas. The package refers its enthalpies to JANAF, so a DWSIM reactor that forms $\ce{H2SO4}$ with this package gets a heat of reaction that is 66 kJ/mol off; use the Strong Acid Tower for the absorption instead.

