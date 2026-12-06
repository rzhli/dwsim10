# Overview

The fertilizer tools model the three large nitrogen and phosphate processes: urea on the CO<sub>2</sub> stripping loop, wet-process phosphoric acid on the dihydrate process, and ammonium nitrate from the neutraliser to the prills. They are part of the Patreon edition, for Premium members, in the Classic and in the Cross-Platform interfaces:

- four property packages in the Plus electrolyte extension: **Urea (Synthesis Loop)**, **Urea (Recirculation and Finishing)**, **Phosphoric Acid (H3PO4-H2O)** and **Ammonium Nitrate (NH4NO3-H2O)**;

- six unit operations: the **Urea Reactor**, the **Urea Stripper**, the **Prill Tower**, the **Phosphoric Acid Digester**, the **Phosphogypsum Filter** and the **AN Neutralizer**;

- the *Urea CO2 stripping plant* and the *Phosphoric acid dihydrate plant* cases of the Case Library, and the advanced tutorial on an ammonium nitrate plant.

The blocks sit under *Chemicals and Polymers* in the palette. The carbamate condenser, the scrubbers, the evaporators, the flash vessels and the concentrator use the Cooler, Heater, Flash and Conversion Reactor blocks of DWSIM with the new packages, so they don’t need blocks of their own.

#### Compounds

Eight compounds with the tag *Fertilizers* come in the additional compounds folder. Every value in them comes from NBS 1982 or the NIST WebBook.







| Compound | Formula | Kind | Formation enthalpy (kJ/mol) |
|:---|:---|:---|:---|
| Fluorapatite | $\ce{Ca10(PO4)6F2}$ | solid | -13744 (crystal) |
| Hydroxyapatite | $\ce{Ca10(PO4)6(OH)2}$ | solid | -13477 (crystal) |
| Calcium Sulfate Hemihydrate | $\ce{CaSO4.0.5H2O}$ | solid | -1576.74 (alpha) |
| Orthophosphoric Acid | $\ce{H3PO4}$ | solute | -1266.9 (liquid) |
| Fluorosilicic Acid | $\ce{H2SiF6}$ | solute | -2389.1 (aqueous) |
| Biuret | $\ce{C2H5N3O2}$ | melt | -437.0 (ideal gas) |
| Ammonium Nitrate (AN) | $\ce{NH4NO3}$ | melt | -181.17 (NH3 + HNO3 gas) |
| Silicon Tetrafluoride | $\ce{SiF4}$ | gas | -1614.94 (ideal gas) |



**Kinds:** A solid is always solid and keeps the formation enthalpy of the crystal. A solute stays in the liquid, with a negligible vapour pressure and an ideal gas heat capacity equal to the liquid one. A melt is carried by the urea or the ammonium nitrate package, which builds the liquid and the crystal from the crystal values in the comments of the file.

**Ammonium nitrate:** The electrolyte database already has an Ammonium Nitrate salt for the electrolyte packages, and it stays as it is. The new compound is molecular, so that one package can carry it from the solution to the melt and the prills. Its ideal gas is the dissociated gas, because ammonium nitrate vaporizes as NH<sub>3</sub> and HNO<sub>3</sub>; from the crystal to that gas it takes 184.39 kJ/mol, the NBS value.

**Formation enthalpies of the databases:** DWSIM holds -245.62 kJ/mol for urea (NIST: -237.61), -272.60 for HF (NBS: -271.1) and -801.14 for sulfuric acid (JANAF: -735.13). Each new package computes the true enthalpy of a phase from its own reference data and then subtracts the formation enthalpy that DWSIM holds for each compound. A block that adds the reaction heat from the DWSIM formation enthalpies therefore gets the true reaction heat, whatever value the database holds.

