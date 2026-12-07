# Überblick

Das Werkzeug PVT-Analyse (*PVT Analysis*) führt ein Lagerstättenfluid von seinem PVT-Laborbericht zu einem Zustandsgleichungsmodell, das das Fließbild und ein Lagerstättensimulator verwenden können. Es leistet vier Dinge:

1.  Es charakterisiert das Fluid: Das Schwerende der berichteten Zusammensetzung (C7+ oder eine spätere Fraktion) wird in Fraktionen mit je einer Kohlenstoffzahl aufgeteilt, jede Fraktion erhält kritische Eigenschaften, und die Fraktionen werden zu wenigen Pseudokomponenten zusammengefasst.

2.  Es simuliert die Experimente des PVT-Berichts mit einer kubischen Zustandsgleichung: Sättigungsdruck, Expansion bei konstanter Zusammensetzung, Differenzialentgasung, Entspannung bei konstantem Volumen, Separatortest und Schwelltest, mit den Viskositäten des Öls und des Gases.

3.  Es passt Eigenschaften der schweren Fraktionen durch Regression an die Messdaten an und berichtet, wie gut die Daten jede angepasste Variable bestimmen.

4.  Es berechnet den Mindestmischbarkeitsdruck des Fluids mit einem Injektionsgas.

5.  Es sendet das Fluid an das Fließbild (Komponenten, Stoffdatenpaket und ein Strom) und schreibt es für einen Lagerstättensimulator, als kompositionelles Modell oder als Black-Oil-Tabellen.

Das Werkzeug gehört zur Patreon-Edition für Premium- und Premium+-Mitglieder. Es ist der Eintrag **PVT-Analyse** (*PVT Analysis*) im Menü **Extras** (*Tools*) des Fließbildes, in der klassischen und in der plattformübergreifenden Oberfläche. Das Fenster öffnet sich für jeden; **Ausführen** (*Run*), **Anpassen** (*Fit*), **An Fließbild senden** (*Send to flowsheet*) und **Exportieren** (*Export*) verlangen die Mitgliedschaft.

Das Werkzeug hat eigene Phasengleichgewichtsberechnungen. Sie hängen nicht vom Flash-Algorithmus ab, der im Fließbild gewählt ist, und das Werkzeug ändert ihn nicht.

