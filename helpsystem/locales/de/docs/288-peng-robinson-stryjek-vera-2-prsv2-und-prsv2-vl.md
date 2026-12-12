# Peng-Robinson-Stryjek-Vera 2 (PRSV2 und PRSV2-VL)

PRSV2 behält den Aufbau von Peng-Robinson bei, macht aber den Alpha-Parameter temperaturabhängig:



<a id="eq:d-prsv2-kappa"></a>

\[
\begin{aligned}\kappa_{i} & =\kappa_{0,i}+\left[\kappa_{1,i}+\kappa_{2,i}\!\left(\kappa_{3,i}-T_{r,i}\right)\!\left(1-\sqrt{T_{r,i}}\right)\right]\\
 & \quad{}\times\left(1+\sqrt{T_{r,i}}\right)\!\left(0.7-T_{r,i}\right)
\end{aligned}\tag{1}
\]


mit $T_{r,i}=T/T_{c,i}$ und $\kappa_{0,i}=0.378893+1.4897153\,\omega_{i}-0.17131848\,\omega_{i}^{2}+0.0196554\,\omega_{i}^{3}$ . Weil $\kappa_{i}$ von der Temperatur abhängt, erhält die Ableitung von Alpha einen zusätzlichen Term



<a id="eq:d-prsv2-dadt"></a>

\[
\frac{da_{i}}{dT}=\Omega_{a}\frac{R^{2}T_{c,i}^{2}}{P_{c,i}}\,2\sqrt{\alpha_{i}}\left[\frac{d\kappa_{i}}{dT}\!\left(1-\sqrt{T_{r,i}}\right)-\frac{\kappa_{i}}{2\sqrt{T\,T_{c,i}}}\right]\tag{2}
\]


wobei $d\kappa_{i}/dT=(1/T_{c,i})\,d\kappa_{i}/dT_{r,i}$ durch Ableiten des obigen Ausdrucks für $\kappa_{i}$ nach $T_{r,i}$ erhalten wird. Alles Weitere folgt dem Aufbau von Peng-Robinson aus dem vorigen Abschnitt. Die Ableitung nach der Zusammensetzung differenziert zusätzlich die zusammensetzungsabhängige Mischungsregel von Stryjek-Vera.

Die Variante PRSV2-VL ersetzt diese Mischungsregel durch die Form von van Laar



<a id="eq:d-prsv2vl-aij"></a>

\[
a_{ij}=\sqrt{a_{i}a_{j}}\left(1-\frac{k_{ij}k_{ji}}{x_{i}k_{ij}+x_{j}k_{ji}}\right)\tag{3}
\]


die zwei Wechselwirkungsmatrizen enthält und von der Zusammensetzung, aber nicht von der Temperatur abhängt. Diese eine Beobachtung macht die Temperaturableitung beherrschbar: Die Klammer ist bezüglich $T$ konstant, sodass jedes $a_{ij}$ und jede daraus gebildete Summe ihren Zusammensetzungsfaktor unverändert behält und allein über das Reinstoff- $a_{i}$ differenziert wird,



<a id="eq:d-prsv2vl-daijdt"></a>

\[
\frac{\partial a_{ij}}{\partial T}=\frac{a_{ij}}{2}\left(\frac{1}{a_{i}}\frac{da_{i}}{dT}+\frac{1}{a_{j}}\frac{da_{j}}{dT}\right)\tag{4}
\]


mit $da_{i}/dT$ aus Gleichung [2](#eq:d-prsv2-dadt). Für diese Variante steht nur die Temperaturableitung in geschlossener Form zur Verfügung. Die Ableitung nach der Zusammensetzung fällt auf finite Differenzen zurück. Zwei Schutzmaßnahmen halten das analytische Ergebnis konsistent mit der Funktion, die abgeleitet wird: Die Routine verweigert die Antwort, und der Aufrufer kehrt zu finiten Differenzen zurück, wenn der Schritt zur Prüfung der Wurzel den Druck verschoben hat, weil dieser Zweig einen Term hinzufügt, von dem die Ableitung nicht gebildet wurde. Außerdem übernimmt sie dieselbe numerische Absicherung, die die Fugazitätsroutine auf ihre Korrektursumme anwendet, damit beide nie unterschiedliche Ausdrücke ableiten.

