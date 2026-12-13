# Peng-Robinson-Stryjek-Vera 2 (PRSV2 et PRSV2-VL)

PRSV2 conserve l’assemblage de Peng-Robinson, mais rend le paramètre alpha dépendant de la température :



<a id="eq:d-prsv2-kappa"></a>

\[
\begin{aligned}\kappa_{i} & =\kappa_{0,i}+\left[\kappa_{1,i}+\kappa_{2,i}\!\left(\kappa_{3,i}-T_{r,i}\right)\!\left(1-\sqrt{T_{r,i}}\right)\right]\\
 & \quad{}\times\left(1+\sqrt{T_{r,i}}\right)\!\left(0.7-T_{r,i}\right)
\end{aligned}\tag{1}
\]


avec $T_{r,i}=T/T_{c,i}$ et $\kappa_{0,i}=0.378893+1.4897153\,\omega_{i}-0.17131848\,\omega_{i}^{2}+0.0196554\,\omega_{i}^{3}$ . Comme $\kappa_{i}$ dépend de la température, la dérivée de alpha gagne un terme supplémentaire



<a id="eq:d-prsv2-dadt"></a>

\[
\frac{da_{i}}{dT}=\Omega_{a}\frac{R^{2}T_{c,i}^{2}}{P_{c,i}}\,2\sqrt{\alpha_{i}}\left[\frac{d\kappa_{i}}{dT}\!\left(1-\sqrt{T_{r,i}}\right)-\frac{\kappa_{i}}{2\sqrt{T\,T_{c,i}}}\right]\tag{2}
\]


où $d\kappa_{i}/dT=(1/T_{c,i})\,d\kappa_{i}/dT_{r,i}$ s’obtient en dérivant par rapport à $T_{r,i}$ l’expression de $\kappa_{i}$ donnée plus haut. Tout le reste suit l’assemblage de Peng-Robinson de la section précédente. La dérivée par rapport à la composition dérive en plus la règle de mélange de Stryjek-Vera, qui dépend de la composition.

La variante PRSV2-VL remplace cette règle de mélange par la forme de van Laar



<a id="eq:d-prsv2vl-aij"></a>

\[
a_{ij}=\sqrt{a_{i}a_{j}}\left(1-\frac{k_{ij}k_{ji}}{x_{i}k_{ij}+x_{j}k_{ji}}\right)\tag{3}
\]


qui comporte deux matrices d’interaction et dépend de la composition, mais pas de la température. C’est cette seule observation qui rend la dérivée par rapport à la température exploitable : la parenthèse est une constante vis-à-vis de $T$ , de sorte que chaque $a_{ij}$ et chaque somme construite à partir de lui conservent leur facteur de composition inchangé et se dérivent uniquement à travers $a_{i}$ du composé pur,



<a id="eq:d-prsv2vl-daijdt"></a>

\[
\frac{\partial a_{ij}}{\partial T}=\frac{a_{ij}}{2}\left(\frac{1}{a_{i}}\frac{da_{i}}{dT}+\frac{1}{a_{j}}\frac{da_{j}}{dT}\right)\tag{4}
\]


avec $da_{i}/dT$ issu de l’équation [2](#eq:d-prsv2-dadt). Seule la dérivée par rapport à la température est disponible sous forme explicite pour cette variante ; la dérivée par rapport à la composition revient aux différences finies. Deux garde-fous maintiennent le résultat analytique fidèle à la fonction qu’il dérive : la routine renonce à répondre, et l’appelant revient aux différences finies, chaque fois que l’étape de vérification des racines a déplacé la pression, parce que cette branche ajoute un terme dont la dérivée n’a pas été calculée ; et elle reproduit le même garde-fou numérique que la routine de fugacité applique à sa somme de correction, de sorte que les deux ne peuvent jamais finir par dériver des expressions différentes.

