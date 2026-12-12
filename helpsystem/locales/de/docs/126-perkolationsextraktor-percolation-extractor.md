# Perkolationsextraktor (*Percolation Extractor*)

Die Flocken treten am Miscella-Ende ein und das Lösungsmittel am anderen Ende, und sie treffen im Gegenstrom in einer Kaskade idealer Stufen aufeinander (Earle \[14\]). Auf jeder Stufe hat die von den Feststoffen gehaltene Lösung den Ölgehalt der Miscella, die von ihnen abläuft, und die Feststoffe halten auf jeder Stufe dieselbe Masse an Lösung je kg öl- und lösungsmittelfreier Feststoffe. Die Waschstufen folgen dann der Kremser-Gleichung, und die Anzahl der Stufen kann gebrochen sein.

#### Eingaben {#eingaben-2-.unnumbered}

- **Spezifikation:** die Anzahl idealer Stufen, die Ölausbeute oder das Restöl im Schrot (Öl bezogen auf Öl und Feststoffe, sobald das Lösungsmittel entfernt ist). Bei den letzten beiden findet der Block die Anzahl der Stufen.

- **Von den Feststoffen gehaltene Lösung:** standardmäßig 0.5 kg/kg; in Anlagen 0.45 bis 0.65.

- **Verweilzeit, Schüttdichte des Bettes und Betttiefe**, für das Bettvolumen und den Durchmesser eines Rotationsextraktors.

#### Ergebnisse {#ergebnisse-21-.unnumbered}

Der Block gibt das Öl in der vollen Miscella, die Ölausbeute, das Öl und das Lösungsmittel im Lex, das Restöl im Schrot, das Verhältnis von Lösungsmittel zu Flocken, die idealen Stufen, den Strippfaktor, die Austrittstemperatur, das Bettvolumen und den Durchmesser aus. Die Hinweise listen das Öl in der Miscella jeder Stufe auf. Der Block warnt, wenn das Verhältnis von Lösungsmittel zu Flocken außerhalb von 0.6 bis 1.5 liegt, weil industrielle Extraktoren mit 0.8 bis 1.0 arbeiten.

Für den Extraktor einer 125-t/h-Anlage, die Potrich \[15\] beschreibt, ergibt der Block eine Miscella von 75.68 t/h mit 32.96 % Öl (75.76 t/h und 32.93 % in der Dissertation) und einen Lex mit 31.98 % Hexan und 0.540 % Öl (31.90 % und 0.54 %). Die Anlage arbeitet wie 4.15 ideale Stufen.

