# Feste Formen

Eine Komponente, die in mehr als einer Form kristallisiert (Polymorphe), kann die Liste ihrer Formen haben. Die Liste wird im Komponenteneditor eingegeben, in der Gruppe Feststoff, im Feld **Feste Formen (Polymorphe)** (*Solid forms (polymorphs)*). Jede Form wird geschrieben als ihr Name, Schmelzpunkt in K, Schmelzenthalpie in kJ/mol und optional die Änderung der Wärmekapazität beim Schmelzen in J/(mol.K) und die Dichte in kg/m<sup>3</sup>, durch Semikolons getrennt, mit einem senkrechten Strich zwischen den Formen:

    Form I; 441.75; 28.1 | Form II; 429.55; 27.6

Die Liste allein ändert keine Berechnung. Das Feld **Solid form in use** direkt darunter nimmt den Namen einer der Formen und kopiert ihre Daten in den Schmelzpunkt, die Schmelzenthalpie und die Änderung der Wärmekapazität der Komponente, die dann jede Fest-Flüssig-Berechnung der Simulation verwendet: die Flashs mit Feststoffen, der Kristallisator und dieses Werkzeug.

Jede Form hat ihre eigene rechte Seite in Gleichung [1 (Wie die Löslichkeit berechnet wird)](61-wie-die-loslichkeit-berechnet-wird.md#eq:solscreen_sle). Bei einer gegebenen Temperatur ist die Form mit dem niedrigsten Wert die stabile, und sie ist auch die am wenigsten lösliche; eine metastabile Form löst sich stärker. Zwei Formen sind monotrop, wenn dieselbe bis zu ihrem Schmelzpunkt stabil ist, und enantiotrop, wenn die stabile Form bei einer Umwandlungstemperatur unterhalb beider Schmelzpunkte wechselt.

Bei einem Namen im Feld **Feste Form des gelösten Stoffs** (*Solid form of the solute*) wird die Studie für diese Form berechnet, unabhängig davon, welche Form die Komponente in Verwendung hat. Wenn der gelöste Stoff Formen hat, zeigt die Registerkarte Meldungen die stabile Form bei der kalten Temperatur, um wie viel besser löslich die anderen Formen dort sind und für jedes Paar, ob es monotrop oder enantiotrop ist, mit der Umwandlungstemperatur. Der Kristallisator hat dieselbe Auswahl in seinem Feld **Crystal Form**.

Der Vergleich zwischen den Formen beruht allein auf ihren Schmelzdaten. Kleine Fehler in den Schmelzenthalpien verschieben eine Umwandlungstemperatur um Dutzende Kelvin, sodass eine hier berechnete Umwandlung ein Hinweis ist, der experimentell zu bestätigen ist. Die verwendete Form wechselt nicht von selbst, wenn die Temperatur eine Umwandlung überschreitet.

