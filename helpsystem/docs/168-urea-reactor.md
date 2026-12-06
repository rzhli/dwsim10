# Urea Reactor

The feeds mix at the bottom and rise through stirred tanks in series of equal liquid volume (10 by default). In each tank the liquid and the gas are at phase equilibrium with the urea package, while carbamate dehydrates to urea at the rate of Kummel et al. \[5\]:


\[
r = k_1 c_T x_c \left(1-\frac{Q}{K}\right),\qquad
k_1 = 2.5\times10^{8}\exp\left(-\frac{100\ \mathrm{kJ/mol}}{RT}\right)\ \mathrm{s^{-1}}
\]


where $x_c$ is the CO<sub>2</sub> of the liquid that isn’t urea, $Q$ is the activity quotient of $\ce{NH2COO- + NH4+ <=> urea + H2O}$ on the speciated liquid and $K$ is its equilibrium constant. Biuret forms at the rate of Shen \[6\], with a factor for plant data. Each tank closes its energy balance with the DWSIM formation enthalpies, and the reactor runs adiabatic, with the duty of an energy stream or at a fixed outlet temperature. The block also serves as the pool condenser of a CO2 stripping plant.

**Checks:** With a very large volume, the reactor gives the equilibrium conversion of each published effluent at its temperature. Industrial reactors keep their conversion at about 90 to 97 % of that equilibrium.







| Effluent | Published | Equilibrium | Approach |
|:---|:---|:---|:---|
| EFMA CO<sub>2</sub> stripping, 183 °C, N/C 2.95 | 60 % | 65.9 % | 91.0 % |
| EP 0 435 008, 183 °C, N/C 2.8 | 57 % | 64.3 % | 88.7 % |
| US 4,321,410, 195 °C, N/C 3.89 | 69.6 % | 72.0 % | 96.7 % |
| US 5,763,660 Example 1, 188 °C | 73.3 % | 77.9 % | 94.1 % |



A reactor of 100 m<sup>3</sup> at 140 bar and 183 °C, fed like a 2000 t/d CO2 stripping reactor, reaches 58.7 % conversion (EFMA 60 %) with 25.1 min of liquid residence (BREF 20 to 30 min).

