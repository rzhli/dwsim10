# Thermodynamische Eigenschaften

#### Berechnung von Phasengleichgewichten

Im Dampf-Flüssigkeits-Gleichgewicht (VLE) ist die Fugazität jeder Komponente in allen koexistierenden Phasen gleich :



<a id="eq:elv1"></a>

\[
f_{i}^{L}=f_{i}^{V}\tag{1}
\]


Die Fugazität einer Komponente in einem Gemisch hängt von Temperatur, Druck und Zusammensetzung ab. Um $f_{i}^{V}$ mit diesen Größen in Beziehung zu setzen, wird der Fugazitätskoeffizient definiert als



\[
\phi_{i}=\frac{f_{i}^{V}}{y_{i}P},
\]


der sich aus PVT-Daten berechnen lässt, die üblicherweise aus einer Zustandsgleichung gewonnen werden. Für ein Gemisch idealer Gase gilt $\phi_{i}=1$ .

Die Fugazität der $i$ -ten Komponente in der Flüssigphase hängt über den Aktivitätskoeffizienten $\gamma_{i}$ mit der Zusammensetzung dieser Phase zusammen, der seinerseits mit $x_{i}$ und der Standardzustandsfugazität $f_{i}^{0}$ zusammenhängt durch



\[
\gamma_{i}=\frac{f_{i}^{L}}{x_{i}f_{i}^{0}}.
\]


Die Standardzustandsfugazität $f_{i}^{0}$ ist die Fugazität der reinen Komponente $i$ bei der Systemtemperatur und einem Referenzdruck und einer Referenzzusammensetzung. In DWSIM wird die Standardzustandsfugazität jeder Komponente als die der reinen Flüssigkeit bei der Systemtemperatur und dem Systemdruck genommen (Lewis–Randall-Konvention).

Wenn eine Zustandsgleichung zur Berechnung der Gleichgewichte verwendet wird, wird die Fugazität der $i$ -ten Komponente in der Flüssigphase berechnet durch



\[
\phi_{i}=\frac{f_{i}^{L}}{x_{i}P},
\]


wobei der Fugazitätskoeffizient $\phi_{i}$ von der Zustandsgleichung berechnet wird, genau wie für dieselbe Komponente in der Dampfphase.

Der Fugazitätskoeffizient der $i$ -ten Komponente, entweder in der Flüssigphase oder in der Dampfphase, ergibt sich aus derselben Zustandsgleichung durch die folgenden Ausdrücke


\[
\begin{eqnarray}
RT\ln\phi_{i}^{L} & = & \intop_{V^{L}}^{\infty}\left[\left(\frac{\partial P}{\partial n_{i}}\right)_{T,V,n_{j}}-\frac{RT}{V}\right]dV-RT\ln Z^{L},
\end{eqnarray}
\]


\[
RT\ln\phi_{i}^{V}=\intop_{V^{V}}^{\infty}\left[\left(\frac{\partial P}{\partial n_{i}}\right)_{T,V,n_{j}}-\frac{RT}{V}\right]dV-RT\ln Z^{V},
\]


wobei der Kompressibilitätsfaktor $Z$ gegeben ist durch



\[
Z^{L}=\frac{PV^{L}}{RT}
\]


\[
Z^{V}=\frac{PV^{V}}{RT}
\]


##### Modelle zur Berechnung des Fugazitätskoeffizienten

###### *Peng-Robinson-Zustandsgleichung* {#peng-robinson-zustandsgleichung-.unnumbered}

Die Peng–Robinson-Gleichung (PR) ist eine kubische Zustandsgleichung, die Temperatur, Druck und molares Volumen für Reinstoffe und Gemische in Beziehung setzt. Kubische Zustandsgleichungen sind die einfachsten Modelle, die Flüssig- und Dampfphase gleichzeitig darstellen können. Die PR-Zustandsgleichung lautet


<a id="eq:PR"></a>

\[
P=\frac{RT}{(V-b)}-\frac{a(T)}{V(V+b)+b(V-b)}\tag{2}
\]








wobei

$P$ Druck

$R$ universelle Gaskonstante

$v$ molares Volumen

$b$ Kovolumenparameter (hängt mit der Molekülgröße zusammen)

$a$ Anziehungsparameter (hängt mit den intermolekularen Kräften zusammen)



Für Reinstoffe sind die Parameter $a$ und $b$ gegeben durch:



\[
a(T)=[1+(0.37464+1.54226\omega-0.26992\omega^{2})(1-T_{r}^{(1/2)})]^{2}0.45724(R^{2}T_{c}^{2})/P_{c}
\]




\[
b=0.07780(RT_{c})/P_{c}
\]








wobei

$\omega$ azentrischer Faktor

$T_{c}$ kritische Temperatur

$P_{c}$ kritischer Druck

$T_{r}$ reduzierte Temperatur, $T/Tc$



Für Gemische wird Gleichung[2](#eq:PR) mit gemittelten Gemischparametern $a_{m}$ und $b_{m}$ angewendet, die aus den van-der-Waals-Einfluid-Mischungsregeln berechnet werden:



<a id="eq:mixrule1"></a>

\[
a_{m}=\sum_{i}\sum_{j}x_{i}x_{j}\sqrt{(a_{i}a_{j})}(1-k_{ij})\tag{3}
\]




<a id="eq:mixrule2"></a>

\[
b_{m}=\sum_{i}x_{i}b_{i}\tag{4}
\]








wobei

$x_{i,j}$ Molanteil der $i$ -ten oder $j$ -ten Komponente in der Phase (flüssig oder dampfförmig)

$a_{i,j}$ Konstante $a$ der $i$ -ten oder $j$ -ten Komponente

$b_{i,j}$ Konstante $b$ der $i$ -ten oder $j$ -ten Komponente

$k_{ij}$ binärer Wechselwirkungsparameter für das Paar $i$ – $j$ (an experimentelle VLE-Daten angepasst)



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Die von DWSIM verwendeten binären Wechselwirkungsparameter werden aus einer Datenbank (Datei) geladen und können im Konfigurationsfenster des Stoffdatenpakets geändert werden.*</span> |
> |:---|:--:|

Der Fugazitätskoeffizient aus der Peng–Robinson-Zustandsgleichung ist gegeben durch



\[
\ln\dfrac{f_{i}}{x_{i}P}=\frac{b_{i}}{b_{m}}\left(Z-1\right)-\ln\left(Z-B\right)-\frac{A}{2\sqrt{2}B}\left(\frac{\sum_{k}x_{k}a_{ki}}{a_{m}}-\frac{b_{i}}{b_{m}}\right)\ln\left(\frac{Z+2,414B}{Z-0,414B}\right),
\]


wobei $Z$ der Kompressibilitätsfaktor der Phase (flüssig oder dampfförmig) ist, den man durch Lösen des kubischen Polynoms erhält, das aus Gleichung [2](#eq:PR) abgeleitet wird,



<a id="eq:PR_Z"></a>

\[
Z^{3}-(1-B)Z^{2}+(A-3B^{2}-2B)Z-(AB-B^{2}-2B)=0,\tag{5}
\]




\[
A=\frac{a_{m}P}{R^{2}T^{2}}
\]




\[
B=\frac{b_{m}P}{RT}
\]




\[
Z=\frac{PV}{RT}
\]


###### *Peng-Robinson-Zustandsgleichung (1978)* {#peng-robinson-zustandsgleichung-1978-.unnumbered}

Die Version von 1978 der PR-Zustandsgleichung führt eine Änderung am Term $a$ ein:

Falls $\omega_{i}\leq0.491$ :



\[
c_{i}=0.37464+1.5422\omega_{i}-0.26992\omega_{i}^{2}
\]


Sonst:



\[
c_{i}=0.379642+1.48503\omega_{i}-0.164423\omega{}_{i}^{2}+0.016666\omega_{i}^{3}
\]




\[
a_{i}=[1+c_{i}(1-T_{r}^{(1/2)})]^{2}0.45724(R^{2}T_{c}^{2})/P_{c}
\]


###### *Soave-Redlich-Kwong-Zustandsgleichung* {#soave-redlich-kwong-zustandsgleichung-.unnumbered}

Die Soave-Redlich-Kwong-Gleichung ist ebenfalls eine kubische Zustandsgleichung im Volumen,



<a id="eq:SRK"></a>

\[
P=\frac{RT}{(V-b)}-\frac{a(T)}{V(V+b)},\tag{6}
\]


Die Parameter $a$ und $b$ sind gegeben durch:



\[
a(T)=[1+(0.48+1.574\omega-0.176\omega^{2})(1-T_{r}^{(1/2)})]^{2}0.42747(R^{2}T_{c}^{2})/P_{c}
\]




\[
b=0.08664(RT_{c})/P_{c}
\]


Die Gleichungen [3](#eq:mixrule1) und [4](#eq:mixrule2) werden zur Berechnung der Gemischparameter verwendet. Die Fugazität wird berechnet durch



\[
\ln\dfrac{f_{i}}{x_{i}P}=\frac{b_{i}}{b_{m}}\left(Z-1\right)-\ln\left(Z-B\right)-\frac{A}{B}\left(\frac{\sum_{k}x_{k}a_{ki}}{a_{m}}-\frac{b_{i}}{b_{m}}\right)\ln\left(\frac{Z+B}{Z}\right)
\]


Der Kompressibilitätsfaktor der Phase $Z$ ergibt sich aus der Gleichung [6](#eq:SRK),



<a id="eq:SRK_Z"></a>

\[
Z^{3}-Z^{2}+(A-B-B^{2})Z-AB=0,\tag{7}
\]




\[
A=\frac{a_{m}P}{R^{2}T^{2}}
\]




\[
B=\frac{b_{m}P}{RT}
\]




\[
Z=\frac{PV}{RT}
\]


Die Gleichungen [5](#eq:PR_Z) und [7](#eq:SRK_Z) können bei niedrigen Temperaturen und Drücken drei Wurzeln für $Z$ liefern. Wenn in diesem Fall Flüssigkeitseigenschaften berechnet werden, wird die kleinste Wurzel verwendet. Wenn die Phase dampfförmig ist, wird die größte Wurzel verwendet. Die verbleibende Wurzel hat keine physikalische Bedeutung. Bei hohen Temperaturen und Drücken (Bedingungen oberhalb des pseudokritischen Punkts) liefern die Gleichungen [5](#eq:PR_Z) und [7](#eq:SRK_Z) nur eine reelle Wurzel.

###### *Peng-Robinson mit Volumentranslation* {#peng-robinson-mit-volumentranslation-.unnumbered}

Die Volumentranslation behebt die bekannte Schwäche kubischer Zustandsgleichungen mit zwei Parametern: die ungenaue Vorhersage molarer Flüssigkeitsvolumina. Eine komponentenspezifische Konstante wird vom molaren Volumen abgezogen, das die Zustandsgleichung berechnet:



\[
v=v^{EOS}-c,
\]


wobei $v=$ das korrigierte molare Volumen, $v^{EOS}=$ das von der Zustandsgleichung berechnete Volumen und $c=$ die komponentenspezifische Konstante ist. Diese Volumenverschiebung entspricht der Einführung eines dritten Parameters in die Zustandsgleichung, hat aber die wichtige Eigenschaft, dass die Phasengleichgewichtsbedingungen (Gleichheit der Fugazitäten) unverändert bleiben.

Es ist außerdem gezeigt, dass das Mehrkomponenten-VLE unverändert bleibt, wenn der Volumenverschiebungsterm *c* als Molanteil-Mittelwert eingeführt wird,



\[
v_{L}=v_{L}^{EOS}-\sum x_{i}c_{i}
\]


Die Volumentranslation kann auf jede kubische Zustandsgleichung mit zwei Parametern angewendet werden und verringert die Fehler bei der Vorhersage der Flüssigkeitsdichte, die allen solchen Modellen eigen sind, erheblich .

###### *Peng-Robinson-Stryjek-Vera* {#peng-robinson-stryjek-vera-.unnumbered}







PRSV1



Eine Änderung des Anziehungsterms der Peng-Robinson-Zustandsgleichung, die Stryjek und Vera 1986 veröffentlichten (PRSV), verbesserte die Genauigkeit des Modells erheblich, indem sie einen anpassbaren Reinstoffparameter einführte und die polynomiale Anpassung des azentrischen Faktors änderte.

Die Änderung lautet:



\[
\kappa=\kappa_{0}+\kappa_{1}\left(1+T_{r}^{0.5}\right)\left(0.7-T_{r}\right)
\]




\[
\kappa_{0}=0.378893+1.4897153\,\omega-0.17131848\,\omega^{2}+0.0196554\,\omega^{3}
\]


wobei $\kappa_{1}$ ein anpassbarer Reinstoffparameter ist. Stryjek und Vera veröffentlichten in ihrem ursprünglichen Zeitschriftenartikel Reinstoffparameter für viele Komponenten von industriellem Interesse.







PRSV2



Eine spätere Änderung, ebenfalls 1986 veröffentlicht (PRSV2) , verbesserte die Genauigkeit des Modells weiter, indem sie der vorherigen Änderung des Anziehungsterms zwei weitere Reinstoffparameter hinzufügte.

Die Änderung lautet:



\[
\kappa=\kappa_{0}+\left[\kappa_{1}+\kappa_{2}\left(\kappa_{3}-T_{r}\right)\left(1-T_{r}^{0}.5\right)\right]\left(1+T_{r}^{0.5}\right)\left(0.7-T_{r}\right)
\]




\[
\kappa_{0}=0.378893+1.4897153\,\omega-0.17131848\,\omega^{2}+0.0196554\,\omega^{3}
\]


wobei $\kappa_{1}$ , $\kappa_{2}$ und $\kappa_{3}$ anpassbare Reinstoffparameter sind.

PRSV2 ist für VLE-Berechnungen besonders vorteilhaft. Obwohl PRSV1 gegenüber dem Peng-Robinson-Modell einen Vorteil bei der Beschreibung des thermodynamischen Verhaltens bietet, ist es für Phasengleichgewichtsberechnungen im Allgemeinen immer noch nicht genau genug. Das stark nichtlineare Verhalten der Verfahren zur Phasengleichgewichtsberechnung verstärkt tendenziell Fehler, die sonst akzeptabel klein wären. Es wird daher empfohlen, PRSV2 für Gleichgewichtsberechnungen zu verwenden, wenn diese Modelle für eine Auslegung eingesetzt werden. Sobald der Gleichgewichtszustand jedoch bestimmt ist, können die phasenspezifischen thermodynamischen Werte im Gleichgewicht mit einem von mehreren einfacheren Modellen mit angemessener Genauigkeit bestimmt werden.

##### Die Modelle von Chao-Seader und Grayson-Streed

Chao-Seader () und Grayson-Streed () sind ältere, halbempirische Modelle. Die Grayson-Streed-Korrelation ist eine Erweiterung des Chao-Seader-Verfahrens mit besonderer Eignung für Wasserstoff. In DWSIM werden bei den Berechnungen nur die Gleichgewichtswerte verwendet, die diese Korrelationen liefern. Das Lee-Kesler-Verfahren wird verwendet, um die Enthalpie und die Entropie der Flüssig- und der Dampfphase zu bestimmen.

###### *Chao Seader* {#chao-seader-.unnumbered}

Dieses Verfahren ist für Systeme schwerer Kohlenwasserstoffe bei Drücken unter 10 342 kPa (1 500 psia) und Temperaturen zwischen -18 °C und 260 °C anwendbar.

###### *Grayson Streed* {#grayson-streed-.unnumbered}

Empfohlen für die Simulation von Systemen schwerer Kohlenwasserstoffe mit hohem Wasserstoffgehalt.

##### Berechnungsmodelle für den Aktivitätskoeffizienten der Flüssigphase

Der Aktivitätskoeffizient $\gamma_{i}$ quantifiziert die Abweichung der Komponente $i$ in der Flüssigphase vom Verhalten einer idealen Lösung (Raoultsches Gesetz). In einer idealen Lösung ist die Mischungsenthalpie null, und alle intermolekularen Wechselwirkungen sind identisch. Der Aktivitätskoeffizient ist für jede Komponente gleich eins. Nichtideale Gemische brauchen $\gamma_{i}\neq1$ , um die effektive Konzentration zu korrigieren. Der Aktivitätskoeffizient ist formal definiert als



\[
\gamma_{i}=[\frac{\partial(nG^{E}/RT)}{\partial n{}_{i}}]_{P,T,n_{j\neq i}}
\]


wobei $G^{E}$ die Überschuss-Gibbs-Energie der flüssigen Lösung darstellt, ein Maß dafür, wie weit die Lösung vom idealen Verhalten entfernt ist. Für eine ideale Lösung ist $\gamma_{i}$ = 1. Ausdrücke für $G^{E}/RT$ liefern die Werte der Aktivitätskoeffizienten.

###### *UNIQUAC- und UNIFAC-Modelle* {#uniquac--und-unifac-modelle-.unnumbered}

Das UNIQUAC-Modell (Universal Quasi-Chemical) drückt die dimensionslose Überschuss-Gibbs-Energie $g\equiv G^{E}/RT$ als Summe zweier Beiträge aus: eines kombinatorischen Terms $g^{C}$ , der Unterschiede in Molekülgröße und -form berücksichtigt, und eines Residualterms $g^{R}$ , der die energetischen Wechselwirkungen zwischen Molekülen berücksichtigt:



\[
g\equiv g^{C}+g^{R}
\]


Die Funktion $g^{C}$ enthält nur Parameter der reinen Spezies, während die Funktion $g^{R}$ zwei binäre Parameter für jedes Molekülpaar enthält. Für ein Mehrkomponentensystem gilt


\[
g^{C}=\sum_{i}x_{i}\ln\phi_{i}/x_{i}+5\sum_{i}q_{i}x_{i}\ln\theta_{i}/\phi_{i}
\]


und



\[
g^{R}=-\sum_{i}q_{i}x_{i}\ln(\sum_{j}\theta_{j}\tau_{j}i)
\]


wobei



\[
\phi_{i}\equiv(x_{i}r_{i})/(\sum_{j}x_{j}r_{j})
\]


und



\[
\theta_{i}\equiv(x_{i}q_{i})/(\sum_{j}x_{j}q_{j})
\]


Der Index $i$ bezeichnet die Spezies, und $j$ ist ein Index, der alle Spezies darstellt, einschließlich $i$ . Alle Summen laufen über alle Spezies. Beachten Sie, dass $\tau_{ij}\neq\tau_{ji}$ . Wenn $i=j$ , gilt $\tau_{ii}=\tau_{jj}=1$ . In diesen Gleichungen sind $r_{i}$ (ein relatives Molekülvolumen) und $q_{i}$ (eine relative Moleküloberfläche) Parameter der reinen Spezies. Der Einfluss der Temperatur auf $g$ geht über die Parameter $\tau_{ij}$ ein, die temperaturabhängig sind:



\[
\tau_{ij}=\exp(u_{ij}-u_{jj})/RT
\]


Die UNIQUAC-Parameter sind auf diese Weise Werte von $(u_{ij}-u_{jj})$ .

Ein Ausdruck für $\gamma_{i}$ ergibt sich durch Anwendung der folgenden Beziehung:



<a id="eq:gamaiuniquac"></a>

\[
\ln\gamma_{i}=\left[\partial(nG^{E}/RT)/\partial n_{i}\right]{}_{(P,T,n_{j\neq i})}\tag{8}
\]


Das Ergebnis wird durch die folgenden Gleichungen dargestellt:



\[
\ln\gamma_{i}=\ln\gamma_{i}^{C}+\ln\gamma_{i}^{R}
\]




<a id="eq:gic"></a>

\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})\tag{9}
\]




<a id="eq:ric"></a>

\[
\ln\gamma_{i}^{R}=q_{i}(1-\ln s_{i}-\sum_{j}\theta_{j}\tau_{ij}/s_{j})\tag{10}
\]


wobei



<a id="eq:ji"></a><a id="eq:li"></a>

\[
\begin{eqnarray}
J_{i}=r_{i}/(\sum_{j}r_{j}x_{j})\tag{11}\\
L=q_{i}/(\sum_{j}q_{j}x_{j})\tag{12}
\end{eqnarray}
\]




\[
s_{i}=\sum_{l}\theta_{l}\tau_{li}
\]


Wiederum bezeichnet der Index $i$ die Spezies, $j$ und $l$ sind Indizes, die alle Spezies darstellen, einschließlich $i$ . Alle Summen laufen über alle Spezies, und $\tau_{ij}=1$ für $i=j$ . Die Parameterwerte $(u_{ij}-u_{jj})$ werden durch Regression binärer VLE-/LLE-Daten ermittelt.

Die UNIFAC-Methode zur Abschätzung von Aktivitätskoeffizienten beruht auf dem Konzept, dass ein flüssiges Gemisch als Lösung seiner eigenen Moleküle betrachtet werden kann. Diese Struktureinheiten heißen Untergruppen. Der größte Vorteil dieser Methode ist, dass eine relativ kleine Zahl von Untergruppen zu einer sehr großen Zahl von Molekülen kombiniert werden kann.

Die Aktivitätskoeffizienten hängen nicht nur von den Eigenschaften der Untergruppen ab, sondern auch von den Wechselwirkungen zwischen diesen Gruppen. Ähnliche Untergruppen gehören zu einer Hauptgruppe, etwa „CH2“, „OH“, „ACH“ usw.; die Bezeichnung der Hauptgruppen ist nur beschreibend. Alle Untergruppen, die zur selben Hauptgruppe gehören, gelten hinsichtlich der Wechselwirkung zwischen Gruppen als identisch. Folglich werden die Parameter, die die Wechselwirkungen zwischen den Gruppen charakterisieren, durch Paare von Hauptgruppen gekennzeichnet.

Die UNIFAC-Methode beruht auf der UNIQUAC-Gleichung, in der die Aktivitätskoeffizienten durch die Gleichung [8](#eq:gamaiuniquac) gegeben sind. Bei Anwendung auf eine Lösung von Gruppen werden die Gleichungen [9](#eq:gic) und [10](#eq:ric) in der folgenden Form geschrieben:



\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})
\]




\[
\ln\gamma_{i}^{R}=q_{i}(1-\sum_{k}(\theta_{k}\beta_{ik}/s_{k})-e_{ki}ln\beta_{ik}/s_{k})
\]


Die Parameter $J_{i}$ und $L_{i}$ sind weiterhin durch die Gleichungen [11](#eq:ji) und [12](#eq:li) gegeben. Außerdem gelten die folgenden Definitionen:


\[
r_{i}=\sum_{k}\nu_{k}^{(i)}R_{k}
\]




\[
q_{i}=\sum_{k}\nu_{k}^{(i)}Q_{k}
\]




\[
e_{ki}=(\nu_{k}^{(i)}Q_{k})/q_{i}
\]




\[
\beta_{ik}=\sum_{m}e_{mk}\tau_{mk}
\]




\[
\theta_{k}=(\sum_{i}x_{i}q_{i}e_{ki})/(\sum_{i}x_{j}q_{j})
\]




\[
s_{k}=\sum_{m}\theta_{m}\tau_{mk}
\]




\[
s_{i}=\sum_{l}\theta_{l}\tau_{li}
\]




\[
\tau_{mk}=\exp(-a_{mk})/T
\]


Der Index $i$ bezeichnet die Spezies, und $j$ ist ein Index, der alle Spezies durchläuft. Der Index $k$ bezeichnet die Untergruppen, und $m$ ist ein Index, der alle Untergruppen durchläuft. Der Parameter $\nu_{k}^{(i)}$ ist die Anzahl der Untergruppen $k$ in einem Molekül der Spezies $i$ . Die Parameterwerte der Untergruppen $R_{k}$ und $Q_{k}$ und die Wechselwirkungsparameter $-a_{mk}$ sind der Literatur zu entnehmen.

###### ***Modifiziertes UNIFAC-Modell (Dortmund)*** {#modifiziertes-unifac-modell-dortmund-.unnumbered}

Das UNIFAC-Modell hat trotz seiner weiten Verbreitung in verschiedenen Anwendungen einige Einschränkungen, die dem Modell in gewisser Weise inhärent sind. Einige dieser Einschränkungen sind:

1.  UNIFAC kann einige Arten von Isomeren nicht unterscheiden.

2.  Der Ansatz $\gamma-\phi$ beschränkt die Anwendung von UNIFAC auf Drücke unter 10-15 atm.

3.  Die Temperatur ist auf einen Bereich von etwa 275-425 K begrenzt.

4.  Nicht kondensierbare Gase und überkritische Komponenten sind nicht enthalten.

5.  Nachbarschaftseffekte werden nicht berücksichtigt.

6.  Die Parameter des Flüssig-Flüssig-Gleichgewichts unterscheiden sich von denen des Dampf-Flüssigkeits-Gleichgewichts.

7.  Polymere sind nicht enthalten.

8.  Elektrolyte sind nicht enthalten.

Einige dieser Einschränkungen lassen sich überwinden. Die Unempfindlichkeit gegenüber manchen Isomerenarten kann durch eine sorgfältige Wahl der Gruppen, die die Moleküle darstellen, beseitigt werden. Dafür, dass die Parameter des Flüssig-Flüssig-Gleichgewichts sich von denen des Dampf-Flüssigkeits-Gleichgewichts unterscheiden, scheint es derzeit keine theoretische Lösung zu geben. Eine Lösung besteht darin, die Daten beider Gleichgewichte zur Bestimmung der Parameter eines modifizierten UNIFAC-Modells zu verwenden. Die Einschränkungen bei Druck und Temperatur lassen sich überwinden, wenn das UNIFAC-Modell mit Zustandsgleichungen verwendet wird, die die Abhängigkeiten von Druck und Temperatur mitbringen.

Diese Einschränkungen des ursprünglichen UNIFAC-Modells haben mehrere Autoren dazu veranlasst, Änderungen sowohl am kombinatorischen als auch am Residualteil vorzuschlagen. Für die Änderung des kombinatorischen Teils ist der Vorschlag von Kikic et al. (1980) die Grundlage, dass die Staverman-Guggenheim-Korrektur am ursprünglichen Term von Flory-Huggins sehr klein ist und in den meisten Fällen vernachlässigt werden kann. Daraufhin wurde diese Korrektur empirisch aus dem UNIFAC-Modell entfernt. Unter diesen Änderungen ist die von Gmehling und Mitarbeitern vorgeschlagene \[Weidlich and Gmehling, 1986; Weidlich and Gmehling, 1987; Gmehling et al., 1993\], bekannt als das Modell UNIFAC-Dortmund, eine der vielversprechendsten. In diesem Modell wird der kombinatorische Teil des ursprünglichen UNIFAC ersetzt durch:



\[
\ln\gamma_{i}^{C}=1-J_{i}+\ln J_{i}-5q_{i}(1-J_{i}/L_{i}+\ln J_{i}/L_{i})
\]




<a id="eq:ji2"></a>

\[
\begin{eqnarray}
J_{i}=r_{i}^{3/4}/(\sum_{j}r_{j}^{3/4}x_{j})\tag{13}
\end{eqnarray}
\]


wobei die übrigen Größen genauso definiert sind wie im ursprünglichen UNIFAC. Die Staverman-Guggenheim-Korrektur wird somit empirisch aus dem Modell genommen. Es ist wichtig zu beachten, dass im Modell UNIFAC-Dortmund die Größen $R_{k}$ und $Q_{k}$ nicht mehr aus dem Volumen und der Oberfläche der Van-der-Waals-Kräfte berechnet werden, wie von Bondi (1968) vorgeschlagen, sondern zusätzliche anpassbare Parameter des Modells sind.

Der Residualteil ist weiterhin durch die Lösung für Gruppen gegeben, genau wie im ursprünglichen UNIFAC, aber nun werden die Parameter der Gruppenwechselwirkung als temperaturabhängig betrachtet, gemäß:



\[
\tau_{mk}=\exp(-a_{mk}^{(0)}+a_{mk}^{(1)}T+a_{mk}^{(2)}T^{2})/T
\]


Diese Parameter müssen aus experimentellen Phasengleichgewichtsdaten abgeschätzt werden. Gmehling et al. (1993) stellten ein Feld von Parametern für 45 Hauptgruppen vor, angepasst anhand von Daten aus dem Dampf-Flüssigkeits-Gleichgewicht, Überschussenthalpien, Aktivitätskoeffizienten bei unendlicher Verdünnung und dem Flüssig-Flüssig-Gleichgewicht. Enthalpie und Entropie von Flüssigkeit und Dampf.

###### *Modifiziertes UNIFAC-Modell (NIST)* {#modifiziertes-unifac-modell-nist-.unnumbered}

Dieses Modell ähnelt dem modifizierten UNIFAC (Dortmund), mit neuen modifizierten UNIFAC-Parametern, die für 89 Hauptgruppen und 984 Gruppe-Gruppe-Wechselwirkungen berichtet werden, anhand kritisch bewerteter Phasengleichgewichtsdaten, darunter Dampf-Flüssigkeits-Gleichgewicht (VLE), Flüssig-Flüssig-Gleichgewicht (LLE), Fest-Flüssig-Gleichgewicht (SLE), Überschussenthalpie (HE), Aktivitätskoeffizient bei unendlicher Verdünnung (AINF) und Überschusswärmekapazität (CPE). Ein neuer algorithmischer Rahmen zur Qualitätsbewertung von Phasengleichgewichtsdaten wurde angewendet, um die Konsistenz der Daten zu beurteilen und mögliche fehlerhafte Daten auszusortieren. Gegenüber früheren UNIFAC-Versionen ist eine erhebliche Verbesserung zu beobachten, weil experimentelle Daten aus neueren Veröffentlichungen einbezogen und anhand eines Verfahrens zur Qualitätsbewertung angemessen gewichtet wurden. Die Systeme, bei denen die Phasengleichgewichtsdaten weiter überprüft werden müssen, wurden identifiziert, wenn nur eine unzureichende Zahl experimenteller Datenpunkte vorliegt oder wenn die vorhandenen Daten einander widersprechen.

###### *NRTL-Modell* {#nrtl-modell-.unnumbered}

Wilson (1964) stellte ein Modell vor, das $g^{E}$ mit dem Molanteil in Beziehung setzt, hauptsächlich auf molekularen Überlegungen beruhend und unter Verwendung des Konzepts der lokalen Zusammensetzung. Das Konzept der lokalen Zusammensetzung besagt im Wesentlichen, dass die Zusammensetzung des Systems in der Umgebung eines bestimmten Moleküls wegen der intermolekularen Kräfte nicht gleich der Gesamtzusammensetzung des Systems ist.

Die Wilson-Gleichung gibt die freie Überschussenthalpie nach Gibbs für eine Vielzahl von Gemischen gut wieder und ist besonders nützlich bei Lösungen polarer Komponenten oder solcher mit Neigung zur Assoziation in unpolaren Lösungsmitteln, bei denen die Gleichung von Van Laar oder die von Margules nicht ausreichen. Die Wilson-Gleichung hat den Vorteil, dass sie sich leicht auf Mehrkomponentenlösungen erweitern lässt, aber zwei Nachteile: Der erste, weniger wichtige, ist, dass die Gleichungen nicht auf Systeme anwendbar sind, bei denen die Logarithmen der Aktivitätskoeffizienten, aufgetragen als Funktion von *x*, ein Maximum oder ein Minimum zeigen. Solche Systeme sind jedoch nicht häufig. Der zweite, etwas ernstere, ist, dass das Wilson-Modell eine begrenzte Mischbarkeit nicht vorhersagen kann, es ist also für LLE-Berechnungen nicht nützlich.

Renon und Prausnitz entwickelten die *NRTL*-Gleichung *(Non-Random, Two-Liquid)*, die auf dem Konzept der lokalen Zusammensetzung beruht, aber im Gegensatz zum Wilson-Modell auf Systeme mit teilweiser Mischbarkeit anwendbar ist. Die Modellgleichung lautet:



\[
\ln\gamma_{i}=\frac{\underset{j=1}{\overset{n}{\sum}}\tau_{ji}x_{j}G_{ji}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{ki}}+\underset{j=1}{\overset{n}{\sum}}\frac{x_{j}G_{ij}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{kj}}\left(\tau_{ij}-\frac{\underset{m=1}{\overset{n}{\sum}}\tau_{mj}x_{m}G_{mj}}{\underset{k=1}{\overset{n}{\sum}}x_{k}G_{kj}}\right),
\]




\[
G_{ij}=exp(-\tau_{ij}\alpha_{ij}),
\]




\[
\tau_{ij}=a_{ij}/RT,
\]


\
wobei







$\gamma_{i}$ Aktivitätskoeffizient der Komponente *i*

$x_{i}$ Molanteil der Komponente *i*

$a_{ij}$ Wechselwirkungsparameter zwischen *i-j* $(a_{ij}\neq a_{ji})$ (cal/mol)

$T$ Temperatur (K)

$\alpha_{ij}$ Nichtzufälligkeitsparameter für das Paar *i-j* $(\alpha_{ij}=\alpha_{ji})$



Die Bedeutung von $G_{ij}$ ähnelt der von $\Lambda_{ij}$ aus der Wilson-Gleichung, das heißt, beide sind charakteristische Energieparameter der Wechselwirkung *ij*. Der Parameter hängt mit der Nichtzufälligkeit des Gemischs zusammen, das heißt damit, dass die Komponenten im Gemisch nicht zufällig verteilt sind, sondern einem Muster folgen, das durch die lokale Zusammensetzung vorgegeben ist. Wenn er null ist, ist das Gemisch vollständig zufällig, und die Gleichung geht in die Margules-Gleichung mit zwei Konstanten über.

Für ideale oder mäßig ideale Systeme bietet das NRTL-Modell gegenüber Van Laar und Margules mit drei Konstanten keinen großen Vorteil, aber für stark nichtideale Systeme kann diese Gleichung experimentelle Daten gut wiedergeben, auch wenn zur Abschätzung der drei erforderlichen Parameter Daten guter Qualität nötig sind.

#### Enthalpie, Entropie und Wärmekapazitäten

###### *Peng-Robinson, Soave-Redlich-Kwong* {#peng-robinson-soave-redlich-kwong-.unnumbered}

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*$H^{id}$ Werte werden aus der Wärmekapazität des idealen Gases berechnet. Für Gemische wird ein molarer Mittelwert verwendet.*</span> <span class="sans-serif">*Der von der Zustandsgleichung berechnete Wert gilt für die Phase, unabhängig von der Anzahl der Komponenten im Gemisch.*</span> |
> |:---|:--:|

Für kubische Zustandsgleichungen werden Enthalpie, Entropie und Wärmekapazitäten mithilfe von *Abweichungsfunktionen* berechnet, die den Unterschied zwischen der Eigenschaft des realen Fluids und der des entsprechenden Idealgasgemischs bei derselben Temperatur und Zusammensetzung quantifizieren. Die Abweichungsfunktionen sind definiert als ,



\[
\frac{H-H^{id}}{RT}=X;\:\frac{S-S^{id}}{R}=Y
\]


Die Werte für $X$ und $Y$ werden von den Zustandsgleichungen PR und SRK gemäß Tabelle [1](#tab:Entalpia/Entropia-por-equações) berechnet:\



<a id="tab:Entalpia/Entropia-por-equações"></a>



|  |  |  |
|:--:|:--:|:--:|
|  | <span class="roman">$\frac{H-H^{id}}{RT}$</span> | $\frac{S-S^{id}}{R}$ |
| PR | $Z-1-\frac{1}{2^{1,5}bRT}\left[a-T\frac{da}{dT}\right]\times$ | $\ln(Z-B)-\ln\frac{P}{P^{0}}-\frac{A}{2^{1,5}bRT}\left[\frac{T}{a}\frac{da}{dT}\right]\times$ |
|  | <span class="roman">$\times\ln\left[\frac{V+2,414b}{V+0,414b}\right]$</span> | $\times\ln\left[\frac{V+2,414b}{V+0,414b}\right]$ |
| SRK | $Z-1-\frac{1}{bRT}\left[a-T\frac{da}{dT}\right]\times$ | $\ln(Z-B)-\ln\frac{P}{P^{0}}-\frac{A}{B}\left[\frac{T}{a}\frac{da}{dT}\right]\times$ |
|  | $\times\ln\left[1+\frac{b}{V}\right]$ | $\times\ln\left[1+\frac{B}{Z}\right]$ |

Tabelle 1: Berechnung von Enthalpie und Entropie mit einer Zustandsgleichung



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*In DWSIM gilt $P_{o}$ = 1 atm.*</span> |
> |:---|:--:|

Wärmekapazitäten ergeben sich direkt aus der Zustandsgleichung, mithilfe der folgenden thermodynamischen Beziehungen:



\[
C_{p}-C_{p}^{id}=T\intop_{\infty}^{V}\left(\frac{\partial^{2}P}{\partial T^{2}}\right)dV-\frac{T(\partial P/\partial T)_{V}^{2}}{(\partial P/\partial V)_{T}}-R
\]




\[
C_{p}-C_{v}=-T\frac{\left(\frac{\partial P}{\partial T}\right)_{V}^{2}}{\left(\frac{\partial P}{\partial V}\right)_{T}}
\]


###### *Lee-Kesler* {#lee-kesler-.unnumbered}

Enthalpien, Entropien und Wärmekapazitäten werden vom Lee-Kesler-Modell durch die folgenden Gleichungen berechnet:



<a id="eq:LKH"></a>

\[
\frac{H-H^{id}}{RT_{c}}=T_{r}\left(Z-1-\frac{b_{2}+2b_{3}/T_{r}+3b_{4}/T_{r}^{2}}{T_{r}V_{r}}-\frac{c_{2}-3c_{3}/T_{r}^{2}}{2T_{r}V_{r}^{2}}+\frac{d_{2}}{5T_{r}V_{r}^{2}}+3E\right)\tag{14}
\]




\[
\frac{S-S^{id}}{R}+\ln\left(\frac{P}{P_{0}}\right)=\ln Z-\frac{b_{2}+b_{3}/T_{r}^{2}+2b_{4}/T_{r}^{3}}{V_{r}}-\frac{c_{1}-2c_{3}/T_{r}^{3}}{2V_{r}^{2}}+\frac{d_{1}}{5V_{r}^{5}}+2E
\]




\[
\frac{C_{v}-C_{v}^{id}}{R}=\frac{2\left(b_{3}+3b_{4}/T_{r}\right)}{T_{r}^{2}V_{r}}-\frac{3c_{3}}{T_{r}^{3}V_{r}^{2}}-6E
\]




\[
\frac{C_{p}-C_{p}^{id}}{R}=\frac{C_{v}-C_{v}^{id}}{R}-1-T_{r}\frac{\left(\frac{\partial P_{r}}{\partial T_{r}^{}}\right)_{V_{r}}^{2}}{\left(\frac{\partial P_{r}}{\partial V_{r}}\right)_{T_{r}}}
\]




\[
E=\frac{c_{4}}{2T_{r}^{3}\gamma}\left[\beta+1-\left(\beta+1+\frac{\gamma}{V_{r}^{2}}\right)\exp\left(-\frac{\gamma}{V_{r}^{2}}\right)\right]
\]


> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Zur Berechnung von $V_{r}$ ist ein iteratives Verfahren erforderlich. Der Benutzer sollte stets die von DWSIM erzeugten Werte beobachten, um Probleme bei den vom Lee-Kesler-Modell erzeugten Kompressibilitätsfaktoren zu erkennen.*</span> |
> |:---|:--:|



\[
Z=\frac{P_{r}V_{r}}{T_{r}}=1+\frac{B}{V_{r}}+\frac{C}{V_{r}^{2}}+\frac{D}{V_{r}^{5}}+\frac{c_{4}}{T_{r}^{3}V_{r}^{2}}\left(\beta+\frac{\gamma}{V_{r}^{2}}\right)\exp\left(-\frac{\gamma}{V_{r}^{2}}\right)
\]




\[
B=b_{1}-b_{2}/T_{r}-b_{3}/T_{r}^{2}-b_{4}/T_{r}^{3}
\]




\[
C=c_{1}-c_{2}/T_{r}+c_{3}/T_{r}^{3}
\]




\[
D=d_{1}+d_{2}/T_{r}
\]


Jede Eigenschaft muss anhand von zwei Fluiden berechnet werden, die vom Hauptfluid verschieden sind, einem einfachen und einem als Referenz. Zum Beispiel für den Kompressibilitätsfaktor,



\[
Z=Z^{(0)}+\frac{\omega}{\omega^{(r)}}\left(Z^{(r)}-Z^{(0)}\right),
\]


wobei sich der Exponent $(0)$ auf das einfache Fluid bezieht und der Exponent $(r)$ auf das Referenzfluid. Die Eigenschaftsberechnung mit dem Lee-Kesler-Modell sollte daher der folgenden Abfolge folgen (Beispiel Enthalpieberechnung):

1.  $V_{r}$ und $Z^{(0)}$ werden für das einfache Fluid bei $T_{r}$ und $P_{r}$ des Fluids berechnet. Mit der Gleichung [14](#eq:LKH) und mit den Konstanten für das einfache Fluid, wie in Tabelle [2](#tab:Constantes-para-o) angegeben, wird $(H-H^{0})/RT_{c}$ berechnet. Dieser Term ist $\left[(H-H^{0})/RT_{c}\right]^{(0)}$ . In dieser Berechnung ist $Z$ in der Gleichung [14](#eq:LKH) gleich $Z^{(0)}$ .

2.  Schritt 1 wird mit denselben $T_{r}$ und $P_{r}$ wiederholt, aber mit den Konstanten für das Referenzfluid, wie in Tabelle [2](#tab:Constantes-para-o) angegeben. Mit diesen Werten erlaubt die Gleichung [14](#eq:LKH) die Berechnung von $\left[(H-H^{0})/RT_{c}\right]^{(r)}$ . In diesem Schritt ist $Z$ in der Gleichung [14](#eq:LKH) gleich $Z^{(r)}$ .

3.  Schließlich bestimmt man die Residualenthalpie für das betrachtete Fluid durch



\[
\begin{eqnarray}
\left[(H-H^{0})/RT_{c}\right] & = & \left[(H-H^{0})/RT_{c}\right]^{(0)}+ \\
 &  & \frac{\omega}{\omega^{(r)}}\left(\left[(H-H^{0})/RT_{c}\right]^{(r)}-\left[(H-H^{0})/RT_{c}\right]^{(0)}\right),
\end{eqnarray}
\]


wobei $\omega^{(r)}=0,3978$ .\



<a id="tab:Constantes-para-o"></a>



|                       |                 |               |
|:---------------------:|:---------------:|:-------------:|
|       Konstante       | Einfaches Fluid | Referenzfluid |
|       $b_{1}$       |    0.1181193    |   0.2026579   |
|       $b_{2}$       |    0.265728     |   0.331511    |
|       $b_{3}$       |    0.154790     |   0.027655    |
|       $b_{4}$       |    0.030323     |   0.203488    |
|       $c_{1}$       |    0.0236744    |   0.0313385   |
|       $c_{2}$       |    0.0186984    |   0.0503618   |
|       $c_{3}$       |       0.0       |   0.016901    |
|       $c_{4}$       |    0.042724     |   0.041577    |
| $d_{1}\times10^{4}$ |     0155488     |    0.48736    |
| $d_{2}\times10^{4}$ |    0.623689     |   0.0740336   |
|       $\beta$       |     0.65392     |     1.226     |
|      $\gamma$       |    0.060167     |    0.03754    |

Tabelle 2: Konstanten für das Lee-Kesler-Modell



#### Schallgeschwindigkeit

Die Schallgeschwindigkeit in einer gegebenen Phase wird durch die folgenden Gleichungen berechnet:



\[
c=\sqrt{\frac{K}{\rho}},
\]








wobei:

$c$ Schallgeschwindigkeit (m/s)

$K$ Kompressionsmodul (Pa)

$\rho$ Phasendichte (kg/m³)



#### Joule-Thomson-Koeffizient

In der Thermodynamik beschreibt der Joule-Thomson-Effekt (auch Joule-Kelvin-Effekt, Kelvin-Joule-Effekt oder Joule-Thomson-Expansion genannt) die Temperaturänderung eines realen Gases oder einer realen Flüssigkeit, wenn sie durch ein Ventil oder einen porösen Stopfen gedrückt wird, während sie isoliert gehalten wird, sodass keine Wärme mit der Umgebung ausgetauscht wird. Dieser Vorgang heißt Drosselprozess oder Joule-Thomson-Prozess. Bei Raumtemperatur kühlen sich alle Gase außer Wasserstoff, Helium und Neon bei der Expansion im Joule-Thomson-Prozess ab. Die Änderungsrate der Temperatur in Bezug auf den Druck in einem Joule-Thomson-Prozess ist der Joule-Thomson-Koeffizient.

Der Joule-Thomson-Koeffizient für eine gegebene Phase wird nach der folgenden Definition berechnet:



\[
\mu=\left(\frac{\partial T}{\partial P}\right)_{H},
\]


Der JT-Koeffizient wird mit den Zustandsgleichungen PR und SRK rigoros berechnet, während für alle anderen Modelle die Goldzberg-Korrelation verwendet wird,



\[
\mu=\frac{0.0048823T_{pc}\left(18/T_{pr}^{2}-1\right)}{P_{pc}C_{p}\gamma},
\]


für Gase und



\[
\mu=-\frac{1}{\rho C_{p}},
\]


für Flüssigkeiten.

