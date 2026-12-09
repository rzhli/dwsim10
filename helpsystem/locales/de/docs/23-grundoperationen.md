# Grundoperationen

#### **Mischer**

##### Überblick

Der Mischer ist eine Grundoperation, die zwei oder mehr Stoffströme zu einem einzigen Austrittsstrom vereint. Er führt über alle angeschlossenen Zuläufe strenge Massen- und Energiebilanzen durch und berechnet die Zusammensetzung, die Temperatur, den Druck und die Enthalpie des Austritts aus ersten Prinzipien. Der Mischer ist eine passive Einheit. Er fügt weder Wellenarbeit noch Wärme noch Druck hinzu und bildet einen idealen adiabaten Mischpunkt ab.

##### Anschlüsse

Der Mischer akzeptiert bis zu sechs Stoffstromeintritte und erzeugt genau einen Stoffstromaustritt. Mindestens ein Eintritt und der Austritt müssen angeschlossen sein, damit die Berechnung fortgesetzt werden kann.

| **Anschluss** | **Richtung** | **Typ** | **Beschreibung**          |
|:--------------|:-------------|:--------|:--------------------------|
| Eintritt 1–6  | Eintritt     | Stoff   | Bis zu sechs Zulaufströme |
| Austritt      | Austritt     | Stoff   | Vereinigter Mischstrom    |

Anschlüsse des Mischers

##### Berechnung

Der Mischer löst die folgenden Bilanzen über alle $N$ angeschlossenen Eintrittsströme, die mit $k$ indiziert sind.

###### Gesamtmassenstrom: {#gesamtmassenstrom-.unnumbered}



\[
\dot{m}_{\text{out}}=\sum_{k=1}^{N}\dot{m}_{k}
\]


###### Massenanteile der Komponenten (Mischungsregel nach Masse): {#massenanteile-der-komponenten-mischungsregel-nach-masse-.unnumbered}



\[
w_{i,\text{out}}=\frac{{\displaystyle \sum_{k=1}^{N}\dot{m}_{k}\,w_{i,k}}}{\dot{m}_{\text{out}}}
\]


Dabei ist $w_{i,k}$ der Massenanteil der Komponente $i$ im Strom $k$ .

###### Spezifische Enthalpie (Energiebilanz, adiabat): {#spezifische-enthalpie-energiebilanz-adiabat-.unnumbered}



\[
h_{\text{out}}=\frac{{\displaystyle \sum_{k=1}^{N}\dot{m}_{k}\,h_{k}}}{\dot{m}_{\text{out}}}
\]


##### Austrittsdruck (vom Benutzer einstellbar)

Die Austrittstemperatur und der Phasenzustand werden nicht direkt vorgegeben. Der Austrittsstrom wird bei dem berechneten Wert $(P_{\text{out}},h_{\text{out}})$ einer Flash-Berechnung zugeführt, und das thermodynamische Stoffdatenpaket bestimmt daraus die Temperatur und die Phasenanteile.

Wenn nur ein einziger Eintrittsstrom einen Durchfluss ungleich null führt, wird der Austritt direkt von diesem Strom übernommen, ohne einen Mischungs-Flash durchzuführen, was die Rechenleistung verbessert.

##### Berechnungsmodus für den Druck

Weil die Eintrittsströme mit unterschiedlichen Drücken ankommen können, muss der Benutzer festlegen, wie der Austrittsdruck bestimmt wird:

| **Modus** | **Beschreibung** |
|:---|:---|
| Minimum (Standard) | Der Austrittsdruck entspricht dem niedrigsten Druck aller angeschlossenen Eintrittsströme. Das ist die physikalisch konservative Wahl, weil sie das Druckniveau darstellt, bei dem alle Ströme ohne Rückströmung nebeneinander bestehen können. |
| Maximum | Der Austrittsdruck entspricht dem höchsten Druck aller Eintrittsströme. Nützlich, wenn ein Mischpunkt hinter einem Rückschlagventil modelliert wird, bei dem der Strom mit dem höchsten Druck den Systemdruck bestimmt. |
| Mittelwert | Der Austrittsdruck ist das arithmetische Mittel aller Eintrittsdrücke. Geeignet als Näherung, wenn die Eintrittsdrücke nahe beieinander liegen. |

Berechnungsmodi für den Druck des Mischers

##### Dynamischer Modus

Der Mischer unterstützt die dynamische Simulation. Im dynamischen Modus wird der Austrittsdruck auf alle Eintrittsströme zurückübertragen (statt aus ihnen abgeleitet zu werden), sodass die vorgelagerten Apparate den Druck vorgeben. Die Massen- und Energiebilanzen bleiben identisch zum stationären Zustand.

#### **Teiler**

##### Überblick

Der Teiler teilt einen einzelnen Stoffstrom in zwei oder drei Austrittsströme auf. Alle Austritte haben dieselbe Temperatur, denselben Druck, dieselbe Zusammensetzung und dieselbe spezifische Enthalpie wie der Eintritt. Der Teiler führt weder eine Phasentrennung noch einen Wärmeaustausch noch eine Änderung der Zusammensetzung durch. Er ist eine rein mechanische Einrichtung zur Verteilung des Durchflusses, vergleichbar mit einem Rohr-T-Stück oder einem Verteiler.

##### Anschlüsse

Der Teiler hat einen Stoffstromeintritt und bis zu drei Stoffstromaustritte. Die Austrittsanschlüsse müssen der Reihe nach angeschlossen werden: Anschluss 2 kann nur verwendet werden, wenn Anschluss 1 bereits angeschlossen ist, und Anschluss 3 nur, wenn Anschluss 2 bereits angeschlossen ist.

| **Anschluss** | **Richtung** | **Typ** | **Beschreibung**                |
|:--------------|:-------------|:--------|:--------------------------------|
| Eintritt      | Eintritt     | Stoff   | Einzelner Zulaufstrom           |
| Austritt 1    | Austritt     | Stoff   | Erster Produktstrom             |
| Austritt 2    | Austritt     | Stoff   | Zweiter Produktstrom (optional) |
| Austritt 3    | Austritt     | Stoff   | Dritter Produktstrom (optional) |

Anschlüsse des Teilers

##### Betriebsmodi

Der Teiler unterstützt drei Betriebsmodi, die festlegen, wie die Austrittsströme vorgegeben werden:

| **Modus** | **Beschreibung** |
|:---|:---|
| Aufteilungsverhältnisse (Standard) | Der Benutzer gibt für jeden Austritt dimensionslose Aufteilungsanteile $\alpha_1, \alpha_2, \ldots$ vor. Die Anteile müssen die Summe 1 ergeben. Der letzte Anteil wird immer automatisch als Ergänzung der übrigen berechnet. |
| Spezifikation des Massenstroms | Der Benutzer gibt den Massenstrom (kg/s) für die Austritte 1 und (optional) 2 vor. Der verbleibende Austritt erhält den Rest des Massenstroms am Eintritt. Die vorgegebenen Ströme dürfen den gesamten Massenstrom am Eintritt nicht überschreiten. |
| Spezifikation des Molenstroms | Der Benutzer gibt den Molenstrom (kmol/s) für die Austritte 1 und (optional) 2 vor. Der verbleibende Austritt erhält den Rest des Molenstroms am Eintritt. Die vorgegebenen Ströme dürfen den gesamten Molenstrom am Eintritt nicht überschreiten. |

Betriebsmodi des Teilers

##### Berechnung

###### Modus Aufteilungsverhältnisse: Massenströme der Austritte {#modus-aufteilungsverhältnisse-massenströme-der-austritte-.unnumbered}



\[
\dot{m}_{i}=\alpha_{i}\,\dot{m}_{\text{in}},\qquad\sum_{i=1}^{n}\alpha_{i}=1
\]


Der letzte Aufteilungsanteil wird immer als Ergänzung berechnet:



\[
\alpha_{n}=1-\sum_{i=1}^{n-1}\alpha_{i}
\]


###### Modus Spezifikation des Massenstroms: {#modus-spezifikation-des-massenstroms-.unnumbered}



\[
\begin{align}
\dot{m}_{1} & =\dot{m}_{\text{spec},1}\\
\dot{m}_{2} & =\dot{m}_{\text{spec},2}\quad\text{(if three outlets)}\\
\dot{m}_{n} & =\dot{m}_{\text{in}}-\sum_{i=1}^{n-1}\dot{m}_{\text{spec},i}
\end{align}
\]


mit der Nebenbedingung $\dot{m}{\text{spec},1}+\dot{m}{\text{spec},2}\leq\dot{m}_{\text{in}}$ .

###### Modus Spezifikation des Molenstroms (*Stream Mole Flow Specification*) {#modus-spezifikation-des-molenstroms-stream-mole-flow-specification-.unnumbered}

Identisch aufgebaut wie die Spezifikation des Massenstroms, angewendet auf die Molenströme $\dot{n}_{i}$ .

###### Übertragung der Eigenschaften {#übertragung-der-eigenschaften-.unnumbered}

Für jeden Austritt $i$ gilt unabhängig vom Modus:



\[
T_{i}=T_{\text{in}},\quad P_{i}=P_{\text{in}},\quad h_{i}=h_{\text{in}},\quad x_{c,i}=x_{c,\text{in}}\;\forall c
\]


An den Austrittsströmen wird keine Flash-Berechnung durchgeführt: Sie übernehmen den Phasenzustand und die Zusammensetzung des Eintritts unverändert.

##### Spezifikationen der Aufteilungsanteile

| **Eigenschaft** | **Zugriff** | **Beschreibung** |
|:---|:---|:---|
| $\alpha_1$ (SR1) | Lesen/Schreiben | Aufteilungsanteil für Austritt 1 |
| $\alpha_2$ (SR2) | Lesen/Schreiben | Aufteilungsanteil für Austritt 2 (nur im Modus mit drei Austritten) |
| $\alpha_3$ (SR3) | Nur Lesen | Automatisch berechnete Ergänzung: $1 - \alpha_1 - \alpha_2$ |

Eigenschaften der Aufteilungsanteile

##### Dynamischer Modus

Der Teiler unterstützt die dynamische Simulation. Im dynamischen Modus wird der Eintrittsstrom rückwärts als Summe aller Austrittsströme berechnet, sodass Druckvorgaben stromabwärts die Aufteilung bestimmen können. Zusammensetzung und thermische Eigenschaften werden weiterhin unverändert vom Eintritt auf alle Austritte übertragen.

##### Einschränkungen und Validierung

Die Austrittsanschlüsse müssen der Reihe nach angeschlossen werden.

Im Modus Aufteilungsverhältnisse (*Split Ratios*) müssen alle Anteile in $[0,1]$ liegen und die Summe 1 ergeben.

In den Modi mit Spezifikation des Massen- oder Molenstroms darf die Summe der vorgegebenen Austrittsströme den gesamten Eintrittsstrom nicht überschreiten. Wenn diese Bedingung verletzt wird, löst die Simulation einen Fehler aus.

#### **Abscheidebehälter**

##### Überblick

Der Abscheidebehälter (*Separator Vessel*), auch als Flash-Behälter bekannt, ist eine Grundoperation, die einen gemischten Zulaufstrom auf der Grundlage des thermodynamischen Gleichgewichts in seine Dampf- und Flüssigphase trennt. Er gehört zu den am häufigsten verwendeten Apparaten in der Simulation chemischer Prozesse und stellt Behälter dar, in denen eine Druckabsenkung oder die Zufuhr bzw. Abfuhr von Wärme dazu führt, dass ein Zulauf teilweise verdampft oder kondensiert, sodass die entstehenden Phasen getrennt abgezogen werden können.

In DWSIM akzeptiert der Abscheidebehälter (*Separator Vessel*) bis zu sechs Stoffstromeintritte und einen optionalen Energiestrom (Wärme). Er erzeugt bis zu vier Stoffstromaustritte, nämlich einen für die Dampfphase, einen oder zwei für Flüssigphasen und einen Hilfsaustritt, sowie einen optionalen Energieaustritt.

##### Betriebsmodi

Der Abscheidebehälter (*Separator Vessel*) unterstützt zwei Modi der Phasentrennung:

- **Two-Phase Separation**: Der Behälter trennt den Zulauf in eine Dampfphase und eine einzige Flüssigphase. Das ist der Standardmodus für die meisten Anwendungen eines Flash-Behälters.

- **Three-Phase Separation:** Der Behälter trennt den Zulauf in eine Dampfphase, eine leichte Flüssigphase und eine schwere Flüssigphase. Dieser Modus wird verwendet, wenn sich zwei nicht mischbare Flüssigphasen bilden (z. B. eine wässrige und eine organische Phase). Die leichtere Flüssigkeit (mit der geringeren Dichte) wird zum ersten Flüssigkeitsaustritt geleitet und die schwerere Flüssigkeit (mit der höheren Dichte) zum zweiten. Wenn Feststoff vorhanden ist, wird er entsprechend dem Verhältnis der jeweiligen Massenströme auf die Flüssigkeitsaustritte verteilt.

##### Berechnungsmodi

Es stehen vier Berechnungsmodi zur Verfügung, die jeweils festlegen, wie die Bedingungen des Flash-Gleichgewichts bestimmt werden:

- **Adiabat** (*Adiabatic*): Der Behälter arbeitet ohne Wärmeaustausch mit der Umgebung. Wenn mehrere Eintrittsströme vorhanden sind, werden sie gemischt, und bei den Bedingungen des Gemisches wird ein Druck-Enthalpie-Flash (PH-Flash) durchgeführt. Bei einem einzelnen Eintrittsstrom entsprechen die Bedingungen am Austritt denen am Eintritt, ohne dass eine zusätzliche Gleichgewichtsberechnung erfolgt.

- **Veraltet** (*Legacy*): Die Trennung erfolgt bei einer vorgegebenen Temperatur und einem vorgegebenen Druck. Der Benutzer kann die Eintrittstemperatur, den Eintrittsdruck oder beide überschreiben. Wenn ein Energiestrom angeschlossen ist, wird seine Wärmeleistung vor der Flash-Berechnung zum System addiert.

- **Isothermic (Heating/Cooling)**: Dem System wird eine vorgegebene Wärmemenge zugeführt oder entzogen, während die Temperatur konstant bleibt. Der Behälter passt seinen Betriebsdruck an, um die Energiebilanz bei der gegebenen Temperatur zu erfüllen.

- **Isobaric (Heating/Cooling):** Dem System wird eine vorgegebene Wärmemenge zugeführt oder entzogen, während der Druck konstant bleibt. Der Behälter passt seine Betriebstemperatur an, um die Energiebilanz bei dem gegebenen Druck zu erfüllen.

##### Behandlung des Eintrittsdrucks

Wenn mehrere Eintrittsströme angeschlossen sind, muss der Behälter für die Flash-Berechnung einen einzigen Betriebsdruck bestimmen. Es stehen drei Optionen zur Verfügung:

- **Minimum (Standard)**: Verwendet den niedrigsten Druck aller angeschlossenen Eintrittsströme.

- **Maximum:** Verwendet den höchsten Druck aller angeschlossenen Eintrittsströme.

- **Mittel** (*Average*): Verwendet das arithmetische Mittel der Drücke aller Eintrittsströme.

##### Wärmeübertragung und Energieströme

Ein optionaler Energieeintrittsstrom kann angeschlossen werden, um dem Behälter Wärme zuzuführen oder zu entziehen. Außerdem steht eine Option für eine strenge Wärmebilanz zur Verfügung, die die Wärmeübertragung durch die Behälterwände berücksichtigt, einschließlich der Wärmeleitfähigkeit des Wandmaterials, der Isolierschichten, der Umgebungstemperatur und optional der Sonneneinstrahlung. Wenn sie aktiviert ist, berechnet die strenge Wärmebilanz die inneren und äußeren Wärmeübergangskoeffizienten und passt die Energiebilanz des Behälters entsprechend an.

##### Dimensionierung des Behälters

Der Abscheidebehälter (*Separator Vessel*) enthält eingebaute Dimensionierungsrechnungen für vertikale und horizontale Ausführungen. Die Dimensionierungsroutine schätzt den Durchmesser und die Länge (oder Höhe) des Behälters anhand der Abscheidegeschwindigkeit des Dampfes, die eine Funktion des Dichteunterschieds zwischen Flüssigkeit und Dampf ist. Zu den wichtigsten Dimensionierungsparametern gehören:

- **Dimension Ratio:** Das Verhältnis von Länge zu Durchmesser (Standard: 3).

- **Schwallfaktor** (*Surge Factor*): Ein Überdimensionierungsfaktor, der auf das berechnete Volumen angewendet wird (Standard: 1,2).

- **Verweilzeit** (*Residence Time*): Die erforderliche Verweilzeit der Flüssigkeit in Sekunden (Standard: 5 s).

- **Wanddicke** (*Wall Thickness*): Die Dicke des Behältermantels in Metern (Standard: 0.01 m).

- **Wandmaterial** (*Wall Material*): Zur Auswahl stehen Stahl, Kohlenstoffstahl, Gusseisen, Edelstahl und handelsübliches Kupfer.

- **Bodenform** (*Head Type*): Die Geometrie der Behälterböden, etwa Ellipsoidal (2:1), Hemispherical oder Torispherical (ASME F&D).

Die Durchmesser der Stutzen für den Eintritt, den Dampfaustritt und den Flüssigkeitsaustritt werden ebenfalls anhand von Geschwindigkeitsgrenzen geschätzt.

##### Dynamischer Modus

Der Abscheidebehälter (*Separator Vessel*) unterstützt die dynamische (zeitabhängige) Simulation. Im dynamischen Modus verfolgt der Behälter den Inhalt (Holdup) an Flüssigkeit und Dampf im Behälter über die Zeit, und der Flüssigkeitsstand ändert sich, wenn sich die Eintritts- und Austrittsströme ändern. Zu den wichtigsten dynamischen Parametern gehören das Behältervolumen, der Flüssigkeitsstand, der Betriebsdruck und eine Untergrenze für den Druck. Der Inhalt des Behälters kann aus einem Eintrittsstrom initialisiert oder zu Beginn eines dynamischen Laufs auf leer zurückgesetzt werden.

#### Sicherheitsventil (Pressure Safety Valve / Relief Valve) {#sicherheitsventil-pressure-safety-valve-relief-valve}

##### Überblick

Das Sicherheitsventil, auch als Pressure Safety Valve (PSV) oder Entlastungsventil bezeichnet, ist eine Grundoperation, die für dynamische Simulationen entwickelt wurde. Es bildet eine federbelastete Druckentlastungseinrichtung ab, die unter Druck stehende Apparate (wie Abscheidebehälter, Rohre, Tanks und Reaktoren) davor schützen soll, die sicheren Betriebsdruckgrenzen zu überschreiten. Wenn der Eintrittsdruck über einen vom Benutzer festgelegten Sollwert steigt, öffnet das Ventil schrittweise, sodass Fluid abströmen kann, bis der Druck abgebaut ist. Wenn der Druck wieder unter den Sollwert fällt, schließt das Ventil.

In DWSIM ist das Sicherheitsventil als Druckveränderer klassifiziert und verwendet das Namenspräfix „PSV-“. Es wird auf der Eintrittsseite an den unter Druck stehenden Apparat und auf der Austrittsseite an eine nachgeschaltete Entlastungsleitung (Relief Header), einen Entspannungsbehälter (Blowdown Drum) oder die Atmosphäre angeschlossen. Weil es speziell für die dynamische Simulation entwickelt wurde, führt seine Methode Calculate im stationären Zustand keine Berechnung durch: Das Ventil wird nur bei Läufen des dynamischen Integrators aktiv.

##### Anschlüsse

Das Sicherheitsventil hat zwei Anschlüsse:

| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Eintritt | Ein | Angeschlossen an den unter Druck stehenden Apparat (Behälter, Rohr usw.) |
| Austritt | Aus | Angeschlossen an das Entlastungsziel (Entspannungssystem, Fackel, Atmosphäre) |

Anschlüsse des Sicherheitsventils

Damit das Ventil bei der dynamischen Simulation korrekt arbeitet, muss bei den Eintritts- und den Austrittsströmen der Typ der dynamischen Spezifikation auf Druck gesetzt sein.

##### Druck-Sollwerte

Zwei Druckschwellen bestimmen das Verhalten des Ventils:

- **Sollwertdruck** (*Set Point Pressure*): Der Druck, bei dem das Ventil zu öffnen beginnt. Unterhalb dieses Drucks bleibt das Ventil vollständig geschlossen, und es strömt kein Fluid hindurch.

- **Vollöffnungsdruck** (*Fully Opened Pressure*): Der Druck, bei dem das Ventil seine maximale Öffnung erreicht. Zwischen dem Sollwert und diesem Wert ändert sich die Öffnung des Ventils stetig.

Der Öffnungsgrad des Ventils in Prozent wird wie folgt berechnet:



\[
\text{Opening} (\%) = \frac{P_{\text{inlet}} - P_{\text{set point}}}{P_{\text{fully opened}} - P_{\text{set point}}}
\]


Dieser Wert wird auf den Bereich zwischen 0 % (vollständig geschlossen) und 100 % (vollständig offen) begrenzt, sodass das Ventil modulierend arbeitet und nicht einfach nur ein- oder ausschaltet.

| **Buchstabe** | **Fläche (in<sup>2</sup>)** | **Fläche (cm<sup>2</sup>)** |
|:--------------|----------------------------:|----------------------------:|
| D             |                        0.11 |                        0.71 |
| E             |                        0.20 |                        1.26 |
| F             |                        0.31 |                        1.98 |
| G             |                        0.50 |                        3.24 |
| H             |                        0.79 |                        5.06 |
| J             |                        1.29 |                        8.30 |
| K             |                        1.84 |                       11.85 |
| L             |                        2.85 |                       18.40 |
| M             |                        3.60 |                       23.23 |
| N             |                        4.34 |                       28.00 |
| P             |                        6.38 |                       41.16 |
| Q             |                       11.05 |                       71.29 |
| R             |                       16.00 |                      103.22 |
| T             |                       26.00 |                      167.74 |

Standardöffnungsgrößen nach API 526

##### Korrekturkoeffizienten

Drei dimensionslose Koeffizienten erlauben es dem Benutzer, reale Abweichungen vom idealen Düsendurchfluss zu berücksichtigen:

- **Ausflusskoeffizient** (*Discharge Coefficient*) ( $K_{d}$ ): Berücksichtigt Verluste durch die tatsächliche Ventilgeometrie im Vergleich zu einer idealen Düse. Standard: 1.0.

- **Gegendruckkoeffizient** (*Back Pressure Coefficient*) ( $K_{b}$ ): Korrigiert den Einfluss des Drucks stromabwärts (Gegendruck) auf die Abblaseleistung des Ventils, was besonders bei Ventilen mit Balg oder bei vorgesteuerten Ventilen wichtig ist. Standard: 1.0.

- **Viskositätskoeffizient** (*Viscosity Coefficient*) ( $K_{v}$ ): Korrigiert den Einfluss der Viskosität des Fluids auf den Durchfluss durch die Öffnung, was bei hochviskosen Flüssigkeiten relevant ist. Standard: 1.0.

##### Kennlinien des Ventils

Der Zusammenhang zwischen dem Öffnungsgrad des Ventils in Prozent und seinem effektiven Durchflusskoeffizienten ( $K_{v}/K_{v,\text{max}}$ ) kann mit einem von fünf Kennlinientypen konfiguriert werden:

- **Linear:** Der Durchflusskoeffizient ist direkt proportional zum Öffnungsgrad. Das ist die Standardeinstellung.

- **Gleichprozentig** (*Equal Percentage*): Der Durchflusskoeffizient folgt einer Exponentialkurve, die bei kleinen Öffnungen kleine und nahe der vollen Öffnung große Änderungen des Durchflusses ergibt. Ein Kennlinienparameter steuert die Form der Kurve.

- **Schnellöffnend** (*Quick Opening*): Der Durchflusskoeffizient folgt einer Wurzelkurve, die bei kleinen Öffnungen einen starken anfänglichen Anstieg des Durchflusses ergibt, der abflacht, wenn das Ventil weiter öffnet.

- **Benutzerdefinierter Ausdruck** (*User-Defined Expression*): Ein mathematischer Ausdruck wird zur Laufzeit ausgewertet. Die Variable $OP$ steht für den Öffnungsgrad in Prozent (0–100), und die üblichen mathematischen Funktionen stehen zur Verfügung.

- **Datentabelle** (*Data Table*): Der Benutzer gibt eine Tabelle mit Wertepaaren aus Öffnungsgrad in Prozent und $K_{v}/K_{v,\text{max}}$ in Prozent vor, und das Ventil interpoliert während der Simulation zwischen ihnen.

Die zugehörigen Gleichungen lauten:



\[
K_{vc} = \frac{OP}{100} \quad \text{(Linear)}
\]




\[
K_{vc} = R^{\left(\frac{OP}{100} - 1\right)} \quad \text{(Equal Percentage, where } R \text{ is the characteristic parameter)}
\]




\[
K_{vc} = \sqrt{\frac{OP}{100}} \quad \text{(Quick Opening)}
\]


##### Berechnung des Durchflusses

In jedem dynamischen Zeitschritt bestimmt das Ventil den Massenstrom durch die Öffnung abhängig von der Phase des eintretenden Fluids.

- **Dampfstrom (Gasstrom)**: Das Ventil prüft zuerst, ob die Strömung kritisch (Schallgeschwindigkeit) ist, indem es das Druckverhältnis zwischen Austritt und Eintritt mit dem kritischen Druckverhältnis vergleicht:



\[
r_c = \left(\frac{2}{\gamma + 1}\right)^{\frac{\gamma}{\gamma - 1}}
\]


Dabei ist $\gamma=C_{p}/C_{v}$ das Verhältnis der Wärmekapazitäten des Gases.

- **Kritische Strömung** (*Choked flow*) (wenn $P_{2}/P_{1}\geq r_{c}$ ):



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot K_b \cdot
\sqrt{\frac{P_1 \cdot \gamma}{v_1} \cdot
\left(\frac{2}{\gamma + 1}\right)^{\frac{\gamma - 1}{\gamma + 1}}}
\]


- **Unkritische Strömung** (wenn $P_{2}/P_{1}<r_{c}$ ):



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot
\sqrt{\frac{P_1}{v_1} \cdot \frac{2\gamma}{\gamma + 1} \cdot
\left[\left(\frac{P_2}{P_1}\right)^{\frac{2}{\gamma}} -
\left(\frac{P_2}{P_1}\right)^{\frac{\gamma + 1}{\gamma}}\right]}
\]


- **Flüssigkeitsstrom:**



\[
\dot{m} = A \cdot K_{vc} \cdot K_d \cdot K_v \cdot
\sqrt{2 \cdot (P_1 - P_2) \cdot \rho}
\]


Dabei ist $A$ die Fläche der Öffnung, $P_{1}$ und $P_{2}$ sind der Druck am Eintritt und am Austritt, $v_{1}$ ist das spezifische Volumen am Eintritt, und \$\rho\$ ist die Dichte der Flüssigkeit am Eintritt.

Die Entspannung über das Ventil wird als isenthalp behandelt: Die Enthalpie des Austrittsstroms entspricht der Enthalpie des Eintrittsstroms, und die Zusammensetzung des Fluids bleibt unverändert.

**Hinweis:** Eine Zweiphasenströmung (gemischt aus Dampf und Flüssigkeit) durch das Ventil wird derzeit nicht unterstützt. Wenn der Dampfanteil am Eintritt zwischen 0.01 und 0.99 liegt, löst die Berechnung einen Fehler aus.

##### Zusammenfassung der wichtigsten Spezifikationen

| **Eigenschaft** | **Beschreibung** | **Standard** |
|:---|:---|:--:|
| Sollwertdruck | Druck, bei dem das Ventil zu öffnen beginnt | 0 Pa |
| Vollöffnungsdruck | Druck, bei dem das Ventil zu 100% offen ist | 0 Pa |
| Öffnungsfläche | Effektive Durchflussfläche der Ventildüse | 0.71 cm<sup>2</sup> (Buchstabe D) |
| Ausflusskoeffizient ($K_d$) | Korrektur der geometrischen Strömungsverluste | 1.0 |
| Gegendruckkoeffizient ($K_b$) | Korrektur des Drucks stromabwärts | 1.0 |
| Viskositätskoeffizient ($K_v$) | Korrektur der Viskosität des Fluids | 1.0 |
| Kennlinientyp | Kurve des Zusammenhangs zwischen Öffnung und $K_v$ | Linear |

Wichtige Spezifikationen des Sicherheitsventils

##### Hinweise zur Verwendung

- Das Sicherheitsventil ist nur bei dynamischen Simulationsläufen aktiv. Im stationären Modus führt es keine Berechnung durch.

- Schließen Sie den Eintrittsanschluss an eine unter Druck stehende Grundoperation (Abscheidebehälter, Rohrsegment, Tank) und den Austritt an das Entlastungsziel an.

- Beide angeschlossenen Ströme müssen den Typ der dynamischen Spezifikation **Druck** (*Pressure*) verwenden.

- Setzen Sie den Sollwertdruck auf den maximal zulässigen Betriebsdruck (MAWP) des Apparates oder auf die gewünschte Ansprechschwelle und den Vollöffnungsdruck auf den Druck bei Akkumulation (typischerweise 10–21 % über dem Sollwert, gemäß den geltenden Regelwerken).

- Wählen Sie die passende Öffnungsgröße nach API 526 oder verwenden Sie das eingebaute Werkzeug zur PSV-Dimensionierung, um die richtige Öffnungsfläche für Ihr Szenario zu bestimmen.

- Passen Sie die Korrekturkoeffizienten anhand der Herstellerdaten des Ventils oder der geltenden Norm (API 520/521) an.

##### Öffnungsfläche

Die Öffnungsfläche legt die effektive Durchflussfläche des Ventils bei voller Öffnung fest. Der Benutzer kann einen eigenen Wert eingeben oder aus einer Reihe standardisierter Öffnungsbuchstaben nach API 526 wählen:

#### **Tank**

In DWSIM prägt das Tank-Modell dem Prozessfluid einen vom Benutzer vorgegebenen Druckverlust bei konstanter Temperatur auf (adiabate Betriebsweise).

###### *Eingabeparameter* {#eingabeparameter-1-.unnumbered}

- Druckverlust: Druckdifferenz zwischen dem Austritts- und dem Eintrittsstrom.

###### *Berechnungsmethode* {#berechnungsmethode-1-.unnumbered}

Der Austrittsdruck wird als Eintrittsdruck minus dem vorgegebenen Druckverlust berechnet. Die Temperatur wird als konstant angenommen (kein Wärmeaustausch). Anschließend wird bei den Bedingungen am Austritt ein TP-Flash durchgeführt, um die Phasenverteilung und die thermodynamischen Eigenschaften des Austrittsstroms zu bestimmen.

###### *Ausgabeparameter* {#ausgabeparameter-2-.unnumbered}

Für dieses Objekt gibt es keine Ausgabeparameter.

#### **Rohrsegment**

Die Grundoperation Rohrsegment (*Pipe Segment*) modelliert die ein- und zweiphasige Strömung eines Fluids durch Rohrleitungssysteme und berechnet den Druckverlust und die Wärmeübertragung entlang der Rohrlänge. Es stehen mehrere weit verbreitete Korrelationen für den Druckverlust zur Verfügung (siehe unten). Das thermische Profil kann streng berechnet werden, indem Wärmeübergangskoeffizienten und Umgebungsbedingungen vorgegeben werden. Wenn mehrere Rohrsegmente mit der logischen Operation Rückführung (Recycle) kombiniert werden, lassen sich komplexe Rohrnetze (z. B. Wasserverteilungssysteme) modellieren.

Das Rohr ist in Abschnitte unterteilt, von denen jeder ein gerades Rohr, eine Armatur (Ventil, Bogen, T-Stück usw.) oder eine Höhenänderung darstellen kann. Jeder Abschnitt ist außerdem in eine vom Benutzer vorgegebene Anzahl von Inkrementen unterteilt, damit die Profile von Druck und Temperatur numerisch integriert werden können.

###### *Eingabeparameter* {#eingabeparameter-2-.unnumbered}

- Hydraulisches Profil: Mit dem Editor für das hydraulische Profil des Rohrs kann der Benutzer für jeden Abschnitt den Typ (gerades Rohr, Armatur usw.), die Anzahl der Recheninkremente, das Rohrmaterial, die Länge, die Höhenänderung, den Innen- und den Außendurchmesser und, bei einem geraden Abschnitt, seinen Azimut in der Draufsicht festlegen.

- Korrelation für den Druckverlust: Wählen Sie das Modell, das für die Berechnung des Druckverlusts im Rohrsegment verwendet werden soll.

- Thermisches Profil: Im Editor für das thermische Profil kann festgelegt werden, wie das Temperaturprofil im Rohr berechnet werden soll. Die Einstellungen in diesem Fenster gelten für das **gesamte** Rohrsegment. Änderungen werden automatisch gespeichert.

###### *Die Rohrführung in 2.5D zeichnen* {#die-rohrführung-in-2.5d-zeichnen-.unnumbered}

Die Schaltfläche Draw in 2.5D des Editors für das hydraulische Profil öffnet die Rohrführung in einer 2.5D-Ansicht, sowohl in der klassischen als auch in der plattformübergreifenden Oberfläche. Die Ansicht funktioniert wie der Plant Designer des Rohrnetzes: Jeder gerade Abschnitt ist ein Schenkel, der dort beginnt, wo der vorige endet. Seine Länge und seine Höhenänderung legen fest, wie weit er verläuft und wie stark er ansteigt, und sein Azimut legt seine Richtung in der Draufsicht fest, in Grad von Osten (+X) in Richtung Norden (+Y). Die Armaturen sitzen auf den Punkten zwischen den Schenkeln, und die Ansicht zeichnet sie in der Ebene des Rohrs, wie es eine Rohrleitungsisometrie tut: Die Spindeln der Ventile zeigen nach oben, die Bögen runden ihre Ecken ab, und die Reduzierstücke, T-Stücke, Blenden sowie der Eintritt und der Austritt haben eigene Symbole. Die Berechnung liest den Azimut nicht, sodass die Führung in der Draufsicht die Ergebnisse nicht verändert.

Mit dem Rohrwerkzeug zeichnet der Benutzer die Rohrführung auf einem Raster aus Würfeln, mit einem Klick je Ecke, und die Steuerelemente Level, Step, Snap und die Achsen funktionieren wie im Plant Designer. Wenn im Feld Fitting eine Armatur gewählt ist, setzt ein Klick auf einen Punkt sie dorthin. Die Felder für Rohr und Material legen die Größe und das Wandmaterial der Schenkel fest, die der Benutzer als Nächstes zeichnet, und der Schenkel, die ausgewählt sind. **Auf Profil anwenden** (*Apply to Profile*) schreibt die Zeichnung als Abschnitte in der Reihenfolge ab dem Eintritt in das Profil zurück, und der Editor zeigt sie sofort an. Wenn Elbows at New Corners angehakt ist, fügt Apply to Profile außerdem an jeder neuen Ecke, die keinen Bogen hat, einen Bogen hinzu. Wenn ein Abschnitt aus dem Profil stammt, behält er seine Inkremente, seine Rauheit und seine Wandleitfähigkeit. **Profil lesen** (*Read Profile*) zeichnet das Profil erneut, und sowohl Read Profile als auch Close fragen nach, bevor sie Änderungen verwerfen, die der Benutzer noch nicht angewendet hat.

Wenn Elevations eingeschaltet ist, markiert die Ansicht jeden waagerechten Rohrabschnitt, der über oder unter dem Niveau 0 liegt, mit einer gestrichelten Linie hinunter auf das Niveau 0 und seiner Höhe über bzw. unter diesem Niveau, zum Beispiel EL +5.00 m. Das Niveau 0 ist die Höhe des Eintritts. Labels zeigt die Namen der Armaturen an, Sizes ergänzt die Rohrgrößen, und **PNG exportieren** (*Export PNG*) speichert die Ansicht als Bild.

Das Profil behält außerdem den Punkt, an dem das Rohr in der Anlage beginnt. Wenn der Assistent Import Pipe Segment from Piping Isometric oder das Rohrnetz (*Pipe Network*) ein Profil schreibt, gibt er jedem Schenkel seinen Azimut und dem Profil seinen Startpunkt, sodass die 2.5D-Ansicht und das 3D-Modell das Rohr dort zeichnen, wo die Isometrie oder das Netz es platziert.




![Die Führung eines Rohrsegments in der 2.5D-Ansicht der klassischen Oberfläche, mit seinen Schieber-, Rückschlag- und Kugelventilen, den Bögen an seinen Ecken und der Höhe seines oberen Abschnitts.](images/screens_pipe/route_designer.png)

*Die Führung eines Rohrsegments in der 2.5D-Ansicht der klassischen Oberfläche, mit seinen Schieber-, Rückschlag- und Kugelventilen, den Bögen an seinen Ecken und der Höhe seines oberen Abschnitts.*



###### *Berechnungsmethode* {#berechnungsmethode-2-.unnumbered}

Das Rohrsegment wird gelöst, indem schrittweise entlang der Rohrlänge vorgegangen wird und bei jedem Inkrement gekoppelte Massen- und Energiebilanzen durchgeführt werden. Der Algorithmus verwendet drei ineinander verschachtelte Iterationsschleifen: Die äußere Schleife geht die aufeinanderfolgenden Inkremente durch, die mittlere Schleife lässt die Temperatur konvergieren, und die innere Schleife lässt den Druck konvergieren. Das Verfahren bei jedem Inkrement ist wie folgt:

1.  Die Eintrittstemperatur und der Eintrittsdruck werden verwendet, um den Austrittsdruck und die Austrittstemperatur des Inkrements zu schätzen.

2.  Die Fluideigenschaften werden beim arithmetischen Mittel der Bedingungen am Eintritt und der geschätzten Bedingungen am Austritt ausgewertet.

3.  Mit den berechneten Eigenschaften und dem Eintrittsdruck wird der Druckverlust berechnet. Daraus wird der Austrittsdruck berechnet.

4.  Der berechnete Austrittsdruck wird mit der ursprünglichen Schätzung verglichen. Wenn die Differenz die Konvergenztoleranz überschreitet, wird die Schätzung aktualisiert, und die Schritte 2–3 werden wiederholt.

5.  Sobald die innere Schleife konvergiert ist, wird die Austrittstemperatur berechnet. Wenn der globale Wärmedurchgangskoeffizient (U) vorgegeben wurde, wird die Austrittstemperatur aus der folgenden Gleichung berechnet:\


\[
Q=UA\Delta T_{ml}
\]


    \
    Dabei sind: $Q$ = übertragene Wärme, $A$ = Wärmeübertragungsfläche (Außenfläche) und $\Delta T_{ml}$ = logarithmische mittlere Temperaturdifferenz.

6.  Die berechnete Temperatur wird mit der geschätzten verglichen. Wenn ihre Differenz die vorgegebene Toleranz überschreitet, wird eine neue Temperatur geschätzt, und neue Eigenschaften werden berechnet (zurück zu Schritt 2).

7.  Sobald Druck und Temperatur innerhalb ihrer jeweiligen Toleranzen konvergiert sind, werden die berechneten Bedingungen am Austritt zu den Bedingungen am Eintritt des nächsten Inkrements, und das Verfahren wird wiederholt.

###### *Ausgabeparameter* {#ausgabeparameter-3-.unnumbered}

- Delta-T: Temperaturänderung im Rohrsegment.

- Delta-P: Druckänderung im Rohrsegment.

- Heat exchanged: Wärmemenge, die mit der Umgebung ausgetauscht wird oder durch Reibung in den Rohrwänden verloren geht.

- Results (table): Die Ergebnisse werden abschnittsweise in einer Tabelle angezeigt.

- Results (graph): Ein Diagramm zeigt die Profile von Temperatur, Druck, Flüssigkeitsinhalt (Holdup), Geschwindigkeit und ausgetauschter Wärme.

##### Beschreibung der Berechnungsmethoden

###### Massen- und Wärmebilanz

Führen Sie für jeden Abschnitt jedes Segments Folgendes aus:







Schritt 1 Eigenschaften des Fluids lesen, das in den Abschnitt eintritt

Schritt 2 Für die Berechnung der Viskosität einer Emulsion:





\[
\phi=\frac{Q_{l1}}{Q_{l1}+Q_{l2}}
\]




\[
\eta_{lh}=\eta_{l1}\exp\left[3.6\left(1-\phi\right)\right]
\]




\[
\eta_{ll}=\eta_{l2}\left(1+2.5\phi\frac{\left(\eta_{l1}+0.4\eta_{l2}\right)}{\left(\eta_{l1}+\eta_{l2}\right)}\right)
\]




\[
\begin{align}
\phi & >0.5:\eta_{liq}=\eta_{lh}\\
\phi & <0.33:\eta_{liq}=\eta_{ll}\\
0.33<\phi & <0.5:\eta_{liq}=\frac{\phi-0.33}{0.17}\eta_{lh}+\left(1-\frac{\phi-0.33}{0.17}\right)\eta_{ll}
\end{align}
\]








Schritt 3 Für die Berechnung der Viskosität einer Suspension:





\[
\phi_{s}=\frac{Q_{s}}{Q_{l}+Q_{s}}
\]




\[
\eta_{r}=1+3\frac{\phi_{s}}{1-\frac{\phi_{s}}{0.52}}
\]




\[
\eta_{slurry}=\eta_{liq}\times\eta_{r}
\]








Schritt 4 Wärmebilanz für den Abschnitt beginnen, mit einer Anfangsschätzung für $T_{2}$ :





\[
T_{ext}>T_{1}:T_{2}=1.005T_{1}
\]




\[
T_{ext}<T_{1}:T_{2}=\nicefrac{T_{1}}{1.005}
\]








Schritt 5 Die Konvergenzschleife der Temperatur beginnt

Schritt 6 Druckverlust für den Abschnitt mit den Modellen von Beggs-Brill (), Lockhart-Martinelli () oder Petalas-Aziz () berechnen. Für einphasige Fluide wird standardmäßig die Korrelation von Darcy-Weisbach verwendet:





\[
\Delta P_{f}=f\frac{Lv^{2}}{2gD}
\]




\[
\begin{align}
Re & <2100:f=\frac{64}{Re}\\
Re & >4000:f=\log\left[\frac{\left(\frac{k}{D}\right)}{2.8257}^{1.1096}+\left(\frac{5.8506}{Re}\right)^{0.8961}\right]\\
2100\leq Re & \leq4000:f=8\left(\frac{\left(\frac{8}{Re}\right)^{12}}{\left(\left(2.457\log\left(\frac{1}{\left(\frac{7}{Re}\right)^{0.9}+0.27\frac{\varepsilon}{D}}\right)^{16}\right)+\left(\frac{37530}{Re}\right)^{16}\right)^{1.5}}\right)^{\frac{1}{12}}
\end{align}
\]




\[
\Delta P_{h}=9.8\rho\sin\left(\arcsin\left(\frac{\Delta h}{L}\right)\right)L
\]




\[
\Delta P_{t}=\Delta P_{h}+\Delta P_{f}
\]








Schritt 7 Den Austrittsdruck $P_{2}$ berechnen und mit der vorherigen Berechnung vergleichen. Nach 3 Druckiterationen die Konvergenz mit einem Sekantenverfahren beschleunigen:





\[
P_{2}=P_{1}-\Delta P_{t}
\]




\[
n_{iterations,P}>3:P_{2}=P_{2}-f_{P}\frac{P_{2}-P_{2,i-1}}{f_{P}-f_{P,i-1}}
\]


wobei



\[
f_{P}=P_{2}-P_{2,i-1}
\]




\[
f_{P,i-1}=P_{2,i-1}-P_{2,i-2}
\]








Schritt 8 Gesamtwärmedurchgangskoeffizienten berechnen ( $U$ )



Wenn $U$ vom Benutzer vorgegeben wurde, wird der Wert direkt aus der Eingabe gelesen. Andernfalls wird er berechnet mit



\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{D_{i}}{\log\left(\frac{D_{e}}{D_{i}}\right)k_{wall}}+\frac{D_{e}}{\ln\left(\frac{D_{e}+2L_{ins}}{D_{e}}\right)k_{ins}}+\frac{D_{i}}{\left(D_{e}+2L_{ins}\right)h_{e}}
\]




\[
h_{i}=\frac{k_{fluid}}{D_{i}}\frac{f}{8}\left(Re-1000\right)\frac{Pr}{1+12.7\sqrt{\frac{f}{8}}\left(Pr^{2/3}-1\right)}
\]




\[
h_{e}=0.25\frac{k_{fluid,e}}{D_{e}}Re^{0.6}Pr^{0.38}
\]








Schritt 9 Übertragene Wärme berechnen ( $Q$ )





\[
\Delta Q=\frac{\left(T_{2}-T_{1}\right)}{\ln\left(\frac{T_{ext}-T_{1}}{T_{ext}-T_{2}}\right)}UA
\]




\[
A=\pi D_{e}L
\]


Wenn die Sonneneinstrahlung berücksichtigt wird, gilt



\[
\Delta Q=\Delta Q+Q_{solar}
\]




\[
Q_{solar}=\frac{S_{r}}{t_{flux}}A
\]




\[
t_{flux}=\pi\frac{D_{e}^{2}}{4}L\left(Q_{v}+Q_{l}+Q_{s}\right)
\]


$Q_{v}$ , $Q_{l}$ und $Q_{s}$ sind die Volumenströme von Dampf, Flüssigkeit bzw. Feststoff.







Schritt 8 Austrittstemperatur $T_{2}$ berechnen und mit der vorherigen Berechnung vergleichen:





\[
f_{T}=T_{2}-T_{2,i-1}
\]


Wenn $f_{T}$ kleiner ist als die Konvergenztoleranz, ist die Temperatur konvergiert, und der Algorithmus geht zum nächsten Abschnitt über. Andernfalls werden die neuen mittleren Fluideigenschaften mit $P_{avg}=\frac{\left(P_{1}-P_{2}\right)}{2}$ und $T_{avg}=\frac{\left(T_{1}-T_{2}\right)}{2}$ berechnet, und es geht zurück zu Schritt 2.

#### **Ventil**

Das Ventil bildet einen isenthalpen Drosselvorgang ab: Das Fluid erfährt bei konstanter Enthalpie eine Druckabsenkung, und die Austrittstemperatur und der Phasenzustand werden durch einen Druck-Enthalpie-Flash (PH-Flash) beim verringerten Druck bestimmt.

###### *Eingabeparameter* {#eingabeparameter-3-.unnumbered}

- Druckverlust: Druckdifferenz zwischen dem Austritts- und dem Eintrittsstrom.

###### *Berechnungsmethode* {#berechnungsmethode-3-.unnumbered}

Der Austrittsdruck wird als Eintrittsdruck minus dem vorgegebenen Druckverlust berechnet. Ein Druck-Enthalpie-Flash (PH-Flash) beim Austrittsdruck und bei der Enthalpie am Eintritt bestimmt dann die Austrittstemperatur und den Phasenzustand. Weil der Vorgang isenthalp ist, ist die Austrittstemperatur in der Regel gleich der Eintrittstemperatur oder niedriger als sie (Joule-Thomson-Abkühlung), außer bei Fluiden, deren Joule-Thomson-Koeffizient bei den Betriebsbedingungen negativ ist.

###### *Ausgabeparameter* {#ausgabeparameter-4-.unnumbered}

- Delta-T: Temperaturabfall, der bei der Entspannung im Ventil beobachtet wird.

##### Arten des Zusammenhangs zwischen Öffnung (OP) und Durchflusskoeffizient (Kv\[Cv\])

- **Linear**



\[
K_{V}=K_{Vmax}\times OP
\]


- **Schnellöffnend**



\[
K_{V}=K_{Vmax}\times\sqrt{OP}
\]


- **Gleichprozentig**



\[
K_{V}=K_{Vmax}\times R^{OP-1}
\]


wobei $R$ der Kennlinienparameter ist (Bereich: 20 - 50)

- **Benutzerdefinierter Ausdruck**



\[
K_{V}=K_{Vmax}\times f(OP)
\]


- **Datentabelle**

Der tatsächliche Wert des Durchflusskoeffizienten wird durch Interpolation der Daten aus einer vom Benutzer definierten Tabelle bestimmt.

#### **Pumpe**

Die Pumpe erhöht den Druck eines Flüssigkeitsstroms, indem sie Wellenarbeit in hydraulische Energie umwandelt. Die ideale (isentrope) Arbeit wird mit einem vom Benutzer vorgegebenen adiabaten Wirkungsgrad korrigiert, um Irreversibilitäten (Reibung, Rückströmverluste usw.) zu berücksichtigen.

###### *Berechnungsmodi* {#berechnungsmodi-1-.unnumbered}

Der Berechnungsmodus legt fest, welche Werte der Benutzer vorgibt und welche die Pumpe berechnet.

- Druckerhöhung (*Pressure Increase*): Die Druckerhöhung wird vorgegeben. Der Austrittsdruck, die Leistung und die Austrittstemperatur werden berechnet.

- Austrittsdruck (*Outlet Pressure*): Der Druck am Austritt wird vorgegeben. Alles Weitere ergibt sich wie im vorherigen Modus.

- Leistung: Die Wellenleistung wird vorgegeben. Die Druckerhöhung wird berechnet.

- Energiestrom: Wie im Modus Leistung, wobei die Leistung aus dem Energiestrom gelesen wird, der an die Pumpe angeschlossen ist.

- Kennlinien (*Performance Curves*): Der Betriebspunkt wird aus den Kennlinien für Förderhöhe, Wirkungsgrad, Leistung und NPSHr gelesen (siehe unten).

- Positive Displacement: Der Volumenstrom ergibt sich aus dem Verdrängungsvolumen, der Drehzahl und dem volumetrischen Wirkungsgrad (siehe unten).

###### *Eingabeparameter* {#eingabeparameter-4-.unnumbered}

- Wirkungsgrad (%): adiabater Wirkungsgrad der Pumpe. Er wird in jedem Modus verwendet, außer im Modus Kennlinien mit einer Wirkungsgradkennlinie.

- Druckerhöhung, Austrittsdruck oder Leistung: die Spezifikation des gewählten Modus.

- Kennlinien: die Kurven und die Betriebsdrehzahl.

- Positive Displacement: das Verdrängungsvolumen je Umdrehung, der volumetrische Wirkungsgrad, die Einstellung des Entlastungsventils, die Betriebsdrehzahl und der Austrittsdruck.

###### *Berechnungsmethode* {#berechnungsmethode-4-.unnumbered}

In den Modi Druckerhöhung und Austrittsdruck ist der Druck am Austritt bekannt:



\[
P_{2}=P_{1}+\Delta P
\]


Die Wellenleistung und die Enthalpie am Austritt ergeben sich aus der Druckerhöhung, der Dichte der Flüssigkeit am Eintritt und dem Wirkungsgrad:



\[
Pot=\frac{W\,\Delta P}{\rho\,\eta}
\]




\[
H_{2}=H_{1}+\frac{Pot}{W}
\]


Die Arbeit, die durch den Wirkungsgrad verloren geht, bleibt als Wärme in der Flüssigkeit, sodass der Austritt etwas wärmer ist als der Eintritt. Die Austrittstemperatur ergibt sich aus einem PH-Flash bei $P_{2}$ und $H_{2}$ .

In den Modi Leistung und Energiestrom ist die Leistung bekannt, und die Druckerhöhung wird berechnet. Der wirksame Teil der Leistung erhöht den Druck, und die gesamte Leistung gelangt als Enthalpie in die Flüssigkeit, der Rest als Wärme, wie in den beiden anderen Modi:



\[
P_{2}=P_{1}+\frac{\rho\,\eta\,Pot}{W}
\]




\[
H_{2}=H_{1}+\frac{Pot}{W}
\]


Die Austrittstemperatur ergibt sich wiederum aus einem PH-Flash. Die vorhandene NPSH wird aus dem Blasendruck des Zulaufs bei der Eintrittstemperatur berechnet:



\[
NPSH_{a}=\frac{P_{1}-P_{bub}\left(T_{1}\right)}{\rho\,g}
\]


wobei:







$Pot$ Wellenleistung

$W$ Massenstrom

$\rho$ Dichte der Flüssigkeit am Eintritt

$\eta$ Wirkungsgrad der Pumpe

$H_{1},H_{2}$ spezifische Enthalpie am Eintritt und am Austritt

$P_{1},P_{2}$ Druck am Eintritt und am Austritt

$P_{bub}$ Blasendruck des Zulaufs

$g$ Erdbeschleunigung



###### *Ausgabeparameter* {#ausgabeparameter-5-.unnumbered}

- Druckerhöhung und Austrittsdruck, wenn sie nicht die Spezifikation sind.

- Erforderliche Leistung (*Power Required*): Wellenleistung.

- Temperaturdifferenz (*Temperature Difference*): Temperaturanstieg der Flüssigkeit.

- Head: Druckerhöhung, ausgedrückt als Flüssigkeitshöhe.

- Vorhandene NPSH (*Available NPSH*).

###### *Kennlinien* {#kennlinien-.unnumbered}

Im Berechnungsmodus Kennlinien (*Performance Curves*) wird die Pumpe statt durch einen festen Wirkungsgrad durch ihre gemessenen Kurven beschrieben: Förderhöhe, Leistung, Wirkungsgrad und NPSHr über dem Volumenstrom, jeweils als Tabelle von Punkten mit eigenen Einheiten, die im Kurveneditor einer der beiden Oberflächen bearbeitet wird. Die Kurve der Förderhöhe ist erforderlich. Wenn die Wirkungsgradkurve deaktiviert ist, greift die Pumpe auf den im Editor eingegebenen Wirkungsgrad zurück, und wenn die Leistungskurve deaktiviert ist, ergibt sich die Leistung aus der Förderhöhe und dem Wirkungsgrad. Die Pumpe extrapoliert nicht: Ein Volumenstrom außerhalb des Bereichs einer Kurve wird als Fehler gemeldet und nicht geschätzt.

Eine Pumpe, die von einem Frequenzumrichter angetrieben wird, läuft mit einer anderen Drehzahl als der, bei der ihre Kurven gemessen wurden. Das Feld Betriebsdrehzahl (*Operating Speed*) legt diese Drehzahl fest. Wenn es auf null bleibt, läuft die Pumpe mit der Drehzahl ihrer Kurven. Wenn die Pumpe nur einen einzigen Satz von Kurven hat, werden die anderen Drehzahlen durch die Affinitätsgesetze abgedeckt: Der Betriebspunkt wird bei dem Volumenstrom gelesen, der durch das Drehzahlverhältnis geteilt wird, Förderhöhe und NPSHr werden mit dem Quadrat dieses Verhältnisses skaliert, die Leistung mit seiner dritten Potenz, und der Wirkungsgrad wird entlang der Affinitätsparabel als unveränderlich angenommen. Das ist die richtige Näherung für eine Pumpe mit einer einzigen veröffentlichten Kurve.

Ein Hersteller veröffentlicht für eine Pumpe mit Frequenzumrichter normalerweise einen Datensatz: einen Satz von Kurven je gemessener Drehzahl. Der Kurveneditor nimmt beliebig viele davon auf, jeweils mit der Drehzahl, bei der sie gemessen wurde, als Schlüssel und mit der Versorgungsfrequenz beschriftet, die die Pumpe dort antreiben würde und die sich aus der für die Referenzdrehzahl angegebenen Frequenz ergibt. Zwischen zwei gemessenen Drehzahlen liest die Pumpe den Betriebspunkt bei dem tatsächlichen Volumenstrom aus beiden Sätzen ab und interpoliert linear zwischen den beiden Ablesungen, sodass der gemessene Wirkungsgrad und die gemessene NPSHr verfolgt und nicht angenommen werden. Oberhalb der höchsten oder unterhalb der niedrigsten gemessenen Drehzahl wird der nächstgelegene Satz mit den Affinitätsgesetzen skaliert, und das Protokoll des Fließbildes vermerkt, dass die Kurven extrapoliert wurden. Die Sätze werden mit der Simulation gespeichert, und der klassische Kurveneditor exportiert und importiert den gesamten Datensatz als JSON-Datei.

###### *Positive Displacement* {#positive-displacement-.unnumbered}

Eine Dosier- oder Kolbenpumpe ist das Gegenstück zu einer Kreiselpumpe: Sie fördert das Volumen, das sie je Umdrehung verdrängt, multipliziert mit ihrer Drehzahl und ihrem volumetrischen Wirkungsgrad, sodass der Volumenstrom linear von der Drehung abhängt und nicht vom Förderdruck. Der Berechnungsmodus Positive Displacement bildet die Maschine auf diese Weise ab. Das Verdrängungsvolumen, der volumetrische Wirkungsgrad und die Einstellung der Entlastung werden zusammen mit den übrigen Pumpendaten eingegeben. Der Druck am Austritt ist der, den die Leitung vorgibt, begrenzt durch die Einstellung der Entlastung, die für das Entlastungsventil steht, das jede solche Maschine braucht. Die Wellenleistung ergibt sich aus dem geförderten Volumenstrom, der Druckerhöhung und dem Wirkungsgrad der Pumpe.

Der geförderte Volumenstrom und der geförderte Massenstrom werden als Eigenschaften der Pumpe ausgegeben, und das Protokoll des Fließbildes meldet, wenn der Zulaufstrom einen anderen Durchfluss mitbringt als den, den die Pumpe verdrängt. In einer realen Anlage nimmt das der Saugpufferbehälter oder das Entlastungsventil auf. Im dynamischen Modus wirkt die Maschine als Durchflussquelle ihrer Leitung: Der geförderte Volumenstrom folgt der Antriebsdrehzahl über die Trägheit und das Drehmoment des Motors, sodass ein Durchflussregler, der die Drehzahl vorgibt, der Regelkreis ist, der die Dosierung festlegt. Die Affinitätsgesetze gelten für diese Maschine nicht, und es gibt keine Kurve der Förderhöhe, die sich skalieren ließe.

#### **Verdichter/Expander**

Der Verdichter/Expander bildet die Verdichtung oder die Entspannung eines Stroms in der Dampfphase ab. Der ideale Referenzprozess ist isentrop (konstante Entropie), und Irreversibilitäten werden über einen vom Benutzer vorgegebenen Wirkungsgrad berücksichtigt. Der Benutzer wählt je nach den verfügbaren Leistungsdaten zwischen einem adiabaten (isentropen) und einem polytropen thermodynamischen Pfad.

###### *Eingabeparameter* {#eingabeparameter-5-.unnumbered}

- Delta-P: Druckänderung im Apparat.

- Wirkungsgrad: adiabater/polytroper Wirkungsgrad;

- Ignore liquid in the inlet stream: legt fest, ob der Rechner Flüssigkeit im Eintrittsstrom ignorieren soll;

- Thermodynamic path: Wählen Sie den thermodynamischen Pfad entsprechend den verfügbaren experimentellen Daten bzw. Betriebsdaten.

###### *Berechnungsmethode* {#berechnungsmethode-5-.unnumbered}

Die isentrope (adiabate) oder polytrope Leistung wird berechnet aus:



\[
P=\frac{H_{2s}-H_{1}}{\eta}W
\]


für den Verdichter und



\[
P=\left(H_{2s}-H_{1}\right)\times W\times\eta
\]


für den Expander, wobei:







$H_{2s}$ Austrittsenthalpie beim isentropen Prozess

$H_{1}$ Eintrittsenthalpie

$W$ Massenstrom

$\eta$ Adiabater oder polytroper Wirkungsgrad



Die isentropen (adiabaten) und polytropen Koeffizienten werden berechnet aus:



\[
n_{i}=\frac{\ln\left(P_{2}/P_{1}\right)}{\ln\left(\rho_{2i}/\rho_{1}\right)}
\]




\[
n_{p}=\frac{\ln\left(P_{2}/P_{1}\right)}{\ln\left(\rho_{2}/\rho_{1}\right)}
\]


wobei:







$\rho_{2i}$ Dichte des Gases am Austritt, berechnet mit der Entropie des Gases am Eintritt



Die adiabaten und polytropen Förderhöhen werden berechnet aus:



\[
H=\frac{P}{W\times g}
\]








wobei:

$H$ Adiabate oder polytrope Förderhöhe

$P$ Adiabate oder polytrope Leistung

$W$ Massenstrom

$\eta$ Adiabater oder polytroper Wirkungsgrad

$g$ Erdbeschleunigung (9.8 m/s2)



#### **Erhitzer/Kühler**

Der Erhitzer und der Kühler sind einseitige Modelle des Wärmeaustauschs: Sie führen einem Prozessstrom thermische Energie zu oder entziehen sie ihm, ohne das Fluid auf der Seite der Versorgung ausdrücklich zu modellieren. Sie werden verwendet, um Öfen, elektrische Heizer, Kühlwasser-Wärmeübertrager oder jede andere Einrichtung abzubilden, deren Wärmeleistung oder Austrittsbedingung bekannt ist, deren Versorgungsstrom aber nicht simuliert werden muss.

###### *Berechnungsmodi* {#berechnungsmodi-2-.unnumbered}

- **Energiestrom** (*Energy Stream*): Der Energiestrom eines angeschlossenen Stroms wird verwendet, um den Eintrittsstrom zu erhitzen oder zu kühlen.

- **Define Outlet Temperature:** Die Austrittstemperatur wird vorgegeben, und die zugeführte oder abgeführte Wärmemenge wird berechnet und in den Energiestrom geschrieben.

- **Define Outlet Vapor Fraction:** Die Qualität des Fluids am Austritt wird vorgegeben, und die erforderliche zuzuführende oder abzuführende Wärmemenge wird in den Energiestrom geschrieben.

- **Temperaturänderung** (*Temperature Change*): Die Temperaturdifferenz wird vorgegeben, und die erforderliche zuzuführende oder abzuführende Wärmemenge wird in den Energiestrom geschrieben.

- **Zugeführte/abgeführte Wärme** (*Heat Added/Removed*): Die zugeführte oder abgeführte Wärme wird direkt an der Grundoperation vorgegeben.

###### *Eingabe-/Ausgabeparameter* {#eingabe-ausgabeparameter-.unnumbered}

- **Druckverlust** (*Pressure Drop*) (nur Eingabe): legt den Druckverlust im Erhitzer/Kühler fest.

- **Heizen/Kühlen** (*Heating/Cooling*): wird im Berechnungsmodus *Zugeführte/abgeführte Wärme* als Eingabe verwendet und ist sonst ein berechneter Wert.

- **Wirkungsgrad** (nur Eingabe): Wirkungsgrad beim Heizen/Kühlen.

- **Dampfanteil am Austritt** (*Outlet Vapor Fraction*): wird im Modus *Define Outlet Vapor Fraction* als Eingabe verwendet und ist sonst ein berechneter Wert.

- **Austrittstemperatur** (*Outlet Temperature*): wird im Modus *Define Outlet Temperature* als Eingabe verwendet und ist sonst ein berechneter Wert.

- **Temperaturänderung**: wird im Modus *Temperaturänderung* als Eingabe verwendet und ist sonst ein berechneter Wert.

#### Shortcut-Kolonne

##### Überblick

Die Shortcut-Kolonne (*Shortcut Column*) ist eine Grundoperation, die mit klassischen Kurzverfahren näherungsweise Berechnungen für den Entwurf einer Destillation durchführt. Statt wie eine strenge Kolonne die vollständigen stufenweisen MESH-Gleichungen zu lösen, wendet sie das Verfahren nach Fenske, Underwood und Gilliland (FUG) an, um schnell die minimale Stufenzahl, das minimale Rücklaufverhältnis, die tatsächliche Zahl der idealen Stufen, die optimale Lage der Zulaufstufe, die internen Ströme sowie die Wärmeleistungen von Kondensator und Verdampfer abzuschätzen. Sie eignet sich gut für den frühen Prozessentwurf, für Übersichtsrechnungen zur Dimensionierung von Apparaten und für das Erzeugen von Startwerten für strenge Kolonnensimulationen.

Die Shortcut-Kolonne (*Shortcut Column*) nimmt einen einzelnen Mehrkomponenten-Zulaufstrom auf und erzeugt ein Destillat und ein Sumpfprodukt. Die Trennung wird durch die Vorgabe einer **Leichtsieder-Schlüsselkomponente** und einer **Schwersieder-Schlüsselkomponente** beschrieben, deren Rückgewinnungen im Kopf- und im Sumpfprodukt die gewünschte Aufteilung festlegen. Die Kolonne verwendet das angeschlossene thermodynamische Stoffdatenpaket, um K-Werte, relative Flüchtigkeiten und Enthalpien der Produkte bei den Betriebsbedingungen zu berechnen.

##### Anschlüsse

| **Anschluss** | **Richtung** | **Typ** | **Beschreibung** |
|:---|:---|:---|:---|
| Zulauf | Eintritt | Stoff | Einzelner Zulaufstrom |
| Destillat | Austritt | Stoff | Kopfprodukt |
| Sumpfprodukt | Austritt | Stoff | Sumpfprodukt |
| Wärmeleistung des Kondensators | Austritt | Energie | Vom Kondensator abgeführte Wärme (optional) |
| Wärmeleistung des Verdampfers | Eintritt | Energie | Am Verdampfer zugeführte Wärme (optional) |

Anschlüsse der Shortcut-Kolonne

##### Kondensatortypen

| **Typ** | **Beschreibung** |
|:---|:---|
| Totalkondensator | Der gesamte Dampf am Kopf wird kondensiert. Das Destillat wird als gesättigte oder unterkühlte Flüssigkeit abgezogen. Der Rücklauf wird als Flüssigkeit zurückgeführt. Die Temperatur des Destillats wird am Siedepunkt berechnet. |
| Partialkondensator | Der Dampf am Kopf wird nur teilweise kondensiert. Das Destillat wird als gesättigter Dampf im Gleichgewicht mit der Rücklaufflüssigkeit abgezogen. Die Temperatur des Destillats wird am Taupunkt berechnet. |

Kondensatortypen

##### Vorgabe der Schlüsselkomponenten und Rückgewinnung

Der Benutzer legt eine Komponente als **Leichtsieder-Schlüsselkomponente (LK)** fest, die flüchtigere der beiden Schlüsselkomponenten, die hauptsächlich ins Destillat gelangen soll, und eine als **Schwersieder-Schlüsselkomponente (HK)**, die weniger flüchtige der beiden, die hauptsächlich ins Sumpfprodukt gelangen soll. Alle Komponenten, die leichter sind als die LK, gehen annahmegemäß vollständig ins Destillat (leichte Nichtschlüsselkomponenten), und alle Komponenten, die schwerer sind als die HK, gehen annahmegemäß vollständig ins Sumpfprodukt (schwere Nichtschlüsselkomponenten).

Die Rückgewinnung wird indirekt über zwei Reinheitsvorgaben gesteuert:

- **Stoffmengenanteil der Schwersieder-Schlüsselkomponente im Destillat** ( $x_{D,\text{HK}}$ ): legt fest, wie viel HK im Kopfprodukt auftreten darf (Standard: 0.01).

- **Stoffmengenanteil der Leichtsieder-Schlüsselkomponente im Sumpfprodukt** ( $x_{B,\text{LK}}$ ): legt fest, wie viel LK im Sumpfprodukt auftreten darf (Standard: 0.01).

Die Verteilung aller übrigen (verteilten) Nichtschlüsselkomponenten auf die beiden Produkte wird anschließend iterativ gelöst.

##### Berechnungsablauf

###### Schritt 1: Charakterisierung des Zulaufs {#schritt-1-charakterisierung-des-zulaufs-.unnumbered}

Der thermische Zustandsparameter des Zulaufs $q$ wird aus der Enthalpie des Zulaufs relativ zu seinen Enthalpien am Siedepunkt und am Taupunkt berechnet:



\[
q=1+\frac{h_{\text{bub}}-h_{F}}{h_{\text{dew}}-h_{\text{bub}}}
\]


Dabei ist $h_{F}$ die molare Enthalpie des Zulaufs, $h_{\text{bub}}$ die Enthalpie am Siedepunkt und $h_{\text{dew}}$ die Enthalpie am Taupunkt beim Druck des Zulaufs.

###### Schritt 2: Relative Flüchtigkeiten {#schritt-2-relative-flüchtigkeiten-.unnumbered}

Die K-Werte aller Komponenten werden bei der Temperatur und dem Druck des Zulaufs mit dem gewählten Stoffdatenpaket berechnet. Die relative Flüchtigkeit jeder Komponente wird auf die Schwersieder-Schlüsselkomponente bezogen definiert:



\[
\alpha_{i}=\frac{K_{i}}{K_{\text{HK}}}
\]


Die Komponenten werden dann in leichte Nichtschlüsselkomponenten ( $\alpha_{i}>\alpha_{\text{LK}}$ ), verteilte Nichtschlüsselkomponenten ( $\alpha_{\text{HK}}<\alpha_{i}<\alpha_{\text{LK}}$ ) und schwere Nichtschlüsselkomponenten ( $\alpha_{i}<\alpha_{\text{HK}}$ ) eingeteilt.

###### Schritt 3: Minimale Stufenzahl (Gleichung von Fenske) {#schritt-3-minimale-stufenzahl-gleichung-von-fenske-.unnumbered}

Die minimale Zahl der idealen Stufen bei totalem Rücklauf beträgt:



\[
N_{\min}=\frac{\ln\!\left(\dfrac{x_{D,\text{LK}}}{x_{D,\text{HK}}}\cdot\dfrac{x_{B,\text{HK}}}{x_{B,\text{LK}}}\right)}{\ln\!\left(\dfrac{\alpha_{\text{LK}}}{\alpha_{\text{HK}}}\right)}
\]


Die Gleichung von Fenske wird außerdem iterativ verwendet, um jede Nichtschlüsselkomponente im Einklang mit den vorgegebenen Rückgewinnungen der Schlüsselkomponenten auf die beiden Produkte zu verteilen.

###### Schritt 4: Minimales Rücklaufverhältnis (Verfahren von Underwood) {#schritt-4-minimales-rücklaufverhältnis-verfahren-von-underwood-.unnumbered}

Die Gleichung von Underwood bestimmt die Wurzel \$\theta\$ (im Intervall $\alpha_{\text{HK}}<\theta<\alpha_{\text{LK}}$ ) von:



\[
\sum_{i=1}^{C}\frac{\alpha_{i}\,z_{i}}{\alpha_{i}-\theta}=1-q
\]


Das minimale Rücklaufverhältnis ist dann:



\[
R_{\min}=\sum_{i=1}^{C}\frac{\alpha_{i}\,x_{D,i}}{\alpha_{i}-\theta}-1
\]


Wenn verteilte Nichtschlüsselkomponenten vorhanden sind, gibt es mehrere Wurzeln $\theta$ (eine zwischen je zwei benachbarten Werten $\alpha$ der Komponenten), und das entstehende Gleichungssystem wird durch Matrixinversion gelöst. Wenn das vorgegebene Rücklaufverhältnis kleiner ist als $R_{\min}$ , löst die Berechnung einen Fehler aus.

###### Schritt 5: Tatsächliche Stufenzahl (Korrelation von Gilliland) {#schritt-5-tatsächliche-stufenzahl-korrelation-von-gilliland-.unnumbered}

Die tatsächliche Zahl der idealen Stufen ergibt sich aus der Korrelation von Gilliland:



\[
X=\frac{R-R_{\min}}{R+1}
\]




\[
Y=0.75\left(1-X^{0.5668}\right)
\]




\[
N=\frac{Y+N_{\min}}{1-Y}
\]


Dabei ist $R$ das vorgegebene Rücklaufverhältnis im Betrieb.

###### Schritt 6: Interne Ströme {#schritt-6-interne-ströme-.unnumbered}

Die Molenströme in den einzelnen Abschnitten der Kolonne sind:



\[
\begin{align}
L &= R \cdot D & &\text{(rectifying liquid)} \\
V &= D + L & &\text{(rectifying vapor)} \\
L' &= L + q \cdot F & &\text{(stripping liquid)} \\
V' &= L' - B & &\text{(stripping vapor)}
\end{align}
\]


Dabei ist $D$ der Molenstrom des Destillats, $B$ der Molenstrom des Sumpfprodukts und $F$ der Molenstrom des Zulaufs.

###### Schritt 7: Optimale Zulaufstufe (Kirkbride/Fenske) {#schritt-7-optimale-zulaufstufe-kirkbridefenske-.unnumbered}

Die optimale Lage der Zulaufstufe, vom Kopf aus gezählt, wird wie folgt geschätzt:



\[
N_{F}=\frac{N_{\min,S}}{N_{\min}}\cdot N
\]


Dabei ist $N_{\min,S}$ die minimale Stufenzahl nach Fenske allein für den Abtriebsteil, berechnet mit der relativen Flüchtigkeit des Abtriebsteils und den Zusammensetzungen der Schlüsselkomponente im Sumpfprodukt.

###### Schritt 8: Temperaturen und Enthalpien der Produkte {#schritt-8-temperaturen-und-enthalpien-der-produkte-.unnumbered}

Die Temperatur des Destillats wird berechnet, indem die Zusammensetzung des Destillats beim Druck des Kondensators bis zu einem Dampfanteil von 0 (Totalkondensator) oder 1 (Partialkondensator) geflasht wird.

Die Temperatur des Sumpfprodukts wird berechnet, indem die Zusammensetzung des Sumpfprodukts beim Druck des Verdampfers bis zu einem Dampfanteil von 0 (Siedepunkt) geflasht wird.

###### Schritt 9: Wärmeleistungen {#schritt-9-wärmeleistungen-.unnumbered}

**Kondensatorleistung** (*Condenser duty*) (negativ, Wärmeabfuhr):

Für einen Totalkondensator:



\[
Q_{C}=-\left(h_{L}-h_{V}^{\text{sat}}\right)\left(L+D\right)
\]


Für einen Partialkondensator:



\[
Q_{C}=-\left(h_{L}-h_{D}\right)L
\]


Dabei ist $h_{L}$ die Enthalpie der gesättigten Flüssigkeit beim Druck des Kondensators und $h_{V}^{\text{sat}}$ (oder $h_{D}$ ) die Enthalpie des gesättigten Dampfes.

**Verdampferleistung** (*Reboiler duty*) (positiv, Wärmezufuhr), aus der Energiebilanz der gesamten Kolonne:



\[
Q_{R}=D\,h_{D}+B\,h_{B}-F\,h_{F}-Q_{C}
\]


Alle Enthalpien sind auf die Stoffmenge bezogen.

#### Strenge Destillationskolonne

##### Überblick

Die strenge Destillationskolonne (*Distillation Column*) ist eine Grundoperation, die die Trennung eines Mehrkomponentengemisches in zwei oder mehr Produktströme modelliert, indem sie die Unterschiede in der Flüchtigkeit der Komponenten über eine Reihe von Gleichgewichtsstufen ausnutzt. Anders als die Shortcut-Kolonne (*Shortcut Column*), die sich auf Näherungskorrelationen (Fenske, Underwood, Gilliland) stützt, löst das strenge Modell für jede Stufe gleichzeitig das vollständige System der MESH-Gleichungen (Material balances, Equilibrium relations, Summation constraints und Heat (enthalpy) balances, also Stoffbilanzen, Gleichgewichtsbeziehungen, Summenbedingungen und Wärme- bzw. Enthalpiebilanzen).

In DWSIM unterstützt die Destillationskolonne mehrere Zuläufe an beliebigen Stufen, flüssige und dampfförmige Seitenabzüge, Wärmeübertrager zwischen den Stufen und Pump-Arounds. Die Kolonne wird oben von einem Kondensator und unten von einem Verdampfer begrenzt. Sie kann auch als Absorber mit Verdampfer (*Reboiled Absorber*, ohne Kondensator) oder als Absorber mit Rücklauf (*Refluxed Absorber*, ohne Verdampfer) konfiguriert werden, um Abtriebs- und Verstärkungsteil getrennt zu modellieren.

##### Aufbau der Kolonne

Eine strenge Destillationskolonne besteht aus $N$ Gleichgewichtsstufen, die von oben nach unten nummeriert sind. Stufe 1 ist der Kondensator und Stufe $N$ ist der Verdampfer. Jede Stufe $j$ erhält Flüssigkeit von der Stufe darüber ( $L_{j-1}$ ), Dampf von der Stufe darunter ( $V_{j+1}$ ) und gegebenenfalls einen Zulaufstrom ( $F_{j}$ ). Außerdem können flüssige und dampfförmige Seitenabzüge ( $U_{j}$ bzw. $W_{j}$ ) und eine Wärmeleistung der Stufe ( $Q_{j}$ ) vorgegeben werden.

##### MESH-Gleichungen

Für jede Stufe $j$ und jede Komponente $i$ erfüllt der strenge Löser das folgende Gleichungssystem:

- **Stoffbilanz (M):**



\[
M_{i,j}=L_{j-1}\,x_{i,j-1}+V_{j+1}\,y_{i,j+1}+F_{j}\,z_{i,j}-(L_{j}+U_{j})\,x_{i,j}-(V_{j}+W_{j})\,y_{i,j}=0
\]


Dabei sind $x_{i,j}$ und $y_{i,j}$ die Stoffmengenanteile der Komponente $i$ in der Flüssigkeit und im Dampf auf der Stufe \$j\$, $z_{i,j}$ ist die Zusammensetzung des Zulaufs, $U_{j}$ ist der Strom des flüssigen Seitenabzugs und $W_{j}$ ist der Strom des dampfförmigen Seitenabzugs.

- **Gleichgewichtsbeziehung (E):**



\[
E_{i,j}=y_{i,j}-\eta_{j}\,K_{i,j}\,x_{i,j}-(1-\eta_{j})\,y_{i,j}^{*}=0
\]


Dabei ist $K_{i,j}$ das Dampf-Flüssigkeits-Gleichgewichtsverhältnis, das vom gewählten thermodynamischen Stoffdatenpaket berechnet wird, und $\eta_{j}$ ist der Stufenwirkungsgrad nach Murphree (Standard: 1.0 für eine ideale Stufe).

- **Summenbedingungen (S):**



\[
S_{j}^{L}=\sum_{i=1}^{C}x_{i,j}-1=0\qquad\qquad S_{j}^{V}=\sum_{i=1}^{C}y_{i,j}-1=0
\]


- **Energiebilanz (H):**



\[
H_{j}=L_{j-1}\,h_{j-1}^{L}+V_{j+1}\,h_{j+1}^{V}+F_{j}\,h_{j}^{F}-(L_{j}+U_{j})\,h_{j}^{L}-(V_{j}+W_{j})\,h_{j}^{V}-Q_{j}=0
\]


Dabei sind $h^{L}$ , $h^{V}$ und $h^{F}$ die molaren Enthalpien der Flüssigkeit, des Dampfes und des Zulaufs.

##### Kondensatortypen

Der Kondensator der Kolonne kann in einem von drei Modi konfiguriert werden:

| **Typ** | **Beschreibung** |
|:---|:---|
| Totalkondensator | Der gesamte Dampf am Kopf wird zu Flüssigkeit kondensiert. Das Destillat |
|  | wird als unterkühlte oder gesättigte Flüssigkeit abgezogen. Optional kann eine |
|  | Unterkühlung $\Delta T$ vorgegeben werden. |
| Partialkondensator | Nur ein Teil des Dampfes am Kopf wird kondensiert. Das Destillat |
|  | wird als Dampf im Gleichgewicht mit der Rücklaufflüssigkeit abgezogen. |
| Totaler Rücklauf | Die gesamte kondensierte Flüssigkeit wird als Rücklauf in die Kolonne zurückgeführt. |
|  | Es wird kein Destillat abgezogen. |

Kondensatortypen

Zwei unabhängige Spezifikationen sind erforderlich, um die Kolonne vollständig zu definieren: eine für den Kondensator und eine für den Verdampfer. Die verfügbaren Spezifikationstypen sind:

| **Spezifikationstyp** | **Beschreibung** |
|:---|:---|
| Wärmeleistung | Wärmeleistung des Kondensators oder des Verdampfers ($Q$, in W) |
| Molenstrom des Produkts | Gesamter Molenstrom des Destillats oder des Sumpfprodukts (mol/s) |
| Massenstrom des Produkts | Gesamter Massenstrom des Destillats oder des Sumpfprodukts (kg/s) |
| Molenstrom der Komponente | Molenstrom einer bestimmten Komponente im Produkt (mol/s) |
| Massenstrom der Komponente | Massenstrom einer bestimmten Komponente im Produkt (kg/s) |
| Anteil der Komponente | Stoffmengen- oder Massenanteil einer Komponente im Produkt |
| Rückgewinnung der Komponente | Anteil einer Komponente des Zulaufs, der im Produkt zurückgewonnen wird (%) |
| Stromverhältnis | Rücklaufverhältnis ($L/D$) oder Aufkochverhältnis ($V/B$) |
| Temperatur | Temperatur der Stufe (K) |
| Zulaufrückgewinnung | Gesamtrückgewinnung des Zulaufs im Produkt (%) |

Spezifikationstypen der Kolonne

##### Lösungsverfahren

DWSIM bietet vier eingebaute Lösungsverfahren für die strenge Kolonne, die jeweils unterschiedliche Stärken haben:

| **Verfahren** | **Beschreibung** |
|:---|:---|
| Wang-Henke (Bubble Point) | Klassisches Verfahren mit tridiagonaler Matrix. Verwendet die Stufentemperaturen $T_j$ und die Dampfströme $V_j$ als Tear-Variablen. Löst die linearisierte Stoffbilanz mit dem Thomas-Algorithmus und aktualisiert die Temperaturen über Siedepunktberechnungen. Am besten geeignet für Systeme mit engem Siedebereich, bei denen die Temperatur stark von der Zusammensetzung abhängt. |
| Modified Wang-Henke | Erweiterte Variante des Siedepunktverfahrens mit verbessertem Konvergenzverhalten für schwierige Systeme oder Systeme mit weitem Siedebereich. |
| Naphtali-Sandholm (Simultaneous Correction) | Löst alle MESH-Gleichungen gleichzeitig mit einem Newton-Raphson-Verfahren mit vollständiger Jacobi-Matrix. Robuster bei stark nichtidealen Systemen, bei Kolonnen mit mehreren Zuläufen und Seitenabzügen und bei Problemen, bei denen das Siedepunktverfahren nicht konvergiert. |
| Burningham-Otto (Sum-Rates) | Aktualisiert die Flüssigkeitsströme aus der Summe der Komponentenstoffbilanzen und nicht aus den Energiebilanzen. Entwickelt für Absorber und Abtreiber, bei denen das Temperaturprofil relativ flach ist und das Siedepunktverfahren schlecht konditioniert ist. |

Verfügbare Lösungsverfahren

Über die Plug-in-Schnittstelle können außerdem externe Löser (von Drittanbietern) registriert werden.

Wenn die Siedepunktverfahren (Wang-Henke und Modified Wang-Henke) nicht konvergieren, probiert DWSIM nacheinander die folgenden Schritte aus und hört beim ersten auf, der konvergiert:

- Der Löser läuft mit dem eigenen Temperaturschritt der Kolonne (dem Anteil des Temperaturschritts (*Temperature Step Fraction*) der Konvergenzparameter) und mit seinem vollen Iterationsbudget;

- Der Temperaturschritt wird auf 0.25 und dann auf 0.1 verkleinert, jeweils mit einem kleineren Iterationsbudget;

- Der Pfad für weit siedende Gemische, der die Stufentemperaturen mit Broyden-Schritten verschiebt. Seine Lösung wird nur akzeptiert, wenn die Siedepunkte der Stufen innerhalb der Toleranz übereinstimmen;

- Die Kolonne wird mit neuen Startwerten erneut gelöst, die aus den nach Flüchtigkeit aufgeteilten Produkten aufgebaut werden;

- Der Naphtali-Sandholm-Löser, mit denselben Startwerten.

Eine Warnung im Protokoll meldet jeden Schritt. Wenn alle Schritte fehlschlagen, wird der Fehler des Siedepunkt-Lösers gemeldet. Eine Kolonne, die im ersten Schritt konvergiert, wird genau wie bisher gelöst.

##### Initialisierungsstrategien

Gute Startwerte sind für die Konvergenz strenger Kolonnenberechnungen entscheidend. DWSIM bietet vier Initialisierungsschemata:

- **Direct:** Verwendet die unveränderte Problemspezifikation.

- **Ideal K-values:** Initialisiert die Gleichgewichtsverhältnisse aus dem Raoultschen Gesetz ( $K_{i}=P_{i}^{\text{sat}}/P$ ) und liefert so einen einfachen Ausgangspunkt für das Zusammensetzungsprofil.

- **Ideal Enthalpies:** Initialisiert die Enthalpien der Stufen aus idealen Mischungsregeln.

- **Ideal K-values and Enthalpies:** Kombiniert beide Idealisierungen für die weitestgehende anfängliche Vereinfachung.

Der Benutzer kann außerdem manuelle Startwerte (*Initial Estimates*) für Stufentemperaturen, Dampf- und Flüssigkeitsströme und Zusammensetzungen vorgeben. Wenn die Option **Auto-Update Initial Estimates** aktiviert ist, wird die konvergierte Lösung des vorherigen Laufs gespeichert und als Ausgangspunkt für nachfolgende Berechnungen wiederverwendet.

##### Konvergenzparameter

| **Parameter** | **Beschreibung** | **Standard** |
|:---|:---|:--:|
| Maximale Iterationszahl | Obergrenze der Iterationen des Lösers | 100 |
| Toleranz der inneren Schleife | Konvergenzkriterium der inneren Schleife | $1 \times 10^{-5}$ |
| Toleranz der äußeren Schleife | Konvergenzkriterium der äußeren Schleife | $1 \times 10^{-5}$ |
| Broyden-Beschleunigung | Broyden-Verfahren zur Beschleunigung der | Aktiviert |
|  | Aktualisierungen der sukzessiven Substitution verwenden |  |

Konvergenzeinstellungen

Optional kann ein ausführlicher Konvergenzbericht erzeugt werden, der die Fehlernorm bei jeder Iteration aufzeichnet.

##### Eigenschaften der Stufen

Jede Gleichgewichtsstufe hat die folgenden konfigurierbaren Eigenschaften:

| **Eigenschaft** | **Beschreibung** | **Standard** |
|:---|:---|:--:|
| Druck ($P_j$) | Betriebsdruck der Stufe (Pa) | — |
| Wirkungsgrad ($\eta_j$) | Bodenwirkungsgrad nach Murphree (0–1) | 1.0 |
| Wärmeleistung ($Q_j$) | Von außen zugeführte oder abgeführte Wärme (W) | 0 |
| Flüssiger Seitenabzug ($U_j$) | Abzugsrate der Flüssigkeit (mol/s) | 0 |
| Dampfförmiger Seitenabzug ($W_j$) | Abzugsrate des Dampfes (mol/s) | 0 |

Eigenschaften der Stufen

Für den detaillierten Entwurf stehen zusätzliche hydraulische Parameter der Böden zur Verfügung: der Koeffizient für den Druckverlust des trockenen Bodens, die gesamte Lochfläche, die Länge des Ablaufschachts, die Höhe des Ablaufschachts und die Koeffizienten der Gleichung für den Flüssigkeitsstrom.

##### Anschlüsse

| **Anschluss** | **Richtung** | **Typ** | **Beschreibung** |
|:---|:---|:---|:---|
| Zulauf/Zuläufe | Eintritt | Stoff | Einer oder mehrere Zuläufe an beliebigen Stufen |
| Destillat | Austritt | Stoff | Flüssiges Kopfprodukt (Totalkondensator) |
|  |  |  | oder dampfförmiges Kopfprodukt (Partialkondensator) |
| Sumpfprodukt | Austritt | Stoff | Flüssiges Sumpfprodukt |
| Dampf am Kopf | Austritt | Stoff | Dampf aus dem Partialkondensator (falls zutreffend) |
| Flüssiger Seitenabzug/Seitenabzüge | Austritt | Stoff | Flüssigkeit, die von Zwischenstufen abgezogen wird |
| Dampfförmiger Seitenabzug/Seitenabzüge | Austritt | Stoff | Dampf, der von Zwischenstufen abgezogen wird |
| Wärmeleistung des Kondensators | Austritt | Energie | Vom Kondensator abgeführte Wärme |
| Wärmeleistung des Verdampfers | Eintritt | Energie | Dem Verdampfer zugeführte Wärme |
| Zwischenwärmeübertrager | Ein/Aus | Energie | Heiz- oder Kühlleistungen auf Stufenebene |

Anschlüsse der Destillationskolonne

##### Sekundäre Spezifikationen<span id="sec:column-secondary-specs" label="sec:column-secondary-specs"></span>

Die Spezifikationen von Kondensator und Verdampfer legen Größen der Kolonne selbst fest: Rücklaufverhältnis, Produktströme, Wärmeleistungen und Zusammensetzungen. Ein Raffinerieturm wird jedoch betrieben, um Produktqualitäten einzuhalten, etwa den D86-95-%-Punkt des Diesels oder den Flammpunkt des Kerosins. Sekundäre Spezifikationen (*Secondary Specifications*) legen diese Qualitäten direkt fest: Jede nennt eine Eigenschaft eines Produkts der Kolonne und einen Zielwert und verändert eine der freien Variablen der Kolonne, bis das Produkt den Zielwert erreicht.

**Wo Sie sie finden:** In der Windows-Oberfläche öffnen Sie den Editor der Kolonne und wählen im Bereich der Spezifikationen die Registerkarte Secondary. In der plattformübergreifenden Oberfläche befindet sich die Registerkarte Secondary im Editor der Kolonne unter Specifications. Jede Zeile ist eine Spezifikation mit den folgenden Feldern:

- **Produkt** (*Product*): das Produkt der Kolonne, an dem die Eigenschaft gelesen wird (Destillat, Dampf am Kopf, Sumpfprodukt oder ein Seitenabzug).

- **Eigenschaft** (*Property*): ein Punkt einer Destillationskurve wie `D86 95%` oder `TBP 10%`, eine Produkteigenschaft des Werkzeugs Destillationskurven (*Distillation Curves*) wie `Flash Point (Closed Cup)` oder `Density @ 20 C` (Abschnitt [Destillationskurven und Eigenschaften von Erdölprodukten](266-weitere-eigenschaften.md#sec:distillation-curves)) oder die ID einer beliebigen Eigenschaft eines Stoffstroms.

- **Target and tolerance:** der Wert, der erreicht werden soll, und die größte zulässige Abweichung davon. Bei einer Toleranz von null werden 0.1 % des Zielwerts verwendet.

- **Manipulierte Variable** (*Manipulated variable*): der Wert der Spezifikation des Kondensators, der Wert der Spezifikation des Verdampfers oder der Molenstrom eines Seitenabzugs.

- **Minimum and maximum:** Grenzen der manipulierten Variablen in ihren eigenen Einheiten. Gleiche Grenzen lassen die Variable unbegrenzt.

**Lösung** (*Solution*): Die sekundären Spezifikationen bilden eine äußere Schleife um den Löser der Kolonne, und jede Auswertung ist eine vollständige Lösung der Kolonne. Die Schleife beginnt mit der Kolonne, die bei den aktuellen Werten der Variablen gelöst wurde, bildet eine Jacobi-Matrix mit finiten Differenzen (ein Schritt von 2 % jeder Variablen) und führt Newton-Schritte aus, wobei die Jacobi-Matrix nach jedem Schritt nach Broyden aktualisiert wird. Keine Variable ändert sich in einem Schritt um mehr als die Hälfte ihres Werts, und der Schritt wird halbiert, solange die Residuen nicht fallen. Die Eigenschaft jedes Produkts wird an einer Kopie des Produkts bei der Temperatur und dem Druck der Stufe ausgewertet, mit denselben Berechnungen wie im Werkzeug Destillationskurven (*Distillation Curves*). Die Produkte werden einmal aus der endgültigen Lösung geschrieben.

**Regeln:** Jede Variable bedient nur eine Spezifikation, und die Zahl der aktiven Spezifikationen darf die freien Variablen der Kolonne nicht überschreiten (die Spezifikationen von Kondensator und Verdampfer plus eine je Seitenabzug). Wenn ein Zielwert nicht innerhalb von 30 Iterationen erreicht wird, behält die Kolonne die nächstgelegene gefundene Lösung, und eine Warnung nennt die Spezifikationen, die verfehlt wurden. Die Iterationen sind im Protokoll der sekundären Spezifikationen der Kolonne aufgeführt. Wenn die Produkte und die Seitenabzüge alle über den Strom vorgegeben sind, bleibt wegen der Gesamtmassenbilanz kein Strom frei beweglich: Dann braucht ein Ende der Kolonne ein Rücklaufverhältnis oder eine Wärmeleistung als Spezifikation.

**Automatisierung:** Die Fluent-API fügt eine Spezifikation mit `WithSecondarySpec` am Builder der Destillationskolonne hinzu (Zielwert und Toleranz in SI-Einheiten).

**Beispiel** (*Example*): Bei einer atmosphärischen Rohöl-Kolonne mit Seitenabzügen für Kerosin und Diesel konvergieren die Spezifikationen Kerosin D86 95 % = 259 °C und Diesel D86 95 % = 377 °C, bei denen die beiden Ströme der Seitenabzüge verändert werden, in 3 Iterationen und 7 Lösungen der Kolonne.

##### Physische Abmessungen

Die Kolonne schätzt ihre physischen Abmessungen aus der konvergierten Lösung:

- **Durchmesser** (*Diameter*): Wird aus dem maximalen Dampf- und Flüssigkeitsverkehr mit Korrelationen für das Fluten geschätzt.

- **Höhe** (*Height*): Berechnet als $H=N_{s}\cdot\Delta h+h_{\text{top}}+h_{\text{bottom}}$ , wobei $\Delta h$ der Bodenabstand (Standard 0.5 m), $h_{\text{top}}$ der obere Freiraum (Standard 0.1 m) und $h_{\text{bottom}}$ die Höhe des Sumpfes unten (Standard 0.5 m) ist.

##### Dynamischer Modus

Die Destillationskolonne unterstützt die dynamische (zeitabhängige) Simulation. Im dynamischen Modus verfolgt der Löser den Holdup an Flüssigkeit und Dampf auf jeder Stufe über die Zeit mit Akkumulationsströmen für jede Stufe. Drei Parameter steuern die maximal zulässige Änderung je Zeitschritt:

| **Parameter** | **Beschreibung** | **Standard** |
|:---|:---|:--:|
| Max. P-Änderung (%) | Maximale Druckänderung je Schritt | 10% |
| Max. L-Änderung (%) | Maximale Änderung des Flüssigkeitsstroms je Schritt | 10% |
| Max. V-Änderung (%) | Maximale Änderung des Dampfstroms je Schritt | 10% |

Parameter des dynamischen Modus

Die Kolonne kann vor dem Start eines dynamischen Laufs aus ihrer stationären Lösung initialisiert werden.

#### Strenge Absorptionskolonne

##### Überblick

Die Absorptionskolonne (*Absorption Column*) modelliert Vorgänge der Gas-Flüssigkeits-Absorption und der Flüssig-Flüssig-Extraktion mit einem strengen, stufenweisen Ansatz. Sie teilt dasselbe mathematische Gerüst und dieselbe Basisklasse mit der Destillationskolonne (*Distillation Column*), arbeitet aber standardmäßig ohne Kondensator und ohne Verdampfer. Das Kopfprodukt verlässt die Kolonne als Dampf (im Absorptionsmodus) und das Sumpfprodukt als Flüssigkeit, wobei intern weder Rücklauf noch Aufkochung erzeugt wird. Die Trennung wird allein durch den Kontakt zwischen dem Gaszulauf und dem Lösungsmittel bewirkt.

##### Betriebsmodi

Die Absorptionskolonne (*Absorption Column*) unterstützt zwei Betriebsmodi:

| **Modus** | **Beschreibung** |
|:---|:---|
| Absorber | Gas-Flüssigkeits-Absorption. Ein Gaszulauf tritt nahe dem Boden ein und ein armes Lösungsmittel nahe dem Kopf. Lösliche Komponenten gehen aus der Gasphase in die Flüssigphase über, während die beiden Ströme im Gegenstrom durch die Stufen fließen. Das Kopfprodukt ist das gewaschene Gas (Dampf) und das Sumpfprodukt ist das beladene Lösungsmittel (Flüssigkeit). |
| Extraktor | Flüssig-Flüssig-Extraktion. Zwei nicht mischbare Flüssigkeitszuläufe kommen im Gegenstrom miteinander in Kontakt. Komponenten gehen zwischen den beiden Flüssigphasen entsprechend ihren Verteilungskoeffizienten über. Der Löser verwendet Berechnungen des Flüssig-Flüssig-Gleichgewichts (LLE) und benötigt zur Initialisierung Versuchszusammensetzungen für beide Flüssigphasen. |

Betriebsmodi der Absorptionskolonne

##### Unterschiede zur Destillationskolonne

| **Merkmal** | **Destillationskolonne** | **Absorptionskolonne** |
|:---|:---|:---|
| Kondensator | Ja (total, partiell oder totaler Rücklauf) | Nein |
| Verdampfer | Ja | Nein |
| Standardlöser | Wang-Henke (Bubble Point) | Burningham-Otto (Sum-Rates) |
| Kopfprodukt | Destillat (flüssig oder dampfförmig) | Dampf am Kopf (oder Flüssigkeit |
|  |  | im Extraktormodus) |
| LLE-Extraktion | Nicht unterstützt | Unterstützt |
| Seitenabzüge | Unterstützt | Unterstützt |
| Dynamischer Modus | Unterstützt | Unterstützt |

Vergleich: Destillationskolonne und Absorptionskolonne

Zwei Variantenkonfigurationen schlagen eine Brücke zwischen den beiden Kolonnentypen:

- **Absorber mit Verdampfer** (*Reboiled Absorber*): Eine Absorptionskolonne mit einem Verdampfer auf der untersten Stufe, die für Abtreibvorgänge verwendet wird, bei denen zusätzlicher Dampf erzeugt werden muss, um gelöste Komponenten aus dem beladenen Lösungsmittel auszutreiben.

- **Absorber mit Rücklauf** (*Refluxed Absorber*): Eine Absorptionskolonne mit einem Kondensator auf der obersten Stufe, die verwendet wird, wenn eine teilweise Kondensation des Dampfes am Kopf nötig ist, um die Trennung zu verbessern.

##### Lösungsverfahren

Die Absorptionskolonne (*Absorption Column*) verwendet die folgenden Lösungsverfahren:

- **Burningham-Otto (Sum-Rates)**: das Standardverfahren. Es aktualisiert die Flüssigkeitsströme aus der Summe der Komponentenstoffbilanzen, was für Absorber und Abtreiber gut geeignet ist, bei denen das Temperaturprofil nahezu flach ist und die Energiebilanz die Lösung nur schwach beeinflusst. Wenn Konvergenzschwierigkeiten auftreten, wiederholt der Löser die Berechnung automatisch mit einer Relaxation der Aktualisierungen von Temperatur und Zusammensetzung.

- **Naphtali-Sandholm (Simultaneous Correction)**: als Alternative für stärker gekoppelte Systeme verfügbar.

Für den Extraktormodus benötigt der Löser mehrere Sätze von Versuchszusammensetzungen für die beiden Flüssigphasen. Er durchläuft jeden Satz der Startwerte, bis einer zur Konvergenz führt. Wenn alle Versuche fehlschlagen, löst die Berechnung einen Fehler aus.

##### Anschlüsse

| **Anschluss** | **Richtung** | **Typ** | **Beschreibung** |
|:---|:---|:---|:---|
| Zulauf/Zuläufe | Eintritt | Stoff | Gas- und Lösungsmittelzuläufe an beliebigen Stufen |
| Kopfprodukt | Austritt | Stoff | Gewaschenes Gas (Dampf) oder Extrakt (Flüssigkeit) |
| Sumpfprodukt | Austritt | Stoff | Beladenes Lösungsmittel (Flüssigkeit) oder Raffinat |
| Flüssiger Seitenabzug/Seitenabzüge | Austritt | Stoff | Flüssigkeit von Zwischenstufen |
| Dampfförmiger Seitenabzug/Seitenabzüge | Austritt | Stoff | Dampf von Zwischenstufen |

Anschlüsse der Absorptionskolonne

##### Konvergenzparameter

Die Absorptionskolonne (*Absorption Column*) verwendet dieselben Konvergenzeinstellungen wie die Destillationskolonne (*Distillation Column*):

| **Parameter** | **Beschreibung** | **Standard** |
|:---|:---|:--:|
| Maximale Iterationszahl | Obergrenze der Iterationen des Lösers | 100 |
| Konvergenztoleranz | Schwellenwert der Fehlernorm für die Konvergenz | $1 \times 10^{-5}$ |
| Broyden-Beschleunigung | Sukzessive Substitution beschleunigen | Aktiviert |
| Bericht erzeugen | Ausführlichen Konvergenzbericht ausgeben | Deaktiviert |

Konvergenzeinstellungen der Absorptionskolonne

##### Eigenschaften der Stufen

Jede Stufe der Absorptionskolonne (*Absorption Column*) hat dieselben konfigurierbaren Eigenschaften wie in der Destillationskolonne (*Distillation Column*): Druck, Wirkungsgrad nach Murphree, Wärmeleistung und Raten der flüssigen und dampfförmigen Seitenabzüge. Für den detaillierten Entwurf stehen außerdem hydraulische Parameter der Böden (Lochfläche, Geometrie des Ablaufschachts, Koeffizient für den Druckverlust des trockenen Bodens) zur Verfügung.

##### Dynamischer Modus

Die Absorptionskolonne (*Absorption Column*) unterstützt die dynamische Simulation mit derselben Verfolgung der Akkumulation je Stufe und denselben Begrenzungen der maximalen Änderung (Druck, Flüssigkeitsstrom, Dampfstrom) wie die Destillationskolonne (*Distillation Column*). Ein Akkumulationsstrom des Sumpfes verfolgt den Flüssigkeitsinhalt im Sumpf der Kolonne. Die Kolonne kann vor dem Start eines transienten Laufs aus ihrer stationären Lösung initialisiert werden.

##### Hinweise zur Verwendung

Verbinden Sie für die Gasabsorption den Gaszulauf mit einer Stufe nahe dem Sumpf und das arme Lösungsmittel mit einer Stufe nahe dem Kopf, sodass die beiden Phasen im Gegenstrom fließen.

- Geben Sie für die Flüssig-Flüssig-Extraktion in den Startwerten Versuchszusammensetzungen für beide Flüssigphasen vor, damit der LLE-Löser leichter konvergiert.

- Wenn der Löser nach Burningham-Otto nicht konvergiert, probieren Sie das Verfahren von Naphtali-Sandholm oder passen Sie die Drücke der Stufen und das anfängliche Temperaturprofil an.

- Verwenden Sie für Abtreibanwendungen, die am Sumpf eine Wärmequelle benötigen, die Variante **Absorber mit Verdampfer** (*Reboiled Absorber*). Verwenden Sie für Anwendungen, die am Kopf eine teilweise Kondensation benötigen, die Variante **Absorber mit Rücklauf** (*Refluxed Absorber*).

- Das Druckprofil der Stufen sollte konsistent vorgegeben werden: DWSIM berechnet die hydraulischen Druckverluste zwischen den Stufen nicht automatisch. Der Benutzer muss den Druck auf jeder Stufe festlegen oder einen Gesamtdruckverlust der Kolonne vorgeben.

#### Wärmeübertrager

Der Wärmeübertrager (*Heat Exchanger*) modelliert einen Apparat für den Wärmeaustausch zwischen zwei Strömen im Gegenstrom. Er unterstützt Phasenwechsel (Sieden, Kondensation) und Mehrphasenströmung auf beiden Seiten und wertet die Enthalpieänderungen mit dem gewählten Stoffdatenpaket aus, um latente Wärmeeffekte korrekt zu berücksichtigen.

###### *Eingabeparameter* {#eingabeparameter-6-.unnumbered}

Der Wärmeübertrager hat in DWSIM sieben Berechnungsmodi:

1.  Austrittstemperatur des heißen Fluids berechnen: Sie müssen die Austrittstemperatur des kalten Fluids und die Austauschfläche vorgeben, damit die Temperatur des heißen Fluids berechnet wird.

2.  Austrittstemperatur des kalten Fluids berechnen: In diesem Modus benötigt DWSIM die Austrittstemperatur des heißen Fluids und die Austauschfläche, um die Temperatur des kalten Fluids zu berechnen.

3.  Beide Temperaturen berechnen: In diesem Modus benötigt DWSIM die Austauschfläche und die übertragene Wärme, um beide Temperaturen zu berechnen.

4.  Fläche berechnen: In diesem Modus müssen Sie den Wärmedurchgangskoeffizienten (HTC) und beide Temperaturen vorgeben, damit die Austauschfläche berechnet wird.

5.  Rohrbündelwärmeübertrager nachrechnen: In diesem Modus müssen Sie die Geometrie des Wärmeübertragers vorgeben, und DWSIM berechnet die Austrittstemperaturen, den Druckverlust im Mantel und in den Rohren, den Gesamt-HTC, die LMTD und die Austauschfläche.

6.  Pinch-Point (minimale Temperaturdifferenz zwischen den Austrittsströmen)

7.  Dampfanteil am Austritt vorgeben (Strom 1 oder Strom 2)

###### *Berechnungsmodus* {#berechnungsmodus-.unnumbered}

Alle Berechnungsmodi beruhen auf der grundlegenden Gleichung für die Wärmeübertragungsrate:



\[
Q=UA\Delta T_{ml},
\]


\
Dabei sind: $Q$ = übertragene Wärme, $A$ = Wärmeübertragungsfläche (Außenfläche) und $\Delta T_{ml}$ = logarithmische mittlere Temperaturdifferenz (LMTD). Die Energiebilanz für jeden Strom lautet:



\[
Q=\dot{m}\,\Delta H,
\]


\
Dabei ist $\dot{m}$ der Massenstrom und $\Delta H$ die spezifische Enthalpieänderung zwischen Austritt und Eintritt.

Je nach gewähltem Modus werden die Unbekannten wie folgt bestimmt:

1.  Austrittstemperatur des heißen Fluids berechnen: HTC (Wärmedurchgangskoeffizient), Austrittstemperatur des heißen Fluids, Wärmebelastung und LMTD.

2.  Austrittstemperatur des kalten Fluids berechnen: HTC, Austrittstemperatur des kalten Fluids, Wärmebelastung und LMTD.

3.  Beide Temperaturen berechnen: HTC, Austrittstemperaturen des kalten und des heißen Fluids und LMTD.

4.  Fläche berechnen: Austauschfläche und LMTD.

5.  Rohrbündelwärmeübertrager nachrechnen: Angaben zur Geometrie des Wärmeübertragers.

###### ***Ergebnisse*** {#ergebnisse-1-.unnumbered}

Die vom Wärmeübertrager berechneten Ausgabegrößen hängen vom gewählten Modus ab:

1.  Austrittstemperatur des heißen Fluids berechnen: Gesamt-HTC, Austrittstemperatur des heißen Fluids, Wärmebelastung und LMTD.

2.  Austrittstemperatur des kalten Fluids berechnen: Gesamt-HTC, Austrittstemperatur des kalten Fluids, Wärmebelastung und LMTD.

3.  Beide Temperaturen berechnen: Gesamt-HTC, Austrittstemperaturen des kalten und des heißen Fluids und LMTD.

4.  Fläche berechnen: Austauschfläche und LMTD.

5.  Rohrbündelwärmeübertrager nachrechnen: Fläche, LMTD, Korrekturfaktor der LMTD (F), Gesamt-HTC, Austrittstemperatur des heißen Fluids, Austrittstemperatur des kalten Fluids, Druckverlust des heißen Fluids (nur Mantel/Rohre), Druckverlust des kalten Fluids (nur Mantel/Rohre).

##### Beschreibung der Berechnungsmethoden

###### Rohrbündel

Die Berechnungsmethode für die Auslegung und die Nachrechnung von Rohrbündelwärmeübertragern beruht auf dem Verfahren von Tinker ().

###### Grundgleichungen

Die Wärmeübertragung $Q$ zwischen dem heißen und dem kalten Fluid in einem Rohrbündelwärmeübertrager kann wie folgt geschrieben werden:



\[
Q=m_{t}C_{pt}(T_{t1}-T_{t2})
\]




\[
Q=m_{s}C_{ps}(T_{s1}-T_{s2})
\]




\[
Q=h_{i}A_{ti}(T_{t}-T_{ti})
\]




\[
Q=\frac{2k_{t}\pi nL}{\ln\frac{d_{e}}{d_{i}}}(T_{ti}-T_{te})
\]




\[
Q=h_{e}A_{te}(T_{te}-T_{s})
\]




\[
Q=UA_{te}\Delta T_{m}
\]


Wärmeverluste an die Umgebung werden nicht berücksichtigt.

Symbole:







$m_{t}$ Durchfluss auf der Rohrseite

$C_{pt}$ mittlere Wärmekapazität des Fluids auf der Rohrseite

$T_{t1}$ Eintrittstemperatur des Fluids auf der Rohrseite

$T_{t2}$ Austrittstemperatur des Fluids auf der Rohrseite

$m_{s}$ Durchfluss auf der Mantelseite

$C_{ps}$ mittlere Wärmekapazität des Fluids auf der Mantelseite

$T_{s1}$ Eintrittstemperatur des Fluids auf der Mantelseite

$T_{s2}$ Austrittstemperatur des Fluids auf der Mantelseite

$h_{i}$ mittlerer Filmkoeffizient an der Rohrinnenwand

$A_{ti}$ Wärmeaustauschfläche der Rohrinnenseite

$T_{t}$ mittlere Temperatur des Fluids im Rohr

$T_{ti}$ mittlere Temperatur der Rohrinnenfläche

$k_{t}$ Wärmeleitfähigkeit des Rohrs

$L$ Gesamtlänge der Rohre

$n$ Gesamtzahl der Rohre im Wärmeübertrager

$d_{i}$ Innendurchmesser der Rohre

$d_{e}$ Außendurchmesser der Rohre

$T_{te}$ mittlere Temperatur der Rohraußenfläche

$h_{e}$ mittlerer Filmkoeffizient an der Rohraußenwand

$A_{te}$ Wärmeaustauschfläche der Rohraußenseite

$T_{s}$ mittlere Temperatur des Fluids auf der Mantelseite

$U$ Gesamtwärmedurchgangskoeffizient

$\triangle T_{m}$ mittlere Temperaturdifferenz



Die Massenstromdichte $G_{t}$ für die Strömung auf der Rohrseite kann wie folgt geschrieben werden:



\[
G_{t}=\rho_{t}V_{t}=\frac{m_{t}}{\frac{n}{N_{t}}S_{ti}}
\]


wobei:







$\rho_{t}$ Dichte des Fluids auf der Rohrseite

$V_{t}$ Strömungsgeschwindigkeit auf der Rohrseite

$N_{t}$ Zahl der Rohrdurchgänge

$S_{ti}$ Querschnittsfläche der Strömung im Rohrinneren:


\[
S_{ti}=\frac{\pi d_{i}^{2}}{4}
\]



Die Massenstromdichte $G_{s}$ für die Strömung auf der Mantelseite kann wie folgt geschrieben werden:



\[
G_{s}=\frac{m_{b}}{S_{s}}
\]


wobei:







$m_{b}$ Anteil des Gesamtstroms, der das Rohrbündel quer durchströmt

$S_{s}$ Querschnittsfläche der Strömung durch das Rohrbündel:





\[
S_{s}=C_{a}lD_{f}
\]


wobei:







$l$ Abstand zwischen zwei benachbarten Umlenkblechen

$D_{f}$ Durchmesser des Bündels





\[
C_{a}=C_{b}\frac{s-d_{e}}{s}
\]


wobei $s$ der Rohrdurchgang ist und







$C_{b}=0.97$ für ▷ und □

$C_{b}=1.37$ für ◇



Um den Filmkoeffizienten für die Strömung auf der Mantelseite zu bestimmen, gilt:



\[
G_{sh}=\frac{m_{s}}{S_{sh}}
\]




\[
S_{sh}=\frac{S_{s}M}{F_{h}}
\]




\[
F_{h}=\frac{1}{1+N_{h}\sqrt{\frac{D_{i}}{s}}}
\]








$S_{sh}$ effektive Querschnittsfläche für den Wärmeaustausch

$F_{h}$ Anteil des Gesamtstroms, der $S_{s}$ durchströmt



$M$ und $N_{h}$ sind Korrekturfaktoren, die aus den Tabellen in den Abbildungen [1](#fig:Shell-side-heat-transfer), [2](#fig:Shell-side-pressure-drop), [3](#fig:Shell-side-heat-transfer-1), [4](#fig:Shell-side-pressure-drop-1), [5](#fig:Shell-side-heat-transfer-2) und [6](#fig:Shell-side-pressure-drop-2) entnommen werden.



<a id="fig:Shell-side-heat-transfer"></a>
![<span id="fig:Shell-side-heat-transfer" data-label="fig:Shell-side-heat-transfer"></span>Charakteristik der Wärmeübertragung auf der Mantelseite für die Dreiecksanordnung.](images/screens90/tinker1.png)

*Abbildung 1: <span id="fig:Shell-side-heat-transfer" data-label="fig:Shell-side-heat-transfer"></span>Charakteristik der Wärmeübertragung auf der Mantelseite für die Dreiecksanordnung.*





<a id="fig:Shell-side-pressure-drop"></a>
![<span id="fig:Shell-side-pressure-drop" data-label="fig:Shell-side-pressure-drop"></span>Charakteristik des Druckverlusts auf der Mantelseite für die Dreiecksanordnung.](images/screens90/tinker2.png)

*Abbildung 2: <span id="fig:Shell-side-pressure-drop" data-label="fig:Shell-side-pressure-drop"></span>Charakteristik des Druckverlusts auf der Mantelseite für die Dreiecksanordnung.*





<a id="fig:Shell-side-heat-transfer-1"></a>
![<span id="fig:Shell-side-heat-transfer-1" data-label="fig:Shell-side-heat-transfer-1"></span>Charakteristik der Wärmeübertragung auf der Mantelseite für die Quadratanordnung.](images/screens90/tinker3.png)

*Abbildung 3: <span id="fig:Shell-side-heat-transfer-1" data-label="fig:Shell-side-heat-transfer-1"></span>Charakteristik der Wärmeübertragung auf der Mantelseite für die Quadratanordnung.*





<a id="fig:Shell-side-pressure-drop-1"></a>
![<span id="fig:Shell-side-pressure-drop-1" data-label="fig:Shell-side-pressure-drop-1"></span>Charakteristik des Druckverlusts auf der Mantelseite für die Quadratanordnung.](images/screens90/tinker4.png)

*Abbildung 4: <span id="fig:Shell-side-pressure-drop-1" data-label="fig:Shell-side-pressure-drop-1"></span>Charakteristik des Druckverlusts auf der Mantelseite für die Quadratanordnung.*





<a id="fig:Shell-side-heat-transfer-2"></a>
![<span id="fig:Shell-side-heat-transfer-2" data-label="fig:Shell-side-heat-transfer-2"></span>Charakteristik der Wärmeübertragung auf der Mantelseite für die gedrehte Quadratanordnung.](images/screens90/tinker5.png)

*Abbildung 5: <span id="fig:Shell-side-heat-transfer-2" data-label="fig:Shell-side-heat-transfer-2"></span>Charakteristik der Wärmeübertragung auf der Mantelseite für die gedrehte Quadratanordnung.*





<a id="fig:Shell-side-pressure-drop-2"></a>
![<span id="fig:Shell-side-pressure-drop-2" data-label="fig:Shell-side-pressure-drop-2"></span>Charakteristik des Druckverlusts auf der Mantelseite für die gedrehte Quadratanordnung.](images/screens90/tinker6.png)

*Abbildung 6: <span id="fig:Shell-side-pressure-drop-2" data-label="fig:Shell-side-pressure-drop-2"></span>Charakteristik des Druckverlusts auf der Mantelseite für die gedrehte Quadratanordnung.*



###### Gesamtwärmedurchgangskoeffizient

Der Gesamt-HTC (*Overall HTC*) $U$ ergibt sich aus dem Ausdruck



\[
U=\frac{1}{\frac{d_{e}}{h_{i}d_{i}}+\frac{R_{di}d_{e}}{d_{i}}+\frac{d_{e}}{2k_{t}}\ln\frac{d_{e}}{d_{i}}+R_{de}+\frac{1}{h_{e}}}
\]


wobei







$R_{di}$ Widerstand durch Ablagerungen auf der Rohrinnenfläche

$R_{de}$ Widerstand durch Ablagerungen auf der Rohraußenfläche



###### Mittlere Temperaturdifferenz

Die Grundgleichung für die Wärmeübertragung, die beim Entwurf von Wärmeübertragern verwendet wird, lautet



\[
U=\intop U\Delta TdA
\]


Die Temperaturen der Fluide sind nicht konstant, sondern ändern sich an jedem Punkt, während Wärme vom heißen auf das kalte Fluid übertragen wird, sodass sich die Temperaturdifferenzen zwischen den Fluiden im Wärmeübertrager ändern.

Mit den Temperaturänderungen sind die thermischen Eigenschaften der Fluide und der Werkstoffe verbunden, was zu Änderungen der Wärmewiderstände und damit des Gesamtkoeffizienten $U$ führt.

Beim Entwurf eines Wärmeübertragers berechnet man jedoch üblicherweise einen Mittelwert für $U$ , wobei die Eigenschaften jedes Fluids beim arithmetischen Mittel der Endtemperaturen ausgewertet werden und der erhaltene Wert als konstant angenommen wird. Damit können wir schreiben:



\[
Q=UA\Delta T_{m}
\]


wobei



\[
\Delta T_{m}=\frac{1}{A}\intop_{0}^{A}\Delta TdA
\]


Wenn bekannt ist, wie sich $\Delta T$ im Wärmeübertrager ändert, lässt sich der obige Ausdruck integrieren, was zu etwas wie dem Folgenden führt



\[
\Delta T_{m}=F\times LMTD
\]


wobei $LMTD$ die logarithmische mittlere Temperaturdifferenz für die Bedingungen des Wärmeübertragers ist, berechnet so, als wäre der Wärmeübertrager ein Gegenstromapparat mit nur einem Manteldurchgang und einem Rohrdurchgang.

$F$ ist ein Korrekturfaktor, der in Formeln und Diagrammen wie in Abbildung [7](#fig:Shell-side-heat-transfer-3) angegeben ist, wobei P und R gegeben sind durch



\[
P=\frac{T_{t2}-T_{t1}}{T_{s1}-T_{t1}}
\]




\[
R=\frac{T_{s1}-T_{s2}}{T_{t2}-T_{t1}}
\]




<a id="fig:Shell-side-heat-transfer-3"></a>
![<span id="fig:Shell-side-heat-transfer-3" data-label="fig:Shell-side-heat-transfer-3"></span>Korrekturfaktor für die LMTD.](images/screens90/tinker7.png)

*Abbildung 7: <span id="fig:Shell-side-heat-transfer-3" data-label="fig:Shell-side-heat-transfer-3"></span>Korrekturfaktor für die LMTD.*



###### Filmkoeffizient

Der Filmkoeffizient $h_{e}$ wird aus den Diagrammen in den Abbildungen [1](#fig:Shell-side-heat-transfer), [3](#fig:Shell-side-heat-transfer-1) und [5](#fig:Shell-side-heat-transfer-2) als Funktion der Reynolds-Zahl $Re_{h}$ und des Verhältnisses $\nicefrac{s}{d_{e}}$ entnommen:



\[
Re_{h}=\frac{G_{sh}d_{e}}{\mu_{s}}
\]


###### Druckverlust auf der Rohrseite



\[
P_{1}-P_{2}=f_{D}\frac{L}{d_{i}}\frac{\rho_{t}V_{t}^{2}}{2}
\]




\[
\frac{1}{\sqrt{f_{d}}}=-2\log\left(\frac{\varepsilon/d_{i}}{3.7}+\frac{2.51}{Re\sqrt{f_{D}}}\right)
\]


Anfangswert für $f_{D}$ :



\[
f_{D0}=0.25\left[\log\left(\frac{\varepsilon/d_{i}}{3.7}+\frac{5.74}{\sqrt{Re}}\right)\right]^{-2}
\]


Viskositätskorrektur:



\[
f_{Dc}=f_{D}\left(\frac{\mu_{ti}}{\mu_{t}}\right)^{0.14}
\]


###### Druckverlust auf der Mantelseite



\[
\Delta P_{s}=4f_{s}\frac{G_{sf}^{2}}{2\rho_{c}}C_{x}\left(1-\frac{H}{D_{i}}\right)\frac{D_{i}}{s}N'_{B}\left(1+\frac{Ys}{D_{i}}\right)\left(\frac{\mu_{te}}{\mu_{s}}\right)^{0.14}
\]








$C_{x}=1.154$ für die Anordnung ▷

$C_{x}=1.0$ für die Anordnung □

$C_{x}=1.414$ für die Anordnung ◇



$\left(1+\frac{Ys}{D_{i}}\right)$ wird aus den Diagrammen in den Abbildungen [1](#fig:Shell-side-heat-transfer), [3](#fig:Shell-side-heat-transfer-1) und [5](#fig:Shell-side-heat-transfer-2) entnommen. $N'_{B}$ ist die Zahl der Zwischenräume zwischen den Umlenkblechen und ergibt sich aus $N'_{B}=N_{B}+1$ , wobei $N_{B}$ die Zahl der Umlenkbleche ist.

#### Luftkühler




![Modell des Luftkühlers](images/screens80/aircooler.png)

*Modell des Luftkühlers*



Der Luftkühler (*Air Cooler*) modelliert einen Lamellenkühler mit Ventilator, bei dem das Prozessfluid durch Rohrbündel strömt und die Umgebungsluft das Kühlmedium auf der Mantelseite (außen) ist. Die Berechnung beruht auf einer vereinfachten Variante des Wärmeübertragungsmodells für Rohrbündel.

###### *Eingabeparameter* {#eingabeparameter-7-.unnumbered}

Das Modell des Luftkühlers (*Air Cooler*) hat in DWSIM drei Berechnungsmodi:

- **Austrittstemperatur festlegen** (*Specify Outlet Temperature*): Sie müssen die Austrittstemperatur des Fluids vorgeben, und DWSIM berechnet das Gesamt-UA (*Overall UA*) und die übertragene Wärme (*Heat Exchanged*).

- **Rohrgeometrie festlegen** (*Specify Tube Geometry*): In diesem Modus müssen Sie die Geometrie der Rohre vorgeben, und DWSIM berechnet die Austrittstemperaturen, den Druckverlust in den Rohren, den Gesamt-HTC (U), die LMTD und die Austauschfläche. Dieser Berechnungsmodus verwendet eine vereinfachte Version des Verfahrens von Tinker für Rohrbündelwärmeübertrager, mit einer Änderung für den äußeren Wärmeübergangskoeffizienten (Konvektion).

- **Gesamt-UA festlegen** (*Specify Overall UA*): In diesem Modus müssen Sie das Gesamt-UA vorgeben, und DWSIM berechnet die übertragene Wärme und die Austrittstemperatur.

Den Druckverlust für das heiße Fluid im Wärmeübertrager können Sie nur für die Modi 1 und 3 vorgeben.

###### *Berechnungsmodus* {#berechnungsmodus-1-.unnumbered}

Der Luftkühler wird mit der grundlegenden Gleichung für die Wärmeübertragungsrate berechnet:



\[
Q=UA\Delta T_{ml},
\]


\
Dabei sind: $Q$ = übertragene Wärme, $A$ = Wärmeübertragungsfläche (Außenfläche) und $\Delta T_{ml}$ = logarithmische mittlere Temperaturdifferenz (LMTD). Die Energiebilanz für jeden Strom lautet:



\[
Q=\dot{m}\,\Delta H,
\]


\
Dabei ist $\dot{m}$ der Massenstrom und $\Delta H$ die spezifische Enthalpieänderung zwischen Austritt und Eintritt.

#### Komponententrenner

Der Komponententrenner (*Component Separator*) ist eine idealisierte Grundoperation der Massenbilanz, die die Komponenten des Zulaufs entsprechend vom Benutzer vorgegebenen Aufteilungsanteilen oder absoluten Strömen auf zwei Produktströme verteilt. Für die Trennung selbst wird kein thermodynamisches Gleichgewicht gelöst. Nachdem die Aufteilung der Komponenten angewendet wurde, werden die Energiebilanz und die Phasenzustände der Austrittsströme durch Flash-Berechnungen bestimmt.

###### *Eingabeparameter* {#eingabeparameter-8-.unnumbered}

- Specified stream: legt den Strom fest, auf den die Trennspezifikationen angewendet werden. ”0” entspricht dem Austrittsstrom 1 (Kopf) und ”1” entspricht dem Austrittsstrom 2 (Sumpf).

###### ***Ergebnisse*** {#ergebnisse-2-.unnumbered}

- Energy imbalance: Differenz zwischen der Enthalpie der Austrittsströme und der Eintrittsströme. In manchen Fällen lässt sie sich als die Energie interpretieren, die für die Trennung notwendig ist.

#### Messblende

Dieses Modell setzt die Norm ISO 5167 für Durchflussmessgeräte mit dünner Blende um. Es berechnet den Differenzdruck über der Blende sowie den bleibenden Druckverlust. Zusammen mit der logischen Operation Anpassung (Adjust) kann es verwendet werden, um Ströme aus einem gemessenen Differenzdruck rückwärts zu berechnen.

###### *Eingabeparameter* {#eingabeparameter-9-.unnumbered}

- Pressure tappings: Wählen Sie die Option, die der Anordnung der Druckentnahmen für die Druckmessung entspricht.

- Orifice diameter: Innendurchmesser der Blende.

- Beta (d/D): Verhältnis zwischen dem Innen- und dem Außendurchmesser der Blende.

- Correction factor: Faktor für den Massenstrom, der bei der Berechnung des Druckverlusts über der Blende verwendet wird. Der Standardwert ist 1.

###### ***Ergebnisse*** {#ergebnisse-3-.unnumbered}

- Orifice pressure drop: Druckverlust über der Blende. Das ist der Wert, der an den Druckentnahmen gelesen wird.

- Overall pressure drop: bleibender Druckverlust nach der Druckrückgewinnung stromabwärts. Dieser Wert ist immer kleiner als der Differenzdruck an der Blende oder gleich diesem.

- Delta T: Temperaturabfall über der Blende unter der Annahme, dass der Vorgang eine adiabate Entspannung ist.

#### Benutzerdefinierte Grundoperation

Die benutzerdefinierte Grundoperation (*Custom Unit Operation*) erlaubt es dem Benutzer, die Berechnungslogik über ein Skript zu definieren, das in der Methode Calculate() ausgeführt wird, die der Löser des Fließbildes aufruft. Es stehen bis zu sechs Stoffströme zur Verfügung: drei Eintritte und drei Austritte.

Unterstützte Sprachen sind IronPython, IronRuby, VBScript und JScript. In Ihrem Skript können Sie einige vordefinierte Referenzvariablen verwenden, die als Abkürzungen für die gebräuchlichsten Objekte definiert sind:







**ims1** Stoffstrom am Eintritt in Steckplatz 1 (Instanz der Klasse MaterialStream)

**ims2** Stoffstrom am Eintritt in Steckplatz 2 (Instanz der Klasse MaterialStream)

**ims3** Stoffstrom am Eintritt in Steckplatz 3 (Instanz der Klasse MaterialStream)

**oms1** Stoffstrom am Austritt in Steckplatz 1 (Instanz der Klasse MaterialStream)

**oms2** Stoffstrom am Austritt in Steckplatz 2 (Instanz der Klasse MaterialStream)

**oms3** Stoffstrom am Austritt in Steckplatz 3 (Instanz der Klasse MaterialStream)

**Me** Referenzvariable auf die Instanz des Objekts der benutzerdefinierten Grundoperation (Klasse CustomUO UnitOperation)

**Flowsheet** Referenzvariable auf das aktive Fließbildobjekt (Klasse FormChild)

**Solver** Instanz der Löserklasse des Fließbildes, die verwendet wird, um Befehle an den Rechner zu senden (Klasse COMSolver)

**Spreadsheet** Referenzvariable auf das Objekt Tabellenblatt (Spreadsheet).



#### Feststoffabscheider

Der Feststoffabscheider (*Solids Separator*) teilt einen mehrphasigen Zulaufstrom anhand von vom Benutzer vorgegebenen Abscheidegraden für jede Phase in ein flüssiges Produkt und ein festes Produkt auf.

###### *Eingabeparameter* {#eingabeparameter-10-.unnumbered}

- **Feststoff-Abscheidegrad** (*Solids Separation Efficiency*): legt die Feststoffmenge im Flüssigkeitsstrom fest. Ein Abscheidegrad von 100 % bedeutet, dass der Flüssigkeitsstrom keine Feststoffe enthält.

- **Flüssigkeits-Abscheidegrad** (*Liquids Separation Efficiency*): legt die Flüssigkeitsmenge im Feststoffstrom fest. Ein Abscheidegrad von 100 % bedeutet, dass der Feststoffstrom keine Flüssigkeit enthält.

###### *Berechnungsmethode* {#berechnungsmethode-6-.unnumbered}

Der Feststoffabscheider führt eine Massenbilanz der Komponenten durch und verteilt die feste und die flüssige Phase des Eintrittsstroms entsprechend den vorgegebenen Abscheidegraden auf zwei getrennte Produktströme.

#### Kontinuierlicher Kuchenfilter

Bei einem kontinuierlichen Filter bewegen sich der Zulauf, das Filtrat und der Filterkuchen mit stationären, konstanten Raten. Offensichtlich besteht der Prozess aus mehreren hintereinander geschalteten Schritten (Kuchenbildung, Waschen, Trocknen und Austragen), und jeder Schritt bringt eine fortschreitende und kontinuierliche Änderung der Bedingungen mit sich. Der Druckverlust über dem Filter während der Kuchenbildung wird jedoch konstant gehalten.

###### *Berechnungsmethode* {#berechnungsmethode-7-.unnumbered}

Für einen kontinuierlichen Kuchenfilter lautet die Gleichung, die die Filtereigenschaften mit der Rate der Feststofferzeugung verknüpft,



\[
\frac{\dot{m_{c}}}{A_{T}}=\frac{\left[2c\alpha\triangle Pfn/\mu+\left(nR_{m}\right)^{2}\right]^{0,5}-nR_{m}}{\alpha},
\]








wobei:

$\dot{m_{c}}$ Rate der Feststofferzeugung, $kg/s$

$A_{T}$ gesamte Filterfläche, $m^{2}$

$\Delta P$ gesamter Druckverlust, $Pa$

$f$ Anteil der Filterfläche, der für die Kuchenbildung zur Verfügung steht

$c$ Feststoffkonzentration im Feststoffstrom

$\alpha$ spezifischer Kuchenwiderstand, $m/kg$

$R_{m}$ Widerstand des Filtermediums, $m^{-1}$

$n$ Drehzahl der Trommel, $s^{-1}$



###### *Eingabe- und Ausgabeparameter* {#eingabe--und-ausgabeparameter-.unnumbered}

- **Widerstand des Filtermediums** (*Filter Medium Resistance*): Strömungswiderstand des Filtermediums;

- **Spezifischer Kuchenwiderstand** (*Specific Cake Resistance*): spezifischer Strömungswiderstand des Kuchens;

- **Zykluszeit** (*Cycle Time*): Zykluszeit des Filters.

- Cake Relative Humidity: Feuchte des Filterkuchens in % bezogen auf die feuchte Masse;

- **Berechnungsmodus des Filters** (*Filter Calculation Mode*): Auslegung oder Simulation. Wenn ***Auslegung*** (*Design*) gewählt ist, berechnet DWSIM die Filterfläche aus dem gesamten Druckverlust. Wenn ***Simulation*** gewählt ist, geschieht das Umgekehrte;

- **Gesamte Filterfläche** (*Total Filter Area*): Filterfläche, senkrecht zur Strömungsrichtung gemessen;

- **Druckverlust** (*Pressure Drop*): gesamter Druckverlust über dem Filter (Kuchen + Medium).

#### Excel-Grundoperation

Die Grundoperation (*Unit Operation*) Excel (Tabellenkalkulation) ermöglicht es, benutzerdefinierte Berechnungsmodelle in einer externen Microsoft-Excel-Arbeitsmappe umzusetzen.

Jede Instanz dieser Grundoperation ist einer eigenen Excel-Datei zugeordnet, die einer vordefinierten Vorlage folgt. Bei jeder Iteration des Lösers schreibt DWSIM die Eintrittsstromdaten und die benutzerdefinierten Parameter in die Arbeitsmappe, löst die Tabellenkalkulation aus und liest die Ergebnisse zurück, um die Austrittsströme zu befüllen. Benutzerdefinierte Parameter können in beide Richtungen übertragen werden. Es können bis zu vier Stoffströme sowohl auf der Eintritts- als auch auf der Austrittsseite angeschlossen werden. Ein Energiestrom erhält die berechnete Energie aus der Gesamtenthalpiebilanz.

###### Berechnungsparameter

Berechnungsparameter werden in der Excel-Definitionsdatei als Eingabeparameter definiert.

**Editor:** zeigt die dieser Grundoperation zugeordnete Excel-Datei an. Klicken Sie auf den Dateinamen, um den Editor der Einheit zu öffnen. Nachdem das Tabellenmodell ausgewertet wurde, berechnet DWSIM die Gesamtenthalpiebilanz über alle Eintritts- und Austrittsströme, um die netto zugeführte oder abgeführte Wärme zu bestimmen. Weitere in der Arbeitsmappe definierte Ausgabeparameter werden ebenfalls in DWSIM zurückgelesen.

**Suchen-Schaltfläche:** sucht die Excel-Datei, die der Grundoperation zugeordnet werden soll.

**Schaltfläche „Neu erstellen“ (*Create New*):** erstellt eine neue Definitionsdatei aus der integrierten Vorlage. Die Datei kann anschließend direkt in Excel geöffnet und bearbeitet werden; Änderungen werden in Excel gespeichert.

**Excel-Definitionsdatei:** Die Excel-Definitionsdatei hat eine feste Struktur, die nicht verändert werden darf. Wenn das Layout geändert wird, kann DWSIM Daten nicht mehr korrekt lesen und schreiben.

###### Registerkarte „Eingabe“

DWSIM schreibt die Eigenschaften aller angeschlossenen Eintrittsströme in den blauen Bereich. Ab Zeile 12 abwärts sind alle Komponenten und ihre Molenströme aufgeführt. Der rote Bereich enthält die Parameter, die für die Berechnung erforderlich sind. Diese Parameter werden in DWSIM als „Berechnungsparameter“ (*Calculation Parameters*) auf der Registerkarte der Eigenschaften von ExcelUO angezeigt. Sie können hier beliebig viele Eigenschaften auflisten. DWSIM beginnt, die Liste unterhalb der Überschrift abwärts zu lesen, bis es eine leere Zelle findet. Jeder Parameter hat einen Namen, einen Wert, eine Einheit und eine Anmerkung.

###### Registerkarte „Ausgabe“

Die Registerkarte „Ausgabe“ hat denselben Aufbau wie die Registerkarte „Eingabe“. Die Molenströme jeder Komponente aller Austrittsströme müssen von den benutzerdefinierten Berechnungsverfahren in die zugehörigen Felder geschrieben werden. Sie müssen außerdem Temperatur und Druck aller Ströme berechnen, die die Einheit verlassen. Die Enthalpie jedes Stroms berechnet DWSIM automatisch, nachdem die Excel-Berechnungen abgeschlossen sind.

###### Ergebnisse

DWSIM berechnet die Enthalpiebilanz der Einheit als Enthalpie der Austrittsströme minus Enthalpie der Eintrittsströme. Das Ergebnis dieser Berechnung wird in den Energiestrom geschrieben. Nachdem die Berechnungen in Excel abgeschlossen sind, prüft DWSIM die Massenbilanz dieser Einheit. Wenn die Massenbilanz nicht stimmt, gibt DWSIM eine Fehlermeldung aus.

#### Fließbild-Grundoperation

Die Fließbild-Grundoperation (*Flowsheet Unit Operation*) ermöglicht es, eine XML-Simulationsdatei als Block innerhalb eines anderen Fließbildes auszuführen. Das ist nützlich, wenn Sie eine große Simulation haben und sie in mehrere kleinere Blöcke aufteilen möchten, die als unabhängige Simulationen ausgeführt werden können. Dadurch lassen sich die kleineren Blöcke leichter warten, ändern und von Fehlern befreien.

Der Stofftransport zwischen Fließbildern erfolgt komponentenweise. Das heißt, jede Komponente, die nicht in beiden Simulationen vorkommt, hat im inneren Fließbild ihre Stromdaten gelöscht und wird im äußeren ignoriert. Die Masse wird in das innere Fließbild und aus ihm heraus übertragen, indem die

Eintritts- und Austrittsstoffströme (*Material Streams*), die an die Fließbild-Grundoperation angeschlossen sind, mit Strömen im inneren Fließbild abgeglichen werden. Neben den Massen- und Molenstromdaten werden auch Temperatur, Druck und Enthalpie in das innere Fließbild geschrieben und aus ihm gelesen.

DWSIM verwendet die im inneren Fließbild definierten Modelle des Stoffdatenpakets (*Property Package*), um die Massen- und Energiebilanzen zu berechnen. Nur Einstellungen wie die parallele CPU- und GPU-Berechnung beeinflussen, wie DWSIM innerhalb des Blocks rechnet, da es die Parameter verwendet, die beim letzten Speichern des inneren Fließbildes definiert wurden.

Sie können Parameter und Eigenschaften von Objekten im inneren Fließbild auswählen und dem äußeren Fließbild bereitstellen. Dadurch lassen sich diese Parameter in Optimierungen und Sensitivitätsanalysen (*Sensitivity Analysis*), in Skriptblöcken und für die Anzeige im äußeren Fließbild verwenden.

###### Anschlüsse

Zehn Eintritts- und zehn Austrittsanschlüsse für Stoffströme stehen zur Verbindung mit Stoffströmen des inneren Fließbildes zur Verfügung.

Nachdem Sie Ströme an die Anschlüsse angeschlossen haben, müssen Sie das Bedienfeld (*Control Panel*) öffnen, um die angeschlossenen Ströme den Strömen im inneren Fließbild zuzuordnen.

###### Berechnungsparameter

**Simulationsdatei (*Simulation file*):** wählt die XML-Simulationsdatei aus, die als inneres Fließbild verwendet wird.

**Bedienfeld:** öffnet das Bedienfeld, um das Fließbild zu initialisieren, die Stromzuordnung festzulegen, Eingabe- und Ausgabeparameter des inneren Fließbildes bereitzustellen und den Stofftransportmodus zu definieren.

**Beim Laden initialisieren (*Initialize on load*):** wenn aktiviert, wird das innere Fließbild beim Öffnen des Hauptfließbildes initialisiert.

**Prozessdaten beim Speichern aktualisieren (*Update process data on saving*):** Wenn die Hauptsimulationsdatei gespeichert wird, aktualisiert DWSIM die Prozessdaten des inneren Fließbildes in der ausgewählten XML-Datei. Es werden nur Objektprozessdaten aktualisiert, die der Löser berechnet hat. Andere Einstellungen bleiben unverändert.

**Meldungen des Rechenkerns umleiten (*Redirect calculator messages*):** zeigt Berechnungsdetails des inneren Fließbildes im Protokollfenster des Hauptfließbildes an.

**Fließbild anzeigen (*View flowsheet*):** zeigt das PFD des inneren Fließbildes an.

###### Verknüpfte Eingabeparameter

In diesem Abschnitt werden die Parameter angezeigt, die Sie im Bedienfeld als Eingabeparameter für das äußere Fließbild ausgewählt haben. Sie können jederzeit geändert werden und lösen die Berechnung des Fließbildblocks aus.

###### Verknüpfte Ausgabeparameter

In diesem Abschnitt werden die Parameter angezeigt, die Sie im Bedienfeld als Ausgabeparameter für das äußere Fließbild ausgewählt haben. Sie sind schreibgeschützt und werden erst aktualisiert, nachdem der Fließbildblock erfolgreich berechnet wurde.

###### Ergebnisse

**Massenbilanzfehler (*Mass balance error*):** zeigt den Massenbilanzfehler in % an. Das kann nützlich sein, um verwaiste Ströme im inneren Fließbild zu erkennen, also Ströme, die im inneren Fließbild als Eintritts- oder Austrittsströme arbeiten, aber an keinen Strom im Hauptfließbild angeschlossen sind, da dies zu großen Massenbilanzfehlern führen kann.

**Bedienfeld:** Verwenden Sie das Bedienfeld, um das Fließbild zu initialisieren. Erst nach der Initialisierung können Sie die Verbindung herstellen und Parameter des inneren Fließbildes bereitstellen. Sie können außerdem die Schaltfläche „Initialisieren/Neu laden“ (*Initialize/Reload*) verwenden, um die Simulationsdatei neu zu laden, nachdem Sie die Simulation durch Öffnen in einem anderen DWSIM-Fenster geändert haben.

###### Das innere Fließbild anzeigen

Wenn Sie in der Eigenschaftentabelle auf die Schaltfläche „Fließbild anzeigen“ klicken, können Sie das innere Fließbild ansehen, Objekteigenschaften prüfen und das Gesamtlayout betrachten. Sie können hier nichts ändern, sodass jeder Versuch dazu zu einem Fehler führt.

#### PEM-Brennstoffzelle




![Modell der PEM-Brennstoffzelle](images/screens80/pemfc.png)

*Modell der PEM-Brennstoffzelle*



**Protonenaustauschmembran-Brennstoffzellen (PEMFC)**, auch als Polymerelektrolytmembran-Brennstoffzellen (PEM) bezeichnet, sind ein Brennstoffzellentyp, der hauptsächlich für Transportanwendungen sowie für stationäre und portable Brennstoffzellenanwendungen entwickelt wird. Ihre besonderen Merkmale sind niedrigere Temperatur- und Druckbereiche (50 bis 100 °C) und eine spezielle protonenleitende Polymerelektrolytmembran. PEMFCs erzeugen Strom und arbeiten nach dem umgekehrten Prinzip der PEM-Elektrolyse, die Strom verbraucht.

Das Modell der PEM-Brennstoffzelle in DWSIM ist eine Schnittstelle zum **statischen Amphlett-Modell** der **OPEM-Python-Bibliothek** (<https://www.ecsim.ir/opem/>).

Das statische Amphlett-Modell wird verwendet, um die Leistung von Protonenaustauschmembran-Brennstoffzellen vorherzusagen. Zentrale Konzepte des statischen Amphlett-Modells sind die Nernst-Spannung, der Aktivierungsverlust, der ohmsche Verlust und der Konzentrationsverlust durch Polarisation. Das statische Amphlett-Modell beschreibt die Leistung einer Protonenaustauschmembran-Brennstoffzelle mit einem mechanistischen und zugleich empirischen Ansatz. Das ideale Standardpotenzial einer H2/O2-Brennstoffzelle beträgt 1.229 V bei flüssigem Wasser als Produkt. Das tatsächliche Zellpotenzial ist gegenüber seinem Referenzpotenzial verringert, weil irreversible Verluste auftreten.

Weitere Informationen zu den Ein- und Ausgaben des Modells finden Sie unter [https://www.ecsim.ir/opem/doc/Static/Amphlett.html](this link).

#### Wasserelektrolyseur




![Modell des Wasserelektrolyseurs](images/screens80/electrolyzer.png)

*Modell des Wasserelektrolyseurs*



Die Elektrolyse von Wasser, auch elektrochemische Wasserspaltung genannt, ist der Vorgang, bei dem mithilfe von elektrischem Strom Wasser durch Elektrolyse in gasförmigen Sauerstoff und Wasserstoff zerlegt wird. Auf diese Weise freigesetzter Wasserstoff kann als Wasserstoffbrennstoff verwendet oder wieder mit dem Sauerstoff zu Knallgas vermischt werden, das beim Schweißen und in anderen Anwendungen eingesetzt wird.

Die Elektrolyse von Wasser erfordert eine Mindestpotenzialdifferenz von 1.23 Volt, wobei bei dieser Spannung jedoch Wärme von außen aus der Umgebung zugeführt werden muss.

###### Anleitung zu Einrichtung und Berechnung {#anleitung-zu-einrichtung-und-berechnung-.unnumbered}

- Das Modell Wasserelektrolyseur (*Water Electrolyzer*) benötigt Wasser, Wasserstoff und Sauerstoff in der Simulation, wobei flüssiges Wasser im Eintrittsstrom vorhanden sein muss.

- Eingabeparameter (*Input Parameters*): Gesamtspannung und Anzahl der Zellen.

- Ausgabeparameter (*Output Parameters*): Zellspannung (*Cell Voltage*), Stromstärke, Elektronenübertragung (*Electron Transfer*) und Abwärme (*Waste Heat*).

- Nach der Berechnung wird die erzeugte Leistung an den Energiestrom abgegeben, während die Abwärme zum Austrittsstoffstrom addiert wird, wodurch dessen Temperatur steigt.

#### Wasserkraftturbine




![Modell der Wasserkraftturbine](images/screens80/hydroelectricturbine.png)

*Modell der Wasserkraftturbine*



Eine Wasserkraftturbine (*Hydroelectric Turbine*) ist eine rotierende Maschine, die kinetische Energie und potenzielle Energie von Wasser in mechanische Arbeit umwandelt.

Wasserturbinen wurden im 19. Jahrhundert entwickelt und wurden vor der Einführung von Stromnetzen häufig für industrielle Antriebsenergie genutzt. Heute werden sie hauptsächlich zur Stromerzeugung eingesetzt. Wasserturbinen findet man meist in Staudämmen, wo sie aus der potenziellen Energie des Wassers Strom erzeugen.

###### Anleitung zu Einrichtung und Berechnung {#anleitung-zu-einrichtung-und-berechnung-1-.unnumbered}

- Das Modell Wasserkraftturbine wandelt die Höhe und die Geschwindigkeit aus dem Eintrittsstrom in nutzbare Energie für den Prozess um.

- Eingabeparameter: Statische Höhe (*Static Head*), Eintrittsgeschwindigkeit (*Inlet Velocity*), Austrittsgeschwindigkeit (*Outlet Velocity*) und Wirkungsgrad.

- Ausgabeparameter: Geschwindigkeitshöhe (*Velocity Head*), Gesamthöhe (*Total Head*), Erzeugte Leistung (*Generated Power*).

- Die erzeugte Leistung wird berechnet aus



\[
P=\eta\,\rho\,g\,h\,q
\]


wobei:







$P$ erzeugte Leistung (W)

$\eta$ Wirkungsgrad (0.00-1.00)

$\rho$ Fluiddichte (kg/m3)

$g$ Fallbeschleunigung (9.81 m/s2)

$h$ Gesamthöhe (m)



- Die Gesamthöhe wird berechnet aus



\[
h=h_{s}+h_{v}
\]


wobei







$h_{s}$ statische Höhe (m)

$h_{v}$ Geschwindigkeitshöhe (m), berechnet aus





\[
h_{v}=\frac{v_{in}^{2}-v_{out}^{2}}{2g}
\]


#### Windturbine




![Modell der Windturbine](images/screens80/windturbine.png)

*Modell der Windturbine*



Eine Windturbine ist eine Vorrichtung, die die kinetische Energie des Windes in elektrische Energie umwandelt. Hunderttausende große Turbinen stehen in Anlagen, die als Windparks bekannt sind. Sie sind eine zunehmend wichtige Quelle intermittierender erneuerbarer Energie und werden in vielen Ländern eingesetzt, um die Energiekosten zu senken und die Abhängigkeit von fossilen Brennstoffen zu verringern.

###### Anleitung zu Einrichtung und Berechnung {#anleitung-zu-einrichtung-und-berechnung-2-.unnumbered}

- Das Modell Windturbine (*Wind Turbine*) wandelt Energie aus Luft (Wind) in nutzbare Energie für den Prozess um.

- Eingabeparameter: Windgeschwindigkeit (*Wind Speed*), Umgebungstemperatur (*Atmospheric Temperature*) und Umgebungsdruck, Relative Luftfeuchte (*Relative Humidity*), Rotordurchmesser (*Rotor Diameter*), Wirkungsgrad und Anzahl der Einheiten (*Number of Units*).

- Ausgabeparameter: Erzeugte Leistung (*Generated Power*), Maximale theoretische Leistung (*Maximum Theoretical Power*) und berechnete Luftdichte.

- Die atmosphärischen Bedingungen werden verwendet, um die Dichte der Luft zu berechnen.

- Da die Massenerhaltung verlangt, dass die in eine Turbine eintretende und die aus ihr austretende Luftmenge gleich sind, ergibt sich nach dem Betzschen Gesetz die maximal erreichbare Entnahme von Windleistung durch eine Windturbine zu 16⁄27 (59.3%) der Rate, mit der die kinetische Energie der Luft auf die Turbine trifft (Ref. [T̈he Physics of Wind Turbines Kira Grogg Carleton College, 2005, p. 8̈](http://apps.carleton.edu/campus/library/digitalcommons/assets/pacp_7.pdf)).

- Die maximale theoretische Leistungsabgabe einer Windkraftmaschine ist somit das 16/27-Fache der Rate, mit der die kinetische Energie der Luft auf die effektive Scheibenfläche der Maschine trifft. Ist die effektive Scheibenfläche $A$ und die Windgeschwindigkeit $v$ , so beträgt die maximale theoretische Leistungsabgabe $P_{max}$ :



\[
{\displaystyle P_{max}=\frac{16}{27}\frac{1}{2}\rho v^{3}A=\frac{8}{27}\rho v^{3}A},
\]


wobei $ρ$ die Luftdichte ist. Die tatsächlich erzeugte Leistung ergibt sich aus



\[
{\displaystyle P=}n\,\eta\,P_{max}
\]


#### Solarmodul




![Modell des Solarmoduls](images/screens80/solarpanel.png)

*Modell des Solarmoduls*



Ein Solarzellenmodul, Solarstrommodul, Photovoltaikmodul (PV-Modul) oder Solarmodul ist eine Anordnung von Photovoltaikzellen, die zur Installation in einem Rahmen montiert sind. Solarmodule nutzen Sonnenlicht als Energiequelle, um Gleichstrom zu erzeugen. Eine Zusammenstellung von PV-Modulen heißt PV-Paneel, und ein System aus PV-Paneelen heißt Feld (Array). Felder einer Photovoltaikanlage liefern Solarstrom an elektrische Geräte.

###### Anleitung zu Einrichtung und Berechnung {#anleitung-zu-einrichtung-und-berechnung-3-.unnumbered}

- Das Solarmodul (*Solar Panel*) wandelt Energie aus Sonneneinstrahlung in nutzbare Energie für den Prozess um.

- Eingabeparameter: Sonneneinstrahlung (*Solar Irradiation*) (kW/m2), Modulfläche (*Panel Area*), Modulwirkungsgrad und Anzahl der Module.

- Ausgabeparameter: Erzeugte Leistung (*Generated Power*).

- Die erzeugte Leistung wird berechnet aus



\[
{\displaystyle P=}\eta\,n\,S\,A\,
\]


wobei







$P$ erzeugte Leistung (kW)

$\eta$ Modulwirkungsgrad

$n$ Anzahl der Module

$S$ Sonneneinstrahlung (kW/m2)

$A$ Modulfläche (m2)



#### Röhrenofen

##### Überblick

Der Röhrenofen (*Fired Heater*), auch als Prozessofen oder direkt befeuerter Erhitzer bezeichnet, ist eine Grundoperation, die in der Erdölraffination und in petrochemischen Prozessen intensiv genutzt wird. Er überträgt die bei der Verbrennung eines Brennstoffs, typischerweise Raffinerie-Brenngas oder Erdgas, freigesetzte Wärme auf ein Prozessfluid, das durch Rohre im Inneren des Ofens strömt.

Diese DWSIM-Implementierung bildet einen Röhrenofen mit zwei Zonen ab, der aus einer Strahlungszone (*Radiant Section*), einer optionalen Schockzone (*Shield Section*) und einer Konvektionszone (*Convection Section*) besteht und von einem Kamin abgeschlossen wird. Das Modell nimmt zwei Stoffströme als Eintritt an: das zu erhitzende Prozessfluid und den Brenngasstrom. Es erzeugt zwei Austrittsströme: das erhitzte Prozessfluid und das Rauchgas.

##### Unterstützte Ofenkonfigurationen

Das Modell unterstützt drei Ofengeometrien: vertikal zylindrisch mit Bodenbefeuerung (zylindrischer Mantel mit vertikaler Rohrschlange und bodenbefeuerten Brennern), Kastenofen horizontal (rechteckige Kabine mit horizontalen Rohrdurchgängen) und Kastenofen vertikal (rechteckige Kabine mit vertikalen Rohrdurchgängen entlang der Seitenwände und bodenbefeuerten Brennern, wobei dies die in der Erdölraffination häufigste Konfiguration ist).

##### Betriebsmodi

Der Ofen kann in drei Modi spezifiziert werden. Im Modus Austrittstemperatur gibt der Benutzer die gewünschte Austrittstemperatur des Prozessfluids vor, und das Modell berechnet den erforderlichen Brennstoffverbrauch. Im Modus Wärmeleistung gibt der Benutzer die gesamte aufgenommene Wärmeleistung vor, und das Modell berechnet den Brennstoffverbrauch und die Austrittstemperatur des Prozessfluids. Im Modus Brennstoffmenge gibt der Benutzer den Durchfluss des Brennstoffstroms als Stoffstrom vor, und das Modell berechnet die aufgenommene Wärmeleistung und die Austrittstemperatur des Prozessfluids.

##### Anschlüsse

Die Grundoperation hat vier Stromanschlüsse. Der Prozesseintritt ist ein Stoffstrom, der das kalte Prozessfluid in die Konvektionszone führt und für den Temperatur, Druck, Durchfluss und Zusammensetzung erforderlich sind. Der Brennstoffeintritt ist ein Stoffstrom, der das Brenngas oder den flüssigen Brennstoff zu den Brennern führt, wobei seine Zusammensetzung für die stöchiometrischen Verbrennungsberechnungen verwendet wird. Der Prozessaustritt ist ein Stoffstrom, der das heiße Prozessfluid aus der Strahlungszone führt. Der Rauchgasaustritt ist ein Stoffstrom, der die Verbrennungsprodukte aus der Konvektionszone führt, wobei die Zusammensetzung $CO_{2}$ , $H_{2}O$ , $N_{2}$ , $O_{2}$ und $SO_{2}$ umfasst.

##### Verbrennungsmodell

Das Verbrennungsmodell berechnet die stöchiometrische Verbrennung des Brennstoffstroms anhand seiner molaren Zusammensetzung. Jede brennbare Komponente wird vollständig oxidiert.

###### Verbrennungsreaktionen

Für einen allgemeinen Kohlenwasserstoff $\text{C}_{n}\text{H}_{m}$ :



\[
\text{C}_{n}\text{H}_{m}+\left(n+\frac{m}{4}\right)\text{O}_{2}\rightarrow n\,\text{CO}_{2}+\frac{m}{2}\,\text{H}_{2}\text{O}
\]


Für Wasserstoff:



\[
\text{H}_{2}+\frac{1}{2}\,\text{O}_{2}\rightarrow\text{H}_{2}\text{O}
\]


Für Kohlenmonoxid:



\[
\text{CO}+\frac{1}{2}\,\text{O}_{2}\rightarrow\text{CO}_{2}
\]


Für Schwefelwasserstoff:



\[
\text{H}_{2}\text{S}+\frac{3}{2}\,\text{O}_{2}\rightarrow\text{SO}_{2}+\text{H}_{2}\text{O}
\]


###### Unterstützte Brennstoffkomponenten

| **Komponente** | **Formel** | $\nu_{\text{O}_{2}}$ | $\nu_{\text{CO}_{2}}$ | $\nu_{\text{H}_{2}\text{O}}$ | **LHV \[kJ/mol\]** |
|:---|:--:|:--:|:--:|:--:|:--:|
| Methan | CH$_{4}$ | 2.0 | 1 | 2 | 802.3 |
| Ethan | C$_{2}$H$_{6}$ | 3.5 | 2 | 3 | 1427.8 |
| Propan | C$_{3}$H$_{8}$ | 5.0 | 3 | 4 | 2043.9 |
| n-Butan | C$_{4}$H$_{10}$ | 6.5 | 4 | 5 | 2657.3 |
| n-Pentan | C$_{5}$H$_{12}$ | 8.0 | 5 | 6 | 3272.1 |
| Wasserstoff | H$_{2}$ | 0.5 | 0 | 1 | 241.8 |
| Kohlenmonoxid | CO | 0.5 | 1 | 0 | 283.0 |
| Schwefelwasserstoff | H$_{2}$S | 1.5 | 0 | 1 | 518.0 |
| Ethylen | C$_{2}$H$_{4}$ | 3.0 | 2 | 2 | 1323.1 |
| Propylen | C$_{3}$H$_{6}$ | 4.5 | 3 | 3 | 1926.4 |

Stöchiometrische Koeffizienten und untere Heizwerte der unterstützten Brennstoffkomponenten.

###### Luftbedarf

Der gesamte stöchiometrische Sauerstoffbedarf beträgt:



\[
\dot{n}_{\text{O}_{2},\text{stoich}}=\sum_{i}\dot{n}_{f,i}\;\nu_{\text{O}_{2},i}
\]


wobei $\dot{n}_{f,i}$ der Molenstrom der Brennstoffkomponente $i$ und $\nu_{\text{O}_{2},i}$ der stöchiometrische Koeffizient von $\text{O}_{2}$ für diese Komponente ist. Die Summation läuft über alle brennbaren Spezies im Brennstoffstrom.

Der tatsächliche Luftmolenstrom unter Berücksichtigung des relativen Luftüberschusses $e_{a}$ beträgt:



\[
\dot{n}_{\text{air}}=\frac{\dot{n}_{\text{O}_{2},\text{stoich}}}{y_{\text{O}_{2},\text{air}}}\left(1+e_{a}\right)
\]


wobei $y_{\text{O}_{2},\text{air}}=0.2095$ der Stoffmengenanteil von $\text{O}_{2}$ in trockener Luft und $e_{a}$ der relative Luftüberschuss ist (z. B. $e_{a}=0.15$ für $15\%$ Überschuss). Die Luftzusammensetzung wird auf molarer Basis als $20.95\%$ $\text{O}_{2}$ , $78.08\%$ $\text{N}_{2}$ und $0.93\%$ $\text{Ar}$ angenommen, mit etwa $1\%$ Feuchte.

###### Freigesetzte Wärme

Die gesamte bei der Verbrennung freigesetzte Wärme beträgt, bezogen auf den unteren Heizwert:



\[
Q_{\text{rel}}=\sum_{i}\dot{n}_{f,i}\cdot\text{LHV}_{i}
\]


wobei $\text{LHV}_{i}$ der untere Heizwert der Brennstoffkomponente $i$ in $\text{J}/\text{mol}$ ist.

###### Adiabate Flammentemperatur

Die adiabate Flammentemperatur $T_{\text{flame}}$ ergibt sich durch iterative Lösung der Enthalpiebilanz:



\[
Q_{\text{rel}}+\dot{n}_{\text{air}}\int_{T_{\text{ref}}}^{T_{\text{air}}}C_{p,\text{air}}(T)\,dT=\sum_{j}\dot{n}_{fg,j}\int_{T_{\text{ref}}}^{T_{\text{flame}}}C_{p,j}(T)\,dT
\]


wobei $T_{\text{ref}}=298.15\;\text{K}$ die Referenztemperatur, $T_{\text{air}}$ die Eintrittstemperatur der Verbrennungsluft, $C_{p,j}(T)$ Polynomfunktionen der Wärmekapazität für jede Rauchgasspezies $j$ und $\dot{n}_{fg,j}$ der Molenstrom der Rauchgasspezies $j$ ist. Das Modell verwendet die Newton-Raphson-Iteration, um $T_{\text{flame}}$ zu bestimmen.

###### Korrelationen der Wärmekapazität

Die molaren Wärmekapazitäten $C_{p}$ \[ $\text{J}/(\text{mol}\cdot\text{K})$ \] werden als Polynome dritter Ordnung in der Temperatur $T$ \[K\] ausgedrückt:



\[
C_{p}(T)=a+bT+cT^{2}+dT^{3}
\]


wobei $a$ , $b$ , $c$ und $d$ spezifische Koeffizienten der jeweiligen Spezies sind, die in Tabelle  [1](#tab:Cp_coefficients) aufgeführt sind.



<a id="tab:Cp_coefficients"></a>



| **Spezies** | $a$ | $b$ | $c$ | $d$ |
|:---|:--:|:--:|:--:|:--:|
| $\text{CO}_{2}$ | 22.26 | $5.981\times10^{-2}$ | $-3.501\times10^{-5}$ | $7.469\times10^{-9}$ |
| $\text{H}_{2}\text{O}$ | 32.24 | $1.924\times10^{-3}$ | $1.055\times10^{-5}$ | $-3.596\times10^{-9}$ |
| $\text{N}_{2}$ | 28.90 | $-1.571\times10^{-3}$ | $8.081\times10^{-6}$ | $-2.873\times10^{-9}$ |
| $\text{O}_{2}$ | 25.48 | $1.520\times10^{-2}$ | $-7.156\times10^{-6}$ | $1.312\times10^{-9}$ |
| $\text{SO}_{2}$ | 25.78 | $5.795\times10^{-2}$ | $-3.812\times10^{-5}$ | $8.612\times10^{-9}$ |
| $\text{Ar}$ | 20.786 | 0 | 0 | 0 |

Tabelle 1: Polynomkoeffizienten der molaren Wärmekapazität $C_{p}$ \[$\text{J}/(\text{mol}\cdot\text{K})$\].



##### Modell der Strahlungszone

Die Strahlungszone (*Radiant Section*) ist die primäre Wärmeübertragungszone, in der das Prozessfluid Wärme überwiegend durch Wärmestrahlung der heißen Verbrennungsgase und der feuerfesten Wände aufnimmt. Das Modell verwendet das Lobo-Evans-Verfahren (Lobo und Evans, 1939).

###### Mittlere Strahlungsweglänge

Die mittlere Strahlungsweglänge $L_{b}$ für das Verbrennungsgasvolumen wird berechnet als:



\[
L_{b}=0.9\times\frac{3.6\,V_{\text{chamber}}}{A_{\text{chamber}}}
\]


wobei $V_{\text{chamber}}$ das Kammervolumen \[ $\text{m}^{3}$ \] und $A_{\text{chamber}}$ die gesamte innere Oberfläche \[ $\text{m}^{2}$ \] ist. Der Faktor $0.9$ ist die Korrektur vom optisch dünnen Grenzfall auf die tatsächliche mittlere Strahlungsweglänge.

###### Gasemissionsgrad (Hottel-Verfahren)

Der Gesamtemissionsgrad der Verbrennungsgase $\varepsilon_{g}$ wird als Summe der Beiträge von $\text{CO}_{2}$ und $\text{H}_{2}\text{O}$ mit einer Überlappungskorrektur $\Delta\varepsilon$ berechnet:



\[
\varepsilon_{g}=\varepsilon_{\text{CO}_{2}}+\varepsilon_{\text{H}_{2}\text{O}}-\Delta\varepsilon
\]


Die einzelnen Emissionsgrade $\varepsilon_{\text{CO}_{2}}$ und $\varepsilon_{\text{H}_{2}\text{O}}$ sind Funktionen des Produkts aus Partialdruck und Weglänge $pL$ \[ $\text{atm}\cdot\text{m}$ \] und der Gastemperatur und werden aus vereinfachten Hottel-Korrelationen ermittelt. Die Überlappungskorrektur $\Delta\varepsilon$ berücksichtigt die Interferenz der Spektralbanden von $\text{CO}_{2}$ und $\text{H}_{2}\text{O}$ :



\[
\Delta\varepsilon=0.02\;\frac{p_{\text{H}_{2}\text{O}}L}{(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L}\;\left(1-\frac{p_{\text{H}_{2}\text{O}}L}{(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L}\right)\;(p_{\text{CO}_{2}}+p_{\text{H}_{2}\text{O}})L
\]


wobei $p_{\text{CO}_{2}}$ und $p_{\text{H}_{2}\text{O}}$ die Partialdrücke von $\text{CO}_{2}$ und $\text{H}_{2}\text{O}$ im Rauchgas \[atm\] sind und $L$ die mittlere Strahlungsweglänge $L_{b}$ \[m\] ist.

###### Austauschfaktor

Der gesamte Austauschfaktor $\mathcal{F}$ berücksichtigt die geometrische Anordnung von Rohren und feuerfesten Wänden nach der Lobo-Evans-Formulierung:



\[
\mathcal{F}=\frac{1}{\dfrac{1}{\varepsilon_{g}}+\dfrac{A_{cp}}{A_{cp}+A_{r}}\left(\dfrac{1}{\varepsilon_{t}}-1\right)}
\]


wobei $\varepsilon_{g}$ der Gasemissionsgrad, $\varepsilon_{t}$ der Emissionsgrad der Rohroberfläche (typischerweise $0.9$ für oxidierten Stahl), $A_{cp}$ die Kaltebenenfläche (die projizierte Fläche des Rohrbündels, von der Flamme aus gesehen) \[ $\text{m}^{2}$ \] und $A_{r}$ die freiliegende feuerfeste Fläche \[ $\text{m}^{2}$ \] ist.

###### Flächenfaktor der Kaltebene (Alpha)

Der Anteil der Rohrebene, der Strahlung auffängt, wird durch den Alpha-Faktor $\alpha$ beschrieben, der vom Rohraußendurchmesser $D_{o}$ und der Rohrteilung (Achsabstand) $S$ abhängt:



\[
\alpha=1-\left(1-\frac{D_{o}}{S}\right)\sqrt{1-\left(\frac{D_{o}}{S}\right)^{2}}-\frac{1}{\pi}\arcsin\left(\frac{D_{o}}{S}\right)
\]


Die effektive Kaltebenenfläche ist dann $A_{cp,\text{eff}}=\alpha\;A_{cp}$ , wobei $A_{cp}=N_{t}\;D_{o}\;L_{t}$ die gesamte projizierte Ebenenfläche, $N_{t}$ die Anzahl der Rohre und $L_{t}$ die effektive Rohrlänge ist.

###### Wärmeübertragung durch Strahlung

Die in der Strahlungszone aufgenommene Wärme $Q_{\text{rad}}$ setzt sich aus einem dominierenden Strahlungsanteil und einem geringen konvektiven Anteil zusammen:



\[
Q_{\text{rad}}=\mathcal{F}\;\sigma\;A_{cp,\text{eff}}\left(T_{g,\text{mean}}^{4}-T_{t}^{4}\right)+h_{c,\text{rad}}\;A_{t}\left(T_{g,\text{mean}}-T_{t}\right)
\]


wobei $\sigma=5.67\times10^{-8}$ $\text{W}/(\text{m}^{2}\cdot\text{K}^{4})$ die Stefan-Boltzmann-Konstante, $T_{g,\text{mean}}=(T_{\text{flame}}+T_{bw})/2$ die mittlere Gastemperatur in der Strahlungszone, $T_{t}$ die mittlere Rohroberflächentemperatur \[K\], $A_{t}$ die gesamte äußere Rohroberfläche $A_{t}=N_{t}\;\pi\;D_{o}\;L_{t}$ \[ $\text{m}^{2}$ \] und $h_{c,\text{rad}}\approx11.4$ $\text{W}/(\text{m}^{2}\cdot\text{K})$ der Koeffizient der natürlichen Konvektion innerhalb der Strahlungskammer ist.

###### Feuerbrückentemperatur

Die Feuerbrückentemperatur $T_{bw}$ (die Gastemperatur am Austritt der Strahlungszone beim Eintritt in die Konvektionszone) ergibt sich durch iterative Lösung der Energiebilanz:



\[
Q_{\text{rad}}+\dot{n}_{fg}\;C_{p,fg}(T_{bw})\;\left(T_{bw}-T_{\text{ref}}\right)=Q_{\text{rel}}\left(1-f_{\text{wall}}\right)
\]


wobei $\dot{n}_{fg}$ der gesamte Rauchgas-Molenstrom \[ $\text{mol}/\text{s}$ \], $C_{p,fg}(T_{bw})$ die mittlere molare Wärmekapazität des Rauchgasgemisches bei $T_{bw}$ \[ $\text{J}/(\text{mol}\cdot\text{K})$ \], $T_{\text{ref}}=298.15\;\text{K}$ die Referenztemperatur, $Q_{\text{rel}}$ die gesamte bei der Verbrennung freigesetzte Wärme \[W\] und $f_{\text{wall}}$ der relative Wärmeverlust durch die Ofenwände (typischerweise $0.02$ ) ist. Die Iteration erfolgt mit dem Newton-Raphson-Verfahren.

###### Rohrwandtemperatur

Die mittlere Rohrmetalltemperatur (Rohrwandtemperatur) $T_{\text{skin}}$ ist für die werkstofftechnische Auslegung entscheidend und wird aus dem Wärmewiderstandsmodell von innen nach außen berechnet:



\[
T_{\text{skin}}=T_{\text{process}}+\dot{q}_{\text{avg}}\left(\frac{D_{o}}{D_{i}\;h_{\text{int}}}+\frac{D_{o}}{2k_{w}}\ln\frac{D_{o}}{D_{i}}\right)
\]


wobei $T_{\text{process}}$ die Kerntemperatur des Prozessfluids \[K\], $\dot{q}_{\text{avg}}=Q_{\text{rad}}/A_{t}$ die mittlere Wärmestromdichte \[ $\text{W}/\text{m}^{2}$ \], $D_{o}$ der Rohraußendurchmesser \[m\], $D_{i}$ der Rohrinnendurchmesser \[m\], $h_{\text{int}}$ der innere Filmkoeffizient des Prozessfluids \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \] und $k_{w}$ die Wärmeleitfähigkeit des Rohrwandwerkstoffs \[ $\text{W}/(\text{m}\cdot\text{K})$ \] ist.

Die maximale Rohrwandtemperatur $T_{\text{skin,max}}$ berücksichtigt die Variation der Wärmestromdichte am Umfang mit einem Faktor $f_{\text{circ}}\approx1.5$ für einreihige Rohre mit feuerfester Hinterlegung:



\[
T_{\text{skin,max}}=T_{\text{process}}+f_{\text{circ}}\;\dot{q}_{\text{avg}}\left(\frac{D_{o}}{D_{i}\;h_{\text{int}}}+\frac{D_{o}}{2k_{w}}\ln\frac{D_{o}}{D_{i}}\right)
\]


##### Modell der Schockzone

Die Schockzone (*Shield Section*) besteht aus einer oder zwei Reihen glatter (unberippter) Rohre zwischen der Strahlungszone (*Radiant Section*) und der Konvektionszone (*Convection Section*). Diese Rohre erhalten sowohl direkte Strahlung aus der Strahlungskammer als auch konvektive Wärmeübertragung von den Rauchgasen, die sie queren. Die von der Schockzone aufgenommene Gesamtwärmeleistung $Q_{\text{shield}}$ beträgt:



\[
Q_{\text{shield}}=f_{r}\;\varepsilon_{g}\;\sigma\;A_{\text{shield}}\left(T_{bw}^{4}-T_{t,s}^{4}\right)+h_{c,s}\;A_{\text{shield}}\left(T_{bw}-T_{t,s}\right)
\]


wobei $f_{r}$ der Anteil der Strahlungswärme ist, der die Schockzone erreicht (typischerweise $0.08$ - $0.12$ ), $A_{\text{shield}}$ die gesamte Rohroberfläche in der Schockzone \[ $\text{m}^{2}$ \], $T_{t,s}$ die Rohroberflächentemperatur in der Schockzone \[K\] und $h_{c,s}$ der konvektive Koeffizient für Rauchgas, das die Rohre der Schockzone quert \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \], ist.

Die Gastemperatur am Austritt der Schockzone $T_{g,\text{out,shield}}$ ergibt sich aus der Energiebilanz auf der Gasseite:



\[
T_{g,\text{out,shield}}=T_{bw}-\frac{Q_{\text{shield}}}{\dot{n}_{fg}\;C_{p,fg}(T_{bw})}
\]


##### Modell der Konvektionszone

Die Konvektionszone (*Convection Section*) gewinnt zusätzliche Wärme aus den Rauchgasen zurück, während diese über ein Rohrbündel (oft berippt) strömen, bevor sie durch den Kamin austreten. Das Modell verwendet die Zukauskas-Korrelation für die Queranströmung von Rohrbündeln.

###### Äußerer Wärmeübergangskoeffizient

Die Nusselt-Zahl $\text{Nu}$ für die Queranströmung eines Rohrbündels ist:



\[
\text{Nu}=C_{1}\;C_{2}\;\text{Re}^{m}\;\text{Pr}^{0.36}
\]


wobei $\text{Re}=\rho_{g}\;V_{\max}\;D_{o}/\mu_{g}$ die Reynolds-Zahl auf Basis der maximalen Geschwindigkeit $V_{\max}$ im minimalen Strömungsquerschnitt, $\text{Pr}=\mu_{g}\;C_{p,g}/(k_{g}\;M_{fg})$ die Prandtl-Zahl des Rauchgases, $\rho_{g}$ die Gasdichte \[ $\text{kg}/\text{m}^{3}$ \], $\mu_{g}$ die dynamische Viskosität \[ $\text{Pa}\cdot\text{s}$ \] und $k_{g}$ die Wärmeleitfähigkeit \[ $\text{W}/(\text{m}\cdot\text{K})$ \] ist. Die Konstanten $C_{1}$ und $m$ hängen vom Reynolds-Bereich und von der Rohranordnung ab, wie in Tabelle  [2](#tab:zukauskas) gezeigt.



<a id="tab:zukauskas"></a>



<table>
<caption>Tabelle 2: Konstanten der Zukauskas-Korrelation für die Queranströmung von Rohrbündeln.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Re-Bereich</strong></th>
<th colspan="2" style="text-align: center;"><strong>Fluchtend</strong></th>
<th style="text-align: center;"></th>
<th colspan="2" style="text-align: center;"><strong>Versetzt</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;"><span>2-3</span></td>
<td style="text-align: center;"><span class="math inline">\(C_{1}\)</span></td>
<td style="text-align: center;"><span class="math inline">\(m\)</span></td>
<td style="text-align: center;"></td>
<td style="text-align: center;"><span class="math inline">\(C_{1}\)</span></td>
<td style="text-align: center;"><span class="math inline">\(m\)</span></td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\text{Re}&lt;500\)</span></td>
<td style="text-align: center;">0.9</td>
<td style="text-align: center;">0.4</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">1.04</td>
<td style="text-align: center;">0.4</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(500\leq\text{Re}&lt;10^{3}\)</span></td>
<td style="text-align: center;">0.52</td>
<td style="text-align: center;">0.5</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.71</td>
<td style="text-align: center;">0.5</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(10^{3}\leq\text{Re}&lt;2\times10^{5}\)</span></td>
<td style="text-align: center;">0.27</td>
<td style="text-align: center;">0.63</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.35</td>
<td style="text-align: center;">0.63</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\text{Re}\geq2\times10^{5}\)</span></td>
<td style="text-align: center;">0.033</td>
<td style="text-align: center;">0.8</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">0.031</td>
<td style="text-align: center;">0.8</td>
</tr>
</tbody>
</table>



Der Reihenkorrekturfaktor $C_{2}$ berücksichtigt die Anzahl der Rohrreihen $N_{r}$ :



\[
C_{2}\approx0.70+0.30\;\frac{N_{r}}{20}\quad\text{for }N_{r}<20;\quad C_{2}=1\quad\text{for }N_{r}\geq20
\]


Der äußere Wärmeübergangskoeffizient $h_{o}$ \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \] ergibt sich dann zu:



\[
h_{o}=\frac{\text{Nu}\;k_{g}}{D_{o}}
\]


wobei $k_{g}$ die Wärmeleitfähigkeit des Rauchgases \[ $\text{W}/(\text{m}\cdot\text{K})$ \] und $D_{o}$ der Rohraußendurchmesser \[m\] ist.

###### Rippenwirkungsgrad

Für berippte Rohre wird der Wirkungsgrad der Ringrippe $\eta_{f}$ mit der Lösung nach Harper und Brown berechnet:



\[
\eta_{f}=\frac{\tanh(m\,r_{1}\,\phi)}{m\,r_{1}\,\phi}
\]


wobei der Parameter $m$ und die geometrische Korrektur $\phi$ wie folgt definiert sind:



\[
\begin{align}
m & =\sqrt{\frac{2\,h_{o}}{k_{f}\,t_{f}}}\\
\phi & =\left(\frac{r_{2}}{r_{1}}-1\right)\left(1+0.35\ln\frac{r_{2}}{r_{1}}\right)
\end{align}
\]


mit $r_{1}=D_{o}/2$ als Rohraußenradius \[m\], $r_{2}=r_{1}+H_{f}$ als Rippenkopfradius \[m\], $H_{f}$ als Rippenhöhe \[m\], $k_{f}$ als Wärmeleitfähigkeit des Rippenwerkstoffs \[ $\text{W}/(\text{m}\cdot\text{K})$ \] und $t_{f}$ als Rippendicke \[m\].

###### Gesamtwärmedurchgangskoeffizient

Der auf die äußere Oberfläche bezogene Gesamtwärmedurchgangskoeffizient $U$ \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \] ist:



\[
U=\frac{1}{\dfrac{1}{h_{o}\,\eta_{f}}+R_{\text{foul}}+\dfrac{D_{o}}{2k_{w}}\ln\dfrac{D_{o}}{D_{i}}+\dfrac{D_{o}}{D_{i}\,h_{\text{int}}}}
\]


wobei $h_{o}$ der äußere (gasseitige) Wärmeübergangskoeffizient, $\eta_{f}$ der Rippenwirkungsgrad (gleich $1.0$ für glatte Rohre), $R_{\text{foul}}$ der Verschmutzungswiderstand \[ $\text{m}^{2}\cdot\text{K}/\text{W}$ \] (typischerweise $0.0002$ bei sauberem Rauchgas), $k_{w}$ die Wärmeleitfähigkeit der Rohrwand \[ $\text{W}/(\text{m}\cdot\text{K})$ \], $D_{o}$ und $D_{i}$ der Rohraußen- bzw. Rohrinnendurchmesser \[m\] und $h_{\text{int}}$ der innere (prozessseitige) Filmkoeffizient \[ $\text{W}/(\text{m}^{2}\cdot\text{K})$ \] ist.

###### Berechnung der Wärmeleistung

Die in der Konvektionszone übertragene Wärme $Q_{\text{conv}}$ \[W\] beträgt:



\[
Q_{\text{conv}}=U\;A_{\text{eff}}\;\Delta T_{\text{lm}}
\]


wobei $A_{\text{eff}}$ die effektive (rippengewichtete) Oberfläche \[ $\text{m}^{2}$ \] und $\Delta T_{\text{lm}}$ die logarithmische mittlere Temperaturdifferenz für Gegenstrom \[K\] ist:



\[
\Delta T_{\text{lm}}=\frac{\left(T_{g,\text{in}}-T_{p,\text{out}}\right)-\left(T_{g,\text{out}}-T_{p,\text{in}}\right)}{\ln\dfrac{T_{g,\text{in}}-T_{p,\text{out}}}{T_{g,\text{out}}-T_{p,\text{in}}}}
\]


Dabei ist $T_{g,\text{in}}$ die Gaseintrittstemperatur am Konvektionsbündel (gleich $T_{g,\text{out,shield}}$ , dem Austritt der Schockzone) \[K\], $T_{g,\text{out}}$ die Gasaustrittstemperatur \[K\], $T_{p,\text{in}}$ die Eintrittstemperatur des Prozessfluids in die Konvektionszone \[K\] und $T_{p,\text{out}}$ die Temperatur des Prozessfluids beim Austritt aus der Konvektionszone und beim Eintritt in die Strahlungszone \[K\].

##### Modell des Kaminzugs

###### Natürlicher Zug

Der verfügbare Zug $\Delta P_{\text{draft}}$ \[Pa\] des Kamins entsteht durch den Dichteunterschied zwischen der Umgebungsluft und den heißen Rauchgasen:



\[
\Delta P_{\text{draft}}=g\;H_{\text{stack}}\left(\rho_{\text{amb}}-\rho_{fg}\right)
\]


wobei $g=9.81$ $\text{m}/\text{s}^{2}$ die Erdbeschleunigung, $H_{\text{stack}}$ die Kaminhöhe \[m\], $\rho_{\text{amb}}$ die Dichte der Umgebungsluft \[ $\text{kg}/\text{m}^{3}$ \] und $\rho_{fg}$ die Rauchgasdichte bei Kamintemperatur \[ $\text{kg}/\text{m}^{3}$ \] ist, die nach dem idealen Gasgesetz berechnet wird:



\[
\rho_{fg}=\frac{P\;M_{fg}}{R\;T_{\text{stack}}}
\]


wobei $P$ der absolute Druck \[Pa\], $M_{fg}$ die mittlere molare Masse des Rauchgases \[ $\text{kg}/\text{mol}$ \], $R=8.314$ $\text{J}/(\text{mol}\cdot\text{K})$ die universelle Gaskonstante und $T_{\text{stack}}$ die Rauchgastemperatur am Kamin \[K\] ist. Das ideale Gasgesetz ist für die Berechnung der Rauchgas- und Umgebungsluftdichte geeignet, weil diese Gase bei nahezu atmosphärischem Druck und erhöhter Temperatur vorliegen, wobei der Kompressibilitätsfaktor $Z\approx1.000$ ist. Die prozessseitige Dichte wird dagegen aus dem Stoffdatenpaket ermittelt (siehe unten den Abschnitt Prozessseitiger Druckverlust).

###### Druckverluste

Der Druckverlust der Konvektionszone $\Delta P_{\text{conv}}$ \[Pa\] wird mit einem Ansatz über die Euler-Zahl abgeschätzt:



\[
\Delta P_{\text{conv}}=\text{Eu}\;N_{r}\;\frac{\rho_{g}\;V_{\max}^{2}}{2}
\]


wobei $\text{Eu}$ die Euler-Zahl (ungefähr $1.0$ für versetzte und $0.7$ für fluchtende Anordnungen), $N_{r}$ die Anzahl der Rohrreihen, $\rho_{g}$ die Gasdichte bei der mittleren Konvektionstemperatur \[ $\text{kg}/\text{m}^{3}$ \] und $V_{\max}$ die maximale Gasgeschwindigkeit im minimalen Strömungsquerschnitt \[ $\text{m}/\text{s}$ \] ist.

Der Reibungsverlust im Kamin $\Delta P_{\text{stack}}$ \[Pa\] wird mit der Darcy-Weisbach-Gleichung abgeschätzt:



\[
\Delta P_{\text{stack}}=f\;\frac{H_{\text{stack}}}{D_{\text{stack}}}\;\frac{\rho_{fg}\;V_{\text{stack}}^{2}}{2}
\]


wobei $f$ der Darcy-Reibungsbeiwert (typischerweise $0.02$ ), $D_{\text{stack}}$ der Kamininnendurchmesser \[m\], $\rho_{fg}$ die Rauchgasdichte bei Kaminbedingungen \[ $\text{kg}/\text{m}^{3}$ \] und $V_{\text{stack}}$ die Rauchgasgeschwindigkeit im Kamin \[ $\text{m}/\text{s}$ \] ist.

Der resultierende Zug $\Delta P_{\text{net}}$ \[Pa\] beträgt:



\[
\Delta P_{\text{net}}=\Delta P_{\text{draft}}-\Delta P_{\text{conv}}-\Delta P_{\text{rad}}-\Delta P_{\text{stack}}
\]


wobei $\Delta P_{\text{rad}}$ der Druckverlust über die Strahlungskammer ist (typischerweise klein, etwa $5\;\text{Pa}$ bei einem offenen Feuerraum). Ein positiver Wert von $\Delta P_{\text{net}}$ zeigt an, dass das System selbstziehend ist. Bei einem negativen Wert ist ein erzwungener oder induzierter Zug erforderlich.

##### Thermischer Wirkungsgrad

Der gesamte thermische Wirkungsgrad $\eta$ beträgt:



\[
\eta=1-\frac{Q_{\text{stack}}}{Q_{\text{rel}}}-f_{\text{wall}}
\]


wobei $Q_{\text{rel}}$ die gesamte bei der Verbrennung freigesetzte Wärme \[W\], $f_{\text{wall}}$ der relative Wandverlust und der Kaminverlust $Q_{\text{stack}}$ \[W\] ist:



\[
Q_{\text{stack}}=\dot{n}_{fg}\;C_{p,fg}(T_{\text{stack}})\;\left(T_{\text{stack}}-T_{\text{amb}}\right)
\]


wobei $\dot{n}_{fg}$ der gesamte Rauchgas-Molenstrom \[ $\text{mol}/\text{s}$ \], $C_{p,fg}(T_{\text{stack}})$ die mittlere molare Wärmekapazität des Rauchgases bei der Kamintemperatur \[ $\text{J}/(\text{mol}\cdot\text{K})$ \], $T_{\text{stack}}$ die Rauchgasaustrittstemperatur \[K\] und $T_{\text{amb}}$ die Umgebungstemperatur \[K\] ist. Typische thermische Wirkungsgrade gut ausgelegter Prozessöfen liegen je nach Kamintemperatur und Luftüberschuss zwischen $80\%$ und $92\%$ .

##### Emissionen

###### $CO_{2}$ und $SO_{2}$

Diese werden direkt aus der Verbrennungsstöchiometrie berechnet:



\[
\begin{align}
\dot{m}_{\text{CO}_{2}} & =\dot{n}_{\text{CO}_{2}}\;M_{\text{CO}_{2}}\\
\dot{m}_{\text{SO}_{2}} & =\dot{n}_{\text{SO}_{2}}\;M_{\text{SO}_{2}}
\end{align}
\]


wobei $\dot{n}_{\text{CO}_{2}}$ und $\dot{n}_{\text{SO}_{2}}$ die Molenströme aus dem Verbrennungsmodell \[ $\text{mol}/\text{s}$ \] sind, $M_{\text{CO}_{2}}=0.04401$ $\text{kg}/\text{mol}$ die molare Masse von Kohlendioxid und $M_{\text{SO}_{2}}=0.06406$ $\text{kg}/\text{mol}$ die molare Masse von Schwefeldioxid ist.

###### $NO_{x}$

Die Bildung von $\text{NO}_{x}$ wird mit einer empirischen Korrelation abgeschätzt, die die Spitzenflammentemperatur $T_{\text{flame}}$ und die Konzentration des überschüssigen Sauerstoffs $y_{\text{O}_{2}}$ berücksichtigt:



\[
C_{\text{NO}_{x}}\;\text{[mg/Nm}^{3}\text{]}=4.0\times10^{-8}\;\exp\left(0.01\;T_{\text{flame}}\right)\;\sqrt{y_{\text{O}_{2}}\times100}
\]


wobei $T_{\text{flame}}$ die adiabate Flammentemperatur \[K\] und $y_{\text{O}_{2}}$ der Stoffmengenanteil von überschüssigem $\text{O}_{2}$ im Rauchgas ist. Dies ist eine vereinfachte Abschätzung, die für herkömmliche gasbefeuerte Brenner geeignet ist. Für die Leistung von $\text{NO}_{x}$ -armen Brennern sollten Sie Herstellerdaten heranziehen.

###### Prozessseitiger Druckverlust

Der Druckverlust in den Prozessrohren $\Delta P_{\text{process}}$ \[Pa\] wird mit der Darcy-Weisbach-Gleichung unter Berücksichtigung von Korrekturen für Rohrbögen berechnet:



\[
\Delta P_{\text{process}}=f\;\frac{L_{\text{total}}+L_{\text{eq,bends}}}{D_{i}}\;\frac{\rho_{p}\;V_{p}^{2}}{2}
\]


wobei $f$ der Darcy-Reibungsbeiwert, $L_{\text{total}}=L_{\text{tube}}\times N_{\text{passes}}$ die gesamte Rohrlänge \[m\], $L_{\text{eq,bends}}=(N_{\text{passes}}-1)\times30\;D_{i}$ die Ersatzlänge der Rohrbögen \[m\], $D_{i}$ der Rohrinnendurchmesser \[m\], $\rho_{p}$ die Dichte des Prozessfluids \[ $\text{kg}/\text{m}^{3}$ \] aus dem Stoffdatenpaket (Gesamtphasendichte des Prozesseintrittsstroms), $V_{p}$ die Geschwindigkeit des Prozessfluids in den Rohren \[ $\text{m}/\text{s}$ \], $L_{\text{tube}}$ die effektive Rohrlänge pro Durchgang \[m\] und $N_{\text{passes}}$ die Anzahl der Durchgänge des Prozessfluids durch den Ofen ist. Die Geschwindigkeit des Prozessfluids wird berechnet als:



\[
V_{p}=\frac{\dot{m}_{p}}{\rho_{p}\;A_{\text{flow}}}
\]


wobei $\dot{m}_{p}$ der gesamte Massenstrom des Prozesses \[ $\text{kg}/\text{s}$ \] und $A_{\text{flow}}=N_{\text{tubes/pass}}\;\pi\;D_{i}^{2}/4$ die gesamte durchströmte Querschnittsfläche pro Durchgang \[ $\text{m}^{2}$ \] ist. Die Verwendung der Dichte aus dem Stoffdatenpaket stellt eine korrekte Abschätzung des Druckverlusts sowohl für flüssige als auch für gasförmige Prozessfluide sicher, auch bei Hochdruck- oder überkritischen Anwendungen, bei denen das ideale Gasgesetz ungenau wäre.

##### Lösungsalgorithmus

Das gesamte Berechnungsverfahren umfasst die folgenden Schritte:

1.  Lesen Sie die Eigenschaften des Prozesseintrittsstroms und des Brennstoffeintrittsstroms (Temperatur, Druck, Durchfluss, Zusammensetzung) ein.

2.  Schätzen Sie abhängig vom Betriebsmodus den Brennstoffdurchfluss oder die Austrittstemperatur ab.

3.  Berechnen Sie die Verbrennungsstöchiometrie, die freigesetzte Wärme $Q_{\text{rel}}$ und die adiabate Flammentemperatur $T_{\text{flame}}$ .

4.  Nehmen Sie eine anfängliche Aufteilung der Wärmeleistung auf Strahlung und Konvektion an ( $70/30$ ).

5.  Iterieren Sie das Modell der Strahlungszone, um die Feuerbrückentemperatur $T_{bw}$ zu bestimmen.

6.  Berechnen Sie die Wärmeleistung der Schockzone $Q_{\text{shield}}$ und die Gasaustrittstemperatur $T_{g,\text{out,shield}}$ .

7.  Berechnen Sie die Wärmeleistung der Konvektionszone $Q_{\text{conv}}$ , die Gasaustrittstemperatur $T_{g,\text{out}}$ und den Gesamtkoeffizienten $U$ .

8.  Aktualisieren Sie die Aufteilung der Wärmeleistung und die Zwischentemperatur des Prozesses und wiederholen Sie ab Schritt 5, bis Konvergenz erreicht ist (Temperaturänderung $<0.5\;\text{K}$ zwischen den Iterationen).

9.  Berechnen Sie den Zug $\Delta P_{\text{net}}$ , die Emissionen ( $\dot{m}_{\text{CO}_{2}}$ , $\dot{m}_{\text{SO}_{2}}$ , $C_{\text{NO}_{x}}$ ) und den thermischen Wirkungsgrad $\eta$ .

10. Aktualisieren Sie alle Austrittsströme.

Die Konvergenz wird typischerweise nach $10$ – $30$ äußeren Iterationen erreicht, wobei zur Stabilisierung ein Unterrelaxationsfaktor von $0.4$ verwendet wird.

##### Eingabeparameter



<a id="tab:radiant_params"></a>



| **Parameter** | **Beschreibung** | **Einheit** |
|:---|:---|:--:|
| Length | Innere Kammerlänge | m |
| Width | Innere Kammerbreite | m |
| Height | Innere Kammerhöhe | m |
| TubeOuterDiameter | Rohraußendurchmesser ($D_{o}$) | m |
| TubeWallThickness | Rohrwanddicke | m |
| TubeEffectiveLength | Beheizte Rohrlänge ($L_{t}$) | m |
| NumberOfTubes | Gesamtzahl der Rohre in der Strahlungszone ($N_{t}$) | – |
| NumberOfPasses | Durchgänge des Prozessfluids ($N_{\text{passes}}$) | – |
| TubePitch | Achsabstand ($S$) | m |
| TubeToWallDistance | Abstand von der Rohrmitte zur feuerfesten Wand | m |
| TubeThermalConductivity | Wärmeleitfähigkeit des Rohrwerkstoffs ($k_{w}$) | $\text{W}/(\text{m}\cdot\text{K})$ |
| TubeEmissivity | Emissionsgrad der oxidierten Rohroberfläche ($\varepsilon_{t}$) | – |
| RefractoryEmissivity | Emissionsgrad der feuerfesten Wand | – |
| RefractoryThickness | Dicke der feuerfesten Auskleidung | m |

Tabelle 3: Geometrieparameter der Strahlungszone.





<a id="tab:convection_params"></a>



| **Parameter** | **Beschreibung** | **Einheit** |
|:---|:---|:--:|
| TubeOuterDiameter | Rohraußendurchmesser ($D_{o}$) | m |
| TubeWallThickness | Rohrwanddicke | m |
| TubeEffectiveLength | Rohrlänge | m |
| NumberOfTubes | Gesamtzahl der Rohre | – |
| NumberOfRows | Rohrreihen senkrecht zur Gasströmung ($N_{r}$) | – |
| NumberOfPasses | Durchgänge des Prozessfluids | – |
| TransversePitch | Teilung senkrecht zur Gasströmung ($S_{T}$) | m |
| LongitudinalPitch | Teilung entlang der Gasströmung ($S_{L}$) | m |
| Arrangement | Fluchtend oder versetzt | – |
| FinType | Glatt, Vollrippe oder gezackte Rippe | – |
| FinHeight | Rippenhöhe ab Rohroberfläche ($H_{f}$) | m |
| FinThickness | Rippendicke ($t_{f}$) | m |
| FinDensity | Rippen pro Längeneinheit | $1/\text{m}$ |
| FinThermalConductivity | Wärmeleitfähigkeit des Rippenwerkstoffs ($k_{f}$) | $\text{W}/(\text{m}\cdot\text{K})$ |

Tabelle 4: Geometrieparameter der Konvektionszone.





<a id="tab:stack_params"></a>



| **Parameter** | **Beschreibung** | **Einheit** |
|:---|:---|:--:|
| StackHeight | Kaminhöhe ($H_{\text{stack}}$) | m |
| StackInnerDiameter | Kamininnendurchmesser ($D_{\text{stack}}$) | m |
| AmbientTemperature | Temperatur der Umgebungsluft ($T_{\text{amb}}$) | K |
| AmbientPressure | Atmosphärendruck ($P$) | Pa |
| ExcessAir | Relativer Luftüberschuss ($e_{a}$, zum Beispiel $0.15=15\%$) | – |
| WallHeatLossFraction | Wärmeverlust als Anteil von $Q_{\text{rel}}$ ($f_{\text{wall}}$) | – |
| DraftType | Natürlicher, erzwungener oder induzierter Zug | – |

Tabelle 5: Kamin und allgemeine Betriebsparameter.



##### Ausgangsvariablen

Das Modell meldet die folgenden Ergebnisse: gesamte aufgenommene Wärmeleistung $Q_{\text{total}}$ \[W\], thermischer Wirkungsgrad $\eta$ \[ $\%$ \], Brennstoffverbrauch \[ $\text{kg}/\text{s}$ \], Feuerbrückentemperatur $T_{bw}$ \[K\], mittlere und maximale Rohrwandtemperatur $T_{\text{skin}}$ und $T_{\text{skin,max}}$ \[K\], mittlere und maximale Wärmestromdichte $\dot{q}_{\text{avg}}$ und $\dot{q}_{\max}$ \[ $\text{W}/\text{m}^{2}$ \], Rauchgasaustrittstemperatur $T_{g,\text{out}}$ \[K\], verfügbarer und resultierender Zug $\Delta P_{\text{draft}}$ und $\Delta P_{\text{net}}$ \[Pa\], Rauchgasgeschwindigkeit im Kamin $V_{\text{stack}}$ \[ $\text{m}/\text{s}$ \], $\text{CO}_{2}$ -Emissionsrate $\dot{m}_{\text{CO}_{2}}$ \[ $\text{kg}/\text{h}$ \], $\text{SO}_{2}$ -Emissionsrate $\dot{m}_{\text{SO}_{2}}$ \[ $\text{g}/\text{h}$ \], $\text{NO}_{x}$ -Konzentration $C_{\text{NO}_{x}}$ \[ $\text{mg}/\text{Nm}^{3}$ \] und das vollständige Temperaturprofil über alle Zonen.

#### Zeolith-Adsorber

##### Überblick

Der **Zeolith-Adsorber** (*Zeolite Adsorber*) ist eine universell einsetzbare Grundoperation für die Adsorption in der Gasphase, die die Trennung von Mehrkomponenten-Gasgemischen an Zeolith (oder anderen mikroporösen) Adsorbentien modelliert. Das Modell unterstützt zwei Betriebsarten:

- **Gleichgewichtsmodus**: eine stationäre Shortcut-Berechnung, die auf der Arbeitskapazität bei vorgegebenen Adsorptions- und Desorptions- bedingungen beruht.

- **PSA-Zyklus** (*PSA Cycle*): ein vereinfachter vierstufiger Skarstrom-Zyklus für die Druckwechsel- (oder Temperaturwechsel-) Adsorption, der über den Zyklus gemittelte Ströme von Raffinat und Desorbat liefert.

Es stehen drei Familien von Isothermen zur Verfügung: Langmuir mit einem Platz, Langmuir mit zwei Plätzen (DSL) und Freundlich. Die Konkurrenz mehrerer Komponenten wird über die erweiterten (kompetitiven) Mischungsregeln von Langmuir und DSL behandelt.

##### Topologie der Ströme

Die Grundoperation hat die folgenden Anschlüsse:







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Feed Gas In | Eintritt (Stoffstrom) | Zulaufstrom des Gasgemisches |
| Raffinate Out | Austritt (Stoffstrom) | Weniger oder nicht adsorbiertes Produkt |
| Desorbate Out | Austritt (Stoffstrom) | Adsorbiertes Produkt (Regeneriergas) |



##### Isothermenmodelle {#sec:isotherms}

Alle Isothermenberechnungen verwenden den Partialdruck $p_i = y_i P$ als unabhängige Variable, wobei $y_i$ der Stoffmengenanteil der Komponente $i$ und $P$ der Gesamtdruck ist. Die Beladungen werden in mol kg$^{-1}$ (mol Adsorbat je kg trockenem Adsorbens) angegeben.

###### Temperaturabhängigkeit der Affinitätskonstanten

Für die Langmuir- und DSL-Modelle folgt die Affinitätskonstante einer van’t Hoff-Beziehung:


<a id="eq:vantHoff"></a>

\[
b_i(T) = b_{0,i} \exp\!\left(\frac{\Delta H_i}{R T}\right)\tag{1}
\]


Dabei ist $b_{0,i}$ der präexponentielle Faktor (Pa$^{-1}$), $\Delta H_i > 0$ die isostere Adsorptionswärme (J mol$^{-1}$, Vorzeichenkonvention: positiv für exotherme Adsorption), $R = 8.314$ J mol$^{-1}$ K$^{-1}$ die universelle Gaskonstante und $T$ die absolute Temperatur (K). Diese Konvention stellt sicher, dass $b_i$ mit sinkender Temperatur zunimmt, was für die Physisorption physikalisch korrekt ist.

###### Single-Site-Langmuir (SSL)

Die Single-Site-Langmuir-Isotherme einer Reinkomponente lautet


<a id="eq:langmuir_pure"></a>

\[
q_i = \frac{q_{\mathrm{sat},i}\, b_i(T)\, p_i}
               {1 + b_i(T)\, p_i}\tag{2}
\]


wobei $q_{\mathrm{sat},i}$ (mol kg$^{-1}$) die Sättigungskapazität ist.

Für ein Mehrkomponentengemisch wird die Mischungsregel des **erweiterten Langmuir-Modells** angewendet:


<a id="eq:langmuir_multi"></a>

\[
q_i = \frac{q_{\mathrm{sat},i}\, b_i(T)\, p_i}
               {1 + \displaystyle\sum_{j=1}^{N} b_j(T)\, p_j}\tag{3}
\]


Dieser Ausdruck ist nur dann thermodynamisch konsistent (er erfüllt die Gibbs–Duhem-Gleichung), wenn alle Sättigungskapazitäten gleich sind. Für ungleiche $q_{\mathrm{sat}}$-Werte wird er als praktische Näherung verwendet.

###### Dual-Site-Langmuir (DSL)

Zeolithe weisen häufig zwei strukturell verschiedene Adsorptionsplätze auf (z. B. Kationenplätze und Fensterplätze im Zeolith 5A oder Käfig- und Fensterplätze im Zeolith 13X). Die DSL-Isotherme einer Reinkomponente lautet


<a id="eq:DSL_pure"></a>

\[
q_i = \frac{q_{\mathrm{sat}1,i}\, b_{1,i}(T)\, p_i}
               {1 + b_{1,i}(T)\, p_i}
        + \frac{q_{\mathrm{sat}2,i}\, b_{2,i}(T)\, p_i}
               {1 + b_{2,i}(T)\, p_i}\tag{4}
\]


Für ein Gemisch wird jeder Platztyp als unabhängig behandelt, und die Mischungsregel des kompetitiven Langmuir-Modells wird für jeden Platz einzeln angewendet:


<a id="eq:DSL_multi"></a>

\[
q_i = \frac{q_{\mathrm{sat}1,i}\, b_{1,i}(T)\, p_i}
               {1 + \displaystyle\sum_j b_{1,j}(T)\, p_j}
        + \frac{q_{\mathrm{sat}2,i}\, b_{2,i}(T)\, p_i}
               {1 + \displaystyle\sum_j b_{2,j}(T)\, p_j}\tag{5}
\]


###### Freundlich

Die Freundlich-Isotherme ist ein empirischer Potenzansatz:


<a id="eq:freundlich"></a>

\[
q_i = K_i\, p_i^{1/n_i}\tag{6}
\]


wobei $K_i$ (mol kg$^{-1}$ Pa$^{-1/n}$) der Freundlich-Vorfaktor und $n_i > 0$ der Heterogenitätsindex ist. Für $n_i > 1$ ist die Isotherme sublinear (konkav), was für heterogene Oberflächen typisch ist. Weil für die Freundlich-Isotherme keine strenge IAST-Erweiterung verfügbar ist, wird für Gemische eine additive (unabhängige) Näherung verwendet; sie gilt nur dann, wenn die Konkurrenz zwischen den Komponenten schwach ist.

###### Hinweis zur Temperaturabhängigkeit

Die aktuelle Implementierung behandelt $K_i$ als temperaturunabhängig. Wenn Sie Temperatureffekte berücksichtigen müssen, geben Sie $K_i$-Werte vor, die bei der gewünschten Betriebstemperatur gemessen wurden.

##### Arbeitskapazität {#sec:working_capacity}

Die *Arbeitskapazität* (oder *Delta-Kapazität*) ist die Differenz der Gleichgewichtsbeladung zwischen den Adsorptions- und den Desorptionsbedingungen:


<a id="eq:working_capacity"></a>

\[
\Delta q_i = q_i(T_{\mathrm{ads}}, p_i^{\mathrm{ads}})
               - q_i(T_{\mathrm{des}}, p_i^{\mathrm{des}})\tag{7}
\]


wobei die Desorptionspartialdrücke näherungsweise durch


<a id="eq:des_partial"></a>

\[
p_i^{\mathrm{des}} = y_i^{\mathrm{feed}}\, P_{\mathrm{des}}\tag{8}
\]


gegeben sind. Dabei wird angenommen, dass die Stoffmengenanteile des Zulaufs während der Regeneration unverändert bleiben. Diese Näherung ist für verdünnte Systeme und für PSA-Prozesse mit schneller Druckentlastung am genauesten.

##### Gleichgewichtsmodus (Kurzverfahren) {#sec:equilibrium_mode}

Im Gleichgewichtsmodus rechnet das Modell die Arbeitskapazität des Zyklus mithilfe der Zykluszeit $t_{\mathrm{cyc}}$ (s) als Zeitbasis in einen äquivalenten stationären Molenstrom der adsorbierten Komponenten um:


<a id="eq:ads_flow"></a>

\[
\dot{n}_{i}^{\mathrm{ads}} = \frac{\Delta q_i\, M_{\mathrm{ads}}}
                                       {t_{\mathrm{cyc}}}\tag{9}
\]


wobei $M_{\mathrm{ads}}$ (kg) die gesamte Adsorbensmasse ist.

Der Raffinatstrom vor der Spülkorrektur beträgt


<a id="eq:raff_gross"></a>

\[
\dot{n}_{i}^{\mathrm{raff,0}} = \dot{n}_{i}^{\mathrm{feed}}
                                  - \dot{n}_{i}^{\mathrm{ads}}\tag{10}
\]


Ein Anteil $\phi_{\mathrm{purge}}$ des Netto-Raffinats wird als Spülgas zurückgeführt, um die Regeneration zu unterstützen. Die endgültigen Raffinat- und Desorbatströme sind


<a id="eq:raff_net"></a><a id="eq:des_flow"></a>

\[
\begin{align}
    \dot{n}_{i}^{\mathrm{raff}} &= \dot{n}_{i}^{\mathrm{raff,0}}
                                 \left(1 - \phi_{\mathrm{purge}}\right)
    \tag{11}\\[4pt]
    \dot{n}_{i}^{\mathrm{des}}  &= \dot{n}_{i}^{\mathrm{ads}}
                                 + \phi_{\mathrm{purge}}\,
                                   \dot{n}_{i}^{\mathrm{raff,0}}
    \tag{12}
\end{align}
\]


Eine physikalische Randbedingung stellt sicher, dass der adsorbierte Strom den Zulaufstrom nicht überschreiten kann ($\dot{n}_{i}^{\mathrm{ads}} \le \dot{n}_{i}^{\mathrm{feed}}$).

##### PSA-Zyklus-Modus {#sec:psa_mode}

Der Modus PSA-Zyklus (*PSA Cycle*) simuliert einen vereinfachten vierstufigen **Skarstrom-Zyklus** , der im lokalen Gleichgewicht abläuft (Näherung mit scharfer Front). Die vier Schritte und ihre Massenbilanzen werden im Folgenden beschrieben. Alle Stoffmengen beziehen sich auf ein einzelnes Bett; die zyklusgemittelten Ströme erhält man, indem man durch $t_{\mathrm{cyc}}$ teilt.

Die Zykluszeit wird wie folgt aufgeteilt. Sei $f_{\mathrm{press}}$ der Anteil des Zyklus, der dem Druckaufbau zugewiesen ist; die verbleibende Zeit wird zu gleichen Teilen auf Adsorption/Zulauf und auf Druckentlastung plus Spülung verteilt:


\[
\begin{align*}
    t_{\mathrm{press}} &= f_{\mathrm{press}}\, t_{\mathrm{cyc}} \\
    t_{\mathrm{feed}}  &= \tfrac{1}{2}(1 - f_{\mathrm{press}})\, t_{\mathrm{cyc}} \\
    t_{\mathrm{blow}}  &= t_{\mathrm{purge}}
                        = \tfrac{1}{4}(1 - f_{\mathrm{press}})\, t_{\mathrm{cyc}}
\end{align*}
\]


###### Schritt 1: Druckaufbau

Das Bett wird mit Raffinatgas (am Produktende) von $P_{\mathrm{des}}$ auf $P_{\mathrm{ads}}$ aufgedrückt. Die insgesamt verbrauchte Stoffmenge beträgt


<a id="eq:pressurisation"></a>

\[
\Delta n_{\mathrm{press}}
        = \underbrace{\frac{V_{\mathrm{void}}(P_{\mathrm{ads}}-P_{\mathrm{des}})}{Z\,R\,T_{\mathrm{ads}}}}_{\text{void filling}}
        + \underbrace{f_{\mathrm{press}} \sum_i \Delta q_i\, M_{\mathrm{ads}}}_{\text{adsorbent loading}}\tag{13}
\]


wobei $Z$ der Realgasfaktor bei den Adsorptionsbedingungen ist, abgeleitet aus der molaren Dichte des Stoffdatenpakets: $Z = P_{\mathrm{ads}} / (\rho_{\mathrm{mol}}\, R\, T_{\mathrm{ads}})$. Dabei ist $V_{\mathrm{void}} = V_{\mathrm{bed}}\,\varepsilon$ das Leervolumen des Betts (m$^3$) und $\varepsilon$ der Lückengrad. Das Bettvolumen ist


<a id="eq:bed_volume"></a>

\[
V_{\mathrm{bed}} = \frac{M_{\mathrm{ads}}}{\rho_{\mathrm{bulk}}(1-\varepsilon)}\tag{14}
\]


Während dieses Schritts wird kein Produkt entnommen.

###### Schritt 2: Zulauf und Adsorption

Das Zulaufgas strömt bei $P_{\mathrm{ads}}$ in das Bett. Die schwere (stärker adsorbierte) Komponente beladet das Adsorbens, und das leichte Produkt verlässt das Bett als Raffinat. Die je Komponente in diesem Schritt adsorbierte Stoffmenge beträgt


<a id="eq:adsorption_step"></a>

\[
\Delta n_{i}^{\mathrm{feed}} = \frac{1-f_{\mathrm{press}}}{2}
                                   \Delta q_i\, M_{\mathrm{ads}}\tag{15}
\]


Das Raffinat je Komponente aus diesem Schritt ist


<a id="eq:raff_step"></a>

\[
\Delta n_{i}^{\mathrm{raff}} = \max\!\left(0,\;
        \dot{n}_{i}^{\mathrm{feed}}\, t_{\mathrm{feed}}
        - \Delta n_{i}^{\mathrm{feed}}\right)\tag{16}
\]


###### Schritt 3: Druckentlastung

Der Druck sinkt im Gleichstrom von $P_{\mathrm{ads}}$ auf $P_{\mathrm{des}}$. Das freigesetzte Gas besteht aus dem Gas im Leerraum und dem desorbierten Adsorbat. Die Hälfte der Arbeitskapazität wird diesem Schritt zugerechnet:


<a id="eq:blowdown_void"></a><a id="eq:blowdown_des"></a>

\[
\begin{align}
    \Delta n_{\mathrm{void}}^{\mathrm{blow}}
        &= \frac{V_{\mathrm{void}}(P_{\mathrm{ads}}-P_{\mathrm{des}})}{Z\,R\,T_{\mathrm{des}}}
    \tag{17}\\[4pt]
    \Delta n_{i}^{\mathrm{des,blow}}
        &= \tfrac{1}{2}\,\Delta q_i\, M_{\mathrm{ads}}
    \tag{18}
\end{align}
\]


Der Abstrom der Druckentlastung wird dem Desorbatstrom zugeschlagen.

###### Schritt 4: Spülung

Ein Anteil $\phi_{\mathrm{purge}}$ des Netto-Raffinatstroms wird im Gegenstrom bei $P_{\mathrm{des}}$ durch das Bett geleitet, um restliches Adsorbat auszutreiben. Die verbleibende Hälfte der Arbeitskapazität wird in diesem Schritt desorbiert. Das Spülabgas (Spülgas $+$ desorbiertes Gas) bildet einen Teil des Desorbatstroms.

###### Zyklusgemittelte Massenbilanz

Die zyklusgemittelten Molenströme (mol s$^{-1}$), die an die DWSIM-Ströme zurückgegeben werden, sind:


<a id="eq:des_avg"></a><a id="eq:raff_avg"></a>

\[
\begin{align}
    \dot{n}_{i}^{\mathrm{des}} &=
        \frac{\Delta n_{i}^{\mathrm{blow}} + \Delta n_{i}^{\mathrm{purge,out}}}
             {t_{\mathrm{cyc}}}
    \tag{19}\\[4pt]
    \dot{n}_{i}^{\mathrm{raff}} &=
        \max\!\left(0,\;\frac{\Delta n_{i}^{\mathrm{raff}}}{t_{\mathrm{cyc}}}
        - \frac{\Delta n_{\mathrm{press}}}{t_{\mathrm{cyc}}}\,y_i
        - \phi_{\mathrm{purge}}\,\dot{n}_{i}^{\mathrm{raff}}\right)
    \tag{20}
\end{align}
\]


wobei der Druckaufbauanteil im Verhältnis der Stoffmengenanteile des Zulaufs auf den Raffinatstrom verteilt wird.

##### Kennzahlen der Trennleistung

Das Modell gibt die folgenden Kennzahlen für die am stärksten adsorbierte (*Schlüssel-*)Komponente $k$ aus:



<a id="eq:recovery"></a><a id="eq:purity_des"></a><a id="eq:purity_raff"></a>

\[
\begin{align}
    \text{Recovery} &= \frac{\dot{n}_k^{\mathrm{des}}}
                            {\dot{n}_k^{\mathrm{feed}}}
    \tag{21}\\[6pt]
    \text{Purity (desorbate)} &= \frac{\dot{n}_k^{\mathrm{des}}}
                                      {\displaystyle\sum_i \dot{n}_i^{\mathrm{des}}}
    \tag{22}\\[6pt]
    \text{Purity (raffinate)} &= \frac{\dot{n}_k^{\mathrm{raff}}}
                                      {\displaystyle\sum_i \dot{n}_i^{\mathrm{raff}}}
    \tag{23}
\end{align}
\]


##### Druckverlust (Ergun-Gleichung) {#sec:pressure_drop}

Wenn die Geometrieparameter des Betts (Behälterdurchmesser, Bettlänge, Partikeldurchmesser, Partikelsphärizität) angegeben sind, berechnet das Modell den Druckverlust über das Festbett mit der **Ergun-Gleichung** :


<a id="eq:ergun"></a>

\[
\frac{\Delta P}{L}
    = \frac{150\,\mu\,u\,(1-\varepsilon)^2}
           {\varphi^2\,d_p^2\,\varepsilon^3}
    + \frac{1.75\,\rho\,u^2\,(1-\varepsilon)}
           {\varphi\,d_p\,\varepsilon^3}\tag{24}
\]


wobei $L$ (m) die Bettlänge, $\mu$ (Pa s) die dynamische Viskosität des Gases, $u$ (m s$^{-1}$) die Leerrohrgeschwindigkeit, $\varepsilon$ der Lückengrad des Betts, $\varphi$ die Sphärizität der Partikel, $d_p$ (m) der mittlere Partikeldurchmesser und $\rho$ (kg m$^{-3}$) die Gasdichte ist.

Der erste Term steht für die viskosen Verluste (Blake–Kozeny), der zweite Term für die Trägheitsverluste (Burke–Plummer). Der gesamte Druckverlust beträgt


<a id="eq:dp_total"></a>

\[
\Delta P = \frac{\Delta P}{L}\, L\tag{25}
\]


Die Leerrohrgeschwindigkeit wird *je Bett* aus dem gesamten Zulaufstrom berechnet, geteilt durch die Anzahl der parallelen Betten $N_{\mathrm{beds}}$:


<a id="eq:superficial_vel"></a>

\[
u = \frac{Q_{\mathrm{vol}}}{A_{\mathrm{cross}}}
    \;,\qquad
    Q_{\mathrm{vol}} = \frac{\dot{m}_{\mathrm{total}}}
                            {\rho\, N_{\mathrm{beds}}}
    \;,\qquad
    A_{\mathrm{cross}} = \frac{\pi}{4}\,D^2\tag{26}
\]


wobei $D$ (m) der Behälterdurchmesser, $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) der gesamte Massenstrom und $\rho$ (kg m$^{-3}$) die Gasdichte ist, die aus dem Stoffdatenpaket (Dampfphase) stammt.

Der Austrittsdruck (Raffinat) wird auf $P_{\mathrm{raff}} = P_{\mathrm{ads}} - \Delta P$ gesetzt, mit einer Untergrenze von 1 kPa. Wenn ein Geometrieparameter null oder nicht gesetzt ist, wird der Druckverlust als null angenommen, und der Austrittsdruck ist gleich dem Eintrittsdruck.

###### Geometrieparameter des Betts







| **Parameter**       | **Symbol**  | **SI-Einheit** | **Standard** |
|:--------------------|:------------|:---------------|:-------------|
| Behälterdurchmesser | $D$       | m              | 1.0          |
| Bettlänge           | $L$       | m              | 3.0          |
| Partikeldurchmesser | $d_p$     | m              | 0.002        |
| Partikelsphärizität | $\varphi$ | –              | 1.0          |



##### Abschätzung der Adsorptionswärme

Eine näherungsweise Wärmeleistung der Adsorption wird aus den isosteren Wärmen und den zyklusgemittelten adsorbierten Strömen berechnet:


<a id="eq:heat_ads"></a>

\[
\dot{Q}_{\mathrm{ads}} = \sum_i \dot{n}_i^{\mathrm{ads}}\,\Delta H_i\tag{27}
\]


Diese Abschätzung berücksichtigt nicht die fühlbare Wärme, die bei der TSA-Regeneration zum Aufheizen des Betts nötig ist. Für strenge Energiebilanzen wird ein detailliertes dynamisches Modell empfohlen.

Bei einer Temperaturwechseladsorption nimmt das Raffinat diese Wärme auf: Seine Enthalpie ist die Enthalpie des Zulaufs plus $\dot{Q}_{\mathrm{ads}}$, und die Regenerationswärme wird von außen zugeführt. Bei einer Druckwechseladsorption laufen Adsorption und Desorption bei derselben Temperatur ab. Deshalb nimmt die Desorption über einen Zyklus die Wärme wieder aus dem Bett auf, und Raffinat und Desorbat verlassen das Bett beide mit der Adsorptionstemperatur.

##### Modellparameter {#sec:parameters}

###### Bettparameter







| **Parameter**     | **Symbol**               | **SI-Einheit** | **Standard** |
|:------------------|:-------------------------|:---------------|:-------------|
| Adsorbensmasse    | $M_{\mathrm{ads}}$     | kg             | 1000         |
| Lückengrad        | $\varepsilon$          | –              | 0.40         |
| Schüttdichte      | $\rho_{\mathrm{bulk}}$ | kg m$^{-3}$  | 700          |
| Anzahl der Betten | $N_{\mathrm{beds}}$    | –              | 2            |



###### Zyklusparameter







| **Parameter** | **Symbol** | **Einheit** | **Standard** |
|:---|:---|:---|:---|
| Zykluszeit | $t_{\mathrm{cyc}}$ | s | 600 |
| Spülanteil | $\phi_{\mathrm{purge}}$ | – | 0.10 |
| Zeitanteil des Druckaufbaus | $f_{\mathrm{press}}$ | – | 0.10 |
| Adsorptionsdruck | $P_{\mathrm{ads}}$ | Pa | (aus dem Zulaufstrom) |
| Desorptionsdruck | $P_{\mathrm{des}}$ | Pa | 20 000 |
| Adsorptionstemperatur | $T_{\mathrm{ads}}$ | K | (aus dem Zulaufstrom) |
| Desorptionstemperatur | $T_{\mathrm{des}}$ | K | 423.15 |



###### Isothermenparameter (je Komponente)







| **Parameter** | **Symbol** | **Anwendbares Modell** | **Einheit** |  |
|:---|:---|:---|:---|:---|
| Sättigungskapazität (Platz 1) | $q_{\mathrm{sat}1}$ | SSL, DSL | mol kg$^{-1}$ |  |
| Präexp. Affinität (Platz 1) | $b_{0,1}$ | SSL, DSL | Pa$^{-1}$ |  |
| Isostere Wärme (Platz 1) | $\Delta H_1$ | SSL, DSL | J mol$^{-1}$ |  |
| Sättigungskapazität (Platz 2) | $q_{\mathrm{sat}2}$ | nur DSL | mol kg$^{-1}$ |  |
| Präexp. Affinität (Platz 2) | $b_{0,2}$ | nur DSL | Pa$^{-1}$ |  |
| Isostere Wärme (Platz 2) | $\Delta H_2$ | nur DSL | J mol$^{-1}$ |  |
| Freundlich-Vorfaktor | $K$ | Freundlich | mol kg$^{-1}$ Pa$^{-1/n}$ |  |
| Freundlich-Exponent | $n$ | Freundlich | – |  |



##### Integrierte Zeolith-Voreinstellungen

Als Ausgangspunkt werden Richtwerte für Langmuir- und DSL-Parameter gängiger Zeolith–Gas-Systeme als Voreinstellungen bereitgestellt. Diese Werte stammen aus der veröffentlichten Literatur und sollten durch experimentelle Daten ersetzt werden, bevor Sie Ingenieurberechnungen durchführen.







| **Voreinstellung** | **Porengröße** | **Zieltrennung** |
|:---|:---|:---|
| Zeolith 3A | $\approx 3$ Å | Wasserentfernung (ungesättigte Kohlenwasserstoffe) |
| Zeolith 4A | $\approx 4$ Å | Allgemeine Trocknung, CO$_2$-Entfernung |
| Zeolith 5A | $\approx 5$ Å | O$_2$/N$_2$-Luftzerlegung |
| Zeolith 13X | $\approx 10$ Å | CO$_2$/CH$_4$-Biogasaufbereitung |



##### Annahmen und Einschränkungen

1.  **Lokales Gleichgewicht**: Das Modell nimmt an, dass sich zwischen der Gasphase und der adsorbierten Phase augenblicklich ein Gleichgewicht einstellt (unendlich hohe Stofftransportgeschwindigkeit). Reale Kolonnen weisen dispersive Stofftransportzonen auf; das Ergebnis des Kurzverfahrens entspricht der bestmöglichen Leistung bei gegebenen Gleichgewichtsdaten.

2.  **Zyklusmittel im stationären Zustand**: Der Modus PSA-Zyklus (*PSA Cycle*) wandelt einen zyklischen Prozess in äquivalente stationäre Ströme um. Die momentanen Konzentrationsprofile innerhalb eines Zyklus werden nicht aufgelöst.

3.  **Realgas im Leerraum**: Der Bestand im Leerraum verwendet den Realgasfaktor $Z$, der aus der molaren Dichte des Stoffdatenpakets bei den Adsorptionsbedingungen abgeleitet wird. Derselbe Wert $Z$ wird näherungsweise auch bei den Desorptionsbedingungen angesetzt.

4.  **Vereinfachte Desorptionszusammensetzung**: Die Desorptionspartialdrücke werden näherungsweise aus den Stoffmengenanteilen des Zulaufs bestimmt ([8](#eq:des_partial)). In Wirklichkeit ist das Desorbat an der schweren Komponente angereichert; eine strengere Behandlung erfordert, die Stoffbilanz der Kolonne iterativ zu lösen.

5.  **Isotherme Betriebsweise**: Bei PSA-Berechnungen wird die Betttemperatur konstant gehalten. Die Wärmeeffekte der Adsorption und Desorption werden nicht in die Energiebilanz zurückgeführt; sie werden gesondert als $\dot{Q}_{\mathrm{ads}}$ ([27](#eq:heat_ads)) ausgewiesen.

6.  **Ergun-Druckverlust**: Der Druckverlust wird mit der Ergun-Gleichung ([24](#eq:ergun)) abgeschätzt, wobei Dichte und Viskosität des Gases aus dem Stoffdatenpaket stammen. Die Berechnung nimmt eine gleichmäßige, isotherme einphasige Gasströmung durch ein homogenes Festbett an.

##### Numerisches Lösungsverfahren

1.  Bestimmen Sie die Bedingungen des Zulaufstroms: $T$, $P$, $\{y_i\}$, $\dot{n}_{\mathrm{total}}$.

2.  Gleichen Sie die Liste der Isothermendaten der Komponenten mit der Komponentenliste des Zulaufstroms ab.

3.  Berechnen Sie die Partialdrücke $p_i = y_i P_{\mathrm{ads}}$.

4.  Berechnen Sie die Gleichgewichtsbeladungen bei den Adsorptionsbedingungen $q_i^{\mathrm{ads}}$ mit der gewählten Isotherme ([3](#eq:langmuir_multi), [5](#eq:DSL_multi) oder [6](#eq:freundlich)).

5.  Berechnen Sie die Gleichgewichtsbeladungen bei den Desorptionsbedingungen $q_i^{\mathrm{des}}$.

6.  Berechnen Sie die Arbeitskapazitäten $\Delta q_i$ ([7](#eq:working_capacity)).

7.  Ermitteln Sie die molare Gasdichte $\rho_{\mathrm{mol}}$ aus der Dampfphasendichte des Stoffdatenpakets und den Massen- und Molenströmen des Zulaufs. Leiten Sie $Z = P/({\rho_{\mathrm{mol}}\,R\,T})$ für die Berechnungen im Leerraum ab.

8.  *Gleichgewichtsmodus:* Wenden Sie [9](#eq:ads_flow)–[12](#eq:des_flow) an.\
    *Modus PSA-Zyklus:* Führen Sie die vier Skarstrom-Schritte aus und berechnen Sie die zyklusgemittelten Ströme ([13](#eq:pressurisation)–[20](#eq:raff_avg)).

9.  Berechnen Sie den Druckverlust des Betts mit der Ergun-Gleichung ([24](#eq:ergun)), falls Geometrieparameter angegeben sind.

10. Setzen Sie Temperaturen, Drücke und Molenströme der Austrittsströme. Der Raffinatdruck wird um $\Delta P$ verringert.

11. Berechnen Sie die Kennzahlen der Trennleistung ([21](#eq:recovery)–[23](#eq:purity_raff)) und die Abschätzung der Adsorptionswärme ([27](#eq:heat_ads)).

In keinem der beiden Modi ist eine Iteration nötig; die Berechnung ist bei gegebenen Isothermenparametern und Betriebsbedingungen explizit.

##### Typischer Arbeitsablauf

1.  Fügen Sie dem Fließbild den Block *Zeolith-Adsorber* (*Zeolite Adsorber*) hinzu und verbinden Sie den Zulaufstrom, den Raffinatstrom und den Desorbatstrom.

2.  Legen Sie auf dem Reiter **Parameter** (*Parameters*) den Betriebsmodus (*Gleichgewicht* (*Equilibrium*) oder *PSA-Zyklus* (*PSA Cycle*)) und das Isothermenmodell fest.

3.  Wählen Sie eine Zeolith-Voreinstellung oder geben Sie eigene Isothermenparameter auf dem Reiter **Isothermenparameter** (*Isotherm Parameters*) ein. Wenn ein Zulaufstrom verbunden ist, wird die Komponententabelle automatisch gefüllt.

4.  Legen Sie den Adsorptionsdruck (er wird aus dem Zulaufstrom übernommen) und die Desorptionsbedingungen ($P_{\mathrm{des}}$, $T_{\mathrm{des}}$) fest.

5.  Passen Sie im PSA-Modus die Zykluszeit, den Spülanteil und den Zeitanteil des Druckaufbaus an.

6.  Starten Sie die Simulation und prüfen Sie auf dem Reiter **Ergebnisse** (*Results*) die Stromzusammenfassungen, die Beladungen je Komponente und die Kennzahlen der Trennleistung.

#### Kupferbett-Quecksilberadsorber

##### Überblick

Der **Kupferbett-Quecksilberadsorber** (*Copper Bed Mercury Adsorber*) bildet einen Festbett-Schutzbehälter ab, der elementares Quecksilber ($\ce{Hg^0}$) aus Erdgas-, NGL- und LNG-Prozessströmen entfernt. Die Grundoperation stellt ein einmal durchströmtes, nicht regenerierbares Sorbensbett dar, das auf Kupfersulfid (CuS/Al$_2$O$_3$), metallischem Kupfer auf Aktivkohle (Cu/C) oder schwefelimprägnierter Aktivkohle (SIAC) beruht.

Quecksilber tritt in Erdgas in Spurenkonzentrationen auf (typischerweise 0.001–10,000 μg/Nm$^3$) und muss entfernt werden, um Aluminium-Wärmeübertrager, Katalysatorbetten und nachgeschaltete Anlagen zu schützen und um die Produktqualitätsspezifikationen einzuhalten . Der wichtigste Entfernungsmechanismus ist die irreversible Chemisorption:


<a id="eq:hg_cus"></a><a id="eq:hg_amal"></a>

\[
\begin{align}
    \ce{Hg^0 + CuS &-> HgS + Cu}      \tag{28}\\
    \ce{Hg^0 + Cu  &-> Cu\text{--}Hg} \quad \text{(amalgam)} \tag{29}
\end{align}
\]


Weil die Reaktion im Wesentlichen irreversibel ist, wird nicht regeneriert; das Bett wird ausgetauscht, sobald die Quecksilberkapazität erschöpft ist.

Es stehen zwei Berechnungsmodi zur Verfügung:

- **Kapazitätsbasierter Modus**: ein vereinfachtes Auslegungsmodell, das die vom Hersteller angegebene maximale Quecksilberkapazität $q_{\max}$ verwendet, um die Standzeit des Betts bei einer gegebenen Eintrittskonzentration und einem gegebenen Gasstrom zu berechnen. Bis die Kapazität erschöpft ist, wird eine vollständige Entfernung angenommen (die Austrittskonzentration entspricht der Durchbruchsspezifikation).

- **Wheeler-Jonas-Modus**: ein strenges Durchbruchsmodell, das auf der Wheeler-Jonas-Gleichung beruht und mit einer Langmuir- oder Freundlich-Adsorptionsisotherme kombiniert wird. Das Modell sagt die zeitabhängige Hg-Konzentration am Austritt als Funktion des Bettalters, der Eintrittsbedingungen und der Stofftransportkinetik voraus.

##### Topologie der Ströme

Die Grundoperation hat die folgenden Anschlüsse:







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Feed Gas In | Eintritt (Stoffstrom) | Rohgas mit Spuren von Quecksilber |
| Treated Gas Out | Austritt (Stoffstrom) | Gereinigtes Gas mit verringertem Hg-Gehalt |



Es gibt keinen zweiten Austritt, weil das Sorbens ein Verbrauchsmaterial ist; das verbrauchte Bett wird außer Betrieb genommen und nicht regeneriert.

Quecksilber wird im Zulaufstrom über den konfigurierbaren Komponentennamen erkannt (Standard: `Mercury`). Wenn diese Komponente in der Komponentenliste fehlt, können Sie stattdessen die Hg-Konzentration am Eintritt direkt in μg/Nm$^3$ angeben.

##### Quecksilberkonzentrationen und Einheitenumrechnungen {#sec:hg_units}

Die Quecksilberkonzentrationen in Erdgas werden meist für *Normbedingungen* (0 °C, 101 325 Pa) in der Einheit μg/Nm$^3$ angegeben. Das Modell rechnet intern mit den *tatsächlichen* Bedingungen (Betriebs-$T$, -$P$) und rechnet für die Anzeige um.

###### Vom Stoffmengenanteil zur tatsächlichen Konzentration

Die Massenkonzentration von Quecksilber bei Betriebsbedingungen ist


<a id="eq:c_act"></a>

\[
C_{\mathrm{act}} \; [\mu\text{g/m}^3]
    = y_{\mathrm{Hg}}\, \rho_{\mathrm{mol}}\, M_{\mathrm{Hg}} \times 10^6\tag{30}
\]


wobei $y_{\mathrm{Hg}}$ der Stoffmengenanteil von Quecksilber, $\rho_{\mathrm{mol}}$ (mol m$^{-3}$) die molare Dichte des Gases aus dem Stoffdatenpaket und $M_{\mathrm{Hg}} = 200.59$ g mol$^{-1}$ ist. Die molare Dichte wird als $\rho_{\mathrm{mol}} = \dot{n}_{\mathrm{total}} / Q$ berechnet, wobei $Q$ der tatsächliche Volumenstrom ist, den man aus dem Massenstrom und der Dichte des Stoffdatenpakets erhält.

###### Von tatsächlichen zu Normbedingungen



<a id="eq:c_norm"></a>

\[
C_{\mathrm{Nm}^3} \; [\mu\text{g/Nm}^3]
    = C_{\mathrm{act}} \cdot \frac{\rho_{\mathrm{mol}}^{\mathrm{NTP}}}
                                   {\rho_{\mathrm{mol}}}\tag{31}
\]


wobei $\rho_{\mathrm{mol}}^{\mathrm{NTP}} = P_{\mathrm{NTP}}/(R\,T_{\mathrm{NTP}})
\approx 44.6$ mol m$^{-3}$ die molare Dichte des idealen Gases bei Normbedingungen ($T_{\mathrm{NTP}} = 273.15$ K, $P_{\mathrm{NTP}} = 101{,}325$ Pa) ist. Die Umkehrung der Umrechnung dient dazu, vorgegebene Eintrittskonzentrationen (bei Normbedingungen angegeben) für die Massenbilanz auf die tatsächlichen Bedingungen zu bringen.

##### Isothermenmodelle {#sec:hg_isotherms}

Beide Isothermenmodelle verwenden den Hg-Partialdruck $p_{\mathrm{Hg}} = y_{\mathrm{Hg}}\,P$ als unabhängige Variable. Die Beladungen werden in mol kg$^{-1}$ ausgedrückt und für die Anzeige in mg Hg g$^{-1}$ umgerechnet mit


<a id="eq:loading_conv"></a>

\[
q \; [\text{mg Hg/g}] = q \; [\text{mol/kg}] \times M_{\mathrm{Hg}} \; [\text{g/mol}]\tag{32}
\]


###### Langmuir-Isotherme

Das Single-Site-Langmuir-Modell mit temperaturabhängiger Affinitätskonstante lautet


<a id="eq:langmuir_hg"></a>

\[
q = \frac{q_{\mathrm{sat}}\, b(T)\, p_{\mathrm{Hg}}}
             {1 + b(T)\, p_{\mathrm{Hg}}}\tag{33}
\]


wobei $q_{\mathrm{sat}}$ (mol kg$^{-1}$) die Sättigungskapazität ist und die temperaturabhängige Affinitätskonstante einer van’t-Hoff-Beziehung folgt:


<a id="eq:vanthoff_hg"></a>

\[
b(T) = b_0 \exp\!\left(\frac{\Delta H}{R T}\right)\tag{34}
\]


Hier ist $b_0$ (Pa$^{-1}$) der präexponentielle Faktor und $\Delta H > 0$ (J mol$^{-1}$) die isostere Chemisorptionswärme (Vorzeichenkonvention: positiv für exotherm). Für die Chemisorption an Kupfersulfid liegt $\Delta H$ typischerweise im Bereich von 50,000–80,000 J mol$^{-1}$, was eine sehr starke Hg–Schwefel-Bindung widerspiegelt.

Bei den Spurenkonzentrationen, die in Erdgas vorkommen ($p_{\mathrm{Hg}} \ll
1/b(T)$), nähert sich die Langmuir-Isotherme dem Henry-Gesetz:


<a id="eq:henry_limit"></a>

\[
q \approx q_{\mathrm{sat}}\, b(T)\, p_{\mathrm{Hg}}
    \qquad (b\,p_{\mathrm{Hg}} \ll 1)\tag{35}
\]


Umgekehrt nähert sich die Beladung bei erhöhten Konzentrationen oder bei stark chemisorbierenden Sorbentien ($b\,p_{\mathrm{Hg}} \gg 1$) dem Wert $q_{\mathrm{sat}}$, was zeigt, dass das Sorbens bei oder nahe der Sättigung arbeitet.

###### Freundlich-Isotherme

Das empirische Freundlich-Modell lautet


<a id="eq:freundlich_hg"></a>

\[
q = K_F\, p_{\mathrm{Hg}}^{1/n_F}\tag{36}
\]


wobei $K_F$ (mol kg$^{-1}$ Pa$^{-1/n_F}$) der Vorfaktor und $n_F > 0$ der Heterogenitätsindex ist. Für die Chemisorption bei Spurenkonzentrationen ergibt $n_F > 1$ eine günstige (konkave) Isotherme. Die aktuelle Implementierung behandelt $K_F$ und $n_F$ als temperaturunabhängig; geben Sie deshalb Werte vor, die bei der Auslegungstemperatur gemessen wurden.

##### Kapazitätsbasierter Modus {#sec:capacity_mode}

In diesem vereinfachten Modus wird das Sorbens allein durch seine *maximale Arbeitskapazität* $q_{\max}$ (mg Hg g$^{-1}$) beschrieben, die typischerweise dem Datenblatt des Sorbensherstellers oder beschleunigten Laborversuchen entnommen wird.

Die gesamte Quecksilber-Speicherkapazität des Betts ist


<a id="eq:total_cap"></a>

\[
\hat{N} = q_{\max} \; [\text{mg/g}] \times W_s \; [\text{kg}] \times 10^3
    \; [\text{g/kg}]  \quad [\text{mg Hg}]\tag{37}
\]


Der tatsächliche Gasvolumenstrom bei Betriebsbedingungen ist


<a id="eq:vol_flow"></a>

\[
Q = \frac{\dot{m}_{\mathrm{total}}}{\rho}\tag{38}
\]


wobei $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) der gesamte Massenstrom des Zulaufs und $\rho$ (kg m$^{-3}$) die Gasdichte aus dem Stoffdatenpaket ist.

Die Standzeit des Betts (die Zeit vom Anfahren bis zum Durchbruch) ist


<a id="eq:lifetime_cap"></a>

\[
t_b = \frac{\hat{N} \; [\text{mg Hg}] \times 10^3 \; [\mu\text{g/mg}]}
               {C_{\mathrm{in}} \; [\mu\text{g/m}^3] \times Q \; [\text{m}^3/\text{s}]}
         = \frac{q_{\max}\, W_s \times 10^6}
               {C_{\mathrm{in}}\, Q}\tag{39}
\]


Die Austrittskonzentration wird gleich der Durchbruchsspezifikation $C_b$ gesetzt (entsprechend einem Mittelwert von frisch bis zum Durchbruch); sie stellt die Auslegungsgrenze eines Schutzbetts im Betrieb dar.

##### Wheeler-Jonas-Durchbruchsmodell {#sec:wheeler_jonas}

Die Wheeler-Jonas-Gleichung liefert eine geschlossene Abschätzung der Durchbruchszeit eines Festbettadsorbers mit Stofftransportkinetik erster Ordnung und einer günstigen (konkaven) Isotherme. Sie wird häufig für die Auslegung von Gasphasen-Sorbenssystemen verwendet, darunter Quecksilber-Schutzbetten im Erdgasbetrieb .

###### Stöchiometrische Durchbruchszeit

Die stöchiometrische Durchbruchszeit entspricht der idealen (unendlich scharfen) Stofftransportfront und ist gleich dem Verhältnis der gesamten Bettkapazität zum Hg-Massenstrom im Zulauf:


<a id="eq:t_stoich"></a>

\[
t_s = \frac{q_e \; [\text{mg/g}] \times W_s \; [\text{kg}] \times 10^6}
               {C_{\mathrm{in}} \; [\mu\text{g/m}^3] \times Q \; [\text{m}^3/\text{s}]}\tag{40}
\]


wobei $q_e$ die Gleichgewichtsbeladung bei der Eintrittskonzentration ist, die sich aus Gl. [33](#eq:langmuir_hg) oder Gl. [36](#eq:freundlich_hg) ergibt und mit Gl. [32](#eq:loading_conv) umgerechnet wird. Der Faktor $10^6$ rechnet kg mg/g $\to$ μg konsistent um, da $C_{\mathrm{in}}$ in μg/m$^3$ angegeben ist.

###### Wheeler-Jonas-Durchbruchszeit

Die Stofftransportzone (MTZ) verschiebt die Durchbruchskurve gegenüber der stöchiometrischen Front. Die korrigierte Wheeler-Jonas-Durchbruchszeit ist


<a id="eq:wj_time"></a>

\[
t_b = t_s - \frac{1}{k_v} \ln\!\left(\frac{C_{\mathrm{in}}}{C_b} - 1\right)\tag{41}
\]


wobei $k_v$ (s$^{-1}$) der gesamte volumetrische Stofftransportkoeffizient erster Ordnung und $C_b$ (μg/m$^3$) die Durchbruchskonzentration (Austrittsspezifikation bei tatsächlichen Bedingungen) ist.

Der zweite Term in Gl. [41](#eq:wj_time) ist die Stofftransportkorrektur $\delta t = k_v^{-1} \ln(C_{\mathrm{in}}/C_b - 1)$, die negativ ist, wenn $C_b < C_{\mathrm{in}}/2$ gilt (typisch für strenge Spezifikationen). Das bedeutet, dass reale Betten *früher* durchbrechen, als die stöchiometrische Vorhersage angibt. Die Gleichungen [40](#eq:t_stoich) und [41](#eq:wj_time) gelten, sofern $C_b < C_{\mathrm{in}}$ ist.

###### Konzentrationsprofil beim Durchbruch

Zu jeder verstrichenen Betriebszeit $t$ (s) ergibt sich die Austrittskonzentration aus der logistischen (S-förmigen) Durchbruchskurve


<a id="eq:wj_profile"></a>

\[
C_{\mathrm{out}}(t) = \frac{C_{\mathrm{in}}}
                              {1 + \exp\!\left[k_v \left(t_b - t\right)\right]}\tag{42}
\]


Dieser Ausdruck gibt das erwartete Verhalten wieder: $C_{\mathrm{out}} \to 0$ für $t \ll t_b$ (frisches Bett) und $C_{\mathrm{out}} \to C_{\mathrm{in}}$ für $t \gg t_b$ (erschöpftes Bett). Die Steilheit der S-Kurve wird durch $k_v$ bestimmt; für $k_v \to \infty$ nähert sich das Profil dem Grenzfall der scharfen Front.

###### Sättigungsgrad des Betts

Der Anteil der Bettkapazität, der beim Alter $t$ verbraucht ist, wird näherungsweise durch


<a id="eq:saturation"></a>

\[
f_{\mathrm{sat}} = \min\!\left(1,\; \frac{t}{t_b}\right)\tag{43}
\]


beschrieben. Er wird zur Überwachung ausgegeben und dient dazu, die Ausgabeeigenschaft *Bettsättigung* (*Bed Saturation*) zu setzen.

##### Quecksilber-Massenbilanz {#sec:hg_balance}

Der Molenstrom des entfernten Quecksilbers wird aus der tatsächlichen Konzentrationsdifferenz und dem Gasvolumenstrom berechnet:


<a id="eq:hg_removed_mass"></a><a id="eq:hg_removed_mol"></a>

\[
\begin{align}
    \dot{m}_{\mathrm{Hg}}^{\mathrm{removed}} \; [\mu\text{g/s}]
        &= \left(C_{\mathrm{in}} - C_{\mathrm{out}}\right) \times Q
    \tag{44}\\[6pt]
    \dot{n}_{\mathrm{Hg}}^{\mathrm{removed}} \; [\text{mol/s}]
        &= \frac{\dot{m}_{\mathrm{Hg}}^{\mathrm{removed}}}{M_{\mathrm{Hg}} \times 10^6}
    \tag{45}
\end{align}
\]


wobei der Faktor $10^6$ μg mol$^{-1}$ in g mol$^{-1}$ umrechnet. Der Molenstrom von Quecksilber am Austritt ist


<a id="eq:hg_out"></a>

\[
\dot{n}_{\mathrm{Hg}}^{\mathrm{out}} =
        \max\!\left(0,\; \dot{n}_{\mathrm{Hg}}^{\mathrm{feed}}
        - \dot{n}_{\mathrm{Hg}}^{\mathrm{removed}}\right)\tag{46}
\]


Alle anderen Komponenten durchströmen das Bett unverändert.

###### Entfernungsgrad



<a id="eq:removal_eff"></a>

\[
\eta = \frac{C_{\mathrm{in}} - C_{\mathrm{out}}}{C_{\mathrm{in}}}\tag{47}
\]


##### Druckverlust (Ergun-Gleichung) {#sec:hg_pressure_drop}

Wenn Geometrieparameter des Betts (Behälterdurchmesser, Bettlänge, Partikeldurchmesser, Partikelsphärizität) angegeben sind, wird der Druckverlust über das Festbett mit der **Ergun-Gleichung** berechnet:


<a id="eq:ergun_hg"></a>

\[
\frac{\Delta P}{L}
    = \frac{150\,\mu\,u\,(1-\varepsilon)^2}
           {\varphi^2\,d_p^2\,\varepsilon^3}
    + \frac{1.75\,\rho\,u^2\,(1-\varepsilon)}
           {\varphi\,d_p\,\varepsilon^3}\tag{48}
\]


wobei $L$ (m) die Bettlänge, $\mu$ (Pa s) die dynamische Viskosität des Gases, $u$ (m s$^{-1}$) die Leerrohrgeschwindigkeit, $\varepsilon$ der Lückengrad des Betts, $\varphi$ die Sphärizität der Partikel, $d_p$ (m) der mittlere Partikeldurchmesser und $\rho$ (kg m$^{-3}$) die Gasdichte ist.

Der erste Term berücksichtigt die viskosen Verluste (Blake–Kozeny) und der zweite Term die Trägheitsverluste (Burke–Plummer). Der gesamte Druckverlust beträgt $\Delta P = (\Delta P / L)\, L$.

Die Leerrohrgeschwindigkeit wird aus dem Massenstrom und der Gasdichte berechnet, die man aus dem Stoffdatenpaket erhält:


<a id="eq:vel_density_hg"></a>

\[
u = \frac{Q}{A}
    \;,\qquad
    Q = \frac{\dot{m}_{\mathrm{total}}}{\rho}
    \;,\qquad
    A = \frac{\pi}{4}\,D^2\tag{49}
\]


wobei $D$ (m) der Behälterdurchmesser, $\dot{m}_{\mathrm{total}}$ (kg s$^{-1}$) der gesamte Massenstrom und $\rho$ (kg m$^{-3}$) die Gasdichte aus dem Stoffdatenpaket (Dampfphase) ist.

Der Austrittsdruck wird auf $P_{\mathrm{out}} = P_{\mathrm{in}} - \Delta P$ gesetzt, mit einer Untergrenze von 1 kPa. Wenn ein Geometrieparameter null oder nicht gesetzt ist, ist der Druckverlust standardmäßig null.

###### Geometrieparameter des Betts







| **Parameter**       | **Symbol**  | **SI-Einheit** | **Standard** |
|:--------------------|:------------|:---------------|:-------------|
| Behälterdurchmesser | $D$       | m              | 1.0          |
| Bettlänge           | $L$       | m              | 3.0          |
| Partikeldurchmesser | $d_p$     | m              | 0.002        |
| Partikelsphärizität | $\varphi$ | –              | 1.0          |



##### Sorbens-Voreinstellungen {#sec:hg_presets}

Als Ausgangspunkt werden repräsentative Parameter für drei gängige Sorbenstypen als Voreinstellungen bereitgestellt. Die Werte stammen aus der veröffentlichten Literatur und aus handelsüblichen Datenblättern von Schutzbetten. **Ersetzen Sie diese Parameter immer durch standortspezifische experimentelle Daten, bevor Sie Ingenieurberechnungen durchführen.**







| **Voreinstellung** | **Mechanismus** | $q_{\max}$ \[mg/g\] | $k_v$ \[s$^{-1}$\] |
|:---|:---|:---|:---|
| CuS / Al$_2$O$_3$ | Hg + CuS $\to$ HgS + Cu | 100 | 0.002 |
| Cu / Aktivkohle | Amalgam + Sulfid | 200 | 0.003 |
| Schwefelimprägnierte Kohle | Hg + S $\to$ HgS | 150 | 0.003 |



Die Langmuir-Isothermenparameter jeder Voreinstellung entsprechen einem Verhalten nahe der Sättigung bei typischen Erdgasbedingungen und spiegeln den im Wesentlichen irreversiblen Chemisorptionsmechanismus wider: $\Delta H \approx 55\text{--}60$ kJ/mol mit sehr großen $b(T)$-Werten (das Bett arbeitet im Plateaubereich der Isotherme).

##### Modellparameter {#sec:hg_parameters}

###### Bettparameter







| **Parameter** | **Symbol**      | **SI-Einheit** | **Standard** |
|:--------------|:----------------|:---------------|:-------------|
| Sorbensmasse  | $W_s$         | kg             | 1000         |
| Schüttdichte  | $\rho_b$      | kg m$^{-3}$  | 700          |
| Lückengrad    | $\varepsilon$ | –              | 0.40         |



###### Parameter des kapazitätsbasierten Modus







| **Parameter**     | **Symbol**   | **Einheit** | **Standard** |
|:------------------|:-------------|:------------|:-------------|
| Max. Hg-Kapazität | $q_{\max}$ | mg Hg/g     | 100          |



###### Isothermenparameter (Wheeler-Jonas-Modus)







| **Parameter** | **Symbol** | **Modell** | **Einheit** | **Standard** |
|:---|:---|:---|:---|:---|
| Sättigungskapazität | $q_{\mathrm{sat}}$ | Langmuir | mol kg$^{-1}$ | 0.5 |
| Präexp. Affinitätskonstante | $b_0$ | Langmuir | Pa$^{-1}$ | $2\times 10^{-6}$ |
| Isostere Wärme | $\Delta H$ | Langmuir | J mol$^{-1}$ | 60,000 |
| Freundlich-Vorfaktor | $K_F$ | Freundlich | mol kg$^{-1}$ Pa$^{-1/n_F}$ | 10 |
| Freundlich-Exponent | $n_F$ | Freundlich | – | 3 |



###### Wheeler-Jonas- und Betriebsparameter







| **Parameter** | **Symbol** | **Einheit** | **Standard** |
|:---|:---|:---|:---|
| Stofftransportkoeffizient | $k_v$ | s$^{-1}$ | 0.002 |
| Bettalter | $t$ | h | 0 |
| Durchbruchsspez. | $C_b$ | μg/Nm$^3$ | 1.0 |
| Hg-Konzentration am Eintritt$^\dagger$ | $C_{\mathrm{in}}$ | μg/Nm$^3$ | 100 |
| Betriebstemperatur | $T$ | K | (aus dem Zulaufstrom) |



$^\dagger$Wird nur verwendet, wenn die Komponente Mercury im Zulaufstrom fehlt; andernfalls wird die Konzentration aus dem Stoffmengenanteil mit Gl. [30](#eq:c_act) abgeleitet.

##### Annahmen und Einschränkungen

1.  **Irreversible Chemisorption**: Das Sorbens wird als nicht regenerierbar modelliert. Der kapazitätsbasierte Modus nimmt an, dass das Sorbens bis zum Durchbruch vollständig wirksam ist (100 % Entfernung); Deaktivierungskinetik oder konkurrierende Reaktionen werden nicht modelliert.

2.  **Nur elementares Quecksilber**: Es wird nur elementares Hg$^0$ betrachtet. Organische Quecksilberverbindungen (z. B. Dimethylquecksilber) und ionische Spezies (Hg$^{2+}$) haben ein anderes Adsorptionsverhalten und erfordern eine gesonderte Behandlung.

3.  **Lokales Gleichgewicht im Wheeler-Jonas-Modus**: Das Modell nimmt an, dass die axiale Dispersion und der äußere Filmwiderstand im einzelnen Parameter $k_v$ zusammengefasst sind. Eine strenge Stofftransportanalyse (z. B. mit Modellen der linearen Triebkraft oder der Porendiffusion) geht über den Umfang dieser Grundoperation hinaus.

4.  **Ergun-Druckverlust**: Der Druckverlust wird mit der Ergun-Gleichung ([48](#eq:ergun_hg)) abgeschätzt, wobei Dichte und Viskosität des Gases aus dem Stoffdatenpaket stammen. Die Berechnung nimmt eine gleichmäßige, isotherme einphasige Gasströmung durch ein homogenes Festbett an.

5.  **Isotherme Betriebsweise**: Die Austrittstemperatur des Gases wird gleich dem Eintrittswert gesetzt. Die durch die Chemisorption freigesetzte Wärme ($\Delta H \approx 50\text{--}80$ kJ/mol) wird nicht in die Energiebilanz zurückgeführt; sie geht nur implizit über den entfernten Molenstrom und den Parameter der isosteren Wärme ein.

6.  **Realgaseigenschaften**: Alle Volumenströme, Gasdichten und Umrechnungen der Quecksilberkonzentration verwenden die molare Dichte des Gases aus dem Stoffdatenpaket, die die Realgaseffekte der Kompressibilität berücksichtigt. Größen bei Normbedingungen (Nm$^3$) verwenden gemäß der Standarddefinition die molare Dichte des idealen Gases bei NTP.

7.  **Keine kompetitive Adsorption**: Die Isothermenparameter beschreiben nur die Wechselwirkung zwischen Hg und Sorbens. Die kompetitive Adsorption von H$_2$S, COS oder schweren Kohlenwasserstoffen (die die effektive Hg-Kapazität verringern kann) wird nicht modelliert.

8.  **Gleichmäßiges Konzentrationsprofil**: Die Wheeler-Jonas-Gleichung nimmt eine axial gleichmäßige anfängliche Hg-Beladung an. Sie löst das räumliche Konzentrationsprofil im Bett nicht auf.

##### Numerisches Lösungsverfahren

1.  Bestimmen Sie die Bedingungen des Zulaufstroms: $T$, $P$, $\{y_i\}$, $\dot{n}_{\mathrm{total}}$.

2.  Bestimmen Sie die Hg-Konzentration am Eintritt $C_{\mathrm{in,act}}$ (μg/m$^3$) aus dem Stoffmengenanteil im Strom (Gl. [30](#eq:c_act)) oder aus dem vorgegebenen Wert, der mit der Umkehrung von Gl. [31](#eq:c_norm) umgerechnet wird.

3.  Berechnen Sie den tatsächlichen Volumenstrom $Q$ aus dem Massenstrom und der Dichte des Stoffdatenpakets (Gl. [38](#eq:vol_flow)) und leiten Sie die molare Dichte $\rho_{\mathrm{mol}} = \dot{n}_{\mathrm{total}} / Q$ des Gases ab.

4.  Rechnen Sie die Durchbruchsspezifikation $C_b$ von μg/Nm$^3$ mit Gl. [31](#eq:c_norm) auf die tatsächlichen Bedingungen um.

5.  *Kapazitätsbasierter Modus:*

    1.  Berechnen Sie die gesamte Bettkapazität $\hat{N}$ (Gl. [37](#eq:total_cap)).

    2.  Berechnen Sie die Standzeit des Betts $t_b$ (Gl. [39](#eq:lifetime_cap)).

    3.  Setzen Sie $C_{\mathrm{out}} = C_b$ (Auslegungsannahme).

6.  *Wheeler-Jonas-Modus:*

    1.  Berechnen Sie $p_{\mathrm{Hg}} = y_{\mathrm{Hg}} P$ und bestimmen Sie die Gleichgewichtsbeladung $q_e$ aus der gewählten Isotherme (Gln. [33](#eq:langmuir_hg) oder [36](#eq:freundlich_hg)).

    2.  Rechnen Sie $q_e$ in mg/g um (Gl. [32](#eq:loading_conv)).

    3.  Berechnen Sie die stöchiometrische Durchbruchszeit $t_s$ (Gl. [40](#eq:t_stoich)) und die Wheeler-Jonas-Durchbruchszeit $t_b$ (Gl. [41](#eq:wj_time)).

    4.  Berechnen Sie die Austrittskonzentration beim vorgegebenen Bettalter (Gl. [42](#eq:wj_profile)).

    5.  Berechnen Sie den Sättigungsgrad des Betts (Gl. [43](#eq:saturation)).

7.  Berechnen Sie den Hg-Entfernungsgrad $\eta$ (Gl. [47](#eq:removal_eff)) und den entfernten Molenstrom (Gln. [44](#eq:hg_removed_mass) und [45](#eq:hg_removed_mol)).

8.  Berechnen Sie den Druckverlust des Betts mit der Ergun-Gleichung ([48](#eq:ergun_hg)), falls Geometrieparameter angegeben sind.

9.  Setzen Sie den Austrittsstrom: Alle Komponenten außer Hg bleiben unverändert; der Molenstrom von Mercury wird auf $\dot{n}_{\mathrm{Hg}}^{\mathrm{out}}$ (Gl. [46](#eq:hg_out)) gesetzt; $T$ ist gleich dem Eintrittswert; $P_{\mathrm{out}} = P_{\mathrm{in}} - \Delta P$.

Die Berechnung ist in beiden Modi explizit (es ist keine Iteration nötig).

##### Typischer Arbeitsablauf

1.  Fügen Sie dem Fließbild den Block *Kupferbett-Hg-Adsorber* (*Copper Bed Hg Adsorber*) hinzu und verbinden Sie den Zulaufstrom und den Strom des behandelten Gases.

2.  Wählen Sie auf dem Reiter **Parameter** (*Parameters*) den Betriebsmodus (*CapacityBased* oder *WheelerJonas*).

3.  Wählen Sie eine Sorbens-Voreinstellung oder geben Sie eigene Parameter ein. Wenn der Gasstrom eine Komponente Mercury enthält, stellen Sie sicher, dass das Feld **Name der Hg-Komponente** (*Hg Compound Name*) mit dem DWSIM-Komponentennamen übereinstimmt, und setzen Sie **Hg Concentration Source** auf *From Stream*. Wählen Sie andernfalls *Specified* und geben Sie die Eintrittskonzentration in μg/Nm$^3$ ein.

4.  Geben Sie die Bettgeometrie (Masse, Schüttdichte, Lückengrad) und die Durchbruchsspezifikation $C_b$ ein.

5.  Geben Sie im Modus *WheelerJonas* die Isothermenparameter ein (verwenden Sie eine Voreinstellung als Ausgangspunkt) sowie den Stofftransportkoeffizienten $k_v$. Um die Austrittskonzentration bei einem bestimmten Bettalter zu erhalten, setzen Sie das Feld **Bettalter** auf die verstrichenen Betriebsstunden.

6.  Starten Sie die Simulation und prüfen Sie auf dem Reiter **Ergebnisse** (*Results*) die Hg-Konzentrationen am Eintritt und am Austritt, den Entfernungsgrad, die Gleichgewichtskapazität, die gesamte Bettkapazität und die Standzeit des Betts.

7.  Verwenden Sie für Auslegungsstudien das DWSIM-Werkzeug *Sensitivität* (*Sensitivity*) oder *Optimizer*, um zu beurteilen, wie sich die Standzeit des Betts mit der Sorbensmasse, der Eintrittskonzentration oder der Durchbruchsspezifikation ändert.

##### Durchgerechnetes Beispiel

Ein Erdgasstrom mit 50 bar und 40 °C und einer Quecksilberkonzentration am Eintritt von 100 μg/Nm$^3$ strömt mit 500 Nm$^3$/h durch ein CuS-Schutzbett, das mit 500 kg Sorbens beladen ist ($q_{\max} = 100$ mg/g).

Der tatsächliche Volumenstrom (mit $Z \approx 0.9$ aus dem Stoffdatenpaket bei 50 bar und 313 K) ist


\[
Q = \frac{500\,\text{Nm}^3/\text{h} \times \tfrac{1}{3600}\,\text{h/s}
              \times 313.15\,\text{K}}
             {273.15\,\text{K}} \times \frac{101\,325\,\text{Pa}}{50 \times 10^5\,\text{Pa}}
             \times Z
      \approx 2.91 \times 10^{-3}\,\text{m}^3/\text{s}
\]


(In der Praxis ermittelt das Modell $Q$ direkt aus dem Massenstrom des Stroms und der Dichte des Stoffdatenpakets; die obige Rechnung dient nur der Veranschaulichung.)

Die tatsächliche Eintrittskonzentration verwendet die molare Dichte des Stoffdatenpakets $\rho_{\mathrm{mol}} = P/(ZRT) \approx 2186$ mol/m$^3$:


\[
C_{\mathrm{in,act}} = 100 \times \frac{\rho_{\mathrm{mol}}}{\rho_{\mathrm{mol}}^{\mathrm{NTP}}}
      \approx 100 \times \frac{2186}{44.6}
      \approx 4899\,\mu\text{g/m}^3
\]


Nach Gl. [39](#eq:lifetime_cap) beträgt die Standzeit des Betts im kapazitätsbasierten Modus


\[
t_b = \frac{100 \times 500 \times 10^6}{4899 \times 2.91 \times 10^{-3}}
        \approx 3.51 \times 10^9\,\text{s}
        \approx 40{,}600\,\text{days}
\]


Diese unrealistisch lange Standzeit zeigt, dass bei diesem niedrigen Durchsatz nicht die volumetrische Kapazität der Engpass ist, sondern die Masse des angesammelten Quecksilbers. Wenn Sie die Bettmasse auf 10 kg verringern, ergibt sich ein typischeres Ergebnis von $\approx 828$ Tagen.

#### Rohrnetz

##### Überblick

Die Grundoperation **Rohrnetz** (*Pipe Network*) führt eine strenge stationäre Simulation der Fluidströmung, der Druckverteilung und des Wärmeübergangs in beliebig verbundenen Rohrleitungssystemen durch. Das Modell löst die gleichzeitigen Massen-, Impuls- und Energiebilanzen für alle Segmente und Knoten des Netzes und unterstützt ein- und zweiphasige (Gas–Flüssigkeit) Strömungen bei vollständiger Einbindung der thermodynamischen Stoffdaten.

Das Netz entsteht, indem Sie eine Reihe von *Netzobjekten* (Rohre, Knoten, Pumpen, Verdichter, Ventile, Abscheider, Quellen und Senken) auf einer grafischen Zeichenfläche platzieren und verbinden. Ein nichtlinearer Gleichungslöser bestimmt dann die Massenströme, Drücke und Temperaturen im gesamten Netz, die alle maßgebenden Bilanzen gleichzeitig erfüllen.

##### Netzobjekte {#sec:network_objects}







| **Objekt** | **Eintritte / Austritte** | **Rolle** |
|:---|:---|:---|
| Quelle | 0 ein / 1 aus | Eintritt als Randbedingung |
| Senke | 1 ein / 0 aus | Austritt als Randbedingung |
| Knoten | $\le10$ ein / $\le10$ aus | Verzweigungs- und Mischknoten |
| Rohr | 1 ein / 1 aus | Segment für Druckverlust und Wärmeübergang |
| Pumpe | 1 ein / 1 aus | Druckerhöhung für Flüssigkeiten |
| Verdichter | 1 ein / 1 aus | Druckerhöhung für Gase |
| Ventil | 1 ein / 1 aus | Drossel- oder Regelelement |
| Abscheider | 1 ein / 2 aus | Gas–Flüssigkeit-Flash-Abscheider |
| Brücke | 1 ein / 1 aus | Umgehungsverbindung ohne Vermischung |



###### Quelle und Senke

Quellen und Senken legen die Randbedingungen des Netzes fest. Jede kann unabhängig in sieben Modi vorgegeben werden:







| **Spezifikationsmodus** | **Festgelegte Größen** |
|:------------------------|:-----------------------|
| Nur Druck               | $P$                  |
| Nur Massenstrom         | $\dot{m}$            |
| Nur Molenstrom          | $\dot{n}$            |
| Nur Volumenstrom        | $\dot{V}$            |
| Druck & Massenstrom     | $P$, $\dot{m}$     |
| Druck & Molenstrom      | $P$, $\dot{n}$     |
| Druck & Vol. Strom      | $P$, $\dot{V}$     |
| Keine (völlig frei)     | —                      |



Eine Quelle, die von einer anderen Grundoperation des Fließbilds gespeist wird, etwa einem Teiler oder einem Verdichter, kann ihren Durchsatz aus diesem Strom übernehmen: Wenn *Flow from the connected stream* aktiviert ist, werden die Sollwerte für Massen-, Mol- und Volumenstrom vor jeder Lösung aus dem zugehörigen Stoffstrom kopiert, und das Netz berechnet den Druck, den es an der Quelle benötigt. Durch Aktivieren wird eine Quelle mit reiner Druckvorgabe (oder eine freie Quelle) zu einer Quelle mit Massenstromvorgabe. Ohne diese Option berechnet eine durch den Druck vorgegebene Quelle ihren eigenen Durchsatz und schreibt ihn über den Durchsatz der vorgeschalteten Grundoperation zurück, wodurch die Massenbilanz des Fließbilds um diese Grundoperation verletzt wird.

###### Knoten

Verzweigungsknoten mischen oder teilen Ströme. Das Modell erzwingt für jeden Knoten die Gesamtbilanzen für Masse, Druck und Energie (siehe [Knotenbilanzgleichungen](#sec:node_balances)). Ein optionaler Modus *rigorous heat balance* verwendet die vollständige Stromenthalpie aus dem thermodynamischen Stoffdatenpaket anstelle einer Näherung durch ideale Mischung.

###### Rohr

Das Rohrsegment berechnet den Druckverlust und das Temperaturprofil für einen einzelnen Rohrabschnitt anhand seiner Geometrie, seiner Orientierung und der gewählten Korrelation für die Zweiphasenströmung (siehe [Druckverlust (Ergun-Gleichung)](#sec:pressure_drop)). Ein Gleichgewichts-Flash je Segment kann in konfigurierbaren Abständen durchgeführt werden, um die thermodynamischen Eigenschaften des Stroms entlang der Rohrlänge zu aktualisieren.

###### Pumpe, Verdichter und Ventil

Diese Objekte kapseln die entsprechenden DWSIM-Grundoperationen im Berechnungsmodus $\Delta P$ und lassen sich dadurch direkt in das Netz einbetten, ohne dass gesonderte Fließbildverbindungen nötig sind.

Ein Ventil wird über seinen Durchflusskoeffizienten gelöst, und wie die Öffnung diesen Koeffizienten bestimmt, regelt das Ventil selbst: Wenn die Beziehung zwischen Öffnung und $K_v$ aktiviert ist, folgt der Koeffizient der Öffnung gemäß der dort gewählten Kennlinie (linear, gleichprozentig, schnellöffnend, eine Tabelle oder ein Ausdruck), wodurch ein Regler oder der Stellantrieb aus [Dynamischer Modus](#sec:pn_dynamic) das Ventil während eines Laufs bewegen kann. Wenn die Beziehung deaktiviert ist (die Voreinstellung), gilt der im Ventil eingegebene Koeffizient, unabhängig von der Öffnung. Ein Koeffizient von null bedeutet einen geschlossenen Zweig.

###### Abscheider

Führt eine adiabate Flash-Trennung durch. Der Dampfaustritt liefert den Gasphasenstrom, und der Flüssigkeitsaustritt liefert den Flüssigphasenstrom an das nachgeschaltete Netz.

###### Zusätzliche Blöcke (Nodal-Löser)

Mit dem nodalen Newton-Löser ([Netzlöser](#sec:solver)) enthält die Palette zusätzliche Blöcke für die Wasserverteilung und die Erdölförderung: ein **Water Pipe** (ein einfaches einphasiges Rohr, das für Wassernetze die Hazen–Williams-Korrelation  oder die Darcy–Weisbach-Korrelation mit statischer Höhe verwendet), eine **Reservoir/Tank**-Randbedingung mit fester Druckhöhe, ein **Pressure Control Valve** (ein reduzierendes PRV, das den Druck nach dem Ventil hält, ein haltendes PSV, das den Druck vor dem Ventil hält, oder ein Durchflussregelventil FCV, das den Volumenstrom durch das Ventil hält und vollständig öffnet, wenn der Vordruck diesen Strom nicht aufbringen kann), ein **Inflow Performance (IPR)**-Bohrlochblock und eine **Choke**-Drosselbohrung (siehe [Förderbohrungen und Knotenpunktanalyse](#sec:pn_nodal)).

##### Knotenbilanzgleichungen {#sec:node_balances}

Für einen Knoten $k$ mit $n_{\mathrm{in}}$ Eintritten und $n_{\mathrm{out}}$ Austritten werden drei dimensionslose Residuen gebildet, die der Netzlöser minimiert.

###### Massenbilanz



<a id="eq:mass_balance"></a>

\[
r_{m,k} = \frac{\displaystyle\sum_{i \in \mathrm{in}} \dot{m}_i
                  - \displaystyle\sum_{j \in \mathrm{out}} \dot{m}_j}
                   {\dot{m}_{\mathrm{total}}}\tag{50}
\]


###### Druckbilanz

Alle Ströme, die einen Knoten verlassen, haben denselben Knotendruck $P_k$. Es wird angenommen, dass Ströme, die am Knoten ankommen, nach den vorgeschalteten Druckverlustelementen mit $P_k$ übereinstimmen. Das Residuum ist definiert als



<a id="eq:pressure_balance"></a>

\[
r_{P,k} = \frac{1}{n_{\mathrm{in}}}
               \sum_{i \in \mathrm{in}} \left(\frac{P_i}{P_k}\right)^{\!2}
             - \frac{1}{n_{\mathrm{out}}}
               \sum_{j \in \mathrm{out}} \left(\frac{P_j}{P_k}\right)^{\!2}\tag{51}
\]


###### Energiebilanz



<a id="eq:energy_balance"></a>

\[
r_{E,k} = \frac{\displaystyle\sum_{i \in \mathrm{in}} \dot{m}_i h_i
                  - \displaystyle\sum_{j \in \mathrm{out}} \dot{m}_j h_j}
                   {\dot{H}_{\mathrm{total}}}\tag{52}
\]


wobei $h_i$ die spezifische Enthalpie des Stroms $i$ und $\dot{H}_{\mathrm{total}}$ eine Referenzenthalpie zur Normierung ist.

##### Druckverlustmodelle für Rohre {#sec:pressure_drop}

Sie wählen die Druckverlustkorrelation für jedes Rohrsegment einzeln. Es stehen drei Korrelationen für Zweiphasenströmung zur Verfügung, dazu die zugrunde liegende Darcy–Weisbach-Gleichung für Einphasenströmung.

###### Einphasenströmung (Darcy–Weisbach)

Für ein Rohr der Länge $L$, mit dem Innendurchmesser $D$ und dem Reibungsbeiwert $f$, das ein Fluid der Dichte $\rho$ mit der mittleren Geschwindigkeit $u$ führt, gilt:



<a id="eq:dw"></a>

\[
\Delta P = f \frac{L}{D} \frac{\rho u^2}{2} + \rho g L \sin\theta\tag{53}
\]


wobei $\theta$ der Neigungswinkel des Rohrs gegen die Horizontale und $g$ die Erdbeschleunigung ist. Der Fanning-Reibungsbeiwert $f$ wird aus der impliziten **Colebrook–White**-Gleichung bestimmt:



<a id="eq:colebrook"></a>

\[
\frac{1}{\sqrt{f}} = -2\log_{10}\!\left(
        \frac{\varepsilon}{3.7\,D} + \frac{2.51}{Re\sqrt{f}}
    \right)\tag{54}
\]


wobei $\varepsilon$ die Rohrrauheit und $Re = \rho u D / \mu$ die Reynolds-Zahl ist. Gleichung [54](#eq:colebrook) wird iterativ gelöst (oder zur Initialisierung über die explizite Näherung von Swamee–Jain).

###### Beggs und Brill (1973)

Die Beggs–Brill-Korrelation ist die Standardmethode für die zweiphasige Gas–Flüssigkeit-Strömung. Sie sagt den örtlichen Flüssigkeitsanteil (Holdup) $H_L$ und einen Zweiphasen-Reibungsmultiplikator $\phi_{tp}$ aus der Froude-Zahl des Gemischs $Fr_m$, dem Flüssigkeits-Volumenanteil am Eintritt $\lambda_L$ und den Geschwindigkeitszahlen $N_{vL}$, $N_{vG}$ voraus.

Der gesamte Druckgradient wird zerlegt in



<a id="eq:bb_gradient"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{total}} =
        \left.\frac{dP}{dz}\right|_{\mathrm{fric}}
      + \left.\frac{dP}{dz}\right|_{\mathrm{el}}
      + \left.\frac{dP}{dz}\right|_{\mathrm{acc}}\tag{55}
\]


Der Reibungsterm verwendet die Dichte des Gemischs $\rho_m$ und den Zweiphasen-Reibungsbeiwert $f_{tp}$:


<a id="eq:bb_fric"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{fric}}
        = f_{tp}\,\frac{\rho_m u_m^2}{2D}\tag{56}
\]


Der Höhenterm (hydrostatisch) verwendet die örtliche mittlere Dichte:


<a id="eq:bb_el"></a>

\[
\left.\frac{dP}{dz}\right|_{\mathrm{el}}
        = \bar{\rho}\,g\sin\theta,
    \qquad
    \bar{\rho} = \rho_L H_L + \rho_G (1 - H_L)\tag{57}
\]


Die Strömungsformkarte unterscheidet vier Regime (getrennt, intermittierend, verteilt und Übergang), und die Holdup-Korrelation wird für jedes Regime mit einem Neigungskorrekturfaktor $\psi(\theta, H_L)$ angewendet. Der Reibungsbeiwert wird mit einem empirischen Multiplikator $e^S$ korrigiert, der von $\lambda_L / H_L^2$ abhängt:


<a id="eq:bb_ftwo"></a>

\[
f_{tp} = f_{ns}\,e^S\tag{58}
\]


wobei $f_{ns}$ der Reibungsbeiwert ohne Schlupf ist, ausgewertet bei der Reynolds-Zahl des Gemischs.

###### Lockhart und Martinelli (1949)

Die Lockhart–Martinelli-Korrelation setzt den Zweiphasen-Druckgradienten über den Zweiphasenmultiplikator $\phi_L^2$ mit dem Druckgradienten der einphasigen Flüssigkeit in Beziehung:



<a id="eq:lm_multiplier"></a>

\[
\left.\frac{dP}{dz}\right|_{tp}
        = \phi_L^2 \left.\frac{dP}{dz}\right|_{L}\tag{59}
\]


Der Multiplikator wird gegen den Martinelli-Parameter $X$ korreliert:


<a id="eq:martinelli_X"></a>

\[
X = \sqrt{\frac{(dP/dz)_L}{(dP/dz)_G}}\tag{60}
\]


Für $\phi_L^2$ wird die Parametrisierung nach Chisholm  verwendet:


<a id="eq:chisholm"></a>

\[
\phi_L^2 = 1 + \frac{C}{X} + \frac{1}{X^2}\tag{61}
\]


wobei die Konstante $C$ davon abhängt, ob jede Phase laminar ($C$ = 5 oder 10) oder turbulent ($C$ = 12 oder 20) strömt.

###### Petalas und Aziz (2000)

Das Petalas–Aziz-Modell ist ein mechanistischer, einheitlicher Ansatz, der eine umfassende Klassifikation der Strömungsformen und eigene Schließungsbeziehungen für jedes Regime verwendet, darunter geschichtete, Ringnebel-, Pfropfen- und dispergierte Blasenströmung. Es wird für Anwendungen mit hohem Druck und hohem Gas-Öl-Verhältnis empfohlen, bei denen empirische Korrelationen weniger zuverlässig sein können.

##### Thermisches Modell {#sec:thermal}

Das Temperaturprofil entlang jedes Rohrsegments wird aus der stationären Energiebilanz bestimmt:



<a id="eq:energy_pipe"></a>

\[
\dot{m}\,\frac{dh}{dz} = q(z) - \dot{m}\,g\sin\theta\tag{62}
\]


wobei $q(z) = U_o \pi D_o [T_{\mathrm{amb}}(z) - T(z)]$ der Wärmestrom je Längeneinheit ist, $U_o$ der gesamte Wärmedurchgangskoeffizient, bezogen auf den Außendurchmesser $D_o$, und $T_{\mathrm{amb}}(z)$ die Umgebungstemperatur.

Eine optionale **Joule-Thomson-Korrektur** berücksichtigt die isenthalpe Temperaturänderung, die den Druckverlust in kompressiblen Fluiden begleitet. Der Joule-Thomson-Koeffizient wird aus der Zustandsgleichung ausgewertet über



<a id="eq:jt"></a>

\[
\mu_{JT} = \left(\frac{\partial T}{\partial P}\right)_h
             = -\frac{1}{\dot{m}\,c_P}\left(\frac{\partial H}{\partial P}\right)_T\tag{63}
\]


Für emulgierte Öl-Wasser-Strömungen passt eine optionale **Korrektur der Emulsionsviskosität** (Yoshida et al.) die Viskosität des Gemischs an, um die durch die Tröpfchen bedingte Viskositätserhöhung zu berücksichtigen, die den Reibungsdruckverlust in ölkontinuierlichen Emulsionen erheblich beeinflussen kann.

##### Netzlöser {#sec:solver}

###### Problemformulierung

Das Netz wird als nichtlineares Optimierungsproblem formuliert. Die Entscheidungsvariablen $\mathbf{x}$ sind die unbekannten Quelldrücke und/oder Massenströme. Damit die Werte physikalisch sinnvoll (streng positiv) bleiben, werden die Variablen logarithmisch transformiert:



<a id="eq:log_transform"></a>

\[
x_i = \ln\!\left(\frac{v_i}{s_i}\right),
    \qquad v_i = s_i\,e^{x_i}\tag{64}
\]


wobei $v_i$ die physikalische Größe (Pa oder kg s$^{-1}$) und $s_i$ ein Skalierungsfaktor ist ($P_{\max}$ oder $\dot{m}_{\max}$).

Die zu minimierende Zielfunktion ist die Summe der quadrierten Knotenresiduen:



<a id="eq:objective"></a>

\[
F(\mathbf{x}) = \sum_k \left(r_{m,k}^2 + r_{P,k}^2 + r_{E,k}^2\right)\tag{65}
\]


Bei jeder Auswertung von $F$ werden alle Netzblöcke nacheinander berechnet (zuerst die Quellen, dann Rohre, Pumpen, Verdichter, Ventile und Abscheider), und die Knotenresiduen werden aus den resultierenden Stromzuständen zusammengesetzt.

###### Löser-Optionen

Es stehen zwei numerische Verfahren zur Verfügung:

- **Simplex** (Standard): ableitungsfreies Simplex-Verfahren von Nelder–Mead . Es ist für Netze mittlerer Größe robust und benötigt keine Gradienteninformation.

- **IPOPT**: Innere-Punkte-Optimierung  mit numerischen Gradienten, die durch finite Differenzen berechnet werden. Es kann bei großen oder steifen Netzen schneller konvergieren.

Die beiden genannten Verfahren stellen das Netz als Problem der kleinsten Quadrate über die Randdrücke und -ströme dar und bleiben aus Gründen der Abwärtskompatibilität erhalten; sie bilden weder vermaschte Netze noch Strömungsumkehr ab und sind langsamer als der im Folgenden beschriebene nodale Newton-Löser.

###### Nodaler Newton-Löser (Todini–Pilati)

Für neue Netze wird standardmäßig ein dünnbesetztes nodales Newton-Verfahren empfohlen, das auf dem Global Gradient Algorithm von Todini und Pilati  beruht. Die Unbekannten sind die Knotendrücke; man erhält sie, indem man in jeder Iteration ein reduziertes symmetrisches positiv definites lineares Gleichungssystem löst, und die Zweigströme ergeben sich aus den Knotendrücken. Weil jeder Zweigstrom ein Vorzeichen trägt, werden vermaschte Netze und Strömungsumkehr automatisch behandelt, unabhängig davon, in welcher Richtung das Rohr gezeichnet wurde, und das Verfahren konvergiert in wenigen Iterationen bis zu einer Kontinuität in Maschinengenauigkeit.

###### Strömungsmodelle

Der nodale Newton-Löser bietet zwei Strömungsmodelle. Im **inkompressiblen** (einphasigen) Modell ist jedes Rohr ein geschlossenes Druckverlustgesetz, nach Hazen–Williams  oder Darcy–Weisbach mit dem Reibungsbeiwert nach Churchill , plus die statische Druckhöhe; dies ist das Modell für Wasserverteilnetze. Im **kompositionellen** (mehrphasigen) Modell kapselt jedes Rohr das vollständige Zweiphasen-Rohrsegment ([Druckverlust (Ergun-Gleichung)](#sec:pressure_drop)) als Black Box, und eine äußere Schleife aktualisiert Druck und Temperatur jedes Zweigs, während der innere Newton-Schritt die Hydraulik löst; dies ist das Modell für Sammel- und Förder-Netze der Erdölförderung.

###### Räumliche Diskretisierung und Richardson-Extrapolation

Im kompositionellen Strömungsmodell wird jedes Rohr Inkrement für Inkrement durchlaufen, und dieser Durchlauf ist *erster Ordnung* in der Inkrementgröße: Wenn Sie das Inkrement halbieren, verschwindet etwa die Hälfte des verbleibenden Fehlers. Bei einer einphasigen Flüssigkeitsleitung ist das unerheblich, weil der Druckgradient entlang des Rohrs im Wesentlichen konstant ist und jede Diskretisierung dasselbe Ergebnis liefert. Bei mehrphasiger Strömung gilt das nicht: Holdup, örtliche Dichte und Phasengeschwindigkeiten ändern sich alle entlang des Rohrs, und bei einem Sammel- oder Förder-Netz kann sich der berechnete Durchsatz um einige Prozent zwischen der Diskretisierung, mit der das Netz gezeichnet wurde, und einem hinreichend feinen, konvergierten Gitter verändern. Das Gitter zu verfeinern, ist dafür ein schlechter Preis, denn bei Konvergenz erster Ordnung bringt der achtfache Aufwand nur etwa einen sechsmal kleineren Fehler.

Zwei Gitter und eine Extrapolation bringen erheblich mehr. Wenn $f(h)$ den Austrittszustand bezeichnet, der mit der Inkrementgröße $h$ berechnet wurde, ergibt ein Fehler erster Ordnung



<a id="eq:richardson"></a>

\[
f_{\mathrm{exact}} \;\approx\; 2\,f(h/2) - f(h),\tag{66}
\]


wodurch der führende Term entfällt. Wenn die **Richardson-Extrapolation** aktiviert ist, wird jedes Rohr auf seinem eigenen Gitter und auf einem doppelt so feinen Gitter ausgewertet, und [66](#eq:richardson) wird auf Austrittsdruck und Austrittstemperatur angewendet. Das kostet drei Rohrberechnungen statt einer, und im Gegenzug erreicht man damit in der Regel aus der Diskretisierung, die das Netz bereits enthält, ein konvergiertes Ergebnis.

Die Extrapolation wird nur dort angewendet, wo sie sinnvoll ist. Wenn die beiden Gitter um mehr als ein Viertel des Druckverlusts voneinander abweichen, liegt das Paar nicht im asymptotischen Bereich, es gibt keinen einzelnen führenden Term, der sich aufheben ließe, und das feinere Gitter wird ohne Extrapolation geliefert; dieselbe Rückfalllösung gilt, wenn der extrapolierte Zustand unphysikalisch wäre. Daraus ergibt sich auch die ehrliche Erwartung an diese Funktion: Sie korrigiert eine Diskretisierung, die bereits nahe am Ergebnis liegt, und ersetzt keine, die zu grob ist, um überhaupt im asymptotischen Bereich zu liegen. Ein Netz, dessen Durchsatz sich bei aufeinanderfolgenden Gitterverfeinerungen noch deutlich ändert, braucht mehr Inkremente und keine Extrapolation.

Die Option ist standardmäßig ausgeschaltet, weil sie den Aufwand jeder Rohrauswertung verdreifacht und das Ergebnis eines bestehenden Netzes verändert.

###### Freiheitsgrade

Vor der Lösung prüft das Modell, ob das Netz korrekt spezifiziert ist. Für jede Quelle bestimmt die Anzahl der festgelegten Größen (Druck, Massenstrom oder beide), welche Freiheitsgrade sie zum System beiträgt. Ein Netz mit nicht angeschlossenen Quellen oder unzureichenden Randbedingungen konvergiert nicht.

##### Dynamischer Modus {#sec:pn_dynamic}

Das Rohrnetz (*Pipe Network*) nimmt an einer dynamischen (zeitabhängigen) Simulation teil. Es ist ein *quasistationärer* Teilnehmer: In jedem Druck-Durchfluss-Schritt der Integration wird das Netz im stationären Zustand gegen die Randbedingungen dieses Zeitpunkts neu gelöst, mit dem Löser und dem Strömungsmodell, die dafür konfiguriert sind. Das Netz selbst hält keinen Inhalt zurück, sodass sich darin zwischen den Schritten nichts ansammelt, und das einzige Gedächtnis, das es von einem Schritt zum nächsten mitnimmt, ist seine konvergierte Lösung.

###### Gültigkeit

Die quasistationäre Behandlung gilt immer dann, wenn die interessierende Dynamik langsamer ist als die Durchlaufzeit der Leitung. Das deckt alles ab, was von der Regelung bestimmt wird: Füllstands- und Druckregelkreise, Bewegungen von Ventilen und Chokes, Bohrlochabsperrungen und Lastrampen. Es ist *kein* transientes hydraulisches Modell. Leitungsinhalt (Line Pack), Druckstöße und Wasserschläge werden nicht abgebildet, und ein Fall, dessen Ergebnis von ihnen abhängt, muss anders formuliert werden. Eine naheliegende Anordnung ist daher eine, bei der sich der Inhalt an anderer Stelle des Fließbilds befindet, in einem Behälter oder Tank, und das Netz die Hydraulik liefert: Die Leitung stellt sich in Sekunden ein, während der Behälter Dutzende von Minuten braucht, sodass das Netz der algebraische Teil des Problems ist und der Behälter den Zustand hält.

###### Schrittstruktur

Der Integrator von DWSIM teilt jeden Schritt in einen Druck-Durchfluss-Teil und einen Gleichgewichtsteil auf und kann sie mit unterschiedlichen Raten ausführen. Das Netz bewegt sich nur im Druck-Durchfluss-Teil, weil es ohne Inhalt nichts gibt, was der Gleichgewichtsteil ausgleichen könnte. Wenn in einem Schritt kein Gleichgewicht vorgesehen ist, löst das Netz trotzdem seine Hydraulik, überspringt aber den Flash seiner Randströme.

###### Warmstart

Jeder Schritt initialisiert den Löser mit den Knotendrücken, Zweigströmen, Temperaturen und gemischten Zusammensetzungen des vorherigen Schritts. Dadurch wird der dynamische Betrieb auf kompositionellen Netzen praktikabel: Ein Feldfall, der von einem Kaltstart aus Minuten braucht, löst einen Schritt in Sekunden, sobald er seiner eigenen Lösung folgt.

###### Zustand zwischen Versuchen

Eine implizite Integration oder eine Integration mit Schrittverdopplung löst dasselbe Intervall mehrfach vom selben Ausgangspunkt aus und stellt dazwischen den Zustand jedes Objekts wieder her. Das Netz übergibt den Warmstart, die vorgegebenen Stellgrößen der Aktoren, die Warteschlange der Befehle, die sich noch in ihrer Totzeit befinden, und die aktuellen Aktorpositionen. Weil alle vier wiederhergestellt werden, beginnen die wiederholten Versuche mit demselben Startwert und derselben Geometrie; andernfalls würde die Fehlerschätzung die Initialisierung des Lösers messen und nicht die Integration.

Weil das Netz keinen Inhalt hat, meldet es dem adaptiven Integrator keinen Bestand und beteiligt sich daher nicht an der Fehlerschätzung für die Schrittweite. Die Schrittweite wird von den Objekten bestimmt, die tatsächlich etwas ansammeln.

###### Aktordynamik

Wenn ein Regler einen Sprung auf einen Netzblock schreibt, ist das eine Unstetigkeit: Dem Löser wird ein Netz übergeben, das gesprungen ist, der Warmstart beschreibt es nicht mehr, und das Zweigmodell kann in einen Bereich geraten, in dem es keinen Gradienten zum Folgen bietet. Auch reale Stellglieder können nicht springen. Die Blöcke, deren Stellgröße normalerweise von einem Regler bestimmt wird, bewegen sich daher über ein Verzögerungsglied erster Ordnung mit Totzeit auf einen vorgegebenen Wert zu.







| **Block**              | **Stellgröße**                                  |
|:-----------------------|:------------------------------------------------|
| Ventil                 | Öffnung                                         |
| Choke                  | Bohrungsdurchmesser                             |
| Pumpe (ESP)            | Betriebsfrequenz                                |
| Pressure Control Valve | Einstelldruck (Durchflusssollwert im FCV-Modus) |
| Gaslift                | Förderrohrdruck an der Oberfläche               |



Ein Befehl, der zum Zeitpunkt $t$ ausgegeben wird, wird nach Ablauf der Totzeit $t_d$ zum Sollwert $x_{\mathrm{sp}}$, und die Aktorposition $x$ schreitet dann über einen Integrationsschritt $\Delta t$ gemäß der exakten Lösung von $\tau\,\dot{x} = x_{\mathrm{sp}} - x$ voran:



<a id="eq:pn_actuator"></a>

\[
x(t + \Delta t) = x(t)
        + \left[x_{\mathrm{sp}} - x(t)\right]
          \left(1 - e^{-\Delta t / \tau}\right)\tag{67}
\]


Weil die geschlossene Form statt eines expliziten Inkrements verwendet wird, hängt das Ergebnis nicht davon ab, wie der Integrator das Intervall unterteilt hat, und ein großer Schritt kann den Sollwert nicht überschwingen. Die Zeitkonstante $\tau$ und die Totzeit $t_d$ sind Eigenschaften jedes Blocks und werden mit dem Fließbild gespeichert. Beide sind standardmäßig null, was die verzögerungsfreie Bewegung exakt wiedergibt, sodass sich ein Netz, das vor der Einführung der Aktoren erstellt wurde, so verhält wie immer. Auf eine stationäre Lösung haben beide keinen Einfluss.

###### Regelung des Netzes

Jeder Block im Netz veröffentlicht seine eigenen Eigenschaften im Fließbild unter einem zusammengesetzten Namen der Form `<block>: <property>`. Ein PID-Regler im Fließbild kann daher einen Knotendruck oder einen Zweigstrom als Regelgröße lesen und eine Ventilöffnung, eine Choke-Bohrung oder den Einstellwert eines Pressure Control Valve als Stellgröße schreiben, ohne dass der Regler wissen muss, dass beide in einer einzigen Grundoperation liegen.

Wenn Regelgröße und Stellgröße unterschiedliche Einheiten und unterschiedliche Größenordnungen haben, was hier der übliche Fall ist (ein Durchfluss in kg s$^{-1}$, der durch einen Druck in Pa gehalten wird), sollten Sie die *Stellgrößenspanne* des Reglers so setzen, dass sein Ausgang auf der eigenen Skala der Stellgröße um einen Vorspann skaliert wird und nicht um den Sollwert der Regelgröße.

###### Spezifikationsregeln

Der dynamische Modus ist bei den Randbedingungen strenger als der stationäre Zustand, und die Regeln werden vor dem ersten Schritt geprüft und nicht mitten in einem Lauf. Mindestens eine Randbedingung muss einen Druck festlegen: Wenn alle Randbedingungen auf dem Durchfluss liegen, hat das Netz kein Druckniveau, und das nodale System ist singulär, was eine stationäre Lösung nur zufällig schließen konnte. Das Netz schreibt den Massenstrom seiner Randströme, daher sollten diese Ströme eine Dynamikspezifikation *Durchfluss* (*flow*) tragen; ein Randstrom, der auf einer Druckvorgabe bleibt, konkurriert mit dem Netz um dieselbe Variable, und das Ergebnis hängt dann von der Berechnungsreihenfolge ab.

###### Einstellungen







| **Einstellung**                   | **Einheit** | **Standard**         |
|:----------------------------------|:------------|:---------------------|
| Berechnungsrate Druck-Durchfluss  | Schritte    | 1                    |
| Fehlermodus                       | —           | Letzte Lösung halten |
| Maximale Lösungszeit              | s           | 0 (unbegrenzt)       |
| Aktualisierungsrate des Diagramms | Schritte    | 1                    |
| Aktor-Zeitkonstante $\tau$      | s           | 0                    |
| Aktor-Totzeit $t_d$             | s           | 0                    |



Die ersten vier sind Eigenschaften des Netzes und werden auf dem Reiter **Dynamik** (*Dynamics*) seines Editors eingestellt; die letzten beiden sind Eigenschaften jedes Aktorblocks. Wenn Sie die Berechnungsrate Druck-Durchfluss erhöhen, wird das Netz nur noch alle $N$ Schritte neu gelöst. Das lohnt sich, wenn ein großes kompositionelles Netz zu langsam ist, um in jedem Schritt gelöst zu werden, und seine Hydraulik viel schneller ist als der untersuchte Regelkreis. Der Fehlermodus legt fest, was geschieht, wenn ein Schritt nicht gelöst wird: Wenn die letzte Lösung gehalten und eine Warnung ausgegeben wird, übersteht die Integration einen einzelnen fehlerhaften Schritt, während ein Abbruch den Lauf an dieser Stelle beendet. Die maximale Lösungszeit ist eine Obergrenze in Echtzeit für einen Schritt, und die Aktualisierungsrate des Diagramms begrenzt, wie oft der geöffnete Netzeditor während eines Laufs neu aufgebaut wird.

Um ein Rohrnetz im dynamischen Modus zu betreiben, ist die höhere Abonnementstufe erforderlich. Anders als bei der Wahl des Lösers, bei der auf ein langsameres Verfahren zurückgefallen wird, gibt es hier nichts, worauf zurückgefallen werden könnte.

##### Förderbohrungen und Knotenpunktanalyse {#sec:pn_nodal}

Mit dem nodalen Newton-Löser und dem kompositionellen Strömungsmodell dient das Rohrnetz (*Pipe Network*) zugleich als Werkzeug für stationäre Fördernetze und für die Knotenpunktanalyse. Eine Förderbohrung wird aus einer **Inflow-Performance-Beziehung** (IPR) an der Sandfläche, einem Steigrohrstrang aus einem oder mehreren mehrphasigen Rohrsegmenten und einem **Choke** am Bohrlochkopf zusammengesetzt; Verteiler und Exportleitungen sammeln dann mehrere Bohrungen in einem gemeinsamen System.

###### Inflow Performance (IPR)

Der IPR-Block legt den Durchsatz fest, den die Lagerstätte an die Bohrlochsohle liefert, als Funktion der Absenkung $P_r - P_{wf}$, wobei $P_r$ der Lagerstättendruck und $P_{wf}$ der fließende Bohrlochsohlendruck  ist. Es stehen zwei Formen zur Verfügung: ein linearer Produktivitätsindex,


<a id="eq:ipr_pi"></a>

\[
q = J\,(P_r - P_{wf}),\tag{68}
\]


und die Lösungsgastrieb-Beziehung nach Vogel für gesättigte Lagerstätten,


<a id="eq:ipr_vogel"></a>

\[
\frac{q}{q_{\max}} = 1 - 0.2\,\frac{P_{wf}}{P_r}
                          - 0.8\left(\frac{P_{wf}}{P_r}\right)^{\!2}.\tag{69}
\]


Zwischen der Lagerstättengrenze und dem Bohrlochsohlenknoten angeordnet, schließt die IPR zusammen mit dem Steigrohr, das das Fluid zur Oberfläche fördert, die Zufluss-Abfluss-Analyse (IPR $\times$ VLP).

###### Choke am Bohrlochkopf

Der Choke ist eine unterkritische Drosselstelle, die durch einen Bohrungsdurchmesser und einen Durchflusskoeffizienten definiert ist. Für kritische (schallnahe) Strömung bietet er ein mechanistisches Blendenmodell, das den Durchsatz beim kritischen Druckabfall über die Bohrung begrenzt, sowie eine Korrelation für Bohrlochkopf-Chokes vom Typ Gilbert ,


<a id="eq:gilbert"></a>

\[
P_1 = \frac{A\,q_L\,\mathrm{GLR}^{B}}{d^{C}},\tag{70}
\]


wobei $P_1$ der Vordruck, $q_L$ der Brutto-Flüssigkeitsdurchsatz, GLR das Gas-Flüssigkeit-Verhältnis der Förderung und $d$ die Bohrungsgröße ist, mit wählbaren Koeffizientensätzen (Gilbert, Ros, Baxendell, Achong oder ein einstellbarer eigener Satz). GLR und Flüssigkeitsdurchsatz stammen aus einem Flash des geförderten Fluids bei Normbedingungen, sodass das Gilbert-Modell auf einem kompositionellen Netz anwendbar ist; ein Trockengas- oder Totöl-Strom fällt auf die mechanistische Blende zurück.

###### Künstliche Förderung

Ein **Pumpe**-Block im Steigrohr stellt eine elektrische Tauchkreiselpumpe (ESP) dar. Ihre optionale Minderung durch freies Gas bildet den Förderhöhenverlust durch freies Gas am Ansaugstutzen ab: Der Gasvolumenanteil (GVF) am Ansaugstutzen wird aus einem Flash beim aktuellen Ansaugdruck gelesen, und die erzeugte Förderhöhe wird mit einem Faktor skaliert, der linear von eins (unterhalb eines einstellbaren Einsatz-GVF) auf null bei einem einstellbaren Gaslock-GVF fällt . Weil der Ansaugdruck direkt aus der Lösung übernommen wird, folgt die Minderung dem Betriebspunkt. Die **Gaslift**-Injektion wird an einem Knoten modelliert, an dem sich das eingespeiste Gas mit dem geförderten Fluid mischt und mit ihm flasht; die Förderung folgt dann der klassischen Gaslift-Leistungskurve, die mit der Injektion bis zu einem Optimum ansteigt und wieder fällt, wenn das zusätzliche Gas den Reibungsgradienten erhöht .

##### Flow-Assurance-Prüfungen {#sec:pn_flowassurance}

Wenn Sie ein gelöstes Rohrsegment auswählen und im Menü Werkzeuge des Designers *Flow Assurance* wählen, wird das Rohr über seine Länge anhand einer Reihe von Integritätsgrenzen geprüft. Jede Prüfung liest das konvergierte hydraulische Profil des Segments, sodass die Ergebnisse mit dem gelösten Netz übereinstimmen; wenn einem Fluid die Phase oder die Daten fehlen, die eine Prüfung braucht, meldet diese Prüfung einfach kein Risiko.

- **Erosion**: die Grenze der Erosionsgeschwindigkeit nach API RP 14E , $V_e = C/\sqrt{\rho_{ns}}$, ausgewertet mit der Dichte des Gemischs ohne Schlupf $\rho_{ns} = \lambda_L\rho_L + (1-\lambda_L)\rho_g$; das Diagramm zeichnet die Geschwindigkeit des Gemischs gegen die Grenze und markiert jedes Inkrement, in dem das Verhältnis eins erreicht.

- **Hydrat**: die Hydratbildungstemperatur bei den Rohrdrücken, aus den Erdgashydrat-Modellen (van der Waals–Platteeuw in der Umsetzung von Parrish und Prausnitz, Klauda–Sandler und Chen–Guo)  , entlang des Verlaufs interpoliert; die Strömungstemperatur wird darübergelegt, und die Strecke, die in den Hydratbereich abkühlt, wird schattiert. Dazu muss Wasser im Fluid enthalten sein.

- **Wachs**: die Wachsausscheidungstemperatur (Trübungspunkt), bestimmt als die höchste Temperatur, bei der sich beim Rohrdruck erstmals eine feste Wachsphase ausscheidet, im Fest–Flüssig-Gleichgewichts-Flash des Programms ; Inkremente, in denen die Strömungstemperatur darunter fällt, werden markiert. Dazu sind Komponenten mit Schmelzdaten erforderlich (schwere Paraffine).

- **Asphalten**: eine orientierende Stabilitätsprüfung nach de Boer , die das Öl (kein Problem, leicht bis mäßig oder stark) anhand seiner Dichte im Lagertank und der Übersättigung $P_r - P_b$ am Eintritt einstuft und das streng berechnete Blasenpunktprofil gegen den Strömungsdruck zeichnet; dabei wird markiert, wo das Rohr den Blasenpunkt kreuzt. DWSIM hat kein Asphalten-Modell aus ersten Prinzipien, daher sind die Grenzen nach de Boer eine orientierende Prüfung, die an die Felderfahrung anzupassen ist. Dazu ist ein Öl mit Blasenpunkt erforderlich.

- **Flüssigkeitsansammlung (Liquid Loading)**: für Gasbohrungen das Tröpfchenkriterium nach Turner , wobei die kritische Gasgeschwindigkeit


<a id="eq:turner"></a>

\[
V_c = \frac{C\,\sigma^{1/4}(\rho_L - \rho_g)^{1/4}}{\rho_g^{1/2}}\tag{71}
\]


  (SI-Konstante $C = 6.558$, der um 20 % angepasste Wert; der nicht angepasste Wert nach Coleman ist 5.464) gegen die Leerrohrgeschwindigkeit des Gases gezeichnet wird; Inkremente, in denen die Gasgeschwindigkeit unter $V_c$ fällt, werden als Liquid Loading markiert. Dazu ist eine zweiphasige Gas–Flüssigkeit-Strömung erforderlich.

##### Analyse von Belägen und Korrosion {#sec:pn_scaling}

Wenn Sie ein gelöstes Rohrsegment auswählen und im Menü Werkzeuge *Scaling & Corrosion* wählen, wird die Elektrolyt-Wasserchemie mit der Rohrleitung gekoppelt, eine Fähigkeit, die gängigen Werkzeugen für nodale Netze fehlt. Inkrement für Inkrement berechnet es aus dem örtlichen pH-Wert und der ionischen Speziation die $\mathrm{CO_{2}}$/$\mathrm{H_{2}S}$/$\mathrm{O_{2}}$-Korrosionsrate (de Waard–Milliams mit dem Filmfaktor nach NORSOK M-506 und dem Screening auf Sulfid-Spannungsrisskorrosion nach NACE MR0175)  und die Neigung zur Belagbildung durch Mineralien, ausgedrückt als Sättigungsindizes für Calcit, Baryt, Gips, Anhydrit, Coelestin, Siderit und andere,


<a id="eq:si"></a>

\[
\mathrm{SI} = \log_{10}\!\left(\frac{\mathrm{IAP}}{K_{sp}}\right) > 0\tag{72}
\]


wobei Werte über null eine Übersättigung anzeigen . Die Ansicht zeichnet die Korrosionsrate und die Sättigungsindizes gegen die Entfernung und zeigt den vollständigen Bericht der Erweiterung, einschließlich der Inhibitordosierung und der Abschätzungen der Restlebensdauer nach API 570/579 . Dazu muss das geförderte Wasser die Ionen-Komponenten der Sole enthalten (die *(ion)*-Spezies der Elektrolytdatenbank von DWSIM) zusammen mit $\mathrm{CO_{2}}$/$\mathrm{H_{2}S}$, und die Erweiterung *Corrosion & Scaling* muss installiert sein.

##### Black-Oil-Fluide und PVT-Kalibrierung {#sec:pn_blackoil}

Für Erdölnetze kann ein Fluid mit dem Stoffdatenpaket **Black Oil** modelliert werden, das das geförderte Fluid durch sein Lösungs-Gas-Öl-Verhältnis $R_s$, den Ölformationsvolumenfaktor $B_o$, den Blasenpunkt $P_b$ und die Phasenviskositäten darstellt und nicht durch eine vollständige kompositionelle Beschreibung. Die Korrelationen sind die von Standing für $R_s$, $P_b$ und $B_o$ , die von Beggs–Robinson für die Ölviskosität  und die von Dranchuk–Abou-Kassem für den Realgasfaktor .

Weil diese Korrelationen allgemein gehalten sind, bietet der Black-Oil-Komponenten-Editor einen Schritt zur Kalibrierung mit Labor-PVT-Daten. Geben Sie die gemessenen PVT-Punkte ein (Druck, Temperatur und beliebige der Größen $R_s$, $B_o$ und Ölviskosität) zusammen mit einem gemessenen Blasenpunkt und der Lagerstättentemperatur ein, und *Calibrate* passt für jede Größe einen Korrekturmultiplikator an, und zwar als Mittelwert der Verhältnisse von gemessenem zu korreliertem Wert. Die vier Multiplikatoren (standardmäßig eins, was unkalibriert bedeutet) werden mit der Komponente gespeichert (`BO_RsMult`, `BO_BoMult`, `BO_PbMult`, `BO_OilViscMult`) und bei jeder Auswertung sowie in der Flash-Aufteilung auf $R_s$, $B_o$, $P_b$ und die Ölviskosität angewendet, sodass ein Black-Oil-Fluid an einen Laborbericht angepasst werden kann, ohne das Black-Oil-Modell zu verlassen.

##### Analysewerkzeuge und Diagramme {#sec:pn_tools}

Das Menü Werkzeuge des Designers fasst die Analyseansichten zusammen. Neben *Flow Assurance* und *Scaling & Corrosion* bietet es:

- **Profile der ausgewählten Rohre darstellen**: ordnet die ausgewählten Rohrsegmente über ihre gemeinsamen Knoten vom Anfang bis zum Ende und fügt ihre Profile je Inkrement nach kumulierter Entfernung zusammen, sodass sich ein einziger Verlauf entlang eines Bohrstrangs oder Strömungswegs ergibt (Druck, Temperatur, Holdup, Phasengeschwindigkeiten und mehr).

- **Knotenpunktanalyse-Diagramm (IPR $\times$ VLP)**: stellt für eine Förderbohrung die Zufluss- (IPR) und Abflusskurven (VLP) als fließenden Bohrlochsohlendruck über dem Durchsatz dar und markiert den Betriebspunkt im Schnittpunkt. Die Kurven werden aus denselben Zweigmodellen aufgebaut, die der Löser verwendet , sodass der Betriebspunkt mit dem gelösten Netz übereinstimmt.

- **Feldbericht**, **Gaslift-Zuteilung** und **Feldziel** vervollständigen die Werkzeuge der Produktionsanalyse.

- **Rohrnetzbericht...** (*Pipe Network Report...*): öffnet den Bericht des Netzes im Berichtsfenster des Fließbilds, mit Tabellen der Blöcke nach Art und durchgehenden Profilen entlang von Pfaden aus mehreren Rohrsegmenten (Abschnitt [Rohrnetzbericht](#sec:pn_report)).

##### Fackel- und Entlastungsnetze {#sec:pn_flare}

Ein Fackelnetz ist ein Rohrnetz, dessen Quellen Druckentlastungseinrichtungen sind und dessen einzige Druckrandbedingung die Atmosphäre hinter der Fackelspitze ist. Der nodale Löser liefert dann implizit den aufgebauten Gegendruck an jeder Einrichtung zurück. Für diese Aufgabe stehen vier Blöcke und ein Strömungsmodell zur Verfügung.

An ein solches Netz werden zwei verschiedene Fragen gestellt, und jede hat ihren eigenen Befehl im Menü Werkzeuge des Netzeditors. Wenn das Netz bereits besteht und die Frage lautet, ob es die Entlastungslasten aufnimmt, übernimmt *Bestehendes Fackelnetz nachrechnen (Nachrechnung)* (*Rate Existing Flare Network (Rating)*) die Rohrgrößen und die Blenden unverändert, rechnet die Szenarien und berichtet, was die Prüfung besteht und was nicht; der Befehl ändert keine Größe. Wenn das Netz gerade ausgelegt wird und die Frage lautet, welche Größen es braucht, vergrößert *Fackelnetz dimensionieren* (*Size Flare Network*) die Rohre, bis jede Grenze eingehalten wird. Beide lesen dieselben Eingaben: die Entlastungseinrichtungen, die Rohre und die weiter unten beschriebenen Entlastungsszenarien.

###### Entlastungseinrichtung

Eine spezialisierte Quelle (PSV, Sicherheitsventil mit Balg oder gesteuertes Ventil, Berstscheibe), die ihren Entlastungsstrom, ihre Zusammensetzung (ihren zugehörigen Strom) und ihre Temperatur am Austrittsflansch in den Knoten einspeist. Aus dem gelösten Knotendruck gibt sie nach API 520 Teil I  den gesamten und den aufgebauten Gegendruck als Prozentsatz des Ansprechdrucks (Überdruck) im Vergleich zum zulässigen Wert ihres Typs aus: Der aufgebaute Gegendruck eines konventionellen Ventils darf seine zulässige Überdrucksteigerung nicht überschreiten (10 % bei 10 % Überdruck), der gesamte Gegendruck eines Balgventils wird auf 30 % begrenzt (mit der Kapazitätskorrektur $K_b$ nach Abbildung 30 für die zulässige Überdrucksteigerung bis zu 50 %) und der eines gesteuerten Ventils auf 50 %. Außerdem gibt sie das Strömungsregime aus (kritisch, wenn der Gegendruck unter dem Druck für kritische Strömung liegt), die effektive Fläche, die ihr Durchsatz benötigt (Gas, Flüssigkeit mit der Viskositätskorrektur und dem Faktor $K_w$ nach Abbildung 31, oder zweiphasig nach der Omega-Methode), die Düse nach API 526 , die sie aufnimmt, und die Nennkapazität der installierten Düse bei diesem Gegendruck. Im Modus *Rated Capacity* ist der eingespeiste Durchsatz die Kapazität der installierten Düse; im Modus *Dimensionierung* (*Sizing*) ist der Durchsatz vorgegeben, und die Düse wird ausgegeben.

###### Strömungsmodell für kompressible Gase

Für Gassammelleitungen verwendet das Netz das Strömungsmodell *Compressible Gas*: Jedes Rohr wird in Inkrementen mit der Impulsbilanz


<a id="eq:pn_gasmarch"></a>

\[
-\mathrm{d}p = \frac{f}{D}\,\frac{\rho v^2}{2}\,\mathrm{d}x
    + K_f\,\frac{\rho v^2}{2}\,\frac{\mathrm{d}x}{L}
    + G^2\,\mathrm{d}\!\left(\frac{1}{\rho}\right) + \rho g\,\mathrm{d}z\tag{73}
\]


durchlaufen, wobei $G$ die Massenstromdichte, $f$ der Reibungsbeiwert nach Churchill und $K_f$ der Widerstand der Einbauten ist, der über die Länge verteilt wird; der Gaszustand folgt standardmäßig dem isothermen Pfad, den API 521 für Abblaseleitungen als den etwas konservativeren empfiehlt, oder dem adiabaten Pfad (Fanno). Jedes Rohr gibt seine maximale und seine Austritts-Mach-Zahl im Vergleich zu einem Grenzwert je Rohr aus (0.5 in Sammelleitungen, 0.7 in Nebenleitungen bei kurzen Spitzenlasten ), den Austrittsdruck bei Schallgeschwindigkeit, wenn es drosselt, die minimale Temperatur entlang des Rohrs und die Reibungs-, Beschleunigungs- und statischen Anteile seines Druckverlusts. Ein gedrosseltes Rohr kann nicht mehr als seinen Schalldurchsatz führen, was der Löser über eine glatte Barriere erzwingt, damit das Netz weiterhin konvergiert; zweiphasige Entlastung verwendet weiterhin das kompositionelle Modell.

###### Knockout-Behälter, Sperrbehälter und Fackelspitze

Der Knockout-Behälter ist der Inline-Abscheider mit der Dimensionierungsprüfung nach API 521: Die zulässige Dampfgeschwindigkeit aus dem Absetzen des Auslegungströpfchens (300 bis 600 $\mu$m) wird mit der tatsächlichen Geschwindigkeit verglichen, ebenso das Holdup-Volumen, das die Flüssigkeit des Szenarios benötigt, mit dem verfügbaren. Der Sperrbehälter (Seal Drum) ist ein Einwegzweig, dessen Druckverlust die Sperrhöhe $\rho_s g h$ plus ein Geschwindigkeitshöhen-Verlust ist. Die Fackelspitze lässt die Austrittsgeschwindigkeitshöhe bei der Austrittsdichte abfallen, begrenzt den Durchsatz auf den Schallwert der Spitze und prüft die Austritts-Mach-Zahl; außerdem berechnet sie die Wärmefreisetzung aus dem unteren Heizwert des Gemischs, die Flammenlänge $L = 0.00326\,Q^{0.478}$, die vom Wind abgelenkte Flamme nach dem Verzerrungsdiagramm von API 521 (ihre horizontale und vertikale Ausdehnung über dem Verhältnis von Wind- zu Austrittsgeschwindigkeit, der Flammenmittelpunkt bei der Hälfte beider), die Strahlungswärme an einem Zielpunkt


<a id="eq:pn_radiation"></a>

\[
K = \frac{\tau F Q}{4 \pi D^2}\tag{74}
\]


mit der Transmissivität $\tau$ und dem Strahlungsanteil $F$ nach API 521, die Kaminhöhe, die $K$ auf einen Grenzwert senkt (4.73 kW m$^{-2}$, wo Notmaßnahmen von wenigen Minuten nötig sind, 1.58 kW m$^{-2}$ bei Dauerbelastung), und den Schalldruckpegel in 30 m Entfernung, $L_{30} = L(\mathrm{PR}) + 10\log_{10}(\tfrac{1}{2} m c^2)$, gedämpft um $20\log_{10}(r/30)$ auf den Zielpunkt .

###### Entlastungsszenarien und Lastfälle

Ein Szenario ist ein Störfall: die Einrichtungen, die gemeinsam entlasten, und ihre Durchsätze; eine Einrichtung, die das Szenario nicht nennt, bleibt geschlossen. Die *Entlastungsszenarien* (*Relief Scenarios*) im Menü Werkzeuge führen die Tabelle aus Einrichtungen und Szenarien, rechnen jedes Szenario der Reihe nach (jede Lösung startet mit der vorherigen warm) und benennen das maßgebende Szenario je Einrichtung (die größte Reserve gegenüber dem zulässigen Gegendruck), je Rohr (die höchste Mach-Zahl) und insgesamt; das Netz bleibt unter dem maßgebenden Szenario gelöst, und die Eigenschaft *Active Relief Scenario* wählt das Szenario aus, das jede spätere Lösung vorgibt. Die *Entlastungslastfälle* (*Relief Load Cases*) berechnen die Durchsätze aus dem Fließbild nach den Methoden von API 521: Brand an einem benetzten Behälter ($Q = C F A^{0.82}$ auf der benetzten Fläche innerhalb der Brandzone, $W = Q/\lambda$ beim Entlastungsdruck), Brand an einem gasgefüllten Behälter (Form mit Wandtemperatur), blockierter Austritt hinter einer Pumpe (Förderhöhenkurve) oder ein weit geöffnetes Regelventil (ISA-Formen für Gas, Flüssigkeit und Zweiphasen), Ausfall eines Regelventils in Offen-Stellung und Gasdurchbruch, Kühlungsausfall und abnormale Wärmezufuhr ($W = Q/\lambda$), thermische Ausdehnung einer eingeschlossenen Flüssigkeit ($W = \alpha_v Q/c_p$), Rohrbruch im Wärmeübertrager (doppelte Rohrfläche: gedrosseltes oder Unterschall-Gas, Blende bei Flüssigkeit, Omega bei Zweiphasen) und zusammengesetzte Fälle, die andere summieren. Das geschützte Fließbildobjekt liefert Geometrie, Leistung, Kurve und Drücke; ein in ein Szenario geschriebener Fall wird bei jedem Stapellauf neu berechnet. Der *Bericht zum Fackelnetz* (*Flare Network Report*) fasst die Tabellen zu Einrichtungen, Rohren, Ausrüstung und Strahlung aller Szenarien zusammen.

###### Nachrechnung eines bestehenden Netzes

*Bestehendes Fackelnetz nachrechnen (Nachrechnung)* im Menü Werkzeuge beantwortet die Frage, ob ein bereits gebautes Netz seine Entlastungslasten aufnimmt. Das Vorgehen ist das folgende.

1.  Zeichnen Sie das Netz so, wie es gebaut ist: eine *Entlastungseinrichtung* (*Relief Device*) je Ventil oder Berstscheibe, die Abblaseleitungen, Stichleitungen und Sammelleitungen als *Rohr*-Blöcke (*Pipe*) mit ihrer tatsächlichen Länge und ihrem Innendurchmesser, den Abscheidebehälter, den Tauchtopf und die Fackelspitze, wenn das System sie hat, und am Ende eine *Senke* (*Sink*) mit einer Druckvorgabe (die Atmosphäre).

2.  Wählen Sie an jeder Entlastungseinrichtung den zugehörigen Stoffstrom aus (das Fluid, das sie entlastet), geben Sie den Ansprechdruck und die Drucküberschreitung ein, wählen Sie den Typ der Einrichtung und wählen Sie die *Installierte Blende* (*Installed Orifice*), die auf ihrem Typenschild steht.

3.  Wählen Sie unter *Einstellungen* (*Settings*) den Löser *Nodales Newton-Verfahren* (*Nodal Newton*) und das Strömungsmodell *Kompressibles Gas* (*Compressible gas*).

4.  Öffnen Sie *Bestehendes Fackelnetz nachrechnen (Nachrechnung)*, klicken Sie auf *Entlastungsszenarien* (*Relief Scenarios*) und fügen Sie je Störfall ein Szenario hinzu (Brand in der Anlage, Stromausfall, blockierter Austritt), mit der Rate jeder Einrichtung, die darin entlastet. Wenn die Raten nicht bekannt sind, berechnet *Entlastungslastfälle* (*Relief Load Cases*) sie aus dem Fließbild nach den Verfahren von API 521.

5.  Lesen Sie die Registerkarte *Checkliste der Eingaben* (*Input checklist*). Jede Zeile nennt einen Block, sagt, was fehlt und wo es einzugeben ist. Die mit *Beheben* (*Fix*) markierten Zeilen stoppen die Nachrechnung, die mit *Überprüfen* (*Review*) markierten Zeilen sollten Sie ansehen, und die mit *Hinweis* (*Note*) markierten Zeilen dienen der Information. Klicken Sie nach jeder Korrektur auf *Eingaben prüfen* (*Check Inputs*).

6.  Klicken Sie auf *Netz nachrechnen* (*Rate Network*).

Danach rechnet die Nachrechnung jedes Szenario am Netz im gebauten Zustand. Wenn die Option *Auch jede Einrichtung einzeln mit der Nennkapazität ihrer Blende berechnen* angekreuzt ist, fügt sie je Einrichtung einen Lauf mit der Kapazität ihrer installierten Blende hinzu, weil API 520 Part II (Abschnitt 5.3)  die Stichleitung und die Abblaseleitung einer Einrichtung mit ihrer Nennkapazität prüft. Die Rohrgrößen und die Blenden sind nach dem Lauf dieselben wie vorher, und das Diagramm bleibt unter dem ungünstigsten der Szenarien der Liste gelöst.

Die Ergebnisse stehen in fünf Registerkarten. *Befunde* (*Findings*) listet in Sätzen auf, was die Prüfung nicht besteht: die Einrichtung oder das Rohr, das Szenario, den Wert im Vergleich zu seiner Grenze und, bei einer Einrichtung über ihrem zulässigen Gegendruck, das Rohr mit dem größten Druckverlust auf seinem Weg zur Fackel, das der erste Kandidat für eine größere Nennweite ist. *Entlastungseinrichtungen* (*Relief devices*) enthält zwei Beurteilungen je Einrichtung. Die Kapazitätsbeurteilung vergleicht die Blendenfläche, die die größte Last beim Gegendruck dieses Szenarios braucht (API 520 Part I), mit der installierten Fläche, als Prozentwert: Über 100 % ist die installierte Blende für die Last zu klein. Die Gegendruckbeurteilung vergleicht den aufgebauten Gegendruck eines konventionellen Ventils oder den Gesamtgegendruck der anderen Typen mit dem zulässigen. Wenn der Gegendruck in einem Szenario den Entlastungsdruck erreicht, kann die Einrichtung überhaupt nicht abblasen, und die Zeile sagt das. *Rohre* (*Pipes*) gibt die höchste Mach-Zahl jedes Rohrs im Vergleich zu seiner Grenze an und sagt, ob es verstopft, mit dem Szenario, das maßgebend ist. *Behälter, Wasserverschluss und Fackelkopf* gibt die Dampfgeschwindigkeit des Abscheidebehälters, den Druckverlust des Tauchtopfs und die Mach-Zahl am Austritt der Fackelspitze im Vergleich zu ihren Grenzen an. *Bericht* (*Report*) enthält dieselben Tabellen als ein Dokument, das *Bericht kopieren* (*Copy Report*) in die Zwischenablage legt. *Szenariodetails* (*Scenario Details*) öffnet den Bericht zum Fackelnetz (*Flare Network Report*) mit den Tabellen jedes Szenarios, einschließlich der Strahlungsszenarien.

Das Netz besteht die Prüfung, wenn in jedem Lauf jede Einrichtung, jedes Rohr und jedes Ausrüstungselement innerhalb seiner Grenzen liegt; die Eigenschaft *Flare Rating Pass* des Blocks hat dann den Wert 1. Wenn ein Szenario nicht konvergiert, sagt die Nachrechnung das in den Befunden, und die Zahlen dieses Szenarios sind nur als Richtwerte zu lesen.

###### Auslegung

*Fackelnetz dimensionieren* ist der Auslegungsbefehl: Er ändert die Rohrgrößen und ist deshalb nicht der richtige Befehl für ein Netz, das nur geprüft wird. Er vergrößert die zur Dimensionierung markierten Rohre durch die Nennweiten nach ASME B36.10  (Standard- oder extrastarke Wand), wobei er bei jedem Durchgang jedes Szenario rechnet, dazu je ein Szenario pro Einrichtung allein mit der Nennkapazität ihrer installierten Blende, da API 520 Part II (Abschnitt 5.3)  die Stichleitungen und Abblaseleitungen einer Einrichtung nach ihrer Nennkapazität und die gemeinsamen Sammelleitungen nach den erforderlichen Kapazitäten dimensioniert, bis kein Rohr seine Mach-Grenze überschreitet oder verstopft und jede Einrichtung innerhalb ihres zulässigen Gegendrucks liegt: Eine Verletzung der Mach-Grenze vergrößert die Bohrung um den Faktor $\sqrt{\mathrm{Ma}/\mathrm{Ma}_{\max}}$, und eine Verletzung des Gegendrucks vergrößert das Rohr mit dem größten Druckverlust auf dem Weg der Einrichtung zur Fackel. Einrichtungen im Modus Dimensionierung erhalten die Blende nach API 526, die ihr maßgebendes Szenario braucht. Die Befunde zu Abscheidebehälter, Tauchtopf und Fackelspitze bleiben im Bericht für den Ingenieur.

###### Werkzeug zur Auslegung des Fackelkamins

*Fackelkamin auslegen* (*Size Flare Stack*) im Menü Werkzeuge übernimmt die ausgewählte Fackelspitze (ihr Gas aus der letzten Lösung) oder eingegebene Werte und arbeitet die Abschnitte 4.4.2 und 5.4.3 von API RP 521  ab: den Spitzendurchmesser für eine Auslegungs-Mach-Zahl (5.4.3.1.1, Gleichung 24; 0.2 für Normaldurchsätze, 0.5 für eine kurze Spitze), den Druckverlust der Spitze, die Wärmefreisetzung und die Flammenlänge (Abbildung 9), die vom Wind abgelenkte Flamme (Abbildung 10), die Kaminhöhe, die eine Strahlungsgrenze an einem Zielpunkt einhält (Gleichung 20 mit der Transmissivität nach C-2, Sonnenstrahlung hinzugefügt), und die radialen Profile in Windrichtung und gegen die Windrichtung vom Kamin aus für die Strahlungswärme, für die Gleichgewichtstemperatur einer exponierten Oberfläche (die Wärmebilanz nach 4.4.2.3.2, absorbierte Strahlung gegen Konvektion und Rückstrahlung), für die Expositionsdauer bis zur Schmerzgrenze (Tabelle 7) und für den Lärm (5.4.4.3). Außerdem verfolgt es das Gas im Steigrohr aufwärts, isotherm oder adiabat mit Reibung, Einbauten und Schwerkraft, und gibt die Profile für Druck, Temperatur, Geschwindigkeit und Mach-Zahl sowie den Fußdruck aus, den der Kamin auf die Sammelleitung bringt. Die ausgelegte Spitze und der Kamin können in den Block geschrieben werden.

###### Werkzeug zur Auslegung des Knockout-Behälters

*Knockout-Behälter auslegen* (*Size Knockout Drum*) folgt 5.4.2.1: die Absetzgeschwindigkeit des Auslegungströpfchens aus dem Widerstandsbeiwert (Abbildung 20, Gleichungen 30 und 32), ein stehender Behälter nach der Dampffläche und dem Flüssigkeits-Holdup (Gleichungen 46 bis 49) und der liegende Behälter nach der Probiertabelle der Norm (Tabellen 13 und 14): für jeden Durchmesser die Segmente für Slop und Holdup-Flüssigkeit, der verbleibende Dampfraum, die Absetzzeit durch ihn hindurch, die Dampfgeschwindigkeit bei einem oder zwei Durchgängen und die minimale zylindrische Länge; der kleinste Mantel wird gewählt, und jeder zulässige Versuch kann in den Block geschrieben werden.

###### Die Fackel im 3D-Fenster

*Fackel in 3D* (*Flare in 3D*), das aus dem Dialog zur Auslegung des Fackelkamins und aus dem Bericht zum Fackelnetz geöffnet wird, zeichnet den Kamin einer Fackelspitze in seiner wahren Größe im 3D-Fenster von DWSIM, mit der Flamme entlang ihrer Achse nach Abbildung 10, und das Strahlungsfeld nach dem einfachen Ansatz von API RP 521  über der Anlage. Der Kamin steht an der Anlagenposition des Eintrittsknotens der Spitze, im Bezugssystem des 3D-Anlagenmodells, und Sie können ihn im Fenster an eine neue Stelle ziehen, die der Knoten übernimmt. Der Flammenmittelpunkt liegt auf halber Länge der Flammenachse (C.2.5), und an jedem Punkt ist die Strahlung $K = \tau F Q / (4 \pi D^2)$, wobei $D$ vom Flammenmittelpunkt aus gemessen wird und $\tau$ aus Gleichung C-2 stammt. Die Bodenkurven bei den Werten aus Tabelle 8 (1.58, 4.73, 6.31, 9.46 und 15.77 kW/m$^2$ oder Ihren eigenen) stammen aus einem Gitter nach dem Marching-Squares-Verfahren, am Boden oder in einer gewählten Höhe, und die Isothermen einer exponierten Oberfläche stammen aus derselben Wärmebilanz wie im Auslegungswerkzeug. Für jede Windrichtung biegt der ungünstigste Wind den Flammenmittelpunkt zu jedem Punkt hin, sodass das Feld nur vom Abstand $\rho$ von der Kaminachse abhängt, mit einem horizontalen Abstand $|\rho - \Sigma\Delta x/2|$ zum Flammenmittelpunkt, und seine Kurven sind die Hüllkurve, aus der ein Sperrbereich gezeichnet wird. Ein Vertikalschnitt durch den Kamin entlang des Winds zeigt das Feld an den Bühnen und den Kamin selbst. Die Ausrüstung des 3D-Anlagenmodells und die Gebäude des 3D-Geländes werden an dem Punkt ihres Grundrisses, der dem Flammenmittelpunkt am nächsten liegt, gegen einen Grenzwert für ein Gebäude (1.58 kW/m$^2$, Dauerbelastung) und einen für ein Ausrüstungsteil (9.46 kW/m$^2$, dringende Notmaßnahme) geprüft, und die Berichte erhalten die Reichweite jedes Niveaus in Windrichtung, gegen die Windrichtung und bei jeder Windrichtung sowie diese Expositionstabelle. Die Niveaus können mit der Flamme allein verglichen werden, wie es die Kaminhöhe und die Strahlung am Zielpunkt tun, oder mit der Flamme und der Sonne. Entlang der Achsen in Windrichtung und gegen die Windrichtung gibt das Feld die radialen Profile des Auslegungswerkzeugs wieder, und die Kurven einer Flamme ohne Wind sind Kreise mit dem analytischen Radius. Das Verfahren behält die Grenzen des einfachen Ansatzes bei: eine Punktquelle im Flammenmittelpunkt, ebener Boden und keine Abschirmung durch die Ausrüstung oder die Gebäude.

###### Validierung anhand der Rechenbeispiele von API

Die Berechnungen der Entlastungsnetze wurden anhand der Rechenbeispiele von API RP 520 Teil I  und API RP 521  geprüft, die mit demselben Code ausgeführt wurden, den die Blöcke verwenden. Tabelle [6](#tab:pn_flare_valid) listet die Fälle auf, den Abschnitt der Norm, aus dem jeder stammt, den Wert, den die Norm angibt, und den Wert, den DWSIM zurückgibt.



<a id="tab:pn_flare_valid"></a>



| **Fall** | **Referenz** | **Norm** | **DWSIM** |
|:---|:---|:---|:---|
| Entlastungsfläche für Gas, kritische Strömung (24 260 kg/h, $M$ = 65, 348 K, 670 kPa, $Z$ = 0.84, $k$ = 1.09) | API 520 Pt I, 3.6.2.2 | 3179 mm$^2$ | 3185 mm$^2$ |
| Entlastungsfläche für Gas, unterkritische Strömung (Gegendruck 532 kPa) | API 520 Pt I, 3.6.3.2 | 3610 mm$^2$ | 3644 mm$^2$ |
| Druck bei kritischer Strömung im selben Fall | API 520 Pt I, Table 7 | 395 kPa | 393 kPa |
| Entlastungsfläche für Flüssigkeit (6814 L/min, $G$ = 0.90, $K_d$ = 0.65, $K_w$ = 0.97) | API 520 Pt I, 3.8.2 | 3066 mm$^2$ | 3067 mm$^2$ |
| Dasselbe mit der Viskositätskorrektur $K_v$ = 0.964 | API 520 Pt I, 3.8.2.5 | 3180 mm$^2$ | 3188 mm$^2$ |
| Balgventil $K_b$, 10 % Überdruck, 40 % des Ansprechdrucks | API 520 Pt I, Fig. 30 | 0.85 | 0.85 |
| Balgventil $K_w$ (Flüssigkeit), 50 % des Ansprechdrucks | API 520 Pt I, Fig. 31 | 0.67 | 0.67 |
| Flammenlänge bei $Q$ = 6.3 $\times$ 10$^8$ W | API 521, Fig. 9 | 52 m | 52.4 m |
| Flammenverzerrung, $U_\infty/U_j$ = 0.156 ($\Sigma\Delta x$, $\Sigma\Delta y$) | API 521, C.2.4, Fig. 10 | 44.2 m, 18.2 m | 44.3 m, 18.1 m |
| Flammenverzerrung, $U_\infty/U_j$ = 0.062 | API 521, C.2.4, Fig. 10 | 37.4 m, 27.6 m | 37.5 m, 27.5 m |
| Kaminhöhe für 6.3 kW/m$^2$ bei 45.7 m, Spitze Mach 0.2 | API 521, C.2.5 | 33.7 m | 33.7 m |
| Kaminhöhe für 6.3 kW/m$^2$ bei 45.7 m, Spitze Mach 0.5 | API 521, C.2.5 | 27 m | 27.0 m |
| Abstand vom Flammenmittelpunkt für 9.5 kW/m$^2$ ($Q$ = 6.3 $\times$ 10$^6$ kW, $F$ = 0.3) | API 521, C.3.4 | 126 m | 125.8 m |
| Transmissivität, 50 % Luftfeuchtigkeit, 30.5 m | API 521, eq. C-2 | 0.825 | 0.825 |
| Spitzendurchmesser für Mach 0.2 und 0.5 (45 455 kg/h, $M$ = 46.1, 422 K) | API 521, C.2.2 | 0.46 m, 0.29 m | 0.457 m, 0.289 m |
| Absetzgeschwindigkeit im Knockout-Behälter (300 $\mu$m, 496.6 / 2.9 kg/m$^3$, 0.01 cP) | API 521, 5.4.2.1 | 0.71 m/s | 0.69 m/s |
| Versuch für den liegenden Behälter, $D$ = 2.44 m: Dampffläche, Dampfgeschwindigkeit, Mindestlänge | API 521, Table 14 | 1.89 m$^2$, 3.9 m/s, 5.6 m | 1.89 m$^2$, 3.88 m/s, 5.83 m |
| Durchmesser des stehenden Behälters für denselben Fall | API 521, eq. 49 | 3.6 m | 3.68 m |
| Fackellärm in 30 m Entfernung (14.6 kg/s, $c$ = 353 m/s, PR = 3) | API 521, 5.4.4.3 | 114 dB | 113.6 dB |

Tabelle 6: Berechnungen des Fackelnetzes im Vergleich mit den Rechenbeispielen aus API RP 520 / 521



Die Fläche für unterkritisches Gas und die Absetzgeschwindigkeit weichen von der Norm durch das Ablesen eines Diagramms ab: Die Norm liest $F_2$ = 0.86 aus Abbildung 34 und den Widerstandsbeiwert $C$ = 1.3 aus Abbildung 20 ab, während DWSIM den Ausdruck für $F_2$ und die Standardkurve für den Widerstand einer Kugel auswertet. Die übrigen Abweichungen stammen aus Rundungen in der Rechnung der Norm. Die Entlastungslasten folgen API 521 Abschnitt 3: Brand an einem benetzten Behälter nach den Gleichungen 3 und 4 mit den Umgebungsfaktoren aus Tabelle 5 (3.15.2.1), Brand an einem gasgefüllten Behälter nach Gleichung 8 (3.15.2.1.2), die minimale Verdampfungswärme von 50 Btu/lb nahe dem kritischen Punkt (3.15.3.1), Rohrbruch als zwei Düsen (3.18.3) und Stromausfall als Summe der betroffenen Lasten (3.17). Die Abblaseleitungen folgen Abschnitt 5.4.1.3: standardmäßig isotherme Strömung (5.4.1.3.2), der kritische Druck am Rohraustritt (Gleichungen 25 und 26), die Widerstände der Einbauten nach Tabelle 11, eingegeben als $K_f$, die Grenze des aufgebauten Gegendrucks von etwa 10 % des Ansprechdrucks bei konventionellen Ventilen und 30 bis 50 % bei Balgventilen (5.4.1.3.1) und die Geschwindigkeit an der Spitze von bis zu Mach 0.5 bei Spitzendurchsätzen (5.4.3.1.1). Die Sperrtiefe folgt Gleichung 51 (5.4.2.2), und die Behälterprüfung folgt dem Verfahren zur Absetzgeschwindigkeit nach 5.4.2.1.

##### Löschwassernetze {#sec:pn_fire}

Ein Löschwassernetz ist ein inkompressibles Wassernetz, dessen Austritte Löschwasserentnahmestellen sind: Hydranten, Schlauchhaspeln, Monitore, Sprühdüsen, Sprinkler und Schaumkammern. Das Netz wird gegen ein *Anforderungsprofil* geprüft, das aus der Brandschutzvorschrift eines Bundesstaats oder aus der NFPA in der Ausgabe besteht, die der Benutzer für jeden geschützten Bereich der Anlage (eine *Zone*) wählt. Eine in Bauabschnitten errichtete Anlage kann je Bauabschnitt eine Zone mit dem Profil des Jahres haben, in dem er genehmigt wurde. Die Werkzeuge für den Brandschutz befinden sich im Menü Werkzeuge des Designers (Brandschutz (*Fire Protection*)) in beiden Oberflächen, und dieselben Berechnungen stehen über die Automatisierungs-API zur Verfügung.

###### Löschwasserentnahmestelle

Eine Löschwasserentnahmestelle ist ein Zweig von ihrem Knoten zur Atmosphäre. Als *Emitter* folgt ihr Durchfluss dem Druck an ihrem Ventil, $p_v$:


<a id="eq:pn_fire_k"></a>

\[
q = K \sqrt{p_v}\tag{75}
\]


mit $K$ in L min$^{-1}$ bar$^{-1/2}$, der in den Katalogen verwendeten Einheit, oder über einen Schlauch und eine Düse, wobei der Hazen-Williams-Verlust des Schlauchs und der Höhenunterschied zur Düse abgezogen werden, bevor die Düse $q = C_d A_t \sqrt{2 p_n / \rho}$ beim Düsendruck $p_n$ abgibt. Bei einem *vorgegebenen Bedarf* entnimmt die Entnahmestelle ihren geforderten Durchfluss, und geprüft wird der Druck, den das Netz ihr liefert; so formulieren die Vorschriften die Anforderung (ein Durchfluss bei einem Mindestdruck, am Ventil oder an der Düse gelesen). Wenn die eigene Einrichtung der Entnahmestelle bekannt ist, muss das Ventil außerdem den Druck haben, den diese Einrichtung braucht, um den geforderten Durchfluss durchzulassen, $(Q/K)^2$ bei einem K-Faktor, sodass eine zu klein dimensionierte Düse die Prüfung auch dann nicht besteht, wenn das Netz den Mindestdruck der Vorschrift einhält. Der Schaumzumischer ist ein Zweig, dessen Verlust mit dem Quadrat des Wasserdurchflusses von seinem Nennpunkt aus wächst; er gibt das Konzentrat aus, das er dosiert (die Konzentration mal den Lösungsdurchfluss), und ob der Wasserdurchfluss innerhalb seines Arbeitsbereichs liegt. Ein Wasserrohr übernimmt die Hazen-Williams-Form seines Profils: die SI-Form $J = 10.67\,Q^{1.852}C^{-1.852}D^{-4.871}$ oder die Form der brasilianischen Brandschutzvorschriften $J = 605\,Q^{1.85}C^{-1.85}D^{-4.87}\,10^4$ ($Q$ in L min$^{-1}$, $D$ in mm), wobei die Einbauten als äquivalente Länge oder als Summe von $K$  angesetzt werden.

###### Anforderungsprofile

Ein Profil ist eine JSON-Datei in festen Einheiten (L min$^{-1}$, mca, m, mm) mit den Hydrantensystemtypen (dem Durchfluss, dem Druck und der Stelle, an der er gelesen wird, dem Schlauch und der Düse), der Anzahl der gleichzeitig geöffneten Entnahmestellen, den Grenzwerten (Geschwindigkeiten, Höchstdrücke, Pumpenfaktoren, dem Druckbereich des Tanklagers) und den Raten für die geschützten Risiken (Kühlung, Schaum, Zusatzleitungen, Sprühen auf LPG-Behälter), jeweils mit ihrer Quelle und einer Kennzeichnung, wenn der Wert noch am Text geprüft werden muss. Die Bibliothek enthält die Anweisungen von São Paulo aus den Jahren 2011, 2019 und 2025 , die Vorschriften der anderen brasilianischen Bundesstaaten (von denen mehrere die von São Paulo übernehmen), NBR 13714  und NFPA; ein Netz behält eine Kopie der Profile, die seine Zonen verwenden, sodass die Datei ihre eigenen Anforderungen mitführt, und die Kopie kann bearbeitet und als Benutzerprofil gespeichert werden. Wenn ein Netz ein Vergleichsprofil hat, wird die Verifikation dagegen erneut ausgeführt, und der Bericht listet die Urteile auf, die sich ändern.

###### Brandszenarien

Ein Szenario benennt die in einem Brand geöffneten Entnahmestellen, die außer Betrieb genommenen Absperrventile oder Rohre, die nicht verfügbaren Pumpen und ob die Reserve ihren Mindestfüllstand hat; es wird dem Netz für eine Lösung aufgeprägt und danach wieder entfernt. Eine Reservepumpe bleibt in einem Szenario ausgeschaltet, sofern nicht eine Hauptpumpe ausgefallen ist. Der Generator schreibt für jede Zone die Gruppe von Hydranten oder Schlauchhaspeln, die das Profil gemeinsam öffnet und die die geringste Reserve gegenüber der Anforderung liefert (alle Kombinationen bis zu zehn Kandidaten, darüber eine Greedy-Suche über die ungünstigsten einzelnen Entnahmestellen), dieselbe Suche, wobei jeweils ein Absperrventil oder eine Hauptpumpe außer Betrieb ist (die vom Ventil abgetrennten Entnahmestellen werden weggelassen), die Reserve auf ihrem Mindestfüllstand und einen Brand an jedem geschützten Risiko.

###### Geschützte Risiken

Ein geschütztes Risiko ist ein Tank, eine Kugel oder ein Druckbehälter mit seiner Geometrie, Produktklasse, seiner Position im Anlagenplan und den Entnahmestellen, die ihn schützen. Ein Brand an ihm wird anhand des Profils der Zone in Bedarfe der Entnahmestellen umgesetzt: Jede Zeile ist


<a id="eq:pn_fire_risk"></a>

\[
Q = r\,A\,f\,F\tag{76}
\]


mit der Rate $r$ des Profils, der Fläche $A$ (der Mantel des brennenden Tanks, das Dach oder die Dichtungsfläche beim Schaum, die Oberfläche einer Kugel), dem Anteil $f$ (zum Beispiel der halbe Mantel eines Nachbarn) und einem Faktor $F$ für das Aufbringungsverfahren; die Nachbarn sind die Risiken, deren Mäntel innerhalb des Abstands des Profils liegen, und die zusätzlichen Schaumleitungen folgen dem größten Tank der Auffangwanne. Jede Zeile hat ihre Dauer, sodass das Wasser und das Konzentrat des Szenarios ihre Durchflüsse mal ihre Zeiten sind.

###### Verifikation

Jedes Szenario wird gelöst und gegen den strengsten Grenzwert der Profile seiner Zonen geprüft: Durchfluss und Druck jeder geöffneten Entnahmestelle, der maximale Druck an der Düse, die Geschwindigkeiten in den Rohren und in der Pumpensaugleitung, der Druckbereich der Hydranten eines Tanklagers und der statische Druck des Netzes im Ruhezustand, die Pumpen auf ihren Kennlinien (der Druck bei Nullförderung, die Förderhöhe bei 150 % des Nenndurchflusses gegenüber 65 % der Nennförderhöhe, der NPSH im Betriebspunkt und bei 150 % des Nenndurchflusses, der Nennpunkt auf der Kennlinie) , die Jockeypumpe, die Löschwasserreserve (die Tabelle des Profils oder der größte Durchfluss mal die Dauer der Szenarien) und das Schaumkonzentrat, das Doppelte des größten Bedarfs, wenn es eine Wiederbefüllung abdecken muss. Der Berechnungsbericht (HTML oder Markdown, auf Portugiesisch oder Englisch, in metrischen oder US-Einheiten) enthält die Grundlagen, das Diagramm, die Herleitung des Bedarfs jedes Risikos, die hydraulischen Tabellen jedes Szenarios mit den Reserven, die Pumpenkennlinien mit ihren Betriebspunkten, die Prüfungen mit ihren Quellen und das Unterschriftenfeld.

###### Bewertung eines bestehenden Netzes

Ein Hydranten-Durchflusstest liest den statischen Druck an einem Manometer und dann den Restdruck, während ein oder mehrere Hydranten mit gemessenen Durchflüssen laufen. Der bei einem Referenz-Restdruck verfügbare Durchfluss folgt NFPA 291 :


<a id="eq:pn_fire_nfpa291"></a>

\[
Q_R = Q_F \left(\frac{h_R}{h_F}\right)^{0.54}\tag{77}
\]


wobei beide Druckabfälle vom statischen Druck aus gezählt werden. Die Tests kalibrieren das Netz : Die Rohre werden gruppiert (nach Alter, Material oder Bereich), und ein Faktor auf das Hazen-Williams-C jeder Gruppe wird mit dem Levenberg-Marquardt-Verfahren  am Logarithmus der Faktoren angepasst, sodass der berechnete Druckabfall vom statischen zum Restdruck-Messwert dem gemessenen entspricht; der Abfall eliminiert die Fehler der Höhe und der Pumpenkennlinie, die beide Messwerte gemeinsam haben. Eine Gruppe, durch die die Tests kein Wasser leiten, behält ihren Faktor eins. Ein jährlicher Pumpentest liefert an jedem Punkt den Durchfluss, die Saug- und Druckdrücke und die Drehzahl; die Nettoförderhöhe addiert die Höhe des Manometers und die Geschwindigkeitshöhen, die Punkte werden mit den Affinitätsgesetzen auf die Drehzahl der Kennlinie korrigiert ($Q \propto N$, $H \propto N^2$), mit der Kennlinie des Herstellers verglichen (NFPA 25 verlangt eine Untersuchung unter 95 % der Abnahmekennlinie ) und durch eine quadratische Funktion angepasst, die der Löser anstelle der Herstellerkennlinie verwenden kann. Wenn das Netz seine Prüfungen nicht besteht, liefert eine Ausbaustudie die kleinste Nennweite, die jedes Rohr unter seine Geschwindigkeitsgrenze bringt, und zwei Alternativen für die Entnahmestellen unter ihrem Druck: das Drehzahlverhältnis der Löschpumpen, das jedes Szenario erfüllt (durch Bisektion, mit den neuen Betriebspunkten), oder größere Rohre, jeweils eine Nennweite auf dem Rohr mit dem größten Reibungsverlust vor der ungünstigsten Entnahmestelle.

###### Import und Export

EPANET-Eingabedateien  werden mit ihren Knoten, Reservoirs, Tanks, Rohren (einschließlich Rückschlagventilen und geschlossenen Rohren), Pumpen mit ihren Förderhöhenkurven, Ventilen, Bedarfen und Emittern in das Netz übernommen, und das Netz wird als EPANET-Datei zurückgeschrieben, wobei die geöffneten Entnahmestellen eines Szenarios als Bedarfe oder Emitter erscheinen. Auch eine Grabentabelle aus einer Tabellenkalkulation (CSV oder XLSX, mit den Tabellen für Rohre, Knoten, Entnahmestellen und Reservoirs) erzeugt das Netz. Das Netz einer EPANET-Datei löst sich hier bis auf 3 mm genau auf die Drücke, die EPANET an jedem Knoten liefert.

Ein AFT-Fathom-Modell (die Datei `.fth` von Fathom 12 und höher) wird aus seinem Basisszenario übernommen. Die Rohre bringen ihre Länge, ihren Innendurchmesser, ihre Rauheit oder das Hazen–Williams-C, die Höhen ihrer Enden und ihre Einbauten mit (Bögen und T-Stücke als äquivalente Längen nach NFPA 13 bei Hazen–Williams-Rohren und als K-Werte nach Crane bei den anderen), und der Reibungs-Auslegungsfaktor eines Rohrs wird zu zusätzlicher äquivalenter Länge. Abzweige, T-Stücke und Krümmer werden zu Knoten, und das K eines Krümmers geht auf das Rohr, das in ihn mündet. Reservoirs und vorgegebene Drücke werden zu Reservoirs, und Sprühabgaben und Sprinkler werden zu Entnahmestellen mit ihrem K-Faktor. Die Pumpen übernehmen die Polynome für Förderhöhe, Wirkungsgrad und NPSHR der Konfiguration, die das Modell verwendet, die Ventile ihr K, die Regelventile ihren Modus und Sollwert, und die Wärmeübertrager kommen als Ventile mit dem Kv ihrer Druckverlustkurve hinein. Die übrigen Szenarien, die Verluste der T-Stücke und der Wärmeübergang der Wärmeübertrager bleiben außen vor, und der Importbericht listet sie auf. Im Beispiel Hot Water System von Fathom halten die Durchflussregelventile 220 gal/min, die drei Pumpen laufen bei 82 % bis 85 % ihres Durchflusses am Bestpunkt, und sie nehmen zusammen 5.668 hp auf, gegenüber 5.671 hp im Beispiel.

###### Dynamik

In einem dynamischen Lauf (Abschnitt [Dynamischer Modus](#sec:pn_dynamic)) wirken die Druckschalter auf die Löschpumpen: Eine Pumpe mit einem Startdruck beginnt ihre Verzögerung, nachdem der Druck an ihrem Austritt unter den Einstellwert fällt, eine Jockeypumpe stoppt über ihrem Stoppdruck, und eine Löschpumpe ohne Stoppdruck läuft nach dem Start weiter, wie es NFPA 20 von einer automatischen Steuerung verlangt. Der Schalter einer Reservepumpe wird zurückgesetzt, wenn eine andere Pumpe den Druck wieder aufbaut, bevor ihr Timer abläuft. Nach jedem Schritt entleeren sich die Reservoirs um ihren Abfluss über ihre Oberfläche, $\mathrm{d}L/\mathrm{d}t = -Q/A$, und die Schaumtanks um das dosierte Konzentrat; der Lauf zeichnet die Schalter, die Starts und Stopps, die Reserve auf ihrem Mindestfüllstand und das erschöpfte Konzentrat auf.

###### Anlagengeometrie

Die Zeichnungen, das 3D-Modell und die Schlauchreichweite brauchen das Netz in der Anlage: eine Position (Ost, Nord und Höhe, in m) an jedem Knoten und jeder Entnahmestelle und eine Trasse an jedem Rohr, also die Liste seiner Ecken zwischen den beiden Knoten. Die Positionen stammen aus einer CAD-Anordnung (DXF oder DWG über CADCraft), in der die Entnahmestellen über das Kennzeichen ihres Blocks und die Knoten über einen Text neben der Linie zugeordnet werden, und die Topologie platziert die Knoten, die kein Kennzeichen haben. Sie stammen außerdem aus Rohrleitungsisometrien, die die CAD-Werkzeuge einlesen, aus den Spalten X, Y und Höhe einer Grabentabelle, aus den Koordinaten und Stützpunkten einer EPANET-Datei oder näherungsweise aus dem Netzdiagramm, und jede Position hält fest, woher sie stammt. Der Anlagenplan enthält die Umrisse der geschützten Bereiche, der Gebäude, der Auffangwannen und der Hindernisse. Die Geometrieprüfung vergleicht jedes Rohr mit seiner Trasse: Wenn die hydraulische Länge kürzer als die Trasse ist oder der Höhenunterschied von den Höhen seiner Knoten abweicht, markiert die Prüfung das Rohr, und die Längen und Höhenunterschiede können aus den Trassen übernommen werden.

###### Schlauchreichweite

Die Prüfung der Schlauchreichweite überdeckt jeden geschützten Bereich mit einem Punktgitter und fragt, ob ein Hydrant oder eine Schlauchhaspel jeden Punkt mit ihrem Schlauch plus dem Strahl des Profils erreicht . Die Punkte innerhalb des Radius einer Entnahmestelle werden dann entlang des Wegs geprüft, den ein Schlauch nehmen kann: Der Schlauch folgt dem kürzesten Weg um die Gebäude, die Hindernisse und die Tanks, mit einem Abstand an den Ecken, und der Strahl deckt das letzte gerade Stück in Sichtweite des Punkts ab. Auffangwannen blockieren den Schlauch nicht. Die Prüfung gibt den Anteil jedes Bereichs aus, den die Schläuche erreichen, und die Flächen, die sie nicht erreichen, mit der nächsten Entnahmestelle und der fehlenden Schlauchlänge, und die Verifikation lässt eine Zone durchfallen, deren geschützter Bereich nicht vollständig erreicht wird.

###### Zeichnungen und Modelle

Der Reiter Dokumente (*Documents*) des Fensters Brandschutz (*Fire Protection*) zeichnet das Netz in CADCraft und SolidCraft, den Programmen der Erweiterung CAD-Werkzeuge (*CAD Tools*), und jede Zeichnung wird als DXF, DWG, PDF und PNG mit Rahmen und Schriftfeld gespeichert:

- Das vereinfachte R&I-Fließbild wird aus dem Netzdiagramm gezeichnet. Jedes Rohr wird zu einer Linie zwischen seinen beiden Knoten mit seiner Leitungsnummer, Nennweite und dem Durchflusspfeil, und das Reservoir, die Pumpen mit ihren Betriebspunkten, die Ventile, die Zumischer und die Entnahmestellen erhalten ihre Symbole. Das R&I-Fließbild ist leichter zu lesen, wenn das Diagramm vorher orthogonal angeordnet wurde.

- Der Hydrantenplan zeigt den Anlagenplan in einem Maßstab, der auf das Blatt passt, das Netz nach Nennweite, die Entnahmestellen, den Reichweitenkreis jedes Hydranten und die Flächen, die die Schläuche nicht erreichen, mit der Entnahmestellenliste und der Zusammenfassung der Reichweite.

- Die Leitungsisometrien nehmen jede Leitung (die Rohre mit demselben Leitungskennzeichen oder eine Nennweite zwischen Abzweigpunkten) mit ihrer Trasse und ihren Maßen.

- Die Datenblätter decken die Löschpumpen (Nennpunkt, Nullförderung, Punkt bei 150 %, NPSH, Antrieb und Schalter), die Zumischer, die Reservoirs und die Entnahmestellen ab.

- Die Leitungsliste und die Materialliste geben die Rohre nach Nennweite und Material, die Bögen aus den Ecken der Trasse, die T-Stücke und Reduzierstücke an den Knoten, die Ventile, die Hydranten, die Schläuche und die Düsen aus, in XLSX und CSV.

- Das 3D-Modell wird in SolidCraft erstellt (STEP, Konstruktionsdatei und Bilder), mit den Durchflüssen eines Szenarios an den Leitungen und einer Kollisionsprüfung, und das IFC4-Modell  trägt die hydraulischen Ergebnisse jedes Elements in einem Property-Set.

###### Dokumentensatz

Der Dokumentensatz speichert jede Zeichnung und jedes Modell in einem Ordner und nummeriert sie als einen Satz (die Zeichnungsliste, das R&I-Fließbild, der Hydrantenplan, die Isometrien, die Datenblätter, die 3D- und IFC-Modelle und die Materialliste), und der Dateiname jedes Dokuments beginnt mit seiner Nummer. Die Zeichnungsliste wird in XLSX und CSV geschrieben und in der Netzdatei gehalten, sodass der Berechnungsbericht die Zeichnungen in einem eigenen Abschnitt zitiert. Die Daten des Schriftfelds (Projekt, Eigentümer, Bereich, Revision, Status, die Namen von Ersteller, Prüfer und Genehmiger, das Präfix der Dokumentnummern und die Sprache) werden ebenfalls in der Netzdatei gehalten und erscheinen auf jedem Blatt.

###### Wasserschlag

Der Reiter Water Hammer des Fensters Brandschutz (*Fire Protection*) führt Transienten nach der Charakteristikenmethode  aus. Jedes Rohr wird in Abschnitte geteilt, die eine Druckwelle in einem Zeitschritt $\Delta t$ durchquert, und entlang der Charakteristiken gehorchen der piezometrische Druck $P = p + \rho g z$ und der Durchfluss $Q$


<a id="eq:pn_moc"></a>

\[
P_i = C_P - B\,Q_i, \qquad P_i = C_M + B\,Q_i, \qquad B = \frac{\rho a}{A}\tag{78}
\]


wobei $C_P$ und $C_M$ die Werte der Nachbarabschnitte im vorherigen Schritt und die Reibung der Strecke tragen. Die Reibung ist der eigene Hazen-Williams- oder Darcy-Weisbach-Verlust des Rohrs beim momentanen Durchfluss, sodass der stationäre Zustand, von dem der Transient ausgeht, exakt erhalten bleibt. Die Wellengeschwindigkeit jedes Rohrs ist


<a id="eq:pn_wavespeed"></a>

\[
a = \sqrt{\frac{K/\rho}{1 + \dfrac{K}{E}\,\dfrac{D}{e}\,c_1}}\tag{79}
\]


mit dem Kompressionsmodul $K$ des Wassers, dem Elastizitätsmodul $E$ und der Dicke $e$ der Wand und dem Faktor $c_1$ eines dickwandigen Rohrs, das durchgehend verankert ist, nur an seinem stromaufwärtigen Ende oder mit Dehnungsfugen . Der Zeitschritt passt eine ganze Zahl von Abschnitten in jedes Rohr, und jede Wellengeschwindigkeit verschiebt sich dafür um höchstens 10 %. Ein Rohr, das viel kürzer als die übrigen ist, bewegt sich als starre Wassersäule.

Pumpen, Ventile, Entnahmestellen, Zumischer und die Schutzeinrichtungen sind konzentrierte Elemente zwischen den Rohrenden. In jedem Schritt werden die Knoten, die die Elemente verbinden, und die Durchflüsse dieser Elemente gemeinsam mit dem Newton-Verfahren gelöst. Wenn der Druck an einem Abschnitt oder Knoten auf den Dampfdruck fällt, bildet sich ein diskreter Dampfhohlraum, der kollabiert, wenn sein Volumen wieder null erreicht (Säulentrennung). Eine Pumpe folgt in ihrem normalen Bereich ihrer eigenen Kennlinie nach den Affinitätsgesetzen. Außerhalb des normalen Bereichs folgt sie den veröffentlichten Vierquadrantendaten einer Kreiselpumpe in der Form nach Suter (spezifische Drehzahl 25, SI), und die Verschiebung, die die beiden Kurven verbindet, klingt zu den Rändern des Bereichs hin aus. Nach einem Ausfall läuft die Pumpe über ihre Trägheit aus, $I\,\mathrm{d}\omega/\mathrm{d}t = -T$; wenn die Trägheit nicht angegeben ist, wird sie aus der Leistung und der Drehzahl mit den Korrelationen nach Thorley  abgeschätzt. Das druckseitige Rückschlagventil schließt, wenn sich der Durchfluss umkehrt, sofort oder nach einer Verzögerung, und eine gestartete Pumpe läuft in ihrer Hochlaufzeit auf ihre Nenndrehzahl hoch. Ein Windkessel enthält ein Gaspolster, das einem Polytropengesetz hinter einer Blende mit unterschiedlichen Verlusten in den Kessel hinein und aus ihm heraus folgt. Ein Belüftungsventil lässt Luft durch seine Eintrittsblende ein, wenn der Druck unter den atmosphärischen fällt, und das Luftpolster entweicht dann durch die kleinere Austrittsblende; die Luftströme sind die einer unterkritisch oder kritisch durchströmten Blende. Ein Entlastungsventil öffnet über seinem Einstellwert in seiner Öffnungszeit und entlastet in die Atmosphäre.

Ein Fall geht von einem Brandszenario aus, wobei die geöffneten Entnahmestellen als Emitter laufen und Entnahmestellen zu Beginn geschlossen oder Pumpen gestoppt sind, wenn der Fall sie öffnet oder startet. Generate Cases schreibt für jede Zone einen Stromausfall, den Ausfall jeder laufenden Löschpumpe, das Schließen der offenen Entnahmestellen in 2 s und den Brandbeginn (die Entnahmestellen öffnen, während die Löschpumpen nach ihren Verzögerungen starten). Jeder Lauf liefert die Druckhüllkurve jedes Rohrs, die Verläufe an den Knoten, die Drehzahlen und Durchflüsse der Pumpen und die Zustände der Einrichtungen sowie die Prüfungen: den höchsten Druck gegenüber dem zulässigen Druck jedes Rohrs, die Dampfhohlräume, die Drücke unter dem atmosphärischen und die Pumpen, die rückwärts laufen. Der Berechnungsbericht enthält sie in einem eigenen Abschnitt. An einem Reservoir, einem Rohr und einer schließenden Entnahmestelle ist der Anstieg der nach Joukowsky $\rho a \Delta V$ plus die Leitungsverdichtung, und die Welle kehrt nach $2L/a$ zurück. Bei einem vermaschten Netz stimmen die Förderhöhen innerhalb von 0.1 % der Schwingungsbreite mit TSNet  überein.

##### Anlagenansicht und Anlagendesigner {#sec:pn_plant_designer}

Wenn die Knoten Anlagenpositionen haben (siehe die Anlagengeometrie in Abschnitt [Löschwassernetze](#sec:pn_fire)), zeigt die Anlagenansicht (*Plant View*) das Netz in der Anlage in einer Parallelprojektion, die der Benutzer um das Netz dreht. Mit dem Anlagendesigner (*Plant Designer*) im selben Fenster zeichnet der Benutzer das Netz mit der Maus in die Anlage, und der Designer erstellt oder aktualisiert dann die Blöcke des Netzes aus der Zeichnung. Beide öffnen sich über das Menü Werkzeuge des Netzdesigners, in der klassischen und in der plattformübergreifenden Oberfläche.

###### Anlagenansicht

Die Ansicht kreist bei einem Ziehen mit der rechten Maustaste, verschiebt sich bei einem Ziehen mit der mittleren Maustaste (oder einem Ziehen mit der linken Maustaste, das auf leerem Raum beginnt) und zoomt mit dem Mausrad um den Cursor. Die Tasten 1 bis 4 drehen sie in die vier isometrischen Ansichten, 5 in den Grundriss, 6 und 7 in die Vorder- und die Seitenansicht, und Q und E drehen sie um 90°; die Ansicht bewegt sich in einer kurzen Animation in die neue Richtung. Die Linien, die weiter vom Betrachter entfernt sind, blenden zum Hintergrund hin aus, sodass die Tiefe ohne Perspektive sichtbar wird. Die Ventile, Druckregelventile, Chokes und Schaumzumischer werden in der Ebene ihres Rohrs gezeichnet, wie es eine Rohrleitungsisometrie tut, während die Pumpen und Verdichter dem Betrachter zugewandt sind. Die Rohre können nach dem Durchfluss, der Geschwindigkeit oder dem Druckverlust je Länge der letzten Lösung eingefärbt werden und die Knoten nach ihrem Druck, in fünf Stufen einer einzigen Blauskala mit einer Legende; die Ergebnisse können auch aus einem Brandszenario stammen, das die Ansicht löst, wenn der Benutzer es wählt. Eine Karte in der oberen rechten Ecke listet die Maus- und Tastaturkürzel des verwendeten Werkzeugs auf, und F1 blendet sie aus. Eine Übersichtskarte in der unteren rechten Ecke zeigt das gesamte Netz mit dem Teil auf dem Bildschirm, und ein Klick darauf verschiebt die Ansicht dorthin. Ein Doppelklick auf ein Rohr, einen Knoten oder eine Entnahmestelle öffnet ihren Block im Netzdesigner. Die Ansicht kann als Bild gespeichert werden, und der Berechnungsbericht eines Löschwassernetzes enthält neben dem Netzdiagramm eine isometrische Ansicht mit den Kennzeichen und den Rohrnennweiten.

###### Zeichnen auf dem Würfelraster

Der Designer zeichnet auf einem Raster aus Würfeln, deren horizontale und vertikale Kanten der Benutzer festlegt, und auf einer Arbeitsebene, einer horizontalen Ebene in einer ganzzahligen Anzahl vertikaler Kanten. Mit dem Rohrwerkzeug nimmt der erste Klick einen Punkt auf: einen vorhandenen Punkt der Zeichnung, einen Punkt auf einem Rohr (eine ganzzahlige Anzahl von Kanten von seinem Anfang, wodurch dort ein T-Stück entsteht) oder einen Rasterpunkt der Arbeitsebene. Während sich die Maus bewegt, folgt der nächste Abschnitt der Achse, in die die Maus zeigt, Ost-West, Nord-Süd oder vertikal, und seine Länge rastet auf ganze Würfelkanten ein. Jeder Klick legt eine Ecke fest, und der Linienzug geht von ihr aus weiter. Mit den Tasten H und V bleibt der Abschnitt horizontal oder vertikal, mit X, Y und Z bleibt er auf einer Achse, und mit Bild-auf und Bild-ab bewegen Sie die Arbeitsebene; die Arbeitsebene folgt außerdem der Höhe des Linienzugs, sodass der nächste Punkt nach einer Steigleitung an ihrem oberen Ende bleibt. Eine während eines Linienzugs eingegebene Zahl, gefolgt von der Eingabetaste, gibt dem Abschnitt diese genaue Länge in Metern. Wenn der Abschnitt auf einen vorhandenen Punkt auf seiner Achse trifft oder ein Rohr kreuzt, endet er dort und schließt sich an das Netz an, und der Linienzug ist beendet; Esc, ein Rechtsklick oder ein Doppelklick beenden den Linienzug ebenfalls.

Mit dem Auswahlwerkzeug wählt ein Klick einen Rohrabschnitt, einen Punkt oder ein Element aus, und ein Ziehen eines Punkts verschiebt ihn entlang einer Achse, wobei seine Abschnitte ihm folgen. Die Entf-Taste entfernt die Auswahl, und jede Änderung kann mit Strg+Z und Strg+Y rückgängig gemacht und wiederholt werden. Das Platzierungswerkzeug setzt die Blöcke des Netzes in die Zeichnung: Hydranten, Schlauchhaspeln, Monitore, Sprühdüsen, Sprinkler, Schaumkammern, Reservoirs, Quellen und Senken stehen auf einem Punkt, und Pumpen, Ventile, Druckregelventile, Schaumzumischer, Chokes und Verdichter gehen in das Rohr unter der Maus, in der Richtung, in der das Rohr gezeichnet wurde. Eine halbtransparente Kopie des Blocks zeigt, wohin der Klick ihn setzen würde.

###### Stift und Eigenschaften

Die Rohre werden mit einem Stift gezeichnet: dem Rohrtyp (Wasserrohr oder mehrphasiges Rohr), der Nennweite, gewählt unter den Standardwanddicken nach ASME B36.10M von DN 15 bis DN 600 oder als Innendurchmesser angegeben, dem Material, dem Leitungskennzeichen und dem Hazen-Williams-Koeffizienten. Ein Bereich links im Fenster zeigt den Stift, wenn nichts ausgewählt ist, und andernfalls die Eigenschaften der Auswahl: den Stift, die Länge, die Richtung und das Kennzeichen eines Rohrabschnitts, die Art, das Kennzeichen, die Länge und die Durchflussrichtung eines Inline-Blocks, die Art und das Kennzeichen eines Elements und die Position eines Punkts. Wenn der Benutzer die Länge eines Abschnitts ändert, der nicht Teil einer Schleife ist, bewegt sich alles hinter dem Abschnitt mit seinem Ende mit, sodass die weiteren Ecken rechtwinklig bleiben.

###### Aktualisierung des Netzes

Mit 2D-Diagramm aktualisieren (*Update 2D Diagram*) wird die Zeichnung in Blöcke umgewandelt. Ein Knoten kommt an jedes Ende, jeden Abzweig, jedes Element und jeden Inline-Block sowie an jeden Punkt, an dem der Stift wechselt; ein Rohr kommt an jeden Linienzug von Abschnitten zwischen zwei Knoten, mit seinen Ecken als Trasse. Die Umwandlung erfolgt inkrementell, weil jedes Element der Zeichnung den Namen des Blocks behält, zu dem es wurde. Die Blöcke neuer Elemente werden erstellt; die bereits vorhandenen Blöcke erhalten ihre Geometrie, Nennweite, ihr Material, ihr Leitungskennzeichen und ihre Anlagenposition und behalten alles andere, was der Benutzer in ihnen eingegeben hat; die geänderten Verbindungen werden neu verdrahtet; und die Blöcke der aus der Zeichnung gelöschten Elemente werden entfernt, nachdem der Benutzer die Liste bestätigt hat. Ein neues Wasserrohr übernimmt seine Länge und seinen Höhenunterschied aus seiner Trasse und zählt jede Ecke als 90°-Bogen, mit $K = 30 f_T$ nach Crane TP-410 , zusätzlich zum Widerstand seiner Einbauten. Ein Rohr, das die Zeichnung nicht verschoben hat, behält seine hydraulische Länge, seinen Höhenunterschied und seine Bögen, sodass ein Netz, das auf einer CAD-Anordnung platziert wurde und dessen hydraulische Längen von den Trassen abweichen können, im Designer erweitert werden kann, ohne die bereits vorhandenen Rohre zu ändern. Ein neues Rohr verläuft vom nächsten Reservoir oder von der nächsten Quelle weg, sodass sein Durchfluss positiv ausfällt. Die neuen Blöcke kommen auf das Diagramm in der orthogonalen Anordnung, wenn das Diagramm leer ist, oder als schräger Plan der Zeichnung. Netz einlesen (*Read Network*) macht das Gegenteil: Es baut die Zeichnung aus den Anlagenpositionen und Trassen des Netzes nach Änderungen im Diagramm neu auf, in einem Schritt, der rückgängig gemacht werden kann.

Ein mehrphasiger Linienzug wird zu einem Netz-Rohr, dessen hydraulisches Profil pro Abschnitt einen geraden Teil hat, mit der Länge und dem Höhenunterschied des Abschnitts und den Durchmessern des Stifts; die Ecken gehen in die Bögen des Blocks ein, die das Modell für kompressibles Gas zum Widerstand seiner Einbauten addiert. Das Profil behält außerdem den Azimut jedes Abschnitts und den Punkt, an dem der Linienzug beginnt, sodass In 2.5D zeichnen (*Draw in 2.5D*) im Profileditor des Rohrs und das 3D-Modell es dort zeichnen, wo das Netz es hat. Wenn der Benutzer nur den Stift eines solchen Linienzugs ändert, behält das Profil die Abschnitte und Inkremente, die der Benutzer bearbeitet hat, und der Designer schreibt es nur um, wenn sich die Trasse oder der Durchmesser ändert. Wenn das Beispiel für ein Löschwassernetz eingelesen und zurückkonvertiert wird, behält das Netz jeden Block, jede Verbindung, Länge, jeden Höhenunterschied, Durchmesser und Einbau, und es löst sich auf dieselben Durchflüsse. Die FluentAPI stellt dieselben Operationen bereit (`SetPlantPen`, `DrawPlantRun`, `PlacePlantBlock`, `UpdateFromPlantDrawing`, `ReadPlantDrawing` und `RenderPlantView`), und das Beispiel `Pipe Network - Plant Designer` wurde mit ihnen gezeichnet.

###### Import einer Isometrie

Isometrie importieren (*Import Isometric*) zeichnet eine Rohrleitungsisometrie im Designer. Die Datei ist entweder eine Auswertung, die CAD-Werkzeuge \> Isometrie importieren als JSON gespeichert hat, oder ein PDF oder Bild, das der KI-Assistent (*AI Assistant*) über die Erweiterung CAD-Werkzeuge Abschnitt für Abschnitt liest, mit der Richtung, der Länge und dem Anstieg jedes Abschnitts und den Einbauten darauf. Die Leitung beginnt am ausgewählten Punkt, wenn ein Punkt ausgewählt ist, sonst an den Koordinaten, die auf dem Blatt stehen, sonst neben der Zeichnung auf der Arbeitsebene, und sie schließt sich an die Zeichnung an, wo sie an einem Punkt oder einem Rohr beginnt oder endet. Wenn das Blatt beide Enden angibt, warnt der Designer, falls die Abschnitte mehr als 0.1 m von den Endkoordinaten entfernt enden. Die neuen Rohre übernehmen die Nennweite des Blatts (mit dem Außendurchmesser und der Wand, wenn es sie angibt), das Material mit einer typischen absoluten Rauheit und seinem Hazen-Williams-Koeffizienten aus NFPA 13 für Nasssysteme und die Leitungsnummer als Leitungskennzeichen. Die Absperr-, Kugelhahn-, Absperrklappen-, Kegel- und Rückschlagklappenventile und die T-Stücke (Durchfluss durch den Durchgang) gehen in den Einbaukoeffizienten des Abschnitts ein, auf dem sie sitzen, als $K = n f_T$ mit den Werten aus Crane TP-410 , und ein Rohr, das aus mehreren Abschnitten besteht, addiert deren Koeffizienten zu seinen Eckbögen. Ein Bogen am Ende des letzten Abschnitts wird ebenso gezählt, während die Bögen an den Ecken der Umwandlung überlassen bleiben. Die Regelventile werden zu Inline-Ventilen in der Mitte ihres Abschnitts, in Durchflussrichtung. Der Import ist ein Schritt, der rückgängig gemacht werden kann, und der Bericht listet die Teile auf, die er nicht berücksichtigt hat (Schmutzfänger, Blenden), damit der Benutzer deren Koeffizienten eingeben kann. Wenn eine Leitung über mehrere Blätter läuft, wählt der Benutzer alle Blätter gemeinsam oder ein PDF mit einer Seite je Blatt, und der Designer verbindet sie zu einer Leitung. Die Blätter gehen in der Reihenfolge der Blattnummern, die ihre Schriftfelder angeben, oder in der vorgegebenen Reihenfolge, wenn die Blätter keine angeben, und ihre Abschnitte folgen aufeinander. Der Designer warnt, wenn die Blätter unterschiedliche Leitungsnummern oder Nennweiten tragen, wenn ein Blatt nicht dort beginnt, wo das vorherige endet (wenn beide ihre Koordinaten angeben), und wenn ein Blatt der Leitung fehlt. Die FluentAPI leistet dasselbe mit `ImportPlantIsometric`.

##### Modellparameter {#sec:pn_parameters}

###### Löser-Einstellungen







| **Parameter**            | **Symbol**   | **Einheit** | **Standard**             |
|:-------------------------|:-------------|:------------|:-------------------------|
| Lösungsverfahren         | —            | —           | Nodales Newton-Verfahren |
| Maximale Iterationen     | $N_{\max}$ | —           | 1000                     |
| Konvergenztoleranz       | $\epsilon$ | —           | $10^{-4}$              |
| Richardson-Extrapolation | —            | —           | Aus                      |



###### Parameter des Rohrsegments







| **Parameter** | **Symbol** | **Einheit** | **Beschreibung** |
|:---|:---|:---|:---|
| Innendurchmesser | $D$ | m | Rohrbohrung |
| Länge | $L$ | m | Länge des Segments |
| Wandrauheit | $\varepsilon$ | m | Absolute Rauheit |
| Neigungswinkel | $\theta$ | $^\circ$ | Winkel gegen die Horizontale |
| Umgebungstemperatur | $T_{\mathrm{amb}}$ | K | Temperatur der Umgebung |
| Gesamt-HTC | $U_o$ | W m$^{-2}$ K$^{-1}$ | Bezogen auf den Außendurchmesser |
| Inkremente je Abschnitt | — | — | Zellen, in denen das Segment durchlaufen wird |
| Druckverlustmodell | — | — | BB / LM / PA |
| Joule-Thomson-Korrektur | — | — | Ein / Aus |
| Emulsionskorrektur | — | — | Ein / Aus |
| Max. Iterationen des Segments | — | — | Konvergenzgrenze je Rohr |



###### Abkürzungen:

BB = Beggs & Brill; LM = Lockhart & Martinelli; PA = Petalas & Aziz; HTC = Wärmedurchgangskoeffizient.

##### Ausgegebene Ergebnisse {#sec:pn_results}

Für jedes Netzobjekt gibt der Löser aus:







| **Größe**                   | **Symbol**   | **Einheit**        |
|:----------------------------|:-------------|:-------------------|
| Massenstrom                 | $\dot{m}$  | kg s$^{-1}$      |
| Molenstrom                  | $\dot{n}$  | mol s$^{-1}$     |
| Volumenstrom                | $\dot{V}$  | m$^3$ s$^{-1}$ |
| Druck (ein/aus/Mittel)      | $P$        | Pa                 |
| Temperatur (ein/aus/Mittel) | $T$        | K                  |
| Druckverlust                | $\Delta P$ | Pa                 |
| Temperaturänderung          | $\Delta T$ | K                  |



Für jeden Knoten gibt der Löser außerdem die dimensionslosen Residuen der Massen-, Druck- und Energiebilanz ($r_m$, $r_P$, $r_E$) als Konvergenzindikatoren aus. Eine konvergierte Netzlösung liegt vor, wenn alle drei Residuen unter der vorgegebenen Toleranz $\epsilon$ liegen.

##### Rohrnetzbericht {#sec:pn_report}

Der Eintrag *Rohrnetzbericht...* (*Pipe Network Report...*) oben im Menü Werkzeuge (*Tools*) des Designers öffnet das Berichtsfenster des Fließbilds mit einem Bericht namens *Rohrnetz* (*Pipe Network*), gefolgt von der Kennung des Blocks. Wenn dieser Bericht noch nicht existiert, erstellt DWSIM ihn mit den sechs Abschnitten des Rohrnetzes, und wenn er existiert, wählt das Fenster ihn aus, damit die daran vorgenommenen Änderungen erhalten bleiben. Der Bericht funktioniert wie die anderen Berichte des Fließbilds: Das Fenster zeigt eine Vorschau der Seiten, und *Exportieren...* (*Export...*) schreibt ihn als PDF, Word (DOCX), Excel (XLSX), HTML, CSV oder Text. In der Excel-Datei erhält jede Tabelle und jedes Diagramm ein eigenes Tabellenblatt, sodass die Daten des Netzes direkt in eine Tabellenkalkulation übernommen werden können. Die sechs Abschnitte stehen auch in der Liste *Hinzufügen...* (*Add...*) jedes Berichts des Fließbilds, sodass ein Simulationsbericht die Rohrnetze neben dem Rest der Anlage zeigen kann. Wenn das Fließbild mehr als ein Netz enthält, wählt die Option *Rohrnetz* (*Pipe network*) jedes Abschnitts eines davon oder alle aus. Der Bericht erfordert ein aktives Premium- oder Premium+-Abonnement.

- **Rohrnetz-Zusammenfassung** (*Pipe Network Summary*): der Löser, das Strömungsmodell, der Status der letzten Lösung, die Residuen der Massen-, Druck- und Energiebilanzen, die Anzahl der Blöcke jeder Art und eine Tabelle der Ströme, die die Grenze des Netzes überschreiten. Diese Tabelle gruppiert die Quellen, Senken und die anderen Randblöcke nach Art und endet mit der Summe, die in das Netz eintritt, und der Summe, die es verlässt.

- **Rohrnetz-Diagramm** (*Pipe Network Diagram*): das Bild des Diagramms, an die Seite angepasst. Wenn das Bild größer dargestellt werden kann, sobald es um 90 Grad nach links gedreht wird, dreht der Abschnitt es, und die Option *Um 90 Grad nach links drehen* (*Turn 90 degrees to the left*) kann die Drehung erzwingen oder verhindern. Die Option *Bildunterschrift* (*Caption*) schreibt einen Text unter das Bild.

- **Rohrnetz-Blöcke** (*Pipe Network Blocks*): eine Tabelle für jede Art von Block (Quellen, Rohrsegmente, Pumpen, Ventile, Sicherheitseinrichtungen usw.), mit den Blöcken in Spalten und ihren Eigenschaften in Zeilen. Die Registerkarte *Objekte* (*Objects*) wählt die Blöcke aus, und die Registerkarte *Eigenschaften* (*Properties*) listet die Eigenschaften nach Art gruppiert auf, sodass jede Art ihre eigenen Zeilen erhält. Wenn bei einer Art keine Eigenschaft angehakt ist, zeigt ihre Tabelle die Standardeigenschaften, und die Option *Alle Eigenschaften jedes Blocks* (*Every property of each block*) zeigt alle an.

- **Rohrnetz-Verbindungen** (*Pipe Network Connections*): eine Zeile für jede Verbindung zwischen einem Block und einem Knoten, mit dem Massen-, Molen- und Volumenstrom, dem Druck, der Temperatur, dem Dampfmassenanteil und der Dichte des Stroms an der Stelle, an der die Verbindung auf ihren Knoten trifft.

- **Rohrnetz-Profile** (*Pipe Network Profiles*): ein Diagramm für jedes Rohrsegment und jede Variable, entlang der Länge des Segments. Die Variablen sind dieselben wie in den Profildiagrammen des Designers, einschließlich der Höhe.

- **Rohrnetz-Pfadprofile** (*Pipe Network Path Profiles*): durchgehende Profile entlang von Pfaden aus mehreren Rohrsegmenten, mit einer Kurve für jeden Pfad im selben Diagramm, wie in den Mehrzweig-Profildiagrammen von Bohrloch- und Pipeline-Simulatoren. Die Entfernung auf der horizontalen Achse reicht vom Anfang des ersten Segments bis zum Ende des letzten.

Weil ein Netz Hunderte von Rohrsegmenten haben kann, lässt der Standard-Simulationsbericht des Fließbilds die beiden Profilabschnitte aus. Im Bericht, den der Designer öffnet, sind sie eingeschaltet, und sie sind auch eingeschaltet, wenn Sie sie einem Bericht mit *Hinzufügen...* hinzufügen.

###### Pfade:

Es gibt zwei Möglichkeiten, die Pfade des Abschnitts *Rohrnetz-Pfadprofile* anzugeben. Wenn die Option *Pfade* (*Paths*) leer ist, nimmt der Abschnitt die Rohrsegmente, die auf der Registerkarte *Objekte* angehakt sind, oder alle Rohrsegmente, wenn keines angehakt ist, und verkettet sie in Strömungsrichtung. Er folgt der Strömung von jedem Segment durch die Knoten und durch die Blöcke, die keine Rohre sind, wie Pumpen, Verdichter, Ventile und Drosseln, bis er das nächste angehakte Segment erreicht, sodass sich die Segmente eines Pfads nicht berühren müssen. Ein Segment, das kein angehaktes Segment stromaufwärts hat, beginnt einen Pfad. Die Option *Pfade* kann die Pfade auch von Hand auflisten: Die Kennungen der Segmente stehen in Strömungsrichtung, durch Kommas getrennt, und ein Semikolon trennt einen Pfad vom nächsten, wie in `FL-W1, SUCTION, EXPORT; FL-W2, SUCTION, EXPORT`. Wenn eine Kennung nicht im Netz vorhanden ist oder ein Segment noch keine Ergebnisse hat, lässt der Bericht es aus und schreibt eine Warnung. Der Abschnitt beginnt mit einer Tabelle der Pfade mit ihren Segmenten und ihrer Gesamtlänge und zeichnet dann ein Diagramm für jede angehakte Variable. Die Option *Tabelle der Punkte unter jedem Diagramm* (*Table of the points under each chart*) fügt die Werte jeder Kurve unter ihrem Diagramm hinzu, und *Diagrammgröße* (*Chart size*) legt die Größe der Diagramme auf der Seite fest.

##### Annahmen und Einschränkungen

1.  **Stationärer oder quasistationärer Zustand**: Das Modell löst keine transienten Vorgänge wie Pumpen, Wasserschlag oder die Entstehung von Pfropfen auf. Alle Ströme und Drücke stellen zeitlich gemittelte stationäre Bedingungen dar. In einer dynamischen Simulation löst sich das Netz bei jedem Schritt weiterhin stationär, und zwar gegen die Randbedingungen dieses Zeitpunkts ([Dynamischer Modus](#sec:pn_dynamic)); mit der Zeit ändern sich die Randbedingungen und die Stellungen der Stellglieder, nicht aber der Zustand des Fluids in der Leitung.

2.  **Eindimensionale Strömung**: Jedes Rohrsegment wird als eindimensionales Pfropfenströmungselement behandelt. Radiale Temperatur- und Konzentrationsgradienten im Rohrquerschnitt werden vernachlässigt.

3.  **Homogenes Gemisch in den Rohren**: Falls keine rigorose Zweiphasenkorrelation gewählt ist, werden die beiden Phasen für die Berechnung der Stoffeigenschaften als homogenes Gemisch behandelt. Der Schlupf zwischen den Phasen wird durch die Holdup-Korrelationen in den Methoden von Beggs–Brill und Lockhart–Martinelli erfasst.

4.  **Standardmäßig keine Kondensation oder Verdampfung entlang der Rohre**: Ein Phasenwechsel im Rohr wird nur berücksichtigt, wenn die Gleichgewichts-Flash-Option je Segment aktiviert ist. Ohne diese Option wird angenommen, dass die Gesamtzusammensetzung des Stroms beim Eintritt in jedes Segment konstant ist.

5.  **Augenblickliche Vermischung in Knoten**: Wenn sich Ströme an einem Verbindungsknoten vermischen, wird angenommen, dass sie sofort das thermodynamische Gleichgewicht erreichen. Eine Phasentrennung in Knoten wird nicht modelliert; verwenden Sie dafür ein Objekt *Abscheider* (*Separator*).

6.  **Standardmäßig adiabate Pumpe, adiabater Verdichter und adiabates Ventil**: Die thermischen Effekte in Pumpen-, Verdichter- und Ventilelementen folgen den üblichen Annahmen der Grundoperationen von DWSIM.

7.  **Einheitliche Zusammensetzung im gesamten Netz**: Das Netz unterstützt derzeit keine Reaktionen. Änderungen der Zusammensetzung ergeben sich nur aus dem Phasengleichgewicht in Abscheidern oder in Rohrobjekten, bei denen der Gleichgewichts-Flash aktiviert ist.

8.  **Räumliche Diskretisierung**: Die Inkrementschrittfolge entlang eines Rohrs ist erster Ordnung, sodass die Anzahl der Inkremente, in die ein Segment unterteilt wird, eine Genauigkeitseinstellung und nicht nur eine Auflösung der Ergebnisausgabe ist. Bei Mehrphasenströmung kann sich der berechnete Durchsatz um einige Prozent zwischen einer groben und einer konvergierten Diskretisierung verändern, was bei einem solchen Netz ein größerer Fehler ist als jede der numerischen Toleranzen. Verfeinern Sie ein Segment, bis sich das Ergebnis nicht mehr ändert, oder aktivieren Sie die Richardson-Extrapolation, die in [Netzlöser](#sec:solver) beschrieben ist. Eine einphasige Flüssigkeitsleitung ist davon nicht betroffen, weil ihr Gradient entlang des Rohrs im Wesentlichen konstant ist.

9.  **Gültigkeitsbereich der Druckverlustkorrelationen**: Die empirischen Korrelationen (Beggs–Brill, Lockhart–Martinelli) wurden aus Datensätzen mit bestimmten Bereichen von Druck, Geschwindigkeit und Fluideigenschaften entwickelt. Eine Extrapolation über diese Bereiche hinaus kann die Genauigkeit verringern. Das mechanistische Modell von Petalas–Aziz ist im Allgemeinen breiter anwendbar.

##### Numerisches Lösungsverfahren

1.  Analysieren Sie die Netztopologie: Identifizieren Sie alle Objekte, Verbindungen, Quellen, Senken und Knoten.

2.  Prüfen Sie die Freiheitsgrade: Zählen Sie die unabhängigen Randbedingungen und vergleichen Sie sie mit den unbekannten Drücken und Durchsätzen.

3.  Initialisieren Sie alle internen Stromzustände, indem Sie die Randwerte von den Quellen durch das Netz fortpflanzen.

4.  Stellen Sie den Vektor der Entscheidungsvariablen $\mathbf{x}$ auf, indem Sie logarithmisch transformierte Quelldrücke und/oder Durchsätze verwenden ([64](#eq:log_transform)).

5.  Führen Sie bei jeder Iteration des Lösers Folgendes aus:

    1.  Berechnen Sie die physikalischen Werte $v_i = s_i\,e^{x_i}$ zurück.

    2.  Weisen Sie die zurückgerechneten Werte den zugehörigen Quellströmen zu.

    3.  Berechnen Sie nacheinander alle Netzblöcke: Rohre, Pumpen, Verdichter, Ventile und Abscheider.

    4.  Stellen Sie die Knotenresiduen $r_{m,k}$, $r_{P,k}$, $r_{E,k}$ ([50](#eq:mass_balance)–[52](#eq:energy_balance)) zusammen.

    5.  Werten Sie die Zielfunktion $F(\mathbf{x})$ ([65](#eq:objective)) aus.

6.  Fahren Sie fort, bis $F < \epsilon^2$ gilt oder die maximale Iterationszahl $N_{\max}$ erreicht ist.

7.  Aktualisieren Sie die Ergebnisse aller Netzobjekte und geben Sie den Konvergenzstatus aus.

##### Typischer Arbeitsablauf

1.  Öffnen Sie ein neues oder bestehendes DWSIM-Fließbild und fügen Sie den Block *Rohrnetz* (*Pipe Network*) aus der Palette der Grundoperationen hinzu.

2.  Doppelklicken Sie auf den Block, um den Netzeditor mit der Zeichenfläche zu öffnen.

3.  Ziehen Sie *Quelle*- (*Source*) und *Senke*-Objekte (*Sink*) auf die Zeichenfläche und legen Sie ihre Randbedingungen fest (Druck, Durchfluss und Zusammensetzung). Die Zusammensetzung der Ströme wird von den verbundenen DWSIM-Stoffströmen übernommen.

4.  Fügen Sie *Rohr* (*Pipe*), *Knoten* (*Node*), *Pumpe* (*Pump*) und weitere Objekte hinzu, wie sie für die Topologie des Netzes gebraucht werden. Verbinden Sie die Objekte, indem Sie Verbindungen zwischen Eintritts- und Austrittsanschlüssen ziehen.

5.  Legen Sie für jeden Rohrabschnitt die Geometrie (Durchmesser, Länge, Rauheit, Winkel), die thermischen Bedingungen (Umgebungstemperatur, Wärmedurchgangskoeffizient) und die bevorzugte Druckverlustkorrelation fest.

6.  Wählen Sie das Lösungsverfahren und die Konvergenzeinstellungen auf der Registerkarte **Löser** (*Solver*).

7.  Kehren Sie zum Hauptfließbild zurück und führen Sie die Simulation aus. Der Löser iteriert, bis die Zielfunktion unter die Konvergenztoleranz fällt oder die Iterationsgrenze erreicht ist.

8.  Prüfen Sie die Ergebnisse, indem Sie den Netzeditor öffnen: Jedes Objekt zeigt seine Ergebnisse für Druck, Temperatur und Durchfluss an, und die Knoten zeigen ihre Bilanzresiduen als Konvergenzindikatoren.

9.  Folgen Sie bei einem Fackelnetz Abschnitt [Fackel- und Entlastungsnetze](#sec:pn_flare): Verwenden Sie *Bestehendes Fackelnetz nachrechnen (Nachrechnung)* (*Rate Existing Flare Network (Rating)*), um ein bereits gebautes Netz zu prüfen, oder *Fackelnetz dimensionieren* (*Size Flare Network*), um die Größen eines neuen Netzes zu ermitteln.

10. Um das konvergierte Netz in einen dynamischen Lauf zu übernehmen, setzen Sie die Randströme auf eine Durchflussvorgabe, geben Sie den angesteuerten Blöcken in ihren Editoren eine Zeitkonstante, prüfen Sie die Registerkarte **Dynamik** (*Dynamics*) des Netzeditors und steuern Sie es über den Dynamik-Manager (*Dynamics Manager*) des Fließbilds ([Dynamischer Modus](#sec:pn_dynamic)).

#### Restriction Orifice {#sec:restriction_orifice}

##### Überblick

Die Grundoperation **Restriction Orifice** bildet eine konzentrische scharfkantige Messblende in einer Gasleitung ab. Der Block erfüllt zwei Aufgaben zugleich: Er wirkt als *Strömungswiderstand*, indem er dem Teil des Stroms, der die Blende passiert, einen vom Benutzer vorgegebenen bleibenden Druckverlust aufprägt, und als *Stromteiler*, indem er den verbleibenden Anteil des Zulaufs mit dem ursprünglichen Eintrittsdruck zu einem Bypass-Ausgang leitet.

Der Ausflusskoeffizient folgt der Norm **ISO 5167-2** für konzentrische Messblenden mit Eckdruckentnahme . Eine Expansionszahl $Y$ berücksichtigt die Änderungen der Gasdichte beim Durchgang durch die Blende. Es stehen zwei Betriebsarten zur Verfügung: der *Auslegungsmodus* (Berechnung des Blendendurchmessers für einen Ziel-Durchsatz) und der *Betriebsmodus* (Berechnung des tatsächlichen Durchsatzes durch eine bekannte Blende).

##### Topologie der Ströme







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Eingangsanschluss 1 | Eingang (Stoffstrom) | Gasstrom vor der Blende bei $P_1$, $T_1$ |
| Ausgangsanschluss 1 | Ausgang (Stoffstrom) | Strom durch die Blende bei $P_2 = P_1 - \Delta P_{\mathrm{perm}}$ |
| Ausgangsanschluss 2 | Ausgang (Stoffstrom) | Bypass-Strom bei $P_1$ |



Der Eintrittsstrom muss zu 100 % dampfförmig sein. Beide Austrittsströme übernehmen die Zusammensetzung und Temperatur des Eintritts; nur der Massenstrom und der Druck von Ausgang 1 werden verändert.

##### Berechnungsmodi

1.  **Auslegungsmodus** (`SizingMode = True`): Der Benutzer gibt den Rohrinnendurchmesser $D$, den bleibenden Druckverlust $\Delta P_{\mathrm{perm}}$ und den *Ziel-*Massenstrom $\dot{m}_{\mathrm{spec}}$ vor; das Modell iteriert, um den erforderlichen Blendendurchmesser $d_o$ zu bestimmen.

2.  **Betriebsmodus** (`SizingMode = False`): Der Benutzer gibt $D$, $\Delta P_{\mathrm{perm}}$ und den Blendendurchmesser $d_o$ vor; das Modell iteriert, um den tatsächlichen Volumenstrom $Q$ (und damit den Massenstrom $\dot{m}$) durch die Blende zu bestimmen.

##### Blendengeometrie

Das Durchmesserverhältnis (Beta-Verhältnis) ist


<a id="eq:ro_beta"></a>

\[
\beta = \frac{d_o}{D}\tag{80}
\]


und die Querschnittsfläche der Blende ist


<a id="eq:ro_area"></a>

\[
A_o = \frac{\pi d_o^2}{4}\tag{81}
\]


##### Druckbeziehungen

Der Benutzer gibt den *bleibenden* (nicht rückgewinnbaren) Druckverlust $\Delta P_{\mathrm{perm}}$ vor. Der Differenzdruck an den Druckentnahmestellen der Blende, $\Delta P_o$, hängt mit dem bleibenden Verlust folgendermaßen zusammen:


<a id="eq:ro_dp"></a>

\[
\Delta P_o = \frac{\Delta P_{\mathrm{perm}}}{1 - \beta^2}\tag{82}
\]


Der Druck stromabwärts an Ausgang 1 ist


<a id="eq:ro_P2"></a>

\[
P_2 = P_1 - \Delta P_{\mathrm{perm}}\tag{83}
\]


und das Druckverhältnis, das in die Berechnung der Expansionszahl eingeht, ist


<a id="eq:ro_Pi"></a>

\[
\Pi = \frac{P_2}{P_1}\tag{84}
\]


##### Reynolds-Zahl an der Blende

Die Reynolds-Zahl bezieht sich auf den Blendendurchmesser und die lokalen Strömungsbedingungen:


<a id="eq:ro_Re"></a>

\[
Re = \frac{\dot{m}\,d_o}{A_o\,\mu}\tag{85}
\]


Dabei ist $\mu$ (Pa s) die dynamische Viskosität der Gasphase, ausgewertet bei den Eintrittsbedingungen.

##### Ausflusskoeffizient (ISO 5167-2, Eckdruckentnahme)

Der Ausflusskoeffizient $C$ wird aus der Korrelation von ISO 5167-2 für **Eckdruckentnahme** ($L_1 = L_2 = 0$)  berechnet. Zuerst wird der Hilfsparameter für die Rauheit ausgewertet:


<a id="eq:ro_A1"></a>

\[
A_1 = \left(\frac{19000\,\beta}{Re}\right)^{0.8}\tag{86}
\]


Die drei additiven Anteile von $C$ sind:

###### Basisterm $c_1$



<a id="eq:ro_c1"></a>

\[
c_1 = 0.5961
        + 0.0261\beta^2
        - 0.216\beta^8
        + 0.000521\!\left(\frac{10^6\beta}{Re}\right)^{\!0.7}
        + \left(0.0188 + 0.0063 A_1\right)\beta^{3.5}
          \left(\frac{10^6}{Re}\right)^{\!0.3}\tag{87}
\]


###### Druckrückgewinnungsterm für Eckdruckentnahme $c_2$

Bei Eckdruckentnahme ergeben sich die Koeffizienten für die Lage der Druckentnahme in ISO 5167-2 zu null, sodass


<a id="eq:ro_c2"></a>

\[
c_2 = (0.043 + 0.080 - 0.123)(1 - 0.11 A_1)
          \frac{\beta^4}{1-\beta^4} = 0\tag{88}
\]


gilt.

###### Korrektur für kleine Blenden $c_3$



<a id="eq:ro_c3"></a>

\[
c_3 = \begin{cases}
        0.011(0.75 - \beta)
        \!\left(2.8 - \dfrac{d_o\,[\text{mm}]}{25.4}\right) &
        d_o < 71.12\ \text{mm} \\[8pt]
        0 & d_o \geq 71.12\ \text{mm}
    \end{cases}\tag{89}
\]


###### Gesamter Ausflusskoeffizient



<a id="eq:ro_C"></a>

\[
C = c_1 + c_2 + c_3 = c_1 + c_3\tag{90}
\]


Typische Werte liegen im Bereich $0.60 < C < 0.75$ für $0.10 < \beta < 0.75$ und $Re > 5\times10^3$.

##### Expansionszahl (ISO 5167-2)

Die Expansionszahl $Y$ korrigiert die Abnahme der Gasdichte, wenn das Gas in der Blende beschleunigt wird . Je nach Druckverhältnis $\Pi$ werden zwei Teilkorrelationen verwendet:

###### Unterschallströmung ($\Pi \geq 0.63$) {#unterschallströmung-pi-geq-0.63}



<a id="eq:ro_Y_sub"></a>

\[
Y = 1 - \frac{1-\Pi}{\kappa}\left(0.41 + 0.35\beta^4\right)\tag{91}
\]


###### Hoher Druckverlust ($\Pi < 0.63$) {#hoher-druckverlust-pi-0.63}



<a id="eq:ro_Y_hi"></a>

\[
Y = 1 - \frac{0.4604}{\kappa}
          - \frac{0.413}{\kappa}\beta^4
          + \left(0.49 + 0.45\beta^4\right)\frac{\Pi}{\kappa}\tag{92}
\]


In beiden Gleichungen ist $\kappa = C_p/C_v$ der Isentropenexponent des Gases, ausgewertet bei den Eintrittsbedingungen. Für ein inkompressibles Fluid gilt $Y \to 1$.

##### Grundgleichung der Strömung

Fasst man alle Faktoren zusammen, ergibt sich der Volumenstrom durch die Blende zu


<a id="eq:ro_Q"></a>

\[
Q = A_o\,C\,Y\,\sqrt{\frac{2\,\Delta P_o}{\rho_1}}\tag{93}
\]


und der zugehörige Massenstrom zu


<a id="eq:ro_mdot"></a>

\[
\dot{m} = \rho_1\,Q\tag{94}
\]


Dabei ist $\rho_1$ (kg m$^{-3}$) die Dichte der Gasphase am Eintritt.

##### Iteratives Lösungsverfahren

Weil $C$ von $Re$ abhängt und $Re$ von $\dot{m}$ (oder $d_o$) abhängt, wird das System durch Fixpunktiteration gelöst.

###### Auslegungsmodus

Wenn man [93](#eq:ro_Q) nach $d_o$ umstellt, ergibt sich die Iterationsvorschrift:


<a id="eq:ro_iter_sizing"></a>

\[
d_o^{(k+1)} = \left[
        \frac{4Q_{\mathrm{spec}}}{\pi\,C^{(k)}\,Y^{(k)}}
        \sqrt{\frac{\rho_1}{2\,\Delta P_o^{(k)}}}
    \right]^{1/2}\tag{95}
\]


mit $Q_{\mathrm{spec}} = \dot{m}_{\mathrm{spec}}/\rho_1$.

###### Betriebsmodus

Wenn man den festen Wert $d_o$ direkt in [93](#eq:ro_Q) einsetzt, ergibt sich die Iterationsvorschrift:


<a id="eq:ro_iter_op"></a>

\[
Q^{(k+1)} = A_o\,C^{(k)}\,Y^{(k)}
                \sqrt{\frac{2\,\Delta P_o}{\rho_1}}\tag{96}
\]


###### Konvergenz

Beide Modi iterieren, bis die absolute Änderung der Hauptvariablen unter $10^{-8}$ fällt (m für $d_o$; m$^3$ s$^{-1}$ für $Q$):


<a id="eq:ro_conv"></a>

\[
\left|x^{(k+1)} - x^{(k)}\right| < 10^{-8}\tag{97}
\]


Die Iteration ist auf 100 Schritte begrenzt; Konvergenz wird typischerweise nach 5–15 Iterationen erreicht.

##### Zuweisung der Austrittsströme

Nach der Konvergenz werden die beiden Austrittsströme wie folgt gesetzt:







| **Eigenschaft** | **Ausgang 1 (durch die Blende)** | **Ausgang 2 (Bypass)** |
|:---|:---|:---|
| Massenstrom | $\dot{m}$ | $\dot{m}_{\mathrm{in}} - \dot{m}$ |
| Druck | $P_2 = P_1 - \Delta P_{\mathrm{perm}}$ | $P_1$ |
| Temperatur | $T_1$ (adiabat) | $T_1$ |
| Zusammensetzung | Wie am Eintritt | Wie am Eintritt |
| Flash-Spezifikation | Druck & Enthalpie | — |



Eine physikalische Randbedingung erzwingt $\dot{m} \le \dot{m}_{\mathrm{in}}$; falls der berechnete oder vorgegebene Durchsatz den Zulauf übersteigt, wird eine Ausnahme ausgelöst.

##### Modellparameter {#modellparameter}







| **Parameter** | **Symbol** | **Einheit** | **Standard** |
|:---|:---|:---|:---|
| Rohrinnendurchmesser | $D$ | m | 0.0254 |
| Bleibender Druckverlust | $\Delta P_{\mathrm{perm}}$ | Pa | 0 |
| Blendendurchmesser | $d_o$ | m | 0.005 |
| Ziel-Massenstrom (Auslegung) | $\dot{m}_{\mathrm{spec}}$ | kg s$^{-1}$ | 0 |
| Auslegungsmodus | — | — | True |



##### Ausgegebene Ergebnisse {#ausgegebene-ergebnisse}







| **Größe**                      | **Symbol**        | **Einheit**   |
|:-------------------------------|:------------------|:--------------|
| Beta-Verhältnis                | $\beta$         | —             |
| Blendenfläche                  | $A_o$           | m$^2$       |
| Reynolds-Zahl                  | $Re$            | —             |
| Ausflusskoeffizient            | $C$             | —             |
| Expansionszahl                 | $Y$             | —             |
| Druckverlust an der Blende     | $\Delta P_o$    | Pa            |
| Druckverhältnis                | $\Pi = P_2/P_1$ | —             |
| Blendendurchmesser (Auslegung) | $d_o$           | m             |
| Massenstrom (Betrieb)          | $\dot{m}$       | kg s$^{-1}$ |



##### Annahmen und Einschränkungen

1.  **Nur Gasphase**: Der Eintrittsstrom muss zu 100 % dampfförmig sein. Flüssige oder zweiphasige Ströme werden mit einer Fehlermeldung abgelehnt.

2.  **Eckdruckentnahme**: Der Ausflusskoeffizient wird für die Geometrie mit Eckdruckentnahme ($L_1 = L_2 = 0$) ausgewertet. Der Druckrückgewinnungsterm $c_2$ verschwindet für diese Konfiguration identisch ([88](#eq:ro_c2)).

3.  **Gültigkeitsbereich von ISO 5167**: Die Korrelation ist validiert für $0.10 < \beta < 0.75$ und $Re > 4000$ (turbulente Strömung). Ergebnisse außerhalb dieser Bereiche sind unzuverlässig.

4.  **Unterschallströmung**: Eine Grenze für kritische Strömung (Schallgeschwindigkeit) wird nicht modelliert. Die Korrelationen für die Expansionszahl setzen $\Pi > 0$ voraus; bei sehr hohen Druckverlusten ($\Pi \to 0$) kann das Modell nicht konvergieren oder nicht physikalische Ergebnisse liefern.

5.  **Adiabat, keine Joule-Thomson-Korrektur**: Die Austrittstemperatur ist gleich der Eintrittstemperatur. Die isentrope Temperaturabnahme durch die Blende wird nicht berechnet.

6.  **Konstante Eintrittseigenschaften**: Die Dichte $\rho_1$, die Viskosität $\mu$ und der Isentropenexponent $\kappa$ werden einmal bei den Eintrittsbedingungen ausgewertet und während der Iteration festgehalten.

7.  **Keine Einflüsse von Rippen oder Ausflusslänge**: Das Modell gilt streng nur für eine dünne, scharfkantige Platte. Düsen, Venturi-Elemente oder Blenden mit langer Bohrung erfordern andere Koeffizienten.

8.  **Horizontales Rohr angenommen**: Es wird keine Korrektur der geodätischen Druckhöhe angewendet.

9.  **Premium-Voraussetzung**: Die Berechnungsroutine erfordert ein aktives DWSIM-Premium-Supporter-Abonnement.

##### Typischer Arbeitsablauf

1.  Verbinden Sie einen Gas-Stoffstrom mit **Eingangsanschluss 1** (**Inlet Port 1**) und zwei Stoffströme mit **Ausgangsanschluss 1** (**Outlet Port 1**; eingeschränkter Strom) und **Ausgangsanschluss 2** (**Outlet Port 2**; Bypass).

2.  Geben Sie auf der Registerkarte **Parameter** (**Parameters**) den Rohrinnendurchmesser und den bleibenden Druckverlust ein.

3.  *Auslegungsmodus*: Aktivieren Sie *Auslegungsmodus* (*Sizing Mode*), geben Sie den gewünschten Massenstrom ein und führen Sie die Simulation aus. Lesen Sie den berechneten Blendendurchmesser aus den Ergebnissen ab.

4.  *Betriebsmodus*: Deaktivieren Sie *Auslegungsmodus*, geben Sie den Blendendurchmesser aus dem Auslegungsschritt ein und führen Sie die Simulation aus. Lesen Sie den tatsächlichen Durchsatz durch die Blende und den Bypass-Durchsatz aus den Austrittsströmen ab.

5.  Prüfen Sie im Ergebnisbereich, dass $\beta$ zwischen 0.10 und 0.75 liegt und $Re > 4000$ gilt; passen Sie die Geometrie bei Bedarf an.

#### Erweiterter Wärmeübertrager {#sec:ahx}

##### Überblick

Der **Erweiterte Wärmeübertrager** (**Advanced Heat Exchanger**) ist ein rigoroses Modell eines Rohrbündel-Wärmeübertragers, das Wärmeübertragung und Druckverlust inkrementell (Zone für Zone) entlang der Länge des Apparats integriert. Anders als der Standard-Wärmeübertrager von DWSIM wertet diese Grundoperation die lokalen thermophysikalischen Eigenschaften bei jedem Integrationsinkrement aus, behandelt Phasenwechsel (Kondensation und Verdampfung) sowohl auf der Mantel- als auch auf der Rohrseite und verwendet für die thermisch-hydraulischen Berechnungen der Mantelseite die vollständige Bell–Delaware-Methode .

Es stehen vier Berechnungsmodi zur Verfügung:

- **Rating**: Berechnet die Wärmeleistung, die Austrittstemperaturen und die Druckverluste aus einer vollständig vorgegebenen Geometrie.

- **Auslegung**: Dimensioniert den Apparat (Rohranzahl und Manteldurchmesser) so, dass eine vorgegebene Austrittstemperatur erreicht wird.

- **Simulation**: Verwendet einen vom Benutzer vorgegebenen Gesamtwärmedurchgangskoeffizienten $U$, um die Wärmeleistung und die Austrittstemperaturen zu berechnen.

- **Verschmutzungsfaktor**: Berechnet den gesamten Verschmutzungswiderstand aus bekannten Eintritts- und Austrittstemperaturen zurück.

##### Topologie der Ströme







| **Anschluss** | **Richtung**         | **Beschreibung**                |
|:--------------|:---------------------|:--------------------------------|
| Hot Side In   | Eingang (Stoffstrom) | Eintrittsstrom der heißen Seite |
| Cold Side In  | Eingang (Stoffstrom) | Eintrittsstrom der kalten Seite |
| Hot Side Out  | Ausgang (Stoffstrom) | Austrittsstrom der heißen Seite |
| Cold Side Out | Ausgang (Stoffstrom) | Austrittsstrom der kalten Seite |



Über die Einstellungen `Shell_Fluid` und `Tube_Fluid` kann jedes der beiden Fluide der Mantelseite oder der Rohrseite zugewiesen werden.

##### Geometrie {#sec:ahx:geometry}

Die Geometrie des Apparats wird durch die Datenklasse `STHXPropertiesAdvanced` festgelegt. Die wichtigsten Eingaben des Benutzers sind:

###### Mantelparameter

Manteldurchmesser innen $D_s$ (mm), Anzahl der Mantelpassagen, Anzahl der in Reihe geschalteten Mäntel, TEMA-Manteltyp, Umlenkblechtyp (einfach segmentiert, doppelt segmentiert oder ohne Rohre im Fenster), Umlenkblechausschnitt $B_c$ (%), mittlerer Umlenkblechabstand $L_b$ (m), Umlenkblechabstände am Eintritt und Austritt $L_{bi}$ und $L_{bo}$ (m), Durchmesserspiel zwischen Mantel und Umlenkblech $D_{sb}$ (mm), Anzahl der Dichtstreifenpaare $N_{ss}$ und Verschmutzungsfaktor der Mantelseite $R_{f,s}$ (m$^2$ K/W).

###### Rohrparameter

Rohraußendurchmesser $d_o$ (mm), Innendurchmesser $d_i$ (mm), Rohrlänge $L_t$ (m), Rohranzahl $N_t$, Rohrpassagen $N_{tp}$, Rohrteilung $P_t$ (mm), Rohranordnung (30° Dreieck, 90° Quadrat, 60° gedrehtes Dreieck oder 45° gedrehtes Quadrat), Wärmeleitfähigkeit der Rohrwand $k_w$ (W/m K), innere Rauheit $\varepsilon$ (mm), Spiel zwischen Rohr und Umlenkblech $d_{tb}$ (mm) und Verschmutzungsfaktor der Rohrseite $R_{f,t}$ (m$^2$ K/W).

###### Stutzenparameter

Innendurchmesser der Stutzen für Eintritt und Austritt auf der Mantelseite sowie auf der Rohrseite (mm).

###### Abgeleitete Größen

Die folgenden Zwischengrößen werden einmalig aus den Eingaben des Benutzers berechnet :


<a id="eq:ahx:Dotl"></a><a id="eq:ahx:Dctl"></a><a id="eq:ahx:Nb"></a><a id="eq:ahx:Sm"></a><a id="eq:ahx:Asb"></a><a id="eq:ahx:Atb"></a>

\[
\begin{align}
  D_\mathit{otl}  &= D_s - D_{sb},                              \tag{98} \\
  D_\mathit{ctl}  &= D_\mathit{otl} - d_o,                      \tag{99} \\
  N_b              &= \left\lfloor\frac{L_t - L_{bi} - L_{bo}}{L_b}\right\rfloor + 1,  \tag{100} \\
  S_m              &= L_b\left(D_s - D_\mathit{otl} + D_\mathit{ctl}\,\frac{P_t' - d_o}{P_t'}\right),  \tag{101} \\
  A_\mathit{sb}    &= \pi\,D_s\,\frac{D_{sb}}{2}\,(1 - B_c),   \tag{102} \\
  A_\mathit{tb}    &= \frac{\pi}{4}\bigl[(d_o + d_{tb})^2 - d_o^2\bigr]\,N_t\,(1-F_w),  \tag{103}
\end{align}
\]


Dabei ist $P_t'$ die effektive Teilung (für gedrehte Anordnungen angepasst), $F_w$ der Anteil der Rohre in der Fensterzone und $S_m$ die Querströmungsfläche in der Mittellinie des Bündels.

Die gesamte äußere Wärmeübertragungsfläche ist:


<a id="eq:ahx:area"></a>

\[
A = N_t\,\pi\,d_o\,L_t.\tag{104}
\]


##### Inkrementelle Integration (Rating-Modus) {#sec:ahx:rating}

Der Apparat wird in $N$ Inkremente gleicher Fläche unterteilt. Bei jedem Inkrement $k$ werden die lokalen thermophysikalischen Eigenschaften (Dichte, Viskosität, Wärmeleitfähigkeit, Wärmekapazität, Dampfanteil) durch einen Druck-Temperatur-Flash bei den lokalen Bedingungen ausgewertet. Die lokale Wärmeleistung ist:


<a id="eq:ahx:dQ"></a>

\[
\delta Q_k = U_k\,\delta A\,\Delta T_k,\tag{105}
\]


Dabei ist $U_k$ der lokale Gesamtkoeffizient, $\delta A = A/N$ das Flächeninkrement und $\Delta T_k = T_{h,k} - T_{c,k}$ die lokale Temperaturdifferenz.

Nach jedem Inkrement sind die neuen Enthalpien:


<a id="eq:ahx:Hh"></a><a id="eq:ahx:Hc"></a>

\[
\begin{align}
  H_{h,k+1} &= H_{h,k} - \frac{\delta Q_k}{\dot{m}_h}, \tag{106} \\
  H_{c,k+1} &= H_{c,k} + \frac{\delta Q_k}{\dot{m}_c}, \tag{107}
\end{align}
\]


und die lokalen Temperaturen werden durch einen Druck-Enthalpie-Flash zurückgewonnen. Die Iteration wird wiederholt, bis die gesamte Wärmeleistung $Q = \sum_k \delta Q_k$ konvergiert.

##### Wärmeübertragung auf der Mantelseite (Bell–Delaware-Methode) {#sec:ahx:belldelaware}

###### Idealer Querströmungskoeffizient

Der ideale (unkorrigierte) Wärmeübergangskoeffizient der Mantelseite wird aus der $j$-Faktor-Korrelation von Taborek  berechnet:


<a id="eq:ahx:hid"></a>

\[
h_\mathit{id} = j_i\,\frac{c_p\,G_s}{\Pr^{2/3}}
                  \left(\frac{\mu}{\mu_w}\right)^{0.14},\tag{108}
\]


Dabei ist $G_s = \dot{m}_s / S_m$ die Massenstromdichte der Mantelseite, $\Pr$ die Prandtl-Zahl, $\mu/\mu_w$ die Viskositätskorrektur, und der $j$-Faktor ist:


<a id="eq:ahx:ji"></a>

\[
j_i = a_1\left(\frac{1.33}{P_t/d_o}\right)^{a}\,\Re_s^{a_2},
  \qquad
  a = \frac{a_3}{1 + 0.14\,\Re_s^{a_4}},\tag{109}
\]


mit den Konstanten $a_1$–$a_4$, die Taborek für jede Rohranordnung und jeden Bereich der Reynolds-Zahl tabelliert hat ($\Re_s = d_o\,G_s/\mu$).

###### Korrekturfaktoren

Der tatsächliche Koeffizient der Mantelseite ist:


<a id="eq:ahx:hs"></a>

\[
h_s = h_\mathit{id}\,J_c\,J_l\,J_b\,J_s\,J_r,\tag{110}
\]


Die fünf Korrekturfaktoren von Bell–Delaware berücksichtigen die folgenden Einflüsse:







| **Faktor** | **Beschreibung** |
|:---|:---|
| $J_c = 0.55 + 0.72\,F_c$ | Korrektur für den Umlenkblechausschnitt; $F_c$ ist der Anteil der Rohre in der Querströmungszone. |
| $J_l$ | Korrektur für Leckströme an den Umlenkblechen bei den Spalten zwischen Mantel und Umlenkblech ($A_{sb}$) und zwischen Rohr und Umlenkblech ($A_{tb}$). |
| $J_b = \exp\!\bigl[-C_{bh}\,F_{sbp}\,(1 - (2N_{ss}/N_{cl})^{1/3})\bigr]$ | Korrektur für den Bündel-Bypass; $C_{bh} = 1.35$ (laminar) oder $1.25$ (turbulent); $F_{sbp}$ ist der Bypass-Anteil; $N_{ss}$ ist die Anzahl der Dichtstreifenpaare. |
| $J_s$ | Korrektur für ungleiche Umlenkblechabstände an Eintritt und Austritt im Vergleich zum mittleren Abstand. |
| $J_r$ | Korrektur für laminare Strömung ($\Re_s < 100$) bei ungünstigen Temperaturgradienten. |



##### Wärmeübertragung auf der Rohrseite {#sec:ahx:tubeside}

Der einphasige Koeffizient der Rohrseite wird im turbulenten Bereich ($\Re \geq 10\,000$) aus der Korrelation von Gnielinski , im laminaren Bereich ($\Re \leq 2300$) aus der Korrelation von Sieder–Tate  und im Übergangsbereich durch lineare Interpolation berechnet:

###### Gnielinski (turbulent)



<a id="eq:ahx:gnielinski"></a>

\[
\Nu = \frac{(f/8)\,(\Re - 1000)\,\Pr}
             {1 + 12.7\,\sqrt{f/8}\,(\Pr^{2/3} - 1)}
       \left(\frac{\mu}{\mu_w}\right)^{0.14},\tag{111}
\]


Dabei ist $f = (0.79\ln\Re - 1.64)^{-2}$ der Reibungsfaktor nach Petukhov.

###### Sieder–Tate (laminar)



<a id="eq:ahx:sieder"></a>

\[
\Nu = \max\!\left(3.66,\; 1.86\,\Gz^{1/3}\left(\frac{\mu}{\mu_w}\right)^{0.14}\right),\tag{112}
\]


Dabei ist $\Gz = \Re\,\Pr\,(d_i/L_t)$ die Graetz-Zahl.

##### Zweiphasenkorrelationen {#sec:ahx:twophase}

###### Erkennung des Strömungsregimes

Bei jedem Integrationsinkrement werden die lokalen Dampfanteile auf beiden Seiten mit dem vorherigen Inkrement verglichen, um das Strömungsregime als einphasig flüssig, einphasig dampfförmig, kondensierend, verdampfend oder zweiphasig (Dampfgehalt unverändert) einzuordnen. Anschließend wird die passende Zweiphasenkorrelation ausgewählt.

###### Lockhart–Martinelli-Parameter

Der turbulent-turbulente Martinelli-Parameter wird von mehreren Korrelationen verwendet:


<a id="eq:ahx:Xtt"></a>

\[
X_\mathit{tt} = \left(\frac{1-x}{x}\right)^{0.9}
                  \left(\frac{\rho_V}{\rho_L}\right)^{0.5}
                  \left(\frac{\mu_L}{\mu_V}\right)^{0.1},\tag{113}
\]


Dabei ist $x$ der lokale Dampfgehalt.

###### Kondensation auf der Mantelseite

Der Kondensationskoeffizient der Mantelseite wird als Maximum aus einem schwerkraftbestimmten Anteil (Nusselt-Film) und einem scherkraftbestimmten Anteil (McNaught/Boyko–Kruzhilin) angesetzt :


<a id="eq:ahx:nusselt_cond"></a><a id="eq:ahx:mcnaught"></a>

\[
\begin{align}
  h_\mathrm{grav} &= 0.725\left[\frac{\rho_L(\rho_L - \rho_V)\,g\,h_{fg}\,k_L^3}
                     {N_r\,\mu_L\,d_o\,\Delta T_\mathrm{film}}\right]^{0.25},
                     \tag{114} \\
  h_\mathrm{shear} &= h_{L}\sqrt{\frac{\rho_L}{\rho_\mathit{TP}}},
                     \tag{115}
\end{align}
\]


Dabei ist $N_r$ die Anzahl der Rohrreihen, $h_{fg}$ die latente Wärme und $\rho_\mathit{TP}$ die Dichte des Zweiphasengemischs.

###### Kondensation auf der Rohrseite (Shah)

Die Kondensationskorrelation von Shah  modifiziert den Koeffizienten für reine Flüssigkeitsströmung:


<a id="eq:ahx:shah_cond"></a>

\[
h_\mathrm{cond} = h_L\left(0.55 + \frac{2.09}{X_\mathit{tt}^{0.38}}\right).\tag{116}
\]


###### Verdampfung auf der Mantelseite (Chen)

Das Sieden auf der Mantelseite verwendet die Superposition nach Chen  aus Blasensieden im Behälter (Korrelation von Mostinski ) und der Verstärkung durch erzwungene Konvektion:


<a id="eq:ahx:chen_shell"></a>

\[
h_\mathrm{boil} = S\,h_\mathit{nb} + F\,h_L,\tag{117}
\]


Dabei ist $h_\mathit{nb}$ der Koeffizient des Blasensiedens nach Mostinski:


<a id="eq:ahx:mostinski"></a>

\[
h_\mathit{nb} = 0.00417\,P_c^{0.69}\,q^{0.7}\,F_P,
  \qquad
  F_P = 1.8\,P_r^{0.17} + 4\,P_r^{1.2} + 10\,P_r^{10},\tag{118}
\]


und der Verstärkungsfaktor nach Chen $F$ und der Unterdrückungsfaktor $S$ sind:


<a id="eq:ahx:chen_F"></a><a id="eq:ahx:chen_S"></a>

\[
\begin{align}
  F &= \max\!\left(1,\; 2.35\,(1/X_\mathit{tt} + 0.213)^{0.736}\right),
      \tag{119} \\
  S &= \frac{1}{1 + 2.53 \times 10^{-6}\,\Re_\mathit{TP}^{1.17}},
      \quad \Re_\mathit{TP} = \Re_L\,F^{1.25}.
      \tag{120}
\end{align}
\]


###### Verdampfung auf der Rohrseite (Chen/Forster–Zuber)

Das Strömungssieden auf der Rohrseite verwendet die vollständige Korrelation von Chen  mit dem Koeffizienten des Blasensiedens nach Forster–Zuber:


<a id="eq:ahx:forster_zuber"></a>

\[
h_\mathit{FZ} = 0.00122\,
      \frac{k_L^{0.79}\,c_{p,L}^{0.45}\,\rho_L^{0.49}}
           {\sigma^{0.5}\,\mu_L^{0.29}\,h_{fg}^{0.24}\,\rho_V^{0.24}}
      \,\Delta T_\mathrm{sat}^{0.24}\,\Delta P_\mathrm{sat}^{0.75},\tag{121}
\]


und $h_\mathrm{boil} = S\,h_\mathit{FZ} + F\,h_L$ mit denselben Faktoren $F$ und $S$ wie oben.

###### Kritische Wärmestromdichte

Die maximale (kritische) Wärmestromdichte wird mit der Korrelation von Zuber  geprüft:


<a id="eq:ahx:zuber"></a>

\[
q_\mathrm{max} = 0.149\,h_{fg}\,\rho_V
      \left[\frac{\sigma\,g\,(\rho_L - \rho_V)}{\rho_V^2}\right]^{0.25}
      \!\cdot f_b,\tag{122}
\]


Dabei ist $f_b \approx 0.5$ ein Korrekturfaktor für das Bündel.

##### Gesamtwärmedurchgangskoeffizient {#sec:ahx:overallU}

Der lokale Gesamtkoeffizient, bezogen auf die äußere Rohrfläche, ist:


<a id="eq:ahx:overallU"></a>

\[
\frac{1}{U} = \frac{1}{h_s} + R_{f,s}
                + \frac{d_o\,\ln(d_o/d_i)}{2\,k_w}
                + \frac{d_o}{d_i}\,R_{f,t}
                + \frac{d_o}{d_i}\,\frac{1}{h_t},\tag{123}
\]


Dabei sind $h_s$ und $h_t$ die Koeffizienten der Mantelseite und der Rohrseite, $k_w$ ist die Wärmeleitfähigkeit der Rohrwand, und $R_{f,s}$, $R_{f,t}$ sind die Verschmutzungswiderstände der Mantelseite und der Rohrseite.

##### LMTD und Korrekturfaktor F {#sec:ahx:lmtd}

Die logarithmische mittlere Temperaturdifferenz für Gegenstrom ist:


<a id="eq:ahx:lmtd"></a>

\[
\Delta T_\mathrm{lm} = \frac{(T_{h,\mathrm{in}} - T_{c,\mathrm{out}})
                               - (T_{h,\mathrm{out}} - T_{c,\mathrm{in}})}
                              {\ln\!\dfrac{T_{h,\mathrm{in}} - T_{c,\mathrm{out}}}
                                          {T_{h,\mathrm{out}} - T_{c,\mathrm{in}}}}.\tag{124}
\]


Für Konfigurationen mit mehreren Passagen wird der LMTD-Korrekturfaktor $F$ mit der $P$–$R$-Methode für einen Rohrbündel-Wärmeübertrager 1–$N$ berechnet:


<a id="eq:ahx:PR"></a>

\[
P = \frac{T_{c,\mathrm{out}} - T_{c,\mathrm{in}}}
           {T_{h,\mathrm{in}} - T_{c,\mathrm{in}}},
  \qquad
  R = \frac{T_{h,\mathrm{in}} - T_{h,\mathrm{out}}}
           {T_{c,\mathrm{out}} - T_{c,\mathrm{in}}},\tag{125}
\]


mit der analytischen Formel für $F$ als Funktion von $P$, $R$ und der Anzahl der Mantelpassagen.

##### Druckverlust {#sec:ahx:pressuredrop}

###### Druckverlust auf der Mantelseite (Bell–Delaware)

Der gesamte Druckverlust der Mantelseite setzt sich aus vier Anteilen zusammen:


<a id="eq:ahx:dPs"></a>

\[
\Delta P_s = \Delta P_\mathrm{cross} + \Delta P_\mathrm{window}
             + \Delta P_\mathrm{end} + \Delta P_\mathrm{nozzle}.\tag{126}
\]


Der ideale Querströmungsdruckverlust je Umlenkblechabstand ist:


<a id="eq:ahx:dPid"></a>

\[
\Delta P_\mathrm{id} = 2\,f_i\,N_{cl}\,\frac{G_s^2}{\rho_s},\tag{127}
\]


Dabei ist $f_i$ der ideale Reibungsfaktor (tabelliert nach Anordnung und $\Re_s$) und $N_{cl}$ die Anzahl der durchströmten Rohrreihen. Die Anteile aus Querströmung, Fenster und Endzone ergeben sich dann zu :


<a id="eq:ahx:dPcross"></a><a id="eq:ahx:dPwin"></a><a id="eq:ahx:dPend"></a>

\[
\begin{align}
  \Delta P_\mathrm{cross}  &= (N_b - 1)\,\Delta P_\mathrm{id}\,R_l\,R_b,
      \tag{128} \\
  \Delta P_\mathrm{window} &= N_b\,(2 + 0.6\,N_{tw})\,\frac{G_w^2}{2\,\rho_s}\,R_l,
      \tag{129} \\
  \Delta P_\mathrm{end}    &= 2\,\Delta P_\mathrm{id}
      \left(1 + \frac{N_{cw}}{N_{cl}}\right) R_b,
      \tag{130}
\end{align}
\]


Dabei ist $G_w = \dot{m}_s / \sqrt{S_m\,A_w}$ die geometrisch gemittelte Massenstromdichte in der Fensterzone, $N_{tw}$ die Anzahl der Rohrreihen im Fenster, $N_{cw}$ die Anzahl der Querströmungsreihen in der Endzone, und $R_l$, $R_b$ sind die Korrekturfaktoren für Leckage und Bypass (numerisch gleich $J_l$ und $J_b$). Die Verluste in den Stutzen werden für jeden Stutzen als $\frac{1}{2}\rho v_n^2$ berechnet.

###### Druckverlust auf der Rohrseite

Der Druckverlust auf der Rohrseite wird mit der Gleichung von Darcy–Weisbach und dem Reibungsfaktor nach Churchill  berechnet (gültig für alle Strömungsregime):


<a id="eq:ahx:dPt"></a>

\[
\Delta P_t = N_{tp}\,f\,\frac{L_t}{d_i}\,\frac{\rho\,v^2}{2}
             + N_{tp}\,4\,\frac{\rho\,v^2}{2}
             + \Delta P_\mathrm{nozzle},\tag{131}
\]


Dabei ist der erste Term der Reibungsverlust und der zweite der Verlust in den Umlenkungen ($4\times$ Geschwindigkeitshöhen je Passage); die Verluste in den Stutzen betragen wieder $\frac{1}{2}\rho v_n^2$ für jeden Stutzen.

###### Zweiphasen-Druckverlust

Wenn eine Zweiphasenströmung erkannt wird, werden die einphasigen Druckverluste mit dem Zweiphasenmultiplikator nach Lockhart–Martinelli  multipliziert:


<a id="eq:ahx:LM_mult"></a>

\[
\phi_L^2 = 1 + \frac{C}{X_\mathit{tt}} + \frac{1}{X_\mathit{tt}^2},\tag{132}
\]


mit $C = 20$ (turbulent-turbulent). Auf der Mantelseite liefert die Korrelation von Grant einen alternativen Multiplikator:


<a id="eq:ahx:grant"></a>

\[
\phi_\mathrm{Grant}^2 = 1 + x\left(\frac{\rho_L}{\rho_V} - 1\right).\tag{133}
\]


##### Schwingungsanalyse {#sec:ahx:vibration}

Am Ende jeder Rating-Berechnung wird eine Prüfung auf Rohrschwingungen durchgeführt. Dabei werden drei Mechanismen ausgewertet:

1.  **Eigenfrequenz.** Die Eigenfrequenz der ersten Mode einer beidseitig eingespannten Rohrspannweite zwischen Umlenkblechen ist:


<a id="eq:ahx:fn"></a>

\[
f_n = \frac{22.4}{2\pi}\sqrt{\frac{EI}{m_\mathrm{total}\,L_b^4}},\tag{134}
\]


    Dabei ist $E$ der Elastizitätsmodul des Rohrs (Standard 200 GPa, Kohlenstoffstahl), $I$ das Flächenträgheitsmoment und $m_\mathrm{total}$ die Masse je Längeneinheit (Rohrwand, innenliegendes Fluid und äußere zusätzliche Masse).

2.  **Wirbelablösung.** Die Frequenz der Wirbelablösung $f_{vs} = 0.2\,v_\mathrm{cross}/d_o$ wird mit $f_n$ verglichen. Eine Warnung wird ausgegeben, wenn $0.8 < f_{vs}/f_n < 1.2$ gilt.

3.  **Fluidelastische Instabilität (Connors-Kriterium).** Die kritische Querströmungsgeschwindigkeit ist:


<a id="eq:ahx:vcrit"></a>

\[
v_\mathrm{crit} = 3.3\,f_n\,d_o
              \sqrt{\frac{2\pi\,\zeta\,m_\mathrm{total}}{\rho_s\,d_o^2}},\tag{135}
\]


    Dabei ist $\zeta = 0.01$ das angenommene Dämpfungsverhältnis. Eine Warnung wird ausgegeben, wenn $v_\mathrm{cross}/v_\mathrm{crit} > 0.7$ gilt.

##### Auslegungsmodus {#sec:ahx:design}

Im Auslegungsmodus gibt der Benutzer eine Austrittstemperatur vor. Das Modell schätzt zunächst die erforderliche Fläche aus einer Kurzverfahrensrechnung mit der LMTD und einem angenommenen $U = 500$ W/m$^2$ K, berechnet die anfängliche Rohranzahl als $N_t = A_\mathrm{req}/(\pi\,d_o\,L_t)$ und leitet den Manteldurchmesser aus der Rohranzahlregel $D_\mathrm{otl}^2 = (4/\pi)(C_L/C_\mathrm{TP})\,N_t\,p_t^2$ ab ($C_L = 1$ für quadratische und $0.866$ für dreieckige Anordnungen, $C_\mathrm{TP}$ der Faktor für die Aufteilung der Passagen), derselben Regel, die die Geometrieprüfung anwendet, mit einem Zuschlag von 2%. Anschließend iteriert es (bis zu 20-mal), indem es eine vollständige Rating-Berechnung durchführt und $N_t$ mit dem Verhältnis $Q_\mathrm{req}/Q_\mathrm{calc}$ anpasst, bis die Abweichung innerhalb von 2% liegt. Wenn eine Randbedingung für den maximalen Druckverlust der Mantelseite aktiv ist, wird der Umlenkblechabstand bei jeder Iteration, in der die Randbedingung verletzt ist, um 20% vergrößert.

##### Kettle-Verdampfer {#sec:ahx:kettle}

Der Apparat kann als Kettle-Verdampfer (Mantel vom TEMA-Typ K) betrieben werden, die übliche Wahl für den Sumpfverdampfer einer Destillationskolonne. Die Option befindet sich auf der Seite Mantelseite (*Shell Side*). In diesem Modus ist das siedende Prozessfluid das kalte Fluid und muss auf der Mantelseite liegen; das Heizmedium (Dampf, Thermalöl, heißer Prozessstrom) strömt durch die Rohre.

###### Thermisches Modell {#thermisches-modell}

Die Mantelseite eines Kettle-Verdampfers ist ein Flüssigkeitsbad mit einer einheitlichen Temperatur, ohne Umlenkbleche und ohne Querströmung durch das Bündel. Die inkrementelle Integration aus Abschnitt [Inkrementelle Integration (Rating-Modus)](#sec:ahx:rating) wird für die Rohrseite beibehalten, und die Mantelseite wird als gut durchmischtes Bad im Austrittszustand des Prozessfluids behandelt: Die Badtemperatur und der Dampfanteil sind die Austrittstemperatur und der Dampfanteil des Austritts und werden mit den äußeren Iterationen der Rating-Berechnung festgelegt. Der Koeffizient am Bündel ist der Koeffizient des Blasensiedens nach Mostinski  beim pseudokritischen Druck des Gemischs (dem mit den Stoffmengenanteilen gemittelten kritischen Druck), der gemeinsam mit der lokalen Wärmestromdichte gelöst wird, sobald das Bad seinen Siedepunkt erreicht hat; solange das Bad noch unterkühlt ist, ist der Koeffizient der der natürlichen Konvektion an einem horizontalen Rohr (Churchill und Chu). Die Korrekturen nach Bell–Delaware, der Druckverlust der Mantelseite und die Schwingungsprüfungen gelten nicht für ein Flüssigkeitsbad und werden nicht berechnet.

###### Kettle-Mantel

Der Manteldurchmesser innen auf der Geometrieseite ist der Durchmesser des Raums, der das Rohrbündel aufnimmt. Der Kettle-Mantel darum herum wird aus dem Betriebsfall dimensioniert:

- Der Flüssigkeitsstand ist der Bündeldurchmesser plus das untere Spiel plus die Höhe, die das Wehr über der obersten Rohrreihe hält (standardmäßig 75 mm); das ist die Wehrhöhe.

- Die Dampfgeschwindigkeit über der freien Flüssigkeitsoberfläche (die Sehne des Mantels auf Höhe des Flüssigkeitsstands mal die Rohrlänge) muss unter dem zulässigen Wert $u_\mathrm{v} = K \sqrt{(\rho_L - \rho_V)/\rho_V}$ bleiben, mit $K = 0.2$ m/s als Standard .

- Der Dampfraum über der Flüssigkeit darf nicht kleiner sein als das angegebene Minimum (standardmäßig 300 mm).

Wenn der Durchmesser des Kettle-Mantels auf null belassen wird, wird der größte der Werte aus dem 1,6-Fachen des Bündeldurchmessers, dem Flüssigkeitsstand plus dem minimalen Dampfraum und dem Durchmesser, der die Geschwindigkeitsgrenze einhält, genommen und auf 10 mm aufgerundet. Wenn ein Durchmesser vorgegeben ist, werden die Prüfungen auf ihn bezogen ausgegeben. Die Ergebnisse umfassen den Durchmesser des Kettle-Mantels und sein Verhältnis zum Bündel, die Wehrhöhe, den Dampfraum, die freie Oberfläche, die Dampfgeschwindigkeit und ihren zulässigen Wert, den erzeugten Dampf und den Anteil des Zulaufs, der verdampft wird, die Badtemperatur und den Flüssigkeitsinhalt bis zum Wehr (das Kreissegment unter dem Flüssigkeitsstand abzüglich der Rohre). Das Volumen der Mantelseite und die Gewichte folgen dem Kettle-Mantel.

###### Wärmestromdichte

Die Auslegungs-Wärmestromdichte $q = Q/A$ wird mit der kritischen Wärmestromdichte des Bündels verglichen,


<a id="eq:ahx:kettlechf"></a>

\[
q_{c,b} = \phi_b \, q_{c,1}, \qquad
  q_{c,1} = 3.67 \times 10^{4}\, P_c\, P_r^{0.35}\,(1 - P_r)^{0.9}, \qquad
  \phi_b = \min\!\left(1,\; 3.1\,\frac{D_b}{N_t\, d_o}\right),\tag{136}
\]


Dabei ist $q_{c,1}$ die kritische Wärmestromdichte eines Einzelrohrs nach Mostinski ($P_c$ in bar, Ergebnis in W/m$^2$) und $\phi_b$ der Bündelfaktor nach Palen und Small , das Verhältnis der Bündelhüllfläche zur Rohroberfläche: Die inneren Rohre eines großen Bündels werden vom Dampf der darunterliegenden Rohre bedeckt, und das Bündel erreicht seine maximale Wärmestromdichte schon deutlich früher, als es ein einzelnes Rohr täte. Eine Warnung wird ausgegeben, wenn $q$ den gewählten Anteil von $q_{c,b}$ überschreitet (standardmäßig 70%), und für betriebliche Vorgaben, die sie begrenzen (zum Beispiel Kerns 40 kW/m$^2$ für organische Stoffe), kann zusätzlich eine absolute Obergrenze für die Wärmestromdichte festgelegt werden.

###### Auslegung eines Kettle-Verdampfers

Im Auslegungsmodus kann die Wärmeleistung als Stoffmengenanteil der Sumpfflüssigkeit angegeben werden, der verdampft werden muss, also als die Zahl, die die Kolonne liefert (der Dampf, der zur Kolonne zurückgeführt wird, im Verhältnis zur Flüssigkeit zum Verdampfer); die Wärmeleistung ergibt sich aus einem Flash des Mantelfluids bei vorgegebenem Druck und Dampfanteil. Die Spezifikation der Austrittstemperatur der heißen Seite aus Abschnitt [Auslegungsmodus](#sec:ahx:design) bleibt verfügbar. Nachdem die Rohranzahl für die Wärmeleistung festgelegt ist, wird die Wärmestromdichte geprüft; liegt sie über der Grenze, wird die Rohranzahl erhöht, bis die Wärmestromdichte innerhalb der Grenze liegt ($q \propto 1/N_t$, während $q_{c,b} \propto 1/\sqrt{N_t}$ gilt), und eine Warnung weist darauf hin, dass die Fläche durch die Wärmestromdichte bestimmt wird und dass das Heizmedium gedrosselt werden muss, um die vorgegebene Verdampfung einzuhalten.

###### Vorgehensweise

Für die vorläufige Dimensionierung des Verdampfers einer Kolonne gehen Sie wie folgt vor: Entnehmen Sie die Wärmeleistung des Verdampfers, die Flüssigkeit zum Verdampfer und den erzeugten Dampf aus der gelösten Kolonne; legen Sie die Sumpfflüssigkeit auf die Mantelseite und das Heizmedium auf die Rohre eines Erweiterten Wärmeübertragers (*Advanced Heat Exchanger*) mit der Kettle-Option; führen Sie den Auslegungsmodus mit dem Dampfanteil der Kolonne aus; lesen Sie Anzahl und Länge der Rohre, den Bündeldurchmesser, den Durchmesser des Kettle-Mantels, die Wehrhöhe und den Flüssigkeitsinhalt für die Apparateliste und das Datenblatt ab. Der Kettle-Mantel ist eine konzeptionelle Größe; die mechanische Auslegung ist Sache des Herstellers.

##### Simulationsmodus {#sec:ahx:simulation}

Im Simulationsmodus gibt der Benutzer einen konstanten Gesamtkoeffizienten $U$ vor. Es wird eine vollständige Rating-Berechnung durchgeführt, um die geometrieabhängige LMTD und den Faktor $F$ zu erhalten; dann wird die Wärmeleistung als $Q = U\,A\,F\,\Delta T_\mathrm{lm}$ neu berechnet, und die Austrittstemperaturen werden durch Druck-Enthalpie-Flashes zurückgewonnen.

##### Modus Verschmutzungsfaktor {#sec:ahx:fouling}

Im Modus Verschmutzungsfaktor (*Fouling Factor*) werden beide Austrittstemperaturen vorgegeben. Das Modell berechnet $Q$ aus der Energiebilanz der heißen Seite und dann den “verschmutzten” Gesamtkoeffizienten $U_\mathrm{dirty} = Q/(A\,F\,\Delta T_\mathrm{lm})$. Eine Rating-Berechnung wird ohne Verschmutzung wiederholt, um $U_\mathrm{clean}$ zu erhalten. Der gesamte Verschmutzungswiderstand ist:


<a id="eq:ahx:Rf"></a>

\[
R_f = \frac{1}{U_\mathrm{dirty}} - \frac{1}{U_\mathrm{clean}}.\tag{137}
\]


##### Übersicht der Parameter

Tabelle [7](#tab:ahx:params) listet die wichtigsten vom Benutzer einstellbaren Parameter auf.



<a id="tab:ahx:params"></a>



<table>
<caption>Tabelle 7: Wichtige Parameter des Erweiterten Wärmeübertragers.</caption>
<thead>
<tr>
<th style="text-align: left;">Parameter</th>
<th style="text-align: left;">Einheiten</th>
<th style="text-align: left;">Standard</th>
<th style="text-align: left;">Beschreibung</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Parameter</td>
<td style="text-align: left;">Einheiten</td>
<td style="text-align: left;">Standard</td>
<td style="text-align: left;">Beschreibung</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;"><em>Fortsetzung auf der nächsten Seite</em></td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Berechnungsmodus</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Rating</td>
<td style="text-align: left;">Rating, Design, Simulation oder FoulingFactor</td>
</tr>
<tr>
<td style="text-align: left;">Strömungsrichtung</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Gegenstrom</td>
<td style="text-align: left;">Gegenstrom oder Gleichstrom</td>
</tr>
<tr>
<td style="text-align: left;">Anzahl der Inkremente</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">20</td>
<td style="text-align: left;">Auflösung der Integration</td>
</tr>
<tr>
<td style="text-align: left;">Max. Iterationen</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">100</td>
<td style="text-align: left;">Grenze der äußeren Konvergenzschleife</td>
</tr>
<tr>
<td style="text-align: left;">Toleranz</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;"><span class="math inline">\(10^{-6}\)</span></td>
<td style="text-align: left;">Relative Konvergenztoleranz der Wärmeleistung</td>
</tr>
<tr>
<td style="text-align: left;">Gesamtkoeffizient</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Vom Benutzer vorgegebenes <span class="math inline">\(U\)</span> (Simulationsmodus)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Mantel</em></td>
</tr>
<tr>
<td style="text-align: left;">Mantel <span class="math inline">\(D_s\)</span></td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">500</td>
<td style="text-align: left;">Manteldurchmesser innen</td>
</tr>
<tr>
<td style="text-align: left;">Mantelpassagen</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Anzahl der Mantelpassagen</td>
</tr>
<tr>
<td style="text-align: left;">Mäntel in Reihe</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Anzahl der in Reihe geschalteten Mäntel</td>
</tr>
<tr>
<td style="text-align: left;">TEMA-Typ</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">AEL</td>
<td style="text-align: left;">TEMA-Bezeichnung</td>
</tr>
<tr>
<td style="text-align: left;">Umlenkblechtyp</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Einf.-seg.</td>
<td style="text-align: left;">Einfach segmentiert, doppelt segmentiert, NTIW</td>
</tr>
<tr>
<td style="text-align: left;">Umlenkblechausschnitt <span class="math inline">\(B_c\)</span></td>
<td style="text-align: left;">%</td>
<td style="text-align: left;">25</td>
<td style="text-align: left;">Umlenkblechausschnitt in Prozent</td>
</tr>
<tr>
<td style="text-align: left;">Umlenkblechabstand <span class="math inline">\(L_b\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">0.25</td>
<td style="text-align: left;">Mittlerer Umlenkblechabstand</td>
</tr>
<tr>
<td style="text-align: left;">Verschmutzung Mantel</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">0.0002</td>
<td style="text-align: left;">Verschmutzungswiderstand der Mantelseite</td>
</tr>
<tr>
<td style="text-align: left;">Dichtstreifen</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Paare von Dichtstreifen</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Rohre</em></td>
</tr>
<tr>
<td style="text-align: left;">Rohr <span class="math inline">\(d_o\)</span></td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">25.4</td>
<td style="text-align: left;">Rohraußendurchmesser</td>
</tr>
<tr>
<td style="text-align: left;">Rohr <span class="math inline">\(d_i\)</span></td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">21.2</td>
<td style="text-align: left;">Rohrinnendurchmesser</td>
</tr>
<tr>
<td style="text-align: left;">Rohrlänge <span class="math inline">\(L_t\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">4.88</td>
<td style="text-align: left;">Rohrlänge</td>
</tr>
<tr>
<td style="text-align: left;">Anzahl der Rohre <span class="math inline">\(N_t\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">100</td>
<td style="text-align: left;">Rohre je Mantel</td>
</tr>
<tr>
<td style="text-align: left;">Rohrpassagen <span class="math inline">\(N_{tp}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">2</td>
<td style="text-align: left;">Rohrpassagen je Mantel</td>
</tr>
<tr>
<td style="text-align: left;">Rohrteilung <span class="math inline">\(P_t\)</span></td>
<td style="text-align: left;">mm</td>
<td style="text-align: left;">31.75</td>
<td style="text-align: left;">Teilung von Mitte zu Mitte</td>
</tr>
<tr>
<td style="text-align: left;">Rohranordnung</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">30° Dreieck</td>
<td style="text-align: left;">Anordnungsmuster</td>
</tr>
<tr>
<td style="text-align: left;">Rohr <span class="math inline">\(k_w\)</span></td>
<td style="text-align: left;">W/m K</td>
<td style="text-align: left;">50</td>
<td style="text-align: left;">Wärmeleitfähigkeit der Rohrwand</td>
</tr>
<tr>
<td style="text-align: left;">Verschmutzung Rohr</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">0.0002</td>
<td style="text-align: left;">Verschmutzungswiderstand der Rohrseite</td>
</tr>
</tbody>
</table>



##### Ergebnisse

Nach einer erfolgreichen Berechnung stehen die folgenden Ergebnisse zur Verfügung:

- Wärmeleistung $Q$, Austrittstemperaturen der heißen und der kalten Seite.

- Wärmeübergangskoeffizienten der Mantelseite und der Rohrseite (lokal und gemittelt).

- Gesamtkoeffizient $U$ (berechnet oder vorgegeben).

- LMTD und Korrekturfaktor $F$.

- Thermischer Wirkungsgrad $\varepsilon$.

- Druckverluste der Mantelseite und der Rohrseite.

- Gesamter Verschmutzungsfaktor (Modus Verschmutzungsfaktor).

- Profile von Temperatur, Wärmeleistung und Dampfanteil entlang des Apparats.

- Schwingungswarnungen (falls vorhanden).

- Kettle-Verdampfer: Manteldurchmesser, Wehrhöhe, Dampfraum, freie Oberfläche, Dampfgeschwindigkeit, erzeugter Dampf, Wärmestromdichte im Vergleich zur kritischen Wärmestromdichte des Bündels, Flüssigkeitsinhalt und die Kettle-Prüfungen (Abschnitt [Kettle-Verdampfer](#sec:ahx:kettle)).

#### Dampfkompressions-Kältemaschine {#sec:vcc}

##### Überblick

Die **Dampfkompressions-Kältemaschine** (**Vapor Compression Chiller**) ist eine benutzerdefinierte Grundoperation, die einen vollständigen mehrstufigen mechanischen Kältekreislauf simuliert. Sie ist für Anwendungen in Raffinerien und der Petrochemie vorgesehen, bei denen Prozessströme unter die Temperatur gekühlt werden müssen, die mit Kühlwasser oder Luft allein erreichbar ist, etwa bei der LPG-Gewinnung, der Taupunktregelung von Gas, der Kühlung des Alkylierungsfeeds und der Zwischenkühlung in Aminanlagen.

Das Modell deckt den vollständigen thermodynamischen Kreislauf (Verdampfung, Verdichtung, Kondensation und Expansion) sowie die vorläufige Dimensionierung der wichtigsten Apparate ab: Verdichter und Wärmeübertrager. Alle thermodynamischen Berechnungen werden über das Stoffdatenpaket des Fließbilds durchgeführt, sodass jede in DWSIM verfügbare Zustandsgleichung oder jedes Aktivitätskoeffizientenmodell für die Kältemittelseite verwendet werden kann.

##### Topologie der Ströme

Die Grundoperation hat die folgenden Anschlüsse:







| **Anschluss** | **Richtung** | **Typ** | **Beschreibung** |
|:---|:---|:---|:---|
| Process In | Eingang | Stoffstrom | Zu kühlendes Prozessfluid (Mantelseite des Verdampfers) |
| Cooling Fluid In | Eingang | Stoffstrom | Kühlmedium des Kondensators (Wasser, Glykol, Luft usw.) |
| Shaft Power In | Eingang | Energiestrom | Elektrische oder mechanische Leistung zum Antrieb der Verdichter (optional) |
| Process Out | Ausgang | Stoffstrom | Gekühltes Prozessfluid, das den Verdampfer verlässt |
| Cooling Fluid Out | Ausgang | Stoffstrom | Erwärmtes Kühlmedium, das den Kondensator verlässt |



##### Konfiguration

###### Verdichtungsstufen

Es können eine bis drei Verdichtungsstufen vorgegeben werden. Die Zwischendrücke werden geometrisch verteilt (gleiches Druckverhältnis je Stufe):


<a id="eq:vcc:interstage"></a>

\[
r = \left(\frac{P_{\mathrm{cond}}}{P_{\mathrm{evap}}}\right)^{1/N},
  \qquad
  P_i = P_{\mathrm{evap}}\,r^{i}, \quad i = 0, 1, \ldots, N,\tag{138}
\]


Dabei ist $N$ die Anzahl der Stufen, $P_{\mathrm{evap}}$ der Druck im Verdampfer und $P_{\mathrm{cond}}$ der Druck im Kondensator.

###### Flash-Economizer

Zwischen zwei benachbarten Stufen kann optional ein Flash-Economizer mit offenem Kreislauf installiert werden. Das flüssige Kältemittel, das den vorgelagerten Kondensator oder den Flüssigkeitssammler zwischen den Stufen verlässt, wird auf den Zwischendruck entspannt. Der entstehende Dampf wird in die Saugseite der nächsten Stufe eingespeist, wodurch sich der Kältemittelumlauf auf der Ebene des Verdampfers verringert und die Leistungszahl des Kreislaufs verbessert. Der Dampfanteil bei der Flash-Bedingung ergibt sich aus einem isenthalpen Flash:


<a id="eq:vcc:econ_flash"></a>

\[
H_{\mathrm{in}} = H_{\mathrm{liq}}\,(1-\psi) + H_{\mathrm{vap}}\,\psi,\tag{139}
\]


Dabei ist $\psi$ der molare Dampfanteil und $H_{\mathrm{in}}$ die Enthalpie der Flüssigkeit, die mit konstanter Enthalpie in den Economizer eintritt (isenthalpes Ventil davor).

###### Kältemittel

Die Zusammensetzung des Kältemittels wird festgelegt, indem Sie Komponenten auswählen, die bereits im Fließbild vorhanden sind, und deren Stoffmengenanteile vorgeben. Jedes im Fließbild registrierte Stoffdatenpaket kann der Kältemittelseite unabhängig zugewiesen werden. Die Zustandsgleichung nach Peng–Robinson wird für Kohlenwasserstoffe und gängige HFKW-Kältemittel empfohlen.

##### Thermodynamisches Modell

###### Zustandspunkte

Der Kältemittelkreislauf wird durch vier kanonische Zustandspunkte je Stufe beschrieben:

- **Punkt 1**: Austritt des Verdampfers: gesättigter (oder leicht überhitzter) Dampf bei $P_{\mathrm{evap}}$, ermittelt aus einem Taupunkt-Flash.

- **Punkt 2s**: Isentroper Austritt des Verdichters: Die Entropie ist gleich der von Punkt 1, der Druck ist gleich dem Austrittsdruck der Stufe. Ermittelt aus einem $P$–$S$-Flash.

- **Punkt 2**: Tatsächlicher Austritt des Verdichters: Die Enthalpie ist um den isentropen Wirkungsgrad korrigiert.

- **Punkt 3**: Austritt des Kondensators: gesättigte Flüssigkeit bei $P_{\mathrm{cond}}$, ermittelt aus einem Siedepunkt-Flash.

- **Punkt 4**: Austritt des Expansionsventils: isenthalper Flash auf $P_{\mathrm{evap}}$.

###### Verdichter

Die tatsächliche spezifische Arbeit und der Austrittszustand jeder Stufe sind:


<a id="eq:vcc:w_is"></a><a id="eq:vcc:w_act"></a><a id="eq:vcc:h2"></a><a id="eq:vcc:shaft"></a>

\[
\begin{align}
  w_{\mathrm{is}} &= H_{2\mathrm{s}} - H_1, \tag{140} \\
  w_{\mathrm{act}} &= \frac{w_{\mathrm{is}}}{\eta_{\mathrm{is}}}, \tag{141} \\
  H_2 &= H_1 + w_{\mathrm{act}}, \tag{142} \\
  \dot{W}_{\mathrm{shaft},i} &= \dot{n}_{\mathrm{ref},i}\,\frac{w_{\mathrm{act}}}{\eta_{\mathrm{mech}}}, \tag{143}
\end{align}
\]


Dabei sind $\eta_{\mathrm{is}}$ und $\eta_{\mathrm{mech}}$ der isentrope beziehungsweise der mechanische Wirkungsgrad, und $\dot{n}_{\mathrm{ref},i}$ ist der Molenstrom des Kältemittels durch Stufe $i$.

###### Kältemittelumlauf

Der Molenstrom auf der Ebene des Verdampfers wird aus der Wärmebilanz des Prozessstroms bestimmt:


<a id="eq:vcc:refflow"></a>

\[
\dot{n}_{\mathrm{ref}} = \frac{\dot{Q}_{\mathrm{evap}}}{H_1 - H_4},\tag{144}
\]


Dabei ist $\dot{Q}_{\mathrm{evap}} = \dot{n}_{\mathrm{proc}}\,(H_{\mathrm{proc,in}} - H_{\mathrm{proc,out}})$ die Wärmelast auf der Prozessseite. Wenn Economizer vorhanden sind, wird der Strom durch jede folgende Stufe um den eingespeisten Flash-Dampf erhöht.

###### Energiebilanz

Die Gesamtenergiebilanz ist:


<a id="eq:vcc:energy"></a>

\[
\dot{Q}_{\mathrm{cond}} = \dot{Q}_{\mathrm{evap}} + \sum_{i=1}^{N} \dot{W}_{\mathrm{shaft},i}.\tag{145}
\]


###### Leistungszahl



<a id="eq:vcc:cop"></a>

\[
\mathrm{COP} = \frac{\dot{Q}_{\mathrm{evap}}}{\displaystyle\sum_{i=1}^{N} \dot{W}_{\mathrm{shaft},i}}.\tag{146}
\]


##### Spezifikationen von Verdampfer und Kondensator

###### Verdampfer

Der Benutzer kann entweder die Verdampfungstemperatur $T_{\mathrm{evap}}$ (aus der $P_{\mathrm{evap}}$ durch eine Taupunktberechnung bestimmt wird) oder direkt den Verdampferdruck $P_{\mathrm{evap}}$ vorgeben.

###### Kondensator

Es stehen drei Spezifikationsmodi zur Verfügung:

1.  Feste Kondensatortemperatur $T_{\mathrm{cond}}$.

2.  Fester Kondensatordruck $P_{\mathrm{cond}}$.

3.  Grädigkeit (Approach-Temperaturdifferenz): $T_{\mathrm{cond}} = T_{\mathrm{cool,in}} + \Delta T_{\mathrm{app}}$, wobei $T_{\mathrm{cool,in}}$ die Eintrittstemperatur des Kühlstroms ist.

##### Dimensionierung der Apparate

###### Dimensionierung der Verdichter

Für jede Stufe ist der tatsächliche Volumenstrom bei den Saugbedingungen:


<a id="eq:vcc:vdot"></a>

\[
\dot{V}_{\mathrm{suc}} = \dot{n}_{\mathrm{ref},i}\,\hat{V}_{m,\mathrm{suc}},\tag{147}
\]


Dabei ist $\hat{V}_{m,\mathrm{suc}}$ das molare Volumen bei den Saugbedingungen, das das Stoffdatenpaket liefert.

Der Polytropenexponent $n$ wird aus dem isentropen Temperaturverhältnis und dem tatsächlichen Temperaturverhältnis abgeschätzt:


<a id="eq:vcc:polytropic"></a>

\[
\gamma \approx 1 + \frac{\ln r}{\ln\!\left(T_{2\mathrm{s}}/T_1\right)},
  \qquad
  \eta_p = \frac{\gamma - 1}{\gamma}\,\frac{\ln r}{\ln\!\left(T_2/T_1\right)},
  \qquad
  \frac{n}{n-1} = \eta_p\,\frac{\gamma}{\gamma - 1},\tag{148}
\]


Dabei ist $r = P_{\mathrm{dis}}/P_{\mathrm{suc}}$ das Druckverhältnis der Stufe.

Die polytrope Förderhöhe (Methode nach Schultz, vereinfacht) ist:


<a id="eq:vcc:polhead"></a>

\[
H_p = \frac{R\,T_{\mathrm{suc}}}{M_w}\,\frac{n}{n-1}
        \left[\left(\frac{P_{\mathrm{dis}}}{P_{\mathrm{suc}}}\right)^{(n-1)/n} - 1\right],\tag{149}
\]


in J/kg, wobei $M_w$ die molare Masse des Kältemittels ist.

Für *Kreiselverdichter* ist die dimensionslose spezifische Drehzahl:


<a id="eq:vcc:ns"></a>

\[
N_s = \frac{n_{\mathrm{rev}}\,\sqrt{\dot{V}_{\mathrm{suc}}}}{H_p^{3/4}},\tag{150}
\]


mit $n_{\mathrm{rev}}$ in U/s, $\dot{V}$ in m$^3$/s und $H_p$ in m.

Für *Kolbenverdichter* ist der volumetrische Wirkungsgrad:


<a id="eq:vcc:etavol"></a>

\[
\eta_{\mathrm{vol}} = 1 + c - c\,r^{1/n},\tag{151}
\]


Dabei ist $c$ das Verhältnis des schädlichen Raums (Benutzereingabe). Der erforderliche Hubvolumenstrom ist:


<a id="eq:vcc:disp"></a>

\[
\dot{V}_{\mathrm{disp}} = \frac{\dot{V}_{\mathrm{suc}}}{\eta_{\mathrm{vol}}}.\tag{152}
\]


###### Dimensionierung der Wärmeübertrager

Sowohl der Verdampfer als auch der Kondensator werden nach der LMTD-Methode dimensioniert. Für Gegenstrom gilt:


<a id="eq:vcc:lmtd"></a>

\[
\Delta T_{\mathrm{lm}} = \frac{\Delta T_1 - \Delta T_2}{\ln(\Delta T_1/\Delta T_2)},\tag{153}
\]


Dabei sind $\Delta T_1$ und $\Delta T_2$ die Grädigkeiten (Endtemperaturdifferenzen) an den beiden Enden des Wärmeübertragers.

Die erforderliche Wärmeübertragungsfläche ist:


<a id="eq:vcc:area"></a>

\[
A = \frac{\dot{Q}}{U\,\Delta T_{\mathrm{lm}}},\tag{154}
\]


mit dem Gesamtwärmedurchgangskoeffizienten:


<a id="eq:vcc:U"></a>

\[
\frac{1}{U} = \frac{1}{h_{\mathrm{ref}}} + \frac{1}{h_{\mathrm{fluid}}} + R_f,\tag{155}
\]


Dabei ist $R_f$ der kombinierte Verschmutzungswiderstand (m$^2$ K/W).

###### Verdampfer: Sieden auf der Kältemittelseite. {#verdampfer-sieden-auf-der-kältemittelseite.}

Der Wärmeübergangskoeffizient beim Sieden wird mit der Behältersiedekorrelation von Cooper mit reduziertem Druck abgeschätzt :


<a id="eq:vcc:cooper"></a>

\[
h_{\mathrm{boil}} = 55\,P_r^{0.12}\,\bigl(-\log_{10} P_r\bigr)^{-0.55}
                      M_w^{-0.5}\,q^{0.67},\tag{156}
\]


in W/m$^2$ K, wobei $P_r = P/P_c$ der reduzierte Druck, $M_w$ die molare Masse in g/mol und $q$ die Wärmestromdichte in W/m$^2$ ist. Weil $h = q/\Delta T_{\mathrm{lm}}$ gilt, ergibt sich durch Einsetzen von $q = h\,\Delta T_{\mathrm{lm}}$ und Auflösen nach $h$:


<a id="eq:vcc:cooper_solved"></a>

\[
h_{\mathrm{boil}}
    = \left[55\,P_r^{0.12}\,\bigl(-\log_{10} P_r\bigr)^{-0.55} M_w^{-0.5}
      \,\Delta T_{\mathrm{lm}}^{0.67}\right]^{1/0.33}.\tag{157}
\]


Der kritische Druck eines Kältemittelgemischs wird mit der Mischungsregel von Kay abgeschätzt: $P_{c,\mathrm{mix}} = \sum_i z_i\,P_{c,i}$.

###### Kondensator: Kondensation auf der Kältemittelseite. {#kondensator-kondensation-auf-der-kältemittelseite.}

Der Wärmeübergangskoeffizient bei der Kondensation wird mit der Korrelation von Shah  bei einem mittleren Dampfgehalt von $x = 0.5$ abgeschätzt:


<a id="eq:vcc:shah"></a>

\[
h_{\mathrm{cond}} = h_L\left(0.55 + \frac{2.09}{P_r^{0.38}}\right),\tag{158}
\]


Dabei ist $h_L$ der Wärmeübergangskoeffizient für die einphasige Strömung der Flüssigphase, der für typische Kältemittel bei Kondensationsbedingungen mit 800 W/m$^2$ K angenähert wird. Diese Korrelation ist für die vorläufige Flächenabschätzung ausreichend; eine rigorose Dimensionierung erfordert stoffspezifische Transporteigenschaften.

###### Seite des Prozessfluids und des Kühlfluids. {#seite-des-prozessfluids-und-des-kühlfluids.}

Der Wärmeübergangskoeffizient auf der Seite des Prozessfluids (Verdampfer) oder des Kühlfluids (Kondensator) kann vom Benutzer direkt vorgegeben oder auf einem konservativen Standardwert belassen werden. Wenn Standardwerte verwendet werden, setzt das Modell 2000 W/m$^2$ K für die Prozessseite (Flüssigkeit) an und wählt für die Kühlseite zwischen 80 W/m$^2$ K (Gas- oder Luftstrom, erkennbar an der geringen Dichte) und 4000 W/m$^2$ K (Flüssigkeitsstrom).

##### Übersicht der Parameter

Tabelle [8](#tab:vcc:params) listet alle vom Benutzer einstellbaren Parameter auf.



<a id="tab:vcc:params"></a>



<table>
<caption>Tabelle 8: Parameter der Dampfkompressions-Kältemaschine.</caption>
<thead>
<tr>
<th style="text-align: left;">Parameter</th>
<th style="text-align: left;">Einheiten</th>
<th style="text-align: left;">Standard</th>
<th style="text-align: left;">Beschreibung</th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Parameter</td>
<td style="text-align: left;">Einheiten</td>
<td style="text-align: left;">Standard</td>
<td style="text-align: left;">Beschreibung</td>
</tr>
<tr>
<td colspan="4" style="text-align: right;"><em>Fortsetzung auf der nächsten Seite</em></td>
</tr>
<tr>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
<td style="text-align: left;"></td>
</tr>
<tr>
<td style="text-align: left;">Anzahl der Stufen</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">1</td>
<td style="text-align: left;">Ganzzahl 1–3</td>
</tr>
<tr>
<td style="text-align: left;">Economizer-Maske</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">Bitmaske: Bit 0 = nach Stufe 1, Bit 1 = nach Stufe 2</td>
</tr>
<tr>
<td style="text-align: left;">Kältemittel-SDP</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Name des Stoffdatenpakets für das Kältemittel</td>
</tr>
<tr>
<td style="text-align: left;">Kältemittel-Komp.</td>
<td style="text-align: left;">mol/mol</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Stoffmengenanteile der Komponenten des Fließbilds</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Verdampfer</em></td>
</tr>
<tr>
<td style="text-align: left;">Verdampferspezifikation</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Temperatur</td>
<td style="text-align: left;">Temperatur oder Druck</td>
</tr>
<tr>
<td style="text-align: left;">Verdampfer-<span class="math inline">\(T\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">258.15</td>
<td style="text-align: left;">Verdampfertemperatur (wenn Spezifikation = T)</td>
</tr>
<tr>
<td style="text-align: left;">Verdampfer-<span class="math inline">\(P\)</span></td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">2  10<span class="math inline">\(^5\)</span></td>
<td style="text-align: left;">Verdampferdruck (wenn Spezifikation = P)</td>
</tr>
<tr>
<td style="text-align: left;">Wärmeübertragertyp (Verd.)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Mantel&amp;Rohr</td>
<td style="text-align: left;">Rohrbündel oder Platte</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(U\)</span>-Vorgabe (Verd.)</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = Korrelation verwenden</td>
</tr>
<tr>
<td style="text-align: left;">Verschmutzung (Verd.)</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">2  10<span class="math inline">\(^{-4}\)</span></td>
<td style="text-align: left;">Kombinierter Verschmutzungswiderstand</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(h\)</span> der Prozessseite</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = Standardwert verwenden (2000)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Kondensator</em></td>
</tr>
<tr>
<td style="text-align: left;">Kondensatorspezifikation</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Festes <span class="math inline">\(T\)</span></td>
<td style="text-align: left;">Festes T, festes P oder Grädigkeit <span class="math inline">\(\Delta T\)</span></td>
</tr>
<tr>
<td style="text-align: left;">Kondensator-<span class="math inline">\(T\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">318.15</td>
<td style="text-align: left;">(wenn Spezifikation = festes T)</td>
</tr>
<tr>
<td style="text-align: left;">Kondensator-<span class="math inline">\(P\)</span></td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">12  10<span class="math inline">\(^5\)</span></td>
<td style="text-align: left;">(wenn Spezifikation = festes P)</td>
</tr>
<tr>
<td style="text-align: left;">Grädigkeit <span class="math inline">\(\Delta T\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">5.0</td>
<td style="text-align: left;">(wenn Spezifikation = Grädigkeit <span class="math inline">\(\Delta T\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Wärmeübertragertyp (Kond.)</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Mantel&amp;Rohr</td>
<td style="text-align: left;">Rohrbündel oder Platte</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(U\)</span>-Vorgabe (Kond.)</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = Korrelation verwenden</td>
</tr>
<tr>
<td style="text-align: left;">Verschmutzung (Kond.)</td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span>K/W</td>
<td style="text-align: left;">2  10<span class="math inline">\(^{-4}\)</span></td>
<td style="text-align: left;">Kombinierter Verschmutzungswiderstand</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(h\)</span> der Kühlseite</td>
<td style="text-align: left;">W/m<span class="math inline">\(^2\)</span>K</td>
<td style="text-align: left;">0</td>
<td style="text-align: left;">0 = automatische Erkennung</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Verdichter (je Stufe, <span class="math inline">\(i\)</span> = 1, 2, 3)</em></td>
</tr>
<tr>
<td style="text-align: left;">Typ<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Kreisel</td>
<td style="text-align: left;">Kreisel oder Kolben</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\eta_{\mathrm{is},i}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.75</td>
<td style="text-align: left;">Isentroper Wirkungsgrad</td>
</tr>
<tr>
<td style="text-align: left;"><span class="math inline">\(\eta_{\mathrm{mech},i}\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.95</td>
<td style="text-align: left;">Mechanischer Wirkungsgrad</td>
</tr>
<tr>
<td style="text-align: left;">Drehzahl<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">rpm</td>
<td style="text-align: left;">3000</td>
<td style="text-align: left;">Drehzahl (Kreisel)</td>
</tr>
<tr>
<td style="text-align: left;">Schadraum<span class="math inline">\(_i\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">0.05</td>
<td style="text-align: left;">Verhältnis des schädlichen Raums (Kolben)</td>
</tr>
</tbody>
</table>



##### Ergebnisse

Nach einer erfolgreichen Berechnung stehen die folgenden Ergebnisse im Bericht der Grundoperation und auf der Registerkarte Ergebnisse des Editors zur Verfügung:

- Kreislauf: COP, Wärmeleistung des Verdampfers, Wärmeleistung des Kondensators, gesamte Wellenleistung, Molenstrom des Kältemittels, Zwischendrücke.

- Je Stufe: Temperatur, Druck, Enthalpie und Entropie bei Saugung und Austritt; Druckverhältnis; Wellenleistung; Polytropenexponent und Förderhöhe; polytroper Wirkungsgrad; Saugvolumenstrom; vom Verdichtertyp abhängiges Dimensionierungsergebnis (spezifische Drehzahl oder volumetrischer Wirkungsgrad und Hubvolumen).

- Je Economizer: Dampfanteil des Flashs, eingespeister Dampf, mitgerissene Flüssigkeit.

- Verdampfer und Kondensator: LMTD, $h$ auf der Kältemittelseite, $h$ auf der Fluidseite, Gesamtkoeffizient $U$, Verschmutzungswiderstand, erforderliche Wärmeübertragungsfläche, Endtemperaturen.

#### Air Cooler 2 {#sec:aircooler2}

##### Überblick. {#überblick.}

Der **Air Cooler 2** bildet einen Luftkühler mit Zwangsbelüftung ab, in dem ein Prozessfluid (heiße Seite) durch horizontale Rohre strömt und Umgebungsluft (kalte Seite) von einem Ventilator über die Außenseite des Rohrbündels geblasen wird. Das Modell ist eine Vereinfachung der Berechnungsmethode für Rohrbündel-Wärmeübertrager nach TEMA, angepasst an die Luftkühlung.

##### Stromtopologie. {#stromtopologie.}







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Fluid Inlet | Eingang (Stoffstrom) | Heißes Prozessfluid |
| Power Inlet | Eingang (Energiestrom) | Wellenleistung des Ventilators (optional) |
| Fluid Outlet | Ausgang (Stoffstrom) | Gekühltes Prozessfluid |



Die Ströme auf der Luftseite werden vom Modell intern aus den vom Benutzer vorgegebenen Umgebungsbedingungen erzeugt und sind nicht direkt mit dem Fließbild verbunden.

##### Modell des Luftvolumenstroms des Ventilators. {#modell-des-luftvolumenstroms-des-ventilators.}

Der tatsächliche Luftvolumenstrom ist proportional zur Drehzahl des Ventilators im Verhältnis zu einem Referenzzustand:


<a id="eq:ac_fan"></a>

\[
\dot{V}_{\mathrm{air}} = \dot{V}_{\mathrm{ref}}
        \frac{N_{\mathrm{actual}}}{N_{\mathrm{ref}}}\tag{159}
\]


Dabei sind $\dot{V}_{\mathrm{ref}}$ (m$^3$ s$^{-1}$) und $N_{\mathrm{ref}}$ (rpm) vom Benutzer vorgegebene Referenzwerte.

##### Berechnungsmodi. {#berechnungsmodi.}

Es stehen drei Berechnungsmodi zur Verfügung:

1.  **Austrittstemperatur festlegen**: Der Benutzer legt die Austrittstemperatur des heißen Fluids $T_{h,\mathrm{out}}$ fest; das Modell berechnet die Wärmelast $Q$, die Austrittstemperatur der Luft $T_{c,\mathrm{out}}$ und das Produkt $UA$.

2.  **Geometrie festlegen**: Der Benutzer gibt die Geometrie des Rohrbündels vor; das Modell iteriert, um $T_{h,\mathrm{out}}$ und $T_{c,\mathrm{out}}$ zu bestimmen, und verwendet dafür die vereinfachte Methode nach Tinker  für die Berechnung des Rohrbündel-Wärmeübertragers.

3.  **Gesamt-UA festlegen**: Der Benutzer gibt das Produkt $UA$ (W K$^{-1}$) vor; das Modell wendet die $\varepsilon$-NTU-Methode an, um die Austrittstemperaturen und $Q$ zu bestimmen.

##### Gesamte Wärmebilanz. {#gesamte-wärmebilanz.}

Alle Modi verwenden die grundlegenden Gleichungen für Wärmeübertrager:


<a id="eq:ac_UAFLMTD"></a>

\[
Q = U A F \,\Delta T_{\mathrm{lm}}\tag{160}
\]




<a id="eq:ac_enthalpy"></a>

\[
Q = -\dot{m}_h \bigl(h_{h,\mathrm{out}} - h_{h,\mathrm{in}}\bigr)
      =  \dot{m}_c \bigl(h_{c,\mathrm{out}} - h_{c,\mathrm{in}}\bigr)\tag{161}
\]


Dabei ist $U$ (W m$^{-2}$ K$^{-1}$) der Gesamtwärmedurchgangskoeffizient, $A$ (m$^2$) die äußere Rohroberfläche und $F$ der Korrekturfaktor der logarithmischen mittleren Temperaturdifferenz.

##### LMTD und Korrekturfaktor. {#lmtd-und-korrekturfaktor.}

Die logarithmische mittlere Temperaturdifferenz für Gegenstrom ist


<a id="eq:ac_lmtd"></a>

\[
\Delta T_{\mathrm{lm}} =
        \frac{(T_{h,\mathrm{in}}-T_{c,\mathrm{out}})
            - (T_{h,\mathrm{out}}-T_{c,\mathrm{in}})}
             {\ln\!\dfrac{T_{h,\mathrm{in}}-T_{c,\mathrm{out}}}
                         {T_{h,\mathrm{out}}-T_{c,\mathrm{in}}}}\tag{162}
\]


Der Korrekturfaktor $F$ berücksichtigt die Geometrie mit mehreren Passagen (1 Mantel, 2 Rohrpassagen) . Mit der Definition


<a id="eq:ac_RP"></a>

\[
R = \frac{T_{h,\mathrm{in}}-T_{h,\mathrm{out}}}
             {T_{c,\mathrm{out}}-T_{c,\mathrm{in}}}, \qquad
    P = \frac{T_{c,\mathrm{out}}-T_{c,\mathrm{in}}}
             {T_{h,\mathrm{in}}-T_{c,\mathrm{in}}}\tag{163}
\]


und der Hilfsvariablen $S = \dfrac{(1-RP)/(1-P)-1}{(1-RP)/(1-P)-R}$ ist der Korrekturfaktor für $R \neq 1$


<a id="eq:ac_F"></a>

\[
F = \frac{\sqrt{R^2+1}\ln\!\dfrac{1-S}{1-RS}}
             {(R-1)\ln\!\dfrac{2-S\!\left(R+1-\sqrt{R^2+1}\right)}
                              {2-S\!\left(R+1+\sqrt{R^2+1}\right)}}\tag{164}
\]


Für $R = 1$ wird die Grenzform $F = \dfrac{S\sqrt{2}}{(1-S)\ln\!
\dfrac{2(1-S)+S\sqrt{2}}{2(1-S)-S\sqrt{2}}}$ angewendet.

##### Wärmeübertragung auf der Rohrseite (Gnielinski / Petukhov). {#wärmeübertragung-auf-der-rohrseite-gnielinski-petukhov.}

Der innere Wärmeübergangskoeffizient $h_i$ (W m$^{-2}$ K$^{-1}$) wird aus der Korrelation von Gnielinski und Petukhov  ausgewertet:


<a id="eq:ac_hi"></a>

\[
h_i = \frac{k_h}{D_i}\,
          \frac{(f/8)(Re_t - 1000)\,Pr_t}
               {1 + 12.7\sqrt{f/8}\,(Pr_t^{2/3}-1)}\tag{165}
\]


Der Darcy-Reibungsfaktor $f$ der Rohrseite wird mit einer expliziten Näherung berechnet ; für laminare Strömung ($Re \le 3250$) gilt $f = 64/Re$.

##### Druckverlust auf der Rohrseite. {#druckverlust-auf-der-rohrseite.}



<a id="eq:ac_dptube"></a>

\[
\Delta P_{\mathrm{tube}} = f\,\frac{L\,n_{\mathrm{pass}}}{D_i}
        \,\frac{\rho_h u_t^2}{2}\tag{166}
\]


Dabei ist $u_t = \dot{m}_h / (\rho_h\,n_t\,\pi D_i^2/4)$ die Geschwindigkeit im Rohr und $n_t = N_{\mathrm{tubes}} / n_{\mathrm{pass}}$ die Anzahl der Rohre je Passage.

##### Wärmeübertragung auf der Luftseite (Holman). {#wärmeübertragung-auf-der-luftseite-holman.}

Der äußere (luftseitige) Wärmeübergangskoeffizient $h_e$ (W m$^{-2}$ K$^{-1}$) über dem Rohrbündel wird aus der Korrelation von Holman  ausgewertet:


<a id="eq:ac_he"></a>

\[
\frac{h_e D_e}{k_c} = 0.287\,Re_e^{0.61}\,Pr_c^{1/3}\tag{167}
\]


Dabei ist $Re_e = G_s D_e / \mu_c$ die Reynolds-Zahl der Mantelseite und $G_s = \dot{m}_c / S_{\mathrm{flow}}$ die Massenstromdichte durch die kleinste freie Strömungsfläche $S_{\mathrm{flow}}$.

##### Gesamtwärmedurchgangskoeffizient. {#gesamtwärmedurchgangskoeffizient.}

Der auf die äußere Fläche bezogene Gesamtwärmedurchgangskoeffizient ist


<a id="eq:ac_U"></a>

\[
\frac{1}{U} = \frac{D_e}{h_i D_i}
                + r_f \frac{D_e}{D_i}
                + \frac{D_e}{2k_t}\ln\frac{D_e}{D_i}
                + \frac{1}{h_e}\tag{168}
\]


Dabei ist $r_f$ (m$^2$ K W$^{-1}$) der Verschmutzungswiderstand der Rohrseite und $k_t$ (W m$^{-1}$ K$^{-1}$) die Wärmeleitfähigkeit der Rohrwand.

##### Äußere Oberfläche. {#äußere-oberfläche.}



<a id="eq:ac_area"></a>

\[
A = N_{\mathrm{tubes}}\,\pi D_e (L - 2D_e)\tag{169}
\]


##### $\varepsilon$-NTU-Methode (Modus 3). {#varepsilon-ntu-methode-modus-3.}

Wenn $UA$ vorgegeben ist, werden die Austrittstemperaturen aus der Anzahl der Übertragungseinheiten $NTU = UA / (W \cdot c_p)$ und dem dimensionslosen Temperaturänderungsparameter $P$ bestimmt:


<a id="eq:ac_ntu"></a>

\[
P = \frac{1 - \exp[(R-1)\,NTU]}{1 - R\exp[(R-1)\,NTU]}\tag{170}
\]


Dabei ist $R = W_c c_{p,c}/(W_h c_{p,h})$ das Verhältnis der Wärmekapazitätsströme. Die Austrittstemperaturen werden iterativ aktualisiert, bis die Wärmelast $Q$ konvergiert.

##### Modellparameter. {#modellparameter.}







| **Parameter** | **Symbol** | **Einheit** | **Standard** |
|:---|:---|:---|:---|
| Rohrinnendurchmesser | $D_i$ | mm | 50 |
| Rohraußendurchmesser | $D_e$ | mm | 60 |
| Rohrlänge | $L$ | m | 5 |
| Rohrteilung | $p_t$ | mm | 80 |
| Anzahl der Rohre je Mantel | $N_{\mathrm{tubes}}$ | — | 160 |
| Passagen je Mantel | $n_{\mathrm{pass}}$ | — | 1 |
| Verschmutzungswiderstand der Rohre | $r_f$ | m$^2$ K W$^{-1}$ | 0 |
| Rauheit der Rohrwand | $\varepsilon$ | mm | 0.045 |
| Wärmeleitfähigkeit der Rohre | $k_t$ | W m$^{-1}$ K$^{-1}$ | 70 |
| Eintrittstemperatur der Luft | $T_{c,\mathrm{in}}$ | K | 298.15 |
| Luftdruck | $P_c$ | Pa | 101 325 |
| Referenz-Luftvolumenstrom | $\dot{V}_{\mathrm{ref}}$ | m$^3$ s$^{-1}$ | 1 |
| Referenzdrehzahl des Ventilators | $N_{\mathrm{ref}}$ | rpm | 100 |
| Tatsächliche Drehzahl des Ventilators | $N_{\mathrm{actual}}$ | rpm | 100 |
| Druckverlust der heißen Seite | $\Delta P_h$ | Pa | 0 |



##### Ausgegebene Ergebnisse. {#ausgegebene-ergebnisse.}







| **Größe**                         | **Symbol**                 | **Einheit**  |
|:----------------------------------|:---------------------------|:-------------|
| Wärmelast                         | $Q$                      | kW           |
| Gesamt-UA                         | $UA$                     | W K$^{-1}$ |
| Austauschfläche                   | $A$                      | m$^2$      |
| LMTD                              | $\Delta T_{\mathrm{lm}}$ | K            |
| LMTD-Korrekturfaktor              | $F$                      | —            |
| Austrittstemperatur der Luft      | $T_{c,\mathrm{out}}$     | K            |
| Maximaler Wärmeaustausch          | $Q_{\max}$               | kW           |
| Wirkungsgrad des Wärmeübertragers | $Q/Q_{\max}$             | —            |



#### Fallfilmverdampfer {#sec:fffe}

##### Überblick. {#überblick.-1}

Der **Fallfilmverdampfer** (**Falling Film Evaporator**, FFE) bildet einen vertikalen Rohrbündelverdampfer ab, bei dem die Zulaufflüssigkeit am Kopf der Heizrohre verteilt wird und als dünner Film unter der Schwerkraft und im Gleichstrom mit dem Dampf nach unten strömt. Die Wärme, die von außen auf die Rohre übertragen wird, verdampft den Film teilweise; das entstehende Dampf-Flüssigkeits-Gemisch wird am Fuß des Heizraums getrennt. Es wird ein schrittweises Verfahren der Enthalpieintegration verwendet, sodass das Modell nicht von einer bestimmten Wärmeübergangskorrelation abhängt, sondern sich für Phasengleichgewicht und Enthalpieberechnungen auf das thermodynamische Stoffdatenpaket stützt.

##### Stromtopologie. {#stromtopologie.-1}







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Material Inlet | Eingang (Stoffstrom) | Flüssiger (oder teilweise dampfförmiger) Zulauf |
| Energy Inlet | Eingang (Energiestrom) | Heizleistung $Q$ (kW) |
| Vapour Outlet | Ausgang (Stoffstrom) | Verdampftes Dampfprodukt |
| Konzentrierte Flüssigkeit | Ausgang (Stoffstrom) | Verbleibendes Flüssigkeitskonzentrat |



##### Berechnungsmodi. {#berechnungsmodi.-1}

1.  **Austrittstemperatur**: Der Benutzer gibt die Austrittstemperatur $T_{\mathrm{out}}$ vor; das Modell integriert die Enthalpie in $N_{\mathrm{steps}}$ gleich großen Temperaturinkrementen und gibt die gesamte Wärmeleistung aus.

2.  **Dampfanteil am Austritt**: Der Benutzer gibt den Stoffmengenanteil des Dampfs am Austritt $\psi_{\mathrm{out}}$ vor; das Modell integriert in $N_{\mathrm{steps}}$ gleich großen Inkrementen des Dampfanteils.

3.  **Energiestrom**: Die Wärmeleistung wird direkt aus dem angeschlossenen Eintritts-Energiestrom gelesen; das Modell geht in Enthalpieinkrementen voran, bis die vorgegebene Wärmeleistung verbraucht ist.

##### Schrittweise Integration. {#schrittweise-integration.}

Der Verdampfungspfad wird in $N_{\mathrm{steps}}$ Intervalle unterteilt. Bei jedem Schritt $i$ wird der Strom bei den lokalen Bedingungen $(T_i, P_i)$ oder $(P_i, H_i)$ mit dem Stoffdatenpaket des Fließbilds geflasht. Die bei Schritt $i$ zugeführte Wärme ist


<a id="eq:ffe_dQ"></a>

\[
\delta Q_i = \dot{m}\,(h_i - h_{i-1})\tag{171}
\]


und die gesamte Wärmeleistung ist


<a id="eq:ffe_Q"></a>

\[
Q = \sum_{i=1}^{N_{\mathrm{steps}}} \delta Q_i
      = \dot{m}\,(h_{\mathrm{out}} - h_{\mathrm{in}})\tag{172}
\]


Der Druck nimmt linear entlang der Rohrlänge ab:


<a id="eq:ffe_P"></a>

\[
P_i = P_{\mathrm{in}} - \frac{\Delta P_{\mathrm{tube}}}{N_{\mathrm{steps}}}\,i\tag{173}
\]


##### Phasentrennung. {#phasentrennung.}

Nach der Integration wird der Austrittsstrom beim Dampf-Massenanteil $\psi_v$ am Austritt aufgeteilt:


<a id="eq:ffe_vapour"></a><a id="eq:ffe_liquid"></a>

\[
\begin{align}
    \dot{m}_{\mathrm{vapour}} &= \dot{m}\,\psi_v
    \tag{174}\\
    \dot{m}_{\mathrm{liquid}} &= \dot{m}\,(1 - \psi_v)
    \tag{175}
\end{align}
\]


##### Verdampfungsprofil. {#verdampfungsprofil.}

Bei jedem Integrationsschritt zeichnet das Modell ein Profilelement auf, das enthält: Temperatur, Druck, kumulierte zugeführte Wärme, Verdampfungsenthalpie ($\Delta h_{\mathrm{vap}} = h_{\mathrm{vapour}} - h_{\mathrm{liquid}}$) sowie die Phasenanteile von Dampf und Flüssigkeit, Dichten, Enthalpien, Wärmekapazitäten und Wärmeleitfähigkeiten. Dieses Profil kann exportiert oder für detaillierte Berechnungen zur Dimensionierung des Wärmeübertragers verwendet werden.

##### Modellparameter. {#modellparameter.-1}







| **Parameter** | **Symbol** | **Einheit** | **Standard** |
|:---|:---|:---|:---|
| Berechnungsmodus | — | — | Dampfanteil am Austritt |
| Austrittstemperatur | $T_{\mathrm{out}}$ | K | 300 |
| Dampfanteil am Austritt | $\psi_{\mathrm{out}}$ | — | 0.3 |
| Anzahl der Integrationsschritte | $N_{\mathrm{steps}}$ | — | 10 |
| Druckverlust im Rohr | $\Delta P_{\mathrm{tube}}$ | Pa | 0 |



#### Energiemischer {#sec:emixer}

##### Überblick. {#überblick.-2}

Der **Energiemischer** (**Energy Mixer**) summiert bis zu sechs Eintritts-Energieströme zu einem einzigen Austritts-Energiestrom auf. Die Berechnung ist eine einfache Energiebilanz ohne vom Benutzer einstellbare Parameter.

##### Stromtopologie. {#stromtopologie.-2}

Bis zu 6 Energieeingänge; 1 Energieausgang.

##### Bestimmende Gleichung. {#bestimmende-gleichung.}



<a id="eq:emix"></a>

\[
\dot{E}_{\mathrm{out}} = \sum_{i=1}^{N} \dot{E}_i\tag{176}
\]


Dabei ist $N \le 6$ die Anzahl der angeschlossenen Eintrittsströme und $\dot{E}_i$ (kW) der Energiestrom jedes Stroms.

#### Energiestromteiler {#sec:esplitter}

##### Überblick. {#überblick.-3}

Der **Energiestromteiler** (**Energy Splitter**) teilt einen Eintritts-Energiestrom auf bis zu drei Austritts-Energieströme auf.

##### Stromtopologie. {#stromtopologie.-3}

1 Energieeingang; 1–3 Energieausgänge.

##### Berechnungsmodi. {#berechnungsmodi.-2}

1.  **Aufteilungsverhältnisse**: Der Benutzer gibt die Anteile $r_1, r_2, r_3$ mit der Nebenbedingung $\sum r_i = 1$ vor. Jeder Ausgang erhält


<a id="eq:esplit_ratio"></a>

\[
\dot{E}_i = r_i\,\dot{E}_{\mathrm{in}}\tag{177}
\]


2.  **Vorgabe der Energieströme**: Der Benutzer gibt die Energieströme des ersten (und optional des zweiten) Austrittsstroms vor; der verbleibende Strom ergibt sich aus der Energiebilanz:


<a id="eq:esplit_spec"></a>

\[
\begin{align}
                  \dot{E}_1 &= \dot{E}_{1,\mathrm{spec}} \\
                  \dot{E}_2 &= \dot{E}_{2,\mathrm{spec}} \\
                  \dot{E}_3 &= \dot{E}_{\mathrm{in}}
                               - \dot{E}_{1,\mathrm{spec}}
                               - \dot{E}_{2,\mathrm{spec}}
                  \tag{178}
    \end{align}
\]


    Die vorgegebenen Werte dürfen den Energiestrom am Eintritt nicht überschreiten.

#### Energiestrom-Schalter {#sec:esswitch}

##### Überblick. {#überblick.-4}

Der **Energiestrom-Schalter** (**Energy Stream Switch**) leitet einen Eintritts-Energiestrom je nach dem Ergebnis eines benutzerdefinierten booleschen Ausdrucks zu einem von zwei Ausgängen.

##### Stromtopologie. {#stromtopologie.-4}

1 Energieeingang; 2 Energieausgänge.

##### Weiterleitungslogik. {#weiterleitungslogik.}

Der Benutzer gibt eine Zeichenkette mit einem Ausdruck vor, der zur Laufzeit ausgewertet wird. Die verfügbare Variable ist:







| **Variable** | **Bedeutung**            | **Einheit** |
|:-------------|:-------------------------|:------------|
| `HF`         | Energiestrom am Eintritt | kW          |



Die Weiterleitungsregel lautet:


<a id="eq:esswitch"></a>

\[
\dot{E}_{\mathrm{out\,1}} = \begin{cases}
        \dot{E}_{\mathrm{in}} & \text{if expression is TRUE} \\
        0 & \text{otherwise}
    \end{cases}
    \quad
    \dot{E}_{\mathrm{out\,2}} = \dot{E}_{\mathrm{in}} - \dot{E}_{\mathrm{out\,1}}\tag{179}
\]


Im Ausdruck werden die üblichen arithmetischen und Vergleichsoperatoren (`+`, `-`, `*`, `/`, `>`, `<`, `=`, `AND`, `OR`, `NOT`) sowie alle Funktionen aus `System.Math` unterstützt.

#### Stoffstrom-Schalter {#sec:msswitch}

##### Überblick. {#überblick.-5}

Der **Stoffstrom-Schalter** (**Material Stream Switch**) leitet einen Eintritts-Stoffstrom zu einem von zwei Austritts-Stoffströmen, und zwar anhand eines benutzerdefinierten booleschen Ausdrucks, der gegen die Eigenschaften des Eintrittsstroms ausgewertet wird.

##### Stromtopologie. {#stromtopologie.-5}

1 Stoffeingang; 2 Stoffausgänge.

##### Verfügbare Variablen. {#verfügbare-variablen.}







| **Variable** | **Bedeutung**                      | **SI-Einheit**     |
|:-------------|:-----------------------------------|:-------------------|
| `T`          | Temperatur                         | K                  |
| `P`          | Druck                              | Pa                 |
| `W`          | Massenstrom                        | kg s$^{-1}$      |
| `M`          | Molenstrom                         | mol s$^{-1}$     |
| `Q`          | Volumenstrom                       | m$^3$ s$^{-1}$ |
| `VF`         | Stoffmengenanteil der Dampfphase   | —                  |
| `LF`         | Stoffmengenanteil der Flüssigphase | —                  |
| `SF`         | Stoffmengenanteil der festen Phase | —                  |



##### Weiterleitungslogik. {#weiterleitungslogik.-1}



<a id="eq:msswitch"></a>

\[
\text{Outlet 1} \leftarrow \begin{cases}
        \text{inlet stream} & \text{if expression is TRUE} \\
        \text{zero flow}    & \text{otherwise}
    \end{cases}
    \quad
    \text{Outlet 2} \leftarrow \begin{cases}
        \text{zero flow}    & \text{if expression is TRUE} \\
        \text{inlet stream} & \text{otherwise}
    \end{cases}\tag{180}
\]


Alle Stromeigenschaften (Zusammensetzung, Temperatur, Druck, Enthalpie) werden auf den aktiven Ausgang kopiert. Dem inaktiven Ausgang wird ein Massenstrom von null mit derselben Zusammensetzung und denselben Bedingungen wie am Eintritt zugewiesen.

##### Beispielausdrücke. {#beispielausdrücke.}

- `T > 373.15`: Weiterleitung zu Ausgang 1, wenn die Temperatur 100 $^\circ$C überschreitet.

- `VF > 0.5 AND P < 500000`: Weiterleitung zu Ausgang 1, wenn der Strom überwiegend dampfförmig ist und der Druck unter 5 bar liegt.

- `W > 1.0`: Weiterleitung zu Ausgang 1, wenn der Massenstrom 1 kg s$^{-1}$ überschreitet.

#### Stoffstrom-Zuordner {#sec:msmapper}

##### Überblick. {#überblick.-6}

Der **Stoffstrom-Zuordner** (**Material Stream Mapper**) kopiert einen Eintritts-Stoffstrom auf einen Austrittsstrom und überschreibt optional ausgewählte Eigenschaften und die Durchsätze einzelner Komponenten. Er ist besonders nützlich für:

- das Verbinden von Strömen, die unterschiedliche Komponentenlisten verwenden (Zuordnung von Komponenten);

- das Erzwingen einer bestimmten Temperatur, eines Drucks, Durchsatzes oder einer Flash-Spezifikation stromabwärts, ohne den vorgelagerten Strom zu ändern;

- das Skalieren einzelner Komponentenmengen um einen festen Anteil oder einen absoluten Wert.

##### Stromtopologie. {#stromtopologie.-6}

1 Stoffeingang (Quellstrom); 1 Stoffausgang (Zielstrom).

##### Berechnungsablauf. {#berechnungsablauf.}

1.  Kopieren Sie alle Eigenschaften vom Eintritt auf den Austritt: $\text{outlet} \leftarrow \text{inlet}$.

2.  Wenden Sie die optionalen Überschreibungen der Eigenschaften in der folgenden Reihenfolge an:

    1.  Flash-Spezifikation (T-P, P-H usw.)

    2.  Überschreiben der Temperatur: $T_{\mathrm{out}} = T_{\mathrm{spec}}$

    3.  Überschreiben des Drucks: $P_{\mathrm{out}} = P_{\mathrm{spec}}$

    4.  Überschreiben des Gesamtdurchsatzes (Masse, Mol oder Volumen)

3.  Wenden Sie die Überschreibungen der Mengen je Komponente für jede Komponente $c$ an:


<a id="eq:msmap_comp"></a>

\[
\dot{m}_c^{\mathrm{out}} = \begin{cases}
                      \dot{m}_{c,\mathrm{spec}}  & \text{(Mass Flow mode)} \\
                      \dot{n}_{c,\mathrm{spec}} M_c & \text{(Molar Flow mode)} \\
                      \dot{m}_c^{\mathrm{in}} \times v_c/100 &
                                  \text{(Percentage of Source mode)}
                  \end{cases}\tag{181}
\]


    Dabei ist $v_c$ der vom Benutzer vorgegebene Prozentsatz und $M_c$ die molare Masse der Komponente $c$.

4.  Wenden Sie die Zuordnungen der Komponenten an: Übertragen Sie den Massenstrom der Komponente $c_1$ auf die Komponente $c_2$ und setzen Sie $c_1$ auf null:


<a id="eq:msmap_remap"></a>

\[
\dot{m}_{c_2}^{\mathrm{out}} \mathrel{+}=
                      \dot{m}_{c_1}^{\mathrm{in}},
                  \qquad
                  \dot{m}_{c_1}^{\mathrm{out}} = 0\tag{182}
\]


Nachdem alle Überschreibungen angewendet sind, wird der Austrittsstrom für die Neuberechnung markiert, damit das thermodynamische Stoffdatenpaket den Gleichgewichtszustand konsistent aktualisiert.

##### Optionen zum Überschreiben. {#optionen-zum-überschreiben.}







| **Überschreibung** | **Beschreibung** |
|:---|:---|
| Flash-Spezifikation | Ändert den Flash-Typ (z. B. T-P, P-H, P-VF) |
| Temperatur | Legt die Austrittstemperatur auf einen vorgegebenen Wert fest |
| Druck | Legt den Austrittsdruck auf einen vorgegebenen Wert fest |
| Durchsatz | Legt den gesamten Massen-, Mol- oder Volumenstrom fest |
| Komponentenmenge | Legt den Massenstrom, den Molenstrom oder den Prozentsatz des Eintrittsstroms je Komponente fest |
| Komponentenzuordnung | Benennt eine Komponente durch Übertragen des Massenstroms um bzw. ordnet sie neu zu |



#### Editor für thermodynamische Eigenschaften {#sec:thermopropedit}

##### Überblick. {#überblick.-7}

Der **Editor für thermodynamische Eigenschaften** (**Thermo Property Editor**) ist ein Durchgangsblock, der eine grafische Oberfläche zum Anzeigen und Ändern der Parameter des thermodynamischen Stoffdatenpakets (binäre Wechselwirkungskoeffizienten, Parameter der Zustandsgleichung, Parameter der Aktivitätsmodelle usw.) bereitstellt, die einem Stoffstrom im Fließbild zugeordnet sind.

##### Stromtopologie. {#stromtopologie.-7}

1 Stoffeingang; 1 Stoffausgang.

##### Berechnung. {#berechnung.}

Der Austrittsstrom ist eine direkte Kopie des Eintrittsstroms ($\text{outlet} \leftarrow \text{inlet}$); es findet keine Stoffumwandlung statt. Der einzige Zweck des Blocks ist es, die Einstellungen des Stoffdatenpakets für die interaktive Bearbeitung bereitzustellen, ohne dass der Benutzer zum globalen Editor des Stoffdatenpakets wechseln muss.

##### Typische Anwendungsfälle. {#typische-anwendungsfälle.}

- Anpassen der binären Wechselwirkungsparameter ($k_{ij}$) für einen bestimmten Teil des Fließbilds, ohne das globale Stoffdatenpaket zu verändern.

- Prüfen der Reinstoffparameter (kritische Eigenschaften, azentrischer Faktor usw.) für Komponenten in einem bestimmten Strom.

- Vergleichen der Vorhersagen des Stoffdatenpakets mit experimentellen Daten an einer geeigneten Stelle im Fließbild.

#### Annahmen und Einschränkungen (zusätzliche Grundoperationen)

1.  **Air Cooler 2, Annahme reiner Luft**: Das Fluid der kalten Seite wird als zu 100 % aus Luft bestehend behandelt, und zwar mit dem Stoffdatenpaket Raoult. Feuchte Luft oder andere Kühlmedien werden nicht unterstützt.

2.  **Air Cooler 2, kein Rippenmodell**: Das aktuelle Modell berechnet die äußere Oberfläche des glatten Rohrs (Gl. [169](#eq:ac_area)) und berücksichtigt keine erweiterten Oberflächen (Rippen). Benutzer mit berippten Rohren sollten eine äquivalente Korrektur für den Rippenwirkungsgrad extern auf $A$ anwenden.

3.  **Air Cooler 2, Korrektur für Kreuzstrom**: Der Korrekturfaktor $F$ ist für eine Anordnung mit einem Mantel und zwei Rohrpassagen abgeleitet. Andere Konfigurationen erfordern eine manuelle Anpassung von $F$.

4.  **Fallfilmverdampfer, kein Modell für die Wandtemperatur**: Die Wärmestromdichte ist gleichmäßig über die Rohrlänge verteilt (linearer Druckverlust); lokales Austrocknen oder Effekte der Keimbildung werden nicht erfasst.

5.  **Fallfilmverdampfer, Gleichgewichts-Flash bei jedem Schritt**: Das Modell nimmt bei jedem Integrationsschritt thermodynamisches Gleichgewicht an, was der Annahme einer unendlich langen Verweilzeit entspricht. Einschränkungen durch den Stofftransport werden nicht modelliert.

6.  **Stromschalter, sofortige Auswertung**: Der boolesche Ausdruck wird bei jeder Iteration des Lösers einmal mit den aktuellen Stromeigenschaften ausgewertet. Es ist keine Hysterese- oder Totbandlogik eingebaut; Benutzer, die eine Hysterese benötigen, müssen sie über ein benutzerdefiniertes Python-Skript umsetzen.

7.  **Stoffstrom-Zuordner, keine Energiebilanz**: Das Überschreiben der Eigenschaften (Temperatur, Druck, Durchsatz) wird direkt angewendet, ohne dass eine gesamte Energie- oder Massenbilanz um den Block geprüft wird. Der Benutzer ist dafür verantwortlich, dass die überschriebenen Werte physikalisch konsistent sind.

8.  **Premium-Voraussetzung**: Alle zusätzlichen Grundoperationen erfordern ein aktives DWSIM-Premium-Supporter-Abonnement.

#### Polymerisationsreaktor für radikalische Polymerisation

##### Überblick {#überblick-18}

Der **Polymerisationsreaktor** (**Polymerization Reactor**) bildet eine homogene, isotherme radikalische Polymerisation von einem oder zwei Monomeren ab. Er löst die stationären oder transienten Populationsbilanzen mit der *Momentenmethode* und gibt den Monomerumsatz, die zahlen- und gewichtsgemittelten molaren Massen ($M_n$, $M_w$), den Polydispersitätsindex (PDI) und, bei zwei Monomeren, die Zusammensetzung des Copolymers aus. Ein einzelner Behälter kann auf vier Arten betrieben werden:

- **Kontinuierlicher Rührkessel (CSTR)**: Ein ideal durchmischter Reaktor, der im stationären Zustand gelöst wird; die Zusammensetzung ist auf den Zustand am Austritt festgelegt.

- **Pfropfenströmung / Batch (PFR)**: Die Bilanzen werden über die Verweilzeit integriert; die Zusammensetzung driftet, während sich das reaktivere Monomer erschöpft.

- **Semibatch**: Eine Anfangsladung plus ein dosierter Zulauf; wenn das reaktive Monomer zugeführt wird, bleibt die Zusammensetzung des Copolymers konstant.

- **Dynamischer Modus**: Der Reaktor wird vom dynamischen Integrator von DWSIM als gut durchmischter Holdup betrieben und liefert die transienten Verläufe von Umsatz und molarer Masse.

Das kinetische Modell folgt dem üblichen Schema der radikalischen Polymerisation : Zerfall des Initiators, Wachstum, Abbruch durch Kombination und durch Disproportionierung sowie Kettenübertragung auf das Monomer und auf ein Lösungsmittel oder einen Kettenüberträger. Für zwei Monomere wird das *Endgruppenmodell* (*terminal model*) verwendet, wobei die Mittelwerte der molaren Masse mit der Methode der pseudokinetischen Geschwindigkeitskonstanten bestimmt werden. Der Effekt der Autoakzeleration (Gel-Effekt) steht als optionale umsatzabhängige Verringerung der Geschwindigkeitskonstanten zur Verfügung.

##### Topologie der Ströme







| **Anschluss** | **Richtung** | **Beschreibung** |
|:---|:---|:---|
| Feed | Eingang (Stoffstrom) | Monomer(e), Initiator, optional Lösungsmittel / CTA |
| Product | Ausgang (Stoffstrom) | Nicht umgesetzter Zulauf plus das Polymer |
| Energy | Eingang (Energiestrom) | Wärmeleistung (Modi isotherm / Austrittstemperatur) |



Das Monomer, der Initiator, das optionale Lösungsmittel und das Polymerprodukt werden über konfigurierbare Komponentennamen identifiziert. Das Polymerprodukt ist eine nichtflüchtige Pseudokomponente, die bereits im Fließbild vorhanden ist (zum Beispiel ein PC-SAFT-Polymer); ihre molare Masse wird auf den berechneten Wert $M_n$ gesetzt. Die Wärmekapazitätskorrelationen einer Pseudokomponente sind je kmol bei ihrer molaren Masse hinterlegt, sodass der Reaktor sie mit demselben Faktor wie die molare Masse skaliert: Die spezifische Wärmekapazität des Polymers und damit seine spezifische Enthalpie bleibt die seiner chemischen Zusammensetzung, unabhängig von der Kettenlänge. Wenn Sie ein zweites Monomer festlegen, schaltet der Reaktor auf das Modell der binären Copolymerisation um.

##### Kinetisches Schema {#sec:poly_kinetics}

Jede Geschwindigkeitskonstante hat die Arrhenius-Form $k = A\,\exp(-E/RT)$, mit dem präexponentiellen Faktor $A$ in s$^{-1}$ (Initiator) oder L mol$^{-1}$ s$^{-1}$ (bimolekular) und der Aktivierungsenergie $E$ in J mol$^{-1}$. Für ein einzelnes Monomer lauten die Elementarschritte



<a id="eq:poly_init"></a><a id="eq:poly_prop"></a><a id="eq:poly_term"></a><a id="eq:poly_transfer"></a>

\[
\begin{align}
    \text{Initiation:}    &\quad \ce{I ->[k_d] 2R^{.}}, \qquad
                                  \ce{R^{.} + M ->[k_i] P_1^{.}} \tag{183}\\
    \text{Propagation:}   &\quad \ce{P_n^{.} + M ->[k_p] P_{n+1}^{.}} \tag{184}\\
    \text{Termination:}   &\quad \ce{P_n^{.} + P_m^{.} ->[k_{tc}] D_{n+m}}, \quad
                                  \ce{P_n^{.} + P_m^{.} ->[k_{td}] D_n + D_m} \tag{185}\\
    \text{Transfer:}      &\quad \ce{P_n^{.} + M ->[k_{trM}] D_n + P_1^{.}}, \quad
                                  \ce{P_n^{.} + S ->[k_{trS}] D_n + P_1^{.}} \tag{186}
\end{align}
\]


Dabei ist $I$ der Initiator, $M$ das Monomer, $S$ das Lösungsmittel oder der Kettenüberträger, $P_n^{.}$ ein lebendes Radikal der Länge $n$ und $D_n$ eine tote Kette. Die gesamte Abbruchkonstante ist $k_t = k_{tc} + k_{td}$.

###### Radikalpopulation

Die Konzentration der lebenden Radikale ergibt sich aus der Annahme des quasistationären Zustands (die Lebensdauer der Radikale ist viel kürzer als die Zeit im Reaktor), woraus das klassische Ergebnis folgt:


<a id="eq:poly_mu0"></a>

\[
\mu_0 = \sqrt{\frac{f\,k_d\,[I]}{k_t}}\tag{187}
\]


Dabei ist $f$ die Effizienz des Initiators und $\mu_0$ die gesamte Konzentration der lebenden Radikale (das nullte Moment der lebenden Ketten).

##### Stationärer CSTR {#sec:poly_cstr}

In einem ideal durchmischten Reaktor mit dem Volumen $V$, der mit dem Volumenstrom $Q$ beschickt wird, ist die Verweilzeit $\theta = V/Q$. Der Initiator zerfällt nach erster Ordnung, sodass sich sein Austritt in geschlossener Form ergibt,


<a id="eq:poly_initiator"></a>

\[
[I] = \frac{[I]_{\mathrm{in}}}{1 + k_d\,\theta}\tag{188}
\]


und das Monomer, das durch Wachstum und Übertragung auf das Monomer verbraucht wird, folgt


<a id="eq:poly_monomer"></a>

\[
[M] = \frac{[M]_{\mathrm{in}}}{1 + \theta\,(k_p + k_{trM})\,\mu_0},
    \qquad
    X = 1 - \frac{[M]}{[M]_{\mathrm{in}}},
    \qquad
    R_p = k_p\,\mu_0\,[M]\tag{189}
\]


Dabei ist $X$ der Umsatz und $R_p$ die Polymerisationsgeschwindigkeit.

###### Momentenmethode

Mit dem Abschluss der wahrscheinlichsten Verteilung (exakt im Grenzfall langer Ketten) werden die lebenden Momente durch die Wachstumswahrscheinlichkeit festgelegt:


<a id="eq:poly_alpha"></a>

\[
\alpha = \frac{k_p\,[M]}{k_p\,[M] + \Psi},
    \qquad
    \Psi = k_t\,\mu_0 + k_{trM}\,[M] + k_{trS}\,[S]\tag{190}
\]


Dabei ist $\Psi$ die gesamte Geschwindigkeit des Kettenabbruchs. Die ersten beiden lebenden Momente sind


<a id="eq:poly_livemoments"></a>

\[
\mu_1 = \frac{\mu_0}{1-\alpha},
    \qquad
    \mu_2 = \frac{\mu_0\,(1+\alpha)}{(1-\alpha)^2}\tag{191}
\]


Die toten Ketten entstehen durch Abbruch und Übertragung. Wenn man die Übertragungsgeschwindigkeit als $\tau = k_{trM}\,[M] + k_{trS}\,[S]$ schreibt, lauten die Quellterme der Momente


<a id="eq:poly_G0"></a><a id="eq:poly_G1"></a><a id="eq:poly_G2"></a>

\[
\begin{align}
    G_0 &= \tau\,\mu_0 + \left(k_{td} + \tfrac{1}{2}k_{tc}\right)\mu_0^2
    \tag{192}\\
    G_1 &= \tau\,\mu_1 + k_t\,\mu_0\,\mu_1
    \tag{193}\\
    G_2 &= \tau\,\mu_2 + k_t\,\mu_0\,\mu_2 + k_{tc}\,\mu_1^2
    \tag{194}
\end{align}
\]


Der Faktor $\tfrac{1}{2}k_{tc}$ in $G_0$ zählt eine tote Kette je Kombinationsereignis, während der Term $k_{tc}\,\mu_1^2$ in $G_2$ die Faltung zweier sich kombinierender Ketten ist. In einem CSTR werden die toten Ketten nur erzeugt und ausgetragen, sodass jedes tote Moment explizit vorliegt,


<a id="eq:poly_deadmoments"></a>

\[
\lambda_k = \theta\,G_k\tag{195}
\]


und die Mittelwerte der molaren Masse unmittelbar folgen:


<a id="eq:poly_mnmw"></a>

\[
M_n = M_0\,\frac{\lambda_1}{\lambda_0},
    \qquad
    M_w = M_0\,\frac{\lambda_2}{\lambda_1},
    \qquad
    \mathrm{PDI} = \frac{\lambda_0\,\lambda_2}{\lambda_1^2}\tag{196}
\]


Dabei ist $M_0$ die molare Masse des Monomers. Im Grenzfall langer Ketten erreicht die Polydispersität die theoretischen Werte von $3/2$ bei Abbruch ausschließlich durch Kombination und von $2$ bei Abbruch ausschließlich durch Disproportionierung ; die Kettenübertragung verbreitert sie in Richtung $2$.

##### Binäre Copolymerisation (Endgruppenmodell) {#sec:poly_copolymer}

Bei einem zweiten Monomer verwendet der Reaktor das Endgruppenmodell, bei dem die Reaktivität einer wachsenden Kette nur von der endständigen Einheit abhängt. Das Wachstum wird durch die beiden Konstanten $k_{p,11}$, $k_{p,22}$ des Homowachstums und die beiden Copolymerisationsparameter beschrieben:


<a id="eq:poly_ratios"></a>

\[
r_1 = \frac{k_{p,11}}{k_{p,12}},
    \qquad
    r_2 = \frac{k_{p,22}}{k_{p,21}}\tag{197}
\]


Der Anteil der Radikale, die mit Monomer 1 enden, ergibt sich aus dem stationären Zustand der Radikaltypen,


<a id="eq:poly_phi"></a>

\[
\phi_1 = \frac{k_{p,21}\,[M_1]}{k_{p,21}\,[M_1] + k_{p,12}\,[M_2]}\tag{198}
\]


und die momentane Zusammensetzung des Copolymers ist die Mayo-Lewis-Gleichung


<a id="eq:poly_mayolewis"></a>

\[
F_1 = \frac{r_1 f_1^2 + f_1 f_2}
               {r_1 f_1^2 + 2 f_1 f_2 + r_2 f_2^2}\tag{199}
\]


Dabei ist $f_i = [M_i]/([M_1]+[M_2])$ der Stoffmengenanteil des Monomers und $F_1$ der Stoffmengenanteil von Monomer 1 im gebildeten Copolymer. Der Reaktor bestimmt $F_1$ direkt aus den Verbrauchsgeschwindigkeiten der Monomere, sodass es per Konstruktion mit Gl. [199](#eq:poly_mayolewis) identisch ist.

###### Molare Masse nach der pseudokinetischen Methode

Die Mittelwerte der molaren Masse werden bestimmt, indem die Copolymerisation wie eine Homopolymerisation mit pseudokinetischen (nach dem Radikalanteil gemittelten) Geschwindigkeitskonstanten behandelt wird. Die pseudokinetische Wachstumskonstante ist $\bar{k}_p = R_p/(\mu_0\,[M])$ mit $[M] = [M_1]+[M_2]$, die mittlere Konstante der Kettenübertragung auf das Monomer ist $\bar{k}_{trM} = \phi_1 k_{trM,1} + \phi_2 k_{trM,2}$, und die mittlere Masse der Wiederholeinheit ist


<a id="eq:poly_mbar"></a>

\[
\bar{M} = F_1\,M_{0,1} + (1 - F_1)\,M_{0,2}\tag{200}
\]


Die Gleichungen [190](#eq:poly_alpha)–[196](#eq:poly_mnmw) gelten dann mit $k_p \to \bar{k}_p$, $M_0 \to \bar{M}$ und den Übertragungstermen, die aus den gemittelten Konstanten gebildet werden. Die Copolymerisationsparameter werden durch Kettenübertragung und durch den Gel-Effekt nicht verändert, sodass Zusammensetzung und molare Masse entkoppelt sind: Die Zusammensetzung folgt immer Gl. [199](#eq:poly_mayolewis), während die Übertragung und der Gel-Effekt nur auf die Kettenlänge wirken.

##### Gel-Effekt (Trommsdorff) {#sec:poly_gel}

Bei hohem Umsatz wird das Medium zähflüssiger, und der Kettenabbruch wird diffusionskontrolliert, was zur Autoakzeleration führt . Dies wird durch einen multiplikativen Faktor $g(X) \in (0,1]$ auf die Abbruchkonstante und optional auf die Wachstumskonstante nahe der Verglasung (den Glaseffekt) dargestellt, und zwar in der empirischen Form eines Exponentialpolynoms


<a id="eq:poly_gel"></a>

\[
g(X) = \exp\!\left[-\left(c_1 X + c_2 X^2 + c_3 X^3\right)\right]\tag{201}
\]


sodass $k_t(X) = k_{t,0}\,g_t(X)$ und $k_p(X) = k_{p,0}\,g_p(X)$ gelten. Weil die Faktoren vom Umsatz abhängen, der seinerseits von ihnen abhängt, werden sie durch eine Fixpunktiteration um die Reaktorbilanzen gelöst; wenn das Modell im Standard deaktiviert ist ($g \equiv 1$), bleibt die Kinetik unverändert. Ein niedrigeres $k_t$ erhöht sowohl den Umsatz als auch die molare Masse und bildet damit die beobachtete Autoakzeleration nach.

##### Betrieb als Rohrreaktor und Batch {#sec:poly_pfr}

Ein Rohrreaktor (gleichbedeutend mit einem Batch-Reaktor, wobei die Verweilzeit als Reaktionszeit gelesen wird) ist in Strömungsrichtung nicht ideal durchmischt, sodass die Zusammensetzung *driftet*, während sich der Umsatz aufbaut. Die Bilanzen für Monomer, Initiator, Moment der toten Ketten und eingebautes Monomer werden über die Verweilzeit mit einem Runge-Kutta-Verfahren vierter Ordnung integriert, wobei die momentane Kinetik aus den Abschnitten [Stationärer CSTR](#sec:poly_cstr) und [Binäre Copolymerisation (Endgruppenmodell)](#sec:poly_copolymer) punktweise ausgewertet wird. Der Reaktor gibt sowohl die *momentane* Zusammensetzung (den Wert nach Mayo-Lewis beim lokalen Monomerverhältnis, das sich entlang des Reaktors ändert) als auch die *kumulative* Zusammensetzung (den Mittelwert über das gesamte gebildete Polymer) aus,


<a id="eq:poly_cumcomp"></a>

\[
F_1^{\mathrm{cum}} = \frac{\Psi_1}{\Psi_1 + \Psi_2}\tag{202}
\]


Dabei ist $\Psi_i$ die gesamte Stoffmenge von Monomer $i$, die in Ketten eingebaut wurde. Bei einem nichtazeotropen Zulauf laufen die beiden auseinander, während sich das reaktivere Monomer erschöpft; bei der azeotropen Zusammensetzung ($F_1 = f_1$) gibt es keine Drift. Die kumulative Polydispersität wird breiter als die momentane Grenze von $3/2$ bei Kombination, weil der Batch Ketten ansammelt, die unter wechselnden Bedingungen gebildet wurden.

##### Semibatch-Betrieb und Regelung der Zusammensetzung {#sec:poly_semibatch}

In einem Semibatch-Reaktor wächst der Holdup, während Zulauf zugegeben wird, sodass die Bilanzen für Gesamtmengen (Stoffmengen, Volumen) statt für Konzentrationen aufgestellt und in der Zeit integriert werden. Die Zulaufstrategie besteht aus einer Anfangsladung plus konstanten molaren und volumetrischen Zulaufströmen über ein Zulauffenster. Wenn das reaktivere Monomer während des Laufs zudosiert wird, bleiben das Monomerverhältnis im Reaktor und damit die momentane Zusammensetzung des Copolymers ungefähr konstant. Das ist der industrielle Weg zu einem einheitlichen Copolymer. Im Grenzfall des Monomer-*Mangels* (ein hoher Radikalstrom und ein langsamer Zulauf) reagieren die Monomere so schnell, wie sie zugeführt werden, sodass die Zusammensetzung des Copolymers der Zusammensetzung des *Zulaufs* entspricht und nicht dem Wert nach Mayo-Lewis für dieses Verhältnis, und die Drift wird unterdrückt.

##### Dynamischer Modus {#sec:poly_dynamic}

Wenn das Fließbild im dynamischen Modus gelöst wird, lässt der Integrator von DWSIM den Reaktor als gut durchmischten Holdup voranschreiten: Bei jedem Integrationsschritt wird der Zulauf zum Holdup addiert, die Reaktion über den Schritt integriert, und Umsatz, Mittelwerte der molaren Masse und Zusammensetzung werden aus dem aufgelaufenen Zustand aktualisiert. Wenn Sie den Behälter beladen und danach den Zulauf abstellen, ergibt sich der Verlauf eines Batch-Betriebs; wenn Sie den Zulauf zudosieren, ergibt sich der Verlauf eines Semibatch-Betriebs. Der Schritt wird intern unterintegriert, sodass ein grober Integrationsschritt genau bleibt. Der Betrieb ist isotherm.

##### Energiebilanz {#sec:poly_energy}

Die bei der Polymerisation freigesetzte Wärme ist proportional zum umgesetzten Monomer,


<a id="eq:poly_qgen"></a>

\[
\dot{Q}_{\mathrm{gen}} = \dot{n}_{\mathrm{conv}}\,(-\Delta H_p)\tag{203}
\]


Dabei ist $\dot{n}_{\mathrm{conv}}$ der molare Strom des Monomers, das in Ketten eingebaut wird (beide Monomere im Copolymer-Modus), und $\Delta H_p < 0$ die Polymerisationsenthalpie je Mol Monomer. Im isothermen Betrieb oder im Betrieb mit vorgegebener Austrittstemperatur hält die Wärmeleistung den Reaktor auf der eingestellten Temperatur, $\dot{Q} = \dot{m}\,c_p\,(T_r - T_{\mathrm{in}}) - \dot{Q}_{\mathrm{gen}}$ (negativ, wenn Wärme abgeführt wird, was bei einer exothermen Polymerisation der übliche Fall ist). Im adiabaten Betrieb wird keine Wärme abgeführt, und der Temperaturanstieg und der Umsatz sind über Gl. [203](#eq:poly_qgen) und die Arrhenius-Konstanten gekoppelt; sie werden gemeinsam bis zu einem Fixpunkt gelöst.

###### Massenbilanz

Das gebildete Polymer trägt die Masse des umgesetzten Monomers, genommen bei der molaren Masse der Monomerkomponente, plus die Masse des verbrauchten Initiators, dessen Fragmente zu Endgruppen der Ketten werden. Polymer, das schon im Zulauf vorhanden ist, behält seine Masse und verlässt den Reaktor als Stoffmenge derselben Komponente mit dem neuen $M_n$. Der Massenstrom des Produkts ist daher gleich dem Massenstrom des Zulaufs, und das nicht umgesetzte Monomer im Produkt entspricht dem ausgegebenen Umsatz.

##### Ausgabe der Molmassenverteilung {#sec:poly_mwd}

Standardmäßig verlässt das Polymer den Reaktor als eine einzige zusammengefasste Komponente, deren molare Masse auf $M_n$ gesetzt wird. Optional gibt der Reaktor eine echte Molmassenverteilung aus: Die Schulz-Zimm-Verteilung oder die logarithmische Normalverteilung, die das berechnete $M_n$ und $M_w$ reproduziert, wird in eine Menge von Pseudokomponenten-Schnitten diskretisiert, die die Parameter des Basispolymers teilen, und die umgesetzte Masse wird so auf die Schnitte verteilt, dass sowohl die Gesamtmasse als auch die zahlengemittelte molare Masse erhalten bleiben. Mit einer Menge nichtflüchtiger Schnitte kann das nachgeschaltete Stoffdatenpaket die Entgasung auflösen (Austreiben von Restmonomer, während das Polymer in der Flüssigkeit bleibt). Jeder Schnitt ist ein Klon des Basispolymers bei seiner eigenen molaren Masse, wobei seine Wärmekapazitätskorrelationen auf dieselbe Weise skaliert werden, sodass alle Schnitte die spezifische Wärmekapazität des Basispolymers teilen.

##### Modellparameter {#sec:poly_parameters}

###### Konfiguration







| **Parameter**            | **Symbol**     | **SI-Einheit** |
|:-------------------------|:---------------|:---------------|
| Reaktorvolumen           | $V$          | m$^3$        |
| Betriebstemperatur       | $T_r$        | K              |
| Polymerisationsenthalpie | $\Delta H_p$ | J mol$^{-1}$ |
| Effizienz des Initiators | $f$          | –              |



###### Geschwindigkeitskonstanten nach Arrhenius

Jede Konstante wird als präexponentieller Faktor $A$ und Aktivierungsenergie $E$ eingegeben: Zerfall des Initiators ($k_d$), Wachstum ($k_p$), Abbruch durch Kombination ($k_{tc}$) und durch Disproportionierung ($k_{td}$), Übertragung auf das Monomer ($k_{trM}$) und Übertragung auf das Lösungsmittel ($k_{trS}$). Im Copolymer-Modus kommen für das zweite Monomer seine Wachstumskonstante $k_{p,22}$, seine Konstante der Übertragung auf das Monomer, seine molare Masse und die beiden Copolymerisationsparameter $r_1$, $r_2$ hinzu. Eine Voreinstellung Styrol/AIBN (Homopolymer) und eine Voreinstellung Styrol/Methylmethacrylat (Copolymer) sind als Ausgangspunkte vorhanden und sollten durch Daten für das jeweilige System ersetzt werden.

###### Gel-Effekt und Verteilung

Das Gel-Modell ist standardmäßig ausgeschaltet. Wenn es aktiviert ist, werden die Koeffizienten des Abbruchs $c_1$, $c_2$, $c_3$ (und optional die des Wachstums) aus Gl. [201](#eq:poly_gel) vom Benutzer vorgegeben. Die Ausgabe der Verteilung wird durch die Anzahl der Schnitte und die Form der Verteilung gesteuert.

##### Annahmen und Einschränkungen

1.  **Homogenes, isothermes Medium**: Der Reaktorinhalt ist eine einzige gut durchmischte Phase (CSTR, Semibatch, dynamisch) oder ein Pfropfenstrom (PFR) bei einheitlicher Temperatur. Emulsions-, Suspensions- und Fällungspolymerisationen werden nicht abgebildet.

2.  **Radikale im quasistationären Zustand**: Die Population der lebenden Radikale folgt Gl. [187](#eq:poly_mu0); die Lebensdauer der Radikale wird als viel kürzer als die Reaktor- oder Schrittzeit angenommen.

3.  **Abschluss für lange Ketten / wahrscheinlichste Verteilung**: Die Momente der lebenden Radikale werden mit der wahrscheinlichsten Verteilung geschlossen, die im Grenzfall langer Ketten exakt ist.

4.  **Endgruppenmodell der Copolymerisation**: Die Reaktivität hängt nur von der endständigen Einheit ab; Effekte der vorletzten Einheit sind nicht enthalten. Die molare Masse verwendet die pseudokinetische Mittelung, und die Übertragung auf das Monomer wird als unabhängig davon angenommen, welches Monomer abstrahiert wird.

5.  **Konstante Dichte**: Der Volumenstrom (und im Semibatch-Betrieb das Volumen des Holdups) ist im Zulauf additiv; eine Volumenänderung bei der Reaktion wird vernachlässigt.

6.  **Empirischer Gel-Effekt**: Die Gel- und Glasfaktoren sind eine empirische Korrelation im Umsatz (Gl. [201](#eq:poly_gel)); die Koeffizienten sind systemspezifisch und müssen an Daten angepasst werden.

##### Numerisches Lösungsverfahren

1.  Lesen Sie die Zulaufbedingungen und die Molenströme von Monomer, Initiator und optionalem Lösungsmittel ein; bilden Sie die Konzentrationen am Eintritt und die Verweilzeit $\theta = V/Q$.

2.  Bestimmen Sie die Reaktionstemperatur $T_r$ aus dem Betriebsmodus (isotherm, Austrittstemperatur oder adiabat); iterieren Sie bei adiabatem Betrieb $T_r$ und den Umsatz über die Energiebilanz bis zu einem Fixpunkt.

3.  Lösen Sie die Kinetik bei $T_r$:

    1.  *CSTR:* die Bilanzen in geschlossener Form (Gln. [188](#eq:poly_initiator)–[195](#eq:poly_deadmoments)), mit einem äußeren Fixpunkt für die Gelfaktoren und, im Copolymer-Modus, einer inneren Iteration für die gekoppelten Monomerbilanzen.

    2.  *PFR / Batch:* Integrieren Sie die Bilanzen über die Verweilzeit mit Runge-Kutta.

    3.  *Semibatch / dynamisch:* Integrieren Sie die Bilanzen der Gesamtmengen in der Zeit und addieren Sie bei jedem Schritt den Zulauf.

4.  Bilden Sie $M_n$, $M_w$, PDI (Gl. [196](#eq:poly_mnmw)) und, im Copolymer-Modus, die Zusammensetzung (Gl. [199](#eq:poly_mayolewis) oder [202](#eq:poly_cumcomp)).

5.  Wenden Sie die Energiebilanz (Gl. [203](#eq:poly_qgen)) an und setzen Sie die Wärmeleistung.

6.  Schreiben Sie den Austritt: nicht umgesetztes Monomer bzw. nicht umgesetzte Monomere und Initiator, plus das Polymer (das umgesetzte Monomer und der verbrauchte Initiator sowie jedes Polymer aus dem Zulauf mit seiner eigenen Masse) als zusammengefasste Komponente bei $M_n$ oder als ausgegebene Verteilung.

##### Typischer Arbeitsablauf

1.  Fügen Sie dem Fließbild das Polymerprodukt als nichtflüchtige Komponente hinzu (zum Beispiel ein PC-SAFT-Polymer) und fügen Sie das Monomer bzw. die Monomere und den Initiator hinzu.

2.  Ziehen Sie den Block *Polymerisationsreaktor* (*Polymerization Reactor*) auf die Zeichenfläche und verbinden Sie die Ströme für Zulauf, Produkt und (bei isothermem Betrieb oder Betrieb mit vorgegebener Austrittstemperatur) Energie.

3.  Wählen Sie im Editor das Strömungsmodell (CSTR, PFR/Batch) und die Betriebsart (isotherm, adiabat, Austrittstemperatur). Weisen Sie die Komponenten für Monomer, Initiator, optionales Lösungsmittel und Polymerprodukt zu; bei einem Copolymer weisen Sie außerdem das zweite Monomer und die Copolymerisationsparameter zu.

4.  Laden Sie eine Voreinstellung oder geben Sie die Arrhenius-Konstanten, die Effizienz des Initiators, die Polymerisationsenthalpie und (optional) die Gel-Koeffizienten ein.

5.  Um eine Molmassenverteilung auszugeben, legen Sie die Anzahl der Schnitte und die Form fest, erzeugen Sie die Schnitte und aktivieren Sie die Ausgabe der Verteilung.

6.  Führen Sie die Simulation aus und lesen Sie Umsatz, $M_n$, $M_w$, PDI und Zusammensetzung des Copolymers auf der Registerkarte **Ergebnisse** (**Results**) ab. Konfigurieren Sie für eine transiente Untersuchung einen dynamischen Ablauf und beobachten Sie Umsatz und molare Masse über die Zeit.

##### Durchgerechnetes Beispiel

Eine Substanzpolymerisation von Styrol, die mit AIBN bei 60 °C in einem CSTR mit einer Verweilzeit von einer Stunde und 0.02 mol L$^{-1}$ Initiator gestartet wird, liefert einen Umsatz von einigen Prozent, eine zahlengemittelte molare Masse in der Größenordnung von $10^5$ g mol$^{-1}$ und eine Polydispersität nahe der Grenze für Kombination von $1.5$, die durch die Übertragung auf das Monomer leicht verbreitert wird. Wenn man Styrol durch einen Zulauf aus Styrol und Methylmethacrylat ersetzt und die Copolymerisationsparameter $r_1 = 0.52$, $r_2 = 0.46$ zuweist, entsteht ein nahezu alternierendes Copolymer (beide Parameter unter eins): Bei einem äquimolaren Zulauf liegt die momentane Zusammensetzung nahe bei $0.5$, und derselbe Zulauf, als Batch bis zu hohem Umsatz gefahren, zeigt, dass der Styrolanteil nach unten driftet, weil sich das schnellere Monomer erschöpft, während ein Semibatch-Zulauf mit Monomermangel beim Zielverhältnis die Zusammensetzung konstant hält.

#### Druckentlastung von Behältern (Blowdown) {#sec:vessel_depressurization}

##### Überblick {#überblick-19}

Das Werkzeug **Druckentlastung von Behältern** (**Vessel Depressurization**; Menü Dynamik (*Dynamics*), sowohl in der klassischen als auch in der plattformübergreifenden Oberfläche) berechnet den zeitlichen Verlauf von Druck, Temperatur, abgeführtem Durchsatz und Wandtemperatur eines Behälters, der über eine Messblende oder ein Entlastungsventil entspannt wird oder der einem Poolfeuer ausgesetzt ist, während er abbläst. Es beantwortet die Fragen, die eine Druckentlastungsstudie im Sinne von API Standard 521 stellt: wie lange der Behälter braucht, um einen Zieldruck zu erreichen, wie niedrig die Temperaturen von Fluid und Metall werden (die Prüfung der minimalen Auslegungstemperatur des Metalls), welche Abblasrate ein Feuer erzwingt und wie heiß das unbenetzte Metall wird.

Das Werkzeug nimmt einen Stoffstrom des Fließbilds als Quelle, der die Zusammensetzung und das Stoffdatenpaket liefert (in der klassischen Oberfläche kann es auch über Hilfsprogramme (*Utilities*), Medium hinzufügen (*Add Utility*) an einen Strom angehängt werden). Alles andere wird im Hilfsprogramm selbst eingegeben: Anfangsdruck und -temperatur, anfänglicher Flüssigkeitsstand, Ausrichtung und Abmessungen des Behälters, Bodentyp, Wanddicke und Werkstoff, Höhe des Austrittsstutzens, Bohrung der Blende und Ausflusskoeffizient (oder ein Ventil-$C_v$), Gegendruck, Öffnungszeit des Ventils, Wärmefall (adiabat, Feuer oder isotherm), Umgebungstemperatur, die Feuerparameter nach API 521, Zeitschritt und Dauer. Die Ergebnisse sind eine Zusammenfassung (Zeit bis zum Enddruck, maximaler Durchsatz, abgeführte Masse, minimale Temperaturen von Fluid und Wand, maximale Temperatur der trockenen Wand), drei Diagramme (Druck, Temperaturen, abgeführter Durchsatz) und die vollständigen Zeitreihen, die exportiert werden können.

Das Hilfsprogramm führt dieselben dynamischen Behälter- und Ventilmodelle aus, die ein dynamisches Fließbild verwendet; es baut ein privates Fließbild mit einem Behälter, einem Entlastungsventil und einer Senke auf und integriert es mit dem Standard-Integrator. Die unten beschriebenen dynamischen Eigenschaften sind daher auch an einem Behälterblock in einer dynamischen Simulation verfügbar.

##### Behälterinhalt

Der Behälter ist ein starres Volumen $V$, das eine Masse $m$ des Fluids bei einheitlicher Temperatur $T$ und einheitlichem Druck $P$ enthält. Über einen Zeitschritt $\Delta t$ ändert sich der Inhalt durch die Zu- und Abflüsse,


\[
m_{1} = m_{0} + \sum_{\text{in}} \dot{m}_{i}\,\Delta t
              - \sum_{\text{out}} \dot{m}_{o}\,\Delta t ,
\]


und wenn die Eigenschaft **Rigorous Energy Balance (UV)** eingeschaltet ist, ändert sich die innere Energie durch die Enthalpie, die ein- und ausgetragen wird, und durch die Wärme, die über die Wand aufgenommen wird,


<a id="eq:blowdown_uv"></a>

\[
U_{1} = m_{0}\,h_{0} - P_{0}\,V
            + \sum_{\text{in}} \dot{m}_{i} h_{i}\,\Delta t
            - \sum_{\text{out}} \dot{m}_{o} h_{o}\,\Delta t
            + Q\,\Delta t .\tag{204}
\]


Der neue Zustand ist die Lösung eines Flashs bei vorgegebenem Volumen und vorgegebener innerer Energie: die Temperatur und der Druck, bei denen das Gemisch der Masse $m_{1}$ genau das Volumen $V$ mit der inneren Energie $U_{1}$ einnimmt. Der Flash wird als äußere Suche nach der Temperatur gelöst, die durch einen Flash bei vorgegebenem Volumen und vorgegebener Temperatur für den Druck abgeschlossen wird, sodass der Inhalt immer auf der eigenen Druck-Volumen-Temperatur-Energie-Fläche des Stoffdatenpakets liegt. Ein Gas, das sich durch die Blende entspannt, kühlt sich daher entlang der Isentrope ab, korrigiert um die Wärme, die es aufnimmt, eine siedende Flüssigkeit kühlt sich entlang ihrer Siedekurve ab, und ein Feuer erwärmt den Inhalt und erhöht seinen Druck. Wenn die Energiebilanz ausgeschaltet ist, bleibt das bisherige Verhalten erhalten: Der Inhalt wird bei konstanter Temperatur geflasht, was dem isothermen Fall entspricht.

Zwei Einzelheiten der Flashs bei vorgegebenem Volumen sind für eine Druckentlastung wichtig. Eine reine Komponente (oder ein Gemisch mit mehr als 99.9 % einer Komponente, wie es ein ausgestrippter CO$_2$- oder Dampfvorrat wird) hat kein Druckfenster mit zwei Phasen: Bei einer gegebenen Temperatur ist sie oberhalb ihres Dampfdrucks flüssig, unterhalb davon dampfförmig, und jede Aufteilung gibt es genau bei diesem Druck. Der Flash bei vorgegebenem Volumen und vorgegebener Temperatur behandelt diesen Fall mit dem Blasendruck des Pakets und der Hebelregel zwischen den Volumina der gesättigten Flüssigkeit und des gesättigten Dampfs. Eine komprimierte Flüssigkeit übernimmt ihr Sättigungsvolumen aus der Korrelation für die Flüssigkeitsdichte des Pakets und ihre Kompression aus der Zustandsgleichung, sodass Druck, Volumen und innere Energie von einer konsistenten Fläche stammen; die Druckkorrektur der Dichtekorrelationen ist nahe dem kritischen Punkt viel zu steif, und wenn man sie allein verwendet, verliert ein vollständig mit Flüssigkeit gefüllter Behälter im ersten Schritt den größten Teil seines Drucks. Oberhalb des kritischen Orts des Gemischs, wo kein Siedepunkt existiert, übernimmt die dichte Phase ihr Volumen aus der Zustandsgleichung.

Die Eigenschaft **Minimum Pressure** ist eine Untergrenze: Ein Behälter, der zur Atmosphäre entlüftet wird oder mit einem Vakuumbrecher ausgestattet ist, bleibt auf diesem Druck und behält seinen Flüssigkeitsstand, sobald die Druckentlastung beendet ist.

##### Austritte

Der Flüssigkeitsstand ergibt sich aus dem Flüssigkeitsvolumen des Flashs und der Geometrie des Behälters (vertikaler oder horizontaler Zylinder mit den gewählten Böden). Der Gasaustritt führt Dampf, solange der Stand unter seinem Stutzen liegt, und Flüssigkeit, sobald der Stand ihn erreicht hat, mit einer massengewichteten Mischung über ein kurzes Übergangsband, sodass die Integration nie einen Sprung sieht. Wenn der Stutzen oben liegt (Standard), wird ein vollständig mit Flüssigkeit gefüllter Behälter als Flüssigkeit entlastet, bis sich ein Gasraum bildet; bei einem Stutzen auf halber Höhe führt eine Rohrleitung, die über ein Loch an ihrem Ende entlastet wird, Flüssigkeit, bis der Stand unter das Loch fällt; ein Stutzen unterhalb der Oberseite wird als Loch über seinen eigenen Durchmesser angenommen, sodass der Austritt eine Mischung führt, solange der Stand innerhalb davon liegt. Mit der Option **Gas Outlet Homogeneous** nimmt der Austritt den Inhalt mit seinem mittleren Dampfgehalt auf, solange beide Phasen existieren, was der homogenen Zweiphasenströmung einer Rohrleitung entspricht, die über ein Loch an ihrem Ende entlastet wird und bei der die Strömung die Flüssigkeit zum Loch mitreißt. Der Flüssigkeitsaustritt ist das Spiegelbild: Er führt Flüssigkeit, solange der Stand über seinem Stutzen liegt, und Gas, sobald der Stand darunter gefallen ist, was dem Fall des Gasdurchschlags entspricht, auf den ein nachgeschaltetes Niederdrucksystem geprüft werden muss. Der Gasanteil des Flüssigkeitsaustritts und der Flüssigkeitsanteil des Gasaustritts werden als schreibgeschützte Eigenschaften ausgegeben.

##### Entlastungsblende

Das Entlastungsventil ist ein Ventilblock im Modus $K_v$ mit der Option **Use Orifice Flow**, der durch seine Bohrung $d$ und den Ausflusskoeffizienten $C_d$ gegeben ist. Der Massenstrom ist der einer Düse im homogenen Gleichgewicht auf der eigenen Isentrope des Stoffdatenpakets. Das Fluid entspannt sich vom Zustand des Behälters $(h_{0}, s_{0})$ auf einen Halsdruck $P_{t}$ entlang der Isentrope, und die Massenstromdichte ist


<a id="eq:blowdown_hem"></a>

\[
G(P_{t}) = \frac{\sqrt{2\,\left[h_{0} - h(P_{t}, s_{0})\right]}}
                    {v(P_{t}, s_{0})} ,
    \qquad
    \dot{m} = C_d\,\frac{\pi d^{2}}{4}\,\max_{P_{2} \le P_{t} \le P_{1}} G(P_{t}) ,\tag{205}
\]


Dabei ist $v$ das spezifische Volumen des (möglicherweise zweiphasigen) Gemischs am Hals. Die Massenstromdichte steigt, wenn der Halsdruck sinkt, bis das Gemisch seine eigene Schallgeschwindigkeit erreicht; dort ist die Strömung kritisch und reagiert nicht mehr auf den Gegendruck. Für ein ideales Gas ergibt sich daraus die Düsenformel der Lehrbücher mit dem kritischen Druckverhältnis $(2/(k+1))^{k/(k-1)}$. Bei einem dichten überkritischen Fluid oder einer flashenden Flüssigkeit liegt der kritische Punkt weit über dem Verhältnis des idealen Gases, was der Fall ist, für den ein Entlastungsventil oder ein Leck an einer Hochdruckleitung ausgelegt werden muss . Der Halsdruck wird durch ein Verfahren des goldenen Schnitts über den Logarithmus des Drucks gesucht oder durch einen kurzen Bergsteiger-Algorithmus ausgehend vom Hals des vorherigen Zeitschritts und vom Ventil ausgegeben. Wenn dem isentropen Flash nicht gefolgt werden kann, werden die geschlossenen Formen als Rückfallebene verwendet: die Düse für ideales Gas bei einem Gas und $C_d A \sqrt{2 \rho \Delta P}$ bei einer Flüssigkeit. Die Öffnung des Ventils kann über eine vorgegebene Zeit linear hochgefahren werden, wodurch die offene Fläche skaliert wird.

Ein Ventil, das über seinen Durchflusskoeffizienten gegeben ist, verwendet stattdessen die Auslegungsformen nach ISA/IEC 60534 des Ventilblocks, mit kritischer Strömung für Gas und der Zweiphasenform für einen gemischten Eintritt.

##### Wand und Wärmeübertragung

Wenn die Eigenschaft **Split Wall (Wetted/Dry)** eingeschaltet ist, besteht die Wand aus zwei Metallsegmenten, dem von der Flüssigkeit benetzten und dem, das mit dem Dampf in Kontakt steht, mit Flächen, die dem Flüssigkeitsstand folgen. Jedes Segment ist eine eindimensionale Wärmeleitungsplatte über die Wanddicke, diskretisiert in drei bis zwölf Knoten und implizit integriert (rückwärtiges Euler-Verfahren mit einer tridiagonalen Lösung), sodass dünne Wände keinen kleineren Zeitschritt brauchen als der Behälter selbst. Der innere Knoten tauscht Wärme mit dem Fluid über den Filmkoeffizienten der Phase aus, die er berührt, der äußere Knoten mit der Umgebung über den äußeren Koeffizienten und nimmt jeden Sonnen- oder Feuerwärmestrom auf. Die Temperaturen der Innenflächen werden ausgegeben und als minimale Temperaturen der benetzten und der trockenen Wand verfolgt, also das, was ein Thermoelement oder eine Prüfung der minimalen Auslegungstemperatur des Metalls betrachtet; der heißeste Knoten des trockenen Segments ist die maximale Temperatur der trockenen Wand im Feuerfall.

Ein ruhender Behälter hat keine erzwungene Konvektion, sodass die Filmkoeffizienten die der turbulenten natürlichen Konvektion an einer Wand sind,


<a id="eq:blowdown_natconv"></a>

\[
\mathrm{Nu} = 0.13\,(\mathrm{Gr}\,\mathrm{Pr})^{1/3}
    \quad \Rightarrow \quad
    h = 0.13\,k\left(\frac{g\,\beta\,|T_{w} - T|\,\rho^{2}}{\mu^{2}}\,\mathrm{Pr}\right)^{1/3} ,\tag{206}
\]


wobei sich der Längenmaßstab herauskürzt . Die Eigenschaften sind die der Flüssigkeit für das benetzte Segment und die des Dampfs für das trockene Segment, ausgewertet beim Druck im Behälter, sodass der Koeffizient auf der Gasseite mit der Dichte sinkt, wenn sich der Behälter entleert. Eine Untergrenze von 50 und 5 W/(m$^2$K) verhindert, dass der Austausch ausgeschaltet wird. Der **Internal Heat Transfer Factor** multipliziert beide Koeffizienten; er ist der Stellknopf für eine Sensitivitätsstudie, und die Validierung unten zeigt, was ein Faktor von 0.5 bis 0.7 bei einer kalten Druckentlastung bewirkt. Wenn das thermische Profil des Behälters auf einen vom Benutzer vorgegebenen Gesamtkoeffizienten eingestellt ist, wird dieser Wert stattdessen für beide Segmente verwendet.

Im Feuerfall folgt die von der Flüssigkeit aufgenommene Wärme API 521 ,


<a id="eq:blowdown_fire"></a>

\[
Q_{\text{fire}} = C\,F\,A_{w}^{0.82} ,\tag{207}
\]


mit $C = 43\,200$ W/m$^{1.64}$, wenn für ausreichende Entwässerung und ein zügiges Eingreifen der Feuerwehr gesorgt ist, und andernfalls $70\,900$; $F$ ist der Umgebungsfaktor und $A_{w}$ die benetzte Fläche innerhalb von 7.6 m über dem Boden, gezählt ab der **Vessel Bottom Elevation**. Das benetzte Metall bleibt auf der Temperatur der Flüssigkeit, wie API 521 es für eine Wand annimmt, hinter der siedende Flüssigkeit steht. Die trockene Wand erhält die vom Benutzer vorgegebene **Fire Dry Wall Heat Flux** auf ihrer Außenseite und gibt Wärme über die Wärmeleitungsplatte an den Dampf ab, sodass sich der Dampf überhitzt und die Temperatur des unbenetzten Metalls verfolgt wird.

##### Integration

Der Behälter wird mit einem expliziten Schritt erster Ordnung der gewählten Länge integriert; die Flashs und die Wand werden innerhalb des Schritts implizit gelöst. Ein Schritt von 0.5 bis 1 s ist für eine Gasentlastung von mehreren Minuten angemessen; ein vollständig mit Flüssigkeit gefüllter Behälter, dessen Druck je abgeführtem Kilogramm um Megapascal fällt, braucht 0.1 bis 0.2 s, bis sich ein Gasraum bildet. Der Lauf endet bei der vorgegebenen Dauer oder wenn der Enddruck erreicht ist, und es wird eine Warnung ausgegeben, wenn die Integration vorzeitig endet.

##### Validierung

Das Modell wurde mit einer Lösung in geschlossener Form, mit dem eigenen Stoffdatenpaket und mit den unten genannten veröffentlichten Fällen geprüft. Alle Läufe verwenden das Paket Peng-Robinson. Die Tests sind Teil der Testsuite der Engine (`DepressurizationValidationTests`), sodass die Zahlen bei jedem Build reproduziert werden.

###### Druckentlastung eines idealen Gases

Die adiabate Druckentlastung eines idealen Gases durch eine kritisch durchströmte Blende hat eine Lösung in geschlossener Form: Mit $a = (C_d A/V)\,c_0\,\psi$, $\psi = (2/(k+1))^{(k+1)/(2(k-1))}$ und $c_0 = \sqrt{k R T_0/M}$ gilt


\[
\frac{P}{P_0} = \left[1 + \tfrac{k-1}{2}\,a\,t\right]^{-2k/(k-1)},
    \qquad
    \frac{T}{T_0} = \left[1 + \tfrac{k-1}{2}\,a\,t\right]^{-2} .
\]


Methan bei 10 bar und 300 K weicht um weniger als 2 % vom idealen Verhalten ab. Über eine Druckentlastung von 280 s auf 2 bar folgt das Modell der Druckkurve auf 0.8 % genau und der Temperatur auf 5 K genau (die geschlossene Form nimmt ein konstantes $k$ an; das $c_p$ des Pakets ändert sich mit der Temperatur).

###### Isentrope eines realen Gases

Wenn die Wand ausgeschaltet ist, muss der Inhalt bei einer Druckentlastung auf der Isentrope des Stoffdatenpakets bleiben. Eine Druckentlastung eines realen Gases von 60 auf 5 bar bleibt innerhalb von 1.4 K der Temperatur, die ein Druck-Entropie-Flash beim gleichen Druck liefert, was der Drift des expliziten Schritts ist.

###### Stickstoff-Druckentlastung nach Haque et al. {#stickstoff-druckentlastung-nach-haque-et-al.}

Haque, Richardson, Saville, Chamberlain und Shirvill entspannten Stickstoff von 150 bar und etwa 20 $^{\circ}$C in einem vertikalen Behälter mit 0.273 m Innendurchmesser $\times$ 1.524 m und einer 25 mm dicken Wand aus Kohlenstoffstahl über eine 6.35 mm große Blende am Kopf; der Verlauf ist im Übersichtsartikel von Shafiq et al. , Abb. 5b, als Änderungen gegenüber der Anfangstemperatur neu gezeichnet. Tabelle [9](#tab:blowdown_haque) vergleicht den Lauf mit der Abbildung. Die Wand wird reproduziert, der Druck wird reproduziert, und das Minimum des Gases fällt mit dem abgeschätzten Koeffizienten der natürlichen Konvektion 15 bis 20 K wärmer aus als gemessen; ein Faktor von 0.6 bis 0.7 auf den Koeffizienten reproduziert die gemessene Gaskurve, weshalb der Faktor zugänglich gemacht ist. Die adiabate Grenze ist zum Vergleich angegeben.



<a id="tab:blowdown_haque"></a>



| Größe | Gemessen | Modell, Faktor 1.0 | Modell, Faktor 0.5 | Adiabat |
|:---|:--:|:--:|:--:|:--:|
| Temperaturabfall des Gases an seinem Minimum | 108 K bei $\approx$<!-- -->40 s | 90 K bei 32 s | 115 K bei 42 s | 230 K |
| Temperaturabfall des Gases bei 100 s | 60 K | 43 K | 76 K | 214 K |
| Temperaturabfall der inneren Wand | 5.5 K | 4 K | 2.6 K | 0 |
| Zeit bis zum Atmosphärendruck | $\approx$<!-- -->100 s | 2 bar bei 82 s, 1 bar bei 100 s | 2 bar bei 84 s | 2 bar bei 78 s |

Tabelle 9: Stickstoff-Druckentlastung nach Haque et al. : 150 bar, 6.35 mm Blende, 0.0892 m$^3$, 25 mm Wand.



###### CO$_2$-Druckentlastung nach Fredenhagen und Eggers

Fredenhagen und Eggers entspannten CO$_2$ mit einer Stickstoffverunreinigung aus einem oben entlüfteten, vollständig mit Flüssigkeit gefüllten Behälter von 0.05 m$^3$ (0.242 m Innendurchmesser) bei 14 MPa und 298 K über eine Blende von 17 mm$^2$; die Transienten von Druck und Temperatur sind in , Abb. 10 und 11, neu gezeichnet. Der Stickstoffgehalt ist im Übersichtsartikel nicht angegeben und wurde aus dem Knick der Druckkurve bei 8 MPa abgeleitet, dem Ende der Phase mit vollständiger Flüssigkeitsfüllung: 6 mol% ergibt bei 286 K einen Blasendruck von 7.3 MPa, und die Siedekurve nach Peng-Robinson endet bei dieser Temperatur zwischen 7 und 8 %. Der Behälter wurde mit einer 25 mm dicken Wand aus Kohlenstoffstahl und $C_d = 0.8$ gerechnet. Tabelle [10](#tab:blowdown_co2) zeigt den Vergleich für reines CO$_2$ und für das abgeleitete Gemisch. Der Zweiphasenabschnitt, der von Interesse ist, wird bis 100 s auf 0.5 MPa und 5 K genau reproduziert. Die Dauer der Phase mit vollständiger Flüssigkeitsfüllung stimmt für reines CO$_2$ und ist für das Gemisch zu kurz, dessen dichte Phase Peng-Robinson nahe dem kritischen Ort zu kompressibel macht; am Ende des Laufs kühlt sich das Gemisch zu schnell ab, wenn es sich dem Tripelpunkt von CO$_2$ nähert, den das Modell nicht abbildet.



<a id="tab:blowdown_co2"></a>



| Größe | Gemessen | Reines CO$_2$ | CO$_2$ + 6 % N$_2$ |
|:---|:--:|:--:|:--:|
| Ende der Phase mit vollständiger Flüssigkeitsfüllung | $\approx$<!-- -->3 s, bei 8 MPa | 3.5 s, bei 4.8 MPa | $<$<!-- -->1 s, bei 6.7 MPa |
| Druck bei 20 / 40 / 80 s, MPa | 5.6 / 3.9 / 2.05 | 4.0 / 3.3 / 2.2 | 4.8 / 3.4 / 1.9 |
| Temperatur bei 20 / 40 / 80 s, K | 277 / 270 / 255 | 279 / 271 / 257 | 275 / 266 / 251 |
| Temperatur bei 150 s, K | 236 | 241 | 225 |

Tabelle 10: CO$_2$-Druckentlastung nach Fredenhagen und Eggers : 0.05 m$^3$, 14 MPa, 298 K, Blende von 17 mm$^2$, vollständig mit Flüssigkeit gefüllt.



###### Ausströmen von Ethylen durch Löcher nach Saville, Richardson und Barker

Saville, Richardson und Barker berechneten mit dem Programm BLOWDOWN den Durchsatz von Ethylen bei 10 $^{\circ}$C aus einer Rohrleitung durch Löcher von 10 und 50 mm in die Atmosphäre, wobei das Fluid überkritisch (90, 79, 69 und 59.6 bar) oder gasförmig (44 und 28 bar) war, und fanden das Loch selbst für die vollständig flüssige dichte Phase kritisch durchströmt, bei einem Halsdruck von 41 bis 45 bar, weit über dem kritischen Verhältnis des idealen Gases. Das sind Vorhersagen eines Modells im homogenen Gleichgewicht und keine Messungen, sodass der Vergleich in Tabelle [11](#tab:blowdown_ethylene) ein Vergleich zwischen zwei Implementierungen derselben Physik ist. Das Blendenmodell aus Gleichung ([205](#eq:blowdown_hem)) mit $C_d = 1$ reproduziert die Durchsätze auf 8 % genau für die dichte Phase und auf 3 % für das Gas und den Halsdruck der dichten Phase auf 4 bar genau. Das Modell liegt in der dichten Phase 3 bis 8 % zu hoch, was zur Dichte nach Peng-Robinson bei 90 bar passt (367 kg/m$^3$, etwa 6 % unter dem realen Wert). In den Gasfällen hat die Kurve der Massenstromdichte zwei Maxima, ein Maximum auf der Gasseite bei etwa 27 bar und ein Maximum mit zwei Phasen bei etwa 15 bar mit derselben Höhe; der Artikel gibt das Maximum mit zwei Phasen an.



<a id="tab:blowdown_ethylene"></a>



| $P_0$ (bar) | Loch (mm) | Zustand | $\dot{m}$ BLOWDOWN (kg/s) | $\dot{m}$ DWSIM (kg/s) | Abweichung | $P_t$ BLOWDOWN (bar) | $P_t$ DWSIM (bar) |
|:--:|:--:|:--:|:--:|:--:|:--:|:--:|:--:|
| 90 | 10 | dicht | 4.40 | 4.75 | +7.9 % | 41.4 | 37.9 |
| 79 | 10 | dicht | 3.80 | 4.05 | +6.5 % | 43.1 | 39.4 |
| 69 | 10 | dicht | 3.20 | 3.31 | +3.4 % | 45.4 | 41.1 |
| 59.6 | 10 | dicht | 2.30 | 2.45 | +6.4 % | k. A. | 43.6 |
| 44 | 10 | Gas | 0.95 | 0.98 | +2.7 % | 15.5 | 27.3 |
| 28 | 10 | Gas | 0.55 | 0.56 | +2.6 % | k. A. | 15.7 |
| 90 | 50 | dicht | 114 | 118 | +3.6 % | 45.4 | 37.8 |
| 44 | 50 | Gas | 24 | 24.4 | +1.7 % | 17.7 | 27.4 |

Tabelle 11: Ethylen bei 283 K durch ein Loch in die Atmosphäre, $C_d = 1$: Vorhersagen von BLOWDOWN im Vergleich zum Blendenmodell. $\dot{m}$ ist der Massenstrom und $P_t$ der Halsdruck.



###### Druckentlastung einer LPG-Rohrleitung nach Richardson und Saville

Richardson und Saville verglichen BLOWDOWN mit den Versuchen von Isle of Grain, bei denen 100 m lange, mit LPG (95 mol% Propan, 5 % Butan) gefüllte Leitungen über Blenden an ihrem Ende entlastet wurden. Versuch P47 verwendete die Leitung mit 154 mm Innendurchmesser (7.3 mm Wand, 1.86 m$^3$) bei 21.3 bar und 14.6 $^{\circ}$C, Umgebung 15.4 $^{\circ}$C, mit einer Nennblende von 50 mm, für die der Artikel einen äquivalenten Durchmesser von 70.4 mm und $C_d = 0.80$ ansetzt. Die Blende ist klein gegenüber der Bohrung, und der Artikel stellt fest, dass die Drücke am offenen und am geschlossenen Ende in diesem Versuch nahezu übereinstimmen, sodass die Leitung als Behälter behandelt werden kann. BLOWDOWN nimmt die Strömung entlang der Leitung als homogen zweiphasig an, und Tabelle [12](#tab:blowdown_lpg) vergleicht den gemessenen Verlauf (Abb. 4 des Artikels, geschlossenes Ende) mit dem Modell, das auf dieselbe Weise gerechnet wurde, wobei der Austritt den mittleren Dampfgehalt aufnimmt, sowie mit dem geschichteten Lauf, bei dem das Loch die Phase auf seiner Höhe durchlässt. Der homogene Lauf folgt der Messung bis etwa 60 s auf 0.6 bar, 3 K und 0.07 t genau; danach leert er die Leitung, wie es auch die Vorhersage von BLOWDOWN tat, während der gemessene Inhalt einen Rest von etwa 0.1 t behält, weil die Blende wie ein Damm wirkt, und der gemessene Druck und die gemessene Temperatur langsamer auslaufen. Der geschichtete Lauf hält die Flüssigkeit unterhalb des Lochs zurück und lässt den Druck zu schnell fallen, weshalb es die homogene Option gibt.



<a id="tab:blowdown_lpg"></a>



<table>
<caption>Tabelle 12: Versuch P47 von Isle of Grain <span class="citation" data-cites="Richardson1996"></span>: LPG, 21.3 bar, 14.6 <span class="math inline">\(^{\circ}\)</span>C, äquivalente Blende von 70.4 mm, <span class="math inline">\(C_d = 0.80\)</span>. Druck und Temperatur am geschlossenen Ende; Inhalt in Tonnen. Der gemessene Druck bei 0 s ist der Wert nach der Expansion der komprimierten Flüssigkeit innerhalb einer Sekunde.</caption>
<tbody>
<tr>
<td style="text-align: center;">Zeit (s)</td>
<td colspan="3" style="text-align: center;">Gemessen</td>
<td colspan="3" style="text-align: center;">Modell, homogener Austritt</td>
</tr>
<tr>
<td style="text-align: center;"></td>
<td style="text-align: center;"><span class="math inline">\(P\)</span> (bar)</td>
<td style="text-align: center;"><span class="math inline">\(T\)</span> (<span class="math inline">\(^{\circ}\)</span>C)</td>
<td style="text-align: center;">Inhalt (t)</td>
<td style="text-align: center;"><span class="math inline">\(P\)</span> (bar)</td>
<td style="text-align: center;"><span class="math inline">\(T\)</span> (<span class="math inline">\(^{\circ}\)</span>C)</td>
<td style="text-align: center;">Inhalt (t)</td>
</tr>
<tr>
<td style="text-align: center;">0</td>
<td style="text-align: center;">7.4</td>
<td style="text-align: center;">14.6</td>
<td style="text-align: center;">0.95</td>
<td style="text-align: center;">21.3</td>
<td style="text-align: center;">14.6</td>
<td style="text-align: center;">0.97</td>
</tr>
<tr>
<td style="text-align: center;">20</td>
<td style="text-align: center;">7.0</td>
<td style="text-align: center;">11</td>
<td style="text-align: center;">0.60</td>
<td style="text-align: center;">6.4</td>
<td style="text-align: center;">11.7</td>
<td style="text-align: center;">0.64</td>
</tr>
<tr>
<td style="text-align: center;">40</td>
<td style="text-align: center;">6.3</td>
<td style="text-align: center;">5</td>
<td style="text-align: center;">0.37</td>
<td style="text-align: center;">5.8</td>
<td style="text-align: center;">8.1</td>
<td style="text-align: center;">0.36</td>
</tr>
<tr>
<td style="text-align: center;">60</td>
<td style="text-align: center;">5.0</td>
<td style="text-align: center;">–3</td>
<td style="text-align: center;">0.22</td>
<td style="text-align: center;">4.5</td>
<td style="text-align: center;">–0.5</td>
<td style="text-align: center;">0.15</td>
</tr>
<tr>
<td style="text-align: center;">80</td>
<td style="text-align: center;">3.3</td>
<td style="text-align: center;">–13</td>
<td style="text-align: center;">0.15</td>
<td style="text-align: center;">2.1</td>
<td style="text-align: center;">–23</td>
<td style="text-align: center;">0.03</td>
</tr>
<tr>
<td style="text-align: center;">100</td>
<td style="text-align: center;">2.0</td>
<td style="text-align: center;">–24</td>
<td style="text-align: center;">0.11</td>
<td style="text-align: center;">1.0</td>
<td style="text-align: center;">–40</td>
<td style="text-align: center;">0.01</td>
</tr>
<tr>
<td style="text-align: center;">Minimum</td>
<td style="text-align: center;"></td>
<td style="text-align: center;">–33</td>
<td style="text-align: center;"></td>
<td style="text-align: center;"></td>
<td style="text-align: center;">–40</td>
<td style="text-align: center;"></td>
</tr>
<tr>
<td colspan="7" style="text-align: center;">Geschichteter Austritt zum Vergleich: 4.3 bar, –1.4 <span class="math inline">\(^{\circ}\)</span>C und 0.50 t bei 40 s; 1.8 bar, –26 <span class="math inline">\(^{\circ}\)</span>C und 0.37 t bei 80 s.</td>
</tr>
</tbody>
</table>



##### Einschränkungen

Der Inhalt besteht aus einer gut durchmischten Gaszone und einer gut durchmischten Flüssigkeitszone bei einer gemeinsamen Temperatur; das Modell bildet keine thermische Schichtung des Gases, kein Flashen außerhalb des Gleichgewichts (metastabil) an der Blende, keine Bildung von Feststoffen (Trockeneis, Hydrate), keine Zone mit freiem Wasser und keinen Druckverlust entlang einer Rohrleitung ab. Eine Rohrleitung wird nur dann als Behälter dargestellt, wenn das Loch klein gegenüber der Bohrung ist. Die Wand ist eine Platte: Die Böden übernehmen die Dicke des Mantels, und es gibt keine axiale Wärmeleitung. Die Korrelation für die natürliche Konvektion liefert beim Minimum des Gases bei einer kalten Druckentlastung zu warme Werte, wie oben gezeigt; eine konservative minimale Fluidtemperatur erhält man mit dem Faktor für die Wärmeübertragung von 0.5.

#### Kolonneneinbauten (Böden und Packungen) {#sec:column_internals}

##### Überblick {#überblick-20}

Das Werkzeug **Kolonneneinbauten** (**Column Internals**; Menü Hilfsprogramme (*Utilities*), sowohl in der klassischen als auch in der plattformübergreifenden Oberfläche) bewertet die Einbauten einer rigorosen Kolonne Stufe für Stufe, nachdem die Kolonne gelöst wurde. Für einen Bodenabschnitt gibt es den Flutanteil, den Druckverlust, die Reserve gegen Weepen, die anteilige Mitreißung, den Rückstau im Ablaufschacht und die Verweilzeit im Ablaufschacht jedes Bodens aus, dazu den Ventilzustand eines Ventilbodens und die Schlitzöffnung eines Glockenbodens; für einen gepackten Abschnitt gibt es den Flutanteil, den Druckverlust je Meter, den Flüssigkeitsholdup, das Benetzungsverhältnis, die HETP und die Betthöhe aus, die die Stufen des Abschnitts brauchen. Ein Abschnitt, dessen Durchmesser auf null belassen wird, wird so dimensioniert, dass seine ungünstigste Stufe bei einem Ziel-Flutanteil liegt; ein Abschnitt mit einem vorgegebenen Durchmesser wird so bewertet, wie er ist.

Das Werkzeug gibt es auch als Hilfsprogramm, das an eine Kolonne angehängt wird (Medium hinzufügen (*Add Utility*) in der klassischen Oberfläche, die Registerkarte Hilfsprogramme im Editor der Kolonne in der plattformübergreifenden). Das angehängte Hilfsprogramm bewahrt den Fall in der Simulationsdatei auf, stellt den höchsten Flutanteil, den Druckverlust der Kolonne, den erforderlichen Durchmesser und die Höhe der Einbauten unter den Eigenschaften der Kolonne bereit und bewertet die Kolonne erneut, wenn das Fließbild mit eingeschalteter Option zum Aktualisieren gelöst wird.

Das Werkzeug liest alles, was es braucht, aus der letzten Lösung der Kolonne: den Dampf, der in jede Stufe aufsteigt, die Flüssigkeit, die sie verlässt, sowie die Dichten, Viskositäten und die Oberflächenspannung beider Phasen bei Temperatur, Druck und Zusammensetzungen der Stufe, berechnet mit dem Stoffdatenpaket der Kolonne. Die Kolonne wird in **Abschnitte** (*sections*) eingeteilt, also in Bereiche von Stufen, die eine Art von Einbauten (Sieb-, Ventil- oder Glockenboden, regellose oder strukturierte Packung) mit einer Geometrie tragen. Stufe 1 ist die oberste Stufe; bei einer Destillationskolonne sind der Kondensator und der Verdampfer die Stufen 1 und $N$ und werden normalerweise aus den Abschnitten ausgenommen.

Die Eingaben sind die Auslegungsziele (Flutanteil für die Dimensionierung von Böden und Packungen, minimale Verweilzeit im Ablaufschacht, Turndown-Verhältnis, das auf Weepen geprüft wird), die Einstellungen der Iteration mit dem Löser und je Abschnitt die Geometrie: für jeden Boden der Bodenabstand, der Flächenanteil des Ablaufschachts, die Wehrhöhe, der Abstand des Ablaufschachts, die Plattendicke, die Flutkorrelation und ein Systemfaktor (Schäumen); für Siebböden der Lochdurchmesser und der Flächenanteil der Löcher; für Ventilböden die Ventile je Einheit der aktiven Fläche, der Lochdurchmesser im Boden, die Ventildicke, die Werkstoffdichte, die Beine und die Form der Öffnung; für Glockenböden die Durchmesser von Glocke und Kamin, die Teilung, die Schlitze (Anzahl, Breite, Höhe), der statische Abschluss, der Abstand des Rands und optional das Flüssigkeitsgefälle; für Packungen die Packung aus dem eingebauten Katalog oder eine benutzerdefinierte, die Betthöhe, das Modell für Kapazität und Druckverlust, das HETP-Modell und die Diffusionskoeffizienten der übergehenden Komponente. Fälle werden in Dateien vom Typ `.dwint` gespeichert, und eine Falldatei, die den Namen des Fließbilds trägt und daneben liegt, wird geladen, wenn das Werkzeug geöffnet wird.

##### Siebböden

Die Bewertung der Böden folgt dem Auslegungsverfahren von Towler und Sinnott (auch Coulson und Richardson, Band 6), mit den Alternativen, die Kister empfiehlt . Alle Höhen sind in Millimetern klarer Flüssigkeit angegeben, wie die Bücher sie tabellieren.

###### Flächen

Mit dem Kolonnendurchmesser $D_c$ sind die Gesamtfläche $A_c$, die Fläche des Ablaufschachts $A_d = f_d A_c$ (ein Kreissegment; die Wehrlänge $l_w$ ergibt sich aus der Sehnengeometrie, $A_d/A_c = (\theta - \sin\theta)/2\pi$ mit $l_w/D_c = \sin(\theta/2)$), die Nettofläche $A_n = A_c - A_d$, die dem Dampf oberhalb des Bodens zur Verfügung steht, die aktive Fläche $A_a = A_c - 2A_d$ und die Lochfläche $A_h = f_h A_a$ definiert.

###### Fluten durch Mitreißen

Der Strömungsparameter ist $F_{LV} = (L_w/V_w)\sqrt{\rho_V/\rho_L}$ mit den Massenströmen. Mit der standardmäßigen Korrelation nach Fair (1961) ist die Flutgeschwindigkeit bezogen auf die Nettofläche


\[
u_f = K_1 \left(\frac{\sigma}{0.02}\right)^{0.2}
          \sqrt{\frac{\rho_L - \rho_V}{\rho_V}} ,
\]


Dabei ist $K_1(F_{LV}, l_t)$ das Diagramm von Fair (Towler, Abbildung 11.29) in der analytischen Form von Lygeros und Magoulas ,


\[
K_1 = 0.0105 + 8.127\times10^{-4}\, l_t^{\,0.755}
          \exp\left(-1.463\,F_{LV}^{\,0.842}\right) ,
\]


mit dem Bodenabstand $l_t$ in Millimetern und $K_1$ in m/s. Die Anpassung reproduziert das Diagramm auf 3 % genau im Bereich $0.01 \le F_{LV} \le 1$. Die Alternative ist die Korrelation von Kister und Haas , die Kister für Sieb- und Ventilböden empfiehlt,


\[
C_{SB} = 0.144 \left(\frac{d_h^2 \sigma}{\rho_L}\right)^{0.125}
             \left(\frac{\rho_V}{\rho_L}\right)^{0.1}
             \left(\frac{S}{h_{ct}}\right)^{0.5} ,
\]


in ft/s mit $d_h$, $S$ und $h_{ct}$ in Zoll, $\sigma$ in dyn/cm (begrenzt auf 25) und den Dichten in lb/ft$^3$; $h_{ct}$ ist die Höhe der klaren Flüssigkeit am Übergang von Schaum zu Spray nach der Korrelation von Jeronimo und Sawistowski mit der Korrektur der Stoffeigenschaften nach Kister und Haas (Kister, Gleichungen 6.68 bis 6.70). Für Ventilböden ersetzt die offene Ventilfläche die Lochfläche. Der Flutanteil ist $u_n/u_f$, wobei $u_n$ die Dampfgeschwindigkeit bezogen auf die Nettofläche nach dem Systemfaktor ist.

###### Mitreißen

Die anteilige Mitreißung $\psi$ (kg mitgerissene Flüssigkeit je kg Bruttoflüssigkeitsstrom) wird dem Diagramm von Fair (Towler, Abbildung 11.31) entnommen, das als Tabelle über $F_{LV}$ und den Prozentanteil des Flutens digitalisiert ist. Ihre Wirkung auf den Bodenwirkungsgrad ist die von Colburn $E_a = E_{mv}/[1 + E_{mv}\psi/(1-\psi)]$.

###### Weepen

Die Wehrüberhöhung ergibt sich aus der Formel von Francis für ein Segmentwehr, $h_{ow} = 750\,[L_w/(\rho_L l_w)]^{2/3}$, und die Lochgeschwindigkeit am Weeppunkt ist


\[
u_{h,\min} = \frac{K_2 - 0.90\,(25.4 - d_h)}{\sqrt{\rho_V}} ,
\]


mit $d_h$ in mm und der Konstante von Eduljee $K_2$, die aus Towler, Abbildung 11.32, bei der Tiefe der klaren Flüssigkeit $h_w + h_{ow}$ der Teillastrate abgelesen wird. Das Werkzeug gibt das Verhältnis der tatsächlichen Lochgeschwindigkeit zum Weeppunkt bei der Auslegungsrate und bei Teillast aus.

###### Druckverlust {#druckverlust}

Der Druckverlust der trockenen Platte hat die Form einer Blende $h_d = 51\,(u_h/C_0)^2\,\rho_V/\rho_L$ mit dem Koeffizienten von Liebson $C_0$ (Towler, Abbildung 11.36) als Funktion des Verhältnisses von Plattendicke zu Lochdurchmesser und des Flächenanteils der Löcher; die Restförderhöhe ist $h_r = 12500/\rho_L$; die gesamte Förderhöhe ist $h_t = h_d + h_w + h_{ow} + h_r$ und der Druckverlust $9.81\times10^{-3}\,h_t\rho_L$ Pa.

###### Ablaufschacht

Der Höhenverlust unter der Schürze ist $h_{dc} = 166\,[L_w/(\rho_L A_m)]^2$, wobei $A_m$ die kleinere der Flächen aus der Fläche des Ablaufschachts und der Fläche unter der Schürze ist; der Rückstau ist $h_b = h_w + h_{ow} + h_t + h_{dc}$ und muss unter der Hälfte des Bodenabstands plus der Wehrhöhe bleiben; die Verweilzeit ist $A_d h_b \rho_L/L_w$ und sollte 3 s überschreiten.

###### Wirkungsgrad

Jeder Boden gibt außerdem den Gesamtwirkungsgrad nach O’Connell in der Form von Eduljee aus, die Towler und Sinnott verwenden (Gleichung 11.67), $E_o = 0.51 - 0.325\log_{10}(\mu_L \alpha)$, wobei $\mu_L$ die Viskosität der Flüssigkeit in mPa$\cdot$s und $\alpha$ die relative Flüchtigkeit der beiden Schlüsselkomponenten auf der Stufe ist (die Komponente, die am meisten in den Dampf übergeht, gegenüber der, die am meisten in die Flüssigkeit übergeht).

###### Rückschreiben der Bewertung in die Kolonne

Zwei Schaltflächen übertragen die Bewertung in die Kolonne. **Drücke in die Kolonne** (**Pressures to column**) behält den Druck der obersten Stufe bei und addiert den bewerteten Druckverlust jedes Bodens (oder den Anteil jeder gepackten Stufe am Bett) zur darunterliegenden Stufe und schaltet den linearen Druckverlust der Kolonne aus, sodass der Löser die Drücke der Stufen verwendet. **Wirkungsgrade in die Kolonne** (**Efficiencies to column**) schreibt den Wert nach O’Connell jedes bewerteten Bodens in den Wirkungsgrad der Stufe. Die Kolonne muss anschließend erneut gelöst werden; wenn man sie noch einmal bewertet, schließt sich der Kreis, und ein zweiter Durchgang ändert den Druckverlust meist nur um wenige Prozent.

###### Gepackte Betten und die Anzahl der Stufen

Ein gepackter Abschnitt, für den eine Betthöhe vorgegeben ist, hat seine eigene Anzahl theoretischer Stufen: die Betthöhe geteilt durch die mittlere HETP des Abschnitts. **Stufen in die Kolonne** (**Stages to column**) setzt sie in der Kolonne, indem es theoretische Stufen gleichmäßig in den Abschnitt einfügt oder Stufen entfernt, die weder Zulauf noch Entnahme noch Wärmeleistung haben, sodass jeder Strom die Stufe behält, an die er angeschlossen ist; die Stufenbereiche der anderen Abschnitte verschieben sich entsprechend. Die Bewertung schreibt außerdem den dimensionierten Durchmesser, die Höhe der Einbauten und die Höhe jeder bewerteten Stufe (den Bodenabstand oder die HETP einer gepackten Stufe) in die Kolonne, wo die Kostenermittlung und die dynamischen Holdups sie lesen, und setzt den Wirkungsgrad einer gepackten Stufe auf 1, weil die HETP den Wirkungsgrad des Betts bereits enthält. Der Fall selbst (Abschnitte, Geometrie, Modelle) wird in der Kolonne gehalten und mit der Simulation gespeichert; das Werkzeug lädt ihn wieder, wenn die Kolonne ausgewählt wird, bevor es nach einer Falldatei neben dem Fließbild sucht.

###### Gepackte Stufen in der dynamischen Kolonne

Die Bewertung markiert außerdem jede Stufe eines gepackten Abschnitts als gepackt und hinterlegt ihre Packung (den Katalognamen oder die Konstanten einer benutzerdefinierten Packung) und ihr Kapazitätsmodell an der Stufe, und diese werden mit der Kolonne gespeichert. Im dynamischen Modus ist eine solche Stufe eine Scheibe des Betts mit einer Höhe gleich ihrer HETP: Der Dampf, der durch sie aufsteigt, ergibt sich aus der Korrelation für den Druckverlust des Betts des Abschnitts (Robbins, Billet und Schultes oder Rocha, Bravo und Fair, bei der momentanen Flüssigkeitsrate), die nach der Druckdifferenz zwischen der darunterliegenden Stufe und der Stufe umgestellt wird, und die Flüssigkeit, die aus ihr abläuft, ergibt sich aus der Korrelation für den Holdup des Betts (Rocha, Bravo und Fair für eine strukturierte Packung mit ihrer Wellenseite, sonst Billet und Schultes), die nach der Flüssigkeit umgestellt wird, die die Scheibe hält, anstelle der Gleichungen für Blende und Wehr eines Bodens. Wenn die Dynamik startet, wird der Inhalt einer gepackten Stufe so skaliert, dass sein Flüssigkeitsvolumen dem Holdup des Betts bei der Flüssigkeitsrate im stationären Zustand entspricht. Der Alarm Flooding der Kolonne löst aus, wenn eine gepackte Stufe den Flutpunkt ihrer Packungskorrelation überschreitet, und der Alarm Weeping, wenn sie unter die minimale Benetzungsrate der Packung fällt; Bodenstufen behalten die Prüfung nach Souders und Brown.

###### Iteration mit dem Löser

**Mit dem Solver bewerten und iterieren** (**Rate and iterate with the solver**) schließt diesen Kreis selbstständig: Es bewertet die Kolonne, ordnet die gepackten Betten mit vorgegebener Betthöhe neu in Stufen ein (dies kann ausgeschaltet werden), schreibt die Drücke und die Wirkungsgrade (jedes davon kann ausgeschaltet werden), löst das Fließbild, bewertet erneut und wiederholt dies, bis sich der Druckverlust der Kolonne um weniger als die Toleranz ändert (standardmäßig 2 %), kein Wirkungsgrad einer Stufe sich um mehr als 0.01 bewegt und sich die Anzahl der Stufen nicht mehr ändert, oder bis die Durchgänge aufgebraucht sind (standardmäßig sechs). Die Zusammenfassung listet jeden Durchgang auf. Beim Beispiel zur Extraktivdestillation stellt sich das Profil nach einem einzigen Durchgang ein.

##### Ventilböden

Ventilböden teilen sich die Flächen, die Wehrüberhöhung, den Ablaufschacht und die Mitreißung mit dem Verfahren für Siebböden sowie beide Flutkorrelationen: Fair oder Kister und Haas bezogen auf die offene Ventilfläche. Der Druckverlust im trockenen Zustand folgt Klein , dem Verfahren, das Kister empfiehlt (Abschnitt 6.3.2 und Tabelle 6.9 von ) und das das Modell von Bolles (1976) feinabstimmt. Die Lochgeschwindigkeit $u_h$ bezieht sich auf die Löcher im Boden, $A_h = n_v\,\pi d_v^2/4$ mit $n_v$ als Anzahl der Ventile und $d_v$ als Durchmesser der Löcher im Boden (standardisiert mit 1.5 in). Zwei Gleichgewichtspunkte ergeben sich aus dem Gewicht des Ventils: Am geschlossenen Gleichgewichtspunkt beginnt der Dampf, die Ventile anzuheben,


\[
u_{h,CBP} = \sqrt{t_v R_{vw}\,\frac{C_{vw}}{K_c}\,\frac{\rho_{vm}}{\rho_V}}
    \quad\text{(ft/s, $t_v$ in inches)},
\]


mit der Ventildicke $t_v$, dem Verhältnis $R_{vw}$ des Gewichts mit Beinen zum Gewicht ohne Beine (1.23, 1.34 und 1.00 für Flachventile mit drei Beinen, vier Beinen und mit Käfig; 1.29, 1.45 und 1.00 für Venturi-Ventile), dem Wirbelverlustkoeffizienten $C_{vw} = 1.3$, dem Verlustkoeffizienten im geschlossenen Zustand $K_c$ (6.154 flach, 3.077 Venturi) und der Dichte des Ventilmetalls $\rho_{vm}$; am offenen Gleichgewichtspunkt sind alle Ventile offen, $u_{h,OBP} = u_{h,CBP}\sqrt{K_c/K_o}$ mit dem Verlustkoeffizienten im offenen Zustand $K_o$ (0.448 für Venturi-Ventile; 0.821, 0.931 und 1.104 für Flachventile auf Böden mit 0.134, 0.104 und 0.074 in, skaliert mit $1/\sqrt{t}$ bei anderen Bodendicken). Der Druckverlust im trockenen Zustand ist dann $h_d = K\,(\rho_V/\rho_L)\,u_h^2$ in Zoll mit $K = K_c$ unterhalb des geschlossenen Gleichgewichtspunkts, $K = K_o$ oberhalb des offenen Gleichgewichtspunkts und dazwischen dem konstanten Wert des geschlossenen Gleichgewichtspunkts. Die belüftete Flüssigkeit ist $h_L = \beta\,(h_w + h_{ow})$ mit dem Belüftungsfaktor $\beta = 0.5 + 0.48\exp(-1.4 F_{va})$, einer Anpassung der Kurve von Fair und Bolles (Kister, Abbildung 6.22) durch den Ventilbodenpunkt des Beispiels von Klein, $F_{va} = u_a\sqrt{\rho_V}$ in ft/s(lb/ft$^3$)$^{0.5}$ bezogen auf die aktive Fläche. Das Weepen wird am geschlossenen Gleichgewichtspunkt gemessen: Darunter sitzen die Ventile auf dem Boden, und die Flüssigkeit findet die Spalten, sodass der Boden warnt, wenn $u_h$ bei Teillast unter $u_{h,CBP}$ fällt und wenn die Einheitsreferenz $u_h/u_{h,OBP}$ bei Teillast unter 40 % fällt (Kister verlangt 40, 60 und 80 % für ein-, zwei- und vierflutige Böden, um Dampfkanalbildung zu vermeiden). Die Tabelle gibt den Ventilzustand und die Einheitsreferenz jedes Bodens aus.

###### Glitsch-Verfahren

Die Alternative für Ventilböden ist das Verfahren des Glitsch Ballast Tray Design Manual in den Einheiten des Handbuchs (Dampfbelastung $V_{load} = CFS\sqrt{D_V/(D_L - D_V)}$ in ft$^3$/s, Flüssigkeit in gpm, Flächen in ft$^2$, Längen in Zoll, Druckhöhen in Zoll Flüssigkeitssäule). Der Dampf-Kapazitätsfaktor bei der Flüssigkeitsbelastung null, $CAF_0$, wird aus Abbildung 5 des Handbuchs für den Bodenabstand und die Dampfdichte abgelesen (die Kurven des Diagramms für 12 bis 48 Zoll, tabelliert und interpoliert; die Gleichung für niedrige Dichte $CAF_0 = TS^{0.63} D_V^{1/6}/12$ unterhalb von 0.17 lb/ft$^3$; die Grenzlinie oberhalb von 4 lb/ft$^3$; maßgebend ist der kleinste der drei Werte), $CAF = CAF_0$ mal dem Systemfaktor, und der Prozentsatz der Flutung bei konstantem V/L ist


\[
\frac{\%\,\text{flood}}{100} = \frac{V_{load} + GPM\,FPL/13000}{AA\,CAF} ,
\]


wobei $AA$ die aktive Fläche und $FPL$ die Länge des Strömungswegs eines einflutigen Bodens ist, $12 D_T$ abzüglich der doppelten Breite des Ablaufschachts. Wenn ein Wehr höher als 15 % des Bodenabstands ist, verkürzt der Überschuss den Abstand, der für $CAF_0$ verwendet wird. Der Ablaufschacht wird gegen seine Auslegungsgeschwindigkeit geprüft, den kleinsten Wert von 250, $41\sqrt{D_L - D_V}$ und $7.5\sqrt{TS}\sqrt{D_L - D_V}$ gpm/ft$^2$ mal dem Systemfaktor. Der Trockendruckverlust ist der größere Wert von $1.35\,t_m D_m/D_L + K_1 V_H^2 D_V/D_L$ (Ventile teilweise geöffnet) und $K_2 V_H^2 D_V/D_L$ (Ventile vollständig geöffnet), mit der Lochgeschwindigkeit $V_H$ auf $NU/78.5$ ft$^2$ Lochfläche für $NU$ Ballast-Ventile, $K_1 = 0.20$ und $K_2 = 1.18$, 0.95, 0.86, 0.67 und 0.61 auf Böden von 0.074 bis 0.250 Zoll für V-1-Ventile (flache Öffnung), $K_1 = 0.10$ und $K_2 = 0.68$ für V-4-Ventile (Venturi); die Summe ist $\Delta P = \Delta P_{dry} + 0.4\,(GPM/L_{wi})^{2/3}
+ 0.4 H_w$, und der Rückstau beträgt $H_{dc} = H_w + 0.4\,(GPM/L_{wi})^{2/3} + (\Delta P + H_{ud})\,D_L/(D_L - D_V)$ mit $H_{ud} = 0.65 V_{ud}^2$ unter dem Ablaufschacht, begrenzt auf 40, 50 oder 60 % des Bodenabstands, je nachdem, ob die Dampfdichte über 3, zwischen 1 und 3 oder unter 1 lb/ft$^3$ liegt. Der Leckagepunkt ist die Tabelle des Handbuchs für $V_H\sqrt{D_V/D_L}$ über der Flüssigkeitshöhe für V-1- und V-4-Ventile, und ein Trockendruckverlust von mehr als dem 0.2-fachen des Bodenabstands ist die Kapazitätsgrenze des Handbuchs durch den Druckverlust.

##### Glockenböden

Glockenböden folgen der Methode von Bolles (1956) , wie Ludwig sie darstellt (Kapitel 8, Gleichungen 8-225 bis 8-245, Abbildungen 8-108, 8-113 und 8-114), in den US-Einheiten des Originals: Druckhöhen in Zoll Flüssigkeitssäule, $V$ die Dampfbelastung in ft$^3$/s, Flächen in ft$^2$. Die Glocken sind auf einer Dreieckteilung über der aktiven Fläche angeordnet, $N_c$ Glocken mit Innendurchmesser $d_c$ und Steigrohren mit Innendurchmesser $d_r$ (Glockenwände 2 mm, Steigrohrwände 1 mm). Der Druckverlust durch Steigrohr, Umlenkung und Ringspalt ist


\[
h_{pc} = K_c\,\frac{\rho_V}{\rho_L - \rho_V}\left(\frac{V}{A_r}\right)^2 ,
\]


wobei $A_r$ die gesamte Steigrohrfläche ist und $K_c$ aus dem Diagramm von Bolles über dem Flächenverhältnis von Ringspalt zu Steigrohr abgelesen wird (0.65 bei 1.0, 0.515 bei 1.2, 0.42 bei 1.5); die Schlitzöffnung rechteckiger Schlitze, $N_s$ pro Glocke mit der Breite $w_s$ (in Zoll) und der Höhe $H_s$,


\[
h_s = 32\left(\frac{\rho_V}{\rho_L - \rho_V}\right)^{1/3}
          \left(\frac{V}{N_c N_s w_s}\right)^{2/3} ,
\]


wird mit der Schlitzhöhe verglichen (Bolles legt die Schlitze für eine Öffnung von 50 bis 60 % aus; ein vollständig geöffneter Schlitz bläst Dampf unter den Glockenrand, eine Öffnung unter 0.5 Zoll bei Teillast lässt den Boden pulsieren), und die Dampfbelastung wird mit der maximalen Schlitzkapazität $V_m = 0.79 A_s [H_s(\rho_L - \rho_V)/\rho_V]^{1/2}$ verglichen. Trapezförmige Schlitze, bei denen die obere Breite das $R_s$-Fache der Grundbreite beträgt, verwenden für die Kapazität die Gleichung 8-227 von Bolles, $V_m = 2.36 A_s\,[\tfrac{2}{3}R_s/(1+R_s) + \tfrac{4}{15}(1-R_s)/(1+R_s)]
[H_s(\rho_L - \rho_V)/\rho_V]^{1/2}$ (0.63, 0.74 und 0.79 mal $A_s[\ldots]^{1/2}$ für $R_s$ = 0, 0.5 und 1), und die Öffnung folgt aus der verallgemeinerten Korrelation seiner Abbildung 8-107, die sich ergibt, wenn man die Öffnungsströmung über den offenen Streifen des Schlitzes integriert und die Flüssigkeitstiefe unter der Schlitzoberkante als Druckhöhe nimmt,


\[
\frac{V}{V_m} = \frac{\tfrac{2}{3}R_s\,x^{3/2} + \tfrac{4}{15}(1-R_s)\,x^{5/2}}
                        {\tfrac{2}{3}R_s + \tfrac{4}{15}(1-R_s)} , \qquad x = \frac{h_s}{H_s} ;
\]


für $R_s = 1$ ist dies $x = (V/V_m)^{2/3}$, die oben genannte Gleichung des rechteckigen Schlitzes, und für einen dreieckigen Schlitz $x = (V/V_m)^{0.4}$. Der gesamte Bodendruckverlust ist die Gleichung 8-239 von Bolles, $h_t = h_{pc} + h_s + h_{ss} + h_{ow} + \Delta/2$, wobei $h_{ss}$ der statische Flüssigkeitsverschluss ist (Wehroberkante über der Schlitzoberkante) und $\Delta$ das Flüssigkeitsgefälle über dem Boden; $h_{ss} + h_{ow} + \Delta/2$ ist der dynamische Verschluss, den Bolles nach Betriebsdruck tabelliert.

Die **modifizierten Dauphine**-Beziehungen (Bolles nach Dauphine, Ludwig Gleichungen 8-232 bis 8-237) sind die alternative Berechnung des Glockendruckverlusts: der Druckverlust im Steigrohr $h_r = 0.111\,(d_r/\rho_L)\,[\rho_V^{1/2} V/A_r]^{2.09}$, wenn die Umlenkfläche die Steigrohrfläche übersteigt (mit $(a_r/a_x)^{1/2}$ und dem Exponenten 2.1 andernfalls), der Druckverlust durch Umlenkung und Ringspalt $h_{ra} = 0.68/\rho_L\,[(2a_r^2/a_x a_c)\,\rho_V^{1/2} V/A_r]^{1.71}$ für Steigrohre höher als 2.5 Zoll und der trockene Schlitzdruckverlust $h'_s = 0.163/\rho_L\,[(d_c\rho_V)^{1/2} V/A_s]^{1.73}$, mit $d_r$ und $d_c$ als Innendurchmesser von Steigrohr und Glocke in Zoll und $a_r$, $a_x$ und $a_c$ als Steigrohrfläche, Umlenkfläche (der Zylinder zwischen der Steigrohroberkante und der Glockendecke, wofür die Steigrohrhöhe und die Innenhöhe der Glocke benötigt werden) und Glockeninnenfläche pro Glocke. Der trockene Glockendruckverlust $h'_c = h_r + h_{ra} + h'_s$ multipliziert mit der Korrektur für die nasse Glocke $C_w$ aus dem Diagramm von Dauphine (Ludwig Abbildung 8-115, aufgetragen über $(V/A_s)\,[(\rho_V/\rho_L)(a_s/a_{an})]^{1/2}$) ist der Druckverlust der nassen Glocke $h_c$, und der Bodendruckverlust ist $h_c + h_{ss} + h_{ow} + \Delta/2$. Die Glocke darf $h_r + h_{ra}$ plus die Schlitzhöhe (und den Schutzring) nicht überschreiten, sonst bläst der Dampf unter den Schutzring; das Werkzeug gibt dann eine Warnung aus. Das Gefälle wird vom Benutzer eingegeben oder mit der Gleichung von Davies abgeschätzt, wie Bolles sie darstellt: Das Gefälle pro Glockenreihe $\Delta'_r$ löst


\[
\frac{Q/L_w}{C_d} = 25.8\,\frac{\gamma}{1+\gamma}\,\Delta_r'^{\,1/2}
    \left[1.6\Delta'_r + 3\left(h_l + \frac{0.3 s}{\gamma}\right)\right] ,
\]


wobei die linke Seite aus Abbildung 8-108 von Bolles über der Flüssigkeitsbelastung pro Fuß mittlerer Bodenbreite abgelesen wird, $\gamma$ der Abstand zwischen den Glocken im Verhältnis zum Glockendurchmesser ist, $h_l$ die Klarflüssigkeitstiefe und $s$ der Abstand des Glockenrands vom Boden in Zoll; das Gefälle ist der Wert pro Reihe mal die Anzahl der Glockenreihen entlang des Strömungswegs, mal die Korrektur der Dampfbelastung nach Davies (Abbildung 8-113). Bolles hält das Dampfverteilungsverhältnis $\Delta/h_c$ unter 0.5, wobei $h_c = h_{pc} + h_s$ der Glockendruckverlust ist; darüber hören die Glocken am Einlauf auf zu sprudeln, und das Werkzeug gibt eine Warnung aus. Der Rückstau im Ablaufschacht ist die Gleichung 8-245 von Ludwig, $H_d = h_w + h_{ow} + \Delta + h_{dc} + h_t$. Die Flutung wird nach dem Diagramm von Fair bestimmt, das für Glockenböden und Siebböden gezeichnet wurde; der positive Schlitzverschluss macht die Prüfung auf Weeping überflüssig.

##### Packungen

###### Robbins und Kister-Gill

Die Standardroute für die Kapazität braucht nur den Packungsfaktor. Der Druckverlust ist die Korrelation von Robbins in den allgemeinen Formen des Perry’s Handbook :


\[
\begin{align}
    \Delta P &= C_3 G_f^2 10^{C_4 L_f}
              + 0.4 \left(\frac{L_f}{20000}\right)^{0.1}
                \left[C_3 G_f^2 10^{C_4 L_f}\right]^4 , \\
    G_f &= 986\,F_s \left(\frac{F_{pd}}{20}\right)^{0.5} 10^{0.3\rho_G} ,
\end{align}
\]


mit $C_3 = 7.4\times10^{-8}$, $C_4 = 2.7\times10^{-5}$, dem Faktor der Flüssigkeitsbelastung $L_f = L\,(62.4/\rho_L)(F_{pd}/20)^{0.5}\mu_L^{0.2}$ für $F_{pd} > 200$ oder $L\,(62.4/\rho_L)(20/F_{pd})^{0.5}\mu_L^{0.1}$ darunter, und den US-Einheiten des Originals ($\Delta P$ in Zoll Wasser pro Fuß, $F_s$ in ft/s(lb/ft$^3$)$^{0.5}$, $L$ in lb/h ft$^2$, $\mu_L$ in cP, $F_{pd}$ in 1/ft). Der Flutpunkt ist die Dampfgeschwindigkeit, bei der dieser Druckverlust den Wert von Kister und Gill erreicht, $\Delta P_{flood} = 0.115\,F_p^{0.7}$ Zoll Wasser pro Fuß mit $F_p$ in 1/ft.

###### Billet und Schultes

Wenn die Packung die Konstanten von Billet und Schultes hat, liefert ihr Modell den Holdup unterhalb des Belastungspunkts,


\[
h_L = \left(12\,\frac{Fr_L}{Re_L}\right)^{1/3}
          \left(\frac{a_h}{a}\right)^{2/3} , \qquad
    \frac{a_h}{a} = C_h Re_L^{0.15} Fr_L^{0.1}\ (Re_L < 5),\quad
    0.85\,C_h Re_L^{0.25} Fr_L^{0.1}\ (Re_L \ge 5),
\]


die Belastungsgeschwindigkeit (Seader und Henley , Gleichungen 6-105 bis 6-108), die Flutgeschwindigkeit $u_{V,f} = u_{V,l}/0.7$, den Druckverlust des trockenen Betts $\Delta P_0/l = \Psi_0\,(a/\varepsilon^3)(u_V^2\rho_V/2)/K_W$ mit $\Psi_0 = C_p\,(64/Re_V + 1.8/Re_V^{0.08})$ und dem Wandfaktor $K_W$ sowie den Druckverlust des berieselten Betts $\Delta P/\Delta P_0 = [\varepsilon/(\varepsilon - h_L)]^{1.5}
\exp(13300\,Fr_L^{0.5}/a^{1.5})$. Die Höhen einer Übertragungseinheit sind ihre Gleichungen 6-132 und 6-133 mit den Konstanten $C_L$ und $C_V$ und dem Verhältnis der Phasengrenzfläche aus den Gleichungen 6-136 bis 6-140.

###### Rocha, Bravo und Fair

Strukturierte Packungen (gewellte Bleche) werden mit dem Modell von Rocha, Bravo und Fair berechnet, in der Form, die Kooijman und Taylor angeben . Die Geometrie ist die Wellenseite $S$ (Katalogwerte von Fair und Bravo für Flexipac 2, Gempak 2A, Intalox 2T, Montz B1-200, Mellapak 250Y und Sulzer BX; $4.5\varepsilon/a$ für die übrigen, was jene innerhalb von etwa 15 % wiedergibt), der Wellenwinkel $\theta$ (45$^\circ$, 60$^\circ$ für die X-Typen), der Lückengrad und die spezifische Oberfläche. Der Korrekturfaktor für den Holdup


\[
F_t = \frac{29.12\,(We_L Fr_L)^{0.15} S^{0.359}}
               {Re_L^{0.2}\,\varepsilon^{0.6}\,(\sin\theta)^{0.3}\,(1 - 0.93\cos\gamma)} ,
\]


mit $\cos\gamma = 0.9$ unterhalb von 0.0453 N/m und $5.211\times10^{-16.835\sigma}$ darüber, ergibt den Holdup $h_t = (4F_t/S)^{2/3}[3\mu_L u_L/(\rho_L\sin\theta\,\varepsilon\,g_{eff})]^{1/3}$ bei der effektiven Schwerebeschleunigung $g_{eff} = g\,[(\rho_L - \rho_V)/\rho_L]\,[1 - (\Delta P/\Delta z)/(\Delta P/\Delta z)_{flood}]$, und den Druckverlust


\[
\frac{\Delta P}{\Delta z} = \left[\frac{0.177\rho_V}{S\varepsilon^2\sin^2\theta}\,u_V^2
        + \frac{88.774\mu_V}{S^2\varepsilon\sin\theta}\,u_V\right]
        \left(\frac{1}{1 - K_2 h_t}\right)^5 , \qquad K_2 = 0.614 + 71.35 S .
\]


Holdup und Druckverlust werden gemeinsam gelöst; der Druckverlust bei Flutung ist der Wert von Kister und Gill für den Packungsfaktor (1025 Pa/m, der Wert der Autoren, wenn die Packung keinen Faktor hat), und die Flutgeschwindigkeit ist der Dampfmengenstrom, oberhalb dessen das Paar keine Lösung darunter hat. Für die HETP ergeben die effektiven Geschwindigkeiten $u_{Le} = u_L/(\varepsilon h_t\sin\theta)$ und $u_{Ge} = u_V/[\varepsilon(1 - h_t)\sin\theta]$ $k_G = 0.054\,(D_G/S)\,Re_G^{0.8}Sc_G^{0.33}$ mit $Re_G$ auf $u_{Ge} + u_{Le}$, $k_L = 2\sqrt{D_L C_E u_{Le}/(\pi S)}$ mit $C_E = 0.9$, und die effektive Fläche $a_e = F_{SE}F_t a_p$ mit dem Faktor $F_{SE} = 0.35$ für die Oberflächenvergrößerung von geprägtem Blech. Ein strukturierter Abschnitt verwendet dieses Modell standardmäßig; wenn für eine Füllkörperpackung dieses Modell verlangt wird, wird mit einem Hinweis auf Robbins und Onda zurückgegriffen.

###### Onda

Für Füllkörperpackungen ohne Stoffübergangskonstanten ergibt sich die HETP aus den Korrelationen von Onda, Takeuchi und Okumoto für die benetzte Fläche, $k_L$ und $k_G$, mit $H_L = u_L/(k_L a_w)$, $H_G = u_V/(k_G a_w)$, $H_{OG} = H_G + \lambda H_L$ und $\text{HETP} = H_{OG}\ln\lambda/(\lambda - 1)$, wobei $\lambda = K V/L$ der Strippfaktor der Komponente ist, die auf der Stufe in den Dampf übergeht.

###### Faustwerte und Benetzung

Die HETP nach der Faustregel wird immer neben dem Modellwert ausgegeben, wie Kister es empfiehlt : $1.5\,d_p$ für Pall-Ringe und ähnliche Füllkörperpackungen, $100/a + 4/12$ ft (mit $a$ in ft$^2$/ft$^3$) für strukturierte Packungen und mindestens der Kolonnendurchmesser unterhalb von 2 ft (Seader Gleichungen 6-116 bis 6-118). Die Flüssigkeitsgeschwindigkeit wird gegen die minimalen Benetzungsraten des Packungsmaterials geprüft (Keramik 0.15, oxidiertes Metall 0.3, blankes Metall 0.9, Kunststoff 1.2 mm/s). Die Betthöhe eines Abschnitts ist die Summe der HETP seiner Stufen oder die vom Benutzer angegebene Höhe.

###### Katalog

Der Packungskatalog enthält die Füllkörper- und strukturierten Packungen aus Seader und Henley Tabelle 6.8 (spezifische Oberfläche, Lückengrad, $F_p$ und die Konstanten von Billet und Schultes) und aus den Tabellen 14-7a und 14-7b des Perry’s Handbook ($F_p$ von Kister und Gill und $F_{pd}$ von Robbins), jede Zeile mit ihrer Quelle, sowie die Wellenseiten von Fair und Bravo für die strukturierten Packungen, die sie gemessen haben. Eine benutzerdefinierte Packung hat dieselben Felder, bei einer strukturierten zusätzlich mit Wellenseite, Winkel und Faktor für die Oberflächenvergrößerung.

##### Rate-based-Kolonne

Wenn im Editor der Kolonne **Rate-based** eingeschaltet ist, behält die rigorose Kolonne ihre Gleichgewichtsstufen-Löser (Wang-Henke, Naphtali-Sandholm), übernimmt aber den Murphree-Dampfwirkungsgrad jeder Komponente auf jeder Stufe aus dem Stoffübergang und lässt ihn der Lösung folgen: Die Kolonne wird gelöst, bewertet ihre Stufen anhand der Ströme, Zusammensetzungen und Eigenschaften, die sie gerade gefunden hat, löst erneut mit den neuen Wirkungsgraden und wiederholt dies, bis sich kein Wirkungsgrad um mehr als die Toleranz ändert (standardmäßig 0.01, höchstens acht Durchläufe). Die Löser führen die komponentenweisen Wirkungsgrade in ihren Gleichgewichtsgleichungen mit, $y_{ij} = E_{ij} K_{ij} x_{ij} + (1 - E_{ij})\,y_{i+1,j}$, auch in der Jacobi-Matrix von Naphtali-Sandholm. Die Bodengeometrie und die Packungen stammen aus dem Fall der Kolonneneinbauten, der in der Kolonne gespeichert ist; eine Stufe außerhalb des Falls ist ein Standard-Siebboden (50 mm Wehr, 12 % Ablaufschacht) mit dem geschätzten Durchmesser der Kolonne.

###### Böden

Der Punktwirkungsgrad ist $E_{OG,j} = 1 - \exp(-N_{OG,j})$ mit $1/N_{OG,j} = 1/N_{G,j} + \lambda_j/N_{L,j}$ und $\lambda_j = K_j V/L$ dem Strippfaktor der Komponente auf der Stufe (Perry’s Handbook , Gleichungen 14-132 bis 14-142). Die Übertragungseinheiten sind die aus dem AIChE Bubble-Tray Design Manual, $N_{G} = (0.776 + 4.57 h_w - 0.238 F_{va} + 104.8 Q_L/W_l)/\sqrt{Sc_G}$ und $N_L = 19700\sqrt{D_L}\,(0.4 F_{va} + 0.17)\,t_L$ (SI, mit $F_{va} = u_a\sqrt{\rho_V}$ auf der aktiven Fläche und $t_L = h_L A_a/Q_L$), oder für die Gasphase von Siebböden die von Chan und Fair, $k_G a = 316\sqrt{D_G}\,(1030 f - 867 f^2)/\sqrt{h_L}$ mit $h_L$ in mm und $f$ dem Anteil der Flutung aus der Bodenberechnung, $N_G = k_G a\,t_G$ mit $t_G = (1 - \phi_e) h_L A_a/(\phi_e Q_G)$. Die Klarflüssigkeitshöhe ist die von Bennett, $h_L = \phi_e [h_w + C (Q_L/W_l\phi_e)^{0.67}]$ mit der Schaumdichte $\phi_e = \exp(-12.55 K_s^{0.91})$ und $C = 0.5 + 0.438 e^{-137.8 h_w}$. Der Murphree-Bodenwirkungsgrad folgt aus dem Punktwirkungsgrad mit der Teilvermischungsbeziehung von Gerster et al. (Seader und Henley , Gleichungen 6-34 bis 6-36), mit der Péclet-Zahl $Pe = Z_L^2/(D_E t_L)$ und der AIChE-Wirbeldiffusivität $D_E = (3.93\times10^{-3} + 0.0171 u_a + 3.67 Q_L/W_l + 0.18 h_w)^2$. Ein langer Strömungsweg mit wenig Rückvermischung ergibt einen Murphree-Wirkungsgrad über 1 (das Beispiel von Seader erreicht 1.25), und die Kolonne verwendet ihn wie berechnet, begrenzt auf den Bereich zwischen 0.02 und 3. Bei einer Komponente, die die Stufe strippt (ihr Gleichgewichts-Dampfwert liegt unter dem Dampf, der von der Stufe darunter kommt), überschreitet ein Wirkungsgrad über 1 diesen Wert, und ab $y_{n+1}/(y_{n+1} - y^*)$ würde der Austrittsanteil negativ; die Löser begrenzen das Überschwingen auf die Hälfte des Gleichgewichtswerts, sodass Spurenkomponenten positiv bleiben. Die Klarflüssigkeitshöhe, die Übertragungseinheiten, der Punktwirkungsgrad, die Péclet-Zahl und der Murphree-Wirkungsgrad jedes Bodens stehen in den Stufenhinweisen des Eigenschaftenberichts.

###### Gepackte Stufen

Eine gepackte Stufe ist eine Scheibe des Betts mit der Höhe $H$ (ihre Stufenhöhe, die von der Berechnung auf die HETP gesetzt wird). Für jede Komponente liefert das Packungsmodell des Abschnitts (Onda, Billet und Schultes oder Rocha, Bravo und Fair) die HETP mit den Diffusivitäten und dem Strippfaktor dieser Komponente, die Scheibe enthält $n_j = H/\text{HETP}_j$ theoretische Stufen davon, und der äquivalente Murphree-Wirkungsgrad ergibt sich aus der umgekehrten Lewis-Beziehung, $E_j = (\lambda_j^{n_j} - 1)/(\lambda_j - 1)$ (gleich $n_j$ bei $\lambda_j = 1$), begrenzt auf den Bereich zwischen 0.02 und 1.

###### Diffusivitäten

Falls der Abschnitt der Einbauten sie nicht vorgibt, stammen die Gasdiffusivitäten von Fuller, Schettler und Giddings, $D_{AB} = 1.013\times10^{-2}\,T^{1.75}(1/M_A + 1/M_B)^{1/2}/[P (v_A^{1/3} + v_B^{1/3})^2]$, die mit der Regel von Wilke und Fairbanks zur Diffusivität jeder Komponente durch das Gemisch kombiniert werden, und die Flüssigkeitsdiffusivitäten von Wilke und Chang mit dem Gemisch als Lösungsmittel (Assoziationsfaktor 2.6, wenn Wasser mehr als die Hälfte der Mole stellt). Die Molvolumina am Siedepunkt sind Schätzungen nach Tyn und Calus aus dem kritischen Volumen, $V_b = 0.285 V_c^{1.048}$, und die Diffusionsvolumina nach Fuller werden zu 0.8 davon angenommen, sodass dies Werte in der richtigen Größenordnung sind; wer es besser machen will, gibt im Abschnitt gemessene Diffusivitäten ein. Die Wirkungsgrade jedes Durchlaufs und die endgültigen Komponentenwerte stehen im Eigenschaftenbericht der Kolonne.

##### Validierung

Die Bodenhydraulik gibt das Beispiel 11.11 von Towler und Sinnott wieder, den unteren Boden einer Aceton-Wasser-Kolonne (Tabelle [13](#tab:internals_towler)). Die Unterschiede ergeben sich aus den Diagrammablesungen des Buchs und aus seiner Rundung der Flächen (das Buch rundet die Nettofläche auf 0.44 m$^2$ und die Lochfläche auf 0.038 m$^2$).



<a id="tab:internals_towler"></a>



| Größe | Buch | DWSIM |
|:---|:---|:---|
| Strömungsparameter $F_{LV}$ | 0.14 | 0.137 |
| $K_1$ bei 0.5 m Abstand (Diagramm, Anpassung) | 0.075 | 0.078 |
| Flutgeschwindigkeit, m/s | 3.38 | 3.49 |
| Wehrüberfallhöhe $h_{ow}$, mm | 27 | 27.6 |
| $K_2$ bei 72 mm, Geschwindigkeit am Weeping-Punkt, m/s | 30.6, 14 | 30.6, 14.5 |
| Lochgeschwindigkeit, m/s | 29.7 | 30.3 |
| $C_0$, Trockendruckverlust $h_d$, mm | 0.84, 48 | 0.839, 50 |
| Gesamtdruckhöhe $h_t$, mm | 138 | 141 |
| Rückstau im Ablaufschacht $h_b$, mm | 221 | 223 |
| Verweilzeit im Ablaufschacht, s | 3.1 | 3.09 |
| Prozent der Flutung | 76 | 75 |
| Mitreißen $\psi$ | 0.018 | 0.016 |
| Durchmesser für 85 % Flutung, m | 0.77 | 0.74 |

Tabelle 13: Siebboden aus Beispiel 11.11 von Towler und Sinnott: 0.79 m Durchmesser, 0.5 m Abstand, 12 % Ablaufschacht, 50 mm Wehr, 5 mm Löcher bei 10 % der aktiven Fläche; Dampf 0.81 kg/s bei 0.72 kg/m$^3$, Flüssigkeit 4.06 kg/s bei 954 kg/m$^3$, $\sigma$ = 57 mN/m.



Die Übergangshöhe nach Kister und Haas stimmt mit der ersten Annahme des Auslegungsbeispiels von Kister überein (Abschnitt 6.5 von ): Mit Löchern von 0.5 Zoll, 10 % Lochfläche und 6.45 gpm pro Zoll Wehr beträgt der Wert für Wasser 0.937 Zoll im Buch und hier 0.950 Zoll.

Die Implementierung von Billet und Schultes gibt die durchgerechneten Beispiele von Seader und Henley wieder (Tabelle [14](#tab:internals_seader)). In Beispiel 6.15 gibt das Buch für die Pall-ähnlichen Ringe von 1.5 Zoll einen Holdup von 0.0128 an, während seine eigenen Gleichungen 6-97 und 6-101 mit den angegebenen Zahlen 0.0182 ergeben; die Übertragungseinheiten in der Tabelle wurden mit dem Holdup des Buchs geprüft, sodass die Gleichungen 6-132 und 6-133 für sich verglichen werden.



<a id="tab:internals_seader"></a>



| Größe | Buch | DWSIM |
|:---|:---|:---|
| Bsp. 6.12, Holdup von Hiflow-Ringen aus Metall, 50 mm, m$^3$/m$^3$ | 0.0637 | 0.0637 |
| Bsp. 6.12, Holdup von Montz B1-200, m$^3$/m$^3$ | 0.0722 | 0.0721 |
| Bsp. 6.14, Bialecki-Ringe aus Metall, 25 mm: Belastungsgeschwindigkeit, m/s | 1.46 | 1.463 |
| Bsp. 6.14, Flutgeschwindigkeit, m/s | 2.09 | 2.09 |
| Bsp. 6.14, Holdup am Belastungspunkt | 0.0440 | 0.0440 |
| Bsp. 6.14, Wandfaktor $K_W$ | 0.944 | 0.945 |
| Bsp. 6.14, Druckverlust trocken und berieselt, Pa/m | 281, 331 | 282, 332 |
| Bsp. 6.15, Verhältnis der Phasengrenzfläche $a_{Ph}/a$ | 0.242 | 0.242 |
| Bsp. 6.15, $H_L$, $H_G$, m | 0.26, 1.03 | 0.260, 1.031 |
| Bsp. 6.15, $H_{OG}$, HETP, ft | 3.96, 4.73 | 3.97, 4.75 |

Tabelle 14: Beispiele von Seader und Henley zu Billet und Schultes.



Für die Robbins-Route berechnet Beispiel 6.13 desselben Buchs 1 Zoll-IMTP aus Metall bei 70 % der Flutung und $F_{LV}$ = 0.092: Das GPDC-Diagramm ergibt 0.88 Zoll Wasser pro Fuß und die Herstellerdaten 0.63; Robbins ergibt 0.56, und der Flutpunkt nach Kister und Gill setzt die Flutgeschwindigkeit auf 2.58 m/s, verglichen mit den 8.5 ft/s (2.59 m/s), die das Buch aus dem Diagramm abliest.

Die Stufeneigenschaften werden der Kolonne genau so entnommen, wie das eigene Eigenschaftenprofil der Kolonne sie berechnet; ein Test am Beispiel der Extraktivdestillation prüft, dass jeder Boden zwischen dem Kondensator und dem Verdampfer beide Phasen mit physikalisch sinnvollen Dichten, Viskositäten und Oberflächenspannung führt und dass ein Siebbodenabschnitt, der auf 80 % Flutung ausgelegt ist, seine ungünstigste Stufe auf diesem Wert hat.

Die Gleichgewichtspunkte der Ventilböden geben das durchgerechnete Beispiel von Klein wieder (Ludwig Beispiel 8-41): Venturi-Ventile von 16 gauge mit vier Beinen aus Kohlenstoffstahl, $\rho_V = 1.91$ und $\rho_L = 31.0$ lb/ft$^3$, ergeben 3.06 ft/s am Gleichgewichtspunkt bei geschlossenem und 8.01 ft/s bei geöffnetem Ventil und einen Trockendruckverlust von 1.77 Zoll Flüssigkeitssäule, während die Ventile öffnen, den Belüftungsfaktor 0.61 bei $F_{va} = 1.04$. Das Glitsch-Verfahren gibt das eigene Auslegungsbeispiel des Handbuchs wieder (ein C$_3$-Splitter bei 20 Zoll Abstand, Dampf bei 2.75 und Flüssigkeit bei 29.33 lb/ft$^3$): $CAF_0$ 0.395 aus dem Diagramm, eine Auslegungsgeschwindigkeit des Ablaufschachts von 170 gpm/ft$^2$, 68.6 % der Flutung, ein Trockendruckverlust von 1.75 Zoll durch 534 V-1-Ventile, 3.88 Zoll insgesamt und ein Rückstau von 7.88 Zoll. Der Glockenboden gibt den obersten Boden aus Ludwigs Beispiel 8-36 wieder (die Vakuum-Endkolonne mit 6 ft Durchmesser, 129 Glocken von 3 7/8 Zoll auf 5.5 Zoll Teilung, 50 Schlitzen von 1/8 mal 1.5 Zoll, 0.5 Zoll statischem Verschluss): Mit der vom Werkzeug angelegten Glockenzahl (132) ergeben sich $h_{pc}$ 0.11 gegenüber 0.118 Zoll, $h_s$ 0.61 gegenüber 0.626 Zoll, $h_{ow}$ 0.10 gegenüber 0.099 Zoll, ein Gefälle von 0.09 gegenüber 0.12 Zoll und eine Summe von 1.37 gegenüber 1.50 Zoll; das Werkzeug findet, wie das Buch, die Schlitzöffnung auf der niedrigen Seite. Mit den modifizierten Dauphine-Beziehungen ergibt derselbe Boden $h_r$ 0.063, $h_{ra}$ 0.045 und $h'_s$ 0.031 Zoll wie das Buch, $C_w$ 0.18 gegenüber 0.16, einen Druckverlust der nassen Glocke innerhalb von 0.1 Zoll der 0.87 Zoll des Buchs und eine Summe innerhalb von 0.2 Zoll der 1.53 Zoll. Rocha, Bravo und Fair auf Mellapak 250Y bei totalem Rücklauf mit Eigenschaften ähnlich Cyclohexan / n-Heptan bei 1 atm ergibt einen F-Faktor bei Flutung von 2.5 Pa$^{0.5}$, 212 Pa/m und einen Holdup von 0.08 bei $F = 2$ sowie eine HETP von 0.41 m gegenüber der Faustregel von 0.50 m. Der Stoffübergang auf dem Boden gibt Beispiel 12 aus Perry’s Handbook wieder (Ethylbenzol-Styrol-Siebboden bei 74 % der Flutung): $N_G$ 1.51, $N_L$ 18.6 und ein Punktwirkungsgrad von 0.75 nach Chan und Fair. Beim Beispiel der Extraktivdestillation stellt die Rate-based-Kolonne ihre Wirkungsgrade in wenigen Durchläufen auf Werte derselben Größenordnung wie die von O’Connell ein.

##### Dynamisches Modell der Kolonne

Die Boden- und Packungsgeometrie, die die Berechnung auf die Stufen schreibt, ist die Grundlage, auf der das dynamische Modell der Kolonne läuft. Jede Stufe hat einen Inhalt (ein Stoffstrom, der bei seinem eigenen Druck und seiner eigenen Enthalpie entspannt wird), die Kondensatorstufe dient zugleich als Rücklaufbehälter (ihr Volumen ist die Kolonnenfläche mal der Bottom Spacing, ihre Flüssigkeit verlässt sie über die Wehrbeziehung, sodass eine kurze Ablaufschachtlänge (*Downcomer Length*) mit einer Ablaufschachthöhe (*Downcomer Height*) gleich der Totzone des Behälters eine Rücklaufleitung ergibt, deren Strom sanft auf den Behälterstand antwortet) und in der quasistationären Formulierung dient die Verdampferstufe zugleich als Sumpf (sie behält ihre Flüssigkeit, ihr Volumen ist die Stufenhöhe plus der Top Spacing, sie nimmt die Verdampferleistung auf und gibt das Sumpfprodukt ab, wie es ein Kettle- oder Thermosiphonverdampfer mit dem Kolonnensumpf tut). Die Stufenstände, der Sumpfstand, die Stufentemperaturen und die Dampf- und Flüssigkeitsströme, die jede Stufe nach oben und unten sendet, sind Eigenschaften der Kolonne (`Stage_LiquidLevel_i`, `Sump_LiquidLevel`, `Stage_Temperature_i`, `Stage_VaporFlow_i`, `Stage_LiquidFlow_i`), die ein Integrator überwachen und ein Regler lesen kann.

###### Quasistationärer Dampf

Wenn **Quasi-Steady Vapor** eingeschaltet ist, sind die Flüssigkeits-Holdups die Zustände und der Dampf nicht: Eine Stufe behält den Dampf, den ihr freies Volumen bei ihrem Druck fasst, und schickt den Rest innerhalb des Teilschritts nach oben, vom Sumpf bis zum Kopf, sodass eine Änderung der Verdampfung den Kondensator sofort erreicht, so wie es in einer realen Kolonne geschieht, in der die Laufzeit des Dampfes weit unter jeder Zeitkonstante der Flüssigkeit liegt. Der Kondensatorbehälter ist der einzige Druckzustand, beim Blasendruck seiner Flüssigkeit (knapp darüber), und jede Stufe darunter liegt beim Behälterdruck plus dem trockenen Druckverlust des Dampfes durch den Boden darüber und der Flüssigkeitshöhe auf diesem Boden, von oben nach unten, aus den Dampfströmen des vorigen Teilschritts. Die explizite Formulierung (die Option ausgeschaltet) integriert den Dampf-Holdup jedes Bodens gegen das druckgetriebene Strömungsgesetz, das bei einer realen Kolonne eine Zeitkonstante von Millisekunden hat und mit keinem Schritt laufen kann, den ein Benutzer wählen würde. Der Integrationsschritt wird in Teilschritte geteilt (**Time step discretization**); Teilschritte von einer Sekunde genügen, sobald der Dampf quasistationär ist, denn die Zeitkonstante der Flüssigkeit eines Bodens liegt in der Größenordnung von zehn Sekunden.

###### Anfangszustand

Der erste dynamische Schritt belegt die Holdups aus dem stationären Zustand: jede Stufe mit ihrer stationären Zusammensetzung und Temperatur, die Böden mit dem Stand, bei dem der stationäre Flüssigkeitsstrom über das Wehr geht, der Dampfraum voll beim Stufendruck, der Sumpf halb voll. Mit **Calibrate Tray Coefficients** wird der Koeffizient des trockenen Bodendruckverlusts jedes Bodens so gesetzt, dass der stationäre Dampfstrom seine Löcher beim stationären Stufendruckverlust durchströmt, und die Kolonne bleibt dann, wo sie ist, wenn sich nichts ändert, was bei jeder dynamischen Kolonne das Erste ist, was man prüft.

###### Anfahren aus einer leeren Kolonne

Mit **Start Empty** belegt der erste Schritt stattdessen eine leere Kolonne: einen Flüssigkeitsfilm mit der Zusammensetzung des Zulaufs auf jeder Stufe und im Sumpf (oder den **Initial Sump Level**), beim **Anfangsdruck** (*Initial Pressure*) (das Inertgaspolster) und bei der **Anfangstemperatur** (*Initial Temperature*), ohne Dampf und ohne Ströme. Der Lauf ist dann ein Anfahren, das vom Zeitplan so gesteuert wird, wie es ein Bediener tun würde: Zulauf ein, die Flüssigkeit fällt durch die Löcher der Böden, die der Dampf noch nicht trägt (**Tray Weeping**: der Öffnungsstrom der Klarflüssigkeitshöhe durch die Lochfläche, skaliert damit, wie weit der trockene Druckverlust des Dampfes unter 0.4 dieser Höhe liegt, der Weeping-Punkt nach Fair), die Verdampferleistung steigt als Rampe, sobald ihre Stufe bedeckt ist, der Dampf steigt auf und füllt den Behälter, der Rücklauf beginnt mit dem Behälterstand, die Kolonne wird vom Polster auf den Sollwert des Druckreglers aufgedrückt, und die Standregler werden durch Ereignisse von Hand auf Automatik umgeschaltet (die Eigenschaft `ManualOverride` des PID-Reglers; im Handbetrieb schreibt der Regler seinen Handausgang, standardmäßig null, auf das Ventil). Der **Minimum Pressure** ist der Druck, den der Behälter nicht unterschreiten kann, ein Inertgaspolster oder eine Entlüftung zur Atmosphäre; die **Coolant Temperature** verhindert, dass der Kondensator einem Holdup, der schon kälter ist als sein Kühlmittel, Wärme entzieht, und eine Stufe mit Wärmeleistung, die nur einen Flüssigkeitsfilm hält, erwärmt oder kühlt sich um höchstens 25 K pro Teilschritt. Sowohl das Anfahren als auch das Weeping brauchen den quasistationären Dampf. Die Benzol-Toluol-Kolonne der Fallbibliothek wird auf diese Weise aus einer leeren, kalten Kolonne in zwei Stunden simulierter Zeit in ihren stationären Auslegungszustand angefahren.

##### Umfang und Grenzen

Ventilböden verwenden den Trockendruckverlust nach Klein und die Erweiterung des Weeping-Punkts durch Bolles über den Gleichgewichtspunkt bei geschlossenem Ventil, mit der Flutgeschwindigkeit nach Fair oder nach Kister und Haas auf der offenen Ventilfläche, oder das Glitsch-Verfahren für einflutige V-1- und V-4-Ballast-Böden; die mehrflutige Aufteilung der Ablaufschachtflächen nach Glitsch und das Diagramm für den Bodenwirkungsgrad sind nicht enthalten. Glockenböden verwenden die Methode von Bolles mit rechteckigen oder trapezförmigen Schlitzen und alternativ die modifizierten Dauphine-Beziehungen mit der Korrektur für die nasse Glocke; die Gefällediagramme von Bolles nach Glockenabstand sind nicht enthalten, das Gefälle stammt aus der Gleichung von Davies, aus der sie gezeichnet wurden (oder vom Benutzer). Das Modell von Rocha, Bravo und Fair braucht die Wellenseite, die der Katalog für sechs Packungen enthält und für die übrigen schätzt; Gewebepackungen verwenden dieselben Gleichungen mit dem Faktor für die Oberflächenvergrößerung des Blechs. Die Rate-based-Kolonne ist ein Nichtgleichgewichtsmodell, das mit Komponentenwirkungsgraden arbeitet, die aus dem Stoffübergang auf jeder Stufe berechnet werden, wobei das Gleichgewicht an der Phasengrenze durch die K-Werte vorgegeben ist; sie löst weder die Zusammensetzungen an der Phasengrenze noch die Filmgleichungen eines Maxwell-Stefan-Modells, sodass die Kopplung zwischen den Strömen eines Mehrkomponentengemischs nicht abgebildet wird. Die Iteration mit dem Löser schreibt die O’Connell-Wirkungsgrade der Böden und das Druckprofil; sie dimensioniert die Abschnitte zwischen den Durchläufen nicht neu.

#### Blöcke für das Bedienertraining {#sec:ots_blocks}

Die Erweiterung Bedienertraining (*Operator Training*) fügt vier Blöcke für dynamische Anlagen hinzu, die ein Bediener von der Leitwarte aus fährt: den Durchlaufwärmeübertrager, die quasistationäre Kolonne, das Kälteanlagensystem und den Dampfdruck-Analysator (*Vapor Pressure Analyzer*). Sie gehören zum Operator Training Simulator (OTS), der Teil der Patreon-Edition für Premium+-Mitglieder ist, und funktionieren in jedem dynamischen Fließbild. Das Kälteanlagensystem und der Dampfdruck-Analysator werden vor jedem Schritt einer OTS-Sitzung aktualisiert, sodass sie bei einem dynamischen Lauf außerhalb einer Sitzung die Werte der letzten stationären Berechnung behalten. Die Blöcke öffnen denselben Editor, der ihre Eingaben und darunter ihre Ergebnisse auflistet.

##### Durchlaufwärmeübertrager

Der Durchlaufwärmeübertrager ist ein Rohrbündel- oder Kettle-Wärmeübertrager ohne Holdup, der über sein UA ausgelegt wird. Jede Seite lässt ihren Eintrittsstrom unverändert durch, sodass ein Ventil davor oder dahinter den Strom bestimmt, und der Wärmeübertrager gibt den Druck der nachfolgenden Ausrüstung an seinen Eintritt zurück. Er wurde für Gasstrecken entwickelt, in denen die kleinen Holdups gewöhnlicher Wärmeübertrager zwischen Ventilen den Strom zum Schwingen brachten.

###### Anschlüsse:

Side 1 Inlet und Side 1 Outlet, Side 2 Inlet und Side 2 Outlet. Im Betrieb Two Streams ist Seite 1 die heiße Seite, und sie gibt Wärme an Seite 2 ab. Im Betrieb Utility ist nur Seite 1 angeschlossen.

###### Zwei Ströme:

Die Wärmeleistung folgt der Effektivität-NTU-Beziehung im Gegenstrom. Der Wärmekapazitätsstrom jeder Seite ist ihre Enthalpieänderung zwischen den beiden Eintrittstemperaturen geteilt durch diese Differenz, sodass ein Gas, das kondensiert, oder eine Flüssigkeit, die siedet, mit ihrer latenten Wärme berücksichtigt wird:


\[
C_h = \frac{w_h\,[h_h(T_h) - h_h(T_c)]}{T_h - T_c}, \qquad
C_c = \frac{w_c\,[h_c(T_h) - h_c(T_c)]}{T_h - T_c}, \qquad
Q = \varepsilon\, C_{\min} (T_h - T_c)
\]




\[
\varepsilon = \frac{1 - e^{-\mathrm{NTU}(1 - C_r)}}{1 - C_r\, e^{-\mathrm{NTU}(1 - C_r)}}, \qquad
\mathrm{NTU} = \frac{UA\,(1 - f)}{C_{\min}}, \qquad
C_r = \frac{C_{\min}}{C_{\max}}
\]


wobei $f$ die Verschmutzung ist. Wenn Seite 1 nicht heißer ist als Seite 2, ist die Wärmeleistung null.

###### Utility:

Der Strom tauscht Wärme mit einem Hilfsmedium bei einer festen Temperatur $T_u$ aus, etwa einem siedenden Kältemittel in einem Kettle oder einem Heizmedium, und er kann diese Temperatur nicht überschreiten:


\[
Q_{\max} = w\,[h(T) - h(T_u)], \qquad
Q = Q_{\max}\left[1 - e^{-UA(1-f)(T - T_u)/Q_{\max}}\right] a
\]


wobei $a$ die Verfügbarkeit des Hilfsmediums ist. Ein Temperaturregler kann die Wärmeleistung über Duty Demand begrenzen, wie es das Kältemittelventil eines Kühlers tut. Solange nichts in Duty Demand schreibt, ist die Wärmeleistung nicht begrenzt. Ein Kälteanlagensystem, das den Wärmeübertrager als Mitglied aufführt, schreibt in jedem Schritt seine Verdampfungstemperatur in die Utility Temperature.







| **Eingang** | **Standard** | **Beschreibung** |
|:---|:---|:---|
| Service | Two Streams | Two Streams oder Utility |
| UA | 50000 W/K | Gesamtkoeffizient mal Fläche |
| Fouling | 0 | Das verwendete UA ist UA (1 $-$ Fouling), von 0 bis 0.95 |
| Druckverlust (*Pressure Drop*) 1, 2 | 0 | Jeder Seite |
| Utility Temperature | $-$<!-- -->34 $^\circ$C | Betrieb Utility |
| Duty Demand | nicht begrenzt | Betrieb Utility: die höchste Wärmeleistung, die das Hilfsmedium aufnimmt |
| Availability | 1 | Betrieb Utility: 1 normal, 0 ausgefallen |



Die Ergebnisse sind die Wärmeleistung Duty (positiv, wenn Wärme von Seite 1 abgegeben wird) und die Effektivität (Effectiveness).

##### Quasistationäre Kolonne

Die quasistationäre Kolonne ist eine Bodenkolonne für eine dynamische Anlage, ein Absorber oder ein Absorber mit Verdampfer, die DWSIM von Zeit zu Zeit rigoros löst. Eine private Kopie der Kolonne, mit dem Naphtali-Sandholm-Löser für einen Absorber und dem Inside-Out-Löser mit einem Verdampfer, wird in jedem Refresh Interval simulierter Zeit aus den aktuellen Zuläufen erneut gelöst, oder früher, wenn sich der gesamte Zulauf, der Kopfdruck oder die Verdampferleistung um mehr als 5 % ändern (jedoch nicht öfter als alle 5 s). Die Lösung läuft außerhalb des Integrationsthreads, sodass die Anlage weiterläuft, während die Kolonne gelöst wird. Zwischen den Lösungen teilt jeder Schritt jede Komponente der Zuläufe mit den Anteilen der letzten Lösung auf den Kopfdampf und das Sumpfprodukt auf, und die Austritte folgen einer neuen Lösung mit einer Verzögerung erster Ordnung, der Zeitkonstante (*Time Constant*), die die Trägheit der Böden darstellt.

###### Anschlüsse:

vier Zuläufe, jeder auf die Stufe, die Feed Stages für ihn angibt (0 ist der oberste Boden), der Kopfdampfaustritt und der Sumpfaustritt.

###### Kondensator, Behälter und Sumpf:

Der Kondensator und der Rücklaufbehälter liegen nicht in der Kolonne. Der Kopfdampf geht zum eigenen Behälter der Anlage, und der Rücklauf kommt als Zulauf auf die oberste Stufe zurück. Wenn Sie eine Wärmeleistung des Kondensators (*Condenser Duty*) vorgeben, entzieht die Kolonne dem Kopfdampf diese Wärme, bevor er sie verlässt, ohne Holdup, sodass ein Temperaturregelkreis am Behälter sie stellen kann, und die Condenser Coolant Temperature verhindert, dass der Kopfdampf unter die Kühlmitteltemperatur abgekühlt wird. Wenn Sie ein Sump Volume vorgeben, fließt das Sumpfprodukt in einen Sumpf unter den Böden: Der Sumpfaustritt führt das, was das Ventil dahinter abzieht, beim Sumpfdruck plus der Flüssigkeitshöhe, und der Sumpfstand steigt und fällt mit der Differenz.

###### Druck:

In einem dynamischen Lauf übernimmt die Kolonne ihren Kopfdruck vom Kopfaustrittsstrom, den der nachfolgende Behälter schreibt, und gibt jedem Zulauf den Druck seiner Stufe.

###### Verdampfer:

Wenn Sie Reboiler auf Yes setzen, wird die unterste Stufe zu einem Verdampfer, und die Kolonne wird als Absorber mit Verdampfer gelöst. Der Verdampfer erhält die Wärmeleistung seines Heizventils, die die Maximum Duty mal Heating Valve Opening mal Heating Availability ist, sodass ein Temperaturregelkreis die Öffnung stellt, und die Störung Heating medium loss senkt die Verfügbarkeit. Wenn eine stationäre Berechnung mit einer Steady Bottom Temperature läuft, erreicht die Kolonne diese Temperatur und dimensioniert das Heizventil: Wenn die Maximum Duty null ist, wird sie das Doppelte der gefundenen Wärmeleistung, und die Öffnung nimmt den Wert an, der diese Wärmeleistung ergibt. Wenn Sie den Verdampfer ein- oder ausschalten, verwirft die Kolonne ihre letzte Lösung und löst von Grund auf neu.

###### Böden ohne Flüssigkeit:

Wenn der Rücklauf ausfällt, laufen die Böden zwischen dem Kopf und dem nächsten Zulauf darunter trocken, und ein rigoroser Löser kann Böden ohne Flüssigkeit nicht lösen. Die Kolonne löst dann nur den Abschnitt darunter, mit den trockenen Böden bei der Temperatur des Dampfes, der durch sie strömt, und der Status gibt an, welche Stufen trocken sind. Mit einem Verdampfer hält die Kolonne, wenn dieser Abschnitt bei der aktuellen Wärmeleistung scheitert, die aktuelle Sumpftemperatur, die der Sumpftemperaturregelkreis dann verschiebt.







| **Eingang** | **Standard** | **Beschreibung** |
|:---|:---|:---|
| Stages | 10 | Böden, einschließlich des Verdampfers |
| Reboiler | No | Yes macht die unterste Stufe zu einem Verdampfer |
| Feed Stages | 0,9 | Stufe jedes Eintritts, durch Kommas getrennt |
| Top Pressure, Druckverlust (*Pressure Drop*) | 20 bar, 0.2 bar | Für die stationäre Berechnung |
| Refresh Interval | 20 s | Simulierte Zeit zwischen den Lösungen |
| Zeitkonstante | 120 s | Verzögerung der Austritte nach einer Lösung |
| Steady Bottom Temperature | 0 (aus) | Sumpftemperatur der stationären Berechnung |
| Maximum Duty | 0 | Verdampferleistung bei vollständig geöffnetem Ventil |
| Heating Valve Opening | 50 % | Wird vom Sumpftemperaturregelkreis gestellt |
| Heating Availability | 1 | 1 normal, 0 ausgefallen |
| Wärmeleistung des Kondensators | 0 (keine) | Dem Kopfdampf entzogene Wärme |
| Condenser Coolant Temperature | 0 (keine Grenze) | Niedrigste Temperatur des Kopfdampfes |
| Sump Volume, Height, Initial Level | 0, 1 m, 0.5 m | Der Sumpf unter den Böden |
| Solver | automatic | Der Löser der privaten Kolonne |
| Stoffdatenpaket (*Property Package*) | automatic | Das Stoffdatenpaket des ersten Zulaufs, wenn leer |



Die Ergebnisse sind die Kopf- und Sumpftemperatur, die Verdampferleistung, die Kopfdampf- und Sumpfströme, die angewendete Kondensatorleistung, der Sumpfstand, die Temperatur jeder Stufe, die Zeit der letzten Lösung und der Status der Kolonne. Die Kolonne speichert ihre letzte Lösung in der Simulationsdatei, sodass eine Anlage, die Sie laden, von dieser Lösung aus startet.

##### Kälteanlagensystem

Das Kälteanlagensystem ist ein mechanisches Kälteanlagenpaket (Schraubenverdichter, Kondensator und Sammler), so wie der Prozess es sieht. Die Verdampfer, die es versorgt, nehmen Wärme bei der Verdampfungstemperatur auf, und solange die laufenden Verdichter die Last tragen können, bleibt diese Temperatur auf ihrem Auslegungswert. Wenn die Last höher ist als das, was sie tragen, weil ein Verdichter auslöst oder der Prozess mehr Wärme einbringt, erwärmt sich das Kältemittel in den Kettles, und die Verdampfungstemperatur steigt:


\[
\frac{dT_{\mathrm{evap}}}{dt} = \frac{Q_{\mathrm{load}} - n_{\mathrm{running}}\,Q_{\mathrm{compressor}}}{C_{\mathrm{inventory}}}
\]


sodass die Verdampfer Wärmeleistung verlieren, bis Last und Kapazität wieder übereinstimmen. Wenn ein Verdichter wieder anläuft, fällt die Temperatur auf dieselbe Weise. Sie bleibt zwischen dem Auslegungswert und 15 $^\circ$C.

Der Block hat keine Anschlüsse. Members listet, durch Kommas getrennt, die Tags der versorgten Einheiten auf: Durchlaufwärmeübertrager im Betrieb Utility und quasistationäre Kolonnen mit einem Kondensator. Vor jedem Schritt addiert der Block deren Wärmeleistungen als Last und schreibt die Verdampfungstemperatur in ihre Utility Temperature oder Condenser Coolant Temperature.







| **Eingang** | **Standard** | **Beschreibung** |
|:---|:---|:---|
| Members |  | Tags der versorgten Einheiten |
| Compressors Installed | 2 | Von 1 bis 6 |
| Compressor $i$ Running | 1, 0 | 1 lässt den Verdichter laufen, 0 hält ihn an |
| Capacity per Compressor | 820 kW | Bei der Auslegungs-Verdampfungstemperatur |
| Design Evaporating Temperature | $-$<!-- -->34 $^\circ$C |  |
| Inventory Heat Capacity | 7.5 MJ/K | Kältemittel in den Kettles und Rohrleitungen |



Die Ergebnisse sind die Verdampfungstemperatur, die Kältelast und die Kapazität sowie die Anzahl der laufenden Verdichter. Die Frontplatte des Blocks hat Start- und Stopptasten für jeden Verdichter. Die Störung Refrigeration compressor trip hält einen Verdichter an, und der Auszubildende kann ihn erst wieder starten, nachdem der Ausbilder die Störung zurückgesetzt hat.

##### Dampfdruck-Analysator

Der Dampfdruck-Analysator (*Vapor Pressure Analyzer*) ist ein Online-Analysator an einem Produktstrom, etwa der, der den Dampfdruck des C5+ oder des LPG einer Gasaufbereitungsanlage überwacht. Einmal pro Zyklus nimmt er die Zusammensetzung des Stroms auf, bestimmt dessen Blasendruck bei der Referenztemperatur und hält das Ergebnis bis zum nächsten Zyklus, wie es ein Probenahme-Analysator oder ein Laborergebnis tut. Das Ergebnis ist der wahre Dampfdruck bei der Referenztemperatur, und es ist nicht der Reid-Dampfdruck des Standardtests. Ein Messumformer liest die Eigenschaft Dampfdruck (*Vapor Pressure*) des Blocks, sodass der Analysator Alarme, Trends und die Ziele einer Übung speisen kann.

Der Block hat keine Anschlüsse: Sample Stream nimmt das Tag des Stroms auf, den er beprobt.







| **Eingang** | **Standard** | **Beschreibung** |
|:---|:---|:---|
| Sample Stream |  | Tag des beprobten Stroms |
| Reference Temperature | 37.8 $^\circ$C | 100 $^\circ$F |
| Zykluszeit (*Cycle Time*) | 180 s | Das Ergebnis ändert sich einmal pro Zyklus |



