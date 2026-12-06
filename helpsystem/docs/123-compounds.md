# Compounds

The oil is written as the five simple triglycerides of the ChemSep database (tripalmitin, tristearin, triolein, trilinolein and trilinolenin, the last one spelled *Trilenollenin*) and the five matching free fatty acids. The solvent is n-hexane. The compounds that the databases don’t have are in the additional compounds folder, with the tag *Soybean*:







| Compound | Formula | Main source |
|:---|:---|:---|
| Soybean Protein | per 100 g, 16 % N | Domalski \[1\]; Choi and Okos \[2\] |
| Soybean Soluble Sugars | $\ce{C12H22O11}$ | sucrose units; Choi and Okos \[2\] |
| Soybean Fibre | $\ce{C6H10O5}$ | cellulose units; Choi and Okos \[2\] |
| Soybean Ash | $\ce{K2O}$ | lumped minerals; Choi and Okos \[2\] |
| Squalene | $\ce{C30H50}$ | vapor pressure of Zafar and Chickos \[3\] |
| alpha-Tocopherol, gamma-Tocopherol | $\ce{C29H50O2}$, $\ce{C28H48O2}$ | boiling points of Damaceno et al. \[4\] |
| beta-Sitosterol | $\ce{C29H50O}$ | vapor pressure by analogy (to be checked) |
| Linoleic and Linolenic acid (Wilson-Chickos) | $\ce{C18H32O2}$, $\ce{C18H30O2}$ | vapor pressure of Wilson and Chickos \[5\] |
| Soybean Phosphatides | PC, PE, PI and PA mix | soybean lecithin, AOCS \[6\] |
| Soybean Sodium Soaps | sodium linoleate |  |
| Caustic Soda, Phosphoric Acid, Sodium Phosphate | $\ce{NaOH}$, $\ce{H3PO4}$, $\ce{Na3PO4}$ | NBS 1982 \[7\] |
| Bleaching Earth | $\ce{Al2Si4O10(OH)2}$ | acid-activated bentonite |



- **Meal solids:** the protein, the soluble sugars, the fibre and the ash take the heat capacity and density polynomials of Choi and Okos \[2\]. They are always solid, and they don’t react in the plant.

- **Fatty acids:** the ChemSep linoleic and linolenic acids give 2.40 and 2.26 times the vapor pressure of Wilson and Chickos \[5\] at 250 °C, which matters in the deodorizer. The two Wilson-Chickos copies carry the corrected curve, and every other property is the ChemSep one. If a flowsheet has both copies, the stream composer and the blocks use the corrected one.

- **Phosphatides:** one ppm of phosphorus is 25.13 ppm of Soybean Phosphatides, against the factor of about 25 of AOCS \[6\]. They are a non-volatile lipid.

- **Refining chemicals:** the soap, the caustic soda, the acid, the phosphate and the bleaching earth are always solid, so the flash keeps them out of the phase equilibrium. The electrolyte database already has *Sodium Hydroxide* and *Trisodium Phosphate*, so these files take other names.

- **Glycerol** comes from ChemSep. The neutralizer and the bleacher need it when they saponify or hydrolyze oil.

