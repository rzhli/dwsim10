# LOPA-Studie

#### Überblick {#überblick-74}

Eine Schutzschichtenanalyse (LOPA) nimmt die Szenarien einer Gefahrenstudie mit den schlimmsten Folgen und hinterlegt sie mit Zahlen. Für jedes Szenario geht sie von der Häufigkeit des auslösenden Ereignisses aus, multipliziert sie mit den ermöglichenden Bedingungen und den bedingten Modifikatoren und danach mit der Wahrscheinlichkeit des Versagens bei Anforderung (PFD) jeder unabhängigen Schutzschicht. Das Ergebnis ist die geminderte Häufigkeit, die die Studie mit der tolerierbaren Häufigkeit des Schweregrads der Folge vergleicht. Wenn die geminderte Häufigkeit über der tolerierbaren liegt, ergibt die Lücke die Risikominderung, die eine sicherheitstechnische Funktion (SIF) erbringen muss, und damit ihr Sicherheitsintegritäts- niveau (SIL). Die Methode ist in den CCPS-Büchern zur LOPA \[1, 2, 3\] beschrieben, und IEC 61511-1 \[4\] legt die Anforderungen an die SIFs fest.

Die LOPA-Studie von DWSIM folgt einer HAZOP-Studie desselben Fließbilds (Abschnitt [§](254-hazop-studie.md#sec:hazop)). Sie übernimmt ihre Szenarien aus den akzeptierten Ursachen der HAZOP-Studie und ihre Kandidaten für Schichten aus deren Schutzmaßnahmen, und sie entnimmt ihre Zahlen einem Katalog, in dem jeder Eintrag seine Quelle trägt. Bevor die Studie eine Schicht anrechnet, prüft DWSIM die Schicht gegen das Fließbild und gegen die dynamischen Läufe der HAZOP-Studie. Was der KI-Assistent vorschlägt, wartet auf das Team.

Die LOPA-Studie gehört zu DWSIM Patreon, Stufe 2 (Premium), in der klassischen Oberfläche und in der plattformübergreifenden Oberfläche. Sobald das Abonnement aktiv ist, enthält das Menü **Prozesssicherheit** (*Process Safety*) den Eintrag **LOPA-Studie** (*LOPA Study*). Das Fenster hat die Registerkarten **Studie**, **Kriterium**, **Katalog**, **Szenarien** und **Ergebnisse** in der Reihenfolge der Arbeit sowie oben die Schaltflächen **Neue Studie**, **Löschen**, **Speichern** und **Export report...**. Die Schaltfläche **Hinweise** daneben zeigt und verbirgt das Hinweisfeld rechts neben den Registerkarten. Die graue Zeile am unteren Rand des Fensters zeigt, wo die Studie steht: die Szenarien, die Szenarien ohne die Häufigkeit ihres auslösenden Ereignisses und die Gefährdungsereignisse über dem Kriterium. Die Beschriftungen des Fensters sind in beiden Sprachen auf Englisch. Die Studien werden in der Simulationsdatei gespeichert, sodass sie mit dem Fließbild wandern.

#### Die Studie

**Neue Studie** (*New study*) startet eine Studie, die der ersten HAZOP-Studie des Fließbilds folgt. Die neue Studie übernimmt die Sprache dieser HAZOP-Studie und die Stufen ihrer Risikomatrix. Wenn das Fließbild mehr als eine HAZOP-Studie hat, wählt die Liste **HAZOP-Studie** in der Registerkarte Studie diejenige aus, der gefolgt wird, und die Zeile darunter fasst diese Studie zusammen. Sobald die LOPA-Studie Szenarien hat, behält sie ihre HAZOP-Studie, sodass das Team eine neue Studie startet, um einer anderen zu folgen. Die Registerkarte Studie enthält außerdem den Namen, die Anlage, den Umfang, die Beschreibung, das Team und die Sitzungen.



<a id="fig:lopa_study"></a>
![Die Registerkarte Studie der Beispielstudie, die der HAZOP-Studie “Unit 100 HAZOP” folgt.](images/screens_lopa/lopa_01_study.png)

*Abbildung 1: Die Registerkarte Studie der Beispielstudie, die der HAZOP-Studie “Unit 100 HAZOP” folgt.*



#### Das Kriterium

Die Registerkarte **Kriterium** (*Criterion*) gibt die tolerierbare Häufigkeit jeder Schweregradstufe und die höchste Häufigkeit jeder Wahrscheinlichkeitsstufe an. Die Stufen sind die der Risikomatrix der HAZOP-Studie. Wenn die Matrix die Zahlen nicht angibt, schlägt DWSIM $10^{-2}$ pro Jahr für den niedrigsten Schweregrad und jeweils ein Zehntel für jede höhere Stufe vor sowie 1 pro Jahr für die höchste Wahrscheinlichkeit und jeweils ein Zehntel für jede niedrigere Stufe. Tabelle [1](#tab:lopa_criterion) gibt die Standardwerte für die Vorlage nach IEC 61882 der HAZOP-Studie an. Ein Unternehmen schreibt sein eigenes Risikokriterium in die Zellen.



<a id="tab:lopa_criterion"></a>



| **Schweregrad** | **Tolerierbare Häufigkeit** | **Wahrscheinlichkeit** | **Höchste Häufigkeit** |
|:---|:---|:---|:---|
| 1 Vernachlässigbar | $10^{-2}$ | A Sehr selten | $10^{-4}$ |
| 2 Gering | $10^{-3}$ | B Unwahrscheinlich | $10^{-3}$ |
| 3 Mäßig | $10^{-4}$ | C Möglich | $10^{-2}$ |
| 4 Erheblich | $10^{-5}$ | D Wahrscheinlich | $10^{-1}$ |
| 5 Katastrophal | $10^{-6}$ | E Häufig | 1 |

Tabelle 1: Das Standardkriterium für die Vorlage nach IEC 61882, pro Jahr.



Die tolerierbaren Häufigkeiten entscheiden, ob ein Gefährdungsereignis das Kriterium erfüllt. Die höchsten Häufigkeiten der Wahrscheinlichkeitsstufen machen aus der geminderten Häufigkeit eines Szenarios eine Wahrscheinlichkeitsstufe, die die Studie dem HAZOP-Arbeitsblatt vorschlagen kann. Unter den Tabellen legt das Team den Schweregrad fest, ab dem die Szenarien in die LOPA gehen. Standardmäßig ist es die zweithöchste Stufe, sodass die Szenarien der beiden höchsten Stufen in die LOPA gehen. Wenn die Option **The scenarios of the same hazardous event add up against its tolerable frequency** eingeschaltet ist, addieren die Szenarien, die zum selben Gefährdungs- ereignis führen, ihre Häufigkeiten, und die Summe muss die niedrigste tolerierbare Häufigkeit unter ihnen erfüllen.



<a id="fig:lopa_criterion"></a>
![Die Registerkarte Kriterium mit den Stufen der Vorlage nach IEC 61882.](images/screens_lopa/lopa_07_criterion.png)

*Abbildung 2: Die Registerkarte Kriterium mit den Stufen der Vorlage nach IEC 61882.*



#### Der Katalog

Die Registerkarte **Katalog** (*Catalog*) zeigt den Katalog, der der Studie ihre Zahlen liefert. DWSIM liefert den Katalog “Open sources (DWSIM)” mit 18 auslösenden Ereignissen und 16 Schutzschichten aus. Seine Werte stammen aus Dokumenten, die jeder kostenlos lesen kann, und jeder Wert trägt seine Quelle: Die meisten stammen aus der LOPA-Richtlinie EGPC-PSM-GL-015 \[5\], die die Tabellen des CCPS \[2\] wiedergibt, und die anderen aus der kostenlosen Ausgabe des Kenexis SIS Engineering Handbook \[6\]. Jedes auslösende Ereignis listet die Fehlfunktionen des HAZOP-Modells auf, die es auslösen, und jede Schutzschicht gibt die Art der Schutzmaßnahme an, die sie standardmäßig übernimmt. Zu den Einträgen gehören das Versagen eines BPCS-Regelkreises (einschließlich seines Transmitters und Regelventils) mit 0.1 pro Jahr, das Versagen einer Pumpe, eines Verdichters, Ventilators oder Gebläses, der Verlust eines Hilfsmediums und der Stromausfall mit 0.1 pro Jahr, das Versagen des Bedieners bei einer Routineaufgabe mit 0.01 pro Gelegenheit, die Reaktion des Bedieners auf einen Alarm mit 10 min oder mehr bei einer PFD von 0.1, ein federbelastetes Sicherheitsventil mit 0.01 und eine SIF mit SIL 1, 2 und 3 mit 0.1, 0.01 und 0.001.

Der Katalog von DWSIM bleibt unverändert. Das Team kopiert ihn, um die Zahlen des Unternehmens einzutragen, exportiert einen Katalog als JSON-Datei, die andere importieren, und legt einen Katalog in der Studie ab, wie es dies mit den Vorlagen der HAZOP-Studie tut.



<a id="fig:lopa_catalog"></a>
![Die Registerkarte Katalog mit dem Katalog von DWSIM für auslösende Ereignisse und Schutzschichten.](images/screens_lopa/lopa_08_catalog.png)

*Abbildung 3: Die Registerkarte Katalog mit dem Katalog von DWSIM für auslösende Ereignisse und Schutzschichten.*



#### Szenarien

**Szenarien aus der HAZOP-Studie übernehmen** (*Take the scenarios from the HAZOP study*) in der Registerkarte Szenarien übernimmt jede akzeptierte Ursache, deren Schweregrad vor den Empfehlungen auf dem Niveau des Kriteriums oder darüber liegt. Die Ursachen, die das Team nicht eingestuft hat, bleiben draußen, bis das Team sie einstuft, und dieselbe Schaltfläche übernimmt sie später, ohne die vorhandenen Szenarien anzutasten. Wenn die Ursache eine Fehlfunktion des Modells ist, gibt DWSIM dem Szenario sein auslösendes Ereignis aus dem Katalog: Ein Regelventil, das ausfällt, oder ein Sensor eines Regelkreises, der falsch misst, erhält das Versagen des BPCS-Regelkreises, eine Pumpe oder ein Verdichter, die stehen bleiben, erhalten das Versagen einer Pumpe oder eines Verdichters, und der Verlust eines Hilfsmediums oder der Energieversorgung erhält einen eigenen Eintrag. Bei den Ursachen, die das Team geschrieben hat, wählt das Team einen Eintrag des Katalogs oder schreibt seine eigene Häufigkeit. Ein Bedienfehler tritt einmal bei so vielen Aufgaben auf, deshalb ist sein Eintrag eine Wahrscheinlichkeit pro Anforderung, und die Häufigkeit ist diese Wahrscheinlichkeit mal die Anforderungen pro Jahr.

Jedes Szenario hat seine Beschreibung (den Knoten, die Abweichung und die Ursache), die Folge, das Gefährdungsereignis, den Schweregrad, das auslösende Ereignis in den Worten des Katalogs und des Teams, die Häufigkeit, die Anforderungen pro Jahr, die Quelle der Häufigkeit und die Notizen. Es behält außerdem einen Fingerabdruck seiner Ursache: den Text, die Folgen, den Schweregrad, die Fehlfunktion und das Objekt. Wenn das Team die Ursache in der HAZOP-Studie ändert, zeigt das Szenario “In der HAZOP geändert”, und wenn die Ursache die HAZOP-Studie verlässt oder unter das Kriterium fällt, zeigt es “Nicht in der HAZOP”. **Die Änderung aus der HAZOP übernehmen** bringt den neuen Text, die neue Folge und den neuen Schweregrad in das Szenario und behält sein auslösendes Ereignis und seine Faktoren.

Die Registerkarte Szenarien zeigt oben die Liste der Szenarien und darunter die Teile des ausgewählten Szenarios in vier Unterregisterkarten: **Szenario** (seine Felder und der Vorschlag des Assistenten), **Faktoren**, **Schutzschichten** und **PrHA-Hypothesen**. Jeder Teil passt auf einen Laptop-Bildschirm, sodass die Liste und der Teil, an dem das Team arbeitet, gemeinsam sichtbar bleiben.



<a id="fig:lopa_scenarios"></a>
![Die sechs Szenarien der Beispielstudie, mit ausgewähltem Szenario des geschlossen ausfallenden PV-200.](images/screens_lopa/lopa_02_scenarios.png)

*Abbildung 4: Die sechs Szenarien der Beispielstudie, mit ausgewähltem Szenario des geschlossen ausfallenden PV-200.*



Auch die PrHA des Fließbilds kann Szenarien liefern. **Die PrHA einlesen** listet ihre Zeilen auf, und **Die ausgewählten Zeilen als Szenarien hinzufügen** macht aus jeder ausgewählten Zeile ein Szenario, mit der Leckhäufigkeit als auslösendem Ereignis und der Zündung des Lecks als Faktor. Das Team gibt den Schweregrad an, weil die PrHA mit ihrer eigenen 5x4-Matrix einstuft.

#### Ermöglichende Bedingungen und bedingte Modifikatoren

Jedes Szenario hat eine Liste von Faktoren, jeder mit einer Art (ermöglichend, Zündung, Anwesenheit, Tödlichkeit oder andere), einem Text, einer Wahrscheinlichkeit und einer Quelle \[3\]. Eine ermöglichende Bedingung ist ein Zustand, in dem die Anlage sein muss, damit das auslösende Ereignis zur Gefahr führt, und ein bedingter Modifikator ist die Wahrscheinlichkeit, dass die Gefahr jemanden schädigt: Die Freisetzung zündet, eine Person ist im Bereich oder die Exposition ist tödlich. Die Häufigkeit vor den Schichten ist das auslösende Ereignis mal alle Faktoren.

Wenn die PrHA eingelesen wurde, bietet die Studie die Zündung der Lecks der Objekte des Szenarios als Faktoren an. Für jedes Leck gibt es zwei davon: die Gesamtzündung, sofort und verzögert, die bei der Standardeinstellung der PrHA für die verzögerte Zündung 1 beträgt (Methode B des Purple Book \[7\], bei der jede Wolke, die nicht sofort zündet, später zündet), und die sofortige Zündung allein.



<a id="fig:lopa_factors"></a>
![Das Szenario des nach der Instandhaltung offen gebliebenen Ablasses von V-100, mit seinem auslösenden Ereignis pro Anforderung und seinen drei Faktoren.](images/screens_lopa/lopa_04_factors.png)

*Abbildung 5: Das Szenario des nach der Instandhaltung offen gebliebenen Ablasses von V-100, mit seinem auslösenden Ereignis pro Anforderung und seinen drei Faktoren.*



#### Schutzschichten und die Prüfungen von DWSIM

Die Kandidaten für Schichten eines Szenarios sind die Schutzmaßnahmen seiner Ursache, und jede nimmt den Katalogeintrag ihrer Art: Ein Alarm nimmt die Reaktion des Bedieners auf einen Alarm, ein Regler den BPCS-Regelkreis, eine Verriegelung die BPCS-Verriegelung und ein Sicherheitsventil das federbelastete Sicherheitsventil. Das Team fügt Schichten hinzu, ändert ihren Katalogeintrag oder ihre PFD und rechnet jede an oder lässt sie weg. Wenn eine Verriegelung eine SIF ist, gibt ihr das Team einen der SIF-Einträge des Katalogs, und die Studie behandelt sie als SIF.

DWSIM prüft jede Schicht, bevor die Studie sie anrechnet, und die Spalte Prüfung gibt an, ob die Schicht bestanden hat, abgelehnt wurde oder nicht geprüft wurde, mit der Begründung in der Spalte Warum.

Unabhängigkeit vom auslösenden Ereignis:  
Eine Schicht darf das ausfallende Objekt oder einen Teil des Regelkreises dieses Objekts nicht brauchen, weil das Versagen des BPCS-Regelkreises im Katalog den Transmitter, den Regler und das Ventil des Regelkreises abdeckt.

Unabhängigkeit von den anderen Schichten:  
Wenn zwei Schichten einen Sensor oder ein Stellglied teilen, zählen sie einmal. DWSIM behält eine davon in dieser Reihenfolge: Entlastungseinrichtung, SIF, BPCS-Abschaltung, Alarm, Rückschlagventil, Regler.

Das BPCS:  
Nach IEC 61511-1:2016, Abschnitt 9.3.4 \[4\], rechnet ein Szenario höchstens eine BPCS-Schicht an, wenn das BPCS das auslösende Ereignis ist, und zwei, wenn es das nicht ist. Die Alarme mit Reaktion des Bedieners und die Abschaltungen, die keine SIFs sind, zählen als BPCS-Schichten.

Verfahren und manuelle Isolierung:  
Ein Verfahren ist für sich genommen keine Schutzschicht \[1\]. Eine manuelle Isolierung braucht einen Alarm, der den Bediener auffordert, und wenn das Szenario einen hat, ist die manuelle Isolierung die Reaktion auf diesen Alarm und zählt mit ihm einmal.

Der dynamische Lauf:  
Wenn die HAZOP-Studie die Ursache im dynamischen Modell ausgeführt hat, muss ein Alarm dem Bediener die Reaktionszeit der HAZOP-Studie (standardmäßig 10 min) vor der Grenze lassen, einschließlich des Wegs des Feldbedieners zum Ventil, und eine Abschaltung muss im Lauf eintreten.

Das Sicherheitsventil:  
Die installierte Öffnung des PSV muss die API-520-Fläche \[8\] der Abblaselast abdecken, die das stationäre Modell der HAZOP-Studie für die Ursache berechnet hat.

DWSIM nimmt einer abgelehnten Schicht die Anrechnung. Das Team kann sie dennoch anrechnen, sobald es seine Begründung schreibt, und die nächste Prüfung behält diese Entscheidung.



<a id="fig:lopa_layers"></a>
![Die Schutzschichten des Szenarios des geschlossen ausfallenden PV-200: DWSIM lehnte den Alarm PIT-200, der seinen Transmitter mit der Abschaltung teilt, und die manuelle Isolierung ab, und die Abschaltung bestand.](images/screens_lopa/lopa_03_layers.png)

*Abbildung 6: Die Schutzschichten des Szenarios des geschlossen ausfallenden PV-200: DWSIM lehnte den Alarm PIT-200, der seinen Transmitter mit der Abschaltung teilt, und die manuelle Isolierung ab, und die Abschaltung bestand.*



#### Ergebnisse und SIL-Ziele

**Berechnen** (*Compute*) in der Registerkarte Ergebnisse multipliziert die Häufigkeit jedes Szenarios vor den Schichten mit der PFD jeder angerechneten Schicht, was die geminderte Häufigkeit des Szenarios und seine Wahrscheinlichkeitsstufe ergibt. Die Szenarien eines Gefährdungsereignisses werden addiert, und das Verhältnis der Summe zur niedrigsten tolerierbaren Häufigkeit unter ihnen sagt, ob das Ereignis innerhalb des Kriteriums liegt. Die Häufigkeit ohne die SIFs zählt nur die angerechneten Schichten, die keine SIFs sind, und die Risikominderung, die eine SIF erbringen muss, ist diese Häufigkeit geteilt durch die tolerierbare Häufigkeit. Ihr Band gibt das SIL-Ziel des Ereignisses an (Tabelle [2](#tab:lopa_sil)), und das Fenster schreibt für jedes Ereignis über dem Kriterium eine Empfehlung.



<a id="tab:lopa_sil"></a>



| **Risikominderung für eine SIF** | **Ziel-SIL** |
|:---|:---|
| Bis 10 | Eine SIF ist nicht nötig; wenn das Ereignis über dem Kriterium liegt, kann eine andere Schicht die Lücke schließen |
| Über 10, bis 100 | SIL 1 |
| Über 100, bis 1000 | SIL 2 |
| Über 1000, bis 10000 | SIL 3 |
| Über 10000 | Jenseits von SIL 3: Die Auslegung ändern |

Tabelle 2: Das SIL-Ziel aus der Risikominderung, die eine SIF erbringen muss (IEC 61511-1, Betriebsart mit niedriger Anforderungsrate).





<a id="fig:lopa_results"></a>
![Die Registerkarte Ergebnisse der Beispielstudie: die Gefährdungsereignisse, die Szenarien und die SIFs.](images/screens_lopa/lopa_05_results.png)

*Abbildung 7: Die Registerkarte Ergebnisse der Beispielstudie: die Gefährdungsereignisse, die Szenarien und die SIFs.*



#### Sicherheitstechnische Funktionen

Jede angerechnete Schicht, deren Katalogeintrag eine SIF ist, gehört zur SIF mit ihrem Namen, und das SIL-Ziel einer SIF ist das höchste Ziel unter den Ereignissen, die sie schützt. Das SIF-Raster gibt das SIL an, das die Schichten anrechnen, das Ziel und den Status (ausreichend, auf ein höheres SIL anheben oder die Auslegung ändern). DWSIM entwirft die Sicherheitsanforderungsspezifikation (SRS) jeder SIF: Die Sensoren, die Logik, die Stellglieder und der sichere Zustand stammen aus der gleichnamigen Verriegelung im Bedienertrainingssimulator (*Operator Training Simulator*), und die Zeit der Abschaltung nach dem Fehler stammt aus den dynamischen Läufen der HAZOP-Studie. Das Team schreibt den sicheren Zustand, die Prozesssicherheitszeit, die geforderte Reaktionszeit und das Intervall der Wiederholungsprüfung, für das DWSIM 12 Monate vorschlägt. Der Entwurf ist ein Anfang, den das Team vervollständigt und gegen Abschnitt 10 von IEC 61511-1 \[4\] prüft.

#### Vorschläge an die HAZOP-Studie

**Die Ergebnisse der HAZOP-Studie vorschlagen** (*Propose the results to the HAZOP study*) sendet für jedes vollständige Szenario, das aus einer Ursache stammt, die Einstufung nach den Schichten (den Schweregrad und die Wahrscheinlichkeitsstufe der geminderten Häufigkeit) und die Empfehlung seines Ereignisses als Vorschlag mit der Kennzeichnung LOPA an diese Ursache. Das Team übernimmt oder lehnt ihn im HAZOP-Arbeitsblatt ab. Die LOPA ist nicht der KI-Assistent, deshalb zählen diese Vorschläge nicht zu den von der KI unterstützten Elementen.

#### Hinweise

Das Feld **Hinweise** (*Hints*) rechts neben den Registerkarten listet die Prüfungen von DWSIM zur Studie neben den Hinweisen des KI-Assistenten auf. Die Schaltfläche **Hinweise** oben zeigt, wie viele Hinweise offen sind, und blendet das Feld ein und aus. Jeder Hinweis hat eine Glühbirne: orange für eine Warnung der Prüfungen von DWSIM, gelb für eine Information und blau für einen Hinweis des Assistenten. Wenn das Team einen Hinweis auswählt, zeigt das Feld unter der Liste seinen ganzen Text, und die Schaltflächen **Übernehmen**, **Zurückstellen**, **Das Szenario anzeigen** und **Den Assistenten um eine Prüfung bitten** beantworten ihn. Die Prüfungen von DWSIM laufen bei jedem Öffnen einer Registerkarte. Sie finden die Szenarien, denen eine Zahl fehlt, die Szenarien, deren Ursache sich in der HAZOP-Studie geändert hat oder sie verlassen hat, die eigenen Häufigkeiten des Teams für ein auslösendes Ereignis, Faktoren, die die Häufigkeit zusammen um mehr als das 100-Fache senken, abgelehnte Schichten, die das Team anrechnet, Gefährdungsereignisse über dem Kriterium und SIFs jenseits von SIL 3, unter ihrem Ziel, ohne Prozesssicherheitszeit oder mit einer Reaktion, die langsamer als die Hälfte davon ist.



<a id="fig:lopa_hints"></a>
![Das Feld Hinweise der Beispielstudie neben der Registerkarte Ergebnisse, mit den fünf Befunden der Prüfungen von DWSIM.](images/screens_lopa/lopa_06_hints.png)

*Abbildung 8: Das Feld Hinweise der Beispielstudie neben der Registerkarte Ergebnisse, mit den fünf Befunden der Prüfungen von DWSIM.*



#### Berichte

**Bericht exportieren** (*Export report*) schreibt in einen Ordner den Bericht in Word und in PDF, die Excel-Arbeitsmappe mit den Blättern Studie, Szenarien, Schichten, Ereignisse, SIF und Katalog und das R&I-Fließbild, das CADCraft mit den markierten Sensoren und Stellgliedern jeder SIF zeichnet (vorerst bleiben seine Instrumentenblasen schwarz). Der Bericht enthält die Studie und das Team, das Kriterium, die Ergebnisse nach Ereignis, jedes Szenario mit seinen Faktoren, seinen Schichten, den Prüfungen von DWSIM und dem Verlauf des dynamischen HAZOP-Laufs, der sie prüft, die SIFs mit dem Entwurf ihrer SRS, die Empfehlungen, die noch zu vervollständigenden Szenarien, die von der KI unterstützten Elemente und die Katalogeinträge, die die Studie verwendet, mit ihren Quellen. **Dokumentformular...** (*Document form...*) wählt das Formular des Berichts, Petrobras N-381 oder ISO 7200, und füllt seine Felder aus (Abschnitt [Dokumentformulare](247-zeichnungen-mit-cadcraft.md#sec:document_forms)).

Die LOPA-Studien gehen auch in den Simulationsbericht. Wenn das Fließbild eine LOPA-Studie hat und das Abonnement Premium ist, bietet das Fenster Bericht des Menüs Ergebnisse den Abschnitt **LOPA-Studie** an, in dem Sie die Studien ankreuzen, die der Bericht enthält. Der Abschnitt wird mit den anderen Abschnitten des Berichts geschrieben, als PDF, Word, Excel oder HTML.

#### Der KI-Assistent

Der KI-Assistent von DWSIM hat neun Werkzeuge für die LOPA-Studie. Ihre Namen beginnen mit `dwsim_lopa_` und enden auf inspect, study, import, scenario, results, draft, tips, tip und export. Mit ihnen liest er die Studien und den Katalog, startet eine Studie, übernimmt die Szenarien, liest ein Szenario mit seinen Prüfungen, liest die Ergebnisse, schlägt für ein Szenario ein auslösendes Ereignis, Faktoren, Schichten oder eine Empfehlung vor, schreibt Hinweise und exportiert den Bericht. Alles, was er schreibt, wartet auf das Team: Ein Vorschlag wartet in seinem Szenario mit **Vorschlag übernehmen** und **Vorschlag ablehnen**, und ein Hinweis wartet im Feld Hinweise. **Den Assistenten bitten, dieses Szenario zu prüfen** in der Registerkarte Szenarien sendet das ausgewählte Szenario an den Assistenten.

#### Beispiel: die zweistufige Trennanlage

Die Datei `hazop_two_stage_separation.dwxmz` der Tutorials enthält neben den HAZOP-Studien der zweistufigen Trennanlage eine LOPA-Studie in jeder Sprache (“Unit 100 LOPA” und “LOPA da Unidade 100”). Die Studie übernimmt die 6 Ursachen mit Schweregrad 4 und 5. Zwei Ursachen mit Schweregrad 3 bleiben unter dem Kriterium, und 49 akzeptierte Ursachen bleiben draußen, weil sie noch nicht eingestuft sind. Tabelle [3](#tab:lopa_example) gibt die vier Gefährdungsereignisse an.



<a id="tab:lopa_example"></a>



|  |  |  |  |  |  |
|:---|:---|:---|:---|:---|:---|
| **Gefährdungsereignis** | **Tolerierbar** |  |  |  |  |
| **SIFs** | **Gemindert** |  |  |  |  |
| **minderung** |  |  |  |  |  |
| **SIL** |  |  |  |  |  |
| V-200 Überdruck durch Gasdurchbruch | $10^{-5}$ | $10^{-3}$ | $10^{-3}$ | 100 | SIL 1 |
| V-100 Verlust der Einschließung am Ablass | $10^{-6}$ | $2\times10^{-3}$ | $2\times10^{-3}$ | 2000 | SIL 3 |
| V-100 Überdruck | $10^{-6}$ | $3\times10^{-1}$ | $3\times10^{-3}$ | 300000 | jenseits von SIL 3 |
| V-200 Überdruck | $10^{-5}$ | $3\times10^{-3}$ | $9\times10^{-6}$ | 300 | SIL 2 |

Tabelle 3: Die Gefährdungsereignisse der Beispielstudie, pro Jahr.



V-200 Überdruck durch Gasdurchbruch:  
Wenn LV-100 offen ausfällt, ein BPCS-Regelkreisversagen mit 0.1 pro Jahr, blasen 2.62 t/h Gas in V-200 durch. DWSIM lehnte die manuelle Isolierung von LV-100 ab, weil in diesem Szenario kein Alarm den Bediener auffordert. Das Team fügte ein geplantes PSV-200 hinzu, dimensioniert für den Durchbruch (Öffnung H), mit einer PFD von 0.01, was das Ereignis auf $10^{-3}$ pro Jahr bringt. Das Ereignis braucht dennoch eine SIF mit SIL 1 und einer Risikominderung von 100.

V-100 Verlust der Einschließung am Ablass:  
Der Bediener lässt den Ablass von V-100 nach der Instandhaltung offen, mit einer Wahrscheinlichkeit von 0.01 pro Aufgabe und 4 Aufgaben im Jahr. Die Faktoren sind Instandhaltung bei laufender Anlage (0.5), die sofortige Zündung des kleinen Lecks aus dem Flüssigkeitsraum von V-100, die die PrHA berechnet (0.4), und ein Techniker in der Nähe des Ablasses (0.25). DWSIM lehnte die Checkliste für die Rückkehr aus der Instandhaltung ab, weil sie ein Verfahren ist, sodass das Ereignis auf $2\times10^{-3}$ pro Jahr kommt und SIL 3 braucht. Wenn das auslösende Ereignis ein Bedienfehler ist, kommen die inhärenten Lösungen zuerst: eine Plombe oder ein Schloss am Ablassventil oder ein zweites Absperrventil senken die Häufigkeit des Fehlers selbst.

V-100 Überdruck:  
Drei Szenarien führen dazu: ein Hydratpfropfen in Leitung 3 (die eigenen 0.1 pro Jahr des Teams, zwei Pfropfen in 20 Jahren), das geschlossene Ausfallen von PV-100 und die zu niedrige Messung von PIC-100. Die Hochdruckabschaltung von V-100 (PIT-100 HH, die FV-100 schließt) wird in jedem als SIF mit SIL 2 angerechnet. In den Szenarien von PV-100 und PIC-100 lehnte DWSIM den Alarm PIT-100 ab, weil er PIT-100 mit der Abschaltung teilt. Im Szenario des geschlossen ausfallenden PV-100 bestand die Abschaltung, weil sie im dynamischen Lauf bei 03:45 kommt, mit dem Fehler bei 01:00. Die drei Szenarien summieren sich auf $3\times10^{-3}$ pro Jahr gegenüber $10^{-6}$, der niedrigsten tolerierbaren Häufigkeit der drei. Das Ereignis braucht eine Risikominderung von 300000, jenseits von SIL 3, sodass die Auslegung geändert werden muss. Das stationäre Modell der HAZOP-Studie zeigt, dass V-100 44 bar g erreichen kann gegenüber seinem geschätzten Auslegungsdruck von 31.9 bar g, sodass ein für den blockierten Austritt dimensioniertes Sicherheitsventil (1.13 t/h, Öffnung D) oder ein Auslegungsdruck über 44 bar g das ist, wo das Team zuerst nachsieht.

V-200 Überdruck:  
Wenn PV-200 geschlossen ausfällt, wird das BPCS-Regelkreisversagen mit 0.1 pro Jahr mit der Anwesenheit einer Person im Bereich (0.1, weil die Rundgänge 2.4 h pro Tag dauern) und mit der Zündung der Freisetzung (0.3) multipliziert. Die Hochdruckabschaltung von V-200 (PIT-200 HH, die LV-100 schließt und PIC-200 auf Hand setzt) wird als SIF mit SIL 2 und einer PFD von $3\times10^{-3}$ angerechnet, und DWSIM lehnte den Alarm PIT-200 ab, weil er den Transmitter teilt. Das Ereignis kommt auf $9\times10^{-6}$ pro Jahr, innerhalb von $10^{-5}$, und das angerechnete SIL 2 reicht aus. Der SRS-Entwurf gibt der Abschaltung 02:05 nach dem Fehler, eine Prozesssicherheitszeit von 600 s, eine Reaktionszeit von 60 s und ein Intervall der Wiederholungsprüfung von 12 Monaten.

Insgesamt liegt ein Gefährdungsereignis innerhalb des Kriteriums, und drei liegen darüber. Die Hinweise von DWSIM wiederholen die drei Ereignisse über dem Kriterium, die Abschaltung bei hohem Druck von V-100, die über SIL 3 hinausgehen müsste, und die eigene Häufigkeit des Hydratszenarios des Teams. Der Bericht der Beispielstudie (14 Seiten) wird zusammen mit der Excel-Arbeitsmappe mit den Tutorials veröffentlicht.

#### Einschränkungen

- Die Zahlen des Katalogs sind typische Werte aus offenen Quellen. Ein Unternehmen, das eigene Daten oder ein eigenes Risikokriterium hat, übernimmt sie in eine Kopie des Katalogs und in die Registerkarte Kriterium (*Criterion*).

- DWSIM prüft eine Schutzebene nur dann gegen das Modell, wenn die HAZOP-Studie ihre Ursache berechnet hat: Die Abschaltungen und die Alarme brauchen einen dynamischen Lauf, und die Sicherheitsventile brauchen die stationäre Auslegung der Ursache. Eine Schutzebene, die das Fließbild nicht enthält, etwa ein geplantes Sicherheitsventil, bleibt ungeprüft.

- Für die Faktoren und die PFDs, die das Team einträgt, ist das Team verantwortlich. Eine SIF, die unter dem PFD des Katalogs für ihr SIL angesetzt wird, braucht den SIL-Nachweis ihrer Auslegung.

- Die SRS ist ein Entwurf. Das Team vervollständigt sie und prüft sie vor dem Entwurf der SIF gegen IEC 61511-1.

#### Literatur

Center for Chemical Process Safety, Layer of Protection Analysis: Simplified Process Risk Assessment, AIChE, New York, 2001.

Center for Chemical Process Safety, Guidelines for Initiating Events and Independent Protection Layers in Layer of Protection Analysis, Wiley/AIChE, Hoboken, 2015.

Center for Chemical Process Safety, Guidelines for Enabling Conditions and Conditional Modifiers in Layer of Protection Analysis, Wiley/AIChE, Hoboken, 2013.

IEC 61511-1:2016, Functional safety, Safety instrumented systems for the process industry sector, Part 1: Framework, definitions, system, hardware and application programming requirements, International Electrotechnical Commission, Genf, 2016.

EGPC-PSM-GL-015, Layer of Protection Analysis (LOPA) Guideline, EGPC PSM committee.

Kenexis, SIS Engineering Handbook, kostenlose Ausgabe.

Committee for the Prevention of Disasters, Guidelines for Quantitative Risk Assessment (Purple Book), CPR 18E, Den Haag, 1999.

API Standard 520, Sizing, Selection, and Installation of Pressure-relieving Devices, Part I, Sizing and Selection, 10. Aufl., American Petroleum Institute, Washington, 2020.

