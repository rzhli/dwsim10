# Solveur simultané de schéma de procédé

#### Présentation {#présentation}

Le solveur séquentiel-modulaire fait converger un schéma de procédé un bloc à la fois: chaque recyclage itère sur son propre courant de coupure (par substitution successive, accélération de Wegstein ou de Broyden), et chaque ajustement exécute sa propre boucle, imbriquée dans les boucles de recyclage qui l’entourent. Sur les schémas de procédé où plusieurs recyclages partagent des composés, ou où un ajustement agit sur une variable à l’intérieur d’un recyclage, les boucles imbriquées interagissent et peuvent exiger de nombreuses passes ou ne pas converger.

Le **Solveur simultané de schéma de procédé** (édition Patreon) fait converger tous les recyclages, recyclages d’énergie (*Energy Recycle*) et ajustements du schéma de procédé à la fois. Les opérations unitaires sont calculées exactement comme avant, par leurs propres modèles; seule l’itération externe change.

L’édition Patreon a aussi un **solveur orienté équations** (section [Solveur orienté équations](#sec:equation_oriented)), qui résout ensemble, comme un seul système, les équations des opérations unitaires elles-mêmes avec les recyclages et les ajustements. La section [Choix d’un solveur](#sec:choosing_solver) compare les trois.

#### Choix de la stratégie du solveur

La stratégie est une propriété du schéma de procédé et est enregistrée avec lui:







| **Interface** | **Emplacement** |
|:---|:---|
| Classique (Windows) | Bouton `Solver:` de la barre d’outils du schéma de procédé, à côté du bouton d’ajustement simultané |
| Multiplateforme | Menu `Solver > Solver Strategy` |



###### Séquentiel-modulaire

La valeur par défaut, et la stratégie avec laquelle s’ouvre tout fichier enregistré avec une version antérieure. Les recyclages et les ajustements sont convergés par leurs propres blocs.

###### Simultané

Chaque résolution en régime permanent du schéma de procédé est confiée au solveur simultané.

###### Auto

Le solveur simultané prend en charge le schéma de procédé lorsqu’il l’a déjà résolu une fois (il conserve la solution de la résolution précédente, voir ci-dessous) ou lorsqu’un ajustement agit à l’intérieur d’un recyclage, où le solveur séquentiel imbrique ses boucles; sinon, le solveur séquentiel s’exécute.

Sans abonnement Patreon, le journal l’indique et le solveur séquentiel s’exécute. Les simulations dynamiques sont toujours résolues de façon séquentielle, une passe par pas de temps.

#### Méthode

##### Inconnues et équations

Les inconnues $\mathbf{x}$ sont l’état de chaque courant de coupure (température, pression et débit massique de chaque composé), chaque flux d’énergie recyclé et chaque variable manipulée d’un ajustement. Un courant de coupure que DWSIM calcule à partir de sa pression et de son enthalpie prend son enthalpie massique à la place de la température: une température qui y serait écrite serait ignorée, et en diphasique elle ne fixe pas l’état. Ce sont les courants d’un seul composé, et tous les courants d’un paquet de propriétés qui traite ses mélanges comme un seul fluide (les mélanges incompressibles de CoolProp, dont une solution de bromure de lithium). La fonction $\mathbf{g}(\mathbf{x})$ est une passe séquentielle du schéma de procédé avec les blocs de recyclage et d’ajustement retirés: le solveur écrit $\mathbf{x}$ dans les courants de coupure et les variables manipulées, les opérations unitaires sont calculées dans l’ordre habituel, et la passe renvoie les courants de coupure recalculés et les variables contrôlées. Les résidus sont


<a id="eq:simultaneous_residuals"></a>

\[
\mathbf{r}(\mathbf{x}) =
\begin{bmatrix}
\mathbf{g}_{\mathrm{tear}}(\mathbf{x}) - \mathbf{x}_{\mathrm{tear}} \\
y_{\mathrm{adjust}}(\mathbf{x}) - y_{\mathrm{target}}
\end{bmatrix} = \mathbf{0}\tag{1}
\]


et un recyclage ou un ajustement compte comme convergé avec les tolérances réglées dans son propre bloc, selon les mêmes règles que celles que le bloc applique.

##### Itération de Newton

Le système est résolu par une méthode de Newton amortie,


<a id="eq:simultaneous_newton"></a>

\[
\mathbf{J}\,\Delta\mathbf{x} = -\mathbf{r}(\mathbf{x}_k), \qquad
\mathbf{x}_{k+1} = \mathbf{x}_k + \lambda\,\Delta\mathbf{x}\tag{2}
\]


avec une recherche linéaire à rebroussement sur $\lambda$, des limites sur la variation de chaque variable en une étape, et des débits maintenus non négatifs. La première matrice est l’opposée de la matrice identité pour les variables de coupure, si bien que la première étape est une simple étape de substitution successive, à laquelle s’ajoute une colonne par différences finies pour chaque ajustement. Des mises à jour de Broyden façonnent ensuite la matrice à partir des passes que l’itération effectue de toute façon. Une jacobienne complète par différences finies n’est construite que lorsque la recherche linéaire échoue avec la matrice mise à jour, ou lorsque la matrice est singulière, ce qui se produit quand la variable contrôlée d’un ajustement se trouve en amont de sa variable manipulée à travers un courant de coupure (les colonnes de l’opposée de l’identité ne contiennent aucune dérivée de cette variable). Ses colonnes sont évaluées en parallèle sur des copies du schéma de procédé conservées en mémoire; si une opération unitaire CAPE-OPEN se trouve dans la boucle, elles sont évaluées l’une après l’autre sur le schéma de procédé lui-même, parce que le composant ne répond qu’à un appel à la fois et qu’une copie de celui-ci échoue dès son premier calcul. Quand la jacobienne doit être reconstruite dans le même calcul, les colonnes qui déplacent des ensembles de résidus disjoints dans la première jacobienne sont perturbées ensemble, avec une passe par groupe.

##### Démarrage à chaud

La solution, ainsi que la jacobienne lorsqu’elle a été construite, sont enregistrées avec le schéma de procédé. Le calcul suivant, dans la même session ou après la réouverture du fichier, part de ces valeurs, et une petite modification d’une alimentation converge généralement en une ou deux itérations. Si le point courant ne peut pas être évalué (une opération unitaire échoue), le solveur essaie la solution enregistrée, puis les points situés à mi-chemin et au quart du chemin vers celle-ci.

##### Confirmation

Quand le calcul converge, le solveur relit les courants de coupure depuis le schéma de procédé et effectue une passe supplémentaire. Si le résultat ne se referme pas lors de cette passe (une opération unitaire qui conserve un état d’une passe à la suivante), le calcul est repris à partir de là, puis confié au solveur séquentiel s’il ne se referme toujours pas.

##### Quand le calcul ne converge pas

###### Redémarrage

Si un calcul qui a démarré avec la matrice de substitution s’arrête au niveau du plancher de bruit (voir ci-dessous), il repart du même point avec une jacobienne par différences finies. Les deux démarrages suivent des chemins différents, et le bruit d’une colonne peut arrêter l’un d’eux avant les tolérances sans arrêter l’autre. Si le redémarrage ne se referme pas non plus, le schéma de procédé revient à la première réponse.

###### Repli

Un calcul qui ne converge pas est confié au solveur séquentiel, et le journal l’indique.

###### Plancher de bruit

Les colonnes et les autres opérations unitaires qui itèrent en interne renvoient des résultats avec un petit bruit. Quand la recherche linéaire cesse de progresser, après la construction d’une jacobienne par différences finies, avec chaque erreur inférieure à dix fois sa tolérance, le solveur s’arrête au meilleur point, sans confier le schéma de procédé au solveur séquentiel, et le journal indique de combien de fois la tolérance a été dépassée; assouplissez les tolérances des recyclages ou des ajustements, ou resserrez les tolérances de convergence des colonnes. Si une matrice façonnée par des mises à jour de Broyden à partir du démarrage par substitution cesse de progresser, elle est d’abord remplacée par une jacobienne par différences finies.

###### Spécifications sans état stationnaire

Quand la jacobienne par différences finies est proche de la singularité (nombre de condition supérieur à $10^{8}$), les spécifications peuvent ne fixer aucun état stationnaire, ou en fixer plusieurs (une boucle fermée dont l’inventaire n’est fixé par rien). Le journal l’indique et nomme les variables de recyclage ou d’ajustement situées le long de la direction singulière, qui sont celles à vérifier.

#### Messages

Un calcul qui converge écrit dans le journal une ligne contenant le nombre d’itérations de Newton, les passes sur le schéma de procédé, les colonnes de jacobienne construites (le cas échéant), l’indication d’un démarrage à chaud ou non, et la durée. Si le calcul ne converge pas, un avertissement donne la raison et ce qu’il faut modifier.

#### Performance

Le nombre de passes dépend de l’intensité de l’interaction entre les recyclages. Avec des tolérances serrées (0.01 K, 0.1 Pa et $10^{-4}$ kg/s sur chaque recyclage):







| **Cas** | **Séquentiel** | **Simultanée** |
|:---|---:|---:|
| Problème de Cavett, débits de coupure divisés par deux et 10 K plus chauds | 25 passes | 11 passes |
| Production de biodiesel (ajustement dans un recyclage), alimentations $\times$ 1.2 | non convergé | 8 passes |



Sur 59 schémas de procédé issus des exemples et de la bibliothèque de cas, résolus tels qu’enregistrés et de nouveau après une modification des alimentations, les deux solveurs ont refermé chaque recyclage et chaque ajustement et ont concordé dans les limites des tolérances; la seule exception était un schéma de procédé proche de n’avoir aucun état stationnaire, pour lequel les deux se sont arrêtés à des points différents à l’intérieur de la tolérance. Pour les schémas de procédé comportant un seul recyclage faiblement couplé, le solveur séquentiel est aussi rapide.

#### Limites

- Les blocs Spec réglés pour s’exécuter après le schéma de procédé ne sont pas répétés dans chaque passe; les blocs Spec attachés à un objet le sont.

- Les recyclages et les ajustements marqués comme dynamiques uniquement restent en dehors du système en régime stationnaire, comme dans le solveur séquentiel.

- Si la variable manipulée d’un ajustement n’affecte pas sa variable contrôlée en régime stationnaire, le système devient singulier, et aucun des deux solveurs ne le referme.

- Une tolérance inférieure au bruit des opérations unitaires qui itèrent en interne n’est atteinte par aucun des deux solveurs.

- Avec une opération unitaire CAPE-OPEN (une colonne ChemSep) dans une boucle, la jacobienne est construite une colonne à la fois, et un calcul peut s’arrêter quelques fois au-dessus des tolérances, à la résolution de la convergence propre de la colonne.

#### Spécifications de conception, optimisation et réconciliation de données

Avec le solveur simultané, le schéma de procédé convergé est un modèle qui peut être résolu pour atteindre des cibles, optimisé et ajusté à des données d’usine (Patreon Edition). Les trois problèmes sont définis dans une seule fenêtre, **Spécifications de conception, optimisation et réconciliation**, ouverte depuis le menu `Flowsheet Analysis` dans l’interface classique et depuis le menu `Tools` dans l’interface multiplateforme. Chaque ligne de ses tableaux choisit un objet et l’une de ses propriétés dans des listes; les nombres sont saisis et affichés dans les unités du schéma de procédé. Le problème, avec les résultats de sa dernière exécution, est enregistré dans le fichier.

Les figures ci-dessous proviennent d’une installation de flash: deux alimentations d’hydrocarbures mélangées, refroidies et séparées en vapeur et en liquide.

##### Spécifications de conception



<a id="fig:simultaneous_specifications"></a>
![Spécifications de conception: la fraction molaire de méthane de la vapeur amenée à sa cible par la température de sortie du refroidisseur.](images/screens_simultaneous/editor_specifications.png)

*Figure 1: Spécifications de conception: la fraction molaire de méthane de la vapeur amenée à sa cible par la température de sortie du refroidisseur.*



Une spécification de conception demande qu’une propriété atteigne une cible; le solveur l’atteint en déplaçant les propriétés listées sous **Variables manipulées**, dans leurs bornes, en nombre égal à celui des spécifications (Figure [1](#fig:simultaneous_specifications)). Elle fait le travail d’un bloc Ajustement sans le bloc: chaque spécification ajoute l’équation


<a id="eq:simultaneous_specification"></a>

\[
y_{\mathrm{spec}}(\mathbf{x}) - y_{\mathrm{target}} = 0\tag{3}
\]


aux résidus de l’Équation [1](#eq:simultaneous_residuals), et chaque variable manipulée ajoute une inconnue, de sorte que les spécifications sont satisfaites ensemble, et ensemble avec les recyclages, au lieu d’une boucle à l’intérieur d’une autre. Elles sont appariées aux variables en tant qu’ensemble; une spécification n’est pas liée à une seule variable.

###### Cible et tolérance

La cible est exprimée dans les unités affichées. Si la tolérance est vide, elle vaut $10^{-6}$ de la cible, ou de 1 quand la cible est plus petite.

###### Quand elles sont satisfaites

À chaque calcul en régime stationnaire, lorsque la stratégie du solveur est Simultanée ou Auto (Auto choisit le solveur simultané dès qu’il y a des spécifications actives), et tant que la case **Satisfaire les spécifications à chaque calcul du solveur simultané** est cochée. La ligne sous la case indique si elles sont satisfaites, et pourquoi elles ne le sont pas dans le cas contraire. Un calcul avec des spécifications qui ne converge pas est signalé comme échoué: le solveur séquentiel ne connaît rien de ces spécifications, donc le schéma de procédé ne lui est pas confié. La raison habituelle est une cible hors d’atteinte dans les bornes des variables, et le message nomme la variable maintenue à sa borne. Si la case **Résoudre le schéma de procédé comme un seul système d’équations (orienté équations)** est cochée, les spécifications sont des équations du solveur orienté équations (Section [Solveur orienté équations](#sec:equation_oriented)).

##### Optimisation



<a id="fig:simultaneous_optimization"></a>
![Optimisation: le produit liquide, moins la moitié de l’alimentation lourde qui le produit, maximisé par le débit de l’alimentation lourde, avec une borne supérieure sur le liquide.](images/screens_simultaneous/editor_optimization.png)

*Figure 2: Optimisation: le produit liquide, moins la moitié de l’alimentation lourde qui le produit, maximisé par le débit de l’alimentation lourde, avec une borne supérieure sur le liquide.*



L’optimisation déplace les propriétés des alimentations et des unités, les **Variables**, dans leurs bornes, pour maximiser ou minimiser un objectif du schéma de procédé convergé, avec des bornes sur d’autres propriétés sous forme de **Contraintes**:


<a id="eq:simultaneous_optimization"></a>

\[
\max_{\mathbf{u}}\ \mathrm{or}\ \min_{\mathbf{u}}\ f\left(\mathbf{y}(\mathbf{u})\right)
\quad \mathrm{subject\ to} \quad
\mathbf{u}_{L} \le \mathbf{u} \le \mathbf{u}_{U}, \qquad
\mathbf{c}_{L} \le \mathbf{c}(\mathbf{u}) \le \mathbf{c}_{U}\tag{4}
\]


où $\mathbf{y}$ et $\mathbf{c}$ sont des propriétés du schéma de procédé résolu en $\mathbf{u}$, avec ses recyclages refermés et ses spécifications de conception satisfaites. Si les deux bornes d’une contrainte sont égales, elle devient une égalité.

###### Objectif

Chaque ligne des **Termes de l’objectif** est une propriété. Si la zone d’expression est vide, l’objectif est la somme des termes multipliés par leurs poids, un poids étant exprimé par unité affichée. Avec une expression, chaque terme y entre par son **Nom**, dans les unités de sa ligne (les unités dans lesquelles la propriété était affichée lors de son choix), et les poids ne sont pas utilisés: `50.0*L - 0.02*Q`, `(x - 0.95)^2`, `max(a, b)`. L’ expression est écrite dans le langage du bloc Spec. Deux de ses règles modifient un nombre sans erreur, et la ligne sous la zone les signale: un moins initial est prioritaire sur la puissance, donc `-x^2` vaut $(-x)^2$ (écrivez `0.0 - x^2`), et deux nombres entiers se divisent comme des entiers, donc `1/2` vaut 0 (écrivez `1.0/2.0`). La Figure [2](#fig:simultaneous_optimization) maximise `L - 0.5*F`, le produit liquide moins la moitié de l’alimentation lourde, les deux en kg/h.

###### Méthode

Programmation quadratique séquentielle avec région de confiance. À chaque point, le gradient de l’objectif et les contraintes linéarisées proviennent des sensibilités des opérations unitaires lorsqu’elles le permettent, et de différences finies sinon; un modèle quadratique, dont la courbure est construite par des mises à jour BFGS, est résolu par la méthode du point intérieur sans résoudre le schéma de procédé, puis le schéma de procédé est résolu une fois à l’étape qu’elle propose. Une étape qui n’améliore pas suffisamment l’objectif et les contraintes ensemble est refusée et la région de confiance se réduit.

###### Paramètres et résultats

**Nombre maximal d’itérations**; **Tolérance**, la variation relative de l’objectif en dessous de laquelle l’optimisation s’arrête; **Tolérance des contraintes**, la violation relative admise; et l’indication que les dérivées proviennent ou non des sensibilités. **Exécuter** lance l’optimisation et **Arrêter** la termine avant son itération suivante. La ligne sous les boutons donne les itérations, les calculs du schéma de procédé, la durée, l’objectif à la fin et au début, et la plus grande violation des contraintes; le journal liste chaque terme, variable et contrainte dans les unités du schéma de procédé. Le schéma de procédé est laissé au meilleur point trouvé. Un objectif élevé au carré, tel qu’un écart par rapport à une cible, satisfait la tolérance avec seulement sa racine carrée sur l’écart lui-même: resserrez la tolérance (à $10^{-10}$, par exemple) pour ramener l’écart à $10^{-5}$.

##### Réconciliation de données



<a id="fig:simultaneous_reconciliation"></a>
![Réconciliation de données: cinq débits massiques mesurés avec un écart type de 1 %, celui du liquide étant à 12 écarts types de la valeur attendue, réconciliés en déplaçant les deux débits d’alimentation.](images/screens_simultaneous/editor_reconciliation.png)

*Figure 3: Réconciliation de données: cinq débits massiques mesurés avec un écart type de 1 %, celui du liquide étant à 12 écarts types de la valeur attendue, réconciliés en déplaçant les deux débits d’alimentation.*



La réconciliation rapproche le schéma de procédé des mesures d’usine autant que leurs incertitudes le permettent. Elle déplace les **Entrées ajustées**, c’est-à-dire les alimentations et les paramètres d’unités qui ne sont pas connus exactement, dans leurs bornes, pour minimiser


<a id="eq:simultaneous_reconciliation"></a>

\[
\sum_{i} \left( \frac{m_i - y_i(\mathbf{u})}{\sigma_i} \right)^2\tag{5}
\]


où $m_i$ est une valeur mesurée, $\sigma_i$ l’écart type de son instrument et $y_i$ la même propriété du schéma de procédé convergé. Comme le schéma de procédé est le modèle, ses bilans de matière et d’énergie sont vérifiés en chaque point visité. Les **Contraintes** bornent d’autres propriétés au point réconcilié.

###### Mesures

Quand vous choisissez une propriété, la valeur mesurée est remplie avec celle du schéma de procédé, que vous remplacez par celle de l’usine; l’écart type, dans les unités affichées, doit être fourni. Après une exécution, le tableau montre la valeur réconciliée et le résidu normalisé de chaque mesure, et le tableau des entrées montre leurs valeurs réconciliées et leurs écarts types.

###### Méthode

**Auto** utilise Levenberg-Marquardt sans contraintes et la programmation quadratique séquentielle de Gauss-Newton avec contraintes; la méthode du point intérieur peut aussi être choisie. Les dérivées proviennent des sensibilités des opérations unitaires lorsqu’elles le permettent, et de différences finies sinon.

###### Tests

La redondance est le nombre de mesures moins le nombre d’entrées déplacées (une entrée qui se retrouve sur une borne compte comme fixée). S’il y a une redondance, le test global compare la somme pondérée des carrés au quantile du khi-deux au niveau de confiance: si elle le dépasse, les mesures ne concordent pas avec le modèle dans les limites de leurs écarts types. Le résidu normalisé d’une mesure est son ajustement divisé par son propre écart type; le plus grand résidu supérieur au quantile de la loi normale désigne la mesure suspecte, surlignée dans le tableau. Dans la Figure [3](#fig:simultaneous_reconciliation), la somme des carrés vaut 101.6 pour une valeur critique de 7.81, et le débit de liquide est désigné avec un résidu normalisé de 10.07 contre 1.96. Avec moins de mesures, une erreur grossière peut être impossible à localiser: si l’on ne mesure que les deux alimentations, la vapeur et le liquide, le liquide et l’alimentation lourde qui en produit la plus grande partie ressortent avec presque le même résidu.

###### Résultats

La ligne sous les boutons donne les itérations, les calculs du schéma de procédé, la méthode, la somme des carrés, la redondance, le test global et la mesure suspecte; le journal liste chaque mesure et chaque entrée dans les unités du schéma de procédé. Le schéma de procédé est laissé aux entrées réconciliées.

#### Solveur orienté équations {#sec:equation_oriented}

Le solveur orienté équations (Patreon Edition) résout l’ensemble du schéma de procédé comme un seul système d’équations. Ses inconnues sont la température, la pression et le débit molaire de chaque constituant de chaque courant de matière; chaque opération unitaire écrit les équations qui relient ses sorties à ses entrées, et une méthode de Newton amortie les résout toutes à la fois, sans passe des opérations unitaires à l’intérieur de l’itération. Il s’active avec **Résoudre le schéma de procédé comme un seul système d’équations (orienté équations)** dans l’onglet **Spécifications de conception** de la fenêtre ci-dessus (Figure [1](#fig:simultaneous_specifications)), et ce choix est enregistré dans le fichier. À partir de là, chaque calcul en régime stationnaire dont la stratégie du solveur est Simultanée ou Auto lui est d’abord confié; Auto le choisit dès que la case est cochée.

##### Équations

Chaque résidu est divisé par la tolérance de son type: $10^{-3}$ K pour une température, 1 Pa pour une pression, $10^{-7}$ du débit molaire du courant pour le débit d’un constituant et $10^{-4}$ kW par mol/s pour un bilan d’énergie. Le système est convergé quand


<a id="eq:eo_converged"></a>

\[
\max_i \frac{\left|r_i(\mathbf{x})\right|}{\varepsilon_i} \le 1\tag{6}
\]


L’équilibre de phases est un sous-modèle: le flash PT du paquet de propriétés, avec l’enthalpie et l’entropie de chaque phase. Les dérivées de la répartition des phases, de l’enthalpie et de l’entropie par rapport à la température, à la pression et aux moles proviennent du théorème des fonctions implicites appliqué à l’égalité des fugacités, de sorte que les opérations unitaires ci-dessous fournissent leur jacobienne analytiquement:







| **Opération unitaire** | **Modes avec leurs propres équations** |
|:---|:---|
| Mélangeur | sans entrée d’énergie: débits, pression selon sa règle, bilan d’énergie |
| Diviseur | rapports de division, ou débit molaire ou massique des premières sorties, la dernière recevant le reste |
| Réchauffeur, refroidisseur | température de sortie, variation de température, ou puissance (mise à l’échelle par le rendement, comme le fait l’unité) |
| Vanne | chute de pression ou pression de sortie (isenthalpique) |
| Pompe | augmentation de pression ou pression de sortie: le liquide reçoit $\Delta P/(\rho_L\,\eta)$ fois son débit massique |
| Compresseur | chemin adiabatique, avec augmentation de pression, pression de sortie ou rapport de pression: l’élévation d’enthalpie isentropique divisée par le rendement |
| Détendeur | chemin adiabatique, avec chute de pression, pression de sortie ou rapport de pression: le rendement multiplié par la chute d’enthalpie isentropique, la sortie isentropique étant donnée par le flash PS du paquet |
| Séparateur de constituants | chaque constituant ayant une spécification: les deux sorties à la température et à la pression de l’entrée, la sortie spécifiée avec le débit ou la part fixés de chaque constituant |
| Séparateur gaz-liquide | adiabatique ou à température fixée, à la pression de ses entrées, deux sorties |
| Échangeur de chaleur | température de sortie d’un côté, charge thermique, $U$ et $A$ avec $Q = U A F\,\Delta T_{\mathrm{lm}}$, ou fraction vapeur d’une sortie: sa température là où ses constituants, à sa pression, se vaporisent selon cette fraction (le point de bulle à 0, le point de rosée à 1) |
| Réacteur de conversion | réactions dans le mélange; adiabatique avec un groupe de réactions, isotherme ou à une température de sortie |
| Réacteur d’équilibre | réactions en phase vapeur ou liquide, avec l’activité, la fugacité, la fraction molaire ou la pression partielle comme base |
| Réacteur de Gibbs | réaction en phase vapeur, en phase liquide, ou dans les phases données par le flash |
| CSTR | une sortie; isotherme, adiabatique ou à une température de sortie; réactions cinétiques et catalytiques avec des expressions de vitesse |
| Colonne de distillation, absorbeur | le solveur propre de la colonne avec les dérivées des équations de Naphtali-Sandholm (ci-dessous) |



Les alimentations conservent leur état, et un bloc Recyclage rend sa sortie égale à son entrée.

###### Réacteurs d’équilibre et de Gibbs

Les deux écrivent les mêmes équations. Les moles globales $\mathbf{z}$ des deux sorties diffèrent de celles de l’entrée par une combinaison des colonnes d’une matrice stœchiométrique $\mathbf{S}$, et chaque colonne est à l’équilibre:


<a id="eq:eo_chemical_equilibrium"></a>

\[
\sum_i S_{ir} \ln b_i = \ln K_r\tag{7}
\]


Pour le Réacteur d’équilibre, les colonnes sont ses réactions, $K_r$ est la constante de la réaction à la température plus son écart à l’équilibre, et les bases $b_i$ sont celles du réacteur lui-même, prises à la composition globale. Pour le Réacteur de Gibbs, les colonnes sont une base des réactions que les éléments des constituants réactifs permettent, $\ln K_r = -\sum_i S_{ir}\,\Delta G_{f,i}/RT$, et $b_i$ est la fugacité divisée par 1 atm dans la phase réactive, de sorte que les équations sont vérifiées au minimum de l’énergie de Gibbs. Les sorties se répartissent selon le flash de $\mathbf{z}$, et un réacteur adiabatique porte la chaleur de réaction dans son bilan d’énergie.

###### CSTR

Les moles de la sortie sont celles de l’entrée plus ce que les réactions produisent dans le réacteur à l’état de la sortie, l’état stationnaire dont se rapproche l’avancement temporel propre du réacteur; les concentrations, le volume réactionnel et les facteurs de conversion sont calculés à partir du courant de sortie, comme le réacteur les calcule à partir de son contenu.

###### Colonnes

Une colonne de distillation ou un absorbeur (sans rendements basés sur les vitesses de transfert, sans spécifications secondaires, sans produit d’eau libre ni solveur externe) fournit ses produits à partir de ses alimentations avec son propre solveur, à chaud à partir de la dernière solution, et ses dérivées à partir du solveur de Naphtali-Sandholm démarré à cette solution: les dérivées des débits, des températures et des compositions de chaque étage par rapport aux moles et aux enthalpies des alimentations et aux deux spécifications, par le théorème des fonctions implicites appliqué aux équations MESH. Des différences finies coûteraient deux calculs de colonne par variable d’alimentation.

###### Blocs Spec

Un bloc Spec actif est une équation: sa propriété cible devient une inconnue, égale à l’expression du bloc en fonction de la source (X) et de la cible elle-même (Y) dans les unités du schéma de procédé, maintenue entre les limites du bloc quand il en a deux.

###### Boîtes noires

Une opération unitaire dans un autre mode, un réservoir, une colonne shortcut, un PFR (dont l’intégration le long de sa longueur lui est propre), une colonne que les dérivées ci-dessus ne couvrent pas (spécifications secondaires, rendements basés sur les vitesses de transfert, solveur externe) ou une opération unitaire CAPE-OPEN (un appel à la fois, comme l’exige une colonne ChemSep) entre par son propre calcul: ses entrées sont placées à leurs variables et soumises à un flash en ce point, l’unité est calculée, et ses résidus sont


<a id="eq:eo_blackbox"></a>

\[
\mathbf{r} = \mathbf{x}_{\mathrm{out}} - \mathbf{f}_{\mathrm{unit}}(\mathbf{x}_{\mathrm{in}})\tag{8}
\]


avec des dérivées par différences centrales de 0.1 %, unilatérales là où le solveur propre de l’unité échoue de l’autre côté (et aucune là où il échoue des deux côtés, comme le fait une colonne ChemSep pour un constituant absent d’une alimentation). Le bruit de convergence propre de l’unité rend ces unités plus lentes que celles qui ont des équations. Si le solveur d’une unité CAPE-OPEN s’arrête sur une boîte de message, l’unité est calculée une fois de plus; un second échec est une erreur. Les blocs de la jacobienne correspondant aux boîtes noires ne sont différenciés qu’à la première itération et mis à jour par la formule de Broyden à chaque étape suivante; ils sont différenciés de nouveau quand la recherche linéaire échoue ou raccourcit une étape effectuée avec eux, ou quand les itérations stagnent. À la première itération, le bloc d’une boîte noire qui sépare sans réagir (une colonne), lorsque ses différences prendraient plus de deux secondes et que ses alimentations contiennent six constituants ou plus, est estimé à la place: chaque sortie conserve sa répartition de chaque constituant, les températures des alimentations et les paramètres de l’unité sont différenciés, et le bloc est corrigé le long du flux de chaque alimentation. Cela représente quatre calculs de l’unité par alimentation.

###### Recyclages d’énergie

La puissance du courant d’énergie qu’un recyclage d’énergie écrit devient une inconnue, que l’unité en aval (un compresseur entraîné par un détendeur) lit par son propre calcul, et l’équation du recyclage la rend égale à la puissance que l’unité en amont écrit, par son propre calcul, dans le courant que le recyclage lit; un détendeur ayant ses propres équations écrit l’enthalpie que son fluide cède.

###### Ajustements et spécifications de conception

Chaque ajustement actif et chaque spécification de conception active ajoute une inconnue, la propriété qu’il manipule, et une équation, la propriété contrôlée à sa cible divisée par la tolérance (la tolérance propre de l’ajustement). La propriété manipulée est un nombre que les équations de l’unité lisent (une température de sortie, une chute de pression, un rapport de division, un débit d’alimentation) ou, pour une boîte noire, une propriété écrite dans l’unité avant son calcul.

###### Courants saturés

Un courant d’un seul constituant, ou d’un azéotrope, en deux phases ou à son point de bulle ou de rosée a sa température de saturation quelle que soit son enthalpie, de sorte que sa température, sa pression et ses débits n’indiquent pas son état. Un tel courant prend sa fraction vapeur $\beta$ comme une inconnue supplémentaire: c’est le cas de chaque courant d’un seul constituant en dessous de 95 % de sa pression critique, dans n’importe quelle phase, puisque la solution peut l’amener en deux phases, et d’un mélange dont les points de bulle et de rosée sont distants de 0.5 K au plus, avec une température comprise entre eux. $\beta$ est une inconnue, et sa température devient une équation de cette fraction: la température à laquelle ses constituants, à sa pression, se vaporisent selon $\beta$ (la température de saturation du constituant; pour un mélange, le flash PVF du paquet). Son enthalpie provient des phases de cet état. Une alimentation saturée conserve sa fraction vapeur à la place de sa température, un recyclage rend égales les deux fractions vapeur, la sortie saturée d’une boîte noire est appariée à la fraction vapeur que l’unité calcule, et une unité ayant ses propres équations à côté d’un courant saturé est traitée comme une boîte noire. $\beta$ est une fraction vapeur étendue: en dessous de 0, le courant est un liquide à 100 K par unité sous son point de bulle, au-dessus de 1, une vapeur à 100 K par unité au-dessus de son point de rosée, avec l’enthalpie de cette seule phase. L’équation de température est la même dans les trois régions et continue en 0 et en 1, de sorte qu’un courant saturé que la solution fait sortir des deux phases, ou y ramène, ne nécessite aucun changement de formulation.

###### Le solveur simultané prend le relais

Un schéma de procédé comportant un courant d’un paquet qui traite chaque courant comme un seul fluide (Steam Tables, CoolProp, eau de mer), une opération unitaire en dehors du tableau et de la liste des boîtes noires (une unité de script Python, par exemple), deux phases liquides dans un flash, ou une itération de Newton qui ne converge pas (ou qui stagne: cinq itérations qui ne divisent pas par deux la somme des carrés des résidus) est confié au solveur simultané, avec un message qui en donne la raison. Une boucle sans appoint de ce qu’elle perd (une boucle de glycol dont les seules pertes vont aux produits) n’a pas d’inventaire bien défini en régime stationnaire, et les étapes de Newton y stagnent.

###### Après le calcul

La solution est écrite dans les courants et une passe des opérations unitaires s’exécute sur elle, de sorte que chaque unité contient ses résultats. Le journal liste le plus grand résidu de chaque itération avec son équation, et la dernière ligne donne les itérations, les équations, les flashs, les calculs des boîtes noires et la durée.

###### Performance

Sur le problème de Cavett (quatre ballons de flash à des températures fixées, trois compresseurs, un mélangeur et trois recyclages), le solveur referme 360 équations en 3 itérations de Newton et 1.1 s, avec les recyclages refermés à $3\times10^{-10}$ kg/s; le solveur simultané par passes prend 14 s sur le même fichier. Sur des schémas de procédé avec des colonnes ChemSep (CAPE-OPEN), chacun résolu tel qu’enregistré:







| **Schéma de procédé** | **Équations** | **Séquentiel** | **Orienté équations** |
|:---|---:|---:|---:|
| Synthèse du méthanol (boucle de réacteur, une colonne) | 253 | 119 s | 4.9 s |
| Colonnes en série (trois colonnes) | 61 | 19.5 s | 13.2 s |
| Méthanol et chloroforme, distillation à pression alternée | 26 | 2.8 s | 6.6 s |
| Traitement du gaz naturel avec turbo-détente (trois colonnes) | 1576 | 5.8 s | 38 s |



Le solveur orienté équations l’emporte quand le solveur séquentiel a besoin de nombreuses passes autour de boucles en interaction, et il perd quand il passe son temps dans les solveurs propres des colonnes à l’intérieur des itérations de Newton alors que le solveur séquentiel converge en une ou deux passes.

###### Limites

- Une conversion que les réactifs ne peuvent pas soutenir n’est pas limitée comme la limite le solveur propre du Réacteur de conversion.

- La passe finale recalcule les unités, dont les flashs pression-enthalpie se referment à leur propre tolérance: une température de sortie peut différer de la solution orientée équations de quelques millièmes de kelvin.

- L’itération propre de l’Échangeur de chaleur sur $U$ et $A$ s’arrête quand la charge varie de moins de 0.1 %; le solveur orienté équations referme $Q = U A F\,\Delta T_{\mathrm{lm}}$, de sorte que les deux diffèrent de cette valeur.

- Le solveur propre du Réacteur d’équilibre s’arrête quand la somme des carrés de $\ln(\prod b_i^{\nu_i}/K)$ atteint $10^{-3}$, et la minimisation du Réacteur de Gibbs dans une marge similaire; l’Équation [7](#eq:eo_chemical_equilibrium) est refermée à $10^{-6}$, de sorte que leurs résultats diffèrent de cette valeur.

- Une boucle dont les spécifications laissent l’inventaire libre fait stagner les étapes de Newton: une boucle de glycol sans appoint, ou deux colonnes autour d’un recyclage qui fixent toutes deux leur débit de fond, de sorte que l’alimentation seule referme le bilan global.

- Les unités ayant leurs propres équations à côté d’un courant d’un seul constituant sont traitées comme des boîtes noires, de sorte que les schémas de procédé d’un fluide pur se résolvent plus lentement.

#### Choix d’un solveur {#sec:choosing_solver}







|  | **Séquentiel-modulaire** | **Simultanée** | **Orienté équations** |
|:---|:---|:---|:---|
| Inconnues | le courant de coupure de chaque recyclage, la variable de chaque ajustement, une à la fois | tous les courants de coupure et toutes les variables d’ajustement à la fois | T, P et les débits de chaque courant, et les variables d’ajustement |
| Opérations unitaires | leurs propres modèles, passe après passe | leurs propres modèles, une passe par évaluation | leurs équations, avec des dérivées analytiques; les autres par leurs propres modèles |
| Itération | substitution, Wegstein ou Broyden par recyclage; boucles d’ajustement imbriquées | Newton amorti sur les passes | Newton amorti sur toutes les équations |
| Dérivées | aucune | différences finies de passes, ou sensibilités des unités | analytiques (flash par le théorème des fonctions implicites), différences pour les boîtes noires |
| Recyclages refermés à | les tolérances des recyclages | les tolérances des recyclages | $10^{-7}$ du débit de chaque courant |
| Le plus adapté à | schémas de procédé faiblement couplés, un seul recyclage | recyclages en interaction, ajustements dans des recyclages, calculs répétés | schémas de procédé fortement couplés d’unités ayant des équations; spécifications de conception |
| Le moins adapté à | boucles en interaction, ajustements dans des recyclages | schémas de procédé dont les passes sont lentes (colonnes), puisqu’une jacobienne demande des passes | schémas de procédé dominés par des boîtes noires (colonnes CAPE-OPEN); boucles à inventaire libre |



Les trois donnent la même réponse dans les limites de leurs tolérances. Chacun se replie sur celui qui le précède: le solveur orienté équations sur le solveur simultané, et le solveur simultané sur le solveur séquentiel.

