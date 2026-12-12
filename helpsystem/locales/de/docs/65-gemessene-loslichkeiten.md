# Gemessene Löslichkeiten

Gemessene Löslichkeiten werden zeilenweise eingegeben, und zwar als das Lösungsmittel, die Temperatur in der Einheit des Fließbildes und der Stoffmengenanteil des gelösten Stoffs in der gesättigten Lösung, durch Semikolons getrennt:

    Ethanol; 25; 0.024
    Ethanol; 40; 0.050
    Toluene; 25; 0.29

Das Dezimaltrennzeichen ist das des Betriebssystems. Das Lösungsmittel muss eine Komponente der Simulation sein, mit dem Namen, den das Fließbild zeigt. Die Punkte erscheinen als Marker im Diagramm der Löslichkeitskurven, in der Farbe der Kurve ihres Lösungsmittels, und auf der Registerkarte Gemessen.

Der Aktivitätskoeffizient eines gemessenen Punkts ist derjenige, den die Schmelzdaten dafür ergeben, die rechte Seite von Gleichung [1 (Wie die Löslichkeit berechnet wird)](61-wie-die-loslichkeit-berechnet-wird.md#eq:solscreen_sle) geteilt durch den gemessenen Stoffmengenanteil. Der Vergleich mit dem des Modells zeigt, ob eine Abweichung von den Wechselwirkungsparametern kommt. Wenn die beiden übereinstimmen und die Löslichkeiten trotzdem von anderen Quellen abweichen, sind die Schmelzdaten die Stelle, an der man suchen sollte.

