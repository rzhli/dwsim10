# SSF-Fermenter (*SSF Fermenter*)

Der Block vergärt ein Verflüssigungsprodukt mit simultaner Verzuckerung und Gärung, als eine Charge für die Gärzeit oder als Kaskade von Rührkesseln. Das Verflüssigungsprodukt und, wenn sie Ströme des Fließbildes sind, die Hefe und die Nährstoffe treten ein; das Bier und die $\ce{CO2}$-Entlüftung verlassen den Block, und die Wärmeleistung (negativ bei Kühlung) schließt die Energiebilanz.

**Kinetik:** Die Konzentrationen sind in g/L Flüssigkeit bei 20 °C, mit den Kohlenhydraten als Glucose.

- Die Hydrolyse durch Glucoamylase ist in jedem Kettenpool von erster Ordnung, mit kompetitiver Hemmung durch Glucose, $h = \mathrm{dose}/(1 + G/K_i)$. Die Stärke und die Dextrine gehen in Glucose über, und ein Anteil $\phi$ der Dextrine läuft über Maltose.

- Die Hefe bildet Ethanol mit $q_p = q_{p,\max}\,G/(K_s + G)\,f(E)$ je g Zellen. Das Ethanolfenster von Murthy \[11\] ergibt $f = 1$ unter 95 g/L und fällt linear auf 0 bei 150 g/L, und das $\ce{CO2}$ ist stöchiometrisch.

- Glycerin, Bernstein- und Milchsäure sind feste Ausbeuten bezogen auf das Ethanol.

- Die Charge beginnt mit einer Anstellmenge von 1 g/L Zellen. Wenn der Zulauf weniger mitbringt, lässt der Block die Differenz auf der Glucose der Maische wachsen.

Die Geschwindigkeitskonstanten stammen aus einer Anpassung an die Zucker von Kumar und Singh \[12\] über 72 h bei 30 % Feststoffen und 32 °C:







| Konstante | Wert |
|:---|:--:|
| Hydrolyse von Dextrin, Maltotriose und Maltose | 0.522, 0.345 und 0.235 1/h |
| Dextrine über Maltose, $\phi$ | 53.4 % |
| Glucosehemmung, $K_i$ | 197 g/L |
| Ethanolbildung, $q_{p,\max}$ (Anstellmenge 1 g/L) | 4.47 g/(g h) |
| Glycerinausbeute | 0.0992 g/g Ethanol |



Die Daten legen nur $q_{p,\max}$ mal die Hefemasse fest, sodass die Wachstumsgeschwindigkeit standardmäßig null ist und die Anstellmenge eine Annahme ist.

**Wärme:** Die Reaktionswärmen bei 25 °C ergeben sich aus den Reaktionsumfängen auf den verankerten Enthalpien: 4.31 kJ/mol je hydrolysierter Bindung, 67.9 kJ je mol Glucose, die zu Ethanol und $\ce{CO2}$ vergoren wird (737 kJ je kg Ethanol), und 65.9, 101.3 und 163.7 kJ je mol Glucose zu Glycerin, Milchsäure und Bernsteinsäure. Das Wasser schließt die Massenbilanz der zusammengefassten Ausbeuten.

#### Eingaben {#eingaben-5-.unnumbered}

- **Betrieb:** Charge, mit der Gärzeit (standardmäßig 60 h) und der Umrüstzeit, oder eine kontinuierliche Kaskade, mit der Anzahl der Tanks und der Verweilzeit.

- **Gärtemperatur** (32 °C), **Hefe-Anstellmenge** und **Arbeitsfüllung**.

- **Kinetik:** der Dosisfaktor der Glucoamylase, bezogen auf die Dosis von Kumar und Singh, und jede angepasste Konstante, die Wachstumsgeschwindigkeit und das Ethanolfenster.

- **Ausbeuten** von Glycerin, Bernsteinsäure und Milchsäure.

#### Ergebnisse {#ergebnisse-24-.unnumbered}

Der Block gibt das Ethanol des Biers in g/L und Vol.-%, die verbleibende Glucose, die Dextrine und das Glycerin, die verbleibende Stärke, das gebildete Ethanol und $\ce{CO2}$, das mit der Entlüftung verlorene Ethanol, den Wirkungsgrad gegenüber der Theorie, das Glucosemaximum und die Zeit bis 1 g/L Glucose, die Reaktionswärme und ihren Wert je kg Ethanol, die Wärmeleistung und das Fermentervolumen aus. Die Hinweise geben die Zucker und das Ethanol alle 12 h der Charge an.







| Prüfung | Block | Referenz |
|:---|:---|:---|
| Ethanol und Glycerin bei 72 h | und 13.8 g/L | wie gemessen \[12\] |
| Glucose, mittlere und größte Abweichung | und 7.6 g/L | Kumar und Singh \[12\] |
| Anlagenstart von Dai und Hahn, Ethanol bei 60 h | g/L | etwa 135 g/L \[14\] |
| Verflüssigungsprodukt mit 32 % Feststoffen, 72 h | % v/v, 93.9 % der Theorie | % v/v, 92 % \[13\] |
| Abgeführte Wärme je kg Ethanol | kJ | kJ allein für die Gärung |



