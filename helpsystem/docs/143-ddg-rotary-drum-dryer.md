# DDG Rotary Drum Dryer

The block is a direct-fired, co-current rotary drum that dries the wet cake and syrup into DDG. The feed and the hot gas of a burner enter; the DDG and the exhaust leave.

- **Product:** the DDG keeps all the solids and the water of the product moisture, and it leaves at the product temperature (95 °C by default; 93 to 102 °C in plants \[15\]).

- **Exhaust:** the evaporated water, the volatile compounds of the feed and the hot gas leave at the exhaust temperature. The water is counted as a vapour, because it stays a vapour at its low partial pressure even below 100 °C.

- **Heat loss:** 5 % of the heat that the gas gives up is lost through the shell and the cyclones (an estimate).

- **Product recycle:** the recycled dry product doesn’t change the balance. It sets the moisture of the mixed feed in the drum and the drum load.

- **Drum size:** the Newton thin-layer rate of Bhadra et al. \[16\], $k = 0.0351\exp(0.00898(T - 100))$ 1/min at the mean gas temperature, gives the time to the product moisture, and the holdup over the bulk density and the fill gives the drum volume (an estimate).

#### Inputs {#inputs-6-.unnumbered}

- **Product moisture** (10 % by default), **product temperature** and **product recycle**.

- **Specification:** the exhaust temperature, for which the block solves the gas flow and writes it into the hot gas stream (which must then be a feed of the flowsheet), or the flow of the hot gas stream, for which it solves the exhaust temperature.

- **Heat loss**, **product bulk density** and **drum fill**.

#### Results {#results-25-.unnumbered}

The block reports the product flow and moisture, the moisture of the mixed feed, the gas flow and temperatures, the water and volatiles evaporated, the water dew point and relative humidity of the exhaust, the heat of the gas above 25 °C (the burner duty on the lower heating value), the heat per kg of water, the heat loss, the drying rate and time, and the drum volume. It warns when the gas enters above 593 °C, the fire limit of Kingsly et al. \[15\], when the feed is wetter than the 65 to 68 % at which the mix sticks to the flights, and when the exhaust is within 10 K of its dew point.

For the example of US 10,605,528 \[17\], 51,429 and 77,143 lb/h of feed at 65 % moisture dried to 12 % with the gas at 700 °F and the exhaust at 190 °F, the block gives 3045 kJ per kg of water, 2.5 and 1.3 % below the 3122 and 3085 kJ/kg of the patent, and the product flows within 0.2 %.

