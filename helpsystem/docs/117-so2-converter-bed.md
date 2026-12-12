# SO2 Converter Bed

The bed converts $\ce{SO2 + 1/2 O2 -> SO3}$ adiabatically until the gas would be at equilibrium a set number of kelvins above its outlet temperature. So an approach of 0 K is an equilibrium bed, and a larger approach leaves more $\ce{SO2}$. The equilibrium constant is the Eklund correlation as given by Zaker et al. \[9\], $\ln K_{p} = -11.24 + 11818.055/T$ in atm$^{-1/2}$, or the van’t Hoff fit of the JANAF tables, $\ln K_{p} = -11.2564 + 11846.93/T$. The two agree within 2 % above 700 K. The heat of reaction comes from the formation enthalpies of the compounds, and the gas heats up about 3 K per percentage point of conversion for a gas with 11 % $\ce{SO2}$.

The bed reports its inlet and outlet temperatures, the $\ce{SO2}$ converted, the equilibrium conversion at the outlet temperature, $K_{p}$, the heat released, the diameter at the set gas velocity and the catalyst volume. It warns when the gas enters below the temperature at which the catalyst starts to work (410 °C, or 380 °C for a cesium-promoted catalyst) and when it leaves above 630 °C.

