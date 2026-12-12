# Das Fenster

Die Eingaben stehen links und die Ergebnisse rechts. **Neue Studie** (*New study*), **Studie laden** (*Load study*) und **Studie speichern** (*Save study*) befinden sich oben. Eine Studie enthält alles, was das Fenster zeigt (Zusammensetzung, Charakterisierung, Experimente mit ihren Messtabellen, Gewichte und das angepasste Fluid), in einer Datei mit der Erweiterung `.dwpvt`. Eine Studie mit dem Namen des Fließbildes, die daneben gespeichert ist, wird geladen, wenn sich das Fenster öffnet.

Temperaturen, Drücke und Dichten werden im Einheitensystem des Fließbildes angezeigt. Die anderen Größen haben die Einheit in ihrer Beschriftung.

#### Fluid und Charakterisierung

Zustandsgleichung:  
Peng-Robinson, Peng-Robinson 1978 oder Soave-Redlich-Kwong, immer mit Volumentranslation.

Lagerstättentemperatur:  
die Temperatur der Experimente, die keine eigene angeben.

Schwerende:  
der Name, die Menge, die Molmasse und die spezifische Dichte der letzten Fraktion des Berichts. Die Menge steht in der Basis der Zusammensetzung.

Verteilungsform und kleinste Molmasse:  
die beiden Parameter der Gammaverteilung der Molmasse, die das Schwerende aufteilt. Eine Form von 1 ist die Exponentialverteilung, die übliche Wahl, wenn der Bericht keine erweiterte Analyse enthält. Der Standardwert der kleinsten Molmasse ist 90 g/mol für ein C7+.

Letzte Kohlenstoffzahl der Aufteilung:  
Die Fraktionen reichen von der ersten Kohlenstoffzahl des Schwerendes bis zu dieser, und die letzte Fraktion enthält den Rest.

Pseudokomponenten des Schwerendes:  
die Anzahl der Gruppen, zu denen die Fraktionen zusammengefasst werden. Bei Null bleibt jede Fraktion erhalten. Fünf ist eine übliche Wahl für Prozess- und Lagerstättenarbeiten.

Kritische Eigenschaften der Fraktionen:  
Kesler-Lee, Twu oder Riazi-Daubert.

Wechselwirkungskonstante von Methan:  
die Konstante der Regel, die den Wechselwirkungsparameter von Methan mit jeder schweren Fraktion liefert. Der empfohlene Wert ist 0.18, und bei Null haben diese Paare keine Wechselwirkungsparameter.

Viskositätsmodell:  
Lohrenz-Bray-Clark, die Korrelation der kompositionellen Lagerstättensimulatoren, oder das Modell der korrespondierenden Zustände von Pedersen.

#### Zusammensetzung

Eine Zeile pro Komponente, mit ihrer Menge in einer beliebigen Basis (Molprozent oder Stoffmengenanteil). Die Namen der üblichen Komponenten eines PVT-Berichts werden erkannt: N2, CO2, H2S, C1, C2, C3, i-C4, n-C4, i-C5, n-C5 und C6. Eine Zeile mit Molmasse und spezifischer Dichte ist eine Erdölfraktion, die der Bericht für sich angibt (zum Beispiel ein C7, C8 oder C9 einer erweiterten Analyse). Zeilen lassen sich aus einem Tabellenblatt einfügen.

#### Experimente und Messdaten

Die Liste links in der Gruppe wählt ein Experiment aus, **Entfernen** (*Remove*) löscht es, und **Hinzufügen** (*Add*) erstellt eines der Art, die in der zweiten Liste gewählt ist. Jedes Experiment hat einen Namen, eine Temperatur (leer für die Lagerstättentemperatur), seine einzelnen Messwerte und eine Tabelle mit einer Zeile pro Druck. Leere Zellen sind Werte, die nicht gemessen wurden. Zeilen lassen sich aus einem Tabellenblatt einfügen, mit Strg+V in der klassischen Oberfläche und mit der Schaltfläche **Einfügen** (*Paste*) in der plattformübergreifenden.

Bei den Experimenten, die am Sättigungspunkt beginnen, ist die erste Zeile der Tabelle dieser Punkt: Ihr Druck ist der gemessene Sättigungsdruck.

Sättigungsdruck:  
der Blasenpunkt oder der Taupunkt bei der Temperatur des Experiments und die Dichte des Fluids dort.

Expansion bei konstanter Zusammensetzung:  
Das Fluid wird in einer geschlossenen Zelle expandiert. Spalten: relatives Volumen (Gesamtvolumen im Verhältnis zum Volumen bei Sättigung), die Y-Funktion eines Öls unterhalb seines Blasenpunkts, die Dichte, der Z-Faktor und die Kompressibilität der einzelnen Phase oberhalb der Sättigung sowie das Flüssigkeitsvolumen als Bruchteil des Volumens bei Sättigung bei einem Gaskondensat.

Differenzialentgasung:  
Das Öl wird bei Lagerstättentemperatur in Stufen entspannt, und das Gas jeder Stufe wird entfernt. Spalten: das Ölvolumen und das kumulative abgeführte Gas, beide auf das Ölvolumen am Blasenpunkt bezogen, die Öldichte, der Z-Faktor, der Volumenfaktor und die spezifische Dichte des Gases, die üblichen Rs, Bo und Bt, die auf das Restöl bei Standardbedingungen bezogen sind, und die Viskositäten des Öls und des Gases. Drücke oberhalb des Blasenpunkts ergeben Zeilen eines untersättigten Öls, und so wird die Ölviskosität eines Berichts üblicherweise tabelliert. Die Zeilen stehen in absteigender Reihenfolge des Drucks.

Entspannung bei konstantem Volumen:  
Die Zelle wird in Stufen entspannt, und Gas wird entfernt, bis das Volumen wieder das Volumen beim Sättigungsdruck erreicht. Spalten: das Flüssigkeitsvolumen als Bruchteil der Zelle, die kumulativ geförderten Mole als Bruchteil der anfänglichen Mole, der Z-Faktor des Gases, der Zweiphasen-Z-Faktor und die Zusammensetzung des geförderten Gases.

Separatortest:  
eine oder mehrere in Reihe geschaltete Stufen, die im Stocktank enden. Die Tabelle hat eine Zeile pro Stufe, mit ihrem Druck und ihrer Temperatur. Werte: das Gas-Öl-Verhältnis jeder Stufe und das gesamte, der Formationsvolumenfaktor am Blasenpunkt, die Dichte des Stocktank-Öls und die spezifische Dichte des Gases.

Schwelltest:  
Ein Injektionsgas, geschrieben als `component=amount, ...`, wird dem Öl in Schritten zugegeben. Spalten: der Stoffmengenanteil des Gases im Gemisch, der Sättigungsdruck, der Schwellfaktor (gesättigtes Volumen im Verhältnis zum gesättigten Volumen des ursprünglichen Öls) und die Dichte bei Sättigung.

Mindestmischbarkeitsdruck:  
der niedrigste Druck, bei dem das Injektionsgas, geschrieben wie beim Schwelltest, nach wiederholten Kontakten mit dem Öl mischbar wird. Das Experiment nimmt den ersten Druck der Suche, der unter der Antwort liegen muss, und einen Messwert, wenn es einen gibt (aus einem Slim-Tube-Test). Das Ergebnis steht auf der Registerkarte Zusammenfassung, mit der Art des Verdrängungsvorgangs, und die Registerkarte Experimente zeigt die kürzeste Konode über dem Druck. Die Suche dauert einige Sekunden bis etwa eine halbe Minute, und eine Anpassung wiederholt sie nicht.

Die Expansion bei konstanter Zusammensetzung hat außerdem eine Viskositätsspalte für die einzelne Phase, und die Entspannung bei konstantem Volumen eine für das Gas.

#### Anpassung an die Messdaten

Die erste Liste enthält die Variablen, die eine Anpassung verändern kann, mit einem Kontrollkästchen und den Grenzen jeder Variablen. Die zweite Liste enthält das Gewicht jeder gemessenen Größe. **Suggested steps** führt die Anpassung in einer gestuften Reihenfolge aus, und **Starting points** wiederholt sie von mehreren Startwerten aus und behält das beste Ergebnis.

#### Aktionen und Ergebnisse

**Ausführen** (*Run*) charakterisiert das Fluid und simuliert jedes Experiment. **Anpassen** (*Fit*) führt die Regression aus und behält das angepasste Fluid in der Studie; **Anpassung verwerfen** (*Discard fit*) kehrt zur Charakterisierung zurück. **An Fließbild senden** (*Send to flowsheet*) und **Exportieren** (*Export*) werden weiter unten beschrieben.

Zusammenfassung:  
eine Zeile pro gemessene Größe jedes Experiments, mit der Anzahl der Punkte, der mittleren absoluten Abweichung und der größten sowie den Hinweisen zur Anpassung.

Fluid:  
die Komponenten des Modells mit ihren Stoffmengenanteilen, Molmassen, kritischen Eigenschaften, azentrischen Faktoren und Volumentranslationen.

Experimente:  
die simulierte Tabelle des gewählten Experiments neben den Messwerten und ein Diagramm der gewählten Größe über dem Druck.

Protokoll:  
die Meldungen der Sitzung.

