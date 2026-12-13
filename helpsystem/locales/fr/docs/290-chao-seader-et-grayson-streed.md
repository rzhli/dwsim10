# Chao-Seader et Grayson-Streed

Ces deux modèles sont des corrélations semi-empiriques et non des équations d’état, et tous deux sont explicites en température : côté liquide, il n’y a pas de racine cubique à suivre ni d’itération à défaire, ce qui rend leurs dérivées les plus directes de cette annexe. Le coefficient de fugacité du liquide est le produit d’un terme de composé pur et d’un coefficient d’activité de solution régulière,



<a id="eq:d-cs-phi"></a>

\[
\varphi_{i}^{L}=\nu_{i}\,\gamma_{i},\qquad\log_{10}\nu_{i}=\log_{10}\nu_{i}^{(0)}+\omega_{i}^{\mathrm{CS}}\log_{10}\nu_{i}^{(1)}\tag{1}
\]


où $\log_{10}\nu_{i}^{(0)}$ est un polynôme de la température réduite $T_{r,i}$ avec des termes de queue dépendant de la pression, $\log_{10}\nu_{i}^{(1)}$ est un second polynôme en $T_{r,i}$ seul, et $\omega_{i}^{\mathrm{CS}}$ est le facteur acentrique de Chao-Seader. Cette dernière grandeur est tabulée séparément du facteur acentrique ordinaire et les deux ne doivent pas être interchangés : substituer l’un à l’autre laisse intacts les coefficients de fugacité eux-mêmes et introduit une erreur systématique de plusieurs dizaines de pour cent sur la seule dérivée du liquide, ce qui est exactement le genre de défaut qu’une vérification par différences finies est là pour détecter. En dérivant terme à terme et en passant du logarithme décimal,



<a id="eq:d-cs-dnudt"></a>

\[
\frac{\partial\ln\nu_{i}}{\partial T}=\frac{\ln10}{T_{c,i}}\left(\frac{d\log_{10}\nu_{i}^{(0)}}{dT_{r,i}}+\omega_{i}^{\mathrm{CS}}\frac{d\log_{10}\nu_{i}^{(1)}}{dT_{r,i}}\right)\tag{2}
\]


Le coefficient d’activité est l’expression de solution régulière $\ln\gamma_{i}=V_{i}\left(\delta_{i}-\bar{\delta}\right)^{2}/(RT)$ , avec $\bar{\delta}=\sum_{j}x_{j}V_{j}\delta_{j}\big/\sum_{j}x_{j}V_{j}$ . Les volumes molaires et les paramètres de solubilité sont pris constants, de sorte que toute la dépendance en température se trouve dans $1/T$ et



<a id="eq:d-cs-dgammadt"></a>

\[
\frac{\partial\ln\gamma_{i}}{\partial T}=-\frac{\ln\gamma_{i}}{T}\tag{3}
\]


La phase vapeur des deux corrélations suit Redlich-Kwong, et deux propriétés de cette équation font l’essentiel du travail. Premièrement, $a_{i}\propto T^{-1/2}$ alors que $b_{i}$ est constant, de sorte que le mélange $a_{m}$ hérite de la même puissance et



<a id="eq:d-cs-dabdt"></a>

\[
\frac{\partial A}{\partial T}=-\frac{5A}{2T},\qquad\frac{\partial B}{\partial T}=-\frac{B}{T}\tag{4}
\]


Deuxièmement, le rapport $a_{i}/a_{m}$ qui apparaît sous la racine carrée de l’expression de la fugacité ne dépend pas du tout de la température, parce que $T^{-1/2}$ se simplifie exactement entre le numérateur et le dénominateur. En notant $t_{i}=(A/B)\left(b_{i}/b_{m}-2\sqrt{a_{i}/a_{m}}\right)$ le terme de fugacité qui le contient, le crochet est une pure composition et seul $A/B$ varie, ce qui donne $\partial t_{i}/\partial T=-3t_{i}/(2T)$ en une étape. La dérivée du facteur de compressibilité découle de la dérivation implicite de l’équation cubique, exactement comme dans les sections précédentes, prise sur la même racine que celle que sélectionne la routine de fugacité.

Seules les dérivées par rapport à la température sont fournies pour ces deux paquets ; la dérivée par rapport à la composition revient aux différences finies.

