# Modell

#### Gefrieren

Das Produkt einer Vial wird als ein Block betrachtet, der mit der Stellfläche Wärme austauscht, mit dem Wärmeübergangskoeffizienten beim Einfrieren und der Außenfläche der Vial. Die Stellfläche geht mit der Rampenrate von der Feedtemperatur auf die Stellflächentemperatur beim Einfrieren und hält diese für die Haltezeit. Das Produkt kühlt als Flüssigkeit bis zur Keimbildungstemperatur ab, bei der die Unterkühlung als Eis freigesetzt wird. Danach gefriert es bei der Gefriertemperatur und kühlt als Feststoff weiter ab. Der Block warnt, wenn das Produkt am Ende des Schritts nicht vollständig gefroren ist.

#### Primärtrocknung

Das Eis sublimiert an einer Front, die von der Oberseite des Kuchens zum Boden der Vial wandert. In jedem Moment ist die Wärme, die die Front erreicht, gleich der Wärme, die der Dampf aufnimmt, der sie verlässt \[1\]:



\[
\frac{T_{sh}-T_{sub}}{\dfrac{1}{K_{v}A_{v}}+\dfrac{L_{f}}{k_{ice}A_{p}}}=\Delta H_{s}\,\frac{A_{p}\left(P_{ice}\left(T_{sub}\right)-P_{ch}\right)}{R_{p}}
\]


wobei $T_{sh}$ die Temperatur der Stellfläche, $T_{sub}$ die Temperatur der Front, $A_{v}$ und $A_{p}$ die äußere und die innere Fläche der Vial, $L_{f}$ die Dicke der gefrorenen Schicht, die noch in der Vial ist, $k_{ice}$ die Wärmeleitfähigkeit von Eis, $\Delta H_{s}$ die Sublimationswärme, $P_{ice}$ der Dampfdruck von Eis und $P_{ch}$ der Kammerdruck ist. Der Wärmeübergangskoeffizient der Vial hängt vom Kammerdruck ab und der Widerstand der getrockneten Schicht von deren Dicke $L_{d}$:



\[
K_{v}=K_{C}+\frac{K_{P}\,P_{ch}}{1+K_{D}\,P_{ch}}\qquad R_{p}=R_{0}+\frac{A_{1}\,L_{d}}{1+A_{2}\,L_{d}}
\]


Die Gleichung wird nach $T_{sub}$ gelöst, und die Front rückt mit der Sublimationsrate vor, bis das Eis verschwunden ist. Die Temperatur am Boden der Vial, der wärmsten Stelle des Produkts, wird mit der Kollapstemperatur der Formulierung verglichen. Der Dampfdruck und die Sublimationswärme von Eis stammen aus den Korrelationen von Murphy und Koop \[2\].

Die Dicke der gefrorenen Schicht ergibt sich aus den Volumina von Eis und gelösten Stoffen in der Vial, mit der Dichte des Feeds aus dem Stoffdatenpaket.

#### Sekundärtrocknung

Das Wasser, das nach der Primärtrocknung am Feststoff gebunden bleibt, verlässt ihn durch Desorption. Das Produkt folgt der Stellflächentemperatur, und die Feuchte $w$ in kg Wasser pro kg trockenem Feststoff sinkt mit einer Rate, die proportional zu ihrem Abstand von der Gleichgewichtsfeuchte ist:



\[
\frac{dw}{dt}=-k\left(T\right)\left(w-w_{eq}\right)\qquad k\left(T\right)=k_{ref}\exp\left[-\frac{E_{a}}{R}\left(\frac{1}{T}-\frac{1}{T_{ref}}\right)\right]
\]


Der Schritt endet, wenn die Feuchte den Zielwert erreicht.

