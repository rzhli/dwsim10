# Dynamische Eigenschaften der Grundoperationen

Zusätzlich zu den eigenen Blöcken der dynamischen Simulation (Anzeigen, Regler) stellen viele Standard-Grundoperationen erweiterte dynamische Eigenschaften bereit, wenn das Fließbild im dynamischen Modus läuft. Diese Eigenschaften steuern physikalische Phänomene wie die thermische Masse der Wand, den Wärmeaustausch mit der Umgebung, die Rotationsträgheit und das Fouling. Dieser Abschnitt beschreibt die dynamischen Erweiterungen, die für jede Kategorie von Grundoperationen zur Verfügung stehen.

#### Tank

Der Tank unterstützt jetzt eine rigorose Energiebilanz mit Wärmeverlust an die Umgebung und einen Modus „geschlossener Tank“ mit Verfolgung des Drucks im Dampfraum. Die folgenden dynamischen Eigenschaften stehen zur Verfügung:

- **Closed Tank**: Wenn diese Option aktiviert ist, wird der Tank als dichter Behälter modelliert. Der Druck wird aus dem Volumen-Temperatur-Flash des angesammelten Inhalts berechnet, statt auf Atmosphärendruck festgelegt zu sein.

- **Ambient Temperature** und **Ambient UA Product**: Wenn UA \> 0 ist, wird der Wärmeaustausch mit der Umgebung als $Q_{amb}=UA\,(T_{amb}-T_{fluid})$ berechnet und in jedem Zeitschritt zur Energiebilanz addiert.

- **Betriebsdruck** (*Operating Pressure*): gibt den aktuellen Innendruck an (im Modus „offener Tank“ nur lesbar; im Modus „geschlossener Tank“ aus dem Flash berechnet).

#### Behälter (Abscheider)

Das dynamische Behältermodell wurde korrigiert: Für die Berechnung des Flüssigkeitsanteils und des Massenstroms verwendet es jetzt den Akkumulationsstrom (statt des gemischten Stroms), sodass die Phasenverfolgung während Transienten konsistent ist. Die Differentialgleichung der Wandtemperatur enthält jetzt im Nenner den richtigen Zeitschritt und die thermische Masse der Wand.

#### Erhitzer und Kühler

Erhitzer und Kühler haben dieselben dynamischen Erweiterungen:

- **Wall Thermal Mass** (J/K): Wenn ein Wert größer als null gesetzt ist, überträgt die Wärmequelle ihre Energie nicht mehr direkt an das Fluid. Stattdessen erwärmt die Quelle die Wand, und die Wand tauscht über eine interne UA-Kopplung Wärme mit dem Fluid aus, was eine realistische thermische Verzögerung einführt.

- **Wall Temperature** (K): die aktuelle Wandtemperatur, die in jedem Zeitschritt durch die Differentialgleichung $\frac{dT_{wall}}{dt}=\frac{Q_{source}+Q_{amb}-Q_{fluid}}{M_{wall}\,c_{p,wall}}$ aktualisiert wird.

- **Ambient Temperature** und **Ambient UA Product**: Wärmeaustausch mit der Umgebung, identisch mit dem Tankmodell.

#### Ventil {#sec:valve-dynamics}

Das Ventil bildet jetzt die Dynamik des Stellantriebs und die Erkennung von Kavitation ab:

- **Actuator Time Constant** (s): ersetzt die diskrete Verzögerungswarteschlange durch eine Verzögerung erster Ordnung. Die tatsächliche Öffnung bewegt sich nach $OP(t+\Delta t)=OP+\left(OP_{target}-OP\right)\left(1-e^{-\Delta t/\tau}\right)$ auf den Zielwert zu.

- **Opening Setpoint** (%): die Zielöffnung des Ventils für die Verzögerung des Stellantriebs.

- **Liquid Pressure Recovery Factor** ( $F_{L}$ ): wird für die Erkennung von Kavitation nach IEC 60534 verwendet.

- **Cavitation Alarm**: wird auf True gesetzt, wenn der Druckverlust $F_{L}^{2}(P_{1}-P_{v})$ überschreitet.

Wenn der Strom, der in ein Ventil eintritt oder es verlässt, im dynamischen Modus seinen Durchfluss hält, berechnet das Ventil den Druck auf seiner anderen Seite. Wenn die Option **Dynamischer Modus: vorgegebene Durchflüsse mit der vollständigen Ventilgleichung lösen** (*Dynamic mode: solve flow specs with the full valve equation*) aktiviert ist, ermittelt das Ventil diesen Druck, indem es dieselbe Gleichung invertiert, die es verwendet, wenn beide Drücke bekannt sind, einschließlich der Grenzen für kritische Strömung nach IEC 60534. Wenn der Austrittsstrom mehr Durchfluss verlangt, als das Ventil bei kritischer Strömung durchlässt, bricht der Lauf mit einer Meldung ab, die den größten Durchfluss angibt, den das Ventil durchlassen kann. Wenn die Option deaktiviert ist, verwendet das Ventil die vereinfachten Formen früherer Versionen, die kritische Strömung nicht berücksichtigen. Bei neuen Ventilen und bei den Ventilen, die der Dynamik-Assistent (*Dynamics Wizard*) auslegt, ist die Option aktiviert. Wenn eine Datei geöffnet wird, die mit einer früheren Version gespeichert wurde, bleibt die Option bei ihren Ventilen deaktiviert, damit die Datei dieselben Ergebnisse liefert wie zuvor. Die Option befindet sich im Editor des Ventils und ist in den Berechnungsmodi Kv und Cv verfügbar.

Wenn ein Ventil im Modus Kv oder Cv im stationären Zustand die Grenze der kritischen Strömung erreicht, ist der Austrittsdruck, den es berechnet, der Druck, bei dem die Strömung kritisch wird, und DWSIM zeigt eine Warnung an, weil ein niedrigerer Druck stromabwärts denselben Durchfluss durchlässt.

#### Wärmeübertrager

Der dynamische Wärmeübertrager (*Heat Exchanger*) fügt das Wachstum des Foulings und die thermische Masse der Wand hinzu:

- **Fouling Rate**: Wachstumsrate des Foulingwiderstands, linear (m2.K/kW je Sekunde). Der aktuelle Foulingwiderstand nimmt in jedem Schritt zu: $R_{f}(t)=R_{f}(t-\Delta t)+\dot{R}_{f}\,\Delta t$ . Der effektive Gesamtkoeffizient wird zu $U_{eff}=1/(1/U_{clean}+R_{f})$ .

- **Wall Thermal Mass** (J/K) und **Wall Temperature** (K): Wenn die thermische Masse der Wand \> 0 ist, wird der Wärmeübergang in zwei Widerstände aufgeteilt (heißes Fluid zur Wand, Wand zum kalten Fluid), und die Wandtemperatur entwickelt sich dynamisch zwischen den beiden Fluiden.

#### Pumpe, Verdichter und Expander

Diese drei Grundoperationen für rotierende Maschinen waren im dynamischen Modus bisher auf die Delegation an die stationäre Berechnung beschränkt und haben jetzt vollständige dynamische Modelle mit Stoffakkumulation, Druckverfolgung und Rotationsträgheit:

- **Volumen** (*Volume*): das innere Gehäusevolumen, das für den Akkumulationsstrom und den Druck-Volumen-Flash verwendet wird.

- **Rotational Inertia** ( $J$ , kg.m2): Trägheitsmoment der rotierenden Einheit (Motor/Generator plus Laufrad/Rotor). Wenn der Wert \> 0 ist, läuft die Drehzahl nach $J\,d\omega/dt=\pm\tau_{motor}$ auf den Zielwert hoch, statt sich augenblicklich zu ändern.

- **Current Speed** und **Target Speed** (RPM): aktuelle Drehzahl und Soll-Drehzahl.

- **Motor Torque** / **Generator Torque** (N.m): verfügbares antreibendes oder bremsendes Drehmoment.

- **Surge Flow Fraction** und **Surge Alarm** (nur Verdichter): Wenn der Volumenstrom unter den festgelegten Anteil des Auslegungsstroms fällt, wird der Pumpalarm auf True gesetzt.

#### Strenge Destillationskolonne

Das dynamische Modell der rigorosen Kolonne enthält die folgenden neuen Fähigkeiten:

- **Souders-Brown Coefficient** ( $C_{SB}$ , m/s): Wenn der Wert \> 0 ist, werden in jedem Zeitschritt für jeden Boden Prüfungen auf Fluten und auf Weinen (Durchregnen) aktiviert. Fluten wird erkannt, wenn die Dampfgeschwindigkeit $v_{flood}=C_{SB}\sqrt{(\rho_{L}-\rho_{V})/\rho_{V}}$ überschreitet; Weinen wird erkannt, wenn sie unter 10 % der Flutgeschwindigkeit fällt.

- **Flooding Alarm** und **Weeping Alarm**: boolesche Anzeigen, die gesetzt werden, wenn eine Stufe die jeweilige Grenze überschreitet.

- **Apply Murphree Efficiency**: Wenn diese Option aktiviert ist, wird der Murphree-Wirkungsgrad (*Murphree Efficiency*) jedes Bodens im dynamischen Modus auf den Dampfstrom angewendet, wodurch der effektive Stoffübergang proportional verringert wird.

- **Time Step Discretization**: Anzahl der internen Teilschritte je Integrationsschritt, was eine feinere Auflösung der steifen Kolonnendynamik erlaubt.

#### Shortcut-Destillationskolonne

Die Shortcut-Kolonne (*Shortcut Column*) unterstützt jetzt den dynamischen Modus mit getrennten Akkumulationsvolumina für Kondensator und Verdampfer. Die stationäre Berechnung nach Fenske, Underwood und Gilliland wird zur Initialisierung verwendet; die folgenden Zeitschritte verfolgen die Bestände von Kondensator und Verdampfer unabhängig voneinander und tauschen in jedem Schritt Dampf (aufwärts) und Rücklaufflüssigkeit (abwärts) aus. Verfügbare dynamische Eigenschaften:

- **Condenser Volume** und **Reboiler Volume** (m3): Flüssigkeitsinhalt des Rücklaufbehälters und des Verdampfersumpfs.

- **Condenser UA** und **Reboiler UA** (W/K): Wärmeübertragungskapazität jedes Wärmeübertragers.

#### Filter

Der Filter unterstützt jetzt das dynamische Wachstum des Filterkuchens und periodische Rückspülzyklen:

- **Cake Mass** (kg): angesammelte Masse des Filterkuchens, die in jedem Schritt wie $\Delta m_{cake}=W_{solids}\,\eta\,\Delta t$ wächst, wobei $\eta$ der Abscheidegrad ist.

- **Backwash Interval** und **Backwash Duration** (s): Wenn das Intervall \> 0 ist, wechselt der Filter zwischen Filtration und Rückspülung. Während der Rückspülung wird der Kuchen entfernt, und der Filtratstrom stoppt.

Der Filtratstrom wird nach dem Gesetz von Darcy aus der aktuellen Kuchenmasse, dem spezifischen Kuchenwiderstand und dem Widerstand des Filtermediums berechnet.

#### Komponententrenner

Der Komponententrenner (*Component Separator*) unterstützt jetzt den dynamischen Modus mit internem Holdup. Der Stoff sammelt sich in einem Volumen an, das mit der Eigenschaft **Volumen** (*Volume*) festgelegt wird, und die Abscheideanteile der Komponenten werden in jedem Zeitschritt auf den angesammelten Inhalt angewendet.

#### Feststoffabscheider

Der Feststoffabscheider (*Solids Separator*) unterstützt jetzt den dynamischen Modus mit Feststoff-Holdup und chargenweiser Entleerung:

- **Solids Holdup** (kg): aktuell angesammelte Feststoffmasse, die entsprechend dem konfigurierten Abscheidegrad wächst.

- **Maximum Solids Holdup** (kg): Wenn der Wert \> 0 ist, sammeln sich die Feststoffe an, bis das Maximum erreicht ist; dann wird eine chargenweise Entleerung ausgelöst, und der Holdup wird auf null zurückgesetzt. Bei 0 erfolgt die Entleerung kontinuierlich.

