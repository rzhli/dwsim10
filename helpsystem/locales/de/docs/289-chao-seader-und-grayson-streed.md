# Chao-Seader und Grayson-Streed

Diese beiden sind halbempirische Korrelationen und keine Zustandsgleichungen, und beide sind explizit in der Temperatur. Auf der Flüssigkeitsseite gibt es daher keine kubische Wurzel zu verfolgen und keine Iteration aufzulösen, wodurch ihre Ableitungen in diesem Anhang am direktesten sind. Der Fugazitätskoeffizient der Flüssigkeit ist das Produkt aus einem Reinstoffterm und einem Aktivitätskoeffizienten der regulären Lösung,



<a id="eq:d-cs-phi"></a>

\[
\varphi_{i}^{L}=\nu_{i}\,\gamma_{i},\qquad\log_{10}\nu_{i}=\log_{10}\nu_{i}^{(0)}+\omega_{i}^{\mathrm{CS}}\log_{10}\nu_{i}^{(1)}\tag{1}
\]


wobei $\log_{10}\nu_{i}^{(0)}$ ein Polynom in der reduzierten Temperatur $T_{r,i}$ mit druckabhängigen Schlussgliedern ist, $\log_{10}\nu_{i}^{(1)}$ ein zweites Polynom allein in $T_{r,i}$ und $\omega_{i}^{\mathrm{CS}}$ der azentrische Faktor nach Chao-Seader. Diese letzte Größe ist getrennt vom gewöhnlichen azentrischen Faktor tabelliert, und die beiden dürfen nicht vertauscht werden: Wenn man den einen durch den anderen ersetzt, bleiben die Fugazitätskoeffizienten selbst unverändert, aber allein die Ableitung der Flüssigkeit erhält einen systematischen Fehler von mehreren zehn Prozent. Genau diese Art von Fehler soll eine Verifikation gegen finite Differenzen aufdecken. Term für Term abgeleitet und vom dekadischen Logarithmus umgerechnet ergibt sich



<a id="eq:d-cs-dnudt"></a>

\[
\frac{\partial\ln\nu_{i}}{\partial T}=\frac{\ln10}{T_{c,i}}\left(\frac{d\log_{10}\nu_{i}^{(0)}}{dT_{r,i}}+\omega_{i}^{\mathrm{CS}}\frac{d\log_{10}\nu_{i}^{(1)}}{dT_{r,i}}\right)\tag{2}
\]


Der Aktivitätskoeffizient ist der Ausdruck der regulären Lösung $\ln\gamma_{i}=V_{i}\left(\delta_{i}-\bar{\delta}\right)^{2}/(RT)$ mit $\bar{\delta}=\sum_{j}x_{j}V_{j}\delta_{j}\big/\sum_{j}x_{j}V_{j}$ . Die Molvolumina und die Löslichkeitsparameter werden als Konstanten behandelt, sodass die gesamte Temperaturabhängigkeit in $1/T$ und



<a id="eq:d-cs-dgammadt"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial T}=-\frac{\ln\gamma_{i}}{T}\tag{3}
\]


Die Dampfphase beider Korrelationen ist Redlich-Kwong, und zwei Eigenschaften dieser Gleichung leisten den größten Teil der Arbeit. Erstens gilt $a_{i}\propto T^{-1/2}$ , während $b_{i}$ konstant ist, sodass das Gemisch- $a_{m}$ dieselbe Potenz erbt und



<a id="eq:d-cs-dabdt"></a>

\[
\frac{\partial A}{\partial T}=-\frac{5A}{2T},\qquad\frac{\partial B}{\partial T}=-\frac{B}{T}\tag{4}
\]


Zweitens hängt das Verhältnis $a_{i}/a_{m}$ , das unter der Quadratwurzel des Fugazitätsausdrucks steht, überhaupt nicht von der Temperatur ab, weil sich $T^{-1/2}$ zwischen Zähler und Nenner exakt kürzt. Wenn man den Fugazitätsterm, der es enthält, als $t_{i}=(A/B)\left(b_{i}/b_{m}-2\sqrt{a_{i}/a_{m}}\right)$ schreibt, ist die Klammer reine Zusammensetzung, und nur $A/B$ ändert sich mit der Temperatur, was $\partial t_{i}/\partial T=-3t_{i}/(2T)$ in einem Schritt ergibt. Die Ableitung des Kompressibilitätsfaktors folgt wie in den früheren Abschnitten aus der impliziten Differentiation der kubischen Gleichung, und zwar an derselben Wurzel, die auch die Fugazitätsroutine gewählt hat.

Für diese beiden Stoffdatenpakete sind nur Temperaturableitungen vorhanden. Die Ableitung nach der Zusammensetzung fällt auf finite Differenzen zurück.

