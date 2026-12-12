# Wie die Löslichkeit berechnet wird

Die feste Phase wird als der reine gelöste Stoff angenommen. Bei Sättigung ist die Aktivität des gelösten Stoffs in der Flüssigkeit gleich dem Verhältnis der Fugazitäten des reinen Feststoffs und der reinen unterkühlten Flüssigkeit, das sich aus den Schmelzdaten ergibt:



<a id="eq:solscreen_sle"></a>

\[
\ln\left(x_{1}\gamma_{1}\right)=-\frac{\Delta H_{fus}}{R\,T}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta C_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)\tag{1}
\]


wobei $x_{1}$ der Stoffmengenanteil des gelösten Stoffs in der gesättigten Lösung ist, $\gamma_{1}$ sein Aktivitätskoeffizient, $T_{f}$ der Schmelzpunkt, $\Delta H_{fus}$ die Schmelzenthalpie beim Schmelzpunkt und $\Delta C_{p}$ die Differenz zwischen den Wärmekapazitäten der Flüssigkeit und des Feststoffs beim Schmelzpunkt. Der letzte Term entfällt, wenn die Komponente nicht $\Delta C_{p}$ hat.

Bei einem Aktivitätskoeffizientenpaket nimmt das Werkzeug $\gamma_{1}$ aus dem Modell. Bei einer Zustandsgleichung nimmt es das Verhältnis zwischen dem Fugazitätskoeffizienten des gelösten Stoffs im Gemisch und dem des reinen flüssigen gelösten Stoffs. Weil $\gamma_{1}$ von der Zusammensetzung abhängt, wird die Gleichung nach $x_{1}$ gelöst: Das Werkzeug tastet die Zusammensetzung von der unendlichen Verdünnung aufwärts ab und behält die kleinste Wurzel, die die gesättigte Lösung auf der Seite des Lösungsmittels ist, auch wenn das Modell zwei flüssige Phasen vorhersagt.

Mit $\gamma_{1}=1$ liefert die Gleichung die ideale Löslichkeit, die in jedem Lösungsmittel gleich ist. Das Werkzeug zeigt sie als Referenz neben den Kurven, auf der Basis des Stoffmengenanteils.

