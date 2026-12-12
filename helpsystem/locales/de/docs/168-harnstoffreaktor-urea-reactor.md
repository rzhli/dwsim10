# Harnstoffreaktor (*Urea Reactor*)

Die Zuläufe mischen sich am Boden und steigen durch hintereinandergeschaltete Rührkessel mit gleichem Flüssigkeitsvolumen auf (standardmäßig 10). In jedem Kessel stehen die Flüssigkeit und das Gas mit dem Harnstoff-Stoffdatenpaket im Phasengleichgewicht, während Carbamat mit der Geschwindigkeit von Kummel et al. \[5\] zu Harnstoff dehydratisiert:


\[
r = k_1 c_T x_c \left(1-\frac{Q}{K}\right),\qquad
k_1 = 2.5\times10^{8}\exp\left(-\frac{100\ \mathrm{kJ/mol}}{RT}\right)\ \mathrm{s^{-1}}
\]


wobei $x_c$ das CO<sub>2</sub> der Flüssigkeit ist, das nicht Harnstoff ist, $Q$ der Aktivitätsquotient von $\ce{NH2COO- + NH4+ <=> urea + H2O}$ in der speziierten Flüssigkeit und $K$ seine Gleichgewichtskonstante ist. Biuret bildet sich mit der Geschwindigkeit von Shen \[6\], mit einem Faktor für Anlagendaten. Jeder Kessel schließt seine Energiebilanz mit den DWSIM-Bildungsenthalpien, und der Reaktor läuft adiabat, mit der Leistung eines Energiestroms oder bei fester Austrittstemperatur. Der Block dient auch als Poolkondensator einer CO2-Strippanlage.

**Prüfungen:** Bei sehr großem Volumen ergibt der Reaktor den Gleichgewichtsumsatz jedes veröffentlichten Austrittsstroms bei dessen Temperatur. Industrielle Reaktoren halten ihren Umsatz bei etwa 90 bis 97 % dieses Gleichgewichts.







| Austrittsstrom | Veröffentlicht | Gleichgewicht | Annäherung |
|:---|:---|:---|:---|
| EFMA CO<sub>2</sub>-Strippen, 183 °C, N/C 2.95 | 60 % | 65.9 % | 91.0 % |
| EP 0 435 008, 183 °C, N/C 2.8 | 57 % | 64.3 % | 88.7 % |
| US 4,321,410, 195 °C, N/C 3.89 | 69.6 % | 72.0 % | 96.7 % |
| US 5,763,660 Beispiel 1, 188 °C | 73.3 % | 77.9 % | 94.1 % |



Ein Reaktor von 100 m<sup>3</sup> bei 140 bar und 183 °C, beschickt wie ein CO2-Strippreaktor mit 2000 t/d, erreicht 58.7 % Umsatz (EFMA 60 %) bei 25.1 min Flüssigkeitsverweilzeit (BREF 20 bis 30 min).

