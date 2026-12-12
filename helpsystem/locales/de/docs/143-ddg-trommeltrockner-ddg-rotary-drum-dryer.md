# DDG-Trommeltrockner (*DDG Rotary Drum Dryer*)

Der Block ist eine direkt befeuerte Gleichstrom-Trommel, die den Nasskuchen und den Sirup zu DDG trocknet. Der Zulauf und das heiße Gas eines Brenners treten ein; das DDG und das Abgas verlassen den Block.

- **Produkt:** Das DDG behält alle Feststoffe und das Wasser der Produktfeuchte, und es verlässt den Block bei der Produkttemperatur (standardmäßig 95 °C; 93 bis 102 °C in Anlagen \[15\]).

- **Abgas:** Das verdampfte Wasser, die flüchtigen Komponenten des Zulaufs und das heiße Gas verlassen den Block bei der Abgastemperatur. Das Wasser wird als Dampf gezählt, weil es bei seinem niedrigen Partialdruck auch unterhalb von 100 °C Dampf bleibt.

- **Wärmeverlust:** 5 % der Wärme, die das Gas abgibt, gehen über den Mantel und die Zyklone verloren (eine Schätzung).

- **Produktrückführung:** Das zurückgeführte trockene Produkt ändert die Bilanz nicht. Es legt die Feuchte des gemischten Zulaufs in der Trommel und die Trommellast fest.

- **Trommelgröße:** Die Newtonsche Dünnschichtgeschwindigkeit von Bhadra et al. \[16\], $k = 0.0351\exp(0.00898(T - 100))$ 1/min bei der mittleren Gastemperatur, ergibt die Zeit bis zur Produktfeuchte, und der Inhalt über der Schüttdichte und der Füllung ergibt das Trommelvolumen (eine Schätzung).

#### Eingaben {#eingaben-6-.unnumbered}

- **Produktfeuchte** (standardmäßig 10 %), **Produkttemperatur** und **Produktrückführung**.

- **Spezifikation:** die Abgastemperatur, für die der Block den Gasstrom löst und in den Heißgasstrom schreibt (der dann ein Zulauf des Fließbildes sein muss), oder der Strom des Heißgasstroms, für den er die Abgastemperatur löst.

- **Wärmeverlust**, **Schüttdichte des Produkts** und **Trommelfüllung**.

#### Ergebnisse {#ergebnisse-25-.unnumbered}

Der Block gibt den Produktstrom und die Produktfeuchte, die Feuchte des gemischten Zulaufs, den Gasstrom und die Temperaturen, das verdampfte Wasser und die flüchtigen Stoffe, den Wassertaupunkt und die relative Feuchte des Abgases, die Wärme des Gases über 25 °C (die Brennerleistung bezogen auf den unteren Heizwert), die Wärme je kg Wasser, den Wärmeverlust, die Trocknungsgeschwindigkeit und -zeit sowie das Trommelvolumen aus. Er warnt, wenn das Gas oberhalb von 593 °C eintritt, der Brandgrenze von Kingsly et al. \[15\], wenn der Zulauf nasser ist als die 65 bis 68 %, bei denen die Mischung an den Hubschaufeln klebt, und wenn das Abgas innerhalb von 10 K seines Taupunkts liegt.

Für das Beispiel von US 10,605,528 \[17\], 51,429 und 77,143 lb/h Zulauf mit 65 % Feuchte, getrocknet auf 12 % mit dem Gas bei 700 °F und dem Abgas bei 190 °F, ergibt der Block 3045 kJ je kg Wasser, 2.5 und 1.3 % unter den 3122 und 3085 kJ/kg des Patents, und die Produktströme liegen innerhalb von 0.2 %.

