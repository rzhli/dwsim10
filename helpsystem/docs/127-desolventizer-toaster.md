# Desolventizer-Toaster

The lex enters at the top and the sparge steam at the bottom, and the indirect steam of the tray jackets enters through an energy stream. The meal leaves at its outlet temperature with the residual solvent given, and the rest of the solvent leaves with the vapour. The top trays are wet with condensed steam, so the vapour leaves the dome saturated with water at the dome temperature. The sparge steam that doesn’t leave with the vapour condenses on the meal. The meal leaves at the lex pressure plus the pressure drop of the sparge tray, so its water stays liquid.

#### Inputs {#inputs-3-.unnumbered}

- **Specification:** the dome temperature, for which the block finds the indirect heat, or the indirect steam, for which it finds the dome temperature.

- **Meal outlet temperature** (105 °C) and **residual solvent in the meal** (ppm).

- **Sparge tray pressure drop** (0.5 bar; 0.35 to 0.70 bar in AOCS) and the latent heat of the indirect steam.

- **Sizing:** residence time, bulk density of the meal, number of trays, mean meal depth and drive power.

#### Results {#results-22-.unnumbered}

The block reports the meal moisture and residual solvent, the dome temperature, the water in the vapour, the steam condensed on the meal, the indirect heat and steam, the sparge steam per kg of solvent, the total steam per t of lex, the heat of the sparge steam above liquid water at 25 °C, the tray diameter, the shell height and the drive power. For the base case of Coletto et al. \[16\], the meal leaves with 17.94 % moisture, against about 18 % in the paper. The block stops at the toasting decks, so the drying decks of a modern DT are left to the dryer-cooler.

