# Industrial pretreatment

The **API Oil-Water Separator** designs the channels by API 421 (or rates a given geometry): the rise velocity of the design droplet,


\[
V_{t}=\frac{g\left(\rho_{w}-\rho_{o}\right)d^{2}}{18\,\mu},
\]


a horizontal velocity of 15 $V_{t}$ (at most 15 mm/s), the turbulence and short-circuit factor and the area. The oil leaves by a log-normal droplet distribution (median 400 $\mu$m by default) above the cut diameter and in proportion below it.

The **Dissolved Air Flotation** finds the recycle flow for a set air to solids ratio,


\[
\frac{A}{S}=\frac{1.3\,s_{a}\left(fP-1\right)R}{S_{a}\,Q},
\]


with the air solubility $s_{a}$ from Henry’s law, and removes TSS, oil and particulate COD with or without coagulant. The **Chemical Dosing** adds ferric chloride, ferric sulfate, alum, oxidized ferrous sulfate or lime by dose or by molar ratio to the phosphate; the phosphate removal follows $1-e^{-k\,MR}$ with $k=1.96$ for iron (98 % at a ratio of 2, US EPA 2010) and 1.30 for aluminium, the alkalinity falls by 3 eq per mol of metal, and the precipitates go to the metal phosphate and hydroxide states of ASM2d. The **pH Neutralization** finds the dose of NaOH, lime, $\ce{H2SO4}$, HCl or $\ce{CO2}$ for a target pH (or the pH for a dose) from the carbonate system of the stream. The **Equalization Tank** mixes up to four inlets; its level and concentrations matter in dynamic mode.

