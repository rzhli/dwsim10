# Percolation Extractor

The flakes enter at the miscella end and the solvent at the other end, and they meet counter-currently in a cascade of ideal stages (Earle \[14\]). On each stage, the solution held by the solids has the oil content of the miscella that drains from it, and the solids hold the same mass of solution per kg of oil-free, solvent-free solids on every stage. The washing stages then follow the Kremser equation, and the number of stages can be fractional.

#### Inputs {#inputs-2-.unnumbered}

- **Specification:** the number of ideal stages, the oil recovery or the residual oil in the meal (oil over oil and solids once the solvent is gone). For the last two, the block finds the number of stages.

- **Solution held by the solids:** 0.5 kg/kg by default; 0.45 to 0.65 in plants.

- **Residence time, bulk density of the bed and bed depth**, for the bed volume and the diameter of a rotary extractor.

#### Results {#results-21-.unnumbered}

The block reports the oil in the full miscella, the oil recovery, the oil and the solvent in the lex, the residual oil in the meal, the solvent to flakes ratio, the ideal stages, the stripping factor, the outlet temperature, the bed volume and the diameter. The notes list the oil in the miscella of each stage. The block warns when the solvent to flakes ratio is outside 0.6 to 1.5, because industrial extractors run at 0.8 to 1.0.

For the extractor of a 125 t/h plant described by Potrich \[15\], the block gives a miscella of 75.68 t/h with 32.96 % oil (75.76 t/h and 32.93 % in the thesis) and a lex with 31.98 % hexane and 0.540 % oil (31.90 % and 0.54 %). The plant works as 4.15 ideal stages.

