# Polishing and disinfection

The **Tertiary Filter** brings the TSS to a set value (below 5 mg/L for a well-run granular filter) and the particulate COD and P with it, and returns the captured solids in a set share of the flow as backwash water. The **Chlorine Contact** gives the coliform kill by the Collins-Selleck model,


\[
\frac{N}{N_{0}}=\left(\frac{Ct}{b}\right)^{-n}\ \mathrm{for}\ Ct>b,
\]


with $b=4$ mg min/L and $n=2.8$ by default, the breakpoint dose for the ammonia (7.59 mg $\ce{Cl2}$/mg N) and the bisulfite for dechlorination. For free chlorine the measurements of Kesar and Bhatti (2022) fit $b\approx0.5$ mg min/L, so $b$ should be calibrated on the plant. The **UV Disinfection** kills the free coliforms as $e^{-kD}$ with $k=0.48$ cm$^{2}$/mJ for activated sludge effluent and leaves the coliforms inside particles as a tail of $0.06\,\mathrm{TSS}^{2.42}$ per 100 mL; above 30 mg/L of TSS it warns that low-pressure UV loses effectiveness.

