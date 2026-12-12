# Phosphoric Acid (H3PO4-H2O) package

**Liquid:** Water and Orthophosphoric Acid form a binary NRTL with pure liquid references:


\[
\tau_{ij} = a_{ij} + \frac{b_{ij}}{T} + c_{ij}\ln T,\qquad \alpha = 0.106
\]


H<sub>3</sub>PO<sub>4</sub> is one molecular compound, because its first dissociation constant is $7.1\times10^{-3}$ at 25 °C and the acid of the process is mostly undissociated. Free sulfuric acid counts as H<sub>3</sub>PO<sub>4</sub> in the NRTL, and both acids don’t vaporize. Fluorosilicic acid is a non-volatile solute on its aqueous formation enthalpy. CO<sub>2</sub>, HF, SiF<sub>4</sub> and the air follow Henry’s law or their vapour pressure, and fluorapatite, gypsum, hemihydrate, calcite, fluorite and quartz stay solid. Above 85 % H<sub>3</sub>PO<sub>4</sub> the acid forms polyphosphates, and the package warns.

**Enthalpy, density and viscosity:** The liquid enthalpy is the sum of liquid water (JANAF), liquid H<sub>3</sub>PO<sub>4</sub> and H<sub>2</sub>SO<sub>4</sub> (NBS 1982 with the JANAF heat capacities) and the excess enthalpy of the NRTL. The density and the viscosity follow the tables of a producer’s bulletin (after Van Wazer), with the temperature slope of Jiang et al. \[9\] above 80 %.







| Data | Points | Deviation |
|:---|:---|:---|
| Farr water pressures, 5 to 85 %, 25 to 100 °C | 35 | rms 2.4 % |
| Li (2017) boiling points | 15 | rms 0.30 K, the largest 0.61 K |
| Lang et al. (2014) boiling points | 112 | rms 1.5 K |
| NBS 1982 heats of solution, 0.5 to 100 H<sub>2</sub>O | 28 | within 0.3 kJ/mol |



**Checks:** 75 % acid boils at 131.6 °C under 1 atm against 133 °C (EFMA). 54 % acid boils at 85 °C under 19.2 kPa, and one effect from 28 to 54 % P<sub>2</sub>O<sub>5</sub> takes 1.90 t of 3 bar steam per t of P<sub>2</sub>O<sub>5</sub>, against about 2 t/t in UNIDO \[10\].

