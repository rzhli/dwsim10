# Stoffdatenpakete für Harnstoff

Die beiden Stoffdatenpakete nehmen Ammoniak, Kohlendioxid, Wasser, Harnstoff und Biuret als scheinbare Komponenten und speziieren die Flüssigkeit intern in $\ce{NH4+}$, $\ce{NH2COO-}$, $\ce{HCO3-}$ und die freien Moleküle, sodass ein Strom nie eine Ionen- oder Carbamatkomponente benötigt:


\[
\ce{2NH3 + CO2 <=> NH4+ + NH2COO-}\qquad
\ce{NH3 + CO2 + H2O <=> NH4+ + HCO3-}
\]


Die Carbamatbildung und das Hydrogencarbonatgleichgewicht sind schnell und bleiben bei jedem Flash im Gleichgewicht. Die Carbamatdehydratisierung zu Harnstoff ist langsam, daher verändern nur der Harnstoffreaktor und der Harnstoff-Stripper die Harnstoffmenge. Andere Gase (N<sub>2</sub>, O<sub>2</sub>, H<sub>2</sub>, Ar, CH<sub>4</sub>) folgen dem Henry-Gesetz oder ihrem Dampfdruck, und der Dampf ist SRK ohne binäre Parameter.

Ein Flüssigkeitsmodell kann nicht beide Druckbereiche einer Harnstoffanlage abdecken. Nach einer Neuanpassung allein an die Daten von 5 bis 30 bar blieb das Synthesemodell bei 22 % rms im Druck, daher hat jeder Bereich sein eigenes Stoffdatenpaket auf derselben Enthalpiereferenz des idealen Gases. Ströme der beiden Stoffdatenpakete lassen sich deshalb ohne Enthalpiesprung mischen.

#### Urea (Synthesis Loop)

Die Flüssigkeit ist das Elektrolyt-UNIQUAC von Isla und Irazoqui \[1\], wie es von Santos \[2\] übernommen wurde, mit den Gleichgewichtskonstanten von Anderson, der Standardfugazität von NH<sub>3</sub> und der Henry-Konstante von CO<sub>2</sub>. In der übernommenen Form ergibt das Modell Blasendrücke von 82 bis 93 bar, wo Ramasamy \[3\] 136 bis 160 bar angibt. Daher wurden fünf konstante Verschiebungen angepasst: $\ln K$ der Carbamatbildung +1.000, $\ln K$ der Carbamatdehydratisierung -0.426, $\ln K$ der Hydrogencarbonatbildung +2.508, $\ln f^0$ von NH<sub>3</sub> +0.501 und $\ln H$ von CO<sub>2</sub> -0.513. Die Zielgrößen waren der Umsatz und der Blasendruck der fünf Optimalpunkte aus Tabelle 6.2 von Ramasamy, die Korrelation von Inoue und eine Flüssigkeit des Poolkondensators (N/C 2.95, H/C 0.4, 36 % Umsatz), die bei 170 °C nahe 140 bar siedet. Die Verschiebungen hängen nicht von der Temperatur ab, daher bleiben die Reaktionsenthalpien die der Konstanten von Anderson.







| Punkt aus Tabelle 6.2 \[3\] | Umsatz | Tabelle | Blasendruck (bar) | Tabelle |
|:----------------------------|:-------|:--------|:------------------|:--------|
| W 0.0, L 2.91, 194.2 °C     | 74.4 % | 77.3 %  | 147.6             | 160.0   |
| W 0.2, L 3.04, 192.9 °C     | 71.3 % | 72.6 %  | 145.5             | 154.5   |
| W 0.4, L 3.06, 191.6 °C     | 67.4 % | 67.8 %  | 141.5             | 148.2   |
| W 0.6, L 3.08, 190.5 °C     | 63.8 % | 63.5 %  | 137.6             | 142.8   |
| W 0.8, L 3.10, 188.9 °C     | 60.4 % | 59.6 %  | 132.2             | 135.9   |



Die Umsätze auf dem Inoue-Raster liegen innerhalb von 1.8 Punkten. Wenn aus 2 NH<sub>3</sub>(g) und CO<sub>2</sub>(g) bei 185 °C Harnstoff(l) und Wasser(l) entstehen, ergibt das Stoffdatenpaket -112.5 kJ/mol, gegenüber -110.5 kJ/mol aus den NIST- und JANAF-Daten.

#### Urea (Recirculation and Finishing)

Die Flüssigkeit ist das Extended UNIQUAC von Darde \[4\] wie veröffentlicht, mit symmetrischem Wasser, rational unsymmetrischen Gelösten und dem Debye-Hückel-Term. Die Gleichgewichtskonstanten von Wasser, Ammonium, CO<sub>2</sub> und Hydrogencarbonat stammen aus der USGS-PHREEQC-Datenbank, die Carbamatkonstante aus den Bildungsdaten von Darde für $\ce{NH2COO-}$ mit NBS 1982, und die Henry-Konstanten von NH<sub>3</sub> und CO<sub>2</sub> von Rumpf und Maurer, wie Darde sie zitiert. Harnstoff und Biuret nehmen die reine Flüssigkeit als Referenz, ebenso die Paare von Wasser mit NH<sub>3</sub>, CO<sub>2</sub> und den Ionen. Das Paar Harnstoff-Wasser wurde an die IUPAC-Löslichkeit von 0 bis 100 °C und an die Schmelze des letzten Verdampfers aus US 5,273,623 angepasst (99.75 % bei 138 °C und 0.03 bar).

Gegenüber den 45 Flüssigkeiten aus Tabelle 4.1 von Ramasamy (5.41 bis 30 bar), die Darde nicht angepasst hat, beträgt der mittlere Druckfehler -2 % bei 38 % rms. Die Flüssigkeiten mit CO<sub>2</sub>/NH<sub>3</sub> bis 0.45 liegen 16 % zu niedrig, und die reicheren streuen stärker. In den Verdampfern besteht die Flüssigkeit überwiegend aus Harnstoff und Wasser mit einigen Prozent NH<sub>3</sub> und CO<sub>2</sub>, näher am verdünnten Bereich der eigenen Daten von Darde.

#### Was beide Stoffdatenpakete ergänzen

**Enthalpie:** Die Enthalpie der Flüssigkeit ist die Summe der Standardzustandsenthalpien der wahren Spezies plus der Exzessenthalpie des Aktivitätsmodells. Harnstoff und Biuret stammen aus ihren NIST-Kristallen mit den Schmelzdaten. Danach zieht das Stoffdatenpaket die Bildungsenthalpie ab, die DWSIM für jede Komponente führt.

**Dampfdruck von Harnstoff:** Harnstoff siedet in DWSIM bei 465 K, was die Schmelze in den Dampf überführen würde. Die Stoffdatenpakete verwenden Clausius-Clapeyron mit den NIST-Sublimations- und Schmelzenthalpien, verankert bei 34 Pa bei 138 °C aus dem Harnstoff, der den Verdampfer aus US 5,273,623 verlässt. Dieser Dampf enthält mitgerissene Tropfen, daher ist der Ankerwert eine obere Schranke.

**Kristallisation:** Der Flash lässt Harnstoff und Biuret ausfallen, bis die Flüssigkeit gesättigt ist, mit der NIST-Schmelzenthalpie (13.9 kJ/mol bei 405.8 K). Eine 80%ige Lösung, die auf 50 °C abgekühlt wird, hinterlässt eine Flüssigkeit mit 66.96 % gegenüber 67.03 % (IUPAC).

**Flash:** Die Stoffdatenpakete haben einen eigenen Flash: sukzessive Substitution mit adaptiver Dämpfung und der Rachford-Rice-Aufteilung, ein Tangentialebenentest des Zulaufs als Dampf und als Flüssigkeit, die Variante mit der niedrigsten Gibbs-Energie und danach die Kristallisation. Die Flashes PH, PS, PV und TV suchen die Temperatur oder den Druck darum herum.

**Dichte:** Die Flüssigkeit verwendet ideale Mischung geschätzter Molvolumina, weil die offenen Quellen keine Dichten von Harnstofflösungen angeben; der Dampf verwendet den SRK-Kompressibilitätsfaktor.

