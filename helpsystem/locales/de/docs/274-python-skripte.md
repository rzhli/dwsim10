# Python-Skripte

Das Skriptsystem von DWSIM erlaubt es dem Benutzer, Aufgaben zu automatisieren, die Berechnungslogik zu erweitern und über Python-Skripte programmgesteuert mit der Simulation zu interagieren. Skripte haben vollen Zugriff auf alle Objekte des Fließbilds, auf den Löser und auf die Simulationsumgebung.

Typische Anwendungen sind das Bearbeiten von Fließbildobjekten, Berechnungen mit Stoffdatenpaketen außerhalb der normalen Reihenfolge des Lösers, das Lesen von Daten aus externen Quellen, parametrische Studien, bei denen Eigenschaften zwischen den Aufrufen des Lösers variiert werden, sowie die Nachbearbeitung von Ergebnissen.

Die Skriptblöcke können mit Ereignissen im Fließbild verknüpft werden, d. h., sie können ausgeführt werden, wenn ein bestimmtes Objekt berechnet wird oder wenn bei der Berechnung ein Fehler auftritt. Ein Skript kann auch ausgeführt werden, wenn die Simulation geöffnet, geschlossen und gespeichert wird.




![Python-Skript-Verwaltung (Klassische Oberfläche)](images/screens67/pythonscripting.png)

*Python-Skript-Verwaltung (Klassische Oberfläche)*



#### Python-Interpreter

DWSIM verwendet zwei Python-Interpreter: **IronPython** und **Python.NET**.

IronPython ist eine .NET-Implementierung der Sprache Python, die direkt in DWSIM eingebettet ist. Es wird mit einer Standardbibliothek ausgeliefert, die Python 2.7 entspricht. Skripte können jedoch auch direkt auf die gesamte Klassenbibliothek des .NET Framework zugreifen (z. B. System.IO für Dateioperationen), was oft vorzuziehen ist.

Python.NET verbindet DWSIM mit einer Python-Installation auf Ihrem Rechner. Es führt Ihre Skripte mit dieser externen Python-Umgebung aus.

Falls Sie kein bestimmtes externes Python-Paket (z. B. NumPy, SciPy, TensorFlow, Matplotlib) benötigen, was der Hauptgrund für die Existenz des Interpreters Python.NET ist, ist IronPython die empfohlene Wahl, weil es deutlich schneller ausgeführt wird und enger in das interne Objektmodell von DWSIM integriert ist.

#### Interaktive IronPython-Konsole (Klassische Oberfläche)

Die interaktive IronPython-Konsole bietet eine REPL (Read-Eval-Print Loop) für die Interaktion mit dem Fließbild in Echtzeit. Benutzer können Parameter von Strömen oder Grundoperationen ändern, Berechnungen des Lösers auslösen und Ergebnisse interaktiv prüfen. Die Konsole ist besonders bei dynamischen Simulationen nützlich, weil sich Variablen ändern lassen, während der Integrator läuft, und weil die Auswirkung auf andere Variablen des Fließbilds sofort beobachtet werden kann.

**[Intellisense](https://en.wikipedia.org/wiki/Intelligent_code_completion#Visual_Studio)** steht in der interaktiven IronPython-Konsole zur Verfügung.




![Interaktive IronPython-Konsole (Klassische Oberfläche)](images/screens67/interactiveconsole.png)

*Interaktive IronPython-Konsole (Klassische Oberfläche)*



##### Verfügbare Funktionen







solve()



Fordert eine Berechnung des Fließbilds an.







save()



Speichert das aktuelle Fließbild in der Datei, die ihm derzeit zugeordnet ist.







apihelp()



Öffnet die Seite der API-Hilfe (*API Help*) in einem neuen Browserfenster.

##### Ändern von Objekteigenschaften

Wenn Sie aus der Konsole auf Objekte des Fließbilds zugreifen, entfernen Sie Leerzeichen und Unterstriche aus dem Objektnamen. Um zum Beispiel den Wert der Temperatur eines Stoffstroms (*Material Stream*) mit dem Namen *’MSTR-01*’ zu ändern, gehen Sie wie folgt vor:

    MSTR01.SetTemperature(400)

Damit wird die Temperatur von MSTR-01 auf 400 K gesetzt.

Sie können eine Stromvariable auch mit bestimmten Einheiten setzen, z. B.:

    MSTR01.SetPressure('10 bar')

Damit wird der Druck von MSTR-01 auf 10 bar bzw. 1000000 Pa gesetzt.

