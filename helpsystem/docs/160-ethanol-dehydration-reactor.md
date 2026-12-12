# Ethanol Dehydration Reactor

#### Reactions and rates

On acid alumina, ethanol dehydrates to ethylene directly and through diethyl ether, and small amounts of acetaldehyde, hydrogen, butenes, ethane and CO<sub>2</sub> form on the way. The block uses the nine power-law rates of Ovchinnikova et al. \[1\], fitted from 350 to 400 °C at 1.03 to 1.07 bar on a ground catalyst:



\[
w_j = k_j \prod_i P_i^{n_{ij}}\,\beta_j,\qquad k_j = k_{0j}\exp\left(-\frac{E_j}{RT}\right)
\]


with the partial pressures in atm and $w_j$ in mol/(kg<sub>cat</sub> s).







|  | Reaction | Rate | $k_{0j}$ | $E_j$ (kJ/mol) |
|:---|:---|:---|:---|:---|
| R1 | $\ce{C2H5OH <=> C2H4 + H2O}$ | $k_1 P_E$ | 1.412e10 | 141.5 |
| R2 | $\ce{2 C2H5OH <=> (C2H5)2O + H2O}$ | $k_2 P_E^2$ | 7.434e9 | 125.1 |
| R3 | $\ce{(C2H5)2O -> 2 C2H4 + H2O}$ | $k_3 P_D$ | 1.587e4 | 52.1 |
| R4 | $\ce{C2H5OH -> CH3CHO + H2}$ | $k_4 P_E$ | 2.069e7 | 119.7 |
| R5 | $\ce{2 C2H4 -> C4H8}$ | $k_5 P_{C2}^2$ | 0.9027 | 63.6 |
| R6 | $\ce{(C2H5)2O -> C4H8 + H2O}$ | $k_6 P_D$ | 9.041e5 | 95.2 |
| R7 | $\ce{CH3CHO + 3 H2O -> 2 CO2 + 5 H2}$ | $k_7 P_A P_W^3$ | 0.0195 | 1.0 |
| R8 | $\ce{C2H4 + H2 -> C2H6}$ | $k_8 P_{C2} P_H$ | 0.2254 | 1.0 |
| R9 | $\ce{C3H7OH -> C3H6 + H2O}$ | $k_9 P_P$ | 1.331e9 | 120.0 |



The factor $\beta_j=(1+a_jP_P)/(1+b_jP_P)^2$, with $a_j$ and $b_j$ of the Arrhenius form, describes how the propanols of fusel oil inhibit every rate \[1\]; it is 1 without them. Propylene forms from 1-propanol and from isopropanol with the same constants. Any butene isomer stands for the butenes.

**Reversibility:** R1 and R2 are reversible:


\[
w_1 = k_1\beta_1\left(P_E - \frac{P_{C2}P_W}{K_1}\right),\qquad
w_2 = k_2\beta_2\left(P_E^2 - \frac{P_DP_W}{K_2}\right)
\]


The equilibrium constants come from the NIST WebBook formation enthalpies, entropies and ideal gas heat capacities, fitted from 450 to 900 K within 0.0007 in $\ln K$ (1 bar standard state):


\[
\ln K_1 = 5.627532 - \frac{5195.3581}{T} + 1.604540\ln T - 1.444183\times10^{-3}\,T
\]




\[
\ln K_2 = -17.876046 + \frac{3362.6183}{T} + 2.284726\ln T - 1.255468\times10^{-3}\,T
\]


$K_1$ is 2869 at 450 °C, so the dehydration to ethylene goes to completion, while $K_2$ is 2.5 and the ether stays near its equilibrium.

**Water above the fitting range:** R7 is third order in water, and the data reach only about 0.6 atm of water. Above that pressure the block keeps the water term at its value at 0.6 atm. If the cube were extrapolated, a bed diluted with 3 kg of steam per kg of ethanol at 8.6 bar would turn most of its ethylene into ethane through R7 and R8.

#### Effectiveness factor

The rates are intrinsic, and a commercial pellet works under internal diffusion control. Each reactant $s$ gets one effectiveness factor from a generalized Thiele modulus with its total consumption, and all its reactions share it, because they all see the same depleted concentration inside the pellet:


\[
\phi_s = L_c\sqrt{\frac{n_s+1}{2}\,\frac{\rho_p\sum_j(-\nu_{sj})w_j}{D_{e,s}\,C_s}},\qquad
\eta_s = \frac{\tanh\phi_s}{\phi_s}
\]


$L_c$ is the volume of the pellet over its surface (sphere, cylinder or ring), $\rho_p$ the pellet density, $C_s$ the concentration at the surface and $n_s$ the rate-weighted order. The effective diffusivity combines the Fuller molecular diffusivity in the mixture and the Knudsen diffusivity in pores of diameter $d_p$:


\[
D_{e,s} = \frac{\varepsilon_p}{\tau}\left(\frac{1}{D_{m,s}} + \frac{1}{D_{K,s}}\right)^{-1},\qquad
D_{K,s} = \frac{d_p}{3}\sqrt{\frac{8RT}{\pi M_s}}
\]


The permeability factor $\varepsilon_p/\tau$ is 0.2, as in the grain model of \[1\]. The default pore diameter of 200 nm reproduces the conversions that \[1\] report for their multitubular reactor, and it stands for the macropores between the grains of shaped alumina. With one factor per reaction instead of one per reactant, the slow acetaldehyde reaction ran at full speed while diffusion limited the dehydration, and the by-products came out tenfold too high.

**By-product activity:** A factor multiplies R4 to R8. It is 1 for the intrinsic kinetics, and 0.45 by default, which reproduces the 98.1 % ethylene selectivity of the multitubular design of \[1\]. Adiabatic beds diluted with steam at several bar need about 0.1, fitted to example 13 of US 4,232,179 \[5\]. A catalyst activity factor multiplies all the rates, for a bed later in its campaign.

#### Bed

The block integrates a one-dimensional pseudo-homogeneous bed along its length with an adaptive Dormand-Prince method:


\[
\frac{dF_i}{dz} = \rho_bA\sum_j\nu_{ij}\eta_jw_j,\qquad
\frac{dT}{dz} = \frac{\rho_bA\sum_j(-\Delta H_j)\eta_jw_j + q}{\sum_iF_iC_{p,i}}
\]


The heats of reaction come from the formation enthalpies and the ideal gas heat capacities of the property package. The pressure follows the Ergun equation with the diameter of a sphere of the same volume over surface. In the three modes, $q$ is as follows:

- **Adiabatic bed:** $q=0$.

- **Isothermal bed:** the bed stays at the feed temperature, and the block reports the duty.

- **Heated tubes:** $q = N_t U\pi d_t(T_m-T)$, with the wall coefficient of Li and Finlayson (1977) on the bed side ($h_wd_p/\lambda = 0.17Re^{0.79}$ for spheres, $0.16Re^{0.93}$ for cylinders and rings) in series with a shell-side coefficient.

The catalyst comes from its mass, the WHSV (kg of ethanol per kg of catalyst per hour) or the LHSV (m<sup>3</sup> of liquid ethanol at 20 °C per m<sup>3</sup> of bed per hour), and the bed diameter gives the height. The bed integrates an ideal gas, and the outlet is written with a PH flash at $H_{out}=H_{in}+Q-\sum_i\Delta F_i\Delta_fH_i$, so that the flowsheet energy balance of the package closes exactly.

The results are the ethanol conversion, the ethylene yield, the selectivities on the C<sub>2</sub> basis, the propanol conversion, the outlet, lowest and highest temperatures, the duty, the wall coefficient, the catalyst mass, the bed volume and size, the WHSV and LHSV, the pressure drop, the effectiveness factor of R1 at the inlet and at the outlet, and the approach to the ether equilibrium. A note warns when the bed runs outside 350 to 400 °C.

#### Checks







| Case | Block | Reference |
|:---|:---|:---|
| Laboratory PFR, 400 °C, 1.112 g: ethylene yield | 89.6 % | 88.5 % \[1\] |
| Same, 0.3 mol % C3 alcohols: ethylene selectivity | 97.6 % | 97.6 % \[1\] |
| Multitubular reactor, row 1: conversion, yield | 99.06, 97.20 % | 99.0, 97.2 % \[1\] |
| Multitubular reactor, row 2: conversion, yield | 99.92, 97.87 % | 99.9, 98.0 % \[1\] |
| Pilot tube: conversion, selectivity | 99.9, 98.1 % | 98.9, 98.6 % \[3, 4\] |
| US 4,232,179 example 13: outlet | 357 °C | 360 °C \[5\] |
| US 4,232,179 example 16, reactor 2: outlet | 352 °C | 360 °C \[5\] |
| Four-bed 200 kt/y train: conversion, yield | 99.23, 98.26 % | 99.86, 98.49 % \[2\] |



The pilot tube used another alumina, which reacts along its whole length, while the alumina of \[1\] finishes the reaction in the first 0.2 m. The block therefore places the cold spot right (in the first fifth of the tube) but makes it 28 K deeper. Every case closes its mass, carbon and energy balances.

