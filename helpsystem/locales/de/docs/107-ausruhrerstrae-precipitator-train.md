# Ausrührerstraße (*Precipitator Train*)

Die Impflauge und die Impfsuspension durchlaufen hintereinander geschaltete Rührkessel. In jedem Kessel scheidet sich Gibbsit mit der Wachstumsgeschwindigkeit von White und Bateman \[16\] auf dem Impfkristall ab, so wie SysCAD sie umsetzt:



\[
G=k_{G}\exp(-E/RT)\,C^{-0.5}\left(\frac{A-A^{*}}{C}\right)^{2}\quad\mu\text{m/h}
\]


mit $k_{G}=2.5\times10^{12}$ (dem Standardwert der SysCAD-Anlage) und $E/R=8500$ K. Das Hydrat scheidet sich mit $\rho G$ je m<sup>2</sup> Impfoberfläche ab ($\rho=2420$ kg/m<sup>3</sup>), und die Oberfläche ist die spezifische Oberfläche mal dem im Kessel gehaltenen Hydrat. Die spezifische Oberfläche bleibt entweder auf dem Wert des Impfmaterials oder folgt der Teilchenzahl gleich großer Kugeln, die durch Agglomeration mit dem Kern $K\,G/(D_{i}+D_{j})$ von Livk und Ilievski sinkt. Die Kessel folgen einem Temperaturprofil, mit der Kühlleistung am Wärmeanschluss, oder laufen adiabat. Die Partikelgrößenverteilung und die Keimbildung werden nicht modelliert.







| Prüfung | Modell | Veröffentlicht |
|:---|:--:|:--:|
| Satz mit feinem Impfmaterial, 74 °C (US 4305913): A/C bei 8 / 16 h | 0.500 / 0.459 | etwa 0.475 |
| BayeX, 18 Kessel bei 65 °C \[18\]: RMS des A/C-Profils | 0.013 | (ein angepasstes $k_{G}$) |
| BayeX: Produktivität, g/L | 81.1 | 78.1 \[18\] |
| BayeX: Gewinn von 24 $\times$ 4000 gegenüber 12 $\times$ 8000 m<sup>3</sup>, g/L | 0.76 | 0.8 \[18\] |



Die Wachstumskonstante der Anlage passt zum Satzversuch, während das BayeX-Modell eine 2.5-mal höhere Konstante braucht: Die Wachstumskonstante ist ein Anpassungsparameter jeder Raffinerie.

