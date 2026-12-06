# Compounds

The plant takes sucrose, glucose and fructose from FoodProp, and water, ethanol, methanol, acetaldehyde, ethyl acetate, hexanal, octanal and decanal from ChemSep. The compounds that the databases don’t have are in the additional compounds folder, with the tag *Orange*:







| Compound | Formula | Kind | Vapour pressure |
|:---|:---|:---|:---|
| d-Limonene | $\ce{C10H16}$ | liquid | Stejfa et al. and Clara et al. \[1, 2\] |
| alpha-Pinene | $\ce{C10H16}$ | liquid | NIST WebBook Antoine |
| Myrcene | $\ce{C10H16}$ | liquid | NIST WebBook Antoine |
| Valencene | $\ce{C15H24}$ | liquid | to be checked (Joback boiling point) |
| Linalool (aroma) | $\ce{C10H18O}$ | liquid | Zaitsau et al. and Clara et al. \[2, 3\] |
| Ethyl butyrate | $\ce{C6H12O2}$ | liquid | NIST WebBook Antoine |
| Citric acid (juice) | $\ce{C6H8O7}$ | dissolved | non-volatile |
| Orange Juice Non-Sugars | per 100 g | dissolved | non-volatile |
| Orange Pulp Solids | $\ce{C6H10O5}$ | solid | non-volatile |



- **Oil and aroma liquids:** each one is a ChemSep record of a similar compound (p-cymene for the terpenes, 1-decanol for linalool, n-butyl acetate for ethyl butyrate) with the identity, the vapour pressure, the critical constants, the heat of vaporization, the density and the formation enthalpy replaced. The vapour pressure is DIPPR equation 101 fitted to the data of each source, within 3 % rms. FoodProp already has Limonene, Linalool and Beta-myrcene without vapour pressure constants, so these compounds take other names.

- **Citric acid:** the formation enthalpy of the solid ($-$<!-- -->1543.8 kJ/mol), its heat capacity (226.51 J/(mol K) at 300 K) and its density (1665 kg/m$^3$) come from the NIST WebBook and the CRC Handbook.

- **Juice non-sugars:** the soluble solids that are neither sugars nor citric acid, the amino acids and the minerals, lumped per 100 g in the proportion of the protein and the ash of raw orange juice (USDA).

- **Pulp solids:** the cell walls of the pulp, the rag and the peel, as anhydroglucose units with the fibre properties of Choi and Okos \[4\]. They are always solid and don’t count in the Brix.

