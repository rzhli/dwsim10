# Caustic Wash Tower

#### Model

The gas enters below the bottom stage and the caustic above the top stage. On each stage $j$ the CO<sub>2</sub> of the gas moves toward the CO<sub>2</sub> pressure over the liquid of that stage by the Murphree efficiency $E$, on the mole ratio of CO<sub>2</sub> to the inert gas:


\[
Y_j = Y_{j+1} + E\left(Y^*_j - Y_{j+1}\right)
\]


The unknowns are the carbon of the liquid that leaves each stage. The block runs a few damped substitutions and then Newton with a finite-difference Jacobian. Substitution alone oscillates once the caustic is spent.

**Speciation:** $Y^*_j$ comes from the speciation of Na<sup>+</sup>, H<sup>+</sup>, OH<sup>-</sup>, $\ce{CO3^{2-}}$, $\ce{HCO3^-}$ and dissolved CO<sub>2</sub> in the water of the stage. The charge balance


\[
m_{Na} + m_H = m_{OH} + m_{HCO3} + 2m_{CO3}
\]


is solved on $\log a_H$, with the carbon balance and the equilibria


\[
K_w = \frac{a_Ha_{OH}}{a_w},\quad K_1 = \frac{a_Ha_{HCO3}}{a_{CO2}a_w},\quad
K_2 = \frac{a_Ha_{CO3}}{a_{HCO3}},\quad K_H = \frac{m_{CO2}}{P_{CO2}}
\]


The constants are the analytical expressions of the USGS PHREEQC database (phreeqc.dat), which for the carbonate system are those of Plummer and Busenberg \[6\]. At 25 °C they give $\log K_w=-14.00$, $\log K_1=-6.352$, $\log K_2=-10.329$ and $\log K_H=-1.468$. The activity coefficients of the ions and the activity of the water come from the Extended UNIQUAC model of the Plus electrolyte package, with the Thomsen \[7\] parameters of its database. Dissolved CO<sub>2</sub> takes an activity coefficient of 1.

**Streams:** The streams carry the apparent compounds Sodium Hydroxide, Sodium Carbonate and Sodium Bicarbonate, with dissolved CO<sub>2</sub> and water; Peng-Robinson keeps the salts in the liquid. Without a Sodium Bicarbonate compound, the block writes each 2 mol of bicarbonate as 1 mol of carbonate with CO<sub>2</sub> and water. The washed gas leaves saturated over the top stage. The other compounds of the gas don’t dissolve. Both outlets leave at one temperature from the energy balance with the heat of reaction, and the stages run at that temperature.

**Results:** The block reports the CO<sub>2</sub> in and out (ppm mol and mass), the NaOH fed and consumed, the NaOH over the stoichiometric 2 mol per mol of CO<sub>2</sub>, the free NaOH, carbonate and bicarbonate of the spent caustic, the pH of the top and bottom stages, the CO<sub>2</sub> in equilibrium with the top stage, the heat of reaction, the water that the gas takes, and the tower diameter (capacity factor) and height.

#### Why a block

The Plus Extended UNIQUAC package can’t carry the gas of a green ethylene plant through a DWSIM absorption column, for two reasons. Its Henry table doesn’t include ethylene, so the package would treat ethylene as a dissolved neutral species. With ethylene registered, the flash of the crude ethylene (99.8 % ethylene, 30 kg/h of water, 21.8 bar) doesn’t converge. The block keeps the gas on the flowsheet package and uses the electrolyte model for the liquid only.

#### Checks

- The four equilibrium constants match the log_k values of phreeqc.dat at 25 °C within 0.006, and $K_2$ matches the expression of \[6\] at 10, 40 and 80 °C.

- A 0.01 mol/kg NaHCO<sub>3</sub> solution has a pH of 8.25, against $(pK_1+pK_2)/2=8.34$.

- The caustic tower of Maia \[2\] (756 ppm of CO<sub>2</sub> at 21.8 bar, 5 stages, 0.10 t/h of NaOH) comes out at 1.84 ppm against 2.05 ppm, with the stage efficiency of 70 % fitted to it. The NaOH is 3 times the stoichiometric amount, and a third of it reacts.

- With less sodium than CO<sub>2</sub>, the caustic is spent into bicarbonate and the CO<sub>2</sub> breaks through (233 ppm mol).

- Sodium, carbon, mass and energy close in every case.

