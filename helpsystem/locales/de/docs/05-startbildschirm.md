# Startbildschirm

Wenn DWSIM startet, zeigt es den Startbildschirm an (Abbildung [1](#fig:figura-boasvindas)). Der Bildschirm füllt das Hauptfenster aus, bis Sie eine Simulation erstellen oder öffnen. Sie können ihn mit der Schaltfläche in seiner oberen rechten Ecke schließen, und mit Ansicht \> Startseite (*View \> Home Screen*) zeigen Sie ihn wieder an.



<a id="fig:figura-boasvindas"></a>
![Die Startseite des DWSIM-Startbildschirms.](images/screens110/welcome_classic.png)

*Abbildung 1: Die Startseite des DWSIM-Startbildschirms.*



Die Leiste auf der linken Seite zeigt den Namen und die Version von DWSIM sowie die vier Seiten des Bildschirms. Am unteren Rand der Leiste zeigt DWSIM Ihre Mitgliedschaftsstufe und einen Link an, der die Stufen miteinander vergleicht. Die vier Seiten sind die folgenden:

- **Startseite (*Start Page*):** Diese Seite zeigt in einer Zeile die Simulationen, die Sie zuletzt geöffnet haben, und die Karten, mit denen Sie die wichtigsten Aufgaben starten. Die Karten sind in fünf Gruppen angeordnet: Simulieren, Sicherheit und Druckentlastung (*Safety and Relief*), Strömung und Förderung (*Flow and Production*), Anlagenbetrieb (*Plant Operation*) und Daten.

- **Zuletzt verwendete Dateien (*Recent Files*):** Diese Seite listet alle Simulationen auf, die Sie kürzlich geöffnet haben. Wenn Sie auf eine Simulation klicken, zeigt der Bereich auf der rechten Seite ihr Stoffdatenpaket, ihre Komponenten und eine Zusammenfassung des Fließbildes an, und ein Doppelklick öffnet sie.

- **Beispiele und Fälle (*Examples and Cases*):** Diese Seite listet die mit DWSIM installierten Beispiele und die Fälle der Online-Fallbibliothek (*Case Library*) auf (Abbildung [2](#fig:welcome-examples)). Sie können sie nach Industriezweig, nach Art der Untersuchung und nach Quelle filtern. Die Links neben dem Quellenfilter öffnen das Repository der Fallbibliothek und die Seite, auf der Sie einen Fall beisteuern können.

- **Lernen (*Learn*):** Diese Seite verweist auf dieses Benutzerhandbuch als PDF und als HTML, auf die Online-Tutorials, auf die API-Dokumentation, auf die Literatur über DWSIM und auf die Seite, auf der Sie das Projekt unterstützen können.



<a id="fig:welcome-examples"></a>
![Die Seite Beispiele und Fälle des Startbildschirms.](images/screens110/welcome_examples_classic.png)

*Abbildung 2: Die Seite Beispiele und Fälle des Startbildschirms.*



Wenn Sie auf eine Karte klicken, öffnet DWSIM einen kurzen Assistenten. Der Assistent fragt die wenigen Angaben ab, die die Aufgabe benötigt, erstellt das Fließbild und öffnet dann das Werkzeug. Die Karten sind die folgenden:

- **Neue Simulation (*New Simulation*):** Sie wählen die Komponenten, das Stoffdatenpaket und einen typischen Prozess, und DWSIM beginnt mit einem fertigen Fließbild.

- **Neue dynamische Simulation (*New Dynamic Simulation*):** Der Assistent macht aus einem konvergierten stationären Fließbild ein dynamisches Modell mit Reglern, Ereignissen und einem Integrator.

- **Aus einer Zeichnung oder einem anderen Simulator (*From a Drawing or Another Simulator*):** DWSIM erstellt das Fließbild aus einem PFD oder einem P&ID, oder es importiert eine Simulation, die in einem anderen Simulator erstellt wurde. Die Karte erscheint, wenn der Zeichnungsimport oder der Simulationsimport installiert ist.

- **Dem KI-Assistenten beschreiben (*Describe It to the AI Assistant*):** Sie beschreiben den Prozess mit Ihren eigenen Worten, und der Assistent erstellt das Fließbild. Die Karte erscheint, wenn der KI-Assistent installiert ist.

- **Druckentlastungsstudie (*Depressurization Study*):** Die Studie verfolgt den Druck und die Temperatur eines Behälters während der Druckentlastung, mit oder ohne Brandeinwirkung.

- **Fackelnetz (*Flare Network*):** Sie bewerten ein bestehendes Fackelnetz, oder Sie legen ein neues anhand der Entlastungslasten aus. Diese Karte benötigt Stufe 3.

- **Löschwassersystem (*Fire Water System*):** Sie legen ein Hydranten-, Sprinkler-, Flutungs- oder Schaumsystem nach dem Standard des Standorts aus oder prüfen es. Diese Karte benötigt Stufe 3.

- **Prozesssicherheitsstudie (*Process Safety Study*):** Sie führen an einem Fließbild eine HAZOP, eine vorläufige Gefahrenanalyse, eine LOPA oder ein Änderungsmanagement durch. Diese Karte benötigt Stufe 2.

- **Integrierte Förderung (*Integrated Production*):** DWSIM koppelt die Lagerstätte, die Bohrungen und das Sammelnetz bis zum Eintritt in die Anlage. Diese Karte benötigt Stufe 3.

- **Digitaler Zwilling (*Digital Twin*):** Sie verbinden ein Fließbild mit den Daten der Anlage und verfolgen den Prozess, während er läuft. Diese Karte benötigt Stufe 3.

- **Bedienertraining (*Operator Training*):** Sie erstellen aus einem dynamischen Fließbild einen Operator-Trainingssimulator mit einer HMI und geführten Übungen. Diese Karte benötigt Stufe 3.

- **Komponenten und Daten (*Compounds and Data*):** Sie erstellen Komponenten und Feststoffe, regressieren Wechselwirkungsparameter und verwalten die Komponentendatenbanken.

Wenn eine Karte eine Mitgliedschaftsstufe benötigt, zeigt sie die Stufe als Abzeichen an (L2 oder L3). Wenn Ihre Stufe niedriger ist als die Stufe, die die Karte benötigt, zeigt die Karte zusätzlich ein Schloss an, und ein Klick darauf öffnet den Vergleich der Stufen.

Im Hauptfenster von DWSIM werden die folgenden Elemente angezeigt:

- ***Menüleiste*** mit Schaltflächen zum Öffnen, Speichern und Erstellen von Simulationen, Komponenten-Editor- und Datenregressionsfällen, zur Konfiguration der aktiven Simulation, zu den allgemeinen Einstellungen, zum Starten von Werkzeugen, zur Konfiguration des Anzeigemodus der untergeordneten Fenster usw.;

- ***Schaltflächenleiste,*** zum Öffnen, Speichern und Erstellen von stationären Simulationen sowie von Komponenten-Editor- und Datenregressionsfällen.

Es gibt verschiedene Wege, auf die gebräuchlichsten Operationen mit Simulationsdateien und mit Komponenten-Editor- und Datenregressionsfällen zuzugreifen: Öffnen, Speichern und Erstellen. In den nächsten Abschnitten werden Sie durch die notwendigen Schritte geführt, um eine stationäre Simulation, einen Komponenten-Editor und/oder einen Datenregressionsfall zu erstellen und zu konfigurieren.

