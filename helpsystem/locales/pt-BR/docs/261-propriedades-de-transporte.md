# Propriedades de transporte

#### Densidade

###### *Fase líquida* {#fase-líquida-.unnumbered}

Para os pacotes de propriedades que não usam EOS, o volume molar da fase líquida é calculado pela equação de Rackett modificada quando não há dados experimentais disponíveis ,



<a id="eq:liqdens"></a>

\[
V_{s}=\frac{RT_{C}}{P_{C}}Z_{RA}^{\left[1+\left(1-T_{r}\right)^{2/7}\right]},\tag{1}
\]








onde:

$V_{s}$ Volume molar saturado (m³/mol)

$T_{c}$ Temperatura crítica (K)

$P_{c}$ Pressão crítica (Pa)

$T_{r}$ Temperatura reduzida

$Z_{RA}$ Constante de Rackett do componente (ou da mistura)

$R$ Constante dos gases ideais (8,314 J/\[mol.K\])



> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Se $T\geqslant T_{cm},$ o método de Rackett não fornece um valor para $V_{s}$ e, nesse caso, o DWSIM usa o fator de compressibilidade gerado pela EOS para calcular a densidade da fase líquida.*</span> |
> |:---|:--:|

Para misturas, a equação [1](#eq:liqdens) se torna



\[
V_{s}=R\left(\sum\frac{x_{i}T_{c_{i}}}{P_{c_{i}}}\right)Z_{RA}^{\left[1+\left(1-T_{r}\right)^{2/7}\right]},
\]








com $\:$ $T_{r}=T/T_{cm}$ , e





\[
T_{c_{m}}=\sum\sum\phi_{i}\phi_{j}T_{c_{ij}},
\]




\[
\phi_{i}=\frac{x_{i}V_{c_{i}}}{\sum x_{i}V_{c_{i}}},
\]




\[
T_{c_{ij}}=\left[\frac{8\left(V_{c_{i}}V_{c_{j}}\right)^{1/2}}{\left(V_{c_{i}}^{1/3}+V_{c_{j}}^{1/3}\right)^{3}}\right]\left(T_{c_{i}}T_{c_{j}}\right)^{1/2},
\]








onde:

$x_{i}$ Fração molar

$V_{c_{i}}$ Volume crítico (m³/mol)



Se $Z_{RA}$ não estiver disponível, ele é calculado a partir do fator acêntrico do componente,



\[
Z_{RA}=0.2956-0.08775\omega,
\]


Se o componente (ou a mistura) não estiver saturado, aplica-se uma correção para levar em conta o efeito da pressão no volume,



\[
V=V_{s}\left[1-\left(0.0861488+0.0344483\omega\right)\ln\frac{\beta+P}{\beta+P_{vp}}\right],
\]








com





\[
\begin{eqnarray}
\frac{\beta}{P} & = & -1-9.070217\left(1-T_{r}\right)^{1/3}+62.45326\left(1-T_{r}\right)^{2/3}-135.1102\left(1-T_{r}\right)+ \\
 &  & +\exp\left(4.79594+0.250047\omega+1.14188\omega^{2}\right)\left(1-T_{r}\right)^{4/3},
\end{eqnarray}
\]








onde:

$V$ Volume do líquido comprimido (m³/mol)

$P$ Pressão (Pa)

$P_{vp}$ Pressão de vapor / pressão do ponto de bolha (Pa)



Por fim, a densidade é calculada a partir do volume molar pela seguinte relação:



\[
\rho=\frac{MM}{1000V},
\]








onde:

$\rho$ Densidade (kg/m³)

$V$ Volume específico do fluido (m³/mol)

$MM$ Volume molecular da fase líquida (kg/kmol)



###### *Fase vapor* {#fase-vapor-.unnumbered}

> 
>
> | *<span class="image placeholder" original-image-src="dialog-information.png" original-image-title="">image</span>* | <span class="sans-serif">*Para o pacote de propriedades* Ideal Gas*, o fator de compressibilidade é considerado igual a 1.*</span> |
> |:---|:--:|

A densidade da fase vapor é calculada a partir do fator de compressibilidade gerado pelo modelo de EOS, de acordo com a seguinte equação:



\[
\rho=\frac{MM\,P}{1000ZRT},
\]








onde:

$\rho$ Densidade (kg/m³)

$MM$ Massa molar da fase vapor (kg/kmol)

$P$ Pressão (Pa)

$Z$ Fator de compressibilidade da fase vapor

$R$ Constante dos gases ideais (8,314 J/\[mol.K\])

$T$ Temperatura (K)



Para gases ideais, usa-se a mesma equação, com Z = 1.

###### *Mistura* {#mistura-.unnumbered}

Se houver duas fases na temperatura e na pressão do sistema, a densidade da mistura é calculada pela seguinte expressão:



\[
\rho_{m}=f_{l}\rho_{l}+f_{v}\rho_{v},
\]








onde:

$\rho_{m,l,v}$ Densidade da mistura / da fase líquida / da fase vapor (kg/m³)

$f_{l,v}$ Fração volumétrica da fase líquida / vapor



#### Viscosidade

###### *Fase líquida* {#fase-líquida-1-.unnumbered}

Quando não há dados experimentais da mistura disponíveis, a viscosidade da mistura na fase líquida é estimada por uma regra de mistura logarítmica:



\[
\eta_{L}=\exp\left(\sum_{i}x_{i}\ln\eta_{i}\right),
\]


onde $\eta_{i}$ é a viscosidade do líquido do componente puro na temperatura do sistema, avaliada pela correlação



\[
\eta=\exp\left(A+B/T+C\ln T+DT^{E}\right),
\]


onde *A, B, C, D* e *E* são coeficientes experimentais (ou gerados pelo DWSIM no caso de pseudocomponentes ou hipotéticos).

###### *Fase vapor* {#fase-vapor-1-.unnumbered}

A viscosidade da fase vapor é calculada em duas etapas. Primeiro, quando não há dados experimentais disponíveis, a dependência com a temperatura é dada pela equação de *Lucas* ,



\[
\eta\xi=\left[0,.807T_{r}^{0,618}-0.357\exp(-0.449T_{r})+0.34\exp(-4.058T_{r})+0.018\right]
\]




\[
\xi=0,176\left(\frac{T_{c}}{MM^{3}P_{c}^{4}}\right)^{1/6},
\]








onde

$\eta$ Viscosidade ( $\mu P$ )

$T_{c},P_{c}$ Propriedades críticas do componente (ou da mistura)

$T_{r}$ Temperatura reduzida, $T/T_{c}$

$MM$ Massa molar (kg/kmol)



Na segunda etapa, a viscosidade experimental ou calculada pelo método de Lucas é corrigida para levar em conta o efeito da pressão, pelo método de *Jossi-Stiel-Thodos* ,



\[
\begin{eqnarray}
\left[\left(\eta-\eta_{0}\right)\left(\frac{T_{c}}{MM^{3}P_{c}^{4}}\right)^{1/6}+1\right]^{1/4} & = & 1.023+0.23364\rho_{r}+ \\
 & + & 0.58533\rho_{r}^{2}-0.40758\rho_{r}^{3}+0.093324\rho_{r}^{4},
\end{eqnarray}
\]








onde

$\eta,\eta_{0}$ Viscosidade corrigida / viscosidade calculada pelo método de Lucas ( $\mu P$ )

$T_{c},P_{c}$ Propriedades críticas do componente

$\rho_{r}$ Densidade reduzida, $\rho/\rho_{c}=V/V_{c}$

$MM$ Massa molar (kg/kmol)



Se a fase vapor contiver mais de um componente, a viscosidade é calculada pelo mesmo procedimento, mas com as propriedades necessárias calculadas por uma média molar.

#### Tensão superficial

Quando não há dados experimentais disponíveis, a tensão superficial da fase líquida é calculada por uma média molar das tensões dos componentes individuais, que são calculadas com a equação de *Brock*-*Bird* ,



\[
\frac{\sigma}{P_{c}^{2/3}T_{c}^{1/3}}=\left(0.132\alpha_{c}-0.279\right)\left(1-T_{r}\right)^{11/9}
\]




\[
\alpha_{c}=0.9076\left[1+\frac{T_{br}\ln(P_{c}/1.01325)}{1-T_{br}}\right],
\]








onde

$\sigma$ Tensão superficial (N/m)

$T_{c}$ Temperatura crítica (K)

$P_{c}$ Pressão crítica (Pa)

$T_{br}$ Ponto de ebulição normal reduzido, $T_{b}/T_{c}$



#### Compressibilidade isotérmica

A compressibilidade isotérmica de uma dada fase é calculada segundo a definição termodinâmica:



\[
\beta=-\frac{1}{V}\frac{\partial V}{\partial P}
\]


A expressão acima é calculada rigorosamente pelas equações de estado PR e SRK. Para os outros modelos, usa-se uma aproximação numérica da derivada.

#### Módulo de compressibilidade volumétrico

O módulo de compressibilidade volumétrico de uma fase é definido como o inverso da compressibilidade isotérmica:



\[
K=\frac{1}{\beta}
\]

