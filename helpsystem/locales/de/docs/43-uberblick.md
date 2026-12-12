# Überblick

Das Werkzeug Lagerstättenkopplung (*Reservoir Coupling*) führt eine Lagerstättensimulation zusammen mit dem Sammelnetz und der Prozessanlage eines DWSIM-Fließbildes aus. Die Lagerstätte wird von OPM Flow gelöst, dem quelloffenen Black-Oil-Simulator der Initiative Open Porous Media, und zwar aus einer gewöhnlichen Lagerstättenmodelldatei, die Lagerstätteningenieure als Deck bezeichnen (`.DATA`-Datei). Die Oberfläche ist das offene Fließbild: ein Rohrnetz (*Pipe Network*), das die Bohrungen sammelt, gefolgt von der Ausrüstung, die die Simulation sonst noch enthält.

Die beiden Modelle tauschen einmal pro Berichtsschritt des Lagerstättenmodells Informationen aus:

1.  Die Lagerstätte rechnet einen Berichtsschritt mit einer Grenze für den Bohrlochkopfdruck (THP) an jeder Förderbohrung und liefert die Öl-, Gas- und Wasserraten jeder Bohrung zurück.

2.  Die Raten werden an jedem Bohrlochkopf zu einem Kompositionsstrom, das Fließbild wird gelöst, und das Rohrnetz liefert den Druck zurück, den jeder Bohrlochkopf braucht, um seine Förderung abzugeben.

3.  Dieser Druck, untergedämpft, ist die THP-Grenze der Bohrung im nächsten Berichtsschritt.

4.  Werte aus dem gelösten Fließbild können auch für den nächsten Schritt an die Lagerstätte geschickt werden: eine Injektionsrate, ein Förderlimit einer Gruppe oder das Lift-Gas, das den Bohrungen zur Verfügung steht.

Der Austausch ist explizit: Jede Seite sieht die andere mit einer Verzögerung von einem Berichtsschritt. Kurze Berichtsschritte und der Relaxationsfaktor halten die beiden konsistent.

Das Werkzeug gehört zur Patreon-Edition für Premium+-Mitglieder. Es ist der Eintrag **Lagerstättenkopplung (OPM Flow)** (*Reservoir Coupling (OPM Flow)*) im Menü **Extras** (*Tools*) des Fließbildes, in der klassischen und in der plattformübergreifenden Oberfläche.

#### Was benötigt wird

Eine Linux-Umgebung für OPM Flow:  
Unter Windows läuft der Lagerstättensimulator im Windows-Subsystem für Linux (WSL), das mit einer Distribution wie Ubuntu installiert sein muss. Unter Linux läuft er direkt. Für macOS gibt es kein Paket von OPM Flow.

Python 3 in dieser Umgebung:  
mit dem Modul `venv` (`sudo apt install python3 python3-venv` unter Ubuntu).

OPM Flow:  
vom Werkzeug selbst aus dem Python Package Index in eine eigene Python-Umgebung installiert (etwa 300 MB). OPM Flow ist freie Software unter der GPL und wird nicht mit DWSIM ausgeliefert.

Ein Lagerstättenmodell:  
in dem jeder Förderbohrung, die gekoppelt werden soll, eine THP-Grenze und eine Lift-Tabelle (`VFPPROD`) in `WCONPROD` zugewiesen sind.

Ein Fließbild:  
mit einem Rohrnetz, das für jede Förderbohrung einen Source-Block hat, jeweils an einen Stoffstrom angeschlossen, sowie mit zwei Stoffströmen, die die Zusammensetzung des Stocktank-Öls und des Separatorgases angeben.

