# Aktivitätsmodelle für Elektrolyte

Die Elektrolytmodelle fügen einen elektrostatischen Beitrag hinzu und sind in der Anwendung an ein chemisches Speziierungsgleichgewicht gekoppelt, das seinerseits durch Newton-Iteration gelöst wird. Analytische Ableitungen der Aktivitätskoeffizienten dienen zwei Abnehmern. Der erste ist dieser Löser für die Speziierung, der eine exakte Jacobi-Matrix erhält, statt in jeder Iteration das gesamte Modell durch finite Differenzen neu aufzubauen. Der zweite ist das Stoffdatenpaket selbst: Die Ableitungen der Aktivitätskoeffizienten werden zu Ableitungen der K-Werte zusammengesetzt, die der rigorose Kolonnenlöser benötigt, und im letzten Unterabschnitt unten beschrieben.

#### Erweitertes UNIQUAC {#erweitertes-uniquac}

Der Aktivitätskoeffizient besteht aus den kombinatorischen und den Restanteilen von UNIQUAC (wie oben) und einem elektrostatischen Term nach Debye-Hückel. Der Restanteil verwendet $\psi_{ji}=\exp\!\big[-(u_{ji}-u_{ii})/T\big]$ mit $u_{ij}(T)=u_{ij}^{0}+u_{ij}^{T}(T-298.15)$ , sodass man mit $\Delta u_{ji}=u_{ji}-u_{ii}$ und $\Delta u_{ji}^{T}=u_{ji}^{T}-u_{ii}^{T}$ schreiben kann



<a id="eq:d-exu-dpsidt"></a>

\[
\frac{\partial\psi_{ji}}{\partial T}=\psi_{ji}\!\left(-\frac{\Delta u_{ji}^{T}}{T}+\frac{\Delta u_{ji}}{T^{2}}\right)\tag{1}
\]


was in die oben angegebene Temperaturableitung des UNIQUAC-Restanteils eingeht. Der Debye-Hückel-Term ist linear im Parameter $A(T)$ , sodass $\ln\gamma_{i}^{\mathrm{DH}}=A(T)f_{i}(I_{x})$ und $\partial\ln\gamma_{i}^{\mathrm{DH}}/\partial T=(A'(T)/A(T))\ln\gamma_{i}^{\mathrm{DH}}$ gilt. Hier ist $I_{x}=\tfrac{1}{2}\sum_{k}m_{k}z_{k}^{2}$ die auf der Molalität basierende Ionenstärke, $m_{k}=x_{k}/(x_{w}M_{w})$ , und mit $s=\sqrt{I_{x}}$ , $b=1.5$ , $\beta=1+bs$ sind die Anteile von Wasser und Ionen $f_{w}=\tfrac{2M_{w}}{b^{3}}(1+bs-1/\beta-2\ln\beta)$ und $f_{i}=-z_{i}^{2}s/\beta$ . Die Ableitung nach der Zusammensetzung geht über $s$ ein:



<a id="eq:d-exu-dx"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{w}^{\mathrm{DH}}}{\partial x_{k}} & =\frac{2AM_{w}s^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}},\qquad\frac{\partial\ln\gamma_{i}^{\mathrm{DH}}}{\partial x_{k}}=-\frac{Az_{i}^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}}\\
\frac{\partial s}{\partial x_{k}} & =\frac{1}{2s}\frac{\partial I_{x}}{\partial x_{k}},\qquad\frac{\partial I_{x}}{\partial x_{k}}=\frac{z_{k}^{2}}{2M_{w}x_{w}}-\frac{I_{x}\delta_{wk}}{x_{w}}
\end{aligned}\tag{2}
\]


Die Referenz für unendliche Verdünnung der Ionen ist von der Zusammensetzung unabhängig. Ihr Restanteil ist temperaturabhängig, und ihre Temperaturableitung wird für Ionen abgezogen.

#### Elektrolyt-NRTL (eNRTL) {#elektrolyt-nrtl-enrtl}

Der Aktivitätskoeffizient nach eNRTL besteht aus einem langreichweitigen Term nach Pitzer-Debye-Hückel und einem kurzreichweitigen Term der lokalen Zusammensetzung. Seine Wechselwirkungsparameter sind temperaturunabhängig, sodass die einzige Temperaturabhängigkeit in der Debye-Hückel-Konstante $A_{\varphi}(T)\propto T^{-3/2}$ liegt. Da der langreichweitige Term linear in $A_{\varphi}$ ist, ist die Temperaturableitung exakt:



<a id="eq:d-enr-dt"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial T}=-\frac{3}{2T}\,\ln\gamma_{i}^{\mathrm{LR}}\tag{3}
\]


Die langreichweitige Ableitung nach der Zusammensetzung ist in geschlossener Form über die Ionenstärke $I_{x}=\tfrac{1}{2}\sum_{k}x_{k}z_{k}^{2}$ auf der Basis von Stoffmengenanteilen angegeben (sodass $\partial I_{x}/\partial x_{k}=\tfrac{1}{2}z_{k}^{2}$ ): Mit $s=\sqrt{I_{x}}$ , $\rho=14.9$ , $\beta=1+\rho s$ und dem Vorfaktor $P=(1000/M_{s})^{1/2}A_{\varphi}$ lauten die Ableitungen für Ionen und Lösungsmittel



<a id="eq:d-enr-lr"></a>

\[
\begin{aligned}\frac{\partial\ln\gamma_{i}^{\mathrm{LR}}}{\partial x_{k}} & =-P\!\left[\frac{2z_{i}^{2}}{\beta}+\frac{(z_{i}^{2}-6I_{x})\beta-(z_{i}^{2}s-2I_{x}s)\rho}{\beta^{2}}\right]\!\frac{\partial s}{\partial x_{k}}\\
\frac{\partial\ln\gamma_{m}^{\mathrm{LR}}}{\partial x_{k}} & =(1000/M_{s})^{1/2}\,2A_{\varphi}M_{s}\frac{s^{2}}{\beta^{2}}\frac{\partial s}{\partial x_{k}}
\end{aligned}\tag{4}
\]


Der kurzreichweitige Term mit mehreren Paaren ist eine explizite Funktion der Zusammensetzung, die nur aus Summen, Produkten, Quotienten und Exponentialfunktionen aufgebaut ist. Seine Ableitung nach der Zusammensetzung wird durch automatische Differentiation desselben Ausdrucks im Vorwärtsmodus exakt bis auf Maschinengenauigkeit erhalten, sodass eine fehleranfällige Ableitung von Hand entfällt.

#### Von den Aktivitätskoeffizienten zu den K-Werten

Die beiden Unterabschnitte oben geben $\partial\ln\gamma_{i}/\partial T$ und $\partial\ln\gamma_{i}/\partial n_{j}$ für die Modelle selbst an. Um zu den K-Werten zu gelangen, braucht man den Ausdruck, den das Stoffdatenpaket tatsächlich um sie herum auswertet. Dieser ist stückweise definiert: Ein wässriger Elektrolyt enthält ionische Spezies, gelöste Stoffe oberhalb ihrer kritischen Temperatur und gewöhnliche kondensierbare Komponenten, und jede dieser Gruppen hat eine andere Form. Schreibt man $m_{i}$ für die Molalität der Spezies $i$ und $w$ für die Masse des Lösungsmittels je Mol Gemisch,



<a id="eq:d-elec-phi"></a>

\[
\varphi_{i}^{L}=\begin{cases}
m_{i}\,\gamma_{i} & \text{ions and salts}\\
K_{H,i}(T)/P & \text{supercritical solutes}\\
\gamma_{i}\,P_{i}^{\mathrm{sat}}(T)/P & \text{condensable components}
\end{cases}\tag{5}
\]


Jeder Zweig wird für sich abgeleitet. Die Molalität enthält keine Temperatur, sodass für ein Ion $\partial\ln\varphi_{i}/\partial T=\partial\ln\gamma_{i}/\partial T$ gilt. Bei einer kondensierbaren Komponente trägt zusätzlich der Dampfdruck bei, was $\partial\ln\gamma_{i}/\partial T+\partial\ln P_{i}^{\mathrm{sat}}/\partial T$ ergibt. Der überkritische Zweig hat überhaupt keine Abhängigkeit von der Zusammensetzung. Kohlendioxid und Schwefelwasserstoff sind die nennenswerte Ausnahme: Ihre Henry-Konstanten sind durch explizite Korrelationen der Form $\exp\!\left(a-b/T-c\ln T+eT\right)$ gegeben, deren logarithmische Ableitung $b/T^{2}-c/T+e$ exakt ist. Die übrigen Henry-Konstanten und die Dampfdrücke stammen aus einem von etwa zwölf Korrelationen je Komponente und werden zentral in der Temperatur differenziert. Jede ist eine einzige glatte Funktion einer Variablen, sodass dies praktisch exakt ist und nicht dasselbe wie das Differenzieren eines gesamten K-Werts.

Die Ableitung nach der Zusammensetzung folgt derselben Aufteilung. Nur der ionische Zweig trägt eine Zusammensetzung außerhalb des Aktivitätskoeffizienten, und zwar über die Molalität $m_{i}=x_{i}/w$ mit $w=\sum_{k\in\mathrm{solv}}x_{k}M_{k}$ . Auf der Basis der Gesamtstoffmenge, die die Löser verwenden, heben sich die beiden Einheitsterme von $\partial\ln x_{i}/\partial n_{j}$ und $\partial\ln w/\partial n_{j}$ auf und hinterlassen



<a id="eq:d-elec-dlnm"></a>

\[
\frac{\partial\ln m_{i}}{\partial n_{j}}=\frac{\delta_{ij}}{x_{i}}-\begin{cases}
M_{j}/w & j\in\mathrm{solv}\\
0 & \text{otherwise}
\end{cases}\tag{6}
\]


Die Dampfphase ist standardmäßig ideal. In diesem Fall sind ihre Fugazitätskoeffizienten Konstanten und fallen heraus. Mit der Option für reale Gase ist sie Peng-Robinson und verwendet die geschlossene Form aus dem ersten Abschnitt wieder. Die Ableitungen der K-Werte folgen dann aus den allgemeinen Beziehungen des Abschnitts „Geltungsbereich und Notation“.

Ein praktischer Punkt gilt für jedes Aktivitätsmodell, das auf diesem Weg erreicht wird: Die Ableitung und der Wert müssen bei derselben Zusammensetzung ausgewertet werden. Das klingt trivial und ist der häufigste Grund dafür, dass eine ansonsten korrekte geschlossene Form falsche Ergebnisse liefert. Ein Modell, das die ihm übergebene Zusammensetzung neu normiert und aus der Mitte einer Ableitungsroutine aufgerufen wird, die die nicht normierte bereits gelesen hat, liefert einen Wert auf der einen Basis und eine Ableitung auf einer anderen. Die Abweichung ist klein genug, um eine flüchtige Prüfung zu überstehen, und groß genug, um eine Newton-Richtung zu verderben.

