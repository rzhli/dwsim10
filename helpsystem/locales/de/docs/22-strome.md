# Ströme

#### Stoffstrom

Der Stoffstrom stellt einen Materiefluss dar, der in Grundoperationen des Fließbildes eintritt, sie verlässt oder zwischen ihnen fließt. Sein thermodynamischer Zustand wird durch eine Flash-Berechnung bestimmt, deren Typ aus den folgenden Optionen gewählt wird:

- Temperatur und Druck

- Druck und Enthalpie

- Druck und Entropie

- Druck und Dampfanteil

- Temperatur und Dampfanteil

Die gewählte Flash-Spezifikation legt fest, welche beiden intensiven Zustandsgrößen vorgegeben werden müssen. DWSIM berechnet daraus die übrigen thermodynamischen Eigenschaften:

- Temperatur: Temperatur des Stroms

- Druck: absoluter Druck des Stroms

- Enthalpie: spezifische Enthalpie des Stroms

- Entropie: spezifische Entropie des Stroms

- Molanteil (Dampfphase) (*Molar Fraction (Vapor Phase)*): Stoffmengenanteil der Dampfphase des Stroms

###### Zusammensetzung

Die Zusammensetzung des Stroms kann auf jeder der folgenden Bezugsgrößen angegeben werden: Stoffmengenanteil, Massenanteil, Molenstrom, Massenstrom, Volumenanteil der Standardflüssigkeit, Molalität oder Molarität. Die Zusammensetzung und die Zustandsgrößen eines Stoffstroms sind nur dann editierbar, wenn er keine vorgelagerte Verbindung hat, das heißt, wenn er als Zulauf des Fließbildes dient und nicht als Austritt einer Grundoperation. Wenn ein Strom seine Eigenschaften von einer vorgelagerten Grundoperation erhält, wird er schreibgeschützt: Alle seine Eigenschaften werden dann von diesem vorgelagerten Block berechnet.

Wenn Sie die Zusammensetzung als Stoffmengen- oder Massenanteile angeben, müssen die Werte die Summe eins ergeben. DWSIM normiert die Eingabe erst, nachdem der Benutzer auf die Schaltfläche „Apply / Commit Changes“ geklickt hat.

Die Eingabeoptionen Molarität und Molalität sind für Elektrolytsimulationen gedacht. Bei der Molarität werden die Mengen der gelösten Stoffe in Mol und das Volumen des Lösungsmittels in Litern eingegeben. Bei der Molalität werden die Mengen der gelösten Stoffe in Mol und die Masse des Lösungsmittels in Kilogramm eingegeben.

###### Durchfluss

Es muss mindestens eine Angabe zum Durchfluss (Massen-, Mol- oder Volumenstrom) vorgegeben werden. Die beiden übrigen werden aus der Zustandsgleichung berechnet, sobald Temperatur und Druck bekannt sind. Wenn die Zusammensetzung als einzelne Molen- oder Massenströme der Komponenten angegeben wird, ergibt sich der gesamte Strom aus deren Summe. Wenn die Zusammensetzung als Anteile angegeben wird, muss auf der Ebene des Stroms ein separater Gesamtstrom vorgegeben werden.

##### Berechnungsmethode

Sobald die erforderlichen Zustandsgrößen, die Zusammensetzung und der Durchfluss vorgegeben sind, wird der Stoffstrom in der folgenden Reihenfolge gelöst:

1.  Eine Phasengleichgewichtsberechnung (Flash) bestimmt die Anzahl der Phasen und die Verteilung jeder Komponente auf diese Phasen.

2.  Thermodynamische Eigenschaften und Transporteigenschaften jeder Phase (Dichte, Enthalpie, Viskosität usw.) werden mit dem gewählten Stoffdatenpaket einzeln berechnet.

3.  Die Eigenschaften des Gesamtgemisches werden als nach den Phasenanteilen gewichtete Mittelwerte der Eigenschaften der einzelnen Phasen berechnet.

Standardmäßig wird ein Temperatur-Druck-Flash (TP-Flash) durchgeführt, in der Simulationskonfiguration kann aber eine andere Spezifikation (z. B. Druck–Enthalpie) gewählt werden. Wenn der Strom im schreibgeschützten Modus ist (d. h. wenn er der Austritt einer vorgelagerten Grundoperation ist), wird der Flash-Typ durch die Parameter bestimmt, die diese Operation vorgibt; in den meisten Fällen ist das ebenfalls ein TP-Flash.

###### Überschreiben der Gleichgewichtsphase

Sie können die Gleichgewichtsphase überschreiben, indem Sie die Eigenschaft **Phase erzwingen** (*Force Phase*) auf den gewünschten Wert setzen (*Globale Definition*, *Dampf*, *Flüssigkeit* oder *Feststoff*). *Globale Definition* ist standardmäßig ausgewählt und liest den Wert aus den Einstellungen des Fließbildes. Die Standardeinstellung der Eigenschaft für das gesamte Fließbild ist *Nicht erzwingen*.

Wenn diese Eigenschaft auf einen der Phasennamen gesetzt ist (*Dampf*, *Flüssigkeit* oder *Feststoff*), wird die Gleichgewichtsberechnung übergangen, und alle Komponenten werden mit derselben Zusammensetzung wie das Gemisch in die gewählte Phase gelegt.

##### Ausgabeparameter

Die folgenden Größen werden berechnet:

- Verteilung der Komponenten auf die Phasen. Über die Auswahlliste Basis der Zusammensetzung können die Zusammensetzungen entweder als Stoffmengen- oder als Massenanteile angezeigt werden.

- Phaseneigenschaften: spezifische Enthalpie, spezifische Entropie, Molmasse, Dichte, Volumenstrom bei T und P, molarer und massebezogener Phasenanteil, Kompressibilitätsfaktor, Wärmekapazität bei konstantem Druck (Cp), Cp/Cv, Wärmeleitfähigkeit, Oberflächenspannung (nur Flüssigphase), kinematische Viskosität, dynamische Viskosität.

- Gemischeigenschaften: spezifische Enthalpie, spezifische Entropie, Molmasse, Dichte, Wärmeleitfähigkeit.

Wenn die Einstellung des Flash-Algorithmus „Calculate bubble and dew points at stream conditions“ aktiviert ist, werden diese Punkte auch im Abschnitt „Gemisch“ der Eigenschaften angezeigt.

#### Energiestrom

Der Energiestrom stellt eine Rate der Energieübertragung (Leistung) dar, die in die Systemgrenze der Simulation eintritt oder sie verlässt. Er übermittelt Wärmeleistungen, Wellenarbeit oder elektrische Leistung, die von Grundoperationen verbraucht oder erzeugt werden. Weil DWSIM stationäre Bilanzen löst, wird der Energiestrom als Leistung (Energie pro Zeiteinheit) und nicht als gesamte Energiemenge vorgegeben.

Der Leistungswert wird entweder vom Benutzer direkt vorgegeben (z. B., um einem Erhitzer eine feste Wärmeleistung aufzuprägen) oder von der angeschlossenen Grundoperation als Ergebnis ihrer Energiebilanz berechnet.

###### Eingabeparameter

Energie: Energie pro Zeiteinheit (Leistung), die der Strom darstellt;

###### Ausgabeparameter

Für dieses Objekt gibt es keine Ausgabeparameter.

