# Unsicherheit und Kalibrierung

*Hilfsprogramme \> Abwasser-Werkzeuge \> Unsicherheit und Kalibrierung* (*Utilities \> Wastewater Tools \> Uncertainty and Calibration*) funktioniert mit jedem Fließbild, weil es Objekteigenschaften über ihre Namen liest und schreibt:

- die **Unsicherheitsanalyse** zieht die gewählten Eingaben aus Gleich-, Dreiecks-, Normal- oder Lognormalverteilungen durch Latin-Hypercube-Sampling, löst das Fließbild für jede Stichprobe und gibt die Statistik der Ausgaben, ein Histogramm und die standardisierten Regressionskoeffizienten mit dem $R^{2}$ des linearen Modells an (Sin et al. 2011);

- die **Parameterschätzung** passt beschreibbare Eigenschaften an stationäre Fälle oder an eine Zeitreihe eines dynamischen Laufs durch gewichtete kleinste Quadrate (Levenberg-Marquardt) an und gibt die Standardfehler, die 95%-Intervalle, die Korrelation und den Kollinearitätsindex nach Brun et al. (2001) an.

Der Aufbau und die Daten werden in einer Datei `.dwcal` gespeichert, die sich von selbst öffnet, wenn sie mit demselben Namen neben dem Fließbild liegt. Wenn zwei Parameter stark korrelieren (wie die autotrophen Wachstums- und Zerfallsraten bei Ablaufdaten), unterschätzen ihre Einzelparameter- Intervalle die Unsicherheit, und der Kollinearitätsindex weist darauf hin.

