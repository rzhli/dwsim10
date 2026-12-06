# Membrane Electrolyzer

The Membrane Electrolyzer is the cell room of a membrane chlor-alkali plant. The brine feeds the anode compartments and the dilute caustic (or water) the cathode compartments of all the cells; the block returns the chlorine, the hydrogen, the depleted brine and the caustic, and writes the DC power into one energy stream and the heat to add into another.

**Current:** The electron flow is the number of electrolysers times the cells per electrolyser times the membrane area times the current density, over the Faraday constant. With the chlorine production as the load, the block finds the current.

**Material balance:** At the cathode, water gives hydrogen and hydroxide. The caustic current efficiency is the share of the current that Na$^+$ carries through the membrane, with the water transport number of water per Na$^+$. The hydroxide that crosses back to the anolyte is neutralized by the HCl of the brine and by the acid of the anodic oxygen side reaction (2 $\ce{H2O}$ = $\ce{O2}$ + 4 $\ce{H+}$ + 4 e$^-$, a share of the current set by the user); what remains forms chlorate up to the set rate and then oxygen. The oxygen in the chlorine is therefore a result: 1.7 vol % without acid and 0.76 vol % with acidified brine at 96.5 % current efficiency, in the BREF ranges of 1.5 to 2.0 and 0.5 to 1.0 vol %.

**Voltage:** The default is the k-factor line $V = U_0 + K j$, with $U_0$ at 90 °C, 32 % NaOH and 210 g/L NaCl, corrected by the change of the reversible voltage at other conditions. The detailed mode adds the reversible voltage, Tafel overvoltages of both electrodes and the ohmic drops of the membrane and the structure. The reversible voltage uses the CODATA standard voltage (2.1883 V at 25 °C) and the activities of the package, and it includes the sodium carried through the membrane, which a patent calls the membrane potential.

**Energy:** Both compartments leave at one temperature. Adiabatic, the block finds the temperature at which the outlets carry the inlet enthalpy plus the DC power; with a fixed temperature it reports the heat to add. It reports the thermoneutral voltage (dry gases and liquid water), the Joule heat and the heat taken by the water vapour of the wet gases, the energy per tonne of chlorine and of NaOH, DC and AC.







| BREF Table 2.2 bipolar cell room, 6 kA/m<sup>2</sup>, 90 °C | Block | Reference |
|:---|:---|:---|
| cell voltage | 3.19 V | 3.2 V |
| DC energy | 2500 kWh/t | 2600 kWh/t |
| AC energy (97 % rectifier) | 2577 kWh/t | 2279 to 3000, median 2573 |
| thermoneutral voltage, dry gases | 2.36 V | 2.31 V at 25 °C |
| detailed voltage at 3 kA/m<sup>2</sup> | 2.77 V | 2.70 to 2.77 V (US 8,535,509) |
| caustic, depleted brine | 32.8 %, 198 g/L | 32 $\pm$ 1 %, 200 to 210 g/L |



