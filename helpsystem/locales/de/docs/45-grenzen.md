# Grenzen

- Das Lagerstättenmodell ist ein Black-Oil-Modell. Die Zusammensetzung des Bohrungsstroms an der Oberfläche ergibt sich aus den Öl-, Gas- und Wasserraten und aus den beiden festen Zusammensetzungen.

- Die Kopplung ist explizit, mit einer Verzögerung von einem Berichtsschritt.

- Förderbohrungen mit THP-Regelung und Lift-Tabelle werden gekoppelt. Die Gaslift-Optimierung des Lagerstättensimulators lässt sich nicht vom Fließbild aus steuern; die Lift-Gas-Rückführung verwendet feste Anteile.

- Ein Lauf löst das Fließbild einmal pro Berichtsschritt, sodass die Laufzeit von der Größe des Netzes bestimmt wird: Sekunden pro Schritt bei wenigen Bohrungen, Minuten bei Dutzenden von Bohrungen.

