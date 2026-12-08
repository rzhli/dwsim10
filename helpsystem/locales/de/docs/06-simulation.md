# Simulation

#### Benutzeroberfläche

Wenn Sie eine Simulation erstellen, mit der Karte Neue Simulation (*New Simulation*) des Startbildschirms oder mit dem Menü Datei (*File*), öffnet DWSIM darüber den Assistenten **Neue Simulation** (Abschnitt [Assistent Neue Simulation](#sec:new-simulation-wizard)). Die Einstellungen, die der Assistent schreibt, bleiben im **Konfigurationsfenster** (Abbildung [3](#fig:figura-config)) erhalten, wo Sie sie jederzeit ändern können. Das Konfigurationsfenster hat die folgenden Registerkarten:

- ***Komponenten* -** Hinzufügen oder Entfernen von Komponenten der Simulation sowie Werkzeuge für Erdölfraktionen (Pseudokomponenten).

- ***Grundlagen* -** Konfiguration des Stoffdatenpakets, Auswahl des Flash-Algorithmus für das Phasengleichgewicht und weitere erweiterte Einstellungen des thermodynamischen Modells.

- ***Einheitensystem* **(Systems of Units)** -** Verwaltung der Einheitensysteme.

- ***Verhalten*** - Optionen zur Steuerung bestimmter Verhaltensweisen der Fließbildumgebung.

- ***Objekteigenschaften*** - Festlegung der Objekteigenschaften, die in den schwebenden Tabellen des Fließbildes angezeigt werden.

- ***Information* -** Informationen zur Simulation (Titel, Autor und Beschreibung), Zahlenformatierung und Passworteinstellungen.

#### Assistent Neue Simulation {#sec:new-simulation-wizard}

Der Assistent Neue Simulation (*New Simulation*) richtet eine neue Simulation in wenigen Schritten ein, die auf seiner linken Seite aufgelistet sind (Abbildung [1](#fig:newsim-start)). Mit Zurück (*Back*) und Weiter (*Next*) wechseln Sie zwischen den Schritten, und Sie können auf einen Schritt klicken, den Sie bereits besucht haben, um zu ihm zurückzukehren. Wenn Sie auf **Fertig stellen** (*Finish*) klicken, stellt der Assistent die Simulation fertig. Wenn Sie auf **Abbrechen** (*Cancel*) klicken, macht der Assistent rückgängig, was er getan hat, und die Simulation bleibt so, wie sie vor dem Öffnen des Assistenten war. Die Klassische und die Plattformübergreifende Oberfläche zeigen denselben Assistenten mit denselben Schritten.



<a id="fig:newsim-start"></a>
![<span id="fig:newsim-start" data-label="fig:newsim-start"></span>Der Schritt Ausgangspunkt (<em>Starting Point</em>) des Assistenten Neue Simulation.](images/screens111/newsim_start.png)

*Abbildung 1: <span id="fig:newsim-start" data-label="fig:newsim-start"></span>Der Schritt Ausgangspunkt (<em>Starting Point</em>) des Assistenten Neue Simulation.*



Die Schritte sind die folgenden:

- **Ausgangspunkt:** Sie beginnen mit einer leeren Simulation, mit einem Prozess aus dem Katalog oder mit einem fertigen Beispiel. Wenn Sie ein Beispiel wählen, schließt der Assistent die neue Simulation, und der Startbildschirm zeigt seine Seite Beispiele und Fälle (*Examples and Cases*) an. Diese Option erscheint, wenn die neue Simulation die einzige geöffnete Simulation ist. Wenn der KI-Assistent installiert ist, können Sie ihm auch den Prozess beschreiben, und der KI-Assistent erstellt die Simulation aus Ihrer Beschreibung.

- **Prozess (*Process*):** Dieser Schritt erscheint, wenn Sie mit einem Prozess aus dem Katalog beginnen. Sie wählen eine Branche und einen Prozess, oder Sie finden den Prozess mit dem Suchfeld, und der Bereich auf der rechten Seite beschreibt ihn und listet seine Komponenten, sein Stoffdatenpaket, seine Reaktionen, sein Einheitensystem und sein Ausgangsfließbild auf. Unter der Liste legt **Wenn Sie auf Fertig stellen klicken** (*When you click Finish*) fest, ob der Assistent das Fließbild leer lässt, das Ausgangsfließbild des Prozesses erstellt oder den KI-Assistenten bittet, es zu erstellen. Der Unterabschnitt Prozess von „Konfiguration einer Simulation“ im Teil über die Plattformübergreifende Oberfläche beschreibt diesen Schritt im Detail (Abschnitt [Prozess](12-konfiguration-einer-simulation.md#sec:process-catalog)).

- **Komponenten (*Compounds*):** Sie markieren die Komponenten der Simulation. Das Suchfeld findet eine Komponente anhand ihres Namens, ihrer Formel oder ihrer CAS-Nummer, und die Eingabetaste markiert das erste Ergebnis. **Eigenschaften anzeigen** (*Show the Properties*) zeigt die Daten der ausgewählten Komponente an. **Aus anderen Quellen hinzufügen** (*Add From Other Sources*) fügt Komponenten aus den Bibliotheken Thermo und Chemicals, aus Online-Quellen, aus einer JSON-Datei oder aus dem lokalen ThermoData-Index hinzu, erstellt Erdölfraktionen und erstellt eine Komponente aus UNIFAC-Gruppen. Wenn Sie mit einem Prozess beginnen, sind seine Komponenten bereits markiert.

- **Reaktionen (*Reactions*):** Dieser Schritt erscheint nur, wenn DWSIM in seiner Bibliothek von Verbrennungsreaktionen, kinetischen, katalytischen und Säure-Base-Reaktionen sowie Fällungsreaktionen Reaktionen zwischen den gewählten Komponenten findet. Sie markieren die Reaktionen, die die Simulation benötigt, und wenn Sie auf Fertig stellen klicken, fügt der Assistent sie dem Standard-Reaktionssatz hinzu.

- **Stoffdatenpaket (*Property Package*):** Der Assistent empfiehlt bis zu drei Stoffdatenpakete für die gewählten Komponenten, jeweils mit dem Grund für die Wahl (Abbildung [2](#fig:newsim-package)), und die Liste darunter enthält alle anderen Pakete. Wenn Sie auf eine Empfehlung klicken oder ein Paket aus der Liste wählen, fügt der Assistent es der Tabelle der Stoffdatenpakete der Simulation hinzu, wo Sie es umbenennen, konfigurieren oder entfernen können. **Phasen im Flash** (*Phases in the flash*) legt die Phasen fest, die der Flash berechnet.

- **Einheiten und Optionen (*Units and Options*):** Sie wählen das Einheitensystem, und Sie können es bearbeiten oder ein neues erstellen. Der Schritt legt außerdem fest, wie sich DWSIM verhält, während Sie das Fließbild aufbauen (Bearbeiten eines Objekts mit einem Doppelklick, intelligentes Lösen, ausfallsicherer Flash, Rückgängig und Wiederholen), und er legt den Namen der Simulation und die Zahlenformate fest.



<a id="fig:newsim-package"></a>
![<span id="fig:newsim-package" data-label="fig:newsim-package"></span>Der Schritt Stoffdatenpaket des Assistenten Neue Simulation.](images/screens111/newsim_package.png)

*Abbildung 2: <span id="fig:newsim-package" data-label="fig:newsim-package"></span>Der Schritt Stoffdatenpaket des Assistenten Neue Simulation.*



Die Empfehlung folgt einfachen Regeln für die Komponenten. Zum Beispiel erhält Wasser allein die Dampftafeln, Salze oder Ionen in Wasser erhalten ein Elektrolyt-Stoffdatenpaket, Kohlenwasserstoffe mit leichten Gasen erhalten eine kubische Zustandsgleichung, und polare Komponenten erhalten ein Aktivitätskoeffizientenmodell. Wenn ein empfohlenes Paket nicht installiert ist, überspringt der Assistent es.

Wenn Sie auf **Fertig stellen** klicken, fügt der Assistent die Komponenten, die Stoffdatenpakete und die Reaktionen zur Simulation hinzu, legt die Einheiten und die Optionen fest und erstellt das Ausgangsfließbild, falls Sie es angefordert haben. Alles, was der Assistent festlegt, können Sie anschließend im Konfigurationsfenster ändern.

#### Konfiguration



<a id="fig:figura-config"></a>
![<span id="fig:figura-config" data-label="fig:figura-config"></span>Konfigurationsfenster der Simulation.](images/screens84/1.png)

*Abbildung 3: <span id="fig:figura-config" data-label="fig:figura-config"></span>Konfigurationsfenster der Simulation.*



Das Konfigurationsfenster der Simulation (Abbildung [3](#fig:figura-config)) ist die Oberfläche, in der alle Funktionen zur Konfiguration und Anpassung einer Simulation in DWSIM zu finden sind. In diesem Fenster kann der Benutzer unter anderem die Komponenten der Simulation, das Stoffdatenpaket (thermodynamisches Modell), die Reaktionsumgebung, das Einheitensystem und das Zahlenformat konfigurieren.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">Das Konfigurationsfenster der Simulation kann jederzeit geöffnet werden, wenn eine Simulation in DWSIM geöffnet ist. Die Änderungen, die Sie darin vornehmen, wirken sich sofort auf die Simulation aus.</span> |
> |:---|:--:|

##### Komponenten

DWSIM benötigt zwei grundlegende Angaben, um eine Simulation korrekt zu starten. Die erste betrifft die verfügbaren ***Komponenten*** (***Components***). DWSIM wird mit sechs Standard-Komponentendatenbanken ausgeliefert (DWSIM, ChemSep, Biodiesel, CoolProp, ChEDL und Electrolytes), die zusammen mehr als 1500 Komponenten für Ihre Simulation bieten.

Um der Simulation eine Komponente hinzuzufügen, wählen Sie sie in der Liste auf der linken Seite aus und klicken auf **Hinzufügen \>** (*Add \>*). Um eine hinzugefügte Komponente zu entfernen, wählen Sie sie in der Liste auf der rechten Seite aus und klicken auf **\< Entfernen** (*\< Remove*). Um die Daten einer Komponente aus einer Liste anzuzeigen, klicken Sie auf die entsprechende Schaltfläche **Daten anzeigen** (*View Data*).

DWSIM kann außerdem vollständige Komponentendaten aus **Online-Quellen** (*Online Sources*) oder aus **JSON-Dateien** importieren, und zwar über das Menü Aus anderen Quellen hinzufügen (*Add From Other Sources*) des Assistenten Neue Simulation (*New Simulation*) oder über die Schaltflächen des Bereichs Simulationseinstellungen (*Simulation Settings*). Wenn Sie in diesen Quellen eine Komponente mit einem Mindestsatz an Daten finden, können Sie sie ohne weitere Schritte direkt zur Simulation hinzufügen.

**JSON**-**Dateien** werden aus dem Komponenten-Editor (*Compound Creator*) oder aus dem Werkzeug Pure Compound Property Viewer exportiert.

##### Grundlagen

###### Stoffdatenpakete

Das Stoffdatenpaket (*Property Package*) besteht aus einer Reihe von Methoden und Modellen zur Berechnung der physikalischen und chemischen Eigenschaften der Stoffströme in der Simulation. Es setzt sich aus einem thermodynamischen Modell, nämlich einer Zustandsgleichung oder einem Hybridmodell, und aus Methoden zur Eigenschaftsberechnung zusammen, zum Beispiel für die Oberflächenspannung der flüssigen Phase. Abbildung [4](#fig:figura-PP) zeigt die Oberfläche zur Konfiguration des Stoffdatenpakets.

DWSIM erlaubt es, einer einzelnen Simulation mehrere Stoffdatenpakete hinzuzufügen. Die Stoffdatenpakete können jeder Grundoperation und jedem Stoffstrom einzeln zugeordnet werden. Jedes Stoffdatenpaket hat eigene Einstellungen, auch wenn zwei oder mehr Pakete vom selben Typ sind.



<a id="fig:figura-PP"></a>
![<span id="fig:figura-PP" data-label="fig:figura-PP"></span>Oberfläche zur Konfiguration des Stoffdatenpakets.](images/screens100/16.png)

*Abbildung 4: <span id="fig:figura-PP" data-label="fig:figura-PP"></span>Oberfläche zur Konfiguration des Stoffdatenpakets.*



Wenn das ausgewählte Stoffdatenpaket eine editierbare Eigenschaft hat, wird die Schaltfläche „Konfigurieren“ anklickbar, und der Benutzer kann darauf klicken, um das Konfigurationsfenster des Stoffdatenpakets anzuzeigen.



<a id="fig:figura-PP3"></a>
![<span id="fig:figura-PP3" data-label="fig:figura-PP3"></span>Konfigurationsfenster des Stoffdatenpakets (1).](images/screens64/ppconfig_new1.png)

*Abbildung 5: <span id="fig:figura-PP3" data-label="fig:figura-PP3"></span>Konfigurationsfenster des Stoffdatenpakets (1).*



###### Konfigurationsoptionen des Stoffdatenpakets

Einige Stoffdatenpakete haben zusätzliche Konfigurationsoptionen, damit der Benutzer die thermodynamischen Berechnungen genauer steuern kann. Es sind die folgenden:

- *Korrektur durch Peneloux-Volumentranslation verwenden (nur PR/SRK-Zustandsgleichungen)*

Diese Option steht für die Stoffdatenpakete PR und SRK zur Verfügung. Sie korrigiert die mit der Zustandsgleichung berechneten Dichten durch einen Korrekturfaktor, den *Volumentranslationskoeffizienten*. Diese Option wirkt nur, wenn die Zustandsgleichung als Berechnungsmethode für die Flüssigkeitsdichte ausgewählt ist.

- *Maximale Salinitätsgrenze ignorieren (nur Stoffdatenpaket IAPWS-08-Meerwasser)*

Ignoriert den maximal unterstützten Salinitätswert (0.12 kg/kg) bei den Berechnungen und zeigt keine Warnungen an. Verwenden Sie 0, um diese Option zu deaktivieren, und 1, um sie zu aktivieren. Wenn die Option aktiviert ist, wird die berechnete Salinität ohne weitere Prüfung direkt an die Routinen zur Eigenschaftsberechnung übergeben. Wenn sie deaktiviert ist, wird der Maximalwert von 0.12 verwendet, falls die berechnete Salinität höher ist, und im Meldungsfenster des Fließbildes wird eine Warnung angezeigt.

- *Siede- und Taupunkte bei den Strombedingungen berechnen*

Aktivieren Sie dieses Kontrollkästchen, wenn DWSIM die Siede- und Taupunkte bei den Bedingungen berechnen soll, die an jedem Stoffstrom vorgegeben sind. Die berechneten Werte werden nur angezeigt, wenn der Strom im Dampf-Flüssig-Gleichgewicht vorliegt. Die Berechnungen sind nicht besonders schnell, verwenden Sie diese Option also mit Vorsicht und nur, wenn es nötig ist.

###### Einstellungen der Flash-Berechnung (Gleichgewichtsberechnung) des Stoffdatenpakets



<a id="fig:figura-PP3-1"></a>
![<span id="fig:figura-PP3-1" data-label="fig:figura-PP3-1"></span>Einstellungen der Gleichgewichtsberechnung (<em>Equilibrium Calculation Settings</em>) des Stoffdatenpakets.](images/screens84/3.png)

*Abbildung 6: <span id="fig:figura-PP3-1" data-label="fig:figura-PP3-1"></span>Einstellungen der Gleichgewichtsberechnung (<em>Equilibrium Calculation Settings</em>) des Stoffdatenpakets.*



- ***Art der Phasengleichgewichtsberechnung***

Die Standardberechnungsart berücksichtigt eine Dampfphase und zwei flüssige Phasen. Aktivieren Sie das Kontrollkästchen „Feststoffe behandeln“, um im Standardmodus der Gleichgewichtsberechnung auch die feste Phase einzubeziehen.

Ändern Sie diese Einstellung auf einen anderen Wert, wenn die Standardeinstellung in der Simulation zu Konvergenzfehlern führt.

- ***Numerisches Verfahren***

Zur Berechnung der Phasengleichgewichte können Sie zwischen drei Ansätzen wählen: Nested Loops (Standard), Inside-Out und Gibbs-Minimierung. Wenn ein externer Optimierer verfügbar ist, können Sie in der Dropdown-Liste „Externer Löser“ einen auswählen, der im Modus Gibbs-Minimierung verwendet wird.

- ***Ausfallsicheres Verfahren***

Wählen Sie einen ausfallsicheren Berechnungsmodus aus, der verwendet wird, wenn die Hauptberechnung des Phasengleichgewichts fehlschlägt. Sie können eine der folgenden Optionen auswählen:

1.  Rigorous VLE: führt eine Dampf-Flüssig-Gleichgewichtsberechnung mit dem aktuell ausgewählten Stoffdatenpaket durch.

2.  Ideal VLE: führt eine Dampf-Flüssig-Gleichgewichtsberechnung mit dem Stoffdatenpaket Raoultsches Gesetz durch.

3.  Do Not Calculate Equilibrium: führt keine Gleichgewichtsberechnung durch.

4.  Throw error/exception: Das war das Standardverhalten in älteren DWSIM-Versionen.

- ***Druck-Enthalpie-Flash-Berechnungen (PH) erzwingen***

Wenn diese Option aktiviert ist, werden alle Anforderungen von Grundoperationen für Druck-Temperatur-Flashes durch Druck-Enthalpie-Flashes ersetzt.

- ***Ergebnisse der Gleichgewichts-Flash-Berechnung validieren***

Wenn diese Option aktiviert ist, prüft DWSIM die freie Enthalpie (Gibbs-Energie) der Mischung vor und nach der Gleichgewichts-Flash-Berechnung. Wenn die Gibbs-Energie nach der Berechnung *zunimmt* (sie sollte bei einer Phasenaufspaltung immer *abnehmen*), wird eine Fehlermeldung angezeigt und die Berechnung des Fließbildes wird abgebrochen.

- ***Nach den Gleichgewichtsberechnungen einen Algorithmus zur Phasenidentifizierung anwenden***

Aktivieren Sie diese Option, um nach Abschluss der Gleichgewichtsberechnung auf jede Phase einen Identifizierungsalgorithmus anzuwenden. Das kann nützlich sein für überkritische Komponenten, die sich bei hohen Drücken und Temperaturen wie eine Flüssigkeit verhalten, und für besondere Gemische, die bei niedrigen Temperaturen ein Flüssig-Flüssig-Gleichgewicht zeigen, von den Flash-Algorithmen aber fälschlich als Dampf-Flüssig-Gleichgewicht identifiziert werden.

Weitere Informationen zum Algorithmus zur Phasenidentifizierung finden Sie im Wiki von DWSIM.

###### Erzwungene Feststoffe

Verwenden Sie die Option „Erzwungene Feststoffe“, um die Komponenten festzulegen, die sich immer in der festen Phase befinden.

###### Eigenschaftsüberschreibungen

Seit DWSIM Version 5.1 können Sie die berechneten Phaseneigenschaften über Python-Skripte überschreiben. Das kann nützlich sein, wenn die berechnete Eigenschaft weit vom erwarteten Wert entfernt liegt oder wenn Sie bei der Berechnung der Eigenschaften gemischter Phasen erweiterte Mischungsregeln einbeziehen müssen.

Weitere Informationen finden Sie auf der Seite [Overriding Calculated Properties](https://dwsim.inforside.com.br/wiki/index.php?title=Overriding_Calculated_Properties) im Wiki.

###### Leitfaden zur Auswahl des Stoffdatenpakets

Die meisten thermodynamischen Modelle haben binäre Wechselwirkungsparameter, die an experimentelle Daten angepasst sind. Prüfen Sie immer, ob das ausgewählte thermodynamische Modell, falls erforderlich, Wechselwirkungsparameter für die Komponenten der Simulation hat. Um die Liste der Wechselwirkungsparameter anzuzeigen, öffnen Sie das Konfigurationsfenster des Stoffdatenpakets und wechseln Sie zur Registerkarte Wechselwirkungsparameter.

Wann immer es möglich ist, sollten Sie entweder experimentelle Daten verwenden, um die vorhergesagten Eigenschaften zu prüfen, oder mit diesen Daten geeignete thermodynamische Modelle anpassen. DWSIM hat ein Werkzeug, mit dem Sie experimentelle Daten regressieren und binäre Wechselwirkungsparameter für verschiedene thermodynamische Modelle berechnen können.

###### Unpolare Gase bei niedrigen Drücken (\< 10 atm) {#unpolare-gase-bei-niedrigen-drücken-10-atm}

Verwenden Sie das Stoffdatenpaket Raoultsches Gesetz. Es nimmt an, dass beide Phasen (Gas und Flüssigkeit) ideal sind.

###### Unpolare Gase bei hohen Drücken (\> 10 atm) {#unpolare-gase-bei-hohen-drücken-10-atm}

Verwenden Sie eines der Zustandsgleichungsmodelle wie Peng-Robinson, Soave-Redlich-Kwong und PRSV2.

###### Polare Gase bei hohen Drücken (\> 10 atm) {#polare-gase-bei-hohen-drücken-10-atm}

Verwenden Sie das Stoffdatenpaket PRSV2. Prüfen Sie, ob es die erforderlichen Parameter für Ihr System hat, da DWSIM für dieses Modell viele Parameter fehlen. Wenn es sie nicht hat, weichen Sie auf ein Zustandsgleichungsmodell wie PR oder SRK aus.

###### Systeme mit hohem Wasserstoffgehalt

Sie können das Modell von Chao-Seader, Grayson-Streed oder Lee-Kesler-Plöcker verwenden. Das LKP-Modell ist sehr langsam, kann aber je nach System zuverlässiger sein. Das LKP-Modell reagiert sehr empfindlich auf die verwendeten Werte der Wechselwirkungsparameter. LKP gibt Wasserstoff die effektiven kritischen Konstanten von Gunn, Chueh und Prausnitz, mit denen die Wasserstoff-Wechselwirkungsparameter seiner Tabelle angepasst wurden, und schätzt den Parameter eines Paares, das in der Tabelle fehlt, wenn die eine Komponente ein Kohlenwasserstoff oder eine Erdölfraktion ist und die andere Wasserstoff, ein leichterer Kohlenwasserstoff, Stickstoff, Kohlenmonoxid, Kohlendioxid oder Schwefelwasserstoff. Kohlenwasserstoffe, deren kritische Temperaturen innerhalb des Faktors 1.3 liegen, und alle anderen Paare erhalten den Wert 1. Der Parametereditor zeigt die Schätzwerte an; Tabellenwerte und vom Benutzer eingegebene Werte bleiben erhalten.

###### Luftzerlegung / Kälteanlagen {#luftzerlegung-kälteanlagen}

Verwenden Sie das Stoffdatenpaket CoolProp.

###### Dampf-/Wassersimulationen

Verwenden Sie das Stoffdatenpaket Steam Tables.

###### Polare Chemikalien

Verwenden Sie eines der Aktivitätskoeffizientenmodelle wie NRTL oder UNIQUAC. Wenn für Ihr System keine Wechselwirkungsparameter verfügbar sind, können Sie auf eines der Modelle vom Typ UNIFAC ausweichen. Modified UNIFAC (NIST) wird empfohlen.

###### Salz-/Wassersysteme

Verwenden Sie das Stoffdatenpaket Meerwasser (*Seawater*).

##### Einheitensysteme

In DWSIM gibt es drei grundlegende Einheitensysteme: das ***SI-System*** (standardmäßig ausgewählt), das ***CGS-System*** und das ***englische (imperiale) System***. Das Einheitensystem der Simulation können Sie im Abschnitt „Einheitensystem“ der Registerkarte „Optionen“ (*Options*) im Konfigurationsfenster der Simulation anzeigen und ändern (Abbildung [7](#fig:figura-SU)).



<a id="fig:figura-SU"></a>
![<span id="fig:figura-SU" data-label="fig:figura-SU"></span>Oberfläche zur Konfiguration des Einheitensystems.](images/screens84/7.png)

*Abbildung 7: <span id="fig:figura-SU" data-label="fig:figura-SU"></span>Oberfläche zur Konfiguration des Einheitensystems.*



Auf dieser Oberfläche gibt es Schaltflächen, mit denen Sie benutzerdefinierte Einheitensysteme erstellen sowie speichern und laden können. Bedenken Sie, dass Sie die Einheitensysteme auch jederzeit während der Simulation ändern können, denn die Änderungen werden sofort angewendet.

##### Verhalten

###### Verhaltensoptionen für Fließbildobjekte

- ***Gleichgewichtsberechnung in eindeutig definierten Strömen überspringen***

Weist den Fließbildlöser an, unnötige Arbeit zu vermeiden und die Gleichgewichtsberechnungen in Stoffströmen zu überspringen, die an bestimmte Anschlüsse wie die Austritte von Abscheidebehältern und Destillationskolonnen angeschlossen sind.

- ***Phase des Stoffstroms erzwingen***

Sie können die Gleichgewichtsphase für **alle** Stoffströme im Fließbild überschreiben, indem Sie diese Eigenschaft auf den gewünschten Wert setzen (*Dampf*, *Flüssigkeit* oder *Feststoff*). Der Standardwert ist *Nicht erzwingen*.

Wenn diese Eigenschaft auf einen der Phasennamen gesetzt ist (*Dampf*, *Flüssigkeit* oder *Feststoff*), wird die Gleichgewichtsberechnung für alle Stoffströme übergangen, und alle Komponenten werden mit derselben Zusammensetzung wie das Gemisch in die ausgewählte Phase gelegt.

- ***Berechnung des Objekts auch erzwingen, wenn sich die Eingabeparameter nicht ändern***

Das ist die Hauptfunktion des in Version 8.4 hinzugefügten Smart Object Solver. Sie können sie ausschalten, indem Sie das entsprechende Kontrollkästchen deaktivieren.

- ***Berechnungsmodus der Spezifikationsblöcke***

Sie können festlegen, wie und wann die Spezifikationsblöcke im Fließbild berechnet werden.

###### Zahlenformatierung

- ***Formatierungsschema für numerische Werte (Numerical Values Formatting Scheme):*** wählt die Formatierung für allgemeine Zahlen aus.

- ***Formatierungsschema für die Stromzusammensetzung (Stream Composition Formatting Scheme):*** wählt die Formatierung für Stromzusammensetzungen aus.

###### Allgemein

- ***Rückgängig/Wiederholen aktivieren:*** ermöglicht es dem Fließbild, schnell in einen früheren Zustand zurückzukehren.

- ***Fließbildmeldungen beim Speichern der Datei einschließen:*** Zur Fehlersuche werden die Protokollmeldungen standardmäßig der Fließbilddatei hinzugefügt.



<a id="fig:figura-NF-2"></a>
![<span id="fig:figura-NF-2" data-label="fig:figura-NF-2"></span>Oberfläche der Verhaltenseinstellungen.](images/screens86/behavior_86.png)

*Abbildung 8: <span id="fig:figura-NF-2" data-label="fig:figura-NF-2"></span>Oberfläche der Verhaltenseinstellungen.*



##### Information

In der Gruppe „Beschreibung“ können Sie einige Informationen über die aktive Simulation bearbeiten (Titel, Autor und Beschreibung). Sie können außerdem ein Passwort festlegen, damit die Simulation nicht von jedem geöffnet werden kann, aber diese Funktion funktioniert nur mit dem Dateiformat für komprimierte XML-Simulationen (\*.dwxmz).



<a id="fig:figura-NF"></a>
![<span id="fig:figura-NF" data-label="fig:figura-NF"></span>Oberfläche der Informationseinstellungen.](images/screens100/04.png)

*Abbildung 9: <span id="fig:figura-NF" data-label="fig:figura-NF"></span>Oberfläche der Informationseinstellungen.*



##### Eigenschaftstabellen

Im Abschnitt „Eigenschaftstabellen“ können Sie festlegen, welche Eigenschaften für jeden Objekttyp angezeigt werden, wenn Sie den Mauszeiger über die Objekte im Fließbild bewegen. Die Eigenschaftsliste wird für jede Simulation getrennt gespeichert.



<a id="fig:figura-NF-1"></a>
![<span id="fig:figura-NF-1" data-label="fig:figura-NF-1"></span>Oberfläche der Einstellungen der Eigenschaftstabellen.](images/screens84/8.png)

*Abbildung 10: <span id="fig:figura-NF-1" data-label="fig:figura-NF-1"></span>Oberfläche der Einstellungen der Eigenschaftstabellen.*





<a id="fig:figura-NF-1-1"></a>
![<span id="fig:figura-NF-1-1" data-label="fig:figura-NF-1-1"></span>Die im vorherigen Bild ausgewählten Eigenschaften werden im Fließbild für die Stoffströme angezeigt.](images/screens84/9.png)

*Abbildung 11: <span id="fig:figura-NF-1-1" data-label="fig:figura-NF-1-1"></span>Die im vorherigen Bild ausgewählten Eigenschaften werden im Fließbild für die Stoffströme angezeigt.*



#### Prozessmodellierung (Fließbilderstellung)

Nach der Konfiguration der Simulation gelangt der Benutzer in das Hauptfenster der Simulation (Abbildung [12](#fig:figura-JanelaSImulacao)). In diesem Fenster lassen sich die folgenden Bereiche hervorheben:



<a id="fig:figura-JanelaSImulacao"></a>
![<span id="fig:figura-JanelaSImulacao" data-label="fig:figura-JanelaSImulacao"></span>Simulationsfenster von DWSIM.](images/screens88/Captura de tela 2024-07-09 141013.png)

*Abbildung 12: <span id="fig:figura-JanelaSImulacao" data-label="fig:figura-JanelaSImulacao"></span>Simulationsfenster von DWSIM.*



- ***Menüleiste***: Dateiverwaltung, Anordnung der Fenster, Hilfe, Simulationseinstellungen, Steuerung des Lösers sowie Schaltflächen zum Rückgängigmachen und Wiederholen;

- Fenster ***Palette der Fließbildobjekte*** (***Flowsheet Objects Palette***): zeigt Objekte an, die durch Ziehen in das PFD hinzugefügt werden können;

- Fenster ***Liste der Fließbildobjekte*** (***Flowsheet Objects List***): enthält eine durchsuchbare Liste der Fließbildobjekte, einschließlich Verknüpfungen zum Bearbeiten, Umbenennen und Löschen von Einträgen;

- Fenster ***Stoffströme*** (***Material Streams***): listet die Stoffströme des Fließbildes und ihre berechneten Eigenschaften auf;

- Fenster ***Fließbild*** (***Flowsheet***): Bereich zum Erstellen und Bearbeiten des Prozessfließbildes;

- Fenster ***Information***: allgemeine Informationen über die aktive Simulation;

- Fenster ***Tabellenblatt*** (***Spreadsheet***): zeigt das Tabellenblatt an, ein Werkzeug für mathematische Operationen mit Daten, die von den Objekten der aktuellen Simulation bereitgestellt werden;

- Fenster ***Diagramme*** (***Charts***): dient zum Erstellen und Anzeigen von Diagrammen aus Fließbildobjekten oder aus Daten des Tabellenblatts;

- Fenster ***Skript-Verwaltung*** (***Script Manager***): zeigt die Skript-Verwaltung an, mit der Sie Python-Skripte schreiben können, um bestimmte Aufgaben der Simulation zu automatisieren.

Wenn Sie DWSIM unter Windows ausführen, können die Simulationsfenster frei neu positioniert werden, und die Informationen zur Anordnung werden zusammen mit den übrigen Simulationsdaten gespeichert. Um ein Fenster neu zu positionieren, klickt der Benutzer mit der linken Maustaste auf die obere Leiste des Fensters und zieht es an die gewünschte Stelle. Eine Vorschau, wie das Fenster danach aussieht, wird in Blau angezeigt (Abbildung [13](#fig:figura-posicaojanelas)).



<a id="fig:figura-posicaojanelas"></a>
![<span id="fig:figura-posicaojanelas" data-label="fig:figura-posicaojanelas"></span>Neupositionierung von Fenstern.](images/screens40/000036.png)

*Abbildung 13: <span id="fig:figura-posicaojanelas" data-label="fig:figura-posicaojanelas"></span>Neupositionierung von Fenstern.*



##### Einfügen von Fließbildobjekten

Um dem Fließbild ein Objekt hinzuzufügen, haben Sie folgende Möglichkeiten:

- Verwenden Sie den Menüpunkt **Einfügen \> Fließbildobjekt** (*Insert \> Flowsheet Object*) (Tastenkürzel: Strg+A):




![Einfügen eines Objekts in das Fließbild.](images/screens40/000021.png)

*Einfügen eines Objekts in das Fließbild.*



- Ziehen Sie einen Eintrag aus dem Fenster **Objektpalette** (*Object Pallette*) am unteren Rand des Fließbildbereichs:




![Einfügen eines Objekts in das Fließbild durch Ziehen aus dem Fenster Objektpalette.](images/screens88/Captura de tela 2024-07-09 141219.png)

*Einfügen eines Objekts in das Fließbild durch Ziehen aus dem Fenster Objektpalette.*



Die Elemente einer Simulation (Objekte), die dem Fließbild hinzugefügt werden können, sind:

- ***Stoffstrom*** (***Material Stream***): stellt Materie dar, die die Grenzen der Simulation überschreitet und durch die Grundoperationen fließt. Der Benutzer sollte ihre Bedingungen und ihre Zusammensetzung festlegen, damit DWSIM ihre Eigenschaften entsprechend berechnen kann;

- ***Energiestrom*** (***Energy Stream***): stellt Energie dar, die die Grenzen der Simulation überschreitet und durch die Grundoperationen fließt;

- ***Mischer*** (***Mixer***): mischt bis zu drei Stoffströme zu einem einzigen und führt dabei alle Massen- und Energiebilanzen aus;

- ***Energiemischer* (**Energy Mixer**)**:**** mischt bis zu drei Energieströme zu einem einzigen;

- ***Teiler*** (***Splitter***): Grundoperation der Massenbilanz, die einen Stoffstrom in zwei oder drei andere Ströme aufteilt;

- ***Ventil*** (***Valve***): wirkt im Prozess wie ein fester Druckverlust, wobei die Eigenschaften des austretenden Stoffstroms unter der Annahme berechnet werden, dass die Entspannung ein isenthalper Vorgang ist;

- ***Rohr*** (***Pipe***): simuliert einen Strömungsvorgang eines Fluids (ein- oder zweiphasig). Die Rohrimplementierung in DWSIM bietet dem Benutzer verschiedene Konfigurationsoptionen, einschließlich Wärmeübertragung an die Umgebung oder sogar an das Erdreich bei erdverlegten Rohren. Für die Berechnung des Druckverlusts stehen zwei Korrelationen zur Verfügung: Beggs & Brill und Lockhart & Martinelli. Beide reduzieren sich bei einphasiger Strömung auf die Darcy-Gleichung;

- ***Pumpe*** (***Pump***): führt einem flüssigen Strom Energie in Form von Druck zu. Der Vorgang ist isenthalp, und die Nichtidealitäten werden anhand des Wirkungsgrads der Pumpe berücksichtigt, den der Benutzer festlegt;

- ***Tank***: In der aktuellen Version von DWSIM wirkt der Tank im Prozess wie ein fester Druckverlust;

- ***Abscheidebehälter*** (***Separator Vessel***): trennt die Dampf- und die Flüssigphase eines Stroms in zwei andere, getrennte Ströme;

- ***Verdichter*** (***Compressor***): führt einem Dampfstrom Energie in Form von Druck zu. Der ideale Vorgang ist isentrop (konstante Entropie), und die Nichtidealitäten werden anhand des Wirkungsgrads des Verdichters berücksichtigt, den der Benutzer festlegt;

- ***Expander***: Der Expander dient dazu, einem Dampfstrom unter hohem Druck Energie zu entziehen. Der ideale Vorgang ist isentrop (konstante Entropie), und die Nichtidealitäten werden anhand des Wirkungsgrads des Expanders berücksichtigt, den der Benutzer festlegt;

- ***Erhitzer*** (***Heater***): simuliert das Erwärmen eines Stroms;

- ***Kühler*** (***Cooler***): simuliert das Abkühlen eines Stroms;

- ***Umsatzreaktor*** (***Conversion Reactor***): simuliert einen Reaktor, in dem Umsatzreaktionen ablaufen;

- ***Gleichgewichtsreaktor*** (***Equilibrium Reactor***): simuliert einen Reaktor, in dem Gleichgewichtsreaktionen ablaufen;

- ***PFR***: simuliert einen Rohrreaktor (*Plug Flow Reactor*, PFR);

- ***CSTR***: simuliert einen kontinuierlichen Rührkesselreaktor (*Continuous-Stirred Tank Reactor*, CSTR);

- ***Shortcut-Kolonne*** (***Shortcut Column***): simuliert eine einfache Destillationskolonne mit Näherungsergebnissen anhand von Shortcut-Berechnungen;

- ***Destillationskolonne*** (***Distillation Column***): simuliert eine Destillationskolonne mit rigorosen thermodynamischen Modellen;

- ***Absorptionskolonne*** (***Absorption Column***): simuliert eine Absorptionskolonne mit rigorosen thermodynamischen Modellen;

- ***Absorber mit Rücklauf*** (***Refluxed Absorber***): simuliert eine Absorberkolonne mit Rücklauf mit rigorosen thermodynamischen Modellen;

- ***Messblende* (**Orifice Plate**)**:**** Modell zur Simulation einer Messblende, die zur Durchflussmessung dient;

- ***Komponententrenner* (**Component Separator**)**:**** Modell zur Simulation eines allgemeinen Prozesses zur Trennung von Komponenten;

- ***Benutzerdefinierte Grundoperation* (**Custom Unit Operation**)**:**** ein vom Benutzer definiertes Modell auf der Grundlage von Python-Skripten;

- ***CAPE-OPEN-Grundoperation*:** externe Schnittstelle für CAPE-OPEN-Grundoperationen, mit der sich CO-Grundoperationen in DWSIM einbinden lassen;

- ***Tabellenkalkulations-Grundoperation* (**Spreadsheet Unit Operation**)**:**** Grundoperation, deren Modell in Tabellendateien (XLS/XLSX/ODS) definiert und berechnet wird;

- ***Feststoffabscheider* (**Solids Separator**)**:**** Modell zur Simulation eines allgemeinen Prozesses zur Abtrennung fester Komponenten;

- ***Kontinuierlicher Kuchenfilter* (**Continuous Cake Filter**)**:**** Modell eines kontinuierlichen Kuchenfilters zur Feststoffabtrennung;

- ***Luftkühler 2* (**Air Cooler 2**)**:**** Grundoperation, die einen Stoffstrom mit Luft kühlt;

- ***Wasserelektrolyseur* (**Water Electrolyzer**)**:**** Elektrolysemodell zur Erzeugung von H2 aus Wasser;

- ***PEM-Brennstoffzelle* (**PEM Fuel Cell**)**:**** Modell einer Protonenaustauschmembran-Brennstoffzelle (*Proton-exchange Membrane Fuel Cell*) zur Energieerzeugung aus H2 und O2;

- ***Wasserkraftturbine* (**Hydroelectric Turbine**)**:**** erzeugt Energie aus einem Wasserstrom;

- ***Windturbine* (**Wind Turbine**)**:**** erzeugt Energie aus Wind;

- ***Solarmodul* (**Solar Panel**)**:**** erzeugt Energie aus Sonnenenergie;

- ***Gibbs-Reaktor (Reaktoro)* (**Gibbs Reactor (Reaktoro)**)**:**** allgemeiner chemischer Reaktor auf der Grundlage von Reaktoro.

Zusätzlich stehen in DWSIM die folgenden logischen Operationen zur Verfügung:

- ***Regler* (**Controller**)**:**** bringt eine Variable auf einen vom Benutzer vorgegebenen Wert, indem er den Wert einer anderen (unabhängigen) Variable ändert;

- ***Spezifikation*** (***Specification***): bringt eine Variable auf einen Wert, der eine Funktion einer anderen Variable aus einem anderen Strom ist;

- ***Rückführung*** (***Recycle***): mischt im Fließbild stromabwärts liegendes Material mit stromaufwärts liegendem Material,

- ***Energierückführung*** (***Energy Recycle***): mischt im Fließbild stromabwärts liegende Energie mit stromaufwärts liegender Energie.

- ***Eingabefeld* (**Input Box**)**:**** dient dazu, eine Eigenschaft eines Objekts schnell zu ändern;

- ***Schalter* (**Switch**)**:**** dient dazu, den Wert einer Eigenschaft eines Objekts zwischen zwei Werten umzuschalten;

Abbildung [14](#fig:figura-matno-fluxog) zeigt einen Stoffstrom, der mit einer der oben beschriebenen Methoden zum Fließbild hinzugefügt wurde. Sie sehen, dass der Strom ausgewählt ist und dass sein Eigenschaftseditor als Bereich im linken Teil des Hauptfensters angezeigt wird.



<a id="fig:figura-matno-fluxog"></a>
![<span id="fig:figura-matno-fluxog" data-label="fig:figura-matno-fluxog"></span>Ein Stoffstrom im Fließbild.](images/screens58/cui_msonfs.png)

*Abbildung 14: <span id="fig:figura-matno-fluxog" data-label="fig:figura-matno-fluxog"></span>Ein Stoffstrom im Fließbild.*



###### *Verbinden von Objekten* {#verbinden-von-objekten-.unnumbered}

Die Stoffströme stellen Masse dar, die zwischen Grundoperationen fließt. Es gibt zwei Möglichkeiten, einen Stoffstrom mit einer Grundoperation zu verbinden (oder *umgekehrt*):

- Über das Kontextmenü, das Sie mit einem Klick der rechten Maustaste auf das Objekt öffnen (Abbildung [15](#fig:figura-contextmenu));



<a id="fig:figura-contextmenu"></a>
![<span id="fig:figura-contextmenu" data-label="fig:figura-contextmenu"></span>Kontextmenü des ausgewählten Objekts.](images/screens58/cui_connect.png)

*Abbildung 15: <span id="fig:figura-contextmenu" data-label="fig:figura-contextmenu"></span>Kontextmenü des ausgewählten Objekts.*



- Über das Fenster des Eigenschaftseditors, im Abschnitt Verbindungen.



<a id="fig:figura-contextmenu2"></a>
![<span id="fig:figura-contextmenu2" data-label="fig:figura-contextmenu2"></span>Menü zur Auswahl der Verbindung.](images/screens40/000039.png)

*Abbildung 16: <span id="fig:figura-contextmenu2" data-label="fig:figura-contextmenu2"></span>Menü zur Auswahl der Verbindung.*



- Über die Schaltflächen „Erstellen und verbinden“ (*Create and Connect*) in den Objekteditoren. Wenn Sie auf diese Schaltflächen klicken, erstellt DWSIM automatisch Ströme und verbindet sie mit den zugehörigen Anschlüssen des ausgewählten Objekts.



<a id="fig:figura-contextmenu2-1"></a>
![<span id="fig:figura-contextmenu2-1" data-label="fig:figura-contextmenu2-1"></span>Werkzeug Erstellen und verbinden.](images/screens40/000040.png)

*Abbildung 17: <span id="fig:figura-contextmenu2-1" data-label="fig:figura-contextmenu2-1"></span>Werkzeug Erstellen und verbinden.*



Ein Expander-System mit seinen Verbindungen zeigt Abbildung [18](#fig:figura-conexaorapida3).



<a id="fig:figura-conexaorapida3"></a>
![<span id="fig:figura-conexaorapida3" data-label="fig:figura-conexaorapida3"></span>Expander mit allen korrekt konfigurierten Verbindungen.](images/screens58/cui_xpcon.png)

*Abbildung 18: <span id="fig:figura-conexaorapida3" data-label="fig:figura-conexaorapida3"></span>Expander mit allen korrekt konfigurierten Verbindungen.*



###### *Trennen von Objekten* {#trennen-von-objekten-.unnumbered}

Die Werkzeuge zum Trennen von Objekten voneinander finden Sie an denselben Stellen wie die zum Verbinden.

###### *Entfernen von Objekten aus dem Fließbild* {#entfernen-von-objekten-aus-dem-fließbild-.unnumbered}

Das ausgewählte Objekt können Sie aus dem Fließbild entfernen, indem Sie die Taste ENTF drücken oder den Eintrag „Löschen“ (*Delete*) im Kontextmenü verwenden (Abbildung [15](#fig:figura-contextmenu)).

###### Hinzugefügte Objekte automatisch verbinden

Das ist eine neue Funktion in DWSIM v7.4.0. Sie verbindet hinzugefügte Objekte automatisch mit Objekten in der Nähe.

Für diese Einstellung gibt es drei verschiedene Optionen:

- **Nein**: Wenn Sie dem Fließbild ein Objekt hinzufügen, werden keine automatischen Verbindungen hergestellt.

- **Ja**: Wenn Sie eine neue Grundoperation hinzufügen, werden dem Fließbild automatisch Ströme hinzugefügt und mit ihren Anschlüssen verbunden.

- **Intelligent**: Wenn Sie eine neue Grundoperation hinzufügen, werden Ströme in der Nähe mit ihr verbunden, und für die übrigen Anschlüsse werden neue Ströme erstellt, die mit ihnen verbunden werden.

##### Verwaltung der Prozessdaten

###### Eingabe von Prozessdaten {#eingabe-von-prozessdaten-.unnumbered}

Die Prozessdaten der Objekte (Temperatur, Druck, Durchfluss, Zusammensetzung und/oder weitere Parameter) können Sie im Fenster des Eigenschaftseditors eingeben (Abbildung [19](#fig:figura-visual1)). Eigenschaften, die nicht bearbeitet werden können (schreibgeschützt), sind ausgegraut.



<a id="fig:figura-visual1"></a>
![<span id="fig:figura-visual1" data-label="fig:figura-visual1"></span>Anzeige der Objekteigenschaften im Editorfenster.](images/screens58/cui_edit1.png)

*Abbildung 19: <span id="fig:figura-visual1" data-label="fig:figura-visual1"></span>Anzeige der Objekteigenschaften im Editorfenster.*



Die meisten Eigenschaften können Sie direkt bearbeiten, indem Sie einen Wert in das Textfeld eingeben und die EINGABETASTE drücken. DWSIM übernimmt dann den neuen Eigenschaftswert und startet den Fließbildlöser.



<a id="fig:figura-editando1"></a>
![<span id="fig:figura-editando1" data-label="fig:figura-editando1"></span>Direkte Bearbeitung einer Eigenschaft.](images/screens40/000042.png)

*Abbildung 20: <span id="fig:figura-editando1" data-label="fig:figura-editando1"></span>Direkte Bearbeitung einer Eigenschaft.*



Außerdem können Sie den integrierten Einheitenumrechner verwenden, um den Wert einer Eigenschaft aus der gewünschten Einheit in die aktuell ausgewählte Einheit umzurechnen. Geben Sie den Wert der Eigenschaft in das Textfeld ein und wählen Sie im Kombinationsfeld auf der rechten Seite die Einheit aus, aus der umgerechnet werden soll. DWSIM rechnet den Wert dann von der im Kombinationsfeld ausgewählten Einheit in die tatsächliche Einheit des Einheitensystems der Simulation um.



<a id="fig:figura-editando2"></a>
![<span id="fig:figura-editando2" data-label="fig:figura-editando2"></span>Umrechnung von 50 C in die aktuelle Temperatureinheit (K).](images/screens40/000017.png)

*Abbildung 21: <span id="fig:figura-editando2" data-label="fig:figura-editando2"></span>Umrechnung von 50 C in die aktuelle Temperatureinheit (K).*





<a id="fig:figura-editando3"></a>
![<span id="fig:figura-editando3" data-label="fig:figura-editando3"></span>Umgerechneter Temperaturwert (323.15 K).](images/screens40/000018.png)

*Abbildung 22: <span id="fig:figura-editando3" data-label="fig:figura-editando3"></span>Umgerechneter Temperaturwert (323.15 K).*



Wenn alle Eigenschaften des Objekts korrekt definiert wurden, berechnet DWSIM es, und seine Darstellung im Fließbild hat einen blauen statt eines roten Rahmens, was anzeigt, dass das Objekt erfolgreich berechnet wurde (Abbildung [23](#fig:figura-objcalc)).



<a id="fig:figura-objcalc"></a>
![<span id="fig:figura-objcalc" data-label="fig:figura-objcalc"></span>Berechnete Objekte.](images/screens58/cui_calcobj.png)

*Abbildung 23: <span id="fig:figura-objcalc" data-label="fig:figura-objcalc"></span>Berechnete Objekte.*



##### Objekte ausschneiden, kopieren und einfügen

DWSIM unterstützt außerdem das Ausschneiden, Kopieren und Einfügen von Fließbildobjekten innerhalb eines Fließbildes oder zwischen verschiedenen Fließbildern. Wenn Sie Objekte zwischen Fließbildern kopieren, kann DWSIM auch Komponenten und Stoffdatenpakete von einem Fließbild in das andere kopieren. Das Verhalten beim Ausschneiden, Kopieren und Einfügen ist eine Einstellung der Anwendung und lässt sich im Menü Allgemeine Einstellungen (*General Settings*) festlegen (Abschnitt [Sonstiges](09-allgemeine-einstellungen.md#subsec:Other)).

##### Simulation

DWSIM ist ein sequenziell-modularer Prozesssimulator, das heißt, alle Berechnungen erfolgen modulweise entsprechend den Verbindungen zwischen den Objekten. Der Rechner prüft, ob für ein Objekt alle Eigenschaften definiert sind, und wenn das der Fall ist, gibt er die Daten an das nachgeschaltete Objekt weiter und berechnet es. Diesen Vorgang wiederholt er in einer Schleife, bis er ein Objekt erreicht, bei dem keine seiner nachgeschalteten Verbindungen mit einem Objekt verbunden ist. Auf diese Weise kann das gesamte Fließbild beliebig oft berechnet werden, ohne dass DWSIM „mitgeteilt“ werden muss, welches Objekt berechnet werden soll. Tatsächlich geschieht das indirekt, wenn der Benutzer alle Eigenschaften definiert und alle Verbindungen zwischen den Objekten korrekt herstellt.

**Die Berechnung von DWSIM beginnt, wenn der Benutzer eine Eigenschaft bearbeitet, die ein Objekt definiert.** Wenn Sie zum Beispiel den Massenstrom eines Stroms bearbeiten, dessen Temperatur, Druck und Zusammensetzung bereits wohldefiniert sind, startet das den Rechner von DWSIM.

Den Rechner von DWSIM können Sie über seine Schaltflächenleiste steuern (Abbildung [24](#fig:figura-calculador)). Ein Klick auf die Schaltfläche <span class="image placeholder" original-image-src="screens58/cui_enablesolver.png" original-image-title="">image</span> aktiviert oder deaktiviert den Rechner. Die Schaltfläche <span class="image placeholder" original-image-src="screens58/cui_solvebtn.png" original-image-title="">image</span> führt eine vollständige Neuberechnung des Fließbildes durch. Der Rechner von DWSIM ist standardmäßig aktiviert. Wenn er deaktiviert ist, wird die Änderung einer Eigenschaft zwar akzeptiert, aber das Objekt und die nachgeschalteten Objekte im Fließbild werden **nicht** neu berechnet. Die Schaltfläche <span class="image placeholder" original-image-src="screens58/cui_abortsolver.png" original-image-title="">image</span> stoppt jede laufende Berechnung.



<a id="fig:figura-calculador"></a>
![<span id="fig:figura-calculador" data-label="fig:figura-calculador"></span>Steuerleiste des Rechners von DWSIM.](images/screens58/cui_solverpanel.png)

*Abbildung 24: <span id="fig:figura-calculador" data-label="fig:figura-calculador"></span>Steuerleiste des Rechners von DWSIM.*



Während der Rechner von DWSIM seine Arbeit erledigt, werden dem Fenster „Information“ Meldungen hinzugefügt. Diese Meldungen teilen dem Benutzer unter anderem mit, ob das Objekt erfolgreich berechnet wurde oder ob bei der Berechnung ein Fehler aufgetreten ist (Abbildung [25](#fig:figura-mensagem)).



<a id="fig:figura-mensagem"></a>
![<span id="fig:figura-mensagem" data-label="fig:figura-mensagem"></span>Eine Meldung des Rechners von DWSIM.](images/screens84/10.png)

*Abbildung 25: <span id="fig:figura-mensagem" data-label="fig:figura-mensagem"></span>Eine Meldung des Rechners von DWSIM.*



##### Ergebnisse

Die Ergebnisse einer Simulation gelangen in einen Bericht, den Sie im Fenster Bericht (*Report*) zusammenstellen und den das Menü Ergebnisse (*Results*) in beiden Oberflächen öffnet (Abbildung [26](#fig:figura-relat)). Ein Bericht ist eine Liste von Abschnitten, und jeder Abschnitt schreibt einen Teil des Dokuments:

- **Verfahrensfließbild (*Process Flow Diagram*):** das Bild des gesamten Fließbildes, an die Seite angepasst. Wenn ein breites Fließbild gedreht besser auf die Seite passt, dreht der Bericht es um 90 Grad nach links.

- **Simulationsgrundlagen (*Simulation Basis*):** die Kennzeichnung der Simulation sowie ihre Komponenten, Stoffdatenpakete und Reaktionen.

- **Stromtabelle:** die Stoffströme in Spalten und ihre Eigenschaften in Zeilen, gefolgt von den Energieströmen.

- **Anlagenübersicht:** die Ergebnisse jeder Grundoperation.

- **Massen- und Energiebilanz (*Mass and Energy Balance*):** die Zuflüsse, die Produkte und die Differenz zwischen ihnen, für das Fließbild und für jede Grundoperation.

- **Profile und Kurven:** die Diagramme der Objekte, zum Beispiel die Stufen einer Kolonne, die Länge eines Rohres oder eines Rohrreaktors und die Kennlinien einer Pumpe oder eines Verdichters.

- **Hilfsprogramme (*Utilities*):** die Ergebnisse der Hilfsprogramme, die an die Objekte angefügt sind, zum Beispiel Phasenhüllkurven.

- **Sensitivitätsanalyse (*Sensitivity Analysis*) und Optimierung:** die Ergebnisse des letzten Laufs jeder Studie als Tabellen und Diagramme. Die Simulationsdatei bewahrt diese Ergebnisse auf, sodass der Bericht sie auch nach dem erneuten Öffnen der Datei anzeigt.

- **Dynamische Simulation:** die überwachten Variablen während des Laufs und die Ereignisse der Zeitpläne.

- **Diagnose:** was die Fließbildprüfung (*Flowsheet Check*) im Fließbild findet.

Ein Abschnitt erscheint in der Liste, wenn das Fließbild enthält, was er berichtet. Deshalb bietet ein Fließbild ohne Sensitivitätsstudie den Abschnitt Sensitivitätsanalyse (*Sensitivity Analysis*) nicht an. In der Patreon-Edition sind mit einem Premium-Abonnement auch die HAZOP-, LOPA- und Änderungsmanagement-Studien (*Management of Change*) des Fließbildes Abschnitte, und mit einem Premium+-Abonnement sind es auch die Techno-ökonomische Analyse (*Techno-Economic Analysis*) und die Ökobilanz (*Life Cycle Assessment*).

Für jeden Abschnitt legen Sie seine Überschrift, seine Seitenausrichtung, die Angabe, ob er auf einer neuen Seite beginnt, die Objekte und die Eigenschaften, über die er berichtet, und seine eigenen Optionen fest. Wenn kein Objekt angekreuzt ist, umfasst der Abschnitt alle Objekte.

Die Registerkarte Dokument legt den Titel, das Seitenformat, das Deckblatt, das Inhaltsverzeichnis, das Einheitensystem und die Zahlenformate des Berichts sowie sein Branding fest: Firma, Projekt, Dokumentnummer, Revision, Autor, Logo, die Farbe der Überschriften und der Tabellenköpfe, die Schriftart des Textes und einen Hinweis für die Fußzeile jeder Seite. Die Liste Schriftart enthält die Schriftarten, die der Computer hat, und der Bericht verwendet Calibri, wenn Sie sie auf Standard lassen. Das PDF wird mit der gewählten Schriftart gezeichnet, während die Word-, Excel- und HTML-Dateien nur ihren Namen enthalten, sodass der Computer, der sie öffnet, die Schriftart haben muss. Mit Dieses Branding in neuen Berichten verwenden werden die Firma, der Autor, die Farbe, die Schriftart, der Hinweis für die Fußzeile und das Logo als Ausgangspunkt jedes neuen Berichts übernommen.

Die Schaltfläche Neu startet einen Bericht aus einer Vorlage: Vollständiger Bericht, Stromübersicht (*Stream Summary*), Wärme- und Stoffbilanz, Anlagenbericht oder Fehlersuche. Mit Vorlage speichern (*Save Template*) speichern Sie den aktuellen Bericht als Ihre eigene Vorlage, die dann für jede Simulation in derselben Liste erscheint. Wenn eine Vorlage aus einer anderen Simulation stammt, lässt DWSIM die Abschnitte und die Objekte weg, die die aktuelle Simulation nicht hat. Eine Simulation bewahrt so viele Berichte auf, wie Sie erstellen, und sie werden in der Simulationsdatei gespeichert.

Mit Vorschau aktualisieren (*Update Preview*) zeigen Sie die Seiten des Berichts an (Abbildung [27](#fig:figura-relat2)), und Exportieren schreibt ihn als PDF, Word (DOCX), Excel (XLSX), HTML, CSV oder Nur-Text. Die Excel-Datei hat ein Arbeitsblatt pro Tabelle, wobei die Zahlen als Zahlen gespeichert sind. Ein Skript schreibt denselben Bericht mit der Methode GenerateReport der FluentAPI, und ein KI-Assistent schreibt ihn mit den Berichtswerkzeugen des MCP-Servers.



<a id="fig:figura-relat"></a>
![<span id="fig:figura-relat" data-label="fig:figura-relat"></span>Das Fenster Bericht mit den Abschnitten des Berichts und der Vorschau einer Seite.](images/screens_report/report-window.png)

*Abbildung 26: <span id="fig:figura-relat" data-label="fig:figura-relat"></span>Das Fenster Bericht mit den Abschnitten des Berichts und der Vorschau einer Seite.*





<a id="fig:figura-relat2"></a>
![<span id="fig:figura-relat2" data-label="fig:figura-relat2"></span>Eine Seite des Berichts.](images/screens_report/report-page.png)

*Abbildung 27: <span id="fig:figura-relat2" data-label="fig:figura-relat2"></span>Eine Seite des Berichts.*



#### Sensitivitätsstudie

Das Werkzeug Sensitivitätsstudie führt parametrische Variationen über bis zu zwei unabhängige Variablen durch, um ihre Wirkung auf eine oder mehrere abhängige Variablen des Fließbildes zu bewerten. Jede unabhängige Variable wird über einen vom Benutzer festgelegten Bereich an gleichmäßig verteilten Punkten variiert. Wenn Sie zum Beispiel die Temperatur von 200 bis 400 K in 9 Punkten und den Druck von 100 bis 1000 kPa in 5 Punkten variieren, entsteht ein Gitter mit 9 x 5 = 45 Punkten, wobei das gesamte Fließbild an jedem Gitterpunkt neu gelöst wird. Die gesamte Rechenzeit wächst linear mit der Anzahl der Gitterpunkte, deshalb sollten große Gitter mit Bedacht verwendet werden.



<a id="fig:figura-SA1"></a>
![<span id="fig:figura-SA1" data-label="fig:figura-SA1"></span>Werkzeug Sensitivitätsanalyse (1).](images/screens30/image0020.png)

*Abbildung 28: <span id="fig:figura-SA1" data-label="fig:figura-SA1"></span>Werkzeug Sensitivitätsanalyse (1).*



Das Werkzeug Sensitivitätsanalyse beruht auf Fallstudien. In einer einzelnen Simulation können Sie mehrere Fälle definieren, jeden mit eigenen Variablen, Bereichen und Ergebnissen. Diese Fälle werden zusammen mit der Simulation gespeichert und können nicht in andere Simulationen exportiert werden. Die Ergebnisse werden in einer Tabelle angezeigt, sodass die Daten kopiert und in eine andere spezialisierte Software zur Datenanalyse eingefügt oder direkt an das Plugin für die Datenregression gesendet werden können.

#### Optimierung des Fließbildes

Der Mehrgrößen-Optimierer (*Multivariate Optimizer*) in DWSIM behandelt Optimierungsprobleme mit einer oder mehreren Variablen, mit oder ohne Schranken. Die Zielfunktion kann entweder eine Variable des Fließbildes oder ein Ausdruck als Funktion von beliebig vielen Variablen sein.

Die Oberfläche ähnelt sehr der der Sensitivitätsanalyse (*Sensitivity Analysis*). Sie können mehrere Fälle definieren, jeden mit eigenen Variablen, Bereichen und Ergebnissen. Diese Fälle werden zusammen mit der aktuellen Simulation gespeichert und können nicht in andere Simulationen exportiert werden.



<a id="fig:figura-MO-1"></a>
![<span id="fig:figura-MO-1" data-label="fig:figura-MO-1"></span>Werkzeug Multivariable Optimierung (1).](images/imagens16/0009.png)

*Abbildung 29: <span id="fig:figura-MO-1" data-label="fig:figura-MO-1"></span>Werkzeug Multivariable Optimierung (1).*



Der Optimierer unterstützt die Minimierung oder die Maximierung einer Zielfunktion, die entweder eine einzelne Variable des Fließbildes oder ein vom Benutzer definierter Ausdruck mit mehreren Variablen des Fließbildes sein kann. Unabhängige Variablen können beschränkt werden (Box-Constraints). Die Konvergenz wird durch eine maximale Iterationszahl und eine Toleranz für die Änderung des Zielfunktionswerts zwischen aufeinanderfolgenden Iterationen gesteuert. Es gibt eine Option, das Fließbild nach der Optimierung in seinen ursprünglichen Zustand zurückzusetzen, sodass die optimierten Ergebnisse nur im Fenster des Optimierers angegeben werden, ohne das Fließbild dauerhaft zu verändern.

Um die Variablen festzulegen, die im Optimierungsprozess verwendet werden, können Sie mit der Schaltfläche „+“ eine Variable hinzufügen. Wenn die Variablenzeile zur Liste hinzugefügt ist, wählen Sie ein Objekt aus, dann die gewünschte Eigenschaft und den Typ der Variable (IND für unabhängige, AUX für Hilfs- und DEP für abhängige Variablen). Falls erforderlich, können Sie für die IND-Variablen eine untere und/oder eine obere Grenze im aktuellen Einheitensystem festlegen. Der Variablenname ist der Name, der im Ausdruck verwendet wird.

DWSIM berücksichtigt Grenzen nur für unabhängige Variablen. Wenn außerdem die Zielfunktion eine DEP-Variable ist und Sie mehrere DEP-Variablen definiert haben, wird nur die erste verwendet. AUX-Variablen werden von einem Ausdruck verwendet, wenn die Zielfunktion so eingestellt ist, dass sie den Ausdruck auswertet. Um eine Variable zu entfernen, müssen Sie eine Zeile auswählen, indem Sie auf den Zeilenkopf klicken, bevor Sie die Schaltfläche „-“ drücken.



<a id="fig:figura-MO-2"></a>
![<span id="fig:figura-MO-2" data-label="fig:figura-MO-2"></span>Werkzeug Multivariable Optimierung (2).](images/imagens16/0010.png)

*Abbildung 30: <span id="fig:figura-MO-2" data-label="fig:figura-MO-2"></span>Werkzeug Multivariable Optimierung (2).*



Wenn alle Variablen definiert und der Fall konfiguriert sind, können Sie die Optimierung durch einen Klick auf die entsprechende Schaltfläche ausführen, wobei die Schaltfläche deaktiviert wird. Wenn die Optimierung nach einiger Zeit konvergiert, wird die Schaltfläche wieder aktiv, was anzeigt, dass der Optimierungsprozess beendet ist.



<a id="fig:figura-MO-3"></a>
![<span id="fig:figura-MO-3" data-label="fig:figura-MO-3"></span>Werkzeug Multivariable Optimierung (3).](images/imagens16/0011.png)

*Abbildung 31: <span id="fig:figura-MO-3" data-label="fig:figura-MO-3"></span>Werkzeug Multivariable Optimierung (3).*



#### Zusammenfassung der Massen- und Energiebilanzen

Das **Werkzeug Zusammenfassung der Massen- und Energiebilanzen** (***Mass and Energy Balance Summary***) finden Sie im Menü Analyse (*Flowsheet Analysis*):



<a id="fig:figura-MO-3-1"></a>
![<span id="fig:figura-MO-3-1" data-label="fig:figura-MO-3-1"></span>Ort des Werkzeugs Zusammenfassung der Massen- und Energiebilanzen.](images/screens75/mebs1.png)

*Abbildung 32: <span id="fig:figura-MO-3-1" data-label="fig:figura-MO-3-1"></span>Ort des Werkzeugs Zusammenfassung der Massen- und Energiebilanzen.*



Dieses Werkzeug gibt Ihnen einen Gesamtüberblick über die Apparate und ihren Energieverbrauch beziehungsweise ihre Energieerzeugung sowie, falls zutreffend, über die definierten oder berechneten Wirkungsgrade. Es gibt außerdem eine Liste aller Stoffströme und der zugehörigen Energieströme (in SI gilt: Energiestrom = Enthalpie x Massenstrom = kJ/kg x kg/s = kJ/s = kW).

Am unteren Rand des Werkzeugfensters finden Sie das Residuum der Massenbilanz des gesamten Fließbildes und den gesamten Energieverbrauch beziehungsweise die gesamte Energieerzeugung des Fließbildes.



<a id="fig:figura-MO-3-2"></a>
![<span id="fig:figura-MO-3-2" data-label="fig:figura-MO-3-2"></span>Werkzeug Zusammenfassung der Massen- und Energiebilanzen.](images/screens75/mebs2.png)

*Abbildung 33: <span id="fig:figura-MO-3-2" data-label="fig:figura-MO-3-2"></span>Werkzeug Zusammenfassung der Massen- und Energiebilanzen.*



#### Hilfsprogramme

DWSIM enthält einige Hilfsprogramme, die dem Benutzer weitere Informationen über den simulierten Prozess liefern.

Hilfsprogramme (*Utilities*) können Fließbildobjekten hinzugefügt und an sie angefügt werden (Menüpunkt **Hilfsprogramme \> Medium hinzufügen** (*Utilities \> Add Utility*)). Nach dem Anfügen werden sie zusammen mit den Simulationsdaten gespeichert und beim erneuten Öffnen wiederhergestellt. Einige Daten der angefügten Hilfsprogramme können in Eigenschaftstabellen angezeigt und in Sensitivitätsanalysen und Optimierungsstudien verwendet werden.




![Anfügen von Hilfsprogrammen über das Fenster „Medium hinzufügen“.](images/screens40/000044.png)

*Anfügen von Hilfsprogrammen über das Fenster „Medium hinzufügen“.*






![Anfügen von Hilfsprogrammen über die Objekteditoren.](images/screens40/000019.png)

*Anfügen von Hilfsprogrammen über die Objekteditoren.*



Hinzugefügte beziehungsweise angefügte Hilfsprogramme sind im Kontextmenü Angefügte Hilfsprogramme (*Attached Utilities*) der Objekteditoren sichtbar, rechts neben dem Textfeld für den Namen des Objekts.



<a id="fig:figura-utPCV-1-2"></a>
![<span id="fig:figura-utPCV-1-2" data-label="fig:figura-utPCV-1-2"></span>Zugriff auf angefügte Hilfsprogramme.](images/screens40/000045.png)

*Abbildung 34: <span id="fig:figura-utPCV-1-2" data-label="fig:figura-utPCV-1-2"></span>Zugriff auf angefügte Hilfsprogramme.*



- ***Echter kritischer Punkt*** (***True Critical Point***) - Hilfsprogramm zur Berechnung des echten kritischen Punkts eines Gemischs (Abbildung [35](#fig:figura-utPCV)).



<a id="fig:figura-utPCV"></a>
![<span id="fig:figura-utPCV" data-label="fig:figura-utPCV"></span>Hilfsprogramme - Echter kritischer Punkt.](images/screens/snap0020.png)

*Abbildung 35: <span id="fig:figura-utPCV" data-label="fig:figura-utPCV"></span>Hilfsprogramme - Echter kritischer Punkt.*



- ***Phasenhüllkurve*** (***Phase Envelope***) - Berechnung der Phasengleichgewichtshüllkurve eines Stoffstroms (Abbildung [36](#fig:figura-utDF));



<a id="fig:figura-utDF"></a>
![<span id="fig:figura-utDF" data-label="fig:figura-utDF"></span>Hilfsprogramme - Phasenhüllkurve.](images/screens34/0004.png)

*Abbildung 36: <span id="fig:figura-utDF" data-label="fig:figura-utDF"></span>Hilfsprogramme - Phasenhüllkurve.*



- ***Binäre Hüllkurve*** (***Binary Envelope***) - besondere Hüllkurven für binäre Gemische (Abbildung [37](#fig:figura-utDB)).



<a id="fig:figura-utDB"></a>
![<span id="fig:figura-utDB" data-label="fig:figura-utDB"></span>Hilfsprogramme - Binäre Hüllkurve.](images/screens36/snap019_.png)

*Abbildung 37: <span id="fig:figura-utDB" data-label="fig:figura-utDB"></span>Hilfsprogramme - Binäre Hüllkurve.*



- ***Destillationskurven*** (***Distillation Curves***) - die TBP-, ASTM-D86-, D1160-, D2887- und EFV-Kurven eines Stroms mit den Eigenschaften eines Erdölprodukts (Flammpunkt, Dichten, Viskositäten, Kälteflusspunkte und Cetanindex). Siehe Abschnitt [Destillationskurven und Eigenschaften von Erdölprodukten](266-weitere-eigenschaften.md#sec:distillation-curves).

- ***Kälteflusseigenschaften von Erdöl*** (***Petroleum Cold Flow Properties***) - besondere Eigenschaften von Erdölfraktionen, zum Beispiel Cetanindex, Flammpunkt, Brechungsindex usw. (Abbildung [38](#fig:figura-utDB-1)).



<a id="fig:figura-utDB-1"></a>
![<span id="fig:figura-utDB-1" data-label="fig:figura-utDB-1"></span>Hilfsprogramme - Kälteflusseigenschaften von Erdöl.](images/snaps/pic0011.png)

*Abbildung 38: <span id="fig:figura-utDB-1" data-label="fig:figura-utDB-1"></span>Hilfsprogramme - Kälteflusseigenschaften von Erdöl.*



Hilfsprogramme berechnen ihre Eigenschaften jeweils nur für ein Objekt, das in ihrem eigenen Fenster ausgewählt wird. In den meisten Fällen muss dieses Objekt berechnet sein, damit es im Fenster des Hilfsprogramms zur Auswahl zur Verfügung steht.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Weitere Einzelheiten zu den Modellen und Methoden, die von den Hilfsprogrammen verwendet werden, finden Sie im Technischen Handbuch von DWSIM.*</span> |
> |:---|:--:|

#### Chemische Reaktionen

DWSIM unterscheidet drei Arten von chemischen Reaktionen: Umsatz (Conversion), bei der der Umsatz eines Reaktanden als Funktion der Temperatur vorgegeben werden kann; Gleichgewicht (Equilibrium), bei der die Reaktion durch eine Gleichgewichtskonstante K gekennzeichnet ist; und kinetisch/heterogen katalytisch (Kinetic/Heterogeneous Catalytic), bei der die Reaktion von einem Geschwindigkeitsausdruck bestimmt wird, der eine Funktion der Konzentration der Reaktanden und/oder der Produkte und/oder eines Katalysators ist.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Weitere Einzelheiten zu chemischen Reaktionen und zu Reaktoren finden Sie im Technischen Handbuch beziehungsweise im Handbuch zu Apparaten und Hilfsprogrammen (Equipment and Utilities Guide) von DWSIM.*</span> |
> |:---|:--:|

Chemische Reaktionen werden in DWSIM über die **Verwaltung chemischer Reaktionen** (***Chemical Reactions Manager***) verwaltet (**Simulationseinstellungen \> Reaktionen** (*Simulation Settings \> Reactions*)) (Abbildung [39](#fig:Chemical-Reactions-Manager.)):



<a id="fig:Chemical-Reactions-Manager."></a>
![<span id="fig:Chemical-Reactions-Manager." data-label="fig:Chemical-Reactions-Manager."></span>Verwaltung chemischer Reaktionen.](images/screens58/cui_rm.png)

*Abbildung 39: <span id="fig:Chemical-Reactions-Manager." data-label="fig:Chemical-Reactions-Manager."></span>Verwaltung chemischer Reaktionen.*



Der Benutzer kann verschiedene Reaktionen definieren, die in *Reaktionssätzen* (*Reaction Sets*) gruppiert werden. Diese Reaktionssätze listen alle chemischen Reaktionen auf, und der Benutzer muss nur diejenigen aktivieren, die er für einen oder mehrere Reaktoren verfügbar machen möchte, da der Parameter des Reaktors der **Reaktionssatz** ist und nicht die chemischen Reaktionen selbst. Im Konfigurationsfenster des Reaktionssatzes kann außerdem die Reihenfolge der Reaktionen festgelegt werden. Gleiche Indizes bezeichnen parallele Reaktionen (Abbildung [40](#fig:Reaction-Set-editor.)):



<a id="fig:Reaction-Set-editor."></a>
![<span id="fig:Reaction-Set-editor." data-label="fig:Reaction-Set-editor."></span>Editor für Reaktionssätze.](images/snaps/pic0015.png)

*Abbildung 40: <span id="fig:Reaction-Set-editor." data-label="fig:Reaction-Set-editor."></span>Editor für Reaktionssätze.*



Wenn die Reaktionen und ihre jeweiligen Reaktionssätze korrekt definiert sind, stehen die Sätze im Eigenschaftsfenster eines Reaktors der Simulation zur Auswahl. Bei einer Berechnung sucht der Reaktor dann im ausgewählten Satz nach aktiven Reaktionen.

#### <span id="subsec:Componentes-hipotéticos-e" label="subsec:Componentes-hipotéticos-e"></span>Charakterisierung von Erdölfraktionen

DWSIM stellt drei Werkzeuge zur Charakterisierung von Erdölfraktionen bereit. Eines davon charakterisiert C7+-Fraktionen anhand von Bulk-Eigenschaften (Abbildung [41](#fig:figura-ps1)). Ein anderes charakterisiert das Öl anhand einer ASTM- oder TBP-Destillationskurve (Abbildung [42](#fig:Characterizing-petroleum-from)). Außerdem gibt es ein Werkzeug, mit dem Sie Pseudokomponenten aus tabellarischen Daten erstellen können.

###### ***- Charakterisierung anhand von Bulk-Eigenschaften*** {#charakterisierung-anhand-von-bulk-eigenschaften-.unnumbered}

Die Methode selbst benötigt nur ein Minimum an Informationen, um die Pseudokomponenten zu erzeugen, aber je mehr Daten der Benutzer bereitstellt, desto besser werden die Ergebnisse (Abbildung [41](#fig:figura-ps1)). Es wird empfohlen, mindestens die relative Dichte der C7+-Fraktion anzugeben. Auch Viskositätsdaten sind sehr wichtig.

Das Werkzeug zerlegt nur die Plusfraktion, und die Fraktionen, die es erzeugt, sind Anteile dieser Plusfraktion. Der Rest des Fluids, den eine Lagerstätten- oder Gasanalyse Komponente für Komponente angibt, also die Inertstoffe und die leichten Kohlenwasserstoffe, kommt in die Liste Definierte Zusammensetzung (*Defined Composition*) daneben: eine Zeile pro Komponente mit ihrem Prozentanteil am gesamten Fluid, auf molarer, auf Massen- oder auf Flüssigvolumenbasis. Die Pseudokomponenten werden dann auf den Anteil herunterskaliert, den diese Zusammensetzung ihnen übrig lässt, und zwar in den Verhältnissen, die die Verteilung ihnen gegeben hat. Die definierten Komponenten werden in die Simulation übernommen und in den Strom geschrieben. Wenn Sie die Liste leer lassen, wird die Plusfraktion für sich allein charakterisiert.

Was dort angegeben werden darf, bemisst sich an der Plusfraktion und nicht an einem festen Siedepunkt, weil sich die Grenze mit dem Fluid verschiebt: Die Heptane gehören bei einem C10+-Fluid zur definierten Zusammensetzung und liegen bei einem C7+-Fluid innerhalb der Pseudokomponenten. Die Molmasse der leichtesten Komponente der Plusfraktion, nach der das Werkzeug ohnehin fragt, trennt die beiden, und die Komponentenliste, die in jeder Zeile angeboten wird, richtet sich danach.



<a id="fig:figura-ps1"></a>
![<span id="fig:figura-ps1" data-label="fig:figura-ps1"></span>Werkzeug zur Charakterisierung der C7+-Erdölfraktion.](images/snaps/pic0009.png)

*Abbildung 41: <span id="fig:figura-ps1" data-label="fig:figura-ps1"></span>Werkzeug zur Charakterisierung der C7+-Erdölfraktion.*



###### ***- Charakterisierung anhand von Destillationskurven*** {#charakterisierung-anhand-von-destillationskurven-.unnumbered}

Dieses Werkzeug übernimmt Daten aus einer ASTM- oder TBP-Destillationskurve, um Pseudokomponenten zu erzeugen. Zur Verbesserung der Charakterisierung können Sie außerdem Kurven für Viskosität, Molmasse und relative Dichte einbeziehen.

Die Oberfläche ist wie ein Assistent aufgebaut und bietet verschiedene Anpassungsoptionen (Abbildung [42](#fig:Characterizing-petroleum-from)):



<a id="fig:Characterizing-petroleum-from"></a>
![<span id="fig:Characterizing-petroleum-from" data-label="fig:Characterizing-petroleum-from"></span>Charakterisierung von Erdöl anhand von Destillationskurven.](images/snaps/pf5.jpg)

*Abbildung 42: <span id="fig:Characterizing-petroleum-from" data-label="fig:Characterizing-petroleum-from"></span>Charakterisierung von Erdöl anhand von Destillationskurven.*



Nachdem die Pseudokomponenten erzeugt wurden, wird auch ein Stoffstrom mit einer definierten Zusammensetzung erzeugt, der die charakterisierte Erdölfraktion darstellt.

> 
>
> | *<span class="image placeholder" original-image-src="dialog-warning.png" original-image-title="">image</span>* | <span class="sans-serif">*Die Hypo- und Pseudokomponenten stehen nur in der Simulation zur Verfügung, in der sie erzeugt wurden, auch wenn in DWSIM mehr als eine Simulation geöffnet ist. Der Benutzer kann diese Komponenten jedoch in eine Datei exportieren und in eine andere Simulation importieren.*</span> |
> |:---|:--:|

###### ***- Gesammelte Erstellung von Pseudokomponenten*** {#gesammelte-erstellung-von-pseudokomponenten-.unnumbered}

Mit dem Werkzeug Pseudokomponenten gesammelt erstellen (*Bulk Create Pseudocompounds*) können Sie Pseudokomponenten als Stapel erzeugen, wenn Sie die erforderlichen Daten in tabellarischer Form oder nur einen Teil der Daten haben. Wenn einige Daten fehlen, kann DWSIM sie schätzen, bevor die Komponenten nach XML oder JSON exportiert oder dem Fließbild hinzugefügt werden (Abbildung [43](#fig:figura-ps1-1)).



<a id="fig:figura-ps1-1"></a>
![<span id="fig:figura-ps1-1" data-label="fig:figura-ps1-1"></span>Gesammelte Erstellung von Pseudokomponenten.](images/screens82/bulkcreatepseudos.png)

*Abbildung 43: <span id="fig:figura-ps1-1" data-label="fig:figura-ps1-1"></span>Gesammelte Erstellung von Pseudokomponenten.*



###### ***- Leichtsieder*** {#leichtsieder-.unnumbered}

Ein Rohöl-Assay gibt seine Leichtsieder getrennt von der Destillationskurve an. Die Kurve wird für das gemessen, was nach dem Abtrennen der Leichtsieder übrig bleibt, und die Leichtsieder liegen als kurze Liste realer Komponenten vor, von Methan bis zu den Pentanen, jeweils mit einem Anteil am gesamten Rohöl. Sie machen nur wenige Prozent aus, bestimmen aber den vorderen Teil des Flashs: Ein Rohöl, das nur anhand der Kurve charakterisiert wird, erzeugt nicht das Gas, das das reale Rohöl erzeugt, und aus den Zahlen geht das nicht hervor, weil die Schnitte sich trotzdem zu eins addieren.

Der Abschnitt Leichtsieder (*Light Ends*) des Charakterisierungswerkzeugs nimmt sie auf. Jede Zeile ist eine Komponente, die aus der Datenbank gewählt wird, mit ihrem Prozentanteil am gesamten Rohöl. Eine Komponente, die noch nicht in der Simulation ist, wird bei der Charakterisierung in sie übernommen. Die Prozentanteile werden auf der Basis gelesen, die neben der Liste gewählt ist und die molar, massebezogen oder auf das Flüssigvolumen bezogen sein kann, und das ist wichtiger, als es aussieht, weil die beiden Hälften eines Assays selten auf derselben Basis angegeben werden. Fünf Massenprozent Propan in einem Rohöl mit durchschnittlich 200 kg/kmol sind neunzehn Molprozent, und das Werkzeug rechnet zwischen den beiden um, anstatt die Rechnung dem Benutzer zu überlassen.

Was als Nächstes geschieht, hängt davon ab, wie die Kurve gemessen wurde, und dafür ist das Kontrollkästchen neben der Liste da. Bei einem gewöhnlichen Assay, bei dem die Kurve nur das Material umfasst, das nach dem Entfernen der Leichtsieder übrig blieb, werden die Pseudokomponenten auf den Anteil herunterskaliert, den die Leichtsieder ihnen übrig lassen, und zwar in den Verhältnissen, die die Kurve ergeben hat, und die Leichtsieder werden als die realen Komponenten, die sie sind, in den Strom geschrieben. Wenn die Kurve für das gesamte Rohöl gemessen wurde und die Leichtsieder bereits enthält, beginnen die Schnitte nach dem Ankreuzen des Kontrollkästchens oberhalb von ihnen und nicht am Fuß der Kurve, damit dasselbe Material nicht doppelt gezählt wird. Beide Hälften müssen dann auf derselben Basis angegeben werden, und das Werkzeug weist darauf hin, wenn sie es nicht sind.

Es wird nur eine Komponente akzeptiert, die ein Leichtsieder sein kann. Eine Komponente, die oberhalb des Bereichs von n-Heptan siedet, ist Material, das die Destillationskurve bereits enthält, und wird abgelehnt, ebenso wie eine Pseudokomponente oder eine Komponente, die zweimal genannt wird. Eine Komponente zwischen den Pentanen und dieser Grenze wird mit einer Warnung akzeptiert, weil einige Assays die Hexane bei den Leichtsiedern angeben. Die Qualitätsprüfung listet auf, was eingegangen ist, und wenn eine Kurve unterhalb des Siedepunkts von n-Pentan beginnt und keine Leichtsieder angegeben sind, weist sie darauf hin: Entweder enthält die Kurve sie bereits, oder sie wurden weggelassen.

Die Leichtsieder gehören zum Assay, deshalb werden sie mit der Simulation gespeichert und können zusammen mit der Kurve und den Verunreinigungen im Erdöl-Assay-Manager (*Petroleum Assay Manager*) wieder eingelesen werden.

###### ***- Verunreinigungen und PNA-Zusammensetzung der Pseudokomponenten*** {#verunreinigungen-und-pna-zusammensetzung-der-pseudokomponenten-.unnumbered}

Ab DWSIM 8.9 kann jede erzeugte Pseudokomponente einen *Verunreinigungsvektor* (Gesamt- und Mercaptan-Schwefel, Stickstoff, Ni/V/Fe/Na, Conradson-Kohlenstoff, Asphaltene, TAN) und ein *Paraffin-/Naphthen-/Aromaten-Tripel (PNA)* tragen. Diese optionalen Eigenschaften werden zusammen mit Molmasse, relativer Dichte und NBP in den Komponentenkonstanten gespeichert und von jeder Grundoperation der Raffination durch das Fließbild weitergegeben (siehe das Kapitel Grundoperationen der Raffination).

- **Bulk-Eigenschaften (C7+)**: Das entsprechende Werkzeug ( *FormPCBulk*bietet drei optionale Felder für die Massenanteile von Paraffinen, Naphthenen und Aromaten der Bulk-Probe. Wenn sie angegeben sind, erhält jede erzeugte Pseudokomponente dasselbe PNA-Tripel, auf eins renormiert.

- **Destillationskurven**: Der Assistent Charakterisierung über die Destillationskurve (*Distillation Curve Characterization*) fügt dem Assay-Raster drei optionale Spalten hinzu ( *xP* *xN* *xA*. Wenn mindestens zwei temperaturindizierte Punkte eingegeben werden, wird die PNA-Zusammensetzung bei der mittleren Siedetemperatur jeder Pseudokomponente mit demselben baryzentrischen Verfahren (Floater-Hormann) interpoliert, das bereits für die Kurven der Molmasse und der relativen Dichte verwendet wird.

- **Gesammelte Erstellung**: Das Raster von Pseudokomponenten gesammelt erstellen (*Bulk Create Pseudocompounds*) akzeptiert PNA-Spalten pro Zeile und einen optionalen Block für Verunreinigungen. Fehlende Werte bleiben leer (und werden von nachgeschalteten Grundoperationen einfach ignoriert).

Raffinationsblöcke mit PNA-Berücksichtigung (Reformer, Isomerisierung, FCC, HCR, HDS, Coker) bilden die PNA-Zusammensetzung des Zulaufs als massengewichteten Mittelwert über die Komponenten von Erdölfraktionen, für die ein Tripel gesetzt ist, und verwenden sie, um die Ausbeuten und den Wasserstoff- und Koksverbrauch zu modulieren. Wenn keine Pseudokomponente des Zulaufs PNA-Daten trägt, wird die PNA-Korrektur übergangen und es werden die Basisausbeuten (ohne PNA-Abhängigkeit) verwendet, sodass die Erweiterung gegenüber dem Verhalten vor 8.9 streng additiv ist.

