# Ammonium Nitrate (NH4NO3-H2O) package

#### Liquid

Water and Ammonium Nitrate (AN) form one liquid from the dilute solution to the dry melt, with the pure liquids as references; below its melting point the melt is subcooled. A molecular NRTL missed the water activities by 5 to 10 %, because the dilute solution lowers the water activity as a salt that gives two ions, while the melt behaves as a molecular liquid. The package therefore speciates the salt into free ions and ion pairs,


\[
\ce{NH4+ + NO3- <=> NH4NO3}^{\circ},\qquad
K = \frac{x_{pair}}{x_+x_-} = \exp\left(K_A + \frac{K_B}{T}\right)
\]


with $K_A = 1.8867$ and $K_B = -0.13247$ K. For $n$ mol of AN in $n_w$ mol of water, the dissociated fraction $\alpha$ solves


\[
(K+1)\,n\,\alpha^2 + n_w\alpha - (n_w + n) = 0
\]


The free ions, the pairs and the water mix ideally, and the pure melt with its own pairing is the reference of AN, so $\ln a_{AN} = 2\ln(x_{ion}/x_{ion}^0)$. A Redlich-Kister series of four terms on the formula mole fractions adds the excess:


\[
\frac{g^E}{RT} = x_1x_2\sum_{k=0}^{3}\left(A_k + \frac{B_k}{T}\right)(x_1-x_2)^k
\]


Its excess enthalpy doesn’t depend on temperature, so the heat capacity of the solutions is the ideal one. An NRTL with temperature terms gave the 60 to 90 % solutions 4 J/(g K) at 150 °C, which is why the excess has this form.

#### Crystal and melt

The crystal is the NBS 1982 crystal ($-365.56$ kJ/mol, 151.08 J/(mol K), $c_p$ 139.3 J/(mol K)) with the transitions of Kiiski \[13\] on heating, each spread over 1 K so that a PH flash can stop inside a transition:







| Transition | T (°C) | Heat (J/mol) |
|:-----------|:-------|:-------------|
| IV to III  | 32.3   | 1473         |
| III to II  | 84.2   | 1241         |
| II to I    | 125.2  | 4210         |
| I to melt  | 169.6  | 5899         |



The melt heat capacity, 146.7 J/(mol K), comes from the fit. The liquid is saturated when $\ln a_{AN} = -(G_l - G_s)/RT$, and the flash then crystallizes AN until the liquid is saturated. Limestone and the other solid compounds stay solid, so a calcium ammonium nitrate mixture keeps its filler.

#### Vapour

**Ammonium nitrate:** NH<sub>4</sub>NO<sub>3</sub> leaves the liquid by its dissociation, $\ce{NH4NO3(l) <=> NH3(g) + HNO3(g)}$, with $K$ from the NBS 1982 gases and the melt. The vapour carries the pair as the AN compound. Free ammonia in the liquid lowers the HNO<sub>3</sub> pressure, since $p_{HNO3}(p_{HNO3} + p_{NH3}) = K a_{AN}$.

**Ammonia:** Free NH<sub>3</sub> follows Henry’s law (Sander, 2015) when it is dilute and its vapour pressure when it is pure, with


\[
\ln\gamma_{NH3} = \ln\frac{H}{P^{sat}}\,(1-x_{NH3})^2
\]


in between, so an ammonia feed stays a gas or a liquid as pure ammonia does. With Henry’s law alone, the gaseous ammonia feed of a neutraliser came out liquid and the loop of US 4,645,656 ran 12 K cold.

**Nitric acid:** HNO<sub>3</sub> doesn’t vaporize in this package. It dilutes the liquid ideally and carries the NBS 1982 heat of dilution of HNO<sub>3</sub> in $n$ H<sub>2</sub>O.

#### Regression and checks







| Data | Points | Deviation |
|:---|:---|:---|
| isopiestic water activities at 25 °C | 53 | rms 0.5 % |
| Campbell et al. (1956), 40, 60, 70 and 80 % | 29 | within 1.8 % |
| Campbell et al. (1956), 90 % | 7 | 9 to 10 % low |
| Othmer and Frohlich (1960) | 35 | rms 2.5 % |
| US 4,645,656 boiling states, 76.9 to 98 % | 4 | within 1.5 K |
| Linke (1965) solubility, 0 to 160 °C | 32 | within 0.7 % up to 70 °C, 1.0 to 1.4 % too soluble from 80 to 130 °C |
| NBS 1982 heats of solution, 3 to 20 H<sub>2</sub>O | 12 | within 0.42 kJ/mol |



The Campbell 90 % series and the patent state of 94.1 % at 121 °C don’t agree with each other, and the fit keeps the patent states, which come from a plant.

- **Boiling states:** The BREF neutraliser at 76 % and 180 °C boils at 4.22 bar (BREF 4 bar), and 73.5 % at 169.5 °C at 3.55 bar (BREF 3.5 bar).

- **Reaction heats:** NH<sub>3</sub>(g) and HNO<sub>3</sub>(l) to the crystal give -145.56 kJ/mol (NBS -145.35), and with 54 % acid to the solution -104.52 kJ/mol (US 4,645,656: about 104 MJ/kmol).

- **Crystallization:** The crystallization temperatures are 117.7, 133.2, 157.2 and 167.1 °C for 95, 97, 99 and 99.8 % AN, against 126, 141, 157 and 168 °C from Linke and Kiiski.

- **Melt to prills:** From a 175 °C melt to 30 °C solid, the AN releases 408 kJ/kg (about 420 kJ/kg estimated from the solid heat capacity).

- **Dissociation:** The pure melt holds 99, 161 and 402 Pa of each gas at 170, 180 and 200 °C. Over 97 % AN at 160 °C the vapour carries 1284 ppm (mol) of AN, and 0.1 % of free NH<sub>3</sub> brings that down to 9 ppm.

