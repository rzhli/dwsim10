# Änderungsmanagement

#### Überblick {#überblick-75}

Eine Anlage verändert sich nach ihren Gefahrenstudien: Ein Sollwert steigt, ein Alarm wird verschoben, ein Ventil wird ersetzt, eine Komponente kommt hinzu. OSHA 29 CFR 1910.119(l) \[1\] und die CCPS-Richtlinien \[2, 3\] verlangen vom Unternehmen, jede Änderung zu prüfen, bevor sie in Betrieb geht, und die Bediener zu schulen und die Anlage vor der Inbetriebnahme zu prüfen (die Sicherheitsüberprüfung vor der Inbetriebnahme nach 1910.119(i)). Damit die Prüfung möglich ist, muss bekannt sein, was die Änderung berührt.

Das Änderungsmanagement (*Management of Change*, MOC) von DWSIM vergleicht das geöffnete Fließbild, also die Anlage nach der Änderung, mit der Anlage davor. Es misst jede Betriebsbedingung an ihren Grenzen und ermittelt, was die Änderung in der HAZOP-Studie (Abschnitt [§](254-hazop-studie.md#sec:hazop)), der PrHA, der LOPA-Studie (Abschnitt [§](255-lopa-studie.md#sec:lopa)) und der Bedienerschulung erreicht. Es berechnet die betroffenen Ursachen noch einmal an der neuen Anlage, und es führt die Aufzeichnung der Änderung bis zu ihrem Abschluss. Alles, was der KI-Assistent vorschlägt, wartet auf das Team.

Das Änderungsmanagement gehört zu DWSIM Patreon, Stufe 2 (Premium), in der klassischen Oberfläche und in der plattformübergreifenden Oberfläche. Sobald das Abonnement aktiv ist, enthält das Menü **Prozesssicherheit** (*Process Safety*) den Eintrag **Änderungsmanagement** (*Management of Change*). Das Fenster hat in der Reihenfolge der Arbeit die Registerkarten **Basisstände** (*Baselines*), **Änderungen** (*Changes*), **Vergleich** (*Comparison*), **Auswirkung** (*Impact*), **Neuquantifizierung** (*Requantification*), **Dokumente** (*Documents*) und **Aufzeichnung** (*Record*), und oben die Schaltflächen **Neue Änderung** (*New change*), **Löschen** (*Delete*), **Speichern** (*Save*) und **Bericht exportieren...** (*Export report...*). Die Schaltfläche **Hinweise** (*Hints*), neben ihnen, blendet das Hinweisfeld rechts von den Registerkarten ein und aus. Das Fenster öffnet sich auf der Registerkarte Basisstände, solange das Fließbild keine Änderung enthält, und auf der Registerkarte Änderungen, sobald es eine enthält. Die graue Zeile am unteren Rand des Fensters sagt, wie weit die gewählte Änderung ist: ob sie verglichen wurde, wie viele Zeilen der Auswirkung und wie viele Dokumente noch ausstehen und welche Punkte der Aufzeichnung noch offen sind. Die Beschriftungen des Fensters sind auf Englisch, und jede Änderung hat ihre eigene Sprache (Englisch oder Portugiesisch) für den Bericht und für die Antworten von DWSIM. Die Änderungen und die Basisstände werden in der Simulationsdatei gespeichert.

#### Basisstände

Ein Basisstand ist eine Kopie des Fließbildes, die in der Simulationsdatei gespeichert wird: die Objekte und ihre Verbindungen, die Komponenten, die Stoffdatenpakete, die Reaktionen sowie die Verriegelungen und Szenarien der Bedienerschulung. Die Studien gehören nicht dazu, weil die Zahlen in den Studien schon die Anlage vor der Änderung beschreiben. Das Team legt auf der Registerkarte Basisstände (*Baselines*) einen Basisstand an, wenn das Fließbild die Anlage ist, die es untersucht hat, und hakt die Studien an, für deren Anlage der Basisstand gilt. Im Beispiel dieses Abschnitts, der zweistufigen Trennanlage aus den Abschnitten zu HAZOP und LOPA, enthält der Basisstand 31 Objekte in 137 kB. Wenn eine Änderung abgeschlossen wird, wird ein neuer Basisstand der Anlage nach der Änderung zum neuesten.

#### Änderungen und die Anlage davor

**Neue Änderung** (*New change*) nummeriert die Änderung (MOC-001, MOC-002, ...) und vergleicht sie mit dem neuesten Basisstand. Die Registerkarte Änderungen (*Changes*) enthält den Titel, die Beschreibung, wer die Änderung beantragt, ihre Art (dauerhaft, befristet, Notfall oder Ersatz gleicher Art), das Datum, bis zu dem eine befristete Änderung wieder entfällt, den Status (Entwurf, Vorprüfung, Prüfung, genehmigt, umgesetzt, abgeschlossen) und die Sprache. Statt eines Basisstands kann die Anlage vor der Änderung auch eine andere Simulationsdatei sein, die DWSIM als XML liest, ohne sie zu öffnen. Das geöffnete Fließbild ist immer die Anlage nach der Änderung.



<a id="fig:moc_changes"></a>
![Die Registerkarte Änderungen mit der Änderung des Beispiels, MOC-001, auf Englisch und derselben Änderung auf Portugiesisch, MOC-002.](images/screens_moc/moc_01_changes.png)

*Abbildung 1: Die Registerkarte Änderungen mit der Änderung des Beispiels, MOC-001, auf Englisch und derselben Änderung auf Portugiesisch, MOC-002.*



Im Beispiel möchte der Betrieb mehr Gas in die Brenngassammelleitung leiten, und beantragt deshalb, den Sollwert von PIC-200, der den Druck von V-200 regelt, von 8 auf 9 bar anzuheben. Die Änderung hebt außerdem den H-Alarm von PIT-200 von 10.5 auf 11 bar an, damit er im Normalbetrieb nicht ertönt. Der HH-Alarm bei 12 bar und die Abschaltung von V-200 bei hohem Druck bleiben unverändert.

#### Der Vergleich

Die Registerkarte Vergleich (*Comparison*) baut die Objekte der Anlage vor der Änderung aus ihrem XML mit den Typen des geöffneten Fließbildes neu auf, sodass beide Anlagen ihre Werte über dieselben Eigenschaften, Namen und Einheiten lesen. Tabelle [1](#tab:moc_kinds) listet auf, was der Vergleich betrachtet.



<a id="tab:moc_kinds"></a>



| **Art** | **Was verglichen wird** |
|:---|:---|
| Objekte | Hinzugefügte, entfernte und umbenannte Objekte; die Verbindungen nach Objekt-ID |
| Eingaben | Die beschreibbaren Eigenschaften der Grundoperationen und der Zulaufströme; Sollwert, Verstärkungen, Betriebsart und Ausgangsbereich der Regler; Ansprechdruck und Blende der Sicherheitsventile |
| Alarme | Die Alarme H, HH, L und LL der Messgeräte und die Größe, die sie messen |
| Verriegelungen | Die Verriegelungen der Bedienerschulung, Feld für Feld |
| Modelle | Komponenten, Stoffdatenpakete und Reaktionen |
| Betriebsbedingungen | An ihren Grenzen gemessen |

Tabelle 1: Was der Vergleich betrachtet.



Eine Betriebsbedingung zählt, wenn eine Grenze sie überwacht und die Änderung die Grenze überschreitet oder mehr als 25 % des Abstands zu ihr aufbraucht. Die Grenzen sind die Alarme der Messgeräte, der Ansprechdruck eines Sicherheitsventils im Vergleich zum Druck an seinem Eintritt und die Auslegungsgrenzen der HAZOP-Studien im Vergleich zum höchsten Druck und zur höchsten Temperatur der Ströme der Ausrüstung. Die Bedingung vor der Änderung wird an der Grenze davor gemessen und die Bedingung danach an der Grenze danach, sodass eine Absenkung des Ansprechdrucks eines Sicherheitsventils auch dann sichtbar wird, wenn der Druck gleich bleibt. Ein Strom, den keine Grenze überwacht, zählt, wenn sich sein Druck um mehr als 5 %, seine Temperatur um mehr als 10 K, sein Massenstrom um mehr als 10 % oder ein Molenbruch um mehr als 0.02 ändert. Jeder Unterschied ist entweder *über einer Grenze*, verlangt *Aufmerksamkeit* (ein Abstand, der kleiner wurde, eine Schutzmaßnahme, die sich geändert hat) oder hat sich *geändert*. Im Beispiel findet der Vergleich die beiden Änderungen, die beide Aufmerksamkeit verlangen.



<a id="fig:moc_comparison"></a>
![Der Vergleich von MOC-001: der H-Alarm von PIT-200 und der Sollwert von PIC-200.](images/screens_moc/moc_03_comparison.png)

*Abbildung 2: Der Vergleich von MOC-001: der H-Alarm von PIT-200 und der Sollwert von PIC-200.*



#### Was die Änderung erreicht

Die Registerkarte Auswirkung (*Impact*) listet die Teile der Studien, der Bedienerschulung oder einer Vorprüfung auf, die die Änderung erreicht, jeweils mit ihrem Grund. Ein HAZOP-Knoten ist betroffen, wenn sich eines seiner Objekte geändert hat, eine Ursache, wenn sich ihr Objekt oder eine ihrer Schutzmaßnahmen geändert hat, und eine Abweichung, wenn sich eine Bedingung des Knotens in Richtung einer Grenze in ihrer Richtung bewegt hat. Die PrHA listet die Leckagen jeder Leitung oder jedes Ausrüstungsteils auf, dessen Inventar oder Bedingungen sich geändert haben. Die LOPA listet die Szenarien auf, deren Objekte oder Schutzebenen sich geändert haben, und die SIFs, deren Verriegelung, Sensoren oder Stellglieder sich geändert haben. Die Schulung listet die Bediener der geänderten Alarme, Verriegelungen und Regler auf und die OTS-Szenarien, die die geänderten Objekte verwenden. Die Änderung eines Alarms erreicht nur das, was von diesem Alarmniveau abhängt: eine Alarm-Schutzmaßnahme, die das Niveau aufführt, und eine Verriegelung oder eine SIF, die es liest. Wenn das Fließbild keine Studie enthält, tritt eine Vorprüfung am Modell an ihre Stelle, und sie empfiehlt eine HAZOP-Studie, wenn sie etwas Ernstes findet.

Das Team markiert jeden Punkt als erneut validiert oder als nicht zutreffend, mit einer Notiz, und ein neuer Vergleich behält die Antworten. Die Listen **Studie** (*Study*) und **Status** oben zeigen die Zeilen einer Studie oder die noch ausstehenden, und die Schaltflächen neben **Ausgewählte Zeilen markieren** (*Mark the selected lines*) beantworten mehrere gewählte Zeilen auf einmal. Im Beispiel erreicht die Änderung 20 Punkte: Knoten 3 V-200 und sechs seiner Ursachen in jeder HAZOP-Studie, Szenario 6 (PV-200 fällt geschlossen aus) in jeder LOPA-Studie über seine Alarm-Schutzebene PIT-200 und vier Schulungspunkte.



<a id="fig:moc_impact"></a>
![Die Auswirkung von MOC-001.](images/screens_moc/moc_04_impact.png)

*Abbildung 3: Die Auswirkung von MOC-001.*



#### Die Zahlen davor und danach

Die Registerkarte Neuquantifizierung (*Requantification*) führt am geöffneten Fließbild die stationäre Quantifizierung noch einmal aus und, wenn gewünscht, die dynamischen Läufe der betroffenen HAZOP-Ursachen, und sie prüft die Schutzebenen der LOPA-Szenarien, die ihnen folgen, noch einmal. Sie arbeitet mit Kopien der Studien, sodass die Studien die vom Team genehmigten Zahlen behalten, und das sind die Zahlen vor der Änderung. Eine HAZOP-Studie startet ihre dynamischen Läufe von einem gespeicherten Zustand, was die Änderung rückgängig machen würde. Die Läufe starten deshalb von einer temporären Kopie des Zustands, auf die die Felder gelegt werden, die die Änderung geändert hat, und DWSIM entfernt die Kopie nach den Läufen. Tabelle [2](#tab:moc_example) gibt die Zahlen des Beispiels für die Ursache an, bei der PV-200 geschlossen ausfällt.



<a id="tab:moc_example"></a>



| **Zahl**                                   | **Vorher** | **Nachher** |
|:-------------------------------------------|:-----------|:------------|
| Erster Alarm (H von PIT-200)               | 02:15      | 02:25       |
| Grenze (HH und die Abschaltung bei 12 bar) | 03:00      | 02:55       |
| Prozesssicherheitszeit                     | 00:45      | 00:30       |
| Abschaltung von V-200 bei hohem Druck      | 03:05      | 03:00       |

Tabelle 2: PV-200 fällt geschlossen aus, vor und nach MOC-001 (dynamischer Lauf, Fehler bei 01:00).



Bei V-200 mit 9 bar kommt der H-Alarm später und die Grenze früher, sodass der Bediener 30 s statt 45 s hat. Die Abschaltung greift weiterhin ein, bevor die HH-Grenze überschritten wird, sodass die Prüfung der SIF in der LOPA-Studie weiterhin bestanden wird. Eine Grenze, die später kommt, wird als geändert gelesen und nicht als besser, weil die Änderung möglicherweise den Alarm oder die Abschaltung verschoben hat, die die Grenze festlegen.



<a id="fig:moc_before_after"></a>
![Die Registerkarte Neuquantifizierung von MOC-001: 12 Ursachen, 8 dynamische Läufe und 2 LOPA-Szenarien.](images/screens_moc/moc_05_before_after.png)

*Abbildung 4: Die Registerkarte Neuquantifizierung von MOC-001: 12 Ursachen, 8 dynamische Läufe und 2 LOPA-Szenarien.*



#### Die Dokumente

Die Registerkarte Dokumente (*Documents*) listet die Dokumente auf, die das Team wegen der Änderung überarbeiten soll, jeweils mit ihrem Grund. DWSIM erstellt die Liste aus drei Quellen:

- **Die Unterschiede:** Wenn ein Objekt hinzugefügt, entfernt oder anders verbunden wird, enthält die Liste das Verfahrensfließbild, das R&I-Fließbild, die Leitungs-, Ausrüstungs- oder Messstellenliste, die Isometrien, den Aufstellungsplan oder die Konfiguration des Leitsystems sowie das Datenblatt eines neuen Ausrüstungsteils. Ein geänderter Alarm verlangt die Alarm- und Sollwertliste, eine geänderte Verriegelung die Ursache-Wirkungs-Matrix, der Ansprechdruck oder die Blende eines Sicherheitsventils die Berechnungen und Datenblätter der Entlastungseinrichtungen, eine Strombedingung die Wärme- und Stoffbilanz und eine Eingabe eines Ausrüstungsteils sein Datenblatt.

- **Die Studien:** der Bericht jeder HAZOP-, PrHA- und LOPA-Studie mit Punkten auf der Registerkarte Auswirkung und das Schulungsmaterial für die Bediener, wenn die Änderung Schulungsszenarien erreicht.

- **Die Vorprüfung:** die Dokumente jeder Frage des Fragebogens, die mit Ja beantwortet wurde, etwa die Sicherheitsdatenblätter für eine neue Komponente, die Sicherheitsanforderungsspezifikation für eine SIF und die Verfahrensanweisungen.

In jeder Zeile trägt das Team die Nummer des Dokuments, die Revision, die die Änderung enthält, den Verantwortlichen und eine Notiz ein und setzt den Status auf Ausstehend, Überarbeitet oder Nicht zutreffend. **Überarbeitet** (*Revised*), **Nicht zutreffend** (*Not applicable*) und **Ausstehend** (*Pending*) markieren alle gewählten Zeilen, und die Liste **Status** filtert die Tabelle. **Dokument hinzufügen** (*Add document*) fügt ein Dokument hinzu, das nur das Team kennt, und **Dokument entfernen** (*Remove document*) nimmt es wieder heraus. Wenn eine Zeile, die DWSIM aufgeführt hat, keine Revision braucht, markieren Sie sie mit einer Notiz als Nicht zutreffend. Die Liste folgt der Änderung, solange sie offen ist: Wenn das Team erneut vergleicht oder die Vorprüfung beantwortet, behalten die Zeilen ihre Antworten, neue Zeilen kommen hinzu und eine Zeile, deren Grund entfallen ist, verschwindet. Sobald die Änderung abgeschlossen ist, bleibt die Liste so, wie sie war.

**Entwürfe schreiben...** (*Write drafts...*) schreibt aus dem geöffneten Fließbild die Dokumente, die DWSIM erzeugen kann, in einen Ordner, den Sie wählen. Wenn mehr als eine Zeile gewählt ist, schreibt es diese Zeilen, andernfalls schreibt es jede Zeile, die es kann. Die Spalte Entwurf sagt, was DWSIM für jede Zeile schreiben kann, und, sobald es sie geschrieben hat, die Dateien und das Datum. Die Entwürfe sind:

- das Verfahrensfließbild mit der Stromtabelle, das R&I-Fließbild mit markierten geänderten und hinzugefügten Objekten, das Datenblatt eines Ausrüstungsteils, der Aufstellungsplan und die Rohrleitungsisometrien, alle von CADCraft gezeichnet (wenn CADCraft nicht installiert ist, ist das Verfahrensfließbild das Bild des Fließbildes mit markierter Änderung);

- die Wärme- und Stoffbilanz des Berichtsgenerators, als PDF und Excel;

- die Ausrüstungsliste, die Messstellenliste, die Alarm- und Sollwertliste und die Ursache-Wirkungs-Matrix, als Excel-Arbeitsmappen, die aus dem Modell geschrieben werden und in denen die Zeilen der von der Änderung berührten Objekte ausgefüllt sind und sagen, was sich geändert hat;

- die Leitungsliste als CSV-Datei;

- die Entwurfsfassung der Sicherheitsanforderungsspezifikation jeder SIF der LOPA-Studie, als Excel-Arbeitsmappe;

- der Bericht jeder HAZOP- und LOPA-Studie und die Inventar-Arbeitsmappe einer PrHA.

DWSIM hat keinen Generator für die Konfiguration des Leitsystems, die Berechnungen der Entlastungseinrichtungen, die Sicherheitsdatenblätter, das Schulungsmaterial, die Verfahrensanweisungen und den Notfallplan oder für die Dokumente, die das Team hinzugefügt hat. Ein Entwurf ist der Ausgangspunkt der Revision, deshalb bleibt der Status der Zeile beim Team.



<a id="fig:moc_documents"></a>
![Die Registerkarte Dokumente von MOC-001: acht Dokumente von DWSIM und eines, das das Team hinzugefügt hat.](images/screens_moc/moc_07_documents.png)

*Abbildung 5: Die Registerkarte Dokumente von MOC-001: acht Dokumente von DWSIM und eines, das das Team hinzugefügt hat.*



#### Die Aufzeichnung und der Abschluss

Die Registerkarte Aufzeichnung (*Record*) enthält die Vorprüfung (zwölf Fragen, die DWSIM, wo es möglich ist, aus dem Vergleich und der Auswirkung beantwortet und die das Team beantwortet oder ändert), die Maßnahmen, die Genehmigungen und die Sicherheitsüberprüfung vor der Inbetriebnahme (acht Punkte). Eine Zeile über diesen Teilen listet auf, was noch zwischen der Änderung und ihrem Abschluss steht, einschließlich der Dokumente, die noch ausstehen. **Die Änderung abschließen...** (*Close the change...*) schließt sie ab, wobei die Punkte, die noch offen waren, in die Abschlussnotiz geschrieben werden. Jede HAZOP-, PrHA- und LOPA-Studie, die die Änderung erreicht hat, erhält eine Revision mit der Nummer der Änderung und ihren Punkten, die die Berichte dieser Studien zeigen. Ein neuer Basisstand der Anlage nach der Änderung wird zum neuesten.



<a id="fig:moc_record"></a>
![Die Vorprüfung von MOC-001 mit den Antworten von DWSIM und des Teams.](images/screens_moc/moc_06_record.png)

*Abbildung 6: Die Vorprüfung von MOC-001 mit den Antworten von DWSIM und des Teams.*



Die Vorprüfung und die Sicherheitsüberprüfung vor der Inbetriebnahme stellen die Fragen eines Fragebogens, und die Zeile über der Vorprüfungstabelle nennt ihn. Ein Unternehmen, das einen eigenen Fragebogen zum Änderungsmanagement hat, kann ihn anstelle des Fragebogens von DWSIM laden. **Fragebogen exportieren...** (*Export questionnaire...*) schreibt den aktuellen Fragebogen in eine JSON-Datei, die der Ausgangspunkt für den eigenen Fragebogen des Unternehmens ist, und **Fragebogen importieren...** lädt eine Datei. Die Datei enthält ein Feld `Name`, eine Liste `Screening` und eine Liste `Pssr`. Jede Frage hat einen `Key`, ihren `Text` auf Englisch und ihren `TextPt` auf Portugiesisch, eine `Rule` und eine Liste `Documents`. Die Regel ist der Schlüssel der DWSIM-Frage, deren automatische Antwort die Frage übernimmt (`chemistry`, `limits`, `safeguards`, `equipment`, `studies`, `sif`, `training`, `documents`, `temporary`, `people` oder `newstudy` in der Vorprüfung); wenn sie leer ist, antwortet nur das Team. Die Liste `Documents` enthält, was auf die Registerkarte Dokumente kommt, wenn die Antwort Ja ist: eine Art, die DWSIM kennt (`pfd`, `pid`, `balance`, `equipment`, `lines`, `instruments`, `alarms`, `cause-effect`, `control`, `relief`, `layout`, `isometrics`, `sds`, `srs`, `training`, `procedures`, `emergency`) oder der Name eines Dokuments des Unternehmens. Die aktuelle Änderung übernimmt den importierten Fragebogen, solange sie offen ist, und ebenso die neuen Änderungen des Fließbildes; die Antworten auf die Fragen, die ihren Schlüssel behalten, bleiben erhalten. Jede Änderung behält ihre eigene Kopie, sodass ein später geladener Fragebogen nicht die Aufzeichnung einer abgeschlossenen Änderung überschreibt. **Den von DWSIM verwenden** (*Use DWSIM’s*) kehrt zum Fragebogen von DWSIM zurück.

#### Markierungen, Bericht und der KI-Assistent

**Im Fließbild und in 3D markieren** (*Mark on the flowsheet and in 3D*) legt einen Schein um die geänderten (orange) und die hinzugefügten (grün) Objekte des Fließbildes und hebt sie im 3D-Fenster hervor und beschriftet sie. **Bericht exportieren...** (*Export report...*), oben im Fenster, schreibt den Bericht als Word- und PDF-Datei, die Arbeitsmappe und das R&I-Fließbild mit der markierten Änderung. Der Bericht hat einen Abschnitt mit den Dokumenten und nennt den Fragebogen der Vorprüfung. Im R&I-Fließbild haben die markierten Leitungen, Ausrüstungsteile und Messgeräte die Farbe ihrer Markierung. Das Hinweisfeld listet die Befunde der Prüfungen von DWSIM zur Änderung auf: einen fehlenden Vergleich, eine Bedingung über einer Grenze, ein Sicherheitsventil oder eine Verriegelung mit ausstehenden Punkten, verschlechterte Zahlen ohne Maßnahme, ein gestiegenes SIL-Ziel, eine befristete Änderung nach ihrem Datum, ausstehende Schulung nach der Genehmigung der Änderung, ausstehende Dokumente nach der Umsetzung der Änderung und eine Änderung im Betrieb ohne ihre Sicherheitsüberprüfung vor der Inbetriebnahme. Der KI-Assistent liest die Änderung über seine Werkzeuge, schreibt Hinweise und kann einen Vorschlag hinterlassen (eine Beschreibung, Antworten der Vorprüfung und Maßnahmen), der nur dann in die Änderung eingeht, wenn das Team ihn annimmt. Nur das Team genehmigt, setzt um oder schließt eine Änderung ab, beantwortet die Punkte der Auswirkung, markiert die Dokumente und zeichnet die Genehmigungen ab. **Dokumentformular...** (*Document form...*) wählt das Formular des Berichts, Petrobras N-381 oder ISO 7200, und füllt seine Felder aus (Abschnitt [Dokumentformulare](247-zeichnungen-mit-cadcraft.md#sec:document_forms)).

Die Änderungen gehen auch in den Simulationsbericht ein. Wenn das Fließbild eine Änderung enthält und das Abonnement Premium ist, bietet das Fenster Bericht (*Report*) im Menü Ergebnisse den Abschnitt **Änderungsmanagement** (*Management of Change*) an, in dem Sie die Änderungen ankreuzen, die der Bericht enthält. Der Abschnitt wird mit den anderen Abschnitten des Berichts geschrieben, als PDF, Word, Excel oder HTML.

#### Einschränkungen

- Der Vergleich liest, was das Fließbild enthält. Eine Änderung außerhalb des Modells, etwa ein neues Verfahren, ein neuer Werkstoff oder eine Änderung der Besetzung, braucht die Antworten des Teams in der Vorprüfung.

- Das stationäre Modell übernimmt die Bedingungen des geöffneten Fließbildes unverändert. Wenn die Änderung den Betriebspunkt verschiebt, muss das Fließbild vor dem Vergleich am neuen Punkt gelöst werden.

- Die Neuquantifizierung berechnet die Ursachen, die die Änderung erreicht. Eine Ursache, auf die die Änderung über einen anderen Pfad wirkt, den die Verknüpfungen der Studie nicht zeigen, braucht die Prüfung durch das Team oder eine Neuquantifizierung der gesamten Studie im HAZOP-Fenster.

- DWSIM speichert Namen und Daten als Genehmigungen; es hat keine Benutzer, Unterschriften oder Benachrichtigungen. Ein Unternehmen, das sie braucht, führt die Änderung zusätzlich in seinem Workflow-System und hängt den Bericht an.

#### Literatur

OSHA 29 CFR 1910.119, Process Safety Management of Highly Hazardous Chemicals, paragraphs (i) Pre-startup safety review and (l) Management of change, U.S. Department of Labor.

Center for Chemical Process Safety, Guidelines for the Management of Change for Process Safety, Wiley/AIChE, Hoboken, 2008.

Center for Chemical Process Safety, Guidelines for Risk Based Process Safety, Wiley/AIChE, Hoboken, 2007.

