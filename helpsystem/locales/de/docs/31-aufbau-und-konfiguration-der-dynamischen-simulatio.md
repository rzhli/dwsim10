# Aufbau und Konfiguration der dynamischen Simulation

#### Einrichtung des dynamischen Modells

Ein dynamisches Modell kann in DWSIM konfiguriert werden, indem man von einem gelösten Fließbild im stationären Modus ausgeht. Außerdem muss jeder Stoffstrom an der Systemgrenze eine Druck- oder eine Durchflussspezifikation haben. Im dynamischen Modus bestimmt eine Grundoperation „Ventil“, die mit diesen Strömen verbunden ist, die Beziehungen zwischen Druck und Durchfluss für den Rest des Fließbilds, während die übrigen Grundoperationen in jedem Zeitschritt gelöst werden (Abbildung [1](#fig:dyn1)).



<a id="fig:dyn1"></a>
![<span id="fig:dyn1" data-label="fig:dyn1"></span>Beispiel für ein gültiges Fließbild für den dynamischen Modus. Beide Ströme an der Systemgrenze sind mit Ventilen verbunden. Der Eintrittsstrom hat eine Durchflussspezifikation, während der Austrittsstrom druckspezifiziert ist.](images/screens60/dyn1.png)

*Abbildung 1: <span id="fig:dyn1" data-label="fig:dyn1"></span>Beispiel für ein gültiges Fließbild für den dynamischen Modus. Beide Ströme an der Systemgrenze sind mit Ventilen verbunden. Der Eintrittsstrom hat eine Durchflussspezifikation, während der Austrittsstrom druckspezifiziert ist.*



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

