# Hauptoberfläche

#### Startbildschirm {#startbildschirm}

DWSIM öffnet sich mit einem Startbildschirm, der im selben Fenster liegt wie die Simulationen. Wenn Sie die erste Simulation erstellen oder öffnen, tritt die Simulation an die Stelle des Startbildschirms, und der Startbildschirm kommt zurück, wenn Sie die letzte Simulation schließen.

Es ist derselbe Startbildschirm wie der der Klassischen Oberfläche (Abschnitt [§](05-startbildschirm.md#sec:welcome-screen)), mit denselben Seiten, denselben Karten und denselben Assistenten (Abbildung [1](#fig:welcome-crossplatform)). Die Startseite der Plattformübergreifenden Oberfläche hat nicht die Schaltfläche zum Schließen der Klassischen Oberfläche, weil die erste Simulation, die Sie öffnen, an die Stelle des Bildschirms tritt.

In der Open-Source-Edition von DWSIM zeigt die Leiste auf der linken Seite nur den Namen DWSIM, und die Karten, die die Patreon-Edition benötigen, zeigen die Bezeichnung „Patreon Edition“. Wenn Sie auf eine dieser Karten klicken, öffnet DWSIM die Seite der Patreon-Edition.



<a id="fig:welcome-crossplatform"></a>
![Der Startbildschirm der Plattformübergreifenden Oberfläche.](images/screens110/welcome_crossplatform.png)

*Abbildung 1: Der Startbildschirm der Plattformübergreifenden Oberfläche.*



#### Das Simulationsfenster

Simulationen werden als Registerkarten eines einzigen Fensters geöffnet und nicht als getrennte Fenster. Die Registerkarte im Vordergrund liefert die Menüleiste, die Symbolleisten und die Bereiche, und der Fenstertitel zeigt ihren Namen an. Eine Registerkarte lässt sich aus dem Fenster herausziehen, wenn Sie zwei Simulationen nebeneinander haben möchten, und danach wieder zurücklegen. Beim Schließen einer Registerkarte wird um eine Bestätigung gebeten, weil nicht gespeicherte Änderungen verloren gehen.

Wenn Sie eine Simulation erstellen, öffnet sich darüber der Assistent **Neue Simulation** (*New Simulation*) (Abbildung [2](#fig:newsim-start-cp)). Es ist derselbe Assistent wie der der Klassischen Oberfläche, mit denselben Schritten (Abschnitt [Assistent Neue Simulation](06-simulation.md#sec:new-simulation-wizard)).



<a id="fig:newsim-start-cp"></a>
![<span id="fig:newsim-start-cp" data-label="fig:newsim-start-cp"></span>Der Assistent Neue Simulation in der Plattformübergreifenden Oberfläche.](images/screens111/newsim_start_cp.png)

*Abbildung 2: <span id="fig:newsim-start-cp" data-label="fig:newsim-start-cp"></span>Der Assistent Neue Simulation in der Plattformübergreifenden Oberfläche.*



#### Bereiche

Das Simulationsfenster besteht aus einer Reihe andockbarer Bereiche. Jeder von ihnen kann in der Größe verändert, an einen anderen Rand verschoben, als Registerkarte neben einem anderen Bereich gestapelt oder angeheftet werden, sodass er zu einem Streifen zusammenklappt, wenn er nicht verwendet wird. Die Standardanordnung ist die folgende:

- **Editor** (links) - der Eigenschaftseditor des Objekts, das im Fließbild ausgewählt ist. Ströme und Grundoperationen öffnen einen Editor, der wie der in der Klassischen Oberfläche aufgebaut ist. Andere Objekte verwenden einen allgemeinen Editor mit Registerkarten für Verbindungen, Eigenschaften, benutzerdefinierte Eigenschaften, Dynamik, Ergebnisse und Erscheinungsbild, wobei nur die Registerkarten angezeigt werden, die zutreffen.

- **Fließbild** (Mitte) - das Verfahrensfließbild.

- **Ergebnisse** (Mitte) - die Liste der Fließbildobjekte, mit einem Eigenschaftsraster und einem Textbericht für das ausgewählte Objekt.

- **Stoffströme** (Mitte) - eine Spalte pro Stoffstrom und eine Zeile pro Eigenschaft. Die vorgegebenen Eigenschaften der Zulaufströme können direkt in diesem Raster bearbeitet werden.

- **Tabellenblatt** (Mitte) - ein Tabellenblatt, dessen Zellen aus dem Fließbild lesen und in das Fließbild schreiben können.

- **Dynamik-Manager** (Mitte) - Ereignissätze, Ursache-Wirkungs-Matrizen, Integratoren und Zeitpläne.

- **Objekte** (rechts) - die Objektpalette, nach Kategorien gruppiert. Objekte werden hinzugefügt, indem man sie auf das Diagramm zieht oder doppelt anklickt.

- **Protokoll** (unten) - Meldungen des Lösers und der Anwendung, die neuesten zuerst.

- **Integratorsteuerung** (unten) - führt einen Zeitplan der dynamischen Simulation aus.

Die Bereiche werden über das Menü **Ansicht** ein- und ausgeblendet. Ihre Anordnung wird in der Simulationsdatei gespeichert, sodass ein Fließbild mit dem Layout wieder geöffnet wird, mit dem es gespeichert wurde. Die Klassische Oberfläche speichert ihr eigenes Layout in derselben Datei, und keine der beiden Oberflächen stört die der anderen.

#### Menüs und Symbolleisten

Die Menüleiste gehört zu der Simulation, die im Vordergrund ist:

- **Datei** - neu, öffnen und zuletzt verwendete Dateien, speichern und speichern unter, das Fließbild als PNG-Bild, SVG-Zeichnung oder PDF-Datei exportieren und schließen.

- **Bearbeiten** - Rückgängig und Wiederholen, die Befehle für die Zwischenablage und die Auswahl, Klonen und Trennen sowie die beiden Konfigurationsfenster: Simulationseinstellungen (Alt+M) und Allgemeine Einstellungen (Alt+G).

- **Löser** - Lösen (F5), Berechnung erzwingen und Abbrechen sowie die Schalter Fließbild-Rechner aktiv (F6) und Gleichzeitige Anpassung (F7).

- **Einfügen** - Stoff- und Energieströme, Eigenschaftstabellen, Master-Eigenschaftstabellen, Tabellenblatt-Tabellen, Diagramme und Textblöcke.

- **Extras** - der Manager für Erweiterungen von Grundoperationen, die Werkzeuge zur Komponentenerstellung und zur Erdölcharakterisierung, die Reaktionsverwaltung, die Datenregression, die Skript-Verwaltung, der Editor für Einheitensysteme, die Inspektorberichte und die KI-Werkzeuge.

- **Dynamik** - der Schalter für den dynamischen Modus, der Dynamik-Manager, die Integratorsteuerung und das Werkzeug zur Abstimmung von PID-Reglern.

- **Hilfsprogramme** - die eigenständigen Berechnungen, die später in diesem Teil beschrieben werden.

- **Analyse** - Sensitivitätsanalyse, der Mehrgrößen-Optimierer, die Zusammenfassung der Massen- und Energiebilanzen und das Eigenschaftsdiagramm.

- **Ergebnisse** - der Viewer für Markdown-Berichte.

- **Plugins** - die Plugins, die sich im Ordner plugins neben der Anwendung befinden.

- **Ansicht** - den Bereich Editor, die Objektpalette, den Bereich Protokoll und die zweite Symbolleiste ein- oder ausblenden, alle geöffneten Editoren schließen sowie die Zoom-Befehle.

- **Hilfe** - das Benutzerhandbuch, der Support, die Fehlermeldung und das Fenster Info.

Installierte Erweiterungen fügen den Menüs Datei, Bearbeiten, Ansicht, Extras, Hilfsprogramme, Dynamik, Ergebnisse und Hilfe je nach der Kategorie, die jede von ihnen angibt, eigene Einträge hinzu.

Die Hauptsymbolleiste unter dem Menü ist in Gruppen unterteilt: Speichern und Simulationseinstellungen; der stationäre Löser mit dem Rechnerschalter, Berechnung erzwingen (*Force Solve*), Lösen und Abbrechen; Rückgängig und Wiederholen; der dynamische Löser; die **Fließbildzustände**, in denen die aktuelle Lösung unter einem Namen gespeichert, später wiederhergestellt oder entfernt werden kann; und die Befehle für Zoom, Verbinden, Löschen und den Inspektor.

Eine zweite Symbolleiste, die standardmäßig ausgeblendet ist und über Ansicht \> Unter-Symbolleiste anzeigen (*View \> Show Sub-Toolbar*) eingeschaltet wird, enthält die Schalter Raster, Einrasten und Mehrfachauswahl, die acht Befehle zur Ausrichtung und zum Abstand sowie ein Feld, das ein Objekt anhand seines Namens findet und in den sichtbaren Bereich bringt.

Die Statusleiste am unteren Rand des Fensters zeigt links die letzte Aktion und rechts die aktuelle Zoomstufe an.

#### Erscheinungsbild

Das Aussehen der Anwendung legen Sie auf der Registerkarte **Oberfläche** (*Interface*) des Fensters Einstellungen fest:

- **Design** - Hell, Dunkel oder Systemstandard. Hell und Dunkel werden zwischen den Sitzungen gespeichert und ab dem Startbildschirm angewendet.

- **Skalierungsfaktor** - zwischen 0.2 und 3.0, für Bildschirme mit hoher Pixeldichte. Er wird beim nächsten Start von DWSIM wirksam.

- **Kultur** - Englisch, Portugiesisch (Brasilien), Deutsch, Spanisch, Russisch, Französisch und Vereinfachtes Chinesisch.

Die Schriftgrößen, die von den Objekteditoren und den Textberichten verwendet werden, stehen auf der Registerkarte **Fließbild** desselben Fensters.

