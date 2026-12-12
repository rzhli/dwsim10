# TASTE Evaporator

The block is the thermally accelerated short time evaporator of a juice plant: 2 to 7 falling film effects in series with forward feed. The juice and the steam heat (an energy stream) enter; the concentrate, the first effect condensate (the essence strip) and the condensate of the other effects leave.

- **Effects:** each effect works at the saturation pressure of its vapour temperature (by default the 190, 175, 150, 130 and 110 °F of the DOE balance \[12\]). The juice boils above it by the boiling point rise of the package, because each effect is a flash of the juice at that pressure with its enthalpy.

- **Preheaters:** from the last effect to the second, the preheater of each effect takes the vapour that heats that effect and brings the juice to the temperature of that vapour less the approach (10 °F).

- **Pasteurization:** live steam heats the juice to the pasteurization temperature (96 °C by default; 95 to 98 °C for 10 to 30 s \[11\]) before the first effect, where the juice flashes.

- **Heat of each effect:** the first effect takes the live steam; each later effect takes the vapour of the effect before it, less what its preheater takes and the heat loss (2 % by default).

- **Condensate flash:** the condensate of each steam chest flows to the next chest and flashes at its lower pressure, so its sensible heat adds to the heating vapour, as in the DOE balance.

- **Steam:** the block solves the steam of the first effect for the Brix of the concentrate.

- **Areas:** the area of each effect is its heat over $U \Delta T$, with $U = 3039 \exp(-0.0236\,\mathrm{Brix})$ W/(m$^2$ K) fitted to the pilot falling film evaporator of Prost et al. \[13\] up to 36 Brix, times a U factor.

#### Results {#results-26-.unnumbered}

The block reports the steam, the steam economy, the condenser duty, the heat loss, the heat of the condensate flash, the preheater duty, the share of the ethanol of the feed in the essence strip and, for each effect, the juice temperature, the Brix, the evaporation, the heat and the area. It warns when the first effect boils above the 330 K limit of the Henry constants, when the pasteurization is outside 95 to 98 °C or 10 to 30 s, and when U extrapolates the fit above 36 Brix.

On the five-effect balance of the DOE report \[12\] (48,872 lb/h of juice at 11.74 Brix to 65 Brix, steam at 212 °F), without heat loss or pasteurization as in the balance:







| Quantity | Block | DOE \[12\] |
|:---|:---|:---|
| Water evaporated, lb/h | ,975 | ,047 |
| Steam, lb/h |  |  |
| Steam economy |  |  |
| Evaporation of effects 1 to 5, lb/h | , 8339, 7912, 7732, 7433 | , 8358, 7922, 7746, 7446 |
| Boiling point rise of the last effect | K | K at 60+ Brix |



With 6 and 7 effects the economy is 5.20 and 6.01, against the 5.3 and the 5.7 to 6 of the plants.

