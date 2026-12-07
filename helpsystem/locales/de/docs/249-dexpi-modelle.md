# DEXPI-Modelle

DEXPI ist das offene Austauschformat der Prozessindustrie für P&IDs und Verfahrensfließbilder: eine Datei, die die Apparate, die Rohrleitungen, die Instrumentierung und die Prozessdaten als Objekte enthält, mit der Zeichnung daneben, sodass ein Engineering-Werkzeug liest, was ein anderes geschrieben hat. Eine DEXPI-Datei enthält eines von zwei Modellen. Ein Prozessmodell beschreibt den Prozess so, wie es ein Simulator tut: Prozessschritte, Ströme mit ihren Bedingungen und Zusammensetzungen, Energieflüsse und Regelung. Ein Anlagenmodell ist der Inhalt eines P&ID: Apparate mit Stutzen, Rohrleitungen mit ihren Armaturen und Formstücken, Instrumente und Regelkreise.

DWSIM arbeitet mit beiden, in beiden Richtungen, über das Menü **CAD** (*CAD Tools*):

- **DEXPI-Prozessmodell exportieren** (*Export DEXPI Process Model*)**:** schreibt das Fließbild als Prozessmodell.

- **Export DEXPI P&ID Model:** schreibt das P&ID des Fließbilds als Anlagenmodell.

- **Import Flowsheet from Drawing (PFD, P&ID):** erstellt ein Fließbild aus einer DEXPI-Datei oder aus mehreren und bringt ein vorhandenes Fließbild mit einer neuen Revision seines Modells auf den neuesten Stand.

Die beiden Exporte sind Teil von DWSIM und benötigen weder SolidCraft noch CADCraft noch den KI-Assistenten. Der Import liest die Dateien mit dwsim-dexpi, einem kleinen Programm, das einmal installiert wird und im Folgenden beschrieben ist.

#### Das Programm dwsim-dexpi

DEXPI-Dateien werden von dwsim-dexpi gelesen, einem kostenlosen Programm, das eigenständig vertrieben wird. Es baut auf der Bibliothek pyDEXPI auf und steht wie diese Bibliothek unter der GNU Affero General Public License. DWSIM führt es nur aus und liest die Datei, die es schreibt. Es liest DEXPI-2.0- und -2.0.1-Dateien sowie die Proteus-XML-Dateien von DEXPI 1.3 und benötigt weder Python noch etwas anderes Installiertes. So installieren Sie es:

1.  Laden Sie das Paket für Ihr System (Windows, Linux oder macOS) von https://github.com/DanWBR/dwsim-dexpi/releases/latest herunter.

2.  Entpacken Sie es in den Ordner `extenders/dexpi` unter dem Ordner, in dem DWSIM installiert ist. Das Programm kann auch in einem beliebigen Ordner liegen, der durch die Umgebungsvariable `DWSIM_DEXPI_HOME` benannt ist, oder in einem Ordner des `PATH`.

3.  Lesen Sie die DEXPI-Datei erneut.

Wenn das Programm fehlt, weist der Import darauf hin, mit der Download-Seite und dem Ordner, in den es entpackt werden soll, und bietet an, die Seite zu öffnen. Jedes Einlesen dauert einige Sekunden, die meiste Zeit davon für den Start des Programms.

#### Export des Fließbilds als DEXPI-Prozessmodell

**CAD \> DEXPI-Prozessmodell exportieren** (*CAD Tools \> Export DEXPI Process Model*) fragt nach einem Dateinamen und schreibt das Fließbild als DEXPI-2.0.1-Prozessmodell (eine .xml-Datei). Das Protokoll des Fließbilds nennt, wie viele Prozessschritte, Ströme, Energieflüsse und Regelkreise geschrieben wurden und was weggelassen wurde. Lösen Sie das Fließbild zuerst: Die geschriebenen Werte sind die, die es in diesem Moment enthält. Die Datei enthält:

- **Prozessschritte:** jede Grundoperation als DEXPI-Prozessschritt ihrer Art (eine Pumpe als Fördern, ein Verdichter als Verdichten, ein Erhitzer, ein Kühler und ein Wärmeübertrager als ihre Wärmeübertragungsschritte, eine Kolonne als Destillieren oder Absorbieren, ein Reaktor als chemische Umsetzung, ein Abscheider als Trennen durch Flash, ein Ventil als Durchflussregelung, Mischer und Teiler, Tanks, Filter und Rohre), benannt nach ihrem Kennzeichen.

- **Ports:** einer für jeden angeschlossenen Stoffstrom, mit seiner Rolle, wo das Modell eine hat: die Dampf- und Flüssigkeitsausgänge eines Behälters, das Kopf- und das Sumpfprodukt einer Kolonne, die Zuläufe.

- **Zuläufe und Produkte:** Die Ströme, die in das Fließbild eintreten und es verlassen, beginnen an einer Quelle und enden an einer Senke.

- **Ströme:** Temperatur, Druck und Massenstrom, jeweils als vorgegeben (ein Zulauf) oder berechnet gekennzeichnet, und die Zusammensetzung als Molanteile und als Massenstrom jeder Komponente. Sie werden für den Strom als Ganzes und für jede vorhandene Phase (Dampf, Flüssigkeit, eine zweite Flüssigkeit und Feststoff) angegeben, mit dem Durchfluss, der Dichte, der Viskosität, dem Volumenstrom und der spezifischen Enthalpie der Phase.

- **Komponenten:** einmal aufgeführt, jeweils mit ihrer CAS-Nummer und, für die Komponenten der Datenbanken von DWSIM, die sie haben, dem IUPAC-Namen und der ChEBI-Kennung, den beiden Kennungen, mit denen der Standard eine reine Komponente benennt. Eine vom Benutzer hinzugefügte Komponente ohne CAS-Nummer wird nur mit ihrem Namen geschrieben.

- **Apparatedaten:** was das gelöste Fließbild für jeden Apparat enthält: die Druckerhöhung und die Förderhöhe einer Pumpe, die Leistung und den Wirkungsgrad eines Verdichters oder eines Expanders, die Wärmeleistung eines Erhitzers oder eines Kühlers, die Wärmeleistung und die Fläche eines Wärmeübertragers, den Druckverlust eines Ventils, eines Rohres oder einer Blende, das Volumen eines CSTR oder eines PFR.

- **Rigorose Kolonnen:** die Böden zwischen dem Kondensator und dem Verdampfer, jeder Zulauf und jeder Seitenabzug auf dem Boden, auf dem er liegt, das Rücklaufverhältnis und die Wärmeleistungen von Kondensator und Verdampfer. Ein Zulauf auf der Stufe des Kondensators oder des Verdampfers wird als Rücklauf oder als Aufkochung geschrieben.

- **Energieströme:** jeder als Energiefluss mit seinem Wert, thermisch für Wärmeleistungen und mechanisch für die Wellenleistung von Pumpen, Verdichtern und Expandern.

- **Regelung:** jeder PID-Regler als Instrumentierungssystem: eine Aktivität, die den Druck, die Temperatur, den Durchfluss oder den Füllstand eines Stroms oder eines Apparats misst, eine Aktivität, die ihn mit dem Sollwert regelt, und das Ventil, auf das sie wirkt. Eine Anzeige wird als messende Aktivität geschrieben.

- **Diagramm:** ein Block mit dem Kennzeichen für jeden Apparat dort, wo das Fließbild ihn hat, und die Ströme, die zwischen ihren Ports gezeichnet sind, sodass das Layout mit dem Modell einhergeht.

Anpassungen, Spezifikationen, Python- und MPC-Regler und andere Blöcke ohne Stoffströme werden weggelassen, und das Protokoll listet sie auf.

#### Export des P&ID als DEXPI-Anlagenmodell

**CAD \> DEXPI-P&ID-Modell exportieren** (*CAD Tools \> Export DEXPI P&ID Model*) schreibt das P&ID des Fließbilds als DEXPI-2.0.1-Anlagenmodell, die Form, in der P&ID-Werkzeuge ihre Zeichnungen austauschen. Es sagt aus, was die P&ID-Zeichnung von *CAD* aussagt, mit denselben Kennzeichen, Leitungsnummern, Stutzenbezeichnungen und Kreisnummern. Die Datei enthält:

- **Apparate:** jede Grundoperation als Apparateklasse ihrer Art, mit ihrem Kennzeichen und einem Stutzen für jeden angeschlossenen Strom.

- **Teile in den Leitungen:** die Ventile, die Mischer und Teiler als T-Stücke, die Sicherheitsventile und die Messblenden.

- **Leitungen:** jeder Stoffstrom als Leitung mit ihrer Nummer, ihrem Medienschlüssel und ihrer Nennweite, vom Stutzen oder Teil, den sie verlässt, zu dem, in den sie eintritt. Zuläufe und Produkte enden an Anschlüssen zu anderen Blättern.

- **Instrumente:** jeder Regler und jede Anzeige als Instrument mit seinen Buchstaben und seiner Kreisnummer, dem Punkt, den es abtastet (ein Apparatestutzen oder eine Leitung), und bei einem Regler, der ein Ventil bewegt, dem Stellantrieb und dem Ventil.

- **Auslegungsdaten:** die Förderhöhe, die Leistung und der Durchfluss einer Pumpe, die Leistung eines Verdichters oder einer Turbine, die Wärmeleistung und die Fläche eines Erhitzers oder eines Wärmeübertragers und das Volumen eines Tanks oder eines Behälters, aus dem gelösten Fließbild.

- **Diagramm:** jeder Apparat dort, wo das Fließbild ihn hat, als einfacher Umriss mit seinem Kennzeichen gezeichnet, die Leitungen mit ihren Nummern und die Instrumentenblasen mit ihren Signalleitungen.

Ein Strom, der nach einer Leitungsnummer benannt ist, wie der Import eines P&ID ihn benennt (DN80-MNb-47121-75HB13), behält diese Nummer mit seiner Größe, seinem Medienschlüssel und seiner Rohrklasse in diesem Modell, in der P&ID-Zeichnung und in der Leitungsliste. Ein Fließbild, das aus einem P&ID erstellt wurde, geht daher mit den Leitungsnummern wieder hinaus, mit denen es gekommen ist. Energieströme, Anpassungen und andere logische Blöcke werden weggelassen, und die Hinweise im Protokoll des Fließbilds weisen darauf hin. Die Symbole des Diagramms sind einfache Umrisse, einfacher als die der P&ID-Zeichnung.

#### Import eines DEXPI-Modells

Eine DEXPI-Datei wird mit **CAD \> Fließbild aus Zeichnung importieren (PFD, P&ID)** (*CAD Tools \> Import Flowsheet from Drawing (PFD, P&ID)*) geöffnet, dem Assistenten des vorherigen Abschnitts: Wählen Sie auf der Seite *Zeichnung* die .xml-Datei und klicken Sie auf *Zeichnung lesen* (*Read the drawing*). Die Datei wird so gelesen, wie sie ist, sodass der KI-Assistent nicht benötigt wird und dieselbe Datei immer dieselbe Auslesung ergibt. Die Seite zeigt dann das Diagramm des Modells, wenn die Datei eines hat, mit einem Punkt auf jedem Apparat, und die anderen vier Seiten arbeiten so wie bei einer Zeichnung: Die Apparate und die Leitungen können korrigiert werden, die Komponenten und das Stoffdatenpaket werden auf der Seite *Prozess* gewählt, und die letzte Seite prüft, erstellt, löst und vergleicht.

##### Aus einem Prozessmodell

- **Gerät:** jeder Prozessschritt als DWSIM-Objekt seiner Art, mit dem Kennzeichen des Schritts. Quellen und Senken werden zu den offenen Enden der Zuläufe und Produkte. Absperr- und Rückschlagventile und einfache Transportschritte werden durchgereicht, und Misch- und Teilungsschritte werden zu Mischern und Teilern.

- **Ströme:** Temperatur, Druck und Massenstrom sowie die Zusammensetzung, angegeben als Massenstrom jeder Komponente, als Massenanteile oder als Molanteile. Molanteile werden mit den Molmassen der Komponenten in Massenströme umgerechnet, sobald diese auf der Seite *Prozess* gewählt sind. Wenn das Modell die Phasen eines Stroms angibt, kommt der Dampfanteil dazu und unterscheidet die Dampfausgänge von den Flüssigkeitsausgängen.

- **Ausgänge:** Die Rolle jedes Ports (Kopf- oder Sumpfprodukt, Dampf, Flüssigkeit) legt den Strom auf den passenden Ausgang eines Behälters oder einer Kolonne.

- **Kolonnen:** Eine Kolonne, zu der das Modell die Böden angibt, wird zu einer rigorosen Kolonne mit dieser Anzahl von Stufen zwischen dem Kondensator und dem Verdampfer und mit dem Rücklaufverhältnis des Modells. Ein Zulauf oder Seitenabzug, dessen Port zu einem Boden gehört, kommt auf diesen Boden. Einer, den das Modell an der Kolonne selbst lässt, kommt auf die mittlere Stufe und kann im Editor der Kolonne verschoben werden.

- **Apparatedaten:** die Wärmeleistung, Temperatur, der Druck, der Wirkungsgrad, das Druckverhältnis, die Fläche, der Gesamtwärmedurchgangskoeffizient und das Volumen, die ein Schritt für sich angibt. Sie werden dort verwendet, wo die Ströme den Apparat offen lassen: Ein Erhitzer oder ein Kühler ohne Austrittstemperatur übernimmt seine Wärmeleistung, ein Wärmeübertrager ohne Austrittstemperaturen übernimmt seine Wärmeleistung oder seine Fläche und seinen Gesamtwärmedurchgangskoeffizienten, ein Verdichter ohne Austrittsdruck übernimmt sein Druckverhältnis. Die Seite *Prüfen und erstellen* listet jeden Wert auf, der aus dem Modell übernommen wurde.

- **Regelkreise:** Jedes Instrumentierungssystem, das eine Größe misst und regelt, wird zu einem PID-Regler, der den gemessenen Strom oder Apparat liest und das Ventil bewegt, auf das die regelnde Aktivität wirkt.

- **Komponenten:** nach ihren Namen. Eine Komponente, deren Namen die Datenbank nicht hat, wird anhand der anderen Namen gesucht, die das Modell für sie angibt: ihre Kennung, ihren IUPAC-Namen, ihre ChEBI-Kennung oder eine CAS-Nummer in ihrer Beschreibung. Ein Modell, das Wasser nur als Oxidan oder als CHEBI:15377 benennt, findet also trotzdem Water. Die Seite *Prüfen und erstellen* sagt, welche Komponenten auf diese Weise gefunden wurden.

##### Aus einem Anlagenmodell (einem P&ID)

- **Gerät:** die gekennzeichneten Apparate nach ihrer Klasse: Pumpen, Verdichter, Wärmeübertrager, Behälter, Tanks, Kolonnen, Filter und die übrigen.

- **Ventile:** Die Ventile, die ein Stellantrieb bewegt, werden zu Regelventilen mit dem Kennzeichen ihres Kreises, und die Sicherheitsventile werden zu Sicherheitsventilen mit jeweils ihrem Ansprechdruck. Absperrventile, Rückschlagventile, Reduzierstücke und Flansche werden durchgereicht.

- **Rohrleitungen:** die Leitungen zwischen den Apparaten, jede mit ihrer Leitungsnummer (Größe, Medienschlüssel, Nummer und Rohrklasse). Blinde Abzweige, etwa Entleerungen und Instrumentenanschlüsse, werden weggelassen, und ein T-Stück mit mehr als zwei Leitungen wird zu einem Mischer oder einem Teiler. Anschlüsse zu anderen Blättern sind die offenen Enden der Zuläufe und Produkte.

- **Stutzen:** die Höhe jedes Stutzens an seinem Apparat, an der man oben von unten bei einem Behälter, einem Tank oder einer Kolonne unterscheidet.

- **Auslegungsdaten:** die Auslegungswärmeleistung und -fläche eines Wärmeübertragers, die Auslegungsförderhöhe einer Pumpe und das Fassungsvermögen eines Tanks, die als Spezifikation des Apparats verwendet werden. Eine Pumpe übernimmt die Druckerhöhung ihrer Förderhöhe auf Wasser (1000 kg/m3), die für das Fluid zu korrigieren ist. Der Auslegungsdruck und die Auslegungstemperatur jedes Apparats werden für die weiter unten beschriebene Prüfung behalten.

- **Regelkreise:** Jeder Kreis, der Druck, Temperatur, Durchfluss oder Füllstand regelt, wird zu einem PID-Regler, der die Leitung, den Stutzen oder den Apparat liest, die sein Messumformer abtastet, und sein Ventil bewegt.

Ein P&ID enthält keine Temperaturen, Drücke, Durchflüsse oder Zusammensetzungen, sodass das Fließbild, das es liefert, aus den Apparaten und ihren Verbindungen besteht: Geben Sie vor dem Lösen die Zuläufe und die Spezifikationen ein oder lesen Sie es zusammen mit einem Prozessmodell ein, wie als Nächstes beschrieben. Der Assistent behandelt es wie eine P&ID-Zeichnung und lässt die Sicherheitsventile sowie die Anschlüsse zur Fackel, zur Entleerung und zur Entlüftung weg.

##### Mehrere Dateien als eine Anlage

Mehrere DEXPI-Dateien können als eine Anlage gelesen werden: Wählen Sie sie im Dateidialog gemeinsam aus, und sie erscheinen im Feld durch Semikolons getrennt. Zwei Kombinationen werden verstanden:

- **Die Blätter eines P&ID:** werden dort verbunden, wo eine Leitung ein Blatt an einem Anschluss zu einem anderen Blatt verlässt und in ein anderes eintritt. Die Anschlüsse werden anhand des Verweises, den einer auf die Nummer des anderen macht, anhand einer gemeinsamen Nummer oder anhand der Leitungsnummer der Leitungen, die sie beenden, gepaart, und nur, wenn genau ein Paar passt. Das Bild zeigt die Blätter nebeneinander.

- **Ein P&ID und ein Prozessmodell derselben Anlage:** Das Prozessmodell gibt seine Strombedingungen, Durchflüsse und Zusammensetzungen sowie seine Apparatedaten an die Leitungen und Apparate des P&ID mit denselben Kennzeichen weiter, sodass das Fließbild die Details des P&ID (Regelventile, Regelkreise, Leitungsnummern) und die Daten des Prozessmodells hat. Ein Strom geht an die Leitung, die dieselben beiden Apparate verbindet, durch die Teile hindurch, die nur das P&ID hat. Verzweigungen, die in einem P&ID keine Kennzeichen haben, werden anhand der Apparate zugeordnet, die sie verbinden. Die Hinweise der letzten Seite sagen, wie viele Apparate und Ströme zugeordnet wurden.

##### Was die letzte Seite für ein Modell ergänzt

- **Regelkreise:** Die PID-Regler werden inaktiv erstellt. Sobald das Fließbild gelöst ist, übernimmt ein Druck-, Temperatur- oder Durchflusskreis den gelösten Wert dessen, was er misst, als Sollwert, und jeder Regler übernimmt die Öffnung seines Ventils als Ausgangswert, von dem er startet. Stellen Sie die Reglerparameter und den Sollwert eines Füllstandskreises vor einem dynamischen Lauf ein.

- **Auslegungsgrenzen:** Wenn ein P&ID den Auslegungsdruck und die Auslegungstemperatur seiner Apparate angibt, wird das gelöste Fließbild daran geprüft: Die Ergebnisse listen jeden Strom an einem Apparat auf, der über seinem Auslegungsdruck oder seiner Auslegungstemperatur oder unter seinen niedrigsten Werten liegt. Ein Wärmeübertrager wird an den weitesten Grenzen seiner beiden Seiten geprüft.

- **Sicherheitsventile:** Ein Sicherheitsventil kommt mit seinem Ansprechdruck, der in dem Hinweis steht, der es weglässt. Wenn es auf der Seite *Gerät* (*Equipment*) angehakt ist, wird es als Objekt *Sicherheitsventil* mit diesem Ansprechdruck erstellt, bei 10 % darüber vollständig geöffnet.

- **Rohrsegmente:** Wenn die Leitungen ihre Größe in der Leitungsnummer angeben, erzeugt *Rohrsegmente für die dimensionierten Leitungen* aus jeder ein Rohrsegment (*Pipe Segment*), nach der Leitung benannt, eine gerade Strecke von 10 m mit den Durchmessern ihrer Größe, die ihren wahren Verlauf von Hand oder mit **Import Pipe Segment from Piping Isometric** erhalten soll.

#### Aktualisierung eines Fließbilds aus einer neuen Revision

Ein Fließbild, das aus einer Zeichnung oder einem DEXPI-Modell erstellt wurde, kann auf den neuesten Stand gebracht werden, wenn eine neue Revision eintrifft. Öffnen Sie das Fließbild, importieren Sie die neue Revision mit CAD \> Fließbild aus Zeichnung importieren (PFD, P&ID) (*CAD Tools \> Import Flowsheet from Drawing (PFD, P&ID)*) und haken Sie auf der Seite *Prüfen und erstellen* (*Check and build*) die Option *Elemente mit denselben Tags aktualisieren, nichts hinzufügen* (*Update the items with the same tags, add nothing*) an. Die Option wird angezeigt, wenn das Fließbild bereits Apparate mit den Kennzeichen der Auslesung enthält, und die Schaltfläche heißt dann *Fließbild aktualisieren* (*Update the flowsheet*).

Die Aktualisierung findet jeden Apparat anhand seines Kennzeichens und jeden Strom anhand seines Kennzeichens oder der beiden Apparate, die er verbindet. Die Zuläufe übernehmen Temperatur, Druck, Durchfluss und Zusammensetzung der neuen Revision, die Apparate übernehmen ihre Spezifikationen (Austrittstemperaturen und -drücke, Teilungsverhältnisse und die Daten der Geräte), und wenn *Lösen und mit der Tabelle vergleichen* (*Solve and compare with the table*) angehakt ist, wird das Fließbild gelöst und mit den Stromdaten verglichen. Die Ergebnisse listen auf, wie viele Apparate und Leitungen gefunden wurden, welche Apparate und Leitungen der Revision im Fließbild fehlen und welche Apparate des Fließbilds in der Revision fehlen. Diese bleiben unverändert: Eine Aktualisierung fügt nichts hinzu, entfernt nichts und verbindet nichts neu, sodass eine Änderung an den Apparaten oder an den Rohrleitungen von Hand oder mit einem neuen Import vorgenommen wird.

#### Prüfungen mit den Beispielen

Die Exporte und der Import wurden mit den Beispielen, die mit DWSIM mitgeliefert werden, und mit dem Referenz-P&ID der DEXPI-Spezifikation gegeneinander geprüft:

- **Cavett-Problem, Prozessmodell:** Exportiert und wieder importiert, ergibt es dieselben Behälter, Ventile, Verdichter und Mischer mit denselben Strömen, die drei Recycles werden wieder als Schleifen gefunden, und die gelösten Ströme stimmen mit den exportierten Werten überein. Recycle-Blöcke werden als einfache Transportschritte geschrieben.

- **Cavett-Problem, P&ID und Prozessmodell zusammen:** Die beiden exportierten Dateien, als eine Anlage gelesen, ergeben ihre 12 Apparate und 17 Ströme mit ihren Daten zurück, und das neu erstellte Fließbild löst sich zu den exportierten Werten.

- **Aktualisieren:** Wenn der Zulauf im exportierten Modell um 10 % angehoben wurde, fand die Aktualisierung alle 12 Apparate und 17 Ströme, fügte nichts hinzu, und nach dem Lösen war jeder Stromdurchfluss um 10 % höher.

- **Kolonnen:** Die beiden Kolonnen des Beispiels zur Extraktivdestillation kommen als rigorose Kolonnen mit ihren 18 und 38 Böden, ihren Rücklaufverhältnissen und ihren Zuläufen auf den Stufen zurück, auf denen sie waren. Das neu erstellte Fließbild braucht zum Lösen weiterhin die Startwerte seines Recycles, die ein Modell nicht mitbringt.

- **Regelung:** Die beiden Regler des Beispiels zur Druck- und Füllstandsregelung eines Abscheiders kommen auf ihren Ventilen zurück, der Druckkreis mit dem gelösten Druck als Sollwert.

- **Referenz-P&ID:** Importiert und wieder exportiert, behielt es die Leitungsnummern aller Leitungen, die erstellt wurden, und seine beiden Regelkreise wurden zu Reglern auf ihren Ventilen.

#### DEXPI-Dateien und der KI-Assistent

Der KI-Assistent (*The AI Assistant*) kann über den Server, der mit pyDEXPI mitgeliefert wird (das Model Context Protocol), neben der Simulation an einer DEXPI-Datei arbeiten: Er lädt die Datei, sucht Apparate anhand des Kennzeichens, folgt den Rohrleitungen und listet die Apparate, die Leitungen und die Instrumente auf, sodass im Chat eine Frage gestellt werden kann wie die, welche Leitungen zu einem Tank führen oder wie die Auslegungsdrücke eines P&ID im Vergleich zu den Drücken des Fließbilds stehen. pyDEXPI wird eigenständig installiert (`pip install pydexpi[mcp]`, mit Python 3.12 oder neuer) und in die Datei `mcp_servers.json` des Assistenten als Server eingetragen, dessen Befehl `pydexpi-mcp` lautet.

#### Aus Skripten

Dieselben Werkzeuge laufen aus Skripten, mit dem Fließbild der Automation-API oder dem Fließbild `Inner` der FluentAPI:

- **CadExport.ExportDexpi(flowsheet, file):** schreibt das Prozessmodell.

- **CadExport.ExportDexpiPid(flowsheet, file):** schreibt das P&ID-Modell.

- **ImportFromDrawing(flowsheet, file, ...):** der CAD-Importe nimmt eine DEXPI-.xml-Datei, wo er eine Zeichnung oder eine gespeicherte Auslesung nimmt. Mehrere Dateien werden in einem Text übergeben, durch Semikolons getrennt, und `pipeSegments: true` erzeugt die Rohrsegmente.

- **UpdateFromDrawing(flowsheet, file, ...):** bringt das Fließbild mit einer neuen Revision auf den neuesten Stand.

Das Programm dwsim-dexpi läuft auch eigenständig: `dwsim-dexpi model.xml -o model.reading.json` schreibt die Auslesung als JSON-Datei, die der Assistent mit *Gespeicherte Auslesung öffnen* (*Open a saved reading*) öffnet, und es können mehrere Dateien auf einmal angegeben werden. Wenn ein Modell seine Werte für mehrere Fälle angibt (einen Auslegungsfall, einen Sommerfall und einen Winterfall), wird der Wert ohne Fall gelesen, sonst der erste. `--case NAME` liest die Werte dieses Falls, und die Hinweise der Auslesung listen die Fälle auf, die das Modell hat.

#### Einschränkungen

- **Stoffdatenpaket und Reaktionen:** Ein DEXPI-Modell hat beides nicht. Der Import fragt auf der Seite *Prozess* nach den Komponenten und dem Stoffdatenpaket, und Reaktoren werden ohne Reaktionen erstellt.

- **Komponentennamen:** Ein Modell, das seine Komponenten mit Buchstaben oder internen Codes benennt und keine CAS-Nummer und keine andere Kennung angibt, braucht sie von Hand gewählt.

- **Unvollständige Modelle:** Viele DEXPI-Prozessmodelle enthalten nur für einen Teil der Ströme Bedingungen. Die Prüfungen listen die Zuläufe auf, denen Temperatur, Druck oder Durchfluss fehlt.

- **Recycles und Startwerte:** Ein Modell enthält die Startwerte nicht, von denen ein Recycle oder eine Kolonne startet, sodass sie bei einem Fließbild mit Recycles zwischen Kolonnen möglicherweise eingegeben werden müssen, bevor es sich löst.

- **Pumpen:** Die Förderhöhe einer Pumpe wird zu einer Druckerhöhung mit der Dichte von Wasser.

- **Regelkreise:** Ein Kreis wird mit einer Messung und einem Ventil gelesen und kommt inaktiv. Ein Füllstandskreis behält den Standardsollwert, da ein stationärer Zustand keine Flüssigkeit in einem Behälter hält. Andere Regler als PID werden vom Export weggelassen.

- **Sicherheitsventile:** Ein Sicherheitsventil wird für sich allein erstellt. Es ist nicht an ein Fackelnetz angeschlossen.

- **Wärmeübertrager:** Die beiden Seiten werden als einfache Ein- und Ausgänge geschrieben und beim Import anhand ihrer Temperaturen wiedergefunden.

- **Fälle:** Der Import-Assistent liest einen Fall. Ein anderer Fall wird mit dem Programm dwsim-dexpi gelesen und als gespeicherte Auslesung geöffnet.

- **P&ID-Export:** Die Symbole sind einfache Umrisse, und die Isolierungskennzeichnung einer Leitungsnummer wird als Isolierungsart der Leitung geschrieben.

