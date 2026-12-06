# Limitations

- ASM1 doesn’t slow the heterotrophs when ammonium runs short, so a nitrogen-poor industrial effluent needs its nutrient dose at the full demand.

- A completely mixed tank at uniform dissolved oxygen doesn’t denitrify inside the floc, so a plant that relies on simultaneous nitrification and denitrification removes less nitrogen in the model than in the field.

- The activated sludge models don’t degrade hydrocarbons, and the trickling filter doesn’t model the biofilm.

- The kinetic UASB needs a calibration for sewage. ADM1 doesn’t carry phosphorus, so the digester and the UASB return the organic phosphorus they destroy as orthophosphate.

- In the water line, the mineral precipitation of the tanks can take nearly all the phosphate at a high calcium content, and BSM2-P keeps far more in its effluent, so the Case Library plant precipitates minerals only in the digester.

- The membrane tank of an MBR keeps its set KLa although the scour air could transfer more oxygen; the block notes it.

- The Techno-Economic Analysis doesn’t credit the electricity and heat of the biogas.

- The UV block takes its specific energy from the supplier.

- The BSM2 dynamic influent file isn’t included, and in BSM1 storm weather the effluent ammonia comes out about 6 % below the BSM1 report.

