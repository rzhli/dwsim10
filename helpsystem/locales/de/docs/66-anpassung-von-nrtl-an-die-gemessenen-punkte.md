# Anpassung von NRTL an die gemessenen Punkte

Ein prädiktives Modell liefert die Löslichkeit eines neuen Moleküls selten mit der Genauigkeit, die ein Kristallisationsentwurf braucht. Wenn einige Löslichkeiten gemessen wurden, kann das NRTL-Modell an sie angepasst und dann im Fließbild verwendet werden.

Wenn ein NRTL-Stoffdatenpaket gewählt ist und die gemessenen Löslichkeiten eingegeben sind, passt **NRTL an gemessene Punkte anpassen** (*Fit NRTL to measured points*) die beiden Wechselwirkungsenergien des gelösten Stoffs mit jedem Lösungsmittel an, das gemessene Punkte hat. Die Registerkarte Meldungen zeigt für jedes Paar die angepassten Energien, die des Pakets zuvor, die Abweichung vorher und nachher und die Löslichkeit des Modells bei jeder gemessenen Temperatur neben dem Messwert. Ein Lösungsmittel mit nur einem Punkt erhält einen Wert für beide Energien. Der Nichtzufälligkeitsfaktor behält den Wert, den das Paar schon hat, oder 0.3.

Die Anpassung erfolgt an einer privaten Kopie des Pakets, sodass sich zu diesem Zeitpunkt nichts im Fließbild ändert. **Im Paket speichern** (*Store in package*) schreibt die angepassten Paare in das Stoffdatenpaket des Fließbildes und ersetzt die Parameter, die diese Paare hatten. Klicken Sie danach auf **Ausführen** (*Run*), um die neuen Kurven zu sehen, und speichern Sie das Fließbild, um die Parameter zu behalten.

Einige Faustregeln:

- Zwei Energien, die an zwei oder drei Punkte angepasst werden, reproduzieren diese Punkte und sagen wenig über das, was dazwischen und darüber hinaus liegt. Fünf oder mehr Punkte über den Temperaturbereich des Prozesses ergeben eine Kurve, der man innerhalb dieses Bereichs vertrauen kann.

- Die Anpassung folgt den gemessenen Temperaturen. Oberhalb der höchsten kann die angepasste Kurve schneller ansteigen als die wirkliche; prüfen Sie sie, bevor Sie das Modell zur Auslegung eines Lösungsschritts verwenden.

- Die Anpassung nimmt die Schmelzdaten des gelösten Stoffs oder der gewählten festen Form als gegeben. Ein Fehler in der Schmelzenthalpie wird innerhalb des angepassten Bereichs von den Wechselwirkungsenergien aufgefangen und tritt außerhalb davon zutage.

- Es wird nur das Paar aus dem gelösten Stoff und jedem Lösungsmittel angepasst. Die Paare zwischen Lösungsmitteln behalten die Parameter des Pakets.

