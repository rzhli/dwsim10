# Konfiguration einer Simulation

Um eine Simulation beziehungsweise ein Fließbild auszuführen, müssen Sie einige Komponenten hinzufügen, ein Stoffdatenpaket einrichten, dem Fließbild Objekte hinzufügen und sie entsprechend dem Prozessfluss miteinander verbinden.

Die ersten beiden Schritte erledigen Sie an einer von zwei Stellen. Der **Assistent für die Simulationseinrichtung** (***Simulation Setup Wizard***) führt sie der Reihe nach durch und erscheint von selbst, wenn eine Simulation erstellt wird. Das Fenster **Simulationseinstellungen** (***Simulation Settings***), das Sie über Bearbeiten \> Simulationseinstellungen oder mit Alt+M öffnen, enthält dieselben Einstellungen dauerhaft, und dort ändern Sie sie anschließend. Keines von beiden hat eine Schaltfläche OK: Jede Änderung wird in die Simulation geschrieben, sobald sie vorgenommen wird, sodass ein Assistent, der auf halbem Weg geschlossen wird, alles behält, was bereits eingegeben wurde.

Der Assistent hat neun Schritte, die an seinem linken Rand aufgelistet sind: Einführung, Prozesstyp, Komponenten, Reaktionen, Stoffdatenpakete, Einheitensystem, Verhalten, Rückgängig/Wiederholen und Details. Das Fenster Simulationseinstellungen stellt dasselbe Material als Registerkarten dar: Komponenten, Thermodynamik, Reaktionen, Massen- und Energiebilanzen (*Mass and Energy Balances*), Einheitensystem, Verhalten, Objekteigenschaften (*Object Properties*) und Details.

#### Prozesstyp (*Process Type*)

Der Schritt **Prozesstyp** (***Process Type***) lässt DWSIM die Simulation für einen typischen Prozess einrichten. Alles darin ist optional: **Leere Simulation** (***Blank Simulation***) ist ausgewählt, wenn sich der Schritt öffnet, und damit geht der Assistent weiter, wie er es immer getan hat, wobei die Komponenten, das Stoffdatenpaket und die Reaktionen in den nächsten Schritten von Hand gewählt werden.

Um ihn zu verwenden, wählen Sie links eine Branche (oder lassen Sie **Alle Branchen** (***All industries***) ausgewählt) und in der mittleren Liste einen Prozess. Das Suchfeld über der Liste findet einen Prozess anhand seines Namens, seiner Beschreibung, seiner Komponenten oder seiner Branche, und die Eingabetaste wählt den ersten gefundenen aus. Der Bereich auf der rechten Seite beschreibt den Prozess und listet seine Komponenten, sein Stoffdatenpaket, seine Reaktionen und sein Einheitensystem auf. Ein Prozess, der eine Patreon-Grundoperation oder ein Patreon-Stoffdatenpaket benötigt, zeigt dasselbe Stufenabzeichen (L1, L2 oder L3) wie die Objektpalette, mit einem Schloss, wenn die aktuelle Mitgliedschaft diese Stufe nicht enthält.

Wenn Sie den Schritt verlassen, fügt DWSIM die Komponenten, das Stoffdatenpaket und die Reaktionen des Prozesses zur Simulation hinzu, legt ihr Einheitensystem fest und speichert den Prozesstyp und die Schlüsselkomponenten in den Metadaten der Simulation. Die nächsten Schritte zeigen, was hinzugefügt wurde, und Sie können alles davon ändern. Wenn Sie zurückgehen und einen anderen Prozess wählen, wird das, was der erste hinzugefügt hat, wieder entfernt.

Am unteren Rand des Bereichs legt **Wenn Sie auf Fertig stellen klicken** (***When you click Finish***) fest, was am Ende des Assistenten geschieht:

- **Mit einem leeren Fließbild beginnen** (***Start with an empty flowsheet***) (die Standardeinstellung) lässt das Fließbild leer.

- **Das Start-Fließbild dieses Prozesses aufbauen** (***Build the starting flowsheet of this process***) fügt die Zulaufströme, die wichtigsten Grundoperationen und ihre Verbindungen hinzu, mit Spezifikationen, die das Fließbild so, wie es ist, lösbar machen, und ordnet sie an. Die Zulaufzusammensetzungen und die Spezifikationen sind nur ein Ausgangspunkt: Prüfen Sie sie an Ihrem eigenen Prozess, bevor Sie die Ergebnisse verwenden.

- **Den KI-Assistenten um ein Start-Fließbild bitten** (***Ask the AI Assistant for a starting flowsheet***) sendet den Prozess an den DWSIM-Assistenten (*DWSIM Assistant*), der eines aufbaut. Die Option wird angezeigt, wenn der Assistent installiert ist.

**Oder öffnen Sie eine fertige Simulation** (***Or open a ready-made simulation***) listet die Simulationen des Prozesses im Ordner der Beispiele und in der Fallbibliothek (*Case Library*) auf. **Öffnen** (***Open***) öffnet die ausgewählte Simulation anstelle der neuen Simulation (ein Fall der Fallbibliothek wird zuerst heruntergeladen), und die neue, leere Simulation wird geschlossen, ohne dass nach dem Speichern gefragt wird. Einige Prozesse, wie das Kraft-Zellstoffwerk oder die Bayer-Tonerderaffinerie, werden nur auf diese Weise angeboten.

Die Prozesse stammen aus Katalogdateien, die in DWSIM eingebaut sind. Sie können eigene Prozesse hinzufügen oder einen eingebauten Prozess mit derselben ID ersetzen, indem Sie Katalogdateien (JSON) in den Ordner Process Catalog von DWSIM Application Data in Ihrem Ordner Dokumente legen.




![Der Schritt Prozesstyp des Assistenten für die Simulationseinrichtung.](images/screens103/process_type.png)

*Der Schritt Prozesstyp des Assistenten für die Simulationseinrichtung.*



#### Komponenten

DWSIM benötigt zwei grundlegende Angaben, um eine Simulation korrekt zu starten. Die erste betrifft die verfügbaren Komponenten (englisch „components“ oder „compounds“).

Die Komponentenliste ist der Schritt **Komponenten** (***Compounds***) des Assistenten und die Registerkarte **Komponenten** des Fensters Simulationseinstellungen (*Simulation Settings*). Um der Simulation eine Komponente hinzuzufügen, suchen Sie sie mit dem Suchfeld und wählen Sie sie in der Liste aus. Um eine hinzugefügte Komponente zu entfernen, heben Sie einfach ihre Auswahl auf.

Komponenten, die nicht in den mit DWSIM ausgelieferten Datenbanken enthalten sind, können Sie mit den Werkzeugen im Menü **Extras** (***Tools***) erstellen oder importieren, die später in diesem Teil beschrieben werden.




![Auswahl einer Komponente mit dem Assistenten für die Simulationseinrichtung.](images/screens102/Captura de tela 2026-08-21 101638.png)

*Auswahl einer Komponente mit dem Assistenten für die Simulationseinrichtung.*



#### Stoffdatenpakete

Das Stoffdatenpaket (*Property Package*) besteht aus einer Reihe von Methoden und Modellen zur Berechnung der physikalischen und chemischen Eigenschaften der Stoffströme in der Simulation. Es setzt sich aus einem thermodynamischen Modell, nämlich einer Zustandsgleichung oder einem Hybridmodell, und aus Methoden zur Eigenschaftsberechnung zusammen, zum Beispiel für die Oberflächenspannung der flüssigen Phase.




![Auswahl eines Stoffdatenpakets mit dem Assistenten für die Simulationseinrichtung.](images/screens102/Captura de tela 2026-08-21 101720.png)

*Auswahl eines Stoffdatenpakets mit dem Assistenten für die Simulationseinrichtung.*



Stoffdatenpakete (*Property Packages*) werden im Schritt **Stoffdatenpakete** des Assistenten und auf der Registerkarte **Thermodynamik** (***Thermodynamics***) des Fensters Simulationseinstellungen hinzugefügt. Wenn Sie im Kombinationsfeld eines auswählen, wird der Simulation eine Kopie davon hinzugefügt. Dasselbe Paket kann mehrmals hinzugefügt werden, jedes Mal mit anderen Einstellungen.

Die hinzugefügten Pakete sind darunter in einem Raster aufgelistet, in dem der Name bearbeitet werden kann und jedes Paket geprüft, kopiert oder entfernt werden kann. **Konfigurieren** (***Configure***) öffnet den Editor des Stoffdatenpakets, dessen Registerkarten die folgenden sind:

- **Wechselwirkungsparameter** (***Interaction Parameters***) - die Binärparameter des Modells, nur für die Pakete angezeigt, die sie verwenden. Fehlende Paare können geschätzt oder aus experimentellen Daten regressiert werden.

- **Gleichgewichtsberechnungen** (***Equilibrium Calculations***) - das numerische Verfahren für die Berechnung der Phasengleichgewichte (Nested Loops, Inside-Out oder Gibbs-Minimierung), die Art des zu erzwingenden Gleichgewichts, das ausfallsichere Verfahren und die Konvergenztoleranzen.

- **Eigenschaftsberechnungen** (***Property Calculations***) - welche Korrelation für jede physikalische Eigenschaft verwendet wird.

- **Elektrolyt-Einstellungen** (***Electrolyte Settings***) - der Reaktionssatz und die Löser-Einstellungen der Elektrolyt-Pakete, nur für diese angezeigt.

- **Erweiterte Einstellungen** (***Advanced Settings***) - die Komponenten, die in die feste Phase gezwungen werden, und die Eigenschaftsüberschreibungen, die im Kapitel zur Python-Skripterstellung beschrieben sind.



<a id="fig:Viewing-Property-Packages"></a>
![<span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Hinzugefügte Stoffdatenpakete auf der Registerkarte Thermodynamik des Fensters Simulationseinstellungen.](images/screens102/Captura de tela 2026-08-21 101745.png)

*Abbildung 1: <span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Hinzugefügte Stoffdatenpakete auf der Registerkarte Thermodynamik des Fensters Simulationseinstellungen.*






![Der Editor des Stoffdatenpakets.](images/screens102/Captura de tela 2026-08-21 101759.png)

*Der Editor des Stoffdatenpakets.*



###### Mehrere Stoffdatenpakete

DWSIM erlaubt es, einer einzelnen Simulation mehrere Stoffdatenpakete hinzuzufügen (Abbildung [1](#fig:Viewing-Property-Packages)), die jeder Grundoperation und jedem Stoffstrom einzeln zugeordnet werden können.

###### Gleichgewichtsberechnung in eindeutig definierten Strömen überspringen

Weist den Fließbildlöser an, Mehrarbeit zu vermeiden und die Gleichgewichtsberechnungen in Stoffströmen zu überspringen, die an bestimmte Anschlüsse wie die Austritte von Abscheidebehältern und Destillationskolonnen angeschlossen sind.

###### Phase des Stoffstroms erzwingen

Sie können die Gleichgewichtsphase für **alle** Stoffströme im Fließbild überschreiben, indem Sie diese Eigenschaft auf den gewünschten Wert setzen (*Dampf*, *Flüssigkeit* oder *Feststoff*). Der Standardwert ist *Nicht erzwingen*.

Wenn diese Eigenschaft auf einen der Phasennamen gesetzt ist (*Dampf*, *Flüssigkeit* oder *Feststoff*), wird die Gleichgewichtsberechnung für alle Stoffströme übergangen, und alle Komponenten werden mit derselben Zusammensetzung wie das Gemisch in die ausgewählte Phase gelegt.

#### Einheitensysteme

In DWSIM gibt es drei grundlegende Einheitensysteme: das **SI-System** (standardmäßig ausgewählt), das **CGS-System** und das **englische (imperiale) System**. Das verwendete Einheitensystem wählen Sie auf der Registerkarte **Einheitensystem** des Fensters Simulationseinstellungen aus, die außerdem die für jede Größe gewählte Einheit auflistet.




![Die Registerkarte Einheitensystem des Fensters Simulationseinstellungen.](images/screens102/Captura de tela 2026-08-21 101814.png)

*Die Registerkarte Einheitensystem des Fensters Simulationseinstellungen.*



Sie können auch ein benutzerdefiniertes Einheitensystem erstellen, und zwar über **Extras \> Einheitensysteme**. Ein neuer Satz beginnt als Kopie eines vorhandenen, und dann wird jeder Größe die gewünschte Einheit zugewiesen. Bedenken Sie, dass sich das Einheitensystem jederzeit während der Simulation ändern lässt: Jeder Wert auf dem Bildschirm wird sofort umgerechnet.




![Erstellen eines neuen Einheitensystems.](images/screens102/Captura de tela 2026-08-21 101826.png)

*Erstellen eines neuen Einheitensystems.*



