# Opérations unitaires de raffinage

Cette section décrit un ensemble de modèles simplifiés d’opérations unitaires destinés à la conception conceptuelle, à la fermeture des bilans de matière et d’énergie et au criblage technico-économique des raffineries de pétrole. Chaque modèle est un calcul explicite en régime permanent qui rend compte des principaux comportements de rendement, de conversion et de répartition des contaminants de son procédé de référence, sans exiger un ajustement détaillé des paramètres cinétiques. Tous les modèles partagent un vecteur de contaminants commun (soufre, azote, soufre mercaptan, Ni/V/Fe, CCR, asphaltènes, TAN) qui est transporté dans le schéma de procédé par une répartition des pseudo-composés pondérée en masse.

#### Unité de distillation de brut simplifiée (CDU)

##### Aperçu

La **CDU simplifiée** (*Shortcut CDU*) modélise une tour de distillation atmosphérique de brut (éventuellement couplée à une colonne sous vide) comme un ensemble de séparations à points de coupe TBP. L’ analyse du brut d’alimentation est caractérisée par un ensemble de pseudo-composés générés à partir de la courbe TBP globale selon la méthode de Riazi et Daubert . Aucun calcul plateau par plateau n’est effectué; la tour est traitée comme une suite idéalisée de coupes nettes avec un chevauchement spécifié par l’utilisateur et exprimé par une bande d’incertitude du point de coupe.

##### Topologie des courants {#topologie-des-courants-6}







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Entrée du brut | Entrée (matière) | Brut préchauffé (après dessaleur) |
| GPL / gaz incondensables | Sortie (matière) | Fractions légères de tête de tour |
| Naphta | Sortie (matière) | Coupe combinée de naphta léger et lourd |
| Kérosène | Sortie (matière) | Soutirage latéral de kérosène / carburéacteur |
| Diesel | Sortie (matière) | Soutirage latéral de gazole léger et lourd (AGO) |
| RA / fond | Sortie (matière) | Résidu atmosphérique |



##### Répartition par points de coupe

Chaque pseudo-composé $c$ de l’alimentation est affecté à la coupe de produit dont la fenêtre TBP contient sa température normale d’ébullition $T_{b,c}$:


<a id="eq:cdu_cutweight"></a>

\[
w_{c \rightarrow k}
      = \tfrac{1}{2}\!\left[
          \mathrm{erf}\!\left(\frac{T_{b,c} - T_{k-1}}{\sigma\sqrt{2}}\right)
        - \mathrm{erf}\!\left(\frac{T_{b,c} - T_{k}}{\sigma\sqrt{2}}\right)
        \right]\tag{1}
\]


où $T_{k-1}$ et $T_{k}$ sont les points de coupe TBP inférieur et supérieur du produit $k$ et $\sigma$ (K) est l’incertitude du point de coupe. Lorsque $\sigma \rightarrow 0$, [1](#eq:cdu_cutweight) se réduit à une affectation par coupe nette.

Le débit massique d’un produit s’obtient en sommant les fractions de coupe sur tous les pseudo-composés:


<a id="eq:cdu_mprod"></a>

\[
\dot m_k = \sum_{c} w_{c \rightarrow k}\, \dot m_c\tag{2}
\]


##### Répartition des contaminants

Les contaminants (S, N, Ni, V, Fe, CCR, asphaltènes) sont répartis selon des courbes de concentration en fonction du point d’ébullition fournies par l’utilisateur ou, à défaut, avec les corrélations par défaut de Gary, Handwerk & Kaiser . Les métaux et le CCR sont concentrés dans le résidu selon


<a id="eq:cdu_contam"></a>

\[
x_k^{\mathrm{cont}} = f_{\mathrm{cont}}(T_{b,k})\tag{3}
\]


avec une étape de fermeture du bilan de matière qui renormalise la répartition de sorte que la masse totale de contaminants dans tous les produits corresponde à l’alimentation.

#### Réacteur d’hydrodésulfuration (HDS)

##### Aperçu

Le modèle **HDS simplifié** représente un réacteur d’hydrotraitement à lit fixe fonctionnant sur des charges de distillats moyens. La conversion du soufre suit une expression cinétique en loi de puissance d’ordre $n$ avec une dépendance explicite à la pression partielle d’hydrogène , évaluée à la vitesse spatiale horaire du liquide (LHSV). L’élimination de l’azote est calculée en option avec une loi d’Arrhenius indépendante.

##### Topologie des courants {#topologie-des-courants-7}







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Entrée de la charge | Entrée (matière) | Charge d’hydrocarbures |
| H$_2$ d’appoint | Entrée (matière) | Charge d’hydrogène |
| Sortie du produit | Sortie (matière) | Hydrocarbure désulfuré |
| Sortie du gaz acide | Sortie (matière) | H$_2$S + NH$_3$ + H$_2$ n’ayant pas réagi |



##### Cinétique

La vitesse pseudo-homogène de conversion du soufre est


<a id="eq:hds_rate"></a>

\[
r_{\mathrm{S}} = k(T)\, C_{\mathrm{S}}^{\,n}\, P_{\mathrm{H_2}}^{\,m}\tag{4}
\]


avec


<a id="eq:hds_arrhenius"></a>

\[
k(T) = k_0\, \exp\!\left(-\frac{E_a}{R T}\right)\tag{5}
\]


où $n$ est l’ordre de réaction par rapport au soufre (typiquement 1.5–2), $m$ est l’ordre par rapport à la pression partielle d’hydrogène, $k_0$ est le facteur pré-exponentiel, $E_a$ est l’énergie d’activation apparente, $T$ est la température du réacteur et $C_{\mathrm{S}}$ est la concentration massique de soufre dans la phase liquide.

L’intégration de [4](#eq:hds_rate) sur le temps de séjour dans le réacteur $\tau = 1/\mathrm{LHSV}$ pour $n \ne 1$ donne la conversion du soufre:


<a id="eq:hds_conversion"></a>

\[
X_{\mathrm{S}} = 1 - \left[\,1 + (n-1)\, k\, P_{\mathrm{H_2}}^m
          \, C_{\mathrm{S,0}}^{\,n-1}\, \tau\,\right]^{-1/(n-1)}\tag{6}
\]


Le soufre mercaptan est éliminé selon une fraction spécifiée par l’utilisateur $X_{\mathrm{RSH}}$ et le soufre éliminé est ajouté au courant de gaz acide sous forme de H$_2$S.

##### Bilan d’hydrogène

La consommation chimique d’hydrogène est proportionnelle à la masse de soufre et (en option) d’azote éliminés:


<a id="eq:hds_h2cons"></a>

\[
\dot n_{\mathrm{H_2}}^{\mathrm{chem}}
        = \alpha_{\mathrm{S}}\, \dot m_{\mathrm{S,rem}}
        + \alpha_{\mathrm{N}}\, \dot m_{\mathrm{N,rem}}\tag{7}
\]


avec les coefficients stœchiométriques $\alpha_{\mathrm{S}}$ (mol H$_2$ / kg S) et $\alpha_{\mathrm{N}}$ (mol H$_2$ / kg N).

#### Unité de craquage catalytique en lit fluidisé (FCC)

##### Aperçu

Le **FCC simplifié** prend en charge deux méthodes de rendement: une *grille de rendements* empirique ajustée selon la qualité de la charge (CCR) et un modèle simplifié à trois lots de *cinétique de Weekman* . L’unité modélise le couple colonne montante/régénérateur regroupé en un seul volume de conversion fonctionnant à une température, une pression et un rapport catalyseur/huile spécifiés.

##### Topologie des courants {#topologie-des-courants-8}







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Entrée de la charge | Entrée (matière) | Charge de VGO / gazole |
| Gaz sec | Sortie (matière) | Gaz craqué en C$_2^-$ |
| GPL | Sortie (matière) | Coupe riche en oléfines C$_3$–C$_4$ |
| Essence | Sortie (matière) | Essence FCC (domaine du naphta) |
| LCO | Sortie (matière) | Huile de cycle léger |
| Slurry | Sortie (matière) | Huile de cycle lourd / slurry |
| Gaz de combustion | Sortie (matière) | Effluent du régénérateur (CO$_2$, O$_2$, N$_2$) |



##### Cinétique à trois lots de Weekman

La formulation classique à trois lots de Weekman & Nace suit le gazole ($A$), l’essence ($B$) et le coke+gaz ($C$):


<a id="eq:fcc_lumps"></a>

\[
\begin{align}
    A \xrightarrow{k_1} B, \qquad
    A \xrightarrow{k_3} C, \qquad
    B \xrightarrow{k_2} C
    \tag{8}
\end{align}
\]


En supposant un craquage du gazole du second ordre et un surcraquage de l’essence du premier ordre, les bilans des lots le long de la colonne montante sont


<a id="eq:fcc_odes"></a>

\[
\begin{align}
    \frac{\mathrm d A}{\mathrm d\tau} &= -(k_1 + k_3)\, A^2 \\
    \frac{\mathrm d B}{\mathrm d\tau} &= k_1\, A^2 - k_2\, B
    \tag{9}
\end{align}
\]


où $\tau$ est le temps de séjour dans la colonne montante. Toutes les constantes de vitesse sont modulées par une fonction de désactivation du catalyseur $\phi(t_c)$ qui dépend du temps de passage du catalyseur $t_c$ . La conversion $X = 1 - A/A_0$ est obtenue par intégration explicite.

##### Méthode de la grille de rendements

Lorsque la méthode *Slate* est sélectionnée, les rendements des produits $Y_i^0$ à un CCR de référence sont tabulés et corrigés selon le CCR de la charge d’après


<a id="eq:fcc_cokeccr"></a>

\[
Y_{\mathrm{coke}} = Y_{\mathrm{coke}}^0 + \beta_{\mathrm{CCR}}
                        \left(\mathrm{CCR}_{\mathrm{feed}}
                            - \mathrm{CCR}_{\mathrm{ref}}\right)\tag{10}
\]


les autres rendements étant rééquilibrés pour fermer le bilan de matière.

##### Chaleur dégagée dans le régénérateur

La puissance de combustion du coke dans le régénérateur est


<a id="eq:fcc_regenduty"></a>

\[
\dot Q_{\mathrm{regen}} = \dot m_{\mathrm{coke}}\,
                              \Delta H_{\mathrm{coke}}^{\mathrm{comb}}\tag{11}
\]


avec $\Delta H_{\mathrm{coke}}^{\mathrm{comb}}$ une chaleur de combustion du coke modifiable par l’utilisateur (32 500 kJ kg$^{-1}$ par défaut).

#### Hydrocraqueur (HCR)

##### Aperçu

Le **HCR simplifié** convertit le VGO / résidu atmosphérique en fractions légères, naphta, kérosène, diesel et huile non convertie (UCO) selon une conversion cible et une grille de rendements qui est ajustée à mesure que la conversion s’éloigne du point de référence. La consommation d’hydrogène est déduite de la conversion et de la chaleur de réaction.

##### Topologie des courants {#topologie-des-courants-9}







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Entrée de la charge | Entrée (matière) | Charge de VGO / DAO |
| H$_2$ d’appoint | Entrée (matière) | Hydrogène |
| Fractions légères | Sortie (matière) | C$_1$–C$_4$ |
| Naphta | Sortie (matière) | C$_5$–C$_{11}$ |
| Kérosène | Sortie (matière) | C$_{11}$–C$_{14}$ |
| Diesel | Sortie (matière) | C$_{14}$–C$_{20}$ |
| UCO | Sortie (matière) | Huile non convertie |
| Gaz acide | Sortie (matière) | H$_2$S + NH$_3$ + H$_2$ n’ayant pas réagi |



##### Modèle de rendement

À la conversion cible $X$, le rendement de chaque coupe légère est


<a id="eq:hcr_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
         \left( 1 + \gamma_i \left( X - X_{\mathrm{base}} \right) \right)\tag{12}
\]


où $Y_i^{\mathrm{base}}$ est le rendement tabulé à la conversion de référence $X_{\mathrm{base}}$ et $\gamma_i$ est la sensibilité à la conversion. Le rendement en UCO est obtenu par la fermeture du bilan de matière. Le soufre et l’azote sont éliminés selon des fractions spécifiées par l’utilisateur $X_{\mathrm{S}}$ et $X_{\mathrm{N}}$, la masse éliminée étant indiquée sous forme de H$_2$S et de NH$_3$.

##### Chaleur de réaction

L’exothermie nette du réacteur est


<a id="eq:hcr_duty"></a>

\[
\dot Q_{\mathrm{rxn}} = - \dot m_{\mathrm{feed}}\, X\,
                              \Delta H_{\mathrm{conv}}\tag{13}
\]


avec $\Delta H_{\mathrm{conv}}$ l’enthalpie dégagée par kg de gazole converti.

#### Unité de cokéfaction retardée (Delayed Coker)

##### Aperçu

Le **Coker simplifié** modélise un ballon de cokéfaction retardée à une température de sortie de four et une pression de ballon spécifiées. Les rendements en produits sont calculés à partir de corrélations empiriques fondées sur le CCR, selon le style de Gary, Handwerk & Kaiser, avec une répartition explicite du gaz sec parmi le gaz total et du LGO parmi le gazole total.

##### Topologie des courants {#topologie-des-courants-10}







| **Port**            | **Sens**         | **Description**          |
|:--------------------|:-----------------|:-------------------------|
| Entrée de la charge | Entrée (matière) | Résidu sous vide         |
| Gaz sec             | Sortie (matière) | C$_2^-$                |
| GPL                 | Sortie (matière) | C$_3$–C$_4$          |
| Naphta              | Sortie (matière) | Naphta de coker          |
| LGO                 | Sortie (matière) | Gazole léger             |
| HGO                 | Sortie (matière) | Gazole lourd             |
| Sortie du coke      | Sortie (matière) | Coke de pétrole (solide) |



##### Corrélations de rendement

Le rendement en coke est une fonction linéaire du carbone Conradson résiduel (CCR) de la charge:


<a id="eq:coker_cokeyield"></a>

\[
Y_{\mathrm{coke}} = f_{\mathrm{coke}}\,\mathrm{CCR}_{\mathrm{feed}}\tag{14}
\]


Le gaz total et le naphta total sont exprimés par


<a id="eq:coker_gasnph"></a>

\[
\begin{align}
    Y_{\mathrm{gas}} &= a_{\mathrm{gas}}
                     + b_{\mathrm{gas}}\,\mathrm{CCR}_{\mathrm{feed}} \\
    Y_{\mathrm{nph}} &= a_{\mathrm{nph}}
                     + b_{\mathrm{nph}}\,\mathrm{CCR}_{\mathrm{feed}}
    \tag{15}
\end{align}
\]


Le gaz total est réparti en gaz sec et GPL par la fraction $\phi_{\mathrm{dg}}$; le gazole total (obtenu par la fermeture du bilan de matière) est réparti en LGO et HGO par $\phi_{\mathrm{LGO}}$. Les métaux (Ni, V, Fe) sont concentrés quantitativement dans le coke. La puissance du four est $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$.

#### Reformeur catalytique

##### Aperçu

Le **Reformeur simplifié** modélise un reformeur catalytique à lit fixe fonctionnant sur une charge de naphta lourd. Les rendements en produits (H$_2$, fractions légères, reformat) dépendent de la sévérité cible en RON; les coefficients de sensibilité au RON permettent à l’utilisateur de caler le modèle sur une génération de catalyseur particulière (semi-régénératif, cyclique ou CCR).

##### Topologie des courants {#topologie-des-courants-11}







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Entrée de la charge | Entrée (matière) | Naphta lourd hydrotraité |
| H$_2$ riche | Sortie (matière) | Hydrogène gazeux net |
| Fractions légères | Sortie (matière) | C$_1$–C$_4$ |
| Reformat | Sortie (matière) | Produit aromatique à indice d’octane élevé |



##### Corrélation rendement-sévérité

Soit $R$ le RON cible du reformat et $R_{\mathrm{base}}$ la sévérité de référence. Les rendements en produits sont


<a id="eq:reformer_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
        + s_i\,(R - R_{\mathrm{base}}),\qquad i \in \{\mathrm{H_2, LE, Reformate}\}\tag{16}
\]


où $s_i$ est la sensibilité au RON (typiquement $s_{\mathrm{H_2}}>0$, $s_{\mathrm{LE}}>0$, $s_{\mathrm{Reformate}}<0$). La puissance du four est $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$.

#### Traitement aux amines

##### Aperçu

Le **Traitement aux amines simplifié** sépare H$_2$S et CO$_2$ d’un gaz acide à l’aide d’un solvant aqueux d’alcanolamine. Plutôt que de résoudre l’équilibre vapeur–liquide du système réactif H$_2$S/CO$_2$/amine, l’unité utilise des fractions d’élimination spécifiées par l’utilisateur et calées sur des simulations de colonnes rigoureuses ou sur des données d’exploitation.

##### Topologie des courants {#topologie-des-courants-12}







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Entrée du gaz acide | Entrée (matière) | Gaz contenant H$_2$S/CO$_2$ |
| Gaz doux | Sortie (matière) | Gaz traité |
| Gaz acide | Sortie (matière) | Tête du régénérateur (H$_2$S + CO$_2$) |



##### Élimination des composés

Pour chaque composé de gaz acide $i \in \{\mathrm{H_2S, CO_2}\}$,


<a id="eq:amine_removal"></a>

\[
\begin{align}
    \dot n_{i}^{\mathrm{acid}} &= X_i^{\mathrm{rem}}\,
                                  \dot n_{i}^{\mathrm{feed}}\\
    \dot n_{i}^{\mathrm{sweet}} &= (1 - X_i^{\mathrm{rem}})\,
                                   \dot n_{i}^{\mathrm{feed}}
    \tag{17}
\end{align}
\]


Un faible entraînement d’hydrocarbures $\phi_{\mathrm{HC}}$ (fraction molaire des hydrocarbures du gaz doux) est co-absorbé et passe dans le courant de gaz acide. Le débit de circulation d’amine est calculé par


<a id="eq:amine_circ"></a>

\[
\dot V_{\mathrm{amine}} = \lambda\, \dot n_{\mathrm{H_2S}}^{\mathrm{acid}}\tag{18}
\]


où $\lambda$ est la circulation d’amine spécifiée par l’utilisateur (L de solution d’amine par mole de H$_2$S absorbé, typiquement 25–50 pour la MDEA).

#### Unité de récupération du soufre Claus

##### Aperçu

Le **Claus simplifié** modélise une unité Claus modifiée à deux ou trois étages comme un réacteur de conversion regroupé. L’unité prend du gaz acide (H$_2$S + CO$_2$, typiquement issu du régénérateur d’amine) et convertit H$_2$S en soufre élémentaire à une fraction de récupération spécifiée qui reflète les limitations globales d’équilibre et de cinétique des réacteurs et condenseurs Claus.

##### Topologie des courants {#topologie-des-courants-13}







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Entrée du gaz acide | Entrée (matière) | Charge riche en H$_2$S |
| Sortie du soufre | Sortie (matière) | Soufre élémentaire (substitut S$_n$) |
| Sortie du gaz de queue | Sortie (matière) | H$_2$S non converti + SO$_2$ + inertes |
| Chaleur perdue | Sortie (énergie) | Puissance du générateur de vapeur |



##### Stœchiométrie des réactions

La réaction globale de Claus est


<a id="eq:claus_overall"></a>

\[
3\,\mathrm{H_2S} + \tfrac{3}{2}\,\mathrm{O_2}
        \rightarrow \tfrac{3}{n}\,\mathrm{S}_n + 3\,\mathrm{H_2O}\tag{19}
\]


Les moles de H$_2$S ayant réagi sont


<a id="eq:claus_hsrxn"></a>

\[
\dot n_{\mathrm{H_2S}}^{\mathrm{rxn}} = X_{\mathrm{rec}}\,
                                            \dot n_{\mathrm{H_2S}}^{\mathrm{feed}}\tag{20}
\]


où $X_{\mathrm{rec}}$ est la fraction de récupération du soufre (typiquement 0.95–0.99). Le soufre produit est indiqué avec un substitut du soufre élémentaire choisi par l’utilisateur (S$_1$ par défaut).

##### Chaleur perdue

La réaction dégage une chaleur réglable par l’utilisateur par mole de H$_2$S ayant réagi $\Delta H_{\mathrm{rxn}}$ (220 kJ/mol par défaut):


<a id="eq:claus_whb"></a>

\[
\dot Q_{\mathrm{WHB}} = \dot n_{\mathrm{H_2S}}^{\mathrm{rxn}}\,
                             \Delta H_{\mathrm{rxn}}\tag{21}
\]


#### Mélangeur de produits

##### Aperçu

Le **Mélangeur de produits** (*Product Blender*) regroupe plusieurs entrées de courants de matière en une seule sortie, en agrégeant la masse, l’énergie, la composition et la charge de contaminants. Il est le plus souvent utilisé en amont d’un réservoir de stockage ou pour former une charge hors site combinée dans les fermetures de schémas de procédé TEA/LCA.

##### Topologie des courants {#topologie-des-courants-14}

Le mélangeur a un nombre variable de ports d’entrée ($n_{\mathrm{inlets}} \ge 2$) et une seule sortie.

##### Équations de mélange

La masse et l’enthalpie de sortie suivent de simples conservations:


<a id="eq:blender_mass"></a>

\[
\begin{align}
    \dot m_{\mathrm{out}} &= \sum_{j=1}^{n_{\mathrm{inlets}}} \dot m_j \\
    \dot H_{\mathrm{out}} &= \sum_{j=1}^{n_{\mathrm{inlets}}} \dot H_j
    \tag{22}
\end{align}
\]


La pression de sortie est soit


<a id="eq:blender_pressure"></a>

\[
\begin{align}
    P_{\mathrm{out}} &= \min_{j}\, P_j
        \qquad\text{(mode \textit{Min}, conservative)} \\
    P_{\mathrm{out}} &= \frac{\sum_j \dot m_j\, P_j}{\sum_j \dot m_j}
        \qquad\text{(mode \textit{Average}, mass-weighted)}
    \tag{23}
\end{align}
\]


La température de sortie est la moyenne des températures d’entrée pondérée par le débit massique. Les concentrations de contaminants du mélange sont pondérées en masse:


<a id="eq:blender_contam"></a>

\[
x_{\mathrm{out}}^{\mathrm{cont}}
        = \frac{\displaystyle\sum_{j} \dot m_j\, x_j^{\mathrm{cont}}}
               {\displaystyle\sum_{j} \dot m_j}\tag{24}
\]


##### Mélange d’indices d’octane et de RVP

Lorsqu’un pool d’essence est mélangé, le mélangeur peut aussi estimer les indices d’octane et la pression de vapeur Reid (RVP) du produit à partir des valeurs par entrée, selon les corrélations de Gary et Handwerk (chapitre 12). Chaque entrée $j$ porte un indice d’octane recherche $r_j$, un indice d’octane moteur $m_j$, une RVP et les teneurs en oléfines et en aromatiques $O_j$, $A_j$ (% vol). Les valeurs sont lues dans les propriétés supplémentaires du courant d’entrée (`RON`, `MON`, `RVP` en Pa, `OlefinsVolPct`, `AromaticsVolPct`) lorsqu’elles sont présentes, et dans la configuration par port sinon. Une entrée sans valeur est laissée en dehors de ce mélange, et la part du pool qu’elle représente est indiquée comme non couverte. Lorsqu’aucun MON n’est donné, $m_j = r_j$ est supposé. Lorsqu’aucune teneur en aromatiques n’est donnée et que l’entrée porte des données PNA, la fraction massique d’aromatiques de la charge est utilisée.

Les fractions du mélange $f_j$ sont les débits volumiques d’entrée aux conditions du courant (base *Volume*, la valeur par défaut) ou les débits massiques d’entrée (base *Massique*); la base volumique se replie sur la masse lorsqu’un débit volumique n’est pas disponible. Avec des barres qui désignent des moyennes pondérées par les fractions, $\bar r = \sum_j f_j r_j$, $\bar m = \sum_j f_j m_j$, $\overline{rs} = \sum_j f_j r_j s_j$ et ainsi de suite, où $s_j = r_j - m_j$ est la sensibilité, les méthodes d’octane sont:

- *Linéaire*: $R = \bar r$, $M = \bar m$.

- *Ethyl* (méthode d’interaction Ethyl RT-70):


<a id="eq:blender_ethyl"></a>

\[
\begin{align}
          R &= \bar r + a_1 \left(\bar r\,\bar s - \overline{rs}\right)
                      + a_2 \left(\bar O^2 - \overline{O^2}\right)
                      + a_3 \left(\bar A^2 - \overline{A^2}\right) \
          M &= \bar m + b_1 \left(\bar m\,\bar s - \overline{ms}\right)
                      + b_2 \left(\bar O^2 - \overline{O^2}\right)
                      + b_3 \left[\frac{\bar A^2 - \overline{A^2}}{100}\right]^2
          \tag{25}
  \end{align}
\]


  avec $a_1 = 0.03324$, $a_2 = 0.00085$, $a_3 = 0$, $b_1 = 0.04285$, $b_2 = 0.00066$ et $b_3 = -0.00632$.

- *Coefficients utilisateur*: équation [25](#eq:blender_ethyl) avec les six coefficients saisis par l’utilisateur (ils prennent par défaut le jeu publié).

L’indice antidétonant $(R + M)/2$, la sensibilité $R - M$ et les moyennes linéaires sont indiqués avec les valeurs du mélange.

Les méthodes de RVP sont *Linéaire*, $\mathrm{RVP} = \sum_j f_j\,
\mathrm{RVP}_j$, et *Indice Chevron*, qui mélange linéairement l’indice de mélange Chevron $\mathrm{RVPBI} = \mathrm{RVP}^{1.25}$:


<a id="eq:blender_rvp"></a>

\[
\mathrm{RVP}_{\mathrm{blend}}
        = \left(\sum_j f_j\, \mathrm{RVP}_j^{1.25}\right)^{1/1.25}\tag{26}
\]


La loi de puissance est invariante d’échelle, de sorte que l’unité de pression n’a pas d’importance.

Les RON, MON, oléfines, aromatiques et RVP du mélange sont écrits dans les propriétés supplémentaires du courant de sortie sous les mêmes clés, de sorte qu’un mélangeur en aval les reprend automatiquement.

#### Unité d’isomérisation

##### Aperçu

L’unité **Isomérisation simplifiée** convertit le naphta léger de distillation directe (C$_5$–C$_6$) en un isomérat à indice d’octane élevé par réarrangement des paraffines $n$ en iso-paraffines sur un catalyseur Pt/Al$_2$O$_3$-Cl ou zéolithique. Les rendements sont paramétrés en fonction de la hausse d’octane entre le RON de la charge et le RON de l’isomérat.

##### Topologie des courants {#topologie-des-courants-15}







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Entrée de la charge | Entrée (matière) | Naphta léger de distillation directe |
| Isomérat | Sortie (matière) | Produit iC$_5$/iC$_6$ à indice d’octane élevé |
| Fractions légères | Sortie (matière) | Sous-produits C$_1$–C$_4$ |



##### Modèle de rendement

Soit $R_{\mathrm{iso}}$ et $R_{\mathrm{feed}}$ le RON de l’isomérat et de la charge. Les rendements sont


<a id="eq:isom_yield"></a>

\[
Y_i = Y_i^{\mathrm{base}}
        + s_i\,(R_{\mathrm{iso}} - R_{\mathrm{feed}}),\qquad i \in
        \{\mathrm{Isomerate, LightEnds}\}\tag{27}
\]


La puissance du four est $\dot Q = h_{\mathrm{heater}}\, \dot m_{\mathrm{feed}}$. Le soufre et l’azote de la charge se répartissent entre les produits selon des fractions spécifiées par l’utilisateur ($\mathrm{SFrac}_{\mathrm{iso}}$, $\mathrm{SFrac}_{\mathrm{LE}}$, $\mathrm{NFrac}_{\mathrm{iso}}$, $\mathrm{NFrac}_{\mathrm{LE}}$).

#### Unité d’alkylation

##### Aperçu

L’unité **Alkylation simplifiée** modélise l’alkylation catalysée par un acide de l’isobutane avec des oléfines légères (propylène et butènes) pour produire un alkylat à indice d’octane élevé et à faible teneur en soufre. Le modèle est un calcul de rendement regroupé de conversion des oléfines à une température de réacteur, une pression, un rapport molaire iC$_4$/oléfines et une conversion des oléfines spécifiés.

##### Topologie des courants {#topologie-des-courants-16}







| **Port** | **Sens** | **Description** |
|:---|:---|:---|
| Charge d’oléfines | Entrée (matière) | Coupe propylène / butylène |
| Charge d’iC$_4$ | Entrée (matière) | Isobutane (frais + recyclé) |
| Alkylat | Sortie (matière) | Alkylat à indice d’octane élevé |
| Purge | Sortie (matière) | Purge de nC$_4$ + fractions lourdes |
| Puissance de refroidissement | Sortie (énergie) | Puissance d’évacuation de la chaleur du réacteur |



##### Rendement et puissance

Soit $\dot m_{\mathrm{ol}}$ le débit massique d’oléfines et $X_{\mathrm{ol}}$ la conversion des oléfines. La masse d’alkylat est


<a id="eq:alk_mass"></a>

\[
\dot m_{\mathrm{alk}} = y_{\mathrm{alk}}\, X_{\mathrm{ol}}\,
                            \dot m_{\mathrm{ol}}\tag{28}
\]


où $y_{\mathrm{alk}}$ (typiquement 1.7–2.2) est le rendement en alkylat par kg d’oléfines ayant réagi. Les oléfines n’ayant pas réagi plus tout nC$_4$ qui passe à la purge forment le courant de purge. L’exothermie du réacteur est


<a id="eq:alk_duty"></a>

\[
\dot Q_{\mathrm{cool}} = -\, X_{\mathrm{ol}}\, \dot m_{\mathrm{ol}}\,
                              \Delta H_{\mathrm{alk}}\tag{29}
\]


avec $\Delta H_{\mathrm{alk}}$ la chaleur dégagée par kg d’oléfines ayant réagi (typiquement 1350–1500 kJ kg$^{-1}$).

#### Vecteur de contaminants commun

Tous les blocs de raffinage ci-dessus portent et mettent à jour un **vecteur de contaminants commun** qui accompagne chaque courant de matière:







| **Propriété**                         | **Symbole**           | **Unité**    |
|:--------------------------------------|:----------------------|:-------------|
| Soufre total                          | $x_{\mathrm{S}}$    | % massique   |
| Azote total                           | $x_{\mathrm{N}}$    | % massique   |
| Soufre mercaptan                      | $x_{\mathrm{RSH}}$  | % massique   |
| Nickel                                | $x_{\mathrm{Ni}}$   | ppm massique |
| Vanadium                              | $x_{\mathrm{V}}$    | ppm massique |
| Fer                                   | $x_{\mathrm{Fe}}$   | ppm massique |
| Carbone Conradson                     | $x_{\mathrm{CCR}}$  | % massique   |
| Asphaltènes (insolubles dans C$_7$) | $x_{\mathrm{asph}}$ | % massique   |
| Indice d’acide total                  | $\mathrm{TAN}$      | mg KOH/g     |



Dans toute opération unitaire, le vecteur de contaminants du courant de sortie est calculé par une répartition pondérée en masse avec des fractions de séparation modifiables par l’utilisateur ou par défaut; les contaminants éliminés (par ex. le soufre qui passe en H$_2$S) sont convertis en substitut moléculaire correspondant et indiqués dans le courant de sous-produit.

#### Modulation des rendements selon les PNA {#sec:refining_pna}

En plus du vecteur de contaminants, chaque pseudo-composé peut porter un triplet de composition paraffines / naphtènes / aromatiques (PNA) $(x_{\mathrm{P}}, x_{\mathrm{N}}, x_{\mathrm{A}})$ estimé à la caractérisation à partir de la courbe TBP et de la densité relative globale (voir la section de caractérisation du pétrole) ou imposé par l’utilisateur. La composition PNA moyenne de la charge est agrégée comme une moyenne pondérée en masse sur les pseudo-composés de la charge qui ont un triplet PNA défini:


<a id="eq:pna_agg"></a>

\[
\bar{x}_{i} \;=\;
        \frac{\displaystyle\sum_{c \in \mathcal{C}_{\mathrm{PF}}}
              \dot m_{c}\, x_{i,c}}
             {\displaystyle\sum_{c \in \mathcal{C}_{\mathrm{PF}}} \dot m_{c}},
        \qquad i \in \{\mathrm{P}, \mathrm{N}, \mathrm{A}\}\tag{30}
\]


où $\mathcal{C}_{\mathrm{PF}}$ est l’ensemble des pseudo-composés de fractions pétrolières pour lesquels au moins l’un des $x_{\mathrm{P}},\,x_{\mathrm{N}},\,
x_{\mathrm{A}}$ est défini. Lorsque $\mathcal{C}_{\mathrm{PF}} = \varnothing$, le mécanisme PNA est inactif et des rendements par défaut (indépendants des PNA) sont utilisés. Les triplets sont renormalisés pour que leur somme vaille un avant utilisation. Le triplet PNA de la charge est indiqué par chaque opération unitaire sensible aux PNA (propriétés de sortie `Feed xP`, `Feed xN`, `Feed xA`).

Chaque unité sensible aux PNA applique une modulation multiplicative de la forme


<a id="eq:pna_mod"></a>

\[
y'_{j} \;=\; y_{j}\,\bigl(1 + \alpha_{j}\,(\bar{x}_{i} - \bar{x}^{\mathrm{ref}}_{i})\bigr),
    \qquad
    \bar{x}^{\mathrm{ref}}_{i} \;\text{user-configurable}\tag{31}
\]


à un rendement ou à une consommation de base $y_{j}$ (le jeu de rendements modulés étant renormalisé lorsque $j$ indexe une grille de produits complète). Le coefficient de sensibilité $\alpha_{j}$ et la fraction PNA de référence $\bar{x}^{\mathrm{ref}}_{i}$ sont des paramètres de configuration propres à chaque unité. Le comportement de chaque bloc en fonction des PNA est résumé ci-dessous:







| **Unité** | **Effet des PNA de la charge** |
|:---|:---|
| Reformeur | Les rendements en H$_2$ et en fractions légères varient avec $(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}})$, de sorte que les naphtas riches en paraffines se déshydrocyclisent en aromatiques et dégagent du H$_2$ et du gaz. |
| Isomérisation | Les aromatiques sont inertes dans l’isomérisation C$_5$/C$_6$; une fraction aromatique supérieure à $\bar{x}^{\mathrm{ref}}_{\mathrm{A}}$ pénalise linéairement le rendement en isomérat et augmente l’entraînement de fractions légères. |
| FCC | La conversion cible dans la colonne montante est mise à l’échelle par $(1 + \alpha_{X}(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}}))$ (les gazoles riches en paraffines craquent plus facilement); le rendement en coke est majoré de $(1 + \alpha_{\mathrm{coke}}(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}}))$ par rapport à la base déterminée par le CCR. |
| HCR | La conversion par passe est accélérée par les paraffines par $(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}})$; la consommation chimique de H$_2$ par kg de charge est accélérée par les aromatiques par $(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}})$ pour tenir compte de la saturation des cycles. |
| HDS | Un terme de saturation des aromatiques ajoute $\dot m_{\mathrm{feed}}\,\bar{x}_{\mathrm{A}}\,f_{\mathrm{sat}}\,(\mathrm{H}_2/\mathrm{kg~Ar})$ à la demande d’hydrogène calculée à partir de la cinétique HDS/HDN du soufre et de l’azote. |
| Coker | Le rendement en coke est majoré de $(1 + \alpha_{\mathrm{coke}}(\bar{x}_{\mathrm{A}} - \bar{x}^{\mathrm{ref}}_{\mathrm{A}}))$ au-delà de l’ancrage du CCR; les rendements en gaz et en naphta sont majorés de $(1 + \alpha_{\mathrm{gas}}(\bar{x}_{\mathrm{P}} - \bar{x}^{\mathrm{ref}}_{\mathrm{P}}))$. Les rendements sont renormalisés de sorte que $\sum_j y_j + y_{\mathrm{coke}} = 1$. |



La prise en compte des PNA peut être désactivée par unité au moyen de l’indicateur `UseFeedPNA`; elle est aussi inactive chaque fois que la charge n’a pas de données PNA associées, ce qui rend la corrélation strictement additive par rapport aux grilles de rendements de base.

#### Hypothèses et limites communes

1.  **Régime permanent.** Tous les blocs sont résolus comme des modèles de conservation en régime permanent; aucun inventaire dynamique ni effet de démarrage n’est pris en compte.

2.  **Volume de conversion regroupé.** Les réacteurs sont traités comme un seul lot; les profils de température, de pression ou de composition à l’intérieur du réacteur ne sont pas résolus. La LHSV et le temps de séjour n’interviennent que par leur effet intégré sur la conversion globale.

3.  **Base de pseudo-composés.** Les courants d’alimentation sont caractérisés avec le mécanisme standard de pseudo-composés de DWSIM; la précision du modèle dépend donc de la qualité de l’analyse de la charge (courbe TBP, soufre global, azote, CCR, métaux).

4.  **Pas d’équilibre liquide-vapeur détaillé pour les systèmes réactifs.** Les systèmes réactifs (amine, Claus) sont modélisés par des fractions d’élimination / de récupération calées par l’utilisateur plutôt que par un équilibre liquide-vapeur réactif rigoureux. Cela est adapté à la conception conceptuelle mais doit être vérifié par des simulations rigoureuses de colonnes et de réacteurs avant l’ingénierie de détail.

5.  **Les fractions de séparation des contaminants sont des données de l’utilisateur.** Les coefficients de répartition par défaut sont indicatifs seulement et doivent être calés sur des données d’exploitation pour chaque raffinerie.

6.  **Fermeture du bilan d’énergie.** Les exothermies et endothermies des réacteurs sont renvoyées sous forme de courants latéraux (ports d’énergie ou résultats de puissance). L’ utilisateur est responsable de placer les courants d’utilités correspondants (four, refroidisseur, générateur de vapeur) dans le schéma de procédé pour fermer le bilan thermique global.

#### Procédure de résolution numérique

Toutes les opérations unitaires de raffinage suivent le même schéma de calcul explicite:

1.  Résoudre les courants de matière et d’énergie d’entrée connectés; lire la température, la pression, la composition et le vecteur de contaminants.

2.  Initialiser la liste de pseudo-composés à partir de la collection `SelectedCompounds` de la charge.

3.  Évaluer les équations de conversion / de rendement de l’unité en fonction des conditions de fonctionnement configurées ([6](#eq:hds_conversion), [8](#eq:fcc_lumps), [12](#eq:hcr_yield), [16](#eq:reformer_yield), [20](#eq:claus_hsrxn), etc.).

4.  Répartir la masse de la charge entre les courants de sortie; fermer le bilan de matière en ajustant le courant de résidu / UCO / purge.

5.  Mettre à jour le vecteur de contaminants de chaque sortie en appliquant les fractions de séparation spécifiées par l’utilisateur et en tenant compte des contaminants convertis dans le réacteur (S $\rightarrow$ H$_2$S, N $\rightarrow$ NH$_3$, S $\rightarrow$ S$_n$).

6.  Fixer la température et la pression des courants de sortie; lorsqu’elles ne sont pas spécifiées indépendamment, la température de sortie est calculée par un flash $(P, H)$ qui reflète l’exothermie du réacteur.

7.  Écrire les puissances du bilan d’énergie dans tout courant d’énergie de sortie connecté (four, refroidisseur, chaudière de récupération).

8.  Rassembler les indicateurs clés de performance de chaque unité (conversion, sévérité, récupération, CCR, RON) dans l’objet de résultats pour les afficher dans l’éditeur et pour une utilisation en aval par TEA / LCA.

Aucune itération n’est nécessaire pour les modèles simplifiés de raffinage; toutes les équations admettent une évaluation explicite sous forme fermée ou en une seule passe à partir des conditions du courant d’entrée et des paramètres de configuration.

#### Déroulement d’utilisation typique

1.  Construisez l’analyse du brut en ajoutant des pseudo-composés à partir d’une courbe TBP (voir *Caractériser l’analyse du brut* dans le menu Outils principal) et réglez les propriétés globales des contaminants du courant de matière d’alimentation.

2.  Déposez la *CDU simplifiée* (*Shortcut CDU*) dans le schéma de procédé et connectez la charge de brut; vérifiez que les coupes de produits ferment le bilan de matière de la charge et la répartition des contaminants.

3.  Construisez la raffinerie en aval en enchaînant les autres opérations unitaires de raffinage (HDS, FCC, HCR, Coker, Reformeur, Isomérisation, Alkylation) aux coupes de la CDU selon les besoins.

4.  Connectez un *Traitement aux amines* à tout courant de gaz acide qui exige l’élimination de H$_2$S, et dirigez le gaz acide vers l’*unité Claus*.

5.  Utilisez des *Mélangeurs de produits* pour regrouper des courants en pools d’essence, de diesel et de fioul avant le stockage.

6.  Examinez l’onglet **Résultats** (*Results*) de chaque unité pour les récapitulatifs de conversion, de rendement, de sévérité et de vecteur de contaminants, puis transmettez les qualités de pool obtenues aux extensions TEA / LCA de DWSIM pour l’évaluation économique et environnementale.

