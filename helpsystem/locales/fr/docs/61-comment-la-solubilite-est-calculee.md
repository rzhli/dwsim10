# Comment la solubilité est calculée

La phase solide est considérée comme le soluté pur. À la saturation, l’activité du soluté dans le liquide est égale au rapport entre les fugacités du solide pur et du liquide pur surfondu, qui découle des données de fusion :



<a id="eq:solscreen_sle"></a>

\[
\ln\left(x_{1}\gamma_{1}\right)=-\frac{\Delta H_{fus}}{R\,T}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta C_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)\tag{1}
\]


où $x_{1}$ est la fraction molaire du soluté dans la solution saturée, $\gamma_{1}$ son coefficient d’activité, $T_{f}$ le point de fusion, $\Delta H_{fus}$ l’enthalpie de fusion au point de fusion et $\Delta C_{p}$ la différence entre les capacités calorifiques du liquide et du solide au point de fusion. Le dernier terme est omis lorsque le composé ne porte pas $\Delta C_{p}$.

Avec un paquet de coefficients d’activité, l’outil prend $\gamma_{1}$ dans le modèle. Avec une équation d’état, il prend le rapport entre le coefficient de fugacité du soluté dans le mélange et celui du soluté liquide pur. Comme $\gamma_{1}$ dépend de la composition, l’équation est résolue pour $x_{1}$ : l’outil balaie la composition à partir de la dilution infinie vers le haut et conserve la plus petite racine, qui est la solution saturée côté solvant, même lorsque le modèle prédit deux phases liquides.

Avec $\gamma_{1}=1$, l’équation donne la solubilité idéale, qui est la même dans tous les solvants. L’outil l’affiche à côté des courbes, en base de fraction molaire, comme référence.

