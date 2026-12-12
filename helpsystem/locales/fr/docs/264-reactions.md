# Réactions

DWSIM prend en charge les réactions chimiques par l’intermédiaire du Gestionnaire de réactions chimiques (*Chemical Reactions Manager*). Trois types de réactions sont à la disposition de l’utilisateur :







Conversion, où vous devez indiquer la conversion (%) du réactif limitant en fonction de la température

Équilibre, où vous devez indiquer la constante d’équilibre (K) en fonction de la température, une valeur constante ou une valeur calculée à partir de l’énergie libre de Gibbs de réaction ( $\Delta G/R$ ). Les ordres de réaction des composants sont obtenus à partir des coefficients stœchiométriques.

Cinétique, où vous devez indiquer le facteur de fréquence (A) et l’énergie d’activation (E) de la réaction directe (éventuellement de la réaction inverse), y compris les ordres de réaction (direct et inverse) de chaque composant.



Pour chaque réaction chimique, il est nécessaire d’indiquer les coefficients stœchiométriques des composés et un composé de base, qui doit être un réactif. Ce composant de base sert de référence pour le calcul de la chaleur de réaction.

#### Réaction de conversion

Dans la réaction de conversion, on suppose que l’utilisateur dispose d’informations sur la conversion de l’un des réactifs en fonction de la température. En connaissant la conversion et les coefficients stœchiométriques, on peut calculer les quantités des autres composants de la réaction.

Considérons la réaction chimique suivante :



\[
aA+bB\rightarrow cC,
\]


\
où *a*, *b* et *c* sont les coefficients stœchiométriques des réactifs et du produit, respectivement. *A* est le réactif limitant et *B* est en excès. La quantité de chaque composant à la fin de la réaction peut alors être calculée à partir des relations stœchiométriques suivantes :



\[
\begin{eqnarray}
N_{A} & = & N_{A_{0}}-N_{A_{0}}X_{A}\\
N_{B} & = & N_{B_{0}}-\frac{b}{a}N_{A_{0}}X_{A}\\
N_{C} & = & N_{C_{0}}+\frac{c}{a}(N_{A_{0}}X_{A})
\end{eqnarray}
\]


\
où $N_{A,B,C}$ sont les quantités molaires des composants à la fin de la réaction, $N_{A_{0},B_{0},C_{0}}$ sont les quantités molaires des composants au début de la réaction et $X_{A}$ est la conversion du réactif de base *A*.

#### Réaction d’équilibre

Dans la réaction d’équilibre, la quantité de chaque composant à l’équilibre est reliée à la constante d’équilibre par la relation suivante :



\[
K=\underset{j=1}{\overset{n}{\prod}}(q_{j})^{\nu_{j}},
\]


\
où *K* est la constante d’équilibre, *q* est la base des composants (pression partielle en phase vapeur ou activité en phase liquide) $\nu$ est le coefficient stœchiométrique du composant *j* et *n* est le nombre de composants de la réaction.

La constante d’équilibre peut être obtenue de trois façons différentes. L’une consiste à la considérer comme une constante, une autre à la considérer comme une fonction de la température, et enfin à la calculer automatiquement à partir de l’énergie libre de Gibbs à la température de la réaction. Les deux premières méthodes demandent une saisie de l’utilisateur.

##### Méthode de résolution

Pour chaque réaction qui se produit en parallèle dans le système, on peut définir $\xi$ comme l’*avancement de la réaction*, de sorte que la quantité molaire de chaque composant à l’équilibre est obtenue par la relation suivante :



\[
N_{j}=N_{j_{0}}+\underset{i}{\sum}\nu_{ij}\xi_{i},
\]


\
où $\xi_{i}$ est la coordonnée de la réaction *i* et $\nu_{ij}$ est le coefficient stœchiométrique du composant *j* dans la réaction *i*. En définissant la fraction molaire du composant *i* comme $x_{j}=n_{j}/n_{t}$ , où $n_{t}$ est le nombre total de moles, y compris les inertes, on obtient l’expression suivante pour chaque réaction *i* :



\[
f_{i}(\xi)=\underset{i}{\sum}\ln(x_{i})-\ln(K_{i})=0,
\]


\
où le système d’équations F peut être facilement résolu par la méthode de Newton-Raphson .

#### Réaction cinétique

La réaction cinétique est définie par les paramètres de l’équation d’Arrhenius (facteur de fréquence et énergie d’activation), à la fois pour l’ordre direct et pour l’ordre inverse. Supposons que nous ayons la réaction cinétique suivante :



\[
aA+bB\rightarrow cC+dD
\]


\
La vitesse de réaction du composant *A* peut être définie par



\[
r_{A}=k[A][B]-k'[C][D]
\]


où



\[
\begin{eqnarray}
k & = & A\exp\left(-E/RT\right)\\
k' & = & A'\exp\left(-E'/RT\right)
\end{eqnarray}
\]


Les réactions cinétiques sont utilisées dans les réacteurs piston (PFR) et dans les réacteurs agités continus (CSTR). Dans ceux-ci, la relation entre la concentration molaire et la vitesse de réaction est donnée par



\[
F_{A}=F_{A_{0}}+\intop^{V}r_{A}dV,
\]


\
où $F_{A}$ est le débit molaire du composant *A* et *V* est le volume du réacteur.

