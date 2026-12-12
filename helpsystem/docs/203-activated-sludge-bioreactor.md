# Activated Sludge Bioreactor

#### Tanks and kinetics

The block holds one to ten completely mixed tanks in series. Each tank $t$ follows


<a id="eq:ww-tank"></a>

\[
\frac{dC_{t}}{dt}=\frac{Q_{t}}{V_{t}}\left(C_{t,in}-C_{t}\right)+r\left(C_{t}\right)+K_{L}a_{t}\left(S_{O}^{*}-S_{O,t}\right)\tag{1}
\]


where the transfer term only applies to the oxygen. A tank is anoxic, aerated with a set $K_{L}a$, or held at a dissolved oxygen set point; at a set point the block finds the transfer that holds it,


\[
K_{L}a=\frac{Q\left(S_{O}-S_{O,in}\right)+\mathrm{OUR}\,V}{V\left(S_{O}^{*}-S_{O}\right)}.
\]


The internal recycle takes mixed liquor from the last tank to a chosen tank (the first anoxic tank of a nutrient removal plant), and the return sludge enters the first tank.

The rates $r$ come from ASM1 (Henze et al. 1987, in the form of BSM1, with the BSM parameters at 15 C or the Henze set at 20 C, corrected by the BSM temperature law), or from ASM2d (Henze et al. 2000, STR 9), with biological phosphorus removal and the precipitation of phosphate on metal hydroxide. The block builds the ASM2d stoichiometry from the continuity of COD, N, P and charge, so a calibrated yield or content keeps the balances closed, and it writes the anoxic rates of the phosphorus organisms with the switch $K_{O}/(K_{O}+S_{O})$, which stays finite in an anaerobic tank. The nitrifiers can be slowed by phenol and sulfide in the inlet through non-competitive inhibition terms ($K_{I}$ 7 mg/L for phenol, so that 3 mg/L cuts nitrification by 30 % as the CWW BREF reports, and 5 mg S/L for sulfide).

#### Clarifier

With the clarifier inside, the block includes the ten-layer clarifier of Takacs et al. (1991) as used in BSM1. The settling velocity is


\[
v_{s}=\max\left[0,\min\left(v_{0}',\,v_{0}\left(e^{-r_{h}\left(X-X_{min}\right)}-e^{-r_{p}\left(X-X_{min}\right)}\right)\right)\right],\qquad X_{min}=f_{ns}X_{f}
\]


and the layers above the feed carry the clarification flux only while the layer below holds less than the threshold $X_{t}$. The block smooths this switch over 2 g/m3 and the minimum of two fluxes over 0.05 g/(m$^{2}$ d), which doesn’t change a layer away from the threshold and keeps the Newton iterations from chattering. The particulate fractions of the underflow and of the effluent keep the proportions of the feed, as in BSM1. An ideal clarifier with set soluble, particulate and waste shares is the other option.

#### Aeration, energy and emissions

The air flow follows from the oxygen transferred, the standard oxygen transfer efficiency per metre of submergence, $\alpha$, $\beta$, the fouling factor and the temperature, and the blower power from the adiabatic compression to the submergence plus the diffuser loss,


\[
P=\frac{\dot m_{air}RT_{1}}{0.283\,M_{air}\,\eta}\left[\left(\frac{p_{2}}{p_{1}}\right)^{0.283}-1\right].
\]


The power port carries the blower power plus the BSM pumping energy. The block also gives the aeration and pumping energies of BSM, the effluent quality index, the sludge age, the F/M ratio and the sludge production, and it estimates the greenhouse gases with the IPCC 2019 Tier 1 factors that the user can replace:


\[
\dot m_{N_{2}O}=EF\cdot\frac{44}{28}\,N_{in},\qquad\dot m_{CH_{4}}=MCF\cdot B_{o}\left(\mathrm{COD}_{in}-\mathrm{COD}_{sludge}\right)
\]


with $EF=0.016$ kg $\ce{N2O}$-N/kg N, $MCF=0.03$ for a centralised aerobic plant and $B_{o}=0.25$ kg $\ce{CH4}$/kg COD.

#### Solution

The steady state comes from a pseudo-transient continuation: implicit Euler steps with a growing time step, each solved by Newton with a finite-difference Jacobian, and a last Newton solve of the steady equations. The steps follow the start-up of the plant, so the solution stays on the branch with biomass. If a biomass washes out on the way, the block puts it back when a seed of it would grow at the solution. The block keeps its last state in the file, so a later solve starts from it.

