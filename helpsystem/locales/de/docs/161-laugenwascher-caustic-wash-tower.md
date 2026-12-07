# Laugenwäscher (*Caustic Wash Tower*)

#### Modell

Das Gas tritt unterhalb der untersten Stufe ein und die Lauge oberhalb der obersten Stufe. Auf jeder Stufe $j$ bewegt sich das CO<sub>2</sub> des Gases über den Murphree-Wirkungsgrad $E$ auf den CO<sub>2</sub>-Druck über der Flüssigkeit dieser Stufe zu, bezogen auf das Molverhältnis von CO<sub>2</sub> zum Inertgas:


\[
Y_j = Y_{j+1} + E\left(Y^*_j - Y_{j+1}\right)
\]


Die Unbekannten sind der Kohlenstoff der Flüssigkeit, die jede Stufe verlässt. Der Block führt einige gedämpfte Substitutionen und danach Newton mit einer Finite-Differenzen-Jacobi-Matrix aus. Die Substitution allein oszilliert, sobald die Lauge verbraucht ist.

**Speziation:** $Y^*_j$ ergibt sich aus der Speziation von Na<sup>+</sup>, H<sup>+</sup>, OH<sup>-</sup>, $\ce{CO3^{2-}}$, $\ce{HCO3^-}$ und gelöstem CO<sub>2</sub> im Wasser der Stufe. Die Ladungsbilanz


\[
m_{Na} + m_H = m_{OH} + m_{HCO3} + 2m_{CO3}
\]


wird nach $\log a_H$ gelöst, zusammen mit der Kohlenstoffbilanz und den Gleichgewichten


\[
K_w = \frac{a_Ha_{OH}}{a_w},\quad K_1 = \frac{a_Ha_{HCO3}}{a_{CO2}a_w},\quad
K_2 = \frac{a_Ha_{CO3}}{a_{HCO3}},\quad K_H = \frac{m_{CO2}}{P_{CO2}}
\]


Die Konstanten sind die analytischen Ausdrücke der USGS-PHREEQC-Datenbank (phreeqc.dat), die für das Carbonatsystem von Plummer und Busenberg \[6\] stammen. Bei 25 °C ergeben sie $\log K_w=-14.00$, $\log K_1=-6.352$, $\log K_2=-10.329$ und $\log K_H=-1.468$. Die Aktivitätskoeffizienten der Ionen und die Aktivität des Wassers stammen aus dem Extended-UNIQUAC-Modell des Plus-Elektrolyt-Stoffdatenpakets, mit den Parametern von Thomsen \[7\] aus dessen Datenbank. Gelöstes CO<sub>2</sub> erhält den Aktivitätskoeffizienten 1.

**Ströme:** Die Ströme enthalten die scheinbaren Komponenten Sodium Hydroxide, Sodium Carbonate und Sodium Bicarbonate, außerdem gelöstes CO<sub>2</sub> und Wasser; Peng-Robinson hält die Salze in der Flüssigphase. Wenn die Komponente Sodium Bicarbonate fehlt, schreibt der Block je 2 mol Hydrogencarbonat als 1 mol Carbonat mit CO<sub>2</sub> und Wasser. Das gewaschene Gas verlässt die Kolonne gesättigt über die oberste Stufe. Die übrigen Komponenten des Gases lösen sich nicht. Beide Austritte verlassen den Block bei einer Temperatur, die sich aus der Energiebilanz mit der Reaktionswärme ergibt, und die Stufen laufen bei dieser Temperatur.

**Ergebnisse:** Der Block gibt das CO<sub>2</sub> am Eintritt und am Austritt an (ppm mol und Masse), das zugeführte und das verbrauchte NaOH, das NaOH über den stöchiometrischen 2 mol je mol CO<sub>2</sub>, das freie NaOH, Carbonat und Hydrogencarbonat der verbrauchten Lauge, den pH-Wert der obersten und der untersten Stufe, das CO<sub>2</sub> im Gleichgewicht mit der obersten Stufe, die Reaktionswärme, das Wasser, das das Gas aufnimmt, sowie den Turmdurchmesser (Kapazitätsfaktor) und die Höhe.

#### Warum ein eigener Block

Das Plus-Stoffdatenpaket Extended UNIQUAC kann das Gas einer Anlage für grünes Ethylen aus zwei Gründen nicht durch eine DWSIM-Absorptionskolonne führen. Seine Henry-Tabelle enthält kein Ethylen, daher würde das Stoffdatenpaket Ethylen als gelöste neutrale Spezies behandeln. Wenn Ethylen eingetragen ist, konvergiert der Flash des Rohethylens (99.8 % Ethylen, 30 kg/h Wasser, 21.8 bar) nicht. Der Block belässt das Gas beim Stoffdatenpaket des Fließbilds und verwendet das Elektrolytmodell nur für die Flüssigkeit.

#### Prüfungen

- Die vier Gleichgewichtskonstanten stimmen bei 25 °C bis auf 0.006 mit den log_k-Werten von phreeqc.dat überein, und $K_2$ stimmt bei 10, 40 und 80 °C mit dem Ausdruck von \[6\] überein.

- Eine NaHCO<sub>3</sub>-Lösung mit 0.01 mol/kg hat einen pH-Wert von 8.25, gegenüber $(pK_1+pK_2)/2=8.34$.

- Der Laugenwäscher von Maia \[2\] (756 ppm CO<sub>2</sub> bei 21.8 bar, 5 Stufen, 0.10 t/h NaOH) erreicht 1.84 ppm gegenüber 2.05 ppm, wobei der Stufenwirkungsgrad von 70 % daran angepasst wurde. Das NaOH beträgt das Dreifache der stöchiometrischen Menge, und ein Drittel davon reagiert.

- Wenn weniger Natrium als CO<sub>2</sub> vorhanden ist, wird die Lauge zu Hydrogencarbonat verbraucht, und das CO<sub>2</sub> bricht durch (233 ppm mol).

- Natrium-, Kohlenstoff-, Massen- und Energiebilanz gehen in jedem Fall auf.

