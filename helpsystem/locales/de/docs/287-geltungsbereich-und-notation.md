# Geltungsbereich und Notation

Für eine Komponente $i$ ist der Fugazitätskoeffizient in einer Phase $\varphi_{i}$ , der Aktivitätskoeffizient der Flüssigkeit $\gamma_{i}$ und das Gleichgewichtsverhältnis $K_{i}=y_{i}/x_{i}$ . Temperaturableitungen werden bei konstantem Druck und konstanter Zusammensetzung gebildet, Ableitungen nach der Zusammensetzung bei konstanter Temperatur und konstantem Druck.

Die Ableitungen nach der Zusammensetzung werden auf der Basis von Stoffmengen angegeben und bei einer Gesamtstoffmenge von einem Mol ausgewertet. Da die intensiven Größen nur über die Stoffmengenanteile $x_{j}=n_{j}/\sum_{k}n_{k}$ von der Zusammensetzung abhängen, ergibt sich eine Ableitung nach den Stoffmengen aus den Ableitungen nach den Stoffmengenanteilen durch die Projektion



<a id="eq:d-project"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial n_{j}}=\frac{\partial\ln\gamma_{i}}{\partial x_{j}}-\sum_{k}x_{k}\frac{\partial\ln\gamma_{i}}{\partial x_{k}}\tag{1}
\]


die die Gibbs-Duhem-Bedingung $\sum_{j}x_{j}\,\partial\ln\varphi_{i}/\partial n_{j}=0$ automatisch erzwingt.

Der K-Wert und seine Ableitungen lauten



<a id="eq:d-kdef"></a>

\[
K_{i}=\frac{\varphi_{i}^{L}}{\varphi_{i}^{V}}\;\text{(EOS)},\qquad K_{i}=\frac{\gamma_{i}P_{i}^{\mathrm{sat}}}{\varphi_{i}^{V}P}\;\text{(activity)}\tag{2}
\]




<a id="eq:d-kderiv"></a>

\[
\begin{aligned}\frac{\partial K_{i}}{\partial T} & =K_{i}\!\left(\frac{\partial\ln\varphi_{i}^{L}}{\partial T}-\frac{\partial\ln\varphi_{i}^{V}}{\partial T}\right)\\
\frac{\partial K_{i}}{\partial n_{j}} & =K_{i}\,\frac{\partial\ln\varphi_{i}^{L}}{\partial n_{j}}
\end{aligned}\tag{3}
\]


wobei die Ableitung nach der Zusammensetzung nach den Stoffmengen der Flüssigkeit gebildet wird, von denen der Fugazitätskoeffizient des Dampfes unabhängig ist. Für jedes Modell bleibt dann noch die Ableitung von $\ln\varphi_{i}$ (Zustandsgleichung) bzw. von $\ln\gamma_{i}$ (Aktivitätsmodell) zu bestimmen.

