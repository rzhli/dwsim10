# Reaktionen

DWSIM unterstützt chemische Reaktionen über die *Verwaltung chemischer Reaktionen* (*Chemical Reactions Manager*). Dem Benutzer stehen drei Arten von Reaktionen zur Verfügung:







Umsatz, bei der Sie den Umsatz (%) der limitierenden Komponente als Funktion der Temperatur angeben müssen

Gleichgewicht, bei der Sie die Gleichgewichtskonstante (K) als Funktion der Temperatur, als konstanten Wert oder berechnet aus der freien Reaktionsenthalpie nach Gibbs ( $\Delta G/R$ ) angeben müssen. Die Reaktionsordnungen der Komponenten ergeben sich aus den stöchiometrischen Koeffizienten.

Kinetik, bei der Sie den Frequenzfaktor (A) und die Aktivierungsenergie (E) der Hinreaktion (optional der Rückreaktion) angeben sollten, einschließlich der Reaktionsordnungen (Hin- und Rückreaktion) jeder Komponente.



Für jede chemische Reaktion müssen die stöchiometrischen Koeffizienten der Komponenten und eine Basiskomponente angegeben werden, die ein Edukt sein muss. Diese Basiskomponente dient als Referenz zur Berechnung der Reaktionswärme.

#### Umsatzreaktion

Bei der Umsatzreaktion wird angenommen, dass der Benutzer Informationen über den Umsatz eines der Edukte als Funktion der Temperatur hat. Wenn der Umsatz und die stöchiometrischen Koeffizienten bekannt sind, lassen sich die Mengen der anderen Komponenten der Reaktion berechnen.

Betrachten Sie die folgende chemische Reaktion:



\[
aA+bB\rightarrow cC,
\]


\
wobei *a*, *b* und *c* die stöchiometrischen Koeffizienten der Edukte bzw. des Produkts sind. *A* ist das limitierende Edukt, und *B* liegt im Überschuss vor. Die Menge jeder Komponente am Ende der Reaktion lässt sich dann aus den folgenden stöchiometrischen Beziehungen berechnen:



\[
\begin{eqnarray}
N_{A} & = & N_{A_{0}}-N_{A_{0}}X_{A}\\
N_{B} & = & N_{B_{0}}-\frac{b}{a}N_{A_{0}}X_{A}\\
N_{C} & = & N_{C_{0}}+\frac{c}{a}(N_{A_{0}}X_{A})
\end{eqnarray}
\]


\
wobei $N_{A,B,C}$ die Stoffmengen der Komponenten am Ende der Reaktion sind, $N_{A_{0},B_{0},C_{0}}$ die Stoffmengen der Komponenten am Anfang der Reaktion und $X_{A}$ der Umsatz des Basis-Edukts *A* ist.

#### Gleichgewichtsreaktion

Bei der Gleichgewichtsreaktion hängt die Menge jeder Komponente im Gleichgewicht über die folgende Beziehung mit der Gleichgewichtskonstante zusammen:



\[
K=\underset{j=1}{\overset{n}{\prod}}(q_{j})^{\nu_{j}},
\]


\
wobei *K* die Gleichgewichtskonstante ist, *q* die Bezugsgröße der Komponenten (Partialdruck in der Dampfphase oder Aktivität in der Flüssigphase), $\nu$ der stöchiometrische Koeffizient der Komponente *j* und *n* die Anzahl der Komponenten in der Reaktion.

Die Gleichgewichtskonstante lässt sich auf drei verschiedene Arten ermitteln. Eine besteht darin, sie als Konstante zu betrachten, eine andere darin, sie als Funktion der Temperatur anzusehen, und schließlich kann sie automatisch aus der freien Enthalpie nach Gibbs bei der Reaktionstemperatur berechnet werden. Die ersten beiden Verfahren erfordern Eingaben des Benutzers.

##### Lösungsverfahren

Für jede Reaktion, die im System parallel abläuft, können wir $\xi$ als den *Reaktionsfortschritt* definieren, sodass sich die Stoffmenge jeder Komponente im Gleichgewicht aus der folgenden Beziehung ergibt:



\[
N_{j}=N_{j_{0}}+\underset{i}{\sum}\nu_{ij}\xi_{i},
\]


\
wobei $\xi_{i}$ die Koordinate der Reaktion *i* ist und $\nu_{ij}$ der stöchiometrische Koeffizient der Komponente *j* in der Reaktion *i*. Wenn man den Molanteil der Komponente *i* als $x_{j}=n_{j}/n_{t}$ definiert, wobei $n_{t}$ die gesamte Stoffmenge einschließlich der Inertstoffe ist, erhält man für jede Reaktion *i* den folgenden Ausdruck:



\[
f_{i}(\xi)=\underset{i}{\sum}\ln(x_{i})-\ln(K_{i})=0,
\]


\
wobei sich das Gleichungssystem F mit dem Newton-Raphson-Verfahren leicht lösen lässt.

#### Kinetische Reaktion

Die kinetische Reaktion wird durch die Parameter der Arrhenius-Gleichung (Frequenzfaktor und Aktivierungsenergie) sowohl für die Hinreaktion als auch für die Rückreaktion definiert. Angenommen, wir haben die folgende kinetische Reaktion:



\[
aA+bB\rightarrow cC+dD
\]


\
Die Reaktionsgeschwindigkeit für die Komponente *A* lässt sich definieren als



\[
r_{A}=k[A][B]-k'[C][D]
\]


wobei



\[
\begin{eqnarray}
k & = & A\exp\left(-E/RT\right)\\
k' & = & A'\exp\left(-E'/RT\right)
\end{eqnarray}
\]


Die kinetischen Reaktionen werden in Rohrreaktoren (PFR) und in kontinuierlich betriebenen Rührkesselreaktoren (CSTR) verwendet. In ihnen ist die Beziehung zwischen der molaren Konzentration und der Reaktionsgeschwindigkeit gegeben durch



\[
F_{A}=F_{A_{0}}+\intop^{V}r_{A}dV,
\]


\
wobei $F_{A}$ der Molenstrom der Komponente *A* und *V* das Reaktorvolumen ist.

