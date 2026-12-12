# Stoffdatenpaket Pflanzenöle (NRTL)

#### Modell {#modell-4-.unnumbered}

Das Paket ist NRTL mit einem idealen Dampf. Es enthält drei angepasste Paare:







| Paar | Daten | Form | Anpassung |
|:---|:---|:---|:---|
| n-Hexan und Triglyceride | 24 Siedepunkte von Hexan und Baumwollsaatöl \[8\] | athermisch, $\alpha$ = 0.10 | Mittelwert 3.7 K |
| n-Hexan und Wasser | gegenseitige Löslichkeiten nach IUPAC-NIST SDS-81 \[9\] | $A + BT + CT^{2}$, $\alpha$ = 0.2 | innerhalb von 16 % |
| Wasser und Lipide | Wasser in Sojaöl bei 25 °C \[10\] | $A + BT + CT^{2}$, $\alpha$ = 0.2 | innerhalb von 5 % |



Die Triglyceride, die freien Fettsäuren und die Nebenkomponenten mischen sich ideal miteinander, sodass die flüchtigen Stoffe des Desodorierers dem Raoult-Gesetz folgen. Die Paare, die das Paket nicht festlegt, übernehmen die NRTL-Datenbank von DWSIM oder deren UNIFAC-Schätzung. Das Paar aus Hexan und Öl ist athermisch, weil die Siedepunktdaten sich gemeinsam mit Temperatur und Zusammensetzung ändern und deren Einflüsse nicht trennen können. Sein $\alpha$ von 0.10 ist der kleinste Wert, bei dem das in einer Miscella gelöste Wasser mit zunehmendem Hexangehalt vom Wert des Öls auf den Wert des Hexans sinkt. Ein kleineres $\alpha$ passt besser zu den Siedepunkten, aber dann kann das Öl bei einigen Prozent Hexan unbegrenzt Wasser aufnehmen.

#### Öleigenschaften {#öleigenschaften-.unnumbered}

- **Dichte, Wärmekapazität und Viskosität:** die Sojaöldaten von Garcia Rojas et al. \[11\], von 293 bis 433 K. Die Viskosität nimmt eine Vogel-Anpassung ihrer Punkte.

- **Verdampfungswärme der Triglyceride:** die Steigung der Dampfdruckkurve von ChemSep, weil ChemSep keine angibt und die DWSIM-Schätzung für Tristearin bei 25 °C nur die Hälfte des gemessenen Werts ergibt.

- **Viskosität der Miscella:** der Massenmittelwert von $\ln\mu$ plus ein Grunberg-Nissan-Term, angepasst an die Miscella-Tabelle von Othmer und Agarwal \[12\].

#### Flash {#flash-.unnumbered}

Gemische aus Hexan, Wasser und Öl bilden über den größten Teil einer Ölmühle einen Dampf, eine Ölphase und eine Wasserphase, und die Schrotfeststoffe liegen daneben. Das Paket hat dafür einen eigenen Flash:

1.  Die Schrotfeststoffe und die Raffinationschemikalien verlassen den Flash als reine Feststoffphase.

2.  Das Fluid durchläuft eine Dreiphasen-Sukzessivsubstitution aus mehreren Startpunkten, einschließlich der Ergebnisse der Dreiphasen-Flashes und der Flashes für nicht mischbares Wasser von DWSIM.

3.  Unter den Ergebnissen, die die Bilanzen schließen, behält der Flash diejenigen, bei denen jede Komponente in jeder Phase dieselbe Fugazität hat und die einen Stabilitätstest für die Phasen bestehen, die sie nicht haben. Das Ergebnis mit der niedrigsten Gibbs-Energie gewinnt.

Die PH- und PS-Flashes führen die verschachtelten Schleifen von DWSIM um diesen PT-Flash aus.

#### Was zu erwarten ist {#was-zu-erwarten-ist-5-.unnumbered}







| Prüfung | Paket | Referenz |
|:---|:--:|:--:|
| Siedepunkte von Hexan und Öl bei 310 mm Hg | Mittelwert 3.7 K, größte Abweichung 10.2 K | Câmara et al. \[8\] |
| Heteroazeotrop von Hexan und Wasser bei 1 atm | 61.5 °C, 5.3 Gew.-% Wasser | 61.6 °C, etwa 5 % \[6\] |
| Wasser in Hexan bei 25, 60 und 100 °C | innerhalb von 2 % | SDS-81 \[9\] |
| Dichte, Wärmekapazität und Viskosität von Sojaöl | innerhalb von 0.2, 1.6 und 2.6 % | Garcia Rojas et al. \[11\] |
| Dichte und Viskosität der Miscella | innerhalb von 2.1 und 14 % | Othmer und Agarwal \[12\] |
| Verdampfungswärme von Tristearin, 298 und 539 K | innerhalb von 3.4 % | Verevkin und Nagrimanov \[13\] |



