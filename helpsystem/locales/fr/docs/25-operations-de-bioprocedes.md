# Opérations de bioprocédés

Cette section regroupe les opérations unitaires orientées bioprocédés ajoutées à DWSIM pour prendre en charge les flux de travail de bioraffinerie, de fermentation et de produits biologiques. Ensemble, elles permettent de modéliser de bout en bout trois chaînes de procédé représentatives : (i) l’éthanol de deuxième génération / le carburant d’aviation durable (prétraitement → hydrolyse enzymatique → fermentation → centrifugeuse → UF/DF → distillation) ; (ii) la fabrication de protéines recombinantes et d’enzymes (fermentation → centrifugeuse → lyse → UF/DF → chromatographie → cristallisation) ; et (iii) le gaz naturel renouvelable (digesteur anaérobie → épurateur de biogaz). Les unités réactives partagent un modèle commun de bilan thermique (isotherme / adiabatique / température de sortie définie) et publient la puissance thermique nette dans le courant d’énergie de puissance thermique associé.

#### Prétraitement de la biomasse

###### Vue d’ensemble {#vue-densemble-13-.unnumbered}

Le bloc de prétraitement convertit une suspension lignocellulosique (cellulose + hémicellulose + lignine) en une suspension prétraitée adaptée à l’hydrolyse enzymatique en aval ou à la fermentation directe. Quatre technologies sont sélectionnables avec le paramètre **Technologie** (*Technology*) : acide dilué, explosion à la vapeur, alcalin et organosolv. La sélection de l’une d’elles précharge un jeu typique de fractions de conversion que l’utilisateur peut modifier.

###### Réactions et stœchiométrie {#réactions-et-stœchiométrie-.unnumbered}

- **Cellulose → Glucose** (hydrolyse) : $(C_{6}H_{10}O_{5})_{n}+n\,H_{2}O\rightarrow n\,C_{6}H_{12}O_{6}$ , 1.111 g de glucose par g de cellulose consommée.

- **Glucose → HMF** (déshydratation) : C $_{6}$ H $_{12}$ O $_{6}\rightarrow$ C $_{6}$ H $_{6}$ O $_{3}+3\,H_{2}O$ , un inhibiteur furanique.

- **Hémicellulose → Xylose** : $(C_{5}H_{8}O_{4})_{n}+n\,H_{2}O\rightarrow n\,C_{5}H_{10}O_{5}$ , 1.136 g de xylose par g de xylane.

- **Xylose → Furfural** : C $_{5}$ H $_{10}$ O $_{5}\rightarrow$ C $_{5}$ H $_{4}$ O $_{2}+3\,H_{2}O$ .

- **Libération d’acide acétique** : proportionnelle à l’hémicellulose consommée, par le paramètre Acetic Acid Yield on Hemi (rendement en acide acétique sur l’hémicellulose, par défaut 0.12 g/g).

- **Solubilisation de la lignine** : une fraction de la lignine, définie par l’utilisateur, est convertie en un pseudo-composé de lignine soluble.

###### Ports {#ports-2-.unnumbered}

- **Biomass Slurry (entrée)** : lignocellulose en suspension dans l’eau.

- **Pretreated Slurry (sortie)** : sucres, inhibiteurs, solides résiduels et lignine soluble.

###### Paramètres d’entrée {#paramètres-dentrée-13-.unnumbered}

- **Général** : Technology, Severity log R $_{0}$ , temps de séjour, Solids Loading, température de sortie (facultative).

- **Rôles des composés** : cellulose, hémicellulose, lignine, glucose, xylose, HMF, furfural, acide acétique, eau, lignine soluble.

- **Fractions de conversion** (0–1) : cellulose → glucose, glucose → HMF, hémicellulose → xylose, xylose → furfural, solubilisation de la lignine, rendement en acide acétique sur l’hémicellulose.

###### Résultats {#résultats-8-.unnumbered}

- Débits massiques (kg/s) de cellulose et d’hémicellulose consommées, de lignine solubilisée, et de glucose, de xylose, de HMF, de furfural et d’acide acétique produits.

###### Remarques pratiques {#remarques-pratiques-.unnumbered}

- Les fractions de conversion du prétraitement sont associées à la technologie sélectionnée ; les préréglages alcalin et organosolv favorisent l’élimination de la lignine plutôt que la libération des sucres, tandis que l’acide dilué maximise la récupération du xylose (au prix d’une plus forte production de furfural).

- Un faible rendement en HMF/furfural est souhaitable, car ces inhibiteurs freinent la croissance microbienne en aval ; ils sont rapportés explicitement afin que le modèle du fermenteur puisse en tenir compte (p. ex. au moyen d’une expression cinétique UserScript dans le bioréacteur).

#### Bioréacteur

###### Vue d’ensemble {#vue-densemble-14-.unnumbered}

Le bioréacteur modélise un système de culture microbienne dans lequel la biomasse (les cellules) croît sur un substrat limitant et, en option, produit un ou plusieurs produits métaboliques. Contrairement aux réacteurs chimiques décrits plus haut, le bioréacteur ne s’appuie pas sur les réactions définies dans le gestionnaire de réactions du schéma de procédé. Il utilise à la place des expressions cinétiques de la famille de Monod, associées à des rôles de composés choisis par l’utilisateur (biomasse, substrat, produit, O $_{2}$ , CO $_{2}$ , source d’azote, eau), pour calculer la croissance cellulaire, la consommation de substrat, la formation de produit et, pour les cultures aérobies, la consommation d’oxygène et le dégagement de dioxyde de carbone.

Le bioréacteur prend en charge trois modes de fonctionnement :

- **Continu** (*Continuous*) : chémostat en régime permanent avec des débits d’alimentation et de sortie du bouillon constants.

- **Discontinu** (*Batch*) : représente un réacteur discontinu par un régime permanent moyenné sur le cycle pour le schéma de procédé environnant. Les bilans microbiens sont intégrés à partir des concentrations d’entrée en substrat et en biomasse sur la *Durée du lot* $t_{b}$ spécifiée par l’utilisateur ; les concentrations finales $S(t_{b}),\,X(t_{b}),\,P(t_{b})$ sont écrites dans la sortie du bouillon, et le débit volumique équivalent vu par le schéma de procédé est $Q_{eff}=V/t_{b}$ (une charge de volume V traitée toutes les $t_{b}$ secondes). Les débits massiques du courant d’entrée sont mis à l’échelle par $Q_{eff}/Q_{in}$ afin que l’entrée moyennée sur le cycle corresponde à $Q_{eff}$ ; un avertissement est émis lorsque $Q_{in}$ du courant amont diffère de $V/t_{b}$ de plus de 5 %.

- **Discontinu alimenté** (*Fed-Batch*) : même représentation en régime permanent moyenné sur le cycle que le mode discontinu dans ce modèle simplifié : le réacteur reçoit le substrat en continu, se remplit jusqu’au volume utile $V$ pendant $t_{b}$ , puis est vidangé à la fin. Le débit équivalent vu par le schéma de procédé est de nouveau $Q_{eff}=V/t_{b}$ . Un traitement rigoureux de la montée en volume (avec dilution des concentrations) n’est pas encore implémenté.

###### Modèles cinétiques {#modèles-cinétiques-.unnumbered}

Le taux de croissance spécifique $\mu$ (1/h) peut être décrit par l’une des expressions suivantes :

- **Monod** : $\mu=\mu_{max}\,S/(K_{s}+S)$ .

- **Contois** : $\mu=\mu_{max}\,S/(K_{s}\,X+S)$ , où la constante de saturation varie avec la concentration en biomasse ; utile pour les cultures denses.

- **Moser** : $\mu=\mu_{max}\,S^{n}/(K_{s}+S^{n})$ , une généralisation de Monod avec l’exposant $n$ .

- **Haldane** : $\mu=\mu_{max}\,S/(K_{s}+S+S^{2}/K_{i})$ , qui inclut l’inhibition par le substrat au moyen de $K_{i}$ .

- **Script utilisateur** (*User Script*) : évalue un script IronPython à chaque pas d’intégration ; le script reçoit les valeurs courantes de $X$ , $S$ , $P$ , $T$ , $p$ et doit renvoyer le taux de croissance spécifique $\mu$ (1/s). Cela permet d’utiliser des modèles arbitraires (Luedeking–Piret, Andrews, limitation par plusieurs substrats, etc.). Les variables Python suivantes sont disponibles dans le contexte du script :

- `S` : concentration en substrat (g/L)

- `X` : concentration en biomasse (g/L)

- `Px` : concentration en produit (g/L)

- `T` : température (K)

- `P` : pression (Pa)

- `mu_max` : taux de croissance spécifique maximal (1/s)

- `Ks` : constante de saturation (g/L)

- `Ki` : constante d’inhibition (g/L)

- `reactor` : référence à l’objet bioréacteur

- `Flowsheet` : référence à l’objet schéma de procédé

Le script doit affecter à la variable `mu` le taux de croissance spécifique calculé, en unités 1/s.

###### Bilans de matière {#bilans-de-matière-.unnumbered}

Le modèle non structuré intègre le système d’EDO suivant :



\[
\begin{align*}
\frac{dX}{dt} & =\mu X-k_{d}X-\frac{F_{out}}{V}X\\
\frac{dS}{dt} & =-\frac{\mu X}{Y_{x/s}}-m_{s}X+\frac{F_{in}}{V}\bigl(S_{in}-S\bigr)\\
\frac{dP}{dt} & =Y_{p/s}\frac{\mu X}{Y_{x/s}}-\frac{F_{out}}{V}P
\end{align*}
\]


où $X$ , $S$ et $P$ sont les concentrations en biomasse, en substrat et en produit (g/L), $Y_{x/s}$ et $Y_{p/s}$ sont des coefficients de rendement (g/g), $m_{s}$ est le coefficient de maintenance (g/g/h), $k_{d}$ est le taux de mortalité endogène (1/h) et $V$ est le volume utile (m $^{3}$ ).

###### Fonctionnement aérobie et échange gazeux {#fonctionnement-aérobie-et-échange-gazeux-.unnumbered}

Lorsque l’indicateur **Aérobie** (*Aerobic*) est activé, le bioréacteur ferme automatiquement le bilan élémentaire (C/H/O/N) de la stœchiométrie de croissance à partir des formules des composés affectés à la biomasse, au substrat, à l’oxygène, au dioxyde de carbone, à la source d’azote et à l’eau. La réaction de croissance est écrite sous la forme généralisée



\[
\mathrm{Substrate}+a\,\mathrm{O_{2}}+b\,\mathrm{NH_{3}}\;\longrightarrow\;Y_{x/s}\,\mathrm{Biomass}+Y_{p/s}\,\mathrm{Product}+c\,\mathrm{CO_{2}}+d\,\mathrm{H_{2}O}
\]


et les coefficients $a$ , $b$ , $c$ , $d$ sont résolus à partir des quatre bilans élémentaires. À partir de ceux-ci, le modèle fournit :

- **Vitesse de consommation d’oxygène (OUR)**, g O $_{2}$ /L/h

- **Vitesse de dégagement de dioxyde de carbone (CER)**, g CO $_{2}$ /L/h

- **Quotient respiratoire** $RQ=CER/OUR$ (mol/mol)

Le coefficient volumique de transfert d’oxygène $k_{L}a$ (1/h) sert à vérifier que l’OUR spécifiée est soutenable à la saturation en oxygène dissous supposée ; si ce n’est pas le cas, le taux de croissance est plafonné par le transfert maximal d’oxygène.

###### Fonctionnement anaérobie {#fonctionnement-anaérobie-.unnumbered}

Lorsque l’indicateur **Aérobie** est désactivé, la consommation d’oxygène est forcée à zéro et le bilan élémentaire est résolu sous forme fermentaire : avec $a=0$ , le bilan d’oxygène se ferme par le coefficient de l’eau $d$ , qui peut devenir négatif lorsque le substrat est plus oxydé que nécessaire pour fournir le CO $_{2}$ , la biomasse et les produits supposés (c’est-à-dire que l’eau est consommée nette, à la manière de Buswell). Le bilan d’hydrogène n’est plus imposé strictement, car l’hydrogène quitte le réacteur implicitement sous forme de produits réduits non modélisés (H $_{2}$ , acides gras volatils, alcools) ; pour que le bilan reste fermé, l’utilisateur doit configurer le composé **Produit** et le rendement **Y $_{p/s}$** de façon cohérente avec la fermentation visée (p. ex.  éthanol avec Y $_{p/s}\approx0.51$ g/g pour le glucose). En mode anaérobie, le terme de chaleur métabolique est mis à zéro, car la plus grande partie de l’enthalpie de combustion est emportée par les produits réduits.

###### Courants de sortie {#courants-de-sortie-.unnumbered}

Le bioréacteur dispose de deux sorties de matière :

- **Broth Outlet** (port 0, latéral) : transporte la phase liquide principale : substrat résiduel, biomasse, produit, eau et source d’azote dissoute.

- **Offgas Outlet** (port 1, en tête) : transporte les espèces volatiles : le CO $_{2}$ produit par le métabolisme et, en mode aérobie, l’oxygène qui n’a pas été consommé. Le port de gaz de sortie est facultatif ; si aucun courant n’y est connecté, ces composants restent dans le dictionnaire du bouillon mais ne sont pas écrits en aval.

###### Bilan thermique {#bilan-thermique-.unnumbered}

Les fermentations sont exothermiques : dans les cultures aérobies, le dégagement de chaleur métabolique est étroitement lié à la vitesse de consommation d’oxygène (OUR). Le bioréacteur estime la chaleur métabolique à partir de la corrélation de Cooney-Wang-Mateles,



\[
\dot{Q}_{met}=\Delta H_{O_{2}}\cdot\dot{n}_{O_{2},\,consumed}\quad\mathrm{with}\quad\Delta H_{O_{2}}\approx460\;\mathrm{kJ/mol\,O_{2}}
\]


où $\dot{n}_{O_{2}}$ est la vitesse molaire de consommation d’oxygène obtenue à l’étape du bilan élémentaire. La chaleur spécifique par mole de O $_{2}$ est une donnée d’entrée de l’utilisateur (par défaut 460 kJ/mol). Pour les cultures anaérobies, le terme de chaleur métabolique est mis à zéro, car la plus grande partie de l’enthalpie de combustion quitte le réacteur sous forme de produits réduits (éthanol, lactate, etc.).

Trois modes thermiques sont disponibles au moyen du paramètre **Mode thermique** (*Thermal Mode*) :

- **Isotherme** (*Isothermal*) : la température du bouillon est maintenue à la température d’entrée et la puissance nette requise est indiquée comme du refroidissement ( $\dot{Q}_{duty}$ négatif). Il s’agit du mode par défaut et du mode de fonctionnement industriel le plus courant.

- **Adiabatique** (*Adiabatic*) : aucune puissance externe n’est appliquée ; la chaleur métabolique fait monter la température de sortie selon $\Delta T=\dot{Q}_{met}/(\dot{m}\,c_{p})$ en fonctionnement continu, ou $\Delta T=\dot{Q}_{met}\tau/(m_{holdup}\,c_{p})$ en discontinu / discontinu alimenté.

- **Température de sortie définie** (*Defined Outlet Temperature*) : l’utilisateur prescrit la température de sortie et le bioréacteur en déduit la puissance thermique nette à partir du bilan d’enthalpie $\dot{m}\,c_{p}(T_{out}-T_{in})=\dot{Q}_{met}+\dot{Q}_{duty}$ .

Dans tous les modes, la valeur calculée de $\dot{Q}_{duty}$ (kW, positive = chauffage, négative = refroidissement) est publiée par le courant d’énergie **Puissance thermique** (*Heat Duty*) associé.

###### Composés et créateur de composés de biomasse {#composés-et-créateur-de-composés-de-biomasse-.unnumbered}

La biomasse est traitée comme un composé DWSIM ordinaire avec une formule élémentaire définie par l’utilisateur (typiquement C $_{a}$ H $_{b}$ O $_{c}$ N $_{d}$ , p. ex. CH $_{1.8}$ O $_{0.5}$ N $_{0.2}$ pour une cellule sèche représentative). Un formulaire d’aide, le *Créateur de composés de biomasse*, est fourni parmi les outils de la base de données de composés : l’utilisateur saisit la formule, la masse moléculaire en C et quelques valeurs cinétiques par défaut, et l’outil génère une définition de composé JSON (y compris une estimation de la chaleur de formation de type Heijnen). Le composé généré conserve une température critique de 8000 K, de sorte qu’il ne se vaporise jamais, et il prend sa pression critique à partir du volume molaire à une masse volumique liquide de 1100 kg/m $^{3}$ , ce qui donne à une équation d’état cubique (Peng-Robinson, SRK) un covolume de la taille de la molécule. Une suspension qui contient de tels composés reste alors liquide avec ces paquets.

Une petite base de données de micro-organismes courants est livrée avec DWSIM et peut être ajoutée à une simulation comme n’importe quel composé ordinaire : *Escherichia coli*, *Saccharomyces cerevisiae* (levure de boulanger), *Pichia pastoris* (Komagataella phaffii), *CHO* (cellules de mammifères), *Microalgae* (micro-algues photosynthétiques génériques), *Activated Sludge* (boues activées de culture mixte) et un composé générique *Biomass* servant de substitut (CH $_{1.8}$ O $_{0.5}$ N $_{0.2}$ ).

###### Ports {#ports-3-.unnumbered}

Le bioréacteur dispose de deux courants d’entrée et de deux courants de sortie :

- **Inlet (Feed)** : alimentation liquide (substrat, inoculum, nutriments, eau).

- **Sparger Gas Inlet (Optional)** : alimentation gazeuse (typiquement de l’air) pour les cultures aérobies ; apporte l’O $_{2}$ et entraîne le CO $_{2}$ .

- **Broth Outlet** : sortie liquide contenant le substrat résiduel, la biomasse et les produits.

- **Offgas Outlet** : sortie gazeuse qui transporte le CO $_{2}$ , l’O $_{2}$ n’ayant pas réagi et la vapeur d’eau.

- **Puissance thermique** (*Heat Duty*) (courant d’énergie) : publie la puissance thermique nette $\dot{Q}_{duty}$ (kW, positive = chauffage, négative = refroidissement) requise pour satisfaire le mode thermique sélectionné.

###### Paramètres d’entrée {#paramètres-dentrée-14-.unnumbered}

L’éditeur est organisé en quatre onglets (Connections, Parameters, Results, Annotations). Les paramètres d’entrée sont :

- **Général** : paquet de propriétés, mode de fonctionnement, modèle cinétique, indicateur aérobie, volume utile, durée du lot.

- **Rôles des composés** : composés biomasse, substrat, produit, oxygène, CO $_{2}$ , source d’azote et eau.

- **Cinétique** : $\mu_{max}$ (1/h), $K_{s}$ (g/L), $K_{i}$ (g/L, Haldane), exposant de Moser $n$ .

- **Stœchiométrie / rendements** : $Y_{x/s}$ (g/g), $Y_{p/s}$ (g/g), maintenance $m_{s}$ (g/g/h), taux de mortalité $k_{d}$ (1/h).

- **Transfert d’oxygène** : $k_{L}a$ (1/h).

- **Bilan thermique** : mode thermique (Isothermal / Adiabatic / DefinedOutletTemperature), chaleur par mol de O $_{2}$ (J/mol, valeur par défaut de Cooney 460 000), consigne de température de sortie (K, utilisée uniquement lorsque le mode thermique = DefinedOutletTemperature).

- **Script cinétique utilisateur** : script du schéma de procédé à évaluer lorsque le modèle cinétique est réglé sur UserScript.

###### Résultats {#résultats-9-.unnumbered}

L’onglet des résultats indique, après le calcul :

- Les concentrations de sortie en biomasse, en substrat et en produit (g/L).

- Le taux de croissance spécifique moyen $\mu$ (1/h).

- Les vitesses de consommation d’oxygène et de dégagement de CO $_{2}$ (g/L/h) et le quotient respiratoire.

- Le dégagement de chaleur métabolique $\dot{Q}_{met}$ (kW) estimé à partir de la corrélation de Cooney.

- La puissance thermique nette $\dot{Q}_{duty}$ (kW, positive = chauffage, négative = refroidissement) publiée dans le courant d’énergie de puissance thermique.

- La température de sortie (K) : égale à la température d’entrée en mode isotherme, résolue à partir du bilan d’enthalpie en mode adiabatique, ou égale à la consigne de l’utilisateur en mode température de sortie définie.

###### Remarques pratiques {#remarques-pratiques-1-.unnumbered}

- Fournissez un ensemble cohérent de rôles de composés : au minimum, les composés biomasse et substrat doivent être définis ; l’oxygène, le CO $_{2}$ , la source d’azote et l’eau ne sont requis que lorsque l’option **Aérobie** est activée.

- Pour les modes discontinu et discontinu alimenté, la durée du lot $t_{b}$ définit à la fois l’intervalle d’intégration et la période du cycle de la représentation équivalente en régime permanent : le débit volumique équivalent échangé avec le schéma de procédé est $Q_{eff}=V/t_{b}$ . Pour que le bilan matière du schéma de procédé reste fermé, réglez le débit volumique du courant amont de sorte que $Q_{in}\approx V/t_{b}$ (sinon un avertissement est émis). Des durées plus courtes avec des tolérances plus serrées améliorent la précision près de la phase de croissance exponentielle.

- Lorsque vous utilisez un modèle cinétique UserScript, gardez le script court et sans effet de bord : il est appelé à chaque pas d’intégration.

- Si le bilan élémentaire ne peut pas être fermé (p. ex. un rôle de composé requis est absent ou sa formule est incomplète), le bioréacteur se rabat sur un bilan purement cinétique, sans fournir l’OUR, la CER ni le RQ.

###### Trajectoires dynamiques et graphiques {#trajectoires-dynamiques-et-graphiques-.unnumbered}

Chaque calcul du bioréacteur enregistre désormais la trajectoire interne complète de l’intégrateur d’Euler explicite dans un objet transitoire `LastTrajectory`. Pour les modes de cinétique de croissance (Monod, Contois, Moser, Haldane), les séries stockées sont X(t), S(t), P(t), le taux de croissance spécifique μ(t), les vitesses spécifiques de consommation du substrat et de production du produit q $_{S}$ / q $_{P}$ , et les flux métaboliques OUR, CER et RQ. Pour le mode d’hydrolyse enzymatique, les séries suivent à la place les concentrations de cellulose, d’hémicellulose, de glucose et de xylose au cours du temps. Deux nouveaux boutons au bas de l’onglet Parameters ouvrent les résultats : **Results & Charts…** lance une boîte de dialogue modale OxyPlot avec des onglets Growth, Specific Rates, Metabolic Fluxes (ou Hydrolysis), un onglet Custom de sélection et de tracé, et une grille Table de données ; sa barre d’outils permet d’exporter en CSV, en PNG (1600×900) le graphique courant, et de copier le CSV dans le presse-papiers. **Exporter les séries temporelles…** est un raccourci CSV en un clic. La trajectoire est plafonnée à 2000 échantillons avec un doublement géométrique de l’intervalle et est marquée ` XmlIgnore` / `JsonIgnore`, de sorte qu’elle est recréée à chaque calcul et jamais enregistrée dans le fichier du schéma de procédé.

#### Réacteur de pyrolyse rapide à lit fluidisé circulant (CFB)

###### Vue d’ensemble {#vue-densemble-15-.unnumbered}

Le réacteur de pyrolyse rapide à lit fluidisé circulant (CFB) (*CFB Fast Pyrolysis*) modélise un réacteur à colonne montante diluée pour la conversion thermochimique rapide de biomasse lignocellulosique sèche en bio-huile, en gaz non condensables et en charbon. Du sable chaud en circulation (typiquement de la silice ou de l’olivine) fournit la chaleur endothermique de pyrolyse ; le sable est soit renvoyé à une température fixée par l’utilisateur (mode externe), soit réchauffé par la combustion du charbon produit dans un régénérateur couplé (mode de combustion interne du charbon). Le bloc est conçu comme un remplacement direct des boîtes noires d’équilibre de type Aspen/CHEMCAD, qui ne peuvent pas résoudre la température axiale, le temps de séjour ni les profils de rendement.

###### Schéma cinétique {#schéma-cinétique-.unnumbered}

Le réacteur utilise une version réduite du schéma de pyrolyse multi-étapes de la lignocellulose de Ranzi et al.. La cellulose, l’hémicellulose et la lignine s’activent d’abord chacune en un solide intermédiaire (CELLA, HCEA, LIGA), puis se décomposent selon des branches parallèles en vapeurs primaires (agrégat de bio-huile), en gaz non condensables et en charbon, avec une étape secondaire de craquage des vapeurs BIO_OIL $\rightarrow$ GAS qui devient significative pour des temps de séjour des vapeurs supérieurs à 2 s. Chaque étape élémentaire est d’ordre un par rapport à la fraction massique du solide ou de la vapeur correspondant et suit une forme d’Arrhenius $k=A\exp(-E_{a}/RT)$ . Les facteurs pré-exponentiels et les énergies d’activation par défaut reproduisent l’enveloppe de rendement en bio-huile de 65–75 % en masse rapportée pour le pin et les bois durs à 773–823 K et pour des temps de séjour des vapeurs inférieurs à 2 s, et retombent progressivement sur le comportement classique à trois agrégats de Shafizadeh lorsque les vitesses d’activation des espèces intermédiaires sont élevées. Les propriétés du charbon utilisent les corrélations de Debiagi et al..

###### Hydrodynamique et bilan d’énergie {#hydrodynamique-et-bilan-dénergie-.unnumbered}

La colonne montante est discrétisée en *NumAxialCells* (50 par défaut) cellules PFR unidimensionnelles de longueur $\Delta z=H/N$ . Chaque cellule est résolue avec un sous-pas RK2 pour les bilans de matière des espèces couplés et un bilan d’énergie cellule par cellule entre les solides (biomasse + intermédiaires + charbon) et le gaz porteur entraîné plus le sable. La rétention de solides est prise égale à une valeur de colonne diluée fixée par l’utilisateur (0.05 par défaut, sable de Geldart-A). Le courant de sable chaud entre à *SandInletTemperature_K* avec un rapport massique sable/biomasse *SandToBiomassRatio* (15 kg/kg par défaut) et est refroidi de façon adiabatique (moins une *HeatLossFraction*) en fournissant l’endothermie de $\Delta H_{pyr}\approx250$ kJ/kg. La vitesse du gaz dans chaque cellule est majorée par la vapeur cumulée générée en amont, de sorte que le temps de séjour effectif des vapeurs indiqué à la sortie se corrige de lui-même de l’augmentation de masse due à la dévolatilisation primaire.

###### Combustion interne facultative du charbon {#combustion-interne-facultative-du-charbon-.unnumbered}

Lorsque *SandMode = InternalCharCombustor*, le réacteur itère sur le rapport sable/biomasse (à partir de l’estimation initiale fournie par l’utilisateur) jusqu’à ce que la puissance du combustor de charbon corresponde à l’endothermie nette de la colonne montante à 0.5 % près. Le combustor est dimensionné de façon stœchiométrique sur le charbon produit (supposé être du carbone pur), avec un *CharCombustorExcessAir* fixé par l’utilisateur (20 % par défaut) et une petite fraction de perte de chaleur ; la température adiabatique des fumées et le débit massique d’air sont indiqués dans l’onglet des résultats et exportés vers le connecteur de sortie des fumées lorsqu’il est présent. Dans ce mode, le connecteur d’énergie transporte une puissance nulle (le système est autothermique) ; le mode externe indique la puissance nette de pyrolyse sur le connecteur d’énergie, comme dans une configuration classique à lit chauffé.

###### Trajectoire axiale, graphiques et export {#trajectoire-axiale-graphiques-et-export-.unnumbered}

Chaque calcul enregistre le profil axial complet, la température $T(z)$ , le temps de séjour cumulé des vapeurs $\tau(z)$ , les vitesses des solides et du gaz, la rétention de solides et les suivis des fractions massiques des 9 espèces (CELL, CELLA, HCE, HCEA, LIG, LIGA, CHAR, BIO_OIL, GAS), dans une propriété transitoire `LastTrajectory` de type `CFBPyrolysisTrajectoryResult`. L’onglet Parameters de l’éditeur propose deux boutons : *Results“ Charts…* ouvre une boîte de dialogue OxyPlot à plusieurs onglets (Temperature, Species, Hydrodynamics, Vapor Residence, Summary, Custom, Table de données) avec un export PNG en 1600×900 et un export CSV du profil complet et du résumé de sortie ; *Exporter les séries temporelles…* est un raccourci CSV en un clic. La trajectoire est marquée `XmlIgnore` / `JsonIgnore` et est recréée à chaque calcul (elle n’est pas enregistrée dans le fichier du schéma de procédé).

#### Digesteur anaérobie

###### Vue d’ensemble {#vue-densemble-16-.unnumbered}

Le digesteur anaérobie (*Anaerobic Digester*) convertit un seul composé substrat organique choisi par l’utilisateur en biogaz (CH $_{4}$ + CO $_{2}$ ) et en biomasse de boues, avec une stœchiométrie de type Buswell pilotée par la formule élémentaire du substrat et mise à l’échelle par un rendement d’élimination de la DCO spécifié par l’utilisateur. Le modèle est une représentation de type boîte noire de niveau A, adaptée aux bilans de matière et d’énergie au niveau du schéma de procédé et à l’estimation du rendement en biogaz.

###### Stœchiométrie et bilan de DCO {#stœchiométrie-et-bilan-de-dco-.unnumbered}

Pour un substrat C $_{a}$ H $_{b}$ O $_{c}$ N $_{d}$ , l’équation de Buswell donne



\[
C_{a}H_{b}O_{c}N_{d}S_{e}+\bigl(a-\tfrac{b}{4}-\tfrac{c}{2}+\tfrac{3d}{4}+\tfrac{e}{2}\bigr)\,H_{2}O\;\longrightarrow\;\bigl(\tfrac{a}{2}-\tfrac{b}{8}+\tfrac{c}{4}+\tfrac{3d}{8}+\tfrac{e}{4}\bigr)\,CO_{2}+\bigl(\tfrac{a}{2}+\tfrac{b}{8}-\tfrac{c}{4}-\tfrac{3d}{8}-\tfrac{e}{4}\bigr)\,CH_{4}+d\,NH_{3}+e\,H_{2}S
\]


La DCO théorique du substrat est calculée à partir de sa formule et sert à mettre à l’échelle l’avancement de la réaction : DCO réellement éliminée = DCO de l’alimentation × **CODRemovalEfficiency**. Une fraction de la DCO éliminée est affectée à la synthèse de biomasse par le paramètre **Biomass Yield on COD** (≈ 1.42 g de DCO par g de MVS) ; le reste alimente la production de biogaz. L’utilisateur peut imposer la fraction molaire de CH $_{4}$ dans le biogaz (sinon elle suit la répartition de Buswell).

Le soufre lié dans la formule du substrat n’a pas besoin d’un traitement séparé ici : Buswell le libère sous forme de H $_{2}$ S et le terme en $-e/4$ dans le coefficient de CH $_{4}$ est le méthane que cela coûte. Le sulfate, qui ne fait pas partie de la molécule, est traité par le bilan du soufre ci-dessous.

###### Ports {#ports-4-.unnumbered}

- **Alimentation (entrée)** : eaux usées organiques, boues ou suspension de résidus agricoles.

- **Effluent (sortie)** : liquide stabilisé contenant de la DCO résiduelle, du NH $_{3}$ et de la biomasse (boues).

- **Biogaz (sortie)** : mélange CH $_{4}$ / CO $_{2}$ , plus H $_{2}$ S si l’alimentation contient du soufre (voir Bilan du soufre ci-dessous), plus tout gaz dissous entraîné depuis l’alimentation. Avec Saturate Biogas with Water activé, le biogaz transporte aussi de la vapeur d’eau jusqu’à son point de rosée à la température de sortie.

- **Puissance thermique (courant d’énergie)** : puissance thermique nette requise pour maintenir le mode thermique sélectionné.

###### Paramètres d’entrée {#paramètres-dentrée-15-.unnumbered}

- **Général** : volume utile, HRT.

- **Rôles des composés** : substrat organique, méthane, CO $_{2}$ , eau, NH $_{3}$ , biomasse (boues), H $_{2}$ S. Le dernier est facultatif : sans lui, le bilan du soufre s’exécute et rend compte quand même, mais le H $_{2}$ S n’est pas écrit dans les courants de sortie. ADM1-S ajoute un autre rôle facultatif, le porteur de sulfate, qui emporte avec l’effluent le sulfate que les réducteurs n’ont pas respiré ; l’acide sulfurique ou n’importe quel sel de sulfate convient, car le soufre est converti à travers la formule élémentaire propre du composé.

- **Paramètres du digesteur** : COD Removal Efficiency (0–1), Biomass Yield on COD (g MVS / g DCO), Methane Mole Fraction Override.

- **Bilan thermique** : mode thermique, Heat per g COD Removed (J/g, -500 par défaut), Saturate Biogas with Water (désactivé par défaut). La digestion anaérobie est proche de la thermoneutralité : la chaleur dégagée est la chaleur de combustion du substrat moins celle du méthane formé, soit environ -700 J/g de DCO pour les glucides et proche de zéro, ou légèrement endothermique, pour les acides gras, les lipides et les protéines ; de -200 à -800 J/g de DCO couvre la plupart des alimentations. Lorsqu’elle est activée, de l’eau passe de l’effluent au biogaz jusqu’à ce que le gaz atteigne son point de rosée à la température et à la pression de sortie ; le point de rosée provient d’un flash du biogaz sec avec un excès d’eau dans le paquet de propriétés du réacteur. La chaleur de vaporisation de cette eau est ajoutée à la puissance thermique ou, en mode adiabatique, abaisse la température de sortie. Activez-la lorsque les unités en aval (désulfuration, gazomètre, compression) doivent voir la charge réelle en eau du biogaz ; désactivée, le biogaz sort sec, comme dans les versions précédentes.

###### Bilan du soufre {#bilan-du-soufre-.unnumbered}

L’ADM1 standard (Batstone et al. 2002) laisse la réduction des sulfates hors de son champ, de sorte qu’aucun des quatre modèles ne suit le soufre de lui-même. DWSIM ajoute un bilan du soufre par-dessus, disponible dans les quatre : vous déclarez le soufre qui entre dans le digesteur, et le modèle le minéralise en sulfure et le répartit entre le biogaz (sous forme de H $_{2}$ S) et l’effluent. Cela compte pour le biogaz, car le H $_{2}$ S détermine le dimensionnement de l’étage de désulfuration primaire en amont de toute épuration, et des substrats comme le lisier de porc en contiennent beaucoup.

Le sulfate et le soufre organique sont déclarés séparément parce qu’ils se comportent différemment, et cette distinction est tout l’enjeu :

- Le **soufre sous forme de sulfate** ne porte aucune DCO propre. Le réduire en sulfure demande huit électrons par soufre, soit 64 kg de DCO par kmol de S, ou 2 g de DCO par g de S, prélevés dans le réservoir même qui aurait sinon produit du méthane. Attendez-vous à une perte réelle de CH $_{4}$ .

- Le **soufre organique** arrive déjà réduit à l’intérieur de la molécule de substrat. Sa minéralisation n’est pas une étape d’oxydoréduction, de sorte qu’elle produit du H $_{2}$ S sans coût en méthane.

- **Entrées** : Influent Sulfate Sulfur (mg S/L, exprimé en S et non en SO $_{4}$ ), Substrate Organic Sulfur (g S/kg de substrat), Assumed pH for Sulfide Speciation, et le rôle de composé H $_{2}$ S.

Laissez Substrate Organic Sulfur à $-1$ pour le lire dans la formule élémentaire du composé substrat, ce qui le garde cohérent avec la DCO théorique ; ne lui donnez une valeur que pour déclarer du soufre que la formule omet. Seul le H $_{2}$ S non dissocié est volatil, et son pK $_{a1}$ d’environ 7 se situe en plein dans la plage de fonctionnement, de sorte que la répartition gaz/liquide dépend fortement du pH : l’Assumed pH est utilisé par BlackBox et ADM1-Lite, qui n’ont pas de pH mécaniste, tandis qu’ADM1-Full et ADM1-S l’ignorent et utilisent leur propre pH issu du bilan de charge.

Le sulfure déjà dissous dans l’alimentation rejoint le même réservoir au lieu de passer sans être touché. Dans BlackBox, ADM1-Lite et ADM1-Full, ce bilan est stœchiométrique : le décompte des électrons est correct, mais tout le sulfate alimenté est supposé être réduit et aucune dynamique de populations ne le sous-tend. La compétition cinétique entre les bactéries sulfato-réductrices et les méthanogènes pour l’hydrogène et l’acétate est l’objet du quatrième modèle, ADM1-S, décrit à la fin de cette section.

###### Résultats {#résultats-10-.unnumbered}

- DCO de l’alimentation, DCO éliminée, substrat consommé, débit molaire de biogaz, débits massiques de CH $_{4}$ et de CO $_{2}$ , fraction molaire de CH $_{4}$ , rendement spécifique en CH $_{4}$ (Nm³/kg de DCO), production de boues, chaleur métabolique, puissance thermique nette, température de sortie.

- Soufre : H $_{2}$ S dans le biogaz (ppmv, base sèche, la valeur qui détermine le dimensionnement de l’étage de désulfuration), débit massique de H $_{2}$ S et sulfure dissous dans l’effluent (kg S/m³).

###### Remarques pratiques {#remarques-pratiques-2-.unnumbered}

- Une DA mésophile typique fonctionne à 35 °C avec CODRemovalEfficiency de 0.75–0.90 et BiomassYield_gVSS de 0.04–0.10. Le fonctionnement thermophile (55 °C) donne une élimination plus élevée mais nécessite une puissance thermique importante.

###### Modèle ADM1-Lite (ADM1 réduit) {#modèle-adm1-lite-adm1-réduit-.unnumbered}

Un deuxième mode de fidélité (**Digester Model = ADM1Lite**) remplace la stœchiométrie de boîte noire de Buswell par une version réduite du modèle n° 1 de digestion anaérobie de l’IWA. Le modèle réduit suit quatre substrats solubles agrégés (sucres S $_{s}$ , acides gras volatils S $_{VFA}$ , acétate S $_{Ac}$ et hydrogène S $_{H_{2}}$ ) et quatre populations microbiennes (hydrolyseurs/acidogènes X $_{hyd}$ , acétogènes X $_{ace}$ , méthanogènes acétoclastes X $_{am}$ , méthanogènes hydrogénotrophes X $_{hm}$ ). Une cinétique de Monod pilote chaque étape d’assimilation, avec une inhibition non compétitive par H $_{2}$ sur l’acétogenèse :



\[
\rho_{j}=k_{m,j}\,\frac{S_{j}}{K_{S,j}+S_{j}}\,X_{j}\,I_{H_{2}},\qquad I_{H_{2}}=\frac{1}{1+S_{H_{2}}/K_{I,H_{2}}}
\]


La biomasse croît avec des rendements Y $_{j}$ sur chaque substrat et décroît à l’ordre un (k $_{dec}$ ). Le système est intégré sur 10× HRT (continu) ou BatchDuration (discontinu) par un pas d’Euler explicite (20 000 pas) jusqu’à l’obtention d’une composition de sortie quasi stationnaire ; la production de CH $_{4}$ et de CO $_{2}$ est ensuite calculée à partir du bilan de DCO (4 g de DCO / g de CH $_{4}$ ). Une estimation grossière du pH, fondée sur la concentration cumulée en AGV, est exposée.

###### Entrées d’ADM1-Lite {#entrées-dadm1-lite-.unnumbered}

- **État initial (8)** : S $_{s,0}$ , S $_{VFA,0}$ , S $_{Ac,0}$ , S $_{H_{2},0}$ , X $_{hyd,0}$ , X $_{ace,0}$ , X $_{am,0}$ , X $_{hm,0}$ (tous en g de DCO / L ou g de MVS / L).

- **Cinétique (15)** : k $_{hyd}$ , k $_{m,su}$ / K $_{S,su}$ / Y $_{su}$ , k $_{m,vfa}$ / K $_{S,vfa}$ / Y $_{ace}$ , K $_{I,H_{2}}$ , k $_{m,ac}$ / K $_{S,ac}$ / Y $_{am}$ , k $_{m,h_{2}}$ / K $_{S,h_{2}}$ / Y $_{hm}$ , k $_{dec}$ . Les valeurs par défaut suivent les valeurs de paramètres mésophiles de Batstone.

###### Résultats d’ADM1-Lite {#résultats-dadm1-lite-.unnumbered}

- S $_{s}$ , S $_{VFA}$ , S $_{Ac}$ , S $_{H_{2}}$ , X $_{hyd}$ , X $_{ace}$ , X $_{am}$ , X $_{hm}$ finaux ; estimation grossière du pH. Les débits massiques de biogaz, le bilan de DCO et le circuit thermique sont partagés avec le chemin BlackBox.

###### Modèle ADM1-Full (Batstone 2002 / BSM2) {#modèle-adm1-full-batstone-2002-bsm2-.unnumbered}

Un troisième mode de fidélité (**Digester Model = ADM1Full**) active le modèle n° 1 complet de digestion anaérobie de l’IWA, tel que spécifié par Batstone et al. et implémenté selon Rosen & Jeppsson pour le benchmark BSM2 de l’IWA. Le chemin ADM1-Full intègre 31 variables d’état dynamiques : 12 espèces solubles (monosaccharides, acides aminés, AGCL, valérate, butyrate, propionate, acétate, H $_{2}$ dissous, CH $_{4}$ dissous, C inorganique, N inorganique, inertes solubles), 12 particulaires (composites, glucides, protéines, lipides, sept populations de biomasse, inertes particulaires), 2 substituts ioniques (S $_{cat}$ , S $_{an}$ ), 4 espèces en phase gazeuse (H $_{2}$ , CH $_{4}$ , CO $_{2}$ , H $_{2}$ S) et le sulfure inorganique dissous. Les deux dernières constituent l’extension soufre, qui se réduit exactement à l’ADM1 standard lorsqu’aucun soufre n’est déclaré ; le vecteur d’état en contient cinq autres (le sulfate dissous et quatre populations sulfato-réductrices) que seul ADM1-S fait évoluer. L’intégration s’exécute sous 19 processus biochimiques, des enveloppes de pH de Hill sur les trois groupes acidogènes/acétoclastes/hydrogénotrophes, l’inhibition par NH $_{3}$ libre et par H $_{2}$ , et un transfert gaz-liquide avec des constantes de Henry propres à chaque espèce. Le carbone et l’azote inorganiques sont fermés sur les 19 processus à partir de la teneur en carbone et en azote de chaque composant, de sorte que le CO $_{2}$ du biogaz est le carbone que les réactions libèrent réellement et que l’ammoniac augmente à mesure que la lyse cellulaire le restitue. Un pH algébrique issu du bilan de charge est résolu par Newton-Raphson (avec repli sur la bissection) à chaque étage de l’EDO, et les constantes acido-basiques et de Henry sont corrigées de leur référence à 25 °C vers la température du réacteur par van’t Hoff, de sorte que le réglage de la température de fonctionnement déplace toute la chimie avec lui.

Ce pH issu du bilan de charge est ce sur quoi agit l’entrée Feed Alkalinity (éq/L). Il s’agit des cations minéraux forts que porte le liquide d’alimentation (potassium, sodium, calcium, magnésium), en plus de l’ammoniac et du bicarbonate, et non de l’alcalinité totale que rapporte un titrage. L’alcalinité titrée d’une suspension compte déjà le bicarbonate et l’ammoniac, et le modèle génère lui-même ces deux espèces à partir du carbone et de l’azote du substrat ; saisir la valeur titrée les compte donc deux fois et fait monter le pH beaucoup trop haut (un surnageant de lisier de 457 méq/L, saisi tel quel, amène le digesteur à pH 12). Réglez Feed Alkalinity par calage : augmentez-la jusqu’à ce que le pH indiqué par le digesteur corresponde au pH mesuré sur le substrat ou sur le digestat, qui se situe près de 7 pour un digesteur en bonne santé. Pour un substrat riche en ammoniac comme le lisier de porc, la valeur calée ne représente qu’une petite fraction de l’alcalinité titrée, car la plus grande partie de cette alcalinité titrée est l’ammoniac que le modèle prend déjà en compte.

Le système est avancé avec un intégrateur adaptatif RK45 imbriqué de Cash-Karp. Le H $_{2}$ dissous n’est pas intégré mais résolu à partir de son propre bilan de matière à chaque étage (la forme DAE de Rosen & Jeppsson) : il se situe près de $2.5\times10^{-7}$ kg de DCO/m³ pour une demi-saturation de $7\times10^{-6}$ , ce qui lui donne une constante de temps d’une fraction de seconde dans un modèle dont le temps de rétention se compte en semaines, et une méthode explicite doit résoudre le mode le plus rapide qu’on lui donne. L’intégrer directement bloque le pas à environ $2\times10^{-6}$ j et le calcul ne se termine jamais.

Le résultat de la trajectoire indique si le calcul a convergé, le temps réellement atteint, le nombre de pas et, s’il s’est arrêté plus tôt, la raison. Un calcul qui n’atteint pas son horizon provoque une erreur au lieu de présenter un transitoire inachevé comme résultat. L’échantillonnage est découplé du pas adaptatif : les pas acceptés sont interpolés sur une grille d’échantillonnage fixe (500 points par défaut, plafonnée à 2000) pour les rapports et les graphiques.

Validation : le modèle reproduit l’état stationnaire en boucle ouverte publié du BSM2 (Rosen & Jeppsson 2006 ; 3400 m³ de liquide, 178.47 m³/j, 35 °C) à 0.25 % près sur tout le vecteur d’état : les acides gras volatils, les populations de biomasse, le carbone et l’azote inorganiques, les concentrations en phase gazeuse, le pH et l’ammoniac libre. Il revient aussi vers cet état stationnaire à partir d’un point de départ perturbé. Un test de régression automatisé pilote l’intégrateur avec l’influent exact du benchmark et compare l’effluent complet à la table d’état stationnaire publiée à chaque compilation, de sorte que cette concordance est protégée contre les modifications futures.

###### Ce que le courant d’alimentation doit fournir {#ce-que-le-courant-dalimentation-doit-fournir-.unnumbered}

- Un seul MaterialStream connecté à l’entrée 0, avec T, P et débit massique entièrement spécifiés.

- Un débit volumique de liquide non nul (pris dans la phase liquide, avec repli sur le débit volumique global). Il devient Q $_{in}$ pour le bilan de matière du CSTR.

- Le composé substrat organique doit être présent dans le courant avec un débit massique positif et une DCO théorique calculable (c’est-à-dire des atomes C/H/O/N définis dans ses ConstantProperties ; S est également lu lorsqu’il est présent et contribue à la DCO). La DCO de l’alimentation est obtenue comme m $_{sub}\times\text{TheoreticalCOD}$ .

- Les composés méthane et CO $_{2}$ doivent être associés (ils servent à écrire la sortie de biogaz). Les associations de l’eau et du NH $_{3}$ sont facultatives mais recommandées pour une composition réaliste de l’effluent liquide ; le composé biomasse (boues) est facultatif et, lorsqu’il est défini, reçoit le débit massique total de biomasse (ΣX $_{*}$ ) dans la sortie liquide.

- Deux MaterialStreams de produits doivent être connectés aux sorties du digesteur : sortie 0 = effluent liquide (digestat), sortie 1 = biogaz. Un courant d’énergie peut être attaché en option pour recevoir la puissance thermique.

L’indicateur de fonctionnement **UseInfluentFromFeedStream** (dans la boîte de dialogue Paramètres ADM1, onglet Operating) sélectionne la façon dont le vecteur d’influent S $_{in}$ est construit : lorsqu’il est **true**, toute la DCO de l’alimentation est dirigée vers l’emplacement X $_{ch}$ des glucides hydrolysables (valeur par défaut pragmatique pour tout substrat organique), tandis que le C/N inorganique, les cations, les anions et les inertes viennent des valeurs par défaut du JSON. Lorsqu’il est **false**, l’influent complet à granularité fine (Sin\_ $\ast$ , Xin\_ $\ast$ ) et le débit Q $_{in}$ sont tous deux pris dans le jeu de paramètres, et non dans le courant. C’est le mode utilisé pour les exécutions de type BSM2, où l’influent est celui du benchmark et non celui du schéma de procédé. La température de fonctionnement qui pilote la cinétique et la chimie acido-basique provient dans les deux cas du mode thermique du réacteur : la température de l’alimentation en fonctionnement isotherme ou adiabatique, ou la température fixe du réacteur lorsque le mode thermique en impose une.

Notez que dans ce mode, il n’y a pas d’emplacement pour le sulfate dans l’influent : le jeu de paramètres contient Sin_IS, qui est du sulfure, déjà réduit, et le débit de DCO ne s’y applique pas parce que vous indiquez directement l’état de l’influent. Pour modéliser la réduction des sulfates et le méthane qu’elle coûte, utilisez le mode courant d’alimentation et l’entrée Influent Sulfate Sulfur.

###### Boîtes de dialogue et sorties d’ADM1-Full {#boîtes-de-dialogue-et-sorties-dadm1-full-.unnumbered}

Lorsque **Digester Model = ADM1Full** est sélectionné, trois boutons apparaissent au bas de l’onglet Parameters dans le formulaire d’édition :

- **Paramètres ADM1…** (*ADM1 Parameters*) : ouvre une boîte de dialogue modale à sept onglets (Stoichiometry, Kinetics, Inhibition & pH, Physicochemical, Initial Conditions, Operating, Numerics) qui expose chacun des quelque 100 paramètres. Notez que les constantes physico-chimiques sont données à 25 °C et corrigées par le modèle à la température de fonctionnement, de sorte que les modifier revient à modifier la chimie à 25 °C. Actions du pied de page : Réinitialiser au benchmark, Charger JSON, Enregistrer JSON, OK, Cancel. Les jeux de paramètres font l’aller-retour par une chaîne JSON conservée dans l’opération unitaire et voyagent donc avec le fichier du schéma de procédé.

- **Résultats ADM1 & graphiques…** : ouvre une boîte de dialogue modale contenant des graphiques temporels OxyPlot dans des onglets pour Biogas (Q $_{gas}$ , x $_{CH_{4}}$ , x $_{CO_{2}}$ , x $_{H_{2}}$ ), VFAs & Acids, pH & Inorganic, Biomass, Substrates, Dissolved gases, ainsi qu’un onglet Custom (choisir et tracer n’importe quelle série), un onglet Table de données (trajectoire complète sous forme de grille) et une barre d’outils pour Exporter en CSV, Exporter en PNG (graphique courant) et Copier CSV dans le presse-papiers.

- **Exporter les séries temporelles…** : raccourci qui écrit la trajectoire complète des 29 états (plus le pH et la composition du biogaz dérivés) dans un fichier CSV.

Les boutons de résultats et d’export sont désactivés tant qu’un calcul réussi n’a pas renseigné une trajectoire.

- **Régression ADM1…** (*ADM1 Regression*) : ouvre une boîte de dialogue modale d’ajustement de paramètres. L’utilisateur charge (ou colle) un jeu de données CSV d’observations mesurées en séries temporelles, avec toute combinaison de pH, de débit de biogaz Q_gas, de fractions CH4/CO2/H2, d’états ADM1 individuels (p. ex. S_ac, S_pro, X_ac) ou du Total_VFA dérivé, puis sélectionne les paramètres ADM1 à ajuster par leur chemin de réflexion pointé (p. ex. `Kinetics.k_m_ac`, `Kinetics.K_S_ac`, `Inhibition.K_I_nh3`, `GasTransfer.k_La`) avec des bornes inférieure/supérieure et un indicateur facultatif d’échelle logarithmique. Un simplexe de Nelder-Mead (DotNumerics) minimise la somme pondérée des carrés des résidus, normalisée par plage, entre la trajectoire simulée (interpolée linéairement aux instants de mesure) et les observations. L’optimisation s’exécute dans un thread d’arrière-plan avec un graphique de convergence logarithmique de la SSR en direct et un journal par itération. Lorsqu’elle se termine, l’onglet des résultats affiche un tableau Initial / Ajusté / Rapport et permet à l’utilisateur de superposer les points mesurés à la courbe simulée ajustée pour n’importe quelle grandeur observable. Apply écrit les valeurs ajustées dans les `ADM1Params` du digesteur (et dans son instantané JSON) ; Exporter le rapport écrit un CSV à plusieurs sections avec le jeu de données, le tableau des paramètres, la RMSE par série, l’historique complet des itérations et la trajectoire ajustée.

###### Jeux de paramètres d’exemple {#jeux-de-paramètres-dexemple-.unnumbered}

Trois fichiers JSON prêts à charger sont installés avec le moteur, dans ` Reactors\ADM1\Samples`, et peuvent être chargés depuis la boîte de dialogue **Paramètres ADM1…** au moyen de **Charger JSON** :

- `ADM1_BSM2_Mesophilic.json` : le benchmark BSM2 de Rosen & Jeppsson à 35 °C (V $_{liq}$ = 3400 m $^{3}$ , V $_{gas}$ = 300 m $^{3}$ , Q $_{in}$ = 178.47 m $^{3}$ /j). État stationnaire attendu : pH ≈ 7.47, Q $_{gas}$ ≈ 2955 Nm $^{3}$ /j, x $_{CH_{4}}$ ≈ 0.650.

- `ADM1_Thermophilic_55C.json` : même géométrie de réacteur, fonctionnement thermophile à 55 °C. K $_{w}$ , pK $_{a}$ (CO $_{2}$ /NH $_{3}$ ), constantes de Henry et P $_{gas,H_{2}O}$ corrigés en température ; vitesses cinétiques ~1.75× celles du mésophile ; K $_{I,NH_{3}}$ plus faible pour mettre en évidence les effets d’inhibition par l’ammoniac sur les acétoclastes.

- `ADM1_SwineManure_Mesophilic.json` : digesteur mésophile à l’échelle d’une exploitation et à forte charge (V $_{liq}$ = 1000 m $^{3}$ , V $_{gas}$ = 100 m $^{3}$ , Q $_{in}$ = 50 m $^{3}$ /j, HRT ≈ 20 j) avec un influent riche en protéines et en azote pour solliciter l’inhibition par NH $_{3}$ de la population dégradant l’acétate.

###### Résultats d’ADM1-Full {#résultats-dadm1-full-.unnumbered}

- Vecteur final à 29 états (dernière ligne de la trajectoire), plus le pH dérivé, la répartition NH $_{3}$ libre / NH $_{4}^{+}$ , les espèces d’AGV dissociées, HCO $_{3}^{-}$ et la composition du biogaz (x $_{CH_{4}}$ , x $_{CO_{2}}$ , x $_{H_{2}}$ , Q $_{gas}$ en Nm $^{3}$ /j).

- Les séries temporelles complètes sont disponibles dans la boîte de dialogue Results & Charts et par export CSV (~500 lignes par défaut, configurable avec le paramètre Operating.SimulationTime_d et le sampleInterval interne). Le bilan de DCO (DCO de l’alimentation, DCO de l’effluent liquide, DCO du biogaz) et le circuit thermique réutilisent la même mécanique que les chemins BlackBox et ADM1-Lite.

###### Modèle ADM1-S (réduction cinétique des sulfates) {#modèle-adm1-s-réduction-cinétique-des-sulfates-.unnumbered}

Un quatrième mode de fidélité (**Digester Model = ADM1Sulfate**) exécute l’ADM1 complet de la section précédente avec la réduction des sulfates ajoutée comme processus cinétique, à la place de l’hypothèse stœchiométrique des trois autres modèles. Utilisez-le lorsque l’alimentation contient du sulfate et pas seulement du soufre organique : vinasse de mélasse de canne et résidus de distillerie, effluents de papeterie et de tannerie, purge de laveur, ou tout courant où le sulfate et la méthanogenèse se disputent les mêmes électrons.

###### Populations et réactions {#populations-et-réactions-.unnumbered}

Quatre populations sulfato-réductrices s’ajoutent aux sept groupes de l’ADM1, chacune vivant d’un des donneurs d’électrons qu’utilisent les groupes standard :



\[
\begin{aligned}4\,H_{2}+SO_{4}^{2-} & \longrightarrow HS^{-}+4\,H_{2}O\\
CH_{3}COO^{-}+SO_{4}^{2-} & \longrightarrow2\,HCO_{3}^{-}+HS^{-}\\
4\,CH_{3}CH_{2}COO^{-}+3\,SO_{4}^{2-} & \longrightarrow4\,CH_{3}COO^{-}+4\,HCO_{3}^{-}+3\,HS^{-}\\
2\,CH_{3}(CH_{2})_{2}COO^{-}+SO_{4}^{2-} & \longrightarrow4\,CH_{3}COO^{-}+HS^{-}
\end{aligned}
\]


Les réducteurs de propionate et de butyrate sont des oxydeurs incomplets : ils s’arrêtent à l’acétate et transmettent les électrons restants, ce qui explique pourquoi le sulfate peut augmenter la concentration en acétate au lieu de la diminuer. Répartir la DCO de chaque donneur entre le sulfure qu’elle devient et l’acétate qu’elle laisse derrière elle constitue toute la stœchiométrie, et les deux répartitions sont exactes. Sur les 112 kg de DCO par kmol de propionate, 64 partent sous forme d’acétate et 48 vont au sulfate ; sur les 160 par kmol de butyrate, 128 partent sous forme d’acétate et 32 vont au sulfate. L’hydrogène et l’acétate sont oxydés complètement, à raison des 64 kg de DCO par kmol de S qu’accepte un sulfate.

###### Vitesses et inhibition {#vitesses-et-inhibition-.unnumbered}

Chaque assimilation suit une double loi de Monod, sur le donneur d’électrons et sur le sulfate, sous les mêmes enveloppes de pH et d’azote inorganique que portent les groupes de l’ADM1 et sous l’inhibition par le H $_{2}$ S propre aux réducteurs. Le terme du sulfate est ce qui rend le substrat aux méthanogènes une fois le sulfate épuisé, de sorte qu’un digesteur qui démarre riche en sulfate et finit limité en sulfate traverse ce changement de régime de lui-même.

C’est le H $_{2}$ S libre, et non le sulfure total, qui empoisonne les cellules : seul l’acide non dissocié traverse la membrane. Le modèle applique donc l’inhibition à la fraction non dissociée que le bilan de charge laisse après la spéciation, ce qui fait osciller tout l’effet avec le pH. Elle s’applique aux acétogènes, aux deux groupes de méthanogènes et aux réducteurs eux-mêmes, ces derniers avec une constante environ trois fois plus grande. Les valeurs par défaut sont de 0.003 kmol/m $^{3}$ pour les groupes de l’ADM1, soit environ 96 mg S/L et le milieu de la plage rapportée de CI $_{50}$ pour les méthanogènes acétoclastes, et de 0.009 kmol/m $^{3}$ pour les réducteurs.

###### Ce qui change par rapport aux trois autres modèles {#ce-qui-change-par-rapport-aux-trois-autres-modèles-.unnumbered}

BlackBox, ADM1-Lite et ADM1-Full débitent les électrons du sulfate de la DCO de l’alimentation avant le début du calcul et considèrent que tout le sulfate alimenté est réduit ; lorsque le débit ne convient pas, ils le plafonnent et avertissent. ADM1-S introduit le sulfate sous forme de sulfate et laisse les réducteurs prélever eux-mêmes leurs électrons dans le réservoir de donneurs. Trois conséquences en découlent : la perte de méthane est ce que produit la compétition et non une hypothèse, le sulfate que les réducteurs n’ont pas pu atteindre subsiste jusque dans l’effluent et est rapporté, et un digesteur limité en sulfate devient un état que le modèle peut réellement atteindre.

Le sulfate de l’alimentation arrive avec ses contre-cations, de sorte que l’influent est électriquement neutre et que la hausse d’alcalinité provient de la réduction elle-même, où un sulfate divalent devient un bisulfure monovalent. Charger l’anion seul reviendrait à alimenter de l’acide sulfurique.

Un réducteur de sulfate dont la population démarre exactement à zéro y reste, car sa croissance est proportionnelle à sa propre biomasse. Le digesteur ensemence donc chacun des quatre groupes à 0.01 kg de DCO/m $^{3}$ lorsque les quatre sont laissés à zéro dans les conditions initiales, et n’écrase jamais un inoculum délibéré. L’ensemencement ne décide pas de la réponse : en régime permanent, la population en place est fixée par la charge en sulfate, le rendement et la somme des taux de dilution et de décroissance.

###### Paramètres et résultats d’ADM1-S {#paramètres-et-résultats-dadm1-s-.unnumbered}

- **Paramètres** : un onglet Sulfate Reduction de la boîte de dialogue Paramètres ADM1 contient les vitesses maximales d’assimilation et les demi-saturations en donneur des quatre groupes, leurs demi-saturations en sulfate, leurs rendements et leurs taux de décroissance, les deux constantes d’inhibition par le H $_{2}$ S et le sulfate de l’influent. Les valeurs cinétiques par défaut sont les valeurs mésophiles de Fedorovich et al.

- **Résultats** : en plus des sorties de H $_{2}$ S partagées avec les autres modèles, ADM1-S rapporte Residual Sulfate (kg S/m $^{3}$ ), Sulfate Reduction (la fraction du sulfate de l’influent réellement respirée) et SRB Biomass (kg de DCO/m $^{3}$ ).

- **Sulfate de l’effluent** : le sulfate non réduit sort par le rôle de composé porteur de sulfate. Si aucun n’est sélectionné, le digesteur avertit que le soufre quitte le schéma de procédé sans être comptabilisé, ce que seul ADM1-S peut faire, puisque les trois autres supposent une réduction complète.

#### Centrifugeuse

###### Vue d’ensemble {#vue-densemble-17-.unnumbered}

La centrifugeuse (*Centrifuge*) est un séparateur solide/liquide généralement utilisé comme première étape en aval d’un bioréacteur (récolte des cellules), ou pour la déshydratation des boues en aval d’un digesteur anaérobie. Trois préréglages technologiques sont disponibles : à assiettes (clarification en continu), décanteur (déshydratation à forte teneur en solides) et tubulaire (forte accélération, petite échelle).

###### Modèle {#modèle-.unnumbered}

Chaque composé est réparti entre une sortie lourde (concentré) et une sortie légère (clarifiée) au moyen d’une fraction **RecoveryToHeavy** propre à chaque composé $r_{i}\in[0,1]$ : $\dot{m}_{i,heavy}=r_{i}\,\dot{m}_{i,feed}$ . Les valeurs de récupération par défaut sont proposées à partir de la masse moléculaire : MW \> 10 kDa → 0.95 (macromolécules/cellules vers la phase lourde) ; 1–10 kDa → 0.60 (colloïdes) ; plus petit → valeur par défaut de l’utilisateur (0.05 par défaut, c’est-à-dire que les solutés restent dans la phase légère). Les utilisateurs peuvent modifier explicitement chaque récupération, composé par composé. Le facteur sigma (Σ, surface de décantation équivalente) et la vitesse du bol sont rapportés mais ne sont pas utilisés dans la répartition elle-même ; ils servent de données d’entrée pour le dimensionnement et le changement d’échelle.

###### Ports {#ports-5-.unnumbered}

- **Feed (entrée)** : bouillon de cellules ou suspension.

- **Heavy / Concentrate (sortie)** : cellules, solides, gâteau.

- **Light / Clarified (sortie)** : surnageant / centrat.

###### Paramètres d’entrée {#paramètres-dentrée-16-.unnumbered}

- Technology, Bowl Speed (tr/min), Sigma Factor Σ (m²), Default Recovery to Heavy, tableau Recovery par composé.

###### Résultats {#résultats-11-.unnumbered}

- Débits massiques de l’alimentation, de la phase lourde et de la phase légère ; Solids Recovery (fraction des composés de MW \> 10 kDa captés dans la phase lourde).

#### Lyse cellulaire / homogénéisateur haute pression {#lyse-cellulaire-homogénéisateur-haute-pression}

###### Vue d’ensemble {#vue-densemble-18-.unnumbered}

L’unité de lyse cellulaire (*Cell Lysis*) modélise la libération de produits intracellulaires (protéines recombinantes, PHB, pigments, ADN) par rupture mécanique, chimique ou enzymatique des cellules. Le modèle de libération d’ordre un de Hetherington sert à calculer la libération en fonction du nombre de passes et de la pression de service :



\[
R=1-\exp\!\bigl(-k\,N\,P^{\alpha}\bigr)
\]


où $N$ est le nombre de passes et $P$ la pression de service. La constante de vitesse $k$ et l’exposant de pression $\alpha$ sont réglables par l’utilisateur (les valeurs par défaut visent l’homogénéisation commerciale de levures/E. coli à 60–100 MPa).

###### Répartition des courants {#répartition-des-courants-.unnumbered}

Chaque composé est réparti entre une sortie de lysat (surnageant sans cellules) et une sortie de débris (cellules non rompues ou partiellement rompues + parois cellulaires). Les valeurs par défaut sont proposées à partir de la masse moléculaire : les macromolécules (MW \> 5 kDa) suivent la courbe de libération de Hetherington ; les petits solutés diffusent librement et vont entièrement au lysat ; le composé désigné comme **Biomasse** est dirigé entièrement vers le courant de débris. Les utilisateurs peuvent modifier explicitement chaque fraction.

###### Ports {#ports-6-.unnumbered}

- **Cell Broth (entrée)** : suspension de cellules provenant de la centrifugeuse ou du bioréacteur.

- **Lysate (sortie)** : fraction sans cellules contenant le contenu intracellulaire libéré.

- **Debris (sortie)** : cellules entières ou partielles et matière non libérée.

###### Paramètres d’entrée {#paramètres-dentrée-17-.unnumbered}

- Technology (HighPressureHomogenizer / BeadMill / Chemical / Enzymatic / Osmotic / Ultrasound), Nombre de passes, Pression de service, Hetherington k et α, Composé de biomasse, Default Release Fraction, tableau Release par composé.

- **Spécifique aux ultrasons** (lorsque Technology = Ultrasound) : Acoustic Power Density P $_{a}$ (W/mL), Sonication Time t (s), constante de vitesse k $_{u}$ , exposant de puissance β.

###### Mode ultrasons {#mode-ultrasons-.unnumbered}

Lorsque Technology est réglé sur **Ultrasons**, la courbe de libération passe de la corrélation pression–passes de Hetherington à une loi cinétique de cavitation acoustique pilotée par la durée de sonication et la densité de puissance acoustique :



\[
R_{u}=1-\exp\!\bigl(-k_{u}\,P_{a}^{\beta}\,t\bigr)
\]


où $P_{a}$ est la densité de puissance acoustique (W/mL), t la durée totale de sonication (s), et k $_{u}$ , β sont des paramètres d’ajustement empiriques (les valeurs par défaut de 0.008 et 1.2 visent la sonication à la sonde à l’échelle du banc de cellules microbiennes modérément résistantes). Tout le reste de la mécanique (répartition des courants, libération par défaut fondée sur la masse moléculaire, modifications par composé et acheminement de la biomasse) est identique aux modes mécaniques, de sorte que les mêmes sorties Lysate/Debris et le même tableau de libération s’appliquent.

###### Résultats {#résultats-12-.unnumbered}

- Débits massiques de l’alimentation, du lysat et des débris ; libération intrinsèque R (%) : intitulée *Hetherington R* pour les modes mécaniques et *Ultrasound R* pour la sonication ; libération globale des macromolécules (%).

#### Ultrafiltration / diafiltration à flux tangentiel (UF/DF) {#ultrafiltration-diafiltration-à-flux-tangentiel-ufdf}

###### Vue d’ensemble {#vue-densemble-19-.unnumbered}

L’unité UF/DF à flux tangentiel concentre un courant liquide ou en échange le tampon à l’aide d’une membrane décrite par des coefficients de tamisage $\sigma_{i}\in[0,1]$ propres à chaque composé (0 = totalement retenu, 1 = librement perméable). Deux modes de fonctionnement sont pris en charge.

- **Concentration** : le volume de rétentat est réduit par un facteur de concentration volumique VCF fixé par l’utilisateur (volume d’alimentation / volume de rétentat). Pour chaque composé, $\dot{m}_{ret,i}/\dot{m}_{feed,i}=VCF^{-\sigma_{i}}$ .

- **Diafiltration à volume constant** : N diavolumes de tampon sont échangés à volume de rétentat constant. $\dot{m}_{ret,i}/\dot{m}_{in,i}=\exp\!\bigl(-N\cdot(1-\sigma_{i})\bigr)$ .

###### Valeurs par défaut des coefficients de tamisage {#valeurs-par-défaut-des-coefficients-de-tamisage-.unnumbered}

Les valeurs de σ proposées dépendent de la masse moléculaire : MW \< 200 Da → σ = 1 (librement perméable) ; 200–1000 Da → σ = 0.5 (MW intermédiaire) ; \> 1000 Da → σ = 0 (retenu). Chaque valeur peut être modifiée composé par composé.

###### Ports {#ports-7-.unnumbered}

- **Feed (entrée)**.

- **Diafiltration Buffer (entrée, facultative)** : n’a de sens qu’en mode DF ; sa composition est ajoutée au réservoir de rétentat avant l’application de la loi de tamisage.

- **Retentate (sortie)** : produit concentré.

- **Permeate (sortie)** : liquide ayant traversé la membrane + solutés éliminés.

###### Paramètres d’entrée {#paramètres-dentrée-18-.unnumbered}

- Mode de fonctionnement, VCF, Diavolumes, σ par défaut, Permeate Flux (kg/m²/s), Pression transmembranaire ; tableau des σ par composé.

###### Résultats {#résultats-13-.unnumbered}

- Débits massiques de l’alimentation, du tampon, du rétentat et du perméat ; VCF effectif ; Required Membrane Area (calculée à partir du flux).

###### Modes dynamiques de concentration et de diafiltration {#modes-dynamiques-de-concentration-et-de-diafiltration-.unnumbered}

Deux modes de fonctionnement supplémentaires, **ConcentrationDynamic** et **DiafiltrationDynamic**, intègrent le bilan de matière discontinu dans le domaine temporel avec une décroissance du flux de filtration sur gâteau de Hermia J(t) = J $_{0}$ / (1 + t/τ), où l’unique paramètre d’encrassement ` FoulingHalfLife_s` fixe τ (laissez-le à 0 pour désactiver l’encrassement et retrouver une intégration à flux constant). Une valeur ` MembraneArea_m2` fixée par l’utilisateur ferme le bilan dV/dt = −J·A/ρ ; la masse de rétentat de chaque composé suit dm $_{i}$ /dt = −σ $_{i}$ ·J·A·c $_{i}$ , ce qui retrouve la limite analytique classique du VCF $^{1-\sigma_{i}}$ lorsque t → ∞. En diafiltration dynamique, V $_{ret}$ est maintenu constant tandis que du tampon frais remplace le perméat, en balayant jusqu’à la valeur visée de ` Diavolumes`. Lorsque l’un des modes dynamiques est actif, l’onglet Parameters expose les boutons **Results & Charts…** et **Exporter les séries temporelles…** qui ouvrent une boîte de dialogue OxyPlot avec des onglets pour Flux & Volume, VCF & Diavolumes, les concentrations par composé, un onglet Custom de sélection et de tracé et une grille Table de données, ainsi qu’un export CSV / PNG. Les modes hérités **Concentration** et **DiafiltrationConstantVolume** sont conservés sans modification et produisent des courants de sortie identiques à ceux des versions précédentes.

#### Chromatographie

###### Vue d’ensemble {#vue-densemble-20-.unnumbered}

L’unité de chromatographie (*Chromatography*) modélise une colonne à lit fixe avec une liaison de type Langmuir. Deux modes de fonctionnement et cinq préréglages de chimie sont disponibles.

- **Capture-élution** (*Bind-Elute*) : les cibles se lient à la résine pendant le chargement et sont récupérées dans le produit lors de l’élution.

- **Passage direct** (*Flow-Through*) : les contaminants se lient ; le produit traverse sans être retenu.

- **Préréglages de chimie** : IonExchange, Affinity, HIC (interaction hydrophobe), SizeExclusion, MixedMode.

###### Modèle {#modèle-1-.unnumbered}

Une fraction **RecoveryToProduct** est affectée à chaque composé. Les valeurs par défaut fondées sur la masse moléculaire s’inversent selon le mode de fonctionnement : en capture-élution, les macromolécules se lient et sont éluées vers le produit ; en passage direct, les macromolécules se lient et restent sur la colonne tandis que le produit traverse. Une **capacité de liaison dynamique** (g/L de résine), combinée au volume de colonne, donne la masse totale pouvant être liée par cycle. Le rapport de charge = masse de macromolécules de l’alimentation ÷ (DBC × CV) est rapporté, et l’unité signale **Saturated = YES** lorsqu’il dépasse 1.0, ce qui avertit l’utilisateur que la capacité de la colonne est dépassée et que les calculs de rendement seront optimistes.

###### Ports {#ports-8-.unnumbered}

- **Feed (entrée)** : courant de chargement.

- **Product (sortie)** : éluat (BindElute) ou fraction non retenue (FlowThrough).

- **Waste (sortie)** : fractions de passage direct, de décapage et de régénération regroupées.

###### Paramètres d’entrée {#paramètres-dentrée-19-.unnumbered}

- Mode de fonctionnement, Chemistry, Column Volume, Dynamic Binding Capacity, Default Recovery to Product, tableau Recovery par composé.

###### Résultats {#résultats-14-.unnumbered}

- Débits massiques de l’alimentation, du produit et du déchet ; Target Recovery (%), Load Ratio, indicateur Saturated.

###### Courbe de percée de Thomas (mode dynamique) {#courbe-de-percée-de-thomas-mode-dynamique-.unnumbered}

Un troisième mode de fonctionnement, **BindElute_Dynamic**, remplace la vérification du rapport de charge à l’équilibre par une courbe de percée de Thomas analytique pour l’étape de chargement :


\[
\frac{C}{C_{0}}=\frac{1}{1+\exp\left(\frac{k_{Th}}{Q}\left(q_{max}\,m_{resin}-C_{0}\,Q\,t\right)\right)}
\]


où k $_{Th}$ est la constante de vitesse de Thomas (`ThomasRateConstant_Lgs`, L/(g·s)), q $_{max}$ réutilise l’entrée ` DynamicBindingCapacity_gL`, m $_{resin}$ = V $_{col}$ ·ρ $_{resin}$ (avec ` ResinDensity_gL`), et Q, C $_{0}$ sont déduits de l’alimentation du composé cible (MW \> 5 kDa). ` LoadingTime_s` = 0 choisit automatiquement une durée qui atteint ≈ 99 % de saturation. La routine génère 500 échantillons de t, de volumes de lit Q·t/V $_{col}$ , de C/C $_{0}$ , de q $_{loaded}$ (t) cumulée et de fraction de percée. L’onglet Parameters expose les boutons **Results & Charts…** et **Exporter les séries temporelles…** qui ouvrent une boîte de dialogue OxyPlot avec un onglet Breakthrough Curve (C/C $_{0}$ en fonction des volumes de lit), un onglet Cumulative Load, des onglets Custom et Table de données, ainsi qu’un export CSV / PNG. Les modes hérités **BindElute** et **FlowThrough** restent inchangés.

#### Cristalliseur

###### Vue d’ensemble {#vue-densemble-21-.unnumbered}

Le cristalliseur (*Crystallizer*) répartit un courant liquide entre une sortie de cristaux et une sortie d’eau-mère à partir de la solubilité d’un soluté sélectionné dans un solvant sélectionné. Trois modes de fonctionnement sont disponibles.

- **Cristallisation par refroidissement** : la température de sortie est spécifiée par l’utilisateur (typiquement bien inférieure à la température de l’alimentation).

- **Cristallisation évaporative** : une fraction d’évaporation du solvant, fixée par l’utilisateur, est éliminée avant l’application de la vérification de solubilité.

- **Cristallisation par antisolvant** : une seconde entrée (Antisolvent) est mélangée à l’alimentation ; la solubilité effective est réduite par le facteur Solubility Reduction fixé par l’utilisateur.

###### Solubilité et rendement {#solubilité-et-rendement-.unnumbered}

La solubilité du soluté dans le solvant à la température $T$ (en K) suit la forme modifiée de Van’t-Hoff/Apelblat



\[
C_{sat}(T)=A+B\,(T-298)+C\,(T-298)^{2}\quad[\mathrm{g\,solute/g\,solvent}]
\]


La masse cristallisée est $\max(0,\,\dot{m}_{solute,in}-C_{sat}\cdot\dot{m}_{solvent,eff})$ où $\dot{m}_{solvent,eff}$ tient compte de l’évaporation, le cas échéant. La taille moyenne des cristaux est rapportée comme donnée d’entrée pour le dimensionnement des équipements en aval mais n’est pas utilisée dans le calcul du rendement.

###### Solubilité issue du paquet de propriétés {#solubilité-issue-du-paquet-de-propriétés-.unnumbered}

Lorsque Solubility Source est réglé sur le paquet de propriétés, la corrélation ci-dessus n’est pas utilisée. La saturation provient de l’équilibre solide-liquide du paquet de propriétés dans la liqueur telle qu’elle est, avec tous les composés de l’alimentation et de l’antisolvant :



\[
\ln\left(x_{1}\gamma_{1}\right)=-\frac{\Delta H_{fus}}{R\,T}\left(1-\frac{T}{T_{f}}\right)-\frac{\Delta C_{p}}{R}\left(\frac{T-T_{f}}{T}+\ln\frac{T_{f}}{T}\right)
\]


où $x_{1}$ et $\gamma_{1}$ sont la fraction molaire et le coefficient d’activité du soluté dans la liqueur saturée, $T_{f}$ son point de fusion, $\Delta H_{fus}$ son enthalpie de fusion et $\Delta C_{p}$ la différence entre les capacités calorifiques du liquide et du solide au point de fusion. Le soluté a besoin d’un point de fusion et d’une enthalpie de fusion.

Avec cette option, les trois modes fonctionnent à la température de fonctionnement, le facteur Antisolvent Solubility Reduction n’est pas lu, et le composé solvant n’est nécessaire qu’en mode évaporatif. Seul le soluté sélectionné cristallise ; un avertissement s’affiche lorsqu’un autre composé dépasse sa propre solubilité dans l’eau-mère. La sortie des cristaux est écrite comme une phase solide, de sorte que la puissance thermique inclut la chaleur de cristallisation. L’outil Solubilité et criblage de solvants utilise le même calcul.

Lorsque le soluté porte une liste de formes solides (polymorphes), saisie dans le groupe solide de l’éditeur de composés, le champ Crystal Form sélectionne la forme qui cristallise, qui peut être une forme métastable. S’il est laissé vide, les données de fusion du composé sont utilisées. Les résultats indiquent la forme stable à la température de fonctionnement. La puissance thermique utilise dans tous les cas les données de fusion du composé.

###### Ports {#ports-9-.unnumbered}

- **Feed (entrée)** : solution sursaturée ou saturable.

- **Antisolvent (entrée, facultative)** : utilisée uniquement en mode antisolvant.

- **Crystals (sortie)** : produit solide cristallin.

- **Mother Liquor (sortie)** : reste saturé contenant du soluté résiduel, du solvant et des impuretés.

###### Paramètres d’entrée {#paramètres-dentrée-20-.unnumbered}

- Mode, Solubility Source (Correlation ou paquet de propriétés), Crystal Form, composé soluté, composé solvant, température de fonctionnement, constantes d’Apelblat A/B/C, Evaporation Fraction, Antisolvent Solubility Reduction, Mean Crystal Size.

###### Résultats {#résultats-15-.unnumbered}

- C $_{sat}$ à la température de fonctionnement, Solute in Feed, masse cristallisée, masse d’eau-mère, rendement de cristallisation (%), rapport de sursaturation de l’alimentation, cristaux dans la suspension (% en masse), puissance thermique et, avec le paquet de propriétés comme source de solubilité, la fraction molaire et le coefficient d’activité du soluté à la saturation ainsi que la température de saturation de la liqueur.

#### Épurateur de biogaz

###### Vue d’ensemble {#vue-densemble-22-.unnumbered}

L’épurateur de biogaz (*Biogas Upgrader*) traite un courant de biogaz brut (typiquement 50–65 % de CH $_{4}$ , 35–50 % de CO $_{2}$ , des traces de H $_{2}$ S et d’eau) pour obtenir du gaz naturel renouvelable (RNG) conforme aux spécifications de réseau. Quatre technologies d’épuration sont sélectionnables, chacune préchargeant des rendements d’élimination typiques et des pertes de CH $_{4}$ : WaterScrubbing, absorption aux amines, adsorption modulée en pression (PSA) et MembraneSeparation.

###### Modèle {#modèle-2-.unnumbered}

Un modèle algébrique à deux étages répartit chaque composé entre une sortie de gaz épuré (RNG) et une sortie de gaz résiduaire :

- **Finition du H $_{2}$ S** : lit de ZnO ou lavage caustique ; élimination de 99 % par défaut.

- **Élimination en masse du CO $_{2}$** : rendement propre à la technologie ; la perte associée de CH $_{4}$ est dirigée vers le gaz résiduaire.

- **Finition du H $_{2}$ O** : étape de séchage facultative ; élimination de 98 % par défaut.

- Les inertes (N $_{2}$ , O $_{2}$ ) sont entraînés par défaut vers le courant épuré.

###### Ports {#ports-10-.unnumbered}

- **Biogas (entrée)** : biogaz brut, typiquement issu du digesteur anaérobie.

- **Upgraded Gas / RNG (sortie)** : méthane conforme aux spécifications de réseau (typiquement \> 95 % de CH $_{4}$ ).

- **Off-gas (sortie)** : CO $_{2}$ , H $_{2}$ S, eau et CH $_{4}$ perdu.

###### Paramètres d’entrée {#paramètres-dentrée-21-.unnumbered}

- Technology, H $_{2}$ S Removal, CO $_{2}$ Removal, CH $_{4}$ Loss, H $_{2}$ O Removal, Target CH $_{4}$ Purity (pour rapport uniquement), rôles de composés pour CH $_{4}$ , CO $_{2}$ , H $_{2}$ S, H $_{2}$ O, N $_{2}$ .

###### Résultats {#résultats-16-.unnumbered}

- Débits massiques de l’alimentation, du gaz épuré et du gaz résiduaire ; fraction massique de CH $_{4}$ du gaz épuré ; récupération de CH $_{4}$ (%).

###### Remarques pratiques {#remarques-pratiques-3-.unnumbered}

- L’absorption aux amines offre l’élimination de CO $_{2}$ la plus élevée (\> 99 %) avec une fuite de CH $_{4}$ minimale (\< 0.2 %), mais elle a le coût de régénération thermique le plus élevé. Les systèmes PSA et à membranes sont plus simples et moins chers à exploiter, mais laissent passer 2–3 % de CH $_{4}$ vers le gaz résiduaire ; celui-ci est souvent brûlé ou recyclé vers un oxydeur en aval.

#### Fermenteur alcoolique {#sec:alcoholic_fermenter}

##### Aperçu

Le **Fermenteur alcoolique** (*Alcoholic Fermenter*) modélise la fermentation du moût de canne dans une distillerie brésilienne par des rendements, comme l’usine elle-même la comptabilise. Il inverse le saccharose, consomme une fraction fixée des sucres réducteurs totaux (ART, *açúcares redutores totais*) et envoie le sucre consommé vers l’éthanol, le glycérol, la levure, l’acide acétique et les alcools supérieurs selon des parts fixées, tandis que le reste du sucre consommé va à l’acide lactique, qui représente la contamination bactérienne. Le vin et le gaz sortent à la température de fermentation, et la chaleur que les cuves doivent évacuer pour rester à cette température va vers un courant d’énergie.

Le bloc fait partie de l’édition Patreon, pour les membres Premium+, et la palette d’objets le range sous Sucre et éthanol (*Sugar and Ethanol*).

##### Ports







| **Port** | **Type** | **Description** |
|:---|:---|:---|
| Moût | Entrée de matière | Le moût de canne (jus, mélasse ou un mélange) |
| Nutriments ou levure | Entrée de matière | Facultatif: ammoniac, nutriments ou la levure traitée qui revient |
| Vin | Sortie de matière | Le liquide fermenté |
| Gaz (CO2) | Sortie de matière | Le dioxyde de carbone avec l’éthanol et l’eau qu’il entraîne |
| Chaleur évacuée | Sortie d’énergie | Facultatif: la puissance de refroidissement des cuves |



##### Composés

Le bloc trouve chaque composé par son numéro CAS, et par son nom lorsque le numéro CAS ne correspond pas: eau, saccharose, glucose, fructose, éthanol, dioxyde de carbone, ammoniac, glycérol, acide acétique et acide lactique. Un composé dont le nom contient “yeast” (ou dont le numéro CAS commence par BIO-YEAST) est la levure, et les alcools supérieurs sont un seul composé qui représente l’huile de fusel. Si vous laissez le Constituant des alcools supérieurs (*Higher Alcohol Compound*) en mode automatique, le bloc prend le premier qu’il trouve parmi l’alcool isoamylique, le 2-méthyl-1-butanol, l’isobutanol et le 1-propanol.

La simulation doit contenir l’eau, l’éthanol, le dioxyde de carbone et le glucose ou le fructose. Chaque produit dont la part est supérieure à zéro doit aussi se trouver dans la simulation, donc si vous ne voulez pas d’un produit, mettez sa part à zéro. L’azote de la levure (et de tout produit azoté) provient de l’ammoniac. Si la simulation ne contient pas d’ammoniac mais contient les non-sucres organiques de la canne du paquet de sucre, le bloc prend l’azote de la levure dans les non-sucres, en masse.

##### Modèle

###### Inversion:

la fraction fixée du saccharose fixe de l’eau et devient du glucose et du fructose:


\[
\mathrm{C_{12}H_{22}O_{11} + H_2O \rightarrow C_6H_{12}O_6\ (glucose) + C_6H_{12}O_6\ (fructose)}
\]


###### Consommation:

le bloc consomme la fraction fixée du glucose et du fructose, proportionnellement à leurs débits. L’ART alimenté est l’hexose de l’alimentation après l’inversion, sur une base hexose (C$_6$H$_{12}$O$_6$).

###### Destination du sucre consommé:

chaque produit $p$ reçoit sa part $s_p$ de l’hexose consommé, et l’acide lactique prend ce que les autres parts laissent:


\[
s_{\mathrm{lactic}} = 1 - s_{\mathrm{ethanol}} - s_{\mathrm{glycerol}} - s_{\mathrm{yeast}} - s_{\mathrm{acetic}} - s_{\mathrm{higher\ alcohols}}
\]


Chaque voie transforme l’hexose en son produit avec seulement du dioxyde de carbone et de l’eau (et de l’ammoniac pour l’azote), sans oxygène, comme le fait une fermentation anaérobie. Les moles de produit par mole d’hexose conservent les électrons du sucre:


\[
\gamma_p = 4C + H - 2O - 3N, \qquad
\nu_p = \frac{24}{\gamma_p}, \qquad
\nu_{\mathrm{CO_2}} = 6 - \nu_p C, \qquad
\nu_{\mathrm{H_2O}} = \frac{12 + 3\nu_p N - \nu_p H}{2}
\]


où $C$, $H$, $O$ et $N$ sont les atomes du produit et 24 est le degré de réduction de l’hexose. L’éthanol donne l’équation de Gay-Lussac, C$_6$H$_{12}$O$_6$ $\rightarrow$ 2 C$_2$H$_5$OH + 2 CO$_2$; le glycérol donne 7 C$_6$H$_{12}$O$_6$ + 6 H$_2$O $\rightarrow$ 12 C$_3$H$_8$O$_3$ + 6 CO$_2$; l’acide acétique prend 3 moles et l’acide lactique 2 moles par mole d’hexose, sans dioxyde de carbone. La levure suit sa formule dans la base de données de composés, avec son azote provenant de l’ammoniac ou des non-sucres.

###### Vin et gaz:

le bloc soumet les produits à un flash à la température de fermentation et à la pression d’entrée moins la perte de charge. La vapeur va à la sortie de gaz, de sorte que le gaz contient l’éthanol et l’eau que le dioxyde de carbone entraîne, et le liquide va au vin.

###### Chaleur évacuée:

la chaleur qui quitte les cuves est l’enthalpie de l’alimentation moins l’enthalpie du vin et du gaz, moins la chaleur de réaction à 25 $^\circ$C:


\[
Q_{\mathrm{removed}} = H_{\mathrm{in}} - H_{\mathrm{wine}} - H_{\mathrm{gas}} - \sum_i (n_i^{\mathrm{out}} - n_i^{\mathrm{in}})\,\Delta H_{f,i}
\]


Les enthalpies de formation des sucres dans l’eau et des produits liquides proviennent des tables NBS de propriétés thermodynamiques chimiques (Wagman et al., 1982), parce que les valeurs de gaz parfait des bases de données de composés viennent d’estimations qui manquent la chaleur de fermentation des sucres. Le bloc ramène chaque valeur à l’état de référence du paquet de propriétés, de sorte que le résultat est cohérent avec les enthalpies des courants.

###### Taille des cuves:

après chaque calcul, le bloc estime les cuves pour les outils de CAO et l’estimation des coûts: le vin reste 8 heures dans des cuves remplies à 85 %, de 1500 m$^3$ au maximum chacune et d’une hauteur de 1.2 diamètre.

##### Données d’entrée







| **Entrée** | **Par défaut** | **Description** |
|:---|:---|:---|
| Fermentation Temperature | 34 $^\circ$C | Température du vin et du gaz |
| Perte de charge | 0 | À partir de la pression d’entrée la plus basse |
| Sucrose Inversion | 100 % | Fraction du saccharose inversée |
| Consumption of the Total Reducing Sugars (ART) | 99.5 % | Fraction de l’hexose consommée |
| Ethanol (Fermentation Efficiency) | 90 % de l’ART | Part de l’ART consommé qui va à l’éthanol |
| Glycerol | 4 % de l’ART |  |
| Yeast Growth | 1.5 % de l’ART |  |
| Acide acétique | 0.4 % de l’ART |  |
| Higher Alcohols | 0.3 % de l’ART |  |
| Constituant des alcools supérieurs | automatique | Le composé qui représente l’huile de fusel |



Avec les valeurs par défaut, 3.8 % de l’ART consommé va à l’acide lactique.

##### Résultats

Afficher les résultats (*View Results*) montre l’ART alimenté, consommé et restant dans le vin; la part qui est allée à l’acide lactique; l’éthanol produit, l’éthanol théorique de l’ART alimenté (0.511 kg par kg d’ART) et le rendement de fermentation, qui est le rapport des deux; la teneur en éthanol du vin et la fraction de l’éthanol que le gaz entraîne; le dioxyde de carbone et chaque sous-produit formé; la chaleur évacuée, par kg d’ART consommé et par kg d’éthanol produit; et l’erreur du bilan de matière. Le graphique Destination of the Consumed Sugars montre les parts sur une échelle logarithmique.

##### Limites

- Le bloc fonctionne par rendements. Il ne modélise ni la cinétique, ni l’inhibition par l’éthanol, ni la croissance de la levure dans le temps, de sorte que vous fixez les rendements d’après l’usine ou la littérature.

- La levure qui revient des centrifugeuses entre par la seconde entrée et sort dans le vin. Le bloc ne la sépare pas.

