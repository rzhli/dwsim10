# Import von Dokumenten mit dem KI-Assistenten

Drei Werkzeuge des Menüs **CAD** (*CAD Tools*) gehen den umgekehrten Weg: Sie lesen die Dokumente einer Anlage in die Simulation ein. **Import Flowsheet from Drawing (PFD, P&ID)** erstellt ein Fließbild aus einem Verfahrensfließbild oder einem P&ID, **Import Pipe Segment from Piping Isometric** erzeugt aus einer Isometrie das hydraulische Profil eines Rohrsegments (*Pipe Segment*), und **Set Equipment up from Data Sheet** richtet eine Pumpe, einen Verdichter, einen Expander, einen Rohrbündelwärmeübertrager, einen Behälter oder ein Regelventil anhand seines Datenblatts ein. Jedes Werkzeug läuft als Assistent, der wie der Simulationsassistent (*Simulation Wizard*) aufgebaut ist, mit den Schritten links, in der klassischen und in der plattformübergreifenden Oberfläche gleich, und man kann darin vor- und zurückgehen, während die Auslesung korrigiert wird.

Der KI-Assistent (*The AI Assistant*) liest das Dokument: ein Bild, ein PDF oder eine DXF- oder DWG-Zeichnung, die CADCraft zuerst plottet und aus deren Datei DWSIM die Texte liest, um die Kennzeichen zu prüfen, die das Modell meldet. Die Seite wird dem Modell als Ganzes und in Kacheln in voller Auflösung geschickt. Bei einem Datenblatt als PDF wird der Text der Seite mitgeschickt, damit die Zahlen so gelesen werden, wie sie geschrieben sind. Das Modell liest nur. DWSIM prüft die Auslesung, zeigt sie zur Korrektur an und erstellt daraus das Fließbild, und die Auslesung kann in einer Datei gespeichert und später wieder geöffnet werden, ohne das Dokument ein zweites Mal zu lesen.

Für die Auslesung wird ein Modell benötigt, das Bilder liest (ein Bildmodell, etwa Claude, GPT-4o oder Gemini), das in den Einstellungen des KI-Assistenten gewählt wird. Die erste Seite jedes Assistenten weist darauf hin, zeigt das Modell an, mit dem der KI-Assistent liest, und hat eine Schaltfläche, die diese Einstellungen öffnet: in der klassischen Oberfläche das Einstellungsfenster, in der plattformübergreifenden Oberfläche die Einstellungsseite im Webbrowser. Der KI-Assistent behält das dort gewählte Modell und die API-Schlüssel von einem Durchlauf zum nächsten (unter Windows sind die Schlüssel für den Benutzer verschlüsselt), sodass die Wahl auch dann gilt, wenn das Chatfenster nicht geöffnet wird. Wenn ein Modell eingestellt ist, das auf dem Computer läuft (Ollama, LM Studio oder llama.cpp), liest ein solches Modell ein Dokument nur selten gut. Der erste Klick auf die Schaltfläche zum Lesen endet dann mit einem Hinweis, und die Schaltfläche wird zu **Mit dem lokalen Modell lesen** (*Read with the local model*), damit trotzdem damit gelesen werden kann.

Solange der KI-Assistent liest, zeigen ein Laufbalken neben den Schaltflächen, der laufende Schritt und die bisher verstrichene Zeit, dass er arbeitet. Eine Auslesung dauert ein bis drei Minuten, und mit **Abbrechen** (*Cancel*) lässt sie sich jederzeit stoppen. Wenn sie fertig ist, nennt die Statusanzeige das Modell, das das Dokument gelesen hat, und wie lange es gedauert hat. Wenn die Auslesung fehlschlägt, nennt die Statusanzeige den Grund, und das Protokoll des Fließbilds enthält die Einzelheiten.

#### Fließbild aus einem PFD oder P&ID

Der Assistent hat fünf Seiten:

- **Zeichnung:** die Datei und ihre Art (erkennen, PFD oder P&ID), die Auslesung und die Zeichnung, wie das Modell sie gesehen hat.

- **Gerät:** die gelesenen Apparate mit ihren Kennzeichen, der gezeichneten Kategorie und dem DWSIM-Objekt, zu dem jeder wird und das geändert werden kann. Ein Punkt markiert jeden Apparat auf der Zeichnung. Entfernen Sie den Haken bei einem Apparat, um ihn wegzulassen.

- **Leitungen:** jede Leitung mit ihrem Ursprung und ihrem Ziel (ein Apparat oder die Anlagengrenze) und den Werten der Stromtabelle, als Pfeile über der Zeichnung dargestellt.

- **Prozess:** die Art des Prozesses, die das Modell aus dem Text der Zeichnung ableitet (Apparatefunktionen, Stromnamen, Versorgungsmedien, Anmerkungen). Sie bestimmt das Stoffdatenpaket aus einer Tabelle von Prozessen und Stoffdatenpaketen (die Erdgasaufbereitung nimmt zum Beispiel Peng-Robinson), die Komponenten und die Einheiten der Zeichnung. Jede Wahl kann hier oder im Simulationsassistenten (*Simulation Wizard*) geändert werden, den die Seite öffnet.

- **Prüfen und erstellen:** die Prüfungen der Auslesung und das Erstellen. Die Prüfungen nennen Leitungen, die nirgends enden, Apparate mit mehr Leitungen, als ihr Objekt Stutzen hat, Apparate, in die oder aus denen nichts strömt, eine Stromtabelle, die um einen Apparat nicht bilanziert, und bei einer CAD-Zeichnung Kennzeichen, die nicht darauf geschrieben stehen.

Beim Erstellen wird jeder Apparat dort platziert, wo ihn die Zeichnung hat. Für jede Leitung wird ein Strom an dem Stutzen erzeugt, den die Zeichnung zeigt (oben oder unten an einem Behälter oder einer Kolonne, an der Seite eines Wärmeübertragers, am Dampf- oder Flüssigkeitsauslass nach dem Dampfanteil oder der Temperatur der Tabelle). Außerdem werden die Energieströme ergänzt, die die Apparate brauchen, und ein Recycle in jeder Schleife. Wenn *Elemente aus der Stromtabelle einrichten* (*Set the items up from the stream table*) angehakt ist, übernehmen die Zuläufe Temperatur, Druck, Durchfluss und Zusammensetzung aus der Tabelle, und die Apparate übernehmen ihre Austrittstemperaturen und -drücke, Teilungsverhältnisse und die Schlüsselkomponenten einer Shortcut-Kolonne. Eine Kolonne mit einem Zulauf und zwei Produkten wird zu einer Shortcut-Kolonne. Bei mehr Zuläufen, Seitenabzügen oder mehr Produkten wird sie zu einer Destillationskolonne, oder zu einer Absorptionskolonne, wenn von außen Leitungen in ihren Kopf oder Sumpf münden (Rücklauf, Aufkochung, Lösungsmittel oder Gas). Dabei kommt jeder Zulauf auf die Stufe, auf die sein Stutzen zeigt, und es gibt so viele Stufen wie Böden auf der Zeichnung stehen. Anschließend wird das Fließbild gelöst und mit der Stromtabelle verglichen, und der Name der Simulation, die Kommentare und die Metadaten des Fließbilds (die Prozessart, ihre Beschreibung und die Schlüsselkomponenten, Edukte und Produkte) werden aus der Zeichnung gefüllt.

Ein P&ID wird so gezeichnet, wie die Anlage gebaut wird, und der Assistent bereinigt es vor den Prüfungen: Sicherheitsventile sowie die Anschlüsse zur Fackel, zur Entleerung und zur Entlüftung werden weggelassen (sie führen im Normalbetrieb keinen Durchfluss), das Brenngas, das Zündgas, die Verbrennungsluft und die Instrumentenluft eines befeuerten Erhitzers werden weggelassen, sodass er seine Prozessschlange behält, ein Apparat, der nur verbrennt, was er aufnimmt (eine Gasturbine), beendet seine Leitungen, und Verzweigungen, an denen Leitungen zusammentreffen, werden zu Mischern und Teilern. Jede dieser Maßnahmen wird bei den Prüfungen aufgeführt, und alles, was weggelassen wurde, kann angehakt werden, damit es erstellt wird.

Anstelle einer Zeichnung kann ein DEXPI-Modell gewählt werden: Eine .xml-Datei oder mehrere gemeinsam ausgewählte Dateien werden vom Programm dwsim-dexpi ohne den KI-Assistenten gelesen und durchlaufen dieselben Seiten. Der Abschnitt „DEXPI-Modelle“ beschreibt, was ein Modell liefert.

Die letzte Seite hat neben dem Erstellen die Optionen, die für die vorliegende Auslesung gelten. *Elemente mit denselben Tags aktualisieren, nichts hinzufügen* (*Update the items with the same tags, add nothing*) wird angezeigt, wenn das Fließbild bereits Apparate mit den Kennzeichen der Auslesung enthält. Die Option bringt diese Apparate und ihre Ströme auf den neuesten Stand und lässt den Rest unverändert, für eine neue Revision einer bereits importierten Zeichnung. *Rohrsegmente für die dimensionierten Leitungen* (*Pipe segments for the sized lines*) wird angezeigt, wenn die Leitungen ihre Größe in der Leitungsnummer angeben (DN80-..., 6″-P-1234). Die Option erzeugt aus jeder ein Rohrsegment (*Pipe Segment*), eine gerade Strecke von 10 m mit den Durchmessern ihrer Größe. Ein Sicherheitsventil, das auf der Seite *Gerät* angehakt ist, wird als Objekt *Sicherheitsventil* erstellt. Ein einfaches Ventil kann dort weiterhin gewählt werden.




![Die Leitungsseite des Fließbild-Imports, mit der Auslesung des Cavett-Problems über der Zeichnung.](images/screens_cad/import_lines.png)

*Die Leitungsseite des Fließbild-Imports, mit der Auslesung des Cavett-Problems über der Zeichnung.*



#### Anpassung an die Stromtabelle (Patreon Edition)

Eine Zeichnung gibt selten die Wirkungsgrade ihrer Maschinen oder das Rücklaufverhältnis ihrer Kolonnen an. In der Patreon Edition listet die letzte Seite des Fließbild-Imports auf, was sich an die Stromtabelle anpassen lässt, sobald das Fließbild erstellt und gelöst ist: den adiabaten Wirkungsgrad jedes Verdichters und jedes Expanders, dessen Austrittstemperatur in der Tabelle steht, den Wirkungsgrad jeder Pumpe (ungehakt angeboten, da eine Pumpe das Geförderte kaum erwärmt) und das Rücklaufverhältnis jeder rigorosen Kolonne, die mit einem solchen arbeitet. *An die Tabelle anpassen* (*Fit to the table*) führt die Datenabgleichung mit den Temperaturen, Drücken und Durchflüssen der Tabelle und mit den Zusammensetzungen dessen durch, was eine angepasste Kolonne verlässt, wobei das Fließbild an jedem Punkt mit dem simultanen Löser gelöst wird. Die angepassten Werte bleiben an den Apparaten, das Fließbild wird noch einmal gelöst, und die Seite meldet jeden Wert, den Wert, den er ersetzt hat, und seine Standardabweichung.




![Die Anpassung des Tutorials zum Kältekreislauf: Der Verdichterwirkungsgrad kommt bei 80 % heraus, dem Wert des ursprünglichen Fließbilds, und alle vier Ströme stimmen mit der Tabelle überein.](images/screens_cad/import_fit.png)

*Die Anpassung des Tutorials zum Kältekreislauf: Der Verdichterwirkungsgrad kommt bei 80 % heraus, dem Wert des ursprünglichen Fließbilds, und alle vier Ströme stimmen mit der Tabelle überein.*



#### Rohrsegment aus einer Rohrleitungsisometrie

Das Modell folgt der Leitung von ihrem Anfang bis zu ihrem Ende und meldet jeden geraden Abschnitt mit seiner Richtung (Nord, Süd, Ost, West, aufwärts oder abwärts), seiner Länge und seinem Anstieg, die Formstücke und Armaturen entlang der Leitung sowie die Leitungsnummer, die Größe, den Außendurchmesser und die Wandstärke, die Rohrklasse (Schedule), den Werkstoff, die Höhen am Anfang und am Ende und die Stückliste. Die Seite *Verlauf* (*Route*) zeigt die Abschnitte zur Korrektur neben einer Isometrieskizze, die den Verlauf neu zeichnet, wenn sie sich ändern. Die Seite *Rohrsegment* (*Pipe segment*) prüft den Verlauf anhand der Stückliste (die Rohrlänge und die Anzahl der Bögen) und anhand der Höhen am Anfang und am Ende, listet die Abschnitte auf, die das Profil erhält, und übernimmt sie in das gewählte Rohrsegment oder in ein neues, das nach der Leitung benannt ist:

- **Gerade Abschnitte:** einer für jeden Abschnitt, mit seiner Länge, seinem Anstieg und seinem Azimut (der Richtung seines Verlaufs auf dem Blatt), in so vielen Inkrementen wie Metern (mindestens fünf).

- **Formstücke:** Bögen, Krümmer, T-Stücke, Reduzierstücke sowie Schieber, Absperrventile, Kugelhähne, Klappen, Rückschlagventile und Eckventile, wobei dasselbe Formstück in einer Reihe als ein Abschnitt dieser Anzahl gilt. Flansche, Schweißnähte, Halterungen und Instrumente werden weggelassen.

- **Durchmesser:** aus dem Außendurchmesser und der Wandstärke, wenn die Isometrie sie angibt, sonst aus der Nennweite und der Rohrklasse in der Rohrtabelle des Rohrsegments (*Pipe Segment*).

- **Werkstoff:** Kohlenstoffstahl, Edelstahl, PVC, Kupfer oder Gusseisen nach dem Werkstoff oder der Rohrklasse, die die Rauigkeit festlegt.

Wenn eine Leitung über mehrere Blätter verläuft, wählt der Benutzer auf der ersten Seite alle Blätter oder ein PDF mit einer Seite pro Blatt aus, und der Assistent liest jedes Blatt und fügt sie zu einer Leitung zusammen. Die Blätter werden in der Reihenfolge der Blattnummern angeordnet, die ihre Schriftfelder angeben, oder in der angegebenen Reihenfolge, wenn die Blätter keine Nummern angeben. Die Prüfungen warnen, wenn die Blätter unterschiedliche Leitungsnummern oder Größen tragen, wenn ein Blatt nicht dort beginnt, wo das vorherige endet, und wenn ein Blatt der Leitung fehlt. Das **Hydraulische Profil** (*Hydraulic Profile*) des Rohrsegment-Editors (*Pipe Segment*) öffnet in beiden Oberflächen mit *Aus Isometrie importieren* (*Import from Isometric*) denselben Assistenten, und das Profil, das er schreibt, erscheint im Editor, sobald der Assistent geschlossen wird. Wenn das Blatt die Koordinaten des Leitungsanfangs angibt, beginnt das Profil dort, sodass *In 2.5D zeichnen* (*Draw in 2.5D*) im Profileditor und das 3D-Modell die Leitung dort zeichnen, wo das Blatt sie platziert.




![Der Verlauf einer Leitung des Tutorials zu Recycle-Schleifen, aus ihrer Isometrie gelesen.](images/screens_cad/import_isometric.png)

*Der Verlauf einer Leitung des Tutorials zu Recycle-Schleifen, aus ihrer Isometrie gelesen.*



#### Gerät aus einem Datenblatt

Das Modell meldet jeden Wert des Blatts mit seiner Bezeichnung, seiner Einheit und dem Standardschlüssel, für den er steht, mit dem Betriebsfall, zu dem er gehört, wenn das Blatt mehrere Spalten hat, mit der Seite eines Wärmeübertragers und mit dem Strom eines Werts, der Strom für Strom angegeben ist. Die Seite *Werte* (*Values*) zeigt sie zur Korrektur an. Auf der Seite *Gerät* (*Equipment*) werden der Apparat, in den das Blatt übernommen wird (zuerst wird der mit dem Kennzeichen des Blatts gewählt), und der Betriebsfall gewählt. Sie listet außerdem die Änderungen auf, jeweils mit dem Wert, den sie ersetzen, die einzeln angehakt werden können:

- **Pumpe:** der Wirkungsgrad und die Druckerhöhung (oder die Förderhöhe mit der Dichte). Wenn das Blatt Leistungskennlinien enthält, kommen die Kennlinien für Förderhöhe, Wirkungsgrad, Leistung und NPSH mit der Drehzahl und dem Laufraddurchmesser hinzu, und die Pumpe läuft auf ihren Kennlinien.

- **Verdichter und Expander:** die adiabaten und polytropen Wirkungsgrade, der Austrittsdruck (oder das Druckverhältnis) und die Drehzahl.

- **Rohrbündelwärmeübertrager:** die Auslegung als Rohrbündelapparat mit dem TEMA-Typ, dem Manteldurchmesser, den Rohren, ihren Durchgängen, ihrer Teilung und ihrer Anordnung, den Umlenkblechen, der Verschmutzung und der Seite, auf der das heiße Fluid strömt. Ohne die Geometrie oder als nicht angehakte Alternative gelten die Fläche und der Gesamtwärmedurchgangskoeffizient.

- **Behälter:** der Innendurchmesser, die Länge zwischen den Tangentenlinien, die Böden und die Ausrichtung, wobei das Volumen und die Flüssigkeitshöhe im dynamischen Modus daraus abgeleitet werden.

- **Regelventil:** der Nenn-Kv- oder -Cv-Wert, die Kennlinie und die Öffnung: so, wie das Blatt sie angibt, sonst diejenige, bei der das Ventil selbst, mit seinem Zulauf gelöst, seinen Austritt auf den Druck des Blatts bringt. Eine Flüssigkeit, die über das Ventil verdampft, drosselt es an seinem Durchflusskoeffizienten, sodass ein solches Ventil seine Druckspezifikation behält und die Änderungen des Koeffizienten nicht angehakt angeboten werden.

Die Prüfungen vergleichen das Blatt mit sich selbst (die Druckerhöhung mit der Förderhöhe und der Dichte, die Wellenleistung mit der hydraulischen Leistung und dem Wirkungsgrad, die Fläche mit den Rohren, die Wärmeleistung mit U, der Fläche und der LMTD, den Nenn-Kv mit dem benötigten) und mit dem Betriebspunkt der Simulation. Sobald die Änderungen übernommen sind, wird das Fließbild gelöst und der Austritt mit dem Blatt verglichen. Wenn die Wahl *Neues Gerät* getroffen wird, wird ein neuer Apparat erstellt, dessen Zulauf- und Ablaufströme so benannt sind wie auf dem Blatt und dessen Zuläufe auf Temperatur, Druck und Durchfluss des Betriebsfalls gesetzt werden. Ihre Zusammensetzung wird von Hand eingestellt, es sei denn, das Fluid ist nach einer der Komponenten benannt.




![Das Datenblatt eines Verdichters des Beispiels zur Erdgasaufbereitung, in seinen Verdichter übernommen: Der Austritt stimmt mit dem Blatt überein.](images/screens_cad/import_datasheet.png)

*Das Datenblatt eines Verdichters des Beispiels zur Erdgasaufbereitung, in seinen Verdichter übernommen: Der Austritt stimmt mit dem Blatt überein.*



#### Einschränkungen

- Eine Zeichnung ohne Stromdaten erzeugt die Topologie, und die Zusammensetzungen und Spezifikationen werden von Hand eingestellt.

- Reaktoren werden ohne Reaktionen erstellt. Ergänzen Sie nach dem Erstellen die Reaktionen und die Spezifikationen jedes Reaktors.

- Ein Wärmeübertrager, der als Rohrbündelapparat ausgelegt ist, wird möglicherweise nicht gelöst, wenn seine vorherige Lösung den heißen Austritt auf der Eintrittstemperatur der kalten Seite hatte oder wenn seine heiße Seite kondensiert.

