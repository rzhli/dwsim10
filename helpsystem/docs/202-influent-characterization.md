# Influent characterization

The **Wastewater Influent** block writes the fractions of a wastewater from its analysis: COD, filtered COD, BOD$_5$, TSS, TKN, ammonia, nitrate, total phosphorus and phosphate, alkalinity, pH, dissolved oxygen, sulfate and fecal coliforms. It splits the COD by a fraction set:

- **BSM1:** the fractions of the BSM1 average influent; at its default values the block writes the BSM1 influent exactly;

- **STR 9:** the typical primary effluent of the IWA ASM2d report, with 40 % of the readily biodegradable COD as acetate;

- **STOWA:** the soluble inerts from the filtered COD of the effluent and the biodegradable split from the BOD (STOWA 1996);

- **User:** the shares that the user enters.

With ASM1 the organic nitrogen is a soluble and a particulate state; with ASM2d the fractions carry fixed N and P contents, and the block warns when the totals fall below what the organic fractions hold. The inorganic solids are the TSS less 0.75 g per g of particulate COD. The inorganic carbon follows from the alkalinity and the pH; when they imply more dissolved $\ce{CO2}$ than water saturated with pure $\ce{CO2}$ holds (about 34 mmol/L at 25 C), the block warns, because a low pH that comes from organic acids belongs to the COD.

