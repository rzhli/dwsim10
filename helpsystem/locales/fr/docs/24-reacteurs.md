# Réacteurs

Les modèles de réacteurs de DWSIM résolvent des systèmes de réactions chimiques couplés aux bilans de matière et d’énergie. Six types de réacteurs sont disponibles, chacun adapté à différentes classes de réactions et à différents besoins de modélisation :

- Réacteur continu parfaitement agité (CSTR)

- Réacteur piston (PFR)

- Réacteur à minimisation de l’énergie de Gibbs

- Réacteur d’équilibre

- Réacteur de conversion

- Bioréacteur

Pour exécuter la simulation d’un réacteur, l’utilisateur doit définir les réactions chimiques qui se produiront dans le réacteur. Cela se fait dans le **Gestionnaire de réactions** (*Reactions Manager*), accessible depuis le panneau **Paramètres de la simulation** (*Simulation Settings*) (Interface classique, *Classic UI*) ou depuis **Outils \> Gestionnaire de réactions** (*Tools \> Reaction Manager*) (Interface multiplateforme, *Cross-Platform UI*), qui correspond aussi à l’onglet **Réactions** (*Reactions*) de la fenêtre Paramètres de la simulation.

Les réactions peuvent être de type équilibre, conversion, cinétique ou catalytique hétérogène (*Heterogeneous Catalytic*). Une ou plusieurs réactions sont regroupées dans un ensemble de réactions (*Reaction Set*), qui est ensuite affecté à un bloc de réacteur. Un réacteur ne résout que les réactions contenues dans l’ensemble de réactions qui lui est affecté.

Les réactions d’équilibre sont caractérisées par une constante d’équilibre $K$ . La constante d’équilibre peut être obtenue à partir de l’énergie de Gibbs standard de réaction, d’une expression définie par l’utilisateur (p. ex. un polynôme en fonction de la température) ou d’une valeur numérique fixe. Les réactions d’équilibre sont utilisées dans les réacteurs d’équilibre et de Gibbs.

Les réactions de conversion sont définies par la conversion fractionnaire d’un réactif de base désigné. La conversion peut être une valeur fixe ou une fonction de la température du système. Les réactions de conversion sont utilisées exclusivement dans le réacteur de conversion.

Les réactions cinétiques sont définies par des expressions de vitesse (typiquement de type loi de puissance ou d’Arrhenius). Ces réactions sont prises en charge par les réacteurs CSTR et PFR.

Les réactions catalytiques hétérogènes dans DWSIM doivent obéir au mécanisme de Langmuir–Hinshelwood, dans lequel les composés réagissent à la surface d’un catalyseur solide. Dans ce modèle, les vitesses de réaction dépendent de la quantité de catalyseur (c.-à-d. mol/kg cat.s). Ces réactions sont prises en charge par les réacteurs PFR et CSTR.

#### Réacteurs cinétiques

DWSIM propose deux modèles de réacteurs cinétiques pour simuler des systèmes régis par des expressions de vitesse de réaction : le réacteur continu parfaitement agité (CSTR) et le réacteur piston (PFR). Tous deux prennent en charge les réactions cinétiques et catalytiques hétérogènes et peuvent fonctionner selon plusieurs modes thermiques.

##### Vue d’ensemble

###### Types de réactions pris en charge {#types-de-réactions-pris-en-charge-.unnumbered}

Les réacteurs CSTR et PFR prennent tous deux en charge les types de réactions suivants :

- Réactions cinétiques : définies par des constantes de vitesse directe et inverse et des dépendances de concentration en loi de puissance.

- Réactions catalytiques hétérogènes : définies par une expression de vitesse de Langmuir–Hinshelwood (forme numérateur/dénominateur) avec des vitesses proportionnelles à la masse de catalyseur.

- Cinétique par script : scripts IronPython définis par l’utilisateur qui renvoient la vitesse de réaction à partir des concentrations et de la température.

Les réactions d’équilibre et de conversion ne sont pas prises en charge par ces deux modèles de réacteurs ; elles sont traitées par les opérations unitaires réacteur d’équilibre, réacteur de Gibbs et réacteur de conversion.

###### Expressions de vitesse de réaction {#expressions-de-vitesse-de-réaction-.unnumbered}

###### Réactions cinétiques {#réactions-cinétiques-.unnumbered}

Pour une réaction cinétique de composant de base B, la vitesse volumique nette de réaction est



\[
r=k_{f}\prod_{i}\bigl(C_{i}\,\alpha_{i}\bigr)^{n_{f,i}}-k_{r}\prod_{i}\bigl(C_{i}\,\alpha_{i}\bigr)^{n_{r,i}}
\]


où $C_{i}$ est la concentration molaire du composant $i$ dans la phase réactionnelle (mol/m³), $alpha_{i}$ est un facteur de conversion d’unités (voir Base de concentration et facteurs de conversion), $n_{f,i}$ et $n_{r,i}$ sont les ordres cinétiques direct et inverse, et $k_{f}$ , $k_{r}$ sont les constantes de vitesse directe et inverse.







Forme d’Arrhenius Lorsque l’option d’Arrhenius est sélectionnée, la constante de vitesse est calculée comme





\[
k=A\exp\!\left(-\frac{E_{a}}{R\,T}\right)
\]


où $A$ est le facteur pré-exponentiel, $E_{a}$ l’énergie d’activation (J/mol), $R$ = 8.314 J/(mol·K) la constante universelle des gaz parfaits, et $T$ la température de réaction (K).







Expression définie par l’utilisateur Il est également possible de donner $k_{f}$ ou $k_{r}$ sous la forme d’une expression analytique quelconque de la température $T$ , compilée et évaluée à l’exécution.

Limites de température Si $T<T_{min}$ ou $T>T_{max}$ (bornes spécifiées par l’utilisateur), les deux constantes de vitesse sont mises à zéro, ce qui désactive de fait la réaction en dehors de la plage valide.



###### Réactions catalytiques hétérogènes {#réactions-catalytiques-hétérogènes-.unnumbered}

Pour les réactions qui suivent le mécanisme de Langmuir–Hinshelwood, la vitesse est exprimée comme



\[
r=\frac{f_{\text{num}}(R_{1},R_{2},\ldots,P_{1},P_{2},\ldots,T)}{f_{\text{den}}(R_{1},R_{2},\ldots,P_{1},P_{2},\ldots,T)}
\]


où $R_{j}$ et $P_{j}$ désignent respectivement les concentrations du j-ième réactif et du j-ième produit, et $T$ est la température. Le numérateur comme le dénominateur sont des expressions analytiques fournies par l’utilisateur. Les variables $R_{1}$ , $R_{2}$ , ... et $P_{1}$ , $P_{2}$ , ... sont attribuées dans l’ordre où les composants apparaissent dans la définition de la réaction.

###### Vitesses de production des composants {#vitesses-de-production-des-composants-.unnumbered}

Une fois que la vitesse de réaction de base r est déterminée et convertie en unités SI, la vitesse de production (ou de consommation) molaire de chaque composant i qui participe à la réaction j est



\[
R_{i,j}=\begin{cases}
\dfrac{\nu_{i}}{|\nu_{B}|}\;r_{j}\;V_{r} & \text{(kinetic reaction)}\\[10pt]
\dfrac{\nu_{i}}{|\nu_{B}|}\;r_{j}\;W_{\text{cat}} & \text{(heterogeneous catalytic)}
\end{cases}
\]


où $\nu_{i}$ est le coefficient stœchiométrique du composant $i$ (négatif pour les réactifs, positif pour les produits), $\nu_{B}$ est le coefficient stœchiométrique du composant de base, $V_{r}$ est le volume de la phase réactionnelle (m³) et $W_{cat}$ est la masse de catalyseur (kg).

###### Chaleur de réaction {#chaleur-de-réaction-.unnumbered}

La chaleur dégagée ou absorbée par chaque réaction est calculée comme



\[
\dot{Q}_{\text{rxn},j}=\Delta H_{\text{rxn},j}\;\dot{\xi}_{j}\times10^{-3}
\]


où $\Delta H_{rxn,j}$ est la chaleur de réaction fournie par l’utilisateur (kJ/kmol) et $\xi_{j}$ est l’avancement molaire de la réaction j (mol/s). Le facteur $10^{-3}$ permet de passer de la base kmol à la base mol.

###### Base de concentration et facteurs de conversion {#base-de-concentration-et-facteurs-de-conversion-.unnumbered}

En interne, les concentrations sont toujours stockées sous forme de concentrations molaires (mol/m³). L’utilisateur peut cependant définir les expressions de vitesse de réaction dans une autre base. Le facteur de conversion $\alpha_{i}$ appliqué au composant $i$ transforme la concentration molaire interne dans la base choisie par l’utilisateur, selon le tableau suivant.



<a id="tab:convfactors"></a>



| **Base** | **Vapeur** | **Liquide** | **Mélange** |
|:---|:---|:---|:---|
| Concentration molaire | $1$ | $1$ | $1$ |
| Fraction molaire | $\dfrac{ZRT}{P}$ | $\dfrac{\bar{M}}{1000\,\rho}$ | $\dfrac{\bar{M}}{1000\,\rho}$ |
| Concentration massique | $\dfrac{1000}{\bar{M}}$ | $\dfrac{1000}{\bar{M}}$ | $\dfrac{1000}{\bar{M}}$ |
| Fraction massique | $\dfrac{ZRT}{P}\,\dfrac{1000}{\bar{M}}$ | $\dfrac{1000\,\rho}{\bar{M}}$ | $\dfrac{1000\,\rho}{\bar{M}}$ |
| Activité | — | $\dfrac{\gamma_i \bar{M}}{1000\,\rho}$ | — |
| Fugacité | $\gamma_i Z R T$ | $\dfrac{\gamma_i \bar{M}\,P}{1000\,\rho}$ | $\dfrac{\gamma_i \bar{M}\,P}{1000\,\rho}$ |
| Pression partielle | $ZRT$ | — | — |

Tableau 1: Facteurs de conversion de concentration $\alpha_i$ pour différentes bases de réaction. $Z$ : facteur de compressibilité ; $\bar{M}$ : masse molaire moyenne de la phase (kg kmol$^{-1}$) ; $\rho$ : masse volumique de la phase (kg m$^{-3}$) ; $\gamma_i$ : coefficient d’activité/de fugacité du composant $i$ ; $P$ : pression (Pa).



###### Phases réactionnelles et volume réactionnel {#phases-réactionnelles-et-volume-réactionnel-.unnumbered}

Chaque réaction est affectée à une phase réactionnelle, qui détermine le volume dans lequel la réaction a lieu et l’origine des concentrations des composants.



<a id="tab:rxn_phases"></a>



| **Phase** | **Volume réactionnel $V_r$** | **Origine de la concentration** |
|:---|:---|:---|
| Liquide | $\dfrac{Q_L}{Q_L + Q_S}\,V$ $\dfrac{Q_L}{Q}\,V$ | Molarité de la phase liquide |
| Vapeur | $V_h$ $\dfrac{Q_V}{Q}\,V$ | Molarité de la phase vapeur |
| Mélange | $V + V_h$ | $C_i = \dot{n}_i / Q$ |
| Solide | $\dfrac{Q_S}{Q_L + Q_S}\,V$ $\dfrac{Q_S}{Q}\,V$ | $C_i = \dot{n}_{i,S} / Q_S$ |
| Vapeur–Solide | $\dfrac{Q_S}{Q_L + Q_S}\,V$ $\dfrac{Q_S}{Q}\,V$ | $C_i = (\dot{n}_{i,V} + \dot{n}_{i,S}) / (Q_V + Q_S)$ |
| Liquide–Solide | $V$ | $C_i = (\dot{n}_{i,L} + \dot{n}_{i,S}) / (Q_L + Q_S)$ |

Tableau 2: Volume réactionnel $V_r$ et origine de la concentration pour chaque phase réactionnelle. $V$ : volume de liquide du réacteur ; $V_h$ : volume de l’espace de tête ; $Q_L, Q_V, Q_S, Q$ : débits volumiques du liquide, de la vapeur, du solide et du mélange total.



En mode à sortie unique, le volume réactionnel est la part fractionnaire du volume total du réacteur $V$ (avec le débit total $Q$ comme dénominateur). En mode à deux sorties, le volume de liquide $V$ est réparti entre le liquide et le solide selon leurs fractions de débit, et la réaction en phase vapeur a lieu dans l’espace de tête $V_{h}$ .

##### Réacteur continu parfaitement agité (CSTR)

Le CSTR modélise un réacteur idéalement mélangé, dans lequel la composition et la température à l’intérieur de la cuve sont uniformes et égales aux conditions de sortie. Dans DWSIM, la solution en régime permanent est obtenue par un algorithme pseudo-transitoire qui intègre le bilan molaire instationnaire dans le temps jusqu’à ce que le régime permanent soit atteint.

###### Paramètres d’entrée {#paramètres-dentrée-11-.unnumbered}



<a id="tab:cstr_params"></a>



<table>
<caption>Tableau 3: Paramètres d’entrée du CSTR.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Paramètre</strong></th>
<th style="text-align: left;"><strong>Symbole</strong></th>
<th style="text-align: left;"><strong>Unité</strong></th>
<th style="text-align: left;"><strong>Description</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Volume du réacteur</td>
<td style="text-align: left;"><span class="math inline">\(V\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Volume réactionnel actif liquide/solide</td>
</tr>
<tr>
<td style="text-align: left;">Espace de tête</td>
<td style="text-align: left;"><span class="math inline">\(V_h\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Volume de la phase vapeur (au-dessus du niveau de liquide)</td>
</tr>
<tr>
<td style="text-align: left;">Quantité de catalyseur</td>
<td style="text-align: left;"><span class="math inline">\(W_{\text{cat}}\)</span></td>
<td style="text-align: left;">kg</td>
<td style="text-align: left;">Masse de catalyseur pour les réactions catalytiques hétérogènes</td>
</tr>
<tr>
<td style="text-align: left;">Perte de charge</td>
<td style="text-align: left;"><span class="math inline">\(\Delta P\)</span></td>
<td style="text-align: left;">Pa</td>
<td style="text-align: left;">Perte de charge spécifiée dans le réacteur</td>
</tr>
<tr>
<td style="text-align: left;">Température de sortie</td>
<td style="text-align: left;"><span class="math inline">\(T_{\text{out}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Température de sortie spécifiée (mode température de sortie uniquement)</td>
</tr>
<tr>
<td style="text-align: left;">Tolérance de convergence</td>
<td style="text-align: left;"><span class="math inline">\(\varepsilon\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Critère de convergence de la composition (par défaut <span class="math inline">\(10^{-5}\)</span>)</td>
</tr>
<tr>
<td style="text-align: left;">Nombre max. d’itérations</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Nombre maximal d’itérations de convergence (par défaut 1000)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Mode échange thermique uniquement (voir la Section <a href="#eq:cstr_hx" data-reference-type="ref" data-reference="eq:cstr_hx">[eq:cstr_hx]</a>)</em></td>
</tr>
<tr>
<td style="text-align: left;">CTC global</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coefficient de transfert de chaleur global (par défaut 500)</td>
</tr>
<tr>
<td style="text-align: left;">Surface d’échange thermique</td>
<td style="text-align: left;"><span class="math inline">\(A\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span></td>
<td style="text-align: left;">Surface d’échange thermique spécifiée par l’utilisateur</td>
</tr>
<tr>
<td style="text-align: left;">Température d’entrée du fluide de refroidissement</td>
<td style="text-align: left;"><span class="math inline">\(T_{c,\text{in}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Température d’entrée du fluide de refroidissement</td>
</tr>
<tr>
<td style="text-align: left;">Débit massique du fluide de refroidissement</td>
<td style="text-align: left;"><span class="math inline">\(\dot{m}_c\)</span></td>
<td style="text-align: left;">kg s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Débit massique du fluide de refroidissement (modes à <span class="math inline">\(T_c\)</span> variable)</td>
</tr>
<tr>
<td style="text-align: left;">Capacité calorifique du fluide de refroidissement</td>
<td style="text-align: left;"><span class="math inline">\(c_{p,c}\)</span></td>
<td style="text-align: left;">J kg<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Capacité calorifique du fluide de refroidissement (par défaut 4180, eau)</td>
</tr>
<tr>
<td style="text-align: left;">Sens d’écoulement du fluide de refroidissement</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Température constante, co-courant ou contre-courant</td>
</tr>
<tr>
<td style="text-align: left;">Mode de calcul de la surface</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Automatique à partir de la géométrie (<span class="math inline">\(A=4V/D\)</span>) ou spécifiée par l’utilisateur</td>
</tr>
<tr>
<td style="text-align: left;">Utiliser un courant d’utilité</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Lire les propriétés du fluide de refroidissement dans le courant de matière d’utilité connecté</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Résistance thermique de la paroi (facultative)</em></td>
</tr>
<tr>
<td style="text-align: left;">Utiliser les propriétés de la paroi</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Activer le calcul de la résistance de la paroi pour <span class="math inline">\(U\)</span></td>
</tr>
<tr>
<td style="text-align: left;">Matériau de la paroi</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Acier, acier au carbone, fonte, acier inoxydable, PVC ou cuivre</td>
</tr>
<tr>
<td style="text-align: left;">Épaisseur de la paroi</td>
<td style="text-align: left;"><span class="math inline">\(\delta_w\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Épaisseur de la paroi du réacteur (par défaut 0.005)</td>
</tr>
<tr>
<td style="text-align: left;">Coeff. d’échange interne</td>
<td style="text-align: left;"><span class="math inline">\(h_i\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coefficient de transfert de chaleur côté procédé (utilisateur ou automatique)</td>
</tr>
<tr>
<td style="text-align: left;">Coeff. d’échange externe</td>
<td style="text-align: left;"><span class="math inline">\(h_o\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coefficient de transfert de chaleur côté fluide de refroidissement (utilisateur ou automatique)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Calcul automatique du CTC (facultatif, nécessite les propriétés de la paroi)</em></td>
</tr>
<tr>
<td style="text-align: left;">Diamètre de l’agitateur</td>
<td style="text-align: left;"><span class="math inline">\(d_{imp}\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diamètre de l’agitateur pour le <span class="math inline">\(h_i\)</span> en cuve agitée (par défaut 0.05)</td>
</tr>
<tr>
<td style="text-align: left;">Vitesse de l’agitateur</td>
<td style="text-align: left;"><span class="math inline">\(N\)</span></td>
<td style="text-align: left;">tr/min</td>
<td style="text-align: left;">Vitesse de rotation de l’agitateur (par défaut 100)</td>
</tr>
<tr>
<td style="text-align: left;">Type d’agitateur</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Choix du type d’agitateur (à pales plates, Rushton, à pales inclinées, hélice, ancre, ruban hélicoïdal) ; détermine automatiquement la constante de Nusselt <span class="math inline">\(C\)</span></td>
</tr>
<tr>
<td style="text-align: left;">Diamètre de la double enveloppe</td>
<td style="text-align: left;"><span class="math inline">\(D_j\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diamètre extérieur de la double enveloppe annulaire (par défaut 0.15)</td>
</tr>
<tr>
<td style="text-align: left;">Masse volumique du fluide de refroidissement</td>
<td style="text-align: left;"><span class="math inline">\(\rho_c\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Masse volumique du fluide de refroidissement (par défaut 998, ou issue du courant d’utilité)</td>
</tr>
<tr>
<td style="text-align: left;">Viscosité du fluide de refroidissement</td>
<td style="text-align: left;"><span class="math inline">\(\mu_c\)</span></td>
<td style="text-align: left;">Pa s</td>
<td style="text-align: left;">Viscosité dynamique du fluide de refroidissement (par défaut 0.001, ou issue du courant d’utilité)</td>
</tr>
<tr>
<td style="text-align: left;">Conductivité thermique du fluide de refroidissement</td>
<td style="text-align: left;"><span class="math inline">\(k_c\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Conductivité thermique du fluide de refroidissement (par défaut 0.6, ou issue du courant d’utilité)</td>
</tr>
</tbody>
</table>



###### Équations de bilan {#équations-de-bilan-.unnumbered}

En régime permanent, le bilan molaire de chaque composant i dans le réacteur est



<a id="eq:cstr_balance"></a>

\[
\dot{n}_{i,\text{out}}=\dot{n}_{i,\text{in}}+\sum_{j}R_{i,j}\tag{1}
\]


où $n_{i,in}$ et $n_{i,out}$ sont les débits molaires d’entrée et de sortie et $R_{i,j}$ est la vitesse de production du composant $i$ dans la réaction $j$ , donnée par l’expression de vitesse de la réaction sur le volume réactionnel.

###### Temps de séjour {#temps-de-séjour-.unnumbered}

Les temps de séjour du liquide et de la vapeur sont définis comme



<a id="eq:cstr_restime"></a>

\[
\tau_{L}=\frac{V}{Q_{L}+Q_{S}},\qquad\tau_{V}=\frac{V_{h}}{Q_{V}}\tag{2}
\]


En mode à sortie unique (sans sortie vapeur séparée), $tau_{L}=tau_{V}=V/Q$ .

###### Modes de fonctionnement et bilan d’énergie {#modes-de-fonctionnement-et-bilan-dénergie-.unnumbered}

###### Mode isotherme {#mode-isotherme-.unnumbered}

La température du réacteur est maintenue constante à la température d’entrée $T_{0}$ . La puissance thermique requise est



<a id="eq:cstr_iso"></a>

\[
\dot{Q}=\sum_{i}\Delta H_{f,i}^{\circ}\,M_{i}\,\frac{\dot{n}_{i,\text{out}}-\dot{n}_{i,\text{in}}}{1000}+\dot{H}_{\text{out}}-\dot{H}_{\text{in}}\tag{3}
\]


où <span class="roman">$\Delta H_{f,i}^{\circ}$</span> est l’enthalpie standard de formation à 25 °C (kJ/kmol), $M_{i}$ la masse molaire (kg/kmol), et <span class="roman">$\mathring{H}$</span> désigne le flux d’enthalpie (kW).

###### Mode adiabatique {#mode-adiabatique-.unnumbered}

Aucune chaleur n’est échangée avec l’environnement (Q = 0). La température de sortie est déterminée par un flash enthalpie–pression. À chaque itération de la boucle de convergence, l’enthalpie du produit est calculée à partir de



<a id="eq:cstr_adiabatic"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\dot{Q}_{\text{rxn}}\tag{4}
\]


où $\dot{Q}_{\text{rxn}}=\sum_{j}\dot{Q}_{\text{rxn},j}$ est la chaleur totale dégagée par les réactions. Un flash pression–enthalpie est ensuite effectué pour obtenir la nouvelle température.

###### Mode température de sortie {#mode-température-de-sortie-.unnumbered}

La température de sortie $T_{out}$ est spécifiée par l’utilisateur. La puissance thermique est calculée à partir de l’Éq.  [3](#eq:cstr_iso) , l’enthalpie de sortie étant évaluée à $T_{out}$ .

###### Mode échange thermique {#mode-échange-thermique-.unnumbered}

Dans ce mode, le réacteur échange de la chaleur avec un fluide d’utilité (double enveloppe ou échangeur de chaleur externe). Le flux de chaleur échangé est calculé à partir de la loi de refroidissement de Newton :



<a id="eq:cstr_hx"></a>

\[
\dot{Q}=U\,A\,(T_{c}-T)\tag{5}
\]


où $U$ est le coefficient de transfert de chaleur global (W/m $^{2}$ /K), $A$ est la surface d’échange thermique (m $^{2}$ ), $T_{c}$ est la température effective du fluide de refroidissement et $T$ est la température du réacteur (égale à la température de sortie, car le CSTR est parfaitement mélangé). L’enthalpie du produit à chaque itération devient



<a id="eq:cstr_hx_balance"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\dot{Q}_{\text{rxn}}+\frac{\dot{Q}}{1000}\tag{6}
\]


Trois configurations d’écoulement du fluide de refroidissement sont prises en charge :

- **Température constante** (*Constant Temperature*) : la température du fluide de refroidissement est fixée à $T_{c,in}$ (p. ex. fluide d’utilité en ébullition/condensation ou débit de fluide de refroidissement très élevé).

- **Co-courant** ou **contre-courant** : la température du fluide de refroidissement évolue à mesure qu’il absorbe ou libère de la chaleur. Comme le CSTR est parfaitement mélangé (température uniforme côté procédé), les configurations à co-courant et à contre-courant donnent le même résultat. La température effective du fluide de refroidissement est la moyenne arithmétique :



<a id="eq:cstr_Tc_eff"></a>

\[
T_{c,\text{eff}}=\frac{T_{c,\text{in}}+T_{c,\text{out}}}{2},\qquad T_{c,\text{out}}=T_{c,\text{in}}+\frac{\dot{Q}}{\dot{m}_{c}\,c_{p,c}}\tag{7}
\]


où $\dot{m}_{c}$ est le débit massique du fluide de refroidissement (kg/s) et $c_{p,c}$ est la capacité calorifique du fluide de refroidissement (J/kg/K). La température de sortie du fluide de refroidissement $T_{c,out}$ est calculée par itération, en même temps que la température du réacteur.

Les propriétés du fluide de refroidissement peuvent être spécifiées comme de simples paramètres (température d’entrée, débit massique, capacité calorifique) ou lues dans un courant de matière d’utilité connecté. Lorsqu’un courant d’utilité est utilisé, les propriétés de phase du courant déterminent $c_{p,c}$ et $\dot{m}_{c}$ , et le courant d’utilité de sortie est mis à jour avec la température de sortie calculée du fluide de refroidissement.

Lorsque le mode de calcul de la surface est réglé sur **Auto à partir de la géométrie**, la surface d’échange thermique est calculée à partir de la surface latérale de la cuve cylindrique :



<a id="eq:cstr_hx_area"></a>

\[
A=\pi\,D\,H=\frac{4\,V}{D}\tag{8}
\]


où $D$ est le diamètre du réacteur et $V$ est le volume du réacteur. La surface peut aussi être spécifiée directement par l’utilisateur.

###### Résistance thermique de la paroi {#résistance-thermique-de-la-paroi-.unnumbered}

Lorsque l’option **Utiliser les propriétés de la paroi** (*Use Wall Properties*) est activée, le coefficient de transfert de chaleur global $U$ est calculé à partir des résistances individuelles du film interne, de la paroi du réacteur et du film externe :



<a id="eq:cstr_wall_resistance"></a>

\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{\delta_{w}}{k_{w}}+\frac{1}{h_{o}}\tag{9}
\]


où $h_{i}$ est le coefficient de transfert de chaleur côté procédé (interne), $h_{o}$ est le coefficient de transfert de chaleur côté fluide de refroidissement (externe), $\delta_{w}$ est l’épaisseur de la paroi et $k_{w}$ est la conductivité thermique de la paroi. La conductivité thermique de la paroi dépend de la température et est déterminée à partir du matériau de paroi sélectionné (avec les mêmes corrélations que l’opération unitaire conduite). Les matériaux pris en charge sont l’acier, l’acier au carbone, la fonte, l’acier inoxydable, le PVC et le cuivre commercial.

###### Calcul automatique du CTC {#calcul-automatique-du-ctc-.unnumbered}

Lorsque les propriétés de la paroi sont activées, DWSIM peut, en option, calculer automatiquement les coefficients de transfert de chaleur interne et externe à partir des propriétés du procédé et du fluide de refroidissement.

**Coeff. d’échange interne (côté procédé)** (*Internal HTC*). Une corrélation de Nusselt pour cuve agitée est utilisée :



<a id="eq:cstr_stirred_htc"></a>

\[
\text{Nu}=C\,\text{Re}_{imp}^{2/3}\,\text{Pr}^{1/3},\qquad h_{i}=\frac{\text{Nu}\,k}{D}\tag{10}
\]


où le nombre de Reynolds de l’agitateur est $\text{Re}_{imp}=\rho\,N\,d_{imp}^{2}/\mu$ , $N$ est la vitesse de l’agitateur (tr/s), $d_{imp}$ est le diamètre de l’agitateur, $C$ est la constante de Nusselt propre à l’agitateur (déterminée automatiquement à partir du type d’agitateur sélectionné), et $\rho$ , $\mu$ , $k$ , $D$ sont respectivement la masse volumique, la viscosité et la conductivité thermique du fluide de procédé, et le diamètre du réacteur.

**Coeff. d’échange externe (côté fluide de refroidissement)** (*External HTC*). Une corrélation de Dittus–Boelter pour double enveloppe annulaire est utilisée :



<a id="eq:cstr_jacket_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{0.4},\qquad h_{o}=\frac{\text{Nu}\,k_{c}}{D_{h}}\tag{11}
\]


où $D_{h}=D_{j}-D_{o}$ est le diamètre hydraulique de la double enveloppe annulaire, $D_{j}$ est le diamètre de la double enveloppe, $D_{o}=D+2\delta_{w}$ est le diamètre extérieur de la paroi, et le nombre de Reynolds est calculé à partir du débit, de la masse volumique et de la viscosité du fluide de refroidissement dans la section annulaire $A_{ann}=\tfrac{\pi}{4}(D_{j}^{2}-D_{o}^{2})$ . Les propriétés du fluide de refroidissement (masse volumique, viscosité, conductivité thermique, capacité calorifique) peuvent être spécifiées manuellement ou lues dans un courant d’utilité connecté.

###### Algorithme de résolution {#algorithme-de-résolution-1-.unnumbered}

Comme la composition de sortie dépend des vitesses de réaction, qui dépendent elles-mêmes de la composition de sortie (par l’hypothèse de mélange parfait), le bilan en régime permanent (Éq.  [1](#eq:cstr_balance) ) est résolu par itération avec une approche pseudo-transitoire. L’algorithme suit l’inventaire molaire $N_{i}$ (mol) de chaque composant à l’intérieur du réacteur et avance par pas de temps discrets jusqu’à ce que la composition atteigne le régime permanent.







Étape 1 : Initialisation L’inventaire du réacteur est initialisé à partir du courant d’entrée et du temps de séjour :





<a id="eq:cstr_init"></a>

\[
N_{i}^{(0)}=\dot{n}_{i,\text{in}}\;\tau\tag{12}
\]


Le pas de temps initial est $\Delta t=0.2\,\tau_{L}$ , avec une valeur de repli de 1 s lorsque $\tau_{L}=0$ .







Étape 2 : Bilan molaire À chaque itération $k$ , les vitesses de réaction $R_{i}$ sont évaluées à la composition et à la température courantes. Le résidu du bilan molaire (mol/s) est





<a id="eq:cstr_residual"></a>

\[
b_{i}=\dot{n}_{i,\text{in}}+R_{i}-\dot{n}_{i,\text{out}}\tag{13}
\]








Étape 3 : Pas de temps adaptatif. Le pas de temps est réinitialisé à $\Delta t=0.2\,\tau_{L}$ au début de chaque itération, puis limité afin qu’aucun composant ne soit consommé à plus de 80 % :





<a id="eq:cstr_dt_limit"></a>

\[
\Delta t\leq\min_{i}\left\{ \frac{0.8\,N_{i}^{(k)}}{|b_{i}|}\;\bigg|\;b_{i}<0,\;N_{i}^{(k)}>0\right\}\tag{14}
\]


La réinitialisation du pas de temps à chaque itération (plutôt que sa seule réduction) permet d’utiliser de grands pas lorsque les réactions sont lentes et de petits pas lorsqu’elles sont rapides.







Étape 4 : Mise à jour de l’inventaire L’inventaire est mis à jour et ramené à des valeurs non négatives :





<a id="eq:cstr_update"></a>

\[
N_{i}^{(k+1)}=\max\!\left(0,\;N_{i}^{(k)}+b_{i}\,\Delta t\right)\tag{15}
\]


Les fractions molaires mises à jour $y_{i}=N_{i}^{(k+1)}/\sum N_{j}^{(k+1)}$ sont converties en fractions massiques, et les débits molaires de sortie sont recalculés.







Étape 5 : Amortissement des oscillations Si l’erreur de composition $E^{(k)}$ augmente par rapport à l’itération précédente $E^{(k-1)}$ , la solution est amortie par mélange avec la composition précédente :





<a id="eq:cstr_damping"></a>

\[
y_{i}^{(k+1)}\leftarrow(1-\lambda)\,y_{i}^{(k+1)}+\lambda\,y_{i}^{(k)},\qquad\lambda=\max\!\left(0.3,\;0.5^{n_{\text{osc}}}\right)\tag{16}
\]


où $n_{osc}$ est le nombre d’itérations oscillantes consécutives. Cela empêche l’algorithme d’osciller indéfiniment entre deux états.







Étape 6 : Calcul flash Les propriétés du courant sont mises à jour. Pour les modes isotherme et température de sortie, un flash température–pression est effectué. Pour les modes adiabatique et échange thermique, un flash pression–enthalpie détermine la nouvelle température. Afin de réduire le temps de calcul, les calculs flash sont ignorés à certaines itérations lorsque le calcul est loin de la convergence dans les modes non adiabatiques (le flash est toujours effectué dans les modes adiabatique et échange thermique, car la température est une variable couplée).

Étape 7 : Vérification de la convergence L’erreur de composition est





<a id="eq:cstr_comperr"></a>

\[
E^{(k)}=\sum_{i}\left|y_{i}^{(k+1)}-y_{i}^{(k)}\right|\tag{17}
\]


La boucle s’arrête lorsque $E^{(k)}<\epsilon$ . Dans les modes adiabatique et échange thermique, une vérification supplémentaire est appliquée à la variation relative de température :



<a id="eq:cstr_temperr"></a>

\[
\frac{\left|T^{(k+1)}-T^{(k)}\right|}{T^{(k)}}<\varepsilon\tag{18}
\]


Les deux conditions doivent être satisfaites simultanément pour que l’algorithme converge dans les modes adiabatique et échange thermique.

###### Conversions des composants {#conversions-des-composants-.unnumbered}

Après la convergence, la conversion de chaque composant est calculée comme



<a id="eq:cstr_conversion"></a>

\[
X_{i}=\frac{|\dot{n}_{i,\text{in}}-\dot{n}_{i,\text{out}}|}{\dot{n}_{i,\text{in}}},\qquad\dot{n}_{i,\text{in}}>0\tag{19}
\]


###### Modes de sortie {#modes-de-sortie-.unnumbered}

- Sortie unique : toutes les phases quittent le réacteur par un seul courant ; la composition de sortie est égale à la composition globale du mélange dans le réacteur.

- Deux sorties : la vapeur sort par la sortie 2 ; le liquide et le solide sortent par la sortie 1. Les réactions en phase vapeur ont lieu dans le volume de l’espace de tête V_h ; les réactions liquide/solide ont lieu dans le volume du réacteur V.

###### Mode dynamique {#mode-dynamique-5-.unnumbered}

En mode dynamique, le CSTR effectue une seule itération par pas d’intégration (le pas de temps est fixé par l’intégrateur du schéma de procédé). Le courant d’accumulation suit le contenu du réacteur au cours du temps, et la température et la pression sont mises à jour par des calculs flash à chaque pas.

##### Réacteur piston (PFR)

Le PFR modélise un réacteur tubulaire dans lequel le fluide s’écoule dans le tube sans mélange axial. La composition et la température varient sur la longueur du réacteur. Les équations de bilan forment un système d’équations différentielles ordinaires (EDO) intégré sur le volume du réacteur.

###### Paramètres d’entrée {#paramètres-dentrée-12-.unnumbered}



<a id="tab:pfr_params"></a>



<table>
<caption>Tableau 4: Paramètres d’entrée du PFR.</caption>
<thead>
<tr>
<th style="text-align: left;"><strong>Paramètre</strong></th>
<th style="text-align: left;"><strong>Symbole</strong></th>
<th style="text-align: left;"><strong>Unité</strong></th>
<th style="text-align: left;"><strong>Description</strong></th>
</tr>
</thead>
<tbody>
<tr>
<td style="text-align: left;">Volume du réacteur</td>
<td style="text-align: left;"><span class="math inline">\(V\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^3\)</span></td>
<td style="text-align: left;">Volume actif total de tous les tubes</td>
</tr>
<tr>
<td style="text-align: left;">Longueur</td>
<td style="text-align: left;"><span class="math inline">\(L\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Longueur des tubes</td>
</tr>
<tr>
<td style="text-align: left;">Diamètre</td>
<td style="text-align: left;"><span class="math inline">\(D\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diamètre intérieur des tubes</td>
</tr>
<tr>
<td style="text-align: left;">Nombre de tubes</td>
<td style="text-align: left;"><span class="math inline">\(N_t\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Nombre de tubes en parallèle</td>
</tr>
<tr>
<td style="text-align: left;">Pas de volume</td>
<td style="text-align: left;"><span class="math inline">\(\delta V\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Pas de volume fractionnaire pour l’intégration (par défaut 0.01)</td>
</tr>
<tr>
<td style="text-align: left;">Charge en catalyseur</td>
<td style="text-align: left;"><span class="math inline">\(w_{\text{cat}}\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Masse de catalyseur par unité de volume du réacteur</td>
</tr>
<tr>
<td style="text-align: left;">Fraction de vide du catalyseur</td>
<td style="text-align: left;"><span class="math inline">\(\varepsilon_b\)</span></td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Fraction de vide du lit</td>
</tr>
<tr>
<td style="text-align: left;">Diamètre des particules de catalyseur</td>
<td style="text-align: left;"><span class="math inline">\(d_p\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diamètre des particules de catalyseur (pour la perte de charge)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Mode échange thermique uniquement (voir la Section <a href="#eq:pfr_hx" data-reference-type="ref" data-reference="eq:pfr_hx">[eq:pfr_hx]</a>)</em></td>
</tr>
<tr>
<td style="text-align: left;">CTC global</td>
<td style="text-align: left;"><span class="math inline">\(U\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coefficient de transfert de chaleur global (par défaut 500)</td>
</tr>
<tr>
<td style="text-align: left;">Surface d’échange thermique</td>
<td style="text-align: left;"><span class="math inline">\(A\)</span></td>
<td style="text-align: left;">m<span class="math inline">\(^2\)</span></td>
<td style="text-align: left;">Surface d’échange thermique spécifiée par l’utilisateur (ou automatique à partir de la géométrie)</td>
</tr>
<tr>
<td style="text-align: left;">Mode de calcul de la surface</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Automatique à partir de la géométrie des tubes ou spécifiée par l’utilisateur</td>
</tr>
<tr>
<td style="text-align: left;">Température d’entrée du fluide de refroidissement</td>
<td style="text-align: left;"><span class="math inline">\(T_{c,\text{in}}\)</span></td>
<td style="text-align: left;">K</td>
<td style="text-align: left;">Température d’entrée du fluide de refroidissement</td>
</tr>
<tr>
<td style="text-align: left;">Débit massique du fluide de refroidissement</td>
<td style="text-align: left;"><span class="math inline">\(\dot{m}_c\)</span></td>
<td style="text-align: left;">kg s<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Débit massique du fluide de refroidissement (modes à <span class="math inline">\(T_c\)</span> variable)</td>
</tr>
<tr>
<td style="text-align: left;">Capacité calorifique du fluide de refroidissement</td>
<td style="text-align: left;"><span class="math inline">\(c_{p,c}\)</span></td>
<td style="text-align: left;">J kg<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Capacité calorifique du fluide de refroidissement (par défaut 4180, eau)</td>
</tr>
<tr>
<td style="text-align: left;">Sens d’écoulement du fluide de refroidissement</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Température constante, co-courant ou contre-courant</td>
</tr>
<tr>
<td style="text-align: left;">Utiliser un courant d’utilité</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Lire les propriétés du fluide de refroidissement dans le courant de matière d’utilité connecté</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Résistance thermique de la paroi (facultative)</em></td>
</tr>
<tr>
<td style="text-align: left;">Utiliser les propriétés de la paroi</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Activer le calcul de la résistance de la paroi pour <span class="math inline">\(U\)</span></td>
</tr>
<tr>
<td style="text-align: left;">Matériau de la paroi</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">—</td>
<td style="text-align: left;">Acier, acier au carbone, fonte, acier inoxydable, PVC ou cuivre</td>
</tr>
<tr>
<td style="text-align: left;">Épaisseur de la paroi</td>
<td style="text-align: left;"><span class="math inline">\(\delta_w\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Épaisseur de la paroi des tubes (par défaut 0.005)</td>
</tr>
<tr>
<td style="text-align: left;">Coeff. d’échange interne</td>
<td style="text-align: left;"><span class="math inline">\(h_i\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coefficient de transfert de chaleur côté procédé (utilisateur ou automatique)</td>
</tr>
<tr>
<td style="text-align: left;">Coeff. d’échange externe</td>
<td style="text-align: left;"><span class="math inline">\(h_o\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-2}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Coefficient de transfert de chaleur côté fluide de refroidissement (utilisateur ou automatique)</td>
</tr>
<tr>
<td colspan="4" style="text-align: left;"><em>Calcul automatique du CTC (facultatif, nécessite les propriétés de la paroi)</em></td>
</tr>
<tr>
<td style="text-align: left;">Diamètre de la double enveloppe</td>
<td style="text-align: left;"><span class="math inline">\(D_j\)</span></td>
<td style="text-align: left;">m</td>
<td style="text-align: left;">Diamètre extérieur de la double enveloppe annulaire (par défaut 0.15)</td>
</tr>
<tr>
<td style="text-align: left;">Masse volumique du fluide de refroidissement</td>
<td style="text-align: left;"><span class="math inline">\(\rho_c\)</span></td>
<td style="text-align: left;">kg m<span class="math inline">\(^{-3}\)</span></td>
<td style="text-align: left;">Masse volumique du fluide de refroidissement (par défaut 998, ou issue du courant d’utilité)</td>
</tr>
<tr>
<td style="text-align: left;">Viscosité du fluide de refroidissement</td>
<td style="text-align: left;"><span class="math inline">\(\mu_c\)</span></td>
<td style="text-align: left;">Pa s</td>
<td style="text-align: left;">Viscosité dynamique du fluide de refroidissement (par défaut 0.001, ou issue du courant d’utilité)</td>
</tr>
<tr>
<td style="text-align: left;">Conductivité thermique du fluide de refroidissement</td>
<td style="text-align: left;"><span class="math inline">\(k_c\)</span></td>
<td style="text-align: left;">W m<span class="math inline">\(^{-1}\)</span> K<span class="math inline">\(^{-1}\)</span></td>
<td style="text-align: left;">Conductivité thermique du fluide de refroidissement (par défaut 0.6, ou issue du courant d’utilité)</td>
</tr>
</tbody>
</table>



La géométrie du réacteur satisfait



<a id="eq:pfr_geometry"></a>

\[
V=N_{t}\cdot\frac{\pi D^{2}}{4}\cdot L\tag{20}
\]


et $L$ ou $D$ peut être calculé à partir des deux autres grandeurs.

###### Équations de bilan {#équations-de-bilan-1-.unnumbered}

Le débit molaire de chaque composant i varie le long du volume du réacteur selon



<a id="eq:pfr_ode"></a>

\[
\frac{d\dot{n}_{i}}{dV}=-R_{i}\tag{21}
\]


où $R_{i}$ est la vitesse nette de consommation du composant $i$ (mol/(m³·s)), évaluée à partir des expressions de vitesse de réaction. Le système est intégré de $V=0$ (entrée) à $V=V_{total}$ (sortie).

###### Temps de séjour {#temps-de-séjour-1-.unnumbered}



<a id="eq:pfr_restime"></a>

\[
\tau=\frac{V}{Q}\tag{22}
\]


où $Q$ est le débit volumique total à l’entrée.

###### Modes de fonctionnement et bilan d’énergie {#modes-de-fonctionnement-et-bilan-dénergie-1-.unnumbered}

###### Mode isotherme {#mode-isotherme-1-.unnumbered}

La température est constante le long du réacteur : $T(V)=T_{0}$ . La puissance thermique requise pour maintenir cette condition est



<a id="eq:pfr_iso"></a>

\[
\dot{Q}=\sum_{i}\Delta H_{f,i}^{\circ}\,M_{i}\,\frac{\dot{n}_{i,\text{out}}-\dot{n}_{i,\text{in}}}{1000}+\dot{H}_{\text{out}}-\dot{H}_{\text{in}}\tag{23}
\]


###### Mode adiabatique {#mode-adiabatique-1-.unnumbered}

Aucune chaleur n’est échangée ( $Q=0$ ). À chaque pas de volume, la température est mise à jour à partir du bilan d’enthalpie :



<a id="eq:pfr_adiabatic"></a>

\[
H_{\text{out}}(V+\Delta V)=H_{\text{in}}(V)-\Delta H_{\text{rxn}}(V)\tag{24}
\]


Un flash pression–enthalpie à chaque pas donne la nouvelle température T(V + Delta V).

###### Mode non isotherme et non adiabatique {#mode-non-isotherme-et-non-adiabatique-.unnumbered}

Un courant d’énergie externe apporte une puissance thermique $Q_{ext}$ . À chaque pas de volume, l’incrément d’enthalpie inclut la chaleur externe proportionnelle à la fraction de volume :



<a id="eq:pfr_noniso"></a>

\[
H_{\text{out}}=H_{\text{in}}-\Delta H_{\text{rxn}}+\dot{Q}_{\text{ext}}\cdot\delta V\tag{25}
\]


###### Mode température de sortie {#mode-température-de-sortie-1-.unnumbered}

La température est interpolée linéairement de $T_{0}$ à l’entrée à $T_{out}$ à la sortie :



<a id="eq:pfr_outletT"></a>

\[
T(V)=T_{0}+(T_{\text{out}}-T_{0})\cdot\frac{V}{V_{\text{total}}}\tag{26}
\]


La puissance thermique requise est calculée après l’intégration à partir du bilan d’enthalpie global.

###### Mode échange thermique {#mode-échange-thermique-1-.unnumbered}

Dans ce mode, le réacteur échange de la chaleur avec un fluide d’utilité qui circule dans une double enveloppe ou côté calandre. À chaque pas de volume $\delta V$ , le flux de chaleur local est



<a id="eq:pfr_hx"></a>

\[
\delta\dot{Q}=U\,\delta A\,(T_{c}-T)\tag{27}
\]


où $U$ est le coefficient de transfert de chaleur global (W/m $^{2}$ /K), $T_{c}$ est la température locale du fluide de refroidissement et $T$ est la température locale du réacteur. La surface d’échange thermique locale $\delta A$ peut être calculée automatiquement à partir de la géométrie des tubes :



<a id="eq:pfr_dA"></a>

\[
\delta A=\pi\,D\,L\,\delta V\,N_{t}\tag{28}
\]


ou comme une fraction de la surface totale spécifiée par l’utilisateur : $\delta A=A_{\text{user}}\cdot\delta V$ . Le bilan d’enthalpie à chaque pas de volume devient



<a id="eq:pfr_hx_balance"></a>

\[
\dot{H}_{\text{out}}=\dot{H}_{\text{in}}-\Delta H_{\text{rxn}}+\frac{\delta\dot{Q}}{1000}\tag{29}
\]


Trois configurations d’écoulement du fluide de refroidissement sont prises en charge :

- **Température constante** (*Constant Temperature*) : la température du fluide de refroidissement $T_{c}$ est fixée sur toute la longueur du réacteur.

- **Co-courant** (*Co-current*) : le fluide de refroidissement circule dans le même sens que le fluide de procédé. La température du fluide de refroidissement est mise à jour à chaque pas de volume :



<a id="eq:pfr_cocurrent"></a>

\[
T_{c}(V+\delta V)=T_{c}(V)-\frac{\delta\dot{Q}}{\dot{m}_{c}\,c_{p,c}}\tag{30}
\]


- **Contre-courant** (*Counter-current*) : le fluide de refroidissement circule dans le sens opposé. Cela nécessite une méthode de tir itérative : la température de sortie du fluide de refroidissement (à l’extrémité d’entrée du réacteur) est estimée, le réacteur est intégré vers l’aval en suivant les températures du procédé et du fluide de refroidissement, et la température d’entrée du fluide de refroidissement à la sortie du réacteur est comparée à la valeur spécifiée. L’estimation est mise à jour avec relaxation jusqu’à la convergence (tolérance de 0.1 K, facteur de relaxation de 0.5, jusqu’à 50 itérations).

Les propriétés du fluide de refroidissement peuvent être spécifiées comme de simples paramètres (température d’entrée, débit massique, capacité calorifique) ou lues dans un courant de matière d’utilité connecté. Lorsqu’un courant d’utilité est connecté, ses propriétés de phase sont utilisées pour $c_{p,c}$ et $\dot{m}_{c}$ , et le courant d’utilité de sortie est mis à jour avec les conditions de sortie calculées du fluide de refroidissement.

###### Résistance thermique de la paroi {#résistance-thermique-de-la-paroi-1-.unnumbered}

Lorsque l’option **Utiliser les propriétés de la paroi** est activée, le coefficient de transfert de chaleur global $U$ est calculé à chaque pas de volume à partir des résistances individuelles :



<a id="eq:pfr_wall_resistance"></a>

\[
\frac{1}{U}=\frac{1}{h_{i}}+\frac{\delta_{w}}{k_{w}}+\frac{1}{h_{o}}\tag{31}
\]


où $h_{i}$ est le coefficient de transfert de chaleur côté tubes (interne), $h_{o}$ est le coefficient de transfert de chaleur côté calandre/double enveloppe (externe), $\delta_{w}$ est l’épaisseur de la paroi des tubes et $k_{w}$ est la conductivité thermique de la paroi. La conductivité thermique de la paroi dépend de la température et est déterminée à partir du matériau de paroi sélectionné (avec les mêmes corrélations que l’opération unitaire conduite). Les matériaux pris en charge sont l’acier, l’acier au carbone, la fonte, l’acier inoxydable, le PVC et le cuivre commercial. Comme $U$ dépend de la température par l’intermédiaire de $k_{w}(T)$ , il est recalculé à chaque pas de volume.

###### Calcul automatique du CTC {#calcul-automatique-du-ctc-1-.unnumbered}

Lorsque les propriétés de la paroi sont activées, DWSIM peut, en option, calculer automatiquement les coefficients de transfert de chaleur interne et externe à chaque pas de volume à partir des propriétés locales du procédé et du fluide de refroidissement.

**Coeff. d’échange interne (côté tubes)**. La corrélation de Dittus–Boelter est utilisée :



<a id="eq:pfr_tube_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{n},\qquad h_{i}=\frac{\text{Nu}\,k}{D}\tag{32}
\]


où $n=0.4$ pour le chauffage ( $T_{c}>T$ ) et $n=0.3$ pour le refroidissement, le nombre de Reynolds est $\text{Re}=\rho\,v\,D/\mu$ avec la vitesse $v=\dot{m}/(\rho\,N_{t}\,\pi D^{2}/4)$ par tube, et un nombre de Nusselt minimal de 3.66 est imposé en régime laminaire. Les propriétés du fluide de procédé (masse volumique $\rho$ , viscosité $\mu$ , capacité calorifique $c_{p}$ , conductivité thermique $k$ ) sont prises dans le courant de procédé à chaque pas.

**Coeff. d’échange externe (côté double enveloppe/calandre)**. Une corrélation de Dittus–Boelter pour double enveloppe annulaire est utilisée :



<a id="eq:pfr_jacket_htc"></a>

\[
\text{Nu}=0.023\,\text{Re}^{0.8}\,\text{Pr}^{0.4},\qquad h_{o}=\frac{\text{Nu}\,k_{c}}{D_{h}}\tag{33}
\]


où $D_{h}=D_{j}-D_{o}$ est le diamètre hydraulique de la double enveloppe annulaire, $D_{j}$ est le diamètre de la double enveloppe, $D_{o}=D+2\delta_{w}$ est le diamètre extérieur des tubes, et le nombre de Reynolds est calculé à partir du débit du fluide de refroidissement dans la section annulaire $A_{ann}=\tfrac{\pi}{4}(D_{j}^{2}-D_{o}^{2})$ . Les propriétés du fluide de refroidissement (masse volumique, viscosité, conductivité thermique) peuvent être spécifiées manuellement ou lues dans un courant d’utilité connecté.

###### Méthodes d’intégration des EDO {#méthodes-dintégration-des-edo-.unnumbered}

DWSIM propose cinq intégrateurs numériques pour le PFR, sélectionnables par l’option du solveur :



<a id="tab:pfr_solvers"></a>



| **Indice** | **Méthode** | **Remarques** |
|:--:|:---|:---|
| 0 | Runge–Kutta implicite (ordre 5) | Recommandé pour les systèmes raides |
| 1 | Runge–Kutta explicite 4(5) | Pour les problèmes non raides |
| 2 | Adams–Moulton | Prédicteur–correcteur multipas |
| 3 | BDF de Gear | Pour les systèmes très raides |
| 4 | OSLO RK4(5) | Runge–Kutta adaptatif avec contrôle du pas intégré |

Tableau 5: Solveurs d’EDO disponibles pour le PFR.



###### Contrôle adaptatif de la taille du pas {#contrôle-adaptatif-de-la-taille-du-pas-.unnumbered}

Le PFR utilise une stratégie adaptative à deux niveaux pour garantir des solutions physiquement valides (débits molaires non négatifs).







Niveau externe Si des débits molaires négatifs sont détectés après l’intégration avec le pas de volume par défaut delta V, tout le calcul est repris avec une fraction plus petite :





<a id="eq:pfr_outer_adapt"></a>

\[
\delta V\;\longrightarrow\;0.1\,\delta V\;\longrightarrow\;0.05\,\delta V\tag{34}
\]








Niveau interne À chaque pas de volume, si des concentrations négatives sont trouvées, le pas est divisé par deux de façon répétée :





<a id="eq:pfr_inner_adapt"></a>

\[
\delta V\;\leftarrow\;\frac{\delta V}{2}\tag{35}
\]


jusqu’à 30 fois. Les concentrations négatives mais inférieures au seuil $|C_{i}|<10^{-6}$ mol/m³ sont ramenées à zéro au lieu de déclencher une réduction du pas.

###### Calcul de la perte de charge {#calcul-de-la-perte-de-charge-.unnumbered}

Le PFR prend en charge deux corrélations de perte de charge, sélectionnées automatiquement selon la présence ou non d’un lit de catalyseur.

###### Lit fixe : équation d’Ergun {#lit-fixe-équation-dergun-.unnumbered}

Pour les réacteurs qui contiennent un lit de catalyseur, la perte de charge par unité de longueur est



<a id="eq:ergun"></a>

\[
-\frac{dP}{dL}=\frac{150\,\mu\,(1-\varepsilon_{b})^{2}}{\varepsilon_{b}^{3}\,d_{p}^{2}}\,u+\frac{1.75\,\rho\,(1-\varepsilon_{b})}{\varepsilon_{b}^{3}\,d_{p}}\,u^{2}\tag{36}
\]


où $\mu$ est la viscosité du fluide (Pa·s), $\epsilon_{b}$ la fraction de vide du lit, $d_{p}$ le diamètre des particules (m), $\rho$ la masse volumique du fluide (kg/m³) et $u$ la vitesse superficielle (m/s).

###### Tube vide : corrélation de Beggs & Brill {#tube-vide-corrélation-de-beggs-brill-.unnumbered}

Pour les tubes vides (sans catalyseur), la corrélation d’écoulement multiphasique de Beggs & Brill est utilisée ; elle tient compte de la rétention de liquide, du régime d’écoulement et du frottement pour les systèmes gaz–liquide.

###### Conversions des composants {#conversions-des-composants-1-.unnumbered}



<a id="eq:pfr_conversion"></a>

\[
X_{i}=\frac{|\dot{n}_{i,\text{in}}-\dot{n}_{i,\text{out}}|}{\dot{n}_{i,\text{in}}}\tag{37}
\]


###### Profils de sortie {#profils-de-sortie-.unnumbered}

Le PFR enregistre la concentration, la température et la pression à chaque pas de volume, ce qui produit des profils axiaux qui peuvent être visualisés dans l’interface graphique de DWSIM.

##### Comparaison du CSTR et du PFR



<a id="tab:comparison"></a>



| **Fonctionnalité** | **CSTR** | **PFR** |
|:---|:---|:---|
| Hypothèse de mélange | Parfaitement mélangé | Pas de mélange axial |
| Méthode de résolution | Itération pseudo-transitoire | Intégration d’EDO sur le volume |
| Variation spatiale | Aucune (uniforme) | Sur la longueur du réacteur |
| Options de solveur d’EDO | S.O. | 5 solveurs disponibles |
| Deux sorties (séparation V/L) | Oui | Non |
| Volume de l’espace de tête | Oui | Non |
| Mode dynamique | Oui | Non |
| Perte de charge | Spécifiée par l’utilisateur | Ergun / Beggs & Brill |
| Spécification du catalyseur | Masse totale (kg) | Charge (kg m$^{-3}$) |
| Profils axiaux | S.O. | T, P, composition en fonction du volume |
| Échange thermique | $U\!\cdot\!A\!\cdot\!(T_c-T)$ | $U\!\cdot\!\delta A\!\cdot\!(T_c-T)$ par pas |
| Configurations d’écoulement du fluide de refroidissement | $T_c$ const., co-courant/contre-courant | $T_c$ const., co-courant/contre-courant |
| Courant d’utilité | Facultatif | Facultatif |
| Résistance thermique de la paroi | $1/U = 1/h_i +\delta_w/k_w + 1/h_o$ | Identique |
| Coeff. d’échange interne automatique | Cuve agitée (Nu $= C\,\text{Re}_{imp}^{2/3}\,\text{Pr}^{1/3}$) | Dittus–Boelter (côté tubes) |
| Coeff. d’échange externe automatique | Double enveloppe annulaire (Dittus–Boelter) | Double enveloppe annulaire (Dittus–Boelter) |

Tableau 6: Comparaison synthétique des modèles CSTR et PFR dans DWSIM.



#### Réacteurs généraux

##### Réacteur de conversion

###### Vue d’ensemble {#vue-densemble-10-.unnumbered}

Le réacteur de conversion (*Conversion Reactor*) est le modèle de réaction le plus simple disponible dans DWSIM. L’utilisateur spécifie directement la conversion fractionnaire d’une ou de plusieurs réactions, et le modèle calcule la composition de sortie et le bilan d’énergie qui en résultent. Il ne nécessite ni expressions cinétiques ni données d’équilibre, ce qui le rend idéal pour des études préliminaires, la vérification des bilans de matière ou les situations où seule la conversion globale est connue.

###### Principe de fonctionnement {#principe-de-fonctionnement-.unnumbered}

Pour chaque réaction affectée au réacteur, l’utilisateur définit une valeur de conversion comprise entre 0 et 1 (ou une expression dépendant de la température). Le modèle consomme le composant de base selon cette conversion et ajuste toutes les autres espèces au moyen de la stœchiométrie de la réaction.

Lorsque plusieurs réactions sont présentes, elles sont regroupées par rang (priorité). Toutes les réactions du même rang sont résolues simultanément avec un algorithme d’optimisation Simplex qui trouve l’ensemble des avancements de réaction satisfaisant les conversions spécifiées. Les réactions de rangs différents sont résolues séquentiellement, du rang le plus bas au rang le plus élevé, de sorte que les produits d’un groupe deviennent les réactifs du suivant.

###### Définition de la conversion {#définition-de-la-conversion-.unnumbered}

La conversion du composant de base de la réaction \$j\$ est définie comme :



<a id="eq:conv_def"></a>

\[
X_{j}=\frac{n_{0,j}-n_{f,j}}{n_{0,j}}\tag{38}
\]


où $n_{0,j}$ est le débit molaire initial du composant de base et $n_{f,j}$ est son débit molaire final. La conversion peut être une valeur fixe ou une fonction de la température $T$ (en kelvins), saisie sous forme d’expression mathématique dans les paramètres de la réaction.

###### Calcul des débits molaires {#calcul-des-débits-molaires-.unnumbered}

Pour une réaction de coefficients stœchiométriques $\nu_{i}$ (négatifs pour les réactifs, positifs pour les produits) et de composant de base $b$ , le débit molaire de chaque espèce à la sortie est :



<a id="eq:conv_moles"></a>

\[
n_{i,\text{out}}=n_{i,\text{in}}+\frac{\nu_{i}}{\left|\nu_{b}\right|}\cdot X_{j}\cdot n_{b,\text{in}}\tag{39}
\]


###### Réactions parallèles et optimisation Simplex {#réactions-parallèles-et-optimisation-simplex-.unnumbered}

Lorsque deux réactions ou plus du même rang ont des réactifs communs, leurs avancements sont déterminés simultanément. Le modèle construit une fonction objectif qui minimise la somme des carrés des écarts entre les conversions calculées et les conversions cibles :



<a id="eq:conv_simplex"></a>

\[
\min_{\xi_{1},\dots,\xi_{m}}\sum_{j=1}^{m}\left(X_{j}^{\text{calc}}-X_{j}^{\text{target}}\right)^{2}\tag{40}
\]


Ce problème est résolu avec la méthode Simplex de Nelder-Mead.

###### Bilan d’énergie {#bilan-dénergie-2-.unnumbered}

Une fois la composition de sortie déterminée, un calcul flash thermodynamique (T-P ou P-H, selon le mode de fonctionnement) fournit la répartition finale des phases et les propriétés. La chaleur de réaction $\Delta H_{r}$ de chaque réaction est calculée à partir des enthalpies des composants.

En mode isotherme, le réacteur calcule la puissance thermique $Q$ requise pour maintenir la température spécifiée :



<a id="eq:conv_energy"></a>

\[
Q=H_{\text{out}}-H_{\text{in}}\tag{41}
\]


En mode adiabatique ( $Q=0$ ), la température de sortie est trouvée par itération avec un flash P-H.

###### Modes de fonctionnement pris en charge {#modes-de-fonctionnement-pris-en-charge-.unnumbered}



<a id="tab:conv_modes"></a>



| **Mode**                      | **Spécifié**              | **Calculé**        |
|:------------------------------|:--------------------------|:-------------------|
| Isotherme                     | $T_{\text{out}}$, $P$ | $Q$              |
| Adiabatique                   | $P$ ($Q=0$)           | $T_{\text{out}}$ |
| Non isotherme/non adiabatique | $Q$, $P$              | $T_{\text{out}}$ |

Tableau 7: Modes de fonctionnement du réacteur de conversion



###### Conseils pratiques {#conseils-pratiques-.unnumbered}

- Assurez-vous que la conversion spécifiée ne dépasse pas la contrainte du réactif limitant ; sinon, le modèle peut produire des débits molaires négatifs.

- Pour les conversions qui dépendent de la température, l’expression doit utiliser $T$ comme variable (température en kelvins). Exemple : `0.5 + 0.001*(T - 300)` .

- Utilisez les rangs de réaction pour modéliser des étapes de réaction séquentielles (p. ex. A → B → C) en attribuant le rang le plus bas à la première étape.

##### Réacteur d’équilibre

###### Vue d’ensemble {#vue-densemble-11-.unnumbered}

Le réacteur d’équilibre (*Equilibrium Reactor*) calcule la composition de sortie à partir de l’équilibre chimique. Au lieu de spécifier la rapidité ou l’ampleur d’une réaction, l’utilisateur définit la relation d’équilibre, et le modèle trouve l’ensemble des avancements de réaction qui satisfont simultanément ces conditions d’équilibre.

Ce modèle convient lorsque les réactions sont suffisamment rapides pour que le courant de sortie approche l’équilibre thermodynamique, ce qui est courant dans les procédés à haute température tels que le reformage, la conversion du gaz à l’eau et la combustion.

###### Principe de fonctionnement {#principe-de-fonctionnement-1-.unnumbered}

Pour chaque réaction d’équilibre, le modèle a besoin de la constante d’équilibre \$K\_{eq}\$ en fonction de la température. À partir des expressions d’équilibre et de la composition de l’alimentation, le modèle résout un système d’équations non linéaires pour trouver les avancements de réaction \$\xi_j\$ qui satisfont simultanément toutes les conditions d’équilibre.

###### Constante d’équilibre {#constante-déquilibre-.unnumbered}

La constante d’équilibre peut être fournie de plusieurs façons :



<a id="tab:eq_Ke_bases"></a>



| **Base**              | **Expression**                      |
|:----------------------|:------------------------------------|
| Activité              | $K_a = \prod_i a_i^{\nu_i}$       |
| Fugacité              | $K_f = \prod_i \hat{f}_i^{\nu_i}$ |
| Concentration molaire | $K_c = \prod_i C_i^{\nu_i}$       |
| Fraction molaire      | $K_x = \prod_i x_i^{\nu_i}$       |
| Pression partielle    | $K_p = \prod_i p_i^{\nu_i}$       |

Tableau 8: Bases disponibles pour la constante d’équilibre



La dépendance de $K_{eq}$ à la température peut être fournie sous trois formes :

1.  Valeur constante : un nombre unique.

2.  Expression : une formule mathématique qui utilise \$T\$ (en kelvins).

3.  À partir de l’énergie de Gibbs : calculée automatiquement à partir de l’énergie de Gibbs standard de formation des espèces :



<a id="eq:eq_Ke_gibbs"></a>

\[
\ln K_{eq}(T)=-\frac{\Delta G_{r}^{\circ}(T)}{RT}\tag{42}
\]


où $\Delta G_{r}^{\circ}=\sum_{i}\nu_{i},G_{f,i}^{\circ}$ est l’énergie de Gibbs standard de réaction.

###### Équation d’équilibre {#équation-déquilibre-.unnumbered}

Pour chaque réaction $j$ , la condition d’équilibre écrite sous forme logarithmique est :



<a id="eq:eq_condition"></a>

\[
f_{j}(\boldsymbol{\xi})=\sum_{i}\nu_{i,j}\ln\!\left(\frac{n_{i}(\boldsymbol{\xi})}{n_{\text{total}}(\boldsymbol{\xi})}\right)-\ln K_{eq,j}(T)=0\tag{43}
\]


où $n_{i}(\boldsymbol{\xi})$ sont les débits molaires en fonction de tous les avancements de réaction, et $n_{\text{total}}$ est le débit molaire total. La forme exacte dépend de la base choisie (activité, fugacité, etc.).

###### Méthode de résolution {#méthode-de-résolution-.unnumbered}

Le système de \$m\$ équations non linéaires (une par réaction) à $m$ inconnues (les avancements de réaction $\xi_{1},\dots,\xi_{m}$ ) est résolu avec une méthode de Newton-Raphson. La jacobienne est estimée numériquement, et les avancements sont mis à jour par itération :



<a id="eq:eq_newton"></a>

\[
\boldsymbol{\xi}^{(k+1)}=\boldsymbol{\xi}^{(k)}-\mathbf{J}^{-1}\cdot\mathbf{f}\!\left(\boldsymbol{\xi}^{(k)}\right)\tag{44}
\]


L’itération se poursuit jusqu’à ce que les résidus soient inférieurs à la tolérance spécifiée (par défaut : $10^{-6}$ ). Pour améliorer la robustesse, le modèle limite la taille du pas de chaque mise à jour d’avancement afin d’éviter de dépasser vers des régions non physiques (débits molaires négatifs).

###### Bilan d’énergie {#bilan-dénergie-3-.unnumbered}

Le bilan d’énergie fonctionne de la même façon que pour le réacteur de conversion :

- **Mode isotherme :** le modèle calcule la puissance thermique $Q$ nécessaire pour maintenir la température spécifiée.

- **Mode adiabatique :** la température de sortie est trouvée par itération (l’équilibre doit être résolu de nouveau à chaque température candidate jusqu’à ce que $Q=0$ ).

###### Conseils pratiques {#conseils-pratiques-1-.unnumbered}

- Lorsque vous utilisez l’option « À partir de l’énergie de Gibbs » pour $K_{eq}$ , la précision dépend de la qualité des données d’énergie de Gibbs de formation de la base de données de composés.

- Pour les réactions dont les constantes d’équilibre sont très grandes ou très petites, la formulation logarithmique aide à éviter les dépassements de capacité numériques.

- Le solveur de Newton-Raphson peut nécessiter de bonnes estimations initiales ; dans les cas difficiles, essayez de fournir une température initiale plus proche de la solution ou de commencer par un ensemble de réactions plus simple.

##### Réacteur de Gibbs

###### Vue d’ensemble {#vue-densemble-12-.unnumbered}

Le réacteur de Gibbs (*Gibbs Reactor*) trouve la composition de sortie qui minimise l’énergie de Gibbs totale du système, sous contraintes de bilan des éléments. Contrairement au réacteur d’équilibre (*Equilibrium Reactor*), il n’exige pas que l’utilisateur précise les réactions qui ont lieu : le modèle détermine automatiquement la composition d’équilibre à partir de principes thermodynamiques.

Il s’agit du modèle d’équilibre le plus général disponible. Il est particulièrement utile lorsque le réseau réactionnel est complexe ou inconnu, car seule la liste des espèces produits possibles doit être définie.

###### Fondement thermodynamique {#fondement-thermodynamique-.unnumbered}

À température et pression constantes, un système fermé atteint l’équilibre lorsque son énergie de Gibbs totale est minimale. L’énergie de Gibbs totale du mélange est :



<a id="eq:gibbs_total"></a>

\[
G_{\text{total}}=\sum_{i=1}^{N}n_{i}\,\mu_{i}=\sum_{i=1}^{N}n_{i}\left[G_{f,i}^{\circ}+RT\ln\!\left(\frac{n_{i}}{\sum_{k}n_{k}}\right)\right]\tag{45}
\]


où $n_{i}$ est la quantité molaire de l’espèce \$i\$, \$\mu_i\$ est son potentiel chimique, $G_{f,i}^{\circ}$ est l’énergie de Gibbs standard de formation, $R$ est la constante des gaz parfaits et $T$ est la température absolue.

###### Problème d’optimisation {#problème-doptimisation-.unnumbered}

Le modèle résout la minimisation sous contraintes suivante :



<a id="eq:gibbs_min"></a>

\[
\min_{\mathbf{n}}\;G_{\text{total}}(\mathbf{n})\tag{46}
\]


sous les contraintes de bilan des éléments :



<a id="eq:gibbs_elem"></a>

\[
\sum_{i=1}^{N}a_{e,i}\,n_{i}=b_{e},\quad e=1,\dots,E\tag{47}
\]


et de non-négativité :



<a id="eq:gibbs_nonneg"></a>

\[
n_{i}\geq0,\quad i=1,\dots,N\tag{48}
\]


où $a_{e,i}$ est le nombre d’atomes de l’élément $e$ dans l’espèce $i$ , $b_{e}$ est la quantité totale de l’élément $e$ dans l’alimentation (conservée), et $E$ est le nombre d’éléments distincts.

###### Méthode de résolution {#méthode-de-résolution-1-.unnumbered}

DWSIM utilise le solveur IPOPT (Interior Point OPTimizer), un algorithme de programmation non linéaire de pointe. Les principales caractéristiques de l’implémentation sont :

- **Construction de la matrice des éléments :** le modèle construit automatiquement la matrice $\mathbf{A}=[a_{e,i}]$ à partir des formules moléculaires de toutes les espèces présentes.

- **Estimation initiale par programmation linéaire :** avant d’appeler IPOPT, le modèle résout un problème LP simplifié pour obtenir un point de départ admissible, ce qui améliore fortement la fiabilité de la convergence.

- **Prise en charge multiphasique :** l’énergie de Gibbs inclut les contributions des phases vapeur, liquide et solide, avec les modèles de fugacité appropriés pour chacune.

###### Modes de fonctionnement {#modes-de-fonctionnement-4-.unnumbered}

Le réacteur de Gibbs prend en charge deux approches de calcul distinctes :



<a id="tab:gibbs_modes"></a>



| **Mode** | **Description** |
|:---|:---|
| Minimisation directe | Minimise l’énergie de Gibbs totale sans qu’aucune définition de réaction soit nécessaire. L’utilisateur sélectionne seulement les espèces qui peuvent être présentes. |
| Avancements de réaction | Utilise des réactions spécifiées et minimise $G$ par rapport aux avancements de réaction $\xi_j$, comme dans le réacteur d’équilibre, mais résolu par optimisation plutôt que par recherche de racines. |

Tableau 9: Modes de calcul du réacteur de Gibbs



Pour les modes thermiques, les mêmes options que pour les autres réacteurs s’appliquent (isotherme, adiabatique et puissance thermique spécifiée).

###### Conseils pratiques {#conseils-pratiques-2-.unnumbered}

- En mode de minimisation directe, l’ensemble des espèces que vous incluez détermine la solution. Si une espèce produit possible est absente de la liste, elle ne peut pas apparaître à la sortie. À l’inverse, inclure trop d’espèces thermodynamiquement négligeables ne pose généralement pas de problème ; leurs quantités à l’équilibre seront simplement très faibles.

- Le réacteur de Gibbs tend à être plus coûteux en calcul que le réacteur d’équilibre, car il résout un problème d’optimisation non linéaire complet. Pour des systèmes réactionnels simples et bien définis, le réacteur d’équilibre peut être plus efficace.

- Le mode adiabatique nécessite une boucle d’itération externe sur la température, ce qui augmente le temps de calcul. Fournir une estimation initiale raisonnable de la température facilite la convergence.

- Si le solveur signale une infaisabilité, vérifiez que les bilans des éléments sont cohérents (c’est-à-dire que tous les éléments présents dans l’alimentation peuvent être pris en compte dans les espèces produits sélectionnées).

##### Réacteur de Gibbs (Reaktoro)




![Modèle de réacteur de Gibbs (Reaktoro)](images/screens80/reaktorogibbs.png)

*Modèle de réacteur de Gibbs (Reaktoro)*



La version Reaktoro du réacteur de Gibbs est un réacteur isotherme à usage général dans lequel les espèces produits sont déterminées à la volée. L’utilisateur définit les composés réactifs, les éléments actifs et les autres paramètres. Les produits formés dépendent de l’énergie libre de Gibbs (*Gibbs Free Energy*) globale du système, selon les réactifs et les éléments sélectionnés.

###### Guide de configuration et de calcul {#guide-de-configuration-et-de-calcul-4-.unnumbered}

1.  Configurez les connexions du réacteur.

2.  Phases : sélectionnez les phases actives (aqueuse, gazeuse, liquide et minérale) dans la sortie du réacteur. Vous devez sélectionner au moins une phase.

3.  Perte de charge : définissez la perte de charge dans le réacteur.

4.  Base de données des constituants : sélectionnez la base de données de constituants à utiliser.

5.  Paquet de propriétés : sélectionnez le paquet de propriétés à utiliser.

6.  Composés : sélectionnez les composés qui alimenteront le réacteur.

7.  Éléments : sélectionnez les éléments actifs dans le réacteur.

8.  Noms des composés : vous pouvez modifier les correspondances de noms de composés afin de les faire correspondre à des composés précis de la base de données actuellement sélectionnée.

9.  Exécutez le calcul une fois pour obtenir une liste des espèces produits.

10. Retournez dans l’éditeur et associez de nouveau les espèces produits aux composés de DWSIM. Si plusieurs espèces sont associées au même composé, le débit de sortie du composé sera la somme des débits des espèces associées.

11. Exécutez de nouveau le calcul pour obtenir les débits de produits corrects.

