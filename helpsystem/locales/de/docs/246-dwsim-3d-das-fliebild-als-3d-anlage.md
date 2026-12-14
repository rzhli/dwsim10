# DWSIM 3D: das Fließbild als 3D-Anlage

DWSIM 3D zeigt das Fließbild als 3D-Anlage in einem eigenen Fenster, und das Fenster bleibt im Gleichschritt mit dem Fließbild, während Sie arbeiten. Es ist in beiden Oberflächen und unter Windows, Linux und macOS Teil von DWSIM und benötigt kein SolidCraft: DWSIM dimensioniert die Ausrüstung aus der Simulation, wie beim 3D-Anlagenmodell, und das Fenster zeichnet sie mit einer Spiel-Engine (Godot), mit Licht, Schatten, Wetter und Ton. Außer die Anlage anzusehen, können Sie die Ausrüstung anordnen, das Fließbild in 3D aufbauen, ein Video aufnehmen, das über die Anlage fliegt, und das Gelände um die Anlage aufbauen, dessen Kosten und Materialien in die Techno-ökonomische Analyse (*Techno-Economic Analysis*) und die Ökobilanz eingehen können.

#### Das Fenster öffnen

CAD \> 3D-Designer/-Viewer (*CAD Tools \> 3D Designer/Viewer*) öffnet das Fenster für das Fließbild, das vor Ihnen liegt. DWSIM startet das Fenster als eigenes Programm und spricht über eine lokale Verbindung mit ihm, sodass DWSIM weiterarbeitet, wenn das Fenster sich schließt oder ausfällt, und das Menü es wieder öffnet. Das Fenster schließt sich, wenn Sie das Fließbild schließen. Das Fenster verwendet Vulkan (und Metal auf Macs mit Apple Silicon); wenn der Rechner kein Vulkan hat, wie in manchen virtuellen Maschinen, verwendet es OpenGL mit weniger Effekten.




![Das 3D-Fenster mit dem Beispiel der Erdgasaufbereitungsanlage im Bearbeitungsmodus. Die linke und die untere Leiste treffen sich in der linken unteren Ecke, die Karte des gewählten Verdichters ist oben rechts, das Feld Place für genaue Koordinaten ist unten rechts, und das Feld Einstellungen (<em>Settings</em>), auf seinen Titel zusammengeklappt, liegt über der unteren Leiste.](images/screens_3d/window.png)

*Das 3D-Fenster mit dem Beispiel der Erdgasaufbereitungsanlage im Bearbeitungsmodus. Die linke und die untere Leiste treffen sich in der linken unteren Ecke, die Karte des gewählten Verdichters ist oben rechts, das Feld Place für genaue Koordinaten ist unten rechts, und das Feld Einstellungen (<em>Settings</em>), auf seinen Titel zusammengeklappt, liegt über der unteren Leiste.*



DWSIM dimensioniert jedes Element aus der Simulation: Behälter und Kolonnen aus ihren Durchmessern und Höhen, Wärmeübertrager aus ihrer Fläche, Pumpen, Verdichter und Expander aus ihrer Leistung und Reaktoren aus ihrem Volumen. Die Stoffströme werden zu Rohrleitungen, die über eine Rohrbrücke verlaufen, ein Energiestrom ist ein rotierender goldener Blitz mit gestrichelten Verbindungen zu den Stutzen, die er verbindet, ein logischer Block (Anpassung, Spezifikation, Rückführung) ist eine Kugel mit zwei Ringen auf einem Mast, und ein Regler ist ein alter Computerschrank mit blinkenden Lampen. Eine CAPE-OPEN-Kolonne, etwa eine ChemSep-Kolonne, wird als Kolonne mit ihrem Kondensator, ihrem Verdampfer und ihren Bühnen gezeichnet, mit einem Durchmesser, der aus ihrem Zulauf geschätzt wird. Die Grundoperationen der Erweiterungen sind Blöcke ihrer Größe, es sei denn, sie zeichnen sich selbst (siehe Grundoperationen, die sich selbst zeichnen, weiter unten).

#### Die Leisten, die Menüs und die Suche

Das Fenster hält seine Werkzeuge in zwei Leisten mit Symbolen, nach dem Vorbild von Stellarium und von Aufbauspielen: Eine Leiste läuft am linken Rand entlang und die andere am unteren, und sie treffen sich in der linken unteren Ecke. Die Schaltfläche in der Ecke blendet beide Leisten aus und wieder ein. Wenn Sie die Maus auf einem Symbol ruhen lassen, nennt eine Kurzinfo seinen Namen und seine Taste. Ein Symbol erledigt entweder sofort seine Aufgabe oder öffnet ein Menü neben der Leiste. Nur ein Menü bleibt jeweils offen, und Esc oder ein Klick außerhalb schließt es. Ein Streifen oben links gibt den Namen des Fließbildes, die Anzahl seiner Elemente und Leitungen, die Warnungen, den Modus des Fensters und eine Schaltfläche für den DWSIM-Assistenten (*DWSIM Assistant*) an.

- **Die linke Leiste:** Sie enthält, was Sie in die Szene stellen oder in ihr zeigen. **Gerät** (*Equipment*) (P) listet die Gruppen der DWSIM-Palette auf, **Gelände** (*Site*) (U) listet die Kategorien der Objekte des Geländes auf, **Ebenen** (*Layers*) schaltet die Beschriftungen, die Werte, die Live-Anzeigen, die Isolierung, die Rohrbrücke, das Raster und die Animation ein und aus, und **Umgebung** (*Surroundings*) wechselt zwischen Mittag und Nacht, schaltet durch das Wetter und schaltet den Ton ein und aus.

- **Die untere Leiste:** Sie enthält, was Sie jetzt tun. Das Schloss schaltet den Bearbeitungsmodus ein und aus (F3). **Auswahl** (*Selection*) öffnet den Editor des gewählten Elements, rahmt es ein, fragt den DWSIM-Assistenten danach, dreht es, hebt es oder senkt es, und **Ansicht** (*View*) enthält die isometrischen Ansichten, den Grundriss, die Vorder- und die Seitenansicht, die Drehungen um 90 Grad und den Zoom. Mit den nächsten Symbolen gehen Sie als Feldbediener durch die Anlage (F2), starten den Überflug (B), folgen einer Person (J) und unterhalten sich mit dem DWSIM-Assistenten (F12). Die letzten Symbole klappen die Felder auf ihre Titel zusammen, öffnen die Suche (Strg+K) und öffnen die Liste der Tasten und der Maus (F1).

- **Die Menüs mit Kacheln:** In den Menüs Gerät und Gelände öffnet sich neben dem Menü ein Feld mit Kacheln, wenn die Maus über eine Gruppe fährt, mit einem Bild und dem Namen jedes Objekts und im Menü Gelände auch mit seinen Kosten. Wenn Sie auf eine Kachel klicken, schließen sich die Menüs, das Objekt kommt zur Maus, und ein Streifen am unteren Rand des Fensters sagt, was das Werkzeug in der Hand tut. Esc oder die rechte Maustaste legt das Werkzeug ab.

- **Das Feld Einstellungen:** Das Feld Einstellungen (*Settings*) über der unteren Leiste enthält die Einstellungen, die einen Wert benötigen: die Uhrzeit, den Tageszyklus, das Wetter, die Qualität des Bildes, die Beschriftungen, die HDR-Anzeige, den Ton, den Durchfluss in den Rohrleitungen, den Halt des Überflugs und die Zeilen des Anlagenmodells, der Punktwolke und der Feldstation. Ein Klick auf seinen Titel klappt es zu und wieder auf.




![Das Menü Gerät (<em>Equipment</em>) mit geöffneter Gruppe Exchangers. Das Feld oben im Menü durchsucht die Palette nach Name oder Funktion.](images/screens_3d/equipment_menu.png)

*Das Menü Gerät (<em>Equipment</em>) mit geöffneter Gruppe Exchangers. Das Feld oben im Menü durchsucht die Palette nach Name oder Funktion.*



**Die Suche:** Strg+K oder die Lupe der unteren Leiste öffnet ein Feld oben im Fenster. Während Sie tippen, listet das Feld die Befehle aller Menüs auf, mit dem Menü, das jeden enthält, und seiner Taste, dazu die Gruppen und die Objekte der Palette und die Objekte der Anlage nach ihren Bezeichnungen. Die Pfeiltasten bewegen sich durch die Liste, und die Eingabetaste oder ein Klick führt die hervorgehobene Zeile aus. Ein Befehl wird ausgeführt, eine Gruppe öffnet das Menü Gerät an dieser Stelle, ein Objekt der Palette kommt zur Maus, um platziert zu werden, und eine Bezeichnung wählt ihr Objekt aus und zentriert die Ansicht darauf. Wenn die Anordnung gesperrt ist, sind die Befehle, die sie ändern würden, mit (edit mode) markiert, und sie sagen Ihnen nur, wie Sie die Anordnung entsperren. Esc leert zuerst das Feld und schließt es dann.




![Die Suche nach exch: die Wärmeübertrager der Palette, jeweils mit ihrer Gruppe, mit (edit mode) markiert, weil die Anordnung gesperrt ist.](images/screens_3d/search.png)

*Die Suche nach exch: die Wärmeübertrager der Palette, jeweils mit ihrer Gruppe, mit (edit mode) markiert, weil die Anordnung gesperrt ist.*



**Simulationsmodus und Bearbeitungsmodus:** Das Fenster öffnet sich im Simulationsmodus mit gesperrter Anordnung, sodass ein Klick oder ein Ziehen die Ausrüstung nicht versehentlich verschieben kann. In diesem Modus schauen Sie sich um, wählen Elemente aus, öffnen ihre Editoren, gehen durch die Anlage und verwenden jedes Werkzeug, das sie nicht ändert. F3, das Schloss der unteren Leiste oder die Modusschaltfläche des oberen Streifens wechseln in den Bearbeitungsmodus, in dem Sie Ausrüstung verschieben, hinzufügen, verbinden und löschen und das Gelände aufbauen. Der obere Streifen sagt, welcher Modus aktiv ist, und wenn Sie im Simulationsmodus versuchen, die Anlage zu ändern, sagt Ihnen das Fenster, wie Sie sie entsperren. Eine Feldstation und ein Bildschirm des Leitstands bleiben immer im Simulationsmodus.

**Sprache:** Das Fenster folgt der Sprache von DWSIM. Wenn DWSIM auf Portugiesisch läuft, sind die Menüs, die Felder, die Hilfe und die Meldungen des Fensters auf Portugiesisch. Die Namen der Ausrüstung und ihrer Eigenschaften kommen unverändert von DWSIM, ebenso die Texte, die DWSIM selbst für das Fenster schreibt, etwa der Status des digitalen Zwillings, die Anweisungen eines Rundgangs, die Legende einer Fackelstudie und die Warnungen des Feldes. Diese Texte bleiben auf Englisch.

#### Der Aufstellungsplan

Wenn DWSIM die Ausrüstung zum ersten Mal platziert, behält es die Spalten und Zeilen der Fließbildzeichnung bei und packt sie eng zusammen, sodass die Anlage aussieht wie der Aufstellungsplan einer echten Anlage. Die Anordnung lässt Platz für die Personen und die Fahrzeuge, die die Ausrüstung erreichen müssen:

- **Gehwege:** Zwischen zwei Elementen liegen mindestens 3 m freier Raum, sodass Personen und ein Gabelstapler jedes Element erreichen können.

- **Zufahrten:** Wenn die Anlage in einer Richtung länger als 25 m ist, öffnet DWSIM 6 m breite Zufahrten quer durch sie, eine je 40 m Anlage, sodass ein Feuerwehrfahrzeug oder ein Mobilkran hineinkommen kann.

- **Rohrleitungen in der Höhe:** Wenn eine Rohrleitung tief über einen Gehweg oder eine Zufahrt laufen würde, hebt DWSIM sie an, sodass über den Gehwegen 2.5 m und über den Zufahrten 5 m Durchgangshöhe frei bleiben. Die Abschnitte, die zu den Stutzen hinunterführen, bleiben, wo sie sind.

- **Rohrstützen:** Die Rohrleitungen, die nicht auf der Rohrbrücke verlaufen, stehen auf Stahlstützen in einem 6-m-Raster, und wenn mehrere Rohrleitungen nebeneinander laufen, teilen sie sich einen Rahmen mit einem Querträger. Die Stützen stehen nicht auf den Elementen, auf der Brücke oder in den Zufahrten.

Diese Anordnung ist nur ein Anfang. Wenn Sie ein Element verschieben, behält DWSIM den Platz, den Sie ihm gegeben haben, und verlegt die Rohrleitungen und platziert die Stützen um es herum neu.




![Das Beispiel der Erdgasaufbereitungsanlage mit Turboexpansion im 3D-Fenster: die Gehwege zwischen den Elementen, die darüber angehobenen Rohrleitungen und die Stützen, die die Rohrleitungen tragen, die die Brücke verlassen.](images/screens_3d/layout.jpg)

*Das Beispiel der Erdgasaufbereitungsanlage mit Turboexpansion im 3D-Fenster: die Gehwege zwischen den Elementen, die darüber angehobenen Rohrleitungen und die Stützen, die die Rohrleitungen tragen, die die Brücke verlassen.*



#### Grundoperationen, die sich selbst zeichnen

Eine Grundoperation einer Erweiterung kann ein eigenes 3D-Modell mitbringen, und dann zeichnet das Fenster dieses Modell anstelle des Blocks der Operation. Das Rohrnetz (*Pipe Network*) von DWSIM Plus (Patreon) tut das, wenn seine Knoten Anlagenpositionen haben: Seine Rohrleitungen, Hydranten, Monitore, Pumpen, Behälter, geschützten Tanks und Gebäude erscheinen dort, wo sein Entwerfer sie platziert hat, zentriert auf den Block. Wenn die Knoten eines Netzes keine Anlagenpositionen haben, bleibt das Netz ein Block.

Das Fenster zeigt dieses Modell schreibgeschützt. Wenn Sie auf einen beliebigen Teil davon klicken, wählt das Fenster die ganze Operation aus, sodass ein Ziehen sie verschiebt und T sie als ein Stück dreht. Ein Doppelklick öffnet den Editor der Operation, in dem Sie ihre Rohrleitungen, Knoten und Ausrüstung ändern, und die 3D-Ansicht folgt den Änderungen, die Sie dort vornehmen.




![Das Beispiel Rohrnetz (<em>Pipe Network</em>) - Löschwassernetz im 3D-Fenster: Das Netz wird innerhalb seines Blocks gezeichnet und als ein Element ausgewählt.](images/screens_3d/network.jpg)

*Das Beispiel Rohrnetz (<em>Pipe Network</em>) - Löschwassernetz im 3D-Fenster: Das Netz wird innerhalb seines Blocks gezeichnet und als ein Element ausgewählt.*



#### Ansichten und Tasten

Die Kamera hält sich an feste Ansichten, wie in einer technischen Zeichnung, sodass die Anlage sich immer gleich liest. Wenn die Maus über einem Element oder einer Leitung steht, umrandet das Fenster sie und zeigt ihre Bezeichnung und ihre Größe.

- **Ansichten:** Die Tasten 1 bis 4 geben die vier isometrischen Ansichten, 5 den Grundriss, und 6 und 7 die Vorderansicht und die rechte Seitenansicht. Q und E drehen die Ansicht um 90 Grad, und F passt die ganze Anlage ein.

- **Maus:** Ein Linksklick wählt ein Element aus (Strg fügt zur Auswahl hinzu), und ein Doppelklick öffnet seinen Editor. Die rechte Taste dreht die Ansicht, die mittlere Taste (oder Umschalt und die rechte Taste) verschiebt sie, und das Rad zoomt. Wenn Sie den Boden mit der linken Taste ziehen, verschiebt sich die Ansicht, und mit Umschalt oder Alt dreht sie sich. Umschalt+F rahmt die Auswahl ein. Nur die ausgewählten Elemente zeigen ihre Bezeichnungen, damit die Bezeichnungen die Anlage nicht überfüllen, und L oder Alle Beschriftungen (*All labels*) im Menü Ebenen (*Layers*) zeigt die Bezeichnungen aller Elemente.

- **Ebenen:** Das Menü Ebenen der linken Leiste und seine Tasten blenden die Bezeichnungen aller Elemente (L), die Werte an der Anlage (V), die Live-Anzeigen und die Beschriftungen des Zwillings (H), die Isolierung (I), die Rohrbrücke (R), das Raster (G) und die Animation (A) ein oder aus. O blendet das Gelände um die Anlage ein oder aus, und F1 öffnet die nach ihrer Funktion gruppierte Liste der Tasten und der Maus.

**Beschriftungen, die Platz machen:** Wenn die Bezeichnungen oder die Werte die Anlage überfüllen, schiebt das Fenster die Beschriftungen auseinander, damit sie sich weder gegenseitig noch die Felder verdecken, und blendet die Beschriftungen aus, die keinen Platz finden. In diesem Fall erscheint in der unteren Leiste eine Schaltfläche mit der Anzahl der ausgeblendeten Beschriftungen. Ihr Menü listet sie auf, und wenn Sie auf eine Zeile klicken, wählt das Fenster das Objekt aus und zentriert die Ansicht darauf oder bringt die Ansicht näher an die Stelle der Beschriftung.




![Die Werte an der Anlage (V) mit herausgezoomter Ansicht. Die Schaltfläche mit der Zahl in der unteren Leiste listet die Beschriftungen auf, die keinen Platz gefunden haben.](images/screens_3d/hidden_labels.png)

*Die Werte an der Anlage (V) mit herausgezoomter Ansicht. Die Schaltfläche mit der Zahl in der unteren Leiste listet die Beschriftungen auf, die keinen Platz gefunden haben.*



#### Wie das Fenster dem Fließbild folgt

Die Objekte und ihre Verbindungen sind in der 2D-Zeichnung und im 3D-Fenster dieselben. Wenn Sie in der Zeichnung ein Objekt hinzufügen, verbinden, umbenennen oder löschen, ändert sich die 3D-Anlage einen Moment später, und wenn Sie dasselbe im 3D-Fenster tun, ändert sich auch die Zeichnung. Eine Auswahl in einem von beiden wählt dasselbe Objekt im anderen aus, und neue Ergebnisse aktualisieren die Anlage nach jeder Berechnung. Die Positionen sind getrennt: Wenn Sie ein Symbol in der Zeichnung verschieben, bleibt die Ausrüstung in 3D, wo sie ist, und umgekehrt. Wenn ein Objekt noch keinen Platz in 3D hat, platziert DWSIM es anhand der Zeichnung in der Nähe der Objekte, mit denen es verbunden ist.

Die Anordnung der Ausrüstung wird in der Simulationsdatei gespeichert, und es ist dieselbe Anordnung, die Export 3D Plant Model verwendet, sodass die Anlage, die Sie im 3D-Fenster anordnen, die Anlage ist, die SolidCraft aufbaut. Das Gelände, das Sie um sie herum aufbauen, geht in den Aufstellungsplan ein, und seine Gebäude, Mauern, Straßen und Befestigungen gehen als einfache Volumenkörper in das SolidCraft-Modell ein.

#### Die Ausrüstung anordnen und das Fließbild aufbauen

Die Werkzeuge dieses Abschnitts ändern die Anlage, deshalb funktionieren sie im Bearbeitungsmodus (F3). Die meisten sind auch Zeilen der Menüs Gerät (*Equipment*) und Auswahl (*Selection*).

- **Verschieben:** Ziehen Sie ein Element, um es auf einem 0.5-m-Raster über den Boden zu verschieben (mit Alt verschiebt es sich frei). Die Pfeiltasten schieben die Auswahl um 0.5 m (mit Umschalt um 0.1 m), Bild auf und Bild ab heben und senken sie, und T und Umschalt+T drehen sie um eine Vierteldrehung. Das Feld Place nimmt genaue Koordinaten auf und richtet mehrere Elemente aus.

- **Hinzufügen:** P öffnet das Menü Gerät. Wählen Sie das Objekt auf den Kacheln seiner Gruppe oder tippen Sie einen Teil seines Namens oder seiner Funktion in das Feld oben im Menü (wenn die Suche nur ein Objekt übrig lässt, nimmt die Eingabetaste es), und klicken Sie dann auf den Boden. Die Gruppen sind die der DWSIM-Palette, mit der eingebauten Ausrüstung und den logischen Blöcken, und die Grundoperationen der Erweiterungen, die DWSIM geladen hat, stehen in der Gruppe ihrer Klasse, wie in der 2D-Palette. Das neue Objekt erscheint auch in der 2D-Zeichnung neben den anderen.

- **Verbinden:** C zeigt die Stutzen jedes Elements, grün für Austritte, blau für Eintritte, orange für Energie und grau für die, die in Gebrauch sind. Wenn Sie auf einen Stutzen und dann auf einen Stutzen eines anderen Elements klicken, verbindet DWSIM sie mit einem neuen Strom; wenn Sie stattdessen auf den Boden klicken, erzeugt es einen Zulauf (von einem Eintritt aus) oder ein Produkt (von einem Austritt aus).

- **Löschen und Umbenennen:** Entf entfernt die Auswahl aus dem Fließbild, und das Feld Tag des Feldes Place benennt ein Element um.

- **Editoren:** Ein Doppelklick (oder die Eingabetaste) öffnet den Editor des Elements in einem schwebenden Fenster, das über der 3D-Ansicht bleibt, derselbe Editor, den das Fließbildfenster zeigt.

- **Rückgängig** (*Undo*): Strg+Z und Strg+Y machen das, was Sie im 3D-Fenster getan haben, Schritt für Schritt rückgängig oder stellen es wieder her.

#### Umgebung

Das Feld Einstellungen legt die Uhrzeit fest (oder lässt einen Tag in 4 Minuten vergehen), das Wetter, die Qualität des Bildes und den Ton, und das Fenster behält diese Einstellungen zwischen den Läufen. Im Menü Umgebung (*Surroundings*) der linken Leiste springt N zwischen Mittag und Nacht, W schaltet durch das Wetter, und M schaltet den Ton aus und ein.

- **Tag und Nacht:** Die Sonne folgt der Uhrzeit, und der Mond und die Sterne beleuchten die Nacht. Nachts gehen die Laternen an, die Fenster der Gebäude leuchten auf, und auf jedem Element, das höher als 15 m ist, blinkt ein rotes Warnlicht.

- **Wetter** (*Weather*): klar, bewölkt, Regen, Gewitter mit Blitzen, Schnee und Nebel. Regen verdunkelt und benetzt den Boden, Schnee macht ihn weiß, und der Wind lässt Regen und Schnee schräg fallen. Die Umgebungsgeräusche folgen der Uhrzeit und dem Wetter.

- **Qualität** (*Quality*): Low, Medium und High tauschen Detail gegen Geschwindigkeit. Medium und High fügen Umgebungsverdeckung und Bloom hinzu, und High fügt Kantenglättung, indirektes Licht und größere Schatten hinzu.

- **Bloom und HDR:** Lampen, beleuchtete Fenster, Flammen, der Schweißlichtbogen und Alarme sind heller als der sonnenbeschienene Boden, sodass sie leuchten. Wenn die Anzeige und das System HDR eingeschaltet haben, sendet die Option HDR-Anzeige das Bild in hohem Dynamikumfang, sodass diese Lichter heller als Weiß sein können; andernfalls ist die Option ausgegraut.

- **Firmenlogo:** Wählen in der Zeile Firmenlogo übernimmt ein Bild des Logos Ihrer Firma (PNG, JPEG oder WebP, am besten mit transparentem Hintergrund). Die realistischen Personen tragen es dann auf dem Rücken und auf der Brusttasche ihrer Overalls, und jeder Tank zeigt es auf der Seite seines Mantels, die aus der Anlage hinausweist. Die Kästchen Overalls und Tanks schalten jeden Ort ab, Entfernen nimmt das Logo weg, und das Fenster behält eine Kopie des Bildes zwischen den Sitzungen.




![Dieselbe Anlage und ihr Gelände um 21:00 Uhr, mit leuchtenden Laternen, beleuchteten Fenstern und Warnlichtern.](images/screens_3d/night.jpg)

*Dieselbe Anlage und ihr Gelände um 21:00 Uhr, mit leuchtenden Laternen, beleuchteten Fenstern und Warnlichtern.*



#### Eine lebendige Anlage

- **Durchfluss** (*Flow*): Striche laufen in Strömungsrichtung an jeder Rohrleitung entlang, in einem Tempo, das der Geschwindigkeit des Stroms folgt.

- **Dynamische Simulationen:** Während eine dynamische Simulation läuft, folgen die Werte an der Anlage (V) und die Karte des gewählten Elements der Simulation.

- **Alarme und Fehler:** Wenn eine Anzeige in einen Alarm geht, blinkt sie zusammen mit dem Objekt, das sie misst, rot, und ein Objekt mit einem Fehler wird orange.

- **Feuer und Dampf:** Ein befeuerter Erhitzer raucht aus seinem Schornstein und glüht an seinen Brennern, eine Fackel brennt mit Flamme und Rauch, und ein Kühlturm gibt eine Dampffahne ab.

- **Ton** (*Sound*): Pumpen summen, Verdichter und Expander heulen, und Brenner und Fackeln dröhnen. Sie hören die Ausrüstung nahe der Mitte der Ansicht.

#### Die Anlage nach einer Prozessgröße einfärben

Shift+V oder „Die Anlage nach einer Prozessgröße einfärben“ (Colour the plant by a process variable) im Menü Ebenen (Layers) färbt jede Leitung nach einem Wert des Stroms ein, den sie führt: Temperatur, Druck, Dampfanteil, Massenstrom, Geschwindigkeit, Dichte oder der Stoffmengen- oder Massenanteil einer Komponente, die Sie wählen. Wenn die Anlage nach Temperatur oder Druck eingefärbt wird, nehmen die Apparate die Farbe ihrer Betriebsbedingungen an, die DWSIM aus ihrem ersten Austrittsstrom liest. Bei den anderen Größen treten die Apparate hinter die Leitungen zurück, und eine Leitung, die keinen Strom führt, wird grau.




![Die Anlage nach Temperatur eingefärbt: die heißen Leitungen und Apparate sind rot, die kalten blau, und das Feld unten links zeigt die Skala.](images/screens_3d/colour_temperature.jpg)

*Die Anlage nach Temperatur eingefärbt: die heißen Leitungen und Apparate sind rot, die kalten blau, und das Feld unten links zeigt die Skala.*



- **Die Skala:** Temperatur und Druck reichen von Blau über Grau bis Rot, mit dem Grau bei 25 °C und 1 atm, sodass Sie heiße von kalten Leitungen und Druck von Vakuum auf einen Blick unterscheiden. Die anderen Größen reichen von einem hellen zu einem dunklen Blau. Der Massenstrom beginnt auf einer logarithmischen Skala, weil die Ströme einer Anlage oft mehrere Größenordnungen umfassen, und das Feld Log schaltet diese Skala für die anderen Größen, die nicht negativ sein können, ein oder aus.

- **Der Bereich:** die Skala reicht vom niedrigsten bis zum höchsten Wert der Anlage. Wenn Sie im Feld ein unteres oder oberes Ende in den Einheiten des Fließbilds eingeben, behält die Skala sie bei, und Auto setzt sie auf den Bereich der Anlage zurück.

- **Einen Wert ablesen:** wenn Sie mit der Maus über eine Leitung oder ein Objekt fahren, fügt die Karte unter dem Zeiger dessen Wert hinzu. Die Isolierung wird ausgeblendet, solange der Modus aktiv ist, damit Sie die Farbe der Leitungen sehen.

- **Dynamische Simulationen:** während eine dynamische Simulation läuft, folgen die Farben den neuen Werten, und die Geschwindigkeit ist die in dem Rohr, das das Fenster zeichnet.

- **Speichern und Skripte:** DWSIM speichert den Modus mit der Simulation, und das Fenster übernimmt ihn beim Öffnen wieder, auch wenn es einen Rundflug (Flyby) aufzeichnet. In einem Skript setzt Plant3D.Of(fs).Colour den Modus (By, ByFraction, Range, Log und Off) und liest den Wert, der jede Leitung einfärbt (Values).




![Die Leitungen nach dem Stoffmengenanteil von Ethanol eingefärbt, mit den Apparaten zurückgenommen dahinter.](images/screens_3d/colour_fraction.jpg)

*Die Leitungen nach dem Stoffmengenanteil von Ethanol eingefärbt, mit den Apparaten zurückgenommen dahinter.*



#### Abstände zwischen den Apparaten

X oder „Abstandsprüfung zwischen den Apparaten“ (Spacing check between the equipment) im Menü Ebenen (Layers) prüft die Mindestabstände zwischen den Apparaten sowie zwischen den Apparaten und dem Gelände. DWSIM ordnet jedem Gerät anhand seiner Grundoperation und seiner Größe eine Klasse zu (befeuerter Erhitzer, Verdichter, Pumpe, Reaktor, Kolonne, Behälter, Wärmeübertrager, Luftkühler, Tank, Drucklagerung, Fackel, Kühlturm und Rohrbrücke), und auch jedes Objekt des Geländes erhält eine Klasse (besetztes Gebäude, unbesetztes Gebäude, Straße und Zaun). Eine Tabelle typischer Abstände zwischen den Klassen, die aus der öffentlich zugänglichen Praxis stammt, gibt an, wie weit sie voneinander entfernt stehen müssen, gemessen von Kante zu Kante im Grundriss. Wenn zwei von ihnen näher beieinander stehen, verbindet eine rote Linie ihre nächstgelegenen Punkte und zeigt den vorhandenen Abstand und den Abstand, den die Tabelle verlangt.




![Die Abstandsprüfung, während eine Pumpe gezogen wird: Die bernsteinfarbenen Linien zeigen die Paare, die zu dicht beieinander stünden, und das Feld listet die Paare auf und bearbeitet die Tabelle.](images/screens_3d/spacing.jpg)

*Die Abstandsprüfung, während eine Pumpe gezogen wird: Die bernsteinfarbenen Linien zeigen die Paare, die zu dicht beieinander stünden, und das Feld listet die Paare auf und bearbeitet die Tabelle.*



- **Während des Ziehens:** Im Bearbeitungsmodus misst das Fenster in jedem Bild die Geräte, die Sie ziehen, gegen ihre Nachbarn und zeichnet die Paare, die zu dicht beieinander stünden, in Bernstein. Wenn Sie sie ablegen, prüft DWSIM die Anlage erneut, und dieses Ergebnis ist maßgeblich.

- **Die Tabelle:** Das Feld unten links listet die Paare auf (ein Klick rückt sie ins Bild), legt den Abstand eines Klassenpaars fest oder setzt ihn auf den Standardwert zurück und ändert die Klasse des ausgewählten Geräts oder nimmt es von der Prüfung aus. Die typischen Abstände sind ein Ausgangspunkt: Ersetzen Sie sie durch die Abstände Ihres Unternehmens oder der Norm des Projekts. In einem Skript legt Plant3D.Of(fs).Spacing die Abstände und die Klassen fest, prüft die Anlage und exportiert und importiert die Tabelle als CSV.

- **Fließbildprüfung:** Sobald die Anlage im 3D-Fenster angeordnet wurde, listet auch die Fließbildprüfung (Flowsheet Check) die Paare auf, die zu dicht beieinander stehen.

#### Wartungsräume, Ablageflächen und Kranstellplätze

Shift+X oder „Wartungsräume und Kranstellplätze“ (Maintenance envelopes and crane pads) im Menü Ebenen (Layers) zeigt den Platz, den die Instandhaltung der Anlage braucht. DWSIM reserviert für jede Arbeit einen Wartungsraum anhand der Vorlage und der Größe des Geräts: Das Rohrbündel eines Rohrbündelwärmeübertragers wird auf der Seite der Vorkammer herausgezogen, die Rohre eines Luftkühlers entlang seiner Länge, Läufer und Motor einer Pumpe oder eines Verdichters auf der Antriebsseite, und die Einbauten einer Kolonne und der Katalysator eines Reaktors gehen hinunter zu einer Absetzfläche auf Bodenhöhe. Filter erhalten den Platz, um ihre Elemente herauszuziehen, und Armaturen in Leitungen ab 8 Zoll erhalten den Platz, um sie herauszuheben. Ein Wartungsraum ist grün, wenn er frei ist, und rot, wenn ein Gerät, eine Leitung oder ein Gebäude des Geländes darin steht, und seine Beschriftung gibt an, was im Weg ist. Die Leitungen des Geräts selbst zählen nicht, weil sie an seine Stutzen angeschlossen sind.




![Die Wartungsebene: die Wartungsräume der Pumpe und des Wärmeübertragers, die Ablageflächen in Bernstein und der Kranstellplatz für das Rohrbündel mit dem Weg des Hakens vom Stellplatz zum Hub.](images/screens_3d/maintenance.jpg)

*Die Wartungsebene: die Wartungsräume der Pumpe und des Wärmeübertragers, die Ablageflächen in Bernstein und der Kranstellplatz für das Rohrbündel mit dem Weg des Hakens vom Stellplatz zum Hub.*



- **Ablageflächen:** DWSIM schlägt neben jeder Gruppe von Apparaten eine Ablagefläche vor, die lang genug ist, damit das größte Teil der Gruppe herausgenommen werden kann, und zwar auf der ersten Seite, die frei ist. Im Bearbeitungsmodus können Sie eine Ablagefläche an einen anderen Ort ziehen, und DWSIM behält sie dort.

- **Zugang:** Ein 3 m breites Fahrzeug muss jede Absetzfläche, jedes Rohrbündel und jede Ablagefläche von einer Straße des Geländes aus erreichen, ohne durch Geräte, Gebäude, Zäune oder Mauern zu fahren. Eine Straße, die einen Zaun kreuzt, ist dessen Tor. Wenn das Gelände keine Straßen hat, kommt das Fahrzeug vom Rand der Anlage. Die Stellen, die ein Fahrzeug nicht erreicht, werden rot.

- **Kranstellplätze:** Jeder schwere Hub (ein Rohrbündel, ein Verdichterläufer, die Einbauten einer Kolonne oder der Katalysator eines Reaktors) erhält einen Kranstellplatz von 8 mal 8 m auf freiem Boden, der innerhalb des Arbeitsradius des Krans liegt (standardmäßig 20 m) und von einer Straße aus erreichbar ist. Die blaue Linie zeigt den Weg des Hakens: vom Stellplatz nach oben, dann in der Höhe des höchsten Objekts zwischen Stellplatz und Hub zuzüglich 3 m Abstand hinüber und schließlich hinunter zum Hub. Ein Hub wird rot, wenn etwas über ihm steht, wenn dieser Schwenk höher liegt als die höchste Hakenhöhe des Krans (standardmäßig 40 m) oder wenn der Stellplatz außerhalb des Arbeitsradius liegt. Im Bearbeitungsmodus können Sie einen Stellplatz an einen anderen Ort ziehen. DWSIM prüft die Tragfähigkeit des Krans nicht, weil es die Gewichte der Apparate nicht kennt.

- **Das Feld:** Das Feld unten links listet zuerst die Stellen auf, die Platz oder Zugang brauchen. Wenn Sie einen Wartungsraum auswählen, dreht „Andere Seite“ (Other side) ihn auf die andere Seite seines Geräts, und „Auslassen“ (Leave out) nimmt ihn aus der Anlage, wenn das Team diese Arbeit anders erledigt. Die Liste daneben holt einen ausgelassenen Wartungsraum zurück, und darunter werden der Arbeitsradius und die höchste Hakenhöhe des Krans eingestellt.

- **Skripte und der Assistent:** Plant3D.Of(fs).Maintenance listet die Wartungsräume, die Ablageflächen, den Zugang und die Kranstellplätze auf, und es dreht, lässt aus und platziert sie. Der KI-Assistent liest und ändert dieselben Angaben über seine Werkzeuge spacing, maintenance und maintenance_edit.

- **Das eigene Gelände des Fensters:** Solange das Fenster ein eigenes Gelände zeichnet (den Zaun, die Straße, die Leitwarte und die Fahrzeuge), weil Sie keines übernommen haben, berücksichtigt DWSIM dieses Gelände bei den Ablageflächen, der Zufahrt und den Kranstellplätzen, so wie ein übernommenes Gelände.

#### Messen und die Schnittbox

Shift+M oder „Zwischen zwei Punkten der Anlage messen“ (Measure between two points of the plant) im Menü Ebenen (Layers) misst an der Anlage. Klicken Sie dort, wo die Messung beginnt, und dort, wo sie endet: Jeder Klick setzt einen Punkt auf die Oberfläche unter dem Zeiger (ein Gerät, eine Leitung, ein Tragwerk oder ein Gebäude des Geländes, oder den Boden, wenn dort sonst nichts ist). Das Fenster zeichnet den Abstand mit seinem horizontalen und seinem vertikalen Schenkel, und das Feld unten links gibt beide Punkte im Koordinatensystem der Anlage an, dazu den Abstand, seinen horizontalen Anteil mit dem Ost- und dem Nordanteil und den Höhenunterschied. Ein dritter Klick beginnt eine neue Messung, und Esc oder ein Rechtsklick beendet das Messen.




![Eine Messung zwischen einer Ventilbühne und einem Füllstandsregler: der Abstand, sein horizontaler und sein vertikaler Schenkel und beide Punkte im Feld.](images/screens_3d/measure.jpg)

*Eine Messung zwischen einer Ventilbühne und einem Füllstandsregler: der Abstand, sein horizontaler und sein vertikaler Schenkel und beide Punkte im Feld.*



Shift+S oder „Schnittbox“ (Section box) im Menü Ebenen (Layers) schneidet die Anlage mit einer Box, sodass Sie das Innere eines Apparats, ein Geschoss eines Tragwerks oder die Rohre hinter einem Behälter sehen können. Zu Beginn liegt die Box um die ganze Anlage, und das Feld verschiebt jede ihrer sechs Seiten. „An die Auswahl anpassen“ (Fit to the selection) legt sie um die ausgewählten Apparate, 2 m darüber hinaus, und „Ganze Anlage“ (Whole plant) legt sie wieder um die Anlage. Das Fenster schneidet die Teile auf der Grafikkarte und färbt ihr Inneres orange, sodass ein geschnittener Behälter oder ein geschnittenes Rohr massiv wirkt. Die Beschriftungen und die Teile mit eigenen Materialien, etwa Glas und Personen, werden nur angezeigt, solange sie innerhalb der Box stehen, und die Punktwolken verwenden dieselbe Box als Schnitt. Solange die Box eingeschaltet ist, landet eine Messung nur auf dem, was die Box zeigt, und die Box folgt den Änderungen der Anlage, bis Sie sie ausschalten.




![Die Anlage, von der Schnittbox in 2,5 m Höhe geschnitten: Die Behälter und die Rohre zeigen ihr Inneres in Orange.](images/screens_3d/section.jpg)

*Die Anlage, von der Schnittbox in 2,5 m Höhe geschnitten: Die Behälter und die Rohre zeigen ihr Inneres in Orange.*



#### Die Anlage exportieren

„Anlage exportieren“ (Export the plant) in der unteren Leiste schreibt die Anlage in eine Datei für andere Programme oder für Personen, die DWSIM nicht haben. Die Datei wird standardmäßig neben der Simulation gespeichert, und Sie wählen eines von drei Formaten:

- **3D-Modell (glTF, .glb):** Die Anlage, wie sie gezeichnet ist, mit ihren Apparaten, Leitungen, der Rohrbrücke, der Isolierung, dem Anlagenmodell, den Tragwerken und dem Gelände. Jedes Gerät und jede Leitung ist ein Knoten, der nach dem Tag benannt ist und die Art und die Werte der Karte als glTF-Extras trägt. Blender, Web-Viewer, Game-Engines und PowerPoint können die Datei lesen.

- **IFC-4-Modell (.ifc):** Jedes Gerät und jede Leitung wird zu einem IFC-Element der passenden Art (eine Pumpe, ein Verdichter, ein Wärmeübertrager, ein Tank, ein Ventil oder ein Rohrsegment, sonst ein Proxy), mit den Dreiecken in Metern im Koordinatensystem der Anlage, den Farben und einem Eigenschaftssatz namens DWSIM mit dem Tag, der Art und den Werten der Karte. Die Rohrbrücke, die Tragwerke und die Gebäude des Geländes werden als Proxys exportiert. Navisworks, Revit, BIMcollab und andere IFC-Viewer können die Datei öffnen.

- **Webseite für jeden Browser (.html):** Eine einzige Datei enthält die Anlage und einen kleinen eigenen Viewer und öffnet sich in jedem Browser, ohne DWSIM und ohne Netzwerk. Ziehen Sie, um die Anlage zu drehen, ziehen Sie mit der rechten Maustaste, um sie zu verschieben, und zoomen Sie mit dem Mausrad. Ein Klick auf ein Gerät zeigt seine Karte.




![Die exportierte Webseite in einem Browser: Ein Klick auf V-200 zeigt seine Karte.](images/screens_3d/web_page.jpg)

*Die exportierte Webseite in einem Browser: Ein Klick auf V-200 zeigt seine Karte.*



In einem Skript schreibt Plant3D.Of(fs).Export(path) dieselben Dateien, ohne das Fenster zu öffnen, wobei die Endung des Pfads das Format bestimmt, und der KI-Assistent erledigt das mit seinem Werkzeug dwsim_3d_export.

Die Bäume, Fahrzeuge und Personen rund um die Anlage bleiben aus dem GLB und der Webseite heraus, weil sie die Dateien um ein Vielfaches größer machen. Wenn Sie sie haben möchten, aktivieren Sie im Speicherdialog **Bäume, Fahrzeuge und Personen rund um die Anlage einschließen**. Das Menü CAD des Fließbilds hat denselben Export unter **3D-Anlage exportieren (GLB, IFC, Webseite)**, und sein Speicherdialog bietet jedes Format mit oder ohne die Umgebung an. DWSIM schreibt die Datei im Hintergrund und meldet im Protokoll, wenn sie fertig ist.

#### Bauablauf (4D)

Shift+C oder **Bauablauf (4D)** im Menü Ebenen (Layers) zeigt die Anlage an einem Datum ihres Baus. DWSIM schlägt den Ablauf in sechs Phasen über den Bauzeitraum vor. Der Bauzeitraum ist der Zeitraum der Techno-ökonomischen Analyse (TEA), wenn das Fließbild eine hat, und sonst 24 Monate.

- **Baustellenvorbereitung und Fundamente:** Vom Beginn bis 20 % des Zeitraums entstehen das Gelände, seine Gebäude und seine Ausstattungsobjekte.

- **Stahlbau und Rohrbrücken:** Von 12 % bis 40 % entstehen die Rohrbrücken und die Zugangskonstruktionen.

- **Aufstellung der Apparate:** Von 30 % bis 62 % werden die Apparate nacheinander aufgestellt, die größten zuerst.

- **Rohrleitungen und Instrumente:** Von 45 % bis 82 % entstehen die Leitungen, jeweils nach den Apparaten, die sie verbinden, und danach die Regelventile und die Instrumente.

- **Isolierung und Anstrich:** Von 72 % bis 92 % wird die Isolierung angebracht.

- **Inbetriebnahme:** Diese Phase reicht von 90 % bis zum Ende.

Der Schieberegler des Felds wählt den Tag, und **Abspielen** lässt ihn mit einer Woche, einem Monat oder drei Monaten pro Sekunde vorwärtslaufen. Ein fertiges Element wird wie gewohnt angezeigt, ein Apparat im Bau hat eine durchscheinende orange Box um sich, eine Leitung im Bau ist orange, und ein Element, dessen Bau noch nicht begonnen hat, ist ausgeblendet. Das Feld zeigt das Datum, die Phase, den Anteil der fertigen Apparate und Leitungen und, wenn das Fließbild eine TEA hat, die bis zu diesem Datum angefallenen Kosten. Dabei verteilt DWSIM den Kaufpreis jedes Apparats auf seine Tage und das übrige Kapital nach ihrer Dauer auf die anderen Phasen. Die Tabelle des Felds ändert die Phase, den Beginn und die Dauer eines Elements, und **Zurück zu den Daten von DWSIM** und **Bauablauf zurücksetzen** geben ein Element oder den ganzen Ablauf an DWSIM zurück; jede Änderung ist ein Schritt, den Sie rückgängig machen können. Der Beginn und die Dauer des Baus stehen oben im Feld.




![Die zweistufige Trennanlage am ersten Tag ihres zweiten Baujahrs: V-200 wird gerade aufgestellt, und drei Leitungen werden gerade verlegt.](images/screens_3d/construction.jpg)

*Die zweistufige Trennanlage am ersten Tag ihres zweiten Baujahrs: V-200 wird gerade aufgestellt, und drei Leitungen werden gerade verlegt.*



In einem Skript liefert Plant3D.Of(fs).Construction den Plan mit seinen Daten und Kosten und ändert den Beginn, die Dauer, eine Phase oder ein Element; der KI-Assistent erledigt dasselbe mit seinen Werkzeugen für den Bauablauf.

#### Virtuelle Realität

Sie können die Anlage als Feldbediener mit einem PC-VR-Headset begehen, etwa mit einer Meta Quest mit Link oder Air Link, einem Valve Index, einem HTC Vive oder einem Windows-Mixed-Reality-Headset. Starten Sie zuerst die OpenXR-Laufzeit des Headsets (SteamVR oder die App Meta Quest Link) und legen Sie sie als aktive Laufzeit fest. Wählen Sie dann in DWSIM **CAD \> Anlage in VR begehen (DWSIM 3D)**. Wenn das 3D-Fenster für das Fließbild bereits geöffnet ist, schließt DWSIM es und öffnet es in VR erneut, weil das Headset zusammen mit dem Fenster startet. Sie beginnen an der Tür der Leitwarte, wie der Feldbediener auf dem Bildschirm, und das Set der Schutzausrüstung öffnet sich auf dem Tablet. Die Controller ersetzen die Tasten:

- **Linker Stick:** Sie gehen in Blickrichtung, und wenn Sie den Stick drücken, laufen Sie.

- **Rechter Stick:** Er dreht Sie um 30 Grad nach links oder rechts. Wenn Sie ihn nach vorne drücken, zielt er mit einem Teleportbogen, und wenn Sie ihn loslassen, springen Sie an dessen Ende.

- **Rechter Trigger:** Er zeigt auf ein Element und blendet dessen Karte über Ihrem linken Handgelenk ein.

- **A:** Die Taste benutzt, was in der Nähe ist: Sie greift ein Ventil, liest eine Anzeige ab und nimmt eine Leiter oder verlässt sie.

- **B:** Die Taste lässt ein Ventil los oder schließt das geöffnete Panel.

- **X:** Die Taste öffnet den Funk.

- **Y oder die Menütaste:** Sie blendet das Tablet in Ihrer linken Hand ein oder aus.

Während Sie ein Ventil halten, öffnen und schließen Sie es mit dem rechten Stick. Wenn Sie eine Anzeige ablesen, erscheint auf dem Tablet ein Ziffernblock, und Sie geben den Messwert mit dem rechten Zeiger und dem Trigger ein. Das Tablet trägt die Panels des Fensters, sodass der Funk, das Set und die Menüs in VR genauso funktionieren wie auf dem Bildschirm. In VR verwendet das Fenster höchstens die mittlere Qualität, damit das Headset seine Bildrate hält. Wenn das Headset nicht startet, meldet das Fenster den Grund und bleibt auf dem Bildschirm.




![Der Feldbediener in VR neben V-200, mit der Karte des Behälters über dem linken Handgelenk.](images/screens_3d/vr.jpg)

*Der Feldbediener in VR neben V-200, mit der Karte des Behälters über dem linken Handgelenk.*



#### Leitstand, Rundgänge und Instandhaltung

Sie können einen Leitstand aus der Kategorie Gebäude (*Buildings*) des Menüs Gelände (*Site*) bauen (siehe Aufbau des Geländes, weiter unten). Von Zeit zu Zeit geht ein Bediener oder ein Ingenieur hinaus, besucht zwei bis vier Einheiten (zuerst die, die im Alarm sind), bleibt bei jeder stehen, um eine Notiz über ihren Alarm, ihren Fehler oder ihre wichtigsten Werte zu schreiben, und geht zurück. Auch Instandhaltungsmannschaften kommen heraus, stellen Leitkegel auf und spannen Absperrband um eine Einheit und schweißen, schleifen, hämmern oder ziehen dort eine Weile Schrauben an, mit Funken und Geräuschen, und eine zweite Person hält Brandwache, während der Schweißer arbeitet. K oder die letzte Zeile des Menüs Gelände zeigt das Feld mit den letzten Notizen und Aufträgen.

Die Personen haben jede Hautfarbe, und sie tragen die Schutzausrüstung, die ihre Arbeit verlangt: Alle tragen einen Schutzhelm (weiß bei den Ingenieuren), eine Schutzbrille, Handschuhe und eine Warnweste, der Schweißer trägt zusätzlich eine Schweißermaske und eine Lederschürze, wer schleift, trägt zusätzlich einen Gesichtsschutz, und wer schleift oder hämmert, trägt zusätzlich einen Gehörschutz.

Die Personen der Rundgänge sind das Team der Anlage, das DWSIM mit dem Fließbild speichert. Ein Fließbild beginnt mit vier Personen, Carlos Lima, Ana Ribeiro, Daniel Wagner und Nicolas Spogis, eine für jede realistische Figur, und das Panel der Rundgänge (K) listet sie auf. Dort können Sie eine Person umbenennen, ihre Funktion (Bediener, Mechaniker oder Ingenieur), ihre Figur und die Farbe ihres Overalls ändern, eine Person hinzufügen oder entfernen. Eine Person, die draußen ist, geht erst wieder hinaus, wenn sie zurück ist.

Die Zeile Inspektion des Panels schickt eine Person auf eine Inspektion aller Einheiten oder der ausgewählten. Die Person besucht sie in der Reihenfolge des Weges, schreibt bei jeder eine Notiz und sendet DWSIM nach ihrer Rückkehr den Bericht: die Notiz, den Zustand und die Werte jeder Einheit, die Zeit und die zurückgelegte Strecke. DWSIM behält die letzten 50 Berichte mit dem Fließbild. Die FluentAPI macht dasselbe mit Plant3D.Of(flowsheet).Crew: Inspect lässt die Inspektion im offenen Fenster ablaufen und wartet auf den Bericht oder berechnet sie sofort, wenn das Fenster nicht offen ist, und Reports liest die Berichte. Der DWSIM Assistant hat die Werkzeuge dwsim_3d_crew, dwsim_3d_crew_edit, dwsim_3d_crew_inspect und dwsim_3d_crew_inspections.

#### Im Inneren der Leitwarte

Die Leitwarte der Anlage hat ein Inneres, das Sie betreten und von dem aus Sie arbeiten können. Ihr Gebäude hat den Hauptraum, einen Technikraum mit den Serverschränken und den SPS-Schränken, eine Teeküche, zwei Toiletten und einen Flur, der sie verbindet. Der Hauptraum hat die Pulte der Bediener an drei Wänden und lässt seine Mitte frei, wie es bei den Leitwarten von Anlagen mit mehreren Einheiten üblich ist. Die vierte Wand trägt die Tür, die Uhr und die Bildschirme der Überwachungskameras, und ein Band hoher Fenster blickt über den Pulten auf die Anlage hinaus.




![Die Leitwarte der Anlage mit der Anlage daneben.](images/screens_3d/room_building.jpg)

*Die Leitwarte der Anlage mit der Anlage daneben.*



**Hineingehen und Hinsetzen:** Die Einträge In die Leitwarte gehen (*Go into the control room*) und An Ihren Arbeitsplatz setzen (*Sit at your desk*) im Menü Leitwarte (*Control room*) der unteren Leiste bringen die Person des Gehmodus zum Eingang des Gebäudes oder zum freien Pult. Wenn Sie hineingehen, öffnet sich die Tür, die Kamera sieht nur das Innere, und der Raum hat sein eigenes Licht. Am freien Pult setzt E Sie hin, und die Ansicht geht zu den Augen des Bedieners. Die rechte Maustaste dreht den Kopf, und E oder Esc steht wieder auf.

**Die Monitore:** Jedes Pult ist für einen Bereich der Anlage zuständig. DWSIM teilt die Grundoperationen in der Reihenfolge, in der der Stoff sie durchläuft, in so viele Bereiche auf, wie es Pulte gibt, und die Pulte, die über die Einheiten hinausgehen, überwachen das ganze Fließbild. An einem Pult mit vier Monitoren zeigen zwei den Bereich des Pults, einer das ganze Fließbild und einer die Trends des Bereichs, so wie DWSIM sie zeichnet. Ein Klick auf einen Monitor holt ihn in die Nahansicht: Dann wählt ein Klick das Objekt unter dem Zeiger aus, ein Doppelklick öffnet seinen Editor in DWSIM, ein Ziehen verschiebt die Ansicht, das Rad zoomt, Pos1 stellt den Bildschirm wieder ein, und Esc geht zurück zum Pult. Das Fenster fragt DWSIM nur nach den Monitoren, die die Kamera sieht, und zwar in der Größe, die sie auf dem Bildschirm einnehmen.




![Der Hauptraum der Leitwarte mit den Bedienern an ihren Pulten und dem Schichtleiter.](images/screens_3d/room_main.jpg)

*Der Hauptraum der Leitwarte mit den Bedienern an ihren Pulten und dem Schichtleiter.*



**Die Überwachungskameras:** Die Bildschirme an der Vorderwand zeigen die Objekte Überwachungskamera (*Security Camera*) der Anlage (eine Kamera auf einem 6 m hohen Mast, in der Kategorie Sicherheit des Menüs Gelände). Wenn die Anlage keine hat, stellt das Fenster neben jeden Bereich der Pulte eine Kamera, die auf ihn blickt. Wenn es mehr Kameras als Bildschirme gibt, zeigt der letzte Bildschirm vier von ihnen gleichzeitig, und der Name jeder Kamera und die Uhrzeit liegen über ihrem Bild.




![Die Bildschirme der Überwachungskameras an der Vorderwand des Hauptraums.](images/screens_3d/room_cameras.jpg)

*Die Bildschirme der Überwachungskameras an der Vorderwand des Hauptraums.*



**Die Anordnung:** Anordnung der Leitwarte (*Arrangement of the control room*) im Menü Leitwarte legt die Anzahl der Pulte (1 bis 12), die Einheit auf dem Schild jedes Pults, die Anzahl der Monitore jedes Pults (2 bis 4) und das Raster der Kamerabildschirme fest. Anwenden speichert die Anordnung im Fließbild, und das Gebäude passt seine Größe daran an.




![Die Anordnung der Leitwarte aus dem Menü Leitwarte.](images/screens_3d/room_arrangement.jpg)

*Die Anordnung der Leitwarte aus dem Menü Leitwarte.*



**Größen und Personen:** Die Größen folgen ergonomischen Richtwerten. Der Hauptraum hat mindestens 9 m² für jedes Pult, die Pulte sind 0.74 m hoch, und die Monitore stehen etwa 0.88 m von den Augen einer sitzenden Person entfernt. In einem Stapel von 2 x 2 neigt sich die obere Reihe zu den Augen, und ein Pult mit zwei oder drei Monitoren hält sie alle unterhalb der Sichtlinie. Die Bediener sitzen an den Pulten, jemand steht an der Kaffeemaschine, und der Schichtleiter geht hinter den Pulten entlang. Im Inneren der Leitwarte sind die Personen immer die realistischen, unabhängig vom Stil des Fensters. Nachts wird das Licht der Räume etwas heruntergeregelt.

#### Durch die Anlage gehen

F2 oder der Läufer der unteren Leiste setzt eine Person in die Anlage, von hinten gesehen: W, A, S und D (oder die Pfeiltasten) gehen, Umschalt rennt, die rechte Maustaste dreht die Ansicht, das Rad bringt die Kamera näher, und Esc beendet den Modus. Die Ausrüstung, die Objekte des Geländes auf Bodenhöhe und die Zäune stehen im Weg, während die Rohrleitungen auf der Brücke darüber hinweggehen. Die Person tritt aus der Tür des Leitstands, und wenn hinter ihr eine Wand steht, rückt die Kamera dicht heran.

Der Gehmodus ist der Feldbediener des Bedienertrainingssimulators (*Operator Training Simulator*): Mit ihm dreht ein Trainee die Ventile und liest die Anzeigen der Anlage ab, spricht über Funk mit der Warte und trägt Schutzausrüstung. Die Zeile Feldstation (*Field station*) des Feldes Einstellungen (*Settings*) lässt das 3D-Fenster eines Feldbedieners auf einem anderen Rechner eine Verbindung zur Simulation herstellen. Der Abschnitt über den Bedienertrainingssimulator beschreibt alles davon.

#### Überflugvideos

B oder die Drohne der unteren Leiste startet einen Überflug: Die Kamera öffnet auf der ganzen Anlage, fliegt zu jeder Einheit in der Reihenfolge, in der das Material sie durchläuft (von den Zuläufen zu den Produkten), umkreist sie, während eine Karte ihre Bezeichnung, ihren Typ und ihre wichtigsten Werte zeigt, und endet wieder auf der ganzen Anlage. B oder Esc beendet ihn. Überflug-Halt (*Flyby stop*) im Feld Einstellungen (*Settings*) legt fest, wie viele Sekunden die Kamera bei jeder Einheit bleibt, damit die Karten gelesen werden können.

CAD \> Record 3D Flyby Video (*CAD Tools \> Record 3D Flyby Video*) nimmt den Überflug mit 1920 x 1080 auf und speichert ihn neben der Simulation. Wenn ffmpeg installiert ist und im Pfad liegt, ist das Video eine MP4-Datei; andernfalls ist es eine AVI-Datei.

#### Aufbau des Geländes

U oder das Symbol Gelände (*Site*) der linken Leiste öffnet das Menü Gelände, nach dem Vorbild eines Aufbauspiels, für das Gelände um die Anlage, und das Gelände wird im Bearbeitungsmodus aufgebaut. Die Kategorien sind Gebäude, Straßen und Befestigung, Zäune und Barrieren, Natur, Fahrzeuge, Sicherheit und Hilfsprogramme (*Buildings, Roads and paving, Fences and barriers, Nature, Vehicles, Safety and Utilities*), mit insgesamt 60 Arten von Objekten, von einem Leitstand, einem Lager und einer Umspannstation bis zu Straßen, Parkplätzen, Zäunen, Bäumen, Felsen, Hydranten, Notduschen, Laternen, Tanks und einer Windkraftanlage. Zwei weitere Kategorien enthalten Ihre eigenen Objekte und die Geländepinsel. Wenn die Maus über eine Kategorie fährt, öffnen sich ihre Kacheln neben dem Menü, jeweils mit einem Bild des Objekts, seinem Namen und seinen geschätzten Kosten.

- **Platzieren:** Wenn Sie auf eine Kachel klicken, folgt ein Geisterbild des Objekts der Maus auf einem 1-m-Raster. Das Geisterbild ist grün, wo das Objekt passt, und rot, wo es auf der Ausrüstung oder auf einem anderen Objekt stehen würde. R dreht es, V zeigt sein nächstes Aussehen (Bäume, Felsen und viele Gebäude gibt es in mehreren Ausführungen), und ein Klick baut es.

- **Leitungen:** Straßen, Fußwege, Zäune, Mauern, Hecken und Baumreihen werden durch Ziehen gezeichnet oder durch Klicken auf ihre Punkte und Abschließen mit einem Doppelklick oder der Eingabetaste. Umschalt hält die Linie auf Schritten von 45 Grad.

- **Bereiche:** Befestigungen, Schotter, Rasen, Wälder, Parkplätze und Tankwannen werden als Rechteck durch Ziehen oder als Umriss durch Klicken auf ihre Ecken gezeichnet.

- **Ändern:** Ziehen Sie ein gebautes Objekt, um es zu verschieben, T dreht es, Entf reißt es ab, und Strg+Z macht jeden Schritt rückgängig. Abreißen (*Demolish*) im Menü Gelände ist ein Bulldozer, der entfernt, worauf Sie klicken, oder alles, was ein gezogenes Rechteck berührt, und er lässt die Ausrüstung in Ruhe.

- **Das automatische Gelände:** Solange Sie keine Kategorie des Menüs Gelände zum ersten Mal öffnen, zeichnet das Fenster von selbst einen Zaun, eine Straße, Autos und einen Wald um die Anlage. Wenn Sie eine öffnen, werden diese zu Objekten, die Sie wie alles, was Sie bauen, verschieben oder abreißen können.

- **Die Beispiele:** Die Beispiele, die mit DWSIM kommen, und viele Fälle der Fallbibliothek (*Case Library*) haben bereits ein um die Anlage gebautes Gelände, mit einem Leitstand, einem Verwaltungsgebäude, einer Werkstatt, einer Umspannstation, einem Pförtnerhaus, einem Parkplatz und einem Wald, sodass sie sich im 3D-Fenster als vollständige Anlage öffnen.

Objekte steigen mit Staub aus dem Boden, wenn sie gebaut werden, und sinken ein, wenn sie abgerissen werden, mit Geräuschen, die der Toneinstellung folgen. Das Gelände wird in der Simulationsdatei gespeichert.




![Das Menü Gelände (<em>Site</em>) mit geöffneter Kategorie Gebäude (<em>Buildings</em>). Die Zeile Geländebudget (<em>Site budget</em>) gibt die bisherigen Kosten des Geländes an.](images/screens_3d/site_menu.png)

*Das Menü Gelände (<em>Site</em>) mit geöffneter Kategorie Gebäude (<em>Buildings</em>). Die Zeile Geländebudget (<em>Site budget</em>) gibt die bisherigen Kosten des Geländes an.*



#### Gelände (Terrain)

Gelände (*Terrain*), die letzte Kategorie des Menüs Gelände, formt den Boden mit Pinseln in drei Größen: Anheben, Absenken, Einebnen (auf die Höhe, an der Sie drücken), Glätten, Teich (der eine Mulde gräbt und mit Wasser füllt) und Entwässern (*Raise, Lower, Level, Smooth, Pond, Drain*). Halten Sie die linke Taste und fahren Sie über den Boden. Die Plattform der Anlage (die Ausrüstung, das Betonfundament und der Schotter darum) bleibt eben, und der Pinselring wird darüber rot. Der Boden wechselt an steilen Hängen von Gras zu nackter Erde, und die Gebäude, Bäume, Straßen und Zäune folgen dem Boden, auf dem sie stehen.




![Ein um die Anlage gebautes Gelände: ein Leitstand, ein Verwaltungsgebäude, eine Zufahrtsstraße, ein Parkplatz, ein Teich und ein Wald.](images/screens_3d/site.jpg)

*Ein um die Anlage gebautes Gelände: ein Leitstand, ein Verwaltungsgebäude, eine Zufahrtsstraße, ein Parkplatz, ein Teich und ein Wald.*



#### Ihre eigenen Objekte

Die Kategorie Meine Objekte (*My objects*) des Menüs Gelände enthält die 3D-Modelle, die Sie selbst hineinbringen, etwa Bäume, Fahrzeuge oder Gebäude, die Sie in einem Modellshop gekauft haben. Ihre Kachel Importieren... (*Import...*) liest eine Datei in denselben Formaten wie das Anlagenmodell: glTF, GLB, FBX, OBJ, STL, PLY, 3D DWF und IFC sowie STEP, IGES, Rhino und FreeCAD über SolidCraft. DWSIM stellt das Modell auf seine Grundfläche, schätzt seine Einheit aus seiner Größe, wenn die Datei keine angibt, und behält es in einer Bibliothek in Ihrem Benutzerdatenordner, mit einem Bild für seine Kachel. Der Name der Datei gibt dem Objekt seinen Namen und eine Kategorie: Ein Baum gehört zur Natur, ein Lastwagen zu den Fahrzeugen, und alles andere zu den Versorgungseinrichtungen.

Sobald ein Objekt in der Bibliothek ist, platzieren, drehen, verschieben und reißen Sie es wie die anderen ab, und es erscheint auch unter den Objekten seiner Kategorie. Ein Rechtsklick auf seine Kachel öffnet ein Feld, in dem Sie seinen Namen, seine Kategorie, seine Kosten und seine Höhe ändern oder es aus der Bibliothek entfernen; das Modell wird in jeder Richtung gleich auf die neue Höhe skaliert. Die Kategorie bestimmt, in welche Zeile des Budgets und der Techno-ökonomischen Analyse (*Techno-Economic Analysis*) die Kosten gehen, und die Kosten bleiben null, bis Sie welche angeben.

Die Simulation behält von jedem Objekt, das sie verwendet, nur den Namen, die Größe, die Kosten und einen Fingerabdruck, und nie das Modell, weil die Lizenz eines gekauften Modells die Weitergabe selten erlaubt. Wenn die Simulation auf einem Rechner geöffnet wird, dessen Bibliothek das Objekt nicht enthält, zeichnet das Fenster einen durchsichtigen Kasten seiner Größe mit einem Fragezeichen, und das Budget zählt es weiterhin mit.

Ein detailliertes Modell kann Millionen von Dreiecken haben. Wenn ein Objekt auf dem Bildschirm klein ist, zeichnet das Fenster an seiner Stelle sein Bild, sodass ein Wald aus solchen Bäumen aus der Ferne wenig kostet. Aus der Nähe gesehen verlangsamen viele Kopien eines schweren Modells das Fenster trotzdem, und die Meldung des Imports sagt das, wenn ein Modell mehr als 300 000 Dreiecke hat.




![Die Kategorie Meine Objekte (<em>My objects</em>) des Menüs Gelände, mit der Kachel Importieren... (<em>Import...</em>) und einem importierten Baum.](images/screens_3d/site_my_objects.png)

*Die Kategorie Meine Objekte (<em>My objects</em>) des Menüs Gelände, mit der Kachel Importieren... (<em>Import...</em>) und einem importierten Baum.*



#### Geländebudget, TEA und LCA

Jede Art von Objekt hat geschätzte Kosten (je Stück, je Meter oder je Quadratmeter) in US-Dollar von 2026, die auf ihrer Kachel angezeigt werden, bevor Sie es bauen. Die Zeile Geländebudget (*Site budget*) des Menüs Gelände (*Site*) zeigt die Kosten des gesamten Geländes, und ein Klick darauf öffnet ein Feld mit der Anzahl und den Kosten jeder Kategorie, den Erdarbeiten (dem Volumen des Bodens, das die Geländepinsel bewegt haben) und dem CO2, das im Beton, im Stahl und im Asphalt des Geländes und im Diesel der Erdarbeiten steckt. Das sind grobe Schätzungen für die Planung, und sie ersetzen kein Angebot.

DWSIM behält eine Zusammenfassung des Geländes in der Simulation, und zwei Werkzeuge von DWSIM Plus (Patreon) können sie verwenden:

- **Techno-ökonomische Analyse** (*Techno-Economic Analysis*): Eine Option im Reiter Capital cost übernimmt die Auxiliary Buildings (die Gebäude des Geländes), die Site Preparation (Straßen, Befestigungen, Zäune, Natur und Erdarbeiten) und eine Position Site Facilities (Sicherheit, Versorgung und Fahrzeuge) aus dem Gelände, auf das Datum, den Standort und die Währung des Falls gebracht, anstelle von Prozentsätzen der Kosten der gekauften Ausrüstung. Die Spalte Percentage of zeigt in diesen Zeilen 3D site, und wenn Sie die Option ausschalten, kommen die Prozentsätze zurück.

- **Ökobilanz** (*Life Cycle Assessment*): Eine Option fügt dem Inventar den Bau des Geländes hinzu, als den Beton, den Stahl, den Asphalt und den Diesel der Erdarbeiten, die er benötigt, verteilt über eine Lebensdauer des Geländes, die Sie festlegen (standardmäßig 20 Jahre).

Beide Optionen sind standardmäßig aus, und sie sind nur verfügbar, wenn die Simulation ein im 3D-Fenster aufgebautes Gelände hat.




![Der Reiter Capital cost der Techno-ökonomischen Analyse (<em>Techno-Economic Analysis</em>) mit eingeschalteter Option: Site Preparation, Auxiliary Buildings und Site Facilities stammen aus dem im 3D-Fenster aufgebauten Gelände.](images/screens_3d/tea_site.png)

*Der Reiter Capital cost der Techno-ökonomischen Analyse (<em>Techno-Economic Analysis</em>) mit eingeschalteter Option: Site Preparation, Auxiliary Buildings und Site Facilities stammen aus dem im 3D-Fenster aufgebauten Gelände.*



#### Bühnen, Leitern und Treppen

DWSIM zeichnet den Zugang, den die Bediener benutzen, um die Anlage zu erreichen. Ein stehender Behälter, der höher als 8 m ist, erhält alle 6 m einen Bühnenring mit Handlauf, Knieleiste und Fußleiste sowie eine Leiter mit Rückenschutz vom Boden aus. Wenn das Handrad eines handbetätigten Ventils höher als 1.83 m über dem Boden liegt und keine Bühne es erreicht, fügt DWSIM unter dem Handrad eine Bühne hinzu, wobei das Handrad 300 mm innerhalb ihrer Kante liegt. Der Weg nach oben ist eine Treppe, wenn das Ventil drosselt (ein Durchgangsventil oder ein Eckventil), weil es oft bedient wird, und eine Leiter für die übrigen Ventile, mit Rückenschutz ab 3 m (ISO 14122).

Wenn das Handrad oder der Hebel über dem Kopf eines Behälters mit Ringen liegt, liegt die Bühne auf dem Behälter auf und reicht über seinen obersten Ring hinaus, wo eine kurze Leiter beginnt. Der Bediener steigt die Leiter mit Rückenschutz des Behälters bis zu diesem Ring hinauf und dann die kurze Leiter, sodass ein einzelner Abschnitt nicht mehr als 10 m steigt (ISO 14122-4).




![Der Bediener im Gehmodus beim Besteigen der Leiter mit Rückenschutz einer Kolonne, darüber die Bühnenringe.](images/screens_3d/access_climb.jpg)

*Der Bediener im Gehmodus beim Besteigen der Leiter mit Rückenschutz einer Kolonne, darüber die Bühnenringe.*



**Klettern:** Wenn Sie im Gehmodus am Fuß einer Leiter oder auf einer Bühne E drücken, nimmt der Bediener die Leiter. W steigt mit 0.45 m/s auf und S steigt ab, das Klettern hält an jeder Bühne an, und E bringt den Bediener dort oder am Fuß von der Leiter. Der Bediener geht Treppen hinauf und hinunter und geht auf den Ringen und den Bühnen, und das Geländer hält den Bediener zurück, außer dort, wo eine Leiter oder eine Treppe ankommt. Ein Ventil oder ein Messgerät ist in Reichweite, wenn es zwischen 0.6 m unter den Füßen und 2.4 m über ihnen liegt.

**Eigenen Zugang zeichnen:** Wenn Sie ein Anlagenmodell importieren oder aufbauen, enthält die Kategorie Zugang (*Access*) des Menüs Gelände (*Site*) die Werkzeuge für seine Bühnen. Bühne (*Platform*) zeichnet eine Bühne als Umriss: Klicken Sie auf ihre Ecken und beenden Sie mit einem Doppelklick oder mit der Eingabetaste. Bild auf und Bild ab ändern ihre Höhe, ein Klick auf das Modell übernimmt die Höhe des angeklickten Punkts, und ein Klick auf ein Handrad setzt die Bühne auf die Höhe, mit der sie das Handrad erreicht. Leiter (*Ladder*) setzt eine Leiter an die Kante einer Bühne, hinunter bis zum Boden darunter, mit Rückenschutz ab 3 m. Treppe (*Stairway*) setzt eine Treppe an eine Kante, und \[ und \] ändern ihre Neigung von 30 bis 45 Grad. Bearbeiten (*Edit*) ändert das Geländer, den Namen, die Höhe oder den Rückenschutz eines Elements oder entfernt es. Bei einem importierten Modell sind die Bühnen nur Daten über seinem Stahlbau: Sie liefern den Boden, das Klettern und die Studie, und ein Umriss zeigt sie an, während Sie bearbeiten.




![Eine Bühne, die mit dem Werkzeug Bühne der Kategorie Zugang als Umriss gezeichnet wurde.](images/screens_3d/access_platform.jpg)

*Eine Bühne, die mit dem Werkzeug Bühne der Kategorie Zugang als Umriss gezeichnet wurde.*



**Vorschläge und Erkennung:** Wenn das Fließbild ein importiertes Modell oder Zugänge des Benutzers enthält, fügt DWSIM Bühnen nicht von selbst hinzu. Vorschläge (*Proposals*) listet die Ventile auf, die noch kein Zugang erreicht, mit einer Bühne für jedes, und Sie übernehmen oder verwerfen jeden Vorschlag. Im Modell suchen (*Find in the model*) liest das importierte Modell und die Ebenen der Punktwolken und findet die Bühnen (ebene Platten höher als 0.5 m mit mehr als 1 m²), die Leitern (Paare von Holmen mit Sprossen und ihre Rückenschutze) und die Treppen (Wangen mit Stufen). Sie behalten oder verwerfen, was gefunden wird. Die Klassen einer IFC-Datei und die Namen eines E3D-Baums helfen dort, wo die Form allein nicht entscheidet.




![Die Bühnen, die DWSIM an den Ventilen vorschlägt, die noch kein Zugang erreicht.](images/screens_3d/access_proposals.jpg)

*Die Bühnen, die DWSIM an den Ventilen vorschlägt, die noch kein Zugang erreicht.*



**Mit dem Fließbild gespeichert:** Der Zugang des Benutzers wird im Fließbild mit der Quelle jedes Elements gespeichert: vom Benutzer gezeichnet, aus einem Vorschlag übernommen, im importierten Modell gefunden oder in einer Punktwolke gefunden. Die Studie zum Arbeiten in der Höhe der PrHA liest alles davon, zusammen mit dem Zugang, den DWSIM zeichnet.

#### Das Entlastungssystem

Die Kategorie Entlastung (*Relief*) des Menüs Gelände (*Site*) zeichnet das Entlastungssystem, das die Anlage braucht, aus einem Screening nach API 520 und API 521. Jeder Behälter, jede Trommel, jede Kolonne und jeder Drucktank erhält ein Sicherheitsventil, das auf seinen Auslegungsdruck eingestellt ist. Das ist der größere Wert aus dem Betriebsdruck plus 10 % und plus 1.7 bar (Überdruck), sofern Sie keinen eigenen eingeben. Seine Last ist der größere Wert aus dem Brandfall, berechnet aus der benetzten Fläche bis 7.6 m über dem Boden, und dem blockierten Auslass des Dampfes, und seine Düsenfläche ist der API-526-Buchstabe, den API 520 verlangt. Ein Fluid, das brennt oder vergiftet, geht zur Fackel, und Wasser, Stickstoff, Sauerstoff, Argon, Kohlendioxid, Helium und Luft gehen in die Atmosphäre. Ein drucklos betriebener Tank atmet über Druck- und Vakuumventile (API 2000), deshalb erhält er kein Sicherheitsventil.

**Das Panel:** Entlastungssystem (*Relief system*) öffnet das Panel. Es enthält den Schalter, der das System in der Anlage zeichnet, einen Satz mit der Fackel, die Bereiche des Fackeltyps und eine Zeile für jedes Ventil mit seinem Apparat, seinem Ansprechdruck (hier geben Sie Ihren eigenen ein), seiner Last, dem maßgebenden Fall, seiner Düsenfläche und dem Ort, an dem es entlastet. Ein Ventil kann ausgelassen werden.




![Das Panel des Entlastungssystems mit den Ventilen der Anlage und der Fackel, die sie brauchen.](images/screens_3d/relief_panel.png)

*Das Panel des Entlastungssystems mit den Ventilen der Anlage und der Fackel, die sie brauchen.*



**In der Anlage:** Jedes Ventil steht auf einem Steigrohr oben auf seinem Apparat, mit seinem Lüfthebel, damit der Zugang der Anlage es erreicht. Die Stichleitungen fallen 1 zu 100 zur Sammelleitung, und die Sammelleitung verläuft oben auf der Rohrbrücke und fällt 1 zu 500 zum Fackelabscheider, 15 m vor der Fackel. Eine geschlossene Bodenfackel nimmt bis zu 50 t/h auf, eine Hochfackel bis zu 500 t/h, und darüber eine Hochfackel mit einem größeren Fackelabscheider und einem Tauchtopf. Sie können diese Bereiche im Panel ändern. DWSIM setzt die Fackel auf die Seite der Anlage, die von der Leitwarte abgewandt ist, in dem Abstand, der am nächsten Apparat 1.58 kW/m² einhält, und Fackel versetzen (*Move the flare*) setzt sie dorthin, wo Sie klicken. Ein Ventil, das in die Atmosphäre entlastet, erhält eine Entlüftung, die 3 m über den Bühnen im Umkreis von 15 m endet.




![Die Sicherheitsventile an den Abscheidern, die Sammelleitung zum Fackelabscheider und die Hochfackel.](images/screens_3d/relief_plant.jpg)

*Die Sicherheitsventile an den Abscheidern, die Sammelleitung zum Fackelabscheider und die Hochfackel.*



**Das Fackelnetz:** Mit dem Rohrnetz (*Pipe Network*) von DWSIM Premium+ wandelt Das Fackelnetz im Fließbild aufbauen (*Build the flare network in the flowsheet*) das System in ein Netz um, das das Fließbild berechnet (RELIEF-NET). Das Netz enthält für jedes Ventil eine Entlastungseinrichtung, die Stichleitungen und die Sammelleitung mit den Längen und den Steigungen ihrer Verläufe in der Anlage, den Fackelabscheider, die Leitung zur Fackel, den Schornstein und die Spitze. Jedes Ventil entlastet seine maßgebende Last gleichzeitig, deshalb prüft das Netz die Gegendrücke der Sammelleitung konservativ, und seine Entlastungsszenarien (*Relief Scenarios*) teilen die Lasten nach Störfällen auf. Um es erneut aufzubauen, löschen Sie zuerst das Netz. Ohne Premium+ zeigt das Panel nur das Screening.

#### Die Entwässerung

Die Kategorie Entwässerung (*Drainage*) des Menüs Gelände (*Site*) zeichnet die Entwässerung der Anlage. Ein handbetätigtes Entleerungsventil sitzt am Boden jedes Behälters, jeder Kolonne und jedes Tanks, am Gehäuse jeder Pumpe und an den Tiefpunkten der Flüssigkeitsleitungen. Wenn eine Entleerung ein Fluid aufnimmt, das brennt oder vergiftet, geht sie in die geschlossene Entwässerung: eine erdverlegte Sammelleitung zur Trommel der geschlossenen Entwässerung, deren Pumpe die Flüssigkeit zum Slop-Tank schickt. Wenn sie Wasser oder ein inertes Fluid aufnimmt, geht sie in einen Trichter der ölhaltigen Entwässerung, die zum Öl-Wasser-Abscheider läuft. Eine gefährliche Entleerung über 10 barg erhält zwei Ventile in Reihe.

**Regenwasser:** Die befestigte Prozessfläche, 3 m rund um die Apparate, hat eine Randeinfassung, und ihr Regen läuft über einen Einlauf je 400 m² zum Abscheider. Der Abfluss folgt dem Rationalverfahren, Q = C i A, mit 120 mm/h und C = 0.9, sofern Sie diese Werte nicht ändern, und die Leitung zum Abscheider wird nach Manning bei Vollfüllung ausgelegt. Der Abscheider folgt API 421: Öltröpfchen von 150 µm steigen mit 1.8 mm/s auf, seine horizontale Fläche ist 1.6 Q / Vt, und seine Länge ist das Fünffache seiner Breite. Er schickt sein Öl zum Slop-Tank und sein Wasser zur Abwasserbehandlung, die am Auslauf einleitet.




![Die Entwässerung neben der Anlage: die Trommel der geschlossenen Entwässerung in ihrer Grube mit ihrer Pumpe, der Öl-Wasser-Abscheider, der Slop-Tank in seiner Auffangwanne und die Abwasserbehandlung.](images/screens_3d/drainage_plant.jpg)

*Die Entwässerung neben der Anlage: die Trommel der geschlossenen Entwässerung in ihrer Grube mit ihrer Pumpe, der Öl-Wasser-Abscheider, der Slop-Tank in seiner Auffangwanne und die Abwasserbehandlung.*



**Das Panel:** Entwässerung (*Drainage*) öffnet das Panel. Es enthält den Schalter, drei Sätze mit der Trommel und ihrer Pumpe, dem Regenwasser und dem Abscheider, die Felder für den Regen, den Abfluss und den Druck der Doppelabsperrung sowie eine Zeile für jede Entleerungsstelle mit ihrer Art, ihrem Fluid, ihrer Temperatur und ihrem Druck, der Entwässerung, in die sie geht, und ihren Ventilen. Sie können eine Entleerung in die andere Entwässerung schicken oder sie auslassen, und zwei Werkzeuge versetzen den Abscheider und den Slop-Tank. Die erdverlegten Leitungen bleiben unterirdisch, und das Fenster hält das Gelände über ihnen auf Bodenniveau.




![Das Panel der Entwässerung mit den Entleerungsstellen der Anlage.](images/screens_3d/drainage_panel.png)

*Das Panel der Entwässerung mit den Entleerungsstellen der Anlage.*



**In der Studie:** Die Entleerungsventile sind handbetätigte Ventile der Anlage, deshalb finden der Zugang und die Ergonomie der PrHA sie. Die PrHA prüft außerdem, was jede Entleerung aufnimmt, wohin sie geht und durch wie viele Ventile.

#### Ein 3D-Modell der Anlage importieren

Wenn die Anlage bereits ein 3D-Modell hat, etwa das Modell eines Anlagenplanungsprogramms, eine IFC- oder STEP-Datei der Planer oder einen Scan einer Anlage im Betrieb, kann das 3D-Fenster dieses Modell anstelle der Ausrüstung zeigen, die DWSIM zeichnet. Das Fenster teilt das Modell in Ausrüstung, Rohrleitungen, Tragwerk und Tiefbau, schlägt das Fließbildobjekt vor, für das jedes Ausrüstungsteil steht, und lässt Sie die Vorschläge in einer Überprüfung prüfen und korrigieren. Die Modelldatei bleibt, wo sie ist: Die Simulation behält ihren Pfad, so wie er ist und relativ zur Simulationsdatei, und DWSIM behält eine vorbereitete Kopie des Modells in Ihrem Benutzerdatenordner.

##### Formate

- **glTF, GLB, OBJ, STL und PLY:** DWSIM liest sie, mit den Namen und den Farben der Objekte, wenn die Datei sie enthält.

- **FBX:** Das 3D-Fenster konvertiert es.

- **3D DWF und DWFX:** die Dateien, die Navisworks und die Anlagenplanungsprogramme veröffentlichen. DWSIM liest den Baum des Modells (Bereiche, Ausrüstung, Leitungen) und den Namen jedes Objekts.

- **IFC (IFC2x3 und IFC4):** DWSIM liest die Bezeichnung und den Namen jedes Elements, die Baugruppen, die es enthalten, seine Farbe und seine Klasse. Die Klasse sagt, ob das Element Ausrüstung (ein Tank, eine Pumpe), eine Rohrleitung oder ein Teil des Tragwerks ist.

- **STEP, IGES, Rhino (.3dm) und FreeCAD (.fcstd):** SolidCraft konvertiert sie, deshalb muss es installiert sein. Die Produkte der Datei behalten ihre Namen.

Wenn eine Datei ihre Einheit oder ihre senkrechte Achse nicht angibt, schätzt DWSIM sie aus der Größe des Modells. Der erste Import verschiebt das Modell so, dass die Mitte seines Grundrisses im Ursprung liegt und sein tiefster Punkt auf dem Boden.

##### Das Modell importieren

Importieren... (*Import...*) in der Zeile Anlagenmodell (*Plant model*) des Feldes Einstellungen (*Settings*) öffnet den Dateidialog. DWSIM liest das Modell im Hintergrund, und die Statuszeile sagt, wie der Import läuft; ein Modell mit einigen Millionen Dreiecken benötigt von einigen Sekunden bis zu einer Minute. Das Modell erscheint dann in der Anlage, und die Zeile Anzeigen (*Show*) schaltet das Modell und die Ausrüstung, die DWSIM zeichnet, ein und aus. Entfernen (*Remove*) nimmt das Modell aus der Simulation, und Strg+Z bringt es zurück.

Wenn Sie die Simulation auf einem anderen Rechner öffnen, sucht DWSIM die Modelldatei unter ihrem Pfad und neben der Simulationsdatei und bereitet das Modell neu vor, sobald es die Datei findet. Wenn DWSIM die Datei nicht findet, zeichnet das Fenster die Ausrüstung so, wie es ohne ein Modell tut.

Wenn die Planer eine neue Revision der Modelldatei über die alte speichern, bemerkt DWSIM das, solange das 3D-Fenster geöffnet ist, und liest das Modell dort neu, wo das alte stand. Die Gruppen, die Sie gebildet haben, behalten ihre Inseln, jedes Fließbildobjekt behält die Gruppe, die die meisten seiner alten Inseln enthält, und die Schnitte werden dort wieder angelegt, wo sie waren. Die Statuszeile sagt, was erhalten blieb, und was nicht wiedergefunden wurde, erscheint in der Überprüfung. Strg+Z geht zur vorherigen Revision zurück, bis Sie das Fenster erneut öffnen.

##### Ausrüstung, Rohrleitungen und Tragwerk

DWSIM teilt das Modell in Gruppen, und jede Gruppe ist Ausrüstung, Rohrleitung, Tragwerk oder Tiefbau. Wenn die Datei einen Baum von Objekten enthält, stammen die Gruppen aus dem Baum: Die Wörter der Namen sagen, was ein Zweig enthält (EQUIPMENT, PIPING, STRUCTURE, CIVIL und ihre portugiesischen Formen), und ein Objekt, dessen Name eine Bezeichnung wie V-100 oder P-250A trägt, ist ein Ausrüstungsteil. Wenn das Modell ein einziges Netz ist, stammen die Gruppen aus den Formen. Ein runder Körper in der Größe eines Behälters ist ein Behälter oder eine Kolonne, und er nimmt die Stutzen, Böden, Röcke und Bühnen auf, die ihn berühren; die Rohre und Formstücke, die einander berühren, bilden Leitungen; ein kompakter Quader in der Größe einer Maschine ist eine Maschine; und der Rest ist Tragwerk. Wenn eine Leitung zwei Ausrüstungsteile berührt, verbindet sie diese, wie es eine Rohrleitung der Anlage tut.

DWSIM schlägt dann für jedes Ausrüstungsteil das Fließbildobjekt vor, für das es steht. Die Bezeichnung wiegt am meisten: Wenn das Element und das Objekt dieselbe Bezeichnung haben oder wenn der Name des Elements die Bezeichnung des Objekts ist, ist der Vorschlag so gut wie sicher. Wenn die Elemente keine Bezeichnungen tragen, vergleicht DWSIM die Art der Ausrüstung, ihre Größe, ihren Platz in der Anlage und die Leitungen, die sie mit den anderen verbinden, und es schlägt nur die eindeutigen Fälle vor. Abgleichen (*Match*) schlägt erneut vor, nachdem Sie das Fließbild geändert haben, und es behält die Entscheidungen, die Sie schon getroffen haben.

##### Die Überprüfung

Überprüfen (*Review*) zeigt das Modell mit seinen Gruppen in Farben: grün für Ausrüstung, die für ein Fließbildobjekt steht, gelb für einen Vorschlag, grau für Ausrüstung ohne Objekt, blau für Rohrleitungen sowie sandfarben und braun für Tragwerk und Tiefbau. Das Feld listet die Ausrüstung mit den Vorschlägen auf, und für die gewählte Gruppe zeigt es die Größe, die Anzahl der Inseln und die Gründe für den Vorschlag.

- **Auswählen:** Ein Klick wählt eine Gruppe aus, Strg+Klick fügt Gruppen zur Auswahl hinzu, Alt+Klick wählt einzelne Inseln einer Gruppe, und ein Doppelklick rahmt die Gruppe ein.

- **Das Objekt wählen:** Übernehmen (*Accept*) übernimmt den Vorschlag, Löschen (*Clear*) verwirft das Objekt, und Zuweisen (*Assign*) wählt ein anderes Objekt aus der Liste. Hinzufügen (*Add*) lässt die Gruppe für ein weiteres Objekt stehen, etwa wenn das Fließbild einen Wärmeübertrager als zwei Erhitzer zeichnet. Im Fließbild erstellen (*Create in flowsheet*) fügt ein Fließbildobjekt der Art der Gruppe dort hinzu, wo die Gruppe steht.

- **Die Gruppen korrigieren:** Rolle festlegen (*Set role*) ändert, was die gewählten Gruppen sind (Ausrüstung, Rohrleitung, Tragwerk, Tiefbau oder ausgeblendet), Zusammenfügen (*Join*) macht aus den gewählten Gruppen eine, und Trennen (*Split*) macht aus den mit Alt+Klick gewählten Inseln eine eigene Gruppe.

- **Fehlende Verbindungen:** Die Liste zeigt die Paare von Objekten, die eine Leitung des Modells verbindet, während kein Strom des Fließbildes es tut. Verbinden -\> (*Connect -\>*) und Verbinden \<- (*Connect \<-*) fügen den Strom in der Richtung hinzu, die Sie wählen.

Jede Änderung ist ein Schritt von Strg+Z im Fenster, und DWSIM behält die Gruppen und die Entscheidungen in der Simulation.




![Die Überprüfung eines Modells, das aus dem Beispiel der Erdgasaufbereitungsanlage exportiert wurde. Jedes Element trägt die Bezeichnung seines Fließbildobjekts, sodass alle zehn Elemente vorgeschlagen werden (gelb), und die Leitungen sind blau.](images/screens_3d/model_review.png)

*Die Überprüfung eines Modells, das aus dem Beispiel der Erdgasaufbereitungsanlage exportiert wurde. Jedes Element trägt die Bezeichnung seines Fließbildobjekts, sodass alle zehn Elemente vorgeschlagen werden (gelb), und die Leitungen sind blau.*



Sobald eine Gruppe für ein Fließbildobjekt steht, zeichnet das Fenster die Gruppe des Modells anstelle der Ausrüstung, die DWSIM baut, und das Objekt nimmt seinen Platz im 3D-Layout von der Gruppe, sodass Sie es dort nicht von Hand verschieben können. Wo das Modell zwischen zwei seiner Elemente eigene Rohrleitungen hat, weichen die Leitungen, die DWSIM zwischen ihnen verlegt, diesen.




![Dieselbe Anlage, nachdem die Vorschläge übernommen wurden: Das Modell steht für die Ausrüstung, und die Leitungen, die DWSIM verlegt, weichen den Rohrleitungen des Modells.](images/screens_3d/model_in_place.png)

*Dieselbe Anlage, nachdem die Vorschläge übernommen wurden: Das Modell steht für die Ausrüstung, und die Leitungen, die DWSIM verlegt, weichen den Rohrleitungen des Modells.*



##### Scans und verschmolzene Netze

Eine Photogrammetrie oder ein Laserscan liefert die ganze Anlage als eine durchgehende Oberfläche, ebenso ein Programm, das ein Modell verschmilzt und neu vernetzt. In diesem Fall entfernt DWSIM zuerst den Boden, die Ebene, auf der der größte Teil der nach oben zeigenden Oberfläche liegt, und teilt dann den Rest dort, wo die Oberfläche in einer konkaven Kante abknickt, etwa dort, wo eine Rohrleitung in einen Behälter mündet oder ein Behälter auf einem Rahmen steht. Ein Bereich in der Form eines Rohrabschnitts zählt als Leitung, auch dort, wo er abknickt. Die Bereiche durchlaufen dann dieselbe Gruppierung und Zuordnung wie die Objekte einer CAD-Datei.

Wenn ein Bereich noch zwei Dinge enthält, etwa eine Trommel mit ihren Auflagern in einem verrauschten Scan, teilt ihn die Zeile Schneiden (*Cut*) der Überprüfung. Wählen Sie die Inseln oder die Gruppe, wählen Sie Horizontal, Quer zu X (*Across X*) oder Quer zu Y (*Across Y*), bewegen Sie die Ebene mit dem Schieberegler und klicken Sie auf Schneiden: Die Flächen jenseits der Ebene werden zu neuen Inseln. DWSIM behält den Schnitt mit dem Modell und legt ihn jedes Mal neu an, wenn es das Modell vorbereitet.




![Eine Anlage, die als eine durchgehende Oberfläche vernetzt wurde: Der Boden, die beiden Trommeln, die Leitung und der Pumpenrahmen kommen als eigene Gruppen heraus, und die Ebene der Zeile Schneiden (<em>Cut</em>) kreuzt die gewählte Trommel.](images/screens_3d/model_scan_cut.png)

*Eine Anlage, die als eine durchgehende Oberfläche vernetzt wurde: Der Boden, die beiden Trommeln, die Leitung und der Pumpenrahmen kommen als eigene Gruppen heraus, und die Ebene der Zeile Schneiden (<em>Cut</em>) kreuzt die gewählte Trommel.*



#### Punktwolken: ein Laserscan der Anlage

Ein Laserscan einer bereits gebauten Anlage kann im 3D-Fenster über der Anlage des Fließbildes gezeigt werden. Sie können darauf messen, DWSIM die Leitungen und die Behälter darin finden lassen, die Trassen der gescannten Leitungen in die Rohrsegmente (*Pipe Segment*) der Simulation übernehmen und neue Ausrüstung gegen das prüfen, was vorhanden ist. Die Simulation ändert sich nur, wenn Sie einen Wert übernehmen.

##### Eine Wolke importieren

Importieren... (*Import...*) in der Zeile Punktwolke (*Point cloud*) des Feldes Einstellungen (*Settings*) nimmt eine Datei im Format E57, LAS, PTS, PTX, XYZ (auch TXT, ASC und CSV) oder PLY. Scannerprogramme haben eigene Formate (RCP, LGS, LFD, FLS), exportieren Sie daraus also E57. Die Scans der Datei müssen bereits registriert sein, das heißt, sie müssen ein Koordinatensystem teilen.

DWSIM indiziert die Datei einmal, und die Statuszeile zeigt, wie weit es ist. Ein Scan von einigen Gigabyte benötigt einige Minuten, und danach öffnet sich die Wolke sofort. Die Simulationsdatei behält den Pfad der Wolkendatei und die Lage der Wolke in der Anlage, und sie behält die Punkte nicht. Der Index wird in einem Cache auf Ihrem Rechner gehalten. Wenn Sie die Simulation auf einem anderen Rechner öffnen, sucht DWSIM die Wolkendatei unter ihrem Pfad und neben der Simulationsdatei und erstellt den Index neu, wenn es die Datei findet.

Eine neue Wolke wird mit der Mitte ihrer Grundfläche im Ursprung der Anlage abgelegt, weil die Koordinaten eines Geländes Kilometer davon entfernt sein können. Die Zeilen unten im Feld Messen (*Measure*) verschieben und drehen die Wolke, und Diese Höhe auf null setzen (*Put this height at zero*) bringt den Boden des Scans auf den Boden der Anlage, nachdem Sie einen Punkt des Bodens gemessen haben.

Die Zeilen unter Punktwolke wählen, was die Punkte färbt (die Farbe des Scans, die Intensität, die Höhe, die Klasse oder die Abweichung), die Größe eines Punktes, einen Schnitt unter und über einer Höhe und eine Schnittbox um die gewählten Elemente, damit Sie ein Geschoss oder eine Einheit allein sehen. Das Fenster zeichnet so viele Punkte, wie die Bildqualität erlaubt (2 Millionen bei Low, 5 Millionen bei Medium und 10 Millionen bei High), und nimmt mehr Detail, wo die Ansicht nahe ist.

##### Messen

Messen (*Measure*) öffnet oben rechts ein Feld, und von da an misst ein Klick auf die Wolke. Esc löscht, was gemessen wurde.

- **Punkt, Abstand und Winkel:** Ein Punkt gibt seine Lage und Höhe an, zwei Punkte geben den Abstand, den Abstand im Grundriss und den Höhenunterschied an, und drei Punkte geben den Winkel am zweiten an.

- **Rohr oder Mantel** (*Pipe or shell*): Ein Klick auf die Seite eines Rohres oder eines Behälters passt einen Zylinder an die Punkte um ihn an. Das Feld zeigt den Außendurchmesser, die Länge, die Neigung und den Fehler der Anpassung.

- **Leitung verfolgen** (*Follow line*): derselbe Klick, und DWSIM folgt dann dem Rohr durch seine Bögen, bis die Punkte enden. Das Feld zeigt die Länge entlang der Mittellinie und die Anzahl der Bögen.

- **Ebene und Kugel:** ein Boden, eine Wand oder eine Platte sowie ein Kugeltank oder ein Boden.

Wenn der Durchmesser innerhalb von 3 mm oder 2 % einer Nenngröße liegt, zeigt das Feld diese Größe. Wenn er zwischen zwei Größen fällt, ist die Leitung wahrscheinlich isoliert, und das Feld listet die Paare aus Größe und üblicher Isolierdicke auf, die das erklären. Ein Scanner am Boden sieht die Oberseite einer Leitung nicht, klicken Sie also auf ihre Seite.

Erstellen (*Create*) macht aus einem angepassten Zylinder oder einer Kugel eine Grundoperation, dort, wo der Scan sie hat: Ein Behälter übernimmt den Durchmesser und die Länge des Mantels und liegt, wenn der Mantel liegt. Give to the selected object gibt die Lage und die Größe an ein Objekt, das das Fließbild bereits hat.

##### Die Anlage finden

Anlage finden (*Find plant*) sucht die ganze Anlage in der Wolke ohne einen Klick. Es läuft im Hintergrund, und dieselbe Schaltfläche bricht es ab. DWSIM findet den Boden, die Wände und die Bühnen, passt die Rohre an und verbindet sie zu Leitungen mit ihren Bögen und T-Stücken und nimmt die größeren Zylinder und Kugeln als Behälter, Kolonnen und Kugeltanks. Was in der Nähe eines Mantels übrig bleibt, gehört zu ihm, was auf einer Leitung übrig bleibt, ist ein Formstück, und was allein steht, ist ein Körper.

Das Ergebnis öffnet sich in der oben beschriebenen Überprüfung des Anlagenmodells, wo jedes Ausrüstungsteil anhand seiner Art, Größe, Lage und Leitungen einem Objekt des Fließbildes zugeordnet wird und wo Sie Objekte übernehmen, zuweisen, zusammenfügen, trennen oder erstellen. Mit Wolkenfarbe \> Class (*Cloud colour \> Class*) erscheint der Boden braun, Wände und Bühnen grau, Rohre grün, Mäntel blau, Kugeln violett, Körper orange und Formstücke gelb. Die Punkte, die die Extraktion nicht verwendet hat, erscheinen dunkelgrau, und dort ist zu suchen, was sie übersehen hat.

##### Vom Feld in die Simulation

In die Simulation... (*To the simulation...*) in der Zeile Felddaten (*Field data*) zeigt, was Anlage finden (*Find plant*) gefunden hat, neben dem, was das Fließbild hat.

- **Leitungen:** Jede Leitung des Feldes wird zum hydraulischen Profil eines Rohrsegments (*Pipe Segment*): ein gerader Abschnitt für jeden Schenkel, mit seiner Länge und seiner Steigung, ein Krümmer bei jedem Richtungswechsel sowie die T-Stücke und Reduzierstücke der Leitung. Ein Scan sieht nur die Außenseite eines Rohres, deshalb liest DWSIM die Nennweite aus dem gemessenen Durchmesser und nimmt die Wand aus der Wanddickenreihe, die Sie wählen. Anwenden (*Apply*) schreibt das Profil in ein Rohrsegment oder setzt ein neues Rohrsegment an die Stelle eines Stroms.

- **Ausrüstung:** Für jedes Objekt, für das ein Ausrüstungsteil des Scans steht, zeigt eine Tabelle den Durchmesser, die Länge, die Ausrichtung und die Höhenlage der Simulation und des Feldes, und der Feldwert ist rot, wenn sich beide um mehr als 2 % oder 2 cm unterscheiden. Schreiben (*Write*) gibt die angehakten Werte an das Objekt. Ein Abscheider übernimmt den Durchmesser, die Länge und die Ausrichtung, und ein Tank übernimmt das Volumen, das sie ergeben.

Die Extraktion unterscheidet Ventile, Flansche und Stützen nicht, deshalb sind sie nicht im Profil: Das Feld sagt, wie viele Formstücke die Leitung hat, und Sie fügen die Ventile im Editor des Rohrsegments hinzu. Lösen Sie das Fließbild nach einem Anwenden, um den Druckverlust zu sehen.

##### Eine bestehende Anlage prüfen

Bestehende Anlage... (*Existing plant...*) in der Zeile Felddaten (*Field data*) enthält die Prüfungen eines Umbaus gegen den Scan der Anlage.

- **Ausgeblendete Volumen:** Legen Sie die Schnittbox um einen Teil der Wolke, der abgerissen wurde oder der im Weg steht, und drücken Sie Schnittbox ausblenden (*Hide the clip box*). Seine Punkte werden aus der Zeichnung, aus den Klicks, aus der Kollisionsliste und aus der Abweichungskarte ausgelassen, und Wiederherstellen (*Restore*) zeigt sie wieder.

- **Kollisionen** (*Clashes*): Kollisionen prüfen (*Check clashes*) testet die neuen Objekte des Fließbildes gegen die Wolke. Ein Objekt ist neu, wenn der Scan es nicht gesehen hat, das heißt, wenn es kein Stück der Extraktion, keine angepasste Form und keine Leitung des Feldes übernommen hat, und eine Leitung ist neu, wenn sie an einem neuen Ausrüstungsteil beginnt oder endet. Die Liste enthält die Objekte, unter deren Oberfläche Punkte der Wolke tiefer als die Toleranz liegen, und ein Klick auf eine Zeile führt die Ansicht dorthin.

- **Abweichungskarte:** Vergleichen (*Compare*) misst den Abstand jedes Punktes der Wolke zur Ausrüstung und zu den Leitungen des Fließbildes oder zu einem importierten Anlagenmodell. Mit Wolkenfarbe \> Deviation ist die Wolke blau auf der Referenz, rot im Bereich, den Sie angegeben haben, und grau darüber hinaus, und das Feld sagt, wie viele Punkte im Bereich liegen und wie weit sie im Mittel entfernt sind.

- **Scannerpositionen:** Wenn die Datei sagt, wo der Scanner stand (eine E57 mit der Pose jedes Scans oder eine PTX), führt Los (*Go*) die Ansicht an diese Stelle, und Gehen (*Walk*) startet den Feldbediener von dort.

##### Der Assistent, Skripte und das Beispiel

Der KI-Assistent (*AI Assistant*) listet die Wolken auf, importiert eine Datei, deren Pfad Sie angeben, misst ein Rohr, einen Mantel oder ein Niveau an einer Stelle, findet die Anlage, listet auf, was das Feld gegenüber der Simulation hat, listet die Kollisionen auf und schreibt die Abweichungskarte. Er liest die Wolken und schreibt nicht in das Fließbild. Skripte erreichen dieselben Werkzeuge über den Teil Clouds der 3D-Anlage in der Fluent API, die auch einen synthetischen Scan der Anlage eines Fließbildes schreiben kann, um die Werkzeuge auszuprobieren.

Das Beispiel DWSIM 3D - Existing Plant against a Point Cloud kommt mit einem kleinen synthetischen Scan daneben. Seine Trommel V-201 ist neu, deshalb hat der Scan sie nicht, und sie steht quer über einer gescannten Leitung.

Die Extraktion wurde an synthetischen Scans getestet, die aus Fließbildern mit dem Rauschen und den Schatten eines echten Instruments gezeichnet wurden, wobei sie 96 bis 100 % der Rohrlänge und jeden Behälter und jede Kolonne findet. Sie wurde noch nicht an einem echten Scan ausgeführt. Erwarten Sie, dass sie Rohre übersieht, die dünner als drei Punktabstände sind, Rohre, die hinter anderen verborgen sind, und Ausrüstung, die nicht rund ist, etwa Pumpen, Verdichter und Luftkühler, und entfernen Sie in der Überprüfung die Geländer und Pfosten, die als Leitungen herauskommen.

#### Hinweise und Einschränkungen

- **Modelle:** Das Fenster zeichnet einfache Low-Poly-Modelle. Die Ausrüstung stammt aus ihren simulierten Größen, sodass sie in den Proportionen wie die Anlage aussieht, aber nicht in jedem Detail, und die Personen und Fahrzeuge sind stilisiert.

- **Positionen:** Die 2D-Zeichnung und das 3D-Fenster behalten getrennte Positionen, sodass das Anordnen der einen die andere nicht neu anordnet.

- **Sprache:** Das Fenster folgt der Sprache von DWSIM, aber die Namen der Ausrüstung und ihrer Eigenschaften sowie die Texte, die DWSIM für das Fenster schreibt (der Status des Zwillings, die Anweisungen eines Rundgangs, die Legende einer Fackelstudie, die Warnungen des Feldes), bleiben auf Englisch.

- **Simulation:** Das Gelände, die Personen und die Effekte nehmen nicht an der Simulation teil.

- **Anlagenmodelle:** Das Fenster zeigt ein importiertes Modell so, wie es ist, und bearbeitet seine Geometrie nicht. Die Öffnungen von IFC-Wänden und -Decken werden nicht ausgeschnitten, und eine gekrümmte IFC-Kante wird durch ihre Kontrollpunkte gezeichnet. Ein Scan ohne Bezeichnungen benötigt die Überprüfung, weil seine Formen die Art jedes Ausrüstungsteils verraten und offenlassen, welches Fließbildobjekt es ist.

- **Punktwolken:** Die Scans einer Datei müssen bereits registriert sein, weil DWSIM einen Scan nicht an einem anderen ausrichtet. Eine Feldstation und ein Bildschirm des Leitstands zeichnen die Wolke nicht, weil ihr Index auf dem Rechner liegt, auf dem DWSIM läuft. Die Abweichung hat kein Vorzeichen, sodass ein Punkt innerhalb eines Festkörpers dieselbe Farbe zeigt wie einer, der ebenso weit außerhalb liegt.

