# SSF Fermenter

The block ferments a liquefact with simultaneous saccharification and fermentation, as one batch for the fermentation time or as a cascade of stirred tanks. The liquefact and, when it is a stream of the flowsheet, the yeast and nutrients enter; the beer and the $\ce{CO2}$ vent leave, and the heat duty (negative for cooling) closes the energy balance.

**Kinetics:** the concentrations are in g/L of liquid at 20 °C, with the carbohydrates as glucose.

- The glucoamylase hydrolysis is first order in each chain pool, with competitive inhibition by glucose, $h = \mathrm{dose}/(1 + G/K_i)$. The starch and the dextrins go to glucose, and a share $\phi$ of the dextrins goes through maltose.

- The yeast makes ethanol at $q_p = q_{p,\max}\,G/(K_s + G)\,f(E)$ per g of cells. The ethanol window of Murthy \[11\] gives $f = 1$ below 95 g/L, falling linearly to 0 at 150 g/L, and the $\ce{CO2}$ is stoichiometric.

- Glycerol, succinic and lactic acid are fixed yields on the ethanol.

- The batch starts with a pitch of 1 g/L of cells. When the feed brings less, the block grows the difference on the glucose of the mash.

The rate constants come from a fit to the sugars of Kumar and Singh \[12\] over 72 h at 30 % solids and 32 °C:







| Constant | Value |
|:---|:--:|
| Dextrin, maltotriose and maltose hydrolysis | 0.522, 0.345 and 0.235 1/h |
| Dextrins through maltose, $\phi$ | 53.4 % |
| Glucose inhibition, $K_i$ | 197 g/L |
| Ethanol production, $q_{p,\max}$ (pitch 1 g/L) | 4.47 g/(g h) |
| Glycerol yield | 0.0992 g/g of ethanol |



The data only fix $q_{p,\max}$ times the yeast mass, so the growth rate is zero by default and the pitch is an assumption.

**Heat:** the heats of reaction at 25 °C come from the reaction extents on the anchored enthalpies: 4.31 kJ/mol per bond hydrolysed, 67.9 kJ per mol of glucose fermented to ethanol and $\ce{CO2}$ (737 kJ per kg of ethanol), and 65.9, 101.3 and 163.7 kJ per mol of glucose to glycerol, lactic acid and succinic acid. The water closes the mass balance of the lumped yields.

#### Inputs {#inputs-5-.unnumbered}

- **Operation:** batch, with the fermentation time (60 h by default) and the turnaround time, or a continuous cascade, with the number of tanks and the residence time.

- **Fermentation temperature** (32 °C), **yeast pitch** and **working fill**.

- **Kinetics:** the glucoamylase dose factor, relative to the dose of Kumar and Singh, and every fitted constant, the growth rate and the ethanol window.

- **Yields** of glycerol, succinic acid and lactic acid.

#### Results {#results-24-.unnumbered}

The block reports the ethanol of the beer in g/L and % v/v, the glucose, dextrins and glycerol left, the starch left, the ethanol and $\ce{CO2}$ made, the ethanol lost with the vent, the efficiency against the theory, the glucose peak and the time to 1 g/L of glucose, the heat of reaction and its value per kg of ethanol, the heat duty and the fermenter volume. The notes give the sugars and the ethanol every 12 h of the batch.







| Check | Block | Reference |
|:---|:---|:---|
| Ethanol and glycerol at 72 h | and 13.8 g/L | as measured \[12\] |
| Glucose, mean and largest deviation | and 7.6 g/L | Kumar and Singh \[12\] |
| Plant start of Dai and Hahn, ethanol at 60 h | g/L | about 135 g/L \[14\] |
| 32 % solids liquefact, 72 h | % v/v, 93.9 % of theory | % v/v, 92 % \[13\] |
| Heat removed per kg of ethanol | kJ | kJ for the fermentation alone |



