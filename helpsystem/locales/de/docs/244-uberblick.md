# Überblick

Das Menü CAD (*CAD Tools*) des Fließbildfensters macht aus einer gelösten Simulation die Unterlagen eines Anlagenentwurfs: ein 3D-Modell der Anlage, das in SolidCraft erstellt wird, und die Zeichnungen des Prozesses und seiner Ausrüstung, die in CADCraft gezeichnet werden. Die Zeichnungen sind das Verfahrensfließbild (PFD), das Rohrleitungs- und Instrumentenfließbild (P&ID), eine Zeichnung der Gesamtanordnung jedes Ausrüstungsteils, eine Isometrie jeder Leitung, die Datenblätter und der Aufstellungsplan. Das Menü und seine Dialoge sind in der klassischen und in der plattformübergreifenden Oberfläche gleich.

SolidCraft und CADCraft sind eigene Programme, die Sie getrennt installieren; CADCraft gibt es außerdem in der Suite ArtCraft, neben SolidCraft. DWSIM steuert ihre Kommandozeilenprogramme `solidcraft-cli` und `cadcraft-cli` an und bindet nichts von ihnen ein, sodass ein Werkzeug nur dort läuft, wo sein Programm installiert ist. DWSIM sucht jedes Programm zuerst in dem Ordner, den Sie in einem Dialog des Menüs CAD gewählt haben, dann in dem Ordner, den die Umgebungsvariable `SOLIDCRAFT_HOME` oder `CADCRAFT_HOME` nennt, dann in den üblichen Installationsordnern und im `PATH`.

|  |  |
|:---|:---|
| **Menüeintrag** | **Funktion** |
| **3D-Anlagenmodell exportieren (*Export 3D Plant Model*)** | Erstellt das 3D-Modell des Fließbildes und speichert es als SolidCraft-Entwurf, als STEP-Datei, als Bilder, als Rohrleitungsliste, als Materialauszug und als Webviewer. |
| **Daten des 3D-Anlagenmodells aktualisieren (*Update 3D Plant Model Data*)** | Sendet die Betriebsdaten des gelösten Fließbildes an das 3D-Modell, ohne es neu zu erstellen. |
| **3D-Anlagenanordnung zurücksetzen (*Reset 3D Plant Layout*)** | Vergisst die Positionen der in SolidCraft verschobenen Elemente, sodass das nächste Modell wieder der Zeichnung des Fließbildes folgt. |
| **Verfahrensfließbild exportieren (*Export Process Flow Diagram*)** | Das PFD mit seiner Stromtabelle. |
| **P&ID exportieren (*Export P&ID*)** | Das P&ID mit Leitungsnummern, Regelkreisen, Anzeigen, Sicherheitsventilen und einem Legendenblatt. |
| **Gerätezeichnungen exportieren (*Export Equipment Drawings*)** | Eine Zeichnung der Gesamtanordnung jedes Behälters, jeder Kolonne, jedes Tanks, jedes Wärmeübertragers, jeder Pumpe und jedes Verdichters. |
| **Rohrleitungsisometrien exportieren (*Export Piping Isometrics*)** | Eine Isometrie jeder Leitung des 3D-Modells, mit ihren Leitungsdaten und ihrer Stückliste. |
| **Datenblätter exportieren (*Export Data Sheets*)** | Ein Datenblatt für jedes Ausrüstungsteil, jeden Regelkreis und jede lokale Anzeige. |
| **Aufstellungsplan exportieren (*Export Plot Plan*)** | Der Aufstellungsplan des 3D-Modells mit den Koordinaten der Ausrüstung. |
| **Alle Zeichnungen exportieren (*Export All Drawings*)** | Alle obigen Zeichnungen in einem Durchlauf, zu einem Zeichnungssatz in einer PDF-Datei zusammengefasst. |

#### Der Dialog eines Werkzeugs

Jeder Eintrag des Menüs öffnet einen Dialog, bevor er läuft. Welche Gruppen der Dialog zeigt, hängt vom Werkzeug ab:

- **Programm** (*Program*): der Ordner von SolidCraft oder CADCraft, den DWSIM gefunden hat, und die Version seines Kommandozeilenprogramms. Durchsuchen... (*Browse*) wählt einen anderen Ordner. Eine Version, die älter ist als die, mit denen die Exporte erstellt wurden (SolidCraft 0.30, CADCraft 0.17), wird orange angezeigt: Das Werkzeug läuft weiterhin, aber Teile des Exports können fehlschlagen.

- **Ausgabe** (*Output*): der Ausgabeordner oder die DXF-Datei einer Zeichnung mit einem Blatt, und ob das Ergebnis geöffnet werden soll, wenn das Werkzeug fertig ist. Die Auswahl wird mit der Simulation gespeichert, relativ zu deren Ordner, wenn sie darin liegt, sodass der nächste Export derselben Simulation an denselben Ort geht.

- **Drawing and Title block:** der Zeichnungsstandard, die gespeicherten Dateien und die Felder des Schriftfeldes, die weiter unten bei den Zeichnungen beschrieben werden.

- **Zu zeichnende Elemente** (*Items to draw*): bei den Werkzeugen, die ein Blatt pro Element oder Leitung zeichnen, die Liste, aus der Sie wählen.

- **3D-Modell** (*3D model*): bei den Isometrien und dem Aufstellungsplan, ob sich das 3D-Modell in SolidCraft geändert hat, seit DWSIM es zuletzt gelesen hat.

- **Standardwerte** (*Defaults*): setzt die Optionen des Dialogs und seine Ausgabe auf die Standardwerte zurück.




![Der Dialog des Verfahrensfließbildes mit ausgefülltem Schriftfeld.](images/screens_cad/dialog_pfd.png)

*Der Dialog des Verfahrensfließbildes mit ausgefülltem Schriftfeld.*



#### Dateien aus einem früheren Export

Wenn ein Export die Dateien eines früheren Exports ersetzen würde, listet der erste Klick auf Exportieren (*Export*) sie auf und macht aus der Schaltfläche Ersetzen (*Replace*); der zweite Klick führt das Werkzeug aus. Eine Zeichnung, die in CADCraft oder in einem anderen CAD-Programm bearbeitet wurde, verliert diese Änderungen, wenn sie ersetzt wird, deshalb bietet der Dialog an, die alten Dateien zu behalten: Haken Sie *Keep the old files* an, dann werden sie mit Datum und Uhrzeit in einen Ordner namens Superseded neben den neuen verschoben. Das 3D-Modell ist von dieser Prüfung ausgenommen, weil ein erneuter Export die Art ist, es zu aktualisieren, und die in SolidCraft verschobenen Elemente erhalten bleiben.

#### Fortschritt und Abbruch

Ein Werkzeug läuft im Hintergrund, sodass DWSIM frei bleibt, während SolidCraft oder CADCraft arbeitet. Ein kleines Fenster zeigt den Schritt, an dem das Werkzeug gerade ist (bei den Werkzeugen, die viele Blätter zeichnen, welches Blatt von wie vielen), und die bisher benötigte Zeit. Abbrechen (*Cancel*) schließt SolidCraft oder CADCraft sofort und beendet das Werkzeug; was fertig war, bleibt im Ausgabeordner. Wenn das Werkzeug fertig ist, sagt das Fenster, was geschehen ist, und kann den Ausgabeordner öffnen, und die Meldungen des Fließbildes listen die gespeicherten Dateien und alles Ausgelassene auf. Wenn Sie das Fenster schließen, läuft das Werkzeug weiter.




![Das Fortschrittsfenster während eines Renderns.](images/screens_cad/progress.png)

*Das Fortschrittsfenster während eines Renderns.*



