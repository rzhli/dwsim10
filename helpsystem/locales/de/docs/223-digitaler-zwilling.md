# Digitaler Zwilling

Ein digitaler Zwilling ist ein dynamisches Modell, das neben der Anlage läuft, die es beschreibt. Der Digitale Zwilling (*Digital Twin*) von DWSIM (DWSIM Patreon, Stufe 3, in der klassischen und in der plattformübergreifenden Oberfläche) verbindet ein dynamisches Fließbild über OPC UA mit einer laufenden Anlage. Das Modell liest, was die Anlage liest, im Takt der Anlagenuhr und berechnet, was die Anlage tun sollte. Wenn beide übereinstimmen, liefert das Modell Informationen, die die Anlage nicht messen kann; wenn sie auseinanderlaufen, zeigt die Abweichung, dass sich an der Ausrüstung etwas geändert hat. Das Fenster öffnet sich im Fließbildfenster über **Digitaler Zwilling \> Anlagenanbindung und Tags** (*Digital Twin \> Plant Connection and Tags*).

Der Zwilling benötigt ein Fließbild, das im dynamischen Modus mit einem Integrator und einem Zeitplan gelöst wird. Alles, was er weiß (die Verbindung, die Tag-Zuordnung, die Parameter, die Prognose, die Einstellungen für Abgleich und Optimierung, die Rückschreibregeln und die Diensteinstellungen), wird in der Fließbilddatei gespeichert. Passwörter werden getrennt im geschützten Speicher des Benutzers aufbewahrt, sodass ein Kollege, der die Datei öffnet, den Zwilling ohne die Passwörter erhält. Die Tutorials-Seite enthält einen Kurs mit acht Seiten zum Zwilling, mit dem Beispiel des Nachkühlers und einer virtuellen Anlage.

Das Fenster hat links das Feld **Anlagendaten** (*Plant data*) mit **Anwenden** (*Apply*), **Zurücksetzen** (*Revert*), **Exportieren...** (*Export...*) und **Importieren...** (*Import...*) an seinem unteren Rand, und rechts die Reiter. Die Pfeiltaste links von den Reiterköpfen blendet das Feld aus, damit die Reiter das ganze Fenster nutzen, und dieselbe Taste blendet das Feld wieder ein.

#### Die Anlagenanbindung und die Tag-Zuordnung

**Die virtuelle Anlage:** **Virtuelle Anlage...** (*Virtual plant...*) startet ein zweites DWSIM mit einer Kopie der gespeicherten Simulation. Die Kopie läuft als Sitzung des Bedienertrainings (*Operator Training*), stellt ihre Tags über OPC UA auf demselben Rechner bereit und öffnet ihre Instruktorstation (*Instructor Station*), an der Sie Sollwerte ändern und Störungen einspeisen können, etwa Sensorrauschen, Drift und Einfrieren, klemmende Ventile und einen verdeckten Leistungsverlust in einem Erhitzer oder einem Kühler. Der Zwilling vertraut dem Zertifikat dieses Servers, ordnet die Tags zu und verbindet sich, sodass sich der gesamte Zwilling ohne Anlage ausprobieren lässt.

**Die Verbindung:** Bei einer echten Anlage nimmt das Feld **Anlagendaten** (*Plant data*) die Server-URL auf, die Sicherheit (die höchste, die der Server anbietet, oder None, nur in geschlossenen Testnetzen), einen Benutzernamen und ein Passwort, falls der Server sie verlangt, die Veröffentlichungs- und Abtastintervalle sowie die Zeit, nach der ein stummer Tag als veraltet gilt. Der Zwilling abonniert die Tags, behält den Zeitstempel und die Qualität jedes Wertes und verbindet sich selbstständig neu. Wenn der Zwilling einem Server zum ersten Mal begegnet, hält er an und zeigt **Serverzertifikat vertrauen...** (*Trust server certificate...*) mit dem Subjekt, dem Fingerabdruck und dem Ablaufdatum des Zertifikats an; eine Person prüft den Fingerabdruck beim Eigentümer des Servers, bevor sie das Zertifikat akzeptiert. Der Zwilling vertraut einem Zertifikat nie von sich aus, außer dem der virtuellen Anlage, die er selbst gestartet hat.

**Die Tag-Zuordnung:** **Anlagen-Tags durchsuchen...** (*Browse plant tags...*) öffnet den Adressraum des Servers, und **Automatisch zuordnen** (*Map automatically*) ordnet die Namen der Anlagen-Tags den Objekten und Punkten des Modells über Namensmuster wie `{tag}.{point}` zu. Jeder Tag hat eine Rolle. Ein Eingang treibt das Modell an: ein Zulauf, ein Sollwert, ein Reglerausgang oder eine Ventilöffnung. Eine Messung wird ebenfalls vom Modell berechnet, sodass beide Werte verglichen werden. Ein Ausgang wird vom Modell berechnet und veröffentlicht: ein Softsensor oder ein empfohlener Sollwert. Außerdem hat jeder Tag seine Anlageneinheiten, einen Maßstab und einen Offset, einen Filter erster Ordnung, eine Spitzengrenze (ein Abtastwert, der zu weit vom letzten guten Wert abspringt, wird verworfen), eine Zeit, nach der ein Wert, der sich nicht ändert, als eingefroren markiert wird, einen optionalen Failsafe-Wert, das Messrauschen (Sigma) und eine Zeitkonstante für die Zustandskorrektur. Die Tabelle zeigt immer die Anlageneinheiten, und sie zeigt die Spalten vom Maßstab bis zur Korrekturzeit nur dann, wenn **Erweiterte Spalten** (*Advanced columns*) über der Tabelle angehakt ist.

**Datenqualität:** Jeder Tag ist Good, Held (der letzte Abtastwert kam mit einem schlechten Status), Spike, Frozen, Stale oder Failsafe. Das Modell behält den letzten guten Wert eines Tags, der nicht gut ist. Der Zwilling lässt eingefrorene und veraltete Tags bei den Residuen aus, und er passt seine Parameter nur bei guten Daten an.




![Die Tag-Zuordnung des Nachkühler-Beispiels nach der automatischen Zuordnung gegen die virtuelle Anlage.](images/screens_twin/tags.png)

*Die Tag-Zuordnung des Nachkühler-Beispiels nach der automatischen Zuordnung gegen die virtuelle Anlage.*



#### Die Anlage verfolgen

**Verfolgung starten** (*Start following*) lässt das Modell als Sitzung des Bedienertrainings (*Operator Training*) laufen, deren Uhr an die Echtzeituhr gekoppelt ist: Wenn ein Schritt länger dauert als vorgesehen, beginnt der nächste Schritt sofort, und wenn das Modell nicht aufholen kann, gibt die Statuszeile an, wie weit es zurückliegt. Vor jedem Schritt schreibt der Zwilling die Eingänge der Anlage in das Modell. Mit **Regler übernehmen den Ausgang der Anlage** (*Controllers take the plant’s output*) läuft jeder Regler, dessen Ausgang zugeordnet ist, im Handbetrieb, solange der Zwilling die Anlage verfolgt, und übernimmt seinen Ausgang vom Regler der Anlage, sodass das Modell dieselben Ventilöffnungen und Leistungen sieht wie die Anlage. Mit **Behälter starten mit den Füllständen der Anlage** (*Vessels start at the plant’s levels*) baut der erste Schritt den Inhalt jedes Behälters neu auf, dessen Füllstand um mehr als 5 % vom Füllstand der Anlage abweicht. **Modellgeschwindigkeit** (*Model speed*) bleibt bei einer echten Anlage auf 1.

Nach jedem Schritt berechnet der Zwilling das Residuum jedes gemessenen Tags (der Anlagenwert minus der Modellwert) in Einheiten, als Prozentsatz des Anlagenwertes und in Sigma, sowie seinen quadratischen Mittelwert (RMS). Der Reiter **Live-Werte** (*Live values*) listet sie mit der Qualität und dem Zeitstempel jedes Tags auf. Ein Residuum, das von Anfang an groß ist, stammt meist aus der Tag-Zuordnung (ein fehlender Eingang, eine falsche Einheit); ein Residuum, das langsam wächst, bedeutet, dass sich die Anlage geändert hat; ein Sprung bei nur einem Tag stammt meist vom Messgerät.




![Der Reiter Live-Werte (<em>Live values</em>), während der Zwilling die virtuelle Anlage verfolgt: Die Residuen bleiben unter 0.1 %.](images/screens_twin/live.png)

*Der Reiter Live-Werte (<em>Live values</em>), während der Zwilling die virtuelle Anlage verfolgt: Die Residuen bleiben unter 0.1 %.*



Im DWSIM-3D-Fenster zeigt jedes Objekt mit gemessenen Tags ein Etikett mit seinen Anlagen- und Modellwerten und dem Residuum sowie einen Heiligenschein in der Farbe seines schlechtesten Tags: grün unter 2 %, gelb ab 2 %, rot ab 5 % und grau, wenn die Daten nicht gut sind. Ein Klick auf ein Objekt öffnet den Trend seiner Tags mit der Anlage, dem Modell und der letzten Prognose. Die Schaugläser der Behälter, die Öffnungsbalken der Ventile, die Rotoren der Pumpen und das Brennerglühen der befeuerten Erhitzer folgen der Anlage, und H blendet all das aus und wieder ein.




![Der Zwilling im DWSIM-3D-Fenster: Anlagen- und Modellwerte an der Ausrüstung.](images/screens_twin/following_3d.png)

*Der Zwilling im DWSIM-3D-Fenster: Anlagen- und Modellwerte an der Ausrüstung.*



#### Ausrüstungszustand und Softsensoren

**Zustandskorrektur:** Ein Inhalt, der von der Anlage abdriftet, bleibt für immer daneben, weil das Modell den Füllstand der Anlage nicht kennt. Für jeden gemessenen Tag mit einer Korrekturzeit über null zieht der Zwilling den Zustand des Modells vor jedem Schritt in Richtung der Messung: Der Füllstand eines Behälters korrigiert seine Flüssigkeitsmasse, sein Druck die Masse seines Dampfes und seine Temperatur die Energie des Inhalts durch einen Flash bei der gemessenen Temperatur. Die automatische Zuordnung setzt 30 s für den Füllstand, den Druck und die Temperatur jedes Behälters.

**Nachgeführte Parameter:** Ein nachgeführter Parameter ist eine Zahl, die der Zwilling langsam anpasst, damit das Residuum eines gemessenen Tags gegen null geht. Ein Eingangsfaktor multipliziert einen Eingang, bevor er das Modell erreicht (die Leistung eines Erhitzers oder eines Kühlers, die Öffnung eines Ventils); eine Eigenschaft wird in ein Objekt des Modells geschrieben (das UA eines Wärmeübertragers, der Kv eines Ventils, der Wirkungsgrad einer Pumpe). Jeder Parameter hat eine Richtung, einen Nennwert, einen Bereich, eine Zeitkonstante und die Zeit, die die Anlage ruhig sein muss, bevor sich der Parameter bewegt. Der Zwilling bewegt ihn nur, solange die Anlage ruhig ist und die Daten gut sind, und er halbiert sein Tempo, sobald das Residuum das Vorzeichen wechselt, damit sich der Wert einpendelt. Der Wert als Prozentsatz des Nennwertes ist der Zustand der Ausrüstung.

Im Nachkühler-Beispiel multipliziert ein Parameter den Ausgang von TIC-101 (die Leistung des Kühlers) und wird von der Austrittstemperatur von E-101 getrieben. Wenn in der virtuellen Anlage 30 % der Leistung des Kühlers weggenommen werden, verlangt der Regler der Anlage mehr Leistung und hält den Austritt auf seinem Sollwert, sodass die Instrumente der Anlage normale Werte anzeigen. Das Modell, das die gesamte größere Leistung liefert, läuft kälter, und der Zwilling senkt die Wirksamkeit, bis sie sich bei 0.70 einpendelt, was im 3D-Fenster als rote 70 % des Nennwertes am Kühler erscheint.




![Die Leistungswirksamkeit von E-101 hat sich nach einem verdeckten Leistungsverlust von 30 % in der virtuellen Anlage bei 70 % des Nennwertes eingependelt.](images/screens_twin/params.png)

*Die Leistungswirksamkeit von E-101 hat sich nach einem verdeckten Leistungsverlust von 30 % in der virtuellen Anlage bei 70 % des Nennwertes eingependelt.*






![Der Zwilling, während er den Leistungsverlust lernt: die Tags des Kühlers und seine Wirksamkeit in Rot.](images/screens_twin/health_3d.png)

*Der Zwilling, während er den Leistungsverlust lernt: die Tags des Kühlers und seine Wirksamkeit in Rot.*



**Softsensoren:** Ein Tag mit der Rolle Ausgang ist ein Wert, den das Modell berechnet und die Anlage nicht misst, etwa das Gas zur Fackel. Der Zwilling zeigt ihn im Reiter Live-Werte (*Live values*) an, kennzeichnet ihn im 3D-Fenster als Modellwert und veröffentlicht ihn auf seinem eigenen OPC-UA-Server.

#### Verlauf und Wiedergabe

Solange der Zwilling verbunden ist, zeichnet er die Anlage auf: den Rohwert und die Qualität jedes Anlagen-Tags. Solange er die Anlage verfolgt, zeichnet er nach jedem Schritt zusätzlich die Anlagen- und Modellwerte jedes zugeordneten Tags und den Wert jedes Parameters auf. Die Aufzeichnung geht in eine komprimierte CSV-Datei pro Stunde mit einem Index, in einen Ordner unter den lokalen Anwendungsdaten des Benutzers oder in einen eigenen Ordner, und die Dateien, die älter sind als die von Ihnen eingestellte Aufbewahrungsdauer, werden gelöscht. Der Reiter **Verlauf** (*History*) zeichnet jeden beliebigen Zeitraum, mit der Anlage und dem Modell jedes Tags in einem eigenen Band, und exportiert ihn in eine CSV-Datei.




![Der Reiter Verlauf (<em>History</em>): Die Leistung des Kühlers springt nach oben, die Austrittstemperatur des Modells sinkt kurz und erholt sich, während sich die Wirksamkeit bei 0.70 einpendelt.](images/screens_twin/history.png)

*Der Reiter Verlauf (<em>History</em>): Die Leistung des Kühlers springt nach oben, die Austrittstemperatur des Modells sinkt kurz und erholt sich, während sich die Wirksamkeit bei 0.70 einpendelt.*



Der Zwilling kann auch über einen aufgezeichneten Zeitraum laufen, als wäre die Anlage live, aus einer CSV-Datei (eine Zeitspalte und eine Spalte pro Tag), aus seinem eigenen Historian oder aus dem Verlauf des OPC-UA-Servers (Historical Access), mit einer Wiedergabegeschwindigkeit, die die Modellgeschwindigkeit multipliziert. Eine Wiedergabe wird nie aufgezeichnet. Eine Stunde der virtuellen Anlage, die mit fünffacher Echtzeit aufgezeichnet und mit zehnfacher wiedergegeben wurde, kam dem Livelauf bis auf 0.4 % RMS nahe, sowohl vom Historian als auch vom Server.

#### Prognose und Was-wäre-wenn

Zwischen zwei Schritten speichert der Zwilling den Zustand des Modells und übergibt ihn an ein zweites DWSIM ohne Fenster, das die Regler wieder in die Betriebsarten der Regler der Anlage versetzt und so schnell wie möglich bis zum Horizont rechnet. Eine halbe Stunde der Beispielanlage dauert etwa eine Minute. Der Reiter **Prognose** (*Forecast*) führt alle paar Minuten (standardmäßig alle 5 Minuten, 30 Minuten voraus) oder auf Anforderung eine Prognose aus, und ein Was-wäre-wenn führt dieselbe Prognose mit Änderungen der Eingänge zu bestimmten Zeitpunkten aus. Der Worker wendet die Alarmgrenzen der Anlage an, und die Statuszeile listet die Alarme auf, die er vorhersagt, mit den Minuten im Voraus. Nach einem Sollwertsprung kam die 30-Minuten-Prognose dem, was die virtuelle Anlage tat, 5- bis 20-mal näher als das Festhalten der aktuellen Werte. Ein nachgeführter Eingangsfaktor am Ausgang eines Reglers geht nicht in die Prognose ein, weil der Regler der Prognose diesen Ausgang selbst bewegt; eine nachgeführte Eigenschaft geht dagegen ein.




![Ein Was-wäre-wenn: Der Austrittssollwert des Nachkühlers geht in einer Minute von 45 auf 42 °C, und der Zwilling sagt keinen Alarm voraus.](images/screens_twin/forecast.png)

*Ein Was-wäre-wenn: Der Austrittssollwert des Nachkühlers geht in einer Minute von 45 auf 42 °C, und der Zwilling sagt keinen Alarm voraus.*



#### In die Anlage schreiben

Der Zwilling schreibt nur die Tags, die in seinen Regeln aufgeführt sind. Jede Regel hat ein Minimum und ein Maximum (ein Wert außerhalb davon wird abgelehnt), eine maximale Änderungsrate (der Zwilling fährt auf der Uhr der Anlage in einer Rampe auf den Wert zu) und eine Totzone. Eine Empfehlung wird im Reiter **Rückschreiben in die Anlage** (*Write-back*) als Tag und Wert eingegeben, gefolgt von **Empfehlen** (*Recommend*), aus dem letzten Was-wäre-wenn mit **Das letzte Was-wäre-wenn empfehlen** (*Recommend the last what-if*) übernommen oder vom KI-Assistenten hinterlassen. Im beratenden Modus, der Voreinstellung, wählt eine Person jede Empfehlung aus und wendet sie entweder mit **Anwenden** (*Apply*) an oder weist sie mit **Ablehnen** (*Turn down*) zurück. Der scharfe Modus wendet die Empfehlungen an, wenn sie fällig sind, innerhalb der Regeln; das Scharfschalten erfordert ein Passwort, von dem das Fließbild nur einen gesalzenen Hash behält, und der scharfe Zustand wird nie gespeichert. **Schreiben beenden** (*Stop writing*) schaltet den Zwilling wieder unscharf, beendet jede Rampe und lehnt ab, was wartet. Vor jedem Schreibvorgang prüft der Zwilling, ob er mit einer Live-Quelle verbunden ist, ob er die Anlage verfolgt, ob sein RMS-Residuum und sein Anteil guter Daten innerhalb der von Ihnen gesetzten Grenzen liegen und ob die Qualität des Tags gut ist.

Ein Heartbeat-Tag meldet der Logik der Anlage, dass der Zwilling lebt: Der Zwilling schreibt alle paar Sekunden einen Zähler hinein, und der Watchdog der Anlage reagiert, wenn der Zähler stehen bleibt. Der OPC-UA-Server einer Sitzung des Bedienertrainings (*Operator Training*) und damit auch die virtuelle Anlage hat dafür einen Ordner Watchdog. Jeder Schreibvorgang, jede Ablehnung, jedes Halten, jedes Scharf- und Unscharfschalten geht in die Liste Schreibvorgänge (*Writes*), in das Protokoll und in das Journal der Sitzung. Der Zwilling kann seine Werte außerdem auf einem eigenen OPC-UA-Server im Namensraum `urn:dwsim:twin` veröffentlichen: den Anlagen- und den Modellwert, das Residuum, die Qualität und die Prognose jedes Tags, seinen Zustand, seine Parameter und den Zustand des Rückschreibens, damit ein DCS oder ein Historian sie lesen kann.




![Der Reiter Rückschreiben in die Anlage (<em>Write-back</em>): 47 °C mit einer Rampe von 6 °C/min angewendet, und 60 °C von der Regel abgelehnt.](images/screens_twin/writeback.png)

*Der Reiter Rückschreiben in die Anlage (<em>Write-back</em>): 47 °C mit einer Rampe von 6 °C/min angewendet, und 60 °C von der Regel abgelehnt.*



#### Datenabgleich

Die Residuen vergleichen jede Messung mit dem Modell einzeln pro Tag, sodass ein wachsendes Residuum nicht sagt, ob sich die Anlage oder das Messgerät geändert hat. Der Datenabgleich betrachtet alle Messungen gemeinsam. Wenn die Anlage stationär ist, mittelt der Zwilling seine Eingänge und gemessenen Tags über das Fenster des stationären Zustands und übergibt die Mittelwerte an ein zweites DWSIM ohne Fenster, in dem das Modell im stationären Zustand läuft. Der Abgleich passt dann einige Modellwerte so an, dass das Modell mit den gemittelten Messungen übereinstimmt, jeweils gewichtet mit ihrem Sigma: die nachgeführten Parameter, die Drücke der Zuläufe, wenn **Die Zulaufdrücke anpassen** (*Adjust the feed pressures*) angehakt ist, und die Objekteigenschaften, die unter **Zusätzliche anzupassende Eingänge** (*Extra inputs to adjust*) aufgeführt sind, jeweils innerhalb ihres Bereichs. Wenn ein Tag in der Tag-Zuordnung kein Sigma hat, verwendet der Zwilling seine Streuung über das Fenster, mit mindestens 0.2 °C bei einer Temperatur und 1 % des Wertes bei allem anderen. Bei der Beispielanlage dauert ein Abgleich 5 bis 10 Sekunden, und das Modell, das die Anlage verfolgt, läuft währenddessen weiter.

Der Zwilling prüft ständig, ob die Anlage stationär ist, über ein Fenster der letzten 10 Minuten Prozesszeit (die Uhr der Anlage multipliziert mit der Modellgeschwindigkeit). Jeder gemessene Tag muss innerhalb einer Streuung bleiben und darf nicht driften: Ein Tag mit einem Sigma wird auf 8 Sigma Streuung und 3 Sigma Drift begrenzt, und ein Tag ohne Sigma auf 2 % und 1 % seines Mittelwertes. Außerdem darf der Füllstand eines Behälters über das Fenster nicht mehr Masse verschieben als 1 % der Flüssigkeit, die durch den Behälter strömt. Das Ergebnis steht in der zweiten Zeile des Verbindungsstatus, zum Beispiel `Plant steady since 03:45 (31 tags over 10 min)`. Diese Grenzen werden mit den Einstellungen des Zwillings im Abschnitt `SteadyState` der Datei gespeichert, die **Exportieren...** (*Export...*) schreibt und **Importieren...** (*Import...*) liest.

Der Reiter **Abgleich** (*Reconciliation*) führt den Abgleich alle paar Minuten aus, solange die Anlage stationär ist (**Abgleich alle** (*Reconcile every*), standardmäßig 30 Minuten), oder auf Anforderung (**Jetzt abgleichen** (*Reconcile now*)), mit dem Löser, der unter **Methode** (*Method*) gewählt wird. **Gemessene Tags** (*Measured tags*) listet jede Messung mit ihrem Mittelwert, ihrem Sigma, dem abgeglichenen Wert, der Anpassung und dem normierten Residuum auf, das die Anpassung geteilt durch ihre eigene Standardabweichung ist. **Startwerte** (*Estimates*) listet auf, was der Abgleich angepasst hat, mit seinem Anfangswert, dem Schätzwert und seinem Sigma. Die Summe der quadrierten normierten Anpassungen wird für die Redundanz der Messungen mit der Chi-Quadrat-Grenze bei der von Ihnen gesetzten Konfidenz (standardmäßig 95 %) verglichen. Wenn die Summe unter der Grenze liegt, besteht der globale Test, und die Messungen stimmen im Rahmen ihrer Sigma mit dem Modell überein. Wenn sie darüber liegt, ist mindestens eine Messung falsch, oder das Modell beschreibt einen Teil des Prozesses nicht, und der Zwilling markiert den Tag mit dem größten normierten Residuum als Verdächtigen, in diesem Reiter und im Reiter **Live-Werte** (*Live values*). Der Abgleich ändert das Modell, das die Anlage verfolgt, nicht: **Schätzwerte im Spiegel verwenden** (*Use the estimates in the mirror*) kopiert seine Schätzwerte der nachgeführten Parameter innerhalb ihrer Bereiche in den Zwilling.

In der virtuellen Anlage ließ ein Sensorfehler TT-101, den Messumformer des Temperaturreglers des Nachkühlers, 3 °C zu hoch anzeigen. Weil TIC-101 TT-101 auf seinem Sollwert von 45 °C hielt, verließ das Gas den Nachkühler mit 42 °C, während die Bildschirme der Anlage 45 °C zeigten. Der Abgleich fiel im globalen Test durch, mit einer Summe von 176.57 gegenüber einer Grenze von 18.31 bei 10 Freiheitsgraden, und er nannte TT-101 als Verdächtigen, mit einem normierten Residuum von 13.2 und einer abgeglichenen Temperatur von 42.56 °C. Nachdem der Fehler gelöscht war, bestand der Test mit 1.59.




![Der Reiter Abgleich (<em>Reconciliation</em>) mit einem Messumformer, der 3 °C zu hoch anzeigt: Der globale Test schlägt fehl, und TT-101 ist der Verdächtige.](images/screens_twin/reconciliation.png)

*Der Reiter Abgleich (<em>Reconciliation</em>) mit einem Messumformer, der 3 °C zu hoch anzeigt: Der globale Test schlägt fehl, und TT-101 ist der Verdächtige.*



#### Echtzeitoptimierung

Unmittelbar nach einem Abgleich, der den globalen Test besteht, startet das zweite DWSIM vom abgeglichenen stationären Zustand aus und bewegt die Entscheidungs-Tags innerhalb der Randbedingungen auf den besten Wert der Zielfunktion. Der Reiter **Optimierung** (*Optimization*) richtet das ein. **Nach jedem Abgleich optimieren** (*Optimize after each reconciliation*) schaltet es ein, und **Ziel** (*Objective*) legt fest, ob minimiert oder maximiert wird. Jeder Zielterm hat ein Ziel, einen Namen, die Einheiten, in denen sein Wert gelesen wird, und ein Gewicht. Ein Ziel ist ein Tag der Zuordnung, ein Anlagenpunkt wie `E-101.Duty` oder die Eigenschafts-ID eines Objekts wie `E-101.PROP_CL_3`. Ohne einen **Zielausdruck** (*Objective expression*) ist die Zielfunktion die gewichtete Summe der Terme; mit einem Zielausdruck gehen die Terme mit ihrem Namen in den Ausdruck ein, in der Ausdruckssprache des Spec-Blocks. Jede Randbedingung hält ein Ziel zwischen einem Minimum und einem Maximum, und **Die Messumformer innerhalb ihrer Alarmgrenzen halten** (*Keep the transmitters within their alarm limits*) fügt die unteren und oberen Alarmgrenzen jedes Messumformers als Randbedingungen hinzu.

Ein Entscheidungs-Tag ist ein Tag mit einer Regel im Reiter **Rückschreiben in die Anlage** (*Write-back*), und das Minimum und das Maximum der Regel sind der Bereich, den der Optimierer verwenden darf. Beim Sollwert eines Reglers bewegt der Optimierer das, was der Regler im Modell hält (die Leistung des Kühlers beim Temperatursollwert des Nachkühlers), und eine Randbedingung hält die Regelgröße innerhalb des Bereichs der Regel. Bei jedem anderen Eingang, etwa einer Ventilöffnung, bewegt der Optimierer den Eingang selbst. **Entscheidungs-Tags im Optimum** (*Decision tags at the optimum*) gibt den empfohlenen Wert jedes Entscheidungs-Tags an, und **Ziel und Randbedingungen** (*Objective and constraints*) gibt jeden Term und jede Randbedingung am abgeglichenen Punkt und im Optimum an, wobei die Randbedingungen, die das Optimum begrenzen, als am Grenzwert markiert sind.

Wenn das Optimum die Zielfunktion um mindestens den von Ihnen gesetzten Prozentsatz verbessert (standardmäßig 0.5 %), stellt der Zwilling es als Empfehlungen aus `optimization of HH:mm` in den Reiter Rückschreiben in die Anlage, mit einem Hinweis, der den Gewinn angibt; **Das Optimum empfehlen** (*Recommend the optimum*) tut dasselbe von Hand. Ein neueres Optimum ersetzt die Empfehlungen des älteren, die noch warten. Die Empfehlungen folgen dem Rückschreiben wie alle anderen: Im beratenden Modus wendet eine Person jede einzelne an, und der Zwilling fährt die Anlage innerhalb der Regel in einer Rampe darauf zu. **Jetzt optimieren** (*Optimize now*) führt einen Abgleich und danach die Optimierung aus. Der Zwilling zeichnet das Optimum außerdem im Historian auf, in Spalten, die mit `opt:` beginnen, und ein Zwilling, der als Dienst läuft, schreibt es in seine Statusdatei.

Bei der Beispielanlage war das Ziel, die Leistung des Nachkühlers zu minimieren, bei einer Temperatur der Trommel von höchstens 48 °C und mit dem Temperatursollwert des Nachkühlers als Entscheidungs-Tag, innerhalb einer Regel von 40 bis 55 °C. Der Optimierer hob den Sollwert von 45 auf 48.89 °C an, und die Leistung fiel von 475.32 auf 451.35 kW, also um 5.04 %, in drei Iterationen und etwa 3 Sekunden. Die Temperatur der Trommel von 48 °C war die Randbedingung, die den Sollwert begrenzte. Als ein Optimum dieser Art auf die virtuelle Anlage angewendet wurde, pendelte sich die Leistung der Anlage bei 443.67 kW ein, gegenüber den 444.77 kW, die der Optimierer vorhergesagt hatte.




![Der Reiter Optimierung (<em>Optimization</em>): Der Sollwert des Nachkühlers geht von 45 auf 48.89 °C, und die Temperaturgrenze der Trommel hält ihn auf.](images/screens_twin/optimization.png)

*Der Reiter Optimierung (<em>Optimization</em>): Der Sollwert des Nachkühlers geht von 45 auf 48.89 °C, und die Temperaturgrenze der Trommel hält ihn auf.*



#### Als Dienst ausführen

Der Reiter **Dienst** (*Service*) speichert ein Startskript (eine .cmd-Datei unter Windows, eine .sh-Datei unter Linux und macOS), das die gespeicherte Simulation als Zwilling ohne Fenster ausführt, unter einem Supervisor, der ihn jedes Mal neu startet, wenn er stoppt, nach einer Verzögerung, die wächst, wenn der Zwilling immer wieder ausfällt. Der Dienst verbindet sich, verfolgt die Anlage, zeichnet auf, prognostiziert und schreibt so, wie es die Einstellungen der Simulation vorgeben. Sein Ordner enthält ein rotierendes Protokoll, das Protokoll des Supervisors, eine Datei status.json, die der Dienst alle fünf Sekunden aktualisiert, und die Stopp-Datei: Wenn dort eine Datei mit dem Namen stop erscheint, hält der Dienst an.

Der Dienst kann schreibgeschützte 3D-Bildschirme für den Leitstand und eine Feldstation bereitstellen, jeweils auf einem eigenen Port und mit einem eigenen Passwort. Der Reiter gruppiert seine Einstellungen in drei Kästen: **Ausführung des Dienstes** (*Running the service*) (ob sich der Dienst gleich beim Start verbindet und die Anlage verfolgt, der Protokollordner, die Größe und die Anzahl der Protokolldateien und die Verzögerung vor einem Neustart), **Bildschirme des Leitstands** (*Screens of the control room*) und **Feldstation** (*Field station*). Die letzten beiden haben jeweils eine eigene Schaltfläche **Passwort...** (*Password...*), und der Text neben der Schaltfläche sagt, ob ein Passwort gesetzt ist. Ein Bildschirm ist das DWSIM-3D-Fenster auf einem anderen Rechner, gestartet mit `DWSIM3D.exe -- --view`: Er zeigt die Anlage, die der Zwilling verfolgt, mit ihren Etiketten, Heiligenscheinen und Trends, und er kann ansehen, auswählen, Trends öffnen und herumfliegen, aber nichts ändern. Die Verbindung zu den Bildschirmen und zur Feldstation kann mit TLS verschlüsselt werden, mit einem Zertifikat, das DWSIM selbst erzeugt; ein Bildschirm, der mit `--tls-cert=link.crt` gestartet wird, prüft dieses Zertifikat außerdem. Ein DWSIM auf einem Schreibtisch kann Bildschirme auch ohne den Dienst bereitstellen, über die Zeile Bildschirme des Bereichs Einstellungen im 3D-Fenster.




![Der Reiter Dienst (<em>Service</em>).](images/screens_twin/service.png)

*Der Reiter Dienst (<em>Service</em>).*



#### Der Zwilling im 3D-Fenster

DWSIM 3D (**CAD \> 3D-Designer/-Viewer** (*CAD Tools \> 3D Designer/Viewer*)) zeigt die Anlage, die der Zwilling verfolgt. Neben den Live-Anzeigen, den Etiketten mit den Anlagen- und Modellwerten und den Heiligenscheinen zeigt das Fenster, was der Zwilling folgert, schickt den Feldbediener dorthin, wo ein Messwert gebraucht wird, bewegt sich entlang der Uhr der Anlage und behält die Instandhaltung und die Alarme im Blick. Ein einzeiliges Banner am oberen Rand des Fensters gibt die Quelle, die Uhr der Anlage und den Abstand des Modells von der Anlage an. Der Pfeil an seinem rechten Ende öffnet die Zeilen, die sagen, was der Zwilling gerade tut, mit dem Abgleich und dem Optimum, und er wird rot, wenn der Abgleich einen Messumformer verdächtigt.

**Diagnose:** Wenn der Abgleich seinen globalen Test nicht besteht, sagt das Banner das in Rot und nennt den verdächtigen Tag, und das Etikett und der Heiligenschein des Verdächtigen werden in der Anlage rot. **Go to** führt die Ansicht zum Instrument. Wenn der Abgleich besteht und die Optimierung bessere Sollwerte findet, gibt das Banner den Gewinn an, und das Etikett jedes Entscheidungs-Tags zeigt, wohin er gehen würde (zum Beispiel `TIC-101.SP 45.0 to 48.9 C at the optimum`). Das Etikett einer Randbedingung, die das Optimum zurückhält, sagt, dass sie **am Grenzwert** (*at its limit*) ist.

**Feldrundgänge:** Wenn der Abgleich einen Messumformer verdächtigt, schlägt der Zwilling einen Rundgang vor: Das Klemmbrett der unteren Leiste wird orange, und sein Feld sagt, welches lokale Messgerät am selben Punkt wie der Verdächtige abzulesen ist und warum. **Zeigen** (*Show me*) führt die Ansicht zum Messgerät, wo ein Leuchtfeuer steht, und ein gestrichelter Pfad führt vom Feldbediener dorthin. Wenn der Bediener **Ich gehe** (*I’m going*) drückt, markiert der Zwilling den Rundgang als angetreten; der Bediener geht zum Messgerät, liest die Skala ab, tippt den Wert ein und drückt **Senden** (*Send*). Wenn die Anlage stationär ist, gleicht der Zwilling sofort ab, und der abgelesene Wert geht als eine weitere Messung mit dem Sigma eines lokalen Messgeräts in den Abgleich ein. Das Feld gibt dann das Urteil an: In der Beispielanlage, in der TT-101 3 °C zu hoch anzeigt, stimmt der lokale Messwert von 42.6 °C mit dem abgeglichenen Wert von 42.56 °C überein, und der Zwilling sagt, dass TT-101 2.4 °C zu hoch anzeigt und neu kalibriert oder ersetzt werden sollte. Die Liste **Field readings** unter den gemessenen Tags des Reiters Abgleich (*Reconciliation*) zeigt in beiden Oberflächen jeden Messwert, wer ihn aufgenommen hat und den Abgleich, der ihn verwendet hat. Der Abgleich verwendet einen Messwert 30 Minuten lang, nachdem er aufgenommen wurde; diese Zeit und die Sigma stehen im Abschnitt `Field` der Einstellungsdatei des Zwillings.




![Der Rundgang vom Zwilling im 3D-Fenster, mit dem Urteil zu TT-101.](images/screens_twin/twin3d_round.png)

*Der Rundgang vom Zwilling im 3D-Fenster, mit dem Urteil zu TT-101.*



**Zeitleiste:** Die Zeitleiste neben der unteren Leiste bewegt die Ansicht entlang der Uhr der Anlage. Links von jetzt zeigen die Etiketten die Werte, die die Anlage und das Modell zu diesem Zeitpunkt hatten, aus dem Gedächtnis des Spiegels oder aus dem Historian, und das Banner sagt, welcher Zeitpunkt gezeigt wird. Rechts davon zeigen die Etiketten die letzte Prognose als Geisterbild: Jeder Wert, der sich um mehr als 1 % ändern wird, wird in Violett mit seinem künftigen und dem gegenwärtigen Wert gezeichnet. **What-if** zeigt das Ende des letzten Was-wäre-wenn auf dieselbe Weise, und **Optimum** zeigt das Optimum der letzten Optimierung mit den Randbedingungen, die es begrenzen. **Aktuell** (*Now*) geht zurück zur Live-Anlage.




![Die Prognose als Geisterbild: die Temperatur der Trommel in 20 Minuten.](images/screens_twin/twin3d_time_ahead.png)

*Die Prognose als Geisterbild: die Temperatur der Trommel in 20 Minuten.*



**Wartungshinweise:** Für jeden nachgeführten Parameter zieht der Zwilling eine Gerade durch seinen Zustand (Prozent des Nennwertes) über die letzten Tage im Historian und errechnet, wann die Gerade die Reinigungsgrenze kreuzt, standardmäßig 70 % des Nennwertes. Wenn die Grenze nahe ist, bekommt die Ausrüstung in der Anlage einen darüber schwebenden Arbeitsauftrag, mit der Rate, dem Datum und einer kleinen Kurve ihres Zustands. **Wartungshinweise** (*Maintenance notes*) im Banner (**Work orders**, wenn es welche gibt) listet jeden Parameter auf, mit den Arbeitsaufträgen zuerst, und ein Klick fliegt zur Ausrüstung. Wenn der Historian noch nicht genug Verlauf enthält, sagt der Hinweis das. Die Instandhaltungsmannschaft des 3D-Fensters nimmt einen Arbeitsauftrag vom Zwilling an, bevor sie die zufälligen Aufgaben übernimmt.




![Ein Arbeitsauftrag vom Zwilling für den Nachkühler.](images/screens_twin/twin3d_maint.png)

*Ein Arbeitsauftrag vom Zwilling für den Nachkühler.*



**Alarme:** Wenn ein sehr hoher oder sehr niedriger Alarm eintrifft, blinkt das Banner, der neueste solche Alarm bleibt im Banner stehen, und wenn **HH/LL-Alarmen folgen** (*Follow HH/LL alarms*) angehakt ist, fliegt die Ansicht zum Instrument und wählt es aus. Die Option ist auf den schreibgeschützten Bildschirmen des Leitstands standardmäßig an und im Fenster des Fließbildes aus. Die Alarme, die beim Öffnen des Fensters bereits aktiv waren, bewegen die Ansicht nicht.

**Live-Fackel:** Wenn das Fließbild ein Rohrnetz mit einem Fackelkopf (*Flare Tip*) hat, zeichnet der Zwilling die Flamme des Fackelkopfes, der am meisten verbrennt, so, wie sie die letzte Lösung des Netzes hinterlassen hat, mit ihrer Strahlung, und zeichnet sie neu, wenn sich die Wärmefreisetzung um mehr als 10 % ändert, höchstens alle 30 Sekunden. Unter 0.5 MW verbrennt der Fackelkopf nur das Spülgas, und das Fenster zeichnet keine Flamme. Das Banner gibt die Wärmefreisetzung und das am stärksten exponierte Ziel mit seiner Strahlung an.




![Die Live-Fackel des Beispiel-Fackelnetzes.](images/screens_twin/twin3d_flare.png)

*Die Live-Fackel des Beispiel-Fackelnetzes.*



Ein Bildschirm des Leitstands kann mit `DWSIM3D.exe -- --view --focus=E-101` an einem bestimmten Ausrüstungsteil starten: Die Ansicht rahmt dieses Objekt ein, sobald die Szene eintrifft, was zu einem Bildschirm neben der Ausrüstung oder zu einem Link aus einem Arbeitsauftrag passt.

#### Übungen aus dem Verlauf der Anlage

Solange das Modell die Anlage verfolgt, legt der Zwilling alle 15 Minuten Anlagenzeit eine Kopie des Modells im Ordner `snapshots` des Historians ab, für 7 Tage. **Trainingsübung...** (*Training exercise...*) im Reiter Verlauf (*History*) macht aus dem gezeigten Zeitraum eine Übung des Bedienertrainings (*Operator Training*): Es nimmt die Kopie unmittelbar vor dem Zeitraum, versetzt die Regler wieder in die Betriebsarten, die sie in der Anlage hatten, und fügt ein Szenario hinzu, das von diesem Zustand ausgeht. Das Szenario spielt die Eingänge der Anlage (Zuläufe, Ventile und die anderen Eingangs-Tags) und die nachgeführten Parameter so ab, wie sie aufgezeichnet wurden, sodass sich die verdeckte Störung in der Übung so entwickelt wie in der Anlage, und die Alarme des Zeitraums werden zu Zielen, die zu vermeiden sind. Die Sollwerte, die Betriebsarten und die Ausgänge der Regler bleiben beim Trainee: Die Änderungen, die die Bediener in der Anlage vorgenommen haben, gehen stattdessen in die erwartete Reaktion des Szenarios ein, und die Beschreibung, die der Instruktor liest, nennt die verdeckte Störung. Ein zweites DWSIM ohne Fenster erstellt die Datei, wie bei der Prognose.

Wenn der Zeitraum vor der ersten Kopie beginnt, beginnt die Übung bei der ersten Kopie. Die Einstellungen der Kopien stehen im Abschnitt `Training` der Einstellungsdatei des Zwillings (**Exportieren...** (*Export...*) und **Importieren...** (*Import...*) auf dem ersten Reiter): `SnapshotMinutes`, `RetentionDays` und `Enabled`.

Bei der Beispielanlage fiel die Leistung des Nachkühlers in der virtuellen Anlage auf 68 % des Nennwertes. Der Zwilling erstellte eine Übung von 19 Minuten, die von einer Kopie ausgeht, die 2 Minuten vor der Störung angelegt wurde, und weil die Anlage in diesem Zeitraum in keinen Alarm ging, enthält das Szenario keine zu vermeidenden Ziele. Als die Übung lief, ohne dass jemand die Regler anfasste, kamen ihre Temperaturen auf 3.2 % (RMS) an die Aufzeichnung der Anlage heran, und die Durchflüsse, Füllstände und Drücke auf 2.5 %.

#### Der KI-Assistent und der Zwilling

Der KI-Assistent liest den Zwilling, während dieser läuft. Er listet die größten Residuen und die Datenqualität auf, erklärt den Ausrüstungszustand, liest den Verlauf, führt Prognosen und Was-wäre-wenn-Rechnungen aus, gleicht die Anlagendaten ab und nennt das Instrument, das zu prüfen ist, wenn der globale Test fehlschlägt, liest das letzte Optimum, liest die Werte zu einem Zeitpunkt der Vergangenheit oder der Prognose, listet die Wartungshinweise auf und erstellt aus einem Abschnitt des Verlaufs eine Trainingsübung. Wenn die Rückschreibregeln einen Tag erlauben, hinterlässt er eine Empfehlung mit ihrer Begründung, die eine Person anwenden kann, oder stellt das Optimum in den Reiter Rückschreiben in die Anlage (*Write-back*). Er vertraut nie einem Serverzertifikat, schaltet nie das Rückschreiben scharf und wendet nie einen Schreibvorgang an.

