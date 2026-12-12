# Overview

The wastewater tools model municipal and industrial treatment plants: the characterization of the influent, the activated sludge process with nitrogen and phosphorus removal, the clarifiers, the sludge line with the anaerobic digester, the UASB reactors and their post-treatment that most Brazilian sewage plants use, the physical-chemical pretreatment of industrial effluents and the polishing and disinfection of the effluent. They are part of the Patreon edition, for Premium members, in the Classic and in the Cross-Platform interfaces:

- sixty-three **wastewater compounds**: the fractions of the IWA models, the nitrogen species of the N2O model and the ions and solids of the plant-wide physico-chemistry;

- the **Wastewater Stream Analysis** utility;

- thirty unit operations: **Wastewater Influent**, **Activated Sludge Bioreactor**, **Secondary Clarifier**, **Primary Clarifier**, **Sludge Thickener**, **Sludge Dewatering**, **Sludge Digester (ADM1)**, **UASB Reactor**, **Trickling Filter**, **Stabilization Pond**, **API Oil-Water Separator**, **Dissolved Air Flotation**, **Chemical Dosing**, **pH Neutralization**, **Equalization Tank**, **Tertiary Filter**, **Chlorine Contact**, **UV Disinfection**, **Moving Bed Biofilm Reactor**, **Membrane Aerated Biofilm Reactor**, **Sequencing Batch Reactor**, **Deammonification Reactor**, **Chemical Precipitation Reactor**, **Wastewater Sensor**, **Effluent Quality Monitor**, **Biogas Holder**, **Biogas CHP Engine**, **Biogas Boiler**, **Biogas Flare** and the **Activated Sludge Designer**;

- the **Uncertainty and Calibration** utility;

- the wastewater rows of the Techno-Economic Analysis and of the Life Cycle Assessment;

- seventeen treatment plants in the Case Library and four processes in the simulation wizard.

The blocks sit under *Water and Electrolytes* and *Bioprocess* in the palette. Every block also runs in the dynamic mode of DWSIM (Section [§](214-dynamic-mode.md#sec:ww-dynamic)).

#### Compounds and streams

The wastewater compounds come in the additional compounds folder with the tag *Wastewater*. Each one is a fraction of the IWA activated sludge models (ASM1, ASM2d), of the BSM2 digester interfaces or of the disinfection, and its mass follows the basis that a laboratory reports, so that a stream reads directly in mg/L:







| Fractions | Basis | Kind |
|:---|:---|:---|
| Soluble inerts, fermentable substrate, volatile fatty acids | g COD | solutes |
| Particulate inerts, slowly biodegradable substrate, heterotrophs, autotrophs, phosphorus accumulating organisms, PHA, products of decay | g COD | always solid |
| Ammonium, nitrate, dissolved $\ce{N2}$, soluble and particulate organic N | g N | solutes or solid |
| Orthophosphate, polyphosphate | g P | solute, solid |
| Alkalinity | g $\ce{HCO3-}$ | solute |
| Inorganic carbon | g C | solute |
| Dissolved oxygen, dissolved methane | g $\ce{O2}$, g COD | solutes |
| Sulfate, sulfide | g S | solutes |
| Metal hydroxide and metal phosphate (ASM2d), inorganic solids | physical mass | always solid |
| Fecal coliforms | $10^{12}$ organisms per g | solute |
| Nitrite, dissolved NO and $\ce{N2O}$, hydroxylamine | g N | solutes |
| Ammonia and nitrite oxidising bacteria, anammox bacteria | g COD | always solid |
| Calcium, magnesium, potassium, sodium, chloride, iron, aluminium | g of the element | solutes |
| Thirteen minerals, hydrous ferric oxides, elemental sulfur | g mineral, g Fe, g S | always solid |



The solutes have a vanishing vapour pressure, so they stay in the water. The cases use NRTL or Raoult’s law for the water and the gases: Peng-Robinson would add about 1.6 % to the heat of a stream through its liquid enthalpy. The blocks read the concentration of a fraction as its mass flow over the volume flow of the stream, $C = \dot m/Q$.

#### Wastewater Stream Analysis

*Utilities \> Wastewater Tools \> Wastewater Stream Analysis* gives the quantities of a treatment plant for any stream: COD and soluble COD, BOD$_5$ (by the BSM formulas for the influent and the effluent, or as a share of the biodegradable COD), TKN, total nitrogen, ammonia and nitrate, total phosphorus and phosphate, TSS and VSS, alkalinity in mg $\ce{CaCO3}$/L, the carbonate pH and the fecal coliforms. It checks the stream against Articles 16 and 21 of CONAMA 430/2011 and against the BSM1 effluent limits.

