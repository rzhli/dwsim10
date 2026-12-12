# Stärkeverflüssigung (*Starch Liquefaction*)

Der Block ist der Jet-Kocher und der Verflüssigungstank einer Trockenvermahlungsanlage. Die Maische und, wenn er ein Strom des Fließbildes ist, der Dampf des Jet-Kochers treten ein; das Verflüssigungsprodukt verlässt den Block bei der Verflüssigungstemperatur und dem niedrigsten Eintrittsdruck, und die Wärmeleistung schließt die Energiebilanz.

**Kettenprofil:** Die Alpha-Amylase spaltet die Stärke zufällig, sodass die Glucoseeinheiten in Ketten von $n$ Einheiten mit der wahrscheinlichsten Verteilung enden, $w_n = n p^{n-1}(1-p)^2$ nach Masse. Der Block ordnet DP1, DP2 und DP3 der Glucose, der Maltose und der Maltotriose zu und jede Kette mit 4 oder mehr Einheiten den Dextrinen, und er löst $p$ so, dass die vier Komponenten die geforderte DE haben. Die niedrigste DE, die er erzeugen kann, ist 10.99, die DE des Dextrin-Klumpens; das Jet-Kochen allein ergibt etwa DE 7.

**DE-Kurve:** Wenn die Verweilzeit und die Enzymdosis vorgegeben sind, entnimmt der Block die DE aus


\[
DE = DE_f - (DE_f - 7)\exp(-t/34.8\ \mathrm{min}),\qquad
DE_f = 15.65 + 3.70\ln(\mathrm{dose}/0.063),
\]


mit der Dosis in KNU(S) je g Trockenfeststoff. Die Konstanten stammen aus den Jet-Koch- und 30-min-Punkten von US 7,244,597 und den 90-min-Punkten von US 8,216,817 bei drei Dosen \[10\], bei 80 bis 85 °C.

**Bilanzen:** Jede gebildete Kette nimmt ein Wassermolekül aus der Maische auf, und die Hydrolyse setzt 4.31 kJ/mol je gespaltener Bindung frei \[1\]. Der Jet-Dampf ist der Dampf, der die Maische von ihrer Temperatur auf die Temperatur des Jet-Kochers erwärmt und in sie hinein kondensiert (IAPWS-IF97).

#### Eingaben {#eingaben-4-.unnumbered}

- **Spezifikation:** die DE des Stärkehydrolysats (standardmäßig 15) oder die Verweilzeit und die Dosis der Alpha-Amylase auf der DE-Kurve. Die Zucker und Dextrine des Zulaufs gehen nicht in die DE des Hydrolysats ein.

- **Nicht verflüssigte Stärke**, % der Stärke.

- **Verflüssigungstemperatur** (85 °C), **Temperatur des Jet-Kochers** (105 °C), **Jet-Haltezeit** (5 min) und **Dampfdruck**.

#### Ergebnisse {#ergebnisse-23-.unnumbered}

Der Block gibt die DE des Zulaufs, des Hydrolysats und des gesamten gelösten Kohlenhydrats, das Profil von DP1 bis DP4+, die mittlere Kettenlänge, die zugeführte und verflüssigte Stärke, das aufgenommene Wasser, die DE der Kurve und die Zeit, die die Kurve für die geforderte DE braucht, die Gesamtfeststoffe am Ein- und Austritt, die Hydrolysewärme, die Wärmeleistung, den Jet-Dampf, den Enzymstrom und die Volumina des Tanks und des Halterohrs aus.

Bei den Patenten ergibt die DE-Kurve nach 90 min 15.00, 16.37 und 17.37, gegenüber den gemessenen 15.0, 16.3 und 17.4 bei den drei Dosen. Bei DE 15 ergibt die zufällige Spaltung 1.9, 3.2, 4.0 und 90.9 % DP1, DP2, DP3 und DP4+, innerhalb von 2 Punkten eines HPLC-Profils. Die Wärme von 60 bis 85 °C liegt innerhalb von 5.6 % von $m\,c_p\,\Delta T$ mit Wasser und den Choi-Okos-Feststoffen.

