# TASTE-Verdampfer (*TASTE Evaporator*)

Der Block ist der thermisch beschleunigte Kurzzeitverdampfer (TASTE) einer Saftanlage: 2 bis 7 Fallfilm-Stufen in Reihe mit Gleichstromzulauf. Der Saft und die Dampfwärme (ein Energiestrom) treten ein; das Konzentrat, das Kondensat der ersten Stufe (der Aromastrip) und das Kondensat der anderen Stufen verlassen den Block.

- **Stufen:** Jede Stufe arbeitet beim Sättigungsdruck ihrer Dampftemperatur (standardmäßig 190, 175, 150, 130 und 110 °F der DOE-Bilanz \[12\]). Der Saft siedet um die Siedepunktserhöhung des Pakets darüber, weil jede Stufe ein Flash des Safts bei diesem Druck mit seiner Enthalpie ist.

- **Vorwärmer:** Von der letzten Stufe bis zur zweiten nimmt der Vorwärmer jeder Stufe den Dampf auf, der diese Stufe beheizt, und bringt den Saft auf die Temperatur dieses Dampfes abzüglich der Annäherung (10 °F).

- **Pasteurisierung:** Frischdampf erhitzt den Saft vor der ersten Stufe, in der der Saft flasht, auf die Pasteurisierungstemperatur (standardmäßig 96 °C; 95 bis 98 °C für 10 bis 30 s \[11\]).

- **Wärme jeder Stufe:** Die erste Stufe nimmt den Frischdampf auf; jede spätere Stufe nimmt den Dampf der Stufe davor auf, abzüglich dessen, was ihr Vorwärmer aufnimmt, und des Wärmeverlusts (standardmäßig 2 %).

- **Kondensat-Flash:** Das Kondensat jedes Dampfraums fließt in den nächsten Dampfraum und flasht bei dessen niedrigerem Druck, sodass seine fühlbare Wärme zum Heizdampf hinzukommt, wie in der DOE-Bilanz.

- **Dampf:** Der Block löst den Dampf der ersten Stufe für den Brix des Konzentrats.

- **Flächen:** Die Fläche jeder Stufe ist ihre Wärme über $U \Delta T$, mit $U = 3039 \exp(-0.0236\,\mathrm{Brix})$ W/(m$^2$ K), angepasst an den Pilot-Fallfilmverdampfer von Prost et al. \[13\] bis 36 Brix, mal einem U-Faktor.

#### Ergebnisse {#ergebnisse-26-.unnumbered}

Der Block gibt den Dampf, die Dampfökonomie, die Leistung des Kondensators, den Wärmeverlust, die Wärme des Kondensat-Flashs, die Leistung der Vorwärmer, den Anteil des Ethanols des Zulaufs im Aromastrip und, für jede Stufe, die Temperatur des Safts, den Brix, die Verdampfung, die Wärme und die Fläche aus. Er warnt, wenn die erste Stufe oberhalb der Grenze der Henry-Konstanten von 330 K siedet, wenn die Pasteurisierung außerhalb von 95 bis 98 °C oder 10 bis 30 s liegt und wenn U die Anpassung oberhalb von 36 Brix extrapoliert.

Bei der Fünfstufenbilanz des DOE-Berichts \[12\] (48,872 lb/h Saft mit 11.74 Brix auf 65 Brix, Dampf bei 212 °F), ohne Wärmeverlust und Pasteurisierung wie in der Bilanz:







| Größe | Block | DOE \[12\] |
|:---|:---|:---|
| Verdampftes Wasser, lb/h | ,975 | ,047 |
| Dampf, lb/h |  |  |
| Dampfökonomie |  |  |
| Verdampfung der Stufen 1 bis 5, lb/h | , 8339, 7912, 7732, 7433 | , 8358, 7922, 7746, 7446 |
| Siedepunktserhöhung der letzten Stufe | K | K bei 60+ Brix |



Mit 6 und 7 Stufen beträgt die Ökonomie 5.20 und 6.01, gegenüber den 5.3 und den 5.7 bis 6 der Anlagen.

