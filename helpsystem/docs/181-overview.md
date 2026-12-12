# Overview

The chlor-alkali tools model a membrane chlor-alkali plant: the brine, the electrolysis cells, the chlorine, hydrogen and caustic trains and the brine loop that returns the depleted brine to the cells. They are part of the Patreon edition, for Premium members, in the Classic and in the Cross-Platform interfaces:

- the **Chlor-Alkali (NaCl-NaOH-H2O)** property package in the Plus electrolyte extension;

- the **Membrane Electrolyzer** unit operation;

- four additional compounds, and a correction of the critical pressure and the acentric factor of chlorine in the compound database;

- a new option of the **Evaporator Train**, which takes the boiling point from the property package instead of the black liquor correlation;

- the *Membrane chlor-alkali plant* case of the Case Library and the advanced tutorial on a chlor-alkali cell room.

The Membrane Electrolyzer sits under *Chemicals and Polymers* in the palette. The saturator, the brine purification, the dechlorinator, the sulphite finish, the chlorine coolers, the compressors and the liquefier use the Mixer, Heater, Cooler, Conversion Reactor, Solids Separator, Valve, Separator and Compressor blocks of DWSIM. The drying tower is the Strong Acid Tower of the sulfuric acid tools, and the caustic evaporator is the Evaporator Train.

#### Compounds

Four compounds with the tag *Chlor-Alkali* come in the additional compounds folder. Their formation enthalpies come from NBS 1982, read on the page images of the tables.







| Compound | Formula | Kind | Formation enthalpy (kJ/mol) |
|:---|:---|:---|:---|
| Hypochlorous Acid | $\ce{HClO}$ | solute | -120.9 (dissolved, undissociated) |
| Sodium Hypochlorite | $\ce{NaClO}$ | solute | -347.3 (dissolved, ionized) |
| Sodium Bisulfite | $\ce{NaHSO3}$ | solute | -866.34 (dissolved, ionized) |
| Magnesium Hydroxide (Brucite) | $\ce{Mg(OH)2}$ | solid | -924.54 (crystal) |



A solute stays in the liquid and doesn’t vaporize; a solid always stays solid. The heat capacities of the three solutes aren’t in the open tables, so their files hold rough values, marked in their comments.

The compound database held a critical pressure of 77.0 bar and an acentric factor of 0.073 for chlorine. The IUPAC tables (Angus et al. 1984) give 79.914 bar, and the acentric factor that goes with that pressure and the Stull vapour pressure is 0.090. With both values corrected, Peng-Robinson gives the vapour pressure of chlorine within 0.9 % from 240 to 380 K, where it was off by -2.4 to +5.2 % before. A flowsheet saved before the change keeps its own copy of the chlorine data.

