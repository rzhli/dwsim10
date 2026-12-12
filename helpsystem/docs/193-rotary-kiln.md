# Rotary Kiln

The Rotary Kiln finishes the calcination and burns the hot meal to clinker with its fuel, the primary air, the secondary air and the false air of the hood.

**Clinker phases:** the block uses the Bogue stoichiometry in moles. The iron goes to C4AF (to C2F when it exceeds the alumina), the rest of the alumina to C3A, the free lime is set aside as a share of the clinker, and the lime left goes to C3S and C2S. Lime beyond three CaO per SiO2 stays free, and silica beyond the lime stays as quartz; the block warns in both cases. Magnesia stays as periclase. The results give the phases, the lime saturation factor, the silica and alumina moduli and the heat of the kiln reactions.

**Melt heat:** at 1450 °C about a quarter of the clinker is liquid. The open sources don’t give the enthalpy of that liquid, and the CEMCAP cooler balance needs more heat than the solid phases hold at 1450 °C. The block therefore carries an empirical melt heat per kg of clinker (348 kJ/kg fitted to the CEMCAP cooler); the kiln supplies it and the Grate Cooler gets it back.

**Heat balance:** in the default mode the block writes the fuel flow for a set kiln gas temperature, with the clinker leaving at a set temperature; in the other mode it finds the kiln gas temperature for the fuel flow.

