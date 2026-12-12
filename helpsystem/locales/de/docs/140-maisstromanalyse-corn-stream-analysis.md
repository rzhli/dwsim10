# Maisstromanalyse (*Corn Stream Analysis*)

Das Hilfsprogramm befindet sich im Menü Hilfsprogramme (*Utilities*). Es arbeitet mit der Gesamtzusammensetzung eines Stroms und braucht daher keinen berechneten Strom. Es gibt Folgendes aus:

- **Zusammensetzung, % des Stroms:** Feuchte, Ethanol, sonstige flüchtige Stoffe, Gesamtfeststoffe (was bleibt, wenn die Probe getrocknet wird), suspendierte Feststoffe, gelöste Feststoffe, Öl, Stärke und Rohprotein.

- **Trockenbasis, % der Gesamtfeststoffe:** Stärke, Rohprotein, Öl, Faser, Asche und Hefezellen. Das Rohprotein ist der Stickstoff der nichtflüchtigen Komponenten mal 6.25, wie bei einer Kjeldahl-Analyse, sodass es das Maisprotein und die Hefe zählt.

- **Die Flüssigkeit bei 20 °C, als zentrifugierte HPLC-Probe:** Dichte, Ethanol in g/L und Vol.-%, DP1 (Glucose), DP2 (Maltose), DP3, DP4+ (die Dextrine), Glycerin sowie Milch-, Essig- und Bernsteinsäure in g/L. Ein Strom mit weniger als der Hälfte Wasser und Ethanol, etwa Mais oder DDG, erhält diese Werte nicht.

- **Kohlenhydrat:** die DE des gelösten Kohlenhydrats nach der Formel von Murthy ($100 \times 180.16/M$ für jede Kette, massengewichtet), sein Profil von DP1 bis DP4+, die Stärke und die Zucker als Glucose und das theoretische Ethanol mit 0.511 kg je kg Glucose.

Das Hilfsprogramm schreibt auch einen Strom aus den Größen des Anlagenlabors: die Feuchte oder die Gesamtfeststoffe, das Ethanol und die Essigsäure sowie die Stärke, das Protein, das Öl, die Faser, die Asche, die Hefe, die Zucker und die Nebenprodukte in % der Gesamtfeststoffe. Die Faser wird als 42 % Cellulose und 58 % Xylan geschrieben und das Öl als 51 % Trilinolein und 49 % Triolein. Zehn Voreinstellungen stammen aus einer Massenbilanz des Auslegungsmaises, sodass sie miteinander übereinstimmen: Mais (14 % Feuchte; 72 % Stärke, 9.5 % Protein, 4.0 % Öl, 11.0 % Faser, 1.5 % Asche und 2.0 % Zucker auf Trockenbasis \[5, 6\]), Maische, Verflüssigungsprodukt, Bier, Voll- und Dünnschlempe, Nasskuchen, Sirup, ein proteinreiches DDG \[8\] und ein DDGS \[7\]. Ersetzen Sie sie durch die Daten der Anlage.

Wie die anderen Stromanalysewerkzeuge kopiert das Hilfsprogramm die Tabelle des ausgewählten Stroms, exportiert sie in eine CSV- oder Textdatei und exportiert eine Tabelle mit einer Spalte für jeden Stoffstrom.







| Prüfung | Hilfsprogramm | Referenz |
|:---|:---|:---|
| Theoretisches Ethanol des Auslegungsmaises | L/t | L/t in brasilianischen Anlagen (94.1 %) |
| Voreinstellung Bier, Ethanol in der Flüssigkeit | % v/v | % bei 32 % Feststoffen \[13\] |
| Voreinstellung proteinreiches DDG, Rohprotein und Öl wie eingesetzt | und 11.09 % | Embrapa \[8\] |
| Dichte der flüssigen Dünnschlempe bei 20 °C | kg/m$^3$ | bis 1030 kg/m$^3$ mit den Feststoffen \[21\] |



