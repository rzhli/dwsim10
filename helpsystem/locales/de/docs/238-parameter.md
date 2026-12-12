# Parameter

| Gruppe | Parameter |
|:---|:---|
| Typ | Bett (bewegt oder ruhend), Lösungsmittel |
| Trockner und Charge | beheizte Fläche in Kontakt mit dem Bett, trockener Feststoff pro Charge, Be- und Entladezeit |
| Betrieb | Wandtemperatur, Kammerdruck, Ziel-Lösungsmittelgehalt im Produkt, Temperaturgrenze des Produkts |
| Bett | Schüttdichte und Wärmeleitfähigkeit des trockenen Betts, Wärmekapazität des Feststoffs, Partikeldurchmesser |
| Rühren | Drehzahl des Rührwerks, Mischzahl (vorgegeben oder aus einer Korrelation), Trocknerdurchmesser |
| Kontakt | Kontaktkoeffizient (null für automatische Berechnung), Oberflächenbedeckung, Akkommodationskoeffizient, Wärmeleitfähigkeit und Wärmekapazität des Dampfs |

Die Mischzahl gehört zu einem Trockner und seinem Rührwerk. Sie kann vorgegeben werden, wenn sie an eine Trocknungskurve des Apparats angepasst wurde, oder aus den Potenzgesetzen der Originalarbeit \[1\] übernommen werden, die sie mit der Froude-Zahl des Rührwerks korrelieren:



\[
N_{mix}=C\,\mathrm{Fr}^{x}\qquad\mathrm{Fr}=\frac{\left(2\pi n\right)^{2}D}{2g}
\]


wobei $D$ der Durchmesser der Scheibe oder der Trommel ist.

| Trockner            | $C$ | $x$ |
|:--------------------|:-----:|:-----:|
| Scheibentrockner    |  25   | 0.20  |
| Drehtrommeltrockner |  16   | 0.20  |
| Paddeltrockner      |   9   | 0.05  |

Die in dieser Arbeit gefundenen Werte reichen von 2 bis 25. Ein konstanter Wert von 7 beschreibt ihre Trocknungsratenkurven auf etwa 50 % genau, sodass die Mischzahl weniger wichtig ist als der Kontaktkoeffizient und der Lösungsmittelgehalt. Der Standardwert des Blocks ist ein vorgegebener Wert von 10.

