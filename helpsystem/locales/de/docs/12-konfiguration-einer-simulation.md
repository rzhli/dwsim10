# Konfiguration einer Simulation

Um eine Simulation beziehungsweise ein Fließbild auszuführen, müssen Sie einige Komponenten hinzufügen, ein Stoffdatenpaket einrichten, dem Fließbild Objekte hinzufügen und sie entsprechend dem Prozessfluss miteinander verbinden.

Die ersten beiden erledigen Sie an einer von zwei Stellen. Der Assistent **Neue Simulation** (*New Simulation*) führt sie der Reihe nach durch, wenn eine Simulation erstellt wird, und das Fenster **Simulationseinstellungen** (*Simulation Settings*), das Sie über Bearbeiten \> Simulationseinstellungen (*Edit \> Simulation Settings*) oder mit Alt+M öffnen, enthält dieselben Einstellungen dauerhaft, und dort ändern Sie sie anschließend. Der Assistent stellt die Simulation fertig, wenn Sie auf Fertig stellen (*Finish*) klicken, und Abbrechen (*Cancel*) macht rückgängig, was er getan hat. Das Fenster Simulationseinstellungen hat keine Schaltfläche OK: Jede Änderung darin wird in die Simulation geschrieben, sobald sie vorgenommen wird.

Die Schritte des Assistenten sind an seinem linken Rand aufgelistet: Ausgangspunkt (*Starting Point*), Prozess (*Process*, wenn Sie mit einem Prozess aus dem Katalog beginnen), Komponenten (*Compounds*), Reaktionen (*Reactions*, wenn DWSIM Reaktionen zwischen den Komponenten findet), Stoffdatenpaket (*Property Package*) sowie Einheiten und Optionen (*Units and Options*). Das Fenster Simulationseinstellungen stellt dasselbe Material als Registerkarten dar: Komponenten, Thermodynamik (*Thermodynamics*), Reaktionen, Massen- und Energiebilanzen (*Mass and Energy Balances*), Einheitensystem (*System of Units*), Verhalten (*Behavior*), Objekteigenschaften (*Object Properties*) und Details.

#### Prozess {#sec:process-catalog}

Der Schritt **Prozess** (*Process*) lässt DWSIM die Simulation für einen typischen Prozess einrichten. Er erscheint, wenn Sie im Schritt Ausgangspunkt (*Starting Point*) die Option **Ein Prozess aus dem Katalog** (*A Process of the Catalog*) wählen. Mit **Leere Simulation** (*Blank Simulation*) wählen Sie die Komponenten, das Stoffdatenpaket und die Reaktionen in den nächsten Schritten selbst.

Um ihn zu verwenden, wählen Sie in der Liste über den Prozessen eine Branche (oder lassen Sie **Alle Branchen** (*All industries*) ausgewählt) und in der Liste einen Prozess. Das Suchfeld findet einen Prozess anhand seines Namens, seiner Beschreibung, seiner Komponenten oder seiner Branche. Der Bereich auf der rechten Seite beschreibt den Prozess und listet seine Komponenten, sein Stoffdatenpaket, seine Reaktionen, sein Einheitensystem und sein Ausgangsfließbild auf. Ein Prozess, der eine Patreon-Grundoperation oder ein Patreon-Stoffdatenpaket benötigt, zeigt dasselbe Stufenabzeichen (L1, L2 oder L3) wie die Objektpalette.

Wenn Sie den Schritt verlassen, fügt DWSIM die Komponenten, das Stoffdatenpaket und die Reaktionen des Prozesses zur Simulation hinzu, legt ihr Einheitensystem fest und speichert den Prozesstyp und die Schlüsselkomponenten in den Metadaten der Simulation. Die nächsten Schritte zeigen, was hinzugefügt wurde, und Sie können alles davon ändern. Wenn Sie zurückgehen und einen anderen Prozess wählen, wird das, was der erste hinzugefügt hat, wieder entfernt, und wenn Sie auf Abbrechen (*Cancel*) klicken, wird alles davon entfernt.

Unter der Liste legt **Wenn Sie auf Fertig stellen klicken** (*When you click Finish*) fest, was am Ende des Assistenten geschieht:

- **Fließbild leer lassen (*Leave the flowsheet empty*):** Der Assistent fügt dem Fließbild kein Objekt hinzu. Dies ist die Standardeinstellung für einen Prozess, der kein Ausgangsfließbild hat.

- **Ausgangsfließbild erstellen (*Build the starting flowsheet*):** Der Assistent fügt die Zulaufströme, die wichtigsten Grundoperationen und ihre Verbindungen hinzu, mit Spezifikationen, die das Fließbild so, wie es ist, lösbar machen, und ordnet sie an. Dies ist die Standardeinstellung für einen Prozess, der ein Ausgangsfließbild hat. Die Zulaufzusammensetzungen und die Spezifikationen sind nur ein Ausgangspunkt: Prüfen Sie sie an Ihrem eigenen Prozess, bevor Sie die Ergebnisse verwenden.

- **Den KI-Assistenten darum bitten (*Ask the AI Assistant for it*):** Der Assistent sendet den Prozess an den DWSIM-Assistenten (*DWSIM Assistant*), der ein Ausgangsfließbild erstellt. Diese Option erscheint, wenn der DWSIM-Assistent installiert ist.

Einige Prozesse, wie das Kraft-Zellstoffwerk oder die Bayer-Tonerderaffinerie, werden nur als fertige Simulationen angeboten. Der Bereich eines solchen Prozesses weist darauf hin, und seine Simulationen befinden sich auf der Seite Beispiele und Fälle (*Examples and Cases*) des Startbildschirms.

Die Prozesse stammen aus Katalogdateien, die in DWSIM eingebaut sind. Sie können eigene Prozesse hinzufügen oder einen eingebauten Prozess mit derselben ID ersetzen, indem Sie Katalogdateien (JSON) in den Ordner Process Catalog von DWSIM Application Data in Ihrem Ordner Dokumente legen.



<a id="fig:newsim-process-cp"></a>
![<span id="fig:newsim-process-cp" data-label="fig:newsim-process-cp"></span>Der Schritt Prozess des Assistenten Neue Simulation (<em>New Simulation</em>).](images/screens111/newsim_process_cp.png)

*Abbildung 1: <span id="fig:newsim-process-cp" data-label="fig:newsim-process-cp"></span>Der Schritt Prozess des Assistenten Neue Simulation (<em>New Simulation</em>).*



#### Komponenten

DWSIM benötigt zwei grundlegende Angaben, um eine Simulation korrekt zu starten. Die erste betrifft die verfügbaren Komponenten (englisch „components“ oder „compounds“).

Die Komponentenliste ist der Schritt **Komponenten** (*Compounds*) des Assistenten und die Registerkarte **Komponenten** des Fensters Simulationseinstellungen (*Simulation Settings*). Um der Simulation eine Komponente hinzuzufügen, suchen Sie sie mit dem Suchfeld und markieren Sie sie in der Liste. Um eine hinzugefügte Komponente zu entfernen, heben Sie ihre Markierung auf.

Komponenten, die nicht in den mit DWSIM ausgelieferten Datenbanken enthalten sind, können Sie mit den Werkzeugen im Menü **Extras** (***Tools***) erstellen oder importieren, die später in diesem Teil beschrieben werden.



<a id="fig:newsim-compounds-cp"></a>
![<span id="fig:newsim-compounds-cp" data-label="fig:newsim-compounds-cp"></span>Der Schritt Komponenten des Assistenten Neue Simulation (<em>New Simulation</em>).](images/screens111/newsim_compounds_cp.png)

*Abbildung 2: <span id="fig:newsim-compounds-cp" data-label="fig:newsim-compounds-cp"></span>Der Schritt Komponenten des Assistenten Neue Simulation (<em>New Simulation</em>).*



#### Stoffdatenpakete

Das Stoffdatenpaket (*Property Package*) besteht aus einer Reihe von Methoden und Modellen zur Berechnung der physikalischen und chemischen Eigenschaften der Stoffströme in der Simulation. Es setzt sich aus einem thermodynamischen Modell, nämlich einer Zustandsgleichung oder einem Hybridmodell, und aus Methoden zur Eigenschaftsberechnung zusammen, zum Beispiel für die Oberflächenspannung der flüssigen Phase.



<a id="fig:newsim-package-cp"></a>
![<span id="fig:newsim-package-cp" data-label="fig:newsim-package-cp"></span>Der Schritt Stoffdatenpaket des Assistenten Neue Simulation.](images/screens111/newsim_package_cp.png)

*Abbildung 3: <span id="fig:newsim-package-cp" data-label="fig:newsim-package-cp"></span>Der Schritt Stoffdatenpaket des Assistenten Neue Simulation.*



Stoffdatenpakete werden im Schritt **Stoffdatenpaket** (*Property Package*) des Assistenten und auf der Registerkarte **Thermodynamik** (*Thermodynamics*) des Fensters Simulationseinstellungen (*Simulation Settings*) hinzugefügt. Im Assistenten fügt ein Klick auf ein empfohlenes Paket oder eine Auswahl in der Liste der Simulation eine Kopie davon hinzu, und auf der Registerkarte Thermodynamik bewirkt eine Auswahl im Kombinationsfeld dasselbe. Dasselbe Paket kann mehrmals hinzugefügt werden, jedes Mal mit anderen Einstellungen.

Die hinzugefügten Pakete sind darunter in einem Raster aufgelistet, in dem der Name bearbeitet werden kann und jedes Paket geprüft, kopiert oder entfernt werden kann. **Konfigurieren** (***Configure***) öffnet den Editor des Stoffdatenpakets, dessen Registerkarten die folgenden sind:

- **Wechselwirkungsparameter** (***Interaction Parameters***) - die Binärparameter des Modells, nur für die Pakete angezeigt, die sie verwenden. Fehlende Paare können geschätzt oder aus experimentellen Daten regressiert werden.

- **Gleichgewichtsberechnungen** (***Equilibrium Calculations***) - das numerische Verfahren für die Berechnung der Phasengleichgewichte (Nested Loops, Inside-Out oder Gibbs-Minimierung), die Art des zu erzwingenden Gleichgewichts, das ausfallsichere Verfahren und die Konvergenztoleranzen.

- **Eigenschaftsberechnungen** (***Property Calculations***) - welche Korrelation für jede physikalische Eigenschaft verwendet wird.

- **Elektrolyt-Einstellungen** (***Electrolyte Settings***) - der Reaktionssatz und die Löser-Einstellungen der Elektrolyt-Pakete, nur für diese angezeigt.

- **Erweiterte Einstellungen** (***Advanced Settings***) - die Komponenten, die in die feste Phase gezwungen werden, und die Eigenschaftsüberschreibungen, die im Kapitel zur Python-Skripterstellung beschrieben sind.



<a id="fig:Viewing-Property-Packages"></a>
![<span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Hinzugefügte Stoffdatenpakete auf der Registerkarte Thermodynamik des Fensters Simulationseinstellungen.](images/screens102/Captura de tela 2026-08-21 101745.png)

*Abbildung 4: <span id="fig:Viewing-Property-Packages" data-label="fig:Viewing-Property-Packages"></span>Hinzugefügte Stoffdatenpakete auf der Registerkarte Thermodynamik des Fensters Simulationseinstellungen.*






![Der Editor des Stoffdatenpakets.](images/screens102/Captura de tela 2026-08-21 101759.png)

*Der Editor des Stoffdatenpakets.*



###### Mehrere Stoffdatenpakete

DWSIM erlaubt es, einer einzelnen Simulation mehrere Stoffdatenpakete hinzuzufügen (Abbildung [4](#fig:Viewing-Property-Packages)), die jeder Grundoperation und jedem Stoffstrom einzeln zugeordnet werden können.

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



