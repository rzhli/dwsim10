# Corn Stream Analysis

The utility is on the Utilities menu. It works on the overall composition of a stream, so it doesn’t need the stream to be calculated, and it reports:

- **Composition, % of the stream:** moisture, ethanol, other volatiles, total solids (what stays when the sample is dried), suspended solids, dissolved solids, oil, starch and crude protein.

- **Dry basis, % of the total solids:** starch, crude protein, oil, fibre, ash and yeast cells. The crude protein is the nitrogen of the non-volatile compounds times 6.25, as in a Kjeldahl analysis, so it counts the corn protein and the yeast.

- **The liquid at 20 °C, as a centrifuged HPLC sample:** density, ethanol in g/L and % by volume, DP1 (glucose), DP2 (maltose), DP3, DP4+ (the dextrins), glycerol and lactic, acetic and succinic acid, in g/L. A stream with less than half water and ethanol, such as corn or DDG, doesn’t get these values.

- **Carbohydrate:** the DE of the dissolved carbohydrate by the Murthy formula ($100 \times 180.16/M$ for each chain, mass weighted), its DP1 to DP4+ profile, the starch and sugars as glucose, and the theoretical ethanol at 0.511 kg per kg of glucose.

The utility also writes a stream from the quantities of the plant laboratory: the moisture or the total solids, the ethanol and acetic acid, and the starch, protein, oil, fibre, ash, yeast, sugars and by-products as % of the total solids. The fibre is written as 42 % cellulose and 58 % xylan, and the oil as 51 % trilinolein and 49 % triolein. Ten presets come from one mass balance of the design corn, so they agree with each other: corn (14 % moisture; 72 % starch, 9.5 % protein, 4.0 % oil, 11.0 % fibre, 1.5 % ash and 2.0 % sugars on a dry basis \[5, 6\]), mash, liquefact, beer, whole and thin stillage, wet cake, syrup, a high-protein DDG \[8\] and a DDGS \[7\]. Replace them with the data of the plant.

Like the other stream analysis tools, the utility copies the table of the selected stream, exports it to a CSV or text file, and exports one table with a column for each material stream.







| Check | Utility | Reference |
|:---|:---|:---|
| Theoretical ethanol of the design corn | L/t | L/t in Brazilian plants (94.1 %) |
| Beer preset, ethanol in the liquid | % v/v | % at 32 % solids \[13\] |
| High-protein DDG preset, crude protein and oil as fed | and 11.09 % | Embrapa \[8\] |
| Thin stillage liquid density at 20 °C | kg/m$^3$ | to 1030 kg/m$^3$ with the solids \[21\] |



