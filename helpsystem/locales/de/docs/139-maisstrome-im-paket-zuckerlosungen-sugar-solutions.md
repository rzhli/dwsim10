# Maisströme im Paket Zuckerlösungen (*Sugar Solutions*)

Die Maismaische braucht kein eigenes Paket. Das Paket Zuckerlösungen erkennt die Maiskomponenten an ihren Rollen:







| Rolle | Komponenten | Behandlung |
|:---|:---|:---|
| Maltose, Maltotriose, Dextrine | Maltose, Maltotriose (DP3), Corn Dextrins (DP10) | gelöste Feststoffe, Margules-Term mit Wasser |
| Unlösliche Feststoffe | jede als Feststoff gekennzeichnete Komponente (Stärke, Protein, Asche, Cellulose, Xylan) und die Hefezellen | immer fest, außerhalb des Flüssigkeitsmodells |



Glucose, Wasser und Ethanol behalten ihre Rollen, und Glycerin und die organischen Säuren bleiben im NRTL-Teil. Die Oligosaccharide zählen für die Dichte, die Wärmekapazität, die Viskosität, die Wärmeleitfähigkeit und die Oberflächenspannung der Lösung als gelöste Feststoffe, wie es die Verunreinigungen des Zuckerrohrs tun, und sie kristallisieren nie.

**Wasseraktivität:** Als Glucane in den Gruppen von S-UNIFAC geschrieben, fielen die Oligosaccharide zu ideal aus, und eine DP10-Kette ließ die Wasseraktivität über 1 steigen. Deshalb übernimmt jedes einen Margules-Term mit Wasser, $g/RT = x_w x_s (A_{21} x_w + A_{12} x_s)$, mit einer Konstante $A_{12} = A_{21} = -4.4679$, angepasst an die 25 Maltosepunkte von Jamehbozorg und Sadeghi \[4\] (298 bis 308 K, bis 1.8 mol/kg). Maltotriose und die Dextrine übernehmen das 1.5- und das 5-Fache der Maltosekonstante, weil die Hydratation einer Kette mit ihrer Länge wächst. Die offenen Quellen geben für diese beiden keine Wasseraktivitäten an, sodass sie zu prüfen sind.

**Hefe:** Die Hefebiomasse-Komponenten (CAS-Nummern, die mit *BIO-* beginnen) sind unlösliche Feststoffe, sodass die Hefe eines Weins oder eines Biers in der festen Phase bleibt. Die Zuckerrohr-Fälle der früheren Versionen ergeben mit dieser Änderung dasselbe Ethanol.







| Prüfung | Paket | Referenz |
|:---|:---|:---|
| Wasseraktivität von Maltose, mittlere und größte Abweichung | und 0.0013 | Jamehbozorg und Sadeghi \[4\] |
| Siedepunkt eines Biers mit 14 % Ethanol und 4.3 % gelösten Feststoffen | K über Wasser und Ethanol |  |
| Dichte von 7- und 26-prozentigen Dextrinlösungen bei 25 °C | innerhalb von 3 % | Dünnschlempe und Sirup \[21\] |



Wenn ein Strom Maiskomponenten führt, schreibt das Paket nach jeder Berechnung die Stromeigenschaften *Corn: ...* (gesamte und suspendierte Feststoffe, Feuchte, Stärke, Rohprotein und Öl auf Trockenbasis, Ethanol in g/L und Vol.-%, Glucose, Glycerin und das Dextroseäquivalent), damit Anpassungen, Spezifikationen und das Tabellenblatt sie lesen können. Ein Zuckerrohr-Fließbild erhält sie nicht.

