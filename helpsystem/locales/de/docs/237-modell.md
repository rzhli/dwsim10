# Modell

#### Bewegtes Bett

Das bewegte Bett folgt dem Penetrationsmodell von Schlünder und Mollekopf \[1\] in der Form aus \[2\]. Die Wärme überwindet zwei hintereinander geschaltete Widerstände: den Kontakt zwischen der Wand und der ersten Partikelschicht mit dem Koeffizienten $h_{ws}$ und das Eindringen in das Bett. Das Rührwerk mischt das Bett nach einer Anzahl von Umdrehungen $N_{mix}$, der Mischzahl, sodass das Bett jeweils für Zeiträume von



\[
t_{R}=\frac{N_{mix}}{n}
\]


mit der Wand in Kontakt bleibt, wobei $n$ die Drehzahl des Rührwerks ist. In jedem Zeitraum dringt eine Trocknungsfront von der Wand in das Bett ein. Die reduzierte Position der Front, $\xi$, ergibt sich aus



\[
\xi\sqrt{\pi}\,\exp\left(\xi^{2}\right)\left[1+\left(\frac{h_{ws}}{h_{dry}}-1\right)\mathrm{erf}\left(\xi\right)\right]=\left(\frac{h_{ws}}{h_{dry}}-1\right)\frac{c_{p,s}\left(T_{w}-T_{b}\right)}{X\,\lambda}
\]


wobei $X$ der Lösungsmittelgehalt des Betts in kg pro kg trockenem Feststoff ist, $\lambda$ die Verdampfungswärme, $c_{p,s}$ die Wärmekapazität des Feststoffs, $T_{w}$ die Wandtemperatur und $T_{b}$ die Betttemperatur. Die Koeffizienten sind



\[
h_{sb,dry}=\frac{2}{\sqrt{\pi}}\sqrt{\frac{k\,\rho\,c_{p,s}}{t_{R}}}\qquad\frac{1}{h_{dry}}=\frac{1}{h_{ws}}+\frac{1}{h_{sb,dry}}\qquad\frac{1}{h_{wet}}=\frac{1}{h_{ws}}+\frac{\mathrm{erf}\left(\xi\right)}{h_{sb,dry}}
\]


wobei $k$ die Wärmeleitfähigkeit und $\rho$ die Schüttdichte des trockenen Betts ist. Die Trocknungsrate pro Einheit der beheizten Fläche beträgt



\[
N_{v}=\frac{h_{wet}\left(T_{w}-T_{b}\right)\exp\left(-\xi^{2}\right)}{\lambda}
\]


Am Ende des Zeitraums wird das Bett gemischt: Sein Lösungsmittelgehalt sinkt um die verdampfte Menge, und seine Temperatur steigt mit dem Teil der Wärme, der in den getrockneten Partikeln verblieben ist. Solange das Bett viel Flüssigkeit enthält, verdampft fast die gesamte Wärme Lösungsmittel, und das Bett bleibt nahe der Siedetemperatur. Wenn es trocknet, erwärmt sich das Bett in Richtung der Wandtemperatur, und die Rate sinkt. Das Modell liefert die fallende Rate ohne kritischen Feuchtegehalt.

Bevor die Flüssigkeit siedet, wird das feuchte Bett mit denselben zwei Widerständen von der Feedtemperatur auf die Siedetemperatur erwärmt.

#### Ruhendes Bett

In einem Hordentrockner wird das Bett nicht gemischt. Eine Trocknungsfront wandert von der beheizten Platte in das Bett, und die Wärme überwindet den Kontaktwiderstand und die getrocknete Schicht hinter der Front:



\[
N_{v}=\frac{T_{w}-T_{s}}{\lambda\left(\dfrac{1}{h_{ws}}+\dfrac{a}{k}\right)}
\]


wobei $T_{s}$ die Siedetemperatur und $a$ die Dicke der getrockneten Schicht ist. Die Front rückt vor, bis das im Bett verbleibende Lösungsmittel den Zielwert erreicht. Die Tiefe des Betts ergibt sich aus dem trockenen Feststoff der Charge, der Schüttdichte und der beheizten Fläche. In diesem Modus hat der Dampf die Zusammensetzung der Flüssigkeit im Kuchen.

#### Kontakt zwischen der Wand und den Partikeln

Der Kontaktkoeffizient folgt Schlünder \[3\]. Er hängt vom Partikeldurchmesser, von der Wärmeleitfähigkeit des Dampfs und vom Druck ab, und zwar über die mittlere freie Weglänge der Dampfmoleküle, und er sinkt, je tiefer das Vakuum wird. Stattdessen kann ein Wert vorgegeben werden.

