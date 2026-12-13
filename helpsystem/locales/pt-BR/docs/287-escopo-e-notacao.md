# Escopo e notação

Para um componente $i$ , o coeficiente de fugacidade em uma fase é $\varphi_{i}$ , o coeficiente de atividade do líquido é $\gamma_{i}$ e a razão de equilíbrio é $K_{i}=y_{i}/x_{i}$ . As derivadas em relação à temperatura são tomadas a pressão e composição constantes; as derivadas em relação à composição, a temperatura e pressão constantes.

As derivadas em relação à composição são dadas em base de número de mols, avaliadas em um total de um mol. Como as grandezas intensivas dependem da composição apenas por meio das frações molares $x_{j}=n_{j}/\sum_{k}n_{k}$ , uma derivada em relação ao número de mols é obtida das derivadas em relação às frações molares pela projeção



<a id="eq:d-project"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial n_{j}}=\frac{\partial\ln\gamma_{i}}{\partial x_{j}}-\sum_{k}x_{k}\frac{\partial\ln\gamma_{i}}{\partial x_{k}}\tag{1}
\]


que impõe automaticamente a restrição de Gibbs-Duhem $\sum_{j}x_{j}\,\partial\ln\varphi_{i}/\partial n_{j}=0$ .

O valor K e as suas derivadas são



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


sendo a derivada em relação à composição tomada em relação aos números de mols do líquido, para os quais o coeficiente de fugacidade do vapor é independente da composição do líquido. A tarefa restante, para cada modelo, é a derivada de $\ln\varphi_{i}$ (EOS) ou de $\ln\gamma_{i}$ (modelo de atividade).

