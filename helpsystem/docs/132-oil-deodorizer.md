# Oil Deodorizer

The oil is stripped with steam under vacuum. Each lipid (free fatty acids, tocopherols, sterols, squalene and, very little, the triglycerides) and the hexane follow Bailey’s equation with the vapor pressure of the property package:

- **Cross-flow trays**, with sparge steam on each tray: $\ln(x_{in}/x_{out}) = E\,A\,(P^{sat}/P)\,(S/O)$, where $S/O$ is the moles of steam per mole of oil;

- **Counter-current stages**, a packed or tray column: the Kremser equation with the stripping factor $E\,A\,(P^{sat}/P)\,(V/L)$.

$E$ is the vaporization efficiency (0.5 by default, 0.3 to 0.7 in AOCS) and $A$ the activity coefficient of the volatiles (1). The vapour takes the stripped compounds, the water and the neutral oil carried over (0.1 % of the oil). The trans isomers of linolenic and linoleic acid aren’t compounds, so the block reports them from first-order rates that reproduce Henon et al. \[20\] at 270 °C. The vacuum system adds the motive steam and the power of the EU BREF systems \[21\], or nothing when it is set to *None*.

The block reports the free fatty acids in and out, the stripping steam, the tocopherol and sterol retention, the distillate with its FFA and neutral oil, the yield, the trans isomers, the heat duty, the motive steam, the vacuum power, the steam heats and the oil holdup.

For the bleached oil of Medina-Juárez \[19\] at 250 °C, 3 mbar and 1 % steam in 4 counter-current stages, the deodorized oil keeps 0.026 % FFA and 577 ppm of tocopherols, with 1.33 % of trans fatty acids. The distillate is 0.76 % of the oil, within the 0.3 to 1.0 % of AOCS.

#### As an oil stripper {#as-an-oil-stripper-.unnumbered}

With the counter-current mode, the vacuum system set to *None* and a low efficiency, the block is the oil stripper of a crushing plant. Fitted to the stripper of a Brazilian plant described by Paraíso et al. \[22\], 7490 kg/h of oil with 2 % hexane stripped to 1360 ppm in two stages, $E$ is 0.056 with the package activity coefficient of hexane (2.0). Equilibrium stages would leave only 6 ppm, so the plant is limited by mass transfer.

