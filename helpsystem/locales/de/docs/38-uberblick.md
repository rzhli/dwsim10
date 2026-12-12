# Überblick

Der Simulationsimport liest einen Fall, der in einem anderen Prozesssimulator erstellt wurde, und baut in DWSIM dasselbe Fließbild auf: die Komponenten, das Stoffdatenpaket, die Ströme mit ihren Bedingungen, die Grundoperationen mit ihren Spezifikationen und die Verbindungen zwischen ihnen. Danach löst er das Fließbild und vergleicht, wenn die Quelldatei Ergebnisse enthält, die beiden Lösungen Strom für Strom.

Der Import gehört zur Patreon-Edition und steht jeder Mitgliedschaftsstufe offen. Er ist der Eintrag **Dateien aus anderen Prozesssimulatoren importieren** (*Import files from other process simulators*) im Menü **Datei** (*File*), sowohl in der klassischen als auch in der plattformübergreifenden Oberfläche. In der plattformübergreifenden Oberfläche gehört das Menü zum Simulationsfenster, sodass der Eintrag erscheint, sobald ein Fließbild geöffnet ist.

Der Import liest die Dateien selbst. Er wurde ohne die Programmierschnittstelle (API) eines der anderen Programme gebaut und braucht keines von ihnen auf dem Rechner installiert. Die Namen der Simulatoren sind Marken ihrer Eigentümer.

#### Dateien, die importiert werden können







| **Simulator** | **Datei** | **So erhält man sie** |
|:---|:---|:---|
| Aspen Plus | `.bkp` | Speichern Sie den Fall in Aspen Plus als Backup-Datei. Das Dokumentformat (`.apw`) ist binär und muss zuerst als Backup exportiert werden. |
| Aspen HYSYS | `.xml` | Speichern Sie den Fall in HYSYS als XML. Das Fallformat (`.hsc`) ist binär und muss zuerst als XML gespeichert werden. |
| AVEVA Process Simulation | `.simx` | Die Simulationsdatei, wie sie ist. |
| CHEMCAD | `.cc7`, `.xlsx` | Die Simulationsdatei von CHEMCAD 7, wie sie ist. Bei CHEMCAD 8 und NXT, deren Simulationsdatei (`.ccsim`) nicht gelesen werden kann, senden Sie den Bericht der Simulation mit der Topologie, der Thermodynamik, den Zusammenfassungen der Apparate und den Zusammensetzungen der Ströme nach Excel und importieren Sie die Arbeitsmappe. |
| COCO (COFE) | `.fsd` | Das Fließbilddokument, wie es ist. |
| PRO/II | `.prz`, `.inp` | Das Archiv des Falls, das seine Schlüsselwortdatei enthält, oder die aus PRO/II exportierte Schlüsselwortdatei. |



Der Import erkennt das Format am Inhalt der Datei, sodass eine umbenannte Datei trotzdem erkannt wird. Wenn eine Datei von einem bekannten Programm stammt und nicht so gelesen werden kann, wie sie ist, sagt die erste Seite des Assistenten, wie sie zu exportieren ist.

#### Was eine Konvertierung liefert

Ein konvertierter Fall ist eine gewöhnliche DWSIM-Simulation, die als `.dwxmz`- Datei gespeichert wird. Die Quelldatei wird nicht verändert. Jede Entscheidung der Konvertierung wird angezeigt, bevor etwas aufgebaut wird, mit einem von vier Zuständen:

Konvertiert:  
Die Einheit hat in DWSIM eine direkte Entsprechung und übernimmt die Spezifikation der Quelle unverändert.

Näherung:  
Die Einheit wurde mit einem Unterschied konvertiert, den die Anmerkungen erklären, zum Beispiel eine modifizierte Zustandsgleichung, die durch die Standardgleichung ersetzt wurde, oder eine Spezifikation, die aus den gelösten Strömen der Quelle übernommen wurde.

Vorgeschlagen:  
Die Wahl stammt vom KI-Assistenten und ist zu prüfen.

Nicht konvertiert:  
DWSIM hat für die Einheit keine Entsprechung, oder ihre Spezifikation konnte nicht übersetzt werden. Ein Platzhalter tritt an ihre Stelle.

Eine Einheit, die als Platzhalter bleibt, wird nicht berechnet. Die Ströme, die sie verlassen, behalten die Werte, die die Quelldatei für sie hat, sodass der Rest des Fließbilds trotzdem aufgebaut und gelöst werden kann.

