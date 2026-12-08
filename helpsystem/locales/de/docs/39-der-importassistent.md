# Der Importassistent

Der Assistent ist wie der Assistent Neue Simulation (*New Simulation*) aufgebaut: Die Schritte sind links aufgelistet, und mit Zurück (*Back*) und Weiter (*Next*) wechseln Sie zwischen ihnen. Erst im letzten Schritt wird etwas erstellt.

#### Simulationsdatei

Wählen Sie die Datei mit **Durchsuchen** (*Browse*). Der Assistent zeigt, welcher Simulator und welche Version sie geschrieben hat und ob sie bereit zum Lesen ist. **Datei lesen** (*Read the file*) liest den Fall und bereitet die Konvertierung vor. Die Tabelle darunter listet auf, was der Reader und der Konverter zum Fall als Ganzem zu sagen haben: übersprungene Abschnitte, Komponenten ohne Treffer, angenommene Maßeinheiten.

Dieselbe Seite zeigt das Modell, mit dem der KI-Assistent antwortet, und einen Link zu dessen Einstellungen. Wenn **Ask the AI Assistant about what could not be converted** aktiviert ist, fragt der Importer den Assistenten nach den Elementen, die er offengelassen hat: eine Komponente, die er nicht zuordnen konnte, eine Berechnungsmethode ohne gesetztes Stoffdatenpaket, die Kinetik einer Reaktion, eine Einheit ohne Entsprechung. Die Antworten gehen als Vorschläge in die Konvertierung ein und werden in der Tabelle aufgeführt. Die Option ist aktiviert, wenn der Assistent auf ein Modell eingestellt ist, das nicht auf dem Rechner läuft; ein lokales Modell beantwortet diese Fragen selten gut.

#### Einheiten

Für jede Grundoperation der Quelle gibt es eine Zeile: ihren Namen, ihren Typ, was sie in DWSIM wird, den Stand der Konvertierung und die Anmerkungen. Lesen Sie die farbig markierten Anmerkungen der Zeilen: Sie sagen, was angenommen wurde und was nach dem Import geprüft oder von Hand eingestellt werden muss.

Deaktivieren Sie das Kontrollkästchen in der Spalte **Erstellen** (*Build*), um eine Einheit auszulassen. Das ist nützlich, wenn eine Einheit als problematisch bekannt ist oder wenn zunächst nur ein Teil eines großen Fließbildes importiert werden soll.

#### Ströme

Die Stoffströme, wo jeder herkommt und wohin er geht, sowie seine Temperatur, sein Druck und sein Molenstrom. Ein Zulauf zeigt, was die Quelle vorgibt. Die anderen Ströme zeigen, was die Quelle berechnet hat, wenn die Datei Ergebnisse enthält.

#### Thermodynamik

Die obere Tabelle ordnet die Komponenten der Quelle den Komponenten von DWSIM zu. Die meisten werden über ihre CAS-Nummer oder ihren Namen zugeordnet. Geben Sie für eine Komponente, die nicht zugeordnet wurde, ihren Namen in DWSIM oder ihre CAS-Nummer in die Zeile ein.

Die untere Tabelle zeigt das Stoffdatenpaket, das für die Berechnungsmethode der Quelle gewählt wurde. Wählen Sie ein anderes Paket in der Liste, um es zu ändern.

#### Erstellen

Wählen Sie, wo die DWSIM-Simulation gespeichert wird, und klicken Sie auf **Build and solve**. Die Tabelle zeigt das Ergebnis: wie viele Objekte erstellt wurden, ob sich das Fließbild lösen lässt, die Fehler des Lösers sowie die Temperatur und den Durchfluss der Ströme neben den Werten der Quelle.

Wenn **Versuchen, nicht lösbare Teile zu reparieren** (*Try to repair what does not solve*) aktiviert ist, unternimmt der Importer mehrere Versuche, bevor er das Ergebnis zeigt. Er kann das Fließbild neu zeichnen, wenn die Quelle keine brauchbare Zeichnung enthält, dem Löser mehr Zeit geben, einer Kolonne mehr Iterationen geben, den KI-Assistenten um eine Reparatur bitten und als letztes Mittel die Einheit auslassen, die fehlschlägt. Jeder Versuch wird aufgeführt, und der beste bleibt erhalten. Diese Reparaturen ändern nie Prozessdaten: Die Bedingungen eines Zulaufs und die Spezifikationen einer Einheit bleiben so, wie sie in der Quelle stehen. Wenn der Assistent eine davon für falsch hält, sagt er das in einem Vorschlag, der angezeigt wird und den Sie selbst übernehmen können.

**Fertig stellen** (*Finish*) schließt den Assistenten und öffnet die gespeicherte Simulation.

