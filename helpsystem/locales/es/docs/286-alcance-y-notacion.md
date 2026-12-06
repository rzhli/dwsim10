# Alcance y notación

Para un componente $i$ , el coeficiente de fugacidad en una fase es $\varphi_{i}$ , el coeficiente de actividad del líquido es $\gamma_{i}$ y la relación de equilibrio es $K_{i}=y_{i}/x_{i}$ . Las derivadas con respecto a la temperatura se toman a presión y composición constantes; las derivadas con respecto a la composición, a temperatura y presión constantes.

Las derivadas con respecto a la composición se expresan en base de número de moles y se evalúan para un total de un mol. Como las magnitudes intensivas dependen de la composición solo a través de las fracciones molares $x_{j}=n_{j}/\sum_{k}n_{k}$ , una derivada con respecto al número de moles se obtiene a partir de las derivadas con respecto a las fracciones molares mediante la proyección



<a id="eq:d-project"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial n_{j}}=\frac{\partial\ln\gamma_{i}}{\partial x_{j}}-\sum_{k}x_{k}\frac{\partial\ln\gamma_{i}}{\partial x_{k}}\tag{1}
\]


que impone automáticamente la restricción de Gibbs-Duhem $\sum_{j}x_{j}\,\partial\ln\varphi_{i}/\partial n_{j}=0$ .

El valor K y sus derivadas son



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


donde la derivada con respecto a la composición se toma con respecto a los números de moles del líquido, para los cuales el coeficiente de fugacidad del vapor es independiente de la composición del líquido. La tarea restante, para cada modelo, es la derivada de $\ln\varphi_{i}$ (EOS) o de $\ln\gamma_{i}$ (modelo de actividad).

