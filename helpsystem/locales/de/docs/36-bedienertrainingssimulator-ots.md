# Bedienertrainingssimulator (OTS)

#### Was der OTS ist

Ein Prozesssimulator beantwortet die Frage *Was würde die Anlage tun?* Ein Bedienertrainingssimulator stellt eine andere Frage: *Was würde der Bediener tun?* Der Bedienertrainingssimulator (Operator Training Simulator, OTS) macht aus einem dynamischen DWSIM-Fließbild einen Trainingsstand. Ein Instruktor lässt die Anlage mit einer gewählten Geschwindigkeit laufen, friert sie ein, während er spricht, löst Störungen aus und bewertet den Auszubildenden. Der Auszubildende bedient die Anlage von einem Leitwartenbild aus, mit Faceplates, Alarmen, Trends und Verriegelungen, und sieht das Fließbild nie. Trainingssimulatoren dieser Art sind in der Prozessindustrie Standard, und die Gründe für ihren Einsatz (sicherere Anfahrvorgänge, weniger Abschaltungen, Bediener, die die abnormale Situation schon gesehen haben, bevor sie eintritt) sind gut dokumentiert .

Der OTS ist Teil von DWSIM Patreon, Stufe 3 (Premium+), und zwar in beiden Oberflächen: in der klassischen Oberfläche unter Windows und in der plattformübergreifenden Oberfläche unter Windows, Linux und macOS. Sobald das Abonnement aktiv ist, erscheint in der Menüleiste ein Menü **Bedienertraining** (*Operator Training*) mit fünf Einträgen: **Instruktorstation** (*Instructor Station*), **Bedienerpanel** (*Operator Panel*), **Bedienerbildschirme** (*Operator Screens*), **Editor für Bedienerbildschirme** (*Operator Screens Designer*) und **Bedienerstation (Remote)** (*Operator Station (Remote)*). Dateien, Szenarien und Bildschirme sind in beiden Oberflächen dieselben, sodass ein Instruktor in der einen Oberfläche einen Fall an einen Auszubildenden in der anderen übergeben kann.

Das System besteht aus sechs Teilen, die alle auf dem dynamischen Fließbild aufbauen, das weiter vorn in diesem Kapitel beschrieben wurde:

- **Die Trainingssitzung**, die die Uhr besitzt: eine getaktete Integration mit einem Geschwindigkeitsfaktor, Einfrieren und Einzelschritt, Momentaufnahmen und Zurückspulen sowie ein Journal von allem, was geschieht.

- **Die Instruktorstation**, das Fenster, in dem der Instruktor die Sitzung steuert: Szenarien, Störungen, Momentaufnahmen, das Journal und die Bewertung.

- **Die Bedienerseite**: ein erzeugtes Bedienerpanel mit je einer Kachel für jeden Regler, jedes Ventil und jedes Anlagenteil sowie gestaltete Bedienerbildschirme, die wie das R&I-Fließbild der Anlage aussehen, beide mit Faceplates, einem Alarmbanner und Trends.

- **Alarme und Verriegelungen**: eine Alarmübersicht mit Quittierung und ein Sicherheitssystem mit Abschaltlogik, Selbsthaltung, Überbrückung, Rücksetzung und First-out.

- **Wege aus der Sitzung heraus**: ein OPC-UA-Server für externe Bedienoberflächen und SPS-Prüfstände sowie entfernte Bedienerstationen, die die Sitzung auf anderen PCs spiegeln.

- **Ein Löser für das Druck-Durchfluss-Netz**, der in jedem Schritt die Durchflüsse durch hintereinandergeschaltete Ventile und um Mischer herum bilanziert.

Szenarien, Bedienerbildschirme und Verriegelungslogik werden in der Fließbilddatei (.dwxmz) gespeichert. Wenn Sie das Fließbild nach der Bearbeitung eines dieser Teile speichern, erhält ein Kollege, der dieselbe Datei öffnet, dieselben Übungen, Bildschirme und Abschaltungen.

Die folgenden Abschnitte folgen der Reihenfolge, in der Sie einen Kurs einrichten würden: die Anlage vorbereiten, die Bedienelemente des Instruktors kennenlernen, Störungen hinzufügen, sie zu bewerteten Szenarien zusammenfassen, aufbauen, was der Auszubildende sieht, und schließlich eine Sitzung ausführen. Ein vollständiger praktischer Kurs mit einer Beispielanlage steht auf der Website DWSIM Tutorials im Bereich Bedienertraining (*Operator Training*) zur Verfügung.

#### Vorbereitung des Anlagenmodells

Ein Trainingssimulator ist nur so gut wie die Anlage, die dahintersteht. Im dynamischen Modus teilen sich zwei Arten von Objekten die Arbeit: **Holdups** (Abscheider, Tanks, Pumpen, Erhitzer, Kühler, Wärmeübertrager, Reaktoren) sammeln Stoff und Energie an und legen den Druck der umgebenden Ströme fest; **Ventile** wandeln eine Druckdifferenz über die Kv-Gleichung in einen Durchfluss um. Ein Strom zwischen einem Holdup und einem Ventil hat daher einen Druck, den der Holdup vorgibt, und einen Durchfluss, den das Ventil vorgibt. Zulauf- und Produktströme, die auf einer Seite nichts berühren, behalten die Spezifikation, die Sie ihnen geben: einen festen Druck (eine Sammelleitung) oder einen festen Durchfluss.

Bevor ein Fließbild vom OTS verwendet werden kann, gehen Sie einmal diese Liste durch:

1.  Lösen Sie es zuerst im stationären Zustand. Ein dynamischer Lauf benötigt einen konsistenten Ausgangspunkt.

2.  Geben Sie jedem Holdup ein Volumen und eine Höhe (Reiter Dynamics im Objekteditor). Behälter haben standardmäßig das Volumen null, was sofortige Druckspitzen erzeugt.

3.  Setzen Sie jedes Regelventil in einen Kv-Modus (Kv general, liquid, gas oder steam) und geben Sie einen realistischen Kv-Wert ein; das stationäre Auslegungswerkzeug am Ventil liefert einen. Legen Sie die Beziehung zwischen Öffnung und Kv fest und, wenn Sie einen realistischen Stellantrieb wollen, eine Zeitkonstante und eine Verzögerung.

4.  Geben Sie Pumpen einen Strömungsleitwert, ein Volumen, eine Nenndrehzahl und eine Soll-Drehzahl, damit eine Abschaltung sie anhalten kann; fügen Sie Trägheit und Motordrehmoment hinzu, wenn Sie ein Auslaufen wollen.

5.  Legen Sie die Stromspezifikationen fest: eine Durchflussspezifikation bei festen Zuläufen und eine Druckspezifikation überall sonst.

6.  Fügen Sie für jede Variable, die der Auszubildende sehen muss, eine Anzeige hinzu (analog, digital oder Füllstand), mit ihren Alarmgrenzen LL, L, H und HH.

7.  Erstellen Sie einen Zeitplan mit einem Integrator und einem Schritt (5 s sind ein guter Anfang), lassen Sie ihn einige Minuten simulierter Zeit laufen und speichern Sie den resultierenden Zustand als Anfangszustand des Fließbilds des Zeitplans. Der OTS stellt diesen Zustand bei jedem Neustart einer Sitzung wieder her; ohne ihn beginnt jeder Lauf dort, wo der letzte endete.

8.  Speichern Sie die Datei.




![Die Beispielanlage des Tutorialkurses im dynamischen Modus: ein Gas-Flüssigkeit-Abscheider mit einem Druckregelkreis, einem Füllstandregelkreis, drei Kv-Ventilen und fünf Anzeigen.](images/screens_ots/01_01_flowsheet.png)

*Die Beispielanlage des Tutorialkurses im dynamischen Modus: ein Gas-Flüssigkeit-Abscheider mit einem Druckregelkreis, einem Füllstandregelkreis, drei Kv-Ventilen und fünf Anzeigen.*



#### Die Instruktorstation

Die Instruktorstation (*Instructor Station*) besitzt die Trainingssitzung. Öffnen Sie sie über das Menü Bedienertraining (*Operator Training*); das Fenster kann neben dem Fließbild geöffnet bleiben, und die Fenster des Auszubildenden sind getrennt.




![Die Instruktorstation: Symbolleiste, Statuszeile und der Reiter Szenarien.](images/screens_ots/02_01_instructor.png)

*Die Instruktorstation: Symbolleiste, Statuszeile und der Reiter Szenarien.*



##### Die Symbolleiste

|  |  |
|:---|:---|
| **Bedienelement** | **Funktion** |
| **Starten** | Startet eine neue Sitzung: stellt den Anfangszustand des Zeitplans wieder her, setzt Alarme, Trends und die Bewertung zurück und läuft los. Nach einem Einfrieren setzt dieselbe Schaltfläche die Sitzung fort. |
| **Einfrieren** | Hält am Ende des aktuellen Schritts an und behält alles bei. Verwenden Sie es, um etwas zu erklären, um eine Momentaufnahme zu machen oder bevor Sie eine wiederherstellen. |
| **Schritt** | Löst genau einen Schritt. Aus dem Leerlauf startet es außerdem eine neue Sitzung. |
| **Anhalten** | Beendet die Sitzung. Das nächste Starten beginnt wieder vom Anfangszustand. |
| **Speed (x)** | Simulierte Sekunden je Sekunde Echtzeit, von 0.1 bis 20. Bei einem Schritt von 5 s bedeutet 1x einen Schritt alle 5 s Ihrer Zeit und 10x einen Schritt alle 0.5 s. Der Wert kann während des Laufs geändert werden. |
| **Zeitplan** | Der dynamische Zeitplan, den die Sitzung ausführt (sein Integrator, sein Anfangszustand und seine Ereignisliste). |
| **Flowsheet in control panel mode** | Schaltet das Fließbildfenster in den Bedienfeldmodus, in dem der Auszubildende Regler und Ventile in der Zeichnung bedienen kann. Für den Auszubildenden sind die weiter unten beschriebenen Bedienerfenster besser geeignet; dieses Kontrollkästchen dient schnellen Vorführungen. |
| **Bedienfeld..., Verriegelungen..., OPC UA..., Stationen...** | Öffnen das Bedienfeld, den Editor für Verriegelungen, den OPC-UA-Server und das Fenster der entfernten Stationen. |
| **P-F-Netz** | Schaltet den Löser für das Druck-Durchfluss-Netz ein (Standard) oder aus. |

##### Die Statuszeile

Während die Sitzung läuft, lautet die Statuszeile etwa *RUNNING, Time 00:02:35, Step 31, 180 ms/step, Overruns 0, Failed steps 0, Alarms 1, Network: no junctions*. Time ist die simulierte Zeit seit dem Start. Die Millisekunden je Schritt geben an, wie lange der letzte Schritt in Echtzeit gedauert hat; die Sitzung wartet für den Rest des Schrittbudgets, das der Schritt geteilt durch den Geschwindigkeitsfaktor ist. **Overruns** zählt die Schritte, die länger als ihr Budget gedauert haben. Einige sind harmlos; eine stetige Folge bedeutet, dass der Geschwindigkeitsfaktor höher ist, als der PC liefern kann. Verringern Sie ihn dann oder erhöhen Sie den Integrationsschritt im Dynamik-Manager (*Dynamics Manager*). **Failed steps** zählt die Schritte, die der Löser nicht abschließen konnte.

##### Momentaufnahmen und Zurückspulen

Der Reiter **Momentaufnahmen** (*Snapshots*) speichert und stellt den gesamten Anlagenzustand wieder her. **Momentaufnahme speichern** (*Save snapshot*), mit einem Namen, funktioniert nur, solange die Sitzung eingefroren ist. **Wiederherstellen** (*Restore*) bringt die Anlage auf eine Momentaufnahme zurück und lässt die Sitzung eingefroren, damit Sie von dort aus fortfahren können. **Zurückspulen** (*Backtrack*) spult die Anlage mithilfe des Historians um eine Anzahl simulierter Sekunden zurück; dazu muss im Dynamik-Manager **Enable historian** aktiviert sein. Momentaufnahmen sind gewöhnliche gespeicherte Fließbildzustände, sodass sie mit der Datei gespeichert werden und als Anfangszustand eines Szenarios dienen können.

Eine gute Verwendung des Zurückspulens: Wenn der Auszubildende gerade einen falschen Schritt gemacht hat, frieren Sie ein, spulen Sie 60 Sekunden zurück, erklären Sie und setzen Sie fort. Das Journal behält beide Versuche.

##### Das Journal

Der Reiter **Journal** listet alles auf, was geschehen ist, mit der simulierten Zeit und der Echtzeit, in Kategorien, die Sie filtern können: Session (gestartet, angehalten, fortgesetzt, Szenario geladen, Stationen verbinden sich), Instructor (Einfrieren, Schritt, Momentaufnahmen, Zurückspulen, von Hand aktivierte Störungen), Operator (Sollwert geändert, Regler auf Handbetrieb, Ventil geöffnet, Pumpe gestartet, Alarm quittiert), Alarm (aktiv oder aufgehoben, mit dem Wert), Trip (Verriegelung ausgelöst, zurückgesetzt, überbrückt, First-out), Malfunction (scharf geschaltet, aktiviert, aufgehoben) und Solver (fehlgeschlagene Schritte und warum, Hinweise zum Netz). **CSV exportieren** (*Export CSV*) schreibt die gesamte Liste für die Nachbesprechung.

Bedieneraktionen werden auf zwei Arten erkannt. Alles, was über die OTS-Fenster geschieht, wird direkt mit dem Wortlaut des Auszubildenden ins Journal geschrieben, zum Beispiel *PID-012 set point -\> 2.5 bar*. Änderungen, die im Fließbild im Bedienfeldmodus vorgenommen werden, werden erkannt, indem Regler, Ventile und Schalter zwischen den Schritten verglichen werden.

##### Wenn ein Schritt fehlschlägt

Dynamische Lösungen schlagen hin und wieder fehl: Ein Flash konvergiert nicht, ein Behälter läuft leer. Der Standardintegrator hält dann an. Die OTS-Sitzung dagegen stellt den Zustand vor dem Schritt wieder her, schreibt *Step failed to solve, plant held at the last good state* mit dem Grund in die Kategorie Solver, zählt den Schritt unter Failed steps und versucht den nächsten Schritt. Nach zehn aufeinanderfolgenden Fehlschlägen friert sie sich selbst ein und nennt den Grund, damit eine defekte Anlage nicht davonläuft, während Sie mit dem Auszubildenden sprechen. Übliche Ursachen sind ein vollständig geschlossenes Ventil an einem Zulauf mit festem Durchfluss oder ein Holdup, der sich geleert hat.

#### Störungen

In einer Trainingssitzung geht es darum, dass etwas schiefgeht. Der Instruktor löst im Reiter **Störungen** (*Malfunctions*) Störungen in der laufenden Anlage aus: ein Ventil, das klemmt, eine Pumpe, die abschaltet, ein Sensor, der lügt. Wählen Sie das Fließbildobjekt aus (die Liste der Störungen zeigt dann nur die Arten, die für dieses Objekt gelten; die beiden anlagenweiten Störungen erscheinen, wenn kein Objekt ausgewählt ist), stellen Sie eine **Schwere** von 0 bis 1 und eine **Rampe** in simulierten Sekunden ein, über die sich die Störung aufbaut (null bedeutet eine Sprungänderung), und klicken Sie auf **Aktivieren** (*Activate*). **Deaktivieren** (*Deactivate*) hebt die Störung auf, und die Anlage erholt sich, soweit die Physik es zulässt.

Störungen können aktiviert werden, während die Sitzung läuft oder eingefroren ist. Sie werden zu Beginn jedes Schritts angewendet, bevor die Regler eingreifen, sodass ein Regler sie nicht rückgängig machen kann.




![Der Reiter Störungen mit einer aktiven Störung „Füllstandventil klemmt“.](images/screens_ots/03_01_malfunctions_tab.png)

*Der Reiter Störungen mit einer aktiven Störung „Füllstandventil klemmt“.*



|  |  |  |
|:---|:---|:---|
| **Störung** | **Gilt für** | **Was geschieht** |
| Ventil klemmt | Ventil | Die Ventilspindel bleibt, wo sie ist. Das Ventil weist zurück, was der Regler schreibt, sodass die angezeigte Öffnung die tatsächliche ist. |
| Ventil fällt in die Stellung „zu“ oder „auf“ | Ventil | Die Spindel fährt über die Rampe auf 0 % oder 100 % und ignoriert währenddessen den Regler. |
| Ventil undicht | Ventil | Das Ventil schließt nicht mehr dicht: Die Öffnung kann nicht unter die Schwere mal 100 % fallen. |
| Pumpenabschaltung | Pumpe | Die Soll-Drehzahl geht auf null, und die Pumpe läuft mit der Rate aus, die ihre Trägheit erlaubt; der Druckaufbau folgt dem Quadrat der Drehzahl. Wenn die Störung aufgehoben wird, startet der Motor wieder. |
| Verschmutzung des Wärmeübertragers | Wärmeübertrager | Der Foulingwiderstand wächst mit einer Rate, die proportional zur Schwere ist. |
| Verlust der Hilfsmedien | Erhitzer, Kühler im Modus mit fester Wärmeleistung | Die Wärmeleistung fällt über die Rampe auf (1 - Schwere) ihres bisherigen Werts. |
| Sensor eingefroren, Drift, Offset, Skalenendwert, null | Messumformer | Die Anzeige wird nicht mehr aktualisiert, driftet, hat einen Versatz oder bleibt am oberen oder unteren Ende des Messbereichs hängen. |
| Spannungsausfall | Anlagenweit | Jede Pumpe schaltet ab, und jeder Erhitzer und Kühler verliert seine Wärmeleistung. |
| Ausfall der Instrumentenluft | Anlagenweit | Jedes Regelventil geht in seine Ausfallstellung (zu, sofern es nicht als „bei Ausfall auf“ aufgeführt ist). |

#### Der Block Messumformer

Regler und Anzeigen in DWSIM lesen den wahren Prozesswert. Echte Instrumente verzögern, haben Totzeit, fügen Rauschen hinzu und fallen aus. Der **Messumformer** (*Transmitter*) ist eine Grundoperation, die der OTS der Objektpalette hinzufügt (ihr Tag beginnt mit XT-): Er sitzt zwischen einer Prozessgröße und dem, der sie liest. In seinem Editor öffnet **Prozesswert und Alarme** (*Process value and alarms*) denselben Editor, den eine Anzeige hat, in dem Sie das Objekt und die Eigenschaft zum Messen, die Einheiten und die Alarmgrenzen wählen. Der **Messbereich** (unten und oben, in Anzeigeeinheiten), eine **Zeitkonstante** erster Ordnung, eine **Totzeit** und eine Standardabweichung des **Rauschens** vervollständigen das Instrument. Während die Sitzung läuft, zeigt der Editor den wahren Wert und den gemessenen Wert nebeneinander.




![Der Editor des Messumformers.](images/screens_ots/03_02_transmitter.png)

*Der Editor des Messumformers.*



Damit ein Regler das Instrument liest, öffnen Sie den Regler und ändern seine Regelgröße auf den Monitored Value des Messumformers. Von da an wird jede Sensorstörung zu einer Lektion. Bei einem eingefrorenen Druckmessumformer glaubt der Regler, dass sich nichts ändert, der wahre Druck driftet, und eine Anzeige, die noch den wahren Wert liest, widerspricht der Faceplate; der Auszubildende muss den Widerspruch bemerken und auf Handbetrieb umschalten. Bei einem driftenden Messumformer bewegt der Regler den wahren Druck langsam vom Sollwert weg, während seine eigene Anzeige perfekt aussieht. Die Alarme eines Messumformers werden wie in einem echten Prozessleitsystem auf dem gemessenen Wert berechnet.

#### Szenarien, Ziele und Bewertung

Ein **Szenario** ist eine gespeicherte Übung: wo die Anlage startet, wie schnell die Uhr läuft, welche Störungen wann auftreten und was der Auszubildende erreichen muss, um zu bestehen. Szenarien liegen in der Fließbilddatei, sodass jeder Instruktor mit der Datei dieselbe Übung durchführen kann. Der Reiter **Szenarien** (*Scenarios*) listet sie auf; **Neu** (*New*) fügt eines hinzu, **Alle speichern** (*Save all*) schreibt sie in das Fließbild, und **Laden** (*Load*) macht das ausgewählte Szenario zum aktiven, indem es seinen Anfangszustand wiederherstellt, seine Störungen scharf schaltet und seine Ziele zurücksetzt.

Ein Szenario hat einen Namen und eine Beschreibung, einen Zeitplan, einen Anfangszustand (jeder gespeicherte Fließbildzustand, einschließlich Momentaufnahmen), einen Anfangswert für den Geschwindigkeitsfaktor, eine Liste **geplanter Störungen** (Störung, Ziel, Schwere, Rampe und die simulierte Zeit, zu der sie nach dem Start auslöst) und eine Liste von **Zielen**.

Jedes Ziel hat eine Art, eine Bedingung (ein Ziel-Tag, eine Eigenschaft, einen Vergleichsoperator und einen Wert; oder eine Alarmstufe an einer Anzeige; oder den Namen einer Verriegelung), Punkte für das Bestehen und, bei zwei der Arten, eine Strafe. Fristen und Haltezeiten sind simulierte Sekunden nach dem Start; Werte stehen in den Anzeigeeinheiten des Fließbilds.

|  |  |  |
|:---|:---|:---|
| **Art** | **Bestanden, wenn** | **Bewertung** |
| **Reach** | Die Bedingung wird vor der Frist wahr und bleibt für die Haltezeit wahr. | Volle Punkte bei Erfolg; null, wenn die Frist verstreicht. |
| **Avoid** | Die Bedingung wird nie wahr. | Jedes Auftreten kostet die Strafe; bei einer Strafe von null schlägt das Ziel bei einem Auftreten fehl. |
| **KeepInRange** | Die Eigenschaft bleibt mindestens für den geforderten Anteil der Übung (standardmäßig 90 %) zwischen Min und Max. | Jede Sekunde außerhalb des Bereichs kostet die Strafe; der Anteil entscheidet über Bestehen oder Durchfallen. |
| **OperatorAction** | Der Auszubildende tut vor der Frist etwas, dessen Journaltext den Aktionstext enthält. | Volle Punkte bei Erfolg. |

Der Text, nach dem ein Ziel vom Typ OperatorAction sucht, ist der Text, den das Journal aufzeichnet. Führen Sie die Aktion einmal im Bedienerpanel aus, lesen Sie ihre Zeile im Reiter Journal und kopieren Sie den Teil, der sie identifiziert: *PID-012 set point* passt zu jeder Sollwertänderung an diesem Regler; *PID-012 mode -\> MANUAL* passt zum Umschalten auf Handbetrieb. Strafen bringen ein Ziel nie unter null.

Während die Übung läuft, zeigt der Reiter **Übung** (*Exercise*) jedes Ziel mit seinem Status (Pending, Passed, Failed), den bisherigen Punkten und einem Detail wie *outside for 42 s* oder *met at 00:03:10*. **Übung beenden und bewerten** (*End exercise and score*) friert die Sitzung ein und entscheidet die offenen Ziele nach dem, was bis dahin geschehen ist: Ein Reach, das nicht eingetreten ist, schlägt fehl, ein Avoid, das nie ausgelöst hat, besteht. **Bericht...** (*Report*) öffnet den Übungsbericht, ein Markdown-Dokument mit der Bewertung, dem Ergebnis jedes Ziels, Zählungen (Bedieneraktionen, ausgelöste Alarme, Verriegelungsauslösungen, eingebrachte Störungen, fehlgeschlagene Schritte) und der vollständigen Zeitleiste, bereit zum Speichern und zur Übergabe an den Auszubildenden.




![Der Reiter Übung während eines Szenarios.](images/screens_ots/04_02_exercise_tab.png)

*Der Reiter Übung während eines Szenarios.*



Ein paar Regeln ergeben gute Szenarien. Zunächst eine Störung je Szenario; kombinieren Sie Störungen erst, wenn der Auszubildende jede einzeln beherrscht. Geben Sie dem Auszubildenden vor der ersten Störung eine ruhige Minute. Verwenden Sie Rampen: Eine Sprungänderung ist ein Rätsel, eine Rampe ist eine Anlage. Bewerten Sie, was zählt: ein Avoid auf den HH-Alarm, ein KeepInRange auf die Produktspezifikation, eine OperatorAction für den Verfahrensschritt, den Sie lehren. Setzen Sie die Frist beim ersten Mal großzügig an und verschärfen Sie sie im nächsten Szenario.

#### Das Bedienerpanel und die Faceplates

Der Auszubildende muss das Fließbild nie sehen. Das **Bedienerpanel** (*Operator Panel*) ist ein Leitwartenfenster, das automatisch aus der Anlage aufgebaut wird: eine Kachel für jeden Regler, jedes Ventil, jeden Schalter, jeden Eingabeblock und jedes Anlagenteil, ein Alarmbanner und eine Uhr. Öffnen Sie es über das Menü Bedienertraining (*Operator Training*) oder mit **Bedienfeld...** (*Operator panel...*) in der Instruktorstation (*Instructor Station*). Stellen Sie es an einem einzelnen PC auf einen zweiten Monitor; der Abschnitt über entfernte Stationen erklärt, wie Sie es auf dem PC des Auszubildenden ausführen. Die Uhr zeigt die simulierte Zeit und wird bernsteinfarben mit FROZEN oder STOPPED, wenn der Instruktor die Anlage anhält.




![Das Bedienerpanel bei einer Drucküberschreitung, mit einer Abschaltung.](images/screens_ots/05_01_operator_panel.png)

*Das Bedienerpanel bei einer Drucküberschreitung, mit einer Abschaltung.*



Eine Reglerkachel zeigt PV, SP (Wert eingeben und Eingabetaste drücken), OUT, den Handausgang (editierbar, solange der Regler im Handbetrieb ist) und den Modus, mit einer Schaltfläche zum Umschalten zwischen AUTO und MANUAL; der Wechsel auf Handbetrieb ist stoßfrei. Eine Ventilkachel zeigt die Öffnung (mit *stuck* in Rot, wenn eine Störung die Spindel blockiert hat), den Durchfluss durch das Ventil und entweder ein Feld Set für ein Handventil oder einen Hinweis, dass ein Regler es antreibt. Die Kacheln Switch und Input tun, was die Fließbildblöcke tun. Kacheln für Anlagenteile sind schreibgeschützte Werte mit einer oder zwei Aktionen: Eine Pumpe hat eine Soll-Drehzahl und die Schaltflächen Start/Stop, ein Erhitzer oder Kühler im Modus mit fester Wärmeleistung hat ein Feld Set duty, Behälter zeigen Druck, Temperatur und Füllstand, Kolonnen zeigen ihre Kopf- und Sumpfbedingungen und Wärmeleistungen. Anzeigen zeigen ihren überwachten Wert in ihren eigenen Einheiten, mit der Alarmstufe in Rot, wenn ein Alarm ansteht. Das Layout folgt den üblichen Empfehlungen für Prozessbedienoberflächen : ruhige Grautöne, der Prozesswert in hellem Text, Farbe nur für Alarme.

Jede Eingabe, jede Schaltfläche und jeder Schalter geht als **Bedieneraktion** durch die Sitzung: Sie wird zu Beginn des nächsten Schritts angewendet und mit dem Wortlaut des Auszubildenden ins Journal geschrieben, sodass Ziele darauf passen können.

Auf den im Folgenden beschriebenen Bedienerbildschirmen öffnet ein Klick auf ein Anlagensymbol, eine Instrumentenblase oder eine dafür konfigurierte Schaltfläche eine **Faceplate**: ein kleines Fenster mit derselben Kachel, die das Panel für dieses Objekt zeigen würde. Faceplates sind der übliche Weg, um von einem Bildschirm im Stil eines R&I-Fließbilds aus zu bedienen, während das Panel für den Überblick bleibt.




![Eine Reglerfaceplate, die von ihrer Instrumentenblase auf einem Bedienerbildschirm aus geöffnet wurde.](images/screens_ots/05_02_faceplate.png)

*Eine Reglerfaceplate, die von ihrer Instrumentenblase auf einem Bedienerbildschirm aus geöffnet wurde.*



#### Bedienerbildschirme

Das Panel wird erzeugt; die **Bedienerbildschirme** (*Operator Screens*) werden gestaltet. Sie sind Seiten im Stil eines R&I-Fließbilds mit Anlagensymbolen, Rohrleitungen, die mit dem Strom die Farbe wechseln, Instrumentenblasen nach ISA-5.1 , Echtzeitwerten, Schaltflächen, Trends und Marken, die von einem Bildschirm zum anderen springen. Öffnen Sie den **Editor für Bedienerbildschirme** (*Operator Screens Designer*) über das Menü Bedienertraining (*Operator Training*).




![Der Editor für Bedienerbildschirme mit einem ausgewählten Trend-Widget.](images/screens_ots/06_01_designer.png)

*Der Editor für Bedienerbildschirme mit einem ausgewählten Trend-Widget.*



Der Editor hat eine Liste der Bildschirme (einer davon als Home markiert), eine Palette von Widgets, eine Liste der Fließbildobjekte, die Zeichenfläche (Ziehen zum Verschieben, Griffe zum Ändern der Größe, Mausrad zum Zoomen, mittlere Taste zum Verschieben der Ansicht) und ein Eigenschaftenraster für das ausgewählte Widget. **Layout aus dem Fließbild importieren** (*Import layout from flowsheet*) erstellt aus dem, was in der Zeichnung steht, einen ersten Bildschirm: ein Anlagensymbol für jede Grundoperation an ihrer Fließbildposition und eine Rohrleitung für jeden Stoffstrom, bereits an den Strom gebunden und nach Phase eingefärbt. Löschen Sie von dort aus, was der Bediener nicht braucht, und fügen Sie hinzu, was eine Leitwarte zeigt. **Bildschirme speichern** (*Save screens*) speichert sie in der Fließbilddatei.

|  |  |
|:---|:---|
| **Widget** | **Was es zeigt oder tut** |
| Anlagensymbol | Die Fließbildzeichnung des Objekts mit bis zu drei Echtzeitwerten darunter; ein Klick darauf öffnet in der Bedieneransicht seine Faceplate. |
| Wertfeld | Eine Eigenschaft eines Objekts, mit Einheiten. |
| Textfeld, Rahmen | Statischer Text; ein Rechteck, um Dinge zu gruppieren. |
| Rohrleitung | Ein Linienzug mit einer Pfeilspitze. Wenn er an einen Stoffstrom gebunden ist, wird er nach Phase, Temperatur, Druck, Dampfanteil oder Massenstrom eingefärbt, mit denselben Skalen, die das Fließbild verwendet; ein Strom ohne Durchfluss wird gedimmt gezeichnet, sodass ein geschlossenes Ventil als tote Leitung erscheint. Linienstile für Prozessleitungen, elektrische Signale (gestrichelt), pneumatische Signale und Softwareverbindungen, wie in einem R&I-Fließbild. |
| Navigationsmarke | Eine fahnenförmige Schaltfläche, die einen anderen Bildschirm öffnet. |
| Schaltfläche | Eine Aktion an einem Objekt: Faceplate öffnen, Pumpe starten oder anhalten, Ventil öffnen oder schließen oder eine Eigenschaft auf einen Wert setzen. |
| Balkenanzeige | Ein senkrechter Balken zwischen einem Minimum und einem Maximum für eine Eigenschaft. |
| ISA-Instrumentenblase | Ein Kreis (Feldinstrument), ein Kreis in einem Quadrat (gemeinsame Anzeige), ein Sechseck (Rechner) oder eine Raute in einem Quadrat (SPS), mit der Ortsmarkierung und dem Tag-Text; wenn sie an eine Anzeige oder einen Messumformer gebunden ist, zeigt sie den Echtzeitwert und die Alarmstufe. Blasen können auch ungebunden bleiben, als Zeichnung, sodass der Bildschirm die Instrumentierung so zeigen kann, wie die Anlage sie dokumentiert. |
| Trend | Ein Linienschreiber mit bis zu vier Stiften über ein Zeitfenster. |

**Bedieneransicht öffnen** (*Open operator view*) im Editor oder **Bedienerbildschirme** im Menü öffnet die Seite des Auszubildenden: den Startbildschirm mit den Schaltflächen Home und Back, einer Bildschirmauswahl, der Uhr, der Alarmzeile und Schaltflächen für das Faceplate-Panel und den Status der Verriegelungen. Ein Klick auf ein Symbol öffnet seine Faceplate, ein Klick auf eine Marke wechselt den Bildschirm, ein Klick auf eine Schaltfläche führt ihre Aktion aus und schreibt sie mit dem Text der Schaltfläche ins Journal.




![Ein Übersichtsbildschirm in der Bedieneransicht, mit Instrumentenblasen, Signalleitungen und einem Trend.](images/screens_ots/06_02_operator_view.png)

*Ein Übersichtsbildschirm in der Bedieneransicht, mit Instrumentenblasen, Signalleitungen und einem Trend.*



#### Alarme

Alarme sind die Art, wie die Anlage mit dem Bediener spricht. Im OTS stammen sie aus den Alarmgrenzen von Anzeigen und Messumformern (LL, L, H und HH, jede mit einem eigenen Aktivierungsfeld im Objekteditor), werden auf dem Panel und auf den Bildschirmen angezeigt und stehen in einer **Alarmübersicht** mit der Quittierungsdisziplin einer Leitwarte, im Sinne von ISA-18.2 und EEMUA 191 .

Die Anzeige berechnet ihre Kennzeichen in jedem Schritt; die Sitzung überwacht die Kennzeichen und macht aus jeder Änderung einen Alarmeintrag und eine Journalzeile, zum Beispiel *PIT-001 H alarm ACTIVE (value 752.3 kPa)* und später *PIT-001 H alarm cleared*. HH und LL haben hohe Priorität, H und L niedrige. Ein Alarm verlässt die Übersicht erst, wenn er wieder normal und quittiert ist. Ein Alarm, der wieder normal wird, bevor ihn jemand quittiert hat, bleibt als *normal, unacked* aufgelistet, sodass auch eine flüchtige Abweichung noch sichtbar ist, wenn der Auszubildende zurückkommt.

Das Banner im Bedienerpanel und die Alarmzeile auf den Bildschirmen zeigen den neuesten nicht quittierten Alarm und blinken rot, bis alles quittiert ist. **Quittieren** (*Acknowledge*) im Panel quittiert alles auf einmal. **Zusammenfassung...** (*Summary*) öffnet die Alarmübersicht mit der Zeit des Auftretens, dem Tag, der Stufe, der Priorität, dem Wert beim Auftreten, dem Zustand, der Zeit der Aufhebung und der Zeit der Quittierung; **Ausgewählte quittieren** (*Acknowledge selected*) und **Alle quittieren** (*Acknowledge all*) tun, was sie sagen. Jede Quittierung ist eine Bedieneraktion im Journal.




![Die Alarmübersicht mit aktiven Alarmen H und HH an zwei Instrumenten.](images/screens_ots/07_01_alarm_summary.png)

*Die Alarmübersicht mit aktiven Alarmen H und HH an zwei Instrumenten.*



#### Verriegelungen

Ein sicherheitsgerichtetes System schaltet die Anlage ab, wenn Bediener und Regler es nicht geschafft haben, sie innerhalb der Grenzen zu halten . Der OTS hat eine Verriegelungsengine: Abschaltlogik mit Bedingungen, einer Verzögerung, Selbsthaltung, Aktionen, die alles übersteuern, solange die Abschaltung andauert, Überbrückung, Rücksetzung und Aufzeichnung des First-out. **Verriegelungen...** (*Interlocks*) in der Instruktorstation (*Instructor Station*) öffnet den Editor; dieselbe Schaltfläche im Bedienerpanel und auf den Bildschirmen öffnet ihn im Bedienermodus (nur Status, keine erzwungene Rücksetzung).




![Eine Verriegelung im Reiter Configuration: eine Bedingung, zwei Aktionen.](images/screens_ots/08_01_interlocks_config.png)

*Eine Verriegelung im Reiter Configuration: eine Bedingung, zwei Aktionen.*



Jede Verriegelung hat einen Namen, ein Aktivierungskennzeichen, ein Kennzeichen für die Selbsthaltung (eine selbsthaltende Abschaltung bleibt ausgelöst, bis sie zurückgesetzt wird; eine nicht selbsthaltende hebt sich auf, wenn ihre Bedingungen entfallen), eine Regel All/Any über ihre Bedingungen und eine Verzögerung: Die Bedingungen müssen so viele simulierte Sekunden lang gelten, bevor die Abschaltung auslöst. Es gibt drei Typen von Bedingungen: **Vergleichen** (*Compare*) (eine Eigenschaft eines Tags gegen einen Wert), **Alarm active** (eine Stufe einer Anzeige) und **Interlock tripped** (eine andere Verriegelung, für kaskadierte Abschaltungen). Aktionen sind **CloseValve** und **OpenValve** (das Ventil wird auf 0 % oder 100 % gefahren und seine Spindel gesperrt, sodass weder Regler noch Bediener es bewegen können), **StopPump** (die Soll-Drehzahl wird bei null gehalten), **ControllerToManual** (mit einem vorgegebenen Ausgang) und **SetProperty** (eine Eigenschaft, die in jedem Schritt geschrieben wird). Aktionen werden zu Beginn jedes Schritts nach den Reglern und dem Bediener erneut angewendet, sodass nichts sie rückgängig macht, bis die Abschaltung freigegeben wird.

Der Reiter **Status** listet jede Verriegelung mit ihrem Zustand (normal; Bedingungen erfüllt, Zeitablauf; TRIPPED; überbrückt), der Zeit der Abschaltung, der **First-out**-Bedingung (die, die die Abschaltung vervollständigt hat, mit ihrem Wert) und den Aktionen auf. **Zurücksetzen** (*Reset*) gibt eine selbsthaltende Abschaltung frei und wird abgelehnt, solange die Bedingungen noch gelten, wobei die Ablehnung zusammen mit dem First-out ins Journal geschrieben wird. **Force reset** gibt sie trotzdem frei und wird nur dem Instruktor angeboten. **Bypass** lässt die Logik weiter auswerten und journalisieren, was sie getan hätte, ohne zu handeln, für Wartungsszenarien. **Trip now** löst zum Testen von Hand eine Abschaltung aus.

#### Trends

Die Sitzung zeichnet jeden Stift auf, den ein Trend-Widget auf irgendeinem Bildschirm anfordert, einen Wert je Schritt, ab dem Moment, in dem die Sitzung startet (die letzten 7200 Werte je Stift: zehn Stunden bei einem Schritt von 5 s). Ein später geöffneter Bildschirm zeigt den bereits aufgezeichneten Verlauf. Ein Trend-Widget zeichnet bis zu vier Stifte, jeden auf seinen eigenen Bereich skaliert, sodass sich ein Druck in kPa und ein Füllstand in Metern ein Diagramm teilen, ohne dass einer den anderen flach drückt; die Breite der Zeitachse ist eine Eigenschaft des Widgets, und das Diagramm füllt sich von links und läuft dann weiter. Trends sind das beste Werkzeug, das der Auszubildende hat, um eine schleichende Störung (ein über eine Rampe ausfallendes Ventil, einen driftenden Sensor) vor dem Alarm zu bemerken. Legen Sie einen auf den Startbildschirm.




![Ein Trend mit dem Druck und dem Füllstand des Abscheiders über fünfzehn Minuten.](images/screens_ots/09_01_trend.png)

*Ein Trend mit dem Druck und dem Füllstand des Abscheiders über fünfzehn Minuten.*



#### Der OPC-UA-Server

Die Sitzung kann sich selbst als OPC-UA-Server veröffentlichen . Verwenden Sie das, um eine Bedienoberfläche eines Drittanbieters zu steuern, die Übung in einem Historian zu protokollieren, einen SPS-Emulator mit echter Verriegelungslogik anzuschließen oder einfach die Anlage von einem Client wie UaExpert aus zu beobachten. **OPC UA...** in der Instruktorstation (*Instructor Station*) öffnet das Fenster: Wählen Sie einen Port (4840 ist der Standard von OPC UA) und die angebotenen Sicherheitsrichtlinien (ungesichert, oder signieren und verschlüsseln mit Basic256Sha256, oder beides) und klicken Sie auf **Server starten** (*Start server*). Beim ersten Start wird im Ordner DWSIM der lokalen Anwendungsdaten ein selbstsigniertes Zertifikat erstellt; spätere Starts verwenden es erneut. Das Fenster zeigt den Endpunkt, die Anzahl der Tags und die verbundenen Clientsitzungen. Der Server läuft weiter, wenn das Fenster geschlossen wird, und endet mit DWSIM.




![Das Fenster des OPC-UA-Servers mit einer Clientsitzung.](images/screens_ots/09_02_opc_server.png)

*Das Fenster des OPC-UA-Servers mit einer Clientsitzung.*



Der Adressraum unter *Objects / DWSIM OTS* hat drei Ordner. **Sitzung** (*Session*) veröffentlicht die simulierte Zeit, den Zustand, den Schritt, den Geschwindigkeitsfaktor (beschreibbar), die Anzahl der aktiven und der nicht quittierten Alarme, einen Knoten zum Quittieren aller Alarme, die ausgelösten Verriegelungen und die Bewertung der Übung. **Verriegelungen** (*Interlocks*) hat für jede Verriegelung einen Ordner mit den Knoten tripped, bypassed (beschreibbar), reset und first-out. **Anlage** (*Plant*) hat für jedes Tag einen Ordner: PV, SP, OUT, manual und active für einen Regler (SP, OUT, manual und active beschreibbar), den Wert und die vier Alarmkennzeichen für eine Anzeige oder einen Messumformer, die Öffnung und das Kennzeichen „gesperrt“ für ein Ventil (die Öffnung ist beschreibbar, wenn kein Regler das Ventil antreibt), den Zustand eines Schalters, die Drehzahl und die Soll-Drehzahl einer Pumpe, die Wärmeleistung eines Erhitzers oder Kühlers sowie Druck, Füllstand und Temperatur eines Behälters. Die Werte stehen in den Anzeigeeinheiten des Fließbilds und werden zweimal pro Sekunde aktualisiert. Jeder Schreibvorgang wird als Bedieneraktion eingereiht, im nächsten Schritt angewendet und als *OPC UA write* ins Journal geschrieben, sodass Ziele und Bericht OPC-Clients so sehen, wie sie den Auszubildenden sehen.

#### Instruktor und Bediener an getrennten PCs

An einem einzelnen PC teilen sich der Instruktor und der Auszubildende den Bildschirm und die Maus. Ein Trainingsstand trennt sie: Das DWSIM des Instruktors führt die Anlage aus, und eine oder mehrere **Bedienerstationen**, jeweils ein eigenes DWSIM auf einem beliebigen PC des Netzwerks, spiegeln die Sitzung und senden die Aktionen des Auszubildenden zurück. Mehr ist nicht nötig: keine gemeinsame Datenbank, keine Administratorrechte, nur ein offener TCP-Port von der Station zum PC des Instruktors (standardmäßig 4850). Beide DWSIM benötigen das Abonnement der Stufe 3.

**Stationen...** (*Stations*) in der Instruktorstation (*Instructor Station*) öffnet das Serverfenster: Wählen Sie den Port und klicken Sie auf **Starten** (*Start*). Das Fenster listet dann die Adressen auf, zu denen sich Stationen verbinden können, und, sobald sie eintreffen, jede Station mit ihrem Namen, ihrer Adresse, den gesendeten Frames und den empfangenen Befehlen. **Eine Bedienerstation auf diesem PC starten** (*Launch an operator station on this PC*) startet ein zweites DWSIM mit derselben Datei, das angewiesen ist, sich automatisch zurückzuverbinden: nützlich für einen zweiten Monitor oder um den Aufbau zu testen, bevor der zweite PC eintrifft.




![Das Fenster Stationen mit einer verbundenen Station.](images/screens_ots/10_01_stations.png)

*Das Fenster Stationen mit einer verbundenen Station.*



Öffnen Sie auf dem PC des Auszubildenden dieselbe Fließbilddatei (ein freigegebener Ordner oder eine Kopie; die Objekte müssen dieselben sein, Bildschirme und Verriegelungen kommen vom Instruktor), wählen Sie im Menü Bedienertraining (*Operator Training*) den Eintrag **Bedienerstation (Remote)** (*Operator Station (Remote)*), geben Sie die Adresse des PCs des Instruktors, den Port und einen Stationsnamen ein und klicken Sie auf **Verbinden** (*Connect*). Das Bedienerpanel öffnet sich, und die Bildschirme ebenfalls, wenn die Datei welche enthält. Das Fenster bleibt als Monitor der Verbindung bestehen, mit den empfangenen Frames und dem Alter des letzten Frames.




![Die Stationsseite der Verbindung.](images/screens_ots/10_02_station.png)

*Die Stationsseite der Verbindung.*



Eine Station hält eine lokale Kopie der Anlage mit dem Instruktor synchron: Jeder Frame trägt den gesamten Prozesszustand, komprimiert, und die Station lädt ihn in ihre eigenen Objekte, sodass ihr Panel, ihre Bildschirme, Faceplates, die Alarmübersicht, der Status der Verriegelungen und die Trends genau wie auf dem PC des Instruktors funktionieren. Alles, was der Auszubildende tut, geht als Befehl zurück, wird von der Sitzung des Instruktors angewendet und mit dem Stationsnamen ins Journal geschrieben. Starten, Einfrieren und Anhalten, Störungen, Szenarien, Momentaufnahmen, der Bildschirmeditor, die Konfiguration der Verriegelungen und das erzwungene Zurücksetzen bleiben beim Instruktor. Die Frames werden gedrosselt, sodass die Serialisierung der Anlage den Instruktor höchstens ein Fünftel der Schrittzeit kostet; eine Station zeigt die Anlage mit einer Verzögerung von einem Frame, und Befehle werden im nächsten Schritt des Instruktors angewendet.

#### Der Löser für das Druck-Durchfluss-Netz

Der dynamische Modus von DWSIM entscheidet die Durchflüsse Ventil für Ventil. Das funktioniert, solange jedes Ventil zwischen zwei Dingen sitzt, die ihren Druck kennen. Wo zwei Ventile ohne etwas dazwischen aufeinandertreffen oder wo Ventile einen Mischer speisen oder einen Teiler entleeren, hat der Druck dazwischen keinen Besitzer: Jedes Ventil berechnet seinen Durchfluss aus einer anderen Annahme, und die Masse wird zwischen ihnen nicht erhalten. Physikalisch ist der mittlere Druck der, der die Durchflüsse gleich macht, und das ist ein kleines algebraisches Problem: ein unbekannter Druck je Knoten, eine Massenbilanz je Knoten. Das ist dieselbe Idee wie die Knotenformulierung, die für Rohrnetze verwendet wird , angewendet auf eine Handvoll Ströme.

Vor jedem Schritt, nachdem Störungen und Verriegelungen die Ventilöffnungen gesetzt haben, findet der OTS die Knoten (die Ströme um jeden Mischer und Teiler und jeden Strom zwischen zwei Kv-Ventilen, zu Mengen zusammengefasst, die einen Druck teilen; ein Knoten, der einen Holdup oder eine druckspezifizierte Grenze berührt, übernimmt diesen Druck), stellt die Massenbilanz jedes unbekannten Knotens mit den Durchflussgleichungen der Ventile selbst auf und löst die Drücke mit Newton-Iterationen, mit einem Bisektionsdurchlauf als Rückfall. Die Drücke der Holdups an den festen Enden werden aus dem vorigen Schritt extrapoliert, und die Knotenströme werden beim gelösten Druck erneut geflasht, wobei die Lösung einmal wiederholt wird, weil der Durchfluss eines Ventils von der Phasenaufteilung an seinem Eintritt abhängt. Die Drücke werden dann in die Knotenströme geschrieben, und der Schritt läuft wie gewohnt.

Das Kontrollkästchen **P-F-Netz** (*P-F network*) in der Instruktorstation (*Instructor Station*) schaltet den Löser ein (Standard) oder aus. Die Statuszeile zeigt die Anzahl der Knoten, die Iterationen und die Zeit der letzten Lösung und *NOT CONVERGED*, wenn sie fehlgeschlagen ist; beim Start listet das Journal auf, was gefunden wurde und welche Knoten nicht gelöst werden konnten (über ein Ventil von nichts gespeist oder mit zwei Ankern), die wie spezifiziert belassen werden. Nur Ventile in einem Kv-Modus sind Durchflusselemente; Rohrleitungen, Blendenplatten und Sicherheitsventile behalten ihre eigenen dynamischen Modelle und werden als Druckhalter behandelt. Es gibt keine Rückströmung, und ein Knoten, der direkt von einem Holdup ohne Ventil gespeist wird, hat keine Gleichung für diesen Durchfluss, setzen Sie also an jeden Austritt eines Holdups ein Ventil. In einer Anlage, in der jedes Ventil zwischen einem Holdup und einer Sammelleitung sitzt, gibt es keine Knoten, und der Löser tut nichts.




![Ein Knoten, der in jedem Schritt gelöst wird, ausgewiesen in der Statuszeile und im Journal.](images/screens_ots/11_01_network_status.png)

*Ein Knoten, der in jedem Schritt gelöst wird, ausgewiesen in der Statuszeile und im Journal.*



#### Der Feldbediener

Eine Leitwarte arbeitet mit Menschen im Feld. Wenn ein Ventil klemmt, geht jemand hinaus, öffnet seinen Bypass von Hand und liest die lokale Anzeige ab. Der OTS trainiert beide Personen gleichzeitig: Der Leitwartenbediener arbeitet im Bedienerpanel (*Operator Panel*), und ein Feldbediener geht im Fenster DWSIM 3D durch die Anlage, dreht Handventile, liest analoge Skalen ab und spricht über einen Textfunk mit der Leitwarte. Auf dem Rechner des Feldbedieners läuft nur das Fenster DWSIM 3D, das sich mit einem Port und einem Passwort über das Netzwerk mit dem DWSIM der Leitwarte verbindet. Alles, was der Feldbediener tut, geht an die Sitzung des DWSIM der Leitwarte, und das Journal zeichnet es mit dem Namen des Feldbedieners auf.

**Die Feldstation starten:** Öffnen Sie auf dem Rechner der Leitwarte das Fenster DWSIM 3D (CAD Tools \> 3D Designer/Viewer). Behalten Sie unter Field station im Bereich Settings den Port 4851 bei oder geben Sie einen freien ein, behalten Sie das vorgeschlagene Passwort bei oder geben Sie ein eigenes ein, und klicken Sie auf Start. Die Zeile unter der Schaltfläche zeigt die Adressen des Rechners. Starten Sie auf dem Rechner des Feldbedieners `DWSIM3D.exe -- --field` aus dem Ordner `viewer3d` der DWSIM-Installation und geben Sie in seinem Panel die Adresse, den Port, Ihren Namen und das Passwort ein. Die Befehlszeile kann sich auch direkt verbinden, wie in `DWSIM3D.exe -- --connect=192.168.0.10:4851 --password=valve-42 --station-name=Ana`. Das Fenster lädt die Szene, das Anlagenmodell und die 3D-Objekte des Standorts einmal herunter und behält sie, sodass die nächste Verbindung schnell ist. Die Feldstation zeigt das Menü Equipment nicht und hält das Layout gesperrt, weil der Aufbau der Anlage Aufgabe der Leitwarte ist. Das eigene 3D-Fenster der Leitwarte hat denselben Gehmodus, und F2 schaltet ihn dort ein und aus.

**Die Uhr:** Solange ein Feldbediener verbunden ist, läuft die Sitzungsuhr in Echtzeit, unabhängig davon, welche Geschwindigkeit das Szenario verlangt. Der Weg zu einem Ventil dauert so lange, wie er dauert, und das Journal zeichnet auf, wann der Feldbediener ankommt und wann er geht. Die Leitwarte kann den Bypass eines Regelventils nicht mehr von dessen Faceplate aus setzen, solange ein Feldbediener verbunden ist, sodass sie ihn über Funk anfordert.




![Der Feldbediener verlässt die Leitwarte mit angelegter Schutzausrüstung.](images/screens_ots/field_walk.png)

*Der Feldbediener verlässt die Leitwarte mit angelegter Schutzausrüstung.*



**Schutzausrüstung:** Wenn der Feldbediener die Leitwarte zum ersten Mal verlässt, öffnet sich an der Tür das Ausrüstungsset, mit Helm, Schutzbrille und Warnweste bereits angehakt. Der Feldbediener fügt Handschuhe, einen H2S-Gaswarner oder Gehörschutz hinzu, wenn die Aufgabe sie verlangt, und P öffnet das Set nur in der Nähe der Tür erneut. Zwei Dinge zählen als Sicherheitsverstöße, die das Journal in der Kategorie Safety aufzeichnet. Wenn der Feldbediener einen PSA-Bereich (einen H2S-Bereich oder einen Lärmbereich, der mit einem Schild auf den Boden gezeichnet ist) betritt, ohne das zu tragen, was er verlangt, zeichnet die Sitzung einen Verstoß auf. Wenn der Feldbediener ohne Handschuhe gegen eine Anlage stößt, die heißer als 60 °C ist, zeichnet die Sitzung ebenfalls einen Verstoß auf; DWSIM nimmt dazu die Temperatur des heißesten Stroms in der Anlage. In beiden Fällen warnt das Fenster den Feldbediener.




![Die Schutzausrüstung an der Tür der Leitwarte.](images/screens_ots/field_kit.png)

*Die Schutzausrüstung an der Tür der Leitwarte.*



**Ventile** (*Valves*): Der Feldbediener dreht die Handventile des Fließbilds (Ventile, die ein Regler nicht bewegt), den Bypass neben jedem Regelventil und die Ventile, die nur im Feld existieren. In der Nähe eines Ventils nimmt E sein rotes Handrad; W öffnet und S schließt es mit einer Geschwindigkeit, die von seiner Größe abhängt, denn ein voller Hub dauert 6 s plus 0.12 s je Millimeter. Die Öffnung geht an DWSIM, wenn die Hände anhalten, und alle 3 s, solange sie weiterdrehen, sodass das Journal eine Zeile je Bewegung bekommt.




![Ein Handventil drehen: Die Beschriftung über dem Handrad zeigt die Öffnung.](images/screens_ots/field_valve.png)

*Ein Handventil drehen: Die Beschriftung über dem Handrad zeigt die Öffnung.*



**Skalen und das Rundgangsprotokoll:** Jedes lokale Instrument des Fließbilds und jede Anzeige, die nur im Feld existiert, hat eine analoge Skala mit ihrem Bereich und ihren Einheiten, und die Nadel zittert ein wenig mit dem Prozess. In der Nähe einer Skala bringt E die Kamera nah heran und öffnet ein Feld für den Wert. Der Wert geht in das Rundgangsprotokoll und an DWSIM, und das Journal zeichnet ihn neben dem auf, was die Skala zeigte.




![Eine Skala, das Ablesefeld und das Rundgangsprotokoll.](images/screens_ots/field_dial.png)

*Eine Skala, das Ablesefeld und das Rundgangsprotokoll.*



**Der Funk:** Im Feld öffnet T den Funk, mit fertigen Sätzen und einem Feld für eine eigene Nachricht; die Nachrichten der Leitwarte erscheinen unten rechts und blinken, wenn sie eintreffen. In der Leitwarte öffnet Radio... im Banner des Bedienerpanels (*Operator Panel*) das Funkfenster, und die Instruktorstation (*Instructor Station*) hat dasselbe Fenster, dessen Nachrichten als Instructor hinausgehen. Jede Nachricht geht in der Kategorie Radio ins Journal.




![Das Funkfenster der Leitwarte.](images/screens_ots/field_radio_board.png)

*Das Funkfenster der Leitwarte.*



**Feldelemente** (*Field items*): **Feldelemente...** in der Instruktorstation (*Instructor Station*) öffnet den Editor dessen, was nur im Feld existiert. Ein Feldventil steht an einem Objekt (oder an einem Ort) und bewegt eine Eigenschaft eines Objekts zwischen ihrem Wert „geschlossen“ und „ganz offen“, linear mit der Öffnung. Eine Feldanzeige liest eine Eigenschaft eines Objekts in ihren Einheiten ab, auf einer Skala mit ihrer Anzahl von Teilungen. Ein PSA-Bereich hat eine Art (h2s, noise oder other), umgibt ein Objekt oder einen Ort mit seinem Radius und verlangt eine Liste von Ausrüstung (h2s, ears, gloves). Die Elemente werden mit dem Fließbild gespeichert und erscheinen unter den möglichen Zielobjekten der Ziele.




![Der Editor der Feldelemente: Ventile, Anzeigen und PSA-Bereiche, die nur im Feld existieren.](images/screens_ots/field_items.png)

*Der Editor der Feldelemente: Ventile, Anzeigen und PSA-Bereiche, die nur im Feld existieren.*



**Feldziele:** Vier Arten von Zielen beurteilen den Feldbediener. FieldAction verlangt, dass ein Ventil vor der Frist auf eine Öffnung zwischen Min und Max gedreht wird. FieldReading verlangt, dass eine Skala innerhalb der Toleranz in Value abgelesen wird, oder innerhalb einer halben Teilung ihrer Skala, wenn Value null ist, und jede falsche Ablesung kostet die Strafe. FieldArrive verlangt, dass der Feldbediener bis auf Value Meter an ein Objekt oder ein Feldelement herankommt (3 m, wenn Value null ist). FieldSafety kostet für jeden Sicherheitsverstoß die Strafe und schlägt beim ersten fehl, wenn die Strafe null ist. Der Bericht zeigt die Bewertung des Leitwartenbedieners und die des Feldbedieners getrennt.

**Das Beispiel:** Das Szenario 8 der zweistufigen Trennanlage trainiert beide Stationen. LV-100 klemmt bei 01:00, und der Zulauf steigt bei 01:30. Die Leitwarte schaltet LIC-100 auf Handbetrieb und ruft das Feld, und der Feldbediener geht zu LV-100, öffnet seinen Bypass, liest die lokale Anzeige PI-150 ab und bleibt ohne Gehörschutz aus dem Lärmbereich von PV-100 heraus. Die Website Tutorials beschreibt die ganze Übung, mit dem Journal eines Laufs.

#### Die Leitwarte in DWSIM 3D

Während eine Trainingssitzung läuft, werden die Pulte der Leitwarte von DWSIM 3D zu Bedienerstationen. Der Abschnitt über DWSIM 3D beschreibt den Raum selbst (seine Pulte, seine Bereiche und seine Anordnung). Hier zeigen die Monitore die Bildschirme der Sitzung, die Pulte haben ihre Alarmleuchte und ihre Taster, und Trainees an anderen Rechnern können als Konsolen an den Pulten sitzen.

**Die Monitore:** Ein Pult mit vier Monitoren zeigt den Bedienerbildschirm seines Bereichs (den Bildschirm, dessen Widgets die meisten Einheiten des Pults nennen), die Startseite des Bedienerpanels (*Operator Panel*), die Alarmübersicht seines Bereichs und die Zeichnung des Bereichs. Ein Klick auf ein Widget navigiert oder öffnet seine Faceplate neben dem Monitor, mit ihren Feldern, Tastern und Lampen. Jeder Befehl wird mit dem Namen des Pults, wie ihn das Schild zeigt (`Console 1` oder seine Einheit), ins Journal geschrieben, und das Journal kennzeichnet einen Befehl an einem Objekt außerhalb des Bereichs des Pults.




![Ein Pult während einer Sitzung: die Bedienerbildschirme, die Alarmübersicht des Bereichs, die Alarmleuchte und das Funkgerät.](images/screens_ots/room_desk.jpg)

*Ein Pult während einer Sitzung: die Bedienerbildschirme, die Alarmübersicht des Bereichs, die Alarmleuchte und das Funkgerät.*






![Eine von einem Monitor aus geöffnete Faceplate in der Nahansicht.](images/screens_ots/room_faceplate.png)

*Eine von einem Monitor aus geöffnete Faceplate in der Nahansicht.*



**Alarme und Taster:** Jeder Alarm gehört zum Bereich des Objekts, das sein Messgerät liest. Die Alarmleuchte eines Pults blinkt rot bei einem nicht quittierten Hochalarm seines Bereichs, blinkt gelb bei einem niedrigen Alarm und leuchtet gelb dauerhaft, solange quittierte Alarme noch aktiv sind, und die Hupe ertönt im Raum, solange ein Alarm ansteht. Der gelbe Taster des Pults quittiert die Alarme seines Bereichs. Der rote Taster unter seiner durchsichtigen Abdeckung braucht zwei Klicks, wobei der erste die Abdeckung hebt, und er löst die Verriegelungen aus, bei denen im Fenster Verriegelungen die Option „Der Not-Halt-Taster der Leitwarte löst sie aus“ angekreuzt ist.

**Bereiche und Punkte:** Die Spalte Pult (*Desk*) der Ziele in der Instruktorstation (*Instructor Station*) nennt das Pult, um das es bei einem Ziel geht, so wie sein Schild es zeigt. Der Bericht der Übung nennt die Punktzahl jedes Pults neben der Gesamtpunktzahl.

**Konsolen:** Trainees an anderen Rechnern sitzen als Konsolen an den Pulten. Starten Sie auf dem Rechner des Instruktors die Konsolen unter Konsolen (*Consoles*) im Panel Einstellungen des 3D-Fensters (Port 4853, ein Passwort, TLS bei Bedarf). Jeder Trainee startet das Fenster mit `DWSIM3D.exe -- --console` und gibt die Adresse, den Port, den Namen und das Passwort ein, oder er verbindet sich über die Befehlszeile, wie in `DWSIM3D.exe -- --console --connect=192.168.0.10:4853 --password=room-12 --station-name=Ana --desk=3`. Eine Konsole übernimmt das Pult, das sie anfordert, oder das erste freie, und zwei Konsolen teilen sich nie ein Pult. Sie bedient nur die Monitore, die Faceplates und die Taster ihres eigenen Pults, und das Journal nennt sie als das Pult mit dem Namen des Trainees, wie in `Console 3 (Ana)`. Jedes Fenster zeigt die Trainees an ihren Pulten mit ihren Namen über den Köpfen, und Entfernen neben jedem Namen in der Zeile Konsolen schickt eine Konsole weg. Wenn mehrere Fenster denselben Bildschirm in derselben Größe sehen, zeichnet DWSIM ihn nur einmal.




![Die Zeilen Feldstation, Bildschirme und Konsolen des Panels Einstellungen mit zwei verbundenen Konsolen.](images/screens_ots/room_stations.png)

*Die Zeilen Feldstation, Bildschirme und Konsolen des Panels Einstellungen mit zwei verbundenen Konsolen.*



**Das Feld und das Funkgerät:** Wenn eine Feldstation verbunden ist, läuft der Feldbediener mit seinem Namen über dem Kopf in der Anlage jedes anderen Fensters, sodass die Fenster und die Überwachungskameras zeigen, wo der Bediener ist. Das Panel Funk eines Pults speichert die Nachrichten zwischen der Warte und dem Feld. Mit T spricht eine getippte Nachricht oder eine fertige Phrase zum Feld, und das Journal speichert die Nachricht mit dem Namen des Pults, wie es beim Funkgerät der Warte der Fall ist. Wenn das Feld anruft, dreht sich die dem Feldbediener nächste Kamera eine Minute lang zu ihm, und zwar auf dem ersten Bildschirm der Wand.




![Der Feldbediener in der Anlage, gesehen aus dem Fenster des Instruktors.](images/screens_ots/room_field.jpg)

*Der Feldbediener in der Anlage, gesehen aus dem Fenster des Instruktors.*



#### Durchführung eines Trainingskurses

Alles oben Genannte ist Ausrüstung. Ein Kurs besteht aus einer Folge von Sitzungen von jeweils 45 bis 60 Minuten: etwa zehn Minuten Einweisung, fünfundzwanzig Minuten Übung bei zwei- bis fünffacher Echtzeit und fünfzehn Minuten Nachbesprechung anhand des Journals und des Berichts. Beginnen Sie mit ein oder zwei Sitzungen ohne Störung, damit der Trainee lernt, wie der Normalbetrieb aussieht: Wer die Anlage noch nie im Normalbetrieb gesehen hat, kann ihr abnormales Verhalten auch nicht erkennen. Danach folgt pro Sitzung eine Störung, nach Schwierigkeit geordnet (ein klemmendes Ventil, ein falsch anzeigendes Messgerät, eine Störung im Zulauf, eine Abschaltung), und zum Schluss eine unangekündigte, bewertete Prüfung.

Bevor der Trainee eintrifft, öffnen Sie die Datei und die Instruktorstation (*Instructor Station*), laden das Szenario, starten den Stationsserver und verbinden die Trainee-Station. Sagen Sie dem Trainee bei der Einweisung, was für eine Anlage es ist, wie der Normalbetrieb aussieht, wie die Alarmgrenzen lauten und was die Abschaltung bewirkt; verraten Sie ihm die Störung nicht. Sprechen Sie während der Übung wenig und beobachten Sie den Reiter Übung (*Exercise*) und das Journal; frieren Sie die Simulation ein, um zu fragen, was der Trainee sieht, gehen Sie zurück, um einen besprechenswerten Fehler rückgängig zu machen, und fügen Sie von Hand Störungen hinzu, wenn der Trainee dem Plan voraus ist. Beenden Sie bei der Nachbesprechung die Übung und bewerten Sie sie, öffnen Sie den Bericht und gehen Sie gemeinsam die Zeitleiste durch: jeden Alarm, jede Aktion und die Zeit dazwischen. Die simulierten Zeiten des Journals machen aus *Sie hatten neunzig Sekunden zwischen dem H-Alarm und dem HH-Alarm* eine gemessene Tatsache.

Wenn Sie Übungen für Ihre eigene Anlage entwerfen, gehen Sie so vor: Modellieren Sie zuerst und lassen Sie das Modell eine Stunde simulierter Zeit ohne Störungen laufen. Versehen Sie es mit einer Anzeige für jede Größe, die der Bediener beobachtet, und mit Messumformern an den Stellen, die in der echten Anlage ausfallen. Bauen Sie ein Übersichtsbild und ein Detailbild pro Einheit, jeweils mit einem Trend. Übertragen Sie die Ursache-Wirkungs-Matrix der Anlage in Verriegelungen und testen Sie jede mit Trip now. Schreiben Sie ein Szenario pro Störung und bewerten Sie dabei sowohl das Ergebnis (Avoid, KeepInRange) als auch das Vorgehen (OperatorAction). Spielen Sie schließlich jedes Szenario selbst an einer Station durch, bevor ein Trainee es sieht. Eine Störung, die die Anlage abschaltet, bevor der Trainee reagieren kann, bringt ihm nichts bei.

