# Zeichnungen mit CADCraft

#### Zeichnungsnormen und das Schriftfeld

Jede Zeichnung hat ein Blatt mit einem Rand, Bezugszonen, einer Revisionstabelle und einem Schriftfeld in einer von drei Normen:

- **ISO:** Blätter der A-Reihe mit dem Rand nach ISO 5457 und dem Schriftfeld nach ISO 7200.

- **ASME:** ANSI-Blätter in Zoll nach ASME Y14.1, mit Genehmigungen und einem Revisionsblock.

- **Petrobras:** Blätter der A-Reihe mit der Legende von N-381 und dem Dokumentcode von N-1710.

Die Zeichnungen sind in osifont beschriftet, der freien ISO-3098-Schrift für CAD. Wo sie nicht installiert ist, beschriftet CADCraft sie mit seiner eigenen Schrift, und DWSIM speichert die Schriftdatei zum Installieren im Ausgabeordner. Das Schriftfeld übernimmt die Felder des Dialogs:

|  |  |
|:---|:---|
| **Feld** | **Im Schriftfeld** |
| **Unternehmen (*Company*)** | Der rechtliche Eigentümer (Auftraggeber). |
| **Projektnummer (*Project number*)** | Wird jeder Dokumentnummer vorangestellt: P-1234-PFD-001. |
| **Revision und Beschreibung der Revision (*Revision and its description*)** | Das Feld für die Revision und die erste Zeile der Revisionstabelle. |
| **Status** | Vorläufig, zur Prüfung, zur Genehmigung, genehmigt, zur Ausführung, Ausführungsstand oder ein beliebiger Text. |
| **Erstellt, geprüft und genehmigt von (*Prepared, checked and approved by*)** | Die Personen; ein leeres Feld Erstellt von (*Prepared by*) übernimmt den Autor der Simulation. |
| **Abteilung und Bereich (*Department and area*)** | Dort, wo die Norm die Felder hat. |
| **Logo** | Eine DXF- oder DWG-Zeichnung oder ein PNG-, JPEG- oder BMP-Bild, skaliert in das Feld neben dem Eigentümer (ISO, ASME) oder in das Markenfeld (Petrobras). Ein Bild geht auch in das Schriftfeld der Zeichnung der Gesamtanordnung des 3D-Modells. |

Jede Zeichnung wird als DXF-Datei gespeichert; die DWG-, die PDF- und die PNG-Datei daneben lassen sich jeweils weglassen. Die Zeichenwerkzeuge teilen sich diese Auswahl, die in den Einstellungen gespeichert wird.




![Ein ISO-Schriftfeld, aus dem Dialog ausgefüllt, mit einem Logo.](images/screens_cad/title_block.png)

*Ein ISO-Schriftfeld, aus dem Dialog ausgefüllt, mit einem Logo.*



#### Verfahrensfließbild

Jede Grundoperation wird als ihr Ausrüstungssymbol dort gezeichnet, wo ihr Symbol im Fließbild liegt, und jeder Strom entlang einer Trasse aus waagerechten und senkrechten Abschnitten, die zu den Elementen und zu den anderen Leitungen einen Abstand hält (der Leitungsabstand des Dialogs, in mm auf dem Blatt). Die Ströme sind nummeriert, und eine Stromtabelle gibt die Bedingungen, Durchflüsse und Komponentenströme jedes Stroms in den Einheiten des Fließbildes an.




![Das Verfahrensfließbild des Biodiesel-Beispiels.](images/screens_cad/pfd.png)

*Das Verfahrensfließbild des Biodiesel-Beispiels.*



#### Rohrleitungs- und Instrumentenfließbild

Das P&ID ergänzt, was das PFD weglässt: Leitungsnummern der Form Größe, Medium, Nummer und Isolierung (2″-P-14-H), die Stutzen der Apparate, die Regelkreise mit ihren Messumformern, Reglern und Regelventilen, die Vor-Ort-Anzeigen, die Sicherheitsventile und die Versorgungsanschlüsse. Ein Legendenblatt zeigt die Symbole, die das Diagramm verwendet; es wird als eigenes PDF und PNG gespeichert, `name - PID legend`.




![Das P&amp;ID des Biodiesel-Beispiels.](images/screens_cad/pid.png)

*Das P&amp;ID des Biodiesel-Beispiels.*



#### Apparatezeichnungen

Für jeden Behälter, jede Kolonne, jeden Tank, jeden Wärmeübertrager, jede Pumpe und jeden Verdichter wird aus der Geometrie des 3D-Modells eine Anordnungszeichnung erstellt: eine Vorderansicht und eine Draufsicht in einem Standardmaßstab, die Hauptabmessungen, die Stutzen mit den Bezeichnungen N1, N2 usw. samt Stutzenliste, die Daten des Apparats aus der Simulation und seine vorläufigen Auslegungsbedingungen. Dabei liegt der Auslegungsdruck 10 % über dem Betriebsdruck (mindestens 1 bar), die Auslegungstemperatur 25 °C darüber, der Werkstoff richtet sich nach der Temperatur und die Flanschklasse nach den Druck-Temperatur-Zuordnungen der ASME B16.5.




![Die Anordnungszeichnung eines Gas-Flüssigkeits-Abscheiders.](images/screens_cad/ga_separator.png)

*Die Anordnungszeichnung eines Gas-Flüssigkeits-Abscheiders.*



#### Rohrleitungsisometrien

Für jede Leitung des 3D-Modells wird eine Isometrie erstellt: ihr Verlauf von Stutzen zu Stutzen oder bis zur Anlagengrenze in isometrischer Projektion und nicht maßstäblich, mit den Bögen, Flanschen und Schweißnähten (Werkstatt und Baustelle), den Rohrschüssen von bis zu 12 m, der wahren Länge jedes Abschnitts, den Höhen, den Koordinaten der Enden, der Strömungsrichtung und einem Nordpfeil. Neben der Zeichnung stehen die Leitungsdaten (Betriebs- und vorläufige Auslegungsbedingungen, Werkstoff, Flanschklasse, Geschwindigkeit, Druckverlust) und die Stückliste.




![Die Isometrie der Biodiesel-Produktleitung.](images/screens_cad/isometric.png)

*Die Isometrie der Biodiesel-Produktleitung.*



#### Datenblätter

Es gibt ein Datenblatt für jeden Apparat (seine Betriebsbedingungen Strom für Strom, Prozessdaten, vorläufige Auslegungsbedingungen und Werkstoffe, Hauptabmessungen und Stutzen), für jeden Regelkreis (Messumformer, Regler und Regelventil, mit dem Durchflusskoeffizienten des Ventils) und für jede Vor-Ort-Anzeige, in metrischen technischen Einheiten.




![Das Datenblatt einer Pumpe.](images/screens_cad/datasheet_pump.png)

*Das Datenblatt einer Pumpe.*



#### Aufstellungsplan

Der Aufstellungsplan zeigt jeden Apparat in der Draufsicht an dem Ort, an dem ihn das 3D-Modell platziert, mit seinem Kennzeichen und seinen Koordinaten, den Rohrbrücken mit ihren Feldern, der Zufahrtsstraße rund um die Anlage und der Anlagengrenze, einem Koordinatenraster, den Gesamtabmessungen, einem Nordpfeil und der Aufstellungsliste der Apparate, in einem Standardmaßstab.




![Der Aufstellungsplan des Biodiesel-Beispiels.](images/screens_cad/plot_plan.png)

*Der Aufstellungsplan des Biodiesel-Beispiels.*



#### Auswahl der Zeichnungen

Die Apparatezeichnungen, die Isometrien und die Datenblätter führen ihre Apparate, Leitungen oder Blätter im Dialog auf. Die Elemente, die auf dem Fließbild ausgewählt sind, sind angehakt, oder alle, wenn nichts ausgewählt ist. Wenn Sie also zwei Apparate auswählen und **Gerätezeichnungen exportieren** (*Export Equipment Drawings*) öffnen, werden diese beiden gezeichnet. Ein teilweiser Export ersetzt nur die Blätter der gewählten Apparate.




![Zwei Elemente der Liste sind angehakt, nämlich die auf dem Fließbild ausgewählten.](images/screens_cad/dialog_items.png)

*Zwei Elemente der Liste sind angehakt, nämlich die auf dem Fließbild ausgewählten.*



#### Die Isometrien, der Aufstellungsplan und das 3D-Modell

Die Isometrien und der Aufstellungsplan platzieren die Apparate dort, wo das 3D-Modell sie hat, und zwar nach den Orten, die mit der Simulation gespeichert sind. Wenn der Entwurf in SolidCraft gespeichert wurde, nachdem DWSIM ihn zuletzt gelesen hat, können sich Apparate dort seitdem verschoben haben. Der Dialog weist dann in Orange darauf hin und bietet an, zuerst die Orte einzulesen. Dafür wird SolidCraft benötigt, und es dauert einige Sekunden. Auch der Export des 3D-Modells liest sie ein.

#### Alle Zeichnungen exportieren und der Zeichnungssatz

**Alle Zeichnungen exportieren** (*Export All Drawings*) erstellt die sechs Arten von Zeichnungen in einem Durchlauf in einem Ordner. Wenn eine Art nicht erstellt werden kann (ein Fließbild ohne Leitungen hat keine Isometrien), wird das gemeldet, und die anderen werden weiter erstellt. Wenn *Zeichnungssatz* (*Drawing set*) angehakt ist, werden die PDFs zu einer Datei zusammengefasst, `name - drawing set.pdf`, die mit einer Zeichnungsliste beginnt (jede Zeichnung, der Apparat oder die Leitung, die sie zeigt, die Seite, auf der sie beginnt, und ihre Datei) und für jede Zeichnungsart und jedes Blatt ein Lesezeichen hat. Der Zeichnungssatz benötigt die PDF-Dateien.




![Alle Zeichnungen exportieren über einen früheren Export, wobei das 3D-Modell in SolidCraft gespeichert wurde, seit DWSIM es zuletzt gelesen hat.](images/screens_cad/dialog_all.png)

*Alle Zeichnungen exportieren über einen früheren Export, wobei das 3D-Modell in SolidCraft gespeichert wurde, seit DWSIM es zuletzt gelesen hat.*






![Die erste Seite der Zeichnungsliste des Biodiesel-Beispiels.](images/screens_cad/drawing_list.png)

*Die erste Seite der Zeichnungsliste des Biodiesel-Beispiels.*



