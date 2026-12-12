# Phosphoric Acid Digester

The rock, the sulfuric acid, the recycle acid and any water mix in the attack tank. Calcite reacts first to calcium sulfate and CO<sub>2</sub>. The apatites react to the attack efficiency:


\[
\ce{Ca10(PO4)6F2 + 10 H2SO4 + 20 H2O -> 6 H3PO4 + 10 CaSO4.2H2O + 2 HF}
\]




\[
\ce{Ca10(PO4)6(OH)2 + 10 H2SO4 + 18 H2O -> 6 H3PO4 + 10 CaSO4.2H2O}
\]


with the hemihydrate as an option. The apatite that doesn’t react stays in the cake, so the attack efficiency carries the unattacked and the co-crystallised P<sub>2</sub>O<sub>5</sub> together. Of the HF released, a share leaves with the off-gas as SiF<sub>4</sub> while quartz is left, a share stays in the cake as CaF<sub>2</sub>, and the rest forms H<sub>2</sub>SiF<sub>6</sub> in the acid.

**Energy:** The block works adiabatic, with the duty of an energy stream, at a fixed temperature (the heat to remove goes to the energy stream), or with a vacuum flash cooler. With the flash cooler the block keeps the slurry at its temperature by evaporating water, and that vapour leaves with the off-gas at the boiling pressure of the liquid, $a_w P^{sat}(T)$.

**Hydrate boundary:** The block reports the temperature of the gypsum/hemihydrate boundary of its liquid,


\[
1.5\ln a_w = -\frac{\Delta H}{R}\left(\frac{1}{T}-\frac{1}{T_0}\right),\qquad
\Delta H = 17.15\ \mathrm{kJ/mol},\ T_0 = 373.15\ \mathrm{K}
\]


and warns when the chosen hydrate lies on the wrong side of it. It gives 96.6, 90.7, 80.4 and 61.1 °C at 10, 20, 30 and 40 % P<sub>2</sub>O<sub>5</sub>, against 99.8, 94.2, 81.7 and 58.7 °C read from EFMA \[11\].

**Checks:** Fluorapatite, 100 % H<sub>2</sub>SO<sub>4</sub>, water and quartz at 25 °C react to 30 % P<sub>2</sub>O<sub>5</sub> acid with a heat within 0.05 % of the NBS 1982 reaction enthalpy. At 82 °C the same digester removes 1.46 GJ/t of P<sub>2</sub>O<sub>5</sub>; UNIDO gives 1.69 GJ/t with the older apatite enthalpy of Farr and Elmore.

