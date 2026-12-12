# Peng-Robinson-Stryjek-Vera 2 (PRSV2 y PRSV2-VL)

PRSV2 mantiene el ensamblaje de Peng-Robinson, pero hace que el parámetro alfa dependa de la temperatura:



<a id="eq:d-prsv2-kappa"></a>

\[
\begin{aligned}\kappa_{i} & =\kappa_{0,i}+\left[\kappa_{1,i}+\kappa_{2,i}\!\left(\kappa_{3,i}-T_{r,i}\right)\!\left(1-\sqrt{T_{r,i}}\right)\right]\\
 & \quad{}\times\left(1+\sqrt{T_{r,i}}\right)\!\left(0.7-T_{r,i}\right)
\end{aligned}\tag{1}
\]


con $T_{r,i}=T/T_{c,i}$ y $\kappa_{0,i}=0.378893+1.4897153\,\omega_{i}-0.17131848\,\omega_{i}^{2}+0.0196554\,\omega_{i}^{3}$ . Como $\kappa_{i}$ depende de la temperatura, la derivada de alfa gana un término adicional



<a id="eq:d-prsv2-dadt"></a>

\[
\frac{da_{i}}{dT}=\Omega_{a}\frac{R^{2}T_{c,i}^{2}}{P_{c,i}}\,2\sqrt{\alpha_{i}}\left[\frac{d\kappa_{i}}{dT}\!\left(1-\sqrt{T_{r,i}}\right)-\frac{\kappa_{i}}{2\sqrt{T\,T_{c,i}}}\right]\tag{2}
\]


donde $d\kappa_{i}/dT=(1/T_{c,i})\,d\kappa_{i}/dT_{r,i}$ se obtiene derivando la expresión de $\kappa_{i}$ anterior con respecto a $T_{r,i}$ . Todo lo demás sigue el ensamblaje de Peng-Robinson de la sección anterior. La derivada con respecto a la composición deriva además la regla de mezcla de Stryjek-Vera, que depende de la composición.

La variante PRSV2-VL reemplaza esa regla de mezcla por la forma de van Laar



<a id="eq:d-prsv2vl-aij"></a>

\[
a_{ij}=\sqrt{a_{i}a_{j}}\left(1-\frac{k_{ij}k_{ji}}{x_{i}k_{ij}+x_{j}k_{ji}}\right)\tag{3}
\]


que tiene dos matrices de interacción y depende de la composición, pero no de la temperatura. Esa única observación es lo que hace manejable la derivada con respecto a la temperatura: el paréntesis es una constante con respecto a $T$ , por lo que cada $a_{ij}$ y cada suma construida a partir de él conserva sin cambios su factor de composición y se deriva únicamente a través del $a_{i}$ del componente puro,



<a id="eq:d-prsv2vl-daijdt"></a>

\[
\frac{\partial a_{ij}}{\partial T}=\frac{a_{ij}}{2}\left(\frac{1}{a_{i}}\frac{da_{i}}{dT}+\frac{1}{a_{j}}\frac{da_{j}}{dT}\right)\tag{4}
\]


con $da_{i}/dT$ de la ecuación [2](#eq:d-prsv2-dadt). Para esta variante, solo la derivada con respecto a la temperatura está disponible en forma cerrada; la derivada con respecto a la composición recurre a diferencias finitas. Dos salvaguardas mantienen el resultado analítico fiel a la función que deriva: la rutina se abstiene de responder, y el llamador vuelve a las diferencias finitas, siempre que el paso de verificación de la raíz haya desplazado la presión, porque esa rama agrega un término que no se incluyó en la derivada; y la rutina reproduce la misma salvaguarda numérica que la rutina de fugacidad aplica a su suma de corrección, para que las dos nunca terminen derivando expresiones diferentes.

