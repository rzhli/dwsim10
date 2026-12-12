# AN Neutralizer

The ammonia, the nitric acid and any recycle solution or water mix in the neutraliser, and $\ce{NH3 + HNO3 -> NH4NO3}$ converts the limiting feed to the conversion set in the block. The reaction heat comes from the enthalpies of the package and the DWSIM formation enthalpies. Adiabatic, the solution boils at the neutraliser pressure, and the water leaves as steam with the ammonium nitrate of the dissociation and the free ammonia. With a fixed outlet temperature, the energy stream receives the heat.

The block reports the AN produced and its strength, the steam and the steam per t of AN, the NH<sub>3</sub>, HNO<sub>3</sub> and AN of the steam, the NH<sub>3</sub> and nitrogen lost per t of AN, the free acid or ammonia of the solution, its water activity, the crystallization temperature and the margin to it, the heat duty and, with a volume, the residence time. It warns above the temperature limit (180 °C by default), when the solution turns acidic and when the margin to crystallization is small (10 K by default).

**Checks:** The checks are the validation cases of the sources:

- **US 4,645,656 loop:** 5.31 t/h of NH<sub>3</sub> and 36.46 t/h of 54 % acid at 65 °C with 299.52 t/h of the 59.86 % solution at 155 °C leave at 177.7 °C (patent 180 °C) and 59.85 %. The patent writes 4.6 bar for the loop, but at 4.6 bar that solution would boil (bubble point 5.98 bar), so the check runs at 10 bar.

- **BREF states:** At 4 bar with 55 % acid, the outlet is 176.3 °C and 74.9 % with the feeds at 25 °C, and 182.6 °C and 79.5 % with the feeds at 65 °C. The BREF state of 180 °C and 76 % lies between them, because the BREF doesn’t give the feed temperatures. A pipe reactor with 63 % acid at 60 °C gives 96.7 % at 1 atm (BREF 97 %).

- **Flashes of US 4,645,656, Table I:** A 180 °C solution flashed in one stage to 0.085 to 0.2 bar reaches 0.5 to 1.1 % above the printed strengths.

- **BREF plant at 4 bar with 60 % acid:** The neutraliser steam, less the preheat of the feeds and a 0.3 bar evaporator to 96 %, leaves 218 kg of 5 bar steam per t of AN, where the BREF gives a net 190 kg/t.

- **AP-42 nitrogen losses:** With stoichiometric feeds only the dissociation sends NH<sub>3</sub> into the steam (277 mg/kg at 4 bar). With 0.5 % excess NH<sub>3</sub> the neutraliser loses 1.0 kg of NH<sub>3</sub> per t, inside the 0.43 to 18 kg/t of AP-42 \[14\]. A 0.3 bar evaporator from 76 to 98 % loses at most 0.63 kg of NH<sub>3</sub> per t by the dissociation (AP-42: 0.27 to 16.7 kg/t).

