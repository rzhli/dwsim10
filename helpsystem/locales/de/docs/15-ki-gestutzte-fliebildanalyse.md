# KI-gestützte Fließbildanalyse

DWSIM integriert den KI-Assistenten an mehreren wichtigen Stellen direkt in den Simulationsablauf. Wenn der KI-Assistent installiert ist, kann der Assistent Neue Simulation (*New Simulation*) ihn um ein Ausgangsfließbild des gewählten Prozesses bitten oder um eine ganze Simulation, die aus einer Beschreibung des Prozesses erstellt wird (Abschnitt [Assistent Neue Simulation](06-simulation.md#sec:new-simulation-wizard)).

In jedem geöffneten Fließbild übermitteln die Schaltflächen **Erkenntnisse abrufen** (*Get Insights*) und **Fehlerbehebung** (*Troubleshoot*) in der Symbolleiste den gesamten Zustand des Fließbildes an den Assistenten und zeigen eine strukturierte Analyse in einem Markdown-Viewer an. Die erste Schaltfläche konzentriert sich auf Optimierungsmöglichkeiten, die zweite auf die Diagnose von Konvergenz- oder Konfigurationsproblemen.




![KI-Erkenntnisse für das aktuelle Fließbild.](images/screens100/a4.png)

*KI-Erkenntnisse für das aktuelle Fließbild.*



Beide Aktionen sind für einzelne Grundoperationen auch über einen Rechtsklick auf die PFD-Zeichenfläche verfügbar. Wenn Sie außerdem mit der rechten Maustaste auf ein bestimmtes Objekt klicken und **Erkenntnisse abrufen** (*Get Insights*) wählen, erhalten Sie eine gezielte Analyse dieser Grundoperation oder dieses Stoffstroms. Für alle diese Funktionen muss der DWSIM-Assistent-Server laufen und mindestens ein LLM-Backend konfiguriert sein.




![KI-Erkenntnisse für die aktuelle Grundoperation.](images/screens100/14.png)

*KI-Erkenntnisse für die aktuelle Grundoperation.*



