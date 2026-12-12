# Lee-Kesler-Plöcker

Das Stoffdatenpaket Lee-Kesler-Plöcker ist ein Modell der übereinstimmenden Zustände: Das Gemisch wird durch ein einfaches Fluid und ein Referenzfluid dargestellt, die jeweils einer Benedict-Webb-Rubin-Gleichung folgen, und seine Eigenschaften werden mit dem azentrischen Faktor des Gemischs interpoliert. Seine Ableitungen sind die aufwendigsten aller Stoffdatenpakete, daher ist jeder Bestandteil unten ausgeschrieben.

#### Pseudokritische Mischungsregeln

Mit den Paargrößen



<a id="eq:d-lkp-pair"></a>

\[
v_{cjk}=\tfrac{1}{8}\!\left(V_{c,j}^{1/3}+V_{c,k}^{1/3}\right)^{3},\qquad t_{cjk}=\sqrt{T_{c,j}T_{c,k}}\;k_{jk}\tag{1}
\]


sind die kritischen Eigenschaften des Gemischs



<a id="eq:d-lkp-mix"></a>

\[
\begin{aligned}w_{m} & =\sum_{i}x_{i}w_{i},\qquad V_{cm}=\sum_{j}\sum_{k}x_{j}x_{k}v_{cjk},\qquad T_{cm}=V_{cm}^{-1/4}\sum_{j}\sum_{k}x_{j}x_{k}\,v_{cjk}^{1/4}\,t_{cjk}\\
P_{cm} & =(0.2905-0.085\,w_{m})\frac{RT_{cm}}{V_{cm}},\qquad z_{cm}=\frac{P_{cm}V_{cm}}{RT_{cm}}
\end{aligned}\tag{2}
\]


Wasserstoff geht mit den effektiven (quantenkorrigierten) Konstanten von Gunn, Chueh und Prausnitz in diese Regeln ein, ausgewertet bei der Temperatur der Berechnung mit der molaren Masse $M$ (g/mol):



<a id="eq:d-lkp-h2"></a>

\[
T_{c}=\frac{43.6}{1+21.8/(MT)}\ \mathrm{K},\qquad P_{c}=\frac{20.5}{1+44.2/(MT)}\ \mathrm{atm},\qquad V_{c}=\frac{51.5}{1-9.91/(MT)}\ \mathrm{cm^{3}/mol},\qquad w=0\tag{3}
\]


Die Wasserstoff- $k_{jk}$ der Tabelle gehören zu diesen Konstanten. Ein Wasserstoffpaar, das in der Tabelle fehlt, erhält



<a id="eq:d-lkp-h2kij"></a>

\[
k_{\mathrm{H_{2}},k}=0.2036+0.002246\,T_{c,k}+0.8364\,w_{k}+1.2111\,V_{c,k}^{1/3}\tag{4}
\]


mit $T_{c,k}$ in K und $V_{c,k}$ in m3/kmol, angepasst an die elf Wasserstoffpaare der Tabelle und an die Löslichkeiten von Wasserstoff in n-Dodecan, Benzol, Toluol, Cyclohexan und Methylcyclohexan. Werte aus der Tabelle und vom Benutzer gesetzte Werte bleiben erhalten. Weil die Wasserstoffkonstanten von der Temperatur abhängen, werden die Temperaturableitungen der Fugazitätskoeffizienten durch finite Differenzen gebildet, wenn Wasserstoff vorhanden ist.

Andere Paare, die in der Tabelle fehlen, erhalten eine Schätzung, wenn eine Komponente ein Kohlenwasserstoff ist (nur die Elemente C und H oder eine Erdölfraktion) und die andere ein leichterer Kohlenwasserstoff, Stickstoff oder Kohlenmonoxid, vorausgesetzt $T_{c2}/T_{c1}\geq1.3$ (Komponente 2 ist die schwerere):



<a id="eq:d-lkp-hckij"></a>

\[
k_{12}=1+0.2802\,\ln\frac{T_{c2}}{T_{c1}}\,\ln\frac{V_{c2}}{V_{c1}}-0.0561\,\ln\frac{T_{c2}}{T_{c1}}\tag{5}
\]


Kohlendioxid mit einem Kohlenwasserstoff mit $T_{c}\geq304.21$ K erhält



<a id="eq:d-lkp-co2kij"></a>

\[
k_{\mathrm{CO_{2}},k}=0.9276+0.10719\,X+0.04505\,X^{2},\qquad X=\ln\frac{T_{c,k}}{304.21}\,\ln\frac{V_{c,k}}{0.094}\tag{6}
\]


mit $V_{c,k}$ in m3/kmol, und Schwefelwasserstoff erhält den Wert von Kohlendioxid abzüglich 0.027. Gleichung [5](#eq:d-lkp-hckij) gibt die 87 Kohlenwasserstoffpaare der Tabelle mit einer mittleren quadratischen Abweichung von 0.011 wieder, die Zeile für Stickstoff innerhalb von 0.02. Beide Korrelationen wurden an die Tabelle und an Parameter angepasst, die aus etwa 800 Löslichkeitspunkten von Methan, Ethan, Stickstoff, Kohlenmonoxid, Kohlendioxid und Schwefelwasserstoff in schweren Alkanen, Aromaten und Naphthenen regressiert wurden. Alle anderen Paare erhalten 1. Werte aus der Tabelle und vom Benutzer gesetzte Werte werden nie ersetzt, und der Parametereditor zeigt die Schätzungen an.

#### Kompressibilitätsfaktor und Fugazitätskoeffizient

Jedes Fluid (das einfache $s$ und das Referenzfluid $h$ , jeweils mit eigenem Satz von Konstanten) liefert einen Kompressibilitätsfaktor aus dem reduzierten Volumen $V_{r}=P_{c}V/(RT_{c})$ , und das Gemisch interpoliert mit $w_{h}=0.3978$ :



<a id="eq:d-lkp-bwr"></a>

\[
\begin{aligned}z=\frac{P_{r}V_{r}}{T_{r}} & =1+\frac{B}{V_{r}}+\frac{C}{V_{r}^{2}}+\frac{D}{V_{r}^{5}}+\frac{c_{4}}{T_{r}^{3}V_{r}^{2}}\!\left(\beta+\frac{\gamma}{V_{r}^{2}}\right)e^{-\gamma/V_{r}^{2}}\\
z_{m} & =z^{(s)}+\frac{w_{m}}{w_{h}}\!\left(z^{(h)}-z^{(s)}\right)
\end{aligned}\tag{7}
\]


mit $B=b_{1}-b_{2}/T_{r}-b_{3}/T_{r}^{2}-b_{4}/T_{r}^{3}$ , $C=c_{1}-c_{2}/T_{r}+c_{3}/T_{r}^{3}$ , $D=d_{1}+d_{2}/T_{r}$ (die beiden Konstantensätze der Fluide sind die Standardtabelle von Lee-Kesler). Der Fugazitätskoeffizient der Komponente wird aus den Ableitungen der Mischungsregeln nach der Zusammensetzung aufgebaut,



<a id="eq:d-lkp-lnphi"></a>

\[
\ln\varphi_{i}=\ln\varphi_{m}-\frac{\hat{H}}{T}\,S_{i}^{a}+\frac{z_{m}-1}{P_{cm}}\,S_{i}^{b}-\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)S_{i}^{c}\tag{8}
\]


wobei $\ln\varphi_{m}$ der Fugazitätskoeffizient des Gemischs (der übereinstimmenden Zustände) ist, $\hat{H}=H_{m}^{\mathrm{dep}}M_{m}/(RT_{cm})$ die reduzierte Enthalpieabweichung, $\partial\ln\varphi_{m}/\partial w_{m}=(\ln\varphi^{(h)}-\ln\varphi^{(s)})/w_{h}$ , und



<a id="eq:d-lkp-S"></a>

\[
S_{i}^{a}=\sum_{j\neq i}x_{j}\,T_{cm}^{(ij)},\qquad S_{i}^{b}=\sum_{j\neq i}x_{j}\,P_{cm}^{(ij)},\qquad S_{i}^{c}=\sum_{j\neq i}x_{j}(w_{j}-w_{i})\tag{9}
\]


Die Ableitungen der paarweisen Mischungsregeln lauten



<a id="eq:d-lkp-pairderiv"></a>

\[
\begin{aligned}V_{cm}^{(ij)} & =2\sum_{l}x_{l}(v_{clj}-v_{cli}),\qquad Z_{cm}^{(ij)}=-0.085\,(w_{j}-w_{i})\\
T_{cm}^{(ij)} & =V_{cm}^{-1/4}\!\left[2\sum_{l}x_{l}\!\left(v_{clj}^{1/4}t_{clj}-v_{cli}^{1/4}t_{cli}\right)-\tfrac{1}{4}V_{cm}^{-3/4}V_{cm}^{(ij)}T_{cm}\right]\\
P_{cm}^{(ij)} & =P_{cm}\!\left(\frac{Z_{cm}^{(ij)}}{z_{cm}}+\frac{T_{cm}^{(ij)}}{T_{cm}}-\frac{V_{cm}^{(ij)}}{V_{cm}}\right)
\end{aligned}\tag{10}
\]


#### Temperaturableitung

Da $T_{r}=T/T_{cm}$ und $P_{r}=P/P_{cm}$ in $T$ konstant ist, benötigt jedes Fluid die Ableitungen der Benedict-Webb-Rubin-Gleichung bei festem $P_{r}$ . Schreibt man das Residuum $\mathcal{R}=P_{r}V_{r}/T_{r}-1-B/V_{r}-C/V_{r}^{2}-D/V_{r}^{5}-\phi_{4}=0$ mit $\phi_{4}=(c_{4}/T_{r}^{3}V_{r}^{2})(\beta+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}$ , ergibt die implizite Differentiation



<a id="eq:d-lkp-dVr"></a>

\[
\begin{aligned}\frac{dV_{r}}{dT_{r}} & =-\frac{\partial\mathcal{R}/\partial T_{r}}{\partial\mathcal{R}/\partial V_{r}},\qquad\frac{dz}{dT_{r}}=\frac{P_{r}}{T_{r}}\frac{dV_{r}}{dT_{r}}-\frac{P_{r}V_{r}}{T_{r}^{2}}\\
\frac{\partial\mathcal{R}}{\partial V_{r}} & =\frac{P_{r}}{T_{r}}+\frac{B}{V_{r}^{2}}+\frac{2C}{V_{r}^{3}}+\frac{5D}{V_{r}^{6}}-\frac{\partial\phi_{4}}{\partial V_{r}}\\
\frac{\partial\mathcal{R}}{\partial T_{r}} & =-\frac{P_{r}V_{r}}{T_{r}^{2}}-\frac{B'}{V_{r}}-\frac{C'}{V_{r}^{2}}-\frac{D'}{V_{r}^{5}}+\frac{3\phi_{4}}{T_{r}}
\end{aligned}\tag{11}
\]


mit $B'=b_{2}/T_{r}^{2}+2b_{3}/T_{r}^{3}+3b_{4}/T_{r}^{4}$ , $C'=c_{2}/T_{r}^{2}-3c_{3}/T_{r}^{4}$ , $D'=-d_{2}/T_{r}^{2}$ . Der Fugazitätskoeffizient des einzelnen Fluids und seine Temperaturableitung lauten



<a id="eq:d-lkp-dlnfug"></a>

\[
\begin{aligned}\ln\varphi & =z-1-\ln z+\frac{B}{V_{r}}+\frac{C}{2V_{r}^{2}}+\frac{D}{5V_{r}^{5}}+E\\
\frac{d\ln\varphi}{dT_{r}} & =\frac{dz}{dT_{r}}\!\left(1-\frac{1}{z}\right)+\Big(\frac{B'}{V_{r}}-\frac{B}{V_{r}^{2}}\frac{dV_{r}}{dT_{r}}\Big)+\Big(\frac{C'}{2V_{r}^{2}}-\frac{C}{V_{r}^{3}}\frac{dV_{r}}{dT_{r}}\Big)\\
 & \quad{}+\Big(\frac{D'}{5V_{r}^{5}}-\frac{D}{V_{r}^{6}}\frac{dV_{r}}{dT_{r}}\Big)+\frac{dE}{dT_{r}}
\end{aligned}\tag{12}
\]


wobei $E=\dfrac{c_{4}}{2T_{r}^{3}\gamma}\big[\beta+1-(\beta+1+\gamma/V_{r}^{2})e^{-\gamma/V_{r}^{2}}\big]$ . Die Ableitungen des Gemischs interpolieren die beiden Fluide, $dz_{m}/dT_{r}=dz^{(s)}/dT_{r}+(w_{m}/w_{h})(dz^{(h)}/dT_{r}-dz^{(s)}/dT_{r})$ und ebenso für $d\ln\varphi_{m}/dT_{r}$ , und die Ableitung der Komponente setzt sich zusammen als



<a id="eq:d-lkp-dT"></a>

\[
\frac{\partial\ln\varphi_{i}}{\partial T}=\frac{1}{T_{cm}}\frac{d\ln\varphi_{m}}{dT_{r}}+S_{i}^{a}\!\left(\frac{\hat{H}}{T^{2}}-\frac{1}{T}\frac{d\hat{H}}{dT}\right)+\frac{S_{i}^{b}}{P_{cm}T_{cm}}\frac{dz_{m}}{dT_{r}}-\frac{S_{i}^{c}}{T_{cm}}\frac{d}{dT_{r}}\!\Big(\tfrac{\partial\ln\varphi_{m}}{\partial w_{m}}\Big)\tag{13}
\]


Die Ableitung der reduzierten Enthalpieabweichung ist der einzige nicht analytische Bestandteil und wird durch eine enge zentrale finite Differenz gebildet. Die Ableitung nach der Zusammensetzung differenziert denselben Fugazitätsausdruck durch die pseudokritischen Mischungsregeln. Weil diese Regeln sowohl direkt als auch über die Funktionen der übereinstimmenden Zustände eingehen, werden einige Gemischterme ebenfalls durch finite Differenzen gebildet, sodass das Stoffdatenpaket eine hybride Ableitung nach der Zusammensetzung verwendet.

