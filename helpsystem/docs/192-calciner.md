# Calciner

The Calciner is the precalciner with its cyclone. The meal from the preheater calcines in the kiln gas and the tertiary air, where the calciner fuel burns.

**Specification:** the user sets the degree of calcination of the hot meal, the share of its calcium that isn’t carbonate any more (94 % by default). The block calcines what the meal and the dust still carry up to that degree. A share of the entering carbonate would overshoot it, because the dust that rises from the calciner cyclone brings lime back into the meal. The other carbonates and kaolinite decompose, and a set share of the free silica can form belite.

**Heat balance:** in the default mode the block writes the fuel flow that holds the outlet temperature (the heat balance is linear in the fuel flow at fixed reactions); in the other mode it takes the fuel flow and finds the temperature. If the air leaves the fuel short of oxygen by less than half of what it needs, the block still writes its outlets, warns on the flowsheet and reports the shortfall, so that a recycle can pass through a short state; a larger shortfall stops it.

