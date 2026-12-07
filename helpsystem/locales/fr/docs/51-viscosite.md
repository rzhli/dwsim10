# Viscosité

#### Lohrenz-Bray-Clark

La viscosité $\mu$ d’une phase est la viscosité $\mu^{*}$ du gaz dilué, donnée par la corrélation de Stiel et Thodos avec la règle de mélange de Herning et Zipperer, plus un terme en masse volumique réduite $\rho_{r}=\sum x_{i}v_{ci}/v$ :


\[
\left[\left(\mu-\mu^{*}\right)\xi+10^{-4}\right]^{1/4}=a_{1}+a_{2}\rho_{r}+a_{3}\rho_{r}^{2}+a_{4}\rho_{r}^{3}+a_{5}\rho_{r}^{4},
\]


avec $\xi=T_{c}^{1/6}M^{-1/2}p_{c}^{-2/3}$ du mélange et les coefficients 0.1023, 0.023364, 0.058533, $-$<!-- -->0.040758 et 0.0093324. La même expression sert pour le gaz et pour le liquide. Le résultat dépend de la puissance quatre d’un polynôme en masse volumique, il est donc sensible aux volumes critiques : le volume critique de fractions lourdes est la variable naturelle à ajuster, et un ajustement le maintient distinct du volume critique que les paramètres d’interaction utilisent.

#### États correspondants

Le modèle de Pedersen et Fredenslund prend la viscosité du méthane, le fluide de référence, à une température et une pression correspondantes :


\[
\mu(T,p)=\left(\frac{T_{c,mix}}{T_{c0}}\right)^{-1/6}\left(\frac{p_{c,mix}}{p_{c0}}\right)^{2/3}\left(\frac{M_{mix}}{M_{0}}\right)^{1/2}\frac{\alpha_{mix}}{\alpha_{0}}\,\mu_{0}\!\left(T_{0},p_{0}\right),
\]




\[
T_{0}=T\,\frac{T_{c0}\,\alpha_{0}}{T_{c,mix}\,\alpha_{mix}},\qquad p_{0}=p\,\frac{p_{c0}\,\alpha_{0}}{p_{c,mix}\,\alpha_{mix}},
\]


où l’indice 0 désigne le méthane, les propriétés pseudocritiques proviennent des règles de mélange des auteurs, et la masse molaire du mélange pondère les composants lourds par les moyennes en masse et en nombre $M_{w}$ et $M_{n}$ :


\[
M_{mix}=1.304\times10^{-4}\left(M_{w}^{2.303}-M_{n}^{2.303}\right)+M_{n}.
\]


Le coefficient de couplage est $\alpha=1+7.378\times10^{-3}\rho_{r}^{1.847}M^{0.5173}$, avec $\rho_{r}$ la masse volumique réduite du méthane à l’état correspondant. La viscosité du méthane est la corrélation de Hanley, Haynes et McCarty, avec le terme de basse température de Pedersen et Fredenslund, et sa masse volumique est l’équation à 32 termes de McCarty. Le coefficient $1.304\times10^{-4}$ et l’exposant 2.303 sont les variables d’ajustement.

Pour les huiles, le modèle demande généralement moins d’ajustement que la corrélation de Lohrenz-Bray-Clark. Pour les huiles lourdes, l’état correspondant du méthane se situe sous son point de congélation, et le résultat est alors une extrapolation.

