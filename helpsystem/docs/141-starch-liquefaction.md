# Starch Liquefaction

The block is the jet cooker and the liquefaction tank of a dry-grind plant. The mash and, when it is a stream of the flowsheet, the jet cooker steam enter; the liquefact leaves at the liquefaction temperature and the lowest inlet pressure, and the heat duty closes the energy balance.

**Chain profile:** the alpha-amylase cuts the starch at random, so the glucose units end in chains of $n$ units with the most probable distribution, $w_n = n p^{n-1}(1-p)^2$ by mass. The block puts DP1, DP2 and DP3 into glucose, maltose and maltotriose, and every chain of 4 or more units into the dextrins, and it solves $p$ so that the four compounds have the DE asked for. The lowest DE it can make is 10.99, the DE of the dextrin lump; the jet cook alone gives about DE 7.

**DE curve:** when the residence time and the enzyme dose are given, the block takes the DE from


\[
DE = DE_f - (DE_f - 7)\exp(-t/34.8\ \mathrm{min}),\qquad
DE_f = 15.65 + 3.70\ln(\mathrm{dose}/0.063),
\]


with the dose in KNU(S) per g of dry solids. The constants come from the jet cook and 30 min points of US 7,244,597 and the 90 min points of US 8,216,817 at three doses \[10\], at 80 to 85 °C.

**Balances:** each chain made takes one water molecule from the mash, and the hydrolysis releases 4.31 kJ/mol per bond cut \[1\]. The jet steam is the steam that heats the mash from its temperature to the jet cooker temperature and condenses into it (IAPWS-IF97).

#### Inputs {#inputs-4-.unnumbered}

- **Specification:** the DE of the starch hydrolysate (15 by default), or the residence time and the alpha-amylase dose on the DE curve. The sugars and dextrins of the feed aren’t in the DE of the hydrolysate.

- **Starch left unliquefied**, % of the starch.

- **Liquefaction temperature** (85 °C), **jet cooker temperature** (105 °C), **jet hold time** (5 min) and **steam pressure**.

#### Results {#results-23-.unnumbered}

The block reports the DE of the feed, of the hydrolysate and of all the dissolved carbohydrate, the DP1 to DP4+ profile, the mean chain length, the starch fed and liquefied, the water taken up, the DE of the curve and the time the curve needs for the DE asked for, the total solids in and out, the heat of hydrolysis, the heat duty, the jet steam, the enzyme flow, and the volumes of the tank and the hold tube.

On the patents, the DE curve gives 15.00, 16.37 and 17.37 after 90 min against the 15.0, 16.3 and 17.4 measured at the three doses. At DE 15 the random scission gives 1.9, 3.2, 4.0 and 90.9 % of DP1, DP2, DP3 and DP4+, within 2 points of an HPLC profile. The heat from 60 to 85 °C is within 5.6 % of $m\,c_p\,\Delta T$ with water and the Choi-Okos solids.

