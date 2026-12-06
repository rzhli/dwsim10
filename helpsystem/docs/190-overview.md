# Overview

The cement and lime tools model a dry-process cement kiln line and the lime kilns that burn limestone and dolomite. They are part of the Patreon edition, for Premium members, in the Classic and in the Cross-Platform interfaces:

- the **Cyclone Preheater**, the **Calciner**, the **Rotary Kiln** and the **Grate Cooler** unit operations;

- the **Lime Kiln** of the pulp and paper tools, extended to limestone and dolomite;

- ten additional compounds, and new heat capacities of calcium oxide, quartz and hematite up to 1800 K;

- a change in the flash of DWSIM, which now keeps the always-solid compounds in the solid phase of a mixture;

- the *Dry-process cement clinker plant* case of the Case Library and the advanced tutorial on a cement kiln line.

The four kiln line blocks sit under *Alumina and Minerals* in the palette, and they work with any property package (the cases use Peng-Robinson), because the minerals are always-solid compounds. The blocks take every reaction heat from the formation enthalpies that DWSIM holds: the enthalpy of a state is the solid enthalpy of the solids and the ideal gas enthalpy of the gases from 25 °C, plus the formation enthalpy of every compound. A fuel is any compound with C, H, O, N and S, such as Petroleum Coke, with its moisture as Water and its ash as oxides; its LHV comes from the formation enthalpies too.

#### Compounds

Ten compounds with the tag *Cement* come in the additional compounds folder. The heat capacities of the minerals were fitted to the tabulated enthalpy $H(T)-H(298.15)$ of Robie and Hemingway (1995), so that the heats of the transitions (quartz at 844 K, hematite at 950 K, the polymorphs of belite) are inside the enthalpy; C3A and C4AF take the heat capacity of Hanein et al. (2020).







| Compound | Formula | $\Delta_f H$ (kJ/mol) | Largest error in $H(T)$ |
|:---|:---|:---|:---|
| Calcium Carbonate (Limestone) | $\ce{CaCO3}$ | -1207.4 | 0.41 % to 1200 K |
| Magnesium Carbonate (Magnesite) | $\ce{MgCO3}$ | -1113.3 | 0.34 % to 1000 K |
| Calcium Magnesium Carbonate (Dolomite) | $\ce{CaMg(CO3)2}$ | -2324.5 | 0.22 % to 1100 K |
| Magnesium Oxide (Periclase) | $\ce{MgO}$ | -601.6 | 0.77 % to 1800 K |
| Tricalcium Silicate (Alite) | $\ce{Ca3SiO5}$ | -2933.1 | 0.53 % to 1800 K |
| Dicalcium Silicate (Belite) | $\ce{Ca2SiO4}$ | -2306.7 | 0.45 % to 1700 K |
| Dicalcium Ferrite | $\ce{Ca2Fe2O5}$ | -2138.3 | 1.00 % to 1700 K |
| Tricalcium Aluminate | $\ce{Ca3Al2O6}$ | -3587.8 | exact (Hanein) |
| Tetracalcium Aluminoferrite | $\ce{Ca4Al2Fe2O10}$ | -5076.0 | exact (Hanein) |
| Petroleum Coke | C, H, S, O, N | +10.31 | from the LHV |



The limestone compound is separate from the *Calcium Carbonate (Calcite)* of the electrolyte database, which holds one constant heat capacity. Petroleum Coke is the dry ash-free part of a green kiln-grade coke (Paula et al. 2010); its formation enthalpy gives the published LHV of 33974 kJ/kg as received. Calcium Oxide, Silicon Dioxide (Quartz) and Iron(III) Oxide (Hematite) got heat capacities fitted to Robie and Hemingway up to 1800 K; below 520 K, where the Bayer cases use them, their enthalpies change by less than 0.5 %.

**Always-solid compounds in a mixture:** before this release, a compound marked as always solid went to the solid phase only when it was alone in a stream. In a mixture with gases, the flash put it in the liquid phase with the liquid enthalpy, so a stream of calcite, C3S and nitrogen heated to 1000 K came out 3 % low in Peng-Robinson, 69 % low in Raoult’s Law and 60 % high in NRTL. The flash now treats every always-solid compound that a stream holds as a forced solid, and the same stream heats within 0.01 % of the sum of its compounds in all three packages. The 162 samples and Case Library cases gave identical results before and after the change.







| Reaction or quantity at 25 °C | DWSIM | Reference |
|:---|:---|:---|
| $\ce{CaCO3 -> CaO + CO2}$ | 178.80 kJ/mol | 3.2 GJ/t CaO (BREF) |
| $\ce{CaMg(CO3)2 -> CaO + MgO + 2 CO2}$ | 300.79 kJ/mol | 300.8 (Robie and Hemingway) |
| $\ce{3 CaO + SiO2 -> C3S}$, $\ce{2 CaO + SiO2 -> C2S}$ | -117.13, -125.82 | -117.1, -125.8 |
| theoretical heat of the CEMCAP clinker, oxide raw meal | 1782 kJ/kg | 1650 to 1800 (ECRA) |
| the same with the alumina from kaolinite | 1859 kJ/kg |  |
| Petroleum Coke, LHV as received | 33974 kJ/kg | 33974 (Paula et al.) |



