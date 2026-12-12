# Compounds

The plant takes glucose and maltose from FoodProp, water, ethanol, $\ce{CO2}$, glycerol and acetic acid from ChemSep, L-lactic acid from FoodProp, the fibre as the *Cellulose* and *Xylan* additional compounds, the yeast as *Biomass_Yeast*, and the corn oil as trilinolein and triolein. The compounds that the databases don’t have are in the additional compounds folder, with the tag *Corn*:







| Compound | Formula | Kind | Formation enthalpy |
|:---|:---|:---|:---|
| Corn Starch | $\ce{C6H10O5}$ (anhydroglucose unit) | solid | anchored on glucose \[1\] |
| Corn Protein | per 100 g, 16.0 % N | solid | gluten combustion \[2\] |
| Corn Ash | $\ce{K2O}$ | solid | NBS 1982 |
| Corn Dextrins (DP10) | $\ce{C60H102O51}$ | dissolved | anchored on glucose \[1\] |
| Maltotriose (DP3) | $\ce{C18H32O16}$ | dissolved | anchored on glucose \[1\] |
| Succinic acid | $\ce{C4H6O4}$ | dissolved | NIST WebBook |



- **Carbohydrate enthalpies:** the formation enthalpies of starch, the dextrins and maltotriose are anchored on crystalline glucose ($-$<!-- -->1271.1 kJ/mol) and on the calorimetric heats of hydrolysis of Goldberg and Tewari \[1\], $-$<!-- -->4.31 kJ/mol per glucosidic bond. If the starch enthalpy came from its heat of combustion, the hydrolysis would release $-$<!-- -->43.8 kJ/mol, ten times the measured heat. The anchored starch still burns with 17.33 kJ/g, 1.4 % below the value of Domalski \[2\].

- **Database sugars:** the glucose and maltose of the databases carry formation enthalpies that aren’t those of the solids ($-$<!-- -->1035.0 kJ/mol for glucose), so the corn blocks compute their heats of reaction from the anchored values at 25 °C and the reaction extents.

- **Dextrins:** the lumped dextrins are a linear chain of 10 glucose units with a DE of 10.99. With 1 % glucose, 4 % maltose and 6 % maltotriose, they give a liquefact of DE 15.

- **Maltotriose:** the FoodProp record named Maltotriose is a permethylated maltotriose ($\ce{C29H54O16}$), so the corn compound takes its own name, Maltotriose (DP3).

- **Solids:** starch, protein and ash take the heat capacity and density of the carbohydrate, protein and ash components of Choi and Okos \[3\]. Native and gelatinized starch aren’t told apart, because the open sources don’t give a heat of gelatinization.

