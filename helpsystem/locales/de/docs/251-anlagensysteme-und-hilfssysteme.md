# Anlagensysteme und Hilfssysteme

#### Überblick {#überblick-72}

Eine Prozessanlage ist mehr als ihr Hauptprozess. Um ihn herum gibt es das Entlastungs- und Fackelsystem, die Entwässerungen, die Abwasserbehandlung und die Versorgungssysteme: Kühlwasser, Dampf, Brenngas, Stickstoff, Instrumentenluft und Löschwasser. Jedes dieser Systeme hat eigene Fließbilder, Rohrleitungslisten und Datenblätter, und die Ingenieure, die es auslegen, arbeiten meist getrennt vom Prozess daran.

DWSIM führt diese Systeme im selben Fließbild wie den Hauptprozess. Jedes Objekt und jeder Strom speichert das Anlagensystem, zu dem es gehört, und kann auch einen Bereich oder eine Einheit der Anlage speichern. Wenn ein Objekt keinem System zugeordnet ist, gehört es zum Hauptprozess, sodass ein Fließbild, das mit einer früheren Version gespeichert wurde, mit allen Objekten im Hauptprozess geöffnet wird. Wenn die Systeme zugeordnet sind, können das Fließbild, die 3D-Anlage, die CAD-Zeichnungen und die Berichte jeweils ein System zeigen, und DWSIM kann die Dokumente jedes Systems in einem eigenen Ordner erstellen.

Die Anlagensysteme, die Ansichten und die Dokumente eines Systems gehören zur Open-Source-Version von DWSIM, und zwar in beiden Oberflächen. Der Assistent für Hilfssysteme (*Auxiliary Systems wizard*), der der Anlage ganze Systeme hinzufügt, gehört zu DWSIM Patreon, und jedes System, das er hinzufügt, benötigt die Stufe der Blöcke, die es verwendet (Abschnitt [Der Assistent für Hilfssysteme](#sec:aux-wizard)).

#### Die Anlagensysteme

Ein Fließbild hat immer den Hauptprozess. Die anderen Systeme gehören zu den folgenden Arten, jede mit einem Standardnamen, einem Kürzel für die Zeichnungsnummern und einer Farbe:

- Entlastung und Fackel (REL);

- geschlossene Entwässerung (CDR), ölhaltige Abwasser- und Regenentwässerung (ODR, SDR);

- Abwasserbehandlung (ETP);

- Kühlwasser (CWS), Dampf und Kondensat (STM), Brenngas (FGS), Stickstoff (NIT), Instrumentenluft (IAS) und Löschwasser (FWS).

Sie können ein System umbenennen und sein Kürzel und seine Farbe ändern. Wenn Sie ein System entfernen, kehren seine Objekte in den Hauptprozess zurück; der Hauptprozess selbst kann nicht entfernt werden.

##### Zuordnung der Objekte

Öffnen Sie im Fließbildfenster **Ansicht \> Anlagensysteme \> Verwaltung der Anlagensysteme...** (*View \> Plant Systems \> Plant Systems Manager...*). Das Fenster listet oben die Systeme der Anlage mit Name, Kürzel, Art und Farbe auf und darunter die Objekte des Systems, das in der Liste ausgewählt ist. Die Objektliste zeigt das System und den Bereich jedes Objekts, und Sie können beides dort ändern. Die Schaltflächen **System hinzufügen** (*Add System*) und **System entfernen** (*Remove System*) verwalten die Liste der Systeme.

Sie können auch Objekte im Fließbild auswählen und sie über den Eintrag **Anlagensystem** (*Plant System*) des Kontextmenüs einem System zuordnen. In der plattformübergreifenden Oberfläche hat der Abschnitt Allgemeine Informationen (*General Info*) jedes Editors die Zeilen **Anlagensystem** (*Plant system*) und **Bereich oder Einheit** (*Area or unit*).

##### Vorschläge

DWSIM erkennt einige Objekte und schlägt ein System für sie vor. Wenn Sie auf **Systeme vorschlagen** (*Propose Systems*) klicken, listet das Fenster jeden Vorschlag mit dem Grund und einem Kontrollkästchen auf, und **Markierte Vorschläge anwenden** (*Apply the Checked Proposals*) wendet die Vorschläge an, die Sie behalten. DWSIM schlägt die folgenden Systeme vor:

- die Fackelnetze (RELIEF-NET und FLARE) und die Fackeln werden dem System Entlastung und Fackel zugeordnet, und das Löschwassernetz (FW-NET) wird dem System Löschwasser zugeordnet;

- der Austrittsstrom eines Sicherheitsventils wird Entlastung und Fackel zugeordnet, während das Ventil selbst wie in einem R&I-Fließbild bei der Ausrüstung bleibt, die es schützt;

- die Abwasserblöcke werden der Abwasserbehandlung zugeordnet, aber nur, wenn das Fließbild auch andere Grundoperationen enthält, weil sie in einer Abwasseranlage den Hauptprozess bilden;

- ein Strom aus reinem Wasserdampf wird Dampf zugeordnet, und ein Strom aus reinem Stickstoff wird Stickstoff zugeordnet;

- ein Strom zwischen zwei Objekten desselben Hilfssystems wird diesem System zugeordnet, ebenso ein Strom, der an einem Ende ein Objekt eines Hilfssystems hat und am anderen Ende mit keinem Objekt verbunden ist.

##### Ansichten

Das Menü **Ansicht \> Anlagensysteme** (*View \> Plant Systems*) bietet drei Ansichten des Fließbilds:

- **Nach System einfärben** (*Colour by system*) zeichnet um jedes Objekt eines Hilfssystems einen Halo in der Farbe seines Systems, mit einer Legende unten rechts;

- **Ein System zeigen** (*Show one system*) zeichnet das gewählte System vollständig und stellt den Rest der Anlage blass dar;

- **Systeme ausblenden** (*Hide the systems*) kehrt zum normalen Fließbild zurück.

Das 3D-Fenster folgt der Ansicht: Die Elemente jedes Systems nehmen dessen Farbe an, oder sie werden blass dargestellt, wenn ein anderes System gezeigt wird. Wenn Sie ein System oder die Ansicht ändern, wird die 3D-Szene neu aufgebaut.

#### Die Dokumente eines Systems

Wenn die Anlage Hilfssysteme hat, haben die Dialoge des Menüs CAD (*CAD Tools*) eine Zeile **Anlagensystem** (*Plant system*); siehe dazu den Abschnitt über Zeichnungen mit CADCraft. Die Zeile wirkt wie folgt:

- für das PFD und das R&I-Fließbild zeichnet DWSIM nur das gewählte System. Eine Leitung, die die Grenze des Systems überschreitet, endet an einem Blattverbinder, der die Ausrüstung auf der anderen Seite nennt, etwa “FROM PRO E-101”, und die Zeichnungsnummer enthält das Kürzel des Systems, etwa PFD-CWS-001;

- bei den Ausrüstungszeichnungen, den Isometrien und den Datenblättern markiert DWSIM nur die Elemente des gewählten Systems;

- für den Aufstellungsplan zeichnet DWSIM die ganze Anlage und gibt der Ausrüstung des gewählten Systems dickere Umrisse in dessen Farbe, mit einem Vermerk, der das System nennt.

Die Berichtsfenster beider Oberflächen haben ein Feld **Anlagensystem** (*Plant system*), mit **Gesamte Anlage** (*Whole plant*) als Standardwert. Wenn Sie ein System wählen, listen die Abschnitte, die jedes Objekt auflisten, nur die Objekte dieses Systems auf, das Bild des Fließbilds zeigt das System und stellt den Rest blass dar, und der Untertitel nennt das System. Die Abschnitte, in denen Sie die Objekte selbst gewählt haben, behalten Ihre Auswahl.

Das Fenster Anlagensysteme (*Plant Systems*) hat zwei weitere Schaltflächen für das ausgewählte System:

- **Dokumente erstellen** (*Make the Documents*) erstellt das PFD, das R&I-Fließbild, den Aufstellungsplan, die Datenblätter und die Ausrüstungszeichnungen des Systems, mit seiner Ausrüstungsliste und Rohrleitungsliste als CSV-Dateien und einer Simulationsdatei des Systems, in einem eigenen Ordner (zum Beispiel “CWS - Kühlwasser”) neben den anderen Zeichnungen und öffnet dann den Ordner. Die Zeichnungen benötigen CADCraft;

- **Als Simulation speichern...** (*Save as Simulation...*) schreibt das System in eine eigene Simulationsdatei. Die Datei enthält die Objekte des Systems und die Ströme, die seine Grenze überschreiten, mit ihren Zuständen, sodass sie mit eigenen Zuläufen und Produkten geöffnet wird.

#### Der Assistent für Hilfssysteme {#sec:aux-wizard}

Der Assistent für Hilfssysteme (*Auxiliary Systems wizard*) fügt der Anlage ganze Systeme hinzu. Öffnen Sie ihn im Fließbildfenster über **Ansicht \> Anlagensysteme \> Hilfssysteme hinzufügen...** (*View \> Plant Systems \> Add Auxiliary Systems...*) oder über die Schaltfläche **Hilfssysteme hinzufügen...** des Fensters Anlagensysteme. Berechnen Sie das Fließbild, bevor Sie den Assistenten öffnen, weil die Systeme aus den Ergebnissen des Prozesses ausgelegt werden.

Der Assistent hat die folgenden Schritte:

1.  **Hauptprozess** (*Main Process*) bietet an, zuerst die Vorschläge von DWSIM anzuwenden, damit die Objekte, die DWSIM erkennt, den Hauptprozess verlassen;

2.  **Systeme** (*Systems*) listet die Systeme, die der Assistent hinzufügen kann, jeweils mit einer kurzen Beschreibung auf. Wenn ein System diesem Fließbild nicht hinzugefügt werden kann, erscheint es als nicht verfügbar mit dem Grund, und wenn ein System eine höhere Stufe von DWSIM Patreon benötigt, zeigt es die Stufe an und bleibt gesperrt;

3.  ein Schritt für jedes gewählte System, mit seiner Grundlage und einer Vorschau dessen, was es hinzufügen wird;

4.  **Überprüfen** (*Review*) fasst die Systeme zusammen, bevor DWSIM sie erstellt.

Wenn Sie auf Fertig stellen (*Finish*) klicken, fügt DWSIM die Objekte jedes Systems unterhalb der Zeichnung in einem eigenen Bereich ein, verbindet sie miteinander und mit den Strömen der Anlage und ordnet sie ihrem System zu. Die Objekte, die bereits im Fließbild waren, bleiben an ihrem Platz. Wenn eine Kennzeichnung bereits vergeben ist, erhält das neue Objekt ein Suffix, etwa E-1-2. Der gesamte Assistent lässt sich in einem einzigen Schritt rückgängig machen.

##### Entlastung und Fackel

Der Schritt fragt nach dem Gegendruck an den Austritten der Sicherheitsventile, die in die Fackel abblasen (standardmäßig 1.5 bar), und danach, ob die Anlage die Flüssigkeit des Fackelsammlers entwässert. Die Vorschau gibt die Anzahl der Sicherheitsventile, die größte Last zur Fackel, die Art der Fackel und die Größe des Sammlers an. DWSIM schaltet mit dieser Grundlage das Entlastungssystem der 3D-Anlage ein (siehe den Abschnitt DWSIM 3D: das Fließbild als 3D-Anlage). Auf Stufe 3 von DWSIM Patreon kann der Assistent auch das Fackelnetz RELIEF-NET mit seinen Strömen im Entlastungssystem in das Fließbild einfügen.

##### Geschlossene Entwässerung

Die Entwässerungen der brennbaren oder giftigen Fluide laufen zu einem geschlossenen Entwässerungsbehälter, und seine Pumpe entleert ihn in einer Stunde in den Slop-Tank. Der Schritt fragt nach dem Druck, oberhalb dessen eine gefährliche Entwässerung zwei Ventile in Reihe erhält (standardmäßig 10 bar Überdruck). Im Fließbild ist der Zulauf des Behälters die Flüssigkeit des größten gefährlichen Inhalts, mit dem Durchsatz der Pumpe. Die Objekte sind der Behälter V-CDR, die Pumpe P-CDR, der Mischer MIX-SLOP und der Slop-Tank TK-SLOP.

##### Ölhaltige Abwasser- und Regenentwässerung

Die Trichter der Entwässerungen von Wasser und inerten Fluiden und das Regenwasser der befestigten Prozessfläche laufen zu einem Öl-Wasser-Abscheider (API 421). Der Schritt fragt nach der Bemessungsregenspende der örtlichen IDF-Kurve (standardmäßig 120 mm/h), dem Abflussbeiwert (0.9) und dem Ölgehalt des ölhaltigen Wassers (1 %). Der Regenabfluss beträgt Q = C i A über der befestigten Fläche. Der Abscheider OWS leitet sein Öl in den Slop-Tank, wenn die geschlossene Entwässerung im selben Lauf hinzugefügt wird, und sein Wasser OWS-WATER weiter zur Abwasserbehandlung. Dieses System benötigt Wasser unter den Komponenten.

##### Abwasserbehandlung

Der Schritt **Abwasserquellen** (*Effluent Sources*) listet die Wasserprodukte der Anlage auf, also die Produktströme, die zu mindestens 90 % aus Wasser bestehen, und Sie können bis zu sechs davon wählen. Das Wasser des Öl-Wasser-Abscheiders steht auf der Liste, wenn die ölhaltige Entwässerung im selben Lauf hinzugefügt wird.

Der Schritt **Abwasserqualität** (*Effluent Quality*) gibt den CSB an, den DWSIM aus dem theoretischen Sauerstoffbedarf der gelösten organischen Stoffe der Quellen schätzt, und den Ölgehalt, den es aus den schweren Kohlenwasserstoffen schätzt. Korrigieren Sie den CSB und geben Sie die abfiltrierbaren Stoffe, den Gesamt-Kjeldahl-Stickstoff, das Ammonium, die Alkalinität und den pH-Wert aus den Daten der Anlage ein.

Der Schritt **Behandlungsstufen** (*Treatment Train*) schlägt die Stufen aus dieser Qualität vor, und Sie können sie ändern:

- Druckentspannungsflotation, wenn Öl vorhanden ist;

- pH-Neutralisation, wenn der pH-Wert außerhalb von 6 bis 9 liegt;

- Belebtschlammverfahren oder ein UASB-Reaktor vor dem Belebtschlammverfahren, wenn der CSB über 2 000 mg/L liegt;

- ein optionaler Tertiärfilter mit UV-Desinfektion.

Die Behandlungskette beginnt mit der Zulaufcharakterisierung der Abwasserblöcke (siehe den Abschnitt über die Zulaufcharakterisierung der Abwasserblöcke) und endet im Strom ETP-EFFLUENT. Der Assistent fügt der Simulation die Komponenten der Abwasserblöcke hinzu (und die Gase des Biogases, wenn der UASB-Reaktor gewählt ist), und die Kette erhält ein eigenes NRTL-Stoffdatenpaket, sodass sich das Stoffdatenpaket des Prozesses nicht ändert. Das Belebtschlammverfahren verwendet den idealen Nachklärer innerhalb des Blocks. Die Abwasserbehandlung benötigt Stufe 2 von DWSIM Patreon.

##### Kühlwasser

Jeder Kühler und jeder Kondensator des Prozesses, dessen Austritt mindestens 5 K über der Vorlauftemperatur liegt, erhält einen Kühlwasserverbraucher. Der Schritt fragt nach der Vorlauf- und der Rücklauftemperatur (standardmäßig 30 und 40 °C), und die Vorschau gibt den Kühlwasserstrom, die Verdunstung des Kühlturms und dessen Zusatzwasser mit der Abflutung bei einer Eindickungszahl von 5 an. Wenn der Austritt eines Kühlers zu kalt für Kühlwasser ist, weist die Vorschau darauf hin, und der Kühler wird ausgelassen.

Jeder Verbraucher ist ein Erhitzer, der seine Wärmeleistung aus dem Energiestrom seines Kühlers liest, sodass das Kühlwasser dem Prozess folgt, wenn sich dessen Wärmeleistungen ändern. Die Rückläufe werden zusammengeführt und durchlaufen den Kühlturm, der das Wasser wieder auf die Vorlauftemperatur abkühlt, und die Pumpe P-CW und eine Rückführung schließen den Kreislauf.

##### Dampf

Jeder Erhitzer und Verdampfer bis 240 °C erhält Dampf der niedrigsten Druckstufe, die seine Austrittstemperatur erreicht: Niederdruck (5 bar) bis 130 °C, Mitteldruck (12 bar) bis 170 °C und Hochdruck (42 bar) bis 240 °C. Eine Speisewasserpumpe und der Kessel B-STM erzeugen Dampf auf der höchsten benötigten Druckstufe, und Reduzierventile speisen die niedrigeren Druckstufen. Jeder Verbraucher erhält einen Dampfkondensator, und das Kondensat wird gesammelt. Der Schritt fragt nach der Temperatur des Speisewassers (standardmäßig 105 °C). Die Dampfströme stammen aus den Wärmeleistungen des berechneten Fließbilds, sodass sie dem Prozess nicht folgen, wenn er sich später ändert.

##### Brenngas

Die Erhitzer über 240 °C sind befeuerte Erhitzer. Erdgas strömt durch den Tropfenabscheider V-FG und das Druckregelventil PCV-FG zu den Brennern der befeuerten Erhitzer und des Dampfkessels, wenn Dampf im selben Lauf hinzugefügt wird. Der Brennstoff jedes Brenners ist seine Wärmeleistung, geteilt durch den Wirkungsgrad (standardmäßig 85 %) und durch den Heizwert von Erdgas. Der Assistent fügt der Simulation Methan hinzu, wenn es fehlt.

##### Stickstoff

Ein Luftverdichter, ein Nachkühler und ein PSA-Generator erzeugen Stickstoff mit etwa 99.5 %, der über einen Pufferbehälter zu den Verbrauchern gelangt. Jeder Tank erhält den Stickstoff, der die abgepumpte Flüssigkeit ersetzt, jeder Behälter und jede Kolonne erhält eine Spülung (standardmäßig 2 Nm<sup>3</sup>/h), und Sie können weitere Verbraucher hinzufügen. Der Assistent fügt der Simulation Stickstoff und Sauerstoff hinzu, wenn sie fehlen.

##### Instrumentenluft

Ein Verdichter, ein Nachkühler und ein Pufferbehälter versorgen die Regelventile der Anlage. DWSIM zählt einen Regelkreis für jedes Ventil, jeden Behälter, jeden Tank, jeden Erhitzer, Kühler und Wärmeübertrager, jede Pumpe und jeden Verdichter des Prozesses und drei für jede Kolonne, und jedes Regelventil verbraucht standardmäßig 1.5 Nm<sup>3</sup>/h. Sie können weitere Verbraucher hinzufügen, etwa die Analysatoren und die Werksluft.

##### Löschwasser

Der Assistent Löschwassersystem (*Fire Water System*) baut das Netz FW-NET in der Anlage mit seinen Standardwerten auf: Hydranten auf einer Ringleitung und die neueste Norm des Standorts. Der Schritt fragt nach der Art des Systems und dem Standort, und im Brandschutzfenster können Sie das Netz danach bearbeiten. Das Löschwasser benötigt Stufe 3 von DWSIM Patreon.

#### Verwendung in Skripten

Die FluentAPI stellt die Systeme über `flowsheet.Systems` bereit: Sie fügt Systeme hinzu, bearbeitet und entfernt sie, ordnet Objekte und Bereiche zu, listet die Mitglieder eines Systems auf und schlägt die Systeme, die DWSIM erkennt, vor und wendet sie an. `flowsheet.Systems.SaveSystem(id, path)` speichert ein System als Simulation, und `CadExport.ExportSystemPFD` und `CadExport.ExportSystemDocuments` erstellen seine Zeichnungen und Dokumente.

#### Hinweise und Einschränkungen

- Die Hilfssysteme werden aus den Ergebnissen des Prozesses zum Zeitpunkt der Ausführung des Assistenten ausgelegt. Nur das Kühlwasser liest die Wärmeleistungen des Prozesses; die anderen Systeme behalten die Ströme dieses Zeitpunkts, führen Sie den Assistenten daher nach einer großen Änderung erneut auf einer Kopie der Anlage aus.

- Der Moving-Bed-Biofilmreaktor wird in der Abwasserbehandlung nicht angeboten, weil sein stationärer Zustand mit einem separaten Nachklärer bei der ersten Auslegung nicht konvergiert.

- Die Instrumentenluft und der Stickstoff sind Schätzungen aus Faustregeln und der Anzahl der Ausrüstungen im Fließbild; ersetzen Sie sie durch die Daten des Projekts, sobald Sie diese haben.

- Die klassischen Objekteditoren haben keine Zeilen für System und Bereich. Verwenden Sie stattdessen das Kontextmenü und das Fenster Anlagensysteme (*Plant Systems*).

