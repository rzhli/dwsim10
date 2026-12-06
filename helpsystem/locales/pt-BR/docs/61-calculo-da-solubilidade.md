# Cálculo da solubilidade

A fase sólida é considerada o soluto puro. Na saturação, a atividade do soluto no líquido é igual à razão entre as fugacidades do sólido puro e do líquido puro sub-resfriado, que vem dos dados de fusão:



<a id="eq:solscreen_sle"></a>

\[
\ln\left(x_{1}\gamma_{1}\right)=-\frac{\Delta H_{fus}}{R\,T}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta C_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)\tag{1}
\]


onde $x_{1}$ é a fração molar do soluto na solução saturada, $\gamma_{1}$ o seu coeficiente de atividade, $T_{f}$ o ponto de fusão, $\Delta H_{fus}$ a entalpia de fusão no ponto de fusão e $\Delta C_{p}$ a diferença entre as capacidades caloríficas do líquido e do sólido no ponto de fusão. O último termo é omitido quando o componente não tem $\Delta C_{p}$.

Com um pacote de coeficiente de atividade, a ferramenta obtém $\gamma_{1}$ do modelo. Com uma equação de estado, ela usa a razão entre o coeficiente de fugacidade do soluto na mistura e o do soluto líquido puro. Como $\gamma_{1}$ depende da composição, a equação é resolvida para $x_{1}$: a ferramenta varre a composição a partir da diluição infinita e fica com a menor raiz, que é a solução saturada do lado do solvente mesmo quando o modelo prevê duas fases líquidas.

Com $\gamma_{1}=1$, a equação dá a solubilidade ideal, que é a mesma em todos os solventes. A ferramenta a mostra junto às curvas, em base de fração molar, como referência.

