# Opérations logiques

#### Recyclage

Principe de fonctionnement

À chaque itération k, le bloc de recyclage lit les propriétés du courant d’entrée (provenant de l’aval) et les compare aux propriétés du courant de sortie (allant vers l’amont). Les erreurs de convergence sont définies comme :



\[
\varepsilon_{T}^{(k)}=T_{\mathrm{in}}^{(k)}-T_{\mathrm{out}}^{(k)}
\]




\[
\varepsilon_{P}^{(k)}=P_{\mathrm{in}}^{(k)}-P_{\mathrm{out}}^{(k)}
\]




\[
\varepsilon_{W}^{(k)}=\sum_{i=1}^{N_{c}}\left|\dot{m}_{i,\mathrm{in}}^{(k)}-\dot{m}_{i,\mathrm{out}}^{(k)}\right|
\]


où $T$ est la température, $P$ est la pression, $m_{i}$ est le débit massique du composant i et $N_{c}$ est le nombre de composants.

La convergence est atteinte lorsque toutes les erreurs passent simultanément sous leurs tolérances respectives :



\[
\left|\varepsilon_{T}^{(k)}\right|\leq\delta_{T}\quad\wedge\quad\left|\varepsilon_{P}^{(k)}\right|\leq\delta_{P}\quad\wedge\quad\left|\varepsilon_{W}^{(k)}\right|\leq\delta_{W}
\]


##### Lissage (mode non hérité)

Lorsque le mode hérité (*Legacy Mode*) est désactivé, le bloc de recyclage applique un facteur de lissage alpha pour amortir les oscillations :



\[
T_{\mathrm{out}}^{(k+1)}=\alpha\,T_{\mathrm{in}}^{(k)}+(1-\alpha)\,T_{\mathrm{in}}^{(k-1)}
\]




\[
P_{\mathrm{out}}^{(k+1)}=\alpha\,P_{\mathrm{in}}^{(k)}+(1-\alpha)\,P_{\mathrm{in}}^{(k-1)}
\]




\[
\dot{m}_{i,\mathrm{out}}^{(k+1)}=\alpha\,\dot{m}_{i,\mathrm{in}}^{(k)}+(1-\alpha)\,\dot{m}_{i,\mathrm{out}}^{(k)}
\]


où alpha appartient à (0, 1\] (valeur par défaut alpha = 1.0, équivalente à la substitution directe).

##### Paramètres

| **Paramètre**               | **Symbole**    | **Par défaut** | **Unité** |
|:----------------------------|:---------------|:---------------|:----------|
| Tolérance de température    | $\delta_{T}$ | 0.1            | K         |
| Tolérance de pression       | $\delta_{P}$ | 0.1            | Pa        |
| Tolérance de débit massique | $\delta_{W}$ | 0.01           | kg/s      |
| Nombre maximal d’itérations | $N_{\max}$   | 50             | –         |
| Facteur de lissage          | $\alpha$     | 1.0            | –         |

Paramètres du bloc de recyclage

| **Paramètre** | **Par défaut** | **Description** |
|:---|:---|:---|
| Fréquence d’accélération | 4 | Appliquer l’accélération toutes les $n$ itérations |
| Délai d’accélération | 2 | Itérations initiales avant le début de l’accélération |
| $q_{\max}$ | 0 | Borne supérieure du facteur $q$ de Wegstein |
| $q_{\min}$ | $-20$ | Borne inférieure du facteur $q$ de Wegstein |

Paramètres d’accélération de Wegstein

| **Propriété** | **Description** |
|:---|:---|
| Erreur de température | $\left|\varepsilon_{T}\right|$ à la convergence |
| Erreur de pression | $\left|\varepsilon_{P}\right|$ à la convergence |
| Erreur de débit massique | $\left|\varepsilon_{W}\right|$ à la convergence |
| Itérations effectuées | Nombre d’itérations pour converger |

Propriétés de sortie du bloc de recyclage

#### Recyclage d’énergie

##### Vue d’ensemble

Le bloc logique de recyclage d’énergie (*Energy Recycle*) est analogue au bloc de recyclage mais opère sur des courants d’énergie au lieu de courants de matière. Il est utilisé lorsqu’un courant d’énergie provenant d’une unité en aval doit alimenter une unité en amont.

##### Principe de fonctionnement

Le bloc compare le flux d’énergie des courants d’énergie d’entrée et de sortie. L’erreur de convergence est :



\[
\varepsilon_{E}^{(k)}=\dot{E}_{\mathrm{in}}^{(k)}-\dot{E}_{\mathrm{out}}^{(k-1)}
\]


La convergence est atteinte lorsque :



\[
\left|\varepsilon_{E}^{(k)}\right|\leq\delta_{E}
\]


##### Accélération de Wegstein

La méthode d’accélération de Wegstein est disponible et s’applique de la même façon que dans le cas du recyclage de matière, mais en opérant sur l’unique variable de flux d’énergie :



\[
s_{E}^{(k)}=\frac{\varepsilon_{E}^{(k)}-\varepsilon_{E}^{(k-1)}}{\dot{E}^{(k)}-\dot{E}^{(k-1)}}
\]




\[
q_{E}^{(k)}=\frac{s_{E}^{(k)}}{s_{E}^{(k)}-1}
\]




\[
\dot{E}_{\mathrm{out}}^{(k+1)}=\varepsilon_{E}^{(k)}\left(1-q_{E}^{(k)}\right)+\dot{E}^{(k)}\,q_{E}^{(k)}
\]


Les mêmes conditions de bornage sur $q_{E}$ et les mêmes paramètres de délai/fréquence s’appliquent que dans le bloc de recyclage de matière.

##### Paramètres

| **Paramètre**               | **Symbole**    | **Par défaut** | **Unité** |
|:----------------------------|:---------------|:---------------|:----------|
| Tolérance d’énergie         | $\delta_{E}$ | 0.1            | kW        |
| Nombre maximal d’itérations | $N_{\max}$   | 100            | –         |

Paramètres du bloc de recyclage d’énergie

#### Ajustement

##### Vue d’ensemble

Le bloc logique d’ajustement (*Adjust*) met en œuvre un régulateur à rétroaction qui manipule une variable d’un objet afin d’amener une variable contrôlée d’un autre objet à une consigne souhaitée. Il est conceptuellement équivalent à un régulateur à boucle unique et peut servir, par exemple, à ajuster la puissance d’un réchauffeur jusqu’à ce qu’un courant atteigne une température cible.

Définitions

Le bloc d’ajustement fait intervenir trois objets :

| **Rôle** | **Description** |
|:---|:---|
| Variable manipulée (MV) | La variable que le solveur modifie (p. ex. la puissance thermique) |
| Variable contrôlée (CV) | La variable amenée vers la cible (p. ex. la température de sortie) |
| Variable de référence (RV) | Facultative. Lorsqu’elle est référencée, la cible devient $\mathrm{RV}+\Delta$ |

Rôles des objets du bloc d’ajustement

##### Objectif

Le solveur cherche à satisfaire CV = consigne, où la consigne est définie comme :



\[
\mathrm{Set\;Point}=\begin{cases}
V_{\mathrm{adj}} & \text{if no reference object is used}\\
\mathrm{RV}+V_{\mathrm{adj}} & \text{if a reference object is used}
\end{cases}
\]


et $V_{a}dj$ est la valeur d’ajustement spécifiée par l’utilisateur.

Paramètres

| **Paramètre** | **Par défaut** | **Description** |
|:---|:---|:---|
| Valeur d’ajustement ($V_{\mathrm{adj}}$) | 1.0 | Valeur cible ou écart par rapport à la référence |
| Taille du pas | 0.1 | Pas de perturbation pour les dérivées numériques |
| Tolérance | 0.0001 | Tolérance de convergence pour $\left|\mathrm{CV}-\mathrm{Set\;Point}\right|$ |
| Nombre maximal d’itérations | 10 | Nombre maximal d’itérations du solveur |
| Valeur minimale | – | Borne inférieure facultative de la variable manipulée |
| Valeur maximale | – | Borne supérieure facultative de la variable manipulée |

Paramètres du bloc d’ajustement

##### Mode d’ajustement simultané

Lorsqu’il est activé, plusieurs blocs d’ajustement sont résolus simultanément comme un système d’équations et non séquentiellement. Cela est recommandé lorsque les variables manipulées de différents blocs d’ajustement interagissent entre elles (p. ex. deux régulateurs agissant sur la même opération unitaire).

#### Spécification (Spec)

##### Vue d’ensemble

Le bloc logique de spécification (Spec) établit une relation algébrique entre une variable source et une variable cible à l’aide d’une expression mathématique définie par l’utilisateur. Contrairement au bloc d’ajustement (qui itère), le bloc Spec calcule directement la valeur de la variable cible à partir de l’expression et la lui affecte. Un objet peut être la source ou la cible de plusieurs blocs Spec, par exemple un courant d’énergie qui alimente à la fois une estimation d’électricité et une estimation de chaleur récupérée ; chaque bloc s’exécute à son propre point de calcul.

##### Évaluation de l’expression

L’utilisateur définit une expression f(X, Y) où X est la valeur courante de la variable source (en lecture seule) et Y est la valeur courante de la variable cible (avant l’affectation). La variable cible est alors réglée à :



\[
Y_{\mathrm{new}}=f(X,Y)
\]


L’expression prend en charge toutes les fonctions mathématiques standard de System.Math, notamment Abs, Sqrt, Log, Log10, Exp, Sin, Cos, Tan, Pow, Min, Max, entre autres.

##### Exemples d’expressions {#exemples-dexpressions}

| **Expression** | **Signification** |
|:---|:---|
| `X` | La cible est égale directement à la source |
| `X ``*`` 1.05` | La cible est supérieure de 5% à la source |
| `X + 10` | La cible est la source plus 10 (en unités d’affichage) |
| `Sqrt(X ``*`` Y)` | La cible est la moyenne géométrique de la source et de la cible précédente |
| `Max(X, 300)` | La cible vaut au moins 300 |

Exemples d’expressions Spec

##### Limitation des valeurs

Des bornes minimale et maximale facultatives peuvent être spécifiées. Lorsque les bornes sont actives, la valeur affectée est limitée :



\[
Y_{\mathrm{new}}=\begin{cases}
Y_{\min} & \text{if }f(X,Y)<Y_{\min}\\
Y_{\max} & \text{if }f(X,Y)>Y_{\max}\\
f(X,Y) & \text{otherwise}
\end{cases}
\]


##### Paramètres

| **Paramètre** | **Description** |
|:---|:---|
| Objet source / propriété | L’objet et la propriété à lire comme $X$ |
| Objet cible / propriété | L’objet et la propriété à écrire comme $Y$ |
| Expression | Expression mathématique $f(X,Y)$ |
| Valeur minimale ($Y_{\min}$) | Borne inférieure facultative de la cible |
| Valeur maximale ($Y_{\max}$) | Borne supérieure facultative de la cible |

Paramètres du bloc Spec

#### Information Carrier

##### Vue d’ensemble

Le bloc logique Information Carrier transfère la valeur d’une propriété d’un objet source vers un maximum de trois objets cibles. Il sert à propager de l’information dans le schéma de procédé sans exiger de connexion physique par un courant, ce qui permet des flux de données non standard entre opérations unitaires.

##### Configuration

| **Paramètre** | **Description** |
|:---|:---|
| Objet source / propriété | L’objet et la propriété à lire |
| Objet cible 1 / propriété | Première cible : l’objet et la propriété à écrire |
| Objet cible 2 / propriété | Deuxième cible (facultative) |
| Objet cible 3 / propriété | Troisième cible (facultative) |

Configuration du bloc Information Carrier

##### Comportement

Le bloc Information Carrier lit la propriété spécifiée de l’objet source et l’écrit directement dans la propriété correspondante de chaque objet cible configuré. Aucune transformation mathématique n’est appliquée. Ce bloc prend en charge les modes de simulation en régime permanent et dynamique.

##### Récapitulatif

| **Bloc** | **Type de courant** | **Objectif** | **Prise en charge dynamique** |
|:---|:---|:---|:---|
| Recyclage | Matière | Faire converger les boucles de recyclage de matière | Oui |
| Recyclage d’énergie | Énergie | Faire converger les boucles de recyclage d’énergie | Oui |
| Ajustement | – | Régulation à rétroaction (MV $\to$ CV) | Non |
| Spec | – | Affectation algébrique de variable | Oui |
| Information Carrier | – | Propagation d’une propriété vers plusieurs cibles | Oui |

Récapitulatif des blocs logiques de DWSIM

