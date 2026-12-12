# Laugenneutralisator (*Caustic Neutralizer*)

Das Öl und die Lauge treten in den Retentionsmischer ein, und ein Tellerseparator nimmt den Seifenstock ab. Wenn das Waschwasser angeschlossen ist, wäscht ein zweiter Separator das Öl.

- **Reaktionen:** Die Lauge neutralisiert zuerst die Phosphorsäure und dann die freien Fettsäuren, bis zum vorgegebenen Rest-FFA (0.03 %).

- **Neutralöl im Seifenstock:** Der Block entnimmt es dem Laugenüberschuss mit der Tabelle von Logan \[18\], oder der Benutzer gibt den Raffinationsfaktor vor. Ein Teil des Laugenüberschusses (standardmäßig 67 %) verseift Neutralöl zu Seife und Glycerin, was die tatsächlichen Raffinationsfaktoren derselben Tabelle ergibt.

- **Separator und Wäsche:** Nach dem Separator behält das Öl 10 ppm Phosphor und 250 ppm Seife, und nach der Wäsche 2 ppm und 40 ppm. Das Neutralöl behält 0.5 % Feuchte.

- **Energie:** Die Stromenthalpien von DWSIM lassen die Bildungsenthalpien aus, sodass der Block die Reaktionswärmen hinzufügt: $-$<!-- -->55.84 kJ/mol je Fettsäure, $-$<!-- -->156.6 kJ/mol für $\ce{H3PO4}$ und drei Neutralisationen je verseiftem Triglycerid.

Der Block ändert den Laugenstrom nicht. Er gibt den Laugenüberschuss und den Laugenstrom aus, der den Zielüberschuss ergibt, sodass der Benutzer die Lauge einstellen oder eine Anpassung verwenden kann. Außerdem gibt er die Laugenstärke in Gew.-%, Baumé und Normalität, die Raffinationsfaktoren, den Raffinationsverlust, die Ausbeute, die Seife und den Phosphor im Neutralöl, den Seifenstock, die Reaktionswärme und die Größen aus. Für das Öl mit 2.5 % FFA von Logan \[18\] bei 5, 40 und 80 % Überschuss betragen die tatsächlichen Raffinationsfaktoren 1.85, 1.61 und 1.81, gegenüber 1.86, 1.61 und 1.81.

