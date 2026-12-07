# Portée et notation

Pour un composé $i$ , le coefficient de fugacité dans une phase est $\varphi_{i}$ , le coefficient d’activité du liquide est $\gamma_{i}$ , et le rapport d’équilibre est $K_{i}=y_{i}/x_{i}$ . Les dérivées par rapport à la température sont prises à pression et composition constantes ; les dérivées par rapport à la composition, à température et pression constantes.

Les dérivées par rapport à la composition sont données en nombres de moles, évaluées pour un total d’une mole. Comme les grandeurs intensives ne dépendent de la composition qu’au travers des fractions molaires $x_{j}=n_{j}/\sum_{k}n_{k}$ , une dérivée par rapport au nombre de moles se déduit des dérivées par rapport aux fractions molaires par la projection



<a id="eq:d-project"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial n_{j}}=\frac{\partial\ln\gamma_{i}}{\partial x_{j}}-\sum_{k}x_{k}\frac{\partial\ln\gamma_{i}}{\partial x_{k}}\tag{1}
\]


qui impose automatiquement la contrainte de Gibbs-Duhem $\sum_{j}x_{j}\,\partial\ln\varphi_{i}/\partial n_{j}=0$ .

Le rapport d’équilibre K et ses dérivées sont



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


la dérivée par rapport à la composition étant prise par rapport aux nombres de moles du liquide, pour lesquels le coefficient de fugacité de la vapeur est indépendant de la composition du liquide. Il reste, pour chaque modèle, à calculer la dérivée de $\ln\varphi_{i}$ (équation d’état) ou de $\ln\gamma_{i}$ (modèle d’activité).

