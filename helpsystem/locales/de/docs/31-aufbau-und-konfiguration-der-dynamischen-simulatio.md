# Aufbau und Konfiguration der dynamischen Simulation

#### Einrichtung des dynamischen Modells

Ein dynamisches Modell kann in DWSIM konfiguriert werden, indem man von einem gelösten Fließbild im stationären Modus ausgeht. Außerdem muss jeder Stoffstrom an der Systemgrenze eine Druck- oder eine Durchflussspezifikation haben. Im dynamischen Modus bestimmt eine Grundoperation „Ventil“, die mit diesen Strömen verbunden ist, die Beziehungen zwischen Druck und Durchfluss für den Rest des Fließbilds, während die übrigen Grundoperationen in jedem Zeitschritt gelöst werden (Abbildung [1](#fig:dyn1)). Der Dynamik-Assistent (*Dynamics Wizard*) prüft diese Anforderungen (Abschnitt [Dynamik-Assistent](#sec:dynamics-wizard)) und richtet das Fließbild für den dynamischen Modus ein.



<a id="fig:dyn1"></a>
![<span id="fig:dyn1" data-label="fig:dyn1"></span>Beispiel für ein gültiges Fließbild für den dynamischen Modus. Beide Ströme an der Systemgrenze sind mit Ventilen verbunden. Der Eintrittsstrom hat eine Durchflussspezifikation, während der Austrittsstrom druckspezifiziert ist.](images/screens60/dyn1.png)

*Abbildung 1: <span id="fig:dyn1" data-label="fig:dyn1"></span>Beispiel für ein gültiges Fließbild für den dynamischen Modus. Beide Ströme an der Systemgrenze sind mit Ventilen verbunden. Der Eintrittsstrom hat eine Durchflussspezifikation, während der Austrittsstrom druckspezifiziert ist.*



#### Dynamik-Assistent {#sec:dynamics-wizard}

Der **Dynamik-Assistent** (*Dynamics Wizard*) bereitet eine konvergierte stationäre Simulation für den dynamischen Modus vor. Er liest die Simulation ein, ermittelt, was das dynamische Modell benötigt, schlägt für jeden Befund eine Änderung vor und wendet die Änderungen an, die Sie markiert lassen. Sie öffnen ihn über Dynamik \> Dynamik-Assistent (*Dynamics \> Dynamics Wizard*) und über die Karte Neue dynamische Simulation (*New Dynamic Simulation*) des Startbildschirms, und die Klassische und die Plattformübergreifende Oberfläche zeigen denselben Assistenten. Lösen Sie die Simulation im stationären Zustand, bevor Sie ihn öffnen, weil der Assistent die vorgeschlagenen Größen und Durchflusskoeffizienten aus dem konvergierten Betriebspunkt übernimmt.

Die Schritte sind die folgenden. Wenn ein Schritt keinen Befund hat, blendet der Assistent ihn aus.

- **Prüfung (*Check*):** Der Assistent fasst die Befunde zusammen und zeigt die Werte an, aus denen er seine Vorschläge berechnet: die Ziel-Verweilzeit eines Behälters, die Auslegungsöffnung eines Ventils, die Integrationsschrittweite und die Dauer des Laufs (Abbildung [2](#fig:dynwiz-check)). Wenn Sie einen Wert ändern, schlagen die nächsten Schritte neue Zahlen vor, und **Erneut analysieren** (*Scan Again*) liest die Simulation erneut ein.

- **Abscheider (*Separators*):** Jeder Behälter und jeder Tank erhält eine Größe, einen Normalfüllstand und die Regelkreise, die seinen Druck und seinen Füllstand halten (Abbildung [3](#fig:dynwiz-separators)). Der Assistent legt den Gasraum eines Behälters für die Souders-Brown-Grenze und den Flüssigkeitsraum für die Ziel-Verweilzeit beim Normalfüllstand aus. Wenn Sie die Ausrichtung, den Durchmesser, die Länge oder den Füllstand ändern, berechnet die Tabelle die Verweilzeit und die Gasbelastung neu. Der Druckregelkreis verstellt das Ventil am Gasaustritt, und der Füllstandsregelkreis verstellt das Ventil am Flüssigkeitsaustritt. Wenn ein Behälter einen dritten Austritt für die schwere Flüssigkeit hat, erhält er außerdem einen Regelkreis, der den Stand der Trennschicht hält.

- **Ventile (*Valves*):** Im dynamischen Modus berechnet ein Ventil seinen Durchfluss aus den Drücken auf seinen beiden Seiten, sodass jedes Ventil einen Druckverlust, einen Durchflusskoeffizienten und eine Kennlinie benötigt (Abbildung [4](#fig:dynwiz-valves)). Wenn der Druckverlust im stationären Zustand zu klein ist, um dem Ventil Autorität über den Durchfluss zu geben, schlägt der Assistent einen Auslegungsdruckverlust vor. Für eine Flüssigkeit ist der Auslegungsdruckverlust der größere Wert von 0.7 bar und 25 % des Eintrittsüberdrucks, und für ein Gas ist er der größere Wert von 0.5 bar und 10 % des Eintrittsdrucks, wobei der Austrittsdruck mindestens bei der Hälfte des Eintrittsdrucks bleibt. Anschließend legt der Assistent den Durchflusskoeffizienten (Kv) so aus, dass das Ventil den stationären Durchfluss bei der Auslegungsöffnung durchlässt, schaltet das Ventil in den Kv-Modus und aktiviert seine Kennlinie: linear an einem Flüssigkeitsaustritt, den ein Füllstandsregelkreis verstellt, und gleichprozentig an den anderen Ventilen. Wenn ein Austritt eines Abscheiders oder eines Tanks direkt zu einem Produkt führt, fügt der Assistent dort ein Ventil ein. Wenn Sie einen Druck, die Öffnung oder den Kv-Wert ändern, berechnet die Tabelle den Rest neu.

- **Ströme (*Streams*):** Im dynamischen Modus hält jeder Strom entweder seinen Druck oder seinen Durchfluss, und das Netzwerk berechnet die jeweils andere Größe. Ein Zulauf hält seinen Durchfluss, und die Einheit, in die er eintritt, berechnet seinen Druck. Ein Produkt hält seinen Druck, und die Einheit, die es verlässt, berechnet seinen Durchfluss. Die Tabelle listet die Zuläufe, die Produkte und die dazwischenliegenden Ströme, die ihren Durchfluss halten, mit der Spezifikation auf, die jeder von ihnen halten soll.

- **Holdup, Hydraulik (*Hydraulics*), Regelung (*Control*) und Integrator:** Diese Schritte listen die übrigen Befunde auf, einen pro Zeile, mit der Einstellung und dem Wert, die der Assistent vorschlägt. Der Schritt Holdup prüft die Volumina von Reaktoren, Erhitzern, Kühlern, Wärmeübertragern, Maschinen und Kolonnenbehältern anhand der Durchflüsse, die sie führen. Der Schritt Hydraulik gibt Erhitzern, Wärmeübertragern, Pumpen und Verdichtern einen Strömungsleitwert. Der Schritt Regelung listet die Probleme der Regelkreise auf, die die Simulation bereits hat, und der Schritt Integrator legt die Integrationsschrittweite, die Dauer und die Variablen fest, die der Lauf aufzeichnet.

- **Zusammenfassung (*Summary*):** Der Assistent listet die Änderungen auf, die er anwenden wird. Wenn **Nach dem Anwenden der Änderungen einen kurzen Test ausführen** (*Run a short test after applying the changes*) markiert ist, führt der Assistent nach dem Anwenden der Änderungen einige Integrationsschritte aus.



<a id="fig:dynwiz-check"></a>
![<span id="fig:dynwiz-check" data-label="fig:dynwiz-check"></span>Der Schritt Prüfung des Dynamik-Assistenten.](images/screens111/dynwiz_check.png)

*Abbildung 2: <span id="fig:dynwiz-check" data-label="fig:dynwiz-check"></span>Der Schritt Prüfung des Dynamik-Assistenten.*





<a id="fig:dynwiz-separators"></a>
![<span id="fig:dynwiz-separators" data-label="fig:dynwiz-separators"></span>Der Schritt Abscheider des Dynamik-Assistenten.](images/screens111/dynwiz_separators.png)

*Abbildung 3: <span id="fig:dynwiz-separators" data-label="fig:dynwiz-separators"></span>Der Schritt Abscheider des Dynamik-Assistenten.*





<a id="fig:dynwiz-valves"></a>
![<span id="fig:dynwiz-valves" data-label="fig:dynwiz-valves"></span>Der Schritt Ventile des Dynamik-Assistenten.](images/screens111/dynwiz_valves.png)

*Abbildung 4: <span id="fig:dynwiz-valves" data-label="fig:dynwiz-valves"></span>Der Schritt Ventile des Dynamik-Assistenten.*



Wenn Sie auf **Fertig stellen** (*Finish*) klicken, wendet der Assistent die markierten Änderungen in der Reihenfolge der Schritte an, löst die Simulation erneut im stationären Zustand, damit der dynamische Lauf vom neuen Betriebspunkt aus startet, und führt den Test aus. Der Schritt **Ergebnis** (*Result*) listet dann die angewendeten Änderungen, das Ergebnis der stationären Lösung und das Ergebnis des Tests auf (Abbildung [5](#fig:dynwiz-result)). Wenn eine Änderung fehlschlägt oder der Test mit einem Fehler abbricht, weist der Schritt darauf hin.

Bei den Ventilen, die der Assistent auslegt, ist die Option **Dynamischer Modus: vorgegebene Durchflüsse mit der vollständigen Ventilgleichung lösen** (*Dynamic mode: solve flow specs with the full valve equation*) aktiviert, damit der dynamische Lauf dieselben Drücke erreicht wie der stationäre Zustand (Abschnitt [Ventil](33-dynamische-eigenschaften-der-grundoperationen.md#sec:valve-dynamics)).



<a id="fig:dynwiz-result"></a>
![<span id="fig:dynwiz-result" data-label="fig:dynwiz-result"></span>Der Schritt Ergebnis des Dynamik-Assistenten.](images/screens111/dynwiz_result.png)

*Abbildung 5: <span id="fig:dynwiz-result" data-label="fig:dynwiz-result"></span>Der Schritt Ergebnis des Dynamik-Assistenten.*



#### Ereignissätze

Dynamische Ereignisse sind Eigenschaftsänderungen, die in einem festgelegten Zeitschritt auftreten. Eine Gruppe dynamischer Ereignisse heißt Ereignissatz (*Event Set*).

Eigenschaftsänderungen können vom vorherigen Zustand „plötzlich“ (Sprungänderung), linear, log-linear, invers log-linear oder zufällig zwischen den beiden Zuständen übergehen (dem Referenzzustand und dem Zustand, den das Ereignis selbst festlegt).

#### Ursache-Wirkungs-Matrizen

Ursache-Wirkungs-Matrizen (*Cause-and-Effect Matrices*) bestehen aus einer Menge von Eigenschaftsänderungen, die auftreten, nachdem während der dynamischen Simulation ein Alarm aktiviert wurde. Jede Aktivierung eines Alarms löst eine Eigenschaftsänderung aus, die der Benutzer festgelegt hat.

#### Integratoren

Integratoren sind die Komponenten, die das Fließbild in einer dynamischen Simulation nacheinander ausführen. Sie können so konfiguriert werden, dass sie über eine festgelegte Dauer in festen Intervallen laufen und dabei die Löser für die Stoff- und Energiebilanzen nach Wunsch des Benutzers auslösen.

##### Überwachte Variablen

Jeder Integrator kann einen Satz überwachter Variablen haben, das heißt einen Satz von Objekteigenschaften, deren Werte nach jedem Integrationsschritt gespeichert werden. Die Werte überwachter Variablen können exportiert werden, um sie später im Tabellenblatt darzustellen.

#### Zeitpläne

Der Zeitplan (*Schedule*) ist ein Satz von Definitionen, die zusammen als *Fallstudie* im Rahmen einer dynamischen Simulation betrachtet werden können. Damit ein Zeitplan laufen kann, müssen die folgenden Elemente definiert sein:

- Zugeordneter Integrator (*Associated Integrator*) (erforderlich)

- Ereignissatz (optional)

- Ursache-Wirkungs-Matrix (optional)

- Anfangszustand des Fließbilds (*Initial Flowsheet State*) (optional)

Ein Zeitplan kann im Fenster **Integratorsteuerung** (*Integrator Controls*) ausgeführt werden. Nach dem Ausführen eines Zeitplans können die Ergebnisse (Werte der überwachten Variablen in jedem Schritt) in ein neues Tabellenblatt kopiert werden.

