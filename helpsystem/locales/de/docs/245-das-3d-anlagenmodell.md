# Das 3D-Anlagenmodell

#### Was es erstellt

In den folgenden Dateinamen steht *name* für den Namen der Simulationsdatei. 3D-Anlagenmodell exportieren (*Export 3D Plant Model*) macht aus jeder Grundoperation ein Ausrüstungsteil, dessen Größe aus den eigenen Daten der Grundoperation oder, wenn sie keine hat, aus ihren Strömen geschätzt wird, und platziert es dort, wo sich sein Symbol im Fließbild befindet, so skaliert, dass benachbarte Elemente den im Dialog eingestellten kleinsten Abstand einhalten. Jeder Stoffstrom wird zu einer Rohrleitung zwischen den Stutzen der Elemente, die er verbindet, in geraden Abschnitten und Bögen entlang einer Rohrbrücke verlegt und als Standardrohr für eine typische Geschwindigkeit seiner Phase dimensioniert: etwa 2 m/s für eine Flüssigkeit, 10 m/s für einen Zweiphasenstrom und 20 m/s für einen Dampf.

Wenn das hydraulische Profil eines Rohrsegments (*Pipe Segment*) eine Trassenführung im Grundriss enthält (ein Azimut an einem seiner Abschnitte oder einen Startpunkt, so wie die 2.5D-Ansicht, der Isometrie-Import und das Rohrnetz (*Pipe Network*) sie schreiben), zeichnet das Modell das Rohrsegment entlang dieser Trasse als eigene Leitung. Seine Abschnitte haben ihre wahren Längen, Steigungen und Richtungen, seine Ventile erhalten Gehäuse, Spindeln und Flansche, Stützen tragen die Abschnitte, die über dem Boden verlaufen, und die Zulauf- und Austrittsleitungen schließen an den beiden Enden der Trasse an. Die Trasse biegt nur in Vierteldrehungen ab, sodass der Eintritt links und der Austritt rechts bleibt, wie im Fließbild. Wenn das Profil keine Trassenführung im Grundriss enthält oder die Trasse länger als 250 m ist, behält das Rohrsegment das kurze Passstück, das frühere Versionen gezeichnet haben. DWSIM 3D zeichnet das Rohrsegment auf dieselbe Weise, und sein Fenster kann ein verlegtes Rohrsegment nicht in der Größe ändern, weil seine Größe aus dem Profil stammt.

|  |  |
|:---|:---|
| **Datei** | **Inhalt** |
| **`name.sc`** | Der SolidCraft-Entwurf: ein Körper pro Element und pro Leitung, mit den Betriebsdaten jedes Körpers und, bei einer Leitung, der Zusammensetzung ihres Stroms in Mol-% (die zehn größten Komponenten ab 0.1 %, der Rest als sonstige Komponenten aufsummiert). |
| **`name.step`** | Die Geometrie, für andere CAD-Programme. |
| **`name.png`** | Ein Bild des Modells aus der isometrischen Ansicht. |
| **`name - render.png`** | Das fotorealistische Bild, wenn es angefordert wurde. |
| **`name - line list.csv`** | Die Leitungen mit ihrer Größe, Phase, ihren Enden, Betriebsdaten und ihrer Zusammensetzung, im regionalen Format des Rechners. |
| **`name - material take-off.csv`** | Die Rohrlängen und Formstücke nach Größe und der Stahl der Rohrbrücke nach ihrem Normprofil. |
| **`name - 3D viewer.html`** | Das Modell in einer Webseite, die sich in jedem Browser öffnet: Sie können es umkreisen, auf ein Element oder eine Leitung zeigen, um ihre Daten zu lesen, und beobachten, wie die Strömung entlang der Leitungen läuft. Es benötigt kein SolidCraft. |
| **`name - general arrangement.pdf`** | Die Zeichnung der Gesamtanordnung: der Grundriss sowie die Vorder- und die rechte Seitenansicht des Modells auf einem A1-Blatt, mit den Elementbezeichnungen und dem Schriftfeld. SolidCraft zeichnet sie, und eine DXF-Datei davon wird ebenfalls gespeichert, wenn SolidCraft eine schreiben kann. |
| **`name.glb`** | Das Modell als binäres glTF, für Blender, Spiel-Engines und andere 3D-Viewer, wenn es im Dialog gewählt wurde. |
| **`name - clashes.csv`** | Die Stellen, an denen eine Leitung durch ein Element läuft, sich zwei Leitungen treffen oder zwei Elemente überlappen, wenn die Prüfung welche findet. |
| **`name - flow.gif`** | Die Strömungsanimation, wenn sie angefordert wurde. |

Die Optionen des Dialogs:

- **Beschriftungen über den Elementen** (*Labels over the items*): die Bezeichnung und die wichtigsten Betriebsdaten jedes Elements, über ihm.

- **Strömungsanimation** (*Flow animation*): Bänder, die an den Leitungen entlanggleiten, schneller dort, wo die Geschwindigkeit höher ist. Spielen Sie in SolidCraft die Bewegungsstudie namens Flow ab.

- **Isolierung** (*Insulation*): ein Mantel an den Leitungen, die heiß oder kalt laufen.

- **Bühnen und Leitern** (*Platforms and ladders*): an den Behältern und Kolonnen, die sie benötigen.

- **Instrumente** (*Instruments*): ein Messumformer dort, wo jeder Regler seine Messung abnimmt, eine lokale Anzeige für jedes Messgerät und Regelventile an den Ventilen, die ein Regler bewegt.

- **Wiedergabe des letzten dynamischen Laufs** (*Replay of the last dynamic run*): Die überwachten Größen des letzten dynamischen Laufs bewegen Marker an Anzeigen im Modell (ein Füllstand steigt und fällt an der Vorderseite seines Behälters). Spielen Sie die Bewegungsstudie namens Dynamic Replay ab; ein GIF wird ebenfalls gespeichert. Die Daten eines Laufs bleiben im Speicher, führen Sie also den Zeitplan aus, bevor Sie exportieren.

- **Zeichnung der Gesamtanordnung:** der Aufstellungsplan sowie die Vorder- und die rechte Seitenansicht auf einem A1-Blatt, die SolidCraft aus dem Modell zeichnet, bevor die Beschriftungen und die Strömungsmarkierungen hinzukommen. Die Kennzeichen der Elemente stehen im Aufstellungsplan unter den Elementen und in der Ansicht unter der Geländelinie. Das Schriftfeld übernimmt Projektnummer, Revision, Status, Personen und Eigentümer aus den Zeichnungseinstellungen, und das Logo, wenn es ein Bild ist. Wenn ein Objekt des Geländes mehr als 15 m von der Anlage entfernt liegt, lässt die Zeichnung es weg, damit eine weit entfernte Straße oder ein weit entferntes Gebäude die Anlage auf dem Blatt nicht verkleinert. Der Export dauert dadurch etwa 40 s länger.

- **glTF-Modell (.glb, groß)** (*glTF model (.glb, large)*): das Modell als binäres glTF. SolidCraft vernetzt die gekrümmten Flächen fein, sodass die Datei bei einer kleinen Anlage etwa 100 MB groß wird, und die Option ist aus, solange Sie sie nicht einschalten.

- **Gelände des 3D-Fensters (Gebäude, Mauern, Straßen und Befestigungen):** Das Gelände, das Sie in DWSIM 3D um die Anlage herum aufgebaut haben, geht als einfache Volumenkörper in einer Komponente namens Site in das Modell ein. Jedes Gebäude und jede große Versorgungseinrichtung wird zu einem Block mit ihrer Grundfläche und Höhe, jede Mauer zu einem Band mit ihrer Breite, jede Straße und jeder Fußweg zu einer Platte unter der Geländelinie und jede befestigte Fläche zu einer dünnen Platte. Bäume, Fahrzeuge und die kleinen Objekte bleiben außerhalb des Modells. Wenn die Simulation kein Gelände hat, ist das Modell dasselbe wie zuvor.

- **Top of the pipe rack** und **Smallest gap between items:** in den Längeneinheiten des Fließbildes.

Zwei Prüfungen laufen während des Exports und melden ihre Ergebnisse in den Meldungen des Fließbilds. Die Kollisionsprüfung findet Leitungen, die durch Elemente verlaufen, Leitungen, die aufeinandertreffen, und Elemente, die sich überlappen. Wenn die Simulation ein Gelände hat, findet sie außerdem Elemente, die auf einer Straße oder einem Fußweg stehen, Elemente, die gegen ein Gebäude oder eine Mauer stoßen, und Leitungen, die durch ein Gebäude oder eine Mauer verlaufen; die Leitungen queren die Straßen oberirdisch, deshalb werden sie dort nicht gemeldet. Das hydraulische Screening der Leitungen schätzt den Druckverlust entlang jeder verlegten Leitung ab (Darcy-Weisbach mit dem Reibungsbeiwert nach Churchill, Bögen als äquivalente Längen, die statische Höhe, eine Zweiphasenleitung als homogen betrachtet) und nennt die Leitungen, bei denen er ins Gewicht fällt: Die Simulation gibt jedem Strom nur einen Druck, daher sind das die Leitungen, die eine eigene hydraulische Berechnung brauchen.




![Das 3D-Modell des Biodiesel-Beispiels in SolidCraft, mit Beschriftungen über den Elementen und der Rohrbrücke.](images/screens_cad/model_snapshot.png)

*Das 3D-Modell des Biodiesel-Beispiels in SolidCraft, mit Beschriftungen über den Elementen und der Rohrbrücke.*



#### Elemente in SolidCraft verschieben

Elemente lassen sich in SolidCraft verschieben und drehen. Der nächste Export liest aus dem zuletzt gespeicherten Entwurf, wohin jedes Element gegangen ist, und behält diese Positionen mit der Simulation (speichern Sie die Simulation, um sie zu behalten), sodass ein neuer Export nie eine von Hand erstellte Anordnung verliert. Nur Vierteldrehungen um die Senkrechte bleiben erhalten; eine Neigung wird verworfen, und beides wird gemeldet. 3D-Anlagenanordnung zurücksetzen (*Reset 3D Plant Layout*) vergisst die Positionen, sodass das nächste Modell wieder der Zeichnung des Fließbildes folgt; der letzte Entwurf wird als `name - before layout reset.sc` beiseitegelegt.

#### Die Daten aktualisieren

Daten des 3D-Anlagenmodells aktualisieren (*Update 3D Plant Model Data*) sendet die Betriebsdaten des gelösten Fließbildes an das Modell, ohne es neu zu erstellen: an das SolidCraft-Fenster, wenn das Modell dort geöffnet ist, sonst in den gespeicherten Entwurf. Die Beschriftungen über den Elementen und entlang der Leitungen zeigen die neuen Temperaturen und Drücke, und die Rohrleitungsliste und der Materialauszug werden neu geschrieben. Wenn das Modell mit einer DWSIM-Version vor 11.0 exportiert wurde, behalten seine Beschriftungen die Werte des Exports, bis das Modell erneut exportiert wird. Wenn der aktuelle Durchfluss eine andere Größe für eine Leitung verlangt, behält die Leitung die Größe, mit der sie gezeichnet wurde, ihre Beschriftung zeigt diese Größe, die neue geht in ihre Eigenschaft Size for the current flow, und eine Meldung listet die Leitungen auf, die einen neuen Export benötigen, um neu gezeichnet zu werden.

#### Das fotorealistische Bild

Wenn *Render a photorealistic picture* angehakt ist, rendert SolidCraft das Modell per Path Tracing auf der Grafikkarte, unter einem Himmel, der es beleuchtet und den die Metalle spiegeln. Der Dialog legt das Bild fest:

- **Resolution:** eine der Voreinstellungen oder eine als Breite x Höhe eingegebene Größe, von 320 x 200 bis 7680 x 4320 Pixel.

- **Samples pro Pixel** (*Samples per pixel*): Mehr Samples ergeben weniger Rauschen und dauern länger. 64 ist der Standardwert von SolidCraft; 16 ergibt einen Entwurf und 4096 ein endgültiges Bild.

- **Ansicht** (*View*): vier isometrische Ansichten (vorn rechts, vorn links, hinten links, hinten rechts), die Vorder- und die Seitenansicht und der Grundriss.

Der Dialog schätzt die Renderzeit für die gewählte Größe und die gewählten Samples: etwa 25 s zum Laden der Szene und 0.03 s pro Million Pixel-Samples auf einer aktuellen Grafikkarte, sodass ein Full-HD-Bild mit 256 Samples weniger als eine Minute dauert und ein 4K-Bild mit 4096 Samples etwa 17 Minuten. Die Schätzung wird ab 10 Minuten orange; eine langsamere Karte benötigt länger. *Preview the view* rendert die gewählte Ansicht aus dem zuletzt gespeicherten 3D-Modell, mit 800 x 500 und 16 Samples, in etwa einer halben Minute und öffnet das Bild.




![Der Dialog des 3D-Anlagenmodells.](images/screens_cad/dialog_plant_model.png)

*Der Dialog des 3D-Anlagenmodells.*






![Das fotorealistische Bild des Biodiesel-Beispiels, isometrische Ansicht von vorn rechts.](images/screens_cad/model_render.png)

*Das fotorealistische Bild des Biodiesel-Beispiels, isometrische Ansicht von vorn rechts.*



