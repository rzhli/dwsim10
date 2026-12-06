# Peng-Robinson-Stryjek-Vera 2 (PRSV2 e PRSV2-VL)

O PRSV2 mantém a estrutura de Peng-Robinson, mas torna o parâmetro alfa dependente da temperatura:



<a id="eq:d-prsv2-kappa"></a>

\[
\begin{aligned}\kappa_{i} & =\kappa_{0,i}+\left[\kappa_{1,i}+\kappa_{2,i}\!\left(\kappa_{3,i}-T_{r,i}\right)\!\left(1-\sqrt{T_{r,i}}\right)\right]\\
 & \quad{}\times\left(1+\sqrt{T_{r,i}}\right)\!\left(0.7-T_{r,i}\right)
\end{aligned}\tag{1}
\]


com $T_{r,i}=T/T_{c,i}$ e $\kappa_{0,i}=0.378893+1.4897153\,\omega_{i}-0.17131848\,\omega_{i}^{2}+0.0196554\,\omega_{i}^{3}$ . Como $\kappa_{i}$ depende da temperatura, a derivada de alfa ganha um termo extra



<a id="eq:d-prsv2-dadt"></a>

\[
\frac{da_{i}}{dT}=\Omega_{a}\frac{R^{2}T_{c,i}^{2}}{P_{c,i}}\,2\sqrt{\alpha_{i}}\left[\frac{d\kappa_{i}}{dT}\!\left(1-\sqrt{T_{r,i}}\right)-\frac{\kappa_{i}}{2\sqrt{T\,T_{c,i}}}\right]\tag{2}
\]


onde $d\kappa_{i}/dT=(1/T_{c,i})\,d\kappa_{i}/dT_{r,i}$ é obtido pela derivação da expressão de $\kappa_{i}$ acima em relação a $T_{r,i}$ . Todo o resto segue a estrutura de Peng-Robinson da seção anterior. A derivada em relação à composição também deriva a regra de mistura de Stryjek-Vera, que depende da composição.

A variante PRSV2-VL substitui essa regra de mistura pela forma de van Laar



<a id="eq:d-prsv2vl-aij"></a>

\[
a_{ij}=\sqrt{a_{i}a_{j}}\left(1-\frac{k_{ij}k_{ji}}{x_{i}k_{ij}+x_{j}k_{ji}}\right)\tag{3}
\]


que tem duas matrizes de interação e depende da composição, mas não da temperatura. É essa única observação que torna a derivada em relação à temperatura tratável: o parêntese é uma constante em relação a $T$ , de modo que cada $a_{ij}$ e cada soma construída a partir dele mantém o seu fator de composição inalterado e é derivada apenas por meio do $a_{i}$ do componente puro,



<a id="eq:d-prsv2vl-daijdt"></a>

\[
\frac{\partial a_{ij}}{\partial T}=\frac{a_{ij}}{2}\left(\frac{1}{a_{i}}\frac{da_{i}}{dT}+\frac{1}{a_{j}}\frac{da_{j}}{dT}\right)\tag{4}
\]


com $da_{i}/dT$ da equação [2](#eq:d-prsv2-dadt). Apenas a derivada em relação à temperatura está disponível em forma fechada para esta variante; a derivada em relação à composição recorre a diferenças finitas. Duas salvaguardas mantêm o resultado analítico fiel à função que ele deriva: a rotina se recusa a responder, e o chamador volta às diferenças finitas, sempre que a etapa de verificação da raiz tiver deslocado a pressão, porque esse ramo acrescenta um termo do qual a derivada não foi tomada; e ela reproduz a mesma salvaguarda numérica que a rotina de fugacidade aplica à sua soma de correção, para que as duas nunca acabem derivando expressões diferentes.

